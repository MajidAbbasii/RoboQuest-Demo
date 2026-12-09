# RoboQuest — First Prototype Scenario

**Scenario ID:** RQ-SC-001  
**Working title:** Robotic Arm Box Transfer  
**Status:** Core scope bounded; scenario and game mechanics remain to be implemented and validated.

## Initial planning method

The demonstrator will use a transparent, rule-based planner rather than depending on a trained model or external AI service. It will check whether the requested pick pose is within the simulated arm's defined reachable workspace, select a feasible pick-and-place action sequence, and recompute the sequence after the human correction. This makes the first failure and recovery path deterministic and easier to inspect in the episode log. Learned or AI-assisted planning is a possible later extension, not a dependency for the initial prototype.

## Objective

The simulated robotic arm must pick up one box from a marked starting area and place it on a marked target surface.

## Intended user experience

1. The user selects or starts the box-transfer mission.
2. The system presents the scene, task goal, and success conditions.
3. The user arranges or confirms a high-level plan using atomic-action cards (approach, grasp, lift, transfer, lower, release). The user does not control individual robot joints or continuously steer the arm.
4. The robot executes the selected plan and the system records the planned and executed actions.
5. A reproducible failure condition is introduced or encountered.
6. The user selects the failure category and writes a short explanation of the likely cause.
7. The user proposes a feasible, reachable box/pick pose through the bounded repair interaction. Mouse dragging may be supported, but a non-drag selection/input alternative must also be available; the proposed change is previewed and submitted for validation.
8. After the repair is accepted and revalidated, the user requests **Retry**; the robot autonomously checks reachability, replans or recomputes its approach, and retries the pick-and-place task.
9. The system validates the outcome, provides separate feedback on human diagnosis/explanation/repair, robot/task execution and episode/data quality, and stores completion time and retries as descriptive context with the complete episode trace.

## Initial scope boundaries

- One simulated robotic arm.
- One box and one target surface.
- One baseline successful pick-and-place attempt.
- At least one repeatable failure-and-repair path for the pre-submission demonstrator.
- Structured event logging for the initial plan, actions, failure, human intervention, revised attempt, and final result.
- Human-provided or human-confirmed atomic-action plans, failure diagnoses, short natural-language explanations, and recovery annotations.
- Three-step mission progression (learn, diagnose/recover, adapt) and separate formative feedback on diagnosis, explanation, repair validity, robot/task outcome and data quality; retry count is descriptive context.

## Success conditions to define and test

- **Grasp and lift:** the arm establishes a grasp and lifts the box clear of the starting surface.
- **Transport:** the box is moved toward the target without being dropped.
- **Placement and release:** the arm releases the box, which remains within the marked target area.
- **Episode recording:** the system stores the required event sequence and a final success/failure status.

An episode is successful only if all four conditions pass. If any condition fails, the episode is recorded as unsuccessful and the failed condition is identified in the validation result.

Exact tolerances, coordinates, timing limits, and data fields will be set after the Unity scene and robot model are selected and tested. These are prototype design criteria, not official call thresholds.

## Selected first failure scenario

### RQ-FL-001 — Unreachable pick pose

The initial box position or requested pick pose is outside the robotic arm's defined reachable workspace. The robot must detect that the target cannot be reached with the current configuration and must not report a successful grasp.

The human selects the failure category, explains the likely cause in natural language, and proposes a feasible box/pick pose through the bounded 3D repair interaction. Mouse dragging may be used, but the UI/UX baseline also requires a non-drag alternative for essential controls. The proposed change is previewed and submitted for validation; only after accepted revalidation may the user request **Retry**. The robot—not the human—performs the new reachability check, replans or recomputes its approach, and retries the pick-and-place mission autonomously. The capture tool records the original box pose, initial human-confirmed action plan, reachability result, failure event, human diagnosis and explanation, proposed repair (including the revised box/pick pose), validation and retry events, revised plan or approach, robot actions, and final outcome. The interaction must distinguish human input from robot-generated actions in the episode trace.

This is the first selected failure mode because it can be made deterministic and repeatable in a controlled simulation. The correction interface will support bounded scene manipulation and a non-drag alternative; Retry remains gated by accepted revalidation. The exact reachability test, workspace boundary, input constraints and success tolerances will be set and tested during Unity implementation.

## Additional failure scenario candidates

- **Blocked transfer route (stretch objective only):** an obstacle prevents the planned transfer; the human revises the route or action order. Include this only if collision checking and recovery can be implemented and validated without putting the core deliverables at risk.

Different reachable box start poses and target positions, including a workspace-boundary case, are parameterised variations of the same box-transfer task rather than additional task families. Unstable-grasp simulation is deferred from the first release because it adds a separate contact-physics and validation problem. The core demonstrator remains the reachable baseline plus the deterministic unreachable-pick failure-and-repair loop; additional failure mechanisms will be considered only after that loop is reliable.
