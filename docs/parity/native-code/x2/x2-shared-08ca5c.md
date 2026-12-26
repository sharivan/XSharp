# X2 — Direct Cx4 upload lists for seven caller sites

Entry `$08:CA5C` at file offset `$044A5C` in the unheadered image. The two listed actor calls share this entry with Morph Moth, Magna Centipede, Overdrive Ostrich, Serges and the fixed-record sequence at $2A:AF38. The service clears bit 7 of +$17, uses the remaining pose even on repeated calls, reads a relative word from DBR $05 at the table in +$31, and submits six-byte descriptors through $7E:2689. A zero first length skips the list. Bit 15 of each destination marks its last row. The exit restores P and forces DBR $06. These callers enter with byte registers and D on their own record.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current record D | +$17 | 1 | Pose in the low seven bits. The pending bit is removed even when the first length is zero. | `08:CA5F`, `08:CA63`, `08:CA6B`, `08:CA6D` |
| Current record D | +$31 | 2 | Little-endian near pointer used as directory base and origin for the stored relative words. | `05:8849`, `05:884D`, `29:B5D8`, `29:9B30`, `04:ABC7`, `03:AB00`, `08:F305`, `2A:AF6B`, `08:CA73`, `08:CA75` |
| Descriptor at DB:$0000+X | +$00 | 1 | Length in units of sixteen bytes. The first row alone has a zero guard. | `08:CA7A`, `08:CA7D`, `08:CA87`, `08:CA93` |
| Descriptor at DB:$0000+X | +$01 | 3 | Little-endian source address, copied directly. | `08:CA81`, `08:CA96` |
| Descriptor at DB:$0000+X | +$04 | 2 | Low 15 bits address the destination. Bit 15 ends the list after this command. | `08:CA9C`, `08:CA9F`, `08:CAB5` |
| Cx4 window | $7F40 | 3 | Source word and bank. The bank is written first. | `08:CA84`, `08:CA99` |
| Cx4 window | $7F43 | 2 | Length in bytes. | `08:CA93` |
| Cx4 window | $7F45 | 2 | Destination without the list terminator. | `08:CAA1`, `08:CAB8` |
| Bank $05 | $A4B1 | 4 | Magna Centipede relative words $04 $0A. Each points to one $0460-byte command. | `08:CA73`, `08:CA75` |
| Bank $05 | $A4C1 | 2 | Actor $48 relative words $02. Each points to one $0200-byte command. | `08:CA73`, `08:CA75` |
| Bank $05 | $A4C9 | 2 | Serges relative words $02. Each points to one $0480-byte command. | `08:CA73`, `08:CA75` |
| Bank $05 | $A4D1 | 2 | Actor $5D relative words $02. Each points to one $0480-byte command. | `08:CA73`, `08:CA75` |
| Bank $05 | $A4D9 | 20 | Morph Moth relative words $14 $1A $20 $26 $2C $32 $38 $3E $38 $44. Each points to one $0480-byte command. Poses 6 and 8 alias the same descriptor. | `08:CA73`, `08:CA75` |
| Bank $05 | $A548 | 8 | Overdrive runner relative words $08 $0E $14 $1A. Each points to one $05A0-byte command. | `08:CA73`, `08:CA75` |
| Bank $05 | $A6D9 | 16 | Fixed record $0D98 relative words $10 $16 $1C $22 $28 $2E $34 $3A. Each points to one $0600-byte command. | `08:CA73`, `08:CA75` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:E704` | `BC F2` | `08` | `08:F2BC` | `08:E6FE` | Overdrive Ostrich runner, role offset two. |
| `08:F2C1` | `C9 F2` | `08` | `08:F2C9` | `08:F2BE` | Initialize group $4A. |
| `08:F2C3` | `21 F3` | `08` | `08:F321` | `08:F2BE` | Reaches $F360. |
| `08:F2C5` | `6E F3` | `08` | `08:F36E` | `08:F2BE` | Can reach $F3D4 while +$0E is nonzero. |
| `08:F2C7` | `DC F3` | `08` | `08:F3DC` | `08:F2BE` | End countdown. |
| `29:B5D6` | `D1 A4` | `05` | `05:A4D1` | `29:B5D5` | Directory at $05:A4D1. |
| `29:9B2E` | `C9 A4` | `05` | `05:A4C9` | `29:9B2D` | Directory at $05:A4C9. |
| `04:ABC5` | `B1 A4` | `05` | `05:A4B1` | `04:ABC4` | Directory at $05:A4B1. |
| `03:AAFE` | `D9 A4` | `05` | `05:A4D9` | `03:AAFD` | Directory at $05:A4D9. |
| `08:F303` | `48 A5` | `05` | `05:A548` | `08:F302` | Directory at $05:A548. |
| `2A:AF69` | `D9 A6` | `05` | `05:A6D9` | `2A:AF68` | Directory at $05:A6D9. |
| `05:A4B6` | `80 CC 28` | encoded | `28:CC80` | `08:CA96` | Magna Centipede, pose 0. Source word and bank for the terminal command at $05:A4B5. |
| `05:A4BC` | `E0 D0 28` | encoded | `28:D0E0` | `08:CA96` | Magna Centipede, pose 1. Source word and bank for the terminal command at $05:A4BB. |
| `05:A4C4` | `80 A5 2A` | encoded | `2A:A580` | `08:CA96` | Actor $48, pose 0. Source word and bank for the terminal command at $05:A4C3. |
| `05:A4CC` | `00 9B 2B` | encoded | `2B:9B00` | `08:CA96` | Serges, pose 0. Source word and bank for the terminal command at $05:A4CB. |
| `05:A4D4` | `00 F7 2B` | encoded | `2B:F700` | `08:CA96` | Actor $5D, pose 0. Source word and bank for the terminal command at $05:A4D3. |
| `05:A4EE` | `40 DB 28` | encoded | `28:DB40` | `08:CA96` | Morph Moth, pose 0. Source word and bank for the terminal command at $05:A4ED. |
| `05:A4F4` | `80 FB 2B` | encoded | `2B:FB80` | `08:CA96` | Morph Moth, pose 1. Source word and bank for the terminal command at $05:A4F3. |
| `05:A4FA` | `00 86 2A` | encoded | `2A:8600` | `08:CA96` | Morph Moth, pose 2. Source word and bank for the terminal command at $05:A4F9. |
| `05:A500` | `80 8A 2A` | encoded | `2A:8A80` | `08:CA96` | Morph Moth, pose 3. Source word and bank for the terminal command at $05:A4FF. |
| `05:A506` | `00 8F 2A` | encoded | `2A:8F00` | `08:CA96` | Morph Moth, pose 4. Source word and bank for the terminal command at $05:A505. |
| `05:A50C` | `80 93 2A` | encoded | `2A:9380` | `08:CA96` | Morph Moth, pose 5. Source word and bank for the terminal command at $05:A50B. |
| `05:A512` | `00 98 2A` | encoded | `2A:9800` | `08:CA96` | Morph Moth, poses 6 and 8. Source word and bank for the terminal command at $05:A511. |
| `05:A518` | `80 9C 2A` | encoded | `2A:9C80` | `08:CA96` | Morph Moth, pose 7. Source word and bank for the terminal command at $05:A517. |
| `05:A51E` | `00 A1 2A` | encoded | `2A:A100` | `08:CA96` | Morph Moth, pose 9. Source word and bank for the terminal command at $05:A51D. |
| `05:A551` | `00 B6 28` | encoded | `28:B600` | `08:CA96` | Overdrive runner, pose 0. Source word and bank for the terminal command at $05:A550. |
| `05:A557` | `A0 BB 28` | encoded | `28:BBA0` | `08:CA96` | Overdrive runner, pose 1. Source word and bank for the terminal command at $05:A556. |
| `05:A55D` | `40 C1 28` | encoded | `28:C140` | `08:CA96` | Overdrive runner, pose 2. Source word and bank for the terminal command at $05:A55C. |
| `05:A563` | `E0 C6 28` | encoded | `28:C6E0` | `08:CA96` | Overdrive runner, pose 3. Source word and bank for the terminal command at $05:A562. |
| `05:A6EA` | `00 E8 0C` | encoded | `0C:E800` | `08:CA96` | Fixed record $0D98, pose 0. Source word and bank for the terminal command at $05:A6E9. |
| `05:A6F0` | `00 EE 0C` | encoded | `0C:EE00` | `08:CA96` | Fixed record $0D98, pose 1. Source word and bank for the terminal command at $05:A6EF. |
| `05:A6F6` | `00 F4 0C` | encoded | `0C:F400` | `08:CA96` | Fixed record $0D98, pose 2. Source word and bank for the terminal command at $05:A6F5. |
| `05:A6FC` | `00 FA 0C` | encoded | `0C:FA00` | `08:CA96` | Fixed record $0D98, pose 3. Source word and bank for the terminal command at $05:A6FB. |
| `05:A702` | `00 80 2A` | encoded | `2A:8000` | `08:CA96` | Fixed record $0D98, pose 4. Source word and bank for the terminal command at $05:A701. |
| `05:A708` | `40 D5 28` | encoded | `28:D540` | `08:CA96` | Fixed record $0D98, pose 5. Source word and bank for the terminal command at $05:A707. |
| `05:A70E` | `40 99 2F` | encoded | `2F:9940` | `08:CA96` | Fixed record $0D98, pose 6. Source word and bank for the terminal command at $05:A70D. |
| `05:A714` | `00 95 2B` | encoded | `2B:9500` | `08:CA96` | Fixed record $0D98, pose 7. Source word and bank for the terminal command at $05:A713. |
| `08:CAA9` | `89 26 7E` | encoded | `7E:2689` | `08:CAA8` | Submit zero via the copied Cx4 bridge, preserving the wide X cursor. |
| `08:CAC0` | `89 26 7E` | encoded | `7E:2689` | `08:CABF` | Submit zero once more. No further address increment follows. |
| `05:87FE` | `FE 88` | `05` | `05:88FE` | `05:87FD` | Enter the angle and projection sequence. |
| `05:88FF` | `5C CA 08` | encoded | `08:CA5C` | `05:88FE` | Load the selected input through +$31. |
| `29:B5B4` | `66 B7` | `29` | `29:B766` | `29:B5B3` | Invoke the transform on the readiness path. |
| `29:B648` | `66 B7` | `29` | `29:B766` | `29:B647` | Invoke the same transform after movement. |
| `29:B767` | `5C CA 08` | encoded | `08:CA5C` | `29:B766` | Supply the selected actor $5D input. |
| `29:9D7A` | `DF A0` | `29` | `29:A0DF` | `29:9D79` | Enter the three-part projection update. |
| `29:A0E0` | `5C CA 08` | encoded | `08:CA5C` | `29:A0DF` | Read the current input before writing its angle from +$3B. |
| `04:ABEE` | `40 B7` | `04` | `04:B740` | `04:ABED` | Enter the transform after selecting the initial record. |
| `04:B100` | `40 B7` | `04` | `04:B740` | `04:B0FF` | Call the same transform after choosing the tail-dependent record. |
| `04:B779` | `5C CA 08` | encoded | `08:CA5C` | `04:B778` | Submit the input before the transform. |
| `04:B783` | `80 26 7E` | encoded | `7E:2680` | `04:B782` | Run program $0B with X=1 and Y=0. |
| `04:B789` | `9B E3 08` | encoded | `08:E39B` | `04:B788` | Use movement record $0B for the output copy. |
| `04:B78F` | `03 E3 08` | encoded | `08:E303` | `04:B78E` | Queue the group at byte offset $20. |
| `03:B372` | `5C CA 08` | encoded | `08:CA5C` | `03:B371` | Submit the current pose every slice, including a repeated pose. |
| `08:F317` | `90 C6 08` | encoded | `08:C690` | `08:F316` | Load the initial record with its pose flag. |
| `08:F361` | `EB F3` | `08` | `08:F3EB` | `08:F360` | Submit a slice before decrementing +$37. |
| `08:F3D5` | `EB F3` | `08` | `08:F3EB` | `08:F3D4` | Submit a slice in the visible continuation. |
| `08:F3EC` | `5C CA 08` | encoded | `08:CA5C` | `08:F3EB` | Read the pose at the start of the slice. |
| `2A:AF50` | `70 B1` | `2A` | `2A:B170` | `2A:AF4F` | Call the projection after a local handler when $1EC1 was zero. |
| `2A:B171` | `5C CA 08` | encoded | `08:CA5C` | `2A:B170` | Submit the pose before configuring the three-part projection. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:CA5C

Lookup, first-row guard and nonterminal loop. Arithmetic assumes binary mode.

```asm
; Source    M   X   Instruction       Interpretation
08:CA5C   8   8   PHP               ; Save P, without saving DBR.
08:CA5D   8   8   SEP #$30          ; Narrow A and both indices. A wider caller also loses the high bytes of X and Y.
08:CA5F   8   8   LDA $17           ; Read the current pose and request flag.
08:CA61   8   8   AND #$7F          ; Remove the sign bit without a preceding branch.
08:CA63   8   8   STA $17           ; A clear bit on entry still permits a transfer.
08:CA65   8   8   PEA $0605         ; Push high byte $06 then low byte $05. The two PLBs consume them in reverse order.
08:CA68   8   8   PLB               ; Use DBR $05 for the directory and descriptors.
08:CA69   8   8   REP #$30          ; Use 16-bit A, X and Y for pointer arithmetic.
08:CA6B  16  16   LDA $17
08:CA6D  16  16   AND #$00FF        ; Drop neighboring +$18.
08:CA70  16  16   ASL A
08:CA71  16  16   TAY               ; Y is twice the low seven pose bits.
08:CA72  16  16   CLC
08:CA73  16  16   LDA ($31),Y       ; Read a word at DB:(D+$31)+Y, using the stored near pointer.
08:CA75  16  16   ADC $31           ; Add that same base, with carry cleared at $CA72.
08:CA77  16  16   TAX               ; X holds the low 16 bits of the descriptor address.
08:CA78  16  16   SEP #$20          ; Keep the indices wide.
08:CA7A   8  16   LDA $0000,X       ; A zero length at the selected head means no transfer.
08:CA7D   8  16   BEQ $08:CAC3      ; This exit reaches PLB with 16-bit indices.
08:CA7F   8  16   SEP #$20          ; The next-row back edge skips the empty-head test.
08:CA81   8  16   LDA $0003,X       ; The source bank is the high byte of the three-byte address.
08:CA84   8  16   STA $7F42         ; Write it before the source word.
08:CA87   8  16   LDA $0000,X
08:CA8A   8  16   REP #$21          ; Widen A, keeping the row index.
08:CA8C  16  16   AND #$00FF        ; Use an unsigned length in units of sixteen bytes.
08:CA8F  16  16   ASL A
08:CA90  16  16   ASL A
08:CA91  16  16   ASL A
08:CA92  16  16   ASL A
08:CA93  16  16   STA $7F43         ; Write up to $0FF0 bytes as a little-endian count.
08:CA96  16  16   LDA $0001,X
08:CA99  16  16   STA $7F40         ; Copy the source word directly, with no loaded-resource offset.
08:CA9C  16  16   LDA $0004,X       ; The destination high bit terminates the list.
08:CA9F  16  16   BMI $08:CAB5      ; BMI reads the sign of the full word.
08:CAA1  16  16   STA $7F45         ; A nonterminal destination already has its high bit clear.
08:CAA4  16  16   SEP #$20
08:CAA6   8  16   LDA #$00
08:CAA8   8  16   JSL $7E2689       ; Submit zero via the copied Cx4 bridge, preserving the wide X cursor.
08:CAAC   8  16   REP #$21          ; Reestablish word A and clear carry after the call.
08:CAAE  16  16   TXA
08:CAAF  16  16   ADC #$0006        ; Advance six bytes modulo 65536.
08:CAB2  16  16   TAX
08:CAB3  16  16   BRA $08:CA7F      ; Read another row without testing its length first.
```

### 08:CAB5

Terminal row, entered with both widths wide.

```asm
; Source    M   X   Instruction       Interpretation
08:CAB5  16  16   AND #$7FFF        ; Remove bit 15 before the destination write.
08:CAB8  16  16   STA $7F45         ; The reviewed directories supply $6600 here.
08:CABB  16  16   SEP #$30          ; Truncate X and Y to bytes before the last call.
08:CABD   8   8   LDA #$00
08:CABF   8   8   JSL $7E2689       ; Submit zero once more. No further address increment follows.
```

### 08:CAC3

Shared epilogue. X is eight bits after a terminal row and sixteen on the empty path. Both opcodes have invariant length.

```asm
; Source    M   X   Instruction       Interpretation
08:CAC3   8   8   PLB               ; Consume the saved constant $06 as DBR, even for an empty list.
08:CAC4   8   8   PLP               ; Restore all entry flags and widths. X and Y values are scratch.
```

### 08:CAC5

Exit for the reviewed byte-width callers.

```asm
; Source    M   X   Instruction       Interpretation
08:CAC5   8   8   RTL               ; D is unchanged. On the empty path A low is zero. After a submission the bridge loads the interrupt mirror before its return.
```

### 08:C9B8

Control case from the other graphics reader in x2-actor-02.

```asm
; Source    M   X   Instruction       Interpretation
08:C9B8   8   8   PHP
08:C9B9   8   8   SEP #$30
08:C9BB   8   8   LDA $17           ; Read the same field.
08:C9BD   8   8   BPL $08:C9B6      ; Here a clear high bit exits before any directory lookup.
08:C9BF   8   8   AND #$7F          ; Mask only after testing the flag.
08:C9C1   8   8   STA $17
```

### 05:8847

Actor $48 writes the base in two byte stores.

```asm
; Source    M   X   Instruction       Interpretation
05:8847   8   8   LDA #$C1
05:8849   8   8   STA $31           ; Low byte $C1.
05:884B   8   8   LDA #$A4
05:884D   8   8   STA $32           ; High byte $A4, giving $05:A4C1 during the lookup.
```

### 05:87FD

Actor $48 active route.

```asm
; Source    M   X   Instruction       Interpretation
05:87FD   8   8   JSR $88FE         ; Enter the angle and projection sequence.
```

### 05:88FE

Actor $48 uses the upload before transform parameters.

```asm
; Source    M   X   Instruction       Interpretation
05:88FE   8   8   JSL $08CA5C       ; Load the selected input through +$31.
05:8902   8   8   REP #$20
05:8904  16   8   LDA $33
05:8906  16   8   EOR #$FFFF
05:8909  16   8   AND #$01FF        ; Mask the complement of +$33 to nine bits.
05:890C  16   8   STA $7F80         ; The angle register is distinct from the upload ports.
```

### 29:B5D1

Actor $5D setup.

```asm
; Source    M   X   Instruction       Interpretation
29:B5D1   8   8   REP #$20
29:B5D3  16   8   STZ $35           ; Clear the angle word.
29:B5D5  16   8   LDA #$A4D1        ; Directory at $05:A4D1.
29:B5D8  16   8   STA $31           ; Publish the near pointer.
```

### 29:B5B3

Actor $5D introduction.

```asm
; Source    M   X   Instruction       Interpretation
29:B5B3   8   8   JSR $B766         ; Invoke the transform on the readiness path.
```

### 29:B647

Actor $5D active path.

```asm
; Source    M   X   Instruction       Interpretation
29:B647   8   8   JSR $B766         ; Invoke the same transform after movement.
```

### 29:B766

The second queued call site.

```asm
; Source    M   X   Instruction       Interpretation
29:B766   8   8   JSL $08CA5C       ; Supply the selected actor $5D input.
29:B76A   8   8   REP #$20
29:B76C  16   8   LDA $35
29:B76E  16   8   EOR #$FFFF
29:B771  16   8   AND #$01FF        ; Mask the complement of +$35 to nine bits.
29:B774  16   8   STA $7F80
```

### 29:9B2D

Serges initialization traced by x2-fortress-boss.

```asm
; Source    M   X   Instruction       Interpretation
29:9B2D  16   8   LDA #$A4C9        ; Directory at $05:A4C9.
29:9B30  16   8   STA $31           ; Publish the near pointer.
```

### 29:9D79

Serges action in x2-pool-fa37-26.

```asm
; Source    M   X   Instruction       Interpretation
29:9D79   8   8   JSR $A0DF         ; Enter the three-part projection update.
```

### 29:A0DF

Serges projection.

```asm
; Source    M   X   Instruction       Interpretation
29:A0DF   8   8   JSL $08CA5C       ; Read the current input before writing its angle from +$3B.
```

### 04:ABB8

Magna Centipede arrival initializes the transform.

```asm
; Source    M   X   Instruction       Interpretation
04:ABB8   8   8   REP #$20
04:ABBA  16   8   LDA #$0808
04:ABBD  16   8   STA $37           ; First scale word.
04:ABBF  16   8   LDA #$0AD8
04:ABC2  16   8   STA $3A           ; Second scale word.
04:ABC4  16   8   LDA #$A4B1        ; Directory at $05:A4B1.
04:ABC7  16   8   STA $31           ; Retain this near pointer for calls to $B740.
```

### 04:ABED

End of arrival setup.

```asm
; Source    M   X   Instruction       Interpretation
04:ABED   8   8   JMP $B740         ; Enter the transform after selecting the initial record.
```

### 04:B0FF

Magna Centipede teleport.

```asm
; Source    M   X   Instruction       Interpretation
04:B0FF   8   8   JSR $B740         ; Call the same transform after choosing the tail-dependent record.
```

### 04:B778

Transform after the two scales were installed.

```asm
; Source    M   X   Instruction       Interpretation
04:B778   8   8   JSL $08CA5C       ; Submit the input before the transform.
04:B77C   8   8   LDA #$0B
04:B77E   8   8   LDX #$01
04:B780   8   8   LDY #$00
04:B782   8   8   JSL $7E2680       ; Run program $0B with X=1 and Y=0.
04:B786   8   8   LDA #$0B
04:B788   8   8   JSL $08E39B       ; Use movement record $0B for the output copy.
04:B78C   8   8   LDX #$20
04:B78E   8   8   JSL $08E303       ; Queue the group at byte offset $20.
04:B792   8   8   RTS
```

### 03:AAFB

Morph Moth cocoon initialization.

```asm
; Source    M   X   Instruction       Interpretation
03:AAFB   8   8   REP #$20
03:AAFD  16   8   LDA #$A4D9        ; Directory at $05:A4D9.
03:AB00  16   8   STA $31           ; Store the relative table base.
```

### 03:B36F

Morph Moth rotation path after the optional angle snapshot. The two incoming paths differ in M until SEP.

```asm
; Source    M   X   Instruction       Interpretation
03:B36F  16   8   SEP #$30          ; Normalize both widths.
03:B371   8   8   JSL $08CA5C       ; Submit the current pose every slice, including a repeated pose.
```

### 08:E6F9

Type 3 $35 role dispatch in x2-additional-checkpoints-07.

```asm
; Source    M   X   Instruction       Interpretation
08:E6F9   8   8   LDA $0B
08:E6FB   8   8   AND #$7F          ; Ignore bit 7 only.
08:E6FD   8   8   TAX
08:E6FE   8   8   JSR ($E702,X)     ; Offset two selects the runner role.
08:E701   8   8   RTL
```

### 08:F2BC

Overdrive runner local phase table.

```asm
; Source    M   X   Instruction       Interpretation
08:F2BC   8   8   LDX $01
08:F2BE   8   8   JMP ($F2C1,X)     ; Dispatch the current lifetime byte offset.
```

### 08:F302

Runner setup within $08:F2C9.

```asm
; Source    M   X   Instruction       Interpretation
08:F302  16   8   LDA #$A548        ; Directory at $05:A548.
08:F305  16   8   STA $31           ; Retain the base for the runner updates.
08:F307  16   8   LDA #$2A00
08:F30A  16   8   STA $33           ; Initial scale $2A00.
08:F30C  16   8   SEP #$20
08:F30E   8   8   LDA #$4A
08:F310   8   8   STA $16           ; Choose group $4A.
08:F312   8   8   STZ $3E
08:F314   8   8   LDA #$00
08:F316   8   8   JSL $08C690       ; Load the initial record with its pose flag.
```

### 08:F360

Runner phase two.

```asm
; Source    M   X   Instruction       Interpretation
08:F360   8   8   JSR $F3EB         ; Submit a slice before decrementing +$37.
```

### 08:F3D4

Runner phase four.

```asm
; Source    M   X   Instruction       Interpretation
08:F3D4   8   8   JSR $F3EB         ; Submit a slice in the visible continuation.
```

### 08:F3EB

Runner projection.

```asm
; Source    M   X   Instruction       Interpretation
08:F3EB   8   8   JSL $08CA5C       ; Read the pose at the start of the slice.
```

### 2A:AF4F

Fixed record D=$0D98 in the $2A:AF38 sequence.

```asm
; Source    M   X   Instruction       Interpretation
2A:AF4F   8   8   JSR $B170         ; Call the projection after a local handler when $1EC1 was zero.
```

### 2A:AF66

Fixed-record setup.

```asm
; Source    M   X   Instruction       Interpretation
2A:AF66   8   8   REP #$20
2A:AF68  16   8   LDA #$A6D9        ; Directory at $05:A6D9.
2A:AF6B  16   8   STA $31           ; Publish a near pointer for this record.
```

### 2A:B170

Fixed-record projection.

```asm
; Source    M   X   Instruction       Interpretation
2A:B170   8   8   JSL $08CA5C       ; Submit the pose before configuring the three-part projection.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-48.md`
- `docs/parity/native-code/x2/x2-actor-5d.md`
- `docs/parity/native-code/x2/x2-actor-6c.md`
- `docs/parity/native-code/x2/x2-actor-02.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-morph-moth.md`
- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-pool-fa37-26.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/bosses/review/morph-moth/Art.md`
- `XSharp.Gameplay.X2/X2SpriteGraphicsControl.cs`
- `XSharp.Bosses.X2/OverdriveAtlas.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs`
- `XSharp.Bosses.X2/MorphMothAtlas.cs`
- `XSharp.Tests/X2MorphMothAtlasTests.cs`
- `tools/parity/test_x2_shared_queue.py`

## Open questions

- All seven reviewed directories give single terminal rows for the listed poses. Each destination word $E600 produces $6600. A synthetic list in mirrored WRAM exercises the initial zero guard, two successive commands and a zero length after the first row. No caller supplying that second zero was established. There is no local bound on pose, row count or relative word. The CPU tests intercept the bridge and do not transfer assets.
- X2SpriteGraphicsControl.Step models $08:C9B8 with a cache, a pending-bit gate, a source base and a destination page. At $08:CA5C none of those tests or additions occurs. Reusing Step unchanged could suppress uploads on successive transform slices. Verify two successive calls with the same pose and +$17 already cleared on the second.
- OverdriveAtlas.RunnerIndex uses supplied cuts for group $4A and approximates image three by scale. MorphMothAtlas.Cocoon has separate entries for 6 and 8, while those two native upload selectors use exactly the same relative word. A shared source alone does not require identical displayed poses, because the later transform can change. Compare source choice and transform timing separately from final pixels.
- The bridge corresponds to the $00:CCFB branch to $00:CDF1 copied to $7E:2689 and $7E:277F. Its $7F5E polling, $7F47 write and interrupt-control restore do not consume X. Timing of cartridge reads and drawing remains outside this CPU-side contract.
