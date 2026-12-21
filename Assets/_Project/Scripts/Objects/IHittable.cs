using UnityEngine;

public enum AttackSource { Melee, PlayerPin, EnemyPin }

public interface IHittable
{
    bool BlocksPin { get; }
    void OnHit(AttackSource source);
}

public static class PinContact
{
    public static bool TryGetSource(Collider2D other, out AttackSource source)
    {
        source = default;
        Rigidbody2D body = other.attachedRigidbody;
        if (body == null) return false;

        if (body.TryGetComponent<PlayerProjectile>(out _)) { source = AttackSource.PlayerPin; return true; }
        if (body.TryGetComponent<Projectile>(out _)) { source = AttackSource.EnemyPin; return true; }
        return false;
    }
}
