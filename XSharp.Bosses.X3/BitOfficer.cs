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

/// <summary>Stage event $46. The final Maverick remains registered while the room is occupied.</summary>
public sealed class BitOfficer : PoliceOfficer
{
    internal const string Sheet = "X3.Bit";
    private static byte[] bank;
    private static string introduction, retreat, destruction;
    public BitControl Control { get; private set; } = new();
    protected override X3Officer Officer => X3Officer.Bit;
    protected override string OfficerSheet => Sheet;
    protected override bool Fighting => Control.Fighting;
    public override bool IgnoresTriadThunderField => Control.Airborne;
    protected override int Damage(int column) => BitControl.Damage(column);
    protected override void Defeat(bool destroyed) => Control.Finish(destroyed);
    protected override void StartEncounter(int floor, bool retry) => Control.Enter(floor, retry);

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        bank = Engine.PrecacheObjectBank("Objects/X3/Bit.bin", [Sheet, Sheet + ".Shot"], 167, 23,
            BitControl.ScriptLength + 95 + 142 + 105, dynamicTileCount: 0, maxHeight: 64, indexedSheetCount: 1);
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

    protected override Box GetHitbox() => new(-16, -24, 32, 48);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void UpdateEncounter(Player player)
    {
        var previous = Control.Phase;
        bool fillDue = previous == BitPhase.Fill && Control.Timer == 1;
        var attack = Control.Advance(player.Origin - Room, (int)Health, static () => (byte)Engine.RNG.NextValue(),
            Read, Speaking, RetreatInput);
        if (Control.Phase == BitPhase.Defeated && Control.Timer == 29)
            FacePlayerAfterLanding(player, Control.Right);
        if (Control.Phase != previous)
        {
            ClearDialogue();
            switch (Control.Phase)
            {
                case BitPhase.Introduction: Introduce(introduction); break;
                case BitPhase.Farewell: Speak(Control.Destroyed ? destruction : retreat); break;
                case BitPhase.Retreat: RecordResult(false); break;
                case BitPhase.Explosion: RecordResult(true); return;
                case BitPhase.Exit: ReleaseRoom(); return;
            }
        }
        UpdateFill(fillDue, Control.Phase == BitPhase.Fill);
        Visible = Control.Phase != BitPhase.Load;
        if (!Visible) return;
        ShowPose(Control.X, Control.Y, Control.Right, Control.Pose);
        if (!Control.Fighting) return;
        HitResponse = HitResponse.ACCEPT;
        if (attack != BitAttack.None) BitProjectile.Fire(this, attack);
        // $07:9127 skips player contact for both surviving and lethal hits.
        if (CheckFirstX3Weapon()) return;
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, 1);
    }
}
