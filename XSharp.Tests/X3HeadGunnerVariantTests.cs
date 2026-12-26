using XSharp.CommandConsole;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void SetGunnerStage(int stage, StageVariant variant = StageVariant.Automatic)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        fixture["level.json"]["stageId"] = stage;
        using var stream = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(stream)));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine,
            LevelDefinition.FromFile("gunner.xlevel", variant));
        Prepare(typeof(HeadGunnerCustomer));
    }

    [Theory]
    [InlineData(0, StageVariant.Automatic, false, true)]
    [InlineData(0, StageVariant.Automatic, true, false)] // Synthetic Intro with the Hornet bit set.
    [InlineData(1, StageVariant.BeetleDefeated, false, true)]
    [InlineData(3, StageVariant.Original, true, true)]
    [InlineData(3, StageVariant.HornetDefeated, false, false)]
    [InlineData(4, StageVariant.Automatic, true, false)]
    [InlineData(5, StageVariant.Automatic, false, true)]
    public void HeadGunnerAutoUsesTheEffectiveHornetFlagForBodyAndShots(
        int stage, StageVariant variant, bool cleared, bool reinforced)
    {
        SetGunnerStage(stage, variant);
        var body = SpawnHeadGunner(true, cleared);
        string palette = reinforced ? HeadGunnerCustomer.Data.Key : HeadGunner.Data.Key;
        Assert.Equal(palette, body.PaletteName);
        Assert.Equal(HeadGunner.Data.Key, body.SpriteSheetName);
        Assert.Equal(reinforced ? 18 : 12, body.Health.Floor());
        Assert.Equal(reinforced ? 6 : 4, body.ContactDamage.Floor());
        Assert.Equal(1, body.AnimationSelector); // Both start with selector 1 at $07:C4D5.
        StepHeadGunner(body, 1);
        Assert.Equal(reinforced ? 1 : 0, body.AnimationSelector);
        StepHeadGunner(body, 59);
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        Assert.Equal(reinforced, shot.Reinforced);
        Assert.Equal(palette, shot.PaletteName);
        Assert.Equal(HeadGunner.Data.Key, shot.SpriteSheetName);
        if (!reinforced) return;
        StepHeadGunner(body, 196);
        Assert.Equal(palette, Assert.Single(engine.Entities.OfType<HeadGunnerShot>(), s => s.IsBallistic).PaletteName);
    }

    [Fact]
    public void HeadGunnerPalettesUseTheTwoNativeColorRampsAndOutlines()
    {
        // BGR555 words at indices 5, 6, 7 and 15 in the two $0C rows.
        static int[] Colors(int[][] row) => new[] { 5, 6, 7, 15 }.Select(i =>
            (row[i][0] >> 3) | ((row[i][1] >> 3) << 5) | ((row[i][2] >> 3) << 10)).ToArray();
        var masspro = HeadGunner.Data.Art.Palette;
        var customer = HeadGunnerCustomer.Data.Art.Palette;
        Assert.Equal(new[] { 0x0140, 0x1206, 0x230C, 0x18C6 }, Colors(masspro));
        Assert.Equal(new[] { 0x000E, 0x0057, 0x193F, 0x1084 }, Colors(customer));
        foreach (int index in Enumerable.Range(0, 16).Except([5, 6, 7, 15]))
            Assert.Equal(masspro[index], customer[index]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HeadGunnerFragmentsKeepTheSpawnPaletteOnALethalFlash(bool cleared)
    {
        SetGunnerStage(5);
        var body = SpawnHeadGunner(true, cleared);
        PrepareEnemyExplosion();
        engine.RNG.UpdateSeed(1408);
        body.PaletteName = "flashingPalette";
        body.Break();
        var pieces = engine.Entities.OfType<HeadGunnerFragment>().ToArray();
        Assert.Equal(4, pieces.Length);
        Assert.All(pieces, piece => Assert.Equal(
            cleared ? HeadGunner.Data.Key : HeadGunnerCustomer.Data.Key, piece.PaletteName));
    }

    [Theory]
    [InlineData(0, "masspro", false, true)]
    [InlineData(1, "masspro", false, false)]
    [InlineData(3, "customer", true, true)]
    [InlineData(8, "customer", true, true)]
    [InlineData(9, "customer", true, false)]
    public void HeadGunnerOverridesOnlyChangeNewMaverickStageSpawns(int stage, string mode, bool cleared, bool reinforced)
    {
        SetGunnerStage(stage);
        var option = engine.Console.Variables["sv_x3_head_gunner"];
        Assert.Equal("auto", option.String);
        engine.Console.Enqueue($"sv_x3_head_gunner {mode}");
        engine.Console.Flush();
        Assert.Equal(mode, option.String);
        var body = SpawnHeadGunner(true, cleared);
        Assert.Equal(reinforced ? 18 : 12, body.Health.Floor());
        Assert.Equal(cleared, engine.HasNativeStageExitWeapon(OriginalGame.X3, 1));
        option.Set("auto");
        StepHeadGunner(body, 60);
        Assert.Equal(reinforced, Assert.Single(engine.Entities.OfType<HeadGunnerShot>()).Reinforced);
        var next = (HeadGunner) Spawn(typeof(HeadGunner));
        Assert.Equal(cleared ? 12 : 18, next.Health.Floor());
    }

    [Theory]
    [InlineData("masspro", false, false)]
    [InlineData("customer", true, true)]
    public void HeadGunnerNamedSnapshotKeepsTheModelChosenBeforeAConsoleChange(
        string mode, bool cleared, bool reinforced)
    {
        SetGunnerStage(5);
        var option = engine.Console.Variables["sv_x3_head_gunner"];
        option.Set(mode);
        var body = SpawnHeadGunner(true, cleared);
        StepHeadGunner(body, 47);
        option.Set("auto");
        using var stream = new MemoryStream();
        using var serializer = new EngineBinarySerializer(stream);
        serializer.WriteSnapshotHeader();
        engine.Entities.Serialize(serializer);
        stream.Position = 0;
        Assert.True(serializer.ReadSnapshotHeader());
        engine.Entities.Deserialize(serializer);
        serializer.Resolve();
        var restored = Assert.Single(engine.Entities.OfType<HeadGunner>());
        Assert.Equal(reinforced ? 18 : 12, restored.Health.Floor());
        Assert.Equal(reinforced ? HeadGunnerCustomer.Data.Key : HeadGunner.Data.Key, restored.PaletteName);
        StepHeadGunner(restored, 1);
        Assert.Equal(reinforced ? 3 : 2, restored.AnimationSelector);
        Assert.Equal(reinforced ? 64 : 48, restored.AttackTicks);
    }

    [Theory]
    [InlineData(5, "XSHARP_CVAR_SV_X3_HEAD_GUNNER")]
    [InlineData(10, "XSHARP_X3_HEAD_GUNNER")]
    public void HeadGunnerFixedPlacementsIgnoreTheEnvironmentOverride(int stage, string key)
    {
        SetGunnerStage(stage);
        engine.Console.ApplyEnvironment(name => name == key ? "masspro" :
            name == "XSHARP_CVAR_SV_X3_HEAD_GUNNER" ? "customer" : null);
        var option = engine.Console.Variables["sv_x3_head_gunner"];
        Assert.Equal("masspro", option.String);
        Assert.True(option.AffectsSimulation);
        Assert.Throws<ConsoleCommandException>(() => option.Set("unknown"));
        Assert.Equal("masspro", option.String);
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x18, engine, 0x81, (100, 100), out var entity));
        var body = Assert.IsType<HeadGunnerCustomer>(entity);
        Assert.Equal(HeadGunnerFacing.Right, body.InitialFacing);
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(18, body.Health.Floor());
        Assert.Equal(HeadGunnerCustomer.Data.Key, body.PaletteName);
    }
}
