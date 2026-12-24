using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.IO;
using XSharp.Engine.Scripting;
using XSharp.Scripting;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Source-style private script scope with explicit inputs and a frame-based think/delay scheduler.</summary>
[Entity("logic_script")]
public class LogicScript : LogicalEntity
{
    [Serializable]
    private sealed class PendingCall
    {
        internal long Frame;
        internal long Order;
        internal string Function;
        internal string CallerIdentity;
        internal string ActivatorIdentity;
        internal string OutputIdentity;
    }

    private ScriptExecutionState execution;
    private List<PendingCall> pending = [];
    private long nextOrder;
    private bool initialized;

    [Property]
    public string ScriptId
    {
        get; set;
    }

    [Property]
    public string Language { get; set; } = "lua";

    [Property]
    public string Source { get; set; } = "";

    [Property]
    public string ThinkFunction { get; set; } = "Think";

    [Property]
    public bool StartEnabled { get; set; } = true;

    [Property]
    public bool ReceiveLevelEvents
    {
        get; set;
    }

    public string LastError
    {
        get; private set;
    }

    [Output] public event EntityEvent OnScriptError;

    public int PendingCallCount => pending.Count;

    private bool CanExecute => Enabled && (!Spawning || StartEnabled) && LastError == null;

    public override void Spawn()
    {
        execution?.Session?.Dispose();
        execution = new();
        pending.Clear();
        nextOrder = 0;
        initialized = false;
        LastError = null;
        base.Spawn();
    }

    protected override bool StartsEnabled => GetConfigurationValue(nameof(StartEnabled), StartEnabled);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    private ScriptSession Session()
    {
        execution ??= new();
        if (execution.Session != null)
            return execution.Session;
        execution.CaptureLibrary(Engine.Scripts);
        var session = execution.Bind(Engine.Scripts.Languages, Engine.Scripts.CreateApi(this));
        if (session != null)
            return session;
        session = new ScriptSession(Engine.Scripts.Languages.Get(Language), Engine.Scripts.CreateApi(this), Engine.Scripts.Limits);
        execution.Session = session;
        session.Execute(Source, ScriptId ?? Name ?? "logic_script");
        return session;
    }

    private void InitializeScript()
    {
        var session = Session();
        if (initialized)
            return;
        initialized = true;
        if (session.HasFunction("OnSpawn"))
            session.Call("OnSpawn");
    }

    /// <summary>Trusted C# or entity I/O entry. The called function still has only its explicit script API.</summary>
    public ScriptValue CallFunction(string function, params ScriptValue[] arguments)
    {
        if (!CanExecute)
            return ScriptValue.Nil;

        try
        {
            InitializeScript();
            return Session().Call(function, arguments);
        }
        catch (Exception ex) { Fail(ex); return ScriptValue.Nil; }
    }

    [Input]
    public void CallScriptFunction(string function)
    {
        CallFunction(function);
    }

    internal void DispatchLevelEvent(string function, ScriptValue[] arguments)
    {
        if (!ReceiveLevelEvents || !CanExecute)
            return;

        try
        {
            InitializeScript();
            if (Session().HasFunction(function))
                Session().Call(function, arguments);
        }
        catch (Exception ex) { Fail(ex); }
    }

    /// <summary>Runs a precached source in this scope. This input never reads a filesystem path.</summary>
    [Input]
    public void RunScriptFile(string id)
    {
        if (!CanExecute)
            return;

        try
        {
            InitializeScript();
            var asset = execution.GetAsset(id);
            if (!string.Equals(asset.Language, Language, StringComparison.OrdinalIgnoreCase))
                throw new ScriptException("Cannot mix languages inside one script scope.");
            Session().Execute(asset.Source, id);
        }
        catch (Exception ex) { Fail(ex); }
    }

    [Input]
    public void RunScriptCode(string code)
    {
        if (!CanExecute)
            return;

        try
        {
            InitializeScript();
            Session().Execute(code, ScriptId ?? "logic_script");
        }
        catch (Exception ex) { Fail(ex); }
    }

    internal override void OnLayoutOutputsChanged(EntityOutputSystem source, EntityOutputSystem destination)
    {
        foreach (var call in pending)
        {
            call.CallerIdentity = source.TransferIdentity(call.CallerIdentity, destination);
            call.ActivatorIdentity = source.TransferIdentity(call.ActivatorIdentity, destination);
        }
    }

    protected internal override void OnLayoutClockChanged(long previousFrame, long nextFrame)
    {
        if (previousFrame != nextFrame)
            foreach (var call in pending) call.Frame = nextFrame + System.Math.Max(1, call.Frame - previousFrame);
    }

    public void Schedule(string function, int frames)
    {
        if (frames < 0 || frames > 60 * 60 * 24 || pending.Count >= 1024)
            throw new ScriptException("Invalid or excessive scheduled script calls.");

        var io = Engine.EntityOutputs;
        var context = io.CurrentContext;

        pending.Add(new()
        {
            Function = function,
            Frame = LifecycleFrame + System.Math.Max(1, frames),
            Order = nextOrder++,
            CallerIdentity = io.CaptureEntityIdentity(context.Caller),
            ActivatorIdentity = io.CaptureEntityIdentity(context.Activator),
            OutputIdentity = context.OutputId == Guid.Empty ? null : context.OutputId.ToString("N")
        });
    }

    protected override void OnThink()
    {
        base.OnThink();

        if (!Enabled || LastError != null)
            return;

        try
        {
            InitializeScript();

            // Snapshot the due set: callbacks scheduled while executing run no earlier than the next frame.
            if (!Enabled || MarkedToRemove)
                return;

            foreach (var call in pending.Where(c => c.Frame <= LifecycleFrame).OrderBy(c => c.Frame).ThenBy(c => c.Order).ToArray())
            {
                pending.Remove(call);
                var io = Engine.EntityOutputs;
                var context = new EntityIOContext(this, io.RestoreEntityIdentity(call.ActivatorIdentity), io.RestoreEntityIdentity(call.CallerIdentity),
                    Guid.TryParseExact(call.OutputIdentity, "N", out var id) ? id : Guid.Empty);
                io.RunWithContext(context, () =>
                {
                    // Error/disable outputs belong to the scheduled input chain,
                    // before its caller/activator scope is restored by finally.
                    try { Session().Call(call.Function); }
                    catch (Exception ex) { Fail(ex); }
                });

                if (!Enabled || MarkedToRemove || LastError != null)
                    return;
            }

            if (Enabled && !string.IsNullOrEmpty(ThinkFunction) && Session().HasFunction(ThinkFunction))
                Session().Call(ThinkFunction);
        }
        catch (Exception ex) { Fail(ex); }
    }

    private void Fail(Exception ex)
    {
        LastError = ex.Message;
        Engine.LogError(LastError, TargetName ?? ScriptId ?? "logic_script");
        Disable();
        OnScriptError?.Invoke(this);
    }

    protected override void OnCleanup()
    {
        ReleaseRuntime();
        base.OnCleanup();
    }

    internal void ReleaseRuntime()
    {
        execution?.Session?.Dispose();
        execution?.Session = null;
    }
}
