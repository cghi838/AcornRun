using UnityEngine;

public class ReturnToStartOnTouch : MonoBehaviour
{
    [Header("Who gets teleported")]
    [SerializeField] private string playerTag = "Player";

    [Header("Where to teleport")]
    [Tooltip("If empty, the first position where the player starts will be used.")]
    [SerializeField] private Transform respawnPoint;

    private Vector3 cachedStartPosition;
    private Quaternion cachedStartRotation;
    private bool startCached = false;

    private void CacheStartIfNeeded(GameObject player)
    {
        if (startCached) return;

        cachedStartPosition = player.transform.position;
        cachedStartRotation = player.transform.rotation;
        startCached = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        GameObject player = other.gameObject;

        CacheStartIfNeeded(player);

        Vector3 targetPos = respawnPoint ? respawnPoint.position : cachedStartPosition;
        Quaternion targetRot = respawnPoint ? respawnPoint.rotation : cachedStartRotation;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Teleport
        player.transform.SetPositionAndRotation(targetPos, targetRot);

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (cc != null) cc.enabled = true;
    }
}