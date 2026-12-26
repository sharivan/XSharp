using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using Keys = XSharp.Engine.Keys;

internal static class ShotgunIceSmoke
{
    // X1 USA sheet $44. Hash one palette index per pixel in OAM order,
    // left to right, top to bottom, without texture padding. The first
    // four tiles at $AE:FA00 belong to the HUD, outside the shot rows.
    private static readonly string[] ShotFrameHashes =
    [
        "4CA08E82F5C2BD622AB745120DD0430D9BEBAB0C7EA23C2403615980803E538D",
        "A19CF42665E829116A5C220D6AB5B0FC76E52860EA454B07DBE0806EA2500EFF",
        "4C452325779BD851B439CF3476505C7BFA6656289B87EE1D352D37A90F9244F7",
        "F4F3D0D40307C4FB2C1E239B270ED6270570830FFA768E88E3B29456B5ECF185",
        "80F7DE4EEF2DD8D6CF20250844DC3C898C5AE004A6DC7E2E37223422DF43D6E2",
        "3C986ED278A617ED7F442738F0A5C41335D5C8CDEE3771951642ACD584F82578",
        "AC233F15840A254612A2E80CE20325B456963591D163C9EB42E6E0C6F7DBD352",
        "2A40D62DBD9D899A34E70DD8D5BBC1C15E9FE6E3E2EB7996345E018CB8F74588"
    ];

    private static void CheckAtlas(BaseEngine engine)
    {
        var sheet = engine.GetSpriteSheetByName("X1 Shotgun Ice")
            ?? throw new InvalidOperationException("Missing precached Shotgun Ice sheet.");
        var package = Assembly.Load("XSharp.Assets.X1");
        using var json = package.GetManifestResourceStream("Weapons/X1/ShotgunIceX1.json")!;
        using var doc = JsonDocument.Parse(json);
        using var png = package.GetManifestResourceStream("Weapons/X1/ShotgunIceX1.png")!;
        using var bitmap = new System.Drawing.Bitmap(png);
        var colors = doc.RootElement.GetProperty("Palette").EnumerateArray().Select(c =>
            System.Drawing.Color.FromArgb(c[3].GetInt32(), c[0].GetInt32(), c[1].GetInt32(), c[2].GetInt32()).ToArgb()).ToArray();
        colors[0] = 0;
        var palette = engine.GetPaletteByName("X1 Shotgun Ice");
        for (int i = 0; i < colors.Length; i++)
            if (i == 0 ? palette.GetColor(i).A != 0 : palette.GetColor(i).ToBgra() != colors[i])
                throw new InvalidOperationException($"Shotgun Ice palette index {i} differs from X1.");
        for (int i = 0; i < 20; i++)
        {
            var frame = doc.RootElement.GetProperty("Frames")[i];
            var actual = sheet.GetFrame(i);
            int width = frame.GetProperty("Width").GetInt32(), height = frame.GetProperty("Height").GetInt32();
            int left = frame.GetProperty("Left").GetInt32(), top = frame.GetProperty("Top").GetInt32();
            if (actual.BoundingBox.Left != -frame.GetProperty("Origin")[0].GetInt32() ||
                actual.BoundingBox.Top != -frame.GetProperty("Origin")[1].GetInt32() ||
                actual.BoundingBox.Width != width || actual.BoundingBox.Height != height)
                throw new InvalidOperationException($"Shotgun Ice pivot or crop differs at frame {i}.");
            var texture = actual.Texture;
            var indices = i < ShotFrameHashes.Length ? new byte[width * height] : null;
            var locked = texture.LockRectangle();
            try
            {
                for (int y = 0; y < texture.Height; y++)
                for (int x = 0; x < texture.Width; x++)
                {
                    byte color = Marshal.ReadByte(locked.DataPointer, y * locked.Pitch + x);
                    if (indices != null && x < width && y < height)
                    {
                        indices[y * width + x] = color;
                        continue;
                    }
                    int expected = x < width && y < height ? bitmap.GetPixel(left + x, top + y).ToArgb() : 0;
                    if (colors[color] != expected)
                        throw new InvalidOperationException($"Shotgun Ice texture differs at {i}/{x},{y}.");
                }
            }
            finally { texture.UnlockRectangle(); }
            if (indices != null && Convert.ToHexString(SHA256.HashData(indices)) != ShotFrameHashes[i])
                throw new InvalidOperationException($"Shotgun Ice sheet $44 image {i} differs from the projectile tiles.");
        }
    }

    // Ordered visible (x, y, R, G, B) from X1 USA OAM, relative to the actor.
    // $44 uses +2 tiles. $95 uses +8 and a different DMA stream per image.
    private static readonly string[] RightImages =
    [
        "9E1F671FDF8DEA3D730CD564569739FB92AA210A38C71EFBD8643135991AC774",
        "F55506A5A69DF7EF99F40A0A0A7069FB9675DC0C57F7A7645E2EF70DBADEE537",
        "1EFDEDD2516C76C849D076AD59769B27A18672ED192B1567B86827602EA209F5",
        "59580C83CDC44254B83CC586AB9CE57F74D5F12897AA599052F7BC041C6C307F",
        "A3E91FFD4C1E442C2EEA273FED0AAFB3830BA1E3DD67CD2AB53CA4F64E3E506A",
        "D1D06EFC5AAD103B9CFF01548544D1E540D500BB7011D93C36119AFB34F9DC91",
        "085962D065D49177707F2A0CF94A92E1A300F2434771C064E610299ED0671EB6",
        "DF31F72808BD7D92FBBF8907F852BA8CF6FFFD23B143B76E0A43772AB70C81E4",
        "CD88F8127F7280DC42718A179D90BE6959D5C88A0F6056D20D12497D684E571A",
        "6D56093B03D8FF8CF5F00C9FE62858E15CBC32B2BA1E46569A9E2A0B5225153B",
        "08593EF35736115283D7BF5DDC4B566D158555B911861B33859F5B2EE01A1C75",
        "A7A1FAEAE9A0400A876BDC2B1E8D971326C8CB8920536941F200CDB001572227",
        "003BDC4500270C0C8AA149C31AB7472A26E674EFB4D68B0985566885D193E881",
        "335D479FF62539E4FE55118AA14FF1612420F86A4FDCA996714257C053D9B5D3",
        "36CDD4A7CD307F9B56D1238943792513BCA35E73DF1643D9C32C911AFDB007C8",
        "C9F1DB08D5FB97D422C89C995E7966DB56F63168ED32AEC088D38B6CCE707EEB",
        "3EFEA738660102B986D10D2A7C7624B857BE2C27AEFF9F48ED2B6A880BC21325",
        "17938D39FAB4A8D92984458E8D3609F081E56F4370241C8ED4799E6A5A4D58C7",
        "D1D06EFC5AAD103B9CFF01548544D1E540D500BB7011D93C36119AFB34F9DC91",
        "035D2F9CD1F3F2C659A96D35D31A89575B99676B3E5910DFD8B57C85C286BE6E",
    ];

    public static int Run(BaseEngine engine, Action<Keys> input, Action<XSharp.Engine.Entities.Sprite, string> checkProjectile)
    {
        const string id = BaseEngine.ShotgunIceWeaponId;
        var checkedImages = new HashSet<(int Frame, Direction Side)>();
        void CheckImage(XSharp.Engine.Entities.Sprite actor)
        {
            int frame = actor.CurrentAnimation.CurrentFrame;
            if (!checkedImages.Add((frame, actor.Direction))) return;
            string signature = (actor.Direction, frame) switch
            {
                (Direction.RIGHT, _) => RightImages[frame],
                (Direction.LEFT, 5) => "7236993E715D32D74DC2E5D2DF56DFAF69EEF9F2B22A3F3E64FFFDFC720AE921",
                (Direction.LEFT, 7) => "1EC71E9AEBFEDBE86A7CBEA0C33F487BBA21D650A86DE192CF210FB4A91F4887",
                _ => throw new InvalidOperationException($"Unexpected direction for image {frame}.")
            };
            checkProjectile(actor, signature);
        }
        X1ShotgunIceWeapon? ride = null;
        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
            if (ride is { Visible: true, Alive: true, MarkedToRemove: false })
                CheckImage(ride);
        }
        X1ShotgunIceWeapon[] Shots() => engine.Entities.OfType<X1ShotgunIceWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).ToArray();

        CheckAtlas(engine);
        var player = engine.Player;
        engine.PlayerGodMode = true;
        Require(engine.LevelAssetsPrecached && player.Landed, "Expected grounded startup.");
        bool available = engine.UnlockedSpecialWeapons.Any(weapon => weapon.Id == id);
        if (!available) Require(engine.TryUnlockWeapon(id), "Cannot unlock Shotgun Ice.");
        Require(engine.TrySelectWeapon(id), "Cannot select Shotgun Ice.");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        Tick(Keys.RIGHT);
        Tick();
        Tick(Keys.SHOT);
        var shot = Shots().Single();
        Require(!shot.Charged && engine.GetWeaponEnergy(id) == 6912, "Ordinary admission.");
        Require(shot.Visible && shot.CurrentAnimation?.CurrentFrame == 0 && shot.Direction == Direction.RIGHT,
            "Ordinary shot did not present image 0 facing right.");
        Require(shot.PaletteName == "X1 Shotgun Ice" && player.PaletteName == "X1 Shotgun Ice Player",
            $"Unexpected palettes {shot.PaletteName}, {player.PaletteName}.");
        var start = shot.Origin;
        CheckImage(shot);
        Tick();
        var trail = engine.Entities.OfType<X1ShotgunIceEffect>().Single(p => p.DebrisIndex < 0);
        Require(shot.Origin.X == start.X + 8 && trail.CurrentAnimation?.CurrentFrame == 1 &&
            trail.Direction == shot.Direction && trail.PaletteName == shot.PaletteName,
            $"Initial movement or trail failed at {start} -> {shot.Origin}.");
        CheckImage(trail);
        shot.Reflect();
        Tick();
        var fan = Shots().Where(w => w.FragmentNumber > 0).ToArray();
        Require(fan.Length == 5 && fan.All(w => w.CurrentAnimation?.CurrentFrame == 6 &&
            w.Velocity.X < 0 && w.Direction == player.Direction && w.PaletteName == "X1 Shotgun Ice"),
            "The five reflected shots must use image 6 and retain the player's facing at spawn.");
        CheckImage(fan[0]);
        for (int i = 1; i <= 130; i++)
        {
            if (i < 30)
            {
                Require(trail.CurrentAnimation?.CurrentFrame == 1 + i / 4 % 4, $"Wrong trail frame at age {i}.");
                CheckImage(trail);
            }
            Tick();
        }
        Require(Shots().Length == 0, "Fan leaked.");
        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        Tick();
        var sled = Shots().Single();
        ride = sled;
        CheckImage(sled);
        Require(sled.Charged && engine.GetWeaponEnergy(id) == 6272, $"Sled or energy {engine.GetWeaponEnergy(id)}.");
        int wait = 0;
        while (sled.CollisionData != CollisionData.SOLID && wait < 100)
        {
            int image = wait < 18 ? 8 : wait < 26 ? 9 : wait < 34 ? 10 : wait < 42 ? 11 : wait < 50 ? 12 : 13;
            Require(sled.CurrentAnimation?.CurrentFrame == image, $"Wrong sled formation frame at age {wait}.");
            Tick();
            wait++;
        }
        Require(wait >= 50 && wait < 100, $"Sled failed to land at {sled.Origin} after {wait}.");
        for (int i = 0; i < 10; i++) Tick(Keys.JUMP);
        for (int i = 0; i < 10; i++) Tick(Keys.RIGHT);
        for (int i = 0; i < 30 && !player.Landed; i++) Tick();
        Require(player.Landed && (player.Hitbox.Bottom - sled.Hitbox.Top).Abs <= 1,
            $"Mount failed at {player.Origin}, bottom {player.Hitbox.Bottom} on {sled.Origin}, top {sled.Hitbox.Top}.");
        var x = player.Origin.X;
        var sx = sled.Origin.X.Floor();
        for (int i = 0; i < 22; i++) Tick();
        Require(player.Landed && player.Origin.X > x && player.Origin.X - x == sled.Origin.X.Floor() - sx,
            $"Carry failed from {x} to {player.Origin}, sled {sx} to {sled.Origin}.");
        for (int i = 0; i < 6; i++) Tick(Keys.JUMP);
        Require(!player.Landed && player.Velocity.Y < 0, "Jump failed.");
        sled.Reflect();
        Tick();
        var debris = engine.Entities.OfType<X1ShotgunIceEffect>().Where(p => p.DebrisIndex >= 0).ToArray();
        Require(debris.Length == 6 && debris.All(p => p.CurrentAnimation?.CurrentFrame == (p.DebrisIndex < 4 ? 5 : 7)
            && (p.Direction == sled.Direction) == (p.DebrisIndex % 2 == 0)), "Incorrect sled debris frames or facing.");
        foreach (var fragment in debris) CheckImage(fragment);
        Require(Enumerable.Range(0, 14).All(i => checkedImages.Contains((i, Direction.RIGHT))) &&
            checkedImages.Contains((5, Direction.LEFT)) && checkedImages.Contains((7, Direction.LEFT)),
            "Missed a required projectile, trail, debris or sled image.");
        Console.WriteLine($"Shotgun Ice passed. Already unlocked {available}, landing {wait}, rider travel {player.Origin.X - x}, rendered {checkedImages.Count} images.");
        return 0;
    }
}
