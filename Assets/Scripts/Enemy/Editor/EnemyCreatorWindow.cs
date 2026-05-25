using UnityEngine;
using UnityEditor;

// Assignment2: Chosen Concept 5 (Use Custom Editor Window with IMGUI)
public class EnemyCreatorWindow : EditorWindow
{
    public enum EnemyType
    {
        Slime_01,
        Slime_02,
        Slime_03,
        Slime_03_Leaf
    }

    public GameObject slime01Prefab;
    public GameObject slime02Prefab;
    public GameObject slime03Prefab;
    public GameObject slime03LeafPrefab;

    EnemyType enemyType;
    Vector3 enemyPos;
    bool prefabsSet = false;

    [MenuItem("Window/Enemy Creator")]
    static void ShowEnemyCreatorWindow()
    {
        EnemyCreatorWindow window = (EnemyCreatorWindow)EditorWindow.GetWindow(typeof(EnemyCreatorWindow));
        window.titleContent = new GUIContent("Slime Enemy Creator");
        window.Show();
    }

    private void OnGUI()
    {
        prefabsSet = (slime01Prefab != null && slime02Prefab != null && slime03Prefab != null && slime03LeafPrefab != null);
        enemyType = (EnemyType)EditorGUILayout.EnumPopup("Enemy Type", enemyType);
        enemyPos = EditorGUILayout.Vector3Field("Enemy Position", enemyPos); // User cannot edit position. It will be set automatically based on player position.
        EditorGUI.BeginDisabledGroup(prefabsSet == false);
        if (GUILayout.Button("Create Slime Enemy at Currnent Player Position"))
        {
            GameObject obj = null;
            switch (enemyType)
            {
                case EnemyType.Slime_01:
                    obj = Instantiate(slime01Prefab, enemyPos, Quaternion.identity);
                    break;
                case EnemyType.Slime_02:
                    obj = Instantiate(slime02Prefab, enemyPos, Quaternion.identity);
                    break;
                case EnemyType.Slime_03:
                    obj = Instantiate(slime03Prefab, enemyPos, Quaternion.identity);
                    break;
                case EnemyType.Slime_03_Leaf:
                    obj = Instantiate(slime03LeafPrefab, enemyPos, Quaternion.identity);
                    break;
            }
            if (obj == null) return; // instance not created
            obj.transform.position = enemyPos;
            obj.name = enemyType.ToString();
            EnemyController controller = obj.GetComponent<EnemyController>();
            if (controller != null) controller.target = GameObject.FindGameObjectWithTag("Player").transform;
            GameObject enemyParent = GameObject.Find("Enemy");
            if (enemyParent != null) obj.transform.SetParent(enemyParent.transform);
        }
        EditorGUI.EndDisabledGroup();
    }
}
