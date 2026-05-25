using UnityEngine;

public class ThirdPersonCameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;              // Player
    public Vector3 offset = new Vector3(0f, 3f, -6f);

    [Header("Smoothing")]
    public float positionSmoothTime = 0.08f;
    public float rotationLerpSpeed = 12f;

    [Header("Look")]
    public Vector3 lookOffset = new Vector3(0f, 1.5f, 0f);

    private Vector3 velocity;

    void LateUpdate()
    {
        // Keep the camera if target is null or inactive (dead/inactive)
        if (target == null || !target.gameObject.activeInHierarchy)
            return;

        // position
        Vector3 desiredPos = target.position + target.TransformDirection(offset);
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, positionSmoothTime);

        // rotation
        Vector3 lookPoint = target.position + lookOffset;
        Quaternion desiredRot = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, rotationLerpSpeed * Time.deltaTime);
    }
}