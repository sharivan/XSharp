namespace XSharp.Engine.Entities.Logical;

public delegate void LogicalGateEvent(LogicalGate source);
public delegate void LogicalGateValueEvent(LogicalGate source, bool value);

[Entity("logic_gate")]
public class LogicalGate : LogicalEntity
{
    private LogicalGateMode mode = LogicalGateMode.AND;
    private bool inValueA = false;
    private bool inValueB = false;

    [Output]
    public event LogicalGateEvent OnResultTrue;

    [Output]
    public event LogicalGateEvent OnResultFalse;

    [Output]
    public event LogicalGateValueEvent OutValue;

    // Applying a map definition must not fire intermediate values while wiring the pins.
    [Property]
    public LogicalGateMode Mode
    {
        get => mode;
        set { mode = value; Eval(); }
    }

    [Property]
    public bool InValueA
    {
        get => inValueA;
        set { inValueA = value; Eval(); }
    }

    [Property]
    public bool InValueB
    {
        get => inValueB;
        set { inValueB = value; Eval(); }
    }

    [Property]
    public bool Result
    {
        get;
        private set;
    } = false;

    public LogicalGate()
    {
    }

    private bool Eval()
    {
        switch (Mode)
        {
            case LogicalGateMode.AND:
                Result = inValueA && inValueB;
                break;

            case LogicalGateMode.OR:
                Result = inValueA || inValueB;
                break;

            case LogicalGateMode.NOT:
                Result = !inValueA;
                break;

            case LogicalGateMode.NAND:
                Result = !(inValueA && inValueB);
                break;

            case LogicalGateMode.NOR:
                Result = !(inValueA || inValueB);
                break;

            case LogicalGateMode.XOR:
                Result = inValueA ^ inValueB;
                break;

            case LogicalGateMode.XNOR:
                Result = !(inValueA ^ inValueB);
                break;
        }

        return Result;
    }

    private void EvalTest()
    {
        Eval();

        if (Result)
            OnResultTrue?.Invoke(this);
        else
            OnResultFalse?.Invoke(this);
    }

    [Input]
    public void SetMode(LogicalGateMode type)
    {
        if (!Enabled)
            return;

        mode = type;
        EvalTest();
    }

    [Input]
    public void SetValueA(bool value)
    {
        if (!Enabled)
            return;

        inValueA = value;
        EvalTest();
    }

    [Input]
    public void SetValueB(bool value)
    {
        if (!Enabled)
            return;

        inValueB = value;
        EvalTest();
    }

    [Input]
    public ThreeStateResult GetValue()
    {
        if (!Enabled)
            return ThreeStateResult.UNDEFINED;

        OutValue?.Invoke(this, Result);
        return Result ? ThreeStateResult.TRUE : ThreeStateResult.FALSE;
    }
}