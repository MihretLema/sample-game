#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public static class BuildScript
{
    [MenuItem("Build/Build Android (APK)")]
    public static void BuildAndroid()
    {
        string projectPath = Application.dataPath.Replace("/Assets", "");
        string buildDir = Path.Combine(projectPath, "Builds", "android");
        if (!Directory.Exists(buildDir)) Directory.CreateDirectory(buildDir);
        string apkPath = Path.Combine(buildDir, "KidsRoadSafetyRunner.apk");

        // Scenes: ensure you have a main scene at Assets/Scenes/Main.unity or adjust list
        string[] scenes = new string[] { "Assets/Scenes/Main.unity" };

        BuildPlayerOptions opts = new BuildPlayerOptions();
        opts.scenes = scenes;
        opts.locationPathName = apkPath;
        opts.target = BuildTarget.Android;
        opts.options = BuildOptions.None;

        BuildReport report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Build succeeded: " + apkPath);
        }
        else
        {
            Debug.LogError("Build failed: " + report.summary.result);
        }
    }
}
#endif
