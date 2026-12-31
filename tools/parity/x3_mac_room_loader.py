"""Optional offline numerical control for B361 using the repository's MegaEDX loader."""
from hashlib import sha256
import os
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory
from xml.sax.saxutils import escape

import annotated_routines as asm


SOURCE = """using System;
using System.Security.Cryptography;
using XSharp.MegaEDX;

sealed class Loader : MMXCore
{
    public static void Main()
    {
        for (int bank = 0; bank < 3; bank++)
        {
            using var reader = new Loader();
            if (!reader.LoadNewRom(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3"))
                || reader.CheckROM() != 3)
                throw new InvalidOperationException("Expected the X3 test image.");
            reader.SetLevel(0, 0, 4, bank, 4);
            reader.LoadGFXs();
            reader.LoadTiles();
            var window = reader.vram.AsSpan(0x6000, 6496);
            Console.WriteLine(bank + " " + Convert.ToHexString(SHA256.HashData(window)));
        }
    }
}
"""


def check(command, windows):
    """Build and run only the loader. Isolate temporary sources, compilation and restore paths."""
    project = escape(str(asm.ROOT / "MegaEDXCore/MegaEDX.csproj"), {'"': "&quot;"})
    with TemporaryDirectory(prefix="b361-") as tmp:
        cwd = Path(tmp)
        (cwd / "empty").mkdir()
        (cwd / "Program.cs").write_text(SOURCE, encoding="utf-8")
        (cwd / "Loader.csproj").write_text(f"""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup><ProjectReference Include="{project}" /></ItemGroup>
</Project>
""", encoding="utf-8")
        env = dict(os.environ, DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1",
                   DOTNET_CLI_HOME=str(cwd / "home"), NUGET_PACKAGES=str(cwd / "packages"))
        subprocess.run([command, "build", "Loader.csproj", "-c", "Release", "--artifacts-path",
                        str(cwd / "build"), "--source", str(cwd / "empty"), "-v", "q", "--disable-build-servers"],
                       cwd=cwd, env=env, check=True)
        output = subprocess.check_output([command, "build/bin/Loader/release/Loader.dll"], text=True,
                                         cwd=cwd, env=env)
    expected = [f"{bank} {sha256(value).hexdigest().upper()}" for bank, value in enumerate(windows)]
    if output.splitlines() != expected:
        raise ValueError("X3 managed loader disagrees with the native stage or replacement characters")
    return tuple(map(len, windows))
