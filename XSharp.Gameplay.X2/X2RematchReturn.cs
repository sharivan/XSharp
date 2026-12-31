using System.Numerics;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

/// <summary>After all eight rematches, $00:9A67 runs the display worker
/// before the map. The display polls held input. The map needs a new edge.</summary>
[XSharp.Serialization.Serializable]
public sealed class X2RematchReturn
{
    private const int Setup = 4; // three display list waits, then $EF60
    private const int Fade = 15 * 2;
    private int age, exit;
    public string Password { get; private set; } = "";
    public int Brightness { get; private set; }
    public bool AcceptsInput => age > Setup + Fade && exit == 0;
    public bool Finished => exit > Fade + 4;
    public byte? Command { get; private set; }
    public X2StageSelectControl? Selector { get; private set; }

    public void Advance(CampaignGameManager manager, Keys held, Keys pressed, Func<ushort> random)
    {
        Command = null;
        if (Selector is { } map)
        {
            map.Advance(pressed);
            CompleteServices(map);
            return;
        }

        if (++age == 1)
        {
            Command = 0x1E;
            Password = Cells(manager, random());
        }
        if (age <= Setup + Fade)
        {
            if (age > Setup)
                Brightness = (age - Setup + 1) / 2;
            return;
        }
        if (age == Setup + Fade + 1) return; // $EF60, phase four before the first input poll
        if (exit == 0 && (held & (Keys.ACTION_KEYS | Keys.START)) == 0)
            return;

        // $EF60 yields once on phase six, then $8619 holds each
        // brightness for two waits. Forced blank and the two task returns
        // complete before the selector takes ownership of the pad.
        exit++;
        Brightness = System.Math.Max(0, 15 - exit / 2);
        if (Finished && manager.StageSelectionLevelId == null)
            OpenMap(manager.Context);
    }

    internal void OpenMap(CampaignContext context)
    {
        // $1FAE = 4. The eighth transporter has already set every bit
        // and consumed the override. Do not manufacture a fresh campaign.
        Selector = new(new(1, 0x3F, 0xFF, 4, 0, HunterSlots(context), 12));
        CompleteServices(Selector);
    }

    private void CompleteServices(X2StageSelectControl map)
    {
        // Loading the package supplies the graphics. No task consumes
        // a second input while its pending services are acknowledged.
        while (map.PendingWork is { } work)
        {
            if (work.Service == X2StageService.SetupCommand)
                Command = work.Argument;
            map.CompleteWork(work);
        }
        Brightness = map.Brightness & 15;
    }

    private static X2HunterPositions HunterSlots(CampaignContext context)
    {
        byte Slot(X2Hunter hunter) => (byte) (context.X2HunterRooms[hunter] |
            ((context.ZeroParts & X2HunterRooms.Part(hunter)) == 0 ? 0 : 128));
        return new(Slot(X2Hunter.Agile), Slot(X2Hunter.Serges), Slot(X2Hunter.Violen));
    }

    private static string Cells(CampaignGameManager manager, ushort random)
    {
        var context = manager.Context;
        int equipment = (int) context.Armor;
        foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Body, ArmorParts.Arms, ArmorParts.Legs })
            if (manager.OwnsArmorUpgrade(OriginalGame.X2, slot))
                equipment |= (int) slot;
        int gear = (equipment & 9) | ((equipment & 2) << 1) | ((equipment & 4) >> 1);
        int hearts = 0;
        if (manager is X2StageCampaign { Selection: { } selected })
        {
            gear |= selected.Progress[0x1FD0 - X2StageProgress.Address] & 0xF0;
            hearts = selected.Progress[0x1FD3 - X2StageProgress.Address];
        }
        for (int i = 0; i < 8; i++)
            if (context.HeartTanks.Contains($"@x2/heart/{i}"))
                hearts |= 1 << i;
        return Display((byte) gear, (byte) hearts, context.Shoryuken, HunterSlots(context), random);
    }

    // $00:F013. This branch always has the map gate and all eight
    // weapons. The high gear bits are placement flags, not energy meters.
    public static string Display(byte gear, byte hearts, bool move, X2HunterPositions slots, ushort random)
    {
        int flags = 0xC0, rooms = 3;
        for (int i = 0; i < 3; i++)
        {
            int slot = slots[i];
            int room = slot & 15;
            if (room != 0)
            {
                if (i == 2) flags |= (room - 1) << 3;
                else rooms |= (room - 1) << (i == 1 ? 2 : 5);
            }
            if ((slot & 128) != 0)
            {
                if (i == 2) flags &= ~128;
                else rooms &= ~(2 >> i);
            }
            else if (slot != 0)
                flags |= 4 >> i;
        }

        Span<int> fields = [gear, hearts, 0, flags ^ 7, rooms & 15, (random & 3) | (move ? 4 : 0)];
        for (int i = 0; i < 5; i++)
        {
            fields[5] |= (BitOperations.PopCount((uint) fields[i]) & 1) << (i + 3);
            fields[i] ^= (random & 3) * 17;
        }
        // Three source bits per display position, in order of the six
        // fields at $1E74. Each position has its own one-based labels.
        ReadOnlySpan<byte> sources =
        [
            12,17,44, 5,10,31, 22,32,43, 2,21,28,
            0,13,26, 14,38,41, 20,36,46, 1,15,29,
            7,11,27, 8,16,33, 19,24,34, 3,23,42,
            6,18,40, 9,35,45, 4,25,39, 30,37,47
        ];
        const string labels =
            "72148365654178327561432813857642" +
            "23574618824713654518732648571236" +
            "37521864251487368726415347138265" +
            "86247351251364784386275174851263";
        Span<char> result = stackalloc char[16];
        for (int i = 0; i < result.Length; i++)
        {
            int value = 0;
            foreach (int b in sources.Slice(i * 3, 3))
                value = value * 2 + ((fields[b / 8] >> (b & 7)) & 1);
            result[i] = labels[8*i + value];
        }
        return new(result);
    }
}
