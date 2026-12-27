# Wheel Gator | Final gate, wave and attack timing

Disassembly and bounded CPU tests use the supplied USA X2 image. The [symbol catalog](../../../../MegaEDXCore/Research/mmx2-wheel-gator.json) binds every span to the revision by SHA-256. Times here count updates of the relevant routine. A task stall, an inactive object or a lagged field can change the number of displayed frames. These findings do not establish replay parity.

## Final door and room load

- Stage 08 has a final type 00 event at `$29:F4C8` (ID 07, selector 8F, X 3832, Y 1383). The ordered arena/body pair 45/3C is at `$29:F4DF/E6` (3968, 1384). Stage 12 decimal has its own pair at `$29:FDC6/CD` (896, 1384).
- `$01:E306` returns zero for stage 08, ID 07 and bit 7 set. At `$01:E01D` this skips the store to `$1F27`. The stage 08 pool cleanup also skips `$08:DEE9` (slots from `$1518` up to `$1818` exclusive, stride 48). The open replacement has six copies of map 7 at `$06:E4B9`. Closed rows 1, 2, 3 at `$06:E3A5` repeat across both columns.
- `$01:E0BD..E0C6` stores saved door X + 8 into both horizontal camera limits, yielding 3840. Before the camera comparison at `$01:E0EF`, the special path posts `$00:9371` to task offset `$50` and calls `$01:E31D`. This sets `$1F6A`, clears 128 bytes at `$6B00`, copies 32 bytes from `$2F:9FE0` to `$6A00`, zeros `$1F6D/E` and increments `$1F6C`. The display task expects `$00BD=0` and `$00BE=$0F` here.
- After camera alignment the door moves to saved X + 16 and closes. At the closing marker `$01:E133` restores the foreground, releases X, resets the freeze flags and restores the saved velocity. Then `$01:E185` loads `$80` and `$01:E187` writes it to `$1F62`. Camera arrival alone is too early for boss admission.
- `$03:B67E` compares stage with decimal 12 through `$08:E2DF`. Ordinary entry needs `$1F62` bit 7. If `$1FC1` bit 6 is set it branches to completion. Otherwise `$03:B691` locks X and selects overlay `$5C`. Request 1 goes through `$00:AD18`, scheduling `$00:AD38` at offset `$10`. The stage word at `$2A:B2E4` is `$00FA`, the second word of that list at `$2A:B3D0` is `$08BA`, both relative to `$2A:B2D4`. The resulting list at `$2A:BB8E` contains records 62 and 63 and an FF terminator.
- Rematch skips readiness, prior clearance and the load request. **Both routes** return after their first admission step and then poll the low byte at `$0040` (`$03:B6BB`, 8-bit accumulator). This distinguishes the test from a 16-bit read of the whole task slot.

The [checkpoint 3 CPU and managed comparison](../../../parity/native-gator-wave/README.md) follows the final door with Right held from gameplay pass 20 through 97. The first normal play pass is zero. Arena updates start on 203, the camera reaches 3840 on 266, and the door posts readiness before the arena and body on 349. The player then stands at Y=1469. The managed arena gives the same height when advanced from 203. Keeping either the owner inactive or the crossing flag set through 348 gives Y=1472. These are controlled host schedules. The comparison also measures two shoulder presses four passes apart and the resulting change in the wave.

## First update, surface and combat

1. At camera + (184, 240), selector 5 launches and moves immediately. Subtracting 64 from upward speed 2048 before integration yields zero on step 32 and negative speed on step 33. Selector 7 takes over on that negative step. `$03:C0B8` augments terrain at Y strictly greater than camera Y + 181.
2. Landing sets selector 9 and a countdown of 60. The gauge gains one unit on update 60 after landing, reaches 32 on update 122 and releases X on update 124. The next action is a forced dive. The dive increments `$1F53`, sinks for 224 updates after its marker and waits for the wave service before selecting bait or ambush.
3. Event 45 (`$05:8639`) skips one noninitial wave step when `$0A83=0` and `$0A12 & $30` is nonzero, writing 4 to `$0A83`. Both paths still check `$1F54` before correcting X. The profile 5 cycle switches to profiles 0 through 4 on request and clears `$1F53` after their repeats. The ring index wraps with mask 127. `$00:D2C6` handles the Cx4 request independently of the body.
4. The body checks the action before contact and shot reception. Group 61 selector 0 has marker bit 6 after cumulative durations 126 and 170 on its first traversal. Its relative jump returns to record 3. The volley alternates projectile roles 4 and 6 for two or four releases, then waits 60 updates. Animation jumps are relative to the signed displacement word itself (`$08:C673`).
5. Charging samples 37 pixels ahead. Tile `$3E` skips grinding. Other nonzero samples start a 60-update timer. On its expiry `$03:C0E1` edits one cell 40 pixels ahead with the map pair indexed by height and facing. Stages other than 08 add 44 bytes to the table offset. Swallowing separately scans nine shot slots in `[$10D8,$1318)`, stores the weapon column in `$1F56` and tests `$06:D444` for spit eligibility.

## Sound requests

Door effects call the centered routine `$00:8549`. Body and projectile effects call `$00:851E` with spatial pan. The two music requests use `$00:8457` only when `$1F39` is nonzero.

| Request | Source | Trigger |
| --- | --- | --- |
| 36 / 37 | 01:E092 / E118 | Open / close the final gate |
| 27 / 1A | 03:B6A1 / B7D3 | Admission / release after the last HP increment |
| 14 | 03:B776, B98E, BAC3, C171 | Intro landing, dive, ambush landing or surface crossing |
| 15 | 03:B7B8 | Each HP increment |
| 21 | 03:B80C | Successful damage check before the lethal branch |
| 70 | 03:BA92, BB22 | Capture on ascent or descent |
| 0D | 03:BB79 via 08:DBE4..DC34 | Common damage cue for a surviving bite without a special energy response |
| 71 / 72 | 03:BDC2 / BE0F | Charge when the low four global tick bits are clear / grind when the low two are clear |
| 13 | 03:BF8B | Spit after the allocation attempt |
| 4D | 03:E761 | Shared projectile setup for bait, wheels and submerged role |

The player consumes action requests on the next visit. Capture posts $96 for
the held pose. Damage posts $8E. The lethal path leaves before the common
damage cue. A bounded run from the supplied stage 08 entrance with two missed
ambushes reached capture at visit 1135. The three damaging bites followed
170, 234 and 298 visits later. The observed command sequence was $70, $0D,
$0D, $0D. The original managed sequence ended in three $22 commands.
`test_x2_held_actions.py` and `X2CapturePoseTests` separate the hold, recoil,
restored pose, surviving hits and lethal branch. These checks record command
IDs with audio output disabled.

Outstanding checks include measured task latency, exact wave rendering, live contact and allocation order, audible mixing and rematch return. See the [controller review](../X2-WheelGator.md) and [encounter notes](../../encounters/X2-WheelGator.md).
