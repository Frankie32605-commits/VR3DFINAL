using UnityEngine;

/// <summary>
/// Anything that can be shot or hit: enemies, the boss, the player.
/// </summary>
public interface IDamageable
{
    void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitDirection);
}

/// <summary>Small helper for playing animation states by name, if the model has them.</summary>
public static class AnimUtil
{
    public static bool Play(Animator animator, string stateName, float fade = 0.15f)
    {
        if (animator == null || animator.runtimeAnimatorController == null || string.IsNullOrEmpty(stateName))
            return false;
        int hash = Animator.StringToHash(stateName);
        if (!animator.HasState(0, hash)) return false;
        animator.CrossFadeInFixedTime(hash, fade, 0);
        return true;
    }
}
