using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Enemy brain using Unity's NavMesh.
///
///   Patrol  -> walks between patrol points (or wanders near where it started)
///   Chase   -> runs toward the player once it sees them (or gets shot)
///   Attack  -> Cowboys (Ranged) stop and shoot at you; the Troll boss (Melee) swings when close
///   Dead    -> stops everything (EnemyHealth calls OnDeath)
///
/// Needs: a NavMeshAgent on the enemy and a baked NavMesh in the scene
/// (add a NavMeshSurface to the ground and click Bake).
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public enum AttackType { Ranged, Melee }
    public enum State { Patrol, Chase, Attack, Dead }

    [Header("Seeing the player")]
    public float sightRange = 25f;
    [Tooltip("Stops chasing if the player gets this far away.")]
    public float giveUpRange = 45f;
    [Tooltip("How wide the enemy can see, in degrees.")]
    public float fieldOfView = 140f;
    [Tooltip("If on, walls and buildings block its view.")]
    public bool needsLineOfSight = true;
    [Tooltip("Height of the enemy's eyes.")]
    public float eyeHeight = 1.6f;

    [Header("Movement")]
    public float walkSpeed = 1.5f;
    public float runSpeed = 4f;
    [Tooltip("Optional. Empty GameObjects to walk between. If empty, it wanders around its start point.")]
    public Transform[] patrolPoints;
    public float wanderRadius = 8f;
    public float waitAtPoint = 2f;

    [Header("Attack")]
    public AttackType attackType = AttackType.Ranged;
    [Tooltip("Ranged: how far it shoots from. Melee: how close it gets before swinging.")]
    public float attackRange = 15f;
    public float damage = 10f;
    [Tooltip("Seconds between attacks.")]
    public float attackCooldown = 1.5f;
    [Tooltip("Ranged only: chance each shot hits you (0 = never, 1 = always).")]
    [Range(0f, 1f)] public float accuracy = 0.5f;
    [Tooltip("Ranged only: where shots come from. If empty, uses chest height.")]
    public Transform muzzle;
    public AudioClip attackSound;
    [Tooltip("Melee only: delay between starting the swing and the hit landing.")]
    public float meleeHitDelay = 0.5f;

    [Header("Animation state names (optional, leave empty if the model has none)")]
    public string idleAnimation = "";
    public string walkAnimation = "";
    public string runAnimation = "";
    public string attackAnimation = "";

    public State CurrentState { get; private set; } = State.Patrol;

    NavMeshAgent agent;
    Animator animator;
    AudioSource audioSource;
    Transform playerHead;
    IDamageable player;
    Transform playerRoot;
    LineRenderer tracer;

    Vector3 home;
    int patrolIndex;
    float waitUntil;
    float nextAttackTime;
    float pausedUntil;
    string currentAnim;
    bool warnedNoNavMesh;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        home = transform.position;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }

        FindPlayer();
        if (attackType == AttackType.Ranged) tracer = TracerUtil.Create(transform, new Color(1f, 0.6f, 0.3f));
        agent.speed = walkSpeed;
    }

    void FindPlayer()
    {
        PlayerHealth ph = FindFirstObjectByType<PlayerHealth>();
        if (ph != null) { player = ph; playerRoot = ph.transform; }
        if (Camera.main != null) playerHead = Camera.main.transform;
        if (playerRoot == null && playerHead != null) playerRoot = playerHead.root;
    }

    void Update()
    {
        if (CurrentState == State.Dead) return;
        if (playerHead == null) { FindPlayer(); if (playerHead == null) return; }

        if (!agent.isOnNavMesh)
        {
            if (!warnedNoNavMesh)
            {
                Debug.LogWarning($"{name} is not on a NavMesh. Add a NavMeshSurface to the ground and click Bake.", this);
                warnedNoNavMesh = true;
            }
            return;
        }

        if (Time.time < pausedUntil) { agent.isStopped = true; return; }

        float distance = FlatDistance(transform.position, playerHead.position);

        switch (CurrentState)
        {
            case State.Patrol:
                Patrol();
                if (CanSeePlayer(distance)) CurrentState = State.Chase;
                break;

            case State.Chase:
                agent.isStopped = false;
                agent.speed = runSpeed;
                agent.SetDestination(playerHead.position);
                PlayLoop(runAnimation);
                if (distance <= attackRange && HasClearShot()) CurrentState = State.Attack;
                else if (distance > giveUpRange) CurrentState = State.Patrol;
                break;

            case State.Attack:
                agent.isStopped = true;
                FacePlayer();
                if (distance > attackRange * 1.15f || !HasClearShot()) { CurrentState = State.Chase; break; }
                if (Time.time >= nextAttackTime)
                {
                    nextAttackTime = Time.time + attackCooldown;
                    if (attackType == AttackType.Ranged) ShootAtPlayer();
                    else StartCoroutine(MeleeSwing());
                }
                else PlayLoop(idleAnimation);
                break;
        }
    }

    // ---------------------------------------------------------------- patrol

    void Patrol()
    {
        agent.speed = walkSpeed;
        if (agent.pathPending) return;

        if (agent.remainingDistance > agent.stoppingDistance + 0.2f)
        {
            agent.isStopped = false;
            PlayLoop(walkAnimation);
            return;
        }

        // Reached the point: wait a moment, then pick the next one.
        PlayLoop(idleAnimation);
        if (waitUntil == 0f) waitUntil = Time.time + waitAtPoint;
        if (Time.time < waitUntil) return;
        waitUntil = 0f;

        Vector3 next;
        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            next = patrolPoints[patrolIndex].position;
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
        }
        else if (!RandomPointNear(home, wanderRadius, out next)) return;

        agent.SetDestination(next);
    }

    static bool RandomPointNear(Vector3 center, float radius, out Vector3 result)
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 random = center + Random.insideUnitSphere * radius;
            if (NavMesh.SamplePosition(random, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }
        result = center;
        return false;
    }

    // ---------------------------------------------------------------- senses

    bool CanSeePlayer(float distance)
    {
        if (distance > sightRange) return false;

        Vector3 toPlayer = playerHead.position - transform.position;
        toPlayer.y = 0f;
        if (Vector3.Angle(transform.forward, toPlayer) > fieldOfView / 2f) return false;

        return !needsLineOfSight || HasClearShot();
    }

    bool HasClearShot()
    {
        if (!needsLineOfSight) return true;
        Vector3 eyes = transform.position + Vector3.up * eyeHeight;
        if (Physics.Linecast(eyes, playerHead.position, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
        {
            // Hitting ourselves or the player counts as clear.
            if (hit.transform.IsChildOf(transform)) return true;
            if (playerRoot != null && hit.transform.IsChildOf(playerRoot)) return true;
            return false;
        }
        return true;
    }

    // ---------------------------------------------------------------- attacks

    void ShootAtPlayer()
    {
        AnimUtil.Play(animator, attackAnimation, 0.05f);
        currentAnim = null;

        Vector3 from = muzzle != null ? muzzle.position : transform.position + Vector3.up * (eyeHeight - 0.3f);
        Vector3 aim = playerHead.position + Vector3.down * 0.3f;
        bool hits = Random.value <= accuracy;
        if (!hits) aim += Random.onUnitSphere * 0.8f; // near miss

        if (hits && player != null) player.TakeDamage(damage, aim, (aim - from).normalized);
        if (tracer != null) StartCoroutine(TracerUtil.Flash(tracer, from, aim, 0.05f));
        if (attackSound != null) audioSource.PlayOneShot(attackSound);
    }

    IEnumerator MeleeSwing()
    {
        AnimUtil.Play(animator, attackAnimation, 0.1f);
        currentAnim = null;
        if (attackSound != null) audioSource.PlayOneShot(attackSound);

        yield return new WaitForSeconds(meleeHitDelay);
        if (CurrentState == State.Dead || playerHead == null) yield break;

        // Only lands if the player is still in reach (they can dodge by stepping back!).
        if (FlatDistance(transform.position, playerHead.position) <= attackRange * 1.3f && player != null)
            player.TakeDamage(damage, playerHead.position, transform.forward);
    }

    void FacePlayer()
    {
        Vector3 dir = playerHead.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 8f);
    }

    // ---------------------------------------------------------------- called by other scripts

    /// <summary>Called when this enemy gets shot: it starts chasing right away.</summary>
    public void Alert()
    {
        if (CurrentState == State.Patrol) CurrentState = State.Chase;
    }

    /// <summary>Freeze briefly, e.g. while the "get hit" animation plays.</summary>
    public void PauseFor(float seconds) => pausedUntil = Time.time + seconds;

    public void OnDeath()
    {
        CurrentState = State.Dead;
        StopAllCoroutines();
        if (agent != null && agent.enabled && agent.isOnNavMesh) agent.isStopped = true;
        if (tracer != null) tracer.enabled = false;
    }

    // ---------------------------------------------------------------- helpers

    void PlayLoop(string anim)
    {
        if (string.IsNullOrEmpty(anim) || anim == currentAnim) return;
        if (AnimUtil.Play(animator, anim)) currentAnim = anim;
    }

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
