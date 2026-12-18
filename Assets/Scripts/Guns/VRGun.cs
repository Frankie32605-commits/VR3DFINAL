using UnityEngine;

public class VRGun : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public AudioClip shootSound;

    private float nextShotTime = 0f;

    public void Shoot()
    {
        if (Time.time < nextShotTime)
        {
            return;
        }
        nextShotTime = Time.time + 0.5f;

        AudioSource.PlayClipAtPoint(shootSound, firePoint.position);

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        foreach (Collider gunCollider in GetComponentsInChildren<Collider>())
        {
            Physics.IgnoreCollision(bullet.GetComponent<Collider>(), gunCollider);
        }

        bullet.GetComponent<Rigidbody>().AddForce(firePoint.forward * 50f, ForceMode.Impulse);
        Destroy(bullet, 4f);
    }
}
