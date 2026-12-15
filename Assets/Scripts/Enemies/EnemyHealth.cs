using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

/// <summary>
/// Hit points for an enemy (Cowboy) or the boss (Troll), and what happens when a bullet hits it.
///
/// On every hit:  loses HP (double for headshots), flashes red, gets knocked back a little,
///                plays its "get hit" animation and sound, and turns to fight the player.
/// On death:      stops moving, plays its death animation (or falls over), tells the
///                BossSpawner it died, then disappears after a few seconds.
/// A floating health bar with the enemy's name and HP shows above its head.
/// </summary>
public class EnemyHealth : MonoBehaviour, IDamageable
{
    /// <summary>Fired whenever any enemy dies. The BossSpawner listens to this.</summary>
    public static event Action<EnemyHealth> AnyEnemyDied;

    [Header("Who is this?")]
    public string enemyName = "Cowboy";
    [Tooltip("Tick this for the final boss.")]
    public bool isBoss = false;

    [Header("Health")]
    public float maxHealth = 100f;
    [Tooltip("Damage is multiplied by this when the bullet hits the head (top part of the body).")]
    public float headshotMultiplier = 2f;
    [Tooltip("How much of the top of the body counts as the head (0.15 = top 15%).")]
    [Range(0f, 0.5f)] public float headZone = 0.15f;

    [Header("When a bullet hits")]
    public Color hitFlashColor = Color.red;
    public float hitFlashTime = 0.1f;
    [Tooltip("How far (meters) a bullet pushes the enemy back.")]
    public float knockback = 0.25f;
    [Tooltip("Animator state to play when hit, e.g. \"Monster_anim|Get_hit\". Leave empty if none.")]
    public string hitAnimation = "";
    public AudioClip hitSound;

    [Header("Death")]
    [Tooltip("Animator state to play on death, e.g. \"Monster_anim|Death\". If empty, the enemy falls over.")]
    public string deathAnimation = "";
    public AudioClip deathSound;
    [Tooltip("Seconds before the body disappears.")]
    public float destroyDelay = 4f;

    [Header("Health bar above head")]
    public bool showHealthBar = true;
    public float barWidth = 0.6f;
    public float barAboveHead = 0.35f;

    [Header("Events (optional)")]
    public UnityEvent<float, float> onDamaged; // current HP, max HP
    public UnityEvent onDeath;

    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }
    public float HealthPercent => maxHealth > 0f ? CurrentHealth / maxHealth : 0f;

    Renderer[] renderers;
    MaterialPropertyBlock flashBlock;
    Animator animator;
    EnemyAI ai;
    NavMeshAgent agent;
    AudioSource audioSource;
    float bodyHeight;

    Transform barRoot, barFill;
    TextMesh barText;
    Coroutine flashRoutine;

    void Start()
    {
        CurrentHealth = maxHealth;
        renderers = GetComponentsInChildren<Renderer>();
        animator = GetComponentInChildren<Animator>();
        ai = GetComponent<EnemyAI>();
        agent = GetComponent<NavMeshAgent>();
        flashBlock = new MaterialPropertyBlock();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }

        Bounds b = GetBodyBounds();
        bodyHeight = b.max.y - transform.position.y;
        if (bodyHeight <= 0.1f) bodyHeight = 1.8f;

        EnsureCollider(b);
        if (showHealthBar) BuildHealthBar();
    }

    // ---------------------------------------------------------------- damage

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitDirection)
    {
        if (IsDead) return;

        bool headshot = IsHeadshot(hitPoint);
        if (headshot) amount *= headshotMultiplier;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        Debug.Log($"{enemyName} hit for {amount:0}{(headshot ? " (HEADSHOT)" : "")}. HP: {CurrentHealth:0}/{maxHealth:0}");
        onDamaged?.Invoke(CurrentHealth, maxHealth);
        UpdateHealthBar();

        if (CurrentHealth <= 0f)
        {
            Die();
            return;
        }

        // Hit reaction
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRed());
        Knockback(hitDirection);
        PlaySound(hitSound);
        if (AnimUtil.Play(animator, hitAnimation) && ai != null) ai.PauseFor(0.4f);
        if (ai != null) ai.Alert(); // being shot makes them come after you
    }

    bool IsHeadshot(Vector3 hitPoint)
    {
        float headStart = transform.position.y + bodyHeight * (1f - headZone);
        return hitPoint.y >= headStart;
    }

    void Knockback(Vector3 direction)
    {
        if (knockback <= 0f) return;
        direction.y = 0f;
        Vector3 push = direction.normalized * knockback;
        if (agent != null && agent.enabled && agent.isOnNavMesh) agent.Move(push);
        else transform.position += push;
    }

    IEnumerator FlashRed()
    {
        foreach (Renderer r in renderers)
        {
            if (r == null || r is LineRenderer) continue;
            r.GetPropertyBlock(flashBlock);
            flashBlock.SetColor("_BaseColor", hitFlashColor); // URP
            flashBlock.SetColor("_Color", hitFlashColor);     // Built-in
            r.SetPropertyBlock(flashBlock);
        }
        yield return new WaitForSeconds(hitFlashTime);
        foreach (Renderer r in renderers)
            if (r != null) r.SetPropertyBlock(null);
    }

    // ---------------------------------------------------------------- death

    void Die()
    {
        IsDead = true;
        Debug.Log($"{enemyName} died.");

        if (ai != null) ai.OnDeath();
        if (agent != null) agent.enabled = false;
        foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;
        foreach (Renderer r in renderers) if (r != null) r.SetPropertyBlock(null);

        PlaySound(deathSound);
        if (!AnimUtil.Play(animator, deathAnimation))
            StartCoroutine(FallOver());

        if (barRoot != null) Destroy(barRoot.gameObject);

        onDeath?.Invoke();
        AnyEnemyDied?.Invoke(this);

        if (destroyDelay > 0f) Destroy(gameObject, destroyDelay);
    }

    IEnumerator FallOver()
    {
        if (animator != null) animator.enabled = false;
        Quaternion start = transform.rotation;
        Quaternion end = start * Quaternion.Euler(-90f, 0f, 0f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.6f;
            transform.rotation = Quaternion.Slerp(start, end, t * t);
            yield return null;
        }
    }

    // ---------------------------------------------------------------- health bar

    void BuildHealthBar()
    {
        barRoot = new GameObject($"{enemyName} HealthBar").transform;

        CreateQuad("Background", barRoot, new Color(0f, 0f, 0f, 1f), new Vector3(0f, 0f, 0f),
                   new Vector3(barWidth + 0.02f, 0.08f, 1f));

        barFill = new GameObject("FillPivot").transform;
        barFill.SetParent(barRoot, false);
        barFill.localPosition = new Vector3(-barWidth / 2f, 0f, -0.002f);
        CreateQuad("Fill", barFill, isBoss ? new Color(0.8f, 0.1f, 0.9f) : new Color(0.85f, 0.1f, 0.1f),
                   new Vector3(barWidth / 2f, 0f, 0f), new Vector3(barWidth, 0.06f, 1f));

        var textGo = new GameObject("HP Text");
        textGo.transform.SetParent(barRoot, false);
        textGo.transform.localPosition = new Vector3(0f, 0.1f, 0f);
        barText = textGo.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        barText.font = font;
        textGo.GetComponent<MeshRenderer>().material = font.material;
        barText.fontSize = 48;
        barText.characterSize = 0.012f;
        barText.anchor = TextAnchor.MiddleCenter;
        barText.alignment = TextAlignment.Center;
        barText.color = Color.white;

        UpdateHealthBar();
    }

    void CreateQuad(string quadName, Transform parent, Color color, Vector3 localPos, Vector3 localScale)
    {
        GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        q.name = quadName;
        Destroy(q.GetComponent<Collider>()); // bullets shouldn't hit the bar
        q.transform.SetParent(parent, false);
        q.transform.localPosition = localPos;
        q.transform.localScale = localScale;
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        var mat = new Material(shader);
        mat.color = color;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        q.GetComponent<Renderer>().material = mat;
    }

    void UpdateHealthBar()
    {
        if (barFill != null) barFill.localScale = new Vector3(HealthPercent, 1f, 1f);
        if (barText != null) barText.text = $"{enemyName}  {Mathf.CeilToInt(CurrentHealth)} / {Mathf.CeilToInt(maxHealth)}";
    }

    void LateUpdate()
    {
        if (barRoot == null) return;
        barRoot.position = transform.position + Vector3.up * (bodyHeight + barAboveHead);
        Camera cam = Camera.main;
        if (cam != null)
            barRoot.rotation = Quaternion.LookRotation(barRoot.position - cam.transform.position);
    }

    void OnDestroy()
    {
        if (barRoot != null) Destroy(barRoot.gameObject);
    }

    // ---------------------------------------------------------------- helpers

    Bounds GetBodyBounds()
    {
        Bounds b = new Bounds(transform.position + Vector3.up, Vector3.one);
        bool first = true;
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (r is LineRenderer || r is ParticleSystemRenderer) continue;
            if (first) { b = r.bounds; first = false; }
            else b.Encapsulate(r.bounds);
        }
        return b;
    }

    /// <summary>Bullets need a collider to hit. Adds one sized to the body if there isn't one.</summary>
    void EnsureCollider(Bounds b)
    {
        foreach (Collider c in GetComponentsInChildren<Collider>())
            if (!c.isTrigger) return;

        var capsule = gameObject.AddComponent<CapsuleCollider>();
        Vector3 scale = transform.lossyScale;
        capsule.center = transform.InverseTransformPoint(b.center);
        capsule.height = b.size.y / Mathf.Max(0.0001f, scale.y);
        capsule.radius = Mathf.Max(b.size.x, b.size.z) * 0.35f / Mathf.Max(0.0001f, scale.x);
        Debug.Log($"{enemyName}: added a CapsuleCollider so bullets can hit it.", this);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null) audioSource.PlayOneShot(clip);
    }
}
