using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Players;
using Xunit;
using Hologram = XSharp.Engine.Players.X3ArmorCapsuleHologramControl;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    private sealed class Palettes
    {
        private readonly BaseEngine game;
        private readonly Dictionary<PaletteAnimation, int> frames = new();
        private SnesBusterChargeControl.State charge;
        private byte selection;
        private int palette;
        private Hologram.Phase? transmission;
        private int full, partial, window, simultaneous;
        public (int, int, int, int) Totals => (full, partial, window, simultaneous);

        public Palettes(BaseEngine game)
        {
            this.game = game;
            charge = game.Player.NativeBusterChargeState;
            selection = game.X3ChargeSelection;
            palette = game.CurrentResourceState.Palette;
            transmission = HologramPhase();
            Animate();
        }

        private Hologram.Phase? HologramPhase() =>
            game.Entities.OfType<X3ArmorCapsuleHologramEffect>().SingleOrDefault(h => h.Alive)?.ControlState?.Phase;

        private int Animate()
        {
            int changes = 0;
            foreach (var cycle in game.Entities.OfType<PaletteAnimation>())
            {
                if (!cycle.Alive || cycle.UseControllerSlot || cycle.CameraEventSlotAddress is < 0x1818 or >= 0x1D18)
                    continue;
                if (!frames.TryGetValue(cycle, out int previous) || cycle.AnimationFrame != previous) changes++;
                frames[cycle] = cycle.AnimationFrame;
            }
            return changes;
        }

        private int PlayerRequests()
        {
            var now = game.Player.NativeBusterChargeState;
            // $04:AF17 tests the countdown before the charge tier can
            // change. Release at $04:B71F is an independent request.
            int changes = charge is { PaletteLevel: not 0, PaletteTimer: 1 } ? 1 : 0;
            if (charge.Phase is 6 or 8 or 10 && now.Phase == 0) changes++;
            if (charge.SecondStored != 0 && now.SecondStored == 0) changes++;
            if (selection != game.X3ChargeSelection)
            {
                // $04:B71F restores the player and $04:B090 the weapon.
                // An equipped weapon may also have its own palette.
                Assert.Equal(0, game.X3ChargeSelection);
                changes += 2;
            }
            charge = now;
            selection = game.X3ChargeSelection;
            return changes;
        }

        private void Project(byte[] scene)
        {
            int all = palette == game.CurrentResourceState.Palette ? 0 : 1;
            palette = game.CurrentResourceState.Palette;
            int part = PlayerRequests();
            // $07:C49B selects the reinforced gunner palette on entry.
            if (game.Entities.OfType<HeadGunnerBase>().Any(g => g.Alive && g.ControllerAge == 1 &&
                g.GunnerPalette == HeadGunnerBase.PaletteFor(true)))
                all = 1;
            var phase = HologramPhase();
            if (phase != transmission)
            {
                // $05:C848 selects $E4, then $05:C854 clears the full
                // request through the player's partial restore.
                if (phase == Hologram.Phase.MaterializeStart)
                {
                    all = 0;
                    part++;
                }
                if (phase == Hologram.Phase.Retire) all = 1;
            }
            transmission = phase;
            // $04:BC8F increments the existing count in the small list.
            scene[0x1F1A] = checked((byte)palette);
            scene[0xA1] = checked((byte)(all + Animate()));
            scene[0xA2] = checked((byte)part);
            scene[0xA3] = scene[0xA5] = 0;
        }

        private static (byte, byte, byte, byte, byte) Inputs(byte[] scene) =>
            (scene[0x1F1A], scene[0xA1], scene[0xA2], scene[0xA3], scene[0xA5]);

        public void Produce(ActorInputs inputs, int sample, Capsule capsule, bool reading, X3CapsuleDialogueHUD? hud)
        {
            var expected = Inputs(inputs.Expected);
            var scene = inputs.Memory;
            Project(scene);
            capsule.Produce(inputs, reading, hud);
            var current = Inputs(scene);
            Assert.True(expected == current, $"Input {sample}, expected palette {expected}, got {current}.");
            full += scene[0xA1];
            partial += scene[0xA2];
            if (scene[0xA3] != 0) window++;
            if (scene[0xA1] != 0 && scene[0xA2] != 0) simultaneous++;
        }
    }
}
