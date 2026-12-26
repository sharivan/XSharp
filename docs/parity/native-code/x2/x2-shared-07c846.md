# X2 — Bubble Crab shared dash, timer edge and Guard interruption

Entry `$07:C846` at file offset `$03C846` in the unheadered image. X2 USA. D selects the type 3 ID $1E body, DBR=$06, M8 X8, decimal clear. The Special table selects the 32-visit long dash at +$03=4 and 21-visit short dash at +$03=6. The nested tables indexed by +$3B both converge here and at $07:C880. The first visit sets $7F:CD93 and decrements before moving. With no walls or Guard there are exactly 31 or 20 translations of three pixels and one stationary exit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1E at D | +$02 | 2 | Current action and outer attack, both zeroed on regular release. | `07:C892`, `07:C894` |
| Type 3 ID $1E at D | +$05 | 2 | Horizontal integer coordinate only. | `07:C85B`, `07:C884` |
| Type 3 ID $1E at D | +$11 | 1 | Facing bit 6. The adjacent bytes participate in different overlapping word instructions. | `07:C856`, `07:C862`, `07:C867` |
| Type 3 ID $1E at D | +$1A | 2 | Horizontal velocity ±768, not cleared on ordinary release. | `07:C86E`, `07:C884` |
| Type 3 ID $1E at D | +$1C | 2 | Vertical velocity cleared on launch. | `07:C870`, `07:C884` |
| Type 3 ID $1E at D | +$20 | 2 | Normal bank $06 descriptor. | `07:C84E`, `07:C851`, `07:C888` |
| Type 3 ID $1E at D | +$2B | 1 | Contact byte sampled after motion on nonterminal timer values. | `07:C88C`, `07:C88E` |
| Type 3 ID $1E at D | +$2F | 1 | Flight byte cleared before selecting pose 1. | `07:C846` |
| Type 3 ID $1E at D | +$34 | 1 | Countdown initialized by the preceding long or short branch. | `07:C880`, `07:C882` |
| Type 3 ID $1E at D | +$3B | 1 | Local step 0 on launch, 2 during and after the dash until reinitialized. | `07:C82A`, `07:C833`, `07:C84A` |
| Low WRAM | $09DD | 2 | Whole player X controls the first facing decision. | `07:C858`, `07:C85B` |
| WRAM | $7F:CD93 | 1 | Effect latch around dash movement. An external Guard override bypasses the clear. | `07:C87C`, `07:C898` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:C831` | `80 C8` | `07` | `07:C880` | `07:C82C` | Step 2 enters the same decrement for the 32-visit path. |
| `07:C83A` | `80 C8` | `07` | `07:C880` | `07:C835` | Step 2 enters the same decrement for the 21-visit path. |
| `07:C84F` | `44 C6` | `06` | `06:C644` | `07:C84E` | Normal ten-byte body descriptor in bank $06. |
| `07:C877` | `90 C6 08` | encoded | `08:C690` | `07:C876` | Select pose 1 in the current group. |
| `07:C885` | `AF D9 00` | encoded | `00:D9AF` | `07:C884` | Translate using current velocities, with no gravity call. |
| `07:C889` | `5E CD 08` | encoded | `08:CD5E` | `07:C888` | Resolve the new position on the loaded foreground. |
| `07:C89D` | `73 C6 08` | encoded | `08:C673` | `07:C89C` | Advance the pose for either outcome. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:C82A

Existing nested dispatcher for the shared update

```asm
; Source    M   X   Instruction       Interpretation
07:C82A   8   8   LDX $3B           ; Read the local dash step.
07:C82C   8   8   JMP ($C82F,X)     ; The 32-visit path indexes its own near table in bank $07.
```

### 07:C833

Existing nested dispatcher for the shared update

```asm
; Source    M   X   Instruction       Interpretation
07:C833   8   8   LDX $3B           ; Read the local dash step.
07:C835   8   8   JMP ($C838,X)     ; The 21-visit path indexes its own near table in bank $07.
```

### 07:C846

Initialize first dash visit

```asm
; Source    M   X   Instruction       Interpretation
07:C846   8   8   STZ $2F           ; Clear flight.
07:C848   8   8   LDA #$02
07:C84A   8   8   STA $3B           ; Advance the nested selector for subsequent visits.
07:C84C   8   8   REP #$20          ; Widen A only.
07:C84E  16   8   LDA #$C644        ; Load the normal shape in bank $06.
07:C851  16   8   STA $20           ; Store the descriptor.
07:C853  16   8   LDA #$0040
07:C856  16   8   TRB $11           ; Clear +$11 bit 6 in a word operation. The adjacent byte is retained.
07:C858  16   8   LDA $09DD         ; Read player integer X.
07:C85B  16   8   CMP $05           ; Subtract body integer X for N, ignoring both fractions.
07:C85D  16   8   BMI $07:C864      ; Negative keeps left, equality falls through.
07:C85F  16   8   LDA #$0040
07:C862  16   8   TSB $11           ; Set the facing bit for the right side.
07:C864  16   8   LDA #$0300        ; Default speed +768.
07:C867  16   8   BIT $10           ; BIT reads V from bit 6 in +$11.
07:C869  16   8   BVS $07:C86E      ; Right retains positive speed.
07:C86B  16   8   LDA #$FD00        ; Left uses −768.
07:C86E  16   8   STA $1A           ; Write the horizontal delta.
07:C870  16   8   STZ $1C           ; Zero vertical speed.
07:C872  16   8   SEP #$20          ; Resume byte operations.
07:C874   8   8   LDA #$01
07:C876   8   8   JSL $08C690       ; Select pose 1 in the current group.
07:C87A   8   8   LDA #$01
07:C87C   8   8   STA $7FCD93       ; Publish the active effect latch before the first decrement.
```

### 07:C880

Move while nonzero and unwind on either wall

```asm
; Source    M   X   Instruction       Interpretation
07:C880   8   8   DEC $34           ; Decrement the eight-bit countdown, including on setup.
07:C882   8   8   BEQ $07:C892      ; Zero skips both motion and terrain.
07:C884   8   8   JSL $00D9AF       ; Translate using current velocities, with no gravity call.
07:C888   8   8   JSL $08CD5E       ; Resolve the new position on the loaded foreground.
07:C88C   8   8   LDA $2B           ; Read this move’s terrain bits.
07:C88E   8   8   AND #$03          ; Only side contact ends the dash early.
07:C890   8   8   BEQ $07:C89C      ; No walls skips all release stores.
07:C892   8   8   STZ $02           ; Enter Decide on expiry or wall contact.
07:C894   8   8   STZ $03           ; Clear the outer step, retaining the nested step.
07:C896   8   8   LDA #$00
07:C898   8   8   STA $7FCD93       ; Drop the effect latch on ordinary release.
07:C89C   8   8   JSL $08C673       ; Advance the pose for either outcome.
07:C8A0   8   8   RTS               ; Return M8 X8. Guard substitution at $07:C2EB occurs later in this visit.
```

## Sources

- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `docs/parity/native-code/x2/x2-shared-07ca3d.md`
- `docs/parity/native-code/x2/x2-shared-07c0bf.md`
- `docs/bosses/review/X2-BubbleCrab.md`
- `docs/bosses/review/bubble-crab/Contact.md`
- `XSharp.Bosses.X2/BubbleCrab.cs`
- `XSharp.Bosses.X2/Controllers/BubbleCrabControl.cs`
- `XSharp.Tests/X2BubbleCrabContactTests.cs`
- `docs/parity/native-code/x2/x2-shared-07c34d.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_boss_victory.py`
- `tools/parity/test_x2_bank07_crab_dash.py`

## Open questions

- The tests reuse $07:C82A..C845 from x2-bubble-crab. Stage 3 and stage 12 begin at room-relative (128.5,175.125) on the actual foreground, flight set and player at X=255 or 1. Long right reaches X=221.5 at t30, exits t31 at the same X. Short left reaches X=68.5 at t19 and exits t20. Count from the first initialization as t0. Every visit advances the pose, including the stationary exit.
- At room X=40 leftward the wall ends the dash at integer X=34 on t2, flags 6, timer 29. At X=211 rightward it ends at X=221 on t3, flags 5, timer 28. The timer survives a wall stop. Both release paths clear $7F:CD93 and leave +$3B=2 stale.
- The live player gate uses post-move absolute integer distance strictly below 24. Deltas ±26 produce Guard with $7F:CD93 still one, while ±27 continue. A zero delta chooses right. Player HP 0 and $80 both suppress this interruption. BubbleCrabControl.StartWalk and ContinueWalk follow the same pre-decrement and release order by inspection. SetAction(Guard) leaves BarrierEffect set, as observed here. A scheduled barrier actor, subsequent effect consumption and display timing remain separate tests.
