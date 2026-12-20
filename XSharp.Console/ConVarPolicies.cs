namespace XSharp.CommandConsole;

public sealed partial class DeveloperConsole
{
    private string? mapIdentity;
    public string? MapIdentity => mapIdentity;
    /// <summary>Trusted host identity. Local single-player consoles are administrators.
    /// Hosts must assign this from their authenticated session, never from command text.</summary>
    public bool Administrator { get; set; } = true;
    private bool CurrentAdministrator => Administrator && (!executing || executingAdministrator);
    private bool CanRead(ConVar variable) => variable.ReadAccess == ConVarAccess.Anyone || CurrentAdministrator;
    private bool CanWrite(ConVar variable) => variable.WriteAccess == ConVarAccess.Anyone || CurrentAdministrator;
    private void RequireRead(ConVar variable)
    {
        if (!CanRead(variable)) throw new ConsoleCommandException($"Administrator read access required for {variable.Name}.");
    }
    private void SetVariable(ConVar variable, string text) => variable.Set(text, Cheats, administrator: CurrentAdministrator);

    /// <summary>Permission-aware access for scripting and other user-facing adapters.</summary>
    public string ReadVariable(string name)
    {
        if (!variables.TryGetValue(name, out var variable)) throw new ConsoleCommandException("Unknown convar.");
        RequireRead(variable);
        return variable.String;
    }
    /// <summary>Applies variable access/type/cheat policy. Console command authorization
    /// and replay recording remain owned by the calling command or simulation adapter.</summary>
    public void WriteVariable(string name, string text)
    {
        if (!variables.TryGetValue(name, out var variable)) throw new ConsoleCommandException("Unknown convar.");
        SetVariable(variable, text);
    }

    /// <summary>Called before the new map creates its entities. The first map keeps
    /// startup overrides, and a checkpoint respawn in the same map is not a map change.</summary>
    public void BeginMap(string identity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identity);
        if (mapIdentity != null && !StringComparer.Ordinal.Equals(mapIdentity, identity))
            foreach (var variable in variables.Values.Where(v => v.Persistence == ConVarPersistence.None && !v.Flags.HasFlag(ConFlags.ReadOnly)).ToArray())
                try { variable.Set(variable.DefaultValue, force: true); }
                catch (Exception error) { Print($"Resetting {variable.Name}: {error.Message}", ConsoleLineKind.Warning); }
        mapIdentity = identity;
    }
}
