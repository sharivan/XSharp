using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>Native X2 fragment initialization and free flight, $01:F068..F138.</summary>
[Serializable]
internal sealed class X2DebrisMotion
{
    // $06:EE38/EE48. Selection uses the low three bits after masking with $000E.
    private static readonly short[] Horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
    private static readonly short[] Vertical = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
    internal Vector Origin
    {
        get; private set;
    }
    internal short VelocityX
    {
        get; private set;
    }
    internal short VelocityY
    {
        get; private set;
    }
    internal byte Counter
    {
        get; private set;
    }
    internal X2AnimationCursor Animation { get; private set; } = new ScriverAnimation();

    internal void Initialize(Vector origin, byte subtype, Func<ushort> draw)
    {
        if (subtype is not (>= 6 and <= 10) and not (>= 22 and <= 28) and not (>= 39 and <= 42)
            and not (>= 0x7A and <= 0x7E) and not (>= 0x8B and <= 0x92) and not (>= 0x94 and <= 0x99)
            and not (>= 0xA0 and <= 0xA4) and not (>= 0xAE and <= 0xB3)
            and not (>= 0xC4 and <= 0xCC) and not (>= 0xF7 and <= 0xF9))
            throw new ArgumentOutOfRangeException(nameof(subtype));
        Origin = origin;
        Counter = 0;
        VelocityX = Horizontal[(draw() & 14) >> 1];
        VelocityY = Vertical[(draw() & 14) >> 1];
        if (subtype is >= 0xC4 and <= 0xCC)
        {
            Animation = new BeetronDebrisAnimation();
            Animation.Set((byte) (0x11 + subtype - 0xC4));
        }
        else if (subtype is >= 0xAE and <= 0xB3)
        {
            Animation = new SolarDebrisAnimation();
            Animation.Set(subtype);
        }
        else if (subtype is >= 0xA0 and <= 0xA4 or >= 0xF7 and <= 0xF9)
        {
            Animation = new ChevalDebrisAnimation();
            Animation.Set((byte) (subtype >= 0xF7 ? 2 + subtype - 0xF7 : 5 + subtype - 0xA0));
        }
        else if (subtype is >= 0x8B and <= 0x92)
        {
            Animation = new CannonDriverDebrisAnimation();
            Animation.Set((byte) CannonDriver.Data.Art.OriginalAnimation.Read(0x06EB64 + (subtype - 0x8B) * 4 + 2, true));
        }
        else if (subtype is >= 0x7A and <= 0x7E)
        {
            Animation = new DiskBoyDebrisAnimation();
            Animation.Set((byte) (subtype - 0x6F));
        }
        else if (subtype is >= 0x94 and <= 0x99)
        {
            Animation = new HangedDebrisAnimation();
            Animation.Set(subtype switch
            {
                0x94 => 12,
                0x95 => 13,
                0x96 => 14,
                0x97 => 16,
                0x98 => 17,
                _ => 6
            });
        }
        else if (subtype is >= 39 and <= 42)
        {
            Animation = new GarakutaDebrisAnimation();
            Animation.Set((byte) (subtype - 35));
        }
        else if (subtype is 6 or 7)
        {
            // $06:EB50/EB54 use animation group 02 selectors 0A and 0B.
            Animation = new SlidameDebrisAnimation();
            Animation.Set((byte) (subtype + 4));
        }
        else
        {
            Animation = subtype >= 22 ? new AclandaAnimation() : new ScriverAnimation();
            Animation.Set((byte) (subtype >= 22 ? subtype - 5 : subtype - 1));
        }
    }

    // $06:EC48..EC68. Group $32 programs $11..$19 use the body
    // sheet. Programs $15 and $16 share an image but retain distinct PCs.
    [Serializable]
    private sealed class BeetronDebrisAnimation : X2AnimationCursor
    {
        protected override X2AnimationScript Script(byte id) =>
            new((ushort)(0xE905 + 5 * (id - 17)), [new(16, 128, (byte)(id + (id >= 22 ? 12 : 13)))], 0);
    }

    // $06:EBB8 and $06:ED14. Group $78 selectors 2..4 use the
    // pilot's sheet. Group $22 selectors 5..9 use the vehicle's.
    [Serializable]
    private sealed class ChevalDebrisAnimation : X2AnimationCursor
    {
        protected override X2AnimationScript Script(byte id)
        {
            int address = id < 5 ? 0xDCB3 + 5 * (id - 2) : 0xB48F + 5 * (id - 5);
            return new((ushort)address, [new(16, 0x80, (byte)(id < 5 ? id : id + 4))], 0);
        }
    }
    [Serializable]
    private sealed class CannonDriverDebrisAnimation : X2AnimationCursor
    {
        protected override X2AnimationScript Script(byte id)
        {
            var data = CannonDriver.Data.Art.OriginalAnimation;
            int address = (data.Table & 0xFF0000) | (ushort) (data.Table + data.Read(data.Table + id * 2, false));
            return new((ushort) address, [new((byte)data.Read(address,true),(byte)data.Read(address+1,true),
                (byte)(data.Read(address+2,true)&127))], 0);
        }
    }
    [Serializable]
    private sealed class DiskBoyDebrisAnimation : X2AnimationCursor
    {
        protected override X2AnimationScript Script(byte id)
        {
            var data = DiskBoy08.Data.Art.OriginalAnimation;
            int address = (data.Table & 0xFF0000) | (ushort) (data.Table + data.Read(data.Table + id * 2, false));
            return new((ushort) address, [new((byte)data.Read(address,true),(byte)data.Read(address+1,true),
                (byte)(data.Read(address+2,true)&127))], 0);
        }
    }

    [Serializable]
    private sealed class HangedDebrisAnimation : X2AnimationCursor
    {
        protected override X2AnimationScript Script(byte id)
        {
            var data = HangedReploid.Data.Art.OriginalAnimation;
            int address = (data.Table & 0xFF0000) | (ushort) (data.Table + data.Read(data.Table + id * 2, false));
            return new((ushort) address, [new((byte)data.Read(address,true), (byte)data.Read(address+1,true),
                (byte)(data.Read(address+2,true)&127))], 0);
        }
    }

    internal void InitializeLava(Vector origin, byte subtype, Func<ushort> draw)
    {
        Origin = origin;
        Counter = 0;
        VelocityX = Horizontal[(draw() & 14) >> 1];
        VelocityY = Vertical[(draw() & 14) >> 1];
        Animation = new LavaDebrisAnimation();
        // $06:ECB8 maps both leading selectors to the same assembly.
        Animation.Set((byte)(subtype is 0x60 or 0x61 ? 3 : subtype - 0x5E));
    }

    private sealed class LavaDebrisAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript[] parts =
        [
            new(0xE3EF, [new(16, 0x80, 6)], 0),
            new(0xE3F4, [new(16, 0x80, 7)], 0),
            new(0xE3F9, [new(16, 0x80, 8)], 0)
        ];
        protected override X2AnimationScript Script(byte id) => parts[id - 3];
    }

    // $2A:FA12 biases only the horizontal draw. The selector ranges in
    // $06:E908 and $2A:F6D2 use different graphics from ordinary deaths.
    internal void InitializeIntro(Vector origin, byte subtype, Func<ushort> draw)
    {
        if (subtype is < 0x1A or > 0x24) throw new ArgumentOutOfRangeException(nameof(subtype));
        Origin = origin;
        Counter = 0;
        VelocityX = (short)(0x500 + Horizontal[(draw() & 14) >> 1]);
        VelocityY = Vertical[(draw() & 14) >> 1];
        Animation = new BikeDebrisAnimation();
        Animation.Set(subtype);
    }

    [Serializable]
    private sealed class BikeDebrisAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript[] Green =
            Enumerable.Range(0, 6).Select(i => new X2AnimationScript((ushort)(0xB5CA + 5 * i),
                [new(1, 0x80, (byte)(2 + i))], 0)).ToArray();
        private static readonly X2AnimationScript[] Blue =
            Enumerable.Range(0, 5).Select(i => new X2AnimationScript((ushort)(0xB48F + 5 * i),
                [new(16, 0x80, (byte)(9 + i))], 0)).ToArray();
        protected override X2AnimationScript Script(byte id) => id < 0x20 ? Green[id - 0x1A] : Blue[id - 0x20];
    }

    internal void InitializeRabbit(Vector origin, byte subtype, short horizontal, short upward)
    {
        if (subtype is < 0x38 or > 0x40)
            throw new ArgumentOutOfRangeException(nameof(subtype));
        // $01:F0BE skips the random velocity writer for all nine $1E
        // descriptors. Both words came from the parent's admission loop.
        Origin = origin;
        Counter = 0;
        VelocityX = horizontal;
        VelocityY = upward;
        Animation = new RideroidGAnimation();
        Animation.Set((byte) (20 + subtype - 0x38));
    }

    // $06:EC10/EC14. The velocity flag selects the ordinary two
    // PRNG draws and the lower seven bits select group $31 poses 5 and 6.
    internal void InitializeWeather(Vector origin, byte subtype, Func<ushort> draw)
    {
        Origin = origin;
        Counter = 0;
        VelocityX = Horizontal[(draw() & 14) >> 1];
        VelocityY = Vertical[(draw() & 14) >> 1];
        Animation = new WeatherDebrisAnimation();
        Animation.Set((byte)(subtype - 0xB1));
    }

    // Assembly $15, scripts $B18C..$B1A5. The two volleys overlap
    // in four selectors but neither orders these by drawing number.
    [Serializable]
    private sealed class SolarDebrisAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript[] Parts = new byte[] { 46, 45, 48, 49, 50, 47 }
            .Select(frame => new X2AnimationScript((ushort)(0xB18C + 5 * (frame - 45)),
                [new(1, 0x80, frame)], 0)).ToArray();
        protected override X2AnimationScript Script(byte id) => Parts[id - 0xAE];
    }

    internal void ReplacePositionWords(Vector position) =>
        Origin = position.RoundToFloor() + (Origin - Origin.RoundToFloor());

    [Serializable]
    private sealed class WeatherDebrisAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript[] Parts = Enumerable.Range(5, 2)
            .Select(i => new X2AnimationScript((ushort)(0xE73F + 5 * i), [new(16, 0x80, (byte)i)], 0)).ToArray();
        protected override X2AnimationScript Script(byte id) => Parts[id - 5];
    }

    // $2B/$EF..F1. The three records at $06:ECF4 select scripts
    // 2, 3 and 4 from assembly $79 after stripping the velocity flag.
    internal void InitializeIce(Vector origin, byte subtype, Func<ushort> draw)
    {
        Origin = origin;
        Counter = 0;
        VelocityX = Horizontal[(draw() & 14) >> 1];
        VelocityY = Vertical[(draw() & 14) >> 1];
        Animation = new IceDebrisAnimation();
        Animation.Set((byte)(subtype - 0xED));
    }

    [Serializable]
    private sealed class IceDebrisAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript[] Parts = Enumerable.Range(2, 3)
            .Select(i => new X2AnimationScript((ushort)(0xD8DB + 5 * i), [new(16, 0x80, (byte)i)], 0)).ToArray();
        protected override X2AnimationScript Script(byte id) => Parts[id - 2];
    }

    // Effect $37 uses the second directory, $06:ED48..ED6B. The same
    // subtype numbers in the first directory select unrelated graphics.
    internal void InitializeCrystal(Vector origin, byte subtype, Func<ushort> draw)
    {
        if (subtype is < 0x85 or > 0x8D) throw new ArgumentOutOfRangeException(nameof(subtype));
        Origin = origin;
        Counter = 0;
        VelocityX = Horizontal[(draw() & 14) >> 1];
        VelocityY = Vertical[(draw() & 14) >> 1];
        Animation = subtype <= 0x88 ? new CrystalDebrisAnimation() : new QuartzAnimation();
        Animation.Set((byte)(subtype - (subtype <= 0x88 ? 0x84 : 0x83)));
    }

    [Serializable]
    private sealed class CrystalDebrisAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript[] Parts = Enumerable.Range(1, 4)
            .Select(i => new X2AnimationScript((ushort)(0xF3B2 + 5 * i), [new(1, 0x80, (byte)i)], 0)).ToArray();
        protected override X2AnimationScript Script(byte id) => Parts[id - 1];
    }

    internal bool ReflectFromFloor(ushort floor)
    {
        if (floor == 0 || floor >= (ushort)Origin.Y.Floor()) return false;
        Origin += (0, floor - Origin.Y.Floor());
        VelocityY = (short)(unchecked((ushort)-VelocityY) >> 1);
        return true;
    }

    internal void InitializeSeaCanthller(Vector origin, byte subtype, Vector parentVelocity)
    {
        if (subtype is < 0x64 or > 0x66)
            throw new ArgumentOutOfRangeException(nameof(subtype));

        // $03:9778 inherits both velocity words. $01:F0BE skips the random
        // velocities for all three descriptors at $06:ECC8 (assembly $35).
        Origin = origin;
        Counter = 0;
        VelocityX = unchecked((short) (parentVelocity.X.RawValue >> 8));
        VelocityY = unchecked((short) -(parentVelocity.Y.RawValue >> 8));
        Animation = new SeaCanthllerDebrisAnimation();
        Animation.Set((byte) (0x0F - (subtype - 0x64)));
    }

    [Serializable]
    private sealed class SeaCanthllerDebrisAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript[] Poses = [Pose(13), Pose(14), Pose(15)];

        private static X2AnimationScript Pose(byte id)
        {
            // Each detached pose is a single looping entry in the body's
            // existing animation table, independent of the linked part timer.
            var data = SeaCanthller.Data.Art.OriginalAnimation;
            var cursor = new XSharp.Enemies.Common.Native.NativeSpriteAnimation();
            cursor.Set(data.Table, id, data.Read);
            return new(cursor.ScriptAddress, [new(cursor.Remaining, cursor.Flags, cursor.Frame)], 0);
        }

        protected override X2AnimationScript Script(byte id) => Poses[id - 13];
    }

    // $37/$34..36 use the alternate directory at $06:EE04.
    internal void InitializePararoidGlass(Vector origin, byte selector, Func<ushort> draw)
    {
        if (selector is < 0x34 or > 0x36)
            throw new ArgumentOutOfRangeException(nameof(selector));
        Origin = origin;
        Counter = 0;
        VelocityX = Horizontal[(draw() & 14) >> 1];
        VelocityY = Vertical[(draw() & 14) >> 1];
        Animation = new PararoidGlassAnimation();
        Animation.Set(selector switch { 0x34 => 15, 0x35 => 17, _ => 18 });
    }

    [Serializable]
    private sealed class PararoidGlassAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript[] Parts = Enumerable.Range(15, 4)
            .Select(i => new X2AnimationScript((ushort)(0xAC96 + 5 * (i - 15)),
                [new(16, 0x80, (byte)(i + 38))], 0)).ToArray();
        protected override X2AnimationScript Script(byte id) => Parts[id - 15];
    }

    internal void InitializePararoid(Vector origin, byte subtype, short horizontal, short upward)
    {
        if (subtype is < 3 or > 5)
            throw new ArgumentOutOfRangeException(nameof(subtype));
        Origin = origin;
        Counter = 0;
        VelocityX = horizontal;
        VelocityY = upward;
        Animation = new PararoidDebrisAnimation();
        Animation.Set(subtype);
    }

    internal bool Step(int cameraX, int cameraY, int gravity = 48)
    {
        Counter = unchecked((byte) (Counter + 1));
        if (unchecked((ushort) (Origin.X.Floor() - cameraX + 64)) >= 384 ||
            unchecked((ushort) (Origin.Y.Floor() - cameraY + 64)) >= 352)
            return false;
        VelocityY = unchecked((short) (VelocityY - gravity));
        Origin = new Vector(Coordinate((Origin.X.RawValue >> 8) + VelocityX),
            Coordinate((Origin.Y.RawValue >> 8) - VelocityY));
        Animation.Advance();
        return true;
    }

    // F0DF caches native slot parity; F127..F138 alternates draw requests.
    // D859 applies the tighter draw window after flight, independently of D813 removal.
    internal bool RequestsDraw(ushort slotAddress, int cameraX, int cameraY)
    {
        return ((Counter & 1) != (((slotAddress - 0x1818) >> 5) & 1)) &&
        InsideDrawWindow(cameraX, cameraY);
    }

    internal bool InsideDrawWindow(int cameraX, int cameraY)
    {
        return unchecked((ushort) (Origin.X.Floor() - cameraX + 32)) < 320 &&
        unchecked((ushort) (Origin.Y.Floor() - cameraY + 16)) < 256;
    }

    // The engine's fixed point is signed. Sign-extend native 24-bit position
    // before converting so a particle just above Y=0 remains at a negative Y.
    private static FixedSingle Coordinate(int value)
    {
        return FixedSingle.FromSubpixels(value << 8 >> 8);
    }

    [Serializable]
    private sealed class GarakutaDebrisAnimation : X2AnimationCursor
    {
        // $06:EBD4..EBE3: graphics 1D, group 1F, selectors 4..7.
        private static readonly X2AnimationScript[] Parts =
        [
            new(0xB33B, [new(1, 0x80, 9)], 0), new(0xB340, [new(1, 0x80, 10)], 0),
            new(0xB345, [new(1, 0x80, 11)], 0), new(0xB34A, [new(1, 0x80, 12)], 0)
        ];
        protected override X2AnimationScript Script(byte id)
        {
            return Parts[id - 4];
        }
    }

    [Serializable]
    private sealed class SlidameDebrisAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript Body = new(0xA6CC, [new(1, 0x80, 26)], 0);
        private static readonly X2AnimationScript Side = new(0xA6D1, [new(1, 0x80, 27)], 0);
        protected override X2AnimationScript Script(byte id)
        {
            return id == 10 ? Body : Side;
        }
    }

    [Serializable]
    private sealed class PararoidDebrisAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript Small = new(0xAFFA, [new(16, 0x80, 47)], 0);
        private static readonly X2AnimationScript Medium = new(0xAFFF, [new(16, 0x80, 48)], 0);
        private static readonly X2AnimationScript Large = new(0xB004, [new(16, 0x80, 49)], 0);
        protected override X2AnimationScript Script(byte id)
        {
            return id switch
            {
                3 => Small,
                4 => Medium,
                _ => Large
            };
        }
    }
}
