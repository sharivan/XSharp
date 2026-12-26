using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(4)]
    [InlineData(5)] [InlineData(6)] [InlineData(7)] [InlineData(8)]
    [InlineData(10)]
    public void HologramEntityPresentsItsOwnFramesAndNeverAwardsTheCapsuleReward(int stage)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<X3ArmorCapsuleHologramEffect>(X3CapsulePresentation.HologramKey, "Original", 11);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("hologram", new LevelDefinition("stage", () => new MemoryStream())));
        var player = Target();
        var equipment = engine.PlayerArmorEquipment;
        var sounds = new List<NativeSoundRequest>(); engine.NativeSoundRequested += sounds.Add;
        var requests = new List<X3ArmorCapsuleHologramControl.Update>();
        var effect = engine.Entities.Create<X3ArmorCapsuleHologramEffect>(new
        { Stage = stage, PlayerOwner = player, Origin = new Vector(70, 80), Direction = Direction.RIGHT }).Target;
        effect.NativeRequest += (source, step) =>
        {
            requests.Add(step);
            if (step.SetContinuation is { } flag) source.DialogueState = source.DialogueState with { ContinuationPending = flag };
        };
        effect.Spawn(); FinishSpawn(effect);
        Assert.Equal(Direction.LEFT, effect.DefaultDirection);
        Assert.Equal(stage is 6 or 10 ? Direction.RIGHT : Direction.LEFT, effect.Direction);
        Assert.False(effect.Visible);
        var first = effect.ControlState;
        effect.PreThink(); effect.DoFrame(); effect.PostThink();
        Assert.Equal(first, effect.ControlState); // Initialization does not run twice.
        for (int tick = 0; tick < 150 && !effect.MarkedToRemove; tick++)
        {
            effect.DialogueState = effect.DialogueState with { Visible = true };
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            effect.PreThink(); effect.DoFrame(); effect.PostThink();
            if (effect.Visible) Assert.InRange(effect.CurrentAnimation.CurrentFrame, 0, 10);
            Assert.Equal(new Vector(70, 80), effect.Origin);
        }
        Assert.True(effect.MarkedToRemove);
        var theme = Assert.Single(sounds, request => request.Command == 0x5B && request.Game == OriginalGame.X3);
        Assert.True(theme.Loop); Assert.Equal(5, theme.ChannelIndex);
        Assert.DoesNotContain(sounds, request => request.Command is 0xF1 or 0xF5 or 0xF6);
        Assert.Single(requests, request => request.Initialize);
        Assert.Single(requests, request => request.RestorePlayerAndCamera);
        Assert.Single(requests, request => request.ReleaseSceneLock);
        Assert.Equal(equipment, engine.PlayerArmorEquipment);
        Assert.False(effect.CheckCollisionWithWorld); Assert.False(effect.CheckTouchingEntities);
        Assert.Throws<InvalidOperationException>(() => effect.Stage = stage == 8 ? 1 : stage + 1);
    }
}
