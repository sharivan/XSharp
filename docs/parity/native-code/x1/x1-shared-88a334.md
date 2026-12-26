# X1 — Spark Mandrill defeat return, pose clock and rematch exit

X1 USA v1.0, $88:A334 at headerless file offset $042334. Spark Mandrill uses stage $06, event 94, actor $31. The same actor has a rematch route via stage $0B event 36. The first weapon scan at $88:9DA5 accepts a normal pellet at (7629,933) with HP 1. It queues $91/83 with cursor $AF:DFDF and clock 2 through $09E0. Both $0BD8 and $1F0C stay zero. The even visits from 2 to 16 read $DFE2, $DFE5, $DFE8, $DFEB, $DFEE, $DFF1, $DFF4 and $DFF7. The last selects frame byte $85 with marker $80 and clock 127. The actor calls $84:8EEA before its display check on every waiting return. The clock is 83 at visit 60. Even synthetic steps $14 and $16 with three ticks left still run this clock without adding a display entry.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Primary action offset. The fatal branch selects six. | `88:9BE1` |
| Low WRAM | $1F7A | 1 | Unsigned stage ID. Stage $09 or higher enables the extra release work. | `88:A33A` |
| Actor direct page | +$03 | 1 | Even displacement into the shared phase directory. Values from $14 hide the record. | `88:A357` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:9BEC` | `34 A3` | `88` | `88:A334` | `88:9BE3` | Action $06 enters the shared defeat caller. |
| `88:A335` | `6D A6 84` | encoded | `84:A66D` | `88:A334` | Advance one shared defeat step and return a signed byte. |
| `88:A344` | `A2 87 80` | encoded | `80:87A2` | `88:A343` | Rematch command call. The tests observe its selector at the interface. |
| `88:A34C` | `7F 88 80` | encoded | `80:887F` | `88:A34B` | Short control request follows that call. |
| `88:A350` | `98 83 82` | encoded | `82:8398` | `88:A34F` | Shared actor retirement. |
| `88:A354` | `EA 8E 84` | encoded | `84:8EEA` | `88:A353` | Unconditional pose tick on the waiting branch. |
| `88:A35E` | `B4 80 82` | encoded | `82:80B4` | `88:A35D` | Actor visibility and queue insertion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:9BE1

Confirm the body offset that reaches this return.

```asm
; Source    M   X   Instruction       Interpretation
88:9BE1   8   8   LDX $01           ; DBR $86, M8/X8 and D at the actor record. The primary action is already an even displacement.
88:9BE3   8   8   JMP ($9BE6,X)     ; Read the word at offset six in the program bank. The combat caller uses offset four.
```

### 88:A334

Shared defeat status and distinct room exits.

```asm
; Source    M   X   Instruction       Interpretation
88:A334   8   8   JSL $84A66D       ; The shared controller dispatches by direct-page byte +$03 and returns A8 with N reflecting completion.
88:A338   8   8   BPL $88:A353      ; A nonnegative result keeps this actor active. A negative result takes the release path.
88:A33A   8   8   LDA $1F7A         ; Reread stage after the common return.
88:A33D   8   8   CMP #$09
88:A33F   8   8   BCC $88:A34F      ; Unsigned stages below nine bypass rematch work.
88:A341   8   8   LDA #$1C
88:A343   8   8   JSL $8087A2       ; Request selector $1C at the CPU command interface.
88:A347   8   8   LDA #$F5
88:A349   8   8   LDY #$03
88:A34B   8   8   JSL $80887F       ; Submit the second control request through the short command queue.
88:A34F   8   8   JML $828398       ; Tail-call retirement with D still pointing to the same boss. No display entry follows.
```

### 88:A353

Waiting branch and cutoff.

```asm
; Source    M   X   Instruction       Interpretation
88:A353   8   8   JSL $848EEA       ; Advance on every nonterminal return, including a hidden one.
88:A357   8   8   LDA $03           ; Read the shared phase after the common controller has already updated it.
88:A359   8   8   CMP #$14
88:A35B   8   8   BCS $88:A361      ; Unsigned phase $14 or later suppresses this display attempt.
88:A35D   8   8   JML $8280B4       ; Tail-call the visibility and queue service. It receives the current actor direct page.
```

### 88:A361

Waiting without presentation.

```asm
; Source    M   X   Instruction       Interpretation
88:A361   8   8   RTL               ; Return with the record retained. This branch does not queue or retire the actor.
```

## Sources

- `docs/parity/native-code/x1/x1-spark-mandrill.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-06.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-84a76d.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `XSharp.Bosses.X1/Mandrill.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `XSharp.Bosses.X1/X1FortressMusicReturn.cs`
- `XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs`
- `tools/parity/test_x1_boss_victory.py`

## Open questions

- Mandrill.OnThink selects the defeat pose and disables generic animation. Its already-exploding path returns after base.OnThink without calling the local animation.Advance. The native cursor changes on visit 2. Check the managed frame and marker during the freeze and immediately afterward.
- Run test_x1_boss_victory.py with the X1 USA image. Age zero is the hit on the first vulnerable check. The entered room uses the stage foreground and a fixed camera. A second launch starts from 24 HP and a third misses by 128 pixels. These are isolated actor dispatches.
- For a live player, visit 1 starts a 60-count hold. Visit 61 restores $0BAA and stops before the external read at $84:9FBF. The signed terminal return, rematch selector and player handoff use separate states with +$03=$16 and timer 1. Rematch tests set the stage byte in the defeated actor and capture $80:87A2 at its interface. They do not run a second room or a device transfer.
- The player dispatch at $81:8258 consumes a positive $1F23 on its next admitted call. For an airborne player the following visit selects substate 2, with first gravity one visit later. Compare the order to PlayerX1Victory.AwaitLanding. No timing in rendered frames or other-game equivalence is inferred.
