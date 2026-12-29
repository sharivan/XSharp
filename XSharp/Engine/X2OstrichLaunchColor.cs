using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public bool UsesOstrichLaunchColor => CurrentGame == OriginalGame.X2 && CurrentStage == 7 &&
        !Editing && snesPass != null;

    private bool ConfigureOstrichLaunch()
    {
        if (CurrentGame != OriginalGame.X2 || CurrentStage != 7) return false;
        // $01:CC42 enables fixed-color addition for every background,
        // the backdrop and OBJ palettes 4..7. The rocket still owns the
        // light after releasing the second background to the arena.
        foreach (var entity in aliveEntities)
        {
            if (entity is not IBackgroundScrollSource || !entity.Alive || entity.MarkedToRemove ||
                entity is not IX2FlashSource { ActiveFlash: { } flash } || IsInterfaceEntity(entity)) continue;
            snesColor.Configure(0x17, 0, 0, 0, 0, 0, 0, 0, 0x3F, flash.Level, flash.Level, flash.Level,
                snesWindowOne, snesWindowTwo);
            return true;
        }
        return false;
    }
}
