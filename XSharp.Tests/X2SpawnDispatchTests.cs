using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SpawnDispatchTests
{
    private const ushort Inventory = 0x552;
    private const byte Equipment = 0x6B;

    [Theory]
    [InlineData(0, 16152, 0)]
    [InlineData(1, 16192, 0)]
    [InlineData(2, 16380, 1)]
    [InlineData(4, 16380, 2)]
    [InlineData(8, 16380, 4)]
    [InlineData(7, 16648, 3)]
    [InlineData(10, 16608, 5)]
    [InlineData(12, 16608, 6)]
    [InlineData(15, 16876, 7)]
    [InlineData(0x6B, 16648, 5)]
    [InlineData(0xEB, 16648, 5)]
    public void TheInitialArmorWriteCostsOnlyTheInstalledFollowers(byte equipment, int expected, byte mask)
    {
        var step = X2SpawnDispatch.Measure(default, Inventory, Bank(), equipment);
        Assert.Equal(expected, step.IntrinsicMasterCycles);
        Assert.Equal(mask, step.ArmorSlots);
        Assert.Equal(740, step.SwitchCycles);
    }

    [Theory]
    [InlineData(0x4000, 0, 0, 0, 0, 740, 16648, 2, 9, 0)]
    [InlineData(0x4120, 0, 0, 0, 20, 20782, 36690, 4, 41, 2)]
    [InlineData(0x4120, 0x20, 0, 0, 0, 740, 16648, 2, 9, 0)]
    [InlineData(0x4020, 0, 0, 0, 20, 20782, 36690, 4, 41, 2)]
    [InlineData(0x4130, 0, 0, 0, 0, 11404, 27312, 2, 9, 1)]
    [InlineData(0x4120, 0, 1, 0, 0, 178, 16086, 2, 9, 0)]
    [InlineData(0x4120, 0, 0, 2, 20, 14734, 30642, 4, 41, 1)]
    public void SwitchingAtSpawnReadsThePriorMappedWord(ushort pad, ushort mapped, byte cooldown, byte stock,
        int selected, int selectorWork, int playerWork, int count, int units, int palette)
    {
        var input = X2NormalPlayerAdmission.Decode(pad, mapped, 0x6EAE, [64, 128, 32, 8, 4, 1]);
        Assert.Equal(0x4CFA, input.Seed);
        var step = X2SpawnDispatch.Measure(input, Inventory, Bank(), Equipment, cooldown, stock);
        Assert.Equal(selected, step.Weapon);
        Assert.Equal(selectorWork, step.SwitchCycles);
        Assert.Equal(playerWork, step.IntrinsicMasterCycles);
        Assert.Equal(count, step.Queue.Transfers.Length);
        Assert.Equal(units, step.Queue.UsedUnits);
        Assert.Equal(palette, step.Queue.PlayerPaletteRequests);
        Assert.Equal((byte)0x3C, step.Animation.FrameFlags);
        Assert.Equal((ushort)0xA49E, step.Animation.ScriptAddress);
        Assert.Equal(0xFF, step.Animation.Remaining);
        Assert.Equal(224, step.Queue.Transfers[^2].ByteCount);
        Assert.Equal(64, step.Queue.Transfers[^1].ByteCount);
    }

    [Theory]
    [InlineData(0, 13906, 14158, 11164)]
    [InlineData(2, 23100, 25432, 11164)]
    [InlineData(4, 21078, 22910, 11394)]
    [InlineData(6, 21312, 22644, 11210)]
    [InlineData(8, 21546, 22378, 11164)]
    [InlineData(10, 21780, 22112, 11164)]
    [InlineData(12, 22014, 21846, 11210)]
    [InlineData(14, 24552, 23884, 11164)]
    [InlineData(16, 23610, 22442, 11164)]
    [InlineData(18, 24972, 23304, 11164)]
    [InlineData(20, 22950, 20782, 11164)]
    public void BothDirectionsReachTheOnlyAvailableWeaponOrTheBuster(int offset, int next, int prior, int tail)
    {
        foreach (ushort pad in new ushort[] { 0x4110, 0x4120 })
        {
            var input = X2NormalPlayerAdmission.Decode(pad, 0, 0x6EAE, [64, 128, 32, 8, 4, 1]);
            var step = X2SpawnDispatch.Measure(input, (ushort)(1 << (offset / 2)), Bank(), Equipment);
            var runtime = X2SpawnDispatch.Measure(input, (ushort)(1 << (offset / 2)), [], Equipment);
            Assert.Equal(step.IntrinsicMasterCycles, runtime.IntrinsicMasterCycles);
            Assert.Equal(step.Weapon, runtime.Weapon);
            Assert.Equal(step.Queue.UsedUnits, runtime.Queue.UsedUnits);
            Assert.Equal(offset, step.Weapon);
            Assert.Equal(pad == 0x4110 ? next : prior, step.SwitchCycles);
            Assert.Equal(4744 + step.SwitchCycles + tail, step.IntrinsicMasterCycles);
            Assert.Equal(offset == 0 ? 9 : 41, step.Queue.UsedUnits);
        }
    }

    private sealed class X2UploadListsAttribute : FactAttribute
    {
        public X2UploadListsAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Requires the X2 USA image.";
        }
    }

    [X2UploadLists]
    public void ResidentUploadListsChargeTheSameBudgetRegardlessOfPayloadSize()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        ReadOnlySpan<byte> rom = image.AsSpan(image.Length % 0x8000);
        Assert.Equal("F3246755F608A1E1DC9C848B61DA3B824C7853B29B3BE40DF6FC7F2793A887ED",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(rom)));
        int[] payload = [0, 800, 128, 128, 128, 128, 128, 704, 320, 1024, 448];
        foreach (ushort pad in new ushort[] { 0x4110, 0x4120 })
        {
            var input = X2NormalPlayerAdmission.Decode(pad, 0, 0x6EAE, [64, 128, 32, 8, 4, 1]);
            for (int i = 0; i < payload.Length; i++)
            {
                var mask = (ushort)(1 << i);
                var actual = X2SpawnDispatch.Measure(input, mask, rom.Slice(0x30000, 0x8000), Equipment);
                var control = X2SpawnDispatch.Measure(input, mask, Bank(), Equipment);
                var runtime = X2SpawnDispatch.Measure(input, mask, [], Equipment);
                Assert.Equal(actual.IntrinsicMasterCycles, runtime.IntrinsicMasterCycles);
                Assert.Equal(actual.Queue.Transfers.ToArray(), runtime.Queue.Transfers.ToArray());
                Assert.Equal(actual.Queue.PlayerPaletteRequests, runtime.Queue.PlayerPaletteRequests);
                Assert.Equal(control.SwitchCycles, actual.SwitchCycles);
                Assert.Equal(2 * i, actual.Weapon);
                Assert.Equal(control.Queue.UsedUnits, actual.Queue.UsedUnits);
                int bytes = 0;
                foreach (var descriptor in actual.Queue.Transfers[..^2])
                    bytes += descriptor.ByteCount;
                Assert.Equal(payload[i], bytes);
            }
        }
    }

    [X2UploadLists]
    public void EveryOwnedWeaponStagesBothPaletteRowsBeforeTheNextNmi()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        ReadOnlyMemory<byte> rom = image.AsMemory(image.Length % 0x8000);
        using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(
            System.Security.Cryptography.HashAlgorithmName.SHA256);
        foreach (ushort edge in new ushort[] { 16, 32, 48 })
        for (byte weapon = 0; weapon <= 20; weapon += 2)
        for (byte stock = 0; stock <= 1; stock++)
        {
            var video = new X2Mode1VideoMemory(rom, new byte[65536], new byte[512], new byte[512]);
            var queue = new X2GraphicsTransferQueue { Video = video };
            var result = X2SpawnDispatch.Select(new(edge, edge, 0, 0), (ushort)(1 << (weapon / 2)),
                rom.Span.Slice(0x30000, 0x8000), 0, stock, queue);
            Assert.Equal(edge == 48 ? 0 : weapon, result.Weapon);
            Assert.True(video.Cgram.IndexOfAnyExcept((byte)0) < 0);
            queue.ServiceNormalNmi(new(), default, default);
            hash.AppendData(video.Cgram);
        }
        Assert.Equal("EEAFCEB6D0EAEE508278B09F5FCE7209BDAA5E35CB8575E6CACC740238C128F8",
            Convert.ToHexString(hash.GetHashAndReset()));
    }

    // The table consists of pointers and seven-byte descriptors. The
    // synthetic payload sizes deliberately differ from the retail pointers.
    private static byte[] Bank()
    {
        var bank = new byte[32768];
        for (int offset = 2; offset <= 20; offset += 2)
        {
            int size = offset switch { 2 or 14 or 18 => 4, 16 => 3, _ => 2 };
            int address = offset * 256 + (offset == 14 ? 0xF0 : 0);
            bank[0x16A2 + offset] = (byte)address;
            bank[0x16A3 + offset] = (byte)((address >> 8) | 128);
            for (int j = 0; j < size; j++)
            {
                bank[address] = 0x40;
                bank[address + 6] = 0x21;
                address += 7;
            }
            bank[address] = 1;
        }
        return bank;
    }
}
