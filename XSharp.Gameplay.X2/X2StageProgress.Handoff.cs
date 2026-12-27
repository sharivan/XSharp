using System.Globalization;
using XSharp.Engine.Levels;

namespace XSharp.Gameplay.X2;

public sealed partial class X2StageProgress
{
    /// <summary>Resolve a numbered X2 level package only after mode four starts.</summary>
    public X2SelectedStage PrepareStage(string x2LevelDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(x2LevelDirectory);
        var handoff = RequireHandoff();
        string file = handoff.Stage.ToString("D2", CultureInfo.InvariantCulture) + ".xlevel";
        return new(this, handoff, LevelDefinition.FromFile(Path.Combine(x2LevelDirectory, file)));
    }

    /// <summary>Use an existing authored level definition for the selected stage.</summary>
    public X2SelectedStage PrepareStage(LevelDefinition level)
    {
        ArgumentNullException.ThrowIfNull(level);
        return new(this, RequireHandoff(), level);
    }

    private X2StageHandoff RequireHandoff() => Selector.Handoff ??
        throw new InvalidOperationException("The X2 stage-selection handoff has not completed.");
}
