using Moq;
using Moq.Protected;
using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareGigaPlayer()
    {
        var manager = new DemoGameManager("giga", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
        engine.PrepareNativeArmorWeapons();
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        var stream = new Mock<ISoundStream>();
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(stream.Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { { "X Hurt", 0 } });
        var sheet = new Sheet();
        sheet.AddFrameSquence("LemonShot").AddFrame(new Box(-4, -4, 8, 8), Box.EMPTY_BOX);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheets = (List<SpriteSheet>) typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>) typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        names["X Weapons"] = sheets.Count;
        sheets.Add(sheet);
        var ambient = new Sheet();
        var sequence = ambient.AddFrameSquence("Ambient");
        for (int i = 0; i < 9; i++)
            sequence.AddFrame(new Box(-128, -128, 256, 256), Box.EMPTY_BOX);
        names["X2 Giga Ambient"] = sheets.Count;
        sheets.Add(ambient);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        actions[typeof(X2GigaCrushWeapon).AssemblyQualifiedName!] = new PrecacheAction(typeof(X2GigaCrushWeapon)) { Called = true };
        actions[typeof(X2GigaAmbientEffect).AssemblyQualifiedName!] = new PrecacheAction(typeof(X2GigaAmbientEffect)) { Called = true };
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.Camera.SetOrigin((256, 256), false);
        player.Origin = (128, 128);
        return player;
    }

    [Fact]
    public void GigaBodyUnlocksAnEmptyFractionalResourceAndPreservesItAcrossPartSwapsAndSessionSave()
    {
        PrepareGigaPlayer();
        Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        var definition = Assert.Single(engine.UnlockedSpecialWeapons);
        Assert.Equal(7168, definition.EnergyCapacity);
        Assert.Equal(256, definition.EnergyUnitsPerPoint);
        Assert.False(definition.AcceptEnergyDrops);
        Assert.False(definition.UsesFiringPose);
        Assert.True(engine.TrySetWeaponEnergy(definition.Id, 0x180));
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3));
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        Assert.Equal(0x180, engine.GetWeaponEnergy(definition.Id));
        string save = engine.GameManager.CaptureState();
        engine.TrySetWeaponEnergy(definition.Id, 0);
        engine.GameManager.RestoreState(save);
        Assert.Equal(0x180, engine.GetWeaponEnergy(definition.Id));
    }

    [Fact]
    public void GigaPreparationPreservesAHostRegisteredWeaponWithTheSameId()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("custom", new LevelDefinition("stage", () => new MemoryStream())));
        engine.RegisterSpecialWeapon(new(BaseEngine.GigaCrushWeaponId, "Custom", 10, 1), _ => true);
        engine.PrepareNativeArmorWeapons();
        engine.PrepareNativeArmorWeapons();
        Assert.True(engine.TryUnlockWeapon(BaseEngine.GigaCrushWeaponId));
        Assert.Equal(10, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        Assert.Equal("Custom", Assert.Single(engine.UnlockedSpecialWeapons).Name);
    }

    [Theory]
    [InlineData("XSharp.Enemies.X2.CannonDriverHeavyProjectile", 1)]
    [InlineData("XSharp.Enemies.X2.CannonDriverLightProjectile", 2)]
    [InlineData("XSharp.Enemies.X2.HangedReploidProjectile", 3)]
    [InlineData("XSharp.Enemies.X2.DiskBoyProjectile", 0x20)]
    [InlineData("XSharp.Engine.Entities.Enemies.AclandaProjectile", 0x29)]
    [InlineData("XSharp.Enemies.X2.SeaCanthllerProjectile", 0x12)]
    public void GigaReviewedProjectilesExposeTheirProjectilePoolIdRatherThanTheirOwnerId(string name, int id)
    {
        var type = typeof(XSharp.Enemies.X2.X2EnemiesModule).Assembly.GetType(name, true)!;
        var shot = Assert.IsAssignableFrom<INativeProjectileContact>(Activator.CreateInstance(type, true));
        Assert.Equal(OriginalGame.X2, shot.ProjectileGame);
        Assert.Equal(id, shot.NativeProjectileId);
        if (name.EndsWith("SeaCanthllerProjectile"))
        {
            type.GetProperty("Volley", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(shot, true);
            Assert.Equal(0x13, shot.NativeProjectileId);
        }
    }

    [Fact]
    public void GigaCannotStartWithoutItsEquippedBodyEvenWhenAnUnlockedFullResourceIsRetained()
    {
        var player = PrepareGigaPlayer();
        engine.TrySetWeaponEnergy(BaseEngine.GigaCrushWeaponId, 7168);
        engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId);
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3));
        Assert.False(engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId));
        Assert.False(player.TryBeginGigaCrush());
        Assert.False(player.GigaCrushing);
        Assert.Equal(7168, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        engine.EquipArmor(ArmorParts.Body, null);
        player.Tick(Keys.NONE);
        Assert.False(engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId));
        Assert.False(player.TryBeginGigaCrush());
        Assert.False(player.GigaCrushing);
        Assert.Equal(7168, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        Assert.Null(engine.SelectedSpecialWeapon); // Unequipping cleared its selection.
        Assert.True(engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId));
        player.Tick(Keys.NONE);
        player.Tick(Keys.SHOT);
        Assert.True(player.GigaCrushing);
        Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
    }

    [Fact]
    public void GigaActualSpecialInputConsumesFullChargeOnceAndReleasesTheWorldBeforePlayerControl()
    {
        var player = PrepareGigaPlayer();
        Assert.True(engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId));
        player.Tick(Keys.SHOT);
        Assert.False(player.GigaCrushing);
        Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        player.Tick(Keys.NONE);
        engine.TrySetWeaponEnergy(BaseEngine.GigaCrushWeaponId, 7168);
        player.Tick(Keys.SHOT);
        Assert.True(player.GigaCrushing);
        Assert.False(player.Shooting);
        Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        Assert.False(engine.FreezingSprites);
        var start = player.Origin;
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        for (int i = 0; i < 32; i++)
            player.Tick(Keys.RIGHT | Keys.SHOT, animate: true);
        Assert.Equal(start + new Vector(7.5, -15), player.Origin);
        Assert.True(engine.FreezingSprites);
        Assert.True(player.GigaOwnsFreeze);
        var blast = Assert.Single(engine.Entities.OfType<X2GigaCrushWeapon>());
        blast.CreateResources();
        blast.NotifySpawn();
        blast.PostSpawn();
        blast.Alive = true;
        blast.PreThink();
        blast.DoFrame();
        Assert.False(blast.OriginalControl.Initialized);
        Assert.Equal(0, blast.Damage);
        int updates = 32;
        while (player.GigaCrushState.WorldFrozen && updates++ < 200)
            player.Tick(Keys.SHOT);
        Assert.False(engine.FreezingSprites);
        Assert.True(player.GigaCrushing);
        blast.PreThink();
        blast.DoFrame();
        Assert.True(blast.OriginalControl.Initialized);
        Assert.Equal(0, blast.Damage);
        blast.PreThink();
        blast.DoFrame();
        Assert.Equal(48, blast.Damage);
        blast.PreThink();
        blast.DoFrame();
        Assert.Equal(0, blast.Damage);
        while (player.GigaCrushing && updates++ < 300)
            player.Tick(Keys.RIGHT | Keys.SHOT);
        Assert.False(player.GigaCrushing);
        Assert.False(engine.FreezingSprites);
        Assert.Equal(new byte[] { 0x56, 0x57 }, cues.Select(cue => cue.Command));
    }

    public sealed class GigaVictim : Enemy
    {
        protected override Box GetHitbox()
        {
            return new(-1, -1, 2, 2);
        }

        protected override bool OnTakeDamage(Sprite attacker, ref XSharp.Math.Fixed.FixedSingle damage)
        {
            return true;
        }
    }

    [Fact]
    public void GigaBlastUsesItsOwnInclusiveBoxAndOnlyDealsCommonDamageOnAlternatingUpdates()
    {
        var player = PrepareGigaPlayer();
        var blast = engine.SpawnGigaBlast(player);
        blast.CreateResources();
        blast.NotifySpawn();
        blast.PostSpawn();
        blast.Alive = true;
        blast.PreThink();
        blast.DoFrame();
        Assert.True(blast.OriginalControl.Initialized);
        var victim = new GigaVictim { Alive = true, Health = 100, Origin = (256, 112) };
        Assert.False(blast.CanHit(victim));
        blast.PreThink();
        blast.DoFrame();
        Assert.True(blast.CanHit(victim));
        blast.Hit(victim);
        Assert.Equal(52, victim.Health.Floor());
        victim.Origin = (257, 112);
        Assert.False(blast.CanHit(victim));
        victim.Origin = (256, 112);
        blast.PreThink();
        blast.DoFrame();
        Assert.False(blast.CanHit(victim));
        blast.Hit(victim);
        Assert.Equal(52, victim.Health.Floor());
        Assert.Equal(OriginalGame.X2, blast.WeaponGame);
        Assert.Equal(15, blast.NativeWeaponIndex);
    }

    [Fact]
    public void GigaFullNativeWeaponPoolRejectsTheAttackWithoutSpendingEnergy()
    {
        var player = PrepareGigaPlayer();
        engine.UseOriginalObjectSlots = true;
        engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId);
        engine.TrySetWeaponEnergy(BaseEngine.GigaCrushWeaponId, 7168);
        var occupied = new List<X2GigaCrushWeapon>();
        for (int i = 0; i < 9; i++)
        {
            X2GigaCrushWeapon shot = engine.Entities.Create<X2GigaCrushWeapon>();
            shot.PlayerOwner = player;
            shot.Alive = true;
            occupied.Add(shot);
        }
        player.Tick(Keys.SHOT);
        Assert.False(player.GigaCrushing);
        Assert.Equal(7168, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        occupied[0].Alive = false;
        player.Tick(Keys.NONE);
        player.Tick(Keys.SHOT);
        Assert.True(player.GigaCrushing);
        Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
    }

    [Fact]
    public void GigaSmallPoolReservesBeforeTypeRngAndReleasesItsOriginalSlotOnRetirement()
    {
        var player = PrepareGigaPlayer();
        engine.UseOriginalObjectSlots = true;
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        engine.EmitGigaAmbient(player, true);
        var initial = engine.Entities.OfType<X2GigaAmbientEffect>().ToArray();
        Assert.Equal(new byte[] { 3, 2, 1, 0 }, initial.Select(effect => effect.Subtype));
        Assert.Equal(0, draws);
        for (int i = 0; i < 5; i++)
            engine.EmitGigaAmbient(player, false);
        var all = engine.Entities.OfType<X2GigaAmbientEffect>().ToArray();
        Assert.Equal(12, all.Length);
        Assert.Equal(8, draws);
        Assert.Equal(Enumerable.Range(0, 12).Select(i => (ushort) (0xB48 + i * 32)), all.Select(effect => effect.NativeSlot.Address));
        initial[0].CreateResources();
        initial[0].NotifySpawn();
        initial[0].PostSpawn();
        initial[0].Kill();
        engine.EmitGigaAmbient(player, false);
        Assert.Equal(9, draws);
        Assert.Equal(0xB48, engine.Entities.OfType<X2GigaAmbientEffect>().Last().NativeSlot.Address);
    }

    public sealed class GigaContactProbe : Sprite, INativeProjectileContact
    {
        public OriginalGame ProjectileGame { get; set; } = OriginalGame.X2;
        public byte NativeProjectileId { get; set; } = 1;
    }

    [Theory]
    [InlineData(OriginalGame.X1, 0)]
    [InlineData(OriginalGame.X2, 1024)]
    [InlineData(OriginalGame.X3, 0)]
    public void GigaAcceptedNativeProjectileContactChargesOnlyTheMatchingConverterBeforeMitigation(OriginalGame game, int expected)
    {
        var player = PrepareGigaPlayer();
        var shot = new GigaContactProbe { Alive = true, ProjectileGame = game };
        shot.Hurt(player, 2);
        Assert.Equal(15, player.Health.Floor());
        Assert.Equal(expected, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        shot.Hurt(player, 2);
        Assert.Equal(expected, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId)); // hurt recovery rejects this contact.
    }

    [Theory]
    [InlineData(256, 128, 128, 14, false, false)]
    [InlineData(320, 128, 128, 14, false, false)]
    [InlineData(320, 128, 128, 14, true, false)]
    [InlineData(320, 128, 128, 14, true, true)]
    [InlineData(320, -8, 1, 21, false, false)]
    [InlineData(320, -8, 1, 21, true, true)]
    [InlineData(320, 0, 1, 21, false, false)]
    [InlineData(320, 255, 254, 21, false, false)]
    [InlineData(320, 270, 254, 21, false, false)]
    public void GigaWindowAndWorldReleaseOnTheSameVisit(int width, int relativeX, int expectedX,
        int visits, bool move, bool legacySave)
    {
        var player = PrepareGigaPlayer();
        engine.Camera.Size = (width, 224);
        Assert.True(engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId));
        engine.TrySetWeaponEnergy(BaseEngine.GigaCrushWeaponId, 7168);
        player.Tick(Keys.SHOT);
        for (int i = 0; i < 180 && player.GigaCrushState.Phase != 14; i++)
            player.Tick(Keys.NONE);
        Assert.Equal(14, player.GigaCrushState.Phase);
        int center = player.Origin.X.Floor();
        engine.Camera.SetOrigin((center + 128 - relativeX, 168), false);
        player.Tick(Keys.NONE);
        var window = player.GigaWindow!;
        Assert.Equal(expectedX, window.Snapshot.CenterX);
        if (move)
            engine.Camera.SetOrigin((center + 81, 168), false);
        for (int visit = 1; visit <= visits; visit++)
        {
            if (visit == 6)
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
                var capture = typeof(BaseEngine).GetMethod("CapturePlayerArmorRuntime", flags)!;
                var restore = typeof(BaseEngine).GetMethod("RestorePlayerArmorRuntime", flags)!;
                var saved = JsonNode.Parse((string) capture.Invoke(engine, null)!)!;
                if (legacySave)
                {
                    Assert.True(saved["Giga"]!.AsObject().Remove("CenterX"));
                    saved["GigaWindow"]!["CenterX"] = unchecked((ushort) relativeX);
                }
                else
                {
                    var invalid = saved.DeepClone();
                    invalid["Giga"]!["CenterX"] = expectedX + 1;
                    var before = player.GigaCrushState;
                    Assert.IsType<InvalidDataException>(Assert.Throws<TargetInvocationException>(() =>
                        restore.Invoke(engine, [invalid.ToJsonString()])).InnerException);
                    Assert.Equal(before, player.GigaCrushState);
                }
                restore.Invoke(engine, [saved.ToJsonString()]);
                window = player.GigaWindow!;
                Assert.Equal((ushort) expectedX, player.GigaCrushState.CenterX);
            }
            var radius = player.GigaCrushState.Radius;
            player.Tick(Keys.NONE);
            Assert.Equal(System.Math.Max(0, expectedX - radius), window.Tables[1]);
            Assert.Equal(System.Math.Min(255, expectedX + radius), window.Tables[2]);
            Assert.Equal(visit < visits, window.Active);
            Assert.Equal(window.Active, engine.FreezingSprites);
            Assert.Equal(window.Active, player.GigaOwnsFreeze);
        }
        Assert.Equal(18, player.GigaCrushState.Phase);
    }

    [Fact]
    public void GigaArmorExtensionRestoresTheSequenceAndRejectsCorruptionBeforeMutatingItsLiveClock()
    {
        var player = PrepareGigaPlayer();
        engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId);
        engine.TrySetWeaponEnergy(BaseEngine.GigaCrushWeaponId, 7168);
        player.Tick(Keys.SHOT);
        for (int i = 0; i < 45; i++)
            player.Tick(Keys.NONE);
        var expected = player.GigaCrushState;
        Assert.True(player.GigaOwnsFreeze);
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerArmorRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerArmorRuntime", flags)!;
        string json = (string) capture.Invoke(engine, null)!;
        player.Tick(Keys.NONE);
        restore.Invoke(engine, [json]);
        Assert.Equal(expected, player.GigaCrushState);
        var invalid = JsonNode.Parse(json)!;
        invalid["Giga"]!["Phase"] = 255;
        Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, [invalid.ToJsonString()]));
        Assert.Equal(expected, player.GigaCrushState);
        player.CancelGigaCrush();
        Assert.False(engine.FreezingSprites);
        Assert.False(player.GigaCrushing);
    }

    [Fact]
    public void GigaConsoleUsesDisplayedPointsAndOrdinaryEnergyDropsCannotFillTheConverter()
    {
        PrepareGigaPlayer();
        var console = ConsoleForTest();
        Execute(console, "weapon_select giga_crush; sv_cheats 1; weapon_energy giga_crush 0.5");
        Assert.Equal(BaseEngine.GigaCrushWeaponId, engine.SelectedSpecialWeapon.Id);
        Assert.Equal(128, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        engine.StartWeaponEnergyRecovery(8);
        Assert.False(engine.Freezing);
        Assert.Equal(128, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        Execute(console, "weapon_energy giga_crush 28; weapon_select buster");
        Assert.Equal(7168, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        Assert.Null(engine.SelectedSpecialWeapon);
        Execute(console, "weapon_energy giga_crush 29");
        Assert.Equal(7168, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
    }
}
