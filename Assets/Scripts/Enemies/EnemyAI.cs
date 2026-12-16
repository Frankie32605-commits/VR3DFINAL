using UnityEngine;
using UnityEngine.AI;

// Goes on each cowboy (and the boss). Uses a NavMeshAgent to walk around.
// If the player comes within 12 m (or shoots the cowboy), it chases the player.
// Within 6 m it stops and shoots at the player every 2 seconds.
// The scene needs a baked NavMesh: add a NavMesh Surface to the ground and click Bake.
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public AudioClip shootSound;

    // Set to true when the cowboy gets shot, so it chases the player from anywhere
    public bool isAlerted = false;

    private NavMeshAgent agent;
    private Transform player;
    private float nextShotTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = Camera.main.transform;
    }

    void Update()
    {
        if (!agent.isOnNavMesh)
        {
            return;
        }

        // Where the player is, at the cowboy's height
        Vector3 playerPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distance = Vector3.Distance(transform.position, playerPosition);

        if (distance <= 6f)
        {
            // Close enough: stop, face the player, and shoot
            agent.isStopped = true;
            transform.LookAt(playerPosition);

            if (Time.time >= nextShotTime)
            {
                nextShotTime = Time.time + 2f;
                Shoot();
            }
        }
        else if (distance <= 12f || isAlerted)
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

    void Shoot()
    {
        AudioSource.PlayClipAtPoint(shootSound, firePoint.position);

        // Aim at the player's head, but up to 1 m off so some shots miss
        Vector3 target = player.position + Random.insideUnitSphere;
        Vector3 direction = (target - firePoint.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(direction));
        bullet.GetComponent<Bullet>().firedByPlayer = false;

        // Don't let the bullet hit this cowboy
        Collider bulletCollider = bullet.GetComponent<Collider>();
        foreach (Collider myCollider in GetComponentsInChildren<Collider>())
        {
            Physics.IgnoreCollision(bulletCollider, myCollider);
        }

        // Don't let it hit the player's body either. The Bullet script hurts the player when it reaches their head.
        Collider playerBody = FindFirstObjectByType<PlayerHealth>().GetComponent<Collider>();
        if (playerBody != null)
        {
            Physics.IgnoreCollision(bulletCollider, playerBody);
        }

        bullet.GetComponent<Rigidbody>().AddForce(direction * 15f, ForceMode.Impulse);
        Destroy(bullet, 4f);
    }
}
