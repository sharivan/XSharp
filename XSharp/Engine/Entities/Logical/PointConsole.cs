namespace XSharp.Engine.Entities.Logical;

/// <summary>Mapper-facing diagnostic sink: wire another entity's output to Print, Log, Warning or Error.</summary>
[Entity("point_console")]
public class PointConsole : LogicalEntity
{
    [Property] public string Message { get; set; } = "";
    [Property]
    public EngineLogSeverity Severity
    {
        get; set;
    }
    [Output] public event EntityEvent OnLogged;
    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckTouchingEntities = false;
    }
    [Input]
    public void SetMessage(string message)
    {
        Message = message;
    }

    [Input]
    public void Print()
    {
        Emit(Severity, Message);
    }

    [Input]
    public void Log(string message)
    {
        Emit(EngineLogSeverity.Information, message);
    }

    [Input]
    public void Warning(string message)
    {
        Emit(EngineLogSeverity.Warning, message);
    }

    [Input]
    public void Error(string message)
    {
        Emit(EngineLogSeverity.Error, message);
    }

    private void Emit(EngineLogSeverity severity, string message)
    {
        if (!Enabled)
            return;
        Engine.WriteLog(severity, message ?? "", TargetName ?? "point_console");
        OnLogged?.Invoke(this);
    }
}
