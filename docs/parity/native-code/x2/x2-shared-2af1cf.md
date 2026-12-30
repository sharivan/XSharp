# X2 — Stage 03 checkpoint 4 from actor admission to the player completion signal

Entry $2A:F1CF at file $1571CF. M8/X8, DBR=$06, D at a 32-byte slot. Stage 03 event 72 at $29:E01D creates type 1 actor $41/00 at (1472,413). Its first pass sets lifetime two and submits before testing the player. Active passes wait for player action zero, request a window and follow its two status bytes. The window releases bit 7 at $1F3F after the actor has tested it. The actor then posts $B4 after the player has run. The player writes $FF to $1F36 on leaving the upper margin. The stage reads this sign later in the same pass.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small actor D | +$01 | 1 | Lifetime byte. Only zero initializes and four retires. | `2A:F1C4`, `2A:F1D1` |
| Small actor D | +$02 | 1 | Action offset. Action six retains lifetime two. | `2A:F1E7`, `2A:F248` |
| Small actor D | +$11 | 1 | Resource key. | `2A:F1D7` |
| Small actor D | +$13 | 1 | Script duration. Starts at $80 and decrements only when $1F51 is zero. | `2A:F1DF`, `2A:F1F1` |
| Small actor D | +$16 | 1 | Script group. | `2A:F1DB` |
| Small actor D | +$18 | 1 | Cleared before selection. | `2A:F1D3` |
| WRAM | $1F3F | 1 | Sign shared by the small actor and window. Exhaustion leaves the old sign intact. | `2A:F241`, `02:E66E` |
| WRAM | $1F51 | 1 | Separate script clock gate. | `2A:F1EC` |
| WRAM | $1F36 | 1 | Written by the player and read by the stage in that order. | `08:B60C`, `00:9BC8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:F1C9` | `CF F1` | `2A` | `2A:F1CF` | `2A:F1C6` | Initialization. |
| `2A:F1CB` | `E7 F1` | `2A` | `2A:F1E7` | `2A:F1C6` | Active dispatch. |
| `2A:F1CD` | `73 F2` | `2A` | `2A:F273` | `2A:F1C6` | Retirement. |
| `2A:F1F9` | `01 F2` | `2A` | `2A:F201` | `2A:F1E9` | Wait for player action zero. |
| `2A:F1FB` | `41 F2` | `2A` | `2A:F241` | `2A:F1E9` | Read window status. |
| `2A:F1FD` | `61 F2` | `2A` | `2A:F261` | `2A:F1E9` | Follow the selector gate. |
| `2A:F1FF` | `72 F2` | `2A` | `2A:F272` | `2A:F1E9` | Return directly. |
| `2A:F1E0` | `90 C6 08` | encoded | `08:C690` | `2A:F1DF` | Select record zero. |
| `2A:F1E4` | `59 D8 00` | encoded | `00:D859` | `2A:F1E3` | Initial submission. |
| `2A:F1F2` | `73 C6 08` | encoded | `08:C673` | `2A:F1F1` | Conditional script tick. |
| `2A:F1F6` | `59 D8 00` | encoded | `00:D859` | `2A:F1F5` | Active submission. |
| `2A:F24B` | `38 DD 08` | encoded | `08:DD38` | `2A:F24A` | Post $B4. |
| `2A:F274` | `5C DB 00` | encoded | `00:DB5C` | `2A:F273` | Retire the small slot. |
| `08:B602` | `15 C6` | `08` | `08:C615` | `08:B601` | Upward step. |
| `08:B605` | `13 D8 00` | encoded | `00:D813` | `08:B604` | Camera guard. |
| `08:B610` | `86 BA` | `08` | `08:BA86` | `08:B60F` | Finish departure. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:F1C4

Route a slot with D=$1878 in the stage fixture.

```asm
; Source    M   X   Instruction       Interpretation
2A:F1C4   8   8   LDX $01           ; Lifetime, in bytes. The actor reaches this call with X8.
2A:F1C6   8   8   JMP ($F1C9,X)     ; Read a word in bank $2A. Zero takes the separate initialization path.
```

### 2A:F1CF

Prepare the first record before submitting.

```asm
; Source    M   X   Instruction       Interpretation
2A:F1CF   8   8   LDA #$02
2A:F1D1   8   8   STA $01           ; Set lifetime two. Action zero is left alone.
2A:F1D3   8   8   STZ $18           ; Discard this byte even if the allocator preserved a nonzero value.
2A:F1D5   8   8   LDA #$39
2A:F1D7   8   8   STA $11           ; Resource key $39.
2A:F1D9   8   8   LDA #$9F
2A:F1DB   8   8   STA $16           ; Group $9F.
2A:F1DD   8   8   LDA #$00
2A:F1DF   8   8   JSL $08C690       ; Load record zero. The initial duration is $80.
2A:F1E3   8   8   JML $00D859       ; Tail transfer without decrementing or checking the player.
```

### 2A:F1E7

Dispatch action before testing the shared clock gate.

```asm
; Source    M   X   Instruction       Interpretation
2A:F1E7   8   8   LDX $02
2A:F1E9   8   8   JSR ($F1F9,X)     ; Zero waits for arrival, two reads the sign, four follows $1F50 and six returns directly.
2A:F1EC   8   8   LDA $1F51
2A:F1EF   8   8   BNE $2A:F1F5      ; Any nonzero value skips the tick, including a positive one.
2A:F1F1   8   8   JSL $08C673       ; Advance even on the visit that changes the record if the gate permits.
2A:F1F5   8   8   JML $00D859       ; Both branches reach the submission helper.
```

### 2A:F241

Check the sign in action two.

```asm
; Source    M   X   Instruction       Interpretation
2A:F241   8   8   LDA $1F3F
2A:F244   8   8   BMI $2A:F24F      ; The slot runs before the window and still takes this branch on visit 287.
2A:F246   8   8   LDA #$06
2A:F248   8   8   STA $02           ; On 288 switch to the inert action first.
2A:F24A   8   8   JSL $08DD38       ; Player +$A3 receives $B4 after its own update.
2A:F24E   8   8   RTS
```

### 2A:F273

Retire a slot forced to lifetime four.

```asm
; Source    M   X   Instruction       Interpretation
2A:F273   8   8   JML $00DB5C       ; The test confirms the cleared header and retained ID. This path is independent of action four.
```

### 02:E668

Release the sign with D=$1898 in the window.

```asm
; Source    M   X   Instruction       Interpretation
02:E668   8   8   LDA #$06
02:E66A   8   8   STA $02           ; Prepare the final action. The small slot itself is cleared on the next pass.
02:E66C   8   8   LDA #$80
02:E66E   8   8   TRB $1F3F         ; Clear only bit seven of $1F3F.
```

### 08:B601

Advance $34/04 with D=$09D8.

```asm
; Source    M   X   Instruction       Interpretation
08:B601   8   8   JSR $C615         ; Subtract the positive speed magnitude from the fixed-point Y position.
08:B604   8   8   JSL $00D813
08:B608   8   8   BCC $08:B600      ; Carry clear stays within the camera guard.
08:B60A   8   8   LDA #$FF
08:B60C   8   8   STA $1F36         ; The eighteenth move from Y 415 sets $1F36 to $FF before actor dispatch.
08:B60F   8   8   JMP $BA86         ; Return the player to $18/00.
```

### 00:9BC8

Sample the signal with D=0 after the actor passes.

```asm
; Source    M   X   Instruction       Interpretation
00:9BC8   8   8   LDA $1F36
00:9BCB   8   8   BPL $00:9C0A      ; The sign changes the branch outcome on visit 315. The fixture stops before $9BCD.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-shared-08c615.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-00ea07.md`
- `docs/parity/native-checkpoints/README.md`
- `docs/parity/native-placements/x2.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`
- `tools/parity/test_x2_stage03_signal.py`
- `tools/parity/test_x2_gator_wave.py`
- `tools/parity/test_x2_crab_rematch.py`

## Open questions

- With seven clears, $1FD6..$1FD8 = $C0,$80,$80 and $1FAF initially zero, $00:9A71 reaches $9AF3. The loader chooses 03/4 and the return sets $1FAF to $40 and $D3 to $1E. Nine scans raise camera Y from 32 to 288, then clamp. Scan four admits three $33 actors at Y 400 and the $41 slot at $1878. Equality on scan eight still goes through the placement scanner. Scan nine copies player (1344,288) and posts the brightness task. With eight clears and no existing sign at $1FAF, two additional controls reach the same load via $9B13 and return $E0 and $18.
- Actor visits start after the ninth scan. Visit 27 ends the player arrival at Y 415. The placement posts $9E and selector $18, replacing $40 with $20. The $2A window at $1898 runs immediately. Brightness releases $D3 on visit 29. From 30 the clock at $09CC increments twice per pass. With raw Start held from visit 159, worker $60 starts after that pass and writes two to $1F50 on 160. The actor selects record one on 161, then zero on 258 after worker retirement on 257. Status $1F51 suppresses the tick independently of both selectors.
- On 287, window action six clears the sign after the earlier slot has checked it. The next visit posts $B4, switches to action six and never retries. The player starts $34/02 on 289 and reaches $34/04 on 297. Eighteen upward steps of $0AA6 begin on 298. The player reaches Y 223 plus 84/256 on 315. The earlier isolated starting coordinate Y 288 in x2-shared-08c615 requires only seven steps. Here the arrival and intervening wait change the starting point. The activation order and completion writer left open in x2-additional-checkpoints-03 are therefore established for these inputs.
- Default 03.xlevel has the matching event and checkpoint IDs zero through three. The CPU test resolves record four through $06:A509 to $06:A78B. The campaign flags, completed loader jobs, drained queues, raw input and ordering of tasks relative to presentation are controlled. No live replay, full preceding victory, subsequent scene or managed scene execution is inferred.
