# X2 — Overdrive Ostrich jump, screen exit and deferred signal

Entry `$08:F2C9` at file offset `$0472C9` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. Role 2 uses the $08:F2BC dispatcher and $08:F2C1 words in x2-shared-08ca5c. That note also covers $08:F302, $08:F360, $08:F3D4 and $08:F3EB. With the body, runner and jumper in ascending order and t0 the opening request, the child first runs on t89. Two anticipation submissions are suppressed before the child becomes visible on t92. The terminal marker appears on t110. The next visit selects script 1 and requests command $73. Movement spans t112–141. The display test fails on t141 and the following visit stores integer (6226,775) and flags word $0441. The countdown reaches zero on t172. The body at $0D18 consumes the signal on t173.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$01 | 1 | Role 2 steps 0, 2, 4 and 6. | `08:F2CB`, `08:F327`, `08:F3A2` |
| Type 3 ID $35 at D | +$05 | 2 | Projected integer X. | `08:F352`, `08:F388`, `08:F3C2` |
| Type 3 ID $35 at D | +$08 | 2 | Last submitted integer Y. | `08:F38E` |
| Type 3 ID $35 at D | +$0E | 1 | Window result from the preceding visit. | `08:F31A`, `08:F382` |
| Type 3 ID $35 at D | +$0F | 1 | Animation marker, negative on completion. | `08:F321` |
| Type 3 ID $35 at D | +$10 | 1 | Resource key. | `08:F2EB` |
| Type 3 ID $35 at D | +$11 | 2 | Flags, including facing, and submission selector. | `08:F2D7`, `08:F2E3`, `08:F2E7`, `08:F394` |
| Type 3 ID $35 at D | +$1A | 2 | Horizontal rate cleared during setup. | `08:F2FB` |
| Type 3 ID $35 at D | +$1C | 2 | Upward rate used by the gravity step. | `08:F300`, `08:F3CD` |
| Type 3 ID $35 at D | +$1E | 1 | Gravity byte. | `08:F2F7`, `08:F3CD` |
| Type 3 ID $35 at D | +$33 | 2 | Scale clamped to $1000. | `08:F370`, `08:F37E` |
| Type 3 ID $35 at D | +$37 | 1 | Two initial holds, then a 30-turn completion delay. | `08:F31E`, `08:F363`, `08:F367`, `08:F39E`, `08:F3DC` |
| Long WRAM | $7F:CD90 | 1 | Ready signal written immediately before retirement. | `08:F3E2` |
| Long WRAM | $7F:CD91 | 2 | Integer X. | `08:F38A` |
| Long WRAM | $7F:CD93 | 2 | Integer Y. | `08:F390` |
| Long WRAM | $7F:CD95 | 2 | Low flags and high submission selector. | `08:F396` |
| Long WRAM | $7F:CD98 | 2 | Shared integer track, held except for camera corrections. | `08:F340`, `08:F344`, `08:F3B0`, `08:F3B4` |
| Long WRAM | $7F:CD9A | 2 | Previous camera left. | `08:F337`, `08:F357`, `08:F3A7`, `08:F3C7` |
| Low WRAM | $1E5D | 2 | Current camera left. | `08:F33C`, `08:F349`, `08:F34F`, `08:F354`, `08:F3AC`, `08:F3B9`, `08:F3BF`, `08:F3C4` |
| Long WRAM | $7F:824E | 1 | Live tile byte. | `08:F2D1` |
| Long WRAM | $7F:834F | 1 | Live attribute byte. | `08:F2DB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:F32C` | `90 C6 08` | encoded | `08:C690` | `08:F32B` | Select script 1 before this visit’s shared advance. |
| `08:F332` | `1E 85 00` | encoded | `00:851E` | `08:F331` | Submit command $73. Its argument is the only cue property used here. |
| `08:F35E` | `C9 F6` | `08` | `08:F6C9` | `08:F35D` | Advance the script, then $08:F360 submits one slice. |
| `08:F36A` | `59 D8 00` | encoded | `00:D859` | `08:F369` | Test and submit. The first accepted visit is t92 in the ordinary opening. |
| `08:F3CE` | `8D D9 00` | encoded | `00:D98D` | `08:F3CD` | Subtract gravity before moving. The i-th update gives upward rate 1536−16i and Y in subpixels 926×256−1536i+8i(i+1). |
| `08:F3D2` | `C9 F6` | `08` | `08:F6C9` | `08:F3D1` | Advance the script before the slice at $08:F3D4. |
| `08:F3D8` | `59 D8 00` | encoded | `00:D859` | `08:F3D7` | The tested window is [−32,288) horizontally and [−16,240) vertically from the camera. At camera Y=792, Y=775 leaves it. |
| `08:F3E7` | `5C DB 00` | encoded | `00:DB5C` | `08:F3E6` | Clear words +$00, +$02 and +$0E on this child. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:F2C9

Initialize role 2 before its existing script setup

```asm
; Source    M   X   Instruction       Interpretation
08:F2C9   8   8   LDA #$02
08:F2CB   8   8   STA $01           ; Select the anticipation step.
08:F2CD   8   8   STZ $35           ; Clear the adjacent scratch bytes.
08:F2CF   8   8   STZ $36
08:F2D1   8   8   LDA $7F824E       ; Take the tile byte from key $4E.
08:F2D5   8   8   STA $18
08:F2D7   8   8   LDA $11
08:F2D9   8   8   AND #$C0
08:F2DB   8   8   ORA $7F834F       ; Attribute lookup still uses $4F.
08:F2DF   8   8   AND #$CF
08:F2E1   8   8   ORA #$01
08:F2E3   8   8   STA $11           ; Save high flags and adjusted attributes with bit 0 set.
08:F2E5   8   8   LDA #$04
08:F2E7   8   8   STA $12           ; Set the submission selector to 4.
08:F2E9   8   8   LDA #$4E
08:F2EB   8   8   STA $10           ; Resource key $4E.
08:F2ED   8   8   LDA #$04
08:F2EF   8   8   STA $26           ; Set the local control bytes to 4.
08:F2F1   8   8   STA $27
08:F2F3   8   8   STZ $30
08:F2F5   8   8   LDA #$10
08:F2F7   8   8   STA $1E           ; Gravity 16 in subpixel units.
08:F2F9   8   8   REP #$20
08:F2FB  16   8   STZ $1A           ; Cancel the signed horizontal speed copied by role 4.
08:F2FD  16   8   LDA #$0600
08:F300  16   8   STA $1C           ; Store upward rate $0600. Continue with directory $05:A548, scale $2A00 and group $4A at $08:F302.
```

### 08:F31A

Return from the existing script load

```asm
; Source    M   X   Instruction       Interpretation
08:F31A   8   8   INC $0E           ; The fresh child has a nonzero low display flag before the first submission.
08:F31C   8   8   LDA #$02
08:F31E   8   8   STA $37           ; Suppress the next two display calls.
08:F320   8   8   RTS               ; Return with M8 X8.
```

### 08:F321

Use the previous animation marker before stepping

```asm
; Source    M   X   Instruction       Interpretation
08:F321   8   8   LDA $0F           ; Read the animation flags before the script advance.
08:F323   8   8   BPL $08:F335      ; A clear high bit stays in anticipation.
08:F325   8   8   LDA #$04
08:F327   8   8   STA $01           ; Arm the jump step.
08:F329   8   8   LDA #$01
08:F32B   8   8   JSL $08C690       ; Select script 1 before this visit’s shared advance.
08:F32F   8   8   LDA #$73
08:F331   8   8   JSL $00851E       ; Submit command $73. Its argument is the only cue property used here.
08:F335   8   8   REP #$20
08:F337  16   8   LDA $7FCD9A
08:F33B  16   8   SEC
08:F33C  16   8   SBC $1E5D         ; Compute old camera left minus current.
08:F33F  16   8   CLC
08:F340  16   8   ADC $7FCD98       ; Add the retained integer track.
08:F344  16   8   STA $7FCD98       ; Store the corrected track with no horizontal speed.
08:F348  16   8   SEC
08:F349  16   8   SBC $1E5D         ; Subtract current camera left again to get the relative offset.
08:F34C  16   8   LSR A             ; Two logical shifts divide the unsigned word by four.
08:F34D  16   8   LSR A
08:F34E  16   8   CLC
08:F34F  16   8   ADC $1E5D         ; Add camera left.
08:F352  16   8   STA $05           ; Replace integer X.
08:F354  16   8   LDA $1E5D
08:F357  16   8   STA $7FCD9A       ; Retain camera left for the next visit.
08:F35B  16   8   SEP #$20
08:F35D   8   8   JSR $F6C9         ; Advance the script, then $08:F360 submits one slice.
```

### 08:F363

Suppress the first two displays only

```asm
; Source    M   X   Instruction       Interpretation
08:F363   8   8   DEC $37           ; Count down after submitting the transform slice.
08:F365   8   8   BPL $08:F36D      ; 2→1 and 1→0 both skip the screen test.
08:F367   8   8   STZ $37           ; Underflow from zero saturates back to zero.
08:F369   8   8   JSL $00D859       ; Test and submit. The first accepted visit is t92 in the ordinary opening.
08:F36D   8   8   RTS               ; Return through the role dispatch.
```

### 08:F36E

Shrink first, then inspect the preceding screen result

```asm
; Source    M   X   Instruction       Interpretation
08:F36E   8   8   REP #$20
08:F370  16   8   LDA $33
08:F372  16   8   SEC
08:F373  16   8   SBC #$0180        ; Subtract $0180 from the current scale.
08:F376  16   8   CMP #$1000
08:F379  16   8   BPL $08:F37E      ; Nonnegative difference from $1000 keeps the result in the tested domain.
08:F37B  16   8   LDA #$1000
08:F37E  16   8   STA $33           ; Store the clamped scale even on the capture visit.
08:F380  16   8   SEP #$20
08:F382   8   8   LDA $0E           ; Read the prior screen result after $00:D211 has cleared bit 7.
08:F384   8   8   BNE $08:F3A5      ; Any nonzero low flags continue motion.
08:F386   8   8   REP #$20
08:F388  16   8   LDA $05
08:F38A  16   8   STA $7FCD91       ; On zero, save integer projected X.
08:F38E  16   8   LDA $08
08:F390  16   8   STA $7FCD93       ; Save integer Y, discarding the fractional byte.
08:F394  16   8   LDA $11
08:F396  16   8   STA $7FCD95       ; Save two bytes at once. The body reads only direction bit 6.
08:F39A  16   8   SEP #$20
08:F39C   8   8   LDA #$1E
08:F39E   8   8   STA $37           ; Start a fresh 30-turn wait without decrementing yet.
08:F3A0   8   8   LDA #$06
08:F3A2   8   8   STA $01           ; Select the countdown phase.
08:F3A4   8   8   RTS               ; Return without moving or submitting.
```

### 08:F3A5

Projected jump movement

```asm
; Source    M   X   Instruction       Interpretation
08:F3A5   8   8   REP #$20
08:F3A7  16   8   LDA $7FCD9A
08:F3AB  16   8   SEC
08:F3AC  16   8   SBC $1E5D         ; Apply old minus current camera left.
08:F3AF  16   8   CLC
08:F3B0  16   8   ADC $7FCD98
08:F3B4  16   8   STA $7FCD98       ; Save the corrected track.
08:F3B8  16   8   SEC
08:F3B9  16   8   SBC $1E5D         ; Form the relative offset.
08:F3BC  16   8   LSR A             ; Logical division by four as in anticipation.
08:F3BD  16   8   LSR A
08:F3BE  16   8   CLC
08:F3BF  16   8   ADC $1E5D
08:F3C2  16   8   STA $05           ; Update integer X before movement.
08:F3C4  16   8   LDA $1E5D
08:F3C7  16   8   STA $7FCD9A       ; Remember camera left.
08:F3CB  16   8   SEP #$20
08:F3CD   8   8   JSL $00D98D       ; Subtract gravity before moving. The i-th update gives upward rate 1536−16i and Y in subpixels 926×256−1536i+8i(i+1).
08:F3D1   8   8   JSR $F6C9         ; Advance the script before the slice at $08:F3D4.
```

### 08:F3D7

Update the window flag for the next visit

```asm
; Source    M   X   Instruction       Interpretation
08:F3D7   8   8   JSL $00D859       ; The tested window is [−32,288) horizontally and [−16,240) vertically from the camera. At camera Y=792, Y=775 leaves it.
08:F3DB   8   8   RTS               ; Return after the final out-of-window transform.
```

### 08:F3DC

Wait for thirty actor visits

```asm
; Source    M   X   Instruction       Interpretation
08:F3DC   8   8   DEC $37           ; The countdown starts on the visit after capture.
08:F3DE   8   8   BNE $08:F3EA      ; Nonzero returns without touching the mailbox.
08:F3E0   8   8   LDA #$01
08:F3E2   8   8   STA $7FCD90       ; Publish readiness before retirement.
08:F3E6   8   8   JSL $00DB5C       ; Clear words +$00, +$02 and +$0E on this child.
08:F3EA   8   8   RTS               ; The body may read the new signal later in this scan or the next one.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-shared-08ca5c.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs`
- `XSharp.Tests/X2OverdriveRunnerControlTests.cs`
- `XSharp.Bosses.X2/OverdriveAtlas.cs`
- `tools/parity/test_x2_boss_victory.py`
- `tools/parity/test_x2_bank08_ostrich_runner.py`

## Open questions

- The projection reuses the previous track without horizontal acceleration. Both right shifts are logical. A directed discontinuity from camera left 6052 to 6408 on t91 produces X=22790 after a 16-bit wrap. This arithmetic control does not imply such camera motion during play.
- OverdriveRunnerControl models the marker, scale, vertical motion and previous visibility test. Its initial phase depends on the admission argument. A transfer to a later slot in the same pass starts immediately, while a slot already visited starts on the next pass. The managed runner retains Flags=128 after retirement where the CPU clears +$0E and +$0F together. The host no longer displays the inactive runner. Keep that difference separate from the observed handoff timing.
- The CPU test uses a ready Cx4 status and blank result windows. It checks command order, display admission and actor writes. Actual hardware completion and the visible transformed image remain separate measurements.
