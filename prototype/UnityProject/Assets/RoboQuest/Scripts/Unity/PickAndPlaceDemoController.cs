using UnityEngine;

namespace RoboQuest.Unity
{
    /// <summary>
    /// Keyboard-driven visual demonstration only. This is not a robot controller,
    /// collision checker, inverse-kinematics solver, or xArm6 simulation.
    /// </summary>
    public sealed class PickAndPlaceDemoController : MonoBehaviour
    {
        [SerializeField] private Transform box;
        [SerializeField] private Transform source;
        [SerializeField] private Transform target;
        [SerializeField] private Transform robotRoot;

        private Transform tcp;
        private Transform upperArm;
        private Transform forearm;
        private Transform shoulderJoint;
        private Transform elbowJoint;
        private Transform wristJoint;
        private Transform leftFinger;
        private Transform rightFinger;
        private Transform baseVisual;
        private Vector3 tcpGoal;
        private bool holding;
        private bool gripperClosed;
        private int stage;
        private bool initialized;

        private static readonly Color ArmBlue = new Color(0.10f, 0.48f, 0.82f);
        private static readonly Color JointBlue = new Color(0.035f, 0.20f, 0.48f);
        private static readonly Color GripperMetal = new Color(0.68f, 0.74f, 0.80f);

        private static readonly string[] StageNames =
        {
            "Ready — press Space to approach the box",
            "Approach — press Space to grasp",
            "Grasp — press Space to lift",
            "Lift — press Space to transfer",
            "Transfer — press Space to lower",
            "Lower — press Space to release",
            "Complete — press R to reset"
        };

        private void Start()
        {
            if (box == null || source == null || target == null || robotRoot == null)
            {
                Debug.LogError("RoboQuest demo controller is missing scene references.", this);
                enabled = false;
                return;
            }

            CreateVisualArm();
            tcpGoal = source.position + Vector3.up * 0.16f;
            tcp.position = tcpGoal;
            initialized = true;
        }

        private void Update()
        {
            if (!initialized) return;

            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetDemo();
                return;
            }

            if (Input.GetKeyDown(KeyCode.Space)) AdvanceStage();

            tcp.position = Vector3.MoveTowards(tcp.position, tcpGoal, 0.65f * Time.deltaTime);
            if (holding)
                box.position = tcp.position;

            UpdateArmVisuals();
        }

        private void AdvanceStage()
        {
            switch (stage)
            {
                case 0:
                    tcpGoal = source.position + Vector3.up * 0.075f;
                    break;
                case 1:
                    tcpGoal = source.position + Vector3.up * 0.03f;
                    gripperClosed = true;
                    break;
                case 2:
                    holding = true;
                    tcpGoal = source.position + Vector3.up * 0.22f;
                    break;
                case 3:
                    tcpGoal = target.position + Vector3.up * 0.22f;
                    break;
                case 4:
                    tcpGoal = target.position + Vector3.up * 0.03f;
                    break;
                case 5:
                    holding = false;
                    gripperClosed = false;
                    box.position = target.position + Vector3.up * 0.03f;
                    tcpGoal = target.position + Vector3.up * 0.16f;
                    break;
                default:
                    return;
            }

            stage = Mathf.Min(stage + 1, StageNames.Length - 1);
            Debug.Log("RoboQuest demo stage: " + StageNames[stage], this);
        }

        private void ResetDemo()
        {
            stage = 0;
            holding = false;
            gripperClosed = false;
            box.position = source.position + Vector3.up * 0.03f;
            tcpGoal = source.position + Vector3.up * 0.16f;
        }

        private void CreateVisualArm()
        {
            var visualRoot = new GameObject("DemoArmVisual_NON_PHYSICAL").transform;
            visualRoot.SetParent(robotRoot, true);

            baseVisual = CreatePrimitive("BaseVisual", PrimitiveType.Cylinder, visualRoot,
                robotRoot.position + Vector3.up * 0.07f, new Vector3(0.13f, 0.07f, 0.13f));

            shoulderJoint = CreatePrimitive("ShoulderJointVisual", PrimitiveType.Sphere, visualRoot,
                robotRoot.position + Vector3.up * 0.20f, Vector3.one * 0.075f);
            elbowJoint = CreatePrimitive("ElbowJointVisual", PrimitiveType.Sphere, visualRoot,
                source.position + Vector3.up * 0.38f, Vector3.one * 0.06f);
            upperArm = CreatePrimitive("UpperArmVisual", PrimitiveType.Cube, visualRoot,
                Vector3.zero, Vector3.one * 0.06f);
            forearm = CreatePrimitive("ForearmVisual", PrimitiveType.Cube, visualRoot,
                Vector3.zero, Vector3.one * 0.05f);
            tcp = new GameObject("TCP_VisualOnly_NOT_A_ROBOT_FRAME").transform;
            tcp.SetParent(visualRoot, true);
            tcp.position = source.position + Vector3.up * 0.16f;
            wristJoint = CreatePrimitive("WristJointVisual", PrimitiveType.Sphere, visualRoot,
                tcp.position, Vector3.one * 0.045f);

            leftFinger = CreatePrimitive("LeftFingerVisual", PrimitiveType.Cube, visualRoot,
                tcp.position + Vector3.left * 0.035f, new Vector3(0.018f, 0.07f, 0.025f));
            rightFinger = CreatePrimitive("RightFingerVisual", PrimitiveType.Cube, visualRoot,
                tcp.position + Vector3.right * 0.035f, new Vector3(0.018f, 0.07f, 0.025f));

            SetColor(upperArm, ArmBlue);
            SetColor(forearm, ArmBlue);
            SetColor(baseVisual, JointBlue);
            SetColor(shoulderJoint, JointBlue);
            SetColor(elbowJoint, JointBlue);
            SetColor(wristJoint, JointBlue);
            SetColor(leftFinger, GripperMetal);
            SetColor(rightFinger, GripperMetal);
        }

        private static void SetColor(Transform item, Color color)
        {
            var renderer = item.GetComponent<Renderer>();
            if (renderer == null) return;
            var material = renderer.material;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        }

        private void UpdateArmVisuals()
        {
            var shoulder = robotRoot.position + Vector3.up * 0.20f;
            var elbow = Vector3.Lerp(shoulder, tcp.position, 0.55f) + Vector3.up * 0.18f;
            shoulderJoint.position = shoulder;
            elbowJoint.position = elbow;
            wristJoint.position = tcp.position;
            SetSegment(upperArm, shoulder, elbow, 0.065f);
            SetSegment(forearm, elbow, tcp.position, 0.052f);

            var fingerGap = gripperClosed ? 0.022f : 0.065f;
            leftFinger.position = tcp.position + Vector3.left * (fingerGap * 0.5f);
            rightFinger.position = tcp.position + Vector3.right * (fingerGap * 0.5f);
            leftFinger.rotation = tcp.rotation;
            rightFinger.rotation = tcp.rotation;
        }

        private static Transform CreatePrimitive(string name, PrimitiveType type, Transform parent,
            Vector3 position, Vector3 scale)
        {
            var item = GameObject.CreatePrimitive(type);
            item.name = name;
            item.transform.SetParent(parent, true);
            item.transform.position = position;
            item.transform.localScale = scale;
            // Primitive colliders are left in place; this visual-only demo does not use physics.
            return item.transform;
        }

        private static void SetSegment(Transform segment, Vector3 start, Vector3 end, float width)
        {
            var delta = end - start;
            segment.position = (start + end) * 0.5f;
            segment.rotation = Quaternion.FromToRotation(Vector3.up, delta.normalized);
            segment.localScale = new Vector3(width, delta.magnitude * 0.5f, width);
        }
        // Stage and control feedback is written to the Unity Console.
        // This avoids an unnecessary IMGUI module dependency.
}
}
