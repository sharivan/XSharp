using Moq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeReserveTransferTests
{
    public static IEnumerable<object[]> DisplayCases()
    {
        using var document = JsonDocument.Parse(typeof(NativeReserveTransferTests).Assembly
            .GetManifestResourceStream("Fixtures/native-reserve-transfer-views.json")!);
        foreach (var item in document.RootElement.EnumerateArray())
            yield return [item.Clone()];
    }
    [Theory, MemberData(nameof(DisplayCases))]
    public void TransferDisplayMatchesOriginalNmiPresentation(JsonElement source)
    {
        string game = source.GetProperty("Game").GetString()!;
        using var encoded = typeof(NativeReserveTransferTests).Assembly.GetManifestResourceStream($"Menus/{game}/equipment.xmenu")!;
        var package = SnesMenuPackage.Load(encoded);
        INativePauseMenuRaster raster = game == "X2" ? new X2PauseMenuRaster(package) : new X3PauseMenuRaster(package);
        NativePauseMenuView view = game == "X2" ? source.GetProperty("View").Deserialize<X2PauseMenuView>()! : source.GetProperty("View").Deserialize<X3PauseMenuView>()!;
        uint[] pixels = new uint[256 * 224];
        raster.Render(pixels, view);
        Assert.Equal(source.GetProperty("ExpectedBgraSha256").GetString(), Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels.AsSpan()))));
    }
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly string[] Ids = ["first", "second", "third", "fourth"];
    private static readonly Dictionary<string, int[]> Layouts = new()
    {
        ["first-full"] = [14, 7, 3, 0],
        ["first-partial"] = [7, 14, 3, 0],
        ["second-full"] = [7, 14, 3, 0],
        ["third-partial"] = [7, 14, 3, 0],
        ["empty"] = [7, 14, 3, 0]
    };
    [Theory]
    [InlineData(OriginalGame.X2, 0), InlineData(OriginalGame.X3, 0)]
    [InlineData(OriginalGame.X2, 1), InlineData(OriginalGame.X3, 1)]
    [InlineData(OriginalGame.X2, 2), InlineData(OriginalGame.X3, 2)]
    public void SessionDrainAndMenuAudioMatchNativeTransferFrames(OriginalGame game, int managerKind)
    {
        using var reader = new StreamReader(typeof(NativeReserveTransferTests).Assembly
            .GetManifestResourceStream($"Fixtures/{game.ToString().ToLowerInvariant()}-reserve-transfer.csv")!);
        _ = reader.ReadLine();
        BaseEngine? engine = null;
        GameManager? campaign = null;
        Player? player = null;
        var requests = new List<NativeSoundRequest>();
        int compared = 0;
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(',');
            // The native pickup assigns the first unowned slot: normal inventory is contiguous.
            // The separate ownership-gap experiment documents the ROM's raw-byte compaction quirk.
            if (row[2] != "none" || !Layouts.TryGetValue(row[0], out int[]? energy))
                continue;
            int relative = int.Parse(row[4]);
            requests.Clear();
            if (relative == 0)
            {
                engine = new Mock<BaseEngine>().Object;
                var level = new LevelDefinition("stage", () => new MemoryStream());
                campaign = managerKind switch
                {
                    0 => new CampaignGameManager("reserve-fixture", [level], "stage"),
                    1 => new DemoGameManager("reserve-fixture", level),
                    _ => new LevelTestGameManager(level)
                };
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, campaign);
                player = new Player { Health = int.Parse(row[1]) };
                typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(player, true);
                var reference = new EntityReference<Player>();
                typeof(EntityReference<Player>).GetField("target", Hidden)!.SetValue(reference, player);
                typeof(BaseEngine).GetField("player", Hidden)!.SetValue(engine, reference);
                typeof(BaseEngine).GetField("paused", Hidden)!.SetValue(engine, true);
                engine.HealthCapacity = 32;
                engine.PauseMenu = PauseMenuProfile.FromName(game.ToString());
                engine.CommonAudio = CommonAudioProfile.X1; // A different common profile must not change native menu cues.
                engine.NativeSoundRequested += requests.Add;
                for (int slot = 0; slot < 4; slot++)
                {
                    campaign.TryCollect(PersistentItemKind.SubTank, Ids[slot]);
                    campaign.Context.SubTankEnergy[Ids[slot]] = energy[slot];
                }
                bool began = engine.TryUseSubTank(Ids[int.Parse(row[3])]);
                Assert.Equal(row[11] == "2", began);
            }
            else if (campaign!.Context.ActiveSubTank is { } transfer)
                typeof(BaseEngine).GetMethod("AdvanceSubTankTransfer", Hidden)!.Invoke(engine, [campaign.Context, transfer]);
            Assert.Equal(int.Parse(row[5]), player!.Health.Floor());
            for (int slot = 0; slot < 4; slot++)
                Assert.Equal(int.Parse(row[6 + slot]), 128 | campaign!.Context.GetSubTankEnergy(Ids[slot]));
            Assert.Equal(row[11] == "2", campaign!.Context.ActiveSubTank != null);
            if (campaign.Context.ActiveSubTank is { } active)
            {
                Assert.Equal(int.Parse(row[12]), active.TicksUntilStep);
                Assert.Equal(int.Parse(row[13]), active.Remaining);
                Assert.Equal(row[14] != "0", active.Full);
            }
            int[] commands = row[19].Length == 0 ? [] : row[19].Split('|').Select(int.Parse).ToArray();
            Assert.Equal(commands, requests.Select(request => (int) request.Command));
            Assert.All(requests, request => { Assert.Equal(game, request.Game); Assert.Equal("Common", request.Context); Assert.Equal(0, request.ChannelIndex); });
            compared++;
        }
        Assert.Equal(960, compared);
    }
}
