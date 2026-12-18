using TMPro;
using UnityEngine;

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
        if (Time.timeScale == 0f)
        {
            return;
        }

        health -= damage;
        healthText.text = "Health: " + health;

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
