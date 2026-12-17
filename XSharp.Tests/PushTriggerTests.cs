using System.Text.Json;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void PushTriggerAddsOneExternalStepAtSharedEdgesOnlyWhileMoving()
    {
        PrepareEventSpawning();
        var player = Target();
        player.CheckTouchingEntities = true;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(TriggerPush).AssemblyQualifiedName!] =
            new(typeof(TriggerPush)) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        foreach (int x in new[] { 64, 128 })
        {
            var origin = new { x, y = 64 };
            fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
            {
                ClassName = "trigger_push",
                Properties = new
                {
                    origin, OnlyMoving = true, Push = new { x = x == 64 ? -0.25 : -2, y = 0 },
                    Hitbox = new { origin, mins = new { x = 0, y = 0 }, maxs = new { x = 64, y = 64 } }
                }
            }));
        }
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var fields = engine.Entities.OfType<TriggerPush>().OrderBy(t => t.Origin.X.Floor()).ToArray();
        Assert.Equal(2, fields.Length);
        foreach (var field in fields) FinishSpawn(field);
        void Step(int x, int y, int subpixels)
        {
            player.ResetExternalVelocity();
            player.Origin = (x, y);
            player.UpdatePartition(true);
            var velocity = player.Velocity;
            foreach (var field in fields)
            {
                field.PreThink();
                field.DoFrame();
            }
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(subpixels), 0), player.ExternalVelocity);
            Assert.Equal(velocity, player.Velocity);
        }
        player.Velocity = default;
        Step(100, 100, 0);
        player.Velocity = (0, 1);
        Step(100, 100, -64);
        Step(127, 64, -64);
        Step(128, 64, -512);
        fields[1].Disable();
        Step(128, 100, 0);
        fields[1].Enable();
        Step(128, 100, -512);
        Step(192, 100, 0);
        Step(128, 128, 0);
    }
}
