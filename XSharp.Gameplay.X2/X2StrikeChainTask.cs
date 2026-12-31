using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>
/// $01:9816 ordinary hook and $01:A6A4 charged hook with vacant item and link pools.
/// The initial pass sets $1F35. Receivers then see the tip before the
/// late weapon scan moves it and applies any pull to the player.
/// </summary>
internal sealed class X2StrikeChainTask : IX2StrikeChainWorld
{
    private readonly X2StrikeChainControl control = new();
    private readonly X2StrikeChainSegmentControl[] links = new X2StrikeChainSegmentControl[9];
    private readonly SnesObjectSlot slot;
    private readonly Func<ushort, ushort, byte> readTile;
    private X2PlayerDispatchState owner;
    private ushort previousX;
    private Vector gun;
    private int launchOffset;
    // $37 is written only after the launch marker. It can retain
    // the previous tip's countdown across the entire next wind-up.
    private byte timer;
    internal byte FrameFlags { get; private set; }
    int? IX2StrikeChainWorld.ChargedLaunchGunX => Origin.X.Floor() + launchOffset;
    private int probes;
    private byte flags;
    private bool linked, prepared, held;

    internal X2StrikeChainControl.State State => control.Snapshot with { Timer = timer };
    internal bool Active => control.Alive;
    internal byte AnimationFlags => control.AnimationFlags;
    internal X2StrikeEmission Emission { get; private set; }
    internal byte GunPose { get; private set; }
    internal byte? Cue { get; private set; }
    internal int InitialScan { get; private set; }
    internal X2ArmFlightActor[] Targets { get; private set; } = [];
    internal int[] WeaponHandlers { get; private set; } = [];
    internal int[] LinkHandlers { get; private set; } = [];
    internal X2Cx4SpriteRecord[] Weapons { get; private set; } = [];
    internal X2Cx4SpriteRecord[] Links { get; private set; } = [];
    internal ReadOnlySpan<X2StrikeChainSegmentControl> Segments => links.AsSpan(0, Links.Length);

    internal X2StrikeChainTask(ReadOnlySpan<byte> memory, Func<ushort, ushort, byte> readTile)
    {
        ArgumentNullException.ThrowIfNull(readTile);
        if (memory.Length < 8192)
            throw new ArgumentException("Expected the initial low WRAM.", nameof(memory));
        static void CheckVacant(ReadOnlySpan<byte> entries, int stride)
        {
            for (int i = 0; i < entries.Length; i += stride)
                if (entries[i] != 0 || entries[i + 1] != 0)
                    throw new NotSupportedException("Expected vacant X2 weapon, link and item slots.");
        }
        CheckVacant(memory[0x10D8..0x1318], 64);
        CheckVacant(memory[0x0B48..0x0CC8], 32);
        CheckVacant(memory[0x1518..0x1818], 48);
        if (memory[0x1F35] != 0)
            throw new NotSupportedException("Cannot resume a hook already in flight.");
        slot = new(0x10D8, memory[0x10DC], memory[0x10DF]);
        timer = memory[slot.Address + 0x37];
        this.readTile = readTile;
    }

    private Vector Origin => new(owner.Motion.XRaw >> 8, owner.Motion.YRaw >> 8);
    X2StrikeChainPlayer IX2StrikeChainWorld.Player => new(Origin, previousX, gun, (owner.Flags11 & 64) != 0, held);

    X2StrikeChainContact IX2StrikeChainWorld.Probe(Vector origin, Vector velocity)
    {
        var before = State;
        ushort x = (ushort)origin.X.Floor(), y = (ushort)origin.Y.Floor();
        var hit = X2LatePlayerWorkPlanner.StrikeTip((ushort)before.ReferenceX, x, y, before.Right, readTile,
            out byte side, before.Charged);
        probes = hit.IntrinsicMasterCycles;
        return new(origin + new Vector(hit.X - x, hit.Y - y), hit.Contacts2B!.Value,
            side, before.ReferenceX, before.ReferenceY);
    }

    bool IX2StrikeChainWorld.TryGrab(Vector origin) => false;
    void IX2StrikeChainWorld.Carry(Vector origin) => throw new NotSupportedException("No X2 item was attached.");
    void IX2StrikeChainWorld.Release() { }

    // $99B4 and $99D5 replace only the integer words.
    void IX2StrikeChainWorld.PullPlayer(Vector origin)
    {
        var motion = owner.Motion;
        owner = owner with
        {
            Motion = motion with
            {
                XRaw = (origin.X.Floor() << 8) | (motion.XRaw & 255),
                YRaw = (origin.Y.Floor() << 8) | (motion.YRaw & 255)
            }
        };
    }

    void IX2StrikeChainWorld.StopPlayerFall() =>
        owner = owner with { Motion = owner.Motion with { VelocityY = 0 } };

    internal void Prepare(X2PlayerDispatchWork work, X2StrikeEmission emission,
        ushort oldX, X2GraphicsTransferQueue queue, ReadOnlySpan<byte> bank05, bool shotHeld)
    {
        if (prepared || emission.Slot != (Active ? 1 : 0) || (emission.Posted != 13 && (Active || emission.Posted != 22)) ||
            work.FiredPose is not (2 or 4 or 6 or 8 or 10 or 12 or 44) || (work.Player.Flags11 & 64) == 0)
            throw new InvalidOperationException("Expected a single rightward Strike Chain request.");
        if (!shotHeld && Active && State is { Charged: false, Phase: not 6 })
            throw new NotSupportedException("The returning ordinary chain requires an item scan.");
        held = shotHeld;
        prepared = true;
        Emission = emission;
        Cue = null;
        InitialScan = 0;
        previousX = oldX;
        owner = work.Player;
        GunPose = work.FiredPose.Value;
        gun = X2ArmBusterControl.GunOrigin(Vector.NULL_VECTOR, GunPose, true);
        if (!Active)
        {
            bool charged = emission.Posted == 22;
            launchOffset = gun.X.Floor();
            control.Begin(Origin + gun, true, charged, slot.FractionX, slot.FractionY);
            flags = (byte)((owner.Flags11 & 0x70) | 6);
            var frame = new X2SpriteGraphicsControl().Step((byte)(control.Image | 128), true, 2, 0xA068, 0, bank05);
            FrameFlags = frame.FrameFlags;
            queue.Append(frame.Transfers);
            Cue = charged ? (byte)0x47 : control.SoundRequested;
            InitialScan = X2MainActorWorkPlanner.ExtraWeaponScan(X2MainActorWorkPlanner.LongHandler(charged ? 7052 : 7532));
        }

        // +$30 protects the transient slot during the enemy scan.
        var state = State;
        var tip = new X2ArmFlightActor(slot.Address, (byte)(state.Charged ? 1 : 0), 0, state.X, state.Y, state.Vx, 0,
            0, state.Remaining, control.Image, flags, 0, false) { Group = 0x47, TilePage = 2 };
        Targets = emission.Slot == 0 ? [tip] : [tip, tip with { Address = 0x1118, InhibitContact = true }];
    }

    // $CF00. $D859 enqueues addresses. Both entries on the first
    // display use the final coordinates and image when $D42A runs.
    internal X2PlayerDispatchState Visit()
    {
        if (!prepared)
            throw new InvalidOperationException("Expected a prepared X2 chain.");
        prepared = false;
        probes = 0;
        var before = State;
        bool marker = (control.AnimationFlags & 128) != 0;
        control.Step(this);
        if (control.Snapshot.Phase != 0) timer = control.Snapshot.Timer;
        var state = State;
        if (before.Remaining == 1 || before.Script != state.Script)
            FrameFlags = (byte)(control.Image | 128);
        int animation = before.Remaining == 1 ? 574 + (marker ? 108 : 0) : 0;
        // $9B2C reads $B5F6,X, while $99C2 reads $B5F7,X. The last
        // fall pose crosses the indexed page on each of these loads.
        int page = GunPose >= 10 ? 6 : 0;
        int handler = before.Charged ? ChargedVisit(before, state, animation, page)
            : before.Routine == 10 ? 712 : before.Phase switch
        {
            0 when state.Phase == 2 => 19754 + probes,
            0 when state.Phase == 0 => 4684 + animation,
            2 when state.Phase == 6 => 8300 + page,
            2 when state.Phase == 2 => 8794 + animation + probes + 2 * page,
            6 when state.Routine == 10 && !state.RopeActive => 4414 + 2 * page,
            6 when state.Routine == 2 => 5420 + 3 * page,
            _ => throw new NotSupportedException("Expected a dry X2 chain launch, extension or wall pull.")
        };
        int cycles = X2MainActorWorkPlanner.LongHandler(handler);
        bool initial = Emission.Slot == 0;
        WeaponHandlers = initial ? [cycles] : [cycles, X2MainActorWorkPlanner.LongHandler(994)];
        var tip = new X2Cx4SpriteRecord(0x47, control.Image, flags, (ushort)(state.Y >> 8))
            { OwnerAddress = slot.Address, X = (ushort)(state.X >> 8), TilePage = 2 };
        Weapons = !state.Visible ? [] : initial ? [tip, tip] : [tip];
        VisitLinks(state.RopeActive);
        return owner with
        {
            Shot = owner.Shot with { Active35 = (byte)(state.Alive ? 1 : 0) },
            Arm = owner.Arm with { Charged7D = (byte)(state.Alive && state.Charged ? 1 : 0) }
        };
    }

    private int ChargedVisit(X2StrikeChainControl.State before, X2StrikeChainControl.State state,
        int animation, int page)
    {
        if (before.Routine == 10) return 758;
        // $9A7E sign extends the current vertical offset. $9A4D
        // subtracts the reference with carry clear after a short move.
        int gunY = gun.Y.Floor() < 0 ? 40 : 0;
        int negative = (state.X >> 8) <= (before.X >> 8) ? 46 : 0;
        return before.Phase switch
        {
            0 when state.Phase == 2 => 20688 + probes,
            0 when state.Phase == 0 => 5434 + 2 * page + gunY + negative + animation,
            2 when state.Phase == 6 => 4956 + page,
            2 when state.Phase == 2 => 5386 + animation + probes,
            6 when state.Routine == 10 && !state.RopeActive => 4474 + 2 * page,
            6 when state.Routine == 2 => 5498 + 3 * page,
            _ => throw new NotSupportedException("Expected a charged launch, extension or wall pull.")
        };
    }

    // $9A9D allocates from the tip (index eight) toward the gun.
    // Each link advances its own $849D script in the $0B48 scan.
    private void VisitLinks(bool active)
    {
        LinkHandlers = linked || active ? new int[links.Length] : [];
        Links = active ? new X2Cx4SpriteRecord[links.Length] : [];
        for (int i = 0; i < LinkHandlers.Length; i++)
        {
            if (!active)
            {
                LinkHandlers[i] = X2MainActorWorkPlanner.LongHandler(484);
                continue;
            }

            int link;
            if (!linked)
            {
                links[i] = new X2StrikeChainSegmentControl();
                links[i].Begin(State.Charged);
                link = State.Charged ? 3152 : 3142;
            }
            else
            {
                link = 1658;
                if (links[i].Remaining == 1)
                    link += 574 + ((links[i].Flags & 128) != 0 ? 108 : 0);
                links[i].Step();
            }
            LinkHandlers[i] = X2MainActorWorkPlanner.LongHandler(link);
            var point = control.SegmentOrigin(8 - i);
            Links[i] = new X2Cx4SpriteRecord(0x47, links[i].Image, flags, (ushort)point.Y.Floor())
                { OwnerAddress = (ushort)(0x0B48 + 32 * i), X = (ushort)point.X.Floor(), TilePage = 2 };
        }
        linked = active;
    }
}
