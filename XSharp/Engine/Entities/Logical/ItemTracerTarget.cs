using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Authored scanner hint. Original X2 type1/id3B records use these
/// independent points; they are not inferred from nearby collectible sprites.</summary>
[Entity("info_item_tracer_target")]
public sealed class ItemTracerTarget : Entity, IEnableDisable
{
    [Property] public bool Enabled { get; set; } = true;
    protected override bool ContactsEnabledByDefault => false;

    protected override Box GetHitbox()
    {
        return new(-1, -1, 2, 2);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = true;
    }
    [Input]
    public void Enable()
    {
        Enabled = true;
    }

    [Input]
    public void Disable()
    {
        Enabled = false;
    }

    [Input]
    public void Toggle()
    {
        Enabled = !Enabled;
    }
}
