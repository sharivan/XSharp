using System;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

public readonly record struct X1LiftCannonEmission(Vector Origin,Vector Velocity,bool Diagonal);

/// <summary>X1 USA87:E547..EBFD: coupled platform59, destructible gun58 and column5A.
/// Host supplies terrain bytes and admits independent hostile/small children.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1LiftCannonControl
{
    private int x,y;
    private ushort upperLimit,targetY;
    private byte wait=1,fireGate=37,fireWait,returnPhase,angle,below,side;
    private bool headHitPending,finishGun,shotRequest;
    public bool Alive {get;private set;}
    public bool HeadAlive {get;private set;}
    public bool SecondaryColumn {get;private set;}
    public byte Phase {get;private set;}
    public byte HeadPhase {get;private set;}
    public byte RiderWait {get;private set;}
    public short Upward {get;private set;}
    public Vector Origin=>new(FixedSingle.FromSubpixels((x<<8)>>8),FixedSingle.FromSubpixels((y<<8)>>8));
    // Regular58 and 5A follow changes to the platform's integer coordinates.
    // Their spawn records and muzzle offsets never copy the platform's subpixels.
    public Vector HeadOrigin=>Origin.RoundToFloor()+(0,-14);
    public Vector ColumnOrigin=>Origin.RoundToFloor()+(0,83);
    public Vector Velocity=>new(0,FixedSingle.FromSubpixels(-Upward));
    public NativeSpriteAnimation HeadAnimation {get;}=new();
    public NativeSpriteAnimation PlatformAnimation {get;}=new();

    public void Initialize(Vector origin)
    {
        x=Wrap(origin.X.RawValue>>8);y=Wrap(origin.Y.RawValue>>8);upperLimit=unchecked((ushort)((y>>8)-144));
        Phase=2;HeadPhase=2;RiderWait=Contacts=0;Upward=0;wait=1;fireGate=37;fireWait=returnPhase=angle=below=side=0;
        Alive=HeadAlive=true;SecondaryColumn=headHitPending=finishGun=shotRequest=false;
        Select(0);PlatformAnimation.Set(X1LiftCannonData.AnimationTable,7,X1LiftCannonData.Read);
    }
    public void LoseHead(){if(HeadAlive){HeadAlive=false;headHitPending=true;}}
    public void Retire()=>Alive=HeadAlive=false;
    public bool OutsideCamera(int left,int top,int width=256,int height=224)
        =>(ushort)((x>>8)-left+96)>=width+192 || (ushort)((y>>8)-top+80)>=height+160;

    public void Advance(ushort playerY,bool playerContact,Func<X1TerrainSample,byte> terrain,
        Func<X1LiftCannonEmission,bool> emit,Func<Vector,bool> smoke)
    {
        if(!Alive)return;
        Vector before=Origin;
        switch(Phase)
        {
            case 2:
                if(--wait==0)
                {
                    bool playerBelow=playerY>=(ushort)(y>>8);
                    Upward=playerBelow?(short)-384:(short)384;Phase=playerBelow?(byte)6:(byte)4;
                    targetY=unchecked((ushort)(playerY-(playerBelow?-32:72)));wait=96;
                }
                break;
            case 4:
            case 6:
                if(!headHitPending && --fireGate==0)
                {
                    byte flag=(byte)(angle==0?1:2);
                    if(HeadAlive && (HeadAnimation.Flags&flag)!=0)
                    {
                        fireGate=37;fireWait=16;returnPhase=Phase;Phase=8;shotRequest=true;
                        angle=HeadAnimation.Flags==1?(byte)1:(byte)0;break;
                    }
                    fireGate=1;
                }
                if(Phase==4 && unchecked((short)((ushort)(y>>8)-upperLimit))<0){Phase=10;break;}
                Move();
                if(Phase==6)Terrain(before,terrain);
                if(Phase==6 && ((Contacts&4)!=0 || unchecked((short)(targetY-(ushort)(y>>8)))<0) ||
                    Phase==4 && unchecked((short)((ushort)(y>>8)-targetY))<0)Phase=2;
                PlatformAnimation.Advance(0xAF0000,X1LiftCannonData.Read);
                break;
            case 8:
                if(--fireWait==0){Phase=returnPhase;finishGun=true;}
                break;
            case 10:
                if(!playerContact)Phase=2;else PlatformAnimation.Advance(0xAF0000,X1LiftCannonData.Read);
                break;
            case 12:
                Upward=unchecked((short)(Upward-64));Move();Terrain(before,terrain);
                if((Contacts&4)!=0){Phase=14;RiderWait=0;}
                break;
            case 14:
                if(!playerContact)RiderWait=0;
                else if(++RiderWait==90){Phase=16;Upward=384;targetY=unchecked((ushort)((y>>8)-200));}
                break;
            case 16:
                if(unchecked((short)((ushort)(y>>8)-targetY))>=0)Move();
                break;
        }
        if(headHitPending){headHitPending=false;Phase=12;Upward=0;}
        if(unchecked((short)((ushort)(y>>8)-(ushort)(upperLimit+48)))<0)SecondaryColumn=true;
        AdvanceHead(emit,smoke);
    }
    public byte Contacts {get;private set;}
    private void Terrain(Vector previous,Func<X1TerrainSample,byte> terrain)
    {
        var r=X1EnemyTerrain.Resolve(Origin,(ushort)previous.X.Floor(),(ushort)previous.Y.Floor(),Upward,64,0,false,
            new(0,0,17,6,0),terrain,below,side);
        y=Wrap(r.Origin.Y.RawValue>>8);x=Wrap(r.Origin.X.RawValue>>8);below=r.Below;side=r.Side;Contacts=r.Contact;
    }
    private void AdvanceHead(Func<X1LiftCannonEmission,bool> emit,Func<Vector,bool> smoke)
    {
        if(!HeadAlive)return;
        if(HeadPhase==4)
        {
            if((HeadAnimation.Flags&128)!=0 && finishGun){finishGun=false;HeadPhase=2;Select(angle!=0?0:14);}
            else HeadAnimation.Advance(0xAF0000,X1LiftCannonData.Read);
            return;
        }
        if(shotRequest)
        {
            shotRequest=false;HeadPhase=4;bool diagonal=HeadAnimation.Flags!=1;Select(diagonal?13:2);
            int dx=diagonal?8:16,dy=diagonal?-8:0,speed=diagonal?368:512;
            for(int i=-1;i<=1;i+=2)
                if(!emit(new(HeadOrigin+(i*dx,dy),new(FixedSingle.FromSubpixels(i*speed),FixedSingle.FromSubpixels(diagonal?-368:0)),diagonal)))break;
            for(int i=-1;i<=1;i+=2)if(!smoke(HeadOrigin+(i*(diagonal?12:20),diagonal?-12:0)))break;
        }
        else if(Phase is not (2 or 10))HeadAnimation.Advance(0xAF0000,X1LiftCannonData.Read);
    }
    private void Move()=>y=Wrap(y-Upward);
    private void Select(int selector)=>HeadAnimation.Set(X1LiftCannonData.AnimationTable,selector,X1LiftCannonData.Read);
    private static int Wrap(int value)=>value&0xFFFFFF;
}

[XSharp.Serialization.Serializable]
public sealed class X1LiftCannonShotControl
{
    private int x,y;private short vx,vy;private byte lifetime;private bool diagonal;
    public bool Alive {get;private set;}
    public bool Visible {get;private set;}
    public NativeSpriteAnimation Animation {get;}=new();
    public Vector Origin=>new(FixedSingle.FromSubpixels((x<<8)>>8),FixedSingle.FromSubpixels((y<<8)>>8));
    public Vector Velocity=>new(FixedSingle.FromSubpixels(vx),FixedSingle.FromSubpixels(vy));
    public void Initialize(Vector origin,Vector velocity,bool diagonal,int left,int top,int width=256,int height=224)
    {
        x=origin.X.RawValue>>8;y=origin.Y.RawValue>>8;vx=(short)(velocity.X.RawValue>>8);vy=(short)(velocity.Y.RawValue>>8);
        this.diagonal=diagonal;lifetime=96;Alive=true;Visible=!diagonal && InView(left,top,width,height);
        Animation.Set(X1LiftCannonData.AnimationTable,5,X1LiftCannonData.Read);
    }
    public void Advance(int left,int top,int width=256,int height=224,bool retire=true)
    {
        if(!Alive)return;
        if(--lifetime==0){Alive=Visible=false;return;}
        x=(x+vx)&0xFFFFFF;y=(y+vy)&0xFFFFFF;Visible=InView(left,top,width,height);
        if(!diagonal)Animation.Advance(0xAF0000,X1LiftCannonData.Read);
        if(retire && (!diagonal && !Visible || diagonal && ((ushort)((x>>8)-left+64)>=width+128 || (ushort)((y>>8)-top+64)>=height+128)))Alive=false;
    }
    private bool InView(int left,int top,int width,int height)=>(ushort)((x>>8)-left+32)<width+64 && (ushort)((y>>8)-top+16)<height+32;
}
