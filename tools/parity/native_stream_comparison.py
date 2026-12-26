"""Run the real managed readers in a temporary .NET project. Only counters and hashes cross stdout."""
from hashlib import sha256
import json
import os
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory
from xml.sax.saxutils import quoteattr

import annotated_routines as asm

SOURCES = (
    "EnemyExtractor/GraphicsDecoder.cs",
    "MegaEDXCore/MegaEDX/CompressionCore.cs",
    "XSharpShared/Serialization/SerializableAttribute.cs",
    "XSharp.Gameplay.X2/X2GraphicsDecodeTask.cs",
    "XSharp.Gameplay.X2/X2GraphicsDecodeCpuTask.cs",
)

# No ROM or staging output is copied into the temporary build. Read the configured
# original from its path after verifying that the running tool sees the same revision.
PROGRAM = r"""
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.MegaEDX;
using XSharp.Tools.Enemies;

using var doc = JsonDocument.Parse(Console.OpenStandardInput());
foreach (var report in doc.RootElement.EnumerateArray()) {
    string game = report.GetProperty("game").GetString()!;
    string path = Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!;
    byte[] image = File.ReadAllBytes(path);
    string revision = Convert.ToHexString(SHA1.HashData(image)).ToLowerInvariant();
    if (revision != report.GetProperty("romSha1").GetString())
        throw new InvalidDataException("Revision changed during verification");
    foreach (var item in report.GetProperty("resources").EnumerateArray()) {
        string id = item.GetProperty("id").GetString()!;
        int start = Convert.ToInt32(item.GetProperty("sourceOffset").GetString(), 16);
        int source = Convert.ToInt32(item.GetProperty("source").GetString()!.Replace(":", ""), 16);
        int size = item.GetProperty("outputBytes").GetInt32();
        int count = item.GetProperty("inputBytes").GetInt32();
        var bounded = GraphicsDecoder.Decompress(image, start, size, game.ToLowerInvariant());
        byte[] scratch = new byte[size];
        int measured = CompressionCore.GFXRLE(image, 0, scratch, 0, start, size, game[1] - '1');
        if (bounded.ConsumedBytes != count || !scratch.AsSpan().SequenceEqual(bounded.Bytes))
            throw new InvalidDataException($"{game} {id} reader mismatch");
        string? schedule = null;
        if (game == "X2") {
            var cpu = new X2GraphicsDecodeCpuTask(image.AsSpan(start, count), size, source,
                                                  validationWord: (ushort)size);
            int visits = 0;
            using var buffer = new MemoryStream();
            using var writer = new BinaryWriter(buffer);
            while (!cpu.Completed) {
                writer.Write((ushort)cpu.ProducedBytes);
                cpu.Resume();
                visits++;
                if (visits > count * 2)
                    throw new InvalidDataException("Worker failed to finish");
            }
            if (cpu.ConsumedBytes != count || !cpu.Output.SequenceEqual(scratch) ||
                visits != item.GetProperty("polls").GetInt32())
                throw new InvalidDataException($"{game} {id} managed task mismatch");
            schedule = Convert.ToHexString(SHA256.HashData(buffer.ToArray()));
        }
        Console.WriteLine(JsonSerializer.Serialize(new {
            game, id, measured, schedule, output = Convert.ToHexString(SHA256.HashData(scratch))
        }));
    }
}
"""


def run_managed(reports, files, program):
    """Build using only the installed .NET SDK and the listed files from this checkout."""
    env = dict(os.environ, DOTNET_NOLOGO="1", DOTNET_CLI_TELEMETRY_OPTOUT="1")
    for game in reports:
        key = "XSHARP_TEST_ROM_" + game
        env[key] = str(Path(env[key]).resolve())
    with TemporaryDirectory() as tmp:
        root = Path(tmp)
        sources = "".join(f"<Compile Include={quoteattr(str(asm.ROOT/path))} />" for path in files)
        project = root / "StreamComparison.csproj"
        project.write_text(
            '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net9.0</TargetFramework>'
            '<OutputType>Exe</OutputType><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable>'
            f'</PropertyGroup><ItemGroup>{sources}</ItemGroup></Project>', encoding="utf-8")
        (root / "Program.cs").write_text(program, encoding="utf-8")
        (root / "NuGet.Config").write_text(
            "<configuration><packageSources><clear /></packageSources></configuration>", encoding="utf-8")
        subprocess.run(["dotnet", "build", str(project), "-v:q", "-o", str(root / "build")],
                       cwd=root, env=env, check=True, timeout=120)
        run = subprocess.run(["dotnet", str(root / "build/StreamComparison.dll")], check=True,
                             cwd=root, env=env, input=json.dumps(list(reports.values())), text=True,
                             stdout=subprocess.PIPE, timeout=120)
    return [json.loads(line) for line in run.stdout.splitlines()]


def readers(reports):
    result = {}
    for row in run_managed(reports, SOURCES, PROGRAM):
        game, i = row["game"], int(row["id"], 16)
        record = reports[game]["resources"][i]
        if (game, i) in result or record["id"] != row["id"]:
            raise ValueError("Duplicate or inconsistent comparison output")
        extra = int(game != "X1" and record["finalSlot"] == 8)
        if row["measured"] != record["inputBytes"] + extra:
            raise ValueError(f"{game} {i:02X} GFXRLE consumed-length behavior changed")
        result[game, i] = row
    if len(result) != sum(len(r["resources"]) for r in reports.values()):
        raise ValueError("Incomplete managed comparison")
    return result


def check_native(game, cpu, polls, row):
    """Verify scratch output bytes and, for X2, the exact ordered poll positions."""
    output = bytes(cpu.byte(0x7F0000 + i) for i in range(cpu.x))
    if row["output"] != sha256(output).hexdigest().upper():
        raise ValueError(f"{game} {row['id']} native output mismatch")
    if game == "X2":
        schedule = b"".join(value.to_bytes(2, "little") for value in polls)
        if row["schedule"] != sha256(schedule).hexdigest().upper():
            raise ValueError(f"{game} {row['id']} native scheduler position mismatch")
