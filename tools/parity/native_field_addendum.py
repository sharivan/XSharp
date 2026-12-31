"""December 31 X2 reports outside the historical 430-case register."""
import argparse
from hashlib import sha256
import json
import re
import subprocess

from native_field_index import FOLDER, ROOT, ROW, require
from native_field_progress import CASES

REVISION = "12d90e3ea87b48a14846a9298e24379a6834dbf2"
SOURCE = "docs/parity/cloud-reviews/status-2026-12-31.md"
BLOB = "f8a834aa3b2fbb1eff3a47be88d0e227a6cc4d42"
BASE = f"https://github.com/sharivan/XSharp/blob/{REVISION}/"
DEST = FOLDER/"field-addendum-2026-12-31.json"
ADDED = tuple(f"B{i}" for i in range(400, 410))
REOPENED = ("B220", "B227", "B275")
ORDER = (*REOPENED[:2], *ADDED, "B275")
NATIVE = "../native-code/x2/"
TRIAGE = {
    "B220": ("Crab checkpoint 1", "Water height", "linux-x2-rematch.md",
             "Check map palette selector 9 against the packaged level. Separate rows 1, 3, 4 and 5 from brightness and the waterline."),
    "B227": ("Centipede and final-stage alarm", "Pass order", "b62-alarm-passes.md",
             "Compare the same objects with and without the alarm. Frame time on the target Direct3D 9 device remains a separate measurement."),
    "B400": ("Return to the hub", "Checkpoint routing", NATIVE+"x2-additional-checkpoints-12.md",
             "On arrival after victory measure the release of the upper camera limit from 768 to 512. Keep the first entrance separate."),
    "B401": ("Ostrich rematch", "Upper-right pad", BASE+"tools/parity/test_x2_ostrich_rematch.py",
             "Track both arena limits and the focus band before and after the boss meter fills."),
    "B402": ("Stag defeat", "Body state", NATIVE+"x2-flame-stag.md",
             "Compare the final falling body coordinate, collision floor and displayed foot position before and after landing."),
    "B403": ("Start during the introduction", "Admission gates", NATIVE+"x2-pause-open.md",
             "Probe a fresh Start edge on each side of the introduction latch. Distinguish a skipped controller pass from a rejected request."),
    "B404": ("Gator oil", "Arena controller", NATIVE+"x2-wheel-gator.md",
             "Sample the oil and scenery at onset, maximum flash and recovery. Confirm palette write order before changing composition."),
    "B405": ("Hub explosions", "All-clear gate", BASE+"tools/parity/test_x2_rematch_clear.py",
             "Count the attempted and accepted positions relative to the start and end of Sigma's message."),
    "B406": ("Exit after the message", "Message wait", BASE+"tools/parity/test_x2_rematch_clear.py",
             "Trace the departure request, teleport and campaign advance. Distinguish the normal celebration path from this exit."),
    "B407": ("Zero and Sigma", "Scene dispatch", NATIVE+"x2-shared-29c7a7.md",
             "At the overlap separate submission order, sprite priority and the foreground masking Zero."),
    "B408": ("Zero hit", "Reflection and HP gate", NATIVE+"x2-shared-29bcf7.md",
             "Compare sound-command IDs on deflection, a damaging hit and the final hit. No audio content is needed."),
    "B409": ("Floor opening", "Fortress map change", NATIVE+"x2-shared-29bfb9.md",
             "Verify the active route to the opening first. Count central explosions separately from shake and from the later descent."),
    "B275": ("Descent to Sigma", "Scene handoff", NATIVE+"x2-shared-29c224.md",
             "Determine the display writes during the fall and their restoration at the lower arena. Keep B409 separate."),
}
STUDIES = {
    "B227": ("Alarm draw traffic", "b227-alarm-render.md",
             "Measure the three transfer pairs on the target Direct3D 9 device. Keep the no-contact control."),
    "B275": ("Shaft palette and host", "b275-sigma-descent-host.md",
             "Track the five palette steps. The 442 player and camera Y pairs match while 429 color samples differ."),
    "B402": ("Contact and opaque rows", "b402-stag-floor.md",
             "The six-row difference is present in both originals. Check the displayed foreground and the submission of pose 52."),
    "B404": ("Oil palette argument", "b404-gator-flash.md",
             "Compare the draw argument with the displayed palette on counts 2–519. Verify final composition on the target renderer."),
    "B400": ("Return camera", "b400-b401-rematch-camera.md",
             "Supply both upper limits at t32. Compare Y on t87 and later visits and check costs with either write missing."),
    "B401": ("Arena camera", "b400-b401-rematch-camera.md",
             "Check the six writes before tracking on t482 and compare X through t511."),
    "B403": ("Start during the rematch", "b403-rematch-pause.md",
             "Compare an edge sampled before the 30 or 49 display wait with a pulse entirely inside it. Repeat for other bosses."),
    "B405": ("Last victory and hub clock", "b405-b406-last-rematch.md",
             "Match the incoming tick and random state before comparing positions. Account for time spent reading the message."),
    "B406": ("Next load request", "b406-rematch-reload.md",
             "The host reloads stage 12 checkpoint 1. Check the campaign target alongside the short exit at visit 65."),
    "B407": ("Projection order", "b407-zero-sigma-order.md",
             "Compare the first speech at the 130 common opaque points. The second speech lacks overlap."),
    "B408": ("Compiled impact request", "b408-zero-receiver-host.md",
             "Check the numeric request on nine differing contacts. Both reflections and all 114 response bytes agree."),
    "B409": ("Burst groups", "b409-zero-floor-bursts.md",
             "Measure eight lower and four upper bursts. With the prior-change flag keep the eight lower bursts and tremor."),
}


def parse(text):
    rows = []
    for i, line in enumerate(text.splitlines(), 1):
        match = ROW.fullmatch(line.strip())
        if not match or not re.fullmatch("B[0-9]+", match[1]):
            continue
        if match[1] in REOPENED or int(match[1][1:]) >= 400:
            rows.append(dict(id=match[1], line=i, topic=match[2],
                             resultSHA256=sha256(match[3].encode()).hexdigest()))
    data = dict(revision=REVISION, source=SOURCE, blob=BLOB, rows=rows)
    validate(data)
    return data


def validate(data):
    require(data.keys() == {"revision", "source", "blob", "rows"} and
            (data["revision"], data["source"], data["blob"]) == (REVISION, SOURCE, BLOB),
            "Review the December 31 source")
    rows = data["rows"]
    require([r["id"] for r in rows] == list(ORDER) == list(TRIAGE) and
            [r["line"] for r in rows] == list(range(789, 802)), "Unexpected report range")
    require(set(CASES).intersection(ORDER) == set(REOPENED) and
            len(set(CASES).union(ORDER)) == 440 and set(STUDIES) <= set(ORDER), "Wrong denominator")
    for r in rows:
        require(r.keys() == {"id", "line", "topic", "resultSHA256"} and r["topic"].strip() and
                re.fullmatch("[0-9a-f]{64}", r["resultSHA256"]), "Incomplete source row")


def from_git():
    def git(*args):
        return subprocess.check_output(["git", *args], cwd=ROOT).decode("utf-8")
    spec = REVISION+":"+SOURCE
    require(git("rev-parse", spec).strip() == BLOB, "Wrong addendum object")
    for _, _, path, _ in TRIAGE.values():
        if path.startswith(BASE):
            require(git("cat-file", "-t", REVISION+":"+path[len(BASE):]).strip() == "blob", path)
    return parse(git("show", spec))


def render(data):
    validate(data)
    rows = []
    for item in data["rows"]:
        key = item["id"]
        topic, title, link, todo = TRIAGE[key]
        if key in STUDIES:
            title, link, todo = STUDIES[key]
        if not link.startswith(BASE):
            require((FOLDER/link).is_file(), link)
        kind = "Further report" if key in REOPENED else "New"
        rows.append(f"| [{key}]({BASE}{SOURCE}#L{item['line']}) | {kind} | {topic} | [{title}]({link}) | {todo} |")
    return "\n".join([
        "# X2 · December 31 reports and next checks", "",
        f"The [12:15 UTC checkpoint]({BASE}{SOURCE}#L789-L801) lists **10 new IDs** from B400 to B409 "
        "and **three earlier IDs** with new observations. The [historical register](field-progress.md) "
        "still has 430 entries. The union has 440 distinct IDs. These counts do not measure parity.", "",
        "Each starting point below covers a relevant part of the route. Follow the source line for "
        "the actual report. A successful earlier test alone cannot close the new case.", "",
        "| ID | Source | Subject | Starting point | Next comparison |",
        "|---|---|---|---|---|", *rows, "",
        "## Reproduction", "",
        "The [source map](field-addendum-2026-12-31.json) keeps the original topic, line and SHA-256 "
        "of each result cell. Run `python -B native_field_addendum.py` from `tools/parity` for the "
        "offline check. Add `--check-source` to compare the pinned Git objects or `--write` to rebuild "
        "both files. The implementation team's reports remain untouched.", "",
    ])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check-source", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    data = from_git() if args.write or args.check_source else json.loads(DEST.read_bytes())
    documents = {DEST: json.dumps(data, ensure_ascii=False, indent=2)+"\n",
                 DEST.with_suffix(".md"): render(data)}
    for path, text in documents.items():
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == text, "Stale "+path.name)
    print("Checked ten new reports and three earlier IDs.")


if __name__ == "__main__":
    main()
