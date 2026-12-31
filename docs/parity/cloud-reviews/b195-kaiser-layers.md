# B195 · Kaiser Sigma's BG2 page and the four OBJ records

ENG-20261229-16, R48, X3 USA. With the measured room camera, the
replacement map settles at horizontal scroll **716**, or **204** modulo
its 256-pixel width. The body's 180-pixel screen X lies at the center
of the occupied columns. The two halves of the map share one priority.
The linked records use two different OBJ priorities.

The [private BSNESv115+ ascent](b194-doppler-ascent.md) reaches the first dialogue with Cap.
The second form below uses separate CPU controls. Keep ascent display
numbers, [opening visits](b195-doppler-final.md), scroll passes and
[defeat visits](../native-code/x3/x3-shared-05979c.md) on separate clocks.
The [two-plane projection](b195-kaiser-occlusion.md) checks 12 samples
of the combat cycle. A second-form display capture is still needed.

## The upward crossing selects palette 5

Placement 26 at `$3C:FBAD` (file `$1E7BAD`) is `$1A/10`, Y 2816.
The live event is in `$1D28`. Its side byte is `$1D2A`. Compare the
player at `$09E0` against the marker at `$1D30`. The camera at `$1E60`
reaches this line 152 displays before the player.

| Display | Player Y | Camera Y | Side | `$1F1A` | Row 5 differences from `$0C:E40E` / `$0C:E4E8` |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 3431 | 2912 | 2816 | 0 | 0 | 3 / 16 |
| 3583 | 2816 | 2720 | 0 | 0 | 3 / 16 |
| 3584 | 2814 | 2718 | 2 | 1 | 16 / 0 |
| 3673 | 2736 | 2560 | 2 | 1 | 16 / 0 |

The [stage palette reader](../native-stage-palettes/README.md)
uses selector zero at checkpoint 0. `$06:A499` loads row 5 from
`$0C:E40E` (file `$06640E`). The reverse crossing at `$39:C04D`
(file `$1CC04D`) selects `$06:A4A1` and `$0C:E4E8` (file `$0664E8`).
`$00:B6F4` writes 16 words at `$03A0`. All 505 displays from 3584
through 4088 agree with the latter source. The two ROM rows differ
in all 16 words. The pre-crossing WRAM row already differs from the
checkpoint source in three words.

In the separate CPU control `$05:97A8` saves row 5 at `$7F:CBE0`.
`$05:999D` restores that saved row to target `$7F:C9E0`. Supply black
background colors and an already black OBJ target. Enter `$05:9AF6`
with the clock `$09CB` divisible by eight on each sampled call. The
checkpoint row reaches its target on call 26 and sets the completion
bit on 27. The ascent row reaches it on 30 and sets the bit on 31.
The first call already changes all 16 words. The real wait also
depends on the other rows, the OBJ target and clock alignment. A later
writer between 4088 and the first defeat could still change the saved row.

## Upload and scroll are separate

[Opening](../native-code/x3/x3-shared-059948.md) visit 0 posts selector
`$DA`. At `$00:B524` the byte offset indexes `$06:F49D` (file `$03749D`)
and selects `$06:F71A` (file `$03771A`). Resource `$C2` at `$06:FAFC`
points to `$29:C989` (file `$14C989`). The [worker](../native-code/x3/x3-resource-worker.md)
at `$00:B730` expands 2,048 bytes into `$7F:0000` in the fresh queue
control. After two grants the cursor `$A4` is 8. `$00:B56F` masks
`$D800` to `$5800` in VRAM word units. The copied `$08:8239` reader
at `$7E:2239` requests channel 0, mode 1, `$2115=$80`, `$2116=$5800`,
length `$0800` and source `$7F:0000`. This is the map transfer.
Stage character resource `$7C` is independent.

Of the 1,024 map words, 123 have nonzero tile numbers. Their 120
distinct tile numbers span 299–418. All 123 select **palette 5 and
high BG2** (bit 13 set), including both the upper and lower rows.
Their cell bounds are columns 10–21 and rows 8–21 inclusive. Another
22 words have attributes with tile number zero. Counting nonzero
words alone would overstate the occupied extent.

From display 3673 through 4088 the measured secondary record is
`$1E98=$01`, `$1E99=$0E`, `$1EA2=$FF80`, `$1EA4=$F400`, with
foreground (1792,2560) and BG2 (768,−512). Use this as the controlled
entry for the second form. At visit 89, after the 60-count delay,
`$05:9A6E` (file `$029A6E`) writes `$58` to `$06:2108`. The map
now uses one 32×32 screen at word `$5800`. The following byte stores
preserve the high halves of both offsets.

```asm
; D = body, DBR = $06, M = X = 8
05:9A71  LDA #$4C
05:9A73  STA $1EA2       ; $FF80 becomes $FF4C, signed -180
05:9A76  LDA #$00
05:9A78  STA $1EA4       ; $F400 retains its high byte
; D = $1E98, DBR = $06, M = 16, X = 8, mode $0E
00:E28E  LDA $1E5D
00:E291  LSR A           ; $0700 becomes $0380
00:E292  CLC
00:E293  ADC $0A         ; $0380 + $FF4C modulo 65536 gives $02CC
00:E295  STA $05
```

[HalfX](../native-code/x3/x3-shared-00e1a3.md) adds full camera Y.
`$00:E118` limits the initial 52-pixel horizontal correction.
The copied [NMI writes](../native-code/x3/x3-service-7e2043.md)
at `$7E:20D2–20E3` (ROM `$08:80D2`, file `$0400D2`) send the
low and high bytes of `$B9` to `$210F`, then `$BB` to `$2110`.

| Pass after map selection | HOFS | VOFS | Occupied X interval, end excluded | Column destinations in words |
| ---: | --- | --- | --- | --- |
| 1 | `$02F0` | `$FE00` | [96,192) | `$581E,$581F` |
| 2 | `$02E0` | `$FE00` | [112,208) | `$581C,$581D` |
| 3 | `$02D0` | `$FE00` | [128,224) | `$581A,$581B` |
| 4 | `$02CC` | `$FE00` | [132,228) | `$5818,$5819` |
| 5 | `$02CC` | `$FE00` | [132,228) | none |

The first four column pairs avoid the occupied columns. The X intervals
project source [80,176) through the 256-pixel wrap. Y covers source
[64,176) before any scanline-origin convention. These are cell bounds.
The transfer, page selection, first palette change and first submitted
OBJ are separate events.

## Body and linked records

`$05:9A26` sets bit 0 of parent `+$36`. While it remains set,
`$07:8F26` skips submission of each [linked part](../native-code/x3/x3-actor-44.md).
The body's `+$12=$0C` dispatches through `$02:D678` to the return at
`$02:D68E` on the checked visits after selection. The marker opens
message `$33` and `$05:9AAC` clears the OBJ row at `$0480`.

The dialogue countdown goes from zero to `$FF` at `$05:9ADA`.
That is visit 518 on the admitted route and 517 in the isolated
opening. `$05:9AE4` clears the inhibition bit, `$05:9AE8` switches
the owner to list 6 and the four records are queued on that pass.
The isolated timer check and last HP check use poses `28/00/0B/0E`
in hexadecimal, in queue order. The controlled last HP check at 827
and the lethal contact retain the same order. `$02:D6DA` stores
pointers starting at `$0800` and
`$03:8F90` (file `$018F90`) sends the low six attribute bits to
`$6224,Y`. The CX4 count read is pinned to zero per descriptor.

| Record | Attribute | OBJ palette | Priority |
| --- | --- | ---: | ---: |
| `$5F` | `$39` | 4 | 3 |
| `$44/04` | `$39` | 4 | 3 |
| `$44/00` | `$39` | 4 | 3 |
| `$44/02` | `$29` | 4 | 2 |

`$07:8F1D` writes `$39` on sync. `$07:8EBA–8EBC` (file `$038EBA`)
then clears bit 4 for subtype 2. The queue keeps a pointer, so the
later store affects the packed result. In the observed mode shadow
`$CF=$09`, high BG2 lies above OBJ2 and below OBJ3 wherever those
layers are enabled and opaque. The first combat rise at relative
visit 3 moves the owner up one pixel and increments VOFS to `$FE01`.
See the [traversal](../native-code/x3/x3-shared-059c9d.md) for the
additional horizontal increment at the left reversal.

After the second lethal contact the [defeat control](../native-code/x3/x3-shared-05979c.md)
reaches the hide marker on its own visit 643. `$05:9E04` writes
`$11` to `$C1`. `$7E:2336` forwards that main-screen mask to `$212C`.
BG2 loses main-screen enable while OBJ remains enabled. Thirty more
visits expire the timer. `$05:9E1E/21` then use **16-bit X** to store
`$8000` into both offsets. The map does not need a new transfer to
lose main-screen visibility.

## Engine checks

Source review of XSharp `79557df3a` gives three checks for the next
comparison. The comparison here does not execute a managed renderer.
These observations concern the stage 13 second form in X3. No
corresponding page or linked actors are assumed in X1 or X2.

* [DopplerSigmaHull.UpdatePosition](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X3/DopplerSigmaHull.cs#L76-L84)
  subtracts the owner camera, which reads [Battle.BackgroundX](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X3/Controllers/DopplerSigmaBattle.cs#L31)
  on reveal, initially 76. Applied to the [zero anchor](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X3/DopplerSigma.cs#L73-L80)
  this yields [4,100), 128 pixels left of the settled CPU projection.
  The original offset alone omits half of foreground X, 896 here.
* [DopplerSigmaPart.OriginalObjectPriority](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X3/DopplerSigmaPart.cs#L24-L28)
  gives all three parts 3.
  Compare subtype 2 against high BG2 at the first shared submission.
* [The resource builder](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/build/StageEffectResources.targets#L574-L581)
  uses `$0C:E40E` for the Kaiser
  sheet. Compare the live stage row at the Cap blackout and again when
  the Kaiser target is restored. The ascent selects `$0C:E4E8`.

From `tools/parity` run `python -B -m unittest -v test_x3_kaiser_layers`
with `XSHARP_TEST_ROM_X3`. The extra live check requires
`XSHARP_TEST_DOPPLER_ASCENT` pointing to the private pair of runs.
The CPU tests isolate the map job, the selected palette and the
camera, expiry, submission and defeat boundaries. They skip intervening
waits that are covered by `test_x3_doppler_final`, `test_x3_sigma_opening`,
`test_x3_kaiser_attacks` and `test_x3_sigma_defeat`.
