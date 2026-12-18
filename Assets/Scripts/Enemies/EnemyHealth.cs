using TMPro;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public AudioClip deathSound;

    private int health = 100;

    private TextMeshPro healthText;

    void Start()
    {
        GameObject textObject = new GameObject("HP Text");
        textObject.transform.SetParent(transform);
        textObject.transform.localPosition = new Vector3(0, 2.2f, 0);

        healthText = textObject.AddComponent<TextMeshPro>();
        healthText.fontSize = 1;
        healthText.alignment = TextAlignmentOptions.Center;
        healthText.color = Color.red;
        healthText.text = "HP: " + health;
    }

    void Update()
    {
        healthText.transform.rotation = Camera.main.transform.rotation;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        healthText.text = "HP: " + health;

        GetComponent<EnemyAI>().isAlerted = true;

        if (health <= 0)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position, 1f);
            Destroy(gameObject);
        }
    }
}
