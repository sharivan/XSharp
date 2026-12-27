using XSharp.Engine.Collision;
using Motion = XSharp.Bosses.X2.ViolenFlail.Motion;

namespace XSharp.Bosses.X2;

/// <summary>Stage 09, $29:A295. Positions are signed 8.8 world coordinates
/// with positive speed upward. The initial room has a different block cycle
/// and no roaming Hunter assignment or equipment award.</summary>
[XSharp.Serialization.Serializable]
public sealed class ViolenControl
{
    public enum Phase { Entry, Falling, Landing, Opening, Fill, Fight, Lethal, Frozen, WaitForFloor, Dialogue, Defeat, Victory }
    public enum Attack : byte
    {
        Choose, Jump = 2, Drop = 4, Punch = 6, Volley = 8, Linear = 10, Arc = 12, Celebrate = 14, Blocks = 16
    }

    public readonly record struct Input(int PlayerX, int PlayerY, Func<byte> NextRandom,
        Func<int, int, CollisionData> MaterialAt)
    {
        public bool PlayerDead { get; init; }
        public bool PlayerGrounded { get; init; }
        public bool MessageOpen { get; init; }
        public Action<int>? EditMaps { get; init; }
    }

    public struct Output
    {
        public bool ShakeFloor, ChangeBlocks, HorizontalImpact, VerticalImpact;
        public bool StartFight, Freeze, Release, Message, Defeat;
        public int? Shot;
    }

    public Phase State { get; private set; }
    public Attack Action { get; private set; }
    public int Step { get; private set; }
    public int Timer { get; private set; }
    public int Remaining { get; private set; }
    public int Pattern { get; private set; } = -1;
    public int Health { get; private set; }
    public int Flash { get; private set; }
    public int Animation { get; private set; }
    public int AnimationAge { get; private set; }
    public int Pose => ViolenAnimation.Pose(Animation, AnimationAge);
    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public bool FacingRight { get; private set; }
    public bool Grounded { get; private set; }
    public bool Ceiling { get; private set; }
    public ViolenFlail Flail { get; private set; } = new();
    // The last gauge visit changes the dispatch state but does not yet
    // enter the weapon scanner. Step zero can also follow an attack.
    public bool Scanning { get; private set; }
    public int Receiver => !Scanning || Action == Attack.Blocks && Step != 0 ? 0 : Flash > 0 ? 5 : 0x1F;
    public bool Invulnerable => Receiver != 0x1F;
    private bool Marker => ViolenAnimation.Marker(Animation, AnimationAge);

    public void Enter(int eventX, int eventY)
    {
        X256 = eventX * 256;
        Y256 = (eventY - 16) * 256;
        State = Phase.Falling;
        Timer = 30;
        SetAnimation(3);
    }

    private void SetAnimation(int selector, Motion mode = Motion.Attached)
    {
        Animation = selector;
        AnimationAge = 0;
        Flail.Command(selector, mode);
    }

    private void Animate() => AnimationAge = ViolenAnimation.Advance(Animation, AnimationAge);

    public Output Advance(Input input)
    {
        Output output = default;
        Scanning = State == Phase.Fight;
        switch (State)
        {
            case Phase.Falling:
                Fall(input, Timer == 0);
                if (Timer > 0) Timer--;
                if (Grounded)
                {
                    State = Phase.Landing;
                    SetAnimation(2);
                    output.ShakeFloor = true;
                }
                break;
            case Phase.Landing:
                if (Marker) State = Phase.Opening;
                Animate();
                break;
            case Phase.Opening:
                if (Marker)
                {
                    State = Phase.Fill;
                    Timer = 2;
                }
                Animate();
                break;
            case Phase.Fill:
                if (--Timer == 0)
                {
                    Timer = 2;
                    if (Health == 32)
                    {
                        State = Phase.Fight;
                        Begin(Attack.Blocks);
                        output.StartFight = true;
                    }
                    else Health++;
                }
                break;
            case Phase.Fight:
                Fight(input, ref output);
                if (Flash > 0) Flash--;
                break;
            case Phase.Lethal:
                State = Phase.Frozen;
                Timer = 60;
                output.Freeze = true;
                return output;
            case Phase.Frozen:
                if (--Timer == 0)
                {
                    State = Phase.WaitForFloor;
                    output.Release = true;
                }
                return output;
            case Phase.WaitForFloor:
                if (input.PlayerGrounded)
                {
                    State = Phase.Dialogue;
                    output.Message = true;
                }
                return output;
            case Phase.Dialogue:
                if (!input.MessageOpen)
                {
                    State = Phase.Defeat;
                    output.Defeat = true;
                }
                return output;
            default:
                return output;
        }
        Flail.Advance(this, input, ref output);
        return output;
    }

    public void FinishDefeat()
    {
        if (State == Phase.Defeat) State = Phase.Victory;
    }

    public bool Strike(int damage) => !Invulnerable && ReceiveAppliedDamage(damage);

    // After the receiver selects a native damage row, protected-row
    // exceptions must also be reflected in the controller's health.
    internal bool ReceiveAppliedDamage(int damage)
    {
        if (!Scanning || damage <= 0) return false;
        Health = System.Math.Max(0, Health - damage);
        if (Health == 0)
        {
            Scanning = false;
            State = Phase.Lethal;
        }
        else
            Flash = 60;
        return true;
    }

    private void Begin(Attack next)
    {
        Action = next;
        Step = 0;
    }

    // $06:DA29. The fortress has no grounded five-shot punch in its table.
    private static ReadOnlySpan<Attack> Choices =>
    [
        Attack.Linear, Attack.Jump, Attack.Linear, Attack.Arc,
        Attack.Blocks, Attack.Linear, Attack.Arc, Attack.Linear,
        Attack.Jump, Attack.Blocks, Attack.Linear, Attack.Arc,
        Attack.Jump, Attack.Blocks, Attack.Arc, Attack.Linear
    ];

    private void Fight(Input input, ref Output output)
    {
        int oldX = X256, oldY = Y256;
        switch (Action)
        {
            case Attack.Choose:
                Begin(input.PlayerDead ? Attack.Celebrate : Choices[input.NextRandom() & 15]);
                break;
            case Attack.Jump:
                Jump(input);
                break;
            case Attack.Drop:
                Drop(ref output);
                break;
            case Attack.Volley:
                Volley(ref output);
                break;
            case Attack.Linear:
            case Attack.Arc:
                Throw(input);
                break;
            case Attack.Celebrate:
                if (Step == 0)
                {
                    Step = 1;
                    SetAnimation(1);
                }
                else Animate();
                break;
            case Attack.Blocks:
                Blocks(input, ref output);
                break;
        }
        Resolve(oldX, oldY, input);
    }

    private void Jump(Input input)
    {
        if (Step == 0)
        {
            Step = 2;
            SetAnimation(2);
        }
        else if (Step == 2)
        {
            if (!Marker) { Animate(); return; }
            Step = 4;
            FacingRight = input.PlayerX >= X;
            Horizontal = (System.Math.Abs(input.PlayerX - X) & 255) * (FacingRight ? 2 : -2);
            Upward = 0x860;
            SetAnimation(3);
        }
        else
        {
            if (Ceiling || Integrate() < 0)
                Begin((input.NextRandom() & 1) != 0 ? Attack.Drop : Attack.Volley);
        }
    }

    private void Drop(ref Output output)
    {
        if (Step == 0)
        {
            Step = 2;
            Upward = 0;
        }
        if (Step == 2)
        {
            if (Grounded)
            {
                Step = 4;
                output.ShakeFloor = true;
                SetAnimation(2);
            }
            else
            {
                Integrate();
                Upward = System.Math.Max(-1280, Upward);
            }
        }
        else
        {
            if (Marker) Begin(Attack.Choose);
            Animate();
        }
    }

    private void Volley(ref Output output)
    {
        switch (Step)
        {
            case 0:
                Step = 2;
                Timer = 10;
                SetAnimation(4);
                break;
            case 2:
                if (--Timer == 0)
                {
                    Step = 4;
                    Remaining = 10;
                    SetAnimation(5);
                }
                else Animate();
                break;
            case 4:
                if (!Marker) { Animate(); break; }
                output.Shot = Remaining + 4;
                if (--Remaining == 0)
                {
                    Begin(Attack.Drop);
                    SetAnimation(3);
                }
                else SetAnimation(5);
                break;
        }
    }

    private void Throw(Input input)
    {
        bool arc = Action == Attack.Arc;
        if (Step == 0)
        {
            Step = 2;
            Remaining = 3;
            if (arc) FacingRight = input.PlayerX >= X;
            SetAnimation(arc ? 9 : 7, arc ? Motion.ArcOut : Motion.LinearOut);
        }
        else if (!Flail.Acknowledged)
        {
            if (Step != 6) Animate();
        }
        else if (Step == 2)
        {
            Step = 4;
            SetAnimation(arc ? 10 : 8, arc ? Motion.ArcBack : Motion.LinearBack);
        }
        else if (Step == 4 && --Remaining != 0)
        {
            Step = 2;
            SetAnimation(arc ? 9 : 7, arc ? Motion.ArcRepeat : Motion.LinearRepeat);
        }
        else if (Step == 4)
        {
            Step = 6;
            SetAnimation(8, arc ? Motion.ArcRecall : Motion.LinearRecall);
        }
        else Begin(Attack.Choose);
    }

    private void Blocks(Input input, ref Output output)
    {
        switch (Step)
        {
            case 0:
                Step = 2;
                Flash = 0;
                SetAnimation(1);
                break;
            case 2:
                if (!Marker) { Animate(); break; }
                Timer = 30;
                output.ChangeBlocks = true;
                if (Pattern == -1)
                {
                    Pattern = 0;
                    Step = 6;
                }
                else
                {
                    Step = 4;
                    Animate();
                }
                break;
            case 4:
                if (--Timer != 0) { Blink(input); break; }
                output.ChangeBlocks = Grounded;
                input.EditMaps?.Invoke(Pattern + 1);
                Pattern = (Pattern + 3) % 9;
                Timer = 30;
                Step = Grounded ? 6 : 8;
                if (!Grounded)
                {
                    Upward = 0;
                    SetAnimation(3);
                }
                break;
            case 6:
                if (--Timer != 0) { Blink(input); break; }
                input.EditMaps?.Invoke(Pattern + 2);
                Begin(Grounded ? Attack.Choose : Attack.Drop);
                break;
            case 8:
                if (Grounded)
                {
                    Step = 6;
                    output.ChangeBlocks = true;
                    Timer = 30;
                    SetAnimation(0);
                }
                else Integrate();
                break;
        }
    }

    private void Blink(Input input) => input.EditMaps?.Invoke(Pattern + (Timer & 1));

    private int Integrate()
    {
        Upward -= 64;
        X256 += Horizontal;
        Y256 -= Upward;
        return Upward;
    }

    private void Fall(Input input, bool check)
    {
        int oldX = X256, oldY = Y256;
        Integrate();
        if (check) Resolve(oldX, oldY, input);
    }

    private void Resolve(int previousX, int previousY, Input input)
    {
        var contact = X2FlatTerrain.Resolve(X256, Y256, previousX, previousY, Upward, 0, 5, 15, 21, 6, input.MaterialAt);
        X256 = contact.X256;
        Y256 = contact.Y256;
        Grounded = contact.Floor;
        Ceiling = contact.Ceiling;
    }
}
