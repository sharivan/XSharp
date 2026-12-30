# X1 — Two grid bolts, two proximity bolts and live damage on the fourth

X1 USA v1.0, $81:B500 at headerless file offset $00B500. The idle continuation after release reaches four attacks. The parent requests each at fifteen remaining. The fourth shares the pool with a second wave of goo and the third bolt. The third retires before the fourth lands for four HP.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$03 | 1 | Parent action. | `84:B167`, `84:B18C`, `84:B1CC` |
| Actor direct page | +$16 | 1 | Parent countdown. | `84:B16B`, `84:B190`, `84:B193`, `84:B1A2`, `84:B1B4`, `84:B1B8` |
| Actor direct page | +$27 | 1 | Parent HP. | `84:B89B` |
| Bolt | +$0F | 1 | Current flags. | `81:B4D7`, `81:B4F7` |
| Bolt | +$20 | 2 | Current contact descriptor. | `81:B500` |
| Bolt | +$26 | 1 | Damage. | `81:B4B4` |
| Bolt | +$30 | 1 | Inhibit byte. | `81:B4A2`, `81:B4E3` |
| Low WRAM | $0BAD | 2 | Player X. | `84:B157` |
| Low WRAM | $00CA | 1 | Room control byte. | `84:B1B0`, `84:B1C6`, `84:B1D4` |
| Low WRAM | $1F90 | 1 | Stage state. | `81:B4C2`, `81:B4E5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:B170` | `9B B8` | `84` | `84:B89B` | `84:B16F` | HP test. |
| `84:B1A9` | `E4 B5` | `84` | `84:B5E4` | `84:B1A8` | Near request. |
| `84:B1BF` | `E4 B5` | `84` | `84:B5E4` | `84:B1BE` | Grid request. |
| `84:B5E5` | `58 83 82` | encoded | `82:8358` | `84:B5E4` | Search projectile slots. |
| `81:B4CA` | `07 8F 84` | encoded | `84:8F07` | `81:B4C9` | Select. |
| `81:B4D4` | `EA 8E 84` | encoded | `84:8EEA` | `81:B4D3` | Advance. |
| `81:B4DC` | `A3 83 82` | encoded | `82:83A3` | `81:B4DB` | Retire. |
| `81:B505` | `B4 80 82` | encoded | `82:80B4` | `81:B504` | Submission. |
| `81:B509` | `03 9B 84` | encoded | `84:9B03` | `81:B508` | Player collision checks. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:B152

Near-player window followed by a grid check.

```asm
; Source    M   X   Instruction       Interpretation
84:B152   8   8   REP #$20
84:B154  16   8   LDA $05
84:B156  16   8   SEC
84:B157  16   8   SBC $0BAD         ; Parent X minus player X.
84:B15A  16   8   CLC
84:B15B  16   8   ADC #$000C
84:B15E  16   8   CMP #$0018        ; Unsigned compare after adding twelve covers offsets −12 through +11.
84:B161  16   8   SEP #$20
84:B163   8   8   BCS $84:B16D
84:B165   8   8   LDA #$0C
84:B167   8   8   STA $03           ; Select $0C for the near window.
84:B169   8   8   LDA #$1E
84:B16B   8   8   STA $16           ; Set thirty visits.
84:B16D   8   8   LDX #$1F
84:B16F   8   8   JSR $B89B         ; Compare masked HP with 24.
84:B172   8   8   BCS $84:B176      ; Here HP remains 48.
```

### 84:B89B

Masked HP test.

```asm
; Source    M   X   Instruction       Interpretation
84:B89B   8   8   LDA $27
84:B89D   8   8   AND #$7F
84:B89F   8   8   CMP #$18          ; Carry set for 24 or more.
84:B8A1   8   8   RTS
```

### 84:B176

Grid mask.

```asm
; Source    M   X   Instruction       Interpretation
84:B176   8   8   STX $0000         ; Keep $1F from X.
84:B179   8   8   LDA $0C2B
84:B17C   8   8   BPL $84:B183      ; The player byte is nonnegative here.
```

### 84:B183

Aligned positions take precedence.

```asm
; Source    M   X   Instruction       Interpretation
84:B183   8   8   LDA $05
84:B185   8   8   AND $0000         ; Mask the low X byte.
84:B188   8   8   BNE $84:B192
84:B18A   8   8   LDA #$0E
84:B18C   8   8   STA $03           ; On a multiple of 32 use $0E.
84:B18E   8   8   LDA #$1E
84:B190   8   8   STA $16           ; Same thirty-visit count.
84:B192   8   8   RTS
```

### 84:B193

Near countdown and remaining sequence.

```asm
; Source    M   X   Instruction       Interpretation
84:B193   8   8   DEC $16           ; Decrement before the test.
84:B195   8   8   BNE $84:B1A2
84:B197   8   8   DEC $18           ; Only this expiry consumes the extra count.
84:B199   8   8   BNE $84:B1CA
```

### 84:B1A2

Near request.

```asm
; Source    M   X   Instruction       Interpretation
84:B1A2   8   8   LDA $16
84:B1A4   8   8   CMP #$0F
84:B1A6   8   8   BNE $84:B1AB
84:B1A8   8   8   JSR $B5E4         ; Allocate on fifteen.
84:B1AB   8   8   LDA $00CA
84:B1AE   8   8   EOR #$40
84:B1B0   8   8   STA $00CA         ; Toggle bit six.
84:B1B3   8   8   RTS
```

### 84:B1B4

Grid request.

```asm
; Source    M   X   Instruction       Interpretation
84:B1B4   8   8   DEC $16
84:B1B6   8   8   BEQ $84:B1CA      ; Return to motion at zero.
84:B1B8   8   8   LDA $16
84:B1BA   8   8   CMP #$0F
84:B1BC   8   8   BNE $84:B1C1
84:B1BE   8   8   JSR $B5E4         ; Allocate on fifteen.
84:B1C1   8   8   LDA $00CA
84:B1C4   8   8   EOR #$40
84:B1C6   8   8   STA $00CA         ; Same bit toggle.
84:B1C9   8   8   RTS
```

### 84:B1CA

Resume motion.

```asm
; Source    M   X   Instruction       Interpretation
84:B1CA   8   8   LDA #$0A
84:B1CC   8   8   STA $03           ; Action $0A.
84:B1CE   8   8   LDA #$08
84:B1D0   8   8   STA $17
84:B1D2   8   8   LDA #$42
84:B1D4   8   8   STA $00CA         ; Restore $42.
84:B1D7   8   8   RTS
```

### 84:B5E4

Request a projectile.

```asm
; Source    M   X   Instruction       Interpretation
84:B5E4   8   8   JSL $828358       ; Returns X sixteen bits wide.
```

### 84:B5E8

Successful request.

```asm
; Source    M   X   Instruction       Interpretation
84:B5E8   8  16   BNE $84:B601
84:B5EA   8  16   INC $0000,X       ; Enable one slot.
84:B5ED   8  16   LDA #$18
84:B5EF   8  16   STA $000A,X       ; Projectile $18.
84:B5F2   8  16   REP #$21
84:B5F4  16  16   LDA $08
84:B5F6  16  16   ADC #$0023
84:B5F9  16  16   STA $0008,X       ; Parent Y plus 35.
84:B5FC  16  16   LDA $05
84:B5FE  16  16   STA $0005,X       ; Parent X without an offset.
84:B601  16  16   SEP #$30
84:B603   8   8   RTS
```

### 81:B49C

First bolt dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:B49C   8   8   LDX $01
81:B49E   8   8   BNE $81:B4D3
81:B4A0   8   8   INC $01
81:B4A2   8   8   STZ $30           ; Clear the inhibit byte.
81:B4A4   8   8   LDA $7F825C
81:B4A8   8   8   STA $18
81:B4AA   8   8   LDA $7F835C
81:B4AE   8   8   STA $11
81:B4B0   8   8   STZ $12
81:B4B2   8   8   LDA #$04
81:B4B4   8   8   STA $26           ; Damage four.
81:B4B6   8   8   STA $27
81:B4B8   8   8   LDA #$D9
81:B4BA   8   8   STA $20
81:B4BC   8   8   LDA #$61
81:B4BE   8   8   STA $16           ; Set $61.
81:B4C0   8   8   LDA #$02
81:B4C2   8   8   BIT $1F90
81:B4C5   8   8   BVC $81:B4C9      ; Here bit six is clear, leaving selector two.
```

### 81:B4C9

Set once and advance on every dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:B4C9   8   8   JSL $848F07       ; Use selector two.
81:B4CD   8   8   LDA #$44
81:B4CF   8   8   JSL $8088A2
81:B4D3   8   8   JSL $848EEA       ; First advance is immediate.
81:B4D7   8   8   LDA $0F
81:B4D9   8   8   BPL $81:B4DF      ; Sign clear continues.
81:B4DB   8   8   JML $8283A3       ; Retire on the terminal flag without a collision attempt.
```

### 81:B4DF

Later flags.

```asm
; Source    M   X   Instruction       Interpretation
81:B4DF   8   8   BIT #$40
81:B4E1   8   8   BEQ $81:B4F5
81:B4E3   8   8   STA $30           ; Inhibit player contact when bit six is set.
81:B4E5   8   8   BIT $1F90
81:B4E8   8   8   BVC $81:B4F5      ; Keep the existing Y in this room.
```

### 81:B4F5

Contact row and common tail.

```asm
; Source    M   X   Instruction       Interpretation
81:B4F5   8   8   REP #$20
81:B4F7  16   8   LDA $0F
81:B4F9  16   8   AND #$003F        ; Take six bits as a byte offset.
81:B4FC  16   8   CLC
81:B4FD  16   8   ADC #$C2D9
81:B500  16   8   STA $20           ; Store the current descriptor.
81:B502  16   8   SEP #$20
81:B504   8   8   JSL $8280B4
81:B508   8   8   JML $849B03       ; Call the collision service even after posting the inhibit byte.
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
- Release all buttons after visit 792. The grid requests on 925 and 987 create bolts at X 3168 and 3136. The close requests on 1036 and 1067 give X 3117 and 3116. All have Y 867. The first three use $1428. The goo wave on 1006 uses $1468 through $1528. The fourth bolt therefore uses $1568 before $1428 retires.
- Age counts dispatches after creation. Ages one through nine use offsets 0, 4, 8 through 32 from $C2D9. Ages ten through 33 use flags and inhibit $40, descriptor $C2D9 and unchanged coordinates. Age 34 retires. At visit 1070 the third retires before the fourth reaches the overlap boundary with $C2E1 and damage four. In the continuation the player at (3106,943) enters action fourteen with twelve HP. On 1101 the fourth retires and the player is idle at (3095,943).
- A04 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. SlimerProjectile.BoltBox indexes by (flags & 63) / 4 and OnThink checks the end and dissipation flags. The timing here is for the normal room. The outage variant, low HP, allocation failure, rendered appearance and managed collision timing remain outside this run.
