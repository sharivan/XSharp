using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 room events and their linked enemies. Linked actors share
/// the enemy pool and never re-enter the camera event scan.</summary>
internal abstract class X2RoomEnemy : Enemy, IX2PlacedEnemy
{
    private SnesObjectSlot slot;
    private bool placed, reserved;
    protected abstract string Sheet { get; }
    protected static X2ActorDispatcher Dispatcher => X2EnemyFactories.EnsureDispatcher(Engine);
    public override int ControllerPriority => slot.Address == 0 ? 0 : 100 + (slot.Address - 0x0D18) / 64;
    public ushort PlacementX { get; private set; }
    public ushort PlacementY { get; private set; }
    Sprite IX2PlacedEnemy.Actor => this;
    bool IX2PlacedEnemy.UsesNativeStreaming => placed;

    void IX2PlacedEnemy.AssignNativeSlot(SnesObjectSlot assigned) => Assign(assigned);

    private void Assign(SnesObjectSlot assigned)
    {
        reserved = true;
        slot = assigned;
        if (assigned.Address != 0) Origin = assigned.ApplyFractions(Origin);
    }

    protected void ReserveLinked()
    {
        if (!Dispatcher.AllocateLinkedEnemy(this, out var assigned))
            throw new InvalidOperationException("The checked X2 enemy slot became unavailable.");
        Assign(assigned);
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(reserved && name == nameof(Origin)) && base.RestorePropertyOnSpawn(name);

    public override void Place(bool respawnable = false, Direction spawnOnlyOnDirection = Direction.BOTH)
    {
        placed = true;
        PlacementX = (ushort)Origin.X.Floor();
        PlacementY = (ushort)Origin.Y.Floor();
        base.Place(respawnable, spawnOnlyOnDirection);
        SpawnOnNear = X2ActorDispatcher.SharesCameraScan(Engine);
    }

    protected override bool HasProximityPlacement => placed || base.HasProximityPlacement;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        if (string.IsNullOrEmpty(Sheet) || Engine.GetSpriteSheetByName(Sheet)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        Visible = Animating = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Velocity = Vector.NULL_VECTOR;
    }

    // $08:D79A terminates at the first eligible overlap, even on
    // reflection. A numbered shot outranks an unnumbered one.
    protected Weapon? FirstX2Weapon() => FirstX2Weapon(this);

    internal static Weapon? FirstX2Weapon(Enemy target)
    {
        if (Engine.Player == null) return null;
        Weapon? selected = null;
        int first = int.MaxValue;
        foreach (var shot in Engine.Entities.OfType<Weapon>())
        {
            if (!shot.Alive || shot.MarkedToRemove || shot.Shooter != Engine.Player ||
                shot is not INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } ||
                !shot.CanHit(target)) continue;
            int order = ushort.MaxValue;
            if (SnesObjectPoolController.HasX2PlayerWeaponSlot(shot) &&
                SnesObjectPoolController.X2PlayerWeapons(Engine).Pool.TryGetOwnedSlot(shot.Index, out var slot))
                order = slot.Address;
            if (order >= first) continue;
            first = order;
            selected = shot;
        }
        return selected;
    }

    protected void ShowPose(int frame)
    {
        if (CurrentAnimation != null) SetCurrentAnimationByName("Original", frame);
        Animating = false;
        Visible = Engine.Camera is { } camera && X2ActorCulling.IsInsideDrawWindow(
            PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(), camera.Left.Floor(), camera.Top.Floor());
    }

    protected override void OnDeath()
    {
        if (reserved) Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault()?.ReleaseEnemySlot(this);
        reserved = false;
        slot = default;
        base.OnDeath();
    }

    protected override void DropItems() { }
    protected override void DoPhysics() { }
}
