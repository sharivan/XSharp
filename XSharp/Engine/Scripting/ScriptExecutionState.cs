using System.Collections.Generic;
using System.Text.Json;
using XSharp.Scripting;
using XSharp.Serialization;

namespace XSharp.Engine.Scripting;

/// <summary>Entity-owned save payload. The serializer never traverses interpreter internals or API delegates.</summary>
internal sealed class ScriptExecutionState : ISerializable
{
    private string saved;
    private string library;
    private Dictionary<string, EngineScriptService.Asset> sources;
    internal ScriptSession Session;
    public void Serialize(ISerializer serializer)
    {
        serializer.WriteString(Session?.CaptureSnapshot() ?? saved);
        serializer.WriteString(library);
    }
    public void Deserialize(ISerializer serializer)
    {
        saved = serializer.ReadString();
        library = serializer.ReadString();
        Session = null;
        sources = null;
    }
    internal void CaptureLibrary(EngineScriptService service)
    {
        library ??= service.CaptureLibrary();
    }

    internal EngineScriptService.Asset GetAsset(string id)
    {
        sources ??= JsonSerializer.Deserialize<Dictionary<string, EngineScriptService.Asset>>(library);
        return sources.TryGetValue(id, out var asset) ? asset : throw new ScriptException($"Script '{id}' was not precached in this scope's library.");
    }
    internal ScriptSession Bind(ScriptLanguages languages, ScriptApi api)
    {
        if (Session == null && saved != null)
        {
            Session = ScriptSession.Restore(saved, languages, api);
            saved = null;
        }
        return Session;
    }
}
