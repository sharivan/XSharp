using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using Keys = XSharp.Engine.Keys;

internal static class FrostShieldSmoke
{
    public static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.FrostShieldWeaponId;
        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        X3FrostShieldWeapon[] Shots() => engine.Entities.OfType<X3FrostShieldWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).ToArray();
        engine.PlayerGodMode = true;
        Require(engine.LevelAssetsPrecached && engine.Player.Landed, "Expected grounded startup.");
        Require(engine.TryUnlockWeapon(id) && engine.TrySelectWeapon(id), "Missing X3 Frost Shield.");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        if (engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && engine.CurrentStage == 4)
        {
            // Open submerged column in the exported stage. Hold X in place
            // so the projectile can reach the surface without scrolling away.
            var player = engine.Player;
            engine.NoCameraConstraints = true;
            engine.Camera.FocusOn = null!;
            LevelAnimationSmoke.VisitX3WaterMarker(engine, 960);
            engine.Camera.SetOrigin((3100, 1024), false);
            player.Origin = (3040, 1040);
            player.Static = true;
            player.Direction = XSharp.Engine.Direction.RIGHT;
            for (int i = 0; i < 3; i++) Tick();
            Tick(Keys.SHOT);
            var ice = Shots().Single();
            var material = engine.World.ForegroundLayout.GetMapFrom(ice.Origin + Consts.WORLD_OFFSET)?.CollisionData;
            Require(material == XSharp.Engine.Collision.CollisionData.WATER, $"Expected submerged gun at {ice.Origin}, got {material}.");
            var frames = engine.GetSpriteSheetByName("X3 Frost Bubble").GetFrameSequence("Original");
            Require(frames.Count == 40 && frames.LoopFromFrame == 20,
                $"Expected group 1A/2, got {frames.Count} ticks, loop {frames.LoopFromFrame}.");
            int[] poses = [3, 4, 5, 4, 0, 1, 2, 1];
            for (int tick = 0; tick < 40; tick++)
                Require(frames[tick].Index - frames[20].Index == poses[tick / 5], $"Wrong bubble pose at {tick}.");
            bool bubbles = false;
            for (int i = 0; i < 96; i++)
            {
                Tick();
                bubbles |= engine.Entities.OfType<XSharp.Engine.Entities.Effects.X3FrostBubble>().Any(e => e.Alive && e.Visible && !e.MarkedToRemove);
            }
            foreach (var w in Shots()) w.Kill();
            Tick();
            for (int i = 0; i < 210; i++) Tick(Keys.SHOT);
            Tick();
            var floating = Shots().Single();
            Require(floating.Charged, "Expected charged underwater release.");
            for (int i = 0; i < 160; i++) Tick();
            Require(floating.Alive && floating.Visible && floating.Origin.Y >= 960 && floating.Origin.Y < 985,
                $"Ice did not reach waterline: {floating.Origin} alive={floating.Alive}, player={player.Origin}.");
            for (int i = 0; i < 245 && floating.Visible; i++) Tick();
            Require(!floating.Visible && floating.Damage == 0, "Floating shield failed to expire.");
            bool HasShards() => engine.Entities.OfType<XSharp.Engine.Entities.Effects.X3FrostFragment>()
                .Any(e => !e.MarkedToRemove && (e.Alive || e.Spawning));
            Require(HasShards(), "Floating shield broke without ice fragments.");
            for (int i = 0; i < 180 && HasShards(); i++)
            {
                Require(Shots().Single() == floating && !floating.Visible && floating.Damage == 0,
                    "Shield must wait invisibly for the last ice fragment.");
                Tick();
            }
            Require(!HasShards(), "Floating shield fragments never retired.");
            Tick();
            Require(Shots().Single() == floating, "Missing final shield removal phase.");
            Tick();
            Require(Shots().Length == 0, "Floating shield slot not released after fragment cleanup.");
            Require(bubbles, "Missing underwater bubbles during ordinary travel.");
            Console.WriteLine("PASS X3 stage 04 submerged shot, bubbles, charged rise, bob and expiry.");
            return 0;
        }
        Tick(Keys.RIGHT);
        Tick();
        Tick(Keys.SHOT);
        var shot = Shots().Single();
        Require(!shot.Charged && engine.GetWeaponEnergy(id) == 6912, "Ordinary shot admission.");
        var start = shot.Origin;
        // Frost Shield.bk2: ordinary shots coexist at 573 and 583.
        for (int i = 1; i < 10; i++) Tick();
        Tick(Keys.SHOT);
        Require(Shots().Length == 2 && engine.GetWeaponEnergy(id) == 6656, "Second ordinary shield denied.");
        for (int i = 1; i < 10; i++) Tick();
        Tick(Keys.SHOT);
        Require(Shots().Length == 2 && engine.GetWeaponEnergy(id) == 6656, "Third ordinary shield or excess debit.");
        for (int i = 0; i < 30; i++) Tick();
        Require(shot.Origin.X > start.X && shot.Visible, "Ordinary shot did not travel.");
        foreach (var w in Shots()) w.Kill();
        Tick();
        for (int i = 0; i < 210; i++) Tick(Keys.SHOT);
        int before = engine.GetWeaponEnergy(id);
        Tick();
        var shield = Shots().Single();
        Require(shield.Charged && engine.GetWeaponEnergy(id) == before - 768, "Charged release.");
        for (int i = 0; i < 50; i++) Tick();
        Require(shield.Origin.X > engine.Player.Origin.X && shield.Damage > 0, "Arm attachment.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        for (int i = 0; i < 10; i++) Tick();
        var expected = (shield.Origin, shield.Damage, shield.CurrentAnimation.CurrentFrame);
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        for (int i = 0; i < 10; i++) Tick();
        shield = Shots().Single();
        Require(expected.Equals((shield.Origin, shield.Damage, shield.CurrentAnimation.CurrentFrame)), "Shield restore diverged.");
        Tick(Keys.LEFT);
        Tick();
        Require(shield.Origin.X < engine.Player.Origin.X, "Shield did not follow player turn.");
        for (int i = 0; i < 360 && !Shots().Any(w => w.Detached); i++) Tick();
        Require(Shots().Any(w => w.Detached && w.InventoryFamily == id), "Missing detached child.");
        Tick();
        var shards = engine.Entities.OfType<XSharp.Engine.Entities.Effects.SpriteEffect>()
            .Where(e => e.Alive && e.SpriteSheetName == "X3 Frost Shield").ToArray();
        Require(shards.Length == 4, $"Expected four charged ice fragments, got {shards.Length}.");
        Tick();
        Require(shield.Alive && !shield.Visible && shield.Damage == 0 && !shield.HoldsFiringPose(engine.Player),
            "Broken shield must stay inactive while its fragments are alive.");
        Require(shards.Count(e => e.Visible) == 2, "Ice fragments should alternate by effect slot.");
        var child = Shots().Single(w => w.Detached);
        bool accelerated = false, trail = false;
        for (int i = 0; i < 200; i++)
        {
            Tick();
            if (!child.Alive || child.MarkedToRemove || child.Velocity.X != -3) continue;
            accelerated = true;
            trail |= engine.Entities.OfType<XSharp.Engine.Entities.Effects.SpriteEffect>().Any(e =>
                e.Alive && e.Visible && e.SpriteSheetName == "X3 Frost Shield" &&
                e.CurrentAnimation.CurrentFrame is >= 58 and <= 61 && e.Origin.RoundToFloor() == child.Origin.RoundToFloor());
        }
        Require(accelerated, "Detached ice failed to accelerate on the ground.");
        Require(trail, "Missing attached ice trail during ground travel.");
        Require(shards.All(e => !e.Alive), "Offscreen ice fragments failed to retire.");
        Require(Shots().Length == 0 && engine.GetWeaponEnergy(id) == before - 768, "Child lifecycle or debit.");
        Tick(Keys.SHOT);
        var reflected = Shots().Single();
        for (int i = 0; i < 5; i++) Tick();
        Require(reflected.Damage > 0, "Reflection gate never opened.");
        var contact = reflected.Origin.RoundToFloor();
        reflected.Reflect();
        X3WeaponImpact[] Impacts() => engine.Entities.OfType<X3WeaponImpact>()
            .Where(e => e.Alive && !e.MarkedToRemove).ToArray();
        for (int tick = 0; tick < 7; tick++)
        {
            Tick();
            var hit = Impacts().Single();
            var sequence = hit.SpriteSheet.GetFrameSequence("Impact");
            // RunSingleFrame returns after Sprite.OnPostRender advances the timeline.
            int image = sequence[tick].Index - sequence[0].Index;
            int expectedImage = tick < 4 ? 0 : tick < 6 ? 1 : 2;
            Require(hit.Visible && hit.Origin.RoundToFloor() == contact && image == expectedImage &&
                hit.CurrentAnimation.CurrentFrame == System.Math.Min(tick + 1, 6),
                $"Impact tick {tick}, image {image}, frame {hit.CurrentAnimation.CurrentFrame} at {hit.Origin}.");
        }
        Tick();
        Require(Impacts().Length == 0, "Reflection effect did not retire.");
        Console.WriteLine("PASS Frost Shield ordinary, charged, facing, expiry, child, energy and reflection.");
        return 0;
    }
}
