using XSharp.Engine.Sound;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal partial class MusicPickerForm
{
    /// <summary>Exercise real decoder, PCM loop provider, picker bindings and optional muted hardware output.</summary>
    internal static string RunSmoke(bool device = false)
    {
        void Need(bool value, string message)
        {
            if (!value)
                throw new InvalidOperationException(message);
        }
        string? repository = null;
        foreach (string start in new[] { AppContext.BaseDirectory, Environment.CurrentDirectory })
            for (var folder = new DirectoryInfo(start); folder != null; folder = folder.Parent)
                if (File.Exists(Path.Combine(folder.FullName, "XSharp.sln")))
                {
                    repository = folder.FullName;
                    break;
                }
        if (repository == null)
            throw new DirectoryNotFoundException("Run music validation from the repository build output.");
        string fixtures = Path.Combine(repository, "XSharp.Audio.Tests/Fixtures");
        var scan = AudioLibrary.Scan(fixtures);
        Need(scan.Entries.Count == 3 && scan.Warnings.Count == 0, "Fixture library scan failed.");
        using (var picker = new MusicPickerForm())
        {
            _ = picker.Handle;
            _ = picker.tracks.Handle;
            picker.SetEntries(scan.Entries, "TONE.FLAC");
            Need(picker.SelectedTrack?.RelativePath == "tone.flac" && picker.accept.Enabled, "Current music selection was not restored.");
            picker.search.Text = "tone.mp3";
            Need(picker.tracks.Items.Count == 1 && picker.SelectedTrack?.Format == "MP3", "Music search/filter binding failed.");
            using var canvas = new Bitmap(picker.Width, picker.Height);
            picker.DrawToBitmap(canvas, new Rectangle(0, 0, canvas.Width, canvas.Height));
        }
        using (var entityPicker = new MusicPickerForm(fixtures, "", "All audio"))
        {
            _ = entityPicker.Handle;
            _ = entityPicker.tracks.Handle;
            entityPicker.SetEntries(scan.Entries.Select(e => e with { Kind = e.Format == "MP3" ? "Music" : "Effects" }).ToArray());
            Need(entityPicker.kind.SelectedItem?.ToString() == "All audio" && entityPicker.tracks.Items.Count == 3, "Entity picker incorrectly defaults to music-only filtering.");
        }
        foreach (var track in scan.Entries)
        {
            using (var clip = MusicPreview.DecodeAsync(track, false, CancellationToken.None).GetAwaiter().GetResult())
            {
                Need(clip.Stream.LoopPoint == -1, "Disabling preview loop was ignored.");
                byte[] pcm = new byte[(int) clip.Sound.Stream.Length + clip.Sound.Stream.BlockAlign * 128];
                Need(clip.Stream.Read(pcm, 0, pcm.Length) == clip.Sound.Stream.Length && clip.Stream.Read(pcm, 0, pcm.Length) == 0, "Finite preview did not finish at its decoded end.");
            }
            using var loop = MusicPreview.DecodeAsync(track, true, CancellationToken.None).GetAwaiter().GetResult();
            Need(loop.Stream.LoopPoint == track.Metadata!.Loop.StartFrame * loop.Sound.Stream.BlockAlign, "Manifest loop was not converted to PCM bytes.");
            int bytes = (int) loop.Sound.Stream.Length + loop.Sound.Stream.BlockAlign * 256;
            byte[] buffer = new byte[bytes];
            Need(loop.Stream.Read(buffer, 0, bytes) == bytes && loop.Stream.Playing, "Looping preview stopped at the first end.");
            var muted = new ChannelVolumeProvider(loop.Stream) { Volume = 0 };
            Array.Fill(buffer, (byte) 123);
            muted.Read(buffer, 0, buffer.Length);
            Need(buffer.All(b => b == 0), "Muted preview still emits PCM samples.");
        }
        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            try
            {
                using var unexpected = MusicPreview.DecodeAsync(scan.Entries[0], true, cancelled.Token).GetAwaiter().GetResult();
                throw new InvalidOperationException("Decode ignored cancellation.");
            }
            catch (OperationCanceledException) { }
        }
        if (device)
            foreach (var track in scan.Entries)
            {
                using var player = new MusicPreview();
                player.Play(MusicPreview.DecodeAsync(track, false, CancellationToken.None).GetAwaiter().GetResult(), 0);
                var timeout = System.Diagnostics.Stopwatch.StartNew();
                while (player.Playing && timeout.Elapsed < TimeSpan.FromSeconds(5))
                    Thread.Sleep(10);
                Need(!player.Playing && player.LastError == null, "Muted physical preview did not finish successfully.");
                player.Stop();
            }
        return "Passed: searchable picker/current selection, WAV/FLAC/MP3 decoding, finite completion, native PCM loop boundaries, muted sample provider and decode cancellation. "
            + (device ? "All three formats also completed through the physical output device at zero preview volume." : "No physical audio output device was opened.");
    }
}
