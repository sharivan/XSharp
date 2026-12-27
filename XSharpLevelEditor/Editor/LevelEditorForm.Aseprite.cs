using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private void ImportAseprite()
    {
        using var dialog = new AsepriteImportForm(document);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is not { } result) return;

        string asset = "animations/" + Path.GetFileName(result.ManifestPath);
        if (dialog.Attached)
        {
            RefreshDocument();
            tabs.SelectedTab = assetsTab;
            assetList.SelectedItem = asset;
        }
        foreach (string warning in result.Warnings)
            ReportDiagnostic(new(DiagnosticSeverity.Warning, dialog.Attached ? asset : result.ManifestPath, warning));
        string summary = $"{result.FrameCount} frames, {result.Width} × {result.Height} px, {result.TagNames.Count} tags";
        state.Text = dialog.Attached
            ? $"Added {asset} ({summary}). Save the project to keep its references."
            : $"Imported {result.ManifestPath} and {Path.GetFileName(result.SheetPath)} ({summary}).";
        if (result.Warnings.Count != 0) state.Text += " See Output for warnings.";
    }
}
