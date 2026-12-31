using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Enemies.X3;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3IntroArmorStageTests
{
    private const string Armor = "X3.Opening.Armor";
    private static readonly int[] Flight = [0, 25, 27, 35, 36, 39, 40, 41, 46];
    private static readonly int[] Captive = [0, 1, 2, 11, 12, 13, 14, 15, 16, 17, 11, 12, 4];

    private sealed record Receipt(string Bank, long Opaque, string[][] Frames);

    private static Receipt Read([CallerFilePath] string file = "")
    {
        string path = Path.Combine(Path.GetDirectoryName(file)!, "..", "docs", "parity", "cloud-reviews",
            "b440-b441-x3-intro-armor.json");
        return JsonSerializer.Deserialize<Receipt>(File.ReadAllBytes(path),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })!;
    }

    [MacRoomFact]
    public void EquipmentKeepsTheTransfersColorsAndAnchorsOfTheActingCharacter()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX3(0, 0);
        var reference = Read();
        using var stream = typeof(Mac).Assembly.GetManifestResourceStream("Objects/X3/IntroArmor.bin");
        Assert.NotNull(stream);
        Assert.Equal(reference.Bank, Convert.ToHexString(SHA256.HashData(stream)));
        stream.Position = 2;
        using var reader = new BinaryReader(stream);
        var sheet = stage.Game.GetSpriteSheetByName(Armor);
        var frames = sheet.GetFrameSequence("Original");
        Assert.Equal(72, frames.Count);
        Assert.Equal(reference.Frames.Length, frames.Count);
        for (int i = 1; i < 16; i++)
        {
            var c = sheet.CurrentPalette.GetColor(i);
            Assert.Equal(reader.ReadUInt16() & 0x7FFF, (c.R >> 3) | (c.G >> 3) << 5 | (c.B >> 3) << 10);
        }
        long opaque = 0;
        for (int i = 0; i < frames.Count; i++)
        for (int right = 0; right <= 1; right++)
        {
            var pixels = X3ZeroCellStageTests.IndexedView(frames[i], right != 0);
            opaque += pixels.Count(b => b != 0);
            Assert.Equal(reference.Frames[i][right], Convert.ToHexString(SHA256.HashData(pixels)));
        }
        Assert.Equal(reference.Opaque, opaque);
    }

    internal static void Equip(BaseEngine engine)
    {
        engine.EquipArmor(ArmorLoadout.FromParts((ArmorParts)15, OriginalGame.X3));
        engine.StageSize = (256, 224);
        engine.DrawScale = 1;
    }

    internal static void CheckCaptive(BaseEngine engine, Sprite actor, bool right)
    {
        int pose = actor.CurrentAnimation.CurrentFrame;
        Check(engine, actor, Mac.CapturedSheet, pose, Captive[pose], 15, right);
    }

    private static void Check(BaseEngine engine, Sprite actor, string sheet, int bare, int cell, int bits, bool right, bool gold = false)
    {
        var calls = Mock.Get(engine).Invocations;
        calls.Clear();
        actor.Render(engine);
        var draws = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        var expected = new List<(string Sheet, int Index)>
        {
            (bits & 1) == 0 ? (sheet, bare) : (Armor, cell * 4)
        };
        if ((bits & 4) != 0) expected.Add((Armor, cell * 4 + 1));
        if ((bits & 8) != 0) expected.Add((Armor, cell * 4 + 2));
        if ((bits & 2) != 0) expected.Add((Armor, cell * 4 + 3));
        Assert.True(draws.Length == expected.Count,
            $"{sheet} pose {bare}, equipment {bits}: expected {expected.Count} layers but drew {draws.Length}");
        for (int i = 0; i < expected.Count; i++)
        {
            var source = engine.GetSpriteSheetByName(expected[i].Sheet);
            Assert.NotNull(source);
            Assert.Same(source.GetFrame(expected[i].Index).Texture, draws[i].Arguments[0]);
            var palette = gold ? engine.GetPaletteByName(X3CapsulePalettes.Key(0x90, 0x1B8)) : source.CurrentPalette;
            Assert.NotNull(palette);
            Assert.Same(palette, draws[i].Arguments[1]);
            Assert.Equal(right ? 1f : -1f, Assert.IsType<Matrix>(draws[i].Arguments[4]).M11);
        }
    }

    [MacRoomFact]
    public void AllFlightPosesRespectEachSlotAndKeepTheActorClock()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX3(0, 0);
        var engine = stage.Game;
        var seen = new HashSet<int>();
        for (int visit = 0; visit < 2300; visit++)
        {
            var prior = engine.Entities.OfType<X3IntroScene>().SingleOrDefault()?.Flight;
            stage.Tick(prior?.Partner.State == X3IntroPartner.Phase.Talk ? Keys.SHOT : Keys.NONE);
            var scene = engine.Entities.OfType<X3IntroScene>().SingleOrDefault();
            if (scene?.Flight is not { Visible: true } flight ||
                ((IPlayerPoseEffect)scene).GetPlayerPose(engine.Player) == null || !seen.Add(flight.Pose)) continue;
            var player = engine.Player;
            int cell = Array.IndexOf(new[] { 0, 1, 2, 25, 27, 35, 36, 39, 40, 41, 46, 51, 52 }, flight.Pose);
            int index = Array.IndexOf(Flight, flight.Pose);
            Assert.True(index >= 0 && cell >= 0);
            Equip(engine);
            var before = (player.Origin, player.CurrentAnimation.CurrentFrame, player.Hitbox);
            for (int bits = 0; bits <= 15; bits++)
            {
                engine.EquipArmor(ArmorLoadout.FromParts((ArmorParts)bits, OriginalGame.X3));
                Check(engine, player, "X3.Opening.Pilot", index, cell, bits, true);
                Assert.Equal(before, (player.Origin, player.CurrentAnimation.CurrentFrame, player.Hitbox));
            }
            engine.EquipArmor(new ArmorLoadout { Body = new(OriginalGame.X1), Arms = new(OriginalGame.X2) });
            Check(engine, player, "X3.Opening.Pilot", index, cell, 6, true);
            Assert.Equal(OriginalGame.X1, engine.PlayerArmorEquipment.Body!.Game);
            Assert.Equal(OriginalGame.X2, engine.PlayerArmorEquipment.Arms!.Game);
            var chip = new ArmorPartEquipment(OriginalGame.X3, Enhanced: true);
            engine.EquipArmor(new ArmorLoadout { Helmet = chip, Body = chip, Arms = chip, Legs = chip });
            Check(engine, player, "X3.Opening.Pilot", index, cell, 15, true, gold: true);
            if (seen.Count == Flight.Length) break;
        }
        Assert.Equal(Flight, seen.Order().ToArray());
    }
}
