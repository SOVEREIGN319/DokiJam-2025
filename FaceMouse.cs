using UnityEngine;

public class FaceMouse : MonoBehaviour
{
    public LayerMask groundLayer;
    public float RotateSpeed;

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundLayer))
        {
            Vector3 targetPosition = hit.point;

            // Prevents the model from moving up or down (along the Y-axis) to "meet" the mouse cursor.
            targetPosition.y = transform.position.y;

            // Calculate the rotation needed to look at the target position.
            Quaternion targetRotation = Quaternion.LookRotation(targetPosition - transform.position);

            // Apply the rotation smoothly.
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * RotateSpeed); // Adjust 10f for rotation speed

        }
    }
}
