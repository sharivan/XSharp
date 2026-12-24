using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class PlayerProfileTests
{
    // Stop both engine paths at the first map field. A profile round trip needs no loaded world.
    private const string TerrainHeader = "xsharp-state:terrain-v4";
    private sealed class ReachedTerrainException : Exception { }

    private sealed class ProfileWriter(Stream stream) : BinaryWriter(stream, System.Text.Encoding.UTF8, true)
    {
        public override void Write(string value)
        {
            base.Write(value);
            if (value == TerrainHeader)
                throw new ReachedTerrainException();
        }
    }

    private sealed class ProfileReader(Stream stream) : BinaryReader(stream)
    {
        private bool reachedTerrain;

        public override string ReadString()
        {
            if (reachedTerrain)
                throw new ReachedTerrainException();
            string value = base.ReadString();
            reachedTerrain = value == TerrainHeader;
            return value;
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CustomSnapshotRestoresActiveBundleAfterSwitchingToX3(bool overrideComponents)
    {
        var engine = new Mock<BaseEngine>().Object;
        engine.AllowPlayerProfileSwitching = true;
        engine.PlayerProfile = PlayerProfile.Custom;
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        if (overrideComponents)
        {
            engine.PlayerBuster = BusterProfile.X1;
            engine.CommonAudio = CommonAudioProfile.X2;
        }

        using var stream = new MemoryStream();
        using (var writer = new ProfileWriter(stream))
            Assert.Throws<ReachedTerrainException>(() => engine.Serialize(writer));

        engine.PlayerProfile = PlayerProfile.X3;
        stream.Position = 0;
        using var reader = new ProfileReader(stream);
        Assert.Throws<ReachedTerrainException>(() => engine.Deserialize(reader));
        Assert.Equal(PlayerProfile.Custom, engine.PlayerProfile);
        Assert.Equal(ArmorProfile.Default, engine.PlayerArmor);
        Assert.Equal(PlayerPhysicsProfile.MegaManX2, engine.PlayerPhysics);
        Assert.Equal(overrideComponents ? BusterProfile.X1 : BusterProfile.Custom, engine.PlayerBuster);
        Assert.Equal(overrideComponents ? CommonAudioProfile.X2 : CommonAudioProfile.Custom, engine.CommonAudio);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SnapshotWithoutProfileEnvelopesRetainsHostBundle(bool namedMembers)
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, true))
        using (var serializer = new EngineBinarySerializer(writer))
        {
            if (namedMembers)
                serializer.WriteSnapshotHeader();
            serializer.WriteString(TerrainHeader, false);
        }

        var engine = new Mock<BaseEngine>().Object;
        engine.AllowPlayerProfileSwitching = true;
        engine.PlayerProfile = PlayerProfile.X3;
        stream.Position = 0;
        using var reader = new ProfileReader(stream);
        Assert.Throws<ReachedTerrainException>(() => engine.Deserialize(reader));
        Assert.Same(PlayerProfile.X3, engine.PlayerProfile);
        Assert.Equal(PlayerProfile.X3.Armor, engine.PlayerArmor);
        Assert.Same(PlayerPhysicsProfile.MegaManX3, engine.PlayerPhysics);
        Assert.Same(BusterProfile.X3, engine.PlayerBuster);
        Assert.Same(CommonAudioProfile.X3, engine.CommonAudio);
    }

    [Fact]
    public void PendingSelectionsSurviveSnapshotAndInvalidInputWithoutChangingTheActiveBundle()
    {
        var engine = new Mock<BaseEngine>().Object;
        engine.PlayerProfile = PlayerProfile.X3;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
        engine.AllowPlayerProfileSwitching = true;
        var c = engine.Console;
        c.Enqueue("sv_cheats 1; player_profile x1-strict; player_physics x2; player_buster x3; player_profile bogus; pause_menu none");
        c.Flush();
        Assert.Same(PlayerProfile.X3, engine.PlayerProfile);
        Assert.Equal("x2", c.Variables["player_physics"].String);
        Assert.Equal("x3", c.Variables["player_buster"].String);
        const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var snapshot = typeof(BaseEngine).GetMethod("CaptureConsoleSnapshot", flags)!.Invoke(engine, null);
        c.Enqueue("player_profile x2");
        c.Flush();
        typeof(BaseEngine).GetMethod("RestoreConsoleSnapshot", flags)!.Invoke(engine, [snapshot]);
        Assert.Same(PlayerProfile.X3, engine.PlayerProfile);
        Assert.Equal("x1-strict", c.Variables["player_profile"].String);
        Assert.Equal("x2", c.Variables["player_physics"].String);
        Assert.Equal("x3", c.Variables["player_buster"].String);
        Assert.Equal("none", c.Variables["pause_menu"].String);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, false);
        typeof(BaseEngine).GetMethod("ApplyPendingProfiles", flags)!.Invoke(engine, null);
        Assert.Same(PlayerProfile.X1Strict, engine.PlayerProfile);
        Assert.Same(PlayerPhysicsProfile.MegaManX2, engine.PlayerPhysics);
        Assert.Same(BusterProfile.X3, engine.PlayerBuster);
        Assert.Same(CommonAudioProfile.X1, engine.CommonAudio);
        Assert.Null(engine.PauseMenu);
    }

    [Fact]
    public void ProfileBindingsApplyBundleBeforeOverridesAndKeepTheirLaunchAliases()
    {
        var engine = new Mock<BaseEngine>().Object;
        var c = engine.Console;
        var settings = new Dictionary<string, string>
        {
            ["XSHARP_CVAR_PLAYER_PROFILE"] = "x3",
            ["XSHARP_PHYSICS"] = "x1-strict",
            ["XSHARP_CVAR_PLAYER_PHYSICS"] = "x3",
            ["XSHARP_CVAR_PLAYER_BUSTER"] = "x2",
            ["XSHARP_CVAR_COMMON_AUDIO"] = "x1",
            ["XSHARP_CVAR_PAUSE_MENU"] = "x2"
        };
        c.ApplyEnvironment(settings.GetValueOrDefault);
        Assert.Same(PlayerProfile.X3, engine.PlayerProfile);
        Assert.Same(PlayerPhysicsProfile.MegaManXStrict, engine.PlayerPhysics);
        Assert.Same(BusterProfile.X2, engine.PlayerBuster);
        Assert.Same(CommonAudioProfile.X1, engine.CommonAudio);
        Assert.Same(PauseMenuProfile.X2, engine.PauseMenu);
        Assert.Equal("XSHARP_PLAYER", c.Variables["player_profile"].EnvironmentVariable);
        Assert.Equal("XSHARP_BUSTER", c.Variables["player_buster"].EnvironmentVariable);
        Assert.Equal("XSHARP_PAUSE_MENU", c.Variables["pause_menu"].EnvironmentVariable);
        Assert.Equal("XSHARP_COMMON_AUDIO", c.Variables["common_audio"].EnvironmentVariable);
        Assert.Equal("x1-strict", c.Variables["player_physics"].String);
        Assert.DoesNotContain("player_profile", c.ExportConfig());
        c.Enqueue("player_profile x1");
        c.Flush();
        Assert.Same(PlayerProfile.X3, engine.PlayerProfile);
        engine.PlayerProfile = PlayerProfile.X1Strict;
        Assert.Equal("x1-strict", c.Variables["player_profile"].String);
        Assert.Equal("x1-strict", c.Variables["player_buster"].String);
        Assert.Equal("x1", c.Variables["common_audio"].String);
        Assert.Equal("x1", c.Variables["pause_menu"].String);
    }

    [Fact]
    public void ARestrictedHostCannotRequestAnUnavailableProfileAfterPrecache()
    {
        var engine = new Mock<BaseEngine>().Object;
        engine.PlayerProfile = PlayerProfile.X1Strict;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
        var c = engine.Console;
        c.Enqueue("sv_cheats 1; player_profile x3; player_physics x2; player_buster x3; pause_menu x3; common_audio x2");
        c.Flush();
        Assert.Equal("x1-strict", c.Variables["player_profile"].String);
        Assert.Equal("x1-strict", c.Variables["player_physics"].String);
        Assert.Equal("x1-strict", c.Variables["player_buster"].String);
        Assert.Equal("x1", c.Variables["common_audio"].String);
        Assert.Equal("x1", c.Variables["pause_menu"].String);
        Assert.Same(PlayerProfile.X1Strict, engine.PlayerProfile);
    }

    [Theory]
    [InlineData("x1", OriginalGame.X1, typeof(MegaManXPlayerProfile))]
    [InlineData("x1-strict", OriginalGame.X1, typeof(StrictMegaManXPlayerProfile))]
    [InlineData("x2", OriginalGame.X2, typeof(MegaManX2PlayerProfile))]
    [InlineData("x3", OriginalGame.X3, typeof(MegaManX3PlayerProfile))]
    public void BundleSelectsMatchingPhysicsBusterAudioAndRoundTripsItsData(string name, OriginalGame game, Type type)
    {
        var profile = PlayerProfile.FromName(name);
        profile.Validate();
        Assert.IsType(type, profile);
        Assert.Equal(game, profile.SourceGame);
        Assert.Equal(name, profile.Physics.Name);
        Assert.Equal(game, profile.Buster.SourceGame);
        Assert.Equal(game, profile.Audio.SourceGame);
        var engine = new Mock<BaseEngine>().Object;
        engine.PlayerProfile = profile;
        Assert.Equal(profile.Physics, engine.PlayerPhysics);
        Assert.Equal(profile.Buster, engine.PlayerBuster);
        Assert.Equal(profile.Audio, engine.CommonAudio);
        Assert.Equal(game, engine.PauseMenu.SourceGame);
        engine.PauseMenu = PauseMenuProfile.Custom;
        engine.PlayerBuster = BusterProfile.Custom;
        Assert.Equal(profile.Physics, engine.PlayerPhysics);
        Assert.Equal(BusterProfile.Custom, engine.PlayerBuster);
        Assert.Equal(PauseMenuProfile.Custom, engine.PauseMenu);
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, true))
        using (var output = new EngineBinarySerializer(writer))
            output.WriteValue(typeof(PlayerProfile), profile);
        stream.Position = 0;
        using var reader = new BinaryReader(stream);
        using var input = new EngineBinarySerializer(reader);
        Assert.Equal(profile, input.ReadValue(typeof(PlayerProfile)));
    }
    [Theory]
    [InlineData("x1"), InlineData("x2"), InlineData("x3")]
    public void RestoringPlayerBundleRetainsIndependentHostMenuUntilItsOwnEnvelopeIsRead(string name)
    {
        var engine = new Mock<BaseEngine>().Object;
        var menu = PauseMenuProfile.X3 with
        {
            Name = "independent-host-menu"
        };
        engine.PauseMenu = menu;
        typeof(BaseEngine).GetMethod("ApplyPlayerProfile", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.Invoke(engine, [PlayerProfile.FromName(name), false]);
        Assert.Same(menu, engine.PauseMenu);
        engine.PlayerProfile = PlayerProfile.FromName(name);
        Assert.Equal(PlayerProfile.FromName(name).PauseMenu, engine.PauseMenu);
    }
    [Fact]
    public void CustomBundleRetainsHostPhysicsUnlessItExplicitlySuppliesOne()
    {
        var engine = new Mock<BaseEngine>().Object;
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        engine.PlayerProfile = PlayerProfile.Custom;
        Assert.Equal(PlayerPhysicsProfile.MegaManX3, engine.PlayerPhysics);
        var custom = new CustomPlayerProfile { Name = "custom-x", Physics = PlayerPhysicsProfile.MegaManX2 with { JumpSpeed = 6 }, Buster = BusterProfile.X1 };
        engine.PlayerProfile = custom;
        Assert.Equal(custom.Physics, engine.PlayerPhysics);
        Assert.Equal(BusterProfile.X1, engine.PlayerBuster);
        Assert.True(custom.UsesLegacyVisualProjection);
        Assert.Throws<ArgumentException>(() => (custom with { SpriteSheetName = "" }).Validate());
        Assert.Throws<ArgumentException>(() => PlayerProfile.FromName("missing"));
    }
}
