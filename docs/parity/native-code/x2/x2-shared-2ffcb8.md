# X2 — Three fixed launch slots use a pre-motion removal test

Entry `$2F:FCB8` at file offset `$17FCB8` in the unheadered image. The walker at $00:A765 passes D=$0D98, $0DD8 or $0E18, DBR=$06 and M8/X8. The variant at +$0B is doubled for three word tables and used directly for the selector byte. In binary mode the initial integer position is (primary X minus the first signed table entry, primary Y plus the second). Horizontal speed is positive 8.8. Vertical speed is zero. After setup a carry from $00:D813 retires a hardcoded slot according to variant. Otherwise the record moves, advances and tries the tighter draw gate. No movement or drawing occurs on the initialization or release call.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Launch D | +$01 | 1 | Initialization byte remains set after retirement. | `2F:FCB8`, `2F:FCED` |
| Launch D | +$0B | 1 | Variant used twice for lookup and once for hardcoded release. | `2F:FCC8`, `2F:FCEF`, `2F:FD0A` |
| Launch D | +$05 | 2 | Integer X. The offset table contains -41, -27, -41. | `2F:FCCE`, `2F:FCD6`, `2F:FCD9` |
| Launch D | +$08 | 2 | Integer Y. Signed additions are 0, -2, 0. | `2F:FCDB`, `2F:FCDF`, `2F:FCE2` |
| Launch D | +$1A | 4 | Horizontal and upward 8.8 velocities. | `2F:FCE4`, `2F:FCE7`, `2F:FCE9`, `2F:FCFE` |
| Low WRAM | $0D98 + $40*i | 1 | Variant, independent of D, selects the release target. | `2F:FD11`, `2F:FD15`, `2F:FD19` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:FCF5` | `90 C6 08` | encoded | `08:C690` | `2F:FCF4` | Set the script and return. |
| `2F:FCF9` | `13 D8 00` | encoded | `00:D813` | `2F:FCF8` | Test integer coordinates before integrating speed. |
| `2F:FCFF` | `AF D9 00` | encoded | `00:D9AF` | `2F:FCFE` | Integrate fixed-point position. |
| `2F:FD03` | `73 C6 08` | encoded | `08:C673` | `2F:FD02` | Tick the animation. |
| `2F:FD07` | `59 D8 00` | encoded | `00:D859` | `2F:FD06` | Test the narrower window after movement. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DDC6` | `035DC6` | `2F:FCCE` | 3 | 2 | 2 | 6 | Signed X offset before negation. |
| `06:DDCC` | `035DCC` | `2F:FCDB` | 3 | 2 | 2 | 6 | Signed Y adjustment. |
| `06:DDD2` | `035DD2` | `2F:FCE4` | 3 | 2 | 2 | 6 | Horizontal speed in 8.8 format. |
| `06:DDD8` | `035DD8` | `2F:FCF1` | 3 | 1 | 1 | 3 | Selector for the common sheet. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2F:FCB8

Initialize immediately after activation by the primary.

```asm
; Source    M   X   Instruction       Interpretation
2F:FCB8   8   8   LDA $01           ; Branch on the initialization byte, independently of the earlier active check.
2F:FCBA   8   8   BNE $2F:FCF8
2F:FCBC   8   8   LDA #$3A
2F:FCBE   8   8   STA $16           ; Set sheet $3A.
2F:FCC0   8   8   LDA #$74
2F:FCC2   8   8   STA $11           ; Use attribute $74.
2F:FCC4   8   8   STZ $12
2F:FCC6   8   8   STZ $18
2F:FCC8   8   8   LDA $0B           ; Variant is a byte index.
2F:FCCA   8   8   ASL A
2F:FCCB   8   8   TAX               ; X is twice that index with byte wrap.
2F:FCCC   8   8   REP #$20
2F:FCCE  16   8   LDA $DDC6,X       ; Read signed X offset.
2F:FCD1  16   8   EOR #$FFFF        ; Complement then increment for the negative.
2F:FCD4  16   8   INC A
2F:FCD5  16   8   CLC               ; Clear carry before adding primary X.
2F:FCD6  16   8   ADC $0D1D
2F:FCD9  16   8   STA $05
2F:FCDB  16   8   LDA $DDCC,X       ; Read the signed Y offset without negation.
2F:FCDE  16   8   CLC
2F:FCDF  16   8   ADC $0D20
2F:FCE2  16   8   STA $08
2F:FCE4  16   8   LDA $DDD2,X       ; Read signed 8.8 horizontal speed.
2F:FCE7  16   8   STA $1A
2F:FCE9  16   8   STZ $1C           ; Zero upward speed.
2F:FCEB  16   8   SEP #$20
2F:FCED   8   8   INC $01
2F:FCEF   8   8   LDX $0B           ; Reload the unscaled index after restoring byte A.
2F:FCF1   8   8   LDA $DDD8,X       ; Use $10, $10 or $11.
2F:FCF4   8   8   JML $08C690       ; Set the script and return.
```

### 2F:FCF8

Retain only when the old position passes the broad window.

```asm
; Source    M   X   Instruction       Interpretation
2F:FCF8   8   8   JSL $00D813       ; Test integer coordinates before integrating speed.
2F:FCFC   8   8   BCS $2F:FD0A      ; Carry set skips movement and animation.
2F:FCFE   8   8   JSL $00D9AF       ; Integrate fixed-point position.
2F:FD02   8   8   JSL $08C673       ; Tick the animation.
2F:FD06   8   8   JML $00D859       ; Test the narrower window after movement.
```

### 2F:FD0A

Release by variant.

```asm
; Source    M   X   Instruction       Interpretation
2F:FD0A   8   8   LDA $0B           ; Zero maps to the first fixed slot.
2F:FD0C   8   8   BEQ $2F:FD19
2F:FD0E   8   8   DEC A             ; Only one becomes zero.
2F:FD0F   8   8   BEQ $2F:FD15
2F:FD11   8   8   STZ $0E18         ; All remaining values clear the last slot.
2F:FD14   8   8   RTL
```

### 2F:FD15

Variant one.

```asm
; Source    M   X   Instruction       Interpretation
2F:FD15   8   8   STZ $0DD8         ; Clear only the enabled byte of the second slot.
2F:FD18   8   8   RTL
```

### 2F:FD19

Variant zero.

```asm
; Source    M   X   Instruction       Interpretation
2F:FD19   8   8   STZ $0D98         ; Clear only the enabled byte of the first slot.
2F:FD1C   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `tools/parity/test_x2_shared_services.py`
- `XSharpShared/Engine/Players/X2/NativeAnimation.cs`
- `XSharp.Enemies.X2/X2ActorCulling.cs`
- `XSharp.Enemies.X2/Enemies/Functional/TiranosProjectile.cs`
- `tools/parity/test_x2_bank00_scenes.py`

## Open questions

- The integrated launches see primary (36,128). Initial positions are (77,128), (63,126) and (77,128), speeds 6, 6 and 6.5, variants 0, 1 and 2. The release calls see integer X=323,321,324 at scene visits 126,155,170. The integration starts with zero fractions, matching the separate execution of $A1CC. These assignments leave fractions untouched. A forced variant-zero record in $0DD8 clears $0D98 while preserving itself.
- The X2ActorCulling checks agree with the broad removal and narrow draw arithmetic. The different TiranosProjectile.OnThink integrates velocity before checking the camera. Using that call order for this record would remove it one visit early at X=319 with a step of six. The regression observes 325 and only then sees release on the next call.
- There is no local validation of the initialization index or guarantee of an available slot. The active release path maps any variant above one to the final fixed address. Establish any intervening overwrites and whether the last in-range submissions were accepted by the device.
