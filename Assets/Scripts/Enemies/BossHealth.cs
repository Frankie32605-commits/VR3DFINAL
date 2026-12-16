using UnityEngine;
using UnityEngine.AI;

// Goes on the boss cowboy.
// Shows the boss's HP above his head. When a bullet hits, he loses HP.
// At 0 HP he falls over, and the pirate token on his head drops down to the player.
public class BossHealth : MonoBehaviour
{
    public AudioClip deathSound;

    private int health = 200;
    private bool isDead = false;

    private TextMesh healthText;

    void Start()
    {
        // Make the HP text above the boss's head
        GameObject textObject = new GameObject("Boss HP Text");
        textObject.transform.SetParent(transform);
        textObject.transform.localPosition = new Vector3(0, 2.5f, 0);
        textObject.transform.localScale = Vector3.one;

        healthText = textObject.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        healthText.font = font;
        textObject.GetComponent<MeshRenderer>().material = font.material;
        healthText.fontSize = 60;
        healthText.characterSize = 0.03f;
        healthText.anchor = TextAnchor.MiddleCenter;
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
            AudioSource.PlayClipAtPoint(deathSound, transform.position);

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
