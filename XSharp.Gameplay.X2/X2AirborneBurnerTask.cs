using XSharp.Engine.Parity;
using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

/// <summary>
/// $08:B6E7 release and $02:B04C of one carried Speed Burner on dry terrain.
/// The caller owns the other actor pools. The weapon runs after the
/// player and arms the next player visit through +$A3.
/// </summary>
internal sealed class X2AirborneBurnerTask
{
    private readonly X2SpeedBurnerAuraControl aura = new();
    private readonly X2SpriteGraphicsControl graphics = new();
    private bool retiring;
    internal X2SpeedBurnerDashControl Dash { get; } = new();
    internal bool Active => aura.Alive || retiring;
    internal bool CanDamage => aura.CanDamage;
    // The host supplies the first free weapon slot. Each preceding
    // occupied entry executes one extra allocation loop in the player.
    private readonly SnesObjectSlot slot;
    internal SnesObjectSlot ReleasedSlot => !Active ? slot :
        throw new InvalidOperationException("The Speed Burner still holds its slot.");
    internal int SearchMasterCycles => 174 * ((slot.Address - 0x10D8) / 64);
    internal X2ArmFlightActor? Carrier { get; private set; }
    internal X2Cx4SpriteRecord? Sprite => Carrier is { Submitted: true } part ? part.Sprite : null;
    internal int HandlerMasterCycles { get; private set; }
    internal X2NmiAudioState Audio { get; private set; }

    internal X2AirborneBurnerTask(SnesObjectSlot slot)
    {
        if (slot.Address is < 0x10D8 or >= 0x1318 || ((slot.Address - 0x10D8) & 63) != 0)
            throw new ArgumentOutOfRangeException(nameof(slot));
        this.slot = slot;
    }

    // $1F25 selects the held scan before the heart handler. Neither
    // the animation nor the contact toggle changes on a resubmission.
    internal void Hold()
    {
        if (Carrier is not { Submitted: true } || !aura.Alive || retiring)
            throw new InvalidOperationException("Expected a visible carried Speed Burner.");
        Audio = default;
        HandlerMasterCycles = 0;
    }

    // $05:A1AA. The empty-looking third pose still requests the
    // first pair of transfers. No tile data enters the timing queue.
    internal static IReadOnlyList<X2SpriteTileTransfer> EntryTransfers(byte image) => image switch
    {
        0 or 2 => [new(128, 0x62A0, 0x2B88A0, 448), new(128, 0x63A0, 0x2B8A60, 416)],
        1 => [new(128, 0x62A0, 0x2B8C00, 448), new(128, 0x63A0, 0x2B8DC0, 448)],
        _ => throw new NotSupportedException("Unknown X2 Speed Burner transfer.")
    };

    internal X2PlayerDispatchState Visit(X2PlayerDispatchState player, X2GraphicsTransferQueue queue,
        ReadOnlySpan<byte> bank05)
    {
        Audio = default;
        if (retiring)
        {
            // $02:B04C state $0A clears the two projectile counts.
            retiring = false;
            Carrier = null;
            HandlerMasterCycles = 502 + 42;
            return player with
            {
                Arm = player.Arm with { Charged7D = 0 },
                Shot = player.Shot with { Active35 = 0 }
            };
        }

        bool first = !aura.Alive;
        bool advance = first || aura.Remaining == 1;
        if (first)
        {
            // The owner has completed its jump or kick displacement.
            aura.Begin(submerged: false);
            graphics.Reset(0xFF);
            HandlerMasterCycles = 6760 + 42;
            player = player with { Arm = player.Arm with { Charged7D = 1 } };
            Audio = new(true, true, 3);
        }
        else
        {
            if (Dash.SoundRequested)
                Audio = new(true, true, 0x3A);
            bool loop = aura.LoopMarker;
            aura.Step(player.Mode == 0x5E, submerged: false, frame: 0);
            if (!aura.Alive)
            {
                // +$30 is already clear. Retain the weapon for one
                // more scan but do not draw it or perform another hit.
                retiring = true;
                HandlerMasterCycles = 9566 + 42;
                queue.Video?.StageBuster();
                queue.RequestPalette();
                queue.RestoreWeaponPage();
                Carrier = Carrier!.Value with
                {
                    HandlerMasterCycles = HandlerMasterCycles, InhibitContact = true, Submitted = false
                };
                return player;
            }
            // $C673 advances the pending flag only at countdown expiry.
            // $B125 restores the row for phase 0 or loads it for phases 1/2.
            HandlerMasterCycles = 2406 + 42;
            if (advance)
            {
                // Substitute the palette and tile uploads for their
                // shorter no-change branches in the ordinary visit.
                HandlerMasterCycles += 574 + (loop ? 108 : 0);
                HandlerMasterCycles += (aura.PalettePhase == 0 ? 5296 : 5372) - 140;
                HandlerMasterCycles += 3044 - 230;
                if (aura.PalettePhase == 0)
                    queue.Video?.StageBuster();
                else
                    queue.Video?.StageProgram((ushort)(2 * (0x13 + aura.PalettePhase)), 0x10);
                queue.RequestPalette();
            }
        }
        if (advance && bank05.IsEmpty)
        {
            if (graphics.CachedFrame != aura.Image)
            {
                queue.Append(EntryTransfers(aura.Image));
                graphics.Reset(aura.Image);
            }
        }
        else if (advance)
        {
            var frame = graphics.Step((byte)(aura.Image | 128), false, 0x02, 0xA1AA, 0, bank05);
            queue.Append(frame.Transfers);
        }
        // The carrier copies the owner's integer words. Its own fractions
        // survive the copy and the last visit without a submission.
        Carrier = new X2ArmFlightActor(slot.Address, 0, 0,
            (player.Motion.XRaw & ~255) | slot.FractionX, (player.Motion.YRaw & ~255) | slot.FractionY,
            0, 0, 0, aura.Remaining, aura.Image, (byte)((player.Flags11 & 0x70) | 6),
            HandlerMasterCycles, true) { Group = 0x26, TilePage = 2, InhibitContact = !CanDamage };
        return player;
    }
}

public static partial class X2PlayerDispatchWorkPlanner
{
    // $BBD1 copies the last charge row before clearing both stock markers.
    // $BD44 restores the ordinary row. $B6E7 finds the first $10D8 slot.
    internal static X2PlayerDispatchWork ReleaseAirborneBurner(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile,
        X2BusterChargeControl charge, X2GraphicsTransferQueue queue, X2AirborneBurnerTask task)
    {
        var before = charge.Snapshot;
        bool right = (player.Flags11 & 0x40) != 0;
        bool live = player is { Shot: { Timer50: 255, Active35: 0 },
            Arm: { Weapon33: 0x10, Active7E: 0 or 64, TriggerA5: <= 1, Charged7D: 0 } } &&
            player.ArmCharge == before;
        if (player is not ({ Mode: 6, Substate: 2 } or { Mode: 0x10, Substate: 4 }) ||
            player is not { Contacts2B: 0, Descriptor20: 0xA153 } ||
            before is not { Phase: 8 or 10, PaletteLevel: 1, PaletteTimer: 1 or 2, FirstStored: 1 or 2 } ||
            before.FirstStored != before.SecondStored || (!live && (player.Shot != default || !HasOnlyChargeFlag(player.Arm))) ||
            player.Motion.VelocityY < 0 || input.Pressed != 0 ||
            (input.Held & ~Dash) != (JumpButton | (right ? Right : Left)))
            throw new NotSupportedException("Expected a stored Speed Burner release on a free rise or wall kick.");
        var work = MeasureNormal(live ? player with { Shot = default, Arm = default } : player, input, readTile);
        // Replace the no-charge $BBD1 call and the no-shot branch already
        // included in MeasureNormal. The allocator scans the weapon pool.
        int clocks = work.IntrinsicMasterCycles + (7804 - 900) + (4256 - 46) + task.SearchMasterCycles;
        if (before.PaletteTimer == 1)
        {
            clocks += 5502 - (before.PaletteIndex & 2);
            queue.RequestChargePalette();
        }
        charge.StepSpecial(false, false, frozen: false, canFire: true, arms: true);
        queue.ApplyArmDisplay(default, restore: true);
        queue.Append(work.Transfers);
        var after = charge.Snapshot;
        var launched = work.Player with
        {
            Shot = new(255, after.Counter, after.Phase, 1),
            Arm = work.Player.Arm with { Weapon33 = 0x10, PaletteSelector82 = after.PaletteIndex,
                Active7E = 0x40, Direction69 = (byte)(right ? 64 : 0) }
        };
        return work with { Player = launched, IntrinsicMasterCycles = clocks };
    }

    internal static X2PlayerDispatchWork MeasureAirborneBurner(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile, X2SpeedBurnerDashControl dash)
    {
        var motion = player.Motion;
        bool right = (player.Flags11 & 0x40) != 0;
        bool entering = player is { Mode: 6, Substate: 2 } or { Mode: 0x10, Substate: 4 };
        bool recovering = player is { Mode: 0x56, Substate: 0 };
        bool groundRecovery = player is { Mode: 0x20, Substate: 0, Contacts2B: 4 };
        int contacts = player.Contacts2B | player.Contact2C;
        bool grounded = (contacts & 4) != 0;
        bool blocked = (contacts & (right ? 1 : 2)) != 0;
        bool reverse = (input.Held & (right ? Left : Right)) != 0;
        int direction = input.Held & (Right | Left);
        if ((!entering && !recovering && !groundRecovery && player is not { Mode: 0x5E, Substate: 1 }) ||
            player.Arm is not { Weapon33: 0x10, Charged7D: 1 } || player.Shot.Active35 != 1 ||
            (contacts & ~7) != 0 || (input.Pressed & ~input.Held) != 0 || direction == (Right | Left) ||
            (input.Pressed & Dash) != 0 && (!player.AirDashEquipped || entering || groundRecovery || recovering) ||
            (input.Held & ~(JumpButton | Dash | Left | Right | FireButton)) != 0 || motion.SurfaceDrift != 0 ||
            readTile((ushort)(motion.XRaw >> 8), unchecked((ushort)((motion.YRaw >> 8) + 8))) == 0x0E)
            throw new NotSupportedException("Expected the dry airborne Speed Burner or its first recovery visit.");

        // Normal $9428..95CB with the +$35 and +$7D gates. $C52E and
        // $BAE7 still run while the direction and tap windows count down.
        var timers = player.Timers;
        int clocks = 4340 + Facing(motion.VelocityX, player.Slope2E, right) + 286 + 560;
        clocks += DirectionTimers(ref timers, direction, right, input.Pressed);
        // The totals below use the complete $95CB call. Remove the JSL
        // already covered by the common entry work.
        clocks += 996 + 148 + 500 + 116 - 62;
        if ((input.Pressed & FireButton) != 0)
            clocks += 46; // $BBD1 observes a new trigger during the active shot.
        if ((input.Pressed & Dash) != 0)
            clocks += 710; // $BB65 observes an equipped dash on this action.
        var animation = new X2PlayerAnimationClock();
        ulong slots = input.SmallSlots;
        int? spark = null;
        IReadOnlyList<X2SpriteTileTransfer> transfers;
        if (groundRecovery)
        {
            // $9D85 restores the regular descriptor. A fresh jump at
            // $9DBB precedes the branch on held direction.
            // $9611..$9D85 and the common $947E tail, excluding
            // the shared dispatch already counted.
            clocks += 128 + 1760 - 222;
            player = player with { DamageGate8A = 0 };
            clocks += RecoverDash(ref player, ref motion, ref timers, direction, animation,
                out int animationEntry, (input.Pressed & JumpButton) != 0);
            clocks += Animate(animation, player.CachedFrame, animationEntry, out transfers);
        }
        else if (recovering)
        {
            // $56 loads script $60 without advancing it, then leaves $08
            // for the next dispatch. The old air speed remains in +$5C.
            animation.Set(0x60);
            clocks += 4586 - 502 + LoadFrame(animation, player.CachedFrame, out transfers);
            timers = timers with { StepTime = 7 };
            motion = motion with { VelocityX = 0, VelocityY = 0 };
            player = player with { Mode = 8, Substate = 0, Descriptor20 = 0xA153, FallFlags87 = 4, DamageGate8A = 0 };
        }
        else
        {
            if (entering)
            {
                // $AD01 sets the high byte of +$1C and loads the dash pose.
                dash.Begin(false, right, motion.VelocityY);
                timers = timers with { DustCount = 0 };
                animation.Set(0x5C);
                clocks += 3480 + (right ? 0 : 18);
            }
            else
            {
                animation.ImportInitialState(player.Animation.ScriptAddress, player.Animation.Remaining,
                    player.Animation.FrameFlags);
                if (!dash.Active || dash.Timer != timers.DashTime)
                    throw new InvalidOperationException("Missing the active Speed Burner timer.");
            }
            // $AD27 BIT $04 compares contacts to the low X fraction.
            if ((contacts & motion.XRaw) != 0)
                clocks += 24; // STZ +$2F
            dash.Step(new(grounded, blocked, reverse, false));
            if (entering)
            {
                // Even an immediate cancellation retains the speed,
                // countdown and invulnerability from $AD01.
                motion = motion with { VelocityX = (short)(dash.Velocity.X.RawValue >> 8),
                    VelocityY = (short)-(dash.Velocity.Y.RawValue >> 8), AirSpeed = X2SpeedBurnerDashControl.Speed };
                player = player with { Descriptor20 = 0xB045, DashBoost55 = 16, DamageGate8A = 128 };
            }
            timers = timers with { DashTime = dash.Timer };
            player = player with { Mode = (byte)(dash.Active ? 0x5E : grounded ? 0x20 : 0x56),
                Substate = (byte)(dash.Active ? 1 : 0) };
            if (blocked || reverse)
            {
                // $AD39 or $AD45 branches to $AD47 before the X
                // integrator, decrement, spark and animation advance.
                clocks += (blocked ? 202 : 310) + (right ? 0 : blocked ? 10 : 20);
                clocks += (grounded ? 2068 : 2040) - 42;
                transfers = [];
                if (entering)
                    clocks += LoadFrame(animation, player.CachedFrame, out transfers);
            }
            else
            {
                // $AD4C moves horizontally even on the visit where +$52
                // underflows. That visit branches to $BA79 before the spark.
                short dx = (short)(dash.Motion.X.RawValue >> 8);
                motion = motion with { XRaw = (motion.XRaw + dx) & 0xFFFFFF };
                clocks += 3238 - 502 + (right ? 0 : 26);
                if (dash.Active)
                {
                    clocks += DashSpark(animation, ref slots, out spark);
                    clocks += Animate(animation, player.CachedFrame, 62, out transfers);
                }
                else
                {
                    clocks += 168 + (grounded ? 28 : 0); // $AD47, $BA79.
                    transfers = [];
                }
            }
        }
        player = player with { Motion = motion, Timers = timers, Animation = animation.State,
            CachedFrame = (byte)(animation.State.FrameFlags & 127), Contact2C = 0 };
        return new(clocks, player, slots, null, spark, transfers) { RefreshArmor = entering };
    }
}

public sealed partial class X2NormalGameplayClock
{
    internal X2PlayerDispatchWork DispatchAirborneBurner(X2AirborneBurnerTask task, ulong smallSlots,
        Func<ushort, ushort, byte> readTile, X2BusterChargeControl charge, bool arms, ReadOnlySpan<byte> bank05)
    {
        if (bank05.Length != 0x8000)
            throw new NotSupportedException("Expected the X2 Speed Burner transfer bank.");
        return DispatchEntryBurner(task, smallSlots, readTile, charge, arms, bank05);
    }

    internal X2PlayerDispatchWork DispatchEntryBurner(X2AirborneBurnerTask task, ulong smallSlots,
        Func<ushort, ushort, byte> readTile, X2BusterChargeControl charge, bool arms, ReadOnlySpan<byte> bank05 = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        ArgumentNullException.ThrowIfNull(charge);
        if (!arms || selectedWeapon != 0x10 || selectedEnergy is not byte energy ||
            !task.Active && (energy & 0x3F) < 2)
            throw new NotSupportedException("Expected the equipped X2 Speed Burner and arm upgrade.");
        Start(X2NormalGameplayPhase.Player);
        bool held = heldSubstateA6.HasValue && lockedFall.Lock6E != 0;
        if (!held)
        {
            previousX = X;
            previousY = Y;
        }
        Charge(held ? X2MainActorWorkPlanner.HeartEntryMasterCycles : X2MainActorWorkPlanner.NormalEntryMasterCycles);
        LogicCounter = unchecked((byte)(LogicCounter + 1));
        var input = new X2PlayerDispatchInput(Held, Pressed, LogicCounter, smallSlots, Seed);
        X2PlayerDispatchWork work;
        if (held)
        {
            if (lockedFall.Previous6A != 0x5E || heldSubstateA6 != 1)
                throw new NotSupportedException("Expected the held X2 Speed Burner dash.");
            task.Hold();
            work = X2PlayerDispatchWorkPlanner.MeasureHeartPause(Player, input, ref lockedFall, heldLowHealth);
        }
        else if (!task.Active)
        {
            work = X2PlayerDispatchWorkPlanner.ReleaseAirborneBurner(Player, input, readTile, charge, Loader.Queue, task);
            // The HUD removes the dirty bit on this display.
            selectedEnergy = weaponStock[selectedWeapon] = (byte)((energy - 2) & 127);
        }
        else
        {
            // $08:962B restores the saved substate after initialization,
            // skipping $AD01 and preserving the original dash countdown.
            bool resume = heldSubstateA6.HasValue;
            if (resume)
            {
                if (Player.Mode != 0x18 || (Player.Arm.TriggerA5 & 128) == 0 || heldSubstateA6 != 1 ||
                    lockedFall is not { Previous6A: 0x5E, ActionA3: 0xDE, Lock6E: 0 })
                    throw new NotSupportedException("Expected a pending Speed Burner dash after a heart grant.");
                Player = Player with { Mode = lockedFall.Previous6A, Substate = heldSubstateA6.Value,
                    Arm = Player.Arm with { TriggerA5 = (byte)(Player.Arm.TriggerA5 & 127) } };
                heldSubstateA6 = null;
                lockedFall = lockedFall with { ActionA3 = 0 };
            }
            work = X2PlayerDispatchWorkPlanner.MeasureAirborneBurner(Player, input, readTile, task.Dash);
            if (resume)
                work = work with { IntrinsicMasterCycles = work.IntrinsicMasterCycles + 588 };
            Loader.Queue.Append(work.Transfers);
        }
        Charge(work.IntrinsicMasterCycles);
        if (work.RefreshArmor) pendingArmor = activeArmor;
        Player = held ? work.Player : task.Visit(work.Player, Loader.Queue, bank05);
        Phase = X2NormalGameplayPhase.Terrain;
        return work;
    }
}
