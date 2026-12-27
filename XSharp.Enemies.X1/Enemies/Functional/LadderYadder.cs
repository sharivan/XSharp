using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA87:A9DF: native ladder motion, collision and animation branches.</summary>
public sealed class LadderYadder : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(LadderYadder),
        new(EnemyMotion.Extend, Health: 3, Damage: 2), nativeAnimation: true)
    { PlacementParameters = (_, origin) => new { Origin = origin } };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public X1LadderYadderControl OriginalControl { get; } = new();
    public override bool InitializeInCurrentUpdate => true;
    protected override bool UseX1StandardBusterDamage => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors &&
        Engine.CurrentGame == OriginalGame.X1 && Engine.Player?.Physics is StrictMegaManXPhysicsProfile;
    private long initializedFrame;
    private int age;
    public override int ControllerAge => age;

    [Precache]
    internal static void Precache() => EnemyDefinition.Precache(Data);

    protected override void OnCreate()
    {
        base.OnCreate(); SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn(); age = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn(); initializedFrame = Engine.FrameCounter;
        OriginalControl.Initialize(Origin); Sync(OriginalControl.Right);
    }

    protected override void UpdateController()
    {
        age++;
        if (KillOnOffscreen && OriginalControl.OutsideCamera(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
                Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor()))
        { Kill(); return; }
        // 87:AA16 reads facing from the previous attributes before phase dispatch.
        bool right = OriginalControl.Right;
        bool active = Engine.FrameCounter != initializedFrame;
        if (active)
            OriginalControl.Advance(ReadTerrain);
        Sync(right);
        // $87:AA22..AA31 checks the weapon against the moved body only
        // when the new animation flags permit it. Initialization returns early.
        if (active && OwnsWeaponCollisionPass && OriginalControl.Interactive)
            CheckOriginalWeapons();
    }

    private void Sync(bool right)
    {
        Origin = OriginalControl.Origin; Velocity = OriginalControl.Velocity;
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        ContactDamage = OriginalControl.Interactive ? 2 : 0;
        HitResponse = OriginalControl.Interactive ? XSharp.Engine.Entities.Enemies.HitResponse.ACCEPT : XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
        Visible = OriginalControl.VisibleInCamera(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor());
        SetCurrentAnimationByName("Original", OriginalControl.Animation.Frame);
        Animating = false; UpdatePartition();
    }

    protected override Box GetHitbox() => OriginalControl.Hitbox;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        => OriginalControl.Interactive && base.OnTakeDamage(attacker, ref damage);
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
        => damage > 0 && attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } hit
            ? X1LadderYadderData.Read(0x86EFD7 + hit.NativeWeaponIndex, true) : base.GetWeaponDamage(attacker, damage);
    protected override void DropItems() { } // Body calls explosion helper, not the pickup helper.
    private static byte ReadTerrain(ushort x, ushort y) => (byte)(Engine.World.ForegroundLayout
        .GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
}
