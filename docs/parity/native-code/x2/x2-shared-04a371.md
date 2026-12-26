# X2 — Wire Sponge ceiling hook allocation and early recovery

Entry `$04:A371` at file offset `$022371` in the unheadered image. The failure jump in x2-pool-fa37-10 arrives with D on the $23 body, DBR=$06, A8, indexes 16 and Z clear. A failed search leaves X=$1518. For a ready marker, this failure alone clears both action bytes and returns before either animation service. The successful arm installs one $10 projectile and attempts up to eleven smaller $1F records. Even zero free links still commits the new shape and marker state. A missing marker only advances the old animation. The caller uses binary arithmetic and finishes with byte registers.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Wire Sponge at D | +$02 | 2 | Two separate action bytes. A full projectile pool clears both. | `04:A2BA`, `04:A373`, `04:A375` |
| Wire Sponge at D | +$0F | 1 | Frame marker. Bit six admits the hook request. | `04:A2B1` |
| Wire Sponge at D | +$11 | 1 | Object attribute copied to both families. Bit six mirrors the X offsets. | `04:A2D9`, `04:A2E3`, `04:A31D`, `04:A327` |
| Wire Sponge at D | +$20 | 2 | Shape selector after main allocation. | `04:A35C` |
| Wire Sponge at D | +$33 | 1 | Prior link signal reset on success. | `04:A36A` |
| Wire Sponge at D | +$39 | 1 | Success byte written after animation setup. | `04:A368` |
| Projectile at X | +$38 | 2 | Owner base from D. | `04:A2FA` |
| Small link at X | +$02 | 2 | Owner base in the small record format. | `04:A33E` |
| Small link at X | +$0C | 1 | Index from zero through ten on a full run. | `04:A347` |
| Long WRAM | $7F:CD90 | 1 | Successful link count across this call. | `04:A301`, `04:A343`, `04:A34A`, `04:A34F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:A35A` | `9D C9` | `06` | `06:C99D` | `04:A359` | Immediate contact record selected on success. |
| `04:A2B6` | `6C A3` | `04` | `04:A36C` | `04:A2B5` | An unready frame reaches the ordinary animation tick. |
| `04:A2BF` | `1C DB 00` | encoded | `00:DB1C` | `04:A2BE` | Test eight word headers from $1318 at stride $40. |
| `04:A2C5` | `71 A3` | `04` | `04:A371` | `04:A2C4` | Undo this action only when the main request fails. |
| `04:A306` | `97 DA 00` | encoded | `00:DA97` | `04:A305` | Scan forty word headers at $1818 with stride $20. |
| `04:A363` | `90 C6 08` | encoded | `08:C690` | `04:A362` | Load animation 12. |
| `04:A36D` | `73 C6 08` | encoded | `08:C673` | `04:A36C` | Advance the current animation once. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:A2B1

Gate on the current frame marker.

```asm
; Source    M   X   Instruction       Interpretation
04:A2B1   8   8   BIT $0F           ; Read V from marker bit six.
04:A2B3   8   8   BVS $04:A2B8
04:A2B5   8   8   JMP $A36C         ; An unready frame reaches the ordinary animation tick.
```

### 04:A2B8

Previously identified projectile request and its failure jump.

```asm
; Source    M   X   Instruction       Interpretation
04:A2B8   8   8   LDA #$04
04:A2BA   8   8   STA $03           ; Set the next subphase before checking capacity.
04:A2BC   8   8   REP #$10
04:A2BE   8  16   JSL $00DB1C       ; Test eight word headers from $1318 at stride $40.
04:A2C2   8  16   BEQ $04:A2C7      ; Z set leaves X pointing at the first available record.
04:A2C4   8  16   JMP $A371         ; Undo this action only when the main request fails.
```

### 04:A2C7

Install the ceiling hook and clear the link counter.

```asm
; Source    M   X   Instruction       Interpretation
04:A2C7   8  16   INC $0000,X       ; Claim the zero low byte.
04:A2CA   8  16   LDA #$10
04:A2CC   8  16   STA $000A,X
04:A2CF   8  16   LDA #$04
04:A2D1   8  16   STA $000B,X       ; ID $10, subtype offset $04.
04:A2D4   8  16   LDA $18
04:A2D6   8  16   STA $0018,X
04:A2D9   8  16   LDA $11
04:A2DB   8  16   STA $0011,X       ; Copy the full attribute after the graphics byte.
04:A2DE   8  16   REP #$20
04:A2E0  16  16   LDA #$0006
04:A2E3  16  16   BIT $10           ; Word BIT reads V from +$11 bit six.
04:A2E5  16  16   BVC $04:A2EA
04:A2E7  16  16   LDA #$FFFA        ; Facing set subtracts six pixels.
04:A2EA  16  16   CLC
04:A2EB  16  16   ADC $05
04:A2ED  16  16   STA $0005,X       ; Write integer X with word wrap.
04:A2F0  16  16   LDA $08
04:A2F2  16  16   SEC
04:A2F3  16  16   SBC #$002A        ; Hook height is 42 pixels above the body.
04:A2F6  16  16   STA $0008,X
04:A2F9  16  16   TDC
04:A2FA  16  16   STA $0038,X       ; The projectile stores D at +$38.
04:A2FD  16  16   SEP #$20
04:A2FF   8  16   LDA #$00
04:A301   8  16   STA $7FCD90       ; The first link receives index zero.
```

### 04:A305

Optional links with a different parent field and offset.

```asm
; Source    M   X   Instruction       Interpretation
04:A305   8  16   JSL $00DA97       ; Scan forty word headers at $1818 with stride $20.
04:A309   8  16   BNE $04:A357      ; An exhausted link pool skips straight to shape setup.
04:A30B   8  16   INC $0000,X
04:A30E   8  16   LDA #$1F
04:A310   8  16   STA $000A,X
04:A313   8  16   LDA #$04
04:A315   8  16   STA $000B,X       ; ID $1F and parameter $04 in the small pool.
04:A318   8  16   LDA $18
04:A31A   8  16   STA $0018,X
04:A31D   8  16   LDA $11
04:A31F   8  16   STA $0011,X
04:A322   8  16   REP #$20
04:A324  16  16   LDA #$0007
04:A327  16  16   BIT $10           ; Mirror around the same direction bit.
04:A329  16  16   BVC $04:A32E
04:A32B  16  16   LDA #$FFF9
04:A32E  16  16   CLC
04:A32F  16  16   ADC $05
04:A331  16  16   STA $0005,X       ; Store body X plus or minus seven.
04:A334  16  16   LDA $08
04:A336  16  16   SEC
04:A337  16  16   SBC #$0026        ; Start each link 38 pixels above the body.
04:A33A  16  16   STA $0008,X
04:A33D  16  16   TDC
04:A33E  16  16   STA $0002,X       ; The small record stores the body pointer at +$02.
04:A341  16  16   SEP #$20
04:A343   8  16   LDA $7FCD90
04:A347   8  16   STA $000C,X       ; Assign the current ordinal.
04:A34A   8  16   LDA $7FCD90
04:A34E   8  16   INC A
04:A34F   8  16   STA $7FCD90       ; Increment the shared count only on success.
04:A353   8  16   CMP #$0B
04:A355   8  16   BNE $04:A305      ; Stop after the eleventh record.
```

### 04:A357

Commit the hook state even if the first link failed.

```asm
; Source    M   X   Instruction       Interpretation
04:A357   8  16   REP #$20
04:A359  16  16   LDA #$C99D        ; Select the ceiling contact shape.
04:A35C  16  16   STA $20
04:A35E  16  16   SEP #$30          ; Return to byte A and indexes.
04:A360   8   8   LDA #$0C
04:A362   8   8   JSL $08C690       ; Load animation 12.
04:A366   8   8   LDA #$03
04:A368   8   8   STA $39           ; Write three after the animation reload.
04:A36A   8   8   STZ $33           ; Clear the prior link signal.
```

### 04:A36C

Normal exit.

```asm
; Source    M   X   Instruction       Interpretation
04:A36C   8   8   JSL $08C673       ; Advance the current animation once.
04:A370   8   8   RTS
```

### 04:A371

Main allocation failure only.

```asm
; Source    M   X   Instruction       Interpretation
04:A371   8  16   SEP #$10          ; Drop the high bytes of both indexes. The failed allocator left A8.
04:A373   8   8   STZ $02           ; Reset the action and its subphase without changing Z or C.
04:A375   8   8   STZ $03
04:A377   8   8   RTS               ; Return before loading or advancing any animation.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-fa37-10.md`
- `docs/parity/native-code/x2/x2-wire-sponge.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp.Bosses.X2/Controllers/WireSpongeControl.cs`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- WireSpongeControl.Climb enters Choose with AdvanceAnimation cleared on MainSlot failure. Its Hook success branch requests a ceiling hook, links, animation 12 and the ceiling shape. Compare the partial-link result with a bounded shared pool, including the global count retained after a main allocation failure.
- Fill every projectile header with $0100 and toggle marker bit six. Failure leaves X=$18, C set, A low=1, Z clear and the old +$39 and $7F:CD90 intact. Free just the last main slot, mirror both offsets near zero and supply zero, one, ten, eleven or twelve free small records. Stop the animation services at their call boundaries to check order and arguments.
- The tests cover allocation and initialization. Child updates, link lifetime and the subsequent timing of the marker still require frame traces.
