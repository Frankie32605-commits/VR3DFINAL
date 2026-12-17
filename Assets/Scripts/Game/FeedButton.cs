using UnityEngine;

// Easter egg! Goes on the red Feed button next to the "DO NOT FEED THE CHICKEN" sign.
// The button has a trigger collider, so it knows when a hand touches it.
//   1st feed: the chicken doubles in size.
//   2nd feed: the chicken explodes and does 50 damage to every cowboy still alive (even the boss).
public class FeedButton : MonoBehaviour
{
    public Transform chicken;
    public AudioClip explosionSound;

    private int timesFed = 0;

    void OnTriggerEnter(Collider other)
    {
        // Only count the player's hands (each controller has a "Hand Trigger")
        if (other.name != "Hand Trigger")
        {
            return;
        }

        timesFed++;

        if (timesFed == 1)
        {
            chicken.localScale *= 2f;
        }
        else if (timesFed == 2)
        {
            Explode();
        }
    }

    void Explode()
    {
        AudioSource.PlayClipAtPoint(explosionSound, chicken.position, 1f);
        Destroy(chicken.gameObject);

        // Hurt every cowboy that's alive
        foreach (EnemyHealth cowboy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            cowboy.TakeDamage(50);
        }

        // ...and the boss, if he's out
        foreach (BossHealth boss in FindObjectsByType<BossHealth>(FindObjectsSortMode.None))
        {
            boss.TakeDamage(50);
        }
    }
}
