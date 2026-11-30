using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ColorSinkBuild
{
    [MenuItem("ColorSink/Build Windows")]
    public static void BuildWindows()
    {
        var scenes = new System.Collections.Generic.List<string>
        {
            "Assets/ColorSink/Games/ColorSink/Scene/ColorSink_MainMenu.unity"
        };
        for (int i = 0; i < 30; i++)
            scenes.Add("Assets/ColorSink/Games/ColorSink/Scene/Levels/ColorSink_Level" + i + ".unity");

        var opts = new BuildPlayerOptions();
        opts.scenes = scenes.ToArray();
        opts.locationPathName = "Builds/Windows/ColorSink3D/ColorSink3D.exe";
        opts.target = BuildTarget.StandaloneWindows64;
        opts.options = BuildOptions.None;
        var report = BuildPipeline.BuildPlayer(opts);
        Debug.Log("[ColorSink] Build result: " + report.summary.result);
    }
}
