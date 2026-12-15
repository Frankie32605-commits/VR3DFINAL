using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

/// <summary>
/// Spawns the final boss once the wave of Cowboys is cleared, then unlocks the
/// pirate token when the boss is killed.
///
/// Setup: make an empty GameObject called "BossSpawner" where the boss should appear,
/// add this script, drag the Troll prefab (Monster_Orc (Troll)/Prefabs/monster_orc)
/// into Boss Prefab, and drag the pirate token into Pirate Token.
/// </summary>
public class BossSpawner : MonoBehaviour
{
    public enum SpawnTrigger { AllEnemiesDead, KillCount, PlayerEntersArea }

    [Header("Boss")]
    public GameObject bossPrefab;
    [Tooltip("Where the boss appears. If empty, uses this object's position.")]
    public Transform spawnPoint;

    [Header("When does the boss spawn?")]
    public SpawnTrigger spawnWhen = SpawnTrigger.AllEnemiesDead;
    [Tooltip("For KillCount: how many enemies must die first.")]
    public int killsNeeded = 10;
    [Tooltip("For PlayerEntersArea: how close the player must get to the spawn point.")]
    public float areaRadius = 10f;
    [Tooltip("Seconds to wait before the boss shows up.")]
    public float spawnDelay = 3f;

    [Header("Boss stats (applied when spawned)")]
    public string bossName = "Troll Boss";
    public float bossHealth = 600f;
    public float bossDamage = 25f;
    public float bossAttackRange = 2.5f;
    public float bossRunSpeed = 3.5f;
    public float bossScale = 1.5f;

    [Header("Boss animations (Troll defaults)")]
    public string idleAnim = "Monster_anim|Fighting_stance";
    public string walkAnim = "Monster_anim|Walk";
    public string runAnim = "Monster_anim|Run";
    public string attackAnim = "Monster_anim|Atack";
    public string hitAnim = "Monster_anim|Get_hit";
    public string deathAnim = "Monster_anim|Death";

    [Header("Entrance")]
    [Tooltip("Boss rises up out of the ground.")]
    public bool riseFromGround = true;
    public float riseDepth = 3f;
    public float riseTime = 2.5f;
    public AudioClip spawnSound;
    public GameObject spawnEffect;

    [Header("Prize")]
    public PirateToken pirateToken;

    [Header("Events (optional)")]
    public UnityEvent onBossSpawned;
    public UnityEvent onBossDefeated;

    public int Kills { get; private set; }
    public bool BossSpawned { get; private set; }
    public EnemyHealth Boss { get; private set; }

    Transform player;

    void OnEnable() => EnemyHealth.AnyEnemyDied += OnEnemyDied;
    void OnDisable() => EnemyHealth.AnyEnemyDied -= OnEnemyDied;

    void Start()
    {
        if (spawnPoint == null) spawnPoint = transform;
        if (Camera.main != null) player = Camera.main.transform;
        if (bossPrefab == null) Debug.LogWarning("BossSpawner: no Boss Prefab assigned.", this);
    }

    void Update()
    {
        if (BossSpawned || spawnWhen != SpawnTrigger.PlayerEntersArea) return;
        if (player == null && Camera.main != null) player = Camera.main.transform;
        if (player != null && Vector3.Distance(player.position, spawnPoint.position) <= areaRadius)
            StartCoroutine(SpawnBoss());
    }

    void OnEnemyDied(EnemyHealth enemy)
    {
        if (enemy.isBoss)
        {
            if (enemy == Boss) BossDefeated();
            return;
        }

        Kills++;
        Debug.Log($"Enemies killed: {Kills}");
        if (BossSpawned) return;

        if (spawnWhen == SpawnTrigger.KillCount && Kills >= killsNeeded)
            StartCoroutine(SpawnBoss());
        else if (spawnWhen == SpawnTrigger.AllEnemiesDead && EnemiesLeft() == 0)
            StartCoroutine(SpawnBoss());
    }

    int EnemiesLeft()
    {
        int left = 0;
        foreach (EnemyHealth e in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
            if (!e.IsDead && !e.isBoss) left++;
        return left;
    }

    /// <summary>Can also be called from a button or another script to force the boss in.</summary>
    public void SpawnBossNow()
    {
        if (!BossSpawned) StartCoroutine(SpawnBoss());
    }

    IEnumerator SpawnBoss()
    {
        if (BossSpawned || bossPrefab == null) yield break;
        BossSpawned = true;
        Debug.Log("All enemies down... the boss is coming!");

        yield return new WaitForSeconds(spawnDelay);

        Vector3 groundPos = spawnPoint.position;
        if (NavMesh.SamplePosition(groundPos, out NavMeshHit navHit, 5f, NavMesh.AllAreas))
            groundPos = navHit.position;

        Quaternion facing = spawnPoint.rotation;
        if (player != null)
        {
            Vector3 toPlayer = player.position - groundPos;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude > 0.01f) facing = Quaternion.LookRotation(toPlayer);
        }

        Vector3 startPos = riseFromGround ? groundPos + Vector3.down * riseDepth : groundPos;
        GameObject boss = Instantiate(bossPrefab, startPos, facing);
        boss.name = bossName;
        boss.transform.localScale *= bossScale;

        // Make sure the boss has health, a NavMeshAgent and AI (adds them if the prefab doesn't).
        EnemyHealth health = boss.GetComponent<EnemyHealth>();
        if (health == null) health = boss.AddComponent<EnemyHealth>();
        health.enemyName = bossName;
        health.isBoss = true;
        health.maxHealth = bossHealth;
        health.headshotMultiplier = 1.5f;
        health.knockback = 0.05f;
        health.hitAnimation = hitAnim;
        health.deathAnimation = deathAnim;
        health.destroyDelay = 6f;
        health.barWidth = 1.2f;

        NavMeshAgent agent = boss.GetComponent<NavMeshAgent>();
        if (agent == null) agent = boss.AddComponent<NavMeshAgent>();
        agent.enabled = false; // off while rising out of the ground
        agent.radius = 0.6f * bossScale;
        agent.height = 2f * bossScale;
        agent.stoppingDistance = bossAttackRange * 0.8f;

        EnemyAI ai = boss.GetComponent<EnemyAI>();
        if (ai == null) ai = boss.AddComponent<EnemyAI>();
        ai.enabled = false;
        ai.attackType = EnemyAI.AttackType.Melee;
        ai.attackRange = bossAttackRange;
        ai.damage = bossDamage;
        ai.attackCooldown = 2f;
        ai.runSpeed = bossRunSpeed;
        ai.walkSpeed = bossRunSpeed * 0.5f;
        ai.sightRange = 100f;
        ai.giveUpRange = 1000f; // the boss never gives up
        ai.needsLineOfSight = false;
        ai.idleAnimation = idleAnim;
        ai.walkAnimation = walkAnim;
        ai.runAnimation = runAnim;
        ai.attackAnimation = attackAnim;

        Boss = health;

        if (spawnSound != null) AudioSource.PlayClipAtPoint(spawnSound, groundPos);
        if (spawnEffect != null) Destroy(Instantiate(spawnEffect, groundPos, Quaternion.identity), 5f);

        // Rise up out of the ground.
        if (riseFromGround)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / riseTime;
                boss.transform.position = Vector3.Lerp(startPos, groundPos, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
        }

        boss.transform.position = groundPos;
        agent.enabled = true;
        agent.Warp(groundPos);
        ai.enabled = true;
        ai.Alert(); // comes straight for the player

        onBossSpawned?.Invoke();
    }

    void BossDefeated()
    {
        Debug.Log("Boss defeated! The pirate token is unlocked.");
        onBossDefeated?.Invoke();
        if (pirateToken != null) pirateToken.Unlock();
    }

    void OnDrawGizmos()
    {
        Transform p = spawnPoint != null ? spawnPoint : transform;
        Gizmos.color = new Color(0.8f, 0.1f, 0.9f);
        Gizmos.DrawWireSphere(p.position, 1f);
        if (spawnWhen == SpawnTrigger.PlayerEntersArea) Gizmos.DrawWireSphere(p.position, areaRadius);
    }
}
