using System;
using XSharp.Enemies.Common.Native;
using SerializableAttribute=XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X1;

/// <summary>USA81:D106..D1E9. Native animation events own the two-throw sequence.</summary>
[Serializable]
public sealed class X1AxeMaxCycle
{
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public byte Timer { get; private set; }
    public byte Selector { get; private set; }
    public int BurstSize { get; private set; }
    private int releasedInBurst;
    public bool LaughRequested { get; set; }
    public NativeSpriteAnimation Animation { get; }=new();
    public bool Throwing=>Phase==4;
    public void Initialize(int burstSize=2)
    {
        BurstSize=System.Math.Max(0,burstSize);releasedInBurst=0;
        Phase=2;Subphase=0;Timer=30;LaughRequested=false;Select(5);
    }
    public void BeginThrow() { Phase=4;Subphase=0;releasedInBurst=0; }
    public void BodyDied() { Phase=6; }
    private void Select(byte selector)
    {
        Selector=selector;Animation.Set(X1AxeMaxData.AnimationTable,selector,X1AxeMaxData.Read);
    }
    private void Animate()=>Animation.Advance(0xAF0000,X1AxeMaxData.Read);
    /// <returns>True when the completed throw requests the native40-update regeneration delay.</returns>
    public bool Advance(bool upperReady,bool lowerExists,Action release)
    {
        if(Phase==6)return false;
        if(Phase==2)
        {
            Animate();
            if(Subphase==4)
            {
                if(--Timer==0) { Select(5);Timer=32;Subphase=2; }
            }
            else if(LaughRequested) { Timer=120;Select(0);Subphase=4;LaughRequested=false; }
            else if(--Timer==0)
            {
                if(upperReady && BurstSize>0)BeginThrow();
                else Timer=1;
            }
            return false;
        }
        if(Subphase is 0 or 6)
        {
            Subphase+=2;Select(1);Timer=36;
        }
        if(Subphase is 2 or 8)
        {
            Animate();
            if(--Timer==0)
            {
                if(lowerExists) { release?.Invoke();releasedInBurst++;Subphase+=2; }
                else Subphase=12;
            }
        }
        else if(Subphase is 4 or 10)
        {
            Animate();
            if((Animation.Flags&128)!=0 && Animation.Remaining==2)
                Subphase=(byte)(releasedInBurst<BurstSize?6:12);
        }
        else if(Subphase==12)
        {
            Animate();
            if((Animation.Flags&128)!=0 && Animation.Remaining==1)
            {
                Select(5);Phase=2;Subphase=2;Timer=32;return true;
            }
        }
        return false;
    }
}

/// <summary>USA81:D22A/D272. Maintenance never resets a running missing-child timer.</summary>
[Serializable]
public sealed class X1AxeMaxRegeneration
{
    public byte Timer { get; private set; }
    public void Initialize()=>Timer=0;
    public void DelayAfterThrow()=>Timer=40;
    public bool Advance(bool complete,bool throwing,bool lowerExists)
    {
        if(Timer==0)Timer=16;
        if(complete) { Timer=0;return false; }
        if(throwing || --Timer!=0)return false;
        if(!lowerExists)Timer=16;
        return true;
    }
}
