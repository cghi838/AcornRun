using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ItemManager : MonoBehaviour
{
    public static int ACORN_PREFAB_INDEX = 0;
    public static int CARROT_PREFAB_INDEX = 1;

    public GameObject[] prefabs; // 0: Acorn prefab, 1: Carrot prefab
    public GameController gameController;
    public UIManager uiManager;
    public PlayerController playerController;

    private List<GameObject> itemList = new List<GameObject>();
    private CustomArgs acornItemArgs;
    private CustomArgs carrotItemArgs;

    void Awake()
    {
        acornItemArgs = new CustomArgs(gameController, uiManager, null);
        carrotItemArgs = new CustomArgs(null, null, playerController);
    }

    // create an item at a random position within the specified terrain bounds
    public GameObject CreateItem(int prefabIndex, Vector3 spawnPos)
    {
        // Debug.Log("Creating item with prefab index: " + prefabIndex);
        if (prefabIndex < 0 || prefabIndex >= prefabs.Length)
        {
            Debug.Log("Invalid prefab index");
            return null;
        }
      
        GameObject newItem = Instantiate(prefabs[prefabIndex], spawnPos, Quaternion.identity);
        if (newItem == null)
        {
            Debug.Log("Failed to instantiate item prefab");
            return null;
        }
        ItemPickup itemPickup = newItem.GetComponent<ItemPickup>();
        if (itemPickup != null)
        {
            itemPickup.itemManager = this;
            itemList.Add(newItem);
            // Use chosen concept #2 (UnityEvent), add listeners for acorn and carrot to ItemPickup.itemPickupEvent
            if (prefabIndex == ACORN_PREFAB_INDEX)
            {
                itemPickup.DestroyEvent += DestroyItem; // Use chosen concept #1 (C# event), add a function to an event
                // Use chosen concept #4 (lambda) to pass a function that adds listeners for acorn item
                itemPickup.AddListeners((e, args) => {
                    e.AddListener(args.GameController.AddCollectedAcorn);
                    e.AddListener(args.UIManager.OnAcornCollected);
                }, acornItemArgs);
            }
            else if (prefabIndex == CARROT_PREFAB_INDEX)
            {
                itemPickup.DestroyEvent += DestroyCarrotItem; // Use chosen concept #1 (C# event), add a function to an event
                // Use chosen concept #5 (anonymous function) to pass a function that adds listeners for carrot item                
                itemPickup.AddListeners(delegate (UnityEvent e, CustomArgs args) {
                    e.AddListener(args.PlayerController.OnHealthItemPickup);
                }, carrotItemArgs);
            }
        }
        else
        {
            Debug.Log("ItemPickup component not found on the instantiated item");
        }
        return newItem;
    }

    public void DestroyItem(GameObject item)
    {
        if (itemList.Contains(item))
        {
            // unsubscribe from the destroy event before destroying the item
            ItemPickup itemPickup = item.GetComponent<ItemPickup>();
            if (itemPickup != null)
            {
                // Use chosen concept #1 (C# event), add a function to an event
                itemPickup.DestroyEvent -= DestroyItem; 
            }
            itemList.Remove(item);
            Destroy(item);
        }
    }

    // Assignment3: Chosen Concept 3 (Vertex and Fragment Shader)
    public void DestroyCarrotItem(GameObject item)
    {
        FadeOutShader fadeOut = item.GetComponent<FadeOutShader>();
        if (fadeOut != null)
        {
            fadeOut.StartFadeOut(1f); // Start fade out effect with a duration of 1 second
        }
        StartCoroutine(RemoveCarrotItemAfterDelay(item, 1.5f)); // delay of 1.5 seconds before destroying the carrot item
    }

    // Assignment3: Chosen Concept 3 (Vertex and Fragment Shader)
    public IEnumerator RemoveCarrotItemAfterDelay(GameObject item, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (itemList.Contains(item))
        {
            // unsubscribe from the destroy event before destroying the item
            ItemPickup itemPickup = item.GetComponent<ItemPickup>();
            if (itemPickup != null)
            {
                // Use chosen concept #1 (C# event), add a function to an event
                itemPickup.DestroyEvent -= DestroyItem;
            }
            itemList.Remove(item);
            Destroy(item);
        }
    }
}