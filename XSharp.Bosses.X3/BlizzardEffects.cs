using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Small effect $2B. Its first dispatch consumes two random draws only after admission.</summary>
public sealed class BlizzardFragment : Sprite
{
    public BlizzardFragmentControl Control { get; private set; } = new();
    private int slot, variant;
    internal int SlotIndex => slot;
    private bool right, initialized;

    [Precache]
    internal static void Precache() { } // The body prepares the shared atlas.

    internal static void Burst(Vector origin, bool right)
    {
        // Reconstruct occupied slots from live references, including deferred spawns.
        // No static counter survives level switches or needs its own save record.
        ulong used = BlizzardMovementEffect.OccupiedSlots();

        int slot = 0;
        for (int i = 0; i < BlizzardFragmentControl.Count; i++)
        {
            while (slot < BlizzardFragmentControl.SlotCount && (used & (1UL << slot)) != 0)
                slot++;
            if (slot == BlizzardFragmentControl.SlotCount || Engine.Entities.Count >= Consts.MAX_ENTITIES)
                break;

            BlizzardFragment fragment = Engine.Entities.Create<BlizzardFragment>();
            if (fragment == null) break;
            fragment.Origin = origin.RoundToFloor();
            fragment.right = right;
            fragment.slot = slot++;
            fragment.variant = BlizzardFragmentControl.VariantAt(i);
            fragment.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = BlizzardBuffaloAtlas.Sheet;
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("Fragment");
        InitialAnimationName = "Fragment";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        initialized = false;
    }

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (!initialized)
        {
            Control.Initialize(Origin, variant, right, slot, NextByte);
            initialized = true;
        }
        else
            Control.Advance(Engine.Camera.LeftTop);

        if (!Control.Active)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        CurrentAnimation.CurrentFrame = Control.Frame;
        Visible = Control.Visible;
    }

    private static byte NextByte() => (byte)Engine.RNG.NextValue();
}

/// <summary>Effect $1C/04 holds X independently of the beam's ordinary retraction.</summary>
public sealed class BlizzardFreeze : Sprite
{
    public BlizzardBeamFreezeControl Control { get; private set; } = new();
    private EntityReference<BlizzardBuffalo> owner;
    private EntityReference<Player> target;

    [Precache]
    internal static void Precache() { }

    internal static bool Eligible(Player player, Entity source) =>
        player != null && player.CanBeCapturedBy(source) && !player.IsDamageImmune &&
        !player.TakingDamage && !player.Freezed;

    internal static void TryStart(BlizzardBuffalo body, Player player)
    {
        if (!Eligible(player, body) || body.FreezeRequested) return;
        // $08:A02F claims the per-encounter latch before allocating the effect.
        body.FreezeRequested = true;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        BlizzardFreeze freeze = Engine.Entities.Create<BlizzardFreeze>();
        if (freeze == null) return;
        freeze.owner = Engine.Entities.GetReferenceTo(body);
        freeze.target = Engine.Entities.GetReferenceTo(player);
        freeze.Origin = player.Origin;
        freeze.Spawn();
    }

    internal static void Interrupt(BlizzardBuffalo body)
    {
        foreach (var effect in Engine.Entities.OfType<BlizzardFreeze>().ToArray())
            if (effect.owner?.Target == body) effect.Kill();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = BlizzardBuffaloAtlas.Sheet;
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("Freeze");
        InitialAnimationName = "Freeze";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        var player = target?.Target;
        // $01:D082 requests $04:D1CA after the player pass. The ice wait
        // needs a live owner and continues gravity until the floor probe.
        if (!BlizzardProjectile.Fighting(owner?.Target) || !Eligible(player, this))
        {
            Kill();
            return;
        }
        player.BeginIceWait(this);
        if (!player.EncounterHeld)
        {
            Kill();
            return;
        }
        Control.Initialize(player.Origin);
    }

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        var player = target?.Target;
        if (!BlizzardProjectile.Fighting(owner?.Target) || player == null || player != Engine.Player ||
            player.GodMode || player.NoClip)
        {
            Kill();
            return;
        }

        bool alive = player.Alive && !player.MarkedToRemove && !player.Dying && player.Health > 0;
        bool holding = player.IsEncounterHeldBy(this) && !player.TakingDamage && !player.IsCaptured;
        bool pressed = (player.Keys & ~player.LastKeys) != 0;
        Control.Advance(player.IceAttachmentOrigin(this), holding, alive, pressed);
        PlaceWithoutCollision(Control.Origin);
        if (Control.Release)
        {
            player.EndEncounterHold(this);
            BlizzardFragment.Burst(Control.Origin, player.Direction == Direction.RIGHT);
            BlizzardProjectile.PlayCue(Control.Sound);
        }
        if (!Control.Alive)
        {
            Kill();
            return;
        }
        CurrentAnimation.CurrentFrame = Control.Frame;
        Visible = true;
    }

    protected override void OnDeath()
    {
        // EndEncounterHold checks the owner. A later capture or cutscene keeps its lock.
        if (owner?.Target is { } body) body.FreezeRequested = false;
        target?.Target?.EndEncounterHold(this);
        base.OnDeath();
    }
}
