# X1 — Intro rescue, first-hit latch and passenger handoff to the second shot

X1 USA v1.0, $83:CFE1 at headerless file offset $01CFE1. An accepted hit from weapon $1C starts the passenger rescue only with bit six clear at +$10. Allocation of a fragment precedes the burst and the ordinary flash. The first weapon overlap enters action $1C. In that action the decision to escape uses the ally's +$3B bit zero rather than a second hit. The frame 1935 signal survives even if the second request cannot reserve a weapon slot in a separate full-pool probe.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $52 at $AF:C600 | +$001C | 2 | Selector $0E. Add the word to the group base for $AF:C720. Initial duration 6, marker $00 and image $28. | `83:D52C`, `83:D53D` |
| Group $52 at $AF:C600 | +$0012 | 2 | Selector $09. Add the word to the group base for $AF:C6F6. Initial duration 8, marker $80 and image $1B. | `83:D52C`, `83:D53D` |
| D = passenger | +$02 | 1 | Action byte. | `83:CFB4` |
| D = passenger | +$03 | 1 | Action substate. | `83:D50D`, `83:D516`, `83:D523`, `83:D537` |
| D = passenger | +$05 | 2 | Integer X. | `83:D7C8`, `83:D7EF` |
| D = passenger | +$08 | 2 | Integer Y. | `83:D7CD`, `83:D7F7` |
| D = passenger | +$0A | 1 | Actor lookup key. | `83:D548`, `83:D550` |
| D = passenger | +$0F | 1 | Negative marker ends the recoil pose. | `83:D531` |
| D = passenger | +$10 | 1 | Bit six prevents another rescue. | `83:CFDD`, `83:CFE3` |
| D = passenger | +$30 | 1 | Hold flag. | `83:D539` |
| D = passenger | +$33 | 1 | Facing and presentation bits. | `83:D7BF` |
| X16 = small slot | +$0A | 2 | Effect ID $2B and initial parameter $14. | `83:D7B7`, `83:D7BC` |
| X16 = small slot | +$0C | 2 | Bounce threshold. | `83:D7E7` |
| X16 = small slot | +$11 | 1 | Presentation flags. | `83:D7C3` |
| X16 = small slot | +$1A | 2 | Signed X rate. | `83:D7D5` |
| X16 = small slot | +$1C | 2 | Signed upward rate. | `83:D7DB` |
| X16 = small slot | +$1E | 2 | Y and X acceleration bytes. | `83:D7E1` |
| X16 = first actor lookup result | +$3B | 1 | Bit zero indicates that the ally requested a shot. | `83:D557` |
| Low WRAM | $1F1D | 1 | Accepted weapon ID. | `83:CFD6` |
| Low WRAM | $1F3B | 1 | Carrier signal. | `83:CFF0` |
| Low WRAM | $0000 | 2 | Burst X or later the actor pointer. | `83:D7F4`, `83:D554` |
| Low WRAM | $0002 | 2 | Burst Y. | `83:D7FD` |
| Low WRAM | $0004 | 2 | Burst parameters. | `83:D803` |
| Low WRAM | $0BAA | 1 | Player action. | `84:A04F` |
| Low WRAM | $0BAB | 1 | Player substate. | `84:A052` |
| Low WRAM | $0BD8 | 1 | Player phase mirror. | `84:A055` |
| Low WRAM | $0C16 | 1 | Player phase mirror. | `84:A058` |
| Low WRAM | $0C2F | 1 | Body contact suppression. | `84:A05D` |
| Low WRAM | $0C11 | 1 | Player facing. | `83:D527` |
| Low WRAM | $1F2C | 1 | Window busy sign. | `83:D506` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:D056` | `26 D4` | `83` | `83:D426` | `83:CFB6` | Action $1A. Grip and wait. |
| `83:D058` | `13 D5` | `83` | `83:D513` | `83:CFB6` | Action $1C. First-shot recoil and hold. |
| `83:D05A` | `65 D5` | `83` | `83:D565` | `83:CFB6` | Action $1E. Begin escape. |
| `83:CFE6` | `AC D7` | `83` | `83:D7AC` | `83:CFE5` | Ask for fragment $2B/$14. |
| `83:CFE9` | `ED D7` | `83` | `83:D7ED` | `83:CFE8` | Ask for the burst second. |
| `83:CFEE` | `F1 86` | `83` | `83:86F1` | `83:CFED` | Commit action $1C, substate zero. |
| `83:CFF4` | `4D A0 84` | encoded | `84:A04D` | `83:CFF3` | Player action $2E and body-contact suppression. Continue at the existing recoil and flash path. |
| `83:D039` | `BE 91 84` | encoded | `84:91BE` | `83:D038` | Tail-call terrain resolution even when player contact is suppressed. |
| `83:D7AD` | `D3 82 82` | encoded | `82:82D3` | `83:D7AC` | Find one of 31 small slots. X16 on return and Z set on success. |
| `83:D807` | `62 A4 84` | encoded | `84:A462` | `83:D806` | Attempt the second allocation. With space the probe stops at $84:A46D. |
| `83:D510` | `8A D7` | `83` | `83:D78A` | `83:D50F` | Try to allocate actor $33 once. |
| `83:D514` | `0D D8` | `83` | `83:D80D` | `83:D513` | Try $09/$80 on low clock bits zero in x1-pool-f3cf-2d. |
| `83:D52D` | `07 8F 84` | encoded | `84:8F07` | `83:D52C` | Start selector $0E and retain its full first duration. |
| `83:D53E` | `07 8F 84` | encoded | `84:8F07` | `83:D53D` | Install selector nine. |
| `83:D542` | `EA 8E 84` | encoded | `84:8EEA` | `83:D541` | Spend one pose count. |
| `83:D54B` | `D0 A1 84` | encoded | `84:A1D0` | `83:D54A` | Collect matches as low-WRAM pointers. |
| `83:D562` | `F1 86` | `83` | `83:86F1` | `83:D561` | Commit action $1E without another collision. |
| `83:D51B` | `21 D5` | `83` | `83:D521` | `83:D518` | Offset $00. Start. |
| `83:D51D` | `31 D5` | `83` | `83:D531` | `83:D518` | Offset $02. Wait for pose end. |
| `83:D51F` | `46 D5` | `83` | `83:D546` | `83:D518` | Offset $04. Test the ally. |
| `AF:A0F6` | `00 C6 AF` | encoded | `AF:C600` | `83:D52C` | Group $52. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:CFB4

Actor $32 in x1-actor-scrap. M8/X8, DBR $86, binary mode and D at the passenger. Return to visibility, weapon contact, recoil, body checks and terrain.

```asm
; Source    M   X   Instruction       Interpretation
83:CFB4   8   8   LDX $02           ; Even action byte. X is a byte offset.
83:CFB6   8   8   JSR ($D03C,X)     ; Short call within this program bank.
```

### 83:CFD6

After weapon contact in x1-actor-scrap, including the HP correction on a negative result. M8/X8 and DBR $86. Branching to $83:CFF7 retains the ordinary hit path.

```asm
; Source    M   X   Instruction       Interpretation
83:CFD6   8   8   LDA $1F1D         ; Read accepted weapon ID.
83:CFD9   8   8   CMP #$1C          ; Rescue shot only.
83:CFDB   8   8   BNE $83:CFF7
83:CFDD   8   8   BIT $10           ; BIT copies +$10 bit six into V.
83:CFDF   8   8   BVS $83:CFF7      ; Already latched. Do not request another rescue.
83:CFE1   8   8   LDA #$40
83:CFE3   8   8   TSB $10           ; Set the latch before trying the effect pool.
83:CFE5   8   8   JSR $D7AC         ; Ask for fragment $2B/$14.
83:CFE8   8   8   JSR $D7ED         ; Ask for the burst second.
83:CFEB   8   8   LDA #$1C
83:CFED   8   8   JSR $86F1         ; Commit action $1C, substate zero.
83:CFF0   8   8   INC $1F3B         ; Raise the carrier signal by incrementing it.
83:CFF3   8   8   JSL $84A04D       ; Player action $2E and body-contact suppression. Continue at the existing recoil and flash path.
```

### 83:D038

After the hit and optional body checks in x1-actor-scrap.

```asm
; Source    M   X   Instruction       Interpretation
83:D038   8   8   JML $8491BE       ; Tail-call terrain resolution even when player contact is suppressed.
```

### 83:D7AC

Fragment allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:D7AC   8   8   JSL $8282D3       ; Find one of 31 small slots. X16 on return and Z set on success.
```

### 83:D7B0

Initialize a fragment before any burst reservation.

```asm
; Source    M   X   Instruction       Interpretation
83:D7B0   8  16   BNE $83:D7EA      ; Exhaustion skips every store.
83:D7B2   8  16   INC $0000,X       ; Claim the leading byte.
83:D7B5   8  16   LDA #$2B
83:D7B7   8  16   STA $000A,X       ; Set ID.
83:D7BA   8  16   LDA #$14
83:D7BC   8  16   STA $000B,X       ; Initial variant.
83:D7BF   8  16   LDA $33
83:D7C1   8  16   ORA #$30          ; Combine facing with $30.
83:D7C3   8  16   STA $0011,X
83:D7C6   8  16   REP #$20
83:D7C8  16  16   LDA $05
83:D7CA  16  16   STA $0005,X       ; Integer X only.
83:D7CD  16  16   LDA $08
83:D7CF  16  16   STA $0008,X       ; Integer Y only.
83:D7D2  16  16   LDA #$FF00
83:D7D5  16  16   STA $001A,X       ; Left 256 subpixels.
83:D7D8  16  16   LDA #$0300
83:D7DB  16  16   STA $001C,X       ; Up 768.
83:D7DE  16  16   LDA #$0030
83:D7E1  16  16   STA $001E,X       ; Vertical decrement 48, horizontal decrement zero.
83:D7E4  16  16   LDA #$01BC
83:D7E7  16  16   STA $000C,X       ; Write Y threshold 444.
```

### 83:D7EA

Failure arrives with M8 and success with M16. The first instruction normalizes both widths.

```asm
; Source    M   X   Instruction       Interpretation
83:D7EA  16  16   SEP #$30          ; Return M8/X8.
83:D7EC   8   8   RTS
```

### 83:D7ED

Independent burst request. A full pool fails before the device path.

```asm
; Source    M   X   Instruction       Interpretation
83:D7ED   8   8   REP #$21          ; Widen A and clear C.
83:D7EF  16   8   LDA $05
83:D7F1  16   8   ADC #$FFED        ; Subtract 19 from integer X.
83:D7F4  16   8   STA $0000
83:D7F7  16   8   LDA $08
83:D7F9  16   8   CLC
83:D7FA  16   8   ADC #$FFF4        ; Subtract 12 from integer Y.
83:D7FD  16   8   STA $0002
83:D800  16   8   LDA #$0508
83:D803  16   8   STA $0004         ; Write the two parameter bytes.
83:D806  16   8   JSL $84A462       ; Attempt the second allocation. With space the probe stops at $84:A46D.
83:D80A  16   8   SEP #$20          ; Normalize A after a returning call.
83:D80C   8   8   RTS
```

### 84:A04D

Player handoff. The caller still owns D, so all stores use absolute addresses.

```asm
; Source    M   X   Instruction       Interpretation
84:A04D   8   8   LDA #$2E
84:A04F   8   8   STA $0BAA         ; Player phase.
84:A052   8   8   STZ $0BAB         ; Reset player step.
84:A055   8   8   STA $0BD8         ; Mirror phase.
84:A058   8   8   STA $0C16         ; Second phase mirror.
84:A05B   8   8   LDA #$01
84:A05D   8   8   TSB $0C2F         ; Disable the later actor body check via bit zero.
84:A060   8   8   RTL
```

### 83:D506

Pre-hit waiting action $1A in x1-actor-scrap-robo. The last entry of the $83:D42B step table points to the RTS itself.

```asm
; Source    M   X   Instruction       Interpretation
83:D506   8   8   LDA $1F2C
83:D509   8   8   BMI $83:D512      ; The panel busy sign still blocks ally allocation.
83:D50B   8   8   LDA #$0A
83:D50D   8   8   STA $03           ; Advance before the request.
83:D50F   8   8   JSR $D78A         ; Try to allocate actor $33 once.
83:D512   8   8   RTS               ; The idle return is distinct from the following $1C action.
```

### 83:D513

Action $1C. Keep the smoke attempt before every substate.

```asm
; Source    M   X   Instruction       Interpretation
83:D513   8   8   JSR $D80D         ; Try $09/$80 on low clock bits zero in x1-pool-f3cf-2d.
83:D516   8   8   LDX $03           ; Read even substate.
83:D518   8   8   JMP ($D51B,X)     ; Jump through one of three local words.
```

### 83:D521

First active visit after the hit.

```asm
; Source    M   X   Instruction       Interpretation
83:D521   8   8   LDA #$02
83:D523   8   8   STA $03           ; Select marker wait.
83:D525   8   8   LDA #$40
83:D527   8   8   STA $0C11         ; Player facing.
83:D52A   8   8   LDA #$0E
83:D52C   8   8   JSL $848F07       ; Start selector $0E and retain its full first duration.
83:D530   8   8   RTS
```

### 83:D531

React to the previous marker, advance even when switching poses.

```asm
; Source    M   X   Instruction       Interpretation
83:D531   8   8   LDA $0F
83:D533   8   8   BPL $83:D541      ; N clear keeps selector $0E.
83:D535   8   8   LDA #$04
83:D537   8   8   STA $03           ; Select ally wait.
83:D539   8   8   STA $30           ; Latch four.
83:D53B   8   8   LDA #$09
83:D53D   8   8   JSL $848F07       ; Install selector nine.
83:D541   8   8   JSL $848EEA       ; Spend one pose count.
83:D545   8   8   RTS
```

### 83:D546

Find the firing ally. $84:A1D0 compares against the caller's ID. It can write the caller itself as a temporary match.

```asm
; Source    M   X   Instruction       Interpretation
83:D546   8   8   LDA #$33
83:D548   8   8   STA $0A           ; Temporarily search for actor $33.
83:D54A   8   8   JSL $84A1D0       ; Collect matches as low-WRAM pointers.
83:D54E   8   8   LDA #$32
83:D550   8   8   STA $0A           ; Restore ID $32 before using the result.
83:D552   8   8   REP #$10
83:D554   8  16   LDX $0000         ; Take only the first word without testing the count.
83:D557   8  16   LDA $003B,X       ; Read the matched record's signal.
83:D55A   8  16   SEP #$10
83:D55C   8   8   LSR A             ; Bit zero becomes C.
83:D55D   8   8   BCC $83:D564      ; Clear keeps waiting.
83:D55F   8   8   LDA #$1E
83:D561   8   8   JMP $86F1         ; Commit action $1E without another collision.
```

### 83:D564

No new shot.

```asm
; Source    M   X   Instruction       Interpretation
83:D564   8   8   RTS               ; Keep substate four.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-scrap.md`
- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-shared-83cbb2.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-2d.md`
- `docs/parity/native-code/x1/x1-shared-84a026.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.Tests/IntroRoadAttackerTests.cs`
- `tools/parity/native_layouts.py`
- `docs/parity/x1-intro/rescue.csv`
- `docs/parity/x1-intro/encounter-camera.csv`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescueMotion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescue.cs`
- `tools/parity/test_x1_bank83_riders.py`

## Open questions

- Regression case. A right-facing $86:C046 shot overlaps left-facing $86:CF3B for integer offsets X -32 through 22 and Y -47 through 43 inclusive. One pixel beyond fails. Weapon one or a set latch still applies ordinary damage. With 16 HP, the 16-point strike restores 48 HP and the recoil baseline becomes 64. With one free effect record the fragment wins. Two available reach the burst boundary before the phase change.
- The coupled rescue fixture supplies a full effect pool through impact. At frame 1547 HP changes from $7D to $ED, then $6D next visit. The initial signed impulse is 1792 and the first displacement is 1728 subpixels. Holding begins in substate four. Frame 1935 issues the next request after the passenger. Its following visit selects escape without taking more damage. All eight passenger motion, action and pose fields agree across 698 distinct clock runs, including the first sample. Player coordinates, pan and the returning clamp allocation are supplied externally.
- IntroRescueMotion.Advance uses inclusive boxes, a 16-point hit and a second-charge timer. IntroArmorCombat.Hit caps impulse magnitude at seven pixels. The native ally sets the shot signal even if the weapon pool is full. The isolated hold test observes action $1E under that condition. IntroRescueShot.Launch can return null, but the checked caller still advances the independent motion controller. The second request may cause escape without a visible managed projectile as well. Test the first request separately because it requires acknowledgment. The carrier, player simulation, free-pool burst completion and other revisions remain outside this test.
