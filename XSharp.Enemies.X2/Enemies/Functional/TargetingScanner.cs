using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum ScannerPhase
{
    Approach, Initialize, Assemble, Sample, Pursue, Extend, Pause, Escape,
    Acquire, Center, Brighten, Hold, Dim, Release, Depart
}

/// <summary>$03:C1D8 and the $03:C70B introduction. Escaping increases
/// the next search radius. Only a completed player scan changes $1F59.</summary>
internal sealed partial class TargetingScanner : X2RoomEnemy, IX2ScannerCapture
{
    internal const string SheetName = "X2.TargetingScanner";
    protected override string Sheet => SheetName;
    private const string SoundContext = "Song-13";
    private static readonly int[] Stations = [4240, 4560, 4912];
    private static readonly int[] Gates = [4184, 4496, 4856];
    private static readonly int[] Exits = [4464, 4864, 5344];
    private static readonly int[] EscapeTimes = [8, 16, 18];
    internal ScannerPhase Phase { get; private set; }
    internal int Station { get; private set; }
    internal int SearchLevel { get; private set; }
    internal bool Acknowledged { get; private set; }
    private int HoldBlinkStart => 20 + 4 * SearchLevel;
    private int timer, poseTick, offsetX, offsetY;
    private Vector target;
    private EntityReference<RaiderKiller>? owner;

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/TargetingScanner.bin";
        if (Engine.AssetExistsForPrecache(path))
            Engine.PrecacheObjectBank(path, [SheetName], 46, 20, 0, maxHeight: 80);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, SoundContext);
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<ScannerPiece>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (subtype >= Stations.Length) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var actor = engine.Entities.Create<TargetingScanner>(new { Origin = origin }).Target;
        actor.Station = subtype;
        actor.offsetX = origin.X.Floor() - Stations[subtype];
        actor.offsetY = origin.Y.Floor() - 1608;
        actor.Place();
        return actor;
    }

    internal static EntityReference<TargetingScanner>? Introduce(RaiderKiller parent)
    {
        if (!Dispatcher.HasFreeEnemySlot || !Engine.Entities.TryCreate<TargetingScanner>(out var result)) return null;
        var child = result.Target;
        child.owner = Engine.Entities.GetReferenceTo(parent);
        child.Origin = parent.PixelOrigin;
        child.SearchLevel = 2;
        child.ReserveLinked();
        child.Spawn();
        return result;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        MirrorAnimationFromDirection = false;
        Phase = owner is null ? ScannerPhase.Approach : ScannerPhase.Initialize;
        timer = poseTick = 0;
        Acknowledged = ReleasePieces = false;
        assembly = outstanding = 0;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        var player = Engine.Player;
        bool intro = owner is not null;
        if (intro && !Acknowledged && owner.Target is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        if (!intro && Phase != ScannerPhase.Depart && player is not { Alive: true, Dying: false })
        {
            if (Phase >= ScannerPhase.Acquire) Kill();
            return;
        }
        switch (Phase)
        {
            case ScannerPhase.Approach:
                if (player.Origin.X.Floor() >= Gates[Station] + offsetX) Phase = ScannerPhase.Initialize;
                return;
            case ScannerPhase.Initialize:
                if (!intro)
                {
                    Origin += (Stations[Station] + offsetX - Origin.X.Floor(), 1608 + offsetY - Origin.Y.Floor());
                    if (Station == 0) Dispatcher.CompletedScans = 0;
                }
                timer = 72;
                Phase = ScannerPhase.Assemble;
                return;
            case ScannerPhase.Assemble:
                Assemble();
                if (--timer == 0)
                {
                    Phase = intro ? ScannerPhase.Acquire : ScannerPhase.Sample;
                    poseTick = 0;
                }
                break;
            case ScannerPhase.Sample:
            case ScannerPhase.Pursue:
            case ScannerPhase.Extend:
            case ScannerPhase.Pause:
            case ScannerPhase.Escape:
                Search(player);
                break;
            case ScannerPhase.Acquire:
                if (!intro && !player.TryCapture(this))
                {
                    Phase = ScannerPhase.Sample;
                    break;
                }
                Phase = ScannerPhase.Center;
                break;
            case ScannerPhase.Center:
                if (!intro)
                {
                    if (player.CaptureOwner != this)
                    {
                        Phase = ScannerPhase.Sample;
                        break;
                    }
                    Vector delta = player.PixelOrigin - PixelOrigin;
                    if (delta != Vector.NULL_VECTOR)
                    {
                        Origin += (System.Math.Sign(delta.X.Floor()), System.Math.Sign(delta.Y.Floor()));
                        break;
                    }
                }
                timer = 16;
                Phase = ScannerPhase.Brighten;
                break;
            case ScannerPhase.Brighten:
                if (--timer == 0)
                {
                    timer = 60;
                    Phase = ScannerPhase.Hold;
                }
                break;
            case ScannerPhase.Hold:
                // $03:C51C and $03:C762 consume the same $2F:DA41 marker
                // on entry to pose 10. $03:C602 requests $75 once per edge.
                timer--;
                if (60 - timer - HoldBlinkStart is 9 or 27)
                    PlayNativeSound(0x75, "Targeting Scanner lock", SoundContext);
                if (timer == 0)
                {
                    if (!intro && player.CaptureOwner == this && Dispatcher.CompletedScans < 3)
                        Dispatcher.CompletedScans++;
                    timer = 16;
                    Phase = ScannerPhase.Dim;
                }
                break;
            case ScannerPhase.Dim:
                if (--timer == 0)
                {
                    if (!intro) player.ReleaseCapture(this);
                    timer = 18;
                    Phase = ScannerPhase.Release;
                }
                break;
            case ScannerPhase.Release:
                if (--timer == 0)
                {
                    Acknowledged = intro;
                    Depart();
                }
                break;
            case ScannerPhase.Depart:
                if (timer == 64)
                {
                    if (!intro) Handoff();
                    RequestPieces(7, 0, true);
                }
                else if (outstanding == 4) ReleasePieces = true;
                if (--timer == 0)
                {
                    Kill();
                    return;
                }
                break;
        }
        Present();
    }

    private void Search(Player player)
    {
        if (Phase == ScannerPhase.Sample)
        {
            target = player.PixelOrigin;
            Phase = ScannerPhase.Pursue;
        }
        else if (Phase == ScannerPhase.Escape)
        {
            if (--timer == 0)
            {
                SearchLevel = System.Math.Min(2, SearchLevel + 1);
                Depart();
            }
        }
        else
        {
            poseTick++;
            if (Phase == ScannerPhase.Pause)
            {
                if (--timer == 0) Phase = ScannerPhase.Sample;
            }
            else
            {
                Velocity = X2AimedVelocity.Velocity(X2AimedVelocity.Angle(PixelOrigin, target));
                Origin += Velocity;
                var delta = PixelOrigin - target;
                if (Phase == ScannerPhase.Pursue && System.Math.Abs(delta.X.Floor()) < 24 && System.Math.Abs(delta.Y.Floor()) < 24)
                {
                    timer = 5;
                    Phase = ScannerPhase.Extend;
                }
                else if (Phase == ScannerPhase.Extend && --timer == 0)
                {
                    timer = 15;
                    Phase = ScannerPhase.Pause;
                }
            }
            if (player.Origin.X.Floor() >= Exits[Station] + offsetX)
            {
                timer = EscapeTimes[SearchLevel];
                Phase = ScannerPhase.Escape;
            }
        }

        // $03:C315 tests contact even if the previous action chose escape.
        int radius = 11 + SearchLevel * 8;
        if (player.CanBeCapturedBy(this) &&
            System.Math.Abs(player.Origin.X.Floor() - Origin.X.Floor()) <= radius + 6 &&
            System.Math.Abs(player.Origin.Y.Floor() + (player.Dashing ? 5 : -1) - Origin.Y.Floor()) <=
                radius + (player.Dashing ? 8 : 14))
            Phase = ScannerPhase.Acquire;
    }

    private void Depart()
    {
        timer = 64;
        Phase = ScannerPhase.Depart;
    }

    private void Handoff()
    {
        if (Station == 2 || !Dispatcher.HasFreeEnemySlot ||
            !Engine.Entities.TryCreate<TargetingScanner>(out var result)) return;
        var next = result.Target;
        next.Station = Station + 1;
        next.SearchLevel = SearchLevel;
        next.offsetX = offsetX;
        next.offsetY = offsetY;
        next.Origin = (Stations[next.Station] + offsetX, 1608 + offsetY);
        next.ReserveLinked();
        next.Spawn();
    }

    private void Present()
    {
        // $2F:DA41. The three search levels cycle the same four-step cadence.
        int level = SearchLevel;
        if (Phase == ScannerPhase.Assemble && !ReleasePieces)
        {
            ShowPose(11);
            int mask = timer >= 48 ? 7 : timer >= 24 ? 3 : 1;
            Visible &= (Dispatcher.CurrentLogicCounter & mask) != 0;
            return;
        }
        if (Phase == ScannerPhase.Depart && (timer > 32 ? (Dispatcher.CurrentLogicCounter & 3) == 0 :
            (Dispatcher.CurrentLogicCounter & 3) != 0))
        {
            Visible = false;
            return;
        }
        if (Phase == ScannerPhase.Hold)
        {
            int tick = 60 - timer;
            if (tick >= HoldBlinkStart)
            {
                ShowPose(((tick - HoldBlinkStart) / 9 & 1) == 0 ? 9 : 10);
                return;
            }
            if (tick >= 16) level = System.Math.Abs(level - 1 - (tick - 16) / 4);
        }
        if (Phase == ScannerPhase.Release) level = System.Math.Max(0, (timer - 1) / 6);
        ShowPose(3 * level + ((poseTick >> 3 & 3) switch { 0 => 2, 2 => 1, _ => 0 }));
    }

    protected override void OnDeath()
    {
        if (Engine.Player?.CaptureOwner == this) Engine.Player.ReleaseCapture(this);
        base.OnDeath();
    }
}
