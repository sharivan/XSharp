using System.IO;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Neon Tiger event $27. $39:9225 controls the head and a shared 288-entry trail.</summary>
public sealed class WormSeeker : WormSeekerPart, IX3RoomDoorLock, IPlayerControlSource,
    IStageMusicEffect, IX3RoomDefeatSource
{
    internal enum Phase { Door, Delay, Loading, Winding, Rising, Diving, Defeat }
    internal Phase Action { get; private set; }
    internal int PathIndex { get; private set; }
    internal int Turn { get; private set; }
    internal int Writer { get; private set; }
    internal int Flash { get; private set; }
    internal bool LowerPath { get; private set; }
    internal int DefeatVisit => defeatTick - 1;
    internal const int Entries = 288;

    private int timer, left, top, defeatTick, nextBurst;
    private bool repeat, attemptedLink, ownsRoom;
    private byte[] trailX = new byte[Entries], trailY = new byte[Entries];
    private X3RoomDefeat defeat = new();
    private X3PlayerWaitControl wait;
    private EntityReference<Player> waitingPlayer;

    bool IX3RoomDoorLock.BlocksRoomDoor => ownsRoom;
    int? IX3RoomDefeatSource.DefeatPaletteTick => X3RoomDefeat.PaletteTick(defeatTick);
    float IStageMusicEffect.StageMusicGain => defeat.MusicGain;
    void IStageMusicEffect.AdvanceAudioFrame() => defeat.AdvanceAudioFrame();
    public bool ControlsPlayer(Player player) => defeat.ControlsPlayer(player) ||
        wait?.Active == true && waitingPlayer?.Target == player &&
        player is { Alive: true, Dying: false, IsCaptured: false, CrossingBossDoor: false };
    public PlayerControlFrame AdvancePlayerControl(Player player) => defeat.ControlsPlayer(player)
        ? defeat.AdvancePlayerControl(player) : wait.AdvancePlayer(player);

    protected override ReadOnlySpan<byte> Responses => X3EnemyDamageData.Receiver21;
    protected override byte? OriginalObjectQueue => 4;
    protected override Box GetHitbox() => new(-12, -15, 24, 30);

    private const int Vertical = 2 * 384, Turns = Vertical + 123, Links = Turns + 64, Poses = Links + 39;
    private static readonly byte[] Motion = LoadMotion();

    private static byte[] LoadMotion()
    {
        using var stream = typeof(WormSeeker).Assembly.GetManifestResourceStream("Objects/X3/WormSeekerMotion.bin");
        if (stream?.Length != Poses + 18)
            throw new InvalidDataException("Missing or invalid Worm Seeker motion tables.");
        var result = new byte[Poses + 18];
        stream.ReadExactly(result);
        return result;
    }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheTransferredObjectGroup(typeof(WormSeeker).Assembly, nameof(WormSeeker),
            "Objects/X3/WormSeeker.bin", 21, 18);
        Engine.PrecacheEntityAssets<WormSeekerLink>();
        Engine.PrecacheEntityAssets<WormSeekerShot>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Action = Phase.Door;
        timer = PathIndex = Writer = Flash = Turn = defeatTick = 0;
        repeat = LowerPath = attemptedLink = ownsRoom = false;
        nextBurst = 1;
        Direction = Direction.LEFT;
        Array.Clear(trailX);
        Array.Clear(trailY);
    }

    protected override void OnDeath()
    {
        ownsRoom = false;
        waitingPlayer?.Target?.ReleaseSceneInput(this);
        waitingPlayer = null;
        wait?.Cancel();
        wait = null;
        defeat.Release(this);
        base.OnDeath();
    }

    protected override void OnThink()
    {
        base.OnThink();
        switch (Action)
        {
            case Phase.Door:
                if (Engine.ObjectTile != 1 || Engine.Player is { CrossingBossDoor: true }) return;
                Respawnable = false;
                ownsRoom = true;
                if (Engine.Player is { } player && player.TryLockSceneInput(this))
                {
                    waitingPlayer = Engine.Entities.GetReferenceTo(player);
                    wait = new();
                }
                timer = 60;
                Action = Phase.Delay;
                return;
            case Phase.Delay:
                if (--timer != 0) return;
                var set = Engine.CurrentResourceState with { ObjectTile = 3 };
                if (Engine.CurrentLevelPackage?.AvailableResourceStates.Contains(set) == true)
                    Engine.ObjectTile = 3;
                // $39:926B waits for $0040 to clear. The stage 08 set 03
                // transfer occupies 19 more updates after the load request.
                timer = 20;
                Action = Phase.Loading;
                return;
            case Phase.Loading:
                if (--timer != 0) return;
                var corner = Engine.Camera.LeftTop.RoundToFloor();
                left = corner.X.Floor();
                top = corner.Y.Floor();
                Origin = corner + (224, 16) + (Origin - PixelOrigin);
                Show(1);
                waitingPlayer?.Target?.ReleaseSceneInput(this);
                wait?.RequestRelease();
                Action = Phase.Winding;
                return;
            case Phase.Defeat:
                AdvanceDefeat();
                return;
        }

        byte clock = Engine.Player?.X3LogicCounter ?? unchecked((byte)Engine.FrameCounter);
        Flashing = Flash > 0 && --Flash > 0 && (clock & 2) == 0;
        Show(Pose);
        if (Action == Phase.Winding) Wind();
        else Traverse();
        SubmitBody(damaging: true);
    }

    // $39:957E advances the phase every other visit. The trail receives
    // both copies and the turn script is tested on both visits.
    private void Wind()
    {
        if (!repeat) PathIndex = (PathIndex + 1) % 384;
        repeat = !repeat;
        int x = Motion[PathIndex];
        int y = (Motion[384 + PathIndex] + (LowerPath ? 176 : 0)) & 255;
        Record(x, y, !LowerPath && y >= 128 ? y - 256 : y);
        if (!LowerPath && !repeat && PathIndex is 51 or 239) FirePair();
        if (!attemptedLink && PathIndex == 8)
        {
            attemptedLink = true;
            SpawnLink(1);
        }
        int phase = Turns + 2 * Turn;
        if (PathIndex == (Motion[phase] | Motion[phase + 1] << 8))
        {
            Direction = Motion[Turns + 32 + Turn] == 0 ? Direction.LEFT : Direction.RIGHT;
            Show(Motion[Poses + Motion[Turns + 48 + Turn]]);
            Turn = (Turn + 1) & 15;
        }

        if (!LowerPath && PathIndex is 0 or 192 && (Engine.RNG.NextValue() & 0x300) != 0)
        {
            PathIndex = 3;
            Action = Phase.Diving;
        }
        else if (LowerPath && PathIndex is 96 or 288 && (Engine.RNG.NextValue() & 0x100) != 0)
        {
            Turn = (Engine.RNG.NextValue() & 1) != 0 ? 4 : 12;
            PathIndex = 122;
            Action = Phase.Rising;
        }
    }

    private void Traverse()
    {
        PathIndex += LowerPath ? -1 : 1;
        int x = PixelOrigin.X.Floor() - left;
        int y = Motion[Vertical + PathIndex];
        Record(x, y, y);
        if (PathIndex == 48) FirePair();
        if (Action == Phase.Rising && PathIndex == 6)
        {
            PathIndex = Turn == 12 ? 289 : 97;
            LowerPath = false;
            Action = Phase.Winding;
        }
        else if (Action == Phase.Diving && PathIndex == 120)
        {
            // The last vertical sample is already in the circular buffer.
            Origin += (0, top + 192 - PixelOrigin.Y.Floor());
            LowerPath = true;
            PathIndex = x == 224 ? 0 : 192;
            Turn = x == 224 ? 0 : 8;
            Action = Phase.Winding;
        }
    }

    private void Record(int x, int y, int visibleY)
    {
        trailX[Writer] = (byte)x;
        trailY[Writer] = (byte)y;
        Writer = (Writer + 1) % Entries;
        Origin = new Vector(left + x, top + visibleY) + (Origin - PixelOrigin);
    }

    internal Vector ReadTrail(int reader)
    {
        int y = trailY[reader];
        if (!LowerPath && Action == Phase.Winding && y >= 128) y -= 256;
        return new(left + trailX[reader], top + y);
    }

    internal static int LinkImage(int ordinal, int band)
    {
        int row = ordinal switch { 1 => 26, 5 => 13, _ => 0 };
        return Motion[Poses + Motion[Links + row + band - 2]];
    }

    internal void SpawnLink(int ordinal)
    {
        if (!CameraEventSpawner.TryCreateX3Enemy<WormSeekerLink>(ReadTrail(0), out var link)) return;
        link.Head = Engine.Entities.GetReferenceTo(this);
        link.Ordinal = ordinal;
        link.Layer = Layer;
        link.Spawn();
    }

    private void FirePair()
    {
        for (int slot = 0; slot < 2; slot++)
        {
            if (!X3ProjectileSlots.TryCreate<WormSeekerShot>(PixelOrigin, out var shot)) continue;
            shot.Head = Engine.Entities.GetReferenceTo(this);
            shot.Second = slot == 1;
            shot.Layer = Layer;
            shot.Spawn();
        }
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage <= 0) return;
        if (Health > 0)
        {
            Flash = 96;
            Flashing = true;
            Show(Pose);
            PlayNativeSound(0x21, "Worm Seeker hit");
            return;
        }
        SetContacts(false);
        Flashing = false;
        Flash = 0;
        Action = Phase.Defeat;
        defeatTick = 1;
        Show(Pose);
    }

    protected override bool OnBreak() => defeatTick <= 0 && base.OnBreak();

    private void AdvanceDefeat()
    {
        defeat.Update(this, defeatTick);
        EmitX3RoomDefeatSmoke(X3RoomDefeat.Schedule, defeatTick, driftRight: true);
        var state = X3RoomDefeat.Advance(ref defeatTick, ref nextBurst, out int radius);
        if (radius > 0) EmitX3RoomDestructionBurst(1 - radius, 2 * radius - 1);
        if (state == X3RoomDefeat.Step.Hide)
        {
            Visible = false;
            PlayNativeSound(0x29, "Room defeat");
        }
        if (state != X3RoomDefeat.Step.Done) return;
        X3WeaponDrops.Roll(Engine, Origin, 1);
        ownsRoom = false;
        defeat.Release(this, 0x1C);
        Unplace();
        Break();
    }
}
