using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Levels;
using XSharp.Scripting;

namespace XSharp.Demo;

/// <summary>The Penguin demo's imported asset with Lua-authored map behavior.</summary>
public sealed class PenguinLevel : LevelDefinition
{
    private const string ScriptTarget = "$penguin.level";
    public PenguinLevel() : base("X1/Penguin", () => typeof(PenguinLevel).Assembly.GetManifestResourceStream("XSharp.Demo.Assets.Levels.Penguin.xlevel")
        ?? throw new FileNotFoundException("The imported Penguin level asset is missing.")) { }
    public override void OnLoaded(BaseEngine engine)
    {
        using var input = typeof(PenguinLevel).Assembly.GetManifestResourceStream("XSharp.Demo.Assets.Scripts.Penguin.lua")
            ?? throw new FileNotFoundException("The Penguin level script is missing.");
        using var reader = new StreamReader(input);
        engine.PrecacheScript("demo/penguin", reader.ReadToEnd());
        engine.AddLogicScript("demo/penguin", ScriptTarget);
    }
    public override void OnBossDoorOpening(BaseEngine engine, bool secondDoor)
        => Script(engine)?.CallFunction("OnBossDoorOpening", ScriptValue.From(secondDoor));
    public override void OnBossDoorClosed(BaseEngine engine, bool secondDoor)
        => Script(engine)?.CallFunction("OnBossDoorClosed", ScriptValue.From(secondDoor));
    private static LogicScript? Script(BaseEngine engine)
        => engine.Entities.OfType<LogicScript>().FirstOrDefault(entity => entity.TargetName == ScriptTarget);
}
