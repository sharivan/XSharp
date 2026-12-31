"""Compare a pinned implementation register with the historical field-evidence index.

Keep register labels independent of technical findings. Rebuild the compact copy
from Git, or verify it from a shallow checkout without changing either source.
"""
import argparse
from collections import Counter
import json
import re
import subprocess

import native_field_index as base

PRIOR = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
INTERMEDIATE = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
BEFORE_DASH = "8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b"
BEFORE_TURN = "654638a98a8a6a4031a8850a92b484a1a6c2c5a3"
BEFORE_SUPPORT = "78be450ea58391343df487a277d8339b13e9d38e"
REVISION = "12d90e3ea87b48a14846a9298e24379a6834dbf2"
BLOB = "55093bb38a46e1f93b96d1e7e3bcfec1bd733b49"
LATEST = ("P01", "P02")
PRIOR_EDITS = ("P01", "P03", "P04", "B348", "B349", "B355", "B379", "B387", "B388", "B389",
          "B391", "B394", "B395", "B397", "B399")
MOVED = tuple(f"B{i}" for i in (*range(346, 351), *range(355, 360)))
REVISED = (*MOVED, "B388", "B399")
DEST = base.FOLDER / "field-progress.json"
PAGE = DEST.with_suffix(".md")
REPORT = base.REPORT
URL = "https://github.com/sharivan/XSharp/blob/" + REVISION + "/" + REPORT
LABELS = (*base.PREFIXES, "Unlabelled")
CASES = tuple(f"{family}{n:02d}" for family, size in (("P", 4), ("G", 9), ("A", 18), ("B", 399))
              for n in range(1, size + 1))
# These point to independent measurements, never to a replacement status.
STUDIES = (
    (("P01",), "Neons dash", "p01-neons-air-dash.md",
     "Check the physical dash on 509 with all three shot parts retained. Advance the camera after the weapon scan."),
    (("P01",), "Neons dash exit", "p01-neons-exit.md",
     "Move on 525 without a pose tick. Reuse $1858 on 529. Test the hidden impact on 530 independently of submission."),
    (("P01",), "Reploid landing", "p01-neons-reploid.md",
     "Measure the old slot on 515. Landing changes the step, then the next visit prepares the jump."),
    (("P01",), "Invisible satellite", "p01-neons-invisible-satellite.md",
     "Keep the hidden weapon eligible on 530. The support belongs to the newer slot. Check trail expiry on 562."),
    (("P01",), "Neons slot reuse", "p01-neons-release.md",
     "Carry the half-pixel Y from $0D58 into 527. Check 530, the last two fall speeds and the vertical exit on 573."),
    (("P01",), "Disk Boy second hop", "p01-neons-second-hop.md",
     "Use incoming Y for lifetime. Both actors enter removal on 606 and release on 607."),
    (("P01",), "Life and heart", "p01-neons-life.md",
     "Keep the floor flags across the 614 release. The heart consumes the bit on 627 before testing its own floor."),
    (("P01",), "Neons ramp", "p01-neons-climb.md",
     "Measure both floor classifications at 617–620 before comparing the heart contact at 686."),
    (("P01",), "Burner aura", "p01-burner-aura.md",
     "Separate the camera hold on 610–698 from the aura hold on 611–699 and the dash cancellation with five counts left."),
    (("P01",), "Neons wall kicks", "p01-neons-wall.md",
     "Check the fall on 561 with side contact still set. Compare the late terrain pass independently on all 74 calls."),
    (("P01",), "Burner recovery", "p01-burner-recovery.md",
     "Use 968 clocks for the idle charge call from 368 through 400. Substitute the three weapon changes separately."),
    (("P01",), "Burner crystal", "p01-burner-crystal.md",
     "Compare shield and body on 402 and 419. The position request takes 842 clocks with 16-bit indexes. Check retirement on 506."),
    (("P01",), "Burner player", "p01-burner-player.md",
     "Distinguish firing from the transfer replaced on 419. Retain the actor floor for 440 and handle Jump before checking it on 445."),
    (("P01",), "Burner guard", "p01-burner-guard.md",
     "Keep the shield through 420 and charge the exit on 421. The body remains in routine 06 until the crystal releases it on 506."),
    (("P01",), "Burner Reploid", "p01-burner-reploid.md",
     "Pass the incoming X to the field lookup. Include all 33 in-range visits, even the 14 that leave gravity at 64."),
    (("P02",), "All weapon calls", "p02-frost-switches.md",
     "Reconcile 4,990,992 clocks over 5,482 visits. The injected L edge works on 1206. The next recorded one is on 1219."),
    (("P02",), "Shoulder selection", "p02-frost-shoulders.md",
     "At 733 take the active count exit. Charge 332, 220 and 218 before the phase index. Exclude held display 734."),
    (("P02",), "Player clocks on 733", "p02-frost-residual.md",
     "Split the remaining 8,054 clocks across five intervals. Avoid charging the palette, motion, animation or pose services twice."),
    (("P02",), "Player return", "p02-frost-tail.md",
     "Keep 2,074 before the pose gate and 470 after the transfer on 733. Check the shorter 666-clock prefix on 350."),
    (("P02", "P04"), "Frost reuse", "p02-frost-reuse.md",
     "Check $197F at 2985, the spark on 3034 and the inherited Y fraction on 3166. Compare the occupied words on 3191."),
    (("P02", "P04"), "Compiled fragments", "p02-frost-piece-host.md",
     "The third and fourth slots carry different Y fractions before motion. Check previous owners at 2838 and 3019."),
    (("P02", "P04"), "Recoil spark", "p02-frost-spark.md",
     "Use the new recoil marker for the two $0B/$00 requests. Retire after the final coordinate refresh on 3204 and 3582."),
    (("P02",), "Player action costs", "p02-frost-actions.md",
     "At 733 split the residual 5,510 into 3,242 before the callee, 2,096 inside the walking action and 172 after it."),
    (("P02", "P04"), "Reservation controls", "p02-frost-piece-reservations.md",
     "Check 13 earlier explosions and both sparks. Age five is separated from four and six by the effect lifetimes."),
    (("P02", "P04"), "Explosion clock", "p02-frost-explosions.md",
     "Count 22 admitted ticks after setup. The $02/$05 handler reads the new marker. Watch the nine missed updates after 4034."),
    (("P02",), "Stored charge", "p02-frost-stock.md",
     "On 996 check ownership before energy. Returning to Buster on 997 changes the next palette selector before the blink tick."),
    (("B39", "B45"), "Mecha Arm grip", "b39-mecha-phase.md",
     "Align the five delays with the last link before the small-slot pass. Compare fall with release."),
    (("B52",), "Defeat flashes", "b52-x2-flashes.md",
     "Keep the burst row separate from white changes in the background and check the winning OBJ slot."),
    (("B58",), "Stag pillar", "b58-stag-pillar.md",
     "Compare the pre-scroll submission window and the still visible object at the left edge."),
    (("B60",), "Beetron fragments", "b60-beetron-pieces.md",
     "Separate a canceled burst at 56 from seven pieces clipped after the contact at 57."),
    (("B61",), "Morgun", "b61-morgun-display.md",
     "Compare the contact rectangle to the moving shot before checking visible pixels."),
    (("B68",), "Rabbit cockpit", "b68-rabbit-cockpit.md",
     "Check the first opaque pilot and chassis slots at equal priority."),
    (("B97",), "Pararoid weapon order", "b97-pararoid-competition.md",
     "Shift both shots up one pixel and check which slot reaches the center. Compare Giga Crush at age zero."),
    (("B99",), "Rising after a refill", "b99-x3-rising-refill.md",
     "Compare the first free jump visit with B held, released or pressed again. Read both action writes on release."),
    (("B99",), "Compiled recovery", "b99-x3-rising-comparison.md",
     "Check image and remaining ticks independently of speed and JUMP. The two pickup sizes retain different ticks."),
    (("B194", "B195"), "Doppler IV ascent", "b194-doppler-ascent.md",
     "Check the secondary origin, hatch release and the first body turn before the owner is set."),
    (("B195",), "Kaiser layers", "b195-kaiser-layers.md",
     "Check row 5 at the upward crossing, then the map destination and both scroll bytes on reveal."),
    (("B195",), "Kaiser overlap", "b195-kaiser-occlusion.md",
     "Compare the final linked part with high BG2 where both planes are opaque."),
    (("B195",), "Live Kaiser reveal", "b195-kaiser-display.md",
     "Compare physical VRAM, page, OAM and color on four distinct displays. Align the first new combat list on 6399."),
    (("B195",), "Kaiser display after defeat", "b195-kaiser-exit.md",
     "Compare the hide request at 7331, main mask at 7332 and physical OAM at 7333. The two 30-update waits take 60 and 78 displays."),
    (("B52", "B195"), "Sigma burst colors", "b52-sigma-colors.md",
     "Separate the projectile impact from 43 scheduled bursts per form. Compare the replacement row at 6743 and ordinary OBJ 2 at 7439."),
    (("B52", "B195"), "Kaiser tint", "b195-kaiser-tint.md",
     "Compare the hull to BG2 from 248. Check the hide signal on 643, OBJ 2 on 673 and the separate palette task on 674."),
    (("B195",), "Kaiser display controls", "b195-kaiser-projection.md",
     "Check scroll, priority and resource input on 6743. Isolate the tile tint on 6873. Preserve the held displays."),
    (("B195",), "Kaiser redirect", "b195-kaiser-redirect.md",
     "Distinguish the reflected player shot from the returning missile. Check terrain aim on 134, HP on 149 and OAM through 6578."),
    (("B195",), "Kaiser controller", "b195-kaiser-clock.md",
     "Align the next DMA with the producing visit. Check the 128-pixel H offset on BG2 and the final part’s priority."),
    (("B195",), "Kaiser body and shield", "b195-kaiser-wall.md",
     "Compare release 187 with 188 and 208 with 209 before attributing a miss to the layer order."),
    (("B202", "B205"), "X2 rain and color passes", "b205-storm-cost.md",
     "Measure the lower, upper and backdrop passes separately. Compare the same camera on visits 136 and 187."),
    (("B206",), "Wire Sponge pipe", "b206-sponge-pipe.md",
     "Check X at 1894 and 1978 with a half-pixel wind step before testing either foot."),
    (("B207",), "Sun and fog", "b207-sponge-sun-fog.md",
     "Compare both horizontal scroll channels and the fog row reload on visit 228."),
    (("B209", "B210"), "Wire Sponge cable", "b209-b210-sponge-cable.md",
     "Compare the two central rows during return and check the tip after the main slot retires."),
    (("B306",), "Armored Armadillo", "b306-armadillo-guard.md",
     "Separate the claimed threat from the contact slot and check guard bit 0 before the radial response."),
    (("B306",), "Armadillo idle timer", "b306-armadillo-clock.md",
     "Watch the repeated request after the fan. Both gameplay delays agree while the pose duration differs."),
    (("B306",), "Muzzle and wave order", "b306-armadillo-order.md",
     "Check the damage event before boss update at 54 pixels. Compare first wave contact at 55 and 80 pixels."),
    (("B306",), "Repeated reflection", "b306-armadillo-rebound.md",
     "At 80 pixels check the first reflected shot again on the next visit. Compare fan origin before the release time."),
    (("B307",), "Factory chute", "b307-factory-chute.md",
     "Test the platform during descent, rebound and compression, then re-enter the source column."),
    (("B308",), "Factory press", "b308-factory-press.md",
     "Check the restored draw position before applying the separate six-pixel correction at impact."),
    (("B309",), "Factory crawler", "b309-factory-colors.md",
     "Use OBJ 5 and both resource transfers before comparing frame 2. The neighboring actor owns the shots."),
    (("B310", "B312"), "Airport platforms", "b310-airport-returns.md",
     "Check support at horizontal offsets 21 and 22, then the order of the lift and passenger scans."),
    (tuple(f"B{i}" for i in range(314, 318)), "Storm Eagle boarding", "b314-airport-scene.md",
     "Compare the door, lift, player pose and both cannon claims on each boarding path."),
    (("B318",), "Thunder Slimer shield", "b318-slimer-shell.md",
     "Check BG2 above the terrain and body, below the small bubbles. Compare protection on 171 and 172."),
    (("B320",), "Thunder Slimer defeat", "b320-slimer-collapse.md",
     "Check the expanding mask, last body draw, room release and independent fragments in both phases."),
    (("B321", "B322", "B323"), "Spark Mandrill", "b321-mandrill-planes.md",
     "Check entrance masks, OBJ row 6 on arcs and the image 5 loop on defeat in both rooms."),
    (("B321", "B322", "B323"), "Mandrill profiles", "b321-mandrill-profile.md",
     "Separate the fade mask from the palette request. Check both physics settings on the last visible defeat pose."),
    (("B343",), "Rangda Bangda", "b343-rangda-orders.md",
     "Check if the nose survived before requesting the next wall opening. Compare both final burst phases."),
    (("B343",), "Rangda entrance", "b343-rangda-gate.md",
     "Record the global draw between the round count and the first eye selection after the gate."),
    (("B343",), "Green eye timing", "b343-rangda-window.md",
     "Use the first green command as zero. Test pellets at both boundaries and record the separate idle signal on 134."),
    (("B344",), "Octopus layers", "b344-octopus-layers.md",
     "Separate the boss queue from the plane sampled by both effects on creation. Check the first live insertion order."),
    (("B345",), "Mammoth trunk", "b345-mammoth-trunk-clock.md",
     "Check the ordinary profile on u445–602. Separate a still-attached child from the cut that releases at t519."),
    (("B344", "B345"), "Sigma III defeats", "b344-sigma3-defeat.md",
     "Check the water layer on each screen and whether the detached trunk drew on the last ordinary visit."),
    (tuple(f"B{i}" for i in range(346, 351)), "D-Rex", "b347-drex-planes.md",
     "Check the two planes, independent palette changes and the energy ball row."),
    (tuple(f"B{i}" for i in range(355, 360)), "Opening aircraft", "b355-aircraft.md",
     "Compare the incoming shots, horizontal flip, blade color math and the script timer during speech."),
    (("B353",), "Velguarder opening", "b353-velguarder-opening.md",
     "Keep the first health bar on $26. Check the order of $65 and $26 and the message acknowledgement before testing a shot."),
    (("B353",), "Velguarder defeat", "b353-velguarder-handoff.md",
     "Track the dog release at t849, the next bar at t1081 and the unlock at t1285 separately."),
    (("B353",), "Jedi slash", "b353-jedi-slash.md",
     "Measure the trigger after movement with the target descriptor. Check the first eligible contact on u35 and release on u53."),
    (("B353",), "Jedi volley", "b353-jedi-volley.md",
     "Check both decisions after the slash. Preserve the five shot times, seed and stale fractions on slot reuse."),
    (("B353",), "Jedi guard", "b353-jedi-guard.md",
     "Test guard and body in order. The muzzle may claim both visits. Count the charged Spark reflections before its rear hit."),
    (("B353",), "Jedi conversion", "b353-jedi-conversion.md",
     "Separate the first defeat from final victory. Check the manager callbacks on d603 and the independent formation request on d374."),
    (("B355",), "Carrier debris", "b355-carrier-debris.md",
     "Count submissions 0, 7, 8 on 2357–2359. The last two records release on 2435."),
    (("B353",), "Wolf hand", "b353-wolf-hand.md",
     "Follow the right hand through 23 outward steps, 60 waiting scans and 46 return steps. Separate rider displacement from a hit."),
    (("B353",), "Wolf volleys", "b353-wolf-volleys.md",
     "The hand competes with the fan and sweep. Measure the $1528 claim on u1353 and the delayed pair with six slots."),
    (("B355",), "Debris pixels", "b355-carrier-visibility.md",
     "Compare the 15 debris owners on displays 2359–2428. On 2360 the 34-column limit reveals seven pixels."),
    (("B355",), "Flight trails", "b355-aircraft-trails.md",
     "Compare the producer camera with the later object camera and keep pilot impacts separate."),
    (("B360", "B361"), "Mac room characters", "b361-mac-room.md",
     "Check character bank 1 at the change to Zero and all 203 replacements before the first Mac actor."),
    (("B361",), "Mac load signal", "b361-mac-transfer.md",
     "Compare the one-call signal after the last grant with the packaged layer selection. Test bank one separately."),
    (("B362",), "Maoh room", "b362-maoh-room.md",
     "Separate the door threshold from the BG2 reset, fade and the first two admitted hits."),
    (("B362",), "Maoh background clock", "b362-maoh-plane.md",
     "Start the threshold on 488. Drive fade progress from the loader while retaining the BG2 tracking calls."),
    (("B362",), "Maoh floor and victory", "b362-maoh-floor.md",
     "Check the eleventh write on impact, then the landing at 2110 and victory at 4356."),
)


def snapshot(source):
    rows = base.parse(source)
    candidates = [i for i, line in enumerate(source.splitlines(), 1)
                  if re.match(r"\s*\|\s*[ABGP]\d+\b", line)]
    base.require([r["line"] for r in rows] == candidates, "Malformed field row")
    return dict(schema=1, revision=REVISION, blob=BLOB, path=REPORT, rows=rows)


def check_revision(old_source, new_source):
    def indexed(source):
        lines = source.splitlines()
        rows = snapshot(source)["rows"]
        base.require([r["id"] for r in rows] == list(CASES), "Different revision set")
        return {r["id"]: (r["status"], lines[r["line"] - 1]) for r in rows}
    old, new = indexed(old_source), indexed(new_source)
    base.require(tuple(k for k in new if old[k] != new[k]) == REVISED, "Review updated field text")
    moved = {k: (old[k][0], new[k][0]) for k in new if old[k][0] != new[k][0]}
    base.require(moved == dict.fromkeys(MOVED, ("Testing", "Unlabelled")), "Review moved labels")
    for key in MOVED:
        cell = base.ROW.fullmatch(new[key][1].strip())[3]
        base.require(cell.startswith("[Field report]("), "Expected the report before the result")
    for k in ("B348", "B349", "B350", "B355"):
        label = "Partial" if k == "B355" else "Testing"
        base.require("). " + label + ". " in new[k][1], "Review inline disposition")


def check_latest(earlier, current, expected=LATEST):
    """A changed test description can have the very same label, ID and line."""
    a, b = (snapshot(text)["rows"] for text in (earlier, current))
    base.require(a == b and [r["id"] for r in a] == list(CASES), "Review label, ID or line movement")
    before, after = earlier.splitlines(), current.splitlines()
    changes = []
    for row in a:
        i = row["line"] - 1
        if before[i] != after[i]:
            left, right = (base.ROW.fullmatch(line.strip()) for line in (before[i], after[i]))
            base.require(left[2] == right[2], "Review a changed request")
            changes.append(row["id"])
    base.require(tuple(changes) == expected, "Review the latest implementation edits")


def from_git():
    spec = REVISION + ":" + REPORT
    blob = subprocess.check_output(["git", "rev-parse", spec], cwd=base.ROOT, text=True).strip()
    base.require(blob == BLOB, "Register blob changed")
    current = subprocess.check_output(["git", "show", spec], cwd=base.ROOT).decode("utf-8")
    old = subprocess.check_output(["git", "show", PRIOR + ":" + REPORT], cwd=base.ROOT).decode("utf-8")
    middle = subprocess.check_output(["git", "show", INTERMEDIATE + ":" + REPORT], cwd=base.ROOT).decode("utf-8")
    check_revision(old, middle)
    before_dash = subprocess.check_output(["git", "show", BEFORE_DASH + ":" + REPORT], cwd=base.ROOT).decode("utf-8")
    check_latest(middle, before_dash, PRIOR_EDITS)
    before_turn = subprocess.check_output(["git", "show", BEFORE_TURN + ":" + REPORT], cwd=base.ROOT).decode("utf-8")
    check_latest(before_dash, before_turn)
    before_support = subprocess.check_output(["git", "show", BEFORE_SUPPORT + ":" + REPORT], cwd=base.ROOT).decode("utf-8")
    check_latest(before_turn, before_support)
    check_latest(before_support, current)
    return snapshot(current)


def validate(data):
    base.require(set(data) == {"schema", "revision", "blob", "path", "rows"} and
                 (data["schema"], data["revision"], data["blob"], data["path"]) == (1, REVISION, BLOB, REPORT),
                 "Changed register pin")
    rows = data["rows"]
    base.require([r["id"] for r in rows] == list(CASES), "Missing, moved or duplicate register ID")
    previous = 0
    for row in rows:
        base.require(row.keys() == base.FIELDS and row["status"] in LABELS and
                     type(row["line"]) is int and previous < row["line"], "Invalid register row")
        previous = row["line"]
    old = json.loads(base.DATA.read_bytes())
    base.check(old)
    reference = {r["id"]: r["status"] for r in old["rows"]}
    base.require(reference.keys() <= set(CASES), "Prior case missing from the register")
    return reference


def render(data):
    previous = validate(data)
    latest = {r["id"]: r for r in data["rows"]}

    def link(key):
        return f"[{key}]({URL}#L{latest[key]['line']})"

    new = [k for k in latest if k not in previous]
    differences = [k for k in latest if k in previous and previous[k] != latest[k]["status"]]
    counts = Counter((key in previous, row["status"]) for key, row in latest.items())
    lines = [
        "# Field reports at the December 31 implementation checkpoint", "",
        f"The [register at `{REVISION[:9]}`]({URL}) contains **{len(latest)} cases**. "
        f"All {len(previous)} IDs from the [earlier evidence index](field-evidence.md) are present. "
        f"{len(differences)} changed their leading label. The {len(new)} additions include "
        f"{link('A18')} before the B series, so compare by ID even when a source line has moved.", "",
        "The labels describe the first words of the implementation column. Covered can refer "
        "to a single rule. A row with no leading label can already contain test results. "
        "For example, read " + link("B128") + " before assigning the miniboss again. "
        "These counts measure the register only. See the [research handoff](research-handoff.md) "
        "for ROM bytes, tested instructions and whole-scene parity.", "",
        "| Label | Earlier IDs now | Added IDs | Total |",
        "| --- | ---: | ---: | ---: |",
    ]
    for label in LABELS:
        a, b = counts[True, label], counts[False, label]
        lines.append(f"| {label} | {a} | {b} | {a + b} |")
    lines.extend(["", "## Changes to earlier cases", ""])
    for before, after in sorted({(previous[k], latest[k]["status"]) for k in differences}):
        ids = [k for k in differences if previous[k] == before and latest[k]["status"] == after]
        lines.append(f"- {before} → {after} ({len(ids)}) · " + ", ".join(map(link, ids)))
    intermediate = URL.replace(REVISION, INTERMEDIATE)
    before_dash = URL.replace(REVISION, BEFORE_DASH)
    before_turn = URL.replace(REVISION, BEFORE_TURN)
    before_support = URL.replace(REVISION, BEFORE_SUPPORT)
    lines += ["", f"## Edits since {BEFORE_SUPPORT[:9]}", "",
              f"The [December 27 register]({before_support}) retains the same 430 IDs and leading labels. "
              "The [December 31 update](field-addendum-2026-12-31.md) adds B400–B409 separately "
              "and revisits B220, B227 and B275. Keep the ten additions outside this historical total.", "",
              "- " + link("P01") + " · The managed Neons route reaches 529 with 1,880 arrival checks. "
              "Compare [the two owners on 530](p01-neons-invisible-satellite.md), the "
              "[life and heart](p01-neons-life.md) and [later slopes](p01-neons-climb.md).",
              "- " + link("P02") + " · The managed shoulder check covers 770 clocks on 733. "
              "Of the 8,054 remaining at that checkpoint, 5,510 belong to the "
              "[action](p02-frost-actions.md) and 2,544 to the [player return](p02-frost-tail.md). "
              "Use the [effect controls](p02-frost-piece-reservations.md) for a separate divergence on 3166.", "",
              f"## Changes from {BEFORE_TURN[:9]} to {BEFORE_SUPPORT[:9]}", "",
              f"The [previous register]({before_turn}) has the same 430 IDs, leading labels and line numbers. "
              "The following two results changed.", "",
              "- " + link("P01") + " · Neons reached display 524. The two routes checked 1,840 arrival times. "
              "The next checks were the air dash exit on 525 and the later Burner contacts.",
              "- " + link("P02") + " · The original player accounts for 8,824 clocks at 733. "
              "Keep the [three calls](p02-frost-shoulders.md) separate from the "
              "[five other spans](p02-frost-residual.md) and the display services. "
              "Recheck the managed integration before changing the case status.", "",
              f"## Previous edits from {BEFORE_DASH[:9]} to {BEFORE_TURN[:9]}", "",
              f"The [earlier register]({before_dash}) also retained its 430 labels.", "",
              "- " + link("P01") + " · The air dash and the returning shield bring the Neons checks to "
              "1,760 arrival times. The surviving Reploid on display 515 was the next check. "
              "The [dash exception](p01-neons-air-dash.md) describes the earlier planner at `8a7af9301`.",
              "- " + link("P02") + " · Separating the player prepass from three terrain reads across 5,482 "
              "inputs accounts for 20,713,808 clocks. At 733 the gap fell from 12,622 to 8,824 clocks. "
              "The next interval starts with shoulder selection at `04:804B`.", "",
              f"## Earlier edits from {INTERMEDIATE[:9]} to {BEFORE_DASH[:9]}", "",
              f"Fifteen results changed since the [intermediate register]({intermediate}). "
              "The IDs, leading labels and line numbers stayed the same.", "",
              "- " + link("P01") + " · The two Neons approaches reached 1,712 arrival times at that checkpoint.",
              "- " + link("P03") + " and " + link("P04") + " · Six Penguin transfer controls now use the "
              "current dispatcher. Separate these from the snow routes and the Catfish wall kick checks.",
              "- " + link("B348") + " and " + link("B349") + " · The D-Rex head and jaw flash a visit apart. "
              "The energy ball stays on OBJ 5. Device output remains a separate check.",
              "- " + link("B355") + " · The implementation team expanded the paired aircraft checks to 753,000 "
              "opaque samples. Debris, post-crash reuse and final composition remain open. See their "
              f"[updated limits]({URL.rsplit('/', 1)[0]}/b355-aircraft-trails.md) before repeating a capture.",
              "- " + link("B379") + " and " + link("B397") + " · Two questions still need evidence from "
              "the target machine. Measure frame times in the packaged Direct3D 9 scene and check the "
              "affected installation separately.",
              "- " + link("B387") + " and " + link("B388") + " · Distinguish the 17 player poses from "
              "the projectile, and check both Neon Tiger claw paths against the task clock.",
              "- " + ", ".join(map(link, ("B389", "B391", "B394"))) + " · Keep the REX entrance, "
              "the 32 to 29 HP recovery and the dialogue window as distinct comparisons.",
              "- " + link("B395") + " and " + link("B399") + " · The fusion room excludes X and the meters "
              "from its sample count. The palm check includes two misses and both health outcomes.", ""]
    earlier = URL.replace(REVISION, PRIOR)
    lines += [f"## Earlier edits from {PRIOR[:9]} to {INTERMEDIATE[:9]}", "",
              f"Twelve entries changed from the [earlier register]({earlier}). "
              "Ten now lead with the field report link where the previous text started with Testing. "
              "This accounts for the shift from 86 to 76 leading Testing labels and from 122 to 132 "
              "unlabelled entries. It establishes no change in technical coverage by itself.", "",
              "- D-Rex · " + ", ".join(map(link, MOVED[:5])) + ". "
              "Check the jaw after the two setup sweeps. The last three entries still say Testing after the link.",
              "- X3 aircraft · " + ", ".join(map(link, MOVED[5:])) + ". "
              "B355 explicitly remains partial. Separate the diagonal trail and falling plane from the thirteen "
              "pellet impacts. The other four entries report new pilot, saber and speech checks.",
              "- " + link("B388") + " and " + link("B399") + " keep the same prefix category. "
              "Their revised text records the Tiger palette and both palm return paths.", ""]
    lines += ["## Research controls for the implementation review", "",
              "The links below add evidence without revising the team's labels. "
              "Each report gives its own revision and exclusions.", "",
              "| Original rows | Study | First comparison |", "| --- | --- | --- |"]
    for ids, name, path, comparison in STUDIES:
        base.require((base.FOLDER / path).is_file(), "Missing study " + path)
        lines.append(f"| {', '.join(map(link, ids))} | [{name}]({path}) | {comparison} |")
    lines += ["", "## Explicit requests still in review", "",
              "Follow the link to see the acceptance condition in the original row. "
              "These groups include both earlier and newly added IDs. Recheck the target revision before assigning work."]
    for label in ("Open", "Partial", "Testing"):
        keys = [k for k in latest if latest[k]["status"] == label]
        if not keys:
            continue
        lines += ["", f"### {label} ({len(keys)})", ""]
        for start in range(0, len(keys), 8):
            lines.append("- " + " · ".join(map(link, keys[start:start+8])))
    lines += ["", "## Reproduction", "",
              "The [machine-readable index](field-progress.json) retains all IDs, labels and line numbers. "
              "Run `python -B tools/parity/native_field_progress.py --check-source` with the pinned "
              "Git objects available. Use `--write` to rebuild both files. With no flags only the "
              "tracked index, evidence links and generated page are required.", ""]
    return "\n".join(lines)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-source", action="store_true")
    args = parser.parse_args()
    data = from_git() if args.write or args.check_source else json.loads(DEST.read_bytes())
    page = render(data)
    payload = json.dumps(data, ensure_ascii=False, indent=2) + "\n"
    for path, expected in ((DEST, payload), (PAGE, page)):
        if args.write:
            path.write_text(expected, encoding="utf-8", newline="\n")
        else:
            base.require(path.read_text(encoding="utf-8") == expected, "Stale " + path.name)
    print(len(data["rows"]), "IDs checked at", REVISION[:9])


if __name__ == "__main__":
    main()
