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

    private sealed class MovieAnimation
    {
        private readonly X2PlayerAnimationControl? control;
        private readonly List<int> shots = [];
        private PlayerState before;
        private Vector origin;
        private FixedSingle speed;
        private bool blocked;
        private int updates;

        internal MovieAnimation(ReadOnlySpan<byte> memory)
        {
            // $08:9602 normally dispatches sprite 00 here. Restrict this
            // projection to the reviewed idle entry on the default page.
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

        internal void BeforeUpdate(Player player)
        {
            if (control == null) return;
            before = player.State;
            origin = player.Origin;
            speed = player.Velocity.Y;
            blocked = PlayerAnimationController.FacingBlocked(player);
        }

        internal void AfterMotion(Player player, IEnumerable<Entity> entities)
        {
            if (control == null) return;
            shots.Clear();
            // The player has allocated this update's busters. Their pool pass
            // follows these observers. Read the pose sampled by SpawnBasicShot
            // without moving, initializing or replacing a weapon.
            foreach (var entity in entities)
            {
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
                return new { supported = false, reason = "Expected idle X2 sprite 00 on the default graphics page." };
            var state = control.State;
            return new
            {
                supported = true, updates, state.FrameFlags, state.Flags, state.ScriptAddress,
                timer = state.Remaining, control.CachedFrame, shots = shots.ToArray(), transfers = control.LastTransfers
            };
        }
    }
}
