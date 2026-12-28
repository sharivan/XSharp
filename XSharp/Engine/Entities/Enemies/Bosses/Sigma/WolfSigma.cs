namespace XSharp.Engine.Entities.Enemies.Bosses.Sigma;

public class WolfSigma : Boss
{
    // X1 receiver $13. $80 requests a reflection before HP subtraction.
    protected override byte? BusterResponse(byte column) => column switch
    {
        0 or 1 or 3 or 6 => 0x80,
        _ => base.BusterResponse(column)
    };
}