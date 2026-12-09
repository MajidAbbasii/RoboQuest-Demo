using RoboQuest.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PickAndPlaceDemoInstaller
{
    private const string ScenePath = "Assets/Scenes/RoboQuest_Main.unity";

    [MenuItem("RoboQuest/Install Pick-and-Place Demo Controller")]
    public static void Install()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var systemsRoot = GameObject.Find("SystemsRoot");
        var robotRoot = GameObject.Find("RobotRoot");
        var box = GameObject.Find("PickBox_60mm");
        var source = GameObject.Find("SourceRegion");
        var target = GameObject.Find("TargetRegion");

        if (systemsRoot == null || robotRoot == null || box == null || source == null || target == null)
        {
            EditorUtility.DisplayDialog("RoboQuest setup incomplete",
                "Could not find SystemsRoot, RobotRoot, PickBox_60mm, SourceRegion and TargetRegion. The scene was not changed.", "OK");
            return;
        }

        var host = GameObject.Find("PickAndPlaceDemoController");
        if (host == null)
        {
            host = new GameObject("PickAndPlaceDemoController");
            Undo.RegisterCreatedObjectUndo(host, "Create Pick-and-Place Demo Controller");
            host.transform.SetParent(systemsRoot.transform, false);
        }

        var controller = host.GetComponent<PickAndPlaceDemoController>();
        if (controller == null)
            controller = Undo.AddComponent<PickAndPlaceDemoController>(host);

        var serialized = new SerializedObject(controller);
        serialized.FindProperty("box").objectReferenceValue = box.transform;
        serialized.FindProperty("source").objectReferenceValue = source.transform;
        serialized.FindProperty("target").objectReferenceValue = target.transform;
        serialized.FindProperty("robotRoot").objectReferenceValue = robotRoot.transform;
        serialized.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("RoboQuest demo installed",
            "The visual Pick-and-Place demo controller is attached. Enter Play mode, then use Space for each step and R to reset. This is not xArm6, IK, collision or grasp-physics validation.", "OK");
        Debug.Log("RoboQuest: installed visual Pick-and-Place demo controller.");
    }
}
