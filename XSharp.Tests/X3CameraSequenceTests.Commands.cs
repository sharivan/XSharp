using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Xunit;
using Hologram = XSharp.Engine.Players.X3ArmorCapsuleHologramControl;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    private sealed class Commands : IDisposable
    {
        private readonly BaseEngine game;
        private readonly X3CommandRing ring;
        private readonly List<NativeSoundRequest> cues = new();
        private int text;
        private Actors previous;

        private readonly record struct Actors(SnesBusterChargeControl.State Charge, bool SlideEntry, bool KickEntry,
            bool Air, bool Capsule, Hologram.State? Transmission);
        private bool pendingText;
        internal (int, int, int) Totals => (ring.Requests, ring.Accepted, text);

        public Commands(BaseEngine game, ReadOnlySpan<byte> initial)
        {
            this.game = game;
            ring = new(initial);
            previous = Capture();
            game.NativeSoundRequested += cues.Add;
        }

        public void Dispose() => game.NativeSoundRequested -= cues.Add;

        private Actors Capture()
        {
            var x = game.Player;
            return new(x.NativeBusterChargeState, x.WallSliding && x.WallSlidePresentation == null,
                x.WallJumpAge == 1, x.GoingUp || x.Falling,
                game.Entities.OfType<ArmorCapsule>().Any(body => body.Alive && body.PlayerControlled),
                game.Entities.OfType<X3ArmorCapsuleHologramEffect>().SingleOrDefault(h => h.Alive)?.ControlState);
        }

        private void PlayerRequests(Actors now)
        {
            // $04:AF42 samples the stock before dispatch and $09CC after
            // the task starts. The host effect uses a different clock.
            var x = game.Player;
            if (previous.Charge is { PaletteLevel: 1, FirstStored: 0 } charge &&
                (charge.SecondStored != 0 || charge.SaberStored != 0) && x.Health > 0 && (x.X3LogicCounter & 15) == 0)
                ring.Submit(7);
            // $04:AD81 clears a charged effect on release.
            if (previous.Charge.Phase is 6 or 8 or 10 && now.Charge.Phase == 0)
                ring.Submit(3);
            // Entry dispatch precedes the host kick impulse and can
            // immediately leave the slide or accept a new jump.
            if (previous.SlideEntry) ring.Submit(0x12);
            if (previous.KickEntry) ring.Submit(8);
            if (previous.Air && x.WalkingOnly) ring.Submit(9);
        }

        private void CapsuleRequests(Actors now)
        {
            if (!previous.Capsule && now.Capsule) ring.Submit(0xF1);
            if (now.Transmission is not { } current) return;
            switch (previous.Transmission?.Phase)
            {
                case null or Hologram.Phase.Initialize when current.Phase == Hologram.Phase.MaterializeStart:
                    // $05:C854 resets the charged actions through
                    // $04:8E9A before sending the control command.
                    ring.Submit(3);
                    ring.Submit(0xF6);
                    break;
                case Hologram.Phase.DematerializeStart:
                    ring.Submit(0xF5);
                    break;
                case Hologram.Phase.Dematerialize:
                    var frame = X3CapsuleHologramData.Animations[current.Animation][current.Entry];
                    if ((frame.Flags & 0x40) != 0) ring.Submit(0xF1);
                    break;
            }
        }

        public void Produce(int sample, ActorInputs scene)
        {
            var now = Capture();
            PlayerRequests(now);
            CapsuleRequests(now);
            previous = now;
            foreach (var cue in cues)
            {
                Assert.Equal(OriginalGame.X3, cue.Game);
                if (cue.Source == typeof(X3CapsuleDialogueHUD).FullName)
                {
                    Assert.Equal(0x1E, cue.Command);
                    Assert.False(pendingText);
                    pendingText = true;
                }
                // Stock, landing and wall kick use the dispatch above.
                // A buffered arm jump has an impulse without $04:8470.
                else if (cue.Source != nameof(Player) ||
                    cue.Command is not (7 or 9) && (cue.Command != 8 || game.Player.NormalJumping))
                    ring.Submit(cue.Command);
            }
            cues.Clear();
            ring.Compare(sample, scene.Expected);
            ring.Publish(scene.Memory);
        }

        public void Finish(int sample, ReadOnlySpan<byte> display, bool? portReady)
        {
            // $60 runs the message task after the actor pass.
            if (pendingText)
            {
                text++;
                ring.Submit(0x1E);
                pendingText = false;
            }
            ring.Compare(sample, display);
            ring.Respond(portReady);
        }
    }

    [Fact]
    public void TheCommandRingCannotOverwriteAnUnacknowledgedRequest()
    {
        byte[] state = new byte[8192];
        var ring = new X3CommandRing(state);
        for (byte command = 1; command <= 15; command++) ring.Submit(command);
        Assert.Throws<InvalidOperationException>(() => ring.Submit(16));
        Assert.Equal((15, 0), (ring.Requests, ring.Accepted));
        ring.Respond(true);
        ring.Submit(16);
        ring.Publish(state);
        Assert.Equal((0, 2, 2, 16), ((int)state[0x9D3], (int)state[0x9D4], (int)state[0x9A4], (int)state[0x9C0]));
    }

    [Fact]
    public void APortResponseAdvancesAtMostOnePendingCommand()
    {
        byte[] state = new byte[8192];
        state[0x9D3] = state[0x9D4] = 30;
        var ring = new X3CommandRing(state);
        ring.Respond(null);
        ring.Submit(8);
        ring.Submit(5);
        Assert.Throws<InvalidDataException>(() => ring.Respond(null));
        ring.Respond(false);
        ring.Publish(state);
        Assert.Equal((2, 30, 8, 5), ((int)state[0x9D3], (int)state[0x9D4], (int)state[0x9C0], (int)state[0x9A2]));
        ring.Respond(true);
        ring.Publish(state);
        Assert.Equal((2, 0, 5), ((int)state[0x9D3], (int)state[0x9D4], (int)state[0x9A2]));
        ring.Respond(true);
        ring.Respond(true);
        Assert.Equal((2, 2), (ring.Requests, ring.Accepted));
    }
}
