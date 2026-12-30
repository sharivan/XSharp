# X3 — Stage Select preview, cursor changes, arrival test and three-part transfer

$03:822D (headerless file offset $01822D). The Stage Select input and exit loops call with D=$1E58 and DBR=$06. The helper forces byte registers, installs D=$0D98 and restores the caller D before RTL. A nonzero map movement flag at $1EC1 forces state two and bypasses all preview work. Otherwise each state returns to $03:843A, even when the selected row is special or a position update was skipped. Three completed visits collect consecutive 512-byte slices before scheduling six transfer records. The controller and the CPU-facing CX4 requests can be tested independently of the displayed result.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1EC1 | 1 | Map motion inhibits both state work and the common transfer. | `03:8234`, `03:823D` |
| Preview D=$0D98 | +$01 | 1 | Phase displacement 0, 2, 4 or 6. | `03:823F`, `03:8279`, `03:837B`, `03:83E8` |
| Preview D=$0D98 | +$1A | 4 | Horizontal and upward speed words obtained from device reads. | `03:8354`, `03:8359` |
| Preview D=$0D98 | +$27 | 4 | Word tolerances four and one, strict on each axis. | `03:83C5`, `03:83C9`, `03:841C`, `03:842B` |
| Preview D=$0D98 | +$31 | 2 | Relative descriptor directory base in bank five. | `03:8260`, `04:BD66` |
| Preview D=$0D98 | +$34 | 2 | Current and last accepted cursor displacements. Current is absolute $0DCC. | `00:C487`, `03:8275`, `03:829D`, `03:8391` |
| Preview D=$0D98 | +$36 | 4 | Target X and Y as words. X is 208 or 48, Y is 112. | `03:82DA`, `03:82F2`, `03:82F7` |
| Preview D=$0D98 | +$3A | 4 | Repeated parameter and decrement words. Ordinary reload sets $7FFF and $0740. | `03:8368`, `03:836D`, `03:83AD`, `03:83B7` |
| Preview D=$0D98 | +$3E | 1 | Wait counter, then six-visit movement delay, then hold countdown. | `03:828E`, `03:8377`, `03:8383`, `03:83E4`, `03:83F0` |
| Preview D=$0D98 | +$3F | 1 | Slice index advances on every admitted visit, including the setup visit. | `03:826D`, `03:8486`, `03:84A5`, `03:84AE` |
| Bank $06 | $9C04 | 90 | Ten rows of nine bytes. Source X and Y at +4 and +6, final tags 1, 2, $80, 3, 4, 5, 6, $FF, 7, 8. | `03:8297`, `03:82DE`, `03:82E4` |
| Bank $06 | $9C66 | 8 | Zero-based timing and palette indices after subtracting one from the tag. | `03:82A1` |
| Bank $06 | $9C96 | 3 | Per-slice parameter bytes $00, $10 and $20. | `03:8488` |
| Bank $06 | $B4D3 | 24 | Three source, destination and length-minus-one triples in eight-byte rows. | `04:D995`, `04:D999`, `04:D99C` |
| Low WRAM | $0500 + old $A4 | 48 | Six eight-byte transfer records after the third slice. Byte cursor wraps independently of the source word. | `04:D941`, `04:D965`, `04:D96B`, `04:D987` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C443` | `2D 82 03` | encoded | `03:822D` | `00:C442` | Input loop. |
| `00:C51D` | `2D 82 03` | encoded | `03:822D` | `00:C51C` | Exit loop. |
| `03:8245` | `3A 84` | `03` | `03:843A` | `03:8244` | Output after any state. |
| `03:82A8` | `67 B9 04` | encoded | `04:B967` | `03:82A7` | Timing loader. |
| `03:8316` | `A3 26 7E` | encoded | `7E:26A3` | `03:8315` | First device operation. |
| `03:834C` | `A3 26 7E` | encoded | `7E:26A3` | `03:834B` | Second device operation. |
| `03:8388` | `8E D7 02` | encoded | `02:D78E` | `03:8387` | Position integration. |
| `03:838C` | `36 D6 02` | encoded | `02:D636` | `03:838B` | Moving range request. |
| `03:83BC` | `4A B9 04` | encoded | `04:B94A` | `03:83BB` | Timing step. |
| `03:83CC` | `0F 84` | `03` | `03:840F` | `03:83CB` | Arrival predicate. |
| `03:840B` | `36 D6 02` | encoded | `02:D636` | `03:840A` | Holding range request. |
| `03:843B` | `4F BD 04` | encoded | `04:BD4F` | `03:843A` | Descriptor loader. |
| `04:BDB3` | `A9 26 7E` | encoded | `7E:26A9` | `04:BDB2` | Terminal descriptor request. |
| `03:8495` | `A0 26 7E` | encoded | `7E:26A0` | `03:8494` | Command three. |
| `03:849B` | `8B D9 04` | encoded | `04:D98B` | `03:849A` | Slice copy. |
| `03:84AA` | `F3 D8 04` | encoded | `04:D8F3` | `03:84A9` | Batch scheduling. |
| `03:8249` | `51 82` | `03` | `03:8251` | `03:8241` | Initialize. |
| `03:824B` | `7C 82` | `03` | `03:827C` | `03:8241` | Wait and reload. |
| `03:824D` | `7E 83` | `03` | `03:837E` | `03:8241` | Travel. |
| `03:824F` | `EB 83` | `03` | `03:83EB` | `03:8241` | Hold. |
| `03:825E` | `EA F6` | `05` | `05:F6EA` | `03:825D` | Immediate directory base. The later PEA selects bank five. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9C66` | `031C66` | `03:82A1` | 8 | 1 | 1 | 8 | DBR=$06. Only tags 1..8 reach this byte table. Both $80 and $FF return before indexing. |
| `0C:B1C0` | `0631C0` | `03:82C3` | 128 | 2 | 2 | 256 | Long indexed word read. Eight selectors × sixteen words. For selector k, X runs from 32k+30 down to 32k. Each word reaches low WRAM in low-byte then high-byte order before the increment of $00A1. This is a staging observation only. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:822D

Install the preview direct page and test map motion.

```asm
; Source    M   X   Instruction       Interpretation
03:822D   8   8   SEP #$30          ; Force M8/X8 without saving incoming P.
03:822F   8   8   PHD               ; Preserve the Stage Select D.
03:8230   8   8   PEA $0D98
03:8233   8   8   PLD               ; Install $0D98.
03:8234   8   8   LDA $1EC1         ; The map helper ran immediately before this call.
03:8237   8   8   BEQ $03:823F
03:8239   8   8   LDA #$02
03:823B   8   8   STA $01           ; While moving force phase two, leaving the countdown and slice unchanged.
03:823D   8   8   BRA $03:8247      ; Skip both dispatch and output.
```

### 03:823F

Admitted visit and common return.

```asm
; Source    M   X   Instruction       Interpretation
03:823F   8   8   LDX $01           ; Phase is already an even byte displacement.
03:8241   8   8   JSR ($8249,X)     ; JSR through the program-bank table.
03:8244   8   8   JSR $843A         ; Every state returns here. No new range check gates this output.
03:8247   8   8   PLD               ; Restore D. N and Z follow the restored 16-bit value. For $1E58 both clear.
03:8248   8   8   RTL               ; Return M8/X8. Do not treat A, X, Y, C or V as preserved across an admitted visit.
```

### 00:C43E

Input phase in x3-stage-route.

```asm
; Source    M   X   Instruction       Interpretation
00:C43E   8   8   JSL $03815A       ; Map update first.
00:C442   8   8   JSL $03822D       ; Use the cursor copied on an earlier visit.
00:C446   8   8   JSL $0384B1       ; A separate object follows the preview.
00:C44A   8   8   JSL $038000
00:C44E   8   8   BNE $00:C48E      ; The branch consumes the later $03:8000 result.
```

### 00:C483

Cursor publication.

```asm
; Source    M   X   Instruction       Interpretation
00:C483   8   8   LDA $29           ; Read the selected nine-byte record displacement.
00:C485   8   8   STA $2A
00:C487   8   8   STA $0DCC         ; Store at preview +$34 after the earlier call.
00:C48A   8   8   STA $0E0E         ; A second object gets the same byte.
00:C48D   8   8   RTS
```

### 00:C518

Exit phase.

```asm
; Source    M   X   Instruction       Interpretation
00:C518   8   8   JSL $03815A
00:C51C   8   8   JSL $03822D       ; Continue the preview before exit substeps.
00:C520   8   8   LDX $02           ; Read the selector’s own state via restored D.
00:C522   8   8   JMP ($C525,X)
```

### 03:8251

Phase zero, initialize.

```asm
; Source    M   X   Instruction       Interpretation
03:8251   8   8   STZ $18
03:8253   8   8   LDA #$3B
03:8255   8   8   STA $11           ; Default attributes $3B.
03:8257   8   8   STZ $12
03:8259   8   8   STZ $3E
03:825B   8   8   REP #$20
03:825D  16   8   LDA #$F6EA
03:8260  16   8   STA $31           ; Relative descriptor directory at $05:F6EA.
03:8262  16   8   LDA #$7FFF
03:8265  16   8   STA $3A           ; Initial parameter $7FFF.
03:8267  16   8   SEP #$20
03:8269   8   8   LDA #$57
03:826B   8   8   STA $16           ; Timing group $57.
03:826D   8   8   STZ $3F           ; First slice zero.
03:826F   8   8   LDA #$02
03:8271   8   8   STA $3E           ; Start the wait at two.
03:8273   8   8   LDA $34
03:8275   8   8   STA $35           ; Remember the current cursor.
03:8277   8   8   LDA #$02
03:8279   8   8   STA $01           ; Next visit uses phase two.
03:827B   8   8   RTS
```

### 03:827C

Phase two, wait or reload.

```asm
; Source    M   X   Instruction       Interpretation
03:827C   8   8   LDA $1E83
03:827F   8   8   BEQ $03:8281      ; Branch displacement zero. Either result reaches the next instruction.
03:8281   8   8   LDA $34
03:8283   8   8   CMP $35
03:8285   8   8   BNE $03:8291      ; A changed offset bypasses the wait.
03:8287   8   8   LDA $3E
03:8289   8   8   CMP #$10
03:828B   8   8   BCS $03:8291      ; With an unchanged offset, reload only if the old count is at least 16.
03:828D   8   8   INC A
03:828E   8   8   STA $3E           ; Reaching 16 by increment is still a wait visit.
03:8290   8   8   RTS
```

### 03:8291

Reload gate.

```asm
; Source    M   X   Instruction       Interpretation
03:8291   8   8   SEP #$30
03:8293   8   8   STZ $3E           ; Clear the wait before checking the row.
03:8295   8   8   LDX $34
03:8297   8   8   LDA $9C0C,X       ; Ninth byte of the nine-byte record at $06:9C04 + offset.
03:829A   8   8   BPL $03:829D
03:829C   8   8   RTS               ; Tags $80 and $FF leave without replacing +$35. The common output still runs.
```

### 03:829D

Ordinary row, select timing and stage a palette row.

```asm
; Source    M   X   Instruction       Interpretation
03:829D   8   8   STX $35           ; Remember the new cursor.
03:829F   8   8   DEC A
03:82A0   8   8   TAX
03:82A1   8   8   LDA $9C66,X       ; The eight entries at $06:9C66 are zero through seven. Index by stage tag minus one.
03:82A4   8   8   STA $0000
03:82A7   8   8   JSL $04B967       ; Group $57 uses $3F:DB0F. All eight initial selector values equal the mapped index after masking bit seven.
03:82AB   8   8   LDA $0000
03:82AE   8   8   REP #$30
03:82B0  16  16   LDA $0000
03:82B3  16  16   AND #$00FF        ; Use only the low mapped byte.
03:82B6  16  16   ASL A
03:82B7  16  16   ASL A
03:82B8  16  16   ASL A
03:82B9  16  16   ASL A
03:82BA  16  16   ASL A
03:82BB  16  16   CLC
03:82BC  16  16   ADC #$001E        ; Start at mapped index × 32 + 30.
03:82BF  16  16   TAX
03:82C0  16  16   LDY #$001E
03:82C3  16  16   LDA $0CB1C0,X     ; Read a little-endian word from the selected 32-byte row in bank $0C. DBR remains $06 for the destination.
03:82C7  16  16   STA $04A0,Y       ; Copy sixteen words backwards to $04A0..04BF.
03:82CA  16  16   DEX
03:82CB  16  16   DEX
03:82CC  16  16   DEY
03:82CD  16  16   DEY
03:82CE  16  16   BPL $03:82C3
03:82D0  16  16   SEP #$30
03:82D2   8   8   INC $00A1         ; Signal a palette update.
03:82D5   8   8   REP #$20
03:82D7  16   8   LDA #$0030
03:82DA  16   8   STA $36           ; Default target X is 48.
03:82DC  16   8   LDX $34
03:82DE  16   8   LDA $9C0A,X       ; Read the fourth word as source Y.
03:82E1  16   8   STA $0002
03:82E4  16   8   LDA $9C08,X       ; Read the third word as source X.
03:82E7  16   8   STA $0000
03:82EA  16   8   CMP #$0080
03:82ED  16   8   BCS $03:82F4      ; Unsigned X at least 128 keeps the left destination.
03:82EF  16   8   LDA #$00D0
03:82F2  16   8   STA $36           ; A source left of 128 uses target X=208.
```

### 03:82F4

Construct two device requests and install their returned speeds.

```asm
; Source    M   X   Instruction       Interpretation
03:82F4  16   8   LDA #$0070
03:82F7  16   8   STA $38           ; Target Y is 112.
03:82F9  16   8   SEC
03:82FA  16   8   SBC $0002
03:82FD  16   8   STA $7F83         ; Target Y minus source Y.
03:8300  16   8   LDA $36
03:8302  16   8   SEC
03:8303  16   8   SBC $0000
03:8306  16   8   STA $7F80         ; Target X minus source X.
03:8309  16   8   SEP #$20
03:830B   8   8   STZ $7F82
03:830E   8   8   STZ $7F85
03:8311   8   8   LDA #$02
03:8313   8   8   LDY #$15
03:8315   8   8   JSL $7E26A3       ; A=2, Y=$15. The device response is external.
03:8319   8   8   REP #$20
03:831B  16   8   LDA $7F80         ; Read the returned word.
03:831E  16   8   ASL A
03:831F  16   8   STA $0004
03:8322  16   8   ASL A
03:8323  16   8   CLC
03:8324  16   8   ADC $0004
03:8327  16   8   STA $7F86         ; Write six times that word modulo 65536.
03:832A  16   8   LDA $36
03:832C  16   8   SEC
03:832D  16   8   SBC $0000
03:8330  16   8   STA $7F80         ; Repeat the same X difference.
03:8333  16   8   LDA $0002
03:8336  16   8   SEC
03:8337  16   8   SBC $38
03:8339  16   8   STA $7F83         ; Reverse the Y subtraction for the second request.
03:833C  16   8   SEP #$20
03:833E   8   8   STZ $7F82
03:8341   8   8   STZ $7F85
03:8344   8   8   STZ $7F88
03:8347   8   8   LDA #$02
03:8349   8   8   LDY #$0D
03:834B   8   8   JSL $7E26A3       ; A=2, Y=$0D.
03:834F   8   8   REP #$20
03:8351  16   8   LDA $7F89
03:8354  16   8   STA $1A           ; Use the response at $7F89 as the horizontal velocity.
03:8356  16   8   LDA $7F8C
03:8359  16   8   STA $1C           ; Use the response at $7F8C as the upward velocity.
03:835B  16   8   LDA $0000
03:835E  16   8   STA $05           ; Initialize both integer positions from the selected row.
03:8360  16   8   LDA $0002
03:8363  16   8   STA $08
03:8365  16   8   LDA #$0740
03:8368  16   8   STA $3C           ; Parameter decrement $0740.
03:836A  16   8   LDA #$7FFF
03:836D  16   8   STA $3A           ; Restart at $7FFF.
03:836F  16   8   SEP #$20
03:8371   8   8   LDA $34
03:8373   8   8   STA $35
03:8375   8   8   LDA #$06
03:8377   8   8   STA $3E           ; Wait six visits before the first integration.
03:8379   8   8   LDA #$04
03:837B   8   8   STA $01           ; Select phase four.
03:837D   8   8   RTS
```

### 03:837E

Phase four, movement delay.

```asm
; Source    M   X   Instruction       Interpretation
03:837E   8   8   LDA $3E
03:8380   8   8   BEQ $03:8387      ; Only zero on entry permits integration.
03:8382   8   8   DEC A
03:8383   8   8   STA $3E
03:8385   8   8   BRA $03:838F      ; Even the decrement to zero skips movement but reaches the cursor and arrival checks.
```

### 03:8387

Integrate before checking whether the cursor changed.

```asm
; Source    M   X   Instruction       Interpretation
03:8387   8   8   JSL $02D78E       ; Use the two signed speeds.
03:838B   8   8   JSL $02D636       ; Attempt a range submission before the change test.
03:838F   8   8   LDA $34
03:8391   8   8   CMP $35
03:8393   8   8   BEQ $03:83A4      ; An unchanged offset proceeds to scale and arrival tests.
03:8395   8   8   LDA #$02
03:8397   8   8   STA $3A
03:8399   8   8   LDA #$10
03:839B   8   8   STA $3B
03:839D   8   8   STZ $3F           ; On change set the parameter to $1002 and slice zero.
03:839F   8   8   LDA #$02
03:83A1   8   8   STA $01           ; Return to phase two. The common output uses the reset slice immediately.
03:83A3   8   8   RTS
```

### 03:83A4

Parameter step and proximity test.

```asm
; Source    M   X   Instruction       Interpretation
03:83A4   8   8   LDA $3F
03:83A6   8   8   BNE $03:83B9      ; Only slice zero performs a subtraction.
03:83A8   8   8   REP #$20
03:83AA  16   8   LDA $3A
03:83AC  16   8   SEC
03:83AD  16   8   SBC $3C           ; Subtract the decrement modulo 65536.
03:83AF  16   8   CMP #$1002
03:83B2  16   8   BCS $03:83B7      ; Clamp unsigned results below $1002. The subtraction can wrap before comparison.
03:83B4  16   8   LDA #$1002
03:83B7  16   8   STA $3A
03:83B9  16   8   SEP #$20
03:83BB   8   8   JSL $04B94A       ; Advance timing even during the six-visit delay.
03:83BF   8   8   STZ $28
03:83C1   8   8   STZ $2A
03:83C3   8   8   LDA #$04
03:83C5   8   8   STA $27           ; X tolerance four.
03:83C7   8   8   LDA #$01
03:83C9   8   8   STA $29           ; Y tolerance one.
03:83CB   8   8   JSR $840F         ; Test integer differences, ignoring position fractions.
03:83CE   8   8   BEQ $03:83D1
03:83D0   8   8   RTS               ; Z clear means still outside.
```

### 03:840F

Absolute word differences and strict comparisons.

```asm
; Source    M   X   Instruction       Interpretation
03:840F   8   8   REP #$20
03:8411  16   8   LDA $05
03:8413  16   8   SEC
03:8414  16   8   SBC $36
03:8416  16   8   BPL $03:841C
03:8418  16   8   EOR #$FFFF
03:841B  16   8   INC A             ; Negate a difference whose high bit is set.
03:841C  16   8   CMP $27
03:841E  16   8   BCS $03:842F      ; Reject horizontal magnitude four or more.
03:8420  16   8   LDA $08
03:8422  16   8   SEC
03:8423  16   8   SBC $38
03:8425  16   8   BPL $03:842B
03:8427  16   8   EOR #$FFFF
03:842A  16   8   INC A
03:842B  16   8   CMP $29
03:842D  16   8   BCC $03:8434      ; Accept vertical magnitude below one, which requires equal integer Y.
03:842F  16   8   SEP #$20
03:8431   8   8   REP #$02          ; Explicitly clear Z on failure.
03:8433   8   8   RTS
```

### 03:8434

Arrival success.

```asm
; Source    M   X   Instruction       Interpretation
03:8434  16   8   SEP #$22          ; Explicitly set M and Z.
03:8436   8   8   RTS
```

### 03:83D1

Arrival snap.

```asm
; Source    M   X   Instruction       Interpretation
03:83D1   8   8   REP #$20
03:83D3  16   8   LDA $36
03:83D5  16   8   STA $05           ; Replace integer X and Y with the target words. Keep fractions +04/+07. A second cursor 4, 8 or 9 after 1 or 6 then arrives one visit earlier in the 56 ordered probes.
03:83D7  16   8   LDA $38
03:83D9  16   8   STA $08
03:83DB  16   8   LDA #$1002
03:83DE  16   8   STA $3A           ; Set $1002.
03:83E0  16   8   SEP #$20
03:83E2   8   8   LDA #$06
03:83E4   8   8   STA $3E           ; Load six before the hold.
03:83E6   8   8   LDA #$06
03:83E8   8   8   STA $01           ; Enter phase six.
03:83EA   8   8   RTS
```

### 03:83EB

Phase six, hold.

```asm
; Source    M   X   Instruction       Interpretation
03:83EB   8   8   LDA $3E
03:83ED   8   8   BEQ $03:83F2
03:83EF   8   8   DEC A             ; Decrement only if nonzero.
03:83F0   8   8   STA $3E
03:83F2   8   8   LDA $34
03:83F4   8   8   CMP $35
03:83F6   8   8   BEQ $03:840A      ; An unchanged cursor goes directly to the range request.
03:83F8   8   8   LDA $34
03:83FA   8   8   BMI $03:840E      ; Test the sign of the offset itself, not the tag in the record.
03:83FC   8   8   LDA #$02
03:83FE   8   8   STA $3A
03:8400   8   8   LDA #$10
03:8402   8   8   STA $3B
03:8404   8   8   STZ $3F           ; A changed nonnegative offset resets the slice.
03:8406   8   8   LDA #$02
03:8408   8   8   STA $01           ; Select phase two.
03:840A   8   8   JSL $02D636       ; Attempt submission even after that phase change.
03:840E   8   8   RTS
```

### 03:843A

Common CX4 argument setup and slice advance.

```asm
; Source    M   X   Instruction       Interpretation
03:843A   8   8   JSL $04BD4F       ; Resolve the masked selector and return with DBR=$06.
03:843E   8   8   REP #$20
03:8440  16   8   STZ $7F81         ; Clear the upper bytes of the first five three-byte fields.
03:8443  16   8   STZ $7F84
03:8446  16   8   STZ $7F87
03:8449  16   8   STZ $7F8A
03:844C  16   8   STZ $7F8D
03:844F  16   8   SEP #$20
03:8451   8   8   STZ $7F91
03:8454   8   8   STZ $7F94
03:8457   8   8   STZ $7F97
03:845A   8   8   STZ $7F80         ; The five low bytes are 0, 32, 24, 64, 48.
03:845D   8   8   LDA #$20
03:845F   8   8   STA $7F83
03:8462   8   8   LDA #$18
03:8464   8   8   STA $7F86
03:8467   8   8   LDA #$40
03:8469   8   8   STA $7F89
03:846C   8   8   LDA #$30
03:846E   8   8   STA $7F8C
03:8471   8   8   LDA $3A
03:8473   8   8   STA $7F8F         ; Write the same parameter word to $7F8F and $7F92 with high extension bytes cleared.
03:8476   8   8   STA $7F92
03:8479   8   8   LDA $3B
03:847B   8   8   STA $7F90
03:847E   8   8   STA $7F93
03:8481   8   8   LDA #$10
03:8483   8   8   STA $7F96         ; Byte $10 accompanies the slice selector.
03:8486   8   8   LDX $3F
03:8488   8   8   LDA $9C96,X       ; $06:9C96 contains $00, $10, $20.
03:848B   8   8   STA $7F95
03:848E   8   8   LDA #$03
03:8490   8   8   LDX #$01
03:8492   8   8   LDY #$00
03:8494   8   8   JSL $7E26A0       ; Request command three with X=1 and Y=0.
03:8498   8   8   LDA $3F
03:849A   8   8   JSL $04D98B       ; Copy the selected slice before incrementing the index.
03:849E   8   8   LDA $3F
03:84A0   8   8   INC A
03:84A1   8   8   CMP #$03
03:84A3   8   8   BNE $03:84AE      ; Only the result three resets the index.
03:84A5   8   8   STZ $3F
03:84A7   8   8   LDX #$00
03:84A9   8   8   JSL $04D8F3       ; Schedule six transfer records after the third slice.
03:84AD   8   8   RTS
```

### 03:84AE

Intermediate slice.

```asm
; Source    M   X   Instruction       Interpretation
03:84AE   8   8   STA $3F           ; Retain the incremented index.
03:84B0   8   8   RTS
```

### 04:BD4F

Descriptor traversal for the phase-zero table.

```asm
; Source    M   X   Instruction       Interpretation
04:BD4F   8   8   PHP
04:BD50   8   8   SEP #$30
04:BD52   8   8   LDA $17
04:BD54   8   8   AND #$7F
04:BD56   8   8   STA $17           ; Clear the selector high bit in the slot.
04:BD58   8   8   PEA $0605         ; Stack two data banks. PLB selects five for this lookup and six on exit.
04:BD5B   8   8   PLB
04:BD5C   8   8   REP #$30
04:BD5E  16  16   LDA $17
04:BD60  16  16   AND #$00FF
04:BD63  16  16   ASL A
04:BD64  16  16   TAY
04:BD65  16  16   CLC
04:BD66  16  16   LDA ($31),Y       ; Read a relative word from $05:F6EA + 2 × selector.
04:BD68  16  16   ADC $31           ; The eight relative offsets are $10 + 6i.
04:BD6A  16  16   TAX
04:BD6B  16  16   SEP #$20
04:BD6D   8  16   LDA $0000,X
04:BD70   8  16   BEQ $04:BDB6      ; Zero first byte ends an empty list.
04:BD72   8  16   SEP #$20
04:BD74   8  16   LDA $0003,X
04:BD77   8  16   STA $7F42
04:BD7A   8  16   LDA $0000,X
04:BD7D   8  16   REP #$21
04:BD7F  16  16   AND #$00FF
04:BD82  16  16   ASL A
04:BD83  16  16   ASL A
04:BD84  16  16   ASL A
04:BD85  16  16   ASL A
04:BD86  16  16   STA $7F43         ; Length is the first byte times sixteen.
04:BD89  16  16   LDA $0001,X
04:BD8C  16  16   STA $7F40
04:BD8F  16  16   LDA $0004,X
04:BD92  16  16   BMI $04:BDA8      ; The terminal bit is set in each of the eight initial records here.
04:BD94  16  16   STA $7F45
04:BD97  16  16   SEP #$20
04:BD99   8  16   LDA #$00
04:BD9B   8  16   JSL $7E26A9
04:BD9F   8  16   REP #$21
04:BDA1  16  16   TXA
04:BDA2  16  16   ADC #$0006        ; A nonterminal record would advance six bytes.
04:BDA5  16  16   TAX
04:BDA6  16  16   BRA $04:BD72
```

### 04:BDA8

Terminal descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:BDA8  16  16   AND #$7FFF        ; Remove the terminal flag before writing the destination.
04:BDAB  16  16   STA $7F45
04:BDAE  16  16   SEP #$30
04:BDB0   8   8   LDA #$00
04:BDB2   8   8   JSL $7E26A9       ; Issue the final request.
04:BDB6   8   8   PLB               ; Select data bank six from the stacked pair.
04:BDB7   8   8   PLP               ; Restore the saved status.
```

### 04:BDB8

Return to common output.

```asm
; Source    M   X   Instruction       Interpretation
04:BDB8   8   8   RTL               ; Return with byte registers on this route.
```

### 04:D98B

Copy a single result slice.

```asm
; Source    M   X   Instruction       Interpretation
04:D98B   8   8   PHB
04:D98C   8   8   REP #$30
04:D98E  16  16   AND #$00FF
04:D991  16  16   ASL A
04:D992  16  16   ASL A
04:D993  16  16   ASL A
04:D994  16  16   TAX               ; Use an eight-byte descriptor stride.
04:D995  16  16   LDA $B4D3,X       ; Source bases $6000, $6200 and $6400 in bank zero.
04:D998  16  16   PHA
04:D999  16  16   LDY $B4D5,X       ; Destination bases $C040, $C240 and $C440 in bank $7F.
04:D99C  16  16   LDA $B4D7,X       ; Each length minus one is $01FF.
04:D99F  16  16   PLX
04:D9A0  16  16   MVN $00,$7F       ; Copy 512 bytes.
04:D9A3  16  16   SEP #$30
04:D9A5   8   8   PLB               ; Restore DBR after MVN.
04:D9A6   8   8   RTL
```

### 04:D8F3

Batch transfer with X=0.

```asm
; Source    M   X   Instruction       Interpretation
04:D8F3   8   8   LDA $B4D1,X
04:D8F6   8   8   STA $0006
04:D8F9   8   8   LDA $B4D2,X
04:D8FC   8   8   STA $0007
04:D8FF   8   8   LDY $00A4         ; Append at the current byte cursor.
04:D902   8   8   LDA #$00
04:D904   8   8   STA $0000
04:D907   8   8   LDA #$70
04:D909   8   8   STA $0001         ; First destination word address $7000.
04:D90C   8   8   LDA $B4CB,X
04:D90F   8   8   STA $0002         ; Six records.
04:D912   8   8   LDA $B4CC,X
04:D915   8   8   STA $0010
04:D918   8   8   LDA $B4CD,X
04:D91B   8   8   STA $0011
04:D91E   8   8   LDA $B4CE,X
04:D921   8   8   STA $0012         ; Initial source $7F:C040.
04:D924   8   8   LDA $B4CF,X
04:D927   8   8   STA $0004
04:D92A   8   8   LDA $B4D0,X
04:D92D   8   8   STA $0005         ; Length $0100 each.
04:D930   8   8   REP #$20
04:D932  16   8   LDA $0004
04:D935  16   8   LSR A
04:D936  16   8   LSR A
04:D937  16   8   LSR A
04:D938  16   8   LSR A
04:D939  16   8   LSR A
04:D93A  16   8   STA $0008         ; Length divided by 32 equals eight.
04:D93D  16   8   SEP #$20
04:D93F   8   8   LDA #$80
04:D941   8   8   STA $0500,Y       ; Each record starts with $80.
04:D944   8   8   LDA $0010
04:D947   8   8   STA $0505,Y
04:D94A   8   8   LDA $0011
04:D94D   8   8   STA $0506,Y
04:D950   8   8   LDA $0012
04:D953   8   8   STA $0507,Y
04:D956   8   8   LDA $1F38
04:D959   8   8   CLC
04:D95A   8   8   ADC $0008
04:D95D   8   8   STA $1F38         ; Account for eight units per record, 48 in total.
04:D960   8   8   REP #$20
04:D962  16   8   LDA $0000
04:D965  16   8   STA $0501,Y
04:D968  16   8   LDA $0004
04:D96B  16   8   STA $0503,Y
04:D96E  16   8   CLC
04:D96F  16   8   LDA $0010
04:D972  16   8   ADC $0006
04:D975  16   8   STA $0010         ; Increase source by $0100.
04:D978  16   8   SEP #$20
04:D97A   8   8   INC $0001         ; Advance destination by $0100 too.
04:D97D   8   8   TYA
04:D97E   8   8   CLC
04:D97F   8   8   ADC #$08
04:D981   8   8   TAY               ; Advance byte cursor by eight.
04:D982   8   8   DEC $0002
04:D985   8   8   BNE $04:D93F
04:D987   8   8   STY $00A4         ; Store the final cursor after all six records.
04:D98A   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-14.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/Stages/MenuLayout.cs`
- `docs/parity/native-cx4-preview/README.md`
- `tools/parity/test_x3_cx4_preview.py`
- `tools/parity/test_x3_cursor_sources.py`

## Open questions

- Regression. Hold $1EC1 nonzero across a partially collected batch. Then admit visits through the old-count 15 and 16 boundary and try all ten cursor rows. Use synthetic device responses to test the word arithmetic, delayed integration, strict (4,1) arrival threshold and six requests after three slices.
- The X3 table in NativeStageExitRules addresses weapon ownership. CampaignGameManager.OnNativePauseMenuExit loads a configured selection level. Neither establishes the preview’s two special tags, arrival rule or the interrupted three-visit transfer. Trace the actual device responses, the input-to-publication delay and the effect of changing rows mid-batch before assigning visual parity.
- The preview rejects both centre tags before copying. The second cursor at $03:813C rejects only $80. The copy and request order are verified in low WRAM. Actual CGRAM publication and rendered image remain separate checks.
