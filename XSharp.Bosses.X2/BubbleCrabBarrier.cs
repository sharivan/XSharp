using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;
using Contact = XSharp.Bosses.X2.BubbleCrabContact;
using Body = XSharp.Bosses.X2.BubbleCrabControl;

namespace XSharp.Bosses.X2;

/// <summary>Linked $1E/02 actor. The damage receiver and the screen effect have separate lifetimes.</summary>
public sealed class BubbleCrabBarrier : Enemy
{
    private EntityReference<BubbleCrab> owner;
    private BubbleCrabBarrierAnimation scroll = new();
    public BubbleCrab? Owner => owner?.Target;
    public override int ControllerPriority => 1;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public override bool OwnsWeaponCollisionPass => true;

    [Precache]
    internal static void Precache() { }

    internal static EntityReference<BubbleCrabBarrier>? Create(BubbleCrab body)
    {
        if (!Engine.Entities.TryCreate<BubbleCrabBarrier>(out var reference)) return null;
        var shield = reference.Target;
        shield.owner = Engine.Entities.GetReferenceTo(body);
        shield.Origin = body.Origin;
        shield.Spawn();
        return reference;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = BubbleCrabAtlas.Sheet;
        PaletteName = BubbleCrabAtlas.BarrierPalette(false);
        SetAnimationNames("Barrier");
        InitialAnimationName = "Barrier";
    }

    protected override int GetSpawnPriority(IReadOnlyList<Sprite> sprites) => 0;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        Animating = Visible = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
    }

    protected override Box GetHitbox() => Contact.Hitbox(true, false);
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DoPhysics() { }
    protected override bool OnBreak() => false;
    protected override void DropItems() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false } body || body.Control.State >= Body.Phase.Defeat)
        {
            Kill();
            return;
        }
        var state = body.Control;
        PlaceWithoutCollision(body.Origin.RoundToFloor());
        state.AdvanceBarrier(body);
        body.UpdateReceiver();
        scroll.Advance(state.Barrier, state.BarrierActive, state.BarrierEffect);
        if (Health != state.BarrierHealth) InitializeHealth(state.BarrierHealth);
        HitResponse = state.BarrierActive && Health > 0 ? HitResponse.ACCEPT : HitResponse.IGNORE;
        Visible = state.BarrierActive;
        PaletteName = BubbleCrabAtlas.BarrierPalette(state.Rematch);
    }

    internal Body.Hit? ReceiveWeapon()
    {
        var previous = Owner!.Control.BarrierHealth;
        HitResponse = HitResponse.ACCEPT;
        if (Health == previous) CheckOriginalWeapons();
        return Health == previous ? null : new Body.Hit((byte)Health.Floor(), false, 0);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (HitResponse != HitResponse.ACCEPT || Health <= 0) return false;
        if (Contact.Response(11, BubbleCrab.Column(attacker)) == Contact.Reflect)
        {
            if (attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        byte column = BubbleCrab.Column(attacker);
        return damage > 0 && column < Contact.ColumnCount ? Contact.Response(11, column) :
            base.GetWeaponDamage(attacker, damage);
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (!animation.Visible) return;
        if (Owner?.Control is { Barrier: Body.BarrierMode.Hidden, BarrierEffect: false })
        {
            base.RenderAnimation(target, animation);
            return;
        }
        var rows = SpriteSheet.GetFrameSequence("BarrierRows");
        var transform = Matrix.Scaling((float)Engine.DrawScale);
        for (int y = -56; y < 56; y++)
        {
            if (!scroll.Includes(y)) continue;
            int row = y + scroll.SourceY(y) + 28;
            if ((uint)row >= 56) continue;
            var position = Origin + new Vector(-28 - scroll.SourceX(y), y);
            Engine.RenderSprite(rows[row].Texture, Palette, FadingControl, position, transform);
        }
    }
}
