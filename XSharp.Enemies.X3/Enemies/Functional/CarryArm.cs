using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:B030. The scripted arena needs stage services and the private carrier pool.</summary>
public sealed partial class CarryArm : ContentEnemy, IPlayerInputEffect
{
    public static EnemyDefinition Data { get; } = new(typeof(CarryArm),
        new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Armored, Health: 5, Damage: 0, Speed: 0.5), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;

    // An explicit binding leaves scene requests under the caller's control.
    // Keep one binding in the serialized placement parameters. A separate
    // field would restore an independent copy or lose the active controller.
    public CarryArmEncounter? Encounter
    {
        get => GetConfigurationValue<CarryArmEncounter?>(nameof(Encounter), null);
        set => SetConfigurationValue(nameof(Encounter), value);
    }
    public override bool UsesGenericController => Encounter == null;
    public override int ControllerAge => Encounter?.Age ?? base.ControllerAge;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<CarryArmPayload>();
        Engine.PrecacheEntityAssets<MetaCapsule>();
    }

    protected override void OnSpawn()
    {
        // $3C:CE4B contains one X3 enemy 0F. The arena coordinates and
        // player commands are stage-specific, so other placements stay inert.
        if (Encounter == null && Engine.CurrentGame == OriginalGame.X3 && Engine.CurrentStage == 1 &&
            Engine.CurrentLevelPackage?.NativeControllersEnabled != false &&
            Origin.X.Floor() == 0x1390 && Origin.Y.Floor() == 0x580)
        {
            Encounter = new CarryArmEncounter();
            Arena = new CarryArmArena();
        }
        base.OnSpawn();
        if (Encounter == null)
            return;
        Encounter.Reset(Engine.Camera.Top.Floor());
        if (Encounter.Phase == CarryArmPhase.Finished)
        {
            Kill();
            return;
        }
        KillOnOffscreen = false;
        CheckTouchingEntities = false;
        Velocity = Vector.NULL_VECTOR;
        Visible = false;
    }

    protected override void UpdateController()
    {
        var arm = Encounter!;
        var arena = Arena;
        if (arena != null && !SampleArena(arena, arm))
            return;
        arm.Advance(Engine.Camera.Left.Floor());
        if (arena != null)
            DispatchArena(arena, arm);
        Visible = arm.Phase is >= CarryArmPhase.Lowering and <= CarryArmPhase.Raising;
        if (Visible)
        {
            Origin = (CarryArmEncounter.BodyX, arm.BodyY);
            Velocity = (0, FixedSingle.FromSubpixels(-arm.VerticalSpeed));
        }
        else
            Velocity = Vector.NULL_VECTOR;
        if (arm.Phase == CarryArmPhase.Finished)
            Kill();
    }

    protected override void DoPhysics()
    {
        // Only the lowering and raising handlers integrate the stored vertical speeds.
        if (Encounter == null)
            base.DoPhysics();
    }
}

public enum CarryArmPhase
{
    WaitForArena, WaitForScroll, WaitForEntrance, Entering, LoweringScreen, Lowering, Deployed,
    WaitForPlayer, Raising, RaisingScreen, Exiting, WaitForRelease, Restoring, Finished
}

public enum CarryArmRequest
{
    None, LockArena, PrepareScreen, BeginEntrance, ProtectPlayer, ReleasePlayer, SpawnCarrier,
    SpawnCapsule, RecenterPlayer, RestorePlayer, BeginExit, UnlockArena, Finish
}

/// <summary>
/// Stage inputs are sampled once per update. External bindings consume Request after each update.
/// An allocation request never implies success. The child controllers supply occupancy.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class CarryArmEncounter
{
    public const int BodyX = 0x14C0;
    public const int PlayerTargetX = 0x1430;
    public static Vector CapsuleOrigin => (0x1484, 0x562);

    public bool Disabled { get; set; }
    public bool TransitionBusy { get; set; }
    public bool PlayerReady { get; set; }
    public bool FirstPayloadActive { get; set; }
    public bool SecondPayloadActive { get; set; }
    public bool CapsuleActive { get; set; }
    public bool ExitProjectileActive { get; set; }

    public CarryArmPhase Phase { get; private set; }
    public CarryArmRequest Request { get; private set; }
    public int Age { get; private set; }
    public int TimeLeft { get; private set; }
    public int SpawnCounter { get; private set; }
    public int ScreenY { get; private set; }
    public FixedSingle BodyY { get; private set; }
    public FixedSingle LinkY { get; private set; }
    public int VerticalSpeed { get; private set; }
    private int linkSpeed;
    private int delay;

    public void Reset(int cameraTop)
    {
        Phase = Disabled ? CarryArmPhase.Finished : CarryArmPhase.WaitForArena;
        Request = CarryArmRequest.None;
        Age = SpawnCounter = delay = 0;
        if (!Disabled)
            FirstPayloadActive = SecondPayloadActive = CapsuleActive = false; // $07:B054
        ScreenY = (cameraTop + 0x60) & 0xFFFF;
        TimeLeft = 0x960;
        VerticalSpeed = -0x80;
        linkSpeed = -0x50;
        BodyY = 0x548;
        LinkY = 0x560;
    }

    public void Advance(int cameraLeft)
    {
        Request = CarryArmRequest.None;
        if (Phase == CarryArmPhase.Finished)
            return;
        Age++;
        switch (Phase)
        {
            case CarryArmPhase.WaitForArena:
                if (cameraLeft < 0x1380)
                    return;
                Request = CarryArmRequest.LockArena;
                Phase = CarryArmPhase.WaitForScroll;
                break;
            case CarryArmPhase.WaitForScroll:
                if (cameraLeft < 0x1400)
                    return;
                Request = CarryArmRequest.PrepareScreen;
                SpawnCounter = 0x78;
                Phase = CarryArmPhase.WaitForEntrance;
                break;
            case CarryArmPhase.WaitForEntrance:
                if (TransitionBusy)
                    return;
                Request = CarryArmRequest.BeginEntrance;
                Phase = CarryArmPhase.Entering;
                break;
            case CarryArmPhase.Entering:
                if (TransitionBusy)
                    return;
                Request = CarryArmRequest.ProtectPlayer;
                Phase = CarryArmPhase.LoweringScreen;
                break;
            case CarryArmPhase.LoweringScreen:
                // $07:B127 decrements the word but tests only the low byte.
                ScreenY = (ScreenY - 1) & 0xFFFF;
                if ((ScreenY & 255) == 0)
                    Phase = CarryArmPhase.Lowering;
                break;
            case CarryArmPhase.Lowering:
                if (BodyY.Floor() < 0x58E)
                    MoveArm();
                else
                {
                    Request = CarryArmRequest.ReleasePlayer;
                    Phase = CarryArmPhase.Deployed;
                }
                break;
            case CarryArmPhase.Deployed:
                AdvanceDeployment();
                break;
            case CarryArmPhase.WaitForPlayer:
                if (!PlayerReady)
                    return;
                VerticalSpeed = -VerticalSpeed;
                linkSpeed = -linkSpeed;
                Request = CarryArmRequest.RestorePlayer;
                Phase = CarryArmPhase.Raising;
                break;
            case CarryArmPhase.Raising:
                if (BodyY.Floor() >= 0x530)
                    MoveArm();
                else
                    Phase = CarryArmPhase.RaisingScreen;
                break;
            case CarryArmPhase.RaisingScreen:
                ScreenY = (ScreenY + 1) & 0xFFFF;
                if ((ScreenY & 255) != 0x60)
                    return;
                Request = CarryArmRequest.BeginExit;
                Phase = CarryArmPhase.Exiting;
                goto case CarryArmPhase.Exiting;
            case CarryArmPhase.Exiting:
                if (TransitionBusy)
                    return;
                delay = 60;
                Phase = CarryArmPhase.WaitForRelease;
                break;
            case CarryArmPhase.WaitForRelease:
                if (delay != 0)
                {
                    delay--;
                    return;
                }
                if (TransitionBusy)
                    return;
                Request = CarryArmRequest.UnlockArena;
                Phase = CarryArmPhase.Restoring;
                delay = 120;
                break;
            case CarryArmPhase.Restoring:
                if (--delay == 0)
                {
                    Request = CarryArmRequest.Finish;
                    Phase = CarryArmPhase.Finished;
                }
                break;
        }
    }

    private void MoveArm()
    {
        BodyY -= FixedSingle.FromSubpixels(VerticalSpeed);
        LinkY -= FixedSingle.FromSubpixels(linkSpeed);
    }

    // $07:B17D..B1D0 and $07:B417. Only the projectile scan and occupancy
    // flags can block exit after expiration. They do not extend the spawn window.
    private void AdvanceDeployment()
    {
        if (TimeLeft == 0)
        {
            if (!ExitProjectileActive && !FirstPayloadActive && !SecondPayloadActive && !CapsuleActive)
            {
                Request = CarryArmRequest.RecenterPlayer;
                Phase = CarryArmPhase.WaitForPlayer;
            }
            return;
        }

        TimeLeft--;
        if (SpawnCounter == 0)
        {
            if (CapsuleActive)
                SpawnCounter = 0xC4;
            else
                Request = FirstPayloadActive && SecondPayloadActive
                    ? CarryArmRequest.SpawnCapsule
                    : CarryArmRequest.SpawnCarrier;
        }
        SpawnCounter = (SpawnCounter + 1) & 255;
    }
}
