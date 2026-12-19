using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

// $82:8E72. Both projectiles share the owner's sheet and the $1428 pool.
internal sealed class BeeBladerShot : Enemy
{
    private EntityReference<BeeBlader> owner;
    private bool missile;
    private int age, impact, turn;
    private byte angle;
    private int horizontal, upward;

    internal static void Fire(BeeBlader ship, Vector position, bool missile)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            return;
        var slots = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8) : null;
        if (slots?.Pool.HasFree == false)
            return;
        BeeBladerShot shot = Engine.Entities.Create<BeeBladerShot>();
        shot.owner = Engine.Entities.GetReferenceTo(ship);
        shot.missile = missile;
        shot.Origin = position;
        shot.Spawn();
        if (slots != null)
        {
            if (slots.TryReserveUntilDeath(shot, out var slot))
                shot.Origin = slot.ApplyFractions(position);
            else
                shot.Kill();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = BeeBlader.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = false;
        Invincible = !missile;
        HitResponse = missile ? HitResponse.ACCEPT : HitResponse.IGNORE;
        ContactDamage = missile ? 2 : 1;
        if (!missile && BeeBlader.UsesX1Timing)
            CheckTouchingEntities = false;
        Health = 1;
        impact = age = turn = 0;
        angle = 24;
        horizontal = -512;
        upward = 0;
        SetCurrentAnimationByName("Original", missile ? 2 : 13);
    }

    protected override Box GetHitbox() => missile ? new(-7, -3, 14, 6) : new(-1, -9, 10, 10);
    protected override void DoPhysics() { }

    // Rev 1 $82:8E8C initializes without moving. $82:8F01 moves, checks
    // contact ($84:9B03), then resolves the terrain ($84:91BE).
    internal static X1TerrainResult AdvanceRound(Vector origin, bool initialize, Action<Vector>? checkPlayer,
        Func<X1TerrainSample, byte> terrain)
    {
        if (initialize)
            return new(origin, 0, 0, 0, 255, 0);
        int sx = X1JammingerData.Horizontal(20) * 8;
        int sy = X1JammingerData.Upward(20) * 8;
        var moved = origin + new Vector(FixedSingle.FromSubpixels(sx), FixedSingle.FromSubpixels(-sy));
        checkPlayer?.Invoke(moved);
        return X1EnemyTerrain.Resolve(moved, (ushort)origin.X.Floor(), (ushort)origin.Y.Floor(),
            (short)sy, 0, 255, false, new(4, -4, 5, 5, 0), terrain);
    }

    private void CheckRoundContact(Vector moved)
    {
        Origin = moved;
        if (Engine.Player is { Alive: true, MarkedToRemove: false, NoClip: false } player &&
            X2BusterControl.Intersects(Hitbox, player.Hitbox))
            Hurt(player, ContactDamage);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (missile)
        {
            if (owner?.Target is not { Alive: true } ship || ship.Health <= 0 || Engine.Player == null)
            {
                Break();
                return;
            }
            if (++age <= 12)
                horizontal -= 32;
            else if (turn != 0 && age % 6 == 0 && age <= 48)
            {
                angle = (byte)((angle + turn) & 31);
                horizontal = X1JammingerData.Horizontal(angle) * 2;
                upward = X1JammingerData.Upward(angle) * 2;
                int step = (age - 12) / 6;
                if (step >= 2)
                    SetCurrentAnimationByName("Original", turn > 0 ? step >= 5 ? 4 : 3 : step >= 4 ? 16 : 15);
            }
            Origin += (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
            if (age == 12)
            {
                var target = Engine.Player.Origin;
                var direction = NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
                    (ushort)target.X.Floor(), (ushort)target.Y.Floor());
                turn = direction == 24 ? 0 : ((direction - 8) & 31) < 16 ? -1 : 1;
            }
        }
        else if (impact == 0)
        {
            bool native = BeeBlader.UsesX1Timing;
            var result = AdvanceRound(Origin, native && FrameCounter == 0, native ? CheckRoundContact : null,
                p => (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0));
            Origin = result.Origin;
            if (result.Contact != 0)
            {
                ContactDamage = 0;
                impact = 1;
                SetCurrentAnimationByName("Original", 5);
            }
        }
        else if (++impact >= 8)
            Kill();
        else
            SetCurrentAnimationByName("Original", impact is 4 or 5 ? 7 : 6);
        if (age > 240 || Origin.X < Engine.Camera.Left - 32 || Origin.Y > Engine.Camera.Bottom + 32 ||
            Origin.Y < Engine.Camera.Top - 32)
            Kill();
    }
}
