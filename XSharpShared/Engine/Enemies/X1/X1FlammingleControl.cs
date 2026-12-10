using System;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

public readonly record struct X1FlammingleEmission(Vector Origin,bool Right);
public readonly record struct X1FlammingleDeathEffects(Vector Above,Vector Below);

/// <summary>X1 USA81:C02A..C240. Fixed body, source animation events, two combat
/// regions and the response to its own projectile. No host or ROM is retained.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1FlammingleControl
{
    public Vector Origin { get; private set; }
    public byte Routine { get; private set; }
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public byte Counter { get; private set; }
    public byte PendingFeedback { get; private set; }
    public bool Right { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool Destruction { get; private set; }
    public NativeSpriteAnimation Animation { get; }=new();
    public Box LocalBaseBox => ReadBox(0x86C555);
    public Box LocalHeadBox => ReadBox(0x86C559+(Animation.Flags&0x3F)*2);
    public Box LocalHitbox => LocalBaseBox | LocalHeadBox;
    public Box ActivationBox => WorldBox(ReadBox(0x86C551));
    public Box BaseBox => WorldBox(LocalBaseBox);
    public Box HeadBox => WorldBox(LocalHeadBox);
    public void Initialize(Vector origin)
    {
        Origin=Quantize(origin);Routine=2;Phase=Subphase=Counter=PendingFeedback=0;
        Right=Visible=Destruction=false;Alive=true;Select(1);
    }
    public void StartAttack() { Phase=2;Subphase=0; }
    public void StartTurning() { Phase=4;Subphase=0; }
    public void NotifyProjectileOutcome()=>PendingFeedback=unchecked((byte)(PendingFeedback+1));
    public void BeginDestruction() { Routine=4; }
    public void Advance(Box target,Action<X1FlammingleEmission> emit)
    {
        if(!Alive)return;
        if(Routine==4) { Alive=Visible=false;Destruction=true;return; }
        switch(Phase)
        {
            case 0:
                if(Subphase==0) { Subphase=1;Counter=120;Select(1);break; }
                //81:C0F0 is an unconditional BRA: the earlier facing comparison
                //does not automatically enter the separate turning routine.
                if(Counter!=0)
                {
                    if(PendingFeedback!=0) { PendingFeedback=0;Phase=6;Subphase=0;break; }
                    Counter--;
                }
                else if(OverlapsInclusive(ActivationBox,target)) { Phase=2;Subphase=0; }
                Animate();break;
            case 2:
                if(Subphase==0) { Subphase=1;Select(2);break; }
                if((Animation.Flags&0x40)!=0)
                    emit?.Invoke(new(new Vector(Origin.X.Floor()+(Right?16:-16),Origin.Y.Floor()-16),Right));
                if((Animation.Flags&0x80)!=0)Phase=Subphase=0;
                Animate();break;
            case 4:
                if(Subphase==0) { Subphase=1;Select(3);break; }
                if((Animation.Flags&0x80)!=0) { Right=!Right;Phase=Subphase=0; }
                Animate();break;
            case 6:
                if(Subphase==0) { Subphase=2;Select(2);break; }
                if((Animation.Flags&0x80)!=0)
                {
                    if(Subphase==2) { Subphase=4;Select(2); }
                    else Phase=Subphase=0;
                }
                Animate();break;
        }
    }
    public void UpdateViewport(int left,int top,int width=256,int height=224)
        =>Visible=Alive && unchecked((ushort)(Origin.X.Floor()-left+32))<width+64 &&
            unchecked((ushort)(Origin.Y.Floor()-top+16))<height+32;
    public X1FlammingleDeathEffects DeathEffects(Func<ushort> random)
    {
        int dx=X1FlammingleData.DeathX(random()&3),dy=X1FlammingleData.DeathY(random()&3);
        return new(new Vector(unchecked((ushort)(Origin.X.Floor()+dx)),unchecked((ushort)(Origin.Y.Floor()-dy))),
            new Vector(unchecked((ushort)(Origin.X.Floor()+dx)),unchecked((ushort)(Origin.Y.Floor()+dy))));
    }
    private Box WorldBox(Box box)=>Origin+(Right?box.Mirror(Vector.NULL_VECTOR):box);
    private static Box ReadBox(int address)
    {
        int x=(sbyte)X1FlammingleData.Read(address,true),y=(sbyte)X1FlammingleData.Read(address+1,true);
        int width=X1FlammingleData.Read(address+2,true),height=X1FlammingleData.Read(address+3,true);
        return ((x,y),(-width,-height),(width,height));
    }
    private static bool OverlapsInclusive(Box a,Box b)=>a.Left<=b.Right && a.Right>=b.Left && a.Top<=b.Bottom && a.Bottom>=b.Top;
    private void Select(int selector)=>Animation.Set(X1FlammingleData.AnimationTable,selector,X1FlammingleData.Read);
    private void Animate()=>Animation.Advance(0xAF0000,X1FlammingleData.Read);
    private static Vector Quantize(Vector p)=>new(FixedSingle.FromRawValue(unchecked((p.X.RawValue>>8)<<8)),FixedSingle.FromRawValue(unchecked((p.Y.RawValue>>8)<<8)));
}

/// <summary>Enemy-projectile03 at81:AB24..ABFB. A32-sector native aim is
/// restricted by the source facing table; accepted contact/fatal damage reports
/// to the parent. Movement retains the original signed8.8 fractions.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1FlammingleShotControl
{
    private int x,y;
    public Vector Origin => new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal),FixedSingle.FromSubpixels(-Upward));
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public byte Angle { get; private set; }
    public bool Right { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool ContactEnabled => Alive && Phase==2 && Visible;
    public NativeSpriteAnimation Animation { get; }=new();
    public void Initialize(Vector origin,bool right)
    {
        x=Wrap(origin.X.RawValue>>8);y=Wrap(origin.Y.RawValue>>8);
        Horizontal=Upward=0;Phase=2;Subphase=Angle=0;Right=right;Alive=true;Visible=false;
        Animation.Set(X1FlammingleData.AnimationTable,0,X1FlammingleData.Read);
    }
    public void Advance(Vector target,ushort parentX,int left,int top,int width=256,int height=224,bool retire=true)
    {
        if(!Alive)return;
        if(Phase==4) { Alive=Visible=false;return; }
        if(Subphase==0)
        {
            Subphase=2;
            byte raw=NativeAim32.Select((ushort)(x>>8),(ushort)(y>>8),(ushort)target.X.Floor(),(ushort)target.Y.Floor(),X1FlammingleData.Octant);
            Angle=X1FlammingleData.Aim(raw+(Right?32:0));
            Horizontal=X1FlammingleData.Horizontal(Angle);Upward=X1FlammingleData.Upward(Angle);
        }
        x=Wrap(x+Horizontal);y=Wrap(y-Upward);
        if(retire && (unchecked((ushort)((x>>8)-left+64))>=width+128 || unchecked((ushort)((y>>8)-top+64))>=height+128))Retire();
        Animation.Advance(0xAF0000,X1FlammingleData.Read);
        short signed=unchecked((short)(parentX-(ushort)(x>>8)));
        if(unchecked((ushort)(signed<0?-signed:signed))>=288) { Retire();return; }
        UpdateViewport(left,top,width,height);
    }
    public void Retire() { Phase=4;Subphase=0; }
    public void UpdateViewport(int left,int top,int width=256,int height=224)
        =>Visible=Alive && unchecked((ushort)((x>>8)-left+32))<width+64 && unchecked((ushort)((y>>8)-top+16))<height+32;
    private static int Wrap(int value)=>value&0xFFFFFF;
}
