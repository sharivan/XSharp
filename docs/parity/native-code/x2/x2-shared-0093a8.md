# X2 — Boss defeat palette task, six flashes and the alternate status-four exit

Entry `$00:93A8` at file offset `$0013A8` in the unheadered image. Two callers register $93A8 in slot $20. The ordinary defeat code at $2A:C016 waits for status five and later the sign bit. The $2A:D8B2 sequence waits for four. With D=0, DBR=$06, M8/X8 and decimal clear, task entry writes zero to $0058 and saves two palette ranges. For $1F72=0, the subsequent status writes are 1 at 62 counts, 2 at 154, 3 at 246, 4 at 368, 5 at 488 and $FF at 520. Time zero is the first execution of $93A8 and counts are the accumulated wait requests on a continuously resumed task. The two calls to $95FA add three white pulses each. With a stable nonzero $1F72, status three and then four are written at 246 without a yield between them. This route returns to the scheduler without ever posting five or $FF.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0058 | 1 | Observable status for the two distinct defeat consumers. | `00:93A8`, `00:93F9`, `00:9421`, `00:945D`, `00:948C`, `00:949C`, `00:94DB` |
| Low WRAM | $0059 | 1 | Ramp count, reused by the triple-flash helper. | `00:93CB`, `00:93F4`, `00:9401`, `00:941C`, `00:9429`, `00:9458`, `00:946C`, `00:9487` |
| Low WRAM | $005A | 2 | Final packed additive delta from $7FFF through zero in steps of $0421. | `00:94A4`, `00:94B1`, `00:94CB`, `00:94D2` |
| Low WRAM | $1F72 | 1 | Nonzero suppresses selected secondary passes and gates retirement at status four. | `00:93E4`, `00:9442`, `00:9460`, `00:948F` |
| Low WRAM | $0000 | 2 | Delta passed to both word walkers. Positive and negative changes select different callees. | `00:93D8`, `00:940E`, `00:9436`, `00:944A`, `00:9479`, `00:94B4` |
| Low WRAM | $0300 | 256 | First 128 words. Raise blue, green, then red before the final restoration. | `00:93B7`, `00:93E1`, `00:9417`, `00:943F`, `00:94BD` |
| Low WRAM | $0480 | 128 | Second 64 words. Blue rise, combined darkening, combined rise and final restoration for the normal route. | `00:93C3`, `00:93EF`, `00:9453`, `00:9482`, `00:94C6` |
| WRAM | $7F:A400 | 384 | Persistent snapshots, packed consecutively without the live-buffer gap. | `00:93B7`, `00:93C3`, `00:94AC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:93D1` | `6B 81` | `00` | `00:816B` | `00:93D0` | Request two counts before the change. |
| `00:93E2` | `45 95` | `00` | `00:9545` | `00:93E1` | Saturating addition on the first 128 words. |
| `00:93F0` | `45 95` | `00` | `00:9545` | `00:93EF` | Apply the same blue step to 64 words at $0480. |
| `00:93FD` | `FA 95` | `00` | `00:95FA` | `00:93FC` | Three pulses starting after counts 70, 80 and 90. The helper returns at 92. |
| `00:9407` | `6B 81` | `00` | `00:816B` | `00:9406` | Two counts before each green change. |
| `00:9418` | `45 95` | `00` | `00:9545` | `00:9417` | Only the first range receives green. |
| `00:9425` | `FA 95` | `00` | `00:95FA` | `00:9424` | Three pulses beginning at 162, 172 and 182. Return at 184. |
| `00:942F` | `6B 81` | `00` | `00:816B` | `00:942E` | Two counts before each red change. |
| `00:9440` | `45 95` | `00` | `00:9545` | `00:943F` | Add red in the first range. |
| `00:9454` | `A3 95` | `00` | `00:95A3` | `00:9453` | Subtract in the second range, clamping at zero. |
| `00:9468` | `6B 81` | `00` | `00:816B` | `00:9467` | Hold 60 counts before the repeated two-count waits. |
| `00:9472` | `6B 81` | `00` | `00:816B` | `00:9471` | First change at 308. |
| `00:9483` | `45 95` | `00` | `00:9545` | `00:9482` | Add to the second range only. |
| `00:9495` | `57 81` | `00` | `00:8157` | `00:9494` | Retire through the slot service, preserving status four. |
| `00:949A` | `6B 81` | `00` | `00:816B` | `00:9499` | Wait another 120 counts. |
| `00:94AA` | `5F 81` | `00` | `00:815F` | `00:94A9` | One count before each restoration. |
| `00:94AD` | `1D 95` | `00` | `00:951D` | `00:94AC` | Rebuild both ranges from the original snapshots on every pass. |
| `00:94BE` | `45 95` | `00` | `00:9545` | `00:94BD` | Brighten the original first range. |
| `00:94C7` | `45 95` | `00` | `00:9545` | `00:94C6` | Brighten the original second range. |
| `00:94DF` | `57 81` | `00` | `00:8157` | `00:94DE` | Clear the current task state and resume dispatch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:93A8

Slot $20 initialization and persistent snapshots.

```asm
; Source    M   X   Instruction       Interpretation
00:93A8   8   8   STZ $0058         ; Clear status when the task executes. Registration alone leaves the old byte intact.
00:93AB   8   8   REP #$30          ; Widen both A and indexes.
00:93AD  16  16   PHB               ; Both MVN operations update DBR, so preserve it.
00:93AE  16  16   LDX #$0300
00:93B1  16  16   LDY #$A400
00:93B4  16  16   LDA #$00FF
00:93B7  16  16   MVN $00,$7F       ; Copy 256 bytes from $00:0300 to $7F:A400.
00:93BA  16  16   LDX #$0480
00:93BD  16  16   LDY #$A500
00:93C0  16  16   LDA #$007F
00:93C3  16  16   MVN $00,$7F       ; Copy 128 bytes from $00:0480 to $7F:A500, skipping $0400..047F.
00:93C6  16  16   PLB               ; Restore the caller bank.
00:93C7  16  16   SEP #$30
00:93C9   8   8   LDA #$1F
00:93CB   8   8   STA $0059         ; Use a byte counter of 31 for each component ramp.
```

### 00:93CE

First ramp and first three flashes.

```asm
; Source    M   X   Instruction       Interpretation
00:93CE   8   8   LDA #$02
00:93D0   8   8   JSR $816B         ; Request two counts before the change.
00:93D3   8   8   REP #$10          ; Widen indexes for byte offsets in the palette.
00:93D5   8  16   LDX #$0400
00:93D8   8  16   STX $0000         ; Delta $0400 raises blue by one.
00:93DB   8  16   LDX #$0000
00:93DE   8  16   LDY #$0100
00:93E1   8  16   JSR $9545         ; Saturating addition on the first 128 words.
00:93E4   8  16   LDA $1F72
00:93E7   8  16   BNE $00:93F2      ; Any nonzero control skips the second range on this iteration.
00:93E9   8  16   LDX #$0180
00:93EC   8  16   LDY #$0200
00:93EF   8  16   JSR $9545         ; Apply the same blue step to 64 words at $0480.
00:93F2   8  16   SEP #$10
00:93F4   8   8   DEC $0059         ; Decrement only after both range decisions.
00:93F7   8   8   BNE $00:93CE
00:93F9   8   8   INC $0058         ; Status one at 62.
00:93FC   8   8   JSR $95FA         ; Three pulses starting after counts 70, 80 and 90. The helper returns at 92.
00:93FF   8   8   LDA #$1F
00:9401   8   8   STA $0059         ; Reload the counter after the helper consumes it.
```

### 00:9404

Second ramp and second three flashes.

```asm
; Source    M   X   Instruction       Interpretation
00:9404   8   8   LDA #$02
00:9406   8   8   JSR $816B         ; Two counts before each green change.
00:9409   8   8   REP #$10
00:940B   8  16   LDX #$0020
00:940E   8  16   STX $0000         ; Delta $0020.
00:9411   8  16   LDX #$0000
00:9414   8  16   LDY #$0100
00:9417   8  16   JSR $9545         ; Only the first range receives green.
00:941A   8  16   SEP #$10
00:941C   8   8   DEC $0059         ; Count the 31 changes.
00:941F   8   8   BNE $00:9404
00:9421   8   8   INC $0058         ; Status two at 154.
00:9424   8   8   JSR $95FA         ; Three pulses beginning at 162, 172 and 182. Return at 184.
00:9427   8   8   LDA #$1F
00:9429   8   8   STA $0059         ; Reload 31.
```

### 00:942C

Third ramp and early branch.

```asm
; Source    M   X   Instruction       Interpretation
00:942C   8   8   LDA #$02
00:942E   8   8   JSR $816B         ; Two counts before each red change.
00:9431   8   8   REP #$10
00:9433   8  16   LDX #$0001
00:9436   8  16   STX $0000         ; Delta one.
00:9439   8  16   LDX #$0000
00:943C   8  16   LDY #$0100
00:943F   8  16   JSR $9545         ; Add red in the first range.
00:9442   8  16   LDA $1F72
00:9445   8  16   BNE $00:9456      ; Read the control again on each iteration.
00:9447   8  16   LDX #$0421
00:944A   8  16   STX $0000         ; Select one level in all three components.
00:944D   8  16   LDX #$0180
00:9450   8  16   LDY #$0200
00:9453   8  16   JSR $95A3         ; Subtract in the second range, clamping at zero.
00:9456   8  16   SEP #$10
00:9458   8   8   DEC $0059         ; Decrement the shared counter.
00:945B   8   8   BNE $00:942C
00:945D   8   8   INC $0058         ; Status three at 246.
00:9460   8   8   LDA $1F72
00:9463   8   8   BNE $00:948C      ; A nonzero control goes directly to the status-four increment.
```

### 00:9465

Fourth ramp, or completion for a nonzero control.

```asm
; Source    M   X   Instruction       Interpretation
00:9465   8   8   LDA #$3C
00:9467   8   8   JSR $816B         ; Hold 60 counts before the repeated two-count waits.
00:946A   8   8   LDA #$1F
00:946C   8   8   STA $0059         ; Thirty-one iterations.
00:946F   8   8   LDA #$02
00:9471   8   8   JSR $816B         ; First change at 308.
00:9474   8   8   REP #$10
00:9476   8  16   LDX #$0421
00:9479   8  16   STX $0000         ; All components receive one level.
00:947C   8  16   LDX #$0180
00:947F   8  16   LDY #$0200
00:9482   8  16   JSR $9545         ; Add to the second range only.
00:9485   8  16   SEP #$10
00:9487   8   8   DEC $0059         ; Last update at 368.
00:948A   8   8   BNE $00:946F
00:948C   8   8   INC $0058         ; Status four at 368 or directly after three at 246.
00:948F   8   8   LDA $1F72
00:9492   8   8   BEQ $00:9497      ; Check the current byte again. Only zero proceeds to the long hold.
00:9494   8   8   JMP $8157         ; Retire through the slot service, preserving status four.
```

### 00:9497

Long hold and restoration from the persistent snapshots.

```asm
; Source    M   X   Instruction       Interpretation
00:9497   8   8   LDA #$78
00:9499   8   8   JSR $816B         ; Wait another 120 counts.
00:949C   8   8   INC $0058         ; Status five at 488.
00:949F   8   8   REP #$20
00:94A1  16   8   LDA #$7FFF
00:94A4  16   8   STA $005A         ; Start all three additive components at 31.
00:94A7  16   8   SEP #$20
00:94A9   8   8   JSR $815F         ; One count before each restoration.
00:94AC   8   8   JSR $951D         ; Rebuild both ranges from the original snapshots on every pass.
00:94AF   8   8   REP #$10
00:94B1   8  16   LDX $005A
00:94B4   8  16   STX $0000         ; Supply the same delta to both calls.
00:94B7   8  16   LDX #$0000
00:94BA   8  16   LDY #$0100
00:94BD   8  16   JSR $9545         ; Brighten the original first range.
00:94C0   8  16   LDX #$0180
00:94C3   8  16   LDY #$0200
00:94C6   8  16   JSR $9545         ; Brighten the original second range.
00:94C9   8  16   REP #$20
00:94CB  16  16   LDA $005A
00:94CE  16  16   SEC
00:94CF  16  16   SBC #$0421        ; Subtract one in each five-bit channel after the writes.
00:94D2  16  16   STA $005A
00:94D5  16  16   SEP #$30
00:94D7   8   8   BPL $00:94A9      ; Test the 16-bit subtraction sign through SEP. Zero is still processed. The final decrement leaves $FBDF.
00:94D9   8   8   LDA #$FF
00:94DB   8   8   STA $0058         ; Publish $FF on the same visit as the zero-delta restoration.
00:94DE   8   8   JMP $8157         ; Clear the current task state and resume dispatch.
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

- The existing Flame Stag contact review and source test derive the normal 488 and 520 totals. The CPU regression runs the real wait-control flow, outer copies, counters and both registrations. The wait hooks accumulate requested counts. Each long palette walk is represented by a separate native walk on its first word. The full flash helper and component arithmetic have separate tests. For initially black words at $0300 and $0480, time 70 yields $7FFF and $7FFF, time 150 yields $7FA0 and $7C00, and time 520 restores both to zero.
- Boss.OnThink in the default non-X1 branch requests its three white pulses beginning at counter values 150, 154 and 158. This ROM task requests six beginning at 70, 80, 90, 162, 172 and 182. Its final 32 restoration steps use counts 489..520. The host background fade descends at 390..421. The timing patterns differ even allowing a constant origin shift. Compare the slot order, palette lookup and final composite before inferring displayed frames from these CPU and source observations.
- FlameStag maps counters 489 and 521 to statuses five and $FF. The one-count offset is consistent with the ordinary slot-zero polling order in the contact review. Earlier status values and the alternate exit cannot be recovered from those two thresholds. The alternate control is read repeatedly. A synthetic change during the 60-count wait still allows the fourth walk but terminates at 368. Confirm which live callers can change $1F72 then.
- The snapshots omit the 128 bytes at $0400..047F throughout. Nonzero $1F72 suppresses several walks on $0480 but both flash helpers still touch that range. No assumption is made that every modified slot is displayed. Palette transfers and task interruptions need independent traces.
