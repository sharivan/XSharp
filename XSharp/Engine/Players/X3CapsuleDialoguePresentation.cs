using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

internal static class X3CapsuleDialoguePresentation
{
    internal const string Key = "X3/Capsule/Dialogue";
    private static readonly ConditionalWeakTable<BaseEngine, Data> prepared = new();
    internal sealed record Data(Dictionary<byte, byte[]> Programs, byte[] Font, byte[] Palette);

    internal static Data Get(BaseEngine engine) => prepared.TryGetValue(engine, out var data) ? data :
        throw new InvalidOperationException("Precache the native X3 dialogue HUD before creating it.");

    internal static Data Read(Stream manifest, byte[] font, byte[] palette)
    {
        using var json = JsonDocument.Parse(manifest);
        var root = json.RootElement;
        var metadata = root.GetProperty("Font");
        if (root.GetProperty("Schema").GetInt32() != 1 || root.GetProperty("Game").GetString() != "X3" ||
            metadata.GetProperty("BitsPerPixel").GetInt32() != 2 || metadata.GetProperty("TileCount").GetInt32() != 144 ||
            metadata.GetProperty("HardwareLayer").GetString() != "BG3" || metadata.GetProperty("VramWordAddress").GetInt32() != 0 ||
            metadata.GetProperty("FontAsset").GetString() != "Capsules/X3/ArmorCapsuleFontX3.bin" ||
            metadata.GetProperty("PaletteAsset").GetString() != "Capsules/X3/ArmorCapsuleTextPaletteX3.bin" ||
            metadata.GetProperty("FontSha256").GetString() != Convert.ToHexString(SHA256.HashData(font)) ||
            metadata.GetProperty("PaletteSha256").GetString() != Convert.ToHexString(SHA256.HashData(palette)))
            throw new InvalidDataException("Invalid native X3 text asset identity.");
        _ = new X3CapsuleDialogueCanvas(font, palette);
        var programs = new Dictionary<byte, byte[]>();
        foreach (var message in root.GetProperty("Messages").EnumerateArray())
        {
            byte id = message.GetProperty("Id").GetByte();
            byte[] bytes = Convert.FromHexString(message.GetProperty("Program").GetString());
            var control = new X3CapsuleDialogueTextControl(bytes);
            if (control.Snapshot.ProgramSha256 != message.GetProperty("Sha256").GetString() || !programs.TryAdd(id, bytes))
                throw new InvalidDataException("Invalid or duplicate X3 text program.");
        }
        foreach (var message in X3CapsuleHologramData.Messages)
            if (!programs.ContainsKey(message.First) || message.Followup != 0 && !programs.ContainsKey(message.Followup))
                throw new InvalidDataException("Missing X3 capsule message.");
        foreach (byte message in X3CapsuleHologramData.RefusalMessages)
            if (!programs.ContainsKey(message)) throw new InvalidDataException("Missing X3 refusal message.");
        return new(programs, font, palette);
    }

    internal static void Precache(BaseEngine engine)
    {
        static byte[] ReadBytes(BaseEngine engine, string path)
        {
            using var source = engine.OpenAssetForPrecache(path); using var copy = new MemoryStream();
            source.CopyTo(copy); return copy.ToArray();
        }
        using var manifest = engine.OpenAssetForPrecache("Capsules/X3/ArmorCapsuleDialogueX3.json");
        var data = Read(manifest, ReadBytes(engine, "Capsules/X3/ArmorCapsuleFontX3.bin"),
            ReadBytes(engine, "Capsules/X3/ArmorCapsuleTextPaletteX3.bin"));
        var texture = engine.CreateEmptyTexture(256, 224, Format.A8R8G8B8);
        // Keep a mutable prepared texture. A precached cropped frame would use
        // another texture and leave subsequent glyph uploads on the wrong surface.
        var sheet = engine.CreateSpriteSheet(Key, texture, disposeTexture: true, precache: false);
        sheet.AddFrameSquence("Dialogue").AddFrame(0, 0, 256, 224, 1, true, OriginPosition.LEFT_TOP);
        prepared.Remove(engine); prepared.Add(engine, data);
    }
}
