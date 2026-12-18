using Unity.XR.CoreUtils;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject cowboys;
    public GameObject token;

    void Start()
    {
        Invoke("TurnPlayerToMenu", 0.5f);
    }

    void TurnPlayerToMenu()
    {
        FindFirstObjectByType<XROrigin>().MatchOriginUpCameraForward(Vector3.up, transform.forward);
    }

    public void StartGame()
    {
        cowboys.SetActive(true);
        token.SetActive(true);
        gameObject.SetActive(false);
    }
}
