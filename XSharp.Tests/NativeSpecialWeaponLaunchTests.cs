using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class NativeSpecialWeaponLaunchTests
{
    private static Player AwaitGroundedPlayer(PackagedStage stage)
    {
        for (int i = 0; i < 640; ++i)
        {
            if (stage.Game.Player is { Alive: true, State: PlayerState.STAND, InputLocked: false, Landed: true } player)
                return player;
            stage.Tick();
        }
        throw new InvalidOperationException("The player did not complete the entrance on dry ground.");
    }

    [Theory]
    [InlineData(true, 9)]
    [InlineData(false, 9)]
    [InlineData(true, 3)]
    [InlineData(false, 3)]
    public void SilkFormationUsesOnlyFreeSlotsBeforeSamplingHeldFire(bool held, int free)
    {
        using var stage = new PackagedStage(true);
        stage.LoadX2(8, 0);
        var engine = stage.Game;
        var player = AwaitGroundedPlayer(stage);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        const string id = "silk_shot";
        engine.TryUnlockWeapon(id);
        Assert.True(engine.TrySelectWeapon(id));
        Assert.True(engine.TrySetWeaponEnergy(id, 1024));
        var pool = engine.X2WeaponPool().Pool;
        for (int i = free; i < 9; i++)
            Assert.True(pool.TryAllocate(100 + i, out _));
        player.RestoreNativeBusterCharge(new(140, 8, 1, 1, 4, 1, 1));
        player.PushKeys(Keys.SHOT);
        player.PushKeys(held ? Keys.SHOT : Keys.NONE);
        Assert.False(player.InputLocked);
        Assert.Equal(held, player.PressingShot);
        Assert.False(player.PressedShot);
        Assert.True(engine.UsesSpecialChargeClock);
        // Observe $08:C475 before any of the new weapon slots run.
        typeof(Player).GetMethod("UpdateWeaponInput", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.Invoke(player, null);
        var members = engine.ActivePlayerWeapons(player).OfType<X2SilkShotWeapon>()
            .OrderByDescending(shot => shot.Member).ToArray();
        Assert.Equal(1024, engine.GetWeaponEnergy(id));
        Assert.Equal(Enumerable.Range(0, System.Math.Min(free, 8)).Select(i => (byte)(8 - i)),
            members.Select(shot => shot.Member));
        Assert.All(members, shot => Assert.True(shot.Charged));
    }

    [Theory]
    [InlineData(OriginalGame.X1, "homing_torpedo", 7, 128, 768, 0x60, 2)]
    [InlineData(OriginalGame.X1, "fire_wave", 10, 16, 768, -1, 0x61)]
    [InlineData(OriginalGame.X1, "storm_tornado", 11, 256, 512, 0x63, 2)]
    [InlineData(OriginalGame.X1, "electric_spark", 12, 256, 512, 0x68, 0x68)]
    [InlineData(OriginalGame.X2, "silk_shot", 9, 256, 768, -1, -1)]
    [InlineData(OriginalGame.X2, "sonic_slicer", 11, 128, 512, 0x3B, 0x3C)]
    [InlineData(OriginalGame.X2, "magnet_mine", 13, 256, 768, 0x51, 0x54)]
    public void PlayerAdmissionUsesTheNativeEnergyAndLaunchColumns(OriginalGame game, string id,
        int actor, int cost, int chargedCost, int cue, int chargedCue)
    {
        foreach (bool charged in new[] { false, true })
        {
            using var stage = new PackagedStage(true);
            if (game == OriginalGame.X1) stage.LoadX1(1, 0, true);
            else stage.LoadX2(8, 0);
            var engine = stage.Game;
            var player = AwaitGroundedPlayer(stage);
            engine.TryUnlockWeapon(id);
            Assert.True(engine.TrySelectWeapon(id), id);
            var sounds = new List<NativeSoundRequest>();
            engine.NativeSoundRequested += sounds.Add;
            Assert.True(engine.TrySetWeaponEnergy(id, 255));
            Assert.False(engine.TryFireSelectedWeapon(player, charged));
            Assert.Empty(sounds);
            Assert.True(engine.TrySetWeaponEnergy(id, 1024));
            Assert.True(engine.TryFireSelectedWeapon(player, charged));
            Assert.Equal(1024 - (charged ? chargedCost : cost), engine.GetWeaponEnergy(id));
            int command = charged ? chargedCue : cue;
            if (command < 0) Assert.Empty(sounds);
            else
            {
                var request = Assert.Single(sounds);
                Assert.Equal(game, request.Game);
                Assert.Equal(command, request.Command);
                Assert.False(request.Loop);
            }
            var emitted = engine.ActivePlayerWeapons(player).ToArray();
            Assert.NotEmpty(emitted);
            Assert.All(emitted, shot =>
            {
                var native = Assert.IsAssignableFrom<INativeWeaponAttack>(shot);
                Assert.Equal(game, native.WeaponGame);
                Assert.Equal(actor + (charged ? 9 : 0), native.NativeWeaponIndex);
                Assert.Equal(id, shot.InventoryFamily);
            });
            for (int i = 0; i < 20; i++) stage.Tick();
        }
    }
}
