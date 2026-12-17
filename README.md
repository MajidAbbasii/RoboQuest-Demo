# RoboQuest — Interactive Demo Edition

RoboQuest is a human-in-the-loop robotics research prototype exploring how task attempts, failures, human corrections and successful recovery can become structured learning data.

## Download the Windows demo

[Download RoboQuest Demo 0.2.0 (Windows, ZIP)](downloads/RoboQuest_Demo_0.2.0_Windows.zip)

Extract the archive, open `START_HERE_FA.txt`, then run `RoboQuestDemo.exe`.

## Run the interactive demo

- Unity Editor: **6000.3.30f1**
- Project: `prototype/UnityProject/`
- Startup scene: `Assets/Scenes/RoboQuest_Main.unity`
- Enter Play Mode. The colourful first-playable level launches automatically.
- Controls: **WASD / Arrow keys** move, **E** pick up or drop the energy cube, **R** restart.

Read [`DEMO_GUIDE_FA.md`](DEMO_GUIDE_FA.md) for a short presenter script and the exact run sequence.

## What this build demonstrates

- A playable navigation and delivery puzzle with a route obstacle.
- Human-controlled robot movement, object interaction, failure feedback and mission completion.
- Append-only JSON Lines event capture with episode and event IDs, parent links, sequence numbers, attempt numbers, timestamps, state snapshots and outcome/reason codes.
- A Unity-independent workflow core with **26/26** deterministic self-tests passing in the current workspace.

## Honest scope

This is a visual game/simulation prototype. It does **not** yet run a trained AI policy, control an articulated xArm6, validate IK or robot motion planning, or simulate physical grasp/contact dynamics. The current player-controlled robot is a game character, not a validated robot digital twin. See [`DEMO_STATUS.md`](DEMO_STATUS.md).

## Repository contents

- `prototype/UnityProject/` — Unity project and playable level.
- `prototype/Core/`, `prototype/Tests/` — independent workflow core and self-tests.
- `proposal/` — research proposal and supporting design documents.
- `docs/` — public project landing page source.

## Data location

The game writes `roboquest-episodes-v2.jsonl` under Unity's `Application.persistentDataPath`. The exact absolute path is printed in the Unity Console at startup. The file is append-only; each restart begins a new episode without deleting previous episodes.
