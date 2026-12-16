using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Goes on the Win Screen canvas, which starts switched off.
// The pirate token switches it on when you win.
public class WinScreen : MonoBehaviour
{
    void Start()
    {
        // Put the screen 1.5 m in front of the player, facing them
        Transform player = Camera.main.transform;
        Vector3 forward = new Vector3(player.forward.x, 0f, player.forward.z).normalized;
        transform.position = player.position + forward * 1.5f;
        transform.rotation = Quaternion.LookRotation(forward);

        // The game is over: stop the cowboys that are left
        foreach (EnemyAI cowboy in FindObjectsByType<EnemyAI>(FindObjectsSortMode.None))
        {
            cowboy.enabled = false;
            cowboy.GetComponent<NavMeshAgent>().enabled = false;
        }

        // ...and get rid of their bullets
        foreach (Bullet bullet in FindObjectsByType<Bullet>(FindObjectsSortMode.None))
        {
            Destroy(bullet.gameObject);
        }
    }

    // The Restart button calls this (see the button's On Click)
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
