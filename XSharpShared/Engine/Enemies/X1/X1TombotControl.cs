using System;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X1;

public enum X1TombotEffectKind { FrontFragment, RearFragment, TakeoffDust }
public readonly record struct X1TombotEmission(X1TombotEffectKind Kind, Vector Origin, bool Right);

/// <summary>X1 USA83:E404..E7E1. Native 8.8 motion, word aim and marker-driven turns.
/// Rendering, allocation and optional native scheduling belong to the adapter.</summary>
[Serializable]
public sealed class X1TombotControl
{
    private int x, y;
    private ushort homeX;
    private byte accelerationX, accelerationY;
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public byte Counter { get; private set; }
    public byte Interval { get; private set; }
    public byte Angle { get; private set; }
    public bool Right { get; private set; }
    public bool TurnPending { get; private set; }
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public Vector Origin => new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal),FixedSingle.FromSubpixels(-Upward));
    public NativeSpriteAnimation Animation { get; } = new();

    public void Initialize(Vector origin,Vector target,bool presetRight=false,bool immediateTakeoff=false)
    {
        x=Wrap(origin.X.RawValue>>8);y=Wrap(origin.Y.RawValue>>8);homeX=(ushort)origin.X.Floor();
        Right=presetRight || immediateTakeoff && (ushort)target.X.Floor()>=(ushort)origin.X.Floor();
        Phase=(byte)(immediateTakeoff?4:2);Subphase=Interval=Angle=accelerationX=accelerationY=0;
        Counter=(byte)(immediateTakeoff?2:16);Horizontal=0;Upward=(short)(immediateTakeoff?0x100:0x180);
        TurnPending=false;Alive=true;Visible=false;Select(0);
    }
    public void Advance(Vector target,long globalFrame,int schedulingPhase,Action<X1TombotEmission> emit)
    {
        if(!Alive)return;
        switch(Phase)
        {
            case 2:
                if(--Counter==0) { Phase=4;Subphase=0;Counter=2;Horizontal=Upward=0; }
                else Move();
                Animate();break;
            case 4: Takeoff(target,globalFrame,schedulingPhase,emit);break;
            case 6:
                if(TurnPending) { Phase=8;TurnPending=false;Select(2);break; }
                if(--Counter==0)
                {
                    Aim(target);
                    if(!TurnPending)ApplyAim(Angle);
                    Retarget(globalFrame,schedulingPhase);
                }
                Move();
                //87:A3EC uses absolute *horizontal* word distance, including wrap.
                short distance=unchecked((short)((ushort)(x>>8)-homeX));
                if((ushort)(distance<0?-distance:distance)>=296) { Horizontal=0;Upward=0x100;Phase=10; }
                Animate();break;
            case 8:
                Animate();
                if(Animation.Flags==0x81) { Right=!Right;Select(3);Phase=6;Counter=1; }
                Move();break;
            case 10: y=Wrap(y-Upward);Animate();break;
        }
    }
    private void Takeoff(Vector target,long frame,int schedulingPhase,Action<X1TombotEmission> emit)
    {
        if(Subphase==0)
        {
            if(--Counter==0) { Subphase=2;Counter=16;Interval=44;accelerationX=0x10;Select(1); }
            return;
        }
        if(Subphase==2)
        {
            if(--Interval==0) { Subphase=4;Counter=16;accelerationX=0x18;accelerationY=0x10;Animate();return; }
            if(--Counter==0) { Counter=1;accelerationY=(byte)(Upward==unchecked((short)0xFF00)?0:8); }
            if(Counter!=1 && (Counter&5)==0)
                emit?.Invoke(new(X1TombotEffectKind.TakeoffDust,new((ushort)(x>>8),unchecked((ushort)((y>>8)+11))),Right));
            if(Horizontal==(Right?0x200:-0x200))accelerationX=0;
            Horizontal=unchecked((short)(Horizontal+(Right?accelerationX:-accelerationX)));
            Upward=unchecked((short)(Upward+accelerationY));Move();Animate();return;
        }
        if(--Counter!=0)
        {
            Horizontal=unchecked((short)(Horizontal+(Right?-accelerationX:accelerationX)));
            Upward=unchecked((short)(Upward-accelerationY));Move();return;
        }
        Select(3);Phase=6;
        emit?.Invoke(new(X1TombotEffectKind.FrontFragment,FragmentOrigin(1),Right));
        emit?.Invoke(new(X1TombotEffectKind.RearFragment,FragmentOrigin(9),Right));
        Aim(target);
        // $83:E5F6 calls $E66C unconditionally. On a first turn the
        // selector at $84:8F1B has replaced X with 3 * assembly $64.
        // $84:8F3A narrows X to $2C. Keep the target angle in +36.
        const byte turnLookup = (0x64 * 3 & 0xFF) / 4;
        ApplyAim(TurnPending ? turnLookup : Angle);
        Retarget(frame,schedulingPhase);
    }
    private Vector FragmentOrigin(int offset) => new(unchecked((ushort)((x>>8)+(Right?offset:-offset))),unchecked((ushort)((y>>8)+9)));
    private void Aim(Vector target)
    {
        Angle=NativeAim32.Select((ushort)(x>>8),(ushort)(y>>8),(ushort)target.X.Floor(),(ushort)target.Y.Floor(),X1TombotData.Octant);
        if((Angle<16)!=Right) { Select(2);TurnPending=true; }
    }
    private void ApplyAim(byte angle) { Horizontal=X1TombotData.Horizontal(angle);Upward=X1TombotData.Upward(angle); }
    private void Retarget(long frame,int phase) => Counter=(byte)(32+((phase+frame)&7));
    private void Move() { x=Wrap(x+Horizontal);y=Wrap(y-Upward); }
    private static int Wrap(int value) => (value<<8)>>8;
    private void Select(int selector) => Animation.Set(X1TombotData.AnimationTable,selector,X1TombotData.Read);
    private void Animate() => Animation.Advance(0xAF0000,X1TombotData.Read);
    public void UpdateViewport(int left,int top,int width=256,int height=224,bool retire=true)
    {
        Visible=Alive && unchecked((ushort)((x>>8)-left+32))<width+64 && unchecked((ushort)((y>>8)-top+16))<height+32;
        if(retire && !Visible)Alive=false;
    }
}

/// <summary>Small30 (88:EA33): byte expiry before gravity/motion; hidden birth step.
/// Small31 (82:F8FE): no birth motion, old end-marker checked before advancing.</summary>
[Serializable]
public sealed class X1TombotEffectControl
{
    private int x,y;
    private short horizontal,upward;
    public X1TombotEffectKind Kind { get; private set; }
    public byte Remaining { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool Parity { get; private set; }
    public Vector Origin => new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(horizontal),FixedSingle.FromSubpixels(-upward));
    public NativeSpriteAnimation Animation { get; } = new();
    public void Initialize(X1TombotEmission source)
    {
        Kind=source.Kind;x=(source.Origin.X.RawValue>>8);y=(source.Origin.Y.RawValue>>8);
        horizontal=(short)(source.Right?0x80:-0x80);upward=0;Remaining=0;Parity=true;Alive=true;Visible=false;
        if(Kind==X1TombotEffectKind.TakeoffDust)
        {
            horizontal=0;Animation.Set(X1TombotData.DustAnimationTable,0,X1TombotData.Read);
        }
        else Animation.Set(X1TombotData.AnimationTable,Kind==X1TombotEffectKind.FrontFragment?6:5,X1TombotData.Read);
    }
    public void Advance(int left,int top,int width=256,int height=224,bool retire=true)
    {
        if(!Alive)return;
        if(Kind==X1TombotEffectKind.TakeoffDust)
        {
            if((Animation.Flags&0x80)!=0) { Alive=Visible=false;return; }
            Animation.Advance(0xAF0000,X1TombotData.Read);upward=unchecked((short)(upward+0x10));
        }
        else
        {
            Remaining=unchecked((byte)(Remaining-1));
            if(Remaining==0) { Alive=Visible=false;return; }
            Animation.Advance(0xAF0000,X1TombotData.Read);upward=unchecked((short)(upward-0x30));Parity=!Parity;
        }
        x=((x+horizontal)<<8)>>8;y=((y-upward)<<8)>>8;
        Visible=Kind==X1TombotEffectKind.TakeoffDust || Parity;
        if(!Visible)return; // Small30 does not test display bounds on hidden steps.
        Visible=unchecked((ushort)((x>>8)-left+32))<width+64 && unchecked((ushort)((y>>8)-top+16))<height+32;
        if(retire && !Visible)Alive=false;
    }
}
