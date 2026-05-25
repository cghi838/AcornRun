using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

// Assignment2: Chosen Concept 1 (Use Gizmo) implementation
public class DebugGizmoMarker : MonoBehaviour
{
    public enum GizmoType { Player, Enemy, Acorn, Carrot, Other }

    [Header("Gizmo")]
    public GizmoType type = GizmoType.Other;

    [Header("Radius (optional)")]
    public bool drawRadius = true;
    public float radius = 1.0f;

    [Header("Label")]
    public bool drawLabel = true;
    public string labelOverride = "";

    void OnDrawGizmos()
    {
        // GizmoType color
        Gizmos.color = type switch
        {
            GizmoType.Player => Color.black,
            GizmoType.Enemy => Color.red,
            GizmoType.Acorn => Color.blue,
            GizmoType.Carrot => Color.magenta,
            _ => Color.white
        };

        // Gizmo center
        Gizmos.DrawWireSphere(transform.position, 0.2f);

        // Gizmo radius (Detection range)
        if (drawRadius)
        {
            Gizmos.DrawWireSphere(transform.position, Mathf.Max(0.01f, radius));
        }

#if UNITY_EDITOR
        // Gizmo label
        if (drawLabel)
        {
            var text = string.IsNullOrWhiteSpace(labelOverride) ? type.ToString() : labelOverride;
            Handles.Label(transform.position + Vector3.up * 0.5f, text);
        }
#endif
    }
}
