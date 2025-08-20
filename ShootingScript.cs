using UnityEngine;
using UnityEngine.Audio;

public class ShootBehaviour : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform firePoint;         // Bullet spawn point
    public Camera mainCamera;

    [Header("Bullet Variables")]
    public float bulletSpeed;     // Bullet Speed
    public int bulletCount; // Current ammo
    public int bulletMax; // Max ammo
    public float bulletLifetime; // Time until bullet despawns

    [Header("Reload Variables")]
    public float reloadSpeed = 3f; // Reload time in seconds
    private float reloadTimer;
    public bool isReloading;

    [Header("Sound Effects")]
    public AudioSource soundAudioSource;
    public AudioClip audioShoot;
    public AudioClip audioReload;


    public float time;
    void Update()
    {
        // Check for mouse click (left button) or other input for firing
        if (Input.GetButtonDown("Fire1") && bulletCount > 0 && !isReloading) // "Fire1" is left mouse button by default
        {
            soundAudioSource.PlayOneShot(audioShoot);
            Shoot();
            bulletCount -= 1;
        }
        else if (bulletCount <= 0 && !isReloading)
        {
            // Start reloading
            isReloading = true;
            soundAudioSource.PlayOneShot(audioReload);
            reloadTimer = reloadSpeed; // Set the reload timer
        }

        // Handle reloading
        if (isReloading)
        {
            reloadTimer -= Time.deltaTime; // Decrease the timer

            if (reloadTimer <= 0)
            {
                // Reload complete
                bulletCount = bulletMax;
                isReloading = false;
            }
        }
    }

    void Shoot()
    {
        // Ensure a main camera is assigned
        if (mainCamera == null)
        {
            Debug.LogError("Main Camera not assigned! Please assign your main camera in the Inspector.");
            return;
        }

        // Create a ray from the camera through the mouse position
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Determine a target point for the bullet
        Vector3 targetPoint;

        // If the ray hits something, set the target point to the hit point
        if (Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point;
        }
        else
        {
            // If the ray doesn't hit anything, project a point far away along the ray
            // This assumes a relatively flat ground or a consistent depth for the target
            targetPoint = ray.GetPoint(50f); // 50 units away from the camera along the ray
        }

        // Calculate the direction from the firePoint to the targetPoint
        Vector3 directionToTarget = (targetPoint - firePoint.position).normalized;

        // Instantiate the projectile at the firePoint's position
        GameObject bullet = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        // Get the Rigidbody component of the instantiated bullet
        Rigidbody bulletRigidbody = bullet.GetComponent<Rigidbody>();

        // Add force to the bullet in the calculated direction
        if (bulletRigidbody != null)
        {
            bulletRigidbody.linearVelocity = directionToTarget * bulletSpeed;
        }
        // Destroys the bullet after 3 seconds
        Destroy(bullet, bulletLifetime);
    }
}
