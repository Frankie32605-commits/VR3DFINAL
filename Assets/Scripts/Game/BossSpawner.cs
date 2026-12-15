using UnityEngine;

// Spawns the boss once all the Cowboys are dead.
// Put this on an empty GameObject where the boss should appear.
public class BossSpawner : MonoBehaviour
{
    public GameObject bossPrefab;
    public Transform spawnPoint;
    public GameObject pirateToken;

    public int bossHealth = 500;
    public int bossDamage = 25;

    private bool bossSpawned = false;

    void Update()
    {
        if (bossSpawned)
        {
            return;
        }

        // Count how many Cowboys are left
        EnemyHealth[] enemiesLeft = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        if (enemiesLeft.Length == 0)
        {
            SpawnBoss();
        }
    }

    void SpawnBoss()
    {
        bossSpawned = true;
        Debug.Log("All the cowboys are dead... the BOSS is here!");

        if (spawnPoint == null)
        {
            spawnPoint = transform;
        }

        GameObject boss = Instantiate(bossPrefab, spawnPoint.position, spawnPoint.rotation);

        // Bullets need a collider to hit the boss
        if (boss.GetComponentInChildren<Collider>() == null)
        {
            CapsuleCollider capsule = boss.AddComponent<CapsuleCollider>();
            capsule.height = 2.5f;
            capsule.radius = 0.6f;
            capsule.center = new Vector3(0, 1.25f, 0);
        }

        // Give the boss health
        BossHealth health = boss.GetComponent<BossHealth>();
        if (health == null)
        {
            health = boss.AddComponent<BossHealth>();
        }
        health.maxHealth = bossHealth;
        health.pirateToken = pirateToken;

        // Give the boss AI so it chases the player
        EnemyAI ai = boss.GetComponent<EnemyAI>();
        if (ai == null)
        {
            ai = boss.AddComponent<EnemyAI>();
        }
        ai.attackRange = 3f;
        ai.attackDamage = bossDamage;
        ai.isAlerted = true;
    }
}
