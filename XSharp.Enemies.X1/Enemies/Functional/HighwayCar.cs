using System.Text.Json;
using XSharp.Engine;
using XSharp.Graphics;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

public enum HighwayCarModel { Standard, Compact, Damaged }

/// <summary>Passing traffic, X1 type 1 event $21. No driver, collision or attack.</summary>
[Entity("prop_highway_car")]
public sealed class HighwayCar : Sprite, IX1MovingPoolEffect, IX1HighwayTraffic
{
    public override byte? OriginalObjectPalette => Model switch
    {
        HighwayCarModel.Standard => 5,
        HighwayCarModel.Compact => 6,
        HighwayCarModel.Damaged => 7,
        _ => null
    };

    public HighwayCarModel Model { get; set; }
    public int SpeedSubpixels { get; set; } = 512;
    public bool DrawBehindPlayer { get; set; }
    public int NativeSlot { get; private set; } = -1;
    public override int ControllerPriority => 200 + NativeSlot;
    public override bool UpdateAfterCamera => true;
    private int animationStep;
    public int Image => animationStep == 3 ? 1 : animationStep;
    public int Remaining { get; private set; }

    internal const string SheetName = "X1 Highway Cars";
    internal sealed record Cell(int Left, int Top, int Width, int Height, int[] Origin, int[] Pieces);
    internal sealed record Art(string Name, int[][] Palette, Cell[] Frames);
    private sealed record Manifest(Art[] Models);

    internal static Art[] Models { get; } = LoadModels();

    private static Art[] LoadModels()
    {
        using var stream = typeof(HighwayCar).Assembly.GetManifestResourceStream(
            "XSharp.Enemies.X1.Assets.Enemies.HighwayCars.json");
        var models = JsonSerializer.Deserialize<Manifest>(stream).Models;
        if (!models.Select(model => model.Name).SequenceEqual(Enum.GetNames<HighwayCarModel>()))
            throw new InvalidDataException("Unexpected X1 highway car models.");
        return models;
    }

    internal static void AddSequence(SpriteSheet sheet, Art model)
    {
        var sequence = sheet.AddFrameSquence(model.Name);
        foreach (var cell in model.Frames)
        {
            var frame = sequence.AddFrame(cell.Origin[0], cell.Origin[1], cell.Left, cell.Top, cell.Width, cell.Height);
            X1SpritePieces.Prepare(sheet, frame, cell.Pieces);
        }
    }

    [Precache]
    internal static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet(SheetName, true, true);
        foreach (var model in Models)
        {
            string name = "HighwayCar" + model.Name;
            var colors = model.Palette.Select(c => new Color(c[0], c[1], c[2], c[3])).ToArray();
            colors[0] = Color.Transparent;
            sheet.CurrentPalette = Engine.PrecachePalette(name, colors);
            sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(
                typeof(HighwayCar).Assembly, $"Enemies.{name}.png");
            try
            {
                AddSequence(sheet, model);
            }
            finally
            {
                sheet.ReleaseCurrentTexture();
            }
        }
        Engine.PrecacheEntityAssets<X1BossSmoke>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = SheetName;
        SetAnimationNames("Standard", "Compact", "Damaged");
    }

    public override void Spawn()
    {
        // The camera allocates before the next small-effect update. The
        // previous owner's speed stays visible until that first dispatch.
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return;
        NativeSlot = slot;
        Engine.RetainX1SmallEffectPosition(this, slot);
        base.Spawn();
    }

    protected override void OnSpawn()
    {
        InitialAnimationName = Models[(int)Model].Name;
        PaletteName = "HighwayCar" + InitialAnimationName;
        base.OnSpawn();
        Priority = DrawBehindPlayer ? 0 : -1;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = Animating = false;
        animationStep = 0;
        Remaining = 2;
        Velocity = (FixedSingle.FromSubpixels(-SpeedSubpixels), 0);
    }

    protected override void OnPostSpawn()
    {
        var position = Origin;
        base.OnPostSpawn();
        Origin = position;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $82:F554 (rev 1.1) only admits traffic ahead of the player.
        if (FrameCounter == 0 && Engine.Player is { } player && player.Origin.X.Floor() >= Origin.X.Floor())
        {
            RetireForProximity();
            return;
        }

        if (Model == HighwayCarModel.Damaged && Engine.Player?.X1EightTickBoundary == true)
            X1BossSmoke.EmitExhaust(Origin, NativeSlot);
        PlaceWithoutCollision(Origin + Velocity);
        if (Engine.Camera is { } camera)
        {
            var view = Engine.WorldCameraLeftTop;
            int x = Origin.X.Floor() - view.X.Floor();
            int y = Origin.Y.Floor() - view.Y.Floor();
            if (x < -96 || x >= camera.Width.Floor() + 96 || y < -80 || y >= camera.Height.Floor() + 80)
            {
                RetireForProximity();
                return;
            }
        }

        // $AF:BEDC..BEFD. Damaged vehicles oscillate through 0,1,2,1.
        if (--Remaining == 0)
        {
            Remaining = 2;
            animationStep = (animationStep + 1) % (Model == HighwayCarModel.Damaged ? 4 : 2);
        }
        CurrentAnimation.CurrentFrame = Image;
        Animating = false;
    }

    protected override void DoPhysics() { }
}
