using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Entities;

public partial class Player
{
    public readonly record struct X1StandPose(byte Image, byte Ticks, string Sequence, int Index, ushort Cursor);

    private enum StandScript : ushort
    {
        None = 0,
        Idle = 0xA378,
        Firing = 0xA3E7,
        Tired = 0xA3EF
    }

    // $AF script triplets, retaining only duration and image. Some adjacent
    // entries have identical images but distinct callbacks and countdowns.
    private static ReadOnlySpan<byte> StandCells(StandScript script) => script switch
    {
        StandScript.Idle => [80, 0, 4, 1, 8, 2, 4, 1, 48, 0, 4, 1, 4, 2, 4, 1, 4, 0, 4, 1, 4, 2, 4, 1],
        StandScript.Firing => [3, 0x31, 2, 0x32],
        StandScript.Tired => [
            1, 0x1E, 9, 0x1E, 10, 0, 10, 0x1F, 10, 0,
            1, 0x1E, 9, 0x1E, 10, 0, 10, 0x1F, 10, 0,
            1, 0x1E, 9, 0x1E, 10, 0, 10, 0x1F, 2, 1, 6, 2, 2, 1],
        _ => []
    };

    private StandScript x1StandScript;
    private byte x1StandEntry;
    private byte x1StandRemaining;
    private bool x1StandHeld;
    private byte? x1StandResumeTimer;
    [XSharp.Serialization.NamedSnapshotOnly] private bool x1StandDuringDoorClose;

    // $84:9FEB requests the same wait action again when a boss intro
    // takes over. $84:A003 requests idle. Both retain the outgoing cell
    // until the next player visit, including any intervening video holds.
    private bool X1DoorStandHeld => doorFloorReached && UsesX1ActionHolds &&
        (CrossingBossDoor && doorLanding || HoldDoorLanding || resumeDoorIdle);

    // A frozen block and the grounded boss exit both use $1E.
    private bool X1ForcedWait => UsesX1ActionHolds && InputLocked && ForcedState == PlayerState.STAND;

    public X1StandPose? X1StandPresentation
    {
        get
        {
            if (Physics is not StrictMegaManXPhysicsProfile || !Standing || IsCaptured || X1VictoryActive || ScriptedWalking ||
                x1StandScript == StandScript.None || x1StandHeld != (EncounterHeld || X1DoorStandHeld || X1ForcedWait) || x1RequestImage.HasValue)
                return null;

            byte image = StandCells(x1StandScript)[2 * x1StandEntry + 1];
            return StandPose(image, x1StandRemaining, (ushort)((ushort)x1StandScript + x1StandEntry * 3));
        }
    }

    private static X1StandPose StandPose(byte image, byte remaining, ushort cursor)
    {
        var (sequence, index) = image switch
        {
            0 => ("Stand", 0),
            1 => ("Stand", 80),
            2 => ("Stand", 84),
            0x1E => ("Tired", 20),
            0x1F => ("Tired", 0),
            0x31 => ("Shooting", 0),
            _ => ("Shooting", 4)
        };
        return new(image, remaining, sequence, index, cursor);
    }

    internal void RestoreX1StandPresentation(ReadOnlySpan<byte> slot)
    {
        x1StandScript = StandScript.None;
        x1StandDuringDoorClose = false;
        x1StandResumeTimer = null;
        if (Physics is not StrictMegaManXPhysicsProfile || slot.Length <= 0x50 || slot[1] != 2)
            return;
        // A checkpoint can begin after the teleport has requested idle
        // but before the idle script replaces its terminal landing cell.
        x1RequestImage = null;
        x1MovementRequestTicks = null;
        if (slot[2] == 0 && slot[3] == 0 && slot[0x13] == 0xFF && slot[0x17] == 0x3E &&
            BinaryPrimitives.ReadUInt16LittleEndian(slot[0x14..]) == 0xA35C)
        {
            x1RequestImage = slot[0x17];
            x1MovementRequestTicks = slot[0x13];
            if (slot[0x50] <= Consts.SHOT_DURATION)
                x1StandResumeTimer = slot[0x50];
            return;
        }
        bool held = slot[2] == 0x1E && slot[3] == 4;
        if (!held && (slot[2] != 0 || slot[3] != 2))
            return;

        // +$14 points into the active script. Health alone cannot reproduce
        // this state, especially while the encounter suspends normal input.
        int cursor = BinaryPrimitives.ReadUInt16LittleEndian(slot[0x14..]);
        var script = cursor >= (ushort)StandScript.Tired ? StandScript.Tired :
            cursor >= (ushort)StandScript.Firing ? StandScript.Firing : StandScript.Idle;
        var cells = StandCells(script);
        int offset = cursor - (ushort)script;
        int entry = offset / 3;
        if (offset < 0 || offset % 3 != 0 || entry * 2 >= cells.Length ||
            slot[0x13] == 0 || slot[0x13] > cells[entry * 2] ||
            cells[entry * 2 + 1] != (slot[0x17] & 127) || held && script != StandScript.Idle)
            return;
        x1StandScript = script;
        x1StandHeld = held;
        x1StandEntry = (byte)entry;
        x1StandRemaining = slot[0x13];
        if (held && slot[0x50] <= Consts.SHOT_DURATION)
            x1StandResumeTimer = slot[0x50];
    }

    // The capsule's $1E and $38 actions retain +$50. The next idle
    // controller consumes the saved countdown before rebinding $AF:A378.
    internal void SuspendX1CapsuleFiring()
    {
        if (Physics is StrictMegaManXPhysicsProfile)
        {
            if (Shooting)
                x1StandResumeTimer = (byte)(Consts.SHOT_DURATION - shotFrameCounter);
            x1StandScript = StandScript.None;
            x1StandHeld = x1StandDuringDoorClose = false;
        }
        EndFiringPose();
    }

    internal void RequestX1CapsuleIdle(byte image, byte ticks)
    {
        if (Physics is not StrictMegaManXPhysicsProfile || !Standing || image > 2)
            return;
        x1RequestImage = image;
        x1MovementRequestTicks = ticks;
    }

    internal void AdvanceX1StandPresentation()
    {
        if (Physics is not StrictMegaManXPhysicsProfile || Engine.Paused)
            return;
        bool door = X1DoorStandHeld;
        bool held = EncounterHeld || door || X1ForcedWait;
        bool closing = door && CrossingBossDoor;
        // The owner can replace locomotion with its own presentation, as
        // during Vile's post-capture conversation. Do not run two scripts.
        // Rev 1 $81:89E0 requests idle from post-dash through $81:95D6.
        // The outgoing dash cell survives until the next idle dispatch.
        if (!Standing || !held && (skipIdleTransitionMotion || skipDashTransitionMotion) ||
            held && encounterHoldOwner?.Target is IPlayerPoseEffect provider && provider.GetPlayerPose(this).HasValue)
        {
            x1StandScript = StandScript.None;
            x1StandHeld = x1StandDuringDoorClose = false;
            // $81:95CC retains +$50 on the request out of landing. Zero
            // expires at $81:957F on the *next* idle visit, after the
            // animation tick, so the new neutral cell keeps all 80 ticks.
            x1StandResumeTimer = Standing && skipIdleTransitionMotion && x1RequestImage == 0x26 &&
                X1BusterPoseTimer == 0 ? (byte)0 : null;
            return;
        }
        // $81:8B79 starts the normal idle script, even with low health.
        // Only $81:8B9E ticks it on subsequent controller updates.
        var script = held ? StandScript.Idle : Shooting ? StandScript.Firing :
            Tired ? StandScript.Tired : StandScript.Idle;
        var cells = StandCells(script);
        bool expired = !held && !Shooting && (x1StandScript == StandScript.Firing || x1StandResumeTimer == 0);
        if (!held)
        {
            if (Shooting || expired)
                x1StandResumeTimer = null;
            else if (x1StandResumeTimer.HasValue)
                x1StandResumeTimer--;
        }
        if (script != x1StandScript || x1StandHeld != held || x1StandDuringDoorClose != closing ||
            expired || !held && Shooting && shotFrameCounter == 1)
        {
            x1StandScript = script;
            x1StandHeld = held;
            x1StandDuringDoorClose = closing;
            if (door)
                x1StandResumeTimer = null;
            x1StandEntry = 0;
            x1StandRemaining = cells[0];
            // $81:9572 selects the idle script after the animation tick.
            if (held || expired)
                return;
        }
        if (--x1StandRemaining != 0)
            return;
        if (++x1StandEntry * 2 == cells.Length)
            x1StandEntry = script == StandScript.Firing ? (byte)1 : (byte)0;
        x1StandRemaining = cells[x1StandEntry * 2];
    }
}
