# P01 · X2 USA · Four Reploids in Burner, displays 368–506

**Charge the field lookup before the body sways.** On 496 the
Reploid in $0E18 starts at X928 and ends at X927. Charge 452 master
clocks for the helper on 496 and 286 on 497. The gravity byte is 64
in both cases. Using the output position misses the boundary by one
visit. Using only the gravity byte misses **14 neutral lookups**.

[Machine-readable visits](p01-burner-reploid.json) ·
[Generator](../../../tools/parity/native_x2_burner_reploid.py) ·
[Tests](../../../tools/parity/test_x2_burner_reploid.py)

## What the recording establishes

Each body cost includes the $00:FCB3 dispatch, each support cost its
own $00:F726 dispatch. Both include the JSL and final RTS. The
4,286,192 clocks below exclude outer scans, interruptions, DMA and
other actors. Displays are the movie's observations. The clocks
measure work across many displays.

| Owner | Displays | Body calls | Clocks | Support | Calls | Clocks |
| --- | --- | ---: | ---: | --- | ---: | ---: |
| $0D18 | 368–382 | 15 | 77,514 | detached before the window | 0 | 0 |
| $0D58 | 369–506 | 138 | 1,640,802 | $1838 on 370–399 | 30 | 65,314 |
| $0D98 | 369–506 | 138 | 1,658,440 | $1858 on 370–394 | 25 | 54,736 |
| $0E18 | 463–506 | 44 | 695,044 | $18F8 on 464–506 | 43 | 94,342 |

* The first Reploid stops drawing at 374 and schedules removal
  at 381. The linked retirement still consumes 742 clocks on 382.
  [Disk Boy](p01-burner-guard.md) inherits $0D18 later that display
  and first runs on 383.
* $0D98 chooses action 04 on 394 and $0D58 does so on 399. Both
  supports still run later that display. Their bodies clear the
  links on 395 and 400 respectively. HP changes from 1 to 8 on
  unlink. The bodies land at Y927 on 415 and 423.
* The last body enters on 463 at X928, Y848 and stays hanging
  through 506. Its own support lives in slot seven. Motion starts
  one visit after allocation of this support.

### Field timing and motion

See the [decoded gravity routine](../native-code/x2/x2-shared-01c2f6.md)
for the shared instructions and unaligned parameter cases. All
433 measured entries use D at the slot, DBR $06, A8 and I8. The
active body calls `01:C2F6` (file `00C2F6`) from `01:BE25`.
It sets +$1E to 64 then widens A and compares the **incoming**
integer X at +$05. The operand $1F54 stays zero in this window.

| Read / branch | Role | Helper clocks |
| --- | --- | ---: |
| `01:C303 CMP $E9DA,X` then `BCC` | $06:E9DA, file $0369DA. Unsigned X below 928 exits here. | 286 |
| `01:C308 CMP $E9DC,X` then `BCS` | $06:E9DC, file $0369DC. X ≥ 1728 exits here. | 342 |
| `01:C30D SEP #$20` through `STA $1E` | $06:C31D, file $03431D. Read one byte indexed by $1F53. | 452 |

These isolated costs include the helper RTS and exclude its caller's
JSR. The upper exit and mode two come from CPU controls. In the
recording $0E18 spends 19 visits in mode one on 464–482, receiving
32, then 14 more in range in mode zero on 483–496, receiving 64.
The other bodies stay left of the interval. The [timing helpers](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2ReploidWork.Entrance.cs)
at `78be450ea` match the low-X path. They undercount $0E18
by 166 clocks on **33 calls**, totaling **5,478**. This holds with
the weapon removed from both inputs. Add 56 for the upper exit
relative to the same low-X path. The actor's unscaled byte index
differs from the nine-byte stride in the [player field test](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2TriggerPlacementBuffer.cs).

A separate fall control starts at X928 and Y864.5 with zero speed,
clear ground and selector zero. The CPU subtracts +$1E from native
upward velocity before integrating. Modes 0, 1 and 2 each cost
17,592 clocks. They give raw Y 221,376, 221,344 and 221,440.
`X2ReploidWork.Fall` gives 17,426 and Y221,376, using fixed gravity
64. The [motion class](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs)
already accepts a gravity argument. The movie's two actual falls use
64. A fall inside the active field remains a synthetic comparison.

### Handoff from the small pool

`01:ECFB` (file `00ECFB`) dispatches ID $0F by byte +$01 through
`JMP ($ED00,X)`. The owner keeps a 16-bit small-slot address at
+$36. On the first small visit `01:ED04` saves integer Y in +$1A,
sets upward speed +$1C to $0400, timer +$1F to eight and the pose
to sheet $0D, selector $12. It returns after 1,846 clocks without
drawing. Thereafter `01:ED28 JSL $00DA02` moves up four pixels.
`DEC $1F / BNE` skips the reset until zero. On zero `01:ED34`
restores Y from +$1A and the timer reloads to eight. A pose tick
and `JML $00D859` follow. The owner reads the preceding timer,
using the swayed body X for 5–8 and anchor X for 1–4.

All 98 small visits match `VisitSupport` with their own dispatch
cost added. There are 48 ordinary 1,886-clock visits, 36 at 2,460,
11 resets at 2,706 and three initializations.

### Turn, launch and landing

The [new timing helper](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2ReploidWork.cs) accepts both marker
transitions that the [older Neons comparison](p01-neons-reploid.md)
identified in `654638a98` as a gap. At step 04 the incoming sign
bit of +$0F selects 06. Step 06 compares X against the player on
the **next** visit. Both face right and load VX +384 and upward
VY +512. Step 08 waits another marker before any translation.

| Owner | Last 04 → 06 | Turn → 08 | First outgoing marker in 08 | 08 → 0A | First motion | 0A → 0C |
| --- | ---: | ---: | ---: | ---: | ---: | --- |
| $0D98 | 473 | 474 | 488 | 489 | 490 | 502 |
| $0D58 | 481 | 482 | 496 | 497 | 498 | after the window |

`01:BFFC LDA $0F / BMI $C001` checks the old marker. The call at
`01:C003` emits command 08 before writing step 0A. `01:C00C`
integrates only on the following visit. On 502 `01:C01E BIT #$04`
takes $0D98 to command 09 at `01:C02D`, selector 05 and step 0C.
The actor retains the low Y byte $40, raw Y 237,376 and upward
velocity −320. Bank $01 offsets above $8000 equal the headerless
file offsets here. The [body review](../native-code/x2/x2-actor-hanged-reploid.md)
covers other paths. These results concern X2 USA only.

## Scope of the engine check

* [HangedReploidMotion](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs)
  matches all 14 compared fields on 320 consecutive actor calls
  from initialization of the three new bodies. Fields are raw X/Y,
  action, step, VX/VY, HP, script pointer, countdown, frame, pose
  flags, facing, hop index and wait. The inherited $0D18 is excluded.
* The timing control imports each body's pre-dispatch pose, camera
  and player. The support state advances across visits. The
  [weapon scanner](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2ContactBox.cs) lacks the ordinary
  [Crystal Hunter](p01-burner-crystal.md) group. Clearing only
  $10D8–D9 in a private CPU copy leaves each 64-byte body unchanged.
  The live weapon adds 2,418 clocks on four open misses, 54 on
  100 single masked scans and 216 on 41 four-way masked scans,
  totaling 23,928. These are separate from the field adjustment.
* Of 335 body calls, 274 match projected clocks directly, 33 have
  the field delta above and 28 starting with the two launches
  exceed `PrepareHop`'s scope. Those 28 calls cost 546,630 clocks.
  This is a component comparison. Whole-game input, interruptions
  and the recording after 506 remain outside the claim.

## Reproduction

The continuous replay checks 318 observations of 8 KiB low WRAM,
DMA requests and 9,284 common callbacks against a private reference
with 24,357 callbacks. Individual CPU calls repeat the clocks and
all four 64-byte snapshots on each body visit plus the marked PCs.
They also repeat each 32-byte support. The body digest retains only
the weapon and current body per call. The control validates 13
source files against portable symbols and two embedded metadata hashes.

For each slot, rows give display, native clocks, clocks without the
weapon, managed clocks (null when unsupported), field mode, incoming
X, final gravity, routine, action, step, animation flags, draw byte,
HP, raw X/Y, native upward VY as an unsigned word, command, link
pointer, support clocks and support timer. Raw positions use 1/256
pixel. Controls include field boundaries, falls and a clean first hop.

```sh
cd tools/parity
python -B native_x2_burner_reploid.py --verify
python -B -m unittest test_x2_burner_reploid
python -B native_x2_burner_reploid.py --verify --rom
python -B native_x2_burner_reploid.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_ENEMY_BUILD"
```

Set `XSHARP_TEST_ROM_X2` to the approved revision for CPU checks.
The full private check needs paired Moth captures, the separate
low-memory series and a trusted Release build with gameplay, shared
and enemy assemblies plus symbols. Use `--write` with all private
arguments to regenerate. Keep all inputs outside the repository.
