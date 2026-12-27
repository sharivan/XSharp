using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA87:A45F: horizontal firefly, cosmetic trails and source window geometry.</summary>
public sealed class Hotarion : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Hotarion),
        new(EnemyMotion.Fly, Health: 2, Damage: 2), nativeAnimation: true)
    { PlacementParameters = (_, origin) => new { Origin = origin } };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool UseX1StandardBusterDamage => true;
    public int ConcurrentLimit { get; set; } = 2;
    /// <summary>Scale the power plant's fixed-color subtraction outside the
    /// light windows. The native setting uses the full current subtraction.</summary>
    public byte ShadowOpacity { get; set; } = 255;
    public X1HotarionControl OriginalControl { get; } = new();
    [XSharp.Serialization.NamedSnapshotOnly]
    private EntityReference<HotarionLightMask>? lightMask;
    private long initializedFrame;
    private int previousCameraY;
    private bool finishingDeath, explosionRequested;
    private int age;
    public override int ControllerAge => age;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<HotarionTrail>(); Engine.PrecacheEntityAssets<HotarionLightMask>();
    }
    protected override void OnCreate()
    {
        base.OnCreate(); SpawnFacedToPlayer = false; SetAnimationNames("Idle", "Move", "Attack", "Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn(); age = 0; finishingDeath = explosionRequested = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false; Animating = false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn(); initializedFrame = Engine.FrameCounter;
        if (ConcurrentLimit > 0 && Engine.Entities.OfType<Hotarion>().Count(e => e != this && e.Alive && !e.MarkedToRemove) >= ConcurrentLimit)
        { Kill(); return; }
        previousCameraY = Engine.Camera.Top.Floor(); OriginalControl.Prepare(Origin);
        Advance(); Sync();
    }
    protected override void UpdateController()
    {
        age++;
        if (Engine.FrameCounter != initializedFrame) Advance();
        if (!OriginalControl.Alive)
        {
            if (explosionRequested) { finishingDeath = true; Break(); } else Kill();
            return;
        }
        Sync();
    }
    private HotarionLightMask? ResolveLightMask()
    {
        if (lightMask?.Target is { MarkedToRemove: false } current && (current.Alive || current.Spawning))
            return current;
        // An old save has no binding. Removal and slot reuse also expire a handle.
        lightMask = Engine.Entities.OfType<HotarionLightMask>()
            .FirstOrDefault(e => (e.Alive || e.Spawning) && !e.MarkedToRemove);
        if (lightMask is null && Engine.Entities.TryCreate<HotarionLightMask>(out lightMask))
            lightMask.Target.Spawn();
        return lightMask?.Target;
    }
    private void Advance()
    {
        int cy = Engine.Camera.Top.Floor();
        var step = OriginalControl.Advance(ResolveLightMask()?.GetScratch(),
            Engine.Player?.Origin.X.Floor() ?? Origin.X.Floor(),
            Engine.Camera.Left.Floor(), cy, cy - previousCameraY, KillOnOffscreen,
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor());
        previousCameraY = cy;
        if (step.LampSound) PlayLampSound();
        if (step.RepeatLampSound) PlayLampSound();
        if (step.Trail && Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is { } slot)
        {
            HotarionTrail trail = Engine.Entities.Create<HotarionTrail>(new
            { Origin = OriginalControl.TrailOrigin, NativeSlot = slot, Facing = OriginalControl.Right ? Direction.RIGHT : Direction.LEFT });
            trail.Spawn();
        }
    }
    private void PlayLampSound() => Engine.PlayNativeSound(OriginalGame.X1, 0x33,
        "Hotarion light entry", GetType().FullName, deduplicate: false);

    private void Sync()
    {
        Origin = OriginalControl.Origin; Velocity = OriginalControl.Velocity;
        Direction = OriginalControl.Right ? Direction.RIGHT : Direction.LEFT;
        // $87:A4B7 clears HP on the first offscreen closing update. The
        // light mask keeps running, with no lethal-hit effects or drop.
        if (OriginalControl.Closing && Health != 0)
            InitializeHealth(0);
        ContactDamage = OriginalControl.Closing ? 0 : 2;
        Visible = !OriginalControl.Closing && OriginalControl.VisibleInCamera(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor());
        SetCurrentAnimationByName("Original", OriginalControl.Animation.Frame); Animating = false; UpdatePartition();
    }
    protected override Box GetHitbox() => OriginalControl.Hitbox;
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
        => damage > 0 && attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } hit
            ? X1HotarionData.Read(0x86EF7D + hit.NativeWeaponIndex, true) : base.GetWeaponDamage(attacker, damage);
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        => !OriginalControl.Closing && base.OnTakeDamage(attacker, ref damage);
    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    { base.OnDamaged(attacker, damage); if (Health == 0) BeginDestruction(); }
    private void BeginDestruction()
    {
        if (explosionRequested) return;
        explosionRequested = true; ContactDamage = 0; OriginalControl.BeginCollapse();
        base.OnExplode(); AmenhopperRuntime.Drop(Origin, 1);
    }
    protected override bool OnBreak()
    {
        if (finishingDeath) return base.OnBreak();
        BeginDestruction(); return false;
    }
    protected override void OnExplode() { }
    protected override void DropItems() { }
    protected override void OnDeath() { lightMask = null; OriginalControl.Retire(); base.OnDeath(); }
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
}
