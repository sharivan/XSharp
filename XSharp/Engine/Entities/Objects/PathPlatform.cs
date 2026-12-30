using System;
using System.Globalization;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using Sequence = XSharp.Engine.X1AirportPrograms.Sequence;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Each point owns one platform. Shared target names activate an entire route group.</summary>
[Entity("point_path_platform")]
public sealed class PathPlatformPoint : LogicalEntity
{
    [Property] public string Route { get; set; } = "0,-1,64;0,1,64";
    [Property] public int StartSegment { get; set; }
    [Property] public int InitialFrames { get; set; }
    [Property] public int DeckOffset { get; set; } = -5;
    [Property] public int DeckHalfHeight { get; set; } = 5;

    private EntityReference<PathPlatform> platform;

    [Precache]
    internal static void Precache() => Engine.CallPrecacheAction<PathPlatform>();

    [Input]
    public void StartPath()
    {
        if (!Enabled || platform?.Target is { MarkedToRemove: false } current && current.Parent == this)
            return;
        var route = PathPlatform.ParseRoute(Route, StartSegment, InitialFrames);
        platform = Engine.Entities.Create<PathPlatform>(new { Origin, Parent = this, Route, StartSegment, InitialFrames, DeckOffset, DeckHalfHeight });
        if (platform?.Target is { } child)
        {
            child.Steps = route;
            child.Spawn();
        }
    }

    [Input]
    public void StopPath()
    {
        if (platform?.Target is { MarkedToRemove: false } current && current.Parent == this)
            current.Kill();
        platform = null;
    }

    protected override void OnDeath()
    {
        StopPath();
        base.OnDeath();
    }
}

public sealed class PathPlatform : Sprite
{
    private const string Sheet = "PathPlatform";
    private const int DeckPivot = 5;
    public string Route { get; set; }
    public int StartSegment { get; set; }
    public int InitialFrames { get; set; }
    public int DeckOffset { get; set; }
    public int DeckHalfHeight { get; set; } = 5;
    private int segment, remaining, elapsed;
    private Sequence sequence;
    private bool Airport => SpriteSheetName is X1AirportPrograms.CircuitSheet or X1AirportPrograms.LiftSheet;
    [XSharp.Serialization.NotSerializable]
    internal (Vector Velocity, int Frames, int? EndX)[] Steps;

    [Precache]
    internal static void Precache()
    {
        HoverPlatform.PrecacheDeck();
        if (Engine.AssetExistsForPrecache(X1AirportPrograms.Resource))
        {
            Engine.PrecacheX1Airport(0x5B);
            Engine.PrecacheX1Airport(0x5C);
        }
        var sheet = Engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Objects.Storm Eagle Platform 1.png");
        var sequence = sheet.AddFrameSquence("Moving");
        sequence.OriginOffset = (20, DeckPivot);
        for (int i = 0; i < 7; i++)
            sequence.AddFrame(0, 0, i * 50, 16, 40, 29, 2, i == 0);
        sheet.ReleaseCurrentTexture();
    }

    // Each segment specifies X and Y pixels per frame followed by a duration or x-coordinate.
    internal static (Vector, int, int?)[] ParseRoute(string route, int start, int initial)
    {
        string[] parts = route.Split(';');
        if ((uint)start >= parts.Length || initial < 0)
            throw new ArgumentException("Invalid platform start phase.");
        var result = new (Vector, int, int?)[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            var values = parts[i].Split(',');
            if (values.Length != 3)
                throw new ArgumentException("Expected dx,dy,frames or dx,dy,xN for each platform segment.");
            const NumberStyles format = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            var velocity = new Vector(double.Parse(values[0], format, CultureInfo.InvariantCulture),
                                      double.Parse(values[1], format, CultureInfo.InvariantCulture));
            if (values[2].StartsWith('x'))
            {
                if (velocity.X == 0 || i == start && initial != 0)
                    throw new ArgumentException("An X boundary requires horizontal motion and no initial duration.");
                result[i] = (velocity, 0, int.Parse(values[2].AsSpan(1), CultureInfo.InvariantCulture));
            }
            else
            {
                if (!int.TryParse(values[2], NumberStyles.None, CultureInfo.InvariantCulture, out int ticks) || ticks < 1)
                    throw new ArgumentException("Platform duration must be positive.");
                result[i] = (velocity, ticks, null);
            }
        }
        return result;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Sheet;
        MirrorAnimationFromDirection = false;
        KillOnOffscreen = false;
    }

    protected override void OnCreated()
    {
        base.OnCreated();
        // The package encodes the original deck shapes. The elevated
        // circuit deck uses $5B in both $0E and $14. The low $0F lift
        // shares $5C with $10. Preserve other authored platforms.
        if (Engine.CurrentGame != Content.OriginalGame.X1) return;
        // $83:F28C selects $9C through key $93, like the tower hover
        // platform. The $13 controller keeps its own route and contacts.
        if (Engine.CurrentStage == 9 && DeckOffset == 0 && DeckHalfHeight == 11)
        {
            SpriteSheetName = HoverPlatform.Sheet;
            return;
        }
        if (Engine.AirportPrograms == null || DeckHalfHeight != 5)
            return;
        SpriteSheetName = DeckOffset switch
        {
            -13 => X1AirportPrograms.CircuitSheet,
            -5 => X1AirportPrograms.LiftSheet,
            _ => Sheet
        };
    }

    protected override Box GetHitbox() => (Vector.NULL_VECTOR, (-24, DeckOffset - DeckHalfHeight), (24, DeckOffset + DeckHalfHeight));
    public override FixedSingle GetGravity() => 0;

    protected override void OnSpawn()
    {
        InitialAnimationName = Airport ? "Original" : "Moving";
        base.OnSpawn();
        CheckCollisionWithWorld = false;
        CollisionData = CollisionData.SOLID;
        Steps ??= ParseRoute(Route, StartSegment, InitialFrames);
        segment = StartSegment;
        remaining = InitialFrames > 0 ? InitialFrames : Steps[segment].Frames;
        if (Airport)
        {
            Animating = false;
            elapsed = 0;
            SelectPose(Steps[segment].Velocity);
        }
        else if (SpriteSheetName == Sheet && CurrentAnimation != null)
            CurrentAnimation.Offset = (0, DeckOffset - DeckHalfHeight + DeckPivot);
    }

    private void SelectPose(Vector motion)
    {
        var desired = SpriteSheetName == X1AirportPrograms.CircuitSheet ? Sequence.Circuit :
            motion.Y < 0 ? Sequence.Ascend : motion.Y > 0 ? Sequence.Descend : Sequence.Wait;
        if (sequence != desired)
        {
            sequence = desired;
            elapsed = 0;
        }
        if (CurrentAnimation != null)
            SetCurrentAnimationByName("Original", Engine.AirportPrograms.Frame(sequence, elapsed).Pose);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        Steps ??= ParseRoute(Route, StartSegment, InitialFrames);
        Velocity = Steps[segment].Velocity;
        if (Airport)
        {
            SelectPose(Velocity);
            elapsed++;
        }
        // Compare the integer position after this tick, without snapping away its fraction.
        bool finished;
        if (Steps[segment].EndX is int limit)
        {
            int next = (Origin.X + Velocity.X).Floor();
            finished = Velocity.X > 0 ? next >= limit : next <= limit;
        }
        else
            finished = --remaining == 0;
        if (finished)
        {
            segment = (segment + 1) % Steps.Length;
            remaining = Steps[segment].Frames;
        }
    }
}
