using NAudio.Wave;
using XSharp.Engine.Sound;
using XSharp.LevelEditing;

namespace XSharp.Editor;

/// <summary>Uses the game's decoder/PCM loop provider without creating a BaseEngine or renderer.</summary>
internal sealed class MusicPreview : IDisposable
{
    private WaveOutEvent? output;
    private Clip? clip;
    private ChannelVolumeProvider? mix;
    internal Exception? LastError
    {
        get; private set;
    }
    internal bool Playing => output?.PlaybackState == PlaybackState.Playing;
    internal double Position => clip == null ? 0 : (double) clip.Stream.Position / clip.Sound.Stream.BlockAlign / clip.Sound.Stream.SampleRate;
    internal float Volume
    {
        set
        {
            if (mix != null)
                mix.Volume = value;
        }
    }
    internal sealed class Clip(PrecachedSound sound, NAudioSoundStream stream) : IDisposable
    {
        internal PrecachedSound Sound { get; } = sound;
        internal NAudioSoundStream Stream { get; } = stream;
        public void Dispose()
        {
            Stream.Dispose();
            Sound.Dispose();
        }
    }
    internal static Task<Clip> DecodeAsync(AudioLibraryEntry entry, bool loop, CancellationToken cancellationToken)
    {
        return Task.Run(() =>
    {
        cancellationToken.ThrowIfCancellationRequested();
        var decoded = new NAudioWaveStreamFactory().FromFile(entry.FullPath);
        try
        {
            entry.Metadata?.ValidateContent(decoded);
            cancellationToken.ThrowIfCancellationRequested();
            long stop = decoded.Length, start = -1;
            if (entry.Metadata != null)
            {
                var range = entry.Metadata.GetByteRange(decoded);
                stop = range.Stop;
                if (loop)
                    start = range.Loop;
            }
            var sound = new PrecachedSound("editor-preview", entry.RelativePath, decoded, entry.Metadata);
            return new Clip(sound, new NAudioSoundStream(sound, stop, start));
        }
        catch { decoded.Dispose(); throw; }
    }, cancellationToken);
    }

    internal void Play(Clip value, float volume)
    {
        Stop();
        clip = value;
        try
        {
            // Do not capture WinForms synchronization context for driver notifications.
            var context = SynchronizationContext.Current;
            try
            {
                SynchronizationContext.SetSynchronizationContext(null);
                output = new WaveOutEvent();
            }
            finally { SynchronizationContext.SetSynchronizationContext(context); }
            LastError = null;
            var active = output;
            output.PlaybackStopped += (_, e) => { if (ReferenceEquals(output, active)) LastError = e.Exception; };
            mix = new ChannelVolumeProvider(value.Stream) { Volume = volume };
            output.Init(mix);
            output.Play();
        }
        catch { Stop(); throw; }
    }
    internal void Stop()
    {
        var oldOutput = output;
        var oldClip = clip;
        output = null;
        mix = null;
        clip = null;
        try
        {
            oldOutput?.Stop();
        }
        catch (Exception error) { LastError = error; }
        finally
        {
            try
            {
                oldOutput?.Dispose();
            }
            catch (Exception error) { LastError = error; }
            finally { oldClip?.Dispose(); }
        }
    }
    public void Dispose()
    {
        Stop();
    }
}
