namespace XSharp.Engine.Entities;

public abstract partial class Sprite
{
    // X3 uses the first record submitted to each list for the front OBJ.
    // $00:DC59 visits projectiles before $00:DCC0 scans the lower-address
    // enemy pool. A charged Frost Shield defers its weapon pass until after
    // the items. Small effects run last, in ascending physical slot order.
    protected internal static int? X3SubmissionOrder(ushort slot, bool afterItems = false) => slot switch
    {
        >= 0x0B48 and < 0x0D18 => slot,
        >= 0x0D18 and < 0x10D8 => 0x10000 + slot,
        >= 0x10D8 and < 0x1318 => afterItems ? 0x8000 + slot : slot,
        >= 0x1318 and < 0x1818 => slot,
        >= 0x1818 and < 0x1D18 => 0x20000 + slot,
        _ => null
    };
}
