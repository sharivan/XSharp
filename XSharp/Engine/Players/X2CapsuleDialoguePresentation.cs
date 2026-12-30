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
    internal const string FortressPrograms = "Objects/X2/FortressDialogue.bin";
    internal static bool HasProgram(BaseEngine engine, byte id) =>
        prepared.TryGetValue(engine, out var data) && data.Programs.ContainsKey(id);

    // $27:FEFC..FFE1. All three defeat programs use the same command
    // subset as the ordinary X2 window. Leave the capsule manifest intact.
    internal static void AddFortressMessages(Data data, Stream source)
    {
        Span<byte> bank = stackalloc byte[230];
        source.ReadExactly(bank);
        if (source.ReadByte() >= 0 || Convert.ToHexString(SHA256.HashData(bank)) !=
            "0F5B2E20814B66DC1D62C3B599B4CD6F212953464EF2A55D06069A5AFA584427")
            throw new InvalidDataException("Unexpected X2 fortress dialogue bank.");
        foreach (var (id, offset, length) in new[] { (0x38, 0, 64), (0x39, 64, 90), (0x3A, 154, 76) })
        {
            var program = bank.Slice(offset, length).ToArray();
            _ = new X3CapsuleDialogueTextControl(program);
            data.Programs.Add((byte)id, program);
        }
    }

    internal const string FinalPrograms = "Objects/X2/X2FinalDialogue.bin";

    // The final sequence requests $14 separately, then indexes the
    // two paths and the underground chamber in $31..37.
    internal static void AddFinalMessages(Data data, Stream source)
    {
        Span<byte> bank = stackalloc byte[2134];
        source.ReadExactly(bank);
        if (source.ReadByte() >= 0 || Convert.ToHexString(SHA256.HashData(bank)) !=
            "694E303412831618EF37B22FDD191C391FA41E1B2FD38ACC44EBC2ECEA7ED48A")
            throw new InvalidDataException("Unexpected X2 final dialogue bank.");
        ReadOnlySpan<int> lengths = [63, 262, 364, 266, 408, 133, 336, 302];
        for (int i = 0, offset = 0; i < lengths.Length; i++)
        {
            var program = bank.Slice(offset, lengths[i]).ToArray();
            _ = new X3CapsuleDialogueTextControl(program);
            data.Programs.Add((byte)(i == 0 ? 0x14 : 0x30 + i), program);
            offset += lengths[i];
        }
    }

    internal static bool IsHunterMessage(byte id) => id is >= 0x1A and <= 0x1F or >= 0x2D and <= 0x2F;

    internal static void AddHunterMessages(Data data)
    {
        using var source = typeof(X2CapsuleDialoguePresentation).Assembly.GetManifestResourceStream("Levels/X2/HunterMessages.bin");
        if (source == null) return;
        Span<byte> bank = stackalloc byte[613];
        source.ReadExactly(bank);
        if (source.ReadByte() >= 0 || Convert.ToHexString(SHA256.HashData(bank)) !=
            "49BB3B486A597D68E70107F1E9EF630E0679B59B255495590097E182A5DF05C2")
            throw new InvalidDataException("Invalid X2 Hunter dialogue bank.");
        for (int offset = 0; offset < bank.Length;)
        {
            byte id = bank[offset++], length = bank[offset++];
            var program = bank.Slice(offset, length).ToArray();
            _ = new X3CapsuleDialogueTextControl(program);
            data.Programs.Add(id, program);
            offset += length;
        }
    }

    private static Stream OpenRematchProgram() =>
        typeof(X2CapsuleDialoguePresentation).Assembly.GetManifestResourceStream("Levels/X2/RematchExit.bin");

    internal static bool HasRematchProgram
    {
        get
        {
            using var stream = OpenRematchProgram();
            return stream != null;
        }
    }

    internal static void AddRematchProgram(Data data)
    {
        using var source = OpenRematchProgram();
        if (source == null) return;
        byte[] program = new byte[244];
        source.ReadExactly(program);
        if (source.ReadByte() >= 0 || Convert.ToHexString(SHA256.HashData(program)) !=
            "BCBC757D193D0BB7FE3844100E4E4F70EDA8FBFABC505A243F0BA56DC70A278B")
            throw new InvalidDataException("Invalid X2 rematch dialogue.");
        _ = new X3CapsuleDialogueTextControl(program);
        data.Programs.Add(0x30, program);
    }

    internal static void Precache(BaseEngine engine)
    {
        static byte[] Bytes(BaseEngine engine, string path)
        { using var source = engine.OpenAssetForPrecache(path); using var buffer = new MemoryStream(); source.CopyTo(buffer); return buffer.ToArray(); }
        using var manifest = engine.OpenAssetForPrecache("Capsules/X2/ArmorCapsuleDialogueX2.json");
        var data = Read(manifest, Bytes(engine, "Capsules/X2/ArmorCapsuleFontX2.bin"), Bytes(engine, "Capsules/X2/ArmorCapsuleTextPaletteX2.bin"));
        AddHunterMessages(data);
        AddRematchProgram(data);
        if (engine.AssetExistsForPrecache(FinalPrograms))
        {
            using var messages = engine.OpenAssetForPrecache(FinalPrograms);
            AddFinalMessages(data, messages);
        }
        if (engine.AssetExistsForPrecache(FortressPrograms))
        {
            using var messages = engine.OpenAssetForPrecache(FortressPrograms);
            AddFortressMessages(data, messages);
        }
        var texture = engine.CreateEmptyTexture(256, 224, Format.A8R8G8B8);
        var sheet = engine.CreateSpriteSheet(Key, texture, disposeTexture: true, precache: false);
        sheet.AddFrameSquence("Dialogue").AddFrame(0, 0, 256, 224, 1, true, OriginPosition.LEFT_TOP);
        prepared.Remove(engine); prepared.Add(engine, data);
    }
}
