# B361. The missing foreground characters in Mac's room

X3 stage 00 needs character bank 1 during the playable Zero
segment. The stage file on XSharp `ce0f310a6` enumerates banks
0 and 2. The foreground map in Mac's room
references all 203 characters replaced by bank 1. The stored
entrance characters disagree at **30,752 foreground points**
after the camera reaches the room. Of those, 5,757 would
be transparent with bank 0 and opaque with bank 1.

The [room setup](../native-code/x3/x3-shared-03bb75.md) and the
[earlier character change](../native-code/x3/x3-shared-03ac7c.md)
are separate controls. This study joins them through the surviving
VRAM range. The CPU visits below are local to each setup. They do
not establish elapsed display frames between the two rooms.

## Stage 00 transfer at the B360 handoff

X3 USA SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. Bus addresses, headerless
file offsets and selector bytes are hexadecimal. Character numbers,
pixel counts, coordinates, map IDs and visit counts are decimal.

The [stage setup](../native-stage-jobs/x3.md) at $06:F4B1
(file $0374B1) requests 32,256 bytes from resource $1B to VRAM
word $1100. The worker produces 32,160. Keep the last 96 bytes
outside this comparison. The forced-blank routine $00:87D7
initializes the first 16 characters at VRAM word $1000.

After the ceiling event the fixed owner at D=$0CC8 saves the
current object selector at +$43. At $03:ACB6 (file $01ACB6) it
requests a temporary stage 00 resource. The second task uses a
different selector and consumes the staged output.

```asm
03:ACB6  LDA $1F18        ; M8/X8, save the current object route
03:ACB9  STA $43
03:ACBB  LDA #$0F
03:ACBD  STA $1F18
03:ACC0  JSL $00B1DC      ; post slot $10 for $00:B1FC
03:ACC9  LDA $0040        ; later owner visits, poll the first job
03:ACCC  BNE $ACDB        ; Z=0 returns
03:ACD2  LDA #$01         ; after two increments of +$02
03:ACD4  STA $1F19
03:ACD7  JSL $00B5A5      ; post slot $20 for $00:B5CC
00:B5CC  REP #$30         ; task, M16/X16, DBR=$06
00:B5CE  LDA #$0000
00:B5D1  TCD
00:B5D2  LDA $1F19
00:B5D5  AND #$00FF
00:B5D8  ASL A            ; selector 1 adds two to the stage offset
00:B5D9  STA $00
03:ACE9  LDA $43          ; owner again, M8/X8, after timer and floor
03:ACEB  STA $1F18
03:ACEE  STZ $1F19        ; clears the request byte, no undo transfer
```

1. The object directory $08:8623 selects the word at $08:8665.
   Its record $08:8879 (file $040879) stages resource $81 at
   $7F:0000. The [resource descriptor](../native-resource-streams/x3.md)
   at $06:F9B7 (file $0379B7) points to $27:8799 (file $138799).
   The decoder writes exactly 6,496 consecutive bytes.
2. In the [tile directory](../native-tile-programs/x3.md) read
   $06:A085, then $06:A0A5, then $06:A130 (file $032130).
   The transfer starts at VRAM word $4000. At 32 bytes per
   character, ($4000 − $1000) × 2 ÷ 32 gives character 768.
   The last destination word is $4CAF. Palette offset $000C
   has an empty program.
3. Replay the [existing handoff](../../../tools/parity/test_x3_intro_identity.py)
   with the same 17 supplied reader stalls. The first job spans
   visits 1–20, the second 21–28.
   At release on visit 82, $1F18 returns to $02 and $1F19
   to zero. A separate task replay blocks the first two queue
   opportunities and verifies every eight-byte publication.

| Publication | WRAM byte | VRAM word | Bytes |
| ---: | --- | --- | ---: |
| 1 | 7F:0000 | 4000 | 1,024 |
| 2 | 7F:0400 | 4200 | 1,024 |
| 3 | 7F:0800 | 4400 | 1,024 |
| 4 | 7F:0C00 | 4600 | 1,024 |
| 5 | 7F:1000 | 4800 | 1,024 |
| 6 | 7F:1400 | 4A00 | 1,024 |
| 7 | 7F:1800 | 4C00 | 352 |

## Camera crossing and the linked actors

Use the [existing door fixture](../../../tools/parity/test_x3_intro_return.py)
with Zero at (6096,679), camera (5888,512), seed $8A95, object
selector 4 and the post-marker palette 5. Hold Right through
visit 258. Grant the native loader between gameplay passes.
The table clips the affected 8×8 foreground characters to the
camera width. It counts different color indices before animation,
sprites or other layers. The final two columns are the little-endian
ID and subtype words at $0D22 and $0D62.

| Visit | Camera X | Zero X | Different points | $1F18 | Mac | Hanger |
| ---: | ---: | ---: | ---: | --- | --- | --- |
| 18 | 5888 | 6117 | 0 | 04 | 0000 | 0000 |
| 71 | 5890 | 6118 | 0 | 04 | 0000 | 0000 |
| 76 | 5902 | 6120 | 0 | 04 | 0000 | 0000 |
| 77 | 5905 | 6120 | 145 | 04 | 0000 | 0000 |
| 100 | 5961 | 6131 | 7,638 | 04 | 0000 | 0000 |
| 125 | 6023 | 6142 | 16,407 | 04 | 0000 | 0000 |
| 150 | 6084 | 6153 | 24,564 | 04 | 0000 | 0000 |
| 168 | 6128 | 6162 | 30,752 | 04 | 0000 | 0000 |
| 176 | 6144 | 6165 | 30,752 | 04 | 0000 | 0000 |
| 258 | 6144 | 6165 | 30,752 | 05 | 0000 | 0000 |
| 261 | 6144 | 6165 | 30,752 | 0D | 0000 | 0000 |
| 327 | 6144 | 6165 | 30,752 | 0D | 0162 | 014C |

The first difference reaches the view at visit 77. Waiting until
the object selector changes at 258 or until the pair appears
at 327 would already expose the wrong characters during the scroll.
The two door jobs execute $00:B1FC on 258–260 and
261–266. Neither schedules a character upload to $4000.

* The foreground room starts at (6144,512). The package's scene
  number 80 corresponds to native scene 11. The layout, scene,
  block and map tables are $35:F800, $38:8000, $16:8000 and
  $18:8000. Compare map indices, collision values, palette numbers,
  layer bits and both flips before resolving the package tile IDs.
* The door changes map positions 144, 160 and 176 from 1, 2, 3 to
  4, 138, 5 on visit 18. It restores all three on visit
  258. These six map definitions are outside the replacement
  range. They cannot explain the widespread difference.
* 518 of 1,024 8×8 cells reference the new bank, all
  low priority in source rows 32–191. They use palette
  rows 3, 6 and 7 in 4, 378 and 136 cells. All
  33,152 points in those cells are opaque with the correct bank.
  The row range fits a 224-line view with or without the extra
  SNES source row. Bank 2 would differ at 31,573 points.

## Palette and package controls

The [palette reader](../../../tools/parity/native_stage_palettes.py)
runs marker 74, type 2 ID $17 subtype $45, at X=6016. At 6015
the reverse crossing selects 4. At equality the forward handler
$39:C054 selects 5. List $06:A239 copies $0C:BC80 and $0C:BC60
to $03C0 and $03E0. Both directions reproduce the static package
colors from the opposite state. Changing only palette 4 to 5 with
the correct character data changes 24,192 static color results
within the affected cells. The 30,752 bank differences
persist with palette 5 fixed. Programs $2A and $2B start at
indices 122 and 106. Their animation
phases are outside this static comparison.

In `resources/index.json` the 7 object values, 2
background values and 8 palette values produce
112 configurations. Compare
(object, background, palette) triples (4,0,4), (4,0,5) and (5,0,5).
All three resolve the same foreground character data as the base
stage. The later (5,2,5) snapshot agrees with resource $82.
No bank 1 snapshot is available in this package.

The 203 old native IDs collapse to 183 package
slots. Their replacements are all distinct. 11 existing slots
each need more than one new pattern. Four slots also serve unrelated
characters. Slot 0 is one example. Rebuild the tile references
together with the tileset to avoid corrupting those aliases.
There are 19 foreground and 2 background layout positions
using at least one ID in this range. A permanent global replacement
would also touch the opening flight area.

## Engine handoff

* `MegaEDXCore/MegaEDX/MMXCore.cs` already maps stage 00 tile
  selector 1 to object route $0F in `LoadX3StagedTiles`. The optional
  isolated .NET probe runs `LoadGFXs` and `LoadTiles` for selectors
  0, 1 and 2. All three 6,496-byte windows at buffer offset $6000
  matched the CPU decoder by SHA-256 in the reviewed build.
* In `XSharp.Enemies.X3/Intro/X3MacCaptureControl.cs` the
  `WaitForLoad` step already raises `LoadBackground` for one visit.
  `XSharp.Tests/X3MacCaptureTests.cs` records entry, objects and
  background at steps 1666, 1667 and 1670 in its own three-grant
  setup. `Mac.cs` consumes `LoadObjects` but does not consume
  `LoadBackground` in the reviewed source.
* Export bank 1 before connecting that signal. The stage 00
  dependency in `ROMExporter/LevelWriter.Animations.cs` currently
  adds 2. `ROMExporter/LevelWriter.cs` enumerates the cross product.
  Adding 1 alongside 0 and 2 would give 168
  states. `JsonLevelLoader.SelectGraphics` rejects a missing state
  before binding graphics. The packaged `BaseEngine.BackgroundTile`
  setter retains the two other selectors.
* Apply bank 1 on the resource signal and keep the characters
  resident through the Mac entrance, across object and palette
  selectors. Distinguish the owner's cleared request byte from
  the last VRAM content. Preserve the later
  [Maoh bank 2 transfer](b362-maoh-room.md).
* This detects a package discrepancy. The two CPU controls leave
  the intervening traversal unmeasured. Compare the mixed and X3
  profiles in the active engine, including retry and stage reset.
  This is an X3-specific handoff. No X1 or X2 selector is inferred.

## Reproduce

Use the pinned private X3 image and run in `tools/parity`.

```sh
python -B native_x3_mac_room.py --write
python -B -m unittest test_x3_mac_room
```

Omit `--write` to compare the report in place. Set
`XSHARP_MAC_ROOM_DOTNET` to the .NET 9 executable path to include
the managed loader test. It builds in a temporary directory using
the local SDK, compares digests and removes the temporary outputs.
