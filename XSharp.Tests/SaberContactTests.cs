using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false)] [InlineData(true, false)]
    [InlineData(false, true)] [InlineData(true, true)]
    public void SaberSpawnPreservesRequestedFacingAndDoesNotMirrorItsContactTwice(bool right, bool wave)
    {
        var player = PrepareSaberContactHost();
        player.Origin = (128,128); player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        Assert.True(engine.SpawnSaberWeapon(player, wave, player.Origin, player.Direction));
        var sword = Assert.Single(engine.Entities.OfType<X3SaberWeapon>());
        sword.NotifySpawn(); sword.PostSpawn();
        Assert.Equal(player.Direction, sword.Direction);
        if (wave)
        {
            var expected = new X3SaberBeamControl(); expected.Initialize(player.Origin, right);
            Assert.Equal(expected.Origin, sword.Origin);
            Assert.Equal(expected.Origin + expected.Hitbox, sword.Hitbox);
        }
        else
        {
            var expected = new X3SaberMeleeControl(); expected.Initialize(player.Origin, right, false);
            Assert.Equal(expected.Origin + expected.Hitbox, sword.Hitbox);
        }
        engine.SpawnSaberImpact(sword.Origin, player.Direction);
        var impact = Assert.Single(engine.Entities.OfType<X3SaberImpactEffect>());
        impact.NotifySpawn(); impact.PostSpawn();
        Assert.Equal(player.Direction, impact.Direction);
    }

    [Fact]
    public void PenguinReceivesTheX3StandardBossSaberRowInsteadOfTheCommonEnemyRow()
    {
        var penguin = new ChillPenguin();
        var melee = new X3SaberWeapon();
        var wave = new X3SaberWeapon { Wave = true };
        Assert.Equal(16, penguin.ResolvePersistentWeaponDamage(melee, 10));
        Assert.Equal(8, penguin.ResolvePersistentWeaponDamage(wave, 48));
        var attached = new X3SaberBeamControl(); attached.Initialize((0,0), true); attached.Hit(false);
        typeof(X3SaberWeapon).GetField("beam", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(wave, attached);
        Assert.Equal(4, penguin.ResolvePersistentWeaponDamage(wave, 4));
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x3-saber-damage-source.json")));
        Assert.Equal(8, source.RootElement.GetProperty("bosses").GetArrayLength());
        foreach (var row in source.RootElement.GetProperty("bosses").EnumerateArray())
        {
            byte[] bytes = Convert.FromHexString(row.GetProperty("bytes").GetString()!);
            Assert.Equal(X3SaberDamageData.StandardBoss(2), bytes[2]);
            Assert.Equal(X3SaberDamageData.StandardBoss(4), bytes[4]);
            Assert.Equal(X3SaberDamageData.StandardBoss(5), bytes[5]);
        }
        Assert.Equal(20, source.RootElement.GetProperty("beamTotal").GetInt32());
    }

    private Probe PrepareSaberContactHost()
    {
        var player = PrepareNativeChargeHost();
        PrepareSaberSheet();
        return player;
    }

    private void PrepareSaberSheet()
    {
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i=0;i<30;i++) sequence.AddFrame(new Box(0,0,16,16), Box.EMPTY_BOX, 1, true);
        var sheets=(List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",flags)!.GetValue(engine)!;
        var names=(Dictionary<string,int>)typeof(BaseEngine).GetField("spriteSheetsByName",flags)!.GetValue(engine)!;
        names[BaseEngine.SaberWeaponSheet]=sheets.Count; sheets.Add(sheet);
        var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",flags)!.GetValue(engine)!;
        actions[typeof(SpriteEffect).AssemblyQualifiedName!]=new PrecacheAction(typeof(SpriteEffect)){Called=true};
    }
}
