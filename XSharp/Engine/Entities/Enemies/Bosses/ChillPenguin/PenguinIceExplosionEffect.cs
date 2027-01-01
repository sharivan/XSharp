using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;

public class PenguinIceExplosionEffect : SpriteEffect, IX1GravityPoolEffect
{
    [Precache]
    new internal static void Precache() => Engine.CallPrecacheAction<ChillPenguin>();

    public Vector InitialVelocity { get; internal set; }
    [field: NamedSnapshotOnly] public int NativeSlot { get; internal set; } = -1;
    [field: NamedSnapshotOnly] internal int Subtype { get; set; }
    [field: NamedSnapshotOnly] internal bool LaterInSweep { get; set; }
    [NamedSnapshotOnly] private EntityReference<ChillPenguin> owner;
    [NamedSnapshotOnly] private long initializedFrame;

    internal ChillPenguin Owner
    {
        get => owner;
        set => owner = Engine.Entities.GetReferenceTo(value);
    }

    public override bool UpdateAfterCamera => NativeSlot >= 0;
    public override bool InitializeInCurrentUpdate => NativeSlot >= 0 && LaterInSweep;
    protected override bool AutomaticallyRetireOffscreen => NativeSlot < 0 && base.AutomaticallyRetireOffscreen;
    public override byte? OriginalObjectPalette => NativeSlot >= 0 ? (byte)5 : base.OriginalObjectPalette;
    public byte StoredGravity => 0x40;

    public PenguinIceExplosionEffect()
    {
        SpriteSheetName = "ChillPenguin";
        SetAnimationNames("IceFragment");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithSolidSprites = false;
        CheckCollisionWithWorld = false;
        HasGravity = KillOnOffscreen = NativeSlot < 0;
        Velocity = InitialVelocity;
        if (NativeSlot < 0) return;

        // $81:BE71 installs sheet $67 sequence $0B without moving or
        // advancing its one cell. Only later visits run $81:BEFB.
        X1ObjectSlotResources.InitializePenguinIce(this, shard: true);
        initializedFrame = Engine.FrameCounter;
        Animating = false;
        Visible = InX1Viewport();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (NativeSlot < 0 || Engine.Paused) return;
        if (Owner == null || Owner.Health <= 0)
        {
            Kill();
            return;
        }
        if (initializedFrame == Engine.FrameCounter) return;
        Velocity += (0, FixedSingle.FromSubpixels(StoredGravity));
        PlaceWithoutCollision(Origin + Velocity);
        Visible = InX1Viewport();
        if (!Visible) Kill();
    }

    protected override void DoPhysics()
    {
        if (NativeSlot < 0) base.DoPhysics();
    }
}
