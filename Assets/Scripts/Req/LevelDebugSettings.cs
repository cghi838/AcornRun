using UnityEngine;

public class LevelDebugSettings : MonoBehaviour
{
    [Header("Spawn Debug")]
    [Tooltip("Enable this to show debug options used during testing.")]
    public bool enableDebugMode = true;

    [Tooltip("How many enemies to spawn in debug testing.")]
    [Range(1, 20)]
    public int debugEnemyCount = 5;

    [Tooltip("Delay between debug spawns in seconds.")]
    [Min(0f)]
    public float spawnDelay = 1f;

    [Header("Player Debug")]
    [Tooltip("Optional override spawn point for player testing.")]
    public Transform playerSpawnOverride;

    [Tooltip("Starting health used only for testing.")]
    [Range(1, 20)]
    public int testStartingHealth = 10;

    [Header("Notes")]
    [TextArea(2, 5)]
    public string testerNotes = "Use this object to store level testing values.";
}