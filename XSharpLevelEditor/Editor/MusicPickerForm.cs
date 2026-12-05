using System.Globalization;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal partial class MusicPickerForm : Form
{
    private IReadOnlyList<AudioLibraryEntry> entries = [];
    private readonly MusicPreview preview = new();
    private CancellationTokenSource? scanCancellation, previewCancellation;
    private string initialSelection = "";
    private string? defaultCategory;
    internal AudioLibraryEntry? SelectedTrack => tracks.SelectedItems.Count == 0 ? null : tracks.SelectedItems[0].Tag as AudioLibraryEntry;
    public MusicPickerForm()
    {
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) InitializeBindings();
    }
    internal MusicPickerForm(string soundRoot, string selected, string? category = null) : this()
    {
        root.Text = soundRoot;
        initialSelection = selected;
        defaultCategory = category;
        Shown += async (_, _) => await LoadLibrary();
    }
    internal static string SoundRoot(string projectPath)
    {
        foreach (string start in new[] { AppContext.BaseDirectory, Path.GetDirectoryName(projectPath)! })
            for (var directory = new DirectoryInfo(start); directory != null; directory = directory.Parent)
                if (File.Exists(Path.Combine(directory.FullName, "XSharp.sln")))
                    return Path.Combine(directory.FullName, "XSharp/Assets/Sounds");
        return new[] { Path.Combine(AppContext.BaseDirectory, "Assets/Sounds"), Path.Combine(Path.GetDirectoryName(projectPath)!, "Assets/Sounds") }
            .FirstOrDefault(Directory.Exists) ?? Path.Combine(AppContext.BaseDirectory, "Assets/Sounds");
    }
    private async Task LoadLibrary()
    {
        scanCancellation?.Cancel();
        scanCancellation?.Dispose();
        var cancellation = scanCancellation = new();
        status.Text = "Scanning available audio assets...";
        refresh.Enabled = false;
        try
        {
            string soundRoot = root.Text;
            var token = cancellation.Token;
            var scan = await Task.Run(() => AudioLibrary.Scan(soundRoot, token));
            if (IsDisposed || cancellation.IsCancellationRequested)
                return;
            SetEntries(scan.Entries, initialSelection);
            status.Text = $"{entries.Count} audio assets. Select a track, then Preview or Use selected." + (scan.Warnings.Count == 0 ? "" : $" {scan.Warnings.Count} manifest warning(s): {scan.Warnings[0]}");
        }
        catch (OperationCanceledException) { }
        catch (Exception error) { if (!IsDisposed) status.Text = error.Message; }
        finally { if (!IsDisposed) refresh.Enabled = true; }
    }
    internal void SetEntries(IReadOnlyList<AudioLibraryEntry> values, string selected = "")
    {
        entries = values;
        initialSelection = selected.Replace('\\', '/');
        kind.Items.Clear();
        kind.Items.AddRange(["All audio", "Music", "Effects", "Other audio"]);
        kind.SelectedItem = values.FirstOrDefault(v => v.RelativePath.Equals(initialSelection, StringComparison.OrdinalIgnoreCase))?.Kind ?? defaultCategory ?? (values.Any(v => v.Kind == "Music") ? "Music" : "All audio");
        folders.Items.Clear();
        folders.Items.Add("All folders");
        folders.Items.AddRange(values.Select(v => v.Folder).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(v => v).Cast<object>().ToArray());
        folders.SelectedIndex = 0;
        FilterTracks();
    }
    private void FilterTracks()
    {
        string query = search.Text.Trim(), category = kind.SelectedItem?.ToString() ?? "All audio", folder = folders.SelectedItem?.ToString() ?? "All folders";
        tracks.BeginUpdate();
        tracks.Items.Clear();
        foreach (var entry in entries.Where(e => (category == "All audio" || category == e.Kind) && (folder == "All folders" || folder == e.Folder)
            && e.RelativePath.Contains(query, StringComparison.OrdinalIgnoreCase)))
        {
            var row = new ListViewItem(entry.Name) { Tag = entry };
            row.SubItems.Add(entry.Folder);
            row.SubItems.Add(entry.Format);
            row.SubItems.Add(entry.Seconds?.ToString("0.00 's'", CultureInfo.InvariantCulture) ?? "On preview");
            row.SubItems.Add(entry.Metadata?.Loop == null ? "—" : "Yes");
            tracks.Items.Add(row);
            if (entry.RelativePath.Equals(initialSelection, StringComparison.OrdinalIgnoreCase))
                row.Selected = true;
        }
        if (tracks.SelectedItems.Count == 0 && tracks.Items.Count != 0)
            tracks.Items[0].Selected = true;
        tracks.EndUpdate();
        if (tracks.SelectedItems.Count != 0)
            tracks.SelectedItems[0].EnsureVisible();
        SelectedChanged(this, EventArgs.Empty);
    }
    private void SelectedChanged(object? sender, EventArgs e)
    {
        StopPreview();
        var track = SelectedTrack;
        accept.Enabled = play.Enabled = track != null;
        details.Text = track == null ? "No matching audio assets." : track.RelativePath + (track.Metadata?.Loop is { } loop
            ? $"\r\nManifest loop: {(double) loop.StartFrame / track.Metadata.SampleRate:0.000}s → {(double) loop.EndFrameExclusive / track.Metadata.SampleRate:0.000}s (exclusive end)."
            : "\r\nNo native loop in the manifest. Preview plays once.");
    }
    private async void PreviewClick(object? sender, EventArgs e)
    {
        if (SelectedTrack is not { } track)
            return;
        StopPreview();
        var cancellation = previewCancellation = new();
        play.Enabled = false;
        status.Text = "Decoding " + track.RelativePath + "...";
        MusicPreview.Clip? decoded = null;
        try
        {
            decoded = await MusicPreview.DecodeAsync(track, loopPreview.Checked, cancellation.Token);
            if (IsDisposed || cancellation.IsCancellationRequested)
                return;
            if (tracks.SelectedItems.Count != 0)
                tracks.SelectedItems[0].SubItems[3].Text = ((double) decoded.Sound.Stream.Length / decoded.Sound.Stream.BlockAlign / decoded.Sound.Stream.SampleRate).ToString("0.00 's'", CultureInfo.InvariantCulture);
            var ready = decoded;
            decoded = null;
            preview.Play(ready, volume.Value / 100f);
            status.Text = "Preview: " + track.RelativePath;
        }
        catch (OperationCanceledException) { }
        catch (Exception error) { if (!IsDisposed) status.Text = "Preview failed: " + error.Message; }
        finally { decoded?.Dispose(); if (!IsDisposed && ReferenceEquals(previewCancellation, cancellation)) play.Enabled = SelectedTrack != null; }
    }
    private void StopPreview()
    {
        previewCancellation?.Cancel();
        previewCancellation?.Dispose();
        previewCancellation = null;
        preview.Stop();
        if (!IsDisposed)
            play.Enabled = SelectedTrack != null;
    }
    private void AcceptClick(object? sender, EventArgs e)
    {
        if (SelectedTrack != null)
        {
            StopPreview();
            DialogResult = DialogResult.OK;
        }
    }
    private void ReleasePreview()
    {
        scanCancellation?.Cancel();
        scanCancellation?.Dispose();
        scanCancellation = null;
        StopPreview();
        preview.Dispose();
    }
    private void UpdatePosition(object? sender, EventArgs e)
    {
        position.Text = preview.Playing ? $"{preview.Position:0.0}s" : "Stopped";
        if (preview.LastError is { } error)
            status.Text = "Preview failed: " + error.Message;
    }
}
