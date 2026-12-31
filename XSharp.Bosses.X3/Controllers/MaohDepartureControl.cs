using XSharp.Enemies.Common.Native;
using XSharp.Engine.Collision;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 $03:AEF9, fixed record $0CC8, phase six. The end of
/// the body countdown only activates this record. $03:AFB6 posts victory.</summary>
[XSharp.Serialization.Serializable]
public sealed class MaohDepartureControl
{
    public enum Step : byte { Start, Drop = 2, Land = 4, Talk = 6, Stand = 8, Prepare = 10, Beam = 12, Leave = 14, Done }
    public const int Scripts = 0x3FCC74;
    private static readonly Vector Speed = new(0, FixedSingle.FromSubpixels(0xAA6));
    // Second descriptor at $06:B413. The first describes damage.
    private static readonly Box Terrain = ((0, 3), (-6, -21), (6, 21));
    private NativeSpriteAnimation animation = new();
    public Step Phase { get; private set; }
    public Vector Origin { get; private set; }
    public int Wait { get; private set; }
    public bool Right { get; private set; }
    public bool Submitted { get; private set; }
    public byte Image => animation.Frame;
    public byte Remaining => animation.Remaining;
    public byte Flags => animation.Flags;
    public byte Cue { get; private set; }
    public bool RequestMessage { get; private set; }

    public void Advance(Layout layout, Vector camera, int pilotX, bool printing, bool speaking, Func<int, bool, int> read)
    {
        Cue = 0;
        RequestMessage = false;
        switch (Phase)
        {
            case Step.Start:
                Right = pilotX - camera.X.Floor() >= 128;
                Origin = (pilotX + (Right ? -48 : 48), camera.Y.Floor() - 32);
                Wait = 7;
                Cue = 0x10;
                Select(Step.Drop, 0x7D);
                break;
            case Step.Drop:
                if (Wait != 0)
                {
                    Origin += Speed;
                    Wait--;
                }
                else
                {
                    var step = X3ProjectileTerrain.ProbeBothAxes(layout, Origin, Speed, Terrain, 8);
                    Origin = step.Position;
                    if ((step.Flags & 4) != 0)
                    {
                        Select(Step.Land, 0x7E);
                        break;
                    }
                }
                Next();
                break;
            case Step.Land:
                if ((Flags & 128) == 0) Next();
                else
                {
                    RequestMessage = true;
                    Wait = 60;
                    Select(Step.Talk, 0x87);
                }
                break;
            case Step.Talk:
                if (!printing) Select(Step.Stand, 0x50);
                else if (speaking || Flags != 0) Next();
                break;
            case Step.Stand:
                if (--Wait != 0) Next();
                else
                {
                    Cue = 0x11;
                    Select(Step.Prepare, 0x7F);
                }
                break;
            case Step.Prepare:
                if ((Flags & 128) == 0) Next();
                else
                {
                    Cue = 0x10;
                    Select(Step.Beam, 0x7D);
                }
                break;
            case Step.Beam:
                // $03:A9FA tests the previous submission after moving.
                Origin -= Speed;
                if (!Submitted) Phase = Step.Leave;
                break;
            case Step.Leave:
                Phase = Step.Done;
                return;
            case Step.Done:
                return;
        }
        Submitted = (uint)(Origin.X.Floor() - camera.X.Floor() + 32) < 320 &&
            (uint)(Origin.Y.Floor() - camera.Y.Floor() + 32) < 288;
        void Next() => animation.Advance(0x3F0000, read);
        void Select(Step step, int selector)
        {
            Phase = step;
            animation.Set(Scripts, selector, read);
        }
    }
}
