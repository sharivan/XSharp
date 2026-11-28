using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X1;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Native actor2B terrain fragment. Its controller owns motion,
/// animation, lifetime and slot-parity flicker; rendering never advances them.</summary>
[NativeSoundGame(OriginalGame.X1)]
public sealed class X1TerrainDebrisEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache()
    {
        var sheet=Engine.CreateSpriteSheet("X1 Terrain Debris",true,true);
        sheet.CurrentTexture=Engine.CreateImageTextureFromAsset("Sprites.X.X1TerrainDebris.png");
        var sequence=sheet.AddFrameSquence("Debris");
        for(int i=0;i<17;i++)sequence.AddFrame(15,15,i*32,0,32,32);
        sheet.ReleaseCurrentTexture();
    }
    private X1TerrainDebrisControl control=new();
    private long initializedFrame;
    public int NativeSlot { get; set; }
    public int OriginalStage { get; set; }
    public byte Variant { get; set; }
    public short InitialVx { get; set; }
    public short InitialVy { get; set; }
    public override bool InitializeInCurrentUpdate=>true;
    public X1TerrainDebrisControl OriginalControl=>control;
    protected override void OnCreate(){base.OnCreate();SpriteSheetName="X1 Terrain Debris";}
    protected override void OnSpawn()
    {
        base.OnSpawn();initializedFrame=Engine.FrameCounter;
        CheckCollisionWithSolidSprites=false;KillOnOffscreen=false;Direction=DefaultDirection=Direction.RIGHT;
        control.Initialize(OriginalStage,Variant,NativeSlot,Origin,InitialVx,InitialVy);Sync();
    }
    protected override void OnPostSpawn(){base.OnPostSpawn();Sync();}
    protected override void OnThink()
    {
        base.OnThink();if(Engine.Paused)return;
        var viewport=Engine.Camera.LeftTop+Engine.HeadImpactShakeOffset;
        if(Engine.FrameCounter!=initializedFrame)control.Advance(viewport.X.Floor(),viewport.Y.Floor());
        Sync();if(!control.Alive)Kill();
    }
    private void Sync()
    {
        Origin=control.Origin;Velocity=control.Velocity;Visible=control.Visible;
        SetCurrentAnimationByName("Debris",control.AtlasCell);Animating=false;
    }
    protected override void DoPhysics() { }
}
