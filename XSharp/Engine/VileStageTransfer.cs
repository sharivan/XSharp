using System;
using System.IO;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private IRoomTransferSource? pendingTransport;

    internal void QueueVileTransfer(VileTransporter pad) => RequestRoomTransfer(pad);

    // Resolve only catalog or numbered siblings of the installed map.
    // Event data cannot supply an arbitrary destination path.
    internal bool TryTransferVileStage()
    {
        if (GameManager == null || CurrentGame != OriginalGame.X3) return false;
        bool entering = CurrentStage != 9;
        var route = entering ? new VileReturnRoute(CurrentStage, CurrentStageVariant) : GameManager.Context.VileOrigin;
        if (route == null)
        {
            // Direct F8 visits have no caller. Apply the Sandbox completion policy.
            if (GameManager is not LevelTestGameManager) return false;
            ReloadLevel(CurrentStage, 0);
            return true;
        }
        if (!route.IsValid || CurrentLevelDefinition?.FilePath is not { } file) return false;

        ushort destination = entering ? (ushort)9 : route.Stage;
        ushort checkpoint = entering ? (ushort)0 : route.Checkpoint;
        StageVariant variant = entering ? route.FortressVariant : route.ReturnVariant;
        bool titled = string.Equals(Path.GetFileNameWithoutExtension(file),
            NativeStageFiles.Stem("X3", CurrentStage), StringComparison.OrdinalIgnoreCase);
        string path = NativeStageFiles.Sibling(Path.GetDirectoryName(file), "X3", destination, titled);
        var definition = LevelDefinition.FromFile(path, variant);
        LevelPackage package;
        (JsonLevelLoader Loader, LevelResourceState Resources) prepared;
        try
        {
            package = LevelPackage.Read(path).ForStageVariant(variant, X3StoryProgress);
            if (package.Game != OriginalGame.X3 || package.Stage != destination || !package.NativeControllersEnabled)
                throw new InvalidDataException("Unexpected fortress transporter destination.");
            prepared = PrepareLevelPackage(package, checkpoint);
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentOutOfRangeException or System.Text.Json.JsonException)
        {
            LogWarning($"Cannot load X3 stage {destination:00}. {error.Message}", nameof(VileTransporter));
            return false;
        }

        // If the first message played in the hideout, its history belongs
        // to this visit to the caller. Rebind only after validating the return.
        if (!entering && GameManager.Context.X3DialogueLevel == CurrentLevelDefinition.Id)
            GameManager.Context.X3DialogueLevel = definition.Id;

        LoadPreparedPackage(definition, checkpoint, package, prepared, entering ? route : null);
        return true;
    }
}
