# B353 · Wolf Sigma's commanded hand, rider and hit windows

With X at (128,176), the right hand at (198,112) takes **23 outward steps**
and waits 60 scans at (133,177). Its 46 return steps can carry a standing
player from (133,149) to (198,84). Leaving X on the floor instead gives
74 separate opportunities for a hit. The first extra overlap
flag appears a visit before the first possible hit.

## Scope and material

This follows [R206](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r206-x1-final-encounter-b353)
in X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. Start from the same
[u1192 conversion checkpoint](b353-jedi-conversion.md) as the
[first volleys](b353-wolf-volleys.md). Hold only $1F43 at zero on u1193
and restore it before u1194. The existing random stream then chooses
the right-hand branch. By the end of u1196 the owner $65 in $0E68 has
+$02=2, the command word $1F40 is one and the $6B records in $0EA8 and
$0EE8 are in states (6,0) and (8,2). The second hand independently
emits a $30 in $1428 on u1249 at (57,112). The right later reuses the
same slot on u1380 at (198,112).

The previous [scan control](../../../tools/parity/test_x1_sigma_handoff.py)
entered the command tail directly. Here the preparatory marker, target
and distance calculation, both motion phases and the firing marker all
execute. The [hand listing](../native-code/x1/x1-actor-6b.md) gives the
static controller. Read u as consecutive admitted scans. Run the hostile
pass before the regular and small pools with the same service boundaries
as the two volleys. Omit the player's own movement pass. Main-path body
contact stays closed and player HP retains its zero low bits. The controls
below change player inputs to the collision and direction services only.

Address pairs are bus and headerless file offset. Coordinates, sector
numbers, steps, timers and indices are decimal. Dollar-prefixed values
are hexadecimal.

## Timing and return

The following values are **after** each scan except for the separate
command sample when the earlier owner polls. +$01 selects the hand state,
+$02 its step, +$38 the countdown and +$37 the orbit phase. +$04 and +$07
are fractions in units of 1/256 pixel.

| u | Owner +$02 | State,step | Position | Fractions | Sector read | +$38 | +$37 | Command poll → end | Owner +$33 |
|---:|---:|---|---|---|---:|---:|---:|---|---:|
| 1197 | 2 | 6,2 | (198, 112) | (0, 128) | — | 0 | 24 | 1 → 1 | 0 |
| 1232 | 2 | 6,2 | (198, 112) | (0, 128) | — | 0 | 24 | 1 → 1 | 0 |
| 1233 | 2 | 6,4 | (198, 112) | (0, 128) | 20 | 23 | 24 | 1 → 1 | 0 |
| 1234 | 2 | 6,4 | (195, 115) | (46, 82) | — | 22 | 24 | 1 → 1 | 0 |
| 1249 | 2 | 6,4 | (152, 157) | (224, 160) | — | 7 | 24 | 1 → 1 | 0 |
| 1255 | 2 | 6,4 | (135, 174) | (244, 140) | — | 1 | 24 | 1 → 1 | 0 |
| 1256 | 2 | 6,6 | (133, 177) | (34, 94) | — | 60 | 24 | 1 → 1 | 0 |
| 1315 | 2 | 6,6 | (133, 177) | (34, 94) | — | 1 | 24 | 1 → 1 | 0 |
| 1316 | 2 | 6,8 | (133, 177) | (34, 94) | — | 0 | 24 | 1 → 1 | 0 |
| 1317 | 2 | 6,8 | (134, 175) | (139, 245) | 4 | 0 | 24 | 1 → 1 | 0 |
| 1358 | 2 | 6,8 | (192, 118) | (140, 90) | 5 | 0 | 24 | 1 → 1 | 0 |
| 1359 | 2 | 6,8 | (193, 116) | (245, 241) | 4 | 0 | 24 | 1 → 1 | 0 |
| 1360 | 2 | 6,8 | (195, 115) | (142, 190) | 5 | 0 | 24 | 1 → 1 | 0 |
| 1361 | 2 | 6,8 | (196, 114) | (247, 85) | 4 | 0 | 24 | 1 → 1 | 0 |
| 1362 | 2 | 6,10 | (198, 112) | (96, 236) | 4 | 0 | 24 | 1 → 1 | 0 |
| 1380 | 2 | 6,12 | (198, 112) | (96, 236) | — | 0 | 24 | 1 → 1 | 0 |
| 1391 | 2 | 6,12 | (198, 112) | (96, 236) | — | 0 | 24 | 1 → 1 | 0 |
| 1392 | 2 | 4,0 | (198, 112) | (96, 236) | — | 0 | 24 | 1 → 0 | 0 |
| 1393 | 0 | 4,0 | (198, 115) | (96, 236) | — | 0 | 25 | 0 → 0 | 56 |

* u1233 samples the player and stores two words at +$39 and +$3B. The
  direction helper returns sector 20. The table at `86:EE37` / `036E37`
  supplies two signed words per sector. The doubled rates (−722,−722)
  add to X and subtract from Y. Movement starts on u1234. The starting
  Y fraction is 128, so the first integer point is (195,115).
* u1256 writes 60 to the same timer. Its final decrement on u1316 changes
  the step to eight without displacement. On each scan from u1317 to
  u1362 the hand computes home (198,112) from phase 24 and aims again.
  The unscaled rates are (361,361) for sector four except on u1358 and
  u1360 when sector five gives (409,307). On u1361 both integer misses
  are exactly two. The arrival test needs both below two after movement.
* The return ends at the same integer center with fractions (96,236).
  The two markers follow after 18 and 12 visits. On u1392 the owner has
  already polled before the hand clears $1F40. On u1393 the owner reads
  zero and loads 56. The right hand resumes its orbit, advancing to
  phase 25 on this scan.
* In a separate replay move the player to (80,176) immediately before
  u1234. Across 160 visits every measured hand position,
  rate, latched target, command, shot and owner delay agrees with the
  baseline. Only the player position and overlap flags change.

## Distance and adjacent targets

The probe supplies only the SNES unsigned 8 × 8 product on each verified
$4216 read after the corresponding pair of $4202 and $4203 writes.
[The distance code](../native-code/x1/x1-shared-80ceb0.md) computes
the result read at `88:E657` / `046657`. It returns 94 for axis lengths
70 and 64. Two shifts and a byte store produce 23. The direction and
timer can change on different one-pixel boundaries.

From immediately before u1233 change the player integers for
36 independent pairs of launch and first-motion visits.
These include x115–144 at y176 and the short vertical controls below.
Magnitudes are listed before squaring.

| Player | Magnitudes | Distance | Sector | Rates | Initial timer | First position | Next step,timer |
|---|---|---:|---:|---|---:|---|---|
| (124, 176) | (74, 64) | 97 | 21 | (-818, -614) | 24 | (194, 114) | 4,23 |
| (125, 176) | (73, 64) | 97 | 20 | (-722, -722) | 24 | (195, 115) | 4,23 |
| (126, 176) | (72, 64) | 96 | 20 | (-722, -722) | 24 | (195, 115) | 4,23 |
| (127, 176) | (71, 64) | 95 | 20 | (-722, -722) | 23 | (195, 115) | 4,22 |
| (128, 176) | (70, 64) | 94 | 20 | (-722, -722) | 23 | (195, 115) | 4,22 |
| (131, 176) | (67, 64) | 92 | 20 | (-722, -722) | 23 | (195, 115) | 4,22 |
| (132, 176) | (66, 64) | 91 | 20 | (-722, -722) | 22 | (195, 115) | 4,21 |
| (141, 176) | (64, 57) | 85 | 20 | (-722, -722) | 21 | (195, 115) | 4,20 |
| (142, 176) | (64, 56) | 85 | 19 | (-614, -818) | 21 | (195, 115) | 4,20 |
| (198, 112) | (0, 0) | 0 | 0 | (0, 1024) | 0 | (198, 108) | 4,255 |
| (198, 113) | (1, 0) | 1 | 16 | (0, -1024) | 0 | (198, 116) | 4,255 |
| (198, 114) | (2, 0) | 2 | 16 | (0, -1024) | 0 | (198, 116) | 4,255 |
| (198, 115) | (3, 0) | 3 | 16 | (0, -1024) | 0 | (198, 116) | 4,255 |
| (198, 116) | (4, 0) | 4 | 16 | (0, -1024) | 1 | (198, 116) | 6,60 |
| (198, 117) | (5, 0) | 5 | 16 | (0, -1024) | 1 | (198, 116) | 6,60 |

At (198,115) and (198,116) the first move is identical. A starting
timer of zero wraps to 255, while one arms the 60-visit hold immediately.
The close cases end there. Their reachability in play and the eventual
effect of leaving camera bounds remain open.

The four floor controls below continue to the owner's release. Moving
from x124 to x125 changes direction at equal duration. Moving from x126
to x127 changes duration without changing direction.

| Target X | Start hold u | Hold position | Home u | Arrival | Shot u | Acknowledge u | Owner free u | New wait |
|---:|---:|---|---:|---|---:|---:|---:|---:|
| 124 | 1257 | (121, 170) | 1365 | (198, 112) | 1383 | 1395 | 1396 | 51 |
| 125 | 1257 | (130, 180) | 1365 | (198, 112) | 1383 | 1395 | 1396 | 51 |
| 126 | 1257 | (130, 180) | 1365 | (198, 112) | 1383 | 1395 | 1396 | 51 |
| 127 | 1256 | (133, 177) | 1362 | (198, 112) | 1380 | 1392 | 1393 | 56 |

## Rider and contact controls

The interactive tail tests three descriptors in bank $86 in order.
[$84:AB77](../native-code/x1/x1-shared-84ab9f.md) uses `86:D859` / `035859`
for prior carry and a new support test. The flag test uses `86:D867` / `035867`.
The regular contact service uses `86:D863` / `035863`. These are distinct
tests even when the same position reaches more than one of them.

At u1316 fork 78 standing cases with no prior rider.
The two cuts are x offsets −23 through +23 at y offset −28, and y offsets
−31 through zero at x offset zero. The hand center is (133,177) and X uses
descriptor $A552. +$2C is the hand's rider latch. $0BD4 is the player's
current flags byte.

| Initial offset | Player after scan | +$2C | $0BD4 |
|---|---|---:|---|
| -22,-28 | (111, 149) | 0 | $00 |
| -21,-28 | (112, 149) | 1 | $04 |
| 21,-28 | (154, 149) | 1 | $04 |
| 22,-28 | (155, 149) | 0 | $00 |
| 0,-29 | (133, 148) | 0 | $00 |
| 0,-28 | (133, 149) | 1 | $04 |
| 0,-27 | (133, 149) | 1 | $04 |
| 0,-20 | (133, 149) | 1 | $04 |
| 0,-19 | (133, 150) | 1 | $84 |
| 0,-7 | (133, 162) | 1 | $84 |
| 0,-6 | (133, 171) | 0 | $88 |

At y offset −28 the supporting span is x offsets −21 through +21.
At the center the y span is −28 through −7. A new latch can coincide
with $80 in the flag byte. Starting at (133,149) sets the latch without
moving X. With $0BD3 clear, all 46 return visits retain support exactly
28 pixels above the hand. Setting only bit two of $0BD3 before the first
return step suppresses the carry. The fresh overlap still corrects Y to
147 but X stays at 133 instead of moving to 134. The extended control
holds the old flags clear, so a full player and terrain loop can differ.

For a separate hit test keep X at (128,176). Fork each visit u1234–1362
after the previous main scan, run any hostile pass with the original
gate, then set HP to 16 and clear $0C32 only for the regular pass. Stop
at `84:9D07` / `021D07` before the hurt response. Only $0EA8 arrives, with
descriptor $D863 and raw +$26=8. The interval is u1252–1325, from (144,166)
to (145,164). In the closed main case $0BD4=$88 already on u1251 and
through u1326, then $80 on u1327 and zero on u1328. The flag alone would
misclassify both edges. These forks measure eligibility, without adding
successive damage or simulating player invulnerability.

## Dispatch and executed instructions

In state six the secondary byte indexes a bank-local table directly.
Each pair stores a little-endian target in program bank $88.

| +$02 | Word location | Target |
|---:|---|---|
| 0 | `88:E5FD` / `0465FD` | `88:E60B` / `04660B` |
| 2 | `88:E5FF` / `0465FF` | `88:E618` / `046618` |
| 4 | `88:E601` / `046601` | `88:E663` / `046663` |
| 6 | `88:E603` / `046603` | `88:E676` / `046676` |
| 8 | `88:E605` / `046605` | `88:E681` / `046681` |
| 10 | `88:E607` / `046607` | `88:E6DA` / `0466DA` |
| 12 | `88:E609` / `046609` | `88:E6F2` / `0466F2` |

The executed width bits are checked for every listed site.

| Bus / file | A / X,Y bits | Instruction | Effect |
|---|---|---|---|
| `88:CC8E` / `044C8E` | 16/8 | `LDA $1F40` | D=$0E68. Read both command bytes before either hand moves. |
| `88:CC93` / `044C93` | 8/8 | `BNE $88:CCA2` | Z clear holds action two. The intervening SEP leaves Z intact. |
| `88:CC9E` / `044C9E` | 8/8 | `STA $33` | Only when both commands clear, install the new wait. |
| `88:E618` / `046618` | 8/8 | `JSL $848EEA` | D=$0EA8. Tick the lead-in program. |
| `88:E61E` / `04661E` | 8/8 | `BPL $88:E660` | N clear keeps the hand in the lead-in. |
| `88:E624` / `046624` | 8/8 | `JSL $84A07C` | Aim from hand to player. The result in A is a sector. |
| `88:E62D` / `04662D` | 16/8 | `LDA $EE37,X` | X is sector times four, DB=$86. Read the horizontal component. |
| `88:E637` / `046637` | 16/8 | `STA $1C` | Store twice the upward component after doubling X as well. |
| `88:E63C` / `04663C` | 16/8 | `STA $39` | Copy the integer X coordinate of the player. |
| `88:E644` / `046644` | 16/8 | `STA $3B` | Copy integer Y. These two words persist across the trip. |
| `88:E653` / `046653` | 16/8 | `JSL $80CEB0` | Send hand and target coordinates through scratch $00–$07. |
| `80:CF02` / `004F02` | 16/16 | `LDA $4216` | D=0. Read the product for the larger magnitude. |
| `80:CF17` / `004F17` | 16/16 | `LDA $4216` | Read the product for the smaller magnitude. |
| `88:E657` / `046657` | 16/8 | `LDA $0000` | D restored. Load the distance before the platform tests reuse scratch. |
| `88:E65E` / `04665E` | 8/8 | `STA $38` | After two right shifts keep the low byte as the trip duration. |
| `88:E663` / `046663` | 8/8 | `JSL $82820A` | Integrate the outbound position first. |
| `88:E667` / `046667` | 8/8 | `DEC $38` | Byte decrement. Z set selects the hold. |
| `88:E671` / `046671` | 8/8 | `STA $38` | Store 60 in the same field. |
| `88:E676` / `046676` | 8/8 | `DEC $38` | On the last stationary visit select return without moving. |
| `88:E681` / `046681` | 8/8 | `JSR $E841` | Compute the home point from the orbit phase. |
| `88:E692` / `046692` | 8/8 | `JSL $84A097` | Recompute a sector toward home on every return visit. |
| `88:E6A5` / `0466A5` | 16/8 | `JSL $82820A` | Integrate the unscaled return rates. |
| `88:E6B8` / `0466B8` | 16/8 | `BCS $88:E6D7` | C set for a vertical miss of two pixels or more. |
| `88:E6CB` / `0466CB` | 8/8 | `BCS $88:E713` | C set for the corresponding horizontal miss. |
| `88:E6EC` / `0466EC` | 8/8 | `JSR $E880` | Request a $30 in the hostile pool. |
| `88:E710` / `046710` | 8/8 | `STZ $1F40` | Acknowledge only the right-hand command. |
| `88:E80E` / `04680E` | 16/8 | `JSL $84AB77` | Install $D859 first. Run platform carry and contact. |
| `84:AB86` / `022B86` | 8/8 | `BNE $84:ABA4` | Z clear if bit two of the old or current flags blocks prior carry. |
| `84:AB93` / `022B93` | 16/8 | `STA $0BAD` | Write the player X shifted by the hand's integer displacement. |
| `84:AB9F` / `022B9F` | 16/8 | `STA $0BB0` | Apply the integer Y displacement. |
| `84:ABA4` / `022BA4` | 8/8 | `STZ $2C` | Consume the previous rider latch before retesting. |
| `84:ABF0` / `022BF0` | 8/16 | `STA $2C` | Latch a new rider after resolving top contact. |
| `84:ABF4` / `022BF4` | 8/16 | `TSB $0BD4` | Set player flag $04. |
| `88:E817` / `046817` | 16/8 | `JSL $84AB4C` | Test the secondary shape $D867. |
| `88:E827` / `046827` | 8/8 | `JSL $849B03` | With the defeat flag clear, test $D863 for a regular hit. |

## Engine comparison and regeneration

The [pinned WolfSigma class](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs) at `8a7af9301`
provides a buster response override. The [compiled transition](b353-jedi-conversion.md)
already ended the encounter before this command. These are native comparison
points for the eventual engine sequence. A real player's inputs, repeated
damage, rendered frames and hardware timing remain to be checked. No
corresponding X2 or X3 command is assumed.

```sh
python -B tools/parity/native_x1_wolf_hand.py --write
python -B tools/parity/test_x1_wolf_hand.py -v
```

Set `XSHARP_TEST_ROM_X1` to the approved private image with the historical
source object available. Omit `--write` to check the page.
