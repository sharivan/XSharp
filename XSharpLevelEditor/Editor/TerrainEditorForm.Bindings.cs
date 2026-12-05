namespace XSharp.Editor;

partial class TerrainEditorForm
{
    private void InitializeBindings()
    {
        patterns.CellEndEdit += PatternEdited;
        patterns.CellContentClick += PatternClicked;
        patterns.DataError += (_, e) => e.ThrowException = false;
        accept.Click += AcceptClick;
    }
}
