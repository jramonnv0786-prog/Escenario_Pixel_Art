// Menú: Tools > Build > Windows (64 bits)
// Compila el juego con las escenas de Build Profiles en Builds/Windows.
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildTool
{
    private const string OutputFolder = "Builds/Windows";
    private const string ExecutableName = "RuinasDelBosque.exe";

    [MenuItem("Tools/Build/Windows (64 bits)")]
    public static void BuildWindows()
    {
        string[] scenes = GetEnabledScenes();

        if (scenes.Length == 0)
        {
            Debug.LogError("[Build] No hay escenas activas en File > Build Profiles.");
            return;
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = $"{OutputFolder}/{ExecutableName}",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[Build] Correcto: {summary.outputPath} ({summary.totalSize / (1024 * 1024)} MB).");
        }
        else
        {
            Debug.LogError($"[Build] Ha fallado ({summary.result}) con {summary.totalErrors} errores.");
        }
    }

    private static string[] GetEnabledScenes()
    {
        List<string> scenes = new List<string>();

        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled)
            {
                scenes.Add(scene.path);
            }
        }

        return scenes.ToArray();
    }
}
