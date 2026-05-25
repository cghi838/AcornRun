using System;
using UnityEngine;

public class GameController : MonoBehaviour, IHealthObserver
{
    // Assignment2: Chosen Concept 2 (UnityEngine/UnityEditor Attributes) implementation to enforce constraints in the Inspector
    [Range(1f, 5f)]
    [Tooltip("Number of acorns required to win the game must be at least 1 and at most 5")]
    public int requiredAcornsToWin = 5;
    public ItemManager itemManager;
    public PlayerController playerController;

    public Vector3[] acornSpawnPositions;
    public Vector3[] carrotSpawnPositions;

    [SerializeField]
    private int collectedAcorns = 0;

    // Start is called before the first frame update
    void Start()
    {
        if (itemManager != null)
        {
            for (int i = 0; i < acornSpawnPositions.Length; i++)
            {
                itemManager.CreateItem(ItemManager.ACORN_PREFAB_INDEX, acornSpawnPositions[i]); // 0: Acorn prefab index
            }
            for (int i = 0; i < carrotSpawnPositions.Length; i++)
            {
                itemManager.CreateItem(ItemManager.CARROT_PREFAB_INDEX, carrotSpawnPositions[i]); // 1: Carrot prefab index
            }
        }
        if (playerController != null) playerController.AddHealthObserver(this); // Use chosen concept #6 (Observer Pattern)
    }

    // Assignment2: Chosen Concept 3 (Custom Inspector with IMGUI) implementation
    // ForceLose (Editor: ForceLose Button)
    public void ForceLose()
    {
        GameOver("EndScene");
    }

    // Assignment2: Chosen Concept 3 (Custom Inspector with IMGUI) implementation
    // ForceWin (Editor: ForceWin Button)
    public void ForceWin()
    {
        collectedAcorns = requiredAcornsToWin;
        GameOver("SuccessScene");
    }

    private void GameOver(string sceneName)
    {
        UIManager.loadGameOverScene?.Invoke(sceneName); // Use chosen concept #7 (Action), call Action function
    }

    // Use chosen concept #2 (UnityEvent), called from ItemPickup
    public void AddCollectedAcorn()
    {
        collectedAcorns++;
        if (collectedAcorns >= requiredAcornsToWin) GameOver("SuccessScene");
    }

    // Use chosen concept #6 (Observer Pattern) implement
    public void OnHealthChanged(int currentHealth)
    {
        if (currentHealth <= 0) GameOver("EndScene");
    }
}
