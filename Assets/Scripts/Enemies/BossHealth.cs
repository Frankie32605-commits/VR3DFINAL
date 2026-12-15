using UnityEngine;

// Goes on the boss (the BossSpawner adds it for you).
// Shows the boss's HP above its head. When a bullet hits, it loses HP.
// When the boss dies, the pirate token appears.
public class BossHealth : MonoBehaviour
{
    public int maxHealth = 500;
    public int currentHealth;

    public float textHeight = 3.5f;

    public GameObject pirateToken;

    private TextMesh healthText;

    void Start()
    {
        currentHealth = maxHealth;

        // Make the HP text above the boss's head
        GameObject textObject = new GameObject("Boss HP Text");
        textObject.transform.SetParent(transform);
        textObject.transform.localPosition = new Vector3(0, textHeight, 0);

        healthText = textObject.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        healthText.font = font;
        textObject.GetComponent<MeshRenderer>().material = font.material;
        healthText.fontSize = 60;
        healthText.characterSize = 0.03f;
        healthText.anchor = TextAnchor.MiddleCenter;
        healthText.color = Color.magenta;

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
        Debug.Log("Boss got shot! HP: " + currentHealth + "/" + maxHealth);

        UpdateHealthText();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = "BOSS HP: " + currentHealth + "/" + maxHealth;
        }
    }

    void Die()
    {
        Debug.Log("The boss is dead! The pirate token has appeared!");

        if (pirateToken != null)
        {
            pirateToken.SetActive(true);
        }

        Destroy(gameObject);
    }
}
