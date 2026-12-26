# X3 — Rolling Rock stationary smoke, displacement pairs and reused priorities

$02:E572 (headerless file offset $016572). The two short calls enter with byte A, X and Y, DBR=$06 and D on event $33. Y is an offset row from 0 to 15. The effect scan is the same one documented in x3-service-03cde0. A free word admits an already running $10 effect at the rock’s integer position plus a signed pair. Speed is zero. The priority byte and both position fractions survive slot reuse. The caller continues on either result. This separates allocation success, in-range marking and actual queue insertion.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Rock at D | +$1A | 2 | Word complemented at wall contact. | `02:E3EF`, `02:E3F4`, `02:E3F8` |
| Rock at D | +$36 | 1 | Remaining warning visits. | `02:E4E2`, `02:E502` |
| Low WRAM | $09D7 | 1 | Independent high-byte draws for the two warning requests. | `02:E4EC`, `02:E4F9` |
| Bank $06 | $C54A | 64 | Sixteen signed word pairs (dx,dy). In order (24,0), (−24,0), (0,24), (0,−24), (13,6), (20,20), (−20,−20), (20,−20), (−20,20), (11,4), (−9,−4), (5,−6), (0,24), (−9,8), (3,1), (19,1). | `02:E5AE`, `02:E5B7`, `02:E75D`, `02:E766` |
| Bank $06 | $C58A | 16 | Chip selector by unscaled second row. | `02:E74E` |
| Effect at X | +$00 | 4 | Active, mode, substate and step become $01,$01,$10,$00. | `02:E57A`, `02:E584`, `02:E589`, `02:E58C` |
| Effect at X | +$05 | 2 | Integer X. The preceding fractional byte is not assigned. | `02:E5B1` |
| Effect at X | +$08 | 2 | Integer Y. The preceding fractional byte is not assigned. | `02:E5BA` |
| Effect at X | +$0A | 1 | ID $10 for smoke, $14 for a chip. | `02:E57F`, `02:E73C` |
| Effect at X | +$11 | 1 | Fixed $24 for smoke. The chip copies its parent byte. | `02:E599`, `02:E74B` |
| Effect at D | +$12 | 1 | Queue offset on a later visit. The smoke request does not assign it. | `02:D663`, `02:D669` |
| Effect at D | +$13 | 1 | Initial hold count six. | `04:B99E` |
| Effect at D | +$14 | 2 | Bank-relative timing pointer, initially $A98E. | `04:B980`, `04:B998` |
| Effect at D | +$16 | 2 | Group $17 followed by marked selector $83. | `02:E594`, `04:B96E`, `04:B9AD` |
| Effect at X | +$1A | 6 | Two zero speed words followed by two cleared bytes. | `02:E59C`, `02:E59F`, `02:E5BD`, `02:E5C0` |
| Group $17 in $3F | $A97E | 2 | First relative word. Add $0010 to this group base. | `04:B994`, `04:B996` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:E3FC` | `72 E5` | `02` | `02:E572` | `02:E3FB` | Wall smoke. |
| `02:E4F3` | `72 E5` | `02` | `02:E572` | `02:E4F2` | Warning smoke. |
| `02:E4E9` | `35 BE 04` | encoded | `04:BE35` | `02:E4E8` | Smoke draw. |
| `02:E4F6` | `35 BE 04` | encoded | `04:BE35` | `02:E4F5` | Chip draw. |
| `02:E500` | `2F E7` | `02` | `02:E72F` | `02:E4FF` | Chip request. |
| `02:E575` | `59 D8 02` | encoded | `02:D859` | `02:E574` | First-fit header scan. |
| `02:E732` | `59 D8 02` | encoded | `02:D859` | `02:E731` | Independent chip scan. |
| `02:E5CB` | `67 B9 04` | encoded | `04:B967` | `02:E5CA` | Timing installer. |
| `3F:8045` | `7E A9 3F` | encoded | `3F:A97E` | `04:B97C` | Group $17 timing base. |
| `02:D678` | `8E D6` | `02` | `02:D68E` | `02:D669` | Priority $0C returns directly. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:E3EB

Wall response in the existing rock controller.

```asm
; Source    M   X   Instruction       Interpretation
02:E3EB   8   8   LDY #$00          ; Default to row zero.
02:E3ED   8   8   REP #$20
02:E3EF  16   8   LDA $1A
02:E3F1  16   8   EOR #$FFFF        ; Complement the word, giving −v−1 rather than a simple sign change.
02:E3F4  16   8   STA $1A
02:E3F6  16   8   SEP #$20
02:E3F8   8   8   BMI $02:E3FB      ; SEP retained N from the complemented speed. Negative selects +24 on X.
02:E3FA   8   8   INY               ; Nonnegative selects −24 on X.
02:E3FB   8   8   JSR $E572         ; There is no random draw for this request.
02:E3FE   8   8   LDA $35
02:E400   8   8   EOR #$01          ; Toggle the direction bit even if the small-effect pool was full.
02:E402   8   8   STA $35
02:E404   8   8   JSR $E6B9
02:E407   8   8   RTS
```

### 02:E4E2

Warning countdown from 24.

```asm
; Source    M   X   Instruction       Interpretation
02:E4E2   8   8   LDA $36
02:E4E4   8   8   AND #$03          ; Test before decrement. Counts 24, 20, 16, 12, 8 and 4 pass.
02:E4E6   8   8   BNE $02:E502
02:E4E8   8   8   JSL $04BE35
02:E4EC   8   8   LDA $09D7         ; Read the new high byte from memory.
02:E4EF   8   8   AND #$0F
02:E4F1   8   8   TAY               ; Its low nibble is the smoke row.
02:E4F2   8   8   JSR $E572
02:E4F5   8   8   JSL $04BE35       ; Consume a fresh draw even after allocation failure.
02:E4F9   8   8   LDA $09D7
02:E4FC   8   8   AND #$0F
02:E4FE   8   8   TAY
02:E4FF   8   8   JSR $E72F         ; The chip has its own vacancy scan and selector.
02:E502   8   8   DEC $36           ; Exactly one decrement per warning visit.
02:E504   8   8   BNE $02:E513
02:E506   8   8   JSR $E63A         ; On zero continue into the previously reviewed release path.
02:E509   8   8   LDA #$02
02:E50B   8   8   STA $28
02:E50D   8   8   JSR $E65E
02:E510   8   8   JSR $E693
02:E513   8   8   RTS
```

### 02:E572

Allocate one stationary trail and install its initial timing record.

```asm
; Source    M   X   Instruction       Interpretation
02:E572   8   8   REP #$10          ; Keep byte A. Widen indexes before the slot scan.
02:E574   8  16   JSL $02D859       ; Returns Z set for the first zero header word among forty slots.
02:E578   8  16   BNE $02:E5CF      ; Skip every child write on failure.
02:E57A   8  16   INC $0000,X       ; Claim the still-zero byte.
02:E57D   8  16   LDA #$10
02:E57F   8  16   STA $000A,X       ; Effect ID $10.
02:E582   8  16   LDA #$01
02:E584   8  16   STA $0001,X       ; Start at mode one, bypassing the ordinary initialization dispatch.
02:E587   8  16   LDA #$10
02:E589   8  16   STA $0002,X       ; Substate $10 selects $02:F35B.
02:E58C   8  16   STZ $0003,X
02:E58F   8  16   STZ $0018,X       ; Clear the additional selector.
02:E592   8  16   LDA #$17
02:E594   8  16   STA $0016,X       ; Timing group $17.
02:E597   8  16   LDA #$24
02:E599   8  16   STA $0011,X       ; Write $24 to +$11. There is no adjacent store to +$12.
02:E59C   8  16   STZ $001E,X       ; Clear both bytes beyond the speed words.
02:E59F   8  16   STZ $001F,X
02:E5A2   8  16   LDA #$00
02:E5A4   8  16   XBA               ; The old zero low byte becomes B.
02:E5A5   8  16   TYA               ; Transfer Y low only.
02:E5A6   8  16   ASL A
02:E5A7   8  16   ASL A
02:E5A8   8  16   TAY               ; Transfer the full B:A to Y. Byte shifts produced row × 4 for the admitted rows.
02:E5A9   8  16   REP #$20
02:E5AB  16  16   LDA $05
02:E5AD  16  16   CLC
02:E5AE  16  16   ADC $C54A,Y       ; With DBR=$06 use the first signed word at $06:C54A + 4 × row.
02:E5B1  16  16   STA $0005,X       ; Replace integer X modulo 65536. Leave +$04 intact.
02:E5B4  16  16   LDA $08
02:E5B6  16  16   CLC
02:E5B7  16  16   ADC $C54C,Y       ; Add the second signed word independently of X carry.
02:E5BA  16  16   STA $0008,X       ; Replace integer Y. Leave +$07 intact.
02:E5BD  16  16   STZ $001C,X       ; Zero both speed words.
02:E5C0  16  16   STZ $001A,X
02:E5C3  16  16   PHD               ; Preserve the rock D and switch to the new slot.
02:E5C4  16  16   TXA
02:E5C5  16  16   TCD
02:E5C6  16  16   SEP #$20
02:E5C8   8  16   LDA #$00          ; Timing selector zero.
02:E5CA   8  16   JSL $04B967
02:E5CE   8  16   PLD               ; Restore rock D. N and Z come from the restored word. C and V survive the timing loader from the Y sum.
02:E5CF   8  16   SEP #$30          ; Narrow both indexes. The common failure exit retains A=$01, X=$18, C=1 and the input Y.
02:E5D1   8   8   RTS               ; Success leaves A=$80, X=$45 and Y=2. Neither caller branches on flags.
```

### 04:B967

Timing loader for this group, shared with moving smoke.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8  16   PHP               ; Save M8 and X16 here. The moving factory can arrive with different caller state.
04:B968   8  16   PHB
04:B969   8  16   REP #$30
04:B96B  16  16   STA $000E         ; Save B:A in work RAM. Only the low byte participates in selector indexing.
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF
04:B973  16  16   STA $000C         ; Save the zero-extended group number.
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C
04:B97B  16  16   TAX               ; Group $17 gives X=$0045.
04:B97C  16  16   LDA $3F8000,X     ; Fetch the low pointer and then its bank.
04:B980  16  16   STA $14
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X
04:B988   8  16   PHA
04:B989   8  16   PLB               ; DBR becomes $3F.
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E         ; The low WRAM mirror remains visible.
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A             ; Twice the masked selector. The word shift always clears C.
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; Selector zero reads relative word $0010 from $3F:A97E.
04:B996  16  16   ADC $14           ; Form $A97E + $0010 in bank $3F.
04:B998  16  16   STA $14
04:B99A  16  16   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Initial hold is six visits.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Initial end marker is zero.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Set bit seven on selector three.
04:B9AF   8   8   PLB               ; Restore data bank, then saved status.
04:B9B0   8   8   PLP
```

### 04:B9B1

Return to $02:E5CE.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8  16   RTL               ; The loader did not preserve the index contents.
```

### 02:E72F

Chip request immediately following warning smoke.

```asm
; Source    M   X   Instruction       Interpretation
02:E72F   8   8   REP #$10
02:E731   8  16   JSL $02D859       ; Start a second ascending scan from the beginning.
02:E735   8  16   BNE $02:E76C
02:E737   8  16   INC $0000,X
02:E73A   8  16   LDA #$14
02:E73C   8  16   STA $000A,X       ; Chip ID $14, not the stationary effect.
02:E73F   8  16   LDA $18
02:E741   8  16   STA $0018,X
02:E744   8  16   LDA $16
02:E746   8  16   STA $0016,X
02:E749   8  16   LDA $11
02:E74B   8  16   STA $0011,X
02:E74E   8  16   LDA $C58A,Y       ; The sixteen bytes at $06:C58A repeat $08..0B four times.
02:E751   8  16   STA $000B,X
02:E754   8  16   TYA
02:E755   8  16   ASL A
02:E756   8  16   ASL A
02:E757   8  16   TAY               ; On a free slot the scan returned a zero header word, so B is zero.
02:E758   8  16   REP #$20
02:E75A  16  16   LDA $05
02:E75C  16  16   CLC
02:E75D  16  16   ADC $C54A,Y       ; Apply the same displacement table to the independent second row.
02:E760  16  16   STA $0005,X
02:E763  16  16   LDA $08
02:E765  16  16   CLC
02:E766  16  16   ADC $C54C,Y       ; Add Y after clearing C.
02:E769  16  16   STA $0008,X
02:E76C  16  16   SEP #$30          ; The failure branch also lands here, with A already narrow. SEP has the same effect on widths.
02:E76E   8   8   RTS
```

### 02:D65B

Later submission after an in-range result from $02:D636.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write the range marker before reading priority.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; A previously stored priority can still select the destination.
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; The table uses a byte displacement. Offset $0C returns without appending D.
```

### 02:D68E

No-append exit.

```asm
; Source    M   X   Instruction       Interpretation
02:D68E   8   8   RTL               ; An in-range marker alone does not guarantee a queue entry.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-rolling-rock.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-03cde0.md`
- `docs/enemies/native/review/X3-RollingRock.md`
- `XSharp.Enemies.X3/Enemies/Functional/RollingRock.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3MovementTrail.cs`

## Open questions

- Regression. Place nonzero fractions and priority $0C in a free slot. Execute each of the sixteen smoke rows. All three bytes survive. For an in-range origin, 24 visits to $02:F35B mark +$0E without inserting a queue pointer. Visit 25 retires the slot. Also exhaust the pool and confirm two draws at count 24 and none at 23.
- RollingRock.Warn and Advance match the displacement and wall-sign choices. X3MovementTrail.Emit uses slot fractions when original slots are enabled but assigns the source layer. Test whether an actual preceding occupant can leave a priority different from that layer. A synthetic retained priority demonstrates a dependency, not a confirmed visual difference.
