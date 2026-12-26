# X2 — Violen, drop after a jump and the delayed landing cue

Entry `$29:A4AC` at file offset `$14A4AC` in the unheadered image. D points to the $5A body, DBR=$06 and byte registers. The jump checks contact bit three or a descending speed, then a random low bit at $29:A4A3. An odd draw sends action four here. The +$03 table selects initialization, fall and recovery. Falling tests the previous contact byte before motion, clamps downward velocity only after integrating the position and exits through the normal terrain pass at $29:A3BE. This makes floor detection and the camera request separate visits.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Action four returns to zero when the marker is negative. | `29:A4EA` |
| Actor at D | +$03 | 1 | Even offsets zero, two and four. | `29:A4AC`, `29:A4B9`, `29:A4C7`, `29:A4EC` |
| Actor at D | +$0F | 1 | Pose marker with completion in bit seven. | `29:A4E6` |
| Actor at D | +$1C | 2 | Signed upward speed in subpixels per visit. | `29:A4BB`, `29:A4BD`, `29:A4DD`, `29:A4E1` |
| Actor at D | +$2B | 1 | Bit two gives floor contact after the previous pass. | `29:A4BF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A4B1` | `B7 A4` | `29` | `29:A4B7` | `29:A4AE` | Offset $00. Initialize the fall. |
| `29:A4B3` | `BF A4` | `29` | `29:A4BF` | `29:A4AE` | Offset $02. Check contact before updating the position. |
| `29:A4B5` | `E6 A4` | `29` | `29:A4E6` | `29:A4AE` | Offset $04. Wait for the animation marker. |
| `29:A4CC` | `A9 DF 08` | encoded | `08:DFA9` | `29:A4CB` | Set the vertical shake parameters. |
| `29:A4D2` | `40 AC` | `29` | `29:AC40` | `29:A4D1` | Update the attachment and tail-call the animation selector. |
| `29:A4D5` | `19 D9 00` | encoded | `00:D919` | `29:A4D4` | Integrate gravity and move. |
| `29:A4EF` | `54 AC` | `29` | `29:AC54` | `29:A4EE` | Advance the current pose in either case. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A4AC

Dispatch by a byte offset in a table of near words

```asm
; Source    M   X   Instruction       Interpretation
29:A4AC   8   8   LDX $03           ; Read the body substep.
29:A4AE   8   8   JMP ($A4B1,X)     ; Jump to the current drop phase in bank $29.
```

### 29:A4B7

Clear both speed bytes on entry and consume saved contact

```asm
; Source    M   X   Instruction       Interpretation
29:A4B7   8   8   LDA #$02          ; Select the fall phase.
29:A4B9   8   8   STA $03           ; Publish two before testing contact.
29:A4BB   8   8   STZ $1C           ; Clear the fractional speed byte.
29:A4BD   8   8   STZ $1D           ; Clear the signed integer speed byte.
29:A4BF   8   8   LDA $2B           ; Read the contact saved by the preceding terrain pass.
29:A4C1   8   8   BIT #$04          ; Test floor contact.
29:A4C3   8   8   BEQ $29:A4D4      ; Airborne continues into gravity.
29:A4C5   8   8   LDA #$04          ; Advance to the recovery pose.
29:A4C7   8   8   STA $03           ; Install substep four.
29:A4C9   8   8   LDA #$1E          ; Request thirty vertical shake ticks.
29:A4CB   8   8   JSL $08DFA9       ; Set the vertical shake parameters.
29:A4CF   8   8   LDA #$02          ; Select pose two.
29:A4D1   8   8   JMP $AC40         ; Update the attachment and tail-call the animation selector.
```

### 29:A4D4

Cap the updated speed after applying movement

```asm
; Source    M   X   Instruction       Interpretation
29:A4D4   8   8   JSL $00D919       ; Integrate gravity and move.
29:A4D8   8   8   REP #$20          ; Use word accumulator and memory operations.
29:A4DA  16   8   LDA #$FB00        ; Downward cap of five pixels per visit.
29:A4DD  16   8   CMP $1C           ; Subtract current speed for flags.
29:A4DF  16   8   BMI $29:A4E3      ; Negative leaves the less negative speed alone in the tested range.
29:A4E1  16   8   STA $1C           ; Store the cap on equality or faster descent.
29:A4E3  16   8   SEP #$20          ; Return to byte operations.
29:A4E5   8   8   RTS               ; Resume the common terrain pass.
```

### 29:A4E6

Observe the marker before animation advances

```asm
; Source    M   X   Instruction       Interpretation
29:A4E6   8   8   LDA $0F           ; Read the saved pose marker.
29:A4E8   8   8   BPL $29:A4EE      ; Nonnegative holds both state bytes.
29:A4EA   8   8   STZ $02           ; Reset action.
29:A4EC   8   8   STZ $03           ; Reset phase.
29:A4EE   8   8   JMP $AC54         ; Advance the current pose in either case.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-shared-29ae4b.md`
- `docs/parity/native-code/x2/x2-shared-08df87.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_bank29_weapon.py`

## Open questions

- Regression starts from stage 09 event 103 in the active jump step four with forced ceiling contact, Y=41, old upward velocity $0321 and RNG seed one. The real $00:D211 dispatch selects the drop on zero. Visit one overwrites the old velocity and begins the fall. At 20 the cap first stores $FB00 and Y is 93. At 21 Y is 98. Contact at Y=165 arrives on 34 but the vertical camera request for 30 appears on 35 with substep four.
- Animation sets bit seven at 53. The next body visit clears both state bytes before advancing animation once more. The test keeps camera timing outside the actor. X2BossesModule lacks a Violen controller. Reuse the earlier collision byte for action dispatch and the fresh result for the following visit, including the extra pass after the pose marker.
