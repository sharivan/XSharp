using System;
using System.Globalization;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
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

    private EntityReference<PathPlatform> platform;

    [Precache]
    internal static void Precache() => Engine.CallPrecacheAction<PathPlatform>();

    [Input]
    public void StartPath()
    {
        if (!Enabled || platform?.Target is { MarkedToRemove: false } current && current.Parent == this)
            return;
        var route = PathPlatform.ParseRoute(Route, StartSegment, InitialFrames);
        platform = Engine.Entities.Create<PathPlatform>(new { Origin, Parent = this, Route, StartSegment, InitialFrames, DeckOffset });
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
    public string Route { get; set; }
    public int StartSegment { get; set; }
    public int InitialFrames { get; set; }
    public int DeckOffset { get; set; }
    private int segment, remaining;
    [XSharp.Serialization.NotSerializable]
    internal (Vector Velocity, int Frames)[] Steps;

    [Precache]
    internal static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Objects.Storm Eagle Platform 1.png");
        var sequence = sheet.AddFrameSquence("Moving");
        sequence.OriginOffset = (20, 5);
        for (int i = 0; i < 7; i++)
            sequence.AddFrame(0, 0, i * 50, 16, 40, 29, 2, i == 0);
        sheet.ReleaseCurrentTexture();
    }

    // Each segment specifies X and Y pixels per frame followed by its duration.
    internal static (Vector, int)[] ParseRoute(string route, int start, int initial)
    {
        string[] parts = route.Split(';');
        if ((uint)start >= parts.Length || initial < 0)
            throw new ArgumentException("Invalid platform start phase.");
        var result = new (Vector, int)[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            var values = parts[i].Split(',');
            if (values.Length != 3 || !int.TryParse(values[2], NumberStyles.None, CultureInfo.InvariantCulture, out int ticks) || ticks < 1)
                throw new ArgumentException("Expected dx,dy,frames for each platform segment.");
            result[i] = (new Vector(int.Parse(values[0], CultureInfo.InvariantCulture),
                                    int.Parse(values[1], CultureInfo.InvariantCulture)), ticks);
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

    protected override Box GetHitbox() => (Vector.NULL_VECTOR, (-24, DeckOffset - 5), (24, DeckOffset + 5));
    public override FixedSingle GetGravity() => 0;

    protected override void OnSpawn()
    {
        InitialAnimationName = "Moving";
        base.OnSpawn();
        CheckCollisionWithWorld = false;
        CollisionData = CollisionData.SOLID;
        Steps ??= ParseRoute(Route, StartSegment, InitialFrames);
        segment = StartSegment;
        remaining = InitialFrames > 0 ? InitialFrames : Steps[segment].Frames;
        if (CurrentAnimation != null)
            CurrentAnimation.Offset = (0, DeckOffset);
    }

    protected override void OnThink()
    {
        base.OnThink();
        Steps ??= ParseRoute(Route, StartSegment, InitialFrames);
        Velocity = Steps[segment].Velocity;
        if (--remaining == 0)
        {
            segment = (segment + 1) % Steps.Length;
            remaining = Steps[segment].Frames;
        }
    }
}
