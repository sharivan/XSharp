# X2 — Type 0 $15 and the stage $05 falling column controller

X2 USA. Stage $05 native event 59 at $29:E75D is the single type 0 ID $15 placement, parameter 0 at (3960,400). The exported native event agrees. Its own coordinates do not determine child positions. The controller counts changes to the shared alarm, samples six distinct camera-relative columns every active update, and attempts to maintain six type 3 ID $41 children. An occupied or full column stops the whole pass. Pool exhaustion and horizontal rejection consume an attempt without advancing the sample index. The child stores the parent address and a snapshot of the alarm tier. The two indexed WRAM arrays separate accumulated column height from current occupancy. At tier 0..4 the child moves down 2..6 pixels per integration. Its initialization normally falls into the first movement submode, allowing two integrations on the first call. Contact can queue a map update that copies nonzero words from 512 pixels below each destination.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 0 $15 direct page | +$00 | 1 | Nonzero low byte admits the slot to the ordinary scan. | `80:CFA9` |
| Type 0 $15 direct page | +$01 | 1 | Mode offset 0 or 2, initialized once. | `03:E938`, `03:E944` |
| Type 0 $15 direct page | +$0A | 1 | Local selector $15. | `80:D001` |
| Type 0 $15 direct page | +$1F | 1 | Last sampled value of the shared alarm. | `03:E94A`, `03:E95E`, `03:E9B0` |
| Type 0 $15 direct page | +$26 | 1 | Count used for the attempt budget and the next candidate index. Child callbacks can free capacity while a column is still marked occupied. | `03:E946`, `03:E9B6`, `03:E9CD`, `03:EA3C`, `03:CDC6`, `03:CE5B`, `03:CED0` |
| Type 0 $15 direct page | +$27 | 6 | Six distinct numbers drawn from 0 through 15, with rejection of duplicates. | `03:E995`, `03:E99C`, `03:E9D3` |
| Type 0 $15 direct page | +$2F | 1 | Tier 0 through 4. Incremented on a change to any nonzero alarm value. | `03:E948`, `03:E962`, `03:E96A`, `03:EA37` |
| Type 3 $41 child | +$02 | 1 | Child submode displacement. | `03:CDA7`, `03:CDCE`, `03:CEC6` |
| Type 3 $41 child | +$05 | 2 | Centered X. The first and last accepted columns have X=$1050 and $14D0. | `03:E9F9`, `03:EA09`, `03:CF4F` |
| Type 3 $41 child | +$08 | 2 | Grid-aligned starting Y, updated by integration. | `03:EA06`, `03:CDAF` |
| Type 3 $41 child | +$0A | 1 | Type 3 selector $41. | `03:EA34`, `80:D221` |
| Type 3 $41 child | +$1C | 2 | Vertical velocity in 1/256 pixel units, chosen once. | `03:CD98` |
| Type 3 $41 child | +$33 | 2 | Parent direct-page address written before slot activation. | `03:E9C7`, `03:CDC4`, `03:CE59` |
| Type 3 $41 child | +$36 | 1 | Snapshot of the controller tier, read through the low index byte. | `03:EA39`, `03:CD91`, `03:CD94` |
| Low WRAM | $1F57 | 1 | Global alarm sample, also written by stage $05 spotlights. | `03:E959`, `03:E9AD` |
| Low WRAM | $09DD | 2 | Player integer X. The normal active range is $1018 through $14D7. | `03:E96E`, `03:E976` |
| Low WRAM | $1E5D | 2 | Integer camera X. | `03:E9E1` |
| Low WRAM | $1E60 | 2 | Integer camera Y. | `03:E9FC` |
| Low WRAM | $0000 | 1 | Accepted sample count, then remaining attempts. | `03:E985`, `03:E99E`, `03:E9B8`, `03:EA40` |
| WRAM bank $7F | $CD90 | 38 | Accumulated height per column. Index zero is cleared but excluded by the spawn range. | `03:E950`, `03:EA1F`, `03:CE70`, `03:CE7A` |
| WRAM bank $7F | $CDB6 | 38 | Occupancy per column. A nonzero value blocks another child even below the height cap. | `03:E950`, `03:EA19`, `03:EA2A`, `03:CF5F` |
| Data bank $06 | $E6EE | 38 | Height caps indexed by (child X minus $1030) divided by 32. The range is 0..10 and columns 29 and 34 have zero capacity. | `03:EA23`, `03:CE74` |
| Data bank $06 | $D53B | 10 | Five signed speed words at stride two, selected by tier 0..4. | `03:CD95` |
| Type 3 $41 child | +$0F | 1 | Bit 7 gates column accumulation and final release. | `03:CE53`, `03:CED8` |
| Type 3 $41 child | +$2B | 1 | Bit 2 after the terrain probe. It can cancel setup or advance movement to submode 2. | `03:CDBC`, `03:CE06` |
| Low WRAM | $0002 | 2 | Temporary child address in the parent. During the child map request this becomes Y scratch, advanced by $0200 on entry and only restored for nonzero source words. | `03:E9CA`, `03:E9DD`, `03:CF1B`, `03:CF36` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5C4` | `35 F6` | `80` | `80:F635` | `80:D005` | Type 0 selector $15 at $F59A + 2 times $15. |
| `80:F636` | `38 E9 03` | encoded | `03:E938` | `80:F635` | Full three-byte controller address. |
| `03:E93E` | `42 E9` | `03` | `03:E942` | `03:E93A` | Initialize the controller. |
| `03:E940` | `59 E9` | `03` | `03:E959` | `03:E93A` | Track the alarm and manage the active region. |
| `03:E981` | `5C DB 00` | encoded | `00:DB5C` | `03:E980` | Direct slot clear on the right-hand exit. |
| `03:E989` | `42 CB 08` | encoded | `08:CB42` | `03:E988` | RNG service, low four bits used. |
| `03:E9A9` | `B3 E9` | `03` | `03:E9B3` | `03:E9A8` | Attempt admissions after sampling. |
| `03:E9BF` | `E5 DA 00` | encoded | `00:DAE5` | `03:E9BE` | First slot with a zero header word among $0D18..$10D7 at stride $40. |
| `80:FC10` | `9F FD` | `80` | `80:FD9F` | `80:D225` | Type 3 selector $41. |
| `80:FDA0` | `6F CD 03` | encoded | `03:CD6F` | `80:FD9F` | Bank $03 child entry. |
| `03:CD75` | `79 CD` | `03` | `03:CD79` | `03:CD71` | Setup of type 3 child $41. |
| `03:CD77` | `CE CD` | `03` | `03:CDCE` | `03:CD71` | Update of type 3 child $41. |
| `03:CDD8` | `E0 CD` | `03` | `03:CDE0` | `03:CDD0` | Child submode 0. |
| `03:CDDA` | `53 CE` | `03` | `03:CE53` | `03:CDD0` | Child submode 2. |
| `03:CDDC` | `CC CE` | `03` | `03:CECC` | `03:CDD0` | Child submode 4. |
| `03:CDDE` | `D8 CE` | `03` | `03:CED8` | `03:CDD0` | Child submode 6. |
| `03:CD9B` | `31 D5` | `06` | `06:D531` | `03:CD9A` | Immediate collision address under the bank $06 data convention. |
| `03:CE93` | `10 CF` | `03` | `03:CF10` | `03:CE92` | First of four calls on the column commit path. |
| `03:CDF4` | `AF D9 00` | encoded | `00:D9AF` | `03:CDF3` | Signed velocity integration. |
| `03:CF23` | `28 CC 08` | encoded | `08:CC28` | `03:CF22` | Compute source map index in X. |
| `03:CF3A` | `28 CC 08` | encoded | `08:CC28` | `03:CF39` | Compute destination map index in X. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CFA1

Normal type 0 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20
80:CFA3  16   8   LDA #$1518
80:CFA6  16   8   TCD               ; D selects a $30-byte slot starting at $1518.
80:CFA7  16   8   SEP #$30          ; Set byte A and indexes.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip inactive slots.
80:CFAD   8   8   JSR $CFF1
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; Leave the normal dispatch path on a nonzero global.
80:CFB5   8   8   REP #$21
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030
80:CFBB  16   8   CMP #$1818
80:CFBE  16   8   BCC $80:CFA6      ; Sixteen slots end before $1818.
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 80:CFF1

Save integer coordinates and dispatch the local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Snapshot X.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Snapshot Y.
80:CFFB  16   8   SEP #$20
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Remove bit 7 from the flags.
80:D001   8   8   LDA $0A           ; Selector $15.
80:D003   8   8   ASL A
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; Offset $2A selects $80:F5C4.
```

### 80:F635

Bridge to the stage controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F635   8   8   JSL $03E938       ; D remains the type 0 record.
80:F639   8   8   RTS               ; Return to the slot scan.
```

### 03:E938

The even mode is already a byte offset.

```asm
; Source    M   X   Instruction       Interpretation
03:E938   8   8   LDX $01
03:E93A   8   8   JSR ($E93E,X)     ; Call one of two bank $03 handlers.
03:E93D   8   8   RTL               ; Return to the long-call bridge.
```

### 03:E942

Mode 0 clears counters and two adjacent 38-byte arrays.

```asm
; Source    M   X   Instruction       Interpretation
03:E942   8   8   LDA #$02
03:E944   8   8   STA $01           ; Set mode 2 for later updates.
03:E946   8   8   STZ $26           ; No live children.
03:E948   8   8   STZ $2F           ; Reset tier.
03:E94A   8   8   STZ $1F           ; Reset previous alarm.
03:E94C   8   8   LDX #$00
03:E94E   8   8   LDA #$00
03:E950   8   8   STA $7FCD90,X     ; Zero one byte in $7F:CD90..CDDB.
03:E954   8   8   INX
03:E955   8   8   CPX #$4C
03:E957   8   8   BNE $03:E950      ; After 76 writes fall through to mode 2 immediately.
```

### 03:E959

Mode 2 updates the tier and tests player X.

```asm
; Source    M   X   Instruction       Interpretation
03:E959   8   8   LDA $1F57
03:E95C   8   8   BEQ $03:E96C      ; Zero never increments the tier.
03:E95E   8   8   CMP $1F
03:E960   8   8   BEQ $03:E96C      ; Skip an unchanged nonzero alarm.
03:E962   8   8   INC $2F           ; Any changed nonzero value increments, even if the previous value was larger.
03:E964   8   8   LDA $2F
03:E966   8   8   CMP #$05
03:E968   8   8   BNE $03:E96C
03:E96A   8   8   DEC $2F           ; Undo the step from 4 to 5.
03:E96C   8   8   REP #$20
03:E96E  16   8   LDA $09DD
03:E971  16   8   CMP #$1018
03:E974  16   8   BMI $03:E9AB      ; Negative result of X minus $1018 skips sampling but records the alarm.
03:E976  16   8   LDA $09DD
03:E979  16   8   CMP #$14D8
03:E97C  16   8   SEP #$20
03:E97E   8   8   BMI $03:E985      ; For ordinary stage X below $14D8 run the sampler.
03:E980   8   8   JSL $00DB5C       ; At and beyond $14D8 clear this controller without waiting for its children.
03:E984   8   8   RTS
```

### 03:E985

Generate the next candidate from a random low nibble.

```asm
; Source    M   X   Instruction       Interpretation
03:E985   8   8   STZ $0000         ; Zero the accepted count once per sampling pass.
03:E988   8   8   JSL $08CB42       ; Each rejected duplicate costs a fresh draw.
03:E98C   8   8   AND #$0F
03:E98E   8   8   LDX #$00
03:E990   8   8   CPX $0000
03:E993   8   8   BPL $03:E99C      ; Reached the accepted count, so append this candidate.
03:E995   8   8   CMP $27,X
03:E997   8   8   BEQ $03:E988      ; Restart on equality with an earlier choice.
03:E999   8   8   INX
03:E99A   8   8   BRA $03:E990
```

### 03:E99C

Fill six unique entries before checking child capacity.

```asm
; Source    M   X   Instruction       Interpretation
03:E99C   8   8   STA $27,X         ; Store the new value at index 0..5.
03:E99E   8   8   INC $0000
03:E9A1   8   8   LDA $0000
03:E9A4   8   8   CMP #$06
03:E9A6   8   8   BNE $03:E988      ; Continue until six distinct choices have been accepted.
03:E9A8   8   8   JSR $E9B3         ; Even a full set of six children reaches this call.
```

### 03:E9AB

Preserve the alarm value for the next comparison.

```asm
; Source    M   X   Instruction       Interpretation
03:E9AB  16   8   SEP #$20
03:E9AD   8   8   LDA $1F57
03:E9B0   8   8   STA $1F           ; Sample again after any spawn work. A zero rearms later identical positive values.
03:E9B2   8   8   RTS
```

### 03:E9B3

Compute the per-pass attempt budget.

```asm
; Source    M   X   Instruction       Interpretation
03:E9B3   8   8   LDA #$06
03:E9B5   8   8   SEC
03:E9B6   8   8   SBC $26           ; Six minus the live child count.
03:E9B8   8   8   STA $0000
03:E9BB   8   8   BNE $03:E9BE      ; A zero budget returns immediately. There is no clamp on a corrupt live count.
03:E9BD   8   8   RTS
```

### 03:E9BE

Ask the type 3 allocator for a free slot.

```asm
; Source    M   X   Instruction       Interpretation
03:E9BE   8   8   JSL $00DAE5       ; Returns A8, X16, Z set on success. Later iterations also accept X16 here.
```

### 03:E9C2

Prepare an unclaimed child slot and derive a grid column.

```asm
; Source    M   X   Instruction       Interpretation
03:E9C2   8  16   BNE $03:EA3E      ; Exhaustion spends one attempt.
03:E9C4   8  16   REP #$20
03:E9C6  16  16   TDC
03:E9C7  16  16   STA $0033,X       ; Save parent D before validation. The slot is still inactive.
03:E9CA  16  16   STX $0002         ; Temporarily save the child address.
03:E9CD  16  16   LDA $26           ; Use the live count as the sample index.
03:E9CF  16  16   AND #$00FF
03:E9D2  16  16   TAX
03:E9D3  16  16   LDA $27,X         ; Read one of the six candidates.
03:E9D5  16  16   AND #$00FF
03:E9D8  16  16   ASL A
03:E9D9  16  16   ASL A
03:E9DA  16  16   ASL A
03:E9DB  16  16   ASL A
03:E9DC  16  16   ASL A             ; Multiply by 32.
03:E9DD  16  16   LDX $0002
03:E9E0  16  16   CLC
03:E9E1  16  16   ADC $1E5D         ; Add integer camera X.
03:E9E4  16  16   AND #$FFE0
03:E9E7  16  16   SEC
03:E9E8  16  16   SBC #$0080        ; Subtract 128 after aligning down to 32.
03:E9EB  16  16   CMP #$1040
03:E9EE  16  16   BMI $03:EA3E      ; Reject a column below $1040.
03:E9F0  16  16   CMP #$14C1
03:E9F3  16  16   BPL $03:EA3E      ; Reject at $14C1 or above. Both comparisons use sign flags.
```

### 03:E9F5

Set the centered spawn point and check the two per-column limits.

```asm
; Source    M   X   Instruction       Interpretation
03:E9F5  16  16   CLC
03:E9F6  16  16   ADC #$0010
03:E9F9  16  16   STA $0005,X       ; Child X is grid X plus 16.
03:E9FC  16  16   LDA $1E60
03:E9FF  16  16   SEC
03:EA00  16  16   SBC #$0040
03:EA03  16  16   AND #$FFE0
03:EA06  16  16   STA $0008,X       ; Y is camera Y minus 64, aligned down to 32.
03:EA09  16  16   LDA $0005,X
03:EA0C  16  16   SEC
03:EA0D  16  16   SBC #$1030        ; Subtract $1030 from centered X.
03:EA10  16  16   LSR A
03:EA11  16  16   LSR A
03:EA12  16  16   LSR A
03:EA13  16  16   LSR A
03:EA14  16  16   LSR A
03:EA15  16  16   TXY               ; Keep the child in Y while X indexes column 1..37.
03:EA16  16  16   TAX
03:EA17  16  16   SEP #$20
03:EA19   8  16   LDA $7FCDB6,X
03:EA1D   8  16   BNE $03:EA48      ; Occupied column terminates the pass immediately.
03:EA1F   8  16   LDA $7FCD90,X
03:EA23   8  16   CMP $E6EE,X       ; Compare the current column height to its bank $06 cap.
03:EA26   8  16   BPL $03:EA48      ; Reaching the cap also ends the pass.
```

### 03:EA28

Commit the spawn only after both tests pass.

```asm
; Source    M   X   Instruction       Interpretation
03:EA28   8  16   LDA #$01
03:EA2A   8  16   STA $7FCDB6,X     ; Reserve this column.
03:EA2E   8  16   TYX
03:EA2F   8  16   INC $0000,X       ; Claim the free header.
03:EA32   8  16   LDA #$41
03:EA34   8  16   STA $000A,X       ; Type 3 ID $41.
03:EA37   8  16   LDA $2F
03:EA39   8  16   STA $0036,X       ; Copy the current tier.
03:EA3C   8  16   INC $26           ; Only a successful spawn advances to the next candidate.
```

### 03:EA3E

Complete or retry the pass.

```asm
; Source    M   X   Instruction       Interpretation
03:EA3E   8  16   SEP #$20
03:EA40   8  16   DEC $0000         ; Spend an attempt after success, no slot or rejected X.
03:EA43   8  16   BEQ $03:EA48
03:EA45   8  16   JMP $E9BE         ; Without a success the same sample index is retried.
```

### 03:EA48

Return with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
03:EA48   8  16   SEP #$10          ; Also the direct exit for a blocked column.
03:EA4A   8   8   RTS
```

### 80:D221

Separate type 3 dispatch for the spawned object.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Selector $41 becomes offset $82 in the type 3 table.
```

### 80:FD9F

Type 3 child bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD9F   8   8   JSL $03CD6F       ; D now selects the spawned slot.
80:FDA3   8   8   RTS
```

### 03:CD6F

Child mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:CD6F   8   8   LDX $01
03:CD71   8   8   JSR ($CD75,X)     ; Select setup or update by byte offset.
03:CD74   8   8   RTL
```

### 03:CD79

Initialize the falling object from the parent tier.

```asm
; Source    M   X   Instruction       Interpretation
03:CD79   8   8   JSL $00DA22       ; The standard initializer installs mode 2.
03:CD7D   8   8   LDA #$0E
03:CD7F   8   8   STA $28
03:CD81   8   8   LDA #$06
03:CD83   8   8   STA $12
03:CD85   8   8   LDA #$01
03:CD87   8   8   STA $26
03:CD89   8   8   LDA #$02
03:CD8B   8   8   STA $27           ; Two HP.
03:CD8D   8   8   REP #$20
03:CD8F  16   8   STZ $1A           ; Zero horizontal speed.
03:CD91  16   8   LDA $36
03:CD93  16   8   ASL A
03:CD94  16   8   TAX               ; Byte X keeps only the doubled low byte at +$36.
03:CD95  16   8   LDA $D53B,X       ; Five bank $06 speed words from $FE00 through $FA00.
03:CD98  16   8   STA $1C           ; Subtracting negative velocity advances Y downward by 2 to 6 pixels per integration.
03:CD9A  16   8   LDA #$D531
03:CD9D  16   8   STA $20           ; Store the bank $06 collision record address.
03:CD9F  16   8   SEP #$20
03:CDA1   8   8   LDA #$00
03:CDA3   8   8   JSL $08C690
03:CDA7   8   8   STZ $02           ; Reset submode.
```

### 03:CDA9

First integration and immediate contact rejection.

```asm
; Source    M   X   Instruction       Interpretation
03:CDA9   8   8   JSL $00D9AF       ; Move once before the submode update.
03:CDAD   8   8   REP #$20
03:CDAF  16   8   LDA $08
03:CDB1  16   8   CMP #$0380
03:CDB4  16   8   SEP #$20
03:CDB6   8   8   BMI $03:CDCE      ; Below Y=$0380 enter ordinary processing.
03:CDB8   8   8   JSL $08CD5E
03:CDBC   8   8   LDA $2B
03:CDBE   8   8   AND #$04
03:CDC0   8   8   BEQ $03:CDCE      ; Collision bit 2 clear also proceeds normally.
03:CDC2   8   8   REP #$10
03:CDC4   8  16   LDX $33           ; Load the parent pointer.
03:CDC6   8  16   DEC $0026,X       ; Decrement its live count before discarding this child.
03:CDC9   8  16   SEP #$10
03:CDCB   8   8   JMP $CF4D         ; Release the occupied column.
```

### 03:CDCE

Child update dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:CDCE   8   8   LDX $02
03:CDD0   8   8   JSR ($CDD8,X)     ; Four bank $03 words indexed by +$02.
03:CDD3   8   8   JSL $00D859       ; Run the common post-update call.
03:CDD7   8   8   RTS
```

### 03:CE53

Child submode 2 waits for bit 7 at +$0F.

```asm
; Source    M   X   Instruction       Interpretation
03:CE53   8   8   BIT $0F
03:CE55   8   8   BPL $03:CEC8      ; Return if clear.
03:CE57   8   8   REP #$10
03:CE59   8  16   LDX $33           ; Recover parent address.
03:CE5B   8  16   DEC $0026,X       ; Release one place in the parent count.
03:CE5E   8  16   SEP #$10
03:CE60   8   8   REP #$20
03:CE62  16   8   LDA $05
03:CE64  16   8   SEC
03:CE65  16   8   SBC #$1030        ; Compute the same column number from centered X.
03:CE68  16   8   LSR A
03:CE69  16   8   LSR A
03:CE6A  16   8   LSR A
03:CE6B  16   8   LSR A
03:CE6C  16   8   LSR A
03:CE6D  16   8   SEP #$20
03:CE6F   8   8   TAX
03:CE70   8   8   LDA $7FCD90,X
03:CE74   8   8   CMP $E6EE,X       ; Recheck the bank $06 height cap.
03:CE77   8   8   BPL $03:CEC9      ; At the cap jump to cleanup.
03:CE79   8   8   INC A
03:CE7A   8   8   STA $7FCD90,X     ; Otherwise increment the cumulative height.
```

### 03:CE7E

Request four map copies, reusing Y within each pair.

```asm
; Source    M   X   Instruction       Interpretation
03:CE7E   8   8   REP #$20
03:CE80  16   8   LDA $05
03:CE82  16   8   SEC
03:CE83  16   8   SBC #$0008
03:CE86  16   8   STA $0000
03:CE89  16   8   LDA $08
03:CE8B  16   8   SEC
03:CE8C  16   8   SBC #$0008
03:CE8F  16   8   STA $0002
03:CE92  16   8   JSR $CF10         ; First point is X-8, Y-8.
03:CE95  16   8   LDA $05
03:CE97  16   8   CLC
03:CE98  16   8   ADC #$0008
03:CE9B  16   8   STA $0000
03:CE9E  16   8   JSR $CF10         ; X+8 shares the prior Y scratch, which remains displaced if the previous source was zero.
03:CEA1  16   8   LDA $05
03:CEA3  16   8   SEC
03:CEA4  16   8   SBC #$0008
03:CEA7  16   8   STA $0000
03:CEAA  16   8   LDA $08
03:CEAC  16   8   CLC
03:CEAD  16   8   ADC #$0008
03:CEB0  16   8   STA $0002
03:CEB3  16   8   JSR $CF10         ; Third is X-8, Y+8.
03:CEB6  16   8   LDA $05
03:CEB8  16   8   CLC
03:CEB9  16   8   ADC #$0008
03:CEBC  16   8   STA $0000
03:CEBF  16   8   JSR $CF10         ; X+8 again shares the preceding Y scratch.
03:CEC2  16   8   SEP #$20
03:CEC4   8   8   LDA #$06
03:CEC6   8   8   STA $02           ; Select submode 6.
03:CEC8   8   8   RTS
```

### 03:CEC9

Height limit met.

```asm
; Source    M   X   Instruction       Interpretation
03:CEC9   8   8   JMP $CF4D         ; Clear occupancy without changing the map.
```

### 03:CF4D

Release one column and discard the child.

```asm
; Source    M   X   Instruction       Interpretation
03:CF4D   8   8   REP #$20
03:CF4F  16   8   LDA $05
03:CF51  16   8   SEC
03:CF52  16   8   SBC #$1030        ; Rebuild the column number.
03:CF55  16   8   LSR A
03:CF56  16   8   LSR A
03:CF57  16   8   LSR A
03:CF58  16   8   LSR A
03:CF59  16   8   LSR A
03:CF5A  16   8   TAX
03:CF5B  16   8   SEP #$20
03:CF5D   8   8   LDA #$00
03:CF5F   8   8   STA $7FCDB6,X     ; Zero occupancy only. Accumulated height persists.
03:CF63   8   8   JSL $00DB5C       ; Clear the child header.
03:CF67   8   8   RTS
```

### 03:CDE0

Submode 0 follows the parent's right boundary.

```asm
; Source    M   X   Instruction       Interpretation
03:CDE0   8   8   REP #$20
03:CDE2  16   8   LDA $09DD
03:CDE5  16   8   CMP #$14D8
03:CDE8  16   8   SEP #$20
03:CDEA   8   8   BMI $03:CDF3      ; Continue motion for ordinary X below $14D8.
03:CDEC   8   8   JSL $08E0F0
03:CDF0   8   8   JMP $CF4D         ; Exit straight to column release. No parent decrement on this path.
```

### 03:CDF3

Integrate and arbitrate terrain and contact responses.

```asm
; Source    M   X   Instruction       Interpretation
03:CDF3   8   8   JSL $00D9AF       ; Can run on the setup call after $03:CDA9.
03:CDF7   8   8   REP #$20
03:CDF9  16   8   LDA $08
03:CDFB  16   8   CMP #$0560
03:CDFE  16   8   SEP #$20
03:CE00   8   8   BMI $03:CE16      ; Skip the terrain check below Y=$0560.
03:CE02   8   8   JSL $08CD5E
03:CE06   8   8   LDA $2B
03:CE08   8   8   AND #$04
03:CE0A   8   8   BEQ $03:CE16
03:CE0C   8   8   LDA #$02
03:CE0E   8   8   STA $02           ; Queue submode 2 on collision bit 2.
03:CE10   8   8   LDA #$01
03:CE12   8   8   JSL $08C690
03:CE16   8   8   JSL $08D79A       ; A subsequent weapon response can override this decision.
03:CE1A   8   8   BEQ $03:CE22
03:CE1C   8   8   LDA $27
03:CE1E   8   8   AND #$7F
03:CE20   8   8   BEQ $03:CE28      ; Depleted low HP selects removal.
03:CE22   8   8   JSL $08D752
03:CE26   8   8   BEQ $03:CE32      ; A zero result keeps the direct overlap check.
03:CE28   8   8   JSL $08E0F0
03:CE2C   8   8   LDA #$04
03:CE2E   8   8   STA $02           ; Submode 4 supersedes any prior landing.
03:CE30   8   8   BRA $03:CE4E      ; Join the common advance call.
```

### 03:CE32

Additional check against the player slot.

```asm
; Source    M   X   Instruction       Interpretation
03:CE32   8   8   REP #$10
03:CE34   8  16   LDX #$09D8
03:CE37   8  16   JSL $08D865       ; Overlap call with X=$09D8.
03:CE3B   8  16   SEP #$10
03:CE3D   8   8   BCC $03:CE4E      ; Carry clear skips removal.
03:CE3F   8   8   LDA $09FF
03:CE42   8   8   AND #$7F
03:CE44   8   8   BEQ $03:CE4E      ; Also skip on zero low player HP.
03:CE46   8   8   JSL $08E0F0
03:CE4A   8   8   LDA #$04
03:CE4C   8   8   STA $02           ; Schedule submode 4.
03:CE4E   8   8   JSL $08C673       ; Advance the child.
03:CE52   8   8   RTS
```

### 03:CECC

Submode 4 cancels the child without incrementing height.

```asm
; Source    M   X   Instruction       Interpretation
03:CECC   8   8   REP #$10
03:CECE   8  16   LDX $33
03:CED0   8  16   DEC $0026,X       ; Return capacity to the parent.
03:CED3   8  16   SEP #$10
03:CED5   8   8   JSR $CF4D         ; This is a call. After it clears $0F, control falls through to the bit test.
```

### 03:CED8

Submode 6 tests bit 7 again.

```asm
; Source    M   X   Instruction       Interpretation
03:CED8   8   8   BIT $0F
03:CEDA   8   8   BPL $03:CF0B      ; When clear go to the advance call.
03:CEDC   8   8   REP #$20
03:CEDE  16   8   LDA $08
03:CEE0  16   8   CMP #$06B0
03:CEE3  16   8   BMI $03:CF06      ; Below $06B0 skip the optional lower pair.
03:CEE5  16   8   LDA $05
03:CEE7  16   8   SEC
03:CEE8  16   8   SBC #$0008
03:CEEB  16   8   STA $0000
03:CEEE  16   8   LDA $08
03:CEF0  16   8   CLC
03:CEF1  16   8   ADC #$0018
03:CEF4  16   8   STA $0002
03:CEF7  16   8   JSR $CF10         ; Try X-8, Y+24.
03:CEFA  16   8   LDA $05
03:CEFC  16   8   CLC
03:CEFD  16   8   ADC #$0008
03:CF00  16   8   STA $0000
03:CF03  16   8   JSR $CF10         ; Try X+8 with the shared Y scratch.
03:CF06  16   8   SEP #$20
03:CF08   8   8   JMP $CF4D         ; Release occupancy.
```

### 03:CF0B

Advance path for a clear flag.

```asm
; Source    M   X   Instruction       Interpretation
03:CF0B   8   8   JSL $08C673       ; Also reached after submode 4 calls release.
03:CF0F   8   8   RTS
```

### 03:CF10

Conditional foreground map copy.

```asm
; Source    M   X   Instruction       Interpretation
03:CF10  16   8   PHP
03:CF11  16   8   PHD
03:CF12  16   8   REP #$30
03:CF14  16  16   LDA $0002
03:CF17  16  16   CLC
03:CF18  16  16   ADC #$0200        ; Probe 512 pixels below the requested location.
03:CF1B  16  16   STA $0002
03:CF1E  16  16   LDA #$0000
03:CF21  16  16   TCD               ; Use zero direct page for the coordinate service.
03:CF22  16  16   JSL $08CC28
03:CF26  16  16   LDA $7E2800,X
03:CF2A  16  16   STA $0008
03:CF2D  16  16   BEQ $03:CF48      ; A zero source skips the copy and the restoration of $0002.
03:CF2F  16  16   LDA $0002
03:CF32  16  16   SEC
03:CF33  16  16   SBC #$0200
03:CF36  16  16   STA $0002         ; Restore destination Y on the nonzero path.
03:CF39  16  16   JSL $08CC28
03:CF3D  16  16   LDA $0008
03:CF40  16  16   STA $7E2800,X     ; Write the source word to the destination.
03:CF44  16  16   JSL $00B69A       ; Notify the map service.
03:CF48  16  16   SEP #$30
03:CF4A   8   8   PLD
03:CF4B   8   8   PLP               ; Restore caller widths.
```

### 03:CF4C

Return from a single map request.

```asm
; Source    M   X   Instruction       Interpretation
03:CF4C  16   8   RTS               ; Caller resumes with word A and byte indexes.
```

## Sources

- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `docs/parity/native-code/x2/x2-actor-blecker.md`
- `docs/parity/native-code/x2/x2-actor-blecker-spotlight.md`
- `docs/parity/native-code/x2/x2-actor-morgun.md`
- `docs/parity/native-code/x2/x2-event-03.md`
- `docs/parity/native-code/x2/x2-actor-bar-waying.md`

## Open questions

- The stage uses $1F57 for spotlight alarms. This code observes a global byte and cannot identify its writer. No live trace establishes the alarm sequence, RNG state, slot pressure or observed column profile.
- Static linkage only. Child decrements use the saved parent address without checking its identity at the reviewed sites. Overlap with a later occupant after controller retirement remains untested.
