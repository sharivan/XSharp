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
}
