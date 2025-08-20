using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target; // The object the camera will follow (the player)
    public Vector3 offset = new Vector3(0f, 10f, -5f); // Offset from the target (Y for height, Z for distance)
    public float smoothSpeed = 0.125f; // How smoothly the camera follows

    void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("Camera target is not assigned!");
            return;
        }

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        //Make the camera look at the target
        transform.LookAt(target);
    }
}
