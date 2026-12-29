using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

internal enum LowerAction { Align, Drop, Fill, Pause, Traverse, Follow, Meet }
internal enum DRexPhase { Setup, Active, Ending, Gone }

/// <summary>
/// D-Rex's lower platform and the shared meeting signals. The platform runs
/// before the head in an empty arena. Calls that install a new action return
/// before entering it, including the two independent room setup requests.
/// </summary>
[XSharp.Serialization.Serializable]
internal sealed class DRexLower : DRexMotion
{
    internal static readonly X1TerrainCollider Terrain = new(0, 0, 38, 22, 8);
    internal DRexPhase Phase { get; private set; }
    internal LowerAction Action { get; private set; }
    internal int Step { get; private set; }
    internal int Height { get; private set; }
    internal int EndStep { get; private set; }
    internal int Health { get; private set; }
    internal int Left { get; private set; }
    internal int Top { get; private set; }
    internal int MeetingX => Left + 192;
    internal bool IgnoreTerrain { get; private set; }
    internal bool Filling => Phase == DRexPhase.Active && Action == LowerAction.Fill && Step != 0;
    internal Vector ContactPosition { get; private set; }
    internal bool ContactFloor => (contact & 4) != 0;
    internal bool Shake { get; private set; }
    internal bool Slam { get; private set; }
    internal bool FirstRise { get; private set; }
    internal bool SecondRise { get; private set; }
    internal bool CreateHead { get; private set; }
    internal bool Ready { get; private set; }
    internal bool HeadOnTarget { get; set; }
    internal bool HeadDeparted { get; set; }
    internal bool Release { get; set; }
    internal bool CancelShots { get; set; }

    private int setup;
    internal int RisePass => setup;
    private bool onTarget;
    private byte contact, airborne;

    internal void Place(Vector origin)
    {
        // $88:BF68 starts in the air. The four-pixel support
        // extension is reserved for a previously grounded body.
        airborne = 1;
        Left = origin.X.Floor() - 224;
        Top = origin.Y.Floor() - 128;
        Set(origin);
        SnapX(MeetingX);
        SnapY(Top - 24);
    }

    private void Begin(LowerAction action)
    {
        Action = action;
        Step = 0;
    }

    internal void Advance(DRexHeadControl head, bool aligned, Func<int> draw, Func<X1TerrainSample, byte> sample)
    {
        Shake = Slam = CreateHead = Ready = FirstRise = SecondRise = false;
        if (Phase == DRexPhase.Setup)
        {
            // $80:DFF9 starts 256 pixels below the destination. Each
            // camera pass then reduces the displacement by sixteen.
            if (Height > 0)
            {
                Height -= 16;
                return;
            }
            if (setup < 2)
            {
                FirstRise = setup++ == 0;
                SecondRise = !FirstRise;
                Height = 256;
                return;
            }
            Phase = DRexPhase.Active;
            CreateHead = true;
            return;
        }
        if (Phase == DRexPhase.Gone) return;
        if (Phase == DRexPhase.Ending)
        {
            End();
            return;
        }
        if (head is { Action: HeadAction.Defeat })
        {
            Phase = DRexPhase.Ending;
            EndStep = 0;
            return;
        }

        ushort previousX = (ushort)PixelsX, previousY = (ushort)PixelsY;
        switch (Action)
        {
            case LowerAction.Align:
                if (Step == 0)
                {
                    if (aligned) Step = 1;
                    Ticks = 40;
                }
                else if (--Ticks == 0) Begin(LowerAction.Drop);
                break;
            case LowerAction.Drop:
                Drop();
                break;
            case LowerAction.Fill:
                if (Step == 0)
                {
                    Ticks = 2;
                    Step = 1;
                }
                else if (--Ticks == 0)
                {
                    Ticks = 2;
                    if (Health < 32) Health++;
                    else
                    {
                        Begin(LowerAction.Pause);
                        Ready = true;
                    }
                }
                break;
            case LowerAction.Pause:
                if (Step == 0)
                {
                    Ticks = 120;
                    Step = 1;
                }
                else if (--Ticks == 0) Begin(LowerAction.Traverse);
                break;
            case LowerAction.Traverse:
                Traverse(head, draw);
                break;
            case LowerAction.Follow:
                Follow(head);
                break;
            case LowerAction.Meet:
                Meet();
                break;
        }
        // $88:C002..C013 resolve X before the terrain correction.
        ContactPosition = Position;
        if (IgnoreTerrain || Filling) return;
        var result = X1EnemyTerrain.Resolve(Position, previousX, previousY, (short)Upward,
            Action == LowerAction.Align ? (byte)0 : (byte)64, airborne, false, Terrain, sample);
        Set(result.Origin);
        contact = result.Contact;
        airborne = result.Airborne;
    }

    private void Drop()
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
                if (ContactFloor)
                {
                    Shake = true;
                    if (Rebound())
                    {
                        Step = 4;
                        Ticks = 30;
                    }
                }
                // Unlike the head, the platform integrates once more
                // even on the last bounce.
                Fall();
                break;
            case 4:
                if (--Ticks == 0) Begin(LowerAction.Fill);
                break;
        }
    }

    private void Traverse(DRexHeadControl head, Func<int> draw)
    {
        if (Step == 0)
        {
            int speed = (draw() & 15) < 4 ? 512 : 320;
            if (head.Health < 16) speed += 512;
            Horizontal = PixelsX < Left + 128 ? speed : -speed;
            Step = 2;
        }
        else if (Step == 2)
        {
            if (head.Action == HeadAction.Slam) Begin(LowerAction.Follow);
            else if (head.Action == HeadAction.Meet) Begin(LowerAction.Meet);
            else
            {
                if ((contact & 3) != 0)
                {
                    Step = 4;
                    Ticks = 40;
                    Slam = true;
                }
                MoveX();
            }
        }
        else if (--Ticks == 0) Step = 0;
    }

    private void Follow(DRexHeadControl head)
    {
        if (Step == 0)
        {
            Horizontal = head.PixelsX >= PixelsX ? 256 : -256;
            Step = 2;
        }
        else if (Step == 2)
        {
            if (System.Math.Abs(head.PixelsX - PixelsX) < 2) Step = 4;
            MoveX();
        }
        else
        {
            // $88:C201 copies only the integer X low byte.
            SnapX((PixelsX & ~255) | (head.PixelsX & 255));
            if (Release) Begin(LowerAction.Traverse);
        }
    }

    private void Meet()
    {
        switch (Step)
        {
            case 0:
                Horizontal = PixelsX <= MeetingX ? 384 : -384;
                onTarget = false;
                Step = 2;
                break;
            case 2:
                if (System.Math.Abs(PixelsX - MeetingX) >= 2) MoveX();
                else
                {
                    SnapX(MeetingX);
                    onTarget = true;
                    Step = 4;
                }
                break;
            case 4:
                if (BothReady)
                {
                    Step = 6;
                    Ticks = 120;
                }
                break;
            case 6:
                if (--Ticks == 0) Step = 8;
                break;
            case 8:
                if (HeadDeparted) Begin(LowerAction.Traverse);
                break;
        }
    }

    internal void ResetMeeting() => onTarget = HeadOnTarget = false;
    internal bool BothReady => onTarget && HeadOnTarget;
    internal bool LowerOnTarget => onTarget;

    private void End()
    {
        switch (EndStep)
        {
            case 0:
                EndStep = 6;
                Ticks = 48;
                break;
            case 6:
                if (--Ticks == 0)
                {
                    Ticks = 255;
                    EndStep = 2;
                }
                break;
            case 2:
                if (--Ticks == 0) EndStep = 4;
                break;
            case 4:
                if (Release) Phase = DRexPhase.Gone;
                break;
        }
    }
}
