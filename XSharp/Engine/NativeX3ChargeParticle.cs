using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // $0A0B is the menu selector times two. The effect compares the
    // previous *weapon*, independently of its current charge family.
    internal byte X3ChargeSelection
    {
        get
        {
            if (SelectedSpecialWeapon is not { } selected) return 0;
            int index = PauseMenu?.SourceGame == OriginalGame.X3 ? CurrentNativeWeaponSlot()
                : System.Array.IndexOf(X3MenuWeaponIds, selected.Id) + 1;
            return (byte)(2 * index);
        }
    }
}
