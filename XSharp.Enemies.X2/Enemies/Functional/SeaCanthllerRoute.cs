using XSharp.Math.Fixed;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>The body route and encounter timing from X2 USA bank 07 and the stage 03 command stream.</summary>
[Serializable]
internal sealed class SeaCanthllerRoute
{
    private enum Operation
    {
        Waypoint, MoveGate, Skip, Branch, Jump, Park
    }
    private enum Phase
    {
        Traveling, Sinking, RestoringGate, Finished, FinalGate
    }
    private enum StepPhase
    {
        Prepare, Active, FinishAction
    }
    private readonly record struct Command(int Next, Operation Operation, int First = 0, int Second = 0);
    internal readonly record struct GateMove(int Selector, int X, int Y);
    internal readonly record struct AmmoDrop(Vector Origin, bool Large);
    internal enum PlayerRequest { None, Wait, Release }
    internal readonly record struct Update(byte Sound = 0, GateMove? Gate = null, Vector? Trail = null,
        IReadOnlyList<AmmoDrop>? Drops = null, PlayerRequest Player = PlayerRequest.None,
        bool SignalHunter = false);

    // $06:CB7D. Offsets are kept as source addresses relative to the table,
    // because the original branches and the speed/teardown gates use the cursor.
    private static readonly Dictionary<int, Command> Commands = new()
    {
        [0x00] = new(0x05, Operation.Waypoint, 192, 1200),
        [0x05] = new(0x08, Operation.MoveGate, 0, 7),
        [0x08] = new(0x0D, Operation.Waypoint, 576, 1152),
        [0x0D] = new(0, Operation.Branch, 0x12, 0x33),
        [0x12] = new(0x17, Operation.Waypoint, 768, 1088),
        [0x17] = new(0x1C, Operation.Waypoint, 832, 1024),
        [0x1C] = new(0x21, Operation.Waypoint, 896, 1024),
        [0x21] = new(0x26, Operation.Waypoint, 960, 1088),
        [0x26] = new(0x2B, Operation.Waypoint, 1008, 1152),
        [0x2B] = new(0x30, Operation.Waypoint, 1008, 1296),
        [0x30] = new(0x3D, Operation.Jump),
        [0x33] = new(0x38, Operation.Waypoint, 752, 1216),
        [0x38] = new(0x3D, Operation.Waypoint, 1008, 1296),
        [0x3D] = new(0x40, Operation.MoveGate, 1, 13),
        [0x40] = new(0x45, Operation.Waypoint, 1072, 1456),
        [0x45] = new(0x48, Operation.Skip),
        [0x48] = new(0, Operation.Branch, 0x4D, 0x55),
        [0x4D] = new(0x52, Operation.Waypoint, 1440, 1728),
        [0x52] = new(0x5F, Operation.Jump),
        [0x55] = new(0x5A, Operation.Waypoint, 1328, 1824),
        [0x5A] = new(0x5F, Operation.Waypoint, 1440, 1720),
        [0x5F] = new(0x62, Operation.Skip),
        [0x62] = new(0x67, Operation.Waypoint, 1584, 1696),
        [0x67] = new(0x6A, Operation.Skip),
        [0x6A] = new(0x6F, Operation.Waypoint, 1856, 1584),
        [0x6F] = new(0, Operation.Branch, 0x74, 0x86),
        [0x74] = new(0x79, Operation.Waypoint, 1920, 1536),
        [0x79] = new(0x7E, Operation.Waypoint, 2048, 1504),
        [0x7E] = new(0x83, Operation.Waypoint, 2176, 1536),
        [0x83] = new(0x95, Operation.Jump),
        [0x86] = new(0x8B, Operation.Waypoint, 1952, 1600),
        [0x8B] = new(0x90, Operation.Waypoint, 2048, 1568),
        [0x90] = new(0x95, Operation.Waypoint, 2112, 1600),
        [0x95] = new(0x9A, Operation.Waypoint, 2432, 1648),
        [0x9A] = new(0, Operation.Branch, 0xA4, 0x9F),
        [0x9F] = new(0xA4, Operation.Waypoint, 2496, 1696),
        [0xA4] = new(0xA9, Operation.Waypoint, 2816, 1504),
        [0xA9] = new(0, Operation.Branch, 0xB8, 0xAE),
        [0xAE] = new(0xB3, Operation.Waypoint, 2880, 1360),
        [0xB3] = new(0xB8, Operation.Waypoint, 2816, 1280),
        [0xB8] = new(0xBD, Operation.Waypoint, 2816, 1168),
        [0xBD] = new(0xC2, Operation.Waypoint, 2944, 1120),
        [0xC2] = new(0xC7, Operation.Waypoint, 2944, 912),
        [0xC7] = new(0xCC, Operation.Waypoint, 3072, 848),
        [0xCC] = new(0xD1, Operation.Waypoint, 3200, 848),
        [0xD1] = new(0xD6, Operation.Waypoint, 3232, 832),
        [0xD6] = new(0xDB, Operation.Waypoint, 3232, 688),
        [0xDB] = new(0xDB, Operation.Park)
    };
    // $06:CB36. The first 16 choices apply when X is at least 65 pixels behind.
    private static readonly byte[][] Attacks =
    [
        [4, 4, 4, 4, 4, 4, 2, 2, 2, 2, 2, 2, 2, 0, 0, 0],
        [4, 4, 4, 4, 4, 4, 6, 6, 6, 6, 6, 0, 0, 0, 0, 0],
        [6, 6, 6, 6, 6, 6, 2, 2, 2, 2, 2, 2, 2, 0, 0, 0]
    ];
    private static readonly Vector Placement = (384, 1216);

    private Phase phase;
    private StepPhase step;
    private Operation operation;
    private Vector target;
    private int timer;
    private int gateSelector;
    private int gateCursor;

    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity
    {
        get; private set;
    }
    internal int Cursor
    {
        get; private set;
    }
    internal int Heading
    {
        get; private set;
    }
    internal int NextMagnitude { get; private set;
    }
    internal int AttackCooldown { get; private set;
    }
    internal byte Attack
    {
        get; set;
    }
    // $07:D7B4 sets $1F5C and $07:D9E5 clears it only on the release
    // of gate zero. During the gate the cursor already points past it.
    internal bool PartsProtected => Cursor < 0x08 || Cursor == 0x08 && operation == Operation.MoveGate;
    internal bool PastLastFork => Cursor >= 0xB8;
    internal bool SearchlightInhibited => PastLastFork || phase != Phase.Traveling;
    internal Vector PlacementOffset { get; private set;
    }
    internal bool Removed => phase == Phase.Finished;

    // $07:D833 sets the shared exit flag before sinking begins. $07:DAA2
    // switches it to the release value on the same update as the drops.
    internal enum PartPhase
    {
        Active, Stop, Follow, Release
    }

    internal PartPhase LinkedParts => phase switch
    {
        Phase.Traveling => PartPhase.Active,
        Phase.Sinking when step == StepPhase.Prepare => PartPhase.Stop,
        Phase.Sinking => PartPhase.Follow,
        _ => PartPhase.Release
    };

    internal void Reset(Vector placement)
    {
        phase = Phase.Traveling;
        step = StepPhase.Prepare;
        PlacementOffset = placement - Placement;
        Origin = PlacementOffset + (128, 1200);
        target = Origin;
        Velocity = Vector.NULL_VECTOR;
        Cursor = 0;
        operation = Operation.Waypoint;
        NextMagnitude = 0x200;
        Heading = timer = gateSelector = gateCursor = AttackCooldown = 0;
        Attack = 0;
    }

    private void PrepareAt(int address)
    {
        Cursor = address;
        operation = Commands[address].Operation;
        step = StepPhase.Prepare;
    }

    internal Update Advance(int playerX, int logicCounter, Func<ushort> draw, bool broken)
    {
        if (phase != Phase.Traveling)
            return AdvanceExit(logicCounter, draw);
        if (broken)
        {
            // $07:D833 transitions without displacement. Exit setup begins on the next update.
            phase = Phase.Sinking;
            step = StepPhase.Prepare;
            // $07:D83C bypasses $1F5B for operation $0A. Earlier
            // commands publish it before the first descending visit.
            return new(SignalHunter: operation != Operation.Park);
        }

        UpdateAttack(playerX, draw);
        var command = Commands[Cursor];
        Update result = default;
        switch (operation)
        {
            case Operation.Waypoint:
                result = AdvanceWaypoint(command, (logicCounter & 7) == 0);
                break;
            case Operation.MoveGate:
                result = MoveGate(command);
                break;
            case Operation.Skip:
            case Operation.Jump:
                PrepareAt(command.Next);
                break;
            case Operation.Branch:
                PrepareAt((draw() & 15) < 6 ? command.First : command.Second);
                break;
            case Operation.Park:
                Velocity = Vector.NULL_VECTOR;
                Attack = 0x80;
                break;
        }
        // $07:DB87 selects the magnitude for the next geometry call before
        // $00:D9AF integrates this update's already calculated velocity.
        NextMagnitude = Magnitude(Origin.X.Floor() - playerX);
        Origin += Velocity;
        return result;
    }

    private Update AdvanceWaypoint(Command command, bool onSoundTick)
    {
        if (step == StepPhase.Prepare)
        {
            target = PlacementOffset + (command.First, command.Second);
            Cursor = command.Next;
            step = StepPhase.Active;
            Velocity = X2Cx4Geometry.Velocity(Heading, NextMagnitude);
            return default;
        }

        int dx = target.X.Floor() - Origin.X.Floor();
        int up = Origin.Y.Floor() - target.Y.Floor();
        if (System.Math.Abs(dx) < 16 && System.Math.Abs(up) < 16)
            PrepareAt(Cursor);
        else
        {
            Heading += 4 * System.Math.Sign(X2Cx4Geometry.Heading(dx, up) - Heading);
            Velocity = X2Cx4Geometry.Velocity(Heading, NextMagnitude);
        }
        return onSoundTick ? new(Sound: 0x70) : default;
    }

    private Update MoveGate(Command command)
    {
        Attack = 0;
        if (step == StepPhase.Prepare)
        {
            Velocity = Vector.NULL_VECTOR;
            gateSelector = command.First;
            gateCursor = command.Second;
            Cursor = command.Next;
            timer = 4;
            step = StepPhase.Active;
            // $07:D93D calls $08:DCDD once, before the first strip write.
            return gateSelector == 0 ? new(Player: PlayerRequest.Wait) : default;
        }
        if (--timer != 0)
            return default;
        if (step == StepPhase.FinishAction)
        {
            Velocity = Vector.NULL_VECTOR;
            if (gateSelector == 2)
            {
                operation = Operation.Park;
                step = StepPhase.Prepare;
            }
            else
                PrepareAt(Cursor);
            // $07:D9E1 calls $08:DD02 only after the first gate's travel.
            return gateSelector == 0 ? new(Player: PlayerRequest.Release) : default;
        }

        var write = Gate(gateSelector, gateCursor--);
        timer = 4;
        if (gateCursor < 0)
        {
            (int X, int Y, int Duration) motion = gateSelector switch
            {
                0 => (256, 0, 192),
                1 => (0, 256, 80),
                _ => (0, -256, 80)
            };
            Velocity = (FixedSingle.FromSubpixels(motion.X), FixedSingle.FromSubpixels(motion.Y));
            timer = motion.Duration;
            step = StepPhase.FinishAction;
        }
        return new(Sound: 0x5D, Gate: write);
    }

    private Update AdvanceExit(int logicCounter, Func<ushort> draw)
    {
        if (phase == Phase.Finished)
            return default;
        if (phase == Phase.FinalGate)
        {
            // $07:DAFC issues a final silent write before releasing the body slot.
            phase = Phase.Finished;
            return new(Gate: Gate(1, 13));
        }
        if (phase == Phase.RestoringGate)
        {
            if (--timer != 0)
                return default;
            var write = Gate(1, gateCursor--);
            timer = 4;
            if (gateCursor < 0)
                phase = Phase.FinalGate;
            return new(Sound: 0x5D, Gate: write);
        }
        if (step == StepPhase.Prepare)
        {
            step = StepPhase.Active;
            timer = 240;
            return default;
        }

        var downwardSpeed = Velocity.Y + FixedSingle.FromSubpixels(4);
        Origin += (Velocity.X, downwardSpeed);
        Velocity = (Velocity.X, FixedSingle.Min(downwardSpeed, 2));
        if (--timer != 0)
        {
            // $08:E10B selects a cue before the independent two-draw effect.
            byte sound = 0;
            if ((logicCounter & 15) == 0)
                sound = (draw() & 1) == 0 ? (byte) 0x23 : (byte) 0x26;
            Vector? trail = (logicCounter & 7) == 0
                ? Origin.RoundToFloor() + new Vector(draw() & 0x3C, draw() & 0x0C)
                : null;
            return new(Sound: sound, Trail: trail);
        }
        if (Cursor <= 0x3D)
        {
            phase = Phase.RestoringGate;
            timer = 60;
            gateCursor = 13;
        }
        else
            phase = Phase.FinalGate;
        // $07:DC0B selects four potential drops with table group 5.
        // Each attempt draws both coordinates before the selection, even for a miss.
        var drops = new List<AmmoDrop>(4);
        var baseOrigin = Origin.RoundToFloor();
        for (int attempt = 0; attempt < 4; attempt++)
        {
            var origin = baseOrigin + new Vector((draw() & 0x3F) - 32, (draw() & 0x1F) - 16);
            int selection = draw() & 0xFF;
            // $06:B0BE row five: $B2 misses, $30 small and $1E large
            // weapon refills. Both paths at $08:E023 request item ID 1.
            if (selection >= 178)
                drops.Add(new(origin, selection >= 226));
        }
        return new(Drops: drops);
    }

    private static GateMove Gate(int selector, int cursor)
    {
        int pixels = (cursor * 16) & 255;
        return selector == 0 ? new(0, 0, pixels) : new(selector * 2, pixels, 0);
    }

    private int Magnitude(int relativeX)
    {
        return PastLastFork ? 0x100 : relativeX switch
        {
            >= 512 or < -256 => 0x300,
            >= 256 => 0x20,
            >= 32 => 0x80,
            < -32 => 0x180,
            _ => 0x100
        };
    }

    private void UpdateAttack(int playerX, Func<ushort> draw)
    {
        if (Attack != 0)
            return;
        if (AttackCooldown > 0)
        {
            AttackCooldown--;
            return;
        }
        int playerDistance = playerX - Origin.X.Floor();
        int region = playerDistance < -64 ? 0 : playerDistance >= 64 ? 2 : 1;
        Attack = Attacks[region][draw() & 15];
        if (Attack == 0)
            AttackCooldown = 40;
    }
}
