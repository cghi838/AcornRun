using UnityEngine;

// Assignment2: Chosen Concept 4 (Use Property Drawer with IMGUI)
// Attribute that constrains an integer field relative to another field in the same MonoBehaviour or ScriptableObject.
public class RelativeToAttribute : PropertyAttribute
{
    public readonly string targetFieldName;

    public RelativeToAttribute(string targetFieldName)
    {
        this.targetFieldName = targetFieldName;
    }
}