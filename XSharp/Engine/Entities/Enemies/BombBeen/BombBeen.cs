using XSharp.Engine.Graphics;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.BombBeen;

public enum BombBeenState
{
    FLYING = 0,
    DROPPING_BOMBS = 1,
    POST_DROPPING_BOMBS = 2
}

public class BombBeen : Enemy, IFSMEntity<BombBeenState>
{
    public override byte? OriginalObjectPalette => Engine is { CurrentGame: XSharp.Engine.Content.OriginalGame.X1, CurrentLevel: 0 }
        ? PaletteName == "flashingPalette" ? (byte)0 : (byte)6
        : null;

    #region StaticFields
    public static readonly Color[] PALETTE =
    [
        Color.Transparent, // 0
        Color.FromBgra(0xFF28D0F8), // 1
        Color.FromBgra(0xFF1058D0), // 2
        Color.FromBgra(0xFFF8B840), // 3
        Color.FromBgra(0xFFD85820), // 4
        Color.FromBgra(0xFF883020), // 5           
        Color.FromBgra(0xFFF888A8), // 6
        Color.FromBgra(0xFFE82820), // 7
        Color.FromBgra(0xFF705858), // 8
        Color.FromBgra(0xFF282828), // 9
        Color.FromBgra(0xFFF0F0F0), // A
        Color.FromBgra(0xFFF0E080), // B
        Color.FromBgra(0xFFF8B830), // C
        Color.FromBgra(0xFFE87818), // D
        Color.FromBgra(0xFFD83000), // E
        Color.FromBgra(0xFF988888)  // F
    ];

    public static readonly FixedSingle SPEED = 320 / 256.0;
    public static readonly FixedSingle FIRST_BOMB_SPEED_X = 128 / 256.0;
    public static readonly FixedSingle SECOND_BOMB_SPEED_X = 384 / 256.0;
    public static readonly FixedSingle THIRD_BOMB_SPEED_X = 768 / 256.0;
    public static readonly FixedSingle BOMB_DROP_OFFSET = 10;
    public const int HEALTH = 2;
    public const int BOMB_HEALTH = 1;
    public static readonly FixedSingle CONTACT_DAMAGE = 2;
    public static readonly FixedSingle BOMB_EXPLOSION_DAMAGE = 1;
    public static readonly Box HITBOX = ((0, 0), (-7, -11), (7, 11));
    public static readonly Box BOMB_HITBOX = ((0, 2), (-5, -6), (5, 6));
    public static readonly Box BOMB_COLLISION_BOX = ((0, 2), (-4, -4), (4, 4));
    public const int ATTACK_INTERVAL = 90;
    public const int BOMB_FRAMES_TO_EXPLODE = 80;
    public const int BOMB_PLANT_FRAMES = 32;
    public const int BOMB_ABOUT_TO_EXPLODE_FRAMES = 48;
    internal const string BlastSheet = "XSharp.Enemies.X1.SkyClawBlast";
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        var palette = Engine.PrecachePalette("bombBeenPalette", PALETTE);
        var spriteSheet = Engine.CreateSpriteSheet("BombBeen", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.Bomb Been.png");
        spriteSheet.CurrentPalette = palette;

        AddCarrierFrames(spriteSheet);

        var sequence = spriteSheet.AddFrameSquence("BombDropped");
        sequence.OriginOffset = -BOMB_HITBOX.Origin - BOMB_HITBOX.Mins;
        sequence.Hitbox = BOMB_HITBOX;
        sequence.AddFrame(0, 0, 433, 0, 10, 12, 1);

        sequence = spriteSheet.AddFrameSquence("BombPlanted");
        sequence.OriginOffset = -BOMB_HITBOX.Origin - BOMB_HITBOX.Mins;
        sequence.Hitbox = BOMB_HITBOX;
        sequence.AddFrame(0, 0, 431, 18, 14, 10, 8);
        sequence.AddFrame(0, 0, 431, 35, 14, 10, 8);
        sequence.AddFrame(0, 0, 431, 18, 14, 10, 8);
        sequence.AddFrame(0, 0, 431, 35, 14, 10, 8); // total of 32 frames

        sequence = spriteSheet.AddFrameSquence("BombIdle");
        sequence.OriginOffset = -BOMB_HITBOX.Origin - BOMB_HITBOX.Mins;
        sequence.Hitbox = BOMB_HITBOX;
        sequence.AddFrame(2, 0, 431, 18, 14, 10, 1, true);

        sequence = spriteSheet.AddFrameSquence("BombAboutToExplode");
        sequence.OriginOffset = -BOMB_HITBOX.Origin - BOMB_HITBOX.Mins;
        sequence.Hitbox = BOMB_HITBOX;
        sequence.AddFrame(2, 0, 431, 18, 14, 10, 4);
        sequence.AddFrame(2, 0, 431, 35, 14, 10, 4);
        sequence.AddFrame(2, 0, 431, 18, 14, 10, 4);
        sequence.AddFrame(2, 0, 431, 35, 14, 10, 4);
        sequence.AddFrame(2, 0, 431, 18, 14, 10, 2);
        sequence.AddFrame(2, 0, 431, 35, 14, 10, 2);
        sequence.AddFrame(2, 0, 431, 18, 14, 10, 2);
        sequence.AddFrame(2, 0, 431, 35, 14, 10, 2);
        sequence.AddFrame(2, 0, 431, 18, 14, 10, 2);
        sequence.AddFrame(2, 0, 431, 35, 14, 10, 2);
        sequence.AddFrame(2, 0, 431, 18, 14, 10, 2);
        sequence.AddFrame(2, 0, 431, 35, 14, 10, 2);
        sequence.AddFrame(2, 0, 431, 18, 14, 10, 1, true);
        sequence.AddFrame(2, 0, 431, 35, 14, 10, 1);

        spriteSheet.ReleaseCurrentTexture();

        // X1 uses assembly $25 for both this child and Sky Claw's blast.
        // Reuse its prepared frame pivots without requiring the optional X1 module.
        if (Engine.Content.Modules.Contains("XSharp.Enemies.X1") &&
            System.Type.GetType(BlastSheet + ", XSharp.Enemies.X1") is { } blast)
        {
            Engine.PrecacheEntityAssets(blast);
            AddBlastFrames(spriteSheet, Engine.GetSpriteSheetByName(BlastSheet));
        }
    }

    // $8E:A924 reuses the same outer wing tile ($23) as $8E:A7F2 and
    // $8E:A885. The old sheet stops two columns early on the open bay.
    // Restore the two missing rows from pose 5 on the temporary source.
    private static void RestoreWingTip(ITexture source, int fromX, int toX, int top)
    {
        if (source == null || source.Width < toX + 2 || source.Height < top + 2)
            return;

        var data = source.LockRectangle();
        try
        {
            for (int y = top; y < top + 2; ++y)
            {
                var row = data.DataPointer + y * data.Pitch;
                Marshal.WriteInt64(row, toX * sizeof(int), Marshal.ReadInt64(row, fromX * sizeof(int)));
            }
        }
        finally { source.UnlockRectangle(); }
    }

    internal static void AddCarrierFrames(SpriteSheet sheet)
    {
        RestoreWingTip(sheet.CurrentTexture, 183, 329, 23);
        SpriteSheet.FrameSequence Sequence(string name)
        {
            var result = sheet.AddFrameSquence(name);
            result.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
            result.Hitbox = HITBOX;
            return result;
        }

        var sequence = Sequence("Flying");
        sequence.AddFrame(4, 17, 110, 3, 25, 40, 1, true);
        sequence.AddFrame(8, 14, 55, 4, 36, 38, 1);
        sequence.AddFrame(7, 13, 5, 5, 35, 36, 1);
        var dropping = Sequence("DroppingBombs");
        for (int i = 0; i < 9; i++)
            dropping.Add(sequence[i % 3]);
        sequence = dropping;
        sequence.AddFrame(4, 17, 255, 2, 25, 41, 1);
        sequence.AddFrame(8, 14, 200, 3, 36, 39, 1);
        sequence.AddFrame(7, 13, 150, 4, 35, 37, 1);
        var closing = Sequence("PostDroppingBombs");
        for (int i = 0; i < 9; i++)
        {
            var frame = sequence[9 + i % 3];
            closing.Add(frame);
            if (i >= 3)
                sequence.Add(frame);
        }
        sequence.AddFrame(4, 17, 400, 2, 25, 42, 1, true);
        sequence.AddFrame(8, 14, 345, 3, 36, 40, 1);
        sequence.AddFrame(7, 13, 296, 4, 35, 38, 1);
        for (int i = 0; i < 9; ++i)
            PrepareParts(sheet, sequence[i / 3 * 9 + i % 3], i);
    }

    // Assembly $24 at $8D:8BBB. The normal path draws one composed pose.
    // At the last column, $80:D76A rejects a whole part by its anchor.
    // Some part rectangles overlap. Crop the flattened sheet at the
    // seams so a rejected wing cannot leak through the head behind it.
    private static void PrepareParts(SpriteSheet sheet, SpriteSheet.Frame pose, int image)
    {
        var parts = new List<X1SpritePieces.Part>();
        var src = pose.SourceBox;
        void Part(int x, int y, int size, int left, int top, int right, int bottom)
        {
            var crop = new Box(src.Origin,
                (System.Math.Max(left, src.Mins.X.Floor()), System.Math.Max(top, src.Mins.Y.Floor())),
                (System.Math.Min(right, src.Maxs.X.Floor()), System.Math.Min(bottom, src.Maxs.Y.Floor())));
            var part = sheet.AddFrame(crop, pose.Hitbox);
            part.SourceBox = crop;
            parts.Add(new(part, x, y, size));
        }

        void Full(int x, int y, int size) => Part(x, y, size, x, y, x + size, y + size);

        switch (image % 3)
        {
            case 0:
                Full(9, -32, 8);
                Full(1, -24, 8);
                Full(9, -24, 8);
                Full(1, -16, 8);
                Full(-9, -19, 8);
                Full(-9, -27, 8);
                Full(-11, -24, 8);
                Full(5, -8, 8);
                Part(-11, -16, 16, -11, -16, -2, -13);
                Part(-11, -16, 16, -11, -13, 5, 0);
                break;
            case 1:
                Full(-9, -16, 8);
                Full(-9, -24, 8);
                Full(-17, -14, 8);
                Full(-17, -22, 8);
                Full(17, -9, 8);
                Full(9, -9, 8);
                Full(9, -25, 16);
                Full(1, -17, 8);
                Part(-11, -23, 8, -8, -23, -5, -15);
                Full(5, -7, 8);
                Part(-11, -15, 16, -8, -15, 5, -10);
                Part(-11, -15, 16, -9, -10, 5, -9);
                Part(-11, -15, 16, -11, -9, 5, 1);
                break;
            case 2:
                Full(18, -9, 8);
                Full(10, -9, 8);
                Part(2, -9, 8, 2, -9, 10, -8);
                Part(2, -9, 8, 6, -8, 10, -6);
                Part(-17, -8, 8, -17, -8, -9, -7);
                Part(-17, -8, 8, -17, -7, -11, 0);
                Full(-11, -24, 8);
                Part(5, -8, 8, 5, -8, 9, -6);
                Part(5, -8, 8, 5, -6, 10, 0);
                Full(-11, -16, 16);
                break;
        }

        int offset = image % 3 == 1 ? 1 : 0;
        if (image < 3)
            Full(-7, offset, 16);
        else
        {
            Full(-7, offset, 8);
            Full(1, offset, 8);
            Full(-7, offset + 8, 8);
            Full(1, offset + 8, 8);
        }
        pose.X1Pieces = new X1SpritePieces(parts.ToArray());
    }

    internal static void AddBlastFrames(SpriteSheet sheet, SpriteSheet source)
    {
        var frames = source.GetFrameSequence("Original");
        var sequence = sheet.AddFrameSquence("BombBlast");
        for (int i = 0; i < frames.Count; i++)
            sequence.Add(frames[i]);
    }
    #endregion

    public BombBeenState State
    {
        get => GetState<BombBeenState>();
        set => SetState(value);
    }

    public BombBeen()
    {
    }

    public byte OriginalPhase { get; private set; }
    public byte OriginalImage { get; private set; }
    public int OriginalRemaining { get; private set; }
    public int OriginalSalvo { get; private set; }
    public int OriginalHistory { get; private set; }
    public bool OriginalAimLeft { get; private set; }

    protected override void OnCreate()
    {
        base.OnCreate();

        DefaultDirection = Direction.LEFT;

        PaletteName = "bombBeenPalette";
        SpriteSheetName = "BombBeen";

        SetAnimationNames("Flying", "DroppingBombs", "PostDroppingBombs");

        SetupStateArray<BombBeenState>();
        RegisterState(BombBeenState.FLYING, OnFlying, "Flying");
        RegisterState(BombBeenState.DROPPING_BOMBS, OnDroppingBombs, "DroppingBombs");
        RegisterState(BombBeenState.POST_DROPPING_BOMBS, OnPostDroppingBombs, "PostDroppingBombs");
    }

    private void OnFlying(EntityState state, long frameCounter)
    {
        if (OwnsWeaponCollisionPass)
            return;
        Velocity = SPEED * Direction.GetHorizontalUnitaryVector();

        if (frameCounter > 0 && frameCounter % ATTACK_INTERVAL == 0)
            State = BombBeenState.DROPPING_BOMBS;
    }

    private void OnDroppingBombs(EntityState stte, long frameCounter)
    {
        if (OwnsWeaponCollisionPass)
            return;
        Velocity = Vector.NULL_VECTOR;

        var player = Engine.Player;
        int signal = player != null ? (Origin.X - player.Origin.X > 0 ? -1 : 1) : Direction.GetHorizontalSignal();

        if (frameCounter == 24)
            DropBomb(FIRST_BOMB_SPEED_X * signal);
        else if (frameCounter == 48)
            DropBomb(SECOND_BOMB_SPEED_X * signal);
        else if (frameCounter == 96)
        {
            DropBomb(THIRD_BOMB_SPEED_X * signal);
            State = BombBeenState.POST_DROPPING_BOMBS;
        }
    }

    private void OnPostDroppingBombs(EntityState stte, long frameCounter)
    {
        if (OwnsWeaponCollisionPass)
            return;
        Velocity = Vector.NULL_VECTOR;

        if (frameCounter >= 15)
            State = BombBeenState.FLYING;
    }

    // $82:9F8D. Setup establishes the flight velocity without advancing X.
    private void InitializeCarrier()
    {
        if (Engine.Player != null)
            Direction = Origin.X.Floor() < Engine.Player.Origin.X.Floor() ? Direction.RIGHT : Direction.LEFT;
        OriginalPhase = 2;
        OriginalRemaining = ATTACK_INTERVAL;
        OriginalHistory = OriginalImage = 0;
        OriginalSalvo = 0;
        OriginalAimLeft = false;
        Velocity = SPEED * Direction.GetHorizontalUnitaryVector();
        Animating = false;
    }

    // $84:AC35 uses mask 3 for this carrier. It forces the first attack,
    // then alternates after two consecutive identical decisions.
    private bool ChooseAttack()
    {
        bool attack = OriginalHistory == 0 || (Engine.RNG.NextValue() & 3) == 0;
        bool repeat = attack == (OriginalHistory >= 128);
        int count = repeat ? (OriginalHistory & 127) + 1 : 1;
        if (count == 3)
        {
            attack = !attack;
            count = 1;
        }
        OriginalHistory = (attack ? 128 : 0) | count;
        return attack;
    }

    // $AF:B650/5B/66. Each bay position cycles through three single-tick
    // images. Selecting a different script starts it at its first image.
    private void TickWings()
    {
        if (OriginalImage % 3 == 2)
            OriginalImage -= 2;
        else
            ++OriginalImage;
    }

    private void AdvanceCarrier()
    {
        if (FrameCounter == 1)
            InitializeCarrier();
        else
            AdvanceCarrierPhase();

        int frame = OriginalImage switch { < 3 => OriginalImage, < 6 => OriginalImage + 6, _ => OriginalImage + 12 };
        string name = State == BombBeenState.FLYING ? "Flying" : "DroppingBombs";
        if (CurrentAnimationName != name)
            SetCurrentAnimationByName(name, frame);
        else
            CurrentAnimation.CurrentFrame = frame;
        Animating = false;
    }

    private void AdvanceCarrierPhase()
    {
        switch (OriginalPhase)
        {
            case 2:
                PlaceWithoutCollision(Origin + Velocity);
                TickWings();
                if (--OriginalRemaining == 0)
                {
                    OriginalRemaining = ATTACK_INTERVAL;
                    if (ChooseAttack())
                    {
                        State = BombBeenState.DROPPING_BOMBS;
                        OriginalPhase = 4;
                        OriginalRemaining = 8;
                    }
                }

                // $82:A0BC. The Intro gap and the later highway use different
                // flight corridors. A carrier outside its corridor flies up.
                int x = Origin.X.Floor();
                if (Engine.CurrentLevel == 0 ? x <= 0x0F80 || x > 0x12E0 : x <= 0 || x > 0x05A0)
                {
                    OriginalPhase = 10;
                    OriginalRemaining = OriginalImage = 0;
                    Velocity = new Vector(0, -1);
                    State = BombBeenState.FLYING;
                }
                break;

            case 4:
                // $82:A00E. X velocity stays stored during the entire salvo.
                TickWings();
                if (--OriginalRemaining == 0)
                {
                    if (OriginalImage < 6)
                    {
                        OriginalImage = OriginalImage < 3 ? (byte)3 : (byte)6;
                        OriginalRemaining = 8;
                    }
                    else
                    {
                        OriginalPhase = 6;
                        OriginalSalvo = 0;
                        OriginalRemaining = 1;
                        OriginalAimLeft = Engine.Player != null && Engine.Player.Origin.X.Floor() < Origin.X.Floor();
                    }
                }
                break;

            case 6:
                // $82:A040. Aim is latched before the first shot. Failed
                // allocation at $82:A048 jumps straight to closure at $A084.
                if (--OriginalRemaining == 0)
                {
                    var speed = OriginalSalvo switch { 0 => FIRST_BOMB_SPEED_X, 1 => SECOND_BOMB_SPEED_X, _ => THIRD_BOMB_SPEED_X };
                    if (DropBomb(OriginalAimLeft ? -speed : speed) && OriginalSalvo < 2)
                    {
                        OriginalRemaining = OriginalSalvo == 0 ? 24 : 48;
                        ++OriginalSalvo;
                    }
                    else
                    {
                        State = BombBeenState.POST_DROPPING_BOMBS;
                        OriginalPhase = 8;
                        OriginalRemaining = 8;
                    }
                }
                TickWings();
                break;

            case 8:
                // $82:A091 advances even on the script-selection tick.
                if (--OriginalRemaining == 0)
                {
                    if (OriginalImage >= 6)
                    {
                        OriginalImage = 3;
                        OriginalRemaining = 8;
                    }
                    else
                    {
                        State = BombBeenState.FLYING;
                        OriginalPhase = 2;
                        OriginalImage = 0;
                        OriginalRemaining = ATTACK_INTERVAL;
                    }
                }
                TickWings();
                break;

            case 10:
                PlaceWithoutCollision(Origin + Velocity);
                TickWings();
                break;
        }
    }

    private bool DropBomb(FixedSingle speed)
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8) : null;
        if (pool is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        BombBeenBomb bomb = Engine.Entities.Create<BombBeenBomb>(new { Velocity = (speed, 0) });
        // OnPostSpawn reapplies init parameters. Keep the resolved position
        // outside that dictionary so neither coordinate is rounded twice.
        bomb.Origin = (Origin.X.Floor(), Origin.Y.Floor() + BOMB_DROP_OFFSET);

        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(bomb, out var slot))
                throw new System.InvalidOperationException("Bomb Been projectile allocation changed.");
            // X1 $82:A05B..A068 replaces the two integer coordinates only.
            // The next owner of this child slot inherits the fractions too.
            bomb.Origin = slot.ApplyFractions(bomb.Origin);
            bomb.InheritChildVelocity(pool);
        }
        bomb.Spawn();
        return true;
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => !OwnsWeaponCollisionPass;

    protected override void DoPhysics()
    {
        if (!OwnsWeaponCollisionPass && (!SpawnOnCameraColumn || FrameCounter > 1))
            base.DoPhysics();
    }

    protected override void OnFrame()
    {
        base.OnFrame();
        if (!OwnsWeaponCollisionPass || !Alive || MarkedToRemove || Engine.Paused || !Engine.EntityPhysicsEnabled(this))
            return;
        // $82:9F52 checks retirement before hits. $84:9B43 reads the last
        // submission flag before $82:80B4 updates the current one.
        bool submitted = FrameCounter > 1 && Visible;
        AdvanceCarrier();
        if (KillOnOffscreen && FrameCounter >= MinimumIntervalToKillOnOffScreen && !IsInLiveArea(VectorKind.ORIGIN))
        {
            RetireForProximity();
            return;
        }
        if (submitted)
            CheckOriginalWeapons();
        if (Alive && !MarkedToRemove)
            Visible = InX1Viewport();
    }

    protected override Box GetHitbox()
    {
        return HITBOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Health = HEALTH;
        ContactDamage = CONTACT_DAMAGE;

        State = BombBeenState.FLYING;
    }

    // X1 Rev 1 $82:9F79 calls the explosion at $84:A4B5 and jumps
    // directly to $82:8387 without invoking the item dispenser.
    protected override void DropItems() { }

    protected override bool UseX1StandardBusterDamage => true;
}
