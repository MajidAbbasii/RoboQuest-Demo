using System.IO;
using RoboQuest.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PickAndPlaceBlockoutSceneBuilder
{
    private const float TableWidth = 1.2f;
    private const float TableDepth = 0.9f;
    private const float TableHeight = 0.75f;
    private const float TableThickness = 0.05f;

    [MenuItem("RoboQuest/Build Initial Pick-and-Place Blockout Scene")]
    public static void Build()
    {
        const string sceneFolder = "Assets/Scenes";
        const string scenePath = sceneFolder + "/RoboQuest_Main.unity";

        if (!AssetDatabase.IsValidFolder(sceneFolder))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var systemsRoot = CreateRoot("SystemsRoot");
        CreateChild(systemsRoot.transform, "EpisodeOrchestrator");
        CreateChild(systemsRoot.transform, "TaskRegistry");
        CreateChild(systemsRoot.transform, "ActionPlanController");
        CreateChild(systemsRoot.transform, "ConstraintValidationService");
        CreateChild(systemsRoot.transform, "EpisodeEventRecorder");
        CreateChild(systemsRoot.transform, "EpisodeDataExporter");

        var worldRoot = CreateRoot("WorldRoot");
        var environmentRoot = CreateChild(worldRoot.transform, "EnvironmentRoot");
        var workbench = CreateChild(environmentRoot.transform, "Workbench");
        var table = CreateCube("Tabletop", workbench.transform,
            new Vector3(0f, TableHeight - TableThickness * 0.5f, 0f),
            new Vector3(TableWidth, TableThickness, TableDepth));
        table.isStatic = true;

        CreateChild(environmentRoot.transform, "EnvironmentMarkers");
        var robotRoot = CreateChild(worldRoot.transform, "RobotRoot");
        var mount = CreateCube("RobotBaseMountMarker", robotRoot.transform,
            new Vector3(0f, TableHeight + 0.0125f, -0.35f), new Vector3(0.12f, 0.025f, 0.12f));
        mount.GetComponent<Collider>().enabled = false;
        CreateChild(robotRoot.transform, "xArm6_IMPORT_PENDING");
        CreateChild(robotRoot.transform, "ParallelGripper_IMPORT_PENDING");
        CreateChild(robotRoot.transform, "ToolFrame_link_tcp_PENDING_VERIFICATION");

        var taskRoot = CreateRoot("TaskRoot");
        var activeTask = CreateChild(taskRoot.transform, "ActiveTask");
        var taskAnchors = CreateChild(activeTask.transform, "TaskAnchors");
        var source = CreateCube("SourceRegion", taskAnchors.transform,
            new Vector3(-0.15f, TableHeight + 0.003f, -0.10f), new Vector3(0.12f, 0.006f, 0.12f));
        source.GetComponent<Collider>().enabled = false;
        var targets = CreateChild(activeTask.transform, "Targets");
        var target = CreateCube("TargetRegion", targets.transform,
            new Vector3(0.15f, TableHeight + 0.003f, 0.15f), new Vector3(0.14f, 0.006f, 0.14f));
        target.GetComponent<Collider>().enabled = false;

        var spawnPoints = CreateChild(activeTask.transform, "SpawnPoints");
        CreateChild(spawnPoints.transform, "BoxSpawn").transform.position =
            new Vector3(-0.15f, TableHeight + 0.03f, -0.10f);

        var objects = CreateChild(activeTask.transform, "Objects");
        var box = CreateCube("PickBox_60mm", objects.transform,
            new Vector3(-0.15f, TableHeight + 0.03f, -0.10f), new Vector3(0.06f, 0.06f, 0.06f));
        var body = box.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        box.AddComponent<SceneEntityIdentity>().Initialise("rq.object.box.pick.v1", "rq.instance.pick.001");

        CreateChild(activeTask.transform, "Fixtures");
        CreateChild(activeTask.transform, "TaskVisualGuides");

        var uiRoot = CreateRoot("UI_Root");
        CreateChild(uiRoot.transform, "MissionHUD");
        CreateChild(uiRoot.transform, "ActionPlanPanel");
        CreateChild(uiRoot.transform, "DiagnosisRepairPanel");
        CreateChild(uiRoot.transform, "FeedbackPanel");
        CreateChild(uiRoot.transform, "EventStatusPanel");

        var cameraRoot = CreateRoot("CameraRoot");
        var cameraObject = new GameObject("MainCamera");
        cameraObject.transform.SetParent(cameraRoot.transform, false);
        cameraObject.transform.position = new Vector3(0f, 1.65f, -1.65f);
        cameraObject.transform.rotation = Quaternion.Euler(38f, 0f, 0f);
        cameraObject.tag = "MainCamera";
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();

        var lightObject = new GameObject("Directional Light");
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        lightObject.AddComponent<Light>().type = LightType.Directional;
        lightObject.transform.SetParent(environmentRoot.transform, true);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, scenePath);
        AssetDatabase.SaveAssets();
        if (!Application.isBatchMode)
        {
            EditorUtility.DisplayDialog(
                "RoboQuest blockout created",
                "The initial Pick-and-Place blockout scene has been created. The xArm6 and gripper are hierarchy placeholders only; no robot model, IK, grasp or physics validation is included yet.",
                "OK");
        }
        Debug.Log("RoboQuest: created " + Path.GetFullPath(scenePath));
    }

    private static GameObject CreateRoot(string name)
    {
        return new GameObject(name);
    }

    private static GameObject CreateChild(Transform parent, string name)
    {
        var child = new GameObject(name);
        child.transform.SetParent(parent, false);
        return child;
    }

    private static GameObject CreateCube(string name, Transform parent, Vector3 position, Vector3 scale)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.SetParent(parent, false);
        cube.transform.position = position;
        cube.transform.localScale = scale;
        return cube;
    }
}
