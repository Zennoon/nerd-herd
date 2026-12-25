import base64

from openai import AsyncOpenAI

from models.insight_models import HerdNSFWCheckRequest, InsightNSFWCheckRequest, NoteNSFWCheckRequest
from models.omni_result_model import OmniResultModel


class OmniModerator:
  def __init__(self):
    self.client = AsyncOpenAI()

  async def detect_herd_nsfw(
    self, herd_info: HerdNSFWCheckRequest
  ) -> OmniResultModel:
    inputs = [
      {"type": "text", "text": f"{herd_info.herd_text}"},
    ]
    if herd_info.herd_image:
      await herd_info.herd_image.seek(0)
      image_bytes = await herd_info.herd_image.read()
      base64_encoded_image = base64.b64encode(image_bytes).decode("utf-8")
      image_uri = f"data:{herd_info.herd_image.content_type};base64,{base64_encoded_image}"
      inputs.append({"type": "image_url", "image_url": {"url": image_uri}})

    response = await self.client.moderations.create(
      model="omni-moderation-latest", input=inputs
    )

    result = response.results[0]
    categories_dict = result.categories.to_dict()
    category_scores_dict = result.category_scores.to_dict()
    flagged_categories = {
      category: category_scores_dict[category]
      for category in categories_dict
      if categories_dict[category] is True
    }

    return OmniResultModel(
      is_flagged=result.flagged, categories=flagged_categories
    )

  async def detect_insight_nsfw(
    self, insight_info: InsightNSFWCheckRequest
  ) -> OmniResultModel:
    image_uri = None
    if insight_info.insight_image:
      image_bytes = await insight_info.insight_image.read()
      base64_encoded_image = base64.b64encode(image_bytes).decode("utf-8")
      image_uri = f"data:{insight_info.insight_image.content_type};base64,{base64_encoded_image}"
    response = await self.client.moderations.create(
      model="omni-moderation-latest",
      input=[
        {"type": "image_url", "image_url": {"url": image_uri}},
        {"type": "text", "text": f"{insight_info.insight_text}"},
      ],
    )

    result = response.results[0]
    categories_dict = result.categories.to_dict()
    category_scores_dict = result.category_scores.to_dict()
    flagged_categories = {
      category: category_scores_dict[category]
      for category in categories_dict
      if categories_dict[category] is True
    }

    return OmniResultModel(
      is_flagged=result.flagged, categories=flagged_categories
    )

  async def detect_note_nsfw(self, note_info: NoteNSFWCheckRequest):
    response = await self.client.moderations.create(
      model="omni-moderation-latest",
      input=[
        {"type": "text", "text": f"{note_info.note_text}"},
      ],
    )

    result = response.results[0]
    categories_dict = result.categories.to_dict()
    category_scores_dict = result.category_scores.to_dict()
    flagged_categories = {
      category: category_scores_dict[category]
      for category in categories_dict
      if categories_dict[category] is True
    }

    return OmniResultModel(
      is_flagged=result.flagged, categories=flagged_categories
    )    
