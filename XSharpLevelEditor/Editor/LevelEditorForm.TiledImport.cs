using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private void ImportTiledMap()
    {
        if (!Validate() || (outputs.IsCurrentCellInEditMode && !outputs.EndEdit()))
            return;

        using var dialog = new TiledMapImportForm(document?.Project.Metadata["game"]?.ToString(), ConfirmClose, ImportTiledMapAsync);
        dialog.ShowDialog(this);
    }

    private async Task ImportTiledMapAsync(string source, string projectPath, string game)
    {
        bool created = false;
        try
        {
            // Even a project removed from disk can still own an in-memory document.
            if (string.Equals(document?.FilePath, projectPath, StringComparison.OrdinalIgnoreCase))
                throw new IOException("Choose a different name from the open project.");

            var result = await Task.Run(() => TiledMapImporter.Import(source, projectPath, game));
            created = true;

            // Open the persisted project through the normal editor pipeline. It clears
            // the old Output, so publish the conversion diagnostics afterwards.
            LoadProject(projectPath);
            foreach (string warning in result.Warnings)
                ReportDiagnostic(new(DiagnosticSeverity.Warning, source, warning));
            string message = $"Imported {Path.GetFileName(source)} as {Path.GetFileName(projectPath)} ({game}).";
            if (reportedDiagnostics.Any(d => d.Severity != DiagnosticSeverity.Info))
                message += " See Output for details.";
            state.Text = message;
            ReportDiagnostic(new(DiagnosticSeverity.Info, source, message));
            outputTabs.SelectedTab = diagnosticTab;
        }
        catch (Exception error)
        {
            string message = created
                ? $"Created {projectPath}, but the editor could not open it. {error.Message}"
                : $"Could not import {Path.GetFileName(source)}. {error.Message}";
            state.Text = message;
            ReportDiagnostic(new(DiagnosticSeverity.Error, source, message));
            outputTabs.SelectedTab = diagnosticTab;
            throw new InvalidOperationException(message, error);
        }
    }
}
