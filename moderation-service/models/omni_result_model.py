from pydantic import BaseModel

class OmniResultModel(BaseModel):
    is_flagged: bool
    categories: dict[str, float]
