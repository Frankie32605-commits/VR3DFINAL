using TMPro;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public AudioClip deathSound;

    private int health = 100;

    private TextMeshPro healthText;

    void Start()
    {
        // Make the HP text above the cowboy's head
        GameObject textObject = new GameObject("HP Text");
        textObject.transform.SetParent(transform);
        textObject.transform.localPosition = new Vector3(0, 2.2f, 0);

        // TextMeshPro uses the BoldPixels font (it's the default in TMP Settings)
        healthText = textObject.AddComponent<TextMeshPro>();
        healthText.fontSize = 1;
        healthText.alignment = TextAlignmentOptions.Center;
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
            AudioSource.PlayClipAtPoint(deathSound, transform.position, 1f);
            Destroy(gameObject);
        }
    }
}
