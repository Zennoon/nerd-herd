from pydantic import BaseModel

class DetoxifyResultModel(BaseModel):
    is_flagged: bool
    labels: list[tuple[str, float]]