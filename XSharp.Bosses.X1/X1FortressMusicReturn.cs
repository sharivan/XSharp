using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;

namespace XSharp.Bosses.X1;

// The stage track must fade in after the defeated actor leaves the gate.
public sealed class X1FortressMusicReturn : LogicalEntity, IStageMusicEffect
{
    private NativeMusicFadeControl fade = new();
    public float StageMusicGain => fade.Gain;

    [Precache]
    internal static void Precache() { }

    private string track;

    internal static void Start(byte command = 0x1A)
    {
        if (!Engine.PlayNativeMusic(OriginalGame.X1, command)) return;
        X1FortressMusicReturn actor = Engine.Entities.Create<X1FortressMusicReturn>();
        if (actor == null) return;
        actor.track = $"Native/X1/Music/{command:X2}";
        actor.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        fade.Submit(0xF5, 3);
    }

    public void AdvanceAudioFrame()
    {
        fade.Advance();
        if (fade.EffectiveLevel == ushort.MaxValue ||
            Engine.GetSoundChannelByIndex(3)?.Stream.Source?.Names.Contains(track) != true)
            Kill();
    }
}
