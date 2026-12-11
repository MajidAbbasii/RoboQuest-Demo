# RoboQuest
## A Public Puzzle-Adventure Game for Learning Robot Problem-Solving Strategies

**Proposal version:** 2.0 — redesigned concept  
**Programme alignment:** GRAIL Genesis Open Call 1 — Topic 7 (final eligibility and form requirements must be checked against the live call)  
**Duration:** 8 months, subject to programme rules  
**Applicant:** [Legal entity to be completed]  
**Funding request:** To be calculated from verified eligible costs and programme limits; no amount is assumed.  
**Status:** Integrated proposal draft. Applicant details, partner commitments, final legal review, asset-rights clearance, staff rates and live application fields remain to be confirmed.

> **Evidence note:** RoboQuest is a proposed project. The current public repository and Unity demonstrator are an early proof of concept, not the finished game or trained model. The current demonstrator shows a simple scripted pick-and-place sequence. It does not demonstrate autonomous learning, a validated xArm6 controller, inverse kinematics, collision-checked motion planning, physical grasping or a playable browser game. All future capabilities below are planned work, not achieved results.

---

## 1. Executive Summary

RoboQuest will turn robot problem-solving into an accessible 3D puzzle-adventure game for a broad public audience. Players guide a friendly robot companion through short missions in imaginative environments: moving objects, sorting resources, assembling structures, navigating around obstacles and recovering from unexpected situations. The game is designed first to be enjoyable: clear goals, intuitive interactions, progression, stars, optional hints and multiple valid solutions. Players will not need robotics, coding or engineering knowledge.

Behind the entertainment layer, RoboQuest will capture structured examples of how people solve goal-oriented problems in changing environments. With explicit player consent, selected gameplay episodes will record the scene state, task goal, available actions, player choices, action sequence, environmental changes, outcome and recovery attempts. These traces will be validated and curated into a documented training dataset.

The machine-learning objective is a model that selects useful **high-level problem-solving strategies and next actions** from a representation of the task and environment. It may learn when to move an object, choose another target, clear a route, reorder a sequence, request more information or retry with a revised plan. The initial model will not generate low-level joint trajectories or directly control a physical robot. Any later robot execution would require a separate validated planner/controller and safety layer.

RoboQuest combines three outputs: (1) a public-facing game; (2) a consent-aware data pipeline that converts gameplay into traceable, quality-controlled episodes; and (3) a learning and evaluation workflow that trains and tests a strategy-selection model against held-out scenarios and human/rule-based baselines.

**Research question:** Can diverse, structured problem-solving behaviour collected through an enjoyable public game help train a model to select effective high-level strategies in previously unseen simulated tasks?

The project will deliver a playable game prototype, versioned dataset, baseline strategy model, evaluation report and documented route towards future robotics research. It will not claim that game behaviour automatically transfers to real robots; transfer remains a separate research step requiring embodiment-specific validation.

## 2. Problem and Opportunity

Robots and autonomous systems often operate in environments where an initial plan becomes invalid. An object may be blocked, a destination unavailable, a sequence may violate a dependency, or a previously suitable action may no longer achieve the goal. Reliable problem-solving requires a system to interpret the current situation, select an action, observe the result and adapt.

High-quality human problem-solving examples can be expensive to collect and may be limited to specialist participants. Asking non-experts to operate a robotics interface is a barrier to broad participation. Conversely, a game that records only clicks or completion scores does not provide enough context to train a meaningful decision model.

RoboQuest makes the data-collection activity an accessible puzzle-adventure. Players solve understandable challenges; the game records the structured state and action context behind each decision. Optional explanations and carefully designed review tasks provide richer labels where useful.

The goal is not volume alone. Each useful episode should connect the task goal, environment state, available actions, player choice, action order, state transition, outcome, recovery attempt and data-quality status.

## 3. Game Vision and Player Experience

### 3.1 Concept

The player enters a colourful world of helper robots, abandoned factories, floating workshops and resource stations. A friendly robot companion needs help completing missions. The player acts as its problem-solving guide; the robot carries out selected actions and reacts to the consequences.

Short missions may ask players to:
- deliver a power cell to a stranded helper robot;
- move a crate to a marked platform;
- sort objects into the correct containers;
- assemble a structure in a valid order;
- clear or work around a blocked route;
- choose another target when the original destination is unavailable; or
- recover when an action fails or the environment changes.

A typical level should be understandable in seconds and playable in roughly one to three minutes.

### 3.2 Core gameplay loop

1. **Discover:** See the goal, robot, objects and environment.
2. **Decide:** Choose an action or short sequence from intuitive options.
3. **Act:** The robot performs the selected action.
4. **React:** The environment responds; the action may succeed, fail or change the available choices.
5. **Adapt:** Revise the sequence, move an object, try another strategy or request an optional hint.
6. **Reward:** Receive clear feedback, stars and progression rewards.

Multiple valid solutions will be supported where practical. Scenario variations will change object positions, obstacles, targets, dependencies and available actions so that players cannot rely only on memorising one sequence.

### 3.3 Modes, progression and accessibility

The initial design includes Adventure mode (themed worlds and gradual introduction), Puzzle mode (self-contained challenges), Guided play (optional hints) and Challenge play (fewer hints and additional constraints). A daily/rotating challenge is a stretch feature, not a core dependency.

Progression will use stars, badges, unlockable stages and cosmetic rewards. The first release prioritises satisfying solo play and replayability over social networking. The intended audience includes casual players, students, families and people interested in puzzles or robots. No programming or robotics background is required. The interface will use plain language, visual goals, readable icons, keyboard and mouse input, and alternatives to drag-only interaction. Colour will not be the sole way to distinguish objects.

A lightweight public game experience is the target. Browser-build feasibility will be tested in Month 1. If browser performance or compatibility cannot be achieved within scope, the project will deliver a documented desktop prototype and a browser-accessible landing/demo page without claiming that the page itself is a playable game.

## 4. Turning Gameplay into Training Data

### 4.1 Episode capture

Every supported interaction will map to a defined action type rather than being stored only as an unlabelled click. An episode will include, where applicable:
- task/scenario ID, goal and success conditions;
- environment configuration and random seed;
- object, target, obstacle and robot identifiers;
- initial and relevant intermediate state;
- available actions at each decision point;
- player-selected action, parameters and sequence;
- action result and state transition;
- failure/constraint reason code;
- hint exposure and assistance context;
- retries, recovery choices and terminal outcome;
- game build, schema and task-definition versions; and
- consent/data-release eligibility, stored separately from direct identity.

Player intention, game-engine execution, task-evaluator result and model-generated suggestion must remain distinguishable.

### 4.2 Data quality

Not every player action is a good training label. Players may experiment, make random moves, abandon a level or succeed by chance. Episodes will be labelled as valid successful solutions, inefficient solutions, informative failures, recoveries, exploratory/incomplete sessions, invalid records or reviewed demonstrations suitable for a specified training use.

Quality controls will include schema and event-order validation, task-outcome verification, duplicate detection, plausibility checks and sampled human review. Optional explanations will be used selectively; players will not be required to write essays to progress. Failed and incomplete episodes will be preserved with accurate labels, not silently discarded or treated as positive demonstrations.

### 4.3 Consent and player choice

Gameplay access and research-data contribution will be separated. A person must be able to enjoy the game without agreeing to contribute research data. The consent flow will explain what is collected, why, whether it may be used for model training, retention and applicable rights. The applicant must confirm lawful basis, age policy, retention, controller/processor roles and hosting arrangements through legal review before public recruitment.

The core dataset will not collect audio, video, biometric or health data, precise location, contact lists or unnecessary device identifiers. Free text will be optional and screened for personal information. Public exports will contain reviewed, minimised records. Children will not be recruited for research in the initial study unless a separate safeguarding and consent protocol is approved.

## 5. Machine-Learning Objective and Technical Approach

### 5.1 Model target

The initial model learns **high-level strategy and action selection**, not raw motor control. Its input is a structured representation of the current task and environment. Its output is a ranked action/strategy candidate, with confidence or uncertainty where supported.

Examples include selecting which object to move first, choosing a feasible target, deciding whether to clear a route, selecting an alternative sequence when a dependency is violated, deciding whether to retry or revise a plan, and recognising when no valid action is currently available.

The action vocabulary will be bounded and typed. Each action has preconditions, parameters and expected effects. A deterministic task validator checks whether an action is permitted. The model cannot bypass this validation layer.

### 5.2 Learning pipeline

1. Capture consented gameplay episodes and state/action events.
2. Validate schema, event sequence, state transitions, outcomes and provenance.
3. Curate reviewed demonstrations, exploratory attempts, failures and incomplete records separately.
4. Split data by scenario families/configurations to reduce leakage from near-identical levels.
5. Establish rule-based and simple frequency/heuristic baselines.
6. Train a supervised action/strategy model using methods selected after dataset inspection; behaviour cloning or classification/ranking over structured features are candidates.
7. Evaluate on held-out scenarios against human and rule-based baselines.
8. Use error analysis to identify missing scenarios and ambiguous labels, then collect targeted additional episodes.

Reinforcement learning is optional only if the simulator provides a reliable reward/transition model and time permits. It is not required for the minimum project. A large language model is not a dependency of the initial strategy model.

### 5.3 Evaluation and robotics boundary

Evaluation will include top-1/top-k action prediction, task completion and constraint-violation rates when suggestions are executed in simulation, recovery success, performance by task family/difficulty, comparison with rule-based and human baselines, robustness to changed layouts and data coverage/annotation disagreement. Test configurations will be held out from training. Memorising level layouts will not be described as generalisation. Numerical targets will be set after measuring the first baseline and pilot dataset.

Any future robot integration requires a separate interface translating high-level decisions into robot-specific plans, followed by reachability, kinematic, collision, workspace, tool and safety checks. Physical robot control, real-world transfer and safety certification are outside this proposal's minimum deliverables.

## 6. Scope and Deliverables

The minimum viable game contains one polished world/theme, one friendly robot character, onboarding, short puzzle missions, bounded action vocabulary, success/failure feedback, retry, progression and consent-aware episode capture.

Three research task families share the same state/action framework:
1. **Pick, move and place:** select an object and valid destination.
2. **Sort and assign:** map objects to destinations using visible/configured attributes.
3. **Sequence and assemble:** complete a multi-step arrangement with order/support dependencies.

Obstacle and route recovery will be included only where reliably validated. Complex grasp physics, multi-robot coordination, unrestricted natural-language control, real robot deployment and a general-purpose robotics foundation model are out of scope.

**Deliverables**
- **D1:** Game design, architecture, mission rules, accessibility and action/data specification.
- **D2:** Playable 3D puzzle-adventure vertical slice with onboarding, missions and progression.
- **D3:** Consent-aware event recorder, versioned schema, data dictionary, validator and release procedure.
- **D4:** Curated dataset containing successful, failed, recovery and incomplete episodes with quality labels.
- **D5:** Reproducible baseline model for high-level strategy/action selection.
- **D6:** Evaluation report with held-out tests, baselines, error analysis and limitations.
- **D7:** Game instructions, setup guide, dataset description, model card, test results and roadmap.

## 7. Work Plan and Timeline

The eight-month schedule is a planning assumption and must be aligned with the programme's actual rules.

| Period | Work package | Main activities | Exit evidence |
|---|---|---|---|
| Month 1 | WP1 — Discovery and design | Validate audience and core loop; define missions, action vocabulary, architecture, schema draft, consent/rights plan and browser feasibility. | Design baseline, risk register and evaluation protocol. |
| Months 2–3 | WP2 — Game vertical slice | Build 3D world, robot character, interactions, mission system, onboarding, feedback and progression; implement core tasks. | Playable internal build and smoke-test results. |
| Months 3–4 | WP3 — Data platform | Implement event capture, episode lifecycle, versioning, consent separation, export, validation and quality reporting. | Valid sample episodes and reproducible export. |
| Months 4–5 | WP4 — Pilot and curation | Run usability sessions and a limited opt-in pilot; review accessibility, engagement, task balance and data quality. | Pilot report and curated dataset candidate. |
| Months 5–6 | WP5 — Model baseline and training | Implement rule-based baseline; create data splits; train and tune an initial strategy model. | Reproducible baseline and model candidate. |
| Months 7–8 | WP6 — Evaluation and release | Test held-out scenarios, analyse errors, fix critical defects and prepare approved releases/documentation. | Game prototype, dataset, model, evaluation and documentation. |

Work packages overlap intentionally. If browser delivery or a task family proves too costly, the project will protect the core loop, data quality and model evaluation rather than expand content at the expense of research validity.

## 8. Team Composition and Person-Hour Estimate

### 8.1 Estimation basis

The following is an effort estimate for the proposed scope, not a claim about people already hired. For planning, one person-month is assumed to equal 160 productive hours. The total is **3,600 person-hours (22.5 person-months)**, averaging approximately **2.8 full-time-equivalent contributors over eight months**. Roles may be part-time or combined only where the person has demonstrable competence in both disciplines.

| Role / expertise | Required capability | Estimated hours |
|---|---|---:|
| Game designer / product owner | Core loop, mission design, progression, difficulty, player motivation and acceptance criteria | 240 |
| Unity gameplay engineer | Unity architecture, 3D gameplay, interaction, UI integration, mission logic, performance and builds | 880 |
| 3D artist / technical artist | Robot character, environment kit, props, animation integration, optimisation and visual consistency | 320 |
| UX/UI and accessibility designer | Player flows, onboarding, usability, accessible interaction and playtest iteration | 160 |
| Robotics / task-planning engineer | Task/action vocabulary, state representation, preconditions/effects, validation and future robot-interface boundary | 280 |
| Machine-learning engineer / applied researcher | Baselines, dataset splits, model selection, training, evaluation, error analysis and model documentation | 560 |
| Data / backend engineer | Event storage/API, consent-state separation, exports, schema validation and data-quality tooling | 400 |
| QA / test engineer | Functional, regression, compatibility, data-integrity and reproducibility testing; test automation | 280 |
| Research / user-study specialist | Pilot protocol, participant materials, study execution, annotation review and analysis | 200 |
| Project manager / technical lead | Planning, coordination, risk, reporting, integration, quality gates and delivery management | 240 |
| Privacy / legal / IP specialist | Data-protection review, consent language, participant safeguards, asset licences and release review | 40 |
| **Total** |  | **3,600** |

### 8.2 Why these disciplines are needed

Unity gameplay and ML receive the largest allocations because the project must deliver both a genuinely playable game and a defensible learning experiment. Data/backend engineering is essential: without reliable event capture, versioning and validation, gameplay does not become a reusable training dataset. Robotics/task-planning expertise ensures that the action vocabulary and task constraints remain meaningful for later robotics research, even though physical robot control is not a core deliverable.

Game design and UX protect the public-facing experience from becoming a specialist research tool. The 3D/technical artist makes the world appealing while keeping assets optimised. QA and user-study effort test both software correctness and whether ordinary players understand and enjoy the game. Project management and privacy/IP review are explicit work, not assumed unpaid overhead.

Game design is not a substitute for UX research; Unity development is not a substitute for data engineering; and general software development is not a substitute for ML evaluation or robotics task validation.

### 8.3 Effort by work package

| Work package | Estimated hours |
|---|---:|
| WP1 — Discovery, game/research design and feasibility | 400 |
| WP2 — Playable game vertical slice | 1,000 |
| WP3 — Data capture, validation and governance tooling | 600 |
| WP4 — Pilot, usability and dataset curation | 440 |
| WP5 — Baselines, model training and evaluation | 760 |
| WP6 — Final QA, documentation and release preparation | 400 |
| **Total** | **3,600** |

These are person-hour estimates, not monetary costs. The financial budget must use actual applicant employment/subcontracting rates, eligible cost rules, indirect costs, taxes, hosting, software/equipment, participant compensation if permitted, funding rate and programme caps. No hourly rate, salary, partner contribution or requested grant amount is invented.

## 9. Success Measures and Acceptance Criteria

Final numerical targets will be set after measuring the first baseline. Proposed acceptance areas are:

**Game quality**
- A new player understands the first mission without robotics or programming knowledge.
- Core missions can be completed using documented input methods.
- Success, failure, retry and hints have clear feedback.
- Playtests record comprehension, completion, abandonment, usability issues and qualitative feedback.
- Performance and compatibility are measured on agreed target devices/platforms.

**Data quality**
- Every released episode has a valid schema version, scenario/build reference and ordered event sequence.
- Player actions, system actions, model suggestions and task-evaluator results are distinguishable.
- Failed, successful, exploratory and incomplete episodes are not conflated.
- Episode outcomes agree with task-evaluator evidence.
- Dataset release passes documented privacy, rights and quality checks.

**Model quality**
- A rule-based baseline exists before learned-model claims.
- Train/validation/test splits reduce scenario leakage.
- Results are reported by task family and difficulty, not only as one aggregate.
- Model suggestions pass the same deterministic task constraints as other actions.
- Performance is compared with baselines on unseen configurations.
- Failure cases, uncertainty and out-of-scope conditions are documented.

**Research validity**
- The dataset includes successful, unsuccessful and recovery episodes.
- Annotation quality and disagreement are measured on a reviewed subset.
- Generalisation claims are limited to tested tasks and scenario distributions.
- No physical-robot transfer claim is made without a separate experiment.

## 10. Ethics, Privacy, Rights and Responsible Release

RoboQuest will apply privacy-by-design and data minimisation. Research participation and gameplay access will be separate. Only data needed for the stated research purpose will be collected. The core dataset will not include special-category personal data, health information, biometric identifiers, audio or video.

Consent, age suitability, retention, withdrawal, controller/processor roles, hosting region and lawful basis must be determined through applicant-specific legal review before public data collection. Direct identifiers and account data, if needed for game operation, will be stored separately from research episodes and excluded from public training exports. Public releases will be screened for personal information and third-party rights.

All third-party software, game assets, fonts, sound effects, models and robot descriptions will be entered into an asset-rights register. Open-source licences and attribution obligations will be preserved. The project will not imply that the entire game or dataset is open source until the applicant selects and verifies the project licence and third-party compatibility.

Model and dataset documentation will describe intended use, task coverage, known biases, simulator limitations, data provenance and prohibited interpretations. Game scores will not be used as a proxy for intelligence, employability or personal characteristics.

## 11. Innovation and Expected Impact

RoboQuest integrates a public-friendly puzzle-adventure with a structured human problem-solving data pipeline and a measurable strategy-learning experiment. The game makes participation intuitive; the event model makes behaviour interpretable; quality controls make data inspectable; and held-out evaluation makes model claims testable.

Expected outputs are a playable 3D puzzle-adventure prototype, reusable task/action representation, consent-aware capture pipeline, curated dataset, baseline high-level strategy model, benchmark/evaluation report and a modular foundation for later robot-planning research.

Potential audiences include robotics researchers, AI and simulation developers, educators, students and game-based learning communities. These are intended audiences, not confirmed customers or partners. Adoption will be assessed through documented user feedback, independent reproduction where feasible, measured dataset reuse/downloads and follow-on experiments if they occur. No market size, revenue, partner commitment or real-world deployment is assumed.

Simulation may reduce the need for physical robot-cell access during early exploration of high-level strategies, but no quantified energy savings or replacement of physical validation is claimed. Educational value will be assessed through usability and learning studies rather than assumed.

## 12. Risks and Mitigation

| Risk | Potential effect | Mitigation |
|---|---|---|
| Game feels like a research tool | Low engagement and insufficient diverse play | Prioritise a clear character, short missions, satisfying feedback and non-specialist playtests. |
| Noisy or low-quality player actions | Weak training signal | Structured action vocabulary, accurate outcome labels, validation, filtering and sampled review. |
| Narrow player or strategy coverage | Poor generalisation | Recruit diverse consenting testers where feasible, vary scenarios and report coverage limits. |
| Model memorises levels | Inflated evaluation | Split by scenario families/configurations and test on held-out layouts and combinations. |
| Browser performance is inadequate | Reduced accessibility | Test feasibility in Month 1; optimise scope; retain desktop prototype fallback without claiming browser playability. |
| Scope expands into full robotics simulation | Delayed game/model deliverables | Keep low-level robot control, multi-robot, advanced grasp physics and real hardware outside core scope. |
| Privacy or asset-rights issue | Release delay | Separate consent from gameplay, minimise data, maintain rights register and enforce release gates. |
| Insufficient data for useful model | Weak or inconclusive ML results | Deliver rule-based baselines, report negative findings honestly and prioritise valid data/evaluation. |

## 13. Governance and Project Management

A technical lead maintains architecture, integration and release gates. The game designer/product owner maintains the mission backlog and player-experience acceptance criteria. The ML/research lead owns data splits, baselines, training and evaluation. The data engineer owns event integrity, schema versioning and exports. QA independently verifies acceptance criteria. Privacy/legal review is required before participant data collection and public dataset release.

The project will use version-controlled source, reproducible build instructions, issue tracking, documented decisions and milestone reviews. Changes to action vocabulary, task definitions or event schema will be versioned because they affect the meaning and comparability of training examples.

## 14. Relationship to the Current Prototype

Existing RoboQuest materials provide an initial starting point: a public repository and showcase page, Unity project, simple pick-and-place demonstrator and a Unity-independent core with 26 passing self-tests at the time of the latest recorded check. These assets demonstrate early preparation and a basic scripted interaction.

They do **not** establish that the proposed public game, data platform or learning model is complete. The current Unity demonstrator is not a finished player-facing adventure game. The imported xArm6 description and visual model have not been validated as a complete articulated robot with working IK, collision checking or physical grasping. The 26 core tests validate only the tested software core, not the Unity scene, robot model, full game, dataset pipeline or trained model.

The first funded technical task is to convert the proof of concept into a player-centred vertical slice and validate data capture before scaling content or collecting public data.

## 15. Assumptions to Confirm Before Submission

The applicant must confirm: legal entity, country, eligibility, ownership and authorised representative; exact call version, deadline, stage structure, eligible costs and funding rate; whether the proposed duration and deliverables are permitted; actual staff availability and rates; final platform target and browser feasibility; hosting, data location, access control and retention; recruitment route, age policy, consent and privacy notices; asset and project licences; any required GRAIL interfaces, data tiers, templates or warranty language; and final budget, cash flow, co-funding and contingency.

No applicant credentials, partners, user-study results, market validation, legal approvals, funding amount or technical results are invented. These must be added only when verified.

## 16. Conclusion

RoboQuest proposes a simple but powerful idea: let people enjoy helping a friendly robot solve puzzles, while the game carefully records decisions and outcomes that can teach a model how to choose better problem-solving strategies.

The player sees an adventure. The research team receives structured evidence. The model is trained and evaluated against measurable tasks. By focusing the first model on high-level strategy selection, using deterministic task validation and separating game engagement from data quality, RoboQuest can pursue an ambitious learning objective without pretending that a puzzle game is already a physical robot controller.

**RoboQuest: Play the puzzle. Guide the robot. Teach better decisions.**
