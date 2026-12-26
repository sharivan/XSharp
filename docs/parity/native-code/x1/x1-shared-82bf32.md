# X1 — Linked head, discarded random side and material-gated rise

X1 USA v1.0, $82:BF32 at headerless file offset $013F32. Action eight consumes a random draw but overwrites the signed scratch offset before using it. Horizontal placement is camera X plus 128. The effective camera midpoint determines the sign of the later diagonal, with equality choosing right. Material $0D schedules the second dynamic $12 event and a 60-visit wait, even if all event slots are occupied.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0E68 in the actor fixture | +$02 | 1 | Action byte. | `82:BE13`, `82:BFC0` |
| D = $0E68 in the actor fixture | +$03 | 1 | Substep byte. | `82:BF1F`, `82:BF2E`, `82:BF8F`, `82:BFAF`, `82:BFC2` |
| D = $0E68 in the actor fixture | +$05 | 2 | Integer X, independent of the fraction. | `82:BF49`, `82:BF69` |
| D = $0E68 in the actor fixture | +$1A | 2 | Horizontal rate. | `82:BF74` |
| D = $0E68 in the actor fixture | +$1C | 2 | Vertical rate. | `82:BF4E` |
| D = $0E68 in the actor fixture | +$33 | 1 | Orientation bit six. | `82:BF72` |
| D = $0E68 in the actor fixture | +$36 | 1 | Sequential wait and movement countdown. | `82:BF93`, `82:BFA9`, `82:BFB3`, `82:BFB8` |
| D = $0E68 in the actor fixture | +$39 | 1 | Terrain bypass in the parent continuation. | `82:BFBC` |
| Low WRAM | $0000 | 2 | Signed random offset overwritten by the midpoint. Later reused for the signed event displacement. | `82:BF3F`, `82:BF5C`, `82:BF66`, `82:BF97`, `82:BF9C` |
| Low WRAM | $1E4D | 2 | Current camera X. | `82:BF42` |
| Low WRAM | $1E56 | 2 | Effective minimum X. | `82:BF50` |
| Low WRAM | $1E58 | 2 | Effective maximum X. | `82:BF54` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:BEA7` | `1F BF` | `82` | `82:BF1F` | `82:BE15` | Action 8. |
| `82:BF36` | `86 90 84` | encoded | `84:9086` | `82:BF35` | Advance the generator once, preserving widths. |
| `82:BF86` | `A0 90 84` | encoded | `84:90A0` | `82:BF85` | Read the foreground material before moving. |
| `82:BFA0` | `5C C3` | `82` | `82:C35C` | `82:BF9F` | Attempt a type-two $12 event relative to current integer Y. Failure leaves the selected phase and timer intact. |
| `82:BFA3` | `5D 82 82` | encoded | `82:825D` | `82:BFA2` | Move up one pixel even on the transition. |
| `82:BFA7` | `7E C3` | `82` | `82:C37E` | `82:BFA6` | Check the shared pulse in x1-shared-82beed. |
| `82:BFB6` | `7E C3` | `82` | `82:C37E` | `82:BFB5` | Keep the global-counter check active. |
| `82:BFC5` | `0A 82 82` | encoded | `82:820A` | `82:BFC4` | Integrate both coordinates without acceleration, including on expiration. |
| `82:BFC9` | `7E C3` | `82` | `82:C37E` | `82:BFC8` | Tail jump. The action's caller then tests +$39. |
| `82:BF24` | `2C BF` | `82` | `82:BF2C` | `82:BF21` | Offset $00. Position. |
| `82:BF26` | `85 BF` | `82` | `82:BF85` | `82:BF21` | Offset $02. Rise. |
| `82:BF28` | `A9 BF` | `82` | `82:BFA9` | `82:BF21` | Offset $04. Wait. |
| `82:BF2A` | `B8 BF` | `82` | `82:BFB8` | `82:BF21` | Offset $06. Diagonal. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:BE13

Linked head $23, active lifecycle in x1-event-14. D is the regular actor, DBR $86, binary mode, M8 and X8.

```asm
; Source    M   X   Instruction       Interpretation
82:BE13   8   8   LDX $02           ; Even byte offset, not an ordinal.
82:BE15   8   8   JSR ($BE9F,X)     ; The selected action returns to $82:BE18 before terrain and movement history.
```

### 82:BF1F

Action eight. Step zero begins in x1-event-12.

```asm
; Source    M   X   Instruction       Interpretation
82:BF1F   8   8   LDX $03
82:BF21   8   8   JMP ($BF24,X)     ; Four even offsets, two timers and one material gate.
```

### 82:BF2C

Set up the next visit's probe.

```asm
; Source    M   X   Instruction       Interpretation
82:BF2C   8   8   LDA #$02
82:BF2E   8   8   STA $03           ; Step two.
82:BF30   8   8   REP #$30          ; Both registers become words.
```

### 82:BF32

Word accumulator and indexes.

```asm
; Source    M   X   Instruction       Interpretation
82:BF32  16  16   LDX #$0040
82:BF35  16  16   JSL $849086       ; Advance the generator once, preserving widths.
82:BF39  16  16   LSR A             ; Bit zero chooses between plus and minus 64.
82:BF3A  16  16   BCC $82:BF3F
82:BF3C  16  16   LDX #$FFC0
82:BF3F  16  16   STX $0000         ; Store a temporary signed word. No load consumes it before $82:BF5C.
82:BF42  16  16   LDA $1E4D         ; Use the actual camera origin.
82:BF45  16  16   CLC
82:BF46  16  16   ADC #$0080
82:BF49  16  16   STA $05           ; Only integer X changes. The old fraction survives.
82:BF4B  16  16   LDA #$0100
82:BF4E  16  16   STA $1C           ; Upward speed 256 subpixels.
82:BF50  16  16   LDA $1E56         ; Add the effective lower and upper X bounds, then 256, with independent carry clears.
82:BF53  16  16   CLC
82:BF54  16  16   ADC $1E58
82:BF57  16  16   CLC
82:BF58  16  16   ADC #$0100
82:BF5B  16  16   LSR A             ; Logical right shift of the wrapped 16-bit sum.
82:BF5C  16  16   STA $0000         ; Overwrite the random scratch word.
```

### 82:BF5F

X and Y remain words after SEP #$20.

```asm
; Source    M   X   Instruction       Interpretation
82:BF5F  16  16   SEP #$20
82:BF61   8  16   LDA #$00
82:BF63   8  16   LDY #$FE9E        ; Default to leftward -354.
82:BF66   8  16   LDX $0000
82:BF69   8  16   CPX $05           ; Compare midpoint against new integer X as unsigned words.
82:BF6B   8  16   BCC $82:BF72      ; Strictly smaller leaves the default.
82:BF6D   8  16   LDA #$40          ; Otherwise set orientation bit six and take +354.
82:BF6F   8  16   LDY #$0162
82:BF72   8  16   STA $33
82:BF74   8  16   STY $1A           ; Store the rate for later diagonal use.
```

### 82:BF85

Step two. Offsets (0,-32) were set at $82:BF78 by x1-event-12.

```asm
; Source    M   X   Instruction       Interpretation
82:BF85   8   8   JSL $8490A0       ; Read the foreground material before moving.
82:BF89   8   8   CMP #$0D
82:BF8B   8   8   BNE $82:BFA2      ; Any other material repeats the rise.
82:BF8D   8   8   LDA #$04
82:BF8F   8   8   STA $03           ; Choose step four before allocation.
82:BF91   8   8   LDA #$3C
82:BF93   8   8   STA $36           ; Arm 60.
82:BF95   8   8   LDA #$E8
82:BF97   8   8   STA $0000         ; Little-endian signed offset -24.
82:BF9A   8   8   LDA #$FF
82:BF9C   8   8   STA $0001
82:BF9F   8   8   JSR $C35C         ; Attempt a type-two $12 event relative to current integer Y. Failure leaves the selected phase and timer intact.
82:BFA2   8   8   JSL $82825D       ; Move up one pixel even on the transition.
82:BFA6   8   8   JMP $C37E         ; Check the shared pulse in x1-shared-82beed.
```

### 82:BFA9

Step four.

```asm
; Source    M   X   Instruction       Interpretation
82:BFA9   8   8   DEC $36           ; No movement on any of the sixty visits.
82:BFAB   8   8   BNE $82:BFB5
82:BFAD   8   8   LDA #$06
82:BFAF   8   8   STA $03           ; Enter step six on expiration.
82:BFB1   8   8   LDA #$78
82:BFB3   8   8   STA $36           ; Arm 120 visits.
82:BFB5   8   8   JMP $C37E         ; Keep the global-counter check active.
```

### 82:BFB8

Step six.

```asm
; Source    M   X   Instruction       Interpretation
82:BFB8   8   8   DEC $36
82:BFBA   8   8   BNE $82:BFC4
82:BFBC   8   8   STZ $39           ; Clear the terrain bypass before the final diagonal move. The outer continuation can re-enter descent on a floor.
82:BFBE   8   8   LDA #$04
82:BFC0   8   8   STA $02           ; Request action four.
82:BFC2   8   8   STZ $03
82:BFC4   8   8   JSL $82820A       ; Integrate both coordinates without acceleration, including on expiration.
82:BFC8   8   8   JMP $C37E         ; Tail jump. The action's caller then tests +$39.
```

## Sources

- `docs/parity/native-code/x1/x1-event-14.md`
- `docs/parity/native-code/x1/x1-event-12.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `tools/parity/native_placements.py`
- `tools/parity/test_x1_bank81_effects.py`
- `tools/parity/test_x1_bank82_successors.py`

## Open questions

- Regression case. Set effective bounds to 6144 and 6400. Both tested generator seeds select +354 at camera origin 6272 despite different scratch signs. Origin 6273 selects -354. In the original parameter-zero foreground the rise starts after visit 226, the event is created at (6400,695) on 278 and the head ends that visit at Y 718.5. The next sixty visits keep both positions. Visit 458 ends at (6565 + 240/256, 598.5) before the turn.
- No dedicated type-two $14 placement handler was found in the reviewed exporter and loader. An implementation needs the apparently unused draw to preserve the generator stream. Using it to offset or steer the head would diverge. Event-pool exhaustion must not cancel the 60-visit wait.
- The original-foreground fixture holds the camera and does not simulate player or follower motion. The event-pool failure case is synthetic. Other camera trajectories, dynamic foreground changes and possible later-game reuse are unmeasured.
