using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class BeeBladerSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        engine.PlayerGodMode = true;
        var ships = engine.Entities.OfType<BeeBlader>().OrderBy(e => e.DeckCenterX).ToArray();
        if (ships.Length != 2)
            throw new InvalidOperationException($"Expected two Intro ships, got {ships.Length}.");
        foreach (var ship in ships)
        {
            int center = ship.DeckCenterX;
            int floor = ship.DeckSurfaceY;
            var layout = engine.World.ForegroundLayout;
            int Tile(int x, int y) => (int)layout.GetMapFrom(new Vector(x, y))!.CollisionData;
            if (Tile(center, floor) == 0 || Tile(center, 592) != 0)
                throw new InvalidOperationException($"Invalid starting terrain at {center}/{floor}.");

            var events = new List<string>();
            ship.DeckBreak += _ => events.Add("break");
            ship.DeckLand += _ => events.Add("land");
            int wreckX = 0;
            ship.WreckSettle += (_, _) =>
            {
                wreckX = ship.Origin.X.Floor();
                events.Add("settle");
            };
            bool singleHit = !engine.UseOriginalObjectSlots && ship == ships[1];
            var player = engine.Player;
            player.Origin = (center - 144, floor - 17);
            player.Velocity = Vector.NULL_VECTOR;
            engine.Camera.SetOrigin(player.Origin);
            var saved = engine.CameraConstraintsBox;
            bool locked = false, open = false, round = false, missile = false, deployed = false;
            int decisions = 0;
            int ticks = 0, hits = 0;
            for (int i = 0; i < 1000 && events.Count < 3; i++)
            {
                input(player.Origin.X < center + 32 ? Keys.RIGHT : Keys.NONE);
                // Supply just the attack choices. Let both real projectiles and the
                // auxiliary enemy run before applying controlled damage.
                if (ship.Alive && ship.Motion.Choosing)
                    engine.RNG.UpdateSeed(++decisions switch { 1 => 14, 2 => 21, _ => 1 });
                BaseEngine.RunSingleFrame();
                if (ship.Alive && !ship.Invincible && ship.Health > 0 && decisions >= 3 && ++ticks % 18 == 0)
                {
                    player.Hurt(ship, singleHit ? 32 : 4);
                    hits++;
                }
                if (ship.Alive && engine.CameraConstraintsBox.Left == center - 108 &&
                    engine.CameraConstraintsBox.Width == engine.Camera.Width)
                    locked = true;
                if (events.Count > 0 && Tile(center, floor) == 0)
                    open = true;
                foreach (var shot in engine.Entities.OfType<BeeBladerShot>().Where(s => s.Alive))
                {
                    round |= shot.CurrentAnimation.CurrentFrame == 13;
                    missile |= shot.CurrentAnimation.CurrentFrame == 2;
                }
                deployed |= engine.Entities.OfType<XSharp.Enemies.X1.BallDeVoux>().Any(e => e.Alive &&
                    System.Math.Abs(e.Origin.X.Floor() - center) < 175);
            }
            input(Keys.NONE);
            for (int i = 0; i < 3; i++)
                BaseEngine.RunSingleFrame();
            var bounds = engine.CameraConstraintsBox;
            var firstMap = layout.GetMapFrom(new Vector(wreckX - 68 + 16, 544))?.ID;
            Console.WriteLine($"Bee {center}: events={string.Join(',', events)}, hits={hits}, locked={locked}, open={open}, round={round}, missile={missile}, deployed={deployed}, " +
                $"surface={Tile(center, 592)}, wreckX={wreckX}, firstMap={firstMap}, player={player.Origin}, limits={bounds}, saved={saved}.");
            if (!events.SequenceEqual(new[] { "break", "land", "settle" }) || hits != (singleHit ? 1 : 8) || !locked || !open ||
                !round || !missile || !deployed || Tile(center, 592) == 0 || firstMap != 747 || Tile(wreckX, 576) == 0 || ship.Alive ||
                bounds.Left != saved.Left || bounds.Right != saved.Right)
                throw new InvalidOperationException($"Incomplete Bee Blader encounter at {center}.");
        }
        return 0;
    }
}
