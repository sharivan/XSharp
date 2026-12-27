using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private const string StingId = BaseEngine.ChameleonStingWeaponId;

    private Probe PrepareStingAdmission(bool bounded)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("sting", new("test", () => new MemoryStream())));
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
        var player = PrepareNativeChargeHost();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManXStrict);
        engine.PlayerBuster = BusterProfile.FromName("x1");
        PutCommandPlayerOnFloor(player);
        player.Direction = Direction.RIGHT;
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        engine.UseOriginalObjectSlots = bounded;
        var sheets = (List<SpriteSheet>) typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>) typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 13; i++) sequence.AddFrame(new Box(0, 0, 16, 16), Box.EMPTY_BOX, 1, i == 0);
        names[BaseEngine.ChameleonStingSheet] = sheets.Count;
        sheets.Add(sheet);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        var type = typeof(X1ChameleonStingWeapon);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fire = typeof(BaseEngine).GetMethod("FireSting", flags)!.CreateDelegate<Func<Player, bool, bool>>(engine);
        engine.RegisterSpecialWeapon(new(StingId, "Chameleon Sting", 7168, 128)
        {
            SourceGame = OriginalGame.X1, ChargeGame = OriginalGame.X1, ChargedShotCost = 1024,
            EnergyUnitsPerPoint = 256, NativeEnergyCosts = true, MinimumShotEnergy = 1
        }, new(p => fire(p, false)) { ChargedFire = p => fire(p, true) });
        Assert.True(engine.TryUnlockWeapon(StingId));
        Assert.True(engine.TrySelectWeapon(StingId));
        return player;
    }

    private X1ChameleonStingWeapon StartStingCloak(Probe player)
    {
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var cloak = Assert.Single(engine.Entities.OfType<X1ChameleonStingWeapon>());
        Assert.True(cloak.Charged);
        // $83:9B97 makes room for a normal shot only once the child has initialized.
        Assert.False(engine.TryFireSelectedWeapon(player));
        cloak.NotifySpawn();
        cloak.PostSpawn();
        Assert.True(player.Camouflaged);
        Assert.Equal(480, cloak.ProtectionRemaining);
        return cloak;
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 2)]
    [InlineData(true, 479)]
    public void StingAdmissionAllowsOneNormalEmitterAlongsideTheCloak(bool bounded, int age)
    {
        var player = PrepareStingAdmission(bounded);
        var cloak = StartStingCloak(player);
        for (int i = 0; i < age; i++) AdvanceSpecialSlot(cloak);
        Assert.Equal(age < 480, player.Camouflaged);
        Assert.False(cloak.MarkedToRemove);
        Assert.False(engine.TryFireSelectedWeapon(player, true));
        Assert.Equal(6144, engine.GetWeaponEnergy(StingId));
        player.Tick(Keys.SHOT);
        var shot = Assert.Single(engine.Entities.OfType<X1ChameleonStingWeapon>(), w => !w.Charged);
        Assert.True(player.Shooting);
        Assert.True(player.Camouflaged && player.IsDamageImmune);
        Assert.Equal(480 - age, cloak.ProtectionRemaining);
        Assert.Equal(0, shot.FragmentNumber);
        if (bounded)
        {
            Assert.Equal(0x1228, cloak.NativeSlot.Address);
            Assert.Equal(0x1268, shot.NativeSlot.Address);
        }
        Assert.False(engine.TryFireSelectedWeapon(player));
        Assert.False(engine.TryFireSelectedWeapon(player, true));
        Assert.Equal(6016, engine.GetWeaponEnergy(StingId));
    }

    [Fact]
    public void StingAdmissionRetainsTheQuotaUntilTheCloakRetires()
    {
        var player = PrepareStingAdmission(true);
        var cloak = StartStingCloak(player);
        for (int i = 0; i < 480; i++) AdvanceSpecialSlot(cloak);
        Assert.False(player.Camouflaged);
        Assert.Equal(0, cloak.ProtectionRemaining);
        Assert.False(cloak.MarkedToRemove);
        Assert.False(engine.TryFireSelectedWeapon(player, true));
        Assert.True(engine.TryFireSelectedWeapon(player));
        AdvanceSpecialSlot(cloak);
        Assert.True(cloak.MarkedToRemove);
        Assert.False(engine.TryFireSelectedWeapon(player));
    }

    [Fact]
    public void StingAdmissionDoesNotTreatSplitRaysAsFreeSlots()
    {
        var player = PrepareStingAdmission(true);
        var cloak = StartStingCloak(player);
        Assert.True(engine.TryFireSelectedWeapon(player));
        var normal = Assert.Single(engine.Entities.OfType<X1ChameleonStingWeapon>(), w => !w.Charged);
        normal.NotifySpawn();
        normal.PostSpawn();
        for (int i = 0; i < 48 && !normal.MarkedToRemove; i++)
            AdvanceSpecialSlot(normal);
        Assert.True(normal.MarkedToRemove);
        var rays = engine.Entities.OfType<X1ChameleonStingWeapon>().Where(w => w.FragmentNumber != 0).ToArray();
        Assert.Equal(new[] { 1, 2, 3 }, rays.Select(ray => ray.FragmentNumber).Order());
        foreach (var ray in rays)
        {
            Assert.False(engine.TryFireSelectedWeapon(player));
            ray.NotifySpawn();
            ray.PostSpawn();
            Assert.False(engine.TryFireSelectedWeapon(player));
            ray.Kill();
        }
        Assert.True(engine.TryFireSelectedWeapon(player));
        Assert.Same(cloak, player.StingCloak);
        Assert.True(player.Camouflaged);
    }

    [Fact]
    public void StingAdmissionMapsASecondChargedReleaseToAnOrdinaryShot()
    {
        var player = PrepareStingAdmission(true);
        var cloak = StartStingCloak(player);
        player.RestoreX1BusterCharge(new(0, 4, 1, 1, 0, false));
        player.Tick(Keys.NONE);
        Assert.Single(engine.Entities.OfType<X1ChameleonStingWeapon>(), w => !w.Charged);
        Assert.Same(cloak, Assert.Single(engine.Entities.OfType<X1ChameleonStingWeapon>(), w => w.Charged));
        Assert.Equal(6016, engine.GetWeaponEnergy(StingId));
        Assert.Equal(480, cloak.ProtectionRemaining);
    }

    [Fact]
    public void StingAdmissionStillHonorsEnergyAndThePhysicalPool()
    {
        var player = PrepareStingAdmission(true);
        var cloak = StartStingCloak(player);
        Assert.True(engine.TrySetWeaponEnergy(StingId, 0));
        Assert.False(engine.TryFireSelectedWeapon(player));
        Assert.True(engine.TrySetWeaponEnergy(StingId, 1));
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
        for (int i = 0; i < 7; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        Assert.False(engine.TryFireSelectedWeapon(player));
        Assert.Equal(1, engine.GetWeaponEnergy(StingId));
        pool.Release(1000, Vector.NULL_VECTOR);
        Assert.True(engine.TryFireSelectedWeapon(player));
        Assert.Equal(0, engine.GetWeaponEnergy(StingId));
        Assert.True(player.Camouflaged);
        Assert.Equal(480, cloak.ProtectionRemaining);
    }
}
