"""Run bounded parity checks against existing local XSharp assemblies without building the engine."""
import os
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory
from xml.sax.saxutils import quoteattr


def run_control(directory, program, records, *, x1_bosses=False, x2_gameplay=False, x2_bosses=False, moq=False,
                x1_enemies=False, x2_enemies=False, x3_enemies=False):
    """Compile a repository-provided control in a private temporary project. Exchange one line per record."""
    directory = Path(directory).expanduser().resolve(strict=True)
    references = []
    names = ("XSharpShared", "XSharp")
    if x2_gameplay:
        names += ("XSharp.Gameplay.X2",)
    if x1_bosses:
        names += ("XSharp.Bosses.X1",)
    if x2_bosses:
        names += ("XSharp.Bosses.X2",)
    if moq:
        names += ("Moq",)
    if x1_enemies or x2_enemies or x3_enemies:
        names += ("XSharp.Enemies.Common",)
    if x1_enemies:
        names += ("XSharp.Enemies.X1",)
    if x2_enemies:
        names += ("XSharp.Enemies.X2",)
    if x3_enemies:
        names += ("XSharp.Enemies.X3",)
    for name in names:
        assembly = directory / (name + ".dll")
        if not assembly.is_file():
            raise ValueError(f"Missing {name}.dll in the supplied build")
        references.append(f'<Reference Include="{name}" HintPath={quoteattr(str(assembly))} />')
    if not isinstance(program, str) or not program.strip():
        raise ValueError("Expected the source of a control")
    lines = list(records)
    if any(not isinstance(r, str) or "\r" in r or "\n" in r for r in lines):
        raise ValueError("Each record must occupy a single line")
    env = dict(os.environ, DOTNET_NOLOGO="1", DOTNET_CLI_TELEMETRY_OPTOUT="1",
               DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE="1", XSHARP_MUTE_AUDIO="1", XSHARP_TEST_AUDIO_DEVICE="0")
    for key, value in list(env.items()):
        if key.startswith("XSHARP_TEST_ROM_") and value:
            env[key] = str(Path(value).resolve())
    # XSharp's existing test assembly has access to the internal clock and player helpers.
    with TemporaryDirectory(prefix="xsharp-parity-") as scratch:
        root = Path(scratch)
        if any((p/".git").exists() for p in (root, *root.parents)):
            raise ValueError("Select a temporary directory outside any Git repository")
        (root/"NuGet.Config").write_text(
            "<configuration><packageSources><clear /></packageSources></configuration>", encoding="utf-8")
        (root/"Control.csproj").write_text(
            '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net9.0</TargetFramework>'
            '<OutputType>Exe</OutputType><AssemblyName>XSharp.Tests</AssemblyName>'
            '<ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><NuGetAudit>false</NuGetAudit>'
            '</PropertyGroup><ItemGroup>' + "".join(references) + '</ItemGroup></Project>', encoding="utf-8")
        (root/"Program.cs").write_text(program, encoding="utf-8")
        subprocess.run(["dotnet", "build", "Control.csproj", "--disable-build-servers", "-c", "Release",
                        "-v:q", "-p:ImportDirectoryBuildProps=false", "-p:ImportDirectoryBuildTargets=false",
                        "-o", "out"], check=True, cwd=root, env=env, timeout=300)
        result = subprocess.run(["dotnet", str(root/"out/XSharp.Tests.dll")], cwd=root, env=env,
                                input="".join(line+"\n" for line in lines), text=True, encoding="utf-8",
                                stdout=subprocess.PIPE, check=True, timeout=300)
    return result.stdout.splitlines()
