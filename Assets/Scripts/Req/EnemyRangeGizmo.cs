using UnityEngine;

[ExecuteAlways]
public class EnemyRangeGizmo : MonoBehaviour
{
    [Header("Gizmo Display")]
    public bool drawOnlyWhenSelected = true;
    public bool drawSightRadius = true;
    public bool drawStopDistance = true;

    [Tooltip("If EnemyController is on this object, values can be read automatically.")]
    public EnemyController enemyController;

    [Header("Fallback Values")]
    public float sightRadius = 10f;
    public float stopDistance = 3f;

    private void Reset()
    {
        enemyController = GetComponent<EnemyController>();
    }

    private void OnDrawGizmos()
    {
        if (drawOnlyWhenSelected) return;
        DrawRanges();
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawOnlyWhenSelected) return;
        DrawRanges();
    }

    private void DrawRanges()
    {
        float sight = (enemyController != null) ? enemyController.sightRadius : sightRadius;
        float stop = (enemyController != null) ? enemyController.stopDistance : stopDistance;

        if (drawSightRadius)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, Mathf.Max(0.01f, sight));
        }

        if (drawStopDistance)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, Mathf.Max(0.01f, stop));
        }
    }
}