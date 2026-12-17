using UnityEngine;

// Goes on each cactus. Walking into a cactus takes away 10 health.
// You have to step away and touch it again to get hurt again.
public class Cactus : MonoBehaviour
{
    private Bounds area;
    private bool touching = false;

    void Start()
    {
        // The box around the cactus, made a little bigger so it counts when you bump into it
        area = GetComponent<Collider>().bounds;
        area.Expand(0.5f);
    }

    void Update()
    {
        // Where the player is, at the cactus's height
        Vector3 player = Camera.main.transform.position;
        player.y = area.center.y;

        if (area.Contains(player))
        {
            if (!touching)
            {
                touching = true;
                FindFirstObjectByType<PlayerHealth>().TakeDamage(10);
            }
        }
        else
        {
            touching = false;
        }
    }
}
