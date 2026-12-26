# X2 — Garakuta Robot two ordered debris attempts after a nonterminal break

Entry `$07:A60E` at file offset `$03A60E` in the unheadered image. The caller tests the incremented layer at $07:A47E. Layer three and higher take the terminal pickup path reviewed in x2-actor-garakuta-robot. For layers one and two, D points to the body, DBR=$06 and M and X enter set. The helper saves P, forces byte A and word indexes and attempts two separate searches of the small pool at $1818. Each precedes the next decrement. Failure still consumes the attempt. PLP restores flags and widths. X retains the final search result, truncated if the caller had byte indexes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Garakuta Robot at D | +$36 | 1 | Layer after the break, one or two on this path. | `07:A47E`, `07:A630` |
| Garakuta Robot at D | +$3B | 1 | Descending index consumed even on allocation failure. | `07:A615`, `07:A617`, `07:A634` |
| Small slot at X | +$0A | 2 | ID $2B and ordinal parameter with bit seven set. | `07:A626`, `07:A63B` |
| Small slot at X | +$11 | 1 | Parent attribute masked by $F1. | `07:A629`, `07:A62D` |
| Small slot at X | +$05 | 2 | Initial integer X. | `07:A642` |
| Small slot at X | +$08 | 2 | Initial integer Y. | `07:A647` |
| Small slot at X | +$0C | 2 | Zeroed link word. | `07:A64A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:A485` | `0E A6` | `07` | `07:A60E` | `07:A484` | Request the pair for either earlier layer. |
| `07:A61C` | `97 DA 00` | encoded | `00:DA97` | `07:A61B` | Scan the small pool for a zero word header. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:A47E

Existing break continuation after layer advance.

```asm
; Source    M   X   Instruction       Interpretation
07:A47E   8   8   LDA $36
07:A480   8   8   CMP #$03          ; Compare the current layer against three.
07:A482   8   8   BCS $07:A488      ; The terminal branch bypasses both debris attempts.
07:A484   8   8   JSR $A60E         ; Request the pair for either earlier layer.
07:A487   8   8   RTL
```

### 07:A60E

Predecremented search loop and initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:A60E   8   8   PHP               ; Save the caller status before forcing byte A and word indexes.
07:A60F   8   8   SEP #$20
07:A611   8   8   REP #$10
07:A613   8  16   LDA #$02
07:A615   8  16   STA $3B           ; Initialize the attempt count to two.
07:A617   8  16   DEC $3B           ; Produce ordinal one, zero and finally $FF.
07:A619   8  16   BMI $07:A651      ; Negative ends the loop before a third search.
07:A61B   8  16   JSL $00DA97       ; Scan the small pool for a zero word header.
07:A61F   8  16   BNE $07:A617      ; A miss still consumes one ordinal.
07:A621   8  16   INC $0000,X
07:A624   8  16   LDA #$2B
07:A626   8  16   STA $000A,X       ; Child ID $2B.
07:A629   8  16   LDA $11
07:A62B   8  16   AND #$F1          ; Remove attribute bits one through three.
07:A62D   8  16   STA $0011,X
07:A630   8  16   LDA $36
07:A632   8  16   ASL A             ; Double the layer in byte A.
07:A633   8  16   CLC
07:A634   8  16   ADC $3B           ; Add the descending ordinal.
07:A636   8  16   CLC
07:A637   8  16   ADC #$25          ; Bias by $25 with a fresh carry clear.
07:A639   8  16   ORA #$80          ; Set the high parameter bit.
07:A63B   8  16   STA $000B,X
07:A63E   8  16   REP #$20
07:A640  16  16   LDA $05
07:A642  16  16   STA $0005,X       ; Copy integer X.
07:A645  16  16   LDA $08
07:A647  16  16   STA $0008,X       ; Copy integer Y.
07:A64A  16  16   STZ $000C,X       ; Clear two child bytes at +$0C.
07:A64D  16  16   SEP #$20
07:A64F   8  16   BRA $07:A617      ; Reenter at the decrement.
```

### 07:A651

Restore caller widths and flags.

```asm
; Source    M   X   Instruction       Interpretation
07:A651   8  16   PLP               ; PLP leaves the last search address in X subject to narrowing.
```

### 07:A652

Return to the active break path.

```asm
; Source    M   X   Instruction       Interpretation
07:A652   8   8   RTS               ; The body caller resumes in byte modes.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-garakuta-robot.md`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/X2DebrisMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/GarakutaRobot.cs`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- X2ActorDispatcher.QueueGarakutaFragments enqueues the same low seven-bit ordinals in descending order. Its later OnThink loop stops on a full pool or host entity cap. The native helper runs immediately, encodes bit seven and still scans a second time on first failure. Compare contested births and inherited attributes with other same-frame effects before calling these paths equivalent.
- Allow zero, one or two free word headers at the end of the forty-slot pool for layers one and two. The first child of layer one has parameter $A8 and the second $A7. Layer two yields $AA then $A9. Check both integer coordinates, masked attribute, cleared link, final scratch $FF and both search calls. Layer three must bypass the helper.
- Extra direct-entry probes check the saved widths and flags. They do not imply an additional word-mode caller or establish the first visible animation tick.
