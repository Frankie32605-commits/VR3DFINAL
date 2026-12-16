using UnityEngine;

// The prize. Goes on the pirate token. You grab it by touching it with either hand.
//   1st grab: "BEHIND YOU!" appears on the crate, the boss appears,
//             and the token jumps onto the boss's head.
//   Kill the boss: he falls over and the token drops down where you can reach it.
//   2nd grab: the win screen appears.
// The boss, the "BEHIND YOU!" text and the win screen start switched off in the scene.
public class PirateToken : MonoBehaviour
{
    // The Left Controller and Right Controller under the XR Origin
    public Transform leftHand;
    public Transform rightHand;

    public GameObject boss;
    public GameObject behindYouText;
    public GameObject winScreen;

    private bool bossIsOut = false;
    private bool onBossHead = false;
    private Transform bossHead;

    void Update()
    {
        // Spin
        transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);

        // Ride on top of the boss's head
        if (onBossHead)
        {
            transform.position = bossHead.position + Vector3.up * 1.5f;
            return;
        }

        // Is a hand touching the token?
        if (Vector3.Distance(leftHand.position, transform.position) < 0.5f ||
            Vector3.Distance(rightHand.position, transform.position) < 0.5f)
        {
            if (!bossIsOut)
            {
                FirstGrab();
            }
            else
            {
                // Second grab: you win!
                winScreen.SetActive(true);
                gameObject.SetActive(false);
            }
        }
    }

    void FirstGrab()
    {
        bossIsOut = true;
        onBossHead = true;

        behindYouText.SetActive(true);
        boss.SetActive(true);
        boss.GetComponent<EnemyAI>().isAlerted = true;

        // Find the boss's head bone
        foreach (Transform part in boss.GetComponentsInChildren<Transform>())
        {
            if (part.name == "Head")
            {
                bossHead = part;
            }
        }

        // Let bullets fly through the token so you can shoot the boss
        GetComponent<Collider>().enabled = false;
    }

    // The boss calls this once he has fallen over
    public void BossFellOver()
    {
        onBossHead = false;

        // Float the token above where the boss's head landed, at hand height
        transform.position = new Vector3(bossHead.position.x, boss.transform.position.y + 1.2f, bossHead.position.z);
        GetComponent<Collider>().enabled = true;
    }
}
