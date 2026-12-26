# X3 — Detached Frost Shield trail, following the slot through the terminal marker

$02:F36F (headerless file offset $01736F). Continue $01:BD65 and the active $02:F263 dispatch. A grounded detached shield requests effect $10 parameter zero at $01:BCCB when $09CC & 7 is zero. An available small slot receives header $88, +$02 = $12 and the weapon D in +$0C. The first walker pass initializes the animation. Later visits follow the emitter by address before deciding whether to draw or release. The test reproduces the eight final recorded effect positions from supplied weapon coordinates.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect D, stride $20 | +$02 | 1 | Byte offset into the active effect callback table. | `02:F2A7` |
| Effect D, stride $20 | +$0C | 2 | Emitter slot address, $1118 in the frame comparison. | `02:F371` |
| Effect D, stride $20 | +$04 | 6 | Two 16.8 little-endian positions, stored as a fraction byte then an integer word per axis. Only the integer words change here. | `02:F376`, `02:F37B` |
| Effect D, stride $20 | +$0F | 1 | Animation flags. Bit seven releases before the next draw. | `02:F37F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:F2BE` | `6F F3` | `02` | `02:F36F` | `02:F2A9` | Substate $12 within effect family $10. The low word is resolved in program bank $02. |
| `02:F384` | `28 D9 02` | encoded | `02:D928` | `02:F383` | Clear the local header without clearing the source. |
| `02:F388` | `36 D6 02` | encoded | `02:D636` | `02:F387` | Queue this position. |
| `02:F38C` | `4A B9 04` | encoded | `04:B94A` | `02:F38B` | Advance the current animation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:F2A7

Revisit the active effect table to identify the pointer after substate $10.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02           ; M8/X8. $02:F265 takes this edge when +$01 is already nonzero. Use the byte displacement directly.
02:F2A9   8   8   JMP ($F2AC,X)     ; The word at $02:F2BE selects substate $12.
```

### 02:F36F

Follow two integer words, then release on an already negative marker.

```asm
; Source    M   X   Instruction       Interpretation
02:F36F   8   8   REP #$30          ; D is the effect slot. Widen both A and X/Y for the low-WRAM copy through DBR $06.
02:F371  16  16   LDX $0C           ; Weapon slot address from the producer. No active, type or generation check.
02:F373  16  16   LDA $0005,X       ; Read integer X, ignoring the emitter fraction at +$04.
02:F376  16  16   STA $05           ; Leave the effect fraction unchanged.
02:F378  16  16   LDA $0008,X       ; Do the same for integer Y.
02:F37B  16  16   STA $08
02:F37D  16  16   SEP #$30          ; Back to byte registers. This truncates X and Y.
02:F37F   8   8   LDA $0F           ; N is bit seven of the marker from the previous advance.
02:F381   8   8   BPL $02:F387
02:F383   8   8   JML $02D928       ; $02:D928 clears words +$00, +$02, +$0E. The terminal coordinate copy, pointer, frame and countdown remain in the released slot.
```

### 02:F387

Queue before advancing the script.

```asm
; Source    M   X   Instruction       Interpretation
02:F387   8   8   JSL $02D636       ; The previously nonnegative marker admits this request even when advancement loads the last marker.
02:F38B   8   8   JML $04B94A       ; Tail transfer. RTL returns to the walker with M8/X8 in the tested sequence. D and DBR survive both paths.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-01bad9.md`
- `docs/parity/native-code/x3/x3-actor-20.md`
- `docs/parity/native-code/x3/x3-shared-07fd20.md`
- `docs/parity/native-code/x3/x3-frost-shield.md`
- `XSharp/Engine/Players/X3FrostTrailControl.cs`
- `XSharp/Engine/Players/X3ChargedFrostShieldControl.cs`
- `XSharp/Engine/Entities/Effects/X3FrostTrail.cs`
- `XSharp.Tests/X3MovieProjectileTests.cs`
- `XSharp.Tests/FrostShieldIntegrationTests.cs`
- `docs/parity/x23-movies/frost-trail.csv`

## Open questions

- Regression. test_x3_tail_dispatch uses the same recorded inputs as X3MovieProjectileTests. Block the first six slots and allocate $18D8 with fractions 64 and zero. Frame 5024 initializes, 5025..5030 request a draw and 5031 follows once more and releases. Integer X moves from 1901 through 1922, and the effect Y fraction remains zero despite changes in the source.
- XSharp. X3FrostTrailControl.Step follows the same integer coordinates and checks the marker in that order. X3FrostTrail.OnPostThink falls back to its own position if the emitter is no longer alive. In an isolated CPU control an inactive or reassigned source address still supplies both integer words. Whether ordinary play can reuse the source during this short lifetime remains open.
- The replay supplies source positions and tests the effect walker. Projectile motion and visible pixels remain outside this case. X1 Shotgun Ice and X2 Speed Burner use separate trail producers. No cross-game slot lifetime is inferred.
