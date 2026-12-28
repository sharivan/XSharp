using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

public enum OstrichSandPhase { None, Hidden, Visible, Complete }

public sealed partial class PaletteAnimation : ISceneOverlayEntity
{
    // $32 has a single slot for the program, both scroll counters and
    // the BG3 mask. Keep that association in the placement's save data.
    [NotStartupable]
    public OstrichSandPhase SandPhase
    {
        get => GetConfigurationValue(nameof(SandPhase), OstrichSandPhase.None);
        internal set => SetConfigurationValue(nameof(SandPhase), value);
    }

    internal bool IsOstrichSand => SandPhase != OstrichSandPhase.None;

    public static void CompleteOstrichSand(Entity receiver)
    {
        foreach (var actor in Engine.Entities.OfType<PaletteAnimation>())
            if (actor.IsOstrichSand && ReferenceEquals(Engine.EntityLayout(actor), Engine.EntityLayout(receiver)))
                actor.SandPhase = OstrichSandPhase.Complete;
    }

    private void AdvanceOstrichSand()
    {
        if (Engine.FreezingSprites || Engine.Paused) return;
        // $03:F55D zeroes only the integer words. The camera scanner
        // still uses the placement, independent of these running counters.
        if (!clock.Started)
        {
            Origin -= Origin.RoundToFloor();
            if (clock.Advance(data, true))
            {
                ImportedColors = null;
                ApplyFrame(true);
            }
        }
        int x = unchecked((ushort)(Engine.Player?.Origin ?? Engine.PlayerSpawnOrigin).X.Floor());
        if (SandPhase == OstrichSandPhase.Complete || x >= PresenceBounds.Right)
        {
            SandPhase = OstrichSandPhase.Complete;
            Respawnable = false;
            Kill();
            return;
        }
        if (x < PresenceBounds.Left)
        {
            SandPhase = OstrichSandPhase.Hidden;
            RetireForProximity();
            return;
        }

        // $03:F5C1..F5E3 publishes both counters before testing BG3.
        Origin += (4, -2);
        bool active = x >= ActivationBounds.Left && x < ActivationBounds.Right;
        SandPhase = active ? OstrichSandPhase.Visible : OstrichSandPhase.Hidden;
        if (active && (ILogicClockSource.GetTick(this) & 127) == 0)
            Engine.PlayNativeSound(OriginalGame.X2, 0x74, "Sandstorm", nameof(PaletteAnimation), "Song-17");
        bool changed = active && !Engine.Entities.OfType<X2CapsuleDialogueHUD>().Any(hud =>
            hud.Alive && !hud.MarkedToRemove && hud.DialogueSignals.Printing) && clock.Advance(data, true);
        if (changed) ImportedColors = null;
        ApplyFrame(changed);
    }

    public void RenderSceneOverlay(IRenderTarget target)
    {
        if (Enabled && SandPhase == OstrichSandPhase.Visible) Engine.DrawOstrichSand(Origin);
    }
}
