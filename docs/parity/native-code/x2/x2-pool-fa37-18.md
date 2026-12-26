# X2 — Agile projectile launch heights and marker-controlled flight

X2 USA uses $18 in the $FA37 hostile projectile table. No stage event category directly selects this pool. The type 3 $36 controller has seven placements in stages $01,$02,$04,$05,$06,$07,$08. The roaming selection may keep Agile in the parent slot. Its phase two, action four, nested step two issues a single projectile request when the parent marker becomes negative. Owner Y minus 32 compared with player Y selects a high or low origin. Facing controls both the 42-pixel horizontal offset and the four-pixel signed speed. A separate projectile marker controls the transition into flight. Both interaction services run even on ticks that skip the visibility refresh. This control path distinguishes the Agile shot from the unrelated type 3 $18 creation at $07:A71B using the actor allocator $00DAE5.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hostile projectile, stride $40 | +$00 | 1 | Nonzero indicates occupancy. Negative permits an update in restricted mode. The normal constructor increments a zero byte to one. | `80:D162`, `80:D184`, `80:D188`, `00:DB69` |
| Hostile projectile, stride $40 | +$01 | 1 | Lifecycle, zero for initialization and any nonzero for active dispatch. This handler writes two. | `04:D591`, `04:D597`, `00:DB69` |
| Hostile projectile, stride $40 | +$02 | 1 | Raw action offset. Zero waits for a marker and two moves. The launcher relies on the cleared state from slot release rather than explicitly resetting this byte. | `04:D5FB`, `04:D620`, `00:DB6B` |
| Hostile projectile, stride $40 | +$04 | 3 | Fractional X then the two integer bytes. Add the spawn offset to the integer word and move with signed fixed-point addition. | `00:D9E6`, `00:D9EA`, `00:D9F6`, `00:D9FE`, `04:D5D5` |
| Hostile projectile, stride $40 | +$08 | 2 | Integer Y. Initial offset depends on subtype. The flight action does not adjust vertical position. | `04:D5C4`, `04:D5C6`, `80:D1B0` |
| Hostile projectile, stride $40 | +$0A | 1 | Hostile projectile table selector $18. | `80:D1BA` |
| Hostile projectile, stride $40 | +$0B | 1 | Height and sequence selector, zero for Y minus 94 and one for Y minus 55. The offset test treats any nonzero as the second case. | `04:D5BC`, `04:D5E9` |
| Hostile projectile, stride $40 | +$0E | 1 | Activity byte. Common finish writes $81 in range or zero outside. Scheduler clears only bit 7. Zero on active entry releases. | `80:D1B8`, `04:D5F3`, `00:D856`, `00:D882` |
| Hostile projectile, stride $40 | +$0F | 1 | Marker. The incoming high bit changes action before the script tick. The post-tick low nibble determines collision shape. | `04:D61A`, `04:D62E`, `00:DB6D` |
| Hostile projectile, stride $40 | +$11 | 1 | Inherited flags ORed with the masked record. M16 BIT at +$10 tests bit 6 of +$11 via overflow. | `04:D5B5`, `04:D5CB`, `04:D5DA` |
| Hostile projectile, stride $40 | +$12 | 1 | Finish selector four, feeding the program-bank table at $00:D88F. | `04:D59B`, `00:D886` |
| Hostile projectile, stride $40 | +$16 | 1 | Sequence group $45. | `04:D5E7` |
| Hostile projectile, stride $40 | +$18 | 1 | Byte copied from record $5A of the $7F:8200 runtime table. | `04:D5AB` |
| Hostile projectile, stride $40 | +$1A | 2 | Signed 8.8 horizontal speed. $0400 for bit 6 set, $FC00 for clear. | `04:D5E1`, `00:D9E8` |
| Hostile projectile, stride $40 | +$20 | 2 | Effective data-bank collision pointer $E0CC plus four times the marker low nibble. | `04:D639`, `08:D866`, `08:D89E` |
| Hostile projectile, stride $40 | +$22 | 4 | Two previous integer position words saved by the regular pass. | `80:D1AE`, `80:D1B2` |
| Hostile projectile, stride $40 | +$26 | 1 | Contact parameter initialized to one. | `04:D5A5` |
| Hostile projectile, stride $40 | +$27 | 1 | Health initialized to $7F. The primary service clears bit 7 before it tests for zero. | `04:D59F`, `08:D79C`, `08:D7A0`, `08:D754` |
| Hostile projectile, stride $40 | +$28 | 1 | Receiver index reset to zero. | `04:D5A1` |
| Hostile projectile, stride $40 | +$2C | 2 | Interaction state word cleared at release. | `00:DB6F` |
| Hostile projectile, stride $40 | +$30 | 1 | A nonzero value suppresses the player-shot scan. | `08:D7A4` |
| Created projectile at X | +$00 | 1 | Activation byte incremented once after a successful allocator return. | `04:BD3E` |
| Created projectile at X | +$0A | 1 | Local ID byte written as $18. | `04:BD43` |
| Created projectile at X | +$0B | 1 | Temporary copy of the owner's flags replaced by the height selector before dispatch. | `04:BD4B`, `04:BD63` |
| Created projectile at X | +$11 | 1 | Copy of the owner's +$34 direction mask. | `04:BD48` |
| Created projectile at X | +$05 | 2 | Initial owner X coordinate. | `08:E2D6` |
| Created projectile at X | +$08 | 2 | Initial owner Y coordinate. | `08:E2DB` |
| Roaming owner direct page | +$02 | 1 | Parent combat action offset. Four selects the sequence that can create $18. | `04:B910` |
| Roaming owner direct page | +$03 | 1 | Nested action. Changes from two to four before the allocation attempt. | `04:B9D8`, `04:B9E9`, `04:B9F6` |
| Roaming owner direct page | +$08 | 2 | Creator Y in pixels. The comparison uses the word minus 32. The copy uses the unmodified word. | `04:BD53`, `08:E2D9` |
| Roaming owner direct page | +$0F | 1 | Negative creator marker fires once on this action path. | `04:B9F0` |
| Roaming owner direct page | +$33 | 1 | Follow-up delay set to fifteen before the request. | `04:B9FA` |
| Roaming owner direct page | +$34 | 1 | Direction mask with bit 6 set when player X is at least the owner's X. | `04:BCBC`, `04:BCCE`, `04:BD46` |
| Low WRAM | $09CC | 1 | Only odd ticks run the wide finish after active collision checks. | `04:D60B` |
| Low WRAM | $09DD | 2 | Player X for the creator's facing service. | `04:BCC2` |
| Low WRAM | $09E0 | 2 | Player Y in pixels for the launch height comparison. | `04:BD58` |
| Low WRAM | $1E5D | 2 | Camera X used by the horizontal activity window. | `00:D839` |
| Low WRAM | $1E60 | 2 | Camera Y used by the vertical activity window. | `00:D848` |
| Low WRAM | $1F1D | 1 | Nonzero suppresses the secondary contact probe. | `08:D75C` |
| Low WRAM | $1F26 | 1 | Select the restricted scheduler when nonzero. Rechecked between candidates. | `80:CECA`, `80:D169`, `80:D197` |
| Data bank $06 | $E0CC | 4 | Base descriptor, stride four. Offsets two and three supply the horizontal and vertical extents. The arithmetic can address starts through $E108. | `04:D636`, `08:D8A5`, `08:D8B0` |
| Hostile projectile, stride $40 | +$13 | 1 | Sequence timer. The update service decrements it before choosing whether to replace the marker. | `08:C677`, `08:C6C9` |
| Hostile projectile, stride $40 | +$14 | 2 | Local sequence pointer advanced when the timer expires. | `08:C681`, `08:C6C1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA67` | `10 FB` | `80` | `80:FB10` | `80:D1BE` | Word at $FA37 plus twice selector $18 points inside bank $80. |
| `80:FB11` | `91 D5 04` | encoded | `04:D591` | `80:FB10` | Long operand linking this bridge to its handler. |
| `04:D5EC` | `90 C6 08` | encoded | `08:C690` | `04:D5EB` | Long selector call for the first animation record. |
| `04:D5F0` | `34 D8 00` | encoded | `00:D834` | `04:D5EF` | Finish after initialization. |
| `04:D5F8` | `67 DB 00` | encoded | `00:DB67` | `04:D5F7` | Release a projectile with zero activity. |
| `04:D601` | `2C D6` | `04` | `04:D62C` | `04:D600` | Bank $04 helper called immediately after the selected action. |
| `04:D604` | `9A D7 08` | encoded | `08:D79A` | `04:D603` | First common interaction call. |
| `04:D608` | `52 D7 08` | encoded | `08:D752` | `04:D607` | Second common interaction call. |
| `04:D612` | `34 D8 00` | encoded | `00:D834` | `04:D611` | Odd-tick finish. |
| `04:D616` | `1A D6` | `04` | `04:D61A` | `04:D5FD` | Offset $00 selects animation windup. |
| `04:D618` | `27 D6` | `04` | `04:D627` | `04:D5FD` | Offset $02 selects horizontal flight. |
| `04:D623` | `73 C6 08` | encoded | `08:C673` | `04:D622` | Tick the sequence even when the old marker starts flight. |
| `04:D628` | `E3 D9 00` | encoded | `00:D9E3` | `04:D627` | Horizontal integrator. |
| `04:BD33` | `1C DB 00` | encoded | `00:DB1C` | `04:BD32` | Projectile allocation call with a checked failure branch. |
| `04:BD69` | `D4 E2 08` | encoded | `08:E2D4` | `04:BD68` | Position copy with word accumulator and wide indices. |
| `80:FBFA` | `68 FD` | `80` | `80:FD68` | `80:D225` | Roaming Hunter selector $36 in the separate type 3 table. |
| `80:FD69` | `93 B7 04` | encoded | `04:B793` | `80:FD68` | Long operand entering the shared parent. |
| `04:B7A1` | `06 B9` | `04` | `04:B906` | `04:B79C` | Parent phase two reaches the combat path. |
| `04:B9DD` | `E7 B9` | `04` | `04:B9E7` | `04:B9DA` | Offset zero sets up the launch pose. |
| `04:B9DF` | `F0 B9` | `04` | `04:B9F0` | `04:B9DA` | Offset two waits for the projectile marker. |
| `04:BA06` | `32 BD` | `04` | `04:BD32` | `04:BA05` | The parent makes one bank-local call to request projectile $18. |
| `04:B960` | `D8 B9` | `04` | `04:B9D8` | `04:B912` | Action offset four branches into the parent firing sequence. |
| `04:B9EE` | `2D BC` | `04` | `04:BC2D` | `04:B9ED` | Begin the attack by setting parent sequence three. |
| `04:BA09` | `32 BC` | `04` | `04:BC32` | `04:BA08` | Tick the parent sequence after either spawn outcome. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Restricted update loop. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Regular update loop. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Overlap probe against one eligible player shot. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Overlap probe against the ordinary player slot. |
| `08:D785` | `65 D8 08` | encoded | `08:D865` | `08:D784` | Overlap probe against the alternate body. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1BA

Resolve the local ID in the active slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; The word at $FA37 plus twice the projectile ID selects the bank $80 bridge.
```

### 80:FB10

Cross the bank boundary and return to the local caller.

```asm
; Source    M   X   Instruction       Interpretation
80:FB10   8   8   JSL $04D591       ; Call the selected handler with the active direct page.
80:FB14   8   8   RTS
```

### 80:D1AA

Snapshot coordinates before a regular projectile call.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save integer X and then Y to the previous-position words.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear activity bit 7 before reading the ID.
```

### 04:D591

Initialize the spawned projectile once.

```asm
; Source    M   X   Instruction       Interpretation
04:D591   8   8   LDX $01
04:D593   8   8   BNE $04:D5F3      ; Any nonzero lifecycle goes directly to the update gate.
04:D595   8   8   LDA #$02
04:D597   8   8   STA $01           ; Select lifecycle two.
04:D599   8   8   LDA #$04
04:D59B   8   8   STA $12
04:D59D   8   8   LDA #$7F
04:D59F   8   8   STA $27           ; Set health $7F, receiver zero and contact value one.
04:D5A1   8   8   STZ $28
04:D5A3   8   8   LDA #$01
04:D5A5   8   8   STA $26
04:D5A7   8   8   LDA $7F825A
04:D5AB   8   8   STA $18           ; Copy record byte from $7F:825A.
04:D5AD   8   8   LDA $7F835A
04:D5B1   8   8   AND #$F1
04:D5B3   8   8   ORA #$0A
04:D5B5   8   8   TSB $11           ; OR inherited flags with (($7F:835A AND $F1) OR $0A), preserving existing set bits.
04:D5B7   8   8   REP #$20
04:D5B9  16   8   LDA #$FFA2
04:D5BC  16   8   LDX $0B
04:D5BE  16   8   BEQ $04:D5C3      ; Subtype zero uses -94, other values -55.
04:D5C0  16   8   LDA #$FFC9
04:D5C3  16   8   CLC
04:D5C4  16   8   ADC $08
04:D5C6  16   8   STA $08           ; Add that signed word to integer Y.
04:D5C8  16   8   LDA #$002A
04:D5CB  16   8   BIT $10           ; In M16, BIT at +$10 places +$11 bit 6 into V.
04:D5CD  16   8   BVS $04:D5D2
04:D5CF  16   8   LDA #$FFD6
04:D5D2  16   8   CLC
04:D5D3  16   8   ADC $05
04:D5D5  16   8   STA $05           ; Apply horizontal offset +42 if set, -42 otherwise.
04:D5D7  16   8   LDA #$0400
04:D5DA  16   8   BIT $10
04:D5DC  16   8   BVS $04:D5E1
04:D5DE  16   8   LDA #$FC00
04:D5E1  16   8   STA $1A           ; Likewise set horizontal velocity to +4 or -4 in 8.8 format.
04:D5E3  16   8   SEP #$20
04:D5E5   8   8   LDA #$45
04:D5E7   8   8   STA $16
04:D5E9   8   8   LDA $0B
04:D5EB   8   8   JSL $08C690       ; Group $45 takes the subtype as its sequence selector.
04:D5EF   8   8   JML $00D834       ; Tail-call the common finish before the first active check.
```

### 04:D5F3

Require activity on each later visit.

```asm
; Source    M   X   Instruction       Interpretation
04:D5F3   8   8   LDA $0E
04:D5F5   8   8   BNE $04:D5FB      ; Nonzero enters the update path.
04:D5F7   8   8   JML $00DB67       ; Zero releases the slot via the common routine.
```

### 04:D5FB

Run the action, local helper and two collision services before the parity gate.

```asm
; Source    M   X   Instruction       Interpretation
04:D5FB   8   8   LDX $02
04:D5FD   8   8   JSR ($D616,X)     ; Use +$02 directly as the byte offset of the action word.
04:D600   8   8   JSR $D62C         ; The local helper runs for either action.
04:D603   8   8   JSL $08D79A       ; Probe eligible player shots.
04:D607   8   8   JSL $08D752       ; Then check contact against the player or alternate body.
04:D60B   8   8   LDA $09CC
04:D60E   8   8   LSR A
04:D60F   8   8   BCC $04:D615      ; Low clock bit clear bypasses only the final call.
04:D611   8   8   JML $00D834       ; On odd ticks tail-call the same finish used at setup.
```

### 04:D615

Return on an even tick.

```asm
; Source    M   X   Instruction       Interpretation
04:D615   8   8   RTL               ; The action and both interaction services already ran.
```

### 00:DB1C

Reserve one of eight projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Start at $1318 with word registers.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; A zero header returns through $00DAFF.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Each record occupies $40 bytes.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Stop at $1518 exclusive.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Exhaustion reports one and Z clear with X16.
00:DB35   8  16   RTL
```

### 00:DAFF

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M8 and Z while preserving the wide slot index.
00:DB01   8  16   RTL
```

### 04:D61A

Test the current animation marker and advance the sequence.

```asm
; Source    M   X   Instruction       Interpretation
04:D61A   8   8   LDA $0F
04:D61C   8   8   BPL $04:D622      ; A clear sign bit leaves the action unchanged.
04:D61E   8   8   LDA #$02
04:D620   8   8   STA $02           ; A negative marker queues action two.
04:D622   8   8   JSL $08C673       ; Still tick the sequence after selecting the next action. There is no movement on this transition visit.
04:D626   8   8   RTS
```

### 04:D627

Apply horizontal movement in the second action.

```asm
; Source    M   X   Instruction       Interpretation
04:D627   8   8   JSL $00D9E3       ; Use the stored signed 8.8 horizontal speed. No local animation step is performed here.
04:D62B   8   8   RTS
```

### 04:D62C

Select the collision descriptor after either action.

```asm
; Source    M   X   Instruction       Interpretation
04:D62C   8   8   REP #$20
04:D62E  16   8   LDA $0F           ; The word contains +$0F and +$10.
04:D630  16   8   AND #$000F        ; Retain only the marker's low nibble.
04:D633  16   8   ASL A
04:D634  16   8   ASL A             ; Multiply by four for the byte displacement.
04:D635  16   8   CLC
04:D636  16   8   ADC #$E0CC
04:D639  16   8   STA $20           ; Store $E0CC plus the displacement into the current slot, immediately before collision processing.
04:D63B  16   8   SEP #$20
04:D63D   8   8   RTS
```

### 04:BD32

Request an enemy projectile from the attack code.

```asm
; Source    M   X   Instruction       Interpretation
04:BD32   8   8   JSL $00DB1C       ; Allocator returns M8 and X16. The next branch consumes Z.
```

### 04:BD36

Create a slot only on allocation success.

```asm
; Source    M   X   Instruction       Interpretation
04:BD36   8  16   BNE $04:BD6C      ; Failure jumps directly to width restoration and return.
04:BD38   8  16   LDA #$72
04:BD3A   8  16   JSL $00851E
04:BD3E   8  16   INC $0000,X       ; Activate the returned slot after issuing the service request.
04:BD41   8  16   LDA #$18
04:BD43   8  16   STA $000A,X       ; Write projectile ID $18.
04:BD46   8  16   LDA $34
04:BD48   8  16   STA $0011,X
04:BD4B   8  16   STA $000B,X       ; The copy of parent +$34 to the subtype is temporary. It is retained as child flags.
04:BD4E   8  16   REP #$21          ; Clear carry and use word arithmetic.
04:BD50  16  16   LDY #$0000
04:BD53  16  16   LDA $08
04:BD55  16  16   ADC #$FFE0
04:BD58  16  16   CMP $09E0
04:BD5B  16  16   BCS $04:BD60      ; Unsigned owner Y minus 32 at least player Y preserves subtype zero. Otherwise select one.
04:BD5D  16  16   LDY #$0001
04:BD60  16  16   SEP #$20
04:BD62   8  16   TYA
04:BD63   8  16   STA $000B,X       ; Overwrite the temporary subtype byte.
04:BD66   8  16   REP #$20
04:BD68  16  16   JSL $08E2D4       ; Copy the owner's two integer coordinates with M16 and X16.
04:BD6C  16  16   SEP #$30          ; Restore both register widths.
04:BD6E   8   8   RTS
```

### 08:E2D4

Initialize the projectile origin from its creator.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Copy the integer X word only.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Copy integer Y before the projectile applies its own offsets.
08:E2DE  16  16   RTL
```

### 00:D834

Use the wide camera-relative activity test.

```asm
; Source    M   X   Instruction       Interpretation
00:D834   8   8   REP #$20
00:D836  16   8   SEC
00:D837  16   8   LDA $05
00:D839  16   8   SBC $1E5D
00:D83C  16   8   CLC
00:D83D  16   8   ADC #$0060
00:D840  16   8   CMP #$01C0
00:D843  16   8   BCS $00:D854      ; Require unsigned X minus camera X plus 96 to be below 448.
00:D845  16   8   SEC
00:D846  16   8   LDA $08
00:D848  16   8   SBC $1E60
00:D84B  16   8   CLC
00:D84C  16   8   ADC #$0050
00:D84F  16   8   CMP #$0180
00:D852  16   8   BCC $00:D87E      ; Also require unsigned Y minus camera Y plus 80 to be below 384.
00:D854  16   8   SEP #$20
00:D856   8   8   STZ $0E           ; Outside either interval set activity zero. Release occurs on the subsequent handler call.
00:D858   8   8   RTL
```

### 00:D87E

Complete the in-range path.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set activity $81. Clearing its top bit in the scheduler still leaves one.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Read the local finish index, initialized to four here.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)
```

### 00:DB67

Clear the projectile slot header and transient fields.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Reset occupancy and lifecycle.
00:DB6B  16   8   STZ $02           ; Reset nested states.
00:DB6D  16   8   STZ $0E           ; Clear activity and marker.
00:DB6F  16   8   STZ $2C           ; Also clear the word at +$2C.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:D79A

Primary projectile interaction.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Normalize health to seven bits.
08:D7A2   8  16   BEQ $08:D7D0
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Skip the scan with +$30 nonzero or zero activity.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0
08:D7AC   8  16   LDX #$10D8        ; Start at $10D8.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Only occupied and eligible targets reach the overlap test.
08:D7BB   8  16   JSL $08D865
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; Carry set transfers to hit resolution.
```

### 08:D7C4

Step through the player shot pool.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Advance $40.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318        ; Exclude $1318, the first hostile projectile slot.
08:D7CE  16  16   BCC $08:D7AF
08:D7D0  16  16   SEP #$30          ; Normalize the return widths on a miss.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:D752

Check player contact after the shot probe.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Skip if health has fallen to zero.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; The global contact gate must be clear.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777      ; A nonzero player mode byte selects the alternate target.
08:D76B   8  16   LDX #$09D8        ; Ordinary contact uses player slot $09D8.
08:D76E   8  16   JSL $08D865
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963         ; Transfer on overlap.
```

### 08:D777

Test the alternate body when selected.

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8
08:D77A   8  16   BEQ $08:D795      ; Skip if inactive.
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795
08:D781   8  16   LDX #$0CC8        ; Use slot $0CC8 when eligible.
08:D784   8  16   JSL $08D865
08:D788   8  16   BCC $08:D795
08:D78A   8  16   LDA $0CD2
08:D78D   8  16   BEQ $08:D792      ; Its selector determines the contact path.
08:D78F   8  16   JMP $DA72
```

### 08:D792

Alternate contact with selector zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D792   8  16   JMP $DA28         ; Transfer to the local resolution routine.
```

### 08:D795

Return from a missed or suppressed interaction.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; Restore byte indices.
08:D797   8   8   LDA #$00
08:D799   8   8   RTL
```

### 80:D15A

Iterate hostile projectile candidates.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318
80:D15F  16   8   TCD               ; Point D at the slot and force both registers to byte size.
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169
80:D166   8   8   JSR $D1AA         ; Call the snapshot and dispatch path if occupied.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; Check the global pass flag after each slot.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Step by $40 up to $1518 exclusive.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restrict calls while the scheduler flag is raised.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197
80:D188   8   8   BPL $80:D18F      ; Only negative occupied records still run their action.
80:D18A   8   8   JSR $D1B4         ; Skip the position snapshot for this path.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Handle the remaining restricted candidates.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Require activity bit 7 for the alternate finish.
80:D193   8   8   JSL $00D859       ; Use the narrower camera test without calling the handler.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; The scheduler may resume ordinary mode mid-scan.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 00:D9E3

Integrate the signed velocity across the fractional and integer X bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E3   8   8   PHP
00:D9E4   8   8   REP #$21
00:D9E6  16   8   LDA $04
00:D9E8  16   8   ADC $1A           ; Add speed to the fractional and low integer bytes together.
00:D9EA  16   8   STA $04
00:D9EC  16   8   SEP #$20
00:D9EE   8   8   BIT $1B
00:D9F0   8   8   BMI $00:D9FA      ; Check the high byte's sign without disturbing carry.
00:D9F2   8   8   LDA $06
00:D9F4   8   8   ADC #$00          ; For positive motion add only the carry.
00:D9F6   8   8   STA $06
00:D9F8   8   8   PLP               ; Restore caller status.
```

### 00:D9F9

Finish nonnegative movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F9   8   8   RTL               ; Return after restoring widths.
```

### 00:D9FA

Propagate negative speed to high X.

```asm
; Source    M   X   Instruction       Interpretation
00:D9FA   8   8   LDA $06
00:D9FC   8   8   ADC #$FF          ; Add $FF and carry to sign-extend the velocity.
00:D9FE   8   8   STA $06
00:DA00   8   8   PLP               ; Restore status.
```

### 00:DA01

Finish negative movement.

```asm
; Source    M   X   Instruction       Interpretation
00:DA01   8   8   RTL               ; Return to the flight action.
```

### 80:D221

Resolve the separate type 3 creator.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Local actor $36 indexes $FB8E at byte offset $6C.
```

### 80:FD68

Call the roaming Hunter selector.

```asm
; Source    M   X   Instruction       Interpretation
80:FD68   8   8   JSL $04B793       ; Enter the shared $36 handler.
80:FD6C   8   8   RTS
```

### 04:B793

Separate the creator's nonzero role.

```asm
; Source    M   X   Instruction       Interpretation
04:B793   8   8   LDA $0B
04:B795   8   8   BEQ $04:B79A      ; Only parameter zero enters the primary phase table.
04:B797   8   8   JMP $BBE8         ; The secondary role branches elsewhere.
```

### 04:B79A

Select a parent lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
04:B79A   8   8   LDX $01
04:B79C   8   8   JMP ($B79F,X)     ; Phase two enters the combat dispatcher.
```

### 04:B9D8

Dispatch the producing action.

```asm
; Source    M   X   Instruction       Interpretation
04:B9D8   8   8   LDX $03
04:B9DA   8   8   JMP ($B9DD,X)     ; The first two word entries prepare and test the launch marker.
```

### 04:B9E7

Prepare launch.

```asm
; Source    M   X   Instruction       Interpretation
04:B9E7   8   8   LDA #$02
04:B9E9   8   8   STA $03           ; Advance to the marker check.
04:B9EB   8   8   LDA #$03
04:B9ED   8   8   JMP $BC2D         ; Request parent sequence three.
```

### 04:B9F0

Set the owner's movement and issue the projectile request.

```asm
; Source    M   X   Instruction       Interpretation
04:B9F0   8   8   LDA $0F
04:B9F2   8   8   BPL $04:BA08      ; A clear marker sign bit skips the transition and spawn.
04:B9F4   8   8   LDA #$04
04:B9F6   8   8   STA $03           ; Queue the next parent step before requesting a slot.
04:B9F8   8   8   LDA #$0F
04:B9FA   8   8   STA $33           ; Seed the following delay with fifteen.
04:B9FC   8   8   REP #$20
04:B9FE  16   8   LDA #$0800
04:BA01  16   8   STA $1C
04:BA03  16   8   SEP #$20
04:BA05   8   8   JSR $BD32         ; The owner has already advanced if the pool is full.
04:BA08   8   8   JMP $BC32         ; Continue with the same parent sequence tail after the attempt.
```

### 04:B906

Select the primary combat action.

```asm
; Source    M   X   Instruction       Interpretation
04:B906   8   8   JSL $08E2E5
04:B90A   8   8   LDA $7F8349
04:B90E   8   8   STA $11
04:B910   8   8   LDX $02           ; Load the current owner's action byte.
04:B912   8   8   JSR ($B95C,X)     ; Offset four reaches the firing sequence.
```

### 04:BC2D

Initialize the selected owner sequence.

```asm
; Source    M   X   Instruction       Interpretation
04:BC2D   8   8   JSL $08C690       ; Pass the requested selector to the common script initializer.
04:BC31   8   8   RTS
```

### 04:BC32

Advance the owner sequence.

```asm
; Source    M   X   Instruction       Interpretation
04:BC32   8   8   JSL $08C673       ; The caller returns to the common combat tail after this tick.
04:BC36   8   8   RTS
```

### 04:BCBA

Set the creator facing bit.

```asm
; Source    M   X   Instruction       Interpretation
04:BCBA   8   8   LDA #$40
04:BCBC   8   8   TRB $34           ; Clear bit 6 only.
04:BCBE   8   8   REP #$20
04:BCC0  16   8   LDX #$00
04:BCC2  16   8   LDA $09DD
04:BCC5  16   8   CMP $05
04:BCC7  16   8   BCC $04:BCCB      ; If player X is unsigned less than owner X keep it cleared.
04:BCC9  16   8   LDX #$40
04:BCCB  16   8   SEP #$20
04:BCCD   8   8   TXA
04:BCCE   8   8   TSB $34           ; Otherwise set bit 6 in +$34. This is the flag copied by the projectile factory.
04:BCD0   8   8   RTL
```

### 80:CECA

Select the projectile scheduler mode.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; Zero runs the normal loop.
80:CECF   8   8   JSR $D17C         ; Otherwise enter the restricted pass.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Enter the regular projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Scan all occupied candidates.
```

### 08:D865

Check that the acting slot has a collision pointer.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; Use the +$20 word as a data-bank address.
08:D868   8  16   BNE $08:D86D
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; A zero pointer yields no overlap.
08:D86C   8  16   RTL
```

### 08:D86D

Require a target descriptor too.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; Check the selected slot at X.
08:D870   8  16   BNE $08:D875
08:D872   8  16   PLY
08:D873   8  16   CLC               ; No target descriptor means carry clear.
08:D874   8  16   RTL
```

### 08:D875

Prepare the collision boxes used by both interaction calls.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X
08:D87B  16  16   STA $0004
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05           ; Copy the projectile's integer X and Y to scratch after the target coordinates.
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X
08:D89E   8  16   LDX $20           ; X becomes the projectile descriptor pointer.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD
08:D8A5   8  16   LDA $0002,X       ; Add byte two of both records to form the horizontal extent sum.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Byte three supplies the vertical extents.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
```

### 08:C673

Update the sequence timer and calculate the next record address.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement +$13 before choosing whether to advance.
08:C679   8   8   BNE $08:C6D8      ; A nonzero timer bypasses all marker replacement.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Advance by three bytes on expiry.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; The old marker sign controls whether to apply the additional relative offset.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)
08:C68E  16   8   BRA $08:C6C1
```

### 08:C690

Set the initial sequence or accept the next record pointer.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C         ; Isolate the group byte at +$16.
08:C69F  16  16   ASL A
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
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double the requested selector to locate its relative word.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y
08:C6BF  16  16   ADC $14
08:C6C1  16  16   STA $14           ; Save the new sequence pointer.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13
08:C6C9   8   8   LDY #$01          ; Set the timer from the new record.
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Update the marker read by $04:D61A and $04:D62C.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; Restore caller widths after restoring the data bank.
```

### 08:C6DA

End the common sequence service.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Return to the projectile controller.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-actor-garakuta-robot.md`
- `docs/parity/native-code/x2/x2-actor-sole-solar.md`

## Open questions

- The seven placements are candidates for the shared Hunter selector. They do not establish where Agile is selected in a live run. The projectile has no independent placement count.
- The reviewed CPU paths establish the marker tests and order, with no measured animation duration, hit outcome or pool occupancy. Other code may change activity or the slot between calls.
- The low nibble permits sixteen displacement values. No claim is made that every value is generated or that all following records belong exclusively to this controller. The descriptor addresses assume ordinary data bank $06 as initialized at $00:8038.
