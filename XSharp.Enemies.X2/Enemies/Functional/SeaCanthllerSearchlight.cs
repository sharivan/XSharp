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
            draw(); // $03:9301 selects the native fixed-color entry each active update.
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
internal sealed class SeaCanthllerSearchlight : Sprite
{
    private readonly SeaCanthllerSearchlightControl control = new();
    internal EntityReference<SeaCanthllerPart> Part { get; set; } = null!;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Layer = 1;
        Visible = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
    }

    internal void Advance(SeaCanthllerPart part, SeaCanthllerEncounter encounter)
    {
        if (Engine.Player is not { } player || Engine.Camera is not { } camera)
            return;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        var update = control.Advance(part.PixelOrigin, player.Origin, (camera.Left, camera.Top),
            encounter.Route.PlacementOffset, dispatcher.CurrentLogicCounter, encounter.Route.SearchlightInhibited ||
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
        if (camera == null)
            return;
        int left = camera.Left.Floor(), top = camera.Top.Floor();
        int sourceX = Origin.X.Floor() - left, sourceY = Origin.Y.Floor() - top;
        int angle = control.DrawHeading - 128;
        int spread = control.Narrow ? 0 : 16;
        double slope1 = System.Math.Tan((angle - spread) * System.Math.PI / 256);
        double slope2 = System.Math.Tan((angle + spread) * System.Math.PI / 256);
        int edgeWidth = control.Narrow ? 2 : 1;
        var dim = new Color(0, 0, 0, 150);
        int start = Consts.SCREEN_WIDTH, end = Consts.SCREEN_WIDTH, first = 0;
        for (int row = 0; row <= Consts.SCREEN_HEIGHT; row++)
        {
            int distance = row - sourceY;
            int nextStart = distance < 0 ? Consts.SCREEN_WIDTH
                : System.Math.Clamp(sourceX + (int) System.Math.Floor(distance * slope1), 0, Consts.SCREEN_WIDTH);
            int nextEnd = distance < 0 ? Consts.SCREEN_WIDTH
                : System.Math.Clamp(sourceX + (int) System.Math.Floor(distance * slope2) + edgeWidth, nextStart, Consts.SCREEN_WIDTH);
            if (row < Consts.SCREEN_HEIGHT && nextStart == start && nextEnd == end)
                continue;
            if (row > first)
            {
                if (start > 0)
                    Engine.FillRectangle(new Box(left, top + first, start, row - first), dim);
                if (end < Consts.SCREEN_WIDTH)
                    Engine.FillRectangle(new Box(left + end, top + first, Consts.SCREEN_WIDTH - end, row - first), dim);
            }
            (start, end, first) = (nextStart, nextEnd, row);
        }
    }
}
