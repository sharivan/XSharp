using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Menus;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class MusicGainProbe : Entity, IStageMusicEffect
    {
        internal float Gain = 1;
        internal int Updates;
        public float StageMusicGain => Gain;
        public void AdvanceAudioFrame() => Updates++;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }
    private MusicGainProbe MusicSource(float gain)
    {
        var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(MusicGainProbe).AssemblyQualifiedName!]=new(typeof(MusicGainProbe)){Called=true};
        var source=engine.Entities.Create<MusicGainProbe>().Target;source.Gain=gain;
        source.Spawn();source.NotifySpawn();source.PostSpawn();return source;
    }
    private (Mock<SoundChannel>[] Channels,Mock<ISoundStream>[] Streams) MusicChannels()
    {
        var streams=Enumerable.Range(0,8).Select(_=>new Mock<ISoundStream>()).ToArray();
        var channels=Enumerable.Range(0,8).Select(i=>
        {
            var stream=streams[i];stream.SetupProperty(s=>s.Position,1024L);stream.SetupProperty(s=>s.LoopPoint,128L);
            stream.SetupProperty(s=>s.StopPoint,4096L);stream.SetupProperty(s=>s.Playing,true);
            var channel=new Mock<SoundChannel>(1f);
            channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(stream.Object);
            channel.SetupProperty(s=>s.TransitionGain,1f);channel.SetupProperty(s=>s.Volume,0.37f);
            return channel;
        }).ToArray();
        Set("soundChannels",channels.Select(c=>c.Object).ToList());return(channels,streams);
    }
    private void MusicMethod(string name)=>typeof(BaseEngine).GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(engine,null);

    [Fact]
    public void SceneGainComposesWithPauseWithoutTouchingMusicCursorLoopOrUserVolume()
    {
        var (channels,streams)=MusicChannels();var first=MusicSource(0.5f);var second=MusicSource(0.25f);
        MusicMethod("AdvanceNativePauseMusic");Assert.Equal(0.125f,channels[3].Object.TransitionGain);
        MusicMethod("ApplyNativePauseMusicGain");Assert.Equal(1,first.Updates);Assert.Equal(1,second.Updates);
        var pause=(NativePauseMusicEnvelope)typeof(BaseEngine).GetField("nativePauseMusic",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(engine)!;
        pause.Restore(new(128,128,0,0));MusicMethod("ApplyNativePauseMusicGain");
        Assert.Equal(102/254f*0.125f,channels[3].Object.TransitionGain);
        Assert.Equal(0.37f,channels[3].Object.Volume);Assert.Equal(1024L,streams[3].Object.Position);
        Assert.Equal(128L,streams[3].Object.LoopPoint);Assert.Equal(4096L,streams[3].Object.StopPoint);
        Assert.True(streams[3].Object.Playing);
        for(int i=0;i<8;i++)if(i!=3)Assert.Equal(1f,channels[i].Object.TransitionGain);
        second.Kill();MusicMethod("ApplyNativePauseMusicGain");Assert.Equal(102/254f*0.5f,channels[3].Object.TransitionGain);
    }

    [Fact]
    public void SceneAudioClockContinuesWhilePausedAndWithoutAnyAudioBackend()
    {
        var source=MusicSource(0.25f);Set("paused",true);
        MusicMethod("AdvanceNativePauseMusic");Assert.Equal(1,source.Updates);
        source.Kill();MusicMethod("AdvanceNativePauseMusic");Assert.Equal(1,source.Updates);
    }

    [Fact]
    public void NativeEffectStopDiscardsEffectDeviceTailsButPreservesTheMusicSequencer()
    {
        var(channels,streams)=MusicChannels();engine.StopNativeEffectVoices();
        for(int i=0;i<8;i++)
        {
            streams[i].Verify(s=>s.Stop(),i==3?Times.Never():Times.Once());
            channels[i].Verify(s=>s.StopPlayer(),i==3?Times.Never():Times.Once());
        }
        Assert.Equal(1024L,streams[3].Object.Position);Assert.True(streams[3].Object.Playing);
        Assert.Equal(128L,streams[3].Object.LoopPoint);
    }
}
