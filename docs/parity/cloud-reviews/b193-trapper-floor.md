# B193 · How the Doppler III floor covers the Trapper beam

**The eighth segment reaches the floor. One edge row can remain visible.**
In two controlled X3 USA runs, the last beam segment contributed
683 points on the first row of solid BG1 across the two alarms.
It contributed zero below that row. At 4,336 deeper points an
earlier object in OAM wins the sprite comparison. Low BG1 then
covers that object. The later beam cannot replace the losing sprite.

The [sensor listing](../native-code/x3/x3-actor-trapper.md) already
covers detection, the eight requests and contact. The new checks
follow the two detached roles through display. These results are for
stage 12, separate from the shorter Volt Catfish sensors in stage 5.

## Native inputs and draw order

Stage 12 events 40–44 are type 3, ID $3D, parameter 0, at Y 1352
and X 1536, 1664, 1792, 1920 and 2048. Use object set 2, resource
$C6. $7F:82C6 and $7F:83C6 supply tile bias $80 and attribute $2B.
For terrain, $00:87D7 writes the first 16 tiles. Selector $1C via
$06:F4F9 places $7B at VRAM word $1100 for 18,624 bytes. The
material is $3B at every sampled opaque floor point, with BG1
priority low. The sampled screen source is camera Y + screen Y + 1.

$05:BE74 calls $05:C036 as soon as detection succeeds. This emits
the flash independently of any later segment. Starting next visit,
$05:BF52 calls $05:BFF4 before incrementing +$36. The angle is copied
to +$1B, the zero-based row to +$1C. Even the final segment retains
its original direction when the body returns to angle 16. On the
effect pass $01:FB67 → $01:FB73 uses +$03 to dispatch through $01:FB7D.
The short entries below use direct page D at the effect and DBR $06.
M and X start and finish at eight bits.

| Bus / file | Selected instructions | Consequence |
| --- | --- | --- |
| $01:FBA4 / $00FBA4 | `LDA #$04`, `STA $12`, `LDA #$20`, `STA $1A` | Segment enters queue 4 for 32 submissions. Script 2 selects poses 6–10. |
| $01:FBB6 / $00FBB6 | `LDA $1C`, `ASL A`, `STA $0000` | Double the row. $01:FBBC subtracts 14 from +$1B and shifts left four times. Add the doubled row to select Y. |
| $01:FBCA / $00FBCA | `REP #$20`, `LDA $05`, `CLC`, `ADC $DB2B,Y`, `STA $05` | Add a signed horizontal word. $01:FBD4 restores byte A. With the placement sign clear, $01:FBE8 adds a word from $DB7B at twice the row to vertical +$08. |
| $01:FBF0 / $00FBF0 | `LDA #$02`, `STA $12`, `LDA #$30`, `TRB $11` | Flash enters queue 2 and clears just the two priority bits. $2B becomes $0B. Both roles use palette 5. |
| $01:FBF8 / $00FBF8 | `LDA #$20`, `CLC`, `ADC #$10`, `STA $1A` | 48 submissions. Script 3 selects pose 11. |
| $01:FC0E / $00FC0E | `LDA $DB10,Y`, `ASL A`, `STA $0000` | Range 0 selects row 7. The two 16-bit additions at $01:FC28 and $01:FC3F use $DB2B and $DB9B. $01:FC44 restores byte A. |

The two centers end at the same X. Their Y values differ by eight
pixels. Within the isolated control, the flash submits on visits
1–48 from detection and the eighth segment on 9–40. Test each
placement with X held 106 pixels below the sensor. At event 40 also
vary the player's horizontal offset. These are local visits from
actor setup with free queues.

| Offset | Detection visit | Heading | Both centers relative to sensor X |
| ---: | ---: | ---: | ---: |
| −46 | 60 | 18 | −56 |
| −24 | 42 | 17 | −28 |
| 0 | 1 | 16 | 0 |
| +24 | 179 | 15 | +28 |
| +46 | 197 | 14 | +56 |

Packing the segment before the flash as input to the CPU selector
still puts the flash first in OAM. The two queue-2 entries have
priority 0 and cover 496 distinct points. The queue-4 entry has
priority 2. After removing duplicates on the mirrored center line,
the counts for the isolated pair are as follows.

| Pose | Visits | Beam opaque | On or below floor | Covered via flash | Beam at top edge |
| --- | ---: | ---: | ---: | ---: | ---: |
| 6 | 8 | 88 | 54 | 44 | 10 |
| 7 or 9, each | 8 | 134 | 79 | 67 | 12 |
| 8 or 10, each | 4 | 186 | 107 | 93 | 14 |

## Display witnesses

The controlled cold start selects stage 12, progress 1, checkpoint 2
and mask $FF at $00:9ABC on advance 828. Press Start on 636 and
720, Right on 1230–1257, Left on 1294–1352 and Right from 1395.
The two modes use BizHawk 2.11, BSNESv115+, CX4, audio muted,
100% clock and no skipped frames. One run pauses between advances.
The route is independent of the reported playthrough.

On advances 1520–1637 both modes agree on all 118 RGBA frames,
590 whole-domain hashes (WRAM, VRAM, CGRAM, OAM and APURAM),
118 low-WRAM samples and 3,131 callbacks. The observer also retains
OAM, VRAM and CGRAM on displays 1545–1637 and checks each buffer
against its domain hash. Each run reported two X11 BadMatch warnings
and no Waterbox hash mismatch. All 118 CX4 commands finished on
the advance where they began. Each display used the preceding
command after the next OAM DMA. The test checks all 93 OAM projections,
six independent command executions and the final RGB555 at every
one of 48,832 distinct display points occupied by these roles.

| Flash / last segment | World X | Flash displays | Segment displays | Beam wins on the top floor row | Covered below |
| --- | ---: | --- | --- | ---: | ---: |
| $18B8 / $19B8 | 1592 | 1549–1596 | 1557–1588 | 299 | 2,168 |
| $18D8 / $19D8 | 1608 | 1584–1631 | 1592–1623 | 384 | 2,168 |

Other objects win 85 points on the top row. The flashes overlap
for 13 displays. Together they win 44,496 distinct OBJ points
and low BG1 covers every one. Brightness is 15, mode $09, TM $13,
TS zero and color math off. Conservative scanline counts stay within
the object and tile limits at the sampled rows.

On display 1557 with camera (1457,1280), both examples use the first
alarm. At (130,191) only beam entry 41 contributes index 223, giving
RGB555 $739C. At (135,192) entries 16 and 17 contribute 209 before
entry 41 contributes 223. BG1 then wins with index 38, RGB555 $1484.

## Host comparison and reproduction

At b278f85d, `TrapperLight` already assigns flash/segment queues
2/4 and priorities 0/2. On layer zero `Sprite.ObjectPlane` separates
the pair into −2 and 0. `RenderLowerWorld` in `SnesColorComposition.cs`
can draw the flash behind terrain before `DrawWorldActors(0)` draws
the beam. Check whether the selected sprite pixel survives across
those passes. A painter that forgets the earlier opaque flash at
(135,192) would reveal entry 41. `OriginalObjectPalette` gives 7
in both classes, while this stage uses 5. Both numbers qualify for
the host's optional OBJ color math. The comparison is by source.
No managed screenshot or exact affected frame was provided.

Use `tools/parity` on PYTHONPATH and the project revision in
`XSHARP_TEST_ROM_X3`. The [observer](../../../tools/parity/linux_x3_trapper_floor.py)
requires the Linux BizHawk environment and a fresh private destination.
The [test](../../../tools/parity/test_x3_trapper_floor.py) runs its CPU
checks without the private capture. Set `XSHARP_TEST_TRAPPER_FLOOR` to
the pair's base directory to enable the display checks. A pair of
earlier captures can still verify 118 low-WRAM samples and the last
93 displays. The observer reports this narrower scope and rejects a
pair that mixes formats.

```sh
python -BuP -m linux_x3_trapper_floor --capture --base "$XSHARP_TEST_TRAPPER_FLOOR" \
  --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
python -BuP -m unittest -v test_x3_trapper_floor
```
