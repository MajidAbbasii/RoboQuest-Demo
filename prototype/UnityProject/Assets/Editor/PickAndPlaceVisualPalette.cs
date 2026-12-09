using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PickAndPlaceVisualPalette
{
    private const string ScenePath = "Assets/Scenes/RoboQuest_Main.unity";
    private const string MaterialFolder = "Assets/Materials/RoboQuest";

    [MenuItem("RoboQuest/Apply Pick-and-Place Visual Palette")]
    public static void Apply()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
            AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MaterialFolder))
            AssetDatabase.CreateFolder("Assets/Materials", "RoboQuest");

        var table = CreateMaterial("Workbench_Charcoal", new Color(0.16f, 0.19f, 0.23f));
        var blue = CreateMaterial("Robot_DeepBlue", new Color(0.035f, 0.20f, 0.48f));
        var red = CreateMaterial("Object_SafetyRed", new Color(0.90f, 0.12f, 0.08f));
        var yellow = CreateMaterial("Source_SafetyYellow", new Color(1.0f, 0.68f, 0.05f));
        var green = CreateMaterial("Target_Green", new Color(0.12f, 0.68f, 0.30f));

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Assign("Tabletop", table);
        Assign("RobotBaseMountMarker", blue);
        Assign("PickBox_60mm", red);
        Assign("SourceRegion", yellow);
        Assign("TargetRegion", green);

        var camera = GameObject.Find("MainCamera");
        if (camera != null)
        {
            camera.transform.position = new Vector3(1.45f, 1.85f, -2.35f);
            camera.transform.LookAt(new Vector3(0f, 0.78f, 0.02f));
            var cameraComponent = camera.GetComponent<Camera>();
            if (cameraComponent != null)
            {
                cameraComponent.fieldOfView = 48f;
                cameraComponent.clearFlags = CameraClearFlags.SolidColor;
                cameraComponent.backgroundColor = new Color(0.12f, 0.16f, 0.22f);
            }
        }

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.48f, 0.55f, 0.66f);
        RenderSettings.ambientEquatorColor = new Color(0.28f, 0.32f, 0.38f);
        RenderSettings.ambientGroundColor = new Color(0.12f, 0.13f, 0.15f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("RoboQuest visual palette applied",
            "Workbench: charcoal | Robot: blue | Pick box: red | Source: yellow | Target: green. Camera framing and lighting were also adjusted. The original project was not modified.", "OK");
        Debug.Log("RoboQuest: visual palette applied to the backup Pick-and-Place scene.");
    }

    private static Material CreateMaterial(string name, Color color)
    {
        var path = MaterialFolder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader == null)
            {
                Debug.LogError("RoboQuest: no supported shader was found; visual palette was not applied.");
                return null;
            }
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void Assign(string objectName, Material material)
    {
        var item = GameObject.Find(objectName);
        if (item == null) return;
        var renderer = item.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
    }
}
