"""Exercise managed code from a temporary, device-free copy of tracked sources."""
import os
from pathlib import Path
import shutil
import subprocess
from tempfile import TemporaryDirectory
import xml.etree.ElementTree as ET

import annotated_routines as asm


ENEMIES = ("XSharp.Enemies.X1", "XSharp.Enemies.X2", "XSharp.Enemies.X3")
OPTIONAL = ("XSharp.Bosses.X1",)


def input_patterns(*, enemy_definitions, extra_definitions=()):
    """Share exactly the same project selection with the measurement receipt."""
    if not isinstance(extra_definitions, tuple) or any(p not in OPTIONAL for p in extra_definitions):
        raise ValueError("Unknown optional definition project")
    patterns = ["*.cs", "*.csproj", "global.json"]
    if enemy_definitions:
        patterns.append("XSharp.Enemies.X[123]/Assets/Enemies/*.json")
    patterns.extend(p+"/Assets/Enemies/*.json" for p in sorted(set(extra_definitions)))
    return patterns


def run_fixture(sources, selection, collect, *, enemy_definitions=False, extra_definitions=()):
    """Build copies of the tracked C# sources. Skip asset items and extraction imports."""
    with TemporaryDirectory(prefix="xsharp-research-") as directory:
        root = Path(directory)
        patterns = input_patterns(enemy_definitions=enemy_definitions, extra_definitions=extra_definitions)
        projects = (ENEMIES if enemy_definitions else ()) + extra_definitions
        paths = subprocess.check_output(["git", "ls-files", "-z", "--", *patterns],
                                        cwd=asm.ROOT).decode().rstrip("\0").split("\0")
        for name in paths:
            relative = Path(name)
            if (relative.parts[0] in ("tools", "docs") or relative.is_absolute() or ".." in relative.parts
                    or not (asm.ROOT/relative).is_file()):
                continue
            target = root/relative
            target.parent.mkdir(parents=True, exist_ok=True)
            if relative.suffix != ".csproj":
                shutil.copyfile(asm.ROOT/relative, target)
                continue
            project = ET.parse(asm.ROOT/relative)
            for group in project.findall("ItemGroup"):
                for child in list(group):
                    if child.tag in ("None", "Content", "EmbeddedResource", "Resource"):
                        group.remove(child)
            # Resource extraction also lives in transitive projects such
            # as XSharp.Objects.X1. The source copy contains no asset
            # targets. Leave SDK and unrelated build imports alone.
            for item in project.findall("Import"):
                path = Path(item.get("Project", "").replace("\\", "/"))
                if path.parent == Path("../build") and (
                        path.name.endswith("Resources.targets") or path.name in {
                            "AuthoredMusic.targets", "NativeAudioAssets.targets", "PenguinMusic.props",
                            "X1IntroDialogue.targets", "X2BubbleSplash.targets"}):
                    project.getroot().remove(item)
            if relative.parent.name in projects:
                # EnemyDefinition requires the tracked JSON sidecars even for memory-only tests.
                group = ET.SubElement(project.getroot(), "ItemGroup")
                ET.SubElement(group, "EmbeddedResource", Include="Assets/Enemies/*.json")
            project.write(target)
        for name, source in sources.items():
            if Path(name).name != name or not name.endswith(".cs"):
                raise ValueError("Expected a local C# fixture name")
            with (root/"XSharp.Tests"/name).open("x", encoding="utf-8") as target:
                target.write(source)
        env = dict(os.environ, XSHARP_RESEARCH_RESULTS=str(root), DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1")
        subprocess.run(["dotnet", "test", "XSharp.Tests/XSharp.Tests.csproj", "-c", "Release", "-m:3",
                        "--filter", selection], cwd=root, env=env, check=True, timeout=900)
        return collect(root)
