# RoboQuest: A Human-in-the-Loop Plan–Fail–Repair Simulation and Robotics Data Platform

**Target programme:** GRAIL Genesis Open Call 1 — Topic 7  
**Document status:** Reviewed narrative draft v1.1 — three-task/one-arm scope, task specifications, shared technical architecture, proposed dataset schema, formative evaluation, UI/UX and mission/tutorial design, and work-package acceptance matrix documented; impact and adoption pathway strengthened; applicant skills intentionally left blank; technical validation and applicant/budget inputs still to be confirmed
**Applicant:** [Legal entity name]  
**Project duration:** Up to 8 months, subject to the call requirements  
**Requested funding:** To be set from a costed, deliverable-based budget and the live application form; no amount is committed in this draft.

> Drafting note: RoboQuest is a proposed project. This document does not imply that the platform, dataset, integrations, or results already exist. All targets below are provisional until validated through technical design and the official application requirements.

## 1. Executive Summary

RoboQuest proposes a game-like simulation environment in which users create or confirm high-level action plans for an autonomous virtual robot, inspect its attempts, explain failures, and contribute recovery strategies. The robot executes the selected plan and remains responsible for low-level motion and retry execution. The system captures both the robot's behaviour and the human planning/reasoning annotations as structured data.

The platform will capture the complete interaction cycle — **Plan, Execute, Fail, Diagnose, Repair, and Validate** — as structured, traceable data. The resulting dataset and capture workflow are intended to support the development and evaluation of more reliable robot planning and recovery capabilities.

The funded scope will cover three bounded manipulation task families—pick-and-place, sorting, and stacking/ordered placement—using one simulated robotic-arm embodiment. This adds genuine task diversity without multiplying robot-model and physics complexity. The project will deliver a documented capture tool, a curated dataset with clear metadata and access conditions, and repeatable benchmark scenarios for evaluating plan repair after failure.

## 2. Problem and Motivation

Robots operating in changing environments can fail even when a task appears simple. An object may be out of reach, a grasp may be unstable, an obstacle may block a route, or the robot's original plan may no longer fit the observed scene. A system that only records successful demonstrations provides limited evidence about how a robot should recognise, explain, and recover from failure.

Training and evaluation therefore benefit from examples that include not only the intended action, but also the attempted plan, observed failure, human diagnosis or intervention, revised plan, and final outcome. Collecting these sequences in a consistent and reproducible way is difficult when demonstrations are informal or recorded without a shared structure.

RoboQuest addresses this gap through a repeatable, game-like simulation workflow designed specifically to capture plan-and-repair episodes.

## 3. Proposed Solution

RoboQuest will provide a 3D simulated environment, a virtual robot, task scenarios, a human interaction interface, and a structured data-capture pipeline.

### 3.1 Core interaction cycle

1. **Plan:** The user receives a task goal and constructs or confirms a plan from parameterised atomic-action cards (for example: approach, grasp, lift, transfer, lower, release). This is supervisory task planning, not direct robot steering.
2. **Execute:** The virtual robot executes the selected plan and the system records the planned and executed action sequence.
3. **Fail:** Each task family will include at least one reproducible, task-specific failure. The initial pick-and-place demonstrator uses an unreachable pick pose; sorting uses a deliberately incorrect object-to-bin assignment detected against configured object metadata before release; stacking/ordered placement uses an invalid order or support dependency. These scripted cases are defined in the task specifications and remain subject to technical validation.
4. **Diagnose:** The user selects a failure category and provides a short natural-language explanation of why the attempt failed.
5. **Repair:** The user makes the task-appropriate correction—repositions the box or revises its pick pose, fixes an object-to-bin assignment, or revises a stacking order/support dependency—and submits the revised action sequence. The system validates the correction; only an accepted revision can be sent for **Retry**. The robot then autonomously replans and executes the retry.
6. **Validate and provide feedback:** The task evaluator checks task success and safety constraints; a separate formative evaluation reports human contribution, robot/task execution and episode/data quality, with time and retries retained as descriptive context. The full episode is recorded.

The human is not required to continuously steer the robot. The primary interaction is supervisory and game-like: the user arranges or confirms high-level atomic action cards, observes the robot's attempt, identifies and explains a failure, makes the relevant task-level correction and submits it for validation. Once accepted, the user can request **Retry**; the robot autonomously replans and executes the new attempt. This captures human planning and reasoning while keeping low-level robot execution autonomous.

### 3.1.1 Gamified session design

The game will provide two distinct modes. **Guided/tutorial mode** introduces the action cards, task objectives, constraints and success conditions with step-by-step assistance. **Challenge/recovery mode** reduces hints and asks the player to plan, diagnose, explain and repair failures with less guidance. Within these modes, three missions progressively introduce the task families: **Mission 1 — Learn:** a guided pick-and-place baseline; **Mission 2 — Diagnose and recover:** a controlled unreachable-pick failure and repair; **Mission 3 — Adapt:** sorting and stacking/ordered placement, including task-specific failures and revised action sequences. Mission order and assistance will be configurable so test users can be evaluated consistently.

Feedback will report three independent dimensions: human reasoning and recovery contribution (diagnosis correctness, causal explanation, repair validity and evidence use), robot/task execution (constraint gates, scripted-failure detection and task postconditions), and dataset/episode quality (trace completeness, provenance and validation status). A mission summary will show component-level results alongside assistance context and descriptive efficiency measures such as elapsed simulation time, action count and retries. Within gameplay, safety and task validity are non-compensatory: a high human score or faster completion cannot offset an unsafe action or failed task postcondition. Dataset release eligibility is assessed separately and cannot be inferred from gameplay performance. At minimum, applicable joint and workspace limits will be documented; collision checks will be included only where the selected model and collision geometry support reliable validation. The initial rubric is formative, not a validated measure of intelligence or learning; its reviewer instructions, language/accessibility effects, weights and feedback usability will be piloted. Raw evidence and component results will be retained so that later users are not limited to a single composite score; no public leaderboard is planned for the initial version.

### 3.2 Initial task scope

The first demonstrator will use a **simulated robotic arm** to perform one object-manipulation task: **pick up one box from a marked starting area and place it on a marked target surface**. This remains the first implementation milestone, not the full funded task scope. The funded capture environment will extend the same arm and shared action vocabulary to two additional task families:

1. **Baseline:** a reachable starting pose and clear transfer route, used to establish normal task behaviour and verify the success conditions.
2. **Core failure-and-repair scenario:** an unreachable pick pose. The robot reports the reachability failure; the human diagnoses it and proposes a feasible corrected box/pick pose using the bounded scene interaction (dragging is supported but is not the only required input), confirms the recovery action sequence, and submits the repair. The robot autonomously rechecks reachability, replans, and attempts the complete pick-and-place task.
3. **Parameterised variations:** a small set of different box start poses and target positions, including poses near the validated workspace boundary. These variations test whether the same task and capture workflow remain reproducible under changed scene parameters; they are not counted as separate task families.
4. **Sorting task family:** use a simple configured object attribute (initially a colour label stored as scenario metadata, not computer vision) and place the object in the corresponding labelled bin. A reproducible incorrect destination assignment will require the user to diagnose the mismatch and revise the destination/action sequence.
5. **Stacking/ordered-placement task family:** place multiple objects in a specified order or simple stack. A reproducible invalid-order or unsupported-placement case will require the user to identify the violated dependency/support constraint and revise the sequence.
6. **Environment variations:** vary object start poses, target/bin layouts, workspace boundaries and, where reliable collision validation is available, simple obstacles. These variations will be parameterised and versioned for reproducibility.

Unstable-grasp simulation and tool use are not core dependencies because they add separate grasp-physics or interaction complexity. Tool use may be considered as a stretch objective only after the three core task families are working. The project will use one arm embodiment across all three tasks; it will not claim validated multi-embodiment support. A modular robot interface will keep a future second embodiment possible without making it a funded acceptance dependency.

### 3.2.1 Task specifications and acceptance logic

The three task families will share one simulated arm, a common set of manipulation primitives, and a common Plan–Fail–Repair event model. The injected failure is a controlled planning or task-constraint error, not an uncontrolled physics accident. In each case the system records the failed plan and observable evidence; the user selects a diagnosis and supplies a short explanation; the user revises the relevant action or constraint; and the robot autonomously validates and retries.

| Task family | Initial plan and execution | Reproducible failure and observable evidence | Human diagnosis and repair | Task success / acceptance test |
|---|---|---|---|---|
| **Pick-and-place** | Pick one box from a marked source region and place it inside a marked target region using approach, grasp, lift, transfer, lower and release actions. | The initial pick pose is outside the arm's validated reachable set. The planner records the failed reachability/IK check and the relevant pose and constraint reason code; the arm does not execute an unsafe motion. | The user identifies an unreachable pick pose, explains the cause, moves the box to a feasible pose or revises the pick pose, confirms the revised action sequence and selects Retry. | The arm grasps and lifts the box, transfers it without dropping it, releases it within the target region, and the episode log contains the complete initial plan, failure evidence, diagnosis, repair, retry and outcome. Acceptance includes repeatable triggering of the scripted unreachable-pick case and successful completion after a valid correction. |
| **Sorting** | Sort a small set of objects (initially two or three) into labelled bins according to a simple, known attribute such as colour. The plan includes an object-to-bin mapping and the corresponding pick/place actions. | One object is assigned to the wrong bin in the initial mapping. Before release, the task-goal checker detects that the selected destination does not match the object's configured attribute and records the object ID, expected bin, selected bin and mismatch reason. | The user identifies an object-to-destination mapping error, explains the mismatch, changes the destination assignment/action card and selects Retry. The robot autonomously resumes or repeats the affected transfer using the corrected mapping. | Every object is released inside the bin matching its configured attribute; no object remains unassigned or is placed in a mismatched bin; and the episode contains the original and revised mappings, mismatch evidence, human diagnosis and explanation, retry trace and final outcome. The scripted wrong-bin case must be reproducible and recoverable. |
| **Stacking / ordered placement** | Place three simple blocks in a specified order or simple stack. The plan expresses the required placement order and the support/dependency relation between blocks. | The initial plan violates a defined precedence or support constraint—for example, it attempts to place an upper block before its required base. A deterministic constraint checker identifies the violated dependency before an unsafe release and records the affected blocks and rule. | The user identifies the ordering/support violation, explains why the sequence is invalid, revises the order or dependency-aware action sequence and selects Retry. The robot validates and executes the corrected sequence. | All blocks are placed in the specified order and supported configuration, remain within the defined placement regions for the validation interval, and the episode records the invalid plan, violated constraint, diagnosis, explanation, revised sequence, retry and final outcome. The scripted invalid-order case must be reproducible and recoverable. |

**Shared acceptance protocol:** each task will have a reachable/valid baseline, at least one scripted failure, and a corrected recovery run. Automated checks will verify task-specific end conditions and required event ordering. Repeated runs with the same build, seed and scene configuration will be used to measure failure-trigger repeatability. Exact geometric tolerances, IK thresholds, placement margins and stacking stability intervals will be set after selecting the robot model and measuring the simulator; they will not be invented in advance. A failure detected by a safety or task-constraint check must stop or pause the relevant action before an unsafe release or motion.

### 3.2.2 Gameplay modes and environment variation

The **guided/tutorial mode** provides step-by-step task instructions, action-card explanations, progressive hints and a worked baseline before the user completes a repair. The **challenge/recovery mode** presents the task with reduced hints, requires the user to build or confirm the plan, diagnose the scripted failure and submit a repair; the same task seeds and conditions can be used to compare sessions. Both modes capture the same underlying data fields so that assistance level is recorded rather than silently mixed into the episode.

The proposed screen flow, persistent 3D-workbench layout, ActionCard editing, task-specific repair controls, failure evidence panel, mode-specific assistance, feedback presentation and accessibility requirements are detailed in `proposal/ui-ux-specification.md`. The UI is supervisory: it submits task-level requests to the episode orchestrator and displays authoritative system state; it does not directly control robot joints or declare task success.

The proposed onboarding path follows **Learn → Diagnose and Recover → Adapt**: a valid guided pick-and-place baseline, a deterministic unreachable-pick diagnosis/recovery exercise, then sorting and stacking recovery missions. All task families remain selectable after onboarding, and Guided/Challenge modes use the same task rules and safety gates. Task-specific mission scripts, progressive hint ladders, replay/progression rules and content acceptance checks are defined in `proposal/mission-and-tutorial-design.md`; these are planned content, not tested learning outcomes.

Environment variation will be bounded and versioned: (a) at least two documented scene layouts or workspace configurations where supported by the selected arm; (b) multiple valid object start poses, including a normal pose and a validated workspace-boundary case for pick-and-place; (c) alternative target/bin positions and arrangements for sorting; and (d) alternative block start positions and goal-stack layouts for stacking. Simple obstacles may be included only if collision checking and recovery are reliable for the selected robot model; otherwise obstacle scenes remain a stretch objective. Each configuration will have a scenario ID, seed, robot/scene configuration reference and repeatable acceptance test.

The final task/environment matrix, parameter ranges, randomisation policy, and acceptance tests will be fixed during the project design stage. Each task family will have a stable task/scenario ID, documented initial conditions, task-specific success conditions, at least one reproducible failure-and-repair case, and a schema mapping so episode records can be grouped and replayed consistently.

The detailed task cards, scripted failure definitions, task-specific success conditions, acceptance tests and deferred features are consolidated in `proposal/task-specifications.md` as the engineering design baseline for the funded work.

## 4. Innovation and Expected Value

RoboQuest's proposed contribution is the combination of:

- a game-like interface that makes repeatable human–robot interaction practical;
- parameterised atomic-action cards that let non-roboticists express task plans without manually controlling robot joints;
- explicit capture of both failed and repaired attempts, rather than success-only demonstrations;
- linked records of task goal, scene state, human plan, natural-language reasoning, failure diagnosis, recovery strategy, revised plan, and outcome;
- reproducible scenarios that can be reused as benchmarks;
- formative game feedback on diagnosis, causal explanation, repair validity and evidence use, with safety/task outcomes reported separately and completion time/retries retained as descriptive context;
- documented data schemas and capture procedures so that collected episodes can be inspected and reused.

The project will evaluate whether this approach can produce consistent, useful plan–fail–repair traces and repeatable benchmark episodes. Claims about improved robot intelligence will only be made if supported by measured evaluation results.

### 4.1 Differentiation and transferability

The Topic 7 challenge description recognises prior work using human feedback to improve robot plans, while identifying the need for a simulation environment designed as a scalable data-generation workflow. RoboQuest will address that need by joining a repeatable task simulator to a structured human-annotation loop: users express plans through reusable atomic-action cards, explain failures in natural language, label the failure cause, and provide recovery actions; the system records these inputs alongside the robot's execution and outcome. This creates a trace that can be inspected and reused, rather than a gameplay score or success-only demonstration.

The project deliberately uses one simulated arm embodiment across three task families to keep implementation credible. Pick-and-place establishes the first demonstrator; sorting adds object-to-destination mapping; stacking/ordered placement adds multi-step dependencies. Task definitions, action parameters, scene configuration, failure triggers and data schema will be modular. The project will also distinguish guided/tutorial from challenge/recovery gameplay and vary controlled environment parameters. A second robot embodiment, unstable-grasp physics and tool use are deferred or treated as stretch work; the proposal will not claim these as validated core capabilities.

### 4.1.1 Relationship to relevant prior work

RoboQuest is informed by, and deliberately differentiated from, existing human-in-the-loop robot planning and correction systems. The following comparison is based on the published descriptions of the cited work; it is not a claim that these systems lack capabilities beyond their stated research focus.

| Related work | Main contribution | RoboQuest's proposed distinction |
|---|---|---|
| **DROC — Distilling and Retrieving Generalizable Knowledge for Robot Manipulation via Language Corrections** (Zha et al., ICRA 2024) | Uses an LLM-based correction workflow to respond to human language feedback, distil reusable knowledge from corrections, and retrieve relevant experience for later tasks. | RoboQuest is not proposing a competing correction-learning model. Its focus is a gamified, repeatable capture workflow that records the full episode as linked data: the initial human-confirmed plan, execution, failure evidence, human diagnosis and explanation, repair action, retry, and outcome. The initial planner is intentionally rule-based rather than an LLM. |
| **A Human-in-the-Loop Approach to Robot Action Replanning through LLM Common-Sense Reasoning** (Merlo, Lagomarsino and Ajoudani, 2025) | Refines a robot execution plan derived from a single RGB demonstration using natural-language input and LLM common-sense reasoning, including corrections to potential plan errors. | RoboQuest focuses on collecting structured plan–fail–repair episodes in controlled, parameterised simulation scenarios, including explicit failure labels, human recovery annotations, repeatable outcomes, and dataset-quality checks. It does not depend on video-derived plans or an LLM. |
| **SHRIMP — Simulation-driven Human-in-the-loop Refinement Interface for Manipulation Planning** (Schroder et al., UIST 2026) | Lets users inspect and iteratively revise hierarchical robot primitive plans in simulation before executing them on physical robots. | RoboQuest shares the principle of visible, human-reviewable action plans, but its primary deliverable is a gamified data-capture and evaluation workflow. It explicitly structures failure diagnosis, natural-language explanation, recovery annotation, retry traces, and episode-level export as first-class outputs. |

These systems demonstrate that human feedback, plan refinement, and simulation-based review are active research directions; RoboQuest therefore does not claim to invent human-in-the-loop robot replanning. Its proposed contribution is the integration of these ideas into a bounded, game-like and reproducible Plan–Fail–Repair data-generation workflow, with explicit annotation and validation of both unsuccessful and successful recovery attempts. The project will evaluate the usefulness and consistency of the resulting data rather than claim superior robot task performance over the cited systems.

**References**

1. Zha, L. et al. (2024). *Distilling and Retrieving Generalizable Knowledge for Robot Manipulation via Language Corrections*. IEEE International Conference on Robotics and Automation (ICRA). https://sites.google.com/stanford.edu/droc
2. Merlo, E., Lagomarsino, M. and Ajoudani, A. (2025). *A Human-in-the-Loop Approach to Robot Action Replanning through LLM Common-Sense Reasoning*. IEEE Robotics and Automation Letters, 10(10), 10767–10774. https://doi.org/10.1109/LRA.2025.3604702
3. Schroder, M. et al. (2026). *SHRIMP: Iterative Refinement of Robot Task Plans*. ACM UIST 2026. https://doi.org/10.1145/3830398.3830644

### 4.2 Complementarity with GRAIL

RoboQuest is proposed as a topic-specific game, simulation and data-capture tool. It will generate and document structured plan–fail–repair episodes, including human planning inputs, failure diagnoses, recovery annotations and simulated robot execution traces. It will not attempt to build or replace a general-purpose robotics foundation model, GRAIL's planning/grounding/control agents, its data broker, its digital platform, or its internal data pipelines. The initial release will use a self-contained, documented export workflow and will adopt GRAIL interfaces or Testing Hub integration only if these are made available and explicitly agreed during the Individual Mentoring Plan.

### 4.3 Downstream utility of the dataset

The dataset is designed to be useful beyond replaying the RoboQuest game. Its linked records preserve the relationship between a task goal, scene configuration, human-authored action sequence, validator decision, robot execution, observed failure, human diagnosis, repair and final outcome. This makes several kinds of analysis possible:

- **Planning and constraint evaluation:** compare proposed action sequences with precondition, reachability, task-dependency and placement checks; identify recurring invalid plans and the conditions that trigger them.
- **Failure diagnosis:** compare human-selected diagnosis labels and explanations with machine-generated evidence and reason codes, including correct, incorrect and incomplete diagnoses.
- **Recovery analysis:** compare repair operations and revised plans with retry outcomes, separating successful recovery from unsuccessful or incomplete attempts.
- **Benchmarking:** replay versioned task/scenario configurations and compare failure-trigger repeatability, task completion, recovery outcomes and event completeness under documented conditions.
- **Human-interaction research:** examine differences between guided and challenge modes, including hint use, diagnosis time, explanation completeness and repair behaviour, subject to the approved evaluation protocol.

The initial dataset is not claimed to be sufficient on its own to train a general-purpose robotics model. It is intended as a small, well-documented source of simulation-based planning, diagnosis and recovery traces that researchers and developers can inspect, filter, benchmark and potentially use in downstream experiments. Any machine-learning use will require users to assess task coverage, annotation quality, simulator bias and suitability for the target method. The dataset will preserve unsuccessful and incomplete episodes with explicit labels rather than treating them as positive demonstrations.

### 4.4 Expected impact and adoption pathway

RoboQuest's expected impact is a reusable method and tool for generating structured human-in-the-loop planning and recovery data in controlled robotic-manipulation scenarios. The initial user groups are robotics researchers, university and vocational teaching teams, simulation and robotics-software developers, and teams evaluating task planning or recovery methods. These are intended audiences, not confirmed partners, customers or adopters.

The adoption pathway is staged and evidence-based:

1. **Reproduce the core workflow:** provide a runnable simulation, a documented single-arm profile, three task definitions, fixed baseline/failure scenarios, and instructions for generating and replaying episodes.
2. **Inspect and reuse the data:** publish the versioned schema, data dictionary, reason-code definitions, benchmark protocol and a limited demonstration dataset, subject to the call agreement, third-party rights and privacy review.
3. **Evaluate in independent workflows:** enable external users to validate the package, reproduce selected scenarios, inspect data quality and report whether the traces are useful for their planning, diagnosis or recovery experiments. Independent uptake will be reported only if evidence is obtained.
4. **Extend cautiously:** use the modular task definitions, action-card contract and documented export format as a basis for future task, environment or robot-profile extensions. A second robot embodiment and physical-robot validation are future possibilities, not deliverables or demonstrated outcomes of this project.

The European value proposition is the availability of portable, documented and reusable simulation-based data and benchmark methods that can be inspected without dependence on an undocumented proprietary service. The project will seek to make non-personal synthetic outputs and documentation reusable across eligible European research and development contexts, while respecting the GRAIL agreement, data-access decisions, intellectual-property rights and asset licences. Where the relevant GRAIL or AI-on-Demand registration route is available and approved, the applicant will prepare compatible metadata and packaging; no platform access or integration is assumed.

The environmental contribution is expected to be indirect and limited: controlled simulation can reduce the need to use physical robot cells for every early-stage planning, diagnosis and recovery experiment. RoboQuest will not claim quantified energy savings or replacement of physical validation. Its report will distinguish simulation-based results from physical-robot testing and will document compute and storage requirements where measured. Social and educational value may arise from the guided mode and accessible action-card interaction, but usability and learning benefits will be claimed only if supported by test-user evidence.

Impact will be assessed through verifiable outputs and uptake indicators rather than assumed market adoption: delivery of the documented tool and dataset; successful independent reproduction of selected benchmark episodes where external testing is feasible; completeness and quality of exported traces; documented user feedback; and recorded reuse or citation of the released package if it occurs. No partner, customer, market size, deployment or commercial commitment is assumed at proposal stage.

### 4.5 Evaluation of human contribution, robot execution and data quality

RoboQuest will evaluate three dimensions separately. First, human contribution will be assessed through diagnosis correctness, causal explanation quality, evidence use and validity of the proposed repair. A provisional, transparent rubric is specified in `proposal/dataset-specification.md`; explanations will be assessed for causal consistency rather than language fluency or writing style. Second, robot/task execution will be assessed through non-compensatory safety and constraint gates, task-specific postconditions, scripted-failure detection and recovery outcome. Third, dataset quality will be assessed through schema conformance, event completeness, provenance, reference integrity and reproducibility metadata. A high score in one dimension cannot compensate for failure in another.

The interface will provide formative feedback on the specific plan, diagnosis and repair dimensions. Hints, gameplay mode, retries and simulation time will be recorded as context; hint use and speed will not be primary penalties in the initial scoring model. Guided and challenge sessions will be analysed separately before any pooled comparison. The rubric, reviewer guidance and language/accessibility assumptions will be piloted and calibrated before comparative user-performance claims are made. The project will not claim learning gain, general reasoning ability or improved robot intelligence without a separately designed and appropriately evidenced study.

## 5. Data to Be Captured

Each episode is expected to contain, where technically available:

- unique episode and scenario identifiers;
- task goal and success criteria;
- initial scene and relevant object properties;
- robot state and action sequence;
- initial plan or action proposal;
- timestamped execution events;
- failure category and observable evidence;
- human diagnosis and intervention;
- repaired plan or revised constraints;
- final outcome and validation result;
- software, simulator, scenario, and schema version information.

The project will define data formats, volume estimates, access patterns, quality checks, licensing, and the appropriate GRAIL data-access tier during the detailed data-management design. The project will avoid collecting special-category personal data, health data, physiological measurements, or biometric identification data. Human participation, if used for evaluation, will be designed around informed consent and data minimisation.

### 5.1 Initial data product specification

The initial data product will be a versioned collection of simulation episodes across the three robotic-arm task families: pick-and-place, sorting, and stacking/ordered placement. Each episode will be stored as a machine-readable record, with a human-readable summary and links to any permitted replay artefacts. The proposed logical schema and package layout are specified in `proposal/dataset-specification.md`; the shared architecture and record relationships are specified in `proposal/technical-architecture.md`. These are design baselines, not frozen implementation schemas. The proposed minimum record will include:

- **Identifiers and provenance:** dataset, episode, scenario, simulator build, schema version, and creation timestamp.
- **Task and scene:** task-family ID, task instruction, object and target/bin/support identifiers, relevant object attributes (for example configured colour label), initial object poses, scene configuration, and task constraints/dependencies.
- **Planning and execution:** user-authored or user-confirmed atomic-action sequence, planner decision and machine-readable rationale (reason codes, constraint/reachability checks, and selected or rejected action candidates where available), ordered robot actions, state transitions, and event timestamps.
- **Failure and repair:** task-specific failure label, observable evidence, violated constraint or mismatch, human diagnosis, natural-language explanation, correction event (pose, object-to-bin mapping, or action-order/dependency update as applicable), retry request, recovery strategy, and revised plan.
- **Outcome and quality:** task-specific end conditions (pick/lift/transfer/release; correct bin assignment; or valid stacking order/support), final success/failure, failed condition if any, and automated schema-validation result.

The data package will separate an episode summary from its ordered event stream. Each event will have a unique ID, episode ID, strictly increasing sequence index, simulation timestamp, event type, actor/source, relevant plan/action/entity references and a structured payload. Event types will distinguish plan creation/confirmation, validation, robot action start/completion/rejection, state observation, failure detection, pause, human diagnosis, natural-language explanation, hint display, repair submission, retry and task/episode evaluation. The sequence index is authoritative for ordering; simulation time and optional operational UTC timestamps are retained as separate concepts.

The common episode envelope will be extended with task-specific fields: pick-pose and reachability evidence for pick-and-place; object attribute, expected/selected bin and final assignment for sorting; and block order, support relations, placement checks and stability-validation evidence for stacking. Machine failure reason codes and human diagnosis labels remain separate. Outcomes will distinguish baseline success, recovery success, recovery failure, incomplete sessions and invalid data; unsuccessful recoveries will be retained and labelled rather than discarded. The dataset specification defines the proposed controlled reason-code vocabulary, event types, validation gates, privacy/release controls and acceptance checks.

The first demonstrator will capture structured state and event data, including the user's atomic-action plan, any plan revision, failure diagnosis, natural-language explanation, and recovery strategy. Video or rendered replay may be retained as an optional supporting modality only where technically feasible, storage-costed, and covered by the applicable rights. The proposal does not claim that force, tactile, physiological, biometric, or real-robot sensor data will be captured.

**Demonstration dataset and provisional volume:** the project will deliver a limited, validated demonstration dataset spanning all three task families and their scripted failure-and-repair cases. A voluntary planning target of 200 complete episodes may be retained only if measured user-session throughput, recruitment capacity and annotation quality support it; it is not an official call minimum or a condition for defining the demonstration dataset. A complete Plan–Fail–Repair episode contains the initial task plan, robot execution trace, recorded failure and evidence, human diagnosis and short explanation, task-appropriate repair, retry/execution trace, and final outcome. Successful and unsuccessful recoveries will both be retained and labelled; incomplete sessions and baseline-only practice runs will be reported separately. The emphasis is on complete, useful reasoning annotations rather than volume alone.

**Formats:** JSONL for episode/event records; JSON for manifests, schemas and configuration metadata; CSV for aggregate benchmark results; and versioned Unity project/build metadata plus replay configuration for reproducibility. The proposed package supports batch download and random access to a single episode by episode ID. Any binary replay or video assets will be separately indexed and described. The concrete schema and formats will be frozen during Stage 1.

**Provisional data size and access pattern:** an early planning estimate is 20–100 MB if the optional 200-episode target is retained, covering structured episode records and metadata but excluding the Unity application/build and optional video or rendered replay. This is not a committed dataset-volume requirement: the final demonstration-dataset size and any extrapolated estimate will be recalculated from measured episode sizes and realistic throughput during the prototype. The intended access pattern is batch download for dataset releases plus random access to individual episodes by episode ID for inspection and replay. The capture tool will support local export first; any subsequent transfer to GRAIL will use the agreed secure mechanism and technical requirements.

**Technical requirements:** each record will use a documented simulation clock, coordinate-frame convention, deterministic scenario seed where applicable, robot/scene configuration reference, schema version, and timestamped event sequence. The data package will include storage-size measurements, metadata schema, validation status, provenance, and software/version identifiers. As the initial source is simulation, physical sensor calibration is not applicable; simulated coordinate frames and robot-model parameters will be documented instead.

**Access and governance:** the proposed public-release default applies to non-personal synthetic simulation records, schemas and benchmark descriptions only, subject to third-party asset licences and the Sub-Grant Agreement. Human-authored explanations and other participant annotations are not automatically public or synthetic; they will be collected only with appropriate notice/consent, minimised, screened for accidental personal information and released only where the participant notice, applicable rights and agreed access tier permit it. No audio, biometric identification, health, or physiological data are planned. Any component that cannot lawfully be public will be separated and assigned an appropriate protected/private access tier in agreement with GRAIL. Data provenance, asset licences, version history and reuse conditions will accompany each release. No access to GRAIL infrastructure or data services is assumed.

### 5.2 Data quality and reproducibility

Each episode will be checked for required fields, valid event ordering, consistent identifiers, valid scene/robot configuration references, and a final outcome consistent with the recorded success conditions. Scripted failure cases will be replayed repeatedly to measure whether they produce the intended failure label and whether the same correction procedure yields a comparable recovery trace. Dataset releases will include a schema, data dictionary, scenario instructions, validation report, known limitations, and a reproducibility guide.

## 6. Technical Concept

The proposed prototype will use Unity for the 3D simulation and interaction layer, with one simulated robotic-arm embodiment shared by all three task families. The system will use a shared episode orchestrator and common action-card contract, with task-specific definitions, validators and success evaluators. The logical components are:

1. **Game and interaction UI:** missions, action-card editing, hints, failure review, diagnosis, repair and feedback; it does not contain task or robot-control rules.
2. **Episode orchestration:** manages the common Plan–Execute–Fail–Diagnose–Repair–Validate lifecycle and links the records created at each stage.
3. **Task and planning services:** task definitions, parameterised action-card plans, plan revisions, task constraints and deterministic rule-based planning.
4. **Validation and robot/simulation adapters:** check action preconditions, task dependencies and supported arm/workspace constraints, then translate accepted high-level actions into simulated arm execution. Users supervise task-level actions rather than steering joints.
5. **Event, data and evaluation services:** preserve timestamped human and robot events, validate episode completeness, export versioned records and run repeatable benchmark scenarios.

The shared action vocabulary will include `approach`, `grasp`, `lift`, `transfer`, `lower` and `release`. Sorting adds `assign_destination` for object-to-bin mappings; stacking adds `place_on` and an order/dependency relation such as `set_order`. Each action-card instance will carry an action type and ID, parameters and entity references, preconditions, expected effects, task context, validation result/reason where checked, and plan revision/provenance. Cards describe high-level operations, not raw joint commands. The original plan and every revised plan will be retained as separate versions.

Task-specific evaluators will apply the same contract to different goals: pick-and-place checks pick-pose reachability and placement; sorting checks the configured object attribute against the selected bin before release; stacking checks precedence and support dependencies before release. A shared validator rejects invalid parameters or constraints with machine-readable reason codes before the relevant unsafe motion or release. The episode orchestrator pauses the affected action, captures observable evidence, requests a human diagnosis and explanation, records the repair, validates the revised plan and asks the robot to retry. An invalid correction remains recorded as an unsuccessful recovery.

The selected design baseline is Unity 6.6 (`6000.6`), provisionally pinned to patch `6000.6.12f1`, the UFACTORY xArm 6 description, and Unity Robotics URDF-Importer v0.5.2. Unity 6.6 is a Supported release rather than an LTS release. Unity Hub 4.0.2 has been installed in the Windows-managed application location; Editor files are present at `C:\Program Files\Unity\Hub\Editor\6000.6.12f1`, while the configured install location is `F:\Unity\Hub\Editor`; the current installation is incomplete because required Package Manager and reference-assembly files are missing. This is a selected setup baseline, not a claim that the Editor or the robot/importer combination has already passed a compatibility test. The xArm description must be expanded from Xacro, its resource dependencies and file-level rights checked, and the importer/robot combination smoke-tested against this exact Editor patch before implementation assumptions are frozen. The first demonstrator will use transparent, deterministic, rule-based planning. Its reachability/IK, joint-limit, grasp/placement and stacking checks will be calibrated to the selected arm model and Unity physics configuration. Collision checks and obstacle-based scenarios will be enabled only if the selected robot model and scene geometry support reliable validation. The architecture and shared data records are specified in `proposal/technical-architecture.md`; exact C# types, numerical thresholds and executable tests will be finalised in Stage 1 after the simulator and robot profile are selected. The proposal will not assume access to GRAIL infrastructure, models, APIs, datasets, or testing facilities unless access is explicitly confirmed.

## 7. Prototype Demonstrator

The pre-submission demonstrator will remain intentionally narrow and focus on the first pick-and-place task: one virtual arm transfers a box, encounters the reproducible unreachable-pick failure, captures the user's diagnosis and explanation, allows the user to propose a feasible corrected box/pick pose through a bounded scene interaction (with a non-drag alternative for the essential correction), submits the repair for validation, and then autonomously replans and retries after acceptance. It will produce an inspectable episode log that distinguishes the human's plan and reasoning from the robot's autonomous actions. Sorting and stacking are funded-project scope, not claims about the current pre-submission demonstrator. The shared architecture is a design baseline for the funded multi-task implementation, not a claim that all three task families have already been implemented.

The demonstrator is evidence of feasibility, not the complete funded deliverable. The funded project will expand the scenario set, improve robustness and data quality, document the capture tool, and validate the resulting dataset and benchmarks.

## 8. Implementation Approach and Work Plan

The work plan follows the call's three-stage structure (1 + 4 + 3 months; maximum eight months). Stage deliverables and acceptance evidence will be refined with the GRAIL mentoring team in the Individual Mentoring Plan. The schedule below is a proposed delivery plan, not a claim that the prototype is already implemented. The detailed WP ownership, dependencies, task-level acceptance matrix, KPI measurement definitions and critical path are set out in `proposal/work-packages-and-acceptance.md`.

| Stage / timing | Main activities | Outputs and evidence |
|---|---|---|
| Stage 1 — Individual Mentoring Plan (Month 1) | Confirm requirements, Topic 7 alignment, use cases, scenario scope, data schema, KPI definitions, access tier, technical architecture, risk register, and acceptance criteria with GRAIL mentors. | Approved Individual Mentoring Plan; requirements and architecture baseline; dataset specification; KPI and validation protocol; delivery and risk plan. |
| Stage 2 — Design, development and data acquisition (Months 2–5) | Build the Unity simulation and capture workflow in increments: implement and validate pick-and-place first; extend the shared arm/action system to sorting and stacking/ordered placement; implement one reproducible failure-and-repair case per task family; add guided/tutorial and challenge/recovery modes, controlled environment variations, structured logging and episode validation. Run test-user sessions and curate the demonstration dataset. | Reproducible multi-task capture tool; game manual and scoring rubric; versioned schema and data dictionary; three task-family scenario packages with acceptance tests; demonstration episode dataset; automated quality-check results; test-user validation and interim technical report. |
| Stage 3 — GRAIL data and technology integration (Months 6–8) | Package outputs for the agreed GRAIL data workflow; complete interoperability and documentation checks; run benchmark/replay evaluation; resolve defects; prepare licensing, provenance, warranty and handover materials. | Final tool release and source/documentation package; dataset and metadata; benchmark protocol and results; validation and limitations report; written warranty for the deliverable set; final handover package. |

For delivery control, the work is divided into six linked work packages: WP1 requirements, architecture and validation baseline (M1); WP2 shared simulation and pick-and-place vertical slice (M2–M3); WP3 sorting/stacking scenarios and gameplay modes (M3–M4); WP4 data acquisition, curation and quality assurance (M4–M5); WP5 benchmarking, replay and interoperability (M6–M7); and WP6 documentation, rights, warranty and handover (M7–M8). The sequence deliberately validates the shared lifecycle and pick-and-place first, then extends it to the other two confirmed tasks. WP2–WP4 overlap only where the shared interfaces are stable; dataset curation and user testing depend on a working, schema-valid build.

Stage gates are: **G1 (end M1)** approved requirements/architecture/schema and selected robot/simulation baseline; **G2 (end M3)** working pick-and-place Plan–Fail–Repair vertical slice and initial valid exports; **G3 (end M5)** all three task families, both gameplay modes and a validated demonstration dataset; and **G4 (end M8)** final tool, dataset, benchmark/replay package, documentation, rights review, warranty and handover. The detailed acceptance evidence and corrective decisions for unmet gates are specified in the work-package matrix.

Named role owners, actual availability and resource allocations are not yet confirmed and must be completed from truthful applicant/team information before submission. The required capabilities are project/delivery leadership, Unity simulation, robotics/planning, data engineering/QA and user-testing support; one person may cover multiple roles only where competence and realistic availability are evidenced. Integration will use documented portable exports unless GRAIL confirms specific interfaces and access arrangements. The detailed role matrix, dependencies, critical path and acceptance tests are in `proposal/work-packages-and-acceptance.md`.

## 9. Provisional Evaluation Metrics

The following are proposed, controllable targets for planning. They must be validated against a working prototype and agreed with GRAIL before being treated as contractual KPIs. If prototype measurements show that a target is not credible, it will be revised before submission rather than presented as guaranteed.

The first demonstrator will classify a pick-and-place episode as successful only when all four conditions are met: (1) the arm grasps and lifts the box; (2) the box is transported without being dropped; (3) the box is released and remains within the marked target area; and (4) the system records the mission outcome and the required sequence of episode events. Sorting episodes will additionally require the object to be assigned to and placed in the correct bin; stacking episodes will require the specified order and the defined support/stability conditions. A failure of any task-specific condition will result in a failed episode, even if the remaining conditions are met.

- number of distinct reproducible scenarios;
- number of complete plan–fail–repair episodes captured;
- percentage of episodes passing schema and completeness validation;
- reproducibility rate for scripted failure scenarios;
- task completion rate before and after repair;
- recovery success rate by failure category;
- time required for a human to diagnose and repair a failed attempt;
- completeness of documentation and ability of an independent user to replay a benchmark.

Provisional target values for planning are: implementation and validation of all 3 confirmed task families, with at least 1 reproducible failure-and-repair scenario and documented acceptance test per family; at least 95% of exported episodes passing automated schema/completeness checks; and at least 90% repeatability across repeated scripted runs of each core failure scenario under the same configuration. The voluntary target of 200 complete plan–fail–repair episodes will be retained only if measured episode-generation throughput and the test-user plan support it; the call itself requires a limited demonstration dataset, not a large-scale dataset. Each counted plan–fail–repair episode will include an atomic-action plan, a failure diagnosis, a human explanation, and a recovery annotation. Recovery success will be reported separately from baseline success, with denominators and test conditions disclosed. These targets are subject to prototype evidence and the final scope agreed in Stage 1.

These are proposed project metrics, not stated minimum thresholds of the call.

## 10. Risks and Mitigation

| Risk | Mitigation |
|---|---|
| Scope becomes too large for the available delivery capacity | Limit the first release to a small, measurable set of manipulation tasks and failure types. |
| Simulated behaviour is not sufficiently realistic | State simulation limits clearly and validate repeatability; avoid unsupported claims about real-world transfer. |
| Captured episodes are incomplete or inconsistent | Use a versioned schema, automated validation, and explicit episode-completeness checks. |
| External robotics integrations are unavailable | Keep the core demonstrator self-contained and treat integrations as optional unless access is confirmed. |
| Human evaluation creates privacy or consent risks | Minimise personal data, obtain informed consent where applicable, and exclude prohibited sensitive data categories. |
| Delivery capacity or cash flow is insufficient | Build a realistic resource plan, identify eligible subcontracting needs, and account for milestone-based payments and retention. |
| Simulation logs are mistaken for physical-robot evidence | Label all records as simulated, document the robot model and physics assumptions, and make no unsupported sim-to-real claims. |
| Dataset volume or KPI targets prove unrealistic | Measure episode-generation and validation throughput in the demonstrator, then set final targets with a documented margin. |
| Third-party assets or code restrict redistribution | Maintain a software/asset bill of materials, verify licences before use, and replace assets whose terms do not permit the planned distribution. |

## 11. Team and Delivery Capacity

The applicant will be the single legal entity submitting the application. The current delivery model is founder-led, with specialist subcontracting or other eligible-country support considered only where necessary, permitted by the call, budgeted, and secured before being presented as committed capacity. Before submission, the applicant must identify who will be responsible for Unity simulation, robotic-arm implementation, data engineering and user testing, and demonstrate that this capacity is available within the eight-month schedule.

### 11.1 Applicant skills and relevant experience

**[INTENTIONALLY LEFT BLANK — to be completed by the applicant.]**

### 11.2 Availability and delivery resources

**[To be completed after the applicant confirms realistic availability, any committed contributors, and any specialist subcontracting.]** No unconfirmed partner, employee, subcontractor, qualification, or level of experience is represented as committed capacity.

## 12. Intellectual Property, Licensing, and Sustainability

The project will maintain a version-controlled rights register for source code, simulation assets, robot models, third-party libraries, and generated data. Each component will be checked for provenance, modification and redistribution permissions, attribution and other restrictions before inclusion in a release. Assets with unclear or incompatible rights will be replaced, excluded or used only under documented permission. The operational register and release gates are specified in `proposal/data-governance-and-rights.md`.

The proposed sustainability approach is to keep the capture schema, scenario definitions, benchmark protocol, and non-sensitive synthetic episode data reusable and openly documented where permitted by the Sub-Grant Agreement. Human-authored annotations will be released only where the participant notice, applicable rights and privacy review permit the intended access tier. The applicant's ownership and any GRAIL access, licensing and delivery rights will be governed by the signed agreement; no exclusive transfer or third-party rights are promised in this draft. A deliverable-by-deliverable rights register and written warranty will be prepared before each relevant delivery. The proposed EU/EEA hosting default, user-testing controls, privacy review and release gates are documented in `proposal/data-governance-and-rights.md`; actual provider, locations, retention rules and legal roles remain to be confirmed.

## 13. Expected Deliverables

The proposed deliverables are:

1. **D1 — Requirements and Individual Mentoring Plan package:** approved scope, architecture, risk register, dataset specification, KPI definitions, and acceptance criteria.
2. **D2 — RoboQuest capture tool and game manual:** runnable Unity simulation with one robotic-arm embodiment supporting pick-and-place, sorting, and stacking/ordered placement; parameterised action cards; guided/tutorial and challenge/recovery modes; task-specific failure diagnosis and repair; autonomous retry; player feedback; structured episode logging; and a user-facing game manual.
3. **D3 — Scenario and benchmark package:** versioned baseline and failure/recovery scenarios for all three task families, controlled environment variations, execution instructions, replay configuration, task-specific acceptance tests, and benchmark protocol.
4. **D4 — Demonstration dataset:** a limited but useful set of validated simulation traces generated with the tool, including plans, reasoning annotations, failure diagnoses, recovery actions, and outcomes; accompanied by metadata, data dictionary, provenance, quality report, and access/licensing description.
5. **D5 — Software validation report:** test-user validation of the game and capture workflow, KPI results, repeatability and recovery analysis, test conditions, limitations, and known failure modes.
6. **D6 — Documentation, legal compliance and handover:** installation and user/developer guides, game manual, source and asset licence register, provenance and privacy/consent documentation, reproducibility instructions, and final packaging.
7. **D7 — Warranty and delivery assurance package:** written warranty documentation accompanying each applicable deliverable set, together with a consolidated warranty register and evidence that the warranty scope matches the call terms and Sub-Grant Agreement.

## 14. Budget and Financial Delivery Approach

The requested lump sum will be derived from the applicant's own resource and cost estimates, together with software and computing costs, eligible subcontracting, testing, data curation, documentation, and delivery requirements for D1–D7. Resource allocations and cost assumptions must be completed using truthful applicant/team information and verified against the call's eligibility rules. The amount will not be selected simply by taking the call maximum. Each cost line will be linked to a work package, stage, and verifiable output before entry in the FundingBox form.

The call offers up to EUR 100,000 per selected project for a maximum eight-month implementation. Payments are milestone-based and no advance payment is assumed. The financial plan will be stress-tested against the conservative published payment scenario (15% / 45% / 40%) unless the applicable official approval and agreement confirm the alternative split. At least 15% of each tranche is retained until the later release point specified by the call. The applicant must demonstrate sufficient working capital to perform each stage before the corresponding milestone payment is received; no project activity will depend on retained amounts arriving during the eight-month delivery period. The final cash-flow forecast must use the exact payment and retention clauses in the signed Sub-Grant Agreement.

**Budget table — to be completed from actual quotes and cost inputs before submission:**

| Cost category | Basis for calculation | Stage allocation | Amount (EUR) |
|---|---|---|---:|
| Project management and technical design | Applicant to complete | Stage 1 | TBD |
| Unity simulation and software development | Applicant to complete | Stage 2 | TBD |
| Data generation, curation and quality assurance | Episode throughput, validation effort, storage | Stage 2–3 | TBD |
| Specialist subcontracting | Defined tasks, eligible-country supplier quotes, deliverable acceptance | As required | TBD |
| Benchmarking, integration and testing | Test execution, packaging and integration effort | Stage 3 | TBD |
| Documentation, licensing and handover | Documentation, asset audit, warranty and final packaging | Stage 3 | TBD |
| **Total requested lump sum** | Must be justified and remain within the call ceiling |  | **TBD** |

No subcontractor, salary rate, purchase, or contribution is represented as committed until its availability, eligibility, price, and contractual status are confirmed.

## 15. Items to Finalise Before Submission

- Exact application questions, page/character limits, and mandatory attachments.
- Applicant legal-entity details and eligibility evidence.
- Final cross-check of Topic 7 wording and evaluation criteria against any updated official call documents and the live application form.
- Technical feasibility of the selected Unity robot model and planning approach.
- Initial technology-readiness level and evidence supporting the proposed maturity at application.
- Dataset size, formats, access tier, and data-management commitments.
- Measurable KPI baselines and targets.
- Work-package costs, eligible subcontracting, and a justified budget.
- Completion of the resource allocation and budget using the applicant's own estimates and confirmed team availability.
- IP ownership, third-party licences, privacy, consent, and warranty requirements.
- Confirmed team capacity and cash-flow plan for milestone payments and retained amounts. The applicant-skills subsection is intentionally blank pending the applicant's own input.
- Named responsibility and available capacity for Unity simulation, robotics implementation, data engineering, and user testing; if any capability is subcontracted, confirm supplier eligibility, scope, cost, and availability.
- Confirm the live FundingBox form's exact fields, limits, budget format, and required uploads; this narrative draft is not itself the submission form.
