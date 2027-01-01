using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // X2 US $00:CFA1 dispatches sixteen scenery records. $03:EA56
    // suppresses duplicate type $16 owners before enabling the scroll.
    private static ushort X2ScrollSlot(ReadOnlySpan<byte> ram)
    {
        if (ram.Length < 8192 || ram[0x1FAD] != 8) return 0;
        ushort found = 0;
        for (ushort offset = 0x1518; offset < 0x1818; offset += 48)
        {
            var slot = ram.Slice(offset, 48);
            if (slot[0] == 0 || slot[10] != 0x16) continue;
            if (found != 0 || slot[1] is not (0 or 2)) return 0;
            found = offset;
        }
        return found;
    }

    // These two exported controllers represent a single source actor.
    // Leave independent map effects and menu layouts on their own clocks.
    private (BackgroundScroll Scroll, ScreenShake Shake) X2ScrollControllers()
    {
        var scroll = Entities.OfType<BackgroundScroll>().FirstOrDefault(IsX2Scroll);
        return (scroll, Entities.OfType<ScreenShake>().FirstOrDefault(IsX2ScrollShake));
    }

    private bool IsX2Scroll(BackgroundScroll s) =>
        s.Alive && !s.MarkedToRemove && s.Enabled && !IsInterfaceEntity(s) &&
        s.CheckpointHorizontalOrigin && s.SampleBeforeCameraUpdate &&
        s.CameraScale == new Vector(0, 0.5f) && s.Speed == new Vector(1, 0) &&
        s.WrapSize == new Vector(8192, 0);

    private bool IsX2ScrollShake(ScreenShake s) =>
        s.Alive && !s.MarkedToRemove && s.Enabled && !IsInterfaceEntity(s) &&
        s.UseSourceLogicClock && !s.AffectBackground && s.ClockOffset == 0 &&
        s.RepeatInterval == 64 && s.MaximumPlayerX == 0xF00 && s.Duration == 32 &&
        s.DurationVariationMask == 31 && s.Period == 1 && s.Amplitude == new Vector(2, 0);

    // $03:EA61 initializes BG2 on the first teleport pass. Only subsequent
    // scenery visits advance it or request a shake. $1F25 excludes this
    // actor while the door owns the player, but $00:E104 still runs.
    internal bool HoldX2Scenery(Entity actor) =>
        CurrentGame == OriginalGame.X2 && CurrentStage == 8 && !Editing &&
        !DyingEffectActive && !respawning &&
        (Player is not { Alive: true, CrossingBossDoor: false } || HoldingX2DefeatScenery) &&
        (actor is BackgroundScroll scroll && IsX2Scroll(scroll) ||
         actor is ScreenShake shake && IsX2ScrollShake(shake));

    // $2A:BFF5 arms the restricted pass after this visit's $03:EA92.
    // Only the following sixty visits omit the type $16 actor.
    private bool HoldingX2DefeatScenery => FreezingSprites && FreezingSpritesFrameCounter > 0 &&
        freezingSpriteExceptions.Any(s => s is Boss { UsesX2Defeat: true });

    // READY, $D2=6 retry and $D2=8 victory omit the gameplay RNG call.
    // $00:99E8 still runs $00:CE8C and the individual actor dispatchers.
    private bool HoldX2GameplayDraw => CurrentGame == OriginalGame.X2 && !Editing &&
        Player is { Dying: true } or { Alive: false, Spawning: false } or { X2VictoryActive: true };

    private void AdvanceX2DeathClock()
    {
        // $00:998A increments $09CC in addition to $00:CE8C. The normal
        // frame step already accounted for one. The player can retire
        // before the last wait, so keep the phase on the room camera.
        if (Camera == null) return;
        Camera.X2RetryClock = unchecked((byte)(ILogicClockSource.GetTick(Camera) + 1));
        AlignX2LogicClock(Camera.X2RetryClock);
    }

    internal void FinishX2Ready()
    {
        // The legacy banner queues the player on its last update.
        // The ordinary X2 opening calls these visits separately.
        RNG.NextValue();
        AdvanceX2StationaryVisit(2);
    }

    internal void AdvanceX2StationaryVisit(int visit)
    {
        RNG.NextValue();
        AlignX2LogicClock(unchecked((byte)(Camera.X2RetryClock + visit)));
        if (visit == 2) AdvanceX2OpeningScenery();
    }

    // $00:E104/E135 update the foreground before the column scan. Gator's
    // $16 scenery, crystal impacts, chassis landings and the rocket use the
    // native scroll registers. Ordinary visual effects stay out of this pass.
    internal Vector X2EventCameraPulse()
    {
        if (CurrentGame != OriginalGame.X2 || Editing || aliveEntities is null)
            return Vector.NULL_VECTOR;
        foreach (var entity in aliveEntities)
        {
            if (!entity.Alive || entity.MarkedToRemove || IsInterfaceEntity(entity)) continue;
            if (entity is ICameraShakeSource { PublishesEventScroll: true, CameraShakeActive: true } pulse)
                return pulse.CameraShakeOffset;
            if (CurrentStage == 8 && entity is ScreenShake shake && IsX2ScrollShake(shake))
                return shake.CameraShakeOffset;
        }
        return Vector.NULL_VECTOR;
    }

    // A native transition can own the ordinary tracking registers
    // long after its entrance has left the camera. Resolve the same
    // receiver as the marker and require the renderer to select it.
    private BackgroundFollow X2TransitionOwner(ReadOnlySpan<byte> ram)
    {
        bool playing = ram[0x9D9] == 2 && ram[0xD0..].StartsWith<byte>([2, 4, 4, 0]);
        bool ready = ram[0xD3] == 1 && X2StageOpening.ReadRemaining(ram) > 0;
        if (customLevel?.NativePaletteWrites != true || !(playing || ready) || ram[0x1F3A] != 0 ||
            BackgroundLayout.FindScroll() is not BackgroundFollow { BackgroundVisible: true, TransitionHeld: false } follow)
            return null;
        return Entities.OfType<BackgroundTransition>().Any(marker =>
            marker.SpawnOnCameraColumn && marker.FollowMode == BackgroundFollowMode.Half &&
            !IsInterfaceEntity(marker) && ReferenceEquals(marker.FindBackground(), follow)) ? follow : null;
    }

    internal Vector RestoreX2Scenery(ReadOnlySpan<byte> ram)
    {
        if (CurrentGame != OriginalGame.X2 || ram.Length < 8192) return Vector.NULL_VECTOR;
        // $00:DEDC snapshots the current BG2 coordinates before the next
        // mode-two update. Restore them once, including an unfinished catch-up.
        if (ram[0x1FAD] == CurrentStage && ram[0x1E99] == 2 && ram[0x1EAA] == 0)
        {
            var transitionOwner = X2TransitionOwner(ram);
            foreach (var follow in Entities.OfType<BackgroundFollow>())
                if (follow.Alive && !follow.MarkedToRemove && !IsInterfaceEntity(follow) &&
                    (follow.X2CheckpointTracking || ReferenceEquals(follow, transitionOwner)))
                    follow.RestoreX2Tracking(
                        new Vector(BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E9D..]),
                            BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1EA0..])),
                        new Vector(BinaryPrimitives.ReadInt16LittleEndian(ram[0x1EA2..]),
                            BinaryPrimitives.ReadInt16LittleEndian(ram[0x1EA4..])));
        }
        RestoreX2OpeningHeart(ram);
        RestoreX2Bg3ScrollSlot(ram);
        var pulse = RestoreX2GatorScenery(ram);
        RestoreX2ScrollHistory(ram, pulse);
        return pulse;
    }

    private void RestoreX2ScrollHistory(ReadOnlySpan<byte> ram, Vector pulse)
    {
        // The follow mode's saved origin can differ from the new position
        // on either axis, including a pulse published on the previous tick.
        // During stage setup $00:E5F7 / $00:E603 already published the
        // checkpoint to both previous registers. Tracking starts later.
        bool setup = ram[0x1E59] == 0 && ram[0xD0..].StartsWith<byte>([2, 4, 2]) && ram[0xD3] <= 1;
        Vector? previous = (ram[0x1E59] == 2 || setup) && Camera?.Width == 256
            ? new Vector(BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E7A..]),
                BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E7C..]))
            : null;
        Camera?.RestoreX2Scroll(previous, pulse);
    }

    private Vector RestoreX2GatorScenery(ReadOnlySpan<byte> ram)
    {
        if (CurrentStage != 8) return Vector.NULL_VECTOR;
        ushort address = X2ScrollSlot(ram);
        if (address == 0) return Vector.NULL_VECTOR;
        var (scroll, shake) = X2ScrollControllers();

        // $00:CFA1 shares these sixteen records with pickups. Restore just
        // the scroll owner, even at READY before the first item dispatch.
        // The shake controller is the second half of that same record.
        if (UseOriginalObjectSlots && scroll is { CameraEventSlotAddress: 0 })
        {
            var objects = SnesObjectPoolController.GetOrCreate(this, 0x1518, 48, 16);
            if (objects.Pool.UsesNativeSlots)
            {
                objects.Pool.RestoreVacantRecords(ram[..8192]);
                objects.TryRestoreUntilDeath(scroll, address, ram.Slice(address, objects.SlotSize));
            }
        }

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
        shake?.AdvanceCycle(teleport: true);
        if (shake != null) RefreshEntityCameraShake();
    }
}
