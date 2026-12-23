using System.Buffers.Binary;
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
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Stage event $46. The final Maverick remains registered while the room is occupied.</summary>
public sealed class BitOfficer : Boss
{
    internal const string Sheet = "X3.Bit";
    private static byte[] bank;
    private static string introduction, retreat, destruction;
    private EntityReference<Dialogue> dialogue;
    private EntityReference<BossDoor> exit;
    private int lastColumn;
    public BitControl Control { get; private set; } = new();
    public Vector Room { get; private set; }
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X3;
    private static byte StageMusic => (byte)(Engine.CurrentStage switch
    {
        1 => 0x13, 2 => 0x14, 3 => 0x15, 4 => 0x16, 5 => 0x2B, 6 => 0x18, 7 => 0x1F, 8 => 0x19,
        _ => throw new InvalidOperationException("Missing X3 room music.")
    });

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        bank = Engine.PrecacheObjectBank("Objects/X3/Bit.bin", [Sheet, Sheet + ".Shot"], 167, 23,
            BitControl.ScriptLength + 95 + 142 + 105);
        int cursor = BitControl.ScriptLength;
        introduction = DopplerDialogue.Decode(bank, ref cursor);
        retreat = DopplerDialogue.Decode(bank, ref cursor);
        destruction = DopplerDialogue.Decode(bank, ref cursor);
        Engine.PrecacheEntityAssets<Dialogue>();
        Engine.PrecacheEntityAssets<BitProjectile>();
        Engine.PrecacheDialogue(introduction);
        Engine.PrecacheDialogue(retreat);
        Engine.PrecacheDialogue(destruction);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x1A, StageMusic);
    }

    internal static int Read(int address, bool single)
    {
        var bytes = bank.AsSpan(address - BitControl.Script);
        return single ? bytes[0] : BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = LockPlayerOnDefeat = false;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        InvincibilityFrames = 60;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Room = Origin - (160, 160);
        Control = new();
        lastColumn = -1;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => new(-16, -24, 32, 48);
    protected override Box GetCollisionBox() => GetHitbox();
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

    private void Enter(Player player)
    {
        var local = player.Origin - Room;
        if (player.CrossingBossDoor || player.PlayerSpawning || player.InputLocked || Engine.BossBattle ||
            local.X < 0 || local.X >= 256 || local.Y < 0 || local.Y >= 224) return;
        bool retry = Engine.GameManager.Context.BitEncounter != null;
        if (!Engine.TryEnterPoliceEncounter(X3Officer.Bit)) { Kill(); return; }
        if (!TryBeginPlacedEncounter(true)) return;

        var door = Engine.Entities.OfType<BossDoor>().FirstOrDefault(d => d.Style == BossDoorStyle.Room &&
            d.Origin.X == Room.X + 248 && d.Origin.Y >= Room.Y && d.Origin.Y < Room.Y + 256);
        if (door is { Locked: false })
        {
            exit = Engine.Entities.GetReferenceTo(door);
            door.Lock();
        }
        int floor = 176;
        while (floor < 224 && Engine.World.ForegroundLayout.GetMapFrom(Room + (208, floor))?.CollisionData.IsSolidBlock() != true)
            floor += 16;
        LockPlayer();
        Engine.StopBossBattleOST();
        Control.Enter(floor, retry);
    }

    private void Speak(string text)
    {
        if (!Engine.Entities.TryCreate<Dialogue>(out dialogue)) return;
        var d = dialogue.Target;
        d.Text = text;
        d.StartSilent = false;
        d.UseCameraCoordinates = true;
        d.PanelBounds = new Box(24, 12, 208, 110);
        d.Spawn();
    }

    protected override void OnThink()
    {
        bool exploding = Exploding;
        base.OnThink();
        if (exploding || Control.Phase == BitPhase.Explosion || MarkedToRemove) return;
        if (Engine.Player is not { Alive: true, Dying: false } player) return;
        var previous = Control.Phase;
        if (previous == BitPhase.AwaitRoom) { Enter(player); return; }

        var attack = Control.Advance(player.Origin - Room, (int)Health, static () => (byte)Engine.RNG.NextValue(),
            Read, dialogue?.Target is { Spawning: true } or { Active: true });
        if (Control.Phase != previous)
        {
            dialogue?.Target?.Kill();
            dialogue = null;
            switch (Control.Phase)
            {
                case BitPhase.Introduction: Speak(introduction); break;
                case BitPhase.Farewell: Speak(Control.Destroyed ? destruction : retreat); break;
                case BitPhase.Retreat: RecordResult(); break;
                case BitPhase.Explosion: RecordResult(); Die(); return;
                case BitPhase.Exit: ReleaseRoom(); return;
            }
        }
        if (Control.Phase == BitPhase.Fill && Control.Timer == 0 && !HealthFilling && Health == 0)
            StartHealthFilling();
        Visible = Control.Phase != BitPhase.Load;
        if (!Visible) return;
        PlaceWithoutCollision(Room + (Control.X, Control.Y));
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        SetCurrentAnimationByName("Original", Control.Pose);
        Animating = false;
        if (!Control.Fighting) return;
        HitResponse = HitResponse.ACCEPT;
        if (attack != BitAttack.None) BitProjectile.Fire(this, attack);
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, 1);
        CheckFirstX3Weapon();
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!Control.Fighting) return false;
        lastColumn = NeonTiger.Column(attacker) ?? byte.MaxValue;
        if (lastColumn != byte.MaxValue && BitControl.Damage(lastColumn) is 0 or 128)
        {
            if (BitControl.Damage(lastColumn) == 128 && attacker is Weapon weapon)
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
        damage > 0 && NeonTiger.Column(attacker) is byte column ? BitControl.Damage(column) :
            base.GetWeaponDamage(attacker, damage);

    protected override bool OnBreak()
    {
        if (!Control.Fighting) return false;
        Control.Finish(X3PoliceEncounter.ResultFor(X3Officer.Bit, lastColumn) == X3EncounterResult.Destroyed);
        HitResponse = HitResponse.IGNORE;
        HealthHUD.Visible = false;
        Engine.Player.ReleaseCaptureIntoFall(this);
        LockPlayer();
        Engine.StopBossBattleOST();
        return false;
    }

    private void RecordResult() => Engine.GameManager.Context.FinishPoliceEncounter(X3Officer.Bit, lastColumn);
    protected override void NotifyDefeated() => ReleaseRoom();

    private void ReleaseRoom()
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
