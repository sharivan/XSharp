using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

/// <summary>Charged actor10 ($01:9CCF) and native gameplay gate ($00:8F7A).
/// The180-update transition precedes240 admitted slow updates, not240 video frames.
/// No CPU-overload or console lag is simulated by this intentional weapon effect.</summary>
[Serializable]
public sealed class X2CrystalHunterTimeControl
{
    public int TransitionRemaining { get; private set; }
    public int SlowUpdatesRemaining { get; private set; }
    private byte gate;
    private bool cleanupPending;
    public bool Alive=>TransitionRemaining>0||SlowUpdatesRemaining>0||cleanupPending;
    public bool Slowing=>TransitionRemaining==0&&(SlowUpdatesRemaining>0||cleanupPending);
    public byte? SoundRequested { get; private set; }
    public readonly record struct State(int TransitionRemaining,int SlowUpdatesRemaining,byte Gate,bool CleanupPending);
    public State Snapshot=>new(TransitionRemaining,SlowUpdatesRemaining,gate,cleanupPending);
    public void Begin()
    {
        if(Alive)throw new InvalidOperationException("Crystal Hunter time effect is already active.");
        TransitionRemaining=180;SlowUpdatesRemaining=0;gate=0;cleanupPending=false;SoundRequested=null;
    }
    /// <summary>Called once for each unpaused gameplay opportunity, before RNG,
    /// player, camera and all actor dispatchers. Skipped opportunities advance only the gate.</summary>
    public bool Admit()
    {
        if(!Slowing)return true;
        gate=(byte)(unchecked((byte)(gate+1))|128);
        return (gate&1)==0;
    }
    public void Step()
    {
        SoundRequested=null;
        // Native routine04 first selects0C at timer zero. The following admitted
        // update runs cleanup and clears1F32; its intervening odd opportunity is
        // still skipped by the gameplay gate.
        if(cleanupPending){Cancel();return;}
        if(TransitionRemaining>0)
        {
            if(--TransitionRemaining==0){SlowUpdatesRemaining=240;gate=128;}
            return;
        }
        if(SlowUpdatesRemaining==0)return;
        if((SlowUpdatesRemaining&63)==0)SoundRequested=0x45;
        if(--SlowUpdatesRemaining==0)cleanupPending=true;
    }
    public void Cancel(){TransitionRemaining=SlowUpdatesRemaining=0;gate=0;cleanupPending=false;SoundRequested=null;}
}
