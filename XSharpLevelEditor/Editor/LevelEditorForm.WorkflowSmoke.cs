using System.Drawing.Design;
using XSharp.Engine;
using XSharp.Engine.Entities;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunWorkflowSmoke(LevelEditorForm form, string root)
    {
        void Need(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        var document = form.document!;
        var counterDocument = LevelEditing.MapDocument.Open(document.FilePath);
        var counter = new LevelEditing.ProjectEntity { ClassName = "math_counter" };
        counter.Properties["startvalue"] = 7;
        counterDocument.AddEntity(counter);
        var counterView = new EntityInspector(counterDocument, counter.Id, form.Definition(counter)?.Schema);
        var counterFields = counterView.GetProperties();
        Need(counterFields["startvalue"] != null && counterFields["InitialValue"] == null,
            "An imported counter should show its initial value only once.");
        counterFields["startvalue"]!.SetValue(counterView, "9");
        var stored = counterDocument.Project.Entities.Single(e => e.Id == counter.Id).Properties;
        Need(stored["startvalue"]!.GetValue<int>() == 9 && !stored.ContainsKey("InitialValue"),
            "Editing an imported counter duplicated its initial value.");
        counterFields["startvalue"]!.ResetValue(counterView);
        Need(counterView.GetProperties()["InitialValue"] != null, "The canonical field should return after reset.");

        var compare = new LevelEditing.ProjectEntity { ClassName = "logic_compare" };
        var compareOutputs = form.Definition(compare)?.Schema?.Outputs.Select(output => output.Name).ToArray();
        Need(compareOutputs?.Count(name => name == "OnGreaterThan") == 1 &&
            !compareOutputs.Contains("OnGreaterThanValue"), "Comparison exposed a duplicate event name.");
        var multi = new LevelEditing.ProjectEntity { ClassName = "logic_multicompare" };
        counterDocument.AddEntity(multi);
        var multiView = new EntityInspector(counterDocument, multi.Id, form.Definition(multi)?.Schema);
        multiView.GetProperties()["ShouldCompareToValue"]!.SetValue(multiView, true);
        Need(counterDocument.Project.Entities.Single(e => e.Id == multi.Id).Properties["ShouldCompareToValue"]!.GetValue<bool>(),
            "Multi-compare did not persist its reference mode.");

        var gate = new LevelEditing.ProjectEntity { ClassName = "env_global" };
        counterDocument.AddEntity(gate);
        var gateSchema = form.Definition(gate)?.Schema;
        Need(gateSchema?.Inputs.Any(i => i.Name == "AddToCounter") == true &&
            gateSchema.Outputs.Any(o => o.Name == "Counter"), "Missing global counter routing.");
        var gateView = new EntityInspector(counterDocument, gate.Id, gateSchema);
        gateView.GetProperties()["GlobalState"]!.SetValue(gateView, "power");
        gateView.GetProperties()["InitializeOnSpawn"]!.SetValue(gateView, true);
        var gateData = counterDocument.Project.Entities.Single(e => e.Id == gate.Id).Properties;
        Need(gateData["GlobalState"]!.GetValue<string>() == "power" && gateData["InitializeOnSpawn"]!.GetValue<bool>(),
            "Global state settings were not stored.");
        var startup = new LevelEditing.ProjectEntity { ClassName = "logic_auto" };
        var activationOutputs = form.Definition(startup)?.Schema?.Outputs.Select(o => o.Name).ToArray();
        Need(activationOutputs?.Contains("OnMapSpawn") == true && activationOutputs.Contains("OnLoadGame") &&
            activationOutputs.Contains("OnMapTransition"), "Missing map activation outputs.");

        var router = new LevelEditing.ProjectEntity { ClassName = "logic_case" };
        counterDocument.AddEntity(router);
        var caseSchema = form.Definition(router)?.Schema;
        Need(caseSchema?.Inputs.Any(i => i.Name == "PickRandomShuffle") == true &&
            caseSchema.Outputs.Any(o => o.Name == "OnCase16"), "Missing logic_case inputs or outputs.");
        var caseView = new EntityInspector(counterDocument, router.Id, caseSchema);
        caseView.GetProperties()["Case16"]!.SetValue(caseView, "Exit");
        Need(counterDocument.Project.Entities.Single(e => e.Id == router.Id).Properties["Case16"]!.GetValue<string>() == "Exit",
            "The final logic_case label was not stored as text.");

        var timer = document.Project.Entities.First(e => e.ClassName == "logic_timer");
        var view = new EntityInspector(document, timer.Id, form.Definition(timer)?.Schema);
        var fields = view.GetProperties();
        System.Text.Json.Nodes.JsonObject Values() => document.Project.Entities.Single(e => e.Id == timer.Id).Properties;
        var boolean = fields["Respawnable"]!;
        Need(boolean.PropertyType == typeof(bool) && boolean.Converter.GetStandardValuesSupported(), "Unset boolean is not a typed dropdown.");
        Need(boolean.Converter.GetStandardValues()!.Cast<object>().Contains(true) && boolean.Converter.GetStandardValues()!.Cast<object>().Contains(false), "Boolean choices do not contain True/False.");
        boolean.SetValue(view, true);
        Need(Values()["Respawnable"]!.GetValue<bool>(), "Boolean dropdown saved text instead of a JSON boolean.");
        boolean.SetValue(view, false);
        Need(!Values()["Respawnable"]!.GetValue<bool>(), "False did not persist.");
        boolean.ResetValue(view);
        Need(!Values().ContainsKey("Respawnable"), "Reset did not restore the unset default.");
        var choice = fields["TouchingKind"]!;
        Need(choice.PropertyType == typeof(TouchingKind) && choice.Converter.GetStandardValuesSupported()
            && choice.Converter.GetStandardValues()!.Cast<object>().Contains(TouchingKind.BOX), "Unset enum is not a typed dropdown.");
        var flags = fields["SpawnOnlyOnDirection"]!;
        Need(flags.GetEditor(typeof(UITypeEditor)) is FlagsEnumEditor { } flagsEditor
            && flagsEditor.GetEditStyle() == UITypeEditorEditStyle.DropDown, "Flags property has no checkbox dropdown editor.");
        using (var checks = new FlagsEnumEditor.FlagChoices(typeof(Direction), (Direction)128))
        {
            Need(!checks.HasChanges, "Opening a flag editor should not create an override.");
            int Index(string name) => checks.Items.IndexOf(name);
            checks.SetItemChecked(Index(nameof(Direction.LEFT)), true);
            checks.SetItemChecked(Index(nameof(Direction.UP)), true);
            Need((Direction)checks.Value == ((Direction)128 | Direction.LEFT | Direction.UP), "Checking named flags discarded unknown imported bits.");
            Need(checks.HasChanges, "Flag changes were not recognized.");
            checks.SetItemChecked(Index(nameof(Direction.LEFT)), false);
            Need((Direction)checks.Value == ((Direction)128 | Direction.UP), "Unchecking a flag removed unrelated bits.");
            checks.SetItemChecked(Index(nameof(Direction.NONE)), true);
            Need((Direction)checks.Value == Direction.NONE, "None did not clear all flags.");
            checks.SetItemChecked(Index(nameof(Direction.BOTH)), true);
            Need(checks.GetItemChecked(Index(nameof(Direction.LEFT))) && checks.GetItemChecked(Index(nameof(Direction.DOWN))), "Composite flags did not synchronize individual checks.");
        }
        flags.SetValue(view, Direction.LEFT | Direction.UP);
        Need((Direction)flags.GetValue(view)! == (Direction.LEFT | Direction.UP), "Flag choices did not round-trip through the entity document.");
        flags.ResetValue(view);

        form.SelectEntity(timer.Id);
        for (int column = 0; column < 4; column++)
        {
            form.outputs.CurrentCell = form.outputs.Rows[0].Cells[column];
            Need(form.outputs.BeginEdit(false), "Output dropdown could not begin editing.");
            var combo = form.outputs.EditingControl as InputChoiceControl;
            Need(combo != null && combo.DropDownStyle == ComboBoxStyle.DropDown && combo.DropDownWidth <= DropDownSizing.MaximumWidth, "Output column has no bounded editable dropdown.");
            if (column == 0) Need(combo!.Items.Contains("OnTimer"), "Output dropdown does not contain the entity's available outputs.");
            form.outputs.EndEdit();
        }
        using (var combo = new InputChoiceControl())
        {
            combo.SetChoices(["Short", new string('W', 100)]);
            Need(combo.DropDownWidth == 250, "Long dropdown content was not capped at 250 pixels.");
            combo.SetChoices(["One", "MediumLengthChoice"]);
            Need(combo.DropDownWidth >= TextRenderer.MeasureText("MediumLengthChoice", combo.Font).Width, "Dropdown width truncates a normal item.");
        }
        Need(form.SaveProject(false), "Saving the current project failed.");
        var savedRecents = form.recentProjects.Read();
        Need(savedRecents[0] == document.FilePath && form.recentProjectsMenu.DropDownItems.OfType<ToolStripMenuItem>().Any(m => m.Tag as string == document.FilePath), "Saved project was not added to the recent-project menu.");
        string historyFile = Path.Combine(root, "mru-isolated.json");
        var history = new RecentProjectStore(historyFile);
        for (int i = 0; i < 12; i++) history.Record(Path.Combine(root, $"{i}.xproject"));
        history.Record(document.FilePath);
        history.Record(document.FilePath.ToUpperInvariant());
        var reloaded = new RecentProjectStore(historyFile).Read();
        Need(reloaded.Count == RecentProjectStore.Limit && reloaded.Count(p => p.Equals(document.FilePath, StringComparison.OrdinalIgnoreCase)) == 1, "Recent project order/limit/dedup did not persist.");
        using (var reopened = new LevelEditorForm(null, new RecentProjectStore(historyFile)))
        {
            Need(reopened.recentProjectsMenu.Enabled && reopened.recentProjectsMenu.DropDownItems.OfType<ToolStripMenuItem>().Any(i => i.Tag is string && !i.Enabled), "Missing recent projects should remain listed but disabled.");
        }
        history.Clear(); Need(new RecentProjectStore(historyFile).Read().Count == 0, "Recent project clear did not persist.");
    }
}
