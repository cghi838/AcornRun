using UnityEditor;
using UnityEngine;

// Assignment2: Chosen Concept 4 (Use Property Drawer with IMGUI)
// 1 <= healthItemAmount < maxHealth (Player healthItemAmount: IntSlider + IntField)
// 1 <= damage < maxHealth (Enemy damage: IntSlider + IntField)
[CustomPropertyDrawer(typeof(RelativeToAttribute))]
public class RelativeToAttributeDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        RelativeToAttribute attr = (RelativeToAttribute)attribute;
        SerializedProperty targetProp = property.serializedObject.FindProperty(attr.targetFieldName);

        if (targetProp == null || targetProp.propertyType != SerializedPropertyType.Integer)
        {
            EditorGUI.PropertyField(position, property, label, true);
            return;
        }

        // 1 <= value < targetProp.intValue - 1
        int min = 1;
        int max = targetProp.intValue - 1;
        if (max < min) max = min;

        // Layout
        float w = 60f, h = 20f;
        var labelRect = new Rect(position.x, position.y, EditorGUIUtility.labelWidth, h);
        var sliderRect = new Rect(position.x + EditorGUIUtility.labelWidth, position.y,
                                  position.width - EditorGUIUtility.labelWidth - w - 6f, h);
        var fieldRect = new Rect(position.x + position.width - w, position.y, w, h);

        // Label
        EditorGUI.LabelField(labelRect, label);
        // Slider & Input field
        int v = Mathf.RoundToInt(GUI.HorizontalSlider(sliderRect, property.intValue, min, max));
        v = EditorGUI.IntField(fieldRect, v);

        // Clamp
        property.intValue = Mathf.Clamp(v, min, max);
    }
}
