# RoboQuest — Demo Edition | 11 December 2026

## Package contents
- `proposal/`: complete reviewed proposal draft v1.1 and its supporting design, dataset, governance, compliance and work-package documents.
- `prototype/UnityProject/`: Unity 6.3 LTS project used for the live Pick-and-Place demonstration.
- `prototype/Core/` and `prototype/Tests/`: Unity-independent workflow/data core and deterministic self-test harness.
- `DEMO_GUIDE_FA.md`: Persian runbook and presenter script.
- `DEMO_STATUS.md`: verified scope and limitations; use this to describe the prototype accurately.

## Important
This is a demonstration package, not a funding submission and not a production robotics system. The proposal describes planned funded work; it does not claim that all proposed features exist. The Unity demo is a visual Pick-and-Place vertical slice. The animated arm is a procedural visual placeholder; the imported xArm6 URDF/model is included for ongoing integration but its articulation, IK, collision behaviour and physical grasp are not validated.

## Open the prototype
Open `prototype/UnityProject/` with Unity `6000.3.30f1` and open `Assets/Scenes/RoboQuest_Main.unity`. Allow Package Manager to resolve dependencies. See `DEMO_GUIDE_FA.md` before presenting.
