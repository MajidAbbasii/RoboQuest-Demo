# RoboQuest — Mission Progression and Tutorial Content Design

**Status:** Proposed content and progression baseline. Mission scripts, hint text and progression rules are design material; they have not been implemented or tested with users.

## 1. Learning and gameplay purpose

RoboQuest teaches the player to supervise a simulated robot through a repeatable Plan–Execute–Fail–Diagnose–Repair–Validate cycle. It does not teach manual joint control, industrial robot programming, computer vision or real-world robot safety certification. Learning objectives are task-level and observable in the episode trace.

By the end of the core sequence, a player should be able to:

1. Read a mission brief and identify objects, goals and relevant constraints.
2. Construct or confirm a high-level plan using the supported ActionCards.
3. Distinguish a planning/constraint rejection from an unexpected robot or simulation fault.
4. Diagnose a task-specific failure using evidence rather than guessing.
5. Explain the causal reason for the failure in their own words.
6. Make a relevant task-level repair, submit a new plan revision and wait for revalidation.
7. Interpret the difference between human-repair quality, robot/task outcome and episode/data quality.

The tutorial must not imply that success in these bounded simulated tasks proves general reasoning ability or readiness to operate a physical robot.

## 2. Progression model

Use a short, configurable three-stage onboarding path followed by selectable practice. It maps to the narrative's Learn → Diagnose and Recover → Adapt progression without creating a fourth task family or requiring a rigid unlock path.

| Stage | Mission | Main learning objective | Assistance | Completion evidence |
|---|---|---|---|---|
| 1 — Learn | Pick-and-place valid baseline | Understand the workbench, mission brief, ActionCards, plan validation and autonomous execution. | Guided, fully explained; worked baseline available. | Player submits/ confirms a valid plan and observes the task evaluator's successful postconditions. |
| 2 — Diagnose and Recover | Pick-and-place unreachable-pick case | Read failure evidence, select diagnosis, explain cause, revise pose and retry. | Guided, progressive hints; hint does not silently edit plan. | Valid diagnosis and repair are recorded; robot revalidates and completes the task, or the episode clearly records why recovery did not complete. |
| 3 — Adapt | Sorting and stacking recovery missions | Transfer the same cycle to destination mapping and order/support dependencies. | Guided first exposure; optional reduced-hint challenge replay. | Corrected mapping and corrected stack dependency each pass their task-specific evaluator checks. |

After onboarding, all three task families remain selectable in either mode. Do not lock access to a task solely because a player received a low formative score. If a staged tutorial is revisited, preserve prior episodes and create new episode IDs.

## 3. Shared mission template

Each mission uses the same content template:

1. **Mission title and context:** short, neutral description of the robot's objective.
2. **Goal:** one clear outcome, expressed in plain language and mirrored by the task evaluator.
3. **Scene orientation:** identify the robot, objects, source/target fixtures and relevant labels.
4. **Constraints:** state only the constraints relevant to the current mission; define technical terms on first use.
5. **Plan preview:** show available ActionCards and explain which are planning directives versus robot-executable manipulation actions.
6. **Player action:** build or confirm the plan; guided mode may present a worked example but must make user confirmation/edits explicit.
7. **Execution observation:** highlight the active card and show authoritative state changes.
8. **Failure moment (where applicable):** pause at the deterministic scripted failure and surface evidence without revealing the diagnosis automatically in challenge mode.
9. **Diagnosis and explanation:** ask what failed and why; collect controlled diagnosis plus optional natural-language explanation.
10. **Repair and retry:** enable only task-appropriate repair controls; preview changes and submit a new revision for validation.
11. **Debrief:** show task outcome, human contribution, robot/task execution and data-quality status separately; point to evidence.

Every mission brief, prompt, hint, diagnosis choice and debrief content must be versioned and localisable. Record content version and hint IDs shown/requested in the episode context.

## 4. Task-specific mission scripts

### 4.1 Pick-and-place — Learn

**Player-facing objective:** Move the box from the source area into the marked target area using the robot's action plan.

**Concepts introduced:** scene selection, entity references, approach/grasp/lift/transfer/lower/release, plan validation, target-region postconditions.

**Guided sequence:**

1. Point out the box, source region, target region, robot base and gripper.
2. Explain that ActionCards describe high-level intent; the robot executes validated actions autonomously.
3. Present a valid baseline plan and ask the player to inspect/confirm its object and target references.
4. Validate and execute; highlight the current card without requiring manual steering.
5. Debrief grasp, transport and target placement checks.

**Optional challenge replay:** hide the worked plan; ask the player to construct the same valid sequence from the card catalogue.

### 4.2 Pick-and-place — Diagnose and Recover

**Player-facing objective:** The robot cannot safely reach the proposed pick pose. Find the cause and correct the plan or box position.

**Concepts introduced:** reachability/IK evidence, rejected-before-dispatch semantics, diagnosis versus machine reason code, immutable plan revision, revalidation.

**Guided hint ladder:**

- Hint 1: direct attention to the highlighted box and proposed pick pose.
- Hint 2: explain that the configured reachability check says the pose is outside the validated reachable set; define reachability in plain language.
- Hint 3: suggest moving the box into a feasible region or revising the pick pose, without applying the change.
- Worked explanation: provide an example causal explanation only after the player has attempted or requested the worked solution.

**Challenge behaviour:** show the evidence and ask the player to identify the problem; do not reveal the diagnosis label or repair choice unless the player requests help. The robot must remain paused/rejected until an accepted repair is revalidated.

### 4.3 Sorting — Adapt

**Player-facing objective:** Assign each object to the bin matching its configured attribute and correct the deliberately incorrect destination assignment.

**Concepts introduced:** object-to-bin mapping, semantic labels, pre-release goal gate, correcting a task directive rather than changing robot motion.

**Guided hint ladder:**

- Hint 1: compare the highlighted object's label with the destination-bin labels.
- Hint 2: inspect the expected and selected bin IDs shown in the evidence panel.
- Hint 3: revise the object's `assign_destination` directive; the robot will repeat/resume the affected transfer after validation.

The interface must communicate sort attributes with text/icon/shape as well as colour. The evaluator reads configured metadata, not visual colour recognition.

### 4.4 Stacking — Adapt

**Player-facing objective:** Build the required three-block arrangement while respecting the specified order and support relation.

**Concepts introduced:** precedence, `place_on`, dependency graph, cycle/invalid-order evidence and validation before release.

**Guided hint ladder:**

- Hint 1: highlight the block whose placement is blocked and its required support.
- Hint 2: show the expected dependency as a simple text/diagram relation.
- Hint 3: revise the order or `place_on` relation so that every block has a valid prerequisite.

The tutorial must not teach that visual overlap alone proves a stable stack. Completion is determined by the task evaluator's placement/support checks and the configured stability validation.

## 5. Guided and Challenge mode rules

| Behaviour | Guided/tutorial | Challenge/recovery |
|---|---|---|
| Mission brief | Detailed, with definitions | Concise, with help available on demand |
| ActionCard introduction | Inline explanations and worked example | Short descriptions; details on demand |
| Plan construction | Suggested sequence; player confirms/edits | Player constructs/confirms plan |
| Failure evidence | Highlighted with progressive hints | Evidence visible; diagnosis not revealed automatically |
| Repair | Task-specific prompts and optional worked solution | Player chooses and submits repair |
| Feedback | Explanatory, step-by-step | Concise summary with evidence drill-down |
| Safety/validation | Identical rules | Identical rules |

Hints must never silently change a plan, move an object, bypass a validation gate or cause a retry. On-demand help remains available in challenge mode for accessibility; record the help/hint exposure rather than penalising it. The same task success conditions apply in both modes.

## 6. Hint and explanation design

Hints are layered from attention guidance to evidence interpretation to possible repair strategy. Each hint has a stable `hint_id`, content version, task/stage applicability, trigger policy and exposure event. Distinguish a hint offered, displayed, requested, dismissed and accepted where the UI can reliably observe those actions.

Natural-language explanation prompts should ask for causal reasoning (for example, "What constraint made this pick pose invalid?") rather than demand a particular phrase. Score causal correctness against evidence, not grammar, spelling, length, accent or writing style. Provide a structured/selectable explanation aid for users who cannot or prefer not to type freely; record the input mode so analysis can account for it.

## 7. Progress, replay and completion rules

- Track tutorial stage completion as a learning-flow state, separate from episode outcome and evaluation score.
- A stage may be marked `completed` only when its required interaction and task-evidence criteria are met; viewing a hint or reaching a screen is not completion.
- Permit replay and practice without erasing or overwriting prior episodes.
- Do not require a minimum human score to unlock the next task. Offer optional practice based on the user's chosen support level.
- Distinguish `task_completed`, `recovery_failed`, `aborted`, `incomplete` and runtime/system-fault outcomes according to the episode/task contracts.
- A correct diagnosis/repair followed by an unrelated robot fault may receive positive human-contribution feedback while the task remains unsuccessful or incomplete.
- The first prototype uses local/session-level progression only; accounts, cloud sync, public profiles, achievements economy and leaderboards are deferred.

## 8. Content and event data requirements

Record, where applicable:

- mission/stage ID, task/scenario ID, gameplay mode and content version;
- tutorial step shown/completed/skipped and timestamp/order;
- hint ID, version, offer/display/request/dismiss/accept event and related plan revision;
- worked-example exposure and whether the player edited/confirmed the example;
- diagnosis prompt/version, selected diagnosis, explanation input mode and explanation reference;
- repair prompt, proposed change, submitted plan revision, validation result and retry link;
- debrief version and feedback dimensions displayed.

Do not record unnecessary personal data. Free-text explanations follow the privacy screening and retention policy in `data-governance-and-rights.md`. Participant identity/consent references, if any, remain separate from episode records.

## 9. Content acceptance and pilot checks

1. A first-time player can state the goal and identify relevant objects/targets after the briefing.
2. Guided onboarding introduces plan directives versus executable manipulation cards without teaching direct joint control.
3. Each scripted failure is repeatable and the hint ladder reveals progressively more information without changing task state.
4. A hint never changes a plan or bypasses validation; all displayed/requested hints are traceable.
5. Sorting and stacking tutorials explain semantic mapping and dependency/support rules without relying only on colour or visual overlap.
6. Challenge mode preserves access to evidence and accessibility help while avoiding automatic diagnosis/repair.
7. A valid repair creates a new plan revision; prior attempts and tutorial interactions remain inspectable.
8. Task completion, tutorial-stage completion and evaluation score are separate states.
9. Players can replay a mission without overwriting prior episode data or being blocked by a low formative score.
10. Debrief clearly distinguishes human contribution, robot/task result and data-quality status.
11. Content is tested for clarity, localisation, keyboard access and accessibility with representative users before research claims are made.

## 10. Deferred content scope

Branching narrative, competitive rankings, daily challenges, multiplayer/co-op, user accounts, cloud progression, unlockable robot hardware, adaptive AI tutors and personalised difficulty algorithms are outside the first prototype. Difficulty variation is initially controlled by documented scenario parameters and assistance settings, not opaque automated adaptation.
