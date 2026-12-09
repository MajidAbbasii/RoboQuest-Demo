using RoboQuest.Core.Validation;

namespace RoboQuest.Core.Tasks.PickAndPlace
{
    public sealed class PickAndPlaceSnapshot
    {
        public bool IsGrasped { get; set; }
        public bool WasLifted { get; set; }
        public bool WasTransferred { get; set; }
        public bool WasReleased { get; set; }
        public bool IsInsideTarget { get; set; }
    }

    public sealed class PickAndPlaceEvaluator
    {
        public ValidationResult Evaluate(PickAndPlaceSnapshot state)
        {
            if (state == null)
                return ValidationResult.Reject("missing_task_state", "Task state is unavailable.");
            if (!state.IsGrasped || !state.WasLifted || !state.WasTransferred || !state.WasReleased)
                return ValidationResult.Reject("incomplete_manipulation", "The box has not completed every manipulation stage.");
            if (!state.IsInsideTarget)
                return ValidationResult.Reject("target_region_mismatch", "The released box is outside the target region.");
            return ValidationResult.Pass("Pick-and-place postconditions satisfied.");
        }
    }
}
