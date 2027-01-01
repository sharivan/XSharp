using System;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X1;

public readonly record struct X1RayBitEmission(Vector Origin, bool Right);

/// <summary>X1 USA87:D607..D85B. Native animation events, byte choice/counters,
/// signed8.8 motion and the shared original enemy terrain service.</summary>
[Serializable]
public sealed class X1RayBitControl
{
    public Vector Origin { get; private set; }
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public byte Phase { get; private set; }
    public byte Counter { get; private set; }
    public byte Choice { get; private set; }
    public byte JumpChoices { get; private set; }
    public byte Contact { get; private set; }
    public byte Below { get; private set; }
    public byte Side { get; private set; }
    public byte Airborne { get; private set; }
    public byte Gravity { get; private set; }
    public bool Right { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    private ushort homeX;
    private bool preJumpStarted, falling, emitted, patrolTurn;
    public NativeSpriteAnimation Animation { get; } = new();
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal),FixedSingle.FromSubpixels(-Upward));
    public static X1TerrainCollider Collider => new(0,-1,12,11,13);
    public void Initialize(Vector origin,Vector target,byte previousSide = 0)
    {
        Origin=Quantize(origin);homeX=(ushort)origin.X.Floor();Phase=2;Counter=1;Choice=1;
        JumpChoices=Contact=Below=0;Side=previousSide;Airborne=255;emitted=falling=patrolTurn=preJumpStarted=false;
        Alive=true;Visible=false;Face(target);Select(5);
    }
    private void Face(Vector target) { Right=(ushort)target.X.Floor()>=(ushort)Origin.X.Floor();PrepareMotion(); }
    private void PrepareMotion() { Horizontal=(short)(Right?384:-384);Upward=1024;Gravity=64; }
    public void StartShooting() { Phase=6;emitted=false;Select(2); }
    public void Advance(Vector target,Func<X1TerrainSample,byte> sample,Func<ushort> random,Action<X1RayBitEmission> emit)
    {
        if(!Alive)return;
        if(Phase==2)Standing(target,random);
        else if(Phase==4)
        {
            Vector previous=Origin;
            Upward=unchecked((short)(Upward-Gravity));Origin=Quantize(Origin+Velocity);
            var terrain=X1EnemyTerrain.Resolve(Origin,(ushort)previous.X.Floor(),(ushort)previous.Y.Floor(),Upward,
                Gravity,Airborne,Right,Collider,sample,Below,Side);
            Origin=terrain.Origin;Contact=terrain.Contact;Below=terrain.Below;Side=terrain.Side;
            Airborne=terrain.Airborne;Gravity=terrain.Gravity;
            if((Contact&3)!=0)Horizontal=unchecked((short)(Horizontal&0xFF00)); // Byte STZ1A, not a word clear.
            if((Contact&4)!=0) { Phase=2;Choice=0;Counter=30;Select(5); }
            else if(Upward<0)
            {
                if(!falling) { falling=true;Select(1); }
            }
            else Animate();
        }
        else if(Phase==6)
        {
            if(!emitted && Animation.Flags==1) { emit?.Invoke(new(new(Origin.X.Floor(),Origin.Y.Floor()),Right));emitted=true; }
            if((Animation.Flags&128)!=0) { Select(5);Counter=30;Phase=2;Choice=0;preJumpStarted=false;emitted=false; }
            else Animate();
        }
    }
    private void Standing(Vector target,Func<ushort> random)
    {
        if(Animation.Flags==1) { Animate();return; }
        if(Counter==16)
        {
            ushort current=(ushort)Origin.X.Floor();
            if(current>=homeX && current-homeX>=128) { Right=false;patrolTurn=true;PrepareMotion(); }
            else if(current<homeX && homeX-current>=128) { Right=true;patrolTurn=true;PrepareMotion(); }
            if(!patrolTurn)Face(target);else patrolTurn=false;
        }
        Counter=unchecked((byte)(Counter-1));if(Counter!=0)return;
        if(Choice!=0 && Choice!=1) { StartShooting();return; }
        if(Choice==0)
        {
            if((random()&3)==0) { Choice=2;JumpChoices=0; }
            else
            {
                Choice=1;JumpChoices=unchecked((byte)(JumpChoices+1));
                if(JumpChoices>3) { Choice=2;JumpChoices=0; }
            }
        }
        Counter++;
        if(!preJumpStarted) { falling=false;Select(0);preJumpStarted=true; }
        else if(Animation.Flags!=0) { Phase=4;preJumpStarted=false; }
        else Animate();
    }
    private void Select(int selector)=>Animation.Set(X1RayBitData.AnimationTable,selector,X1RayBitData.Read);
    private void Animate()=>Animation.Advance(0xAF0000,X1RayBitData.Read);
    private static Vector Quantize(Vector p)=>new(FixedSingle.FromRawValue(unchecked((p.X.RawValue>>8)<<8)),FixedSingle.FromRawValue(unchecked((p.Y.RawValue>>8)<<8)));
    public void UpdateViewport(int left,int top,int width=256,int height=224,bool retire=true)
    {
        if(retire && (unchecked((ushort)(Origin.X.Floor()-left+64))>=width+128 || unchecked((ushort)(Origin.Y.Floor()-top+64))>=height+128))Alive=false;
        Visible=Alive && unchecked((ushort)(Origin.X.Floor()-left+32))<width+64 && unchecked((ushort)(Origin.Y.Floor()-top+16))<height+32;
    }
}

/// <summary>Enemy-projectile22 ($87:88B5). The muzzle forms at the body origin,
/// arms on the old negative animation marker, then makes63 lifetime-limited moves.</summary>
[Serializable]
public sealed class X1RayBitShotControl
{
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool Right { get; private set; }
    public byte Phase { get; private set; }
    public byte Remaining { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool ContactEnabled { get; private set; }
    public NativeSpriteAnimation Animation { get; } = new();
    public void Initialize(Vector origin,bool right)
    {
        Origin=new(FixedSingle.FromRawValue(unchecked((origin.X.RawValue>>8)<<8)),FixedSingle.FromRawValue(unchecked((origin.Y.RawValue>>8)<<8)));Right=right;Velocity=(FixedSingle.FromSubpixels(right?576:-576),0);
        Phase=2;Remaining=64;Alive=true;Visible=ContactEnabled=false;
        Animation.Set(X1RayBitData.AnimationTable,3,X1RayBitData.Read);
    }
    public bool Advance(int left,int top,int width=256,int height=224,bool retire=true)
    {
        if(!Alive)return false;
        bool cue=false;
        if(Phase==2)
        {
            if((Animation.Flags&128)==0)Animation.Advance(0xAF0000,X1RayBitData.Read);
            else
            {
                Animation.Set(X1RayBitData.AnimationTable,4,X1RayBitData.Read);
                Origin+=(Right?18:-18,-20);Phase=4;cue=true;
            }
        }
        else
        {
            if(--Remaining==0) { Alive=Visible=ContactEnabled=false;return false; }
            ContactEnabled=true;Origin+=Velocity;Animation.Advance(0xAF0000,X1RayBitData.Read);
        }
        UpdateViewport(left,top,width,height);
        if(Phase==4 && !cue && retire && !Visible)Alive=false;
        return cue;
    }
    public void UpdateViewport(int left,int top,int width=256,int height=224) => Visible=Alive &&
        unchecked((ushort)(Origin.X.Floor()-left+32))<width+64 && unchecked((ushort)(Origin.Y.Floor()-top+16))<height+32;
}
