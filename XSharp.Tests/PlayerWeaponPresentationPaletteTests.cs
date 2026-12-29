using System.Reflection;
using System.Text.Json;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // The portable equivalent of the ordinary SDL/DX9 color lookup. A missing
    // RGB becomes transparent. Use padded rows to catch accidental tight strides.
    private sealed class PlayerColorSheet : SpriteSheet
    {
        private readonly ITexture placeholder = Mock.Of<ITexture>(t => t.Width == 32 && t.Height == 32);

        public override Frame AddFrame(Box box, Box hitbox)
        {
            ITexture texture = placeholder;
            if (CurrentTexture is LevelReaderTests.MemoryTexture source)
            {
                var indexed = new LevelReaderTests.MemoryTexture((int)box.Width, (int)box.Height, Format.L8);
                var map = new Dictionary<int, byte>();
                for (int i = 0; i < CurrentPalette.Count; ++i)
                    map.TryAdd(CurrentPalette.GetColor(i).ToBgra(), (byte)i);
                for (int y = 0; y < indexed.Height; ++y)
                for (int x = 0; x < indexed.Width; ++x)
                {
                    int offset = ((int)box.Top + y) * source.Pitch + ((int)box.Left + x) * 4;
                    int bgra = BitConverter.ToInt32(source.Bytes, offset);
                    indexed.Bytes[y * indexed.Pitch + x] = map.GetValueOrDefault(bgra);
                }
                texture = indexed;
            }
            var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, texture, texture != placeholder);
            frames.Add(frame);
            return frame;
        }
    }

    [Fact]
    public void X2CommonArmorAtlasPreservesEveryStandingLayerIndexAndRestoresTheBusterRow()
    {
        string root = NativeLevelAnimationTests.Root;
        string capsules = Path.Combine(root, "XSharp.Assets.X2", "Capsules");
        using var atlas = File.OpenRead(Path.Combine(root, "XSharp", "Assets", "Sprites", "X", "X.png"));
        var source = RgbSheetReader.ReadRgba(atlas, 1420, 3294);
        using var native = File.OpenRead(Path.Combine(capsules, "CapsuleWaitX2.png"));
        var pixels = RgbSheetReader.ReadRgba(native, 280, 144);
        using var metadata = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(capsules, "CapsuleWaitX2.json")));
        var packet = metadata.RootElement;
        var carrier = packet.GetProperty("Palette").EnumerateArray()
            .Select(row => new Color(row[0].GetByte(), row[1].GetByte(), row[2].GetByte(), row[3].GetByte())).ToArray();
        using var programs = File.OpenRead(Path.Combine(capsules, "ArmorCapsulePalettesX2.json"));
        var buster = X2CapsulePalettes.Read(programs).Programs.Single(p => p.Resource == 0x100).Writes.Single();
        var textures = new List<LevelReaderTests.MemoryTexture>();
        Set("precachedPalettes", new List<Palette>());
        LevelReaderTests.PrepareMemoryGraphics(Mock.Get(engine), textures);
        try
        {
            var normal = engine.PrecachePalette("x1NormalPalette", Player.PALETTE);
            using var art = new LevelReaderTests.MemoryTexture(1420, 3294, Format.A8R8G8B8);
            for (int y = 0; y < art.Height; y++)
            {
                for (int x = 0; x < art.Width; x++)
                {
                    int offset = 4 * (y * art.Width + x);
                    (source[offset], source[offset + 2]) = (source[offset + 2], source[offset]);
                }
                Array.Copy(source, 4 * y * art.Width, art.Bytes, y * art.Pitch, 4 * art.Width);
            }
            var player = PrepareEquippedX3Arms("x2");
            var equipment = ArmorLoadout.FromParts(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs | ArmorParts.Body,
                OriginalGame.X2);
            using var armor = new PlayerColorSheet { CurrentPalette = normal, CurrentTexture = art };
            using var blue = new PlayerColorSheet { CurrentPalette = normal, CurrentTexture = art };
            // Same source and pivot as the first Stand cell in Player.AddPlayerSequences.
            var frame = blue.AddFrame(new Box(240, 47, 226, 29, 30, 34), Consts.HITBOX);
            frame.SourceBox = new Box(240, 47, 226, 29, 30, 34);
            engine.BuildPlayerArmorGraphics(blue, armor);
            var entries = MountPaletteProfiles(OriginalGame.X2);
            var weapon = SelectPackagedPalette(OriginalGame.X2, "Profiles/X2/speed-burner.json", entries);
            Assert.Equal(new Color(112, 32, 8, 255), weapon.GetColor(1));
            Assert.Equal(new Color(240, 240, 240, 255), weapon.GetColor(13));
            CheckDraw(equipment, [1, 2, 4, 3]);
            CheckDraw(equipment.With(ArmorParts.Helmet, null), [0, 2, 4, 3]);
            CheckDraw(ArmorLoadout.Empty, [0]);
            CheckDraw(equipment, [1, 2, 4, 3]);
            Assert.True(engine.TrySelectWeapon(null!));
            Assert.Equal(engine.NormalPlayerPalette, player.PaletteName);
            for (int i = 1; i < 16; i++)
            {
                var color = player.Palette.GetColor(i);
                Assert.Equal(buster.Colors[i], (color.R >> 3) | (color.G >> 3) << 5 | (color.B >> 3) << 10);
            }

            // The cockpit art already reserves a separate brown index.
            // The pilot's two whites must remain distinct on the Buster.
            using var cockpit = new PlayerColorSheet { CurrentPalette = normal };
            engine.BuildNativePlayerArmorGraphics(cockpit);
            CheckPilot(ArmorLoadout.Empty, 1);
            CheckPilot(equipment, 3);

            void CheckPilot(ArmorLoadout loadout, int parts)
            {
                engine.EquipArmor(loadout);
                var mock = Mock.Get(engine);
                mock.Invocations.Clear();
                player.RenderRideArmorPilot(null!, OriginalGame.X2, 1, (128, 120), Direction.RIGHT);
                var draws = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
                Assert.Equal(parts, draws.Length);
                foreach (var draw in draws)
                {
                    var palette = Assert.IsAssignableFrom<Palette>(draw.Arguments[1]);
                    Assert.Equal(Player.PALETTE[1], palette.GetColor(1));
                    Assert.Equal(Player.PALETTE[13], palette.GetColor(13));
                    if (parts > 1)
                        Assert.Equal(new Color(112, 32, 8, 255), palette.GetColor(16));
                }
            }

            void CheckDraw(ArmorLoadout loadout, int[] layers)
            {
                engine.EquipArmor(loadout);
                var mock = Mock.Get(engine);
                mock.Invocations.Clear();
                Assert.True(engine.RenderPlayerArmor(player.CurrentAnimation, null!, frame));
                var calls = mock.Invocations.Where(call => call.Method.Name == "RenderSprite").ToArray();
                Assert.Equal(layers.Length, calls.Length);
                for (int i = 0; i < layers.Length; ++i)
                {
                    Assert.Same(weapon, calls[i].Arguments[1]);
                    var actual = Assert.IsType<LevelReaderTests.MemoryTexture>(calls[i].Arguments[0]);
                    var layer = Enumerable.Range(0, armor.FrameCount).Select(armor.GetFrame)
                        .Single(candidate => candidate.Texture == actual);
                    Assert.Equal(frame.Hitbox, layer.Hitbox);
                    CheckPixels(layers[i], actual, layer.BoundingBox);
                }
            }

            void CheckPixels(int index, LevelReaderTests.MemoryTexture actual, Box crop)
            {
                int differences = 0;
                var expected = packet.GetProperty("Frames")[index];
                int dx = (int)crop.Left + expected.GetProperty("Origin")[0].GetInt32();
                int dy = (int)crop.Top + expected.GetProperty("Origin")[1].GetInt32();
                for (int y = 0; y < expected.GetProperty("Height").GetInt32(); y++)
                for (int x = 0; x < expected.GetProperty("Width").GetInt32(); x++)
                {
                    int offset = 4 * ((expected.GetProperty("Top").GetInt32() + y) * 280 +
                        expected.GetProperty("Left").GetInt32() + x);
                    int color = pixels[offset + 3] == 0 ? 0 : Array.IndexOf(carrier,
                        new Color(pixels[offset], pixels[offset + 1], pixels[offset + 2], pixels[offset + 3]));
                    int projected = x < dx || y < dy || x >= dx + actual.Width || y >= dy + actual.Height ?
                        0 : actual.Bytes[(y - dy) * actual.Pitch + x - dx];
                    if (projected != color) differences++;
                }
                Assert.Equal(0, differences);
            }
        }
        finally
        {
            foreach (var texture in textures) texture.Dispose();
        }
    }

    private Dictionary<string, string> MountPaletteProfiles(OriginalGame game)
    {
        var data = new Mock<Assembly>();
        data.Setup(a => a.GetName()).Returns(new AssemblyName("WeaponPaletteData"));
        string root = Path.Combine(NativeLevelAnimationTests.Root, "XSharp.Assets." + game);
        var entries = new Dictionary<string, string>();
        foreach (string folder in new[] { "Profiles", "Weapons" })
            foreach (string filename in Directory.EnumerateFiles(Path.Combine(root, folder), "*.json"))
            {
                string key = $"{folder}/{game}/{Path.GetFileName(filename)}";
                entries.Add(key, filename);
                data.Setup(a => a.GetManifestResourceStream(key)).Returns(() => File.OpenRead(filename));
            }
        data.Setup(a => a.GetManifestResourceNames()).Returns(entries.Keys.ToArray());
        engine.RegisterAssetAssembly(data.Object);
        return entries;
    }

    private Palette SelectPackagedPalette(OriginalGame game, string asset, Dictionary<string, string> entries)
    {
        var definition = engine.LoadSpecialWeaponAsset(asset);
        engine.RegisterSpecialWeapon(definition, new SpecialWeaponController(_ => false) { ChargedFire = _ => false });
        string name = $"{game} {definition.Name} Player";
        Assert.Equal(name, definition.PlayerPaletteName);
        byte[] raw;
        if (definition.Id == BaseEngine.BubbleSplashWeaponId)
        {
            using var source = GetType().Assembly.GetManifestResourceStream(BaseEngine.BubbleResource)!;
            BaseEngine.ReadWeaponPoses(source, 32);
            raw = new byte[32];
            source.ReadExactly(raw);
            engine.PrecachePalette(name, BaseEngine.BuildNativeWeaponPlayerPalette(raw, game));
        }
        else if (game is OriginalGame.X1 or OriginalGame.X2 && GetType().Assembly.GetManifestResourceStream(
            $"Weapons/{game}/{definition.Name.Replace(" ", "")}.bin") is { } program)
        {
            using (program)
            {
                int selection = definition.Id switch
                {
                    "homing_torpedo" => 2, "silk_shot" => 6, "fire_wave" => 8,
                    "storm_tornado" or "sonic_slicer" => 10, "electric_spark" => 12,
                    "magnet_mine" => 14, _ => throw new InvalidDataException(definition.Id)
                };
                raw = new NativeSpecialWeaponArt(program, game, selection).PlayerPalette;
            }
            engine.PrecachePalette(name, BaseEngine.BuildNativeWeaponPlayerPalette(raw, game));
        }
        else
        {
            var file = definition.PlayerPaletteAsset ?? $"Weapons/{game}/{definition.Name.Replace(" ", "")}{game}.json";
            string role = definition.PlayerPaletteAsset == null ? "Player" : definition.Id;
            engine.PrecacheNativeWeaponPlayerPalette(file, name, role);
            using var metadata = JsonDocument.Parse(File.ReadAllBytes(entries[file]));
            var row = metadata.RootElement.GetProperty("Source").GetProperty("Palettes").EnumerateArray()
                .Single(value => value.GetProperty("Role").GetString() == role);
            raw = Convert.FromHexString(row.GetProperty("Hex").GetString()!);
        }
        Assert.True(engine.TryUnlockWeapon(definition.Id));
        Assert.True(engine.TrySelectWeapon(definition.Id));
        Assert.Equal(name, engine.Player.PaletteName);
        var palette = engine.GetPaletteByName(name);
        Assert.NotNull(palette);
        Assert.Equal(Color.Transparent, palette.GetColor(0));
        for (int slot = 1; slot < 16; slot++)
        {
            int native = game == OriginalGame.X3 ? slot switch { 1 => 13, 13 => 1, _ => slot } : slot;
            int value = raw[2 * native] | raw[2 * native + 1] << 8;
            Assert.Equal(new Color((value & 31) * 8, (value >> 5 & 31) * 8, (value >> 10 & 31) * 8, 255),
                palette.GetColor(slot));
        }
        return palette;
    }

    [Theory]
    [InlineData(OriginalGame.X1, "x1-strict", 8)]
    [InlineData(OriginalGame.X2, "x2", 8)]
    [InlineData(OriginalGame.X3, "x3", 8)]
    public void PlayerWeaponPalettesReachAllArmorLayersAndReturnToBuster(OriginalGame game, string profile, int count)
    {
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var textures = new List<LevelReaderTests.MemoryTexture>();
        var mock = Mock.Get(engine);
        Set("precachedPalettes", new List<Palette>());
        LevelReaderTests.PrepareMemoryGraphics(mock, textures);
        try
        {
            var normal = engine.PrecachePalette("x1NormalPalette", Player.PALETTE);
            engine.PrecachePalette("chargeLevel1Palette", ChargingEffect.CHARGE_LEVEL_1_PALETTE);
            engine.PrecachePalette("chargeLevel2Palette", ChargingEffect.CHARGE_LEVEL_2_PALETTE);
            engine.PrecachePalette("chargeLevel4Palette", ChargingEffect.CHARGE_LEVEL_4_PALETTE);
            using var sheet = new Sheet();
            Player.AddPlayerSequences(sheet);
            var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
            sheets[0] = sheet;
            using var armor = new PlayerColorSheet();
            engine.BuildPlayerArmorGraphics(sheet, armor);
            var player = PrepareEquippedX3Arms(profile);
            engine.EquipArmor(ArmorLoadout.FromParts(
                ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs | ArmorParts.Body, game));
            player.ApplyConsolePhysics(engine.PlayerPhysics);
            var entries = MountPaletteProfiles(game);
            int tested = 0;
            foreach (var (asset, filename) in entries.Where(e => e.Key.StartsWith("Profiles/")))
            {
                using var doc = JsonDocument.Parse(File.ReadAllBytes(filename));
                if (doc.RootElement.GetProperty("kind").GetString() != "special-weapon") continue;
                var palette = SelectPackagedPalette(game, asset, entries);
                var definition = engine.SelectedSpecialWeapon!;
                string name = definition.PlayerPaletteName;
                Assert.Same(palette, player.Palette);
                player.Tick(Keys.NONE, true);
                Assert.Equal(name, player.PaletteName);
                Assert.Same(palette, player.Palette);
                mock.Invocations.Clear();
                Assert.True(engine.RenderPlayerArmor(player.CurrentAnimation, null!, sheet.GetFrameSequence("Stand")[0]));
                var calls = mock.Invocations.Where(call => call.Method.Name == "RenderSprite").ToList();
                Assert.Equal(4, calls.Count);
                Assert.All(calls, call => Assert.Same(palette, call.Arguments[1]));
                engine.EquipArmor(ArmorParts.Body, null);
                Assert.Same(palette, player.Palette);
                engine.EquipArmor(ArmorParts.Body, new(game));
                Assert.Same(palette, player.Palette);
                var colors = new HashSet<Palette>();
                for (int i = 0; i < 96; i++)
                {
                    player.Tick(Keys.SHOT, true);
                    colors.Add(player.Palette);
                }
                Assert.Contains(palette, colors);
                Assert.True(colors.Count > 1, definition.Id);
                Assert.All(colors, active => Assert.True(active == palette || active.Name.StartsWith("chargeLevel", StringComparison.Ordinal)));
                Assert.DoesNotContain(normal, colors);
                Assert.True(engine.TrySelectWeapon(null!));
                Assert.Same(normal, player.Palette);
                player.Tick(Keys.NONE, true);
                tested++;
            }
            Assert.Equal(count, tested);
        }
        finally
        {
            foreach (var texture in textures) texture.Dispose();
        }
    }
}
