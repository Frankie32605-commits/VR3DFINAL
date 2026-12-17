using Unity.XR.CoreUtils;
using UnityEngine;

// Goes on the Main Menu window, which floats in front of the player at the start.
// The cowboys and the pirate token start switched off, and only appear when you press Start.
public class MainMenu : MonoBehaviour
{
    // The "Cowboys" object (all the normal cowboys are inside it) and the pirate token
    public GameObject cowboys;
    public GameObject token;

    void Start()
    {
        // Give the headset a moment to start tracking, then turn the player to face the menu
        Invoke("TurnPlayerToMenu", 0.5f);
    }

    void TurnPlayerToMenu()
    {
        FindFirstObjectByType<XROrigin>().MatchOriginUpCameraForward(Vector3.up, transform.forward);
    }

    // The Start button calls this (see the button's On Click)
    public void StartGame()
    {
        cowboys.SetActive(true);
        token.SetActive(true);
        gameObject.SetActive(false);
    }
}
