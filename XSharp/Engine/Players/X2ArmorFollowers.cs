using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

// X2 US $01:8309..8329 copies these six fields. Only the integer words of
// the two coordinates belong to X. No independent animation clock runs here.
[Serializable]
internal readonly record struct X2ArmorPose(short X, short Y, byte DrawGate, byte Attributes,
    byte? Image, bool? Pending, byte Field19)
{
    internal static X2ArmorPose Read(ReadOnlySpan<byte> slot) =>
        new(BinaryPrimitives.ReadInt16LittleEndian(slot[5..]), BinaryPrimitives.ReadInt16LittleEndian(slot[8..]),
            slot[14], slot[17], (byte)(slot[23] & 127), (slot[23] & 128) != 0, slot[25]);
}

/// <summary>One fixed player component. It never claims a general sprite or effect allocation.</summary>
[Serializable]
internal sealed class X2ArmorFollower
{
    private byte fractionX, fractionY;
    internal byte Ordinal { get; }
    internal ushort Address => (ushort)(0x0AE8 + Ordinal * 32);
    internal ArmorParts Part => Ordinal switch { 0 => ArmorParts.Arms, 1 => ArmorParts.Body, _ => ArmorParts.Legs };
    internal byte Dispatch => 0;
    internal byte Activation { get; private set; }
    internal byte Initialization { get; private set; }
    internal byte BaseSheet => 0x5D;
    internal byte Sheet { get; private set; }
    internal byte Scratch18 { get; private set; }
    internal X2ArmorPose Pose { get; private set; }
    internal int X => (Pose.X << 16) | (fractionX << 8);
    internal int Y => (Pose.Y << 16) | (fractionY << 8);
    internal bool Active => Activation != 0;
    internal bool Submitted => Active && Pose.DrawGate != 0;

    internal X2ArmorFollower(byte ordinal) => Ordinal = ordinal;

    internal void Import(ReadOnlySpan<byte> memory, ArmorPartEquipment equipment)
    {
        var slot = memory.Slice(Address, 32);
        // A later capsule activation also keeps the vacant record's fractions.
        fractionX = slot[4];
        fractionY = slot[7];
        // Do not create an owner for an unallocated or foreign record.
        if (slot[0] == 0 || equipment?.Game != OriginalGame.X2 || slot[10] != Dispatch ||
            slot[11] != Ordinal || slot[16] != BaseSheet || slot[1] > 1 ||
            slot[1] == 1 && slot[22] != BaseSheet + Ordinal)
            return;
        Activation = slot[0];
        Initialization = slot[1];
        Sheet = slot[22];
        Scratch18 = slot[24];
        Pose = X2ArmorPose.Read(slot);
    }

    internal void Activate()
    {
        Activation = unchecked((byte)(Activation + 1));
        Invalidate();
    }

    internal void Invalidate() => Initialization = 0;
    internal void Clear() => Activation = 0;

    internal void Visit(X2ArmorPose pose)
    {
        if (!Active) return;
        if (Initialization == 0)
        {
            Initialization = 1;
            Scratch18 = 0;
            Sheet = (byte)(BaseSheet + Ordinal);
        }
        Pose = pose;
    }
}

/// <summary>X2 US $08:C335 and $00:CF80. Each slot has its own activation byte.
/// The helmet changes X's sheet and has no follower.</summary>
[Serializable]
internal sealed class X2ArmorFollowers
{
    internal X2ArmorFollower Arms { get; } = new(0);
    internal X2ArmorFollower Body { get; } = new(1);
    internal X2ArmorFollower Legs { get; } = new(2);

    // Ordinary X2 player attributes other than facing and +$19 survive
    // movement. Restore these player fields once, independently of the slots.
    private byte attributes = 0x22, field19;
    private byte? previousImage = 0, previousTicks;
    private bool? pending = false;
    // Preserve the snapshot field that originally tracked arm scripts only.
    private ushort previousArmScript;

    // The player's graphics cache and +$17.7 also exist without any
    // armor slots. Unsupported poses leave their observations unknown.
    internal byte? CachedFrame => previousImage;
    internal bool? FramePending => pending;

    internal IEnumerable<X2ArmorFollower> Active
    {
        get
        {
            if (Arms.Active) yield return Arms;
            if (Body.Active) yield return Body;
            if (Legs.Active) yield return Legs;
        }
    }

    internal static X2ArmorFollowers Import(ReadOnlySpan<byte> memory, ArmorLoadout equipment)
    {
        if (memory.Length != 8192)
            throw new ArgumentException("Expected the initial X2 low WRAM.", nameof(memory));
        var player = memory[0x09D8..];
        var result = new X2ArmorFollowers
        {
            attributes = (byte)(player[17] & ~64), field19 = player[25],
            previousTicks = player[19], previousImage = player[0xA4],
            previousArmScript = BinaryPrimitives.ReadUInt16LittleEndian(player[0x14..]),
            pending = (player[23] & 128) != 0
        };
        result.Arms.Import(memory, equipment.Arms);
        result.Body.Import(memory, equipment.Body);
        result.Legs.Import(memory, equipment.Legs);
        return result;
    }

    internal void Seed(ArmorLoadout equipment)
    {
        if (equipment.Arms?.Game == OriginalGame.X2) Arms.Activate();
        if (equipment.Body?.Game == OriginalGame.X2) Body.Activate();
        if (equipment.Legs?.Game == OriginalGame.X2) Legs.Activate();
    }

    // $01:CDE5..CE55. Repeated reward flags increment the slot even when
    // inventory was already granted. Stage $0B's arms route only sets $1FB1.
    internal void Reward(ArmorParts part, int stage)
    {
        switch (part)
        {
            case ArmorParts.Arms when stage != 0x0B: Arms.Activate(); break;
            case ArmorParts.Body: Body.Activate(); break;
            case ArmorParts.Legs: Legs.Activate(); break;
        }
    }

    // $08:B97C invalidates the binding without changing the live byte.
    internal void RefreshSheets()
    {
        Arms.Invalidate();
        Body.Invalidate();
        Legs.Invalidate();
    }

    // $08:A699..A69F, after the death countdown.
    internal void Clear()
    {
        Arms.Clear();
        Body.Clear();
        Legs.Clear();
    }

    internal void Visit(X2ArmorPose pose)
    {
        Arms.Visit(pose);
        Body.Visit(pose);
        Legs.Visit(pose);
    }

    // $08:B76F selects the firing script on a successful shot even
    // while the same cell is active. A changed image will consume the
    // request at $08:949C. A held firing timer alone makes no request.
    internal void RequestFrame()
    {
        if (previousImage.HasValue) pending = true;
    }

    internal void Advance(Vector origin, bool visible, bool right, byte? image, byte? ticks, bool rebind,
        ushort scriptAddress = 0)
    {
        // $2F:A3A6/A3A9 and A3D1/A3D4 use consecutive one-tick cells
        // with the same image. The script address distinguishes them.
        rebind |= scriptAddress != 0 && scriptAddress != previousArmScript;
        previousArmScript = scriptAddress;

        // $08:949C..94B1 consumes bit 7 on a changed image. Selecting another
        // entry with the same image sets it and the cache leaves it pending.
        // A held pose does neither. An unsupported pose has no known flag.
        pending = image == null || previousImage == null ? null :
            image != previousImage ? false :
            rebind || ticks > previousTicks ? true : pending;
        previousImage = image;
        previousTicks = ticks;
        Visit(new(unchecked((short)(origin.X.RawValue >> 16)), unchecked((short)(origin.Y.RawValue >> 16)),
            visible ? (byte)1 : (byte)0, (byte)(attributes | (right ? 64 : 0)), image, pending, field19));
    }
}
