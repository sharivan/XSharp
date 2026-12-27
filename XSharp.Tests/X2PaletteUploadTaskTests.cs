using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PaletteUploadTaskTests
{
    [Fact]
    public void AdmissionAndAdvanceHaveDifferentPauseAndBudgetRules()
    {
        byte[] bank05 = new byte[0x8000], bank06 = new byte[0x8000];
        bank05[1] = 0x81;
        byte[] script = [0x50, 4, 2, 0, 0x80, 1, 8, 0x80, 0, 0xF9, 0xFF];
        script.CopyTo(bank05, 0x100);
        byte[] gate = [100, 0, 200, 0, 50, 0, 100, 0];
        gate.CopyTo(bank06, 0x6E5B);

        var queue = new X2GraphicsTransferQueue();
        var actor = new X2PaletteUploadTask(0);
        X2PaletteUploadWork Visit(ushort x = 100, ushort y = 50, byte stage = 8, byte health = 1, bool paused = false) =>
            actor.Visit(queue, bank05, bank06, stage, x, y, health, paused);

        Assert.False(Visit(99).Posted);
        Assert.False(Visit(200).Posted);
        Assert.False(Visit(y: 49).Posted);
        Assert.False(Visit(y: 100).Posted);
        Assert.False(Visit(health: 128).Posted);
        Assert.False(queue.PalettePending);
        queue.Append([new(128, 0, 0, 32)]);
        Assert.True(Visit(199, 99, paused: true).Posted);
        Assert.True(queue.PalettePending);
        Assert.Equal(0x8102, actor.Instruction);
        Assert.Equal(2, actor.Remaining);
        Assert.Equal(0x50, actor.DestinationOffset);
        Assert.Equal(4, actor.ColorCount);

        Assert.False(Visit().Posted); // Stage 8 tests $1F38 after initialization.
        Assert.False(Visit(stage: 2, paused: true).Posted);
        Assert.Equal(2, actor.Remaining);
        queue = new X2GraphicsTransferQueue();
        Assert.Equal(new X2PaletteUploadWork(1088), Visit(stage: 2));
        Assert.False(Visit(x: 200).Posted);
        Assert.Equal(1, actor.Remaining);
        Assert.True(Visit().Posted);
        Assert.Equal(0x8105, actor.Instruction);
        var loop = Visit();
        Assert.True(loop.Posted);
        Assert.Equal(0x8102, actor.Instruction);
        Assert.Equal(2, actor.Remaining);
    }

    [SourceFact]
    public void ThreeImportedActorsReproduceEveryTimerAndAllNormalNmiPaletteRequests()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        using var scene = File.OpenRead(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")!);
        Assert.Equal("3DFE1ABA99C90586329A32C0422C949CD2B7FD7D45F0442892B4042B6F0936A8",
            Convert.ToHexString(SHA256.HashData(scene)));
        scene.Position = 0;
        byte[] memory = new byte[X2SceneMemory.BytesPerFrame];
        ushort Read(int address) => BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(address));
        scene.ReadExactly(memory);
        byte selector = memory[0x1F1A];
        var actors = X2SceneMemory.Decode(memory).Objects.Where(actor =>
            actor.Address >= 0x1818 && actor.Address < 0x1D18 && memory[actor.Address + 10] == 0x33)
            .ToDictionary(actor => actor.Address, actor => new X2PaletteUploadTask(memory[actor.Address + 11],
                Read(actor.Address + 0x14), memory[actor.Address + 0x13]));
        Assert.Equal(3, actors.Count);
        string dir = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        var completed = File.ReadLines(Path.Combine(dir, "object-graphics-load-gap.csv")).Skip(1)
            .Select(line => line.Split(',')).Where(row => row[0] == "end").Select(row => int.Parse(row[1])).ToHashSet();
        var pending = new HashSet<int>();
        int visits = 0, animated = 0, streamed = 0;

        // Admitted player callbacks delimit the isolated workload. No timer,
        // animation pointer or upload flag is restored after the initial image.
        foreach (string line in File.ReadLines(Path.Combine(dir, "player-graphics-transfers-gap.csv")).Skip(1))
        {
            int index = int.Parse(line.Split(',')[0]);
            scene.Position = index * X2SceneMemory.BytesPerFrame;
            scene.ReadExactly(memory);
            var queue = new X2GraphicsTransferQueue();
            foreach (var (slot, actor) in actors)
            {
                var work = actor.Visit(queue, rom.AsSpan(5 * 0x8000, 0x8000), rom.AsSpan(6 * 0x8000, 0x8000),
                    memory[0x1FAD], Read(0x9DD), Read(0x9E0), memory[0x9FF], memory[0x1F2C] != 0);
                Assert.Equal(memory[slot + 0x13], actor.Remaining);
                Assert.Equal(Read(slot + 0x14), actor.Instruction);
                if (work.Posted) animated++;
                visits++;
            }
            // The other two producers are independent inputs in this test.
            if (completed.Contains(index))
                queue.RequestPalette();
            if (selector != memory[0x1F1A])
            {
                selector = memory[0x1F1A];
                queue.RequestPalette();
                streamed++;
            }
            Assert.Equal(memory[0xA1] != 0, queue.PalettePending);
            if (queue.PalettePending)
                pending.Add(index + 1);
        }

        using var cases = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "x2-nmi-work-gap.json")));
        foreach (var row in cases.RootElement.EnumerateArray())
            Assert.Equal(row.GetProperty("palette_pending").GetBoolean(), pending.Contains(row.GetProperty("frame").GetInt32()));
        Assert.Equal((12555, 523, 12, 6, 541, 52),
            (visits, animated, completed.Count, streamed, pending.Count, cases.RootElement.GetArrayLength()));
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")) ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")))
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_X2_GAP_SCENE for native palette comparisons.";
        }
    }
}
