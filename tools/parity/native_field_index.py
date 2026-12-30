"""Read the field register without editing it. Check or render the research cross-reference."""
import argparse
from collections import Counter
import json
from pathlib import Path, PurePosixPath
import re
import subprocess

ROOT = Path(__file__).resolve().parents[2]
FOLDER = ROOT / "docs/parity/cloud-reviews"
DATA = FOLDER / "field-evidence.json"
PAGE = DATA.with_suffix(".md")
REVISION = "b278f85d130287be3f85d863e2b8356148211937"
REPORT = "docs/parity/cloud-reviews/field-reports-2026-12-27.md"
BLOB = "fb63419a6b91a9e08d990cab96330a017503f88d"
PREVIOUS = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
COVERED_SINCE = ("B48",)
ADDED = tuple(f"B{i}" for i in range(157, 170))
FOLLOW_LINES = (54, 63)
BASE = "https://github.com/sharivan/XSharp/blob/" + REVISION + "/"
FOLLOW_UP = (
    ("G03 · Weapon extensions", "docs/parity/cloud-reviews/remaining-special-weapons.md",
     "Check prolonged use against enemies and selection, charging and Buster restoration for four X1 and three X2 weapons."),
    ("X2 · Roaming Serges", "docs/parity/cloud-reviews/x2-serges-roaming.md",
     "Test room entry, damage, retirement and drawing separately from the tank in B41."),
    ("X3 · Opening flight", "docs/parity/x3-intro-flight.md",
     "Follow the actors after control returns and check the final composition."),
)
PREFIXES = ("Covered", "Testing", "Partial", "Open")
EXPECTED = {"Covered": 150, "Testing": 27, "Partial": 21, "Unlabelled": 1}
BASIS = ("Report", "Source", "CPU", "Compiled", "Playback")
ROW = re.compile(r"\| ([ABGP]\d+) \| (.*?) \| (.*?) \|")
FIELDS = {"id", "line", "status"}
NOTES = {"game", "topic", "basis", "evidence", "finding", "next"}


def require(condition, message):
    if not condition:
        raise ValueError(message)


def parse(source):
    """Keep the original line numbers and status prefixes. Never infer status from prose."""
    rows = []
    for line, text in enumerate(source.splitlines(), 1):
        m = ROW.fullmatch(text.strip())
        if m:
            status = next((key for key in PREFIXES if re.match(key + r"\b", m[3])), "Unlabelled")
            rows.append(dict(id=m[1], line=line, status=status))
    return rows


def check_history(earlier, actual):
    """Verify the existing labels separately from the new IDs at the end."""
    prior = actual[:len(earlier)]
    require([r["id"] for r in earlier] == [r["id"] for r in prior], "Source IDs have changed")
    changes = {(a["id"], a["status"], b["status"]) for a, b in zip(earlier, prior, strict=True)
               if a["status"] != b["status"]}
    require(changes == {(i, "Testing", "Covered") for i in COVERED_SINCE},
            "Check the change in labels since the previous register")
    additions = [(r["id"], r["status"]) for r in actual[len(earlier):]]
    require(additions == [(i, "Covered" if i == "B157" else "Testing") for i in ADDED],
            "Check the new IDs and their initial labels")


def check_reference(rows):
    """Optional local Git check, including all links into the pinned implementation tree."""
    def git(*args):
        return subprocess.check_output(["git", *args], cwd=ROOT)

    spec = REVISION + ":" + REPORT
    require(git("rev-parse", spec).decode().strip() == BLOB, "Reference blob changed")
    source = git("show", spec).decode("utf-8")
    actual = parse(source)
    first, last = FOLLOW_LINES
    additions = source.splitlines()[first-1:last]
    require(additions[0] == "## Implementation follow-up, 29 December 2026", "Follow-up moved")
    links = re.findall(r"\]\(([^)]+)\)", "\n".join(additions))
    resolved = [(ROOT / REPORT).parent.joinpath(path).resolve().relative_to(ROOT).as_posix() for path in links]
    require(resolved == [path for _, path, _ in FOLLOW_UP], "Changed follow-up references")
    require(actual == [{k: row[k] for k in FIELDS} for row in rows], "Register mismatch")
    earlier = parse(git("show", PREVIOUS + ":" + REPORT).decode("utf-8"))
    check_history(earlier, actual)
    paths = {path[1:] for row in rows for path in row.get("evidence", ()) if path.startswith("@")}
    paths.update(resolved)
    known = set(git("ls-tree", "-r", "--name-only", REVISION, "--", *sorted(paths)).decode().splitlines())
    require(paths <= known, "Missing reference evidence " + repr(sorted(paths-known)))


def check(data):
    require(data.keys() == {"schema", "revision", "path", "blob", "rows"}, "Unexpected metadata")
    require((data["schema"], data["revision"], data["path"], data["blob"]) ==
            (1, REVISION, REPORT, BLOB), "Changed source pin")
    rows = data["rows"]
    require(Counter(r["status"] for r in rows) == EXPECTED, "Register count mismatch")
    require(len(set(r["id"] for r in rows)) == len(rows), "Duplicate field ID")
    require([r["id"] for r in rows if r["status"] == "Unlabelled"] == ["B128"],
            "Check the unlabelled row against the source")
    previous = 0
    for row in rows:
        key = row["id"]
        require(re.fullmatch(r"[ABGP]\d+", key) and type(row["line"]) is int and previous < row["line"],
                f"{key} has a bad ID or source line")
        previous = row["line"]
        if row["status"] == "Covered":
            require(row.keys() == FIELDS, f"{key} falls outside this queue")
            continue
        require(row.keys() == FIELDS | NOTES, f"{key} lacks a complete handoff")
        require(row["game"] in ("X1", "X2", "X3", "X2+X3", "All") and row["basis"] in BASIS,
                f"{key} has an unknown scope")
        for field in NOTES - {"evidence"}:
            text = row[field]
            require(isinstance(text, str) and text.strip() and not re.search(r"[|\r\n]", text),
                    f"{key} has invalid {field}")
        links = row["evidence"]
        require(isinstance(links, list) and links and len(set(links)) == len(links),
                f"{key} needs distinct evidence")
        for path in links:
            name = path.removeprefix("@")
            require(re.fullmatch(r"[A-Za-z0-9_./-]+\.(?:cs|md)", name) and
                    not PurePosixPath(name).is_absolute(), f"{key} has an invalid path")
            if path.startswith("@"):
                require(".." not in PurePosixPath(name).parts, f"{key} leaves the reference tree")
            else:
                target = (FOLDER / name).resolve()
                require(target.is_relative_to(FOLDER.parent) and target.is_file() and target != PAGE,
                        f"{key} lacks research evidence at {name}")
    return rows


def render(data):
    rows = check(data)
    queue = [r for r in rows if r["status"] != "Covered"]
    counts = Counter(r["status"] for r in rows)
    lines = [
        "# Field reports · Research evidence and remaining checks",
        "",
        f"The [December 27 register]({BASE}{REPORT}) at `{REVISION[:8]}` has {len(rows)} entries.",
        f"**{len(queue)} need follow-up** under its labels. There are {counts['Testing']} in Testing,",
        f"{counts['Partial']} Partial and one unlabelled row, B128, which requests a full replay.",
        f"The other {counts['Covered']} have coverage for a named rule. Manual checks can still remain.",
        "These counts describe the register. They cannot measure ROM bytes, semantic",
        "understanding, implementation progress or whole-scene parity.",
        "",
        f"Since the [earlier register]({BASE.replace(REVISION, PREVIOUS)}{REPORT}), "
        f"{', '.join(COVERED_SINCE)} moved from Testing to Covered.",
        f"The register added {len(ADDED)} cases. B157 entered as Covered. B158 through B169 entered as Testing.",
        "B51 retains its Covered prefix for the reported receivers. See B167 for the",
        "extended weapon checks, including the jellyfish report from December 29.",
        "The source revision belongs to the register. Each linked study records its",
        "own build. Repeat an earlier difference before applying it to a later build.",
        "",
        "Each ID links to the original row. The first study or reference links to",
        "the main evidence. Report means a reported observation or request. Source",
        "means code or a pinned review. CPU means a bounded native execution.",
        "Compiled means a managed control. Playback means an observation tied to",
        "recorded inputs, sometimes followed by a labelled synthetic continuation.",
        "None of these classifications changes the local task's status.",
        "",
        "## Additional checks from December 29",
        "",
        f"The [three follow-ups]({BASE}{REPORT}#L{FOLLOW_LINES[0]}-L{FOLLOW_LINES[1]}) "
        f"are separate from the {len(queue)} rows.",
        "They add no IDs or changes to the status counts.",
        "",
    ]
    lines.extend(f"- [{name}]({BASE}{path}). {action}" for name, path, action in FOLLOW_UP)
    lines.append("")
    for title, select in (
        ("Recorded routes", lambda r: r["id"].startswith("P")),
        ("Field cases", lambda r: not r["id"].startswith("P")),
    ):
        lines.extend(["## " + title, "",
                      "| ID and status | Game and case | Evidence | Next check |",
                      "|---|---|---|---|"])
        for r in filter(select, queue):
            refs = []
            for i, path in enumerate(r["evidence"], 1):
                pinned = path.startswith("@")
                label = "reference" if pinned else "study"
                url = BASE + path[1:] if pinned else path
                refs.append(f"[{label} {i}]({url})")
            row = f"[{r['id']}]({BASE}{REPORT}#L{r['line']})"
            lines.append(f"| {row} · {r['status']} | {r['game']} · {r['topic']} | "
                         f"**{r['basis']}** · {r['finding']} {', '.join(refs)} | {r['next']} |")
        lines.append("")
    lines.extend(["## Reproduce", "",
                  "The [data](field-evidence.json) keep all source IDs, lines and statuses in order.",
                  "Entries with follow-up also carry the research finding, references and next check.",
                  "A leading `@` refers to the pinned XSharp tree. Other paths are relative to this page.",
                  "From XSharp run `python tools/parity/native_field_index.py` to verify this page.",
                  "Use `--check-source` with both reference Git objects available. Use `--write`",
                  "after reviewing changes in the data. The generator never edits the field register.",
                  ""])
    return "\n".join(lines)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check-source", action="store_true", help="Compare local pinned Git objects")
    parser.add_argument("--write", action="store_true", help="Write the Markdown only")
    args = parser.parse_args()
    data = json.loads(DATA.read_bytes())
    rendered = render(data)
    if args.check_source:
        check_reference(data["rows"])
    if args.write:
        PAGE.write_bytes(rendered.encode("utf-8"))
    else:
        require(PAGE.read_text(encoding="utf-8") == rendered, "Regenerate field-evidence.md")
    print("Verified", len(data["rows"]), "field entries and", sum("next" in r for r in data["rows"]), "handoffs")


if __name__ == "__main__":
    main()
