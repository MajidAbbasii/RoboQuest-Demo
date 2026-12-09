#nullable enable
using System;
using System.Collections.Generic;
using RoboQuest.Core.Recording;
using RoboQuest.Core.Validation;

namespace RoboQuest.Core.Domain
{
    /// <summary>Coordinates plan validation, execution permissions, human repair and episode events.</summary>
    public sealed class EpisodeWorkflow
    {
        private readonly string _episodeId;
        private readonly PickAndPlacePlanValidator _validator;
        private readonly PlanRevisionService _revisionService;
        private readonly EpisodeEventRecorder _recorder;
        private readonly EpisodeLifecycle _lifecycle = new EpisodeLifecycle();
        private ActionPlan? _activePlan;
        private bool _hasExecutionPermission;
        private int _validationReportSequence;

        public EpisodeState State => _lifecycle.State;
        public ActionPlan? ActivePlan => _activePlan;
        public EpisodeEventRecorder Recorder => _recorder;

        public EpisodeWorkflow(string episodeId, PickAndPlacePlanValidator validator, EpisodeEventRecorder recorder)
        {
            if (string.IsNullOrWhiteSpace(episodeId))
                throw new ArgumentException("Episode ID is required.", nameof(episodeId));

            _episodeId = episodeId;
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _revisionService = new PlanRevisionService(validator);
            _recorder = recorder ?? throw new ArgumentNullException(nameof(recorder));
            _recorder.Append(_episodeId, "episode_created", "system", string.Empty, 0,
                sourceComponent: nameof(EpisodeWorkflow));
        }

        public ValidationResult SubmitInitialPlan(ActionPlan? plan)
        {
            if (_lifecycle.State != EpisodeState.Draft)
                return ValidationResult.Reject("invalid_episode_state", "An initial plan can only be submitted in Draft state.");

            if (!_lifecycle.TryTransition(EpisodeState.ReadyForValidation))
                return ValidationResult.Reject("invalid_episode_transition", "Episode could not enter validation.");

            _recorder.Append(_episodeId, "plan_submitted", "human", string.Empty, plan == null ? 0 : plan.Revision,
                sourceComponent: nameof(EpisodeWorkflow), planId: plan == null ? null : CreatePlanId(plan.Revision));
            var validation = plan == null
                ? ValidationResult.Reject("invalid_plan", "Plan is missing.")
                : _validator.Validate(plan, _episodeId, plan.Revision);
            var validationReportId = CreateValidationReportId();
            if (!validation.Accepted)
            {
                _lifecycle.TryTransition(EpisodeState.Rejected);
                _hasExecutionPermission = false;
                var rejectedAction = plan == null ? null : FindActionForValidation(plan, validation);
                _recorder.Append(_episodeId, "plan_rejected", "validator", validation.ReasonCode, plan == null ? 0 : plan.Revision,
                    sourceComponent: plan == null ? nameof(EpisodeWorkflow) : nameof(PickAndPlacePlanValidator),
                    planId: plan == null ? null : CreatePlanId(plan.Revision),
                    actionId: rejectedAction == null ? null : rejectedAction.ActionId,
                    actionType: rejectedAction == null ? null : rejectedAction.Type.ToString(),
                    entityRefs: rejectedAction == null ? null : EntityRefsFor(rejectedAction),
                    evidence: BuildValidationEvidence(validation),
                    validationReportId: validationReportId,
                    validationStage: validation.Stage,
                    validationSeverity: validation.Severity,
                    validationRetryable: validation.Retryable,
                    validationCheckId: validation.CheckId,
                    validationExpected: validation.Expected,
                    validationObserved: validation.Observed,
                    robotStateSnapshot: validation.RobotStateSnapshot);
                return validation;
            }

            _activePlan = plan!;
            _hasExecutionPermission = true;
            _lifecycle.TryTransition(EpisodeState.Validated);
            _recorder.Append(_episodeId, "plan_validated", "validator", string.Empty, plan!.Revision,
                sourceComponent: nameof(PickAndPlacePlanValidator), planId: CreatePlanId(plan.Revision),
                validationReportId: validationReportId,
                validationStage: validation.Stage,
                validationSeverity: validation.Severity,
                validationRetryable: validation.Retryable,
                validationCheckId: validation.CheckId,
                validationExpected: validation.Expected,
                validationObserved: validation.Observed);
            return validation;
        }

        public bool BeginExecution()
        {
            if (!_hasExecutionPermission || _activePlan == null || _lifecycle.State != EpisodeState.Validated)
                return false;
            if (!_lifecycle.TryTransition(EpisodeState.Executing))
                return false;

            _recorder.Append(_episodeId, "execution_started", "robot", string.Empty, _activePlan.Revision,
                sourceComponent: nameof(EpisodeWorkflow), planId: CreatePlanId(_activePlan.Revision));
            return true;
        }

        public bool PauseForHumanRepair(string reasonCode)
        {
            if (_lifecycle.State != EpisodeState.Executing || _activePlan == null || !_lifecycle.TryTransition(EpisodeState.PausedForHumanRepair))
                return false;

            _hasExecutionPermission = false;
            _recorder.Append(_episodeId, "execution_paused_for_repair", "system", reasonCode, _activePlan.Revision,
                sourceComponent: nameof(EpisodeWorkflow), planId: CreatePlanId(_activePlan.Revision),
                evidence: new Dictionary<string, string> { ["pause_reason"] = reasonCode ?? string.Empty });
            return true;
        }

        public PlanRevisionResult SubmitHumanRepair(ActionCard[] correctedActions, int expectedCurrentRevision)
        {
            if ((_lifecycle.State != EpisodeState.PausedForHumanRepair && _lifecycle.State != EpisodeState.Rejected) || _activePlan == null)
                return PlanRevisionResult.Reject("repair_not_expected");
            if (expectedCurrentRevision != _activePlan.Revision)
                return PlanRevisionResult.Reject("stale_base_revision");
            if (!_lifecycle.TryTransition(EpisodeState.Revalidating))
                return PlanRevisionResult.Reject("invalid_episode_transition");

            _recorder.Append(_episodeId, "human_repair_submitted", "human", string.Empty, _activePlan.Revision + 1,
                sourceComponent: nameof(EpisodeWorkflow), planId: CreatePlanId(_activePlan.Revision + 1),
                entityRefs: EntityRefsFor(correctedActions));
            var result = _revisionService.CreateAndValidate(_activePlan, expectedCurrentRevision, correctedActions, _episodeId);
            if (!result.AcceptedForExecution)
            {
                _lifecycle.TryTransition(EpisodeState.Rejected);
                _hasExecutionPermission = false;
                var rejectedRevision = result.ProposedPlan == null ? _activePlan.Revision : result.ProposedPlan.Revision;
                var rejectionCode = result.Validation == null ? result.ReasonCode : result.Validation.ReasonCode;
                var validation = result.Validation;
                var rejectedAction = result.ProposedPlan == null || validation == null
                    ? null
                    : FindActionForValidation(result.ProposedPlan, validation);
                _recorder.Append(_episodeId, "repair_rejected", "validator", rejectionCode,
                    rejectedRevision, sourceComponent: validation == null ? nameof(PlanRevisionService) : nameof(PickAndPlacePlanValidator),
                    planId: CreatePlanId(rejectedRevision),
                    actionId: rejectedAction == null ? null : rejectedAction.ActionId,
                    actionType: rejectedAction == null ? null : rejectedAction.Type.ToString(),
                    entityRefs: rejectedAction == null ? null : EntityRefsFor(rejectedAction),
                    evidence: validation == null
                        ? new Dictionary<string, string> { ["reason_code"] = rejectionCode }
                        : BuildValidationEvidence(validation),
                    validationReportId: validation == null ? null : CreateValidationReportId(),
                    validationStage: validation?.Stage,
                    validationSeverity: validation?.Severity,
                    validationRetryable: validation?.Retryable,
                    validationCheckId: validation?.CheckId,
                    validationExpected: validation?.Expected,
                    validationObserved: validation?.Observed,
                    robotStateSnapshot: validation?.RobotStateSnapshot);
                return result;
            }

            if (result.ProposedPlan == null)
            {
                _lifecycle.TryTransition(EpisodeState.Rejected);
                _hasExecutionPermission = false;
                _recorder.Append(_episodeId, "repair_rejected", "validator", "validated_plan_missing", _activePlan.Revision,
                    sourceComponent: nameof(EpisodeWorkflow), planId: CreatePlanId(_activePlan.Revision),
                    evidence: new Dictionary<string, string> { ["reason_code"] = "validated_plan_missing" });
                return PlanRevisionResult.Reject("validated_plan_missing");
            }

            _activePlan = result.ProposedPlan;
            _hasExecutionPermission = true;
            _lifecycle.TryTransition(EpisodeState.Validated);
            _recorder.Append(_episodeId, "repair_validated", "validator", string.Empty, _activePlan.Revision,
                sourceComponent: nameof(PickAndPlacePlanValidator), planId: CreatePlanId(_activePlan.Revision),
                validationReportId: result.Validation == null ? null : CreateValidationReportId(),
                validationStage: result.Validation?.Stage,
                validationSeverity: result.Validation?.Severity,
                validationRetryable: result.Validation?.Retryable,
                validationCheckId: result.Validation?.CheckId,
                validationExpected: result.Validation?.Expected,
                validationObserved: result.Validation?.Observed);
            return result;
        }

        public bool Complete()
        {
            if (!_hasExecutionPermission || _activePlan == null || _lifecycle.State != EpisodeState.Executing)
                return false;
            if (!_lifecycle.TryTransition(EpisodeState.Completed))
                return false;

            _hasExecutionPermission = false;
            _recorder.Append(_episodeId, "episode_completed", "evaluator", string.Empty, _activePlan.Revision,
                sourceComponent: nameof(EpisodeWorkflow), planId: CreatePlanId(_activePlan.Revision));
            return true;
        }

        public bool Abort(string reasonCode)
        {
            if (!_lifecycle.TryTransition(EpisodeState.Aborted))
                return false;

            _hasExecutionPermission = false;
            var revision = _activePlan == null ? 0 : _activePlan.Revision;
            _recorder.Append(_episodeId, "episode_aborted", "system", reasonCode, revision,
                sourceComponent: nameof(EpisodeWorkflow), planId: revision == 0 ? null : CreatePlanId(revision),
                evidence: new Dictionary<string, string> { ["abort_reason"] = reasonCode ?? string.Empty });
            return true;
        }

        private string CreatePlanId(int revision) => _episodeId + ":plan:" + revision;

        private string CreateValidationReportId()
            => _episodeId + ":validation:" + (++_validationReportSequence).ToString(System.Globalization.CultureInfo.InvariantCulture);

        private static IReadOnlyDictionary<string, string> BuildValidationEvidence(ValidationResult validation)
        {
            var evidence = new SortedDictionary<string, string>(StringComparer.Ordinal);
            evidence["reason_code"] = validation.ReasonCode;
            evidence["validation_message"] = validation.Message;
            foreach (var pair in validation.Evidence)
                evidence[pair.Key] = pair.Value;
            return evidence;
        }

        private static ActionCard? FindActionForValidation(ActionPlan plan, ValidationResult validation)
        {
            var actions = plan.Actions;
            if (validation.Evidence.TryGetValue("action_id", out var actionId))
            {
                foreach (var action in actions)
                    if (action != null && action.ActionId == actionId) return action;
            }
            return validation.ReasonCode == "unreachable_pick_pose" && actions.Length > 0 ? actions[0] : null;
        }

        private static IReadOnlyList<string> EntityRefsFor(ActionCard action)
        {
            var refs = new List<string>();
            if (!string.IsNullOrWhiteSpace(action.ObjectInstanceId)) refs.Add(action.ObjectInstanceId);
            if (!string.IsNullOrWhiteSpace(action.TargetId) && action.TargetId != action.ObjectInstanceId) refs.Add(action.TargetId);
            return refs;
        }

        private static IReadOnlyList<string> EntityRefsFor(ActionCard[] actions)
        {
            var refs = new SortedSet<string>(StringComparer.Ordinal);
            if (actions != null)
            {
                foreach (var action in actions)
                {
                    if (action == null) continue;
                    if (!string.IsNullOrWhiteSpace(action.ObjectInstanceId)) refs.Add(action.ObjectInstanceId);
                    if (!string.IsNullOrWhiteSpace(action.TargetId)) refs.Add(action.TargetId);
                }
            }
            return new List<string>(refs).AsReadOnly();
        }
    }
}
