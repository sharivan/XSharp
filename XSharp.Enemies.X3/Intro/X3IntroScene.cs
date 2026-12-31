using System.Runtime.CompilerServices;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>The optional stage-00 controller owns only the original
/// CP0 camera event. Standalone pans and later arrivals stay available.</summary>
public sealed class X3IntroScene : Entity, ICameraIntroArrival, IPlayerControlSource, IPlayerPoseEffect
{
    private const string Pilot = "X3.Opening.Pilot";
    private static readonly int[] PlayerPoses = [0, 25, 27, 35, 36, 39, 40, 41, 46];
    private static readonly ConditionalWeakTable<BaseEngine, byte[]> Programs = new();
    private bool claimed, controlling, priorInvincibility, priorConstraints, priorVisibility;
    private EntityReference<X3CapsuleDialogueHUD>? window;
    private X3IntroControl? flight;
    internal X3IntroControl? Flight => flight;

    [Precache]
    internal static void Prepare()
    {
        var fallback = typeof(X3IntroScene).Assembly;
        X3IntroArmor.Precache(Engine);
        Engine.PrecacheObjectBank("Objects/X3/FlightX.bin", [Pilot], 0, PlayerPoses.Length, 0, 64, 64, 1, 96,
            fallback, mirrorHorizontally: true);
        var message = Engine.PrecacheObjectBank("Objects/X3/FlightZero.bin", [X3IntroActor.PartnerSheet],
            0, X3IntroActor.PartnerPoses.Length + 7, 119, 64, 64, 1, 96, fallback);
        Engine.PrecacheObjectBank("Objects/X3/IntroPlanes.bin", [X3IntroActor.PlaneSheet], 98, 12, 0, 0, 128, 1, 256, fallback);
        Engine.PrecacheObjectBank("Objects/X3/IntroCarrier.bin", [X3IntroActor.CarrierSheet, X3IntroActor.HitSheet],
            232, 24, 0, 0, 128, 2, 256, fallback);
        Engine.PrecacheObjectBank("Objects/X3/FlightSaber.bin", [X3IntroShot.SaberSheet], 0, 7, 0, 96, 96, 1, 128, fallback);
        Engine.PrecacheObjectBank("Objects/X3/FlightTrail.bin", [X3IntroTrail.Sheet], 14, 5, 0, 0, 32, 1, 32, fallback);
        Programs.AddOrUpdate(Engine, message);
        if (message.Length != 0)
        {
            Engine.PrecacheEntityAssets<X3WeaponImpact>();
            Engine.PrecacheEntityAssets<X3CapsuleDialogueHUD>();
        }
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool ContactsEnabledByDefault => false;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        claimed = controlling = false;
        flight = null;
        window = null;
    }

    private static bool Marker(JsonElement item, Vector origin)
    {
        static int? Read(JsonElement row, string field) =>
            row.ValueKind == JsonValueKind.Object && row.TryGetProperty(field, out var value) &&
            value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int number) ? number : null;
        return Read(item, "type") == 1 && Read(item, "id") == 0x12 && Read(item, "subtype") == 0 &&
            Read(item, "x") == origin.X.Floor() && Read(item, "y") == origin.Y.Floor();
    }

    bool ICameraIntroArrival.TryClaim(CameraIntro intro)
    {
        if (claimed || controlling || Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 0 ||
            Engine.CurrentCheckpoint?.Point != 0 || Engine.Editing || Engine.Player.NoClip ||
            intro is not { StartPoint: 0, DestinationPoint: 1, PixelsPerFrame: 2, AllowSkip: true } ||
            Engine.CurrentLevelPackage is not { NativeControllersEnabled: true } package ||
            !package.Entries.TryGetValue("events/native.json", out var events) ||
            events.ValueKind != JsonValueKind.Array || !events.EnumerateArray().Any(item => Marker(item, intro.Origin)) ||
            !Programs.TryGetValue(Engine, out var message) || message.Length == 0)
            return false;
        return claimed = true;
    }

    bool IStageArrival.ShowOpeningReady => false;

    // $04:976E opens the meter on the same visit as the READY request.
    // The departure and the preceding 20 visits still have no life sprites.
    bool IStageArrival.ShowPlayerHealth => flight is null || flight.State >= X3IntroControl.Phase.Reload;

    bool IStageArrival.TryBeginReady()
    {
        if (!claimed || Engine.CurrentCheckpoint is not { Point: 0 } start ||
            Engine.Editing || Engine.Player.NoClip) return false;
        claimed = false;
        flight = new(start.CameraPos, Engine.Checkpoints[1].Target.CameraPos, start.CharacterPos.X.Floor());
        priorConstraints = Engine.Camera.NoConstraints;
        Engine.Camera.FocusOn = null;
        Engine.Camera.NoConstraints = true;
        Engine.Player.Origin = start.CharacterPos;
        return true;
    }

    void IStageArrival.AdvanceReady(bool release)
    {
        if (flight == null) return;
        flight.AdvanceReady();
        var camera = Engine.Camera;
        camera.FocusOn = null;
        camera.StopMoving();
        camera.SetOrigin(flight.CameraX + camera.Width / 2, flight.CameraY + camera.Width / 2, false);
        Engine.Player.Origin = (flight.SpawnX, Engine.Player.Origin.Y);
    }

    bool IStageArrival.TryBeginPlayer(Player player)
    {
        if (flight is not { State: X3IntroControl.Phase.Arriving }) return false;
        priorInvincibility = player.Invincible;
        priorVisibility = player.Visible;
        player.Direction = Direction.RIGHT;
        player.Invincible = true;
        player.Visible = false;
        return controlling = true;
    }

    bool IPlayerControlSource.ControlsPlayer(Player player) =>
        controlling && player == Engine.Player && flight is { State: not X3IntroControl.Phase.Done };

    private static int? Floor(int x, int y)
    {
        var map = Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET);
        return ((int)(map?.CollisionData ?? 0) & 0x7F) == 0 ? null : y & ~15;
    }

    PlayerControlFrame IPlayerControlSource.AdvancePlayerControl(Player player)
    {
        var scene = flight!;
        var before = scene.State;
        var dialogue = window?.Target;
        var signals = dialogue?.DialogueSignals ?? default;
        // $1818 requests the font on creation. Its next visit is still
        // waiting on that transfer before the window can save the palette.
        if (dialogue != null) dialogue.ResourceBusy = scene.Partner.BeginDialogue;
        scene.Partner.Speaking = signals.Visible && signals.Mouth == 0;
        int left = scene.CameraX, top = scene.CameraY;
        var frame = scene.Advance(player.Origin, player.Landed, signals.Printing ||
            dialogue is { Spawning: true }, Engine.RNG, Floor);
        X3IntroTrail.Emit(scene, before, player.X3TaskCounter, left, top);
        player.Visible = scene.Visible;
        if (before == X3IntroControl.Phase.Clear && scene.State == X3IntroControl.Phase.Reload)
            X3IntroReady.Request();
        if (scene.LaunchPlanes)
            for (int index = scene.Planes.Length - 1; index >= 0; index--)
                X3IntroActor.TrySpawn(this, X3IntroActor.Role.Plane, index);
        if (before == X3IntroControl.Phase.LaunchCarrier)
            X3IntroActor.TrySpawn(this, X3IntroActor.Role.Carrier);
        if (scene.Partner.Active && scene.Partner.State == X3IntroPartner.Phase.Init)
            X3IntroActor.TrySpawn(this, X3IntroActor.Role.Partner);
        if (scene.Partner.Slash)
            X3IntroShot.TrySpawn(this, scene.Partner.Origin, true);
        if (scene.LaunchShot)
            X3IntroShot.TrySpawn(this, scene.ShotOrigin, false);
        if (scene.Partner.BeginDialogue && Programs.TryGetValue(Engine, out var program))
        {
            window = Engine.Entities.Create<X3CapsuleDialogueHUD>();
            dialogue = window.Target;
            dialogue.InitialMessageId = 0x30;
            dialogue.SetSceneMessage(program);
            dialogue.Spawn();
        }
        if (scene.State == X3IntroControl.Phase.Fall && before != scene.State)
            player.EndArrivalBypass(this);
        Engine.Camera.MoveToLeftTop((scene.CameraX, scene.CameraY), (8, 8));
        if (scene.State == X3IntroControl.Phase.Done)
        {
            // The next checkpoint belongs to the subsequent splitter crossing.
            Engine.CameraConstraintsBox = Engine.Checkpoints[1].Target.Hitbox;
            Engine.Camera.NoConstraints = priorConstraints;
            Engine.Camera.FocusOn = player;
            player.CanGoOutOfCameraBounds = false;
            player.Invincible = priorInvincibility;
            player.Visible = priorVisibility;
            player.ReleaseSceneInput(this);
            controlling = false;
        }
        return frame;
    }

    PlayerPoseOverlay? IPlayerPoseEffect.GetPlayerPose(Player player)
    {
        if (!controlling || player != Engine.Player || flight is not { Visible: true }) return null;
        int index = Array.IndexOf(PlayerPoses, flight.Pose);
        return index >= 0 && Engine.GetSpriteSheetByName(Pilot) != null
            ? X3IntroArmor.Pose(Engine, Pilot, index) : null;
    }
}
