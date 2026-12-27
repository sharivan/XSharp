using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using Xunit;
using Acquisition = XSharp.Engine.Players.X2ArmorCapsuleAcquisitionControl;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private X2CapsulePlayerScene PrepareX2CapsuleWalkout(Probe player, int stage)
    {
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X2CapsulePlayerScene).AssemblyQualifiedName!] = new(typeof(X2CapsulePlayerScene)) { Called = true };
        var scene = engine.Entities.Create<X2CapsulePlayerScene>(new { PlayerOwner = player }).Target;
        scene.Spawn();
        scene.NotifySpawn();
        scene.PostSpawn();
        scene.BeginAcquisition(stage, player.Origin);
        scene.BeginWalkout();
        return scene;
    }

    [Fact]
    public void X2CapsuleWalkoutSelectsTheGrantedAbilityOnPlayerDispatchAndFiresThroughNormalInput()
    {
        var player = PrepareGigaPlayer();
        engine.EquipArmor(ArmorParts.Body, null);
        Assert.True(engine.TryAcquireArmorCapsule(OriginalGame.X2, ArmorParts.Body));
        var scene = PrepareX2CapsuleWalkout(player, 1);
        var clock = (Acquisition)typeof(X2CapsulePlayerScene)
            .GetField("acquisition", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scene)!;
        void AdvanceScript()
        {
            scene.PreThink();
            scene.DoFrame();
            scene.PostThink();
        }

        // Last update of the neutral command before $86:D791.
        clock.Restore(clock.Snapshot with
        {
            Phase = Acquisition.Phase.Walkout, WalkoutEntry = 3, WalkoutRemaining = 1
        });
        AdvanceScript();
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.Equal(Keys.UP | Keys.DOWN, scene.GetInputOverlay(player).Pressed);
        player.Tick(Keys.NONE);
        Assert.Equal(BaseEngine.GigaCrushWeaponId, engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(7168, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));

        for (int i = 0; i < 16; i++)
        {
            AdvanceScript();
            Assert.Equal(Keys.NONE, scene.GetInputOverlay(player).Held);
            player.Tick(Keys.NONE);
            Assert.False(player.GigaCrushing);
        }
        AdvanceScript();
        Assert.Equal(Keys.SHOT, scene.GetInputOverlay(player).Pressed);
        Assert.False(player.GigaCrushing);
        player.Tick(Keys.NONE);
        Assert.True(player.GigaCrushing);
        Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
    }

    [Theory]
    [InlineData(1, Keys.NONE, Keys.NONE)]
    [InlineData(1, Keys.UP, Keys.UP)]
    [InlineData(1, Keys.UP | Keys.DOWN, Keys.NONE)]
    [InlineData(6, Keys.UP | Keys.DOWN, Keys.UP | Keys.DOWN)]
    public void X2CapsuleWalkoutIgnoresPhysicalDirectionsAndUnrelatedCommands(int stage, Keys held, Keys pressed)
    {
        var player = PrepareGigaPlayer();
        var scene = PrepareX2CapsuleWalkout(player, stage);
        scene.SetWalkoutInput(held, pressed);
        player.PushKeys(Keys.UP | Keys.DOWN);
        Assert.Null(engine.SelectedSpecialWeapon);
        scene.Release();
        player.PushKeys(Keys.UP | Keys.DOWN);
        Assert.Null(engine.SelectedSpecialWeapon);
    }
}
