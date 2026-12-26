# X3 — Title selector, reader admission and last active visit

The countdown tail at $00:89F3 (file $0009F3) continues the wide selector read in x3-shared-008641. The three counter positions select identical source offsets and move sizes in X3. The later phase table at $00:8C1F dispatches on D+$3B. Phase four conditionally admits the long reader. State four reaches the scene exit test only after the normal work and drawing calls. Phase six can then retire the scene. The title entry and phase calls use D zero, DBR $06 and M8/X8 outside the explicitly widened intervals. Binary arithmetic is assumed. The loader consumes the PHB at $00:89EC and tail jumps with Y=4+2*stage modulo 256. The phase routines clobber A and flags. Calls and tail exits also own X and Y.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7E | $FFC7 | 1 | Rotating selector. Corrected after use, without a prior bounds check. | `00:8A0B`, `00:8A16` |
| Bank $7F | $8406 | 1024 | Complete copy. The first word seeds the scene. Stage and checkpoint follow the clock byte. | `00:8A05`, `00:8A2E`, `00:8C5B` |
| D zero | $3B | 1 | Phase offset 0, 2, 4 or 6. | `00:8C1A`, `00:8D99` |
| Low WRAM | $1F32 | 2 | Sign-controlled count and bitwise mask. | `00:8D42`, `00:8D47`, `00:8D4C`, `00:8D52` |
| Low WRAM | $1F24 | 1 | Nonzero omits the reader while still permitting other updates. | `00:8D5A` |
| Low WRAM | $1F37 | 1 | Positive diverts to the menu. Negative enters a special update. | `00:8D63`, `00:8DB7`, `00:8DC4`, `00:8DCF` |
| Low WRAM | $0A0E | 6 | Three input words. Scene phase change touches only the low halves. | `00:8D9B`, `00:8D9E`, `00:8DA1` |
| Bank $7F | $8400 | 1 | Four requests the exit phase, then the shared exit on a later visit. | `00:8D7F`, `00:8DED` |
| Low WRAM | $1F36 | 1 | Sign bit selects an early exit if the input player is still active. | `00:8D87` |
| Low WRAM | $09FF | 1 | Current player health. | `00:8D92` |
| Low WRAM | $1F1C | 1 | Separate completion byte in phase six. | `00:8DF5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:89F9` | `FB 87 06` | encoded | `06:87FB` | `00:89F8` | Source offset table. |
| `00:89FE` | `01 88 06` | encoded | `06:8801` | `00:89FD` | Transfer lengths minus one. |
| `06:87FB` | `00 A0` | `0C` | `0C:A000` | `00:89F8` | Selector 0 in the MVN source bank. |
| `06:87FD` | `00 A0` | `0C` | `0C:A000` | `00:89F8` | Selector 1 in the MVN source bank. |
| `06:87FF` | `00 A0` | `0C` | `0C:A000` | `00:89F8` | Selector 2 in the MVN source bank. |
| `00:8A3E` | `7A B4` | `00` | `00:B47A` | `00:8A3D` | Immediate staging entry. |
| `00:8C1D` | `1F 8C` | `00` | `00:8C1F` | `00:8C1C` | Phase table. |
| `00:8C1F` | `27 8C` | `00` | `00:8C27` | `00:8C1C` | Phase 0. |
| `00:8C21` | `BC 8C` | `00` | `00:8CBC` | `00:8C1C` | Phase 2. |
| `00:8C23` | `3D 8D` | `00` | `00:8D3D` | `00:8C1C` | Phase 4. |
| `00:8C25` | `E1 8D` | `00` | `00:8DE1` | `00:8C1C` | Phase 6. |
| `00:8D60` | `B2 88 05` | encoded | `05:88B2` | `00:8D5F` | Reader with long return. |
| `00:8D69` | `35 BE 04` | encoded | `04:BE35` | `00:8D68` | Ordinary player path. |
| `00:8D6D` | `57 D9` | `00` | `00:D957` | `00:8D6C` | Slot scan. |
| `00:8D70` | `3A DE` | `00` | `00:DE3A` | `00:8D6F` | Event scan. |
| `00:8D7D` | `59 DD` | `00` | `00:DD59` | `00:8D7C` | Render wrapper. |
| `00:8D8D` | `FA 8D` | `00` | `00:8DFA` | `00:8D8C` | Shared exit. |
| `00:8DDC` | `25 86` | `00` | `00:8625` | `00:8DDB` | Special transition. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:89F3

After PHB and REP, A holds $7E:FFC7..FFC8. Index before any modulo correction.

```asm
; Source    M   X   Instruction       Interpretation
00:89F3  16  16   AND #$00FF        ; Keep the title counter only.
00:89F6  16  16   ASL A             ; Convert the selector to a word offset.
00:89F7  16  16   TAX               ; Use X16.
00:89F8  16  16   LDA $0687FB,X     ; All three entries are $A000.
00:89FC  16  16   PHA               ; Save the source offset as a word.
00:89FD  16  16   LDA $068801,X     ; Read the parallel size-minus-one entry. All three are $03FF.
00:8A01  16  16   PLX               ; Recover the source in X.
00:8A02  16  16   LDY #$8406        ; Skip the six-byte interpreter prefix at the start of the WRAM buffer.
00:8A05  16  16   MVN $0C,$7F       ; Transfer exactly 1,024 bytes from $0C:A000 to $7F:8406. A ends $FFFF and DBR becomes $7F.
00:8A08  16  16   PLB               ; Restore the caller DBR from the PHB at $89EC.
00:8A09  16  16   SEP #$30          ; Back to byte widths. Index high bytes clear.
00:8A0B   8   8   LDA $7EFFC7       ; Reload the old counter.
00:8A0F   8   8   INC A             ; Advance modulo 256.
00:8A10   8   8   CMP #$03          ; Compare the incremented byte with three.
00:8A12   8   8   BCC $00:8A16      ; Keep one or two.
00:8A14   8   8   LDA #$00          ; Wrap three to zero.
00:8A16   8   8   STA $7EFFC7       ; Commit the next selection.
00:8A1A   8   8   BRA $00:8A2E      ; Skip a separate WRAM self-copy.
```

### 00:8A2E

Choose the initial background before entering the attract scene.

```asm
; Source    M   X   Instruction       Interpretation
00:8A2E   8   8   LDA $7F840B       ; Read stage from header +5.
00:8A32   8   8   STA $1FAE         ; Publish it to the low WRAM stage selector.
00:8A35   8   8   LDA $1FAE         ; Reload that byte.
00:8A38   8   8   ASL A             ; Scale to a word position.
00:8A39   8   8   CLC               ; Discard the high-bit carry from ASL.
00:8A3A   8   8   ADC #$04          ; Skip two initial words.
00:8A3C   8   8   TAY               ; Y is an even byte displacement.
00:8A3D   8   8   JMP $B47A         ; Tail to the immediate staging routine in the same bank.
```

### 00:8C1A

The initial entry at $00:8BE1 has already set D+$3A on this path.

```asm
; Source    M   X   Instruction       Interpretation
00:8C1A   8   8   LDX $3B           ; Use a byte offset into the phase table.
00:8C1C   8   8   JMP ($8C1F,X)     ; Jump without a new return address.
```

### 00:8C5B

Continue the word load at $00:8C57 after a worker resumes.

```asm
; Source    M   X   Instruction       Interpretation
00:8C5B  16   8   STA $09D6         ; Set the random word from header +0 before playback.
00:8C5E  16   8   SEP #$20          ; Only A needs narrowing here.
00:8C60   8   8   LDY #$2A          ; Select initial staging list $2A.
00:8C62   8   8   JSR $B47A         ; Complete the request before the next explicit suspension.
```

### 00:8D3D

Phase four. An alternate continuation at $8D42 skips the marker write.

```asm
; Source    M   X   Instruction       Interpretation
00:8D3D   8   8   LDA #$01          ; Select the active mode.
00:8D3F   8   8   STA $1E18         ; Set the phase marker.
00:8D42   8   8   LDA $1F32         ; Read the cadence byte.
00:8D45   8   8   BPL $00:8D5A      ; A nonnegative byte bypasses both increment and mask.
00:8D47   8   8   INC $1F32         ; Increment only the negative counter.
00:8D4A   8   8   LDA #$80          ; Keep the sign flag in the stored byte.
00:8D4C   8   8   TSB $1F32         ; On wrap force bit 7 back on.
00:8D4F   8   8   LDA $1F32         ; Read the updated value.
00:8D52   8   8   AND $1F33         ; Compare by bitwise intersection with the mask.
00:8D55   8   8   BEQ $00:8D5A      ; Disjoint bits allow work on this visit.
00:8D57   8   8   JMP $8DA4         ; Any shared bit jumps straight to RTS, skipping input as well.
```

### 00:8D5A

On the ordinary path all four update calls precede the render wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:8D5A   8   8   LDA $1F24         ; Read the input gate.
00:8D5D   8   8   BNE $00:8D63      ; Nonzero suppresses only the input reader here.
00:8D5F   8   8   JSL $0588B2       ; The long reader returns through RTL and restores DBR.
00:8D63   8   8   LDA $1F37         ; Inspect the alternate work byte after input.
00:8D66   8   8   BNE $00:8DB7      ; Either nonzero sign goes through the separate branch at $8DB7.
00:8D68   8   8   JSL $04BE35       ; Call the player and action path.
00:8D6C   8   8   JSR $D957         ; Scan scheduled objects.
00:8D6F   8   8   JSR $DE3A         ; Scan moving camera bands after the objects.
00:8D72   8   8   JSR $A2FA         ; Run the remaining near update.
00:8D75   8   8   BRA $00:8D7C      ; The ordinary route reaches $8D7C directly.
```

### 00:8D77

An independent conditional entry can omit the render call.

```asm
; Source    M   X   Instruction       Interpretation
00:8D77   8   8   LDA $1E18         ; Read the phase marker.
00:8D7A   8   8   BNE $00:8D7F      ; Nonzero takes the short route.
00:8D7C   8   8   JSR $DD59         ; Draw through the common near wrapper.
00:8D7F   8   8   LDA $7F8400       ; The input state is sampled after the work.
00:8D83   8   8   CMP #$04          ; Test for stopped playback.
00:8D85   8   8   BEQ $00:8D97      ; Stopped takes priority over the sign exit.
00:8D87   8   8   LDA $1F36         ; Read the scene exit marker.
00:8D8A   8   8   BPL $00:8D8F      ; Only a nonnegative value reaches the life check.
00:8D8C   8   8   JMP $8DFA         ; Tail to the shared exit at $8DFA.
```

### 00:8D8F

A zero HP byte can request phase six before the end of the input data.

```asm
; Source    M   X   Instruction       Interpretation
00:8D8F   8   8   STZ $1F71         ; Clear the pending special marker only after the sign test.
00:8D92   8   8   LDA $09FF         ; Read the player HP byte.
00:8D95   8   8   BNE $00:8DA5      ; Nonzero takes a backward return via $8DA5.
00:8D97   8   8   LDA #$06          ; Choose the exit phase.
00:8D99   8   8   STA $3B           ; Replace the scene phase.
00:8D9B   8   8   STZ $0A0E         ; Clear only current low.
00:8D9E   8   8   STZ $0A10         ; Clear only previous low.
00:8DA1   8   8   STZ $0A12         ; Clear only rising low. The reader clears all six on its own terminal path.
00:8DA4   8   8   RTS               ; Return without a further countdown.
```

### 00:8DA5

HP still nonzero.

```asm
; Source    M   X   Instruction       Interpretation
00:8DA5   8   8   BRA $00:8DA4      ; Return via the same RTS.
```

### 00:8DB7

The alternate branch can enter the menu after input was already accepted.

```asm
; Source    M   X   Instruction       Interpretation
00:8DB7   8   8   LDA $1F37         ; Reload the alternate work byte.
00:8DBA   8   8   BPL $00:8DDE      ; A positive value tails to the existing menu entry at $8DDE.
00:8DBC   8   8   LDA #$01          ; Prepare value one.
00:8DBE   8   8   STA $1F71         ; Publish the special marker.
00:8DC1   8   8   JSR $A38F         ; Run the first helper.
00:8DC4   8   8   BIT $1F37         ; Reload V from bit 6 in memory.
00:8DC7   8   8   BVC $00:8DCC      ; Skip the second helper if bit 6 is clear.
00:8DC9   8   8   JSR $A4FD         ; Run the optional helper.
00:8DCC   8   8   JSR $DD59         ; Submit the render call.
00:8DCF   8   8   STZ $1F37         ; Clear the alternate byte.
00:8DD2   8   8   LDA $D6           ; Read direct scratch.
00:8DD4   8   8   STA $09D1         ; Store the new low state byte.
00:8DD7   8   8   LDX #$01          ; Set X to one.
00:8DD9   8   8   LDY #$02          ; Set Y to two.
00:8DDB   8   8   JMP $8625         ; Tail into the transition helper.
```

### 00:8DE1

Phase six. There is no additional input call on this path.

```asm
; Source    M   X   Instruction       Interpretation
00:8DE1   8   8   INC $09CC         ; Increment the low clock byte.
00:8DE4   8   8   JSR $D957         ; Run objects.
00:8DE7   8   8   JSR $DE3A         ; Scan camera bands.
00:8DEA   8   8   JSR $DD59         ; Call the same renderer.
00:8DED   8   8   LDA $7F8400       ; Read the interpreter state.
00:8DF1   8   8   CMP #$04          ; Test four.
00:8DF3   8   8   BEQ $00:8DFA      ; Use the common exit if stopped.
00:8DF5   8   8   LDA $1F1C         ; Otherwise read the completion signal.
00:8DF8   8   8   BEQ $00:8DA4      ; Zero waits via the shared RTS. Nonzero falls through to $8DFA.
```

## Sources

- `tools/parity/native_notes/x3-service-0588b2.json`
- `docs/parity/native-code/x3/x3-shared-008641.md`
- `docs/parity/native-code/x3/x3-shared-0085c5.md`
- `docs/parity/native-code/x3/x3-shared-0086f5.md`
- `docs/parity/native-code/x3/x3-shared-0084ca.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-event-dispatch.md`
- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x2/x2-shared-008fdb.md`
- `docs/parity/native-code/x1/x1-shared-80e3df.md`
- `tools/parity/test_native_attract_inputs.py`
- `docs/parity/native-attract-inputs/x3.md`
- `XSharp/Engine/Demos/DemoController.cs`

## Open questions

- Exercise counter wrap, disabled input, stopped playback against a negative exit flag, and the high halves of all input words on HP zero. Hooks isolate the player, object, camera, extra work and rendering calls.
- X1 ignores its selector and performs a wrapped final read. The X2 and X3 selectors alias within each image. This comparison includes no SRAM path or attract recording feature.
- The alternate entry at $8D77 and the bypassed $8A1C self-copy need callers. The current XSharp movie API is external to this scheduler. A captured title trace should log admitted calls, stalls and scene switches before comparing elapsed frames.
