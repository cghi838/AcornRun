using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

// Assignment2: Chosen Concept 7 (Use Property Drawer with UI Toolkit)
[CustomEditor(typeof(PlayerController))]
public class PlayerControllerEditor : Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();

        // Automatically create basic inspector elements (including SpeedPairAttributeDrawer)
        InspectorElement.FillDefaultInspector(root, serializedObject, this);

        return root;
    }
}