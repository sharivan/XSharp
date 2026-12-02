using System.Collections.Immutable;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Menus;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class X1ReserveBankTests
{
    [Fact]
    public void EmptyTransfersMatchEveryOriginalFrameIncludingOwnershipUnderflowAndCompaction()
    {
        using var stream = typeof(X1ReserveBankTests).Assembly.GetManifestResourceStream("Fixtures/x1-empty-reserve.csv")!;
        using var reader = new StreamReader(stream);
        _ = reader.ReadLine();
        X1ReserveBank bank = null!;
        string previous = "";
        int health = 0;
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(',');
            string key = row[0] + "/" + row[1];
            int relative = int.Parse(row[3]);
            if (key != previous)
            {
                bank = new();
                int[] energy = row[0] switch
                {
                    "before-fill" => [0, 7, 0, 0],
                    "last-empty" => [7, 7, 7, 0],
                    _ => [0, 0, 0, 0]
                };
                for (int i = 0; i < 4; i++)
                    bank.SetRaw(i, 128 | energy[i]);
                bank.OpenMenu();
                health = int.Parse(row[1]);
                Assert.True(bank.Begin(int.Parse(row[2]), health, 32, int.Parse(row[7])));
                previous = key;
            }
            if (relative > 0 && bank.Active)
                health = bank.Advance(health, 32).Health;
            Assert.Equal(int.Parse(row[4]), health);
            Assert.Equal(row[6] == "2", bank.Active);
            for (int i = 0; i < 4; i++)
                Assert.Equal(int.Parse(row[8 + i]), bank.Raw(i));
            var restored = new X1ReserveBank();
            restored.Restore(bank.Snapshot);
            Assert.Equal(bank.Snapshot, restored.Snapshot);
        }
    }
    [Fact]
    public void OwnershipAndDrawnMetersHaveDifferentLifetimesAfterUnderflow()
    {
        var bank = new X1ReserveBank();
        for (int slot = 0; slot < 4; slot++)
            bank.SetRaw(slot, 128);
        bank.OpenMenu();
        Assert.True(bank.Begin(0, 10, 32, 1));
        for (int tick = 0; tick < 4; tick++)
            bank.Advance(10, 32);
        Assert.Equal(127, bank.Raw(0));
        Assert.Equal(14, bank.Snapshot.Display[0]);
        for (int tick = 0; tick < 60; tick++)
            bank.Advance(32, 32);
        Assert.False(bank.Active);
        Assert.Equal(0, bank.Snapshot.Display[0]);
        bank.OpenMenu();
        Assert.Equal(new[] { -1, -1, -1, -1 }, bank.Snapshot.Display);
    }
    public sealed record NativeViewCase(string Name, string Layout, int Relative, int Health, int Cursor, string ExpectedBgraSha256);
    public static IEnumerable<object[]> NativeViews()
    {
        using var stream = typeof(X1ReserveBankTests).Assembly.GetManifestResourceStream("Fixtures/x1-reserve-underflow-views.json")!;
        using var document = JsonDocument.Parse(stream);
        foreach (var item in document.RootElement.GetProperty("Cases").EnumerateArray())
            yield return [item.Deserialize<NativeViewCase>()!];
    }
    [Theory, MemberData(nameof(NativeViews))]
    public void UnderflowAndCompactionPixelsMatchOriginal(NativeViewCase source)
    {
        var bank = new X1ReserveBank();
        int[] energy = source.Layout switch
        {
            "before-fill" => [0, 7, 0, 0],
            "last-empty" => [7, 7, 7, 0],
            _ => [0, 0, 0, 0]
        };
        for (int i = 0; i < 4; i++)
            bank.SetRaw(i, 128 | energy[i]);
        bank.OpenMenu();
        int selected = source.Layout == "last-empty" ? 3 : 0;
        bank.Begin(selected, 10, 32, 1);
        int health = 10, frontHealth = health;
        var frontDisplay = bank.Snapshot.Display;
        for (int tick = 0; tick < source.Relative && bank.Active; tick++)
        {
            frontHealth = health;
            frontDisplay = bank.Snapshot.Display;
            health = bank.Advance(health, 32).Health;
        }
        Assert.Equal(source.Health, health);
        var view = new X1PauseMenuView
        {
            Health = frontHealth,
            HealthCapacity = 32,
            ArmorMask = 15,
            Cursor = 10 + selected,
            WeaponEnergy = [28, 28, 28, 28, 28, 28, 28, 28],
            TankEnergy = Enumerable.Range(0, 4).Select(i => (bank.Raw(i) & 128) == 0 ? -1 : System.Math.Min(14, bank.Raw(i) & 15)).ToImmutableArray(),
            DisplayedTankEnergy = frontDisplay
        };
        using var asset = typeof(X1ReserveBankTests).Assembly.GetManifestResourceStream("Menus/X1/equipment.xmenu")!;
        uint[] pixels = new uint[256 * 224];
        new X1PauseMenuRaster(SnesMenuPackage.Load(asset)).Render(pixels, view);
        Assert.Equal(source.ExpectedBgraSha256, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels.AsSpan()))));
    }

    [Fact]
    public void CampaignPreservesRawOwnershipLossAndReusesTheFirstFreeNativeSlot()
    {
        var level = new XSharp.Engine.Levels.LevelDefinition("fixture", () => new MemoryStream());
        var game = new XSharp.Engine.Games.CampaignGameManager("fixture", [level], "fixture");
        var bank = new X1ReserveBank();
        foreach (string id in new[] { "a", "b", "c", "d" })
            game.TryCollect(XSharp.Engine.Games.PersistentItemKind.SubTank, id);
        for (int i = 0; i < 4; i++)
            bank.SetRaw(i, 128);
        bank.OpenMenu();
        bank.Begin(0, 10, 32, 1);
        int health = 10;
        for (int tick = 0; tick < 4; tick++)
            health = bank.Advance(health, 32).Health;
        game.Context.SubTanks.Remove("a");
        game.Context.SubTankEnergy.Remove("a");
        game.Context.SubTankOrder.Remove("a");
        game.Context.NativeX1Reserves = new(["a", "b", "c", "d"], bank.Snapshot);
        string snapshot = game.CaptureState();
        game.RestoreState(snapshot);
        Assert.Equal(127u, game.Context.NativeX1Reserves.Bank.Packed & 255);
        Assert.DoesNotContain("a", game.Context.SubTanks);
        for (int tick = 0; tick < 60; tick++)
            health = bank.Advance(health, 32).Health;
        game.Context.NativeX1Reserves = game.Context.NativeX1Reserves with
        {
            Bank = bank.Snapshot
        };
        Assert.True(game.TryCollect(XSharp.Engine.Games.PersistentItemKind.SubTank, "e"));
        Assert.Equal("e", game.Context.NativeX1Reserves.SlotIds[0]);
        Assert.Equal(128u, game.Context.NativeX1Reserves.Bank.Packed & 255);
        game.RestoreState(game.CaptureState());
        Assert.Contains("e", game.Context.SubTanks);
        game.Context.SubTankEnergy["e"] = 7;
        game.RestoreState(game.CaptureState());
        Assert.Equal(135u, game.Context.NativeX1Reserves.Bank.Packed & 255);
    }

}
