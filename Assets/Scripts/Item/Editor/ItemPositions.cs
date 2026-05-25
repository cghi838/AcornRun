using UnityEngine;

// Assignment2: Chosen Concept 9 (Scriptable Objects (use it for editor scripting))
[CreateAssetMenu(fileName = "ItemPositions", menuName = "MyScriptableObjects/ItemPositions")]
public class ItemPositions : ScriptableObject
{
    public Vector3[] positions;        
}
