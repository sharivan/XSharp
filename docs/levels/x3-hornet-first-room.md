# X3/01 first room and checkpoint 1

The X3 USA LoROM (SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`)
has 125 placements in this stage. All 125 decoded rows agree with
`events/native.json` in `X3/01.xlevel`. Addresses below use the original
bank and the headerless file offset. Coordinates and color indices are decimal.

| Event | Address / offset | X | Change on a rightward crossing |
| --- | --- | ---: | --- |
| 0–2 | `3C:D15D / 1E515D` | 384 | Camera admits palette programs $03, $04 and $05 |
| 36 | `3C:D26D / 1E526D` | 2512 | Object selector 4 |
| 38 | `3C:D27C / 1E527C` | 2552 | Entrance panel, camera destination 2560 |
| 39 | `3C:D284 / 1E5284` | 2688 | Palette 1 |
| 42 | `3C:D29B / 1E529B` | 2808 | Exit panel, camera destination 2816 |
| 43 | `3C:D2A3 / 1E52A3` | 2816 | Background offset changes from (−640, 0) to (−512, −32) |
| 45 | `3C:D2B2 / 1E52B2` | 2880 | Object selector 5 in either direction |
| 46 | `3C:D2BA / 1E52BA` | 2944 | Palette 2, back to 1 on reversal |
| 47–48 | `3C:D2C1 / 1E52C1` | 2944 | Palette program $06 and terrain group 0 have their own gates |
| 49 | `3C:D2CF / 1E52CF` | 2944 | Record checkpoint 1 only once integer X **exceeds** 2944 |
| 50 | `3C:D2D6 / 1E52D6` | 2944 | Region [2944,3016) × [1408,1472) requests maximum scroll X 5632 |

Checkpoint 1 at `06:AA6C / 032A6C` loads object/background/palette
`5/0/2`, spawn (2880,1280), camera (2816,1280) and half-speed background
tracking. The palette selector changes at equality. Checkpoint progression
can occur one pixel later. The two panels, camera requests and progress
marker have separate effects. See [spatial triggers](native-spatial-triggers.md)
and [door handoff](native-boss-doors.md#returning-from-a-scripted-scroll).

## Why a direct restart looked different

The three entrance effects keep their clocks when the player leaves
their rectangle. Rows `06:DBF9..DC10 / 035BF9..035C10` give each one
[256,2943) × [256,1535). Their last frames used to be painted again when
the engine selected a new palette even while the clocks were paused.
The three headers at `05:818E`, `05:819F` and `05:81BC` give $03 colors
28–31, $04 colors 65–79 and $05 colors 108–111. At `06:A1A6` selector
2 points to `06:A27B / 03227B` relative to `06:A172`. Its seven records
write 16 colors apiece starting at 64, 96, 16, 32, 48, 80 and 112. All
105 nontransparent entries in **each** packaged layer agree with the
bank-$0C sources. Every phase of $04 and $05 disagrees with the fresh
palette at all 19 of their combined slots. A direct restart has no entrance effects. Native
X3 effects now observe a change of palette while paused without copying
the old colors into it. The next timed instruction can still update the
palette after the player returns.

Selected instructions from the supplied image, with intervening code omitted.

```asm
03:C4BF  JSR ($F566,X)   ; Forward event $04/0B selects $03:F6AD.
03:F6AD  LDA #$FE00      ; Half-speed X offset −512.
03:F6B0  STA $1EA2
03:F6B3  LDA #$FFE0      ; Y offset −32. Tracking mode survives.
03:F6B6  STA $1EA4
39:C058  AND #$0F        ; Forward $17/12 uses the low nibble.
39:C05A  STA $1F1A       ; Select palette 2.
39:C05D  JSL $00B67A     ; Request its palette upload.
00:B6C5  LDA $A172,Y     ; Read the stage list offset in bank $06.
00:B6CC  LDA $A172,Y     ; Resolve the selected list after adding 2 * selector.
00:B6EC  LDA #$0010      ; Sixteen colors per record.
00:B6F6  STA $0300,X     ; Copy from bank $0C into the palette shadow.
3D:FF3E  LDA $05         ; Marker X in the current controller.
3D:FF40  CMP $09DD       ; Carry set while marker >= integer player X.
3D:FF4E  ROR A           ; Carry becomes the test bit in a cleared byte.
3D:FF4F  EOR $0B         ; Subtype $01 keeps that side.
3D:FF53  BNE $FF60       ; Wait or retire while X <= marker.
3D:FF59  STA $1FB5       ; Store only the low six checkpoint bits.

02:FEE1  JSR $FEEF       ; Running effect $33, test life and rectangle.
02:FEE4  BCC $FEEA       ; Closed gate returns directly.
02:FEE6  JML $04BC02     ; Only an open gate enters the sequence clock.
02:FEEA  RTL
02:FF08  LDA $09DD       ; Integer player X.
02:FF10  CMP $DBE3,X     ; Right edge at table base + selector * 8 + 2.
02:FF13  BCS $FF25       ; Equality is already outside.
04:BC0A  DEC $13         ; Only an expired timer advances the instruction.
04:BC0C  BNE $BC00
04:BC80  STA $0300,X     ; Copy the next color to the palette shadow.
```

`X3HornetCheckpointUsesIndependentBackgroundAndRespawnThresholds`
checks events 43 and 49 with both allocation modes, including reverse
travel and fractional X at equality.
`X3HornetCheckpointDoesNotInheritFrozenEntranceColors` loads the three
packaged programs individually and checks both layer bindings, cached
palette reloads and re-entry. The editor's `PalettePreviewTests` also
check a resource change before the next preview tick, with controls for
active effects, authored animations and X1/X2. The muted `X3/01.xlevel 0 --room-doors`
check positions X on the approach, then uses controller input through
both panels, crosses the palette line in both directions, and compares
the seven rows on both layers with the death restart. These checks do not establish
full-scene movie parity or the exact visible frame on the original PPU.

## Checking a stage pixel

`X3HornetCheckpointRenderTests` holds the main scroll at (2816,1280)
and the background at (896,608). It lets programs $03–05 reach frames
2/6/2 with ten ticks remaining at the last eligible update. This is the
phase of the controlled CPU passage in `test_x3_stage01_checkpoint.py`
at `0a765fea`. The two BGR555 samples change while the saved point is
still zero, then match a fresh checkpoint 1 load.

| Plane | Tile grid | Descriptor | Color index | Stage pixel | Before | After |
| --- | --- | --- | ---: | --- | --- | --- |
| BG1, full scene | (2911,1404) | `$269D` | 28 | (95,123) | `$04CA` | `$0D90` |
| BG2, foreground hidden | (984,644) | `$1365` | 65 | (88,35) | `$0D2D` | `$4630` |

The CPU grid difference for BG1 is (95,124). XSharp places each scene
at `grid * 256 + WORLD_OFFSET`, with an offset of (0,−1). Stage row 124
therefore shows the next texel, index 23, which stays `$6338`. A frozen
presentation with the camera shifted by the same offset checks the
changing color at exactly (95,124). The palette fingerprints zero the
seven transparent bank starts before comparing the other 105 entries.
