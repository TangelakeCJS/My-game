using System.IO;
using CityExplorer;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CitySceneBuilder
{
    [MenuItem("City Explorer/Create Demo Scene")]
    public static void CreateDemoScene()
    {
        const string sceneFolder = "Assets/Scenes";
        const string scenePath = sceneFolder + "/CityExplorer.unity";

        if (!Directory.Exists(sceneFolder))
            Directory.CreateDirectory(sceneFolder);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject bootstrap = new GameObject("City Explorer Bootstrap");
        bootstrap.AddComponent<CityRuntimeBootstrap>();

        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };

        PlayerSettings.productName = "3D City Explorer";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("3D City Explorer", "Demo scene created at " + scenePath + ". Open it and press Play.", "OK");
    }
}
