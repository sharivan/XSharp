using System;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

/// <summary>Host operations for the source controller. No renderer, ROM or engine types.</summary>
public interface IX1GulpferServices
{
    Vector PlayerOrigin { get; }
    Box PlayerHitbox { get; }
    bool CanCapturePlayer { get; }
    bool OwnsPlayer { get; }
    bool JumpPressed { get; }
    bool HorizontalHeld { get; }
    bool CapturePlayer();
    void SuctionPlayer(Vector delta);
    void PlaceCapturedPlayer(Vector origin, bool swallowed);
    void ReleasePlayer();
    void DamagePlayer(int damage);
    void DeathSound();
    void EmitBubble(bool rising, int horizontalOffset);
    byte NextRandom();
    byte Terrain(ushort x, ushort y);
}

/// <summary>X1 USA82:A33A..A7D3. Coupled source body/capture/death controller.
/// Motion is signed8.8 and coordinate fractions survive native integer assignments.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1GulpferControl
{
    private int x,y;
    private ushort homeX;
    private byte segments, below, side;
    private bool playerStateSuspended;
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public byte Wait { get; private set; }
    public byte Contacts { get; private set; }
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public int Health { get; private set; }
    public bool Right { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool BubbleActive { get; private set; }
    public bool Swallowed => Phase==8;
    public bool Capturing => Phase==4 && Subphase==4 || Swallowed;
    public bool Dying => Phase==10;
    // Align the wrapped signed 16.8 coordinates with the host 16.16 sign bit.
    public Vector Origin => new(FixedSingle.FromRawValue(x<<8),FixedSingle.FromRawValue(y<<8));
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal),FixedSingle.FromSubpixels(-Upward));
    public NativeSpriteAnimation Animation { get; }=new();
    // Canonical left-facing local geometry; the entity applies its normal mirror.
    public Box Hitbox => Swallowed ? new Box(-20,-23,40,46) : new Box(-11,-17,24,34);

    public void Initialize(Vector origin)
    {
        x=Wrap(origin.X.RawValue>>8);y=Wrap(origin.Y.RawValue>>8);homeX=(ushort)(x>>8);
        Phase=2;Subphase=Wait=segments=below=side=Contacts=0;
        Horizontal=Upward=0;Health=10;Right=Visible=BubbleActive=playerStateSuspended=false;Alive=true;Select(0);
    }

    public void Advance(IX1GulpferServices host)
    {
        if(!Alive)return;
        if(Capturing && !host.OwnsPlayer)AbortCapture(host);
        switch(Phase)
        {
            case 2:
                if(Subphase==0)
                {
                    Subphase=1;Right=host.PlayerOrigin.X.Floor()>=(ushort)(x>>8);
                    Horizontal=(short)(Right?128:-128);Wait=30;
                }
                x=Wrap(x+Horizontal);Animate();
                if(--Wait==0)BeginOpen(host);
                break;
            case 4:
                if(Subphase==4)
                {
                    Pull(host);Animate();
                    if((Animation.Flags&128)!=0)
                    {
                        Phase=8;Subphase=0;Wait=180;RestorePlayerState(host);
                        host.PlaceCapturedPlayer(IntegerOrigin(host.PlayerOrigin),true);
                    }
                    break;
                }
                if(Subphase==0){Subphase=2;Wait=180;}
                Animate();
                if(--Wait==0){Phase=6;Subphase=segments=0;BubbleActive=false;break;}
                if(host.CanCapturePlayer && InCaptureCone(host.PlayerOrigin))
                {
                    Pull(host);
                    Box mouth=Origin+new Box(Right?10:-20,-10,10,24);
                    if(mouth.RoundOriginToFloor().IsOverlaping(host.PlayerHitbox.RoundOriginToFloor()) && host.CapturePlayer())
                    {
                        Subphase=4;BubbleActive=false;playerStateSuspended=true;Select(1);host.EmitBubble(true,16);
                    }
                }
                break;
            case 6:
                if(Subphase==0)
                {
                    segments++;
                    if(segments>=8 && (host.NextRandom()&1)!=0){BeginOpen(host);break;}
                    segments++;Wait=30;Subphase=1;
                    byte angle=Aim(host.PlayerOrigin);Right=(angle&16)==0;
                    Horizontal=(short)(X1GulpferData.Horizontal(angle)>>2);Upward=(short)(X1GulpferData.Upward(angle)>>2);
                }
                ReverseAtAnchor();
                MoveTerrain(host,Upward<0 || host.Terrain((ushort)(x>>8),unchecked((ushort)((y>>8)-24)))==0x0D);
                if(Contacts!=0 || --Wait==0)Subphase=0;
                Animate();
                break;
            case 8:
                Animate();ReverseAtAnchor();Horizontal=(short)(Right?128:-128);
                MoveTerrain(host,false);
                // 82:A5EA flips facing after terrain on a side hit or a negative X word.
                if((Contacts&3)!=0 || (x&0x800000)!=0)Right=!Right;
                host.PlaceCapturedPlayer(IntegerOrigin(host.PlayerOrigin),true);
                if(--Wait==0){host.DamagePlayer(2);Wait=180;}
                if(Subphase==4)
                {
                    if((Animation.Flags&128)!=0)Subphase=0;
                }
                else if(host.JumpPressed)
                {
                    Subphase=4;Select(4);Health=System.Math.Max(0,Health-2);
                    if(Health==0)BeginDeath(host,true);
                }
                else if(Subphase==0 && host.HorizontalHeld){Subphase=2;Select(3);}
                else if(Subphase==2 && (Animation.Flags&128)!=0 && !host.HorizontalHeld){Subphase=0;Select(2);}
                break;
            case 10:
                Animate();
                if((Animation.Flags&128)!=0){Alive=Visible=false;host.EmitBubble(true,0);}
                break;
        }
    }

    public void WeaponDamage(IX1GulpferServices host,int health)
    {
        if(Dying || !Alive)return;
        Health=System.Math.Max(0,health);
        if(Health==0)BeginDeath(host,false);
    }
    public void AbortCapture(IX1GulpferServices host)
    {
        RestorePlayerState(host);host.ReleasePlayer();
        Phase=4;Subphase=2;Wait=180;BubbleActive=false;Select(0);
    }
    public void Retire(IX1GulpferServices host)
    {
        RestorePlayerState(host);host.ReleasePlayer();Alive=Visible=BubbleActive=false;
    }
    public void UpdateViewport(int left,int top,int width=256,int height=224)
        =>Visible=Alive && (ushort)((x>>8)-left+32)<width+64 && (ushort)((y>>8)-top+16)<height+32;
    public bool Outside(int left,int top,int width,int height)
        =>(ushort)((x>>8)-left+64)>=width+128 || (ushort)((y>>8)-top+64)>=height+128;
    private void BeginDeath(IX1GulpferServices host,bool struggle)
    {
        Phase=10;BubbleActive=false;Select(struggle?6:7);host.DeathSound();RestorePlayerState(host);host.ReleasePlayer();
    }
    private void BeginOpen(IX1GulpferServices host)
    {
        Phase=4;Subphase=0;BubbleActive=true;host.EmitBubble(false,0);
    }
    private void RestorePlayerState(IX1GulpferServices host)
    {
        if(!playerStateSuspended)return;
        playerStateSuspended=false;host.NextRandom(); //849FAD performs this draw even though its integrity check is irrelevant here.
    }
    private bool InCaptureCone(Vector target)
    {
        int dx=target.X.Floor()-(ushort)(x>>8);byte angle=Aim(target);
        return Right ? dx>=0 && dx<96 && angle>=6 && angle<11 : dx>=-96 && dx<0 && angle>=22 && angle<27;
    }
    private byte Aim(Vector target)=>NativeAim32.Select((ushort)(x>>8),(ushort)(y>>8),
        unchecked((ushort)target.X.Floor()),unchecked((ushort)target.Y.Floor()),X1GulpferData.Octant);
    private void Pull(IX1GulpferServices host)
    {
        byte angle=Aim(host.PlayerOrigin);
        host.SuctionPlayer(new Vector(FixedSingle.FromSubpixels(-X1GulpferData.Horizontal(angle)),FixedSingle.FromSubpixels(X1GulpferData.Upward(angle))));
    }
    private void ReverseAtAnchor()
    {
        // 82:A799 uses subtraction carry to compare the unsigned X words before moving.
        int dx=(x>>8)-homeX;
        if(dx>=128 && Right || dx<=-128 && !Right){Right=!Right;Horizontal=unchecked((short)-Horizontal);}
    }
    private void MoveTerrain(IX1GulpferServices host,bool vertical)
    {
        Vector previous=Origin;x=Wrap(x+Horizontal);if(vertical)y=Wrap(y-Upward);
        var result=X1EnemyTerrain.Resolve(Origin,unchecked((ushort)previous.X.Floor()),unchecked((ushort)previous.Y.Floor()),
            Upward,0,0,Right,new(-1,0,14,23,6),p=>host.Terrain(p.X,p.Y),below,side);
        x=Wrap(result.Origin.X.RawValue>>8);y=Wrap(result.Origin.Y.RawValue>>8);Contacts=result.Contact;below=result.Below;side=result.Side;
    }
    private Vector IntegerOrigin(Vector target)=>new(FixedSingle.FromPixelsAndSubPixels(unchecked((short)(x>>8)),(byte)(target.X.RawValue>>8)),
        FixedSingle.FromPixelsAndSubPixels(unchecked((short)(y>>8)),(byte)(target.Y.RawValue>>8)));
    private static int Wrap(int value)=>value&0xFFFFFF;
    private void Select(int selector)=>Animation.Set(X1GulpferData.BodyAnimationTable,selector,X1GulpferData.Read);
    private void Animate()=>Animation.Advance(0xAF0000,X1GulpferData.Read);
}

[XSharp.Serialization.Serializable]
public sealed class X1GulpferBubbleControl
{
    public Vector Origin { get; private set; }
    public bool Rising { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public NativeSpriteAnimation Animation { get; }=new();
    public void Initialize(Vector origin,bool rising)
    {
        Origin=origin;Rising=rising;Alive=true;Visible=false;
        Animation.Set(X1GulpferData.BubbleAnimationTable,rising?1:0,X1GulpferData.Read);
    }
    public void Advance(bool parentActive,Func<ushort,ushort,byte> terrain,int left,int top,int width=256,int height=224)
    {
        if(!Alive)return;
        if(Rising)
        {
            Origin+=(0,-1);
            byte tile=terrain(unchecked((ushort)Origin.X.Floor()),unchecked((ushort)(Origin.Y.Floor()-18)));
            if(tile is not (0x0D or 0x0E)){Alive=Visible=false;return;}
        }
        else if(!parentActive){Alive=Visible=false;return;}
        Animation.Advance(0xAF0000,X1GulpferData.Read);
        UpdateViewport(left,top,width,height);
        if(Rising && !Visible)Alive=false;
    }
    public void UpdateViewport(int left,int top,int width=256,int height=224)
        =>Visible=Alive && (ushort)(Origin.X.Floor()-left+32)<width+64 && (ushort)(Origin.Y.Floor()-top+16)<height+32;
}
