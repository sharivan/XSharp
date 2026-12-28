using System.ComponentModel;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunSpriteAnimationInspectorSmoke(string root, IReadOnlyList<CatalogItem> items)
    {
        static void Need(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException("Sprite animation inspector: " + message);
        }
        static string[] Choices(PropertyDescriptor field)
        {
            Need(field.Converter.GetStandardValuesSupported() && field.Converter.GetStandardValuesExclusive(),
                field.Name + " is not a dropdown.");
            return field.Converter.GetStandardValues()!.Cast<string>().ToArray();
        }

        string folder = Directory.CreateDirectory(Path.Combine(root, "SpriteInspector")).FullName;
        string path = Path.Combine(folder, "Props.xproject");
        ProjectTemplate.Create(path, "Props", 32, 16);
        using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(folder, "recent.json")));
        form.catalog = items;
        form.FilterCatalog();
        form.LoadProject(path);
        form.catalogCategory.SelectedItem = "Engine/Objects";
        form.catalogSearch.Text = "aseprite animation xanim";
        Need(form.catalogList.Items.Count == 1 && form.catalogList.SelectedItem is CatalogItem { ClassName: "prop_sprite" },
            "the animation component is not discoverable in Engine/Objects.");
        form.PlaceEntity(new(64, 80));
        var doc = form.document!;
        var inspector = (EntityInspector) form.inspector.SelectedObject!;
        var fields = inspector.GetProperties();
        var layer = fields["Layer"]!;
        Need(layer.PropertyType == typeof(SpriteLayerMode) && layer.Converter.GetStandardValuesExclusive()
            && !layer.CanResetValue(inspector), "missing sprite layer dropdown");
        layer.SetValue(inspector, SpriteLayerMode.BehindHighTiles);
        Need(layer.CanResetValue(inspector) && Current().Properties["Layer"]!.GetValue<int>() == 0,
            "the explicit low plane was lost");
        layer.ResetValue(inspector);
        Need(!Current().Properties.ContainsKey("Layer"), "reset left an authored layer behind");
        var asset = fields["AnimationAsset"]!;
        var tag = fields["AnimationTag"]!;
        ProjectEntity Current() => doc.Project.Entities.Single();
        Need(Current().ClassName == "prop_sprite" && asset.Category == "Animation" && tag.Category == "Animation"
            && Choices(asset).Length == 0 && Choices(tag).Length == 0 && !asset.CanResetValue(inspector)
            && !Current().Properties.ContainsKey("AnimationAsset") && !Current().Properties.ContainsKey("AnimationTag"),
            "a blank legacy prop was changed or its properties were missing.");

        // Attach after the descriptors exist. Both lists must follow the live document.
        string Attach(string name, params string[] tags)
        {
            string file = Path.Combine(folder, name + ".xanim");
            var manifest = new SpriteAnimationManifest(name + ".png", 1, 1, [new SpriteAnimationFrame(0, 0, 80, 0, 0)],
                tags.Select(t => new SpriteAnimationTag(t, 0, 0)).ToArray());
            File.WriteAllBytes(file, manifest.ToUtf8Bytes());
            using (var bitmap = new Bitmap(1, 1))
                bitmap.Save(Path.ChangeExtension(file, ".png"), System.Drawing.Imaging.ImageFormat.Png);
            SpriteAnimationAssets.Attach(doc, file);
            return "animations/" + name + ".xanim";
        }
        string blink = Attach("Blink", "Waiting", "Flash");
        string plain = Attach("Plain");
        Need(Choices(asset).SequenceEqual(new[] { blink, plain }), "the choices should contain only attached manifests.");
        doc.Undo();
        Need(Choices(asset).SequenceEqual(new[] { blink }), "an undone attachment remained selectable.");
        doc.Redo();

        fields["targetname"]!.SetValue(inspector, "decoration");
        asset.SetValue(inspector, blink.ToUpperInvariant());
        var attachedFields = inspector.GetProperties();
        Need(attachedFields["CurrentAnimationName"] == null && attachedFields["CurrentAnimationIndex"] == null &&
            attachedFields["InitialAnimationName"] == null && attachedFields["PaletteName"] == null,
            "Legacy sheet properties must not compete with attached animation settings.");
        Need(Current().Properties["AnimationAsset"]?.GetValue<string>() == blink, "the canonical entry spelling was lost.");
        Need(Choices(tag).SequenceEqual(new[] { "Waiting", "Flash" }) && tag.GetValue(inspector) is "Waiting"
            && !tag.ShouldSerializeValue(inspector) && !Current().Properties.ContainsKey("AnimationTag"),
            "the first declared tag should be implicit.");
        try
        {
            tag.SetValue(inspector, "flash");
            throw new InvalidOperationException("Tag matching must be case-sensitive.");
        }
        catch (ArgumentException) { }
        Need(!Current().Properties.ContainsKey("AnimationTag"), "rejecting an invalid tag changed the entity.");
        tag.SetValue(inspector, "Flash");
        asset.SetValue(inspector, plain);
        Need(Choices(tag).SequenceEqual(new[] { "Default" }) && tag.GetValue(inspector) is "Default"
            && !Current().Properties.ContainsKey("AnimationTag"), "switching assets kept an invalid tag.");
        doc.Undo();
        Need((string?) asset.GetValue(inspector) == blink && tag.GetValue(inspector) is "Flash",
            "one undo did not restore both the animation and its explicit tag.");
        tag.ResetValue(inspector);
        Need(tag.GetValue(inspector) is "Waiting" && !tag.CanResetValue(inspector), "tag reset did not restore the first tag.");
        doc.Undo();
        asset.ResetValue(inspector);
        Need(Current().TargetName == "decoration" && !Current().Properties.ContainsKey("AnimationAsset")
            && !Current().Properties.ContainsKey("AnimationTag"), "reset changed unrelated fields or left a dangling tag.");
        doc.Undo();
        doc.Save();
        var saved = MapDocument.Open(path).Project.Entities.Single().Properties;
        Need(saved["AnimationAsset"]?.GetValue<string>() == blink && saved["AnimationTag"]?.GetValue<string>() == "Flash",
            "the selected entry and tag did not persist as canonical strings.");

        doc.UpdateEntity(Current().Id, entity =>
        {
            entity.Properties.Remove("AnimationAsset");
            entity.Properties["animationasset"] = "animations/missing.xanim";
        });
        var repair = inspector.GetProperties();
        Need(Choices(repair["AnimationTag"]!).Length == 0 && repair["AnimationTag"]!.GetValue(inspector) is "Flash",
            "a missing attachment made the saved tag unreadable.");
        repair["AnimationAsset"]!.SetValue(inspector, blink);
        Need(!Current().Properties.ContainsKey("animationasset") && Current().Properties["AnimationAsset"]?.GetValue<string>() == blink
            && tag.GetValue(inspector) is "Flash", "repair lost a compatible tag or left duplicate asset keys.");

        byte[] original = doc.Assets[blink];
        try
        {
            doc.Assets[blink] = "{}"u8.ToArray();
            Need(Choices(tag).Length == 0 && tag.GetValue(inspector) is "Flash",
                "a malformed manifest broke inspection or concealed the saved tag.");
        }
        finally { doc.Assets[blink] = original; }
        Need(Choices(tag).Contains("Flash"), "repairing the manifest did not restore the dropdown.");

        // An adapter can provide the asset and tag in separate layers, with noncanonical spelling.
        var definition = new EntityClassDefinition
        {
            Name = "beacon", RuntimeClass = "prop_sprite", Defaults = new() { ["animationAsset"] = blink }
        };
        var mapped = new ProjectEntity { ClassName = definition.Name, RuntimeProperties = new() { ["ANIMATIONTAG"] = "Flash" } };
        doc.AddEntity(mapped, definition);
        var alias = new EntityInspector(doc, mapped.Id, null);
        var mappedFields = alias.GetProperties();
        var mappedAsset = mappedFields["AnimationAsset"]!;
        var mappedTag = mappedFields["AnimationTag"]!;
        ProjectEntity Beacon() => doc.Project.Entities.Single(e => e.Id == mapped.Id);
        string Playing() => SpriteAnimationLibrary.Resolve(doc, Beacon())!.Tag;
        Need(mappedAsset.Category == "Animation" && (string?) mappedAsset.GetValue(alias) == blink &&
            mappedTag.GetValue(alias) is "Flash" && !mappedTag.CanResetValue(alias) && Choices(mappedTag).Contains("Waiting"),
            "An inherited binding did not use the animation picker.");
        mappedTag.SetValue(alias, "Waiting");
        Need(Playing() == "Waiting" && Beacon().RuntimeProperties["ANIMATIONTAG"]!.GetValue<string>() == "Flash",
            "An override changed the adapter or duplicated its tag under another spelling.");
        mappedTag.ResetValue(alias);
        Need(Playing() == "Flash" && Beacon().Properties.Count == 0, "Reset lost the inherited tag.");
        mappedAsset.SetValue(alias, plain);
        Need(Playing() == "Default" && mappedTag.GetValue(alias) is "Default", "Changing the asset left an incompatible inherited tag.");
        doc.Undo();
        Need(Playing() == "Flash" && Beacon().Properties.Count == 0, "The picker split a mapped binding across undo steps.");
        doc.Redo();
        mappedAsset.ResetValue(alias);
        Need(Playing() == "Flash" && Beacon().Properties.Count == 0, "Asset reset did not recover the original binding.");
    }
}
