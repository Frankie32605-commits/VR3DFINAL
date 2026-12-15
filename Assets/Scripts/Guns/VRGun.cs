using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// VR gun for the XR Interaction Toolkit (3.x).
/// Put this on a gun that has an XRGrabInteractable. Pull the trigger while holding it to fire.
/// Fires a raycast from the FirePoint, damages anything that can take damage (enemies, boss),
/// pushes rigidbodies, plays sound / muzzle flash / tracer, and buzzes the controller.
/// Reload: the gun reloads on its own after the last shot, or point it straight down while held.
/// </summary>
[RequireComponent(typeof(XRGrabInteractable))]
public class VRGun : MonoBehaviour
{
    [Header("Shooting")]
    [Tooltip("Where bullets come out. If empty, looks for a child named \"FirePoint\".")]
    public Transform firePoint;
    public float damage = 25f;
    public float range = 100f;
    [Tooltip("Seconds between shots.")]
    public float fireCooldown = 0.35f;
    [Tooltip("Push applied to physics objects that get hit.")]
    public float hitForce = 8f;
    [Tooltip("What the bullet can hit. Leave as Everything unless the ray hits the player.")]
    public LayerMask hitLayers = ~0;

    [Header("Ammo")]
    public int maxAmmo = 6;
    public float reloadTime = 1.5f;
    [Tooltip("Reload automatically when the gun runs out.")]
    public bool autoReload = true;
    [Tooltip("Reload when the barrel points down while held (like flicking the cylinder).")]
    public bool reloadByPointingDown = true;

    [Header("Effects (all optional)")]
    public AudioSource audioSource;
    public AudioClip shootSound;
    public AudioClip emptySound;
    public AudioClip reloadSound;
    public ParticleSystem muzzleFlash;
    [Tooltip("Spawned at the hit point, e.g. a dust puff. Destroyed after 2 seconds.")]
    public GameObject impactEffect;
    [Tooltip("Draws a quick line for each shot so you can see where it went.")]
    public bool showTracer = true;
    public float tracerTime = 0.05f;

    [Header("Feel")]
    [Range(0f, 1f)] public float hapticStrength = 0.7f;
    public float hapticDuration = 0.1f;
    [Tooltip("How far the gun kicks back in your hand (degrees).")]
    public float recoilAngle = 8f;

    public int CurrentAmmo { get; private set; }
    public bool IsReloading { get; private set; }

    XRGrabInteractable grab;
    IXRSelectInteractor holder;
    float nextFireTime;
    LineRenderer tracer;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        CurrentAmmo = maxAmmo;

        if (firePoint == null)
        {
            Transform found = FindChild(transform, "FirePoint");
            firePoint = found != null ? found : transform;
            if (found == null)
                Debug.LogWarning($"{name}: no FirePoint child found, shooting from the gun's origin. " +
                                 "Add an empty child at the barrel tip named FirePoint (blue arrow pointing out of the barrel).", this);
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 1f; // 3D sound
            }
        }

        if (showTracer) tracer = TracerUtil.Create(transform, new Color(1f, 0.85f, 0.4f));
    }

    void OnEnable()
    {
        grab.activated.AddListener(OnTriggerPulled);
        grab.selectEntered.AddListener(OnGrabbed);
        grab.selectExited.AddListener(OnReleased);
    }

    void OnDisable()
    {
        grab.activated.RemoveListener(OnTriggerPulled);
        grab.selectEntered.RemoveListener(OnGrabbed);
        grab.selectExited.RemoveListener(OnReleased);
    }

    void Update()
    {
        // Point the barrel at the floor while holding it to reload.
        if (reloadByPointingDown && holder != null && !IsReloading && CurrentAmmo < maxAmmo)
        {
            if (Vector3.Dot(firePoint.forward, Vector3.down) > 0.9f)
                StartCoroutine(Reload());
        }
    }

    void OnGrabbed(SelectEnterEventArgs args) => holder = args.interactorObject;
    void OnReleased(SelectExitEventArgs args) => holder = null;

    void OnTriggerPulled(ActivateEventArgs args)
    {
        Shoot(args.interactorObject as XRBaseInputInteractor);
    }

    /// <summary>Fire once. Can also be called from other scripts or a UnityEvent.</summary>
    public void Shoot(XRBaseInputInteractor hand = null)
    {
        if (IsReloading || Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireCooldown;

        if (CurrentAmmo <= 0)
        {
            PlaySound(emptySound);
            if (autoReload) StartCoroutine(Reload());
            return;
        }

        CurrentAmmo--;

        Vector3 origin = firePoint.position;
        Vector3 direction = firePoint.forward;
        Vector3 end = origin + direction * range;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, range, hitLayers, QueryTriggerInteraction.Ignore))
        {
            end = hit.point;

            // Enemies, the boss, or anything else that can take damage.
            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
            if (target != null) target.TakeDamage(damage, hit.point, direction);

            if (hit.rigidbody != null && !hit.rigidbody.isKinematic)
                hit.rigidbody.AddForceAtPosition(direction * hitForce, hit.point, ForceMode.Impulse);

            if (impactEffect != null)
            {
                GameObject fx = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(fx, 2f);
            }
        }

        PlaySound(shootSound);
        if (muzzleFlash != null) muzzleFlash.Play();
        if (tracer != null) StartCoroutine(TracerUtil.Flash(tracer, origin, end, tracerTime));
        if (hand != null) hand.SendHapticImpulse(hapticStrength, hapticDuration);
        if (recoilAngle > 0f) StartCoroutine(Recoil());

        if (CurrentAmmo <= 0 && autoReload) StartCoroutine(Reload());
    }

    public IEnumerator Reload()
    {
        if (IsReloading) yield break;
        IsReloading = true;
        PlaySound(reloadSound);
        yield return new WaitForSeconds(reloadTime);
        CurrentAmmo = maxAmmo;
        IsReloading = false;
    }

    IEnumerator Recoil()
    {
        // Kick the model up, then settle back. Only the visual child moves,
        // so the grab attach point isn't disturbed.
        Transform model = transform.childCount > 0 ? transform.GetChild(0) : null;
        if (model == null || model == firePoint) yield break;

        Quaternion start = model.localRotation;
        Quaternion kicked = start * Quaternion.Euler(-recoilAngle, 0f, 0f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.12f;
            model.localRotation = Quaternion.Slerp(kicked, start, t);
            yield return null;
        }
        model.localRotation = start;
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null) audioSource.PlayOneShot(clip);
    }

    static Transform FindChild(Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName) return child;
            Transform deeper = FindChild(child, childName);
            if (deeper != null) return deeper;
        }
        return null;
    }

    void OnDrawGizmosSelected()
    {
        Transform fp = firePoint != null ? firePoint : FindChild(transform, "FirePoint");
        if (fp == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawRay(fp.position, fp.forward * 2f);
    }
}

/// <summary>Shared bullet-trail line used by the player's gun and enemy cowboys.</summary>
public static class TracerUtil
{
    public static LineRenderer Create(Transform parent, Color color)
    {
        var go = new GameObject("Tracer");
        go.transform.SetParent(parent, false);
        var line = go.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.useWorldSpace = true;
        line.startWidth = 0.01f;
        line.endWidth = 0.005f;
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        line.material = new Material(shader);
        line.material.color = color;
        if (line.material.HasProperty("_BaseColor")) line.material.SetColor("_BaseColor", color);
        line.enabled = false;
        return line;
    }

    public static IEnumerator Flash(LineRenderer line, Vector3 from, Vector3 to, float time)
    {
        line.SetPosition(0, from);
        line.SetPosition(1, to);
        line.enabled = true;
        yield return new WaitForSeconds(time);
        if (line != null) line.enabled = false;
    }
}
