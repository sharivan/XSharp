# X2 — Agile Flyer projectile $2A, paired split and tracked horizontal routes

X2 USA. The $1318 projectile pool has no direct placement family. The verified parent is type 3 ID $59 at stage $0B record 104 (3200,3200), parameter zero. Its side actors request role zero. A program marker then requests two opposed children. The first free slot can go to the rising child even if the falling child fails. The body separately tries six horizontal projectiles. In each of eight random lists the first five are ordinary and only the sixth is tracked. The tracked route passes its endpoint and speed to type 3 actor $5D through a shared signal. The eight routes reach their X targets after 20, 22, 20, 22, 22, 24, 22 and 24 steps respectively. The normal projectile sweep at $80:CED4 precedes actors at $80:CEEE, so body requests wait until a later sweep. A split into a higher slot can run in the same sweep.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current slot direct page | +$00 | 1 | Nonzero occupancy. Restricted updates require bit seven. | `80:D162`, `80:D184`, `15:F839` |
| Current slot direct page | +$01 | 1 | Even state zero initializes, two runs and four releases. | `29:CCE3`, `29:CD6B`, `29:CE33`, `29:CECC` |
| Current slot direct page | +$02 | 1 | Role four terrain state zero falls and two travels horizontally. | `29:CDE9`, `29:CE1D` |
| Current slot direct page | +$05 | 2 | Whole X. Spawners retain the fractional byte at +$04. | `15:F85C`, `29:CD98`, `29:CE61` |
| Current slot direct page | +$08 | 2 | Whole Y. Horizontal roles subtract a table height from the shared base. | `15:F861`, `29:CE6A` |
| Current slot direct page | +$0A | 1 | Projectile ID $2A, independent of type 3 actor ID. | `80:D1BA`, `15:F83E`, `29:CD44` |
| Current slot direct page | +$0B | 1 | Even role offsets zero, two, four and six select the four projectile routes. | `29:CCD6`, `15:F844`, `29:CD4A` |
| Current slot direct page | +$0E | 1 | The dispatcher clears bit 7. Remaining flags gate contact before camera processing. | `80:D1B8`, `29:CDEE`, `29:CDF2` |
| Current slot direct page | +$0F | 1 | Program marker. Bit 7 after advancement requests the split. | `29:CD1C` |
| Current slot direct page | +$11 | 1 | Attributes inherited minus two. Bit 6 selects lateral direction. The carrier adds two back. | `15:F855`, `29:CCFA`, `29:CE42` |
| Current slot direct page | +$12 | 1 | Camera priority offset zero, two or four by role. | `29:CCEE`, `29:CD78`, `29:CE46` |
| Current slot direct page | +$16 | 1 | Inherited program group used with sequences eight, nine or ten. | `15:F84E`, `29:CD54` |
| Current slot direct page | +$18 | 1 | Resource byte inherited across both spawn paths. | `15:F849`, `29:CD4F` |
| Current slot direct page | +$1A | 2 | Signed 8.8 X speed, zero on vertical legs. | `29:CD9A`, `29:CE15`, `29:CE73` |
| Current slot direct page | +$1C | 2 | Signed 8.8 upward speed subtracted by the motion service. | `29:CDA8`, `29:CE17`, `29:CE7A` |
| Current slot direct page | +$20 | 2 | Contact descriptor word for the paired children. | `29:CD89` |
| Current slot direct page | +$22 | 4 | Prior whole X and Y for terrain processing. | `80:D1AE`, `80:D1B2` |
| Current slot direct page | +$26 | 1 | Contact damage. Two on the paired children and one on other roles. | `29:CCF2`, `29:CD7C`, `29:CE4A` |
| Current slot direct page | +$27 | 1 | Health byte initialized to the same value as contact damage. | `29:CCF4`, `29:CD7E`, `29:CE4C` |
| Current slot direct page | +$28 | 1 | Response row cleared on each initialization. | `29:CCF8`, `29:CD82`, `29:CE50` |
| Current slot direct page | +$2B | 1 | Terrain bits 0 and 1 denote side contact, bit 2 support. | `29:CE03`, `29:CE24` |
| Current slot direct page | +$30 | 1 | Suppression byte cleared by all three initializers. | `29:CCF6`, `29:CD80`, `29:CE4E` |
| Current slot direct page | +$37 | 1 | Role six route. Bit 7 enables tracked arrival, low bits choose an eight-byte motion row. | `15:F470`, `29:CE52`, `29:CE8E` |
| Current slot direct page | +$38 | 2 | Role six target X. Its high byte aliases the counter used by role four. | `29:CE78`, `29:CEAE` |
| Current slot direct page | +$39 | 1 | Role four periodic counter, initially one then ten. | `29:CDB8`, `29:CDD1`, `29:CDD7` |
| Agile Flyer body or linked shooter | +$39 | 4 | Body links to the two shooter slots. | `15:F0EC`, `15:F0F3`, `15:F569` |
| Agile Flyer body or linked shooter | +$3D | 2 | Shooter back-reference to its body. | `15:F561` |
| Shared low WRAM | $1F53 | 2 | Separate shooter command bytes. Two requests the approach, four acknowledges completion. | `15:F21B`, `15:F21E`, `15:F6DC`, `15:F6E0` |
| Shared low WRAM | $1F55 | 2 | Shared Y base $0CB0. | `15:F0D3`, `29:CE63` |
| Shared low WRAM | $1F57 | 1 | Receiver writes one when ready. Tracked arrival clears it. Receiver cleanup writes $FF. | `29:B5FD`, `29:CEB4`, `29:B6D7`, `15:F49D` |
| Shared low WRAM | $1F58 | 6 | Three words for tracked integer X, integer Y and signed horizontal speed. | `29:CEBB`, `29:CEC0`, `29:CEC5`, `29:B625`, `29:B62E`, `29:B61C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Snapshot and dispatch a normal record. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Dispatch a permitted restricted record. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Run the restricted camera-only pass. |
| `80:FC40` | `17 FE` | `80` | `80:FE17` | `80:D225` | Enter the Agile Flyer family. Table byte offset $8000B2. |
| `80:FC48` | `2B FE` | `80` | `80:FE2B` | `80:D225` | Call the separate receiver. Table byte offset $8000BA. |
| `15:F005` | `0B F0` | `15` | `15:F00B` | `15:F002` | Dispatch the body state. Table byte offset $150000. |
| `15:F007` | `F2 F5` | `15` | `15:F5F2` | `15:F002` | Dispatch the linked shooters. Table byte offset $150002. |
| `15:F009` | `F2 F5` | `15` | `15:F5F2` | `15:F002` | Dispatch the linked shooters. Table byte offset $150004. |
| `15:F010` | `18 F0` | `15` | `15:F018` | `15:F00D` | Select a setup phase. Table byte offset $150000. |
| `15:F012` | `72 F1` | `15` | `15:F172` | `15:F00D` | Select the current combat action. Table byte offset $150002. |
| `15:F021` | `C4 F0` | `15` | `15:F0C4` | `15:F01A` | Establish the origin for horizontal projectiles. Table byte offset $150004. |
| `15:F1B4` | `15 F2` | `15` | `15:F215` | `15:F1A6` | Order both shooters to approach. Table byte offset $150004. |
| `15:F1BC` | `17 F4` | `15` | `15:F417` | `15:F1A6` | Select the six-shot attack phase. Table byte offset $15000C. |
| `15:F41C` | `22 F4` | `15` | `15:F422` | `15:F419` | Begin by requesting the separate receiver. Table byte offset $150000. |
| `15:F41E` | `3E F4` | `15` | `15:F43E` | `15:F419` | Select six routes with one shared random draw. Table byte offset $150002. |
| `15:F420` | `99 F4` | `15` | `15:F499` | `15:F419` | Poll receiver completion on the body timer. Table byte offset $150004. |
| `15:F5F9` | `2F F6` | `15` | `15:F62F` | `15:F5F4` | Select one of two command bytes. Table byte offset $150002. |
| `15:F651` | `5B F6` | `15` | `15:F65B` | `15:F640` | Idle or hidden shooter. Table byte offset $150000. |
| `15:F653` | `60 F6` | `15` | `15:F660` | `15:F640` | Dispatch the shooter movement phase. Table byte offset $150002. |
| `15:F66D` | `71 F6` | `15` | `15:F671` | `15:F665` | Start the horizontal approach. Table byte offset $150000. |
| `15:F66F` | `96 F6` | `15` | `15:F696` | `15:F665` | Compare position every fourth movement. Table byte offset $150002. |
| `29:B5A8` | `AE B5` | `29` | `29:B5AE` | `29:B5A5` | Choose receiver setup. Table byte offset $290000. |
| `29:B5AA` | `07 B6` | `29` | `29:B607` | `29:B5A5` | Select the receiver action. Table byte offset $290002. |
| `29:B5AC` | `D5 B6` | `29` | `29:B6D5` | `29:B5A5` | Signal completion on release. Table byte offset $290004. |
| `29:B5B9` | `F7 B5` | `29` | `29:B5F7` | `29:B5B0` | Announce readiness once the delay is zero. Table byte offset $290002. |
| `29:B60C` | `12 B6` | `29` | `29:B612` | `29:B609` | Consume the tracked route result. Table byte offset $290000. |
| `15:F46E` | `CD D9` | `06` | `06:D9CD` | `15:F46D` | Eight lists of six route bytes indexed by word Y. DB $06 assumed. |
| `29:CE5F` | `97 E1` | `06` | `06:E197` | `29:CE5E` | Integer starting X for each eight-byte route. DB $06 assumed. |
| `29:CE68` | `99 E1` | `06` | `06:E199` | `29:CE67` | Height above the shared base. DB $06 assumed. |
| `29:CE6D` | `9B E1` | `06` | `06:E19B` | `29:CE6C` | Signed 8.8 speed. DB $06 assumed. |
| `29:CE76` | `9D E1` | `06` | `06:E19D` | `29:CE75` | Tracked X destination. DB $06 assumed. |
| `29:CCDB` | `E3 CC` | `29` | `29:CCE3` | `29:CCD8` | Source. Program-bank word at byte offset $00. |
| `29:CCDD` | `6B CD` | `29` | `29:CD6B` | `29:CCD8` | Rising child. Program-bank word at byte offset $02. |
| `29:CCDF` | `6B CD` | `29` | `29:CD6B` | `29:CCD8` | Falling child. Program-bank word at byte offset $04. |
| `29:CCE1` | `33 CE` | `29` | `29:CE33` | `29:CCD8` | Horizontal carrier. Program-bank word at byte offset $06. |
| `29:CCE8` | `EE CC` | `29` | `29:CCEE` | `29:CCE5` | Source setup. Program-bank word at byte offset $00. |
| `29:CCEA` | `18 CD` | `29` | `29:CD18` | `29:CCE5` | Program marker and split. Program-bank word at byte offset $02. |
| `29:CCEC` | `32 CD` | `29` | `29:CD32` | `29:CCE5` | Release. Program-bank word at byte offset $04. |
| `29:CD70` | `76 CD` | `29` | `29:CD76` | `29:CD6D` | Moving child setup. Program-bank word at byte offset $00. |
| `29:CD72` | `C1 CD` | `29` | `29:CDC1` | `29:CD6D` | Movement and contact. Program-bank word at byte offset $02. |
| `29:CD74` | `32 CD` | `29` | `29:CD32` | `29:CD6D` | Release. Program-bank word at byte offset $04. |
| `29:CDFB` | `FF CD` | `29` | `29:CDFF` | `29:CDEB` | Wait for floor. Program-bank word at byte offset $00. |
| `29:CDFD` | `20 CE` | `29` | `29:CE20` | `29:CDEB` | Follow floor until blocked or unsupported. Program-bank word at byte offset $02. |
| `29:CE38` | `3E CE` | `29` | `29:CE3E` | `29:CE35` | Carrier setup. Program-bank word at byte offset $00. |
| `29:CE3A` | `8E CE` | `29` | `29:CE8E` | `29:CE35` | Horizontal step. Program-bank word at byte offset $02. |
| `29:CE3C` | `32 CD` | `29` | `29:CD32` | `29:CE35` | Release. Program-bank word at byte offset $04. |
| `29:CD87` | `8D E1` | `06` | `06:E18D` | `29:CD86` | The immediate descriptor word saved at +$20 resolves through assumed gameplay DB $06. Both signed offsets are zero and both half extents are nine. |
| `29:CD10` | `90 C6 08` | encoded | `08:C690` | `29:CD0F` | Initialize sequence eight in the inherited group. Status and data bank are restored by $08:C6D8..C6DA. |
| `29:CD19` | `73 C6 08` | encoded | `08:C673` | `29:CD18` | Step the program before checking its marker. |
| `29:CD23` | `36 CD` | `29` | `29:CD36` | `29:CD22` | Request role two first. |
| `29:CD28` | `36 CD` | `29` | `29:CD36` | `29:CD27` | Request role four even if the first allocation failed. |
| `29:CD2F` | `59 D8 00` | encoded | `00:D859` | `29:CD2E` | The source still submits to the camera on the marker update. |
| `29:CD33` | `67 DB 00` | encoded | `00:DB67` | `29:CD32` | Tail-call the common weapon and projectile release helper. No marker is rearmed. |
| `29:CD3A` | `1C DB 00` | encoded | `00:DB1C` | `29:CD39` | $00:DB1C searches the first free word and returns M8/X16 on success or failure. |
| `29:CDB3` | `90 C6 08` | encoded | `08:C690` | `29:CDB2` | Initialize sequence nine. |
| `29:CDC2` | `13 D8 00` | encoded | `00:D813` | `29:CDC1` | The wide camera test returns byte A and preserves visibility carry across SEP. |
| `29:CDC8` | `73 C6 08` | encoded | `08:C673` | `29:CDC7` | Advance the program before the periodic counter and movement. |
| `29:CDDC` | `1E 85 00` | encoded | `00:851E` | `29:CDDB` | Post a cue request with status and indexes saved. |
| `29:CDE0` | `AF D9 00` | encoded | `00:D9AF` | `29:CDDF` | $00:D9AF adds signed X speed and subtracts signed Y speed from the fixed-point coordinates. PLP restores byte widths. |
| `29:CDEF` | `52 D7 08` | encoded | `08:D752` | `29:CDEE` | $08:D752 checks the remaining flags after bit 7 cleared. Its exits restore M8/X8. It can process contact even when terrain just requested release. |
| `29:CDF3` | `59 D8 00` | encoded | `00:D859` | `29:CDF2` | Tail-call the narrow camera test and return to the bridge. |
| `29:CE00` | `5E CD 08` | encoded | `08:CD5E` | `29:CDFF` | The resolver at $08:CD5E saves status and direct page, clears +$2B with a valid descriptor and recomputes contacts. |
| `29:CE21` | `5E CD 08` | encoded | `08:CD5E` | `29:CE20` | Recompute terrain contacts after the horizontal step. |
| `29:CE84` | `90 C6 08` | encoded | `08:C690` | `29:CE83` | Use the inherited group and sequence ten. |
| `29:CE93` | `13 D8 00` | encoded | `00:D813` | `29:CE92` | Untracked records test distance before advancing. |
| `29:CE99` | `73 C6 08` | encoded | `08:C673` | `29:CE98` | Advance the program. |
| `29:CE9D` | `AF D9 00` | encoded | `00:D9AF` | `29:CE9C` | Apply horizontal motion. |
| `29:CEA3` | `73 C6 08` | encoded | `08:C673` | `29:CEA2` | Tracked roles advance without a wide distance rejection. |
| `29:CEA7` | `AF D9 00` | encoded | `00:D9AF` | `29:CEA6` | Apply one fixed-point motion step. |
| `29:CECF` | `59 D8 00` | encoded | `00:D859` | `29:CECE` | All active role-six paths use the narrow camera test. This branch never invokes the paired child player check. |
| `80:FE18` | `00 F0 15` | encoded | `15:F000` | `80:FE17` | Type 3 ID $59 enters bank $15. |
| `15:F0EA` | `47 F5` | `15` | `15:F547` | `15:F0E9` | Allocate type 3 role two. The helper returns a word index. |
| `15:F0F1` | `47 F5` | `15` | `15:F547` | `15:F0F0` | Request role four. |
| `15:F54B` | `E5 DA 00` | encoded | `00:DAE5` | `15:F54A` | Type 3 search returns M8/X16. First caller has byte X, second has word X. |
| `15:F426` | `E5 DA 00` | encoded | `00:DAE5` | `15:F425` | Search type 3 slots. Return with X16. |
| `15:F444` | `42 CB 08` | encoded | `08:CB42` | `15:F443` | The random generator preserves M8/X8. |
| `15:F463` | `30 F8` | `15` | `15:F830` | `15:F462` | Request role six. The allocator replaces X even on failure. |
| `15:F4A8` | `13 F5` | `15` | `15:F513` | `15:F4A7` | Reload eight and choose another body speed. |
| `15:F4AB` | `AF D9 00` | encoded | `00:D9AF` | `15:F4AA` | Integrate body position. |
| `15:F64E` | `59 D8 00` | encoded | `00:D859` | `15:F64D` | Only submit a visible shooter. |
| `15:F661` | `67 F8` | `15` | `15:F867` | `15:F660` | Run the shared contact helper. |
| `15:F676` | `90 C6 08` | encoded | `08:C690` | `15:F675` | Start sequence zero. |
| `15:F697` | `AF D9 00` | encoded | `00:D9AF` | `15:F696` | Move before testing. |
| `15:F6BB` | `90 C6 08` | encoded | `08:C690` | `15:F6BA` | On a miss, increment the selector and reinitialize the program. |
| `15:F6C2` | `30 F8` | `15` | `15:F830` | `15:F6C1` | Request one source projectile. Both outcomes return M8/X16. |
| `15:F6C9` | `87 DF 08` | encoded | `08:DF87` | `15:F6C8` | Request a shared transition. |
| `15:F6CF` | `1E 85 00` | encoded | `00:851E` | `15:F6CE` | Post a cue. |
| `15:F834` | `1C DB 00` | encoded | `00:DB1C` | `15:F833` | Scan the hostile projectile pool. Both outcomes return M8/X16. |
| `15:F224` | `67 F5` | `15` | `15:F567` | `15:F223` | Place both linked actors relative to the body. |
| `80:FE2C` | `A3 B5 29` | encoded | `29:B5A3` | `80:FE2B` | Type 3 selector $5D enters $29:B5A3. |
| `29:B6DB` | `5C DB 00` | encoded | `00:DB5C` | `29:B6DA` | Release the type 3 record. |
| `80:FA8B` | `6A FB` | `80` | `80:FB6A` | `80:D1BE` | Two-byte entry for selector $2A at $FA37 plus twice the ID. The target is in program bank $80. |
| `80:FB6B` | `D6 CC 29` | encoded | `29:CCD6` | `80:FB6A` | The bridge uses a 24-bit program address. The local RTS consumes the caller return after the handler returns long. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Visit the eight hostile projectile records in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20          ; Set word A before loading the first direct-page address.
80:D15C  16   8   LDA #$1318        ; Start at $1318.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30          ; Set both widths to byte mode before reading occupancy.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; A zero status skips the controller.
80:D166   8   8   JSR $D1AA         ; Snapshot whole coordinates before selecting the handler.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A newly nonzero restriction flag switches the stride path.
80:D16E   8   8   REP #$21          ; Clear carry and set word A to add to direct page.
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Loop below $1518, exclusive.
80:D179  16   8   SEP #$30          ; Normalize both widths on exit.
80:D17B   8   8   RTS
```

### 80:D17C

Use restricted projectile scheduling.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318        ; Install the same first record.
80:D181  16   8   TCD
80:D182  16   8   SEP #$30          ; Narrow both registers before the status test.
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip an empty slot.
80:D188   8   8   BPL $80:D18F      ; Only a negative status runs the controller in this pass.
80:D18A   8   8   JSR $D1B4         ; Enter dispatch without refreshing the position snapshot.
80:D18D   8   8   BRA $80:D197      ; Advance after the controller returns.
```

### 80:D18F

Handle the camera-only case and advance the restricted sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Skip records lacking a high camera flag.
80:D193   8   8   JSL $00D859       ; Call only the camera service for a positive status with the prior flag set.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; A cleared restriction byte restores normal iteration.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040        ; Use the same $40-byte stride as the normal pass.
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Loop below $1518.
80:D1A7  16   8   SEP #$30          ; Return in M8/X8.
80:D1A9   8   8   RTS
```

### 80:D1AA

Save the prior whole coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20          ; Widen A without changing X.
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save integer X in the slot.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save integer Y in the slot.
```

### 80:D1B4

Index the hostile projectile table.

```asm
; Source    M   X   Instruction       Interpretation
80:D1B4  16   8   SEP #$20          ; Normal entry has M16, restricted M8. Both proceed with M8/X8.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear the high camera flag before the controller starts.
80:D1BA   8   8   LDA $0A           ; Load the projectile selector byte from +$0A.
80:D1BC   8   8   ASL A             ; Double to select a word.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Jump through the program-bank table. ID $2A uses the word at $80:FA8B. The earlier short call left the return address on the stack.
```

### 80:FB6A

Bridge to the bank $29 handler.

```asm
; Source    M   X   Instruction       Interpretation
80:FB6A   8   8   JSL $29CCD6       ; The long address includes the bank byte at $80:FB6D. The handler inherits the projectile direct page.
80:FB6E   8   8   RTS               ; Return to the normal or restricted iterator after the long return.
```

### 29:CCD6

Choose the projectile role.

```asm
; Source    M   X   Instruction       Interpretation
29:CCD6   8   8   LDX $0B           ; Read +$0B directly as a byte offset. No doubling, masking or range clamp is present.
29:CCD8   8   8   JMP ($CCDB,X)     ; Four bank $29 words begin at $CCDB. Role offsets two and four alias one routine.
```

### 29:CCE3

Choose the state of role zero.

```asm
; Source    M   X   Instruction       Interpretation
29:CCE3   8   8   LDX $01           ; The main-state byte is already scaled.
29:CCE5   8   8   JMP ($CCE8,X)     ; Offsets zero, two and four select setup, marker polling and release.
```

### 29:CCEE

Initialize the source projectile.

```asm
; Source    M   X   Instruction       Interpretation
29:CCEE   8   8   STZ $12           ; Use priority offset zero.
29:CCF0   8   8   LDA #$01
29:CCF2   8   8   STA $26           ; Set contact damage to one.
29:CCF4   8   8   STA $27           ; Set the health byte to one.
29:CCF6   8   8   STZ $30           ; Clear suppression.
29:CCF8   8   8   STZ $28           ; Clear the response row.
29:CCFA   8   8   BIT $11           ; Read attribute bit 6 into overflow.
29:CCFC   8   8   REP #$20          ; Widen A while preserving overflow.
```

### 29:CCFE

Place the source four pixels toward its facing side.

```asm
; Source    M   X   Instruction       Interpretation
29:CCFE  16   8   LDA #$0004
29:CD01  16   8   BVS $29:CD06      ; Keep positive four for bit 6 set.
29:CD03  16   8   LDA #$FFFC        ; Otherwise choose negative four.
29:CD06  16   8   CLC
29:CD07  16   8   ADC $05
29:CD09  16   8   STA $05           ; Replace integer X only.
29:CD0B  16   8   SEP #$20          ; Restore byte A.
```

### 29:CD0D

Start the source program.

```asm
; Source    M   X   Instruction       Interpretation
29:CD0D   8   8   LDA #$08
29:CD0F   8   8   JSL $08C690       ; Initialize sequence eight in the inherited group. Status and data bank are restored by $08:C6D8..C6DA.
29:CD13   8   8   LDA #$02
29:CD15   8   8   STA $01           ; Set state two. The first marker poll is a later update.
29:CD17   8   8   RTL
```

### 29:CD18

Wait for the marker and try two independent child requests.

```asm
; Source    M   X   Instruction       Interpretation
29:CD18   8   8   JSL $08C673       ; Step the program before checking its marker.
29:CD1C   8   8   LDA $0F
29:CD1E   8   8   BPL $29:CD2E      ; A clear high bit bypasses both allocation attempts.
29:CD20   8   8   LDA #$02
29:CD22   8   8   JSR $CD36         ; Request role two first.
29:CD25   8   8   LDA #$04
29:CD27   8   8   JSR $CD36         ; Request role four even if the first allocation failed.
29:CD2A   8   8   LDA #$04
29:CD2C   8   8   STA $01           ; Schedule release regardless of how many requests succeeded.
29:CD2E   8   8   JML $00D859       ; The source still submits to the camera on the marker update.
```

### 29:CD32

Release any of the four roles.

```asm
; Source    M   X   Instruction       Interpretation
29:CD32   8   8   JML $00DB67       ; Tail-call the common weapon and projectile release helper. No marker is rearmed.
```

### 29:CD36

Request another slot in the same pool.

```asm
; Source    M   X   Instruction       Interpretation
29:CD36   8   8   STA $0000         ; Preserve the requested role in absolute scratch, outside the slot.
29:CD39   8   8   JSL $00DB1C       ; $00:DB1C searches the first free word and returns M8/X16 on success or failure.
```

### 29:CD3D

Initialize the child only on success.

```asm
; Source    M   X   Instruction       Interpretation
29:CD3D   8  16   BNE $29:CD68      ; Exhaustion skips every child write.
29:CD3F   8  16   INC $0000,X       ; Increment low status only. The free word also guarantees main state zero.
29:CD42   8  16   LDA #$2A
29:CD44   8  16   STA $000A,X       ; Use the same hostile selector $2A.
29:CD47   8  16   LDA $0000
29:CD4A   8  16   STA $000B,X       ; Copy the requested role byte into +$0B.
29:CD4D   8  16   LDA $18
29:CD4F   8  16   STA $0018,X       ; Inherit resource mapping.
29:CD52   8  16   LDA $16
29:CD54   8  16   STA $0016,X       ; Inherit program group.
29:CD57   8  16   LDA $11
29:CD59   8  16   STA $0011,X       ; Inherit the attribute byte, including bit 6.
29:CD5C   8  16   REP #$20          ; Use word stores for the whole coordinates.
```

### 29:CD5E

Copy the adjusted source position.

```asm
; Source    M   X   Instruction       Interpretation
29:CD5E  16  16   LDA $05
29:CD60  16  16   STA $0005,X       ; Copy integer X after the four-pixel source displacement.
29:CD63  16  16   LDA $08
29:CD65  16  16   STA $0008,X       ; Copy integer Y. Neither fraction nor a parent pointer is written.
```

### 29:CD68

Finish one child attempt.

```asm
; Source    M   X   Instruction       Interpretation
29:CD68  16  16   SEP #$30          ; Failure enters with M8/X16, success with M16/X16. Normalize both to byte width.
29:CD6A   8   8   RTS               ; The caller does not test the result.
```

### 29:CD6B

Dispatch the paired children.

```asm
; Source    M   X   Instruction       Interpretation
29:CD6B   8   8   LDX $01           ; Roles two and four share these state words.
29:CD6D   8   8   JMP ($CD70,X)     ; Use the even byte in +$01 directly.
```

### 29:CD76

Initialize the two moving children.

```asm
; Source    M   X   Instruction       Interpretation
29:CD76   8   8   LDA #$02
29:CD78   8   8   STA $12           ; Select camera priority offset two.
29:CD7A   8   8   LDA #$02
29:CD7C   8   8   STA $26           ; Set player contact damage to two.
29:CD7E   8   8   STA $27           ; Set health to two.
29:CD80   8   8   STZ $30           ; Clear suppression.
29:CD82   8   8   STZ $28           ; Reset the response row.
29:CD84   8   8   REP #$20          ; Widen A while keeping byte X.
```

### 29:CD86

Set the descriptor, signed X shift and vertical speed.

```asm
; Source    M   X   Instruction       Interpretation
29:CD86  16   8   LDA #$E18D
29:CD89  16   8   STA $20           ; Install the contact descriptor word $E18D.
29:CD8B  16   8   LDA #$FFFA
29:CD8E  16   8   BIT $10           ; Word BIT at +$10 takes overflow from bit 6 of the high byte at +$11.
29:CD90  16   8   BVS $29:CD95      ; Keep -6 for bit 6 set, otherwise use +6.
29:CD92  16   8   LDA #$0006
29:CD95  16   8   CLC
29:CD96  16   8   ADC $05
29:CD98  16   8   STA $05           ; Add to the adjusted source X. The source and child shifts together are -2 with bit 6 set or +2 with it clear.
29:CD9A  16   8   STZ $1A           ; Initialize zero horizontal speed.
29:CD9C  16   8   LDA #$0380
29:CD9F  16   8   LDX $0B           ; X is still eight bits. Read only the role.
29:CDA1  16   8   CPX #$02
29:CDA3  16   8   BEQ $29:CDA8      ; Role two keeps the upward velocity $0380.
29:CDA5  16   8   LDA #$FC80        ; Role four takes $FC80, a negative upward velocity.
29:CDA8  16   8   STA $1C           ; The signed 8.8 speed is 3.5 pixels per update in opposite directions.
29:CDAA  16   8   SEP #$20          ; Restore byte A.
```

### 29:CDAC

Select the moving program and reset the secondary state.

```asm
; Source    M   X   Instruction       Interpretation
29:CDAC   8   8   STZ $1F           ; Clear +$1F and +$1E individually.
29:CDAE   8   8   STZ $1E
29:CDB0   8   8   LDA #$09
29:CDB2   8   8   JSL $08C690       ; Initialize sequence nine.
29:CDB6   8   8   LDA #$01
29:CDB8   8   8   STA $39           ; Set the periodic counter to one.
29:CDBA   8   8   LDA #$02
29:CDBC   8   8   STA $01           ; Set main state two.
29:CDBE   8   8   STZ $02           ; Start the terrain branch at offset zero.
29:CDC0   8   8   RTL               ; The first movement occurs on a later admitted call.
```

### 29:CDC1

Check distance, advance the program, step and optionally resolve terrain.

```asm
; Source    M   X   Instruction       Interpretation
29:CDC1   8   8   JSL $00D813       ; The wide camera test returns byte A and preserves visibility carry across SEP.
29:CDC5   8   8   BCS $29:CDF6      ; A rejected position schedules release before advancing or testing player contact.
29:CDC7   8   8   JSL $08C673       ; Advance the program before the periodic counter and movement.
29:CDCB   8   8   LDA $0B
29:CDCD   8   8   CMP #$02
29:CDCF   8   8   BEQ $29:CDDF      ; Role two bypasses the periodic request.
29:CDD1   8   8   DEC $39           ; Role four decrements the byte, initially one.
29:CDD3   8   8   BNE $29:CDDF
29:CDD5   8   8   LDA #$0A
29:CDD7   8   8   STA $39           ; Reload ten on zero. Requests fall on eligible active calls 1, 11, 21 and so on.
29:CDD9   8   8   LDA #$70
29:CDDB   8   8   JSL $00851E       ; Post a cue request with status and indexes saved.
29:CDDF   8   8   JSL $00D9AF       ; $00:D9AF adds signed X speed and subtracts signed Y speed from the fixed-point coordinates. PLP restores byte widths.
29:CDE3   8   8   LDA $0B
29:CDE5   8   8   CMP #$02
29:CDE7   8   8   BEQ $29:CDEE      ; Role two bypasses both terrain substates.
29:CDE9   8   8   LDX $02
29:CDEB   8   8   JSR ($CDFB,X)     ; Role four uses +$02 as a two-entry byte offset. The local call returns to the common player check.
```

### 29:CDEE

Check player contact before refreshing camera flags.

```asm
; Source    M   X   Instruction       Interpretation
29:CDEE   8   8   JSL $08D752       ; $08:D752 checks the remaining flags after bit 7 cleared. Its exits restore M8/X8. It can process contact even when terrain just requested release.
29:CDF2   8   8   JML $00D859       ; Tail-call the narrow camera test and return to the bridge.
```

### 29:CDF6

Defer release on camera distance.

```asm
; Source    M   X   Instruction       Interpretation
29:CDF6   8   8   LDA #$04
29:CDF8   8   8   STA $01           ; Select main offset four. Unlike a terrain failure, this branch skips both player contact and camera submission.
29:CDFA   8   8   RTL
```

### 29:CDFF

Watch for the first supported terrain contact.

```asm
; Source    M   X   Instruction       Interpretation
29:CDFF   8   8   JSL $08CD5E       ; The resolver at $08:CD5E saves status and direct page, clears +$2B with a valid descriptor and recomputes contacts.
29:CE03   8   8   LDA $2B
29:CE05   8   8   BIT #$04          ; Check only the floor bit.
29:CE07   8   8   BEQ $29:CE1F      ; Keep descending without bit 2. Other contact bits do not stop this first phase.
29:CE09   8   8   BIT $11           ; Facing bit 6 sets overflow for the horizontal speed choice.
29:CE0B   8   8   REP #$20          ; Set word A without changing overflow.
```

### 29:CE0D

Turn a falling child into a horizontal one.

```asm
; Source    M   X   Instruction       Interpretation
29:CE0D  16   8   LDA #$0380
29:CE10  16   8   BVC $29:CE15      ; A clear facing bit keeps positive $0380.
29:CE12  16   8   LDA #$FC80        ; A set bit selects negative $FC80.
29:CE15  16   8   STA $1A           ; Apply horizontal speed on the next movement call.
29:CE17  16   8   STZ $1C           ; Stop vertical movement.
29:CE19  16   8   SEP #$20          ; Restore byte A.
```

### 29:CE1B

Enter the supported travel state.

```asm
; Source    M   X   Instruction       Interpretation
29:CE1B   8   8   LDA #$02
29:CE1D   8   8   STA $02           ; Select terrain offset two.
29:CE1F   8   8   RTS               ; Return to the player check with M8/X8.
```

### 29:CE20

End supported travel at a wall or edge.

```asm
; Source    M   X   Instruction       Interpretation
29:CE20   8   8   JSL $08CD5E       ; Recompute terrain contacts after the horizontal step.
29:CE24   8   8   LDA $2B
29:CE26   8   8   BIT #$03
29:CE28   8   8   BNE $29:CE2E      ; Either side bit requests release, even if the floor bit is set.
29:CE2A   8   8   BIT #$04
29:CE2C   8   8   BNE $29:CE32      ; Continue only with floor contact and neither side bit.
29:CE2E   8   8   LDA #$04
29:CE30   8   8   STA $01           ; Schedule release for the next dispatch.
29:CE32   8   8   RTS               ; The current dispatch still checks the player and camera.
```

### 29:CE33

Select the independent table-driven role.

```asm
; Source    M   X   Instruction       Interpretation
29:CE33   8   8   LDX $01           ; Role six has its own main-state directory.
29:CE35   8   8   JMP ($CE38,X)     ; Offsets zero, two and four reach initialization, active motion and the shared release.
```

### 29:CE3E

Initialize a horizontal role and index its motion row.

```asm
; Source    M   X   Instruction       Interpretation
29:CE3E   8   8   LDA $11
29:CE40   8   8   INC A
29:CE41   8   8   INC A
29:CE42   8   8   STA $11           ; Add two to the inherited attribute byte with byte wrap.
29:CE44   8   8   LDA #$04
29:CE46   8   8   STA $12           ; Select priority offset four.
29:CE48   8   8   LDA #$01
29:CE4A   8   8   STA $26           ; Set contact damage and health bytes to one.
29:CE4C   8   8   STA $27
29:CE4E   8   8   STZ $30           ; Clear suppression.
29:CE50   8   8   STZ $28           ; Clear the response row.
29:CE52   8   8   LDA $37
29:CE54   8   8   AND #$7F          ; Discard the tracking flag only for indexing. The original byte remains in +$37.
29:CE56   8   8   ASL A
29:CE57   8   8   ASL A
29:CE58   8   8   ASL A
29:CE59   8   8   TAX               ; Three byte shifts produce an eight-byte row offset modulo 256.
29:CE5A   8   8   REP #$20          ; Widen A only. X and Y stay eight bits.
```

### 29:CE5C

Read four words per motion row through the inherited data bank.

```asm
; Source    M   X   Instruction       Interpretation
29:CE5C  16   8   LDY #$00
29:CE5E  16   8   LDA $E197,X       ; Read the starting integer X at DB:$E197 plus X.
29:CE61  16   8   STA $05           ; Replace whole X without clearing its fractional byte.
29:CE63  16   8   LDA $1F55
29:CE66  16   8   SEC
29:CE67  16   8   SBC $E199,X       ; Subtract the second word from shared base Y at $1F55.
29:CE6A  16   8   STA $08           ; Replace integer Y.
29:CE6C  16   8   LDA $E19B,X       ; Load the signed 8.8 horizontal speed.
29:CE6F  16   8   BMI $29:CE73      ; Negative velocity leaves the attribute mask zero.
29:CE71  16   8   LDY #$40
29:CE73  16   8   STA $1A           ; Store the speed unchanged.
29:CE75  16   8   LDA $E19D,X       ; The last word is the integer X target.
29:CE78  16   8   STA $38           ; Retain that target in the slot.
29:CE7A  16   8   STZ $1C           ; Clear upward speed.
29:CE7C  16   8   SEP #$20          ; Restore byte A.
```

### 29:CE7E

Start sequence ten.

```asm
; Source    M   X   Instruction       Interpretation
29:CE7E   8   8   TYA
29:CE7F   8   8   TSB $11           ; Set bit 6 for a nonnegative velocity. A negative speed does not explicitly clear an inherited bit.
29:CE81   8   8   LDA #$0A
29:CE83   8   8   JSL $08C690       ; Use the inherited group and sequence ten.
29:CE87   8   8   LDA #$02
29:CE89   8   8   STA $01           ; Set main offset two.
29:CE8B   8   8   STZ $02           ; Clear the secondary state.
29:CE8D   8   8   RTL
```

### 29:CE8E

Run the ordinary horizontal path.

```asm
; Source    M   X   Instruction       Interpretation
29:CE8E   8   8   LDA $37
29:CE90   8   8   BMI $29:CEA2      ; Bit 7 set selects the tracked branch before the distance check.
29:CE92   8   8   JSL $00D813       ; Untracked records test distance before advancing.
29:CE96   8   8   BCS $29:CECA      ; Distance failure schedules release but still uses the narrow camera path.
29:CE98   8   8   JSL $08C673       ; Advance the program.
29:CE9C   8   8   JSL $00D9AF       ; Apply horizontal motion.
29:CEA0   8   8   BRA $29:CECE      ; The ordinary path ignores the stored target.
```

### 29:CEA2

Test the tracked target after motion.

```asm
; Source    M   X   Instruction       Interpretation
29:CEA2   8   8   JSL $08C673       ; Tracked roles advance without a wide distance rejection.
29:CEA6   8   8   JSL $00D9AF       ; Apply one fixed-point motion step.
29:CEAA   8   8   REP #$20          ; Compare whole words.
29:CEAC  16   8   LDA $05
29:CEAE  16   8   CMP $38           ; Require exact integer X equality after movement.
29:CEB0  16   8   SEP #$20          ; SEP preserves the comparison result.
29:CEB2   8   8   BNE $29:CECE      ; A miss leaves the shared result untouched. There is no crossing or timeout test.
29:CEB4   8   8   STZ $1F57         ; Clear only the shared byte at $1F57 before publishing the result.
29:CEB7   8   8   REP #$20          ; Use word A for all three result fields.
```

### 29:CEB9

Publish the tracked contact point and horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
29:CEB9  16   8   LDA $05
29:CEBB  16   8   STA $1F58         ; Store integer X at $1F58.
29:CEBE  16   8   LDA $08
29:CEC0  16   8   STA $1F5A         ; Store integer Y at $1F5A.
29:CEC3  16   8   LDA $1A
29:CEC5  16   8   STA $1F5C         ; Store signed speed at $1F5C.
29:CEC8  16   8   SEP #$20          ; Return to byte A.
```

### 29:CECA

Complete a tracked arrival or ordinary distance failure.

```asm
; Source    M   X   Instruction       Interpretation
29:CECA   8   8   LDA #$04
29:CECC   8   8   STA $01           ; Set main offset four for release on the next dispatch.
29:CECE   8   8   JML $00D859       ; All active role-six paths use the narrow camera test. This branch never invokes the paired child player check.
```

### 80:D221

Select the parent or linked actor in the separate type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Use twice the type 3 ID under M8/X8. This normal pass follows the projectile sweep.
```

### 80:FE17

Enter the Agile Flyer family.

```asm
; Source    M   X   Instruction       Interpretation
80:FE17   8   8   JSL $15F000       ; Type 3 ID $59 enters bank $15.
80:FE1B   8   8   RTS
```

### 15:F000

Select body or linked shooter.

```asm
; Source    M   X   Instruction       Interpretation
15:F000   8   8   LDX $0B
15:F002   8   8   JMP ($F005,X)     ; The placed role is zero. Roles two and four share the shooter path.
```

### 15:F00B

Dispatch the body state.

```asm
; Source    M   X   Instruction       Interpretation
15:F00B   8   8   LDX $01
15:F00D   8   8   JMP ($F010,X)     ; Setup and combat use distinct directories.
```

### 15:F018

Select a setup phase.

```asm
; Source    M   X   Instruction       Interpretation
15:F018   8   8   LDX $02
15:F01A   8   8   JMP ($F01D,X)     ; Offset four sets the shared height and creates both shooters.
```

### 15:F0C4

Establish the origin for horizontal projectiles.

```asm
; Source    M   X   Instruction       Interpretation
15:F0C4   8   8   REP #$20
15:F0C6  16   8   LDA #$0C78
15:F0C9  16   8   STA $05
15:F0CB  16   8   LDA #$0BE8
15:F0CE  16   8   STA $08
15:F0D0  16   8   LDA #$0CB0
15:F0D3  16   8   STA $1F55         ; Set $1F55 to $0CB0 as a word.
15:F0D6  16   8   LDA #$D97F
15:F0D9  16   8   STA $20
15:F0DB  16   8   TDC
15:F0DC  16   8   STA $1F1F         ; Publish the body address.
15:F0DF  16   8   STZ $1C
15:F0E1  16   8   SEP #$20
15:F0E3   8   8   STZ $1F
15:F0E5   8   8   STZ $1E
15:F0E7   8   8   LDA #$02
15:F0E9   8   8   JSR $F547         ; Allocate type 3 role two. The helper returns a word index.
```

### 15:F0EC

Request the opposite shooter.

```asm
; Source    M   X   Instruction       Interpretation
15:F0EC   8  16   STX $39           ; Save the first allocation result without testing success.
15:F0EE   8  16   LDA #$04
15:F0F0   8  16   JSR $F547         ; Request role four.
15:F0F3   8  16   STX $3B           ; Save its address.
15:F0F5   8  16   SEP #$10          ; Restore byte indexes and clear both command bytes.
15:F0F7   8   8   STZ $1F53
15:F0FA   8   8   STZ $1F54
15:F0FD   8   8   LDA #$06
15:F0FF   8   8   STA $02
15:F101   8   8   RTL
```

### 15:F547

Allocate a linked shooter.

```asm
; Source    M   X   Instruction       Interpretation
15:F547   8   8   STA $0000
15:F54A   8   8   JSL $00DAE5       ; Type 3 search returns M8/X16. First caller has byte X, second has word X.
```

### 15:F54E

Install a type 3 child with a body link.

```asm
; Source    M   X   Instruction       Interpretation
15:F54E   8  16   BNE $15:F566      ; Failure skips initialization.
15:F550   8  16   INC $0000,X
15:F553   8  16   LDA #$59
15:F555   8  16   STA $000A,X       ; Use the same parent ID $59.
15:F558   8  16   LDA $0000
15:F55B   8  16   STA $000B,X       ; Pass role two or four.
15:F55E   8  16   REP #$20
15:F560  16  16   TDC
15:F561  16  16   STA $003D,X       ; Store the body direct page at child +$3D.
15:F564  16  16   SEP #$20
15:F566   8  16   RTS
```

### 15:F172

Select the current combat action.

```asm
; Source    M   X   Instruction       Interpretation
15:F172   8   8   LDA $09FF
15:F175   8   8   AND #$7F
15:F177   8   8   BNE $15:F17D
15:F179   8   8   LDA #$01
15:F17B   8   8   STA $30           ; Zero player health sets the body suppression byte.
15:F17D   8   8   LDA $37
15:F17F   8   8   BNE $15:F18A
15:F181   8   8   STZ $00CB
15:F184   8   8   STZ $00CC
15:F187   8   8   STZ $00CD
15:F18A   8   8   REP #$20
15:F18C  16   8   LDA $08
15:F18E  16   8   SEC
15:F18F  16   8   SBC $09E0
15:F192  16   8   BMI $15:F1A2
15:F194  16   8   CMP #$0080
15:F197  16   8   BCC $15:F1A2
15:F199  16   8   LDA $08
15:F19B  16   8   SEC
15:F19C  16   8   SBC #$0080
15:F19F  16   8   STA $09E0         ; Bound the player coordinate before selecting an action.
15:F1A2  16   8   SEP #$20
15:F1A4   8   8   LDX $02
15:F1A6   8   8   JSR ($F1B0,X)     ; Offsets four and twelve lead to the two projectile requests below.
```

### 15:F417

Select the six-shot attack phase.

```asm
; Source    M   X   Instruction       Interpretation
15:F417   8   8   LDX $03
15:F419   8   8   JMP ($F41C,X)     ; Use player-independent body phase +$03.
```

### 15:F422

Begin by requesting the separate receiver.

```asm
; Source    M   X   Instruction       Interpretation
15:F422   8   8   STZ $1F57         ; Clear the shared signal.
15:F425   8   8   JSL $00DAE5       ; Search type 3 slots. Return with X16.
```

### 15:F429

Wait for the new actor to signal readiness.

```asm
; Source    M   X   Instruction       Interpretation
15:F429   8  16   BNE $15:F43A      ; Allocation failure cancels this action.
15:F42B   8  16   INC $0000,X
15:F42E   8  16   LDA #$5D
15:F430   8  16   STA $000A,X       ; Write ID $5D in the type 3 pool.
15:F433   8  16   SEP #$10
15:F435   8   8   LDA #$02
15:F437   8   8   STA $03           ; Phase two waits on $1F57.
15:F439   8   8   RTS
```

### 15:F43A

Cancel on receiver allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
15:F43A   8  16   SEP #$10
15:F43C   8   8   BRA $15:F4A2      ; Reset both body selectors.
```

### 15:F43E

Select six routes with one shared random draw.

```asm
; Source    M   X   Instruction       Interpretation
15:F43E   8   8   LDA $1F57
15:F441   8   8   BEQ $15:F498      ; Return when the signal remains zero.
15:F443   8   8   JSL $08CB42       ; The random generator preserves M8/X8.
15:F447   8   8   AND #$07          ; Take low three bits.
15:F449   8   8   ASL A
15:F44A   8   8   STA $0002
15:F44D   8   8   ASL A
15:F44E   8   8   CLC
15:F44F   8   8   ADC $0002
15:F452   8   8   STA $0002         ; Build six times the draw using four times plus twice.
15:F455   8   8   STZ $0003         ; Clear the high offset byte before loading word Y.
15:F458   8   8   REP #$10
```

### 15:F45A

Attempt all six horizontal slots.

```asm
; Source    M   X   Instruction       Interpretation
15:F45A   8  16   LDA #$06
15:F45C   8  16   PHA               ; Save the countdown for one request.
15:F45D   8  16   LDX #$0000        ; Clear X before the helper.
15:F460   8  16   LDA #$06
15:F462   8  16   JSR $F830         ; Request role six. The allocator replaces X even on failure.
15:F465   8  16   CPX #$0000        ; This zero check does not reject the exhaustion result $1518.
15:F468   8  16   BEQ $15:F473
15:F46A   8  16   LDY $0002
15:F46D   8  16   LDA $D9CD,Y       ; Read one packed route from DB:$D9CD plus the absolute scratch word.
15:F470   8  16   STA $0037,X       ; On success set the route. On exhaustion the indexed store resolves to $154F, outside this pool. No projectile was activated in that case.
15:F473   8  16   INC $0002         ; Advance the route irrespective of success.
15:F476   8  16   PLA
15:F477   8  16   DEC A
15:F478   8  16   BNE $15:F45C      ; Attempt six slots. The tracked route comes last.
15:F47A   8  16   REP #$30
15:F47C  16  16   LDX #$0200
15:F47F  16  16   LDA $09DD
15:F482  16  16   CMP #$0C80
15:F485  16  16   BCS $15:F48A
15:F487  16  16   LDX #$FE00
15:F48A  16  16   STX $1A           ; Choose the body X speed from player X relative to $0C80.
15:F48C  16  16   STZ $1C
15:F48E  16  16   SEP #$30          ; Normalize widths before changing phase.
15:F490   8   8   LDA #$01
15:F492   8   8   STA $33
15:F494   8   8   LDA #$04
15:F496   8   8   STA $03
```

### 15:F498

Return from the signal wait or launch.

```asm
; Source    M   X   Instruction       Interpretation
15:F498   8   8   RTS               ; Both exits have byte widths.
```

### 15:F499

Poll receiver completion on the body timer.

```asm
; Source    M   X   Instruction       Interpretation
15:F499   8   8   DEC $33           ; Initial count one checks on the next update.
15:F49B   8   8   BNE $15:F4AA
15:F49D   8   8   LDA $1F57
15:F4A0   8   8   BPL $15:F4A7      ; Keep moving while the shared byte is nonnegative.
15:F4A2   8   8   STZ $02           ; A negative value or failed receiver allocation resets action and phase.
15:F4A4   8   8   STZ $03
15:F4A6   8   8   RTS
```

### 15:F4A7

Continue body motion.

```asm
; Source    M   X   Instruction       Interpretation
15:F4A7   8   8   JSR $F513         ; Reload eight and choose another body speed.
15:F4AA   8   8   JSL $00D9AF       ; Integrate body position.
15:F4AE   8   8   RTS
```

### 15:F5F2

Dispatch the linked shooters.

```asm
; Source    M   X   Instruction       Interpretation
15:F5F2   8   8   LDX $01
15:F5F4   8   8   JMP ($F5F7,X)     ; Main state two reads the command assigned to this side.
```

### 15:F62F

Select one of two command bytes.

```asm
; Source    M   X   Instruction       Interpretation
15:F62F   8   8   LDA $1F5E
15:F632   8   8   BNE $15:F643      ; The shared shutdown flag overrides either command.
15:F634   8   8   LDX $1F53
15:F637   8   8   LDA $0B
15:F639   8   8   CMP #$02
15:F63B   8   8   BEQ $15:F640      ; Role two uses $1F53. Role four reads $1F54.
15:F63D   8   8   LDX $1F54
15:F640   8   8   JMP ($F651,X)     ; Command two leads to the source projectile launch path.
```

### 15:F643

Disable a shooter on shutdown.

```asm
; Source    M   X   Instruction       Interpretation
15:F643   8   8   LDA #$04
15:F645   8   8   STA $01           ; Set state four instead of firing.
15:F647   8   8   STZ $02
15:F649   8   8   LDA $35
15:F64B   8   8   BMI $15:F65F
15:F64D   8   8   JML $00D859       ; Only submit a visible shooter.
```

### 15:F65B

Idle or hidden shooter.

```asm
; Source    M   X   Instruction       Interpretation
15:F65B   8   8   LDA #$FF
15:F65D   8   8   STA $35           ; Set the program marker to $FF.
15:F65F   8   8   RTL
```

### 15:F660

Dispatch the shooter movement phase.

```asm
; Source    M   X   Instruction       Interpretation
15:F660   8   8   JSR $F867         ; Run the shared contact helper.
15:F663   8   8   LDX $02
15:F665   8   8   JSR ($F66D,X)     ; Use main-action offset +$02 directly.
```

### 15:F671

Start the horizontal approach.

```asm
; Source    M   X   Instruction       Interpretation
15:F671   8   8   LDA #$00
15:F673   8   8   STA $35
15:F675   8   8   JSL $08C690       ; Start sequence zero.
15:F679   8   8   REP #$20
15:F67B  16   8   LDA #$0400
15:F67E  16   8   LDX $0B
15:F680  16   8   CPX #$02
15:F682  16   8   BNE $15:F687
15:F684  16   8   LDA #$FC00
15:F687  16   8   STA $1A           ; Set leftward four pixels per update for role two or rightward four for role four.
15:F689  16   8   STZ $1C
15:F68B  16   8   SEP #$20
15:F68D   8   8   LDA #$04
15:F68F   8   8   STA $33           ; Set a four-count position test.
15:F691   8   8   LDA #$02
15:F693   8   8   STA $02           ; Advance the approach state.
15:F695   8   8   RTS
```

### 15:F696

Compare position every fourth movement.

```asm
; Source    M   X   Instruction       Interpretation
15:F696   8   8   JSL $00D9AF       ; Move before testing.
15:F69A   8   8   DEC $33
15:F69C   8   8   BNE $15:F6E3      ; Wait for the decrement to reach zero.
15:F69E   8   8   LDA #$04
15:F6A0   8   8   STA $33
15:F6A2   8   8   REP #$20
15:F6A4  16   8   LDA #$0C18
15:F6A7  16   8   LDX $0B
15:F6A9  16   8   CPX #$02
15:F6AB  16   8   BEQ $15:F6B0
15:F6AD  16   8   LDA #$0CE8
15:F6B0  16   8   CMP $05           ; Require exact integer X of $0C18 for role two or $0CE8 for role four.
15:F6B2  16   8   SEP #$20
15:F6B4   8   8   BEQ $15:F6BF      ; Only equality attempts the source projectile.
15:F6B6   8   8   INC $35
15:F6B8   8   8   LDA $35
15:F6BA   8   8   JSL $08C690       ; On a miss, increment the selector and reinitialize the program.
15:F6BE   8   8   RTS
```

### 15:F6BF

Request role zero.

```asm
; Source    M   X   Instruction       Interpretation
15:F6BF   8   8   LDA #$00
15:F6C1   8   8   JSR $F830         ; Request one source projectile. Both outcomes return M8/X16.
```

### 15:F6C4

Advance the shooter without testing allocation success.

```asm
; Source    M   X   Instruction       Interpretation
15:F6C4   8  16   SEP #$10          ; Restore byte indexes.
15:F6C6   8   8   LDA #$1E
15:F6C8   8   8   JSL $08DF87       ; Request a shared transition.
15:F6CC   8   8   LDA #$22
15:F6CE   8   8   JSL $00851E       ; Post a cue.
15:F6D2   8   8   STZ $02
15:F6D4   8   8   LDA #$04
15:F6D6   8   8   LDX $0B
15:F6D8   8   8   CPX #$02
15:F6DA   8   8   BEQ $15:F6E0
15:F6DC   8   8   STA $1F54         ; Set the second command to four.
15:F6DF   8   8   RTS
```

### 15:F6E0

Alternate command write.

```asm
; Source    M   X   Instruction       Interpretation
15:F6E0   8   8   STA $1F53         ; Set the first command to four instead.
15:F6E3   8   8   RTS
```

### 15:F830

Common projectile spawner for the body and both shooters.

```asm
; Source    M   X   Instruction       Interpretation
15:F830   8  16   STA $0000         ; Save role zero or six. The body calls with word X and a shooter with byte X.
15:F833   8  16   JSL $00DB1C       ; Scan the hostile projectile pool. Both outcomes return M8/X16.
```

### 15:F837

Initialize selector $2A after a successful search.

```asm
; Source    M   X   Instruction       Interpretation
15:F837   8  16   BNE $15:F866      ; Nonzero returns without activating any record. X remains $1518 on exhaustion.
15:F839   8  16   INC $0000,X       ; Activate the low status byte.
15:F83C   8  16   LDA #$2A
15:F83E   8  16   STA $000A,X       ; Write projectile ID $2A.
15:F841   8  16   LDA $0000
15:F844   8  16   STA $000B,X       ; Write the saved role.
15:F847   8  16   LDA $18
15:F849   8  16   STA $0018,X
15:F84C   8  16   LDA $16
15:F84E   8  16   STA $0016,X       ; Inherit resource and program group.
15:F851   8  16   LDA $11
15:F853   8  16   DEC A
15:F854   8  16   DEC A
15:F855   8  16   STA $0011,X       ; Subtract two from the parent attribute byte. Role six adds two back.
15:F858   8  16   REP #$20
15:F85A  16  16   LDA $05
15:F85C  16  16   STA $0005,X
15:F85F  16  16   LDA $08
15:F861  16  16   STA $0008,X       ; Copy both integer coordinates.
15:F864  16  16   SEP #$20
15:F866   8  16   RTS               ; Return with byte A but word indexes on success or failure.
```

### 15:F215

Order both shooters to approach.

```asm
; Source    M   X   Instruction       Interpretation
15:F215   8   8   LDA $03
15:F217   8   8   BNE $15:F226
15:F219   8   8   LDA #$02
15:F21B   8   8   STA $1F53         ; Set both side commands to two.
15:F21E   8   8   STA $1F54
15:F221   8   8   INC $03
15:F223   8   8   JMP $F567         ; Place both linked actors relative to the body.
```

### 15:F226

Check both acknowledgments.

```asm
; Source    M   X   Instruction       Interpretation
15:F226   8   8   LDA #$04
15:F228   8   8   CMP $1F53
15:F22B   8   8   BNE $15:F238      ; Wait for side one to report four.
15:F22D   8   8   CMP $1F54
15:F230   8   8   BNE $15:F238      ; Require the second acknowledgment too.
15:F232   8   8   LDA #$06
15:F234   8   8   STA $02           ; Advance after both attempts, regardless of allocation results.
15:F236   8   8   STZ $03
15:F238   8   8   RTS
```

### 15:F567

Position the linked shooters.

```asm
; Source    M   X   Instruction       Interpretation
15:F567   8   8   REP #$30
15:F569  16  16   LDX $39           ; Load the two stored slot addresses.
15:F56B  16  16   LDY $3B
15:F56D  16  16   LDA $05
15:F56F  16  16   SEC
15:F570  16  16   SBC #$0020
15:F573  16  16   STA $0005,X       ; Place role two at body X minus 32.
15:F576  16  16   CLC
15:F577  16  16   ADC #$0040
15:F57A  16  16   STA $0005,Y       ; Place role four at body X plus 32.
15:F57D  16  16   LDA $08
15:F57F  16  16   CLC
15:F580  16  16   ADC #$0003
15:F583  16  16   STA $0008,X
15:F586  16  16   STA $0008,Y       ; Both begin three pixels below the body.
15:F589  16  16   SEP #$30          ; Restore byte widths.
15:F58B   8   8   RTS
```

### 80:FE2B

Call the separate receiver.

```asm
; Source    M   X   Instruction       Interpretation
80:FE2B   8   8   JSL $29B5A3       ; Type 3 selector $5D enters $29:B5A3.
80:FE2F   8   8   RTS
```

### 29:B5A3

Select the receiver state.

```asm
; Source    M   X   Instruction       Interpretation
29:B5A3   8   8   LDX $01
29:B5A5   8   8   JMP ($B5A8,X)     ; Use the receiver main state.
```

### 29:B5AE

Choose receiver setup.

```asm
; Source    M   X   Instruction       Interpretation
29:B5AE   8   8   LDX $02
29:B5B0   8   8   JSR ($B5B7,X)     ; The second phase announces readiness.
```

### 29:B5F7

Announce readiness once the delay is zero.

```asm
; Source    M   X   Instruction       Interpretation
29:B5F7   8   8   LDA $33
29:B5F9   8   8   BNE $29:B606      ; Wait for a cleared +$33.
29:B5FB   8   8   LDA #$01
29:B5FD   8   8   STA $1F57         ; Set $1F57 to one.
29:B600   8   8   LDA #$02
29:B602   8   8   STA $01           ; Enter active state two.
29:B604   8   8   STZ $02
29:B606   8   8   RTS
```

### 29:B607

Select the receiver action.

```asm
; Source    M   X   Instruction       Interpretation
29:B607   8   8   LDX $02
29:B609   8   8   JMP ($B60C,X)     ; Action zero consumes the tracked result.
```

### 29:B612

Consume the tracked route result.

```asm
; Source    M   X   Instruction       Interpretation
29:B612   8   8   LDA $1F57
29:B615   8   8   BNE $29:B641      ; Wait until $1F57 becomes zero.
29:B617   8   8   REP #$30
29:B619  16  16   LDA #$0008
29:B61C  16  16   LDX $1F5C         ; Read the signed speed word.
29:B61F  16  16   BPL $29:B624
29:B621  16  16   LDA #$FFF8
29:B624  16  16   CLC
29:B625  16  16   ADC $1F58         ; Add eight to the reported X for a nonnegative speed or subtract eight for a negative speed.
29:B628  16  16   STA $05
29:B62A  16  16   STX $1A           ; Inherit horizontal speed.
29:B62C  16  16   STZ $1C
29:B62E  16  16   LDA $1F5A
29:B631  16  16   STA $08           ; Copy reported Y.
29:B633  16  16   SEP #$30
29:B635   8   8   LDA #$10
29:B637   8   8   STA $1F
29:B639   8   8   STZ $1E
29:B63B   8   8   LDA #$02
29:B63D   8   8   STA $02           ; Advance to the next receiver action.
29:B63F   8   8   STZ $03
29:B641   8   8   RTL
```

### 29:B6D5

Signal completion on release.

```asm
; Source    M   X   Instruction       Interpretation
29:B6D5   8   8   LDA #$FF
29:B6D7   8   8   STA $1F57         ; Write $FF, seen as negative by the body.
29:B6DA   8   8   JML $00DB5C       ; Release the type 3 record.
```

### 00:DB1C

Find an unused projectile status word.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Zero word means free.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Stop with X=$1518 if no record was free.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns one in byte A, retaining word X.
00:DB35   8  16   RTL
```

### 00:DAFF

Report successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow A. X remains the word slot address.
00:DB01   8  16   RTL
```

### 00:D813

Test the wider retirement bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Accept relative X from -64 through 319.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Accept relative Y from -64 through 287.
00:D831  16   8   SEP #$20          ; Restore byte A and preserve carry set on failure.
00:D833   8   8   RTL
```

### 00:DB67

Release the projectile.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear words at +$00, +$02, +$0E and +$2C.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20          ; Preserve position fractions and role data, restoring M8.
00:DB73   8   8   RTL
```

## Sources

- `docs/bosses/X2.md`
- `docs/enemies/projectile-review.md`
- `docs/levels/native-spatial-triggers.md`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/X2ActorMotion.cs`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `tools/parity/extract_native_event_handlers.py`

## Open questions

- Static review of the projectile and selected parent paths only. The stage tuple matches the revision-checked level package. No encounter replay, allocation-pressure capture or program duration measurement was performed.
- Data bank $06 is inferred from setup at $00:8038 and $08:800D and the coherent tables. A failed sixth request leaves no tracked projectile from that list. Other writers and later recovery were not exhaustively traced. ID $2A stores at $02:E7D4 and $07:D7D3 use other pools and do not establish projectile parents.
