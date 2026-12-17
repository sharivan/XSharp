using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies;

/// <summary>The airborne Sine Faller used by X1 object event 0x10, subtype zero.</summary>
public class SineFaller : Enemy
{
    public const int HEALTH = 1;
    public const int MAX_ACTIVE_INSTANCES = 2;
    public static readonly FixedSingle CONTACT_DAMAGE = 2;
    public static readonly Box HITBOX = ((0, -2), (-11, -11), (11, 11));

    private static readonly Color[] PALETTE =
    [
        Color.Transparent,
        Color.FromBgra(0xFF181818), Color.FromBgra(0xFF2038B0),
        Color.FromBgra(0xFF4070D0), Color.FromBgra(0xFF50B068),
        Color.FromBgra(0xFF5830B0), Color.FromBgra(0xFF70F080),
        Color.FromBgra(0xFF80C0F8), Color.FromBgra(0xFF888888),
        Color.FromBgra(0xFF9048C8), Color.FromBgra(0xFFC098E0),
        Color.FromBgra(0xFFC0C0C0), Color.FromBgra(0xFFD05810),
        Color.FromBgra(0xFFF09020), Color.FromBgra(0xFFF0F0F0),
        Color.FromBgra(0xFFF8C800)
    ];

    [Precache]
    internal static void Precache()
    {
        var palette = Engine.PrecachePalette("sineFallerPalette", PALETTE);
        var sheet = Engine.CreateSpriteSheet("SineFaller", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(SineFaller).Assembly, "Sprites.Enemies.X1.Sine Faller.png");
        sheet.CurrentPalette = palette;
        AddSequence(sheet, "Flying", 2);
        AddSequence(sheet, "Escaping", 1);
        sheet.ReleaseCurrentTexture();
    }

    private static void AddSequence(SpriteSheet sheet, string name, int duration)
    {
        var sequence = sheet.AddFrameSquence(name);
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(0, 0, 5, 2, 24, 28, duration, true);
        sequence.AddFrame(0, 0, 55, 2, 24, 28, duration);
        sequence.AddFrame(0, 0, 105, 2, 24, 28, duration);
        sequence.AddFrame(0, 0, 155, 2, 24, 28, duration);
        sequence.AddFrame(0, 0, 5, 2, 24, 28, duration);
    }

    internal Vector? EmitterOrigin { get; set; }

    private SineFallerMotion motion = new();

    public SineFallerState State => motion.State;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        PaletteName = "sineFallerPalette";
        SpriteSheetName = "SineFaller";
        SetAnimationNames("Flying", "Escaping");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        Health = HEALTH;
        ContactDamage = CONTACT_DAMAGE;
        motion.Reset(EmitterOrigin ?? Origin);
        Velocity = motion.Velocity;
        CurrentAnimationName = "Flying";
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        int active = 0;
        foreach (var entity in Engine.Entities)
            if (entity is SineFaller or XSharp.Enemies.X1.GroundSineFaller && entity.Alive && !entity.MarkedToRemove)
                active++;
        if (active > MAX_ACTIVE_INSTANCES)
            Kill();
    }

    protected override void OnThink()
    {
        base.OnThink();
        var player = Engine.Player;
        if (State == SineFallerState.ESCAPING && CurrentAnimationName != "Escaping")
            CurrentAnimationName = "Escaping";
        motion.Step(Origin, player?.Origin ?? Origin, Engine.Camera.Top);
        Velocity = motion.Displacement;
    }

    protected override void DoPhysics()
    {
        if (motion.MoveThisFrame)
            base.DoPhysics();
        Velocity = motion.Velocity;
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (victim is Player)
            motion.HurtPlayer();
    }

    protected override Box GetHitbox()
    {
        return HITBOX;
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }
}
