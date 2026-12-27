using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

public sealed partial class PlayerWeaponController
{
    // Optional observation on the existing player pass. No additional entity,
    // factory, pose provider, graphics upload or change to the gameplay clock.
    [XSharp.Serialization.NotSerializable]
    private MovieAnimation? movieAnimation;

    public void StartMovieAnimationTrace(ReadOnlySpan<byte> lowRam)
    {
        if (movieAnimation != null)
            throw new InvalidOperationException("A movie animation trace is already active.");
        movieAnimation = new MovieAnimation(lowRam);
    }

    public void StopMovieAnimationTrace() => movieAnimation = null;

    /// <summary>Follow the gameplay observer across a death and a level reload during a single replay.</summary>
    public static IDisposable ObserveMovieAnimation(BaseEngine engine, ReadOnlySpan<byte> lowRam) =>
        new MovieAnimationSession(engine, lowRam);

    private sealed class MovieAnimationSession : IDisposable
    {
        private readonly BaseEngine engine;
        private PlayerWeaponController owner;
        private bool dead;
        private bool disposed;

        internal MovieAnimationSession(BaseEngine engine, ReadOnlySpan<byte> lowRam)
        {
            this.engine = engine;
            owner = engine.Entities.OfType<PlayerWeaponController>().Single();
            owner.StartMovieAnimationTrace(lowRam);
            // Install before the trace writer so its first snapshot of a new
            // controller records the reset, including the READY interval.
            engine.DemoFrameCompleted += OnFrame;
        }

        private void OnFrame(DemoFrame frame)
        {
            var player = engine.Player;
            var current = engine.Entities.OfType<PlayerWeaponController>().Single();
            if (!ReferenceEquals(owner, current))
            {
                owner.TransferMovieAnimationTrace(current, dead,
                    player is { Alive: false, Dead: false, State: PlayerState.NONE });
                owner = current;
            }
            dead = player is { Dead: true, State: PlayerState.DYING };
        }

        public void Dispose()
        {
            if (disposed)
                return;
            disposed = true;
            engine.DemoFrameCompleted -= OnFrame;
            owner.StopMovieAnimationTrace();
        }
    }

    internal void TransferMovieAnimationTrace(PlayerWeaponController current, bool afterDeath, bool waitingForSpawn)
    {
        if (!afterDeath || !waitingForSpawn || movieAnimation == null || current.movieAnimation != null)
            throw new InvalidOperationException("X2 animation observer replaced outside a death and respawn.");
        current.movieAnimation = new MovieAnimation(movieAnimation);
        movieAnimation = null;
    }

    private sealed class MovieAnimation
    {
        private readonly X2PlayerAnimationControl? control;
        private readonly List<int> shots = [];
        private PlayerState before;
        private Vector origin;
        private FixedSingle speed;
        private bool blocked;
        private int updates;
        private readonly int restarts;
        private bool awaitingSpawn;
        private bool observingPlayer;
        private bool lastInputObserved;

        internal MovieAnimation(MovieAnimation previous)
        {
            updates = previous.updates;
            restarts = previous.restarts + 1;
            if (previous.control != null)
            {
                // Never read the initial save again. The shot queue, transfer
                // cache and script cursor belong to the player that died.
                control = new X2PlayerAnimationControl();
                awaitingSpawn = true;
            }
        }

        internal MovieAnimation(ReadOnlySpan<byte> memory)
        {
            // $08:B97C selects sheet $00 or $18. Both use the same idle
            // animation directory. Keep the default transfer page check.
            const int x = 0x9D8;
            if (memory.Length != 8192 || memory[x + 1] != 2 || memory[x + 3] != 2 ||
                memory[x + 0x50] != 255 || memory[x + 0x6F] != 73)
                return;
            var projection = new X2PlayerAnimationControl();
            try
            {
                projection.ImportInitialState(memory);
                control = projection;
            }
            catch (ArgumentException)
            {
                // The trace still records the ordinary managed player for an
                // unsupported sprite page, cursor or inconsistent initial pose.
            }
        }

        internal void BeforeUpdate(Player player, DemoController demo)
        {
            // TryResolveInput changes Playback to Completed when it returns
            // the final input, before the player dispatch for that input.
            bool final = demo.Mode == DemoMode.Completed && demo.Position > 0;
            observingPlayer = demo.Mode == DemoMode.Playback || final && !lastInputObserved;
            lastInputObserved = final;
            if (!observingPlayer || control == null) return;
            before = player.State;
            origin = player.Origin;
            speed = player.Velocity.Y;
            blocked = PlayerAnimationController.FacingBlocked(player);
        }

        internal void AfterMotion(Player player, IEnumerable<Entity> entities)
        {
            if (!observingPlayer) return;
            observingPlayer = false;
            if (control == null || (awaitingSpawn && (!player.Alive || player.State == PlayerState.NONE)))
                return;
            awaitingSpawn = false;
            shots.Clear();
            // Newly reserved weapons are still pending. A live chain
            // synthesizes another gun request before its own pool pass,
            // including the dispatch in which the hook retracts.
            foreach (var entity in entities)
            {
                if (entity is X2StrikeChainWeapon { MarkedToRemove: false } hook &&
                    ReferenceEquals(hook.Shooter, player))
                {
                    if (hook.Spawning)
                        shots.Add(control.QueueStrikeChainPose());
                    else if (hook.Alive && hook.HoldsFiringPose(player))
                        control.QueueStrikeChainPose();
                    continue;
                }
                if (entity is not BusterWeapon { Spawning: true, MarkedToRemove: false, X2LaunchPose: byte pose } shot ||
                    !ReferenceEquals(shot.Shooter, player))
                    continue;
                shots.Add(pose);
                control.QueueShot(pose);
            }
            control.Step(PlayerAnimationController.MotionInput(player, before, origin, speed, blocked));
            updates++;
        }

        internal object Observe()
        {
            if (control == null)
                return new { supported = false, restarts, reason = "Expected idle X2 sheet 00 or helmet sheet 18 on the default graphics page." };
            if (awaitingSpawn)
                return new { supported = true, updates, restarts, awaitingSpawn, shots = Array.Empty<int>(),
                    transfers = Array.Empty<X2SpriteTileTransfer>() };
            var state = control.State;
            return new
            {
                supported = true, updates, restarts, awaitingSpawn, state.FrameFlags, state.Flags, state.ScriptAddress,
                timer = state.Remaining, control.CachedFrame, shots = shots.ToArray(), transfers = control.LastTransfers
            };
        }
    }
}
