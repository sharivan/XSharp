using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Shared room and session lifetime for the two Nightmare Police encounters.</summary>
public abstract class PoliceOfficer : Boss
{
    protected abstract X3Officer Officer { get; }
    protected abstract string OfficerSheet { get; }
    protected abstract bool Fighting { get; }
    protected abstract int Damage(int column);
    protected abstract void Defeat(bool destroyed);
    protected abstract void StartEncounter(int floor, bool retry);
    protected abstract void UpdateEncounter(Player player);

    private EntityReference<Dialogue> dialogue;
    private EntityReference<BossDoor> exit;
    private int lastColumn;
    public Vector Room { get; private set; }
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X3;
    // RecordResult now starts the schedule on the commit visit ($07:9390 / $3C:C913).
    // Both officers dispatch $3F:E1C9 on the next visit and wait 30 after completion.
    protected override X3DefeatSchedule X3Defeat => new(1, ExitDelay: 30);
    protected OfficerRetreatInput RetreatInput => new(Engine.Player.X3LogicCounter, Room.Y.Floor(), Engine.Camera.LeftTop.Y.Floor());
    protected static byte StageMusic => (byte)(Engine.CurrentStage switch
    {
        1 => 0x13, 2 => 0x14, 3 => 0x15, 4 => 0x16, 5 => 0x2B, 6 => 0x18, 7 => 0x1F, 8 => 0x19,
        _ => throw new InvalidOperationException("Missing X3 room music.")
    });

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = LockPlayerOnDefeat = false;
        SpriteSheetName = PaletteName = OfficerSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        InvincibilityFrames = 60;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Room = Origin - (160, 160);
        started = ending = false;
        lastColumn = -1;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST()
    {
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
    }

    private static void LockPlayer()
    {
        var player = Engine.Player;
        player.InputLocked = player.Invincible = true;
        player.StopMoving();
    }

    private X3BossIntroduction Introduction =>
        Officer == X3Officer.Bit ? X3BossIntroduction.Bit : X3BossIntroduction.Byte;

    private void Enter(Player player)
    {
        var local = player.Origin - Room;
        if (player.CrossingBossDoor || player.PlayerSpawning || player.InputLocked || Engine.BossBattle ||
            local.X < 0 || local.X >= 256 || local.Y < 0 || local.Y >= 224) return;
        var session = Engine.GameManager.Context;
        bool retry = (session.X3BossIntroductions & Introduction) != 0;
        if (!Engine.TryEnterPoliceEncounter(Officer)) { Kill(); return; }
        if (!TryBeginPlacedEncounter(true)) return;

        var door = Engine.Entities.OfType<BossDoor>().FirstOrDefault(d => d.Style == BossDoorStyle.Room &&
            d.Origin.X == Room.X + 248 && d.Origin.Y >= Room.Y && d.Origin.Y < Room.Y + 256);
        if (door is { Locked: false })
        {
            exit = Engine.Entities.GetReferenceTo(door);
            door.Lock();
        }
        int x = Officer == X3Officer.Bit ? 208 : 192;
        int floor = 176;
        while (floor < 224 && Engine.World.ForegroundLayout.GetMapFrom(Room + (x, floor))?.CollisionData.IsSolidBlock() != true)
            floor += 16;
        LockPlayer();
        Engine.StopBossBattleOST();
        started = true;
        // The last free pixel is one above the first solid row ($04:C0F7).
        StartEncounter(floor < 224 ? floor - 1 : floor, retry);
    }

    protected void Introduce(string text)
    {
        // $07:90C6 and $3C:C5D1 run before the effect pool is searched.
        Engine.GameManager.Context.X3BossIntroductions |= Introduction;
        Speak(text);
    }

    // $07:90E5 / $3C:C607 test the previous HP on each countdown expiry.
    // An increment to 32 keeps X locked until the following two visits.
    protected void UpdateFill(bool due, bool current)
    {
        if (current)
        {
            HealthHUD.Visible = true;
            if (due)
            {
                InitializeHealth(Health + 1);
                Engine.PlayNativeSound(SoundGame, 0x15, "Boss health fill tick", GetType().FullName, channelIndex: 0);
            }
        }
        else if (due && Fighting)
            OnStartBattle();
    }

    protected void Speak(string text)
    {
        if (!Engine.Entities.TryCreate<Dialogue>(out dialogue)) return;
        var d = dialogue.Target;
        d.Text = text;
        d.StartSilent = false;
        d.UseCameraCoordinates = true;
        d.PanelBounds = new Box(24, 12, 208, 110);
        d.Spawn();
    }

    private bool started;
    private bool ending;
    protected bool Speaking => dialogue?.Target is { Spawning: true } or { Active: true };

    protected void ClearDialogue()
    {
        dialogue?.Target?.Kill();
        dialogue = null;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (ending || MarkedToRemove || Engine.Player is not { Alive: true, Dying: false } player) return;
        if (!started) Enter(player);
        else UpdateEncounter(player);
    }

    protected void ShowPose(FixedSingle x, FixedSingle y, bool right, int pose)
    {
        PlaceWithoutCollision(Room + (x, y));
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        SetCurrentAnimationByName("Original", pose);
        Animating = false;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!Fighting) return false;
        lastColumn = NeonTiger.Column(attacker) ?? byte.MaxValue;
        int response = Damage(lastColumn);
        if (lastColumn != byte.MaxValue && response is 0 or 128)
        {
            if (response == 128 && attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && NeonTiger.Column(attacker) is byte column ? Damage(column) :
            base.GetWeaponDamage(attacker, damage);

    protected override bool OnBreak()
    {
        if (!Fighting) return false;
        Defeat(X3PoliceEncounter.ResultFor(Officer, lastColumn) == X3EncounterResult.Destroyed);
        // $07:9164 / $3C:C898 restore the body before the farewell.
        Blinking = false;
        HitResponse = HitResponse.IGNORE;
        Engine.Player.ReleaseCaptureIntoFall(this);
        LockPlayer();
        BeginDefeatMusicFade(1); // $07:916C / $3C:C67E, including retreat.
        return false;
    }

    protected void FacePlayerAfterLanding(Player player, bool right)
    {
        // $07:933A / $3C:C89C keep the HUD through the hit and any fall.
        HealthHUD.Visible = false;
        player.Direction = right ? Direction.LEFT : Direction.RIGHT;
    }

    protected void RecordResult(bool explode)
    {
        Engine.GameManager.Context.FinishPoliceEncounter(Officer, lastColumn);
        if (!explode) return;
        ending = true;
        Die();
    }

    protected override void NotifyDefeated() => ReleaseRoom();

    protected void ReleaseRoom()
    {
        exit?.Target?.Unlock();
        Engine.FinishBossEncounter(this);
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, StageMusic);
        Kill();
    }

    protected override void OnDeath()
    {
        dialogue?.Target?.Kill();
        Engine.Player?.ReleaseCaptureIntoFall(this);
        base.OnDeath();
    }
}
