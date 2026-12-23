from detoxify import Detoxify
from models.insight_models import InsightNSFWCheckRequest
from models.detoxify_result_model import DetoxifyResultModel

class DetoxifyModerator:
    def __init__(self, flag_threshold: float = 0.5):
        self.detoxifier = Detoxify()
        if flag_threshold >= 0 and flag_threshold <= 1:
            self.flag_threshold = flag_threshold
        else:
            self.flag_threshold = 0.5

    def detect_text_nsfw(self, text: str) -> DetoxifyResultModel:
        result = self.detoxifier.predict(text)
        above_threshold = [(label, result[label]) for label in result if result[label] >= self.flag_threshold]
        sorted_result = sorted(above_threshold, key=lambda x: x[1], reverse=True)
        return DetoxifyResultModel(
            is_flagged=len(above_threshold) > 0,
            labels=sorted_result
        )