using UnityEngine;

// The prize. Goes on the pirate token.
// Uncheck the token in the Inspector so it starts hidden; the boss turns it on when it dies.
// The token spins, and when the player walks up to it, they win.
public class PirateToken : MonoBehaviour
{
    public float spinSpeed = 90f;
    public float pickupDistance = 1.2f;

    public GameObject winText;
    public AudioSource collectSound;

    void Update()
    {
        // Spin
        transform.Rotate(0, spinSpeed * Time.deltaTime, 0);

        // Did the player walk up to it?
        if (Camera.main != null)
        {
            float distance = Vector3.Distance(Camera.main.transform.position, transform.position);
            if (distance <= pickupDistance)
            {
                Collect();
            }
        }
    }

    void Collect()
    {
        Debug.Log("You got the pirate token! YOU WIN!");

        if (collectSound != null)
        {
            collectSound.Play();
        }

        if (winText != null)
        {
            winText.SetActive(true);
        }

        gameObject.SetActive(false);
    }
}
