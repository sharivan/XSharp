using System;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X1;

public readonly record struct X1SnowShooterEmission(Vector Origin, short Horizontal, short Upward, bool Right);

/// <summary>X1 USA87:DE93..E037. The stored aim is sampled before the48-update windup.</summary>
[Serializable]
public sealed class X1SnowShooterControl
{
    public Vector Origin { get; private set; }
    public byte Phase { get; private set; }
    public byte Counter { get; private set; }
    public bool Right { get; private set; }
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public NativeSpriteAnimation Animation { get; } = new();
    public void Initialize(Vector origin, Vector target)
    {
        Origin=origin;Phase=2;Counter=20;Right=(ushort)target.X.Floor()>=(ushort)origin.X.Floor();
        Horizontal=Upward=0;Alive=true;Visible=false;SetIdle();
    }
    public void StartWindup() { Phase=4;Counter=48;Animation.Set(X1SnowShooterData.AnimationTable,0,X1SnowShooterData.Read); }
    public void RestartIdleCycle() { Phase=2;Counter=90;SetIdle(); }
    public void SetIdle() => Animation.Set(X1SnowShooterData.AnimationTable,1,X1SnowShooterData.Read);
    public void Advance(Vector target, Action<X1SnowShooterEmission> emit)
    {
        if(!Alive)return;
        if(Phase==2)
        {
            if(Counter>=21)Right=(ushort)target.X.Floor()>=(ushort)Origin.X.Floor();
            if(Counter==20)
            {
                Counter--;
                byte angle=NativeAim32.Select((ushort)Origin.X.Floor(),(ushort)Origin.Y.Floor(),
                    (ushort)target.X.Floor(),(ushort)target.Y.Floor(),X1SnowShooterData.Octant);
                int minimum=Right?4:20,maximum=Right?12:28;
                if(angle<minimum || angle>=maximum)Counter=90;
                else { Horizontal=X1SnowShooterData.Horizontal(angle);Upward=X1SnowShooterData.Upward(angle); }
            }
            else if(--Counter==0)StartWindup();
        }
        else if(--Counter==0)
        {
            Phase=2;Counter=90;
            emit?.Invoke(new(new(Origin.X.Floor(),unchecked((ushort)(Origin.Y.Floor()+16))),Horizontal,Upward,Right));
            SetIdle();
        }
        else Animation.Advance(0xAF0000,X1SnowShooterData.Read);
    }
    public void UpdateViewport(int x,int y,int width=256,int height=224,bool retire=true)
    {
        if(retire && (unchecked((ushort)(Origin.X.Floor()-x+64))>=width+128 ||
            unchecked((ushort)(Origin.Y.Floor()-y+64))>=height+128))Alive=false;
        Visible=Alive && unchecked((ushort)(Origin.X.Floor()-x+32))<width+64 &&
            unchecked((ushort)(Origin.Y.Floor()+32-y+16))<height+32;
    }
}

/// <summary>Separate enemy-projectile23 ($87:8968). Init draws without motion;
/// expiry is checked before contact/motion on the64th admitted update.</summary>
[Serializable]
public sealed class X1SnowShooterShotControl
{
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public byte Remaining { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public NativeSpriteAnimation Animation { get; } = new();
    public void Initialize(Vector origin,Vector velocity,int cameraX,int cameraY,int width=256,int height=224)
    {
        Origin=origin;Velocity=velocity;Remaining=64;Alive=true;UpdateViewport(cameraX,cameraY,width,height);
        Animation.Set(X1SnowShooterData.AnimationTable,2,X1SnowShooterData.Read);
    }
    public void Advance(int x,int y,int width=256,int height=224,bool retire=true)
    {
        if(!Alive)return;
        if(--Remaining==0) { Alive=Visible=false;return; }
        Origin=new(FixedSingle.FromRawValue(unchecked(((Origin.X+Velocity.X).RawValue>>8)<<8)),
            FixedSingle.FromRawValue(unchecked(((Origin.Y+Velocity.Y).RawValue>>8)<<8)));
        Animation.Advance(0xAF0000,X1SnowShooterData.Read);UpdateViewport(x,y,width,height);
        if(retire && !Visible)Alive=false;
    }
    private void UpdateViewport(int x,int y,int width,int height) => Visible=
        unchecked((ushort)(Origin.X.Floor()-x+32))<width+64 && unchecked((ushort)(Origin.Y.Floor()-y+16))<height+32;
}
