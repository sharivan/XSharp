namespace XSharp.LevelEditing;

/// <summary>An undo-aware pasted selection whose covered cells are restored when it is repositioned.</summary>
public sealed class MovableTilePaste
{
    internal MapDocument Owner = null!;
    internal string Layer = "";
    public string LayerName => Layer;
    internal TileStamp Stamp = null!;
    internal MovableTilePaste() { }
    internal Dictionary<int, (int Tile, Guid? Terrain)> Underlay = [];
    internal Guid Revision;
    internal bool Present;
    public int X { get; internal set; }
    public int Y { get; internal set; }
    public int Width => Stamp.Width;
    public int Height => Stamp.Height;
    public bool CanMove => Owner.IsCurrentPaste(this);
    /// <summary>The covered source cell for a drag preview; null outside the pasted footprint.</summary>
    public int? CoveredTile(int x, int y) => x >= X && y >= Y && x < X + Width && y < Y + Height
        ? Underlay.GetValueOrDefault((y - Y) * Width + x - X).Tile : null;
}

public sealed partial class MapDocument
{
    internal bool IsCurrentPaste(MovableTilePaste paste) => ReferenceEquals(paste.Owner, this) && paste.Present && paste.Revision == revision;

    /// <summary>Pastes with a retained underlay. Later unrelated edits finalize the placement.</summary>
    public MovableTilePaste PasteMovable(string layerName, int x, int y, TileStamp stamp)
    {
        EndStroke();
        var layer = Layer(layerName); var size = Size(layer);
        if (layer.Locked) throw new InvalidOperationException("The selected layer is locked.");
        if (stamp.Width <= 0 || stamp.Height <= 0 || (long)stamp.Width * stamp.Height != stamp.Cells.Length)
            throw new ArgumentException("Invalid tile stamp.", nameof(stamp));
        int left = System.Math.Max(0, x), top = System.Math.Max(0, y), right = System.Math.Min(size.Width, x + stamp.Width), bottom = System.Math.Min(size.Height, y + stamp.Height);
        if (right <= left || bottom <= top) throw new ArgumentOutOfRangeException(nameof(x));
        var clipped = new int[(right - left) * (bottom - top)];
        for (int row = top; row < bottom; row++) for (int col = left; col < right; col++) clipped[(row - top) * (right - left) + col - left] = stamp.Cells[(row - y) * stamp.Width + col - x];
        var paste = new MovableTilePaste { Owner = this, Layer = layerName, Stamp = new(right - left, bottom - top, clipped), X = left, Y = top };
        PlacePaste(paste, left, top, initial: true); return paste;
    }
    public void MovePaste(MovableTilePaste paste, int x, int y)
    {
        EndStroke();
        if (!IsCurrentPaste(paste)) throw new InvalidOperationException("The pasted selection has been finalized by another edit.");
        if (x == paste.X && y == paste.Y) return;
        PlacePaste(paste, x, y, initial: false);
    }
    private void PlacePaste(MovableTilePaste paste, int x, int y, bool initial)
    {
        var layer = Layer(paste.Layer); var size = Size(layer);
        if (layer.Locked) throw new InvalidOperationException("The selected layer is locked.");
        if (x < 0 || y < 0 || (long)x + paste.Width > size.Width || (long)y + paste.Height > size.Height) throw new ArgumentOutOfRangeException(nameof(x));
        int oldX = paste.X, oldY = paste.Y;
        Guid beforeRevision = revision, afterRevision = Guid.NewGuid();
        var oldUnderlay = paste.Underlay;
        var before = new Dictionary<int, (int Tile, Guid? Terrain)>();
        int Index(int col, int row) => row * size.Width + col;
        void Remember(int cx, int cy) => before.TryAdd(Index(cx, cy), State(layer, Index(cx, cy)));
        for (int row = 0; row < paste.Height; row++) for (int col = 0; col < paste.Width; col++)
        { if (!initial) Remember(oldX + col, oldY + row); Remember(x + col, y + row); }
        var after = new Dictionary<int, (int Tile, Guid? Terrain)>(before);
        if (!initial) for (int row = 0; row < paste.Height; row++) for (int col = 0; col < paste.Width; col++)
            after[Index(oldX + col, oldY + row)] = oldUnderlay[row * paste.Width + col];
        var newUnderlay = new Dictionary<int, (int Tile, Guid? Terrain)>();
        for (int row = 0; row < paste.Height; row++) for (int col = 0; col < paste.Width; col++)
        {
            int slot = row * paste.Width + col, index = Index(x + col, y + row);
            newUnderlay[slot] = after[index]; after[index] = (paste.Stamp.Cells[slot], null);
        }
        void ApplyPaste(Dictionary<int, (int Tile, Guid? Terrain)> cells, int px, int py, Dictionary<int, (int Tile, Guid? Terrain)> covered, Guid rev, bool present)
        {
            foreach (var (index, cell) in cells) Assign(layer, index, cell.Tile, cell.Terrain);
            paste.X = px; paste.Y = py; paste.Underlay = covered; paste.Revision = rev; paste.Present = present;
        }
        void Redo() => ApplyPaste(after, x, y, newUnderlay, afterRevision, true);
        Redo();
        Push(initial ? "Paste tiles" : "Move pasted tiles", () => ApplyPaste(before, oldX, oldY, oldUnderlay, beforeRevision, !initial), Redo, before.Count, afterRevision);
    }
}
