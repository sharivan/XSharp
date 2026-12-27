using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2ScriverGraphics(byte TilePage, byte Flags11)
{
    /// <summary>
    /// $00:DA22 reads the two resident tables indexed by $06:A35E.
    /// A completed slot-one set before the initial import can provide a
    /// missing resource. Do not assume an active list had finished.
    /// </summary>
    public static X2ScriverGraphics Resolve(ReadOnlySpan<byte> image, X2ObjectGraphicsLoader loader,
        byte stage, byte? initialCompletedSet, byte initialLastResource)
    {
        if (image.Length < 0x2B * 0x8000 || image.Length % 0x8000 != 0)
            throw new ArgumentException("Supply the headerless X2 image including bank 2A.", nameof(image));
        const int entry = 6 * 0x8000 + 0x235D;
        if (image[entry] != 5)
            throw new InvalidDataException("Unexpected X2 Scriver sheet.");
        byte resource = image[entry + 1];
        if (loader.Attributes(resource) != 0)
            return new(loader.TilePage(resource), loader.Attributes(resource));
        if (initialCompletedSet is byte loadSet)
        {
            var list = X2ObjectGraphicsMetadata.ReadLoadSet(image.Slice(0x2A * 0x8000, 0x8000), stage, loadSet);
            if (list.Length != 0 && list[^1].Resource == initialLastResource)
                for (int i = list.Length - 1; i >= 0; i--)
                {
                    var entryLoad = list[i];
                    if (entryLoad.Resource != resource) continue;
                    return new((byte) (entryLoad.DestinationWord >> 4),
                        (byte) (0x20 | (entryLoad.DestinationWord >> 12) | (entryLoad.PalettePage >> 3)));
                }
        }
        throw new NotSupportedException("X2 Scriver startup requires resident object graphics metadata.");
    }
}

public readonly record struct X2ScriverWork(int HandlerMasterCycles, X2Cx4SpriteRecord? Sprite);

/// <summary>
/// Optional X2 USA $07:8FA8 workload for an unarmed scene and a type-3,
/// ID-9, parameter-zero placement. The actor starts at integer coordinates,
/// settles on flat terrain and checks player separation using the live box.
/// Characters that can interact, face right, turn or drill need another path.
/// </summary>
[Serializable]
public sealed class X2ScriverTask
{
    public byte Slot { get; private set; }
    public ushort PlacementAddress { get; private set; }
    public ushort X { get; private set; }
    public ushort Y => (ushort) (YRaw >> 8);
    public int YRaw { get; private set; }
    public byte Mode { get; private set; }
    public byte Substate { get; private set; }
    public byte Flags11 { get; private set; }
    public byte TilePage { get; private set; }
    public byte Contacts { get; private set; }
    public byte FloorState { get; private set; }
    public byte FacingClock { get; private set; }
    public byte CanFace { get; private set; }
    public byte IdleTimer { get; private set; }
    public short VelocityX { get; private set; }
    public short VelocityY { get; private set; }
    public X2PlayerAnimationState Animation { get; private set; }
    public bool Visible { get; private set; }

    public X2ScriverTask(byte slot, ushort x, ushort y, ushort placementAddress)
    {
        if (slot >= 15)
            throw new ArgumentOutOfRangeException(nameof(slot));
        Slot = slot;
        X = x;
        YRaw = y << 8;
        PlacementAddress = placementAddress;
    }

    /// <summary>Supply the old camera and the player just after $08:9428. The sprite uses list $EB.</summary>
    public X2ScriverWork Visit(ReadOnlySpan<byte> bank2F, X2ScriverGraphics startup,
        ushort cameraX, ushort cameraY, ushort playerX, byte playerFlags, ushort playerBox,
        Func<ushort, ushort, byte> readTile, ushort? playerY = null, X2DashBusterTask? buster = null)
    {
        if (playerBox is not (0xA153 or 0xB045))
            throw new NotSupportedException("Expected an ordinary X2 player contact box.");
        if (unchecked((ushort) (X - cameraX + 32)) >= 320)
            throw new NotSupportedException("Unreviewed horizontal Scriver culling.");
        int clocks = 166; // $8FA8..8FB1 through JSR (table,X).
        switch (Mode)
        {
            case 0:
                if ((startup.Flags11 & 0xE0) != 0x20)
                    throw new NotSupportedException("Expected a resident left-facing X2 Scriver.");
                clocks += 3074 - 1178; // $9051..90AF with $00:DA22, excluding $C690.
                TilePage = startup.TilePage;
                Flags11 = startup.Flags11;
                FacingClock = 149;
                Mode = 16;
                Substate = 4;
                Animation = X2ActorAnimationWork.Set(bank2F, 5, 0, ref clocks);
                break;
            case 16 when Substate == 4 && VelocityX == 0 && VelocityY == 0:
                clocks += 76 + 546; // $9265, $92F5..9328, negative velocity.
                clocks += Drop(readTile);
                VelocityY = 0;
                Mode = 22;
                Substate = 0;
                Animation = X2ActorAnimationWork.Advance(Animation, bank2F, ref clocks);
                break;
            case 22:
                clocks += 360; // $913F, fall speed still above the clamp.
                FloorState = 255;
                clocks += Drop(readTile);
                if (Contacts == 4)
                {
                    clocks += 166; // $915E..9169.
                    Mode = 18;
                    Animation = X2ActorAnimationWork.Set(bank2F, 5, 6, ref clocks);
                }
                else
                {
                    if (unchecked((ushort) (Y - cameraY + 64)) >= 352)
                        throw new NotSupportedException("Airborne Scriver retirement requires a separate path.");
                    clocks += 674; // $9169..9182 includes $D813.
                    Animation = X2ActorAnimationWork.Advance(Animation, bank2F, ref clocks);
                }
                break;
            case 18:
                clocks += 168; // $919B.
                FloorState = 0;
                Animation = X2ActorAnimationWork.Advance(Animation, bank2F, ref clocks);
                if ((Animation.Flags & 0x80) != 0)
                {
                    clocks += 196;
                    Mode = CanFace = 8;
                    Animation = X2ActorAnimationWork.Set(bank2F, 5, 0, ref clocks);
                }
                else
                    clocks += 48;
                break;
            case 8:
                clocks += 106; // $91B4.
                if (++IdleTimer == 30)
                {
                    IdleTimer = 0;
                    Mode = 16;
                    clocks += 280;
                    Animation = X2ActorAnimationWork.Set(bank2F, 5, 5, ref clocks);
                }
                else
                    clocks += 502 + Miss(playerX, playerFlags, true, playerBox, playerY);
                Animation = X2ActorAnimationWork.Advance(Animation, bank2F, ref clocks);
                break;
            case 16 when Substate is 0 or 2:
                clocks += 76;
                if (Substate == 0)
                {
                    // $9270 at the home coordinate through $92C9.
                    clocks += 674;
                    FloorState = 1;
                    CanFace = 0;
                    VelocityX = -384;
                    VelocityY = 1280;
                    Substate = 2;
                }
                if (((Animation.Flags ^ (Animation.Flags << 1)) & 128) != 0)
                    throw new NotSupportedException("Scriver jump displacement requires a moving terrain sweep.");
                clocks += 186;
                Animation = X2ActorAnimationWork.Advance(Animation, bank2F, ref clocks);
                break;
            default:
                throw new NotSupportedException("Unreviewed X2 Scriver routine.");
        }

        // $8FB1..8FF3. Keep the turn enabled until a jump begins.
        clocks += 306;
        if (++FacingClock < 150)
            clocks += 6;
        else if (CanFace == 0)
        {
            FacingClock--;
            clocks += 96;
        }
        else
        {
            if (playerX >= X)
                throw new NotSupportedException("Scriver turned toward the player.");
            clocks += 316;
            FacingClock = 0;
        }
        // $D79A scans the $10D8 pool and $D752 checks the
        // previous visible bit. $D859 only then posts the new sprite.
        clocks += 200 + (Visible ? 2124 + 448 + Miss(playerX, playerFlags, false, playerBox, playerY) : 294 + 202);
        if (Visible && buster != null)
        {
            // $D7B6..D7C0 replaces the empty-header branch. $D865
            // checks the $C16B and $B5DA boxes at their integer origins.
            int dx = unchecked((short) (X + 2 - (buster.XRaw >> 8)));
            if (dx <= 16 + 4 || !buster.State.CanDamage)
                throw new NotSupportedException("Scriver requires a buster overlap or impact handler.");
            clocks += 132 + 2232;
        }
        Visible = unchecked((ushort) (Y - cameraY + 16)) < 256;
        clocks += Visible ? 842 : 458;
        X2Cx4SpriteRecord? sprite = Visible
            ? new X2Cx4SpriteRecord(5, (byte) (Animation.FrameFlags & 127), (byte) (Flags11 & 0xC0), Y)
            : null;
        return new(X2MainActorWorkPlanner.LongHandler(clocks), sprite);
    }

    private int Miss(ushort playerX, byte flags, bool attack, ushort playerBox, ushort? playerY)
    {
        // $08:D865. For left-facing $C14D and $C16B the X offsets
        // are -24 and +2. Both ordinary player boxes have radius 6.
        int distance = unchecked((short) (X - playerX + (attack ? -24 : 2)));
        int clocks = 2232 + (attack ? 18 : 0) - ((flags & 0x40) == 0 ? 32 : 0);
        if (distance > (attack ? 30 : 22)) return clocks;
        if (distance < 0 || !playerY.HasValue)
            throw new NotSupportedException("Scriver requires the forward pre-terrain player position.");

        // $D911 falls through on equality. $D913..D958 sign-extends
        // each offset. The negative-distance path takes 54 more clocks.
        bool standing = playerBox == 0xA153;
        int dy = unchecked((short) (Y - (attack ? 6 : 0) - playerY.Value - (standing ? -1 : 5)));
        if (System.Math.Abs(dy) <= (attack ? 18 : 12) + (standing ? 14 : 8))
            throw new NotSupportedException("Scriver requires a close attack or direct player contact.");
        return clocks + 724 + (standing ? 18 : 0) + (attack ? 18 : 0) + (dy < 0 ? 54 : 0);
    }

    private int Drop(Func<ushort, ushort, byte> readTile)
    {
        // $00:D98D. These first downward sweeps have no horizontal
        // displacement. $CDE2 extends the floor by four only at +2F=0.
        if (VelocityX != 0 || VelocityY is > 0 or <= -1472)
            throw new NotSupportedException("Unreviewed Scriver velocity.");
        int oldY = Y;
        VelocityY -= 64;
        YRaw = (YRaw - VelocityY) & 0xFFFFFF;
        int reach = FloorState == 0 ? 4 : 0;
        int clocks = 1002 + 526 + 252 + (Y == oldY ? 190 : 114) + (reach == 4 ? 530 : 548) + 64;
        ushort sampleY = unchecked((ushort) (Y + 12 + reach));
        Contacts = 0;
        for (int probe = 0; probe < 3; probe++)
        {
            // $06:C16B. Center, left, right. Negative X costs 32 more
            // clocks in $CB6F. $1F2E is zero for this actor pool.
            int dx = probe == 0 ? 0 : probe == 1 ? -9 : 9;
            int tile = readTile(unchecked((ushort) (X + dx)), sampleY) & 63;
            clocks += 3238 + (probe == 0 ? 0 : probe == 1 ? 352 : 256);
            if (tile is 0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D)
            {
                clocks += 884 + (probe == 2 ? 0 : 22);
                YRaw = (YRaw + ((reach - (sampleY & 15) - 1) << 8)) & 0xFFFFFF;
                Contacts = 4;
                FloorState = 0;
                break;
            }
            if (tile is not (0 or 0x0F or 0x10))
                throw new NotSupportedException("Unreviewed Scriver floor handler.");
            clocks += 254 + (probe == 2 ? 0 : 16);
        }
        return clocks;
    }
}
