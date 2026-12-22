using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Sound;

internal static class UnreviewedIdleSmoke
{
    internal static int Run(BaseEngine engine)
    {
        CannonDriverFragmentSmoke.PrepareScene(engine);
        // Morph Moth has no opening bike. A standalone introductory placement must remain idle.
        var disk = engine.Entities.Create<CannonDriver>(new
        {
            Origin = new XSharp.Math.Fixed.Geometry.Vector(4832, 1957),
            Deployment = CannonDriverDeployment.Introductory,
            Respawnable = false
        }).Target;
        disk.Spawn();
        for (int i = 0; i < 12; i++)
            BaseEngine.RunSingleFrame();
        disk.KillOnOffscreen = false;
        var origin = disk.Origin;
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += r => { if (r.Source == disk.GetType().FullName) sounds.Add(r); };
        for (int i = 0; i < 240; i++)
        {
            BaseEngine.RunSingleFrame();
            Require(disk.Alive && disk.UsesGenericController && disk.Origin == origin && disk.Velocity == XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR && disk.CurrentAnimationName == "Idle",
                "An unreviewed imported actor left its idle state.");
            Require(!engine.Entities.OfType<EnemyShot>().Any(s => s.Alive && s.Source?.Target == disk), "Unreviewed actor fired a generic projectile.");
        }
        Require(sounds.Count == 0, "An unreviewed idle actor requested an action sound.");
        Console.WriteLine("Cannon Driver introductory deployment remained idle in the imported asset scene for 240 updates with no generic shots or action cues.");
        return 0;
    }
    private static void Require(bool ok, string message)
    {
        if (!ok)
            throw new InvalidOperationException(message);
    }
}
