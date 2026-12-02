using System.Text.Json;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class CapsuleWaitPoseTests
{
    [Theory]
    [InlineData("X1")] [InlineData("X2")] [InlineData("X3")]
    public void NativeWaitAtlasesHaveCompleteIndependentGeometryAndExplicitBlinkResidency(string game)
    {
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules", "CapsuleWait" + game + ".json"));
        var atlas = JsonSerializer.Deserialize<X3CapsulePresentation.Atlas>(json)!;
        X3CapsulePresentation.ValidateWait(atlas, game);
        Assert.Equal(20, atlas.Frames.Length);
        using var doc = JsonDocument.Parse(json);
        var poses = doc.RootElement.GetProperty("Source").GetProperty("Poses");
        Assert.Equal(new[] { 0, 1, 2, 27 }, poses.EnumerateArray().Select(p => p.GetProperty("Image").GetInt32()));
        Assert.Equal(0, poses[2].GetProperty("InheritedImage").GetInt32());
        for (int i = 0; i < 20; i++) Assert.Empty(atlas.Frames[i].MissingTiles);
        atlas.Frames[0].MissingTiles = [4];
        Assert.Throws<InvalidDataException>(() => X3CapsulePresentation.ValidateWait(atlas, game));
    }

    [Theory]
    [InlineData((byte)0, 0)] [InlineData((byte)1, 5)] [InlineData((byte)2, 10)] [InlineData((byte)27, 15)]
    public void AllMixedArmorLoadoutsRetainTheirOwnWaitFrames(byte image, int offset)
    {
        ArmorPartEquipment?[] parts = [null, new(OriginalGame.X1), new(OriginalGame.X2), new(OriginalGame.X3), new(OriginalGame.X3, true)];
        foreach (var helmet in parts) foreach (var arms in parts) foreach (var body in parts) foreach (var legs in parts)
        {
            var loadout = new ArmorLoadout { Helmet = helmet, Arms = arms, Body = body, Legs = legs };
            var selected = X3CapsulePresentation.SelectWaitPose(loadout, image, OriginalGame.X2, _ => true);
            Assert.NotNull(selected); var pose = selected.Value;
            Assert.Equal(X3CapsulePresentation.WaitKeyFor(helmet?.Game ?? OriginalGame.X2), pose.Sheet);
            Assert.Equal(offset + (helmet == null ? 0 : 1), pose.Base);
            Assert.Equal(arms == null ? null : (int?)(offset + 2), pose.Arms);
            Assert.Equal(body == null ? null : (int?)(offset + 3), pose.Body);
            Assert.Equal(legs == null ? null : (int?)(offset + 4), pose.Legs);
            Assert.Equal(arms == null ? null : X3CapsulePresentation.WaitKeyFor(arms.Game), pose.ArmsSheet);
            Assert.Equal(body == null ? null : X3CapsulePresentation.WaitKeyFor(body.Game), pose.BodySheet);
            Assert.Equal(legs == null ? null : X3CapsulePresentation.WaitKeyFor(legs.Game), pose.LegsSheet);
        }
    }

    [Fact]
    public void MissingPreparedSourceOrUnknownImageFallsBackWithoutLateLoading()
    {
        bool OnlyX3(string key) => key == X3CapsulePresentation.WaitKeyFor(OriginalGame.X3);
        Assert.NotNull(X3CapsulePresentation.SelectWaitPose(new(), 0, OriginalGame.X3, OnlyX3));
        Assert.Null(X3CapsulePresentation.SelectWaitPose(new(), 0, OriginalGame.X1, OnlyX3));
        Assert.Null(X3CapsulePresentation.SelectWaitPose(new() { Arms = new(OriginalGame.X2) }, 0, OriginalGame.X3, OnlyX3));
        Assert.Null(X3CapsulePresentation.SelectWaitPose(new(), 99, OriginalGame.X3, _ => true));
    }
}

public sealed partial class LadderGapPhysicsTests
{
    private void PrepareWaitPoseNames()
    {
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName",
            BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
            names[X3CapsulePresentation.WaitKeyFor(game)] = 0;
    }

    [Fact]
    public void ReadingWaitPresentationNeverAdvancesItAndRetainsTheDeferredReleasePose()
    {
        PrepareWaitPoseNames(); var player = SolidPlayer(); var source = CapsuleWaitSource(player);
        Assert.Null(source.Capsule.GetPlayerPose(player)); //Pending action has not been consumed.
        player.Tick(Keys.NONE);
        var state = source.Capsule.WaitState;
        var pose = source.Capsule.GetPlayerPose(player);
        Assert.NotNull(pose); Assert.Equal(15, pose.Value.Base);
        for (int read = 0; read < 20; read++) Assert.Equal(pose, source.Capsule.GetPlayerPose(player));
        Assert.Equal(state, source.Capsule.WaitState);
        CapsuleMethod(source.Capsule, "ReleaseScene");
        Assert.False(source.Capsule.PlayerControlled);
        Assert.Equal(pose, source.Capsule.GetPlayerPose(player));
        player.Tick(Keys.NONE);
        Assert.Null(source.Capsule.GetPlayerPose(player));
    }

    [Fact]
    public void WaitPresentationRespectsNoClipAndCustomPlayerArtwork()
    {
        PrepareWaitPoseNames(); var player = SolidPlayer(); var source = CapsuleWaitSource(player);
        player.Tick(Keys.NONE); Assert.NotNull(source.Capsule.GetPlayerPose(player));
        player.NoClip = true; Assert.Null(source.Capsule.GetPlayerPose(player));
        player.NoClip = false;
        Set("playerProfile", new CustomPlayerProfile { SpriteSheetName = "Custom/Skin" });
        Assert.Null(source.Capsule.GetPlayerPose(player));
        Set("playerProfile", new CustomPlayerProfile { SourceGame = OriginalGame.X1 });
        Assert.Equal(X3CapsulePresentation.WaitKeyFor(OriginalGame.X1), source.Capsule.GetPlayerPose(player)!.Value.Sheet);
    }
}
