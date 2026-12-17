using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RoboQuest.Editor
{
    public static class RoboQuestDemoBuild
    {
        [MenuItem("RoboQuest/Build Windows Demo (64-bit)")]
        public static void BuildWindowsDemo()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outputDirectory = Path.Combine(projectRoot, "Builds", "Windows");
            Directory.CreateDirectory(outputDirectory);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/RoboQuest_Main.unity" },
                locationPathName = Path.Combine(outputDirectory, "RoboQuestDemo.exe"),
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("RoboQuest Windows demo build succeeded: " + options.locationPathName +
                          " (" + report.summary.totalSize + " bytes)");
                if (!Application.isBatchMode)
                    EditorUtility.RevealInFinder(options.locationPathName);
            }
            else
            {
                Debug.LogError("RoboQuest Windows demo build failed: " + report.summary.result +
                               ". Check the Console and Editor.log for details.");
            }
        }
    }
}
