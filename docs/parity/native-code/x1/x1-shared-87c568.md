# X1 — Sky Claw escape ends placement while the claim remains

X1 USA v1.0, $87:C568 at headerless file offset $03C568. New input on fifteen successive carry visits starts a thirty-visit recovery. The escape visit still places the player. During recovery the player can move independently while the claim remains set. Release at expiry allows a second capture.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$03 | 1 | Recovery subphase. | `87:C568`, `87:C5A9` |
| Actor direct page | +$33 | 1 | Shared time limit and recovery countdown. | `87:C549`, `87:C56C`, `87:C59C` |
| Actor direct page | +$36 | 1 | Struggle count. | `87:C562` |
| Actor direct page | +$37 | 1 | Anchor low byte. | `87:C5A5` |
| Low WRAM | $0BE2 | 2 | New input bits. | `80:E590`, `87:C55A`, `87:C55D` |
| Low WRAM | $0C26 | 1 | Claim, bit zero. | `87:C5A2` |
| Low WRAM | $0BD3 | 1 | Side contact bits. | `87:C578` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C575` | `07 8F 84` | encoded | `84:8F07` | `87:C574` | Select recovery sequence. |
| `87:C580` | `FF C5` | `87` | `87:C5FF` | `87:C57F` | Step. |
| `87:C583` | `DD C6` | `87` | `87:C6DD` | `87:C582` | Bound. |
| `87:C586` | `B1 C6` | `87` | `87:C6B1` | `87:C585` | Place. |
| `87:C5AC` | `EA 8E 84` | encoded | `84:8EEA` | `87:C5AB` | Advance. |
| `81:854F` | `07 8F 84` | encoded | `84:8F07` | `81:854E` | Fall sequence. |
| `81:8568` | `65 96` | `81` | `81:9665` | `81:8567` | Landing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:E585

Build the two-byte edge mask.

```asm
; Source    M   X   Instruction       Interpretation
80:E585   8   8   REP #$20
80:E587  16   8   LDA $0BE0
80:E58A  16   8   EOR #$FFFF
80:E58D  16   8   AND $0BDE         ; Keep only currently held bits absent last time.
80:E590  16   8   STA $0BE2         ; One edge word per scheduler visit.
80:E593  16   8   SEP #$20
80:E595   8   8   RTS
```

### 87:C533

Flash interval and carry timer.

```asm
; Source    M   X   Instruction       Interpretation
87:C533   8   8   DEC $34
87:C535   8   8   BNE $87:C549
87:C537   8   8   LDA #$0E
87:C539   8   8   TRB $11           ; Clear selected body flags only on expiry.
87:C53B   8   8   LDA $35
87:C53D   8   8   STA $34
87:C53F   8   8   DEC $35
87:C541   8   8   LDA $35
87:C543   8   8   CMP #$01
87:C545   8   8   BNE $87:C549
87:C547   8   8   INC $35           ; Keep a minimum period of two.
87:C549   8   8   DEC $33           ; Count down before considering input.
87:C54B   8   8   BNE $87:C55A      ; A timeout takes priority.
```

### 87:C55A

A nonempty edge word consumes exactly one struggle point.

```asm
; Source    M   X   Instruction       Interpretation
87:C55A   8   8   LDA $0BE2
87:C55D   8   8   ORA $0BE3         ; Combine the two bytes.
87:C560   8   8   BEQ $87:C578
87:C562   8   8   DEC $36           ; Only one decrement even for two simultaneous edges.
87:C564   8   8   BNE $87:C578
87:C566   8   8   LDA #$08
87:C568   8   8   STA $03           ; Subphase eight on the fifteenth event.
87:C56A   8   8   LDA #$1E
87:C56C   8   8   STA $33           ; Recovery starts at thirty.
87:C56E   8   8   LDA #$02
87:C570   8   8   STA $26           ; Restore damage two.
87:C572   8   8   LDA #$01
87:C574   8   8   JSL $848F07
87:C578   8   8   LDA $0BD3
87:C57B   8   8   BIT #$03
87:C57D   8   8   BNE $87:C54D      ; No side block in this route.
87:C57F   8   8   JSR $C5FF
87:C582   8   8   JSR $C6DD
87:C585   8   8   JMP $C6B1         ; Still place after advancing and checking the bounds.
```

### 87:C59C

Recovery counts down without placement.

```asm
; Source    M   X   Instruction       Interpretation
87:C59C   8   8   DEC $33
87:C59E   8   8   BNE $87:C5AB
87:C5A0   8   8   LDA #$01
87:C5A2   8   8   TRB $0C26         ; Clear the player claim on the thirtieth visit.
87:C5A5   8   8   TRB $37           ; The initially odd anchor is now 430.
87:C5A7   8   8   STZ $02
87:C5A9   8   8   STZ $03           ; Reset the nested patrol phase.
87:C5AB   8   8   JSL $848EEA       ; Advance only the body sequence.
87:C5AF   8   8   RTS
```

### 81:8542

Conditional player fall-entry suffix.

```asm
; Source    M   X   Instruction       Interpretation
81:8542   8   8   LDA #$02
81:8544   8   8   STA $03           ; Enter ongoing fall processing.
81:8546   8   8   JSR $992A
81:8549   8   8   LDA #$04
81:854B   8   8   CLC
81:854C   8   8   ADC $6F
81:854E   8   8   JSL $848F07       ; Select the fall sequence.
81:8552   8   8   LDA $59
81:8554   8   8   BNE $81:855C
81:8556   8   8   LDA $3B
81:8558   8   8   BIT #$40
81:855A   8   8   BEQ $81:8561
```

### 81:8561

Support flag.

```asm
; Source    M   X   Instruction       Interpretation
81:8561   8   8   LDA $5E
81:8563   8   8   BIT #$04
81:8565   8   8   BEQ $81:856D      ; Airborne until support is detected.
81:8567   8   8   JSR $9665         ; Ground transition on visit 556.
81:856A   8   8   JMP $85F6
```

### 81:856D

Airborne continuation.

```asm
; Source    M   X   Instruction       Interpretation
81:856D   8   8   LDA $3B
81:856F   8   8   BIT #$80
81:8571   8   8   BEQ $81:85B4      ; No new jump edge on the release path.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-sky-claw.md`
- `docs/parity/native-code/x1/x1-shared-87c6b1.md`
- `docs/parity/native-code/x1/x1-shared-87c646.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `XSharpShared/Engine/Enemies/X1/X1SkyClawControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SkyClaw.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/X1SkyClawControlTests.cs`
- `tools/parity/test_x1_sky_claw_capture.py`

## Open questions

- Stage 05, checkpoint zero. Use the original foreground, scanner, READY sequence and separate player windows from test_x1_chameleon_axemax. Supply right on visits 175 through 383, then release. No position, enemy, facing or capture setup. The action and suffix share WRAM. The intervening cartridge check, external feedback, interrupts, device services and presentation are outside the probes. Visit numbers count scheduler calls.
- After each actual overlap at $84:9B25 stop before $84:9D07. Independently enter $84:9D23 with the same WRAM and live CPU return stack. No device readback or counter update is supplied. From an initial zero, even two increments in either route leave the sign clear. In the later calls the probe checks that only $80:9A75 reads $1F9F and the nonnegative branch is taken. Subsequent results are conditional on these suffixes.
- Alternate directions every visit with jump held from 529. Also fire on 529 and 538. The first counted event occurs at 531. On separate visit-538 continuations, holding left alone with jump keeps eight points. Adding shot or changing to right or both reduces the count to seven. Holding each resulting input for one more visit leaves its count unchanged.
- Visit 545 enters recovery before placing the player at (420,1666). If jump and alternating directions continue, the next six player Y values are 1665, 1664, 1664, 1664, 1663 and 1664. X alternates between 421 and 420. The body remains at (414,1650) and $0C26 is one. No fall-entry continuation is needed for these six visits.
- The ordinary fall-entry prefix stops at $81:8526. The independent continuation starts at $81:8542 with the action return still on the stack. No external bookkeeping between the two entries is modeled. With no input from 546 onward the player is back at Y 1679 on 555. The claim clears at 575. Patrol restarts on 576. Visit 581 reaches another actual mouth overlap with the body at (419,1652).
- A05 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. Carry also stops placement during recovery and calls Release at expiry. Player.TryCapture sets Static and UpdateCapturedControl handles the owned state separately. SkyClaw.ReleasePlayer requests falling. Compare the six independent movement samples and grounded state before expiry in a managed run. Side collision and forced release remain open.
