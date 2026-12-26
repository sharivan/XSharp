# X2 — Ordinary READY updates, release and the isolated seed write

Entry `$00:98B7` at file offset `$0018B7` in the unheadered image. The $9785 dispatch selects $984F for phase two. A zero substate writes the current RNG word to $70:0006, prepares the final effect slot at $1CF8 and schedules a separate rising ramp. A nonzero substate enters $98B7 with D=0, DBR=$06, M8/X8 and binary arithmetic. It dispatches the effects and both cameras under saved D and P. Then it prepares the display before testing slot activity. Its first 23 bytes match the playback continuation at $8F56. Ordinary completion writes phase four and clears the substate at $D2..D3. The playback version writes $3B..3C. Both increment $1F39, with no second delay after release.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D | $D2 | 2 | Ordinary stage phase and substate. The playback service has separate offsets. | `00:984F`, `00:98CE`, `00:98D0` |
| Low WRAM | $09D6 | 2 | Active RNG seed sampled on initial entry only. | `00:985C` |
| Bus | $70:0006 | 2 | Observed long store request. Persistence and physical mapping unknown. | `00:985F` |
| Low WRAM | $1CF8 | 1 | Final effect slot, checked after dispatch and packing. | `00:98B9`, `00:98C7`, `00:98CA` |
| Low WRAM | $1F39 | 1 | Post-READY counter or flag. The opcode increments with wrap. | `00:98D2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:98BA` | `08 D0` | `00` | `00:D008` | `00:98B9` | Effect pool dispatch can change D. |
| `00:98BD` | `DC DD` | `00` | `00:DDDC` | `00:98BC` | Run the first camera. |
| `00:98C0` | `DC DE` | `00` | `00:DEDC` | `00:98BF` | Run the second camera. |
| `00:98C5` | `5A D2` | `00` | `00:D25A` | `00:98C4` | Prepare display data and submit to the copied Cx4 wrapper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:984F

Existing substate check, included to pin the repeated path.

```asm
; Source    M   X   Instruction       Interpretation
00:984F   8   8   LDX $D3           ; Read $D3 in system D.
00:9851   8   8   BNE $00:98B7      ; Nonzero skips the initial display, seed write, effect setup and ramp registration.
```

### 00:985A

Existing one-time request, isolated for the bus assertion.

```asm
; Source    M   X   Instruction       Interpretation
00:985A   8   8   REP #$20          ; Word A and byte indexes.
00:985C  16   8   LDA $09D6         ; Load active seed.
00:985F  16   8   STA $700006       ; Request a long-address word store. The header alone does not establish a backing memory.
00:9863  16   8   SEP #$20          ; Restore M8 before display preparation.
```

### 00:98B7

Repeated phase-two update.

```asm
; Source    M   X   Instruction       Interpretation
00:98B7   8   8   PHP               ; Save incoming status and system D.
00:98B8   8   8   PHD
00:98B9   8   8   JSR $D008         ; Effect pool dispatch can change D.
00:98BC   8   8   JSR $DDDC         ; Run the first camera.
00:98BF   8   8   JSR $DEDC         ; Run the second camera.
00:98C2   8   8   PLD               ; Restore D and P before the display call.
00:98C3   8   8   PLP
```

### 00:98C4

Observe slot release after the display call.

```asm
; Source    M   X   Instruction       Interpretation
00:98C4   8   8   JSR $D25A         ; Prepare display data and submit to the copied Cx4 wrapper.
00:98C7   8   8   LDA $1CF8         ; Read the active byte after the pool pass.
00:98CA   8   8   BNE $00:98D5      ; If active, return A.low equal to the byte and Z clear.
00:98CC   8   8   LDA #$04
00:98CE   8   8   STA $D2           ; Select the normal update at $98D6.
00:98D0   8   8   STZ $D3           ; Clear the substate.
00:98D2   8   8   INC $1F39         ; Increment on the release visit. N and Z reflect this result, while A.low remains four.
00:98D5   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`
- `docs/parity/native-code/x2/x2-shared-008641.md`
- `docs/parity/native-code/x2/x2-shared-008e68.md`
- `docs/parity/native-code/x2/x2-shared-008ef9.md`
- `docs/parity/native-code/x2/x2-pool-f653-0a.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-cartridge/README.md`
- `XSharp/Engine/Demos/X2StageOpening.cs`
- `XSharp/Engine/Demos/StageReadySequence.cs`
- `XSharp.Tests/X2StageOpeningTests.cs`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `tools/parity/test_x2_bank00_checkpoint.py`

## Open questions

- Regression starts from the ordinary phase with stage one, empty WRAM except the stated inputs, relocated Cx4 code, ready status and an empty device count. The new effect is allocated before its first visit. Visit one loads $2F:C7D1 with two ticks and a 32-visit wait. The submission byte is nonzero on visits 34..163. Visit 163 loads terminal $2F:C81C with duration eight. Visit 164 clears the slot and advances the phase on that same visit.
- StageReadySequence.Allocated is 164. The 130 visits with the submission byte set and the terminal duration match the ordinary X2StageOpeningTests progression relative to activation. X2StageOpening also handles a preceding stage-one transfer. Task admission, external requests and interruption are separate. An empty slot on the first repeated visit also advances immediately, including wrapping $1F39 from $FF to zero.
- The X2 USA header declares SRAM size zero. The probe intercepts only the word write to $70:0006, verifying the source PC, value and width. No memory is assigned to the target and no persistence, readback or cartridge decoding is inferred.
