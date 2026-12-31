using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Stage event $47. The final Maverick remains registered while the room is occupied.</summary>
public sealed class ByteOfficer : PoliceOfficer
{
    internal const string Sheet = "X3.Byte";
    private static byte[] bank;
    private static string introduction, retreat, destruction;
    private bool contact;
    public ByteControl Control { get; private set; } = new();
    protected override X3Officer Officer => X3Officer.Byte;
    protected override string OfficerSheet => Sheet;
    protected override bool Fighting => Control.Fighting;
    protected override int Damage(int column) => ByteControl.Damage(column);
    protected override void Defeat(bool destroyed)
    {
        // $3C:C688 replaces the attack pose before submitting the lethal visit.
        Control.Finish(destroyed, Read);
        ShowPose(Control.X, Control.Y, Control.Right, Control.Pose);
    }
    protected override void StartEncounter(int floor, bool retry) => Control.Enter(floor, retry);

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        bank = Engine.PrecacheObjectBank("Objects/X3/Byte.bin", [Sheet, Sheet + ".Shot"], 172, 43,
            ByteControl.ScriptLength + 104 + 120 + 148, 64, maxHeight: 64, indexedSheetCount: 1);
        int cursor = ByteControl.ScriptLength;
        introduction = DopplerDialogue.Decode(bank, ref cursor);
        retreat = DopplerDialogue.Decode(bank, ref cursor);
        destruction = DopplerDialogue.Decode(bank, ref cursor);
        Engine.PrecacheEntityAssets<Dialogue>();
        Engine.PrecacheEntityAssets<ByteAttack>();
        Engine.PrecacheDialogue(introduction);
        Engine.PrecacheDialogue(retreat);
        Engine.PrecacheDialogue(destruction);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x1A, StageMusic);
    }

    internal static int Read(int address, bool single)
    {
        var bytes = bank.AsSpan(address - ByteControl.Script);
        return single ? bytes[0] : BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    }

    protected override Box GetHitbox() => new((Control.Right ? -10 : 10) - 26, -40, 52, 80);
    protected override Box GetCollisionBox() => new((Control.Right ? -4 : 4) - 32, -40, 64, 80);

    protected override void UpdateEncounter(Player player)
    {
        var previous = Control.Phase;
        bool fillDue = previous == BytePhase.Fill && Control.Timer == 1;
        var attack = Control.Advance(player.Origin - Room, (int)Health, contact, Speaking, Read, RetreatInput);
        if (Control.Phase == BytePhase.Defeated && Control.Timer == 30)
            FacePlayerAfterLanding(player, Control.Right);
        if (Control.Phase != previous)
        {
            ClearDialogue();
            switch (Control.Phase)
            {
                case BytePhase.Introduction: Introduce(introduction); break;
                case BytePhase.Farewell: Speak(Control.Destroyed ? destruction : retreat); break;
                case BytePhase.Retreat: RecordResult(false); break;
                case BytePhase.Explosion: RecordResult(true); return;
                case BytePhase.Exit: ReleaseRoom(); return;
            }
        }
        UpdateFill(fillDue, Control.Phase == BytePhase.Fill);
        Visible = Control.Phase != BytePhase.Load;
        if (!Visible) return;
        ShowPose(Control.X, Control.Y, Control.Right, Control.Pose);
        if (!Control.Fighting) return;
        HitResponse = HitResponse.ACCEPT;
        if (attack == ByteAction.Wall) Engine.BeginX3ImpactShake(true, 3);
        else if (attack != ByteAction.None) ByteAttack.Fire(this, player, attack);
        // $3C:C643 only refreshes +$36 after a miss. A hit preserves its old value.
        if (CheckFirstX3Weapon()) return;
        contact = false;
        var victim = player.MountedVehicle ?? player;
        if (!player.IsCaptured && X3BusterControl.Intersects(Hitbox, victim.Hitbox))
        {
            var health = victim.Health;
            Hurt(victim, 1);
            contact = victim == player && player.Health < health;
        }
    }
}
