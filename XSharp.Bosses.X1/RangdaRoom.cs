using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Enemies.Bosses.RangdaBangda;
using XSharp.Graphics;
using Vector4 = XSharp.Math.Geometry.Vector4;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

public sealed class RangdaRoom : RangdaBangda
{
    internal enum Stage { AwaitCamera, Reveal, Fill, Release, Choose, Watching, Closing, Nose, Opening, Pause, Explosions, Flash, Fade, End }
    internal Stage Phase { get; private set; }
    private EntityReference<RangdaPart> right, left, nose;
    private EntityReference<RangdaWall> west, east;
    private int ticks, rounds;
    private bool ownsSlot;
    internal float RevealShade => (ticks + 7) / 8 * 0.25f;

    public override bool ControlsDoorIntroduction => true;
    public override OriginalGame SoundGame => OriginalGame.X1;
    internal int RoomLeft => Origin.X.Floor() - 224;
    internal int RoomTop => Origin.Y.Floor() - 128;
    internal Vector At(int x, int y) => (RoomLeft + x, RoomTop + y);

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<RangdaPart>();
        Engine.PrecacheEntityAssets<RangdaShot>();
        Engine.PrecacheEntityAssets<RangdaWall>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        var sheet = Engine.CreateSpriteSheet("Rangda", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(RangdaRoom).Assembly, "Rangda.png");
        for (int i = 0; i < 7; i++)
            sheet.AddFrameSquence(RangdaPart.Poses[i]).AddFrame(951 + 27 * i, 235, 24, 24, 1, true);
        sheet.AddFrameSquence("Rest").AddFrame(959, 264, 40, 32, 1, true);
        sheet.AddFrameSquence("Flex").AddFrame(1002, 264, 38, 32, 1, true);
        sheet.AddFrameSquence("Turn").AddFrame(1043, 264, 34, 32, 1, true);
        sheet.AddFrameSquence("Attack").AddFrame(1080, 264, 32, 32, 1, true);
        // Pose $1C is the edge on both sides. The adjacent strip in the
        // atlas is the filler behind it. The east actor flips the edge.
        sheet.AddFrameSquence("West").AddFrame(929, 229, 16, 176, 1, true);
        sheet.AddFrameSquence("East").AddFrame(929, 229, 16, 176, 1, true);
        var shot = sheet.AddFrameSquence("Shot");
        shot.AddFrame(956, 301, 6, 8, 3, true);
        shot.AddFrame(965, 301, 8, 8, 3);
        sheet.ReleaseCurrentTexture();
    }

    private static void Reveal(Palette palette, int step)
    {
        if (palette == null || palette.Capacity < 64) return;
        Span<Color> colors = stackalloc Color[16];
        for (int i = 0; i < colors.Length; i++)
        {
            int v = RangdaPattern.Colors[step * 16 + i];
            colors[i] = new Color((byte)((v & 31) << 3), (byte)((v >> 5 & 31) << 3),
                (byte)((v >> 10 & 31) << 3), i == 0 ? (byte)0 : (byte)255);
        }
        palette.SetColors(48, colors);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        HealthHUD.Visible = false;
        Phase = Stage.AwaitCamera;
        ownsSlot = false;
        ticks = rounds = 0;
        Engine.Player.InputLocked = true;
        if (Consts.ENABLE_OST) Engine.PlaySigmaBossIntroOST();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    private static bool Active(RangdaPart part) => part is { Alive: true, MarkedToRemove: false } && part.Health > 0;

    // Without native addresses, a change of queue or map plane must retain
    // the controller's admission order. Native actors use the shared slot sort.
    internal int? SubmissionIndex(Sprite piece)
    {
        if (piece == right?.Target) return 0;
        if (piece == left?.Target) return 1;
        if (piece == nose?.Target) return 2;
        if (piece == east?.Target) return 3;
        if (piece == west?.Target) return 4;
        return null;
    }

    // $88:ACDD allocates the right eye, left eye and nose in that order.
    private bool Admit()
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);
        if (!ownsSlot && !(ownsSlot = pool.TryReserveUntilDeath(this, out _))) return false;
        return Add(ref right, 184, 83, false) && Add(ref left, 72, 83, false) && Add(ref nose, 128, 136, true);

        bool Add(ref EntityReference<RangdaPart> reference, int x, int y, bool isNose)
        {
            if (reference?.Target != null) return true;
            if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<RangdaPart>(out reference)) return false;
            var part = reference.Target;
            if (!pool.TryAdmitX1Actor(part, At(x, y)))
                throw new InvalidOperationException("Lost Rangda part slot.");
            part.Attach(this, isNose);
            return true;
        }
    }

    protected override void OnHealthFilled() => Phase = Stage.Release;

    protected override void OnThink()
    {
        Stage before = Phase;
        base.OnThink();
        if (Exploding || before == Stage.Fill) return;
        var player = Engine.Player;
        if (Phase is >= Stage.Choose and <= Stage.Opening)
        {
            int total = Remaining(left?.Target) + Remaining(right?.Target) + Remaining(nose?.Target);
            InitializeHealth(total);
            if (total == 0)
            {
                // $88:AA71 removes the spikes and gives X 40 updates before locking input.
                for (int i = 0; i < 6; i++) Replace(80 + 16 * i, 208, 4);
                ticks = 40;
                Phase = Stage.Pause;
                return;
            }
        }

        switch (Phase)
        {
            case Stage.AwaitCamera:
                if (player.Origin.X >= RoomLeft && Engine.Camera.LeftTop == At(0, 0) && Admit())
                {
                    Phase = Stage.Reveal;
                    ticks = 32;
                }
                break;
            case Stage.Reveal:
                if ((--ticks & 7) == 0) Reveal(Engine.ForegroundPalette, 3 - ticks / 8);
                if (ticks == 0)
                {
                    Phase = Stage.Fill;
                    StartHealthFilling();
                    // The shared fill ticks immediately. Allow the final even tick
                    // and release on the following update ($88:AA46).
                    ticks = 2;
                }
                break;
            case Stage.Release:
                if (--ticks == 0)
                {
                    OnStartBattle();
                    Phase = Stage.Choose;
                }
                break;
            case Stage.Choose:
                if (rounds == 0) rounds = RangdaPattern.Rounds(Engine.RNG.NextValue());
                if (!Active(left?.Target) && !Active(right?.Target)) { BeginNose(); break; }
                bool solo = !Active(left?.Target) || !Active(right?.Target);
                int random = Engine.RNG.NextValue();
                bool chooseRight = solo ? Active(right?.Target) : (Engine.RNG.NextValue() & 1) != 0;
                var eye = chooseRight ? right.Target : left.Target;
                eye.Begin(RangdaPattern.Attack(random, chooseRight, solo), 2 + (Engine.RNG.NextValue() & 3));
                Phase = Stage.Watching;
                break;
            case Stage.Watching:
                if (Busy(left?.Target) || Busy(right?.Target)) break;
                if (--rounds == 0) BeginNose();
                else Phase = Stage.Choose;
                break;
            case Stage.Closing:
            case Stage.Opening:
                if (!MoveWalls(Phase == Stage.Closing)) break;
                if (Phase == Stage.Opening) Phase = Stage.Choose;
                else LaunchNose();
                break;
            case Stage.Nose:
                if (Busy(nose?.Target)) break;
                // $88:ABD1 bypasses the opening command on a retired nose.
                // Only a live return to the socket can restore the walls.
                if (!Active(nose?.Target)) Phase = Stage.Choose;
                else if (!Active(left?.Target) && !Active(right?.Target)) LaunchNose();
                else Phase = Stage.Opening;
                break;
            case Stage.Pause:
                if (--ticks != 0) break;
                player.InputLocked = player.Invincible = true;
                player.StopMoving();
                Engine.StopBossBattleOST();
                Engine.PlayBossExplosionLoop();
                Phase = Stage.Explosions;
                ticks = 255;
                break;
            case Stage.Explosions:
                if ((ticks & 3) == 0)
                    Engine.SpawnX1ImpactExplosion(At(64 + (Engine.RNG.NextValue() & 127), 64 + (Engine.RNG.NextValue() & 127)));
                if (--ticks == 0) { ticks = 192; Phase = Stage.Flash; }
                break;
            case Stage.Flash:
                if (ticks == 176) Engine.PlayBossExplosionEnd();
                Fade(System.Math.Min(31, (193 - ticks) / 2 + 1));
                if (--ticks == 0) { ticks = 62; Phase = Stage.Fade; }
                break;
            case Stage.Fade:
                Fade(--ticks / 2);
                if (ticks != 0) break;
                Phase = Stage.End;
                NotifyDefeated();
                KillOnNextFrame();
                break;
        }

        static int Remaining(RangdaPart part) => Active(part) ? part.Health.Floor() : 0;
        static bool Busy(RangdaPart part) => Active(part) && part.Busy;
    }

    private static void Fade(int amount)
    {
        float level = amount / 31f;
        foreach (var control in new[] { Engine.World.ForegroundLayout.FadingControl, Engine.World.BackgroundLayout.FadingControl })
        {
            control.FadingColor = Color.White;
            control.FadingLevel = new Vector4(level, level, level, 0);
        }
    }

    private void BeginNose() => Phase = Active(nose?.Target) ? Stage.Closing : Stage.Choose;
    private void LaunchNose()
    {
        nose.Target.BeginBounce();
        Phase = Stage.Nose;
    }

    private bool MoveWalls(bool closing)
    {
        if (west is null && east is null)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);
            if (pool.Pool.FreeCount < 2 || Engine.Entities.Count + 2 > Consts.MAX_ENTITIES) return false;
            east = RangdaWall.Start(this, pool, true, closing);
            west = RangdaWall.Start(this, pool, false, closing);
            return false;
        }

        if (west?.Target is { Alive: true } or { Spawning: true } || east?.Target is { Alive: true } or { Spawning: true }) return false;
        west = east = null;
        return true;
    }

    internal void Replace(int x, int y, int map) =>
        Engine.World.ForegroundLayout.SetMapLocal(At(x, y), Engine.ResolveLevelMap("ForegroundTilemap", map));

    protected override void OnDeath()
    {
        left?.Target?.Kill();
        right?.Target?.Kill();
        nose?.Target?.Kill();
        west?.Target?.Kill();
        east?.Target?.Kill();
        left = right = nose = null;
        west = east = null;
        base.OnDeath();
    }
}
