using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Goes on the XR Origin (XR Rig). Cowboy bullets take HP away.
// Shows your health on the Health Text in the corner of your view.
// When your HP hits 0, the level restarts.
public class PlayerHealth : MonoBehaviour
{
    public TextMeshPro healthText;

    private int health = 100;

    void Start()
    {
        healthText.text = "Health: " + health;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        healthText.text = "Health: " + health;

        // Turn the text red when health is low
        if (health <= 30)
        {
            healthText.color = Color.red;
        }

        if (health <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
