using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class X1ArmorTerrainSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        var layout = engine.World.ForegroundLayout;
        Map? block = null;
        for (int id = 0; id < 4096; id++)
            if (layout.GetMapByID(id) is { CollisionData: CollisionData.BREAKABLE, BrokenReplacement: not null } candidate)
            {
                block = candidate;
                break;
            }
        if (block == null)
            throw new InvalidOperationException("No imported native breakable/successor pair.");
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X1));
        engine.Player.Invincible = true;
        int x = engine.Player.Origin.X.Floor(), y = (engine.Player.Origin.Y.Floor() - 48) & ~15;
        Vector[] points = [(x - 8, y), (x + 8, y)];
        foreach (var point in points)
            layout.SetMapLocal(point, block);
        X1ArmorTerrainControl.State Clock() => (X1ArmorTerrainControl.State) typeof(Player).GetProperty("ArmorTerrainState", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine.Player)!;
        input(Keys.JUMP);
        int ticks = 0;
        while (Clock().Remaining != 2 && ticks < 45)
        {
            BaseEngine.RunSingleFrame();
            ticks++;
        }
        if (Clock().Remaining != 2 || points.Any(p => !ReferenceEquals(layout.GetMapFrom(p), block.BrokenReplacement)))
            throw new InvalidOperationException("Real jump did not break the imported terrain and begin its bonk pause.");
        var origin = engine.Player.Origin;
        var speed = engine.Player.Velocity;
        var fragments = engine.Entities.OfType<X1TerrainDebrisEffect>().ToArray();
        if (fragments.Length != 10)
            throw new InvalidOperationException("Two broken head tiles must allocate ten native terrain fragments.");
        var fragmentState = fragments.Select(effect => (effect.NativeSlot, effect.Origin, effect.Velocity, effect.OriginalControl.Tick, effect.OriginalControl.Remaining, effect.Visible)).ToArray();
        ushort seed = engine.RNG.Value;
        int CachedSheets() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("spriteSheets", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        int cachedSheets = CachedSheets();
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        for (int i = 0; i < 2; i++)
        {
            BaseEngine.RunSingleFrame();
            if (engine.Player.Origin != origin || engine.Player.Velocity != speed)
                throw new InvalidOperationException("Head bonk consumed upward speed or moved during its pause.");
        }
        state.Position = 0;
        using (var reader = new BinaryReader(state, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        layout = engine.World.ForegroundLayout;
        block = layout.GetMapByID(block.ID);
        fragments = engine.Entities.OfType<X1TerrainDebrisEffect>().ToArray();
        if (!fragmentState.SequenceEqual(fragments.Select(effect => (effect.NativeSlot, effect.Origin, effect.Velocity, effect.OriginalControl.Tick, effect.OriginalControl.Remaining, effect.Visible))) || engine.RNG.Value != seed)
            throw new InvalidOperationException("Terrain particle motion/animation/parity or RNG failed to round trip.");
        if (Clock().Remaining != 2 || points.Any(p => layout.GetMapFrom(p)?.CollisionData == CollisionData.BREAKABLE))
            throw new InvalidOperationException("Terrain/bonk state failed to round trip.");
        for (int i = 0; i < 3; i++)
            BaseEngine.RunSingleFrame();
        if (engine.Player.Origin.Y >= origin.Y)
            throw new InvalidOperationException("X did not resume ascending after the pause.");
        input(Keys.NONE);
        for (int i = 0; i < 120; i++)
            BaseEngine.RunSingleFrame();
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
        engine.EquipArmor(ArmorParts.Helmet, null);
        x = engine.Player.Origin.X.Floor();
        y = engine.Player.Origin.Y.Floor();
        int wallX = (x + 32) & ~15;
        var wall = Enumerable.Range(0, 5).Select(i => new Vector(wallX, y - 64 + i * 16) + Consts.WORLD_OFFSET).ToArray();
        foreach (var point in wall)
            layout.SetMapLocal(point, block);
        bool kicked = false;
        bool requestedKick = false;
        for (int tick = 0; tick < 65; tick++)
        {
            bool kick = tick > 9 && !requestedKick && engine.Player.CanWallJump;
            if (kick)
                requestedKick = true;
            input((tick >= 1 && tick <= 60 ? Keys.RIGHT : Keys.NONE) |
                (tick >= 1 && tick <= 8 || kick || requestedKick && tick <= 45 ? Keys.JUMP : Keys.NONE));
            BaseEngine.RunSingleFrame();
            kicked |= wall.Any(p => layout.GetMapFrom(p)?.CollisionData != CollisionData.BREAKABLE);
        }
        if (!kicked)
            throw new InvalidOperationException("X1 boot wall kick did not break terrain through real inputs.");
        if (CachedSheets() != cachedSheets)
            throw new InvalidOperationException("Terrain effects loaded graphics after precache.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            nativeX1ArmorTerrain = true,
            importedSuccessor = true,
            twoUpdatePause = true,
            retainedVelocity = true,
            mapAndClockRoundTrip = true,
            nativeDebris = true,
            fragmentAndRngRoundTrip = true,
            noLateGraphics = true,
            bootKick = true,
            noRom = engine.ROMPath == null
        }));
        return 0;
    }
}
