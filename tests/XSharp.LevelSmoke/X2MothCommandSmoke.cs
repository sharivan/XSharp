using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Keys = XSharp.Engine.Keys;

// RunX2Opening owns playback, task holds, position, stored velocity and the
// surrounding actors. This observer reads the same post-input player sample.
internal static class X2MothCommandSmoke
{
    // +5C is independent of VX on both launches and on dash recovery.
    private static readonly FieldInfo AirSpeed = typeof(Player).GetField("baseHSpeed",
        BindingFlags.Instance | BindingFlags.NonPublic) ?? throw new MissingFieldException(nameof(Player), "baseHSpeed");

    private static int Word(ReadOnlySpan<byte> slot, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(slot[offset..]);

    private static Keys Buttons(int mask)
    {
        ReadOnlySpan<Keys> order = [Keys.RWS, Keys.LWS, Keys.WEAPON, Keys.DASH, Keys.RIGHT, Keys.LEFT,
            Keys.DOWN, Keys.UP, Keys.START, Keys.SELECT, Keys.SHOT, Keys.JUMP];
        Keys keys = Keys.NONE;
        for (int bit = 0; bit < order.Length; bit++)
            if ((mask & (0x10 << bit)) != 0)
                keys |= order[bit];
        return keys;
    }

    internal static void Compare(int sample, Player player, Keys input, ReadOnlySpan<byte> before, ReadOnlySpan<byte> slot,
        SnesBusterChargeControl.State charge, SnesArmFiringControl.State arm)
    {
        void Check(bool valid, string detail)
        {
            if (!valid)
                throw new InvalidDataException($"Moth command at sample {sample}: {detail}");
        }

        // The player continues sampling the pad during the Heart Tank hold.
        // Those edges must not become new fire requests when movement resumes.
        var held = Buttons(Word(slot, 0x36));
        var previous = Buttons(Word(slot, 0x38));
        var fresh = Buttons(Word(slot, 0x3A));
        Check(player.PhysicalKeys == input && player.Keys == held && player.LastKeys == previous &&
            (player.Keys & ~player.LastKeys) == fresh,
            $"input {input}, physical {player.PhysicalKeys}, held {player.Keys}/{held}, previous {player.LastKeys}/{previous}, fresh {fresh}.");
        Check(charge.FirstStored == slot[0x8E] && charge.SecondStored == slot[0x8F],
            $"stock {charge.FirstStored}/{charge.SecondStored}, expected {slot[0x8E]}/{slot[0x8F]}.");

        var command = player.CommandDashSnapshot;
        // Native +53 can retain stale direction after +54 returns to idle.
        var direction = slot[0x54] == 2 ? Buttons((slot[0x53] & 3) << 8) : Keys.NONE;
        Check(command.Parser.Direction == direction && command.Parser.Remaining == slot[0x51] &&
            (command.Parser.Remaining != 0 ? 2 : 0) == slot[0x54],
            $"parser {command.Parser}, expected +51/+53/+54 {slot[0x51]:X2}/{slot[0x53]:X2}/{slot[0x54]:X2}.");

        int state = slot[2], step = slot[3];
        bool airborneDash = state is 0x54 or 0x56;
        bool commanded = (slot[0x7E] & 0x40) == 0;
        bool start = (state is 0x14 or 0x54) && state != before[2] && commanded;
        Check(command.Started == start && !command.Upward, $"dash admission {command}, expected command start {start}.");
        if (start)
            Check(before[0x54] == 2 && before[0x51] == slot[0x51] && (fresh & direction) != 0 &&
                !input.HasFlag(Keys.DASH) && player.PressedDash, "the matching direction edge must preserve its timer.");
        if (airborneDash || state is 0x14 or 0x20)
            Check(command.Active == commanded, $"command origin {command.Active}, expected {commanded}.");
        if (airborneDash)
        {
            var dash = player.ArmorAirDashState;
            Check(dash.Game == OriginalGame.X2 && !dash.Upward && dash.Right == ((slot[0x11] & 0x40) != 0) &&
                dash.Phase == (state == 0x54 ? ArmorAirDashPhase.Dash : ArmorAirDashPhase.Recovery) &&
                step == (dash.Initialized ? 1 : 0) && dash.Timer == slot[0x52],
                $"dash {dash}, expected {state:X2}/{step:X2}, timer {slot[0x52]}.");
        }
        else
            Check(!player.AirDashing && !player.RecoveringAirDash, $"dash continued into {state:X2}/{step:X2}.");

        bool firing = state is 0x4E or 0x50;
        Check(arm.Active == firing, $"arm action {arm}, expected {state:X2}/{step:X2}.");
        if (firing)
        {
            Check(arm.Air && !arm.UpwardDash && arm.Second == (state == 0x50) && step == (arm.PendingSelector == 0 ? 2 : 0) &&
                arm.Script == Word(slot, 0x14) && arm.Remaining == slot[0x13],
                $"arm {arm}, expected {state:X2}/{step:X2} at {Word(slot, 0x14):X4}/{slot[0x13]}.");
            if (step == 0)
                Check(before[2] == 0x54 && player.PressedJump &&
                    (arm.Second ? player.PressedShot : previous.HasFlag(Keys.SHOT) && !held.HasFlag(Keys.SHOT)),
                    "the dash must be replaced on the fresh Jump and Shot edge.");
        }

        if (airborneDash || firing || state is 6 or 8)
        {
            var speed = (FixedSingle)AirSpeed.GetValue(player)!;
            Check(speed == FixedSingle.FromSubpixels(Word(slot, 0x5C)), $"air speed {speed}, expected {Word(slot, 0x5C)}/256.");
        }
        if (state == 0x10)
            Check(player.WallJumping && step == (player.WallJumpAge == 1 ? 0 : player.WallJumpAge < 6 ? 2 : 4),
                $"wall kick age {player.WallJumpAge}, expected step {step}.");

        // The outgoing image survives a fall or walk request, including
        // the opposite-button cancellation after the Heart Tank pickup.
        bool outgoing = step == 0 && (before[2] is 0x4E or 0x50 or 0x56 or 0x20);
        if (airborneDash || firing || outgoing || state is 0x14 or 0x20)
        {
            (int Image, int? Ticks)? pose = HeldChargeMovieSmoke.MovementPose(player, out bool upward);
            Check(pose.HasValue && !upward && pose.Value.Image == (slot[0x17] & 127) &&
                (!pose.Value.Ticks.HasValue || pose.Value.Ticks.Value == slot[0x13]),
                $"pose {pose}, expected image {slot[0x17] & 127} for {slot[0x13]} ticks.");
        }
    }
}
