using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace PaletteRoom.EditorTools
{
    /// <summary>
    /// Command-line Android build: Unity.exe -batchmode -quit -projectPath . -buildTarget Android
    /// -executeMethod PaletteRoom.EditorTools.BatchBuild.Android. Writes Builds/PaletteRoom_MM-dd-HHmm.apk
    /// with the scenes in Build Settings, and the result to Builds/build_status.txt.
    /// </summary>
    public static class BatchBuild
    {
        public static void Android()
        {
            Directory.CreateDirectory("Builds");
            string path = $"Builds/PaletteRoom_{DateTime.Now:MM-dd-HHmm}.apk";
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            string status = $"done {summary.result} errors {summary.totalErrors} time {summary.totalTime} {path}";
            File.WriteAllText("Builds/build_status.txt", status);
            Debug.Log("[PaletteRoom] " + status);
            if (Application.isBatchMode)
                EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
