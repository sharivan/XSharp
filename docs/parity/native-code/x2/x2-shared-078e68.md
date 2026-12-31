# X2 — Mecha Arm claw steering, shared angular commands and pose timing

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. $07:8E68 updates the single claw angle at D+$35 toward the high byte of the sixth command at $7F:CD5B. A byte comparison holds on equality, decrements on a positive nonzero difference and increments on a negative wrapped difference. The helper restores the incoming flags including carry and register widths. Its visible result is the byte written to the claw and left in the low accumulator. Three bank-local jumps return directly to the common post-action code, while one subroutine call returns to the release sequence. The anchor supplies the goal and later pose code converts the angle to a point relative to the last link. Separate pose probes verify the signed byte pairs for all 64 masked indices, with both caller index widths on the claw. Only a subset belongs to ordinary steering.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Claw D | +$35 | 1 | Current angle in byte units. The pose index uses only six bits. | `07:8C8B`, `07:8D34`, `07:8D59`, `07:8E6B`, `07:8E79`, `07:8EFB` |
| Claw D | +$33 | 2 | Final link slot address. | `07:8BB2`, `07:8C99`, `07:8EF6` |
| Claw D | +$39 | 1 | Waiting timer with reload three. | `07:8C95`, `07:8D50`, `07:8D57`, `07:8E28` |
| Claw D | +$01 | 1 | Lifecycle byte offset. | `07:8C58`, `07:8CBB`, `07:8D19` |
| Claw D | +$02 | 1 | Action offsets zero, two, four and six. | `07:8CC4`, `07:8D4D`, `07:8D78`, `07:8DA7`, `07:8DDE`, `07:8E32` |
| Claw D | +$0B | 1 | Child subtype. The ordinary construction path clears it. | `07:8BC6`, `07:8C7D`, `07:8DF8` |
| Claw D | +$05 | 2 | Integer X. | `07:8F17`, `07:8DBA`, `07:8F98` |
| Claw D | +$08 | 2 | Integer Y. | `07:8F34`, `07:8F9D` |
| Claw D | +$20 | 2 | Descriptor $06:C0E9 with center delta (0,-4) and half extents (2,5). | `07:8CA8` |
| Anchor D | +$05 | 2 | Anchor X. | `07:8AD3`, `07:8C1B` |
| Anchor D | +$0B | 1 | Anchor side parameter. | `07:8AC6` |
| Anchor D | +$36 | 1 | Count and ordinal. | `07:8AF9`, `07:8B89` |
| Anchor D | +$37 | 2 | Current tail pointer. | `07:8ADE`, `07:8B78`, `07:8BB0` |
| Link D | +$1A | 2 | Predecessor slot. | `07:8B6E`, `07:8B75`, `01:E7D4` |
| Link D | +$1C | 1 | Doubled ordinal. | `07:8B8C`, `01:E765` |
| Link D | +$1E | 1 | Independent link angle. | `01:E739`, `01:E767`, `01:E775`, `01:E7D9` |
| Link D | +$1F | 1 | Link countdown. | `01:E744`, `01:E75D`, `01:E763` |
| WRAM $7F | $CD50 | 12 | Six successive 8.8 command words. | `07:8C4D`, `01:E769` |
| WRAM $7F | $CD5B | 1 | High byte of the sixth command. | `07:8C4D`, `07:8E6D` |
| WRAM $7F | $CD60 | 2 | Signed bend. | `07:8C3B`, `07:8C49` |
| WRAM $7F | $CD63 | 1 | Shared anchor selector. | `07:8B1A`, `07:8BE8`, `07:8D47`, `07:8D7C`, `07:8DA1`, `07:8E2C` |
| WRAM $7F | $CD64 | 1 | Arming gate. | `07:8D2E`, `07:8D64`, `07:8F3B`, `07:8F6A` |
| WRAM $7F | $CD65 | 2 | Destination X. | `07:8AD9`, `07:8C03`, `07:8DBD` |
| WRAM $7F | $CD69 | 1 | Shared hold countdown. | `07:8B15`, `07:8D9B`, `07:8DAE`, `01:E753` |
| WRAM $7F | $CD6A | 2 | Selected record address. | `07:8BF6`, `07:8EDB`, `07:8F88`, `07:8E1A` |
| WRAM $7F | $CD6C | 1 | Grip latch. | `07:8D84`, `07:8DD8`, `07:8F70` |
| Data bank $06 | $C069 | 128 | Signed X and Y offset pairs for the claw. | `07:8F01`, `07:8F1B` |
| Data bank $06 | $E755 | 128 | Signed X and Y offset pairs for links. | `01:E7DF`, `01:E7F9` |
| Target X | +$1A | 4 | Two velocity words cleared when pinned. | `07:8F92`, `07:8F95` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FB98` | `7B FC` | `80` | `80:FC7B` | `80:D225` | Type 3 anchor $05. Indexed word at byte offset $0A. |
| `80:FB9C` | `85 FC` | `80` | `80:FC85` | `80:D225` | Type 3 claw $07. Indexed word at byte offset $0E. |
| `07:8AB4` | `BA 8A` | `07` | `07:8ABA` | `07:8AB0` | Anchor setup. Indexed word at byte offset $00. |
| `07:8AB6` | `08 8B` | `07` | `07:8B08` | `07:8AB0` | Anchor active. Indexed word at byte offset $02. |
| `07:8AB8` | `0A 8C` | `07` | `07:8C0A` | `07:8AB0` | Anchor teardown. Indexed word at byte offset $04. |
| `07:8B28` | `30 8B` | `07` | `07:8B30` | `07:8B1F` | Build. Indexed word at byte offset $00. |
| `07:8B2A` | `ED 8B` | `07` | `07:8BED` | `07:8B1F` | Recenter. Indexed word at byte offset $02. |
| `07:8B2C` | `F4 8B` | `07` | `07:8BF4` | `07:8B1F` | Track. Indexed word at byte offset $04. |
| `07:8B2E` | `01 8C` | `07` | `07:8C01` | `07:8B1F` | Carry. Indexed word at byte offset $06. |
| `07:8C5D` | `63 8C` | `07` | `07:8C63` | `07:8C5A` | Claw setup. Indexed word at byte offset $00. |
| `07:8C5F` | `C0 8C` | `07` | `07:8CC0` | `07:8C5A` | Claw active. Indexed word at byte offset $02. |
| `07:8C61` | `35 8E` | `07` | `07:8E35` | `07:8C5A` | Claw teardown. Indexed word at byte offset $04. |
| `07:8D1C` | `24 8D` | `07` | `07:8D24` | `07:8CC6` | Waiting. Indexed word at byte offset $00. |
| `07:8D1E` | `69 8D` | `07` | `07:8D69` | `07:8CC6` | Tracking. Indexed word at byte offset $02. |
| `07:8D20` | `AA 8D` | `07` | `07:8DAA` | `07:8CC6` | Carrying. Indexed word at byte offset $04. |
| `07:8D22` | `E1 8D` | `07` | `07:8DE1` | `07:8CC6` | Release. Indexed word at byte offset $06. |
| `80:F65B` | `EF F6` | `80` | `80:F6EF` | `80:D01C` | Link ID $04. Indexed word at byte offset $08. |
| `01:E72D` | `33 E7` | `01` | `01:E733` | `01:E72A` | Initialize link. Indexed word at byte offset $00. |
| `01:E72F` | `53 E7` | `01` | `01:E753` | `01:E72A` | Continue link. Indexed word at byte offset $02. |
| `01:E731` | `9C E7` | `01` | `01:E79C` | `01:E72A` | Teardown. Indexed word at byte offset $04. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Snapshot then select by actor ID. |
| `80:FC7C` | `AE 8A 07` | encoded | `07:8AAE` | `80:FC7B` | Enter the anchor, which produces the six command words. |
| `80:FC86` | `58 8C 07` | encoded | `07:8C58` | `80:FC85` | The complete long operand selects program bank $07 and the claw dispatcher. |
| `07:8ABB` | `22 DA 00` | encoded | `00:DA22` | `07:8ABA` | Initialize a type 3 record. |
| `07:8B39` | `B4 DE 08` | encoded | `08:DEB4` | `07:8B38` | List matching small records. |
| `07:8B45` | `97 DA 00` | encoded | `00:DA97` | `07:8B44` | Otherwise try another small record. A8 and X16 return. |
| `07:8B9F` | `15 DE 08` | encoded | `08:DE15` | `07:8B9E` | Find other matching actor slots. |
| `07:8BAB` | `E5 DA 00` | encoded | `00:DAE5` | `07:8BAA` | Search for a free actor. The next code does not test success. |
| `07:8BF2` | `17 8C` | `07` | `07:8C17` | `07:8BF1` | Jump to the common bend calculation with A16 and X8. |
| `07:8BFF` | `17 8C` | `07` | `07:8C17` | `07:8BFE` | Enter the same calculation with A16 and X16. |
| `07:8C08` | `17 8C` | `07` | `07:8C17` | `07:8C07` | Same calculation with A16 and X8. |
| `07:8C64` | `22 DA 00` | encoded | `00:DA22` | `07:8C63` | Run shared actor setup. |
| `07:8CCA` | `13 D8 00` | encoded | `00:D813` | `07:8CC9` | Test the stored location before applying any new angular offset. A8 resumes here and X can be eight or sixteen bits. |
| `07:8CDA` | `F1 8E` | `07` | `07:8EF1` | `07:8CD9` | Use the angle already updated in the selected action. The waiting route can enter with X8. |
| `07:8CE1` | `73 C6 08` | encoded | `08:C673` | `07:8CE0` | Advance the current sequence on the other route. |
| `07:8CE7` | `38 8F` | `07` | `07:8F38` | `07:8CE6` | The common overlap check sees the new pose. |
| `07:8CEA` | `9A D7 08` | encoded | `08:D79A` | `07:8CE9` | Process weapon overlap with this position afterward. |
| `07:8D3B` | `7D 8E` | `07` | `07:8E7D` | `07:8D3A` | Ask for a nearby target. A hit returns Z set and X16. |
| `07:8D42` | `90 C6 08` | encoded | `08:C690` | `07:8D41` | Select the acquisition sequence. |
| `07:8D60` | `68 8E` | `07` | `07:8E68` | `07:8D5F` | Noncenter jumps with A8 and X8. The existing action return goes directly to the camera test. |
| `07:8D6C` | `7D 8E` | `07` | `07:8E7D` | `07:8D6B` | A hit leaves Z set and X16. |
| `07:8D82` | `38 8F` | `07` | `07:8F38` | `07:8D81` | Test overlap against the stored pose first. The helper saves and restores P. |
| `07:8D8B` | `68 8E` | `07` | `07:8E68` | `07:8D8A` | A selected target without a grip takes one step on each qualifying visit. |
| `07:8D90` | `1E 85 00` | encoded | `00:851E` | `07:8D8F` | Request the grip cue. |
| `07:8D96` | `90 C6 08` | encoded | `08:C690` | `07:8D95` | Install sequence two. |
| `07:8DB5` | `85 8F` | `07` | `07:8F85` | `07:8DB4` | Pin the selected slot and return without advancing the angle. |
| `07:8DCD` | `85 8F` | `07` | `07:8F85` | `07:8DCC` | Pin the target before the pose changes. This call preserves A16 and X16. |
| `07:8DD2` | `68 8E` | `07` | `07:8E68` | `07:8DD1` | Jump with A8 and X16 to take one step. |
| `07:8DE6` | `85 8F` | `07` | `07:8F85` | `07:8DE5` | Pin the selected target once more. |
| `07:8DE9` | `68 8E` | `07` | `07:8E68` | `07:8DE8` | A8 and X16. JSR returns here to the following REP, unlike the three JMP callers. |
| `07:8E07` | `3C DC 08` | encoded | `08:DC3C` | `07:8E06` | Request player restoration. |
| `07:8E12` | `E4 DB 08` | encoded | `08:DBE4` | `07:8E11` | Invoke the alternate player response. |
| `07:8E23` | `90 C6 08` | encoded | `08:C690` | `07:8E22` | Select the returning sequence. |
| `07:8E83` | `B6 8E` | `07` | `07:8EB6` | `07:8E82` | Compare both integer coordinates. |
| `07:8E8E` | `15 DE 08` | encoded | `08:DE15` | `07:8E8D` | Collect matching actors. Return both widths at eight. |
| `07:8EA6` | `B6 8E` | `07` | `07:8EB6` | `07:8EA5` | Apply the same range test. |
| `07:8F51` | `65 D8 08` | encoded | `08:D865` | `07:8F50` | Ask for overlap with the slot in X. |
| `07:8F80` | `AC DB 08` | encoded | `08:DBAC` | `07:8F7F` | Enter the player capture response. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Run type 3 actors before the small-object pass. |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | Restricted processing can skip updates. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | Update links in the normal small pass. |
| `80:F6F0` | `28 E7 01` | encoded | `01:E728` | `80:F6EF` | Enter effect four. |
| `01:E778` | `CF E7` | `01` | `01:E7CF` | `01:E777` | Recompute from predecessor even between turns. |
| `01:E788` | `59 D8 00` | encoded | `00:D859` | `01:E787` | Submit the link. |
| `07:8CA6` | `E9 C0` | `06` | `06:C0E9` | `07:8CA5` | Bank-$06 descriptor from the immediate word used at claw setup. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C069` | `034069` | `07:8F01`, `07:8F1B` | 64 | 2 | 1 + 1 | 128 | Claw offsets at file $034069. A8/Y8 in DBR $06. Y equals twice the low six bits of +$35. Signed X and Y are added to the last link, with another 12 added to Y. Index 48 gives X = −8. |
| `06:E755` | `036755` | `01:E7DF`, `01:E7F9` | 64 | 2 | 1 + 1 | 128 | Link offsets at file $036755. A8/Y8 in DBR $06. Y comes from +$1E by the same mask. Index 48 gives X = −14. The two integer additions preserve fractions and restore the entry status. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:8E68

Compare the local angle and the last shared command.

```asm
; Source    M   X   Instruction       Interpretation
07:8E68   8  16   PHP               ; Save P. This listing shows the three wide-index paths. The waiting tail enters with byte indexes and the helper never uses them.
07:8E69   8  16   SEP #$20          ; Force byte A without changing index width.
07:8E6B   8  16   LDA $35           ; Read one angle unit from the claw record.
07:8E6D   8  16   CMP $7FCD5B       ; Compare directly in bank $7F. N is bit seven of the wrapped byte subtraction, independent of input carry.
07:8E71   8  16   BEQ $07:8E79      ; Equality goes to the same store with the byte unchanged.
07:8E73   8  16   BPL $07:8E78      ; A nonzero difference with bit seven clear selects decrement.
07:8E75   8  16   INC A             ; A difference with bit seven set selects increment, including $80.
07:8E76   8  16   BRA $07:8E79      ; Skip the decrement.
```

### 07:8E78

Decrement or join the common write.

```asm
; Source    M   X   Instruction       Interpretation
07:8E78   8  16   DEC A             ; Subtract one from the low accumulator.
07:8E79   8  16   STA $35           ; Always write exactly one byte. Neither the adjacent record byte nor the shared command changes.
07:8E7B   8  16   PLP               ; Restore incoming P, including C, Z, N, V, M and X. There is no comparison result in the returned flags.
```

### 07:8E7C

Return to the saved caller.

```asm
; Source    M   X   Instruction       Interpretation
07:8E7C   8  16   RTS               ; Three JMP callers reuse the return to $07:8CC9. The JSR caller resumes at $07:8DEB. X and Y are untouched and the low accumulator remains the new angle.
```

### 80:D1C1

Ordinary actor scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD               ; Set D to this 64-byte actor slot.
80:D1C7  16   8   SEP #$30          ; Start each dispatch with A8 and X8.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip inactive slots.
80:D1CD   8   8   JSR $D211         ; Snapshot then select by actor ID.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Visit in ascending slot order unless restricted.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Actor directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; Use byte A for the ID.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; Read +$0A separately from the subtype.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Double the ID for a program-bank word. The $00 and $80 LoROM mirrors contain identical operands.
```

### 80:FC7B

Type 3 ID five.

```asm
; Source    M   X   Instruction       Interpretation
80:FC7B   8   8   JSL $078AAE       ; Enter the anchor, which produces the six command words.
80:FC7F   8   8   RTS
```

### 80:FC85

Type 3 ID seven.

```asm
; Source    M   X   Instruction       Interpretation
80:FC85   8   8   JSL $078C58       ; The complete long operand selects program bank $07 and the claw dispatcher.
80:FC89   8   8   RTS               ; Return to the scheduler.
```

### 07:8AAE

Anchor dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
07:8AAE   8   8   LDX $01
07:8AB0   8   8   JSR ($8AB4,X)     ; Call the routine indexed by the major state.
07:8AB3   8   8   RTL               ; Resume the bridge.
```

### 07:8ABA

Anchor setup and side selection.

```asm
; Source    M   X   Instruction       Interpretation
07:8ABA   8   8   JSL $00DA22       ; Initialize a type 3 record.
07:8ABE   8   8   REP #$20
07:8AC0  16   8   LDA #$0050
07:8AC3  16   8   STA $0000         ; Default drop delta is positive 80.
07:8AC6  16   8   LDA $0B
07:8AC8  16   8   AND #$00FF        ; Isolate the low placement parameter byte.
07:8ACB  16   8   BEQ $07:8AD3      ; Zero preserves the default.
07:8ACD  16   8   LDA #$FFB0
07:8AD0  16   8   STA $0000         ; Any nonzero byte chooses negative 80.
07:8AD3  16   8   LDA $05
07:8AD5  16   8   CLC
07:8AD6  16   8   ADC $0000
07:8AD9  16   8   STA $7FCD65       ; Store the fixed drop X relative to the anchor.
07:8ADD  16   8   TDC
07:8ADE  16   8   STA $37           ; The initial tail pointer is the anchor itself.
07:8AE0  16   8   LDA #$0000
07:8AE3  16   8   STA $7FCD60       ; Clear the bend and following word.
07:8AE7  16   8   STA $7FCD62
07:8AEB  16   8   SEP #$20
07:8AED   8   8   LDA #$00
07:8AEF   8   8   STA $7FCD69       ; Clear hold countdown.
07:8AF3   8   8   LDA #$02
07:8AF5   8   8   STA $39
07:8AF7   8   8   STZ $1D
07:8AF9   8   8   STZ $36           ; Reset local link count.
07:8AFB   8   8   LDA #$02
07:8AFD   8   8   STA $01
07:8AFF   8   8   STZ $03
07:8B01   8   8   LDA #$00
07:8B03   8   8   STA $7FCD63       ; Begin with construction command zero.
07:8B07   8   8   RTS
```

### 07:8B08

Anchor hold gate.

```asm
; Source    M   X   Instruction       Interpretation
07:8B08   8   8   SEP #$30
07:8B0A   8   8   LDA $1D
07:8B0C   8   8   BNE $07:8B23      ; A relay byte schedules teardown first.
07:8B0E   8   8   LDA $7FCD69
07:8B12   8   8   BEQ $07:8B1A      ; Only a hold already at zero permits command generation.
07:8B14   8   8   DEC A
07:8B15   8   8   STA $7FCD69       ; Decrement a positive hold and return even when the result becomes zero.
07:8B19   8   8   RTS
```

### 07:8B1A

Anchor command table.

```asm
; Source    M   X   Instruction       Interpretation
07:8B1A   8   8   LDA $7FCD63
07:8B1E   8   8   TAX
07:8B1F   8   8   JMP ($8B28,X)     ; Command byte values zero, two, four and six directly address successive words.
```

### 07:8B23

Anchor relay.

```asm
; Source    M   X   Instruction       Interpretation
07:8B23   8   8   LDA #$04
07:8B25   8   8   STA $01           ; Set teardown mode.
07:8B27   8   8   RTS
```

### 07:8B30

Link count gate.

```asm
; Source    M   X   Instruction       Interpretation
07:8B30   8   8   SEP #$20
07:8B32   8   8   SEP #$10          ; Narrow indexes at each iteration, including returns from the wide slot write path.
07:8B34   8   8   LDA #$04
07:8B36   8   8   STA $0A           ; Temporarily request ID four.
07:8B38   8   8   JSL $08DEB4       ; List matching small records.
07:8B3C   8   8   LDA #$05
07:8B3E   8   8   STA $0A           ; Restore anchor ID five.
07:8B40   8   8   CPY #$0A
07:8B42   8   8   BEQ $07:8B98      ; Exactly ten result bytes request a claw.
07:8B44   8   8   JSL $00DA97       ; Otherwise try another small record. A8 and X16 return.
```

### 07:8B48

Create one link.

```asm
; Source    M   X   Instruction       Interpretation
07:8B48   8  16   BNE $07:8B95      ; Full pool leaves this construction pass.
07:8B4A   8  16   LDA #$01
07:8B4C   8  16   STA $0000,X
07:8B4F   8  16   LDA #$04
07:8B51   8  16   STA $000A,X       ; Assign small ID four.
07:8B54   8  16   LDA $11
07:8B56   8  16   STA $0011,X
07:8B59   8  16   LDA $18
07:8B5B   8  16   STA $0018,X
07:8B5E   8  16   STZ $0001,X
07:8B61   8  16   STZ $0002,X
07:8B64   8  16   STZ $0003,X
07:8B67   8  16   LDA $36
07:8B69   8  16   REP #$20
07:8B6B  16  16   BNE $07:8B73      ; A prior link selects the previous tail.
07:8B6D  16  16   TDC
07:8B6E  16  16   STA $001A,X       ; The first record points to the anchor.
07:8B71  16  16   BRA $07:8B78      ; Join the common tail update.
```

### 07:8B73

Chain and index the link.

```asm
; Source    M   X   Instruction       Interpretation
07:8B73  16  16   LDA $37
07:8B75  16  16   STA $001A,X       ; This predecessor is a slot address.
07:8B78  16  16   STX $37           ; Replace the saved tail with X.
07:8B7A  16  16   LDA $05
07:8B7C  16  16   STA $0005,X
07:8B7F  16  16   LDA $08
07:8B81  16  16   STA $0008,X
07:8B84  16  16   SEP #$20
07:8B86   8  16   LDA $36
07:8B88   8  16   INC A
07:8B89   8  16   STA $36           ; Increment the ordinal before scaling.
07:8B8B   8  16   ASL A
07:8B8C   8  16   STA $001C,X       ; Double the ordinal to index the shared high-byte series.
07:8B8F   8  16   LSR A
07:8B90   8  16   STA $000B,X       ; Keep the unscaled ordinal for its initial delay.
07:8B93   8  16   BRA $07:8B32      ; Count again.
```

### 07:8B95

No link slot.

```asm
; Source    M   X   Instruction       Interpretation
07:8B95   8  16   SEP #$30          ; Restore byte registers.
07:8B97   8   8   RTS
```

### 07:8B98

Claw existence test.

```asm
; Source    M   X   Instruction       Interpretation
07:8B98   8   8   SEP #$30
07:8B9A   8   8   LDA #$07
07:8B9C   8   8   STA $0A           ; Temporarily name ID seven.
07:8B9E   8   8   JSL $08DE15       ; Find other matching actor slots.
07:8BA2   8   8   LDA #$05
07:8BA4   8   8   STA $0A           ; Restore anchor ID.
07:8BA6   8   8   CPY #$00
07:8BA8   8   8   BNE $07:8BE4      ; If any match exists, skip the creation writes.
07:8BAA   8   8   JSL $00DAE5       ; Search for a free actor. The next code does not test success.
```

### 07:8BAE

Set up the child and move the shared command to center.

```asm
; Source    M   X   Instruction       Interpretation
07:8BAE   8  16   REP #$30          ; The allocator returned byte A and wide X. Widen both before using the slot.
07:8BB0  16  16   LDA $37
07:8BB2  16  16   STA $0033,X       ; The claw receives the final link address at +$33.
07:8BB5  16  16   LDA $05
07:8BB7  16  16   STA $0005,X
07:8BBA  16  16   LDA $08
07:8BBC  16  16   STA $0008,X
07:8BBF  16  16   SEP #$20
07:8BC1   8  16   LDA #$07
07:8BC3   8  16   STA $000A,X       ; Local actor ID seven.
07:8BC6   8  16   STZ $000B,X       ; Child subtype is zero even for an anchor whose placement byte is nonzero.
07:8BC9   8  16   LDA #$01
07:8BCB   8  16   STA $0000,X       ; Activate the slot.
07:8BCE   8  16   LDA $11
07:8BD0   8  16   STA $0011,X
07:8BD3   8  16   LDA $18
07:8BD5   8  16   STA $0018,X
07:8BD8   8  16   STZ $001D,X
07:8BDB   8  16   STZ $0001,X
07:8BDE   8  16   STZ $0002,X
07:8BE1   8  16   STZ $0003,X
07:8BE4   8  16   SEP #$30          ; Also reached with X8 when a matching claw already exists.
07:8BE6   8   8   LDA #$02
07:8BE8   8   8   STA $7FCD63       ; Select centering command two.
07:8BEC   8   8   RTS
```

### 07:8BED

Center command.

```asm
; Source    M   X   Instruction       Interpretation
07:8BED   8   8   REP #$20
07:8BEF  16   8   LDA $05           ; Use the anchor integer X itself.
07:8BF1  16   8   JMP $8C17         ; Jump to the common bend calculation with A16 and X8.
```

### 07:8BF4

Tracking command.

```asm
; Source    M   X   Instruction       Interpretation
07:8BF4   8   8   REP #$30
07:8BF6  16  16   LDA $7FCD6A       ; Read the shared target address as a word.
07:8BFA  16  16   TAX
07:8BFB  16  16   LDA $0005,X       ; Fetch selected integer X through that pointer.
07:8BFE  16  16   JMP $8C17         ; Enter the same calculation with A16 and X16.
```

### 07:8C01

Carry command.

```asm
; Source    M   X   Instruction       Interpretation
07:8C01   8   8   REP #$20
07:8C03  16   8   LDA $7FCD65       ; Read the saved destination X.
07:8C07  16   8   JMP $8C17         ; Same calculation with A16 and X8.
```

### 07:8C17

Generate a signed bend in fixed-point angle units.

```asm
; Source    M   X   Instruction       Interpretation
07:8C17  16   8   PHP               ; Preserve the entering status. Tracking can have X16 here.
07:8C18  16   8   REP #$30          ; Widen both registers.
07:8C1A  16  16   SEC
07:8C1B  16  16   SBC $05           ; Subtract anchor X from the selected X.
07:8C1D  16  16   LDX #$0003
07:8C20  16  16   ASL A             ; Shift three times, wrapping at 16 bits.
07:8C21  16  16   DEX
07:8C22  16  16   BNE $07:8C20
07:8C24  16  16   CMP #$0000
07:8C27  16  16   BMI $07:8C33      ; Test sign after scaling.
07:8C29  16  16   CMP #$0300
07:8C2C  16  16   BCC $07:8C3B      ; Keep positive values below $0300.
07:8C2E  16  16   LDA #$0300        ; Cap at three whole angle units.
07:8C31  16  16   BRA $07:8C3B      ; Merge with the other branch.
```

### 07:8C33

Clamp the negative side and write six cumulative commands.

```asm
; Source    M   X   Instruction       Interpretation
07:8C33  16  16   CMP #$FD00
07:8C36  16  16   BCS $07:8C3B      ; Values from $FD00 through $FFFF already fit.
07:8C38  16  16   LDA #$FD00        ; Lower limit is minus three units.
07:8C3B  16  16   STA $7FCD60       ; Store the signed 8.8 bend.
07:8C3F  16  16   LDX #$0000
07:8C42  16  16   LDY #$0006        ; Six iterations.
07:8C45  16  16   LDA #$2000        ; Start at $2000, angle 32.
07:8C48  16  16   SEC               ; Reset carry for every subtraction.
07:8C49  16  16   SBC $7FCD60       ; Subtract the same bend cumulatively.
07:8C4D  16  16   STA $7FCD50,X     ; Word destinations are $7F:CD50 through $7F:CD5A at stride two. The last high byte is the claw goal.
07:8C51  16  16   INX
07:8C52  16  16   INX
07:8C53  16  16   DEY
07:8C54  16  16   BNE $07:8C48      ; Continue until all six have been written.
07:8C56  16  16   PLP               ; Restore the widths of the selected command path.
```

### 07:8C57

Bend return.

```asm
; Source    M   X   Instruction       Interpretation
07:8C57  16   8   RTS               ; Tracking returns with wide indexes. The other two commands return with byte indexes.
```

### 07:8C58

Claw dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
07:8C58   8   8   LDX $01           ; Load the lifecycle offset.
07:8C5A   8   8   JMP ($8C5D,X)     ; Follow offset two for the steering callers.
```

### 07:8C63

Claw setup.

```asm
; Source    M   X   Instruction       Interpretation
07:8C63   8   8   JSL $00DA22       ; Run shared actor setup.
07:8C67   8   8   LDA $11
07:8C69   8   8   STA $3A
07:8C6B   8   8   LDA #$00
07:8C6D   8   8   JSL $08C690
07:8C71   8   8   LDA #$02
07:8C73   8   8   STA $12
07:8C75   8   8   LDA #$FF
07:8C77   8   8   STA $26
07:8C79   8   8   LDA #$10
07:8C7B   8   8   STA $27
07:8C7D   8   8   LDA $0B
07:8C7F   8   8   BNE $07:8C89      ; Child subtype zero selects the following overrides.
07:8C81   8   8   LDA #$FF
07:8C83   8   8   STA $27
07:8C85   8   8   LDA #$00
07:8C87   8   8   STA $28
07:8C89   8   8   LDA #$20
07:8C8B   8   8   STA $35           ; Initial angle $20.
07:8C8D   8   8   LDA #$00
07:8C8F   8   8   STA $7FCD64       ; Clear the shared arming gate.
07:8C93   8   8   LDA #$03
07:8C95   8   8   STA $39           ; Seed a three-visit timer.
07:8C97   8   8   REP #$30
07:8C99  16  16   LDX $33           ; Read the tail address from +$33.
07:8C9B  16  16   LDA $0005,X
07:8C9E  16  16   STA $05           ; Copy predecessor integer X.
07:8CA0  16  16   LDA $0008,X
07:8CA3  16  16   STA $08           ; Copy predecessor integer Y.
07:8CA5  16  16   LDA #$C0E9
07:8CA8  16  16   STA $20           ; Contact descriptor $06:C0E9.
07:8CAA  16  16   LDA #$0000
07:8CAD  16  16   STA $7FCD6A       ; Clear selected target.
07:8CB1  16  16   SEP #$30
07:8CB3   8   8   LDA #$00
07:8CB5   8   8   STA $7FCD6C       ; Clear the grip latch.
07:8CB9   8   8   LDA #$02
07:8CBB   8   8   STA $01           ; Enter active mode.
07:8CBD   8   8   STZ $02           ; Start waiting.
07:8CBF   8   8   RTL
```

### 07:8CC0

Active action and pre-pose camera gate.

```asm
; Source    M   X   Instruction       Interpretation
07:8CC0   8   8   LDA $3A
07:8CC2   8   8   TSB $11
07:8CC4   8   8   LDX $02
07:8CC6   8   8   JSR ($8D1C,X)     ; Indexed JSR pushes the return address reused by the three steering tail jumps.
07:8CC9   8   8   JSL $00D813       ; Test the stored location before applying any new angular offset. A8 resumes here and X can be eight or sixteen bits.
07:8CCD   8   8   BCC $07:8CD9      ; Carry clear permits pose recomputation.
07:8CCF   8   8   LDA #$04
07:8CD1   8   8   STA $02           ; Otherwise choose immediate teardown.
07:8CD3   8   8   LDA #$FF
07:8CD5   8   8   STA $3B           ; Save the off-camera reason.
07:8CD7   8   8   BRA $07:8D15      ; Skip pose and further contact.
```

### 07:8CD9

Apply position, then test again for a grip.

```asm
; Source    M   X   Instruction       Interpretation
07:8CD9   8  16   JSR $8EF1         ; Use the angle already updated in the selected action. The waiting route can enter with X8.
07:8CDC   8  16   LDA $0F
07:8CDE   8  16   BMI $07:8CE4      ; A negative clock flag skips its advance.
07:8CE0   8  16   JSL $08C673       ; Advance the current sequence on the other route.
07:8CE4   8  16   SEP #$20
07:8CE6   8  16   JSR $8F38         ; The common overlap check sees the new pose.
07:8CE9   8  16   JSL $08D79A       ; Process weapon overlap with this position afterward.
```

### 07:8D15

Enter teardown.

```asm
; Source    M   X   Instruction       Interpretation
07:8D15   8  16   SEP #$20          ; X may be either width on camera rejection. A weapon result can use byte indexes.
07:8D17   8  16   LDA #$04
07:8D19   8  16   STA $01           ; Switch the lifecycle to four.
07:8D1B   8  16   RTL
```

### 07:8D24

Waiting phase gate.

```asm
; Source    M   X   Instruction       Interpretation
07:8D24   8   8   LDA $0F
07:8D26   8   8   BPL $07:8D2E      ; Skip sequence reset unless the control byte is negative.
07:8D28   8   8   LDA #$00
07:8D2A   8   8   JSL $08C690
07:8D2E   8   8   LDA $7FCD64
07:8D32   8   8   BEQ $07:8D50      ; Unarmed goes straight to the timer.
07:8D34   8   8   LDA $35
07:8D36   8   8   CMP #$20          ; Require exact center $20 before acquiring.
07:8D38   8   8   BNE $07:8D50      ; A noncenter angle reaches the timer with X8, bypassing the candidate service.
07:8D3A   8   8   JSR $8E7D         ; Ask for a nearby target. A hit returns Z set and X16.
```

### 07:8D3D

Waiting acquisition success.

```asm
; Source    M   X   Instruction       Interpretation
07:8D3D   8  16   BNE $07:8D50      ; Failure falls back to the timer. Miss widths depend on whether a list was scanned.
07:8D3F   8  16   LDA #$01
07:8D41   8  16   JSL $08C690       ; Select the acquisition sequence.
07:8D45   8  16   LDA #$04
07:8D47   8  16   STA $7FCD63       ; Tell the anchor to track the selected slot.
07:8D4B   8  16   LDA #$02
07:8D4D   8  16   STA $02           ; Set local phase two.
07:8D4F   8  16   RTS
```

### 07:8D50

Waiting countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:8D50   8   8   DEC $39           ; Decrement on waiting visits that do not acquire. An unsuccessful scan can leave wide X, but that route already had angle $20.
07:8D52   8   8   BEQ $07:8D55      ; Only expiry permits a turn or arming.
07:8D54   8   8   RTS
```

### 07:8D55

Waiting steering tail.

```asm
; Source    M   X   Instruction       Interpretation
07:8D55   8   8   LDA #$03
07:8D57   8   8   STA $39           ; Reload three before testing the angle.
07:8D59   8   8   LDA $35
07:8D5B   8   8   CMP #$20
07:8D5D   8   8   BEQ $07:8D62      ; Center chooses arming instead.
07:8D5F   8   8   JMP $8E68         ; Noncenter jumps with A8 and X8. The existing action return goes directly to the camera test.
```

### 07:8D62

Waiting arm branch.

```asm
; Source    M   X   Instruction       Interpretation
07:8D62   8   8   LDA #$01
07:8D64   8   8   STA $7FCD64       ; Set the gate when already centered on an expired timer. Reaching center during a turn does not execute this store until a later expiry.
07:8D68   8   8   RTS
```

### 07:8D69

Tracking range check.

```asm
; Source    M   X   Instruction       Interpretation
07:8D69   8   8   SEP #$30          ; Normalize both widths.
07:8D6B   8   8   JSR $8E7D         ; A hit leaves Z set and X16.
```

### 07:8D6E

Tracking miss.

```asm
; Source    M   X   Instruction       Interpretation
07:8D6E   8  16   BEQ $07:8D81      ; A hit goes to the overlap check. An empty fallback list instead reaches this instruction with X8.
07:8D70   8  16   LDA #$00
07:8D72   8  16   JSL $08C690
07:8D76   8  16   LDA #$00
07:8D78   8  16   STA $02           ; A miss returns to local phase zero.
07:8D7A   8  16   LDA #$02
07:8D7C   8  16   STA $7FCD63       ; Return the anchor to command two.
07:8D80   8  16   RTS
```

### 07:8D81

Tracking steering tail.

```asm
; Source    M   X   Instruction       Interpretation
07:8D81   8  16   JSR $8F38         ; Test overlap against the stored pose first. The helper saves and restores P.
07:8D84   8  16   LDA $7FCD6C       ; Read the latch explicitly.
07:8D88   8  16   BNE $07:8D8D      ; A grip skips the steering step.
07:8D8A   8  16   JMP $8E68         ; A selected target without a grip takes one step on each qualifying visit.
```

### 07:8D8D

Start carry after grip.

```asm
; Source    M   X   Instruction       Interpretation
07:8D8D   8  16   LDA #$73
07:8D8F   8  16   JSL $00851E       ; Request the grip cue.
07:8D93   8  16   LDA #$02
07:8D95   8  16   JSL $08C690       ; Install sequence two.
07:8D99   8  16   LDA #$32
07:8D9B   8  16   STA $7FCD69       ; Set the shared hold to 50.
07:8D9F   8  16   LDA #$06
07:8DA1   8  16   STA $7FCD63       ; Select the anchor carry command.
07:8DA5   8  16   LDA #$04
07:8DA7   8  16   STA $02           ; Local phase becomes four.
07:8DA9   8  16   RTS
```

### 07:8DAA

Carry while held.

```asm
; Source    M   X   Instruction       Interpretation
07:8DAA   8   8   SEP #$20
07:8DAC   8   8   REP #$10          ; Select wide indexes.
07:8DAE   8  16   LDA $7FCD69
07:8DB2   8  16   BEQ $07:8DB8      ; Only zero hold tests displacement.
07:8DB4   8  16   JSR $8F85         ; Pin the selected slot and return without advancing the angle.
07:8DB7   8  16   RTS
```

### 07:8DB8

Carry steering tail.

```asm
; Source    M   X   Instruction       Interpretation
07:8DB8   8  16   REP #$20
07:8DBA  16  16   LDA $05
07:8DBC  16  16   SEC
07:8DBD  16  16   SBC $7FCD65       ; Subtract destination X from the current stored claw X.
07:8DC1  16  16   BPL $07:8DC7      ; Use the magnitude of the word difference.
07:8DC3  16  16   EOR #$FFFF
07:8DC6  16  16   INC A
07:8DC7  16  16   CMP #$0018        ; Threshold 24 pixels.
07:8DCA  16  16   BCC $07:8DD4      ; Below 24 enters the release preparation path. Equality continues steering.
07:8DCC  16  16   JSR $8F85         ; Pin the target before the pose changes. This call preserves A16 and X16.
07:8DCF  16  16   SEP #$20          ; Narrow A only.
07:8DD1   8  16   JMP $8E68         ; Jump with A8 and X16 to take one step.
```

### 07:8DD4

Prepare release.

```asm
; Source    M   X   Instruction       Interpretation
07:8DD4  16  16   SEP #$20          ; Arrive after the word comparison.
07:8DD6   8  16   LDA #$00
07:8DD8   8  16   STA $7FCD6C       ; Clear grip latch.
07:8DDC   8  16   LDA #$06
07:8DDE   8  16   STA $02           ; Select local offset six for the next dispatch.
07:8DE0   8  16   RTS
```

### 07:8DE1

Release and direct steering call.

```asm
; Source    M   X   Instruction       Interpretation
07:8DE1   8   8   SEP #$20
07:8DE3   8   8   REP #$10          ; Widen indexes only.
07:8DE5   8  16   JSR $8F85         ; Pin the selected target once more.
07:8DE8   8  16   JSR $8E68         ; A8 and X16. JSR returns here to the following REP, unlike the three JMP callers.
07:8DEB   8  16   REP #$20          ; Widen A before loading the selected address. No branch uses the helper flags or angle result in A.
07:8DED  16  16   LDA $7FCD6A
07:8DF1  16  16   CMP #$09D8
07:8DF4  16  16   BNE $07:8E15      ; Nonplayer target skips player cleanup.
07:8DF6  16  16   SEP #$20
07:8DF8   8  16   LDA $0B
07:8DFA   8  16   BNE $07:8E0C      ; Only nonzero claw subtype takes the alternate player action.
07:8DFC   8  16   REP #$20
07:8DFE  16  16   STZ $09F2         ; Zero the player velocity words.
07:8E01  16  16   STZ $09F4
07:8E04  16  16   SEP #$20
07:8E06   8  16   JSL $08DC3C       ; Request player restoration.
07:8E0A   8  16   BRA $07:8E15      ; Rejoin the common reset.
```

### 07:8E0C

Alternate player release.

```asm
; Source    M   X   Instruction       Interpretation
07:8E0C   8  16   LDA #$04
07:8E0E   8  16   STA $09FE         ; Store the alternate damage input.
07:8E11   8  16   JSL $08DBE4       ; Invoke the alternate player response.
```

### 07:8E15

Reset selection after the last turn.

```asm
; Source    M   X   Instruction       Interpretation
07:8E15  16  16   REP #$20          ; Nonplayer path enters with A16. The two player paths arrive with A8.
07:8E17  16  16   LDA #$0000
07:8E1A  16  16   STA $7FCD6A       ; Clear both target bytes after steering.
07:8E1E  16  16   SEP #$20
07:8E20   8  16   LDA #$01
07:8E22   8  16   JSL $08C690       ; Select the returning sequence.
07:8E26   8  16   LDA #$03
07:8E28   8  16   STA $39           ; Reset the claw countdown to three.
07:8E2A   8  16   LDA #$02
07:8E2C   8  16   STA $7FCD63       ; Select anchor centering for a later command calculation.
07:8E30   8  16   LDA #$00
07:8E32   8  16   STA $02           ; Resume the waiting action. The angle itself is retained.
07:8E34   8  16   RTS
```

### 07:8E7D

Player-first range service.

```asm
; Source    M   X   Instruction       Interpretation
07:8E7D   8   8   REP #$30          ; Widen both registers.
07:8E7F  16  16   LDX #$09D8        ; First candidate is the player record.
07:8E82  16  16   JSR $8EB6         ; Compare both integer coordinates.
```

### 07:8E85

Player result and fallback query.

```asm
; Source    M   X   Instruction       Interpretation
07:8E85   8  16   BEQ $07:8EB3      ; Z set returns success.
07:8E87   8  16   SEP #$30          ; On miss narrow both registers.
07:8E89   8   8   LDA #$13
07:8E8B   8   8   STA $0A           ; Temporarily use ID $13 to request replacement targets.
07:8E8D   8   8   JSL $08DE15       ; Collect matching actors. Return both widths at eight.
```

### 07:8E91

Fallback search.

```asm
; Source    M   X   Instruction       Interpretation
07:8E91   8   8   LDA #$07
07:8E93   8   8   STA $0A           ; Restore claw ID seven.
07:8E95   8   8   CPY #$00
07:8E97   8   8   BEQ $07:8EAE      ; Empty byte length returns failure with byte indexes.
07:8E99   8   8   REP #$30
07:8E9B  16  16   TYA
07:8E9C  16  16   AND #$00FF        ; Use the low length byte.
07:8E9F  16  16   DEC A
07:8EA0  16  16   DEC A
07:8EA1  16  16   TAY               ; Start at length minus two.
07:8EA2  16  16   LDX $0000,Y       ; Read one slot pointer from scratch.
07:8EA5  16  16   JSR $8EB6         ; Apply the same range test.
```

### 07:8EA8

Fallback continuation or failure.

```asm
; Source    M   X   Instruction       Interpretation
07:8EA8   8  16   BEQ $07:8EB3      ; Z set selects success.
07:8EAA   8  16   DEY
07:8EAB   8  16   DEY
07:8EAC   8  16   BPL $07:8EA2      ; Move backward by two until the signed offset underflows.
07:8EAE   8  16   REP #$02          ; Clear Z explicitly. The empty-list route has X8 here.
07:8EB0   8  16   SEP #$20          ; Return byte A without changing Z.
07:8EB2   8  16   RTS
```

### 07:8EB3

Successful selection.

```asm
; Source    M   X   Instruction       Interpretation
07:8EB3   8  16   SEP #$22          ; Set Z with A8, leaving X16 for the tracking caller.
07:8EB5   8  16   RTS
```

### 07:8EB6

Candidate bounds and pointer write.

```asm
; Source    M   X   Instruction       Interpretation
07:8EB6  16  16   REP #$30          ; First probe uses A16. Repeated probes may begin in A8 and are widened again.
07:8EB8  16  16   LDA $05
07:8EBA  16  16   SEC
07:8EBB  16  16   SBC $0005,X       ; Signed horizontal separation.
07:8EBE  16  16   BPL $07:8EC4
07:8EC0  16  16   EOR #$FFFF
07:8EC3  16  16   INC A
07:8EC4  16  16   CMP #$0030        ; Magnitude must be less than 48.
07:8EC7  16  16   BCS $07:8EE2      ; Equality fails.
07:8EC9  16  16   LDA $08
07:8ECB  16  16   SEC
07:8ECC  16  16   SBC $0008,X
07:8ECF  16  16   BPL $07:8ED5
07:8ED1  16  16   EOR #$FFFF
07:8ED4  16  16   INC A
07:8ED5  16  16   CMP #$0030        ; Apply the same strict bound vertically.
07:8ED8  16  16   BCS $07:8EE2
07:8EDA  16  16   TXA
07:8EDB  16  16   STA $7FCD6A       ; Store the chosen slot address.
07:8EDF  16  16   SEP #$22          ; Success selects A8 and sets Z.
07:8EE1   8  16   RTS
```

### 07:8EE2

Failed candidate.

```asm
; Source    M   X   Instruction       Interpretation
07:8EE2  16  16   SEP #$20          ; Word comparisons reach this SEP with A16.
07:8EE4   8  16   LDA #$00
07:8EE6   8  16   STA $7FCD6A       ; Clear the target address one byte at a time.
07:8EEA   8  16   STA $7FCD6B
07:8EEE   8  16   REP #$02          ; Force Z clear even though the stored value is zero.
07:8EF0   8  16   RTS
```

### 07:8EF1

Pose read after the steering step.

```asm
; Source    M   X   Instruction       Interpretation
07:8EF1   8  16   PHP               ; Save P. The waiting path can enter with X8.
07:8EF2   8  16   SEP #$20
07:8EF4   8  16   REP #$10          ; Read a word predecessor address.
07:8EF6   8  16   LDX $33
07:8EF8   8  16   PHX               ; Save that address on the stack.
07:8EF9   8  16   SEP #$10          ; Index the signed offset table in byte mode.
07:8EFB   8   8   LDA $35           ; Read the updated angle from the record.
07:8EFD   8   8   ASL A
07:8EFE   8   8   AND #$7E          ; Select twice the low six angle bits.
07:8F00   8   8   TAY
07:8F01   8   8   LDA $C069,Y       ; Read the X offset from $06:C069.
07:8F04   8   8   BMI $07:8F0B      ; Negative chooses sign extension.
07:8F06   8   8   XBA
07:8F07   8   8   LDA #$00
07:8F09   8   8   BRA $07:8F0E      ; Join byte packing.
```

### 07:8F0B

Negative X.

```asm
; Source    M   X   Instruction       Interpretation
07:8F0B   8   8   XBA
07:8F0C   8   8   LDA #$FF          ; Supply high byte $FF.
```

### 07:8F0E

Apply X and select Y.

```asm
; Source    M   X   Instruction       Interpretation
07:8F0E   8   8   XBA
07:8F0F   8   8   REP #$30          ; Widen both registers for the predecessor sum.
07:8F11  16  16   PLX
07:8F12  16  16   PHX
07:8F13  16  16   CLC
07:8F14  16  16   ADC $0005,X       ; Add predecessor integer X.
07:8F17  16  16   STA $05           ; Store integer X without touching the fraction.
07:8F19  16  16   SEP #$30
07:8F1B   8   8   LDA $C06A,Y       ; Read the adjoining signed Y offset.
07:8F1E   8   8   BMI $07:8F25      ; Negative chooses sign extension.
07:8F20   8   8   XBA
07:8F21   8   8   LDA #$00
07:8F23   8   8   BRA $07:8F28      ; Join byte packing.
```

### 07:8F25

Negative Y.

```asm
; Source    M   X   Instruction       Interpretation
07:8F25   8   8   XBA
07:8F26   8   8   LDA #$FF          ; Supply high byte $FF.
```

### 07:8F28

Apply Y.

```asm
; Source    M   X   Instruction       Interpretation
07:8F28   8   8   XBA
07:8F29   8   8   REP #$30
07:8F2B  16  16   PLX               ; Recover the predecessor address.
07:8F2C  16  16   CLC
07:8F2D  16  16   ADC $0008,X       ; Add predecessor integer Y.
07:8F30  16  16   CLC
07:8F31  16  16   ADC #$000C        ; Add a fixed twelve pixels.
07:8F34  16  16   STA $08           ; Write integer Y only.
07:8F36  16  16   PLP               ; Restore caller status.
```

### 07:8F37

Pose return.

```asm
; Source    M   X   Instruction       Interpretation
07:8F37   8  16   RTS               ; Return with caller index width, including X8 on the waiting path.
```

### 07:8F38

Grip check used before and after pose computation.

```asm
; Source    M   X   Instruction       Interpretation
07:8F38   8  16   PHP               ; Save caller P, which may include X8 on the common path.
07:8F39   8  16   SEP #$30
07:8F3B   8   8   LDA $7FCD64
07:8F3F   8   8   BEQ $07:8F83      ; Gate must be armed.
07:8F41   8   8   LDA $7FCD6C
07:8F45   8   8   BNE $07:8F83      ; Skip if already latched.
07:8F47   8   8   REP #$30
07:8F49  16  16   LDA $7FCD6A
07:8F4D  16  16   BEQ $07:8F83      ; Require a selected pointer.
07:8F4F  16  16   TAX
07:8F50  16  16   JSL $08D865       ; Ask for overlap with the slot in X.
```

### 07:8F54

Latch the selected target.

```asm
; Source    M   X   Instruction       Interpretation
07:8F54   8  16   BCC $07:8F83      ; Carry clear cancels. Missing descriptors may return with A16 and also take that branch.
07:8F56   8  16   REP #$20
07:8F58  16  16   LDA $7FCD6A
07:8F5C  16  16   CMP #$09D8
07:8F5F  16  16   SEP #$20
07:8F61   8  16   BNE $07:8F68      ; Only the player requires the extra guard.
07:8F63   8  16   LDA $0A62
07:8F66   8  16   BNE $07:8F83      ; A nonzero player guard prevents grip.
07:8F68   8  16   LDA #$00
07:8F6A   8  16   STA $7FCD64       ; Disarm.
07:8F6E   8  16   LDA #$01
07:8F70   8  16   STA $7FCD6C       ; Set grip latch.
07:8F74   8  16   REP #$30
07:8F76  16  16   LDA $7FCD6A
07:8F7A  16  16   CMP #$09D8
07:8F7D  16  16   BNE $07:8F83      ; Skip the player response for an alternate target.
07:8F7F  16  16   JSL $08DBAC       ; Enter the player capture response.
07:8F83  16  16   PLP               ; Restore caller flags on all paths.
```

### 07:8F84

Grip return.

```asm
; Source    M   X   Instruction       Interpretation
07:8F84   8  16   RTS               ; Read the latch after this call. The arithmetic flags were restored.
```

### 07:8F85

Pin the selected record.

```asm
; Source    M   X   Instruction       Interpretation
07:8F85   8  16   PHP               ; Preserve caller P. The distant carry branch enters with word A.
07:8F86   8  16   REP #$30
07:8F88  16  16   LDA $7FCD6A
07:8F8C  16  16   BEQ $07:8FA6      ; No selected pointer means no writes.
07:8F8E  16  16   TAX
07:8F8F  16  16   LDA #$0000
07:8F92  16  16   STA $001A,X       ; Clear both target velocities.
07:8F95  16  16   STA $001C,X
07:8F98  16  16   LDA $05
07:8F9A  16  16   STA $0005,X       ; Copy current claw X.
07:8F9D  16  16   LDA $08
07:8F9F  16  16   CLC
07:8FA0  16  16   ADC #$0008        ; Add eight pixels to current claw Y.
07:8FA3  16  16   STA $0008,X       ; Store the target integer Y before the next claw pose update.
07:8FA6  16  16   PLP               ; Restore the exact entering widths.
```

### 07:8FA7

Pin return.

```asm
; Source    M   X   Instruction       Interpretation
07:8FA7   8  16   RTS               ; A16 on return to $07:8DCF. Hold and release callers return with A8.
```

### 80:CEEE

Ordinary actor group.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; Run type 3 actors before the small-object pass.
```

### 80:CF2F

Later small-object gate.

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29
80:CF32   8   8   BEQ $80:CF39      ; Zero $1F29 selects normal small processing.
80:CF34   8   8   JSR $D02D         ; Restricted processing can skip updates.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Later small object group.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; Update links in the normal small pass.
```

### 80:D018

Small ID dispatch excerpt.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A           ; Read the link effect ID.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; $F653 plus twice ID selects the program-bank pointer.
```

### 80:F6EF

Link effect bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F6EF   8   8   JSL $01E728       ; Enter effect four.
80:F6F3   8   8   RTS
```

### 01:E728

Independent link state.

```asm
; Source    M   X   Instruction       Interpretation
01:E728   8   8   LDX $01
01:E72A   8   8   JMP ($E72D,X)     ; Choose a lifecycle offset.
```

### 01:E733

Link initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:E733   8   8   LDA #$04
01:E735   8   8   STA $12
01:E737   8   8   LDA #$20
01:E739   8   8   STA $1E           ; Initial angle $20.
01:E73B   8   8   LDA #$03
01:E73D   8   8   STA $16
01:E73F   8   8   LDA #$03
01:E741   8   8   CLC
01:E742   8   8   ADC $0B           ; Add the one-based ordinal to three.
01:E744   8   8   STA $1F           ; Save the initial countdown, four to eight on the five-link path.
01:E746   8   8   STZ $1D
01:E748   8   8   LDA #$05
01:E74A   8   8   JSL $08C690
01:E74E   8   8   LDA #$02
01:E750   8   8   STA $01           ; Select active mode.
01:E752   8   8   RTL
```

### 01:E753

Individual link steering.

```asm
; Source    M   X   Instruction       Interpretation
01:E753   8   8   LDA $7FCD69
01:E757   8   8   BNE $01:E787      ; Hold suppresses the step.
01:E759   8   8   LDA $1D
01:E75B   8   8   BNE $01:E78B      ; Nonzero relay leaves normal logic.
01:E75D   8   8   DEC $1F
01:E75F   8   8   BNE $01:E777      ; Wait until expiry.
01:E761   8   8   LDA #$03
01:E763   8   8   STA $1F           ; Reload three.
01:E765   8   8   LDX $1C           ; Twice the ordinal indexes the high byte.
01:E767   8   8   LDA $1E
01:E769   8   8   CMP $7FCD51,X     ; Address $7F:CD51 plus ten is $7F:CD5B. Link five uses the same goal as the claw, but has a separate angle and clock.
01:E76D   8   8   BEQ $01:E775      ; Equal rejoins store.
01:E76F   8   8   BPL $01:E774      ; Positive difference selects decrement.
01:E771   8   8   INC A             ; Otherwise increment once.
01:E772   8   8   BRA $01:E775      ; Skip decrement.
```

### 01:E774

Link result.

```asm
; Source    M   X   Instruction       Interpretation
01:E774   8   8   DEC A             ; Subtract one.
01:E775   8   8   STA $1E           ; Write link angle.
01:E777   8   8   JSR $E7CF         ; Recompute from predecessor even between turns.
01:E77A   8   8   LDA $1E
01:E77C   8   8   LSR A
01:E77D   8   8   LSR A
01:E77E   8   8   AND #$0F
01:E780   8   8   CLC
01:E781   8   8   ADC #$03
01:E783   8   8   JSL $08C690
01:E787   8   8   JML $00D859       ; Submit the link.
```

### 01:E7CF

Link X lookup.

```asm
; Source    M   X   Instruction       Interpretation
01:E7CF   8   8   PHP
01:E7D0   8   8   SEP #$20
01:E7D2   8   8   REP #$10
01:E7D4   8  16   LDX $1A           ; Load word predecessor pointer.
01:E7D6   8  16   PHX
01:E7D7   8  16   SEP #$10
01:E7D9   8   8   LDA $1E
01:E7DB   8   8   ASL A
01:E7DC   8   8   AND #$7E          ; Select a pair by twice the low six angle bits.
01:E7DE   8   8   TAY
01:E7DF   8   8   LDA $E755,Y       ; X offset from the separate link table.
01:E7E2   8   8   BMI $01:E7E9      ; Negative selects extension.
01:E7E4   8   8   XBA
01:E7E5   8   8   LDA #$00
01:E7E7   8   8   BRA $01:E7EC      ; Join low-byte packing.
```

### 01:E7E9

Negative X link delta.

```asm
; Source    M   X   Instruction       Interpretation
01:E7E9   8   8   XBA
01:E7EA   8   8   LDA #$FF          ; High byte $FF.
```

### 01:E7EC

Link X and Y lookup.

```asm
; Source    M   X   Instruction       Interpretation
01:E7EC   8   8   XBA
01:E7ED   8   8   REP #$30
01:E7EF  16  16   PLX
01:E7F0  16  16   PHX
01:E7F1  16  16   CLC
01:E7F2  16  16   ADC $0005,X       ; Add predecessor X.
01:E7F5  16  16   STA $05           ; Store integer X.
01:E7F7  16  16   SEP #$30
01:E7F9   8   8   LDA $E756,Y       ; Read signed Y.
01:E7FC   8   8   BMI $01:E803      ; Negative selects extension.
01:E7FE   8   8   XBA
01:E7FF   8   8   LDA #$00
01:E801   8   8   BRA $01:E806      ; Join byte packing.
```

### 01:E803

Negative Y link delta.

```asm
; Source    M   X   Instruction       Interpretation
01:E803   8   8   XBA
01:E804   8   8   LDA #$FF          ; High byte $FF.
```

### 01:E806

Link Y position.

```asm
; Source    M   X   Instruction       Interpretation
01:E806   8   8   XBA
01:E807   8   8   REP #$30
01:E809  16  16   PLX
01:E80A  16  16   CLC
01:E80B  16  16   ADC $0008,X       ; Add predecessor Y without the extra claw bias.
01:E80E  16  16   STA $08           ; Store integer Y.
01:E810  16  16   PLP               ; Restore status.
```

### 01:E811

Link return.

```asm
; Source    M   X   Instruction       Interpretation
01:E811   8   8   RTS               ; Return A8 and X8.
```

### 08:DE15

Actor candidate list.

```asm
; Source    M   X   Instruction       Interpretation
08:DE15   8   8   REP #$30          ; Normalize both widths to words.
08:DE17  16  16   LDY #$0000
08:DE1A  16  16   LDX #$0D18        ; Start at $0D18.
08:DE1D  16  16   LDA $0000,X
08:DE20  16  16   BEQ $08:DE3C      ; Ignore empty headers.
08:DE22  16  16   SEP #$20
08:DE24   8  16   LDA $000A,X
08:DE27   8  16   CMP $0A           ; Compare temporary ID.
08:DE29   8  16   REP #$20
08:DE2B  16  16   BNE $08:DE3C
08:DE2D  16  16   TXA
08:DE2E  16  16   STA $0000,Y       ; Append a word slot address to scratch.
08:DE31  16  16   TDC
08:DE32  16  16   STA $002C
08:DE35  16  16   CPX $002C
08:DE38  16  16   BEQ $08:DE3C      ; Exclude the caller from the returned byte length.
08:DE3A  16  16   INY               ; Advance Y twice per match.
08:DE3B  16  16   INY
08:DE3C  16  16   TXA
08:DE3D  16  16   CLC
08:DE3E  16  16   ADC #$0040        ; Step $40.
08:DE41  16  16   TAX
08:DE42  16  16   CMP #$10D8
08:DE45  16  16   BCC $08:DE1D      ; Stop before $10D8.
08:DE47  16  16   SEP #$30          ; Return byte widths with Y holding the list length.
08:DE49   8   8   RTL
```

### 00:D813

Camera check after the action.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8  16   REP #$20          ; The selected action may leave X8 instead. No index is used.
00:D815  16  16   SEC
00:D816  16  16   LDA $05
00:D818  16  16   SBC $1E5D
00:D81B  16  16   CLC
00:D81C  16  16   ADC #$0040
00:D81F  16  16   CMP #$0180        ; Unsigned relative X plus 64 must be below 384.
00:D822  16  16   BCS $00:D831      ; X rejection returns carry set.
00:D824  16  16   SEC
00:D825  16  16   LDA $08
00:D827  16  16   SBC $1E60
00:D82A  16  16   CLC
00:D82B  16  16   ADC #$0040
00:D82E  16  16   CMP #$0160        ; Otherwise the relative Y plus 64 must be below 352.
00:D831  16  16   SEP #$20          ; Restore A8, preserving the comparison carry.
00:D833   8  16   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-actor-mecha-arm.md`
- `XSharp.Enemies.X2/Enemies/Functional/MechaArm.cs`
- `XSharp.Tests/X2MechaArmReviewTests.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Enemies.X2/Module.cs`
- `docs/enemies/common-enemy-inventory.json`
- `EnemyExtractor/Cpu65816.cs`
- `docs/parity/cloud-reviews/b39-mecha-phase.md`

## Open questions

- The placement inventory gives type 3 anchor $05 at stage 0 record 44 (6344,856), parameter zero, and stage 9 records 41 and 51 (1000,1328) and (1432,1296), parameter one. Coordinates and indices are decimal. No direct type 3 $07 or $13 appears in this inventory. The anchor constructs $07 dynamically. Other target producers or subtype paths remain unresolved.
- For normal deltas the anchor computes bend = clamp(8 * delta, -768, 768) and the claw goal is the high byte of 8192 - 6 * bend. Deltas -96, -80, 0, 1, 80 and 96 give angles 50, 47, 32, 31, 17 and 14. MechaArm.TurnClaw uses Math.Sign. Its direction agrees with the wrapped byte N and Z branches for all 1369 current and goal pairs from 14 through 50. Both signed offset tables also match the managed calculations at all 37 angles each, including the special X treatment at 48. These are static checks of expressions and table values.
- The native compare uses the raw byte. A difference of $80 increments and 63 toward zero decrements. The word scaling wraps before sign clamping, so a hypothetical X delta of 4096 yields goal 50 while the managed integer calculation gives 14. Reachability beyond the normal range is unproven.
- On tracking loss $07:8D78 and $07:8D7C reset the two selectors while leaving the arming gate and waiting countdown intact. A centered, armed claw can therefore retry on the next waiting visit. Check the host reset and invincibility conditions separately. The early player-only host comparison predates c5420d0b5. The version at ce0f310a6 includes a fallback to actor $13.
- In the B39 and B45 controls the link records $1818 through $1898 initialize at age zero. The claw consumes the previous tail coordinates. The managed controller at ec8ed7b1f advances from a delayed command but initializes the five link counters to 6 through 10. It differs on 550 of 1,890 measured claw positions and releases the player one update late in six captures. With 5 through 9 only in the isolated fixture all eight reported field groups agree. The listed report gives the exact alignment, build and exclusions.
- The claw clears $7F:CD6C at $07:8DD8 before it requests fall at $07:8E06. Phase six still holds the player pointer. Neither direct table probes nor that controlled clock test establish displays, simultaneous anchors, other target producers or every placement of the packaged game.
