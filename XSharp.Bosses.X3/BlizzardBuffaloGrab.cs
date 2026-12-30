using XSharp.Engine;
using XSharp.Engine.Entities;

using Control = XSharp.Bosses.X3.BlizzardBuffaloControl;

namespace XSharp.Bosses.X3;

/// <summary>Adapts one Buffalo's grab dispatch to the engine's owner-checked player capture.</summary>
[XSharp.Serialization.Serializable]
internal sealed class BlizzardBuffaloGrab
{
    // The player stores the original movement, pose and collision settings.
    // The body controller owns both shared struggle counters.
    private EntityReference<Player>? held;

    private static bool Available(Entity owner, Player player) =>
        owner.Alive && !owner.MarkedToRemove && player.Alive && !player.MarkedToRemove &&
        !player.Dying && player.Health > 0 && !player.GodMode && !player.NoClip;

    public Control.Input Prepare(Entity owner, Player? player, Control control,
        Control.Input input, bool overlapsAfterMove)
    {
        bool defeated = input.PlayerDefeated || player is not { Alive: true, Dying: false, MarkedToRemove: false }
            || player.Health <= 0;

        if (control.State != Control.Phase.Carrying || defeated || player is null ||
            held?.Target != player || player.CaptureOwner != owner || !Available(owner, player))
            Release(owner);

        // $03:CC4C uses the direct overlap test, bypassing ordinary contact invincibility.
        bool grab = control.State == Control.Phase.GrabRun && overlapsAfterMove && !defeated &&
            player is not null && player.CanBeCapturedBy(owner);

        // $03:CFB4 samples the mapped Jump edge once per carrying dispatch.
        bool struggle = held?.Target is { InputLocked: false } target &&
            ((target.Keys & ~target.LastKeys) & Keys.JUMP) != Keys.NONE;

        return input with { PlayerDefeated = defeated, GrabContact = grab, Struggle = struggle };
    }

    public void Apply(Entity owner, Player? player, Control control, Control.Result result)
    {
        if (result.Capture && player is not null && Available(owner, player) && player.TryCapture(owner))
        {
            held = owner.Factory.GetReferenceTo(player);
            player.RequestX3CapturePose(owner);
        }

        if (held is null)
            return;

        if (player is null || held.Target != player || player.CaptureOwner != owner || !Available(owner, player))
        {
            Release(owner);
            return;
        }

        if (result.TurnPlayer)
            player.Direction = player.Direction.Oposite();

        // Even the wall/escape dispatch writes the original pre-probe anchor before release.
        if (result.HeldPlayer is not { } anchor ||
            !player.SetCapturedPose(owner, anchor, hidden: false, allowWeapons: false) ||
            result.Release || result.StartDefeat || result.Remove || control.State != Control.Phase.Carrying)
            Release(owner);
    }

    public void Release(Entity owner)
    {
        held?.Target?.ReleaseCapture(owner);
        held = null;
    }
}
