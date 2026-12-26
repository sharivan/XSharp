# X2 — Four synchronized stage presentation actors

X2 USA 637079014421563283cded6aeaa0604597b2e33c. None of the 550 packaged type 3 placements uses $69. A separate stage presentation path calls $01:8098 from $00:BA87 to create four $69 records with ordinals 3 down to 0. Each of the four five-byte rows supplies flags and fixed coordinates. After staggered starts the records poll the same byte at $0D32. The parent sets this byte before scanning the actors, which switch to sequence one and later release on a negative marker. This is a static construction path. No run or rendered content was observed.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00D2 | 1 | Route offset zero classifies the stage, two enters presentation and four selects direct setup. | `00:96F5`, `00:970F`, `00:9724` |
| Low WRAM | $00D3 | 1 | Even offset into nine presentation words. Phases zero through $0C lead to the gate write. | `00:B9DB`, `00:BAA3`, `00:BABA`, `00:BAE0`, `00:BAF5`, `00:BB16`, `00:BB27` |
| Low WRAM | $00D4 | 1 | Nested selector used during phase $0C. Zero sends the signal and changes to two. | `00:BB2B`, `00:BB8E`, `00:BB92` |
| Low WRAM | $1FAD | 1 | Selected stage, saved before temporarily selecting $0D. | `00:9703`, `00:BA4E`, `00:BA51`, `00:BA5A` |
| Low WRAM | $1F18 | 1 | Selected stage minus one. Distinct from the four ordinals. | `00:BA55`, `00:BB3F`, `00:BB68` |
| Parent D=$0D18 | +$1A | 1 | Gate at absolute $0D32. Initially clear, then set to one in the nested phase. | `00:BA9D`, `00:BB8E`, `01:81E9` |
| Parent D=$0D18 | +$33 | 1 | Stage backup at $0D4B. | `00:BA51` |
| Parent D=$0D18 | +$34 | 1 | Timer. Phases two through $0A consume 33, 28, 33, 60 and 33 visits with uninterrupted dispatch. | `00:BA9F`, `00:BAA7`, `00:BAB6`, `00:BABE`, `00:BAD2`, `00:BAEC`, `00:BAF1`, `00:BAF9`, `00:BB08`, `00:BB22` |
| Parent D=$0D18 | +$35 | 1 | Constructor ordinal from 3 down to 0. | `01:809E`, `01:80AC`, `01:80C9`, `01:80CB` |
| Parent D=$0D18 | +$36 | 8 | Four little-endian slot addresses at $0D4E, $0D50, $0D52 and $0D54. Written in reverse ordinal order. | `01:80BD`, `01:80C0`, `01:80C5`, `01:814A` |
| Actor record at $0D18 + $40 * slot | +$00 | 1 | Activation in the 15-slot arena. The allocator checks this and +$01 together. | `00:BA04`, `00:BA06`, `00:DAEA`, `01:80A4`, `00:DB5E` |
| Actor record at $0D18 + $40 * slot | +$01 | 1 | Main offset zero for initialization, two for active. | `01:80B1`, `01:817A`, `01:81C2`, `00:DB5E` |
| Actor record at $0D18 + $40 * slot | +$02 | 1 | Phase zero waits, two polls the parent, four tests the terminal marker. | `01:81C4`, `01:81C7`, `01:81E6`, `01:81F5` |
| Actor record at $0D18 + $40 * slot | +$05 | 2 | Integer X from row bytes one and two. | `01:81A2`, `01:81A5` |
| Actor record at $0D18 + $40 * slot | +$08 | 2 | Integer Y from row bytes three and four. | `01:81A7`, `01:81AA` |
| Actor record at $0D18 + $40 * slot | +$0A | 1 | ID $69, doubled for the outer directory. | `01:80A9`, `80:D221`, `80:D223` |
| Actor record at $0D18 + $40 * slot | +$0B | 1 | Ordinal selects row, delay and the only caller of the optional tail service. | `01:80AE`, `01:817F`, `01:8193`, `01:8198`, `01:81BB` |
| Actor record at $0D18 + $40 * slot | +$0F | 1 | Marker with bit 7 set retires the slot before advancement in phase four. | `01:81FE`, `01:8200`, `01:8202`, `00:DB62` |
| Actor record at $0D18 + $40 * slot | +$11 | 1 | Flags with bit 6 varying by column and bit 7 by row. | `01:819B`, `01:819E` |
| Actor record at $0D18 + $40 * slot | +$13 | 1 | Sequence countdown, separate from the stagger. | `01:81D9`, `08:C677`, `08:C679` |
| Actor record at $0D18 + $40 * slot | +$16 | 1 | Group $83, selectors zero and one. | `01:81B9`, `01:81E0`, `01:81F9` |
| Actor record at $0D18 + $40 * slot | +$17 | 1 | Pending bit starts set. Explicit ordinal-zero service tests and clears it. | `01:81B5`, `08:C9BB`, `08:C9C1` |
| Actor record at $0D18 + $40 * slot | +$31 | 2 | Constant $A1C8. The controller itself supplies no target bank. | `01:81AF` |
| Actor record at $0D18 + $40 * slot | +$33 | 1 | Initial stagger is 2*i. Sequence zero starts on active visits 1, 3, 5 and 7. | `01:81BE`, `01:81D2`, `01:81D7`, `01:81E0` |
| Data bank $06 | $98BB | 20 | Four rows of five bytes in ordinal order. Flags and integer XY are $22 (64,56), $62 (192,56), $A2 (64,184), $E2 (192,184). The next table starts at $98CF. | `01:819B`, `01:81A2`, `01:81A7`, `00:BB43` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FE5F` | `7A 81 01` | encoded | `01:817A` | `80:FE5E` | Long operand identifying the assigned actor entry. |
| `80:FC60` | `5E FE` | `80` | `80:FE5E` | `80:D225` | Directory ID $69 uses a two-byte slot in program bank $80. |
| `01:8184` | `B8 C9 08` | encoded | `08:C9B8` | `01:8183` | Ordinal-zero service. |
| `01:8188` | `59 D8 00` | encoded | `00:D859` | `01:8187` | Shared presentation tail. |
| `01:81DA` | `73 C6 08` | encoded | `08:C673` | `01:81D9` | Advance during initial stagger. |
| `01:81E1` | `90 C6 08` | encoded | `08:C690` | `01:81E0` | Select sequence zero. |
| `01:81EF` | `73 C6 08` | encoded | `08:C673` | `01:81EE` | Advance while waiting. |
| `01:81FA` | `90 C6 08` | encoded | `08:C690` | `01:81F9` | Select sequence one. |
| `01:8203` | `5C DB 00` | encoded | `00:DB5C` | `01:8202` | Release without immediate return. |
| `01:8207` | `73 C6 08` | encoded | `08:C673` | `01:8206` | Advance after marker check. |
| `00:9728` | `D6 B9` | `00` | `00:B9D6` | `00:9727` | Presentation wrapper. |
| `00:B9E3` | `C1 D1` | `00` | `00:D1C1` | `00:B9E2` | Scan type 3 records after updating parent. |
| `00:BA02` | `55 DA` | `00` | `00:DA55` | `00:BA01` | Clear the work area. |
| `00:BA88` | `98 80 01` | encoded | `01:8098` | `00:BA87` | Explicit creation outside stage placements. |
| `01:80A1` | `E5 DA 00` | encoded | `00:DAE5` | `01:80A0` | First-free enemy slot. |
| `00:BB70` | `D0 80 01` | encoded | `01:80D0` | `00:BB6F` | Optional auxiliary service. |
| `01:818B` | `8F 81` | `01` | `01:818F` | `01:817C` | Initialize at byte offset 0. |
| `01:818D` | `C7 81` | `01` | `01:81C7` | `01:817C` | Active at byte offset 2. |
| `01:81CC` | `D2 81` | `01` | `01:81D2` | `01:81C9` | Stagger at byte offset 0. |
| `01:81CE` | `E9 81` | `01` | `01:81E9` | `01:81C9` | Parent gate at byte offset 2. |
| `01:81D0` | `FE 81` | `01` | `01:81FE` | `01:81C9` | Retire on marker at byte offset 4. |
| `00:96FA` | `00 97` | `00` | `00:9700` | `00:96F7` | Classify stage at byte offset 0. |
| `00:96FC` | `27 97` | `00` | `00:9727` | `00:96F7` | Presentation at byte offset 2. |
| `00:B9EF` | `01 BA` | `00` | `00:BA01` | `00:B9DE` | Parent setup at byte offset 0. |
| `00:B9F1` | `A7 BA` | `00` | `00:BAA7` | `00:B9DE` | Count up at byte offset 2. |
| `00:B9F3` | `BE BA` | `00` | `00:BABE` | `00:B9DE` | 28 visits at byte offset 4. |
| `00:B9F5` | `E4 BA` | `00` | `00:BAE4` | `00:B9DE` | First signed countdown at byte offset 6. |
| `00:B9F7` | `F9 BA` | `00` | `00:BAF9` | `00:B9DE` | 60 visits at byte offset 8. |
| `00:B9F9` | `1A BB` | `00` | `00:BB1A` | `00:B9DE` | Second signed countdown at byte offset 10. |
| `00:B9FB` | `2B BB` | `00` | `00:BB2B` | `00:B9DE` | Nested directory at byte offset 12. |
| `00:BB31` | `39 BB` | `00` | `00:BB39` | `00:BB2E` | Initialize parent and send gate at byte offset 0. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D221

Type 3 directory tail in the bank $80 view used by RomImage.LogicEntry.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A           ; The normal scanner sets M8/X8 at $00:D1C7. Read the slot ID.
80:D223   8   8   ASL A             ; Double $69 to get $D2.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The program-bank word at $FB8E + $D2 selects the bridge. Bank $00 mirrors the same code.
```

### 80:FE5E

Same-bank trampoline to the assigned controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FE5E   8   8   JSL $01817A       ; Enter the banked controller with the current record in D.
80:FE62   8   8   RTS               ; Return to the dispatch caller.
```

### 01:817A

Call a routine by byte offset, then run the common tail.

```asm
; Source    M   X   Instruction       Interpretation
01:817A   8   8   LDX $01           ; Read the routine byte directly.
01:817C   8   8   JSR ($818B,X)     ; Two near words select initialization and active processing.
01:817F   8   8   LDA $0B           ; Reread the parameter after processing.
01:8181   8   8   BNE $01:8187      ; Nonzero skips the explicit service.
01:8183   8   8   JSL $08C9B8       ; Only ordinal zero calls $08:C9B8 here. The service tests bit 7 at +$17.
01:8187   8   8   JML $00D859       ; Every path reaches presentation, including the marker-triggered release.
```

### 01:818F

Index four five-byte records in the normal $06 data bank.

```asm
; Source    M   X   Instruction       Interpretation
01:818F   8   8   LDA #$28
01:8191   8   8   STA $18           ; Store the common parameter $28.
01:8193   8   8   LDA $0B           ; Load ordinal i.
01:8195   8   8   ASL A             ; Shift twice to obtain 4*i.
01:8196   8   8   ASL A
01:8197   8   8   CLC
01:8198   8   8   ADC $0B           ; Add i with carry cleared to obtain 5*i.
01:819A   8   8   TAX
01:819B   8   8   LDA $98BB,X       ; Read flags at $06:98BB + 5*i.
01:819E   8   8   STA $11           ; Store the flags.
01:81A0   8   8   REP #$20          ; Widen A only.
01:81A2  16   8   LDA $98BC,X       ; Read integer X from bytes 1 and 2.
01:81A5  16   8   STA $05           ; Write only the integer coordinate.
01:81A7  16   8   LDA $98BE,X       ; Read integer Y from bytes 3 and 4.
01:81AA  16   8   STA $08           ; Write integer Y.
01:81AC  16   8   LDA #$A1C8
01:81AF  16   8   STA $31           ; Store the word $A1C8. Its bank is not determined here.
01:81B1  16   8   SEP #$20          ; Return to M8.
01:81B3   8   8   LDA #$80
01:81B5   8   8   STA $17           ; Set bit 7 in +$17.
01:81B7   8   8   LDA #$83
01:81B9   8   8   STA $16           ; Select group $83.
01:81BB   8   8   LDA $0B
01:81BD   8   8   ASL A             ; Double the ordinal.
01:81BE   8   8   STA $33           ; Initialize delay to 0, 2, 4 or 6.
01:81C0   8   8   LDA #$02
01:81C2   8   8   STA $01           ; Enter routine two.
01:81C4   8   8   STZ $02           ; Reset phase.
01:81C6   8   8   RTS
```

### 01:81C7

Active phase directory.

```asm
; Source    M   X   Instruction       Interpretation
01:81C7   8   8   LDX $02           ; Read phase zero, two or four.
01:81C9   8   8   JMP ($81CC,X)     ; Jump via a near word. RTS returns to $817F.
```

### 01:81D2

Spend the stagger before starting sequence zero.

```asm
; Source    M   X   Instruction       Interpretation
01:81D2   8   8   LDA $33
01:81D4   8   8   BEQ $01:81DE      ; Only a zero on entry starts the sequence immediately.
01:81D6   8   8   DEC A
01:81D7   8   8   STA $33           ; Store the decremented delay. A newly zero value still takes the normal advance call.
01:81D9   8   8   JSL $08C673       ; Advance even during this initial wait.
01:81DD   8   8   RTS
```

### 01:81DE

Start on active visit 1 + 2*i.

```asm
; Source    M   X   Instruction       Interpretation
01:81DE   8   8   LDA #$00
01:81E0   8   8   JSL $08C690       ; Select sequence zero.
01:81E4   8   8   LDA #$02
01:81E6   8   8   STA $02           ; Enter the shared-gate phase for the next visit.
01:81E8   8   8   RTS
```

### 01:81E9

Poll the fixed parent address.

```asm
; Source    M   X   Instruction       Interpretation
01:81E9   8   8   LDA $0D32         ; Read $0D32, equal to parent D=$0D18 plus $1A.
01:81EC   8   8   BNE $01:81F3      ; Any nonzero value initiates sequence one.
01:81EE   8   8   JSL $08C673       ; Otherwise advance while remaining in this phase.
01:81F2   8   8   RTS
```

### 01:81F3

Respond to the parent.

```asm
; Source    M   X   Instruction       Interpretation
01:81F3   8   8   LDA #$04
01:81F5   8   8   STA $02           ; Enter phase four.
01:81F7   8   8   LDA #$01
01:81F9   8   8   JSL $08C690       ; Select sequence one. Its marker is first tested on a later visit.
01:81FD   8   8   RTS
```

### 01:81FE

Test the current marker before advancement.

```asm
; Source    M   X   Instruction       Interpretation
01:81FE   8   8   LDA $0F           ; Read the marker byte.
01:8200   8   8   BPL $01:8206      ; A clear bit 7 skips release.
01:8202   8   8   JSL $00DB5C       ; Clear the slot header, phase and status words. This call returns locally.
01:8206   8   8   JSL $08C673       ; Advance even just after a release.
01:820A   8   8   RTS               ; Return to the common tail.
```

### 00:96F5

Stage-route directory.

```asm
; Source    M   X   Instruction       Interpretation
00:96F5   8   8   LDX $D2           ; Read the stage-route selector in X8.
00:96F7   8   8   JMP ($96FA,X)     ; Offset zero classifies the stage. Offset two selects the presentation.
```

### 00:9700

Stage zero bypasses the presentation.

```asm
; Source    M   X   Instruction       Interpretation
00:9700   8   8   STZ $1FD4         ; Clear the bypass flag.
00:9703   8   8   LDX $1FAD
00:9706   8   8   BNE $00:9712      ; Nonzero continues to the gate table.
00:9708   8   8   LDA #$01
00:970A   8   8   STA $1FD4         ; Mark a direct route.
00:970D   8   8   LDA #$04
00:970F   8   8   STA $D2           ; Select phase four.
00:9711   8   8   RTS
```

### 00:9712

Stage and acquisition gate.

```asm
; Source    M   X   Instruction       Interpretation
00:9712   8   8   LDA $884A,X       ; DBR:$884A + stage enables stages 1 through 8.
00:9715   8   8   BEQ $00:9708      ; Zero bypasses the presentation.
00:9717   8   8   JSR $A110         ; Build the acquisition mask.
00:971A   8   8   LDX $1FAD
00:971D   8   8   AND $8857,X       ; Intersect with the selected weapon bit at $06:8857 + stage.
00:9720   8   8   BNE $00:9708      ; An acquired bit bypasses the presentation.
00:9722   8   8   LDA #$02
00:9724   8   8   STA $D2           ; Otherwise select presentation phase two.
00:9726   8   8   RTS
```

### 00:9727

Presentation entry.

```asm
; Source    M   X   Instruction       Interpretation
00:9727   8   8   JMP $B9D6         ; Transfer to the controller and actor pass.
```

### 00:B9D6

Update the parent before scanning type 3 slots.

```asm
; Source    M   X   Instruction       Interpretation
00:B9D6   8   8   PHD               ; Save the previous direct page.
00:B9D7   8   8   PEA $0D18
00:B9DA   8   8   PLD               ; Install D=$0D18.
00:B9DB   8   8   LDX $00D3         ; Load the presentation phase from absolute $00D3.
00:B9DE   8   8   JSR ($B9EF,X)     ; Call a handler using the nine-word directory at $B9EF.
00:B9E1   8   8   PLD               ; Restore the previous D.
00:B9E2   8   8   JSR $D1C1         ; Scan type 3 records after the parent has had a chance to create them or set the gate.
00:B9E5   8   8   JSR $D008         ; Continue with another category.
00:B9E8   8   8   PEA $0000
00:B9EB   8   8   PLD               ; Install D=0 before the tail.
00:B9EC   8   8   JMP $D25A         ; Transfer to the shared service.
```

### 00:BA01

Reserve two records in phase zero.

```asm
; Source    M   X   Instruction       Interpretation
00:BA01   8   8   JSR $DA55         ; Clear the work area including the enemy pool.
00:BA04   8   8   INC $00           ; Activate the first record at D=$0D18.
00:BA06   8   8   INC $0D58         ; Reserve the second record at $0D58.
00:BA09   8   8   PHD               ; Save the presentation D.
00:BA0A   8   8   PEA $0000
00:BA0D   8   8   PLD               ; Install D=0 during the intervening setup.
```

### 00:DA55

The clear covers the type 3 slots and their timer bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:DA55   8   8   PHB               ; Preserve DBR and processor flags.
00:DA56   8   8   PHP
00:DA57   8   8   SEP #$30
00:DA59   8   8   LDA #$00
00:DA5B   8   8   PHA
00:DA5C   8   8   PLB               ; Select data bank zero.
00:DA5D   8   8   REP #$30          ; Use M16/X16.
00:DA5F  16  16   LDX #$09D8        ; Start at $09D8.
00:DA62  16  16   LDY #$0ACF        ; Process $0ACF words.
00:DA65  16  16   STZ $0000,X       ; Clear one word through final address $1F74, ending at byte $1F75.
00:DA68  16  16   INX
00:DA69  16  16   INX
00:DA6A  16  16   DEY
00:DA6B  16  16   BNE $00:DA65      ; Repeat with a two-byte stride.
00:DA6D  16  16   PLP               ; Restore M8/X8 from the caller.
```

### 00:DA6E

Return after restoring status.

```asm
; Source    M   X   Instruction       Interpretation
00:DA6E   8   8   PLB               ; Restore caller data bank.
00:DA6F   8   8   RTS
```

### 00:BA4E

Preserve the selected stage.

```asm
; Source    M   X   Instruction       Interpretation
00:BA4E   8   8   LDA $1FAD
00:BA51   8   8   STA $0D4B         ; Save the original ID at $0D4B, the parent record +$33.
00:BA54   8   8   DEC A
00:BA55   8   8   STA $1F18         ; Store its zero-based index.
00:BA58   8   8   LDA #$0D
00:BA5A   8   8   STA $1FAD         ; Temporarily select stage $0D.
```

### 00:BA7F

The phase-zero tail invokes the four-record constructor.

```asm
; Source    M   X   Instruction       Interpretation
00:BA7F   8  16   SEP #$10          ; Restore byte indexes after setup calls.
00:BA81   8   8   LDA #$16
00:BA83   8   8   STA $00C1         ; Set the work byte to $16.
00:BA86   8   8   PLD               ; Restore D=$0D18 saved at $BA09.
00:BA87   8   8   JSL $018098       ; Construct the four $69 records.
00:BA8B   8   8   JSL $018115       ; Continue presentation setup.
00:BA8F   8   8   PEA $0000
00:BA92   8   8   PLD               ; Select page zero briefly.
00:BA93   8   8   PEA $0D18
00:BA96   8   8   PLD               ; Restore the presentation page.
00:BA97   8   8   LDA #$20
00:BA99   8   8   JSL $008457       ; This service preserves D and status.
00:BA9D   8   8   STZ $1A           ; Clear the shared gate at $0D32.
00:BA9F   8   8   STZ $34           ; Clear the separate parent timer.
00:BAA1   8   8   LDA #$02
00:BAA3   8   8   STA $00D3         ; Select phase two.
00:BAA6   8   8   RTS
```

### 01:8098

Begin the descending ordinal loop.

```asm
; Source    M   X   Instruction       Interpretation
01:8098   8   8   SEP #$20          ; Force M8.
01:809A   8   8   REP #$10          ; Use X16 to retain slot addresses.
01:809C   8  16   LDA #$03
01:809E   8  16   STA $35           ; Start at three.
01:80A0   8  16   JSL $00DAE5       ; Request the first free record. The allocator returns M8/X16.
```

### 01:80A4

Populate a record and store its address under the parent.

```asm
; Source    M   X   Instruction       Interpretation
01:80A4   8  16   INC $0000,X       ; The caller assumes successful allocation and immediately increments the activation byte.
01:80A7   8  16   LDA #$69          ; Load the explicit ID $69.
01:80A9   8  16   STA $000A,X       ; Store the ID.
01:80AC   8  16   LDA $35
01:80AE   8  16   STA $000B,X       ; Set parameter i.
01:80B1   8  16   STZ $0001,X       ; Select routine zero.
01:80B4   8  16   STZ $0002,X       ; Clear phase.
01:80B7   8  16   STZ $0003,X       ; Clear subphase.
01:80BA   8  16   REP #$20          ; Widen A.
01:80BC  16  16   TXY               ; Preserve the slot in Y.
01:80BD  16  16   LDA $35           ; This word also reads the neighboring byte.
01:80BF  16  16   ASL A
01:80C0  16  16   AND #$00FF        ; After doubling, mask off the upper byte to retain offset 2*i.
01:80C3  16  16   TAX
01:80C4  16  16   TYA               ; Recover the full address from Y.
01:80C5  16  16   STA $36,X         ; Store at parent +$36 + 2*i.
01:80C7  16  16   SEP #$20          ; Narrow A before decrementing the ordinal.
01:80C9   8  16   DEC $35
01:80CB   8  16   BPL $01:80A0      ; Repeat for 2, 1 and 0, then exit when the ordinal becomes $FF.
01:80CD   8  16   SEP #$10          ; Restore byte indexes.
01:80CF   8   8   RTL
```

### 00:DAE5

First-free type 3 scan called with M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8  16   REP #$30          ; Force both widths to 16.
00:DAE7  16  16   LDX #$0D18        ; Start at $0D18 for every request.
00:DAEA  16  16   LDA $0000,X       ; Test the active and routine bytes as one word.
00:DAED  16  16   BEQ $00:DAFF      ; Zero means success.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by $40.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; The exclusive limit $10D8 gives 15 records.
00:DAFA  16  16   SEP #$20          ; Return with M8/X16 on failure.
00:DAFC   8  16   LDA #$01          ; The nonzero failure result goes unchecked in this constructor.
00:DAFE   8  16   RTL
```

### 00:DAFF

Free-record exit.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z without narrowing X.
00:DB01   8  16   RTL
```

### 01:8145

Separate code using the same parent array. Its caller was not established.

```asm
; Source    M   X   Instruction       Interpretation
01:8145   8   8   REP #$30          ; Force M16/X16 before any width-dependent operand.
01:8147  16  16   LDX #$0006        ; Start at offset six.
01:814A  16  16   LDA $36,X         ; Read a slot address at +$36 + X.
01:814C  16  16   TXY               ; Preserve the array index.
01:814D  16  16   TAX               ; Use the saved slot address in X.
01:814E  16  16   STZ $0000,X       ; Clear activation and routine.
01:8151  16  16   STZ $0002,X       ; Clear phase and subphase.
01:8154  16  16   TYX               ; Recover the index.
01:8155  16  16   DEX
01:8156  16  16   DEX
01:8157  16  16   BPL $01:814A      ; Process offsets six, four, two and zero.
01:8159  16  16   SEP #$30          ; Return in M8/X8.
01:815B   8   8   RTL
```

### 00:BAA7

Parent phase two.

```asm
; Source    M   X   Instruction       Interpretation
00:BAA7   8   8   LDA $34
00:BAA9   8   8   CMP #$20
00:BAAB   8   8   BCS $00:BAB4      ; Enter the transition visit once the old counter is at least 32.
00:BAAD   8   8   LSR A
00:BAAE   8   8   STA $00B4         ; Publish half the old counter.
00:BAB1   8   8   INC $34           ; Increment on each of the first 32 visits.
00:BAB3   8   8   RTS
```

### 00:BAB4

Visit 33 arms phase four.

```asm
; Source    M   X   Instruction       Interpretation
00:BAB4   8   8   LDA #$1C
00:BAB6   8   8   STA $34           ; Set the next countdown to 28.
00:BAB8   8   8   LDA #$04
00:BABA   8   8   STA $00D3         ; Enter phase four.
00:BABD   8   8   RTS
```

### 00:BABE

Parent phase four.

```asm
; Source    M   X   Instruction       Interpretation
00:BABE   8   8   DEC $34           ; Decrement before testing.
00:BAC0   8   8   BEQ $00:BAC3      ; Transition on the visit reaching zero.
00:BAC2   8   8   RTS
```

### 00:BAC3

Arm the first signed countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:BAC3   8   8   LDA #$17
00:BAC5   8   8   STA $00C1         ; Set the work parameter.
00:BAC8   8   8   STZ $00C9         ; Reset the companion byte.
00:BACB   8   8   LDA #$3E
00:BACD   8   8   STA $00CA         ; Store $3E.
00:BAD0   8   8   LDA #$1F
00:BAD2   8   8   STA $34           ; Set the timer to 31.
00:BAD4   8   8   JSL $018139       ; Publish the timer.
00:BAD8   8   8   LDA #$00
00:BADA   8   8   JSL $01815C       ; Invoke the transition helper with argument zero.
00:BADE   8   8   LDA #$06
00:BAE0   8   8   STA $00D3         ; Enter phase six.
00:BAE3   8   8   RTS
```

### 00:BAE4

Count 31 through zero.

```asm
; Source    M   X   Instruction       Interpretation
00:BAE4   8   8   LDA $34
00:BAE6   8   8   BMI $00:BAEF      ; Only a negative value on entry ends this phase.
00:BAE8   8   8   JSL $018139       ; Publish the current value.
00:BAEC   8   8   DEC $34           ; The 32nd decrement produces $FF.
00:BAEE   8   8   RTS
```

### 00:BAEF

Phase six transition.

```asm
; Source    M   X   Instruction       Interpretation
00:BAEF   8   8   LDA #$3C
00:BAF1   8   8   STA $34           ; Set the timer to 60.
00:BAF3   8   8   LDA #$08
00:BAF5   8   8   STA $00D3         ; Enter phase eight.
00:BAF8   8   8   RTS
```

### 00:BAF9

Wait 60 visits.

```asm
; Source    M   X   Instruction       Interpretation
00:BAF9   8   8   DEC $34
00:BAFB   8   8   BNE $00:BB19      ; Return while nonzero.
00:BAFD   8   8   JSL $018123       ; Run the transition service.
00:BB01   8   8   LDA #$3F
00:BB03   8   8   STA $00CA         ; Set the work parameter.
00:BB06   8   8   LDA #$1F
00:BB08   8   8   STA $34           ; Initialize the second signed countdown to 31.
00:BB0A   8   8   JSL $018139       ; Publish it.
00:BB0E   8   8   LDA #$01
00:BB10   8   8   JSL $01815C       ; Invoke the transition helper with argument one.
00:BB14   8   8   LDA #$0A
00:BB16   8   8   STA $00D3         ; Select phase $0A.
00:BB19   8   8   RTS
```

### 00:BB1A

Parent phase $0A.

```asm
; Source    M   X   Instruction       Interpretation
00:BB1A   8   8   LDA $34
00:BB1C   8   8   BMI $00:BB25      ; Transition on the visit after underflow.
00:BB1E   8   8   JSL $018139       ; Publish the current timer.
00:BB22   8   8   DEC $34           ; Count 31 through zero.
00:BB24   8   8   RTS
```

### 00:BB25

Enter the nested directory.

```asm
; Source    M   X   Instruction       Interpretation
00:BB25   8   8   LDA #$0C
00:BB27   8   8   STA $00D3         ; Set phase $0C.
00:BB2A   8   8   RTS
```

### 00:BB2B

Parent phase $0C.

```asm
; Source    M   X   Instruction       Interpretation
00:BB2B   8   8   LDX $00D4         ; Read the nested selector at $00D4.
00:BB2E   8   8   JMP ($BB31,X)     ; Offset zero selects the handler that signals the actors.
```

### 00:BB39

Set up the center record.

```asm
; Source    M   X   Instruction       Interpretation
00:BB39   8   8   STZ $18           ; D is still $0D18.
00:BB3B   8   8   LDA #$39
00:BB3D   8   8   STA $11           ; Write the parent flags.
00:BB3F   8   8   LDA $1F18
00:BB42   8   8   TAX
00:BB43   8   8   LDA $98CF,X       ; The next stage-indexed table begins at $98CF immediately after the four rows.
00:BB46   8   8   STA $16           ; Store the parent group.
00:BB48   8   8   LDA $1F18
00:BB4B   8   8   ASL A             ; Double the stage index for a word lookup.
00:BB4C   8   8   TAX
00:BB4D   8   8   REP #$20
00:BB4F  16   8   LDA $98D7,X
00:BB52  16   8   STA $0C           ; Store the fetched address in the parent.
00:BB54  16   8   LDA #$0080
00:BB57  16   8   STA $05           ; Center X is 128.
00:BB59  16   8   LDA #$0070
00:BB5C  16   8   STA $08           ; Center Y is 112.
00:BB5E  16   8   SEP #$20          ; Narrow A.
00:BB60   8   8   LDA ($0C)
00:BB62   8   8   AND #$3F          ; Keep the six low selector bits.
00:BB64   8   8   JSL $08C690       ; Select the initial sequence.
```

### 00:BB68

Set the shared gate before the next actor scan.

```asm
; Source    M   X   Instruction       Interpretation
00:BB68   8   8   LDA $1F18
00:BB6B   8   8   CMP #$01
00:BB6D   8   8   BNE $00:BB73      ; Only zero-based stage index one invokes the extra helper.
00:BB6F   8   8   JSL $0180D0       ; The helper returns X16. No subsequent operand in this block depends on index width.
00:BB73   8   8   LDA #$02
00:BB75   8   8   STA $12           ; Set the service selector.
00:BB77   8   8   LDA #$17
00:BB79   8   8   STA $00C1         ; Set parent work state.
00:BB7C   8   8   STZ $00C9         ; Reset the companion byte.
00:BB7F   8   8   LDA #$90
00:BB81   8   8   STA $00CA         ; Store $90.
00:BB84   8   8   LDA #$1F
00:BB86   8   8   STA $34           ; Seed the next timer.
00:BB88   8   8   JSL $018139       ; Copy the countdown through an A8 helper.
00:BB8C   8   8   LDA #$01
00:BB8E   8   8   STA $1A           ; Write one to D+$1A, absolute $0D32.
00:BB90   8   8   LDA #$02
00:BB92   8   8   STA $00D4         ; Advance the nested state.
00:BB95   8   8   RTS
```

### 01:8103

End of the optional parent helper.

```asm
; Source    M   X   Instruction       Interpretation
01:8103  16  16   SEP #$20          ; Narrow A only.
01:8105   8  16   STX $1C           ; Store the word address of a separate auxiliary slot.
01:8107   8  16   RTL               ; Return with X16.
```

### 08:C673

Sequence timer gate used during the initial stagger.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP               ; Preserve caller status.
08:C674   8   8   PHB
08:C675   8   8   SEP #$30          ; Force byte widths.
08:C677   8   8   DEC $13           ; Decrement the local timer.
08:C679   8   8   BNE $08:C6D8      ; A cleared timer wraps to $FF and exits through status restoration, without consulting a sequence pointer.
```

### 08:C9B8

Only ordinal zero calls this helper explicitly in its tail.

```asm
; Source    M   X   Instruction       Interpretation
08:C9B8   8   8   PHP               ; Preserve caller widths.
08:C9B9   8   8   SEP #$30
08:C9BB   8   8   LDA $17           ; Read +$17.
08:C9BD   8   8   BPL $08:C9B6      ; Bit 7 clear returns via the existing status restoration.
08:C9BF   8   8   AND #$7F          ; Mask out bit 7.
08:C9C1   8   8   STA $17           ; Acknowledge the pending flag.
```

### 00:DB5C

The final phase calls a short common release service.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Widen A for three word stores.
00:DB5E  16   8   STZ $00           ; Clear activation and routine.
00:DB60  16   8   STZ $02           ; Clear phase and subphase.
00:DB62  16   8   STZ $0E           ; Clear status and marker together.
00:DB64  16   8   SEP #$20          ; Restore M8.
00:DB66   8   8   RTL               ; Return to $01:8206 rather than ending the actor call.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-actor-tubamail-s.md`
- `docs/parity/native-code/x2/x2-actor-barite-laser.md`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`

## Open questions

- The 13 X2 level packages have no $69 among 550 type 3 events. The separate presentation path requires a stage gate and missing acquisition bit. No direct class for this quartet was established in Roster.cs or Module.cs. Runtime and final depicted content are unverified.
- With only the two reserved slots occupied, ordinals 3 through 0 take $0D98, $0DD8, $0E18 and $0E58. Intervening setup and allocation failure were not observed.
- With uninterrupted visits and nested state zero, the parent gate is written 33 + 28 + 33 + 60 + 33 + 1 = 188 parent dispatches after setup. This counts dispatches, not displayed frames.
- The separate clearing loop at $01:8145 matches the four-pointer layout, but no direct long call to it was located. The established per-actor removal path uses the sign test at $01:81FE.
