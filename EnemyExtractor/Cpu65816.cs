using System.Text;

namespace XSharp.Tools.Enemies;

public sealed record DecodedInstruction(int Address, int FileOffset, string Bytes, string Mnemonic, string Mode,
    string Operand, int Value, int Length, bool M8, bool X8);
public sealed record RecoveredJumpTable(int Site, int Address, int[] Targets, string Extent);
public sealed record RecoveredCode(int Entry, string Coverage, string EntryMode, IReadOnlyList<DecodedInstruction> Instructions,
    IReadOnlyList<int> Calls, IReadOnlyList<RecoveredJumpTable> JumpTables, IReadOnlyList<string> Diagnostics);

/// <summary>Bounded code recovery with width-specific locations and explicit unresolved execution context.</summary>
public static class Cpu65816
{
    private static readonly string[] Rows =
    [
        "BRK:b ORA:ix COP:b ORA:s TSB:d ORA:d ASL:d ORA:il PHP:i ORA:m ASL:a PHD:i TSB:w ORA:w ASL:w ORA:l",
        "BPL:r ORA:iy ORA:di ORA:sy TRB:d ORA:dx ASL:dx ORA:ily CLC:i ORA:wy INC:a TCS:i TRB:w ORA:wx ASL:wx ORA:lx",
        "JSR:w AND:ix JSL:l AND:s BIT:d AND:d ROL:d AND:il PLP:i AND:m ROL:a PLD:i BIT:w AND:w ROL:w AND:l",
        "BMI:r AND:iy AND:di AND:sy BIT:dx AND:dx ROL:dx AND:ily SEC:i AND:wy DEC:a TSC:i BIT:wx AND:wx ROL:wx AND:lx",
        "RTI:i EOR:ix WDM:b EOR:s MVP:v EOR:d LSR:d EOR:il PHA:i EOR:m LSR:a PHK:i JMP:w EOR:w LSR:w EOR:l",
        "BVC:r EOR:iy EOR:di EOR:sy MVN:v EOR:dx LSR:dx EOR:ily CLI:i EOR:wy PHY:i TCD:i JML:l EOR:wx LSR:wx EOR:lx",
        "RTS:i ADC:ix PER:R ADC:s STZ:d ADC:d ROR:d ADC:il PLA:i ADC:m ROR:a RTL:i JMP:I ADC:w ROR:w ADC:l",
        "BVS:r ADC:iy ADC:di ADC:sy STZ:dx ADC:dx ROR:dx ADC:ily SEI:i ADC:wy PLY:i TDC:i JMP:J ADC:wx ROR:wx ADC:lx",
        "BRA:r STA:ix BRL:R STA:s STY:d STA:d STX:d STA:il DEY:i BIT:m TXA:i PHB:i STY:w STA:w STX:w STA:l",
        "BCC:r STA:iy STA:di STA:sy STY:dx STA:dx STX:dy STA:ily TYA:i STA:wy TXS:i TXY:i STZ:w STA:wx STZ:wx STA:lx",
        "LDY:x LDA:ix LDX:x LDA:s LDY:d LDA:d LDX:d LDA:il TAY:i LDA:m TAX:i PLB:i LDY:w LDA:w LDX:w LDA:l",
        "BCS:r LDA:iy LDA:di LDA:sy LDY:dx LDA:dx LDX:dy LDA:ily CLV:i LDA:wy TSX:i TYX:i LDY:wx LDA:wx LDX:wy LDA:lx",
        "CPY:x CMP:ix REP:b CMP:s CPY:d CMP:d DEC:d CMP:il INY:i CMP:m DEX:i WAI:i CPY:w CMP:w DEC:w CMP:l",
        "BNE:r CMP:iy CMP:di CMP:sy PEI:di CMP:dx DEC:dx CMP:ily CLD:i CMP:wy PHX:i STP:i JMP:K CMP:wx DEC:wx CMP:lx",
        "CPX:x SBC:ix SEP:b SBC:s CPX:d SBC:d INC:d SBC:il INX:i SBC:m NOP:i XBA:i CPX:w SBC:w INC:w SBC:l",
        "BEQ:r SBC:iy SBC:di SBC:sy PEA:w SBC:dx INC:dx SBC:ily SED:i SBC:wy PLX:i XCE:i JSR:J SBC:wx INC:wx SBC:lx"
    ];
    private static readonly (string Name, string Mode)[] Opcodes = Rows.SelectMany(row => row.Split(' '))
        .Select(item => item.Split(':')).Select(parts => (parts[0], parts[1])).ToArray();
    private static readonly HashSet<string> Branches = ["BPL", "BMI", "BVC", "BVS", "BCC", "BCS", "BNE", "BEQ", "BRA", "BRL"];

    public static DecodedInstruction Decode(RomImage rom, int address, bool m8 = true, bool x8 = true)
    {
        var (name, mode) = Opcodes[rom.Number(address)];
        int length = mode switch
        {
            "m" => m8 ? 2 : 3,
            "x" => x8 ? 2 : 3,
            "i" or "a" => 1,
            "w" or "wx" or "wy" or "I" or "J" or "K" or "R" or "v" => 3,
            "l" or "lx" => 4,
            _ => 2
        };
        if ((address & 0xFFFF) + length > 0x10000)
            throw new InvalidDataException("Instruction crosses its program bank; execution context is required.");
        byte[] raw = rom.Read(address, length);
        int value = 0;
        for (int index = 1; index < raw.Length; index++)
            value |= raw[index] << ((index - 1) * 8);
        string operand;
        if (mode is "r" or "R")
        {
            int delta = mode == "r" ? (sbyte) value : (short) value;
            value = (address & 0xFF0000) | ((address + length + delta) & 0xFFFF);
            operand = $"${value:X6}";
        }
        else
        {
            string text = "$" + value.ToString($"X{(length - 1) * 2}");
            operand = mode switch
            {
                "m" or "x" or "b" => "#" + text,
                "i" => "",
                "a" => "A",
                "ix" => $"({text},X)",
                "iy" => $"({text}),Y",
                "di" or "I" => $"({text})",
                "il" or "K" => $"[{text}]",
                "ily" => $"[{text}],Y",
                "s" => $"{text},S",
                "sy" => $"({text},S),Y",
                "J" => $"({text},X)",
                "dx" or "wx" or "lx" => text + ",X",
                "dy" or "wy" => text + ",Y",
                _ => text
            };
        }
        return new(address, rom.Offset(address), BitConverter.ToString(raw).Replace('-', ' '), name, mode, operand, value, length, m8, x8);
    }

    private readonly record struct Location(int Address, bool M8, bool X8, string Saved, int Depth);

    public static RecoveredCode Recover(RomImage rom, int entry, int limit = 2048, int callDepth = 1, IReadOnlyDictionary<int, int>? dispatchCounts = null)
    {
        if (limit < 1 || callDepth < 0)
            throw new ArgumentOutOfRangeException(nameof(limit));
        var work = new Queue<Location>();
        work.Enqueue(new(entry, true, true, "", 0));
        var visited = new HashSet<(int, bool, bool, string)>();
        var instructions = new Dictionary<(int, bool, bool), DecodedInstruction>();
        var calls = new SortedSet<int>();
        var tables = new List<RecoveredJumpTable>();
        var issues = new SortedSet<string>(StringComparer.Ordinal);
        while (work.Count > 0 && visited.Count < limit)
        {
            var location = work.Dequeue();
            var (address, m8, x8, saved, depth) = location;
            if (!visited.Add((address, m8, x8, saved)))
                continue;
            DecodedInstruction ins;
            try
            {
                ins = Decode(rom, address, m8, x8);
            }
            catch (InvalidDataException error) { issues.Add(error.Message); continue; }
            instructions[(address, m8, x8)] = ins;
            string name = ins.Mnemonic, mode = ins.Mode;
            int value = ins.Value, following = (address & 0xFF0000) | ((address + ins.Length) & 0xFFFF);
            if (name is "BRK" or "COP" or "RTI" or "WAI" or "STP" or "XCE")
            {
                issues.Add($"Stopped at {name} ${address:X6}; execution context is required.");
                continue;
            }
            if (name is "RTS" or "RTL")
                continue;
            if (name == "PHP")
            {
                if (saved.Length >= 8)
                {
                    issues.Add($"Status stack limit at ${address:X6}.");
                    continue;
                }
                saved += (char) ('0' + (m8 ? 2 : 0) + (x8 ? 1 : 0));
            }
            else if (name == "PLP")
            {
                if (saved.Length == 0)
                {
                    issues.Add($"Unknown PLP mode at ${address:X6}.");
                    continue;
                }
                int status = saved[^1] - '0';
                m8 = (status & 2) != 0;
                x8 = (status & 1) != 0;
                saved = saved[..^1];
            }
            else if (name is "REP" or "SEP")
            {
                if ((value & 0x20) != 0)
                    m8 = name == "SEP";
                if ((value & 0x10) != 0)
                    x8 = name == "SEP";
            }
            if ((name is "JSR" or "JMP") && mode == "J")
            {
                int table = (address & 0xFF0000) | value;
                try
                {
                    int first = (address & 0xFF0000) | rom.Number(table, 2);
                    bool reviewed = dispatchCounts != null && dispatchCounts.ContainsKey(table);
                    int count = reviewed ? dispatchCounts![table] : (first - table) / 2;
                    if (count is < 1 or > 32 || !reviewed && (first - table) % 2 != 0)
                        throw new InvalidDataException();
                    var targets = new int[count];
                    for (int index = 0; index < count; index++)
                    {
                        int target = (address & 0xFF0000) | rom.Number(table + index * 2, 2);
                        rom.Offset(target);
                        targets[index] = target;
                        work.Enqueue(new(target, m8, x8, saved, depth));
                    }
                    tables.Add(new(address, table, targets, reviewed ? "explicit-reviewed-count" : "inferred-from-first-target"));
                    if (!reviewed) issues.Add($"Indexed table ${table:X6} has an inferred extent; validate against an execution trace.");
                }
                catch (InvalidDataException) { issues.Add($"Unresolved indexed dispatch at ${address:X6} through ${table:X6}."); }
                if (name == "JSR")
                    work.Enqueue(new(following, m8, x8, saved, depth));
                continue;
            }
            if (name is "JSR" or "JSL")
            {
                int target = name == "JSL" ? value : (address & 0xFF0000) | value;
                calls.Add(target);
                issues.Add($"Call at ${address:X6}: fall-through M/X assumes a preserved caller mode.");
                if (depth < callDepth)
                    work.Enqueue(new(target, m8, x8, "", depth + 1));
            }
            else if (name is "JMP" or "JML")
            {
                if (mode is "I" or "K")
                {
                    issues.Add($"Unresolved indirect jump at ${address:X6}.");
                    continue;
                }
                work.Enqueue(new(name == "JML" ? value : (address & 0xFF0000) | value, m8, x8, saved, depth));
                continue;
            }
            else if (Branches.Contains(name))
            {
                work.Enqueue(new(value, m8, x8, saved, depth));
                if (name is "BRA" or "BRL")
                    continue;
            }
            work.Enqueue(new(following, m8, x8, saved, depth));
        }
        if (work.Count > 0)
            issues.Add($"Instruction budget {limit} reached; extraction is incomplete.");
        return new(entry, "requires-review", "native M=8 X=8 assumption",
            instructions.Values.OrderBy(row => row.Address).ThenBy(row => row.M8).ThenBy(row => row.X8).ToArray(),
            calls.ToArray(), tables, issues.ToArray());
    }

    public static string Assembly(RecoveredCode graph)
    {
        var text = new StringBuilder("; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.\n; Raw bytes and exact ROM file offsets are retained for every decoded variant.\n");
        foreach (var ins in graph.Instructions)
            text.AppendLine($"L_{ins.Address:X6}_M{(ins.M8 ? 8 : 16)}X{(ins.X8 ? 8 : 16)}: {ins.Mnemonic} {ins.Operand,-12} ; {ins.Bytes} @ file ${ins.FileOffset:X6}");
        return text.ToString();
    }
}
