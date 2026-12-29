# X1 — Player actions under grounded goo and the later floor correction

X1 USA v1.0, $81:84C0 at headerless file offset $0084C0. Controller edges reach the goo counter during the room lock. Once the lock clears, a jump and a shot both begin during capture. On the next visit the prior goo status reaches the jump test. Integer placement is followed by a separate realignment each time.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player | +$2C | 1 | Previous transient status. | `81:813E`, `81:8165` |
| Player | +$5E | 1 | Merged status. | `81:8140`, `81:84BC` |
| Player | +$02 | 1 | Action. | `81:965C`, `81:95F4` |
| Player | +$7E | 1 | Upgrade result. | `81:9E99`, `81:9EE4` |
| Player weapon | +$1A | 2 | Horizontal speed. | `81:A23D` |
| Actor direct page | +$27 | 1 | Sibling HP. | `84:9E69`, `84:9E75` |
| Low WRAM | $0BD4 | 1 | Player transient status. | `80:D230` |
| Low WRAM | $1F99 | 1 | Upgrades. | `81:9E9B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:84C3` | `97 9E` | `81` | `81:9E97` | `81:84C2` | Upgrade result. |
| `81:84D7` | `58 96` | `81` | `81:9658` | `81:84D6` | Fall. |
| `81:95F9` | `2A 99` | `81` | `81:992A` | `81:95F8` | Jump setup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:813C

Snapshot status before the player action.

```asm
; Source    M   X   Instruction       Interpretation
81:813C   8   8   LDA $2B
81:813E   8   8   ORA $2C           ; Merge floor four with goo eight.
81:8140   8   8   STA $5E           ; Result twelve.
```

### 81:8160

Player action and local status clear.

```asm
; Source    M   X   Instruction       Interpretation
81:8160   8   8   LDX $01
81:8162   8   8   JSR ($819A,X)     ; Dispatch with the merged status.
81:8165   8   8   STZ $2C           ; Drop the transient byte.
81:8167   8   8   LDA $65
81:8169   8   8   STA $66
```

### 80:D230

Scheduler before the later pools.

```asm
; Source    M   X   Instruction       Interpretation
80:D230   8   8   STZ $0BD4         ; Clear $0BD4. The goo can post again later.
```

### 81:84BC

Jump branch when the held input continues.

```asm
; Source    M   X   Instruction       Interpretation
81:84BC   8   8   LDA $5E
81:84BE   8   8   BIT #$08          ; Test bit three of the merged byte.
81:84C0   8   8   BEQ $81:84D9
81:84C2   8   8   JSR $9E97         ; An upgrade check may still allow continuation.
81:84C5   8   8   BEQ $81:84D6      ; Z set selects the fall route.
```

### 81:9E97

First upgrade gate.

```asm
; Source    M   X   Instruction       Interpretation
81:9E97   8   8   LDA #$04
81:9E99   8   8   TRB $7E           ; Clear the result before testing.
81:9E9B   8   8   LDA $1F99
81:9E9E   8   8   BIT #$01
81:9EA0   8   8   BEQ $81:9EE4      ; Skip the body when the upgrade bit is clear.
```

### 81:9EE4

Test the result on return.

```asm
; Source    M   X   Instruction       Interpretation
81:9EE4   8   8   LDA $7E
81:9EE6   8   8   BIT #$04          ; Bit two stays clear on visit 757.
81:9EE8   8   8   RTS
```

### 81:84D6

Jump interruption.

```asm
; Source    M   X   Instruction       Interpretation
81:84D6   8   8   JMP $9658         ; Tail to fall setup.
```

### 81:9658

Start fall.

```asm
; Source    M   X   Instruction       Interpretation
81:9658   8   8   SEP #$30
81:965A   8   8   LDA #$08
81:965C   8   8   STA $02           ; Action eight.
81:965E   8   8   STZ $03           ; First substate.
81:9660   8   8   LDA #$08
81:9662   8   8   STA $2F           ; Airborne byte eight.
81:9664   8   8   RTS
```

### 81:9472

Base shot slot activation.

```asm
; Source    M   X   Instruction       Interpretation
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0
81:9476   8  16   INC $35           ; Raise the shot count.
81:9478   8  16   INC $0000,X       ; Enable the slot indexed by X.
81:947B   8  16   STZ $000B,X       ; Clear the variant.
```

### 81:95F2

Accept jump.

```asm
; Source    M   X   Instruction       Interpretation
81:95F2   8   8   LDA #$06
81:95F4   8   8   STA $02           ; Action six.
81:95F6   8   8   STZ $03
81:95F8   8   8   JSR $992A         ; Use ordinary jump setup.
```

### 81:A231

Projectile velocity.

```asm
; Source    M   X   Instruction       Interpretation
81:A231   8   8   REP #$20
81:A233  16   8   LDA #$0400
81:A236  16   8   BIT $10
81:A238  16   8   BVS $81:A23D      ; Direction bit fourteen selects positive $0400.
81:A23A  16   8   LDA #$FC00        ; Otherwise use −1024.
81:A23D  16   8   STA $1A
81:A23F  16   8   STZ $1C           ; No vertical rate.
```

### 84:96B5

Terrain realignment with the player offset in X.

```asm
; Source    M   X   Instruction       Interpretation
84:96B5   8  16   LDX $2C
84:96B7   8  16   LDA $0E
84:96B9   8  16   STA $00
84:96BB   8  16   STZ $01           ; Extend the local correction to a word.
84:96BD   8  16   REP #$20
84:96BF  16  16   LDA $08
84:96C1  16  16   AND #$007F
84:96C4  16  16   CLC
84:96C5  16  16   ADC $08,X         ; Apply the low seven bits to the existing world Y.
84:96C7  16  16   SEC
84:96C8  16  16   SBC $00
84:96CA  16  16   STA $08,X         ; Integer write after goo placement.
84:96CC  16  16   SEP #$20
84:96CE   8  16   STZ $2F,X         ; Clear the airborne byte.
84:96D0   8  16   LDA #$01
84:96D2   8  16   RTS
```

### 84:9E69

A surviving goo sibling hit by the first shot.

```asm
; Source    M   X   Instruction       Interpretation
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F          ; Remove the high status bit for arithmetic.
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the indexed weapon amount.
84:9E71   8  16   BMI $84:9E94
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27           ; Store the positive remainder.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Set the weapon dispatch byte to eight.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X       ; Increment the weapon flag.
84:9E92   8  16   BRA $84:9EA0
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
- Alternate right and left from 748 through 767. Hold jump from 756. Add shot on 748, 756 and 765. Keep left on 768 and 769, then resume alternating from 770 through 792. An additional fall-entry suffix is used on 758.
- No weapon occupies $1228 on visits 748 through 755. On 755 placement precedes the parent's room release. On 756 jump starts at upward speed 1363 and the shot at (3120,940) has horizontal rate 1024. That visit a sibling at $14E8 ends with $83 HP, the captor still has four and the weapon already has dispatch eight. On 757 the shot clears and the sibling has three. The same visit interrupts the jump. The second shot at (3075,938) on 765 has rate −1024.
- On 758 through 767 the player's pre-projectile integer X alternates 3106 and 3102, with fractions 64 and 200. Each return restores X 3104 with the corresponding fraction. From 748 through 769 the Y writes have low bytes 176 and 175 in order. Goo places at 944, then terrain corrects to 943.
- A04 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. ICaptureActionPolicy permits actions for goo. SlimerProjectile.PlacePlayer uses SetCapturedPose. Player.TryCapture sets Static and disables CheckCollisionWithWorld, CheckCollisionWithSolidSprites and CheckTouchingEntities. A managed comparison should include the second Y write and the X fractions as well as attack acceptance. Source alone does not establish the final managed position.
