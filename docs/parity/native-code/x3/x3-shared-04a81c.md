# X3 — Helmet map admission from checkpoint recovery and the stage-seven callback

$04:A81C (headerless file offset $02281C). Player completion can request action $78 when $1FD1 bit zero is present and $1FE1 bit one is clear. $04:DC40 (file $025C40) consumes a one-shot override before checking stage and checkpoint. An admitted request schedules a bank-zero task and prepares BG3 and a palette. The alternate wrapper at $04:A805 (file $022805) sets that override and supplies player D. The ordinary path already has D=$09D8. DBR=$06, binary arithmetic, M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FD1 | 1 | Helmet bit zero. | `04:A81E`, `04:A821` |
| Low WRAM | $1FE1 | 1 | Bit one blocks repeated admission. | `04:A825`, `04:A828`, `04:A834` |
| Low WRAM | $1F5F | 1 | One-shot override in bit four. The wrapper can leave it set on a skipped service. | `04:A807`, `04:DC45` |
| Low WRAM | $1FAE | 1 | Current stage. | `04:A83C`, `04:DC4F`, `04:DC72` |
| Low WRAM | $1F18 | 1 | Current checkpoint. | `04:A843`, `04:DC54` |
| Low WRAM | $00F2 | 1 | Shared transfer selector, read later by the scheduled task. | `04:DC5C`, `00:B522` |
| Low WRAM | $00BD | 2 | Horizontal BG3 mirror. | `04:DC80`, `04:DC85` |
| Player $09D8 | +$7D | 1 | Gate counter, also absolute $0A55. | `13:C5E1`, `04:A815`, `04:A850` |
| Low WRAM | $1F45 | 1 | Encounter counter. | `13:C417`, `13:C5DB`, `04:A80F`, `04:A84A` |
| Low WRAM | $1F4F | 1 | Companion counter. | `13:C41D`, `13:C5DE`, `04:A812`, `04:A84D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:923D` | `F4 B8` | `04` | `04:B8F4` | `04:923C` | Animation. |
| `04:9242` | `EC E5 00` | encoded | `00:E5EC` | `04:9241` | Resolve checkpoint. |
| `04:9246` | `1C A8` | `04` | `04:A81C` | `04:9245` | Continuation. |
| `13:C421` | `BD C5` | `13` | `13:C5BD` | `13:C420` | Stage callback. |
| `13:C5E5` | `05 A8 04` | encoded | `04:A805` | `13:C5E4` | Override. |
| `04:A818` | `1C A8` | `04` | `04:A81C` | `04:A817` | Admission. |
| `04:A82D` | `40 DC 04` | encoded | `04:DC40` | `04:A82C` | Stage service. |
| `04:A83A` | `00 B9` | `04` | `04:B900` | `04:A839` | Request $78. |
| `04:A853` | `EA A6` | `04` | `04:A6EA` | `04:A852` | Request idle. |
| `04:DC6C` | `FF B4 00` | encoded | `00:B4FF` | `04:DC6B` | Install task. |
| `04:DC8E` | `5B 80 01` | encoded | `01:805B` | `04:DC8D` | Palette. |
| `13:C5C8` | `DB C5` | `13` | `13:C5DB` | `13:C5C5` | Stage-seven key zero. |
| `06:F45D` | `5A F6` | `06` | `06:F65A` | `00:B524` | Stage 1 when $F2 still holds $9A. |
| `06:F45F` | `60 F6` | `06` | `06:F660` | `00:B524` | Stage 2 when $F2 still holds $9C. |
| `06:F461` | `66 F6` | `06` | `06:F666` | `00:B524` | Stage 3 when $F2 still holds $9E. |
| `06:F463` | `6C F6` | `06` | `06:F66C` | `00:B524` | Stage 4 when $F2 still holds $A0. |
| `06:F465` | `72 F6` | `06` | `06:F672` | `00:B524` | Stage 5 when $F2 still holds $A2. |
| `06:F467` | `78 F6` | `06` | `06:F678` | `00:B524` | Stage 6 when $F2 still holds $A4. |
| `06:F469` | `7E F6` | `06` | `06:F67E` | `00:B524` | Stage 7 when $F2 still holds $A6. |
| `06:F46B` | `84 F6` | `06` | `06:F684` | `00:B524` | Stage 8 when $F2 still holds $A8. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:8934` | `030934` | `04:DC59` | 15 | 1 | 1 | 15 | Selector lookup for the fifteen reviewed stage values, including forced stage zero. |
| `06:CD01` | `034D01` | `13:C5C0` | 1 | 1 | 1 | 1 | Operand `06:CCFA`, first byte index 7. Only stage seven leads through the first callback word here. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:9230

Checkpoint completion.

```asm
; Source    M   X   Instruction       Interpretation
04:9230   8   8   LDA $0F
04:9232   8   8   BPL $04:9248      ; Only a negative marker takes this path.
04:9234   8   8   LDA #$80
04:9236   8   8   TRB $C3           ; Clear bit seven and use its old value to choose whether to resolve the checkpoint.
04:9238   8   8   BEQ $04:9241
04:923A   8   8   LDA #$50
04:923C   8   8   JSR $B8F4         ; If set, install selector $50 and skip resolution.
04:923F   8   8   BRA $04:9245
```

### 04:9241

Alternate predecessor and shared continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:9241   8   8   JSL $00E5EC       ; Resolve the current checkpoint. The existing checkpoint review does not establish this branch for point six.
04:9245   8   8   JMP $A81C         ; Reuse the enclosing near return.
```

### 13:C410

Separate bank-$13 completion branch.

```asm
; Source    M   X   Instruction       Interpretation
13:C410   8   8   LDA #$10
13:C412   8   8   STA $03
13:C414   8   8   DEC $1F63
13:C417   8   8   DEC $1F45         ; Decrement the old gate counters before the stage callback.
13:C41A   8   8   STZ $0A08
13:C41D   8   8   DEC $1F4F
13:C420   8   8   JSR $C5BD         ; The stage-seven callback can re-increment these bytes.
```

### 13:C5BD

Only the reviewed stage-seven table key.

```asm
; Source    M   X   Instruction       Interpretation
13:C5BD   8   8   LDX $1FAE
13:C5C0   8   8   LDA $CCFA,X       ; Stage seven selects zero from $06:CD01.
13:C5C3   8   8   ASL A
13:C5C4   8   8   TAX
13:C5C5   8   8   JMP ($C5C8,X)     ; Double the key to obtain a word offset. The first entry is $C5DB.
```

### 13:C5DB

Stage seven.

```asm
; Source    M   X   Instruction       Interpretation
13:C5DB   8   8   INC $1F45
13:C5DE   8   8   INC $1F4F
13:C5E1   8   8   INC $0A55         ; $0A55 is player +$7D. This and the two encounter counters increment again in the wrapper.
13:C5E4   8   8   JSL $04A805       ; Pass control to $04:A805 with the original actor D.
13:C5E8   8   8   RTS
```

### 04:A805

Forced player callback.

```asm
; Source    M   X   Instruction       Interpretation
04:A805   8   8   LDA #$10
04:A807   8   8   TSB $1F5F         ; Set $1F5F bit four before testing eligibility.
04:A80A   8   8   PHD
04:A80B   8   8   PEA $09D8
04:A80E   8   8   PLD               ; Change D to $09D8.
04:A80F   8   8   INC $1F45
04:A812   8   8   INC $1F4F
04:A815   8   8   INC $7D           ; Increment all three bytes before admission.
04:A817   8   8   JSR $A81C
04:A81A   8   8   PLD               ; Restore the original D after an action request or idle fallback.
04:A81B   8   8   RTL
```

### 04:A81C

Claim action $78.

```asm
; Source    M   X   Instruction       Interpretation
04:A81C   8   8   SEP #$30
04:A81E   8   8   LDA $1FD1
04:A821   8   8   BIT #$01
04:A823   8   8   BEQ $04:A83C      ; Require helmet ownership.
04:A825   8   8   LDA $1FE1
04:A828   8   8   BIT #$02
04:A82A   8   8   BNE $04:A83C      ; An already-set latch skips the helper. Either early bypass leaves the override bit untouched.
04:A82C   8   8   JSL $04DC40
04:A830   8   8   BCS $04:A83C      ; The helper returns C clear on admission.
04:A832   8   8   LDA #$02
04:A834   8   8   TSB $1FE1         ; Set the latch before changing player action.
04:A837   8   8   LDA #$78
04:A839   8   8   JMP $B900         ; Write action $78 and substate zero. No clearing of the gate counters here.
```

### 04:A83C

Idle fallback.

```asm
; Source    M   X   Instruction       Interpretation
04:A83C   8   8   LDA $1FAE
04:A83F   8   8   CMP #$0B
04:A841   8   8   BNE $04:A84A
04:A843   8   8   LDA $1F18
04:A846   8   8   CMP #$03
04:A848   8   8   BEQ $04:A852      ; Only stage $0B, checkpoint three preserves all three counters here.
04:A84A   8   8   STZ $1F45
04:A84D   8   8   STZ $1F4F
04:A850   8   8   STZ $7D           ; Also reset the player gate on other stages.
04:A852   8   8   JMP $A6EA         ; The established idle request clears +$55, +$2F, +$02 and +$03.
```

### 04:DC40

Stage service and forced route.

```asm
; Source    M   X   Instruction       Interpretation
04:DC40   8   8   PHP
04:DC41   8   8   SEP #$30
04:DC43   8   8   LDA #$10
04:DC45   8   8   TRB $1F5F         ; Consume the old bit four in all calls, including refusals.
04:DC48   8   8   BEQ $04:DC4F
04:DC4A   8   8   LDY $1FAE
04:DC4D   8   8   BRA $04:DC59      ; Skip the ordinary stage-zero and checkpoint checks. Still require a nonzero directory value.
```

### 04:DC4F

Normal route and shared resource setup.

```asm
; Source    M   X   Instruction       Interpretation
04:DC4F   8   8   LDY $1FAE
04:DC52   8   8   BEQ $04:DC94      ; Stage zero is excluded without the override.
04:DC54   8   8   LDA $1F18
04:DC57   8   8   BNE $04:DC94      ; Only checkpoint zero normally passes.
04:DC59   8   8   LDA $8934,Y       ; Stages one through eight use $9A, $9C, ... $A8. The remaining reviewed stages nine through fourteen read zero. Index zero yields $10 when forced.
04:DC5C   8   8   STA $00F2         ; Store even a zero lookup result. Earlier refusals never touch $F2.
04:DC5F   8   8   BEQ $04:DC94
04:DC61   8   8   LDA #$04
04:DC63   8   8   TRB $00C1         ; Remove BG3 from the main screen.
04:DC66   8   8   PHD
04:DC67   8   8   PEA $0000
04:DC6A   8   8   PLD
04:DC6B   8   8   JSL $00B4FF       ; Schedule task $00:B51C through the existing page-zero installer. No wait or task-free test.
04:DC6F   8   8   PLD
04:DC70   8   8   REP #$20
04:DC72  16   8   LDA $1FAE
04:DC75  16   8   AND #$00FF
04:DC78  16   8   CMP #$0001
04:DC7B  16   8   BNE $04:DC85
04:DC7D  16   8   LDA #$FFF8
04:DC80  16   8   STA $00BD         ; Stage one uses horizontal mirror $FFF8.
04:DC83  16   8   BRA $04:DC88
```

### 04:DC85

Horizontal mirror and palette.

```asm
; Source    M   X   Instruction       Interpretation
04:DC85  16   8   STZ $00BD         ; Other accepted stages start at zero.
04:DC88  16   8   REP #$10
04:DC8A  16  16   LDY #$0156
04:DC8D  16  16   JSL $01805B       ; Read the unbiased list at Y=$0156, pointer $06:8679, before restoring P.
04:DC91  16  16   PLP
```

### 04:DC92

Admitted.

```asm
; Source    M   X   Instruction       Interpretation
04:DC92   8   8   CLC               ; Clear C, preserving the other incoming flags and widths. D and DBR restored. A/X/Y scratch.
04:DC93   8   8   RTL
```

### 04:DC94

Rejected.

```asm
; Source    M   X   Instruction       Interpretation
04:DC94   8   8   PLP               ; Restore P first.
```

### 04:DC95

Refusal return.

```asm
; Source    M   X   Instruction       Interpretation
04:DC95   8   8   SEC               ; Set C. The caller checks no other flag.
04:DC96   8   8   RTL
```

### 00:B51C

Beginning of the scheduled task.

```asm
; Source    M   X   Instruction       Interpretation
00:B51C   8   8   REP #$20
00:B51E  16   8   SEP #$10
00:B520  16   8   STZ $F9
00:B522  16   8   LDY $F2           ; Read the shared selector when the task actually starts.
00:B524  16   8   LDA $F3C3,Y       ; The eight ordinary selectors address words at $06:F45D through $06:F46B.
00:B527  16   8   STA $F3           ; Later changes to $F2 before this load can change the task result.
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-0384b1.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-event-11.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `XSharp/Engine/PlayerArmor.cs`
- `XSharp/Engine/Players/X3ArmorCapsuleOverlayControl.cs`
- `XSharp/Engine/NativePauseMenu.cs`

## Open questions

- Regression. Test all fifteen stage indexes with and without the override and with nonzero checkpoint. Distinguish early bypass, directory zero and successful installation. Verify the stage-seven callback re-enters with player D, the two counter increments, and the stage $0B checkpoint-three exception.
- X3ArmorCapsuleOverlayControl associates upgrade zero with the helmet, while NativePauseMenu translates helmet ownership to bit three. PlayerArmor updates equipment and helmet recovery on installation. These paths alone do not establish the forced return into action $78 with its independent map latch.
- The stage-zero override result is an isolated service input. It is excluded from the subsequent eight-stage marker review. The initial producer, transfer completion and later writes to the shared selector need a scheduler trace.
