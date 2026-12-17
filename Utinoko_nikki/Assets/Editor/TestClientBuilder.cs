#if UNITY_EDITOR
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Two-client testing: the Editor and a standalone build keep separate PlayerPrefs,
/// so play the elder in the Editor and the family in the built test client (or vice versa).
/// </summary>
public static class TestClientBuilder
{
    // <repo>/Builds is git-ignored
    static string OutDir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../Builds/TestClient"));
    static string ExePath => Path.Combine(OutDir, "TestClient.exe");

    const string Win = " -screen-fullscreen 0 -screen-width 450 -screen-height 800";

    [MenuItem("Tools/Test Client/Build")]
    static void BuildOnly() => Build();

    [MenuItem("Tools/Test Client/Build and Launch 2 Clients")]
    static void BuildAndLaunch()
    {
        if (Build()) Launch2();
    }

    // each client has its own saved login (-profile) and starts clean (-reset), so this can be repeated
    [MenuItem("Tools/Test Client/Launch 2 Clients (elder + family)")]
    static void Launch2()
    {
        if (!File.Exists(ExePath)) { UnityEngine.Debug.LogError("[TestClient] Not built yet. Use Tools > Test Client > Build."); return; }
        Process.Start(ExePath, "-profile elder -reset" + Win);
        Process.Start(ExePath, "-profile family -reset" + Win);
    }

    [MenuItem("Tools/Test Client/Clear Editor PlayerPrefs (this side)")]
    static void ClearEditorPrefs()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        UnityEngine.Debug.Log("[TestClient] Editor PlayerPrefs cleared.");
    }

    static bool Build()
    {
        var scenes = new System.Collections.Generic.List<string>();
        foreach (var s in EditorBuildSettings.scenes) if (s.enabled) scenes.Add(s.path);
        if (scenes.Count == 0) { UnityEngine.Debug.LogError("[TestClient] No enabled scenes in Build Settings."); return false; }

        Directory.CreateDirectory(OutDir);
        // the unfocused client must keep polling for approval: run in background only for this build
        bool prevBg = PlayerSettings.runInBackground;
        PlayerSettings.runInBackground = true;
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes.ToArray(),
            locationPathName = ExePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.Development,
        });
        PlayerSettings.runInBackground = prevBg;
        bool ok = report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded;
        UnityEngine.Debug.Log("[TestClient] Build " + report.summary.result + " -> " + ExePath);
        return ok;
    }
}
#endif
