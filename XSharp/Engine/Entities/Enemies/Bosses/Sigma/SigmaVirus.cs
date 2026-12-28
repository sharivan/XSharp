namespace XSharp.Engine.Entities.Enemies.Bosses.Sigma;

[XSharp.Engine.Sound.NativeSoundGame(XSharp.Engine.Content.OriginalGame.X2)]
public class SigmaVirus : Boss
{
    // X2 receiver $1C. $80 requests a reflection before HP subtraction.
    protected override byte? BusterResponse(byte column) => column switch
    {
        3 => 1,
        0 or 1 or 6 => 0x80,
        _ => base.BusterResponse(column)
    };
}