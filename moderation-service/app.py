from contextlib import asynccontextmanager
from typing import Annotated

from dotenv import load_dotenv
from fastapi import FastAPI, Form
from models.insight_models import (
  HerdNSFWCheckRequest,
  InsightAlignmentCheckRequest,
  InsightNSFWCheckRequest,
  NoteNSFWCheckRequest,
)
from moderators.alignment_moderator import AlignmentModerator
from moderators.clip_moderator import ClipModerator
from moderators.detoxify_moderator import DetoxifyModerator
from moderators.omni_moderator import OmniModerator

load_dotenv()

alignment_moderator = AlignmentModerator()
omni_moderator = OmniModerator()
clip_moderator = ClipModerator()
detoxify_moderator = DetoxifyModerator()


@asynccontextmanager
async def lifespan(app: FastAPI):
  await alignment_moderator.ping_model()
  yield


app = FastAPI(lifespan=lifespan)


@app.post("/herds/detect_nsfw")
async def detect_herd_nsfw(
  herd_info: Annotated[
    HerdNSFWCheckRequest, Form(media_type="multipart/form-data")
  ],
):
  print(herd_info)
  omni_result = await omni_moderator.detect_herd_nsfw(herd_info)
  clip_result = await clip_moderator.detect_image_context(herd_info.herd_image)
  detoxify_result = detoxify_moderator.detect_text_nsfw(herd_info.herd_text)
  return {"omni": omni_result, "clip": clip_result, "detoxify": detoxify_result}


@app.post("/insights/check_alignment")
async def check_insight_alignment(
  insight_info: Annotated[
    InsightAlignmentCheckRequest, Form(media_type="multipart/form-data")
  ],
):
  result = await alignment_moderator.check_insight_alignment(insight_info)
  return result


@app.post("/insights/detect_nsfw")
async def detect_insight_nsfw(
  insight_info: Annotated[
    InsightNSFWCheckRequest, Form(media_type="multipart/form-data")
  ],
):
  omni_result = await omni_moderator.detect_insight_nsfw(insight_info)
  clip_result = await clip_moderator.detect_image_context(
    insight_info.insight_image
  )
  detoxify_result = detoxify_moderator.detect_text_nsfw(
    insight_info.insight_text
  )
  return {"omni": omni_result, "clip": clip_result, "detoxify": detoxify_result}


@app.post("/notes/detect_nsfw")
async def detect_note_nsfw(
  note_info: Annotated[
    NoteNSFWCheckRequest, Form(media_type="multipart/form-data")
  ],
):
  omni_result = await omni_moderator.detect_note_nsfw(note_info)
  detoxify_result = detoxify_moderator.detect_text_nsfw(note_info.note_text)
  return {"omni": omni_result, "detoxify": detoxify_result}
