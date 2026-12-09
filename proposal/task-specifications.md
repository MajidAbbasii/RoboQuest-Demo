# RoboQuest — Task Specifications and Acceptance Tests

**Status:** Design baseline v0.1. These specifications define the proposed funded scope; they are not evidence of implemented or validated Unity behaviour.

## Shared design rules

- One simulated robotic-arm embodiment is used for all three task families.
- Every task uses the same episode lifecycle: initial human plan → robot execution → scripted failure and observable evidence → human diagnosis and natural-language explanation → task-specific correction → autonomous validation/replanning/retry → final outcome.
- The human edits task-level plans and parameters; the human does not directly steer robot joints.
- Failures are deterministic planning/task-constraint cases. The robot pauses or rejects an unsafe action rather than deliberately performing a hazardous motion or relying on random physics accidents.
- The canonical ActionCard catalogue in `technical-architecture.md` distinguishes task-planning directives (`assign_destination`, `set_order`, `place_on`) from executable manipulation actions (`approach`, `grasp`, `lift`, `transfer`, `lower`, `release`). Plan directives configure task intent; only validated manipulation actions reach the robot adapter.
- Exact geometric tolerances, IK thresholds, placement margins, and stability intervals must be measured after the robot model and Unity physics setup are selected.
- All task regions and object poses use the provisional shared robot-base coordinate convention and candidate work envelope in `technical-architecture.md`; those bounds must be replaced by the measured IK/collision-validated workspace before task acceptance tests are frozen.
- Use the provisional shared object library in `technical-architecture.md`: a 60 mm pick-and-place box, 40 mm sorting cubes, 40 mm stacking blocks, labelled open-top bins and marked target regions. These are blockout dimensions only until gripper clearance, bin entry and placement stability are tested.
- Use the versioned prefab/instance contract in `technical-architecture.md`: sorting and stacking share the same 40 mm cube prefab; task semantics are instance metadata; every episode object has its own stable instance ID. Trigger overlap alone is not proof of successful placement.
- Follow the proposed single-scene hierarchy in `technical-architecture.md`: shared systems, one robot, environment, active task content, UI and cameras have separate roots; switching tasks replaces only `ActiveTask` content and configuration.
- Follow the mission execution lifecycle and component-authority rules in `technical-architecture.md`: the orchestrator owns state transitions, validated high-level actions are the only commands accepted by the robot adapter, task evaluators determine success, and every plan revision/repair/retry is recorded as a linked event.
- Use the proposed component interface contracts in `technical-architecture.md`: all requests are episode-scoped, plan changes use a base revision, execution references a passing validation report, and explicit response/error outcomes are recorded. Exact runtime DTOs remain a Stage 1 implementation decision.
- Use the canonical ActionCard catalogue, common field envelope, parameter/unit rules and task plan templates in `technical-architecture.md`. The card catalogue is a design baseline; parameter ranges, serialized DTOs and physical execution remain subject to Stage 1 implementation and calibration.
- Apply the staged validation rules and per-card preconditions/postconditions in `technical-architecture.md`; use the versioned reason-code vocabulary and minimum evidence fields in `dataset-specification.md`. A failed pre-dispatch check blocks dispatch, an unexpected runtime fault is not relabelled as a scripted task failure, and evaluator postconditions determine actual success.

## Task 1 — Pick-and-place

### Objective

Pick one box from a marked source region and place it inside a marked target region.

### Initial plan and execution

The user arranges or confirms the sequence `approach → grasp → lift → transfer → lower → release`. The robot checks reachability and applicable joint/workspace constraints, then executes the plan.

### Scripted failure

The initial box pick pose is outside the arm's validated reachable set. The planner records the pose, failed reachability/IK check and reason code. It rejects or pauses the attempted motion before unsafe execution.

### Human diagnosis and repair

The user selects `unreachable_pick_pose`, explains why the selected pose cannot be reached, and either moves the box into a feasible region or revises the pick pose. The user confirms the revised plan and selects Retry. The robot rechecks constraints and autonomously replans.

### Success conditions

1. The gripper successfully grasps and lifts the box.
2. The box is transported without being dropped.
3. The box is released inside the marked target region.
4. The episode contains all required plan, execution, failure, diagnosis, explanation, repair, retry and outcome events.

### Acceptance tests

- A reachable baseline completes and satisfies all four success conditions.
- A fixed scripted unreachable-pick configuration triggers the expected failure label and evidence.
- An unreachable pick pose is rejected before robot dispatch and records `unreachable_pick_pose` with pose/frame, arm-profile and IK evidence; the corrected pose must be revalidated against the current plan revision.
- A valid human correction permits the robot to complete the task autonomously.
- An invalid correction remains rejected with a recorded reason; it must not be scored as a successful recovery.
- Repeated runs with the same build, seed and scene configuration produce the expected failure category at the agreed repeatability threshold.

## Task 2 — Sorting

### Objective

Sort a small set of two or three objects into labelled bins using a simple, explicitly configured attribute, initially colour. Attribute labels are provided by the simulation scenario; computer-vision recognition is not a dependency.

### Initial plan and execution

The task presents the objects and destination bins. The user confirms an object-to-bin mapping and the corresponding pick/place sequence. The robot executes the mapping one object at a time.

### Scripted failure

One object is deliberately mapped to the wrong destination bin. Before releasing the object, the task-goal checker compares its configured attribute with the selected bin and detects a mismatch. The episode records object ID, expected bin, selected bin and mismatch reason. The robot pauses before the incorrect release.

### Human diagnosis and repair

The user selects `object_destination_mismatch`, explains the incorrect mapping, changes the destination assignment/action card and selects Retry. The robot validates the corrected mapping and autonomously resumes or repeats the affected transfer.

### Success conditions

1. Every object is assigned to a destination.
2. Every object is released inside the bin matching its configured attribute.
3. No object remains unassigned or is placed in a mismatched bin.
4. The episode records the original and revised mappings, mismatch evidence, diagnosis, explanation, retry trace and final outcome.

### Acceptance tests

- A valid mapping sorts all objects correctly.
- A fixed wrong-bin mapping triggers the expected mismatch label and evidence before release.
- A wrong `assign_destination` mapping is detected by the task evaluator at the pre-release goal gate; the corresponding `release` is blocked and `destination_mismatch` is recorded with object, attribute, expected-bin and selected-bin evidence.
- A valid corrected mapping completes sorting without a mismatched placement.
- An invalid mapping remains rejected and is recorded as an unsuccessful recovery.
- The same configured wrong-bin case is repeatable under the same build, seed and scene configuration.

## Task 3 — Stacking / ordered placement

### Objective

Place three simple blocks in a specified order or simple stack. The task defines the required placement order and the support/dependency relation between blocks.

### Initial plan and execution

The user arranges or confirms a sequence of `approach → grasp → lift → transfer → lower → release` actions, with explicit `place_on` targets and precedence/dependency constraints. The robot validates the sequence before executing each placement.

### Scripted failure

The initial plan violates a deterministic precedence or support constraint—for example, it attempts to place an upper block before its required base. A task-constraint checker identifies the violated dependency before an unsafe release and records the affected blocks and rule. The core failure does not depend on unstable contact physics.

### Human diagnosis and repair

The user selects `stack_order_or_support_violation`, explains the invalid order/dependency, revises the sequence or `place_on` relation and selects Retry. The robot validates the corrected sequence and executes it autonomously.

### Success conditions

1. All blocks are placed in the specified order and supported configuration.
2. Each block is within its defined placement region.
3. The completed stack remains within the defined stability/validation interval, once that interval is measured and set for the selected physics configuration.
4. The episode records the invalid plan, violated constraint, diagnosis, explanation, revised sequence, retry and final outcome.

### Acceptance tests

- A valid sequence creates the specified stack and satisfies the placement/support checks.
- A fixed invalid-order case triggers the expected constraint label and evidence before release.
- A cyclic dependency or premature placement is rejected before the affected release and records `dependency_cycle` or `stack_order_violation`, with the relevant block IDs and dependency-graph evidence.
- A valid corrected order completes the stack.
- An invalid corrected order remains rejected and is recorded as an unsuccessful recovery.
- The same configured invalid-order case is repeatable under the same build, seed and scene configuration.

## Cross-task gameplay modes

Mission progression and the detailed tutorial scripts/hint ladders are specified in `mission-and-tutorial-design.md`. The task specifications below remain authoritative for task constraints and success conditions; tutorial content cannot change evaluator rules.

### Guided/tutorial mode

- Step-by-step instructions and explanations of action cards.
- Hints identify the next relevant planning step without silently editing the user's plan.
- A worked baseline precedes the user's repair attempt.
- The episode records which hints were shown and when.

### Challenge/recovery mode

- Reduced hints and no automatic plan correction.
- The user creates or confirms the plan, diagnoses the scripted failure and submits a repair.
- The task seed and scenario configuration can be held constant for comparisons between sessions.
- The episode records assistance level and any hint requests.

## Environment variation matrix

| Variation dimension | Pick-and-place | Sorting | Stacking |
|---|---|---|---|
| Scene/workspace layout | At least two documented layouts where supported by the selected arm | At least two documented bin arrangements | At least two documented goal-stack/layout configurations |
| Object initial pose | Normal reachable pose and validated workspace-boundary case | Multiple source poses for the objects | Multiple block start poses |
| Goal placement | Alternative target-region positions | Alternative bin positions/order | Alternative stack base/goal positions |
| Obstacle | Optional only after collision validation | Optional only after collision validation | Optional only after collision validation |

Every configuration must have a stable task/scenario ID, seed, robot/scene configuration reference, initial conditions, and acceptance test. Obstacle scenes are a stretch objective; the three task families do not depend on them.

## Episode data fields specific to each task

- **Pick-and-place:** source/target IDs, object pose, pick pose, reachability/IK result, grasp/lift/transfer/release states, and target-region validation.
- **Sorting:** object attribute label, object-to-bin mapping before and after repair, expected/selected bin IDs, mismatch evidence, and per-object placement result.
- **Stacking:** block IDs, requested order, `place_on` relations, precedence/support constraints, violated rule, revised sequence, and final placement/support validation.
- **All tasks:** initial and revised human plans, robot execution events, failure label/evidence, diagnosis category, natural-language explanation, repair action, retry trace, outcome, scenario seed, software/schema versions and validation status.

## Evaluation and feedback rules

Use the three-axis evaluation model in `dataset-specification.md`: human reasoning/recovery contribution, robot/task execution, and dataset/episode quality. These are reported independently; no single combined score may turn an unsafe execution or failed task into a pass.

For all three task families:

- Record diagnosis correctness against the machine-generated failure evidence and the task's controlled diagnosis label.
- Review the human explanation for causal correctness and consistency with evidence. Do not score grammar, spelling, accent or writing style; automated text scoring alone is not sufficient.
- Validate the repair against the actual task constraint before retry. A repair that is relevant but still invalid must remain distinguishable from a valid repair that later encounters an execution fault.
- Show feedback on the specific diagnosis, explanation, evidence and repair dimensions. Preserve component scores and rubric version in the episode record.
- Report robot safety gates and each task postcondition separately. A correctly blocked unsafe/unreachable action is a positive safety-gate result, even if the task has not yet completed.
- Record hints, assistance mode, retries, action count and simulation time as context. Do not penalise hint use or use speed as a primary score in the initial version.

Task-specific evaluation targets are listed in the dataset specification. The rubric is provisional and must be piloted, reviewed for language/accessibility bias, and calibrated before any claim of user learning or general reasoning improvement.

Evaluation must preserve the distinction between human contribution, robot/task execution and dataset quality. For each task, feedback should identify the exact diagnosis evidence, explanation rationale, repair validation and task postconditions. A valid human repair does not turn a later robot fault into task success; likewise, a correctly blocked unsafe action is a positive constraint-gate result but not a completed mission. Guided and challenge results are reported with their hint/assistance context and are not pooled without a documented study design. No public leaderboard or validated learning/intelligence claim is part of the initial scope.

## Deferred / stretch scope

- A second robot embodiment is not part of the core funded scope.
- Unstable-grasp simulation is deferred; the core failure cases use deterministic reachability or task-constraint checks.
- Tool use (for example a pusher or fixture) and obstacle-based recovery are stretch objectives only, after the three core tasks are implemented and validated.
- The proposal makes no claim of sim-to-real validation or computer-vision perception; object attributes and task labels are configured by the simulation scenario.
