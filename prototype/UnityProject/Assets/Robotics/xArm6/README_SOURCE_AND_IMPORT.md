# xArm6 Unity import staging

Source: https://github.com/xArm-Developer/xarm_ros2
Branch: humble
Pinned source commit: 34f6b7667a47d8b2b934411701e85e76b6dab239
Repository license: BSD-3-Clause (see THIRD_PARTY_LICENSE_xarm_ros2.txt)

Generated from xarm_description/urdf/xarm_device.urdf.xacro with:
- dof:=6
- add_gripper:=true (standard xArm parallel gripper, G1)
- add_realsense_d435i:=false
- add_d435i_links:=false
- model1300:=false

The Unity URDF copy removes Gazebo, ros2_control, and transmission extension elements; it retains standard URDF links, joints, inertials, visual/collision geometry, limits, and materials. Mesh URIs are rewritten to paths relative to this folder.

This is a simulation asset only. It does not connect to physical hardware. Gripper mimic-joint behavior and physical grasp behavior still require separate Unity-side validation/implementation. No claim is made that the imported model has passed Unity runtime validation yet.
