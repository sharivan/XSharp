namespace XSharp.Engine.Players;

/// <summary>Native X1 text-window status, independent of the window renderer.</summary>
public interface IX1CapsuleDialogueSignals
{
    X1ArmorCapsuleHologramControl.Dialogue DialogueSignals { get; }
}
