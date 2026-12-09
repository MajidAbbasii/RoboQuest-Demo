# RoboQuest — Shared Technical Architecture and Action-Card Design

**Document status:** Selected design baseline v0.2; technical validation pending  
**Scope:** Three task families, one simulated robotic-arm embodiment  
**Relationship to proposal:** Design specification for the planned Unity implementation; not evidence of an already implemented system.

## 1. Architecture goals and boundaries

The architecture is intended to let pick-and-place, sorting, and stacking/ordered placement reuse the same interaction, planning, validation, execution, and data-capture workflow. Task-specific behaviour belongs in task definitions and evaluators rather than being duplicated in the user interface or robot-control code.

The initial implementation will be a self-contained Unity application with one selected simulated arm. The planner will be deterministic and rule-based so that its decisions, rejected actions, and failure reasons can be inspected and reproduced. The architecture will not depend on a language model, computer-vision pipeline, external robotics service, GRAIL API, or access to GRAIL infrastructure.

The design separates supervisory task planning from low-level motion execution. Users arrange or confirm high-level action cards, diagnose a recorded failure, and submit a repair. The robot/simulation execution component remains responsible for translating validated actions into arm motion. Users do not directly steer joints as part of the core interaction.

## 2. Logical components

| Component | Responsibility | Explicit boundary |
|---|---|---|
| Game and interaction UI | Present missions, action cards, scene state, hints, diagnosis prompts, repair controls and feedback. | Does not implement task rules, IK, or episode-data policy. |
| Episode orchestrator | Own the Plan–Execute–Fail–Diagnose–Repair–Validate lifecycle and coordinate component calls. | Does not decide task-specific success by UI state. |
| Task definitions and evaluators | Define each task goal, required objects/targets, task constraints, scripted failure and success checks. | One evaluator per task family; shared lifecycle remains common. |
| Action-card planner | Build, order and revise parameterised high-level action sequences. | Produces supervisory actions, not joint trajectories. |
| Plan and constraint validator | Check action parameters, preconditions, task constraints and robot/workspace feasibility before execution. | A failed validation blocks the relevant action; it does not silently alter the user's plan. |
| Robot execution adapter | Translate accepted high-level actions into the selected arm's motion/grasp operations and report execution state. | One arm profile is in core scope; the adapter is a modular boundary, not a claim of multi-robot support. |
| Unity simulation adapter | Provide scene/object state, physics interactions, robot state and supported collision queries. | Collision-dependent features are enabled only if the selected model and geometry support reliable checks. |
| Event and episode recorder | Append timestamped plan, validation, execution, failure, annotation, repair and outcome events. | Human input and robot-generated events remain distinguishable. |
| Data validator and exporter | Validate required fields/order/references and export versioned episode records. | Export is portable and self-contained; external platform integration is optional and access-dependent. |
| Evaluation and benchmark runner | Replay fixed scenario configurations and calculate task/recovery metrics. | Reports simulated benchmark results, not physical-robot or sim-to-real performance. |

## 3. Shared data model

The following are logical records. Their exact C# types, serialisation details and field constraints will be frozen during Stage 1 after the exact Unity editor patch is pinned and the selected arm/importer combination passes its compatibility smoke test. The dataset-level envelope, event contract, task extensions, outcome semantics and validation requirements are detailed in `dataset-specification.md`.

| Record | Minimum responsibility and fields |
|---|---|
| `RobotProfile` | Selected arm model/version, joint and workspace limits, end-effector/gripper configuration, coordinate-frame convention and supported validation capabilities. |
| `SceneConfiguration` | Scenario ID, deterministic seed, scene/layout version, object and destination IDs, initial poses, relevant attributes and physics configuration reference. |
| `TaskDefinition` | Task-family ID, goal, required entities, task-specific constraints, success evaluator and scripted-failure configuration. |
| `ActionCard` | Stable action type/ID, parameter values, target/entity references, preconditions, expected effects, applicable task(s), and validation outcome/reason where evaluated. |
| `ActionPlan` | Ordered action-card instances, task/episode reference, plan revision number, author/source (human or planner), and validation status. |
| `ConstraintCheck` | Check type, subject/action, expected and observed values, pass/fail result, reason code and evidence reference. |
| `ExecutionEvent` | Event ID, simulation timestamp, action ID, event type, actor/source, relevant state references and execution result. |
| `FailureRecord` | Failure category, triggering action/check, observable evidence, violated rule, simulation timestamp and whether execution was paused/blocked. |
| `HumanAnnotation` | Selected diagnosis category, natural-language explanation, annotation timestamp and assistance/hint context. |
| `RecoveryPlan` | Human repair operation, changed action/parameter/dependency, revised plan reference and retry request. |
| `EpisodeResult` | Task-specific success checks, final outcome, retry count, validation status and references to all plan/event/annotation records. |

Every episode will also carry dataset, episode, scenario, build, robot-profile and schema identifiers. Exact field names and serialisation will be specified in a versioned schema and data dictionary; this table is a conceptual contract, not a final JSON schema.

## 4. Action-card contract

An action card is a parameterised, high-level operation that a user can place in a plan. It is not a raw joint command. Each card must expose enough information for the planner, validator, robot adapter and episode recorder to interpret the same action consistently.

**Required logical fields:**

- `action_id` and `action_type`;
- `parameters`, including referenced object, source, destination, pose or relation as applicable;
- `preconditions` that must hold before the action is accepted;
- `expected_effects` used to check the resulting state;
- `task_context` or applicability information;
- validation status and machine-readable rejection reason when checked;
- plan revision and provenance (human-authored, human-confirmed or system-generated).

### Shared manipulation vocabulary

| Action card | Typical parameters | Core validation examples |
|---|---|---|
| `approach` | object/target ID, approach pose or direction | Target exists; pose is within the supported workspace and orientation limits. |
| `grasp` | object ID, grasp configuration | Object is available; gripper configuration is supported; grasp preconditions hold. |
| `lift` | object ID, lift offset/pose | Object is grasped; lift target is valid. |
| `transfer` | held object ID, destination/waypoint | Object is held; destination is valid; supported path/workspace checks pass. |
| `lower` | object ID, destination pose/region | Destination exists; placement pose is valid. |
| `release` | object ID, destination ID/region | Object is held; task-specific destination/support checks pass before release. |

### Task-specific cards and plan data

- **Sorting:** `assign_destination` records the object ID, configured attribute, selected bin ID and expected bin mapping. The task evaluator checks the mapping before the release action.
- **Stacking:** `place_on` records the upper block and its intended support block; `set_order` or an equivalent dependency relation records precedence. The task evaluator checks that required supports and predecessor placements exist before release.
- **Pick-and-place:** the shared manipulation cards refer to a source object and target region; the reachability check evaluates the configured pick pose against the selected arm profile.

Cards may be reordered or parameter-edited only through the plan editor. A task evaluator can reject a card or sequence with an explicit reason code. The system must preserve the original plan and record each revised plan as a new revision; it must not overwrite the failed attempt.

### Canonical action-card catalogue

The initial core catalogue is deliberately small. It separates **plan directives** (which configure task intent and do not move the arm) from **executable manipulation actions** (which the robot adapter may execute after validation). A plan directive is evaluated by the task planner/evaluator and is never sent to the robot adapter as a motion command.

| Card type | Kind | Required parameters | Preconditions | Expected effect / postcondition |
|---|---|---|---|---|
| `assign_destination` | Plan directive — sorting | `object_instance_id`, `attribute_name`, `attribute_value`, `destination_bin_id` | Object and bin belong to active scenario; attribute is defined; bin is an allowed destination. | Versioned mapping exists for the object; evaluator can compare it with the configured correct mapping. |
| `set_order` | Plan directive — stacking | `upper_block_id`, `predecessor_block_id`, `sequence_index` | Both blocks exist and differ; relation does not create a dependency cycle; index is valid. | An explicit ordering dependency is added to the plan revision. |
| `place_on` | Plan directive — stacking | `upper_block_id`, `support_block_id`, `placement_relation` | Both blocks exist and differ; support relation is allowed by task definition; no cycle or impossible self-support. | Desired support relation is recorded and checked before the corresponding release. |
| `approach` | Executable | `target_entity_id`, `approach_pose`, `pose_frame`, `approach_profile_id` | Target exists; pose/frame/profile are valid; pose is within validated robot workspace and applicable clearance checks pass. | End effector reaches the accepted pre-grasp/pre-place pose within calibrated tolerance. |
| `grasp` | Executable | `object_instance_id`, `grasp_candidate_id`, `gripper_command` | Object is available; end effector is at a valid grasp pose; gripper command and grasp candidate are supported. | Object is attached/held according to the calibrated grasp-state test; no unsupported attachment shortcut is treated as physical success. |
| `lift` | Executable | `object_instance_id`, `lift_distance`, `direction_frame` | Object is held; lift distance and direction are valid; resulting pose passes workspace checks. | Object is raised by the requested amount while remaining held. |
| `transfer` | Executable | `object_instance_id`, `destination_id`, optional `waypoint_ids` | Object is held; destination/waypoints exist; destination approach is feasible; enabled path/collision checks pass. | Held object reaches the destination approach region. |
| `lower` | Executable | `object_instance_id`, `destination_id`, `placement_pose`, `pose_frame` | Object is held; destination and pose are valid; task-specific support/assignment checks pass. | Object reaches the pre-release placement pose. |
| `release` | Executable | `object_instance_id`, `destination_id`, `release_command` | Object is held; destination and task-specific goal constraints pass immediately before release. | Gripper releases object; evaluator subsequently checks actual placement, destination correctness or support/stability. |

The catalogue does not include raw joint-position, joint-velocity, torque, arbitrary trajectory, or direct physics-teleport cards. Those are outside the user-facing planning API. The adapter may use appropriate internal motion primitives to realise an accepted high-level card, subject to the selected arm and validated controller.

### Common ActionCard field contract

Every card instance uses the following logical envelope; task-specific parameter objects are discriminated by `action_type` and schema version:

| Field | Requirement and meaning |
|---|---|
| `action_id` | Required stable unique ID for this card instance within the episode; never derived from its display label or list position. |
| `action_type` | Required value from the versioned catalogue above. |
| `card_schema_version` | Required version of the card/parameter contract. |
| `parameters` | Required typed parameter object; only fields allowed for the selected `action_type` are accepted. |
| `task_id` / `episode_id` | Required context references; task must match the active episode. |
| `entity_refs` | Required list of stable instance/fixture/target IDs referenced by the card; each must resolve in the active scenario. |
| `precondition_refs` | Required or derivable list of applicable precondition identifiers; evaluated against current state before dispatch. |
| `expected_effects` | Required declarative effects used to define what must be checked after execution; they are not assumed to have occurred. |
| `plan_revision` | Required revision that contains this exact card instance. |
| `provenance` | Required source/actor: `human_authored`, `human_confirmed` or `system_generated`; retain actor reference where permitted. |
| `validation_ref` | Null until validated; when present, references a report for this exact card, plan revision and relevant state snapshot. |
| `status` | Derived lifecycle status such as `draft`, `valid`, `rejected`, `executing`, `completed` or `blocked`; UI cannot set authoritative status directly. |

### Initial parameter types and validation rules

- All positions use an explicit `pose_frame`; runtime lengths are metres and angles are radians. The frame identifier must resolve to a registered frame such as the verified robot base or task/world frame. No implicit coordinate-frame conversion is allowed.
- Entity references use stable IDs (`object_instance_id`, `destination_bin_id`, `target_region_id`, `support_block_id`), never GameObject names or hierarchy paths.
- `approach_pose` and `placement_pose` use a position plus orientation representation selected and versioned for the runtime schema; malformed, non-finite or out-of-range values are rejected. The exact serialized orientation representation is frozen with the Stage 1 DTO/schema.
- `grasp_candidate_id` resolves to a calibrated grasp transform in the referenced prefab/object profile. `gripper_command` is a logical command (initially open/close or calibrated target opening), not a direct mimic-joint command.
- `lift_distance` is a positive finite length; `direction_frame` must identify a supported frame/direction. Upper bounds are profile/task constraints, not arbitrary UI values.
- `sequence_index` is a non-negative integer within the current plan; the dependency graph must remain acyclic. `placement_relation` is selected from the task definition's allowed relation vocabulary.
- `attribute_name` and `attribute_value` must match the scenario's configured sorting schema; the initial implementation uses known simulation metadata, not visual inference.
- Unknown fields, unsupported action types, missing references, duplicate action IDs, invalid units, non-finite numbers and stale plan revisions are rejected with versioned reason codes.

### Task plan templates

These are canonical logical templates, not a requirement that every action must always be manually authored. The planner may generate a draft that the user confirms; the same validator and event trace apply in either case.

| Task | Plan directives | Executable sequence |
|---|---|---|
| Pick-and-place | None required in the minimum task. | `approach` → `grasp` → `lift` → `transfer` → `lower` → `release` |
| Sorting | One `assign_destination` per object, completed before its transfer sequence. | For each object: `approach` → `grasp` → `lift` → `transfer` → `lower` → `release` |
| Stacking | `set_order` and `place_on` relations define a valid support/dependency graph before execution. | For each block in valid order: `approach` → `grasp` → `lift` → `transfer` → `lower` → `release` |

The exact parameter ranges, grasp transforms, pose tolerances, supported orientation set and action execution controller remain calibration/implementation gates. A card passing structural checks alone is not executable: all applicable task, state, kinematic and safety checks must also pass.

### Validation stages and action-specific rejection rules

Validation is performed in ordered stages. A failure at an earlier stage prevents later stages and prevents dispatch to the robot adapter:

1. **Schema and identity:** validate schema version, action type, required/allowed parameter fields, finite values, units, unique action ID and all entity references.
2. **Episode and plan freshness:** confirm active episode/task, current plan revision, and that the validation request is based on the latest relevant state snapshot. A plan edit or material state change invalidates earlier validation reports.
3. **Task semantics:** check sorting assignments, stacking dependency graph/support relations, target compatibility and action ordering.
4. **Robot feasibility:** for executable cards, check supported arm/gripper profile, IK/reachability, joint limits, pose/orientation constraints and any collision/clearance checks that have been validated for the scene.
5. **Immediate precondition recheck:** immediately before dispatch, recheck state-dependent facts such as object availability, held-object identity, destination readiness and support readiness.
6. **Execution and postcondition:** monitor the adapter result, then let the task evaluator verify the actual resulting state. A completed controller command is not by itself proof that the task postcondition was achieved.

| Card | Required checks before dispatch | Postcondition evidence; representative rejection codes |
|---|---|---|
| `assign_destination` | Object/bin exist in active scenario; attribute key/value is configured; bin is permitted; mapping is not duplicated or stale. | Store the selected mapping and its revision. The task evaluator compares it with the expected mapping at the pre-release goal gate; `missing_entity_reference`, `invalid_parameter`, `destination_mismatch`. |
| `set_order` | Both blocks exist and differ; sequence index is valid; predecessor graph remains acyclic; no impossible order conflict. | Versioned dependency graph and topological order; `invalid_dependency`, `dependency_cycle`, `stack_order_violation`. |
| `place_on` | Upper/support blocks exist and differ; relation is allowed; support is not the upper block or a descendant; dependency graph remains acyclic. | Intended support relation plus later measured support/placement result; `invalid_support_relation`, `dependency_cycle`, `support_not_ready`. |
| `approach` | Target and pose frame resolve; pose values are finite and correctly scaled; orientation/profile supported; IK and joint/workspace limits pass; enabled clearance checks pass. | End-effector final pose/error and relevant check evidence; `pose_frame_unknown`, `pose_outside_workspace`, `ik_no_solution`, `joint_limit_violation`, `clearance_check_failed`. |
| `grasp` | Object is available and not already held; valid approach/grasp candidate exists; gripper command is supported; end-effector is within calibrated grasp tolerance. | Gripper state, object/end-effector relative pose and calibrated hold test; `object_unavailable`, `invalid_grasp_candidate`, `gripper_command_unsupported`, `grasp_not_established`. |
| `lift` | Referenced object is the currently held object; distance/direction are valid; lift endpoint is feasible. | Measured object displacement and retained hold state; `object_not_held`, `lift_out_of_bounds`, `object_dropped`. |
| `transfer` | Correct object is held; destination and optional waypoints resolve; destination approach is feasible; enabled path/clearance checks pass. | Measured arrival pose, held-object state and path-check evidence where supported; `object_not_held`, `destination_unreachable`, `clearance_check_failed`, `execution_timeout`. |
| `lower` | Correct object remains held; destination/placement pose resolve; task-specific mapping/support rules pass; final approach is feasible. | Measured pre-release pose and object state; `object_not_held`, `invalid_placement_pose`, `support_not_ready`, `pose_outside_workspace`. |
| `release` | Correct object is held; destination matches task intent; sorting assignment or stacking support/order checks pass immediately before opening gripper. | Gripper-open state followed by measured object pose, target/bin containment or support/stability check; `object_not_held`, `destination_mismatch`, `stack_order_violation`, `placement_outside_target`, `support_not_stable`. |

### Failure evidence and reason-code semantics

Every failed check records: `reason_code` and `reason_code_version`; `action_id` and `action_type`; episode/task/plan revision; validation stage; check identifier; expected and observed values where meaningful; referenced entity IDs; state-snapshot/evidence reference; simulation timestamp and event sequence; and whether the action was blocked before dispatch, paused during execution or rejected by postcondition evaluation. Sensitive or unnecessary participant information is not part of this evidence.

Use the following status distinction consistently:

- **Rejected before dispatch:** schema, freshness, task-semantic or robot-feasibility check failed. The robot adapter receives no command for that action. A configured task-goal gate may instead detect a mismatch later in the sequence (for example, sorting destination mismatch) and block the specific `release` action.
- **Paused during execution:** an unexpected adapter/controller/runtime fault or monitored state divergence occurred after dispatch. Record it as an execution fault, not as the scripted task failure label.
- **Postcondition failed:** the adapter reported completion, but the evaluator did not observe the required state. Do not mark the action or task successful.
- **Scripted failure:** a configured deterministic task constraint was intentionally presented (for example, unreachable pick pose, wrong destination mapping or invalid stacking dependency). Preserve its task failure label separately from any generic validator code.

Generic codes such as `invalid_parameter`, `missing_entity_reference`, `stale_plan_revision`, `invalid_action_precondition` and `execution_timeout` may be reused across card types. Task labels such as `unreachable_pick_pose`, `destination_mismatch` and `stack_order_violation` remain semantically specific. The versioned registry must define severity, validation stage, retryability and minimum evidence for each code; exact numeric thresholds and retry policy are calibrated/implemented in Stage 1.

### Validation acceptance checks

- Every card type has positive and negative parameter/precondition tests; unknown fields, wrong units, non-finite values and unresolved IDs are rejected.
- A rejected card never reaches the robot adapter; a plan directive can never be dispatched as a motion command.
- Editing a plan or changing relevant scene state invalidates the previous validation reference; stale requests cannot execute.
- The three scripted failures produce their intended task-specific labels and evidence, and are distinguishable from generic software/controller faults.
- Each executable action has an independently checked postcondition; adapter completion alone cannot mark a task successful.
- Event records link the exact card instance, plan revision, validation report, state snapshot, failure/repair and retry; failed attempts remain immutable.
- When a check capability (for example, collision clearance) is unavailable or unvalidated, the system reports that capability as unsupported/not evaluated rather than falsely reporting a pass.

## 5. Shared Plan–Fail–Repair state flow

1. **Initialise:** load the task definition, robot profile and versioned scene configuration; create an episode record.
2. **Plan:** user creates or confirms the ordered action-card plan. The system records its author/source and revision.
3. **Validate:** check card parameters, preconditions, task dependencies and supported robot/workspace constraints. Reject invalid actions with observable reason codes before unsafe execution.
4. **Execute:** send accepted high-level actions to the robot adapter; append timestamped execution and state events.
5. **Detect and pause:** the task evaluator or supported execution check detects the scripted failure; record evidence and pause/block the affected action.
6. **Diagnose:** request a failure category and natural-language explanation; record both as human annotations, separately from machine-generated evidence.
7. **Repair:** the user changes the relevant pose, destination mapping, order or support dependency and confirms a revised action plan. Record the repair operation and new revision.
8. **Revalidate and retry:** validate the revised plan. If invalid, retain the rejection and allow another repair; if valid, the robot autonomously replans/executes the affected task sequence according to the task evaluator's retry policy.
9. **Evaluate and close:** check task-specific end conditions, compute outcome and metrics, validate event completeness, and export the episode.

The episode orchestrator uses a common lifecycle, while each task evaluator supplies its own failure trigger, evidence, repair target and success conditions. A rejected correction remains a rejected/unsuccessful recovery in the dataset; it is not silently converted into success.

## 6. Task adapters and deterministic failure handling

| Task family | Task-specific validator/evaluator | Scripted failure and evidence | Human repair recorded |
|---|---|---|---|
| Pick-and-place | Reachability/IK feasibility for the configured pick pose; grasp, lift, transfer and target-region checks. | Pick pose outside the arm's validated reachable set; record pose, check result and reason code; block unsafe motion. | Move/revise pick pose and confirm a revised pick-and-place plan. |
| Sorting | Compare configured object attribute and selected destination-bin mapping before release; check all objects are assigned and correctly placed. | Wrong object-to-bin mapping; record object ID, expected bin, selected bin and mismatch reason; pause before incorrect release. | Change the destination assignment/action card and retry the affected transfer. |
| Stacking / ordered placement | Check precedence and `place_on` support dependencies before release; validate final placement regions and measured stability interval. | Attempt to place a block before its required support/predecessor; record affected blocks and violated rule; block the invalid release. | Revise order or support dependency and retry the corrected sequence. |

Core failure cases are deterministic planning/task-constraint errors, not uncontrolled physics accidents. Unstable-grasp failures are deferred. Obstacle-based failure handling and collision scoring remain conditional on reliable collision validation for the selected arm and scene geometry.

## 7. Event capture, data integrity and replay

The recorder will use an append-only event approach for each episode. Initial plans, failed checks, execution attempts, human annotations, repair operations, revised plans and final outcomes are separate linked records. This preserves the distinction between what the human proposed, what the system rejected, what the robot executed and what changed during recovery. Use the canonical event envelope, validation/snapshot/block/fault event types, typed payload patterns and illustrative JSONL records in `dataset-specification.md`; the recorder must not invent a parallel event vocabulary.

The export design is JSONL for episode/event records, JSON for manifests/configurations/schema metadata, and CSV for aggregate benchmark results, consistent with `dataset-specification.md` and the main proposal. Each export will identify the schema version, application/build, robot profile, scenario configuration, deterministic seed where applicable, coordinate-frame convention and simulation clock. Validation will check required fields, unique/referenced IDs, event ordering, plan revision links, task-specific success evidence, privacy/release metadata and outcome consistency.

Evaluation results use the three independent dimensions defined in `dataset-specification.md`: human reasoning/recovery contribution, robot/task execution and dataset/episode quality. The evaluator stores rubric/version references and component-level results; it cannot change the authoritative task outcome or override a failed safety gate. Human explanation quality requires documented human review rather than automated text scoring alone. Hints, assistance mode, retries and elapsed simulation time are contextual descriptors, not primary penalties in the initial scoring model.

The benchmark runner will replay fixed task/scenario configurations and compare expected failure labels, end conditions and event completeness. Replay is a simulation reproducibility mechanism; it is not a claim of physical-robot reproducibility. Optional video/rendered replay is outside the minimum data contract and requires separate feasibility, storage and rights checks.

## 8. Gameplay modes and separation of concerns

Guided/tutorial and challenge/recovery modes use the same task definitions, action-card contract, validators and episode schema. They differ only in presentation and assistance policy:

- Guided/tutorial mode can show step-by-step instructions, card explanations, progressive hints and a worked baseline. Every hint shown is logged; hints do not silently rewrite the user's plan.
- Challenge/recovery mode reduces hints and requires the user to build or confirm the plan and submit the diagnosis and repair. Any requested hint is still logged.

The UI must not change task success rules between modes. The assistance level and hint events are explicit episode metadata so that results from the two modes can be analysed separately.

## 9. Initial scene and workspace-coordinate baseline

The following is a provisional scene-layout baseline for the first Unity blockout. It is intended to keep all three task families within one consistent coordinate system; it is not a measured xArm 6 reachable-workspace claim. Final dimensions and task poses must be checked against the imported robot, gripper, inverse kinematics and collision geometry.

### Coordinate convention

- Use the robot's verified `base_link` frame as the scene's primary robot reference.
- Define +X as forward from the robot base into the work area, +Y as the robot's left when facing +X, and +Z as vertically upward.
- For the initial blockout, place the base mounting plane at the tabletop height and use that plane as Z = 0. Keep the Unity world frame and all imported URDF frames explicitly mapped; do not assume Unity and URDF axis conventions match without verification.
- Express object, bin, target, stack and waypoint poses in this frame (or store an explicit transform to it). Record units as metres in runtime data and document any millimetre values used in design tables.

### Provisional workbench and task envelope

| Element | Initial blockout value | Status / constraint |
|---|---:|---|
| Workbench top | 1,200 mm wide × 900 mm deep | Provisional visual/scene dimension; not a robot specification. |
| Workbench height | 750 mm above floor | Provisional scene dimension. |
| Robot base placement | Centred across the bench width; 100 mm from the rear edge | Provisional mounting position; verify base footprint, cable/visual clearance and arm orientation. |
| Shared task envelope | X = 200–550 mm; Y = −300 to +300 mm; tabletop at Z = 0 | Initial candidate region only. Every actual pick/place pose and approach orientation must pass IK and collision checks. |
| Initial object height range | 0–250 mm above tabletop | Scene-design envelope only; validate vertical reach and joint limits. |

The candidate task envelope has a maximum horizontal radial distance of approximately 626 mm from the base-frame origin at its farthest X/Y corner. This is below the manufacturer's nominal 700 mm maximum-reach figure, but does not prove that the corner or any particular orientation is reachable. Joint limits, link geometry, singularities, gripper length, table collision and approach direction can reduce the usable region substantially.

### Task-zone arrangement

- **Pick-and-place:** put the source region toward the rear/left part of the validated envelope and the target region toward the front/right; keep both regions and the transfer path inside the measured feasible set.
- **Sorting:** place the source region near the rear/centre and two or three labelled bins along the front portion of the validated envelope. Bin order and exact positions are scenario parameters.
- **Stacking:** place the base block and stack goal near the centre of the validated envelope to minimise unnecessary reach and transfer distance. Stack height and support geometry remain bounded by later IK, gripper-clearance and stability tests.
- All task zones are logical scene regions, not separate robot workspaces. Repositioning them between scenarios must preserve stable IDs and versioned transforms.

### Workspace validation gate

Before freezing dimensions, create a sampled reachability map using the imported xArm 6 and parallel gripper. Test representative object poses, tool orientations, approach directions and heights; reject points that violate joint limits, IK convergence, self-collision, table collision or required clearance. Record the tested pose, solver/configuration version and rejection reason. The validated set—not the nominal 700 mm reach or the provisional envelope—defines the permitted task space. Keep an intentionally unreachable pick-pose scenario outside that set for the scripted Plan–Fail–Repair case.

### Shared object and fixture size baseline

The dimensions below are first-pass Unity blockout values in millimetres. They are deliberately simple primitives so that grasp poses, sorting labels and stacking dependencies can be deterministic. They are not manufacturer specifications and must be revised if the imported gripper geometry or reachable workspace requires it.

| Asset / role | Initial dimensions | Core use and constraints |
|---|---:|---|
| Pick-and-place box | 60 × 60 × 60 mm cube | One graspable box; use flat faces and a centred grasp candidate. |
| Sorting object | 40 × 40 × 40 mm cube | Two or three objects distinguished by configured colour labels; colour is metadata, not vision input. |
| Stacking block | 40 × 40 × 40 mm cube | Three identical blocks; stack height is 120 mm before any placement gap/tolerance. |
| Sorting bin (internal) | 120 × 100 × 60 mm | Open-top container; internal dimensions must allow the 40 mm objects to enter and settle without wall interference. |
| Sorting bin (outer) | Approximately 150 × 130 × 80 mm | Wall thickness and rim geometry are visual/physics parameters; preserve the stated internal dimensions. |
| Pick-and-place target region | 140 × 140 mm marked square | Flat target surface; the box footprint must fit with a configurable placement margin. |
| Stacking base/goal region | 100 × 100 mm marked square | Supports the three-block stack; final placement and stability checks remain physics-validated. |

Use the same 40 mm block prefab for sorting and stacking, with colour/role metadata kept separate from geometry. The 60 mm pick-and-place box is a distinct prefab so that the first task retains a visibly larger, easy-to-understand object. Every prefab must have a stable asset ID, dimensions, pivot convention, mass/inertia configuration, collider definition and grasp-candidate metadata. Keep collision geometry simple and separate from decorative meshes.

The parallel gripper's usable opening, finger thickness, contact surfaces and TCP offset must be measured after import. Before accepting these dimensions, verify that the gripper can approach and grasp each object without finger/table/bin collision, that the sorting object can pass through the bin opening, and that the three-block stack is reachable at its final height. Do not infer jaw width directly from the Xacro's angular joint range.

### Prefab identity and reusable object contract

The following IDs are proposed stable asset identifiers, not runtime object-instance IDs. Keep the same 40 mm cube prefab for sorting and stacking; task role, colour label and other semantics belong in instance/scenario metadata rather than being encoded as separate geometry variants.

| Asset ID | Prefab role | Geometry / initial dimensions |
|---|---|---|
| `rq.object.box.pick.v1` | Pick-and-place box | Box primitive, 0.06 × 0.06 × 0.06 m |
| `rq.object.cube.shared40.v1` | Shared sorting cube and stacking block | Box primitive, 0.04 × 0.04 × 0.04 m |
| `rq.fixture.bin.sort.v1` | Sorting bin fixture | Open-top fixture; preserve 0.12 × 0.10 × 0.06 m internal dimensions |
| `rq.target.region.pick.v1` | Pick-and-place target marker/region | 0.14 × 0.14 m marked region |
| `rq.fixture.base.stack.v1` | Stacking base/goal fixture | 0.10 × 0.10 m marked region |

Each prefab definition must expose: `asset_id`, `prefab_version`, dimensions in metres, a documented pivot/origin convention, visual representation, collision representation, physics-profile reference, and any supported grasp-candidate transforms. A placed instance additionally receives a unique `entity_instance_id` within its episode, a prefab reference, initial/current pose, and task metadata. Instance IDs must be unique within an episode and stable across that episode's event references; do not use a prefab ID as an instance ID.

For graspable loose objects, the intended Unity composition is a root `GameObject` with visual mesh components, a simple primitive `BoxCollider`, and a dynamic `Rigidbody`. Do not put `ArticulationBody` on these passive objects; reserve the articulation hierarchy for the robot. Bin walls/base use static colliders, with a separate trigger volume only where useful for detection. Target markers may use trigger volumes for candidate detection, but task success must be confirmed by explicit placement/containment checks rather than trigger overlap alone.

Keep semantic fields independent of appearance—for example, a sorting instance has a configured `sort_attribute` and `sort_value` as well as a visual colour. The evaluator reads the configured metadata, not pixel colour. Physical values such as mass, centre of mass, inertia, friction and restitution are referenced through a versioned physics profile and remain unset/calibration-pending until the imported gripper, object contacts and Unity physics configuration are tested. Do not invent final physical values in the proposal.

### Prefab and instance acceptance checks

- All asset IDs are unique, versioned and resolve to the intended prefab; all episode instance IDs are unique and every event reference resolves to the correct instance.
- Runtime dimensions use metres and match the documented blockout dimensions; pivot/origin conventions and prefab transforms are consistent.
- Visual meshes and collision shapes are separately identifiable; collision geometry matches the intended physical dimensions within the subsequently agreed tolerance.
- The sorting and stacking tasks instantiate the same `rq.object.cube.shared40.v1` asset while retaining distinct task metadata.
- Sorting labels remain readable by the evaluator when visual colour is changed or hidden; appearance is not the source of semantic truth.
- Grasp-candidate transforms, collider clearance and physics-profile values are validated against the imported gripper and recorded profile version before task acceptance.
- Bin/target trigger overlap alone cannot mark an object successfully sorted or placed; the task evaluator checks the required final pose/containment/support conditions.

## 10. Unity scene organisation and hierarchy baseline

Use one primary gameplay scene for the first prototype. Keep shared systems, the robot, the environment and the active task content in separate top-level roots so that task content can be replaced without duplicating the robot or episode lifecycle. This is a proposed hierarchy, not a Unity scene that has already been created.

```text
RoboQuest_Main
├── SystemsRoot
│   ├── EpisodeOrchestrator
│   ├── TaskRegistry
│   ├── ActionPlanController
│   ├── RobotExecutionAdapter
│   ├── ConstraintValidationService
│   ├── EpisodeEventRecorder
│   └── EpisodeDataExporter
├── WorldRoot
│   ├── EnvironmentRoot
│   │   ├── Workbench
│   │   ├── Lighting
│   │   └── EnvironmentMarkers
│   └── RobotRoot
│       └── xArm6_Robot
│           ├── ImportedArticulation
│           ├── ParallelGripper
│           └── ToolFrame_link_tcp
├── TaskRoot
│   └── ActiveTask
│       ├── TaskAnchors
│       ├── SpawnPoints
│       ├── Objects
│       ├── Fixtures
│       ├── Targets
│       └── TaskVisualGuides
├── UI_Root
│   ├── MissionHUD
│   ├── ActionPlanPanel
│   ├── DiagnosisRepairPanel
│   ├── FeedbackPanel
│   └── EventStatusPanel
└── CameraRoot
    ├── MainCamera
    └── OptionalOverviewCamera
```

### Ownership and hierarchy rules

- `SystemsRoot` owns orchestration and service components; it must not become the parent of physical scene objects or robot links. Services communicate through explicit references/interfaces rather than finding objects by display name.
- `WorldRoot/RobotRoot` contains exactly one xArm 6 instance in the core scope. Preserve the imported URDF link/joint hierarchy beneath `ImportedArticulation`; do not reorganise imported links merely to make the hierarchy visually tidy. Attach the gripper at the verified flange/tool mount and validate the `link_tcp` transform.
- `EnvironmentRoot` owns the workbench, lighting and scene-wide visual markers. The workbench collider and tabletop reference must agree with the shared coordinate baseline.
- `TaskRoot/ActiveTask` contains only the currently loaded task's anchors, spawn points, object instances, fixtures, targets and guides. Task content references the shared prefab IDs; it does not duplicate the robot or shared systems. Keep stable IDs on task entities and store their transforms in the versioned scenario configuration.
- `UI_Root` is separate from the robot/world hierarchy. UI panels issue task-level requests to the orchestrator/planner and display state; they do not directly command robot joints or determine task success.
- Screen flow, panel layout, ActionCard interactions, failure/repair presentation, feedback and accessibility rules are specified in `proposal/ui-ux-specification.md`; that document is the UI behaviour baseline and does not change the authority boundaries above.
- `CameraRoot` is presentation-only and cannot be used as the source of robot/task coordinate truth.
- Avoid using object names, hierarchy paths or sibling order as persistent data identifiers. Use explicit stable IDs and references; names are for editor readability only.
- Keep one active task content root at a time in the first prototype. Additive scene loading, multiple simultaneous tasks and a second robot are not required for the core deliverable.

### Scene hierarchy acceptance checks

- The main scene contains one instance of each required shared system and exactly one core robot instance.
- Replacing `ActiveTask` changes task objects/fixtures and task configuration without duplicating or rebuilding the robot, UI shell or episode systems.
- Every task entity resolves to a stable asset/instance ID and scenario transform; no evaluator depends on hierarchy order or a display name.
- The imported articulation hierarchy and gripper/TCP attachment remain intact and pass the separate robot-import checks.
- UI interactions can create/repair task-level plans but cannot write joint targets directly; task evaluators, not UI panels or trigger callbacks, decide success.
- A scene can be opened and its required roots/services validated without relying on an external GRAIL service.

## 11. Mission execution lifecycle and component contracts

This section defines the proposed runtime hand-off between the UI, planner, task rules, robot adapter and episode recorder. It is a design contract; no runtime components or state machine have yet been implemented.

### End-to-end execution sequence

1. **Create episode:** `EpisodeOrchestrator` receives the selected task/scenario, loads its `TaskDefinition`, robot profile and scene configuration, creates the episode ID, and asks `EpisodeEventRecorder` to record the initial configuration and build/schema identifiers.
2. **Author or confirm plan:** the UI submits an ordered set of `ActionCard` instances to `ActionPlanController`. The controller assigns a plan revision and provenance, checks basic structure and references, and records the submitted plan. UI controls never call the robot adapter directly.
3. **Validate plan and next action:** `TaskRegistry` supplies the active task rules. `ConstraintValidationService` checks action parameters, entity references, preconditions, task dependencies, supported joint/workspace limits and any enabled collision constraints. It returns explicit check results and reason codes. The orchestrator may dispatch only an accepted action; a rejection is recorded and shown for correction without silently editing the plan.
4. **Execute accepted action:** `EpisodeOrchestrator` sends the validated high-level action to `RobotExecutionAdapter`. The adapter translates it into supported arm/gripper operations, reports progress and execution results, and emits state/event updates. It does not accept raw joint commands from UI code. Preconditions are rechecked at dispatch where scene state may have changed since plan validation.
5. **Check outcome:** after the action, the active task evaluator checks its expected postconditions using authoritative task/object state. Trigger volumes and UI animations may provide observations or presentation cues, but cannot independently declare task success. The orchestrator records the evaluation and either advances to the next action or closes the task as complete.
6. **Handle scripted failure:** at the configured deterministic checkpoint, the relevant validator/evaluator produces the expected failure evidence before an invalid release or unsupported/unsafe motion is dispatched. The orchestrator pauses the affected action/sequence, records the machine-generated failure and presents the evidence to the user. Unexpected execution faults also pause/stop execution and are recorded separately from the designed task failure.
7. **Diagnose and repair:** the UI requests a diagnosis category and natural-language explanation. The user edits the relevant task-level card parameter, destination mapping or ordering/support dependency and submits a repair. `ActionPlanController` creates a new plan revision and a `RecoveryPlan`; the original plan and failed attempt remain immutable. The user cannot repair by directly steering joints.
8. **Revalidate and retry:** the orchestrator sends the revised plan through the same validator. Rejected repairs remain recorded and can be revised again. An accepted repair is passed to the robot adapter for the affected sequence; the task evaluator then checks the resulting postconditions.
9. **Close and export:** on success, explicit abort, or unrecoverable execution fault, the orchestrator records the terminal outcome. `DataValidator` checks required records, IDs, links and event order; `EpisodeDataExporter` writes the versioned episode package. An incomplete/invalid export is flagged, not represented as a valid completed episode.

### Runtime state model

The orchestrator owns the episode state; UI panels display it but cannot set it arbitrarily. The initial state vocabulary is:

| State | Meaning / permitted next step |
|---|---|
| `Draft` | Episode is initialised; plan is being authored or confirmed. |
| `ReadyForValidation` | A submitted plan revision is ready for checks. |
| `Rejected` | Validation failed; show reason/evidence and allow plan correction or abort. |
| `Validated` | The relevant plan/action passed checks and may be dispatched. |
| `Executing` | Robot adapter is carrying out an accepted action/sequence. |
| `PausedForHumanRepair` | A designed failure or recoverable constraint issue has blocked progress; diagnosis/repair is required. |
| `Revalidating` | A new repair revision is being checked. |
| `Completed` | Task evaluator confirms all task-specific success conditions. |
| `Aborted` | User aborts or an unrecoverable fault ends the episode without success. |

Only the orchestrator performs valid state transitions. A validation rejection can return to `Draft`/`ReadyForValidation` after a new revision; a submitted repair moves through `Revalidating`. `Completed` and `Aborted` are terminal. A failed designed attempt is not itself a terminal episode outcome when recovery remains possible.

### Component responsibilities and authority

- `ActionPlanController` owns plan editing, revision creation, structural checks and provenance; it does not determine robot feasibility or task success.
- `TaskRegistry` resolves the active task definition and evaluator by stable task ID; it does not infer a task from scene object names.
- `ConstraintValidationService` performs pre-dispatch checks and returns structured pass/fail evidence; it does not move the robot or rewrite a rejected plan.
- `EpisodeOrchestrator` is the sole lifecycle/state-transition authority and coordinates validation, execution, pause, repair, retry and closure.
- `RobotExecutionAdapter` executes only accepted high-level actions, reports actual execution state, and pauses/stops on unsupported commands or unexpected faults. It does not decide task completion.
- The task evaluator is authoritative for task-specific postconditions and terminal success. Physics/trigger callbacks are inputs to evaluation, not success authority by themselves.
- `EpisodeEventRecorder` records both machine and human events with distinct actor/source values; it does not overwrite prior events or plan revisions.
- `DataValidator` and `EpisodeDataExporter` validate and package the recorded trace; they do not change the episode outcome to make an export pass.

### Component interface contracts

The contracts below define logical inputs, outputs and failure behaviour. They are implementation-neutral and are not yet frozen C# interfaces or serialized DTOs. Calls should be explicit and typed; components must not discover dependencies by searching scene-object names or writing directly into another component's private state.

| Producer → consumer | Request / input | Response / output | Failure behaviour |
|---|---|---|---|
| UI → `EpisodeOrchestrator` | `StartEpisodeRequest`: task ID, scenario ID, mode, optional seed; `SubmitPlanRequest`: episode ID and plan draft; `SubmitDiagnosisRequest`: failure ID, diagnosis category, explanation; `SubmitRepairRequest`: episode ID, base plan revision, proposed changes; `AbortEpisodeRequest`: episode ID and user reason. | Acknowledgement containing accepted/rejected status, current episode state, relevant IDs/revision, and structured validation or rejection details. | Reject malformed requests, stale episode/revision IDs, illegal state transitions or unsupported task/mode. UI displays the returned state; it does not infer success from a button click. |
| `EpisodeOrchestrator` → `TaskRegistry` | Stable task ID and task-definition version requirement. | Immutable `TaskDefinition` reference: task constraints, evaluator, scripted-failure configuration and supported action types. | Fail episode initialisation if the task/version is missing or incompatible; do not fall back to another task. |
| `EpisodeOrchestrator` → `ActionPlanController` | Plan draft or repair request with episode ID, base revision and actor/provenance. | New immutable `ActionPlan` revision plus structural-check results and changed-field summary. | Reject unknown entity/action references, duplicate/invalid action IDs, stale base revisions or malformed parameters; preserve all earlier revisions. |
| `EpisodeOrchestrator` → `ConstraintValidationService` | Episode/task context, exact plan revision or next action, current scene/robot snapshot reference and validation profile version. | `ValidationReport`: pass/fail, per-check results, reason codes, observed/expected values and evidence references. | Unknown/stale snapshot or unavailable required check is not a pass; return an explicit indeterminate/error result and block dispatch until resolved or safely classified as not applicable. |
| `EpisodeOrchestrator` → `RobotExecutionAdapter` | `ExecuteActionRequest`: episode ID, plan revision, action ID/type/parameters, validation-report ID and current precondition/snapshot reference. | `ExecutionResult`: accepted/rejected, execution ID, progress/completion status, measured end state and fault details if any. | Reject missing/failed validation, stale state, unsupported action or invalid parameters. Unexpected execution faults return a fault result and invoke pause/stop handling; never return success merely because a command was sent. |
| Robot/simulation adapters → `EpisodeOrchestrator` | Typed state updates: action started/progressed/completed, robot/gripper state, object-state change, pause/stop or execution fault. | Orchestrator state transition decision and, when needed, a request for fresh validation or task evaluation. | Ignore or quarantine out-of-order/unknown execution events; record them as protocol faults rather than silently advancing the plan. |
| `EpisodeOrchestrator` → task evaluator | Task/episode context, action and expected effects, authoritative current object/robot state, relevant execution result. | `TaskEvaluationResult`: pass/fail/pending, checked postconditions, evidence references, next-action/terminal recommendation and failure classification. | Missing or inconsistent state yields pending/error and a safe pause; evaluator cannot directly move the robot or change orchestrator state. |
| All components → `EpisodeEventRecorder` | Typed event payload with episode ID, source/actor, event type, simulation time, sequence context and linked record IDs. | Acknowledgement with persisted event ID/sequence, or a recording error. | Recording failure is surfaced to the orchestrator. Do not silently continue and claim a complete dataset trace; apply the configured safe pause/abort policy. |
| `EpisodeOrchestrator` → `DataValidator` / `EpisodeDataExporter` | Closed episode record, linked plans/events/annotations/results, schema version and export profile. | Validation report and, only on pass, export manifest/package reference. | Invalid links, missing required events or schema mismatch block a valid-release status; preserve the episode for diagnosis and do not rewrite its outcome. |

### Shared request/response rules

- Every command is scoped by `episode_id`; plan-changing requests also carry `base_plan_revision`. This prevents a delayed UI action from modifying a newer plan or a different episode.
- Every action execution references the exact `plan_revision`, `action_id` and passing `validation_report_id`. Validation evidence is invalidated when a relevant parameter or state snapshot changes.
- Use stable IDs for task, scenario, entity, action, plan revision, validation report, execution and event records. Display names are descriptive only.
- Responses use explicit outcomes such as `accepted`, `rejected`, `pending` or `fault`; a transport/call acknowledgement is not equivalent to action completion or task success.
- Errors carry a machine-readable `reason_code`, a concise human-readable message and optional evidence references. Natural-language human explanations are stored separately as annotations.
- Simulation time and event sequence are recorded separately. Sequence order is authoritative for causal event ordering; wall-clock time, if retained for diagnostics, must not replace simulation time.
- The exact C# interfaces, DTOs, serialization and error-code registry are frozen with the versioned schema during Stage 1, after the Unity import and runtime constraints are known.

### Validation finding and robot-state snapshot contract

Every executed validation produces a versioned finding linked to the exact episode, plan revision and (where applicable) action. The finding records a stable per-episode `validation_report_id`, `stage`, `severity`, `retryable`, stable `check_id`, `expected`, `observed`, machine `reason_code`, concise message and supporting evidence. Stages follow the documented validation pipeline (schema/identity, episode freshness, task semantics, robot feasibility, immediate precondition and postcondition). Severity is selected from a controlled vocabulary (`info`, `warning`, `error`, `critical`); retryability is an explicit boolean and must not be inferred from severity. Expected/observed values describe the specific check, while the reason-code registry supplies the stable machine interpretation.

When a robot-state provider is available, a failure event may include an immutable point-in-time `robot_state_snapshot`: `robot_profile_id`, `coordinate_frame`, optional simulation time, joint positions in radians keyed by stable joint name, TCP position in metres, logical gripper state and active action ID. A snapshot may be partial when the adapter cannot safely provide every field; missing values remain null/absent. Joint and pose values must be finite and tied to the declared units/frame. The snapshot is captured by an explicit `IRobotStateSnapshotProvider`, not reconstructed from UI transforms or inferred from a failed command. The first core implementation includes this provider boundary and JSONL representation; current tests use a deterministic fixture, and no live xArm snapshot is claimed before the Unity articulation adapter is implemented.

For `unreachable_pick_pose`, the validation record additionally retains the requested pick XYZ in metres, the reachability check's evidence text, the expected workspace condition, the observed unreachable result and `robot_adapter_invoked=false`. If the state provider is connected, the same event also carries the robot snapshot used at validation time. This is a pre-dispatch rejection, not an execution fault. The current prototype's `0.3-draft` JSONL envelope serializes these fields as a nested `validation` object and optional `robot_state_snapshot`; its evidence map is still string-valued. Nested typed evidence, state-snapshot identity/hash and complete event-specific schemas remain Stage 1 work.

### Minimum event trace for each transition

Each event should include the episode ID, monotonically ordered event sequence, event ID/type, simulation timestamp, actor/source, task/scenario/build/schema identifiers and relevant plan revision/action/entity references. The trace must preserve, where applicable:

- plan submitted and plan revision/provenance;
- each validation check, result, reason code and evidence reference;
- action dispatch, execution start/progress/result and any pause/stop;
- designed failure trigger separately from unexpected execution faults;
- human diagnosis category, natural-language explanation and hint/assistance context;
- repair operation, changed fields/dependencies, new plan revision and retry linkage;
- postcondition checks, retry count and terminal task outcome.

Human-authored explanations must remain distinguishable from machine-generated reason codes. Event ordering and links must allow a reviewer to reconstruct the initial attempt and every repair without relying on video or mutable scene hierarchy.

### Evaluation pipeline and authority boundary

Evaluation consumes the immutable episode trace; it does not participate in robot control and cannot rewrite the task evaluator's terminal outcome. The proposed logical pipeline is:

1. Freeze the evidence set for the episode: plans/revisions, events, validation reports, task-evaluator results, annotations and configuration references.
2. Run automated task and data-quality checks using versioned evaluators. Missing or unsupported evidence is `not_evaluated`/`not_scored`, never an implicit pass.
3. Assess human diagnosis, explanation, repair and evidence use against the versioned formative rubric. Human review remains authoritative for causal explanation quality; automated text analysis alone cannot award that component.
4. Attach assistance and scenario context, including guided/challenge mode, hint exposure, task variant and relevant accessibility context where appropriately collected.
5. Record reviewer provenance, double-review/disagreement and adjudication where applicable.
6. Produce separate human-contribution, robot/task-execution and dataset-quality results, then generate evidence-linked player feedback.

The evaluation record is immutable and versioned. Re-scoring creates a new evaluation record referencing the same evidence set and the new rubric/evaluator version; it does not edit the episode or earlier evaluation. No weighted human score or optional game-feedback summary may override a failed safety gate, task postcondition, invalid episode or release/privacy gate. The initial design does not require a single composite score or public leaderboard. See `dataset-specification.md` for the rubric, record fields, review protocol and pilot-calibration requirements.

### Runtime safety and failure boundaries

- No action reaches the robot adapter until the required structural, task and robot/workspace checks pass.
- Recheck state-dependent preconditions immediately before dispatch; if they no longer hold, reject/pause rather than execute on stale validation.
- A designed failure is injected at a deterministic validation/evaluation checkpoint and blocks the invalid action before unsafe motion or release.
- Unexpected articulation, gripper, physics or adapter faults trigger a pause/stop path and a distinct fault record; they are not relabelled as the planned learning failure.
- UI, animation events and trigger callbacks cannot bypass validation, issue joint targets, or set a successful episode result.

### Execution-flow acceptance checks

1. A plan submission creates an immutable, versioned plan record; editing creates a new revision.
2. Every dispatched action has a passing validation record linked to the exact plan revision and action.
3. A rejected action cannot be dispatched, and the rejection contains a machine-readable reason.
4. The robot adapter accepts only supported validated high-level actions; UI code has no direct joint-control path.
5. Each task's evaluator, not UI state or trigger overlap alone, determines its postconditions and success.
6. The scripted failure pauses before the invalid action; diagnosis, explanation, repair, revalidation and retry are separately linked events.
7. Unexpected execution faults are distinguishable from designed task failures and cannot be scored as successful recovery without passing task checks.
8. The state machine rejects illegal transitions and does not permit leaving `Completed` or `Aborted`.
9. The exported trace can reconstruct every plan revision, validation, execution attempt, human annotation and final outcome in event order.

## 12. Technical feasibility gates and non-goals

The following must be selected or measured before numerical implementation thresholds are fixed:

- **Selected Unity baseline:** Unity 6.6 (`6000.6`), provisionally pinned to editor patch `6000.6.12f1` for the initial prototype. Unity classifies 6.6 as a Supported release, not an LTS release; it receives the Supported-release update/support policy until the next release. The Editor files are present at `C:\Program Files\Unity\Hub\Editor\6000.6.12f1`, although the configured install location is `F:\Unity\Hub\Editor`. The current C: installation is incomplete: the Unity Package Manager server and `UnityReferenceAssemblies` facade directory are missing, and a batch-mode project import exits with errors. The patch pin is therefore a design baseline, not evidence of a working Editor or robot/importer compatibility. Reconfirm the latest suitable patch and run a deliberate compatibility review before upgrading. Official references: https://unity.com/releases/editor/whats-new/6000.6.12f1 and https://discussions.unity.com/t/unity-6-6-is-now-available/1735357.
- **Selected arm model:** UFACTORY xArm 6, using the official `xarm6` description and an appropriate gripper configuration from `xArm-Developer/xarm_ros2`. The upstream repository identifies BSD-3-Clause licensing and includes the xArm 6 description; the model is supplied as Xacro and depends on related description resources. Expand the Xacro with the intended six-DOF and gripper arguments, preserve its mesh/resource paths, and audit the exact files and notices before redistribution. Source: https://github.com/xArm-Developer/xarm_ros2.
- **Selected Unity importer:** Unity-Technologies URDF-Importer v0.5.2 (Apache-2.0). Its documented workflow imports URDF geometry and kinematic/dynamic attributes into Unity articulation bodies. The project documentation does not establish a Unity 6.6 compatibility guarantee; compatibility with the pinned editor patch and expanded xArm 6 description must therefore be verified in a smoke test. Sources: https://github.com/Unity-Technologies/URDF-Importer and https://github.com/Unity-Technologies/URDF-Importer/releases.
- **Importer/model preparation gate:** the upstream xArm description is Xacro rather than a standalone URDF. Resolve its includes, macro arguments, meshes and gripper configuration into a self-contained URDF/resource tree before import. Confirm visual meshes, collision geometry, joint axes/limits, link hierarchy, coordinate frames and articulation behaviour. Do not treat successful visual import as proof of correct kinematics or physics.
- **Desk-reviewed arm profile (not yet imported or simulated):** the UFACTORY manual identifies xArm 6 as a six-degree-of-freedom arm with 700 mm maximum reach, 5 kg maximum payload, and the following joint ranges: J1/J4/J6 ±360°, J2 −118° to +120°, J3 −225° to +11°, and J5 −97° to +180°. These are manufacturer specifications, not a Unity workspace guarantee; the usable workspace must be measured from the imported kinematic chain and collision geometry, and the payload figure is not a target for this simulation. Source: https://www.ufactory.cc/wp-content/uploads/2023/04/xArm-User-Manual-V1.11.0.pdf.
- **Selected end-effector design baseline:** use the standard UFACTORY xArm parallel gripper for the core prototype; do not add a vacuum tool or camera end-effector to the core scope. This is a design selection only—the gripper has not been imported or simulated. The ROS description provides one primary `drive_joint` and finger/knuckle joints declared as mimic joints, with a 0–0.85 rad range in the Xacro. The Unity robot adapter must expose one logical gripper command (open/close or target opening) and keep all dependent finger joints synchronised. The description also defines a fixed `link_tcp` frame, which will be the initial tool-centre-point reference subject to frame verification after import. Source: https://github.com/xArm-Developer/xarm_ros/blob/master/xarm_description/urdf/gripper/xarm_gripper.urdf.xacro.
- **Asset-rights finding:** the `xarm_ros2` repository advertises BSD-3-Clause and includes a repository-level LICENSE with the required redistribution conditions. UFACTORY separately lists xArm 6 (XI1305) 3D files and an articulated model on its downloads page, but the page alone does not establish redistribution terms for each downloaded asset. Keep the exact mesh/gripper file audit open; record source revision, file path, notices and permitted use for every retained file. Sources: https://github.com/xArm-Developer/xarm_ros2 and https://www.ufactory.cc/downloads.
- Physics configuration and exact editor/package versions;
- Arm model and asset licence audit, including any separately licensed or externally sourced mesh files;
- arm joint/workspace limits, end-effector/gripper behaviour and coordinate frames;
- IK/reachability method and tolerances for the chosen model;
- grasp/placement tolerances and target-region margins;
- stacking support geometry and stability-validation interval;
- collision geometry and reliability, if obstacle/collision checks are to be enabled;
- deterministic seed behaviour and repeatability under the selected physics configuration.

The architecture does not promise a second robot embodiment, real-robot control, sim-to-real transfer, computer-vision perception, learned/LLM planning, tool use, unstable-grasp recovery, or GRAIL API/Testing Hub integration. These are outside the core acceptance scope unless separately approved after feasibility, budget and access checks.

## 13. Architecture-level acceptance checks

1. All three task families can use the same episode lifecycle and common manipulation-card vocabulary without duplicating the UI/orchestration workflow.
2. Task-specific cards and evaluators can express sorting mappings and stacking dependencies without changing the common action-card contract.
3. An invalid action/plan is rejected with a machine-readable reason before the corresponding unsafe release or unsupported motion.
4. The original plan, every revision, robot execution events, machine failure evidence, human diagnosis/explanation, repair and outcome are separately linked in the exported episode.
5. Both gameplay modes produce the same core schema and success rules while recording assistance/hint differences.
6. A fixed scenario/build/seed can be rerun and checked for expected failure category, task outcome and event ordering; measured repeatability is reported rather than assumed.
7. The export can be validated and inspected without relying on an external GRAIL service or undocumented API.

These are proposed architecture acceptance checks. They must be converted into executable tests and measurable thresholds after the simulator and robot profile are selected.

### Gripper-adapter acceptance checks

- The user/task layer issues one logical gripper command and does not address mimic joints individually.
- Opening and closing commands move the primary drive joint and all dependent finger/knuckle joints consistently across the supported range.
- The imported `link_tcp` frame is verified against the gripper geometry and used consistently by grasp/approach actions.
- The adapter reports a clear failure if the gripper is outside its supported range or its joint state becomes inconsistent; it must not silently report a successful grasp.
- These checks are design requirements pending the Unity import and simulation smoke test.
