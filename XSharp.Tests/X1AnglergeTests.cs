using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X1Anglerge AdmitAnglerge(int index, bool slots)
    {
        PrepareOceanLevel(slots);
        PrepareFacingSprite<X1SmallExplosionEffect>("Explosion", "Explosion", 22);
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = engine.World.ForegroundLayout.BoundingBox;
        engine.Content.RegisterModule(new X1ObjectsModule());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X1Anglerge), typeof(X1AnglergePart), typeof(X1AnglergeSand),
                                     typeof(X1AnglergeBubble), typeof(X1AnglergeMissile) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        foreach (var (name, count) in new[] { (X1Anglerge.Sheet, 67), (X1AnglergeSand.Sheet, 6), (X1AnglergeBubble.Sheet, 16) })
        {
            var sheet = new MemorySheet();
            var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < count; i++)
                sequence.AddFrame(new Box(16 * i, 0, 16, 16), Box.EMPTY_BOX);
            var sheets = Get<List<SpriteSheet>>("spriteSheets");
            Get<Dictionary<string, int>>("spriteSheetsByName")[name] = sheets.Count;
            sheets.Add(sheet);
        }

        var record = ocean.Value.Entries["events/native.json"][index];
        Assert.Equal(0x21, record.GetProperty("id").GetInt32());
        int x = record.GetProperty("x").GetInt32(), y = record.GetProperty("y").GetInt32();
        var origin = new Vector(x, y);
        var placement = Assert.Single(ocean.Value.Entries["entities/entities.json"].EnumerateArray(), e =>
            e.GetProperty("ClassName").GetString() == "original_object" &&
            JsonLevelLoader.Position(e.GetProperty("Properties").GetProperty("origin")) == origin);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse(placement.GetRawText()));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        var actor = Assert.Single(engine.Entities.OfType<X1Anglerge>());
        Assert.Equal(origin, actor.Origin);
        Assert.Equal(record.GetProperty("subtype").GetUInt16(), actor.Subtype);
        Assert.False(engine.Content.TryCreate(OriginalGame.X1, 0x21, engine, 0xFF, origin, out _));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.NoConstraints = true;
        int left = (x & ~31) - 256;
        engine.Camera.SetOrigin(left + 127, 640, false);
        scanner.OnCameraUpdated();
        Assert.False(actor.Spawning);
        engine.Camera.SetOrigin(left + 128, 640, false);
        scanner.OnCameraUpdated();
        Assert.True(actor.Spawning);
        Assert.Equal(slots ? 0xE68 : 0, actor.CameraEventSlotAddress);
        var player = Target();
        player.Origin = (x - 88, 648);
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(player, false);
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithSolidSprites))!.SetValue(player, false);
        return actor;
    }

    private void VisitAnglerge(X1Anglerge body, int visit)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long) visit);
        engine.CompleteGameplaySpawns();
        TickRecoveryActor(body);
    }

    [Theory]
    [InlineData(19, false)]
    [InlineData(19, true)]
    [InlineData(33, false)]
    [InlineData(33, true)]
    public void X1AnglergeRegistersBothOceanEvents(int index, bool slots)
    {
        var body = AdmitAnglerge(index, slots);
        int x = body.Origin.X.Floor();
        VisitAnglerge(body, 1);
        Assert.Equal(body.Origin + (53, 9), body.Hitbox.Center);
        var parts = engine.Entities.OfType<X1AnglergePart>().ToArray();
        Assert.Equal(new byte[] { 0x1C, 0x0A, 0x1E }, parts.Select(part => part.PartId));
        Assert.All(parts, part => Assert.Same(body, part.Body));
        Assert.Equal(new Vector[] { (x + 50, 721), (x + 14, 696), (x, 717) }, parts.Select(part => part.Origin));
        if (slots)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16).Pool;
            Assert.True(pool.TryGetOwnedSlot(parts[1].Index, out var slot));
            Assert.Equal(0x1628, slot.Address);
            Assert.Equal(2, engine.FindFreeX1SmallEffectSlot(31));
        }
        Assert.Equal(2, body.Action);
        var offsets = new short[224];
        Assert.True(engine.TryStageForegroundOffsets(offsets));
        Assert.Equal(0, offsets[87]);
        Assert.Equal(-80, offsets[88]);
        Assert.Equal(-80, offsets[159]);
        Assert.Equal(0, offsets[160]);
        engine.Camera.SetOrigin(x - 256 + 128, 640, false);
        VisitAnglerge(body, 2);
        Assert.Equal(2, body.Action);
        engine.Camera.SetOrigin(x - 255 + 128, 640, false);
        VisitAnglerge(body, 3);
        Assert.Equal(4, body.Action);
        Assert.Equal(new Box(x - 160, 425, 272, 304), engine.CameraConstraintsBox);
        engine.Camera.SetOrigin(x - 160 + 128, 633, false);
        for (int t = 4; t <= 80; t++)
            VisitAnglerge(body, t);
        Assert.Equal(0, body.Phase);
        Assert.Equal(4, body.Action);
        Assert.Equal(0, body.RiseOffset);
        VisitAnglerge(body, 81);
        Assert.Equal(2, body.Phase);
        Assert.Equal(0, body.Action);
        Assert.Equal(20, engine.Entities.OfType<X1AnglergeSand>().Count());
        Assert.Equal(641, parts[0].Origin.Y.Floor());
        Assert.Equal(FixedSingle.FromSubpixels(696 * 256 - 264 * 78), parts[1].Origin.Y);
        Assert.False(engine.TryStageForegroundOffsets(offsets));
        TickRecoveryActor(parts[1]);
        Assert.True(parts[1].AcceptShots);
        Assert.Equal((FixedSingle) 6, parts[1].Health);
    }

    [Fact]
    public void X1AnglergeRetreatUsesTheOuterThresholdBeforeRearming()
    {
        var body = AdmitAnglerge(19, true);
        int x = body.Origin.X.Floor();
        VisitAnglerge(body, 1);
        engine.Camera.SetOrigin(x - 288 + 128, 640, false);
        VisitAnglerge(body, 2);
        Assert.Equal(6, body.Action);
        Assert.False(engine.TryStageForegroundOffsets(new short[224]));
        VisitAnglerge(body, 3);
        Assert.Equal(6, body.Action);
        engine.Camera.SetOrigin(x - 255 + 128, 640, false);
        VisitAnglerge(body, 4);
        Assert.Equal(2, body.Action);
        VisitAnglerge(body, 5);
        Assert.Equal(4, body.Action);
    }

    // Match the isolated calls in test_x1_anglerge_window.py. The other
    // controllers and unrelated random draws are intentionally suspended.
    private X1Anglerge ChooseAnglergeAttack(int index, int dx, ushort seed)
    {
        var body = AdmitAnglerge(index, true);
        int x = body.Origin.X.Floor();
        VisitAnglerge(body, 1);
        engine.Camera.SetOrigin(x - 256 + 128, 640, false);
        VisitAnglerge(body, 2);
        engine.Camera.SetOrigin(x - 255 + 128, 640, false);
        VisitAnglerge(body, 3);
        engine.Camera.SetOrigin(x - 160 + 128, 633, false);
        for (int t = 4; t <= 101; t++)
            VisitAnglerge(body, t);
        Assert.Equal(0, body.Action);
        Assert.Equal(1, body.Step);
        engine.Player.Origin = (x + dx, 648);
        engine.RNG.UpdateSeed(seed);
        VisitAnglerge(body, 102);
        Assert.Equal(0, body.Step);
        return body;
    }

    [Theory]
    [InlineData(19, -63, 0, 2)]
    [InlineData(19, -63, 1, 4)]
    [InlineData(19, -64, 0, 4)]
    [InlineData(19, -64, 1, 8)]
    [InlineData(33, -63, 0, 2)]
    [InlineData(33, -63, 1, 6)]
    [InlineData(33, -64, 0, 8)]
    [InlineData(33, -64, 1, 4)]
    public void X1AnglergeUsesThePlacementParameterAndStrictDistance(int index, int dx, ushort seed, int action)
    {
        var body = ChooseAnglergeAttack(index, dx, seed);
        Assert.Equal(action, body.Action);
    }

    [Theory]
    [InlineData(19, -88, 0, 512)]
    [InlineData(33, -40, 1, -512)]
    public void X1AnglergeAppliesFlowToPositionInsideItsSector(int index, int dx, ushort seed, int amount)
    {
        var body = ChooseAnglergeAttack(index, dx, seed);
        var player = engine.Player;
        var start = player.Origin;
        VisitAnglerge(body, 103);
        Assert.True(body.StartFlow);
        Assert.Equal(start, player.Origin);
        VisitAnglerge(body, 104);
        Assert.False(body.StartFlow);
        Assert.Equal(start + (FixedSingle.FromSubpixels(amount), 0), player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        var bubble = Assert.Single(engine.Entities.OfType<X1AnglergeBubble>());
        Assert.Equal(amount < 0 ? 255 : 0, bubble.Variant);
        player.Origin = body.Origin + (-16, -80);
        VisitAnglerge(body, 105);
        Assert.Equal(body.Origin + (-16, -80), player.Origin);
        player.Origin = body.Origin + (-160, 10);
        VisitAnglerge(body, 106);
        Assert.Equal(0, body.Action);
        Assert.Equal(body.Origin + (-160, 10), player.Origin);
    }

    [Theory]
    [InlineData(-80, 30, false)]
    [InlineData(-48, 20, true)]
    public void X1AnglergeWindowHonorsTheTwoPlayerCorners(int dx, int dy, bool detected)
    {
        var body = ChooseAnglergeAttack(19, -63, 0);
        var player = engine.Player;
        player.Invincible = true;
        for (int t = 103; t < 156; t++)
            VisitAnglerge(body, t);
        player.Invincible = false;
        player.Origin = body.Origin + (dx, dy);
        VisitAnglerge(body, 156);
        Assert.Equal(8, body.Step);
        VisitAnglerge(body, 157);
        Assert.Equal(detected ? 10 : 8, body.Step);
        if (detected)
        {
            for (int t = 158; t <= 211; t++)
                VisitAnglerge(body, t);
            Assert.Equal(6, body.Action);
            VisitAnglerge(body, 212);
            Assert.True(body.StrongFlow);
            var before = player.Origin;
            VisitAnglerge(body, 213);
            Assert.Equal(before - (4, 0), player.Origin);
        }
    }

    [Fact]
    public void X1AnglergeCompletesAnUninterruptedWindow()
    {
        var body = ChooseAnglergeAttack(19, -63, 0);
        engine.Player.Invincible = true;
        var steps = new List<(int, int)>();
        for (int t = 103; t <= 460; t++)
        {
            int prior = body.Step;
            VisitAnglerge(body, t);
            if (body.Step != prior)
                steps.Add((t, body.Step));
        }
        Assert.Equal(new[] { (103, 2), (104, 4), (136, 6), (152, 8), (423, 10), (439, 12), (460, 0) }, steps);
        Assert.Equal(0, body.Action);
    }

    [Fact]
    public void X1AnglergeWindowReleasesOnAntennaLoss()
    {
        var body = ChooseAnglergeAttack(19, -63, 0);
        VisitAnglerge(body, 103);
        Assert.Equal(2, body.Step);
        Assert.True(body.TryScanSpan(611, out int left, out int right));
        Assert.Equal((3024, 3024), (left, right));
        Assert.False(body.TryScanSpan(612, out _, out _));
        VisitAnglerge(body, 104);
        Assert.Equal(4, body.Step);
        var antenna = Assert.Single(engine.Entities.OfType<X1AnglergePart>(), part => part.PartId == 0x0A);
        TickRecoveryActor(antenna);
        antenna.Break();
        Assert.True(antenna.Detached);
        Assert.False(body.HasAntenna);
        VisitAnglerge(body, 105);
        Assert.Equal(0, body.Action);
        Assert.False(body.TryScanSpan(611, out _, out _));
    }

    [Theory]
    [InlineData(0, 4)]
    [InlineData(2, 2)]
    [InlineData(4, 0)]
    public void X1AnglergeSharesOneRouteAndStopsAtTheFirstUnavailableSlot(int occupied, int count)
    {
        var body = ChooseAnglergeAttack(19, -88, 1);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        for (int i = 0; i < 4 + occupied; i++)
            Assert.True(slots.TryAllocate(1000 + i, out _));
        int draws = 0;
        engine.RNG.UpdateSeed(7);
        engine.RNG.Advanced += (_, _) => draws++;
        VisitAnglerge(body, 103);
        Assert.Equal(1, draws);
        var shots = engine.Entities.OfType<X1AnglergeMissile>().ToArray();
        Assert.Equal(count, shots.Length);
        Assert.Equal(new Vector[] { (3067, 623), (3067, 661), (3079, 623), (3079, 661) }.Take(count),
            shots.Select(shot => shot.Origin));
        for (int i = 0; i < shots.Length; i++)
        {
            Assert.Equal(3 - i, shots[i].Variant);
            Assert.Equal(6, shots[i].Route);
            Assert.Same(body, shots[i].Body);
        }
    }

    // Captured by test_x1_anglerge_volley.py, one visit per hostile dispatch.
    [Theory]
    [InlineData(19, 0, 1177, "153E87F6B194347937C25A1412ED91CC68DD40FA0F3AF2ED4D4D142D5B494D26")]
    [InlineData(33, 0, 1177, "153E87F6B194347937C25A1412ED91CC68DD40FA0F3AF2ED4D4D142D5B494D26")]
    [InlineData(19, 2, 1082, "0AB5314B0C48BA52CD5B7A40A240464C326D23A6183792EB53DC2C31C65BF5AA")]
    [InlineData(33, 2, 1082, "0AB5314B0C48BA52CD5B7A40A240464C326D23A6183792EB53DC2C31C65BF5AA")]
    [InlineData(19, 5, 1116, "D2340E34AF128E26A48042EF54849783B59606BAE30E20C5361F404D2CA4CC9B")]
    [InlineData(33, 5, 1116, "D2340E34AF128E26A48042EF54849783B59606BAE30E20C5361F404D2CA4CC9B")]
    [InlineData(19, 7, 1166, "AE9517BDA274473E19E76C28BCE2FEA6BBB281CE9659B4C614EC2AD33E72235F")]
    [InlineData(33, 7, 1166, "AE9517BDA274473E19E76C28BCE2FEA6BBB281CE9659B4C614EC2AD33E72235F")]
    public void X1AnglergeVolleyMatchesAllNativeTurnsAndContactBoxes(int index, ushort seed, int visits, string expected)
    {
        var body = ChooseAnglergeAttack(index, -88, (ushort)(index == 19 ? 1 : 0));
        engine.Player.NoClip = true; // Isolate motion and receivers from the hurt sequence.
        engine.RNG.UpdateSeed(seed);
        VisitAnglerge(body, 103);
        engine.CompleteGameplaySpawns();
        var volley = engine.Entities.OfType<X1AnglergeMissile>().OrderByDescending(m => m.Variant).ToArray();
        Assert.Equal(4, volley.Length);
        using var data = new MemoryStream();
        using var writer = new BinaryWriter(data);
        foreach (var missile in volley)
        {
            for (ushort t = 1; t <= 500; t++)
            {
                TickRecoveryActor(missile);
                if (!missile.Alive || missile.MarkedToRemove)
                    break;
                Assert.True(t < 500);
                var box = missile.Hitbox - missile.Origin;
                writer.Write(missile.Variant);
                writer.Write(t);
                writer.Write(missile.Action);
                writer.Write((byte)missile.CurrentAnimation.CurrentFrame);
                writer.Write((missile.Origin.X.RawValue - body.Origin.X.RawValue) >> 8);
                writer.Write(missile.Origin.Y.RawValue >> 8);
                writer.Write((byte)((box.Left + box.Right).Floor() / 2));
                writer.Write((byte)((box.Top + box.Bottom).Floor() / 2));
                writer.Write((byte)(box.Width.Floor() / 2));
                writer.Write((byte)(box.Height.Floor() / 2));
                if (t == 129)
                {
                    Assert.Equal(8, missile.Action);
                    Assert.Equal((missile.Variant & 1) == 1 ? 26 : 13, missile.CurrentAnimation.CurrentFrame);
                }
            }
        }
        Assert.Equal(visits * 17, data.Length);
        Assert.Equal(expected, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data.ToArray())));
    }

    [Fact]
    public void X1AnglergeDefeatRestoresCameraAndClearsOnlyLocalCells()
    {
        var body = ChooseAnglergeAttack(19, -88, 0);
        var layout = engine.World.ForegroundLayout;
        var other = layout.GetMapFrom((4382, 633));
        var anchor = body.Origin;
        var original = layout.GetMapFrom(anchor);
        var empty = engine.ResolveLevelMap("ForegroundTilemap", 1);
        Assert.NotSame(original, empty);
        body.Break();
        VisitAnglerge(body, 103);
        Assert.Equal(4, body.Phase);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        engine.RNG.UpdateSeed(0x34B0);
        VisitAnglerge(body, 104);
        Assert.Same(empty, layout.GetMapFrom(body.Origin));
        VisitAnglerge(body, 105);
        VisitAnglerge(body, 106);
        Assert.Same(original, layout.GetMapFrom(body.Origin));
        for (int t = 107; t < 223; t++)
            VisitAnglerge(body, t);
        var bursts = engine.Entities.OfType<X1SmallExplosionEffect>().ToArray();
        // Only the parent advances here. Sand, bubbles and previously
        // allocated explosions keep their slots, so six requests miss.
        Assert.Equal(15 * 3, draws);
        Assert.Equal(9, bursts.Length);
        Assert.Contains(bursts, b => b.PixelOrigin == new Vector(3062, 655));
        Assert.All(bursts, b =>
        {
            Assert.InRange(b.PixelOrigin.X.Floor(), 3022, 3085);
            Assert.InRange(b.PixelOrigin.Y.Floor(), 601, 664);
        });
        Assert.NotEqual(layout.BoundingBox, engine.CameraConstraintsBox);
        PrepareDropSheet(typeof(XSharp.Engine.Entities.Items.SmallHealthRecover));
        engine.RNG.UpdateSeed(0x34B0);
        VisitAnglerge(body, 223);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(layout.BoundingBox, engine.CameraConstraintsBox);
        Assert.Same(empty, layout.GetMapFrom(anchor));
        Assert.Same(other, layout.GetMapFrom((4382, 633)));
    }
}
