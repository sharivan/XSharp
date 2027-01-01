using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Tombot;

/// <summary>Detached native small30, with its own motion/lifetime and no terrain physics.</summary>
public class TombotLoad : SpriteEffect, IX1GravityPoolEffect
{
    [Precache]
    new internal static void Precache() => Engine.CallPrecacheAction<Tombot>();
    public int NativeSlot { get; set; }
    [field: XSharp.Serialization.NamedSnapshotOnly] internal byte SourceAttributes { get; set; }
    public override bool UpdateAfterCamera => Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X1;
    byte IX1GravityPoolEffect.StoredGravity => 0x30;
    public X1TombotEffectKind Fragment { get; set; }
    internal byte FragmentQueue => Fragment == X1TombotEffectKind.FrontFragment ? (byte)6 : (byte)4;
    internal byte FragmentParameter => Alive
        ? (OriginalControl.Parity ? (byte)1 : (byte)0)
        : Fragment == X1TombotEffectKind.FrontFragment ? (byte)6 : (byte)5;
    protected override byte? OriginalObjectQueue => FragmentQueue;
    public X1TombotEffectControl OriginalControl { get; } = new();
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override void OnCreate()
    {
        base.OnCreate();DefaultDirection=Direction.LEFT;
        PaletteName="tombotPalette";SpriteSheetName="Tombot";SetAnimationNames("Load");InitialAnimationName="Load";
    }
    protected override Box GetHitbox() => Tombot.LOAD_HITBOX;
    protected override void DoPhysics() { }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithSolidSprites=false;Animating=false;HasGravity=false;Blinking=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();initializedFrame=Engine.FrameCounter;
        OriginalControl.Initialize(new(Fragment,Origin,Direction==Direction.RIGHT));
        // Rev 1 $88:EA3A initializes the record and runs the first hidden motion step.
        Advance();
    }
    private void Advance()
    {
        // $88:EA5C tests bounds only on alternating submissions. $EA66
        // releases the record on the same visit as the failed bounds check.
        OriginalControl.Advance(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor(), UpdateAfterCamera || KillOnOffscreen);
        Origin=OriginalControl.Origin;Velocity=OriginalControl.Velocity;Visible=OriginalControl.Visible;Animating=false;
        SetCurrentAnimationByName("Load",OriginalControl.Animation.Frame);
        if(!OriginalControl.Alive)Kill();
    }
    protected override void OnThink()
    {
        base.OnThink();if(!Engine.Paused && Engine.FrameCounter!=initializedFrame)Advance();
    }
}

/// <summary>Small31: source-derived lifetime/motion and original sprite17 OAM frames.</summary>
public class TombotTakeoffDust : SpriteEffect, IX1GravityPoolEffect
{
    [Precache]
    new internal static void Precache()
    {
        var sheet=Engine.CreateSpriteSheet("TombotDust",true,true);
        sheet.CurrentTexture=Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.TombotDust.png");
        var sequence=sheet.AddFrameSquence("Expand");
        foreach(var frame in X1TombotDustArtData.Frames)
            sequence.AddFrame(frame.OriginX,frame.OriginY,frame.Left,frame.Top,frame.Width,frame.Height);
        sheet.ReleaseCurrentTexture();
    }
    public int NativeSlot { get; set; }
    [field: XSharp.Serialization.NamedSnapshotOnly] internal byte SourceAttributes { get; set; }
    public override bool UpdateAfterCamera => Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X1;
    public X1TombotEffectControl OriginalControl { get; } = new();
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    byte IX1GravityPoolEffect.StoredGravity => 0x10;
    protected override byte? OriginalObjectQueue => 0;
    protected override void OnCreate()
    {
        base.OnCreate();DefaultDirection=Direction.LEFT;SpriteSheetName="TombotDust";SetAnimationNames("Expand");InitialAnimationName="Expand";
    }
    protected override void DoPhysics() { }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithSolidSprites=false;Animating=false;HasGravity=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();initializedFrame=Engine.FrameCounter;
        // $83:E785 copies the body attributes, $82:F90D retains bit 6.
        Direction = (SourceAttributes & 0x40) == 0 ? Direction.LEFT : Direction.RIGHT;
        OriginalControl.Initialize(new(X1TombotEffectKind.TakeoffDust,Origin,Direction==Direction.RIGHT));
        Velocity = Vector.NULL_VECTOR;
        Visible = false;
    }
    protected override void OnThink()
    {
        base.OnThink();if(Engine.Paused || Engine.FrameCounter==initializedFrame)return;
        OriginalControl.Advance(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen);
        Origin=OriginalControl.Origin;Velocity=OriginalControl.Velocity;Visible=OriginalControl.Visible;Animating=false;
        SetCurrentAnimationByName("Expand",OriginalControl.Animation.Frame==31?5:System.Math.Max(0,OriginalControl.Animation.Frame-3));
        if(!OriginalControl.Alive)Kill();
    }
}
