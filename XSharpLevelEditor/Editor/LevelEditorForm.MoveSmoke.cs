using System.Reflection;
using XSharp.LevelEditing;
namespace XSharp.Editor;
public partial class LevelEditorForm
{
    private static void RunMoveSmoke(string root)
    {
        void Need(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        string path=Path.Combine(root,"Move.xproject"); ProjectTemplate.Create(path,"Move",32,16);
        using var form=new LevelEditorForm(null,new RecentProjectStore(Path.Combine(root,"move-recent.json")));
        form.catalog=EditorCatalog.Load(); form.LoadProject(path);
        var document=form.document!; var canvas=form.canvas; var layer=canvas.Layer!;
        Point Screen(int x,int y)=>new((int)(canvas.Offset.X+x*canvas.Zoom),(int)(canvas.Offset.Y+y*canvas.Zoom));
        void Mouse(string method,Point point)=>typeof(MapCanvas).GetMethod(method,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(canvas,[new MouseEventArgs(MouseButtons.Left,1,point.X,point.Y,0)]);
        void Key(string method,Keys key)=>typeof(MapCanvas).GetMethod(method,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(canvas,[new KeyEventArgs(key)]);
        var buttons=form.tools.Items.OfType<ToolStripButton>().Where(b=>b.Tag is MapTool).ToArray();
        Need(buttons[1].Tag is MapTool.Pan&&buttons[2].Tag is MapTool.Move,"Move is not immediately after Pan.");
        Need(form.deleteItem.ShortcutKeys==Keys.None&&form.copyItem.ShortcutKeys==Keys.None&&form.pasteItem.ShortcutKeys==Keys.None,"Map shortcuts are still registered globally.");
        var entity=new ProjectEntity{ClassName="logic_timer",X=400,Y=100}; document.AddEntity(entity); form.SelectEntity(entity.Id);
        int entityCount=document.Project.Entities.Count;
        Need(!form.DispatchCanvasShortcut(Keys.Delete,false)&&!form.DispatchCanvasShortcut(Keys.Control|Keys.V,false)&&document.Project.Entities.Count==entityCount,"A noncanvas Delete/paste touched map entities.");
        form.AddOutput(); form.RefreshSelection(); form.outputs.CurrentCell=form.outputs.Rows[0].Cells[0];
        var args=new KeyEventArgs(Keys.Delete); form.OutputKeyDown(form.outputs,args);
        Need(args.Handled&&document.Project.Entities.Single(e=>e.Id==entity.Id).Outputs.Count==0&&document.Project.Entities.Count==entityCount,"Output Delete did not remove only the output.");
        // Make a two-cell source selection and paste it at a different pointer location.
        document.Line(layer.Name,1,1,2,1,2); form.SelectTool(MapTool.Select); canvas.ViewAt(0,0);
        Mouse("OnMouseDown",Screen(17,17)); Mouse("OnMouseMove",Screen(47,31)); Mouse("OnMouseUp",Screen(47,31));
        document.Paint(layer.Name,5,3,3); document.Paint(layer.Name,6,3,1);
        canvas.Copy(); Mouse("OnMouseMove",Screen(81,49)); canvas.Paste();
        Need(canvas.Tool==MapTool.Move&&canvas.Selection==new Rectangle(5,3,2,1)&&buttons[2].Checked,"Paste did not select the pasted cells and activate Move.");
        var before=layer.Cells.ToArray(); Mouse("OnMouseDown",Screen(81,49)); Mouse("OnMouseMove",Screen(113,65));
        Need(before.SequenceEqual(layer.Cells),"Dragging changed source cells before commit.");
        Mouse("OnMouseUp",Screen(113,65));
        Need(canvas.Selection==new Rectangle(7,4,2,1)&&layer.Cells[4*32+7]==2&&layer.Cells[3*32+5]==3&&layer.Cells[3*32+6]==1,"Moving pasted cells erased the covered destination.");
        document.Undo(); Need(before.SequenceEqual(layer.Cells),"One undo did not restore the entire tile move."); document.Redo();
        var moved=layer.Cells.ToArray(); Mouse("OnMouseDown",Screen(113,65)); Mouse("OnMouseMove",Screen(145,97));
        typeof(MapCanvas).GetMethod("ProcessCmdKey",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(canvas,[new Message(),Keys.Escape]); Mouse("OnMouseUp",Screen(145,97));
        Need(moved.SequenceEqual(layer.Cells),"Escape committed a cancelled tile move.");
        form.SelectTool(MapTool.Pencil); Key("OnKeyDown",Keys.V); Key("OnKeyDown",Keys.V);
        Need(canvas.ActiveTool==MapTool.Move&&canvas.Cursor==Cursors.SizeAll,"Held V did not activate temporary Move.");
        Key("OnKeyUp",Keys.V); Need(canvas.ActiveTool==MapTool.Pencil,"Release V did not restore the chosen tool.");
        Key("OnKeyDown",Keys.Control|Keys.V); Need(canvas.ActiveTool==MapTool.Pencil,"Ctrl+V was intercepted as held Move.");
        form.SelectEntity(entity.Id); form.UpdatePositionPresentation(new(224,176)); form.DuplicateEntity();
        var duplicate=form.Selected!; Need(duplicate.Id!=entity.Id&&duplicate.X==224&&duplicate.Y==176&&document.Project.Entities.Single(e=>e.Id==entity.Id).X==400,"Duplicate did not appear selected at the cursor position.");
        document.Undo(); Need(document.Project.Entities.All(e=>e.Id!=duplicate.Id),"Duplicate was not one undoable insertion.");
        document.Save();
        RunTileSelectionSmoke(form);
    }
}
