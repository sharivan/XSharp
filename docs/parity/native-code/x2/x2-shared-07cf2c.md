# X2 — Bubble Crab channel-four indirect runs and zero padding

Entry `$07:CF2C` at file offset `$03CF2C` in the unheadered image. The call at $07:CBBA follows $07:CE77 with A and indexes still wide. The immediate at entry is a word. D selects the barrier, DBR=$06 and binary arithmetic is required. The routine writes indirect HDMA records at $0982 using the owner pointer at +$33. For relative owner Y=r, top padding uses max(0,r-56). The wave run is always $F0, requesting a transfer on each of 112 lines. Bottom padding is emitted when 168-r is nonnegative. Each padding call caps the input at 224, splits at 127 and writes the remainder even when zero. SEP restores byte widths before return.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Barrier at D | +$33 | 2 | Body address read twice. | `07:CF3C`, `07:CF64` |
| Body at Y | +$08 | 2 | Owner integer Y used for both padding lengths. | `07:CF3E`, `07:CF66` |
| Low WRAM | $0000 | 2 | Selected buffer offset, zero or $00E0. | `07:CF36`, `07:CF5B`, `07:CFD9`, `07:CFEA` |
| Low WRAM | $0002 | 2 | Bottom of the wave in world coordinates. | `07:CF6D`, `07:CF77` |
| Low WRAM | $1E60 | 2 | Camera Y. | `07:CF46`, `07:CF70` |
| Low WRAM | $0982 | 1 | First horizontal count. Later counts follow at stride three. | `07:CF54`, `07:CFD2`, `07:CFE3` |
| Low WRAM | $0983 | 2 | First indirect offset at stride three. Bank $7F comes from the template. | `07:CF5E`, `07:CFDC`, `07:CFED` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:CBBB` | `2C CF` | `07` | `07:CF2C` | `07:CBBA` | Use the returned widths from the horizontal fill. |
| `07:CF4F` | `BD CF` | `07` | `07:CFBD` | `07:CF4E` | Always emit top padding, even at zero. |
| `07:CF7E` | `BD CF` | `07` | `07:CFBD` | `07:CF7D` | Emit bottom padding, including a possible zero. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C6B1` | `0346B1` | `07:CB68` | 7 | 1 | 1 | 7 | Channel-four setup with indirect mode two, horizontal scroll port, $00:0932 and bank $7F. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:CB50

Previously reviewed transfer template installation.

```asm
; Source    M   X   Instruction       Interpretation
07:CB50  16   8   REP #$10          ; A already wide. Widen indexes before both copies.
07:CB52  16  16   PHB
07:CB53  16  16   LDX #$C6AA
07:CB56  16  16   LDY #$08DF
07:CB59  16  16   LDA #$0006
07:CB5C  16  16   MVN $06,$00       ; Install channel five vertical setup.
07:CB5F  16  16   LDX #$C6B1
07:CB62  16  16   LDY #$08E6
07:CB65  16  16   LDA #$0006
07:CB68  16  16   MVN $06,$00       ; Install channel four horizontal setup.
07:CB6B  16  16   PLB               ; Restore DBR and narrow both register classes.
07:CB6C  16  16   SEP #$30
```

### 07:CBBA

Call with word registers.

```asm
; Source    M   X   Instruction       Interpretation
07:CBBA  16  16   JSR $CF2C         ; Use the returned widths from the horizontal fill.
```

### 07:CBBD

Caller resumes in byte modes.

```asm
; Source    M   X   Instruction       Interpretation
07:CBBD   8   8   BRA $07:CBC4      ; Skip the wave-off reset.
```

### 07:CF2C

Build the centered horizontal runs.

```asm
; Source    M   X   Instruction       Interpretation
07:CF2C  16  16   LDA #$0000        ; Word immediate zero for the first buffer.
07:CF2F  16  16   BIT $39           ; Test +$3A bit six through a word.
07:CF31  16  16   BVC $07:CF36
07:CF33  16  16   LDA #$00E0
07:CF36  16  16   STA $0000         ; Preserve the selected displacement at absolute zero.
07:CF39  16  16   LDX #$0030        ; Start at $0952 plus $30.
07:CF3C  16  16   LDY $33
07:CF3E  16  16   LDA $0008,Y       ; Read owner world Y through the linked slot.
07:CF41  16  16   SEC
07:CF42  16  16   SBC #$0038
07:CF45  16  16   SEC
07:CF46  16  16   SBC $1E60         ; Subtract camera Y after subtracting 56.
07:CF49  16  16   BPL $07:CF4E
07:CF4B  16  16   LDA #$0000        ; Negative top count becomes zero.
07:CF4E  16  16   JSR $CFBD         ; Always emit top padding, even at zero.
07:CF51  16  16   LDA #$00F0
07:CF54  16  16   STA $0952,X       ; Write the $F0 indirect run for 112 transfers.
07:CF57  16  16   LDA #$D200
07:CF5A  16  16   CLC
07:CF5B  16  16   ADC $0000
07:CF5E  16  16   STA $0953,X       ; Offset points to the selected sample array in bank $7F.
07:CF61  16  16   INX
07:CF62  16  16   INX
07:CF63  16  16   INX
07:CF64  16  16   LDY $33
07:CF66  16  16   LDA $0008,Y       ; Read owner Y again.
07:CF69  16  16   CLC
07:CF6A  16  16   ADC #$0038
07:CF6D  16  16   STA $0002         ; Save owner Y plus 56.
07:CF70  16  16   LDA $1E60
07:CF73  16  16   CLC
07:CF74  16  16   ADC #$00E0
07:CF77  16  16   SEC               ; Subtract from camera Y plus 224.
07:CF78  16  16   SBC $0002
07:CF7B  16  16   BMI $07:CF80      ; Only a negative result skips the lower records.
07:CF7D  16  16   JSR $CFBD         ; Emit bottom padding, including a possible zero.
07:CF80  16  16   STZ $0952,X       ; Write a zero terminator word.
07:CF83  16  16   SEP #$30          ; Return to byte registers.
07:CF85   8   8   RTS
```

### 07:CFBD

Padding routine with an unconditional last record.

```asm
; Source    M   X   Instruction       Interpretation
07:CFBD  16  16   CMP #$007F        ; Compare against 127, treating equality as a split.
07:CFC0  16  16   BCC $07:CFE3
07:CFC2  16  16   CMP #$00E0
07:CFC5  16  16   BCC $07:CFCA
07:CFC7  16  16   LDA #$00E0        ; Cap at 224.
07:CFCA  16  16   SEC
07:CFCB  16  16   SBC #$007F        ; Save the remainder after 127.
07:CFCE  16  16   TAY
07:CFCF  16  16   LDA #$007F
07:CFD2  16  16   STA $0952,X       ; Write the first count.
07:CFD5  16  16   LDA #$D2E0
07:CFD8  16  16   CLC
07:CFD9  16  16   ADC $0000
07:CFDC  16  16   STA $0953,X       ; Overwrite its high byte with the low pointer byte.
07:CFDF  16  16   INX
07:CFE0  16  16   INX
07:CFE1  16  16   INX
07:CFE2  16  16   TYA               ; Recover the remainder.
07:CFE3  16  16   STA $0952,X       ; Write the last count, which can be zero.
07:CFE6  16  16   LDA #$D2E0
07:CFE9  16  16   CLC
07:CFEA  16  16   ADC $0000
07:CFED  16  16   STA $0953,X       ; Reference the unmodified scroll word for this buffer.
07:CFF0  16  16   INX
07:CFF1  16  16   INX
07:CFF2  16  16   INX
07:CFF3  16  16   RTS               ; X now indexes the next free record.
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

- BubbleCrabBarrierAnimation.SourceX samples a centered 112-line interval. The hardware list can contain a zero count before the wave, including r at or below 56 and r exactly 183. A zero descriptor stops HDMA. At r=168 a zero bottom run follows the wave. These are CPU boundary cases. Confirm which relative positions occur with the shield enabled.
- Exercise padding counts 126, 127, 128, 223, 224 and larger. Probe both buffer choices, negative relative Y and the zero thresholds. Verify the real $7E:2303 copy from $0982 to $0932 and channel-four mode $42, port $0F, bank $7F. The vertical template and formation logic are separate in x2-service-07cff4.
- The previous caller listing starts the fixed-length JSR in byte modes. Here the executed return from $07:CE77 and the immediate decode at $07:CF2C establish both widths as sixteen at the call. The following BRA runs in byte modes again. The tests establish CPU output only.
