using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class PlayModeStartScene
{
    static PlayModeStartScene()
    {
        string scenePath = "Assets/Scenes/Settings.unity";

        SceneAsset startScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);

        if (startScene == null) return;
        EditorSceneManager.playModeStartScene = startScene;
    }
}
