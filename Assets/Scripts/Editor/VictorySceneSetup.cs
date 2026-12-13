using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Safe to re-run: an existing Victory scene is never overwritten, only re-added to Build Settings.
public static class VictorySceneSetup
{
    private const string VictoryScenePath = "Assets/Scenes/" + GameSession.VictoryScene + ".unity";

    [MenuItem("Tools/Overclock/Create Victory Scene")]
    public static void CreateVictoryScene()
    {
        if (File.Exists(VictoryScenePath))
        {
            Debug.Log("[Victory setup] Victory scene already exists, leaving it as is.");
        }
        else
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camGo = new("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;
            camGo.transform.position = new Vector3(0f, 0f, -10f);

            new GameObject("VictoryScreen").AddComponent<VictoryScreen>();

            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, VictoryScenePath);
            Debug.Log("[Victory setup] Created " + VictoryScenePath);
        }

        AddToBuildSettings();
        EditorSceneManager.OpenScene(VictoryScenePath);
        EditorUtility.DisplayDialog("Victory scene", "Victory scene is ready and in Build Settings.\nIt is open now, press Play to preview it.", "OK");
    }

    private static void AddToBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new(EditorBuildSettings.scenes);
        foreach (EditorBuildSettingsScene buildScene in scenes)
        {
            if (buildScene.path == VictoryScenePath)
            {
                buildScene.enabled = true;
                EditorBuildSettings.scenes = scenes.ToArray();
                return;
            }
        }
        scenes.Add(new EditorBuildSettingsScene(VictoryScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log("[Victory setup] Added Victory scene to Build Settings");
    }
}
