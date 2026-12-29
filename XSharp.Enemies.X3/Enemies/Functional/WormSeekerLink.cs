using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$39:952D. Each segment owns an enemy slot and its own trail cursor.</summary>
public sealed class WormSeekerLink : WormSeekerPart
{
    internal EntityReference<WormSeeker> Head { get; set; }
    internal int Ordinal { get; set; }
    internal int Reader { get; private set; }
    private int band;
    private bool attemptedNext;

    protected override ReadOnlySpan<byte> Responses => X3EnemyDamageData.Receiver22;
    protected override byte? OriginalObjectQueue => 6;
    public override bool InitializeInCurrentUpdate => true;
    protected override Box GetHitbox() => new(-12, -11, 24, 22);

    [Precache]
    internal static void Precache() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Reader = 0;
        band = 14;
        attemptedNext = false;
        Direction = Direction.LEFT;
        Show(Ordinal == 1 ? 6 : 11);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Head?.Target is not { Alive: true, MarkedToRemove: false } head)
        {
            Kill();
            return;
        }

        if (head.Action == WormSeeker.Phase.Defeat)
        {
            // $39:954C waits 40 dispatches. The 60 frozen visits only
            // advance the owner. Each surviving link rolls independently.
            int visit = head.DefeatVisit;
            if (visit >= 100)
                EmitX3DestructionBurst(0, 0, 16, 16, 31);
            if (visit >= X3RoomDefeat.Schedule.HideVisit || visit < 0)
                Kill();
            else
                SubmitBody(damaging: false);
            return;
        }

        if (Reader == WormSeeker.Entries) Reader = 0;
        Origin = head.ReadTrail(Reader++) + (Origin - PixelOrigin);
        if (Reader == 13 && !attemptedNext && Ordinal < 5)
        {
            attemptedNext = true;
            head.SpawnLink(Ordinal + 1);
        }

        int x = PixelOrigin.X.Floor() & 255;
        int y = PixelOrigin.Y.Floor() & 255;
        if (x >> 4 == 8 && y == 96)
            Direction = head.Turn == 12 ? Direction.RIGHT : Direction.LEFT;
        if (x >> 4 != band)
        {
            band = x >> 4;
            if (x is 47 or 224) Direction = Direction.Oposite();
            Show(WormSeeker.LinkImage(Ordinal, band));
        }
        SubmitBody(damaging: true);
    }
}
