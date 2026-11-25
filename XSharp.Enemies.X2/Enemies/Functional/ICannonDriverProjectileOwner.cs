namespace XSharp.Enemies.X2;

/// <summary>Native projectile cleanup decrements the shared owner's live count once.</summary>
internal interface ICannonDriverProjectileOwner
{
    void ReleaseProjectile(byte id);
}
