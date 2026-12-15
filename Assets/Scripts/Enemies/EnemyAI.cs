using UnityEngine;
using UnityEngine.AI;

// Goes on each enemy (and the boss). Uses a NavMeshAgent to walk around.
// If the player gets close (or shoots the enemy), it chases the player.
// When it's close enough, it stops and attacks.
// The scene needs a baked NavMesh: add a NavMesh Surface to the ground and click Bake.
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public float chaseRange = 20f;
    public float attackRange = 10f;
    public int attackDamage = 10;
    public float attackRate = 1f;

    public bool isAlerted = false;

    private NavMeshAgent agent;
    private Transform player;
    private PlayerHealth playerHealth;
    private float nextAttackTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = Camera.main.transform;
        playerHealth = FindFirstObjectByType<PlayerHealth>();
    }

    void Update()
    {
        if (player == null || !agent.isOnNavMesh)
        {
            return;
        }

        // Distance to the player, ignoring height
        Vector3 playerPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distance = Vector3.Distance(transform.position, playerPosition);

        if (distance <= attackRange)
        {
            // Close enough: stop, face the player, attack
            agent.isStopped = true;
            transform.LookAt(playerPosition);
            Attack();
        }
        else if (distance <= chaseRange || isAlerted)
        {
            // Chase the player
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            // Player is too far away: stand still
            agent.isStopped = true;
        }
    }

    void Attack()
    {
        if (Time.time < nextAttackTime)
        {
            return;
        }
        nextAttackTime = Time.time + 1f / attackRate;

        Debug.Log(gameObject.name + " attacks the player!");

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage);
        }
    }
}
