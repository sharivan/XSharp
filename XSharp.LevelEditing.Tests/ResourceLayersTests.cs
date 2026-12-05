using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using Xunit;
namespace XSharp.LevelEditing.Tests;
public sealed class ResourceLayersTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-resource-tests-" + Guid.NewGuid().ToString("N"));
    private MapDocument New()
    {
        string path = Path.Combine(root, "test.xproject"); ProjectTemplate.Create(path, "Layers", 32, 16); return MapDocument.Open(path);
    }
    [Fact] public void IndependentLayersAndLibrarySurviveBuildImportAndRebuild()
    {
        var doc = New(); var extra = doc.AddTileLayer("ForegroundLayout", "Details");
        extra.AboveActors = true; extra.Opacity = 0.5f; extra.UpLayerVisible = false; extra.Cells[0] = 1;
        for (int i = 0; i < 5; i++) doc.AddTileLayer("ForegroundLayout", "Layer" + i);
        var composition = new TileComposition { Name = "Reusable", Cells = [0,1,2,-1] }; doc.Project.Compositions.Add(composition);
        string output = Path.Combine(root, "test.xlevel"); doc.Build(output);
        var imported = ProjectStorage.Import(output, Path.Combine(root, "copy.xproject"));
        Assert.Equal(8, imported.Layers.Count); var found = imported.Layers.Single(l => l.Name == "Details");
        Assert.Equal(1,found.Cells[0]); Assert.True(found.AboveActors); Assert.Equal(0.5f,found.Opacity); Assert.False(found.UpLayerVisible);
        Assert.Equal(composition.Cells, imported.Compositions.Single().Cells); Assert.Equal(composition.Id, imported.Compositions.Single().Id);
        ProjectCompiler.Compile(imported,ProjectStorage.ReadAssets(imported,Path.Combine(root,"copy.xproject")));
        Assert.Throws<ArgumentException>(()=>doc.AddTileLayer("ForegroundLayout","Details"));
        Assert.Throws<InvalidOperationException>(()=>doc.RemoveTileLayer(doc.Project.Layers[0]));
    }
    [Fact] public void NativePackagesProduceEditableBlocksAndScenes()
    {
        var doc=New();var entries=ProjectCompiler.Compile(doc.Project,doc.Assets);entries.Remove("authoring/compositions.json");
        using var stream=new MemoryStream();ProjectCompiler.WriteArchive(entries,stream);stream.Position=0;
        var imported=ProjectStorage.Import(stream,Path.Combine(root,"native.xproject"));
        Assert.Contains(imported.Compositions,c=>c.Size==2);Assert.Contains(imported.Compositions,c=>c.Size==16);
        foreach(var c in imported.Compositions)Assert.Equal(c.Size*c.Size,c.Cells.Length);
        ProjectCompiler.Compile(imported,ProjectStorage.ReadAssets(imported,Path.Combine(root,"native.xproject")));
    }
    [Fact] public void PriorityPlanePreviewIsDisjointAndCombinedPixelsAreUnchanged()
    {
        var doc=New();var preview=new TilemapPreview(doc.Assets,"ForegroundTilemap");
        preview.Maps[1]!["cells"]![0]![0]!["upLayer"]=true;
        uint[] all=preview.Pixels(1),down=preview.Pixels(1,true,false),up=preview.Pixels(1,false,true);
        Assert.Contains(up,p=>p!=0);Assert.Contains(down,p=>p!=0);
        for(int i=0;i<256;i++){Assert.True(down[i]==0||up[i]==0);Assert.Equal(all[i],down[i]|up[i]);}
        Assert.All(preview.Pixels(1,false,false),p=>Assert.Equal(0u,p));
    }
    [Fact] public void LayerHistoryRestoresIdentityCellsAndOrdering()
    {
        var doc=New();var layer=doc.AddTileLayer("BackgroundLayout","Clouds");layer.Cells[0]=2;
        doc.MoveTileLayer(layer,-1);doc.Undo();Assert.Same(layer,doc.Project.Layers.Last());doc.Redo();Assert.Equal("Clouds",doc.Project.Layers[1].Name);
        doc.RemoveTileLayer(layer);doc.Undo();Assert.Same(layer,doc.Project.Layers[1]);Assert.Equal(2,layer.Cells[0]);
    }
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
