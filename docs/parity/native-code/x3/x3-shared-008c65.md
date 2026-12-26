# X3 — Attract checkpoint preparation, vertical preload and READY handoff

On X3 USA, the title loader at $00:89EC copies the selector-zero header. The first $00:8BE1 visit installs checkpoint 1 for stage 0 and the following visits enter this note through the two near words at $00:8C1F and $00:8C21. Enter bank zero with M8/X8, D=0 and DBR=$06. The outer caller supplies the RTS frame. A/X/Y and arithmetic flags are scratch. The long calls balance RTL against their own return addresses. The phase-zero setup across $00:8C65 (file $000C65) yields to the scheduler, optionally clears the event buffer and moves the camera back by 256 pixels. Eight more visits scan down to and including the saved row. Only the next positive difference installs X. Phase two starts a separate READY object and waits for its active byte to clear before enabling phase four. The first input read happens on the next visit. All visit numbers below count from zero at $00:8BE1.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D zero | $3B | 1 | Even phase offset. State zero starts the sweep. Two waits for READY. Four admits normal playback. | `00:8CB7`, `00:8D35` |
| D zero | $3C | 1 | Nonzero bypasses initialization in the current phase. Both transitions reset it. | `00:8C27`, `00:8C38`, `00:8CB9`, `00:8CBC`, `00:8CC0`, `00:8D37` |
| D zero | $D6 | 2 | Target camera top from the checkpoint. | `00:8C78`, `00:8C96`, `00:8CA1` |
| Low WRAM | $0040 | 1 | First worker active byte. Wait at least once before sampling it. | `00:A2D6` |
| Low WRAM | $1E60 | 2 | Camera top. Scan 800, 832, 864, 896, 928, 960, 992 and 1024. Discard 1056. | `00:8C75`, `00:8C7E`, `00:8C8D`, `00:8C93`, `00:8CA3` |
| Low WRAM | $1E7C | 2 | Previous top. In this path it holds 736 through the equality scan. | `00:8C85`, `00:8CA6` |
| Low WRAM | $1CF8 | 1 | READY activation followed by repeated post-update reads. Absent or retired allows the phase change. | `00:8CCA`, `00:8CF7`, `00:8D2E` |
| Low WRAM | $1D02 | 1 | READY object ID at +$0A. Written even if the active byte is immediately cleared. | `00:8CCF` |
| Low WRAM | $1F23 | 1 | Set before the first publication of phase two. | `00:8CC4` |
| Low WRAM | $1FAE | 1 | Stage index. | `00:8CD2` |
| Low WRAM | $1F18 | 1 | Nonzero shares the nonzero-stage route. | `00:8CD5` |
| Low WRAM | $1FB3 | 1 | Suppress the newly acquired slot only on the alternate route. | `00:8CF2` |
| Low WRAM | $1E62 | 3 | First and third bytes receive 4. The middle byte is untouched by these two stores. | `00:8CE8`, `00:8CED` |
| Low WRAM | $1E6F | 1 | Stage-zero mode. | `00:8CE3` |
| Low WRAM | $1F39 | 1 | Incremented after the object retires. One on the observed transfer to state four. | `00:8D39` |
| CX4 | $7F4C | 1 | Byte write after the WRAM vector returns. | `00:8C35` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8C30` | `A6 26 7E` | encoded | `7E:26A6` | `00:8C2F` | Reset copy vector 2. |
| `00:8CB1` | `CC E5 00` | encoded | `00:E5CC` | `00:8CB0` | Player dispatch with D=$09D8. |
| `00:8C66` | `62 81` | `00` | `00:8162` | `00:8C65` | Staging yield. |
| `00:8C71` | `C9 A1` | `00` | `00:A1C9` | `00:8C70` | Restored scene setup. |
| `00:8C9F` | `3A DE` | `00` | `00:DE3A` | `00:8C9E` | Scan the current band. |
| `00:8CC8` | `59 DD` | `00` | `00:DD59` | `00:8CC7` | First publication. |
| `00:8CDD` | `C6 DF` | `00` | `00:DFC6` | `00:8CDC` | Stage-zero pass. |
| `00:8D21` | `07 DB` | `00` | `00:DB07` | `00:8D20` | First waiting pass. |
| `00:8D24` | `C6 DF` | `00` | `00:DFC6` | `00:8D23` | Second waiting pass. |
| `00:8D27` | `C6 E0` | `00` | `00:E0C6` | `00:8D26` | Third waiting pass. |
| `00:8D2C` | `59 DD` | `00` | `00:DD59` | `00:8D2B` | Publish before testing active. |
| `00:A2CE` | `62 81` | `00` | `00:8162` | `00:A2CD` | First yield. |
| `00:A2D1` | `E0 B1` | `00` | `00:B1E0` | `00:A2D0` | Start worker at $B1FC. |
| `00:A2D4` | `62 81` | `00` | `00:8162` | `00:A2D3` | Poll only after yielding. |
| `00:A2DC` | `A9 B5` | `00` | `00:B5A9` | `00:A2DB` | Start the next job at $B5CC. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8C27

Phase zero. First admission goes through the reset and staging calls already reviewed at $8C3A.

```asm
; Source    M   X   Instruction       Interpretation
00:8C27   8   8   LDX $3C           ; Use the substate as a byte test.
00:8C29   8   8   BNE $00:8C8B      ; Any nonzero value selects the vertical sweep.
00:8C2B   8   8   LDA #$02          ; Supply accumulator 2 to the installed CX4 service.
00:8C2D   8   8   LDX #$00          ; Supply X zero.
00:8C2F   8   8   JSL $7E26A6       ; Call vector 2 in WRAM, copied from $00:D776.
00:8C33   8   8   LDA #$01          ; Load constant one without reading back the previous value.
00:8C35   8   8   STA $7F4C         ; Replace the CX4 register byte at DBR:$7F4C.
00:8C38   8   8   INC $3C           ; Advance from zero to one before staging.
```

### 00:8C65

Resume after the $8C62 transfer. $8C68 checks whether to clear the event buffer.

```asm
; Source    M   X   Instruction       Interpretation
00:8C65   8   8   JSR $8162         ; Yield before even reading the skip byte.
```

### 00:8C70

Rejoin both $1FB6 paths, run scene setup, then back up the view for eight scans.

```asm
; Source    M   X   Instruction       Interpretation
00:8C70   8   8   JSR $A1C9         ; Run scene setup including the two workers at $A2CD.
00:8C73   8   8   REP #$20          ; Take 16-bit camera coordinates. Leave X and Y narrow.
00:8C75  16   8   LDA $1E60         ; Read the restored camera top, 1024 here.
00:8C78  16   8   STA $D6           ; Keep the destination in low WRAM.
00:8C7A  16   8   SEC               ; Start an exact subtraction without borrow.
00:8C7B  16   8   SBC #$0100        ; Move back 256 pixels, modulo 65536.
00:8C7E  16   8   STA $1E60         ; Set the first camera top to 768.
00:8C81  16   8   SEC               ; Discard any borrow from the first subtraction.
00:8C82  16   8   SBC #$0020        ; Go one 32-pixel band farther back.
00:8C85  16   8   STA $1E7C         ; Set the previous value to 736.
00:8C88  16   8   SEP #$20          ; Resume byte accumulator mode.
00:8C8A   8   8   RTS               ; Return without running a scan or spawning X.
```

### 00:8C8B

Later phase-zero visits. Compare the 16-bit difference by Z then N. V does not participate.

```asm
; Source    M   X   Instruction       Interpretation
00:8C8B   8   8   REP #$21          ; Clear C and widen A before the addition.
00:8C8D  16   8   LDA $1E60         ; Read the current top.
00:8C90  16   8   ADC #$0020        ; Advance by exactly 32 modulo 65536.
00:8C93  16   8   STA $1E60         ; Commit even a provisional overshoot.
00:8C96  16   8   CMP $D6           ; Subtract the saved goal into flags only.
00:8C98  16   8   BEQ $00:8C9C      ; Include the exact goal in the last scan.
00:8C9A  16   8   BPL $00:8CA1      ; Positive nonzero difference with bit 15 clear ends the sweep.
00:8C9C  16   8   SEP #$20          ; Restore M8 for the scan path including negative differences.
00:8C9E   8   8   JMP $DE3A         ; Tail to the event scan with the existing caller return address.
```

### 00:8CA1

Clamp the first overshoot and call the player with D pointing into the actor record.

```asm
; Source    M   X   Instruction       Interpretation
00:8CA1   8   8   LDA $D6           ; Reload the destination while A is still wide.
00:8CA3   8   8   STA $1E60         ; Discard the provisional top.
00:8CA6   8   8   STA $1E7C         ; Synchronize the previous value here, after the last scan.
00:8CA9   8   8   SEP #$20          ; Pass an eight-bit accumulator to the player.
00:8CAB   8   8   PHD               ; Save D zero.
00:8CAC   8   8   PEA $09D8         ; Stage the direct-page base on the stack.
00:8CAF   8   8   PLD               ; Select the X record.
00:8CB0   8   8   JSL $00E5CC       ; Run the player once at the restored camera position.
00:8CB4   8   8   PLD               ; Restore the scheduler direct page.
00:8CB5   8   8   LDA #$02          ; Select phase two.
00:8CB7   8   8   STA $3B           ; Change the near table offset.
00:8CB9   8   8   STZ $3C           ; Reset the substate for that phase.
00:8CBB   8   8   RTS               ; Return before READY is initialized.
```

### 00:8CBC

Phase two acquires a fresh READY record. The stage-zero path can run one additional object pass.

```asm
; Source    M   X   Instruction       Interpretation
00:8CBC   8   8   LDX $3C           ; Read the substate after the previous return.
00:8CBE   8   8   BNE $00:8D1E      ; A nonzero value reuses the existing record.
00:8CC0   8   8   INC $3C           ; Enter the waiting substate before calling out.
00:8CC2   8   8   LDA #$04          ; Prepare value four.
00:8CC4   8   8   STA $1F23         ; Replace the control byte.
00:8CC7   8   8   JSR $DD59         ; Publish through the bank-three wrapper.
00:8CCA   8   8   INC $1CF8         ; Increment the active byte, which is initially zero here.
00:8CCD   8   8   LDA #$0A          ; Choose object ten.
00:8CCF   8   8   STA $1D02         ; Write offset ten at base $1CF8.
00:8CD2   8   8   LDA $1FAE         ; Read the current stage.
00:8CD5   8   8   ORA $1F18         ; Combine it with the alternate scene flag.
00:8CD8   8   8   BNE $00:8CF2      ; Any bit set selects the optional suppression test.
00:8CDA   8   8   PHP               ; Save status in the zero case.
00:8CDB   8   8   PHD               ; Save D across the separate pass.
00:8CDC   8   8   JSR $DFC6         ; Run the pass once before setting the camera parameters.
00:8CDF   8   8   PLD               ; Reinstate D.
00:8CE0   8   8   PLP               ; Restore the entry widths and flags from the combined test.
```

### 00:8CE1

Only stage zero with a zero alternate flag receives this camera setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8CE1   8   8   LDA #$05          ; Set the mode to five.
00:8CE3   8   8   STA $1E6F         ; Write the mode byte.
00:8CE6   8   8   LDA #$04          ; Select four.
00:8CE8   8   8   STA $1E64         ; Write the second parameter.
00:8CEB   8   8   LDA #$04          ; Reload the same constant.
00:8CED   8   8   STA $1E62         ; Write the first parameter.
00:8CF0   8   8   BRA $00:8CFA      ; Bypass the suppression read even when $1FB3 is nonzero.
```

### 00:8CF2

Other cases can suppress READY. Both paths share the thresholds and light task at $8CFA.

```asm
; Source    M   X   Instruction       Interpretation
00:8CF2   8   8   LDA $1FB3         ; Read the suppression byte.
00:8CF5   8   8   BEQ $00:8CFA      ; Zero retains the new record.
00:8CF7   8   8   STZ $1CF8         ; Deactivate it without erasing its ID.
```

### 00:8D1E

Wait with the ordinary three passes under saved status and direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:8D1E   8   8   PHP               ; Save widths and flags.
00:8D1F   8   8   PHD               ; Preserve the original D.
00:8D20   8   8   JSR $DB07         ; Start the first pass.
00:8D23   8   8   JSR $DFC6         ; Run the second pass.
00:8D26   8   8   JSR $E0C6         ; Run the last pass before restoring D.
00:8D29   8   8   PLD               ; Return to the caller direct page.
00:8D2A   8   8   PLP               ; Restore the saved status.
```

### 00:8D2B

End phase two only after publication and the final active-byte read.

```asm
; Source    M   X   Instruction       Interpretation
00:8D2B   8   8   JSR $DD59         ; Call the same bank-three wrapper used during setup.
00:8D2E   8   8   LDA $1CF8         ; Sample READY after its update.
00:8D31   8   8   BNE $00:8D3C      ; An active record leaves both state bytes untouched.
00:8D33   8   8   LDA #$04          ; Select ordinary playback.
00:8D35   8   8   STA $3B           ; Use offset four on the next visit.
00:8D37   8   8   STZ $3C           ; Reset that phase's substate.
00:8D39   8   8   INC $1F39         ; Increment the transition byte modulo 256.
00:8D3C   8   8   RTS               ; Return in either case. The reader cannot execute here.
```

### 00:A2CD

Two worker launches inside $A1C9. The next wait at $A2DE tests $0050.

```asm
; Source    M   X   Instruction       Interpretation
00:A2CD   8   8   JSR $8162         ; Yield before installing the first job.
00:A2D0   8   8   JSR $B1E0         ; Start $B1FC in the slot based at $0040.
00:A2D3   8   8   JSR $8162         ; Yield at least once even if that job retired immediately.
00:A2D6   8   8   LDA $0040         ; Read its live byte in the low WRAM mirror.
00:A2D9   8   8   BNE $00:A2D3      ; Keep yielding until the byte becomes zero.
00:A2DB   8   8   JSR $B5A9         ; Only then install $B5CC in the slot based at $0050.
```

## Sources

- `docs/parity/native-code/x3/x3-service-0089f3.md`
- `docs/parity/native-code/x3/x3-shared-008641.md`
- `docs/parity/native-code/x3/x3-service-7e26a0.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-shared-39b89f.md`
- `docs/parity/native-code/x3/x3-shared-00b67a.md`
- `docs/parity/native-code/x3/x3-service-0588b2.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x1/x1-shared-80e3df.md`
- `docs/parity/native-code/x2/x2-shared-00e4d5.md`
- `tools/parity/test_x3_attract_entry.py`
- `XSharp/Engine/Demos/DemoController.cs`

## Open questions

- The continuous CPU test follows visits 0 through 182. It supplies the title byte $09CC=$C8, the old seed $28EE and playback byte $50, observed at the loader. Visit 1 saves Y=1024 with left=2560. Visits 2 through 9 scan ten columns each. Visit 5 admits ID $02 at $0D18 (2720,1152) and two ID $33 records at $1818 and $1838 (2688,1152). Visit 10 spawns X at (2688,1024).
- Visit 11 installs READY. The 164 waits on visits 12 through 175 end with $1F39=1 and the reader still idle. On visit 176 the first $05:88B2 call runs. The subsequent update finishes with reader state 2, logic clock $B6, input $4000 and seed $E80A. The seed during READY was $F822. The player action is $22 at visits 176 through 182. Y holds at 1024 for two visits before advancing by eight per visit through 1064.
- The isolated controls vary $0040 for 0, 1, 2 and 255 busy reads, stage and alternate flags, suppression and the $7FFF/$8000 comparison boundary. They supply the worker completion, object and drawing callees. The continuous run executes the actual three workers in isolation with immediate grants, empty output queues, CX4 port readback and four command hooks. These logical visits cannot establish elapsed video time.
- X1 and X2 use their own near-return input readers. The XSharp demo API controls external playback. Its presence does not establish an in-game equivalent for this title sequence. The separate BSNESv115+ trace reaches visit 176 at video frame 11930. At visit zero the probe has $0000 at $D6 while the title left $04FF there. Compare this scratch word as a camera goal only after its first write at $8C78. The complete managed title entry remains open.
