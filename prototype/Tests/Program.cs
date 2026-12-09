using RoboQuest.Core.Domain;
using RoboQuest.Core.Recording;
using RoboQuest.Core.Tasks.PickAndPlace;
using RoboQuest.Core.Validation;
using System.Text.Json;
using System.IO;

var checks = new List<(string Name, Action Run)>
{
    ("reachable plan is accepted", ReachablePlanIsAccepted),
    ("unreachable pick is blocked with evidence", UnreachablePickIsBlocked),
    ("stale plan revision is rejected", StaleRevisionIsRejected),
    ("duplicate action IDs are rejected", DuplicateActionIdsAreRejected),
    ("release without a target is rejected", ReleaseWithoutTargetIsRejected),
    ("pick poses require an explicit coordinate frame", PickPoseRequiresCoordinateFrame),
    ("task success requires every postcondition", TaskSuccessRequiresEveryPostcondition),
    ("episode event sequence is append-only and ordered", EpisodeEventsAreOrdered),
    ("episode lifecycle enforces repair and terminal states", EpisodeLifecycleEnforcesTransitions),
    ("human repair creates a new validated immutable revision", HumanRepairCreatesValidatedRevision),
    ("invalid repair remains blocked from execution", InvalidRepairCannotExecute),
    ("stale repair base is rejected", StaleRepairBaseIsRejected),
    ("plan action collection cannot be mutated externally", PlanActionsAreDefensivelyCopied),
    ("workflow gates execution on validated plan", WorkflowGatesExecution),
    ("workflow records human repair and retry revisions", WorkflowRecordsRepairAndRetry),
    ("workflow blocks execution after rejected repair", WorkflowBlocksRejectedRepair),
    ("episode events export as valid ordered JSONL", EpisodeEventsExportAsJsonl),
    ("event metadata exports simulation time, provenance and linked references", EventMetadataExports),
    ("event metadata validates time and protects evidence snapshots", EventMetadataIsValidatedAndImmutable),
    ("validation findings retain stage, retryability and robot state snapshot", ValidationFindingsRetainRobotState),
    ("robot state snapshots validate units and preserve immutable joint values", RobotStateSnapshotsAreValidated),
    ("JSONL exporter safely escapes text and preserves Unicode", JsonlEscapesText),
    ("JSONL exporter rejects invalid event collections", JsonlRejectsInvalidCollections),
    ("JSONL file store writes UTF-8 snapshots and replaces them safely", JsonlFileStoreWritesSnapshots),
    ("JSONL file store rejects unsafe episode paths", JsonlFileStoreRejectsUnsafePaths),
    ("persistent recorder saves each appended event and rolls back failed writes", PersistentRecorderSavesOnAppend)
};

var failed = 0;
foreach (var check in checks)
{
    try
    {
        check.Run();
        Console.WriteLine($"PASS {check.Name}");
    }
    catch (Exception exception)
    {
        failed++;
        Console.WriteLine($"FAIL {check.Name}: {exception.Message}");
    }
}

Console.WriteLine($"RESULT: {checks.Count - failed}/{checks.Count} passed");
return failed == 0 ? 0 : 1;

static void ReachablePlanIsAccepted()
{
    var validator = new PickAndPlacePlanValidator(new FixedReachability(true));
    var result = validator.Validate(CreatePlan(1), "episode-001", 1);
    Assert(result.Accepted, result.Message);
}

static void UnreachablePickIsBlocked()
{
    var validator = new PickAndPlacePlanValidator(new FixedReachability(false));
    var result = validator.Validate(CreatePlan(1), "episode-001", 1);
    Assert(!result.Accepted, "Unreachable plan was accepted.");
    Assert(result.ReasonCode == "unreachable_pick_pose", "Unexpected reason code: " + result.ReasonCode);
    Assert(result.Message.Contains("test reachability evidence", StringComparison.Ordinal), "Reachability evidence was not retained.");
    Assert(result.Stage == "robot_feasibility" && result.Retryable, "Reachability failure stage/retryability metadata is incorrect.");
    Assert(result.Expected == "pose_inside_validated_reachable_workspace" && result.Observed == "unreachable", "Reachability expected/observed values are missing.");
    Assert(result.Evidence.ContainsKey("pick_pose_x_m"), "Pick pose evidence was not recorded.");
    Assert(result.Evidence["pick_pose_frame"] == "robot_base", "Pick pose coordinate frame was not recorded.");
}

static void StaleRevisionIsRejected()
{
    var validator = new PickAndPlacePlanValidator(new FixedReachability(true));
    var result = validator.Validate(CreatePlan(1), "episode-001", 2);
    Assert(!result.Accepted && result.ReasonCode == "stale_plan_revision", "Stale plan was not rejected.");
}

static void DuplicateActionIdsAreRejected()
{
    var plan = CreatePlan(1);
    var actions = plan.Actions.ToArray();
    actions[1] = new ActionCard(actions[0].ActionId, actions[1].Type, actions[1].ObjectInstanceId, actions[1].TargetId, actions[1].Pose, 1, actions[1].PoseFrame);
    var validator = new PickAndPlacePlanValidator(new FixedReachability(true));
    var result = validator.Validate(new ActionPlan("episode-001", 1, actions), "episode-001", 1);
    Assert(!result.Accepted && result.ReasonCode == "duplicate_action_id", "Duplicate action IDs were not rejected.");
}

static void ReleaseWithoutTargetIsRejected()
{
    var plan = CreatePlan(1);
    var actions = plan.Actions.ToArray();
    actions[5] = new ActionCard("action-6", ActionType.Release, "box-001", string.Empty, null, 1, "robot_base");
    var validator = new PickAndPlacePlanValidator(new FixedReachability(true));
    var result = validator.Validate(new ActionPlan("episode-001", 1, actions), "episode-001", 1);
    Assert(!result.Accepted && result.ReasonCode == "missing_entity_reference", "Release without a target was not rejected.");
}

static void PickPoseRequiresCoordinateFrame()
{
    var actions = CreatePlan(1).Actions;
    actions[0] = new ActionCard("action-1", ActionType.Approach, "box-001", "target-001",
        new Position3(0.35, 0.1, 0.12), 1, string.Empty);
    var result = new PickAndPlacePlanValidator(new FixedReachability(true))
        .Validate(new ActionPlan("episode-001", 1, actions), "episode-001", 1);
    Assert(!result.Accepted && result.ReasonCode == "invalid_pose_frame", "Pose without a coordinate frame was accepted.");
    Assert(result.Expected == "non_empty_declared_coordinate_frame" && result.Observed == "missing", "Missing-frame evidence was incomplete.");
}

static void TaskSuccessRequiresEveryPostcondition()
{
    var evaluator = new PickAndPlaceEvaluator();
    var incomplete = new PickAndPlaceSnapshot { IsGrasped = true, WasLifted = true, WasTransferred = true, WasReleased = true, IsInsideTarget = false };
    var failed = evaluator.Evaluate(incomplete);
    Assert(!failed.Accepted && failed.ReasonCode == "target_region_mismatch", "Out-of-target placement was incorrectly accepted.");
    incomplete.IsInsideTarget = true;
    Assert(evaluator.Evaluate(incomplete).Accepted, "Valid placement did not pass.");
}

static void EpisodeEventsAreOrdered()
{
    var recorder = new EpisodeEventRecorder();
    var first = recorder.Append("episode-001", "plan_submitted", "human", string.Empty, 1);
    var second = recorder.Append("episode-001", "plan_rejected", "validator", "unreachable_pick_pose", 1);
    Assert(first.Sequence == 1 && second.Sequence == 2, "Event sequence is not strictly increasing.");
    Assert(recorder.Events.Count == 2, "An event was not retained.");
}

static void EpisodeLifecycleEnforcesTransitions()
{
    var lifecycle = new EpisodeLifecycle();
    Assert(!lifecycle.TryTransition(EpisodeState.Executing), "Draft episode skipped validation.");
    Assert(lifecycle.TryTransition(EpisodeState.ReadyForValidation), "Draft did not enter validation.");
    Assert(lifecycle.TryTransition(EpisodeState.Validated), "Valid plan was not accepted.");
    Assert(lifecycle.TryTransition(EpisodeState.Executing), "Validated plan did not start execution.");
    Assert(lifecycle.TryTransition(EpisodeState.PausedForHumanRepair), "Execution did not pause for repair.");
    Assert(lifecycle.TryTransition(EpisodeState.Revalidating), "Repair did not enter revalidation.");
    Assert(lifecycle.TryTransition(EpisodeState.Validated), "Corrected plan was not accepted.");
    Assert(lifecycle.TryTransition(EpisodeState.Executing), "Corrected plan did not resume execution.");
    Assert(lifecycle.TryTransition(EpisodeState.Completed), "Episode did not complete.");
    Assert(!lifecycle.TryTransition(EpisodeState.Aborted), "Completed episode was not terminal.");
}

static void HumanRepairCreatesValidatedRevision()
{
    var originalActions = CreatePlan(1).Actions;
    originalActions[0] = new ActionCard("action-1", ActionType.Approach, "box-001", "target-001", new Position3(0.9, 0.1, 0.12), 1, "robot_base");
    var original = new ActionPlan("episode-001", 1, originalActions);
    var repairedActions = original.Actions;
    repairedActions[0] = new ActionCard("action-1", ActionType.Approach, "box-001", "target-001", new Position3(0.35, 0.1, 0.12), 1, "robot_base");

    var service = new PlanRevisionService(new PickAndPlacePlanValidator(new XBoundedReachability(0.6)));
    var result = service.CreateAndValidate(original, 1, repairedActions, "episode-001");

    Assert(result.AcceptedForExecution, result.Validation == null ? result.ReasonCode : result.Validation.Message);
    var revisedPlan = result.ProposedPlan ?? throw new InvalidOperationException("Repair did not produce a candidate plan.");
    Assert(revisedPlan.Revision == 2, "Repair did not create revision 2.");
    Assert(revisedPlan.Actions.All(action => action.PlanRevision == 2), "Not all action cards were stamped with the new revision.");
    Assert(revisedPlan.Actions[0].PoseFrame == original.Actions[0].PoseFrame, "Pose coordinate frame was not preserved across plan revisions.");
    var originalPose = original.Actions[0].Pose;
    Assert(original.Revision == 1 && originalPose.HasValue && originalPose.Value.X == 0.9, "Original plan was mutated by repair.");
}

static void InvalidRepairCannotExecute()
{
    var original = CreatePlan(1);
    var invalidActions = original.Actions;
    invalidActions[0] = new ActionCard("action-1", ActionType.Grasp, "box-001", "target-001", null, 1, "robot_base");
    var service = new PlanRevisionService(new PickAndPlacePlanValidator(new FixedReachability(true)));
    var result = service.CreateAndValidate(original, 1, invalidActions, "episode-001");

    Assert(!result.AcceptedForExecution, "Invalid repaired plan was marked executable.");
    Assert(result.ProposedPlan != null && result.ProposedPlan.Revision == 2, "Rejected proposal was not retained for diagnosis.");
    Assert(result.Validation != null && result.Validation.ReasonCode == "invalid_action_sequence", "Invalid repair reason was not retained.");
}

static void StaleRepairBaseIsRejected()
{
    var original = CreatePlan(1);
    var service = new PlanRevisionService(new PickAndPlacePlanValidator(new FixedReachability(true)));
    var result = service.CreateAndValidate(original, 2, original.Actions, "episode-001");
    Assert(!result.AcceptedForExecution && result.ReasonCode == "stale_base_revision", "Stale repair base was not rejected.");
    Assert(result.ProposedPlan == null, "A stale repair unexpectedly produced a candidate plan.");
}

static void PlanActionsAreDefensivelyCopied()
{
    var source = CreatePlan(1).Actions;
    var plan = new ActionPlan("episode-001", 1, source);
    source[0] = null!;
    var exposed = plan.Actions;
    exposed[1] = null!;
    Assert(plan.Actions.All(action => action != null), "External array mutation changed the stored plan.");
}

static void WorkflowGatesExecution()
{
    var recorder = new EpisodeEventRecorder();
    var workflow = new EpisodeWorkflow("episode-001", new PickAndPlacePlanValidator(new FixedReachability(false)), recorder);
    var validation = workflow.SubmitInitialPlan(CreatePlan(1));

    Assert(!validation.Accepted, "Unreachable plan passed workflow validation.");
    Assert(workflow.State == EpisodeState.Rejected, "Workflow did not enter Rejected state.");
    Assert(!workflow.BeginExecution(), "Workflow allowed execution of a rejected plan.");
    var rejection = recorder.Events.SingleOrDefault(item => item.EventType == "plan_rejected");
    Assert(rejection != null, "Plan rejection was not recorded.");
    Assert(rejection!.SourceComponent == nameof(PickAndPlacePlanValidator), "Validator provenance was not recorded.");
    Assert(rejection.PlanId == "episode-001:plan:1", "Rejected plan reference was not recorded.");
    Assert(rejection.ActionId == "action-1" && rejection.ActionType == "Approach", "Unreachable pick action reference was not recorded.");
    Assert(rejection.EntityRefs.Contains("box-001"), "Rejected action entity reference was not recorded.");
    Assert(rejection.Evidence.ContainsKey("validation_message"), "Validation evidence was not attached to rejection.");
}

static void WorkflowRecordsRepairAndRetry()
{
    var recorder = new EpisodeEventRecorder();
    var validator = new PickAndPlacePlanValidator(new XBoundedReachability(0.6));
    var repairWorkflow = new EpisodeWorkflow("episode-002", validator, recorder);
    Assert(repairWorkflow.SubmitInitialPlan(CreatePlan(1, "episode-002")).Accepted, "Reachable baseline plan was rejected.");
    Assert(repairWorkflow.BeginExecution(), "Validated plan did not begin execution.");
    Assert(repairWorkflow.PauseForHumanRepair("unreachable_pick_pose"), "Execution did not pause for repair.");
    var corrected = CreatePlan(1, "episode-002").Actions;
    corrected[0] = new ActionCard("action-1", ActionType.Approach, "box-001", "target-001", new Position3(0.3, 0.1, 0.12), 1, "robot_base");
    var repair = repairWorkflow.SubmitHumanRepair(corrected, 1);
    Assert(repair.AcceptedForExecution, "Corrected plan was not validated.");
    var activePlan = repairWorkflow.ActivePlan ?? throw new InvalidOperationException("Workflow lost its active plan.");
    Assert(activePlan.Revision == 2, "Workflow did not activate revision 2.");
    Assert(repairWorkflow.BeginExecution(), "Validated repaired plan could not retry.");
    Assert(repairWorkflow.Complete(), "Repaired episode did not complete.");

    var types = recorder.Events.Select(item => item.EventType).ToArray();
    var repairSubmittedIndex = Array.IndexOf(types, "human_repair_submitted");
    var repairValidatedIndex = Array.IndexOf(types, "repair_validated");
    var firstExecutionIndex = Array.IndexOf(types, "execution_started");
    var retryExecutionIndex = Array.IndexOf(types, "execution_started", firstExecutionIndex + 1);
    Assert(repairSubmittedIndex < repairValidatedIndex, "Repair event order is incorrect.");
    Assert(firstExecutionIndex < repairSubmittedIndex && repairValidatedIndex < retryExecutionIndex, "Retry began before repair validation.");
    Assert(types.Contains("episode_completed"), "Completion event was not recorded.");
    var repairSubmitted = recorder.Events.Single(item => item.EventType == "human_repair_submitted");
    Assert(repairSubmitted.PlanId == "episode-002:plan:2", "Repair event does not reference its proposed plan revision.");
    Assert(repairSubmitted.EntityRefs.Contains("box-001") && repairSubmitted.EntityRefs.Contains("target-001"), "Repair event entity references are incomplete.");
}

static void WorkflowBlocksRejectedRepair()
{
    var recorder = new EpisodeEventRecorder();
    var workflow = new EpisodeWorkflow("episode-003", new PickAndPlacePlanValidator(new FixedReachability(true)), recorder);
    Assert(workflow.SubmitInitialPlan(CreatePlan(1, "episode-003")).Accepted, "Baseline plan was rejected.");
    Assert(workflow.BeginExecution(), "Baseline execution did not start.");
    Assert(workflow.PauseForHumanRepair("scripted_failure"), "Episode did not pause.");

    var invalid = CreatePlan(1).Actions;
    invalid[0] = new ActionCard("action-1", ActionType.Grasp, "box-001", "target-001", null, 1, "robot_base");
    var result = workflow.SubmitHumanRepair(invalid, 1);
    Assert(!result.AcceptedForExecution, "Invalid repair was accepted.");
    Assert(workflow.State == EpisodeState.Rejected, "Invalid repair did not reject the workflow.");
    Assert(!workflow.BeginExecution(), "Workflow allowed retry after rejected repair.");
    Assert(recorder.Events.Any(item => item.EventType == "repair_rejected"), "Rejected repair was not recorded.");

    var corrected = CreatePlan(1, "episode-003").Actions;
    corrected[0] = new ActionCard("action-1", ActionType.Approach, "box-001", "target-001", new Position3(0.25, 0.1, 0.12), 1, "robot_base");
    var secondAttempt = workflow.SubmitHumanRepair(corrected, 1);
    Assert(secondAttempt.AcceptedForExecution, "A corrected second repair attempt was not accepted.");
    Assert(workflow.State == EpisodeState.Validated, "Second repair did not return workflow to Validated state.");
    Assert(workflow.BeginExecution(), "Workflow did not allow retry after the corrected repair passed validation.");
}

static void EpisodeEventsExportAsJsonl()
{
    var recorder = new EpisodeEventRecorder();
    recorder.Append("episode-jsonl", "episode_created", "system", string.Empty, 0);
    recorder.Append("episode-jsonl", "plan_rejected", "validator", "unreachable_pick_pose", 1);
    var jsonl = new EpisodeJsonlExporter().Export("episode-jsonl", recorder.Events);
    var lines = jsonl.Split('\n');

    Assert(lines.Length == 2, "JSONL did not contain exactly one line per event.");
    using var first = JsonDocument.Parse(lines[0]);
    using var second = JsonDocument.Parse(lines[1]);
    Assert(first.RootElement.GetProperty("sequence_index").GetInt64() == 1, "First sequence index is incorrect.");
    Assert(second.RootElement.GetProperty("sequence_index").GetInt64() == 2, "Second sequence index is incorrect.");
    Assert(second.RootElement.GetProperty("reason_code").GetString() == "unreachable_pick_pose", "Reason code was not exported.");
    Assert(first.RootElement.GetProperty("reason_code").ValueKind == JsonValueKind.Null, "Empty reason code should be JSON null.");
    Assert(second.RootElement.GetProperty("event_id").GetString() == "episode-jsonl:event:2", "Deterministic event ID is incorrect.");
    Assert(first.RootElement.GetProperty("simulation_time").ValueKind == JsonValueKind.Null, "Missing simulation time must remain null, not be fabricated.");
    Assert(first.RootElement.GetProperty("validation").ValueKind == JsonValueKind.Null, "Missing validation metadata must remain null.");
    Assert(first.RootElement.GetProperty("robot_state_snapshot").ValueKind == JsonValueKind.Null, "Missing robot state must remain null, not be fabricated.");
}

static void EventMetadataExports()
{
    var recorder = new EpisodeEventRecorder();
    recorder.Append(
        "episode-metadata", "validation_check", "validator", "unreachable_pick_pose", 2,
        simulationTimeSeconds: 2.45,
        sourceComponent: "ConstraintValidationService",
        planId: "episode-metadata:plan:2",
        actionId: "action-approach-01",
        actionType: "Approach",
        entityRefs: new[] { "box-001", "target-001" },
        evidence: new Dictionary<string, string>
        {
            ["observed"] = "outside_validated_workspace",
            ["check_id"] = "reachability-01",
            ["expected"] = "pose_in_validated_workspace"
        });

    var jsonl = new EpisodeJsonlExporter().Export("episode-metadata", recorder.Events);
    using var parsed = JsonDocument.Parse(jsonl);
    var root = parsed.RootElement;
    Assert(root.GetProperty("schema_version").GetString() == "0.3-draft", "Unexpected event schema version.");
    Assert(root.GetProperty("simulation_time").GetDouble() == 2.45, "Simulation time was not exported accurately.");
    Assert(root.GetProperty("source_component").GetString() == "ConstraintValidationService", "Source component was not exported.");
    Assert(root.GetProperty("plan_ref").GetProperty("plan_id").GetString() == "episode-metadata:plan:2", "Plan reference was not exported.");
    Assert(root.GetProperty("plan_ref").GetProperty("revision").GetInt32() == 2, "Plan revision reference is incorrect.");
    Assert(root.GetProperty("action_ref").GetProperty("action_id").GetString() == "action-approach-01", "Action reference was not exported.");
    Assert(root.GetProperty("action_ref").GetProperty("action_type").GetString() == "Approach", "Action type was not exported.");
    Assert(root.GetProperty("entity_refs").GetArrayLength() == 2, "Entity references were not exported.");
    var evidence = root.GetProperty("evidence");
    Assert(evidence.GetProperty("check_id").GetString() == "reachability-01", "Structured evidence was not exported.");
    var keys = evidence.EnumerateObject().Select(property => property.Name).ToArray();
    Assert(keys.SequenceEqual(new[] { "check_id", "expected", "observed" }), "Evidence properties are not emitted deterministically.");
}

static void EventMetadataIsValidatedAndImmutable()
{
    var invalidTimeRejected = false;
    try { new EpisodeEventRecorder().Append("episode-time", "tick", "system", string.Empty, 0, simulationTimeSeconds: double.NaN); }
    catch (ArgumentOutOfRangeException) { invalidTimeRejected = true; }
    Assert(invalidTimeRejected, "Non-finite simulation time was accepted.");

    var evidence = new Dictionary<string, string> { ["check"] = "passed" };
    var entities = new List<string> { "box-001" };
    var recorder = new EpisodeEventRecorder();
    var item = recorder.Append("episode-immutable", "validation_check", "validator", string.Empty, 1,
        sourceComponent: "PlanValidator", planId: "episode-immutable:plan:1",
        actionId: "action-1", actionType: "Approach", entityRefs: entities, evidence: evidence);
    evidence["check"] = "changed";
    entities[0] = "changed-entity";
    Assert(item.Evidence["check"] == "passed", "Evidence was mutable after event creation.");
    Assert(item.EntityRefs[0] == "box-001", "Entity references were mutable after event creation.");

    var incompleteActionRefRejected = false;
    try { recorder.Append("episode-immutable", "bad_ref", "system", string.Empty, 1, actionId: "action-only"); }
    catch (ArgumentException) { incompleteActionRefRejected = true; }
    Assert(incompleteActionRefRejected, "An incomplete action reference was accepted.");

    var incompleteValidationRejected = false;
    try { recorder.Append("episode-immutable", "bad_validation", "validator", string.Empty, 1, validationStage: "robot_feasibility"); }
    catch (ArgumentException) { incompleteValidationRejected = true; }
    Assert(incompleteValidationRejected, "An incomplete validation report was accepted.");
}

static void ValidationFindingsRetainRobotState()
{
    var joints = new Dictionary<string, double>
    {
        ["joint_1"] = 0.1,
        ["joint_2"] = -0.2
    };
    var snapshot = new RobotStateSnapshot(
        "xarm6-profile-test", "robot_base", 2.45, joints,
        new Position3(0.12, -0.08, 0.31), "open", "action-1");
    var provider = new FixedRobotStateSnapshotProvider(snapshot);
    var validator = new PickAndPlacePlanValidator(new FixedReachability(false), provider);
    var recorder = new EpisodeEventRecorder();
    var workflow = new EpisodeWorkflow("episode-validation", validator, recorder);
    var result = workflow.SubmitInitialPlan(CreatePlan(1, "episode-validation"));

    Assert(!result.Accepted, "Unreachable plan was accepted.");
    var rejection = recorder.Events.Single(item => item.EventType == "plan_rejected");
    Assert(rejection.ValidationReportId == "episode-validation:validation:1", "Validation report ID is missing or unstable.");
    Assert(rejection.ValidationStage == "robot_feasibility", "Validation stage was not attached to the event.");
    Assert(rejection.ValidationSeverity == "error" && rejection.ValidationRetryable == true, "Validation severity/retryability was not attached.");
    Assert(rejection.ValidationCheckId == "pnp.pick.reachability", "Validation check ID was not attached.");
    Assert(rejection.ValidationExpected == "pose_inside_validated_reachable_workspace" && rejection.ValidationObserved == "unreachable", "Validation comparison was not attached.");
    Assert(rejection.RobotStateSnapshot != null, "Robot state snapshot was not attached to the failure event.");
    Assert(rejection.RobotStateSnapshot!.JointPositionsRadians.Count == 2, "Robot joint positions were lost.");

    var jsonl = new EpisodeJsonlExporter().Export("episode-validation", recorder.Events);
    var lines = jsonl.Split('\n');
    using var exported = JsonDocument.Parse(lines.Single(line => line.Contains("plan_rejected", StringComparison.Ordinal)));
    var root = exported.RootElement;
    var validation = root.GetProperty("validation");
    Assert(validation.GetProperty("report_id").GetString() == rejection.ValidationReportId, "Validation report reference was not serialized.");
    Assert(validation.GetProperty("retryable").GetBoolean(), "Retryability was not serialized.");
    Assert(validation.GetProperty("expected").GetString() == "pose_inside_validated_reachable_workspace", "Expected condition was not serialized.");
    var state = root.GetProperty("robot_state_snapshot");
    Assert(state.GetProperty("robot_profile_id").GetString() == "xarm6-profile-test", "Robot profile was not serialized.");
    Assert(state.GetProperty("coordinate_frame").GetString() == "robot_base", "Robot coordinate frame was not serialized.");
    Assert(state.GetProperty("joint_positions_rad").GetProperty("joint_1").GetDouble() == 0.1, "Joint state was not serialized in radians.");
    Assert(state.GetProperty("tcp_position_m").GetProperty("z").GetDouble() == 0.31, "TCP position was not serialized in metres.");
}

static void RobotStateSnapshotsAreValidated()
{
    var joints = new Dictionary<string, double> { ["joint_1"] = 0.25 };
    var snapshot = new RobotStateSnapshot("xarm6-test", "robot_base", jointPositionsRadians: joints);
    joints["joint_1"] = 1.5;
    Assert(snapshot.JointPositionsRadians["joint_1"] == 0.25, "Joint state snapshot was mutable after construction.");

    var nonFiniteJointRejected = false;
    try { new RobotStateSnapshot("xarm6-test", "robot_base", jointPositionsRadians: new Dictionary<string, double> { ["joint_1"] = double.NaN }); }
    catch (ArgumentException) { nonFiniteJointRejected = true; }
    Assert(nonFiniteJointRejected, "Non-finite joint position was accepted.");

    var invalidTcpRejected = false;
    try { new RobotStateSnapshot("xarm6-test", "robot_base", tcpPositionMetres: new Position3(double.PositiveInfinity, 0, 0)); }
    catch (ArgumentException) { invalidTcpRejected = true; }
    Assert(invalidTcpRejected, "Non-finite TCP position was accepted.");
}

static void JsonlEscapesText()
{
    var recorder = new EpisodeEventRecorder();
    recorder.Append("episode-fa", "diagnosis_submitted", "human \"reviewer\"", "خطای\nنمونه\\کد", 3);
    var jsonl = new EpisodeJsonlExporter().Export("episode-fa", recorder.Events);
    using var parsed = JsonDocument.Parse(jsonl);
    var root = parsed.RootElement;
    Assert(root.GetProperty("actor").GetString() == "human \"reviewer\"", "Quotes were not escaped correctly.");
    Assert(root.GetProperty("reason_code").GetString() == "خطای\nنمونه\\کد", "Unicode, newline or backslash was not preserved.");
}

static void JsonlRejectsInvalidCollections()
{
    var exporter = new EpisodeJsonlExporter();
    var emptyRejected = false;
    try { exporter.Export("episode-001", Array.Empty<EpisodeEvent>()); }
    catch (ArgumentException) { emptyRejected = true; }
    Assert(emptyRejected, "Empty episode export was accepted.");

    var mixedRejected = false;
    try
    {
        exporter.Export("episode-001", new[]
        {
            new EpisodeEvent(1, "episode-001", "created", "system", string.Empty, 0),
            new EpisodeEvent(2, "episode-002", "created", "system", string.Empty, 0)
        });
    }
    catch (ArgumentException) { mixedRejected = true; }
    Assert(mixedRejected, "Mixed-episode events were accepted.");

    var sequenceRejected = false;
    try
    {
        exporter.Export("episode-001", new[]
        {
            new EpisodeEvent(1, "episode-001", "created", "system", string.Empty, 0),
            new EpisodeEvent(3, "episode-001", "completed", "system", string.Empty, 0)
        });
    }
    catch (ArgumentException) { sequenceRejected = true; }
    Assert(sequenceRejected, "Non-contiguous event sequence was accepted.");
}

static void JsonlFileStoreWritesSnapshots()
{
    var root = Path.Combine(Path.GetTempPath(), "roboquest-jsonl-tests", Guid.NewGuid().ToString("N"));
    try
    {
        var recorder = new EpisodeEventRecorder();
        recorder.Append("episode-file-01", "episode_started", "system", string.Empty, 0);
        var store = new EpisodeJsonlFileStore(root);
        var path = store.SaveSnapshot("episode-file-01", recorder.Events);
        Assert(File.Exists(path), "JSONL output file was not created.");

        var firstBytes = File.ReadAllBytes(path);
        Assert(firstBytes.Length > 3 && !(firstBytes[0] == 0xEF && firstBytes[1] == 0xBB && firstBytes[2] == 0xBF), "UTF-8 BOM should not be written.");
        var firstText = File.ReadAllText(path, new System.Text.UTF8Encoding(false));
        Assert(firstText.EndsWith("\n", StringComparison.Ordinal), "JSONL file must end with a newline.");
        using (var firstRecord = JsonDocument.Parse(firstText.TrimEnd('\n')))
            Assert(firstRecord.RootElement.GetProperty("sequence_index").GetInt64() == 1, "First snapshot contains the wrong event.");

        recorder.Append("episode-file-01", "episode_completed", "system", string.Empty, 0);
        var secondPath = store.SaveSnapshot("episode-file-01", recorder.Events);
        Assert(path == secondPath, "Snapshot path changed between saves.");
        var lines = File.ReadAllLines(secondPath, new System.Text.UTF8Encoding(false));
        Assert(lines.Length == 2, "Updated snapshot did not contain the complete two-event history.");
        using var lastRecord = JsonDocument.Parse(lines[1]);
        Assert(lastRecord.RootElement.GetProperty("event_type").GetString() == "episode_completed", "Updated snapshot is missing the latest event.");
        Assert(!Directory.GetFiles(Path.GetDirectoryName(path)!, "*.tmp").Any(), "Temporary files were not cleaned up.");
        Assert(!Directory.GetFiles(Path.GetDirectoryName(path)!, "*.bak").Any(), "Backup files were not cleaned up after a successful replacement.");
    }
    finally
    {
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }
}

static void JsonlFileStoreRejectsUnsafePaths()
{
    var root = Path.Combine(Path.GetTempPath(), "roboquest-jsonl-path-tests", Guid.NewGuid().ToString("N"));
    var store = new EpisodeJsonlFileStore(root);
    var rejected = false;
    try { store.GetEventsFilePath("..\\outside"); }
    catch (ArgumentException) { rejected = true; }
    Assert(rejected, "Path traversal episode ID was accepted.");
}

static void PersistentRecorderSavesOnAppend()
{
    var root = Path.Combine(Path.GetTempPath(), "roboquest-recorder-tests", Guid.NewGuid().ToString("N"));
    var blockedRoot = Path.Combine(Path.GetTempPath(), "roboquest-recorder-blocked", Guid.NewGuid().ToString("N"));
    try
    {
        var recorder = new EpisodeEventRecorder("episode-auto-save", new EpisodeJsonlFileStore(root));
        recorder.Append("episode-auto-save", "episode_started", "system", string.Empty, 0);
        var path = Path.Combine(root, "episodes", "episode-auto-save", "events.jsonl");
        Assert(File.Exists(path), "First append did not persist an event file.");
        recorder.Append("episode-auto-save", "episode_completed", "system", string.Empty, 0);
        Assert(File.ReadAllLines(path).Length == 2, "Second append did not persist the complete event history.");

        var mismatchRejected = false;
        try { recorder.Append("different-episode", "unexpected", "system", string.Empty, 0); }
        catch (ArgumentException) { mismatchRejected = true; }
        Assert(mismatchRejected, "Persistent recorder accepted an event from another episode.");

        Directory.CreateDirectory(Path.GetDirectoryName(blockedRoot)!);
        File.WriteAllText(blockedRoot, "not a directory");
        var failingRecorder = new EpisodeEventRecorder("episode-write-fails", new EpisodeJsonlFileStore(blockedRoot));
        var writeFailed = false;
        try { failingRecorder.Append("episode-write-fails", "episode_started", "system", string.Empty, 0); }
        catch (IOException) { writeFailed = true; }
        catch (UnauthorizedAccessException) { writeFailed = true; }
        Assert(writeFailed, "A persistence failure was not surfaced.");
        Assert(failingRecorder.Events.Count == 0, "Failed persistence left an unpersisted event in memory.");
    }
    finally
    {
        if (Directory.Exists(root)) Directory.Delete(root, true);
        if (File.Exists(blockedRoot)) File.Delete(blockedRoot);
        var blockedParent = Path.GetDirectoryName(blockedRoot);
        if (blockedParent != null && Directory.Exists(blockedParent) && !Directory.EnumerateFileSystemEntries(blockedParent).Any())
            Directory.Delete(blockedParent);
    }
}

static ActionPlan CreatePlan(int revision, string episodeId = "episode-001")
{
    var types = new[] { ActionType.Approach, ActionType.Grasp, ActionType.Lift, ActionType.Transfer, ActionType.Lower, ActionType.Release };
    var actions = types.Select((type, index) => new ActionCard(
        "action-" + (index + 1), type, "box-001", "target-001",
        index == 0 ? new Position3(0.35, 0.1, 0.12) : null, revision, "robot_base")).ToArray();
    return new ActionPlan(episodeId, revision, actions);
}

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

sealed class FixedReachability : IReachabilityChecker
{
    private readonly bool _reachable;
    public FixedReachability(bool reachable) => _reachable = reachable;
    public bool IsReachable(Position3 pickPosition, out string evidence)
    {
        evidence = _reachable ? "test pose inside test workspace" : "test reachability evidence: pose outside validated set";
        return _reachable;
    }
}

sealed class XBoundedReachability : IReachabilityChecker
{
    private readonly double _maximumX;
    public XBoundedReachability(double maximumX) => _maximumX = maximumX;
    public bool IsReachable(Position3 pickPosition, out string evidence)
    {
        var reachable = pickPosition.X <= _maximumX;
        evidence = reachable ? "test pose inside bounded test region" : "test pose exceeds bounded test region";
        return reachable;
    }
}

sealed class FixedRobotStateSnapshotProvider : IRobotStateSnapshotProvider
{
    private readonly RobotStateSnapshot _snapshot;
    public FixedRobotStateSnapshotProvider(RobotStateSnapshot snapshot) => _snapshot = snapshot;
    public RobotStateSnapshot CaptureSnapshot() => _snapshot;
}
