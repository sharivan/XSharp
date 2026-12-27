using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunAllOutputsSmoke(string root)
    {
        static void Need(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        string path = Path.Combine(root, "AllOutputs.xproject");
        ProjectTemplate.Create(path, "All outputs", 32, 16);
        var project = ProjectStorage.Load(path);
        var self = new EntityOutput { Output = "OnTimer", Target = "!self", Input = "Enable", Parameter = null, Delay = 10, MaxFireCount = 3 };
        var group = new EntityOutput { Output = "OnTimer", Target = "gate_*", Input = "Enable", Delay = 2, Once = true, OverrideParameter = true };
        var source = new ProjectEntity { ClassName = "logic_timer", X = 80, Y = 112,
            Properties = new() { ["Enabled"] = false }, Outputs = [self, group] };
        var first = new ProjectEntity { ClassName = "logic_timer", X = 192, Y = 144, Properties = new() { ["targetname"] = "gate_b" } };
        var second = new ProjectEntity { ClassName = "logic_timer", X = 288, Y = 128, Properties = new() { ["targetname"] = "gate_a" },
            Outputs = [
                new() { Output = "Custom", Target = "!activator", Input = "CustomInput", Parameter = "Payload" },
                new() { Output = "", Target = "", Input = "" },
                new() { Output = "OnTimer", Target = "missing", Input = "Enable" }
            ] };
        project.Entities.AddRange([source, first, second]);
        ProjectStorage.Save(project, path);
        using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "outputs-history.json")));
        form.catalog = EditorCatalog.Load();
        _ = form.Handle;
        _ = form.outputTabs.Handle;
        _ = form.tabs.Handle;
        _ = form.propertyTabs.Handle;
        form.LoadProject(path);
        var document = form.document!;
        var grid = form.allOutputsGrid;
        Need(form.outputTabs.SelectedTab == form.diagnosticTab && form.allOutputsTab.Parent == form.outputTabs &&
            grid.Parent == form.allOutputsTab && grid.RowCount == 0, "All Outputs must be a lazy page beside diagnostics.");
        form.outputTabs.SelectedTab = form.allOutputsTab;
        _ = grid.Handle;
        string Cell(int row, DataGridViewColumn column) => grid[column.Index, row].Value?.ToString() ?? "";
        Need(grid.ReadOnly && grid.VirtualMode && grid.RowCount == 5, "Overview omitted an authored connection.");
        Need(Cell(0, form.allSourceColumn).Contains("unnamed") && Cell(0, form.allStatusColumn).Contains("Disabled") &&
            Cell(0, form.allMaxColumn) == "3", "Disabled or unnamed source metadata was lost.");
        Need(grid[form.allOnceColumn.Index, 1].Value is true && grid[form.allOverrideColumn.Index, 1].Value is true &&
            Cell(1, form.allStatusColumn).Contains("2 matches"), "Overview lost output flags or multi-target resolution.");
        Need(Cell(2, form.allStatusColumn).Contains("Runtime") && Cell(3, form.allStatusColumn).Contains("Incomplete") &&
            Cell(4, form.allStatusColumn).Contains("No match"), "Unresolved and runtime selectors are indistinguishable.");
        form.allOutputsSearch.Text = "pAyLoAd";
        Need(grid.RowCount == 1 && !form.allOutputsTarget.Enabled && Cell(0, form.allInputColumn) == "CustomInput",
            "Custom I/O or runtime target filtering failed.");
        form.allOutputsSearch.Text = "absent";
        Need(grid.RowCount == 0 && !form.allOutputsSource.Enabled && !form.allOutputsEdit.Enabled, "Empty filter left stale action targets.");
        form.allOutputsSearch.Text = "gate_b OnTimer";
        Need(grid.RowCount == 1 && Cell(0, form.allTargetColumn) == "gate_*", "Search did not include the resolved wildcard destinations.");
        form.allOutputsSearch.Text = source.Id.ToString();
        Need(grid.RowCount == 2, "Searching an unnamed source by ID failed.");
        grid.CurrentCell = grid[form.allInputColumn.Index, 1];
        form.SortAllOutputs(form.allDelayColumn.Index);
        Need(Cell(0, form.allDelayColumn) == "2" && form.CurrentAllOutput?.Output.Id == group.Id, "Delay sort was lexical or lost the selected connection.");
        form.SortAllOutputs(form.allDelayColumn.Index);
        Need(Cell(0, form.allDelayColumn) == "10" && form.CurrentAllOutput?.Output.Id == group.Id, "Descending sort lost the selected connection.");

        form.SortAllOutputs(form.allDelayColumn.Index);
        Need(form.allDelayColumn.HeaderCell.SortGlyphDirection == SortOrder.None && form.CurrentAllOutput?.Output.Id == group.Id,
            "Third click did not restore project order.");
        form.OpenSettings(false);
        form.ChooseSelectionTarget(SelectionTarget.Tiles);
        form.SelectTool(MapTool.Entity);
        form.entitiesItem.Checked = false;
        var key = new KeyEventArgs(Keys.Control | Keys.Enter);
        typeof(DataGridView).GetMethod("OnKeyDown", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .Invoke(grid, [key]);
        Need(key.SuppressKeyPress && form.Selected?.Id == first.Id && form.tabs.SelectedTab == form.entitiesTab &&
            form.propertyTabs.SelectedTab == form.propertiesTab && form.canvas.ShowEntities && form.canvas.Tool == MapTool.Select &&
            form.canvas.SelectionTarget == SelectionTarget.Automatic && form.selectAutomaticItem.Checked &&
            form.state.Text.StartsWith("Target 1 of 2", StringComparison.Ordinal),
            "Keyboard target navigation did not reveal the first match or left another tool active.");
        form.allOutputsTarget.PerformClick();
        Need(form.Selected?.Id == second.Id, "Repeated navigation did not visit the next wildcard match.");
        form.allOutputsSource.PerformClick();
        Need(form.Selected?.Id == source.Id && !document.Dirty, "Source navigation changed authored data.");
        form.AllOutputsDoubleClick(grid, new DataGridViewCellEventArgs(form.allParameterColumn.Index, 0));
        Need(form.outputs.IsCurrentCellInEditMode && form.outputs.EndEdit() && !document.Dirty &&
            document.Project.Entities.Single(e => e.Id == source.Id).Outputs[0].Parameter == null,
            "Inspecting a null parameter authored a blank value or created an undo entry.");
        form.AllOutputsDoubleClick(grid, new DataGridViewCellEventArgs(form.allInputColumn.Index, 1));
        Need(form.propertyTabs.SelectedTab == form.outputsTab && form.outputs.CurrentRow?.Tag is Guid id && id == group.Id &&
            form.outputs.EditingControl is InputChoiceControl, "Edit did not open the exact output in the target-aware inspector.");
        ((InputChoiceControl)form.outputs.EditingControl!).Text = "Disable";
        Need(form.outputs.EndEdit(), "Editing a connection from the overview failed.");
        Application.DoEvents();
        Need(document.Dirty && Cell(1, form.allInputColumn) == "Disable" && Cell(0, form.allInputColumn) == "Enable" &&
            form.CurrentAllOutput?.Output.Id == group.Id && Equals(form.outputs.CurrentRow?.Tag, group.Id) &&
            form.outputs.CurrentCellAddress.X == form.outputInputColumn.Index, "Deferred refresh edited the wrong connection or lost selection.");
        document.Undo();
        Application.DoEvents();
        Need(!document.Dirty && Cell(1, form.allInputColumn) == "Enable", "Undo did not refresh the overview.");
        document.Redo();
        Application.DoEvents();
        Need(Cell(1, form.allInputColumn) == "Disable", "Redo did not refresh the overview.");
        var before = form.allOutputRows;
        document.Paint("ForegroundLayout", 0, 0, 2);
        Application.DoEvents();
        Need(ReferenceEquals(before, form.allOutputRows), "Tile-only edits rebuilt all output rows.");
        form.outputTabs.SelectedTab = form.diagnosticTab;
        document.UpdateEntity(first.Id, e => e.Properties["targetname"] = "renamed");
        Application.DoEvents();
        Need(ReferenceEquals(before, form.allOutputRows), "Hidden overview did unnecessary work.");
        form.outputTabs.SelectedTab = form.allOutputsTab;
        Need(Cell(1, form.allStatusColumn).Contains("1 match"), "Reopening the overview did not re-resolve renamed targets.");
        document.RemoveEntity(source.Id);
        Application.DoEvents();
        Need(grid.RowCount == 0 && !form.allOutputsEdit.Enabled, "Deleting a source left stale rows.");
        document.Undo();
        Application.DoEvents();
        Need(grid.RowCount == 2, "Undo did not restore the filtered outputs.");
        document.Save();
        form.LoadProject(path);
        Need(form.allOutputsSearch.Text.Length == 0 && grid.RowCount == 5 && Cell(1, form.allInputColumn) == "Disable",
            "Reopening retained a stale view or lost the committed output.");

        // Opening an incomplete connection must not manufacture empty strings or a history entry.
        document = form.document!;
        var incompleteId = second.Outputs[1].Id;
        document.UpdateEntity(second.Id, e =>
        {
            var row = e.Outputs.Single(o => o.Id == incompleteId);
            row.Output = row.Target = row.Input = null!;
            row.Parameter = null;
        });
        document.Save();
        Application.DoEvents();
        form.allOutputsSearch.Text = incompleteId.ToString();
        EntityOutput Incomplete() => document.Project.Entities.Single(e => e.Id == second.Id).Outputs.Single(o => o.Id == incompleteId);
        Need(grid.RowCount == 1 && Cell(0, form.allStatusColumn) == "Incomplete", "Missing fields hid an authored output.");
        form.AllOutputsDoubleClick(grid, new DataGridViewCellEventArgs(form.allInputColumn.Index, 0));
        Need(form.outputs.IsCurrentCellInEditMode && form.outputs.EndEdit() && !document.Dirty &&
            Incomplete() is { Output: null, Target: null, Input: null, Parameter: null },
            "Opening an incomplete output rewrote untouched fields.");
        form.AllOutputsDoubleClick(grid, new DataGridViewCellEventArgs(form.allInputColumn.Index, 0));
        ((InputChoiceControl)form.outputs.EditingControl!).Text = "Enable";
        Need(form.outputs.EndEdit() && Incomplete() is { Output: null, Target: null, Input: "Enable", Parameter: null },
            "Repairing one field rewrote other incomplete values.");
        document.Undo();
        Application.DoEvents();
        Need(!document.Dirty && Incomplete().Input == null, "One Undo did not restore the incomplete output.");

        // Exact duplicate names and positions still represent distinct placements.
        var hidden = new ProjectEntity { ClassName = second.ClassName, X = second.X, Y = second.Y,
            Properties = new() { ["targetname"] = "gate_a", ["Visible"] = false } };
        var palette = new ProjectEntity { ClassName = "env_palette_animation", Properties = new() { ["StartEnabled"] = false },
            Outputs = [new() { Output = "OnEnabled", Target = "gate_a", Input = "Enable" }] };
        document.AddEntity(hidden);
        document.AddEntity(palette);
        document.Save();
        Application.DoEvents();
        form.tabs.SelectedTab = form.outlineTab;
        _ = form.outlineTree.Handle;
        form.outlineSearch.Text = form.allOutputsSearch.Text = "disabled @" + palette.Id.ToString("N");
        Need(grid.RowCount == 1 && form.outlineNodes.ContainsKey(palette.Id) && Cell(0, form.allStatusColumn).Contains("2 matches"),
            "The outline or output filter lost a source with StartEnabled off.");
        document.UpdateEntity(palette.Id, e => e.Properties["StartEnabled"] = true);
        Application.DoEvents();
        Need(grid.RowCount == 0 && form.outlineNodes.Count == 0 && !form.allOutputsTarget.Enabled,
            "Enabling the source left filtered navigation active.");
        document.Undo();
        Application.DoEvents();
        Need(grid.RowCount == 1 && form.outlineNodes.ContainsKey(palette.Id), "Undo did not restore the disabled source in both views.");
        form.allOutputsTarget.PerformClick();
        Need(form.Selected?.Id == second.Id, "The first matching target was skipped.");
        form.allOutputsTarget.PerformClick();
        Need(form.Selected?.Id == hidden.Id && Equals(form.outlineTree.SelectedNode?.Tag, hidden.Id) &&
            form.outlineNodes[hidden.Id].Text.Contains("[hidden]") && !document.Dirty,
            "A hidden duplicate target was merged, skipped or modified during navigation.");
        form.allOutputsTarget.PerformClick();
        Need(form.Selected?.Id == second.Id && !document.Dirty, "Target navigation did not wrap in placement order.");

        // An imported class alias follows its runtime schema, including forwarded replies.
        const string literal = "rack,&[north]+", similar = "rack_&[north]+";
        var reply = new EntityOutput { Output = "OnGetValue", Target = "!self", Input = "SetValue" };
        var counter = new ProjectEntity { ClassName = "Custom.Counter", X = 236, Y = 73, Outputs = [reply] };
        var neighbor = new ProjectEntity { ClassName = "logic_timer", Properties = new() { ["targetname"] = similar } };
        var direct = new EntityOutput { Output = "OnTimer", Target = literal, Input = "Enable" };
        var byClass = new EntityOutput { Output = "OnTimer", Target = "math_counter", Input = "Add" };
        var sender = new ProjectEntity { ClassName = "logic_timer", Properties = new() { ["parentname"] = literal },
            Outputs = [direct, byClass] };
        document.AddEntity(counter, new EntityClassDefinition { Name = counter.ClassName, RuntimeClass = "math_counter",
            Defaults = new() { ["TargetName"] = literal } });
        document.AddEntity(neighbor);
        document.AddEntity(sender);
        document.Save();
        Application.DoEvents();

        form.tabs.SelectedTab = form.outlineTab;
        form.outlineSearch.Text = literal;
        Need(form.outlineMatches.Count == 1 && Equals(form.outlineMatches[0].Tag, counter.Id),
            "A literal comma in an entity name became a separator in the outline.");
        form.outlineSearch.Text = "(236,73)";
        Need(form.outlineMatches.Count == 1 && Equals(form.outlineMatches[0].Tag, counter.Id),
            "A compact coordinate pair no longer finds the displayed position.");
        form.outlineSearch.Clear();
        form.allOutputsSearch.Text = "@" + reply.Id.ToString("N");
        Need(form.CurrentAllOutput?.Target.Kind == OutputTargetKind.Runtime && !form.allOutputsTarget.Enabled,
            "A forwarded reply on a class alias led back to the counter.");
        form.allOutputsSearch.Text = literal + "\u00A0OnTimer";
        Need(grid.RowCount == 2 && form.visibleOutputRows.All(row => row.Target.Matches.Single().Id == counter.Id) &&
            form.outlineNodes[sender.Id].Parent == form.outlineNodes[counter.Id],
            "The runtime class selector, literal target and startup parent disagree.");

        // Double-click before BeginInvoke can refresh the old match count.
        form.allOutputsSearch.Text = "@" + direct.Id.ToString("N");
        form.SelectEntity(counter.Id);
        var inspector = (EntityInspector)form.inspector.SelectedObject!;
        inspector.GetProperties()["targetname"]!.SetValue(inspector, "spare");
        void DoubleClickTarget() => form.AllOutputsDoubleClick(grid, new DataGridViewCellEventArgs(form.allTargetColumn.Index, 0));
        DoubleClickTarget();
        Need(form.Selected?.Id == sender.Id && !form.allOutputsTarget.Enabled &&
            Equals(form.outputs.CurrentRow?.Tag, direct.Id) && form.outputs.CurrentCellAddress.X == form.outputTargetColumn.Index &&
            form.outputs.IsCurrentCellInEditMode && form.outputs.EndEdit(),
            "A newly missing target did not open its own selector for editing.");
        document.Undo();
        DoubleClickTarget();
        Application.DoEvents();
        Need(!document.Dirty && form.Selected?.Id == counter.Id && form.propertyTabs.SelectedTab == form.propertiesTab &&
            form.outlineNodes[sender.Id].Parent == form.outlineNodes[counter.Id],
            "Undo restored a target, but double-click still opened the stale missing selector.");
        document.Redo();
        Application.DoEvents();
        Need(!form.allOutputsTarget.Enabled && form.outlineNodes[sender.Id].Parent == null &&
            form.outlineNodes[counter.Id].Text.Contains("spare"), "Redo retained a stale output target or parent.");
        document.Undo();
        Application.DoEvents();
    }
}
