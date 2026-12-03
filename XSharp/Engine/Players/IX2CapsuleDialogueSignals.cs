namespace XSharp.Engine.Players;

/// <summary>Native X2 text-window status, independent of its renderer.</summary>
public interface IX2CapsuleDialogueSignals
{
    X2ArmorCapsuleHologramControl.Dialogue DialogueSignals { get; }
}
