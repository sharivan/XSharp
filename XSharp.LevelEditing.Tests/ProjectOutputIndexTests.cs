using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class ProjectOutputIndexTests
{
    [Fact]
    public void NamesPrecedeClassesAndWildcardsPreservePlacementOrder()
    {
        var source = new ProjectEntity { ClassName = "logic_timer" };
        var first = new ProjectEntity { ClassName = "relay", Properties = new() { ["TargetName"] = "gate_b" } };
        var middle = new ProjectEntity { ClassName = "gate_c", Properties = new() { ["targetname"] = "GATE_A" } };
        var last = new ProjectEntity { ClassName = "relay", Properties = new() { ["targetname"] = "gate_b" } };
        var project = new LevelProject { Entities = [source, first, middle, last] };
        var index = new ProjectOutputIndex(project, entity => entity == middle ? typeof(ProjectOutputIndexTests) : null);
        Assert.Equal(new[] { first, middle, last }, index.Resolve(source, "Gate_?").Matches);
        Assert.Equal(new[] { first, last }, index.Resolve(source, "GATE_B").Matches);
        Assert.Equal(new[] { first, middle, last }, index.Resolve(source, "*").Matches);
        Assert.Equal(new[] { first, last }, index.Resolve(source, "relay").Matches);
        Assert.Same(middle, Assert.Single(index.Resolve(source, nameof(ProjectOutputIndexTests)).Matches));
        Assert.Same(source, Assert.Single(index.Resolve(source, "logic_*").Matches));
        Assert.Empty(index.Resolve(source, "logic_*", classFallback: false).Matches);
        Assert.Empty(index.Resolve(source, "relay", classFallback: false).Matches);
        Assert.Same(source, Assert.Single(CameraPreview.ResolveTarget(project, source, "logic_timer")));
    }

    [Fact]
    public void DynamicAndMalformedSelectorsDoNotCreatePhantomLinksOrHideOtherOutputs()
    {
        var target = new ProjectEntity();
        var source = new ProjectEntity { Outputs = [
            new() { Output = "", Input = "", Target = null! },
            new() { Output = "Custom", Input = "Trigger", Target = "!activator" },
            new() { Output = "OnSpawn", Input = "Kill", Target = "@" + target.Id.ToString("N") }
        ] };
        var project = new LevelProject { Entities = [source, target] };
        var index = new ProjectOutputIndex(project);
        foreach (string? invalid in new[] { null, " ", "!unknown", new string('a', 5000) + "*" })
        {
            Assert.Equal(OutputTargetKind.Invalid, index.Resolve(source, invalid).Kind);
            Assert.Empty(CameraPreview.ResolveTarget(project, source, invalid));
        }
        foreach (string runtime in new[] { "!player", "!activator", "!pvsplayer", "!picker", "#15" })
        {
            var result = index.Resolve(source, runtime);
            Assert.Equal(OutputTargetKind.Runtime, result.Kind);
            Assert.Empty(result.Matches);
        }
        Assert.Equal(OutputTargetKind.Missing, index.Resolve(source, "missing").Kind);
        Assert.Same(source, Assert.Single(index.Resolve(source, "!self").Matches));
        Assert.Same(source, Assert.Single(index.Resolve(source, "!CALLER").Matches));
        Assert.Same(target, Assert.Single(index.Resolve(source, target.Id.ToString()).Matches));
        var connections = index.Connections().ToArray();
        Assert.Equal(source.Outputs, connections.Select(c => c.Output));
        Assert.Equal(OutputTargetKind.Invalid, connections[0].Target.Kind);
        Assert.Equal(OutputTargetKind.Runtime, connections[1].Target.Kind);
        Assert.Same(target, Assert.Single(connections[2].Target.Matches));
    }

    [Fact]
    public void ForwardedRepliesUseTheRuntimeCallerInsteadOfDrawingAnAuthoredLoop()
    {
        var source = new ProjectEntity { ClassName = "math_counter", Outputs = [
            new() { Output = "OnGetValue", Target = "!caller", Input = "SetValue" },
            new() { Output = "OnGetValue", Target = "!self", Input = "SetValue" },
            new() { Output = "OutValue", Target = "!caller", Input = "SetValue" }
        ] };
        var index = new ProjectOutputIndex(new LevelProject { Entities = [source] }, _ => typeof(XSharp.Engine.Entities.Logical.MathCounter));
        var rows = index.Connections().ToArray();
        Assert.Equal(OutputTargetKind.Runtime, rows[0].Target.Kind);
        Assert.Equal(OutputTargetKind.Runtime, rows[1].Target.Kind);
        Assert.Same(source, Assert.Single(rows[2].Target.Matches));
    }

    [Fact]
    public void DisabledAndUnnamedSourcesStayVisibleWithAuthoredAndInheritedProperties()
    {
        var definition = new EntityClassDefinition { Name = "relay", RuntimeClass = "logic_relay",
            Defaults = new() { ["targetname"] = "fallback", ["enabled"] = false, ["parentname"] = "group" } };
        var disabled = new ProjectEntity { ClassName = "relay", Outputs = [new(), new()] };
        var unnamed = new ProjectEntity { ClassName = "relay", RuntimeProperties = new() { ["targetname"] = "imported", ["enabled"] = true },
            Properties = new() { ["TargetName"] = "", ["StartDisabled"] = 1, ["Parent"] = "anchor" }, Outputs = [new()] };
        var imported = new ProjectEntity { ClassName = "relay", RuntimeProperties = new() { ["targetname"] = "imported", ["Enabled"] = "true" } };
        var project = new LevelProject { Entities = [disabled, unnamed, imported], EntityClasses = [definition] };
        var index = new ProjectOutputIndex(project);
        Assert.Equal("fallback", index.TargetName(disabled));
        Assert.True(index.InitiallyDisabled(disabled));
        Assert.Equal("group", index.Property(disabled, "Parent", "parentname")?.ToString());
        Assert.Equal("", index.TargetName(unnamed));
        Assert.True(index.InitiallyDisabled(unnamed));
        Assert.Equal("anchor", index.Property(unnamed, "Parent", "parentname")?.ToString());
        Assert.False(index.InitiallyDisabled(imported));
        Assert.Same(imported, Assert.Single(index.Resolve(disabled, "imported").Matches));
        Assert.Equal(new[] { disabled, disabled, unnamed }, index.Connections().Select(c => c.Source));
        Assert.Empty(disabled.Properties);
    }

    [Fact]
    public void FullProjectReusesWildcardMatchesAndNeverCollapsesRepeatedActions()
    {
        var source = new ProjectEntity { ClassName = "logic_relay" };
        var project = new LevelProject { Entities = [source] };
        for (int i = 0; i < 1787; i++)
            project.Entities.Add(new ProjectEntity { Properties = new() { ["targetname"] = $"door_{i}" } });
        for (int i = 0; i < 4096; i++)
            source.Outputs.Add(new() { Output = "OnTrigger", Target = "door_*", Input = "Enable" });
        var index = new ProjectOutputIndex(project);
        var connections = index.Connections().ToArray();
        Assert.Equal(4096, connections.Length);
        Assert.Equal(1787, connections[0].Target.Matches.Count);
        Assert.Same(connections[0].Target.Matches, connections[^1].Target.Matches);
        Assert.Equal(source.Outputs.Select(o => o.Id), connections.Select(c => c.Output.Id));
    }

    [Fact]
    public void DocumentEditsInvalidateBindingsButTileHistoryKeepsTheSameIndex()
    {
        var entity = new ProjectEntity { Outputs = [new() { Target = "new_name" }] };
        var project = new LevelProject { Width = 1, Height = 1, Layers = [new() { Cells = [-1] }], Entities = [entity] };
        var document = new MapDocument(project, "index-test.xproject");
        var index = new ProjectOutputIndex(project);
        document.Paint("ForegroundLayout", 0, 0, 2);
        Assert.True(index.IsCurrent(project));
        document.UpdateEntity(entity.Id, e => e.Properties["targetname"] = "new_name");
        Assert.False(index.IsCurrent(project));
        index = new ProjectOutputIndex(project);
        Assert.Equal(entity.Id, Assert.Single(Assert.Single(index.Connections()).Target.Matches).Id);
        document.Undo();
        Assert.False(index.IsCurrent(project));
        Assert.Equal(OutputTargetKind.Missing, Assert.Single(new ProjectOutputIndex(project).Connections()).Target.Kind);
        document.Redo();
        document.RemoveEntity(entity.Id);
        Assert.Empty(new ProjectOutputIndex(project).Connections());
        document.Undo();
        Assert.Single(new ProjectOutputIndex(project).Connections());
    }

    [Fact]
    public void InPlaceDocumentCommandsInvalidateCachedNamesAndConnectionsAcrossHistory()
    {
        var first = new ProjectEntity { Properties = new() { ["targetname"] = "A,&[1]" } };
        var second = new ProjectEntity { Properties = new() { ["targetname"] = "B,&[1]" } };
        var source = new ProjectEntity { Outputs = [new() { Target = "A,&[1]" }, new() { Target = "A,*" }] };
        var project = new LevelProject { Width = 1, Height = 1, Layers = [new() { Cells = [-1] }], Entities = [first, second, source] };
        var document = new MapDocument(project, "output-history.xproject");
        var index = new ProjectOutputIndex(project);
        Assert.All(index.Connections(), row => Assert.Same(first, Assert.Single(row.Target.Matches)));

        void Swap(bool swap)
        {
            first.Properties["targetname"] = swap ? "B,&[1]" : "A,&[1]";
            second.Properties["targetname"] = swap ? "A,&[1]" : "B,&[1]";
            source.Outputs[0].Target = swap ? "B,&[1]" : "A,&[1]";
        }

        void Check(ProjectEntity wildcardTarget)
        {
            Assert.False(index.IsCurrent(project));
            index = new ProjectOutputIndex(project);
            var bindings = index.Connections().ToArray();
            Assert.Same(first, Assert.Single(bindings[0].Target.Matches));
            Assert.Same(wildcardTarget, Assert.Single(bindings[1].Target.Matches));
            Assert.Equal("A,&[1]", index.TargetName(wildcardTarget));
            Assert.True(index.IsCurrent(project));
        }

        document.Edit("Swap target names", () => Swap(false), () => Swap(true));
        Check(second);
        document.Undo();
        Check(first);
        document.Redo();
        Check(second);
        document.Paint("ForegroundLayout", 0, 0, 2);
        document.Undo();
        document.Redo();
        Assert.True(index.IsCurrent(project));
    }

    [Fact]
    public void CompiledNamesAndParentAliasesFollowOverridesAcrossUndoAndRedo()
    {
        var adapter = new EntityClassDefinition { Name = "Custom.Timer", RuntimeClass = "logic_timer",
            Defaults = new() { ["TargetName"] = "inherited", ["Parent"] = "alpha" } };
        var timer = new ProjectEntity { ClassName = adapter.Name, RuntimeProperties = new() { ["parentname"] = "beta" } };
        var alpha = new ProjectEntity { ClassName = "logic_timer", Properties = new() { ["targetname"] = "alpha" },
            Outputs = [new() { Output = "OnTimer", Target = "gate,&[west]", Input = "Enable" }] };
        var beta = new ProjectEntity { ClassName = "logic_timer", Properties = new() { ["targetname"] = "beta" } };
        var project = new LevelProject { Width = 1, Height = 1, Layers = [new() { Cells = [-1] }],
            Entities = [timer, alpha, beta], EntityClasses = [adapter] };
        var document = new MapDocument(project, "output-alias-history.xproject");

        void Check(bool edited)
        {
            var index = new ProjectOutputIndex(project);
            var entity = project.Entities[0];
            string name = edited ? "gate,&[west]" : "inherited";
            string parent = edited ? "alpha" : "beta";
            Assert.Equal(name, index.TargetName(entity));
            Assert.Equal(parent, index.Property(entity, "Parent", "parentname")!.ToString());
            Assert.Equal(edited, index.Connections().Single().Target.Kind == OutputTargetKind.Matched);

            var package = ProjectCompiler.Compile(project, document.Assets, validateForRuntime: false);
            using var data = System.Text.Json.JsonDocument.Parse(package["entities/entities.json"]);
            var row = data.RootElement[0];
            var properties = row.GetProperty("Properties");
            var target = Assert.Single(properties.EnumerateObject(), p => p.Name.Equals("targetname", StringComparison.OrdinalIgnoreCase));
            var link = Assert.Single(properties.EnumerateObject(), p => p.Name.Equals("Parent", StringComparison.OrdinalIgnoreCase)
                || p.Name.Equals("parentname", StringComparison.OrdinalIgnoreCase));
            Assert.Equal(name, target.Value.GetString());
            Assert.Equal(parent, link.Value.GetString());
            Assert.Equal("beta", row.GetProperty("EditorRuntimeProperties").GetProperty("parentname").GetString());
            Assert.Equal(edited, row.GetProperty("EditorProperties").TryGetProperty("targetname", out _));
            Assert.Equal("inherited", adapter.Defaults["TargetName"]!.ToString());
        }

        document.UpdateEntity(timer.Id, e =>
        {
            e.Properties["targetname"] = "gate,&[west]";
            e.Properties["Parent"] = "alpha";
        });
        Check(true);
        document.Undo();
        Check(false);
        document.Redo();
        Check(true);
    }

    [Fact]
    public void StartEnabledInheritsFromAdaptersAndDoesNotOverrideAnExplicitDisable()
    {
        var adapter = new EntityClassDefinition { Name = "palette", RuntimeClass = "env_palette_animation",
            Defaults = new() { ["StartEnabled"] = false } };
        var inherited = new ProjectEntity { ClassName = "palette" };
        var imported = new ProjectEntity { ClassName = "palette", RuntimeProperties = new() { ["startenabled"] = true } };
        var overridden = new ProjectEntity { ClassName = "palette", RuntimeProperties = new() { ["StartEnabled"] = true },
            Properties = new() { ["STARTENABLED"] = 0, ["Enabled"] = true } };
        var disabled = new ProjectEntity { ClassName = "logic_script", Properties = new() { ["enabled"] = false, ["StartEnabled"] = true } };
        var project = new LevelProject { Entities = [inherited, imported, overridden, disabled], EntityClasses = [adapter] };
        var index = new ProjectOutputIndex(project);
        Assert.True(index.InitiallyDisabled(inherited));
        Assert.False(index.InitiallyDisabled(imported));
        Assert.True(index.InitiallyDisabled(overridden));
        Assert.True(index.InitiallyDisabled(disabled));
    }

    [Fact]
    public void ChangingStartupStateKeepsDuplicateHiddenDestinationsInPlacementOrder()
    {
        var source = new ProjectEntity { ClassName = "env_palette_animation", Properties = new() { ["StartEnabled"] = false },
            Outputs = [new() { Output = "OnDisabled", Target = "gate", Input = "Enable" }] };
        var first = new ProjectEntity { Properties = new() { ["targetname"] = "gate" } };
        var hidden = new ProjectEntity { Properties = new() { ["targetname"] = "GATE", ["Visible"] = false } };
        var project = new LevelProject { Width = 1, Height = 1, Layers = [new() { Cells = [-1] }], Entities = [source, first, hidden] };
        var document = new MapDocument(project, "startup-output-index.xproject");
        void Check(bool disabled)
        {
            var index = new ProjectOutputIndex(project);
            var row = Assert.Single(index.Connections());
            Assert.Equal(disabled, index.InitiallyDisabled(row.Source));
            Assert.Equal(new[] { first.Id, hidden.Id }, row.Target.Matches.Select(e => e.Id));
        }
        Check(true);
        document.UpdateEntity(source.Id, e => e.Properties["StartEnabled"] = true);
        Check(false);
        document.Undo();
        Check(true);
        document.Redo();
        Check(false);
    }
}
