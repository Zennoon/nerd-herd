from pydantic import BaseModel

class ClipResultModel(BaseModel):
    is_flagged: bool
    labels: list[str]