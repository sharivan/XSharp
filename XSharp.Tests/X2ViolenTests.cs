using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0x634B, 2624, 1450, "D155A22379A5743F77A9848A67B7C30A6823AD70E645F31F95792DAE5CCAD4DD")]
    [InlineData(1, 2624, 340, "47880A33036AE34D4132C1562E1E26167C645EA96DC5DBCED659148A9BAD2EAC")]
    [InlineData(8, 2797, 376, "983A1C412D05B82B4AE4EB5B78D09023990FF058C0905CA6F38FC302475B8FC7")]
    public void ViolenFortressControllerMatchesTheBodyAndWeaponOnThePlacedForeground(
        ushort seed, int playerX, int visits, string expected)
    {
        X2EncounterTerrain("09", new Box(2560, 0, 256, 224));
        var rng = engine.RNG;
        rng.UpdateSeed(seed);
        var control = new ViolenControl();
        control.Enter(2768, 16);
        var input = new ViolenControl.Input(playerX, 164, () => (byte)rng.NextValue(),
            (x, y) => engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE)
        {
            EditMaps = index => ViolenRoom.Edit(engine, (2560, 0), index)
        };
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        for (int t = 1; t <= visits; t++)
        {
            var result = control.Advance(input);
            var ball = control.Flail;
            int hits = (result.HorizontalImpact ? 1 : 0) + (result.VerticalImpact ? 1 : 0);
            // In the reference the small slots are available. Five pieces
            // consume two random steps each in the later effect pass.
            for (int i = 0; i < 10 * hits; i++) rng.NextValue();
            foreach (int field in new[]
            {
                (int)control.Action, control.Step, control.X256, control.Y256, control.Horizontal,
                control.Upward, control.Health, control.Pose, (int)ball.Mode, ball.Step, ball.X256,
                ball.Y256, ball.Horizontal, ball.Upward, ball.Pose, rng.Value, ball.Timer, ball.Sector,
                ball.Direction, ball.Interval, control.Timer, hits
            }) writer.Write(field);
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    [Fact]
    public void ViolenFortressUsesDistinctReflectFlashAndOrdinaryRows()
    {
        // docs/parity/native-damage-rows/x2.csv, every column of each receiver.
        static byte[] Row(int receiver) => Enumerable.Range(0, 38)
            .Select(column => ViolenRoom.Response(receiver, column)).ToArray();
        Assert.All(Row(0), response => Assert.Equal(0x80, response));
        Assert.Equal(Convert.FromHexString("0000000008000080000000000000000000000000000000000000000000010000000000000000"), Row(5));
        Assert.Equal(Convert.FromHexString("0101010202800180028080808080800180048080808080808080808080018080808080808080"), Row(0x1F));
        Assert.Equal(0, ViolenRoom.Response(0, -1));
        Assert.Equal(0, ViolenRoom.Response(0x1F, 38));
    }

    [Fact]
    public void ViolenFirstHitWaitsForTheSolidCommandAndDeathWaitsForThePlayerAndDialogue()
    {
        var body = new ViolenControl();
        body.Enter(2768, 16);
        var input = new ViolenControl.Input(2624, 164, () => 0,
            (_, y) => y >= 192 ? CollisionData.SOLID : CollisionData.NONE);
        for (int i = 1; i <= 172; i++)
        {
            var output = body.Advance(input);
            Assert.Equal(i == 36, output.ShakeFloor);
            Assert.Equal(i == 122, output.StartFight);
            if (i >= 36) Assert.Equal(165, body.Y);
            Assert.False(body.Strike(1));
        }
        body.Advance(input);
        Assert.True(body.Strike(32));
        Assert.False(body.Strike(1));
        Assert.True(body.Advance(input).Freeze);
        for (int t = 2; t <= 60; t++) Assert.False(body.Advance(input).Release);
        Assert.True(body.Advance(input).Release);
        for (int i = 0; i < 3; i++) Assert.False(body.Advance(input).Message);
        Assert.True(body.Advance(input with { PlayerGrounded = true }).Message);
        Assert.False(body.Advance(input with { MessageOpen = true }).Defeat);
        Assert.True(body.Advance(input).Defeat);
        Assert.False(body.Advance(input).Defeat);
        Assert.Equal(ViolenControl.Phase.Defeat, body.State);
        body.FinishDefeat();
        Assert.Equal(ViolenControl.Phase.Victory, body.State);
    }

    [Fact]
    public void ViolenFortressBodyOwnsTheOnlyDirectPlacementAndRejectsChildRoles()
    {
        var package = X2EncounterTerrain("09", new Box(2560, 0, 256, 224));
        var body = Assert.Single(package.Entries["events/native.json"].EnumerateArray().Where(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x5A));
        Assert.Equal((103, 0, 2768, 16), (body.GetProperty("index").GetInt32(),
            body.GetProperty("subtype").GetInt32(), body.GetProperty("x").GetInt32(), body.GetProperty("y").GetInt32()));
        var registry = new EnemyContentRegistry();
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X2, 0x5A));
        registry.RegisterModule(new X2BossesModule());
        Assert.Equal("XSharp.Bosses.X2.Violen", registry.GetDefaultActorType(OriginalGame.X2, 0x5A)?.FullName);
        foreach (ushort variant in new ushort[] { 2, 4, 6, 8 })
        {
            Assert.True(registry.TryCreate(OriginalGame.X2, 0x5A, engine, variant, (2768, 16), out var rejected));
            Assert.Null(rejected);
        }
        foreach (ushort stage in new ushort[] { 1, 8, 10, 11, 12 })
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
            Assert.True(registry.TryCreate(OriginalGame.X2, 0x5A, engine, 0, (2768, 16), out var rejected));
            Assert.Null(rejected);
        }
    }
}
