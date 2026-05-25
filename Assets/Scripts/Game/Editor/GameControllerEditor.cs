using UnityEditor;
using UnityEngine;

// Assignment2: Chosen Concept 3 (Custom Inspector with IMGUI) implementation
[CustomEditor(typeof(GameController))]
public class GameControllerEditor : Editor
{
    private bool hideEnemySlimes = false;

    public override void OnInspectorGUI()
    {
        // Display the default inspector
        DrawDefaultInspector();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Debug Controls", EditorStyles.boldLabel);

        GameController gameController = (GameController)target;

        // Run only in play mode
        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("These buttons work in Play Mode.", MessageType.Info);
            return;
        }

        using (new EditorGUILayout.HorizontalScope())
        {
            // Toggle
            hideEnemySlimes = GUILayout.Toggle(hideEnemySlimes, "Deactivate Enemy");
            GameObject enemyObj = GameObject.Find("Enemy");
            if (enemyObj != null)
            {
                for (int i = 0; i < enemyObj.transform.childCount; i++)
                {
                    enemyObj.transform.GetChild(i).gameObject.SetActive(!hideEnemySlimes);
                }
            }

            // Button
            if (GUILayout.Button("ForceLose"))
            {
                Undo.RecordObject(gameController, "GameController ForceLose");
                gameController.ForceLose();
                EditorUtility.SetDirty(gameController);
            }

            // Button
            if (GUILayout.Button("ForceWin"))
            {
                Undo.RecordObject(gameController, "GameController ForceWin");
                gameController.ForceWin();
                EditorUtility.SetDirty(gameController);
            }
        }
    }
}
