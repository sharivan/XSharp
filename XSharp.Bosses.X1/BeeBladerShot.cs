using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

// $82:8E72. Both projectiles share the owner's sheet and the $1428 pool.
internal sealed class BeeBladerShot : Enemy, IMovieActorState
{
    object IMovieActorState.DescribeMovieActor() => new { missile, phase = RoundPhase };

    public override byte? OriginalObjectPalette => 4;

    // Rev 1 $82:8EB3 scales both $86:EE87 direction words by eight.
    private static readonly int RoundHorizontal = X1JammingerData.Horizontal(20) * 8;
    private static readonly int RoundUpward = X1JammingerData.Upward(20) * 8;
    private EntityReference<BeeBlader> owner;
    private bool missile;
    private int age, impact, turn;
    private byte angle;
    private int horizontal, upward;

    internal byte? RoundPhase => missile ? null : (byte)(Spawning ? 0 : impact == 0 ? 2 : 4);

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
            {
                // $82:B9E0 writes only the integer muzzle coordinates.
                // The child becomes drawable and gets one HP on dispatch.
                shot.Visible = false;
                shot.Origin = slot.ApplyFractions(position);
                shot.InitializeHealth(slots.Pool.ReadRetainedByte(shot.Index, 0x27) & 127);
                if (!missile && BeeBlader.UsesX1Timing)
                    shot.Velocity = RoundVelocity(slots.Pool, shot.Index, initialize: false);
            }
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

    protected override int GetSpawnPriority(System.Collections.Generic.IReadOnlyList<Sprite> sprites)
    {
        // The $1428 rounds cover the hull but are behind the $1228 shots
        // and $1928 impacts, including pellets spawned before this burst.
        if (BeeBlader.UsesX1Timing)
            for (int i = 0; i < sprites.Count; i++)
                if (sprites[i] is X1FullCharge or BusterLemon or X1LemonImpact)
                    return i;
        return base.GetSpawnPriority(sprites);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        PaletteName = BeeBlader.BodyPalette;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = false;
        Invincible = !missile;
        HitResponse = missile ? HitResponse.ACCEPT : HitResponse.IGNORE;
        ContactDamage = missile ? 2 : 1;
        var pool = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8).Pool : null;
        if (pool != null && pool.TryGetOwnedSlot(Index, out _))
            pool.WriteRetainedByte(Index, 0x27, 1);
        if (!missile && BeeBlader.UsesX1Timing)
        {
            CheckTouchingEntities = false;
            Velocity = RoundVelocity(pool, Index, initialize: true);
        }
        Health = 1;
        impact = age = turn = 0;
        angle = 24;
        horizontal = -512;
        upward = 0;
        SetCurrentAnimationByName("Original", missile ? 2 : 13);
    }

    protected override Box GetHitbox() => missile ? new(-7, -3, 14, 6) : new(-1, -9, 10, 10);
    protected override void DoPhysics() { }

    // $82:B9E0 sets only the integer muzzle coordinates. The speed words are
    // replaced at initialization and retained through impact and $82:83A3.
    internal static Vector RoundVelocity(ContentObjectSlotPool? pool, int index, bool initialize)
    {
        if (pool != null && pool.TryGetOwnedSlot(index, out _))
        {
            if (!initialize)
                return new(FixedSingle.FromSubpixels(unchecked((short)pool.ReadRetainedWord(index, 0x1A))),
                    FixedSingle.FromSubpixels(-unchecked((short)pool.ReadRetainedWord(index, 0x1C))));
            pool.WriteRetainedWord(index, 0x1A, unchecked((ushort)RoundHorizontal));
            pool.WriteRetainedWord(index, 0x1C, unchecked((ushort)RoundUpward));
        }
        return initialize
            ? new Vector(FixedSingle.FromSubpixels(RoundHorizontal), FixedSingle.FromSubpixels(-RoundUpward))
            : Vector.NULL_VECTOR;
    }

    // Rev 1 $82:8E8C initializes without moving. $82:8F01 moves, checks
    // contact ($84:9B03), then resolves the terrain ($84:91BE).
    internal static X1TerrainResult AdvanceRound(Vector origin, bool initialize, Action<Vector>? checkPlayer,
        Func<X1TerrainSample, byte> terrain)
    {
        if (initialize)
            return new(origin, 0, 0, 0, 255, 0);
        var moved = origin + new Vector(FixedSingle.FromSubpixels(RoundHorizontal), FixedSingle.FromSubpixels(-RoundUpward));
        checkPlayer?.Invoke(moved);
        return X1EnemyTerrain.Resolve(moved, (ushort)origin.X.Floor(), (ushort)origin.Y.Floor(),
            (short)RoundUpward, 0, 255, false, new(4, -4, 5, 5, 0), terrain);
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
