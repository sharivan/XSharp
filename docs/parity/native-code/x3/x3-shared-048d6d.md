# X3 — Pause request $76, exchanging X and Zero during the two animations

$04:8D6D (headerless file offset $020D6D). The pause program writes the requested character to $1FFF before the active player changes. With action $76 already posted, count the first $04:8000 visit as t=0. The outgoing script ends at t=7. This is where the player changes identity and HP. The incoming body and collision record change at t=37 and movement resumes through the grounded or airborne exit at t=44. All times refer to CPU handler visits in the USA revision.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D=$09D8 | +$02 | 1 | Action. The page posts $76, whose two final tails choose $00 or $08. | `04:823F`, `04:8E7B`, `04:8E7E` |
| Player at D=$09D8 | +$03 | 1 | Phase offset 0, 2, 4, 6. INC twice per transition. The final tail clears it. | `04:8D6D`, `04:8D7A`, `04:8DB9`, `04:8DFE` |
| Player at D=$09D8 | +$08 | 2 | Integer Y, plus four for incoming X or minus four for incoming Zero. | `04:8E26`, `04:8E28` |
| Player at D=$09D8 | +$0E | 1 | Body enable byte. Normally 1, zero during the thirty-visit interval. | `04:8DBD`, `04:8E02` |
| Player at D=$09D8 | +$0F | 1 | Animation flags byte. Bit 7 ends either script before its $FF duration counts down. | `04:8DB5`, `04:8E50` |
| Player at D=$09D8 | +$14 | 2 | Script offset in bank $3F. Assembly IDs $00 and $18 share base $CB64. ID $4A uses $CC74. Both directories resolve selectors $7F and $7E to the same two records. | `04:8DAF`, `04:8E11` |
| Player at D=$09D8 | +$20 | 2 | Standing contact descriptor in DBR, selected by $04:B645. | `04:8E0C` |
| Player at D=$09D8 | +$24 | 2 | Reference Y set to the adjusted integer minus one. | `04:8E2B` |
| Player at D=$09D8 | +$27 | 1 | Current HP. Saved or restored on the first sign marker before the new collision record. | `04:8DE0`, `04:8DE8`, `04:8DF1` |
| Player at D=$09D8 | +$33 | 1 | Current weapon. The new body selects index zero before palette refresh. | `04:8E04`, `04:8E09` |
| Player at D=$09D8 | +$4E | 1 | Hidden interval in visits, initialized to 30 after the first marker. | `04:8DC1`, `04:8DF9` |
| Player at D=$09D8 | +$5E | 1 | Current merged contacts, bit 2 selects grounded return. | `04:8E75`, `04:8E77` |
| Player at D=$09D8 | +$6E | 1 | Lock byte. Increment, decrement and finally clear irrespective of initial value. | `04:8D96`, `04:8E57`, `04:8E73` |
| Player at D=$09D8 | +$7C | 1 | Separate counter restored by one decrement on the normal release path. | `04:8D94`, `04:8E55` |
| Player at D=$09D8 | +$B6 | 1 | Live character selector at $0A8E. Legal values in these tests are 0 and 2. Only bit 1 is replaced. | `04:8DC5`, `04:8DCC`, `04:8DDA`, `04:8E16` |
| Player at D=$09D8 | +$BD | 1 | Saved X HP retained across the return to X. | `04:8DDE`, `04:8DEA` |
| Low WRAM | $1F22 | 1 | Temporary state set to four until the body returns. | `04:8D86`, `04:8E31` |
| Low WRAM | $1F45 | 1 | Acquired before selective cleanup. The $04:D4BF entry preserves this byte. | `04:8D81`, `04:8D89`, `04:8E59` |
| Low WRAM | $1F4F | 1 | Independent byte held across both scripts and the gap. | `04:8D7E`, `04:8E5C` |
| Low WRAM | $1FD2 | 1 | Maximum HP. Zero gets 28 and X uses the heart mask at $1FD4. | `04:8DEE`, `04:8DE2` |
| Low WRAM | $1FE1 | 1 | Bit zero is set when installing Zero. Further use is outside this handler. | `04:8DF5` |
| Low WRAM | $1FFF | 1 | Requested bit 1, toggled by the pause countdown. The handler samples it at the outgoing sign marker. | `04:8DC7`, `04:8DCA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:82C1` | `6D 8D` | `04` | `04:8D6D` | `04:8241` | Action $76 word at $824B+$76. |
| `04:8D72` | `7A 8D` | `04` | `04:8D7A` | `04:8D6F` | Begin outgoing script. |
| `04:8D74` | `B2 8D` | `04` | `04:8DB2` | `04:8D6F` | First animation end and identity transfer. |
| `04:8D76` | `F9 8D` | `04` | `04:8DF9` | `04:8D6F` | Hidden interval and adjusted Y. |
| `04:8D78` | `4D 8E` | `04` | `04:8E4D` | `04:8D6F` | Second animation end and release. |
| `04:8D8A` | `BF D4 04` | encoded | `04:D4BF` | `04:8D89` | Clear selected slot groups, preserving $1F45. |
| `04:8D8E` | `81 8E 04` | encoded | `04:8E81` | `04:8D8D` | Clear charging state. |
| `04:8D92` | `D6 B6` | `04` | `04:B6D6` | `04:8D91` | Palette for old body. |
| `04:8DAB` | `3C A6` | `04` | `04:A63C` | `04:8DAA` | Outgoing assembly. |
| `04:8DB0` | `F4 B8` | `04` | `04:B8F4` | `04:8DAF` | Set selector $7F, then initialize. |
| `04:8DB3` | `FB B8` | `04` | `04:B8FB` | `04:8DB2` | First script clock. |
| `04:8DD5` | `2F 87 00` | encoded | `00:872F` | `04:8DD4` | Directory $06:97AD plus Y. |
| `04:8DE3` | `A6 DB 04` | encoded | `04:DBA6` | `04:8DE2` | Heart-mask maximum. |
| `04:8E07` | `3C A6` | `04` | `04:A63C` | `04:8E06` | Incoming assembly. |
| `04:8E0A` | `D6 B6` | `04` | `04:B6D6` | `04:8E09` | Incoming palette. |
| `04:8E0D` | `45 B6` | `04` | `04:B645` | `04:8E0C` | Standing contact descriptor. |
| `04:8E12` | `F4 B8` | `04` | `04:B8F4` | `04:8E11` | Set selector $7E, then initialize. |
| `04:8E37` | `2B 80 01` | encoded | `01:802B` | `04:8E36` | Submit command $10. |
| `04:8E4E` | `FB B8` | `04` | `04:B8FB` | `04:8E4D` | Second script clock. |
| `04:8E7C` | `EA A6` | `04` | `04:A6EA` | `04:8E7B` | Grounded state reset. |
| `04:8E7F` | `5B A7` | `04` | `04:A75B` | `04:8E7E` | Falling state. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:823F

Action edge after the menu request

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; D=$09D8, DBR=$06, M=X=8, binary arithmetic. The earlier $00:CA71 stored action $76 and cleared phase +$03 and pending +$A3.
04:8241   8   8   JSR ($824B,X)     ; The JSR stacks the continuation at $04:8244. The phase dispatch below reuses this frame.
```

### 04:8D6D

Even phase offset in the program bank

```asm
; Source    M   X   Instruction       Interpretation
04:8D6D   8   8   LDX $03           ; Use the byte index directly. No masking or range check.
04:8D6F   8   8   JMP ($8D72,X)     ; JMP through four words in bank $04. Phase zero starts on the same player pass.
```

### 04:8D7A

Phase 0. Acquire gates and clear selected slots

```asm
; Source    M   X   Instruction       Interpretation
04:8D7A   8   8   INC $03           ; Advance by two. The four INC operations through $8D81 affect three distinct bytes.
04:8D7C   8   8   INC $03
04:8D7E   8   8   INC $1F4F
04:8D81   8   8   INC $1F45
04:8D84   8   8   LDA #$04
04:8D86   8   8   STA $1F22         ; Set the temporary display state to 4 until the new body appears.
04:8D89   8   8   JSL $04D4BF       ; This entry writes scratch word 1. The shared cleanup therefore bypasses STZ $1F45 at $04:D565.
04:8D8D   8   8   JSL $048E81       ; Clear the charging fields and submit command $03.
04:8D91   8   8   JSR $B6D6         ; Refresh the outgoing character palette before the animation.
04:8D94   8   8   INC $7C
04:8D96   8   8   INC $6E           ; Fall through to the six INCs at $8D98..$8DA7 in x3-event-dispatch. They include the restricted event sweep gate $1F2A.
```

### 04:8DAA

Start the outgoing animation after acquiring all six scheduler gates

```asm
; Source    M   X   Instruction       Interpretation
04:8DAA   8   8   JSR $A63C         ; Current +$B6 still selects the old body. X reads equipment bit 0 for assembly $00 or $18. Zero uses $4A.
04:8DAD   8   8   LDA #$7F
04:8DAF   8   8   JMP $B8F4         ; Record $7F in +$AD and start $3F:CEA6. The six durations 1,1,1,1,1,2 precede the sign marker.
```

### 04:8DB2

Phase 2. Wait on N, exchange identity and ownership, then restore X if selected

```asm
; Source    M   X   Instruction       Interpretation
04:8DB2   8   8   JSR $B8FB         ; Advance the player script before reading its flags.
04:8DB5   8   8   LDA $0F
04:8DB7   8   8   BPL $04:8DF8      ; BPL ends the visit until +$0F has bit 7. The t=7 record is $3F:CEB8.
04:8DB9   8   8   INC $03
04:8DBB   8   8   INC $03
04:8DBD   8   8   STZ $0E           ; Clear +$0E while the outgoing body is absent. There is no script tick during phase 4.
04:8DBF   8   8   LDA #$1E
04:8DC1   8   8   STA $4E           ; Set 30. The first DEC will run next visit.
04:8DC3   8   8   LDA #$02
04:8DC5   8   8   TRB $B6           ; Clear only bit 1 in +$B6 using TRB. The old bit result in Z is discarded.
04:8DC7   8   8   LDA $1FFF
04:8DCA   8   8   AND #$02
04:8DCC   8   8   TSB $B6           ; Merge only the requested bit from $1FFF. $04:8DCE then reads the entire resulting byte.
04:8DCE   8   8   LDA $B6
04:8DD0   8   8   CLC
04:8DD1   8   8   ADC #$5A          ; Y is $5A for X and $5C for Zero when +$B6 is a legal selector. Other bits would also affect the sum.
04:8DD3   8   8   TAY
04:8DD4   8   8   JSL $00872F       ; DBR=$06. Directory words at $06:9807 and $06:9809 select $9A9D and $9AB3, three commands each.
04:8DD8   8   8   SEP #$30          ; Force both widths to 8 before the HP path. Z below tests the entire selector.
04:8DDA   8   8   LDA $B6
04:8DDC   8   8   BNE $04:8DE8
04:8DDE   8   8   LDA $BD
04:8DE0   8   8   STA $27           ; X restores the saved HP verbatim. No clamp follows the maximum calculation here.
04:8DE2   8   8   JSL $04DBA6       ; The helper rotates the heart mask eight times. $1FD2 becomes 16 plus twice the population count of $1FD4.
04:8DE6   8   8   BRA $04:8DF8      ; Skip all Zero-side stores. This branch does not clear $1FE1 bit 0.
```

### 04:8DE8

Nonzero identity. Save X and set the incoming HP to 28

```asm
; Source    M   X   Instruction       Interpretation
04:8DE8   8   8   LDA $27
04:8DEA   8   8   STA $BD           ; Save the outgoing HP in the player record itself.
04:8DEC   8   8   LDA #$1C
04:8DEE   8   8   STA $1FD2         ; Set both maximum and current HP to $1C.
04:8DF1   8   8   STA $27
04:8DF3   8   8   LDA #$01
04:8DF5   8   8   TSB $1FE1         ; Set $1FE1 bit 0 without clearing any other bit.
04:8DF8   8   8   RTS               ; Also reached without a change if the outgoing sign bit was clear.
```

### 04:8DF9

Phase 4. Predecrement the byte counter

```asm
; Source    M   X   Instruction       Interpretation
04:8DF9   8   8   DEC $4E           ; At t=8 the value becomes 29. At t=36 it is 1. A synthetic zero wraps to 255.
04:8DFB   8   8   BEQ $04:8DFE      ; Z enters the new body path on the thirtieth DEC at t=37.
04:8DFD   8   8   RTS
```

### 04:8DFE

Publish the incoming character and prepare its Y displacement

```asm
; Source    M   X   Instruction       Interpretation
04:8DFE   8   8   INC $03           ; Advance phase to 6.
04:8E00   8   8   INC $03
04:8E02   8   8   INC $0E           ; The earlier STZ makes this 1 in the observed path.
04:8E04   8   8   STZ $33           ; Clear the selected weapon before refreshing the palette.
04:8E06   8   8   JSR $A63C
04:8E09   8   8   JSR $B6D6
04:8E0C   8   8   JSR $B645         ; Recompute +$20 from the new identity. X receives $B404 and Zero $B40E.
04:8E0F   8   8   LDA #$7E
04:8E11   8   8   JSR $B8F4         ; Start $7E at $3F:CE8F. Its six durations are 2,1,1,1,1,1.
04:8E14   8   8   REP #$20          ; M=16, X=8. Read +$B6 and the adjacent byte, then mask to bit 1.
04:8E16  16   8   LDA $B6
04:8E18  16   8   AND #$0002
04:8E1B  16   8   BNE $04:8E22
04:8E1D  16   8   LDA #$0004        ; X shifts four integer pixels down.
04:8E20  16   8   BRA $04:8E25
```

### 04:8E22

Zero displacement

```asm
; Source    M   X   Instruction       Interpretation
04:8E22  16   8   LDA #$FFFC        ; Signed minus four, also in integer pixels.
```

### 04:8E25

Apply the offset modulo 65536 and release the display state

```asm
; Source    M   X   Instruction       Interpretation
04:8E25  16   8   CLC               ; Both branches reach this CLC, so the arithmetic has no incoming carry.
04:8E26  16   8   ADC $08
04:8E28  16   8   STA $08           ; The fractional byte at +$07 is outside the store.
04:8E2A  16   8   DEC A
04:8E2B  16   8   STA $24           ; Write the new Y minus one to +$24, including wrap.
04:8E2D  16   8   SEP #$20          ; Back to byte operations.
04:8E2F   8   8   STZ $64
04:8E31   8   8   STZ $1F22
04:8E34   8   8   LDA #$10
04:8E36   8   8   JSL $01802B       ; Submit command $10 and fall through to $04:8E3A in x3-shared-048e49 to refresh the character row at $0460.
```

### 04:8E4D

Phase 6. Wait on the second sign marker

```asm
; Source    M   X   Instruction       Interpretation
04:8E4D   8   8   JSR $B8FB         ; Advance before testing, as on the outgoing side.
04:8E50   8   8   LDA $0F
04:8E52   8   8   BMI $04:8E55      ; N from +$0F becomes set at $3F:CEA1 on t=44. Earlier visits return with the scheduler gates held.
04:8E54   8   8   RTS
```

### 04:8E55

Release local counters and the two menu gates

```asm
; Source    M   X   Instruction       Interpretation
04:8E55   8   8   DEC $7C
04:8E57   8   8   DEC $6E           ; The decrement does not restore a nonzero baseline permanently. A later STZ clears this byte.
04:8E59   8   8   DEC $1F45
04:8E5C   8   8   DEC $1F4F         ; Fall through to the six DECs at $8E5F..$8E6E in x3-event-dispatch.
```

### 04:8E71

Release after the six scheduler counters

```asm
; Source    M   X   Instruction       Interpretation
04:8E71   8   8   STZ $30
04:8E73   8   8   STZ $6E           ; Force +$6E to zero even if the caller entered with a nonzero value.
04:8E75   8   8   LDA $5E           ; At $04:800E..$04:8012 the player pass formed this contact byte from +$2B OR +$2C.
04:8E77   8   8   BIT #$04
04:8E79   8   8   BEQ $04:8E7E      ; BIT immediate tests only bit 2 for the Z branch.
04:8E7B   8   8   JMP $A6EA         ; Grounded path clears action, phase, +$55 and +$2F.
```

### 04:8E7E

Airborne exit

```asm
; Source    M   X   Instruction       Interpretation
04:8E7E   8   8   JMP $A75B         ; Select action $08, clear phase and write +$2F=$08. Both exits tail into an RTS to $04:8244.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00cf2e.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-event-dispatch.md`
- `docs/parity/native-code/x3/x3-service-04d4c9.md`
- `docs/parity/native-code/x3/x3-service-04b6d0.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-service-04b645.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `docs/parity/native-code/x3/x3-shared-048e49.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-z-saber.md`
- `XSharp/Engine/Players/PauseMenuProfile.cs`
- `XSharp/Engine/Players/PauseMenuPageFlow.cs`

## Open questions

- Regression. test_x3_character_swap.py prepares page 8 with selector 0. Mapped bit $10 posts $00:E624 for message $2D from X or $2E from Zero. Selector 4 and a missing press block it. Timed page $10 posts $2F without a press. With bit $80 held at each scheduler grant, the isolated task retires after 17, 20 and 22 grants respectively. The first free page visit loads 60. Sixty more active visits toggle $1FFF bit 1 and request $76. Page closure and intervening resource loads are omitted. The player tests begin directly at $04:8000 with output cursors reset and supplied contact.
- At t=7 both transfers publish three $80 queue entries for VRAM words $6860, $6960 and $6FB0, lengths 64, 64 and 128 bytes. The source base is $2C:8C00 for X and $2C:8D00 for Zero, at offsets $20, $E0 and $60. The tests check queue metadata only. Palette display, actor scheduling, controller availability and video time remain unmeasured.
- XSharp PauseMenuProfile.ZeroSelectionEnabled is false. PauseMenuPageFlow supplies optional extension pages and its stock X3 profile has no selectable Zero page. The ROM timeline is a reference for future character support. Separate the requested selector, active identity, HP transfer and collision change. This is a source comparison without a managed Zero controller run or an equivalent X1 or X2 handoff.
