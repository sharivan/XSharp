# X2 — Serges introduction projectile, camera checks and meter charge

X2 projectile ID $27 is requested by the roaming Serges body during introduction step eight when owner frame bit 6 is set. This $1318-pool actor moves left at two pixels per active update. Its upward velocity loses 16 subpixels each update, producing a descending arc after the apex. Contact is tested after motion on every active step. During ordinary updates, odd $09CC values trigger a camera test and request a draw if in bounds. The next update clears a slot whose gate became zero. An accepted player hit can fill an equipped Giga Crush meter from empty. XSharp has the matching energy entry. The roaming owner remains missing from its reviewed roster. Encounter timing is unmeasured.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile D | +$00 | 1 | Positive one after allocation. The restricted scan may redraw but skips the handler. Clearing the leading word releases it. | `29:9EBF`, `80:D162`, `80:D188`, `00:DB69` |
| Projectile D | +$01 | 1 | Phase zero sets up the slot and increments to one. All nonzero values use the active path. | `00:DB21`, `29:A237`, `29:A23B`, `00:DB69` |
| Projectile D | +$04 | 3 | X position with an eight-bit fraction followed by a signed-motion integer word. Only the word is copied at spawn. | `08:E2D6`, `00:D9B2`, `00:D9B6`, `00:D9C3` |
| Projectile D | +$07 | 3 | Y position in the same format. Positive upward speed is subtracted. | `08:E2DB`, `00:D9C8`, `00:D9CC`, `00:D9DF` |
| Projectile D | +$0A | 1 | Projectile directory ID $27. The same byte selects the charge increment through a different table. | `29:9EC5`, `80:D1BA`, `08:D99E`, `08:D9AC` |
| Projectile D | +$0C | 2 | Owner address saved by the common allocator. No owner lifetime test appears in this child handler. | `29:9ED4`, `29:A26B` |
| Projectile D | +$0E | 1 | Visibility and lifetime gate. Initially $7C, then $81 inside or zero outside on an actual camera test. Ordinary dispatch strips the top bit. | `29:A263`, `80:D1B8`, `29:A26B`, `00:D882`, `00:D87B`, `00:DB6D` |
| Projectile D | +$11 | 1 | Owner byte copied into the projectile. Its bit six reverses the collision X offset, which is zero here. | `08:E2C9`, `08:E2CB`, `08:D896`, `08:D8E5` |
| Projectile D | +$12 | 1 | Even offset into the queue dispatch. This child uses zero. | `29:A23D`, `00:D886`, `00:D88C` |
| Projectile D | +$16 | 1 | Selector family $7C. Initialization passes local selector six. | `29:A261`, `29:A265`, `08:C697` |
| Projectile D | +$18 | 1 | Second byte copied from the owner by the common spawner. | `08:E2CE`, `08:E2D0` |
| Projectile D | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per active update. Fixed at -512 here. | `29:A24C`, `00:D936`, `00:D9B4` |
| Projectile D | +$1C | 2 | Signed upward velocity in 1/256 pixel per active update. Starts at 816. | `29:A251`, `00:D928`, `00:D9CA` |
| Projectile D | +$1E | 2 | Independent byte reductions applied before motion. Vertical 16, horizontal zero. | `29:A256`, `00:D91D`, `00:D92B` |
| Projectile D | +$20 | 2 | Bank $06 near pointer to the collision descriptor. Both signed center offsets are zero and each half extent is 16. | `29:A258`, `29:A25B`, `29:A277`, `08:D89E`, `08:D8A5`, `08:D8B0` |
| Projectile D | +$22 | 4 | Ordinary dispatch snapshots the previous integer X and Y in adjacent words. | `80:D1AE`, `80:D1B2` |
| Projectile D | +$26 | 1 | Positive contact damage one. No extra damage reduction below one on the equipped path. | `29:A243`, `08:D963`, `08:DA15` |
| Projectile D | +$27 | 1 | HP or contact eligibility byte initialized to one. The hit return value does not directly retire the child. | `29:A245`, `08:D754`, `29:A27B` |
| Projectile D | +$30 | 1 | Cleared at setup. Its meaning is outside the observed local tests. | `29:A23F` |
| Projectile D | +$38 | 1 | One copied byte. No direct local consumer observed. | `29:9EC8`, `29:9ECA` |
| Owner D | +$01 | 1 | Even byte offset selecting the body phase. Zero means introduction. | `29:9AE6`, `29:9B08`, `04:BE5B`, `29:9BD8` |
| Owner D | +$02 | 1 | Introduction substep byte. Offset eight is the sole request path shown here. | `29:9AF3`, `29:9B85`, `29:9B9A`, `29:9BB2`, `29:9BC5` |
| Owner D | +$0B | 1 | Role offset within actor ID $56. Carrier initialization sets zero for the body. | `04:B81F`, `29:9ADB`, `29:9E6A` |
| Owner D | +$0F | 1 | Frame flags. Check bit six for the request and bit seven separately for departure before advancing. | `08:C6CD`, `29:9BB8`, `29:9BBF`, `29:9BCD` |
| Owner D | +$33 | 1 | Predecrement timer loaded with 30 after arrival and two before HP increments. | `29:9B76`, `29:9B7F`, `29:9BCB`, `04:BE3C` |
| Global | $09CC | 1 | Shared counter. Bit zero controls this child's ordinary visibility test after movement and contact. | `80:CE8C`, `29:A27B`, `29:A27E` |
| Global | $1F26 | 1 | Projectile scan mode, read again after slot processing. | `80:CECA`, `80:D169`, `80:D197` |
| Global | $1FD7 | 1 | Low nibble is the second Hunter stage assignment. Bit five controls whether to insert the wait step. | `04:BE76`, `04:BE79`, `29:9B8F`, `29:9B95` |
| Global | $1FD0 | 1 | Equipment mask $04 enables meter conversion and body damage mitigation. | `08:D981`, `08:D984` |
| Global | $1FCA | 2 | Low fourteen bits are Giga Crush energy, capped at $1C00. A write sets both high flags. | `08:D990`, `08:D993`, `08:D9AF`, `08:D9C7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | The ordinary pass snapshots the integer position before dispatch. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Enter directly at the width normalization, skipping the position snapshots. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Redraw eligible positive slots or advance. |
| `80:FB5C` | `37 A2 29` | encoded | `29:A237` | `80:FB5B` | The long operand explicitly selects $29:A237. This transfer is independent of the program mirror. |
| `29:A268` | `86 A2` | `29` | `29:A286` | `29:A267` | Request selector six via the local wrapper. It restores M8/X8. There is no per-update pose step in this handler. |
| `29:A270` | `67 DB 00` | encoded | `00:DB67` | `29:A26F` | Tail-call the unlinked projectile clear. No rearming of a placement or parent notification occurs here. |
| `29:A274` | `19 D9 00` | encoded | `00:D919` | `29:A273` | The vertical reduction runs before integration. The first movement is -512 subpixels horizontally and -800 vertically. |
| `29:A278` | `52 D7 08` | encoded | `08:D752` | `29:A277` | Check ordinary player or alternate contact even on a step that will skip drawing. The caller discards the result. |
| `29:A282` | `59 D8 00` | encoded | `00:D859` | `29:A281` | Only an odd value takes the inner draw path. If that clears visibility, retirement waits until another active update. |
| `29:A287` | `90 C6 08` | encoded | `08:C690` | `29:A286` | The child passes six. The parent uses the same wrapper with its own D and selector. $08:C690 saves and restores bank and flags. |
| `29:A28C` | `73 C6 08` | encoded | `08:C673` | `29:A28B` | The parent can call this after testing bit 6. The projectile never calls this wrapper. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | A set mode instead calls the restricted scan. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | This call precedes the body pass within the same scheduler invocation. |
| `80:CEDD` | `C3 CF` | `80` | `80:CFC3` | `80:CEDC` | Continue after handling projectiles. |
| `80:CEE2` | `A1 CF` | `80` | `80:CFA1` | `80:CEE1` | Choose the actor pass. |
| `80:CEEA` | `E3 D1` | `80` | `80:D1E3` | `80:CEE9` | Restricted path. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | A child activated here has missed this invocation of the projectile pass. The next ordinary projectile pass can initialize it. Movement needs a later update. |
| `80:FD69` | `93 B7 04` | encoded | `04:B793` | `80:FD68` | For type 3 ID $36 the seven stage and record pairs in decimal are 1/116, 2/69, 4/54, 5/96, 6/44, 7/28 and 8/95. All parameters are zero. |
| `80:FE09` | `DB 9A 29` | encoded | `29:9ADB` | `80:FE08` | No direct type-three $56 placement occurs in the scanned rows. The ordinal-one allocation supplies its ID. |
| `04:B798` | `E8 BB` | `04` | `04:BBE8` | `04:B797` | Choose a carrier role. |
| `04:B7C5` | `DD DC 08` | encoded | `08:DCDD` | `04:B7C4` | Check the current stage assignment. |
| `04:B7CE` | `69 BE 04` | encoded | `04:BE69` | `04:B7CD` | Check the current stage assignment. |
| `04:B7D7` | `5C DB 00` | encoded | `00:DB5C` | `04:B7D6` | A negative result retires this carrier. |
| `04:B7E8` | `18 AD 00` | encoded | `00:AD18` | `04:B7E7` | Apply the stage-specific selection base. |
| `04:B7F1` | `69 BE 04` | encoded | `04:BE69` | `04:B7F0` | The second lookup assumes a valid assignment and has no negative-result test. |
| `04:B811` | `E5 DA 00` | encoded | `00:DAE5` | `04:B810` | This uses the actor pool, distinct from the later projectile request. Returns M8/X16 and Z set for success. |
| `29:9B05` | `22 DA 00` | encoded | `00:DA22` | `29:9B04` | Initialize the body then explicitly return its phase to zero. |
| `29:9B33` | `0B BE 04` | encoded | `04:BE0B` | `29:9B32` | Set the room-relative position and motion fields. Word A remains active on return. |
| `29:9B3E` | `54 9E` | `29` | `29:9E54` | `29:9B3D` | Request a companion in the actor pool. |
| `29:9B43` | `86 A2` | `29` | `29:A286` | `29:9B42` | Set selector zero. The remaining calls issue control commands. |
| `29:9B48` | `9D 84 00` | encoded | `00:849D` | `29:9B47` | Start the encounter sequence. |
| `29:9B4E` | `57 84 00` | encoded | `00:8457` | `29:9B4D` | Start the encounter sequence. |
| `29:9B52` | `57 D9 00` | encoded | `00:D957` | `29:9B51` | Test the arrival flag. |
| `29:9B67` | `5E CD 08` | encoded | `08:CD5E` | `29:9B66` | Test the arrival flag. |
| `29:9B79` | `8B A2` | `29` | `29:A28B` | `29:9B78` | Advance the body pose before the camera test. |
| `29:9B7C` | `59 D8 00` | encoded | `00:D859` | `29:9B7B` | Test the arrival flag. |
| `29:9B8A` | `86 A2` | `29` | `29:A286` | `29:9B89` | Set selector one. |
| `29:9B9F` | `B4 E7 02` | encoded | `02:E7B4` | `29:9B9E` | Count down and set the next pose. |
| `29:9BA8` | `59 D8 00` | encoded | `00:D859` | `29:9BA7` | Count down and set the next pose. |
| `29:9BB5` | `59 D8 00` | encoded | `00:D859` | `29:9BB4` | Wait on the shared sign flag. |
| `29:9BBD` | `AD 9E` | `29` | `29:9EAD` | `29:9BBC` | One attempt per visit with V set, even if bit seven is also set. |
| `29:9BCE` | `8B A2` | `29` | `29:A28B` | `29:9BCD` | Advance the owner pose after both tests, including when allocation failed. |
| `29:9BD1` | `59 D8 00` | encoded | `00:D859` | `29:9BD0` | Request the projectile before sampling the exit bit. |
| `29:9BD5` | `3C BE 04` | encoded | `04:BE3C` | `29:9BD4` | A phase change during the fill service selects +$02 equal to $0C with +$33 equal to $14. |
| `04:BE54` | `1E 85 00` | encoded | `00:851E` | `04:BE53` | Increment the seven-bit owner HP on the countdown. |
| `04:BE62` | `02 DD 08` | encoded | `08:DD02` | `04:BE61` | Advance the owner phase. |
| `04:BE66` | `59 D8 00` | encoded | `00:D859` | `04:BE65` | This camera call returns to the body after the long call. |
| `29:9EBA` | `1C DB 00` | encoded | `00:DB1C` | `29:9EB9` | JSL returns M8/X16 with X at a free slot only if Z is set. |
| `29:9ECE` | `C9 E2 08` | encoded | `08:E2C9` | `29:9ECD` | Copy two more owner bytes and preserve M8/X16. |
| `29:9ED8` | `D4 E2 08` | encoded | `08:E2D4` | `29:9ED7` | Copy integer coordinates in M16/X16. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Scan type-three actors. |
| `80:D1F2` | `1B D2` | `80` | `80:D21B` | `80:D1F1` | Negative activations enter after the integer snapshot. |
| `80:D1FB` | `34 D8 00` | encoded | `00:D834` | `80:D1FA` | Check a positive actor for redraw. |
| `29:9E5A` | `E5 DA 00` | encoded | `00:DAE5` | `29:9E59` | Request the companion during introduction setup. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Test against the player record. The overlap helper returns carry set for accepted geometry and restores X. |
| `08:D775` | `63 D9` | `08` | `08:D963` | `08:D774` | Enter the ordinary damage path with M8/X16. |
| `08:D785` | `65 D8 08` | encoded | `08:D865` | `08:D784` | Try the alternate contact target. |
| `08:D790` | `72 DA` | `08` | `08:DA72` | `08:D78F` | Try the alternate contact target. |
| `08:D793` | `28 DA` | `08` | `08:DA28` | `08:D792` | No Giga Crush charging on this branch. |
| `08:D9BE` | `49 85 00` | encoded | `00:8549` | `08:D9BD` | The command call saves and restores the M16/X16 status here. |
| `08:D9CD` | `15 DA` | `08` | `08:DA15` | `08:D9CC` | Reduce the damage under the same equipment bit. |
| `08:D9DD` | `49 85 00` | encoded | `00:8549` | `08:D9DC` | The non-saturation command call here preserves M8/X16. |
| `80:FA85` | `5B FB` | `80` | `80:FB5B` | `80:D1BE` | Word at $FA37 plus twice projectile ID $27. Stage families do not use this directory. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | First queue entry selected by +$12 equal to zero. |
| `80:FBFA` | `68 FD` | `80` | `80:FD68` | `80:D225` | Stage type 3, ID $36 selects the Hunter carrier. |
| `80:FC3A` | `08 FE` | `80` | `80:FE08` | `80:D225` | The carrier can allocate type-three ID $56 for the roaming Serges encounter. |
| `04:B79F` | `A9 B7` | `04` | `04:B7A9` | `04:B79C` | Carrier phase zero. |
| `04:B7AE` | `C0 B7` | `04` | `04:B7C0` | `04:B7AB` | Find a Hunter assigned to the current stage. |
| `04:B7B0` | `EB B7` | `04` | `04:B7EB` | `04:B7AB` | Try the selected actor once the global gate clears. |
| `04:B7F9` | `FF B7` | `04` | `04:B7FF` | `04:B7F6` | First match at $1FD6. |
| `04:B7FB` | `04 B8` | `04` | `04:B804` | `04:B7F6` | First match at $1FD7 selects the body examined here. |
| `04:B7FD` | `0B B8` | `04` | `04:B80B` | `04:B7F6` | First match at $1FD8. |
| `29:9AE0` | `E6 9A` | `29` | `29:9AE6` | `29:9ADD` | Main body, role zero. |
| `29:9AE2` | `E7 9E` | `29` | `29:9EE7` | `29:9ADD` | Companion role two. |
| `29:9AE4` | `81 9F` | `29` | `29:9F81` | `29:9ADD` | Companion role four. |
| `29:9AEB` | `F3 9A` | `29` | `29:9AF3` | `29:9AE8` | Introduction phase. |
| `29:9AED` | `E5 9B` | `29` | `29:9BE5` | `29:9AE8` | Active phase. |
| `29:9AEF` | `7F 9D` | `29` | `29:9D7F` | `29:9AE8` | Defeat phase. |
| `29:9AF1` | `43 9E` | `29` | `29:9E43` | `29:9AE8` | Retirement phase. |
| `29:9AF8` | `04 9B` | `29` | `29:9B04` | `29:9AF5` | Set up the body. |
| `29:9AFA` | `51 9B` | `29` | `29:9B51` | `29:9AF5` | Move until the contact flag is seen. |
| `29:9AFC` | `7F 9B` | `29` | `29:9B7F` | `29:9AF5` | Count down and choose whether to wait. |
| `29:9AFE` | `AB 9B` | `29` | `29:9BAB` | `29:9AF5` | Wait for the sign flag to clear. |
| `29:9B00` | `B8 9B` | `29` | `29:9BB8` | `29:9AF5` | Sample the frame flags and request projectile $27. |
| `29:9B02` | `D4 9B` | `29` | `29:9BD4` | `29:9AF5` | Fill owner HP and transition. |
| `29:A259` | `ED D8` | `06` | `06:D8ED` | `29:A258` | Bank $06 near descriptor for the child. Signed X and Y offsets followed by unsigned half extents. |
| `08:D9AD` | `E6 B0` | `06` | `06:B0E6` | `08:D9AC` | Word directory in DB=$06. ID $27 selects byte offset $4E, giving the full meter increment at $06:B134. |
| `29:9B29` | `C5 D8` | `06` | `06:D8C5` | `29:9B28` | The owner installs a different bank $06 collision descriptor. |
| `04:BE19` | `71 CF` | `06` | `06:CF71` | `04:BE18` | Room reference X words at a four-byte stride selected by stage. |
| `04:BE28` | `73 CF` | `06` | `06:CF73` | `04:BE27` | Room reference Y words two bytes after each X entry. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Scan occupied projectile slots in increasing order.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; This listing uses the $80 mirror of bank $00. D starts at $1318.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30          ; Set M8/X8 before testing the active byte on every slot.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip a zero activation byte.
80:D166   8   8   JSR $D1AA         ; The ordinary pass snapshots the integer position before dispatch.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A nonzero $1F26 can change the loop mode mid-scan.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Eight slots at stride $40. Last base $14D8, end $1518 exclusive.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Run the restricted projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30          ; The restricted scan also selects M8/X8.
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197
80:D188   8   8   BPL $80:D18F      ; An occupied nonnegative record bypasses logic. Only negative activation bytes call the controller.
80:D18A   8   8   JSR $D1B4         ; Enter directly at the width normalization, skipping the position snapshots.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Redraw eligible positive slots or advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Only bit 7 of +$0E allows a positive slot to call the draw helper. This path skips motion and contact.
80:D193   8   8   JSL $00D859
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; If $1F26 cleared, return to the ordinary loop advance.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; The restricted path visits the same eight records.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Save the old position and select the pool-local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20          ; Switch to word A while leaving indices at eight bits.
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Copy integer X to +$22. The next pair saves integer Y to +$24.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
80:D1B4  16   8   SEP #$20          ; Ordinary entry reaches this SEP with M16/X8. The restricted call arrives with M8/X8. Both continue in byte mode.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Remove just bit 7 of visibility. For example, $81 becomes one.
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Double ID $27 to byte offset $4E in the near table at $FA37. Program bank stays in the current mirror.
```

### 80:FB5B

Call the projectile in bank $29 and return near.

```asm
; Source    M   X   Instruction       Interpretation
80:FB5B   8   8   JSL $29A237       ; The long operand explicitly selects $29:A237. This transfer is independent of the program mirror.
80:FB5F   8   8   RTS               ; The local and tail-call returns all resume here with the near caller address on the stack.
```

### 29:A237

Initialize once and return before movement or drawing.

```asm
; Source    M   X   Instruction       Interpretation
29:A237   8   8   LDX $01           ; M8/X8 and D at the projectile slot, with DB=$06 from $00:8038.
29:A239   8   8   BNE $29:A26B      ; Zero enters setup. Every nonzero phase uses the same update.
29:A23B   8   8   INC $01           ; Increment the initially zero phase byte to one.
29:A23D   8   8   STZ $12           ; Draw queue zero. Clear +$30 separately.
29:A23F   8   8   STZ $30
29:A241   8   8   LDA #$01
29:A243   8   8   STA $26           ; Assign one to both contact damage and the local HP gate.
29:A245   8   8   STA $27
29:A247   8   8   REP #$21          ; Select word A and clear carry. X stays eight bits.
29:A249  16   8   LDA #$FE00
29:A24C  16   8   STA $1A           ; Signed X velocity $FE00 is -512 subpixels per update. Facing does not reverse it.
29:A24E  16   8   LDA #$0330
29:A251  16   8   STA $1C           ; Positive initial upward speed $0330 is 816 subpixels.
29:A253  16   8   LDA #$0010
29:A256  16   8   STA $1E           ; Store $10 at +$1E and zero at +$1F. These are independent velocity reductions.
29:A258  16   8   LDA #$D8ED
29:A25B  16   8   STA $20           ; Install the centered collision descriptor at $06:D8ED with X and Y half extents of 16.
29:A25D  16   8   SEP #$20
29:A25F   8   8   LDA #$7C
29:A261   8   8   STA $16           ; Set selector family $7C.
29:A263   8   8   STA $0E           ; The same nonzero byte seeds the visibility gate despite no draw submission yet.
29:A265   8   8   LDA #$06
29:A267   8   8   JSR $A286         ; Request selector six via the local wrapper. It restores M8/X8. There is no per-update pose step in this handler.
29:A26A   8   8   RTL
```

### 29:A26B

Retire on the previous visibility result.

```asm
; Source    M   X   Instruction       Interpretation
29:A26B   8   8   LDA $0E
29:A26D   8   8   BNE $29:A273      ; Nonzero after the dispatcher clears bit 7 permits another motion step.
29:A26F   8   8   JML $00DB67       ; Tail-call the unlinked projectile clear. No rearming of a placement or parent notification occurs here.
```

### 29:A273

Move and check contact before interpreting the counter parity.

```asm
; Source    M   X   Instruction       Interpretation
29:A273   8   8   JSL $00D919       ; The vertical reduction runs before integration. The first movement is -512 subpixels horizontally and -800 vertically.
29:A277   8   8   JSL $08D752       ; Check ordinary player or alternate contact even on a step that will skip drawing. The caller discards the result.
29:A27B   8   8   LDA $09CC         ; Read the shared counter after the contact call.
29:A27E   8   8   LSR A
29:A27F   8   8   BCC $29:A285      ; Bit zero clear bypasses drawing and the matching camera test. No local lifetime counter is decremented.
29:A281   8   8   JML $00D859       ; Only an odd value takes the inner draw path. If that clears visibility, retirement waits until another active update.
```

### 29:A285

Return on an even counter value.

```asm
; Source    M   X   Instruction       Interpretation
29:A285   8   8   RTL               ; No update of +$0E on this path beyond the earlier high-bit clear.
```

### 29:A286

Set an animation selector through a short wrapper.

```asm
; Source    M   X   Instruction       Interpretation
29:A286   8   8   JSL $08C690       ; The child passes six. The parent uses the same wrapper with its own D and selector. $08:C690 saves and restores bank and flags.
29:A28A   8   8   RTS
```

### 29:A28B

Advance the owner pose.

```asm
; Source    M   X   Instruction       Interpretation
29:A28B   8   8   JSL $08C673       ; The parent can call this after testing bit 6. The projectile never calls this wrapper.
29:A28F   8   8   RTS
```

### 00:D919

Reduce both signed velocities before integration.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP               ; PHP preserves incoming byte widths for the return from the shared motion tail.
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF
00:D922  16   8   SBC $1C           ; Subtract the current vertical speed from the zero-extended reduction byte. The next two instructions negate the difference.
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Store previous upward speed minus 16 modulo 65536.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF
00:D930  16   8   SBC $1A           ; The second reduction byte is zero, keeping leftward X speed constant.
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A
00:D938  16   8   BRA $00:D9B0      ; Join the position writer with M16/X8.
```

### 00:D9B0

Integrate both 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04           ; Start with X fraction and low integer byte.
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A             ; The negative X speed selects $FF as the sign extension.
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Add carry into the upper byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract the updated Y speed. Positive means up.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000         ; A negative Y speed sign extends for the descending arc.
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Store the high byte after propagating borrow.
00:D9E1   8   8   PLP               ; Restore status saved by $00:D919.
```

### 00:D9E2

Return from movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; For ID $27 PLP restored M8/X8.
```

### 00:DB67

Make the projectile record available again.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear words at +$00, +$02, +$0E and +$2C. This leaves fractional coordinates, old ID and the parent word untouched.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20          ; Return M8/X8 to the near bridge for the present caller.
00:DB73   8   8   RTL
```

### 00:D859

Apply the inner camera gate only when called.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Unsigned (X - left + 32) modulo 65536 must be below 320.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Unsigned (Y - top + 16) modulo 65536 must be below 256.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Outside either bound makes +$0E zero. This does not clear the activation byte on this update.
00:D87D   8   8   RTL
```

### 00:D87E

Publish a successful camera test.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set +$0E to $81 before queue capacity is checked.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Use the projectile queue offset zero.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; This word directory serves drawing rather than object dispatch.
```

### 00:D8B0

Append the current slot address unless the queue is full.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; Count 32 or more leaves visibility $81 without an append.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Store D in the word array at $0740 plus twice the count.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; After an append, increment the queue count. Both paths return in byte mode.
00:D8C4   8   8   RTL
```

### 80:CE8C

Increment the counter examined by the child.

```asm
; Source    M   X   Instruction       Interpretation
80:CE8C   8   8   INC $09CC         ; The child samples bit zero. The counter is shared, so samples need not alternate on consecutive game frames.
80:CE8F   8   8   STZ $1F1E
```

### 80:CECA

Schedule the projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; The ordinary scan is selected when $1F26 is zero.
80:CECF   8   8   JSR $D17C         ; A set mode instead calls the restricted scan.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Continue after handling projectiles.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; This call precedes the body pass within the same scheduler invocation.
80:CED7   8   8   LDX $1F28         ; An intervening pool selects its own mode.
80:CEDA   8   8   BEQ $80:CEE1
80:CEDC   8   8   JSR $CFC3
80:CEDF   8   8   BRA $80:CEE4
```

### 80:CEE1

Choose the actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1
80:CEE4   8   8   LDA $1F27         ; Separate $1F27 controls the type-three actor pass.
80:CEE7   8   8   BEQ $80:CEEE
80:CEE9   8   8   JSR $D1E3         ; Restricted path.
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Run ordinary actors.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; A child activated here has missed this invocation of the projectile pass. The next ordinary projectile pass can initialize it. Movement needs a later update.
80:CEF1   8   8   LDA $1F35
```

### 80:D211

Dispatch the carrier and owner through a separate directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; Both ordinary and restricted dispatch continue in M8/X8.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Select a word by twice the actor ID. This is a different pool from the child.
```

### 80:FD68

Enter the Hunter carrier.

```asm
; Source    M   X   Instruction       Interpretation
80:FD68   8   8   JSL $04B793       ; For type 3 ID $36 the seven stage and record pairs in decimal are 1/116, 2/69, 4/54, 5/96, 6/44, 7/28 and 8/95. All parameters are zero.
80:FD6C   8   8   RTS
```

### 80:FE08

Enter the roaming body or companion.

```asm
; Source    M   X   Instruction       Interpretation
80:FE08   8   8   JSL $299ADB       ; No direct type-three $56 placement occurs in the scanned rows. The ordinal-one allocation supplies its ID.
80:FE0C   8   8   RTS
```

### 04:B793

Choose a carrier role.

```asm
; Source    M   X   Instruction       Interpretation
04:B793   8   8   LDA $0B           ; The zero parameter takes the staged path. A nonzero value jumps elsewhere.
04:B795   8   8   BEQ $04:B79A
04:B797   8   8   JMP $BBE8
```

### 04:B79A

Select the carrier phase.

```asm
; Source    M   X   Instruction       Interpretation
04:B79A   8   8   LDX $01           ; Only the initial phase is needed to reach allocation.
04:B79C   8   8   JMP ($B79F,X)
```

### 04:B7A9

Choose a carrier substep.

```asm
; Source    M   X   Instruction       Interpretation
04:B7A9   8   8   LDX $02           ; Byte offsets zero and two select the two steps examined here.
04:B7AB   8   8   JMP ($B7AE,X)
```

### 04:B7C0

Check the current stage assignment.

```asm
; Source    M   X   Instruction       Interpretation
04:B7C0   8   8   LDA #$02
04:B7C2   8   8   STA $02           ; Set the next substep before the assignment test.
04:B7C4   8   8   JSL $08DCDD
04:B7C8   8   8   LDA $1F18
04:B7CB   8   8   STA $37           ; Preserve the original global selection.
04:B7CD   8   8   JSL $04BE69
04:B7D1   8   8   STA $0000
04:B7D4   8   8   BPL $04:B7DA
04:B7D6   8   8   JML $00DB5C       ; A negative result retires this carrier.
```

### 04:B7DA

Apply the stage-specific selection base.

```asm
; Source    M   X   Instruction       Interpretation
04:B7DA   8   8   LDX $1FAD         ; Use the stage index and the first matching ordinal to set $1F18.
04:B7DD   8   8   LDA $D010,X
04:B7E0   8   8   CLC
04:B7E1   8   8   ADC $0000
04:B7E4   8   8   STA $1F18
04:B7E7   8   8   JML $00AD18
```

### 04:B7EB

Wait and repeat the ordinal lookup.

```asm
; Source    M   X   Instruction       Interpretation
04:B7EB   8   8   LDA $0040
04:B7EE   8   8   BNE $04:B82A      ; A busy flag leaves this step intact.
04:B7F0   8   8   JSL $04BE69       ; The second lookup assumes a valid assignment and has no negative-result test.
04:B7F4   8   8   ASL A
04:B7F5   8   8   TAX
04:B7F6   8   8   JMP ($B7F9,X)     ; Double the ordinal for a near pointer.
```

### 04:B804

Select body ID $56.

```asm
; Source    M   X   Instruction       Interpretation
04:B804   8   8   LDA #$56          ; Write the pending actor ID into scratch before the common allocation.
04:B806   8   8   STA $0000
04:B809   8   8   BRA $04:B810
```

### 04:B810

Request an actor slot.

```asm
; Source    M   X   Instruction       Interpretation
04:B810   8   8   JSL $00DAE5       ; This uses the actor pool, distinct from the later projectile request. Returns M8/X16 and Z set for success.
```

### 04:B814

Initialize the new owner or wait to retry.

```asm
; Source    M   X   Instruction       Interpretation
04:B814   8  16   BNE $04:B828      ; Failure leaves the carrier substep at two.
04:B816   8  16   INC $0000,X
04:B819   8  16   LDA $0000
04:B81C   8  16   STA $000A,X
04:B81F   8  16   STZ $000B,X       ; The cleared role byte routes the new slot to the body table.
04:B822   8  16   STX $38           ; Store the actor address in the carrier.
04:B824   8  16   LDA #$08
04:B826   8  16   STA $01           ; Only success advances to carrier phase eight.
04:B828   8  16   SEP #$10          ; Normalize X to eight bits. The earlier busy return skips this when X was already narrow.
04:B82A   8   8   RTL
```

### 04:BE69

Find the first matching Hunter assignment.

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8   8   LDY #$00
04:BE6B   8   8   LDA $1FD6
04:BE6E   8   8   AND #$0F          ; Compare each low nibble to the current stage.
04:BE70   8   8   CMP $1FAD
04:BE73   8   8   BEQ $04:BE8D
04:BE75   8   8   INY
04:BE76   8   8   LDA $1FD7
04:BE79   8   8   AND #$0F
04:BE7B   8   8   CMP $1FAD
04:BE7E   8   8   BEQ $04:BE8D      ; Return ordinal one only if the first entry missed and the middle entry matched.
04:BE80   8   8   INY
04:BE81   8   8   LDA $1FD8
04:BE84   8   8   AND #$0F
04:BE86   8   8   CMP $1FAD
04:BE89   8   8   BEQ $04:BE8D
04:BE8B   8   8   LDY #$FF          ; Use $FF if none matched.
04:BE8D   8   8   TYA               ; TYA supplies the result and the sign tested by the initial caller.
04:BE8E   8   8   RTL
```

### 29:9ADB

Select the allocated owner role.

```asm
; Source    M   X   Instruction       Interpretation
29:9ADB   8   8   LDX $0B           ; The carrier wrote zero at +$0B. This selector is a byte offset.
29:9ADD   8   8   JMP ($9AE0,X)
```

### 29:9AE6

Select the body phase.

```asm
; Source    M   X   Instruction       Interpretation
29:9AE6   8   8   LDX $01           ; The initially free record starts in phase zero.
29:9AE8   8   8   JMP ($9AEB,X)
```

### 29:9AF3

Select an introduction substep.

```asm
; Source    M   X   Instruction       Interpretation
29:9AF3   8   8   LDX $02           ; Each +$02 value directly selects an even byte offset.
29:9AF5   8   8   JMP ($9AF8,X)
```

### 29:9B04

Start the encounter sequence.

```asm
; Source    M   X   Instruction       Interpretation
29:9B04   8   8   JSL $00DA22       ; Initialize the body then explicitly return its phase to zero.
29:9B08   8   8   STZ $01
29:9B0A   8   8   LDA #$02
29:9B0C   8   8   STA $02
29:9B0E   8   8   LDA #$02
29:9B10   8   8   STA $12
29:9B12   8   8   STZ $27           ; Clear body HP ahead of the later refill step.
29:9B14   8   8   STZ $34
29:9B16   8   8   LDA #$09
29:9B18   8   8   STA $28
29:9B1A   8   8   STZ $35
29:9B1C   8   8   STZ $39
29:9B1E   8   8   LDA #$40
29:9B20   8   8   STA $37
29:9B22   8   8   LDA #$03
29:9B24   8   8   STA $26
29:9B26   8   8   REP #$20
29:9B28  16   8   LDA #$D8C5
29:9B2B  16   8   STA $20           ; Owner collision descriptor differs from the child descriptor.
29:9B2D  16   8   LDA #$A4C9
29:9B30  16   8   STA $31
29:9B32  16   8   JSL $04BE0B       ; Set the room-relative position and motion fields. Word A remains active on return.
29:9B36  16   8   LDA #$F800
29:9B39  16   8   STA $1C           ; Start with signed upward speed -$0800.
29:9B3B  16   8   SEP #$20
29:9B3D   8   8   JSR $9E54         ; Request a companion in the actor pool.
29:9B40   8   8   LDA #$00
29:9B42   8   8   JSR $A286         ; Set selector zero. The remaining calls issue control commands.
29:9B45   8   8   LDA #$61
29:9B47   8   8   JSL $00849D
29:9B4B   8   8   LDA #$1B
29:9B4D   8   8   JML $008457
```

### 29:9B51

Test the arrival flag.

```asm
; Source    M   X   Instruction       Interpretation
29:9B51   8   8   JSL $00D957
29:9B55   8   8   REP #$20
29:9B57  16   8   LDA #$FF00
29:9B5A  16   8   CMP $1C
29:9B5C  16   8   BPL $29:9B60      ; Skip the replacement when the sign of $FF00 minus the updated speed is clear.
29:9B5E  16   8   STA $1C
29:9B60  16   8   SEP #$20
29:9B62   8   8   LDA #$01
29:9B64   8   8   STA $2F
29:9B66   8   8   JSL $08CD5E
29:9B6A   8   8   LDA $2B
29:9B6C   8   8   BIT #$04          ; Test bit two of the body contact flags.
29:9B6E   8   8   BEQ $29:9B78
29:9B70   8   8   LDA #$04
29:9B72   8   8   STA $02
29:9B74   8   8   LDA #$1E
29:9B76   8   8   STA $33           ; When set, start a 30-update countdown in substep four.
29:9B78   8   8   JSR $A28B         ; Advance the body pose before the camera test.
29:9B7B   8   8   JML $00D859
```

### 29:9B7F

Count down and set the next pose.

```asm
; Source    M   X   Instruction       Interpretation
29:9B7F   8   8   DEC $33           ; Predecrement. The thirtieth visit from $1E reaches zero.
29:9B81   8   8   BNE $29:9BA7
29:9B83   8   8   LDA #$08
29:9B85   8   8   STA $02           ; Default to request substep eight on the next body update.
29:9B87   8   8   LDA #$01
29:9B89   8   8   JSR $A286         ; Set selector one.
29:9B8C   8   8   LDA $1FD7
29:9B8F   8   8   BIT #$20
29:9B91   8   8   BNE $29:9BA7      ; A previously set bit five keeps substep eight.
29:9B93   8   8   LDA #$20
29:9B95   8   8   TSB $1FD7         ; First use sets bit five without changing the stage nibble.
29:9B98   8   8   LDA #$06
29:9B9A   8   8   STA $02           ; Insert substep six before the request.
29:9B9C   8   8   LDA #$1E
29:9B9E   8   8   JSL $02E7B4
29:9BA2   8   8   LDA #$01
29:9BA4   8   8   TSB $1F3F         ; Set only bit zero of $1F3F.
29:9BA7   8   8   JML $00D859
```

### 29:9BAB

Wait on the shared sign flag.

```asm
; Source    M   X   Instruction       Interpretation
29:9BAB   8   8   LDA $1F3F         ; A negative $1F3F keeps the owner in substep six. Otherwise select eight for a subsequent update.
29:9BAE   8   8   BMI $29:9BB4
29:9BB0   8   8   LDA #$08
29:9BB2   8   8   STA $02
29:9BB4   8   8   JML $00D859
```

### 29:9BB8

Request the projectile before sampling the exit bit.

```asm
; Source    M   X   Instruction       Interpretation
29:9BB8   8   8   BIT $0F           ; BIT copies bit six of the current owner frame flags into V. This is a level test.
29:9BBA   8   8   BVC $29:9BBF
29:9BBC   8   8   JSR $9EAD         ; One attempt per visit with V set, even if bit seven is also set.
29:9BBF   8   8   LDA $0F           ; Reload flags after the optional allocation.
29:9BC1   8   8   BPL $29:9BCD
29:9BC3   8   8   LDA #$0A
29:9BC5   8   8   STA $02           ; Bit seven selects substep ten and prevents further requests through this step.
29:9BC7   8   8   STZ $37
29:9BC9   8   8   LDA #$02
29:9BCB   8   8   STA $33           ; Start a two-update countdown.
29:9BCD   8   8   JSR $A28B         ; Advance the owner pose after both tests, including when allocation failed.
29:9BD0   8   8   JML $00D859
```

### 29:9BD4

Exit the owner introduction.

```asm
; Source    M   X   Instruction       Interpretation
29:9BD4   8   8   JSL $04BE3C       ; A phase change during the fill service selects +$02 equal to $0C with +$33 equal to $14.
29:9BD8   8   8   LDA $01
29:9BDA   8   8   BEQ $29:9BE4
29:9BDC   8   8   LDA #$0C
29:9BDE   8   8   STA $02
29:9BE0   8   8   LDA #$14
29:9BE2   8   8   STA $33
29:9BE4   8   8   RTL
```

### 04:BE3C

Increment the seven-bit owner HP on the countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:BE3C   8   8   DEC $33           ; Only zero after decrement permits the HP test. Reload two.
04:BE3E   8   8   BNE $04:BE65
04:BE40   8   8   LDA #$02
04:BE42   8   8   STA $33
04:BE44   8   8   LDA $27
04:BE46   8   8   AND #$7F
04:BE48   8   8   CMP #$20
04:BE4A   8   8   BEQ $04:BE59      ; Transition on an existing $20. The increment that reached $20 returned without transitioning.
04:BE4C   8   8   INC A
04:BE4D   8   8   ORA #$80
04:BE4F   8   8   STA $27           ; Store the new value with the high bit set.
04:BE51   8   8   LDA #$15
04:BE53   8   8   JSL $00851E
04:BE57   8   8   BRA $04:BE65
```

### 04:BE59

Advance the owner phase.

```asm
; Source    M   X   Instruction       Interpretation
04:BE59   8   8   LDA #$02
04:BE5B   8   8   STA $01           ; Select phase two. The caller will overwrite the cleared substep.
04:BE5D   8   8   STZ $02
04:BE5F   8   8   STZ $03
04:BE61   8   8   JSL $08DD02
04:BE65   8   8   JML $00D859       ; This camera call returns to the body after the long call.
```

### 29:9EAD

Request this specific projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
29:9EAD   8   8   LDA #$27          ; Store $27 then branch around the alternate ID.
29:9EAF   8   8   STA $0000
29:9EB2   8   8   BRA $29:9EB9
```

### 29:9EB4

Separate caller for ID $25.

```asm
; Source    M   X   Instruction       Interpretation
29:9EB4   8   8   LDA #$25          ; The adjacent selector shares the allocator but belongs to a different controller.
29:9EB6   8   8   STA $0000
```

### 29:9EB9

Find an available projectile.

```asm
; Source    M   X   Instruction       Interpretation
29:9EB9   8   8   JSL $00DB1C       ; JSL returns M8/X16 with X at a free slot only if Z is set.
```

### 29:9EBD

Commit a request or discard it when full.

```asm
; Source    M   X   Instruction       Interpretation
29:9EBD   8  16   BNE $29:9EDB      ; A full pool skips all writes. No deferred request is stored. Another attempt requires a further eligible owner update.
29:9EBF   8  16   INC $0000,X       ; Increment the cleared activation byte to one.
29:9EC2   8  16   LDA $0000
29:9EC5   8  16   STA $000A,X       ; Copy the pending ID. There is no initialization or test of a projectile parameter at +$0B here.
29:9EC8   8  16   LDA $38
29:9ECA   8  16   STA $0038,X       ; Copy just the low byte of +$38.
29:9ECD   8  16   JSL $08E2C9       ; Copy two more owner bytes and preserve M8/X16.
29:9ED1   8  16   REP #$20
29:9ED3  16  16   TDC
29:9ED4  16  16   STA $000C,X       ; Write the owner direct page address into the child. Its own handler never follows this word.
29:9ED7  16  16   JSL $08E2D4       ; Copy integer coordinates in M16/X16.
29:9EDB  16  16   SEP #$30          ; Both success in M16/X16 and failure in M8/X16 return through SEP to M8/X8.
29:9EDD   8   8   RTS
```

### 08:E2C9

Copy owner bytes to the selected projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:E2C9   8  16   LDA $11           ; D is the owner. Absolute indexed stores address the child through X.
08:E2CB   8  16   STA $0011,X
08:E2CE   8  16   LDA $18
08:E2D0   8  16   STA $0018,X
08:E2D3   8  16   RTL
```

### 08:E2D4

Copy the owner integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05           ; The fractional bytes at +$04 and +$07 are not copied. The clear path leaves those bytes intact.
08:E2D6  16  16   STA $0005,X
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X
08:E2DE  16  16   RTL
```

### 00:DB1C

Find the first free two-byte slot header.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Require both +$00 and +$01 to be zero. The scheduler tests only the first byte.
00:DB24  16  16   BEQ $00:DAFF
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Move forward by one $40-byte slot.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; End exclusive at $1518.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; On exhaustion return A equal to one and Z clear. Index registers remain wide.
00:DB35   8  16   RTL
```

### 00:DAFF

Return success from the free slot search.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets M and Z while preserving the 16-bit slot address in X.
00:DB01   8  16   RTL
```

### 80:D1C1

Scan type-three actors.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30          ; Force M8/X8 before loading each activation byte.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A mode change can move the rest of the scan to the restricted path.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8        ; The actor pool covers fifteen slots starting at $0D18 with stride $40.
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D1E3

Run the restricted actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D1E3   8   8   REP #$20
80:D1E5  16   8   LDA #$0D18
80:D1E8  16   8   TCD
80:D1E9  16   8   SEP #$30
80:D1EB   8   8   LDA $00
80:D1ED   8   8   BEQ $80:D1FE
80:D1EF   8   8   BPL $80:D1F6      ; A normal positive activation bypasses the owner controller.
80:D1F1   8   8   JSR $D21B         ; Negative activations enter after the integer snapshot.
80:D1F4   8   8   BRA $80:D1FE
```

### 80:D1F6

Check a positive actor for redraw.

```asm
; Source    M   X   Instruction       Interpretation
80:D1F6   8   8   LDA $0E           ; This branch does not execute the owner request logic.
80:D1F8   8   8   BPL $80:D1FE
80:D1FA   8   8   JSL $00D834
80:D1FE   8   8   LDA $1F27
80:D201   8   8   BEQ $80:D1D0
80:D203   8   8   REP #$21
80:D205  16   8   TDC
80:D206  16   8   ADC #$0040
80:D209  16   8   CMP #$10D8
80:D20C  16   8   BCC $80:D1E8
80:D20E  16   8   SEP #$30
80:D210   8   8   RTS
```

### 00:DAE5

Find a free carrier or body record.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; This is the same leading-word test as the projectile allocator, over the distinct actor range. Success shares $00:DAFF.
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01
00:DAFE   8  16   RTL
```

### 04:BE0B

Position the owner in the selected room.

```asm
; Source    M   X   Instruction       Interpretation
04:BE0B  16   8   TDC
04:BE0C  16   8   STA $1F1F         ; Store the owner D in the global word.
04:BE0F  16   8   LDA $1FAD
04:BE12  16   8   AND #$00FF
04:BE15  16   8   ASL A             ; Four bytes per stage, integer X followed by integer Y.
04:BE16  16   8   ASL A
04:BE17  16   8   TAX
04:BE18  16   8   LDA $CF71,X
04:BE1B  16   8   STA $1E6E
04:BE1E  16   8   STA $1E70
04:BE21  16   8   CLC
04:BE22  16   8   ADC #$00D0
04:BE25  16   8   STA $05           ; Start the body 208 pixels to the right of the room reference.
04:BE27  16   8   LDA $CF73,X
04:BE2A  16   8   STA $1E78
04:BE2D  16   8   STA $1E7E
04:BE30  16   8   STA $08
04:BE32  16   8   STZ $1A
04:BE34  16   8   STZ $1C
04:BE36  16   8   LDA #$0040
04:BE39  16   8   STA $1E           ; The initial Y increment is 64 subpixels. The caller then sets the starting speed.
04:BE3B  16   8   RTL
```

### 00:D957

Apply the owner acceleration before motion.

```asm
; Source    M   X   Instruction       Interpretation
00:D957   8   8   PHP               ; This variant adds the vertical increment. Both paths share the position writer and restore the incoming widths.
00:D958   8   8   REP #$20
00:D95A  16   8   CLC
00:D95B  16   8   LDA $1E
00:D95D  16   8   AND #$00FF
00:D960  16   8   ADC $1C
00:D962  16   8   STA $1C
00:D964  16   8   SEC
00:D965  16   8   LDA $1F
00:D967  16   8   AND #$00FF
00:D96A  16   8   SBC $1A
00:D96C  16   8   EOR #$FFFF
00:D96F  16   8   INC A
00:D970  16   8   STA $1A
00:D972  16   8   BRA $00:D9B0
```

### 29:9E54

Request the companion during introduction setup.

```asm
; Source    M   X   Instruction       Interpretation
29:9E54   8   8   LDA #$02          ; Role two uses the actor pool. Failure does not prevent later projectile requests.
29:9E56   8   8   STA $0000
29:9E59   8   8   JSL $00DAE5
```

### 29:9E5D

Link a successfully allocated companion.

```asm
; Source    M   X   Instruction       Interpretation
29:9E5D   8  16   BNE $29:9E78
29:9E5F   8  16   INC $0000,X
29:9E62   8  16   LDA #$56
29:9E64   8  16   STA $000A,X
29:9E67   8  16   LDA $0000
29:9E6A   8  16   STA $000B,X       ; Select role two of actor $56 while leaving the body role untouched.
29:9E6D   8  16   REP #$20
29:9E6F  16  16   TDC
29:9E70  16  16   STA $000C,X       ; Child +$0C gets owner D.
29:9E73  16  16   LDA $0C
29:9E75  16  16   STA $003A,X
29:9E78  16  16   SEP #$30          ; Normalize both possible input widths before returning.
29:9E7A   8   8   RTS
```

### 08:C690

Set the pose and publish the frame flags.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP               ; Preserve input status and data bank for return.
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A             ; Use the low byte of +$16 to index a three-byte directory.
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF        ; The selector uses just the low input byte.
08:C6BB  16  16   ASL A
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read the selected relative word from the active bank.
08:C6BF  16  16   ADC $14
08:C6C1  16  16   STA $14
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; The owner later tests this frame flag byte before calling the advance routine.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; The caller resumes with byte accumulator and indices.
```

### 08:C6DA

Return from the selector service.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; The restored status is M8/X8 for these callers.
```

### 08:D752

Test the moving projectile for contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27           ; Zero +$27 disables contact.
08:D756   8  16   BEQ $08:D7D0
08:D758   8  16   LDA $0E           ; The gate still describes the prior visibility decision.
08:D75A   8  16   BEQ $08:D795
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; Any nonzero global suppresses this test.
08:D761   8  16   LDA $0A62         ; Either player state byte routes to the alternate target.
08:D764   8  16   BNE $08:D777
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; Test against the player record. The overlap helper returns carry set for accepted geometry and restores X.
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963         ; Enter the ordinary damage path with M8/X16.
```

### 08:D7D0

Reject an inactive HP gate.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0   8  16   SEP #$30          ; Clear A and restore byte widths.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:D777

Try the alternate contact target.

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8         ; Require an active alternate record with its own hit gate clear.
08:D77A   8  16   BEQ $08:D795
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795
08:D781   8  16   LDX #$0CC8
08:D784   8  16   JSL $08D865
08:D788   8  16   BCC $08:D795      ; Reject a geometric miss.
08:D78A   8  16   LDA $0CD2
08:D78D   8  16   BEQ $08:D792      ; Zero target ID selects the directional reaction.
08:D78F   8  16   JMP $DA72
```

### 08:D792

Take the directional alternate path.

```asm
; Source    M   X   Instruction       Interpretation
08:D792   8  16   JMP $DA28         ; No Giga Crush charging on this branch.
```

### 08:D795

Return without applying contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; A zero result is ignored by the projectile.
08:D797   8   8   LDA #$00
08:D799   8   8   RTL
```

### 08:DA28

Apply alternate damage and horizontal reaction.

```asm
; Source    M   X   Instruction       Interpretation
08:DA28   8  16   LDA $26
08:DA2A   8  16   BMI $08:DA6F
08:DA2C   8  16   INC $0CF8
08:DA2F   8  16   LDA #$79
08:DA31   8  16   STA $0CEE
08:DA34   8  16   LDA #$00
08:DA36   8  16   LDY $05
08:DA38   8  16   CPY $0CCD
08:DA3B   8  16   BCC $08:DA3F      ; Compare integer X to choose the impulse sign.
08:DA3D   8  16   LDA #$40
08:DA3F   8  16   STA $0CFB
08:DA42   8  16   LDA $26
08:DA44   8  16   CMP #$08
08:DA46   8  16   BCC $08:DA4A      ; Limit the impulse magnitude to seven.
08:DA48   8  16   LDA #$07
08:DA4A   8  16   BIT $0CFB
08:DA4D   8  16   BVC $08:DA52
08:DA4F   8  16   EOR #$FF
08:DA51   8  16   INC A
08:DA52   8  16   STA $0D07         ; For this projectile the stored impulse is one or minus one.
08:DA55   8  16   LDA $0CEF
08:DA58   8  16   AND #$7F
08:DA5A   8  16   SEC
08:DA5B   8  16   SBC $26           ; Subtract one from the seven-bit HP. Clamp a negative result to zero.
08:DA5D   8  16   STA $0CEF
08:DA60   8  16   BPL $08:DA65
08:DA62   8  16   STZ $0CEF
08:DA65   8  16   LDA #$80
08:DA67   8  16   TSB $0CEF         ; Mark the HP byte and return A equal to one.
08:DA6A   8  16   SEP #$10
08:DA6C   8   8   LDA #$01
08:DA6E   8   8   RTL
```

### 08:DA6F

Reject negative damage on the directional path.

```asm
; Source    M   X   Instruction       Interpretation
08:DA6F   8  16   SEP #$90          ; This does not apply to the initialized value of one.
08:DA71   8   8   RTL
```

### 08:DA72

Apply alternate damage without the impulse.

```asm
; Source    M   X   Instruction       Interpretation
08:DA72   8  16   LDA $26
08:DA74   8  16   BMI $08:DA98
08:DA76   8  16   INC $0CF8         ; Set the alternate hit gate.
08:DA79   8  16   LDA #$79
08:DA7B   8  16   STA $0CEE
08:DA7E   8  16   LDA $0CEF
08:DA81   8  16   AND #$7F
08:DA83   8  16   SEC
08:DA84   8  16   SBC $26           ; Subtract the contact amount and clamp at zero.
08:DA86   8  16   STA $0CEF
08:DA89   8  16   BPL $08:DA8E
08:DA8B   8  16   STZ $0CEF
08:DA8E   8  16   LDA #$80
08:DA90   8  16   TSB $0CEF         ; Mark the updated HP.
08:DA93   8  16   SEP #$10
08:DA95   8   8   LDA #$01
08:DA97   8   8   RTL
```

### 08:DA98

Reject negative damage on the second alternate path.

```asm
; Source    M   X   Instruction       Interpretation
08:DA98   8  16   SEP #$90          ; Restore narrow indices.
08:DA9A   8   8   RTL
```

### 08:D95E

Report accepted geometry with nonpositive damage.

```asm
; Source    M   X   Instruction       Interpretation
08:D95E   8  16   SEP #$10          ; For a positive damage byte the next path instead reaches the meter test.
08:D960   8   8   LDA #$01
08:D962   8   8   RTL
```

### 08:D963

Process player damage and the equipped body meter.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26
08:D965   8  16   BEQ $08:D95E
08:D967   8  16   BMI $08:D95E
08:D969   8  16   INC $0A08         ; Latch the player hit and increment the state byte at $0A62.
08:D96C   8  16   INC $0A62
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D
08:D979   8  16   LDA $26
08:D97B   8  16   STA $0000         ; Keep the damage amount at scratch byte zero and initially clear the command state at byte one.
08:D97E   8  16   STZ $0001
08:D981   8  16   LDA $1FD0
08:D984   8  16   BIT #$04          ; The equipment mask is $04. When absent skip both conversion and mitigation.
08:D986   8  16   BEQ $08:D9CF
08:D988   8  16   REP #$20
08:D98A  16  16   TDC
08:D98B  16  16   CMP #$1318        ; Test D against the projectile base with no upper bound in this routine.
08:D98E  16  16   BCC $08:D9CA
08:D990  16  16   LDA $1FCA
08:D993  16  16   AND #$3FFF
08:D996  16  16   CMP #$1C00
08:D999  16  16   BCS $08:D9CA      ; Skip charging an already full meter.
08:D99B  16  16   INC $0001         ; This increment operates on a word starting at scratch byte one.
08:D99E  16  16   LDA $0A
08:D9A0  16  16   AND #$00FF        ; Mask the adjacent parameter byte out of the word load.
08:D9A3  16  16   ASL A
08:D9A4  16  16   TAY
08:D9A5  16  16   LDA $1FCA
08:D9A8  16  16   AND #$3FFF
08:D9AB  16  16   CLC
08:D9AC  16  16   ADC $B0E6,Y       ; Add the word selected by twice ID $27. DB=$06 gives $06:B134, whose $1C00 amount reaches the cap even from zero.
08:D9AF  16  16   CMP #$1C00
08:D9B2  16  16   BCC $08:D9C4
08:D9B4  16  16   DEC $0001
08:D9B7  16  16   DEC $0001         ; With the increment at $08:D99B the two word decrements leave scratch byte one negative on saturation.
08:D9BA  16  16   LDA #$0018
08:D9BD  16  16   JSL $008549       ; The command call saves and restores the M16/X16 status here.
08:D9C1  16  16   LDA #$1C00
08:D9C4  16  16   ORA #$C000
08:D9C7  16  16   STA $1FCA         ; Store $DC00 for a newly filled meter including both upper flags.
08:D9CA  16  16   SEP #$20
08:D9CC   8  16   JSR $DA15         ; Reduce the damage under the same equipment bit.
08:D9CF   8  16   LDA $0001
08:D9D2   8  16   BMI $08:D9E0      ; A just-filled meter skips the second command path.
08:D9D4   8  16   BEQ $08:D9DA
08:D9D6   8  16   LDA #$0E
08:D9D8   8  16   BRA $08:D9DC
```

### 08:D9DA

Apply ordinary player damage and choose direction.

```asm
; Source    M   X   Instruction       Interpretation
08:D9DA   8  16   LDA #$0D
08:D9DC   8  16   JSL $008549       ; The non-saturation command call here preserves M8/X16.
08:D9E0   8  16   LDA $09FF
08:D9E3   8  16   AND #$7F
08:D9E5   8  16   SEC
08:D9E6   8  16   SBC $0000         ; Subtract the mitigated or original damage from low seven HP bits.
08:D9E9   8  16   STA $09FF
08:D9EC   8  16   BEQ $08:D9F0
08:D9EE   8  16   BPL $08:D9FD
08:D9F0   8  16   STZ $09FF         ; Zero or negative takes the depleted response.
08:D9F3   8  16   LDA #$8C
08:D9F5   8  16   STA $0A7B
08:D9F8   8  16   LDA #$80
08:D9FA   8  16   TRB $0A7D
08:D9FD   8  16   LDA #$80
08:D9FF   8  16   TSB $09FF         ; Set the HP change flag.
08:DA02   8  16   LDA #$00
08:DA04   8  16   LDY $05
08:DA06   8  16   CPY $09DD
08:DA09   8  16   BCC $08:DA0D
08:DA0B   8  16   LDA #$40
08:DA0D   8  16   STA $0A41         ; The X comparison sets bit six when the projectile is at or right of the player.
08:DA10   8  16   SEP #$10          ; Return M8/X8 with A equal to one. The caller continues to the parity test.
08:DA12   8   8   LDA #$01
08:DA14   8   8   RTL
```

### 08:DA15

Reduce damage for body equipment.

```asm
; Source    M   X   Instruction       Interpretation
08:DA15   8  16   LDA $0000         ; One point remains one after the floor. For original damage six or more, another decrement follows the first.
08:DA18   8  16   DEC A
08:DA19   8  16   CMP #$01
08:DA1B   8  16   BCS $08:DA1F
08:DA1D   8  16   LDA #$01
08:DA1F   8  16   CMP #$05
08:DA21   8  16   BCC $08:DA24
08:DA23   8  16   DEC A
08:DA24   8  16   STA $0000
08:DA27   8  16   RTS
```

### 08:D865

Check for a source descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY               ; A null pointer in this projectile returns carry clear with the index registers restored.
08:D866   8  16   LDY $20
08:D868   8  16   BNE $08:D86D
08:D86A   8  16   PLY
08:D86B   8  16   CLC
08:D86C   8  16   RTL
```

### 08:D86D

Check for a target descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; Reject a missing player or alternate-target descriptor the same way.
08:D870   8  16   BNE $08:D875
08:D872   8  16   PLY
08:D873   8  16   CLC
08:D874   8  16   RTL
```

### 08:D875

Prepare both records for the overlap test.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX               ; Save the target slot index before reusing X as a descriptor pointer.
08:D878  16  16   LDA $0005,X
08:D87B  16  16   STA $0004         ; Scratch words $04 and $06 receive target integer coordinates.
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05
08:D886  16  16   STA $000C         ; Words $0C and $0E receive the source coordinates. Neither fraction participates.
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008         ; Target facing byte. The next pair stages the corresponding source byte.
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X       ; Y becomes the target descriptor, X the projectile descriptor. The indexed reads below use DB=$06.
08:D89E   8  16   LDX $20
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; D is now zero for scratch accesses.
```

### 08:D8A5

Compare centered horizontal extents.

```asm
; Source    M   X   Instruction       Interpretation
08:D8A5   8  16   LDA $0002,X
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Sum X half extents in byte A and zero-extend the result. The projectile contributes sixteen.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Repeat for the Y half extents.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21          ; Use word arithmetic with carry clear for the signed center differences.
08:D8BD  16  16   LDA $0000,Y
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00
08:D8CB  16  16   BIT $07           ; The high byte of this word is the target facing byte. Bit six negates its signed X offset.
08:D8CD  16  16   BVC $08:D8D3
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
08:D8D5  16  16   STZ $10
08:D8D7  16  16   LDA $0000,X
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08           ; Test source facing the same way. This projectile has a zero center offset.
08:D8E7  16  16   BVC $08:D8ED
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A           ; Source center minus target center. The next branch forms the absolute distance.
08:D8F5  16  16   BPL $08:D8FD
08:D8F7  16  16   DEC $10
08:D8F9  16  16   EOR #$FFFF
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Carry remains set for a distance equal to the sum of half widths.
08:D904  16  16   INC A
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Reject a separated pair before checking Y. The intervening result formatting preserves carry.
```

### 08:D913

Compare vertical extents and return overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D913  16  16   LDA $0001,Y       ; Read each signed Y offset without applying the X-facing reversal.
08:D916  16  16   AND #$00FF
08:D919  16  16   BIT #$0080
08:D91C  16  16   BEQ $08:D921
08:D91E  16  16   ORA #$FF00
08:D921  16  16   STA $0A
08:D923  16  16   STZ $10
08:D925  16  16   LDA $0001,X
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
08:D934  16  16   ADC $0E           ; Add the projectile Y offset to its integer position.
08:D936  16  16   SEC
08:D937  16  16   SBC $06
08:D939  16  16   SEC
08:D93A  16  16   SBC $0A           ; Subtract the target Y offset after its position.
08:D93C  16  16   BPL $08:D944
08:D93E  16  16   DEC $10
08:D940  16  16   EOR #$FFFF
08:D943  16  16   INC A
08:D944  16  16   STA $06
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Carry clear means vertical separation. A shared edge still passes.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; Keep carry through SEP and the stack restores. Both axes must pass for carry set.
08:D95A   8  16   PLD
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL               ; Return M8/X16 with the original D, X and Y.
```

## Sources

- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/development/player-armors.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp/Engine/NativeGigaCrush.cs`
- `XSharpShared/Engine/Players/X2/X2GigaCrushControl.cs`
- `XSharpShared/Engine/Players/X2/X2GigaCrushData.g.cs`
- `XSharp.Tests/PlayerGigaCrushTests.cs`

## Open questions

- The seven carrier placements are candidate encounters. The current Hunter assignment, free slots and owner frame flags determine actual requests. No timing, number of shots or encounter was measured. The separate fortress actor $61 is outside this path.
- While the projectile remains active without external writes, after n moving updates the displacement is -2n pixels in X and -8n(101-n) subpixels in Y before position wrapping. The rise peaks at 20400 subpixels on updates 50 and 51. A camera rejection or external cleanup can end the sequence earlier.
- XSharp.Bosses.X2 does not register this roaming owner in the reviewed module. Its roster document marks Serges missing. X2ActorDispatcher provides the matching eight-slot projectile range. Integration still needs to preserve the spawn delay, fractional coordinates, missed requests, contact order and restricted redraw behavior.
- XSharp Giga Crush data already contains 7168 at projectile index 39. NativeGigaCrush expects an X2 INativeProjectileContact carrying that projectile ID. The generic conversion and existing tests do not establish that the roaming owner emits this child or that collision timing matches.
- The overlap helper compares integer coordinates, including equal edges. Target descriptor selection, unrelated owner battle steps, global cleanup and all other writers of shared counters lie outside this listing.
