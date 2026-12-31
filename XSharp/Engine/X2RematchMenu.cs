using System;
using System.IO;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Graphics;

namespace XSharp.Engine;

/// <summary>The optional X2 gameplay module supplies the native menu controller.
/// The engine owns the post-stage layout and validates the selected package.</summary>
public abstract class X2RematchMenuHUD : MenuHUD
{
    public abstract bool OpenAuthoredMap { get; }
    public abstract (byte Stage, byte Checkpoint)? Destination { get; }
    public abstract void ReturnToMap();

    protected void Text(string caption, int x, int y, int width, Color color)
        => Engine.DrawMenuText(caption, MenuLayout.ToScreen(x, y, width, 20), color);
}

public abstract partial class BaseEngine
{
    private bool CanShowX2RematchMenu => CurrentGame == OriginalGame.X2 && CurrentStage == 12 &&
        CurrentLevelPackage is { NativeControllersEnabled: true } && Content.X2RematchMenu != null &&
        GameManager is CampaignGameManager manager &&
        (manager.StageSelectionLevelId != null || CurrentLevelDefinition?.FilePath != null);

    internal X2RematchMenuHUD RematchMenu =>
        liveStage?.Gameplay is { Active: false } ? Entities.OfType<X2RematchMenuHUD>().FirstOrDefault() : null;

    private bool PostStageMenuActive => IntroPasswordScreen != null || RematchMenu != null;

    private void PrecacheX2RematchMenu()
    {
        if (!CanShowX2RematchMenu) return;
        PrecacheEntityAssets(Content.X2RematchMenuType);
        PrecacheNativeMusic(OriginalGame.X2, 0x1E, 0x23);
    }

    private void EnterX2RematchMenu()
    {
        ClearDepartedStage();
        var menu = Stage.CreateLayout("x2.return");
        Content.X2RematchMenu(menu);
        menu.Active = true;
    }

    private void AdvanceX2RematchMenu(X2RematchMenuHUD menu, Keys keys)
    {
        Stage.AdvanceInterfaces(keys);
        if (menu.OpenAuthoredMap && GameManager is CampaignGameManager { StageSelectionLevelId: { } authored })
        {
            LoadLevel(GameManager.ResolveLevel(authored), 0);
            return;
        }
        if (menu.Destination is not { } next) return;

        // Validate before unloading the menu. The catalog admits only a titled
        // or numbered sibling, as with the X3 fortress transport.
        string file = CurrentLevelDefinition.FilePath;
        bool titled = string.Equals(Path.GetFileNameWithoutExtension(file),
            NativeStageFiles.Stem("X2", 12), StringComparison.OrdinalIgnoreCase);
        string path = NativeStageFiles.Sibling(Path.GetDirectoryName(file), "X2", next.Stage, titled);
        LevelPackage package;
        (JsonLevelLoader Loader, LevelResourceState Resources) prepared;
        try
        {
            package = LevelPackage.Read(path);
            if (package.Game != OriginalGame.X2 || package.Stage != next.Stage || !package.NativeControllersEnabled)
                throw new InvalidDataException("Unexpected X2 map destination.");
            prepared = PrepareLevelPackage(package, next.Checkpoint);
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or
            ArgumentOutOfRangeException or System.Text.Json.JsonException)
        {
            LogWarning($"Cannot load X2 stage {next.Stage:00}. {error.Message}", nameof(X2RematchMenuHUD));
            menu.ReturnToMap();
            return;
        }
        // $9FE9 replenishes acquired special weapons but leaves the
        // body-armor meter alone. The selector retires every active
        // Hunter room after all eight clears. The Zero parts survive.
        var context = ((CampaignGameManager) GameManager).Context;
        foreach (var id in X2MenuWeaponIds.AsSpan(0, 8))
            if (context.WeaponEnergy.ContainsKey(id))
                context.WeaponEnergy[id] = 28 * 256;
        context.SelectedWeaponId = null;
        context.X2HunterRooms = default;
        LoadPreparedPackage(LevelDefinition.FromFile(path), next.Checkpoint, package, prepared);
    }
}
