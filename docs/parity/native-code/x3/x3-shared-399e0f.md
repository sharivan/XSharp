# X3 — Blast Hornet tests the previous weapon box, then the lower and upper player boxes

$39:9E0F (headerless file offset $1C9E0F). The ordinary active pass at $39:9DF6 executes the action first, then checks the previous descriptor against weapons. If play continues without a positive or negative damage result and HP remains, selector four runs two target checks. All other selectors run one. DBR=$06, D at the boss, M8 X8 at the outer calls. The transition probe starts with the pullback marker already set. The contact-only probes supply the pose, visibility and current positions.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Boss | +$0B | 1 | Current pose selector, compared to four without masking. | `39:9E0F`, `39:9F22` |
| Boss | +$20 | 2 | Descriptor in bank six. The player selector writes low then high bytes separately. | `39:9D11`, `39:9E17`, `39:9E1B`, `39:9E23`, `39:9E27`, `39:9E2D`, `39:9E31`, `04:CC95` |
| Boss | +$26 | 1 | Contact damage selected by the current action. | `39:9CD7`, `04:CD6E`, `04:CE8F` |
| Low WRAM | $0A62 | 1 | Player inhibition, also redirects subsequent target checks. | `04:CB43`, `04:CD77` |
| Low WRAM | $0CF8 | 1 | Vehicle inhibition after an accepted hit. | `04:CB5E`, `04:CE93` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `39:9D0F` | `C7 EA` | `06` | `06:EAC7` | `39:9D0E` | Original body descriptor in bank six. |
| `39:9E7A` | `C8 9E` | `39` | `39:9EC8` | `39:9E00` | Action four, dive and pullback. |
| `39:9E04` | `74 CB 04` | encoded | `04:CB74` | `39:9E03` | Previous descriptor against weapons. |
| `39:9E1E` | `31 CB 04` | encoded | `04:CB31` | `39:9E1D` | Lower check. |
| `39:9E34` | `31 CB 04` | encoded | `04:CB31` | `39:9E33` | Final check. |
| `39:9F25` | `67 B9 04` | encoded | `04:B967` | `39:9F24` | Flight pose. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Player overlap. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | Player response. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Vehicle overlap. |
| `04:CB6D` | `8F CE` | `04` | `04:CE8F` | `04:CB6C` | Vehicle response. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:EAC7` | `036AC7` | `04:CCCE`, `04:CC9C`, `04:CCA7` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 60103. Single box at (0,0), half-extents (14,24). |
| `06:EAD1` | `036AD1` | `04:CCCE`, `04:CC9C`, `04:CCA7` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 60113. Upper box at (2,-6), half-extents (18,18). |
| `06:EADB` | `036ADB` | `04:CCCE`, `04:CC9C`, `04:CCA7` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 60123. Lower box at (2,22), half-extents (10,14). |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 39:9CD5

Initial contact values.

```asm
; Source    M   X   Instruction       Interpretation
39:9CD5   8   8   LDA #$03
39:9CD7   8   8   STA $26           ; Initial body damage is three. Later actions can change it.
39:9CD9   8   8   STZ $27
39:9CDB   8   8   STZ $37
39:9CDD   8   8   LDA #$01
39:9CDF   8   8   STA $2F           ; Set the exclusion checked against weapon ID $12.
```

### 39:9D0E

Prior descriptor.

```asm
; Source    M   X   Instruction       Interpretation
39:9D0E  16   8   LDA #$EAC7        ; Begin with the single centered record and publish the HP owner.
39:9D11  16   8   STA $20
39:9D13  16   8   TDC
39:9D14  16   8   STA $1F1F
39:9D17  16   8   SEP #$20
```

### 39:9DF6

Action before combat.

```asm
; Source    M   X   Instruction       Interpretation
39:9DF6   8   8   JSL $04D8D5
39:9DFA   8   8   JSL $02DF64
39:9DFE   8   8   LDX $02
39:9E00   8   8   JSR ($9E76,X)     ; The pullback completion can change the current pose without changing +$20.
39:9E03   8   8   JSL $04CB74       ; Read the retained descriptor against the weapon pool.
39:9E07   8   8   BMI $39:9E4D      ; Negative transfers to defeat.
39:9E09   8   8   BNE $39:9E39      ; Positive installs the flash timer, bypassing the entire descriptor rewrite.
39:9E0B   8   8   LDA $27
39:9E0D   8   8   BEQ $39:9E4D      ; No HP also bypasses player contact.
```

### 39:9E0F

Two target checks only for selector four.

```asm
; Source    M   X   Instruction       Interpretation
39:9E0F   8   8   LDA $0B
39:9E11   8   8   CMP #$04
39:9E13   8   8   BNE $39:9E2B      ; All other values choose the single box.
39:9E15   8   8   LDA #$DB
39:9E17   8   8   STA $20
39:9E19   8   8   LDA #$EA
39:9E1B   8   8   STA $21           ; Install $06:EADB, the lower tip.
39:9E1D   8   8   JSL $04CB31       ; The first response is allowed to update player or vehicle state.
39:9E21   8   8   LDA #$D1          ; The return value is ignored. Always replace the pointer with the upper part.
39:9E23   8   8   STA $20
39:9E25   8   8   LDA #$EA
39:9E27   8   8   STA $21
39:9E29   8   8   BRA $39:9E33      ; Join the ordinary final check at $39:9E33.
```

### 39:9E2B

Single box or final upper check.

```asm
; Source    M   X   Instruction       Interpretation
39:9E2B   8   8   LDA #$C7          ; The single path selects $06:EAC7.
39:9E2D   8   8   STA $20
39:9E2F   8   8   LDA #$EA
39:9E31   8   8   STA $21
39:9E33   8   8   JSL $04CB31       ; Retain the selected box even if contact misses. The next active weapon scan uses this pointer.
39:9E37   8   8   BRA $39:9E5F      ; Publish mode, action and substate next.
```

### 39:9E39

Surviving weapon hit.

```asm
; Source    M   X   Instruction       Interpretation
39:9E39   8   8   LDA #$21
39:9E3B   8   8   JSL $018000
39:9E3F   8   8   LDA #$3C
39:9E41   8   8   STA $37           ; Set 60 before publication.
39:9E43   8   8   LDA #$01
39:9E45   8   8   STA $28           ; Install receiver one without writing the next player box.
39:9E47   8   8   LDA #$0E
39:9E49   8   8   TRB $11
39:9E4B   8   8   BRA $39:9E5F
```

### 39:9E5F

Publish and submit.

```asm
; Source    M   X   Instruction       Interpretation
39:9E5F   8   8   LDA $01
39:9E61   8   8   STA $1F54
39:9E64   8   8   LDA $02
39:9E66   8   8   STA $1F55
39:9E69   8   8   LDA $03
39:9E6B   8   8   STA $1F56
39:9E6E   8   8   JSL $02D636       ; Visibility submission follows both target checks. The contact probes stop immediately before this instruction.
39:9E72   8   8   JML $04B94A
```

### 39:9F1C

Pullback marker.

```asm
; Source    M   X   Instruction       Interpretation
39:9F1C   8   8   LDA $0F
39:9F1E   8   8   BPL $39:9F97
39:9F20   8   8   LDA #$04
39:9F22   8   8   STA $0B           ; Set pose four before installing the flight script.
39:9F24   8   8   JSL $04B967       ; The descriptor stays unchanged while the action finishes.
39:9F28   8   8   JSL $04BE35
```

### 04:CB31

Target service.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10          ; Widen indexes. An inactive HP byte returns through the common no-hit path.
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A
04:CB37   8  16   JMP $CBBF
```

### 04:CB3A

First target.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; Require prior submission.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; A nonzero global suppresses both targets.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; The first accepted player hit can redirect the next check to the vehicle.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59      ; A nonzero $0A60 also selects the vehicle.
04:CB4D   8  16   LDX #$09D8
04:CB50   8  16   JSL $04CC5C
04:CB54   8  16   BCC $04:CB6F
04:CB56   8  16   JMP $CD6A         ; Player damage increments $0A62 before returning.
```

### 04:CB59

Alternate target.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; Require a live fixed record.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F      ; The first vehicle hit sets this byte and blocks another.
04:CB63   8  16   LDX #$0CC8
04:CB66   8  16   JSL $04CC5C
04:CB6A   8  16   BCC $04:CB6F
04:CB6C   8  16   JMP $CE8F         ; Choose the actual mounted-body damage code.
```

### 04:CD6A

Admitted player hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CD6A   8  16   SEP #$20          ; A positive +$26 increments both inhibition bytes. The second increment changes the next target check.
04:CD6C   8  16   REP #$10
04:CD6E   8  16   LDA $26
04:CD70   8  16   BEQ $04:CD65
04:CD72   8  16   BMI $04:CD65
04:CD74   8  16   INC $0A08
04:CD77   8  16   INC $0A62
```

### 04:CE8F

Admitted vehicle hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CE8F   8  16   LDA $26           ; Increment the fixed record gate before computing the new kick.
04:CE91   8  16   BMI $04:CED9
04:CE93   8  16   INC $0CF8
04:CE96   8  16   LDA #$79
04:CE98   8  16   STA $0CEE
```

### 04:CC95

Body half-extents.

```asm
; Source    M   X   Instruction       Interpretation
04:CC95   8  16   LDX $20           ; Read the selected descriptor before changing D to zero.
04:CC97   8  16   PHD
04:CC98   8  16   PEA $0000
04:CC9B   8  16   PLD
04:CC9C   8  16   LDA $0002,X       ; Add the two horizontal half-extents as bytes.
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y
04:CCA3   8  16   STA $00
04:CCA5   8  16   STZ $01
04:CCA7   8  16   LDA $0003,X       ; Do the same for vertical reach.
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y
04:CCAE   8  16   STA $02
04:CCB0   8  16   STZ $03
04:CCB2   8  16   REP #$21
```

### 04:CCCE

Body centre.

```asm
; Source    M   X   Instruction       Interpretation
04:CCCE  16  16   LDA $0000,X       ; The first two bytes encode signed X and Y offsets.
04:CCD1  16  16   AND #$00FF
04:CCD4  16  16   BIT #$0080
04:CCD7  16  16   BEQ $04:CCDC
04:CCD9  16  16   ORA #$FF00
04:CCDC  16  16   BIT $08           ; Mirror the X offset if the body attribute has bit six set.
04:CCDE  16  16   BVC $04:CCE4
04:CCE0  16  16   EOR #$FFFF
04:CCE3  16  16   INC A
04:CCE4  16  16   ADC $0C
```

## Sources

- `docs/parity/native-code/x3/x3-blast-hornet.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-02df64.md`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/parity/native-code/x3/x3-pool-f527-1d.md`
- `XSharp.Bosses.X3/BlastHornet.cs`
- `XSharp.Bosses.X3/Controllers/BlastHornetContact.cs`
- `XSharp.Tests/X3BlastHornetContactTests.cs`

## Open questions

- Regression. test_x3_collision_dynamic.py checks 72 position and facing combinations with player descriptor $B404. For an unmirrored body and offsets relative to the boss, the single box accepts X=-20..20 and Y=-37..39. The split lower box accepts X=-14..18 and Y=-5..51. The upper box accepts X=-22..26 and Y=-37..27. Right facing negates the X bounds. A player overlapping both loses three HP once.
- With a supplied action-four step-four marker, the real handler selects pose four and the first weapon pass still misses an ID-zero test record at relative (21,0) using descriptor $B404. A second contact-only pass at the same positions hits the newly retained upper box, reducing the boss from 17 to 16, selecting receiver one and a 60-visit flash. No weapon movement or initialization is implied.
- XSharp. BlastHornet.ResolveContacts checks the old split flag before updating it and BlastHornetContact uses the same three shapes. The managed pass chooses a single victim. In a deliberately overlapping setup with a live fixed vehicle, a player hit on the lower box redirects the upper check to that vehicle through $0A62. Player and vehicle go from 16 and 32 to 13 and 29 respectively. When $0A60 starts set, only the vehicle loses three. Confirm encounter access and simultaneous occupancy before treating this as a gameplay difference.
