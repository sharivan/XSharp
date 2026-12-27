# X3 — Checkpoint-four reload, overwritten right limit and the first two scroll records

$00:ADE2 (headerless file offset $002DE2). In mode six the second branch enters $00:ADB2 with $D2=2 and $D3=0. Only $D4 zero calls $A52B, selects stage zero checkpoint four and reaches $A1C9 through $B11D. The loader uses $06:A9EC. The script clears progress, increments $D4 once, selects route two and yields. This continuation subtracts eight from the requested right limit until equality with 256. The first decrement is undone by camera initialization in the observed route. Byte X, DBR=$06 and D zero on this path. A is explicitly widened after each resume.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1E70 | 2 | Requested horizontal upper bound. The equality test is on the post-subtraction word. | `00:ADE4`, `00:ADEB` |
| Scroll owner $1098 | +$04 | 3 | First X accumulator, little endian with fraction first. No store at $AE64 or $AE6A initializes it. | `00:AEA5`, `00:AEB2` |
| Scroll owner $10D8 | +$04 | 3 | Second X accumulator. Only its integer word receives both seeding stores. | `00:AE64`, `00:AE6A`, `00:AEAD`, `00:AEB8` |
| Both scroll records | +$1A | 2 | Horizontal velocities used by the common integrator. | `00:AE70`, `00:AE76`, `00:AEA5`, `00:AEAD` |
| Low WRAM | $00D4 | 1 | Even phase. Phase two retains the value until task retirement. | `00:AEC1`, `00:AED3`, `00:AF0C`, `00:AF0E`, `00:AF38`, `00:AF3A` |
| Low WRAM | $00D6 | 8 | Four window bounds, each a word. The first moves by eight in phase zero. | `00:AE39`, `00:AE3C`, `00:AE41`, `00:AE46`, `00:AF00`, `00:AF06` |
| Low WRAM | $00DE | 1 | Most recent worker signal, reset before the request and updated after suspension. | `00:AF15`, `00:AF32`, `00:AF47` |
| Low WRAM | $1F50 | 1 | Signal sampled on active visits and sampled again after each wait. | `00:AF2F`, `00:AF44` |
| Low WRAM | $1F36 | 1 | Only bit seven diverts from the ordinary update pair. | `00:AEC7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:ADF4` | `57 D9` | `00` | `00:D957` | `00:ADF3` | Actor and camera update before retrying. |
| `00:AE0A` | `97 DC 04` | encoded | `04:DC97` | `00:AE09` | Pass the scene selector. |
| `00:AE2C` | `7A B4` | `00` | `00:B47A` | `00:AE2B` | Submit the group in Y. |
| `00:AE2F` | `62 81` | `00` | `00:8162` | `00:AE2E` | Wait after auxiliary completion. |
| `00:AE4B` | `62 81` | `00` | `00:8162` | `00:AE4A` | Tail-enter the scheduler boundary. |
| `00:AE7A` | `1D AF` | `00` | `00:AF1D` | `00:AE79` | Normalize the initial window. |
| `00:AEA6` | `F3 D7 02` | encoded | `02:D7F3` | `00:AEA5` | Integrate the first 16.8 position. |
| `00:AEAE` | `F3 D7 02` | encoded | `02:D7F3` | `00:AEAD` | Integrate the second 16.8 position. |
| `00:AED9` | `57 D9` | `00` | `00:D957` | `00:AED8` | Shared scene pass. |
| `00:AEDC` | `59 DD` | `00` | `00:DD59` | `00:AEDB` | Shared display submission. |
| `00:AF1A` | `7B E9 00` | encoded | `00:E97B` | `00:AF19` | Start the worker in slot $60. |
| `00:AF42` | `62 81` | `00` | `00:8162` | `00:AF41` | Wait on a signal change or worker exit. |
| `00:AEDE` | `F4 AE` | `00` | `00:AEF4` | `00:AEC3` | Open the window. |
| `00:AEE0` | `2A AF` | `00` | `00:AF2A` | `00:AEC3` | Consume the worker signals. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:ADE2

Resume after $ADDF and reduce the requested right limit.

```asm
; Source    M   X   Instruction       Interpretation
00:ADE2   8   8   REP #$20          ; Force word A after every grant. Later loop iterations can already have M16.
00:ADE4  16   8   LDA $1E70
00:ADE7  16   8   SEC               ; Subtract eight modulo 65536 with no incoming borrow.
00:ADE8  16   8   SBC #$0008
00:ADEB  16   8   STA $1E70         ; This is the requested bound. The effective bound is a different word at $1E68.
00:ADEE  16   8   CMP #$0100
00:ADF1  16   8   BEQ $00:ADF8      ; Exact equality only. $0104 minus eight does not exit.
00:ADF3  16   8   JSR $D957         ; The common pass can rewrite the same word, in particular through $E00E.
00:ADF6  16   8   BRA $00:ADDF      ; Suspend before the next subtraction. No companion call to $DD59 on this back edge.
```

### 00:ADF8

On equality, skip the final scan and prepare the axes separately.

```asm
; Source    M   X   Instruction       Interpretation
00:ADF8  16   8   SEP #$30          ; Restore byte widths.
00:ADFA   8   8   INC $1F2B         ; Gate the ordinary player pass and follow update.
00:ADFD   8   8   LDA #$52
00:ADFF   8   8   STA $2107         ; Use direct PPU writes for BG1SC and BG2SC.
00:AE02   8   8   LDA #$5A
00:AE04   8   8   STA $2108
00:AE07   8   8   LDA #$16
00:AE09   8   8   JSL $04DC97       ; Pass selector $16.
00:AE0D   8   8   REP #$20
00:AE0F  16   8   STZ $00B7         ; Clear the vertical scroll words. Leave $B5 and $B9 intact.
00:AE12  16   8   STZ $00BB
00:AE15  16   8   LDA #$00A8
00:AE18  16   8   STA $09DD         ; Player integer X becomes 168.
00:AE1B  16   8   LDA #$00D0
00:AE1E  16   8   STA $0CCD         ; Fixed record X becomes 208.
00:AE21  16   8   STZ $1E5D         ; Zero the two live horizontal coordinates without zeroing the horizontal shadows.
00:AE24  16   8   STZ $1E9D
00:AE27  16   8   SEP #$30
00:AE29   8   8   LDY #$20
00:AE2B   8   8   JSR $B47A         ; Submit auxiliary group $20 before the explicit wait.
00:AE2E   8   8   JSR $8162
```

### 00:AE31

Complete the guarded setup on its first branch.

```asm
; Source    M   X   Instruction       Interpretation
00:AE31   8   8   INC $08D1         ; Advance the first HDMA enable byte.
00:AE34   8   8   REP #$20
00:AE36  16   8   LDA #$00FE
00:AE39  16   8   STA $D6           ; Edges start at 254, 255, 0 and 224.
00:AE3B  16   8   INC A
00:AE3C  16   8   STA $D8
00:AE3E  16   8   LDA #$0000
00:AE41  16   8   STA $DA
00:AE43  16   8   LDA #$00E0
00:AE46  16   8   STA $DC
00:AE48  16   8   SEP #$20
00:AE4A   8   8   JMP $8162         ; Tail-enter a one-count wait. The outer dispatch also yields after this returns.
```

### 00:AE59

The nonzero $D4 branch passes through $AE4D and selects $D3=2, $D4=0.

```asm
; Source    M   X   Instruction       Interpretation
00:AE59   8   8   REP #$20
00:AE5B  16   8   LDA #$07B0
00:AE5E  16   8   STA $09E0         ; Player Y becomes 1968.
00:AE61  16   8   LDA $00B5
00:AE64  16   8   STA $10DD         ; Copy $B5 into the second record only.
00:AE67  16   8   LDA $00B5
00:AE6A  16   8   STA $10DD         ; Repeat the identical word store. There is no paired write to $109D.
00:AE6D  16   8   LDA #$FE80
00:AE70  16   8   STA $10B2         ; First 8.8 velocity is minus one and a half.
00:AE73  16   8   LDA #$FF80
00:AE76  16   8   STA $10F2         ; Second 8.8 velocity is minus one half.
00:AE79  16   8   JSR $AF1D         ; Normalize and stage the four window bounds.
00:AE7C  16   8   SEP #$20
00:AE7E   8   8   LDA #$0A
00:AE80   8   8   STA $2109         ; Set BG3SC directly.
00:AE83   8   8   LDA #$17
00:AE85   8   8   STA $00C1         ; Enable the same main and sub screen masks and set the main window mask directly.
00:AE88   8   8   STA $00C2
00:AE8B   8   8   STA $212E
00:AE8E   8   8   LDA #$33
00:AE90   8   8   STA $00C5
00:AE93   8   8   LDA #$03
00:AE95   8   8   STA $00C8
00:AE98   8   8   LDA #$0F
00:AE9A   8   8   STA $00B4         ; Write the brightness shadow without an extra fade.
00:AE9D   8   8   RTS
```

### 00:AE9E

Subsequent $D3=2 calls integrate first, then dispatch the phase.

```asm
; Source    M   X   Instruction       Interpretation
00:AE9E   8   8   REP #$20
00:AEA0  16   8   PHD
00:AEA1  16   8   PEA $1098
00:AEA4  16   8   PLD
00:AEA5  16   8   JSL $02D7F3       ; Advance the 16.8 X at $109C..9E via signed 8.8 velocity $10B2.
00:AEA9  16   8   PEA $10D8
00:AEAC  16   8   PLD
00:AEAD  16   8   JSL $02D7F3       ; Repeat with $10DC..DE and $10F2.
00:AEB1  16   8   PLD               ; D returns to zero.
00:AEB2  16   8   LDA $109D
00:AEB5  16   8   STA $00B5         ; Publish first integer X, flooring negative halves in the unsigned word representation.
00:AEB8  16   8   LDA $10DD
00:AEBB  16   8   STA $00B9         ; Publish second integer X independently.
00:AEBE  16   8   SEP #$20
00:AEC0   8   8   PHP               ; Save byte widths and status before the selected phase.
00:AEC1   8   8   LDX $D4
00:AEC3   8   8   JSR ($AEDE,X)     ; Index the program-bank words by $D4, an even displacement. No local range guard.
00:AEC6   8   8   PLP               ; Discard the phase flags before testing the global exit byte.
```

### 00:AEC7

Only a negative exit signal advances to the last dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:AEC7   8   8   LDA $1F36
00:AECA   8   8   BPL $00:AED8      ; Zero and positive values continue the actor pass.
00:AECC   8   8   STZ $00B4         ; Clear the brightness shadow.
00:AECF   8   8   LDA #$04
00:AED1   8   8   STA $D3           ; Select $D3=4, reset both remaining cursors and return without the shared pass.
00:AED3   8   8   STZ $D4
00:AED5   8   8   STZ $D5
00:AED7   8   8   RTS
```

### 00:AED8

Nonnegative signal. D zero, M8/X8 and DBR=$06.

```asm
; Source    M   X   Instruction       Interpretation
00:AED8   8   8   JSR $D957         ; Run the common pass and tail-call the companion update.
00:AEDB   8   8   JMP $DD59
```

### 00:AEF4

Phase zero opens the left edge, then registers the worker.

```asm
; Source    M   X   Instruction       Interpretation
00:AEF4   8   8   REP #$20
00:AEF6  16   8   LDA $09E0
00:AEF9  16   8   SEC
00:AEFA  16   8   SBC #$0008
00:AEFD  16   8   STA $0CD0         ; Set $0CD0 to player integer Y minus eight on each invocation.
00:AF00  16   8   LDA $D6
00:AF02  16   8   SEC
00:AF03  16   8   SBC #$0008
00:AF06  16   8   STA $D6           ; Store the reduced left edge before normalization.
00:AF08  16   8   BPL $00:AF1D      ; N clear reaches $AF1D. This is a sign test after a wrapping subtraction, not a carry test.
00:AF0A  16   8   SEP #$20
00:AF0C   8   8   INC $D4           ; The 32nd invocation from 254 crosses to minus two, selecting phase two.
00:AF0E   8   8   INC $D4
00:AF10   8   8   LDA #$40
00:AF12   8   8   STA $1F5E
00:AF15   8   8   STZ $DE           ; Clear the previous worker signal.
00:AF17   8   8   LDA #$92
00:AF19   8   8   JSL $00E97B       ; Post selector $92 before falling into the shared window routine. Negative left is clamped there.
```

### 00:AF2A

Phase two checks task status first.

```asm
; Source    M   X   Instruction       Interpretation
00:AF2A   8   8   LDA $0060
00:AF2D   8   8   BEQ $00:AF38      ; Any nonzero value retains the phase.
00:AF2F   8   8   LDA $1F50
00:AF32   8   8   CMP $DE
00:AF34   8   8   BEQ $00:AF44      ; An unchanged signal skips the extra yield.
00:AF36   8   8   BRA $00:AF3C      ; A changed signal requests one extra wait.
```

### 00:AF38

Task exit and signal changes share publication and suspension.

```asm
; Source    M   X   Instruction       Interpretation
00:AF38   8   8   INC $D4           ; Only the idle task advances the phase.
00:AF3A   8   8   INC $D4
00:AF3C   8   8   LDA #$04
00:AF3E   8   8   TSB $00A3         ; Set bit two in the request byte.
00:AF41   8   8   JSR $8162         ; Wait even when the task just exited.
00:AF44   8   8   LDA $1F50         ; Reread the signal after the wait, allowing changes during suspension.
00:AF47   8   8   STA $DE           ; Replace the previous sample. The unchanged path also executes this store.
00:AF49   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-shared-0084bc.md`
- `docs/parity/native-code/x3/x3-shared-0095dc.md`
- `docs/parity/native-code/x3/x3-shared-00e66f.md`
- `XSharp/Engine/Entities/NativeCameraBoundsController.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`

## Open questions

- Regression. test_x3_final_return.py tests the exact $0108 input, nonmatching and wrapping bounds, the overwritten second scroll coordinate, signed half steps, the worker signal reread and the exit sign. The direct checks stop at selected scheduler or common-call boundaries. A supplied signal represents an explicit intervention.
- With --complete the stage-zero final countdown is seeded at one with route one, $09CB residue matching the last $AD8D visit of test_x3_final_checkpoint, the assumed drained outputs and audio suppression. The real load and actor passes run without call hooks. Grant 44 writes 512 at $E5A7. On 73 the script writes 504 and the first camera dispatch writes 512 back via $E00E. The next 32 decrements reach 256 on 105. The script therefore takes 33 subtraction visits. Grant 109 leaves the first scroll record at zero and the second at 452.
- The only button intervention in the scheduler sample supplies mapped $0A0F bit four to the worker at $E728 and $E975. The job runs on grants 141..258. Thirteen signal changes and retirement each add one internal yield. On grant 261 the next indexed dispatch reaches $AF4A after 138 scroll steps, with $B5=$FF31 and $B9=$017F. This test measures CPU state at entry, without interpreting the worker contents or implying physical video timing.
- XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel has checkpoints 0, 1 and 2 in checkpoints/checkpoints.json. The explicit ROM checkpoint four used here cannot be selected from that list alone. NativeCameraBoundsController separates effective and requested bounds, but this review did not find a matching checkpoint-specific driver in that controller. Verify any alternate campaign loader before treating this as a runtime mismatch. The X2 stage-five checkpoint-seven route in test_x2_scripted_actions is separate.
