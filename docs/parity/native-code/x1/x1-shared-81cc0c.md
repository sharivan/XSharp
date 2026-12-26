# X1 — RT-55J guard, body damage and defeat timing

X1 USA v1.0, $81:CC0C at headerless file offset $00CC0C. Enemy $09 resolves collision after each phase. While +$39 is clear it tries the guard before the body. Only the second weapon return controls the defeat branch at $81:CC4C (file $00CC4C) and the flash at $81:CC54 (file $00CC54). The common tail $81:CC60 (file $00CC60) can spawn a low-health effect even on the defeat path. At 64 initial HP, two points of body damage describe player contact, independent of weapon damage.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $16 at $AF:AD94 | +$0008 | 2 | Selector $04. Add the word to the group base for $AF:ADF0. Initial duration 16, marker $80 and image $0D. | `81:CC9C` |
| RT-55J direct page | +$01 | 1 | Phase. Four after initialization. | `81:CCA6` |
| RT-55J direct page | +$11 | 1 | Current attributes. | `81:CC5A`, `81:CC77` |
| RT-55J direct page | +$20 | 2 | Temporary guard or primary descriptor. | `81:CC17`, `81:CC28`, `81:CC96` |
| RT-55J direct page | +$26 | 1 | Player contact damage. | `81:CC7F` |
| RT-55J direct page | +$27 | 1 | HP with high refresh bit. | `81:CC87`, `81:CF9B`, `81:CFA5` |
| RT-55J direct page | +$28 | 1 | Weapon resistance index. | `81:CC10`, `81:CC36` |
| RT-55J direct page | +$35 | 1 | Elapsed low-health visits. | `81:CFA3`, `81:CFB4`, `81:D020` |
| RT-55J direct page | +$37 | 1 | Body death latch observed by claw and links. | `81:CC89` |
| RT-55J direct page | +$38 | 1 | Conditional player release guard. | `81:CC8B`, `81:CC4C` |
| RT-55J direct page | +$39 | 1 | Skip the outer guard while the arm is extended. | `81:CC8D`, `81:CC0C` |
| RT-55J direct page | +$3A | 1 | Temporary row-five countdown. | `81:CC8F`, `81:CC2E`, `81:CC32`, `81:CC54`, `81:CC5E` |
| Effect X | +$0A | 2 | Effect nine with subtype $80. | `81:CFC3`, `81:CFC8` |
| Effect X | +$0C | 2 | Horizontal side indicator. | `81:D01B` |
| Effect X | +$1A | 2 | Owner slot. | `81:D012` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:CC67` | `73 CC` | `81` | `81:CC73` | `81:CC09` | Offset $00. Initialize. |
| `81:CC69` | `A9 CC` | `81` | `81:CCA9` | `81:CC09` | Offset $02. Jump. |
| `81:CC6B` | `01 CD` | `81` | `81:CD01` | `81:CC09` | Offset $04. Descend and land. |
| `81:CC6D` | `5C CD` | `81` | `81:CD5C` | `81:CC09` | Offset $06. Wait and choose. |
| `81:CC6F` | `B4 CD` | `81` | `81:CDB4` | `81:CC09` | Offset $08. Claw. |
| `81:CC71` | `C6 CE` | `81` | `81:CEC6` | `81:CC09` | Offset $0A. Defeat countdown from x1-event-1d. |
| `81:CC1C` | `03 9B 84` | encoded | `84:9B03` | `81:CC1B` | Check player or ride contact using the guard descriptor. |
| `81:CC20` | `43 9B 84` | encoded | `84:9B43` | `81:CC1F` | Test weapons. A reflect or hit can change the projectile record, but no branch here tests the result. |
| `81:CC39` | `03 9B 84` | encoded | `84:9B03` | `81:CC38` | Test player contact with regular body. |
| `81:CC3D` | `43 9B 84` | encoded | `84:9B43` | `81:CC3C` | Return Z for no damage, N for lethal, neither for nonlethal. $CC44 sets +$37 before entering phase ten. |
| `81:CC51` | `79 9F 84` | encoded | `84:9F79` | `81:CC50` | Release into fall. |
| `81:CC61` | `9B CF` | `81` | `81:CF9B` | `81:CC60` | Attempt a low-health effect. |
| `81:CC64` | `B4 80 82` | encoded | `82:80B4` | `81:CC63` | Long jump to the position-based presentation test, even on the visit that clears the active word. |
| `81:CC74` | `7D 82 82` | encoded | `82:827D` | `81:CC73` | Set up the record. Type nine resolves to group $16 and attribute index $16. |
| `81:CC9D` | `07 8F 84` | encoded | `84:8F07` | `81:CC9C` | Select descent pose four. |
| `81:CFB9` | `D3 82 82` | encoded | `82:82D3` | `81:CFB8` | Allocate one small effect with byte A and word indexes on return. |
| `81:CFD2` | `86 90 84` | encoded | `84:9086` | `81:CFD1` | First random draw, low nibble is part of the vertical offset. |
| `81:CFDB` | `86 90 84` | encoded | `84:9086` | `81:CFDA` | Second draw supplies the horizontal magnitude and side. |
| `81:CC15` | `0B C7` | `86` | `86:C70B` | `81:CC14` | Contact descriptor in the gameplay bank. |
| `81:CC26` | `01 C7` | `86` | `86:C701` | `81:CC25` | Contact descriptor in the gameplay bank. |
| `81:CC94` | `01 C7` | `86` | `86:C701` | `81:CC93` | Contact descriptor in the gameplay bank. |
| `AF:A042` | `94 AD AF` | encoded | `AF:AD94` | `81:CC9C` | Group $16. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:CC09

Body dispatcher in x1-event-1d. Program bank $81, D the regular actor slot, DBR $86, binary mode and byte widths.

```asm
; Source    M   X   Instruction       Interpretation
81:CC09   8   8   JSR ($CC67,X)     ; Phase is a byte displacement. Each short return resumes with both widths eight at $CC0C.
```

### 81:CC0C

Guard check after the active subroutine, with the body slot still in D.

```asm
; Source    M   X   Instruction       Interpretation
81:CC0C   8   8   LDA $39
81:CC0E   8   8   BNE $81:CC2C      ; A nonzero claw-active flag skips this extra pass. The regular body check remains.
81:CC10   8   8   STZ $28           ; Select resistance row zero for the guard.
81:CC12   8   8   REP #$20
81:CC14  16   8   LDA #$C70B        ; The first four descriptor bytes encode signed offsets (-3,9) and half extents (35,13). Facing mirrors X.
81:CC17  16   8   STA $20
81:CC19  16   8   SEP #$20
81:CC1B   8   8   JSL $849B03       ; Check player or ride contact using the guard descriptor.
81:CC1F   8   8   JSL $849B43       ; Test weapons. A reflect or hit can change the projectile record, but no branch here tests the result.
81:CC23   8   8   REP #$20
81:CC25  16   8   LDA #$C701        ; Restore the regular descriptor before any subsequent sweep.
81:CC28  16   8   STA $20
81:CC2A  16   8   SEP #$20
```

### 81:CC2C

Body contact and damage. Continue into the existing sign branches in x1-event-1d.

```asm
; Source    M   X   Instruction       Interpretation
81:CC2C   8   8   LDA #$06          ; Default resistance six.
81:CC2E   8   8   LDX $3A
81:CC30   8   8   BEQ $81:CC36      ; Zero avoids a decrement.
81:CC32   8   8   DEC $3A           ; Use resistance five on every decrement, including the last one to zero.
81:CC34   8   8   LDA #$05
81:CC36   8   8   STA $28           ; Commit the row for this visit.
81:CC38   8   8   JSL $849B03       ; Test player contact with regular body.
81:CC3C   8   8   JSL $849B43       ; Return Z for no damage, N for lethal, neither for nonlethal. $CC44 sets +$37 before entering phase ten.
```

### 81:CC4C

Only lethal damage falls through to $CC4C. Other nonzero results branch to $CC54.

```asm
; Source    M   X   Instruction       Interpretation
81:CC4C   8   8   LDA $38
81:CC4E   8   8   BEQ $81:CC54      ; Release a held player only if body +$38 is nonzero. Check actual writes before assuming this flag tracks the projectile.
81:CC50   8   8   JSL $849F79       ; Release into fall.
81:CC54   8   8   LDA $3A
81:CC56   8   8   BNE $81:CC60      ; Do not rearm an existing countdown.
81:CC58   8   8   LDA #$0E
81:CC5A   8   8   TRB $11           ; Remove attribute bits $0E. The body prefix merges +$33 before the next phase.
81:CC5C   8   8   LDA #$1E
81:CC5E   8   8   STA $3A           ; Set thirty. No decrement until the following visit.
```

### 81:CC60

Join also used by zero-result checks.

```asm
; Source    M   X   Instruction       Interpretation
81:CC60   8   8   JSR $CF9B         ; Attempt a low-health effect.
81:CC63   8   8   JML $8280B4       ; Long jump to the position-based presentation test, even on the visit that clears the active word.
```

### 81:CC73

Phase zero. The event creates the actor in x1-event-1d. The ordinary actor pass reaches it on the next sweep.

```asm
; Source    M   X   Instruction       Interpretation
81:CC73   8   8   JSL $82827D       ; Set up the record. Type nine resolves to group $16 and attribute index $16.
81:CC77   8   8   LDA $11
81:CC79   8   8   AND #$0E
81:CC7B   8   8   STA $33           ; Save the palette mask.
81:CC7D   8   8   LDA #$02
81:CC7F   8   8   STA $26           ; Body contact amount two.
81:CC81   8   8   LDA #$04
81:CC83   8   8   STA $12           ; Presentation selector four.
81:CC85   8   8   LDA #$40
81:CC87   8   8   STA $27           ; Start at 64 HP.
81:CC89   8   8   STZ $37
81:CC8B   8   8   STZ $38
81:CC8D   8   8   STZ $39
81:CC8F   8   8   STZ $3A           ; These four stores clear +$37 through +$3A. They leave +$35 intact.
81:CC91   8   8   REP #$20
81:CC93  16   8   LDA #$C701        ; Primary contact extents (18,27) with a second record for terrain.
81:CC96  16   8   STA $20
81:CC98  16   8   SEP #$20
81:CC9A   8   8   LDA #$04
81:CC9C   8   8   JSL $848F07       ; Select descent pose four.
81:CCA0   8   8   LDA #$FF
81:CCA2   8   8   STA $2F           ; Set terrain modifier.
81:CCA4   8   8   LDA #$04
81:CCA6   8   8   STA $01           ; Phase four on the next visit, skipping the jump phase for initial descent.
81:CCA8   8   8   RTS
```

### 81:CF9B

Low-health effect timer. No width changes until the allocator.

```asm
; Source    M   X   Instruction       Interpretation
81:CF9B   8   8   LDA $27
81:CF9D   8   8   AND #$7F
81:CF9F   8   8   CMP #$20
81:CFA1   8   8   BCS $81:D022      ; HP at least 32 leaves the elapsed byte unchanged.
81:CFA3   8   8   INC $35           ; Increment modulo 256.
81:CFA5   8   8   LDA $27
81:CFA7   8   8   AND #$7F
81:CFA9   8   8   SEC
81:CFAA   8   8   SBC #$10
81:CFAC   8   8   BCS $81:CFB0
81:CFAE   8   8   LDA #$00          ; Treat HP below sixteen as sixteen for the interval.
81:CFB0   8   8   ASL A
81:CFB1   8   8   CLC
81:CFB2   8   8   ADC #$0C
81:CFB4   8   8   CMP $35           ; Compare 12 + 2 * max(HP - 16, 0) against elapsed.
81:CFB6   8   8   BCS $81:D022      ; Wait through equality. From a cleared counter the first request is on visit 13 at HP 16 or on visit 43 at HP 31.
81:CFB8   8   8   JSL $8282D3       ; Allocate one small effect with byte A and word indexes on return.
```

### 81:CFBC

Effect allocation result.

```asm
; Source    M   X   Instruction       Interpretation
81:CFBC   8  16   BNE $81:D01E      ; Failure also resets the timer, without either random draw.
```

### 81:CFBE

A free effect record in X. D remains the boss.

```asm
; Source    M   X   Instruction       Interpretation
81:CFBE   8  16   INC $0000,X
81:CFC1   8  16   LDA #$09
81:CFC3   8  16   STA $000A,X       ; Set effect nine.
81:CFC6   8  16   LDA #$80
81:CFC8   8  16   STA $000B,X       ; Select subtype $80.
81:CFCB   8  16   STZ $0001
81:CFCE   8  16   STZ $0003         ; Clear the high bytes of the scratch coordinates.
81:CFD1   8  16   JSL $849086       ; First random draw, low nibble is part of the vertical offset.
81:CFD5   8  16   AND #$0F
81:CFD7   8  16   STA $0000
81:CFDA   8  16   JSL $849086       ; Second draw supplies the horizontal magnitude and side.
81:CFDE   8  16   STA $0002
81:CFE1   8  16   STA $0004
81:CFE4   8  16   CMP #$00          ; Set N from the second byte. REP preserves N.
81:CFE6   8  16   REP #$20
81:CFE8  16  16   BPL $81:CFF8      ; Nonnegative takes the additive side.
81:CFEA  16  16   LDA #$FFF0
81:CFED  16  16   TRB $0002         ; Keep the low nibble alone for subtraction.
81:CFF0  16  16   LDA $05
81:CFF2  16  16   SEC
81:CFF3  16  16   SBC $0002
81:CFF6  16  16   BRA $81:D001
```

### 81:CFF8

Nonnegative second byte.

```asm
; Source    M   X   Instruction       Interpretation
81:CFF8  16  16   LDA $0002
81:CFFB  16  16   AND #$000F        ; Add its low nibble to X.
81:CFFE  16  16   CLC
81:CFFF  16  16   ADC $05
```

### 81:D001

Both horizontal directions.

```asm
; Source    M   X   Instruction       Interpretation
81:D001  16  16   STA $0005,X       ; Store integer X only.
81:D004  16  16   LDA $08
81:D006  16  16   SEC
81:D007  16  16   SBC $0000
81:D00A  16  16   SEC
81:D00B  16  16   SBC #$0006
81:D00E  16  16   STA $0008,X       ; Place six to 21 pixels above the body.
81:D011  16  16   TDC
81:D012  16  16   STA $001A,X       ; Copy the owner slot address.
81:D015  16  16   LDA $0004
81:D018  16  16   AND #$0080
81:D01B  16  16   STA $000C,X       ; Store a word with the second draw's bit seven.
```

### 81:D01E

Both attempted allocations.

```asm
; Source    M   X   Instruction       Interpretation
81:D01E  16  16   SEP #$30          ; Restore byte widths after success or failure.
81:D020   8   8   STZ $35           ; Reset elapsed.
```

### 81:D022

No request or completed attempt.

```asm
; Source    M   X   Instruction       Interpretation
81:D022   8   8   RTS               ; RTS to the presentation tail.
```

## Sources

- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0d.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-shared-80bad7.md`
- `docs/parity/native-code/x1/x1-actor-lift-cannon.md`
- `docs/parity/native-code/x1/x1-actor-04.md`
- `docs/levels/x1-chameleon-arena.md`
- `tools/levels/hooks/chameleon.py`
- `XSharp.Bosses.X1/Module.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `docs/parity/native-placements/x1.md`
- `tools/parity/native_placements.py`
- `XSharp/Engine/RNG.cs`
- `tools/parity/test_x1_rt55j.py`

## Open questions

- Regression case. With a centered $86:C0BC weapon descriptor, vertical offset -16 still touches the guard and -17 reaches the body alone. Column 27 killing only through the first pass leaves HP zero and phase six. Hitting above the guard sets +$37 and phase ten instead. Both observations are bounded synthetic receiver cases. Verify whether those columns and positions are reachable in play.
- Run the second-pass defeat through 120 dispatches with the small-effect pool occupied. The event can start its 96-update timer on the final dispatch. A separate free-slot run stops before the cartridge-dependent write at $84:A46D. Capsule allocation failure reaches a short return after a long call, so check the actual stack before assuming recovery.
- The Chameleon hook still inserts a Body capsule directly. The checked module and loader have no equivalent RT-55J receiver or clearance gate. A host comparison needs both descriptor passes, the inherited effect timer, per-slot depletion and the delayed event. The tests do not measure device behavior, rendering or another game's miniboss.
