# X3 — Scene phase ten, conditional fixed-color setup and the 64-byte publication limit

$07:FDD6 (headerless file offset $03FDD6). Only a window result of one at $00:AD40 starts the color setup. It stages 73 bytes at $0962, nine beyond the ordinary interrupt source span. Channel six points at $0912. Its first 64 published bytes describe 213 lines, then $0952 contains the start of the staged window. This difference is observable in CPU memory. Scanline timing and visible color are open. D=$00D6 on the nested call, DBR=$06, M8/X8. Both copies force 16-bit registers temporarily.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scene D=$0000 | +$D4 | 1 | Even byte offset into $00:AC60. | `00:AC55`, `00:ACF6`, `00:AD47`, `00:AD4A` |
| Temporary D=$00D6 | +$00 | 8 | Left, right, top and bottom as words. The shared service mutates clamped edges. | `00:AC0B`, `00:AC10`, `00:AC15`, `00:AC1A`, `00:AD25`, `00:AD31`, `00:AD3A` |
| Low WRAM | $00C9 | 2 | Color selection and subtraction shadows. | `07:FDD6`, `07:FDDB` |
| Low WRAM | $08D8 | 7 | Channel six descriptor set on phase completion. | `07:FDE4`, `07:FDEA` |
| Low WRAM | $0962 | 73 | Initial 64 bytes can be copied to $0912..0951 by the standard interrupt path. The trailing nine include four one-line color writes and the terminator. | `07:FDF0`, `07:FDF6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:AC68` | `D2 AC` | `00` | `00:ACD2` | `00:AC57` | First move after a delay. |
| `00:AC6A` | `02 AD` | `00` | `00:AD02` | `00:AC57` | Second move with conditional color setup. |
| `00:AC1D` | `7C B9 03` | encoded | `03:B97C` | `00:AC1C` | Initial bounds. |
| `00:ACDC` | `62 81` | `00` | `00:8162` | `00:ACDB` | Suspend in phase eight. |
| `00:ACFD` | `7C B9 03` | encoded | `03:B97C` | `00:ACFC` | Rebuild after shifting left. |
| `00:AD05` | `62 81` | `00` | `00:8162` | `00:AD04` | Suspend in phase ten. |
| `00:AD3D` | `7C B9 03` | encoded | `03:B97C` | `00:AD3C` | Edge count. |
| `00:AD4E` | `D6 FD 07` | encoded | `07:FDD6` | `00:AD4D` | Start fixed-color setup. |
| `00:AD52` | `7C B9 03` | encoded | `03:B97C` | `00:AD51` | Rebuild on both paths. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D005` | `035005` | `07:FDEA` | 7 | 1 | 1 | 7 | Active channel descriptor with data address $00:0912. |
| `06:D030` | `035030` | `07:FDF6` | 73 | 1 | 1 | 73 | Pairs of repeat lengths and fixed-color writes, including the final zero count. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:AC55

Local phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:AC55   8   8   LDX $D4
00:AC57   8   8   JSR ($AC60,X)     ; Even byte offsets eight and ten lead to the two reviewed moving-window phases.
```

### 00:AC03

Initial window.

```asm
; Source    M   X   Instruction       Interpretation
00:AC03  16  16   PHD
00:AC04  16  16   PEA $00D6         ; The window begins at D=$00D6 with four bounds 56, 200, 32 and 127. D is restored later at $00:AC3E.
00:AC07  16  16   PLD
00:AC08  16  16   LDA #$0038
00:AC0B  16  16   STA $00
00:AC0D  16  16   LDA #$00C8
00:AC10  16  16   STA $02
00:AC12  16  16   LDA #$0020
00:AC15  16  16   STA $04
00:AC17  16  16   LDA #$007F
00:AC1A  16  16   STA $06
00:AC1C  16  16   JSL $03B97C
```

### 00:ACD2

Phase eight countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:ACD2   8   8   REP #$20
00:ACD4  16   8   LDA $DE           ; Wait for the byte at $DE and the next byte, read together as a word, to clear.
00:ACD6  16   8   BEQ $00:ACDB
00:ACD8  16   8   DEC $DE
00:ACDA  16   8   RTS
```

### 00:ACDB

Move both horizontal endpoints left.

```asm
; Source    M   X   Instruction       Interpretation
00:ACDB  16   8   JSR $8162         ; The scheduler can suspend the caller. Timing counts below refer to updates reaching the resumed code.
00:ACDE  16   8   INC $00B5
00:ACE1  16   8   PHD
00:ACE2  16   8   PEA $00D6
00:ACE5  16   8   PLD
00:ACE6  16   8   DEC $00
00:ACE8  16   8   DEC $02           ; After 56 active visits the endpoints are 0 and 144.
00:ACEA  16   8   LDA $00
00:ACEC  16   8   BNE $00:ACFC
00:ACEE  16   8   SEP #$20
00:ACF0   8   8   INC $09E6
00:ACF3   8   8   INC $0CCB
00:ACF6   8   8   INC $00D4         ; Advance from eight to ten and rebuild the window. The nonfinal path retains word A.
00:ACF9   8   8   INC $00D4
00:ACFC   8   8   JSL $03B97C
00:AD00   8   8   PLD
00:AD01   8   8   RTS
```

### 00:AD02

Phase ten after the per-visit scheduler call.

```asm
; Source    M   X   Instruction       Interpretation
00:AD02   8   8   REP #$20
00:AD04  16   8   JSR $8162         ; The isolated update probe hooks this scheduler boundary.
00:AD07  16   8   LDA $00B7
00:AD0A  16   8   BEQ $00:AD20
00:AD0C  16   8   LDA $09CB
00:AD0F  16   8   AND #$0003
00:AD12  16   8   BNE $00:AD20
00:AD14  16   8   DEC $00B7         ; Nonzero cached scroll and a zero clock residue enable the scroll and paired actor shifts.
00:AD17  16   8   INC $00BB
00:AD1A  16   8   DEC $09E0
00:AD1D  16   8   DEC $0CD0
00:AD20  16   8   PHD
00:AD21  16   8   PEA $00D6
00:AD24  16   8   PLD
00:AD25  16   8   INC $02           ; The right edge advances by two before normalization.
00:AD27  16   8   INC $02
00:AD29  16   8   LDA $09CB
00:AD2C  16   8   AND #$0003        ; The top and bottom can change only when the low two clock bits are zero.
00:AD2F  16   8   BNE $00:AD3C
00:AD31  16   8   DEC $04
00:AD33  16   8   LDA $06
00:AD35  16   8   CMP #$009F
00:AD38  16   8   BPL $00:AD3C      ; BPL uses the sign of the word subtraction. The initial bottom 127 advances at most to 159.
00:AD3A  16   8   INC $06
00:AD3C  16   8   JSL $03B97C       ; A word count of remaining edges. With right clamped and top at zero only the bottom remains.
00:AD40  16   8   CMP #$0001
00:AD43  16   8   BNE $00:AD51      ; Bypassing the setup still calls the window service again with M16.
```

### 00:AD45

Completion route.

```asm
; Source    M   X   Instruction       Interpretation
00:AD45  16   8   SEP #$20
00:AD47   8   8   INC $00D4         ; Phase ten becomes twelve.
00:AD4A   8   8   INC $00D4
00:AD4D   8   8   JSL $07FDD6       ; Install the descriptor and stage the fixed-color table.
00:AD51   8   8   JSL $03B97C       ; Rebuild the window at $0952 after staging colors at $0962.
00:AD55   8   8   PLD               ; Restore scene D. This return has M8/X8 and the skipped route M16/X8.
00:AD56   8   8   RTS
```

### 07:FDD6

Seven-byte descriptor and 73-byte color table.

```asm
; Source    M   X   Instruction       Interpretation
07:FDD6   8   8   STZ $00C9         ; CGWSEL shadow zero.
07:FDD9   8   8   LDA #$84
07:FDDB   8   8   STA $00CA         ; CGADSUB shadow $84 requests BG3 subtraction. The boot copy writes both shadows at $7E:2101 and $7E:2106.
07:FDDE   8   8   REP #$30
07:FDE0  16  16   PHB
07:FDE1  16  16   LDX #$D005
07:FDE4  16  16   LDY #$08D8
07:FDE7  16  16   LDA #$0006
07:FDEA  16  16   MVN $06,$00       ; Descriptor for channel six in direct mode zero targeting COLDATA at $2132. The indirect-bank byte $06 is unused in this mode.
07:FDED  16  16   LDX #$D030
07:FDF0  16  16   LDY #$0962
07:FDF3  16  16   LDA #$0048
07:FDF6  16  16   MVN $06,$00       ; $48 plus one bytes. The final nine bytes at $09A2..09AA are outside the source span $0952..09A1 of $7E:2326.
07:FDF9  16  16   PLB               ; Restore DBR. N/Z from PLB. C/V preserved.
07:FDFA  16  16   SEP #$30
07:FDFC   8   8   RTL               ; Return M8/X8 with A=$FFFF, X=$79, Y=$AB and caller D unchanged.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-0095dc.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-009571.md`
- `docs/parity/native-code/x3/x3-event-01.md`
- `XSharp/Engine/HighwayLighting.cs`
- `tools/parity/test_x3_bank00_services.py`

## Open questions

- Regression. Exercise the shift from the initialized bounds. With one simulated clock increment per call starting at one, phase ten completes on call 128. Compare right edges 252 and 253 at top zero and bottom 159. Exercise both relocated register and publication paths with only channel six enabled.
- HighwayLighting.BeginHighwayLighting treats the X3 intro pulse as a BG1/BG2 subtraction of $83. This separate scene requests $84 on BG3 and changes fixed color by line. The pulse controller cannot establish this case.
- At these bounds the data following the 213-line prefix begins with the window pair $7F,$00. Capture the actual HDMA table fetches, any later staging changes and screen height before assigning the visible final rows. The CPU probe does not emulate horizontal blanking.
