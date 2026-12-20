using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Scripting;
using XSharp.Scripting.Lua;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>Language adapters and explicitly precached sources; independent of rendering and audio backends.</summary>
    public EngineScriptService Scripts { get; } = new();

    public void PrecacheScript(string id, string source, string language = "lua")
    {
        RequireAssetPrecache("script:" + id);
        Scripts.Precache(id, source, language);
    }

    /// <summary>Host-only source file loading, restricted to the level precache window.</summary>
    public void PrecacheScriptFile(string id, string path, string language = "lua")
    {
        RequireAssetPrecache("script-file:" + id);
        using var stream = File.OpenRead(path);
        PrecacheScript(id, ScriptSourceFile.Read(stream, Scripts.Limits.SourceCharacters), language);
    }

    /// <summary>Trusted host event dispatch to opted-in level scopes; missing optional callbacks are ignored.</summary>
    public void DispatchLevelScriptEvent(string function, params ScriptValue[] arguments)
    {
        foreach (var script in Entities.OfType<LogicScript>().Where(e => (e.Alive || e.Spawning) && !e.MarkedToRemove).ToArray())
            script.DispatchLevelEvent(function, arguments);
    }

    /// <summary>Create during level loading. Scripts start in the first ordinary controller update.</summary>
    public LogicScript AddLogicScript(string scriptId, string targetName = null)
    {
        var asset = Scripts.Get(scriptId);
        LogicScript entity = Entities.Create<LogicScript>(new
        {
            ScriptId = scriptId,
            Language = asset.Language,
            Source = asset.Source
        });
        if (targetName != null)
            entity.TargetName = targetName;
        entity.Spawn();
        return entity;
    }
}

/// <summary>Trusted registration surface. A script only sees the API produced for its own LogicScript.</summary>
public sealed class EngineScriptService
{
    public sealed record Asset(string Language, string Source);
    public ScriptLanguages Languages { get; } = new();
    public ScriptLimits Limits { get; set; } = new();
    private readonly Dictionary<string, Asset> assets = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Func<LogicScript, IReadOnlyList<ScriptValue>, ScriptValue>> bindings = new(StringComparer.Ordinal);

    public EngineScriptService() => Languages.Register(new LuaScriptLanguage());

    public void RegisterApi(string name, Func<LogicScript, IReadOnlyList<ScriptValue>, ScriptValue> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        bindings.Add(name, function);
    }

    internal void Precache(string id, string source, string language)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(source);
        if (source.Length > Limits.SourceCharacters)
            throw new ScriptException("Script source limit exceeded.");
        using var runtime = Languages.Get(language).Create((_, _) => throw new ScriptException("API unavailable during compilation."), Limits);
        runtime.ValidateSource(source, id);
        assets[id] = new(language, source);
    }
    public Asset Get(string id)
    {
        return assets.TryGetValue(id, out var asset) ? asset : throw new ScriptException($"Script '{id}' was not precached.");
    }

    internal string CaptureLibrary()
    {
        return JsonSerializer.Serialize(assets);
    }

    internal void ClearLevelAssets()
    {
        assets.Clear();
    }

    internal ScriptApi CreateApi(LogicScript self)
    {
        var api = new ScriptApi();
        var engine = Entity.Engine;
        api.Register("frame", a => { Count(a, 0); return ScriptValue.From(engine.EntityLifecycleFrame(self)); });
        api.Register("log", a => { Count(a, 1); engine.Log(a[0].AsString(), self.TargetName ?? self.ScriptId ?? "logic_script"); return ScriptValue.Nil; });
        api.Register("log_warning", a => { Count(a, 1); engine.LogWarning(a[0].AsString(), self.TargetName ?? self.ScriptId ?? "logic_script"); return ScriptValue.Nil; });
        api.Register("log_error", a => { Count(a, 1); engine.LogError(a[0].AsString(), self.TargetName ?? self.ScriptId ?? "logic_script"); return ScriptValue.Nil; });
        api.Register("convar_get", a =>
        {
            Count(a, 1);
            return engine.Console.Variables.TryGetValue(a[0].AsString(), out var variable)
                ? ScriptValue.From(engine.Console.ReadVariable(variable.Name)) : ScriptValue.Nil;
        });
        api.Register("convar_set", a =>
        {
            Count(a, 2);
            string name = a[0].AsString();
            if (name.Equals("sv_cheats", StringComparison.OrdinalIgnoreCase))
                throw new ScriptException("Scripts cannot enable sv_cheats.");
            if (!engine.Console.Variables.TryGetValue(name, out var variable))
                throw new ScriptException("Console variable is not defined.");
            engine.Console.WriteVariable(variable.Name, a[1].AsString());
            return ScriptValue.Nil;
        });
        api.Register("random_int", a =>
        {
            Count(a, 1);
            int max = a[0].AsInt();
            if (max <= 0)
                throw new ScriptException("random_int maximum must be positive.");
            return ScriptValue.From(engine.EntityRandom(self).NextInt((uint) max));
        });
        api.Register("entity_exists", a => { Count(a, 1); return ScriptValue.From(Find(a[0].AsString()) != null); });
        api.Register("entity_x", a => { Count(a, 1); return ScriptValue.From((double) Require(a[0].AsString()).Origin.X); });
        api.Register("entity_y", a => { Count(a, 1); return ScriptValue.From((double) Require(a[0].AsString()).Origin.Y); });
        api.Register("set_position", a =>
        {
            Count(a, 3);
            double x = a[1].AsNumber(), y = a[2].AsNumber();
            if (System.Math.Abs(x) > 1_000_000 || System.Math.Abs(y) > 1_000_000)
                throw new ScriptException("Position outside engine range.");
            Require(a[0].AsString()).Origin = (x, y);
            return ScriptValue.Nil;
        });
        api.Register("set_enabled", a =>
        {
            Count(a, 2);
            if (Require(a[0].AsString()) is not IEnableDisable target)
                throw new ScriptException("Entity does not support enable/disable.");
            target.Enabled = a[1].AsBoolean();
            return ScriptValue.Nil;
        });
        api.Register("kill", a => { Count(a, 1); Require(a[0].AsString()).Kill(); return ScriptValue.Nil; });
        api.Register("fire_input", a =>
        {
            if (a.Count < 2 || a.Count > 4)
                throw new ScriptException("fire_input(target, input [, value [, delay]])");
            // Strings, numbers and booleans all use the same declared input conversion as level I/O.
            var value = a.Count < 3 ? EntityIOValue.Void : ToIOValue(a[2]);
            double delay = a.Count == 4 ? a[3].AsNumber() : 0;
            engine.EntityOutputs.EnqueueInput(a[0].AsString(), a[1].AsString(), value, delay, Context().ForOutput(self));
            return ScriptValue.Nil;
        });
        api.Register("schedule", a =>
        {
            Count(a, 2);
            self.Schedule(a[0].AsString(), a[1].AsInt());
            return ScriptValue.Nil;
        });
        api.Register("scene_columns", a => { Count(a, 0); return ScriptValue.From(engine.World.ForegroundLayout.SceneColCount); });
        api.Register("set_foreground_map", a =>
        {
            Count(a, 3);
            int x = a[0].AsInt(), y = a[1].AsInt(), map = a[2].AsInt();
            var layout = engine.World.ForegroundLayout;
            if (x < 0 || y < 0 || x >= layout.SceneColCount * Consts.SCENE_SIZE || y >= layout.SceneRowCount * Consts.SCENE_SIZE)
                throw new ScriptException("Map edit lies outside the level.");
            layout.SetMapLocal(new Vector(x, y), engine.ResolveLevelMap("ForegroundTilemap", map));
            return ScriptValue.Nil;
        });
        api.Register("play_sound", a => { Count(a, 2); int channel = a[0].AsInt(); if (channel < 0 || channel >= 4) throw new ScriptException("Invalid sound channel."); engine.PlaySound(channel, a[1].AsString()); return ScriptValue.Nil; });
        api.Register("play_music", a => { Count(a, 3); engine.PlayOST(a[0].AsString(), a[1].AsNumber(), a[2].AsNumber()); return ScriptValue.Nil; });
        api.Register("sound_input", a =>
        {
            if (a.Count is < 2 or > 3)
                throw new ScriptException("Expected emitter name, input and optional value.");
            string input = a[1].AsString();
            Count(a, input is "Volume" or "FadeIn" or "FadeOut" ? 3 : 2);
            if (Require(a[0].AsString()) is not AmbientGeneric sound)
                throw new ScriptException("Entity is not an ambient sound emitter.");
            switch (input)
            {
                case "Volume":
                    sound.SetVolume((float)a[2].AsNumber());
                    break;
                case "FadeIn":
                    sound.FadeIn((float)a[2].AsNumber());
                    break;
                case "FadeOut":
                    sound.FadeOut((float)a[2].AsNumber());
                    break;
                case "PlaySound":
                    sound.PlaySound();
                    break;
                case "StopSound":
                    sound.StopSound();
                    break;
                case "ToggleSound":
                    sound.ToggleSound();
                    break;
                default:
                    throw new ScriptException("Sound input is not exposed.");
            }
            return ScriptValue.Nil;
        });
        foreach (var pair in bindings)
            api.Register(pair.Key, a => pair.Value(self, a));
        return api;

        EntityIOContext Context() => engine.EntityOutputs.CurrentContext.WithSelf(self);
        Entity Find(string target) => engine.EntityOutputs.Selector.FindAll(target, Context()).FirstOrDefault(e => e.Alive || e.Spawning || ReferenceEquals(e, self));
        Entity Require(string target) => Find(target) ?? throw new ScriptException($"Entity '{target}' was not found.");
    }

    private static EntityIOValue ToIOValue(ScriptValue value)
    {
        return value.Kind switch
        {
            ScriptValueKind.Nil => EntityIOValue.Null,
            ScriptValueKind.String => EntityIOValue.FromText(value.AsString()),
            ScriptValueKind.Boolean => EntityIOValue.FromJson(JsonSerializer.Serialize(value.AsBoolean())),
            ScriptValueKind.Number => EntityIOValue.FromJson(JsonSerializer.Serialize(value.AsNumber())),
            _ => throw new ScriptException("Unsupported fire_input value.")
        };
    }

    private static void Count(IReadOnlyList<ScriptValue> args, int count)
    {
        if (args.Count != count)
            throw new ScriptException($"Expected {count} arguments, received {args.Count}.");
    }
}
