"""Regenerate the numeric X3 aircraft review from two private cold starts."""

import argparse
from pathlib import Path

from native_x3_aircraft import ZERO, SABER, X, asm, measure
from native_x3_aircraft_replay import collect

DEST = asm.ROOT/"docs/parity/cloud-reviews/b355-aircraft.md"
NAMES = {X: "X", SABER: "Saber", ZERO: "Zero"}


def static(cells):
    rows = []
    for (owner, pose), c in cells.items():
        size = sum(r[2] for r in c.rows)
        rows.append(f"| {NAMES[owner]} | {pose} | {asm.label(c.assembly)} / {asm.offset(c.assembly):06X} | "
                    f"{c.transfer} | {c.source_pose} | {size} | {c.parts} | {c.opaque} | {c.changed} |")
    return """# X3 opening aircraft and dialogue, B355–359

The USA image has SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`.
All file offsets exclude the copier header. Addresses, attributes and
group IDs are hexadecimal. Pose numbers, sizes, times and pixel counts
are decimal. The two live experiments below use the same revision.
X1 and X2 do not enter this X3 stage 00 sequence.

## CPU and CX4 controls

The [pose queue](../native-code/x3/x3-service-04bca2.md) at $04:BCA2
(file $023CA2) takes a pending pose at +$17 and tile bias at +$18.
Run the original writer with DBR $06, M8/X8 and an empty queue. Check
the records at $0500, $A4 cursor, $1F38 charge and cleared pending bit.
Resolve group and cell through $0D:8000 using the low seven pose bits.
Run the actual $03:8F70 packer and CX4 command zero for each isolated
actor at (128,112) with 16 reserved entries. Keep the first opaque part
at every point. The source column names the pose supplying resident
tiles, including when a list is empty. Repeated list addresses alone
do not imply identical assemblies.

| Actor | Pose | Assembly bus / file | List | Source | Bytes | Parts | Opaque | Changed |
| --- | ---: | --- | --- | ---: | ---: | ---: | ---: | ---: |
""" + "\n".join(rows) + """

**X.** Group $00 uses $05:CE45. The control clears only horizontal
flip ($62 to $22). Changed counts native opaque coordinates whose
first nonzero index is different or absent in that control. Each
reflection satisfies x′ = 255 − x. The native part anchor correction
is −dx − side and bit 6 of each part is toggled. Poses 41 and 46
both start at $2E:8940 with a 1088-byte page. The standing pose
starts at $2D:8000. Preserve distinct part order even on a shared page.

**Saber.** The [owner](../native-code/x3/x3-shared-03a85c.md) uses
D=$0CC8, DBR $06, M8/X8. At $03:A85C (file $01A85C) the isolated
camera (2338,256) gives (2594,480) and attribute $3C. The two calls
to $01:804A install $0C:B580 and $0C:B5A0 at $04C0 and $04E0. The
[child](../native-code/x3/x3-shared-03bb11.md) uses D-independent
slot $10D8 in the empty-pool test. Group $50 uses $05:E6E0. The
control substitutes the FlightSaber row $0C:A460 from XSharp
`79557df3` before any blending. All five used indices 1, 6, 7, 8
and 9 change. At index 7 the native BGR555 word is $338C versus
$5A3A in that control. Keep Zero's separate row and the carrier
flash independent.

```asm
03:A875  REP #$10         ; A8, X/Y16 for both palette calls
03:A87D  JSL $01804A      ; X=$0050 Y=$00D0, Zero
03:A887  JSL $01804A      ; X=$0070 Y=$00D2, blade
03:A92D  BIT $0F          ; separate airborne visit, M8/X8
03:A92F  BMI $A964        ; marker bit 7 wins even when bit 6 is set
03:A931  BVC $A95F        ; bit 6 clear skips the search
03:A933  JSL $02D8C4      ; success returns Z=1, X16
03:A937  BNE $A95F        ; no slot skips the child writes
03:A94B  LDA $11          ; owner attributes after child ID $8202 and bias $28
03:A94D  AND #$70
03:A94F  ORA #$0E
03:A951  STA $0011,X      ; $3E selects OBJ row 7
```

**Zero.** Group $4A uses $05:D6A8. Compare poses 0 and 99 at the same
anchor using the same $31:8000 page. The extra first part overlaps
62 opaque points, changes four indices and leaves the silhouette
unchanged. Rendering in reverse priority can lose the mouth.

The [window request](../native-code/x3/x3-shared-03a85c.md) at
$03:A99D (file $01A99D) posts message $30, saves selector $50 at
+$43, selects $87 and leaves +$3C at 60. Run the
[wait](../native-code/x3/x3-shared-03b23b.md) to the submission
boundary at $02:D636 with one supplied input triple per visit.

```asm
03:BAD1  LDA $1F3F        ; file $01BAD1, D=$0CC8, DBR=$06, M8/X8
03:BAD4  BPL $BAEE        ; clear sign advances $0E to $10, selects saved $50
03:BAD6  LDA $1F51        ; wait signal from the previous window update
03:BAD9  BNE $BAE2
03:BADB  LDA $1F50        ; speaker visibility counter
03:BADE  CMP #$01
03:BAE0  BEQ $BAE6        ; tick when visibility is one and wait is zero
03:BAE2  LDA $0F
03:BAE4  BEQ $BAEA        ; otherwise freeze only after the marker clears
03:BAE6  JSL $04B94A      ; decrement +$13, load the next record on expiry
03:BAEA  JML $02D636      ; submit even when the timer is held
```

The two records $3F:CD84 and $3F:CD87 (files $1FCD84 and $1FCD87)
last eight eligible visits each. They set (+$0F,+$17) to ($00,$80)
and ($80,$E3). A wait can therefore finish pose 99, then hold pose
0. Leaving the wait selects $3F:CEBD with timer 80. The counter at
+$3C is still 60 at this boundary.
"""


def intervals(segments):
    return ", ".join(f"{start}–{end}" for start, end in segments)


def live(results):
    effects = "\n".join(f"| {key} | {start}–{end} | {total} | {distinct} |"
                        for key, (start, end, total, distinct) in results["effects"].items())
    pilots = "\n".join(f"| {pose} | {start}–{end} | {total} | {points} |"
                       for pose, (start, end, total, points) in results["pilots"].items())
    blade = "\n".join(f"| {i} | {intervals((results['slash'][i],))} | {points} | {mixed} | {different} |"
                      for i, (points, mixed, different) in results["blade"].items())
    points, mixed, different = map(sum, zip(*results["blade"].values(), strict=True))
    first, second, third, fourth = results["witnesses"].values()
    start, end, ticks, finishing, differences = results["mouth"]
    return f"""
## Display evidence

Both experiments run continuously from power-on in BizHawk 2.11 Linux
under Xvfb, BSNESv115+ and the pinned CX4 firmware. Lua supplies
Start only at inputs 636 and 720 before the stage. Clock throttle is
100%, frame skip zero, sound off, turbo off. Pause is used only at the
boundaries. The two experiments have different controller streams.
Neither uses a movie, restored state or memory writes.

* **Neutral** continues with no buttons through display 3700.
* **Held** holds A from input 2418 through 2730 and continues with no
  buttons through display 2940. It also records low WRAM and a short
  full-VRAM window. No speed setting changes.

Display 0 is the initial sample. Through 2417 inclusive, compare all
five domain hashes per display (WRAM, VRAM, CGRAM, OAM, APURAM) and
the complete decoded RGB stream. Through the common capture interval
compare the command list, including actor identity, camera and order.
From 1200, observe $03:8DAE, $03:8F70, $03:8DEC and $03:8DF0 and
the NMI path $7E:2000 to $7E:2043. One completed command precedes the
next OAM transfer in each measured pair. Check the actual projected
entries and hidden tail on every linked display from 1201. The
reserved prefix is outside that projection. Pixel counts include
only points with no earlier opaque OBJ, including reserved entries,
and exclude offscreen coordinates. Reject line or tile overflow.

### B355. Incoming effects and the two weapon slots

Counts below cover the neutral experiment. A submitted record may be
clipped or transparent. The first-to-last range may contain gaps.

| Kind | Displays | Submissions | Distinct displays |
| --- | --- | ---: | ---: |
{effects}

The [diagonal producer](../native-code/x3/x3-shared-07fd20.md) at
$07:FD20 tests $09CB & 7. Its small records have ID $10, group $A8,
attribute $2B. The first $1838 submission at 1287 has its anchor
at (77,−10). At 1289 it is (85,2), pose 5, queue 8, and
{first} pixels match the raw palette. The four initial
[aircraft](../native-code/x3/x3-actor-14.md) use ID $14 variants
0–3. The falling path $07:BBF4 calls $07:BBFF and then $04:D6FB
with cadence mask 3. Track the distinct secondary family
$0502/$08/$24. At 1591, $1898 gives {second} matching points from
pose 5 in queue 0. The table groups all matching records across
the scene, without attributing each one to a particular aircraft.

The later pellets use $0000/$08/$64. Slot $10D8 gives {third} points
at 2099 and $1118 gives {fourth} at 2203. The 13 early exposures
of $10D8 precede its reuse for the blade. The $0317 carrier
changes attribute from $69 to $61 for the flash. The initial
diagonals and fall effects must therefore be checked separately
from the player projectiles. No additional enemy shot or collision
is inferred from a diagonal crossing the screen.

### B356 and B358. Rider, firing pose and landing

Neutral capture. Compare every byte requested by the pose with
the OBJ page actually present on each listed display, plus the
complete CGRAM row at $0C:A400. The last column checks RGB
against the first displayed image of that pose.

| X pose | Displays | Count | Matching points on first display |
| ---: | --- | ---: | ---: |
{pilots}

X retains $62 (row 1, OBJ2, H set) through the ride, shot and
standing dialogue. His anchor is (96,175) at rest and Zero's is
(134,167). All 525 standing points also match at 2415, 2516 and
2524. There is no missing face tile or additional eye upload
needed to reproduce those observations.

### B357. Blade color through the switch

Use the held experiment's full VRAM samples before A is pressed.
Through 2206, $2109=$09 selects the horizontal BG3 map, $212C/D
are $13/$04 and $2130/31 are $02/$7F. Use both writes to $2111
and $2112 with source y + 1. Average each five-bit channel with
the opaque BG3 subscreen sample, rounding down. Beginning at 2207,
mid-pose 10, $2109=$0A, $212D and $2130/31 are zero. The blade
now uses the unblended color. Test the same treatment with the
alternate row, varying only the palette.

| Pose | Displays | Matching points | Mixed | Different with $0C:A460 |
| ---: | --- | ---: | ---: | ---: |
{blade}

All {points} checked samples agree with the decoded display,
including {mixed} mixed samples. The alternate row changes
{different} of these samples. The raw CGRAM row is $0C:B5A0
throughout, even where the blend masks a color difference.

### B359. Time spent on pose 99

* **Neutral** displays pose 99 on {intervals(results['neutral'])}.
  The window remains open through the end of the capture.
* **Held** displays pose 99 on {intervals(results['accelerated'])}.
  The owner enters $0E at {start} and leaves it for $10 at {end}.

For the second experiment, replay $03:BAD1 using $1F3F, $1F50
and $1F51 from the preceding low-WRAM sample. Check substep,
marker, timer, script pointer, pending pose and next submission
on every visit. Of {ticks} timer ticks, {finishing} finish an active
record outside the usual visible-and-printing condition. Mapping
the same incoming $1F51 directly to 99 if nonzero and 0 otherwise
disagrees on {differences} of {end-start-1} interior visits. In
the neutral experiment the first pose change at 2516 alters
{results['speaking']} actual RGB samples compared with 2515. The
same footprint returns exactly to idle colors at 2524.
"""


def evidence(results):
    text = """
## XSharp handoff

This source review uses master `79557df3`. It makes no claim of
measured managed rendering parity.

* **B355.** In `X3IntroScene.cs` the launch sites create the four
  planes, carrier, partner and player weapons. Check separate
  small-pool scheduling, especially the $10 and $0502 effects.
  The $09CB clock, random calls and allocation outcomes matter.
* **B356 and B358.** The FlightX precache uses the ordinary
  `NativeObjectBank.cs` overload with horizontal normalization off.
  `PlayerPoseEffects.cs` supplies the body to `Animation.Render`
  without a scene direction or palette. The generic mirror predicate
  depends on the animation and the pilot's default direction. A
  plain default-facing pilot can therefore omit the native H bit.
  Compare the final reflected geometry before modifying the eye
  tiles. As a separate color control, indices 1 and 13 swap two
  greys in the base `Player.PALETTE` versus $0C:A400. Substituting
  that row affects 26, 19 and 19 isolated points on 41, 46 and 0.
  The actual palette binding and reported eye defect still need
  a matched host capture.
* **B357.** In `build/StageEffectResources.targets` FlightSaber
  selects $0C:A460. Check $0C:B5A0, including the change in color
  math during pose 10. Keep the three inherited transfers.
* **B359.** `X3IntroScene.cs` assigns `Speaking = signals.Mouth != 0`
  and `X3IntroPartner.cs` selects 99 or 0 directly. The
  [window controller](../native-code/x3/x3-shared-00e66f.md)
  exposes a wait signal. Retain the marker and duration across
  visits, take the previous signals and submit the first part
  of 99 before the rest of the body. The mismatch count above
  tests this one expression with original inputs, independently
  of any additional host scheduling differences.

## Reproduction

Run in `tools/parity` with the private X3 image set in
`XSHARP_TEST_ROM_X3`. Set `XSHARP_TEST_X3_AIRCRAFT` to a new
private folder outside Git. Use the pinned EmuHawk executable and
CX4 firmware paths for `EMU` and `CX4`. The two runs write
private evidence there. Only this numeric report belongs in Git.

```sh
python -B linux_x3_aircraft.py "$XSHARP_TEST_X3_AIRCRAFT/normal" "$EMU" "$XSHARP_TEST_ROM_X3" "$CX4"
python -B linux_x3_aircraft.py "$XSHARP_TEST_X3_AIRCRAFT/held" "$EMU" "$XSHARP_TEST_ROM_X3" "$CX4" --advance
python -B x3_aircraft_review.py "$XSHARP_TEST_X3_AIRCRAFT" --write
python -B -m unittest test_x3_aircraft
```

The generator compares without writing when `--write` is omitted.
CPU and CX4 tests require the private image. Live validation also
requires Pillow and the two runs. Hashes are SHA-256 over each CSV
file or concatenated decoded samples in display order. The common
RGB digest through 2417 is `""" + results["common"] + """`.
"""
    for name, (frames, count, hashes, rgb, low, warnings) in zip(
            ("Neutral", "Held"), results["receipts"], strict=True):
        text += f"""
### {name} receipt

{frames} images, {count} distinct OBJ pages. The process log reports
{warnings['waterboxHashMismatch']} Waterbox hash warnings and {warnings['x11BadMatch']} X11 BadMatch messages.
The Lua completion, frame sequence, RGB comparison on the common
route and matched OBJ samples are checked independently.

* Domain CSV `{hashes[0]}`
* State CSV `{hashes[1]}`
* Event CSV `{hashes[2]}`
* RGB `{rgb}`
"""
        if low:
            text += f"* Low WRAM from display 2095 `{low}`\n"
    return text


def render(cells, results):
    return static(cells)+live(results)+evidence(results)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X3")
    cells = measure(image)
    report = render(cells, collect(args.folder, image, cells))
    if args.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    elif DEST.read_text(encoding="utf-8") != report:
        raise SystemExit("Different aircraft report. Review before regenerating.")


if __name__ == "__main__":
    main()
