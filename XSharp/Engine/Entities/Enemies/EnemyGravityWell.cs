using XSharp.Engine.Players;

namespace XSharp.Engine.Entities.Enemies;

internal interface IGravityWellField
{
    bool FieldActive { get; }
}

public abstract partial class Enemy
{
    private X3GravityReaction gravityReaction;
    private EntityReference<Sprite> gravitySource;
    private bool gravityControlled;
    private bool visibleBeforeGravity;

    public virtual GravityWellReaction GetGravityWellReaction(bool charged) => GravityWellReaction.None;
    protected static GravityWellReaction LookupX3GravityReaction(int actor, bool charged) =>
        (GravityWellReaction)X3GravityWellData.Response(actor, charged);

    internal bool HoldsGravityWell(Sprite source) =>
        gravityReaction is { Rising: true } && !Visible && Alive && !MarkedToRemove && gravitySource.Target == source;

    /// <summary>Some bosses own a separate field response in their combat controller.</summary>
    protected virtual bool TryBindGravityField(Sprite source, bool charged) => false;

    internal void BindGravityWell(Sprite source, bool charged, byte delay)
    {
        if (delay == 0 || gravityReaction != null || !Alive || MarkedToRemove || Broke || IsCrystallized) return;
        if (TryBindGravityField(source, charged)) return;
        var response = GetGravityWellReaction(charged);
        if (response == GravityWellReaction.None) return;
        gravitySource = Engine.Entities.GetReferenceTo(source);
        gravityReaction = new();
        gravityReaction.Begin(response, delay);
    }

    private void ReleaseGravityWell()
    {
        if (gravityControlled) Visible = visibleBeforeGravity;
        gravityControlled = false;
        gravityReaction = null;
        gravitySource = null;
    }

    private void AdvanceEnemyFrameWithGravityWell()
    {
        if (gravityReaction == null || !Alive || MarkedToRemove || Engine.Paused)
        {
            base.OnFrame();
            return;
        }
        Sprite source = gravitySource;
        bool active = source is IGravityWellField { FieldActive: true } && source.Alive && !source.MarkedToRemove;
        var position = Origin;
        var speed = Velocity;
        var result = gravityReaction.Step(ref position, ref speed, source?.Origin ?? default,
            active, unchecked((int)Engine.FrameCounter));
        if (result == X3GravityReaction.Result.Release) ReleaseGravityWell();
        if (result is X3GravityReaction.Result.Normal or X3GravityReaction.Result.Release)
        {
            base.OnFrame();
            return;
        }
        if (!gravityControlled) visibleBeforeGravity = Visible;
        gravityControlled = true;
        Origin = position;
        Velocity = speed;
        var camera = Engine.Camera;
        int x = position.X.Floor() - camera.Left.Floor(), y = position.Y.Floor() - camera.Top.Floor();
        Visible = x >= -32 && x < camera.Width.Floor() + 32 && y >= -32 && y < camera.Height.Floor() + 32;
        if (result == X3GravityReaction.Result.Destroy || x < -64 || x >= camera.Width.Floor() + 64 ||
            y < -64 || y >= camera.Height.Floor() + 64)
            Break();
    }

    protected override void OnPostThink()
    {
        if (!gravityControlled) base.OnPostThink();
    }
}
