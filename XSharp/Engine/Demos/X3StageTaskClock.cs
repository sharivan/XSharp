using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Gameplay;

namespace XSharp.Engine.Demos;

/// <summary>
/// Time the work of a completed X3 stage task before admitting the
/// next controller row. Every row consumes one physical field. A held
/// row has no actor sweep to charge on the following visit.
/// </summary>
internal sealed partial class X3StageTaskClock
{
    private readonly BaseEngine game;
    private readonly ReadOnlyMemory<byte> bindings;
    private byte armMeter;
    private readonly byte[] state = new byte[8192];
    private long edge;
    private bool started, retired;
    private Keys pad;
    private int previousX, previousY;
    private X3MainInput input;
    private Scene before = new(), after = new();
    public bool Held { get; private set; }
    internal bool TraceSprites { get; set; }
    internal readonly record struct Work(int Front, int Device, int Records, int PoseBytes,
        IReadOnlyList<Cx4SpriteRecord> Sprites = null);
    internal Work? LastWork { get; private set; }

    public static X3StageTaskClock Start(BaseEngine game, BizHawkStart start)
    {
        if (!game.UseOriginalObjectSlots || start is not { Game: OriginalGame.X3,
            InitialMasterCycles: long cycles, InitialX3ControlBindings.Length: 6, LowRam.Length: 8192 } || cycles < 0)
            return null;
        var ram = start.LowRam.Span;
        if (SnesNtscCpuClock.FromNonInterlacedPowerOn(cycles) is not { Scanline: 225, HorizontalMasterCycles: 0 } ||
            ram[0x30] != 2 || Word(ram, 0x36) != 0x13F || Word(ram, 0x13C) is not (0x998B or 0x998E) ||
            ram[0xC3] != 0xB1 || ram[0x9D1] != 0 || ram[0x1F22] != 0 || Word(ram, 0x1F24) != 0 ||
            ram[0x1F35] != 0 || Word(ram, 0x1F40) != 0 || ram[0x1F63] != 0 || ram[0x1F66] != 0 ||
            (start.PlayerInitialized ? Word(ram, 0xA09) != 0xCE45 : !Opening(start)))
            return null;
        return new(game, start, cycles);
    }

    private X3StageTaskClock(BaseEngine game, BizHawkStart start, long cycles)
    {
        this.game = game;
        opening = !start.PlayerInitialized;
        bindings = start.InitialX3ControlBindings;
        edge = cycles;
        var ram = start.LowRam.Span;
        armMeter = ram[0x1F23];
        // Ownership flags for the downward shoulder scan, including the
        // two high candidates that are absent from the ordinary inventory.
        for (int i = 0x1FC8; i <= 0x1FCE; i += 2) state[i] = ram[i];
        previousX = Word(ram, 0x9DD);
        previousY = Word(ram, 0x9E0);
        ram[0x1E58..0x1ED8].CopyTo(state.AsSpan(0x1E58));
        foreach (int index in new[] { 0x36, 0x37, 0xC3, 0xA56, 0x1FAE })
            state[index] = ram[index];
        // $998C is the active return from the stage dispatcher.
        // The suspended task can also be at the following $998F.
        Set(state, 0x13C, 0x998B);
        state[0x30] = 3;
        state[0x9CE] = 255;
    }

    private static ushort Word(ReadOnlySpan<byte> block, int address) =>
        BinaryPrimitives.ReadUInt16LittleEndian(block[address..]);

    private static void Set(Span<byte> block, int address, int value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(block[address..], unchecked((ushort)value));

    private static ushort Joy(Keys keys) => (ushort)(
        (keys.HasJump() ? 0x8000 : 0) | (keys.HasShot() ? 0x4000 : 0) |
        (keys.HasSelect() ? 0x2000 : 0) | (keys.HasStart() ? 0x1000 : 0) |
        (keys.HasUp() ? 0x800 : 0) | (keys.HasDown() ? 0x400 : 0) |
        (keys.HasLeft() ? 0x200 : 0) | (keys.HasRight() ? 0x100 : 0) |
        (keys.HasDash() ? 0x80 : 0) | (keys.HasWeapon() ? 0x40 : 0) |
        (keys.HasLeftWeaponSwitch() ? 0x20 : 0) | (keys.HasRightWeaponSwitch() ? 0x10 : 0));

    internal void BeginDisplay(Keys next)
    {
        LastWork = null;
        if (retired) return;
        if (!started)
        {
            started = true;
            if (!before.Read(game, opening)) retired = true;
        }
        else
        {
            bool completed = !Held;
            Held = false;
            if (completed)
            {
                if (!after.Read(game, opening, before))
                {
                    retired = true;
                    return;
                }
                if (game.Demo.PlayerDispatched)
                    Held = Late();
                (before, after) = (after, before);
            }
            bool odd = SnesNtscCpuClock.FromNonInterlacedPowerOn(edge).OddField;
            edge += 262 * 1364 - (odd ? 4 : 0);
        }
        pad = next;
    }

    // The last recorded task has no following display. Price its sweep
    // once, without sampling another pad or predicting a discarded post.
    internal Work? Finish()
    {
        if (game.Demo.Mode != DemoMode.Completed || !started || retired || Held ||
            !game.Demo.PlayerDispatched || !after.Read(game, opening, before))
            return null;
        LastWork = null;
        Late(terminal: true);
        retired = true;
        return LastWork;
    }

    private bool Late(bool terminal = false)
    {
        var player = game.Player;
        if (player == null || !player.Alive || !game.UseOriginalObjectSlots || game.CurrentGame != OriginalGame.X3)
        {
            retired = true;
            return false;
        }
        input = new X3MainInputClock(Joy(pad), 0).Advance(input, bindings.Span, out int decode);
        // Selection changes belong to the completed player visit even
        // when the rest of that visit cannot yet be priced.
        (state[0x1F23], armMeter) = X3MeterWork.SelectWeapon(before.Selection, after.Selection, armMeter);
        // During a health award $1F2B suppresses both camera calls.
        // Contact and release change the gate mid-sweep.
        bool held = game.Freezing;
        if ((held || before.Frozen) && (opening ||
            before.Selection != after.Selection || player.X3Followers == null ||
            !before.Actors.Values.Any(a => a.Owner is Item { X3LaunchedHealth: true, Collected: true }))) return false;
        // A later claimant can inherit the projectile descriptor even
        // when another part of this task cannot be priced.
        if (!opening)
        {
            for (ushort slot = 0x1318; slot < 0x1518; slot += 64)
                if (before.Actors.TryGetValue(slot, out var projectile))
                    Set(state, slot + 0x20, ProjectileBox(projectile));
            // Early receivers see the previous weapon pass, including
            // its lock even if all remaining slots were occupied.
            foreach (var (slot, source) in before.Actors)
                if (source.DryReceiverLock is byte value)
                    state[slot + 0x30] = value;
        }
        var body = after.Actors[PlayerPage];
        if (before.Actors.TryGetValue(PlayerPage, out var old) && body.Image != old.Image)
            after.Upload = body.Image;
        state[0x9FF] = body.Health;
        Set(state, 0x9DD, body.X);
        Set(state, 0x9E0, body.Y);
        Set(state, 0x9FA, previousX);
        Set(state, 0x9FC, previousY);
        if (!held) (previousX, previousY) = (body.X, body.Y);
        bool armed = before.AirWeapon;
        if (opening && !EligibleAir(armed)) return false;
        int camera;
        try
        {
            if (opening) PrepareCamera();
            camera = held ? 0 : X3CameraVisitClock.Advance(state).CpuMasterCycles;
        }
        catch (NotSupportedException)
        {
            retired = true;
            return false;
        }
        // A new camera mode or a changed lock requires its own projection.
        if (Word(state, 0x1E5D) != after.Left || Word(state, 0x1E60) != after.Top)
        {
            retired = true;
            return false;
        }
        // Only the last completed task could have requested these DMA
        // transfers. The current producer contributes to the next post.
        if (!held && !before.Frozen && !opening && !(armed ? EligibleAir(true) : Eligible())) return false;
        int bytes = 0, cursor = 0;
        void Append(ReadOnlySpan<byte> lengths)
        {
            foreach (byte units in lengths)
            {
                Set(state, 0x503 + cursor, 32 * units);
                cursor += 8;
                bytes += 32 * units;
            }
        }
        Append(RequestUploads(before.SelectionRequest));
        Append(PoseUploads(before.Upload));
        Append(BusterUploads(before.BusterUpload));
        Append(OrbUploads(before.OrbUpload));
        Append(FrostUploads(before.FrostUpload));
        foreach (var actor in before.Actors.Values)
            if (actor.GraphicsRequest is byte request)
                Append(RequestUploads(request));
        state[0xA4] = (byte)cursor;
        state[0x9CB] = player.X3TaskCounter;
        state[0x9CC] = player.X3LogicCounter;
        state[0x1FD2] = (byte)game.HealthCapacity.Floor();
        state[0xA0B] = after.Selection;
        if (game.SelectedSpecialWeapon is { } weapon)
            state[0x1FBA + after.Selection] = (byte)(64 | (game.GetWeaponEnergy(weapon.Id) >> 8));
        state.AsSpan(0xE8, 6).Clear();
        state[0x9E6] = 1;
        try
        {
            var work = new Sweep(this, decode, camera);
            if (!work.Measure()) return false;
            var measured = new Work(work.Front, work.Device, work.Records, bytes, work.Sprites);
            bool discarded = !terminal && X3TaskReturnClock.MustDiscard(edge, state, measured.Front, measured.Device);
            LastWork = measured;
            return discarded;
        }
        catch (NotSupportedException)
        {
            // An unpriced path cannot establish a discarded post.
            return false;
        }
    }

    // $00:872F reads $06:97AD. Selection lists precede the player's
    // pose. Ordinary Frost Shield requests follow it in weapon order.
    // As with PoseUploads, lengths count 32-byte units.
    internal static ReadOnlySpan<byte> RequestUploads(int offset) => offset switch
    {
        0x4C => [2, 2],
        0x4E => [32, 12, 8, 2, 2],
        0x62 => [8],
        0x64 => [24],
        0x66 => [32],
        _ => []
    };

    private const ushort PlayerPage = 0x9D8;
    private static readonly (ushort First, int Stride, int Count)[] Pools =
        [(0x10D8, 64, 9), (0x0B48, 32, 12), (0x1318, 64, 8), (0x1518, 48, 16),
         (0x0D18, 64, 15), (0x1818, 32, 40), (0x1D18, 16, 16), (0x0AE8, 32, 3)];

    private readonly record struct Actor(Entity Owner, X3ActorMotion Motion, byte Health, bool Right, bool Visible,
        byte Priority, long Age, int Image, X3TaskActor Enemy, X3FrostShieldControl.State Flight, int Support, ushort Limit,
        (byte Remaining, bool Hidden) Recovery)
    {
        public bool Carried => Owner is X3FrostShieldWeapon { Charged: true, Detached: false };
        public ushort X => (ushort)(Motion.X >> 8);
        public ushort Y => (ushort)(Motion.Y >> 8);
        public X3LiftWaitClock? Deck { get; init; }
        public X3ArmOrbState Orb { get; init; }
        public X3BusterState Buster { get; init; }
        public bool Fragment => Owner is X3FrostFragment || Enemy.Family == 0x2B;
        public byte? GraphicsRequest { get; init; }
        public byte? FormationPhase { get; init; }
        public byte? IceWaitPhase { get; init; }
        public bool WaitingForIce => IceWaitPhase == 0;
        public SplitterTriggerDirection? MarkerSide { get; init; }
        public byte? RingStage { get; init; }
        public byte? DryReceiverLock { get; init; }

        public static Actor Read(Entity entity, ushort limit = 0)
        {
            var sprite = entity as Sprite;
            var position = entity.Origin;
            var velocity = sprite?.Velocity ?? default;
            var motion = new X3ActorMotion((position.X.RawValue >> 8) & 0xFFFFFF, (position.Y.RawValue >> 8) & 0xFFFFFF,
                (short)(velocity.X.RawValue >> 8), (short)-(velocity.Y.RawValue >> 8));
            int frame = entity switch
            {
                Player p => p.X3Followers?.TransferImage ?? 255,
                PaletteAnimation palette => palette.AnimationFrame,
                ChargingEffect particles => particles.NativeParticleImage,
                X3GroundDashSpark spark => spark.Image,
                X3RecoilSpark recoil => recoil.Image,
                X3SmallExplosionEffect => ExplosionImage(sprite.CurrentAnimation?.CurrentFrame ?? 0),
                _ => sprite?.CurrentAnimation?.CurrentFrame ?? 0
            };
            return new(entity, motion, (byte)(sprite?.Health.Floor() ?? 0), sprite?.Direction == Direction.RIGHT,
                sprite?.Visible == true, sprite?.ReleasedQueue ?? 0, entity.FrameCounter, frame,
                (entity as IX3TaskActor)?.Visit ?? default, (entity as X3FrostShieldWeapon)?.Flight ?? default,
                entity is Item item ? item.DurationFrameCounter : entity is PaletteAnimation program ? program.Remaining :
                entity is X3FrostShieldWeapon { Charged: true, Detached: false,
                    TraceController: { Routine: 2 or 6, Phase: 0 or 2 or 4 } carried } ? carried.Timer :
                entity is X3FrostShieldWeapon { Charged: true, Detached: true,
                    TraceController: { Routine: 2, Phase: 12 } ice } ? ice.Timer : 0,
                limit, (entity as Item)?.X3HealthClock ?? default)
            {
                GraphicsRequest = (entity as X3FrostShieldWeapon)?.GraphicsRequest,
                FormationPhase = entity is X3FrostShieldWeapon { Charged: true, Detached: false,
                    TraceController: { Routine: 2, Phase: 0 or 2 } forming } ? forming.Phase : null,
                DryReceiverLock = (entity as X3FrostShieldWeapon)?.DryReceiverLock,
                IceWaitPhase = entity is X3FrostShieldWeapon { Charged: true,
                    TraceController: { Routine: 10, Phase: 0 or 1 } wait } ? wait.Phase : null
            };
        }
    }

    private sealed class Scene
    {
        public readonly Dictionary<ushort, Actor> Actors = [];
        public int HeldVisits;
        public bool PendingRecoil, Frozen, Resuming, HorizontalAirDash, InterruptedDash;
        public int Left, Top, Upload, BusterUpload, OrbUpload, FrostUpload, SelectionRequest;
        public X2CameraLimits Effective, Requested;
        public byte Selection, DashDust, Orbs, FullShots, ArmTrails;
        public byte ArmWeapons => (byte)(Orbs + FullShots);
        public SnesArmFiringControl.State Arm;
        public bool IdleOrbit => Movement == PlayerState.STAND && Selection == 0 && Orbs != 0 && FullShots == 0;
        public bool StartsOrbit(Scene next) =>
            Movement == PlayerState.STAND && Selection == 0 && ArmWeapons == 0 && ArmTrails == 0 &&
            Arm is { Active: true, Selector: 48, Air: false, Buffered: false, Emitted: false, Remaining: 1 } &&
            next.IdleOrbit && next.Orbs == 4 && next.ArmTrails == 6 &&
            next.Arm is { Active: true, Selector: 48, Air: false, Buffered: false, Emitted: true, Remaining: 1 };
        public bool AirWeapon => ArmWeapons != 0 && !IdleOrbit || ChargingAfterDash;
        public bool ChargingAfterDash => InterruptedDash && Movement == PlayerState.GOING_UP &&
            Selection == 0 && ArmWeapons == 0 && Charge.Phase == 2 && Charge.Counter < 19;
        public byte? DashTicks, Ticks, AirRecovery;
        public CommandDashControl.State Command;
        public SnesBusterChargeControl.State Charge;
        public byte FirstReserve;
        public int WalkingResume;
        public bool Shooting;
        public int Protection;
        public PlayerState Movement;

        public bool Read(BaseEngine game, bool opening, Scene previous = null)
        {
            Actors.Clear();
            Orbs = FullShots = ArmTrails = 0;
            Upload = BusterUpload = OrbUpload = FrostUpload = -1;
            if (game.Player is not { } player || game.Camera is not { } camera) return false;
            Frozen = game.Freezing;
            HeldVisits = Frozen ? (previous?.HeldVisits ?? 0) + 1 : 0;
            Resuming = !Frozen && previous?.Frozen == true;
            Left = camera.Left.Floor();
            Top = camera.Top.Floor();
            WalkingResume = player.WalkingResumeUpdatesRemaining;
            Shooting = player.Shooting;
            Protection = player.RemainingInvincibilityFrames;
            // $01:D809 starts with the first imported tank. Do not
            // substitute the free space from any later slot.
            FirstReserve = 0;
            if (game.GameManager?.Context is { SubTankOrder.Count: > 0 } inventory &&
                inventory.SubTanks.Contains(inventory.SubTankOrder[0]))
                FirstReserve = (byte)(0x80 | inventory.GetSubTankEnergy(inventory.SubTankOrder[0]));
            if (opening)
            {
                var bounds = game.Entities.OfType<X3CameraBoundsController>().FirstOrDefault();
                Effective = bounds?.EffectiveBounds;
                Requested = bounds?.RequestedBounds;
            }
            Selection = game.X3ChargeSelection;
            // $04:B024 returns to the Buster without the list at $B061.
            SelectionRequest = Selection != 0 && previous != null && previous.Selection != Selection
                ? 0x3E + Selection : -1;
            DashDust = player.X3DashDustBudget;
            DashTicks = player.HorizontalDashPresentation?.Ticks;
            Charge = player.NativeBusterChargeState;
            Arm = player.NativeArmFiringState;
            PendingRecoil = player.HasPendingNativeRecoil;
            Movement = player.State;
            // $04:B666 selects the compact contact shape on a horizontal
            // dash. If an airborne arm shot interrupts it, the slide and
            // kick inherit that shape without calling $04:B653.
            HorizontalAirDash = player.ArmorAirDashAction == 0x54;
            AirRecovery = player.ArmorAirDashAction == 0x56
                ? player.ArmorAirDashState.Initialized ? player.ArmorAirDashState.RecoveryRemaining : (byte)8
                : null;
            InterruptedDash = previous != null && (previous.HorizontalAirDash &&
                player.NativeArmFiringState is { Active: true, Air: true, UpwardDash: false } ||
                previous.InterruptedDash && Movement is PlayerState.FALL or PlayerState.WALL_SLIDE
                    or PlayerState.WALL_JUMP or PlayerState.GOING_UP);
            Ticks = player.X3Followers?.TransferTicks;
            Command = player.CommandDashSnapshot.Parser;
            Actors.Add(PlayerPage, Actor.Read(player));
            foreach (var controller in game.Entities.OfType<SnesObjectPoolController>())
            {
                if (!controller.BelongsToGame(OriginalGame.X3) || controller.StartAddress == 0xAE8) continue;
                for (int i = 0; i < controller.Capacity; i++)
                {
                    ushort slot = (ushort)(controller.StartAddress + i * controller.SlotSize);
                    if (!controller.Pool.TryGetOwner(slot, out int owner)) continue;
                    ushort limit = controller.StartAddress == 0x1818 ? controller.Pool.ReadRetainedWord(owner, 12) : (ushort)0;
                    var entity = game.Entities[owner];
                    var actor = Actor.Read(entity, limit);
                    // $04:F0B5 sets +$38 to one. $F143 samples the previous
                    // body stage, even when its own update advances it later.
                    if (actor.Enemy is { Family: 9, Stage: 4 } && previous != null &&
                        previous.Actors.TryGetValue(actor.Enemy.Parent, out var parent))
                        actor = actor with { RingStage = actor.Age == 1 ? (byte)1 : parent.Enemy.Stage };
                    if (entity is X3BusterTrailEffect or X3ArmOrbTrail)
                        ArmTrails++;
                    if (entity is X3ArmOrbWeapon orb)
                    {
                        Orbs++;
                        // Only the new variant 1 calls $04:BCA2 at $01:C2ED.
                        if (orb.Variant == 1 && previous != null &&
                            (!previous.Actors.TryGetValue(slot, out var priorOrb) || priorOrb.Owner != entity))
                            OrbUpload = orb.OriginalState.AnimationFrame;
                        actor = actor with { Orb = orb.OriginalState, Visible = orb.InDisplayWindow };
                    }
                    if (entity is NativeX3Buster { UsesZeroBuster: false, OriginalState: { Id: 3 } shot })
                    {
                        FullShots++;
                        actor = actor with { Buster = shot };
                        // $01:8FF4 uploads the newly entered two-tick cell.
                        if (shot is { Routine: 2, State: 2, Substate: 1, AnimationRemaining: 2 })
                            BusterUpload = shot.AnimationFrame;
                    }
                    // $04:BCA2 queues the changed shield cell even if the
                    // surrounding actor sweep cannot yet be priced.
                    if (actor.FormationPhase.HasValue && previous != null &&
                        (!previous.Actors.TryGetValue(slot, out var prior) || prior.Owner != entity || prior.Image != actor.Image))
                        FrostUpload = actor.Image;
                    if (entity is VerticalLift lift)
                        actor = actor with { Deck = lift.WaitingClock(slot) };
                    if (entity is SplitterTrigger line)
                        actor = actor with { MarkerSide = line.LastObservedSide(player) };
                    Actors[slot] = actor;
                }
            }
            return true;
        }
    }

    private bool Eligible()
    {
        static bool Ground(PlayerState state) => state is PlayerState.WALK or PlayerState.PRE_DASH or PlayerState.DASH;
        bool idle = (before.Movement, after.Movement) is
            (PlayerState.STAND, PlayerState.STAND or PlayerState.PRE_WALK or PlayerState.WALK) or
            (PlayerState.WALK, PlayerState.STAND);
        if (before.IdleOrbit && (after.Movement != PlayerState.STAND || after.FullShots != 0 ||
            before.Charge.Phase != 0 || after.Charge.Phase != 0)) return false;
        bool airborne = (before.Movement, after.Movement) is
            (PlayerState.PRE_DASH or PlayerState.DASH or PlayerState.STAND or PlayerState.WALK, PlayerState.JUMP) or
            (PlayerState.JUMP, PlayerState.JUMP or PlayerState.GOING_UP or PlayerState.FALL) or
            (PlayerState.GOING_UP, PlayerState.GOING_UP or PlayerState.FALL) or (PlayerState.FALL, PlayerState.FALL) or
            (PlayerState.GOING_UP or PlayerState.FALL, PlayerState.TAKING_DAMAGE) or
            (PlayerState.TAKING_DAMAGE, PlayerState.TAKING_DAMAGE or PlayerState.STAND or PlayerState.FALL);
        bool dashExit = (before.Movement, after.Movement) is
            (PlayerState.DASH, PlayerState.POST_DASH or PlayerState.FALL) or
            (PlayerState.POST_DASH, PlayerState.WALK or PlayerState.POST_DASH or PlayerState.STAND);
        bool walkEntry = before.Movement == PlayerState.PRE_WALK &&
            after.Movement is PlayerState.PRE_WALK or PlayerState.WALK or PlayerState.PRE_DASH;
        if (before.Frozen || game.Player.X3Followers == null ||
            !before.Actors.TryGetValue(PlayerPage, out var old) || !after.Actors.TryGetValue(PlayerPage, out var now)) return false;
        bool landing = (before.Movement, after.Movement) is
            (PlayerState.FALL, PlayerState.LAND or PlayerState.WALK) or
            (PlayerState.LAND, PlayerState.LAND or PlayerState.WALK or PlayerState.STAND) ||
            idle && old.Image is 29 or 38 or 51;
        if (!landing && !idle && !airborne && !dashExit && !walkEntry && (!Ground(before.Movement) || !Ground(after.Movement)) ||
            !old.Visible || !now.Visible || now.Image >= 128 || old.Image >= 128 ||
            (old.Health != now.Health && (!after.PendingRecoil || !airborne ||
                before.Movement != after.Movement || old.Health <= now.Health || now.Health == 0)) ||
            !landing && !idle && !airborne && now.Motion.Vx == 0 ||
            !airborne && (old.Y != now.Y || !landing && (old.Motion.Vy != 0 || now.Motion.Vy != 0)))
            return false;
        foreach (var (slot, actor) in after.Actors)
        {
            if (actor.Owner is X3FrostShieldWeapon { Charged: true } &&
                actor.Support <= 0 && !actor.IceWaitPhase.HasValue ||
                slot is >= 0x10D8 and < 0x1318 &&
                    (before.IdleOrbit || before.StartsOrbit(after) ? actor.Owner is not X3ArmOrbWeapon : actor.Owner is not X3FrostShieldWeapon) ||
                before.Actors.TryGetValue(slot, out var prior) && actor.Owner != prior.Owner &&
                !ArcTransfer(slot, prior, actor, after))
                return false;
        }
        return true;
    }
}
