using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using Keys = XSharp.Engine.Keys;

internal static class ShotgunIceSmoke
{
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
            var locked = texture.LockRectangle();
            try
            {
                for (int y = 0; y < texture.Height; y++)
                for (int x = 0; x < texture.Width; x++)
                {
                    int color = Marshal.ReadByte(locked.DataPointer, y * locked.Pitch + x);
                    int expected = x < width && y < height ? bitmap.GetPixel(left + x, top + y).ToArgb() : 0;
                    if (colors[color] != expected)
                        throw new InvalidOperationException($"Shotgun Ice texture differs at {i}/{x},{y}.");
                }
            }
            finally { texture.UnlockRectangle(); }
        }
    }

    public static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.ShotgunIceWeaponId;
        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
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
        Require(shot.PaletteName == "X1 Shotgun Ice" && player.PaletteName == "X1 Shotgun Ice Player",
            $"Unexpected palettes {shot.PaletteName}, {player.PaletteName}.");
        var start = shot.Origin;
        Tick();
        Require(shot.Origin.X == start.X + 8 && engine.Entities.OfType<X1ShotgunIceEffect>().Any(),
            $"Initial movement or trail failed at {start} -> {shot.Origin}.");
        shot.Reflect();
        Tick();
        Require(Shots().Count(w => w.FragmentNumber > 0) == 5, "Expected five reflected pieces.");
        for (int i = 0; i < 130; i++) Tick();
        Require(Shots().Length == 0, "Fan leaked.");
        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        Tick();
        var sled = Shots().Single();
        Require(sled.Charged && engine.GetWeaponEnergy(id) == 6272, $"Sled or energy {engine.GetWeaponEnergy(id)}.");
        int wait = 0;
        while (sled.CollisionData != CollisionData.SOLID && wait++ < 100) Tick();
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
        Require(engine.Entities.OfType<X1ShotgunIceEffect>().Count(p => p.DebrisIndex >= 0) == 6, "Missing debris.");
        Console.WriteLine($"Shotgun Ice passed. Already unlocked {available}, landing {wait}, rider travel {player.Origin.X - x}.");
        return 0;
    }
}
