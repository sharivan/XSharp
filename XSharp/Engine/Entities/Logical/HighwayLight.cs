using XSharp.Engine.Timing;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Fixed-color subtraction on foreground tiles and high OBJ palettes.
/// The camera's left edge determines the distance to either light source.</summary>
[Entity("env_highway_light")]
public sealed class HighwayLight : LogicalEntity
{
    private string anchors;

    /// <summary>Increasing horizontal scroll positions, in pixels, separated by spaces.</summary>
    [Property]
    public string Anchors
    {
        get => anchors;
        set
        {
            Control.SetAnchors(value);
            anchors = value;
        }
    }

    public X1HighwayColor Control { get; } = new();
    public override bool UpdateAfterCamera => true;
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // The player slot exists with zero HP before the spawn pass. That
        // placeholder must not permanently switch the controller to death mode.
        if (Enabled && Engine.Camera != null && Engine.Player is { Alive: true } player)
            Control.Advance(Engine.Camera.Left.Floor(), player.Dying || player.Health <= 0, player.X1LogicPhase);
    }
}
