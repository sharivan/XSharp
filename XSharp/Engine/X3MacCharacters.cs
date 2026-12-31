using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // $03:ACD2 posts bank 1 after the object job. $03:ACEE clears the
    // request byte, but never posts a second transfer to restore bank 0.
    public void RequestX3MacCharacters()
    {
        if (CurrentGame != OriginalGame.X3 || CurrentStage != 0 ||
            CurrentLevelPackage?.NativeControllersEnabled == false) return;
        if (mmx != null || customLevel?.HasMacCharacters(CurrentResourceState) == true)
            BackgroundTile = 1;
    }
}
