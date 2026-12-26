# X2 — Crystal Snail trail request cadence and 32 velocity pairs

Entry `$07:C021` at file offset `$03C021` in the unheadered image. The ascent and dive tails jump here after movement. D is the body, DBR=$06 and A and indexes enter as bytes. Odd frames skip both requests. Multiples of 32 submit CPU request $0B before searching the small pool. On every even frame $00:DA97 tries forty headers. A successful call leaves X wide for the writes. The local velocity index is ((angle + spin) AND 511) shifted right four, negated if +$39 bit six is clear, then biased by sixteen modulo 32. Each record has two signed words. The attempted paths return with byte registers.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09CC | 1 | Logic frame gates the request and allocation. | `07:C021` |
| Snail body at D | +$39 | 1 | Facing bit six selects direct or mirrored sector. | `07:C06B` |
| Snail body at D | +$3B | 2 | Current rotation angle. | `07:C05D` |
| Snail body at D | +$3E | 2 | Rotation increment added before quantization. | `07:C060` |
| Small record at X | +$0A | 2 | Family $10 and parameter $10. | `07:C03D`, `07:C040` |
| Small record at X | +$02 | 1 | Additional initialization byte $10. | `07:C045` |
| Small record at X | +$11 | 1 | Inherited attribute with bits one and two forced to one and zero. | `07:C04E` |
| Small record at X | +$1A | 4 | Signed horizontal and upward speeds. | `07:C084`, `07:C08A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B87C` | `21 C0` | `07` | `07:C021` | `07:B87B` | Return through the trail service. |
| `07:B9D5` | `21 C0` | `07` | `07:C021` | `07:B9D4` | Return through the same service. |
| `07:C02F` | `1E 85 00` | encoded | `00:851E` | `07:C02E` | Submit CPU request eleven. |
| `07:C033` | `97 DA 00` | encoded | `00:DA97` | `07:C032` | Search the forty small slots, returning X16. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F324` | `037324` | `07:C081`, `07:C087` | 32 | 4 | 2 + 2 | 128 | Thirty-two signed horizontal and upward velocity pairs indexed by four times the sector. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B87B

Ascent tail.

```asm
; Source    M   X   Instruction       Interpretation
07:B87B   8   8   JMP $C021         ; Return through the trail service.
```

### 07:B9D4

Dive tail.

```asm
; Source    M   X   Instruction       Interpretation
07:B9D4   8   8   JMP $C021         ; Return through the same service.
```

### 07:C021

Even-frame gate and periodic request.

```asm
; Source    M   X   Instruction       Interpretation
07:C021   8   8   LDA $09CC
07:C024   8   8   BIT #$01
07:C026   8   8   BNE $07:C08F      ; Odd frames return immediately.
07:C028   8   8   BIT #$1E
07:C02A   8   8   BNE $07:C032      ; With bit zero already clear, only zero low five bits request the command.
07:C02C   8   8   LDA #$0B
07:C02E   8   8   JSL $00851E       ; Submit CPU request eleven.
07:C032   8   8   JSL $00DA97       ; Search the forty small slots, returning X16.
```

### 07:C036

Claim and initialize the effect.

```asm
; Source    M   X   Instruction       Interpretation
07:C036   8  16   BNE $07:C08D      ; Exhaustion joins the width reset.
07:C038   8  16   INC $0000,X
07:C03B   8  16   LDA #$10
07:C03D   8  16   STA $000A,X       ; Set ID $10.
07:C040   8  16   STA $000B,X       ; Set subtype $10 too.
07:C043   8  16   LDA #$10
07:C045   8  16   STA $0002,X       ; Set child +$02 independently.
07:C048   8  16   LDA $11
07:C04A   8  16   AND #$F9
07:C04C   8  16   ORA #$02
07:C04E   8  16   STA $0011,X       ; Copy the masked attribute.
07:C051   8  16   REP #$20
07:C053  16  16   LDA $05
07:C055  16  16   STA $0005,X       ; Copy integer X.
07:C058  16  16   LDA $08
07:C05A  16  16   STA $0008,X       ; Copy integer Y.
07:C05D  16  16   LDA $3B
07:C05F  16  16   CLC
07:C060  16  16   ADC $3E           ; Add the rotation step before taking nine bits.
07:C062  16  16   AND #$01FF
07:C065  16  16   LSR A
07:C066  16  16   LSR A
07:C067  16  16   LSR A
07:C068  16  16   LSR A             ; The fourth shift leaves a sector from zero through 31.
07:C069  16  16   SEP #$20
07:C06B   8  16   BIT $39
07:C06D   8  16   BVS $07:C075      ; Facing set retains the sector.
07:C06F   8  16   EOR #$FF
07:C071   8  16   INC A
07:C072   8  16   CLC
07:C073   8  16   ADC #$20          ; Otherwise take 32 minus the sector in byte arithmetic.
07:C075   8  16   REP #$20
07:C077  16  16   CLC
07:C078  16  16   ADC #$0010        ; Add sixteen before the final modulo.
07:C07B  16  16   AND #$001F
07:C07E  16  16   ASL A
07:C07F  16  16   ASL A
07:C080  16  16   TAY               ; Y is the four-byte table offset.
07:C081  16  16   LDA $F324,Y
07:C084  16  16   STA $001A,X       ; Store signed horizontal speed.
07:C087  16  16   LDA $F326,Y
07:C08A  16  16   STA $001C,X       ; Store native signed upward speed.
```

### 07:C08D

Common attempted exit.

```asm
; Source    M   X   Instruction       Interpretation
07:C08D  16  16   SEP #$30          ; Force byte A and indexes on either attempted path.
07:C08F   8   8   RTS               ; Odd frames can also reach this RTS directly.
```

## Sources

- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `docs/bosses/review/crystal-snail/Timing.md`
- `XSharp.Bosses.X2/CrystalSnailShot.cs`
- `XSharp.Tests/X2CrystalSnailProjectileTests.cs`
- `tools/parity/test_x2_bank07_scene_bosses.py`

## Open questions

- CrystalSnailControl.Trail and CrystalSnailShot.Handle agree with the two cadences and signed component lookup after reversing native Y for screen coordinates. The CPU also writes three $10 bytes at distinct offsets and normalizes the attribute with ($11 AND $F9) OR 2. Compare those fields with the first child update before assigning the same lifetime.
- Test both tail callers with all slots occupied around frame 32. The request still fires before a failed search. Exercise both facing values on the first and last fine angle of every sector, including wrap from a negative intermediate angle. Compare all 32 velocity pairs with the host quarter-wave component formula. These tests leave the CPU request as an intercepted sink.
