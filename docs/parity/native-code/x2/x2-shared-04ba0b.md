# X2 — Roaming Agile rise, landing latency and projectile timing in scheduler order

Entry `$04:BA0B` at file offset `$023A0B` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $36 body or its indicated companion. Action four selects a third local table with five substeps. The marker and projectile request are covered by x2-pool-fa37-18. From the following visit the body subtracts speed without gravity for fifteen visits, replacing 8.0 by 2.0 on the fifteenth before moving. The next substep reads prior support before applying acceleration. Even after selecting the landing pose the final integration still runs.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $36 role 0 | +$03 | 1 | Even substep in the five-word leap table. | `04:B9D8`, `04:BA11`, `04:BA30` |
| Type 3 ID $36 role 0 | +$0F | 1 | Negative sign ends the landing wait. | `04:BA3C` |
| Type 3 ID $36 role 0 | +$1A | 2 | Horizontal speed zeroed at the end of constant-speed ascent. | `04:BA1A` |
| Type 3 ID $36 role 0 | +$1C | 2 | Upward speed switched to $0200 on the final unaccelerated step. | `04:BA1F` |
| Type 3 ID $36 role 0 | +$2B | 1 | Ground bit sampled before the new integration. | `04:BA28` |
| Type 3 ID $36 role 0 | +$33 | 1 | Ascent timer initialized to fifteen at the request. | `04:BA0B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B9E1` | `0B BA` | `04` | `04:BA0B` | `04:B9DA` | Leap substep 4. |
| `04:B9E3` | `28 BA` | `04` | `04:BA28` | `04:B9DA` | Leap substep 6. |
| `04:B9E5` | `3C BA` | `04` | `04:BA3C` | `04:B9DA` | Leap substep 8. |
| `04:BA16` | `2D BC` | `04` | `04:BC2D` | `04:BA15` | Install animation five. |
| `04:BA24` | `02 DA 00` | encoded | `00:DA02` | `04:BA23` | Subtract upward speed immediately, including on the expiry visit. |
| `04:BA35` | `2D BC` | `04` | `04:BC2D` | `04:BA34` | Install animation six. |
| `04:BA38` | `19 D9 00` | encoded | `00:D919` | `04:BA37` | Apply acceleration and position on both branches. |
| `04:BA43` | `37 BC` | `04` | `04:BC37` | `04:BA42` | A negative marker clears both action bytes. |
| `04:BA46` | `32 BC` | `04` | `04:BC32` | `04:BA45` | Advance only before a negative marker. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B9D8

Existing leap dispatcher, now following its three later offsets.

```asm
; Source    M   X   Instruction       Interpretation
04:B9D8   8   8   LDX $03           ; Load the even leap substep.
04:B9DA   8   8   JMP ($B9DD,X)     ; Jump through the bank-four table.
```

### 04:BA0B

Timed ascent.

```asm
; Source    M   X   Instruction       Interpretation
04:BA0B   8   8   DEC $33           ; Spend the countdown before movement.
04:BA0D   8   8   BNE $04:BA23      ; Nonzero retains speed eight.
04:BA0F   8   8   LDA #$06
04:BA11   8   8   STA $03           ; Switch to the gravity step.
04:BA13   8   8   LDA #$05
04:BA15   8   8   JSR $BC2D         ; Install animation five.
04:BA18   8   8   REP #$20
04:BA1A  16   8   STZ $1A           ; Clear horizontal speed.
04:BA1C  16   8   LDA #$0200        ; Set positive two pixels per visit.
04:BA1F  16   8   STA $1C
04:BA21  16   8   SEP #$20
04:BA23   8   8   JSL $00DA02       ; Subtract upward speed immediately, including on the expiry visit.
04:BA27   8   8   RTS               ; Return to the regular sweeps.
```

### 04:BA28

Gravity with one more integration on the landing transition.

```asm
; Source    M   X   Instruction       Interpretation
04:BA28   8   8   LDA $2B           ; Read support from the preceding terrain result.
04:BA2A   8   8   BIT #$04
04:BA2C   8   8   BEQ $04:BA37      ; Z set skips the landing pose.
04:BA2E   8   8   LDA #$08
04:BA30   8   8   STA $03           ; Select the final animation wait.
04:BA32   8   8   LDA #$06
04:BA34   8   8   JSR $BC2D         ; Install animation six.
04:BA37   8   8   JSL $00D919       ; Apply acceleration and position on both branches.
04:BA3B   8   8   RTS               ; Return for the next terrain result.
```

### 04:BA3C

Landing marker.

```asm
; Source    M   X   Instruction       Interpretation
04:BA3C   8   8   LDA $0F           ; Sample the current animation marker.
04:BA3E   8   8   BPL $04:BA45      ; Nonnegative continues the tick.
04:BA40   8   8   LDA #$00
04:BA42   8   8   JMP $BC37         ; A negative marker clears both action bytes.
```

### 04:BA45

Unmarked continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:BA45   8   8   JMP $BC32         ; Advance only before a negative marker.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-pool-fa37-18.md`
- `docs/parity/native-code/x2/x2-pool-f653-31.md`
- `docs/parity/native-code/x2/x2-shared-04bcd1.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_bank04_agile.py`

## Open questions

- Use the stage 01 room, fixed camera (3840,512), Agile (4048,673.5), player X=3888, combat t0 with $09CC=t. Seed six and player Y=673 or seed zero and Y=641 choose the leap. The fixture executes $00:CEAB through the small effects ending at $00:CF3C, keeping the player stationary. t1 installs substep two. The prior animation marker on t19 permits a single $18 allocation at t20, after the main projectile scan. Substep four starts with timer 15 and upward speed $0800. t21..34 subtract eight pixels each. t35 subtracts only two. The apex is Y=552.5 on t42 and t43. At t74 the floor resolves Y=673.5 and support. t75 selects substep eight before another integration. A marker at t91 clears the action at t92.
- The launch comparison is repeated on t20. Changing only player Y to 640,641,642 gives subtypes 0,0,1. Changing the facing bit moves the child 42 right with positive speed four. If all eight projectile slots are occupied, the parent still enters substep four. Freeing one on t21 does not trigger a retry.
- For subtypes one and zero, the leftward projectile initializes on t21 at X=4006 and Y=618 or 579 respectively. It selects initial frame five or zero. It begins running both interaction services on t22, before the owner. Each descriptor is $06:E0CC plus four times the low marker nibble. The final marker $8D occurs on t30 or t35. Flight is selected one visit later and movement starts another visit later. The player receives one point of damage on t59 or t64 when X reaches 3894. Visibility refresh on odd global ticks leaves the even contact checks intact.
- The X2 module lacks this action. Retain the prior-step flags, order of the failed request and independent child marker. The probes verify CPU order, positions, HP and descriptor choice. Input replay and rendering remain open.
