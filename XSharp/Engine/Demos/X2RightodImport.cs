using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

/// <summary>Optional X2 content owns stage 02's lightning controller and attachment observer.</summary>
public interface IX2RightodControllerImporter
{
    void RestoreRightodControllers(ReadOnlySpan<byte> ram, Action<Entity> spawn);
}

public abstract partial class BaseEngine
{
    internal void RestoreX2RightodControllers(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || CurrentGame != OriginalGame.X2 || CurrentStage != 2 ||
            ram.Length != 8192 || ram[0x1FAD] != 2)
            return;
        IX2RightodControllerImporter importer = null;
        foreach (var actor in Entities)
        {
            if (!actor.Alive || actor.MarkedToRemove || IsInterfaceEntity(actor) ||
                actor is not IX2RightodControllerImporter source)
                continue;
            if (importer != null) return;
            importer = source;
        }
        importer?.RestoreRightodControllers(ram, SpawnImportedActor);
    }
}
