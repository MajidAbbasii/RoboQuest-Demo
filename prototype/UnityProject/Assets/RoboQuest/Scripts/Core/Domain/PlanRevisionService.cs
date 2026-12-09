using System;
using RoboQuest.Core.Validation;

namespace RoboQuest.Core.Domain
{
    /// <summary>Creates a new immutable plan revision after a human task-level repair.</summary>
    public sealed class PlanRevisionService
    {
        private readonly PickAndPlacePlanValidator _validator;

        public PlanRevisionService(PickAndPlacePlanValidator validator)
        {
            _validator = validator;
        }

        public PlanRevisionResult CreateAndValidate(
            ActionPlan currentPlan,
            int expectedCurrentRevision,
            ActionCard[] correctedActions,
            string activeEpisodeId)
        {
            if (currentPlan == null)
                return PlanRevisionResult.Reject("current_plan_missing");
            if (currentPlan.Revision != expectedCurrentRevision)
                return PlanRevisionResult.Reject("stale_base_revision");
            if (string.IsNullOrWhiteSpace(activeEpisodeId) || currentPlan.EpisodeId != activeEpisodeId)
                return PlanRevisionResult.Reject("episode_mismatch");
            if (correctedActions == null || correctedActions.Length == 0)
                return PlanRevisionResult.Reject("repair_actions_missing");
            if (_validator == null)
                return PlanRevisionResult.Reject("validator_unavailable");

            var nextRevision = checked(currentPlan.Revision + 1);
            var revisedActions = new ActionCard[correctedActions.Length];
            for (var index = 0; index < correctedActions.Length; index++)
            {
                var action = correctedActions[index];
                if (action == null)
                    return PlanRevisionResult.Reject("repair_action_missing");

                revisedActions[index] = new ActionCard(
                    action.ActionId,
                    action.Type,
                    action.ObjectInstanceId,
                    action.TargetId,
                    action.Pose,
                    nextRevision,
                    action.PoseFrame);
            }

            var revisedPlan = new ActionPlan(currentPlan.EpisodeId, nextRevision, revisedActions);
            var validation = _validator.Validate(revisedPlan, activeEpisodeId, nextRevision);
            return PlanRevisionResult.FromValidation(revisedPlan, validation);
        }
    }
}
