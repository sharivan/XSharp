# B275. The X2 shaft darkens through a dynamically allocated palette program

Neo Sigma allocates a small actor with ID/subtype `$33/3B`
during the fall. Its five steps progressively replace **BG palette
indices 96–111**. The second stage crossing at Y = 2048 and the
child supply the same initial row. The difference first appears
**13 eligible visits later**. With just the small allocation
blocked, the same motion, stage changes and boss initialization
leave that row at its starting value.

## Continuous route

These are dispatches from `$00:9785` on the X2 USA image.
Initialize stage 5, variant 4, from checkpoint zero. After READY
and 55 neutral visits, the harness supplies all three parts,
places the player at (3648,440), sets both camera limits to
(3584,272), rebuilds the event workspace and runs eight preload
passes. The table starts in the resulting **controlled** upper
room. The CPU handles X, Zero, the room edits, camera, live
placements, small actors and Neo Sigma without position or
inventory corrections after setup.

Hold Right only on visits 2137–2188. The text helper runs separately
with Start held. Requests at 499, 1010, 1556 and 1995 take 171, 285,
179 and 48 text steps. The graphics worker starts after visit 11
and completes after 27 for set 4. The two set 15 workers span
2454–2462 and 2601–2609. Their callbacks continue actor visits.
This schedule includes the loader waits missing from the shorter
[B409 fixture](b409-zero-floor-bursts.md). The trigger positions
and instrumented instruction order are the useful comparison
points across runs with different timings.

Camera X stays at 3584 and BG2 X at 1792 throughout the drop.
The player column is the hex word at `$09DA`, low byte first in
memory. Positions are sampled after each dispatch.

| Visit | X, Y | Camera Y | BG2 Y | Player | Observation |
|---:|---|---:|---:|---|---|
| 1843 | 3633, 447 | 272 | 264 | `083A` | Zero opens the floor, no movement lock release yet. |
| 1904 | 3633, 447 | 272 | 264 | `083A` | Right barrier and farewell request. |
| 2136 | 3633, 447 | 272 | 264 | `083A` | Zero leaves and posts $80. |
| 2137 | 3633, 447 | 272 | 264 | `0002` | X leaves the controlled state. |
| 2204 | 3703, 481 | 272 | 264 | `0208` | First visit inside the shaft rectangle. |
| 2205 | 3703, 485 | 272 | 264 | `0208` | Effective bottom starts moving. Camera Y still 272. |
| 2206 | 3703, 489 | 278 | 267 | `0208` | First move down after the limit changes. |
| 2211 | 3703, 516 | 313 | 284 | `0208` | Y crosses 512. Stage palette selector 4. |
| 2453 | 3703, 1907 | 1779 | 1017 | `0208` | Scheduler admits the boss and the second palette marker. |
| 2454 | 3703, 1913 | 1785 | 1020 | `0208` | First $67 visit requests $9E and graphics set 15. |
| 2464 | 3703, 1924 | 1796 | 1026 | `021E` | Allocate $33/3B. Initialize the other two bands. |
| 2490 | 3703, 2051 | 1923 | 1089 | `021E` | Y crosses 2048. Child activates before stage palette 5. |
| 2542 | 3703, 2350 | 2222 | 1239 | `021E` | Last distinct value of the animated band. |
| 2601 | 3703, 2689 | 2561 | 1408 | `021E` | Y crosses 2688. Another graphics request for 15. |
| 2689 | 3703, 3195 | 3067 | 1661 | `021E` | Last eligible child visit. |
| 2690 | 3703, 3201 | 3073 | 1664 | `021E` | Y passes 3199. Timer stays at nine. |
| 2735 | 3703, 3460 | 3328 | 1792 | `021E` | Camera reaches its lower bound. |
| 2743 | 3703, 3503 | 3328 | 1792 | `021E` | Support bit set at the end of the visit. |
| 2744 | 3703, 3503 | 3328 | 1792 | `041E` | Boss locks the arena and applies foreground program 10. |
| 2775 | 3703, 3503 | 3328 | 1792 | `041E` | Request $BA for the walk after the 30-count delay. |
| 2871 | 3632, 3503 | 3328 | 1792 | `083A` | Start the five-step light sequence. |
| 2931 | 3632, 3503 | 3328 | 1792 | `083A` | Last light step. Boss enters action 4. |

## Marker and scheduler order

The [stage 5 list](../native-placements/x2.md#stage-05) places
all five shaft markers at X = 3712.

| Event | SNES | ROM | Type/ID/parameter | Y | Consequence |
|---|---|---|---|---:|---|
| 48 | `29:E70C` | `14E70C` | `02/00/0C` | 496 | Rectangle `$82:F41A` covers x = 3680–3743, y = 480–511. |
| 49 | `29:E713` | `14E713` | `02/1A/04` | 512 | Select stage palette 4 on the forward crossing. |
| 50 | `29:E71A` | `14E71A` | `03/67/00` | 2048 | Neo Sigma is admitted ahead of the player. |
| 51 | `29:E721` | `14E721` | `02/1A/45` | 2048 | Select stage palette 5 on the forward crossing. |
| 52 | `29:E728` | `14E728` | `02/18/0F` | 2688 | Request object graphics, with no palette restart. |

On each of 2204–2210 the camera event writes 3584, 3584 and 3328
to `$1E6E/$1E70/$1E7E` in that order. The effective bottom
`$1E6C` first moves to 278 on 2205. Camera Y consumes it on 2206.
Selector 4 at `$06:A02C` copies `$05:E732` to `$0360` and
`$05:F094` to `$03C0`. Selector 5 at `$06:A034` copies
`$05:F134/$05:F1D4/$05:F094` to `$0320/$03A0/$03C0`.
All transfers here are 32 bytes per row.

On 2464, `$2A:DF96` claims `$1818` and sets the child's integer
origin to (3712,3328). The placement is dynamic. This origin is
independent of the activation test. The stage 5 handler checks
the player's low seven HP bits and the rectangle at `$06:F033`.
X must be 3584–3838 and Y must be 2048–3199 inclusive. The first
small scan leaves `+$00/01 = $81/$02`. Once eligible it changes
`+$01` to 4 and loads the first row immediately. A later pause
at `$1F2C` or leaving the rectangle suspends the countdown.

## Which colors change

The program pointer at `$05:8076` leads to `$05:82B4`. Header
bytes `$C0/$10` select byte offset 192 and 16 words. Each
three-byte record sets `+$13` to 13 and `+$14` to the duration
address, followed there by a little-endian source pointer in bank
05. The sums below add the three five-bit channels of all 16
words before any display composition. They measure the palette,
without estimating final screen luminance.

| Visit | Player Y | BG2 Y | Record | Source | ROM | Distinct words | Channel sum |
|---:|---:|---:|---|---|---|---:|---:|
| 2490 | 2051 | 1089 | `05:82B6` | `05:F094` | `02F094` | 16 | 206 |
| 2503 | 2126 | 1127 | `05:82B9` | `05:F0B4` | `02F0B4` | 16 | 160 |
| 2516 | 2200 | 1164 | `05:82BC` | `05:F0D4` | `02F0D4` | 14 | 133 |
| 2529 | 2275 | 1201 | `05:82BF` | `05:F0F4` | `02F0F4` | 8 | 97 |
| 2542 | 2350 | 1239 | `05:82C2` | `05:F114` | `02F114` | 1 | 80 |

The zero-duration marker at `$05:82C5` adds `$FFFC` to
`$82C6`. It returns to the last record at `$82C2`. The CPU
rewrites this flat dark-blue row (`$1400`) eleven times through
2685. On 2690 the player leaves the window. The child remains
allocated with timer 9 and the last row persists through 2931.

During the five distinct steps the entire 256 × 224 BG2 viewport
falls in scene 6. All 1,024 tile descriptors in that scene select
palette 6. This establishes which layer can show the effect.
Transparent pixels and intervening layers still affect the final
picture.

The boss separately initializes rows 1 and 5 on 2464. Starting
at 2871, `$2A:E02D` uses offsets 0, 32, 64, 96, 128 every 15
visits from `$05:F134` and `$05:F1D4`. These stores brighten the
lower arena while row 6 remains unchanged. Do not rewind the shaft
program on landing.

## Independent controls

* On 2490 the child runs before the palette event. Both write
  `$05:F094` into `$03C0`, so `$A1` reaches two. The next
  eligible delivery still performs a single full palette transfer.
* A fork after 2463 marks only the 40 free small headers occupied
  from `$2A:DF96` until `$2A:DFB7`. There is no retry. Through
  2542 all 79 player, camera, boss, selector and display register
  samples agree. Rows 1, 3 and 5 agree. Row 6 first differs on
  2503 and stays different through the end of this control.
* On each of 1089 visits from the marker through action 4,
  a private copy runs the relocated vector from `$7E:2000`
  to `$7E:2042` with the ready gate supplied, unrelated queues
  drained and fixed port reads. This observes the CPU writes to
  the display and DMA registers. On the 796 visits from
  Zero's release through action 4, 23 have full CGRAM requests.
  Each sets channel zero to source `$00:0300`, size 512 and
  destination `$2122` after setting `$2121` to zero.
* The final writes to `$2100/$2105/$2106/$212C/$212D` after
  release stay at `$0F/$09/$00/$13/$00`. Color math controls
  `$2130/$2131` and final HDMA enable `$420C` stay zero.
  The earlier farewell window has its own display changes and
  ends before player release. This test does not time VBlank,
  simulate the PPU or identify a display frame in a movie.

## Selected instructions

Offsets refer to the headerless ROM. M/X are widths in bits.
D selects the current actor or event until the palette copy
temporarily uses page zero. See the [camera](../native-code/x2/x2-event-00.md),
[stage crossing](../native-code/x2/x2-dynamic-trigger.md),
[small program](../native-code/x2/x2-pool-f653-33.md),
[boss setup](../native-code/x2/x2-shared-2adf85.md) and
[paired copies](../native-code/x2/x2-shared-2ae6c8.md) for the
surrounding code.

| SNES | ROM | M/X | Instruction | Effect |
|---|---|---|---|---|
| `29:C3DC` | `14C3DC` | 8/8 | `JSL $00DB5C` | Release the upper actor slot after posting player release. |
| `02:EB8F` | `016B8F` | 16/16 | `STA $0000,X` | Write each requested bound. DBR is $02 here. |
| `01:FDEC` | `00FDEC` | 8/8 | `STA $1F1A` | Store the forward stage palette nibble after a side change. |
| `2A:DF48` | `155F48` | 8/8 | `JSL $08DCDD` | Request player command $9E. |
| `2A:DF4E` | `155F4E` | 8/8 | `STA $1F18` | Select object resource set 15. |
| `2A:DF57` | `155F57` | 8/8 | `LDA $0040` | Wait for the asynchronous task byte to clear. |
| `2A:DF96` | `155F96` | 8/8 | `JSL $00DA97` | Try a free small slot, returning X16 and Z set on success. |
| `2A:DFA6` | `155FA6` | 8/16 | `STA $000B,X` | Write $3B into the claimed record after the $33 ID. |
| `2A:DFB9` | `155FB9` | 8/8 | `JSR $E6D8` | Initialize bands one and five even on allocation failure. |
| `01:F1FD` | `00F1FD` | 8/8 | `BCS $01:F200` | Carry set admits the player to the palette window. |
| `01:F206` | `00F206` | 8/8 | `JML $08C956` | Load the program after committing state four. |
| `08:C933` | `044933` | 8/8 | `DEC $13` | Decrement only on an eligible update. |
| `08:C950` | `044950` | 16/8 | `ADC ($14)` | Relative jump from the displacement field after a zero duration. |
| `08:C9A3` | `0449A3` | 16/8 | `STA $0300,X` | Write one word into the palette shadow. DBR is $05. |
| `01:FDC2` | `00FDC2` | 8/8 | `STA $1F18` | Event 52 requests object graphics again. |
| `2A:DFCD` | `155FCD` | 16/8 | `STA $1E78` | Lock the top at 3328 after support. |
| `2A:DFD0` | `155FD0` | 16/8 | `STA $1E7E` | Set the bottom to the same camera origin. |
| `2A:E02D` | `15602D` | 8/8 | `JSR $E6DC` | Copy the pair at the current offset before increasing it. |
| `08:8079` | `040079` | 8/16 | `LDA $A1` | Relocated to $7E:2079. Test the full palette request before the partial one. |
| `08:8093` | `040093` | 8/16 | `STA $420B` | Relocated to $7E:2093. Start the 512-byte CGRAM transfer. |

## Engine handoff and reproduction

At `12d90e3ea87b48a14846a9298e24379a6834dbf2`
`X2NeoSigmaControl.cs` posts `ColorStep = 0` in the Darken
phase. `X2NeoSigma.cs` lines 59–70 and 137–143 apply rows 1
and 5, set the room and edit the map. The setup does not launch
the dynamic `$33/3B` program. The ordinary placement exporter in
`ROMExporter/LevelWriter.Animations.cs` lines 83–87 reads static
type 1 records. The stage package includes 20 palette animation
entities and ten distinct programs. It has the boss at (3712,2048)
and no `animations/palette-3B.json`. Its SHA-256 is
`4d2c527cb54284e455d70d9362b759ff1c55204d82a5ed972502bf9a505c0926`.

Check the one-shot allocation at boss setup, its own activity
window, the 13-visit changes at indices 96–111 and retention after
the cutoff. Preserve the two existing boss bands. The source and
package comparison leaves actual rendering in XSharp open.

From `tools/parity` set `XSHARP_TEST_ROM_X2` to the private
headerless image. Run `python -B -m unittest test_x2_sigma_descent`
or regenerate with `python -B native_x2_sigma_descent.py --write`.
The package check is separate and only applies to the hash above.
