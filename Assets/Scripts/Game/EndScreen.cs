using UnityEngine;
using UnityEngine.SceneManagement;

// Goes on the Win Screen and the Lose Screen. Both start switched off.
// The pirate token switches on the Win Screen when you win.
// PlayerHealth switches on the Lose Screen when you die.
public class EndScreen : MonoBehaviour
{
    void Start()
    {
        // Put the screen 1.5 m in front of the player, facing them
        Transform player = Camera.main.transform;
        Vector3 forward = new Vector3(player.forward.x, 0f, player.forward.z).normalized;
        transform.position = player.position + forward * 1.5f;
        transform.rotation = Quaternion.LookRotation(forward);

        // Freeze the game
        Time.timeScale = 0f;
    }

    // The Restart button calls this (see the button's On Click)
    public void Restart()
    {
        // Unfreeze, then load the level again (it starts back at the main menu)
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
