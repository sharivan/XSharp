using XSharp.Engine;
using XSharp.Engine.Levels;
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
        if (engine.World.ForegroundLayout.SceneColCount <= 30) return;
        int left = secondDoor ? 29 : 28;
        PatchPanel(engine, left, 15, secondDoor ? [0x176, 0x207, 0x20F] : [0x177, 0x1B0, 0x20B]);
        PatchPanel(engine, left + 1, 0, [0x177, 0x1B0, 0x20B]);
    }

    public override void OnBossDoorClosed(BaseEngine engine, bool secondDoor)
    {
        if (engine.World.ForegroundLayout.SceneColCount <= 30) return;
        int left = secondDoor ? 29 : 28;
        PatchPanel(engine, left, 15, [0x172, 0x173, 0x174]);
        PatchPanel(engine, left + 1, 0, [0x172, 0x173, 0x174]);
    }

    private static void PatchPanel(BaseEngine engine, int sceneCol, int mapCol, int[] maps)
    {
        for (int row = 0; row < maps.Length; row++)
        {
            Vector position = (sceneCol * Consts.SCENE_SIZE + mapCol * Consts.MAP_SIZE,
                Consts.SCENE_SIZE + (7 + row) * Consts.MAP_SIZE);
            engine.World.ForegroundLayout.SetMapLocal(position, engine.ResolveLevelMap("ForegroundTilemap", maps[row]));
        }
    }
}
