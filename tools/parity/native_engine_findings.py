"""Make the engine handoff reproducible without requiring known differences to persist."""
import argparse
import ast
import json
from pathlib import Path
import re
import unittest

import annotated_routines as asm


HERE = Path(__file__).resolve().parent
INPUT = HERE/"native_engine_findings.json"
DEST = asm.ROOT/"docs/parity/cloud-reviews"


def test_names(row):
    """Resolve each named method to one concrete test class in the checkout."""
    for module, names in row["tests"].items():
        if not re.fullmatch(r"test_[a-z0-9_]+", module) or not names or len(set(names)) != len(names):
            raise ValueError(f"Bad test group for {row['id']}")
        path = HERE/(module+".py")
        tree = ast.parse(path.read_text(encoding="utf-8-sig"), filename=str(path))
        for name in names:
            owners = [cls.name for cls in tree.body if isinstance(cls, ast.ClassDef)
                      for method in cls.body if isinstance(method, ast.FunctionDef) and method.name == name]
            if len(owners) != 1 or not re.fullmatch(r"test_[a-zA-Z0-9_]+", name):
                raise ValueError(f"Expected one {module}.{name}")
            yield f"{module}.{owners[0]}.{name}"


def check_path(relative, base, extension):
    path = Path(relative)
    if (path.is_absolute() or ".." in path.parts or path.suffix != extension or
            not (base/path).is_file() or not (base/path).resolve().is_relative_to(base.resolve())):
        raise ValueError(f"Missing or invalid reference {relative}")


def validate(data):
    if (data["schemaVersion"] != 1 or data["revisions"] != asm.REVISIONS
            or not re.fullmatch("[0-9a-f]{40}", data["checkout"])):
        raise ValueError("Check the reference checkout and revisions")
    keys = set()
    tests = []
    measured = set()
    for row in data["cases"]:
        key = row["id"]
        if not re.fullmatch("[a-z0-9-]+", key) or key in keys:
            raise ValueError(f"Invalid or repeated finding {key}")
        keys.add(key)
        if not all(g in asm.REVISIONS for g in row["game"].split("/")):
            raise ValueError("Unknown game")
        for field in ("title", "scope", "setup", "observed", "implementation", "limitations", "nextCheck"):
            if not row[field].strip():
                raise ValueError(f"Missing {field} in {key}")
        check_path(row["evidence"], DEST.parent, ".md")
        if not row["managedFiles"] or not row["tests"]:
            raise ValueError("Source links and test methods required")
        for path in row["managedFiles"]:
            check_path(path, asm.ROOT, ".cs")
        tests.extend(test_names(row))
        if row["targets"]:
            measured.add(key)
            check_projection(row["targets"], data["measurements"].get(key, {}))
    if not tests or measured != set(data["measurements"]):
        raise ValueError("Measurements must correspond to the executable cases")
    return list(dict.fromkeys(tests))


def check_projection(expected, actual):
    """Return differences in the comparable fields only. Other observations carry context."""
    if not expected.keys() <= actual.keys():
        raise ValueError("Measurements missing a comparable field")
    result = {}
    for name, target in expected.items():
        value = actual[name]
        if type(target) is not type(value):
            raise ValueError(f"Type mismatch in {name}")
        if target != value:
            result[name] = {"native": target, "managed": value}
    return result


def differences(data, observed):
    if observed.keys() != data["measurements"].keys():
        raise ValueError("Missing or unexpected controller results")
    return {r["id"]: check_projection(r["targets"], observed[r["id"]])
            for r in data["cases"] if r["targets"]}


def execute_native(names):
    for game in asm.REVISIONS:
        asm.load_game(game)
    tests = unittest.defaultTestLoader.loadTestsFromNames(names)
    result = unittest.TextTestRunner(verbosity=1).run(tests)
    if not result.wasSuccessful() or result.skipped or result.testsRun != len(names):
        raise ValueError("Run all selected native regressions with the three pinned images")


def documents(data):
    validate(data)
    snapshot = differences(data, data["measurements"])
    machine = {**data, "differences": snapshot}
    lines = [
        "# Controller and exporter findings for XSharp", "",
        f"Reference checkout `{data['checkout']}`. The [machine-readable cases](engine-findings.json) "
        "include the ROM revisions, native targets, controlled .NET results and follow-up checks. "
        "Counts refer to visits admitted to the named routine. A scene can pause, replace or skip that routine. "
        "The [coverage report](../../reverse-engineering-coverage.md) tracks whole-scene evidence separately.", "",
        "| Game | Topic | Scope | Differing fields in the controlled run |",
        "| --- | --- | --- | --- |",
    ]
    for r in data["cases"]:
        key = r["id"]
        fields = ", ".join(snapshot[key]) if key in snapshot else "Separate tool"
        lines.append(f"| {r['game']} | [{r['title']}](#{key}) | {r['scope']} | {fields or 'None'} |")
    lines += ["", "## Run from the XSharp root", "",
              "Set `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` to the "
              "revisions listed in the [routine catalog](../native-code/README.md). "
              "Use the first command to verify all source references and run the named Python tests. "
              "Use the second with .NET 9 to compile the selected C# source files in a temporary directory. "
              "The third prints controller measurements independently of the saved results.", "",
              "```sh", "python -B tools/parity/native_engine_findings.py --execute-native",
              "python -B tools/parity/native_engine_findings.py --compare-managed",
              "python -B tools/parity/native_engine_comparison.py", "```", "",
              "The managed comparison prints the current differences from the native targets and flags "
              "changed measurements for review. The Python suite checks the historical handoff independently, "
              "so a local fix does not need to preserve the old result. To publish a revised comparison, "
              "review the two sides, update `tools/parity/native_engine_findings.json` and regenerate "
              "with `python -B tools/parity/native_engine_findings.py --write`.", "",
              "The .NET fixture compiles the controllers for pursuit, exit drops, Blast Hornet and Giga Crush, "
              "highway slabs, room defeat, Press Disposer, capsule facing, the window controller, the X2 buster and Strike Chain controllers and the X2 charge policy with their source dependencies. It extracts "
              "two enum declarations from the content registry, the admission enum and refusal helper from the X3 capsule policy and the two Chimera counter prefixes. "
              "Inputs use public state restoration or fixture-only field access. No engine assembly, "
              "live level, renderer or music system is started.", ""]
    for r in data["cases"]:
        key = r["id"]
        lines += [f'<a id="{key}"></a>', "", f"## {r['game']} · {r['title']}", "",
                  f"[Native evidence](../{r['evidence']})", "",
                  f"**Setup**  \n{r['setup']}", "", f"**Native result**  \n{r['observed']}", "",
                  f"**XSharp**  \n{r['implementation']}", "", f"**Scope**  \n{r['limitations']}", "",
                  f"**Next check**  \n{r['nextCheck']}", "", "### Files and tests", ""]
        lines.extend(f"- `{path}`" for path in r["managedFiles"])
        lines.extend(f"- `{test}`" for test in test_names(r))
        lines.append("")
    return {"engine-findings.md": "\n".join(lines).replace("  \n", "\n\n"),
            "engine-findings.json": json.dumps(machine, ensure_ascii=False, indent=2)+"\n"}


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--execute-native", action="store_true")
    p.add_argument("--compare-managed", action="store_true")
    p.add_argument("--write", action="store_true")
    args = p.parse_args()
    data = asm.read_note(INPUT)
    tests = validate(data)
    if args.execute_native:
        execute_native(tests)
    if args.compare_managed:
        from native_engine_comparison import compare
        observed = compare()
        for key, changed in differences(data, observed).items():
            print(key, ", ".join(changed) or "matches the selected native fields")
        if observed != data["measurements"]:
            raise SystemExit("Controller measurements changed. Review the new values before updating the snapshot.")
    asm.verify(documents(data), DEST, args.write)
    print(f"Verified {len(data['cases'])} findings linked to {len(tests)} test methods.")


if __name__ == "__main__":
    main()
