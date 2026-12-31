using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

// OBJ palette numbers. The BG2 jaw receives a separate row transfer.
internal enum DRexColor : byte { Hit = 0, Normal = 4, Charge = 6 }

internal enum HeadAction { Align, Drop, Rise, Choose, Traverse, Dive, Meet, Slam, Defeat }

/// <summary>The flying head owns health and the two escalating attack choices.</summary>
[XSharp.Serialization.Serializable]
internal sealed class DRexHeadControl : DRexMotion
{
    internal DRexPhase Phase { get; private set; }
    internal HeadAction Action { get; private set; }
    internal int Step { get; private set; }
    internal int ContactDamage { get; private set; } = 4;
    internal int Health { get; private set; } = 32;
    internal int Hurt { get; private set; }
    internal int Choices { get; private set; }
    internal int Volleys { get; private set; }
    internal int Attempts { get; private set; }
    internal int EndStep { get; private set; }
    internal int Shade { get; private set; }
    internal int Fade { get; private set; }
    internal bool IgnoreTerrain { get; private set; }
    internal bool ShowGauge { get; private set; }
    internal bool Shake { get; private set; }
    internal bool Shoot { get; private set; }
    internal DRexColor Color { get; private set; } = DRexColor.Normal;
    internal DRexColor? JawWrite { get; private set; }
    internal bool EndLevel { get; private set; }
    internal bool Freeze => Action == HeadAction.Defeat && Phase == DRexPhase.Active && Step != 0;
    internal DRexAnimation Animation;

    // Classify the original $86:D5B3 and $86:D613 choices by outcome.
    // Each row has sixteen equiprobable columns. A joint attack resets
    // the choice row. Its own sequence of volleys saturates separately.
    private static readonly string[] Patterns =
    [
        "TDTDDTDTTDTDTDTD",
        "DDMDTMDTTMTMTTDD",
        "DTMDTTMMTMTMDMTD",
        "DMTMDTMMMTMDMDMT",
        "DMTMDMTMMMMTMMMD",
        "MMMMMMMMMMMMMMMM"
    ];

    private static readonly string[] Repeats =
        ["REREREERERERRRRR", "EREREEEEEEEERERE", "EEEEEEEEEEEEEEEE"];

    internal static HeadAction Pick(int choices, int draw) => Patterns[choices][draw & 15] switch
    {
        'D' => HeadAction.Dive,
        'M' => HeadAction.Meet,
        _ => HeadAction.Traverse
    };
    internal static bool Repeat(int volleys, int draw) => Repeats[volleys][draw & 15] == 'R';

    internal void Place(Vector origin)
    {
        Set(origin);
        Phase = DRexPhase.Active;
    }

    private void Begin(HeadAction action)
    {
        Action = action;
        Step = 0;
    }

    internal void Advance(DRexLower platform, int playerX, bool aligned, bool odd, Func<int> draw)
    {
        Shake = Shoot = ShowGauge = false;
        JawWrite = null;
        if (Phase == DRexPhase.Gone) return;
        if (Phase == DRexPhase.Ending)
        {
            End(platform, odd);
            return;
        }
        int top = platform.Top;
        switch (Action)
        {
            case HeadAction.Align:
                if (Step == 0)
                {
                    if (aligned) Step = 1;
                    Ticks = 60;
                    Animation.Start(0);
                }
                else if (--Ticks == 0) Begin(HeadAction.Drop);
                break;
            case HeadAction.Drop:
                Drop(top);
                break;
            case HeadAction.Rise:
                if (Step == 0)
                {
                    Step = 2;
                    Upward = 256;
                    Animation.Start(1);
                }
                else if (Step == 2)
                {
                    if (Animation.Last)
                    {
                        Step = 4;
                        Animation.Start(0);
                    }
                    Animation.Advance();
                }
                else Rise(top);
                break;
            case HeadAction.Choose:
                if (Step == 0)
                {
                    Ticks = 30;
                    Step = 1;
                    break; // $88:B8C5 does not advance the current cell.
                }
                if (--Ticks == 0)
                {
                    Begin(Pick(Choices, draw()));
                    Choices = Action == HeadAction.Meet ? 0 : System.Math.Min(5, Choices + 1);
                }
                Animation.Advance();
                break;
            case HeadAction.Traverse:
                Traverse(platform, playerX);
                break;
            case HeadAction.Dive:
                Dive(platform);
                break;
            case HeadAction.Slam:
                Slam(platform);
                break;
            case HeadAction.Meet:
                Meet(platform, odd, draw);
                break;
            case HeadAction.Defeat:
                if (Step == 0)
                {
                    Step = 1;
                    Ticks = 40;
                }
                else if (--Ticks == 0)
                {
                    platform.Release = false;
                    platform.CancelShots = true;
                    Phase = DRexPhase.Ending;
                }
                break;
        }
    }

    internal void ResolveDamage(int damage, bool playerDefeated = false)
    {
        if (Phase != DRexPhase.Active || Health == 0) return;
        if (damage > 0 && Hurt == 0 && !playerDefeated)
        {
            Health = System.Math.Max(0, Health - damage);
            if (Health == 0)
            {
                Begin(HeadAction.Defeat);
                return;
            }
            Hurt = 60;
            Animation.Start(9);
            // $88:B774 clears the head palette bits immediately. The
            // first hit transfer for the jaw follows on the next visit.
            Color = DRexColor.Hit;
        }
        else if (Hurt > 0)
        {
            if (playerDefeated || --Hurt == 0)
            {
                Hurt = 0;
                Animation.Start(0);
            }
            Color = (Hurt & 1) != 0 ? DRexColor.Hit : DRexColor.Normal;
            if (!playerDefeated) JawWrite = Color;
        }
    }

    private void Drop(int top)
    {
        switch (Step)
        {
            case 0:
                Horizontal = Upward = 0;
                IgnoreTerrain = true;
                Ticks = 30;
                Step = 2;
                break;
            case 2:
                if (Ticks > 0 && --Ticks == 0) IgnoreTerrain = false;
                if (HitFloor(top))
                {
                    Ticks = 94;
                    Step = 4;
                }
                else Fall();
                break;
            case 4:
                if (--Ticks == 0)
                {
                    Begin(HeadAction.Rise);
                    ShowGauge = true;
                }
                break;
        }
    }

    private bool HitFloor(int top)
    {
        if (PixelsY <= top + 127) return false;
        SnapY(top + 127);
        Shake = true;
        return Rebound();
    }

    private void Rise(int top)
    {
        if (PixelsY <= top + 48)
        {
            SnapY(top + 48);
            Begin(HeadAction.Choose);
        }
        MoveY();
        Animation.Advance();
    }

    private void Traverse(DRexLower platform, int playerX)
    {
        int left = platform.Left;
        if (Step == 0)
        {
            Horizontal = PixelsX < left + 128 ? 384 : -384;
            if (Health < 16) Horizontal *= 2;
            Step = 1;
            return;
        }
        if (System.Math.Abs(platform.PixelsX - PixelsX) < 32 &&
            System.Math.Abs(playerX - PixelsX) < 32 && ++Attempts < 3)
        {
            Begin(HeadAction.Slam);
            return;
        }
        Animation.Advance();
        MoveX();
        if (Horizontal < 0 ? PixelsX > left + 64 : PixelsX <= platform.MeetingX) return;
        SnapX(Horizontal < 0 ? left + 64 : platform.MeetingX);
        Begin(HeadAction.Choose);
        Attempts = 0;
    }

    private void Dive(DRexLower platform)
    {
        int top = platform.Top;
        if (Step == 0)
        {
            Horizontal = PixelsX < platform.Left + 128 ? 409 : -409;
            Upward = -307;
            if (Health < 16)
            {
                Horizontal *= 2;
                Upward *= 2;
            }
            Step = 2;
        }
        else if (Step == 2)
        {
            if (PixelsY > top + 127)
            {
                SnapY(top + 127);
                Step = 4;
                Upward = 256;
            }
            MoveX();
            MoveY();
            Animation.Advance();
        }
        else Rise(top);
    }

    private void Slam(DRexLower platform)
    {
        switch (Step)
        {
            case 0:
                platform.Release = false;
                Horizontal = platform.PixelsX >= PixelsX ? 256 : -256;
                Step = 2;
                break;
            case 2:
                if (System.Math.Abs(platform.PixelsX - PixelsX) < 2)
                {
                    Step = 4;
                    ContactDamage = 10;
                    Horizontal = Upward = 0;
                }
                MoveX();
                Animation.Advance();
                break;
            case 4:
                if (HitFloor(platform.Top))
                {
                    Step = 6;
                    ContactDamage = 4;
                    Animation.Start(1);
                }
                else Fall();
                break;
            case 6:
                if (Animation.Last)
                {
                    Step = 8;
                    Upward = 256;
                    Animation.Start(0);
                }
                Animation.Advance();
                break;
            case 8:
                if (PixelsY <= platform.Top + 48)
                {
                    SnapY(platform.Top + 48);
                    Begin(HeadAction.Traverse);
                    platform.Release = true;
                }
                else MoveY();
                break;
        }
    }

    private void Meet(DRexLower platform, bool odd, Func<int> draw)
    {
        switch (Step)
        {
            case 0:
                Horizontal = PixelsX <= platform.MeetingX ? 384 : -384;
                Volleys = 0;
                platform.ResetMeeting();
                Step = 2;
                break;
            case 2:
                if (System.Math.Abs(PixelsX - platform.MeetingX) < 2)
                {
                    SnapX(platform.MeetingX);
                    Upward = -320;
                    Step = 4;
                }
                else
                {
                    MoveX();
                    Animation.Advance();
                }
                break;
            case 4:
                if (PixelsY > platform.Top + 95)
                {
                    SnapY(platform.Top + 95);
                    Step = 6;
                    platform.HeadOnTarget = true;
                }
                else
                {
                    MoveY();
                    Animation.Advance();
                }
                break;
            case 6:
                if (platform.BothReady)
                {
                    Step = 8;
                    Ticks = 120;
                    Shoot = true;
                }
                else Animation.Advance();
                break;
            case 8:
                Animation.Advance();
                // $88:BD97 uses $0B9C for charge, not the hit countdown.
                if (--Ticks == 0)
                {
                    Step = 10;
                    Ticks = Health < 16 ? 20 : 94;
                    Color = DRexColor.Normal;
                }
                else Color = odd ? DRexColor.Charge : DRexColor.Normal;
                JawWrite = Color;
                break;
            case 10:
                Animation.Advance();
                if (--Ticks != 0) break;
                if (Repeat(Volleys, draw()))
                {
                    Step = 6;
                    Volleys = System.Math.Min(2, Volleys + 1);
                }
                else
                {
                    Step = 12;
                    Volleys = 0;
                }
                break;
            case 12:
                Step = 14;
                Upward = 512;
                platform.HeadDeparted = false;
                break;
            case 14:
                if (PixelsY <= platform.Top + 48)
                {
                    SnapY(platform.Top + 48);
                    Begin(HeadAction.Traverse);
                    platform.HeadDeparted = true;
                }
                else
                {
                    MoveY();
                    Animation.Advance();
                }
                break;
        }
    }

    private void End(DRexLower platform, bool odd)
    {
        switch (EndStep)
        {
            case 0:
                EndStep = 2;
                Ticks = 255;
                // $88:BBE1 reloads row 5 even on the charged half of a volley.
                JawWrite = DRexColor.Normal;
                Color = DRexColor.Normal;
                Animation.Start(10);
                break;
            case 2:
                if (--Ticks == 0) EndStep = 4;
                break;
            case 4:
                EndStep = 6;
                Shade = 1;
                Ticks = 192;
                break;
            case 6:
                if (!odd && Shade < 31) Shade++;
                if (--Ticks == 0)
                {
                    Fade = 31;
                    EndStep = 8;
                    platform.Release = true;
                }
                break;
            case 8:
                if (!odd && --Fade == 0)
                {
                    EndLevel = true;
                    EndStep = 10;
                }
                break;
            case 10:
                Phase = DRexPhase.Gone;
                break;
        }
    }
}
