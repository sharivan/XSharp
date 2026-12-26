# X2 — Road Rider grade changes reload a fixed body selector

Entry `$02:AA17` at file offset `$012A17` in the unheadered image. The grounded Road Rider path calls $02:AA17 after the speed correction and before the crest predicate. D selects the type-three actor, DBR=$06, byte A and indexes. Equal grade bytes return without an animation request. Any changed destination of four selects zero. All other changes select two. Both tail jumps reuse $02:A619, whose short return goes directly to $02:A98C. Neither path modifies the vehicle pose-base field.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Road Rider at D | +$35 | 1 | Current grade, four for flat. | `02:AA17`, `02:AA1D` |
| Road Rider at D | +$36 | 1 | Previous grade checked for equality only. | `02:AA19` |
| Road Rider at D | +$14 | 2 | Local animation pointer loaded by the selector adapter on changes. | `02:AA23`, `02:AA28` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:A98A` | `17 AA` | `02` | `02:AA17` | `02:A989` | Choose a pose if the grade changed. |
| `02:A98D` | `81 A3` | `02` | `02:A381` | `02:A98C` | The crest check can independently change the motion state. |
| `02:AA24` | `19 A6` | `02` | `02:A619` | `02:AA23` | Tail-call the animation adapter, which returns to the crest check. |
| `02:AA29` | `19 A6` | `02` | `02:A619` | `02:AA28` | The shared adapter reloads the script on this visit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:A989

Existing grounded caller order.

```asm
; Source    M   X   Instruction       Interpretation
02:A989   8   8   JSR $AA17         ; Choose a pose if the grade changed.
02:A98C   8   8   JSR $A381         ; The crest check can independently change the motion state.
```

### 02:AA16

Early return.

```asm
; Source    M   X   Instruction       Interpretation
02:AA16   8   8   RTS               ; Reuse the preceding RTS. The equal-grade CMP leaves Z set.
```

### 02:AA17

Grade comparison and flat destination.

```asm
; Source    M   X   Instruction       Interpretation
02:AA17   8   8   LDA $35
02:AA19   8   8   CMP $36           ; Compare current against previous as bytes.
02:AA1B   8   8   BEQ $02:AA16      ; The equal path does not touch the animation timer.
02:AA1D   8   8   CMP #$04
02:AA1F   8   8   BNE $02:AA26      ; Only four means flat.
02:AA21   8   8   LDA #$00          ; Use selector zero.
02:AA23   8   8   JMP $A619         ; Tail-call the animation adapter, which returns to the crest check.
```

### 02:AA26

Changed slope destination.

```asm
; Source    M   X   Instruction       Interpretation
02:AA26   8   8   LDA #$02          ; Use selector two for every nonflat destination.
02:AA28   8   8   JMP $A619         ; The shared adapter reloads the script on this visit.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-road-rider.md`
- `docs/parity/native-code/x2/x2-shared-02a381.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRiderMotion.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- RoadRiderMotion.Drive sets Frame to zero or two under exactly this condition. Check the cursor separately. A transition between two different slope grades reassigns selector two and refreshes live animation state even if the numeric frame does not change.
- Run the 25 grade pairs after a braking case that reduces 1024 to 928. On sheet $22 the refreshed local pointers are $B46F and $B474. Equal grades leave the sentinel pointer untouched and Z set. A motion trace must establish which transitions actually occur on a course.
