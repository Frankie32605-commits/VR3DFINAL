using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{
    void Start()
    {
        Transform player = Camera.main.transform;
        Vector3 forward = new Vector3(player.forward.x, 0f, player.forward.z).normalized;
        transform.position = player.position + forward * 1.5f;
        transform.rotation = Quaternion.LookRotation(forward);

        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
