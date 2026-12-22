using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;
using XSharp.Math.Fixed.Geometry;

internal static class ThunderSlimerSmoke
{
    internal static int Run(BaseEngine engine)
    {
        var player = engine.Player;
        for (int i = 0; i < 300 && (!player.Alive || !player.Landed); i++) BaseEngine.RunSingleFrame();
        var boss = engine.Boss;
        var actor = engine.Entities.OfType<ThunderSlimer>().Single();
        bool outage = engine.UseOriginalObjectSlots;
        if (outage) engine.GameManager.Context.WeaponEnergy["storm_tornado"] = 0;
        else engine.GameManager.Context.WeaponEnergy.Remove("storm_tornado");
        // Cross the camera lock in the shaft. Jumping directly to the room
        // would restore the checkpoint bounds, which end before the exit.
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(new Vector(2880, 880), false);
        player.Origin = (2872, 896);
        for (int i = 0; i < 8 && engine.CameraConstraintsBox.Right != 5632; i++)
        {
            foreach (var scanner in engine.Entities.OfType<CameraEventSpawner>())
                scanner.OnCameraUpdated();
            BaseEngine.RunSingleFrame();
        }
        Require(engine.CameraConstraintsBox.Right == 5632, $"Shaft lock {engine.CameraConstraintsBox}");
        player.NoClip = true;
        player.Origin = (3050, 930);
        for (int x = 2912; x <= 3072; x += 32)
        {
            engine.Camera.SetOrigin(new Vector(x, 880), false);
            foreach (var scanner in engine.Entities.OfType<CameraEventSpawner>())
                scanner.OnCameraUpdated();
        }
        bool Cell(int x, int y, int map) => engine.World.ForegroundLayout.GetMapFrom((x,y)) ==
            engine.ResolveLevelMap("ForegroundTilemap", map);
        void Require(bool ok, string test)
        {
            if (!ok) throw new InvalidOperationException($"{test}: {actor.Control.Phase}, timer={actor.Control.Timer}, " +
                $"origin={actor.Origin}, hp={actor.Health}, alive={actor.Alive}, camera={engine.Camera.LeftTop}, X={player.Origin}");
        }
        void Until(Func<bool> goal, int limit, string message)
        {
            for (int i = 0; i < limit && !goal(); i++) BaseEngine.RunSingleFrame();
            Require(goal(), message);
        }
        Until(() => actor.Alive && actor.Control.Phase == SlimerPhase.Waiting, 50, "Admission");
        Require(actor.Health == 48 && actor.Visible && actor.IgnoreShots && Cell(2896, 944, 198), "Approach seal");
        var saved = engine.CameraConstraintsBox;
        player.Origin = (3112, 930);
        player.NoClip = false;
        player.MakeInvincible();
        engine.Camera.FocusOn = player;
        engine.Camera.NoConstraints = false;
        Until(() => actor.Control.Phase == SlimerPhase.Camera, 5, "Camera lock");
        Require(engine.CameraConstraintsBox.Left == 3072, "Left bound");
        Require(player.IsEncounterHeldBy(actor), "Player hold");
        Until(() => actor.Control.Active, 150, "Room seal");
        Require(!player.EncounterHeld && engine.Camera.Left == 3072, "Camera handoff");
        Require(actor.AcceptShots && Cell(3072, 912, 198) && Cell(3072, 944, 198), "Room collision");
        int bolts = 0;
        engine.NativeSoundRequested += request =>
        {
            if (request.Action == "Thunder Slimer" && request.Command == 0x44) bolts++;
        };
        bool spark = false;
        for (int tick = 0; tick < 260 && bolts == 0; tick++)
        {
            BaseEngine.RunSingleFrame();
            spark |= engine.Entities.OfType<Sprite>().Any(e => e.Alive && e.SpriteSheetName == "X1.ThunderSlimer.Goo");
        }
        Require(bolts > 0 && spark != outage, $"First lightning, bolts={bolts} spark={spark} outage={outage}");
        Require(engine.Entities.OfType<Sprite>().Any(e => e.Alive && e != actor &&
            e.SpriteSheetName == "X1.ThunderSlimer" && e.CurrentAnimation.CurrentFrame >= 17), "Bolt sprite");
        var bolt = engine.Entities.OfType<Sprite>().Single(e => e.Alive && e != actor && e.SpriteSheetName == "X1.ThunderSlimer");
        var launch = bolt.Origin;
        for (int tick = 0; tick < 2 && bolt.CurrentAnimation.CurrentFrame == 17; tick++) BaseEngine.RunSingleFrame();
        Require(bolt.Origin.Y == launch.Y - (outage ? 68 : 0), "Outage bolt offset");
        player.Hurt(actor, 4);
        Require(actor.Health == 44, "Damage");
        player.Hurt(actor, 4);
        Require(actor.Health == 44, "Recovery");
        engine.RNG.UpdateSeed(9);
        int captures = 0;
        bool aimed = false, released = false;
        for (int i = 0; i < 420; i++)
        {
            BaseEngine.RunSingleFrame();
            if (!aimed)
            {
                var drops = engine.Entities.OfType<Enemy>().Where(e => e.Alive && e.SpriteSheetName == "X1.ThunderSlimer.Goo").ToArray();
                if (drops.Length > 0)
                {
                    Require(drops.Length == 4, "Goo emission");
                    player.Origin = drops.MaxBy(e => e.Origin.X.RawValue)!.Origin;
                    aimed = true;
                }
                else if (i < 192 && (i + 1) % 64 == 0) player.Hurt(actor, 4);
            }
            if (player.IsCaptured) captures++;
            else if (captures > 0) released = true;
            Require(actor.Alive && actor.Origin.X >= 3072 && actor.Origin.X < 3328 && actor.Origin.Y >= 768 && actor.Origin.Y < 992,
                "Active actor left the room");
        }
        Require(aimed && captures >= 120 && released, $"Goo contact, aimed={aimed} captures={captures} released={released}");
        player.Hurt(actor, 99);
        Require(actor.Control.Phase == SlimerPhase.Dying && actor.Alive, "Delayed defeat");
        Until(() => !actor.Alive, 290, "Release");
        Require(Cell(3312, 912, 132) && Cell(3312, 928, 138) && Cell(3312, 944, 138), "Exit collision");
        Require(engine.CameraConstraintsBox == saved && engine.Boss == boss, "Room handoff");
        player.Origin = (3392, 930);
        Until(() => engine.Camera.Left > 3072, 60, "Exit scrolling");
        Console.WriteLine($"Thunder Slimer passed: outage={outage}, captureTicks={captures}, bolts={bolts}, release={actor.Control.Phase}, camera={engine.CameraConstraintsBox}");
        return 0;
    }
}
