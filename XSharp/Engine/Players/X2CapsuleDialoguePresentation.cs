using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

internal static class X2CapsuleDialoguePresentation
{
    internal const string Key = "X2/Capsule/Dialogue";
    private static readonly ConditionalWeakTable<BaseEngine, Data> prepared = new();
    internal sealed record Data(Dictionary<byte, byte[]> Programs, byte[] Font, byte[] Palette);
    internal static Data Get(BaseEngine engine) => prepared.TryGetValue(engine, out var value) ? value :
        throw new InvalidOperationException("Precache the X2 capsule dialogue before creating it.");
    internal static Data Read(Stream manifest, byte[] font, byte[] palette)
    {
        using var json = JsonDocument.Parse(manifest); var root = json.RootElement; var metadata = root.GetProperty("Font");
        if (root.GetProperty("Schema").GetInt32() != 1 || root.GetProperty("Game").GetString() != "X2" ||
            metadata.GetProperty("BitsPerPixel").GetInt32() != 2 || metadata.GetProperty("TileCount").GetInt32() != 144 ||
            metadata.GetProperty("HardwareLayer").GetString() != "BG3" || metadata.GetProperty("VramWordAddress").GetInt32() != 0 ||
            metadata.GetProperty("FontAsset").GetString() != "Capsules/X2/ArmorCapsuleFontX2.bin" ||
            metadata.GetProperty("PaletteAsset").GetString() != "Capsules/X2/ArmorCapsuleTextPaletteX2.bin" ||
            metadata.GetProperty("FontSha256").GetString() != Convert.ToHexString(SHA256.HashData(font)) ||
            metadata.GetProperty("PaletteSha256").GetString() != Convert.ToHexString(SHA256.HashData(palette)))
            throw new InvalidDataException("Invalid native X2 dialogue asset identity.");
        _ = new X3CapsuleDialogueCanvas(font, palette);
        var programs = new Dictionary<byte, byte[]>();
        foreach (var message in root.GetProperty("Messages").EnumerateArray())
        {
            byte id = message.GetProperty("Id").GetByte(); byte[] program = Convert.FromHexString(message.GetProperty("Program").GetString());
            var control = new X3CapsuleDialogueTextControl(program);
            if (message.GetProperty("Sha256").GetString() != control.Snapshot.ProgramSha256 || !programs.TryAdd(id, program))
                throw new InvalidDataException("Invalid or duplicate X2 capsule text program.");
        }
        foreach (int stage in new[] { 1, 6, 7, 8, 11 })
            if (!programs.ContainsKey(X2CapsuleHologramData.Message(stage))) throw new InvalidDataException("Missing X2 capsule message.");
        return new(programs, font, palette);
    }
    internal static void Precache(BaseEngine engine)
    {
        static byte[] Bytes(BaseEngine engine, string path)
        { using var source = engine.OpenAssetForPrecache(path); using var buffer = new MemoryStream(); source.CopyTo(buffer); return buffer.ToArray(); }
        using var manifest = engine.OpenAssetForPrecache("Capsules/X2/ArmorCapsuleDialogueX2.json");
        var data = Read(manifest, Bytes(engine, "Capsules/X2/ArmorCapsuleFontX2.bin"), Bytes(engine, "Capsules/X2/ArmorCapsuleTextPaletteX2.bin"));
        var texture = engine.CreateEmptyTexture(256, 224, Format.A8R8G8B8);
        var sheet = engine.CreateSpriteSheet(Key, texture, disposeTexture: true, precache: false);
        sheet.AddFrameSquence("Dialogue").AddFrame(0, 0, 256, 224, 1, true, OriginPosition.LEFT_TOP);
        prepared.Remove(engine); prepared.Add(engine, data);
    }
}
