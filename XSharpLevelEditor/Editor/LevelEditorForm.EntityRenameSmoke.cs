using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunEntityRenameSmoke(string root, IReadOnlyList<CatalogItem> catalog)
    {
        static void Need(bool value, string message)
        {
            if (!value) throw new InvalidOperationException(message);
        }

        string path = Path.Combine(root, "EntityRename.xproject");
        ProjectTemplate.Create(path);
        var project = ProjectStorage.Load(path);
        var owner = new ProjectEntity { ClassName = "logic_timer", Properties = new() { ["targetname"] = "gate_a" } };
        var child = new ProjectEntity
        {
            ClassName = "logic_timer",
            Properties = new() { ["targetname"] = "switch", ["parentname"] = "GATE_A" },
            Outputs = [
                new() { Output = "OnTimer", Target = "gate_a", Input = "Enable" },
                new() { Output = "OnTimer", Target = "!self", Input = "SetParent", Parameter = "gate_a" },
                new() { Output = "OnTimer", Target = "gate_*", Input = "Disable" }
            ]
        };
        project.Entities.AddRange([owner, child]);
        ProjectStorage.Save(project, path);
        using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "rename-recent.json")));
        form.catalog = catalog;
        _ = form.tabs.Handle;
        _ = form.outputTabs.Handle;
        form.LoadProject(path);
        form.tabs.SelectedTab = form.outlineTab;
        form.outputTabs.SelectedTab = form.allOutputsTab;
        _ = form.outlineTree.Handle;
        _ = form.allOutputsGrid.Handle;
        form.SelectEntity(owner.Id);
        var doc = form.document!;
        Need(form.outlineTree.ContextMenuStrip != null && form.entityList.ContextMenuStrip == form.outlineTree.ContextMenuStrip &&
            form.outlineTree.ContextMenuStrip.Items.Count != 0, "The safe rename is not reachable from both entity views.");
        using (var designer = new RenameEntityForm())
            Need(designer.Controls.Count > 0 && designer.CancelButton is Button { DialogResult: DialogResult.Cancel },
                "The rename designer or Cancel button is not initialized.");

        form.RenameEntity(owner.Id, dialog =>
        {
            Need(dialog.NewName == "gate_a" && !dialog.CanRename && dialog.ReferenceCount == 3,
                "Rename preview missed an output, input parameter or parent.");
            dialog.NewName = "switch";
            Need(!dialog.CanRename, "Rename allowed an existing target name.");
            dialog.NewName = "blocked";
            Need(!dialog.CanRename, "Rename would silently break a wildcard.");
            dialog.NewName = "gate_b";
            Need(dialog.CanRename && !doc.Dirty, "Preview edited the map or blocked a safe name.");
            return DialogResult.Cancel;
        });
        Need(!doc.Dirty && !doc.CanUndo && form.Selected?.TargetName == "gate_a", "Cancel published a rename.");

        form.outlineSearch.Text = "gate_a";
        form.RenameEntity(owner.Id, dialog => { dialog.NewName = "gate_b"; return DialogResult.OK; });
        bool ViewsAgree(string name)
        {
            var selected = form.outlineNodes[owner.Id];
            return form.Selected?.Id == owner.Id && form.Selected.TargetName == name &&
                form.outlineTree.SelectedNode == selected && selected.Text.Contains(name) && form.outlineNodes[child.Id].Parent == selected &&
                form.visibleOutputRows.Length == 3 && form.visibleOutputRows[0].Output.Target == name &&
                form.visibleOutputRows[0].Target.Matches.Single().Id == owner.Id && form.visibleOutputRows[1].Output.Parameter == name &&
                form.visibleOutputRows[2].Output.Target == "gate_*" && form.visibleOutputRows[2].Target.Matches.Single().Id == owner.Id;
        }
        Need(ViewsAgree("gate_b") && doc.CanUndo, "Rename did not refresh the outline and All Outputs together.");
        doc.Undo();
        form.RefreshDocument();
        Need(ViewsAgree("gate_a") && !doc.Dirty && !doc.CanUndo, "Rename required more than one undo.");
        doc.Redo();
        form.RefreshDocument();
        Need(ViewsAgree("gate_b"), "Redo broke the renamed connections.");

        var inspector = (EntityInspector)form.inspector.SelectedObject!;
        inspector.GetProperties()["targetname"]!.SetValue(inspector, "manual");
        form.RefreshDocument();
        Need(form.Selected?.TargetName == "manual" && form.visibleOutputRows[0].Output.Target == "gate_b" &&
            form.outlineNodes[child.Id].Parent == null, "Ordinary property editing opted into the safe rename.");
        doc.Undo();
        form.RefreshDocument();
        doc.Save();
        var reopened = ProjectStorage.Load(path);
        Need(reopened.Entities[0].TargetName == "gate_b" && reopened.Entities[1].Properties["parentname"]!.ToString() == "gate_b" &&
            reopened.Entities[1].Outputs[0].Target == "gate_b" && reopened.Entities[1].Outputs[1].Parameter == "gate_b",
            "Save and reopen dropped a renamed link.");
    }
}
