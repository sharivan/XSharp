using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // X2 US $00:CFA1 dispatches sixteen scenery records. $03:EA56
    // suppresses duplicate type $16 owners before enabling the scroll.
    private static bool HasX2ScrollActor(ReadOnlySpan<byte> ram)
    {
        if (ram.Length < 8192 || ram[0x1FAD] != 8) return false;
        bool found = false;
        for (int offset = 0x1518; offset < 0x1818; offset += 48)
        {
            var slot = ram.Slice(offset, 48);
            if (slot[0] == 0 || slot[10] != 0x16) continue;
            if (found || slot[1] is not (0 or 2)) return false;
            found = true;
        }
        return found;
    }

    // These two exported controllers represent a single source actor.
    // Leave independent map effects and menu layouts on their own clocks.
    private (BackgroundScroll Scroll, ScreenShake Shake) X2ScrollControllers()
    {
        var scroll = Entities.OfType<BackgroundScroll>().FirstOrDefault(s =>
            s.Alive && !s.MarkedToRemove && s.Enabled && !IsInterfaceEntity(s) &&
            s.CheckpointHorizontalOrigin && s.SampleBeforeCameraUpdate &&
            s.CameraScale == new Vector(0, 0.5f) && s.Speed == new Vector(1, 0) &&
            s.WrapSize == new Vector(8192, 0));
        var shake = Entities.OfType<ScreenShake>().FirstOrDefault(s =>
            s.Alive && !s.MarkedToRemove && s.Enabled && !IsInterfaceEntity(s) &&
            s.UseSourceLogicClock && !s.AffectBackground && s.ClockOffset == 0 &&
            s.RepeatInterval == 64 && s.MaximumPlayerX == 0xF00 && s.Duration == 32 &&
            s.DurationVariationMask == 31 && s.Period == 1 && s.Amplitude == new Vector(2, 0));
        return (scroll, shake);
    }

    internal Vector RestoreX2Scenery(ReadOnlySpan<byte> ram)
    {
        if (CurrentGame != OriginalGame.X2 || CurrentStage != 8 || !HasX2ScrollActor(ram))
            return Vector.NULL_VECTOR;
        var (scroll, shake) = X2ScrollControllers();

        // $03:EA6E seeds the integer X from BG2, not the placement. $03:EA95
        // samples camera Y before following the player. The saved Y can thus
        // differ from half the foreground Y in the very same snapshot.
        int x = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E9D..]);
        int y = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1EA0..]);
        scroll?.RestoreScroll(new Vector(x, 0), new Vector(0, y));

        if (shake == null) return Vector.NULL_VECTOR;
        shake.StopShake();
        // $08:DF90 arms the horizontal axis only. The foreground coordinate
        // includes a pulse already applied by $00:E104. Remove it once from
        // tracking space and keep it active for display, including phase zero.
        if ((ram[0x1E88] & 1) != 0 && ram[0x1E89] is > 0 and <= 63 &&
            ram[0x1E8E] == 1 && ram[0x1E90] == 1 && ram[0x1E92] == 2)
            shake.RestorePulse(ram[0x1E89], ram[0x1E90], (ram[0x1E94] & 128) != 0);
        RefreshEntityCameraShake();
        return shake.CameraShakeOffset;
    }

    internal void AdvanceX2OpeningScenery()
    {
        if (CurrentGame != OriginalGame.X2 || CurrentStage != 8) return;
        // The first teleport dispatch only initializes the slot ($03:EA61).
        // The second calls $03:EA7B before the regular controller loop starts.
        var (scroll, shake) = X2ScrollControllers();
        scroll?.AdvanceScroll();
        shake?.AdvanceCycle();
        if (shake != null) RefreshEntityCameraShake();
    }
}
