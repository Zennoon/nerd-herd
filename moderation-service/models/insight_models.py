from dataclasses import dataclass
from pydantic import BaseModel, BeforeValidator, Field
from typing import Annotated, Any, List, Optional
from fastapi import File, Form, UploadFile

def parse_comma_separated(value: Any) -> list[str]:
  if isinstance(value, list) and len(value) == 1 and isinstance(value[0], str):
    return [item.strip() for item in value[0].split(",") if item.strip()]
  if isinstance(value, str):
    return [item.strip() for item in value.split(",") if item.strip()]
  return value

CommaSeparatedList = Annotated[list[str], BeforeValidator(parse_comma_separated)]

class HerdNSFWCheckRequest(BaseModel):
   herd_text: str
   herd_image: UploadFile | None = None


class InsightNSFWCheckRequest(BaseModel):
    insight_text: str
    insight_image: UploadFile | None = None


class NoteNSFWCheckRequest(BaseModel):
   note_text = str


class InsightAlignmentCheckRequest(BaseModel):
    herd_name: str
    herd_description: str
    insight_text: str
    similar_herds_names: CommaSeparatedList = []
    herd_topics: CommaSeparatedList = []


class InsightAlignmentCheckResult(BaseModel):
    reasoning: str = Field(
        description="A concise 1-sentence explanation (max 20 words) of why the post does or does not fit."
    )
    is_aligned: bool = Field(
        description="True if the post text clearly belongs to the target group's academic field."
    )
    confidence_score: float = Field(
        description="Confidence from 0.0 to 1.0 that the post belongs in the target group."
    )
    suggested_group: Optional[str] = Field(
        default=None,
        description="If is_aligned is False, suggest a better-fitting academic field/group from the provided similar groups. Otherwise null."
    )
    assigned_tags: List[str] = Field(
        description="1 to 3 tags selected STRICTLY from the Allowed Tags list that best match the post."
    )
