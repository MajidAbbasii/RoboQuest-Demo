# RoboQuest — UI/UX and Gameplay Interaction Specification

**Status:** Proposed interaction design baseline. This document defines screens, user journeys, controls, feedback and accessibility requirements; it is not an implemented or usability-tested interface.

## 1. UX goals and interaction principles

The interface must make supervisory robot planning understandable without requiring users to know robotics or control robot joints. It should make the Plan–Execute–Fail–Diagnose–Repair–Validate cycle visible, explain why an action is blocked, and preserve the distinction between human decisions and autonomous robot execution.

Core principles:

- **One primary task at a time:** one active task, one robot and one episode workflow.
- **World plus plan:** keep the 3D workbench and the current action plan visible together during planning and recovery.
- **Progressive disclosure:** show a concise explanation first; expose technical evidence (pose, frame, IK/check result, entity IDs) on demand.
- **No hidden automation:** clearly distinguish user-authored plans, system validation, robot execution and evaluator decisions.
- **Safe by construction:** UI can submit high-level task requests only. It cannot issue joint/velocity/torque commands, teleport objects to declare success, or set episode state.
- **Evidence-linked feedback:** every failure and evaluation message points to the relevant action, object, constraint or recorded event.
- **Consistent task vocabulary:** reuse the same card patterns and status language across pick-and-place, sorting and stacking.

## 2. Information architecture and screen flow

The first prototype uses a desktop-first single-window layout. The 3D scene is the central work area; task instructions, plan editing and evidence panels surround it. The interface does not require separate Unity scenes for each screen.

| Screen / state | Purpose | Primary user action | Exit / next state |
|---|---|---|---|
| Home / Mission Select | Explain RoboQuest and select a task family, scenario and gameplay mode. | Select Pick-and-place, Sorting or Stacking; choose Guided or Challenge. | Mission Briefing |
| Mission Briefing | State goal, objects, target configuration, success conditions and controls. | Review brief and start episode. | Planning Workspace |
| Planning Workspace | Inspect scene and create/confirm a high-level action plan. | Add, order and configure supported action cards; validate/submit plan. | Executing or Validation Feedback |
| Execution View | Observe autonomous robot execution and current action progress. | Observe; pause/abort only through allowed orchestrator requests. | Planning continuation, Failure & Repair, or Results |
| Failure & Repair | Explain the blocked action, inspect evidence, diagnose and repair. | Select diagnosis, write explanation, edit relevant task-level parameters/cards, submit repair and retry. | Revalidation, then Execution View or further repair |
| Mission Feedback | Show task outcome and the three independent evaluation dimensions. | Review evidence-linked feedback and continue. | Session Summary |
| Session Summary | Show episode status, key events and export/continue availability. | Return to missions or review episode details. | Home / Mission Select |

Pause/settings and help are overlays available from appropriate states; they must not create an alternate path around the orchestrator state machine. A user may abort an episode where allowed, but abort is recorded and is not shown as task success.

## 3. Persistent gameplay layout

The Planning, Execution and Failure & Repair states share a stable shell:

1. **Top mission bar:** task name, episode progress/state, mode indicator, current objective and pause/help controls.
2. **Central 3D workbench:** robot, objects, fixtures, target zones and non-authoritative visual guides. Selected entities receive a visible outline and a text label/ID in the inspector.
3. **Plan panel:** ordered ActionCards, plan revision, card status and controls to add, configure, reorder, remove or submit cards when permitted.
4. **Context/inspector panel:** selected action/entity details, valid parameter choices, units and relevant constraints.
5. **Bottom event/status strip:** latest validation/execution event, current action and concise state text; expandable event history shows the trace in sequence.

On narrower windows, secondary panels may collapse into tabs, but the active task, current state, selected object/action and primary next action must remain discoverable. Avoid placing critical instructions only in transient tooltips.

## 4. Planning workspace and ActionCard interaction

The user builds or confirms a plan using a controlled catalogue of supported cards. The catalogue is filtered by the active task and current plan context. Planning directives (`assign_destination`, `set_order`, `place_on`) are visually distinguished from executable manipulation cards (`approach`, `grasp`, `lift`, `transfer`, `lower`, `release`); directives configure task intent and are not displayed as robot motion.

Each card displays:

- action name and concise plain-language purpose;
- referenced object/entity using a stable display label;
- editable parameters with explicit units and coordinate-frame labels where applicable;
- dependencies/preconditions and expected effect in expandable detail;
- status: Draft, Needs attention, Validating, Validated, Rejected, Executing or Completed;
- validation message and evidence link when rejected.

Interaction rules:

- Add cards from the supported catalogue; reorder only where task dependencies permit it.
- Use constrained selectors for object IDs, bins, targets, order and support relations; do not require users to type raw IDs.
- Use scene selection to populate an entity reference, then confirm it in the card.
- Show invalid/missing parameters inline before submission, while retaining the orchestrator/validator as the authority for final acceptance.
- Submitting creates a new immutable plan revision. Editing a submitted plan creates another revision; never silently rewrite an earlier plan.
- Disable editing of the currently executing action sequence except through an explicit pause/repair path.
- Do not offer direct joint-angle, velocity, torque or raw trajectory editing.

The 3D scene may support selection and bounded task-level placement interactions. Dragging the pick-and-place box is an explicit repair affordance only when the episode is paused for that repair; the new pose is submitted as a proposed scene/task change, validated, and recorded. A drag must not teleport the object into a successful state or bypass collision/reachability checks. Sorting and stacking repairs use the mapping/order/support controls in the task panel; they do not depend on freeform dragging.

## 5. Task-specific interaction patterns

### Pick-and-place

- Briefing highlights the source region, box and target region.
- The plan panel presents the supported approach–grasp–lift–transfer–lower–release sequence.
- On an unreachable pick failure, the scene highlights the box and proposed pick pose; the evidence panel explains that the pose failed the configured reachability/IK check.
- The user chooses the unreachable-pose diagnosis, writes a causal explanation, and moves the box or revises the pick pose using the bounded repair control.
- The user previews the proposed pose, submits the repair and waits for revalidation before retry.

### Sorting

- Briefing shows each object's configured attribute and labelled destination bins. Attribute meaning is communicated through text/icon/shape as well as colour; colour alone never carries the mapping.
- The plan panel exposes an object-to-bin assignment table and associated pick/place actions.
- On destination mismatch, the affected object and expected/selected bins are highlighted; release remains blocked.
- The user corrects the assignment, explains the mismatch and submits a new plan revision. The robot resumes/repeats the affected transfer only after validation.

### Stacking / ordered placement

- Briefing shows the required stack/order as both a visual preview and a textual dependency list.
- The plan panel exposes a clear order/dependency editor; support relationships are represented as `place_on` choices.
- On an invalid order/support failure, highlight the affected blocks and violated dependency; explain which block must support or precede another.
- The user revises the order/support relation and submits it for validation before retry.

## 6. Failure, diagnosis and repair panel

When a scripted failure or recoverable constraint rejection occurs, the scene enters a clearly marked paused state. The panel contains:

1. **What happened:** concise plain-language description, affected object/action and whether motion/release was blocked.
2. **Evidence:** expected versus observed value, relevant pose/frame or mapping/dependency, machine reason code and expandable technical detail.
3. **Diagnosis:** controlled task-appropriate category selector plus a short free-text explanation. The UI distinguishes the human's explanation from the machine reason code.
4. **Repair:** only the relevant task-level controls/cards are enabled; the proposed change is previewed and summarised before submission.
5. **Revalidate and Retry:** enabled only after a repair is submitted and the orchestrator permits the transition. A button click is not presented as success; the UI waits for an accepted response and later execution/evaluator events.

If the repair is rejected, show the new reason and preserve the previous diagnosis/repair attempt. If an unexpected robot/controller/physics fault occurs, show a distinct system-fault presentation and do not mislabel it as the intended learning failure. If evidence is unavailable, state that it is unavailable rather than fabricating a diagnosis.

## 7. Guided and Challenge modes

Both modes use the same task rules, cards, validation, event schema and success conditions. They differ only in assistance and presentation:

- **Guided/tutorial:** objective checklist, progressive hints, short explanations for each card, a worked baseline and optional next-step prompts. Hints are requested or shown through explicit events and their exposure is recorded.
- **Challenge/recovery:** concise mission brief, reduced automatic hints and user-led plan/diagnosis/repair. On-demand help remains available for accessibility and must be logged as assistance context.

Neither mode changes robot safety constraints or task success criteria. Feedback and analysis must show the mode and hint exposure; raw results from the two modes must not be pooled without an explicit study design.

The staged onboarding sequence, task-specific lesson objectives, detailed hint ladders, progression/replay rules and tutorial-content acceptance checks are specified in `mission-and-tutorial-design.md`.

## 8. Execution, feedback and session summary

During execution, the plan panel marks the active card and completed steps. The scene may show a restrained path/target preview where supported, but must distinguish planned intent from measured execution. Provide clear states for validating, executing, paused, completed, aborted and system fault. Pause/abort controls submit requests to the orchestrator; they do not directly manipulate the articulation.

The feedback screen reports independent groups:

- **Human contribution:** diagnosis, causal explanation, repair validity and evidence use, with formative rubric level/score and supporting evidence.
- **Robot/task execution:** safety/constraint gates, scripted-failure detection, task postconditions, recovery outcome and any runtime fault.
- **Episode/data quality:** trace completeness, provenance, schema and validation status; this is not a player-performance score.

Show action count, retry count and simulation duration as descriptive context, not primary penalties in the initial version. Explain that a valid human repair can coexist with a later robot fault, and that correctly blocking an unsafe action is positive safety behaviour but not task completion. Do not display a public leaderboard or claim validated learning/intelligence measurement. If human scoring is not available or the episode is incomplete, display `Not scored` rather than zero.

Session Summary links to the episode timeline and, where permitted, a downloadable/exported record. Export availability depends on data validation and access policy; the UI must not imply that a private or invalid episode is publicly released.

## 9. Visual language, feedback and accessibility

- Use consistent text labels and icons alongside colour for all states; never use colour as the only signal for bins, errors, success or selection.
- Pair every critical icon/status with a readable label and, where useful, a short explanation.
- Use plain language first and expandable technical detail second. Define terms such as reachability, IK and support dependency on first use.
- Provide keyboard navigation for all non-spatial controls, visible focus, logical tab order and shortcuts only when discoverable and remappable.
- Do not make drag-and-drop the only way to complete a task; provide numeric/select-based alternatives for pose or entity selection wherever feasible.
- Support scalable text, adequate contrast, non-colour status cues, adjustable audio/motion settings and reduced camera motion.
- Avoid flashing failure effects, camera shake and forced rapid timing. Do not score spelling, grammar, accent or writing style in human explanations.
- Provide captions/text equivalents for audio cues; audio is supplementary, not required to understand a state change.
- Keep camera orbit/zoom controls separate from task manipulation; provide a reset-view action and prevent camera movement from changing world coordinates.

Accessibility targets and supported input devices must be tested with users; this design does not claim formal conformance to a particular accessibility standard yet.

## 10. Error, recovery and empty-state behaviour

- **No valid plan:** explain which required cards/parameters are missing; preserve the draft.
- **Validation rejected:** identify the failed check, affected card and evidence; never auto-correct silently.
- **Stale plan or episode:** explain that the view is out of date, refresh the authoritative state and prevent submission against a stale revision.
- **Robot execution fault:** pause/stop, distinguish it from scripted task failure, preserve diagnostic evidence and offer only safe permitted actions.
- **Recorder/export failure:** clearly mark trace/export as incomplete; do not report a fully captured episode.
- **Missing evidence:** show `Unavailable`/`Not evaluated`; do not infer a pass or score.
- **User abort:** confirm where appropriate, record the abort reason, and label the episode `aborted` rather than successful.

## 11. UI-to-system boundaries

The UI communicates through the documented orchestrator requests: start episode, submit plan, submit diagnosis, submit repair and abort. It subscribes to authoritative state, validation, execution, evaluator and recorder events. The UI may display state and collect user input, but:

- only the orchestrator controls episode-state transitions;
- only the validator authorises an action for dispatch;
- only the robot adapter executes accepted high-level actions;
- only the task evaluator determines task postconditions and completion;
- only the recorder/export validator determines trace and export validity.

The proposed Unity hierarchy in `technical-architecture.md` remains authoritative for ownership: `UI_Root` is separate from the robot/world hierarchy and has no direct joint-control path.

## 12. UI/UX acceptance checks

1. A first-time user can identify the objective, mode and available next action from the mission brief without relying on hidden controls.
2. All three task families can be planned/repaired using the shared UI shell and task-specific controls; task switching does not duplicate the robot or shared systems.
3. Planning directives are distinguishable from executable manipulation actions.
4. Invalid cards show actionable feedback and cannot bypass orchestrator validation.
5. Scripted failures visibly pause the workflow and expose the relevant evidence and diagnosis controls.
6. Human explanation, machine reason code and repair change are captured as separate records.
7. Repair submission creates a new plan revision; prior plans and failed attempts remain inspectable.
8. Retry is enabled only after accepted revalidation; UI acknowledgement is never confused with robot/task success.
9. Unexpected execution faults, aborts and recorder/export failures are distinguishable from scripted failures and successful completion.
10. Feedback shows human, robot/task and data-quality results separately; unscored values are not shown as zero.
11. Guided/challenge mode and hint exposure are recorded and visible in the session summary.
12. Critical information is not conveyed by colour alone; keyboard and non-drag alternatives exist for essential controls.
13. No UI interaction can command raw joints, bypass safety validation or directly declare task success.

## 13. Deferred UI scope

Multiplayer, social feeds, public leaderboards, user profiles with public rankings, custom robot/joint editors, VR/AR, voice-only interaction, unrestricted scene building and advanced replay/video editing are outside the initial prototype. A full replay viewer may be considered after the structured event timeline and dataset export are validated.
