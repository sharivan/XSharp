using XSharp.LevelEditing;
namespace XSharp.Editor;
public partial class LevelEditorForm
{
    private bool nonActivatingSmoke;
    protected override bool ShowWithoutActivation => nonActivatingSmoke;
    private static void RunResourceLayersSmoke(string root)
    {
        void Need(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        void Click(Button button) => typeof(Button).GetMethod("OnClick",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.Invoke(button,[EventArgs.Empty]);
        string path=Path.Combine(root,"Resources.xproject"); ProjectTemplate.Create(path,"Resources",32,16);
        using var form=new LevelEditorForm(null,new RecentProjectStore(Path.Combine(root,"resource-recent.json")),new WindowStateStore(Path.Combine(root,"resource-window.json")));
        form.catalog=EditorCatalog.Load();
        bool visual = Environment.GetEnvironmentVariable("XSHARP_EDITOR_VISUAL_SMOKE") == "1";
        if (visual) { form.nonActivatingSmoke=true;form.ShowInTaskbar=false;form.StartPosition=FormStartPosition.Manual;form.Location=new(-20000,-20000);form.Show(); }
        form.LoadProject(path);form.RefreshDocument();
        Need(form.layerTree.Nodes.Count==2 && form.layerTree.Nodes[0].Nodes[0].Text=="downlayer" && form.layerTree.Nodes[0].Nodes[1].Text=="uplayer","Native priority planes are not visible.");
        Click(form.addLayerButton);form.RefreshDocument();
        Need(form.document!.Project.Layers.Count==3 && form.canvas.Layer!.Name=="Layer 1","Adding/selecting a layer failed.");
        form.layerAboveActors.Checked=true;Need(form.canvas.Layer.AboveActors,"Layer order checkbox did not update the document.");
        form.layerTree.SelectedNode!.Nodes[0].Checked=false;Need(!form.canvas.Layer.DownLayerVisible,"Priority visibility did not update the model.");
        form.document.Undo();form.RefreshDocument();Need(form.canvas.Layer.DownLayerVisible,"Priority visibility is not undoable.");
        Click(form.removeLayerButton);form.RefreshDocument();Need(form.document.Project.Layers.Count==2,"Removing a layer failed.");
        form.document.Undo();form.RefreshDocument();Need(form.document.Project.Layers.Count==3,"Removing a layer is not undoable.");
        // The native upper plane must cover a decorative lower grid, regardless of source-list position.
        var owner=form.document.Project.Layers.First(l=>l.Name=="ForegroundLayout");owner.Cells[0]=1;
        var extra=form.document.Project.Layers.First(l=>l.Name=="Layer 1");extra.Cells[0]=2;extra.AboveActors=false;
        var map=form.images!.Preview(owner.Tilemap);map.Maps[1]!["cells"]![0]![0]!["upLayer"]=true;
        var resource=ProjectStorage.ReadJsonAsset(form.document.Assets[map.Entry]);resource["maps"]=map.Maps.DeepClone();
        form.document.Assets[map.Entry]=System.Text.Encoding.UTF8.GetBytes(resource.ToJsonString(LevelProject.JsonOptions));form.RebuildImages();map=form.images!.Preview(owner.Tilemap);
        using(var pixels=new Bitmap(16,16))
        using(var graphics=System.Drawing.Graphics.FromImage(pixels))
        {
            typeof(MapCanvas).GetMethod("DrawLayoutGrids",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.Invoke(form.canvas,[new ViewportGraphics(graphics),"ForegroundLayout",new Point(0,0),new Point(15,15)]);
            Need(unchecked((uint)pixels.GetPixel(1,1).ToArgb())==map.Pixels(1)[17],"Decorative lower grid covered native upper-plane pixels.");
        }
        using var browser=new ResourceBrowserForm(form.document,"ForegroundTilemap");if (visual) browser.ShowForSmoke(form);browser.RunSmoke();
        Need(form.document.Project.Compositions.Count==0,"Cancelled/detached resource editing mutated the document.");
        using var image=new Bitmap(form.Width,form.Height);form.DrawToBitmap(image,new(0,0,form.Width,form.Height)); image.Save(Path.Combine(Path.GetTempPath(),"xsharp-editor-layers.png"));
    }
}
