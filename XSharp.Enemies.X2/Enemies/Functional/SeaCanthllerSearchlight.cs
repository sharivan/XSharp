using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

[Serializable]
internal sealed class SeaCanthllerSearchlightControl
{
    private static readonly (int Left, int Right, int Top, int Bottom)[] Exclusions =
    [
        (768, 1152, 1216, 1344), (2112, 2240, 1152, 1664), (2688, 2944, 1152, 1280)
    ];

    internal readonly record struct Update(byte Sound = 0, bool Hit = false, byte? Command = null);
    internal byte Phase
    {
        get; private set;
    }
    internal int Heading
    {
        get; private set;
    }
    internal int Turn
    {
        get; private set;
    }
    internal int Reversals
    {
        get; private set;
    }
    internal bool Visible
    {
        get; private set;
    }
    internal bool Narrow
    {
        get; private set;
    }
    internal int DrawHeading
    {
        get; private set;
    }

    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal byte ColorSample { get; private set; }

    internal Update Advance(Vector origin, Vector player, Vector camera, Vector placementOffset, byte tick,
        bool inhibited, bool playerAlive, bool playerHurt, Func<ushort> draw)
    {
        int x = player.X.Floor(), y = player.Y.Floor();
        int dx = x - placementOffset.X.Floor(), dy = y - placementOffset.Y.Floor();
        bool outsideExclusions = !Exclusions.Any(box => dx >= box.Left && dx < box.Right && dy >= box.Top && dy < box.Bottom);
        bool inRange = System.Math.Abs(x - origin.X.Floor()) < 1024 && System.Math.Abs(y - origin.Y.Floor()) < 1024;
        if (Phase == 0)
        {
            ResetSweep();
            Visible = false;
            return default;
        }
        if (Phase == 6)
        {
            if (outsideExclusions && inRange)
                Phase = 0;
            return default;
        }
        if (!outsideExclusions || inhibited || (Phase == 2 ? !inRange : !playerAlive))
        {
            Phase = 6;
            Visible = false;
            return default;
        }

        Heading = (Heading + Turn) & 255;
        if (Turn >= 0 ? Heading >= 224 : Heading < 32)
        {
            Turn = -Turn;
            Reversals++;
        }
        DrawHeading = Heading;
        Visible = true;
        Narrow = Phase == 4;

        // $03:924F-$03:9252 gates the wide cue and aim together after preparing the beam.
        if (!Narrow)
        {
            int screenX = origin.X.Floor() - camera.X.Floor(), screenY = origin.Y.Floor() - camera.Y.Floor();
            if (screenX is <= 0 or > 256 || screenY is <= 0 or > 224)
                return default;
        }

        // The native aim sample is three pixels above the drawing origin.
        int aim = X2Cx4Geometry.Heading(origin.X.Floor() + 23 - x, y - origin.Y.Floor() - 21) & 511;
        if (Narrow)
        {
            ColorSample = unchecked((byte)draw()); // $03:9301, once per active narrow update.
            bool hit = !playerHurt && WithinAim(aim, 4);
            byte sound = (tick & 7) == 0 ? (byte) 0x2D : (byte) 0;
            if (Reversals < 2)
                return new(sound, hit);
            ResetSweep();
            return new(sound, hit, Command: 0);
        }

        byte sweepSound = (tick & 127) == 0 ? (byte) 0x73 : (byte) 0;
        if (!WithinAim(aim, 16))
            return new(sweepSound);

        Phase = 4;
        Heading = x >= origin.X.Floor() ? 32 : 224;
        Turn = x >= origin.X.Floor() ? 2 : -2;
        Reversals = 0;
        return new(sweepSound, Command: 0x40);
    }

    private bool WithinAim(int aim, int halfWidth)
    {
        return aim > Heading - halfWidth && aim <= Heading + halfWidth;
    }

    private void ResetSweep()
    {
        Phase = 2;
        Heading = 224;
        Turn = -1;
        Reversals = 0;
    }
}

/// <summary>Owns the searchlight state independently of the saved body and part layouts.</summary>
internal sealed class SeaCanthllerSearchlight : Sprite, IX2SearchlightWindow
{
    private static readonly byte[] Colors = LoadColors();
    private readonly SeaCanthllerSearchlightControl control = new();
    [XSharp.Serialization.NamedSnapshotOnly] private Vector? submittedCamera;
    [XSharp.Serialization.NamedSnapshotOnly] private byte submittedClock;

    private static byte[] LoadColors()
    {
        using var stream = typeof(SeaCanthllerSearchlight).Assembly
            .GetManifestResourceStream("Objects/X2/SeaCanthllerLight.bin");
        if (stream == null) return [];
        if (stream.Length != 512) throw new InvalidDataException("Unexpected Sea Canthller color table length.");
        var colors = new byte[512];
        stream.ReadExactly(colors);
        return colors;
    }

    // $03:9298 writes yellow on acquisition. Standalone content without the
    // optional palette retains that color throughout the narrow sweep.
    private ushort FixedColor => control.Phase != 4 ? (ushort)0 :
        !control.Narrow || Colors.Length == 0 ? (ushort)0x03FF :
        BinaryPrimitives.ReadUInt16LittleEndian(Colors.AsSpan(2 * control.ColorSample));

    public X2SearchlightWindow SubmittedWindow
    {
        get
        {
            var scroll = submittedCamera ?? Engine.Camera.LeftTop;
            return new(scroll.X.Floor(), scroll.Y.Floor(), Origin.X.Floor(), Origin.Y.Floor(),
                control.DrawHeading, control.Narrow, (submittedClock & 1) == 0, FixedColor);
        }
    }

    internal byte SweepPhase => control.Phase;
    internal EntityReference<SeaCanthllerPart> Part { get; set; } = null!;

    protected override int GetSpawnPriority(IReadOnlyList<Sprite> sprites)
    {
        // On hosts without window composition, the hull covers the source
        // of both beams. Keep the other actors in their original order.
        var part = Part?.Target;
        var body = part?.Body?.Target;
        if (body != null)
            for (int i = 0; i < sprites.Count; i++)
                if (sprites[i] == body || sprites[i] is SeaCanthllerPart piece && piece.Body?.Target == body)
                    return i;
        return base.GetSpawnPriority(sprites);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Part?.Target is { Layer: >= 0 } part && Layer != part.Layer)
        {
            Layer = part.Layer;
            Priority = GetSpawnPriority(Engine.GetSprites(Layer));
        }
        Visible = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
    }

    internal void Advance(SeaCanthllerPart part, SeaCanthllerEncounter encounter)
    {
        if (Engine.Player is not { } player || Engine.Camera is not { } camera)
            return;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        submittedCamera = camera.LeftTop;
        submittedClock = dispatcher.CurrentLogicCounter;
        var update = control.Advance(part.PixelOrigin, player.Origin, submittedCamera.Value,
            encounter.Route.PlacementOffset, submittedClock, encounter.Route.SearchlightInhibited ||
            encounter.Route.Attack >= 0x80, player.Alive && player.Health > 0, player.Invincible || player.TakingDamage, Engine.RNG.NextValue);
        Origin = part.PixelOrigin + (23, 24);
        Visible = control.Visible;
        if (update.Sound != 0)
            Engine.PlayNativeSound(OriginalGame.X2, update.Sound, update.Sound == 0x73
                ? "Sea Canthller searchlight sweep" : "Sea Canthller searchlight capture", typeof(SeaCanthllerSearchlight).FullName, "Song-15");
        if (update.Hit && !player.NoClip)
            part.Hurt(player, 1);
        if (update.Command is { } command)
            encounter.Route.Attack = command;
    }

    internal void Stop()
    {
        Visible = false;
        Kill();
    }

    protected override void OnThink()
    {
        if (Part.Target is not { Alive: true, MarkedToRemove: false })
            Stop();
    }

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override void DoPhysics()
    {
    }

    public override void Render(IRenderTarget target)
    {
        var camera = Engine.Camera;
        if (camera == null || Engine.ComposesSearchlight(this))
            return;
        // Hosts without a water target retain the shaded-span fallback.
        // The narrow beam still uses the submitted rows and color sample.
        int left = camera.Left.Floor(), top = camera.Top.Floor();
        var window = SubmittedWindow;
        Span<byte> pages = stackalloc byte[2 * Cx4Window.PageSize];
        window.Generate(pages);
        var beam = window.LaserColor(Color.Black);
        var dim = new Color(0, 0, 0, 150);
        int start = Consts.SCREEN_WIDTH, end = Consts.SCREEN_WIDTH, first = 0;
        for (int row = 0; row <= Consts.SCREEN_HEIGHT; row++)
        {
            int nextStart = pages[row], nextEnd = pages[row + Cx4Window.PageSize] + 1;
            if (nextStart >= nextEnd)
                nextStart = nextEnd = Consts.SCREEN_WIDTH;
            if (row < Consts.SCREEN_HEIGHT && nextStart == start && nextEnd == end)
                continue;
            if (row > first)
            {
                if (window.Narrow && start < end)
                    for (int y = first; y < row; y++)
                        Engine.DrawLine(new Vector(left + start, top + y), new Vector(left + end, top + y), 1, beam);
                if (start > 0)
                    Engine.FillRectangle(new Box(left, top + first, start, row - first), dim);
                if (end < Consts.SCREEN_WIDTH)
                    Engine.FillRectangle(new Box(left + end, top + first, Consts.SCREEN_WIDTH - end, row - first), dim);
            }
            (start, end, first) = (nextStart, nextEnd, row);
        }
    }
}
