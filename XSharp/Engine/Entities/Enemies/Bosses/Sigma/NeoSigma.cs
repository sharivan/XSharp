namespace XSharp.Engine.Entities.Enemies.Bosses.Sigma;

[XSharp.Engine.Sound.NativeSoundGame(XSharp.Engine.Content.OriginalGame.X2)]
public class NeoSigma : Boss
{
    // X2 receiver $1B. $80 requests a reflection before HP subtraction.
    protected override byte? BusterResponse(byte column) => column switch
    {
        0 or 6 => 1,
        1 or 3 => 2,
        _ => base.BusterResponse(column)
    };
}