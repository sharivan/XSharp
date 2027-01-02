using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Regular actor $21. The body is foreground terrain. The antenna,
/// eye and mouth are independent actors with different update lanes.</summary>
public sealed partial class X1Anglerge : Enemy, IForegroundScanlineSource, IMovieActorState
{
    public const string Sheet = "X1 Anglerge";
    private static readonly Box Body = new(7, -16, 92, 50);
    private EntityReference<X1AnglergePart> eye, antenna, mouth;
    private int rise;
    private byte timer, previous, repeats, weakDelay, damageRow, hitTime;
    private Box savedBounds;
    private Vector savedOrigin;
    private Vector[] savedExtensions;
    private bool cameraLocked;
    private readonly int[] bodyTiles = new int[27];

    public ushort Subtype { get; set; }
    public byte Phase { get; private set; }
    public byte Action { get; private set; }
    public byte Step { get; private set; }
    public int RiseOffset => System.Math.Max(0, rise >> 8);
    public bool HasAntenna { get; private set; }
    public int LeftSlope { get; private set; }
    public bool StrongFlow { get; private set; }
    public bool StartFlow { get; private set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;

    object IMovieActorState.DescribeMovieActor() => new
    {
        Subtype, Phase, Action, Step, timer, rise, previous, repeats, weakDelay, damageRow, hitTime,
        cameraLocked, HasAntenna, LeftSlope, rightSlope, scanBottom, detection, scanReserved, StrongFlow, StartFlow
    };

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        X1AnglergePrograms.Prepare();
        X1OceanArt.PrepareNative(Engine, Sheet, 0x33);
        Engine.PrecacheEntityAssets<X1AnglergePart>();
        Engine.PrecacheEntityAssets<X1AnglergeBubble>();
        Engine.PrecacheEntityAssets<X1AnglergeSand>();
        Engine.PrecacheEntityAssets<X1AnglergeMissile>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        X1Anglerge body = engine.Entities.Create<X1Anglerge>(new { Origin = origin, Subtype = subtype });
        body.Place();
        return body;
    }

    protected override Box GetHitbox() => Body;
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override void OnSpawn()
    {
        // The terrain stays in its authored direction even when X enters from the left.
        SpawnFacedToPlayer = false;
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Respawnable = false;
        Health = 64;
        ContactDamage = 4;
        HitResponse = HitResponse.IGNORE;
        Phase = Action = Step = timer = repeats = hitTime = 0;
        damageRow = 7;
        previous = 255;
        weakDelay = 0x2C; // $82:AE29 stores $012C. $82:AF91 spends only its low byte.
        cameraLocked = StartFlow = StrongFlow = scanReserved = false;
        detection = 0;
        rise = 0;
        HasAntenna = true;
        eye = antenna = mouth = null;
    }

    private int Clock => Engine.Player?.X1LogicCounter ?? unchecked((byte) Engine.FrameCounter);

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.Player is not { } player)
            return;
        switch (Phase)
        {
            case 0:
                Enter();
                return;
            case 4:
                Defeat();
                return;
        }

        if (weakDelay != 0)
            weakDelay--;
        switch (Action)
        {
            case 0: Idle(player); break;
            case 2: Scan(player); break;
            case 4:
            case 6: Flow(player); break;
            case 8: Burst(); break;
        }

        CheckOriginalWeapons(true);
        if (hitTime != 0 && --hitTime == 0)
            damageRow = 1;
        if (Phase == 2 && player is { Alive: true, Dying: false, NoClip: false } &&
            player.Health > 0 && IntersectsHitboxes(player))
            Hurt(player, ContactDamage);
    }

    // $82:AE29..AF8E. The entrance flag selects a temporary foreground
    // scroll for an IRQ band. It does not lock the player's input.
    private void Enter()
    {
        int distance = Origin.X.Floor() - Engine.Camera.Left.Floor();
        switch (Action)
        {
            case 0:
                rise = (Subtype & 128) != 0 ? 80 * 256 : 0;
                eye = Part(0x1C, 50, 8);
                antenna = Part(0x0A, 14, -17);
                mouth = Part(0x1E, 0, 4);
                HasAntenna = antenna is not null;
                if (rise == 0)
                    StartCombat();
                else
                    Action = 2;
                break;
            case 2:
                if (distance >= 288)
                    Action = 6;
                else if (distance < 256)
                {
                    SaveCamera();
                    Action = 4;
                    Sound(0x30);
                }
                break;
            case 6:
                if (distance < 288)
                    Action = 2;
                break;
            case 4:
                Raise(eye?.Target);
                Raise(antenna?.Target);
                Raise(mouth?.Target);
                if ((Clock & 3) == 0)
                    EmitBubble(true);
                rise -= 264;
                if (rise < 0)
                {
                    if (eye?.Target is { } pupil)
                        pupil.Origin += (0, Origin.Y.Floor() + 8 - pupil.Origin.Y.Floor());
                    StartCombat();
                }
                break;
        }
    }

    private EntityReference<X1AnglergePart> Part(byte id, int x, int y) =>
        id == 0x0A
            ? X1OceanActors.Create<X1AnglergePart>(Engine, PixelOrigin + (x, y + RiseOffset),
                new { Body = this, PartId = id, NativeSlot = -1 }, X1OceanPool.Object)
            : X1OceanActors.CreateSmall<X1AnglergePart>(Engine, PixelOrigin + (x, y + RiseOffset),
                index => new { Body = this, PartId = id, NativeSlot = index });

    private static void Raise(X1AnglergePart part)
    {
        if (part == null) return;
        // $82:B759..B7A1 narrows X before the high-byte subtraction.
        // Only the lower 16 bits of the 24-bit position are changed.
        int low = (part.Origin.Y.Floor() & 255) * 256 + (part.Origin.Y.FracPart * 256).Floor();
        part.Origin += (0, FixedSingle.FromSubpixels(low < 264 ? 65536 - 264 : -264));
    }

    private void StartCombat()
    {
        Phase = 2;
        Action = 0;
        HitResponse = HitResponse.ACCEPT;
    }

    public bool TryCopyForegroundOffsets(int firstWorldRow, Span<short> offsets)
    {
        if (Phase != 0 || Action is not (2 or 4) || RiseOffset == 0)
            return false;
        // $86:CBEC..CBF7 supplies the same two edges for all three variants.
        int first = System.Math.Clamp(600 - firstWorldRow, 0, offsets.Length);
        int after = System.Math.Clamp(672 - firstWorldRow, 0, offsets.Length);
        if (first >= after)
            return false;
        offsets.Clear();
        offsets[first..after].Fill((short) -RiseOffset);
        return true;
    }

    private void SaveCamera()
    {
        cameraLocked = true;
        savedBounds = Engine.CameraConstraintsBox;
        savedOrigin = Engine.CameraConstraintsOrigin;
        savedExtensions = Engine.CameraConstraints.ToArray();
        var p = PixelOrigin;
        Engine.SetCameraConstraints(p, Array.Empty<Vector>(), new CameraConstraintRequest(
            p.X - 160, p.X - 144 + Engine.Camera.Width, p.Y - 208, p.Y - 128 + Engine.Camera.Height,
            CameraConstraintEdges.All));
    }

    private void ReleaseCamera()
    {
        if (!cameraLocked) return;
        cameraLocked = false;
        Engine.SetCameraConstraints(savedOrigin, savedExtensions, new CameraConstraintRequest(
            savedBounds.Left, savedBounds.Right, savedBounds.Top, savedBounds.Bottom, CameraConstraintEdges.All));
    }

    internal void LoseAntenna() => HasAntenna = false;

    private void Sound(byte command) =>
        Engine.PlayNativeSound(OriginalGame.X1, command, "Anglerge", GetType().FullName);

    private void Idle(Player player)
    {
        if (Step == 0)
        {
            Step = 1;
            timer = 20;
            return;
        }
        if (!InsideMargins(Origin) || --timer != 0)
            return;
        ReadOnlySpan<byte> choices = [2,4,4,8, 2,6,6,8, 2,6,8,4];
        int index = 4 * (Subtype & 3);
        if (player.Origin.X.Floor() <= Origin.X.Floor() - 64) index += 2;
        if ((Engine.RNG.NextValue() & 3) != 0) index++;
        Action = choices[index];
        Step = 0;
        if (Action == previous && ++repeats >= 2)
            Action = choices[index ^ 1];
        if (Action != previous || repeats >= 2)
            repeats = 0;
        if (Action == 2)
        {
            if (!HasAntenna || scanReserved)
                Action = choices[index ^ 1];
            else
                scanReserved = true;
        }
        if (detection != 0)
            Action = 6;
        previous = Action;
    }

    internal static bool InsideMargins(Vector origin)
    {
        var camera = Engine.Camera;
        int x = origin.X.Floor() - camera.Left.Floor(), y = origin.Y.Floor() - camera.Top.Floor();
        return x >= -64 && x < camera.Width + 64 && y >= -64 && y < camera.Height + 64;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0 || attacker is not INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } hit)
            return base.GetWeaponDamage(attacker, damage);
        return X1AnglergePrograms.Damage(damageRow, hit.NativeWeaponIndex);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Phase != 2 || !base.OnTakeDamage(attacker, ref damage))
            return false;
        if (damage > 0)
        {
            hitTime = 10;
            damageRow = 5;
        }
        return true;
    }

    protected override bool OnBreak()
    {
        if (Phase == 2)
        {
            Phase = 4;
            Step = 0;
            Health = 0;
            HitResponse = HitResponse.IGNORE;
        }
        return false;
    }

    private void Defeat()
    {
        if (Step == 0)
        {
            Step = 1;
            timer = 120;
            Sound(0x21);
            if (Action == 2) scanReserved = false;
            BodyMap(save: true, clear: false);
            return;
        }
        if (--timer == 0)
        {
            ReleaseCamera();
            BodyMap(save: false, clear: true);
            // $82:B800 updates the actor's integer words cumulatively.
            // Each request consumes its roll even when no slot remains.
            Origin += (14, -40);
            Engine.DropOriginalX1Item(Origin, 3);
            Origin += (32, -18);
            Engine.DropOriginalX1Item(Origin, 5);
            Origin += (20, 0);
            Engine.DropOriginalX1Item(Origin, 1);
            Kill();
            return;
        }
        BodyMap(save: false, clear: (Clock & 2) == 0);
        // $82:B3C5..B3E2 calls $84:A4C6 after updating the maps.
        // All three draws precede the small-effect allocation attempt.
        if ((Clock & 7) == 0)
        {
            byte cue = (byte)(0x93 + (Engine.RNG.NextValue() & 3));
            int x = PixelOrigin.X.Floor() + (Engine.RNG.NextValue() & 63);
            int y = PixelOrigin.Y.Floor() - 32 + (Engine.RNG.NextValue() & 63);
            Sound(cue);
            Engine.SpawnX1ImpactExplosion(new Vector(x, y));
        }
    }

    // $84:C548/$84:C566 are the same four runs. Selector five restores
    // the authored cells, selector zero clears them to the empty map.
    private void BodyMap(bool save, bool clear)
    {
        var grid = Engine.World.ForegroundLayout;
        var empty = Engine.ResolveLevelMap("ForegroundTilemap", 1);
        var origin = PixelOrigin - (0, 32) + Consts.WORLD_OFFSET;
        int index = 0;
        for (int row = 1; row <= 4; row++)
        {
            int columns = row is 1 or 4 ? 6 : 8;
            for (int x = row == 1 ? 1 : 0; x < columns; x++, index++)
            {
                var point = origin + (16 * x, 16 * row);
                if (save)
                    bodyTiles[index] = grid.GetMapFrom(point)?.ID ?? -1;
                else
                    grid.SetMapLocal(point, clear ? empty : bodyTiles[index] < 0 ? null : grid.GetMapByID(bodyTiles[index]));
            }
        }
    }

    protected override void OnDeath()
    {
        ReleaseCamera();
        base.OnDeath();
    }
}
