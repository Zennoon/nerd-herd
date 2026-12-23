import io
from urllib.request import urlopen

import torch
from fastapi import HTTPException, UploadFile
from fastapi.concurrency import run_in_threadpool
from PIL import Image, UnidentifiedImageError
from transformers import CLIPModel, CLIPProcessor

from clip_labels import CLIP_EXPLICIT_LABELS, CLIP_SOFT_LABELS
from models.clip_result_model import ClipResultModel
from models.insight_models import InsightNSFWCheckRequest


class ClipModerator:
  def __init__(self):
    self.device = "cuda" if torch.cuda.is_available() else "cpu"
    model_id = "openai/clip-vit-base-patch32"
    self.model = CLIPModel.from_pretrained(model_id).to(self.device)
    self.processor = CLIPProcessor.from_pretrained(model_id)
    self.model.eval()
    self.all_labels = list(CLIP_EXPLICIT_LABELS) + list(CLIP_SOFT_LABELS)
    self.text_inputs = self.processor(
      text=self.all_labels, return_tensors="pt", padding=True
    ).to(self.device)

  def classify_image(self, image: Image.Image):
    image_inputs = self.processor(images=image, return_tensors="pt").to(
      self.device
    )

    with torch.no_grad():
      image_outputs = self.model.get_image_features(**image_inputs)
      text_outputs = self.model.get_text_features(**self.text_inputs)

      if hasattr(image_outputs, "pooler_output"):
        image_features = image_outputs.pooler_output
      else:
        image_features = image_outputs

      if hasattr(text_outputs, "pooler_output"):
        text_features = text_outputs.pooler_output
      else:
        text_features = text_outputs

      image_features = image_features / image_features.norm(
        dim=-1, keepdim=True
      )
      text_features = text_features / text_features.norm(dim=-1, keepdim=True)

      similarities = (100.0 * image_features @ text_features.T).softmax(dim=-1)
      return similarities

  async def detect_image_context(
    self, image: UploadFile | None
  ) -> ClipResultModel:
    if not image:
      return None

    await image.seek(0)
    image_contents = await image.read()
    try:
      image = Image.open(io.BytesIO(image_contents))
      image = image.convert("RGB")
    except UnidentifiedImageError as e:
      print(e)
      raise HTTPException(
        status_code=400, detail="Uploaded file is not a valid image."
      )

    similarities = await run_in_threadpool(self.classify_image, image)
    top_3_indices = torch.topk(similarities[0], k=3).indices.tolist()

    top_3_labels = [self.all_labels[idx] for idx in top_3_indices]
    return ClipResultModel(
      is_flagged=top_3_labels[0] in CLIP_EXPLICIT_LABELS, labels=top_3_labels
    )
