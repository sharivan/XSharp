using System.Globalization;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private sealed record AllOutputRow(ProjectEntity Source, EntityOutput Output, OutputTargetResult Target,
        string Label, string Status, string SearchText);

    private enum OutputAction { Source, Target, Edit, TargetOrEdit }

    private MapDocument? allOutputsDocument;
    private ProjectOutputIndex? allOutputsIndex;
    private AllOutputRow[] allOutputRows = [];
    private AllOutputRow[] visibleOutputRows = [];
    private DataGridViewColumn? sortedOutputColumn;
    private Guid? lastOutputVisited;

    private AllOutputRow? CurrentAllOutput
    {
        get
        {
            int row = allOutputsGrid.CurrentCellAddress.Y;
            return row >= 0 && row < visibleOutputRows.Length ? visibleOutputRows[row] : null;
        }
    }

    private void InitializeAllOutputs()
    {
        outputTabs.SelectedIndexChanged += (_, _) => RefreshAllOutputs();
        allOutputsSearch.TextBox.PlaceholderText = "Name, class, input, ID...";
        allOutputsSearch.TextChanged += (_, _) => ApplyOutputView();
        allOutputsSearch.TextBox.PreviewKeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.Enter or Keys.Escape) e.IsInputKey = true;
        };
        allOutputsSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode is not (Keys.Enter or Keys.Escape)) return;
            if (e.KeyCode == Keys.Escape) allOutputsSearch.Clear();
            allOutputsGrid.Focus();
            e.SuppressKeyPress = true;
        };
        Command(allOutputsClear, () => { allOutputsSearch.Clear(); allOutputsSearch.Focus(); });
        Command(allOutputsSource, () => OpenAllOutput(OutputAction.Source));
        Command(allOutputsTarget, () => OpenAllOutput(OutputAction.Target));
        Command(allOutputsEdit, () => OpenAllOutput(OutputAction.Edit));
        allDelayColumn.DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
        allOutputsGrid.CellValueNeeded += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.RowIndex < visibleOutputRows.Length)
                e.Value = OutputCellValue(visibleOutputRows[e.RowIndex], allOutputsGrid.Columns[e.ColumnIndex]);
        };
        allOutputsGrid.CellToolTipTextNeeded += AllOutputsToolTip;
        allOutputsGrid.CurrentCellChanged += (_, _) => UpdateOutputActions();
        allOutputsGrid.ColumnHeaderMouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left) SortAllOutputs(e.ColumnIndex);
        };
        allOutputsGrid.CellDoubleClick += AllOutputsDoubleClick;
        allOutputsGrid.PreviewKeyDown += (_, e) =>
        {
            if (e.KeyData == Keys.Enter || e.KeyData == (Keys.Control | Keys.Enter)) e.IsInputKey = true;
        };
        allOutputsGrid.KeyDown += (_, e) =>
        {
            if (e.KeyData == (Keys.Control | Keys.F)) { allOutputsSearch.Focus(); allOutputsSearch.SelectAll(); }
            else if (e.KeyData == (Keys.Control | Keys.Enter)) Safe(() => OpenAllOutput(OutputAction.Target));
            else if (e.KeyData is Keys.Enter or Keys.F2) Safe(() => OpenAllOutput(OutputAction.Edit));
            else return;
            e.SuppressKeyPress = true;
        };
    }

    private void RefreshAllOutputs()
    {
        if (document != allOutputsDocument)
        {
            allOutputsDocument = document;
            allOutputsIndex = null;
            allOutputRows = [];
            lastOutputVisited = null;
            if (sortedOutputColumn != null) sortedOutputColumn.HeaderCell.SortGlyphDirection = SortOrder.None;
            sortedOutputColumn = null;
            if (allOutputsSearch.Text.Length == 0) ApplyOutputView();
            else allOutputsSearch.Clear();
        }
        if (document == null || outputTabs.SelectedTab != allOutputsTab) return;

        // RefreshDocument already coalesces edits. Skip hidden tabs, tile strokes,
        // selection changes and saves that retained the same authored entities.
        var index = canvas.OutputIndex();
        if (index == allOutputsIndex) return;
        allOutputsIndex = index;
        var rows = new List<AllOutputRow>();
        foreach (var (source, output, target) in index.Connections())
        {
            string label = SourceLabel(source);
            string status = string.IsNullOrWhiteSpace(output.Output) || string.IsNullOrWhiteSpace(output.Input) ||
                string.IsNullOrWhiteSpace(output.Target) ? "Incomplete" : target.Kind switch
                {
                    OutputTargetKind.Invalid => "Invalid target",
                    OutputTargetKind.Runtime => "Runtime",
                    OutputTargetKind.Missing => "No match",
                    _ => target.Matches.Count == 1 ? "1 match" : $"{target.Matches.Count} matches"
                };
            if (index.InitiallyDisabled(source)) status = "Disabled · " + status;
            string search = $"{label} {source.Id} {output.Id} {output.Output} {output.Target} {output.Input} {status}";
            rows.Add(new(source, output, target, label, status, search));
        }
        allOutputRows = rows.ToArray();
        ApplyOutputView();
    }

    private string SourceLabel(ProjectEntity entity)
    {
        string name = allOutputsIndex!.TargetName(entity);
        if (string.IsNullOrWhiteSpace(name)) name = $"(unnamed) {entity.X}, {entity.Y}";
        return $"{name} · {entity.ClassName}";
    }

    private object? OutputCellValue(AllOutputRow row, DataGridViewColumn column)
    {
        if (column == allSourceColumn) return row.Label;
        if (column == allOutputColumn) return row.Output.Output;
        if (column == allTargetColumn) return row.Output.Target;
        if (column == allInputColumn) return row.Output.Input;
        if (column == allStatusColumn) return row.Status;
        if (column == allParameterColumn) return row.Output.Parameter;
        if (column == allDelayColumn) return row.Output.Delay;
        if (column == allOnceColumn) return row.Output.Once;
        if (column == allMaxColumn) return row.Output.MaxFireCount;
        if (column == allOverrideColumn) return row.Output.OverrideParameter;
        return null;
    }

    private void SortAllOutputs(int columnIndex)
    {
        if (columnIndex < 0) return;
        var column = allOutputsGrid.Columns[columnIndex];
        var direction = column.HeaderCell.SortGlyphDirection switch
        {
            SortOrder.Ascending => SortOrder.Descending,
            SortOrder.Descending => SortOrder.None,
            _ => SortOrder.Ascending
        };
        if (sortedOutputColumn != null) sortedOutputColumn.HeaderCell.SortGlyphDirection = SortOrder.None;
        sortedOutputColumn = direction == SortOrder.None ? null : column;
        column.HeaderCell.SortGlyphDirection = direction;
        ApplyOutputView();
    }

    private void ApplyOutputView()
    {
        var previous = CurrentAllOutput;
        var position = allOutputsGrid.CurrentCellAddress;
        string[] terms = allOutputsSearch.Text.Split((char[]?) null, StringSplitOptions.RemoveEmptyEntries);
        IEnumerable<AllOutputRow> rows = allOutputRows;
        if (terms.Length > 0)
        {
            // A wildcard can point at hundreds of placements. Search each shared
            // match list once per term without expanding it into every row.
            var matched = new Dictionary<(IReadOnlyList<ProjectEntity>, string), bool>();
            bool Includes(AllOutputRow row, string term)
            {
                if (row.SearchText.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    row.Output.Parameter?.Contains(term, StringComparison.OrdinalIgnoreCase) == true) return true;
                bool hasId = Guid.TryParse(term.StartsWith('@') ? term.AsSpan(1) : term.AsSpan(), out var id);
                if (hasId && (id == row.Source.Id || id == row.Output.Id)) return true;
                var targets = row.Target.Matches;
                if (matched.TryGetValue((targets, term), out bool found)) return found;
                return matched[(targets, term)] = targets.Any(t => (hasId && id == t.Id) ||
                    t.ClassName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    allOutputsIndex!.TargetName(t).Contains(term, StringComparison.OrdinalIgnoreCase));
            }
            rows = rows.Where(row => terms.All(term => Includes(row, term)));
        }
        if (sortedOutputColumn is { } column)
        {
            object? Value(AllOutputRow row) => OutputCellValue(row, column);
            var comparer = Comparer<object?>.Create((a, b) => a is string left && b is string right
                ? StringComparer.OrdinalIgnoreCase.Compare(left, right) : Comparer<object?>.Default.Compare(a, b));
            rows = column.HeaderCell.SortGlyphDirection == SortOrder.Ascending
                ? rows.OrderBy(Value, comparer) : rows.OrderByDescending(Value, comparer);
        }

        visibleOutputRows = rows as AllOutputRow[] ?? rows.ToArray();
        if (allOutputsGrid.RowCount != visibleOutputRows.Length) allOutputsGrid.RowCount = visibleOutputRows.Length;
        if (visibleOutputRows.Length > 0)
        {
            int row = previous == null ? 0 : Array.FindIndex(visibleOutputRows, r => r.Output.Id == previous.Output.Id);
            if (row < 0) row = 0;
            allOutputsGrid.CurrentCell = allOutputsGrid[System.Math.Max(0, position.X), row];
        }
        allOutputsGrid.Invalidate();
        allOutputsCount.Text = document == null ? "No project" : allOutputRows.Length == 0 ? "No outputs" :
            terms.Length > 0 ? $"{visibleOutputRows.Length} of {allOutputRows.Length}" :
            allOutputRows.Length == 1 ? "1 output" : $"{allOutputRows.Length} outputs";
        allOutputsClear.Enabled = allOutputsSearch.Text.Length > 0;
        UpdateOutputActions();
    }

    private void UpdateOutputActions()
    {
        var row = CurrentAllOutput;
        int count = row?.Target.Matches.Count ?? 0;
        allOutputsSource.Enabled = allOutputsEdit.Enabled = row != null;
        allOutputsTarget.Enabled = count > 0;
        allOutputsTarget.Text = count > 1 ? $"Next target ({count})" : "Target";
    }

    private void AllOutputsToolTip(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
    {
        if (e.ColumnIndex < 0 || e.RowIndex < 0 || e.RowIndex >= visibleOutputRows.Length) return;
        var row = visibleOutputRows[e.RowIndex];
        var column = allOutputsGrid.Columns[e.ColumnIndex];
        if (column == allSourceColumn)
            e.ToolTipText = $"{row.Label}\nPosition ({row.Source.X}, {row.Source.Y})\nEntity {row.Source.Id}\nOutput {row.Output.Id}";
        else if (column == allTargetColumn || column == allStatusColumn)
        {
            var matches = row.Target.Matches;
            string description = row.Target.Kind switch
            {
                OutputTargetKind.Runtime => "Resolved at runtime.",
                OutputTargetKind.Invalid => "Enter a valid target selector.",
                OutputTargetKind.Missing => "No matching placement in this project.",
                _ => string.Join("\n", matches.Take(5).Select(t => $"{SourceLabel(t)} ({t.X}, {t.Y})")) +
                    (matches.Count > 5 ? $"\n+ {matches.Count - 5} more" : "")
            };
            e.ToolTipText = $"{row.Output.Target}\n{description}";
        }
        else if (column == allParameterColumn && string.IsNullOrEmpty(row.Output.Parameter))
            e.ToolTipText = row.Output.OverrideParameter ? "Send an empty parameter." : "Forward the output value.";
    }

    private void AllOutputsDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        allOutputsGrid.CurrentCell = allOutputsGrid[e.ColumnIndex, e.RowIndex];
        var column = allOutputsGrid.Columns[e.ColumnIndex];
        Safe(() => OpenAllOutput(column == allSourceColumn ? OutputAction.Source :
            column == allTargetColumn ? OutputAction.TargetOrEdit : OutputAction.Edit));
    }

    private void OpenAllOutput(OutputAction action)
    {
        if (CurrentAllOutput is not { } selected || document == null) return;
        // An edit may still be waiting on BeginInvoke. Never use an obsolete row ordinal.
        RefreshAllOutputs();
        if (CurrentAllOutput is not { } row || row.Output.Id != selected.Output.Id) return;
        // The enabled state may still describe the selector before a pending edit.
        if (action == OutputAction.TargetOrEdit)
            action = row.Target.Matches.Count == 0 ? OutputAction.Edit : OutputAction.Target;
        var entity = row.Source;
        string? targetStatus = null;
        if (action == OutputAction.Target)
        {
            var matches = row.Target.Matches;
            if (matches.Count == 0) return;
            int next = 0;
            if (lastOutputVisited == row.Output.Id)
                for (int i = 0; i < matches.Count; i++)
                    if (matches[i].Id == canvas.SelectedEntity) { next = (i + 1) % matches.Count; break; }
            entity = matches[next];
            lastOutputVisited = row.Output.Id;
            targetStatus = $"Target {next + 1} of {matches.Count} · {SourceLabel(entity)}";
        }
        else lastOutputVisited = null;

        tabs.SelectedTab = entitiesTab;
        SelectEntity(entity.Id);
        // Keep keyboard focus in the overview for repeated Ctrl+Enter navigation.
        RevealSelectedEntity(focusCanvas: false);
        if (targetStatus != null) state.Text = targetStatus;
        propertyTabs.SelectedTab = action == OutputAction.Edit ? outputsTab : propertiesTab;
        if (action != OutputAction.Edit) return;
        var editRow = outputs.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => r.Tag is Guid id && id == row.Output.Id);
        if (editRow == null) return;
        var current = allOutputsGrid.CurrentCell?.OwningColumn;
        DataGridViewColumn editColumn = current == allTargetColumn ? outputTargetColumn :
            current == allInputColumn ? outputInputColumn : current == allParameterColumn ? outputParameterColumn :
            current == allDelayColumn ? outputDelayColumn : current == allOnceColumn ? outputOnceColumn :
            current == allMaxColumn ? outputMaxFireCountColumn : current == allOverrideColumn ? outputOverrideParameterColumn :
            outputOutputColumn;
        outputs.CurrentCell = editRow.Cells[editColumn.Index];
        outputs.Focus();
        if (editColumn is DataGridViewTextBoxColumn) outputs.BeginEdit(true);
    }
}
