using UnityEngine;

// Shoots a bullet out of the gun.
// To fire with the VR trigger: on the gun's XR Grab Interactable, open
// Interactable Events > Activated, click +, drag the gun in, and pick VRGun > Shoot.
public class VRGun : MonoBehaviour
{
    public GameObject bulletPrefab;

    public Transform firePoint;

    public float bulletSpeed = 50f;
    public float fireRate = 2f;
    public int damage = 25;

    public ParticleSystem muzzleFlash;
    public AudioSource shootSound;

    private float nextTimeToFire = 0f;

    public void Shoot()
    {
        // Wait between shots
        if (Time.time < nextTimeToFire)
        {
            return;
        }
        nextTimeToFire = Time.time + 1f / fireRate;

        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        if (shootSound != null)
        {
            shootSound.Play();
        }

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // Tell the bullet how much damage to do
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.damage = damage;
        }

        // Don't let the bullet hit the gun it came out of
        Collider bulletCollider = bullet.GetComponent<Collider>();
        if (bulletCollider != null)
        {
            foreach (Collider gunCollider in GetComponentsInChildren<Collider>())
            {
                Physics.IgnoreCollision(bulletCollider, gunCollider);
            }
        }

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(firePoint.forward * bulletSpeed, ForceMode.Impulse);
        }
        else
        {
            Debug.LogWarning("The bullet prefab needs a Rigidbody component to move!");
        }

        Destroy(bullet, 4f);
    }
}
