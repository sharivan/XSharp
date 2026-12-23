using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Levels;
using Keys = XSharp.Engine.Keys;

internal static class VileEscapeSmoke
{
    internal static int Run(BaseEngine engine, string file, Action<Keys> input, bool unpowered)
    {
        engine.LoadLevel(LevelDefinition.FromFile(file, unpowered ? StageVariant.Original : StageVariant.CatfishDefeated), 1);
        Traverse(engine, input, unpowered, 9, 0);
        return 0;
    }

    internal static int Traverse(BaseEngine engine, Action<Keys> input, bool unpowered, int destination, int checkpoint)
    {
        var player = engine.Player;
        var lift = engine.Entities.OfType<VileLift>().Single(l => l.ShaftCenter == 3712);
        var clock = engine.Entities.OfType<VileCountdown>().Single(c => !c.IsTens);
        int frame = 0;
        int[] starts = [3976, 4200, 4504];
        int[] lengths = [8, 10, 8];
        int X() => player.Origin.X.Floor();
        int Y() => player.Origin.Y.Floor();
        string Info() => $"t={frame} X={player.Origin} {player.State} v={player.Velocity} camera={engine.Camera.LeftTop} lift={lift.Alive} {lift.State} {lift.Origin} clock={clock.Remaining} hp={player.Health}";
        void Tick(Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
            frame++;
            if (player.Dying || frame > 3600) throw new InvalidOperationException(Info());
        }
        void Until(Func<bool> ready, Keys keys, int limit, string step)
        {
            while (!ready() && limit-- > 0) Tick(keys);
            if (!ready()) throw new InvalidOperationException($"{step} {Info()}");
        }

        try
        {
            Until(() => player.Standing && player.Landed && !player.InputLocked, Keys.NONE, 500, "spawn");
            if (destination != 9)
            {
                for (int t = 0; t < 128; t++) Tick(Keys.RIGHT | (t % 33 < 29 ? Keys.DASH : 0));
                if (engine.CurrentCheckpoint.Point != 1) throw new InvalidOperationException("checkpoint " + Info());
            }
            Until(() => X() >= 2716, Keys.RIGHT, 280, "edge");
            Until(() => Y() >= 790, Keys.NONE, 80, "drop");
            Until(() => X() <= 2657, Keys.LEFT, 90, "turn");
            Until(() => Y() >= 1155, Keys.NONE, 180, "bottom");
            // Shoot the three moving hubs before entering their solid shafts.
            foreach (int drill in new[] { 2928, 3184, 3440 })
            {
                for (int t = 0; X() < drill - 52 && t < 270; t++)
                    Tick(Keys.RIGHT | (t % 32 < 28 ? Keys.DASH : 0));
                var body = engine.Entities.OfType<XSharp.Enemies.X3.DrillWaying>().Single(x => x.Origin.X.Floor() == drill);
                for (int i = 0; i < 500 && body.Alive; i++)
                {
                    Tick((i % 6 == 0 ? Keys.SHOT : 0) | (i < 215 && i % 46 < 27 ? Keys.JUMP : 0));
                }
                if (body.Alive) throw new InvalidOperationException("drill " + Info());
            }
            for (int t = 0; X() < 3670 && t < 300; t++)
                Tick(Keys.RIGHT | (t % 32 < 28 ? Keys.DASH : 0));
            Until(() => X() >= 3710, Keys.RIGHT, 80, "lift");
            if (!lift.Alive || !player.Landed) throw new InvalidOperationException("missed lift " + Info());
            if (unpowered)
            {
                for (int i = 0; i < 120; i++) Tick(Keys.NONE);
                if (lift.State != VileLift.Phase.Unpowered || lift.Origin.Y != 1184)
                    throw new InvalidOperationException("unpowered " + Info());
                Until(() => X() >= 3768, Keys.RIGHT, 72, "wall");
                for (int i = 0; Y() > 360 && i < 750; i++)
                    Tick(Keys.RIGHT | (i % 22 < 20 ? Keys.JUMP : 0));
                if (Y() > 365) throw new InvalidOperationException("wall jumps " + Info());
            }
            else
            {
                Until(() => lift.State == VileLift.Phase.Stopped, Keys.NONE, 720, "ascent");
                Until(() => X() >= 3735, Keys.RIGHT, 28, "deck edge");
                Until(() => X() >= 3800, Keys.RIGHT | Keys.JUMP | Keys.DASH, 65, "disembark");
            }
            Until(() => X() >= 3956, Keys.RIGHT, 180, "first block");
            if (!player.Landed || !clock.Alive || clock.Remaining == 0 || player.GodMode || player.NoClip)
                throw new InvalidOperationException("approach " + Info());
            for (int section = 0; section < starts.Length; section++)
                for (int i = 0; i < lengths[section]; i++)
                    if (engine.World.ForegroundLayout.GetMapFrom((starts[section] + 16 * i, 424)) !=
                        engine.ResolveLevelMap("ForegroundTilemap", 330))
                        throw new InvalidOperationException("premature collapse " + Info());
            // Dash jump across each collapsing strip and the last open gap.
            foreach (int target in new[] { 3956, 4180, 4460, 4615 })
            {
                for (int t = 0; X() < target && t < 180; t++)
                    Tick(Keys.RIGHT | (t % 32 < 28 ? Keys.DASH : 0));
                if (X() < target || Y() > 405) throw new InvalidOperationException("bridge " + Info());
                if (target < 4615)
                    for (int t = 0; t < 38; t++) Tick(Keys.RIGHT | Keys.JUMP | Keys.DASH);
            }
            if (!player.Landed) throw new InvalidOperationException("last block " + Info());
            Until(() => X() >= 4770, Keys.RIGHT | Keys.JUMP | Keys.DASH, 110, "jump");
            Until(() => X() >= 5038, Keys.RIGHT, 225, "transporter step");
            for (int i = 0; i < 6; i++) Tick(Keys.RIGHT | Keys.JUMP);
            Until(() => player.EncounterHeld, Keys.RIGHT, 55, "pad");
            for (int section = 0; section < 3; section++)
            {
                int start = starts[section];
                for (int block = 0; block < lengths[section]; block++)
                {
                    var map = engine.World.ForegroundLayout.GetMapFrom((start + block * 16, 424));
                    int expected = section != 0 ? 0 : block % 4 == 2 ? 72 : 73;
                    if (map != engine.ResolveLevelMap("ForegroundTilemap", expected))
                        throw new InvalidOperationException($"Unchanged floor at {section}/{block}: {map?.ID} {Info()}");
                }
            }
            Until(() => engine.Player != player, Keys.NONE, 60, "return");
            if (engine.CurrentStage != destination || engine.CurrentCheckpoint.Point != checkpoint)
                throw new InvalidOperationException($"Unexpected transporter destination {engine.CurrentStage}/{engine.CurrentCheckpoint.Point}.");
            Console.WriteLine($"Escape OK. Powered={!unpowered}, 26 blocks, return to {destination}/{checkpoint} in {frame} ticks.");
            return frame;
        }
        finally { input(Keys.NONE); }
    }
}
