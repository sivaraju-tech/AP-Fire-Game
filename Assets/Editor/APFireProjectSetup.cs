using System.IO;
using UnityEditor;

[InitializeOnLoad]
public static class APFireProjectSetup
{
    const string ScenePath = "Assets/Scenes/APFire.unity";

    static APFireProjectSetup()
    {
        EditorApplication.delayCall += CreateSceneIfMissing;
    }

    static void CreateSceneIfMissing()
    {
        if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (!File.Exists(ScenePath))
            APFireSceneBuilder.BuildScene(false);
    }
}
