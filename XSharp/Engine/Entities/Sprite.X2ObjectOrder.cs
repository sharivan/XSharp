namespace XSharp.Engine.Entities;

public abstract partial class Sprite
{
    // $00:CED4 scans eight hostile shots, $CEE1 sixteen stage objects,
    // then $CEEE scans the lower-address enemy pool. Keep the two runs
    // after the $0B48 readers and immediately before the first enemy.
    protected static int? X2PreEnemySubmissionOrder(ushort slot) => slot switch
    {
        >= 0x1318 and < 0x1518 => 0x0D18 - 16 - 8 + (slot - 0x1318) / 64,
        >= 0x1518 and < 0x1818 => 0x0D18 - 16 + (slot - 0x1518) / 48,
        _ => null
    };
}
