namespace XSharp.Editor;

partial class MusicPickerForm
{
    private void InitializeBindings()
    {
        search.TextChanged += (_, _) => FilterTracks();
        kind.SelectedIndexChanged += (_, _) => FilterTracks();
        folders.SelectedIndexChanged += (_, _) => FilterTracks();
        refresh.Click += async (_, _) => await LoadLibrary();
        tracks.SelectedIndexChanged += SelectedChanged;
        tracks.DoubleClick += PreviewClick;
        play.Click += PreviewClick;
        stop.Click += (_, _) => { StopPreview(); status.Text = "Preview stopped."; };
        loopPreview.CheckedChanged += (_, _) => StopPreview();
        volume.ValueChanged += (_, _) => preview.Volume = volume.Value / 100f;
        accept.Click += AcceptClick;
        timer.Tick += UpdatePosition;
        timer.Start();
    }
}
