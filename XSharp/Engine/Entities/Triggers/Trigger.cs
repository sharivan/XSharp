namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger")]
public class Trigger : EntryTrigger
{
    [Property]
    public new bool Once
    {
        get => base.Once;
        set => MaxTriggers = value ? 1 : uint.MaxValue;
    }

    [Property]
    public new uint MaxTriggers
    {
        get => base.MaxTriggers;
        set => base.MaxTriggers = value;
    }

    public Trigger()
    {
    }
}