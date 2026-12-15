using UnityEngine;

// Goes on the bullet prefab. When the bullet hits something,
// it damages enemies or the boss, then disappears.
public class Bullet : MonoBehaviour
{
    public int damage = 25;

    void OnCollisionEnter(Collision collision)
    {
        // Did we hit a cowboy?
        EnemyHealth enemy = collision.gameObject.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        // Did we hit the boss?
        BossHealth boss = collision.gameObject.GetComponentInParent<BossHealth>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
