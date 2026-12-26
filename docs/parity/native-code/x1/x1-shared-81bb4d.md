# X1 — Chill Penguin defeat return, pose clock and rematch exit

X1 USA v1.0, $81:BB4D at headerless file offset $00BB4D. Chill Penguin uses stage $08, event 91, actor $02. The same actor has a rematch route via stage $0A event 25. The first weapon check at $81:B658 accepts a normal pellet at (7888,430) with HP 1. On that visit the actor publishes $67/8B with cursor $AF:D058, marker $00 and clock 16 through $09E0. Waiting returns issue no local pose tick. With player HP $80 immediately after the hit and all 31 small slots occupied, the real actor reaches the clear write without crossing a device boundary. It submits through visit 373. Visit 374 reaches offset $14 and hides. There are 162 smoke sites and 314 scatter sites. Visit 504 sets $1F96 bit 6, leaves $1F23 zero and releases the record.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Primary action offset. The fatal branch selects six. | `81:B50C` |
| Low WRAM | $1F7A | 1 | Unsigned stage ID. Stage $09 or higher enables the extra release work. | `81:BB53` |
| Actor direct page | +$03 | 1 | Even displacement into the shared phase directory. Values from $14 hide the record. | `81:BB6C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:B517` | `4D BB` | `81` | `81:BB4D` | `81:B50E` | Action $06 enters the shared defeat caller. |
| `81:BB4E` | `6D A6 84` | encoded | `84:A66D` | `81:BB4D` | Advance one shared defeat step and return a signed byte. |
| `81:BB5D` | `A2 87 80` | encoded | `80:87A2` | `81:BB5C` | Rematch command call. The tests observe its selector at the interface. |
| `81:BB65` | `7F 88 80` | encoded | `80:887F` | `81:BB64` | Short control request follows that call. |
| `81:BB69` | `98 83 82` | encoded | `82:8398` | `81:BB68` | Shared actor retirement. |
| `81:BB73` | `B4 80 82` | encoded | `82:80B4` | `81:BB72` | Actor visibility and queue insertion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:B50C

Confirm the body offset that reaches this return.

```asm
; Source    M   X   Instruction       Interpretation
81:B50C   8   8   LDX $01           ; DBR $86, M8/X8 and D at the actor record. The primary action is already an even displacement.
81:B50E   8   8   JMP ($B511,X)     ; Read the word at offset six in the program bank. The combat caller uses offset four.
```

### 81:BB4D

Shared defeat status and distinct room exits.

```asm
; Source    M   X   Instruction       Interpretation
81:BB4D   8   8   JSL $84A66D       ; The shared controller dispatches by direct-page byte +$03 and returns A8 with N reflecting completion.
81:BB51   8   8   BPL $81:BB6C      ; A nonnegative result keeps this actor active. A negative result takes the release path.
81:BB53   8   8   LDA $1F7A         ; Reread stage after the common return.
81:BB56   8   8   CMP #$09
81:BB58   8   8   BCC $81:BB68      ; Unsigned stages below nine bypass rematch work.
81:BB5A   8   8   LDA #$1B
81:BB5C   8   8   JSL $8087A2       ; Request selector $1B at the CPU command interface.
81:BB60   8   8   LDA #$F5
81:BB62   8   8   LDY #$03
81:BB64   8   8   JSL $80887F       ; Submit the second control request through the short command queue.
81:BB68   8   8   JML $828398       ; Tail-call retirement with D still pointing to the same boss. No display entry follows.
```

### 81:BB6C

Waiting branch and cutoff.

```asm
; Source    M   X   Instruction       Interpretation
81:BB6C   8   8   LDA $03           ; Read the shared phase after the common controller has already updated it.
81:BB6E   8   8   CMP #$14
81:BB70   8   8   BCS $81:BB76      ; Unsigned phase $14 or later suppresses this display attempt.
81:BB72   8   8   JML $8280B4       ; Tail-call the visibility and queue service. It receives the current actor direct page.
```

### 81:BB76

Waiting without presentation.

```asm
; Source    M   X   Instruction       Interpretation
81:BB76   8   8   RTL               ; Return with the record retained. This branch does not queue or retire the actor.
```

## Sources

- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `docs/parity/native-code/x1/x1-event-07.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-84a76d.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `XSharp.Bosses.X1/PenguinRematch.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `XSharp.Bosses.X1/X1FortressMusicReturn.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/ChillPenguin.cs`
- `tools/parity/test_x1_boss_victory.py`

## Open questions

- ChillPenguin.OnDying switches to DYING and clears owned ice in the strict profile. PenguinRematch checks the end of Exploding before requesting $1B. Compare owner visibility through the last scatter and stage-clear ordering on simultaneous loss.
- Run test_x1_boss_victory.py with the X1 USA image. Age zero is the hit on the first vulnerable check. The entered room uses the stage foreground and a fixed camera. A second launch starts from 24 HP and a third misses by 128 pixels. These are isolated actor dispatches.
- For a live player, visit 1 starts a 60-count hold. Visit 61 restores $0BAA and stops before the external read at $84:9FBF. The signed terminal return, rematch selector and player handoff use separate states with +$03=$16 and timer 1. Rematch tests set the stage byte in the defeated actor and capture $80:87A2 at its interface. They do not run a second room or a device transfer.
- The player dispatch at $81:8258 consumes a positive $1F23 on its next admitted call. For an airborne player the following visit selects substate 2, with first gravity one visit later. Compare the order to PlayerX1Victory.AwaitLanding. No timing in rendered frames or other-game equivalence is inferred.
