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
| 47 | `3C:D2C1 / 1E52C1` | 2944 | Palette program $06 |
| 48 | `3C:D2C8 / 1E52C8` | 2944 | Reserve terrain group 0 on admission, run it when the panel releases the camera |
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

## Destructible terrain on the walk out

Event 48 occupies `3C:D2C8 / 1E52C8`. The seven bytes
`02 80 05 0C 00 80 0B` select type 2, Y 1408, handler $0C, group 0
and X 2944. This column also holds the palette and checkpoint markers.
Changing the recorded checkpoint cannot recreate an event already
consumed during the exit scroll.

* [The room panel](../parity/native-code/x3/x3-boss-door.md) sets
  `$1F2A` at `01:E11A` and clears it at `01:E241`.
* [Event admission](../parity/native-code/x3/x3-event-00.md) reserves the
  entrance when the right edge reaches X 2944. `80:DF75` gives the slot
  status 1. While the panel is moving, `80:DA23` selects the restricted
  visit and `80:DB88` skips this status because its high bit is clear.
* On release, `80:F6E7 → 80:F748 → 03:C7B3` dispatches
  [the terrain group](../parity/native-code/x3/x3-event-0c.md).
  Its eight placements occupy masks $80 through $01 in descending order.
  The test at `03:C81A` retains the group for scroll X in [2816,5888).
  Group 0 reads the two little-endian words `$0B00` and `$1700` from
  `06:E043`. Running these visits before release used to retire all eight while
  the camera was still to the left of 2816. A direct checkpoint start
  already had a valid scroll and concealed the defect.

`CameraGroup` keeps the reservation and pauses both admission of members
and retirement during the door hold. Ordinary approaches outside the
hold still obey the same entry, capacity and retirement rules.

The hit and the opening are separate events. The table counts from the
lethal contact on either half of a receiver. Both sides use the same
destruction path at `$07:BA49`, including the weak side via `$07:BA6C`.

| Update | Native routine | Observable result |
| --- | --- | --- |
| T | `$04:CF5C`, `$07:BA49–4F` | HP reaches zero. The target stays in state 04/00. The floor is solid. |
| T+1 | `$07:BA80–95` | Latch the bit in `$1FE0`, load 4, request shake and explosions. |
| T+2 through T+4 | `$07:BA9B` | Decrement to 3, 2 and 1. Retain the slot and terrain. |
| T+5 | `$07:BA9F–A5`, `$07:BAF0`, `$02:D928` | Replace the cells and retire the slot. |

The death delay applies to damage on grouped X3 targets. A direct
`Break` input still starts the action immediately. The smoke checks the
event, effects, slot and collision at the end of each of these updates
for the first stack.

`$07:BA91` requests a vertical shake before `$00:E348` consumes the
first of its 30 counts. The displacement is zero on T+1, one pixel on
the even updates T+2 through T+28, and zero again on T+29 and T+30.
The shake becomes inactive on T+30. The map sends a zero-delay
`OnBreakEffects` request through the level output queue. When it is
delivered at the end of the controller pass, the requested pulse
includes that first count. An input issued between updates still
waits for the next actor pass. The tests check the visible offset and
active flag. They do not compare the order of CPU work inside an update.

The muted `--hornet-breakables` regression starts checkpoint 0 with 32 HP
and Tornado Fang available. It uses buttons through the shaft, conveyors
and both room doors. It crosses the roof, shoots the two stacks, descends
through the second opening, breaks the mixed pair from opposite sides
and drills the two reinforced pillars. The test compares 157 cells at
the start and after the destructions, including the ten retained solids.
It then takes an ordinary death down the left shaft and checks the map
and eight flags again at checkpoint 1. The same route runs with both
object allocation policies. It uses no coordinate writes, saved state,
invincibility, camera overrides or direct calls to break a target.
This is a traversal regression. It does not certify the lift, the
miniboss encounter or full-scene parity against an original movie.

## Checking a stage pixel

`X3HornetCheckpointRenderTests` holds the main scroll at (2816,1280)
and the background at (896,608). The controlled CPU passage from
`test_x3_stage01_checkpoint.py` at `0a765fea` reaches frames 2/6/2
with ten ticks remaining. The two additional approaches use the
[X3 USA checkpoint observations](../parity/cloud-reviews/linux-x3-checkpoint.md)
from `f6f97931`. The player gates the three entrance programs at integer
X 2943. The list selector accepts 2944, and the checkpoint requires 2945.

| Route | Advance | X in pixels | Ticks left | Saved point | WRAM $0338 | Display index $1C |
| --- | ---: | --- | ---: | ---: | --- | --- |
| Walk | 6654 | 2945 + 38/256 | 12 | 1 | `$0D90` | `$0088` |
| Walk | 6655 | 2946 + 158/256 | 12 | 1 | `$0D90` | `$0D90` |
| Dash approach | 6645 | 2944 + 230/256 | 5 | 0 | `$0D90` | `$04CA` |
| Dash approach | 6646 | 2946 + 94/256 | 5 | 1 | `$0D90` | `$0D90` |

The write at `$00:B67A` changes the logical palette immediately. The
display still uses the previous colors for that update. XSharp retains
both planes across redraws until simulation advances. A direct start or
restart binds the loaded snapshot immediately. The table below shows the
controlled and dash phases. In the walk phase the old BG2 sample is
`$0554`. The composited pixel at (88,35) stays `$4AB5` behind opaque BG1.
With actor and HUD layers hidden, the two adjacent presentations differ
at 48 of 57,344 BG1 pixels and 55,168 BG2 pixels. All nine combinations
of the three phases and DX9, D3D11 and OpenGL reproduced these counts.
The render tests control positions and scroll. The separate CP0 input
test above checks playability without setting either coordinate.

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
