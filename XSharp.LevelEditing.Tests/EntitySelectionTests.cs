using System.Text.Json;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class EntitySelectionTests
{
    private static MapDocument Map(params ProjectEntity[] entities) => new(new LevelProject
    {
        Width = 1, Height = 1, Layers = [new() { Cells = [-1] }], Entities = [.. entities]
    }, "entity-selection-test.xproject");

    private static string Snapshot(MapDocument document) => JsonSerializer.Serialize(document.Project, LevelProject.JsonOptions);

    [Fact]
    public void DuplicatingUsesTheLastPickAsAnchorButPreservesDrawOrderAndInternalLinks()
    {
        var pivot = new ProjectEntity { ClassName = "logic_timer", X = 100.5, Y = 60.25 };
        var untouched = new ProjectEntity { ClassName = "logic_timer" };
        var box = new ProjectEntity { ClassName = "trigger_once", X = 124.75, Y = 44 };
        box.Properties["boundingBox"] = LevelSettingsEditor.Box(new(120, 40, 32, 16));
        box.Properties["ParentName"] = "@" + pivot.Id.ToString("N");
        box.Properties["message"] = pivot.Id.ToString();
        box.RuntimeProperties["opaque"] = pivot.Id.ToString();
        box.Outputs = [
            new() { Target = pivot.Id.ToString(), Input = "Enable", Parameter = pivot.Id.ToString() },
            new() { Target = "!self", Input = "setparent", Parameter = "@" + pivot.Id.ToString("N") },
            new() { Target = untouched.Id.ToString() },
            new() { Target = "gate_*" }
        ];
        pivot.Outputs = [new() { Target = "@" + box.Id.ToString("N"), Delay = 0.25, MaxFireCount = 2 }];
        var document = Map(pivot, untouched, box);
        string before = Snapshot(document);
        int notifications = 0;
        document.Changed += () => notifications++;
        var ids = document.DuplicateEntities([box.Id, pivot.Id], 300, 100);
        Assert.Equal(1, notifications);
        var placements = document.Project.Entities;
        Assert.Equal(5, placements.Count);
        Assert.Same(pivot, placements[0]);
        Assert.Same(untouched, placements[1]);
        Assert.Same(box, placements[2]);
        var anchor = placements[3];
        var copy = placements[4];
        Assert.Equal(new[] { copy.Id, anchor.Id }, ids);
        Assert.Equal((300d, 100d), (anchor.X, anchor.Y));
        Assert.Equal((324.25, 83.75), (copy.X, copy.Y));
        Assert.Equal(new CameraRegion(319.5, 79.75, 32, 16), CameraPreview.TriggerBounds(copy));
        Assert.Equal("@" + anchor.Id.ToString("N"), copy.Properties["ParentName"]!.ToString());
        Assert.Equal(pivot.Id.ToString(), copy.Properties["message"]!.ToString());
        Assert.Equal(pivot.Id.ToString(), copy.RuntimeProperties["opaque"]!.ToString());
        Assert.Equal("@" + copy.Id.ToString("N"), anchor.Outputs[0].Target);
        Assert.Equal(0.25, anchor.Outputs[0].Delay);
        Assert.Equal(2, anchor.Outputs[0].MaxFireCount);
        Assert.Equal(anchor.Id.ToString(), copy.Outputs[0].Target);
        Assert.Equal(pivot.Id.ToString(), copy.Outputs[0].Parameter);
        Assert.Equal("!self", copy.Outputs[1].Target);
        Assert.Equal("@" + anchor.Id.ToString("N"), copy.Outputs[1].Parameter);
        Assert.Equal(untouched.Id.ToString(), copy.Outputs[2].Target);
        Assert.Equal("gate_*", copy.Outputs[3].Target);
        Assert.Equal(10, placements.SelectMany(e => e.Outputs).Select(o => o.Id).Distinct().Count());
        string after = Snapshot(document);
        ids[0] = Guid.Empty;
        copy.Outputs[0].Target = "detached edit";
        document.Undo();
        Assert.Equal(before, Snapshot(document));
        Assert.False(document.Dirty);
        Assert.False(document.CanUndo);
        document.Redo();
        Assert.Equal(after, Snapshot(document));
        Assert.Equal(3, notifications);
    }

    [Fact]
    public void InheritedParentIdsGetPlacementOverridesWithoutChangingDefaultsOrImportData()
    {
        var parent = new ProjectEntity();
        var fromClass = new ProjectEntity { ClassName = "child" };
        var fromImport = new ProjectEntity { ClassName = "child" };
        var overridden = new ProjectEntity { ClassName = "child", Properties = new() { ["Parent"] = "outside" } };
        string token = "@" + parent.Id.ToString("N");
        fromImport.RuntimeProperties["parentname"] = parent.Id.ToString();
        var document = Map(parent, fromClass, fromImport, overridden);
        document.Project.EntityClasses.Add(new() { Name = "child", RuntimeClass = "logic_timer", Defaults = new() { ["Parent"] = token } });
        string before = Snapshot(document);
        var ids = document.DuplicateEntities([parent.Id, fromClass.Id, fromImport.Id, overridden.Id], 64, 48);
        var entities = document.Project.Entities;
        var index = new ProjectOutputIndex(document.Project);
        string Parent(int i) => index.Property(entities[i], "Parent", "parentname")!.ToString();
        Assert.Equal("@" + ids[0].ToString("N"), Parent(5));
        Assert.Equal(ids[0].ToString(), Parent(6));
        Assert.Equal("outside", Parent(7));
        Assert.Equal(token, Parent(1));
        Assert.Equal(parent.Id.ToString(), entities[6].RuntimeProperties["parentname"]!.ToString());
        Assert.Equal(token, document.Project.EntityClasses[0].Defaults["Parent"]!.ToString());
        var runtime = EntityClassKeyValues.RuntimeProperties(entities[6], document.Project.EntityClasses[0]);
        Assert.Equal(ids[0].ToString(), runtime["Parent"]!.ToString());
        string after = Snapshot(document);
        document.Undo();
        Assert.Equal(before, Snapshot(document));
        document.Redo();
        Assert.Equal(after, Snapshot(document));
    }

    [Fact]
    public void AGroupMoveAndDeleteEachPublishOneChangeAndUndoWithoutReorderingNeighbors()
    {
        var a = new ProjectEntity { X = 16.5, Y = 24 };
        var b = new ProjectEntity { X = 300, Y = 30 };
        var c = new ProjectEntity { X = 40, Y = 32 };
        var d = new ProjectEntity { X = 100.25, Y = 84 };
        c.Properties["Hitbox"] = LevelSettingsEditor.Box(new(38, 28, 4, 8));
        var document = Map(a, b, c, d);
        string before = Snapshot(document);
        int notifications = 0;
        document.Changed += () => notifications++;
        Guid[] selection = [d.Id, a.Id, c.Id];
        document.MoveEntities(selection, 0, 0);
        Assert.Equal(0, notifications);
        document.MoveEntities(selection, 8, -16);
        Assert.Equal(1, notifications);
        Assert.Equal((24.5, 8d), (document.Project.Entities[0].X, document.Project.Entities[0].Y));
        Assert.Equal((108.25, 68d), (document.Project.Entities[3].X, document.Project.Entities[3].Y));
        Assert.Equal(46d, LevelSettingsEditor.Number(document.Project.Entities[2].Properties["Hitbox"]!["origin"]!["x"]));
        Assert.Same(b, document.Project.Entities[1]);
        string moved = Snapshot(document);
        document.RemoveEntities(selection);
        Assert.Same(b, Assert.Single(document.Project.Entities));
        Assert.Equal(2, notifications);
        document.Undo();
        Assert.Equal(moved, Snapshot(document));
        document.Undo();
        Assert.Equal(before, Snapshot(document));
        Assert.False(document.Dirty);
        document.Redo();
        document.Redo();
        Assert.Same(b, Assert.Single(document.Project.Entities));
        Assert.Equal(6, notifications);
    }

    [Fact]
    public void AnInvalidMemberOrDestinationCannotPartiallyEditOrConsumeRedo()
    {
        var a = new ProjectEntity { X = 10, Y = 5 };
        var b = new ProjectEntity { X = 65535, Y = 0 };
        var document = Map(a, b);
        document.MoveEntities([a.Id, b.Id], -8, 0);
        document.Undo();
        string before = Snapshot(document);
        Assert.Throws<InvalidDataException>(() => document.MoveEntities([a.Id, b.Id], 8, 0));
        Assert.Throws<InvalidDataException>(() => document.DuplicateEntities([b.Id, a.Id], 100, 0));
        Assert.Throws<ArgumentException>(() => document.RemoveEntities([a.Id, a.Id]));
        Assert.Throws<ArgumentException>(() => document.DuplicateEntities([], 100, 0));
        Assert.Throws<InvalidOperationException>(() => document.RemoveEntities([a.Id, Guid.NewGuid()]));
        Assert.Equal(before, Snapshot(document));
        Assert.False(document.CanUndo);
        Assert.True(document.CanRedo);
        document.Redo();
        Assert.Equal(65527d, document.Project.Entities[1].X);
    }
}
