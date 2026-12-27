using System.Reflection;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunToolboxSmoke(IReadOnlyList<CatalogItem> items, string projectPath)
    {
        static void Need(bool ok, string message) { if (!ok) throw new InvalidOperationException("Toolbox: " + message); }
        static void Event(Control control, string name, EventArgs args) =>
            control.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(control, [args]);
        static void Key(Control control, Keys key)
        {
            var args = new KeyEventArgs(key);
            Event(control, "OnKeyDown", args);
            Need(args.Handled && args.SuppressKeyPress, $"unhandled {key} in {control.Name}.");
        }

        using var form = new LevelEditorForm(null, new RecentProjectStore(projectPath + ".toolbox-recent.json"));
        form.catalog = items;
        form.FilterCatalog();
        Need(form.catalogList.Items.Count == items.Count, "the first load did not populate the list.");
        form.FilterCatalog();
        var groups = form.catalogTools.Items.OfType<ToolStripSplitButton>().ToArray();
        var commands = groups.SelectMany(root => root.DropDownItems.OfType<ToolStripMenuItem>())
            .SelectMany(group => group.DropDownItems.OfType<ToolStripMenuItem>())
            .Where(command => command.Tag is CatalogItem).ToArray();
        Need(groups.Select(button => button.Text).SequenceEqual(items.Select(item => item.Group.Split('/')[0]).Distinct()),
            "the toolbar did not follow the catalog roots.");
        Need(commands.All(command => command.Image != null) && commands.Select(command => (CatalogItem) command.Tag!)
            .OrderBy(item => item.ClassName).SequenceEqual(items.OrderBy(item => item.ClassName)),
            "every component should appear once with an icon.");

        _ = form.tabs.Handle;
        form.viewToolboxItem.PerformClick();
        Need(form.tabs.SelectedTab == form.catalogTab && form.viewToolboxItem.ShortcutKeys == (Keys.Control | Keys.Alt | Keys.X),
            "View did not open the toolbox.");
        form.catalogSearch.Text = "  x1  RIDE armor ";
        var matches = form.catalogList.Items.Cast<CatalogItem>().Select(c => c.ClassName).ToHashSet();
        Need(matches.Contains("vehicle_ride_armor") && matches.Contains("boss_ride_armor_vile"),
            "search must preserve matching components from different groups.");
        form.catalogSearch.Text += "vEhIcLe";
        Need(form.catalogList.Items.Count == 1 && form.catalogList.SelectedItem is CatalogItem { ClassName: "vehicle_ride_armor" },
            "case-insensitive category and name search failed for " + form.catalogCategory.SelectedItem + " with " + form.catalogList.Items.Count + " matches: " +
                string.Join(", ", form.catalogList.Items.Cast<CatalogItem>().Take(8).Select(c => c.ClassName + " " + c.Group)));
        Key(form.catalogSearch, Keys.Enter);
        Need(form.canvas.Tool == MapTool.Select, "placement was armed without a project.");

        form.LoadProject(projectPath);
        var document = form.document!;
        var canvas = form.canvas;
        _ = form.viewportTabs.Handle;
        form.viewportTabs.SelectedTab = form.backgroundView;
        Need(canvas.IsBackground, "could not exercise background navigation.");
        Key(form.catalogSearch, Keys.Enter);
        Need(!canvas.IsBackground && canvas.Tool == MapTool.Entity && canvas.Cursor == Cursors.Cross && form.toolEntity.Checked && !document.Dirty,
            "Enter should arm foreground placement without making any edits.");
        Need(!form.DispatchCanvasShortcut(Keys.Escape, false) && form.DispatchCanvasShortcut(Keys.Escape, true)
            && canvas.Tool == MapTool.Select && form.catalogPointer.Checked, "Escape was not scoped to canvas placement.");

        groups.Single(button => button.Text == "Engine").PerformButtonClick();
        Need(form.catalogList.Items.Count > 0 && form.catalogList.Items.Cast<CatalogItem>().All(c => c.Group.StartsWith("Engine/")),
            "the category button did not reset the search and filter its descendants.");
        form.catalogSearch.Text = "logic timer";
        _ = form.catalogList.Handle;
        var row = form.catalogList.GetItemRectangle(0);
        using (var surface = new Bitmap(400, row.Height))
        using (var graphics = System.Drawing.Graphics.FromImage(surface))
        {
            foreach (int width in new[] { 20, surface.Width })
                Event(form.catalogList, "OnDrawItem", new DrawItemEventArgs(graphics, form.catalogList.Font,
                    new Rectangle(0, 0, width, row.Height), 0, DrawItemState.Selected));
        }
        void Click(MouseButtons button, int y) => Event(form.catalogList, "OnMouseClick", new MouseEventArgs(button, 1, 4, y, 0));
        Click(MouseButtons.Right, row.Top + 2);
        Click(MouseButtons.Left, row.Bottom + 2);
        Need(canvas.Tool == MapTool.Select, "a right click or empty row armed placement.");
        Click(MouseButtons.Left, row.Top + 2);
        Need(canvas.Tool == MapTool.Entity && form.catalogList.SelectedItem is CatalogItem { ClassName: "logic_timer" },
            "one click on the first, already highlighted entry did not arm placement.");
        form.catalogSearch.Text = "no-such-component";
        Key(form.catalogSearch, Keys.Enter);
        Need(form.catalogList.Items.Count == 0 && canvas.Tool == MapTool.Select && !document.Dirty,
            "a hidden selection was still armed.");

        form.ChooseSelectionTarget(SelectionTarget.Tiles);
        canvas.ViewAt(0, 0);
        var tile = new MouseEventArgs(MouseButtons.Left, 1, 64, 64, 0);
        Event(canvas, "OnMouseDown", tile);
        Event(canvas, "OnMouseUp", tile);
        Need(!canvas.Selection.IsEmpty, "the pre-placement tile selection was not established.");
        form.entitiesItem.Checked = false;
        commands.Single(c => c.Tag is CatalogItem { ClassName: "vehicle_ride_armor" }).PerformClick();
        Need(canvas.Tool == MapTool.Entity && form.catalogList.SelectedItem is CatalogItem { ClassName: "vehicle_ride_armor" },
            "the menu command did not reveal and arm its class.");
        canvas.ViewAt(0, 0);
        int x = (int) (canvas.Offset.X + 139 * canvas.Zoom), y = (int) (canvas.Offset.Y + 69 * canvas.Zoom);
        Event(canvas, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, x, y, 0));
        Event(canvas, "OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, x, y, 0));
        Need(form.Selected is { ClassName: "vehicle_ride_armor", X: 136, Y: 64 } && canvas.Tool == MapTool.Select
            && document.Project.EntityClasses.Single(c => c.Name == "vehicle_ride_armor").Defaults["subid"]?.ToString() == "1",
            "map placement lost snapping, selection, the adapter definition or the single-use tool.");
        Need(canvas.ShowEntities && canvas.Selection.IsEmpty && canvas.SelectionTarget == SelectionTarget.Automatic &&
            form.selectAutomaticItem.Checked, "placing a component left it hidden or kept a stale tile selection.");
        form.DispatchCanvasShortcut(Keys.Delete, true);
        Need(document.Project.Entities.Count == 0, "Delete after placement targeted tiles instead of the new component.");
        document.Undo();
        Need(document.Project.Entities.Count == 1, "undo did not restore the deleted component.");
        document.Undo();
        Need(!document.Dirty && document.Project.Entities.Count == 0 && document.Project.EntityClasses.All(c => c.Name != "vehicle_ride_armor"),
            "undo did not remove the entity and its class in one step.");

        form.catalogAll.PerformClick();
        Need(form.catalogList.Items.Count == items.Count, "All did not restore the full catalog.");
        Key(form.catalogList, Keys.Enter);
        Need(canvas.Tool == MapTool.Entity, "Enter on the list did not arm its selected class.");
        form.catalogPointer.PerformClick();
        Need(canvas.Tool == MapTool.Select && !document.Dirty, "the pointer did not cancel placement.");
        form.tabs.SelectedTab = form.entitiesTab;
        form.toolEntity.PerformClick();
        Need(form.tabs.SelectedTab == form.catalogTab && canvas.Tool == MapTool.Entity, "the main Entity tool lost the selection.");
        form.catalogSearch.Text = "timer";
        Key(form.catalogSearch, Keys.Escape);
        Need(form.catalogList.Items.Count == items.Count && canvas.Tool == MapTool.Select && !document.Dirty,
            "clearing search did not restore the list or changed the project.");
        Key(form.catalogList, Keys.Enter);
        form.LoadProject(projectPath);
        Need(form.canvas.Tool == MapTool.Select && form.catalogPointer.Checked && !form.document!.Dirty,
            "an armed component survived opening a different document.");
    }
}
