using System.Security.Cryptography;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2AirShotArmorTests
{
    [Fact]
    public void BothAirborneFollowUpsRetainTheX2ShadowsAndWhitesInTheTigerStage()
    {
        using var stage = new PackagedStage(true, keepFrames: true) { ProfileOverride = PlayerProfile.X2 };
        stage.LoadX3(8, 1);
        var game = stage.Game;
        var equipment = ArmorLoadout.FromParts(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs | ArmorParts.Body,
            OriginalGame.X2);
        game.EquipArmor(equipment);
        CheckAirLayers(game, equipment, false);
        var palette = game.GetPaletteByName(game.NormalPlayerPalette);
        Assert.Equal(new Color(112, 32, 8, 255), palette.GetColor(1));
        Assert.Equal(new Color(240, 240, 240, 255), palette.GetColor(13));

        string root = NativeLevelAnimationTests.Root;
        using var atlas = File.OpenRead(Path.Combine(root, "XSharp", "Assets", "Sprites", "X", "X.png"));
        var pixels = RgbSheetReader.ReadRgba(atlas, 1420, 3294);
        using var programs = File.OpenRead(Path.Combine(root, "XSharp.Assets.X2", "Capsules", "ArmorCapsulePalettesX2.json"));
        var colors = X2CapsulePalettes.Read(programs).Programs.Single(p => p.Resource == 0x100).Writes.Single().Colors;

        using var native = File.OpenRead(Path.Combine(root, "XSharp", "Assets", "Sprites", "X", "X2NativeArmorPoses.png"));
        var indexed = RgbSheetReader.ReadRgba(native, 1088, 320);
        Assert.True(game.TryGetNativePlayerArmorLayers(new(OriginalGame.X2, false, 94), equipment, out var first));
        foreach (var layer in new[] { first.Base, first.Body, first.Legs, first.Arms }) CheckNative(layer);

        void CheckNative(SpriteSheet.Frame layer)
        {
            var actual = Assert.IsType<LevelReaderTests.MemoryTexture>(layer.Texture);
            Assert.Equal((64, 64, Format.L8), (actual.Width, actual.Height, actual.Format));
            int left = (int)layer.SourceBox.Left, top = (int)layer.SourceBox.Top;
            for (int y = 0; y < actual.Height; ++y)
            for (int x = 0; x < actual.Width; ++x)
            {
                int p = 4 * (1088 * (top + y) + left + x);
                int index = actual.Bytes[y * actual.Pitch + x];
                if (indexed[p + 3] == 0) Assert.Equal(0, index);
                else Assert.Equal(new Color(indexed[p], indexed[p + 1], indexed[p + 2], indexed[p + 3]), Player.PALETTE[index]);
            }
        }

        foreach (bool buffered in new[] { false, true })
        {
            var control = new X2ArmFiringControl();
            control.Begin(true, true, buffered);
            Assert.Equal(buffered ? 0xA3B4 : 0xA3C8, control.Snapshot.Script);
            Assert.True(control.Step(false, false, false).DeferredMotion);
            int brown = 0, white = 0, emissions = 0;
            byte previous = 0;
            for (int tick = 0; tick <= 21; ++tick)
            {
                byte image = control.Image;
                Assert.Equal(tick < 2 ? 95 : tick < 7 ? 96 : tick < 9 ? 97 : 98, image);
                if (image != previous)
                {
                    previous = image;
                    var pose = new NativeArmorPose(OriginalGame.X2, false, image);
                    Assert.True(game.TryGetNativePlayerArmorLayers(pose, equipment, out var layers));
                    // The arm is already indexed. The other three pieces come from X.png.
                    CheckNative(layers.Arms);
                    Assert.True(game.TryGetNativePlayerArmorLayers(pose with { Game = OriginalGame.X3 },
                        equipment.With(ArmorParts.Arms, new(OriginalGame.X3)), out var mixed));
                    Assert.Equal(layers.Base.SourceBox, mixed.Base.SourceBox);
                    Assert.NotSame(layers.Arms.Texture, mixed.Arms.Texture);
                    CheckLayer(layers.Base, image switch { 95 => 4, 96 => 22, _ => int.MaxValue });
                    CheckLayer(layers.Body);
                    CheckLayer(layers.Legs, image == 95 ? 2 : int.MaxValue);
                }
                var result = control.Step(false, false, false);
                Assert.Equal(tick == 7 ? 2 : 0, result.Emit);
                Assert.Equal(tick == 21, result.Finished);
                if (result.Emit != 0) emissions++;
            }
            Assert.Equal((180, 230, 1), (brown, white, emissions));

            void CheckLayer(SpriteSheet.Frame layer, int lowerY = int.MaxValue)
            {
                var actual = Assert.IsType<LevelReaderTests.MemoryTexture>(layer.Texture);
                Assert.Equal(Format.L8, actual.Format);
                int left = (int)layer.SourceBox.Left, top = (int)layer.SourceBox.Top;
                for (int y = 0; y < actual.Height; ++y)
                for (int x = 0; x < actual.Width; ++x)
                {
                    int sourceX = top + y - layer.SourceBox.Origin.Y.Floor() >= lowerY ? x + 1 : x;
                    int index = actual.Bytes[y * actual.Pitch + x];
                    if (sourceX == actual.Width)
                    {
                        Assert.Equal(0, index);
                        continue;
                    }
                    int p = 4 * (1420 * (top + y) + left + sourceX);
                    if (pixels[p + 3] == 0)
                    {
                        Assert.Equal(0, index);
                        continue;
                    }
                    int snes = (pixels[p] >> 3) | (pixels[p + 1] >> 3) << 5 | (pixels[p + 2] >> 3) << 10;
                    if (snes == 0x048E) brown++;
                    if (snes == 0x739C)
                    {
                        white++;
                        snes = 0x7BDE;
                    }
                    Assert.InRange(index, 1, 15);
                    Assert.Equal(snes, colors[index]);
                }
            }
        }
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void FullX2ArmorReplaysBothArmScriptsAndTheirPaletteWrites(bool tiger, bool playerBanks)
    {
        using var stage = new PackagedStage(true, keepFrames: true)
        {
            ProfileOverride = PlayerProfile.X2,
            IncludePlayerBanks = playerBanks
        };
        if (tiger) stage.LoadX3(8, 0);
        else stage.LoadX2(2, 0);
        var game = stage.Game;
        game.PlayerGodMode = true;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        game.EquipArmor(ArmorLoadout.FromParts(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs | ArmorParts.Body,
            OriginalGame.X2));
        CheckAirLayers(game, game.PlayerArmorEquipment, playerBanks);
        var x = game.Player;
        // The packaged level includes the entry sequence. Start the input comparison at rest.
        for (int t = 0; t < 306; t++) stage.Tick();
        Assert.True(x.Alive && x.Landed && !x.InputLocked);
        var start = x.Origin;
        var poses = new SortedDictionary<byte, byte[]>();
        using var samples = new MemoryStream();
        using var writer = new BinaryWriter(samples);
        for (int t = 211; t <= 777; t++)
        {
            var keys = t is >= 211 and < 421 or 444 or >= 521 and < 723 or 747 ? Keys.SHOT : Keys.NONE;
            if (t is >= 413 and < 501) keys |= Keys.JUMP;
            stage.Tick(keys);
            if (t is not (>= 420 and <= 460 or >= 721 and <= 777)) continue;

            var state = x.NativeBusterChargeState;
            writer.Write((x.Origin.X - start.X).RawValue >> 8);
            writer.Write((x.Origin.Y - start.Y).RawValue >> 8);
            writer.Write((byte)(x.NativeArmGunImage ?? 0));
            writer.Write(state.Counter);
            writer.Write(state.Phase);
            writer.Write(state.FirstStored);
            writer.Write(state.SecondStored);
            // First CPU request for each of the seventeen poses. The corresponding
            // OAM and CGRAM are inspected on the next presentation.
            if (t is 421 or 422 or 427 or 429 or 444 or 446 or 451 or 453 or 459 or
                723 or 724 or 729 or 731 or 747 or 748 or 750 or 755)
            {
                bool highlight = t is 429 or 444 or 731 or 747 or 750 or 755;
                var palette = game.GetPaletteByName(x.PaletteName);
                using var colors = new MemoryStream();
                using var row = new BinaryWriter(colors);
                for (int index = 1; index < 16; index++)
                {
                    var c = palette.GetColor(index);
                    Assert.Equal(255, c.A);
                    row.Write((ushort)((c.R >> 3) | (c.G >> 3) << 5 | (c.B >> 3) << 10));
                }
                Assert.Equal(highlight
                    ? "DEAF553B91C58987C6DD1773EC95116F3E456861CE8AE1D38E8366F98A68013B"
                    : "F4E8425623CFAB84C50ADC5217094486FB795BD418A42CDD2C98F0C156C1D4C9",
                    Convert.ToHexString(SHA256.HashData(colors.ToArray())));

                // Observe the four submitted planes. Use the integer sprite
                // pivot even when the physics origin falls between pixels.
                var calls = Mock.Get(game).Invocations;
                calls.Clear();
                x.Render(game);
                var draws = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
                Assert.Equal(4, draws.Length);
                var indices = new byte[256 * 224];
                var pixels = X2IndexedActorPlane.Compose(x.PixelOrigin - (32, 32), draws, indices);
                var plane = new byte[64 * 64];
                for (int p = 0; p < indices.Length; ++p)
                {
                    byte ink = indices[p];
                    if (ink == 0) continue;
                    int u = p % 256, v = p / 256;
                    Assert.True(u < 64 && v < 64);
                    Assert.Equal(palette.GetColor(ink).ToBgra(), pixels[p]);
                    plane[v * 64 + u] = ink;
                }
                poses.Add((byte)(x.NativeArmGunImage ?? 0), plane);
            }
            if (t is 460 or 777)
            {
                Assert.Equal(t == 460
                    ? "184C266B4D97DD5FBF321C8522B93C379C44D51FBB17CB4AE0D8C11285AC7D93"
                    : "0715E75D3BDBDEE3436141F569F6EB5A8A02481167F9A9E96E512E1E843A1B66",
                    Convert.ToHexString(SHA256.HashData(samples.ToArray())));
                samples.SetLength(0);
            }
        }

        Assert.Equal(Enumerable.Range(82, 17).Select(i => (byte)i), poses.Keys);
        // Both stages must submit all seventeen native images. Older
        // packages without the X2 player bank retain their authored atlas.
        using var composite = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (byte[] plane in poses.Values) composite.AppendData(plane);
        Assert.Equal(playerBanks
            ? "5366B7208D9AA75C57E9937A394E7145C981FDA48AD8401D0A7048472A329969"
            : "86672568A4AE89F8FF1C9D6B46D66FB2423C4F33BD22C427FA79318A6EB0B572",
            Convert.ToHexString(composite.GetHashAndReset()));
    }

    private static void CheckAirLayers(BaseEngine game, ArmorLoadout equipment, bool playerBanks)
    {
        // Compare each layer separately, including samples hidden by other parts.
        using var data = new MemoryStream();
        for (byte image = 95; image <= 98; ++image)
        {
            Assert.True(game.TryGetNativePlayerArmorLayers(new(OriginalGame.X2, false, image), equipment, out var layers));
            if (playerBanks)
            {
                Append(layers.Base, -32);
                Append(layers.Arms, -32);
                Append(layers.Legs, -32);
                Append(layers.Body, -32);
                Assert.True(game.TryGetNativePlayerArmorLayers(new(OriginalGame.X3, false, image),
                    equipment.With(ArmorParts.Arms, new(OriginalGame.X3)), out var mixed));
                Assert.Same(layers.Base.Texture, mixed.Base.Texture);
                Assert.Same(layers.Body.Texture, mixed.Body.Texture);
                Assert.NotSame(layers.Arms.Texture, mixed.Arms.Texture);
                continue;
            }
            Append(layers.Legs, -32);
            if (image is 95 or 96) Append(layers.Base, image == 95 ? 4 : 22);
        }
        Assert.Equal(playerBanks
            ? "547A3C9288CFE0CBEF82C3C8464AC4940F0E5D9FC1CCF298C780ECC9EBD79BEC"
            : "4A83FB68DD592A8CFC761274B2BB483D38123A6A309AEC3DAD11B740E67427D9",
            Convert.ToHexString(SHA256.HashData(data.ToArray())));

        void Append(SpriteSheet.Frame frame, int top)
        {
            var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(frame.Texture);
            int left = (frame.SourceBox.Left - frame.SourceBox.Origin.X).Floor();
            int first = (frame.SourceBox.Top - frame.SourceBox.Origin.Y).Floor();
            for (int y = top; y < 32; ++y)
            for (int x = -32; x < 32; ++x)
                data.WriteByte((uint)(x - left) < texture.Width && (uint)(y - first) < texture.Height
                    ? texture.Bytes[(y - first) * texture.Pitch + x - left] : (byte)0);
        }
    }
}
