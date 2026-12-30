using XSharp.Engine.Collision;

namespace XSharp.Bosses.X2;

/// <summary>Stage 05, type 3 $67. $2A:DF28 visits the body after its
/// projectile slots and before the dialogue task.</summary>
[XSharp.Serialization.Serializable]
public sealed partial class X2NeoSigmaControl
{
    public enum Phase
    {
        Waiting, Load, Darken, Descent, Settle, Walk, Pause, Light, Assemble, Project,
        Converge, Speak, Message, Laugh, Draw, Extend, Claws, Gauge, Fight, Defeat, Reload, Replace
    }

    public readonly record struct Input(int PlayerX, int PlayerY, bool Grounded, Func<int, int, CollisionData> MaterialAt)
    {
        public bool GraphicsBusy { get; init; }
        public bool PlayerReady { get; init; }
        public bool MessageOpen { get; init; }
        public bool Printing { get; init; }
        public int Clock { get; init; }
        public Func<byte>? Random { get; init; }
        public byte Mouth { get; init; }
    }

    public struct Output
    {
        public bool Load, Seal, Align, Release, DrawClaws;
        public int? Trail, Projection, Weapon;
        public int? ColorStep, Pair;
        public byte? Message, Music, Sound;
    }

    public Phase State { get; private set; }
    public int Timer { get; private set; }
    public int X256 { get; private set; } = 3712 << 8;
    public int Y256 { get; private set; } = 2048 << 8;
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public bool Right { get; private set; }
    public int Health { get; private set; }
    public int Pair { get; private set; }
    public int Pending { get; private set; }
    public X2HunterAnimation.Cursor Cursor { get; private set; }
    private int colorStep;
    private bool clawsReady;

    // $2A:EC3F and $2A:EA7D acknowledge different requests through $1F60.
    public void Arrive()
    {
        if (State == Phase.Converge && Pending > 0) Pending--;
    }

    public void EndExplosion()
    {
        if (State == Phase.Defeat) State = Phase.Reload;
    }

    public void ClawsExtended()
    {
        if (State == Phase.Claws) clawsReady = true;
    }

    public Output Advance(Input input, X2HunterAnimation bank)
    {
        Output result = default;
        switch (State)
        {
            case Phase.Waiting:
                result.Load = true;
                State = Phase.Load;
                break;
            case Phase.Load:
                if (!input.GraphicsBusy) State = Phase.Darken;
                break;
            case Phase.Darken:
                result.ColorStep = 0;
                State = Phase.Descent;
                break;
            case Phase.Descent:
                if (!input.Grounded) break;
                result.Seal = true;
                X256 = 3776 << 8;
                Y256 = 3487 << 8;
                Timer = 30;
                State = Phase.Settle;
                break;
            case Phase.Settle:
                // $2A:DFEE tests zero before decrement. Check support again
                // when issuing the walk, even if X has already touched down.
                if (Timer != 0) { Timer--; break; }
                if (!input.Grounded) break;
                result.Align = true;
                State = Phase.Walk;
                break;
            case Phase.Walk:
                if (!input.PlayerReady) break;
                Timer = 30;
                State = Phase.Pause;
                break;
            case Phase.Pause:
                if (--Timer != 0) break;
                Timer = 15;
                State = Phase.Light;
                break;
            case Phase.Light:
                if (--Timer != 0) break;
                Timer = 15;
                result.ColorStep = colorStep++;
                if (colorStep == 5) State = Phase.Assemble;
                break;
            case Phase.Assemble:
                Cursor = bank.Select(0);
                // $2A:E06E selects the prepared effect bank through $00:849D.
                result.Music = 0x2D;
                State = Phase.Project;
                break;
            case Phase.Project:
                result.Pair = Pair;
                Pending = 2;
                State = Phase.Converge;
                break;
            case Phase.Converge:
                if (Pending == 0) State = ++Pair == 13 ? Phase.Speak : Phase.Project;
                break;
            case Phase.Speak:
                Cursor = bank.Select(17);
                result.Message = 0x35;
                State = Phase.Message;
                break;
            case Phase.Message:
                if (!input.Printing && input.Mouth == 1) Cursor = bank.Advance(Cursor);
                if (input.MessageOpen) break;
                Cursor = bank.Select(1);
                Timer = 60;
                State = Phase.Laugh;
                break;
            case Phase.Laugh:
                Cursor = bank.Advance(Cursor);
                if (--Timer == 0) State = Phase.Draw;
                break;
            case Phase.Draw:
                Cursor = bank.Select(2);
                State = Phase.Extend;
                break;
            case Phase.Extend:
                Cursor = bank.Advance(Cursor);
                if (!Cursor.Marker) break;
                result.Sound = 0x7A;
                result.DrawClaws = true;
                State = Phase.Claws;
                break;
            case Phase.Claws:
                if (!clawsReady) break;
                Timer = 30;
                State = Phase.Gauge;
                break;
            case Phase.Gauge:
                if (--Timer != 0) break;
                Timer = 2;
                if (Health < 32) Health++;
                else
                {
                    result.Release = true;
                    State = Phase.Fight;
                }
                break;
            case Phase.Fight:
                AdvanceFight(input, bank, ref result);
                break;
            case Phase.Reload:
                result.Load = true;
                State = Phase.Replace;
                break;
        }
        return result;
    }
}
