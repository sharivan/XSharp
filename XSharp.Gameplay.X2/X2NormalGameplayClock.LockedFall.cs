using XSharp.Engine.Players;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

[Serializable]
internal readonly record struct X2LockedFallState(byte Lock6E, byte Low73, byte ActionA3,
    byte PriorityA2, byte Flags5E, byte Previous6A);

public sealed partial class X2NormalGameplayClock
{
    [XSharp.Serialization.NamedSnapshotOnly] private X2LockedFallState lockedFall;

    public byte LowHealthTimer => lockedFall.Low73;

    /// <summary>
    /// Visit the dry, externally locked fall, including the action request
    /// that sets it up. The ordinary actor, effect and terrain passes follow.
    /// </summary>
    public X2PlayerDispatchWork DispatchLockedFall(ulong smallSlots, byte life, byte maximumLife,
        X2BusterChargeControl charge)
    {
        ArgumentNullException.ThrowIfNull(charge);
        Start(X2NormalGameplayPhase.Player);
        previousX = X;
        previousY = Y;
        Charge(X2MainActorWorkPlanner.NormalEntryMasterCycles);
        LogicCounter = unchecked((byte)(LogicCounter + 1));
        var input = new X2PlayerDispatchInput(Held, Pressed, LogicCounter, smallSlots, Seed);
        var work = X2PlayerDispatchWorkPlanner.MeasureLockedFall(Player, input, charge, ref lockedFall,
            life, maximumLife);
        Charge(work.IntrinsicMasterCycles);
        Loader.Queue.Append(work.Transfers);
        Loader.Queue.ApplyArmDisplay(work.ArmDisplay, restore: false);
        Player = work.Player;
        Phase = X2NormalGameplayPhase.Terrain;
        return work;
    }
}
