using System.Buffers.Binary;
using System.Globalization;
using System.Text.Json;
using XSharp.Engine.Demos;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;

namespace XSharp.Gameplay.X2;

/// <summary>The four checkpoint fields installed by $00:E65B, including +64 and +69.</summary>
public readonly record struct X2StagePlayerPoint(ushort X, ushort Y, byte CollisionDelay, byte Flags);

/// <summary>
/// X2 USA, first normal stage-five visit at point zero. Construction applies
/// $97E6 after the point loader returns. Each Advance is one admitted visit.
/// The caller owns the outstanding transfer and the first player update.
/// </summary>
public sealed class X2StageEntryControl
{
    private readonly CameraEventScanner scanner = new();
    private readonly X2StagePlayerPoint point;
    private readonly ushort cameraX;
    private readonly ushort targetY;
    private readonly byte maximumLife;
    private readonly (ushort X, ushort Y, byte Selector)[] placements;
    private CameraEventBand[] scan = [];
    private byte[] palettes = [];

    internal ushort BackgroundStart { get; }
    internal short BackgroundOffset { get; }
    internal X2CameraBoundsControl Bounds { get; } = new();

    public byte Submode { get; private set; }
    public byte Phase { get; private set; } = 1;
    public ushort CameraY { get; private set; }
    public ushort PreviousY { get; private set; }
    public ReadOnlySpan<CameraEventBand> Scan => scan;
    public ReadOnlySpan<byte> PaletteSelectors => palettes;
    public X2StagePlayerPoint? PlayerPoint { get; private set; }
    public byte? PendingCommand { get; private set; }
    public X2StageOpening Ready { get; private set; }
    public int Brightness => Ready.HasReady || SpawnRequested ? Ready.Brightness : 0;
    public byte Health { get; private set; } = 0xA0; // $9D6B temporary player byte
    public bool SpawnRequested => Submode == 4;

    public X2StageEntryControl(X2SelectedStage selected)
    {
        ArgumentNullException.ThrowIfNull(selected);
        var data = selected.Progress;
        if (selected.Handoff is not { Stage: 5, Checkpoint: 0, BypassPresentation: false } ||
            data[0x1FAE - X2StageProgress.Address] != 0 || data[0x1FB5 - X2StageProgress.Address] != 0)
            throw new NotSupportedException("Expected a first ordinary X2 stage-five entry at checkpoint zero.");

        _ = selected.CreateContext(); // Reject inventory the campaign cannot accept.
        maximumLife = data[0x1FD1 - X2StageProgress.Address];
        using var input = selected.Level.OpenPackage();
        var package = LevelPackage.Read(input);
        selected.ValidateLevel(package);
        var record = ReadPoint(package);
        ushort Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(record.AsSpan(offset));
        point = new X2StagePlayerPoint(Word(4), Word(6), record[29], record[30]);
        cameraX = Word(8);
        targetY = Word(10);
        BackgroundStart = Word(14);
        BackgroundOffset = unchecked((short) Word(26));
        // $E609 uses the checkpoint's camera Y as the initial upper limit.
        Bounds.Initialize(new(Word(16), Word(18), targetY, Word(22)), new(Word(16), Word(18), targetY, Word(22)));
        placements = ReadPlacements(package);
        CameraY = unchecked((ushort) (targetY - 256));
        PreviousY = unchecked((ushort) (CameraY - 32));
    }

    private static byte[] ReadPoint(LevelPackage package)
    {
        if (!package.NativeControllersEnabled ||
            !package.Entries["level.json"].TryGetProperty("sourceSha1", out var source) ||
            !string.Equals(source.GetString(), "637079014421563283CDED6AEAA0604597B2E33C", StringComparison.OrdinalIgnoreCase) ||
            !package.Entries.TryGetValue("checkpoints/checkpoints.json", out var checkpoints) ||
            checkpoints.GetArrayLength() == 0 || !checkpoints[0].TryGetProperty("nativeRecord", out var field) ||
            field.GetString() is not { Length: 62 } record || !record.All(Uri.IsHexDigit))
            throw new NotSupportedException("Expected the imported X2 USA checkpoint record.");

        byte[] bytes = Convert.FromHexString(record);
        ushort Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(offset));
        var point = new X2StagePlayerPoint(Word(4), Word(6), bytes[29], bytes[30]);
        var row = checkpoints[0];
        static bool Matches(JsonElement row, string name, ushort x, ushort y) =>
            row.TryGetProperty(name, out var position) &&
            position.GetProperty("x").ToString() == x.ToString(CultureInfo.InvariantCulture) &&
            position.GetProperty("y").ToString() == y.ToString(CultureInfo.InvariantCulture);
        if (Word(0) != 0 || Word(2) != 0x200 || point != new X2StagePlayerPoint(128, 272, 18, 0x40) ||
            Word(8) != 0 || Word(10) != 272 || Word(12) != 0 || Word(14) != 136 ||
            Word(16) != 0 || Word(18) != 3840 || Word(22) != 280 || Word(24) != 0 || Word(26) != 128 ||
            !Matches(row, "forceBackground", Word(24), Word(26)) ||
            !Matches(row, "spawn", point.X, point.Y) || !Matches(row, "camera", Word(8), Word(10)) ||
            !Matches(row, "background", Word(12), Word(14)) ||
            row.GetProperty("teleportCollisionDelay").GetByte() != point.CollisionDelay ||
            row.GetProperty("objectTile").GetInt32() != 0 || row.GetProperty("backgroundTile").GetInt32() != 0 ||
            row.GetProperty("palette").GetInt32() != 0)
            throw new NotSupportedException("The selected checkpoint does not match the reviewed X2 stage entry.");
        return bytes;
    }

    private static (ushort X, ushort Y, byte Selector)[] ReadPlacements(LevelPackage package)
    {
        if (!package.Entries.TryGetValue("events/native.json", out var events) || events.GetArrayLength() != 119)
            throw new NotSupportedException("Expected the X2 USA stage-five event directory.");
        var result = new List<(ushort X, ushort Y, byte Selector)>();
        foreach (var entry in events.EnumerateArray())
        {
            ushort x = entry.GetProperty("x").GetUInt16(), y = entry.GetProperty("y").GetUInt16();
            if (x >= 288 || y is < 288 or >= 544)
                continue; // Outside all vertical bands for the reviewed checkpoint.
            if (entry.GetProperty("type").GetInt32() != 1 || entry.GetProperty("id").GetInt32() != 0x33 ||
                entry.GetProperty("match").GetInt32() != 0 || entry.GetProperty("flags").GetInt32() != 0)
                throw new NotSupportedException("Unexpected event in the X2 stage-five preload.");
            result.Add((x, y, entry.GetProperty("subtype").GetByte()));
        }
        if (result.Count != 2 || result[0] != (128, 384, 0x1B) || result[1] != (128, 384, 0x0D))
            throw new NotSupportedException("Expected the two distinct X2 stage-five palette placements.");
        return result.ToArray();
    }

    /// <summary>Resume only after the requester at $984C actually returned.</summary>
    public void CompleteCommand(byte command)
    {
        if (PendingCommand != command)
            throw new InvalidOperationException("Unexpected X2 stage transfer completion.");
        PendingCommand = null;
    }

    public void Advance()
    {
        if (PendingCommand.HasValue || SpawnRequested)
            throw new InvalidOperationException("No X2 stage entry admission is pending.");
        if (Submode == 0)
        {
            // $9803..9818 scans on equality too. $DC50 uses the retained
            // previous Y until the overshoot visit restores both coordinates.
            CameraY = unchecked((ushort) (CameraY + 32));
            if (unchecked((short) (CameraY - targetY)) <= 0)
            {
                scanner.Reset(cameraX, PreviousY);
                scan = scanner.Step(cameraX, CameraY);
                foreach (var entry in CameraEventScanner.InScanOrder(scan, placements, e => (e.X, e.Y)))
                    palettes = [.. palettes, entry.Selector];
                return;
            }

            scan = [];
            CameraY = PreviousY = targetY;
            PlayerPoint = point;
            Submode = 2;
            Phase = 0;
            PendingCommand = 0x13; // $06:883A indexed by stage, normal variant
            return;
        }

        if (Phase == 0)
        {
            // $984F..98B4 allocates the HUD after $D25A, then posts the fade.
            Health = maximumLife;
            Ready = X2StageOpening.BeginReady();
            Phase = 1;
            return;
        }

        Ready = Ready.AdvanceReady();
        if (!Ready.HasReady)
        {
            // $98C7..98D5 sees the released task and increments $1F39.
            Submode = 4;
            Phase = 0;
        }
    }
}
