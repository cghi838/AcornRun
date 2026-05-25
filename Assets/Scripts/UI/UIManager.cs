using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class UIManager : MonoBehaviour, IHealthObserver
{
    public static Action<string> loadGameOverScene = SceneManager.LoadScene; // Use chosen concept #7 (Action)
    public PlayerController playerController;
    public Slider healthSlider;
    public GameObject[] acornIcons;
    public GameObject[] acornNums;

    private int acornsCollected = 0;

    void Awake()
    {
        // Use chosen concept #6 (Observer Pattern)
        playerController.AddHealthObserver(this);
    }

    void OnDestroy()
    {
        // Use chosen concept #6 (Observer Pattern)
        playerController.RemoveHealthObserver(this);
    }

    // Use chosen concept #2 (UnityEvent), called from ItemPickup
    public void OnAcornCollected()
    {
        // Update UI elements with the new score
        if (acornsCollected < acornIcons.Length)
        {
            // Shows acorn icon in collected acorns UI
            acornIcons[acornsCollected].SetActive(true);
            acornNums[acornsCollected].SetActive(true);
            acornsCollected++;
        }
    }

    // Use chosen concept #6 (Observer Pattern), implements IHealthObserver method
    public void OnHealthChanged(int currentHealth)
    {
        // Update UI elements with the new health point
        healthSlider.value = currentHealth;
    }
}
