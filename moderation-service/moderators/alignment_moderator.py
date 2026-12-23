import time
from ollama import AsyncClient

from models.insight_models import (
  InsightAlignmentCheckRequest,
  InsightAlignmentCheckResult,
)


class AlignmentModerator:
  def __init__(self):
    self.ollama_client = AsyncClient()

  async def ping_model(self):
    await self.ollama_client.chat(
      model="qwen2.5:3b",
      messages=[{"role": "user", "content": "hi"}],
      keep_alive=-1,
      options={"num_predict": 1, "num_ctx": 1536},
    )


  async def check_insight_alignment(self, insight_info: InsightAlignmentCheckRequest):
    print(insight_info.similar_herds_names)
    available_herds_str = (
      f"Available similar platform groups: {', '.join(insight_info.similar_herds_names)}"
      if insight_info.similar_herds_names
      else "Suggest a standard academic discipline if misaligned."
    )
    allowed_tags = (
      f"Allowed Tags: {', '.join(insight_info.herd_topics)}"
    )
    print(available_herds_str)

    system_prompt = (
      "You are an academic content moderator for a research and innovation platform which accommodates on all academic disciplines. "
      "Analyze both the text and any attached images (diagrams, equations, lab setups, charts) of a user's post. "
      "1. Determine if the post genuinely aligns with the Target Group's academic field. "
      "2. If it belongs to a closely related but distinct field listed amongst the available similar platform groups, "
      "mark is_aligned as False and recommend the better group and assign it to suggested_group. "
      "3. Assign 1 to 3 tags from the Allowed Tags list ONLY to assigned_tags. Do not invent new tags."
    )

    user_prompt = f"""
Target Group: {insight_info.herd_name}
Group Scope: {insight_info.herd_description}
{allowed_tags}
{available_herds_str}

--- USER POST ---
Text: {insight_info.insight_text}
"""

    print(user_prompt)
    message = {"role": "user", "content": user_prompt}

    start = time.time()
    response = await self.ollama_client.chat(
      model="qwen2.5:3b",
      messages=[{"role": "system", "content": system_prompt}, message],
      keep_alive=-1,
      format=InsightAlignmentCheckResult.model_json_schema(),
      options={
        "num_ctx": 1536,
        "num_predict": 160,
        "temperature": 0.1,
      },
    )
    print(f"Load time:     {response['load_duration'] / 1e9:.2f}s")
    print(f"Prompt eval:   {response['prompt_eval_duration'] / 1e9:.2f}s")
    print(f"Generation:    {response['eval_duration'] / 1e9:.2f}s")
    print(time.time() - start)
    return InsightAlignmentCheckResult.model_validate_json(
      response.message.content
    )
