using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TrenOyunu.EditorTools
{
    /// <summary>Makes the finished game, a program for Windows that runs without Unity, and packs it into a zip to give away.</summary>
    public static class GameBuilder
    {
        private const string Folder = "Build/Tren Oyunu"; // Next to Assets, so Unity does not import it.
        private const string Scene = "Assets/_Project/Scenes/World.unity";

        [MenuItem("Tren Oyunu/Oyunu Çıkar (.exe)")]
        public static void Build()
        {
            Directory.CreateDirectory(Folder);
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { Scene },
                locationPathName = $"{Folder}/Tren Oyunu.exe",
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone
            });

            BuildSummary summary = report.summary;
            if (summary.result != BuildResult.Succeeded) throw new BuildFailedException($"The build failed with {summary.totalErrors} errors.");
            Pack();
            Debug.Log($"BUILD DONE: {summary.outputPath}, {summary.totalSize / (1024 * 1024)} MB");
            if (!Application.isBatchMode) EditorUtility.RevealInFinder(summary.outputPath);
        }

        /// <summary>Everything except the folders that Unity makes only for finding errors.</summary>
        private static void Pack()
        {
            string zip = Folder + ".zip";
            File.Delete(zip);
            using ZipArchive archive = ZipFile.Open(zip, ZipArchiveMode.Create);
            foreach (string file in Directory.GetFiles(Folder, "*", SearchOption.AllDirectories))
            {
                string name = file.Replace('\\', '/');
                if (name.Contains("DontShip") || name.Contains("DoNotShip")) continue;
                archive.CreateEntryFromFile(file, name.Substring("Build/".Length));
            }
        }
    }
}
