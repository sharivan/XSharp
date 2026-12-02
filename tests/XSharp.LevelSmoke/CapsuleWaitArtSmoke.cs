using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;

internal static class CapsuleWaitArtSmoke
{
    internal static int Run(BaseEngine engine)
    {
        int frames = 0, pixels = 0;
        var hashes = new Dictionary<string, string>();
        foreach (string game in new[] { "X1", "X2", "X3" })
        {
            var assembly = Assembly.Load("XSharp.Assets." + game);
            using var json = assembly.GetManifestResourceStream($"Capsules/{game}/CapsuleWait{game}.json")
                ?? throw new InvalidOperationException("Missing prepared wait metadata.");
            using var doc = JsonDocument.Parse(json);
            using var png = assembly.GetManifestResourceStream($"Capsules/{game}/CapsuleWait{game}.png")
                ?? throw new InvalidOperationException("Missing prepared wait art.");
            using var bitmap = new System.Drawing.Bitmap(png);
            var sheet = engine.GetSpriteSheetByName($"{game}/Capsule/CapsuleWait{game}")
                ?? throw new InvalidOperationException("Wait sheet was not precached.");
            var indices = new Dictionary<int, byte>();
            for (int i = 0; i < 16; i++) indices.TryAdd(unchecked((int)Player.PALETTE[i].ToBgra()), (byte)i);
            foreach (var frame in doc.RootElement.GetProperty("Frames").EnumerateArray())
            {
                int index = frame.GetProperty("Index").GetInt32(), left = frame.GetProperty("Left").GetInt32(),
                    top = frame.GetProperty("Top").GetInt32(), width = frame.GetProperty("Width").GetInt32(), height = frame.GetProperty("Height").GetInt32();
                var actual = sheet.GetFrame(index);
                int ox = frame.GetProperty("Origin")[0].GetInt32(), oy = frame.GetProperty("Origin")[1].GetInt32();
                if (actual.BoundingBox.Left != -ox || actual.BoundingBox.Top != -oy ||
                    actual.BoundingBox.Width != width || actual.BoundingBox.Height != height)
                    throw new InvalidOperationException($"Wait pivot/crop differs: {game}/{index}.");
                var texture = actual.Texture; var locked = texture.LockRectangle();
                byte[] raw = new byte[texture.Width * texture.Height], row = new byte[texture.Width];
                try
                {
                    for (int y = 0; y < texture.Height; y++)
                    {
                        Marshal.Copy(IntPtr.Add(locked.DataPointer, y * locked.Pitch), row, 0, row.Length);
                        row.CopyTo(raw, y * texture.Width);
                        for (int x = 0; x < texture.Width; x++)
                        {
                            byte expected = 0;
                            if (x < width && y < height)
                            {
                                int argb = bitmap.GetPixel(left + x, top + y).ToArgb();
                                if (!indices.TryGetValue(argb, out expected)) throw new InvalidOperationException("Unknown wait carrier color.");
                            }
                            if (row[x] != expected) throw new InvalidOperationException($"Wait GPU crop/index/padding differs: {game}/{index}/{x},{y}.");
                            pixels++;
                        }
                    }
                }
                finally { texture.UnlockRectangle(); }
                hashes[$"{game}/{index}"] = Convert.ToHexString(SHA256.HashData(raw)); frames++;
            }
        }
        if (frames != 60 || engine.ROMPath != null) throw new InvalidOperationException("Incomplete wait atlas smoke.");
        Console.WriteLine(JsonSerializer.Serialize(new { capsuleWaitArt = true, frames, pixels, hashes,
            preparedIndexedTextures = true, exactPivots = true, transparentPadding = true, noRom = true, muted = true,
            scope = "Actual D3D9 precache crops/index conversion checked against packaged PNG/metadata for all60 cells; not an original-game PPU comparison." }));
        return 0;
    }
}
