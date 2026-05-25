using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class ItemPickup : MonoBehaviour
{
    [SerializeField] private AudioSource pickupSound; // Item Pickup sound
    // Use chosen concept #2 (UnityEvent) to notify item pickup
    [SerializeField]
    public UnityEvent itemPickupEvent = new UnityEvent();
    // Use chosen concept #3 (C# delegate) to add listeners for different item types
    public delegate void AddListenersDelegate(UnityEvent e, CustomArgs args);
    public event Action<GameObject> DestroyEvent; // Use chosen concept #1 (C# event) to notify item destruction

    public int amount = 1;
    public LayerMask playerMask;          // Player layer
    public ItemManager itemManager;

    void Awake()
    {
        if (itemPickupEvent == null) itemPickupEvent = new UnityEvent();
    }

    void Reset()
    {
        // Set to trigger automatically
        Collider collider = GetComponent<Collider>();
        if (collider != null) collider.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsInPlayerMask(other.gameObject)) return; // Check other is Player
        PlayPickupSound();              // sound
        itemPickupEvent.Invoke(); // Use chosen concept #2 (Unity Event), notify item pickup event
        DestroyEvent?.Invoke(gameObject); // Use chosen concept #1 (C# event), notify item destruction event
    }

    private bool IsInPlayerMask(GameObject obj)
    {
        return (playerMask.value & (1 << obj.layer)) != 0;
    }

    // Use chosen concept #3 (C# delegate) to add listeners for different item types
    public void AddListeners(AddListenersDelegate addListeners, CustomArgs args)
    {
        addListeners(itemPickupEvent, args);
    }

    private void PlayPickupSound()
    {
        if (pickupSound != null && pickupSound.clip != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound.clip, transform.position, pickupSound.volume);
        }
    }
}

