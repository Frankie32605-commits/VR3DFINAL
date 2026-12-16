using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public AudioClip deathSound;

    private int health = 100;

    private TextMesh healthText;

    void Start()
    {
        // Make the HP text above the cowboy's head
        GameObject textObject = new GameObject("HP Text");
        textObject.transform.SetParent(transform);
        textObject.transform.localPosition = new Vector3(0, 2.2f, 0);

        healthText = textObject.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        healthText.font = font;
        textObject.GetComponent<MeshRenderer>().material = font.material;
        healthText.fontSize = 50;
        healthText.characterSize = 0.02f;
        healthText.anchor = TextAnchor.MiddleCenter;
        healthText.color = Color.red;
        healthText.text = "HP: " + health;
    }

    void Update()
    {
        // Turn the HP text to face the player
        healthText.transform.rotation = Camera.main.transform.rotation;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        healthText.text = "HP: " + health;

        // Getting shot makes the cowboy come after you
        GetComponent<EnemyAI>().isAlerted = true;

        if (health <= 0)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
            Destroy(gameObject);
        }
    }
}
