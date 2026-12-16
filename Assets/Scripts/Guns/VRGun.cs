using UnityEngine;

// Shoots a bullet out of the gun.
// To fire with the VR trigger: on the gun's XR Grab Interactable, open
// Interactable Events > Activated, click +, drag the gun in, and pick VRGun > Shoot.
public class VRGun : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public AudioClip shootSound;

    private float nextShotTime = 0f;

    public void Shoot()
    {
        // Only allow 2 shots per second
        if (Time.time < nextShotTime)
        {
            return;
        }
        nextShotTime = Time.time + 0.5f;

        AudioSource.PlayClipAtPoint(shootSound, firePoint.position);

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // Don't let the bullet hit the gun it came out of
        foreach (Collider gunCollider in GetComponentsInChildren<Collider>())
        {
            Physics.IgnoreCollision(bullet.GetComponent<Collider>(), gunCollider);
        }

        bullet.GetComponent<Rigidbody>().AddForce(firePoint.forward * 50f, ForceMode.Impulse);
        Destroy(bullet, 4f);
    }
}
