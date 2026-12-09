#nullable enable
using System.Collections.Generic;
using System.Globalization;
using RoboQuest.Core.Domain;

namespace RoboQuest.Core.Validation
{
    public sealed class PickAndPlacePlanValidator
    {
        private static readonly ActionType[] RequiredSequence =
        {
            ActionType.Approach,
            ActionType.Grasp,
            ActionType.Lift,
            ActionType.Transfer,
            ActionType.Lower,
            ActionType.Release
        };

        private readonly IReachabilityChecker? _reachability;
        private readonly IRobotStateSnapshotProvider? _robotStateProvider;

        public PickAndPlacePlanValidator(
            IReachabilityChecker? reachability,
            IRobotStateSnapshotProvider? robotStateProvider = null)
        {
            _reachability = reachability;
            _robotStateProvider = robotStateProvider;
        }

        public ValidationResult Validate(ActionPlan? plan, string activeEpisodeId, int currentRevision)
        {
            if (plan == null)
                return Reject("invalid_plan", "Plan is missing.", "schema_identity", "plan_present", "null", true, "pnp.plan.present");
            if (string.IsNullOrWhiteSpace(activeEpisodeId) || plan.EpisodeId != activeEpisodeId)
                return Reject("episode_mismatch", "Plan does not belong to the active episode.", "episode_consistency",
                    activeEpisodeId, plan.EpisodeId, false, "pnp.plan.episode_match");
            if (plan.Revision != currentRevision)
                return Reject("stale_plan_revision", "Plan revision is stale.", "plan_freshness",
                    currentRevision.ToString(CultureInfo.InvariantCulture), plan.Revision.ToString(CultureInfo.InvariantCulture),
                    true, "pnp.plan.revision_current");

            var actions = plan.Actions;
            if (actions.Length != RequiredSequence.Length)
                return Reject("invalid_action_sequence", "Pick-and-place requires six ordered manipulation actions.",
                    "task_semantics", RequiredSequence.Length.ToString(CultureInfo.InvariantCulture),
                    actions.Length.ToString(CultureInfo.InvariantCulture), true, "pnp.plan.action_count");

            string? objectId = null;
            var actionIds = new HashSet<string>();
            for (var index = 0; index < RequiredSequence.Length; index++)
            {
                var action = actions[index];
                if (action == null || action.Type != RequiredSequence[index])
                    return Reject("invalid_action_sequence", "Action order does not match the pick-and-place template.",
                        "task_semantics", RequiredSequence[index].ToString(), action == null ? "null" : action.Type.ToString(),
                        true, "pnp.plan.action_order", new Dictionary<string, string>
                        {
                            ["action_index"] = index.ToString(CultureInfo.InvariantCulture)
                        });
                if (string.IsNullOrWhiteSpace(action.ActionId) || action.PlanRevision != plan.Revision)
                    return Reject("invalid_action_identity", "Every action needs an ID and the current plan revision.",
                        "identity_integrity", "non_empty_action_id_and_current_revision",
                        string.IsNullOrWhiteSpace(action.ActionId) ? "missing_action_id" : "stale_action_revision",
                        true, "pnp.action.identity", new Dictionary<string, string>
                        {
                            ["action_id"] = action.ActionId,
                            ["action_revision"] = action.PlanRevision.ToString(CultureInfo.InvariantCulture)
                        });
                if (!actionIds.Add(action.ActionId))
                    return Reject("duplicate_action_id", "Action IDs must be unique within the plan.",
                        "identity_integrity", "unique_action_id", action.ActionId, true, "pnp.action.unique_id");
                if (string.IsNullOrWhiteSpace(action.ObjectInstanceId))
                    return Reject("missing_entity_reference", "Every manipulation action must reference the box instance.",
                        "reference_integrity", "object_instance_id", "missing", true, "pnp.action.object_ref");
                if ((action.Type == ActionType.Transfer || action.Type == ActionType.Lower || action.Type == ActionType.Release)
                    && string.IsNullOrWhiteSpace(action.TargetId))
                    return Reject("missing_entity_reference", "Transfer, lower and release actions require a destination target.",
                        "reference_integrity", "target_id", "missing", true, "pnp.action.target_ref",
                        new Dictionary<string, string> { ["action_type"] = action.Type.ToString() });
                if (objectId == null)
                    objectId = action.ObjectInstanceId;
                else if (objectId != action.ObjectInstanceId)
                    return Reject("entity_mismatch", "All actions in this first scenario must reference the same box.",
                        "task_semantics", objectId, action.ObjectInstanceId, true, "pnp.plan.single_object",
                        new Dictionary<string, string> { ["action_id"] = action.ActionId });
            }

            var approach = actions[0];
            if (string.IsNullOrWhiteSpace(approach.PoseFrame))
                return Reject("invalid_pose_frame", "The pick approach pose must declare its coordinate frame.",
                    "pose_sanity", "non_empty_declared_coordinate_frame", "missing", true, "pnp.pick.pose_frame",
                    new Dictionary<string, string> { ["action_id"] = approach.ActionId });
            if (!approach.Pose.HasValue || !approach.Pose.Value.IsFinite)
                return Reject("invalid_pose", "The pick approach pose is missing or non-finite.",
                    "pose_sanity", "finite_xyz_position_in_metres", approach.Pose.HasValue ? "non_finite" : "missing",
                    true, "pnp.pick.pose_finite", new Dictionary<string, string>
                    {
                        ["action_id"] = approach.ActionId
                    });
            if (_reachability == null)
                return Reject("reachability_unavailable", "No validated reachability checker is available; execution is blocked.",
                    "robot_feasibility", "validated_reachability_checker_available", "unavailable",
                    false, "pnp.pick.reachability_service", severity: "critical");

            string evidence;
            if (!_reachability.IsReachable(approach.Pose.Value, out evidence))
            {
                var pose = approach.Pose.Value;
                var reachabilityMessage = evidence ?? "Reachability check rejected the pick pose.";
                var details = new Dictionary<string, string>
                {
                    ["pick_pose_x_m"] = pose.X.ToString("R", CultureInfo.InvariantCulture),
                    ["pick_pose_y_m"] = pose.Y.ToString("R", CultureInfo.InvariantCulture),
                    ["pick_pose_z_m"] = pose.Z.ToString("R", CultureInfo.InvariantCulture),
                    ["pick_pose_frame"] = approach.PoseFrame,
                    ["reachability_evidence"] = reachabilityMessage,
                    ["robot_adapter_invoked"] = "false"
                };
                return Reject("unreachable_pick_pose", reachabilityMessage, "robot_feasibility",
                    "pose_inside_validated_reachable_workspace", "unreachable", true,
                    "pnp.pick.reachability", details, "error", _robotStateProvider?.CaptureSnapshot());
            }

            return ValidationResult.Pass();
        }

        private static ValidationResult Reject(
            string reasonCode,
            string message,
            string stage,
            string expected,
            string observed,
            bool retryable,
            string checkId,
            IReadOnlyDictionary<string, string>? evidence = null,
            string severity = "error",
            RobotStateSnapshot? robotStateSnapshot = null)
        {
            return ValidationResult.Reject(reasonCode, message, stage, severity, retryable,
                checkId, expected, observed, evidence, robotStateSnapshot);
        }
    }
}
