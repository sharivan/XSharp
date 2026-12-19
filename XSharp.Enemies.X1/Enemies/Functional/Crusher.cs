using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Engine.Timing;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 body0F with its separately damageable hostile-pool09 head.
/// The shared source-derived model retains their signals and independent lifetimes.</summary>
public sealed class Crusher : OriginalAnimatedEnemy, IX1HighwayController, IEntitySnapshotListener
{
    public override byte? OriginalObjectPalette => PaletteName == "flashingPalette" ? (byte)0 : (byte)5;

    void IEntitySnapshotListener.OnSnapshotRestored()
    {
        // Snapshot members are stored by value. The head can outlive its
        // carrier, so its copy is authoritative for the linked assembly.
        if (headReference?.Target is { Motion: { } shared })
            Motion = shared;
        if (Motion != null)
            OriginalAnimation = Motion.BodyAnimation;
    }

    // Number of OBJ entries at the start of each assembly in sheet $20.
    internal static int Parts(int image)
    {
        ReadOnlySpan<byte> counts = [12, 9, 8, 9, 16, 13, 12, 13, 16, 13, 12, 13, 2, 2, 2, 7, 2, 1, 1, 1, 1, 1, 4, 4, 7, 8, 9];
        return (uint)image < counts.Length ? counts[image] : 0;
    }

    void IX1HighwayController.Measure(ref X1HighwayMainWork work, int x)
    {
        work.Carrier(Motion.Patrolling);
        if (ControllerAge >= 2 && Visible && InX1Viewport())
            work.Submit(Parts(Motion.BodyAnimation.Frame), x);
    }

    public static EnemyDefinition Data { get; } = new(typeof(Crusher), new(EnemyMotion.Wave, Health: 4, Damage: 4), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    internal CrusherMotion Motion { get; private set; } = null!;
    /// <summary>Use source map replacements only in revision-matched imported X1 levels.</summary>
    public bool UseOriginalTerrainPatches { get; set; } = true;
    private byte terrainBelow, terrainSide;
    private EntityReference<CrusherHead> headReference;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<CrusherHead>();
        Engine.PrecacheEntityAssets<CrusherChain>();
        Engine.PrecacheEntityAssets<CrusherBurst>();
        Engine.PrecacheEntityAssets<CrusherDebris>();
        Engine.PrecacheEntityAssets<SmallHealthRecover>();
        Engine.PrecacheEntityAssets<BigHealthRecover>();
        Engine.PrecacheEntityAssets<SmallAmmoRecover>();
        Engine.PrecacheEntityAssets<BigAmmoRecover>();
        Engine.PrecacheEntityAssets<LifeUp>();
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
    }
    protected override void InitializeOriginalControl()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        // $82:969D reserves both slots but does not call $82:80B4.
        if (SpawnOnCameraColumn)
            Visible = false;
        terrainBelow = terrainSide = 0;
        bool right = (Subtype & 64) != 0;
        headReference = null;
        // $82:96AF calls $84:A1D5. Each other occupied type $0F record
        // contributes two, including pending births. The heads use another pool.
        if (SpawnOnCameraColumn && HasTwoOtherBodies())
        {
            Motion = new(Origin, right);
            OriginalAnimation = Motion.BodyAnimation;
            Motion.Despawn();
            RetireForProximity();
            return;
        }
        var pool = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8).Pool : null;
        if (pool?.HasFree == false || Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
        {
            Motion = new(Origin, right);
            OriginalAnimation = Motion.BodyAnimation;
            Motion.Despawn();
            return;
        }
        headReference = Engine.Entities.Create<CrusherHead>();
        var head = headReference.Target;
        Vector? headSlot = null;
        if (pool != null && pool.TryAllocate(head.Index, out var slot))
        {
            head.Reserved = true;
            headSlot = slot.ApplyFractions(Origin);
        }
        Motion = new(Origin, right, headSlot);
        if (head.Reserved)
            Motion.RestoreHeadVelocity(unchecked((short)pool.ReadRetainedWord(head.Index, 26)),
                unchecked((short)pool.ReadRetainedWord(head.Index, 28)));
        OriginalAnimation = Motion.BodyAnimation;
        head.Motion = Motion;
        head.NativeCarrier = SpawnOnCameraColumn;
        head.UseOriginalTerrainPatches = UseOriginalTerrainPatches;
        head.Origin = Motion.HeadOrigin;
        head.Spawn();
    }
    private bool HasTwoOtherBodies()
    {
        int others = 0;
        foreach (var entity in Engine.Entities)
            if (entity is Crusher body && body != this && !body.MarkedToRemove &&
                (body.Alive || body.Spawning) && ++others == 2)
                return true;
        return false;
    }

    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnContactDamage(Player player)
    {
        if (!SpawnOnCameraColumn || Visible && InX1Viewport())
            base.OnContactDamage(player);
    }

    protected override void ThinkOriginalControl()
    {
        // $82:969D only creates the two records. $82:9773 sets up patrol
        // on the next dispatch, and $82:97A0 first moves on the one after.
        if (ControllerAge == 1 && SpawnOnCameraColumn && Motion.BodyAlive)
            return;
        if (Motion.Retiring)
        {
            Motion.Despawn();
            RetireForProximity();
            return;
        }
        if (KillOnOffscreen && Engine.Camera is { } camera)
            Motion.CheckViewport(camera.Left.Floor(), camera.Top.Floor(), camera.Width.Floor(), camera.Height.Floor());
        if (!Motion.BodyAlive)
        {
            Kill();
            return;
        }
        Motion.AdvanceBody(Resolve, CrusherServices.Tile,
            (p, row) => CrusherServices.Explode(this, p, row), CrusherBurst.Emit, ((Engine.Player?.X1LogicPhase ?? Engine.FrameCounter) & 1) != 0);
        // The head pool runs first. Refresh the attached pose after the
        // carrier copies its integer coordinates on patrol and wind-up.
        if (headReference?.Target is { Alive: true, MarkedToRemove: false } head)
            head.Origin = Motion.HeadOrigin;
        Origin = Motion.BodyOrigin;
        Direction = Motion.Facing;
        Velocity = (FixedSingle.FromSubpixels(Motion.BodyHorizontal), FixedSingle.FromSubpixels(-Motion.BodyUpward));
        // $82:9733 submits after motion, before the weapon sweep. Even
        // $82:9928 returns here once with the final body image intact.
        if (SpawnOnCameraColumn)
            Visible = !Motion.Retiring && InX1Viewport();
        if (!Motion.BodyAlive)
        {
            // $82:9928 emits the explosion but leaves the slot in routine
            // 4 until $82:9937 dispatches on the following tick.
            ContactDamage = 0;
            if (!SpawnOnCameraColumn)
            {
                Visible = false;
                Kill();
            }
        }
        else if (OwnsWeaponCollisionPass && Visible)
            CheckOriginalWeapons();
    }
    private X1TerrainResult Resolve(CrusherTerrainQuery q)
    {
        return CrusherServices.Resolve(q, ref terrainBelow, ref terrainSide, Motion.Facing == Direction.RIGHT);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return CrusherServices.WeaponDamage(attacker, damage);
    }

    protected override Box GetHitbox()
    {
        return new(-15, -21, 30, 26);
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        Motion.BodyHit((byte) System.Math.Clamp(Health.Ceil(), 0, 127));
        if (Health <= 0)
            ContactDamage = 0;
        base.OnTakeDamagePost(attacker, damage);
    }
    protected override bool OnBreak()
    {
        return false;
    }

    protected override void OnDeath()
    {
        if (Motion?.BodyAlive == true)
            Motion.Despawn();
        base.OnDeath();
    }
}

internal static class CrusherServices
{
    internal static byte Tile(Vector p)
    {
        return (byte) (BaseEngine.Engine.World.ForegroundLayout.GetMapFrom(p + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
    }

    internal static X1TerrainResult Resolve(CrusherTerrainQuery q, ref byte below, ref byte side, bool mirrored)
    {
        var r = X1EnemyTerrain.Resolve(q.Moved, unchecked((ushort) q.Previous.X.Floor()), unchecked((ushort) q.Previous.Y.Floor()),
            q.Upward, 64, q.Airborne, mirrored, q.Head ? new(0, 8, 8, 8, 4) : new(0, -8, 15, 13, 0),
            p => Tile(new Vector(p.X, p.Y)), below, side);
        below = r.Below;
        side = r.Side;
        return r;
    }
    internal static FixedSingle WeaponDamage(Sprite attacker, FixedSingle fallback)
    {
        return attacker is INativeWeaponAttack
        { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } native
        ? Crusher.Data.Art.OriginalAnimation.Read(0x86EF7D + native.NativeWeaponIndex, true) : fallback;
    }

    internal static void Explode(XSharp.Engine.Entities.Enemies.Enemy source, Vector origin, int drop)
    {
        var engine = BaseEngine.Engine;
        bool played = engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.EnemyExplosion, OriginalGame.X1, "Crusher part explosion", source.GetType().FullName);
        if (!played)
            engine.PlaySound(2, "Enemy Die (1)");
        if (engine.Entities.Count < Consts.MAX_ENTITIES - 1)
            engine.SpawnExplosion(origin, ExplosionEffectSound.NONE);
        if (drop != 0)
            AmenhopperRuntime.Drop(origin, (byte) drop);
    }
}
