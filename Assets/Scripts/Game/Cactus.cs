using UnityEngine;

public class Cactus : MonoBehaviour
{
    private Bounds area;
    private bool touching = false;

    void Start()
    {
        area = GetComponent<Collider>().bounds;
        area.Expand(0.5f);
    }

    void Update()
    {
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
