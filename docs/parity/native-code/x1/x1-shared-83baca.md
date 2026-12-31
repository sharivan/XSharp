# X1 — Armored Armadillo shock slide and five mirrored armor fragments

X1 USA v1.0, $83:BACA at headerless file offset $01BACA. After a pretested shock hold the boss shares a second timer between gravity and sliding, then requests up to five small effects in descending table order. Facing bit six negates both the horizontal offset and the horizontal velocity. Pool exhaustion ends emission but cannot prevent armor loss. The effect initializer retains these velocities because all five subtypes have bit seven clear. This differs from the four random pieces of a rock burst at $83:BB38. A second caller at $83:BB38 supplies six rock subtypes. The same reader selects group $63 with script table $AF:CE13. The 24 bytes start at file $0360B5. Subtype $23 between these two series is outside both controls.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 2 | Action and reaction substate. | `83:B826`, `83:B84F`, `83:B8FD`, `83:B8D7` |
| Actor direct page | +$11 | 1 | Facing bit six negates horizontal position delta and velocity. | `83:BAEB`, `83:BAF3`, `83:BB0E`, `83:BB11` |
| Actor direct page | +$33 | 1 | Armor loss count, incremented after all attempts. | `83:B8D3` |
| Actor direct page | +$3A | 1 | Delay shared by shock hold, gravity and slide. | `83:B853`, `83:B894`, `83:B8F9`, `83:B903`, `83:B905`, `83:B8CC` |
| Actor direct page | +$3D | 1 | Descending piece index. | `83:BACC`, `83:BADC`, `83:BAE7`, `83:BB31` |
| Small effect D or X | +$05 | 2 | Integer X after mirrored offset. | `83:BB02` |
| Small effect D or X | +$08 | 2 | Integer Y after offset. | `83:BB0B` |
| Small effect D or X | +$0A | 2 | ID $2B and subtype, later parity mask. | `83:BAD9`, `83:BAE1`, `83:F9AC` |
| Small effect D or X | +$0C | 2 | Zero disables bounce. | `83:BB24`, `83:F9B7` |
| Small effect D or X | +$11 | 1 | Inherited bits $70. | `83:BAEF`, `83:F964` |
| Small effect D or X | +$1A | 4 | Horizontal and upward vertical velocity. | `83:BB1B`, `83:BB21`, `83:F9DA` |
| Small effect D or X | +$1E | 2 | Vertical and horizontal acceleration. | `83:BB29`, `83:BB2E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:B82B` | `39 B8` | `83` | `83:B839` | `83:B828` | Offset $00. Ordinary setup. |
| `83:B82D` | `48 B8` | `83` | `83:B848` | `83:B828` | Offset $02. Shock setup. |
| `83:B82F` | `78 B8` | `83` | `83:B878` | `83:B828` | Offset $04. Ordinary fall. |
| `83:B831` | `97 B8` | `83` | `83:B897` | `83:B828` | Offset $06. Ordinary slide. |
| `83:B833` | `E3 B8` | `83` | `83:B8E3` | `83:B828` | Offset $08. Shock hold. |
| `83:B835` | `78 B8` | `83` | `83:B878` | `83:B828` | Offset $0A. Shock fall. |
| `83:B837` | `C0 B8` | `83` | `83:B8C0` | `83:B828` | Offset $0C. Shock slide. |
| `83:B84B` | `C8 B9` | `83` | `83:B9C8` | `83:B84A` | Request eight. |
| `83:B879` | `E8 81 82` | encoded | `82:81E8` | `83:B878` | Vertical acceleration and motion. |
| `83:B87D` | `EA 8E 84` | encoded | `84:8EEA` | `83:B87C` | Pose advance. |
| `83:B881` | `BE 91 84` | encoded | `84:91BE` | `83:B880` | Terrain. |
| `83:B8E4` | `EA 8E 84` | encoded | `84:8EEA` | `83:B8E3` | Advance the pose before testing fresh data. |
| `83:B8F6` | `A2 88 80` | encoded | `80:88A2` | `83:B8F5` | Command $47 on a new negative marker. |
| `83:B8C1` | `3E 82 82` | encoded | `82:823E` | `83:B8C0` | Horizontal motion before the timer check. |
| `83:B8C5` | `EA 8E 84` | encoded | `84:8EEA` | `83:B8C4` | Advance script. |
| `83:B8C9` | `BE 91 84` | encoded | `84:91BE` | `83:B8C8` | Resolve terrain. |
| `83:B8D1` | `CA BA` | `83` | `83:BACA` | `83:B8D0` | The burst reads final coordinates and the old armor state. |
| `83:B8DE` | `C8 B9` | `83` | `83:B9C8` | `83:B8DD` | Request zero with the exposed script map. |
| `83:BACF` | `D3 82 82` | encoded | `82:82D3` | `83:BACE` | Use the first free $20-byte small slot between $1928 and $1CE8. First call has byte indexes and retries have word indexes. |
| `80:F523` | `45 F9 83` | encoded | `83:F945` | `80:F522` | Separate small effect direct page. |
| `83:F98A` | `86 90 84` | encoded | `84:9086` | `83:F989` | Other subtypes only. Horizontal draw. |
| `83:F997` | `86 90 84` | encoded | `84:9086` | `83:F996` | Other subtypes only. Vertical draw. |
| `83:F9B2` | `07 8F 84` | encoded | `84:8F07` | `83:F9B1` | Tail selection at M8/X16. No position step on initialization. |
| `83:F9D1` | `6E 80 82` | encoded | `82:806E` | `83:F9D0` | Check the 64-pixel camera margin before motion. |
| `83:F9D7` | `98 83 82` | encoded | `82:8398` | `83:F9D6` | Outside free the slot. |
| `83:F9DB` | `74 81 82` | encoded | `82:8174` | `83:F9DA` | Subtract $40 from vertical speed and integrate the supplied horizontal velocity. |
| `83:F9DF` | `EA 8E 84` | encoded | `84:8EEA` | `83:F9DE` | Tick pose. |
| `83:F9F0` | `B4 80 82` | encoded | `82:80B4` | `83:F9EF` | Submit after motion. |
| `83:B86B` | `4F C9` | `86` | `86:C94F` | `83:B86A` | Body descriptor. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C9B0` | `0349B0` | `83:BAF6` | 5 | 2 | 2 | 10 | X deltas by ascending index. -12, -12, -5, 17, 7. |
| `86:C9BA` | `0349BA` | `83:BB05` | 5 | 2 | 2 | 10 | Y deltas. 5, 5, -6, 8, -6. |
| `86:C9C4` | `0349C4` | `83:BB12` | 5 | 2 | 2 | 10 | Signed 8.8 X speeds before mirroring, in subpixels. -848, -488, -252, 840, 291. |
| `86:C9CE` | `0349CE` | `83:BB1E` | 5 | 2 | 2 | 10 | Upward 8.8 speeds in subpixels. 768, 800, 1074, 599, 1334. |
| `86:E09D` | `03609D` | `83:F95A`, `83:F977`, `83:F9AE`, `83:F972` | 5 | 4 | 1 + 1 + 1 + 1 | 20 | Operand `86:E025`, first byte index 120. Subtypes $1E through $22. Resource, group, selector and list offset in the shared four-byte directory. |
| `86:E0B5` | `0360B5` | `83:F95A`, `83:F977`, `83:F9AE`, `83:F972` | 6 | 4 | 1 + 1 + 1 + 1 | 24 | Operand `86:E025`, first byte index 144. Rock subtypes $24..$29. All four readers run with DBR $86, A8/Y16, Y = 144..164 by four. No speed redraw at initialization. Slot parity replaces the parameter, leaving the selected script pointer at +$14. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:B826

Reaction action eight. Boss direct page, DBR $86, M8/X8 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
83:B826   8   8   LDX $03
83:B828   8   8   JMP ($B82B,X)     ; The shock chain uses offsets two, eight, ten and twelve.
```

### 83:B848

Shock setup from x1-service-83b9c8.

```asm
; Source    M   X   Instruction       Interpretation
83:B848   8   8   LDA #$08
83:B84A   8   8   JSR $B9C8         ; Request eight.
83:B84D   8   8   LDA #$08
83:B84F   8   8   STA $03           ; Select shock hold offset eight before testing the floor on later visits.
83:B851   8   8   LDA #$5A
83:B853   8   8   STA $3A           ; Delay 90.
83:B855   8   8   LDA $11
83:B857   8   8   ASL A
83:B858   8   8   ASL A             ; Carry receives facing.
83:B859   8   8   REP #$20
83:B85B  16   8   LDA #$0100
83:B85E  16   8   BCC $83:B863
83:B860  16   8   LDA #$FF00
83:B863  16   8   STA $1A           ; Horizontal plus one facing left and minus one facing right.
83:B865  16   8   LDA #$0100
83:B868  16   8   STA $1C           ; Vertical plus one.
83:B86A  16   8   LDA #$C94F
83:B86D  16   8   STA $20           ; Restore body collision descriptor.
83:B86F  16   8   SEP #$20
83:B871   8   8   LDA #$FF
83:B873   8   8   STA $2F
83:B875   8   8   STZ $37           ; Clear protection.
83:B877   8   8   RTS
```

### 83:B878

Gravity path, reached at reaction offsets four or ten.

```asm
; Source    M   X   Instruction       Interpretation
83:B878   8   8   JSL $8281E8       ; Vertical acceleration and motion.
83:B87C   8   8   JSL $848EEA
83:B880   8   8   JSL $8491BE       ; Terrain.
83:B884   8   8   LDA $2B
83:B886   8   8   AND #$04
83:B888   8   8   BEQ $83:B890      ; Floor advances by two.
83:B88A   8   8   INC $03
83:B88C   8   8   INC $03
83:B88E   8   8   STZ $2F
83:B890   8   8   LDA $3A
83:B892   8   8   BEQ $83:B896
83:B894   8   8   DEC $3A           ; Consume one delay tick if present, including on landing.
83:B896   8   8   RTS
```

### 83:B8E3

Shock hold at offset eight.

```asm
; Source    M   X   Instruction       Interpretation
83:B8E3   8   8   JSL $848EEA       ; Advance the pose before testing fresh data.
83:B8E7   8   8   LDA $17
83:B8E9   8   8   BPL $83:B8F9      ; Only newly published rows enter the marker test.
83:B8EB   8   8   AND #$7F
83:B8ED   8   8   STA $17           ; Consume freshness.
83:B8EF   8   8   LDA $0F
83:B8F1   8   8   BPL $83:B8F9
83:B8F3   8   8   LDA #$47
83:B8F5   8   8   JSL $8088A2       ; Command $47 on a new negative marker.
83:B8F9   8   8   LDA $3A
83:B8FB   8   8   BNE $83:B905      ; Test before decrement.
83:B8FD   8   8   INC $03
83:B8FF   8   8   INC $03           ; Advance to gravity offset ten.
83:B901   8   8   LDA #$14
83:B903   8   8   STA $3A           ; Set 20.
83:B905   8   8   DEC $3A           ; Immediately decrement, leaving 19 for gravity and slide together.
83:B907   8   8   RTS
```

### 83:B8C0

Offset twelve from x1-service-83b9c8.

```asm
; Source    M   X   Instruction       Interpretation
83:B8C0   8   8   JSL $82823E       ; Horizontal motion before the timer check.
83:B8C4   8   8   JSL $848EEA       ; Advance script.
83:B8C8   8   8   JSL $8491BE       ; Resolve terrain.
83:B8CC   8   8   LDA $3A
83:B8CE   8   8   BNE $83:B8E0      ; Any old nonzero count delays emission.
83:B8D0   8   8   JSR $BACA         ; The burst reads final coordinates and the old armor state.
83:B8D3   8   8   INC $33           ; Commit armor loss even on a full pool.
83:B8D5   8   8   LDA #$04
83:B8D7   8   8   STA $02           ; Return to wait action four, offset zero.
83:B8D9   8   8   STZ $03
83:B8DB   8   8   LDA #$00
83:B8DD   8   8   JMP $B9C8         ; Request zero with the exposed script map.
```

### 83:B8E0

Delay pending.

```asm
; Source    M   X   Instruction       Interpretation
83:B8E0   8   8   DEC $3A           ; Decrement and return without a burst.
83:B8E2   8   8   RTS
```

### 83:BACA

Armor burst.

```asm
; Source    M   X   Instruction       Interpretation
83:BACA   8   8   LDA #$04
83:BACC   8   8   STA $3D           ; Start at index four. Index zero will also run.
83:BACE   8   8   JSL $8282D3       ; Use the first free $20-byte small slot between $1928 and $1CE8. First call has byte indexes and retries have word indexes.
```

### 83:BAD2

Allocator returns M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
83:BAD2   8  16   BNE $83:BB35      ; Stop at the first failure. The remaining index stays nonnegative.
83:BAD4   8  16   INC $0000,X       ; Activate.
83:BAD7   8  16   LDA #$2B
83:BAD9   8  16   STA $000A,X       ; Small effect $2B.
83:BADC   8  16   LDA $3D
83:BADE   8  16   CLC
83:BADF   8  16   ADC #$1E
83:BAE1   8  16   STA $000B,X       ; Subtype $22 down through $1E.
83:BAE4   8  16   LDA #$00
83:BAE6   8  16   XBA               ; Clear B before transferring the byte index to Y16.
83:BAE7   8  16   LDA $3D
83:BAE9   8  16   ASL A
83:BAEA   8  16   TAY               ; Y = twice index.
83:BAEB   8  16   LDA $11
83:BAED   8  16   AND #$70
83:BAEF   8  16   STA $0011,X       ; Inherit bits four through six.
83:BAF2   8  16   ASL A
83:BAF3   8  16   ASL A             ; Carry = facing bit six.
83:BAF4   8  16   REP #$20
83:BAF6  16  16   LDA $C9B0,Y       ; Signed horizontal offset.
83:BAF9  16  16   BCC $83:BAFF
83:BAFB  16  16   EOR #$FFFF
83:BAFE  16  16   INC A
83:BAFF  16  16   CLC               ; Reset carry after the optional negation.
83:BB00  16  16   ADC $05
83:BB02  16  16   STA $0005,X       ; Copy only the integer X.
83:BB05  16  16   LDA $C9BA,Y
83:BB08  16  16   CLC
83:BB09  16  16   ADC $08
83:BB0B  16  16   STA $0008,X       ; Add the unmirrored vertical offset to integer Y.
83:BB0E  16  16   LDA $10           ; The high byte of the word at +$10 is the original facing byte.
83:BB10  16  16   ASL A
83:BB11  16  16   ASL A             ; Word ASL twice recovers bit six in C.
83:BB12  16  16   LDA $C9C4,Y
83:BB15  16  16   BCC $83:BB1B      ; Mirror horizontal velocity on the same facing.
83:BB17  16  16   EOR #$FFFF
83:BB1A  16  16   INC A
83:BB1B  16  16   STA $001A,X
83:BB1E  16  16   LDA $C9CE,Y
83:BB21  16  16   STA $001C,X       ; Vertical velocity always upward.
83:BB24  16  16   STZ $000C,X       ; Disable the optional bounce plane.
83:BB27  16  16   SEP #$20
83:BB29   8  16   STZ $001F,X       ; No horizontal acceleration.
83:BB2C   8  16   LDA #$40
83:BB2E   8  16   STA $001E,X       ; Gravity $40.
83:BB31   8  16   DEC $3D
83:BB33   8  16   BPL $83:BACE      ; Repeat until four through zero are all consumed or the pool is full.
83:BB35   8  16   SEP #$10          ; Normalize X. Complete burst leaves +$3D = $FF, N set from DEC. A and indices are scratch, D and DBR unchanged.
83:BB37   8   8   RTS
```

### 80:F522

Effect relay from x1-shared-84b791.

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $83F945       ; Separate small effect direct page.
80:F526   8   8   RTS
```

### 83:F945

Shared effect initializer. Only positive subtypes are emitted here.

```asm
; Source    M   X   Instruction       Interpretation
83:F945   8   8   LDA $01
83:F947   8   8   BNE $83:F9B5
83:F949   8   8   INC $01
83:F94B   8   8   REP #$30
83:F94D  16  16   LDA $0B
83:F94F  16  16   AND #$007F        ; Low seven parameter bits.
83:F952  16  16   ASL A
83:F953  16  16   ASL A
83:F954  16  16   TAY               ; Four bytes per record.
83:F955  16  16   SEP #$20
83:F957   8  16   LDA #$00
83:F959   8  16   XBA
83:F95A   8  16   LDA $E025,Y       ; DBR $86. Shed armor selects resource $5D. Rock subtypes $24..$29 select $5E.
83:F95D   8  16   TAX
83:F95E   8  16   LDA $7F8200,X
83:F962   8  16   STA $18
83:F964   8  16   LDA $11
83:F966   8  16   AND #$70          ; Keep inherited bits four through six.
83:F968   8  16   STA $11
83:F96A   8  16   LDA $7F8300,X
83:F96E   8  16   AND #$0F
83:F970   8  16   TSB $11
83:F972   8  16   LDA $E028,Y       ; Queue offset zero.
83:F975   8  16   STA $12
83:F977   8  16   LDA $E026,Y       ; Group $62 for shed armor, $63 for the rocks.
83:F97A   8  16   STA $16
83:F97C   8  16   STZ $10
83:F97E   8  16   REP #$20
83:F980  16  16   BIT $0A           ; Word BIT uses the parameter's top bit for N.
83:F982  16  16   BPL $83:F9A3      ; Skip all random draws and velocity replacements.
83:F984  16  16   LDA #$0030
83:F987  16  16   STA $1E
83:F989  16  16   JSL $849086       ; Other subtypes only. Horizontal draw.
83:F98D  16  16   AND #$000E
83:F990  16  16   TAX
83:F991  16  16   LDA $E1D5,X
83:F994  16  16   STA $1A
83:F996  16  16   JSL $849086       ; Other subtypes only. Vertical draw.
83:F99A  16  16   AND #$000E
83:F99D  16  16   TAX
83:F99E  16  16   LDA $E1E5,X
83:F9A1  16  16   STA $1C
83:F9A3  16  16   TDC
83:F9A4  16  16   SEC
83:F9A5  16  16   SBC #$1928
83:F9A8  16  16   SEP #$20
83:F9AA   8  16   AND #$20
83:F9AC   8  16   STA $0B           ; Reuse parameter for alternating visibility, according to slot parity.
83:F9AE   8  16   LDA $E027,Y       ; Shed armor in emission order $10, $11, $13, $14 and $12. The six rock subtypes give scripts 4, 5, 6, 4, 5, 6.
83:F9B1   8  16   JML $848F07       ; Tail selection at M8/X16. No position step on initialization.
```

### 83:F9B5

Later effect visit.

```asm
; Source    M   X   Instruction       Interpretation
83:F9B5   8   8   REP #$20
83:F9B7  16   8   LDA $0C
83:F9B9  16   8   BEQ $83:F9CC      ; A zero plane skips bounce.
83:F9BB  16   8   CMP $08
83:F9BD  16   8   BCS $83:F9CC
83:F9BF  16   8   STA $08
83:F9C1  16   8   STZ $0C
83:F9C3  16   8   LDA $1C
83:F9C5  16   8   EOR #$FFFF
83:F9C8  16   8   INC A
83:F9C9  16   8   LSR A
83:F9CA  16   8   STA $1C
83:F9CC  16   8   SEP #$20
83:F9CE   8   8   INC $10           ; Increment local tick.
83:F9D0   8   8   JSL $82806E       ; Check the 64-pixel camera margin before motion.
83:F9D4   8   8   BCC $83:F9DA
83:F9D6   8   8   JML $828398       ; Outside free the slot.
```

### 83:F9DA

Inside.

```asm
; Source    M   X   Instruction       Interpretation
83:F9DA   8   8   JSL $828174       ; Subtract $40 from vertical speed and integrate the supplied horizontal velocity.
83:F9DE   8   8   JSL $848EEA       ; Tick pose.
83:F9E2   8   8   LDA $10
83:F9E4   8   8   LSR A             ; Carry = local tick parity.
83:F9E5   8   8   LDX $0B
83:F9E7   8   8   BEQ $83:F9ED
83:F9E9   8   8   BCS $83:F9F3      ; Odd slot suppresses odd ticks.
83:F9EB   8   8   BRA $83:F9EF      ; Present the other ticks.
```

### 83:F9ED

Even slot or admitted odd slot.

```asm
; Source    M   X   Instruction       Interpretation
83:F9ED   8   8   BCC $83:F9F3      ; Even slot suppresses even ticks.
83:F9EF   8   8   JML $8280B4       ; Submit after motion.
```

### 83:F9F3

Skipped.

```asm
; Source    M   X   Instruction       Interpretation
83:F9F3   8   8   RTL               ; No submission.
```

## Sources

- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-service-83b9c8.md`
- `docs/parity/native-code/x1/x1-shared-84b791.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-22.md`
- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharp.Bosses.X1/ArmadilloShot.cs`
- `XSharp.Tests/X1ArmoredArmadilloControlTests.cs`
- `tools/parity/native_notes/x1-shared-83b3c7.json`
- `tools/parity/test_x1_bank03.py`
- `tools/parity/test_x1_armadillo.py`

## Open questions

- Regression case. Face right with two free slots. The first two X deltas become minus seven and minus 17 and their X speeds become minus 291 and minus 840. Both survive the first effect update without an RNG draw. A full pool still increments +$33 and selects exposed pose zero. Compare a landing on the first versus a later shock-fall visit.
- ArmadilloFragment.Shed in ArmadilloShot.cs mirrors the horizontal position for right-facing owners but passes vx[i] to Armadillo.Offset unchanged. The native second carry test mirrors that velocity too. ArmoredArmadilloControl.React enters ShockFall before ShockHold. The native offset-two setup selects hold eight, then gravity ten, then slide twelve. The total horizontal movement count depends on time spent awaiting the floor.
- The tests use a fixture for floor timing. Record real contact flags, the position immediately after landing and the first moved fragment in each orientation. The native culling helper accepts a 64-pixel margin while ArmadilloFragment.OnThink uses a narrower box. No X2 or X3 fragment mapping is inferred.
