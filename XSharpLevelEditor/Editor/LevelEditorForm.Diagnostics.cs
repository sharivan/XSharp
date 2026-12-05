using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private readonly HashSet<ProjectDiagnostic> reportedDiagnostics = [];
    private void ReportDiagnostic(ProjectDiagnostic diagnostic)
    {
        if (!reportedDiagnostics.Add(diagnostic)) return;
        if (diagnosticGrid.Rows.Count >= 1000) diagnosticGrid.Rows.RemoveAt(0);
        int index = diagnosticGrid.Rows.Add(diagnostic.Severity, diagnostic.Source, diagnostic.Message);
        var row = diagnosticGrid.Rows[index]; row.Tag = diagnostic;
        row.DefaultCellStyle.ForeColor = diagnostic.Severity == DiagnosticSeverity.Error ? Color.Firebrick : diagnostic.Severity == DiagnosticSeverity.Warning ? Color.DarkGoldenrod : SystemColors.ControlText;
        diagnosticTab.Text = $"Output ({diagnosticGrid.Rows.Count})";
    }
    private void InspectProject()
    {
        if (document == null) return;
        foreach (var diagnostic in ProjectDiagnostics.Inspect(document)) ReportDiagnostic(diagnostic);
    }
    private void DiagnosticSelected(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || diagnosticGrid.Rows[e.RowIndex].Tag is not ProjectDiagnostic diagnostic) return;
        if (diagnostic.EntityId is Guid id)
        {
            viewportTabs.SelectedTab = foregroundView; SelectEntity(id); CenterOnSelection();
        }
        else if (assetList.Items.Contains(diagnostic.Source)) { tabs.SelectedTab = assetsTab; assetList.SelectedItem = diagnostic.Source; }
    }
}
