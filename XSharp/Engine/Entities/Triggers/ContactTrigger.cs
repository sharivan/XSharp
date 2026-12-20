using System;
using XSharp.Engine.Entities.Enemies;

namespace XSharp.Engine.Entities.Triggers;

[Flags]
public enum TriggerActivators
{
    None = 0,
    Player = 1,
    Enemies = 2,
    OtherSprites = 4,
    AllSprites = Player | Enemies | OtherSprites
}

/// <summary>Authored volumes fire on entry. Subsequent contacts use each volume's own policy.</summary>
public abstract class EntryTrigger : BaseTrigger
{
    // Keep TriggerEvent available to existing projects and CLR subscribers.
    [Output("OnTrigger"), XSharp.Serialization.NotSerializable]
    public event TriggerEvent Activated
    {
        add => TriggerEvent += value;
        remove => TriggerEvent -= value;
    }

    protected override void OnStartTrigger(Entity entity)
    {
        base.OnStartTrigger(entity);
        TryTrigger(entity);
    }
}

public abstract class ContactTrigger : EntryTrigger
{
    [Property] public TriggerActivators Activators { get; set; } = TriggerActivators.Player;

    protected override bool CheckTouching(Entity entity)
    {
        var kind = entity switch
        {
            Player => TriggerActivators.Player,
            Enemy => TriggerActivators.Enemies,
            Sprite => TriggerActivators.OtherSprites,
            _ => TriggerActivators.None
        };
        return Enabled && (MaxTriggers == 0 || Triggers < MaxTriggers) &&
            (Activators & kind) != 0 && base.CheckTouching(entity);
    }

    protected static int RefireFrames(double seconds) =>
        (int)System.Math.Clamp(System.Math.Ceiling(seconds * Consts.TICKRATE), 1, int.MaxValue);
}
