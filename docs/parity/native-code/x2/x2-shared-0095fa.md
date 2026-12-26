# X2 — Three palette pulses and the two distinct WRAM snapshots

Entry `$00:95FA` at file offset `$0015FA` in the unheadered image. The two calls at $00:93FC and $9424 use M8/X8, D=0, DBR=$06, binary arithmetic. The helper copies $0300..03FF and $0480..04FF into temporary storage once. In each of three iterations it requests eight counts, adds full white with saturation to both live ranges, requests two counts and restores the temporary copy. All six pulses across both calls therefore reach the second range even if the main task has $1F72 set. The final DEC sets Z and clears N before RTS. Each copy widens A and indexes, saves DBR, uses two forward MVN operations and restores DBR and byte widths.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0059 | 1 | Pulse count three down to zero. | `00:95FC`, `00:962B` |
| Low WRAM | $0000 | 2 | White delta $7FFF for both ranges. | `00:960C`, `00:9615`, `00:961E` |
| Low WRAM | $00A1 | 1 | Restore path sets one after both copies. | `00:953D` |
| WRAM | $7F:A600 | 384 | Temporary colors, retained across all three pulses within a call. | `00:94ED`, `00:94F9`, `00:950C`, `00:9518` |
| WRAM | $7F:A400 | 384 | Task-entry colors read by the final independent ramp. | `00:9529`, `00:9535` |
| Low WRAM | $0300 | 256 | First live color span. | `00:94ED`, `00:950C`, `00:9529`, `00:9615` |
| Low WRAM | $0480 | 128 | Second live color span. | `00:94F9`, `00:9518`, `00:9535`, `00:961E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9600` | `E1 94` | `00` | `00:94E1` | `00:95FF` | Save the current live colors, including any ramp changes. |
| `00:9605` | `6B 81` | `00` | `00:816B` | `00:9604` | Eight counts before each pulse. |
| `00:9616` | `45 95` | `00` | `00:9545` | `00:9615` | Raise all 128 words to white. |
| `00:961F` | `45 95` | `00` | `00:9545` | `00:961E` | Raise the separate 64-word range to white. |
| `00:9626` | `6B 81` | `00` | `00:816B` | `00:9625` | Hold for two counts. |
| `00:9629` | `00 95` | `00` | `00:9500` | `00:9628` | Reapply the temporary snapshot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:94E1

Temporary copy made at the start of a pulse group.

```asm
; Source    M   X   Instruction       Interpretation
00:94E1   8   8   REP #$30
00:94E3  16  16   PHB               ; Save DBR before the paired moves.
00:94E4  16  16   LDX #$0300
00:94E7  16  16   LDY #$A600
00:94EA  16  16   LDA #$00FF
00:94ED  16  16   MVN $00,$7F       ; 256 bytes from $00:0300 to $7F:A600.
00:94F0  16  16   LDX #$0480
00:94F3  16  16   LDY #$A700
00:94F6  16  16   LDA #$007F
00:94F9  16  16   MVN $00,$7F       ; 128 bytes from $00:0480 to $7F:A700.
00:94FC  16  16   PLB               ; Restore the bank. No $A1 publication here.
00:94FD  16  16   SEP #$30
00:94FF   8   8   RTS               ; B:A=$FFFF, X=0 and Y=$80 after narrowing.
```

### 00:9500

Restore after each white pulse.

```asm
; Source    M   X   Instruction       Interpretation
00:9500   8   8   REP #$30
00:9502  16  16   PHB               ; Preserve the caller bank.
00:9503  16  16   LDX #$A600
00:9506  16  16   LDY #$0300
00:9509  16  16   LDA #$00FF
00:950C  16  16   MVN $7F,$00       ; Restore the first range from $7F:A600.
00:950F  16  16   LDX #$A700
00:9512  16  16   LDY #$0480
00:9515  16  16   LDA #$007F
00:9518  16  16   MVN $7F,$00       ; Restore the second range from $7F:A700.
00:951B  16  16   BRA $00:9538      ; Join the common publication tail in word widths.
```

### 00:951D

Restore the task-entry colors instead of the temporary copy.

```asm
; Source    M   X   Instruction       Interpretation
00:951D   8   8   REP #$30
00:951F  16  16   PHB               ; Preserve DBR for the same exit.
00:9520  16  16   LDX #$A400
00:9523  16  16   LDY #$0300
00:9526  16  16   LDA #$00FF
00:9529  16  16   MVN $7F,$00       ; Restore from $7F:A400.
00:952C  16  16   LDX #$A500
00:952F  16  16   LDY #$0480
00:9532  16  16   LDA #$007F
00:9535  16  16   MVN $7F,$00       ; Restore from $7F:A500.
```

### 00:9538

Common restore exit.

```asm
; Source    M   X   Instruction       Interpretation
00:9538  16  16   PLB               ; Restore DBR and narrow both A and the indexes.
00:9539  16  16   SEP #$30
00:953B   8   8   LDA #$01
00:953D   8   8   STA $00A1         ; Set the palette update byte. A.low=1, N=Z=0.
00:9540   8   8   RTS               ; Return with X=$80, Y=0 and B=$FF.
```

### 00:95FA

Snapshot once, then issue three 8+2 groups.

```asm
; Source    M   X   Instruction       Interpretation
00:95FA   8   8   LDA #$03
00:95FC   8   8   STA $0059         ; Use the same counter byte as the outer ramps.
00:95FF   8   8   JSR $94E1         ; Save the current live colors, including any ramp changes.
00:9602   8   8   LDA #$08
00:9604   8   8   JSR $816B         ; Eight counts before each pulse.
00:9607   8   8   REP #$10
00:9609   8  16   LDX #$7FFF
00:960C   8  16   STX $0000         ; All three channel deltas are 31.
00:960F   8  16   LDX #$0000
00:9612   8  16   LDY #$0100
00:9615   8  16   JSR $9545         ; Raise all 128 words to white.
00:9618   8  16   LDX #$0180
00:961B   8  16   LDY #$0200
00:961E   8  16   JSR $9545         ; Raise the separate 64-word range to white.
00:9621   8  16   SEP #$10
00:9623   8   8   LDA #$02
00:9625   8   8   JSR $816B         ; Hold for two counts.
00:9628   8   8   JSR $9500         ; Reapply the temporary snapshot.
00:962B   8   8   DEC $0059         ; Decrement after restoration. Return immediately on zero.
00:962E   8   8   BNE $00:9602
00:9630   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-0081bd.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/bosses/review/flame-stag/Contact.md`
- `XSharp.Tests/X2FlameStagContactTests.cs`
- `XSharp.Bosses.X2/FlameStag.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `tools/parity/test_x2_bank00_defeat.py`

## Open questions

- The isolated regression uses synthetic values across all 512 bytes. Every one of the 576 transformed words is visited by native code. It checks all resulting words, the unchanged gap and the complete original on exit. A separate snapshot test checks both guards and the record order with D=$09D8.
- Boss.OnThink toggles the engine-wide fading level in its non-X1 flash branch. The CPU stores here explicitly omit $0400..047F. Measure CGRAM and layer selection to determine whether the omitted colors are visible when using a global fade. This branch contains three 8+2 groups per call, distinct from the four-tick pulse period in the managed branch.
- The two temporary restores and the final persistent restore share their $A1 publication tail. Live NMI scheduling, overwrites by other actors and any earlier cancellation of the task are unmeasured.
