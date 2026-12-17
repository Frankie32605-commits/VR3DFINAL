using TMPro;
using UnityEngine;

// Goes on the XR Origin (XR Rig). Cowboy bullets and cacti take HP away.
// Shows your health on the Health Text in the corner of your view.
// When your HP hits 0, the Lose Screen appears and the game freezes.
public class PlayerHealth : MonoBehaviour
{
    public TextMeshPro healthText;
    public GameObject loseScreen;

    private int health = 100;

    void Start()
    {
        healthText.text = "Health: " + health;
    }

    public void TakeDamage(int damage)
    {
        // The game is frozen (a menu is open), so nothing can hurt you
        if (Time.timeScale == 0f)
        {
            return;
        }

        health -= damage;
        healthText.text = "Health: " + health;

        // Turn the text red when health is low
        if (health <= 30)
        {
            healthText.color = Color.red;
        }

        if (health <= 0)
        {
            loseScreen.SetActive(true);
        }
    }
}
