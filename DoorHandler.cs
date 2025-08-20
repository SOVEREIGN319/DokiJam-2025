using UnityEngine;

public class ShiftCircle036 : MonoBehaviour
{
    [SerializeField]
    private float shiftSpeed = 1f; // Speed of the shift, adjustable in the Inspector

    private Transform circle036; // Reference to Circle.036
    private Vector3 targetPosition;
    private bool isShifting = false;
    public bool isLocked;

    private void Start()
    {
        // Find the child named "Circle.036" directly attached to this GameObject
        circle036 = transform.Find("Circle.036");

        if (circle036 == null)
        {
            Debug.LogError("Circle.036 not found as a direct child of this GameObject.");
            return;
        }

        // Calculate the target position (2 units to the left of the current position)
        targetPosition = circle036.localPosition + Vector3.forward * 2f;
    }

    private void Update()
    {
        if (circle036 != null && isShifting)
        {
            // Smoothly move Circle.036 to the target position
            circle036.localPosition = Vector3.MoveTowards(circle036.localPosition, targetPosition, shiftSpeed * Time.deltaTime);

            // Check if the target position is reached
            if (Vector3.Distance(circle036.localPosition, targetPosition) < 0.01f)
            {
                isShifting = false;

                // Destroy Circle.036 after it finishes shifting
                Destroy(circle036.gameObject);
            }
        }
    }

    // Public method to start the shift
    public void StartShifting()
    {
        isShifting = true;
    }

    // Detect when an object enters the trigger collider
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object has the tag "Player"
        if (other.CompareTag("Player"))
        {
            StartShifting();
        }
    }
}