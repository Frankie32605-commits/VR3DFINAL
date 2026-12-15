using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// The precious prize. Put this on the "pirate token_0" object in the scene.
///
/// It stays hidden until the BossSpawner says the boss is dead, then appears,
/// spins and bobs in the air. Reach out and touch it with either hand
/// (or walk into it) to collect it and win the game.
/// </summary>
public class PirateToken : MonoBehaviour
{
    [Header("Unlocking")]
    [Tooltip("Hidden until the boss is defeated.")]
    public bool lockedUntilBossDefeated = true;

    [Header("Look")]
    public float spinSpeed = 90f;
    public float bobHeight = 0.1f;
    public float bobSpeed = 2f;

    [Header("Collecting")]
    [Tooltip("How close a hand must get to grab it (meters).")]
    public float handPickupDistance = 0.35f;
    [Tooltip("How close the player's head must get to grab it (meters).")]
    public float bodyPickupDistance = 0.9f;
    public AudioClip appearSound;
    public AudioClip collectSound;
    public GameObject collectEffect;

    [Header("Winning")]
    [Tooltip("Optional: a UI panel or object to switch on when the token is collected.")]
    public GameObject winScreen;
    [Tooltip("Shows a simple \"You win\" message in front of the player if no Win Screen is set.")]
    public bool showDefaultWinMessage = true;
    public string winMessage = "You claimed the pirate treasure!\nYOU WIN!";

    [Header("Events (optional)")]
    public UnityEvent onUnlocked;
    public UnityEvent onCollected;

    public bool IsUnlocked { get; private set; }
    public bool IsCollected { get; private set; }

    Vector3 startPosition;
    XRBaseInputInteractor[] hands;
    Renderer[] renderers;
    Collider[] colliders;

    void Start()
    {
        startPosition = transform.position;
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();
        hands = FindObjectsByType<XRBaseInputInteractor>(FindObjectsSortMode.None);

        if (winScreen != null) winScreen.SetActive(false);

        if (lockedUntilBossDefeated) SetVisible(false);
        else IsUnlocked = true;
    }

    /// <summary>Called by the BossSpawner when the boss dies.</summary>
    public void Unlock()
    {
        if (IsUnlocked) return;
        IsUnlocked = true;
        SetVisible(true);
        if (appearSound != null) AudioSource.PlayClipAtPoint(appearSound, transform.position);
        Debug.Log("The pirate token has appeared!");
        onUnlocked?.Invoke();
    }

    void Update()
    {
        if (!IsUnlocked || IsCollected) return;

        // Spin and bob
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        transform.position = startPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);

        // Touched by a hand?
        foreach (XRBaseInputInteractor hand in hands)
        {
            if (hand != null && Vector3.Distance(hand.transform.position, transform.position) <= handPickupDistance)
            {
                Collect();
                return;
            }
        }

        // Walked into it?
        Camera cam = Camera.main;
        if (cam != null && Vector3.Distance(cam.transform.position, transform.position) <= bodyPickupDistance)
            Collect();
    }

    public void Collect()
    {
        if (IsCollected) return;
        IsCollected = true;

        Debug.Log("Pirate token collected. You win!");
        if (collectSound != null) AudioSource.PlayClipAtPoint(collectSound, transform.position);
        if (collectEffect != null) Destroy(Instantiate(collectEffect, transform.position, Quaternion.identity), 5f);

        if (winScreen != null) winScreen.SetActive(true);
        else if (showDefaultWinMessage) ShowWinMessage();

        onCollected?.Invoke();
        SetVisible(false);
    }

    void ShowWinMessage()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        var go = new GameObject("Win Message");
        Vector3 forward = cam.transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
        go.transform.position = cam.transform.position + forward.normalized * 2f;
        go.transform.rotation = Quaternion.LookRotation(go.transform.position - cam.transform.position);

        var text = go.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.font = font;
        go.GetComponent<MeshRenderer>().material = font.material;
        text.text = winMessage;
        text.fontSize = 64;
        text.characterSize = 0.02f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(1f, 0.85f, 0.2f);
    }

    void SetVisible(bool visible)
    {
        foreach (Renderer r in renderers) if (r != null) r.enabled = visible;
        foreach (Collider c in colliders) if (c != null) c.enabled = visible;
    }
}
