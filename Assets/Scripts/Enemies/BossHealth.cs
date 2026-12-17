using TMPro;
using UnityEngine;
using UnityEngine.AI;

// Goes on the boss cowboy.
// Shows the boss's HP above his head. When a bullet hits, he loses HP.
// At 0 HP he falls over, and the pirate token on his head drops down to the player.
public class BossHealth : MonoBehaviour
{
    public AudioClip deathSound;

    private int health = 300;
    private bool isDead = false;

    private TextMeshPro healthText;

    void Start()
    {
        // Make the HP text above the boss's head
        GameObject textObject = new GameObject("Boss HP Text");
        textObject.transform.SetParent(transform);
        textObject.transform.localPosition = new Vector3(0, 2.5f, 0);
        textObject.transform.localScale = Vector3.one;

        // TextMeshPro uses the BoldPixels font (it's the default in TMP Settings)
        healthText = textObject.AddComponent<TextMeshPro>();
        healthText.fontSize = 1.8f;
        healthText.alignment = TextAlignmentOptions.Center;
        healthText.color = Color.magenta;
        healthText.text = "BOSS HP: " + health;
    }

    void Update()
    {
        // Turn the HP text to face the player
        healthText.transform.rotation = Camera.main.transform.rotation;
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
        {
            return;
        }

        health -= damage;
        healthText.text = "BOSS HP: " + health;

        if (health <= 0)
        {
            isDead = true;
            AudioSource.PlayClipAtPoint(deathSound, transform.position, 1f);

            // Stop him walking and shooting, and hide his HP text
            GetComponent<EnemyAI>().enabled = false;
            GetComponent<NavMeshAgent>().enabled = false;
            healthText.gameObject.SetActive(false);

            // Collapse: tip him straight over backwards so he's lying flat
            transform.Rotate(-90f, 0f, 0f);

            FindFirstObjectByType<PirateToken>().BossFellOver();
        }
    }
}
