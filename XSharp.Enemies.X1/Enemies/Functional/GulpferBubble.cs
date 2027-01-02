using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Native small-effect17 with its own group2B graphics and silent water lifetime.</summary>
public sealed class GulpferBubble : SpriteEffect, IX1SmallPoolEffect
{
    public override int ControllerPriority => 200 + NativeSlot;
    public override byte? OriginalObjectPalette => 2;
    public bool Rising { get; set; }
    public int NativeSlot { get; set; }
    public EntityReference<Gulpfer> Owner { get; set; }
    public X1GulpferBubbleControl OriginalControl { get; }=new();
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<ArmorSoldierExplosion>();
        var assembly=typeof(GulpferBubble).Assembly;
        using var stream=assembly.GetManifestResourceStream("XSharp.Enemies.X1.Assets.Enemies.GulpferBubble.json")!;
        var art=JsonSerializer.Deserialize<EnemyArt>(stream)!;
        var colors=art.Palette.Select(c=>new Color(c[0],c[1],c[2],c[3])).ToArray();colors[0]=Color.Transparent;
        var palette=Engine.PrecachePalette("GulpferBubble",colors);var sheet=Engine.CreateSpriteSheet("GulpferBubble",true,true);
        sheet.CurrentPalette=palette;sheet.CurrentTexture=Engine.CreateImageTextureFromEmbeddedResource(assembly,"Enemies.GulpferBubble.png");
        var sequence=sheet.AddFrameSquence("Original");
        foreach(var f in art.Frames)sequence.AddFrame(f.OriginX,f.OriginY,f.Left,f.Top,f.Width,f.Height,1);
        sheet.ReleaseCurrentTexture();
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection=Direction.LEFT;
        SpriteSheetName="GulpferBubble";
        // The PNG uses the fish palette for indexing, but the small
        // effect submits OBJ $65 (common palette 2), not the body's $6B.
        PaletteName=ArmorSoldierExplosion.Data.Key;
        SetAnimationNames("Original");InitialAnimationName="Original";
    }
    protected override Box GetHitbox()=>Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckTouchingEntities=CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;HasGravity=false;Animating=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();initializedFrame=Engine.FrameCounter;OriginalControl.Initialize(Origin,Rising);
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if(Engine.FrameCounter!=initializedFrame)OriginalControl.Advance(Owner?.Target is {Alive:true,MarkedToRemove:false} owner && owner.OriginalControl.BubbleActive,
            Gulpfer.ReadTerrain,Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());
        Sync();if(!OriginalControl.Alive)Kill();
    }
    private void Sync()
    {
        Origin=OriginalControl.Origin;Visible=OriginalControl.Visible;Animating=false;SetCurrentAnimationByName("Original",OriginalControl.Animation.Frame);
    }
}
