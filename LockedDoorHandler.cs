using TMPro;
using UnityEngine;

public class LockedDoorHandler : MonoBehaviour
{
    [SerializeField]
    private GameObject player; // Reference to the player GameObject

    private PlayerController playerController; // Reference to the player's script

    private bool isDoorUnlocked = false; // Tracks whether the door is unlocked
    private Vector3 targetPosition;
    private float shiftSpeed = 1f;

    private bool isShifting = false;
    private Transform circle036; // Reference to Circle.036

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("Player GameObject is not assigned. Please assign it in the Inspector.");
            return;
        }

        // Get the PlayerController script from the player GameObject
        playerController = player.GetComponent<PlayerController>();

        if (playerController == null)
        {
            Debug.LogError("PlayerController script not found on the player GameObject.");
        }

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

    void Update()
    {
        // Check if the player has both keys
        if (!isDoorUnlocked && playerController != null && playerController.Key1 && playerController.Key2)
        {
            isDoorUnlocked = true; // Mark the door as unlocked
            OnDoorUnlocked(); // Call the method to handle the unlocked door
        }

        // If the door is unlocked, allow the rest of the script to run
        if (isDoorUnlocked)
        {
            RunUnlockedDoorLogic();
            if (circle036 != null && isDoorUnlocked)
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
    }

    // Logic to handle what happens when the door is unlocked
    private void OnDoorUnlocked()
    {
        Debug.Log("The door is now unlocked! You can proceed.");
        // Add any additional logic for unlocking the door (e.g., animations, sound effects, etc.)
    }

    // Logic to run when the door is unlocked
    private void RunUnlockedDoorLogic()
    {
        // Add the logic that should run when the door is unlocked
        Debug.Log("Running unlocked door logic...");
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