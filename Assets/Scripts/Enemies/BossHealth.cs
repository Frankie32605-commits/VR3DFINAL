using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class BossHealth : MonoBehaviour
{
    public AudioClip deathSound;

    private int health = 300;
    private bool isDead = false;

    private TextMeshPro healthText;

    void Start()
    {
        GameObject textObject = new GameObject("Boss HP Text");
        textObject.transform.SetParent(transform);
        textObject.transform.localPosition = new Vector3(0, 2.5f, 0);
        textObject.transform.localScale = Vector3.one;

        healthText = textObject.AddComponent<TextMeshPro>();
        healthText.fontSize = 1.8f;
        healthText.alignment = TextAlignmentOptions.Center;
        healthText.color = Color.magenta;
        healthText.text = "BOSS HP: " + health;
    }

    void Update()
    {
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

            GetComponent<EnemyAI>().enabled = false;
            GetComponent<NavMeshAgent>().enabled = false;
            healthText.gameObject.SetActive(false);

            transform.Rotate(-90f, 0f, 0f);

            FindFirstObjectByType<PirateToken>().BossFellOver();
        }
    }
}
