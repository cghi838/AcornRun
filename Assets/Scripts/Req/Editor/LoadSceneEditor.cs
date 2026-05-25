using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LoadScene))]
public class LoadSceneEditor : Editor
{
    private string customSceneName = "GameScene";

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Scene Loader Debug (IMGUI)", EditorStyles.boldLabel);

        LoadScene loader = (LoadScene)target;

        EditorGUILayout.HelpBox("Use these buttons to test scene loading from the inspector.", MessageType.Info);

        customSceneName = EditorGUILayout.TextField("Scene Name", customSceneName);

        if (GUILayout.Button("Load Scene (Custom Name)"))
        {
            if (Application.isPlaying)
            {
                loader.Load(customSceneName);
            }
            else
            {
                Debug.LogWarning("Enter Play Mode to test scene loading.");
            }
        }

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Load StartScene"))
        {
            if (Application.isPlaying) loader.Load("StartScene");
            else Debug.LogWarning("Enter Play Mode to test scene loading.");
        }

        if (GUILayout.Button("Load GameScene"))
        {
            if (Application.isPlaying) loader.Load("GameScene");
            else Debug.LogWarning("Enter Play Mode to test scene loading.");
        }

        EditorGUILayout.EndHorizontal();
    }
}