using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 projectile $22/00. Initialization captures X without moving him.</summary>
[XSharp.Serialization.Serializable]
public sealed class GravityBeetleCarryControl
{
    public const int ImpactDamage = 6;

    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public Vector PlayerAnchor { get; private set; }
    public bool HitCeiling { get; private set; }

    // $13:F87C takes the player's integer position. $08:A607 initializes upward speed.
    public GravityBeetleCarryControl(Vector origin)
    {
        Origin = origin;
        PlayerAnchor = origin.RoundToFloor();
        Velocity = (0, -6);
    }

    public void Advance(Func<int, int, CollisionData> materialAt)
    {
        if (HitCeiling) return;

        // $08:A66A calls $02:D6F8 first. The player receives the proposed integer
        // words before $04:C0F7 corrects only the carrier's position.
        Velocity += (0, FixedSingle.FromSubpixels(16));
        var proposed = Origin + Velocity;
        PlayerAnchor = proposed.RoundToFloor();
        var contact = GravityBeetleTerrain.ResolveCarry(proposed, Velocity, materialAt);
        Origin = contact.Position;
        HitCeiling = contact.Ceiling;
    }
}

public sealed partial class GravityBeetleProjectile : Enemy
{
    private EntityReference<Player>? carriedPlayer;
    public GravityBeetleCarryControl? Carry { get; private set; }

    private bool CarryOwnerAlive => Owner is { Alive: true, MarkedToRemove: false, Exploding: false };

    // TryCapture requires a live owner. Invoke after base.OnPostSpawn().
    private void OnCarrySpawn()
    {
        var player = Engine.Player;
        if (!CarryOwnerAlive || player is null || player.MarkedToRemove || !player.TryCapture(this))
        {
            Kill();
            return;
        }

        carriedPlayer = Engine.Entities.GetReferenceTo(player);
        Carry = new(Origin);
        Velocity = Carry.Velocity;
    }

    private void AdvanceCarry()
    {
        var player = carriedPlayer?.Target;
        if (!CarryOwnerAlive || player == null || player != Engine.Player || Carry == null)
        {
            ReleaseCarry();
            Kill();
            return;
        }

        bool held = AdvanceCapturedPlayer(this, player, Carry, MaterialAt);
        PlaceWithoutCollision(Carry.Origin);
        Velocity = Carry.Velocity;
        if (held) return;
        ReleaseCarry();
        // $08:A688 selects retirement after resolving the impact in this dispatch.
        if (Carry.HitCeiling) KillOnNextFrame();
        else Kill();
    }

    /// <summary>One owner-checked carry step. Returns true only while the player is held.</summary>
    public static bool AdvanceCapturedPlayer(Sprite carrier, Player player, GravityBeetleCarryControl motion,
        Func<int, int, CollisionData> materialAt)
    {
        if (!carrier.Alive || carrier.MarkedToRemove || player.CaptureOwner != carrier ||
            !player.Alive || player.Dying || player.MarkedToRemove || player.Health <= 0 ||
            player.NoClip || player.GodMode || player.Camouflaged || motion.HitCeiling)
        {
            player.ReleaseCapture(carrier);
            return false;
        }

        motion.Advance(materialAt);
        var fraction = player.Origin - player.Origin.RoundToFloor();
        if (!player.SetCapturedPose(carrier, motion.PlayerAnchor + fraction, hidden: false, allowWeapons: false))
            return false;
        if (!motion.HitCeiling) return true;

        // $04:D0C0 then $04:CD6A. The accepted strike bypasses temporary contact
        // immunity. Never clear the player's protection or debit the hit twice.
        if (player.Invincible || player.TakingDamage)
        {
            bool damaged = player.DamageCaptured(carrier, GravityBeetleCarryControl.ImpactDamage);
            player.ReleaseCapture(carrier, Vector.NULL_VECTOR);
            if (damaged && !player.Dying && player.Health > 0)
                player.DoHurtAnimation();
        }
        else if (player.ReleaseCapture(carrier, Vector.NULL_VECTOR))
            carrier.Hurt(player, GravityBeetleCarryControl.ImpactDamage);

        return false;
    }

    private void ReleaseCarry()
    {
        carriedPlayer?.Target?.ReleaseCapture(this);
        carriedPlayer = null;
    }
}
