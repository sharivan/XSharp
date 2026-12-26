# X1 — Factory actor $2A, optional phase-six tick and horizontal projectile $13

X1 USA v1.0, $87:9E3F at headerless file offset $039E3F. The second entry $87:9E43 (file $039E43) is four bytes into the first. Both apply the same masked player carry as $87:9D6A. Only $9E3F advances the sequence first. Variant zero can arm a projectile. Firing spends the full interval even if all eight hostile slots are occupied. A successful contact conversion instead replaces the sequence, changes the descriptor and skips its first tick.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$0B | 1 | Variant. Only zero shoots. | `87:9D75`, `87:9DA2` |
| Actor direct page | +$0F | 1 | Firing requires exactly $80. | `87:9DC2`, `87:9DC4` |
| Actor direct page | +$11 | 1 | Stored facing. | `87:9E01`, `87:9EE4`, `87:9EEF` |
| Actor direct page | +$2C | 1 | Platform latch. | `87:9D7B`, `87:9D83`, `87:9E43` |
| Actor direct page | +$33 | 1 | Predecrement delay, reloaded to 80. | `87:9DAD`, `87:9DD2` |
| Actor direct page | +$35 | 1 | Converted path bypasses contact on future visits. | `87:9D91` |
| Actor direct page | +$36 | 1 | Shot armed. | `87:9DA9`, `87:9DC0`, `87:9DCE` |
| Actor direct page | +$39 | 1 | New conversion bypasses one tick. | `87:9D7D`, `87:9D9B` |
| Hostile slot X or D | +$05 | 2 | Integer X including directional offset. | `87:9E23`, `83:A692` |
| Hostile slot X or D | +$08 | 2 | Integer Y minus four. | `87:9E2C` |
| Hostile slot X or D | +$0A | 2 | ID $13, parameter nine. | `87:9DDF`, `87:9DF4`, `83:A676` |
| Hostile slot X or D | +$16 | 1 | Group $42. | `87:9DF9`, `83:A6A5` |
| Hostile slot X or D | +$1A | 2 | Horizontal 8.8 speed. | `87:9E0C`, `87:9E1A`, `83:A692` |
| Hostile slot X or D | +$20 | 2 | Collision descriptor. | `87:9E32` |
| Hostile slot X or D | +$39 | 1 | Lifetime. At most 95 movement attempts. | `83:A674`, `83:A67D` |
| Group $42 at $AF:C0D5 | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:C0EE. Initial duration 10, marker $00 and image $01. | `87:9DBA`, `87:9DCA` |
| Group $42 at $AF:C0D5 | +$0006 | 2 | Selector $03. Add the word to the group base for $AF:C10A. Initial duration 5, marker $00 and image $03. | `87:9DBA`, `87:9DCA` |
| Group $42 at $AF:C0D5 | +$0012 | 2 | Selector $09. Add the word to the group base for $AF:C161. Initial duration 2, marker $80 and image $12. | `83:A678` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:9BE5` | `75 9D` | `87` | `87:9D75` | `87:9B72` | Actor $2A phase six. |
| `83:A658` | `5C A6` | `83` | `83:A65C` | `83:A654` | Offset $00. Setup. |
| `83:A65A` | `7D A6` | `83` | `83:A67D` | `83:A654` | Offset $02. Active. |
| `87:9E30` | `3E CE` | `86` | `86:CE3E` | `87:9E2F` | Hostile descriptor. |
| `87:9D86` | `D0 D7 82` | encoded | `82:D7D0` | `87:9D85` | Platform service. |
| `87:9D8A` | `49 9F` | `87` | `87:9F49` | `87:9D89` | Surface response in x1-shared-879d6a. Nonzero includes all three special codes. |
| `87:9D8F` | `43 9E` | `87` | `87:9E43` | `87:9D8E` | Zero response skips both the shot and pose tick. |
| `87:9D96` | `3F 9E` | `87` | `87:9E3F` | `87:9D95` | Existing +$35 bypasses the contact query and always ticks. |
| `87:9D99` | `CB 9F` | `87` | `87:9FCB` | `87:9D98` | Test the first overlapping actor against ID $39 and phase six in x1-pool-f3cf-28. |
| `87:9DA0` | `43 9E` | `87` | `87:9E43` | `87:9D9F` | If +$39 is now set skip this tick. |
| `87:9DA7` | `3F 9E` | `87` | `87:9E3F` | `87:9DA6` | Nonzero variants tick without shooting. |
| `87:9DB2` | `3F 9E` | `87` | `87:9E3F` | `87:9DB1` | Still waiting, advance. |
| `87:9DB5` | `D4 9E 87` | encoded | `87:9ED4` | `87:9DB4` | Aim once using the unsigned integer X comparison. Equality faces right. |
| `87:9DBB` | `07 8F 84` | encoded | `84:8F07` | `87:9DBA` | Start selector three. |
| `87:9DCB` | `07 8F 84` | encoded | `84:8F07` | `87:9DCA` | Return to selector one on release. |
| `87:9DD5` | `58 83 82` | encoded | `82:8358` | `87:9DD4` | Find first zero activity and phase word in $1428..$15E8, stride $40. Z set for success, M8/X16 on return. |
| `87:9E13` | `20 9E` | `87` | `87:9E20` | `87:9E12` | Positive offset 25. |
| `87:9E3A` | `A2 88 80` | encoded | `80:88A2` | `87:9E39` | Issue $55 only after successful activation. |
| `87:9E40` | `EA 8E 84` | encoded | `84:8EEA` | `87:9E3F` | Advance before testing the platform latch. |
| `87:9E4A` | `0E C7 82` | encoded | `82:C70E` | `87:9E49` | Apply integer player displacement as in x1-shared-879d6a. |
| `87:9EE7` | `F1 9E` | `87` | `87:9EF1` | `87:9EE6` | Return. |
| `80:F854` | `52 A6 83` | encoded | `83:A652` | `80:F853` | Projectile D, independent of parent lifetime. |
| `83:A66F` | `B4 80 82` | encoded | `82:80B4` | `83:A66E` | Submit before selecting the sequence. |
| `83:A679` | `07 8F 84` | encoded | `84:8F07` | `83:A678` | Start selector nine. No displacement yet. |
| `83:A682` | `A5 A6` | `83` | `83:A6A5` | `83:A681` | Expiry bypasses movement. |
| `83:A689` | `43 9B 84` | encoded | `84:9B43` | `83:A688` | Only when +$28 is zero. |
| `83:A68D` | `03 9B 84` | encoded | `84:9B03` | `83:A68C` | Body contact before motion. |
| `83:A693` | `3E 82 82` | encoded | `82:823E` | `83:A692` | Move four pixels horizontally. |
| `83:A697` | `EA 8E 84` | encoded | `84:8EEA` | `83:A696` | Pose advance. |
| `83:A69B` | `B4 80 82` | encoded | `82:80B4` | `83:A69A` | Visibility test. |
| `83:A6A3` | `AF A6` | `83` | `83:A6AF` | `83:A6A2` | Release on failure. |
| `83:A6AC` | `AB A4 84` | encoded | `84:A4AB` | `83:A6AB` | Other group only. |
| `83:A6B0` | `A3 83 82` | encoded | `82:83A3` | `83:A6AF` | Release hostile slot. |
| `AF:A0C6` | `D5 C0 AF` | encoded | `AF:C0D5` | `87:9DBA` | Group $42. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:9B70

Actor D, DBR $86, M8/X8, binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
87:9B70   8   8   LDX $01
87:9B72   8   8   JSR ($9BDF,X)     ; Phase offset six.
```

### 87:9D75

Phase six platform and terrain checks.

```asm
; Source    M   X   Instruction       Interpretation
87:9D75   8   8   LDA $0B
87:9D77   8   8   BNE $87:9D81
87:9D79   8   8   LDA #$80
87:9D7B   8   8   STA $2C           ; Initialize latch with just bit seven.
87:9D7D   8   8   LDA $39
87:9D7F   8   8   BEQ $87:9D89      ; Only unconverted variant zero skips player overlap.
87:9D81   8   8   LDA #$80
87:9D83   8   8   STA $2C
87:9D85   8   8   JSL $82D7D0       ; Platform service.
87:9D89   8   8   JSR $9F49         ; Surface response in x1-shared-879d6a. Nonzero includes all three special codes.
87:9D8C   8   8   BNE $87:9D91
87:9D8E   8   8   JMP $9E43         ; Zero response skips both the shot and pose tick.
```

### 87:9D91

Contact gate.

```asm
; Source    M   X   Instruction       Interpretation
87:9D91   8   8   LDA $35
87:9D93   8   8   BEQ $87:9D98
87:9D95   8   8   JMP $9E3F         ; Existing +$35 bypasses the contact query and always ticks.
```

### 87:9D98

Possible conversion.

```asm
; Source    M   X   Instruction       Interpretation
87:9D98   8   8   JSR $9FCB         ; Test the first overlapping actor against ID $39 and phase six in x1-pool-f3cf-28.
87:9D9B   8   8   LDA $39
87:9D9D   8   8   BEQ $87:9DA2
87:9D9F   8   8   JMP $9E43         ; If +$39 is now set skip this tick.
```

### 87:9DA2

Variant.

```asm
; Source    M   X   Instruction       Interpretation
87:9DA2   8   8   LDA $0B
87:9DA4   8   8   BEQ $87:9DA9
87:9DA6   8   8   JMP $9E3F         ; Nonzero variants tick without shooting.
```

### 87:9DA9

Preparation.

```asm
; Source    M   X   Instruction       Interpretation
87:9DA9   8   8   LDA $36
87:9DAB   8   8   BNE $87:9DC2      ; Already armed, test the previous marker.
87:9DAD   8   8   DEC $33           ; Unarmed predecrement. An old zero wraps.
87:9DAF   8   8   BEQ $87:9DB4
87:9DB1   8   8   JMP $9E3F         ; Still waiting, advance.
```

### 87:9DB4

Arming and release.

```asm
; Source    M   X   Instruction       Interpretation
87:9DB4   8   8   JSL $879ED4       ; Aim once using the unsigned integer X comparison. Equality faces right.
87:9DB8   8   8   LDA #$03
87:9DBA   8   8   JSL $848F07       ; Start selector three.
87:9DBE   8   8   LDA #$01
87:9DC0   8   8   STA $36           ; Set armed.
87:9DC2   8   8   LDA $0F
87:9DC4   8   8   CMP #$80          ; Exactly $80 before ticking.
87:9DC6   8   8   BNE $87:9E3F
87:9DC8   8   8   LDA #$01
87:9DCA   8   8   JSL $848F07       ; Return to selector one on release.
87:9DCE   8   8   STZ $36           ; Clear armed.
87:9DD0   8   8   LDA #$50
87:9DD2   8   8   STA $33           ; Reload 80 before requesting a slot.
87:9DD4   8   8   JSL $828358       ; Find first zero activity and phase word in $1428..$15E8, stride $40. Z set for success, M8/X16 on return.
87:9DD8   8   8   BNE $87:9E3D      ; Failure skips command as well as writes.
```

### 87:9DDA

Initialize projectile on success.

```asm
; Source    M   X   Instruction       Interpretation
87:9DDA   8  16   INC $0000,X
87:9DDD   8  16   LDA #$13
87:9DDF   8  16   STA $000A,X       ; Hostile $13.
87:9DE2   8  16   LDA $7F8245
87:9DE6   8  16   STA $0018,X
87:9DE9   8  16   LDA $7F8345
87:9DED   8  16   AND #$F9          ; Attributes from $7F:8345 with bits one and two cleared.
87:9DEF   8  16   STA $0011,X
87:9DF2   8  16   LDA #$09
87:9DF4   8  16   STA $000B,X       ; Parameter nine is the child's sequence selector.
87:9DF7   8  16   LDA #$42
87:9DF9   8  16   STA $0016,X       ; Group $42.
87:9DFC   8  16   LDA #$01
87:9DFE   8  16   STA $0028,X
87:9E01   8  16   LDA $11
87:9E03   8  16   AND #$40          ; Use the stored facing, not a second player comparison.
87:9E05   8  16   BEQ $87:9E15
87:9E07   8  16   REP #$20
87:9E09  16  16   LDA #$0400
87:9E0C  16  16   STA $001A,X       ; Speed plus four pixels.
87:9E0F  16  16   LDA #$0019
87:9E12  16  16   JMP $9E20         ; Positive offset 25.
```

### 87:9E15

Left and common paths.

```asm
; Source    M   X   Instruction       Interpretation
87:9E15   8  16   REP #$20
87:9E17  16  16   LDA #$FC00
87:9E1A  16  16   STA $001A,X       ; Minus four pixels.
87:9E1D  16  16   LDA #$FFE7        ; Offset minus 25.
87:9E20  16  16   CLC
87:9E21  16  16   ADC $05
87:9E23  16  16   STA $0005,X       ; Integer X only.
87:9E26  16  16   LDA $08
87:9E28  16  16   SEC
87:9E29  16  16   SBC #$0004
87:9E2C  16  16   STA $0008,X       ; Integer Y minus four.
87:9E2F  16  16   LDA #$CE3E
87:9E32  16  16   STA $0020,X       ; DBR-relative descriptor $86:CE3E.
87:9E35  16  16   SEP #$30
87:9E37   8   8   LDA #$55
87:9E39   8   8   JSL $8088A2       ; Issue $55 only after successful activation.
```

### 87:9E3D

Allocation paths reconverge. Failure has X16, success already restored X8.

```asm
; Source    M   X   Instruction       Interpretation
87:9E3D   8  16   SEP #$30          ; Select M8/X8.
```

### 87:9E3F

Optional tick.

```asm
; Source    M   X   Instruction       Interpretation
87:9E3F   8   8   JSL $848EEA       ; Advance before testing the platform latch.
```

### 87:9E43

Shared return.

```asm
; Source    M   X   Instruction       Interpretation
87:9E43   8   8   LDA $2C
87:9E45   8   8   AND #$7F          ; Mask off the initial bit seven.
87:9E47   8   8   BEQ $87:9E4D
87:9E49   8   8   JSL $82C70E       ; Apply integer player displacement as in x1-shared-879d6a.
87:9E4D   8   8   RTS               ; RTS with Z set on skip and clear on transfer. N clear. C and V survive from the mask entry. Low A is zero or updated player Y, D and DBR unchanged.
```

### 87:9ED4

Aim helper from x1-event-1c.

```asm
; Source    M   X   Instruction       Interpretation
87:9ED4   8   8   REP #$20
87:9ED6  16   8   LDA $0BAD
87:9ED9  16   8   SEC
87:9EDA  16   8   SBC $05           ; Player X minus actor X.
87:9EDC  16   8   BCC $87:9EE9
87:9EDE  16   8   SEP #$20          ; No borrow, set facing.
87:9EE0   8   8   LDA #$40
87:9EE2   8   8   ORA $11
87:9EE4   8   8   STA $11
87:9EE6   8   8   JMP $9EF1         ; Return.
```

### 87:9EE9

Player strictly left.

```asm
; Source    M   X   Instruction       Interpretation
87:9EE9  16   8   SEP #$20
87:9EEB   8   8   LDA #$BF
87:9EED   8   8   AND $11
87:9EEF   8   8   STA $11           ; Clear bit six.
87:9EF1   8   8   RTL
```

### 80:F853

Child bridge from x1-actor-17.

```asm
; Source    M   X   Instruction       Interpretation
80:F853   8   8   JSL $83A652       ; Projectile D, independent of parent lifetime.
80:F857   8   8   RTS
```

### 83:A652

Hostile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:A652   8   8   LDX $01
83:A654   8   8   JSR ($A658,X)     ; Two phases.
83:A657   8   8   RTL
```

### 83:A65C

Projectile setup from x1-actor-17.

```asm
; Source    M   X   Instruction       Interpretation
83:A65C   8   8   LDA #$02
83:A65E   8   8   STA $01
83:A660   8   8   STA $27           ; Set health two.
83:A662   8   8   LDA #$01
83:A664   8   8   STA $28
83:A666   8   8   LDA #$02
83:A668   8   8   STA $26
83:A66A   8   8   LDA #$02
83:A66C   8   8   STA $12
83:A66E   8   8   JSL $8280B4       ; Submit before selecting the sequence.
83:A672   8   8   LDA #$60
83:A674   8   8   STA $39           ; Seed 96.
83:A676   8   8   LDA $0B
83:A678   8   8   JSL $848F07       ; Start selector nine. No displacement yet.
83:A67C   8   8   RTS
```

### 83:A67D

Active.

```asm
; Source    M   X   Instruction       Interpretation
83:A67D   8   8   DEC $39           ; Predecrement.
83:A67F   8   8   BNE $83:A684
83:A681   8   8   JMP $A6A5         ; Expiry bypasses movement.
```

### 83:A684

Remaining lifetime.

```asm
; Source    M   X   Instruction       Interpretation
83:A684   8   8   LDA $28
83:A686   8   8   BNE $83:A68C
83:A688   8   8   JSL $849B43       ; Only when +$28 is zero.
83:A68C   8   8   JSL $849B03       ; Body contact before motion.
83:A690   8   8   BNE $83:A6A5
83:A692   8   8   JSL $82823E       ; Move four pixels horizontally.
83:A696   8   8   JSL $848EEA
83:A69A   8   8   JSL $8280B4       ; Visibility test.
83:A69E   8   8   LDA $0E
83:A6A0   8   8   BNE $83:A6B3
83:A6A2   8   8   JMP $A6AF         ; Release on failure.
```

### 83:A6A5

Expiry, contact or visibility failure.

```asm
; Source    M   X   Instruction       Interpretation
83:A6A5   8   8   LDA $16
83:A6A7   8   8   CMP #$28
83:A6A9   8   8   BNE $83:A6AF      ; Group $42 skips the group-$28 burst.
83:A6AB   8   8   JSL $84A4AB       ; Other group only.
83:A6AF   8   8   JSL $8283A3       ; Release hostile slot.
83:A6B3   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-event-1c.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-28.md`
- `docs/parity/native-code/x1/x1-actor-17.md`
- `docs/parity/native-code/x1/x1-actor-slide-cannon.md`
- `docs/levels/type2-runtime-coverage.md`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/native_notes/x1-shared-879d6a.json`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. Start phase six with delay one, marker gate clear and no contact. Variant zero reaches selector three's negative marker on visit 23. Both a full and a free pool spend the shot on 24 and next attempt on 127. Cross the actor during startup to verify the stored facing. For an overlapping $39 actor at phase six the first converted visit skips the tick and the next takes it.
- The stage-four $1C emitter remains open in the X1 type-two inventory. BaseEngine's regular actor switch does not establish this variant-dependent shooting route. The projectile shares the horizontal $13 handler with Turn Cannon, but has its own offset, selector, group and admission order.
- The tests isolate the actor loop with synthetic surface responses. Verify real support geometry, actor ordering and shot timing across full scene dispatch. A linear scan can stop at a different overlapping actor before $39. No other game's factory behavior is inferred.
