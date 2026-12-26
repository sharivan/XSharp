# X1 — Ride Armor double tap and button arbitration

X1 USA v1.0, $83:875B at headerless file offset $01875B. Two dash requests run consecutively before the vehicle action. The first stores an edge mask for 12 further opportunities. A match tests the action only after the edge test. The second helper at $83:879E (file $01879E) tests the Dash edge and the possibly changed action. A simultaneous valid double tap therefore wins. Release, boarding and ejection are covered by x1-ride-armor.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0E18 | +$01 | 3 | Primary, action and action-entry bytes. | `83:8016`, `83:8030`, `83:80E1`, `83:86F1`, `83:86F3` |
| D = $0E18 | +$0A | 1 | Masks $80 overheat, $40 mounted, $08 button mode, $02 recoil and $01 pending release. | `83:80CA`, `83:875B`, `83:8783`, `83:879E`, `83:87B3` |
| D = $0E18 | +$0C | 1 | Remaining unmatched opportunities before disarming. | `83:804C`, `83:8773`, `83:878A` |
| D = $0E18 | +$0D | 1 | Remembered pair of horizontal edge bits. | `83:804E`, `83:876D`, `83:8776` |
| D = $0E18 | +$10 | 1 | Armed when nonzero. | `83:804A`, `83:8763`, `83:876F`, `83:878E` |
| D = $0E18 | +$3A | 2 | Dash edge in low byte. Right and Left are bits zero and one of the high byte. | `83:800A`, `83:8767`, `83:8778`, `83:87A6` |
| Low WRAM | $0BE2 | 2 | Mapped player input edges. | `83:8007` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:8065` | `4C BB` | `86` | `86:BB4C` | `83:8064` | Empty descriptor. |
| `83:8028` | `2E 80` | `83` | `83:802E` | `83:8018` | Offset $00. Initialize. |
| `83:802A` | `6C 80` | `83` | `83:806C` | `83:8018` | Offset $02. Active. |
| `83:802C` | `00 86` | `83` | `83:8600` | `83:8018` | Offset $04. Retire. |
| `83:8111` | `88 81` | `83` | `83:8188` | `83:80E3` | Action $02. Standing. |
| `83:8113` | `DD 81` | `83` | `83:81DD` | `83:80E3` | Action $04. Walking. |
| `83:8119` | `D9 82` | `83` | `83:82D9` | `83:80E3` | Action $0A. Landing. |
| `83:811D` | `BB 83` | `83` | `83:83BB` | `83:80E3` | Action $0E. Dash. |
| `83:8125` | `0A 85` | `83` | `83:850A` | `83:80E3` | Action $16. Release. |
| `83:80D9` | `F1 86` | `83` | `83:86F1` | `83:80D8` | Action $16 falls outside the eligible three. |
| `83:80DC` | `5B 87` | `83` | `83:875B` | `83:80DB` | Tap detector first. |
| `83:80DF` | `9E 87` | `83` | `83:879E` | `83:80DE` | Button detector sees the result of the tap. |
| `83:877D` | `91 87` | `83` | `83:8791` | `83:877C` | Only a match tests action eligibility. |
| `83:8788` | `F1 86` | `83` | `83:86F1` | `83:8787` | Select $0E. A successful tap leaves the remaining countdown and original mask untouched. |
| `83:87AD` | `91 87` | `83` | `83:8791` | `83:87AC` | Check current action. |
| `83:87B8` | `F1 86` | `83` | `83:86F1` | `83:87B7` | Select $0E, leaving the tap detector armed if it was armed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:8000

Normal fixed-slot entry in x1-ride-armor. D = $0E18, DBR $86, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
83:8000   8   8   REP #$20
83:8002  16   8   LDA $0BDE
83:8005  16   8   STA $36           ; Latch the two held bytes.
83:8007  16   8   LDA $0BE2
83:800A  16   8   STA $3A           ; Latch both edge bytes for the whole visit.
83:800C  16   8   LDA $05
83:800E  16   8   STA $22
83:8010  16   8   LDA $08
83:8012  16   8   STA $24
83:8014  16   8   SEP #$20
83:8016   8   8   LDX $01
83:8018   8   8   JSR ($8028,X)     ; The primary byte offset two admits the two dash helpers.
```

### 83:802E

Primary offset zero initializes the fixed slot.

```asm
; Source    M   X   Instruction       Interpretation
83:802E   8   8   LDA #$02
83:8030   8   8   STA $01           ; Activate.
83:8032   8   8   LDA #$4A
83:8034   8   8   STA $16           ; Group $4A.
83:8036   8   8   STA $30
83:8038   8   8   LDA $7F8249
83:803C   8   8   STA $18
83:803E   8   8   LDA #$10
83:8040   8   8   STA $27           ; Health 16.
83:8042   8   8   LDA #$02
83:8044   8   8   STA $12
83:8046   8   8   STZ $2F
83:8048   8   8   STZ $0A           ; Clear the dash source along with other vehicle flags.
83:804A   8   8   STZ $10           ; Disarm the edge latch.
83:804C   8   8   STZ $0C           ; Reset tap countdown and remembered mask.
83:804E   8   8   STZ $0D
83:8050   8   8   STZ $2C           ; Clear the dash countdown.
83:8052   8   8   STZ $47
83:8054   8   8   STZ $32
83:8056   8   8   STZ $26
83:8058   8   8   STZ $3E
83:805A   8   8   STZ $0F
83:805C   8   8   STZ $1F
83:805E   8   8   LDA #$40
83:8060   8   8   STA $1E           ; Gravity $40.
83:8062   8   8   REP #$20
83:8064  16   8   LDA #$BB4C
83:8067  16   8   STA $20           ; Empty collision descriptor.
83:8069  16   8   SEP #$20
83:806B   8   8   RTS
```

### 83:80CA

After damage and cooldown, before the indexed action.

```asm
; Source    M   X   Instruction       Interpretation
83:80CA   8   8   LDA $0A
83:80CC   8   8   AND #$41
83:80CE   8   8   CMP #$41          ; Bits zero and six request release.
83:80D0   8   8   BNE $83:80DB
83:80D2   8   8   LDA #$01
83:80D4   8   8   TRB $0A
83:80D6   8   8   LDA #$16
83:80D8   8   8   JSR $86F1         ; Action $16 falls outside the eligible three.
83:80DB   8   8   JSR $875B         ; Tap detector first.
83:80DE   8   8   JSR $879E         ; Button detector sees the result of the tap.
83:80E1   8   8   LDX $02
83:80E3   8   8   JSR ($810F,X)     ; The new action can run immediately.
```

### 83:875A

Shared early return at the end of rider synchronization.

```asm
; Source    M   X   Instruction       Interpretation
83:875A   8   8   RTS               ; Both inhibited helpers land here.
```

### 83:875B

Disarmed or inhibited.

```asm
; Source    M   X   Instruction       Interpretation
83:875B   8   8   LDA $0A
83:875D   8   8   BMI $83:875A      ; An active overheat freezes all tap state.
83:875F   8   8   BIT #$02
83:8761   8   8   BNE $83:875A      ; So does a recoil override.
83:8763   8   8   LDX $10
83:8765   8   8   BNE $83:8776      ; A nonzero latch selects the second-edge path.
83:8767   8   8   LDA $3B
83:8769   8   8   AND #$03          ; New Right is one and Left two. Both may be remembered.
83:876B   8   8   BEQ $83:8775
83:876D   8   8   STA $0D           ; Remember the complete mask without checking the current action or mounted flag.
83:876F   8   8   INC $10           ; Arm.
83:8771   8   8   LDA #$0C
83:8773   8   8   STA $0C           ; Countdown 12. No decrement on the arming visit.
83:8775   8   8   RTS
```

### 83:8776

Armed.

```asm
; Source    M   X   Instruction       Interpretation
83:8776   8   8   LDA $0D
83:8778   8   8   BIT $3B           ; Require any common direction bit in the new edge mask.
83:877A   8   8   BEQ $83:878A
83:877C   8   8   JSR $8791         ; Only a match tests action eligibility.
83:877F   8   8   BNE $83:878A      ; A blocked action still spends one count.
83:8781   8   8   LDA #$08
83:8783   8   8   TRB $0A           ; Clear button mode.
83:8785   8   8   LDA #$0E
83:8787   8   8   JMP $86F1         ; Select $0E. A successful tap leaves the remaining countdown and original mask untouched.
```

### 83:878A

Ordinary miss.

```asm
; Source    M   X   Instruction       Interpretation
83:878A   8   8   DEC $0C           ; Consume one opportunity without replacing the stored direction.
83:878C   8   8   BNE $83:8790
83:878E   8   8   STZ $10           ; A miss with one remaining disarms. Old mask left stale.
83:8790   8   8   RTS
```

### 83:8791

Shared predicate.

```asm
; Source    M   X   Instruction       Interpretation
83:8791   8   8   LDA $02
83:8793   8   8   CMP #$02          ; Standing.
83:8795   8   8   BEQ $83:879D
83:8797   8   8   CMP #$04          ; Walking.
83:8799   8   8   BEQ $83:879D
83:879B   8   8   CMP #$0A          ; Landing.
83:879D   8   8   RTS               ; Z set exactly on $02, $04 or $0A. A low retains the action and C reflects the last CMP.
```

### 83:879E

Independent button edge.

```asm
; Source    M   X   Instruction       Interpretation
83:879E   8   8   LDA $0A
83:87A0   8   8   BMI $83:875A      ; Apply the same overheat gate.
83:87A2   8   8   BIT #$02
83:87A4   8   8   BNE $83:875A      ; Apply the same recoil gate.
83:87A6   8   8   LDA $3A
83:87A8   8   8   BIT #$80          ; Low edge byte bit seven.
83:87AA   8   8   BEQ $83:87BA
83:87AC   8   8   JSR $8791
83:87AF   8   8   BNE $83:87BA      ; The first helper may have replaced an eligible action by $0E.
83:87B1   8   8   LDA #$08
83:87B3   8   8   TSB $0A           ; Set button mode.
83:87B5   8   8   LDA #$0E
83:87B7   8   8   JMP $86F1         ; Select $0E, leaving the tap detector armed if it was armed.
```

### 83:87BA

Button miss.

```asm
; Source    M   X   Instruction       Interpretation
83:87BA   8   8   RTS               ; Unchanged action.
```

### 83:86F1

Existing vehicle transition helper.

```asm
; Source    M   X   Instruction       Interpretation
83:86F1   8   8   STA $02           ; Write action from low A.
83:86F3   8   8   STZ $03           ; Run entry code on dispatch. STA and STZ preserve flags.
83:86F5   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-19.md`
- `docs/parity/native-code/x1/x1-shared-83cd41.md`
- `XSharp.Objects.X1/RideArmorControl.cs`
- `XSharp.Objects.X1/RideArmor.cs`
- `XSharp.Tests/RideArmorTests.cs`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression case. Arm Right and spend 11 visits without a common edge. Right on visit 13 still wins. Delay it to visit 14 and the same edge only rearms. A nonmatching Left edge in between spends one visit without replacing Right. With one remaining, simultaneous Right and Dash selects direction mode. Test both inhibition bits without aging the countdown.
- RideArmorControl.Step checks Mounted and CanDash before arming, chooses one direction, replaces the remembered mask on every edge and decrements the timer even on the first edge. Its held tap expires one opportunity earlier. RideArmorTests.DoubleTapHasTwelveUpdateWindowAndDashEndsOnRelease checks the early and expired cases, leaving the boundary at 11 intervening misses untested.
- Confirm actual edge normalization when opposite directions overlap. The disarmed handler can record input even in an empty or airborne action. Measure which actions the scheduler supplies in live play. Inputs and action offsets are X1-specific.
