using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AlignImportedXArm6ToMount
{
    [MenuItem("RoboQuest/Align Imported xArm6 To Mount Marker")]
    public static void Align()
    {
        var robotRoot = GameObject.Find("RobotRoot");
        if (robotRoot == null)
        {
            Debug.LogError("RoboQuest: RobotRoot was not found in the open scene.");
            return;
        }

        var marker = FindDescendant(robotRoot.transform, "RobotBaseMountMarker");
        if (marker == null)
        {
            Debug.LogError("RoboQuest: RobotBaseMountMarker was not found under RobotRoot. No changes were made.");
            return;
        }

        // Do not assume a particular root name: URDF Importer versions may name
        // the imported container differently. Find the link_base and its branch.
        var baseLink = FindDescendant(robotRoot.transform, "link_base");
        if (baseLink == null)
        {
            Debug.LogError("RoboQuest: link_base was not found anywhere under RobotRoot. Ensure the imported robot is parented to RobotRoot.");
            return;
        }

        var model = baseLink;
        while (model.parent != null && model.parent != robotRoot.transform)
            model = model.parent;
        if (model.parent != robotRoot.transform)
        {
            Debug.LogError("RoboQuest: could not identify the imported model branch under RobotRoot. No changes were made.");
            return;
        }

        Undo.RecordObject(model.transform, "Align xArm6 to mount marker");
        var offset = marker.transform.position - baseLink.position;
        model.transform.position += offset;
        EditorUtility.SetDirty(model.transform);
        EditorSceneManager.MarkSceneDirty(model.gameObject.scene);

        Debug.Log($"RoboQuest: aligned model branch '{model.name}', link_base world position now {baseLink.position}, marker world position {marker.position}, applied offset {offset}.");
    }

    private static Transform FindDescendant(Transform parent, string targetName)
    {
        if (parent.name == targetName)
            return parent;

        for (int i = 0; i < parent.childCount; i++)
        {
            var found = FindDescendant(parent.GetChild(i), targetName);
            if (found != null)
                return found;
        }
        return null;
    }
}
