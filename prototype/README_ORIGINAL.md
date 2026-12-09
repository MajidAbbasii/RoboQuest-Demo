# RoboQuest prototype

The first vertical slice is **Pick-and-Place** on one simulated arm embodiment. Sorting and stacking remain later task families. The current Unity scene is a blockout; the xArm6 and gripper are hierarchy placeholders, not imported robot assets.

## Unity project

- Project folder: `UnityProject/`
- Editor baseline: Unity `6000.6.12f1`, installed under `F:\Unity\Hub\Editor\6000.6.12f1`.
- Unity Editor has opened `UnityProject/` and the `RoboQuest_Main` scene.
- Scene: `UnityProject/Assets/Scenes/RoboQuest_Main.unity`.
- The scene is enabled in `UnityProject/ProjectSettings/EditorBuildSettings.asset`.
- The scene contains the initial workbench, source and target regions, a 60 mm pick box, camera, lighting, system/UI hierarchy placeholders, and pending xArm6/gripper nodes.
- Editor scene builder: `UnityProject/Assets/Editor/PickAndPlaceBlockoutSceneBuilder.cs`.
- Visual demo controller: `Assets/RoboQuest/Scripts/Unity/PickAndPlaceDemoController.cs`; editor installer: `UnityProject/Assets/Editor/PickAndPlaceDemoInstaller.cs`. In the Unity Editor, run **RoboQuest → Install Pick-and-Place Demo Controller**, then enter Play mode. Press **Space** to advance through approach, grasp, lift, transfer, lower and release; press **R** to reset.
- Runtime core assembly: `Assets/RoboQuest/Scripts/Core/RoboQuest.Core.asmdef`; Unity adapter: `Assets/RoboQuest/Scripts/Unity/RoboQuest.Unity.asmdef`.
- The Unity adapter includes stable scene-entity identity metadata and JSONL episode storage under `Application.persistentDataPath/RoboQuest`.
- No xArm URDF/model, robot kinematics, inverse kinematics, grasp execution, calibrated physics, or interactive mission UI is integrated yet.

## Core checks

Run from this directory:

```powershell
dotnet run --project .\Tests\RoboQuest.Core.SelfTest.csproj
```

The deterministic core self-tests currently pass **26/26**. They cover plan validation, explicit pose frames, stale revisions, task postconditions, episode lifecycle, human repair, execution gating, event recording, JSONL export, and safe persistence. These tests do not validate Unity scene execution, URDF import, xArm reachability, grasp physics, or real robot state.

## Next Unity-side work

1. Run the demo installer menu item, enter Play mode and verify the full keyboard-driven sequence and reset in the Unity Editor.
2. Check xArm6 asset and mesh rights and prepare the URDF/Xacro before importing the actual robot.
3. Validate the imported model, joint limits, TCP frame, IK and collision envelope before connecting robot execution to the task workflow.
4. Add and test the human plan/diagnose/repair UI and episode capture against the existing core workflow.
