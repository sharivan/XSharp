using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

public readonly record struct X2SpeedBurnerContact(Vector Origin, byte Flags);
public interface IX2SpeedBurnerTerrain
{
    bool IsWater(Vector origin);
    byte MaterialBelow(Vector origin);
    X2SpeedBurnerContact ProbeGroundFlame(Vector origin,Vector velocity);
}

/// <summary>X2 actor0E ($02:ADB5), including its ground child and water alias23.
/// One Step is an admitted controller update; allocation/terrain are host inputs.</summary>
[Serializable]
public sealed class X2SpeedBurnerControl
{
    public readonly record struct State(bool Alive,bool Ground,bool Water,bool Right,byte Routine,byte Phase,byte Timer,
        byte Contact,int X,int Y,short Vx,short NativeVy,byte Selector,ushort Script,byte Remaining,bool Visible);
    private NativeAnimation animation=new();
    private int x,y; private short vx,vy; private byte routine,phase,timer,contact,selector;
    private bool ground,water,right,impactStarted;
    public bool Alive {get;private set;}
    public bool Visible {get;private set;}
    public bool Water => water;
    // $08:D79A checks the slot and inhibit byte independently of drawing.
    // The converted $23 shot and a lethal impact keep their gate open.
    public bool CanDamage => Alive && (routine is 2 or 6 or 12 or 14) && (!ground || phase != 0);
    public Vector Origin=>new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public Vector Velocity=>new(FixedSingle.FromSubpixels(vx),FixedSingle.FromSubpixels(-vy));
    public byte Image=>animation.Frame;
    public bool GroundFlameRequested {get;private set;}
    public bool TrailRequested {get;private set;}
    public bool WaterPlumesRequested {get;private set;}
    public Vector ChildOrigin {get;private set;}
    public byte? SoundRequested {get;private set;}
    public State Snapshot=>new(Alive,ground,water,right,routine,phase,timer,contact,x,y,vx,vy,selector,animation.Address,animation.Remaining,Visible);
    public Box Hitbox
    {
        get
        {
            if(ground) return new((right?-3:3,-1),(-9,-7),(9,7));
            (int w,int h)=(animation.Flags&15) switch {0=>(6,7),1=>(9,8),2=>(10,12),_=>(12,16)};
            return new(Vector.NULL_VECTOR,(-w,-h),(w,h));
        }
    }
    public void Begin(Vector origin,bool facingRight,bool groundChild=false,bool submerged=false)
    {
        if(Alive) throw new InvalidOperationException("Speed Burner is already active.");
        x=Wrap(origin.X.RawValue>>8);y=Wrap(origin.Y.RawValue>>8);right=facingRight;ground=groundChild;water=submerged&&!ground;
        vx=(short)((right?1:-1)*(ground?256:1280));vy=ground?(short)-1024:(short)0;
        // $02:AE9A reaches the draw call only on the first rolling visit,
        // after the fall and the visit that consumes floor contact.
        Alive=true;Visible=!ground;routine=ground?(byte)12:water?(byte)14:(byte)2;
        phase=contact=0;timer=ground?(byte)60:(byte)0;impactStarted=false;ClearRequests();
        SetAnimation(ground?(byte)1:(byte)6);
        if(!ground) SoundRequested=water?(byte)0x39:(byte)0x38;
    }
    public void Hit() { if (CanDamage) routine = 4; }
    public void Hit(bool lethal) { if (CanDamage) routine = lethal ? (byte)6 : (byte)8; }
    private void SetAnimation(byte id){selector=id;animation.Set(0x25,id);}
    private void ClearRequests(){GroundFlameRequested=TrailRequested=WaterPlumesRequested=false;SoundRequested=null;}
    public void Step(IX2SpeedBurnerTerrain world,int cameraX,int cameraY,long frame)
    {
        ClearRequests();if(!Alive)return;
        ChildOrigin=Origin; // Native child helpers copy integer XY before parent motion.
        if(routine==10){Alive=Visible=false;return;}
        if(routine is 4 or 6 or 8)
        {
            // $02:AF16 releases both the $0E water alias and ground child.
            if (ground || water) { Alive = Visible = false; return; }
            if(!impactStarted){impactStarted=true;SetAnimation(8);}
            if(animation.Marker)routine=10;
            animation.Advance();Draw(cameraX,cameraY);return;
        }
        if(ground){Ground(world,cameraX,cameraY);return;}
        if(water)
        {
            Visible=false;
            if(unchecked((ushort)((x>>8)-cameraX+64))>=384 || unchecked((ushort)((y>>8)-cameraY+64))>=352){routine=10;return;}
            if(phase==0){phase=2;WaterPlumesRequested=true;SetAnimation(5);}else MoveX();
            return;
        }
        if(!Visible){routine=10;return;}
        if(phase==0)
        {
            if(animation.Marker){phase=2;SetAnimation(7);}
            animation.Advance();
        }
        else {animation.Advance();TrailRequested=(frame&3)==0;}
        if((frame&3)==0 && world.MaterialBelow(Origin)>=0x33)GroundFlameRequested=true;
        if(world.IsWater(Origin)){water=true;routine=14;phase=0;}
        MoveX();Draw(cameraX,cameraY);
    }
    private void Ground(IX2SpeedBurnerTerrain world,int cx,int cy)
    {
        switch(phase)
        {
            case 0:
                if(--timer==0){routine=10;break;}
                if((contact&4)!=0){phase=2;timer=60;vx=(short)((right?1:-1)*512);}
                MoveX();y=Wrap(y-vy);break;
            case 2:
                if(--timer==0 || (contact&4)==0 || (contact&3)!=0){phase=4;SetAnimation(2);break;}
                animation.Advance();Draw(cx,cy);
                if(!Visible){phase=4;SetAnimation(2);break;}MoveX();break;
            case 4:
                if(animation.Marker)routine=10;
                animation.Advance();Draw(cx,cy);MoveX();break;
        }
        var result=world.ProbeGroundFlame(Origin,Velocity);
        x=Wrap(result.Origin.X.RawValue>>8);y=Wrap(result.Origin.Y.RawValue>>8);contact=result.Flags;
    }
    private void Draw(int cx,int cy)=>Visible=unchecked((ushort)((x>>8)-cx+32))<320&&unchecked((ushort)((y>>8)-cy+16))<256;
    private void MoveX()=>x=Wrap(x+vx);
    private static int Wrap(int value)=>(value<<8)>>8;
}
