using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory, MemberData(nameof(X1CapsuleHologramTests.Routes), MemberType = typeof(X1CapsuleHologramTests))]
    public void X1HologramEntityUsesItsOwnAtlasAndLeavesTheRewardToTheOverlay(int stage, bool portrait)
    {
        PrepareEventSpawning();
        string key = stage == 3 ? X1CapsulePresentation.HadoukenHologramKey : X1CapsulePresentation.HologramKey;
        PrepareFacingSprite<X1ArmorCapsuleHologramEffect>(key, "Original", 11);
        var equipment = engine.PlayerArmorEquipment;
        var cues = new List<NativeSoundRequest>(); engine.NativeSoundRequested += cues.Add;
        var requests = new List<X1ArmorCapsuleHologramControl.Update>();
        var effect = engine.Entities.Create<X1ArmorCapsuleHologramEffect>(new
        { Stage = stage, IsPortrait = portrait, Origin = new Vector(70, 80), Direction = Direction.RIGHT }).Target;
        effect.NativeRequest += (_, step) => requests.Add(step);
        effect.Spawn(); FinishSpawn(effect);
        bool mirrored = !portrait && stage == 4;
        Assert.Equal(Direction.LEFT, effect.DefaultDirection);
        Assert.Equal(mirrored ? Direction.RIGHT : Direction.LEFT, effect.Direction);
        Assert.Equal(mirrored, effect.Direction != effect.DefaultDirection);
        Assert.False(effect.Visible);
        var first = effect.ControlState;
        effect.PreThink(); effect.DoFrame(); effect.PostThink();
        Assert.Equal(first, effect.ControlState);
        for (int tick = 0; tick < 160 && !effect.MarkedToRemove; tick++)
        {
            effect.DialogueState = new(Visible: tick < 70, Printing: tick < 70, Mouth: (byte)(tick % 3), AdvanceSpeech: tick % 2 == 0);
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            effect.PreThink(); effect.DoFrame(); effect.PostThink();
            if (effect.Visible) Assert.InRange(effect.CurrentAnimation.CurrentFrame, 0, 10);
            Assert.Equal(new Vector(70, 80), effect.Origin);
        }
        Assert.True(effect.MarkedToRemove);
        Assert.Equal(key, effect.SpriteSheetName);
        Assert.Single(requests, step => step.Initialize);
        Assert.Equal(portrait ? 0 : 1, requests.Count(step => step.CreatePortrait));
        Assert.Equal(portrait ? 0 : 1, requests.Count(step => step.RestorePlayerAndCamera));
        Assert.Equal(portrait ? 0 : 1, cues.Count(cue => cue.Game == OriginalGame.X1 && cue.Command == 0xAE && cue.Loop && cue.ChannelIndex == 5));
        Assert.DoesNotContain(cues, cue => cue.Command is 0xF1 or 0xF5 or 0xF6);
        Assert.Equal(equipment, engine.PlayerArmorEquipment);
        Assert.False(effect.CheckCollisionWithWorld); Assert.False(effect.CheckTouchingEntities);
        Assert.Throws<InvalidOperationException>(() => effect.Stage = stage == 2 ? 3 : 2);
        Assert.Throws<InvalidOperationException>(() => effect.IsPortrait = !portrait);
    }
}
