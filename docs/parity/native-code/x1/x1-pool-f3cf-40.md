# X1 — Eight-direction burst during player action $3E

X1 USA has zero type-1 $40 stage placements. Player action $3E, substate $02, counts down five updates before jumping to the only immediate indexed producer found in the reviewed banks. It requests up to eight $20-byte records before the following health increment substate. Parameters descend from 7 through 0. A partial allocation therefore keeps the high-numbered directions and never retries missing ones. Each child loads one of eight signed 8.8 velocities, checks range before motion, moves even on the update that first detects an out-of-range position, then releases on the next full dispatch. No child link to the player is retained by this constructor.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM | +$1F17 | 1 | Zero selects the full update scan. A nonzero gate selects a sign-filtered pass. | `80:D293`, `80:D296`, `80:D298`, `80:D29D` |
| Type-1 record | +$00 | 1 | Activity byte. The producer increments a fresh slot to one. Only the regular scan dispatches a positive record. | `80:D363`, `80:D388`, `80:D38C`, `82:82D8`, `82:839A`, `81:A038` |
| Type-1 record | +$01 | 1 | State byte. Allocator tests this and activity as a single zero word. Offsets $00, $02 and $04 select setup, motion and disposal. | `82:82D8`, `82:839A`, `80:AB58`, `80:AB65`, `80:ABA2` |
| Type-1 record | +$0A | 1 | Pool-local selector, doubled for the $80:F3CF table. | `80:D36B`, `80:D392`, `81:A03D` |
| Type-1 record | +$0E | 1 | Status bit 7 is cleared before full updates. A positive active slot in the alternate scan only receives the range service if this bit was set. | `80:D369`, `80:D390`, `80:D39B`, `80:D39F`, `80:AB9C`, `82:80D6` |
| Type-1 record | +$04 | 3 | Horizontal 16.8 coordinate. Only the integer word is seeded. The signed first component is added through all three bytes. | `81:A048`, `82:820D`, `82:8211`, `82:821C`, `82:821E` |
| Type-1 record | +$07 | 3 | Vertical 16.8 coordinate. Only integer Y is seeded. The signed second component is subtracted. | `81:A04D`, `82:8223`, `82:8227`, `82:8237`, `82:823A` |
| Type-1 record | +$0B | 1 | Parameter from 7 down to 0. It indexes overlapping words by byte, with no bounds check in the child. | `81:A041`, `80:AB81`, `80:AB83` |
| Type-1 record | +$11 | 1 | Byte copied from $7F:839B at setup. | `80:AB6D`, `80:AB71` |
| Type-1 record | +$12 | 1 | Cleared to choose queue offset zero. | `80:AB73`, `82:80E1` |
| Type-1 record | +$16 | 1 | Sequence group $A8 used with selector $0E. | `80:AB77`, `80:AB79`, `80:AB7B` |
| Type-1 record | +$18 | 1 | Byte copied from $7F:829B at setup. | `80:AB67`, `80:AB6B` |
| Type-1 record | +$1A | 2 | Signed 8.8 X increment, four times the word at DB:$EEB7 + X. | `80:AB89`, `80:AB8E`, `82:820F`, `82:8217` |
| Type-1 record | +$1C | 2 | Signed 8.8 Y component, positive upward, four times DB:$EEB9 + X. | `80:AB90`, `80:AB95`, `82:8225`, `82:822E` |
| Parent | +$03 | 1 | Even substate. The producer runs once on transition from $02 into $04. | `81:8F4E`, `81:8F7E`, `81:8FA6`, `84:A034` |
| Parent | +$8B | 1 | Initial countdown of five. The parent reloads two before spawning, then every two updates until its counter reaches the threshold. | `81:8F78`, `81:8F82`, `81:8F8D`, `81:8F93` |
| Parent | +$27 | 1 | Counter incremented during substate $04, compared against $1F9A before setting its high bit. | `81:8F9B`, `81:8F9F`, `81:8FB0` |
| Parent | +$02 | 1 | Player action $3E selects the parent routine through a program-bank word. | `81:829C`, `81:829E`, `84:A031` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F44F` | `8B F5` | `80` | `80:F58B` | `80:D36F` | Type-1 directory word $F3CF + 2 times $40 in bank $80. |
| `80:F44F` | `8B F5` | `80` | `80:F58B` | `80:D396` | Alternate caller of this same directory word. |
| `80:AB5D` | `63 AB` | `80` | `80:AB63` | `80:AB5A` | State $00 initialization. |
| `80:AB5F` | `98 AB` | `80` | `80:AB98` | `80:AB5A` | State $02 active motion. |
| `80:AB61` | `AC AB` | `80` | `80:ABAC` | `80:AB5A` | State $04 deferred release. |
| `80:AB84` | `14 8D` | `86` | `86:8D14` | `80:AB83` | DB $86 byte-stride direction lookup. M16 reads two adjacent bytes. |
| `80:AB8A` | `B7 EE` | `86` | `86:EEB7` | `80:AB89` | Horizontal component base in DB $86, four bytes per pair. |
| `80:AB91` | `B9 EE` | `86` | `86:EEB9` | `80:AB90` | Vertical component at offset two of each pair. |
| `81:8F53` | `5B 8F` | `81` | `81:8F5B` | `81:8F50` | Parent substate $00 in bank $81. |
| `81:8F55` | `78 8F` | `81` | `81:8F78` | `81:8F50` | Parent substate $02 countdown. |
| `81:8F57` | `8D 8F` | `81` | `81:8F8D` | `81:8F50` | Parent substate $04 increments. |
| `81:8F59` | `B3 8F` | `81` | `81:8FB3` | `81:8F50` | Parent substate $06 exit. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Queue zero in bank $82. |
| `81:82DF` | `4E 8F` | `81` | `81:8F4E` | `81:829E` | Player action $3E in the bank $81 table at $82A1. |
| `81:819C` | `58 82` | `81` | `81:8258` | `81:8162` | Phase $02 enters the player update path before action dispatch. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Nonzero selects the alternate scan. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Call the normal type-1 scanner. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Only run the common range service when bit 7 is set. |
| `80:F58C` | `58 AB 80` | encoded | `80:AB58` | `80:F58B` | The same-bank long call still has a three-byte operand. |
| `80:AB7C` | `07 8F 84` | encoded | `84:8F07` | `80:AB7B` | Request sequence $0E. |
| `80:AB99` | `B4 80 82` | encoded | `82:80B4` | `80:AB98` | Update range status and enqueue when in range. |
| `80:ABA5` | `EA 8E 84` | encoded | `84:8EEA` | `80:ABA4` | Advance sequence even on the last motion visit. |
| `80:ABA9` | `0A 82 82` | encoded | `82:820A` | `80:ABA8` | Tail-call the movement routine in both branches. |
| `80:ABAD` | `98 83 82` | encoded | `82:8398` | `80:ABAC` | Tail-call slot clearing. |
| `81:8F6F` | `88 95` | `81` | `81:9588` | `81:8F6E` | Initialize the parent countdown. |
| `81:8F74` | `07 8F 84` | encoded | `84:8F07` | `81:8F73` | Select sequence $4E. |
| `81:8F85` | `8B A2 84` | encoded | `84:A28B` | `81:8F84` | Clear a distinct pool first. |
| `81:8F89` | `2D A0 81` | encoded | `81:A02D` | `81:8F88` | Long jump in bank $81 preserves the existing short return frame for the producer. |
| `81:8F98` | `CD 88 80` | encoded | `80:88CD` | `81:8F97` | Issue the periodic command. |
| `81:8FAB` | `07 8F 84` | encoded | `84:8F07` | `81:8FAA` | Resume the parent counter independently of burst allocation. |
| `81:A033` | `D3 82 82` | encoded | `82:82D3` | `81:A032` | Search the type-1 pool with Y preserved. |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Call the player pass in bank $81. |
| `81:8137` | `CD 9A 84` | encoded | `84:9ACD` | `81:8136` | Enter the first service with that base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Choose which scan runs during this controller pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the type-1 update gate.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary scan.
80:D298   8   8   JSR $D380         ; Nonzero selects the alternate scan.
```

### 80:D29B

Rejoin after the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29B   8   8   BRA $80:D2A0      ; Skip the ordinary call.
```

### 80:D29D

Run the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Call the normal type-1 scanner.
```

### 80:D35B

Walk type-1 records in increments of $20.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928.
80:D360  16   8   TCD               ; Set D to the current record.
80:D361  16   8   SEP #$30          ; Use byte A and indexes for each slot.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear status bit 7.
80:D36B   8   8   LDA $0A           ; Read the pool-local ID.
80:D36D   8   8   ASL A             ; Double for a word offset.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Read a word from $80:F3CF + X and call it in bank $80.
80:D372   8   8   REP #$21          ; Clear carry and widen A after each call.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance one record.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Continue while the next address is below $1D08.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternate scan gates updates on the sign of activity.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Select the current record as D.
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip inactive slots.
80:D38C   8   8   BPL $80:D39B      ; Positive activity bypasses the controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear status bit 7 before a full update.
80:D392   8   8   LDA $0A           ; Read ID.
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Call the same word table in bank $80.
80:D399   8   8   BRA $80:D3A3      ; Rejoin the increment.
```

### 80:D39B

Handle positive active records in the alternate scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E           ; Inspect previous status.
80:D39D   8   8   BPL $80:D3A3      ; Skip a clear sign bit.
80:D39F   8   8   JSL $8280B4       ; Only run the common range service when bit 7 is set.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by $20.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Continue to the exclusive end $1D08.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:801B

Establish the ordinary high-ROM data bank at startup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86 in byte mode.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Pull that value into DB.
```

### 80:F58B

Bridge for type-1 ID $40.

```asm
; Source    M   X   Instruction       Interpretation
80:F58B   8   8   JSL $80AB58       ; The same-bank long call still has a three-byte operand.
80:F58F   8   8   RTS               ; Return to the active pool scan.
```

### 80:AB58

Choose setup, motion or release.

```asm
; Source    M   X   Instruction       Interpretation
80:AB58   8   8   LDX $01           ; Read the even state offset.
80:AB5A   8   8   JMP ($AB5D,X)     ; Read a little-endian word in program bank $80 at $AB5D + X.
```

### 80:AB63

Initialize the sequence and scale a vector chosen by the parameter.

```asm
; Source    M   X   Instruction       Interpretation
80:AB63   8   8   LDA #$02
80:AB65   8   8   STA $01           ; Set state $02.
80:AB67   8   8   LDA $7F829B
80:AB6B   8   8   STA $18           ; Cache a byte from $7F:829B.
80:AB6D   8   8   LDA $7F839B
80:AB71   8   8   STA $11           ; Cache a second byte from $7F:839B.
80:AB73   8   8   STZ $12           ; Select queue zero.
80:AB75   8   8   LDA #$A8
80:AB77   8   8   STA $16           ; Set sequence group $A8.
80:AB79   8   8   LDA #$0E
80:AB7B   8   8   JSL $848F07       ; Request sequence $0E.
80:AB7F   8   8   REP #$20          ; Widen A only.
80:AB81  16   8   LDX $0B           ; Use the parameter as a byte offset.
80:AB83  16   8   LDA $8D14,X       ; Read a word at DB:$8D14 + X.
80:AB86  16   8   ASL A
80:AB87  16   8   ASL A
80:AB88  16   8   TAX               ; Use the low byte of four times that word as the second table offset.
80:AB89  16   8   LDA $EEB7,X       ; Fetch the first component.
80:AB8C  16   8   ASL A
80:AB8D  16   8   ASL A
80:AB8E  16   8   STA $1A           ; Store four times the first component, modulo 65536.
80:AB90  16   8   LDA $EEB9,X       ; Fetch the second component.
80:AB93  16   8   ASL A
80:AB94  16   8   ASL A
80:AB95  16   8   STA $1C           ; Store four times the second component.
80:AB97  16   8   RTL               ; Return with M16. The pool scanner resets the widths.
```

### 80:AB98

Test the current position before advancing.

```asm
; Source    M   X   Instruction       Interpretation
80:AB98   8   8   JSL $8280B4       ; Update range status and enqueue when in range.
80:AB9C   8   8   LDA $0E
80:AB9E   8   8   BNE $80:ABA4      ; Skip the transition when status is nonzero.
80:ABA0   8   8   LDA #$04
80:ABA2   8   8   STA $01           ; Defer removal by selecting state $04.
80:ABA4   8   8   JSL $848EEA       ; Advance sequence even on the last motion visit.
80:ABA8   8   8   JML $82820A       ; Tail-call the movement routine in both branches.
```

### 80:ABAC

Release on the next eligible dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:ABAC   8   8   JML $828398       ; Tail-call slot clearing.
```

### 81:829C

Select the player action by an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02           ; Read +$02.
81:829E   8   8   JMP ($82A1,X)     ; Use the bank $81 word table at $82A1.
```

### 81:8F4E

Select one of four parent substates.

```asm
; Source    M   X   Instruction       Interpretation
81:8F4E   8   8   LDX $03           ; Load parent +$03.
81:8F50   8   8   JMP ($8F53,X)     ; Read an even-offset word in program bank $81.
```

### 81:8F5B

Initialize the parent countdown.

```asm
; Source    M   X   Instruction       Interpretation
81:8F5B   8   8   LDA #$02
81:8F5D   8   8   STA $03           ; Select substate $02.
81:8F5F   8   8   STZ $30
81:8F61   8   8   REP #$20
81:8F63  16   8   LDA #$A597
81:8F66  16   8   STA $31
81:8F68  16   8   SEP #$20
81:8F6A   8   8   LDA #$05
81:8F6C   8   8   STA $8B           ; Store five.
81:8F6E   8   8   JSR $9588
81:8F71   8   8   LDA #$4E
81:8F73   8   8   JSL $848F07       ; Select sequence $4E.
81:8F77   8   8   RTS
```

### 81:8F78

Request the burst at the end of the countdown.

```asm
; Source    M   X   Instruction       Interpretation
81:8F78   8   8   DEC $8B
81:8F7A   8   8   BNE $81:8F8C      ; Return on a nonzero result.
81:8F7C   8   8   LDA #$04
81:8F7E   8   8   STA $03           ; Advance to substate $04 before allocation.
81:8F80   8   8   LDA #$02
81:8F82   8   8   STA $8B           ; Reload two.
81:8F84   8   8   JSL $84A28B       ; Clear a distinct pool first.
81:8F88   8   8   JML $81A02D       ; Long jump in bank $81 preserves the existing short return frame for the producer.
```

### 81:8F8C

Wait for countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
81:8F8C   8   8   RTS               ; Return without changing substate.
```

### 81:8F8D

Resume the parent counter independently of burst allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:8F8D   8   8   DEC $8B
81:8F8F   8   8   BNE $81:8FB2      ; Skip until the next expiry.
81:8F91   8   8   LDA #$02
81:8F93   8   8   STA $8B           ; Reload two.
81:8F95   8   8   LDA #$0C
81:8F97   8   8   JSL $8088CD       ; Issue the periodic command.
81:8F9B   8   8   INC $27           ; Increment the parent counter.
81:8F9D   8   8   LDA $27
81:8F9F   8   8   CMP $1F9A
81:8FA2   8   8   BCC $81:8FAE      ; Compare with capacity at $1F9A.
81:8FA4   8   8   LDA #$06
81:8FA6   8   8   STA $03           ; Switch to substate $06 when the threshold is met.
81:8FA8   8   8   LDA #$22
81:8FAA   8   8   JSL $848F07
81:8FAE   8   8   LDA #$80
81:8FB0   8   8   TSB $27           ; Set bit 7 on either increment path.
81:8FB2   8   8   RTS
```

### 81:8FB3

Final substate returns immediately.

```asm
; Source    M   X   Instruction       Interpretation
81:8FB3   8   8   RTS               ; No second burst here.
```

### 84:A28B

Clear eight other records, outside this allocation pool.

```asm
; Source    M   X   Instruction       Interpretation
84:A28B   8   8   REP #$30
84:A28D  16  16   LDX #$1428        ; Start at $1428.
84:A290  16  16   STZ $0000,X       ; Clear the header word.
84:A293  16  16   STZ $0002,X       ; Reset the next word.
84:A296  16  16   STZ $000E,X       ; Reset the status word.
84:A299  16  16   TXA
84:A29A  16  16   CLC
84:A29B  16  16   ADC #$0040        ; Advance $40.
84:A29E  16  16   TAX
84:A29F  16  16   CMP #$1628
84:A2A2  16  16   BCC $84:A290      ; Stop below $1628. This leaves the $1928 pool independent.
84:A2A4  16  16   SEP #$30
84:A2A6   8   8   RTL
```

### 82:80D9

Choose a queue by even offset.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Mark in range with $81.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7      ; Queue selector zero is nonnegative.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Read the first word in the bank $82 queue table.
```

### 82:810B

Enqueue a visible slot in queue zero.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; At count 32, skip insertion.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Append D to the word array at $0960.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Increment the count.
82:811F   8   8   RTL
```

### 81:A02D

Request up to eight records, with a descending parameter.

```asm
; Source    M   X   Instruction       Interpretation
81:A02D   8   8   REP #$10          ; Widen the index registers.
81:A02F   8  16   LDY #$0007        ; First parameter is 7.
81:A032   8  16   JSL $8282D3       ; Search the type-1 pool with Y preserved.
81:A036   8  16   BNE $81:A055      ; Stop on the first failure, leaving prior records live.
81:A038   8  16   INC $0000,X       ; Increment activity from zero to one.
81:A03B   8  16   LDA #$40
81:A03D   8  16   STA $000A,X       ; Set ID $40.
81:A040   8  16   TYA
81:A041   8  16   STA $000B,X       ; Copy the low byte of Y as parameter.
81:A044   8  16   REP #$20
81:A046  16  16   LDA $05
81:A048  16  16   STA $0005,X       ; Copy the parent integer X.
81:A04B  16  16   LDA $08
81:A04D  16  16   STA $0008,X       ; Copy integer Y.
81:A050  16  16   SEP #$20
81:A052   8  16   DEY               ; Decrement the 16-bit loop counter.
81:A053   8  16   BPL $81:A032      ; Continue through parameter 0.
81:A055   8  16   SEP #$10          ; Restore byte indexes.
81:A057   8   8   RTS               ; Return through the local caller frame.
```

### 82:82D3

Allocate from the same pool used by the two scans.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928        ; Begin at $1928.
82:82D8  16  16   LDA $0000,X       ; Inspect activity and state together.
82:82DB  16  16   BEQ $82:833B      ; A clear word returns success with X intact.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Check all 31 slots ending at $1CE8.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Failure returns nonzero and X16.
82:82EC   8  16   RTL
```

### 82:833B

Return a slot address in X16.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and select M8.
82:833D   8  16   RTL
```

### 82:820A

Move in signed 8.8 units, preserving the fractional bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP
82:820B   8   8   REP #$21          ; Clear carry for horizontal addition.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add the first vector word at the fractional offset.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Test its sign without losing carry.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A             ; Negative values contribute a high $FF.
82:821C   8   8   ADC $06           ; Carry into the high X byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the second vector word from the fractional Y word.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D           ; Test sign without losing the borrow.
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000         ; Form the high sign byte in scratch RAM.
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the borrow into high Y.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore status.
```

### 82:823D

Return from the movement tail.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return to the type-1 bridge.
```

### 82:80B4

Apply unsigned range tests to the new position.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Require X minus camera X plus 32 below 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Require Y minus camera Y plus 16 below 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside either range, clear the status and keep the record alive.
82:80D8   8   8   RTL
```

### 82:8398

Release the slot without resetting its coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear activity and state.
82:839C  16   8   STZ $02           ; Clear step and the adjacent byte.
82:839E  16   8   STZ $0E           ; Clear status and sequence flags.
82:83A0  16   8   SEP #$20          ; Restore M8.
82:83A2   8   8   RTL
```

### 80:D22C

Reach the player before the type-1 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; Call the player pass in bank $81.
```

### 81:812E

Set D to the player record.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP
81:812F   8   8   PHD
81:8130   8   8   SEP #$30          ; Select byte widths.
81:8132   8   8   PEA $0BA8         ; Push $0BA8.
81:8135   8   8   PLD               ; Install it as direct page.
81:8136   8   8   JSL $849ACD       ; Enter the first service with that base.
```

### 81:8160

Select player initialization or update.

```asm
; Source    M   X   Instruction       Interpretation
81:8160   8   8   LDX $01           ; Fetch the phase offset.
81:8162   8   8   JSR ($819A,X)     ; Short indirect call uses bank $81.
```

### 84:A02F

Request the parent action using absolute player RAM.

```asm
; Source    M   X   Instruction       Interpretation
84:A02F   8   8   LDA #$3E
84:A031   8   8   STA $0BAA         ; Set $0BAA to $3E.
84:A034   8   8   STZ $0BAB         ; Reset substate at $0BAB.
84:A037   8   8   RTL
```

## Sources

- `tools/parity/native_dispatch.py`
- `tools/parity/extract_x1_flammingle_source.py`
- `tools/parity/extract_secret_techniques.py`
- `docs/parity/x1-intro/README.md`

## Open questions

- DB $86 is established at $80:801B. The velocity mapping assumes that ordinary data bank at the indexed reads. A16 loads overlapping words from $86:8D14, but X8 keeps only the low byte of four times the word. For parameters 0 through 7 the offsets are $00,$10,$20,$30,$40,$50,$60,$70. In order, the signed component pairs are (0,2048), (1444,1444), (2048,0), (1444,-1444), (0,-2048), (-1444,-1444), (-2048,0), (-1444,1444). Divide by 256, then add X and subtract Y.
- An immediate ID-store search in banks $80 through $89 cannot rule out computed producers or parameters outside 0 to 7. The allocator inspects only +$00 and +$01. Residual fractional coordinates may persist. The alternate scan bypasses these positive-activity children unless the activity byte changes.
- Use the verified $81:829E operand and $81:82A1 table for this image. The Intro narrative refers to $81:82A6 for the player table. The observed producer and following capacity comparison establish a refill-related context, with no live trace of population, exact timing or all possible entry paths.
