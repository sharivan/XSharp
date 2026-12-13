using XSharp.Engine;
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
        Tick(Keys.RIGHT);
        Tick();
        Tick(Keys.SHOT);
        var shot = Shots().Single();
        Require(!shot.Charged && engine.GetWeaponEnergy(id) == 6912, "Ordinary shot admission.");
        var start = shot.Origin;
        for (int i = 0; i < 50; i++) Tick();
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
        for (int i = 0; i < 200; i++) Tick();
        Require(Shots().Length == 0 && engine.GetWeaponEnergy(id) == before - 768, "Child lifecycle or debit.");
        Console.WriteLine("PASS Frost Shield ordinary, charged, facing, expiry, child and energy.");
        return 0;
    }
}
