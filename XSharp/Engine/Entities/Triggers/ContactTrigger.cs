using System;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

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
    public static readonly Box DefaultBounds = new(-16, -16, 32, 32);

    protected EntryTrigger() => Hitbox = DefaultBounds;

    [XSharp.Serialization.NotSerializable] private FilterLink filterLink;

    [Property]
    public string FilterName
    {
        get => GetConfigurationValue<string>(nameof(FilterName), null);
        set => SetConfigurationValue(nameof(FilterName), value);
    }

    protected bool PassesFilter(Entity actor)
    {
        string name = FilterName;
        // A missing optional filter leaves the ordinary actor restrictions in place.
        return string.IsNullOrWhiteSpace(name) || filterLink.Resolve(this, name)?.Passes(actor) != false;
    }

    protected virtual bool AcceptsActor(Entity entity) => true;

    protected override bool CheckTouching(Entity entity) =>
        Enabled && AcceptsActor(entity) && base.CheckTouching(entity) && PassesFilter(entity);

    protected override bool AcceptsSimulatedContact(Entity actor) => AcceptsActor(actor) && PassesFilter(actor);

    protected override void OnStartTrigger(Entity entity)
    {
        base.OnStartTrigger(entity);
        if (CanContinueTrigger(entity, requireContact: true)) TryTrigger(entity);
    }
}

public abstract class ContactTrigger : EntryTrigger
{
    [Property] public TriggerActivators Activators { get; set; } = TriggerActivators.Player;

    protected override bool AcceptsActor(Entity entity)
    {
        var kind = entity switch
        {
            Player => TriggerActivators.Player,
            Enemy => TriggerActivators.Enemies,
            Sprite => TriggerActivators.OtherSprites,
            _ => TriggerActivators.None
        };
        return (MaxTriggers == 0 || Triggers < MaxTriggers) && (Activators & kind) != 0;
    }

    protected static int RefireFrames(double seconds) =>
        (int)System.Math.Clamp(System.Math.Ceiling(seconds * Consts.TICKRATE), 1, int.MaxValue);
}
