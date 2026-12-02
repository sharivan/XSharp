namespace XSharp.Tools.Enemies;

/// <summary>A recovered native queue instruction. AdjacentConstant is a review hint,
/// not proof of accumulator data flow, call timing, resource context or audibility.</summary>
public sealed record NativeSoundCall(int Address, int Target, int? AdjacentConstant,
    IReadOnlyList<DecodedInstruction> Context);
public sealed record NativeSoundCode(string Game, string RomSha1, int Entry, string Coverage,
    int RecoveredInstructions, IReadOnlyList<NativeSoundCall> Calls, IReadOnlyList<string> Diagnostics);
public sealed record NativeObjectSoundCode(int ObjectId, int? Entry, NativeSoundCode? Code, string? Diagnostic)
{
    /// <summary>ObjectId is local to this dispatcher; equal IDs from different pools are unrelated.</summary>
    public string Pool { get; init; } = "enemy";
    public int? PointerTable
    {
        get; init;
    }
    public int? Trampoline
    {
        get; init;
    }
}

/// <summary>ROM-only audio-call research. Reuses bounded 65C816 recovery without graphics,
/// engine/audio dependencies or semantic translation. Incomplete recovery never implies silence.</summary>
public static class NativeSoundInspector
{
    public static NativeSoundCode InspectEntry(RomImage rom, int entry, int instructionLimit = 4096, int callDepth = 0)
    {
        ArgumentNullException.ThrowIfNull(rom);
        int[] targets = rom.Profile.Game.ToLowerInvariant() switch
        {
            "x1" => [0x0088A2, 0x0088CD],
            "x2" => [0x00851E, 0x008549],
            "x3" => [0x018000, 0x01802B],
            _ => throw new InvalidDataException("No reviewed sound queue for this ROM profile.")
        };
        var code = Cpu65816.Recover(rom, entry, instructionLimit, callDepth);
        var calls = new List<NativeSoundCall>();
        foreach (var group in code.Instructions.Where(instruction => instruction.Mnemonic is "JSL" or "JML"
                         && targets.Contains(instruction.Value & 0x7FFFFF)).GroupBy(instruction => (instruction.Address, instruction.Value)))
        {
            int address = group.Key.Address;
            var context = code.Instructions.Where(instruction => instruction.Address >= address - 24 && instruction.Address <= address)
                .ToArray();
            int[] constants = context.Where(instruction => instruction.Address + instruction.Length == address &&
                    instruction.Mnemonic == "LDA" && instruction.Mode == "m" && instruction.Value <= 255)
                .Select(instruction => instruction.Value).Distinct().ToArray();
            calls.Add(new(address, group.Key.Value, constants.Length == 1 ? constants[0] : null, context));
        }
        return new(rom.Profile.Game, rom.Sha1, entry, code.Coverage, code.Instructions.Count,
            calls.OrderBy(call => call.Address).ToArray(), code.Diagnostics);
    }

    public static NativeObjectSoundCode InspectObject(RomImage rom, int objectId, int instructionLimit = 4096, int callDepth = 0)
    {
        ArgumentNullException.ThrowIfNull(rom);
        if (objectId is < 1 or > 0x6A)
            throw new ArgumentOutOfRangeException(nameof(objectId));
        try
        {
            var (trampoline, entry) = rom.LogicEntry(objectId);
            return new(objectId, entry, entry.HasValue ? InspectEntry(rom, entry.Value, instructionLimit, callDepth) : null,
                entry.HasValue ? null : "Immediate-return entry; child/shared handlers still require separate review.")
            {
                PointerTable = rom.Profile.Logic,
                Trampoline = trampoline
            };
        }
        catch (InvalidDataException error)
        {
            return new(objectId, null, null, error.Message);
        }
    }

    /// <summary>Inspects the revision-pinned enemy-projectile dispatcher (51 entries),
    /// independently of enemy and common-effect dispatchers. No graphics or AI conversion.</summary>
    public static NativeObjectSoundCode InspectEnemyProjectile(RomImage rom, int projectileId, int instructionLimit = 4096, int callDepth = 0)
    {
        ArgumentNullException.ThrowIfNull(rom);
        if (projectileId is < 0 or > 0x32)
            throw new ArgumentOutOfRangeException(nameof(projectileId));
        int table = rom.Profile.Game.ToLowerInvariant() switch
        {
            "x1" => 0x80F793,
            "x2" => 0x80FA37,
            "x3" => 0x80F8D8,
            _ => throw new InvalidDataException("No reviewed enemy-projectile table for this ROM profile.")
        };
        int? trampoline = null;
        try
        {
            trampoline = 0x800000 | rom.Number(table + projectileId * 2, 2);
            int opcode = rom.Number(trampoline.Value);
            int? entry = opcode is 0x60 or 0x6B ? null : opcode == 0x22 ? rom.Number(trampoline.Value + 1, 3)
                : throw new InvalidDataException($"Expected JSL projectile trampoline at ${trampoline:X6}, got {opcode:X2}.");
            if (entry.HasValue)
                rom.Offset(entry.Value);
            return new(projectileId, entry, entry.HasValue ? InspectEntry(rom, entry.Value, instructionLimit, callDepth) : null,
                entry.HasValue ? null : "Immediate-return entry; shared/body helpers still require separate review.")
            {
                Pool = "enemy-projectile",
                PointerTable = table,
                Trampoline = trampoline
            };
        }
        catch (InvalidDataException error)
        {
            return new(projectileId, null, null, error.Message)
            {
                Pool = "enemy-projectile",
                PointerTable = table,
                Trampoline = trampoline
            };
        }
    }
}
