using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Stage $0A. The two completion masks belong to the room,
/// independent of the slot holding each terrain controller.</summary>
public abstract class DopplerTerrain : Enemy, IX3WeaponTarget
{
    internal sealed class Room : Entity
    {
        internal byte CompletedStrips;
        internal bool WallsClosed;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    private protected static Room StateForRoom()
    {
        foreach (var state in Engine.Entities.OfType<Room>())
            if (!state.MarkedToRemove) return state;
        var room = Engine.Entities.Create<Room>().Target;
        room.CheckTouchingEntities = false;
        room.Spawn();
        return room;
    }

    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    bool IX3WeaponTarget.ActiveForTargeting => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Visible = Animating = CheckTouchingEntities = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
    }

    protected static void Patch(Vector first, int columns, System.ReadOnlySpan<ushort> maps)
    {
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 10) return;
        var layout = Engine.World.ForegroundLayout;
        for (int i = 0; i < maps.Length; i++)
        {
            var point = first + (16 * (i % columns), 16 * (i / columns)) + Consts.WORLD_OFFSET;
            if (layout.GetSceneFrom(point) != null)
                layout.SetMapLocal(point, Engine.ResolveLevelMap("ForegroundTilemap", maps[i]));
        }
    }

    protected void WriteWall(bool moving, bool left)
    {
        var point = PixelOrigin - (0, 56);
        if (moving)
            Patch(point, 1, [0x80, 0x90, 0xA0, 0xB0, 0x81, 0x91, 0xA1, 0xB1]);
        else if (left)
            Patch(point, 1, [0x85, 0x95, 0xA5, 0xB5, 0x84, 0x94, 0xA4, 0xB4]);
        else
            Patch(point, 1, [0x82, 0x92, 0xA2, 0xB2, 0x83, 0x93, 0xA3, 0xB3]);
    }
}

/// <summary>$07:F885. Each of the eight traps lowers its own spike edge.</summary>
public sealed class DopplerSpikeStrip : DopplerTerrain
{
    private enum Phase { Start, Wait, Lower, Release }
    private Phase phase;
    private int timer, groups, distance;
    public byte Subtype { get; set; }
    private bool Narrow => Subtype >= 4;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        phase = Phase.Start;
    }

    private int ActivationDistance()
    {
        // $07:F8D5 writes just the low byte of +$3B. The compare is 16-bit.
        int low = Narrow ? 50 : 64;
        if (CameraEventSlotAddress != 0)
        {
            foreach (var record in Engine.Entities.OfType<SnesObjectPoolController>())
                if (record.StartAddress == 0x0D18 && record.SlotSize == 64 && record.Capacity == 15 &&
                    record.Pool.TryGetOwnedSlot(Index, out var slot) && slot.Address == CameraEventSlotAddress)
                    return low | record.Pool.ReadRetainedByte(Index, 0x3C) << 8;
        }
        return low;
    }

    protected override void OnThink()
    {
        base.OnThink();
        switch (phase)
        {
            case Phase.Start:
                phase = (StateForRoom().CompletedStrips & (1 << Subtype)) == 0 ? Phase.Wait : Phase.Release;
                distance = ActivationDistance();
                break;
            case Phase.Wait:
                if (Engine.Player is not { } player ||
                    unchecked((short)(Origin.X.Floor() - player.Origin.X.Floor() - distance)) >= 0) return;
                System.ReadOnlySpan<byte> lengths = [3, 3, 4, 3, 4, 5, 4, 3];
                groups = lengths[Subtype];
                timer = 8;
                phase = Phase.Lower;
                break;
            case Phase.Lower:
                if (groups == 0)
                {
                    StateForRoom().CompletedStrips |= (byte)(1 << Subtype);
                    phase = Phase.Release;
                    return;
                }
                Engine.BeginX3ImpactShake(true, 16);
                if (--timer != 0) return;
                if (Narrow)
                    Patch(PixelOrigin - (16, 16), 3, [0x1A, 0x28, 0x1B, 0xDC, 0xAE, 0xDF, 0x38, 0x38, 0x38]);
                else
                    Patch(PixelOrigin - (24, 16), 4,
                        [0xCC, 0xCD, 0xCE, 0xCF, 0xDC, 0xDD, 0xDE, 0xDF, 0x38, 0x38, 0x38, 0x38]);
                Origin += (0, 16);
                groups--;
                timer = 8;
                break;
            case Phase.Release:
                Unplace();
                Kill();
                break;
        }
    }
}

/// <summary>$3C:B52A. Rebuild five end caps before clearing the intervening corridor.</summary>
public sealed class DopplerWallReset : DopplerTerrain
{
    private enum Phase { Start, Edges, Interior, Release }
    private Phase phase;
    private int column;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        phase = Phase.Start;
    }

    protected override void OnThink()
    {
        base.OnThink();
        switch (phase)
        {
            case Phase.Start:
                phase = Engine.Player is { } player && unchecked((short)(player.Origin.X.Floor() - 0x930)) < 0 &&
                    StateForRoom().WallsClosed ? Phase.Edges : Phase.Release;
                column = 0;
                break;
            case Phase.Edges:
                if (column < 5)
                {
                    bool left = (column & 1) != 0;
                    MoveToColumn(left ? 0x9C8 : 0x938, column++);
                    WriteWall(false, left);
                    return;
                }
                phase = Phase.Interior;
                column = 0;
                break;
            case Phase.Interior:
                if (column < 40)
                {
                    MoveToColumn(0x948 + 16 * (column % 8), column / 8);
                    Patch(PixelOrigin - (0, 56), 1, [0, 0, 0, 0, 0, 0, 0, 0]);
                    column++;
                    return;
                }
                StateForRoom().WallsClosed = false;
                phase = Phase.Release;
                break;
            case Phase.Release:
                Kill();
                break;
        }
    }

    private void MoveToColumn(int x, int row) =>
        Origin = Origin - PixelOrigin + (x, 0x6BF - 128 * row);
}

/// <summary>$05:BBE6. Successive alternating walls share the room's closure bit.</summary>
public sealed class DopplerWall : DopplerTerrain, IPlayerSolidContactSource
{
    private enum Phase { Start, Wait, Move, Finish, Release }
    private Phase phase;
    private bool left;
    private int generation, startX, lastX, countdown;
    private PlayerSolidContact contact;

    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 7;
    protected override byte? OriginalObjectQueue => 6;
    protected override Box GetHitbox() => new(-8, -64, 16, 128);
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        player == Engine.Player ? contact : default;

    [Precache]
    internal static void Precache() =>
        Engine.PrecacheObjectBank("Objects/X3/DopplerWall.bin", [nameof(DopplerWall)], 24, 1, 0, 0, 128, 1, 16,
            typeof(DopplerWall).Assembly);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = nameof(DopplerWall);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        Layer = 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        SetCurrentAnimationByName("Original", 0);
        contact = default;
        phase = Phase.Start;
    }

    protected override void OnThink()
    {
        base.OnThink();
        contact = default;
        if (phase == Phase.Release)
        {
            Kill();
            return;
        }

        var room = StateForRoom();
        if (phase == Phase.Start)
        {
            if (room.WallsClosed)
            {
                phase = Phase.Release;
                return;
            }
            startX = lastX = Origin.X.Floor();
            Direction = left ? Direction.LEFT : Direction.RIGHT;
            Velocity = (left ? -FixedSingle.HALF : FixedSingle.HALF, 0);
            phase = Phase.Wait;
            return;
        }

        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        switch (phase)
        {
            case Phase.Wait:
                if (generation == 0 && (Engine.Player is not { } player ||
                    unchecked((short)(player.Origin.Y.Floor() - Origin.Y.Floor() - 64)) >= 0)) return;
                countdown = 60;
                phase = Phase.Move;
                break;
            case Phase.Move:
                if (room.WallsClosed && Engine.Player is { } pilot &&
                    unchecked((short)(pilot.Origin.Y.Floor() - 0x6AF)) >= 0)
                {
                    phase = Phase.Release;
                    return;
                }
                if (generation != 4 && countdown > 0 && --countdown == 0)
                    RequestNextWall();
                Advance();
                break;
            case Phase.Finish:
                if (generation == 0) room.WallsClosed = true;
                WriteWall(false, left);
                phase = Phase.Release;
                break;
        }
    }

    private void RequestNextWall()
    {
        Vector next = (startX + (left ? -144 : 144), Origin.Y.Floor() - 128);
        if (!CameraEventSpawner.TryCreateX3Enemy(next, out DopplerWall wall)) return;
        wall.left = !left;
        wall.generation = generation + 1;
        wall.Spawn();
    }

    private void Advance()
    {
        int x = Origin.X.Floor();
        if (System.Math.Abs(x - startX) == 128)
        {
            phase = Phase.Finish;
            return;
        }
        if (x == startX || System.Math.Abs(x - lastX) >= 16)
        {
            WriteWall(true, left);
            lastX = x;
        }

        Origin += Velocity;
        ResolvePlayer(Origin.X.Floor() - x);
    }

    // $04:DD5A resolves vertical penetration first when at least eight
    // pixels overlap horizontally. $04:BFAE uses the opposite order.
    private void ResolvePlayer(int movement)
    {
        if (Engine.Player is not { Alive: true, Dying: false, IsCaptured: false, NoClip: false,
            CheckCollisionWithSolidSprites: true, MountedVehicle: null, PlayerSpawning: false, MarkedToRemove: false } player ||
            player.Health <= 0) return;

        var wall = new X3CapsuleCollisionControl.Rectangle((short)(left ? 54 : -54), 0, 64, 68);
        var hit = X3EnemyContact.Intersect(this, wall, player, player.Hitbox);
        var blocked = Direction.NONE;
        bool rider = false;
        if (hit.Touching)
        {
            if (hit.DepthX >= 8)
            {
                rider = hit.SignedY < 0;
                blocked = rider ? Direction.DOWN : Direction.UP;
                int push = rider ? 1 - System.Math.Min((int)hit.DepthY, 5) : hit.DepthY < 6 ? hit.DepthY : 0;
                player.Origin += (0, push);
            }
            // The five-pixel exclusion uses the corrected feet, before carry.
            int feet = unchecked((sbyte)(player.Hitbox.Bottom.Floor() - Origin.Y.Floor() + 68));
            if (System.Math.Abs(feet) >= 5)
            {
                int push = System.Math.Min((int)hit.DepthX, 5) - 1;
                player.Origin += (hit.SignedX < 0 ? -push : push, 0);
                // In the back half of a left-moving wall X is still $09D8
                // at $04:DE1A, so its low nibble contributes bit three.
                blocked |= !left ? Direction.LEFT : hit.SignedX < 0 ? Direction.RIGHT : Direction.UP;
            }
        }

        if (player.OnLadder && (blocked & Direction.BOTH_HORIZONTAL) != 0 || player.HadOpposingWallContacts)
            Hurt(player, 0x7F);

        var side = X3EnemyContact.Intersect(this, wall, player, player.Hitbox);
        contact = new(blocked, !side.Touching ? Direction.NONE :
            side.SignedX < 0 ? Direction.RIGHT : Direction.LEFT);
        if (rider) player.Origin += (movement, 0);
    }
}
