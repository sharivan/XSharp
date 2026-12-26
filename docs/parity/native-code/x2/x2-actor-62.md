# X2 — Lift Platform boarding, route changes and helper lifetime

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. A unique type 3 directory word for ID $62 at $80:FC52 selects $80:FE3B and $29:B7F6. XSharp.Objects.X2 registers this actor as LiftPlatform. Eleven seven-byte records were matched to their package indices and authored original_object placements on stages $04, $06, $08, $09 and $0B. The 64-byte parent needs three 32-byte helpers. Its route advances on a new top contact sampled before the normal movement step. The step still runs using the old velocity. The next command changes the parent selector that same visit but helper requests wait for the next route load. An eight-visit dip precedes an eight-visit rise except for the down command, which skips the rise. In open space each half moves ten pixels. The next route load is a separate visit without displacement. Timing counts handler visits under normal dispatch.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent direct page | +$01 | 1 | Outer byte offset. Zero initializes the slot, two updates the actor, four clears linked slots and releases the parent. | `29:B7F6`, `29:B8E8` |
| Parent direct page | +$02 | 1 | Movement byte offset. Zero loads a route command, two integrates and checks boarding, four dips, six rises. | `29:B88C`, `29:B916`, `29:B963`, `29:B994`, `29:B999`, `29:B9B7` |
| Parent direct page | +$0B | 1 | Raw placement subtype zero to four. Double it to index the five data-bank words at $06:DBA2. | `29:B814` |
| Parent direct page | +$11 | 1 | Flags inherited by helpers with bits $0E cleared. A direction refresh replaces bits $C0 on the parent. | `29:B842`, `29:B848`, `29:BA09`, `29:BA0E` |
| Parent direct page | +$1A | 2 | Signed horizontal velocity, 256 units per pixel. Right is +384 and left is -384. | `29:B908`, `29:B92B`, `29:B948` |
| Parent direct page | +$1C | 2 | Signed upward velocity, 256 units per pixel. Up is +320 and down is -320. | `29:B90D`, `29:B933`, `29:B946`, `29:B978`, `29:B986`, `29:B9AE` |
| Parent direct page | +$20 | 2 | The two byte stores form $DB98 in bank $06. The centered descriptor has radii 18 and 10 pixels. | `29:B807`, `29:B80B` |
| Parent direct page | +$22 | 4 | Two integer position snapshots from just before dispatch. The carry service uses the difference from the current position. | `80:D215`, `80:D219`, `29:B8CD` |
| Parent direct page | +$2B | 1 | Terrain flags. Right $01, left $02, floor $04 and ceiling $08. The normal horizontal stop mask includes the left and floor bits. | `29:B925`, `29:B927`, `29:B92F`, `29:B972`, `29:B974`, `29:B9A8`, `29:B9AA`, `08:CEE1`, `08:D036`, `08:D199` |
| Parent direct page | +$2C | 1 | Contact seed $80, ordinarily $81 on top support. The low seven bits enable carry. Distinct from scratch +$2C inside the terrain solver. | `29:B888`, `29:B8B0`, `29:B8B6`, `29:B8C7`, `29:B937`, `29:B9EB`, `29:B9F2`, `08:CCE7` |
| Parent direct page | +$2F | 1 | Terrain probe policy set to one before each moving phase. | `29:B91F`, `29:B96C`, `29:B9A2` |
| Parent direct page | +$33 | 1 | Response countdown. Each leg uses eight visits including visits with zero speed after terrain contact. | `29:B95F`, `29:B98C`, `29:B97C`, `29:B9B2` |
| Parent direct page | +$34 | 1 | Helper ordinal during allocation. Afterwards a byte offset in the zero-terminated command sequence. | `29:B822`, `29:B88A`, `29:B953`, `29:B959` |
| Parent direct page | +$35 | 1 | Previous contact or $FF on a route reload to force a selector refresh. | `29:B8B2`, `29:B8F5`, `29:B9ED` |
| Parent direct page | +$36 | 2 | Route base pointer in data bank $06. Cursor indexing ends at zero and wraps to the first byte. | `29:B81B`, `29:B820`, `29:B8F9`, `29:B94F`, `29:B955` |
| Parent direct page | +$38 | 1 | Current or pending direction. Commands one to four mean up, right, down and left. | `29:B8FB`, `29:B95B`, `29:B9F8`, `29:B9FF`, `29:BA18` |
| Parent direct page | +$39 | 6 | Three direct 16-bit WRAM addresses at +$39, +$3B and +$3D. Zero marks a missing link during rollback. | `29:B80F`, `29:B871`, `29:B896`, `29:B9BF`, `29:B9D8`, `29:BA21`, `29:BA26`, `29:BA2B` |
| Helper direct page | +$00 | 1 | Active byte incremented on allocation. Rollback and retirement clear it together with the initialization byte. | `29:B82C`, `29:B89A`, `29:B9C3`, `80:D010` |
| Helper direct page | +$01 | 1 | Zero on allocation. First update increments once to distinguish subsequent mode dispatch. | `29:B851`, `03:EAC3`, `03:EAC7` |
| Helper direct page | +$02 | 1 | Effect mode $0C picks the parent-controlled path. | `29:B856`, `03:EB03` |
| Helper direct page | +$03 | 1 | Submission gate initially $0C, then zero or one from the route pair. | `29:B859`, `29:BA3E`, `03:EBAA` |
| Helper direct page | +$05 | 2 | Integer horizontal coordinate copied on creation and during active visits. | `29:B860`, `29:B9DC` |
| Helper direct page | +$08 | 2 | Integer vertical coordinate copied on creation and during active visits. | `29:B865`, `29:B9E1` |
| Helper direct page | +$0A | 1 | Class $10 selects the effect bridge at $80:F72B. | `29:B831`, `80:D018` |
| Helper direct page | +$0B | 1 | Initial subtype $27, $28 or $29. Thereafter zero means no pending request and bit seven marks a new selector in bits zero to six. | `29:B839`, `29:BA38`, `03:EAC9`, `03:EACB`, `03:EB98`, `03:EBA2` |
| Helper direct page | +$11 | 1 | Initial flags from the parent. The third helper forces bit six. The first effect visit can supply the low nibble. | `29:B84E`, `03:EAE0`, `03:EAE8`, `03:EAF0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC52` | `3B FE` | `80` | `80:FE3B` | `80:D225` | Type 3 ID $62 in the high LoROM mirror. The matching low-bank dispatch uses the same physical word. |
| `80:FE3C` | `F6 B7 29` | encoded | `29:B7F6` | `80:FE3B` | The three-byte operand at $80:FE3C enters ROM bank $29. |
| `29:B7FB` | `01 B8` | `29` | `29:B801` | `29:B7F8` | State zero creates the parent and helpers. |
| `29:B7FD` | `AA B8` | `29` | `29:B8AA` | `29:B7F8` | State two runs the platform. |
| `29:B7FF` | `BA B9` | `29` | `29:B9BA` | `29:B7F8` | State four removes helpers and releases the placement. |
| `29:B802` | `22 DA 00` | encoded | `00:DA22` | `29:B801` | Shared type 3 initializer returns with byte registers. |
| `06:DBA2` | `AC DB` | `06` | `06:DBAC` | `29:B818` | Subtype zero selects down, up, terminator. The high-byte read at $29:B81D uses the same doubled subtype. |
| `06:DBA4` | `AF DB` | `06` | `06:DBAF` | `29:B818` | Subtype one selects right, left, terminator. The high-byte read at $29:B81D uses the same doubled subtype. |
| `06:DBA6` | `B2 DB` | `06` | `06:DBB2` | `29:B818` | Subtype two selects left, right, terminator. The high-byte read at $29:B81D uses the same doubled subtype. |
| `06:DBA8` | `B5 DB` | `06` | `06:DBB5` | `29:B818` | Subtype three selects down, left, up, right, terminator. The high-byte read at $29:B81D uses the same doubled subtype. |
| `06:DBAA` | `BA DB` | `06` | `06:DBBA` | `29:B818` | Subtype four selects up, down, terminator. The high-byte read at $29:B81D uses the same doubled subtype. |
| `29:B827` | `97 DA 00` | encoded | `00:DA97` | `29:B826` | Stage-effect allocation. Zero flag set returns a free record address in X. |
| `29:B8A7` | `4B DB 00` | encoded | `00:DB4B` | `29:B8A6` | Allocation rollback releases the bank-$7E placement latch through +$0C. |
| `29:B8AB` | `13 D8 00` | encoded | `00:D813` | `29:B8AA` | Pre-motion resident range guard. |
| `29:B8B9` | `7F CC 08` | encoded | `08:CC7F` | `29:B8B8` | Shared solid-platform contact solver using the parent descriptor. |
| `29:B8C2` | `EB B9` | `29` | `29:B9EB` | `29:B8C1` | Parent selector refresh on change. |
| `29:B8C5` | `D3 B9` | `29` | `29:B9D3` | `29:B8C4` | Copy parent coordinates to the helpers. |
| `29:B8CE` | `2E CD 08` | encoded | `08:CD2E` | `29:B8CD` | Integer rider carry. |
| `29:B8EB` | `F3 B8` | `29` | `29:B8F3` | `29:B8BE` | Load the current command. |
| `29:B8ED` | `19 B9` | `29` | `29:B919` | `29:B8BE` | Move normally and test a new rider. |
| `29:B8EF` | `66 B9` | `29` | `29:B966` | `29:B8BE` | Eight downward visits. |
| `29:B8F1` | `9C B9` | `29` | `29:B99C` | `29:B8BE` | Eight upward visits when selected. |
| `29:B912` | `18 BA` | `29` | `29:BA18` | `29:B911` | Send all three helper requests once per route load. |
| `29:B91A` | `AF D9 00` | encoded | `00:D9AF` | `29:B919` | Integrate stored velocity without acceleration. |
| `29:B922` | `5E CD 08` | encoded | `08:CD5E` | `29:B921` | Update terrain contacts and resolve movement. |
| `29:B9D0` | `4B DB 00` | encoded | `00:DB4B` | `29:B9CF` | Release any nonzero +$0C event marker in bank $7E, then clear parent words at +$00, +$02 and +$0E. |
| `29:BA14` | `90 C6 08` | encoded | `08:C690` | `29:BA13` | Initialize the body selector from the second byte of the flag pair. |
| `29:BA24` | `33 BA` | `29` | `29:BA33` | `29:BA23` | Apply the first pair. |
| `29:BA29` | `33 BA` | `29` | `29:BA33` | `29:BA28` | Apply the second pair. |
| `29:BA2E` | `33 BA` | `29` | `29:BA33` | `29:BA2D` | Apply the third pair. |
| `80:F673` | `2B F7` | `80` | `80:F72B` | `80:D01C` | The helper class $10 uses the stage-effect directory. |
| `80:F72C` | `C3 EA 03` | encoded | `03:EAC3` | `80:F72B` | Enter the effect controller. |
| `03:EB00` | `90 C6 08` | encoded | `08:C690` | `03:EAFF` | Initialize the helper selector. |
| `03:EB14` | `98 EB` | `03` | `03:EB98` | `03:EB05` | Lift helper mode $0C. |
| `03:EB9F` | `90 C6 08` | encoded | `08:C690` | `03:EB9E` | Restart using the low seven bits. |
| `03:EBA7` | `73 C6 08` | encoded | `08:C673` | `03:EBA6` | Advance the existing selector. |
| `03:EBB0` | `59 D8 00` | encoded | `00:D859` | `03:EBAF` | Submit a visible helper. |
| `08:CC99` | `65 D8 08` | encoded | `08:D865` | `08:CC98` | Inclusive overlap and signed contact depths. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D211

Select the parent through the type 3 word directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20          ; The normal pool at $80:D1C1 sets D to a slot and SEP #$30 at $D1C7. Widen A only for coordinate snapshots. The caller in bank $00 and this high mirror select the same underlying bytes.
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save integer X in the parent record.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save integer Y. The later rider carry reads both words.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the high submission bit.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The doubled event ID $C4 selects $FB8E + $C4 = $FC52. The word uses the current program bank.
```

### 80:FE3B

Parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE3B   8   8   JSL $29B7F6       ; Long call to the lift handler with byte A and X.
80:FE3F   8   8   RTS               ; Local return. A disposal path can leave X16. This RTS is width independent.
```

### 29:B7F6

Parent state selection.

```asm
; Source    M   X   Instruction       Interpretation
29:B7F6   8   8   LDX $01           ; D points to a 64-byte parent record. The outer state is an eight-bit offset.
29:B7F8   8   8   JMP ($B7FB,X)     ; Use the even state directly as an offset into three 16-bit words before $B801.
```

### 29:B801

Initialize the parent descriptor, clear its link array and select a route.

```asm
; Source    M   X   Instruction       Interpretation
29:B801   8   8   JSL $00DA22       ; $00:DA22 sets outer state two and zeroes the velocity words. With DB=$06, the pair for ID $62 at $06:A40F is $7E and $9D.
29:B805   8   8   LDA #$98
29:B807   8   8   STA $20
29:B809   8   8   LDA #$DB
29:B80B   8   8   STA $21           ; The two byte stores install descriptor $DB98.
29:B80D   8   8   LDX #$05
29:B80F   8   8   STZ $39,X         ; Clear all six link bytes, descending from +$3E through +$39.
29:B811   8   8   DEX
29:B812   8   8   BPL $29:B80F      ; Stop after X wraps from zero to $FF.
29:B814   8   8   LDA $0B           ; Use the raw subtype as a route index. No mask or bounds test occurs here.
29:B816   8   8   ASL A
29:B817   8   8   TAX
29:B818   8   8   LDA $DBA2,X       ; Read the low byte of the selected $06:DBA2 word. The program and data banks differ.
29:B81B   8   8   STA $36
29:B81D   8   8   LDA $DBA3,X
29:B820   8   8   STA $37           ; Store its high byte, completing the indirect pointer at +$36.
29:B822   8   8   STZ $34           ; The route cursor first serves as the helper allocation ordinal.
29:B824   8   8   REP #$10          ; Widen X and Y for the shared stage-effect allocator.
```

### 29:B826

Reserve a helper and prepare the first two attribute cases.

```asm
; Source    M   X   Instruction       Interpretation
29:B826   8  16   JSL $00DA97       ; $00:DA97 searches for the first zero activation word in 40 slots from $1818 up to $1D18 exclusive, stride $20. Both exits leave byte A and word X.
29:B82A   8  16   BNE $29:B891      ; Allocation failure immediately unwinds all saved links.
29:B82C   8  16   INC $0000,X       ; Activate this slot by incrementing its first byte.
29:B82F   8  16   LDA #$10
29:B831   8  16   STA $000A,X       ; All three helpers use class $10.
29:B834   8  16   LDA $34
29:B836   8  16   CLC
29:B837   8  16   ADC #$27
29:B839   8  16   STA $000B,X       ; Set initial subtype $27, $28 or $29 according to ordinal.
29:B83C   8  16   LDA $34
29:B83E   8  16   CMP #$02
29:B840   8  16   BCS $29:B848      ; Ordinal two takes the extra bit-$40 path.
29:B842   8  16   LDA $11
29:B844   8  16   AND #$F1          ; Retain parent attributes except bits $0E.
29:B846   8  16   BRA $29:B84E      ; Join attribute and link storage.
```

### 29:B848

Install attributes, coordinates and the direct link.

```asm
; Source    M   X   Instruction       Interpretation
29:B848   8  16   LDA $11
29:B84A   8  16   AND #$F1
29:B84C   8  16   ORA #$40          ; Force bit $40 on the third child only. The other two keep any existing parent bit.
29:B84E   8  16   STA $0011,X       ; Both attribute branches meet here.
29:B851   8  16   STZ $0001,X       ; Reset initialization.
29:B854   8  16   LDA #$0C
29:B856   8  16   STA $0002,X       ; The helper mode offset is $0C.
29:B859   8  16   STA $0003,X       ; The initial gate is also $0C. Route requests later replace it with zero or one.
29:B85C   8  16   REP #$20
29:B85E  16  16   LDA $05
29:B860  16  16   STA $0005,X       ; Copy the integer parent X word.
29:B863  16  16   LDA $08
29:B865  16  16   STA $0008,X       ; Copy the integer parent Y word.
29:B868  16  16   TXY               ; Keep the child address in Y while X becomes the link offset.
29:B869  16  16   LDA $34
29:B86B  16  16   AND #$00FF        ; Mask off adjacent +$35 after the word load.
29:B86E  16  16   ASL A
29:B86F  16  16   TAX
29:B870  16  16   TYA
29:B871  16  16   STA $39,X         ; Store a 16-bit slot address at parent +$39, +$3B or +$3D.
29:B873  16  16   SEP #$20
29:B875   8  16   LDA $34
29:B877   8  16   INC A
29:B878   8  16   STA $34
29:B87A   8  16   CMP #$03
29:B87C   8  16   BNE $29:B826      ; Repeat until exactly three links have been established.
29:B87E   8  16   SEP #$10          ; Return indices to byte width.
29:B880   8   8   LDA #$05
29:B882   8   8   JSL $08C690       ; Initialize parent selector five before the first route dispatch.
29:B886   8   8   LDA #$80
29:B888   8   8   STA $2C           ; Initialize the unridden contact value to $80.
29:B88A   8   8   STZ $34           ; Start route index zero.
29:B88C   8   8   STZ $02           ; Select route load on the next dispatch.
29:B88E   8   8   STZ $03           ; Zero the secondary byte.
29:B890   8   8   RTL
```

### 29:B891

Roll back partial allocation in the same visit.

```asm
; Source    M   X   Instruction       Interpretation
29:B891   8  16   REP #$30          ; Widen A and indices before looking up partial links.
29:B893  16  16   LDY #$0004
29:B896  16  16   LDX $39,Y         ; Read parent pointers at offsets $3D, $3B and $39.
29:B898  16  16   BEQ $29:B8A0      ; A zero word identifies an unallocated child.
29:B89A  16  16   STZ $0000,X       ; Clear the activation and initialization bytes together.
29:B89D  16  16   STZ $0002,X       ; Clear the mode and gate together.
29:B8A0  16  16   DEY
29:B8A1  16  16   DEY
29:B8A2  16  16   BPL $29:B896      ; Continue through link zero.
29:B8A4  16  16   SEP #$30
29:B8A6   8   8   JML $00DB4B       ; Release the streamed event marker, when present, and the parent slot. No active platform remains.
```

### 29:B8AA

Check residency, sample the rider, run one movement mode and synchronize.

```asm
; Source    M   X   Instruction       Interpretation
29:B8AA   8   8   JSL $00D813       ; $00:D813 admits signed camera-relative integer offsets in X [-64,320) and Y [-64,288) for ordinary in-level coordinates. The underlying tests use unsigned biased words.
29:B8AE   8   8   BCS $29:B8E6      ; Range failure skips all motion, rider, helper and submission work and schedules cleanup.
29:B8B0   8   8   LDA $2C
29:B8B2   8   8   STA $35           ; Save prior contact before resetting the current byte.
29:B8B4   8   8   LDA #$80
29:B8B6   8   8   STA $2C           ; Seed $80, which bypasses the alternate underside check at $08:CD02.
29:B8B8   8   8   JSL $08CC7F       ; $08:CC7F tests the player and sets bit zero of +$2C on shallow top support. It restores status. This sample precedes movement.
29:B8BC   8   8   LDX $02
29:B8BE   8   8   JSR ($B8EB,X)     ; Use the raw even motion state to call one of four routines.
29:B8C1   8   8   JSR $B9EB         ; Refresh the body when the contact byte differs from the saved value or route selection forced a refresh.
29:B8C4   8   8   JSR $B9D3         ; Copy post-movement integer coordinates into all three children.
29:B8C7   8   8   LDA $2C
29:B8C9   8   8   AND #$7F
29:B8CB   8   8   BEQ $29:B8DE      ; Without any low contact bits, skip carry and the rider-only service.
29:B8CD   8   8   JSL $08CD2E       ; Add current minus saved integer parent X and Y to the player.
29:B8D1   8   8   LDA $09CC
29:B8D4   8   8   AND #$03
29:B8D6   8   8   BNE $29:B8DE      ; The extra service request occurs only when the low two bits of $09CC are zero.
29:B8D8   8   8   LDA #$0B
29:B8DA   8   8   JSL $00851E       ; Invoke the shared request routine after carry.
29:B8DE   8   8   JSL $08C673       ; Advance the parent animation even when a selector was just initialized.
29:B8E2   8   8   JML $00D859       ; Tail-call normal submission.
```

### 29:B8E6

Defer out-of-range removal.

```asm
; Source    M   X   Instruction       Interpretation
29:B8E6   8   8   LDA #$04
29:B8E8   8   8   STA $01           ; Select outer state four. Actual child and parent clearing waits for another parent dispatch.
29:B8EA   8   8   RTL
```

### 29:B8F3

Load the selected velocity and request helper states without moving.

```asm
; Source    M   X   Instruction       Interpretation
29:B8F3   8   8   LDA #$FF
29:B8F5   8   8   STA $35           ; Override previous contact with $FF so the parent selector is refreshed even if contact stayed constant.
29:B8F7   8   8   LDY $34
29:B8F9   8   8   LDA ($36),Y       ; Read a nonzero command at route base plus byte cursor in Y.
29:B8FB   8   8   STA $38           ; Store kind one through four.
29:B8FD   8   8   LDA $38
29:B8FF   8   8   DEC A
29:B900   8   8   ASL A
29:B901   8   8   ASL A
29:B902   8   8   TAX               ; Compute 4*(kind-1).
29:B903   8   8   REP #$20
29:B905  16   8   LDA $DBBD,X       ; The first signed word is horizontal velocity.
29:B908  16   8   STA $1A           ; Install VX in 1/256 pixel units.
29:B90A  16   8   LDA $DBBF,X       ; The second signed word is positive upward.
29:B90D  16   8   STA $1C           ; Install VY.
29:B90F  16   8   SEP #$20
29:B911   8   8   JSR $BA18         ; Only this state posts the three requests.
29:B914   8   8   LDA #$02
29:B916   8   8   STA $02           ; Select normal movement for the next visit. Boarding in this load state alone does not advance the cursor.
29:B918   8   8   RTS
```

### 29:B919

Integrate the current command before testing a new rider.

```asm
; Source    M   X   Instruction       Interpretation
29:B919   8   8   JSL $00D9AF       ; Add VX to X and subtract VY from Y using the shared fixed-point integrator.
29:B91D   8   8   LDA #$01
29:B91F   8   8   STA $2F           ; Set +$2F to one before terrain probing. The downward probe at $08:CDEF uses this to select a zero adjustment.
29:B921   8   8   JSL $08CD5E       ; The terrain routine clears the old +$2B byte while preserving +$2C, then resolves X and Y.
29:B925   8   8   LDA $2B
29:B927   8   8   BIT #$06
29:B929   8   8   BEQ $29:B92F      ; Only mask $06 selects horizontal cancellation. Bit $01 alone does not clear VX.
29:B92B   8   8   STZ $1A           ; Clear the low and high bytes with consecutive byte stores.
29:B92D   8   8   STZ $1B
29:B92F   8   8   BIT #$0C
29:B931   8   8   BEQ $29:B937      ; Mask $0C selects vertical cancellation.
29:B933   8   8   STZ $1C           ; Zero both bytes of VY.
29:B935   8   8   STZ $1D
29:B937   8   8   LDA $2C
29:B939   8   8   CMP $35
29:B93B   8   8   BEQ $29:B965      ; Unchanged support returns without changing direction.
29:B93D   8   8   CMP #$80
29:B93F   8   8   BEQ $29:B965      ; A change to the unridden value $80 also returns. Ordinary new support is $80 to $81.
29:B941   8   8   REP #$20
29:B943  16   8   LDA #$FEC0
29:B946  16   8   STA $1C           ; Schedule downward $FEC0, or -320 subpixels. This does not affect the displacement just completed.
29:B948  16   8   STZ $1A           ; Cancel horizontal velocity for the response.
29:B94A  16   8   SEP #$20
29:B94C   8   8   LDY $34
29:B94E   8   8   INY
29:B94F   8   8   LDA ($36),Y       ; Read the next command after incrementing Y.
29:B951   8   8   BNE $29:B959      ; A nonzero byte is accepted directly.
29:B953   8   8   STZ $34           ; A zero terminator resets the route cursor.
29:B955   8   8   LDA ($36)         ; Reload the first byte without indexing.
29:B957   8   8   BRA $29:B95B      ; Both cursor paths share the command and timer setup.
```

### 29:B959

Commit the next command and start the response.

```asm
; Source    M   X   Instruction       Interpretation
29:B959   8   8   STY $34           ; Commit the incremented byte cursor when the command was nonzero.
29:B95B   8   8   STA $38           ; The parent selector can use this new kind immediately. The helpers still use the previous request.
29:B95D   8   8   LDA #$08
29:B95F   8   8   STA $33           ; Write eight. The countdown starts on the following visit.
29:B961   8   8   LDA #$04
29:B963   8   8   STA $02           ; Select downward motion.
29:B965   8   8   RTS
```

### 29:B966

Downward leg.

```asm
; Source    M   X   Instruction       Interpretation
29:B966   8   8   JSL $00D9AF       ; Integrate the dip before decrementing.
29:B96A   8   8   LDA #$01
29:B96C   8   8   STA $2F           ; Set terrain probe policy as during normal travel.
29:B96E   8   8   JSL $08CD5E       ; Resolve contact.
29:B972   8   8   LDA $2B
29:B974   8   8   BIT #$04
29:B976   8   8   BEQ $29:B97C      ; The downward leg cancels VY on floor contact only.
29:B978   8   8   STZ $1C           ; Zero vertical speed without ending the response early.
29:B97A   8   8   STZ $1D
29:B97C   8   8   DEC $33
29:B97E   8   8   BEQ $29:B981      ; Only the eighth decrement selects the next leg. Rider changes do not advance the route here.
29:B980   8   8   RTS
```

### 29:B981

Skip the return leg for a pending down command.

```asm
; Source    M   X   Instruction       Interpretation
29:B981   8   8   REP #$20
29:B983  16   8   LDA #$0140
29:B986  16   8   STA $1C           ; Temporarily install upward $0140 even for kind three.
29:B988  16   8   SEP #$20
29:B98A   8   8   LDA #$08
29:B98C   8   8   STA $33           ; Reload eight.
29:B98E   8   8   LDA $38
29:B990   8   8   CMP #$03
29:B992   8   8   BNE $29:B997      ; Other commands enter the upward leg.
29:B994   8   8   STZ $02           ; Kind three selects route load directly. The loader overwrites VY before any upward displacement can occur.
29:B996   8   8   RTS
```

### 29:B997

Other commands request the upward leg.

```asm
; Source    M   X   Instruction       Interpretation
29:B997   8   8   LDA #$06
29:B999   8   8   STA $02           ; Set motion state six.
29:B99B   8   8   RTS
```

### 29:B99C

Upward leg.

```asm
; Source    M   X   Instruction       Interpretation
29:B99C   8   8   JSL $00D9AF       ; Integrate the return step.
29:B9A0   8   8   LDA #$01
29:B9A2   8   8   STA $2F           ; Select terrain policy.
29:B9A4   8   8   JSL $08CD5E       ; Probe before counting the visit.
29:B9A8   8   8   LDA $2B
29:B9AA   8   8   BIT #$08
29:B9AC   8   8   BEQ $29:B9B2      ; Only ceiling bit $08 cancels this leg.
29:B9AE   8   8   STZ $1C           ; Stop upward motion but continue counting.
29:B9B0   8   8   STZ $1D
29:B9B2   8   8   DEC $33
29:B9B4   8   8   BEQ $29:B9B7      ; After the eighth subtraction from the timer, select route load.
29:B9B6   8   8   RTS
```

### 29:B9B7

Finish the response.

```asm
; Source    M   X   Instruction       Interpretation
29:B9B7   8   8   STZ $02           ; Clear the phase. Velocity reload and helper requests wait for another dispatch.
29:B9B9   8   8   RTS
```

### 29:B9BA

Clear the linked helpers on the next parent dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:B9BA   8   8   REP #$30
29:B9BC  16  16   LDY #$0004
29:B9BF  16  16   LDX $39,Y         ; Read the word links in reverse order. Skip zero pointers.
29:B9C1  16  16   BEQ $29:B9C9
29:B9C3  16  16   STZ $0000,X       ; Clear activation and initialization together.
29:B9C6  16  16   STZ $0002,X       ; Clear mode and gate together.
29:B9C9  16  16   DEY
29:B9CA  16  16   DEY
29:B9CB  16  16   BPL $29:B9BF
29:B9CD  16  16   SEP #$30
29:B9CF   8   8   JML $00DB4B       ; As in allocation rollback, release the placement and parent through the common tail.
```

### 29:B9D3

Synchronize all three helpers after the motion routine.

```asm
; Source    M   X   Instruction       Interpretation
29:B9D3   8   8   REP #$30
29:B9D5  16  16   LDX #$0004
29:B9D8  16  16   LDY $39,X         ; Assume all three links are valid after successful initialization.
29:B9DA  16  16   LDA $05
29:B9DC  16  16   STA $0005,Y       ; Copy the X integer word without the subpixel byte.
29:B9DF  16  16   LDA $08
29:B9E1  16  16   STA $0008,Y       ; Copy the Y integer word without the subpixel byte.
29:B9E4  16  16   DEX
29:B9E5  16  16   DEX
29:B9E6  16  16   BPL $29:B9D8
29:B9E8  16  16   SEP #$30
29:B9EA   8   8   RTS
```

### 29:B9EB

Retain the current parent selector if contact stayed constant.

```asm
; Source    M   X   Instruction       Interpretation
29:B9EB   8   8   LDA $2C
29:B9ED   8   8   CMP $35
29:B9EF   8   8   BNE $29:B9F2      ; Route load forces the mismatch by setting saved contact to $FF.
29:B9F1   8   8   RTS
```

### 29:B9F2

Select the unridden flag and selector pair.

```asm
; Source    M   X   Instruction       Interpretation
29:B9F2   8   8   LDA $2C
29:B9F4   8   8   CMP #$80
29:B9F6   8   8   BNE $29:B9FF
29:B9F8   8   8   LDA $38
29:B9FA   8   8   DEC A
29:B9FB   8   8   ASL A
29:B9FC   8   8   ASL A
29:B9FD   8   8   BRA $29:BA06      ; Index 4*(kind-1) into $06:DBED.
```

### 29:B9FF

Select the ridden pair and apply the selected pair.

```asm
; Source    M   X   Instruction       Interpretation
29:B9FF   8   8   LDA $38
29:BA01   8   8   DEC A
29:BA02   8   8   ASL A
29:BA03   8   8   ASL A
29:BA04   8   8   INC A             ; Add two for the ridden pair.
29:BA05   8   8   INC A
29:BA06   8   8   TAX
29:BA07   8   8   LDA #$C0
29:BA09   8   8   TRB $11           ; Clear the old high two bits.
29:BA0B   8   8   LDA $DBED,X
29:BA0E   8   8   TSB $11           ; Set the table flags. Only left selects bit $40.
29:BA10   8   8   LDA $DBEE,X       ; Native idle/rider selector pairs are 5/4 for up, 9/8 for right, 7/6 for down and 9/8 for left. The host extractor resolves selectors to frame indices before packaging.
29:BA13   8   8   JSL $08C690       ; Initialize the requested selector. The common active tail advances it this visit.
29:BA17   8   8   RTS
```

### 29:BA18

Issue three consecutive commands from one eight-byte row at $06:DBCD.

```asm
; Source    M   X   Instruction       Interpretation
29:BA18   8   8   LDA $38
29:BA1A   8   8   DEC A
29:BA1B   8   8   ASL A
29:BA1C   8   8   ASL A
29:BA1D   8   8   ASL A
29:BA1E   8   8   TAY               ; Y = 8*(kind-1) before widening.
29:BA1F   8   8   REP #$10
29:BA21   8  16   LDX $39           ; Load each saved 16-bit child address into X.
29:BA23   8  16   JSR $BA33
29:BA26   8  16   LDX $3B
29:BA28   8  16   JSR $BA33
29:BA2B   8  16   LDX $3D
29:BA2D   8  16   JSR $BA33         ; The third call consumes bytes four and five. The last two bytes are unused here.
29:BA30   8  16   SEP #$10
29:BA32   8   8   RTS
```

### 29:BA33

Post a selector and visibility gate to the selected child.

```asm
; Source    M   X   Instruction       Interpretation
29:BA33   8  16   LDA $DBCD,Y
29:BA36   8  16   ORA #$80          ; Mark a pending request even when the desired selector is zero.
29:BA38   8  16   STA $000B,X       ; Replace the initial subtype field with the marked selector.
29:BA3B   8  16   LDA $DBCE,Y
29:BA3E   8  16   STA $0003,X       ; A zero gate suppresses submission. It leaves the child active.
29:BA41   8  16   INY
29:BA42   8  16   INY               ; Advance to the next pair.
29:BA43   8  16   RTS
```

### 80:D008

Normal stage-effect pool dispatch for this helper class.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Start at direct page $1818. Ordinary service at $00:CF39 follows the parent pool call at $00:CEEE when the gates permit both.
80:D00D  16   8   TCD
80:D00E  16   8   SEP #$30
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Class $10 selects the word at $F653 + $20.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Proceed in 32-byte increments.
80:D025  16   8   CMP #$1D18        ; The upper bound $1D18 is exclusive.
80:D028  16   8   BCC $80:D00D
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:F72B

Helper bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F72B   8   8   JSL $03EAC3       ; Long call with byte registers to the common effect controller.
80:F72F   8   8   RTS
```

### 03:EAC3

First effect visit consumes the initial subtype.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; An initialized child skips the subtype lookup.
03:EAC7   8   8   INC $01
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; Clear +$0B for later requests.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY               ; Offset 4*subtype from $06:E7EF. Subtypes $27 to $29 index $06:E88B through $06:E896.
03:EAD0   8   8   LDA $E7EF,Y       ; Use the shared slot index $9D.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2      ; The parent cleared bits $0E, so ordinary creation falls through here.
03:EAE6   8   8   AND #$70
03:EAE8   8   8   STA $11
03:EAEA   8   8   LDA $7F8300,X
03:EAEE   8   8   AND #$0F
03:EAF0   8   8   TSB $11
03:EAF2   8   8   LDA $E7F2,Y
03:EAF5   8   8   STA $12
03:EAF7   8   8   LDA $E7F0,Y
03:EAFA   8   8   STA $16
03:EAFC   8   8   LDA $E7F1,Y       ; Initial selectors are zero, three and four in allocation order.
03:EAFF   8   8   JML $08C690       ; Initialize the selector. No ordinary gate test or submission in this path.
```

### 03:EB03

Subsequent effect visits use the mode table.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02
03:EB05   8   8   JMP ($EB08,X)     ; The parent set +$02 to $0C, the byte offset of this word.
```

### 03:EB98

Consume a pending helper request.

```asm
; Source    M   X   Instruction       Interpretation
03:EB98   8   8   LDA $0B
03:EB9A   8   8   BEQ $03:EBA6
03:EB9C   8   8   AND #$7F          ; Strip the pending flag.
03:EB9E   8   8   JSL $08C690
03:EBA2   8   8   STZ $0B           ; Acknowledge the request.
03:EBA4   8   8   BRA $03:EBAA      ; Skip ordinary advancement on a request visit.
```

### 03:EBA6

Advance an unchanged helper and check its gate.

```asm
; Source    M   X   Instruction       Interpretation
03:EBA6   8   8   JSL $08C673       ; An invisible helper still advances.
03:EBAA   8   8   LDA $03           ; A new request and a clock advance share this gate.
03:EBAC   8   8   BNE $03:EBAF
03:EBAE   8   8   RTL               ; Return with the slot still active.
```

### 03:EBAF

Submit only gated helpers.

```asm
; Source    M   X   Instruction       Interpretation
03:EBAF   8   8   JML $00D859       ; No owner check or independent release along the mode $0C path.
```

### 08:CC7F

Shared player gates and inclusive contact check.

```asm
; Source    M   X   Instruction       Interpretation
08:CC7F   8   8   PHP
08:CC80   8   8   SEP #$20
08:CC82   8   8   REP #$10
08:CC84   8  16   BIT $0CD8
08:CC87   8  16   BVS $08:CC9E      ; Bit six of $0CD8 suppresses contact.
08:CC89   8  16   LDA $0A3C
08:CC8C   8  16   BNE $08:CC9E      ; A nonzero $0A3C also suppresses it.
08:CC8E   8  16   LDA $09FF
08:CC91   8  16   AND #$7F
08:CC93   8  16   BEQ $08:CC9E      ; Require nonzero low seven bits of $09FF.
08:CC95   8  16   LDX #$09D8
08:CC98   8  16   JSL $08D865       ; Player record $09D8 in X. The hit routine supplies signed depths and magnitudes.
08:CC9C   8  16   BCS $08:CCA0
08:CC9E   8  16   PLP               ; Restore caller status on a miss.
```

### 08:CCA0

Choose the shallow vertical path.

```asm
; Source    M   X   Instruction       Interpretation
08:CCA0   8  16   REP #$20
08:CCA2  16  16   LDA $09DD
08:CCA5  16  16   SEC
08:CCA6  16  16   SBC $09FA
08:CCA9  16  16   STA $0008
08:CCAC  16  16   LDA $0006         ; Vertical overlap magnitude includes one for edge contact.
08:CCAF  16  16   CMP #$0008
08:CCB2  16  16   BCC $08:CCDC      ; Values below eight permit top or underside response. Deeper contact goes through lateral correction instead.
```

### 08:CCDC

Establish support on top of the platform.

```asm
; Source    M   X   Instruction       Interpretation
08:CCDC  16  16   LDX #$0008
08:CCDF  16  16   LDY $0002
08:CCE2  16  16   BPL $08:CCFE      ; A nonnegative signed vertical result selects the underside.
08:CCE4  16  16   LDA #$0001
08:CCE7  16  16   TSB $2C           ; Set bit zero. This word operation leaves +$2D unchanged.
08:CCE9  16  16   LDX #$0004
08:CCEC  16  16   LDA $0006
08:CCEF  16  16   CMP #$0004
08:CCF2  16  16   BCC $08:CCF7
08:CCF4  16  16   LDA #$0003
08:CCF7  16  16   DEC A             ; Subtract one from the capped magnitude. Apply a correction of zero to two pixels upward through $CD21.
08:CCF8  16  16   EOR #$FFFF
08:CCFB  16  16   INC A
08:CCFC  16  16   BRA $08:CD21
```

### 08:CECF

Choose a wall mask from the signed horizontal probe.

```asm
; Source    M   X   Instruction       Interpretation
08:CECF   8  16   PHP               ; Save the contact flags while computing the mask.
08:CED0   8  16   LDX $2C           ; X names the probed parent from scratch +$2C.
08:CED2   8  16   LDA #$01
08:CED4   8  16   BIT $29,X         ; The horizontal difference at $08:CE4E selects center minus or plus radius at $08:CE69 or $08:CE6F. The value stored at $08:CE73 selects mask one when nonnegative and two when negative.
08:CED6   8  16   BPL $08:CEDA
08:CED8   8  16   LDA #$02
08:CEDA   8  16   PLP               ; Restore contact flags.
```

### 08:CEDB

Merge a positive wall result into the parent contact byte.

```asm
; Source    M   X   Instruction       Interpretation
08:CEDB   8  16   BEQ $08:CEE9      ; The zero and negative paths at $CEE9 and $CEF5 clear the selected bit.
08:CEDD   8  16   BMI $08:CEF5
08:CEDF   8  16   ORA $2B,X
08:CEE1   8  16   STA $2B,X         ; The positive path sets it.
08:CEE3   8  16   JSR $CEA8
08:CEE6   8  16   LDA #$01
08:CEE8   8  16   RTS
```

### 08:D030

Ceiling mask write.

```asm
; Source    M   X   Instruction       Interpretation
08:D030   8  16   LDX $2C
08:D032   8  16   LDA #$08
08:D034   8  16   ORA $2B,X
08:D036   8  16   STA $2B,X         ; Merge bit three into terrain contact.
```

### 08:D193

Floor mask write.

```asm
; Source    M   X   Instruction       Interpretation
08:D193   8  16   LDX $2C
08:D195   8  16   LDA #$04
08:D197   8  16   ORA $2B,X
08:D199   8  16   STA $2B,X         ; Merge bit two into terrain contact.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/objects/x2-lift-platform.md`
- `docs/objects/x2-lift-platform-source.json`
- `docs/levels/native-spatial-triggers.md`
- `tools/parity/extract_lift_platform_source.py`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Objects.X2/Module.cs`
- `XSharp.Objects.X2/LiftPlatform.cs`
- `XSharp.Objects.X2/LiftPlatformThruster.cs`
- `XSharp.Objects.X2/Assets/Objects/LiftPlatform.control.json`
- `XSharp.Tests/LiftPlatformFacingTests.cs`
- `XSharp.Tests/LiftPlatformRespawnTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`

## Open questions

- The normal data bank is $06, established by $00:8038 through $00:803B. The route pointer at +$36 uses this bank. The pinned control JSON matches all five routes, four velocity pairs, four facing flags and twelve helper selector and gate pairs. The ROM indexes the raw subtype and assumes valid data. LiftPlatform.OnSpawn explicitly rejects subtypes above four.
- Static placements are stage in hex followed by decimal event index and subtype. Stage $04 has 56/4 and 63/4 at $29:E437 and $29:E46B. Stage $06 has 1/2 at $29:E929. Stage $08 has 40/1, 47/1, 63/0, 66/2 and 90/0 at $29:F1E1, $29:F217, $29:F28F, $29:F2A7 and $29:F358. Stage $09 has 25/2 at $29:F5C4. Stage $0B has 22/3 and 33/3 at $29:FAC8 and $29:FB18. These placements establish data coverage only. They do not establish activation in a playthrough.
- MMXCoreLoader exports original_object placements. LevelEntityLoader applies StageObjectEnabled. BaseEngine.AddObjectEvent uses the content factory under ENABLE_ENEMIES. X2ObjectsModule.Register binds $62 to LiftPlatform. Compare the exported placement and host activation gates separately.
- LiftPlatform.HasRider checks a live player without upward motion, strict horizontal overlap and a one-pixel top tolerance. Compare touching edges, shallow penetration and disabled player states against $08:CC7F. The host and ROM both sample before normal motion. A rider already present at route load should not advance the route on held contact.
- LiftPlatform.Move clears horizontal speed for either blocked side and vertical speed on either vertical block. The ROM tests $06 for horizontal cancellation during normal travel. Check right-only and floor-only contacts, plus opposite-side contact during the response, before assuming matching motion. This difference in tests does not establish a reachable divergence on any particular route.
- The host checks remaining global entity capacity. The ROM needs three slots in the shared forty-record effect pool. The host uses the same biased position bounds when KillOnOffscreen is set, calls RetireForProximity on range failure, removes helpers in OnDeath, and LiftPlatformThruster checks the owner. Compare allocation exhaustion and the interval between range failure and actual release. In the ROM the helpers may still run before state four clears their first four bytes.
- Review is static. Facing and respawn tests were read only. Restricted pool updates, interrupted creation, runtime collision outcomes, actual visit timing and streaming reactivation remain untraced.
