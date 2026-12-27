using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private RectangleF AsepriteVisibleMap() => new(
        -canvas.Offset.X / canvas.Zoom, -canvas.Offset.Y / canvas.Zoom,
        canvas.ClientSize.Width / canvas.Zoom, canvas.ClientSize.Height / canvas.Zoom);

    private AsepriteImportForm CreateAsepriteDialog() => new(document, AsepriteVisibleMap());

    private void ImportAseprite()
    {
        using var dialog = CreateAsepriteDialog();
        if (dialog.ShowDialog(this) == DialogResult.OK) PresentAsepriteImport(dialog);
    }

    private void PresentAsepriteImport(AsepriteImportForm dialog)
    {
        if (dialog.Result is not { } result) return;
        string asset = AsepriteImportForm.AssetEntry(result);
        if (dialog.Attached)
        {
            RefreshDocument();
            if (dialog.PlacedEntityId is Guid id)
            {
                tabs.SelectedTab = entitiesTab;
                propertyTabs.SelectedTab = propertiesTab;
                SelectEntity(id);
                // Background and foreground views have separate scroll positions. Recenter only
                // when changing views or when the nearest in-bounds point is off screen.
                if (Selected is { } sprite)
                    RevealSelectedEntity(center: canvas.IsBackground || !AsepriteVisibleMap().Contains((float)sprite.X, (float)sprite.Y));
            }
            else
            {
                tabs.SelectedTab = assetsTab;
                assetList.SelectedItem = asset;
            }
        }
        foreach (string warning in result.Warnings)
            ReportDiagnostic(new(DiagnosticSeverity.Warning, dialog.Attached ? asset : result.ManifestPath, warning, dialog.PlacedEntityId));
        string summary = $"{result.FrameCount} frames, {result.Width} × {result.Height} px, {result.TagNames.Count} tags";
        state.Text = dialog.PlacedEntityId.HasValue
            ? $"Placed {asset} ({summary}). Save the project to keep the sprite and both assets."
            : dialog.Attached
                ? $"Added {asset} ({summary}). Save the project to keep its references."
                : $"Imported {result.ManifestPath} and {Path.GetFileName(result.SheetPath)} ({summary}).";
        if (result.Warnings.Count != 0) state.Text += " See Output for warnings.";
    }
}
