using System.Text.Json;
using XSharp.Engine.IO;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    /// <summary>Runs production UI bindings and persistence on the STA thread, without game devices.</summary>
    internal static string RunSmoke()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-editor-smoke-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            void Need(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
            using (var textDesigner = new TextAssetForm()) using (var resourceDesigner = new ResourceEditorForm()) using (var terrainDesigner = new TerrainEditorForm())
            { Need(resourceDesigner.Controls.Count != 0 && terrainDesigner.Controls.Count != 0 && textDesigner.Controls.Count != 0, "Parameterless designer construction failed."); }
            string path = Path.Combine(root, "Source.xproject"); ProjectTemplate.Create(path, "Editor smoke", 32, 16);
            using var form = new LevelEditorForm(); form.catalog = EditorCatalog.Load(); form.FilterCatalog(); form.LoadProject(path);
            var document = form.document!;
            Need(form.catalog.Count > 200, "Catalog misses installed content.");
            Need(EntitySchema.BuiltinClassNames.All(n => form.catalog.Any(c => c.ClassName == n)), "A built-in class is missing.");
            Need(form.catalog.Any(c => c.Name.Contains("RideArmor") && c.Defaults["subid"]?.ToString() == "1"), "Neutral Ride Armor placement is missing.");
            form.catalogCategory.SelectedItem = "Engine/Logic"; Need(form.catalogList.Items.Cast<CatalogItem>().All(c => c.Group == "Engine/Logic"), "Entity category filtering failed.");
            form.tileCategory.SelectedItem = "Interaction/Ladders"; Need(form.visibleTiles.SequenceEqual(new[] { 2, 3 }), "Tile category filtering lost native map IDs.");
            form.tileCategory.SelectedItem = "All tiles";
            document.BeginStroke(); document.Line("ForegroundLayout", 1, 2, 6, 2, 2); document.EndStroke();
            Need(document.Project.Layers[0].Cells[2 * 32 + 5] == 2, "Paint did not modify the source.");
            document.Undo(); Need(!document.Dirty, "Undo did not recover the saved revision."); document.Redo();
            form.catalogList.SelectedItem = form.catalog.Single(c => c.Name == "logic_timer"); form.PlaceEntity(new(128, 64)); form.RefreshDocument();
            var timer = form.Selected!; Need(timer.ClassName == "logic_timer", "Catalog placement failed.");
            var inspector = new EntityInspector(document, timer.Id, form.Definition(timer)?.Schema);
            inspector.GetProperties()["Interval"]!.SetValue(inspector, "41"); inspector.GetProperties()["targetname"]!.SetValue(inspector, "smoke_timer");
            inspector.GetProperties()["X"]!.SetValue(inspector, 160d);
            Need(document.Project.Entities.Single(e => e.Id == timer.Id).Properties["Interval"]!.GetValue<int>() == 41, "Property binding did not persist a typed integer.");
            form.SelectEntity(timer.Id); form.AddOutput(); form.RefreshDocument();
            Need(form.outputs.Rows.Count == 1, "Output row did not synchronize.");
            form.outputs.Rows[0].Cells[0].Value = "OnTimer"; form.outputs.Rows[0].Cells[1].Value = "!self"; form.outputs.Rows[0].Cells[2].Value = "Disable"; form.outputs.Rows[0].Cells[4].Value = "0.25"; form.outputs.Rows[0].Cells[5].Value = true;
            form.OutputEdited(form.outputs, new DataGridViewCellEventArgs(2, 0));
            form.outputs.CurrentCell = form.outputs.Rows[0].Cells[2]; Need(form.outputs.BeginEdit(false), "Input cell did not enter edit mode.");
            var choices = form.outputs.EditingControl as InputChoiceControl; Need(choices != null && choices.DropDownStyle == ComboBoxStyle.DropDown && choices.Items.Contains("Increment"), "Inputs are not an editable target-aware dropdown.");
            choices!.Text = "MyCustomInput"; Need(form.outputs.EndEdit(), "Custom input could not be committed.");
            Need(document.Project.Entities.Single().Outputs.Single().Input == "MyCustomInput", "An input outside the suggestion list was rejected.");
            document.UpdateEntity(timer.Id, e => e.Outputs[0].Input = "Disable");
            document.Save(); string copy = Path.Combine(root, "SavedAs.xproject"); document.Save(copy);
            var reopened = MapDocument.Open(copy); Need(!reopened.Dirty, "Reopened source is dirty.");
            var saved = reopened.Project.Entities.Single(); Need(saved.X == 160 && saved.Outputs.Single().Delay == .25 && saved.Outputs.Single().Once, "Entity/output persistence failed.");
            string runtime = Path.Combine(root, "Compiled.xlevel"); reopened.Build(runtime);
            using var input = File.OpenRead(runtime); LevelPackage.Read(input).ValidateForRuntime();
            using (var resources = new ResourceEditorForm(reopened.Assets, reopened.Project.Layers[0].Tilemap, 1))
            {
                foreach (var pair in resources.Result) reopened.Assets[pair.Key] = pair.Value;
                ProjectCompiler.Compile(reopened.Project, reopened.Assets);
            }
            string library = Path.Combine(AppContext.BaseDirectory, "Assets/Tiles/Dev/DevTiles.xtileset.json");
            var dev = TileDefinitions.Load(library); var devResources = dev.ReadResources(library); var devPreview = new TilemapPreview(devResources, dev.Tilemap);
            Need(devPreview.Count == 16 && dev.Notices.Count == 2, "The bundled dev library is incomplete.");
            using (var sourceImage = new Bitmap(Path.Combine(AppContext.BaseDirectory, "Assets/Tiles/Dev/Source/demo_tileset.png")))
                for (int map = 0; map < 16; map++)
                {
                    var actual = devPreview.Pixels(map);
                    for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++)
                    {
                        uint expected = unchecked((uint)sourceImage.GetPixel(map % 4 * 16 + x, map / 4 * 16 + y).ToArgb());
                        Need(actual[y * 16 + x] == ((expected >> 24) == 0 ? 0 : expected), "Dev tile colors/alpha changed during indexed conversion.");
                    }
                }
            form.ImportTileDefinitions(library); Need(document.Assets.ContainsKey(dev.Notices[0]) && form.tilemaps.Items.Contains(dev.Tilemap), "Bundled library import dropped notices or tile-set selection.");
            document.Undo(); Need(!document.Assets.ContainsKey(dev.Notices[0]), "Library import was not undoable."); document.Redo(); document.Build(Path.Combine(root, "WithDevTiles.xlevel"));
            using var bitmap = new Bitmap(form.Width, form.Height); form.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
            form.SelectEntity(null); document.Save(); // Disposal must not show an unsaved-work prompt.
            return $"Passed: {form.catalog.Count} catalog entries, entity/tile category filters, neutral subtype, pencil/history, entity placement, typed PropertyGrid edits, editable input dropdown/custom names, output-grid edits, Save/Save As/reopen/runtime preflight, resource dialogs/full-form painting, sixteen dev tiles pixel/alpha equivalence, bundled library import/undo/redo/build with notices. No engine/audio/render devices were initialized.";
        }
        finally
        {
            string target = Path.GetFullPath(root), temp = Path.GetFullPath(Path.GetTempPath());
            if (!target.StartsWith(temp, StringComparison.OrdinalIgnoreCase) || !Path.GetFileName(target).StartsWith("xsharp-editor-smoke-")) throw new IOException("Unexpected smoke cleanup directory.");
            Directory.Delete(target, true);
        }
    }
}
