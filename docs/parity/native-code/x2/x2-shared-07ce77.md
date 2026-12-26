# X2 — Bubble Crab 112-line horizontal wave and final discarded read

Entry `$07:CE77` at file offset `$03CE77` in the unheadered image. After testing the active shield and wave flags, $07:CBB7 calls the horizontal producer with D on the barrier, DBR=$06, A and indexes byte-sized and binary arithmetic enabled. A word BIT at +$39 tests +$3A bit six. The resulting buffer starts at $7F:D200 or $7F:D2E0. It receives 16 seven-line bands of signed byte deltas added to the base scroll. A seventeenth word load also executes, but the counter underflows before any corresponding store. RTS leaves A and indexes at 16 bits. The next call at $07:CBBA consumes those widths.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Barrier at D | +$3A | 1 | Bit six alternates the sample buffer. | `07:CB82`, `07:CB86`, `07:CE7C` |
| Barrier at D | +$3D | 1 | Wave phase advanced before the first sample. | `07:CBAF`, `07:CBB5`, `07:CBC2`, `07:CE8A` |
| Barrier at D | +$38 | 2 | Countdown from sixteen to $FFFF. | `07:CE99`, `07:CEBC` |
| Low WRAM | $1E9D | 2 | Base horizontal scroll for padding and all deltas. | `07:CE83`, `07:CEB5` |
| Low WRAM | $0000 | 2 | Sign-extended current coefficient including the discarded read. | `07:CEA4`, `07:CEB2`, `07:CEB9` |
| Low WRAM | $0002 | 2 | Phase times sixteen plus current band. | `07:CE93`, `07:CE9B`, `07:CECC` |
| Long WRAM | $7F:CD92 | 1 | Nonzero admits collision and the wave gate. | `07:CB88` |
| Long WRAM | $7F:CD93 | 1 | Nonzero requests horizontal distortion. | `07:CBA4` |
| Long WRAM | $7F:D200 + buffer offset | 224 | 112 words in sixteen seven-line bands. | `07:CEC3` |
| Long WRAM | $7F:D2E0 + buffer offset | 2 | Unshifted padding value. | `07:CE86` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:CB8F` | `52 D7 08` | encoded | `08:D752` | `07:CB8E` | Test player contact. |
| `07:CB93` | `9A D7 08` | encoded | `08:D79A` | `07:CB92` | Test weapon contact. The probes supply explicit return flags. |
| `07:CBB8` | `77 CE` | `07` | `07:CE77` | `07:CBB7` | Fill horizontal offsets and return in word mode. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C6F7` | `0346F7` | `07:CE9E` | 257 | 1 | 2 | 258 | All contiguous word starts reached by 16 phases, including the discarded final start. The physical read footprint is 258 bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:CB82

Existing active checks and wave update.

```asm
; Source    M   X   Instruction       Interpretation
07:CB82   8   8   LDA $3A
07:CB84   8   8   EOR #$40          ; Toggle bit six before the status test.
07:CB86   8   8   STA $3A
07:CB88   8   8   LDA $7FCD92
07:CB8C   8   8   BEQ $07:CBC9      ; Inactive exits without resetting the phase here.
07:CB8E   8   8   JSL $08D752       ; Test player contact.
07:CB92   8   8   JSL $08D79A       ; Test weapon contact. The probes supply explicit return flags.
07:CB96   8   8   BEQ $07:CBA4
07:CB98   8   8   LDA $27
07:CB9A   8   8   AND #$7F
07:CB9C   8   8   BNE $07:CBA4      ; A nonzero low HP count preserves the previous state.
07:CB9E   8   8   LDA #$0C
07:CBA0   8   8   STA $02           ; Switch to burst on depletion.
07:CBA2   8   8   STZ $03
07:CBA4   8   8   LDA $7FCD93
07:CBA8   8   8   BEQ $07:CBBF      ; No wave clears the channel and phase.
07:CBAA   8   8   LDA #$01
07:CBAC   8   8   STA $08E6         ; Enable channel four.
07:CBAF   8   8   INC $3D
07:CBB1   8   8   LDA $3D
07:CBB3   8   8   AND #$0F          ; Wrap the incremented phase modulo sixteen.
07:CBB5   8   8   STA $3D
07:CBB7   8   8   JSR $CE77         ; Fill horizontal offsets and return in word mode.
```

### 07:CBBF

Admitted shield with no wave.

```asm
; Source    M   X   Instruction       Interpretation
07:CBBF   8   8   STZ $08E6         ; Disable channel four.
07:CBC2   8   8   STZ $3D           ; Clear the horizontal phase.
```

### 07:CBC9

Inactive early exit.

```asm
; Source    M   X   Instruction       Interpretation
07:CBC9   8   8   RTS               ; Return without selecting a shield mode.
```

### 07:CE77

Signed wave producer.

```asm
; Source    M   X   Instruction       Interpretation
07:CE77   8   8   REP #$30          ; Widen A and both indexes.
07:CE79  16  16   LDX #$0000
07:CE7C  16  16   BIT $39           ; Word BIT reads V from +$3A bit six.
07:CE7E  16  16   BVC $07:CE83
07:CE80  16  16   LDX #$00E0        ; Second buffer uses a 224-byte displacement.
07:CE83  16  16   LDA $1E9D
07:CE86  16  16   STA $7FD2E0,X     ; Store unmodified scroll after the active sample region.
07:CE8A  16  16   LDA $3D
07:CE8C  16  16   AND #$00FF        ; Keep only the phase byte.
07:CE8F  16  16   ASL A
07:CE90  16  16   ASL A
07:CE91  16  16   ASL A
07:CE92  16  16   ASL A
07:CE93  16  16   STA $0002         ; Absolute scratch holds phase times sixteen.
07:CE96  16  16   LDA #$0010
07:CE99  16  16   STA $38           ; Use +$38 and +$39 as one word counter.
07:CE9B  16  16   LDY $0002
07:CE9E  16  16   LDA $C6F7,Y       ; Read a word even on the last discarded iteration.
07:CEA1  16  16   AND #$00FF        ; Keep its low byte.
07:CEA4  16  16   STA $0000
07:CEA7  16  16   AND #$0080
07:CEAA  16  16   BEQ $07:CEB5
07:CEAC  16  16   LDA $0000
07:CEAF  16  16   ORA #$FF00        ; Sign-extend a negative byte into the word scratch.
07:CEB2  16  16   STA $0000
07:CEB5  16  16   LDA $1E9D
07:CEB8  16  16   CLC
07:CEB9  16  16   ADC $0000         ; Add the signed delta to base scroll with wrap.
07:CEBC  16  16   DEC $38
07:CEBE  16  16   BMI $07:CED1      ; Only the seventeenth decrement becomes negative.
07:CEC0  16  16   LDY #$0007
07:CEC3  16  16   STA $7FD200,X     ; Write one of seven consecutive copies.
07:CEC7  16  16   INX
07:CEC8  16  16   INX
07:CEC9  16  16   DEY
07:CECA  16  16   BNE $07:CEC3      ; Y counts lines within the band.
07:CECC  16  16   INC $0002         ; Advance the coefficient index by one byte.
07:CECF  16  16   BRA $07:CE9B
```

### 07:CED1

Word-mode return.

```asm
; Source    M   X   Instruction       Interpretation
07:CED1  16  16   RTS               ; A retains the unused sum. N is set and X points at the padding word.
```

## Sources

- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `docs/parity/native-code/x2/x2-service-07cff4.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/bosses/review/bubble-crab/Timing.md`
- `XSharp.Bosses.X2/Controllers/BubbleCrabBarrierAnimation.cs`
- `XSharp.Bosses.X2/BubbleCrabBarrier.cs`
- `XSharp.Tests/X2BubbleCrabAnimationTests.cs`
- `tools/parity/test_x2_bank07_scene_bosses.py`

## Open questions

- BubbleCrabBarrierAnimation.SourceX gives the actor-relative sample for each seven-line band. The host resets phase when inactive. Here a zero $7F:CD92 bypasses the wave gate after flipping the buffer bit. Only an admitted shield with $7F:CD93 zero reaches the local channel disable and phase reset. Verify the separate removal path before treating an inactive call as a visible stale transfer.
- Check all 16 phases on both buffers with a wrapping base. Assert 17 word loads, 112 emitted data words and one base word. Phase 15 ends with a word load at $06:C7F7 beyond the nominal 256-byte matrix. The discarded low byte still affects A and scratch. No seventeenth band is written.
- The second buffer starts at the first buffer’s padding word. The CPU sets up a new pointer list for the selected buffer. The probe checks both consecutive calls and the gated interrupt copy. Actual transfer latency, collision results and visible scanline timing remain unmeasured.
