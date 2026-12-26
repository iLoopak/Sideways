using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class Ship
{
    public static void Mac() => Build(BuildTarget.StandaloneOSX, "Mac/Sideways.app");
    public static void Windows() => Build(BuildTarget.StandaloneWindows64, "Windows/Sideways.exe");
    static void Build(BuildTarget target, string path)
    {
        const string scene = "Assets/Valley.unity";
        if (!System.IO.File.Exists(scene))
            EditorSceneManager.SaveScene(EditorSceneManager.NewScene(NewSceneSetup.EmptyScene), scene);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scene, true) };
        PlayerSettings.companyName = "Svit Works";
        PlayerSettings.productName = System.IO.File.Exists("Assets/Drive/Replay.cs") ? "Sideways QA" : "Sideways";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, System.IO.File.Exists("Assets/Drive/Replay.cs") ? "com.svitworks.sideways.qa" : "com.svitworks.sideways");
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1440;
        PlayerSettings.defaultScreenHeight = 900;
        PlayerSettings.runInBackground = true;
        PlayerSettings.SetArchitecture(UnityEditor.Build.NamedBuildTarget.Standalone, target == BuildTarget.StandaloneOSX ? 2 : 1);
        AssetDatabase.SaveAssets();
        var report = BuildPipeline.BuildPlayer(new[] { scene }, "Builds/" + path, target, BuildOptions.None);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Build failed");
    }
}
