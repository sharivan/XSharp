namespace XSharp.Engine.Entities.Logical;

public enum MapLoadReason { NewGame, Transition, LoadGame, Background }
public enum MapRound { None, NewMap, NewRound }

/// <summary>Schedules map activation on the owning layout's clock.</summary>
[Entity("logic_auto")]
public class LogicalAuto : LogicalEntity
{
    [Property] public string GlobalState { get; set; }
    [Property] public bool FireOnce { get; set; }

    [Output] public event LogicalEntityEvent OnMapSpawn;
    [Output] public event LogicalEntityEvent OnNewGame;
    [Output] public event LogicalEntityEvent OnMapTransition;
    [Output] public event LogicalEntityEvent OnLoadGame;
    [Output] public event LogicalEntityEvent OnBackgroundMap;
    [Output] public event LogicalEntityEvent OnMultiNewMap;
    [Output] public event LogicalEntityEvent OnMultiNewRound;

    private long activationFrame = -1;
    private MapLoadReason reason;
    private MapRound round;

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Activate(Engine.CurrentMapLoadReason);
    }

    /// <summary>Hosts with background maps or rounds may supply their load context here.</summary>
    public void Activate(MapLoadReason reason, MapRound round = MapRound.None)
    {
        this.reason = reason;
        this.round = round;
        activationFrame = LifecycleFrame + (long) System.Math.Ceiling(0.2 * Consts.TICKRATE);
    }

    protected internal override void OnLayoutClockChanged(long previousFrame, long nextFrame)
    {
        if (activationFrame >= 0)
            activationFrame = nextFrame + System.Math.Max(0, activationFrame - previousFrame);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (activationFrame < 0 || LifecycleFrame < activationFrame)
            return;

        activationFrame = -1;
        if (!Enabled || !string.IsNullOrEmpty(GlobalState) && Engine.LevelOutputs.GetGlobal(GlobalState).State != GlobalStatus.On)
            return;

        Engine.EntityOutputs.RunWithContext(new(this, null, this), FireActivation);
    }

    private void FireActivation()
    {
        switch (reason)
        {
            case MapLoadReason.NewGame: OnNewGame?.Invoke(this); break;
            case MapLoadReason.Transition: OnMapTransition?.Invoke(this); break;
            case MapLoadReason.LoadGame: OnLoadGame?.Invoke(this); break;
            case MapLoadReason.Background: OnBackgroundMap?.Invoke(this); break;
        }

        OnMapSpawn?.Invoke(this);
        if (round == MapRound.NewRound) OnMultiNewRound?.Invoke(this);
        else if (round == MapRound.NewMap) OnMultiNewMap?.Invoke(this);
        if (FireOnce) Kill();
    }
}
