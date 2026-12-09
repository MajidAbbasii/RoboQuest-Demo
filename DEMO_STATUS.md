# RoboQuest — Demo Status (verified 10 December 2026)

## Demonstrated
- Unity scene and Pick-and-Place blockout.
- Keyboard-driven visual sequence: approach, grasp, lift, transfer, lower, release, reset.
- User previously confirmed the box reaches the green target and reset restores the starting state.
- The current Console alignment message reported `link_base` and `RobotBaseMountMarker` at the same world position `(0.00, 0.76, -0.35)`; the applied offset was zero. This confirms coordinate alignment at that check, not robot kinematics.
- Unity-independent C# core self-tests: 26/26 passed in Release on 10 December 2026.
- xArm6 URDF and associated mesh assets are included with source/license notes. Importing the visual model is not equivalent to validating its joints or motion.

## Not yet demonstrated / not validated
- Real xArm6 articulation or joint-command execution.
- Inverse kinematics, reachability envelope calibration, trajectory planning or collision checking.
- Physics-based grasp, contact, friction, object stability or calibrated placement.
- Complete in-Unity human plan / failure diagnosis / repair / validation / retry interface.
- Sorting and Stacking task implementations.
- Real-robot hardware connection or sim-to-real transfer.
- A validated research dataset or user-study results.

## Proposal status
The accompanying proposal is draft v1.1. It is a design and funding proposal, not a claim that the full platform exists or that the project is submission-ready. Applicant eligibility and team evidence, budget, technical feasibility evidence, rights verification for all assets, user-study procedures, and live application-form checks remain open. The skills subsection is intentionally left blank.

## Reproducible core check
From `prototype/` run:

```powershell
dotnet run --project .\Tests\RoboQuest.Core.SelfTest.csproj -c Release
```

Expected result for the checked source snapshot: `RESULT: 26/26 passed`.
