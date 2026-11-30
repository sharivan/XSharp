using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Loaders;

namespace XSharp.Scripting.Lua;

/// <summary>Lua 5.2, with no CLR binding, filesystem, process, network, clock, loader or implicit RNG.</summary>
public sealed class LuaScriptLanguage : IScriptLanguage
{
    public string Id => "lua";
    public string CompatibilityId => "moonsharp-2.0-xsharp-1";
    public IScriptRuntime Create(Func<string, IReadOnlyList<ScriptValue>, ScriptValue> callApi, ScriptLimits limits)
    {
        return new Runtime(callApi, limits, []);
    }

    public IScriptRuntime Create(Func<string, IReadOnlyList<ScriptValue>, ScriptValue> callApi, ScriptLimits limits, IReadOnlyCollection<string> functions)
    {
        return new Runtime(callApi, limits, functions);
    }

    private sealed class NoLoader : ScriptLoaderBase
    {
        public override object LoadFile(string file, Table globalContext)
        {
            throw new ScriptRuntimeException("Script file loading is disabled.");
        }

        public override bool ScriptFileExists(string name)
        {
            return false;
        }
    }

    private sealed class Runtime : IScriptRuntime
    {
        private readonly Script script;
        private readonly ScriptLimits limits;
        internal Runtime(Func<string, IReadOnlyList<ScriptValue>, ScriptValue> callApi, ScriptLimits limits, IReadOnlyCollection<string> functions)
        {
            this.limits = limits;
            script = new Script(CoreModules.Basic | CoreModules.TableIterators | CoreModules.Math | CoreModules.Bit32);
            script.Options.ScriptLoader = new NoLoader();
            script.Options.DebugPrint = _ => { };
            // These depend on process identity or introduce unjournaled state / unbounded native operations.
            foreach (string name in new[] { "collectgarbage", "print", "tostring", "load", "loadfile", "dofile", "require", "package", "_MOONSHARP" })
                script.Globals.Set(name, DynValue.Nil);
            script.Globals.Get("math").Table.Set("random", DynValue.Nil);
            script.Globals.Get("math").Table.Set("randomseed", DynValue.Nil);
            var engine = new Table(script);
            engine.Set("call", DynValue.NewCallback((_, args) =>
            {
                if (args.Count < 1 || args[0].Type != DataType.String)
                    throw new ScriptRuntimeException("engine.call requires an API name.");
                var values = new ScriptValue[args.Count - 1];
                for (int i = 0; i < values.Length; i++)
                    values[i] = FromLua(args[i + 1]);
                try
                {
                    return ToLua(callApi(args[0].String, values));
                }
                catch (Exception ex) { throw new ScriptRuntimeException(ex.Message); }
            }));
            foreach (string name in functions)
            {
                if (name == "call")
                    continue; // Preserve the existing dispatcher, including an API literally named call.
                var method = DynValue.NewCallback((_, args) =>
                {
                    var values = new ScriptValue[args.Count];
                    for (int i = 0; i < values.Length; i++)
                        values[i] = FromLua(args[i]);
                    try
                    {
                        return ToLua(callApi(name, values));
                    }
                    catch (Exception error) { throw new ScriptRuntimeException(error.Message); }
                });
                engine.Set(name, method);
                string alias = string.Concat(name.Split('_').Select(part => part.Length == 0 ? "" : char.ToUpperInvariant(part[0]) + part[1..]));
                if (alias != "Call" && engine.Get(alias).IsNil() && !functions.Contains(alias))
                    engine.Set(alias, method);
            }
            script.Globals.Set("engine", DynValue.NewTable(engine));
        }

        public void ValidateSource(string source, string name)
        {
            script.LoadString(source, null, name);
        }

        public void Execute(string source, string name)
        {
            Run(script.LoadString(source, null, name), []);
        }

        public bool HasFunction(string name)
        {
            return script.Globals.Get(name).Type == DataType.Function;
        }

        public ScriptValue Call(string name, IReadOnlyList<ScriptValue> arguments)
        {
            if (!HasFunction(name))
                throw new ScriptException($"Lua function '{name}' is missing.");
            return FromLua(Run(script.Globals.Get(name), arguments.Select(ToLua).ToArray()));
        }
        private DynValue Run(DynValue function, DynValue[] args)
        {
            var coroutine = script.CreateCoroutine(function).Coroutine;
            coroutine.AutoYieldCounter = limits.InstructionsPerCall;
            var result = coroutine.Resume(args);
            if (coroutine.State != CoroutineState.Dead)
                throw new ScriptException("Lua instruction limit exceeded; callback was terminated.");
            return result;
        }
        private static ScriptValue FromLua(DynValue value)
        {
            return value.Type switch
            {
                DataType.Nil or DataType.Void => ScriptValue.Nil,
                DataType.Number => ScriptValue.From(value.Number),
                DataType.String => ScriptValue.From(value.String),
                DataType.Boolean => ScriptValue.From(value.Boolean),
                _ => throw new ScriptException("Only nil, numbers, strings and booleans may cross the script API.")
            };
        }

        private static DynValue ToLua(ScriptValue value)
        {
            return value.Kind switch
            {
                ScriptValueKind.Nil => DynValue.Nil,
                ScriptValueKind.Number => DynValue.NewNumber(value.Number),
                ScriptValueKind.String => DynValue.NewString(value.Text),
                ScriptValueKind.Boolean => DynValue.NewBoolean(value.Boolean),
                _ => throw new ScriptException("Invalid script value.")
            };
        }

        public void Dispose()
        {
        }
    }
}
