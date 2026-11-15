using NAudio.Wave;

namespace XSharp.Engine.Sound;

public class NAudioSoundChannel : SoundChannel
{
    private WaveOutEvent player;
    private ISoundStream outputStream;
    private WaveFormat outputFormat;

    public override float Volume
    {
        get => player.Volume;
        set => player.Volume = value;
    }

    public NAudioSoundChannel(float volume = 1)
        : base(volume)
    {
        player = new WaveOutEvent()
        {
            Volume = volume
        };
    }

    protected override ISoundStream CreateSoundStream()
    {
        return new NAudioSoundStream();
    }

    public override void Dispose()
    {
        player.Dispose();

        base.Dispose();
    }

    protected override void Init(ISoundStream stream)
    {
        outputStream = stream;
        outputFormat = ((NAudioSoundStream)stream).WaveFormat;
        player.Init((NAudioSoundStream)stream);
    }

    protected override void Play()
    {
        var format = ((NAudioSoundStream)outputStream).WaveFormat;
        if (!format.Equals(outputFormat))
        {
            float volume = player.Volume;
            player.Dispose();
            player = new WaveOutEvent { Volume = volume };
            player.Init((NAudioSoundStream)outputStream);
            outputFormat = format;
        }
        player.Play();
    }

    public override void StopPlayer()
    {
        player.Stop();
    }
}