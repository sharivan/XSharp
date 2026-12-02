using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(typeof(XSharp.Enemies.X2.PararoidR5))]
    [InlineData(typeof(XSharp.Enemies.X2.PararoidV1))]
    [InlineData(typeof(XSharp.Enemies.X2.HangedReploid))]
    public void NativeLinkedControllerRemovesItselfWhenItsOwnerReferenceHasBeenCleared(Type type)
    {
        Prepare(type);
        var actor = Spawn(type);
        var controller = engine.Entities.Single(entity => entity.GetType().Name == type.Name + "Control");
        controller.NotifySpawn();
        controller.PostSpawn();
        actor.Kill();
        engine.Entities.Remove(actor);
        if (controller is IPlayerInputEffect effect)
            Assert.Equal(default, effect.GetInputOverlay(Target()));
        controller.PreThink();
        controller.DoFrame();
        controller.PostThink();
        Assert.True(controller.MarkedToRemove);
    }
    private sealed class InputEffectProbe : Entity, IPlayerInputEffect
    {
        public InputEffectProbe()
        {
        }
        internal PlayerInputOverlay Overlay;
        internal List<Keys> Physical = [];
        public void ReadPhysicalInput(Player player, Keys physical)
        {
            Physical.Add(physical);
        }

        public PlayerInputOverlay GetInputOverlay(Player player)
        {
            return Overlay;
        }

        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }
    }

    [Fact]
    public void InputOverlayKeepsPhysicalMovementAndDistinguishesFreshPressesFromHeldButtons()
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(InputEffectProbe).AssemblyQualifiedName!] = new(typeof(InputEffectProbe))
        {
            Called = true
        };
        var player = Target();
        player.NoClip = true;
        var effect = engine.Entities.Create<InputEffectProbe>().Target;
        effect.Overlay = new(Keys.JUMP, Keys.SHOT | Keys.JUMP);
        effect.Spawn();
        effect.NotifySpawn();
        effect.PostSpawn();
        player.PushKeys(Keys.LEFT);
        Assert.Equal(Keys.LEFT | Keys.JUMP, player.Keys);
        Assert.True(player.PressedShot);
        Assert.False(player.PressingShot);
        Assert.True(player.PressedJump);
        Assert.False(player.InputLocked);
        effect.Overlay = new(Keys.JUMP, Keys.NONE);
        player.PushKeys(Keys.LEFT);
        Assert.True(player.PressingJump);
        Assert.False(player.PressedJump);
        Assert.False(player.PressedShot);
        effect.Overlay = new(Keys.JUMP, Keys.JUMP);
        player.PushKeys(Keys.LEFT);
        Assert.True(player.PressedJump);
        Assert.Equal(new[] { Keys.LEFT, Keys.LEFT, Keys.LEFT }, effect.Physical);
        effect.Kill();
        player.PushKeys(Keys.RIGHT);
        Assert.Equal(Keys.RIGHT, player.Keys);
        Assert.False(player.PressedShot);
        Assert.False(player.PressingJump);
        Assert.Equal(3, effect.Physical.Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SceneReplacementOwnsHeldAndPressedWithoutLosingPhysicalDialogueCommands(bool additiveFirst)
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(InputEffectProbe).AssemblyQualifiedName!] =
            new(typeof(InputEffectProbe)) { Called = true };
        var player = Target(); player.NoClip = true;
        InputEffectProbe SpawnEffect(PlayerInputOverlay overlay)
        {
            var actor = engine.Entities.Create<InputEffectProbe>().Target;
            actor.Overlay = overlay; actor.Spawn(); actor.NotifySpawn(); actor.PostSpawn(); return actor;
        }
        var additive = additiveFirst ? SpawnEffect(new(Keys.JUMP, Keys.SHOT)) : null;
        var scene = SpawnEffect(new(Keys.LEFT, Keys.LEFT, ReplaceInput: true));
        additive ??= SpawnEffect(new(Keys.JUMP, Keys.SHOT));
        player.PushKeys(Keys.RIGHT | Keys.START | Keys.SHOT);
        Assert.Equal(Keys.LEFT, player.Keys);
        Assert.Equal(Keys.RIGHT | Keys.START | Keys.SHOT, player.PhysicalKeys);
        Assert.False(player.PressingShot); Assert.False(player.PressedShot); Assert.False(player.PressingJump);
        Assert.Equal(player.PhysicalKeys, Assert.Single(scene.Physical));
        Assert.Equal(player.PhysicalKeys, Assert.Single(additive.Physical));
        // A zero replacement is intentional; it must not fall back to physical commands.
        scene.Overlay = new(Keys.NONE, Keys.NONE, ReplaceInput: true);
        player.PushKeys(Keys.JUMP | Keys.START);
        Assert.Equal(Keys.NONE, player.Keys); Assert.Equal(Keys.JUMP | Keys.START, player.PhysicalKeys);
        Assert.False(player.PressedShot); Assert.False(player.PressedJump);
        scene.Kill(); player.PushKeys(Keys.RIGHT);
        Assert.Equal(Keys.RIGHT | Keys.JUMP, player.Keys); Assert.True(player.PressedShot);
    }

    [Fact]
    public void LastLiveReplacementWinsAndRemovalReturnsControlToPreviousOwner()
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(InputEffectProbe).AssemblyQualifiedName!] =
            new(typeof(InputEffectProbe)) { Called = true };
        var player = Target(); player.NoClip = true;
        var first = engine.Entities.Create<InputEffectProbe>().Target;
        first.Overlay = new(Keys.LEFT, Keys.JUMP, true); first.Spawn(); first.NotifySpawn(); first.PostSpawn();
        var second = engine.Entities.Create<InputEffectProbe>().Target;
        second.Overlay = new(Keys.RIGHT, Keys.SHOT, true); second.Spawn(); second.NotifySpawn(); second.PostSpawn();
        player.PushKeys(Keys.START);
        Assert.Equal(Keys.RIGHT, player.Keys); Assert.True(player.PressedShot); Assert.False(player.PressedJump);
        second.Kill(); player.PushKeys(Keys.START);
        Assert.Equal(Keys.LEFT, player.Keys); Assert.False(player.PressedShot); Assert.True(player.PressedJump);
        first.Kill(); player.PushKeys(Keys.START);
        Assert.Equal(Keys.START, player.Keys); Assert.False(player.PressedShot); Assert.False(player.PressedJump);
    }
}
