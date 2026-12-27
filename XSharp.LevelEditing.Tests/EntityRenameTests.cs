using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class EntityRenameTests
{
    private static ProjectEntity Timer(string name) => new() { ClassName = "logic_timer", Properties = new() { ["targetname"] = name } };

    private static MapDocument Map(params ProjectEntity[] entities) => new(new LevelProject
    {
        Width = 1, Height = 1, Layers = [new() { Cells = [-1] }], Entities = [.. entities]
    }, "entity-rename-test.xproject");

    private static string Snapshot(MapDocument document) => JsonSerializer.Serialize(document.Project, LevelProject.JsonOptions);

    [Fact]
    public void PreviewIsReadOnlyAndOneUndoRestoresEveryLinkAndOriginalSpelling()
    {
        var gate = Timer("gate_a");
        var child = Timer("child");
        child.Properties["ParentName"] = "Gate_A";
        child.Properties["message"] = "gate_a";
        child.Outputs = [
            new() { Output = "OnTimer", Target = "GATE_A", Input = "Enable", MaxFireCount = 7, Delay = 0.25 },
            new() { Output = "OnTimer", Target = "gate_a", Input = "Custom", Parameter = "gate_a", Once = true },
            new() { Output = "OnTimer", Target = "!activator", Input = "setparent", Parameter = "Gate_A", OverrideParameter = true },
            new() { Output = "OnTimer", Target = "gate_*", Input = "Disable" },
            new() { Output = "OnTimer", Target = "@" + gate.Id.ToString("N"), Input = "Kill" }
        ];
        var byId = Timer("other");
        byId.Properties["Parent"] = gate.Id.ToString();
        var document = Map(gate, child, byId);
        string before = Snapshot(document);
        int notifications = 0;
        document.Changed += () => notifications++;
        var plan = new EntityRenamePlan(document, gate.Id);
        Assert.Equal(4, plan.References.Count);
        Assert.Equal(2, plan.References.Count(r => r.Kind == EntityReferenceKind.OutputTarget));
        Assert.Equal(1, plan.WildcardCount);
        Assert.Equal(1, plan.UnverifiedParameterCount);
        Assert.Null(plan.Validate("gate_b"));
        Assert.Equal(before, Snapshot(document));
        Assert.False(document.CanUndo);
        plan.Apply("gate_b");

        Assert.Equal(1, notifications);
        Assert.Equal("gate_b", document.Project.Entities[0].TargetName);
        var changed = document.Project.Entities[1];
        Assert.Equal("gate_b", changed.Properties["ParentName"]!.ToString());
        Assert.Equal("gate_a", changed.Properties["message"]!.ToString());
        Assert.Equal(new[] { "gate_b", "gate_b", "!activator", "gate_*", "@" + gate.Id.ToString("N") }, changed.Outputs.Select(o => o.Target));
        Assert.Equal("gate_a", changed.Outputs[1].Parameter);
        Assert.Equal("gate_b", changed.Outputs[2].Parameter);
        Assert.True(changed.Outputs[2].OverrideParameter);
        Assert.Equal(7, changed.Outputs[0].MaxFireCount);
        Assert.Equal(0.25, changed.Outputs[0].Delay);
        Assert.Equal(child.Outputs.Select(o => o.Id), changed.Outputs.Select(o => o.Id));
        Assert.Same(byId, document.Project.Entities[2]);
        string after = Snapshot(document);
        document.Undo();
        Assert.False(document.Dirty);
        Assert.False(document.CanUndo);
        Assert.Equal(before, Snapshot(document));
        document.Redo();
        Assert.Equal(after, Snapshot(document));
        Assert.Equal(3, notifications);
    }

    [Fact]
    public void AmbiguousAndReservedNamesCannotRewriteOrCaptureExistingSelectors()
    {
        var source = Timer("gate_a");
        var other = Timer("taken");
        other.Outputs = [new() { Target = "future" }, new() { Target = "logic_timer" }, new() { Target = "fan_?" }];
        var document = Map(source, other);
        string before = Snapshot(document);
        var plan = new EntityRenamePlan(document, source.Id);
        foreach (string name in new[] { "", " ", " gate", "gate_a", "TAKEN", "future", "logic_timer", "!self", "#12",
            "fan_1", "broadcast*", "not?safe", Guid.NewGuid().ToString(), "@" + source.Id.ToString("N") })
        {
            Assert.NotNull(plan.Validate(name));
            Assert.Throws<InvalidOperationException>(() => plan.Apply(name));
        }
        Assert.Equal(before, Snapshot(document));
        Assert.False(document.CanUndo);
        Assert.Null(plan.Validate("GATE_A"));
        document.AddEntity(Timer("Gate_A"));
        var duplicate = new EntityRenamePlan(document, source.Id);
        Assert.NotNull(duplicate.Validate("unique"));
        Assert.Throws<InvalidOperationException>(() => duplicate.Apply("unique"));
        Assert.Throws<InvalidOperationException>(() => plan.Apply("unique"));
        document.Undo();
        Assert.Equal(before, Snapshot(document));
    }

    [Fact]
    public void LosingAWildcardOrSeeingTwoParentAliasesBlocksTheWholeEdit()
    {
        var gate = Timer("gate_a");
        var child = Timer("child");
        child.Properties["Parent"] = "gate_?";
        var document = Map(gate, child);
        var plan = new EntityRenamePlan(document, gate.Id);
        Assert.Null(plan.Validate("gate_b"));
        Assert.NotNull(plan.Validate("other"));
        Assert.Throws<InvalidOperationException>(() => plan.Apply("other"));
        document.UpdateEntity(child.Id, e =>
        {
            e.Properties["Parent"] = "gate_a";
            e.Properties["parentname"] = "other";
        });
        Assert.NotNull(new EntityRenamePlan(document, gate.Id).Validate("gate_b"));
    }

    [Fact]
    public void InheritedNamesAndParentsGetLocalOverridesWithoutChangingSharedData()
    {
        var owner = new ProjectEntity { ClassName = "owner" };
        var child = new ProjectEntity { ClassName = "child", RuntimeProperties = new() { ["parentname"] = "old" } };
        var inherited = new ProjectEntity { ClassName = "child" };
        var overridden = new ProjectEntity { ClassName = "child", Properties = new() { ["Parent"] = "unrelated" } };
        var document = Map(owner, child, inherited, overridden);
        document.Project.EntityClasses = [
            new() { Name = "owner", RuntimeClass = "logic_timer", Defaults = new() { ["TargetName"] = "old" } },
            new() { Name = "child", RuntimeClass = "logic_timer", Defaults = new() { ["Parent"] = "old" } }
        ];
        string before = Snapshot(document);
        var plan = new EntityRenamePlan(document, owner.Id);
        Assert.Equal(2, plan.References.Count);
        plan.Apply("new");
        var project = document.Project;
        var index = new ProjectOutputIndex(project);
        Assert.Equal("new", index.TargetName(project.Entities[0]));
        Assert.Equal("old", project.EntityClasses[0].Defaults["TargetName"]!.ToString());
        Assert.Equal("old", project.Entities[1].RuntimeProperties["parentname"]!.ToString());
        Assert.Equal("new", project.Entities[1].Properties["parentname"]!.ToString());
        Assert.Equal("new", project.Entities[2].Properties["Parent"]!.ToString());
        Assert.Same(overridden, project.Entities[3]);
        document.Undo();
        Assert.Equal(before, Snapshot(document));
    }

    private sealed class Receiver
    {
        [Property("owner", Alias = "ownername")] public Entity? Link { get; set; }
        [Input] public void Bind(Entity entity) { }
    }

    [Fact]
    public void OnlySchemaBackedReferencesAndRecognizedNameFiltersAreChanged()
    {
        var gate = Timer("old");
        var receiver = new ProjectEntity { ClassName = "receiver", Properties = new() { ["ownername"] = "old", ["description"] = "old" },
            Outputs = [new() { Target = "!self", Input = "Bind", Parameter = "old" }] };
        var teleport = new ProjectEntity { ClassName = "trigger_teleport", Properties = new() { ["target"] = "old", ["Landmark"] = "OLD" } };
        var filter = new ProjectEntity { ClassName = "filter_activator_name", Properties = new() { ["FilterName"] = "old" } };
        var other = new ProjectEntity { ClassName = "unknown", Properties = new() { ["target"] = "old", ["FilterName"] = "old" } };
        var document = Map(gate, receiver, teleport, filter, other);
        var plan = new EntityRenamePlan(document, gate.Id, e => e.ClassName switch
        {
            "receiver" => EntitySchema.Describe(e.ClassName, typeof(Receiver)),
            "trigger_teleport" => EntitySchema.Describe(e.ClassName, typeof(TriggerTeleport)),
            "filter_activator_name" => EntitySchema.Describe(e.ClassName, typeof(FilterActivatorName)),
            _ => null
        });
        Assert.Equal(5, plan.References.Count);
        plan.Apply("new");
        var rows = document.Project.Entities;
        Assert.Equal("new", rows[1].Properties["ownername"]!.ToString());
        Assert.Equal("old", rows[1].Properties["description"]!.ToString());
        Assert.Equal("new", rows[1].Outputs.Single().Parameter);
        Assert.Equal("new", rows[2].Properties["target"]!.ToString());
        Assert.Equal("new", rows[2].Properties["Landmark"]!.ToString());
        Assert.Equal("new", rows[3].Properties["FilterName"]!.ToString());
        Assert.Same(other, rows[4]);
    }

    [Fact]
    public void DirectFactoryLookupsAreCaseSensitiveAndCameraGroupTokensKeepTheirSpacing()
    {
        var gate = Timer("gate");
        var camera = new ProjectEntity { ClassName = "logic_camera_group",
            Properties = new() { ["members"] = "other,  gate ,GATE,gatehouse,,gate " } };
        var spray = new ProjectEntity { ClassName = "env_current_particles",
            Properties = new() { ["UpperCurrent"] = "gate", ["LowerCurrent"] = "GATE" } };
        var transition = new ProjectEntity { ClassName = "env_background_transition", Properties = new() { ["Target"] = "gate" } };
        var document = Map(gate, camera, spray, transition);
        string before = Snapshot(document);
        var plan = new EntityRenamePlan(document, gate.Id, e => e.ClassName switch
        {
            "logic_camera_group" => EntitySchema.Describe(e.ClassName, typeof(CameraGroup)),
            "env_current_particles" => EntitySchema.Describe(e.ClassName, typeof(CurrentParticles)),
            "env_background_transition" => EntitySchema.Describe(e.ClassName, typeof(BackgroundTransition)),
            _ => null
        });
        Assert.Equal(3, plan.References.Count);
        Assert.NotNull(plan.Validate("a,b"));
        Assert.NotNull(plan.Validate("GATE"));
        Assert.NotNull(plan.Validate("gatehouse"));
        plan.Apply("new");
        var rows = document.Project.Entities;
        Assert.Equal("other,  new ,GATE,gatehouse,,new ", rows[1].Properties["members"]!.ToString());
        Assert.Equal("new", rows[2].Properties["UpperCurrent"]!.ToString());
        Assert.Equal("GATE", rows[2].Properties["LowerCurrent"]!.ToString());
        Assert.Equal("new", rows[3].Properties["Target"]!.ToString());
        document.Undo();
        Assert.Equal(before, Snapshot(document));
    }

    [Fact]
    public void MixedPayloadTypesAndReversedDuplicateKeysAreNotSilentlyRetargeted()
    {
        var gate = Timer("gate");
        var typed = Timer("receiver_a");
        var unknown = Timer("receiver_b");
        var source = Timer("source");
        source.Outputs.Add(new() { Target = "receiver_*", Input = "Bind", Parameter = "gate" });
        var document = Map(gate, typed, unknown, source);
        var plan = new EntityRenamePlan(document, gate.Id, e => e.Id == typed.Id ? EntitySchema.Describe("typed", typeof(Receiver)) : null);
        Assert.NotNull(plan.Validate("new"));
        Assert.Throws<InvalidOperationException>(() => plan.Apply("new"));
        Assert.False(document.Dirty);
        document.UpdateEntity(source.Id, e =>
        {
            e.Outputs.Clear();
            e.Properties["Parent"] = "other";
            e.Properties["parentname"] = "gate";
        });
        Assert.NotNull(new EntityRenamePlan(document, gate.Id).Validate("new"));
    }

    [Fact]
    public void AnInPlaceEditWhileTheDialogIsOpenCannotOverwriteAChangedTarget()
    {
        var gate = Timer("old");
        var child = Timer("child");
        child.Outputs.Add(new() { Target = "old", Input = "Enable" });
        var document = Map(gate, child);
        var plan = new EntityRenamePlan(document, gate.Id);
        document.Edit("Retarget", () => child.Outputs[0].Target = "old", () => child.Outputs[0].Target = "other");
        Assert.Throws<InvalidOperationException>(() => plan.Apply("new"));
        Assert.Equal("other", child.Outputs[0].Target);
        Assert.Equal("Retarget", document.UndoName);
        document.Undo();
        Assert.False(document.Dirty);
    }

    [Fact]
    public void AssigningANameNeverFillsEmptyOutputFields()
    {
        var unnamed = new ProjectEntity { ClassName = "logic_timer", Outputs = [new(), new() { Target = "!self", Parameter = null }] };
        var document = Map(unnamed);
        var plan = new EntityRenamePlan(document, unnamed.Id);
        Assert.Empty(plan.References);
        plan.Apply("first_name");
        var entity = Assert.Single(document.Project.Entities);
        Assert.Equal("first_name", entity.TargetName);
        Assert.Equal("", entity.Outputs[0].Target);
        Assert.Equal("!self", entity.Outputs[1].Target);
        Assert.Null(entity.Outputs[1].Parameter);
        document.Undo();
        Assert.Empty(document.Project.Entities[0].Properties);
    }
}
