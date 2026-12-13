using XSharp.Engine;
using XSharp.Engine.Entities.Items;

internal static class PenguinDropSmoke
{
    internal static int Run(BaseEngine engine)
    {
        engine.PlayerGodMode = true;
        engine.NoCameraConstraints = true;
        engine.Camera.FocusOn = null!;
        engine.Camera.SetOrigin((1911, 1392), false);
        engine.Player.Origin = (1850, 1423);
        engine.Player.Static = true;
        // Batton Bone uses row 1. Exercise the actual drop factory, including
        // the strict profile's choice of motion and the original slot offsets.
        T Drop<T>(ushort seed, int x) where T : Item
        {
            engine.RNG.UpdateSeed(seed);
            engine.DropOriginalX1Item((x, 1400), 1);
            return engine.Entities.OfType<T>().Single(item => item.Spawning && item.Origin.X.Floor() == x);
        }
        Item[] drops =
        [
            Drop<BigHealthRecover>(198, 1926),
            Drop<SmallHealthRecover>(159, 1900),
            Drop<BigAmmoRecover>(243, 1912),
            Drop<SmallAmmoRecover>(223, 1940)
        ];
        for (int i = 0; i < 80; i++)
        {
            BaseEngine.RunSingleFrame();
            foreach (var drop in drops)
            {
                int radius = drop is SmallAmmoRecover or SmallHealthRecover ? 4 : 6;
                if (!drop.UseX1RecoveryMotion || !drop.Alive || drop.Collected ||
                    drop.DrawBox.Bottom != drop.PixelOrigin.Y + radius ||
                    drop.CollisionBox.Bottom != drop.Origin.Y + radius || drop.Hitbox.Top != drop.Origin.Y - radius ||
                    drop.Hitbox.Left != drop.Origin.X - radius || drop.Hitbox.Right != drop.Origin.X + radius)
                    throw new InvalidOperationException($"Incorrect bounds for {drop.GetType().Name} at tick {i}.");
            }
        }
        foreach (var drop in drops)
            Console.WriteLine($"{drop.GetType().Name} at {drop.Origin}, draw {drop.DrawBox.Bottom}, collision {drop.CollisionBox.Bottom}, contact {drop.Hitbox.Bottom}, supported {drop.DurationFrameCounter}");
        if (drops.Any(drop => drop.DurationFrameCounter < 2 || drop.DrawBox.Bottom != 1439))
            throw new InvalidOperationException("Recovery drops did not settle on the cave floor.");
        return 0;
    }
}
