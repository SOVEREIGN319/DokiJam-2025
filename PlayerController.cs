// 8/15/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed; // Existing move speed
    public float boostMoveSpeed; // Boosted move speed
    public Vector3 movement; // Existing movement vector

    [Header("Player Dash Mechanics")]
    public float dashSpeedMultiplier; // Dash Speed
    public float dashSpeedBoostMultiplier; // Boosted Dash Speed
    public float dashDuration; // Length of the dash in seconds
    public float dashCooldown; // Cooldown time in seconds
    private bool canDash = true;
    private bool isDashing = false;

    [Header("Player Kick Mechanics")]
    public float kickRange; // Range of the kick
    public float kickForce; // Force applied to objects hit by the kick
    public float kickCooldown;
    public LayerMask kickableLayer; // Layer of objects that can be kicked
    private bool canKick = true;
    private bool isKicking = false;

    [Header("Player Power-up Mechanics")]
    public bool SpeedBoosted = false;
    public bool ReloadBoosted = false;
    public bool KickBoosted = false;
    public bool DashBoosted = false;

    [Header("Sound Effects")]
    public AudioSource soundAudioSource;
    public AudioClip audioWalk;
    public AudioClip audioDash;

    [Header("Advancements")]
    public bool Key1 = false;
    public bool Key2 = false;

    private Rigidbody rb; // Reference to the Rigidbody component

    private void Awake()
    {
        // Get the Rigidbody component
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("No Rigidbody component found on the player. Please add one.");
        }
    }

    public void MoveCharacter()
    {
        if (SpeedBoosted)
        {
            rb.linearVelocity = movement * boostMoveSpeed;
        }
        else
        {
            rb.linearVelocity = movement * moveSpeed;
        }
    }

    public IEnumerator DashRoutine()
    {
        canDash = false;
        isDashing = true;

        // Store the current movement direction for the dash
        Vector3 dashDirection = movement.normalized; // Use normalized movement for consistent dash direction

        // Apply dash movement
        float startTime = Time.time;
        while (Time.time < startTime + dashDuration)
        {
            if (DashBoosted)
            {
                rb.linearVelocity = dashDirection * moveSpeed * dashSpeedBoostMultiplier;
                yield return null; // Wait for the next frame
            }
            else
            {
                rb.linearVelocity = dashDirection * moveSpeed * dashSpeedMultiplier;
                yield return null; // Wait for the next frame
            }
        }

        isDashing = false;

        // Cooldown period
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    public void KickRoutine()
    {
        if (isKicking || !canKick) return;

        isKicking = true;

        // Detect objects within the kick range
        Collider[] hitObjects = Physics.OverlapSphere(transform.position, kickRange, kickableLayer);

        foreach (Collider hitObject in hitObjects)
        {
            // Apply force to the object if it has a Rigidbody
            Rigidbody rb = hitObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // Calculate direction to apply force
                Vector3 direction = (hitObject.transform.position - transform.position).normalized;
                rb.AddForce(direction * kickForce, ForceMode.Impulse);
            }
        }

        // Cooldown for the kick
        StartCoroutine(KickCooldownRoutine());
    }

    private IEnumerator KickCooldownRoutine()
    {
        canKick = false;
        yield return new WaitForSeconds(kickCooldown); // Example cooldown duration
        canKick = true;
        isKicking = false;
    }

    void Update()
    {
        // Get your existing movement input
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        movement = new Vector3(horizontal, 0f, vertical).normalized;

        // Only allow regular movement if not dashing
        if (!isDashing)
        {
            MoveCharacter(); // Call regular movement function
        }

        // Trigger the dash
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            soundAudioSource.PlayOneShot(audioDash);
            StartCoroutine(DashRoutine());
        }

        // Trigger the kick
        if (Input.GetMouseButtonDown(1))
        {
            KickRoutine();
            Debug.Log("Kick!");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Key1"))
        {
            Key1 = true;
            Debug.Log("Collected Key1");
        }
        else if (collision.gameObject.CompareTag("Key2"))
        {
            Key2 = true;
            Debug.Log("Collected Key2");
        }
    }
}


/*using UnityEngine;
using System.Collections;
using System;
using Unity.VisualScripting;
using Unity.InferenceEngine;
using System.Runtime.CompilerServices;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed; // Existing move speed
    public float boostMoveSpeed; // Boosted move speed
    public Vector3 movement; // Existing movement vector

    [Header("Player Dash Mechanics")]
    public float dashSpeedMultiplier; // Dash Speed
    public float dashSpeedBoostMultiplier; // Boosted Dash Speed
    public float dashDuration; // Length of the dash in seconds
    public float dashCooldown; // Cooldown time in seconds
    private bool canDash = true;
    private bool isDashing = false;

    [Header("Player Kick Mechanics")]
    public float kickRange; // Range of the kick
    public float kickForce; // Force applied to objects hit by the kick
    public float kickCooldown;
    public LayerMask kickableLayer; // Layer of objects that can be kicked
    private bool canKick = true;
    private bool isKicking = false;

    [Header("Player Power-up Mechanics")]
    public bool SpeedBoosted = false;
    public bool ReloadBoosted = false;
    public bool KickBoosted = false;
    public bool DashBoosted = false;

    [Header("Sound Effects")]
    public AudioSource soundAudioSource;
    public AudioClip audioWalk;
    public AudioClip audioDash;

    [Header("Advancements")]
    public bool Key1 = false;
    public bool Key2 = false;

    public interface IDamageable
    {
        void TakeDamage(int damage);
    }

    public void MoveCharacter()
    {
        if (SpeedBoosted)
        {
            transform.Translate(movement * boostMoveSpeed * Time.deltaTime);
        }
        else
        {
            transform.Translate(movement * moveSpeed * Time.deltaTime);
        }
    }

    public IEnumerator DashRoutine()
    {
        canDash = false;
        isDashing = true;

        // Store the current movement direction for the dash
        Vector3 dashDirection = movement.normalized; // Use normalized movement for consistent dash direction

        // Apply dash movement
        float startTime = Time.time;
        while (Time.time < startTime + dashDuration)
        {
            if (DashBoosted)
            {
                transform.Translate(dashDirection * moveSpeed * dashSpeedBoostMultiplier * Time.deltaTime);
                yield return null; // Wait for the next frame
            }
            else
            {
                // Use the stored dashDirection and a higher speed for the dash
                transform.Translate(dashDirection * moveSpeed * dashSpeedMultiplier * Time.deltaTime);
                yield return null; // Wait for the next frame
            }
        }

        isDashing = false;

        // Cooldown period
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    public void KickRoutine()
    {
        if (isKicking || !canKick) return;

        isKicking = true;

        // Detect objects within the kick range
        Collider[] hitObjects = Physics.OverlapSphere(transform.position, kickRange, kickableLayer);

        foreach (Collider hitObject in hitObjects)
        {
            // Apply force to the object if it has a Rigidbody
            Rigidbody rb = hitObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // Calculate direction to apply force
                Vector3 direction = (hitObject.transform.position - transform.position).normalized;
                rb.AddForce(direction * kickForce, ForceMode.Impulse);
            }
        }

        // Cooldown for the kick
        StartCoroutine(KickCooldownRoutine());
    }

    private IEnumerator KickCooldownRoutine()
    {
        canKick = false;
        yield return new WaitForSeconds(kickCooldown); // Example cooldown duration
        canKick = true;
        isKicking = false;
    }

    void Update()
    {
        // Get your existing movement input
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        movement = new Vector3(horizontal, 0f, vertical).normalized;

        // Only allow regular movement if not dashing
        if (!isDashing)
        {
            MoveCharacter(); // Call regular movement function
        }

        // Trigger the dash
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            soundAudioSource.PlayOneShot(audioDash);
            StartCoroutine(DashRoutine());
        }

        // Trigger the kick
        if (Input.GetMouseButtonDown(1))
        {
            KickRoutine();
            Console.WriteLine("Kick!");
        }

        // Sense key collection
        }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Key1"))
        {
            Key1 = true;
            Debug.Log("Collected Key1");
        }
        else if (collision.gameObject.CompareTag("Key2"))
        {
            Key2 = true;
            Debug.Log("Collected Key2");
        }
    }

}*/

