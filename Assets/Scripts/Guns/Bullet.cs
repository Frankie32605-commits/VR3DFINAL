using UnityEngine;

// Goes on the bullet prefab.
// Player bullets do 20 damage to cowboys and the boss when they hit them.
// Cowboy bullets do 10 damage to the player when they fly close to the player's head.
public class Bullet : MonoBehaviour
{
    // The cowboys set this to false when they shoot
    public bool firedByPlayer = true;

    void Update()
    {
        if (firedByPlayer)
        {
            return;
        }

        // Did the cowboy's bullet reach the player's head?
        if (Vector3.Distance(transform.position, Camera.main.transform.position) < 0.5f)
        {
            FindFirstObjectByType<PlayerHealth>().TakeDamage(10);
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (firedByPlayer)
        {
            // Did we hit a cowboy?
            EnemyHealth enemy = collision.gameObject.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(20);
            }

            // Did we hit the boss?
            BossHealth boss = collision.gameObject.GetComponentInParent<BossHealth>();
            if (boss != null)
            {
                boss.TakeDamage(20);
            }
        }

        Destroy(gameObject);
    }
}
