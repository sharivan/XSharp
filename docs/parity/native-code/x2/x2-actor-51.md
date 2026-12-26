# X2 — Crystal Block $51, four moving solids and stage $06 terrain changes

The X2 object inventory names decimal 81 Crystal Block. The four type 3 events in stage $06 match four original_object placements in the level package. This is a player-X trigger followed by a 48-update shake and an event-specific sequence, distinct from Ice Block $40 and its type 2 initializer $11. Player X must strictly exceed the table threshold while the block is inside the camera window. The normal pass snapshots both coordinates and applies the supported player's integer displacement after the action, including shake and clamps. Route 0 moves left, drops, then retires. Route 1 drops, moves right and writes a terminal terrain patch. Route 2 moves left through three extra terrain changes before dropping and patching. Route 3 moves left and patches. The local scalar cycles from $0500 to $05F0 after first reaching $05F0. Three routes use Cx4 angle $0127. Route 1 uses $01D9. Left clamps on equality or overshoot, while right and downward motion require strict overshoot. The controller issues up to nine independent type 1 allocations per burst with no owner link. The project inventory marks the motion and contact implementation pending.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 actor direct page | +$00 | 1 | Occupancy. The marker copy increments a free slot and normal dispatch visits occupied slots. Common release clears it with +$01. | `00:DD8B`, `80:D1C9`, `00:DB5E` |
| Type 3 actor direct page | +$01 | 1 | Lifecycle byte offset 0, 2, 4 or 6. Common setup installs 2. Values 4 and 6 differ in whether they leave the event latched. | `05:91BF`, `05:91CC`, `05:9230`, `05:9318` |
| Type 3 actor direct page | +$02 | 1 | Action offset into seven near words. Zero waits. The route reader supplies 2 left, 4 right, 6 drop, 8 finish with patch, $0A finish directly or $0C shake. | `05:9208`, `05:936E` |
| Type 3 actor direct page | +$03 | 1 | Action-local latch. Boolean 0/1 for shake and horizontal motion, even substep 0/2/4 for falling. Every route read clears this byte. | `05:924F`, `05:9290`, `05:92C9`, `05:92D6`, `05:92F3`, `05:9325`, `05:9370` |
| Type 3 actor direct page | +$04 | 3 | Fixed-point X, fraction followed by a 16-bit integer at +$05. Horizontal clamps and XOR shake leave the fractional byte untouched. | `00:DD81`, `00:DD88`, `05:926A`, `05:9283`, `05:92A9`, `05:935E` |
| Type 3 actor direct page | +$07 | 3 | Fixed-point Y with integer word at +$08. Native positive VY is upward. No fraction write is made when installing or clamping Y. | `00:DD69`, `00:DD6F`, `05:92ED`, `05:9302` |
| Type 3 actor direct page | +$0A | 1 | Placed ID $51. Doubled as a byte for the program-bank bridge table. | `00:DD75`, `80:D221`, `80:D223` |
| Type 3 actor direct page | +$0B | 1 | Unbounded route parameter. The four matched placements use 0, 1, 2 and 3. A word load is masked before doubled indexing. | `00:DD7B`, `05:91D2`, `05:91E8`, `05:9235`, `05:93E0`, `05:944A` |
| Type 3 actor direct page | +$0C | 2 | Pointer into the WRAM event directory. Phase 6 may clear its first byte. Phase 4 bypasses that operation. | `00:DD92`, `00:DB4F`, `00:DB58`, `05:9361`, `05:9365` |
| Type 3 actor direct page | +$0E | 1 | The wide camera handler writes $81 inside its bounds or zero on failure. The next pass clears bit 7. The resulting low bit can permit a terminal request. | `80:D21F`, `05:931A`, `00:D882`, `05:9216` |
| Type 3 actor direct page | +$11 | 1 | Initial attributes ORed with the route mask. A 16-bit BIT on +$10 sees bit 6 of this byte as V, selecting the horizontal shake-burst offset. | `05:91D7`, `05:91D9`, `05:9343`, `05:9345` |
| Type 3 actor direct page | +$12 | 1 | Queue selector 2 read by the common camera service. | `05:91DD`, `00:D886` |
| Type 3 actor direct page | +$1A | 2 | Signed VX in 1/256 pixel units. Read from the projection output, then zeroed at the beginning of the drop. | `05:93AD`, `05:92DA`, `05:9283` |
| Type 3 actor direct page | +$1C | 2 | Signed upward VY in the same units. Drop initialization clears it before subtracting vertical acceleration each step. | `05:93B2`, `05:92DC`, `05:9302` |
| Type 3 actor direct page | +$1E | 2 | Low and high acceleration bytes. The lateral paths write $2000 or $8000 but call the integrator without acceleration. The drop uses $0040 with $00:D919. | `05:925E`, `05:929D`, `05:92E1`, `05:9302` |
| Type 3 actor direct page | +$20 | 2 | Near pointer to the shared contact descriptor at $06:D7FB. Both solver and overlap publication use the same descriptor. | `05:91E6`, `05:9200`, `05:9204` |
| Type 3 actor direct page | +$22 | 2 | Old integer X used to carry the player on the normal slot pass. | `80:D215`, `08:CD34` |
| Type 3 actor direct page | +$24 | 2 | Old integer Y used to carry the player on the normal slot pass. | `80:D219`, `08:CD40` |
| Type 3 actor direct page | +$2C | 1 | Reset to $80 every active update. The support path sets bit 0. Only that bit gates post-action carry. | `05:91FE`, `08:CCE7`, `05:920D`, `05:920F` |
| Type 3 actor direct page | +$2F | 1 | Cleared on initialization. No route-local consumer identified. | `05:91D0` |
| Type 3 actor direct page | +$33 | 1 | Shake countdown initialized to 48 and immediately decremented. Also cleared on leftward entry and loaded with 1 at the drop clamp. | `05:9255`, `05:92F7`, `05:9309`, `05:932D`, `05:932F` |
| Type 3 actor direct page | +$34 | 1 | Byte cursor relative to $06:D825. The initial write is a word spanning +$34 and +$35. Subsequent command fetches only read and advance the low byte. | `05:91F2`, `05:9369`, `05:937E`, `05:9380` |
| Type 3 actor direct page | +$35 | 2 | Command argument, little-endian integer endpoint for movement. The helper reads both bytes even when the terminal action ignores them. | `05:9375`, `05:937A`, `05:9264`, `05:92A3`, `05:92E7` |
| Type 3 actor direct page | +$37 | 2 | Unsigned scalar in 1/256 pixel units passed to the Cx4 before increment. Resets on horizontal setup and each additional route 2 change. | `05:9259`, `05:9298`, `05:9399`, `05:9391`, `05:946D`, `05:946F` |
| Type 3 actor direct page | +$39 | 1 | Byte offset into the route 2 threshold words. Advance by two on each threshold crossing. Double the old offset for the burst pair. | `05:91DF`, `05:9452`, `05:945E`, `05:9460`, `05:9472` |
| ROM bank $29 | $EA5C | 7 | Stage 6 event 42. Type 3, ID $51, parameter 0, origin (1792,1263). Packed Y occupies offsets 1..2, ID 3, parameter 4 and X 5..6. X bit 15 closes the group. | `00:DD4A`, `00:DD69`, `00:DD75`, `00:DD7B`, `00:DD86` |
| ROM bank $29 | $EBAF | 7 | Stage 6 event 88. Type 3, ID $51, parameter 1, origin (3232,815). Packed Y occupies offsets 1..2, ID 3, parameter 4 and X 5..6. X bit 15 closes the group. | `00:DD4A`, `00:DD69`, `00:DD75`, `00:DD7B`, `00:DD86` |
| ROM bank $29 | $EC71 | 7 | Stage 6 event 113. Type 3, ID $51, parameter 2, origin (4704,895). Packed Y occupies offsets 1..2, ID 3, parameter 4 and X 5..6. X bit 15 closes the group. | `00:DD4A`, `00:DD69`, `00:DD75`, `00:DD7B`, `00:DD86` |
| ROM bank $29 | $EC9F | 7 | Stage 6 event 119. Type 3, ID $51, parameter 3, origin (4960,751). Packed Y occupies offsets 1..2, ID 3, parameter 4 and X 5..6. X bit 15 closes the group. | `00:DD4A`, `00:DD69`, `00:DD75`, `00:DD7B`, `00:DD86` |
| ROM bank $06 | $D7FB | 4 | Contact descriptor prefix. Signed X and Y offsets 0 and -9, then X and Y extents 32 and 40. The pointer is shared by all four parameters. | `05:91E3`, `05:91E6`, `05:9200`, `05:9204` |
| ROM bank $06 | $D805 | 8 | Four unsigned player-X thresholds, 1712, 3222, 4624 and 4880. Earliest integer triggers are 1713, 3223, 4625 and 4881. | `05:923C`, `05:923F`, `05:9244` |
| ROM bank $06 | $D80D | 4 | One attribute OR mask per route. Only route 1 contributes bit 6. Other masks do not force any existing bit to zero. | `05:91D4`, `05:91D7` |
| ROM bank $06 | $D811 | 12 | Three X,Y word pairs for route 2 intermediate bursts, (4560,976), (4472,944) and (4416,1056). | `05:9476`, `05:947C` |
| ROM bank $06 | $D81D | 8 | Word thresholds 4640, 4528, 4480 and 0. The zero follows the three positive checks. Ordinary movement reaches the 4352 endpoint before zero. | `05:9454`, `05:9457`, `05:945B` |
| ROM bank $06 | $D825 | 8 | Four relative offsets $08, $12, $1C and $26 from the same base. These are byte displacements rather than bank-local address words. | `05:91EF`, `05:936B` |
| ROM bank $06 | $D82D | 10 | Route 0 through the final opcode. Shake, left to X=1600, drop to Y=1648, finish via $0A. Patch 8 and a burst at (1576,1304) accompany the left clamp. The two speculative argument reads after the last opcode are outside this logical extent. | `05:936B`, `05:9372`, `05:9377`, `05:9380` |
| ROM bank $06 | $D837 | 10 | Route 1 through the final opcode. Shake, drop to Y=880, right to X=3872, finish via 8. Start and finish selectors are 5 and 7. The two speculative argument reads after the last opcode are outside this logical extent. | `05:936B`, `05:9372`, `05:9377`, `05:9380` |
| ROM bank $06 | $D841 | 10 | Route 2 through the final opcode. Shake, left to X=4352, drop to Y=1104, finish via 8. Three intermediate X checks precede the clamp. The two speculative argument reads after the last opcode are outside this logical extent. | `05:936B`, `05:9372`, `05:9377`, `05:9380` |
| ROM bank $06 | $D84B | 7 | Route 3 through the final opcode. Shake, left to X=4896, finish via 8. There is no drop command. The two speculative argument reads after the last opcode are outside this logical extent. | `05:936B`, `05:9372`, `05:9377`, `05:9380` |
| ROM bank $04 | $DE30 | 2 | Stage 6 relative patch-table base $0040. The shared lookup adds this to twice the selector before reading another word under $04:DE24. | `2A:A82F`, `2A:A833` |
| ROM bank $04 | $DE6C | 16 | Eight near pointers for patches 4 through 11. Patches 4..7 use four 16-pixel columns at X offsets -32,-16,0,16. Patches 8..11 use fixed map coordinates. | `2A:A833`, `2A:A896`, `2A:A89F` |
| Patch data under DB $04 | +$01 + 7*i | 7 | After the header, each run has a direction/count byte, signed X and Y word offsets, then a word displacement from the patch base. Zero low seven bits terminate. Each cell advances X or Y by 16. | `2A:A875`, `2A:A87A`, `2A:A893`, `2A:A89C`, `2A:A8A5`, `2A:A8D6` |
| Low WRAM mirror | $0000 | 4 | Two absolute X,Y scratch words for bursts. Distinct from the actor's +$00..03 direct-page header. | `05:933D`, `05:934D`, `05:942A`, `05:9430` |
| Low WRAM mirror | $002C | 4 | X,Y map-patch base words. The absolute entry clears both while the relative entry keeps them. D is zero during the actual additions. | `05:93D6`, `05:93DB`, `2A:A803`, `2A:A896`, `2A:A89F` |
| Low WRAM mirror | $09DD | 2 | Player integer X, read for the strict trigger and updated on supported movement. | `05:923F`, `08:CD3A` |
| Low WRAM mirror | $09E0 | 2 | Player integer Y, increased by the block's integer Y displacement on support. | `08:CD46` |
| Low WRAM mirror | $09FE | 1 | Candidate damage $7F when both horizontal contact bits are present. The damage helper may further adjust it. | `05:93C3`, `05:93C6` |
| Low WRAM mirror | $0A03 | 2 | Two distinct player contact bytes. The moving path ORs them and tests low bits 0 and 1 together. This is independent of actor +$2C bit 0. | `05:93B5`, `05:93B8`, `05:93BD` |
| Cx4 register window | $7F80 | 3 | Angle field. Word writes $0127 or $01D9 after clearing byte 2. | `05:9277`, `05:927D`, `05:92B3`, `05:92B9` |
| Cx4 register window | $7F83 | 3 | Magnitude. Clear byte 2 before writing the scalar word. | `05:9396`, `05:939B` |
| Cx4 register window | $7F86 | 2 | Low output word assigned to VX. | `05:93AA`, `05:93AD` |
| Cx4 register window | $7F89 | 2 | Low output word assigned to VY. | `05:93AF`, `05:93B2` |
| Type 1 effect slot, $1818 + $20*i | +$00 | 1 | Activate each success independently. The allocation loop does not roll back earlier successes. | `05:940D`, `05:940B` |
| Type 1 effect slot, $1818 + $20*i | +$05 | 2 | Integer burst X. No owner pointer is installed. | `05:942D` |
| Type 1 effect slot, $1818 + $20*i | +$08 | 2 | Integer burst Y. All members of one burst share the same origin. | `05:9433` |
| Type 1 effect slot, $1818 + $20*i | +$0A | 1 | Independent effect ID $37. It uses the type 1 bank-local word table. | `05:9412`, `00:D018`, `01:F078` |
| Type 1 effect slot, $1818 + $20*i | +$0B | 1 | Initially $85..$88. Low seven bits select the record, bit 7 enables launch randomization. Replaced with zero or $20 according to slot parity. | `05:9420`, `01:F085`, `01:F0BC`, `01:F0E8` |
| Type 1 effect slot, $1818 + $20*i | +$0C | 2 | Optional one-shot floor Y, not set by this constructor. The child reads it before movement. | `01:F0F3`, `01:F0FD` |
| Type 1 effect slot, $1818 + $20*i | +$10 | 1 | Update counter reset on effect initialization. Its parity and the physical slot parity control alternating camera-service calls. | `01:F0B8`, `01:F10A`, `01:F129` |
| Type 1 effect slot, $1818 + $20*i | +$11 | 1 | Seeded with $30 by the block. | `05:9425` |
| Type 1 effect slot, $1818 + $20*i | +$1A | 2 | Signed randomized VX in subpixels per update. | `01:F0D0`, `01:F11F` |
| Type 1 effect slot, $1818 + $20*i | +$1C | 2 | Upward velocity in the same units. The effect can optionally reflect from a supplied floor. | `01:F0DD`, `01:F106`, `01:F11F` |
| Type 1 effect slot, $1818 + $20*i | +$1E | 2 | Vertical acceleration 48, horizontal zero. | `01:F0C3`, `01:F11F` |
| ROM bank $06 | $EE38 | 16 | Eight possible initial VX words in 1/256 pixel units, -512,-256,128,384,-640,-384,256,512. | `01:F0C9`, `01:F0CD` |
| ROM bank $06 | $EE48 | 16 | Eight possible upward speeds, 768,1024,1408,640,896,1152,1280,512. The RNG advances separately for each component. | `01:F0D2`, `01:F0DA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC30` | `EF FD` | `80` | `80:FDEF` | `80:D225` | Type 3 ID $51 selects this bank-local bridge. Bank $00 maps the same bytes. |
| `80:FDF0` | `BF 91 05` | encoded | `05:91BF` | `80:FDEF` | Enter bank $05 with M8/X8 and the slot as D. The gameplay tables remain in DB $06. |
| `05:91C4` | `CC 91` | `05` | `05:91CC` | `05:91C1` | Program-bank $05 word at byte offset $00. Initialize and enter active logic immediately. |
| `05:91C6` | `FC 91` | `05` | `05:91FC` | `05:91C1` | Program-bank $05 word at byte offset $02. Active collision and movement. |
| `05:91C8` | `61 93` | `05` | `05:9361` | `05:91C1` | Program-bank $05 word at byte offset $04. Finish while retaining the marker latch. |
| `05:91CA` | `65 93` | `05` | `05:9365` | `05:91C1` | Program-bank $05 word at byte offset $06. Release the marker before clearing the slot. |
| `05:91CD` | `22 DA 00` | encoded | `00:DA22` | `05:91CC` | Common setup selects phase 2, assigns metadata from $06:A3ED for ID $51 and zeros the motion words. It returns M8/X8. |
| `05:91F9` | `90 C6 08` | encoded | `08:C690` | `05:91F8` | Initialize selector zero. Status and DB are preserved, then execution falls through. |
| `05:91E4` | `FB D7` | `06` | `06:D7FB` | `05:91E3` | Immediate near pointer installed in +$20, interpreted under DB $06 by the overlap helper. |
| `05:9201` | `7F CC 08` | encoded | `08:CC7F` | `05:9200` | Resolve eligible player overlap. The high bit prevents one damage path in the vertical solver. |
| `05:9205` | `51 D6 08` | encoded | `08:D651` | `05:9204` | Test overlap again and publish contact and side in bits 7 and 6 of $0A04. |
| `05:921A` | `28 92` | `05` | `05:9228` | `05:920A` | Program-bank $05 word at byte offset $00. Wait for strict X crossing. |
| `05:921C` | `4F 92` | `05` | `05:924F` | `05:920A` | Program-bank $05 word at byte offset $02. Move toward smaller X. |
| `05:921E` | `90 92` | `05` | `05:9290` | `05:920A` | Program-bank $05 word at byte offset $04. Move toward larger X. |
| `05:9220` | `C9 92` | `05` | `05:92C9` | `05:920A` | Program-bank $05 word at byte offset $06. Accelerate down, clamp and hold. |
| `05:9222` | `11 93` | `05` | `05:9311` | `05:920A` | Program-bank $05 word at byte offset $08. Apply selector 6 or 7 and finish. |
| `05:9224` | `16 93` | `05` | `05:9316` | `05:920A` | Program-bank $05 word at byte offset $0A. Finish without a final patch. |
| `05:9226` | `25 93` | `05` | `05:9325` | `05:920A` | Program-bank $05 word at byte offset $0C. Shake before movement. |
| `05:9213` | `2E CD 08` | encoded | `08:CD2E` | `05:9212` | Apply the integer displacement since the slot snapshot on both axes. |
| `05:9217` | `34 D8 00` | encoded | `00:D834` | `05:9216` | Tail into the wider camera handler. A phase written by the action is dispatched on a later pass. |
| `05:9229` | `13 D8 00` | encoded | `00:D813` | `05:9228` | Camera-relative X must be in [-64,320) and Y in [-64,288). Carry means outside. |
| `05:9249` | `D2 93` | `05` | `05:93D2` | `05:9248` | Apply relative map patch 4, or 5 for parameter 1. |
| `05:924C` | `69 93` | `05` | `05:9369` | `05:924B` | Consume the first command. All four streams start at action $0C. |
| `05:926F` | `EC 93` | `05` | `05:93EC` | `05:926E` | Only parameter 0 issues the fixed patch and allocation burst here. |
| `05:9272` | `CB 93` | `05` | `05:93CB` | `05:9271` | Request the first axis effect with count 30. |
| `05:9275` | `69 93` | `05` | `05:9369` | `05:9274` | Advance the byte cursor to the next action. |
| `05:9281` | `96 93` | `05` | `05:9396` | `05:9280` | Convert angle and magnitude into velocity words. Returns A16. |
| `05:9284` | `AF D9 00` | encoded | `00:D9AF` | `05:9283` | Add VX to X and subtract VY from Y in 24-bit fixed point. The helper restores M16. |
| `05:9288` | `83 93` | `05` | `05:9383` | `05:9287` | Advance the scalar. Returns M8. |
| `05:928B` | `4A 94` | `05` | `05:944A` | `05:928A` | Only parameter 2 can patch another section and restart the scalar ramp. |
| `05:928E` | `B5 93` | `05` | `05:93B5` | `05:928D` | Evaluate the combined player contact bits, then return to the action caller. |
| `05:92AE` | `CB 93` | `05` | `05:93CB` | `05:92AD` | Request count 30 on the first axis. |
| `05:92B1` | `69 93` | `05` | `05:9369` | `05:92B0` | Advance to action 8. |
| `05:92BD` | `96 93` | `05` | `05:9396` | `05:92BC` | Return projected VX and VY in +$1A and +$1C. A remains wide. |
| `05:92C0` | `AF D9 00` | encoded | `00:D9AF` | `05:92BF` | Apply the projected velocities before updating the scalar. |
| `05:92C4` | `83 93` | `05` | `05:9383` | `05:92C3` | The common increment narrows A on return. |
| `05:92C7` | `B5 93` | `05` | `05:93B5` | `05:92C6` | Run the same damage predicate used on the other moving paths. |
| `05:92CE` | `D4 92` | `05` | `05:92D4` | `05:92CB` | Program-bank $05 word at byte offset $00. Clear velocities and enter the drop immediately. |
| `05:92D0` | `E5 92` | `05` | `05:92E5` | `05:92CB` | Program-bank $05 word at byte offset $02. Compare Y before integrating gravity. |
| `05:92D2` | `09 93` | `05` | `05:9309` | `05:92CB` | Program-bank $05 word at byte offset $04. One-update hold before the next command. |
| `05:92FC` | `A9 DF 08` | encoded | `08:DFA9` | `05:92FB` | Request 30 on the second axis through the status-preserving helper. |
| `05:9303` | `19 D9 00` | encoded | `00:D919` | `05:9302` | Subtract 64 from upward velocity and integrate. The first drop step adds 64 subpixels to Y. |
| `05:9307` | `B5 93` | `05` | `05:93B5` | `05:9306` | Use the common bilateral contact check. |
| `05:930E` | `69 93` | `05` | `05:9369` | `05:930D` | Fetch the next command without running it yet. |
| `05:9314` | `D2 93` | `05` | `05:93D2` | `05:9313` | Apply the block-relative terminal patch. Parameter 1 changes the selector to 7. |
| `05:9321` | `1E 85 00` | encoded | `00:851E` | `05:9320` | Forward request $22. The shared service is outside this actor review. |
| `05:9334` | `69 93` | `05` | `05:9369` | `05:9333` | Consume the next command first, which clears the substep. |
| `05:9353` | `04 94` | `05` | `05:9404` | `05:9352` | Enter the common allocation loop in M8/X16. |
| `05:9362` | `5C DB 00` | encoded | `00:DB5C` | `05:9361` | Clear slot bookkeeping directly without clearing the marker byte in WRAM. |
| `05:9366` | `4B DB 00` | encoded | `00:DB4B` | `05:9365` | Clear the linked event latch when present, then clear the slot bookkeeping. |
| `05:93A5` | `83 26 7E` | encoded | `7E:2683` | `05:93A4` | Enter relocated WRAM code. The ROM source for this entry is $00:CCF5. |
| `05:93C7` | `E4 DB 08` | encoded | `08:DBE4` | `05:93C6` | Call player damage processing. That service can adjust the amount before updating health. |
| `05:93CE` | `87 DF 08` | encoded | `08:DF87` | `05:93CD` | Pass 30. The helper writes $1E89 and sets bit 0 of $1E88. |
| `05:93E8` | `11 A8 2A` | encoded | `2A:A811` | `05:93E7` | Call the entry that retains the two supplied coordinate words. |
| `05:93F3` | `00 A8 2A` | encoded | `2A:A800` | `05:93F2` | Use patch 8 with both coordinate bases cleared. |
| `05:9408` | `97 DA 00` | encoded | `00:DA97` | `05:9407` | Scan 40 slots at $1818 through $1CF8. Return M8/X16, Z set on success. Y is preserved. |
| `05:9416` | `42 CB 08` | encoded | `08:CB42` | `05:9415` | Advance the random state once per successful effect. The service preserves both index registers. |
| `05:9440` | `1E 85 00` | encoded | `00:851E` | `05:943F` | Issue request $2C irrespective of the number allocated. |
| `05:9446` | `87 DF 08` | encoded | `08:DF87` | `05:9445` | Request the first axis with count 30. |
| `05:9469` | `00 A8 2A` | encoded | `2A:A800` | `05:9468` | Apply with a zero coordinate base. Save and restore the old X around the call. |
| `05:9483` | `04 94` | `05` | `05:9404` | `05:9482` | Jump to the common effect burst with M8/X16. |
| `2A:A84C` | `EB A8` | `2A` | `2A:A8EB` | `2A:A84B` | A zero header skips patch processing and restores the saved registers. |
| `2A:A8B4` | `28 CC 08` | encoded | `08:CC28` | `2A:A8B3` | Resolve the first group's coordinate address as an offset. |
| `2A:A8C9` | `EF A8` | `2A` | `2A:A8EF` | `2A:A8C8` | Hand the changed cell to the shared update routine. |
| `2A:A8E6` | `5A A9` | `2A` | `2A:A95A` | `2A:A8E5` | Service the accumulated changes when needed. |
| `2A:A8E9` | `67 A8` | `2A` | `2A:A867` | `2A:A8E8` | Process the next seven-byte run. |
| `04:DE6C` | `39 E6` | `04` | `04:E639` | `2A:A833` | Stage 6 selector $04. Relative start patch for parameters 0, 2 and 3. Four vertical runs of lengths 6, 6, 5, 5 at Y minus 32. |
| `04:DE6E` | `83 E6` | `04` | `04:E683` | `2A:A833` | Stage 6 selector $05. Relative start patch for parameter 1. Lengths 5, 5, 6, 6 at Y minus 32. |
| `04:DE70` | `AD E6` | `04` | `04:E6AD` | `2A:A833` | Stage 6 selector $06. Relative finish for parameters 2 and 3. Lengths 6, 6, 5, 5 at Y minus 48. |
| `04:DE72` | `F7 E6` | `04` | `04:E6F7` | `2A:A833` | Stage 6 selector $07. Relative finish for parameter 1. Lengths 5, 5, 6, 6 at Y minus 48. |
| `04:DE74` | `41 E7` | `04` | `04:E741` | `2A:A833` | Stage 6 selector $08. Fixed route 0 change at (1568,1280), three vertical cells. |
| `04:DE76` | `50 E7` | `04` | `04:E750` | `2A:A833` | Stage 6 selector $09. First route 2 change at (4544,960), horizontal lengths 4, 4, 2. |
| `04:DE78` | `7B E7` | `04` | `04:E77B` | `2A:A833` | Stage 6 selector $0A. Second route 2 change at (4480,928) then (4448,944) and (4448,960), lengths 1, 3, 3. |
| `04:DE7A` | `98 E7` | `04` | `04:E798` | `2A:A833` | Stage 6 selector $0B. Third route 2 change at (4384,1040), horizontal lengths 4, 4, 2. |
| `29:D3DD` | `20 E9` | `29` | `29:E920` | `00:DBA1` | Stage $06 grouped event stream. The next pointer is $29:ECD6. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | Pool dispatch uses twice the type. The result has M8/X16, Z set on success. |
| `00:DA7B` | `E5 DA` | `00` | `00:DAE5` | `00:DA72` | Program-bank word for the 15-slot pool. Slot bases run from $0D18 to $1098 by $40. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Ordinary dispatch snapshots both coordinates before clearing bit 7 of the prior admission flag. |
| `00:F6C1` | `EA F7` | `00` | `00:F7EA` | `00:D01C` | Effect ID $37 selects the $00:F7EA bridge. |
| `00:F7EB` | `68 F0 01` | encoded | `01:F068` | `00:F7EA` | Enter shared effect logic with the new slot as D. |
| `01:F06D` | `F1 F0` | `01` | `01:F0F1` | `01:F06C` | Subsequent dispatches use independent motion. No parent address is followed. |
| `01:F07D` | `34 ED` | `06` | `06:ED34` | `01:F07C` | Immediate bank $06 near pointer for four-byte type 1 ID $37 records. The relevant entries begin at $06:ED48. |
| `01:F0C6` | `42 CB 08` | encoded | `08:CB42` | `01:F0C5` | Draw a fresh random value in word mode. |
| `01:F0D3` | `42 CB 08` | encoded | `08:CB42` | `01:F0D2` | Draw again, separately from the earlier selector and VX calls. |
| `01:F0EE` | `90 C6 08` | encoded | `08:C690` | `01:F0ED` | Initialize the effect sequence using record byte 2 and return to the bridge. |
| `01:F10D` | `13 D8 00` | encoded | `00:D813` | `01:F10C` | Use the same narrow window as the block's waiting action. |
| `01:F11C` | `5C DB 00` | encoded | `00:DB5C` | `01:F11B` | Retire without releasing a stage marker. |
| `01:F120` | `19 D9 00` | encoded | `00:D919` | `01:F11F` | Decrease upward speed by 48 and integrate. |
| `01:F124` | `73 C6 08` | encoded | `08:C673` | `01:F123` | Advance the local sequence. |
| `01:F135` | `59 D8 00` | encoded | `00:D859` | `01:F134` | Tail into the narrower admission test. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | With $1F27 clear, process occupied actor slots. This is the $80 mirror of $00:CEEE. |
| `00:CF3A` | `08 D0` | `00` | `00:D008` | `00:CF39` | With $1F29 clear, walk the type 1 pool after the ordinary actor pass. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D211

Save both integer coordinates on ordinary dispatch. The restricted entry starts at $D21B.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20          ; X is byte-sized from the slot pass. Widen A for both snapshots.
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save old integer X at +$22.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save old integer Y at +$24.
80:D21B  16   8   SEP #$20          ; Restore byte A before the indexed dispatch.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the prior bit 7 in +$0E.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A             ; Double the actor ID as a byte. $51 selects offset $A2.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Program-bank table at $FB8E. The extractor uses the $80 LoROM mirror for this lookup.
```

### 80:FDEF

Long-call veneer in the program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:FDEF   8   8   JSL $0591BF       ; Enter bank $05 with M8/X8 and the slot as D. The gameplay tables remain in DB $06.
80:FDF3   8   8   RTS               ; After RTL, return to the original slot pass by RTS. The release path may leave X16.
```

### 05:91BF

Select a lifecycle routine.

```asm
; Source    M   X   Instruction       Interpretation
05:91BF   8   8   LDX $01           ; Byte index from +$01. The table uses byte offsets, not ordinal indices.
05:91C1   8   8   JMP ($91C4,X)     ; Tail dispatch into one of four program-bank routines.
```

### 05:91CC

Configure the solid descriptor and the route byte offset.

```asm
; Source    M   X   Instruction       Interpretation
05:91CC   8   8   JSL $00DA22       ; Common setup selects phase 2, assigns metadata from $06:A3ED for ID $51 and zeros the motion words. It returns M8/X8.
05:91D0   8   8   STZ $2F           ; Clear the actor byte at +$2F.
05:91D2   8   8   LDX $0B
05:91D4   8   8   LDA $D80D,X       ; Read byte 0, $40, 0 or 0 by parameter. Only parameter 1 adds bit 6.
05:91D7   8   8   ORA $11
05:91D9   8   8   STA $11           ; Preserve attributes other than the optional OR mask.
05:91DB   8   8   LDA #$02
05:91DD   8   8   STA $12           ; Write the constant 2 to +$12.
05:91DF   8   8   STZ $39           ; Begin the intermediate threshold list at offset zero.
05:91E1   8   8   REP #$20
05:91E3  16   8   LDA #$D7FB        ; Select the solid descriptor at DB:$D7FB. The first four bytes encode offsets (0,-9) and extents (32,40).
05:91E6  16   8   STA $20           ; Store its word pointer. The caller keeps DB $06.
05:91E8  16   8   LDA $0B
05:91EA  16   8   AND #$00FF        ; Ignore +$0C when doubling the event parameter under M16.
05:91ED  16   8   ASL A
05:91EE  16   8   TAX
05:91EF  16   8   LDA $D825,X       ; Read one of four relative byte offsets in $06:D825.
05:91F2  16   8   STA $34           ; This word write also initializes the low byte at +$35. Later +$34 is read as one byte.
05:91F4  16   8   SEP #$20
05:91F6   8   8   LDA #$00
05:91F8   8   8   JSL $08C690       ; Initialize selector zero. Status and DB are preserved, then execution falls through.
```

### 05:91FC

Solve support and publish contact before executing the action.

```asm
; Source    M   X   Instruction       Interpretation
05:91FC   8   8   LDA #$80
05:91FE   8   8   STA $2C           ; Replace the contact byte with $80. Bit 0 will be set on support.
05:9200   8   8   JSL $08CC7F       ; Resolve eligible player overlap. The high bit prevents one damage path in the vertical solver.
05:9204   8   8   JSL $08D651       ; Test overlap again and publish contact and side in bits 7 and 6 of $0A04.
05:9208   8   8   LDX $02           ; Reload the even action offset after both status-preserving helpers.
05:920A   8   8   JSR ($921A,X)     ; Call through the bank $05 table. Every local route returns to the same support-bit test.
```

### 05:920D

Carry the rider after the selected action, then run camera handling.

```asm
; Source    M   X   Instruction       Interpretation
05:920D   8   8   LDA $2C
05:920F   8   8   LSR A             ; Shift the support flag into carry.
05:9210   8   8   BCC $05:9216      ; An unsupported player skips both coordinate adjustments.
05:9212   8   8   JSL $08CD2E       ; Apply the integer displacement since the slot snapshot on both axes.
05:9216   8   8   JML $00D834       ; Tail into the wider camera handler. A phase written by the action is dispatched on a later pass.
```

### 05:9228

Wait inside the camera window.

```asm
; Source    M   X   Instruction       Interpretation
05:9228   8   8   JSL $00D813       ; Camera-relative X must be in [-64,320) and Y in [-64,288). Carry means outside.
05:922C   8   8   BCC $05:9233      ; An inside point continues to the threshold test.
05:922E   8   8   LDA #$06
05:9230   8   8   STA $01           ; Outside selects phase 6, with marker release on the next lifecycle dispatch.
05:9232   8   8   RTS
```

### 05:9233

Require player X to be strictly beyond the chosen threshold.

```asm
; Source    M   X   Instruction       Interpretation
05:9233   8   8   REP #$20
05:9235  16   8   LDA $0B
05:9237  16   8   AND #$00FF        ; Zero-extend parameter 0 through 3 before doubling it.
05:923A  16   8   ASL A
05:923B  16   8   TAX
05:923C  16   8   LDA $D805,X       ; Word thresholds are 1712, 3222, 4624 and 4880 pixels in parameter order.
05:923F  16   8   CMP $09DD         ; Compare threshold minus player X as unsigned words.
05:9242  16   8   SEP #$20
05:9244   8   8   BCS $05:924E      ; Wait on equality as well as smaller player X.
05:9246   8   8   LDA #$04
05:9248   8   8   JSR $93D2         ; Apply relative map patch 4, or 5 for parameter 1.
05:924B   8   8   JMP $9369         ; Consume the first command. All four streams start at action $0C.
```

### 05:924E

Return while the player has not crossed.

```asm
; Source    M   X   Instruction       Interpretation
05:924E   8   8   RTS               ; Keep the current action and cursor.
```

### 05:924F

Move toward smaller X. Clamp only when the next update sees X at or past the target.

```asm
; Source    M   X   Instruction       Interpretation
05:924F   8   8   LDX $03
05:9251   8   8   BNE $05:9262      ; The first update starts a scalar ramp.
05:9253   8   8   INC $03           ; Latch initialization. This substep is a boolean, unlike action 6.
05:9255   8   8   STZ $33
05:9257   8   8   REP #$20
05:9259  16   8   STZ $37           ; Clear scalar speed before the first Cx4 call.
05:925B  16   8   LDA #$2000
05:925E  16   8   STA $1E           ; Seed the acceleration pair with $2000. This route integrates projected velocities directly.
05:9260  16   8   SEP #$20
05:9262   8   8   REP #$20
05:9264  16   8   LDA $35           ; Compare target X against the current integer coordinate.
05:9266  16   8   CMP $05
05:9268  16   8   BCC $05:9277      ; Move while target is smaller.
05:926A  16   8   STA $05           ; Clamp only the integer word. Leave the X fraction unchanged.
05:926C  16   8   SEP #$20
05:926E   8   8   JSR $93EC         ; Only parameter 0 issues the fixed patch and allocation burst here.
05:9271   8   8   JSR $93CB         ; Request the first axis effect with count 30.
05:9274   8   8   JMP $9369         ; Advance the byte cursor to the next action.
```

### 05:9277

Project the old scalar, integrate once, and prepare the next scalar.

```asm
; Source    M   X   Instruction       Interpretation
05:9277  16   8   STZ $7F82         ; M16 on this branch. Clear the angle high byte and the adjacent first magnitude byte.
05:927A  16   8   LDA #$0127
05:927D  16   8   STA $7F80         ; Write angle $0127.
05:9280  16   8   JSR $9396         ; Convert angle and magnitude into velocity words. Returns A16.
05:9283  16   8   JSL $00D9AF       ; Add VX to X and subtract VY from Y in 24-bit fixed point. The helper restores M16.
05:9287  16   8   JSR $9383         ; Advance the scalar. Returns M8.
```

### 05:928A

After movement, test extra thresholds and bilateral contact.

```asm
; Source    M   X   Instruction       Interpretation
05:928A   8   8   JSR $944A         ; Only parameter 2 can patch another section and restart the scalar ramp.
05:928D   8   8   JMP $93B5         ; Evaluate the combined player contact bits, then return to the action caller.
```

### 05:9290

Parameter 1 moves toward greater X after its drop.

```asm
; Source    M   X   Instruction       Interpretation
05:9290   8   8   LDX $03
05:9292   8   8   BNE $05:92A1      ; Initialize once per horizontal segment.
05:9294   8   8   INC $03
05:9296   8   8   REP #$20
05:9298  16   8   STZ $37           ; Start at zero magnitude.
05:929A  16   8   LDA #$8000
05:929D  16   8   STA $1E           ; Store $8000 in the acceleration pair. The constant-velocity integrator does not read the pair.
05:929F  16   8   SEP #$20
05:92A1   8   8   REP #$20
05:92A3  16   8   LDA $35
05:92A5  16   8   CMP $05           ; Compare the target against current integer X.
05:92A7  16   8   BCS $05:92B3      ; Move even on equality. The clamp needs a strict overshoot.
05:92A9  16   8   STA $05           ; Return integer X to 3872 without clearing the fraction.
05:92AB  16   8   SEP #$20
05:92AD   8   8   JSR $93CB         ; Request count 30 on the first axis.
05:92B0   8   8   JMP $9369         ; Advance to action 8.
```

### 05:92B3

Project the opposing angle and preserve the word accumulator until the increment.

```asm
; Source    M   X   Instruction       Interpretation
05:92B3  16   8   STZ $7F82         ; The taken comparison reaches this point in M16.
05:92B6  16   8   LDA #$01D9
05:92B9  16   8   STA $7F80         ; Use angle $01D9 with the same scalar and projection service.
05:92BC  16   8   JSR $9396         ; Return projected VX and VY in +$1A and +$1C. A remains wide.
05:92BF  16   8   JSL $00D9AF       ; Apply the projected velocities before updating the scalar.
05:92C3  16   8   JSR $9383         ; The common increment narrows A on return.
```

### 05:92C6

Check for opposed contact.

```asm
; Source    M   X   Instruction       Interpretation
05:92C6   8   8   JMP $93B5         ; Run the same damage predicate used on the other moving paths.
```

### 05:92C9

Dispatch the drop substep.

```asm
; Source    M   X   Instruction       Interpretation
05:92C9   8   8   LDX $03           ; Here +$03 is an even byte offset.
05:92CB   8   8   JMP ($92CE,X)     ; Substeps 0, 2 and 4 select setup, acceleration and a one-update hold.
```

### 05:92D4

Begin the vertical segment.

```asm
; Source    M   X   Instruction       Interpretation
05:92D4   8   8   LDA #$02
05:92D6   8   8   STA $03           ; Select substep two for later updates.
05:92D8   8   8   REP #$20
05:92DA  16   8   STZ $1A           ; Zero VX.
05:92DC  16   8   STZ $1C           ; Zero VY. Position fractions survive.
05:92DE  16   8   LDA #$0040
05:92E1  16   8   STA $1E           ; Acceleration bytes become vertical 64 and horizontal zero. Fall through.
05:92E3  16   8   SEP #$20
```

### 05:92E5

Stop at the target only after a strict Y overshoot.

```asm
; Source    M   X   Instruction       Interpretation
05:92E5   8   8   REP #$20
05:92E7  16   8   LDA $35
05:92E9  16   8   CMP $08           ; Compare target Y with current integer Y.
05:92EB  16   8   BCS $05:9300      ; Greater or equal continues the fall.
05:92ED  16   8   STA $08           ; Clamp the integer coordinate, retaining its fraction.
05:92EF  16   8   SEP #$20
05:92F1   8   8   LDA #$04
05:92F3   8   8   STA $03           ; Select the hold substep.
05:92F5   8   8   LDA #$01
05:92F7   8   8   STA $33           ; One subsequent update decrements this to zero.
05:92F9   8   8   LDA #$1E
05:92FB   8   8   JSL $08DFA9       ; Request 30 on the second axis through the status-preserving helper.
05:92FF   8   8   RTS
```

### 05:9300

Accelerate and test player contact during the drop.

```asm
; Source    M   X   Instruction       Interpretation
05:9300  16   8   SEP #$20          ; The comparison supplies M16. Narrow before the call.
05:9302   8   8   JSL $00D919       ; Subtract 64 from upward velocity and integrate. The first drop step adds 64 subpixels to Y.
05:9306   8   8   JMP $93B5         ; Use the common bilateral contact check.
```

### 05:9309

Consume the hold counter.

```asm
; Source    M   X   Instruction       Interpretation
05:9309   8   8   DEC $33           ; The normal one-update hold expires immediately on this dispatch.
05:930B   8   8   BNE $05:9310
05:930D   8   8   JMP $9369         ; Fetch the next command without running it yet.
```

### 05:9310

Return if a larger hold remains.

```asm
; Source    M   X   Instruction       Interpretation
05:9310   8   8   RTS               ; Unused for the observed one-update hold.
```

### 05:9311

Patch the terminal position on action 8.

```asm
; Source    M   X   Instruction       Interpretation
05:9311   8   8   LDA #$06          ; Use 6 as the base selector.
05:9313   8   8   JSR $93D2         ; Apply the block-relative terminal patch. Parameter 1 changes the selector to 7.
```

### 05:9316

Action $0A and the end of action 8 share this exit.

```asm
; Source    M   X   Instruction       Interpretation
05:9316   8   8   LDA #$04
05:9318   8   8   STA $01           ; Select lifecycle phase 4. Slot clearing is deferred to its next dispatch.
05:931A   8   8   LDA $0E
05:931C   8   8   BEQ $05:9324      ; Skip request $22 when no bits remain in the pre-action camera byte.
05:931E   8   8   LDA #$22
05:9320   8   8   JSL $00851E       ; Forward request $22. The shared service is outside this actor review.
05:9324   8   8   RTS
```

### 05:9325

Shake for 48 action updates and emit a burst at the leading edge.

```asm
; Source    M   X   Instruction       Interpretation
05:9325   8   8   LDX $03
05:9327   8   8   BNE $05:932F      ; Initialize the timer only on entry.
05:9329   8   8   INC $03
05:932B   8   8   LDA #$30
05:932D   8   8   STA $33           ; Seed 48. This dispatch already decrements it.
05:932F   8   8   DEC $33           ; Positive odd remainders toggle an integer-X bit. Zero begins the next command.
05:9331   8   8   BNE $05:9355
05:9333   8   8   JSR $9369         ; Consume the next command first, which clears the substep.
05:9336   8   8   REP #$31          ; Use word widths and clear carry for the Y calculation.
05:9338  16  16   LDA $08
05:933A  16  16   ADC #$0024        ; Burst Y equals integer block Y plus 36.
05:933D  16  16   STA $0002         ; Save absolute scratch Y for the allocator.
05:9340  16  16   LDA #$FFE1        ; Default horizontal displacement is -31.
05:9343  16  16   BIT $10           ; Word BIT sees bit 6 of +$11 as V. This is the final ORed attribute.
05:9345  16  16   BVC $05:934A
05:9347  16  16   LDA #$001F        ; Choose +31 when V is set.
05:934A  16  16   CLC
05:934B  16  16   ADC $05
05:934D  16  16   STA $0000         ; Publish absolute burst X.
05:9350  16  16   SEP #$20
05:9352   8  16   JMP $9404         ; Enter the common allocation loop in M8/X16.
```

### 05:9355

Apply the periodic shake.

```asm
; Source    M   X   Instruction       Interpretation
05:9355   8   8   LDA $33
05:9357   8   8   LSR A
05:9358   8   8   BCC $05:9360      ; Even remainders return unchanged.
05:935A   8   8   LDA $05
05:935C   8   8   EOR #$02          ; Toggle bit 1 in the low integer X byte. This is XOR, not an accumulating addition.
05:935E   8   8   STA $05           ; There are 24 toggles over 47 positive remainders. Uninterrupted shake restores the starting X.
05:9360   8   8   RTS
```

### 05:9361

Retire after the route finishes.

```asm
; Source    M   X   Instruction       Interpretation
05:9361   8   8   JML $00DB5C       ; Clear slot bookkeeping directly without clearing the marker byte in WRAM.
```

### 05:9365

Retire after failing the waiting-window check.

```asm
; Source    M   X   Instruction       Interpretation
05:9365   8   8   JML $00DB4B       ; Clear the linked event latch when present, then clear the slot bookkeeping.
```

### 05:9369

Read one command at DB:$D825 plus the current byte offset.

```asm
; Source    M   X   Instruction       Interpretation
05:9369   8   8   LDX $34           ; The cursor is a byte. Even and odd offsets both occur.
05:936B   8   8   LDA $D825,X       ; Fetch the action at offset zero of this command.
05:936E   8   8   STA $02           ; Install the next action.
05:9370   8   8   STZ $03           ; Reset first-update latch or substep.
05:9372   8   8   LDA $D826,X       ; Read the argument low byte even for terminal commands.
05:9375   8   8   STA $35
05:9377   8   8   LDA $D827,X       ; The following byte becomes the high half at +$36.
05:937A   8   8   STA $36
05:937C   8   8   TXA
05:937D   8   8   CLC
05:937E   8   8   ADC #$03          ; Advance by three bytes without a terminator test.
05:9380   8   8   STA $34           ; Terminal actions finish without invoking this helper again.
05:9382   8   8   RTS
```

### 05:9383

Advance the scalar by 1/16 pixel per update and fold back at six pixels.

```asm
; Source    M   X   Instruction       Interpretation
05:9383  16   8   LDA $37
05:9385  16   8   CLC
05:9386  16   8   ADC #$0010        ; Increment by 16 in units of 1/256 pixel.
05:9389  16   8   CMP #$0600
05:938C  16   8   BMI $05:9391      ; For the observed range, keep values below $0600.
05:938E  16   8   LDA #$0500        ; Reaching $0600 resets the scalar to $0500. Subsequent cycles have 16 distinct magnitudes.
05:9391  16   8   STA $37           ; Store for the next projection.
05:9393  16   8   SEP #$20          ; Both moving callers depend on M8 after this return.
05:9395   8   8   RTS
```

### 05:9396

Submit Cx4 command $10 and copy the result as two velocities.

```asm
; Source    M   X   Instruction       Interpretation
05:9396  16   8   STZ $7F85         ; Clear the high magnitude byte and the first byte of the output area using an overlapping word store.
05:9399  16   8   LDA $37
05:939B  16   8   STA $7F83         ; Write the 16-bit scalar at $7F83.
05:939E  16   8   SEP #$20
05:93A0   8   8   LDA #$02          ; A supplies mode 2.
05:93A2   8   8   LDY #$10          ; Y supplies command $10.
05:93A4   8   8   JSL $7E2683       ; Enter relocated WRAM code. The ROM source for this entry is $00:CCF5.
05:93A8   8   8   REP #$20
05:93AA  16   8   LDA $7F86         ; Read a word at $7F86, then skip one byte for the next component.
05:93AD  16   8   STA $1A           ; Assign horizontal velocity.
05:93AF  16   8   LDA $7F89
05:93B2  16   8   STA $1C           ; Assign upward velocity. Return M16/X8.
05:93B4  16   8   RTS
```

### 05:93B5

Request damage on opposed contact flags in the moving branches.

```asm
; Source    M   X   Instruction       Interpretation
05:93B5   8   8   LDA $0A03
05:93B8   8   8   ORA $0A04         ; Combine player contact bytes. Either one may supply each bit.
05:93BB   8   8   AND #$03
05:93BD   8   8   CMP #$03          ; Require both low bits, irrespective of the six higher bits.
05:93BF   8   8   BNE $05:93CA
05:93C1   8   8   LDA #$7F
05:93C3   8   8   STA $09FE         ; Write the candidate damage byte $7F.
05:93C6   8   8   JSL $08DBE4       ; Call player damage processing. That service can adjust the amount before updating health.
05:93CA   8   8   RTS
```

### 05:93CB

Request the first-axis effect.

```asm
; Source    M   X   Instruction       Interpretation
05:93CB   8   8   LDA #$1E
05:93CD   8   8   JSL $08DF87       ; Pass 30. The helper writes $1E89 and sets bit 0 of $1E88.
05:93D1   8   8   RTS
```

### 05:93D2

Build block-relative map coordinates for selectors 4 through 7.

```asm
; Source    M   X   Instruction       Interpretation
05:93D2   8   8   REP #$10          ; Only widen X and Y so A still carries the selector.
05:93D4   8  16   LDX $05
05:93D6   8  16   STX $002C         ; Copy integer X to absolute scratch at $002C, distinct from the contact byte under D.
05:93D9   8  16   LDX $08
05:93DB   8  16   STX $002E         ; Copy integer Y to absolute $002E.
05:93DE   8  16   SEP #$10
05:93E0   8   8   LDX $0B
05:93E2   8   8   CPX #$01          ; Check the event parameter after restoring byte indexes.
05:93E4   8   8   BNE $05:93E7
05:93E6   8   8   INC A             ; Only parameter 1 increments the selector.
05:93E7   8   8   JSL $2AA811       ; Call the entry that retains the two supplied coordinate words.
05:93EB   8   8   RTS
```

### 05:93EC

Parameter 0 changes a fixed area at its first horizontal endpoint.

```asm
; Source    M   X   Instruction       Interpretation
05:93EC   8   8   LDA $0B
05:93EE   8   8   BNE $05:93EB      ; Other parameters return through the preceding RTS.
05:93F0   8   8   LDA #$08
05:93F2   8   8   JSL $2AA800       ; Use patch 8 with both coordinate bases cleared.
05:93F6   8   8   REP #$10
05:93F8   8  16   LDX #$0628
05:93FB   8  16   STX $0000         ; Set burst X to 1576.
05:93FE   8  16   LDX #$0518
05:9401   8  16   STX $0002         ; Set burst Y to 1304. Continue with word indexes.
```

### 05:9404

Attempt up to nine type 1 effects, keeping all earlier allocations on failure.

```asm
; Source    M   X   Instruction       Interpretation
05:9404   8  16   LDY #$0008        ; Initialize Y to eight. The loop includes zero.
05:9407   8  16   JSL $00DA97       ; Scan 40 slots at $1818 through $1CF8. Return M8/X16, Z set on success. Y is preserved.
05:940B   8  16   BNE $05:943B      ; Stop on the first allocation failure. The post-loop requests still execute.
05:940D   8  16   INC $0000,X       ; Activate the selected free slot.
05:9410   8  16   LDA #$37
05:9412   8  16   STA $000A,X       ; Install type 1 ID $37.
05:9415   8  16   JSL $08CB42       ; Advance the random state once per successful effect. The service preserves both index registers.
05:9419   8  16   AND #$03
05:941B   8  16   CLC
05:941C   8  16   ADC #$05          ; Add five to the low two random bits.
05:941E   8  16   ORA #$80          ; Set bit 7 to request the randomized motion branch in $01:F068.
05:9420   8  16   STA $000B,X       ; The complete parameter range is $85 through $88.
05:9423   8  16   LDA #$30
05:9425   8  16   STA $0011,X       ; Supply $30 as the initial attribute byte.
05:9428   8  16   REP #$20
05:942A  16  16   LDA $0000
05:942D  16  16   STA $0005,X       ; All successes use the same integer X.
05:9430  16  16   LDA $0002
05:9433  16  16   STA $0008,X       ; Likewise Y. Fractions are not written here.
05:9436  16  16   SEP #$20
05:9438   8  16   DEY
05:9439   8  16   BPL $05:9407      ; Continue through the zero iteration, ending with Y=$FFFF on a full batch.
```

### 05:943B

Finish even on a completely full pool.

```asm
; Source    M   X   Instruction       Interpretation
05:943B   8  16   SEP #$10          ; Restore byte indexes after both success and early exhaustion.
05:943D   8   8   LDA #$2C
05:943F   8   8   JSL $00851E       ; Issue request $2C irrespective of the number allocated.
05:9443   8   8   LDA #$1E
05:9445   8   8   JSL $08DF87       ; Request the first axis with count 30.
05:9449   8   8   RTS
```

### 05:944A

Parameter 2 alone checks the ordered intermediate thresholds after movement.

```asm
; Source    M   X   Instruction       Interpretation
05:944A   8   8   LDA $0B
05:944C   8   8   CMP #$02
05:944E   8   8   BNE $05:9449      ; Other route parameters return through $9449.
05:9450   8   8   REP #$20
05:9452  16   8   LDX $39           ; Byte offset 0, 2, 4 or 6 into the threshold words.
05:9454  16   8   LDA $D81D,X       ; Thresholds are 4640, 4528, 4480 and zero.
05:9457  16   8   CMP $05           ; Compare threshold against the updated integer X.
05:9459  16   8   SEP #$20
05:945B   8   8   BCS $05:945E      ; Take the event on X less than or equal to the threshold.
05:945D   8   8   RTS
```

### 05:945E

Apply one fixed map patch, reset speed and select the corresponding burst position.

```asm
; Source    M   X   Instruction       Interpretation
05:945E   8   8   INC $39
05:9460   8   8   INC $39           ; Advance the cursor by two while X retains the old offset.
05:9462   8   8   TXA
05:9463   8   8   LSR A             ; Divide the old byte offset by two.
05:9464   8   8   CLC
05:9465   8   8   ADC #$09          ; Use selectors 9, 10 and 11 at the three positive thresholds.
05:9467   8   8   PHX
05:9468   8   8   JSL $2AA800       ; Apply with a zero coordinate base. Save and restore the old X around the call.
05:946C   8   8   PLX
05:946D   8   8   STZ $37           ; Zero the low scalar byte.
05:946F   8   8   STZ $38           ; Zero its high byte as well. The next projection starts at rest.
05:9471   8   8   TXA
05:9472   8   8   ASL A             ; Double the old word offset to index four-byte coordinate pairs.
05:9473   8   8   TAY
05:9474   8   8   REP #$10
05:9476   8  16   LDX $D811,Y       ; Read one X word under DB $06 with word indexes.
05:9479   8  16   STX $0000
05:947C   8  16   LDX $D813,Y       ; Read the paired Y word.
05:947F   8  16   STX $0002
05:9482   8  16   JMP $9404         ; Jump to the common effect burst with M8/X16.
```

### 2A:A800

Absolute map changes use a zero base.

```asm
; Source    M   X   Instruction       Interpretation
2A:A800   8   8   PHP
2A:A801   8   8   SEP #$30
2A:A803   8   8   STZ $002C         ; Clear four bytes of absolute scratch without changing A.
2A:A806   8   8   STZ $002D
2A:A809   8   8   STZ $002E
2A:A80C   8   8   STZ $002F
2A:A80F   8   8   BRA $2A:A814      ; Join the selector lookup after the alternate entry has saved P.
```

### 2A:A811

Resolve a stage-relative list of bank $04 terrain pointers.

```asm
; Source    M   X   Instruction       Interpretation
2A:A811   8   8   PHP               ; Relative entry keeps the caller's coordinate base. Both paths save status once.
2A:A812   8   8   SEP #$30
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Double the selector and keep its byte offset in Y.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Push and install DB $04.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; D becomes zero so offsets $2C and $2E refer to absolute scratch.
2A:A824   8   8   REP #$31
2A:A826  16  16   LDA $1FAD         ; Read the current stage. Mask it to one byte.
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A             ; Doubling the masked stage clears carry.
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; For stage 6 the word at $04:DE30 contributes relative offset $0040.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; The second lookup reads a near pointer at $04:DE64 plus twice the selector.
2A:A836  16  16   STA $20           ; Save the resulting table base in temporary direct page $20.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA
2A:A844  16  16   LDX #$0000
2A:A847  16  16   LDA ($20)         ; Read the header word through that pointer.
2A:A849  16  16   BNE $2A:A84E
2A:A84B  16  16   JMP $A8EB         ; A zero header skips patch processing and restores the saved registers.
```

### 2A:A84E

Read count, direction, relative origin and data offset from seven-byte map runs.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; All eight checked selectors have header byte 1, keeping the first destination group.
2A:A851  16  16   LDX #$5800
2A:A854  16  16   STX $1FDE
2A:A857  16  16   LDX $09C8
2A:A85A  16  16   STX $1FEA
2A:A85D  16  16   LDX #$7E00
2A:A860  16  16   STX $28           ; Keep the destination adjustment in scratch $28.
2A:A862  16  16   LDY #$0001        ; The run list begins one byte after the header.
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2
2A:A86A  16  16   STZ $1FE0
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6
2A:A873  16  16   LDA ($20),Y
2A:A875  16  16   AND #$007F        ; Mask away bit 7 before determining length and direction.
2A:A878  16  16   BEQ $2A:A8EB      ; Zero low seven bits end the list.
2A:A87A  16  16   LSR A             ; Bit 0 chooses the stepped coordinate. Bits 1 through 6 supply the count.
2A:A87B  16  16   BCC $2A:A886
2A:A87D  16  16   LDX #$0001
2A:A880  16  16   INC $1FE6
2A:A883  16  16   INC $1FE6         ; For a vertical run set index 2, selecting the Y scratch word.
2A:A886  16  16   STX $08
2A:A888  16  16   STA $0A           ; Record the count for the inner loop.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Retain the original direction and high flag.
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C           ; Add the block X or zero.
2A:A898  16  16   STA $00
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E           ; Add the block Y or zero.
2A:A8A1  16  16   STA $02
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; The last word is relative to the start of the patch data, not to this run.
2A:A8AA  16  16   STA $24
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9
2A:A8B3  16  16   JSL $08CC28       ; Resolve the first group's coordinate address as an offset.
2A:A8B7  16  16   BRA $2A:A8BD      ; Join the common writer.
```

### 2A:A8BD

Apply a run and advance its selected coordinate by 16 pixels per word.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BD  16  16   PLY
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28           ; Add the selected destination adjustment.
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)
2A:A8C4  16  16   STA $7E2800,X     ; Write one word to the WRAM level map.
2A:A8C8  16  16   JSR $A8EF         ; Hand the changed cell to the shared update routine.
2A:A8CB  16  16   INC $24
2A:A8CD  16  16   INC $24           ; Advance data pointer by a word.
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6         ; Use index 0 for X or 2 for Y.
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010        ; Step by 16 pixels.
2A:A8D9  16  16   STA $00,X
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE      ; Repeat until the stored count reaches zero.
2A:A8E0  16  16   LDA $1FE0
2A:A8E3  16  16   BEQ $2A:A8E8
2A:A8E5  16  16   JSR $A95A         ; Service the accumulated changes when needed.
2A:A8E8  16  16   JMP $A867         ; Process the next seven-byte run.
```

### 2A:A8EB

Restore the actor context.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore DB $06.
2A:A8EC  16  16   PLD               ; Restore the slot direct page.
2A:A8ED  16  16   PLP               ; Restore caller M8/X8.
```

### 2A:A8EE

Return to the actor.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; Both selector paths restore the original status first.
```

### 00:CE41

Identify the ROM source of the WRAM projection service.

```asm
; Source    M   X   Instruction       Interpretation
00:CE41   8   8   REP #$10
00:CE43   8  16   LDX #$014E        ; Last offset is $014E. A is byte-sized.
00:CE46   8  16   LDA $00CCF2,X     ; Source begins at $00:CCF2.
00:CE4A   8  16   STA $7E2680,X     ; Destination begins at $7E:2680.
00:CE4E   8  16   DEX
00:CE4F   8  16   BPL $00:CE46      ; Copy down through offset zero. Entry $7E:2683 corresponds to source $00:CCF5.
00:CE51   8  16   SEP #$10          ; Restore byte indexes.
00:CE53   8   8   RTL
```

### 00:CCF5

The second relocated entry is a relative branch.

Executed from `7E:2683` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCF5  7E:2683   8   8   BRL $00:CD47      ; Displacement $004F leads to source $00:CD47 or runtime $7E:26D5.
```

### 00:CD47

Submit mode and command through the relocated code. Addresses shown are the ROM source.

Executed from `7E:26D5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD47  7E:26D5   8   8   PHA               ; Preserve mode 2 during the initial poll.
00:CD48  7E:26D6   8   8   LDA $007F5E
00:CD4C  7E:26DA   8   8   AND #$40
00:CD4E  7E:26DC   8   8   BNE $00:CD48      ; Wait for bit 6 of $007F5E to clear.
00:CD50  7E:26DE   8   8   PLA
00:CD51  7E:26DF   8   8   STA $007F4D       ; Write mode 2.
00:CD55  7E:26E3   8   8   LDA #$00
00:CD57  7E:26E5   8   8   STA $007F4E       ; Clear the next register.
00:CD5B  7E:26E9   8   8   LDA $0000C3
00:CD5F  7E:26ED   8   8   AND #$01
00:CD61  7E:26EF   8   8   STA $004200       ; Temporarily forward just bit 0 of the control shadow.
00:CD65  7E:26F3   8   8   TYA
00:CD66  7E:26F4   8   8   STA $007F4F       ; Command comes from Y. Here it is $10.
00:CD6A  7E:26F8   8   8   LDA $007F5E
00:CD6E  7E:26FC   8   8   AND #$40
00:CD70  7E:26FE   8   8   BNE $00:CD6A      ; Poll bit 6 again before reading the output registers in the caller.
00:CD72  7E:2700   8   8   LDA $0000C3
00:CD76  7E:2704   8   8   STA $4200         ; Restore the control shadow through the DB mirror. Widths remain M8/X8.
00:CD79  7E:2707   8   8   RTL
```

### 00:DB94

Select the stage event stream with D zero.

```asm
; Source    M   X   Instruction       Interpretation
00:DB94  16   8   SEP #$30          ; Normalize A and index widths for stage selection.
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Install DB $29.
00:DB9A   8   8   LDA $1FAD
00:DB9D   8   8   ASL A             ; Double byte stage 6 to offset $0C.
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Fetch the stream pointer from $29:D3DD using M16/X8.
00:DBA4  16   8   STA $10           ; Keep the source near pointer at direct page $10.
```

### 00:DD34

Scan the five-byte marker and select the type 3 pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)
00:DD36  16  16   AND #$00FF
00:DD39  16  16   BNE $00:DD98      ; The current row must have a clear occupancy byte.
00:DD3B  16  16   INY
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y       ; Read its word at offset 3. This is a source pointer.
00:DD3F  16  16   STA $18
00:DD41  16  16   PHB
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; Set DB $29 for the packed record.
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)
00:DD4C  16  16   AND #$000F        ; Keep the low type nibble. All four rows here have type 3.
00:DD4F  16  16   ASL A
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; Pool dispatch uses twice the type. The result has M8/X16, Z set on success.
```

### 00:DD55

Copy a successful marker to a slot. Only integer coordinate bytes are assigned.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; Skip the latch and copy on allocation failure.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Set the marker byte under DB $7E.
00:DD62   8  16   PLB               ; Restore DB $29 for the packed source reads.
00:DD63   8  16   LDY #$0001
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Y low byte from record offset 1.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X       ; Y high byte from offset 2.
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; ID $51 at offset 3.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Parameter at offset 4 selects the complete route.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; X low byte from offset 5.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Use only the low five bits of the last packed byte for integer X high.
00:DD88   8  16   STA $0006,X
00:DD8B   8  16   INC $0000,X       ; Mark the slot active.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Keep the WRAM marker address in the new slot for possible release.
```

### 00:DA70

Select a free-list scan by doubled event type.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30          ; Both widths become 16.
00:DA72  16  16   JMP ($DA75,X)     ; Type 3 selects word $00:DA7B.
```

### 80:D1C1

Visit occupied slots under the ordinary scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Start at $0D18.
80:D1C6  16   8   TCD               ; The slot address becomes D.
80:D1C7  16   8   SEP #$30          ; Each slot starts in byte mode regardless of the previous return.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Empty slots skip dispatch.
80:D1CD   8   8   JSR $D211         ; Ordinary dispatch snapshots both coordinates before clearing bit 7 of the prior admission flag.
```

### 00:DB4B

The out-of-range phase can release its marker for another admission.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Widen indexes only for the marker address.
00:DB4F   8  16   LDX $0C           ; Read the word supplied by $00:DD92.
00:DB51   8  16   BEQ $00:DB5C      ; Zero means no marker to release.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Clear exactly one marker byte in bank $7E.
00:DB5B   8  16   PLB               ; Restore DB and fall through with X16.
```

### 00:DB5C

Clear common lifecycle words. Direct entry has X8, fallthrough from $DB4B has X16.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Zero activity and phase.
00:DB60  16   8   STZ $02           ; Zero action and substep.
00:DB62  16   8   STZ $0E           ; Clear two admission bytes. The marker itself is untouched on direct entry.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL               ; Return in M8, preserving the arriving index width.
```

### 08:CCDC

Read the support branch reached within the shared player solver.

```asm
; Source    M   X   Instruction       Interpretation
08:CCDC  16  16   LDX #$0008
08:CCDF  16  16   LDY $0002         ; Load the signed vertical correction.
08:CCE2  16  16   BPL $08:CCFE      ; Nonnegative correction bypasses the support latch.
08:CCE4  16  16   LDA #$0001
08:CCE7  16  16   TSB $2C           ; Word TSB sets bit 0 of actor +$2C, preserving all other bits including the adjoining byte.
08:CCE9  16  16   LDX #$0004        ; Select the player's corresponding vertical contact flag.
```

### 08:CD2E

Transfer both integer motion deltas for a rider.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2E   8   8   PHP
08:CD2F   8   8   REP #$20
08:CD31  16   8   LDA $05
08:CD33  16   8   SEC
08:CD34  16   8   SBC $22           ; Subtract the snapshot in +$22.
08:CD36  16   8   CLC
08:CD37  16   8   ADC $09DD
08:CD3A  16   8   STA $09DD         ; Add current X minus previous X to player X.
08:CD3D  16   8   LDA $08
08:CD3F  16   8   SEC
08:CD40  16   8   SBC $24           ; Subtract the Y snapshot independently.
08:CD42  16   8   CLC
08:CD43  16   8   ADC $09E0
08:CD46  16   8   STA $09E0         ; Apply just the integer Y difference to player Y.
08:CD49  16   8   SEP #$20
08:CD4B   8   8   PLP               ; Restore caller status.
```

### 08:CD4C

Finish the rider transfer.

```asm
; Source    M   X   Instruction       Interpretation
08:CD4C   8   8   RTL               ; The return resumes the wider camera check.
```

### 00:D87E

On successful admission the camera handler supplies the next update's low bit.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set $81. The next dispatch clears bit 7 and leaves 1 for the terminal request test.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Read queue selection byte 2 in the block case.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
```

### 00:D008

The type 1 scheduler handles the independently allocated effects.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818        ; Begin the $20-byte effect slots at $1818.
00:D00D  16   8   TCD               ; Install a new direct page for this effect.
00:D00E  16   8   SEP #$30          ; Both register sizes are byte-sized at dispatch.
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear the previous admission bit.
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A             ; Double ID $37 to $6E.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Dispatch through the type 1 table. This is distinct from the block's table.
```

### 00:F7EA

Long-call bridge for effect $37.

```asm
; Source    M   X   Instruction       Interpretation
00:F7EA   8   8   JSL $01F068       ; Enter shared effect logic with the new slot as D.
00:F7EE   8   8   RTS               ; Return to the caller's indexed JSR after the effect returns.
```

### 01:F068

Dispatch the spawned effect by initialization status.

```asm
; Source    M   X   Instruction       Interpretation
01:F068   8   8   LDA $01
01:F06A   8   8   BEQ $01:F06F      ; A cleared phase initializes the effect.
01:F06C   8   8   JMP $F0F1         ; Subsequent dispatches use independent motion. No parent address is followed.
```

### 01:F06F

Index the $37 parameter records.

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01           ; Increment phase once.
01:F071   8   8   REP #$20
01:F073  16   8   LDA #$EB38
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37          ; The ID distinguishes the $37 family.
01:F07A  16   8   BNE $01:F07F
01:F07C  16   8   LDA #$ED34        ; Choose DB:$ED34 for this family.
01:F07F  16   8   STA $0E           ; Save this near pointer locally.
01:F081  16   8   REP #$10
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Discard bit 7 for the record lookup.
01:F088  16  16   ASL A
01:F089  16  16   ASL A             ; Four bytes per selector. The block's parameters use records 5 through 8.
01:F08A  16  16   TAY
```

### 01:F0B8

Random motion for the four high-bit parameters.

```asm
; Source    M   X   Instruction       Interpretation
01:F0B8   8  16   STZ $10           ; Clear the effect's update counter.
01:F0BA   8  16   REP #$20
01:F0BC  16  16   BIT $0A           ; Word BIT reads the top bit of +$0B through a word at +$0A.
01:F0BE  16  16   BPL $01:F0DF      ; All four parameters from the block have this bit set.
01:F0C0  16  16   LDA #$0030
01:F0C3  16  16   STA $1E           ; Set gravity 48 and horizontal increment zero.
01:F0C5  16  16   JSL $08CB42       ; Draw a fresh random value in word mode.
01:F0C9  16  16   AND #$000E        ; Mask to one of eight even offsets.
01:F0CC  16  16   TAX
01:F0CD  16  16   LDA $EE38,X       ; Read signed VX from $06:EE38.
01:F0D0  16  16   STA $1A
01:F0D2  16  16   JSL $08CB42       ; Draw again, separately from the earlier selector and VX calls.
01:F0D6  16  16   AND #$000E
01:F0D9  16  16   TAX
01:F0DA  16  16   LDA $EE48,X       ; Read positive upward velocity from $06:EE48.
01:F0DD  16  16   STA $1C
01:F0DF  16  16   TDC
01:F0E0  16  16   SEC
01:F0E1  16  16   SBC #$1818        ; Subtract the first slot address from D.
01:F0E4  16  16   SEP #$20
01:F0E6   8  16   AND #$20
01:F0E8   8  16   STA $0B           ; Replace the original parameter with the slot parity mask, zero or $20.
01:F0EA   8  16   INY
01:F0EB   8  16   LDA ($0E),Y
01:F0ED   8  16   JML $08C690       ; Initialize the effect sequence using record byte 2 and return to the bridge.
```

### 01:F0F1

Optional effect-local floor response.

```asm
; Source    M   X   Instruction       Interpretation
01:F0F1   8   8   REP #$20
01:F0F3  16   8   LDA $0C           ; Read the child word at +$0C. The block does not write a floor word during the burst.
01:F0F5  16   8   BEQ $01:F108      ; Zero bypasses this optional path.
01:F0F7  16   8   CMP $08
01:F0F9  16   8   BCS $01:F108      ; Act only after Y exceeds a nonzero floor.
01:F0FB  16   8   STA $08
01:F0FD  16   8   STZ $0C           ; Clear the one-shot floor after clamping.
01:F0FF  16   8   LDA $1C
01:F101  16   8   EOR #$FFFF
01:F104  16   8   INC A
01:F105  16   8   LSR A             ; Negate then logically halve the velocity word.
01:F106  16   8   STA $1C
```

### 01:F108

Effect admission and retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:F108  16   8   SEP #$20          ; All incoming paths still have word A.
01:F10A   8   8   INC $10           ; Advance the effect counter.
01:F10C   8   8   JSL $00D813       ; Use the same narrow window as the block's waiting action.
01:F110   8   8   BCC $01:F11F
01:F112   8   8   LDA $0A
01:F114   8   8   CMP #$08
01:F116   8   8   BNE $01:F11B      ; ID $37 skips this other ID's counter decrement.
01:F118   8   8   DEC $0A0D
01:F11B   8   8   JML $00DB5C       ; Retire without releasing a stage marker.
```

### 01:F11F

Integrate independent effect motion, then stagger admission by slot parity.

```asm
; Source    M   X   Instruction       Interpretation
01:F11F   8   8   JSL $00D919       ; Decrease upward speed by 48 and integrate.
01:F123   8   8   JSL $08C673       ; Advance the local sequence.
01:F127   8   8   LDA $10
01:F129   8   8   LSR A             ; Move update parity into carry.
01:F12A   8   8   LDX $0B           ; Read slot parity, leaving carry intact.
01:F12C   8   8   BEQ $01:F132
01:F12E   8   8   BCS $01:F138      ; Odd slots skip the camera queue service on odd updates.
01:F130   8   8   BRA $01:F134      ; Otherwise enter the narrower camera queue service.
```

### 01:F132

Complementary odd-update branch for even slots.

```asm
; Source    M   X   Instruction       Interpretation
01:F132   8   8   BCC $01:F138      ; Even slots skip the queue service on even updates.
01:F134   8   8   JML $00D859       ; Tail into the narrower admission test.
```

### 01:F138

Skip this effect admission pass.

```asm
; Source    M   X   Instruction       Interpretation
01:F138   8   8   RTL               ; Motion and sequence progression have already run.
```

### 80:CEEE

Normal type 3 scheduling precedes the normal effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; With $1F27 clear, process occupied actor slots. This is the $80 mirror of $00:CEEE.
```

### 00:CF39

The normal effects pass can initialize freshly allocated children in the same outer update.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; With $1F29 clear, walk the type 1 pool after the ordinary actor pass.
```

### 08:D89B

Verify the contact descriptor read by the indexed overlap helper.

```asm
; Source    M   X   Instruction       Interpretation
08:D89B   8  16   LDY $0020,X       ; Read the other slot's pointer into Y.
08:D89E   8  16   LDX $20           ; Use the block's +$20 pointer as a 16-bit X index.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Set D to zero temporarily.
08:D8A5   8  16   LDA $0002,X       ; Read X extent 32 from $06:D7FD.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Add the other descriptor's corresponding byte.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Read Y extent 40 from $06:D7FE.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Combine it with the other descriptor's Y extent.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/objects/implementation-progress.json`
- `docs/objects/README.md`
- `docs/levels/x2-event-review.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`

## Open questions

- The review is static. Confirm live admission order, retained position fractions, camera windows and the contact flags seen by the player across each movement and retirement update.
- The local code establishes Cx4 inputs, command number, completion polling and output use. Bit-exact chip projection and movement durations require independent traces.
- Route decoding is bounded to the four observed parameters. The byte cursor advances by three even on a terminal opcode, where the following word overlaps unrelated data. There is no observed route bound or fourth threshold check in the code.
- Terrain destinations are established through the bank $04 patch tables and the shared writer. Visibility, persistent map changes after scene reload and the response of later users of the same cells remain untested.
- The effect receives its own physics and independent alternating updates. Determine live slot reuse, any retained one-shot floor word, actual child counts under contention, and the final player damage after equipment processing.
