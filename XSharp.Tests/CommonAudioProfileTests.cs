using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class CommonAudioProfileTests
{
    public static IEnumerable<object[]> Routing()
    {
        foreach (var source in Enum.GetValues<OriginalGame>())
            foreach (string name in new[] { "custom", "x1", "x2", "x3" })
                foreach (var action in Enum.GetValues<CommonAudioAction>())
                    yield return new object[] { name, source, action };
    }
    [Theory, MemberData(nameof(Routing))]
    public void SharedActionsUseSelectedBankOrPreserveTheirActorSource(string name, OriginalGame source, CommonAudioAction action)
    {
        var profile = CommonAudioProfile.FromName(name);
        profile.Validate();
        var cue = profile.Resolve(action, source);
        var expectedGame = name == "custom" ? source : Enum.Parse<OriginalGame>(name, true);
        byte[] x1 = [0x23, 0x11, 0x13, 0x10, 0x3C], later = [0x23, 0x20, 0x20, 0x2A, 0x34];
        Assert.Equal(new NativeAudioCue(expectedGame, (expectedGame == OriginalGame.X1 ? x1 : later)[(int) action]), cue);
    }
    [Fact]
    public void CustomProfilePreservesActorSpecificFeedbackAndAllowsPerActionBanks()
    {
        var custom = new CustomCommonAudioProfile { Name = "mixed", Reflection = new(OriginalGame.X3, 0x2A), Explosion = new(OriginalGame.X1, 0x21) };
        custom.Validate();
        Assert.Equal(new NativeAudioCue(OriginalGame.X2, 0x0D), custom.Resolve(CommonAudioAction.EnemyDamage, OriginalGame.X2, 0x0D));
        Assert.Equal(new NativeAudioCue(OriginalGame.X3, 0x2A), custom.Resolve(CommonAudioAction.ShotReflection, OriginalGame.X1, 0x10));
        Assert.Equal(new NativeAudioCue(OriginalGame.X1, 0x21), custom.Resolve(CommonAudioAction.EnemyExplosion, OriginalGame.X2));
        Assert.Equal(new NativeAudioCue(OriginalGame.X1, 0x11), CommonAudioProfile.X1.Resolve(CommonAudioAction.EnemyDamage, OriginalGame.X2, 0x0D));
        Assert.Throws<ArgumentException>(() => (custom with { Reflection = new(OriginalGame.X3, 1, "../bank") }).Validate());
        using var bytes = new MemoryStream();
        using (var writer = new BinaryWriter(bytes, System.Text.Encoding.UTF8, true))
        using (var serializer = new XSharp.Engine.EngineBinarySerializer(writer))
            serializer.WriteValue(typeof(CommonAudioProfile), custom);
        bytes.Position = 0;
        using var reader = new BinaryReader(bytes);
        using var input = new XSharp.Engine.EngineBinarySerializer(reader);
        Assert.Equal(custom, input.ReadValue(typeof(CommonAudioProfile)));
    }

    [Theory]
    [InlineData("x1", OriginalGame.X1)]
    [InlineData("x2", OriginalGame.X2)]
    [InlineData("x3", OriginalGame.X3)]
    public void MatchingOriginalBankPreservesReviewedVariantsAndExplicitOverridesStillWin(string name, OriginalGame source)
    {
        var profile = CommonAudioProfile.FromName(name);
        Assert.Equal(new NativeAudioCue(source, 0x26), profile.Resolve(CommonAudioAction.EnemyExplosion, source, 0x26));
        var other = source == OriginalGame.X1 ? OriginalGame.X2 : OriginalGame.X1;
        Assert.Equal(new NativeAudioCue(source, 0x23), profile.Resolve(CommonAudioAction.EnemyExplosion, other, 0x26));
        var overridden = profile with
        {
            Explosion = new(source, 0x23)
        };
        Assert.Equal(new NativeAudioCue(source, 0x23), overridden.Resolve(CommonAudioAction.EnemyExplosion, source, 0x26));
    }
}
