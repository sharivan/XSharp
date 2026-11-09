using XSharp.Engine;
using XSharp.Engine.Levels;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Demo;

/// <summary>The Penguin demo's authored logic, layered over its imported asset.</summary>
public sealed class PenguinLevel : LevelDefinition
{
    public PenguinLevel() : base("X1/Penguin", () => typeof(PenguinLevel).Assembly.GetManifestResourceStream("XSharp.Demo.Assets.Levels.Penguin.xlevel")
        ?? throw new FileNotFoundException("The imported Penguin level asset is missing.")) { }
    public override void OnLoaded(BaseEngine engine) => engine.PrecacheSound("Chill Penguin", @"OST\X1\12 - Chill Penguin.mp3");
    public override void OnReady(BaseEngine engine) => engine.PlayOST("Chill Penguin", 83, 50.152);
    public override void OnBossDoorOpening(BaseEngine engine, bool secondDoor)
    {
        if (engine.World.ForegroundLayout.SceneColCount > 30)
        {
            if (secondDoor)
            {
                Scene scene = engine.World.ForegroundLayout.GetSceneFrom(1, 29);
                scene.SetMap(new Cell(7, 15), engine.World.ForegroundLayout.GetMapByID(0x176));
                scene.SetMap(new Cell(8, 15), engine.World.ForegroundLayout.GetMapByID(0x207));
                scene.SetMap(new Cell(9, 15), engine.World.ForegroundLayout.GetMapByID(0x20f));

                scene = engine.World.ForegroundLayout.GetSceneFrom(1, 30);
                scene.SetMap(new Cell(7, 0), engine.World.ForegroundLayout.GetMapByID(0x177));
                scene.SetMap(new Cell(8, 0), engine.World.ForegroundLayout.GetMapByID(0x1b0));
                scene.SetMap(new Cell(9, 0), engine.World.ForegroundLayout.GetMapByID(0x20b));
            }
            else
            {
                Scene scene = engine.World.ForegroundLayout.GetSceneFrom(1, 28);
                scene.SetMap(new Cell(7, 15), engine.World.ForegroundLayout.GetMapByID(0x177));
                scene.SetMap(new Cell(8, 15), engine.World.ForegroundLayout.GetMapByID(0x1b0));
                scene.SetMap(new Cell(9, 15), engine.World.ForegroundLayout.GetMapByID(0x20b));

                scene = engine.World.ForegroundLayout.GetSceneFrom(1, 29);
                scene.SetMap(new Cell(7, 0), engine.World.ForegroundLayout.GetMapByID(0x177));
                scene.SetMap(new Cell(8, 0), engine.World.ForegroundLayout.GetMapByID(0x1b0));
                scene.SetMap(new Cell(9, 0), engine.World.ForegroundLayout.GetMapByID(0x20b));
            }
        }
    }

    public override void OnBossDoorClosed(BaseEngine engine, bool secondDoor)
    {
        if (engine.World.ForegroundLayout.SceneColCount > 30)
        {
            if (secondDoor)
            {
                Scene scene = engine.World.ForegroundLayout.GetSceneFrom(1, 29);
                scene.SetMap(new Cell(7, 15), engine.World.ForegroundLayout.GetMapByID(0x172));
                scene.SetMap(new Cell(8, 15), engine.World.ForegroundLayout.GetMapByID(0x173));
                scene.SetMap(new Cell(9, 15), engine.World.ForegroundLayout.GetMapByID(0x174));

                scene = engine.World.ForegroundLayout.GetSceneFrom(1, 30);
                scene.SetMap(new Cell(7, 0), engine.World.ForegroundLayout.GetMapByID(0x172));
                scene.SetMap(new Cell(8, 0), engine.World.ForegroundLayout.GetMapByID(0x173));
                scene.SetMap(new Cell(9, 0), engine.World.ForegroundLayout.GetMapByID(0x174));
            }
            else
            {
                Scene scene = engine.World.ForegroundLayout.GetSceneFrom(1, 28);
                scene.SetMap(new Cell(7, 15), engine.World.ForegroundLayout.GetMapByID(0x172));
                scene.SetMap(new Cell(8, 15), engine.World.ForegroundLayout.GetMapByID(0x173));
                scene.SetMap(new Cell(9, 15), engine.World.ForegroundLayout.GetMapByID(0x174));

                scene = engine.World.ForegroundLayout.GetSceneFrom(1, 29);
                scene.SetMap(new Cell(7, 0), engine.World.ForegroundLayout.GetMapByID(0x172));
                scene.SetMap(new Cell(8, 0), engine.World.ForegroundLayout.GetMapByID(0x173));
                scene.SetMap(new Cell(9, 0), engine.World.ForegroundLayout.GetMapByID(0x174));
            }
        }
    }

}
