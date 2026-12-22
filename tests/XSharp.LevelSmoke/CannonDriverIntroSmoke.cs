using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class CannonDriverIntroSmoke
{
    internal static int Run(BaseEngine engine)
    {
        var body = engine.Entities.OfType<CannonDriver>().Single(b => b.Deployment == CannonDriverDeployment.Introductory);
        var player = engine.Player;
        player.NoClip = true;
        player.MakeInvincible();
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        void Step(int count)
        {
            while (count-- > 0) BaseEngine.RunSingleFrame();
        }
        void Check(bool ok, string reason)
        {
            if (!ok) throw new InvalidOperationException($"{reason} Body {body.Origin} alive={body.Alive}, age={body.ControllerAge}, pose={body.CurrentAnimation?.CurrentFrame}, HP={body.Health}, state={body.OriginalState}, player={player.Origin}, camera={engine.Camera.LeftTop}.");
        }

        // The camera admits the exported actor, then the bike advances on its own.
        player.Origin = (3743, 658);
        engine.Camera.LeftTop = (3840, 512); // Enter the $1000 column.
        Step(2);
        engine.Camera.LeftTop = (3912, 512);
        Step(12);
        Check(body.Alive && body.OriginalState.Active && body.Origin.RoundToFloor() == new Vector(4096, 644) &&
            body.Health == 10 && body.CurrentAnimation.CurrentFrame == 0, "Expected the active waiting deployment.");
        // A reused SNES slot retains both fractional coordinates.
        Vector fraction = body.Origin - body.Origin.RoundToFloor();
        player.Origin = (3748, 658);
        Step(1);
        player.Origin = (3920, 608);
        Step(27);
        Check(!cues.Any(c => c.Command == 0x29), "The breakup cue fired before the bike reached the cannon.");
        Step(1);
        Check(cues.Count(c => c.Command == 0x29) == 1 && body.CurrentAnimation.CurrentFrame == 0, "Missing bike signal.");
        Step(1);
        Check(body.PaletteName == "flashingPalette", "Missing one-update release flash.");
        Step(1);
        Check(body.CurrentAnimation.CurrentFrame == 1 && body.PaletteName == CannonDriver.Data.Key &&
            body.Velocity == new Vector(2, -2), "Expected launch.");
        using var flight = new MemoryStream();
        using (var writer = new BinaryWriter(flight, Encoding.UTF8, true))
            engine.Serialize(writer);
        Step(24);
        Vector firstLanding = body.Origin;
        var firstRandom = engine.RNG.Value;
        flight.Position = 0;
        using (var reader = new BinaryReader(flight, Encoding.UTF8, true))
            engine.Deserialize(reader);
        body = engine.Entities.OfType<CannonDriver>().Single(b => b.Deployment == CannonDriverDeployment.Introductory);
        player = engine.Player;
        Step(23);
        Check(body.Origin == new Vector(4142, 667) + fraction && body.Velocity.Y == 3.75, "Wrong penultimate flight update.");
        Step(1);
        Check(body.Origin == new Vector(4144, 671) + fraction && body.Velocity == Vector.NULL_VECTOR, "Wrong landing.");
        Check(body.Origin == firstLanding && engine.RNG.Value == firstRandom, "Flight changed after restore.");
        var shake = engine.Entities.OfType<ICameraShakeSource>().Single(source => source.CameraShakeActive);
        for (int i = 1; i < 30; i++)
        {
            Check(shake.CameraShakeActive && shake.CameraShakeOffset == new Vector(0, i % 2 == 0 ? 3 : 0), "Incorrect landing shake.");
            Step(1);
        }
        Check(!shake.CameraShakeActive, "Landing shake did not end.");
        Step(135);
        Check(body.OriginalState.HeavyCount == 0, "Premature heavy projectile.");
        Step(1);
        Check(body.OriginalState.HeavyCount == 1 && cues.Any(c => c.Command == 0x24), "No heavy projectile.");
        Check(cues.Count(c => c.Command == 0x29) == 1, "Bike breakup repeated.");
        Console.WriteLine($"X2 opening bike, Cannon Driver release, flight, landing and first shot passed (native slots {engine.UseOriginalObjectSlots}).");
        return 0;
    }
}
