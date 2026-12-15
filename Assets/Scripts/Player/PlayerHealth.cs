using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// The player's health. Put this on the "XR Origin (XR Rig)" object.
/// Enemies find it automatically and damage it when they shoot or hit you.
/// When HP reaches 0 the level restarts.
/// </summary>
public class PlayerHealth : MonoBehaviour, IDamageable
{
    public float maxHealth = 100f;
    [Tooltip("HP regained per second after not being hit for a while. 0 = no healing.")]
    public float regenPerSecond = 2f;
    public float regenDelay = 5f;

    [Header("Feedback (optional)")]
    public AudioClip hurtSound;
    public AudioClip deathSound;

    [Header("Death")]
    public bool restartLevelOnDeath = true;
    public float restartDelay = 3f;

    [Header("Events")]
    public UnityEvent<float, float> onDamaged; // current, max (hook up a UI bar here)
    public UnityEvent onDeath;

    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    float lastHitTime;
    AudioSource audioSource;

    void Awake()
    {
        CurrentHealth = maxHealth;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (IsDead || regenPerSecond <= 0f || CurrentHealth >= maxHealth) return;
        if (Time.time - lastHitTime >= regenDelay)
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + regenPerSecond * Time.deltaTime);
    }

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitDirection)
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        lastHitTime = Time.time;
        Debug.Log($"Player hit for {amount:0}. HP: {CurrentHealth:0}/{maxHealth:0}");
        onDamaged?.Invoke(CurrentHealth, maxHealth);
        if (hurtSound != null) audioSource.PlayOneShot(hurtSound);

        if (CurrentHealth <= 0f) Die();
    }

    void Die()
    {
        IsDead = true;
        Debug.Log("Player died.");
        if (deathSound != null) audioSource.PlayOneShot(deathSound);
        onDeath?.Invoke();
        if (restartLevelOnDeath) Invoke(nameof(Restart), restartDelay);
    }

    void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
