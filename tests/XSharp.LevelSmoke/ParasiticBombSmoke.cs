using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class ParasiticBombSmoke
{
    public sealed class Receiver : Enemy, IX3WeaponTarget
    {
        public BombReaction Response { get; set; }
        public override BombReaction ParasiticBombReaction => Response;
        public bool ActiveForTargeting => true;
        public int Updates { get; private set; }
        protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-8, -8), (8, 8));
        protected override void OnSpawn()
        {
            base.OnSpawn();
            Health = 32;
            ContactDamage = 0;
            Visible = KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        }
        protected override void OnThink() { base.OnThink(); Updates++; }
        protected override void DoPhysics() { }
    }

    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.ParasiticBombWeaponId;
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        X3ParasiticBombWeapon[] Shots() => engine.Entities.OfType<X3ParasiticBombWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).ToArray();
        void Check(bool ok, string step)
        {
            if (!ok) throw new InvalidOperationException($"{step}, X={engine.Player.State}, energy={engine.GetWeaponEnergy(id)} " +
                string.Join(", ", Shots().Select(w => $"{w.NativeWeaponIndex} cursor={w.Cursor} {w.Origin} frame={w.CurrentAnimation?.CurrentFrame}")));
        }
        Receiver Spawn(int dx, int dy, BombReaction reaction)
        {
            var r = engine.Entities.Create<Receiver>(new { Origin = engine.Player.Origin + new Vector(dx, dy), Response = reaction });
            r.Target.Spawn();
            return r.Target;
        }
        Check(engine.Player.Landed && engine.TryUnlockWeapon(id) && engine.TrySelectWeapon(id), "selection");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        Tick(Keys.RIGHT);
        Tick();
        foreach (var reaction in new[] { BombReaction.Anchor, BombReaction.Seek, BombReaction.Roll })
        {
            var host = Spawn(56, -8, reaction);
            var second = Spawn(112, -8, BombReaction.Damage);
            int energy = engine.GetWeaponEnergy(id);
            Tick();
            Tick(Keys.SHOT);
            Check(Shots().Length == 1 && engine.GetWeaponEnergy(id) == energy - 256, "single bomb");
            for (int i = 0; i < 30 && !host.IsParasitized; i++) Tick();
            Check(host.IsParasitized && host.Health == 32, $"attach {reaction}");
            int updates = host.Updates;
            var position = host.Origin;
            for (int i = 0; i < 26; i++) Tick();
            Check(host.Updates == updates && host.Origin == position && Shots().Single().Damage == 0, "wrap");
            Tick();
            Check(Shots().Single().Damage == 15, "carrier");
            for (int i = 0; i < 245 && host.Alive; i++) Tick();
            Check(!host.Alive && Shots().Length == 0, $"expired {reaction}");
            Check(reaction == BombReaction.Anchor ? second.Health == 32 : second.Health == 17, $"secondary contact {reaction} hp={second.Health}");
            second.Kill();
            Tick();
        }
        for (int i = 0; i < 170; i++) Tick(Keys.SHOT);
        Check(Shots().Length == 4 && Shots().Select(w => w.Cursor).Order().SequenceEqual(new[] { 0, 1, 2, 3 }), "four cursors");
        int before = engine.GetWeaponEnergy(id);
        var target = Spawn(105, -58, BombReaction.Damage);
        Tick(Keys.SHOT);
        for (int i = 0; i < 125 && target.Health == 32; i++) Tick(Keys.SHOT);
        Check(target.Health == 27 && engine.GetWeaponEnergy(id) == before - 256, $"single bee hp={target.Health}");
        Tick();
        Tick();
        Check(Shots().Length == 0 && engine.GetWeaponEnergy(id) == before - 256, "release");
        Console.WriteLine("Parasitic Bomb: three carriers, charged targeting, one bee and release verified.");
        return 0;
    }
}
