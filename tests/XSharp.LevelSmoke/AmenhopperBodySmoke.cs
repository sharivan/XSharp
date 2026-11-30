using System.Reflection;
using System.Text;
using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class AmenhopperBodySmoke
{
    internal static int Run(BaseEngine engine)
    {
        Require(engine.CurrentGame == OriginalGame.X1 && engine.CurrentStage == 2, "Use imported X1 stage2.");
        engine.Player.NoClip = true;
        engine.Player.MakeInvincible();
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        foreach (var e in engine.Entities.OfType<ContentEnemy>().Where(e => e.Alive).ToArray())
        {
            e.Respawnable = false;
            e.Kill();
        }
        BaseEngine.RunSingleFrame();
        var cacheField = typeof(BaseEngine).GetField("precachedSounds", BindingFlags.NonPublic | BindingFlags.Instance)!;
        int cached = ((System.Collections.ICollection) cacheField.GetValue(engine)!).Count;
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        engine.Camera.LeftTop = (280, 512);
        engine.Player.Origin = (350, 680);
        Amenhopper body = engine.Entities.Create<Amenhopper>(new
        {
            Origin = new Vector(408, 664)
        });
        body.Spawn();
        var modes = new HashSet<byte>();
        AmenhopperProjectile? projectile = null;
        for (int i = 0; i < 1200 && projectile == null; i++)
        {
            BaseEngine.RunSingleFrame();
            Require(body.Alive && !body.MarkedToRemove, "Body unexpectedly removed.");
            modes.Add(body.Motion.Mode);
            engine.Camera.LeftTop = (body.Origin.X - 128, 512);
            projectile = engine.Entities.OfType<AmenhopperProjectile>().FirstOrDefault(p => p.Alive && !p.MarkedToRemove && p.Motion?.Mode != 0);
        }
        Require(modes.Contains(6) && modes.Contains(8), "Body did not land and jump through source modes.");
        Require(projectile != null, "Body did not allocate its own projectile.");
        Require(projectile!.SpriteSheetName == Amenhopper.Data.Key && projectile.CurrentAnimationName == "Original" &&
            projectile.CurrentAnimation.CurrentFrame is >= 9 and <= 20, "Projectile displays a parent body frame.");
        Require(body.Health == 2 && projectile.Health == 1, "Native body/projectile HP differs.");
        // Save while both controllers are alive; continuation includes their RNG, animation and removal.
        int bodyIndex = body.Index;
        using var saved = new MemoryStream();
        using (var w = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(w);
        string[] first = Observe();
        saved.Position = 0;
        using (var r = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(r);
        Require(first.SequenceEqual(Observe()), "Controller continuation diverged after save restore.");
        body = engine.Entities.OfType<Amenhopper>().Single(e => e.Index == bodyIndex && e.Alive && !e.MarkedToRemove);
        engine.Player.Direction = Direction.RIGHT;
        engine.Player.ShootLemon();
        BaseEngine.RunSingleFrame();
        var lemon = engine.Entities.OfType<BusterLemon>().Last(e => e.Alive && !e.MarkedToRemove);
        lemon.Hurt(body, 1);
        Require(body.Health == 1, "Normal buster did not deal one native HP.");
        // A second accepted normal shot removes the body via explosion then native drop row1.
        lemon.Hurt(body, 1);
        Require(body.MarkedToRemove, "Lethal native damage did not remove the body.");
        BaseEngine.RunSingleFrame();
        for (int i = 0; i < 25; i++)
            BaseEngine.RunSingleFrame();
        Require(AmenhopperProjectile.Emit(engine.Camera.LeftTop + (128, 64)), "Independent projectile allocation failed.");
        BaseEngine.RunSingleFrame();
        BaseEngine.RunSingleFrame();
        var target = engine.Entities.OfType<AmenhopperProjectile>().Last(e => e.Alive && !e.MarkedToRemove);
        engine.Player.ShootLemon();
        BaseEngine.RunSingleFrame();
        var projectileShot = engine.Entities.OfType<BusterLemon>().Last(e => e.Alive && !e.MarkedToRemove && e.State == LemonState.SHOOTING);
        projectileShot.Origin = target.Origin;
        projectileShot.Velocity = Vector.NULL_VECTOR;
        BaseEngine.RunSingleFrame();
        Require((!target.Alive || target.MarkedToRemove) && target.Motion.RequestsExplosion,
            $"Projectile weapon receiver failed: alive={target.Alive}, removing={target.MarkedToRemove}, HP={target.Health}, mode={target.Motion.Mode}, explosion={target.Motion.RequestsExplosion}, shotDamage={projectileShot.Damage}, overlap={projectileShot.CanHit(target)}.");
        Require(((System.Collections.ICollection) cacheField.GetValue(engine)!).Count == cached, "Gameplay loaded an unprepared sound.");
        Require(cues.Count > 0, "Native hit/explosion cues were not requested.");
        Console.WriteLine($"Amenhopper live controller: fall/land/jump, own projectile art/HP/weapon receiver, native buster damage, death/drop, prepared assets and save/RNG continuation passed (original slots: {engine.UseOriginalObjectSlots}).");
        return 0;

        string[] Observe()
        {
            var rows = new List<string>();
            for (int i = 0; i < 45; i++)
            {
                BaseEngine.RunSingleFrame();
                rows.Add(engine.RNG.Value + ":" + string.Join(';', engine.Entities.OfType<ContentEnemy>()
                    .Where(e => e is Amenhopper && e.Alive && !e.MarkedToRemove)
                    .Select(e => $"{e.Origin}:{e.Velocity}:{e.CurrentAnimation.CurrentFrame}")) +
                    ":" + string.Join(';', engine.Entities.OfType<AmenhopperProjectile>().Where(e => e.Alive && !e.MarkedToRemove)
                    .Select(e => $"{e.Origin}:{e.Motion.Mode}:{e.Motion.Remaining}:{e.CurrentAnimation.CurrentFrame}")));
            }
            return rows.ToArray();
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
