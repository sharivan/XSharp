using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareArenaMarkers(bool limited, bool native = true, bool pinned = true, int stage = 7)
    {
        PrepareEventSpawning();
        var fixture = LevelPackageTests.Fixture();
        var level = fixture["level.json"];
        level["game"] = "X2";
        level["id"] = $"X2/{stage:00}";
        level["stageId"] = stage;
        level["nativeControllers"] = native;
        if (pinned) level["sourceSha1"] = "637079014421563283CDED6AEAA0604597B2E33C";
        static JsonNode Marker(int index, int x, int y, int subtype = 0, int match = 0) => new JsonObject
        {
            ["index"] = index, ["type"] = 1, ["id"] = 0x2F, ["subtype"] = subtype,
            ["match"] = match, ["x"] = x, ["y"] = y
        };
        fixture["events/native.json"] = new JsonArray(Marker(0, 64, 384), Marker(1, 224, 412),
            Marker(2, 128, 393, subtype: 1), Marker(3, 128, 393, match: 1));
        using var stream = LevelPackageTests.Archive(fixture);
        var root = LevelPackage.Read(stream);
        var loader = new JsonLevelLoader(root);
        Set("customLevel", loader);
        Set("<CurrentStage>k__BackingField", root.Stage);
        engine.UseOriginalObjectSlots = limited;
        loader.ApplyEntities(engine);
    }

    [Theory]
    [InlineData(true, true, 7, 2)]
    [InlineData(false, true, 7, 0)]
    [InlineData(true, false, 7, 0)]
    [InlineData(true, true, 6, 0)]
    [InlineData(true, true, 12, 0)]
    public void X2OstrichBandsRequireTheStageEventAndOriginalSource(bool native, bool pinned, int stage, int expected)
    {
        PrepareArenaMarkers(true, native, pinned, stage);
        var markers = engine.Entities.OfType<IX2CameraEffectPlacement>().OfType<IBackgroundScrollSource>().ToArray();
        Assert.Equal(expected, markers.Length);
        Assert.All(markers, marker => Assert.False(marker.ControlsBackground));
    }

    [Fact]
    public void X2OstrichRunnerSwitchesFromTheMapToTheRearObjectPlaneOnAdmission()
    {
        PrepareEventSpawning();
        Set("customLevel", new JsonLevelLoader(OstrichArrival.Value));
        Set("<CurrentStage>k__BackingField", (ushort)7);
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(OverdriveOstrich), typeof(BossHealthHUD) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = Target();
        var body = engine.Entities.Create<OverdriveOstrich>().Target;
        body.Control.Initialize((150, 120));
        var ready = new OverdriveOstrichControl.Input(150, 100, 0, 0, 1, Grounded: true);
        body.Control.Advance(ready, _ => throw new InvalidOperationException(), () => 0);
        Assert.False(body.Runner.Active);
        Assert.False(((IX2OstrichArena)body).InterleaveMaps);
        Assert.Equal(0, body.ObjectPlane);
        player.InputLocked = true;
        typeof(OverdriveOstrich).GetMethod("OnThink", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(body, null);
        Assert.True(body.Runner.Active);
        Assert.True(((IX2OstrichArena)body).InterleaveMaps);
        Assert.Equal<byte?>(0, body.OriginalObjectPriority);
        Assert.Equal(-2, body.ObjectPlane);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2OstrichBandsAdmitOneOwnerAndStartAfterSetup(bool limited)
    {
        PrepareArenaMarkers(limited);
        var markers = engine.Entities.OfType<X2OstrichBands>().OrderBy(e => e.Origin.X.Floor()).ToArray();
        Assert.Equal(2, markers.Length);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.All(markers, marker => Assert.False(marker.Spawning || marker.Alive));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(128, 409, false);
        scanner.RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.All(markers, marker => Assert.True(marker.Alive));
        foreach (var marker in markers) TickRecoveryActor(marker);
        var owner = Assert.Single(markers, e => e.Alive && !e.MarkedToRemove);
        Assert.Equal(new Vector(224, 412), owner.Origin);
        Assert.Equal(limited ? 0x1838 : 0, (int)owner.CameraEventSlotAddress);
        Assert.True(owner.Initialized);
        Assert.False(owner.Published || owner.ControlsBackground || owner.SecondBuffer);
        Assert.False(owner.KillOnOffscreen);
        int[] shifts = [2, 3, 4, 5, 6, 7, 8, 5, 4, 3, 2, 1];
        bool second = false;
        foreach (int left in new[] { 0, 1, 2, 3, 4, 255, 256, 6047, 6048, 6055, 6056, 6057, -32768, -1 })
        {
            engine.Camera.SetOrigin(left + 128, 409, false);
            TickRecoveryActor(owner);
            Assert.True(owner.Published);
            Assert.Equal(second = !second, owner.SecondBuffer);
            Assert.Equal(shifts.Select(shift => (left & 0xFFFF) >> shift), Enumerable.Range(0, shifts.Length).Select(owner.Left));
        }
        // A custom page with only the foreground retains its ordinary scroll.
        Assert.False(owner.ControlsBackground);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FreezingSprites))!.SetValue(engine, true);
        engine.Camera.SetOrigin(901, 409, false);
        TickRecoveryActor(owner);
        Assert.Equal(65535, owner.CameraX);
        Assert.Equal(second, owner.SecondBuffer);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FreezingSprites))!.SetValue(engine, false);
        TickRecoveryActor(owner);
        Assert.Equal(773, owner.CameraX);
        Assert.Equal(!second, owner.SecondBuffer);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void X2OstrichBandsReadTheSameResidentPagesOnBothApproaches(int selector)
    {
        PrepareEventSpawning();
        using var graphics = new StageGraphics(engine);
        engine.Content.RegisterModule(new XSharp.Enemies.X2.X2EnemiesModule());
        var root = OstrichArrival.Value;
        var state = new LevelResourceState(selector, 0, 2);
        var loader = new JsonLevelLoader(root.ForResources(state), root);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        Set("<CurrentStage>k__BackingField", (ushort)7);
        Set("<CurrentResourceState>k__BackingField", state);
        loader.ApplyGraphics(engine);
        Assert.True(engine.HasOstrichBands);
        var indices = BaseEngine.ReadOstrichArena(engine.World.BackgroundLayout);
        Assert.NotNull(indices);
        Assert.Equal("CD6DBF303783AC06A72CBD3850D31F802EB2FF3D7454AC2A0C9BA900FCB7FAB4",
            Convert.ToHexString(SHA256.HashData(indices)));
        var planes = Get<Dictionary<(string, bool), BaseEngine.ScenerySource>>("scenerySources");
        int[] heights = [20, 12, 8, 8, 8, 8, 24, 8, 8, 16, 24, 80];
        int top = 0;
        for (int i = 0; i < heights.Length; i++)
        {
            Assert.Equal(top, X2OstrichBands.Top(i));
            var band = planes[($"X2/OstrichArena/{i}", true)];
            Assert.Equal((512, heights[i]), (band.Width, band.Height));
            Assert.Equal(indices.AsSpan((top + 1) * 512, heights[i] * 512).ToArray(), band.Indices);
            top += heights[i];
        }
        Assert.Equal(Consts.SCREEN_HEIGHT, top);

        X2OstrichBands.PlaceNative(engine, root);
        var markers = engine.Entities.OfType<X2OstrichBands>().Where(e => !e.Road).OrderBy(e => e.Origin.Y.Floor()).ToArray();
        Assert.Equal(new[] { new Vector(6112, 384), new Vector(6112, 816) }, markers.Select(m => m.Origin));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(6048 + 128, (selector == 0 ? 792 : 111) + 128, false);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.RestartScan();
        if (selector == 11)
        {
            // The shaft exposes the marker on the falling camera band.
            // A fresh population at the later Y omits the bottom strip.
            Assert.All(markers, e => Assert.False(e.Spawning || e.Alive));
            engine.Camera.SetOrigin(6048 + 128, 117 + 128, false);
            scanner.OnCameraUpdated();
        }
        engine.CompleteGameplaySpawns();
        var owner = Assert.Single(markers, e => e.Alive && !e.MarkedToRemove);
        Assert.Same(markers[selector == 0 ? 1 : 0], owner);
        TickRecoveryActor(owner);
        Assert.False(owner.ControlsBackground);
        TickRecoveryActor(owner);
        Assert.True(owner.ControlsBackground);
        Assert.Equal(6048, owner.CameraX);
        Assert.False(owner.UpperBackgroundOverTerrain);
        var follow = engine.Entities.Create<XSharp.Engine.Entities.Logical.BackgroundFollow>().Target;
        follow.Alive = true;
        follow.Enabled = true;
        follow.Hide();
        Assert.False(owner.ControlsBackground);
        follow.Show();
        Assert.True(owner.ControlsBackground);
    }

    [Fact]
    public void X2OstrichBandsLeaveEditedPagesUntouched()
    {
        PrepareEventSpawning();
        using var graphics = new StageGraphics(engine);
        var root = OstrichArrival.Value;
        var loader = new JsonLevelLoader(root);
        loader.ApplyGeometry(engine);
        var layout = engine.World.BackgroundLayout;
        var cell = layout.GetMapAtCell(16, 0)[0, 0];
        Assert.NotNull(BaseEngine.ReadOstrichArena(layout));
        cell.UpLayer = true;
        Assert.Null(BaseEngine.ReadOstrichArena(layout));
        cell.UpLayer = false;
        cell.Palette ^= 1;
        Assert.Null(BaseEngine.ReadOstrichArena(layout));
        engine.PrepareOstrichBands();
        Assert.False(engine.HasOstrichBands);
    }
}
