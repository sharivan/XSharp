using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>The fixed partner's slash and the scripted basic pellet both
/// occupy ordinary X3 player weapon slots while the opening owns input.</summary>
internal sealed class X3IntroShot : Sprite
{
    internal const string SaberSheet = "X3.Opening.Saber";
    private EntityReference<X3IntroScene>? owner;
    private EntityReference<SnesObjectPoolController>? pool;
    private X3IntroShotControl? shot;
    private string sequence = "";
    internal ushort Address { get; private set; }
    internal X3IntroShotControl? Control => shot;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 10 + (Address - 0x10D8) / 64;
    public override byte? OriginalObjectPriority => shot?.Saber == true ? (byte)3 : (byte)2;
    public override byte? OriginalObjectPalette => (byte?)shot?.Palette;
    protected override byte? OriginalObjectQueue => 0;

    internal static void TrySpawn(X3IntroScene scene, Vector origin, bool saber)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var slots = Engine.X3WeaponPool();
        if (slots is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        X3IntroShot actor = Engine.Entities.Create<X3IntroShot>();
        SnesObjectSlot slot = default;
        Vector retained = default;
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(actor, out slot))
                throw new InvalidOperationException("The opening weapon pool changed during admission.");
            actor.pool = Engine.Entities.GetReferenceTo(slots);
            retained = new(FixedSingle.FromSubpixels((short)slots.Pool.ReadRetainedWord(actor.Index, 26)),
                FixedSingle.FromSubpixels(-(short)slots.Pool.ReadRetainedWord(actor.Index, 28)));
        }
        actor.owner = Engine.Entities.GetReferenceTo(scene);
        actor.Address = slots == null ? (ushort)0x10D8 : slot.Address;
        actor.shot = new(origin, saber, slot, retained);
        actor.SpriteSheetName = saber ? SaberSheet : "X Weapons";
        if (saber) actor.PaletteName = SaberSheet;
        actor.sequence = saber ? "Original" : Engine.PlayerBuster.Sequence("LemonShot");
        actor.Spawn();
    }

    protected override void OnCreateResources()
    {
        if (!ResourcesCreated && SpriteSheet?.GetFrameSequence(sequence) != null)
            SetAnimationNames(sequence);
        base.OnCreateResources();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Direction = DefaultDirection = shot?.Saber == true ? Direction.LEFT : Direction.RIGHT;
        Layer = 0;
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Publish();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (shot == null || owner?.Target?.Flight is not { } scene)
        {
            Kill();
            return;
        }
        // InitializeLateSpawns publishes the first cell on creation.
        // This first controller visit belongs to the following update.
        // The previous receiver saved the overlap before the carrier moved.
        // $01:8968 consumes it on the next weapon pass, even in the opening.
        var impact = shot.PendingImpact;
        shot.Advance(scene.Partner, scene.CameraX, scene.CameraY);
        if (impact is Vector contact)
            Engine.EmitX3WeaponImpact(contact, Layer, UpdateAfterCamera);
        if (!shot.Alive)
        {
            Kill();
            return;
        }
        Publish();
    }

    private void Publish()
    {
        if (shot == null) return;
        Origin = shot.Origin;
        Velocity = shot.Speed;
        Visible = shot.Visible;
        if (pool?.Target is { } slots)
        {
            // The saber initializer does not write the velocity words.
            // Retain the previous pellet's speed even after its hit.
            if (!shot.Saber)
            {
                slots.Pool.WriteRetainedWord(Index, 26, unchecked((ushort)(shot.Speed.X.RawValue >> 8)));
                slots.Pool.WriteRetainedWord(Index, 28, unchecked((ushort)(-shot.Speed.Y.RawValue >> 8)));
            }
            if (shot.HitboxAddress is ushort hitbox)
                slots.Pool.WriteRetainedWord(Index, 0x20, hitbox);
            slots.Pool.WriteRetainedByte(Index, 0x30, ContactInhibitor(shot));
        }
        if (SpriteSheet?.GetFrameSequence(sequence) != null)
        {
            SetCurrentAnimationByName(sequence, shot.Saber ? shot.Pose - 7 : 0);
            Animating = false;
        }
    }

    private static byte ContactInhibitor(X3IntroShotControl current) => current.Routine switch
    {
        8 => 1,
        10 => 10,
        _ => current.HitboxAddress.HasValue ? (byte)0 : (byte)16
    };

    internal bool TryHit(X3IntroScene scene, Vector carrier)
    {
        if (owner?.Target != scene || shot?.TryHit(carrier) != true) return false;
        pool?.Target?.Pool.WriteRetainedByte(Index, 0x30, 1);
        return true;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
