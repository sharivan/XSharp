using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

[Serializable]
internal readonly record struct X3ArmorPose(short X, short Y, byte DrawGate, byte Attributes,
    byte? Image, bool? Pending, byte Field19)
{
    internal static X3ArmorPose Read(ReadOnlySpan<byte> slot) =>
        new(BinaryPrimitives.ReadInt16LittleEndian(slot[5..]), BinaryPrimitives.ReadInt16LittleEndian(slot[8..]),
            slot[14], slot[17], (byte)(slot[23] & 127), (slot[23] & 128) != 0, slot[25]);
}

/// <summary>One of the three fixed records visited by $00:DA7F. The
/// fractions stay with the record through activation and pose changes.</summary>
[Serializable]
internal sealed class X3ArmorFollower
{
    private byte fractionX, fractionY, savedGate;
    internal byte Ordinal { get; }
    internal ushort Address => (ushort)(0x0AE8 + 32 * Ordinal);
    internal ArmorParts Part => Ordinal switch { 0 => ArmorParts.Arms, 1 => ArmorParts.Body, _ => ArmorParts.Legs };
    internal byte Dispatch => 0;
    internal byte Activation { get; private set; }
    internal byte Initialization { get; private set; }
    internal byte BaseSheet { get; private set; }
    internal byte Sheet { get; private set; }
    internal byte Scratch18 { get; private set; }
    internal X3ArmorPose Pose { get; private set; }
    internal int X => (Pose.X << 16) | (fractionX << 8);
    internal int Y => (Pose.Y << 16) | (fractionY << 8);
    internal bool Active => Activation != 0;
    internal bool Submitted => Active && Pose.DrawGate != 0;

    internal X3ArmorFollower(byte ordinal) => Ordinal = ordinal;

    internal void Import(ReadOnlySpan<byte> memory, ArmorPartEquipment equipment)
    {
        var slot = memory.Slice(Address, 32);
        fractionX = slot[4];
        fractionY = slot[7];
        savedGate = memory[0x1EFB + Ordinal];
        if (slot[0] == 0 || equipment?.Game != OriginalGame.X3 || slot[10] != Dispatch ||
            slot[11] != Ordinal || slot[16] is not (0x5D or 0x35))
            return;
        Activation = slot[0];
        Initialization = slot[1];
        BaseSheet = slot[16];
        Sheet = slot[22];
        Scratch18 = slot[24];
        Pose = X3ArmorPose.Read(slot);
    }

    // $04:B5BB and the non-chip branches at $05:C7E0, $C7F3, $C808.
    internal void Activate()
    {
        Activation = unchecked((byte)(Activation + 1));
        Select(false);
    }

    internal void Select(bool alternate)
    {
        BaseSheet = alternate ? (byte)0x35 : (byte)0x5D;
        Initialization = 0;
    }

    internal void Clear() => Activation = 0;
    internal void RestoreGate() => Pose = Pose with { DrawGate = savedGate };

    internal void Visit(X3ArmorPose pose)
    {
        if (!Active) return;
        // $01:836B tests the sign of +01, never the sign of +00.
        if (Initialization >= 0x80)
        {
            Pose = Pose with { DrawGate = 0 };
            return;
        }
        if (Initialization == 0)
        {
            Initialization = 1;
            Scratch18 = 0;
            Sheet = (byte)(BaseSheet + Ordinal);
        }
        Pose = pose;
    }
}

/// <summary>X3 US fixed components. The helmet changes X's own assembly.
/// $04:A675 and $04:A6BF rebind even vacant slots, without granting armor.</summary>
[Serializable]
internal sealed class X3ArmorFollowers
{
    internal X3ArmorFollower Arms { get; } = new(0);
    internal X3ArmorFollower Body { get; } = new(1);
    internal X3ArmorFollower Legs { get; } = new(2);
    private byte attributes = 0x22;
    private byte? previousImage = 0, previousTicks;
    private bool? pending = false;
    private bool alternate;

    // $0A7C caches the image at the transfer gate. A later drill
    // rewrite can change the submitted pose without changing this key.
    internal byte? TransferImage => previousImage;
    internal byte? TransferTicks => previousTicks;
    internal bool? PlayerPending => pending;

    internal IEnumerable<X3ArmorFollower> Active
    {
        get
        {
            if (Arms.Active) yield return Arms;
            if (Body.Active) yield return Body;
            if (Legs.Active) yield return Legs;
        }
    }

    internal static X3ArmorFollowers Import(ReadOnlySpan<byte> memory, ArmorLoadout equipment)
    {
        if (memory.Length != 8192)
            throw new ArgumentException("Expected initial X3 low WRAM.", nameof(memory));
        var x = memory[0x09D8..];
        var result = new X3ArmorFollowers
        {
            attributes = (byte)(x[17] & ~64), alternate = x[22] is 0x33 or 0x34,
            previousTicks = x[19], previousImage = x[0xA4], pending = (x[23] & 128) != 0
        };
        result.Arms.Import(memory, equipment.Arms);
        result.Body.Import(memory, equipment.Body);
        result.Legs.Import(memory, equipment.Legs);
        return result;
    }

    internal void Seed(ArmorLoadout equipment)
    {
        if (equipment.Arms?.Game == OriginalGame.X3) Arms.Activate();
        if (equipment.Body?.Game == OriginalGame.X3) Body.Activate();
        if (equipment.Legs?.Game == OriginalGame.X3) Legs.Activate();
    }

    internal void Reward(ArmorParts part)
    {
        switch (part)
        {
            case ArmorParts.Arms: Arms.Activate(); break;
            case ArmorParts.Body: Body.Activate(); break;
            case ArmorParts.Legs: Legs.Activate(); break;
        }
    }

    // $00:D0FE restores the saved gates independently during menu exit.
    internal void RestoreGates()
    {
        Arms.RestoreGate();
        Body.RestoreGate();
        Legs.RestoreGate();
    }

    internal void Clear()
    {
        Arms.Clear();
        Body.Clear();
        Legs.Clear();
    }

    internal void Select(bool alternateSheet)
    {
        alternate = alternateSheet;
        Arms.Select(alternate);
        Body.Select(alternate);
        Legs.Select(alternate);
    }

    internal void Visit(X3ArmorPose pose)
    {
        Arms.Visit(pose);
        Body.Visit(pose);
        Legs.Visit(pose);
    }

    internal void Advance(Vector origin, bool visible, bool right, byte? image, byte? ticks,
        bool alternateSheet, bool rebind, bool drillRewrite = false)
    {
        bool changed = alternateSheet != alternate;
        if (changed) Select(alternateSheet);
        // $04:82C7 installs Stand after the arrival marker. Both
        // entries show image zero. $04:B9AD sets the request again
        // as the unbounded $FF marker gives way to a timed entry.
        rebind |= image == 0 && previousTicks == 255 && ticks is > 0 and < 255;
        // $04:8090..80AA checks both the transfer family and cached cell.
        // A new entry that reuses the same image leaves the request pending.
        pending = image == null ? null : changed ? false : previousImage == null ? null :
            image != previousImage ? false : rebind || ticks > previousTicks ? true : pending;
        // $04:80AA caches 45 or 46 before the late drill pass writes
        // $A8 or $A9 at $01:BEE6. The next transfer sees the old cache.
        if (drillRewrite && image is 40 or 41)
        {
            previousImage = (byte)(image.Value + 5);
            pending = true;
        }
        else previousImage = image;
        previousTicks = ticks;
        // $04:80B0 clears +19 before the fixed-slot pass.
        Visit(new(unchecked((short)(origin.X.RawValue >> 16)), unchecked((short)(origin.Y.RawValue >> 16)),
            visible ? (byte)1 : (byte)0, (byte)(attributes | (right ? 64 : 0)), image, pending, 0));
    }
}
