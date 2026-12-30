using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class CakeBuildScript
{
    private const string ANDROID_PACKAGE_NAME = "com.bp.cakepuzzle";

    public static void BuildApk()
    {
        // Set Android package name before building
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, ANDROID_PACKAGE_NAME);

        string outputDir = "build/Android";
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "CakePuzzle.apk");

        string[] scenes = GetEnabledScenes();
        if (scenes.Length == 0)
        {
            Debug.LogError("No enabled scenes found in Build Settings.");
            EditorApplication.Exit(1);
            return;
        }

        EditorUserBuildSettings.buildAppBundle = false;

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"Android APK build failed: {report.summary.result}");
            EditorApplication.Exit(1);
        }
    }

    private static string[] GetEnabledScenes()
    {
        var list = new System.Collections.Generic.List<string>();
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled) list.Add(scene.path);
        }
        return list.ToArray();
    }
}
