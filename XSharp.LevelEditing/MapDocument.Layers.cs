namespace XSharp.LevelEditing;
public sealed partial class MapDocument
{
    public TileLayer AddTileLayer(string parent, string name, bool aboveActors = false)
    {
        var owner = Project.Layers.Single(l => l.Name == parent);
        if (parent is not ("ForegroundLayout" or "BackgroundLayout") || string.IsNullOrWhiteSpace(name) || Project.Layers.Any(l => l.Name == name)) throw new ArgumentException("Choose a unique layer name and a foreground/background layout.");
        var size = Size(owner);
        var layer = new TileLayer { Name = name, ParentLayout = parent, AboveActors = aboveActors, Width = size.Width, Height = size.Height, Tilemap = owner.Tilemap, Cells = Enumerable.Repeat(-1, size.Width * size.Height).ToArray() };
        Edit("Add tile layer", () => Project.Layers.Remove(layer), () => Project.Layers.Add(layer)); return layer;
    }
    public void RemoveTileLayer(TileLayer layer)
    {
        if (layer.Name is "ForegroundLayout" or "BackgroundLayout") throw new InvalidOperationException("The base layouts cannot be removed.");
        int index = Project.Layers.IndexOf(layer); if (index < 0) return;
        Edit("Remove tile layer", () => Project.Layers.Insert(index, layer), () => Project.Layers.Remove(layer));
    }
    public void MoveTileLayer(TileLayer layer, int delta)
    {
        int index = Project.Layers.IndexOf(layer), next = System.Math.Clamp(index + delta, 0, Project.Layers.Count - 1);
        if (index < 0 || index == next) return;
        void Move(int from, int to) { Project.Layers.RemoveAt(from); Project.Layers.Insert(to, layer); }
        Edit("Reorder tile layer", () => Move(next, index), () => Move(index, next));
    }
}
