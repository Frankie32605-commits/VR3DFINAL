using UnityEngine;

public class FeedButton : MonoBehaviour
{
    public Transform chicken;
    public AudioClip explosionSound;

    private int timesFed = 0;

    void OnTriggerEnter(Collider other)
    {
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

        foreach (EnemyHealth cowboy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            cowboy.TakeDamage(50);
        }

        foreach (BossHealth boss in FindObjectsByType<BossHealth>(FindObjectsSortMode.None))
        {
            boss.TakeDamage(50);
        }
    }
}
