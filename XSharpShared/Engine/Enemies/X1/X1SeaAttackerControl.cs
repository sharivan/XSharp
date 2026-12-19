using System;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

public enum SeaAttackerRiseBand { Low, Middle, High }

/// <summary>X1 USA82:A189. The body owns its fixed-point trajectory and native
/// image program; the host supplies lifecycle, combat and a viewport.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1SeaAttackerControl
{
    private int x,y;
    private ushort homeX,targetY;
    public Vector Origin => new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal),FixedSingle.FromSubpixels(-Upward));
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public byte Wait { get; private set; }
    public bool ExtendedRise { get; private set; }
    public SeaAttackerRiseBand RiseBand { get; private set; }
    public bool Right { get; private set; }
    public bool Spherical { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool Destruction { get; private set; }
    public NativeSpriteAnimation Animation { get; }=new();
    public Box Hitbox => Spherical ? new Box(-8,-8,16,16) : new Box(-5,-23,14,38);
    public void Initialize(Vector origin,ushort playerX,bool extendedRise=false,SeaAttackerRiseBand riseBand=SeaAttackerRiseBand.Low)
    {
        if(!Enum.IsDefined(riseBand) || extendedRise && riseBand==SeaAttackerRiseBand.High)
            throw new ArgumentOutOfRangeException(nameof(riseBand),"The extended source group contains only two rise bands.");
        x=Wrap(origin.X.RawValue>>8);y=Wrap(origin.Y.RawValue>>8);homeX=(ushort)(x>>8);
        ExtendedRise=extendedRise;RiseBand=riseBand;Phase=2;Subphase=Wait=0;
        Spherical=Destruction=false;Alive=true;Visible=false;Face(playerX);Select(0);
    }
    public void BeginDestruction()
    {
        // 82:A19E resets the nested dispatch immediately on a fatal hit.
        Phase=6;Subphase=0;
    }
    public void Advance(ushort playerX,int left,int top,int width=256,int height=224,bool retire=true)
    {
        if(!Alive)return;
        if(Phase==6) { Destruction=true;Alive=Visible=false;return; }
        if(Phase==2)
        {
            if(Subphase==0)
            {
                int address=(ExtendedRise?0x86CB16:0x86CB10)+(int)RiseBand*2;
                targetY=unchecked((ushort)((y>>8)+(short)X1SeaAttackerData.Read(address,false)));
                Subphase=2;
            }
            else
            {
                y=Wrap(y-Upward);
                if((ushort)(y>>8)==targetY) { Phase=4;Subphase=0;Wait=60; }
                Animate();
            }
        }
        else if(Subphase==0)
        {
            Wait--;
            if(Wait==40) { Select(1);Subphase=4;Spherical=true; }
        }
        else if(Subphase==4)
        {
            Wait--;
            if(Wait==0) { Face(playerX);Upward=0;Subphase=2;Select(3); }
            else
            {
                if(Animation.Flags==0x80)Select(2);
                Animate();
            }
        }
        else
        {
            if(Distance((ushort)(x>>8),homeX)>=128) { Horizontal=0;Upward=-1536;Select(2); }
            x=Wrap(x+Horizontal);y=Wrap(y-Upward);Animate();
        }
        UpdateViewport(left,top,width,height,retire);
    }
    public void UpdateViewport(int left,int top,int width=256,int height=224,bool retire=true)
    {
        if(retire && Outside(left,top,width,height,64,64))Alive=false;
        Visible=Alive && !Outside(left,top,width,height,32,16);
    }
    private bool Outside(int left,int top,int width,int height,int mx,int my)
        =>unchecked((ushort)((x>>8)-left+mx))>=width+2*mx || unchecked((ushort)((y>>8)-top+my))>=height+2*my;
    private void Face(ushort playerX)
    {
        Right=playerX>=(ushort)(x>>8);Horizontal=(short)(Right?1024:-1024);
        Upward=(short)X1SeaAttackerData.Read((ExtendedRise?0x86CB20:0x86CB1A)+(int)RiseBand*2,false);
    }
    private static int Distance(ushort a,ushort b)=>a>=b?a-b:b-a;
    private void Select(int selector)=>Animation.Set(X1SeaAttackerData.AnimationTable,selector,X1SeaAttackerData.Read);
    private void Animate()=>Animation.Advance(0xAF0000,X1SeaAttackerData.Read);
    private static int Wrap(int value)=>value&0xFFFFFF;
}

/// <summary>X1 native event type2/id0F at82:FB6D. Admission and group allocation
/// are separate from body simulation; a full native pool still rearms the timer.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1SeaAttackerSpawnerControl
{
    public Vector Origin { get; private set; }
    public bool ExtendedRise { get; private set; }
    public bool Alive { get; private set; }
    public byte Phase { get; private set; }
    public byte Wait { get; private set; }
    public byte Rolls { get; private set; }
    public void Initialize(Vector origin,bool extendedRise)
    {
        Origin=origin;ExtendedRise=extendedRise;Alive=true;Phase=2;Wait=Rolls=1;
    }
    public void Advance(ushort playerX,Func<byte> random,Func<SeaAttackerRiseBand,bool> emit,Action createPaletteBoundary,
        int left,int top,int width=256,int height=224,bool retire=true)
    {
        if(!Alive)return;
        if(Phase==2)
        {
            int home=unchecked((ushort)Origin.X.Floor());
            if(System.Math.Abs(home-playerX)<128 && --Wait==0)
            {
                Wait=128;
                bool admit=true;
                if((random()&15)<13)
                {
                    admit=--Rolls==0;
                    if(admit)Rolls=3;
                }
                if(admit) { Phase=4;Wait=36;createPaletteBoundary?.Invoke(); }
            }
        }
        else if(Phase==4)
        {
            if(--Wait==0)Phase=6;
        }
        else
        {
            for(int band=ExtendedRise?1:2;band>=0;band--)
                if(!emit((SeaAttackerRiseBand)band))break;
            Phase=2;Wait=60;
        }
        UpdateViewport(left,top,width,height,retire);
    }
    public void UpdateViewport(int left,int top,int width=256,int height=224,bool retire=true)
    {
        if(retire && (unchecked((ushort)(Origin.X.Floor()-left+64))>=width+128 || unchecked((ushort)(Origin.Y.Floor()-top+64))>=height+128))Alive=false;
    }
}
