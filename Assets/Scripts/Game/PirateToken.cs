using UnityEngine;

public class PirateToken : MonoBehaviour
{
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
        transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);

        if (onBossHead)
        {
            transform.position = bossHead.position + Vector3.up * 1.5f;
            return;
        }

        if (Vector3.Distance(leftHand.position, transform.position) < 0.5f ||
            Vector3.Distance(rightHand.position, transform.position) < 0.5f)
        {
            if (!bossIsOut)
            {
                FirstGrab();
            }
            else
            {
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

        foreach (Transform part in boss.GetComponentsInChildren<Transform>())
        {
            if (part.name == "Head")
            {
                bossHead = part;
            }
        }

        GetComponent<Collider>().enabled = false;
    }

    public void BossFellOver()
    {
        onBossHead = false;

        transform.position = new Vector3(bossHead.position.x, boss.transform.position.y + 1.2f, bossHead.position.z);
        GetComponent<Collider>().enabled = true;
    }
}
