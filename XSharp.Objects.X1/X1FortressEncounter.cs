using System.Linq;
using XSharp.Engine.Demos;

using XSharp.Engine;
using XSharp.Engine.Entities.Logical;

namespace XSharp.Objects.X1;

/// <summary>The first fortress encounter has two independent stage latches.
/// The door reads the progress once, then waits on the release signal.</summary>
public sealed class X1FortressEncounter : LogicalEntity, IMovieActorState
{
    public byte Progress { get; private set; }
    public byte Release { get; private set; }

    public static X1FortressEncounter For(BaseEngine engine)
    {
        foreach (var state in engine.Entities.OfType<X1FortressEncounter>())
            if (!state.MarkedToRemove)
                return state;
        var encounter = engine.Entities.Create<X1FortressEncounter>().Target;
        encounter.Spawn();
        return encounter;
    }

    // $83:E933, $88:DBE4 and $88:D7FA write the encounter progress.
    public void ReachArmor() => Progress = 1;
    public void BreakArmor() => Progress = 2;
    public void DefeatVile() => Progress = 3;
    public void SignalRelease() => Release = 0x10;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    object IMovieActorState.DescribeMovieActor() => new { Progress, Release };
}
