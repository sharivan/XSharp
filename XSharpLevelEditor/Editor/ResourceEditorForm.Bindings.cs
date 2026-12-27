namespace XSharp.Editor;

partial class ResourceEditorForm
{
    private void InitializeBindings()
    {
        mapView.GridSize = 16;
        tileView.GridSize = 8;
        paletteView.GridSize = 4;
        paletteView.AllowDrag = false;
        mapId.ValueChanged += (_, _) => SelectMap();
        quadrant.SelectedIndexChanged += (_, _) => SelectMap();
        tileId.ValueChanged += (_, _) => ApplyCell();
        bank.ValueChanged += (_, _) => ApplyCell();
        collision.ValueChanged += (_, _) =>
        {
            if (updating) return;
            session.SetCollision((int)collision.Value);
            RefreshHistory();
        };
        mirrored.CheckedChanged += (_, _) => ApplyCell();
        flipped.CheckedChanged += (_, _) => ApplyCell();
        priority.CheckedChanged += (_, _) => ApplyCell();
        addMap.Click += (_, _) => { if (session.AddMap(duplicate: true)) RefreshFields(); };
        addTile.Click += (_, _) => { if (session.AddTile(duplicate: false)) RefreshFields(); };
        duplicateTile.Click += (_, _) => { if (session.AddTile(duplicate: true)) RefreshFields(); };
        accept.Click += (_, _) =>
        {
            if (session == null) return;
            try { accepted = session.Changes(); }
            catch (Exception error) when (XSharp.LevelEditing.ProjectDiagnostics.Recoverable(error))
            {
                DialogResult = DialogResult.None;
                MessageBox.Show(this, error.Message, "Tile resources", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        undo.Click += (_, _) => NavigateHistory(false);
        redo.Click += (_, _) => NavigateHistory(true);
    }
}
