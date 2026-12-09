#nullable enable
using RoboQuest.Core.Validation;

namespace RoboQuest.Core.Domain
{
    public sealed class PlanRevisionResult
    {
        public bool AcceptedForExecution { get; }
        public ActionPlan? ProposedPlan { get; }
        public ValidationResult? Validation { get; }
        public string ReasonCode { get; }

        private PlanRevisionResult(bool acceptedForExecution, ActionPlan? proposedPlan, ValidationResult? validation, string reasonCode)
        {
            AcceptedForExecution = acceptedForExecution;
            ProposedPlan = proposedPlan;
            Validation = validation;
            ReasonCode = reasonCode;
        }

        public static PlanRevisionResult Reject(string reasonCode)
            => new PlanRevisionResult(false, null, null, reasonCode);

        public static PlanRevisionResult FromValidation(ActionPlan plan, ValidationResult validation)
            => new PlanRevisionResult(validation.Accepted, plan, validation, validation.ReasonCode);
    }
}
