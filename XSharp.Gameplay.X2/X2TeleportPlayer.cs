using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

/// <summary>Two disjoint portions of a visit. Actors run between the player
/// entry and the terrain pass, so the caller must charge them separately.</summary>
internal readonly record struct X2TeleportVisit(int IntrinsicMasterCycles, int RequestedYRaw,
    X2GraphicsTransferQueue Queue, X2LatePlayerWork Terrain);

/// <summary>
/// Healthy right-facing ordinary spawn, after $08:9428 has installed $22.
/// The early action sees the last floor result. The late pass then tests
/// the newly requested position against the caller's foreground.
/// </summary>
internal sealed class X2TeleportPlayer
{
    private readonly ushort inventory;
    private readonly X2PlayerAnimationClock animation = new();
    private readonly X2BusterChargeControl charge = new();
    private X2PlayerDispatchTimers timers;
    private readonly ushort x;

    internal int YRaw { get; private set; }
    internal byte Skip { get; private set; }
    internal byte Contacts { get; private set; }
    internal byte Weapon { get; private set; }
    internal byte Action { get; private set; } = 0x22;
    internal byte Step { get; private set; }
    internal X2PlayerAnimationState Animation => animation.State;
    internal X2PlayerDispatchTimers Timers => timers;
    internal SnesBusterChargeControl.State Charge => charge.Snapshot;

    internal X2TeleportPlayer(X2SpawnDispatch first, ushort inventory, ushort x, int yRaw, byte skip)
    {
        if ((uint)yRaw > 0xFFFFFF) throw new ArgumentOutOfRangeException(nameof(yRaw));
        this.inventory = inventory;
        this.x = x;
        YRaw = yRaw;
        Skip = skip;
        Weapon = first.Weapon;
        var cell = first.Animation;
        animation.ImportInitialState(cell.ScriptAddress, cell.Remaining, cell.FrameFlags);
    }

    // $08:A628 has cleared the action but has not yet executed the
    // standing initializer. The last teleport pose and its speed are
    // consumed on the next call. The material comes from the late pass.
    internal X2PlayerDispatchState Landed(byte material)
    {
        if (Action != 0 || Step != 0 || (Contacts & 4) == 0)
            throw new InvalidOperationException("Expected a completed grounded teleport.");
        if (X2SpawnDispatch.FireWork(Weapon, 0x4000) != 0)
            throw new NotSupportedException("Repeat and active weapon gates require their own input pass.");
        return Pose(material);
    }

    internal X2PlayerDispatchState Pose(byte material)
    {
        // $08:A5E7 installs the speed on the first action dispatch.
        // $08:C314 bypasses the terrain pass while +$64 is nonzero.
        // The first dry-air pass at $D22A supplies the gravity byte.
        short velocityY = Action == 0x22 && Step == 0 ? (short)0 : (short)-0x800;
        byte gravity = Skip == 0 ? (byte)0x40 : (byte)0;
        return new(new(x << 8, YRaw, 0, velocityY, 0, -0x580, gravity),
            timers, Animation, (byte)(Animation.FrameFlags & 127),
            Action, Step, 0xA153, 0x62, Contacts, material, Ladder: new(0, Skip));
    }

    internal X2TeleportVisit Visit(X2MainControllerWork input, ReadOnlySpan<byte> bank06,
        Func<ushort, ushort, byte> readTile, X2GraphicsTransferQueue? queue = null)
    {
        ArgumentNullException.ThrowIfNull(readTile);
        if (Action != 0x22) throw new InvalidOperationException("Teleport already returned.");
        if ((input.Pressed & 0x4000) != 0 || Charge.Phase > 4 ||
            Charge.Phase == 4 && (Charge.Counter >= 79 || (input.Held & 0x4000) == 0 || (input.Pressed & 0x30) != 0))
            throw new NotSupportedException("A new shot, charged release, full charge or visible palette switch requires its own work.");
        queue ??= new X2GraphicsTransferQueue();
        var selection = X2SpawnDispatch.Select(input, inventory, bank06, 0, 0, queue, Weapon);
        if (selection.Weapon is 4 or 6 or 12)
            throw new NotSupportedException("Repeat and active weapon gates require their own state.");
        Weapon = selection.Weapon;
        bool landed = (Contacts & 4) != 0;
        // $D71C copies last-frame contact and $95CB visits both input
        // clocks, including the two 46-clock calls, before action dispatch.
        int work = (landed ? 654 : 456) + selection.Clocks + 92 +
            X2PlayerDispatchWorkPlanner.DirectionTimers(ref timers, input.Held & 0xF00, true, input.Pressed);
        work += ChargeWork(input, queue);
        ushort previousY = (ushort)(YRaw >> 8);
        byte cached = (byte)(Animation.FrameFlags & 127);
        // Shared calls through $CEA8, excluding the variable routines
        // counted above and the optional frame copy below. $A60A with
        // a clear +64 and a free descent is the reference branch.
        const int descent = 8588;
        switch (Step)
        {
            case 0:
                // $A5E7 sets -$0800 and selects the spawn script again.
                // Both $8549 and $C690 run, but no integration occurs.
                Step = 2;
                animation.Set(0x6F);
                work += descent + 1148;
                break;
            case 2:
                work += descent;
                if (Skip != 0)
                {
                    --Skip;
                    work += 38;
                }
                if (!landed)
                {
                    YRaw = (YRaw + 0x800) & 0xFFFFFF;
                    break;
                }
                // $A616 changes script instead of calling $C61F.
                Step = 4;
                Skip = 0;
                animation.Set(0x70);
                work += 496;
                break;
            case 4:
                if ((Animation.Flags & 128) != 0)
                {
                    // $A628 calls $E67B, then $B9B4 clears the action.
                    Action = Step = 0;
                    work += 8690;
                }
                else
                {
                    work += 7984 + (Animation.Remaining == 1 ? 574 : 0);
                    animation.Advance();
                }
                break;
        }
        work += X2PlayerDispatchWorkPlanner.LoadFrame(animation, cached, out var requests);
        queue.Append(requests);
        var terrain = X2LatePlayerWorkPlanner.Measure(x, previousY, x, (ushort)(YRaw >> 8), -0x800,
            0x62, landed ? (byte)0 : (byte)8, Skip, 0xA153, readTile);
        var result = new X2TeleportVisit(work, YRaw, queue, terrain);
        Contacts = terrain.Contacts2B ?? Contacts;
        YRaw = (terrain.Y << 8) | (YRaw & 255);
        return result;
    }

    private int ChargeWork(X2MainControllerWork input, X2GraphicsTransferQueue queue)
    {
        // $08:BBD1 includes the $BE18 palette visit. Charge runs even
        // while $22 prevents the player from moving horizontally.
        var before = Charge;
        bool held = (input.Held & 0x4000) != 0;
        charge.Step(held, false, frozen: false, canFire: false);
        if (before.Phase == 0) return held ? 1038 : 968;
        if (before.Phase == 2) return !held ? 992 : Charge.Phase == 4 ? 2346 : 1080;
        if (before.PaletteTimer != 1) return 1140;
        queue.RequestChargePalette(before.PaletteIndex);
        return before.PaletteIndex == 0 ? 6642 : 6640;
    }
}
