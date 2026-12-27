using System.Text.Json;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class DocumentEditIsolationTests
{
    private static MapDocument New()
    {
        var project = new LevelProject { Width = 1, Height = 1, Layers = [new() { Cells = [1] }] };
        return new MapDocument(project, Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".xproject"));
    }

    [Fact]
    public void AddingTheSameEntityTwiceCannotRemoveTheOriginalOnUndo()
    {
        var document = New();
        var entity = new ProjectEntity();
        document.AddEntity(entity);
        document.Paint("ForegroundLayout", 0, 0, 2);
        document.Undo();
        Assert.Throws<InvalidDataException>(() => document.AddEntity(entity));
        Assert.Equal(entity.Id, Assert.Single(document.Project.Entities).Id);
        Assert.True(document.CanRedo);
        document.Redo();
        Assert.Equal(2, document.Project.Layers[0].Cells[0]);
    }

    [Fact]
    public void EntityAndAdapterInputsDoNotOwnTheUndoOrRedoSnapshot()
    {
        var document = New();
        var entity = new ProjectEntity { ClassName = "door", Properties = new() { ["name"] = "north" } };
        var adapter = new EntityClassDefinition { Name = "door", RuntimeClass = "point_console", Defaults = new() { ["value"] = 42 } };
        var originalId = entity.Id;
        document.AddEntity(entity, adapter);
        entity.Id = Guid.NewGuid();
        entity.Properties["name"] = "south";
        adapter.Name = "other";
        adapter.Defaults["value"] = 0;
        document.Undo();
        Assert.Empty(document.Project.Entities);
        Assert.Empty(document.Project.EntityClasses);
        Assert.False(document.Dirty);
        document.Redo();
        var added = Assert.Single(document.Project.Entities);
        var definition = Assert.Single(document.Project.EntityClasses);
        Assert.Equal(originalId, added.Id);
        Assert.Equal("north", added.Properties["name"]!.GetValue<string>());
        Assert.Equal("door", definition.Name);
        Assert.Equal(42, definition.Defaults["value"]!.GetValue<int>());
    }

    [Fact]
    public void UnserializableEntityDoesNotLeaveItsAdapterInTheProject()
    {
        var document = New();
        var entity = new ProjectEntity { ClassName = "door", X = double.NaN };
        var adapter = new EntityClassDefinition { Name = "door", RuntimeClass = "point_console" };
        var error = Record.Exception(() => document.AddEntity(entity, adapter));
        Assert.True(error is InvalidDataException or ArgumentException);
        Assert.Empty(document.Project.Entities);
        Assert.Empty(document.Project.EntityClasses);
        Assert.False(document.Dirty);
        Assert.False(document.CanUndo);
    }

    [Fact]
    public void ChangingAnEntityIdentityCannotBreakUndoOrConsumeRedo()
    {
        var document = New();
        var entity = new ProjectEntity();
        document.AddEntity(entity);
        document.UpdateEntity(entity.Id, e => e.X = 2);
        document.Undo();
        Assert.Throws<InvalidDataException>(() => document.UpdateEntity(entity.Id, e => e.Id = Guid.NewGuid()));
        Assert.True(document.CanRedo);
        document.Redo();
        Assert.Equal(2, Assert.Single(document.Project.Entities).X);
    }

    [Fact]
    public void AnInvalidPlacementOrDuplicateOutputCannotMakeAValidProjectUnsavable()
    {
        var document = New();
        var output = new EntityOutput();
        var first = new ProjectEntity { Outputs = [output] };
        var second = new ProjectEntity();
        document.AddEntity(first);
        document.AddEntity(second);
        Assert.Throws<InvalidDataException>(() => document.AddEntity(new() { X = 65537 }));
        Assert.Throws<InvalidDataException>(() => document.AddEntity(new() { Outputs = [output] }));
        Assert.Throws<InvalidDataException>(() => document.UpdateEntity(second.Id, e => e.Outputs.Add(output)));
        Assert.Throws<InvalidDataException>(() => document.UpdateEntity(second.Id, e => e.Y = -65537));
        Assert.Equal(2, document.Project.Entities.Count);
        Assert.Empty(document.Project.Entities[1].Outputs);
        document.Project.Validate();
    }

    [Fact]
    public void RetainingAnEditCallbackArgumentCannotChangeTheRecordedEntity()
    {
        var document = New();
        var entity = new ProjectEntity();
        document.AddEntity(entity);
        ProjectEntity? retained = null;
        document.UpdateEntity(entity.Id, e => { e.Properties["name"] = "east"; retained = e; });
        retained!.Properties["name"] = "west";
        document.Undo();
        document.Redo();
        Assert.Equal("east", Assert.Single(document.Project.Entities).Properties["name"]!.GetValue<string>());
    }

    [Fact]
    public void RejectedSettingsCannotMutateLiveAssetsLayersClassesOrTerrains()
    {
        var document = New();
        var project = document.Project;
        project.Assets.Add(new() { Entry = "scripts/one.lua", File = "one.lua" });
        project.EntityClasses.Add(new() { Name = "door", RuntimeClass = "point_console" });
        project.Terrains.Add(new() { Tiles = new() { [15] = 1 } });
        project.Layers[0].TerrainCells[0] = project.Terrains[0].Id;
        string before = JsonSerializer.Serialize(project);
        Assert.Throws<InvalidDataException>(() => LevelSettingsEditor.Edit(document, "Bad settings", p =>
        {
            p.Assets[0].File = "other.lua";
            p.EntityClasses[0].Defaults["key"] = 1;
            p.Layers[0].Cells[0] = -1;
            p.Layers[0].TerrainCells.Clear();
            p.Terrains[0].Tiles.Clear();
            p.Name = "";
        }));
        Assert.Equal(before, JsonSerializer.Serialize(project));
        Assert.False(document.Dirty);
        Assert.False(document.CanUndo);
    }

    [Fact]
    public void AcceptedSettingsRetainOnlyTheCommittedSnapshot()
    {
        var document = New();
        LevelProject? retained = null;
        LevelSettingsEditor.Edit(document, "Set author", p => { p.Metadata["author"] = "A"; retained = p; });
        retained!.Metadata["author"] = "B";
        retained.Layers[0].Cells[0] = 2;
        document.Undo();
        document.Redo();
        Assert.Equal("A", document.Project.Metadata["author"]!.GetValue<string>());
        Assert.Equal(1, document.Project.Layers[0].Cells[0]);
    }
}
