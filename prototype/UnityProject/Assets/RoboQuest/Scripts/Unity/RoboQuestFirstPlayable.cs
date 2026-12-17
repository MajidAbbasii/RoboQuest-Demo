using System;
using System.IO;
using UnityEngine;

namespace RoboQuest.Unity
{
    /// <summary>
    /// Self-contained first playable RoboQuest level. The original prototype scene
    /// is preserved; this level is generated at runtime when the scene is loaded.
    /// Controls: WASD/arrows move, E pick up/drop, R reset.
    /// </summary>
    public sealed class RoboQuestFirstPlayable : MonoBehaviour
    {
        [Serializable]
        private sealed class EpisodeLogEvent
        {
            public int schema_version = 2;
            public string episode_id;
            public string event_id;
            public string parent_event_id;
            public int sequence;
            public int attempt_number;
            public string utc;
            public string event_type;
            public string actor;
            public string action;
            public string target;
            public string reason_code;
            public string outcome;
            public Vector3 robot_position;
            public bool carrying;
        }

        private static readonly Color Navy = new Color(0.055f, 0.095f, 0.17f);
        private static readonly Color FloorBlue = new Color(0.12f, 0.22f, 0.34f);
        private static readonly Color Cyan = new Color(0.12f, 0.85f, 0.92f);
        private static readonly Color Yellow = new Color(1f, 0.76f, 0.20f);
        private static readonly Color Coral = new Color(1f, 0.28f, 0.30f);
        private static readonly Color Green = new Color(0.18f, 0.88f, 0.55f);

        private Transform levelRoot, robot, carriedCube, cubeStart, goal;
        private Camera gameCamera;
        private Vector3 robotStart;
        private bool carrying, completed;
        private bool wasBlocked;
        private bool activeMoveFailed;
        private bool episodeEnded;
        private float moveSpeed = 4.2f;
        private string message = "Find the glowing energy cube and deliver it to the green portal.";
        private string episodeId;
        private string dataPath;
        private int actionCount;
        private int attemptCount;
        private string activeMoveAttemptId;
        private Vector3 activeMoveStartPosition;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Launch()
        {
            if (FindAnyObjectByType<RoboQuestFirstPlayable>() != null) return;
            var host = new GameObject("RoboQuest_FirstPlayable_Runtime");
            host.AddComponent<RoboQuestFirstPlayable>();
        }

        private void Start()
        {
            episodeId = Guid.NewGuid().ToString("N");
            // Version the schema so legacy records are preserved but never mixed with v2 events.
            dataPath = Path.Combine(Application.persistentDataPath, "roboquest-episodes-v2.jsonl");
            BuildLevel();
            Debug.Log("RoboQuest episode log: " + dataPath);
            Record("episode_started", "level_01", "started");
        }

        private void OnApplicationQuit()
        {
            if (!episodeEnded)
            {
                Record("episode_ended", "level_01", "abandoned", "application_closed");
                episodeEnded = true;
            }
        }

        private void Update()
        {
            if (robot == null) return;
            if (Input.GetKeyDown(KeyCode.R)) { ResetLevel(); return; }
            if (completed) return;

            if (activeMoveAttemptId == null && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) ||
                Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow) ||
                Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) ||
                Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)))
            {
                activeMoveStartPosition = robot.position;
                activeMoveAttemptId = Record("move_attempt", "navigation", "started");
            }

            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");
            Vector3 direction = new Vector3(x, 0f, z).normalized;
            Vector3 candidate = robot.position + direction * moveSpeed * Time.deltaTime;
            candidate.x = Mathf.Clamp(candidate.x, -6.2f, 6.2f);
            candidate.z = Mathf.Clamp(candidate.z, -6.2f, 6.2f);
            bool blockedNow = Blocked(candidate);
            if (!blockedNow)
            {
                robot.position = candidate;
                if (direction.sqrMagnitude > 0.01f)
                    robot.rotation = Quaternion.Slerp(robot.rotation, Quaternion.LookRotation(direction), 12f * Time.deltaTime);
            }
            else if (!wasBlocked && direction.sqrMagnitude > 0.01f)
            {
                Record("move_blocked", "puzzle_barrier", "failure", "barrier_collision", activeMoveAttemptId);
                activeMoveFailed = true;
                message = "Blocked! Find another route around the red barrier.";
            }
            wasBlocked = blockedNow;

            bool movementKeyReleased = Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.UpArrow) ||
                Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.DownArrow) ||
                Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.LeftArrow) ||
                Input.GetKeyUp(KeyCode.D) || Input.GetKeyUp(KeyCode.RightArrow);
            if (movementKeyReleased && activeMoveAttemptId != null)
            {
                if (!activeMoveFailed && Vector3.Distance(activeMoveStartPosition, robot.position) > 0.05f)
                    Record("move_succeeded", "navigation", "success", null, activeMoveAttemptId);
                else if (!activeMoveFailed)
                    Record("move_no_progress", "navigation", "failure", "no_position_change", activeMoveAttemptId);
                activeMoveAttemptId = null;
                activeMoveFailed = false;
            }

            if (carrying && carriedCube != null)
                carriedCube.position = robot.position + Vector3.up * 1.15f + robot.forward * 0.48f;

            if (Input.GetKeyDown(KeyCode.E)) Interact();
            if (goal != null && carrying && Vector3.Distance(robot.position, goal.position) < 1.15f)
                CompleteLevel();

            if (gameCamera != null)
            {
                Vector3 desired = robot.position + new Vector3(8.5f, 10.5f, -10.5f);
                gameCamera.transform.position = Vector3.Lerp(gameCamera.transform.position, desired, 4f * Time.deltaTime);
                gameCamera.transform.LookAt(robot.position + Vector3.up * 0.3f);
            }
        }

        private void BuildLevel()
        {
            // Hide the grey blockout while preserving all of its scene objects and scripts.
            foreach (string rootName in new[] { "WorldRoot", "TaskRoot", "UI_Root", "CameraRoot", "SystemRoot" })
            {
                GameObject oldRoot = GameObject.Find(rootName);
                if (oldRoot != null) oldRoot.SetActive(false);
            }
            foreach (Camera oldCamera in FindObjectsByType<Camera>(FindObjectsSortMode.None)) oldCamera.enabled = false;

            levelRoot = new GameObject("RoboQuest_FirstPlayable_Level").transform;
            RenderSettings.ambientLight = new Color(0.55f, 0.62f, 0.72f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = Navy;
            RenderSettings.fogDensity = 0.012f;

            Create("Arena", PrimitiveType.Cube, new Vector3(0, -0.35f, 0), new Vector3(14, 0.5f, 14), FloorBlue, true);
            Create("Arena_InnerGlow", PrimitiveType.Cube, new Vector3(0, -0.075f, 0), new Vector3(12.8f, 0.06f, 12.8f), new Color(0.16f, 0.29f, 0.40f), false);
            for (int i = -6; i <= 6; i += 2)
            {
                Create("FloorMark_X", PrimitiveType.Cube, new Vector3(i, -0.035f, 0), new Vector3(0.025f, 0.012f, 12.5f), new Color(0.25f, 0.40f, 0.49f), false);
                Create("FloorMark_Z", PrimitiveType.Cube, new Vector3(0, -0.034f, i), new Vector3(12.5f, 0.012f, 0.025f), new Color(0.25f, 0.40f, 0.49f), false);
            }

            // Softly glowing perimeter pillars make the play space readable.
            for (int i = -5; i <= 5; i += 2)
            {
                Create("BoundaryPillar", PrimitiveType.Cylinder, new Vector3(i, 0.35f, -6.65f), new Vector3(0.16f, 0.45f, 0.16f), Cyan, false);
                Create("BoundaryPillar", PrimitiveType.Cylinder, new Vector3(i, 0.35f, 6.65f), new Vector3(0.16f, 0.45f, 0.16f), Cyan, false);
                Create("BoundaryPillar", PrimitiveType.Cylinder, new Vector3(-6.65f, 0.35f, i), new Vector3(0.16f, 0.45f, 0.16f), Cyan, false);
                Create("BoundaryPillar", PrimitiveType.Cylinder, new Vector3(6.65f, 0.35f, i), new Vector3(0.16f, 0.45f, 0.16f), Cyan, false);
            }

            // A small wall creates a route choice: go around either end.
            Create("PuzzleBarrier", PrimitiveType.Cube, new Vector3(0.4f, 0.38f, 0.3f), new Vector3(3.9f, 0.76f, 0.42f), Coral, true);
            Create("BarrierBeacon", PrimitiveType.Sphere, new Vector3(-1.55f, 0.92f, 0.3f), Vector3.one * 0.18f, Yellow, false);
            Create("BarrierBeacon", PrimitiveType.Sphere, new Vector3(2.35f, 0.92f, 0.3f), Vector3.one * 0.18f, Yellow, false);

            cubeStart = Create("Cube_StartMarker", PrimitiveType.Cylinder, new Vector3(-4.4f, 0.03f, -3.9f), new Vector3(1.05f, 0.04f, 1.05f), Cyan, false).transform;
            carriedCube = Create("EnergyCube", PrimitiveType.Cube, new Vector3(-4.4f, 0.42f, -3.9f), Vector3.one * 0.62f, Yellow, true).transform;
            Create("CubeCore", PrimitiveType.Sphere, carriedCube.position, Vector3.one * 0.24f, new Color(1f, 0.95f, 0.58f), false).transform.SetParent(carriedCube);

            goal = Create("GoalPortal", PrimitiveType.Cylinder, new Vector3(4.5f, 0.04f, 4.2f), new Vector3(1.55f, 0.06f, 1.55f), Green, false).transform;
            Create("GoalLight", PrimitiveType.Cylinder, new Vector3(4.5f, 0.12f, 4.2f), new Vector3(0.95f, 0.035f, 0.95f), new Color(0.55f, 1f, 0.76f), false);
            Create("GoalBeacon", PrimitiveType.Sphere, new Vector3(4.5f, 1.15f, 4.2f), Vector3.one * 0.34f, Green, false);

            robotStart = new Vector3(-4.6f, 0.05f, -5.0f);
            robot = new GameObject("RoboBuddy_Player").transform;
            robot.SetParent(levelRoot);
            robot.position = robotStart;
            CreateRobotVisuals();

            var lightObject = new GameObject("RoboQuest_KeyLight");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            var cameraObject = new GameObject("RoboQuest_GameCamera");
            gameCamera = cameraObject.AddComponent<Camera>();
            gameCamera.fieldOfView = 48f;
            gameCamera.backgroundColor = Navy;
            gameCamera.clearFlags = CameraClearFlags.SolidColor;
            gameCamera.transform.position = robot.position + new Vector3(8.5f, 10.5f, -10.5f);
            gameCamera.transform.LookAt(robot.position);
            gameCamera.tag = "MainCamera";
        }

        private void CreateRobotVisuals()
        {
            Create("RobotBody", PrimitiveType.Capsule, robot.position + Vector3.up * 0.48f, new Vector3(0.62f, 0.48f, 0.56f), Cyan, false).transform.SetParent(robot);
            Create("RobotFace", PrimitiveType.Cube, robot.position + new Vector3(0, 0.78f, 0.22f), new Vector3(0.48f, 0.26f, 0.18f), Navy, false).transform.SetParent(robot);
            Create("Eye_L", PrimitiveType.Sphere, robot.position + new Vector3(-0.12f, 0.8f, 0.33f), Vector3.one * 0.075f, Color.white, false).transform.SetParent(robot);
            Create("Eye_R", PrimitiveType.Sphere, robot.position + new Vector3(0.12f, 0.8f, 0.33f), Vector3.one * 0.075f, Color.white, false).transform.SetParent(robot);
            Create("Antenna", PrimitiveType.Cylinder, robot.position + new Vector3(0, 1.02f, 0), new Vector3(0.035f, 0.14f, 0.035f), Yellow, false).transform.SetParent(robot);
            Create("AntennaLight", PrimitiveType.Sphere, robot.position + new Vector3(0, 1.19f, 0), Vector3.one * 0.12f, Coral, false).transform.SetParent(robot);
            Create("Foot_L", PrimitiveType.Cube, robot.position + new Vector3(-0.2f, 0.12f, 0), new Vector3(0.25f, 0.18f, 0.38f), Navy, false).transform.SetParent(robot);
            Create("Foot_R", PrimitiveType.Cube, robot.position + new Vector3(0.2f, 0.12f, 0), new Vector3(0.25f, 0.18f, 0.38f), Navy, false).transform.SetParent(robot);
        }

        private GameObject Create(string name, PrimitiveType type, Vector3 position, Vector3 scale, Color color, bool collider)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = name;
            item.transform.SetParent(levelRoot, true);
            item.transform.position = position;
            item.transform.localScale = scale;
            var renderer = item.GetComponent<Renderer>();
            if (renderer != null)
            {
                var material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
                if (material.HasProperty("_Color")) material.SetColor("_Color", color);
                material.color = color;
                renderer.material = material;
            }
            if (!collider)
            {
                var c = item.GetComponent<Collider>();
                if (c != null) Destroy(c);
            }
            return item;
        }

        private bool Blocked(Vector3 position)
        {
            // The barrier is deliberately simple and deterministic for this first level.
            bool withinBarrierX = position.x > -1.65f && position.x < 2.45f;
            bool withinBarrierZ = position.z > -0.12f && position.z < 0.72f;
            return withinBarrierX && withinBarrierZ;
        }

        private void Interact()
        {
            string attemptId = Record("interact_attempt", "energy_cube", "started");
            if (!carrying && carriedCube != null && Vector3.Distance(robot.position, carriedCube.position) < 1.45f)
            {
                carrying = true;
                carriedCube.GetComponent<Collider>().enabled = false;
                carriedCube.position = robot.position + Vector3.up * 1.15f + robot.forward * 0.48f;
                message = "Nice! Now find a route around the red barrier to the green portal.";
                Record("pick_up", "energy_cube", "success", null, attemptId);
            }
            else if (carrying)
            {
                carrying = false;
                carriedCube.GetComponent<Collider>().enabled = true;
                carriedCube.position = robot.position + Vector3.up * 0.42f;
                message = "Cube placed. Move close and press E to pick it up again.";
                Record("drop", "energy_cube", "success", null, attemptId);
            }
            else
            {
                message = "Move closer to the glowing cube, then press E.";
                Record("interaction_failed", "energy_cube", "failure", "target_out_of_reach", attemptId);
            }
        }

        private void CompleteLevel()
        {
            completed = true;
            carrying = false;
            carriedCube.position = goal.position + Vector3.up * 0.48f;
            message = "MISSION COMPLETE! You delivered the energy cube. Press R to play again.";
            Record("mission_completed", "deliver_energy_cube", "success");
            Record("episode_ended", "level_01", "completed", "mission_completed");
            episodeEnded = true;
        }

        private void ResetLevel()
        {
            if (!episodeEnded)
            {
                Record("episode_ended", "level_01", "abandoned", "manual_reset");
                episodeEnded = true;
            }
            robot.position = robotStart;
            robot.rotation = Quaternion.identity;
            carriedCube.position = cubeStart.position + Vector3.up * 0.39f;
            carriedCube.GetComponent<Collider>().enabled = true;
            carrying = false;
            completed = false;
            wasBlocked = false;
            message = "Level reset. Find the glowing energy cube and deliver it to the green portal.";
            episodeId = Guid.NewGuid().ToString("N");
            actionCount = 0;
            attemptCount = 0;
            activeMoveAttemptId = null;
            activeMoveFailed = false;
            activeMoveStartPosition = robotStart;
            episodeEnded = false;
            Record("episode_started", "level_01", "started");
        }

        private string Record(string action, string targetId, string outcome, string reasonCode = null, string parentEventId = null)
        {
            actionCount++;
            bool isAttempt = action.EndsWith("_attempt", StringComparison.Ordinal);
            if (isAttempt) attemptCount++;
            var item = new EpisodeLogEvent
            {
                episode_id = episodeId,
                event_id = Guid.NewGuid().ToString("N"),
                parent_event_id = parentEventId,
                sequence = actionCount,
                attempt_number = attemptCount,
                utc = DateTime.UtcNow.ToString("o"),
                event_type = outcome == "failure" ? "failure" : (outcome == "success" ? "success" : (isAttempt ? "attempt" : "lifecycle")),
                actor = "human_player",
                action = action,
                target = targetId,
                reason_code = reasonCode,
                outcome = outcome,
                robot_position = robot != null ? robot.position : Vector3.zero,
                carrying = carrying
            };
            try { File.AppendAllText(dataPath, SerializeEvent(item) + Environment.NewLine); }
            catch (Exception ex) { Debug.LogWarning("RoboQuest could not write episode data: " + ex.Message); }
            return item.event_id;
        }

        // Keep logging independent of Unity's optional JSONSerialize package.
        private static string SerializeEvent(EpisodeLogEvent item)
        {
            var culture = System.Globalization.CultureInfo.InvariantCulture;
            return "{\"schema_version\":" + item.schema_version +
                ",\"episode_id\":" + JsonString(item.episode_id) +
                ",\"event_id\":" + JsonString(item.event_id) +
                ",\"parent_event_id\":" + (string.IsNullOrEmpty(item.parent_event_id) ? "null" : JsonString(item.parent_event_id)) +
                ",\"sequence\":" + item.sequence +
                ",\"attempt_number\":" + item.attempt_number +
                ",\"utc\":" + JsonString(item.utc) +
                ",\"event_type\":" + JsonString(item.event_type) +
                ",\"actor\":" + JsonString(item.actor) +
                ",\"action\":" + JsonString(item.action) +
                ",\"target\":" + JsonString(item.target) +
                ",\"reason_code\":" + (string.IsNullOrEmpty(item.reason_code) ? "null" : JsonString(item.reason_code)) +
                ",\"outcome\":" + JsonString(item.outcome) +
                ",\"robot_position\":{\"x\":" + item.robot_position.x.ToString("R", culture) +
                ",\"y\":" + item.robot_position.y.ToString("R", culture) +
                ",\"z\":" + item.robot_position.z.ToString("R", culture) + "}" +
                ",\"carrying\":" + (item.carrying ? "true" : "false") + "}";
        }

        private static string JsonString(string value)
        {
            if (value == null) return "null";
            return "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"")
                .Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t") + "\"";
        }

        private void OnGUI()
        {
            GUI.color = Color.white;
            GUI.Box(new Rect(18, 18, 410, 112), GUIContent.none);
            GUI.Label(new Rect(34, 28, 380, 30), "ROBOQUEST  /  THE ENERGY CUBE");
            GUI.Label(new Rect(34, 58, 380, 48), message);
            GUI.Box(new Rect(18, Screen.height - 66, 410, 48), GUIContent.none);
            GUI.Label(new Rect(32, Screen.height - 55, 390, 28), "WASD / Arrows: Move     E: Pick up / Drop     R: Reset");
            GUI.Label(new Rect(Screen.width - 255, 22, 235, 28), carrying ? "CUBE: CARRYING" : "CUBE: FIND IT");
            if (completed)
            {
                GUI.Box(new Rect(Screen.width / 2 - 170, Screen.height / 2 - 48, 340, 96), GUIContent.none);
                GUI.Label(new Rect(Screen.width / 2 - 145, Screen.height / 2 - 22, 300, 50), "MISSION COMPLETE!\nPress R to replay");
            }
        }
    }
}
