using UnityEngine;

public class Bullet : MonoBehaviour
{
    public bool firedByPlayer = true;

    void Update()
    {
        if (firedByPlayer)
        {
            return;
        }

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
            EnemyHealth enemy = collision.gameObject.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(20);
            }

            BossHealth boss = collision.gameObject.GetComponentInParent<BossHealth>();
            if (boss != null)
            {
                boss.TakeDamage(20);
            }
        }

        Destroy(gameObject);
    }
}
