using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Boarding-controlled elevator. Travel is signed in screen coordinates.</summary>
[Entity("func_vertical_lift")]
public sealed class VerticalLift : Sprite, IPlayerSolidContactSource
{
    private Direction contact;
    private int home;
    private int? importedWeapons;
    private bool importedLock;
    private bool retiring;

    [Property] public int Travel { get; set; }
    [Property] public bool Narrow { get; set; }
    [Property] public bool RequiresProgress { get; set; }
    [Property] public bool Locked { get; set; }
    public bool InTransit { get; private set; }
    internal bool MotorActive => InTransit || retiring;
    public bool Returning { get; private set; }
    public int Delay { get; private set; }
    private int HalfWidth => Narrow ? 18 : 32;
    protected override bool AutomaticallyRetireOffscreen => false;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<VerticalLiftMotor>();
        // Reuse a deck from the engine's existing elevator sheet.
        var sheet = Engine.CreateSpriteSheet(nameof(VerticalLift), true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Objects.Boomer Kuwanger Elevator.png");
        foreach (int half in new[] { 18, 32 })
        {
            var sequence = sheet.AddFrameSquence(half == 18 ? "Narrow" : "Wide");
            sequence.Hitbox = new Box(-half, -8, 2 * half, 16);
            sequence.AddFrame(80 - half, 0, 2 * half, 16, 1, true, OriginPosition.CENTER);
        }
        sheet.ReleaseCurrentTexture();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = nameof(VerticalLift);
        SetAnimationNames("Narrow", "Wide");
        InitialAnimationName = "Wide";
        KillOnOffscreen = true;
    }

    protected override void OnSpawn()
    {
        InitialAnimationName = Narrow ? "Narrow" : "Wide";
        base.OnSpawn();
        home = ProximitySpawnOrigin.Y.Floor();
        InTransit = Returning = retiring = false;
        Delay = 0;
        contact = Direction.NONE;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
    }

    internal void ImportProgress(ReadOnlySpan<byte> ram)
    {
        int acquired = 0;
        for (int offset = 0x1FBC; offset < 0x1FCC; offset += 2)
            if ((ram[offset] & 0x40) != 0) acquired++;
        importedWeapons = acquired;
        importedLock = (ram[0x1FD8] & 0x30) != 0;
    }

    internal void RetireImportedLift() => RetireForProximity();

    internal void RestoreTrip(bool moving, bool returning, int delay, bool supportingPlayer, bool exiting)
    {
        retiring = exiting;
        Visible = !retiring;
        InTransit = moving;
        Returning = returning;
        Delay = delay;
        contact = supportingPlayer ? Direction.DOWN : Direction.NONE;
    }

    private bool MayDepart()
    {
        if (Locked) return false;
        if (!RequiresProgress) return true;
        // $07:E49B requires the downward departure flag even after cooldown.
        if (Returning) return false;
        int acquired = importedWeapons ?? 0;
        if (importedWeapons == null)
            for (int stage = 1; stage <= 8; stage++)
                if (Engine.HasNativeStageExitWeapon(OriginalGame.X3, stage)) acquired++;
        return X3VerticalLiftControl.CanStart(true, acquired, importedLock);
    }

    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => new(-HalfWidth, -8, 2 * HalfWidth, 16);
    protected override Box GetCollisionBox() => GetHitbox();

    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact);

    private void ResolveContact(Player player)
    {
        contact = Direction.NONE;
        if (player is not { Alive: true, Dying: false, NoClip: false, IsCaptured: false, CheckCollisionWithSolidSprites: true }
            || player.MountedVehicle != null || player.PlayerSpawning || player.MarkedToRemove) return;
        bool dash = player.Dashing;
        var hit = X3VerticalLiftControl.Contact(player.Origin.X.Floor() - Origin.X.Floor(),
            player.Origin.Y.Floor() + (dash ? 5 : -1) - Origin.Y.Floor(), HalfWidth, dash);
        contact = hit.Side;
        if (hit.X != 0 || hit.Y != 0) player.Origin += (hit.X, hit.Y);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (retiring)
        {
            RetireForProximity();
            return;
        }
        int y = Origin.Y.Floor();
        if (KillOnOffscreen && X3VerticalLiftControl.Outside(Origin.X.Floor() - Engine.Camera.Left.Floor(),
            y - Engine.Camera.Top.Floor()))
        {
            // $07:E460 switches to routine 04. $07:E474 releases the
            // shared enemy slot only on the next dispatch.
            retiring = true;
            Visible = InTransit = false;
            contact = Direction.NONE;
            return;
        }
        var player = Engine.Player;
        ResolveContact(player);
        if (!InTransit)
        {
            if (Delay > 0) Delay--;
            else if (contact == Direction.DOWN && Travel != 0 && MayDepart())
            {
                InTransit = true;
                VerticalLiftMotor.Start(this, (Travel > 0) != Returning);
            }
            return;
        }

        if (X3VerticalLiftControl.Reached(y, home, Travel, Returning))
        {
            InTransit = false;
            Returning = !Returning;
            Delay = X3VerticalLiftControl.EndpointDelay;
            return;
        }

        // $07:E4F8 carries before moving up, $07:E57E after moving down.
        // Both transfer integer displacement and retain the rider's fraction.
        int step = (Travel > 0) != Returning ? X3VerticalLiftControl.Speed : -X3VerticalLiftControl.Speed;
        Origin += (0, FixedSingle.FromSubpixels(step));
        if (contact == Direction.DOWN && step > 0 && Origin.Y.Floor() != y)
            player.Origin += (0, Origin.Y.Floor() - y);
    }
}
