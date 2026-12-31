using XSharp.Engine.Content;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // X3 $04:8A3A and $04:85D5 use the same queue as the jump.
    // A missing bank or a different profile keeps its existing alias.
    private void PlayGroundDashSound()
    {
        if (Engine.PlayerProfile.SourceGame != OriginalGame.X3 ||
            !Engine.PlayNativeSound(OriginalGame.X3, 0x0A, "Player ground dash", "Player", channelIndex: 0))
            PlaySound("X Dash");
    }

    private void PlayLandingSound()
    {
        if (Engine.PlayerProfile.SourceGame != OriginalGame.X3 ||
            !Engine.PlayNativeSound(OriginalGame.X3, 0x09, "Player landing", "Player", channelIndex: 0))
            PlaySound("X Land");
    }

    // $04:B04D takes $AD76 on a special weapon. Crossing the Buster
    // or pressing both shoulders takes a separate, silent path.
    private void PlayShoulderSound(string previous)
    {
        if (Engine.PlayerProfile.SourceGame == OriginalGame.X3 &&
            Engine.SelectedSpecialWeapon is { } selected && selected.Id != previous)
            Engine.PlayNativeSound(OriginalGame.X3, 0x03, "Player weapon switch", "Player", channelIndex: 0);
    }
}
