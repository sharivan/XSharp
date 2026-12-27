using System.Text.Json;
using System.Text.Json.Nodes;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class TiledObjectTests
{
    private static LevelProject Project()
    {
        var project = new LevelProject();
        project.Layers.Add(new() { Cells = Enumerable.Repeat(-1, project.Width * project.Height).ToArray() });
        project.Metadata["spawn"] = ProjectTemplate.Position(1, 2);
        project.Metadata["camera"] = ProjectTemplate.Position(0, 0);
        project.Checkpoints.Add(new JsonObject
        {
            ["id"] = 0, ["spawn"] = ProjectTemplate.Position(1, 2), ["camera"] = ProjectTemplate.Position(0, 0),
            ["boundingBox"] = LevelSettingsEditor.Box(new(0, 0, project.Width * 16, project.Height * 16))
        });
        return project;
    }

    private static void Import(TiledObjects reader, string objects, double x = 0, double y = 0, bool visible = true)
    {
        using var layer = JsonDocument.Parse("""{"type":"objectgroup","name":"Actors","objects":""" + objects + "}");
        reader.Import(layer.RootElement, x, y, visible);
    }

    [Fact]
    public void CrossLayerIdsAndOutputsSurviveSaveReopenAndRuntimePreflight()
    {
        string directory = Path.Combine(Path.GetTempPath(), "xsharp-tiled-objects-" + Guid.NewGuid().ToString("N"));
        try
        {
            string path = Path.Combine(directory, "fixture.xproject");
            var project = ProjectTemplate.Create(path);
            var warnings = new List<string>();
            var reader = new TiledObjects(project, warnings);
            Import(reader, """
                [
                  {"id":101,"class":"Custom.Clock","name":"clock","point":true,"x":1.5,"y":8,"properties":[
                    {"name":"runtimeClass","type":"string","value":"logic_timer"},
                    {"name":"Interval","type":"int","value":20},
                    {"name":"StartDisabled","type":"bool","value":false},
                    {"name":"RefireTime","type":"float","value":0.125},
                    {"name":"Parent","type":"object","value":211},
                    {"name":"OnTimer","type":"class","propertytype":"Output","value":{
                        "target":211,"input":"Print","parameter":"room: west, slot: 2","delay":0.5,"once":true}},
                    {"name":"outputs","type":"string","value":"[{\"output\":\"OnTimer\",\"target\":\"!self\",\"input\":\"Disable\",\"maxFireCount\":2,\"overrideParameter\":true}]"}
                  ]}
                ]
                """, 16, 0.25);
            Import(reader, """
                [
                  {"id":211,"type":"point_console","name":"label","x":48,"y":26,"properties":[
                    {"name":"TargetName","type":"string","value":"console"},
                    {"name":"message","type":"string","value":"Olá!"}]},
                  {"id":213,"name":"label","x":64,"y":34,"properties":[
                    {"name":"classname","type":"string","value":"point_console"},
                    {"name":"Parent","type":"object","value":0}]}
                ]
                """);
            reader.Finish();
            Assert.Empty(warnings);
            ProjectStorage.Save(project, path);
            var reopened = ProjectStorage.Load(path);
            Assert.Equal(3, reopened.Entities.Count);
            var clock = reopened.Entities[0];
            var console = reopened.Entities[1];
            Assert.Equal("Custom.Clock", clock.ClassName);
            Assert.Equal("logic_timer", Assert.Single(reopened.EntityClasses).RuntimeClass);
            Assert.Equal("clock", clock.TargetName);
            Assert.Equal(17.5, clock.X);
            Assert.Equal(8.25, clock.Y);
            Assert.Equal(20, clock.Properties["Interval"]!.GetValue<int>());
            Assert.False(clock.Properties["StartDisabled"]!.GetValue<bool>());
            Assert.Equal(0.125, clock.Properties["RefireTime"]!.GetValue<double>());
            Assert.Equal(console.Id.ToString(), clock.Properties["Parent"]!.GetValue<string>());
            Assert.Equal("console", console.TargetName);
            Assert.Equal("Olá!", console.Properties["message"]!.GetValue<string>());
            Assert.Equal("point_console", reopened.Entities[2].ClassName);
            Assert.Equal("label", reopened.Entities[2].TargetName);
            Assert.False(reopened.Entities[2].Properties.ContainsKey("Parent"));
            Assert.Equal(2, clock.Outputs.Count);
            Assert.Equal("OnTimer", clock.Outputs[0].Output);
            Assert.Equal(console.Id.ToString(), clock.Outputs[0].Target);
            Assert.Equal("Print", clock.Outputs[0].Input);
            Assert.Equal("room: west, slot: 2", clock.Outputs[0].Parameter);
            Assert.Equal(0.5, clock.Outputs[0].Delay);
            Assert.Equal(1, clock.Outputs[0].FireLimit);
            Assert.Equal("!self", clock.Outputs[1].Target);
            Assert.Equal(2, clock.Outputs[1].FireLimit);
            Assert.True(clock.Outputs[1].OverrideParameter);
            ProjectCompiler.Build(reopened, path, Path.Combine(directory, "fixture.xlevel"));
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void MarkersUseMapCoordinatesAndTriggersResolveToConsecutiveCheckpointIds()
    {
        var project = Project();
        var warnings = new List<string>();
        var reader = new TiledObjects(project, warnings);
        Import(reader, """
            [
              {"id":5,"type":"trigger_checkpoint_once","x":5,"y":4,"width":40,"height":12,
               "properties":[{"name":"Checkpoint","type":"object","value":21}]},
              {"id":6,"class":"trigger_checkpoint","x":10,"y":20,
               "properties":[{"name":"id","type":"object","value":20}]},
              {"id":7,"class":"trigger_camera_lock","x":8,"y":10,"width":32,"height":64,
               "properties":[{"name":"MinimumX","type":"int","value":18}]}
            ]
            """, 16.5, 2);
        Import(reader, """
            [
              {"id":20,"type":"checkpoint","x":82,"y":48,"properties":[{"name":"id","type":"int","value":2}]},
              {"id":21,"class":"checkpoint","x":12,"y":18,"width":320,"height":224,
               "properties":[{"name":"spawnX","type":"float","value":48.5},{"name":"spawnY","type":"int","value":72},
                             {"name":"cameraX","type":"int","value":15},{"name":"cameraY","type":"int","value":20}]},
              {"id":22,"type":"player_spawn","x":10,"y":24,"point":true}
            ]
            """, -8, 6);
        reader.Finish();
        Assert.Empty(warnings);
        project.Validate();
        LevelSettingsEditor.Validate(project);
        Assert.Equal(3, project.Checkpoints.Count);
        Assert.True(JsonNode.DeepEquals(ProjectTemplate.Position(2, 30), project.Metadata["spawn"]));
        Assert.True(JsonNode.DeepEquals(project.Metadata["spawn"], project.Checkpoints[0]!["spawn"]));
        Assert.True(JsonNode.DeepEquals(ProjectTemplate.Position(40.5, 78), project.Checkpoints[1]!["spawn"]));
        Assert.True(JsonNode.DeepEquals(ProjectTemplate.Position(7, 26), project.Checkpoints[1]!["camera"]));
        Assert.True(JsonNode.DeepEquals(ProjectTemplate.Position(74, 54), project.Checkpoints[2]!["spawn"]));
        Assert.Equal(new CameraRegion(4, 24, 320, 224), LevelSettingsEditor.Bounds(project.Checkpoints[1]!["boundingBox"]));
        Assert.Equal(new CameraRegion(0, 0, 1024, 512), LevelSettingsEditor.Bounds(project.Checkpoints[2]!["boundingBox"]));
        var area = project.Entities[0];
        Assert.Equal(1, area.Properties["Checkpoint"]!.GetValue<int>());
        Assert.Equal(2, project.Entities[1].Properties["id"]!.GetValue<int>());
        Assert.Equal(new CameraRegion(21.5, 6, 40, 12), CameraPreview.TriggerBounds(area));
        area.MoveTo(90, 100);
        Assert.Equal(new CameraRegion(90, 100, 40, 12), CameraPreview.TriggerBounds(area));
        var camera = project.Entities[2];
        Assert.Equal(new CameraRegion(24.5, 12, 32, 64), LevelSettingsEditor.Bounds(camera.Properties["boundingBox"]));
        Assert.Equal(34.5, camera.Properties["MinimumX"]!.GetValue<double>());
        Assert.Empty(camera.Properties["extensions"]!.AsArray());
    }

    [Fact]
    public void HiddenUnknownAndUnsupportedSourceIsRecoverableWithoutCreatingLiveObjects()
    {
        var project = Project();
        var warnings = new List<string>();
        var reader = new TiledObjects(project, warnings);
        Import(reader, """[{"id":1,"type":"spawn","x":48,"y":32}]""", visible: false);
        Import(reader, """
            [
              {"id":2,"class":"logic_timer","visible":false},
              {"id":3,"class":"Future.Custom","name":"future","properties":[{"name":"skin","type":"file","value":"../local.png"}]},
              {"id":4,"type":"trigger_once","polygon":[{"x":1,"y":1},{"x":5,"y":6},{"x":0,"y":7}]},
              {"id":5,"type":"trigger_once","width":24,"height":12,"rotation":45},
              {"id":6,"type":"trigger_once","ellipse":true,"width":48,"height":12},
              {"id":7,"template":"../local.tx","type":"logic_timer"},
              {"id":8,"type":"logic_timer","properties":[
                 {"name":"Parent","type":"object","value":2},
                 {"name":"OnTimer","type":"class","value":{"target":9,"input":"Enable"}},
                 {"name":"DesignerNotes","type":"class","value":{"note":"keep"}},
                 {"name":"Interval","type":"int","value":5}]}
            ]
            """);
        reader.Finish();
        Assert.Equal(1, LevelSettingsEditor.Number(project.Metadata["spawn"]!["x"]));
        var timer = Assert.Single(project.Entities);
        Assert.Empty(timer.Outputs);
        Assert.False(timer.Properties.ContainsKey("Parent"));
        Assert.False(timer.Properties.ContainsKey("DesignerNotes"));
        Assert.Equal(5, timer.Properties["Interval"]!.GetValue<int>());
        Assert.Contains(warnings, warning => warning.Contains("Future.Custom"));
        Assert.Contains(warnings, warning => warning.Contains("Parent"));
        Assert.Contains(warnings, warning => warning.Contains("OnTimer"));
        var archived = LevelProject.Clone(project).Metadata["tiledObjectLayers"]!.AsArray();
        Assert.Equal(2, archived.Count);
        Assert.False(archived[0]!["visible"]!.GetValue<bool>());
        var source = archived[1]!["layer"]!["objects"]!.AsArray();
        Assert.Equal("../local.png", source[1]!["properties"]![0]!["value"]!.GetValue<string>());
        Assert.Equal(3, source[2]!["polygon"]!.AsArray().Count);
        Assert.Equal("keep", source[6]!["properties"]![2]!["value"]!["note"]!.GetValue<string>());
    }

    [Fact]
    public void SplitterAxisIsInsideItsContactVolumeAndOriginAppliesBeforeWorldHitbox()
    {
        var project = Project();
        var reader = new TiledObjects(project, []);
        Import(reader, """[{"id":9,"type":"trigger_splitter","x":12,"y":9,"width":28,"height":18}]""", 2, 1);
        reader.Finish();
        var splitter = Assert.Single(project.Entities);
        Assert.Equal(28, splitter.X);
        Assert.Equal(19, splitter.Y);
        Assert.Equal(new CameraRegion(14, 10, 28, 18), CameraPreview.TriggerBounds(splitter));
        splitter.MoveTo(50, 30);
        var entries = ProjectCompiler.Compile(project, new Dictionary<string, byte[]>(), validateForRuntime: false);
        var properties = JsonNode.Parse(entries["entities/entities.json"])![0]!["Properties"]!.AsObject();
        var keys = properties.Select(p => p.Key).ToList();
        Assert.True(keys.IndexOf("origin") < keys.IndexOf("Hitbox"));
        Assert.Equal(50, LevelSettingsEditor.Number(properties["origin"]!["x"]));
        Assert.Equal(new CameraRegion(36, 21, 28, 18), LevelSettingsEditor.Bounds(properties["Hitbox"]));
    }

    [Fact]
    public void DeterministicConnectionsSupportSourceFieldsAndRejectInvalidSelectorsOrParentCycles()
    {
        static LevelProject Read()
        {
            var result = Project();
            var warnings = new List<string>();
            var reader = new TiledObjects(result, warnings);
            Import(reader, """
                [
                  {"id":1,"type":"logic_timer","properties":[
                    {"name":"Parent","type":"object","value":2},
                    {"name":"OnTimer","value":"console:Print::0.125:1"},
                    {"name":"OnTimerLow","value":"console\u001bSetMessage\u001ba:b,c\u001b0\u001b0"},
                    {"name":"OnTimerHigh","value":"!unknown:Enable"}]},
                  {"id":2,"type":"point_console","name":"console","properties":[{"name":"Parent","type":"object","value":1}]}
                ]
                """);
            reader.Finish();
            Assert.Contains(warnings, warning => warning.Contains("Parent"));
            Assert.Contains(warnings, warning => warning.Contains("OnTimerHigh"));
            return result;
        }
        var first = Read();
        var timer = first.Entities[0];
        Assert.Equal(first.Entities[1].Id.ToString(), timer.Properties["Parent"]!.GetValue<string>());
        Assert.False(first.Entities[1].Properties.ContainsKey("Parent"));
        Assert.Equal(2, timer.Outputs.Count);
        Assert.Equal(1, timer.Outputs[0].FireLimit);
        Assert.Equal(0.125, timer.Outputs[0].Delay);
        Assert.Equal("a:b,c", timer.Outputs[1].Parameter);
        Assert.Equal(-1, timer.Outputs[1].FireLimit);
        var second = Read();
        Assert.Equal(timer.Id, second.Entities[0].Id);
        Assert.Equal(timer.Outputs[1].Id, second.Entities[0].Outputs[1].Id);
        Assert.NotEqual(timer.Id, timer.Outputs[0].Id);
    }

    [Fact]
    public void AnonymousObjectsNeverReceiveLinksThroughSyntheticIds()
    {
        var project = Project();
        var warnings = new List<string>();
        var reader = new TiledObjects(project, warnings);
        Import(reader, """
            [
              {"type":"point_console","name":"anonymous"},
              {"id":2,"type":"logic_timer","properties":[
                {"name":"Parent","type":"object","value":-1},
                {"name":"OnTimer","type":"class","value":{"target":-1,"input":"Print"}}]}
            ]
            """);
        reader.Finish();
        Assert.False(project.Entities[1].Properties.ContainsKey("Parent"));
        Assert.Empty(project.Entities[1].Outputs);
        Assert.Contains(warnings, warning => warning.Contains("Parent"));
        Assert.Contains(warnings, warning => warning.Contains("OnTimer"));
    }

    [Theory]
    [InlineData("""[{"id":1,"type":"logic_timer"},{"id":1,"type":"logic_timer"}]""")]
    [InlineData("""[{"id":-1,"type":"logic_timer"}]""")]
    [InlineData("""[{"id":1,"type":"logic_timer","x":65537}]""")]
    [InlineData("""[{"id":1,"type":"trigger_once","x":65535,"width":12,"height":2}]""")]
    [InlineData("""[{"id":1,"type":"logic_timer","properties":[{"name":"A","value":1},{"name":"a","value":2}]}]""")]
    [InlineData("""[{"id":1,"type":"checkpoint","properties":[{"name":"id","type":"int","value":4}]}]""")]
    [InlineData("""[{"id":1,"type":"trigger_checkpoint","properties":[{"name":"id","type":"object","value":42}]}]""")]
    [InlineData("""[{"id":1,"type":"logic_timer","properties":[{"name":"runtimeClass","value":"point_console"}]}]""")]
    [InlineData("""[{"id":1,"type":"logic_timer","properties":[{"name":"outputs","type":"class","value":{"output":"OnTimer","input":"Enable","target":"!self","delay":-1}}]}]""")]
    public void AmbiguousIdentityAndInvalidGeometryFailBeforeSaving(string objects)
    {
        var reader = new TiledObjects(Project(), []);
        Assert.Throws<InvalidDataException>(() => { Import(reader, objects); reader.Finish(); });
    }
}
