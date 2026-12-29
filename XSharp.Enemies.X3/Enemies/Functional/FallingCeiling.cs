using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $3F:E3A6. Placed sections and the scripted lead-in share the descent.</summary>
public sealed class FallingCeiling : IntroTerrainHazard
{
    private enum Phase { Start, Wait, Delay, Shake, Fall, Impact }
    private Phase phase;
    private bool submitted;
    private int remaining, restY;
    public bool Scripted { get; set; }

    public override byte? OriginalObjectPalette => 6;
    protected override byte? OriginalObjectQueue => !Scripted ? (byte)6 :
        phase == Phase.Delay ? (byte)12 : (byte)4;

    [Precache]
    internal static void Precache()
    {
        LoadBank(nameof(FallingCeiling), 16);
        Engine.CallPrecacheAction<CeilingSmoke>();
        Engine.CallPrecacheAction<ScriptedCeilingFragment>();
    }

    protected override Box GetHitbox() => new(-24, -5, 48, 10);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        ContactDamage = 1;
        CheckTouchingEntities = !Scripted;
        submitted = false;
        remaining = 0;
        restY = Origin.Y.Floor();
        phase = Phase.Start;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $04:CB31 tests the previous +0E before movement. The patch visit
        // makes no submission and leaves that flag intact for the first fall.
        if (!Scripted && submitted && phase != Phase.Impact)
            X3EnemyContact.CheckPlayer(this, Hitbox);

        switch (phase)
        {
            case Phase.Start:
                phase = Scripted ? Phase.Delay : Phase.Wait;
                if (Scripted) remaining = 60;
                return;

            case Phase.Wait:
                if (Engine.Player == null ||
                    unchecked((short)(Origin.X.Floor() - Engine.Player.Origin.X.Floor() - 72)) >= 0) return;
                EmitPair();
                phase = Phase.Shake;
                remaining = 16;
                return;

            case Phase.Delay:
                if (--remaining == 0)
                {
                    phase = Phase.Shake;
                    remaining = 30;
                }
                else if (((Engine.Player?.X3LogicCounter ?? (byte)Engine.FrameCounter) & 1) == 0)
                    CeilingSmoke.Emit(this, 0);
                return;

            case Phase.Shake:
                if (--remaining != 0)
                {
                    int y = Origin.Y.Floor();
                    Origin += (0, (y ^ 7) - y);
                    Visible = submitted = X3ProjectileSlots.InDrawWindow(Origin);
                    PlayNativeSound(0x23, "Ceiling shake");
                    return;
                }
                Visible = false;
                Origin += (0, restY - Origin.Y.Floor());
                Patch((-40, 0), [0x35C, 0, 0, 0, 0, 0x35D]);
                remaining = 21;
                phase = Phase.Fall;
                return;

            case Phase.Fall:
                Visible = submitted = X3ProjectileSlots.InDrawWindow(Origin);
                if (remaining > 0)
                {
                    if ((remaining & 6) == 0) EmitPair();
                    remaining--;
                }
                else if (((int)(Engine.World.ForegroundLayout.GetMapFrom(
                             PixelOrigin + (0, 16) + Consts.WORLD_OFFSET)?.CollisionData ?? 0) & 0x7F) != 0)
                {
                    Engine.BeginX3ImpactShake(horizontal: false, 32);
                    phase = Phase.Impact;
                    return;
                }
                Velocity += (0, FixedSingle.FromSubpixels(64));
                Origin += Velocity;
                return;

            case Phase.Impact:
                IntroTerrainFragment.Emit(this);
                PlayNativeSound(0x23, "Ceiling impact");
                Unplace();
                Kill();
                return;
        }
    }

    private void EmitPair()
    {
        CeilingSmoke.Emit(this, 32);
        CeilingSmoke.Emit(this, -32);
    }
}

/// <summary>Effect $10, action $10. $02:F35B retires it on the pass after the script marker.</summary>
public sealed class CeilingSmoke : Smoke
{
    private bool rising;
    private long creation;
    private int age;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 2;
    protected override byte? OriginalObjectQueue => 2;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(FallingCeiling section, int offset)
    {
        var smoke = Engine.CreateX3SmallEffect<CeilingSmoke>(section.PixelOrigin);
        if (smoke == null) return;
        // $3F:E58D advances the generator twice only after a successful allocation.
        smoke.rising = !section.Scripted;
        smoke.Origin += smoke.rising ? (offset, 13) :
            ((Engine.RNG.NextValue() & 63) - 32, Engine.RNG.NextValue() & 15);
        smoke.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        if (Engine.GetSpriteSheetByName("X3DefeatEffects") != null)
            SpriteSheetName = PaletteName = "X3DefeatEffects";
        Layer = 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        creation = Engine.FrameCounter;
        Animating = KillOnOffscreen = MirrorAnimationFromDirection = false;
        Velocity = (0, FixedSingle.FromSubpixels(rising ? -224 : 0));
        age = 0;
        AdvanceSmoke();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (creation != Engine.FrameCounter) AdvanceSmoke();
    }

    private void AdvanceSmoke()
    {
        if (age == 24)
        {
            Kill();
            return;
        }
        Origin += Velocity;
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        CurrentAnimation.CurrentFrame = age++;
    }

    protected override void DoPhysics() { }
}
