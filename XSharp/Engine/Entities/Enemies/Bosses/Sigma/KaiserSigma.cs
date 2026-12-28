namespace XSharp.Engine.Entities.Enemies.Bosses.Sigma;

[XSharp.Engine.Sound.NativeSoundGame(XSharp.Engine.Content.OriginalGame.X3)]
public class KaiserSigma : Boss
{
    // X3 receiver $20. $80 requests a reflection before HP subtraction.
    protected override byte? BusterResponse(byte column) => column switch
    {
        1 => 1,
        3 => 2,
        0 or 6 => 0x80,
        _ => base.BusterResponse(column)
    };
}