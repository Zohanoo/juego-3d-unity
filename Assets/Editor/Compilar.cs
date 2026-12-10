using UnityEditor;

public static class Compilar
{
    public static void Windows()
    {
        var opciones = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = "Build/Juego3D.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        var r = BuildPipeline.BuildPlayer(opciones);
        UnityEngine.Debug.Log("[Compilar] Resultado: " + r.summary.result);
    }
}
