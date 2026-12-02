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
    private Player PrepareCapsuleOverlay()
    {
        PrepareEventSpawning();
        foreach (var part in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            PrepareFacingSprite<X3ArmorCapsuleOverlayEffect>(X3CapsulePresentation.Key(part), "Original", 30);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("capsule-effect", new LevelDefinition("stage", () => new MemoryStream())));
        return Target();
    }
    private void TickCapsuleOverlay(X3ArmorCapsuleOverlayEffect effect)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        effect.PreThink(); effect.DoFrame(); effect.PostThink();
    }
    public static IEnumerable<object[]> CapsuleOverlayCases => from part in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs }
        from enhanced in new[] { false, true } from outbound in new[] { false, true } select new object[] { part, enhanced, outbound };

    [Theory, MemberData(nameof(CapsuleOverlayCases))]
    public void CapsuleOverlayEntityUsesItsPartAndNativeRewardSoundAndRemovalUpdates(ArmorParts part, bool enhanced, bool outbound)
    {
        var player = PrepareCapsuleOverlay(); player.Origin = (150.75, 100.75); player.Direction = Direction.LEFT;
        if (enhanced) Assert.True(engine.TryAcquireX3ArmorCapsule(part));
        var before = engine.PlayerArmorEquipment;
        var requests = new List<NativeSoundRequest>(); engine.NativeSoundRequested += requests.Add;
        var effect = engine.Entities.Create<X3ArmorCapsuleOverlayEffect>(new
        { Part = part, Enhanced = enhanced, Outbound = outbound, PlayerOwner = player, Origin = new Vector(800, 800) }).Target;
        Assert.Equal(X3CapsulePresentation.Key(part), effect.SpriteSheetName);
        effect.Spawn(); FinishSpawn(effect);
        Assert.False(effect.Visible); Assert.False(effect.CheckTouchingEntities); Assert.False(effect.CheckCollisionWithWorld);
        if (outbound) Assert.Equal(new Vector(150, 36), effect.Origin);
        int end = outbound ? 15 : 75;
        for (int tick = 2; tick <= end; tick++)
        {
            if (tick == 7) { player.Origin = (300, 200); player.Direction = Direction.RIGHT; }
            TickCapsuleOverlay(effect);
            Assert.Equal(tick < (outbound ? 2 : 7) || tick == end, !effect.Visible);
            if (tick >= (outbound ? 1 : 6))
            {
                Assert.Equal(new Vector(150, 36), effect.Origin); Assert.Equal(Direction.LEFT, effect.Direction);
            }
            if (tick < 70 || outbound) Assert.Equal(before, engine.PlayerArmorEquipment);
        }
        Assert.True(effect.MarkedToRemove);
        Assert.Equal(outbound ? 0 : 1, requests.Count);
        if (!outbound)
        {
            Assert.Equal((byte)0x2B, requests[0].Command); Assert.Equal(OriginalGame.X3, requests[0].Game);
            Assert.Equal(new ArmorPartEquipment(OriginalGame.X3, enhanced), engine.PlayerArmorEquipment.Get(part));
            Assert.True(engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, part, enhanced));
        }
    }

    [Fact]
    public void CapsuleEffectDoesNotAdvanceTwiceDuringItsInitializationFrameAndCancelsWhenOwnerDisappears()
    {
        var player = PrepareCapsuleOverlay();
        var effect = engine.Entities.Create<X3ArmorCapsuleOverlayEffect>(new { PlayerOwner = player }).Target;
        effect.Spawn(); FinishSpawn(effect); var state = effect.ControlState;
        effect.PreThink(); effect.DoFrame(); effect.PostThink();
        Assert.Equal(state, effect.ControlState);
        player.Alive = false; TickCapsuleOverlay(effect);
        Assert.True(effect.MarkedToRemove); Assert.False(effect.Visible);
        Assert.False(engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, ArmorParts.Helmet));
    }

    [Theory]
    [InlineData(false, 231)]
    [InlineData(true, 171)]
    public void HyperChipEntityChangesPreparedPartAtlasesWithoutResamplingThePlayer(bool outbound, int end)
    {
        var player = PrepareCapsuleOverlay(); player.Origin = (150.75, 100.75); player.Direction = Direction.LEFT;
        var parts = new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs };
        foreach (var part in parts) Assert.True(engine.TryAcquireX3ArmorCapsule(part));
        var effect = engine.Entities.Create<X3ArmorCapsuleOverlayEffect>(new
        { HyperChip = true, Outbound = outbound, PlayerOwner = player }).Target;
        effect.Spawn(); FinishSpawn(effect);
        var observed = new HashSet<string>();
        for (int tick = 2; tick <= end; tick++)
        {
            if (tick == 8) { player.Origin = (300, 200); player.Direction = Direction.RIGHT; }
            TickCapsuleOverlay(effect);
            if (!effect.Visible) continue;
            var state = effect.ControlState!.Value;
            string key = X3CapsulePresentation.Key(parts[System.Math.Min(state.Cycle, (byte)3)]);
            Assert.Equal(key, effect.SpriteSheetName); observed.Add(key);
            Assert.Equal(new Vector(150, 36), effect.Origin); Assert.Equal(Direction.LEFT, effect.Direction);
            Assert.Equal(effect.SpriteSheet.GetFrameSequence("Original")[effect.CurrentAnimation.CurrentFrame].BoundingBox,
                effect.CurrentAnimation.CurrentFrameBoundingBox);
        }
        Assert.Equal(4, observed.Count); Assert.True(effect.MarkedToRemove);
        foreach (var part in parts) Assert.True(engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, part, true));
    }

    [Fact]
    public void CapsuleRewardPartCanBeConfiguredBeforeSpawnButCannotChangeAnAllocatedAtlas()
    {
        var player = PrepareCapsuleOverlay();
        var effect = engine.Entities.Create<X3ArmorCapsuleOverlayEffect>(new { PlayerOwner = player }).Target;
        effect.Part = ArmorParts.Body;
        Assert.Equal(X3CapsulePresentation.Key(ArmorParts.Body), effect.SpriteSheetName);
        Assert.Throws<ArgumentOutOfRangeException>(() => effect.Part = ArmorParts.Body | ArmorParts.Arms);
        effect.Spawn(); FinishSpawn(effect);
        Assert.Equal(ArmorParts.Body, effect.ControlState!.Value.Part);
        Assert.Throws<InvalidOperationException>(() => effect.Part = ArmorParts.Legs);
        Assert.Equal(ArmorParts.Body, effect.Part);
    }
}
