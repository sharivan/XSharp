namespace XSharp.Engine.Entities.Enemies.Bosses.Sigma;

[XSharp.Engine.Sound.NativeSoundGame(XSharp.Engine.Content.OriginalGame.X3)]
public class CapSigma : Boss
{
    // X3 receiver $1F. $80 requests a reflection before HP subtraction.
    protected override byte? BusterResponse(byte column) => column switch
    {
        0 or 1 or 6 => 1,
        3 => 2,
        _ => base.BusterResponse(column)
    };
}