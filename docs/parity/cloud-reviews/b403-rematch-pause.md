# B403 · X2 Start during the Ostrich rematch

**The player control hold at $0A46 permits pause.** Sample Start
before actor work and test the resulting edge after it. An edge
already sampled survives a long actor task. A one-frame tap inside
the same task can go entirely unseen.

[Field report](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/docs/parity/cloud-reviews/status-2026-12-31.md#L794) ·
[Rematch camera](b400-b401-rematch-camera.md) ·
[Input mapper](../native-code/x2/x2-pause-return.md#00e52e) ·
[Pause code](../native-code/x2/x2-pause-open.md#009f3e)

## What the original accepts

The bounded CPU test follows the [upper-right pad](../../../tools/parity/test_x2_ostrich_rematch.py).
Fork a fresh Start ($1000 in the raw word at $A8) before each of
**510** ordinary gameplay updates. The neutral branch remains in
gameplay. All 510 forks reach $00:9F72 with $1F37=1. This includes
the **450** tests with $0A46=$80 at the decision. The CPU fixture
supplies queue completion and blank transformation windows and
stops before saving the menu background. Test the remaining call
chain on the original core.

Two independent cold starts on Linux BizHawk 2.11, BSNESv115+
and X2 USA `637079014421563283CDED6AEAA0604597B2E33C` agree on
3,005 callback records. The only initial setup at counter 1148
selects fortress stage 12, substage 3 and eight weapon words $DC00.
Use the [first pad](linux-x2-rematch.md) and go right in the hub.
The [observer](../../../tools/parity/linux_x2_intro_pause.py) supplies
the jump windows. Each branch returns to the same private state,
verifies the full WRAM hash and advances the neutral path. Two X11
BadMatch warnings per run and no Waterbox hash mismatch were recorded.
These are normal-speed execution traces. No image comparison is claimed.

The t column counts visits to $00:98F6 in the rematch from zero.
Other times are the emulator counters before the associated displays.
In each of these **19** branches press Start for one display at the
sample counter. The remap runs at $00:E52E. The decision column
records the store at $00:9F6C, the active column records $00:C183.
The three state bytes are $0D19..1B. The meter at $0D3F retains
bit 7 on fill updates until later work clears it.

| t | Sample | Decision | Active | State | Meter | $0A46 |
| ---: | ---: | ---: | ---: | --- | --- | --- |
| 0 | 2318 | 2318 | 2359 | 00/00/00 | $00 | $00 |
| 31 | 2349 | 2349 | 2390 | 00/00/00 | $00 | $00 |
| 32 | 2350 | 2350 | 2391 | 00/02/00 | $00 | $80 |
| 33 | 2351 | 2381 | 2422 | 00/06/02 | $00 | $80 |
| 34 | 2382 | 2382 | 2423 | 00/06/02 | $00 | $80 |
| 122 | 2470 | 2470 | 2511 | 00/06/02 | $00 | $80 |
| 205 | 2553 | 2553 | 2594 | 00/06/02 | $00 | $80 |
| 206 | 2554 | 2554 | 2595 | 00/06/04 | $00 | $80 |
| 235 | 2583 | 2583 | 2624 | 00/06/06 | $00 | $80 |
| 296 | 2644 | 2644 | 2685 | 00/06/08 | $00 | $80 |
| 314 | 2662 | 2662 | 2703 | 00/06/0A | $00 | $80 |
| 356 | 2704 | 2704 | 2745 | 00/06/0C | $00 | $80 |
| 416 | 2764 | 2764 | 2805 | 00/06/0E | $00 | $80 |
| 418 | 2766 | 2766 | 2807 | 00/06/0E | $81 | $80 |
| 448 | 2796 | 2796 | 2837 | 00/06/0E | $90 | $80 |
| 480 | 2828 | 2828 | 2869 | 00/06/0E | $A0 | $80 |
| 481 | 2829 | 2829 | 2870 | 00/06/0E | $20 | $80 |
| 482 | 2830 | 2879 | 2920 | 02/04/00 | $20 | $00 |
| 483 | 2880 | 2880 | 2921 | 02/04/04 | $20 | $00 |

At t33 the decision follows the sample by 30 displays. At t482
the difference is 49. The other 17 samples reach the store on
their own display. All reach the interactive phase 41 displays
after that store. Neither an animation change nor the end of the
life bar is a prerequisite.

## Distinguish a missed poll from a rejected request

In each of four additional pairs, a one-display tap fails to
produce an edge in the next four decisions. Keep the same input
held through the indicated poll and it reaches the menu.

| Tap at counter | First subsequent sample and store | Interactive |
| ---: | ---: | ---: |
| 2352 or 2381 | 2382 | 2423 |
| 2831 or 2879 | 2880 | 2921 |

The other gates still apply. The 54 CPU controls change one input
field at t31, 32, 33, 235, 448, 480, 481, 482 and 483. Setting
$1F24 skips remapping with a previously clear edge. Setting
$1F4F=$10 rejects before the HP check. Setting $09FF=$80 leaves
zero low HP bits. A prior Start at $0A0E produces no new edge.
Clearing $0A46 permits all nine requests. Seeding $0A56 bit zero
blocks seven. At t32 and t483 [the player state](../native-code/x2/x2-player-states.md)
clears that bit at $08:96A9 before admission. The [common end](../native-code/x2/x2-shared-089481.md)
at $08:94B5 clears bit three instead.

## Selected instructions

File offsets refer to the headerless image. M and X are operand
widths in bits. D is zero on the stage path, $09D8 in the player
handler, $0D18 at the two boss stores and $1ED8 in the menu.

```text
Bus      File    M  X   Instruction
00:98EE  0018EE   8  8  LDA $1F24       ; nonzero skips new mapped input
00:98F3  0018F3   8  8  JSR $E52E       ; update mapped history
00:E565  006565  16  8  STA $0A12       ; replace the edge word
00:98F6  0018F6   8  8  LDA $1F37       ; nonzero routes to pause or restore
00:98FF  0018FF   8  8  JSR $CE73       ; includes player dispatch
08:96A7  0416A7   8  8  LDA #$01        ; mask bit zero
08:96A9  0416A9   8  8  TRB $7E         ; D=$09D8, clear $0A56 bit zero
08:94B5  0414B5   8  8  TRB $7E         ; separate mask $08 leaves bit zero alone
08:DCF5  045CF5   8  8  STA $0A46       ; t32, set player control hold $80
08:DD0C  045D0C   8  8  STZ $0A46       ; t482, release control
00:9902  001902   8  8  JSR $DC50       ; stage processing
00:9905  001905   8  8  JSR $9F3E       ; test the request after world work
00:9F41  001F41   8  8  BNE $00:9F9C    ; reject nonzero $1F4F
00:9F47  001F47   8  8  BCS $00:9F9C    ; LSR put bit zero of $0A56 in C
00:9F4E  001F4E   8  8  BEQ $00:9F9C    ; reject zero low seven HP bits
00:9F55  001F55   8  8  BEQ $00:9F9C    ; require mapped $0A13 bit 4
00:9F6C  001F6C   8  8  STA $1F37       ; set routing byte to one
00:C0B8  0040B8   8  8  LDX $01         ; D=$1ED8, read menu phase
00:C183  004183   8  8  JSR $C4EC       ; phase two, active menu handler
```

## XSharp at `12d90e3ea`

The [menu check](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/NativePauseMenu.cs#L178-L185)
runs [before ordinary world work](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/BaseEngine.cs#L2576).
The [player predicate](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Entities/Player.cs#L5957-L5958)
requires a free input latch. [Ostrich](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Bosses.X2/OverdriveOstrich.cs#L140-L149)
uses that latch to hold X. Test admission independently of control
and preserve the other eligibility checks. Do not let moving the
check skip the first lock, the first meter gain or the camera
requests on the last locked visit.

The [compiled control](../../../tools/parity/managed_x2_intro_pause.py)
checks 29 source documents and their assembly identities, then
uses the [rematch fixture](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Tests/X2RematchAdmissionTests.cs#L26-L52)
in two initial poses. All 16 isolated players can pause before the
first actor visit. With X standing, all eight actors take ownership
and suppress the player predicate. With X walking, seven do so.
[Flame Stag](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Bosses.X2/FlameStag.cs#L87-L96)
claims the room while [waiting for X to stand](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Bosses.X2/Controllers/FlameStagControl.cs#L129-L145).
That case leaves the predicate true.

With boss ownership and introduction still set, clearing only
`InputLocked` restores eligibility in all 15 blocked cases. Restoring
its previous value restores every previous result. Ending the
encounter releases all eight players in either pose. This isolates
the managed predicate. The test uses the existing fixture's small
scene and does not invoke the whole menu. The original-core result
above is specific to Ostrich. Check other original rooms separately.

## Reproduce

From `tools/parity`, run `python -B native_x2_intro_pause.py` to
check the page and `--write` to regenerate it. Add `--rom` with
`XSHARP_TEST_ROM_X2` for the CPU branches. For the two cold starts supply new
private folders outside Git with the same parent.

```sh
python -B linux_x2_intro_pause.py "$PRIVATE/cold1" "$PRIVATE/cold2" \
  --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4"
python -B linux_x2_intro_pause.py "$PRIVATE/cold1" "$PRIVATE/cold2"
python -B -m unittest test_x2_intro_pause
```

Run `python -B managed_x2_intro_pause.py "$XSHARP_TEST_B403_BUILD"`
with the trusted Release test directory and its portable symbols.
The optional tests read that variable and `XSHARP_TEST_B403_PAIR`
for the parent of the two private core runs. The research build
omits audio content deployment and runs with output muted.
The cold-start receipt covers the two route selections, all 491
neutral visits, the 27 branches and the active menu dispatches.
Only the digest is stored in the checker.
