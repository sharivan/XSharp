# B162 · Separating visible scrap from damaging scrap

**The jumping control loses one HP to a shot that shares zero
opaque points with X.** Even the nearest pixel centers are three
pixels apart on that command. Compare the contact rectangles
before testing sprite overlap. A different hit earlier in the same
room shows a scrap effect obscuring part of the attacker.

## Timing and ownership

Use the [long input path and CPU forks](b162-pararoid-shot.md).
All 1,240 visits after the 568-input Slope Jumps recording are
synthetic. The CPU identifies the actor by D at `$08:D9E9`.
For input +`s` compare the HP and submissions in sample `568+s`
and the resulting picture in `568+s+1`. The display already on
screen at the moment of the debit comes from the preceding
command. No image from the field report is aligned to this path.

The [display test](../../../tools/parity/test_linux_x2_pararoid_shot.py)
compares the original composite and the OBJ-only output. It counts
distinct opaque points of one actor after scanline fetch, before
covering objects or backgrounds. The X mask is the union of `$09D8`
and any submitted body, leg and arm slots at `$0B08/$0B28/$0AE8`.
Distance is the smallest maximum of the horizontal and vertical
pixel-center distances. Zero means at least one common point.
A distance of one can mean adjacent pixels.

| Visit | HP after service | Attacker tested | Ink | Visible | Shared with X | Distance | First visible point and OAM slot |
|---:|---:|---|---:|---:|---:|---:|---|
| +541 | 28 | Upper guard D98 | 265 | 216 | 45 | 0 | (192,151) · 50 |
| +542 | 27 | Upper guard D98 | 265 | 141 | 63 | 0 | (196,151) · 49 |
| +543 | 27 | Upper guard D98 | 265 | 244 | 21 | 0 | (192,151) · 45 |
| +1107 | 27 | Rear arm ED8 | 201 | 78 | 0 | 17 | (233,131) · 66 |
| +1108 | 26 | Rear arm ED8 | 201 | 66 | 0 | 13 | (233,136) · 66 |
| +1109 | 26 | Rear arm ED8 | 201 | 78 | 0 | 5 | (233,142) · 58 |
| +1222 | 26 | Shot 1318 | 53 | 53 | 0 | 38 | (215,146) · 16 |
| +1234 | 26 | Shot 1318 | 53 | 53 | 0 | 5 | (173,148) · 16 |
| +1235 | 25 | Shot 1318 | 53 | 53 | 0 | 3 | (169,149) · 16 |
| +1237 | 25 | Rebound 1318 | 53 | 53 | 0 | 1 | (173,150) · 16 |

The guard already intersects X's ink at +541. At +542, ID `$2B`
at `$1A58` wins 61 of the guard's points, starting at (194,151)
in OAM 28. The two submitted effects of that ID win 120 points
in total, none over X. The leg slot wins 58 other guard points
and X wins five. The remaining 141 show the guard. Silencing the
guard alone still leaves a center contact on the exact vertical
boundary. The [two-strength control](b162-pararoid-shot.md#which-part-hit-x)
is necessary to preserve all 28 HP.

At +1108 side E98 obscures 135 of ED8's 201 points. The contact
descriptor `$06:C407` still accepts X. At +1235 there is no
submitted ID `$2B` effect in the small pool. The real projectile
is ID 6 at `$1318`. Its command uses selector 00, group 14 hex,
pose 47 decimal and attribute `$29`. The final 8×8 entry is
slot 16 at (166,149), tile `$5C`. Its first visible sample
uses palette index 207. Every one of its 53 opaque points wins.

The shot first appears after +1222. It has no entry after +1221
despite the live slot. It still draws on the damaging visit even
though the actor ends in state 4. The rebound skips +1236 and
+1238 and draws again on +1237 and +1239. At the closest visible
approach the previous hit has already happened. Omitting Jump
prevents the debit in the CPU fork. That fork has no corresponding
image in this check.

## Repeat and limits

After the [two private captures](b162-pararoid-shot.md#repeat)
set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_PARAROID_SHOT`. From
`tools/parity` run `python -B -m unittest -v test_linux_x2_pararoid_shot`.
The [room observer](b164-pararoid-display.md) verifies the command,
PPU state and following OAM, VRAM and CGRAM. The 27 selected pairs
cover the neighbors of the first two hits and every command with a
following image from +1219 onward. No monitored component loses a
tile to the 34-column limit on these pairs. Both processes logged
one Waterbox hash warning and two X11 BadMatch messages and reached
the expected end with matching simulation logs. Only the two named
views were measured. The four [possible shot art records](b162-pararoid-scraps.md)
and other rooms need their own display checks.
