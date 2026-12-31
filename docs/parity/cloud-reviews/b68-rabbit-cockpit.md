# B68 · X2 Rabbit cockpit and pilot order

In the controlled Crystal Snail room, **the pilot wins the overlap with the
vehicle**. At idle, replacing that rule with an opaque chassis mask removes
118 of the 256 fully equipped pilot pixels. The first
difference is which layer supplies a dot. Neither a helmet shift nor a new
animation clock is needed to produce it.

## One dot to compare

For stage 06 event 11, right-facing, all four parts, take visit 62 with
the Rabbit and pilot on image 0 at camera-relative (97, 124). At OAM
coordinate (92, 96), offset (-5, -28),
slot 21 carries pilot color `$9F` and slot 56 carries
chassis color `$D1`. These are CGRAM indices. Both OBJs have
priority 2. The [upload path](../native-code/x2/x2-service-7e2043.md)
clears rotation. The first opaque slot wins before comparison with BG.
The two palette words differ here and at every measured overlap.

The [vehicle call order](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Objects.X2/RabbitRideArmor.Visual.cs#L49-L56)
draws X first, then the chassis. Its [render test](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Render.Tests/RideArmorPilotRenderTests.cs#L223-L244)
skips every pilot pixel already occupied by the chassis. The four
[expected idle counts](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Render.Tests/RideArmorPilotRenderTests.cs#L76-L84)
and [equipment controls](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Render.Tests/RideArmorPilotRenderTests.cs#L211-L215)
for blue, helmet, arms and both agree with that reversed order on native
tiles. The full set is an additional native control. This compares the
source contract at `79557df3a`. No Windows renderer was run here.

## Idle ownership

Each row applies to both directions. Counts cover opaque pilot pixels
after resolving conflicts among X's own layers. The mask column keeps
only those outside the opaque hull. The final pair counts the dark OBJ1
color at index `$91` under the two orders.

| Equipment | Body / legs / arms / base | Pilot first | Overlap | Hull mask | Dark, pilot / mask |
| --- | ---: | ---: | ---: | ---: | ---: |
| Blue | 0 / 0 / 0 / 241 | 241 | 116 | 125 | 0 / 0 |
| Helmet | 0 / 0 / 0 / 248 | 248 | 116 | 132 | 5 / 4 |
| Arms | 0 / 0 / 52 / 189 | 241 | 116 | 125 | 9 / 1 |
| Helmet and arms | 0 / 0 / 52 / 196 | 248 | 116 | 132 | 14 / 5 |
| Full | 46 / 0 / 52 / 158 | 256 | 118 | 138 | 18 / 6 |

The legs slot produces a record when equipped but contributes no winning
dot in these samples. Inspect the [internal layer order](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/PlayerRideArmorPilot.cs#L22-L25)
separately from the final chassis call.

## Boarding and first walk cycle

The head coordinate is the horizontal center and top of the main 16 by
16 helmet piece relative to the vehicle. Left negates the horizontal
offset. The blue head is one pixel lower. Y of the vehicle is 124.
Pixel pairs give total pilot dots and the subset contested by the hull.
They agree between facings. The sampled clock counts singleton visits
starting at zero. These are CPU submissions, not movie frame numbers.

| Visit | Image | Right origin X | Helmet offset | Blue / overlap | Full / overlap |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 32 | 26 | 97 | -9, -28 | 241 / 116 | 256 / 118 |
| 40 | 25 | 97 | -6, -34 | 241 / 116 | 256 / 118 |
| 48 | 24 | 97 | -3, -38 | 241 / 116 | 256 / 118 |
| 60 | 0 | 97 | 0, -37 | 241 / 116 | 256 / 118 |
| 62 | 0 | 97 | 0, -37 | 241 / 116 | 256 / 118 |
| 65 | 0 | 97 | 0, -37 | 241 / 116 | 256 / 118 |
| 66 | 1 | 98 | 0, -40 | 241 / 116 | 256 / 118 |
| 71 | 2 | 105 | 0, -39 | 230 / 111 | 244 / 114 |
| 77 | 3 | 114 | 0, -38 | 219 / 107 | 232 / 112 |
| 84 | 4 | 124 | 0, -39 | 230 / 111 | 244 / 114 |
| 90 | 5 | 133 | 0, -40 | 241 / 116 | 256 / 118 |
| 96 | 6 | 142 | 0, -39 | 230 / 111 | 244 / 114 |
| 102 | 7 | 151 | 0, -38 | 219 / 107 | 232 / 112 |
| 109 | 8 | 161 | 0, -39 | 230 / 111 | 244 / 114 |

## Source and scope

X2 USA SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. Use the [stage 06 placement](../native-code/x2/x2-shared-038128.md)
at `$29:E975`. Choose initial player X equal to event X for right or
one pixel left for left. Align X to the emerging singleton, retain
the mapped floor and enable player phase 2 at visit 32. Initialize
attributes at `$08:9573` through the write to +$A2 and seed equipment
at `$08:C335`. Each visit runs the singleton, then [the rider](../native-code/x2/x2-shared-08b3a4.md),
then [the fixed parts](../native-code/x2/x2-service-08b97c.md).
Hold the facing direction from visit 65. With no hurt timer or competing
actors, `$00:CE92` reaches `$00:CEA8` and `$00:CF80` returns with byte
registers. The actors use DBR $06 and their own direct pages.
The [packet builder](../native-code/x2/x2-service-00d25a.md) uses D=0.

Selected instructions in call order, with headerless offsets and
accumulator and index widths on entry.

```asm
; File   Bus       M  X  Instruction
018778  03:8778   8  8  STX $09EE         ; Publish $6A or $6B according to the helmet bit.
0187A2  03:87A2  16 16  STA $0A09         ; Store $9B46 for the mounted player transfer list.
018102  03:8102   8  8  JSL $00D834       ; Submit the Rabbit on an eligible blink visit.
005886  00:D886   8  8  LDX $12           ; Read selector $04 with D=$0CC8.
00588C  00:D88C   8  8  JMP ($D88F,X)     ; The word at $00:D893 selects $00:D8DA.
0058E6  00:D8E6  16  8  STA $07C0,X       ; Append the direct page to the fourth queue.
008305  01:8305   8  8  ADC $10           ; With carry clear, add the mounted base $6C to the part ordinal.
008311  01:8311   8  8  STA $17           ; Mirror the player's image after the player pass.
005294  00:D294   8 16  JSR $D3F9         ; Encode the active body, legs and arms.
005297  00:D297   8 16  JSR $D49C         ; Append the visible pilot.
00529A  00:D29A   8 16  JSR $D3B3         ; Only now read the Rabbit queue.
04004E  08:804E   8 16  STZ $2103         ; At $7E:204E clear OAM priority rotation before upload.
```

* Stage 06 set zero binds resource $25 at `$2A:B98D`. The scatter list at
  `$2A:FCEA` sends 7,008 bytes. The next resource replaces the last
  352 bytes from VRAM byte $FA00. Only the 6,656 retained bytes are
  eligible here. Missing referenced tiles fail the check.
* The [pose writer](../native-code/x2/x2-service-08c9b8.md) uses
  `$05:9B46` for the mounted pilot. The three requests at boarding
  copy 512, 512 and 256 bytes from `$2C:B0A0` onward to VRAM words
  $6000, $6100 and $6200. The palette sources for OBJ1 and OBJ5
  are `$05:B100` and `$05:BB80`. Player and Rabbit attributes are
  $22 and $2B facing left, $62 and $6B facing right.
* For 140 samples, compare each encoder address, group, image, flip,
  coordinate, tile bias and resolved pointer against the CPU output.
  The [CX4 command](../../../tools/parity/native_x2_moth_parts.py)
  reserves 16 slots in this fixture. Its resulting entries must match
  the independent [projection](../../../tools/parity/native_obj_order.py).
  The opacity check rejects scanline overload among these actors.
* Transfers are assumed complete before evaluating their corresponding
  poses. The test excludes HUD pixels, other actors, actual NMI delay,
  backgrounds and color math. Validate against a live shaft capture
  before assigning the reported screenshot to this particular cause.
  X1 and X3 have separate vehicle and pilot paths.

From XSharp with `XSHARP_TEST_ROM_X2` set, run
`python -B tools/parity/native_x2_rabbit_cockpit.py --write` to regenerate,
or omit `--write` to verify. Run the
[regression](../../../tools/parity/test_x2_rabbit_cockpit.py) separately.
