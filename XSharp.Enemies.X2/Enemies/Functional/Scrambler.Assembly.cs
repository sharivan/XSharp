using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>$02:B5D0. The factory changes the enemy ID in place at $02:B71E.
/// Keep the same entity, population entry and camera pool owner through takeoff.</summary>
public sealed partial class Scrambler
{
    private EntityReference<AssemblyBelt>? conveyor;
    private EntityReference<X2ActorDispatcher>? population;
    private AssemblyBatch? batch;
    private int factoryPriority, shape, debris;
    private bool counted;
    internal int AssemblyAction { get; private set; }
    internal bool OnConveyor => batch != null;
    internal bool ReadyForClaw => batch is { Damaged: true } && AssemblyAction is 0 or 4;
    internal bool Gripped { get; set; }
    internal bool Targeted { get; set; }
    public override int ControllerPriority => factoryPriority;
    public override byte? OriginalObjectPalette => OnConveyor ? (byte)4 : base.OriginalObjectPalette;
    private Box AssemblyBox => shape switch
    {
        1 => new(-8, -5, 16, 16),
        2 => new(-8, -20, 16, 32),
        _ => Box.EMPTY_BOX
    };

    internal void BeginAssembly(AssemblyBelt belt, SnesObjectSlot slot)
    {
        conveyor = Engine.Entities.GetReferenceTo(belt);
        batch = belt.Motion.Batch;
        batch.Loaded = true;
        factoryPriority = slot.Address == 0 ? 100 : 100 + (slot.Address - 0xD18) / 64;
        Origin = slot.ApplyFractions(belt.PixelOrigin);
        BypassPopulationLimit = true;
    }

    private bool CountScrambler()
    {
        // $04:DB3B resets the shared byte, independent of earlier admissions.
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        population = Engine.Entities.GetReferenceTo(dispatcher);
        if (!BypassPopulationLimit && !AcceptPopulation(dispatcher.ScramblerCount)) return false;
        counted = true;
        if (OnConveyor || !BypassPopulationLimit) dispatcher.ScramblerCount++;
        return true;
    }

    protected override void OnDeath()
    {
        if (counted && population?.Target is { ScramblerCount: > 0 } dispatcher)
            dispatcher.ScramblerCount--;
        if (batch != null) batch.Loaded = batch.Damaged = false;
        counted = Targeted = Gripped = false;
        base.OnDeath();
    }

    private int coverPose = -1;

    internal void SetAssemblyMask(int pose)
    {
        if (!OnConveyor || !Alive || MarkedToRemove) return;
        coverPose = pose;
        ShowAssembly();
    }

    private void ShowAssembly()
    {
        if (coverPose >= 0 && SpriteSheet.ContainsFrameSequence("Assembly"))
            SetCurrentAnimationByName("Assembly", coverPose);
        else SetCurrentAnimationByName("Original", 21);
        Animating = false;
        insideDrawWindow = X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        Visible = insideDrawWindow && AssemblyAction != 10;
    }

    private void AdvanceAssembly()
    {
        switch (AssemblyAction)
        {
            case 0:
                if (Targeted && Gripped)
                {
                    AssemblyAction = 6;
                    break;
                }
                if (conveyor?.Target is not { Alive: true, MarkedToRemove: false } belt)
                {
                    AssemblyAction = 4;
                    break;
                }
                Origin += belt.PixelOrigin - (0, 28) - PixelOrigin;
                var item = belt.Motion;
                if (item.Flag != 1) break;
                if (item.Station < 8) Health = 4;
                if (item.Timer != 1) break;
                shape = item.Station == 2 ? 1 : 2;
                ContactDamage = item.Station >= 4 ? 2 : 0;
                HitResponse = HitResponse.ACCEPT;
                if (item.Station == 8 && !batch!.Damaged) AssemblyAction = 2;
                if (item.Station == 10) AssemblyAction = 4;
                break;
            case 2:
                batch!.Launched = true;
                batch.Loaded = batch.Damaged = false;
                AssemblyAction = 3;
                break;
            case 3:
                batch = null;
                conveyor = null;
                Health = ContactDamage = 1;
                HitResponse = HitResponse.ACCEPT;
                motion = new(Origin);
                Sync();
                return;
            case 4:
                if (X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
                    Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
                {
                    Kill();
                    return;
                }
                if (Targeted)
                {
                    batch!.Loaded = batch.Damaged = false;
                    AssemblyAction = 6;
                }
                break;
            case 6:
                if (Targeted) break;
                Velocity = Vector.NULL_VECTOR;
                AssemblyAction = 8;
                break;
            case 8:
                var tile = Engine.World.ForegroundLayout.GetMapFrom(PixelOrigin + Consts.WORLD_OFFSET);
                if (tile != null && tile.CollisionData.IsSolidBlock())
                {
                    AssemblyAction = 10;
                    debris = 10;
                    ContactDamage = 0;
                    HitResponse = HitResponse.IGNORE;
                    break;
                }
                Velocity += (0, FixedSingle.FromSubpixels(64));
                Origin += Velocity;
                break;
            case 10:
                if (debris == 0)
                {
                    Break();
                    return;
                }
                if (SpawnPart<ScramblerFragment>(0x80 | (debris - 1))) debris--;
                break;
        }
        ShowAssembly();
        UpdatePartition();
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (OnConveyor && damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2, NativeWeaponIndex: < 38 and not 7 } weapon)
            return X2CommonDamage.ClassThree[weapon.NativeWeaponIndex];
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (batch != null && Health > 0 && damage > 0) batch.Damaged = true;
    }
}
