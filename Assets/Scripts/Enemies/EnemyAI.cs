using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public AudioClip shootSound;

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

        Vector3 playerPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distance = Vector3.Distance(transform.position, playerPosition);

        if (distance <= 6f)
        {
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
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
        }
    }

    void Shoot()
    {
        AudioSource.PlayClipAtPoint(shootSound, firePoint.position);

        Vector3 target = player.position + Random.insideUnitSphere;
        Vector3 direction = (target - firePoint.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(direction));
        bullet.GetComponent<Bullet>().firedByPlayer = false;

        Collider bulletCollider = bullet.GetComponent<Collider>();
        foreach (Collider myCollider in GetComponentsInChildren<Collider>())
        {
            Physics.IgnoreCollision(bulletCollider, myCollider);
        }

        Collider playerBody = FindFirstObjectByType<PlayerHealth>().GetComponent<Collider>();
        if (playerBody != null)
        {
            Physics.IgnoreCollision(bulletCollider, playerBody);
        }

        bullet.GetComponent<Rigidbody>().AddForce(direction * 15f, ForceMode.Impulse);
        Destroy(bullet, 4f);
    }
}
