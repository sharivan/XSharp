# X1 — Airborne goo claims the player while the room seal is still active

X1 USA v1.0, $83:A94F at headerless file offset $01A94F. A zero-damage overlap reaches the projectile's success arm in the contact suffix. Its airborne byte selects attachment before the weapon and terrain passes. Preserve the prior floor flag and both fractions through the transition to grounded hold.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Goo action. | `83:A934`, `83:86F1` |
| Actor direct page | +$03 | 1 | Substate. | `83:86F3`, `83:A987`, `83:A9A9`, `83:AAB5` |
| Actor direct page | +$2F | 1 | Airborne byte. | `83:A949`, `83:A98D`, `83:A9AF`, `83:A9BB`, `83:AAE5` |
| Actor direct page | +$2B | 1 | Existing terrain flags. | `83:A9B5`, `83:AADF` |
| Actor direct page | +$34 | 1 | Claim latch. | `83:A939`, `83:A945` |
| Actor direct page | +$26 | 1 | Damage. | `84:9D23` |
| Actor direct page | +$1C | 2 | Signed vertical rate. | `83:A9B1`, `83:AABF`, `83:AB4F`, `83:AB53` |
| Low WRAM | $0BAD | 2 | Player integer X. | `83:AAC1` |
| Low WRAM | $0BB0 | 2 | Player integer Y. | `83:AAC6` |
| Low WRAM | $0BD4 | 1 | Player status for the next pass. | `83:AADC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:A975` | `87 A9` | `83` | `83:A987` | `83:A936` | Launch. |
| `83:A977` | `A9 A9` | `83` | `83:A9A9` | `83:A936` | Descent. |
| `83:A979` | `D0 A9` | `83` | `83:A9D0` | `83:A936` | Wall response. |
| `83:A97B` | `F0 A9` | `83` | `83:A9F0` | `83:A936` | Landing. |
| `83:A97D` | `22 AA` | `83` | `83:AA22` | `83:A936` | Settling. |
| `83:A97F` | `3C AA` | `83` | `83:AA3C` | `83:A936` | Stationary. |
| `83:A981` | `6A AA` | `83` | `83:AA6A` | `83:A936` | Grounded capture. |
| `83:A983` | `B5 AA` | `83` | `83:AAB5` | `83:A936` | Airborne capture. |
| `83:A985` | `F6 AA` | `83` | `83:AAF6` | `83:A936` | Burst. |
| `83:A92A` | `6E 80 82` | encoded | `82:806E` | `83:A929` | Position check. |
| `83:A93E` | `03 9B 84` | encoded | `84:9B03` | `83:A93D` | Player overlap. |
| `83:A950` | `F1 86` | `83` | `83:86F1` | `83:A94F` | Action store. |
| `83:A953` | `43 9B 84` | encoded | `84:9B43` | `83:A952` | Weapon overlap. |
| `83:A96E` | `B4 80 82` | encoded | `82:80B4` | `83:A96D` | Submission. |
| `83:A972` | `BE 91 84` | encoded | `84:91BE` | `83:A971` | Terrain tail. |
| `83:A99C` | `F1 86` | `83` | `83:86F1` | `83:A99B` | Enter descent. |
| `83:A99F` | `74 81 82` | encoded | `82:8174` | `83:A99E` | Gravity and motion. |
| `83:A9A7` | `1A AB` | `83` | `83:AB1A` | `83:A9A6` | Wall response. |
| `83:A9C0` | `F1 86` | `83` | `83:86F1` | `83:A9BF` | Normal landing. |
| `83:A9C7` | `4A AB` | `83` | `83:AB4A` | `83:A9C6` | Rate limit. |
| `83:AAD8` | `38 AB` | `83` | `83:AB38` | `83:AAD7` | First placement. |
| `83:AAEA` | `F1 86` | `83` | `83:86F1` | `83:AAE9` | Grounded capture. |
| `83:AAED` | `74 81 82` | encoded | `82:8174` | `83:AAEC` | Gravity while attached. |
| `83:AAF1` | `4A AB` | `83` | `83:AB4A` | `83:AAF0` | Same rate limit. |
| `83:AAF4` | `38 AB` | `83` | `83:AB38` | `83:AAF3` | Repeat placement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:A921

Final initialization and position test.

```asm
; Source    M   X   Instruction       Interpretation
83:A921   8   8   LDA $7F835C
83:A925   8   8   ORA #$30
83:A927   8   8   STA $11           ; Write the attribute after the earlier facing merge.
83:A929   8   8   JSL $82806E
83:A92D   8   8   BCC $83:A934      ; All four children pass.
```

### 83:A934

Dispatch before attempting player and weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
83:A934   8   8   LDX $02
83:A936   8   8   JSR ($A975,X)     ; Even action selects one of nine local entries.
83:A939   8   8   BIT $34
83:A93B   8   8   BVS $83:A952      ; Skip later attempts once bit six has been set.
83:A93D   8   8   JSL $849B03       ; Player contact. See the separate suffix below.
83:A941   8   8   BEQ $83:A952      ; The return value distinguishes a miss from contact even when damage is zero.
83:A943   8   8   LDA #$40
83:A945   8   8   TSB $34           ; Latch contact.
83:A947   8   8   LDA #$0C
83:A949   8   8   LDX $2F           ; Airborne state two on visit 741.
83:A94B   8   8   BEQ $83:A94F
83:A94D   8   8   LDA #$0E          ; Select $0E for the attachment above ground.
83:A94F   8   8   JSR $86F1         ; Commit action now, first dispatch on the next visit.
83:A952   8   8   JSL $849B43       ; Continue with the player's projectiles.
83:A956   8   8   BEQ $83:A963
83:A958   8   8   BPL $83:A95F
```

### 83:A95F

Weapon response and flash countdown.

```asm
; Source    M   X   Instruction       Interpretation
83:A95F   8   8   LDA #$0E
83:A961   8   8   TRB $11           ; Clear bits one through three on the positive response.
83:A963   8   8   LDA $33
83:A965   8   8   BEQ $83:A96A
83:A967   8   8   DEC A
83:A968   8   8   STA $33           ; Decrement when active.
```

### 83:A96A

The terrain tail remains live during hold.

```asm
; Source    M   X   Instruction       Interpretation
83:A96A   8   8   LSR A
83:A96B   8   8   BCS $83:A971      ; Skip the submission call on odd counts.
83:A96D   8   8   JSL $8280B4
83:A971   8   8   JML $8491BE       ; Run terrain after placement.
```

### 83:86F1

Per-projectile action change.

```asm
; Source    M   X   Instruction       Interpretation
83:86F1   8   8   STA $02           ; Store the byte from A.
83:86F3   8   8   STZ $03           ; Fresh substate.
83:86F5   8   8   RTS
```

### 83:A987

Launch leg.

```asm
; Source    M   X   Instruction       Interpretation
83:A987   8   8   LDX $03
83:A989   8   8   BNE $83:A995
83:A98B   8   8   INC $03
83:A98D   8   8   INC $2F           ; Raise the airborne byte.
83:A98F   8   8   LDA #$01
83:A991   8   8   JSL $848F07
83:A995   8   8   LDA $1D           ; Rate high byte determines whether to switch to descent before integration.
83:A997   8   8   BPL $83:A99E
83:A999   8   8   LDA #$02
83:A99B   8   8   JMP $86F1         ; New action two.
```

### 83:A99E

Upward leg with gravity.

```asm
; Source    M   X   Instruction       Interpretation
83:A99E   8   8   JSL $828174       ; Integrate rates.
83:A9A2   8   8   JSL $848EEA
83:A9A6   8   8   JMP $AB1A         ; Wall check follows.
```

### 83:A9A9

Descending leg.

```asm
; Source    M   X   Instruction       Interpretation
83:A9A9   8   8   LDX $03
83:A9AB   8   8   BNE $83:A9B5
83:A9AD   8   8   INC $03
83:A9AF   8   8   INC $2F           ; Raise the airborne byte again.
83:A9B1   8   8   STZ $1C
83:A9B3   8   8   STZ $1D           ; The first descent starts at zero vertical rate.
83:A9B5   8   8   LDA $2B
83:A9B7   8   8   BIT #$04          ; Floor check uses the existing terrain flags.
83:A9B9   8   8   BEQ $83:A9C2
83:A9BB   8   8   STZ $2F
83:A9BD   8   8   LDA #$06
83:A9BF   8   8   JMP $86F1         ; A normal landing selects six.
```

### 83:A9C2

Falling without a prior floor result.

```asm
; Source    M   X   Instruction       Interpretation
83:A9C2   8   8   JSL $828174       ; Apply gravity.
83:A9C6   8   8   JSR $AB4A         ; Limit the result before the wall check.
83:A9C9   8   8   JSL $848EEA
83:A9CD   8   8   JMP $AB1A
```

### 83:AB4A

Vertical limit, M=16 for the comparison.

```asm
; Source    M   X   Instruction       Interpretation
83:AB4A   8   8   REP #$20
83:AB4C  16   8   LDA #$FD00
83:AB4F  16   8   CMP $1C           ; Compare −768 to the signed rate.
83:AB51  16   8   BMI $83:AB55
83:AB53  16   8   STA $1C           ; Write the limit when the difference is nonnegative.
83:AB55  16   8   SEP #$20
83:AB57   8   8   RTS
```

### 83:AAB5

First attachment visit.

```asm
; Source    M   X   Instruction       Interpretation
83:AAB5   8   8   LDX $03
83:AAB7   8   8   BNE $83:AADA
83:AAB9   8   8   INC $03
83:AABB   8   8   REP #$20
83:AABD  16   8   STZ $1A           ; Clear both rate words.
83:AABF  16   8   STZ $1C
83:AAC1  16   8   LDA $0BAD
83:AAC4  16   8   STA $05           ; Take player X.
83:AAC6  16   8   LDA $0BB0
83:AAC9  16   8   CLC
83:AACA  16   8   ADC #$0008        ; Eight below the player in screen coordinates.
83:AACD  16   8   STA $08           ; Only the integer portion is written.
83:AACF  16   8   SEP #$20
83:AAD1   8   8   LDA #$08
83:AAD3   8   8   JSL $848F07
83:AAD7   8   8   JMP $AB38         ; Place immediately without posting bit three yet.
```

### 83:AADA

Second and later attachment visits.

```asm
; Source    M   X   Instruction       Interpretation
83:AADA   8   8   LDA #$08
83:AADC   8   8   TSB $0BD4         ; Post bit three to player status.
83:AADF   8   8   LDA $2B
83:AAE1   8   8   BIT #$04          ; Look for a previous floor correction.
83:AAE3   8   8   BEQ $83:AAEC
83:AAE5   8   8   STZ $2F           ; Clear airborne state.
83:AAE7   8   8   LDA #$0C
83:AAE9   8   8   JMP $86F1         ; Select $0C without a placement this visit.
```

### 83:AAEC

Still above the floor.

```asm
; Source    M   X   Instruction       Interpretation
83:AAEC   8   8   JSL $828174       ; Integrate from the snapped position.
83:AAF0   8   8   JSR $AB4A
83:AAF3   8   8   JMP $AB38         ; Place after limiting the rate.
```

### 84:9D23

Separate overlap suffix after the device window.

```asm
; Source    M   X   Instruction       Interpretation
84:9D23   8  16   LDA $26           ; Direct page is the goo slot.
84:9D25   8  16   BEQ $84:9D79      ; Zero damage bypasses player recoil and HP subtraction.
```

### 84:9D79

Success includes zero damage.

```asm
; Source    M   X   Instruction       Interpretation
84:9D79   8  16   SEP #$10
84:9D7B   8   8   LDA #$01          ; A=1 clears Z for the caller.
84:9D7D   8   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-actor-03.md`
- `docs/parity/native-code/x1/x1-pool-f793-19.md`
- `docs/parity/native-code/x1/x1-pool-f793-18.md`
- `docs/parity/native-code/x1/x1-event-00.md`
- `docs/parity/native-code/x1/x1-event-0d.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_slimer_anchor.py`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/SlimerProjectile.cs`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs`
- `XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerCaptureDamage.cs`
- `tools/parity/test_x1_slimer_goo.py`

## Open questions

- Stage 06, checkpoint zero. Use the foreground and READY sequence from test_x1_chameleon_axemax and right through visit 215. Run the reset seed store and align once on the upper corridor at (2846,591), camera (2718,512) with horizontal bounds 0 and 2816 and vertical bounds 512. Only raw input and queue consumption follow. Visit numbers count scheduler calls. The route to that starting alignment, cartridge checks, device responses, interrupts and presentation remain outside the probes.
- Use right through 333, down through 425, left through 523, right through 727 and no input through 747. The shared action and facing windows keep WRAM. Fall entry stops at $81:8526 and a separate suffix starts at $81:8542 with the CPU return stack intact. This occurs on visits 223, 268, 313, 418, 514 and 537 during the approach.
- Real overlap stops before $84:9D07. Continue independently at $84:9D23 with the same WRAM and CPU return stack. No device read or counter update is supplied. The scheduler tests only the sign of $1F9F. Two increments from zero would still leave this clear. The suffix checks that no other reader consults that counter. Later observations are conditional on these windows.
- Visit 740 ends with slot $14A8 at (3118,921), player (3104,943) and no claim. On 741 the airborne goo at (3117,925) with descriptor $C2FD reaches the contact boundary. Its continuation stores $40 and selects $0E. Player action and substate stay $1E and $04, HP sixteen. The room hold lasts through the start of 755.
- On 742 the projectile snaps to (3104,951) with Y fraction four and both rates cleared. On 743 through 746 the fraction advances through 68, 196, 132 and 132. Only 746 ends with floor bit four set and the airborne byte zero. On 747 the prior floor result changes the action to $0C without a placement. The descriptor is still $C2FD.
- A04 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. ThunderSlimer.LockRoom starts BeginEncounterHold. OnThink calls EndEncounterHold after SealRoom. Player.InputLocked includes EncounterHeld. In PlayerCaptureDamage.cs, CanBeCapturedBy requires !InputLocked and gates TryCapture. SlimerProjectile.OnThink requires TryCapture for Grabbing. This would reject the same overlap while the room owns the player. Managed scene timing and whether the two windows overlap there remain unverified.
