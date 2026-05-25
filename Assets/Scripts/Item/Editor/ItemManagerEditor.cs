using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

// Assignment2: Chosen Concept 6 (Custom Inspector with UI Toolkit)
[CustomEditor(typeof(ItemManager))]
public class ItemManagerEditor : Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        ItemManager itemManager = (ItemManager)target;

        VisualElement root = new VisualElement();
        root.style.paddingLeft = 4;
        root.style.paddingRight = 4;
        root.style.paddingTop = 4;
        root.style.paddingBottom = 6;

        // Default Inspector
        InspectorElement.FillDefaultInspector(root, serializedObject, this);

        root.Add(new VisualElement { style = { height = 10 } });

        // Validation (UI Toolkit)
        root.Add(new Label("Configuration Check"));

        // Prefab check
        if (itemManager.prefabs == null || itemManager.prefabs.Length < 2)
        {
            root.Add(new HelpBox("Prefabs must have at least 2 elements: [0]=Acorn, [1]=Carrot.", HelpBoxMessageType.Error));
        }
        else
        {
            if (itemManager.prefabs[ItemManager.ACORN_PREFAB_INDEX] == null)
                root.Add(new HelpBox("Prefabs[0] (Acorn) is not assigned.", HelpBoxMessageType.Error));

            if (itemManager.prefabs[ItemManager.CARROT_PREFAB_INDEX] == null)
                root.Add(new HelpBox("Prefabs[1] (Carrot) is not assigned.", HelpBoxMessageType.Error));
        }

        // Component reference check
        if (itemManager.gameController == null)
            root.Add(new HelpBox("GameController is not assigned.", HelpBoxMessageType.Warning));

        if (itemManager.uiManager == null)
            root.Add(new HelpBox("UIManager is not assigned.", HelpBoxMessageType.Warning));

        if (itemManager.playerController == null)
            root.Add(new HelpBox("PlayerController is not assigned.", HelpBoxMessageType.Error));

        return root;
    }
}