namespace XSharp.Engine.Players;

/// <summary>Native scene signals consumed by actor5C. Implementations may use
/// a HUD or another host; the hologram does not depend on a renderer or HUD type.</summary>
public interface IX3CapsuleDialogueSignals
{
    X3ArmorCapsuleHologramControl.Dialogue DialogueSignals { get; }
}
