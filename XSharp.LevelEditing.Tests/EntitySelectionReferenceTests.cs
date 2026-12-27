using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class EntitySelectionReferenceTests
{
    private sealed class Relay
    {
        [Property("owner", Alias = "ownername")] public Entity? Owner { get; set; }
        [Input] public void Bind(Entity value) { }
    }

    private sealed class Message
    {
        [Input] public void Bind(string value) { }
    }

    [Fact]
    public void AGroupRebindsTypedIdsButPreservesLiteralFiltersAndAmbiguousParameters()
    {
        var owner = new ProjectEntity { ClassName = "logic_branch" };
        string token = "@" + owner.Id.ToString("N");
        var relay = new ProjectEntity
        {
            ClassName = "relay",
            Properties = new() { ["targetname"] = "both", ["ownername"] = token, ["message"] = token },
            Outputs = [
                new() { Target = "!self", Input = "Bind", Parameter = token },
                new() { Target = "both", Input = "Bind", Parameter = token }
            ]
        };
        relay.Outputs.Add(new() { Target = "@" + relay.Id.ToString("N"), Input = "Bind", Parameter = token });
        var message = new ProjectEntity { ClassName = "message", Properties = new() { ["targetname"] = "both" } };
        var pattern = new ProjectEntity { ClassName = "filter_activator_name", Properties = new() { ["FilterName"] = token } };
        var listener = new ProjectEntity { ClassName = "listener", Properties = new() { ["Branch01"] = owner.Id.ToString() } };
        var unrelated = new ProjectEntity { ClassName = "unrelated" };
        var document = new MapDocument(new LevelProject
        {
            Width = 1, Height = 1, Layers = [new() { Cells = [-1] }], Entities = [owner, relay, message, pattern, listener, unrelated]
        }, "entity-selection-references-test.xproject");
        static EntityClassSchema? Schema(ProjectEntity e) => e.ClassName switch
        {
            "relay" => EntitySchema.Describe(e.ClassName, typeof(Relay)),
            "message" => EntitySchema.Describe(e.ClassName, typeof(Message)),
            "filter_activator_name" => EntitySchema.Describe(e.ClassName, typeof(FilterActivatorName)),
            "listener" => EntitySchema.Describe(e.ClassName, typeof(LogicalBranchListener)),
            "unrelated" => throw new InvalidOperationException("Unrelated schema evaluated during duplication."),
            _ => null
        };

        var ids = document.DuplicateEntities([owner.Id, relay.Id, pattern.Id, listener.Id], 32, 64, Schema);
        var copied = document.Project.Entities.Single(e => e.Id == ids[1]);
        string mapped = "@" + ids[0].ToString("N");
        Assert.Equal(mapped, copied.Properties["ownername"]!.ToString());
        Assert.Equal(token, copied.Properties["message"]!.ToString());
        Assert.Equal(mapped, copied.Outputs[0].Parameter);
        Assert.Equal(token, copied.Outputs[1].Parameter);
        Assert.Equal("@" + copied.Id.ToString("N"), copied.Outputs[2].Target);
        Assert.Equal(mapped, copied.Outputs[2].Parameter);
        Assert.Equal(token, document.Project.Entities.Single(e => e.Id == ids[2]).Properties["FilterName"]!.ToString());
        Assert.Equal(ids[0].ToString(), document.Project.Entities.Single(e => e.Id == ids[3]).Properties["Branch01"]!.ToString());
        Assert.Equal(token, relay.Outputs[0].Parameter);
        document.Undo();
        Assert.Equal(6, document.Project.Entities.Count);
        Assert.False(document.Dirty);
    }
}
