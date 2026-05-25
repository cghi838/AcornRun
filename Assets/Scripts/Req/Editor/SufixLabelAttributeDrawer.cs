using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SuffixLabelAttribute))]
public class SuffixLabelAttributeDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        SuffixLabelAttribute attr = (SuffixLabelAttribute)attribute;

        EditorGUI.BeginProperty(position, label, property);

        Rect labelRect = new Rect(position.x, position.y, EditorGUIUtility.labelWidth, position.height);
        Rect fieldRect = new Rect(position.x + EditorGUIUtility.labelWidth, position.y, position.width - EditorGUIUtility.labelWidth - 40f, position.height);
        Rect suffixRect = new Rect(position.x + position.width - 35f, position.y, 35f, position.height);

        EditorGUI.LabelField(labelRect, label);

        if (property.propertyType == SerializedPropertyType.Float)
        {
            property.floatValue = EditorGUI.FloatField(fieldRect, property.floatValue);
        }
        else if (property.propertyType == SerializedPropertyType.Integer)
        {
            property.intValue = EditorGUI.IntField(fieldRect, property.intValue);
        }
        else
        {
            EditorGUI.LabelField(fieldRect, "Use with int/float");
        }

        EditorGUI.LabelField(suffixRect, attr.suffix);

        EditorGUI.EndProperty();
    }
}