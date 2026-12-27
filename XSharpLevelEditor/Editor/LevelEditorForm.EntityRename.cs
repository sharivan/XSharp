using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private void InitializeEntityRename()
    {
        Guid? pending = null;
        bool emptySpace = false;
        Guid? Selection(object? sender) => sender == outlineTree ? outlineTree.SelectedNode?.Tag as Guid? :
            sender == entityList ? (entityList.SelectedItem as EntityChoice)?.Id : null;
        void Open(Guid id) => RenameEntity(id, dialog => dialog.ShowDialog(this));

        var rename = MenuAction("&Rename and update references...", Keys.None, (_, _) =>
        {
            if (pending is Guid id) Open(id);
        });
        rename.ShortcutKeyDisplayString = "F2";
        entityRenameMenu.Items.Add(rename);
        entityRenameMenu.Opening += (_, e) =>
        {
            pending = Selection(entityRenameMenu.SourceControl);
            e.Cancel = emptySpace || !pending.HasValue || document == null;
            emptySpace = false;
        };
        // A context click on blank space must never act on the previous row.
        outlineTree.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Right) return;
            var node = outlineTree.GetNodeAt(e.Location);
            emptySpace = node == null;
            if (node != null) outlineTree.SelectedNode = node;
        };
        entityList.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Right) return;
            int row = entityList.IndexFromPoint(e.Location);
            emptySpace = row < 0;
            if (row >= 0) entityList.SelectedIndex = row;
        };
        void RenameKeyDown(object? sender, KeyEventArgs e)
        {
            emptySpace = false;
            if (e.KeyData != Keys.F2 || Selection(sender) is not Guid id) return;
            e.SuppressKeyPress = true;
            Safe(() => Open(id));
        }
        // All Outputs already uses F2 to edit a connection. Keep this binding local.
        outlineTree.KeyDown += RenameKeyDown;
        entityList.KeyDown += RenameKeyDown;
    }

    private void RenameEntity(Guid id, Func<RenameEntityForm, DialogResult> prompt)
    {
        if (document == null || !document.Project.Entities.Any(e => e.Id == id)) return;
        var source = document;
        var plan = new EntityRenamePlan(source, id, entity => Definition(entity)?.Schema);
        using var dialog = new RenameEntityForm(plan);
        if (prompt(dialog) != DialogResult.OK || document != source) return;

        plan.Apply(dialog.NewName);
        RefreshDocument();
        SelectEntity(id); // Keep the same placement visible even when the old name was the filter.
        state.Text = $"Updated the target name to '{dialog.NewName}'. Use Edit > Undo to restore the original links.";
    }
}
