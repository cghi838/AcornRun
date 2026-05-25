using UnityEngine;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

// Assignment2: Chosen Concept 9 (Scriptable Objects (use it for editor scripting))
public class ItemPositionsCreator : EditorWindow
{
    public ItemPositions itemPositions;
    public GameObject gameController;

    private const int NUM_POSITIONS = 15;
    private int[] indexes = new int[NUM_POSITIONS * 2]; // to save both acorn and carrot index so that they do not overlap each other
    private bool generated = false;
    private int startIdx = 0;

    [MenuItem("Window/Item Positions Creator")]
    public static void ShowExample()
    {
        ItemPositionsCreator wnd = GetWindow<ItemPositionsCreator>();
        wnd.titleContent = new GUIContent("ItemPositionsCreator");
    }

    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;

        // Import UXML
        var visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Scripts/Item/Editor/ItemPositionsCreator.uxml");
        VisualElement treeElement = visualTree.Instantiate();
        root.Add(treeElement);

        gameController = GameObject.Find("GameController");
        if (gameController == null) return;
        GameController controller = gameController.GetComponent<GameController>();

        for (int i = 0; i < indexes.Length; i++) indexes[i] = -1;  // initialize the array

        treeElement.Q<Button>("generatePositions").clicked += () =>
        {
            if (!generated)
            {
                GenerateIndexes(treeElement);
            }
            else
            {
                GenerateIndexes(treeElement);
                startIdx += NUM_POSITIONS;
                if (startIdx % (NUM_POSITIONS * 2) == 0) startIdx = 0;
            }
        };

        treeElement.Q<Button>("updateAcornPositions").clicked += () =>
        {
            if (generated && controller != null) SetGameControllerItemPositions(controller.acornSpawnPositions);
        };

        treeElement.Q<Button>("updateCarrotPositions").clicked += () =>
        {
            if (generated && controller != null) SetGameControllerItemPositions(controller.carrotSpawnPositions);
        };
    }

    // Checks if idx is in indexes array, which has length elements.
    private bool IsInIndexes(int idx)
    {
        for (int i = 0; i < indexes.Length; i++)
        {
            if (indexes[i] == idx) return true;
        }
        return false;
    }

    private void SetGameControllerItemPositions(Vector3[] positions)
    {
        for (int i = startIdx, j = 0; i < startIdx + NUM_POSITIONS; i++, j++)
        {
            positions[j] = itemPositions.positions[indexes[i]];
        }
        generated = false;
        startIdx += NUM_POSITIONS;
        if (startIdx % (NUM_POSITIONS * 2) == 0) startIdx = 0;
    }

    private void GenerateIndexes(VisualElement treeElement)
    {
        // will generate unique random indexes to select positions from ItemPositions asset
        int count = 0;
        while (count < NUM_POSITIONS)
        {
            int randIndex = Random.Range(0, itemPositions.positions.Length);
            if (!IsInIndexes(randIndex))
            {
                indexes[startIdx + count] = randIndex;
                count++;
            }
        }
        treeElement.Q<Label>("itemPositionsLabel").text = itemPositions.positions[indexes[startIdx]].ToString();
        for (int i = startIdx + 1; i < startIdx + NUM_POSITIONS; i++)
        {
            treeElement.Q<Label>("itemPositionsLabel").text += ("\n" + itemPositions.positions[indexes[i]].ToString());
        }
        generated = true;
    }
}
