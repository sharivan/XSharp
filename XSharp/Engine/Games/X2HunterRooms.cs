using System;

namespace XSharp.Engine.Games;

/// <summary>Order at $1FD6..$1FD8, also used for the three Zero parts.</summary>
public enum X2Hunter : byte
{
    Agile, Serges, Violen
}

/// <summary>Stage and encounter flags only. The sign bit is stored by
/// CampaignContext.ZeroParts so the pause menu and the doors agree.</summary>
public readonly record struct X2HunterRooms(byte Agile, byte Serges, byte Violen)
{
    public byte this[X2Hunter hunter] => hunter switch
    {
        X2Hunter.Agile => Agile,
        X2Hunter.Serges => Serges,
        X2Hunter.Violen => Violen,
        _ => throw new ArgumentOutOfRangeException(nameof(hunter))
    };

    internal bool Valid => ValidSlot(Agile) && ValidSlot(Serges) && ValidSlot(Violen);
    private static bool ValidSlot(byte value) => value < 128 && (value & 15) <= 8;

    public static X2ZeroParts Part(X2Hunter hunter) => hunter switch
    {
        X2Hunter.Agile => X2ZeroParts.Head,
        X2Hunter.Serges => X2ZeroParts.Body,
        X2Hunter.Violen => X2ZeroParts.Legs,
        _ => throw new ArgumentOutOfRangeException(nameof(hunter))
    };

    // $04:BE69 stops at the first match, including a recovered slot.
    public X2Hunter? At(int stage)
    {
        if (stage is < 1 or > 8) return null;
        if ((Agile & 15) == stage) return X2Hunter.Agile;
        if ((Serges & 15) == stage) return X2Hunter.Serges;
        if ((Violen & 15) == stage) return X2Hunter.Violen;
        return null;
    }

    // $01:DF88 tests the selected byte without resuming the search.
    public bool AdmitsDoor(int stage, X2ZeroParts parts) =>
        At(stage) is X2Hunter hunter && (parts & Part(hunter)) == 0;
}
