# RoboQuest Demo 0.2.0 — verified scope

## Included in this demo

- A runtime-generated, colourful 3D puzzle level launched automatically when the Unity scene enters Play Mode.
- Keyboard movement, a route obstacle, a pick-up/drop interaction, a delivery goal and restart.
- Explicit attempt, success and failure events for navigation and object interaction.
- Append-only JSONL output to `roboquest-episodes-v2.jsonl` under `Application.persistentDataPath`.
- Event schema v2 fields: episode ID, event ID, parent event ID, per-episode sequence, attempt number, UTC timestamp, event type, actor, action, target, reason code, outcome, robot position and carrying state.
- Episode terminal states for mission completion, manual reset and application close.
- Unity-independent workflow core self-tests: **26/26 passed** in Release during this preparation session.

## Not included / not validated

- A trained machine-learning model or autonomous policy executing actions in the game.
- A complete human diagnosis/repair form or in-game annotation workflow. The current demo captures player actions, failures, retries via restart and outcomes; it does not yet capture free-text repair explanations.
- Articulated xArm6 control, joint commands, inverse kinematics, robot trajectory planning, calibrated collision checking or physics-based grasping.
- Hardware connection, sim-to-real transfer, validated research dataset or user-study results.
- A verified Windows player build. The Unity project is configured for a Windows build, but a player executable must still be generated and smoke-tested on the target machine.

## Test evidence

The independent C# core test command is:

```powershell
dotnet run --project .\Tests\RoboQuest.Core.SelfTest.csproj -c Release
```

Result in the preparation workspace: `RESULT: 26/26 passed`.

The Unity first-playable script has been updated for schema v2 and episode termination handling. A fresh Unity compile and full Play Mode smoke test are still required before distributing the executable.

## Accurate one-sentence description

**RoboQuest is an interactive human-in-the-loop puzzle simulation that records structured task attempts, failures and outcomes as a foundation for future research on learning high-level robot strategies from human demonstrations and recovery traces.**
