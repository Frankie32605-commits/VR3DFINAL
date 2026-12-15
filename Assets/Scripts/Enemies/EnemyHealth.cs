using UnityEngine;

// Goes on each Cowboy enemy.
// Shows the enemy's HP above its head. When a bullet hits, it loses HP
// and starts chasing the player. At 0 HP it dies.
public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public float textHeight = 2.2f;

    private TextMesh healthText;

    void Start()
    {
        currentHealth = maxHealth;

        // Make the HP text above the enemy's head
        GameObject textObject = new GameObject("HP Text");
        textObject.transform.SetParent(transform);
        textObject.transform.localPosition = new Vector3(0, textHeight, 0);

        healthText = textObject.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        healthText.font = font;
        textObject.GetComponent<MeshRenderer>().material = font.material;
        healthText.fontSize = 50;
        healthText.characterSize = 0.02f;
        healthText.anchor = TextAnchor.MiddleCenter;
        healthText.color = Color.red;

        UpdateHealthText();
    }

    void Update()
    {
        // Turn the HP text to face the player
        if (healthText != null && Camera.main != null)
        {
            healthText.transform.rotation = Camera.main.transform.rotation;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(gameObject.name + " got shot! HP: " + currentHealth + "/" + maxHealth);

        UpdateHealthText();

        // Getting shot makes the enemy come after you
        EnemyAI ai = GetComponent<EnemyAI>();
        if (ai != null)
        {
            ai.isAlerted = true;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = "HP: " + currentHealth + "/" + maxHealth;
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " died!");
        Destroy(gameObject);
    }
}
