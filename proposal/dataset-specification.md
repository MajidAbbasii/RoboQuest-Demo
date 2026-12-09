# RoboQuest — Dataset and Episode Schema Specification

**Document status:** Proposed dataset design baseline v0.1  
**Scope:** Simulated pick-and-place, sorting, and stacking/ordered placement using one robotic-arm embodiment  
**Relationship to proposal:** Defines the planned data product and validation contract. It is not a report of data already collected or a frozen implementation schema.

## 1. Dataset purpose

RoboQuest's dataset is intended to preserve the complete, inspectable Plan–Fail–Repair process, not merely a final success flag or a video of robot motion. It must distinguish:

- what the human initially proposed or confirmed;
- what the validator accepted or rejected and why;
- what the simulated robot actually executed;
- what failure evidence the system observed;
- what diagnosis and explanation the human supplied;
- what the human changed in the recovery plan;
- what the robot did on retry and whether the task succeeded.

This separation makes it possible to study planning choices, constraint violations, diagnosis quality, repair strategies, recovery outcomes and reproducibility. Machine-generated evidence and human-provided interpretations must never be merged into one ambiguous field.

## 2. Dataset package layout

The portable release will use documented UTF-8 machine-readable files. The proposed logical layout is:

```text
roboquest-dataset-v1/
  README.md
  dataset-manifest.json
  schema/
    episode.schema.json
    event.schema.json
    action-card.schema.json
    data-dictionary.md
    reason-codes.json
  episodes/
    episodes.jsonl
  events/
    events.jsonl
  examples/
    pick-and-place-recovery/
    sorting-recovery/
    stacking-recovery/
    baseline-success/
    recovery-failed/
    incomplete/
  configurations/
    robot-profiles.json
    task-definitions.json
    scenario-configurations.json
  benchmarks/
    benchmark-results.csv
    replay-instructions.md
  validation/
    validation-report.json
    validation-report.md
  assets-index/
    replay-assets.json
```

The exact directory structure may be adjusted to the agreed GRAIL delivery mechanism, but the logical separation and identifiers must remain stable. `episodes.jsonl` contains one episode summary per line; `events.jsonl` contains one event per line. Configuration records are versioned and referenced by ID rather than copied inconsistently into every event. Optional video or rendered replay files are separately indexed and are not required for a valid episode.

### File and partition rules

- One UTF-8 JSON object per line in each JSONL file; no enclosing array, comments or trailing commas. A newline terminates each record.
- `episode_id` is globally unique within a dataset release. Every event has one `episode_id` and a unique `event_id`; events for an episode are selected by that ID and ordered by `sequence_index`.
- A complete episode export contains its episode summary, all linked events, and every referenced immutable configuration/schema/reason-code version needed to interpret it. A missing referenced configuration makes the export incomplete, not self-contained.
- Use explicit `null` only for a field that is applicable but unknown/not yet available; omit task-specific fields that do not apply. Do not encode missing numeric values as zero or empty strings.
- Store canonical machine values separately from display labels. Use stable IDs for entities/actions and enumerated codes for machine states; human-readable labels may change without changing the underlying ID/code.
- Floating-point measurements must be finite and accompanied by explicit units/frame where relevant. Runtime spatial values use metres and radians, consistent with the technical architecture.
- Avoid duplicating full state snapshots in every event. Events reference immutable snapshots/configurations by ID; include only the small measured values needed to interpret the event locally.

## 3. Episode envelope — required common fields

Every episode summary must contain the following logical fields. Concrete JSON property names and types will be frozen in Stage 1 and published in a machine-readable schema.

| Field group | Required content |
|---|---|
| Identity | `dataset_id`, `episode_id`, `schema_version`, `task_family`, `scenario_id`. IDs must be unique within the dataset and stable across linked records. |
| Provenance | Application/build version, simulator version, robot-profile ID/version, task-definition version, scenario-configuration version, creation metadata and source/release version. |
| Reproducibility | Deterministic seed where supported, physics configuration ID, simulation clock definition, coordinate-frame convention and relevant configuration hashes or immutable version references. |
| Episode context | Task instruction/goal, gameplay mode (`guided` or `challenge`), assistance policy, object/target references and initial-state/configuration reference. |
| Plans | Initial plan ID/revision, all subsequent plan revision IDs, action-card references, plan author/source and validation status. |
| Failure | Failure-record ID(s), category/reason code, triggering action/check, observable evidence references and pause/block outcome. |
| Human contribution | Diagnosis category, explanation text, annotation source (`human`), repair operation(s), retry request and hint events if shown. |
| Execution | Ordered event references, robot action outcomes, retry attempts and any execution/validation rejection. |
| Result | Terminal episode status, task-specific success checks, recovery outcome, failed conditions, retry count, evaluation-record reference and quality-validation status. |
| Data governance | Consent/collection protocol reference where human-subject evaluation applies; privacy-review status; release/access classification; licence/provenance references. No direct participant identity is included in the public episode record. |

The episode envelope is a compact index and summary. Detailed action parameters, checks, state transitions and annotations belong in linked event records or versioned configuration files. Repeated information must not be copied in conflicting forms.

## 4. Event record and ordering contract

Each event is an independently identifiable record linked to exactly one episode. Minimum logical fields:

- `event_id`, `episode_id`, `sequence_index` (strictly increasing within an episode);
- `simulation_time` and, where useful, a separate application UTC timestamp for operational provenance;
- `event_type`, `actor` (`human`, `robot`, `planner`, `validator`, `task_evaluator`, `system`), and source/component;
- `plan_id`/revision and `action_id` where applicable;
- referenced object, destination, robot-profile and constraint IDs where applicable;
- structured `payload` appropriate to the event type;
- result/status and reason code where applicable.

The sequence index is the authoritative event order. Simulation time may pause or reset between episodes and must not be used alone to infer order. UTC timestamps are operational metadata, not a substitute for simulation time. Events are append-only: a correction adds a new event and plan revision; it does not edit or delete the failed attempt.

### Canonical event envelope

Every event uses a common envelope, with a typed `payload` selected by `event_type`:

| Field | Rule |
|---|---|
| `event_id` | Required unique event identifier. |
| `episode_id` | Required foreign key to exactly one episode. |
| `sequence_index` | Required non-negative integer, strictly increasing within the episode; no reuse. |
| `simulation_time` | Required simulation-clock value with documented unit/clock definition; monotonicity is checked where the simulator guarantees it, but sequence index remains authoritative. |
| `recorded_at_utc` | Optional operational timestamp in ISO 8601 UTC; never used as simulation ordering evidence. |
| `event_type` | Required value from the versioned event vocabulary. |
| `actor` / `source_component` | Required actor category and component/source identifier. Human actor references must be pseudonymous and governed; no direct identity fields. |
| `plan_ref` / `action_ref` | Nullable references when relevant; action references include the plan revision containing that card. |
| `state_snapshot_ref` | Optional immutable state snapshot reference; required for checks whose evidence depends on observed scene state. |
| `payload` | Required event-specific object validated against the event-type schema. |
| `status` / `reason_code_ref` | Required where the event represents a check, execution result, failure or rejection; reason-code version is explicit. |

An event is not allowed to mutate an earlier event. If a diagnosis is corrected or an annotation is withdrawn, append a superseding/withdrawal event and preserve the original record under the access/retention policy.

### Minimum event vocabulary

| Event type | Actor | Minimum payload |
|---|---|---|
| `episode_started` | system | task/scenario/configuration references and initial state reference |
| `plan_created` / `plan_confirmed` | human or planner | plan ID/revision, ordered action IDs, provenance |
| `plan_validation` | validator | pass/fail, checks, reason codes and evidence references |
| `action_started` / `action_completed` / `action_rejected` | robot or validator | action ID, parameters reference, status and result |
| `state_observed` | simulation/system | entity/state reference and relevant measured values |
| `failure_detected` | task evaluator or validator | failure ID/category, triggering check/action, evidence and violated constraint |
| `execution_paused` | system | pause reason and blocked action reference |
| `diagnosis_submitted` | human | diagnosis label and annotation reference |
| `explanation_submitted` | human | natural-language explanation text, language tag and review status |
| `hint_shown` | system | hint ID, assistance level and triggering context |
| `repair_submitted` | human | repair type, changed field/entity, before/after references and new plan revision |
| `retry_requested` | human | revised plan reference and retry index |
| `retry_started` / `retry_completed` | robot/system | plan revision, action/event references and execution result |
| `task_evaluated` | task evaluator | per-condition results and evidence references |
| `episode_closed` | system | terminal status, outcome, completeness and validation summary |

Additional event types required to make validation and replay auditable:

| Event type | Actor | Minimum payload |
|---|---|---|
| `validation_check` | validator or task evaluator | check ID/version, stage, subject card/entity, pass/fail/not-evaluated, expected/observed summary, evidence reference and reason-code reference if failed |
| `state_snapshot_created` | simulation/system | snapshot ID, scenario/configuration refs, entity-state index and snapshot integrity/hash reference |
| `action_blocked` | validator/orchestrator | action ID, block point (`before_dispatch` or `pre_release_gate`), blocking check and reason-code reference |
| `execution_fault` | robot adapter/system | component/version, fault category, action ID, last known execution state and diagnostic evidence reference |
| `annotation_reviewed` | authorised reviewer/system | annotation ID, review status, redaction status and review-policy version; no reviewer identity in public export |
| `data_validation_completed` | data validator | validator/schema versions, pass/fail, issue counts, validation report reference |
| `evaluation_completed` | evaluator/reviewer | evaluation ID, rubric/evaluator versions, component-level human score status, robot/task gate results, data-quality status and review/adjudication status |

### Required payload patterns for key events

- `plan_created` / `plan_confirmed`: `plan_id`, `plan_revision`, `base_revision`, ordered `action_ids`, action-card schema version, plan provenance and confirmation state.
- `plan_validation`: `validation_id`, plan revision, state-snapshot reference, overall status, ordered check references, rejected action IDs and validator version.
- `action_started` / `action_completed` / `action_rejected`: exact `action_id`, `action_type`, plan revision, validation reference, parameter/configuration reference, dispatch status and adapter/evaluator outcome.
- `failure_detected`: `failure_id`, task failure label, triggering check/action, reason-code reference, expected/observed summary, affected entity IDs and evidence/snapshot references.
- `diagnosis_submitted`: annotation ID, controlled diagnosis label, confidence only if explicitly elicited, language tag and annotation provenance. Do not infer confidence from text.
- `explanation_submitted`: annotation ID, text, language tag, review status and privacy-screening status. Raw text remains access-controlled until reviewed.
- `repair_submitted`: repair ID/type, target action/entity/field, before-reference, after-reference, source plan revision and new plan revision. Do not overwrite the old card/plan.
- `retry_requested` / `retry_started` / `retry_completed`: retry index, exact revised plan/validation references, affected action IDs, execution result and terminal retry status.
- `task_evaluated`: evaluator/version, each task success-condition ID, pass/fail/not-evaluated, measured result and evidence reference.
- `episode_closed`: terminal outcome, task completion, recovery status, retry count, required-event completeness and data-validation status.

## 5. Task-specific data extensions

The common episode and event contract remains the same across all task families. The following extensions are required when relevant:

| Task | Required task-specific fields |
|---|---|
| Pick-and-place | Source/object ID; target-region ID; initial and corrected pick-pose references; pose frame; reachability/IK result; relevant joint/workspace constraint IDs; grasp/lift/transfer/release outcomes; target containment result. |
| Sorting | Object ID; configured attribute name/value; expected destination-bin ID; selected destination-bin ID; assignment revision; mismatch reason; per-object final bin and correctness result. The initial implementation uses configured simulation labels, not visual perception. |
| Stacking / ordered placement | Block IDs; required order/dependency relations; intended `place_on` support IDs; actual placement order; support/dependency validation results; placement-region results; stability-validation method and measured interval. |

Task-specific extensions must be namespaced or otherwise clearly identified in the schema. They must not make fields for another task appear mandatory when they do not apply.

## 6. Failure, diagnosis and recovery labels

Use a controlled, versioned reason-code vocabulary for machine-detected failures and validation outcomes. Initial proposed labels include:

| Code | Meaning | Evidence to retain |
|---|---|---|
| `invalid_parameter` | A required parameter is missing, malformed, outside its allowed type/range, or uses an invalid unit. | Action type/ID, parameter path, schema rule, expected type/unit and observed value or safe value summary. |
| `missing_entity_reference` | An action references an object, bin, target, waypoint or support entity that does not resolve in the active scenario. | Referenced entity ID, entity role, scenario ID/version and lookup result. |
| `unsupported_action_type` | The card type is not part of the active versioned catalogue or is not supported for the task. | Submitted action type, card schema version, task ID and supported catalogue version. |
| `pose_frame_unknown` | A pose or direction references an unregistered coordinate frame. | Frame ID, pose/action reference and registered-frame catalogue version. |
| `pose_outside_workspace` | A requested pose lies outside the validated task/robot workspace. | Pose/frame, workspace profile/version, measured bounds and check result. |
| `ik_no_solution` | No valid inverse-kinematics solution was found for a requested pose under the active robot profile. | Pose/frame, robot-profile version, IK method/configuration, result and relevant constraints. |
| `joint_limit_violation` | A candidate configuration violates a supported joint limit. | Joint/constraint ID, configured limit, observed/candidate value and robot-profile version. |
| `clearance_check_failed` | An enabled and validated clearance/collision check reports an unsafe or blocked configuration/path. | Check capability/version, involved entity/link IDs, contact or clearance evidence and scene configuration. |
| `object_unavailable` | The object is missing, inactive, already held, already placed or otherwise unavailable for the requested action. | Object ID, observed state, expected state and state-snapshot reference. |
| `invalid_grasp_candidate` | The grasp candidate is absent, uncalibrated or incompatible with the object/gripper profile. | Object/prefab ID, grasp-candidate ID, gripper profile/version and failed compatibility check. |
| `gripper_command_unsupported` | The requested logical gripper command is not supported by the active gripper profile. | Command, gripper profile/version and supported command set. |
| `grasp_not_established` | The calibrated grasp-state test did not confirm that the object is held. | Gripper state, object/end-effector relative pose, grasp test/version and observed result. |
| `object_not_held` | A lift, transfer, lower or release action references an object not confirmed as held. | Action ID/type, object ID, observed held-object state and preceding grasp event. |
| `lift_out_of_bounds` | Requested lift distance or endpoint violates the calibrated task/workspace bounds. | Requested distance, direction/frame, resulting candidate pose and applicable limits. |
| `destination_unreachable` | The destination approach cannot be reached under the validated robot profile. | Destination ID, approach pose/frame, IK result and robot-profile version. |
| `invalid_placement_pose` | The requested placement pose is malformed, unsupported or incompatible with the target/support geometry. | Pose/frame, destination/support IDs and failed placement constraint. |
| `invalid_dependency` | A stacking order/support relation is structurally invalid. | Block IDs, relation, task rule and dependency-graph version. |
| `dependency_cycle` | Proposed stacking dependencies create a cycle and therefore no valid execution order. | Dependency edges, affected block IDs and graph-validation result. |
| `support_not_ready` | The required support/predecessor has not been placed and validated before the dependent placement. | Upper/support/predecessor IDs, required relation and actual placement states. |
| `support_not_stable` | The final support/stack configuration fails the calibrated stability check. | Block poses, support contacts, stability method/version and measured interval/result. |
| `unreachable_pick_pose` | Pick pose is outside the selected arm's validated reachable set. | Pose/frame, robot-profile version, IK/reachability method and result. |
| `joint_or_workspace_limit` | A supported joint or workspace constraint is violated. | Constraint ID, limit reference and observed value. |
| `destination_mismatch` | Selected sorting bin does not match the configured object-to-bin mapping. | Object ID, configured attribute, expected bin and selected bin. |
| `stack_order_violation` | A required predecessor/support has not been placed. | Block IDs and violated dependency relation. |
| `invalid_support_relation` | The proposed support relation is not allowed by the task definition. | Upper/lower block IDs and rule reference. |
| `invalid_action_precondition` | An action is attempted without a required precondition. | Action ID, missing precondition and state evidence. |
| `placement_outside_target` | Final object pose is outside the defined target/placement region. | Object/target IDs, pose/frame and measured containment result. |
| `stale_plan_revision` | A request or validation report refers to an outdated plan revision or relevant state snapshot. | Submitted/current revision, validation reference and invalidation cause. |
| `execution_timeout` | An accepted action did not reach a terminal execution state within its configured timeout. | Action ID, timeout profile, elapsed simulation time and last observed execution state. |
| `controller_fault` | The robot/simulation adapter reports an unexpected controller or runtime fault. | Adapter/component version, fault category, action ID and diagnostic evidence. |
| `postcondition_failed` | The adapter completed an action, but the evaluator did not observe its required expected effect. | Action ID, expected effect, observed state, evaluator/check version and evidence reference. |

These are initial labels, not an exhaustive taxonomy. Each code must have a stable definition and version. The registry must also define validation stage, severity, retryability and minimum evidence for each code. Generic validator/controller codes must remain distinct from the three scripted task-failure labels (`unreachable_pick_pose`, `destination_mismatch`, `stack_order_violation`). Human diagnosis labels are stored separately from machine reason codes so that agreement, disagreement and incorrect diagnoses can be analysed. Free-text explanations supplement, but do not replace, structured diagnosis fields.

For every failed validation or action, the event must link the exact `action_id`, `action_type`, `plan_revision`, validation/check ID, reason-code version, task/episode IDs, simulation timestamp and sequence index, relevant entity IDs, state-snapshot/evidence reference, and disposition (`rejected_before_dispatch`, `paused_during_execution` or `postcondition_failed`). Record expected/observed values where meaningful. Do not treat an unavailable or unvalidated capability (such as collision checking) as a passing check; record it as unsupported/not evaluated.

## 7. Episode outcomes and recovery semantics

Do not collapse all results into one Boolean. The dataset must distinguish at least:

- `baseline_success`: task completed without a scripted failure;
- `recovery_success`: the task completed after a recorded failure and a human repair;
- `recovery_failed`: the human repair was invalid or retry did not satisfy the task goal;
- `incomplete`: the session ended before the required episode sequence was completed;
- `invalid_data`: the record failed critical schema, linkage or provenance checks.

The episode should also report separate booleans or enumerated outcomes for task completion, failure-trigger correctness, diagnosis submission, explanation submission, repair validity, retry completion and data completeness. A baseline-only tutorial run is not counted as a complete Plan–Fail–Repair episode. An unsuccessful recovery is retained and labelled rather than discarded.

## 7.1 Evaluation model: separate human, robot and data quality

RoboQuest will report three independent evaluation dimensions. They must not be collapsed into one score because a successful robot outcome does not prove that the human diagnosed or repaired the plan correctly, and a high-quality human explanation does not prove that the robot task succeeded.

| Dimension | What is evaluated | Primary evidence | Reporting rule |
|---|---|---|---|
| Human reasoning and recovery contribution | Diagnosis, explanation, use of evidence and validity of the proposed repair | Human annotations, machine failure evidence, original/revised plan and validation results | Report a 0–100 human contribution score plus each component; show hint/assistance context. |
| Robot/task execution | Constraint compliance, safe gating, task postconditions and final task outcome | Validator reports, adapter events, state snapshots and independent task-evaluator results | Report mandatory safety gates and task conditions individually; do not mask a critical failure with an average. |
| Dataset/episode quality | Schema, provenance, event completeness, linkage, reproducibility metadata and privacy review | Dataset validator, configuration references, event stream and review status | Report pass/fail release gates and a completeness percentage; privacy/legal approval remains a separate gate. |

### Human contribution rubric

The proposed human contribution score is a formative evaluation aid, not a validated psychometric measure or a claim about general intelligence. Score each dimension using anchored criteria and preserve the raw component scores so that weights can be revised after pilot testing.

| Component | Weight | Scoring rule |
|---|---:|---|
| Diagnosis correctness | 30% | 0 = absent/contradicted by evidence; 1 = incorrect or too vague to identify the failure; 2 = identifies the relevant failure class but misses a material constraint; 3 = correctly identifies the failure and the violated constraint. |
| Explanation quality | 25% | 0 = absent/irrelevant; 1 = assertion without a causal reason; 2 = plausible cause but incomplete or weakly linked to evidence; 3 = clear causal explanation consistent with the recorded evidence. |
| Repair validity | 30% | 0 = absent or invalid; 1 = changes an unrelated/ineffective parameter; 2 = directionally relevant but fails validation or needs further correction; 3 = directly addresses the violated constraint and passes pre-execution validation. |
| Evidence use | 15% | 0 = no reference to available evidence; 1 = refers to a relevant observation/check; 2 = correctly connects the diagnosis and repair to the relevant evidence. |

For each component, normalise the achieved level to its maximum (3 for diagnosis, explanation and repair; 2 for evidence use), multiply by its weight, and sum to obtain a 0–100 score. If a component was not elicited or cannot be judged, mark it `not_scored`; do not silently assign zero. Do not publish a weighted score for an episode unless all four components are scorable; publish the component profile instead.

Explanation quality requires a documented rubric and human review; it must not be inferred solely from text length, keyword matching or an automated language model. Reviewers assess causal correctness and evidence consistency, not grammar, accent, spelling or writing style. The evaluation language(s), reviewer instructions and adjudication procedure must be documented before user testing. A sample may be double-reviewed to measure reviewer agreement; the sample size and agreement statistic are set in the evaluation protocol.

### Robot/task execution assessment

- **Safety/constraint gates are non-compensatory:** any required safety gate failure blocks task pass, regardless of other scores. A rejected unsafe/unreachable action that is correctly blocked is a successful safety-gate outcome, not a robot task failure by itself.
- **Task completion:** report each required task-specific postcondition as pass/fail/not-evaluated. A task is complete only when all mandatory postconditions pass.
- **Failure-trigger correctness:** report whether the intended deterministic failure was detected with the expected label and required evidence.
- **Recovery outcome:** distinguish `recovery_success`, `recovery_failed` and `incomplete`; a successful retry must satisfy the task evaluator, not merely complete the motion sequence.
- **Execution reliability:** report adapter/runtime faults separately from scripted task failures and validation rejections.
- **Efficiency descriptors:** report elapsed simulation time, action count, number of retries and unnecessary/invalid actions descriptively. Do not use time or retries as a primary penalty in the initial scoring model; they are sensitive to user familiarity, assistance mode and interface accessibility.

### Task-specific human and execution evidence

| Task | Diagnosis target | Repair validity | Mandatory task outcome |
|---|---|---|---|
| Pick-and-place | Correctly identify that the pick pose is outside the validated reachable set and relate it to the reachability/IK evidence. | Revised object/pick pose is inside the validated set and passes current-plan validation. | Grasp/lift, retained transport, release inside target and all required event records. |
| Sorting | Identify the object-to-bin mismatch and connect object attribute, expected bin and selected bin. | Correct the affected assignment; the pre-release goal gate passes. | Every object is assigned and released into its matching bin; no mismatch remains. |
| Stacking | Identify the violated order/support dependency and the affected block relation. | Correct the order or `place_on` relation; dependency validation passes without a cycle. | All blocks satisfy order/support/placement conditions and the configured stability check. |

### Assistance, fairness and interpretation

- Always report gameplay mode, hint policy, hints shown/requested, prior worked-example exposure if collected under an approved protocol, and task/scenario difficulty alongside scores.
- Guided and challenge sessions must be analysed separately before any pooled comparison. A hint is not automatically a user error; it is context about assistance received.
- Do not compare raw completion time or scores across different task variants, robot profiles, physics versions or assistance policies without a documented normalisation and study design.
- Avoid public leaderboards or ranking users by the initial formative score. Feedback should explain which part of the plan/diagnosis/repair was effective and why.
- The score does not establish learning gain, general reasoning ability or improved robot intelligence. Those claims require a separately designed study, baseline/comparison conditions and appropriate analysis.

### Evaluation record fields

Each evaluated episode should link to a versioned evaluation record containing `evaluation_id`, `rubric_version`, `evaluator_version`, `human_contribution` component levels/weights/score status, `robot_execution` gate and postcondition results, `data_quality` checks, `assistance_context`, `efficiency_descriptors`, reviewer/provenance references and any adjudication status. Raw evidence and component-level results must be retained so that scores can be recalculated if the rubric changes. The episode outcome and machine reason codes remain authoritative for task validity; a game-feedback score cannot override them.

Tutorial and mission interaction context should additionally reference the versioned mission/stage/content IDs and record tutorial steps and hint exposure events as described in `mission-and-tutorial-design.md`. These records explain assistance received; they are not themselves a performance penalty.

### Evaluation workflow and report contract

Evaluation is a separate, versioned stage after the relevant episode evidence has been recorded. It must not alter plans, events, machine reason codes or the authoritative task outcome.

1. **Evidence freeze:** identify the episode, event range, plan revisions, validation reports, task-evaluator results and annotation versions included in the evaluation. If required evidence is missing, mark the affected component `not_scored` or the episode `incomplete`; do not infer missing evidence.
2. **Automated task assessment:** compute constraint-gate results, scripted-failure detection, task postconditions, retry outcome and data-integrity checks from machine records. The evaluator version and each check result are retained.
3. **Human-contribution assessment:** score diagnosis, explanation, repair and evidence use against the rubric anchors. A reviewer must cite the supporting event/evidence references for each non-zero judgement. Automated language tools may assist triage only; they cannot be the sole judge of causal explanation quality.
4. **Assistance/context attachment:** attach gameplay mode, hint policy and exposure, task/scenario variant, prior worked-example exposure if legitimately collected, and accessibility accommodations where voluntarily and appropriately recorded. Context is not itself a penalty.
5. **Review and adjudication:** record reviewer instructions/version and whether the score was single-reviewed, double-reviewed or adjudicated. Disagreements are preserved; an adjudicated value must link to the original component ratings and rationale.
6. **Feedback generation:** show the player component-level feedback and concrete evidence-based guidance. Do not display a public ranking or imply a validated measure of intelligence or learning.
7. **Evaluation closure:** write an immutable evaluation record with rubric/evaluator versions, evidence references, component scores/statuses, robot/task gates, data-quality status and review provenance.

The evaluation record should expose at least these independent result groups:

| Result group | Required fields / interpretation |
|---|---|
| Human contribution | Four rubric component levels, component weights, `scored`/`not_scored` status, optional 0–100 formative score only when all components are scorable, reviewer evidence references. |
| Robot/task execution | Required safety/constraint gates; scripted-failure detection; every task postcondition; task completion; recovery outcome; adapter/runtime faults. A failed mandatory gate cannot be offset by a high human score. |
| Dataset quality | Schema, provenance, linkage, event-lifecycle, reproducibility metadata and privacy-review statuses. Release eligibility is separate from gameplay performance. |
| Context and efficiency | Mode, hint/assistance context, scenario difficulty, action count, retries and simulation time. These are descriptive in the initial version, not primary penalties. |
| Review provenance | Rubric/evaluator versions, reviewer protocol, review state, disagreement/adjudication references and evidence set/hash where implemented. |

The player-facing feedback must explain the difference between (a) a correct diagnosis, (b) a causally supported explanation, (c) a valid repair, and (d) a successful robot/task outcome. For example, a valid repair followed by an unrelated controller fault may receive positive repair feedback while the episode remains `recovery_failed` or `incomplete` according to the terminal task evidence. A correctly blocked unsafe action is positive safety-gate behaviour, not a completed task. No overall composite score is required for the initial release; if a later game-design decision introduces one, it must be visibly secondary, versioned, and must never override the three independent result groups or their gates.

### Pilot calibration protocol

Before scores are used for research comparisons, pilot the rubric on a varied sample spanning all three tasks and both gameplay modes. Prepare reviewer instructions with positive, borderline and negative examples for every component; double-review a subset; report component-level agreement and adjudication frequency; examine language and accessibility effects; and revise/version the rubric where anchors are ambiguous. Set the sample size and agreement statistic in the study protocol rather than inventing them in this design document. Until this work is complete, scores are formative feedback only and must not be presented as validated outcome measures.

## 8. Privacy, consent and release controls

The public dataset is intended to contain synthetic simulation state and minimised human annotations. It must not include direct participant identifiers, account handles, email addresses, IP addresses, device identifiers, or unnecessary operational logs. If test users are recruited, consent records and participant contact details are kept separately from episode data under restricted access; public episode records use random/pseudonymous participant codes only if participant-level analysis is necessary and approved.

Free-text explanations must be reviewed for accidental personal information before release. The initial protocol excludes special-category personal data, health data, physiological measurements and biometric identification data. Audio and video are not part of the minimum dataset. Any optional replay artefact requires a separate rights, privacy, storage and release review. Every release must record its access tier, licence, provenance, redaction/quality-review status and applicable consent/protocol reference.

The operational participant-testing, data-minimisation, hosting/access-control, rights-register and release-gate procedure is specified in `proposal/data-governance-and-rights.md`. That document is a proposed control baseline, not evidence that a provider, legal role, retention period, participant notice or licence has already been approved.

## 9. Validation and quality gates

The dataset validator will check:

1. Schema conformance and supported schema version.
2. Unique episode/event/plan/action IDs and valid foreign references.
3. Strictly increasing event sequence indices and valid lifecycle ordering.
4. Required initial plan, failure evidence, human diagnosis/explanation, repair, retry and terminal outcome for a complete Plan–Fail–Repair episode.
5. Consistency between plan revisions, action references, validation results and execution events.
6. Task-specific required fields and success-condition evidence.
7. Agreement between terminal outcome and task-evaluator results; invalid or incomplete episodes are not silently labelled successful.
8. Provenance/configuration references, deterministic seed where supported and coordinate-frame metadata.
9. Privacy screening and release metadata before public publication.
10. Evaluation-record linkage, rubric/version provenance, score arithmetic, component nullability and consistency between robot/task evaluation and the authoritative episode outcome. A missing/unscorable human component must not be silently converted to zero or included in a weighted total.

Validation reports will provide counts by task, gameplay mode, outcome and failure category; counts of rejected/incomplete/invalid records; missing-field and linkage errors; and measured file sizes. The proposed 95% automated schema/completeness KPI applies to the agreed eligible export set and must be defined with explicit numerator, denominator and exclusion rules before it becomes contractual.

## 10. Access patterns, formats and reproducibility

The target formats are JSONL for episode and event collections, JSON for manifests/configuration/schema metadata, and CSV for aggregate benchmark tables. The package must support both batch download and random access to a single episode by `episode_id`, including retrieval of its linked events and configuration references. Replay requires the matching build/configuration references and deterministic seed where supported; if a later simulator build changes behaviour, the original build/version must remain identifiable.

The initial Unity-independent prototype core now contains a tested JSONL event serializer and file store. Its current `0.3-draft` record envelope contains `schema_version`, deterministic `event_id`, `episode_id`, `sequence_index`, `event_type`, `actor`, `plan_revision`, nullable `reason_code`, nullable `simulation_time`, nullable `source_component`, nullable `plan_ref` and `action_ref`, `entity_refs`, a deterministic string-valued `evidence` object, an optional `validation` object, and an optional `robot_state_snapshot` object. The validation object records a stable per-episode report ID, validation stage, severity, retryability, check ID and expected/observed values. The robot-state snapshot supports robot profile ID, coordinate frame, optional simulation time, joint positions in radians, TCP position in metres, gripper state and active action ID. The snapshot is immutable and validates finite numeric values. `IRobotStateSnapshotProvider` supplies a point-in-time state to the validator; the current tests use a deterministic fixture, and no live xArm state is claimed before the Unity robot adapter is implemented. The workflow attaches validation-report metadata to accepted/rejected plan events and repair-validation events; rejected unreachable-pick plans additionally link the affected approach action, object/target entities, requested pick XYZ in metres and its declared coordinate frame, reachability evidence and robot-adapter-not-invoked flag. Pick-and-place ActionCards require a pose frame and preserve it across plan revisions. Simulation time and robot-state fields remain absent/null until supplied by the simulator; the core does not fabricate timestamps or joint values. The exporter emits one compact JSON object per line, checks episode membership and contiguous sequence indices, and escapes JSON strings while preserving Unicode. The file store writes UTF-8 without a BOM, terminates each record with a newline, and replaces a complete snapshot through a temporary file with rollback protection. A persistent recorder saves the full event snapshot after each append and rolls back the in-memory append if the save fails. The Unity adapter exposes `EpisodeJsonlStorage.CreateRecorder(episodeId)` and selects `Application.persistentDataPath/RoboQuest/episodes/<episode_id>/events.jsonl`. This is a narrow implementation milestone, not the frozen `event.schema.json`: nested typed evidence, complete event-type-specific payloads, build/configuration references, recovery/loading of an existing episode and cross-record integrity validation remain pending. Final schema validation and integration testing in the Unity Editor remain pending.

Structured state/event data are the required minimum. Video and rendered replay are optional and excluded from initial volume estimates. Dataset size will be measured from representative complete episodes and configuration assets; the existing 20–100 MB estimate remains provisional until measured. Public/protected/private access classification and any GRAIL-specific transfer procedure will be agreed during the Individual Mentoring Plan; no external API or platform access is assumed.

## 11. Dataset-level acceptance checks

1. A complete episode can be reconstructed from its episode summary, ordered events and referenced configurations without relying on an external service.
2. A reader can distinguish human plans, system-generated decisions, robot execution, machine failure evidence, human diagnosis, repair and final outcome.
3. All three task families have their required task-specific fields and success evidence.
4. Failed and successful recoveries, as well as incomplete/invalid sessions, are separately labelled and retained according to the release policy.
5. The validator detects missing events, broken references, invalid ordering and outcome inconsistencies.
6. A fixed scenario/build/seed can be replayed and compared against the expected failure label and task outcome; measured repeatability is reported.
7. A release can be batch-downloaded or queried by episode ID, with its schema, data dictionary, provenance, licence and validation report.
8. Public release checks exclude direct identifiers and prohibited sensitive data and record the applicable consent/privacy review status.

These are proposed dataset acceptance checks. They must be implemented and tested against the selected Unity/robot configuration before being represented as achieved results.

## 12. Illustrative record example

The following abbreviated example illustrates the relationship between an episode summary and its event stream. It is not the final JSON Schema and its values are illustrative only.

```json
{
  "dataset_id": "roboquest-demo-v1",
  "episode_id": "episode-0001",
  "schema_version": "0.1-draft",
  "task_family": "pick_and_place",
  "scenario_id": "pnp-unreachable-pick-01",
  "gameplay_mode": "guided",
  "configuration_refs": {
    "robot_profile": "arm-profile-v1",
    "task_definition": "pick-and-place-v1",
    "scene_configuration": "scene-layout-a-seed-42",
    "application_build": "build-placeholder"
  },
  "plan_revisions": ["plan-r0", "plan-r1"],
  "failure_records": ["failure-0001"],
  "human_annotations": ["annotation-0001"],
  "event_ids": ["event-0001", "event-0002", "event-0003"],
  "outcome": "recovery_success",
  "task_success": true,
  "recovery_success": true,
  "retry_count": 1,
  "quality_status": "pending_validation"
}
```

An associated event stream would include (at minimum) the initial plan, failed reachability check and evidence, failure detection/pause, human diagnosis and explanation, revised plan/repair, retry execution, task evaluation and episode closure. The actual events are stored as separate records in `events.jsonl`, linked by `episode_id`; the episode summary does not embed an unbounded event history.

### Illustrative event JSONL records

The following three records show the intended semantic content of the append-only event stream for an unreachable pick attempt. Each object would occupy its own line in `events.jsonl`; values and IDs are illustrative, and this is not yet a frozen JSON Schema. The current prototype's `0.3-draft` exporter represents validation metadata in a `validation` object and optional robot state in `robot_state_snapshot`; this broader example is a target-contract illustration, not a byte-for-byte sample from the current exporter.

```json
{"event_id":"evt-0004","episode_id":"episode-0001","sequence_index":4,"simulation_time":2.45,"event_type":"validation_check","actor":"validator","source_component":"ConstraintValidationService","plan_ref":{"plan_id":"plan-0001","revision":0},"action_ref":{"action_id":"act-approach-01","action_type":"approach"},"state_snapshot_ref":"snapshot-0003","status":"failed","payload":{"check_id":"check-reachability-01","check_version":"reachability-v1","stage":"robot_feasibility","result":"fail","pose_frame":"robot_base","expected":"pose_in_validated_workspace","observed":"outside_validated_workspace","evidence_ref":"evidence-0004","reason_code_ref":{"code":"unreachable_pick_pose","version":"1.0"}}}
{"event_id":"evt-0005","episode_id":"episode-0001","sequence_index":5,"simulation_time":2.46,"event_type":"action_blocked","actor":"system","source_component":"EpisodeOrchestrator","plan_ref":{"plan_id":"plan-0001","revision":0},"action_ref":{"action_id":"act-approach-01","action_type":"approach"},"status":"blocked","payload":{"block_point":"before_dispatch","blocking_check_id":"check-reachability-01","reason_code_ref":{"code":"unreachable_pick_pose","version":"1.0"},"robot_adapter_invoked":false}}
{"event_id":"evt-0006","episode_id":"episode-0001","sequence_index":6,"simulation_time":2.70,"event_type":"diagnosis_submitted","actor":"human","source_component":"DiagnosisRepairPanel","plan_ref":{"plan_id":"plan-0001","revision":0},"status":"recorded","payload":{"annotation_id":"annotation-0001","diagnosis_label":"unreachable_pick_pose","language":"fa","text_ref":"restricted-annotation-0001","privacy_review_status":"pending"}}
```

The example deliberately keeps the natural-language annotation behind a reference until privacy review. A subsequent repair would append a `repair_submitted` event with before/after references and create plan revision 1; retry and final evaluation would append further events rather than altering these records.

### Required schema and example artefacts

Stage 1 schema work must deliver and version at least:

- `episode.schema.json`: episode summary, required fields, task-family discriminators and outcome constraints.
- `event.schema.json`: common event envelope and event-type-specific payload validation.
- `action-card.schema.json`: common ActionCard envelope and typed parameter variants for each catalogue entry.
- `reason-codes.json`: code, version, definition, severity, validation stage, retryability, required evidence and applicable task/action types.
- `data-dictionary.md`: field meaning, type, unit, allowed values, nullability, provenance and privacy classification.
- `examples/`: one valid baseline episode, one complete recovery episode for each task family, one unsuccessful recovery, and one incomplete episode, each with linked event JSONL.

The schema must validate both individual records and cross-record invariants. JSON Schema alone cannot establish event ordering, foreign-key resolution, immutable revision history, correct Plan–Fail–Repair lifecycle or agreement with simulator state; those require a separate dataset-integrity validator and task-evaluator evidence.
