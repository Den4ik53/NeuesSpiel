using UnityEditor;
using UnityEngine;

public class BuildScript
{
    [MenuItem("Build/Android")]
    public static void Build()
    {
        string path = "build/Android.apk";
        BuildPlayerOptions options = new BuildPlayerOptions();
        options.scenes = new string[] { "Assets/Scenes/Main.unity" };
        options.locationPathName = path;
        options.target = BuildTarget.Android;
        options.options = BuildOptions.None;

        var result = BuildPipeline.BuildPlayer(options);
        if (result.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log("Build succeeded: " + path);
        }
        else
        {
            Debug.LogError("Build failed.");
        }
    }
}
