# X3 — Dialogue task, banked reader, thirteen control handlers and transfer timing

$00:E66F (headerless file offset $00666F). The visible-signal writer $00:E90F belongs to a larger cooperative task. $00:E97B installs $00:E624 at slot $60. The worker enters with D zero and uses M8/X8 except for explicit word operations. The reader at $00:E921 (file $006921) always leaves DBR=$06 after reading a byte in bank $39. Thirteen reviewed command words cover low nibbles zero through twelve. High-bit-clear values draw, while bits seven and six together set attributes. The existing capsule extraction confirms thirteen message pointers. Other callers can select different messages and modes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page zero | +$60 | 1 | Task status. Cleared explicitly on command 2. | `00:E99C`, `00:E9A2`, `00:E7B4` |
| Direct page zero | +$68 | 2 | Bank-$39 stream base, rebased at each newline. | `00:E64B`, `00:E781`, `00:E783`, `00:E925` |
| Direct page zero | +$6A | 2 | Base tilemap position. The installer leaves this word unchanged. | `00:E68A`, `00:E77C`, `00:E8EA`, `00:E8EF`, `00:E8FD` |
| Direct page zero | +$6C | 2 | Column in words. Cleared at setup, newline and cursor selection. | `00:E64D`, `00:E69B`, `00:E77E`, `00:E7CF`, `00:E806`, `00:E8FF` |
| Direct page zero | +$6E | 1 | Current tile attribute byte. | `00:E680`, `00:E762`, `00:E76A`, `00:E819` |
| Direct page zero | +$6F | 1 | Character delay, one at startup. Zero bypasses the wait routine. | `00:E64F`, `00:E665`, `00:E6F4`, `00:E718`, `00:E8E2` |
| Direct page zero | +$A5 | 1 | Byte-sized transfer cursor. Typical increments 6, 12 and 68. | `00:E6A8`, `00:E6E5`, `00:E82B`, `00:E8A5`, `00:E962` |
| Queue $0600 + X | +$00 | 4 | Marker byte, little-endian destination word and byte length. | `00:E685`, `00:E698`, `00:E6A1`, `00:E7E4`, `00:E87C`, `00:E888` |
| Queue $0600 + X | +$04 | 2 | First payload word. A row clear continues for 32 words. | `00:E67B`, `00:E680`, `00:E814`, `00:E819`, `00:E896`, `00:E959` |
| Low WRAM | $1F38 | 1 | Resource admission threshold, separate from the transfer cursor. | `00:E965`, `00:E968` |
| Low WRAM | $1F46 | 1 | Bit seven suppresses resource request. Bits 0..6 select a word. | `00:E981`, `00:E629`, `00:E63E`, `00:E643` |
| Low WRAM | $1F47 | 1 | Initial and normal batch size. | `00:E98C`, `00:E669`, `00:E725`, `00:E8D6` |
| Low WRAM | $1F48 | 1 | Scroll step, normally two pixels. | `00:E991`, `00:E848`, `00:E84B` |
| Low WRAM | $1F49 | 1 | Optional trailing mark and variable command. Cleared by the ordinary installer. | `00:E984`, `00:E6AA`, `00:E702` |
| Low WRAM | $1F4A | 1 | Live batch counter with a signed high-bit bypass. | `00:E66C`, `00:E6E7`, `00:E6EC`, `00:E731`, `00:E8D9` |
| Low WRAM | $1F4B | 1 | Slow scroll flag. | `00:E987`, `00:E83B`, `00:E846` |
| Low WRAM | $1F4C | 2 | Last rendered BG3 Y. Compare only the upper thirteen bits. | `00:E65A`, `00:E857`, `00:E85A`, `00:E868` |
| Low WRAM | $1F4E | 1 | Remaining scroll row count. | `00:E836`, `00:E8AA` |
| Low WRAM | $1F50 | 1 | Visibility signal observed by the parent. | `00:E65F`, `00:E7B7`, `00:E906`, `00:E912` |
| Low WRAM | $1F51 | 1 | Mouth signal incremented while waiting and left at one on finish. | `00:E662`, `00:E78C`, `00:E7AB`, `00:E7BC`, `00:E830`, `00:E8AF`, `00:E8BD`, `00:E8D3` |
| Low WRAM | $1F5E | 1 | Priority source bit six. Cleared at termination. | `00:E764`, `00:E7BF` |
| Low WRAM | $1F75 | 2 | Word gating the initial BG3 reset. The NMI path instead reads the first byte only. | `00:E651`, `00:E654`, `00:E656`, `00:E658`, `00:E65A` |
| Low WRAM | $1FB3 | 1 | Suppresses ordinary command emission and the extra scroll-tail wait. | `00:E6FC`, `00:E8B2` |
| Low WRAM | $0A0E | 2 | Any high-nibble bit in either byte admits advance. Only the second byte bit four admits a batch of eight. | `00:E728`, `00:E72B`, `00:E972`, `00:E975`, `00:E978` |
| Direct page zero | +$BF | 2 | BG3 Y. Drives scroll clears and explicit cursor placement. | `00:E658`, `00:E84E`, `00:E850`, `00:E8F3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:E9A0` | `24 E6` | `00` | `00:E624` | `00:E99F` | Bank-zero task PC. |
| `00:E742` | `6F E7` | `00` | `00:E76F` | `00:E73F` | Newline. |
| `00:E744` | `8C E7` | `00` | `00:E78C` | `00:E73F` | Page pause. |
| `00:E746` | `B4 E7` | `00` | `00:E7B4` | `00:E73F` | Finish. |
| `00:E748` | `C5 E7` | `00` | `00:E7C5` | `00:E73F` | Column offset. |
| `00:E74A` | `D6 E7` | `00` | `00:E7D6` | `00:E73F` | First upper mark. |
| `00:E74C` | `DC E7` | `00` | `00:E7DC` | `00:E73F` | Second upper mark. |
| `00:E74E` | `30 E8` | `00` | `00:E830` | `00:E73F` | Scroll rows. |
| `00:E750` | `BD E8` | `00` | `00:E8BD` | `00:E73F` | Optional delay. |
| `00:E752` | `DF E8` | `00` | `00:E8DF` | `00:E73F` | Speed. |
| `00:E754` | `E7 E8` | `00` | `00:E8E7` | `00:E73F` | Set cursor. |
| `00:E756` | `06 E9` | `00` | `00:E906` | `00:E73F` | Increment visibility. |
| `00:E758` | `0F E9` | `00` | `00:E90F` | `00:E73F` | Set visibility. |
| `00:E75A` | `1B E9` | `00` | `00:E91B` | `00:E73F` | Literal glyph. |
| `39:C1D2` | `F4 CB` | `39` | `39:CBF4` | `00:E647` | Capsule selector $0B. |
| `39:C1D4` | `D0 CC` | `39` | `39:CCD0` | `00:E647` | Capsule selector $0C. |
| `39:C1D6` | `F8 CD` | `39` | `39:CDF8` | `00:E647` | Capsule selector $0D. |
| `39:C1D8` | `E5 CE` | `39` | `39:CEE5` | `00:E647` | Capsule selector $0E. |
| `39:C1E4` | `02 D9` | `39` | `39:D902` | `00:E647` | Capsule selector $14. |
| `39:C23C` | `69 D0` | `39` | `39:D069` | `00:E647` | Capsule selector $40. |
| `39:C23E` | `2E D1` | `39` | `39:D12E` | `00:E647` | Capsule selector $41. |
| `39:C240` | `0B D2` | `39` | `39:D20B` | `00:E647` | Capsule selector $42. |
| `39:C242` | `38 D3` | `39` | `39:D338` | `00:E647` | Capsule selector $43. |
| `39:C244` | `79 D7` | `39` | `39:D779` | `00:E647` | Capsule selector $44. |
| `39:C246` | `1E D8` | `39` | `39:D81E` | `00:E647` | Capsule selector $45. |
| `39:C248` | `99 D8` | `39` | `39:D899` | `00:E647` | Capsule selector $46. |
| `39:C24A` | `46 D9` | `39` | `39:D946` | `00:E647` | Capsule selector $47. |
| `00:E9A3` | `A3 81` | `00` | `00:81A3` | `00:E9A2` | Install. |
| `00:E627` | `65 E9` | `00` | `00:E965` | `00:E626` | Admission. |
| `00:E631` | `3B 87` | `00` | `00:873B` | `00:E630` | Font. |
| `00:E634` | `62 81` | `00` | `00:8162` | `00:E633` | Startup wait. |
| `00:E670` | `21 E9` | `00` | `00:E921` | `00:E66F` | Opcode fetch. |
| `00:E677` | `37 E7` | `00` | `00:E737` | `00:E676` | Control. |
| `00:E708` | `35 BE 04` | encoded | `04:BE35` | `00:E707` | Advance random state. |
| `00:E715` | `79 85` | `00` | `00:8579` | `00:E714` | Queue command. |
| `00:E71B` | `72 E9` | `00` | `00:E972` | `00:E71A` | Advance buttons. |
| `00:E723` | `6E 81` | `00` | `00:816E` | `00:E722` | Wait for glyph. |
| `00:E793` | `72 E9` | `00` | `00:E972` | `00:E792` | Page input. |
| `00:E79F` | `30 E9` | `00` | `00:E930` | `00:E79E` | Show marker. |
| `00:E7A4` | `2A E9` | `00` | `00:E92A` | `00:E7A3` | Hide marker. |
| `00:E7AF` | `2A E9` | `00` | `00:E92A` | `00:E7AE` | Erase marker. |
| `00:E7C3` | `5A 81` | `00` | `00:815A` | `00:E7C2` | Retire task. |
| `00:E7C9` | `21 E9` | `00` | `00:E921` | `00:E7C8` | Column byte. |
| `00:E81D` | `21 E9` | `00` | `00:E921` | `00:E81C` | Lower glyph. |
| `00:E834` | `21 E9` | `00` | `00:E921` | `00:E833` | Row count. |
| `00:E862` | `62 81` | `00` | `00:8162` | `00:E861` | Scroll poll. |
| `00:E8A8` | `62 81` | `00` | `00:8162` | `00:E8A7` | Row wait. |
| `00:E8B8` | `62 81` | `00` | `00:8162` | `00:E8B7` | Optional tail. |
| `00:E8C4` | `72 E9` | `00` | `00:E972` | `00:E8C3` | Delay input. |
| `00:E8D1` | `6E 81` | `00` | `00:816E` | `00:E8D0` | Counted wait. |
| `00:E8E0` | `21 E9` | `00` | `00:E921` | `00:E8DF` | Speed byte. |
| `00:E8E8` | `21 E9` | `00` | `00:E921` | `00:E8E7` | Cursor low. |
| `00:E8ED` | `21 E9` | `00` | `00:E921` | `00:E8EC` | Cursor high. |
| `00:E910` | `21 E9` | `00` | `00:E921` | `00:E90F` | Visibility. |
| `00:E919` | `6F E6` | `00` | `00:E66F` | `00:E918` | Loop. |
| `00:E91C` | `21 E9` | `00` | `00:E921` | `00:E91B` | Literal. |
| `00:E91F` | `79 E6` | `00` | `00:E679` | `00:E91E` | Bypass opcode dispatch. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `39:C1D2` | `1CC1D2` | `00:E647` | 4 | 2 | 2 | 8 | Operand `39:C1BC`, first byte index 22. Only the reviewed capsule IDs starting at $0B. |
| `39:C1E4` | `1CC1E4` | `00:E647` | 1 | 2 | 2 | 2 | Operand `39:C1BC`, first byte index 40. Only the reviewed capsule IDs starting at $14. |
| `39:C23C` | `1CC23C` | `00:E647` | 8 | 2 | 2 | 16 | Operand `39:C1BC`, first byte index 128. Only the reviewed capsule IDs starting at $40. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:E981

Existing dialogue registration.

```asm
; Source    M   X   Instruction       Interpretation
00:E981   8   8   STA $1F46         ; Save the byte request including the optional skip flag.
00:E984   8   8   STZ $1F49         ; Disable the trailing mark and randomized command mode.
00:E987   8   8   STZ $1F4B         ; Clear slow-scroll mode.
00:E98A   8   8   LDA #$01
00:E98C   8   8   STA $1F47         ; One glyph per default batch.
00:E98F   8   8   LDA #$02
00:E991   8   8   STA $1F48         ; Default BG3 scroll step is two.
00:E994   8   8   REP #$20
00:E996  16   8   LDA #$0000
00:E999  16   8   TCD
00:E99A  16   8   LDX #$30
00:E99C  16   8   STX $0060
00:E99F  16   8   LDA #$E624        ; Set bank-zero task PC. X=$30 selects $30+$30.
00:E9A2  16   8   JSR $81A3
00:E9A5  16   8   PLD
00:E9A6  16   8   PLP
```

### 00:E624

Admit resources and initialize the stream.

```asm
; Source    M   X   Instruction       Interpretation
00:E624   8   8   SEP #$30          ; D zero and normal DBR=$06. Force both widths to eight.
00:E626   8   8   JSR $E965         ; Wait until queue index is less than $40.
00:E629   8   8   LDA $1F46
00:E62C   8   8   BMI $00:E633      ; Bit seven set skips the font request, retaining the startup wait.
00:E62E   8   8   LDY #$0E
00:E630   8   8   JSR $873B         ; Resource $0E through the ordinary graphics request path.
00:E633   8   8   JSR $8162         ; One cooperative wait precedes all stream state initialization.
00:E636   8   8   LDA #$04
00:E638   8   8   TSB $C1           ; Enable BG3 in TM.
00:E63A   8   8   LDA #$0A
00:E63C   8   8   STA $CE           ; Stage the BG3 screen setting.
00:E63E   8   8   LDA $1F46
00:E641   8   8   AND #$7F
00:E643   8   8   ASL A             ; Double only the seven-bit selector.
00:E644   8   8   TAX
00:E645   8   8   REP #$20
00:E647  16   8   LDA $39C1BC,X     ; Load the near stream address from a long indexed directory in bank $39. The thirteen reviewed capsule IDs are a sparse subset.
00:E64B  16   8   STA $68
00:E64D  16   8   STZ $6C           ; Column starts at zero. The cursor base at $6A is left for a command.
00:E64F  16   8   STZ $6E           ; Clear attributes and delay together.
00:E651  16   8   LDA $1F75         ; Word test includes $1F76. Either nonzero byte preserves all three scroll words.
00:E654  16   8   BNE $00:E65D
00:E656  16   8   STZ $BD           ; Reset BG3 X, Y and the last rendered Y when both gate bytes are zero.
00:E658  16   8   STZ $BF
00:E65A  16   8   STZ $1F4C
00:E65D  16   8   SEP #$20
00:E65F   8   8   STZ $1F50         ; Reset visibility and mouth signals.
00:E662   8   8   STZ $1F51
00:E665   8   8   INC $6F           ; Default character delay one.
00:E667   8   8   LDY #$00          ; Y is the byte displacement from $68.
00:E669   8   8   LDA $1F47
00:E66C   8   8   STA $1F4A         ; Initial batch size, before any post-character Start override.
```

### 00:E965

Resource backpressure.

```asm
; Source    M   X   Instruction       Interpretation
00:E965   8   8   LDA $1F38
00:E968   8   8   CMP #$40          ; Unsigned threshold. Wait on $40 as well as larger values.
00:E96A   8   8   BCC $00:E971
00:E96C   8   8   JSR $8162
00:E96F   8   8   BRA $00:E965      ; Read the live queue again after every wait.
```

### 00:E971

Ready.

```asm
; Source    M   X   Instruction       Interpretation
00:E971   8   8   RTS               ; C clear. Y unmodified on the immediate path.
```

### 00:E921

Near byte reader, including its bank postcondition.

```asm
; Source    M   X   Instruction       Interpretation
00:E921   8   8   PEA $0639         ; Push $06 then $39.
00:E924   8   8   PLB               ; Set DBR=$39. The incoming DBR was never pushed.
00:E925   8   8   LDA ($68),Y       ; Read from the word at D+$68 plus byte Y.
00:E927   8   8   INY               ; Y wraps modulo 256 and does not automatically advance the base.
00:E928   8   8   PLB               ; Install DBR=$06 and clear N/Z regardless of the byte read.
00:E929   8   8   RTS               ; M8/X8, A low=byte, B, X, D, C and V preserved. Stack balanced.
```

### 00:E66F

Dispatch one byte.

```asm
; Source    M   X   Instruction       Interpretation
00:E66F   8   8   JSR $E921         ; Fetch at $39:($68)+Y.
00:E672   8   8   BIT #$80          ; The reader leaves Z clear. This immediate BIT sets Z from the returned data itself.
00:E674   8   8   BEQ $00:E679
00:E676   8   8   JMP $E737         ; Bit seven set enters command or attribute processing.
```

### 00:E679

Ordinary and escaped glyphs.

```asm
; Source    M   X   Instruction       Interpretation
00:E679   8   8   LDX $A5
00:E67B   8   8   STA $0604,X       ; Store the glyph and its attribute after the four-byte header.
00:E67E   8   8   LDA $6E
00:E680   8   8   STA $0605,X
00:E683   8   8   LDA #$80
00:E685   8   8   STA $0600,X       ; Queue marker $80.
00:E688   8   8   REP #$21          ; Word A, C clear, X8. Add cursor base and column then discard carry before the row offset.
00:E68A  16   8   LDA $6A
00:E68C  16   8   ADC $6C
00:E68E  16   8   CLC
00:E68F  16   8   ADC #$0020
00:E692  16   8   AND #$07FF
00:E695  16   8   ORA #$0800
00:E698  16   8   STA $0601,X       ; Word address $0800 OR ((base + column + $20) AND $07FF).
00:E69B  16   8   INC $6C           ; Advance exactly one word column even in the extra-mark mode.
00:E69D  16   8   SEP #$20
00:E69F   8   8   LDA #$02
00:E6A1   8   8   STA $0603,X       ; Two bytes of data.
00:E6A4   8   8   TXA
00:E6A5   8   8   CLC
00:E6A6   8   8   ADC #$06
00:E6A8   8   8   STA $A5           ; Advance the byte queue cursor by six with wrap. No local capacity check.
00:E6AA   8   8   LDA $1F49
00:E6AD   8   8   BEQ $00:E6E7      ; The normal installer suppresses the next block.
00:E6AF   8   8   LDX $A5
00:E6B1   8   8   LDA $05FE,X       ; Read two bytes behind the new cursor. This is the just-written glyph only when the cursor did not wrap.
00:E6B4   8   8   CMP #$20
00:E6B6   8   8   BEQ $00:E6E7      ; A space suppresses the trailing mark.
00:E6B8   8   8   LDA #$2B
00:E6BA   8   8   STA $0604,X       ; Write the marker glyph with the same attributes at the next column.
00:E6BD   8   8   LDA $6E
00:E6BF   8   8   STA $0605,X
00:E6C2   8   8   LDA #$80
00:E6C4   8   8   STA $0600,X
00:E6C7   8   8   REP #$21
00:E6C9  16   8   LDA $6A
00:E6CB  16   8   ADC $6C
00:E6CD  16   8   CLC
00:E6CE  16   8   ADC #$0020
00:E6D1  16   8   AND #$07FF
00:E6D4  16   8   ORA #$0800
00:E6D7  16   8   STA $0601,X       ; No second column increment. A later glyph can overwrite this location.
00:E6DA  16   8   SEP #$20
00:E6DC   8   8   LDA #$02
00:E6DE   8   8   STA $0603,X
00:E6E1   8   8   TXA
00:E6E2   8   8   CLC
00:E6E3   8   8   ADC #$06
00:E6E5   8   8   STA $A5           ; Advance by another six bytes.
00:E6E7   8   8   LDA $1F4A
00:E6EA   8   8   BMI $00:E6F4      ; Bit seven skips decrement and enters delay handling.
00:E6EC   8   8   DEC $1F4A         ; Zero wraps to $FF on decrement and admits another glyph before the next delay check.
00:E6EF   8   8   BEQ $00:E6F4      ; One becomes zero and enters the delay path.
00:E6F1   8   8   JMP $E66F         ; Otherwise fetch immediately.
```

### 00:E6F4

Character delay and optional command.

```asm
; Source    M   X   Instruction       Interpretation
00:E6F4   8   8   LDX $6F
00:E6F6   8   8   BEQ $00:E725      ; Delay zero skips both command and wait.
00:E6F8   8   8   CPX #$01
00:E6FA   8   8   BEQ $00:E718      ; Delay one skips only the command.
00:E6FC   8   8   LDA $1FB3
00:E6FF   8   8   BNE $00:E718      ; A nonzero suppression byte also bypasses the command.
00:E701   8   8   PHY               ; Keep the stream displacement across the command service.
00:E702   8   8   LDA $1F49
00:E705   8   8   BEQ $00:E712
00:E707   8   8   JSL $04BE35       ; Alternative mode advances the shared random state at $09D6.
00:E70B   8   8   AND #$03
00:E70D   8   8   CLC
00:E70E   8   8   ADC #$01          ; Choose a command in 1..4 from the low two bits.
00:E710   8   8   BRA $00:E714
```

### 00:E712

Wait and reload the next batch.

```asm
; Source    M   X   Instruction       Interpretation
00:E712   8   8   LDA #$1E          ; Default command $1E when the delay exceeds one and suppression is clear.
00:E714   8   8   JSR $8579         ; Queue the byte only. No device output is modeled.
00:E717   8   8   PLY
00:E718   8   8   LDX $6F
00:E71A   8   8   JSR $E972         ; Combine both mapped button bytes.
00:E71D   8   8   BEQ $00:E721
00:E71F   8   8   LDX #$01          ; An advance input reduces a nonzero delay to one.
00:E721   8   8   TXA
00:E722   8   8   JSR $816E         ; Wait using A as a byte duration.
00:E725   8   8   LDX $1F47
00:E728   8   8   LDA $0A0F         ; Read input again after the wait.
00:E72B   8   8   BIT #$10
00:E72D   8   8   BEQ $00:E731
00:E72F   8   8   LDX #$08          ; Only bit four of $0A0F overrides the next batch to eight.
00:E731   8   8   STX $1F4A         ; Otherwise reload the configured size.
00:E734   8   8   JMP $E66F
```

### 00:E972

Shared input predicate.

```asm
; Source    M   X   Instruction       Interpretation
00:E972   8   8   LDA $0A0E
00:E975   8   8   ORA $0A0F
00:E978   8   8   AND #$F0          ; A low=($0A0E OR $0A0F) AND $F0. Z means no qualifying input, N reflects bit seven, C/V unaffected.
00:E97A   8   8   RTS
```

### 00:E737

Command family.

```asm
; Source    M   X   Instruction       Interpretation
00:E737   8   8   BIT #$40
00:E739   8   8   BNE $00:E75C      ; Both upper bits set select a palette and priority update.
00:E73B   8   8   AND #$0F          ; For $80..BF the middle two bits do not contribute.
00:E73D   8   8   ASL A
00:E73E   8   8   TAX
00:E73F   8   8   JMP ($E742,X)     ; No range guard. Only the first thirteen words fit before code resumes at $E75C.
```

### 00:E75C

Attribute command.

```asm
; Source    M   X   Instruction       Interpretation
00:E75C   8   8   AND #$0F
00:E75E   8   8   ASL A
00:E75F   8   8   ASL A
00:E760   8   8   AND #$1C          ; Only bits zero through two of the command contribute to attribute bits two through four.
00:E762   8   8   STA $6E
00:E764   8   8   LDA $1F5E
00:E767   8   8   AND #$40
00:E769   8   8   LSR A
00:E76A   8   8   TSB $6E           ; Add bit five when $1F5E bit six is set.
00:E76C   8   8   JMP $E66F
```

### 00:E76F

Nibble 0, newline and stream rebase.

```asm
; Source    M   X   Instruction       Interpretation
00:E76F   8   8   REP #$21
00:E771  16   8   LDA $6A
00:E773  16   8   ADC #$0020
00:E776  16   8   AND #$07FF        ; Advance the base by one row, wrapping to the BG3 page.
00:E779  16   8   ORA #$0800
00:E77C  16   8   STA $6A
00:E77E  16   8   STZ $6C           ; Clear the column.
00:E780  16   8   TYA
00:E781  16   8   ADC $68           ; Add Y to the stream pointer, including carry from the row addition. Normal page addresses clear that carry.
00:E783  16   8   STA $68
00:E785  16   8   SEP #$20
00:E787   8   8   LDY #$00          ; Y restarts at zero, allowing messages longer than one byte index.
00:E789   8   8   JMP $E66F
```

### 00:E78C

Nibble 1, page pause.

```asm
; Source    M   X   Instruction       Interpretation
00:E78C   8   8   INC $1F51         ; Increment the mouth signal before the mandatory wait.
00:E78F   8   8   JSR $8162
00:E792   8   8   JSR $E972         ; Input is tested only after the wait.
00:E795   8   8   BNE $00:E7AB
00:E797   8   8   LDA $09CC         ; Frame bit four selects marker versus blank.
00:E79A   8   8   AND #$10
00:E79C   8   8   BEQ $00:E7A3
00:E79E   8   8   JSR $E930         ; Queue a visible marker.
00:E7A1   8   8   BRA $00:E7A6
```

### 00:E7A3

No input yet.

```asm
; Source    M   X   Instruction       Interpretation
00:E7A3   8   8   JSR $E92A         ; Blank the same cell on the opposite frame phase.
00:E7A6   8   8   JSR $8162         ; One wait per marker update.
00:E7A9   8   8   BRA $00:E792
```

### 00:E7AB

Resume the page.

```asm
; Source    M   X   Instruction       Interpretation
00:E7AB   8   8   STZ $1F51         ; Clear the mouth signal and erase the marker without moving the cursor.
00:E7AE   8   8   JSR $E92A
00:E7B1   8   8   JMP $E66F
```

### 00:E92A

Marker off.

```asm
; Source    M   X   Instruction       Interpretation
00:E92A   8   8   LDA #$00          ; Low byte zero.
00:E92C   8   8   STA $00
00:E92E   8   8   BRA $00:E934
```

### 00:E930

Marker on and common queue helper.

```asm
; Source    M   X   Instruction       Interpretation
00:E930   8   8   LDA #$25          ; Low byte $25.
00:E932   8   8   STA $00
00:E934   8   8   LDA #$20
00:E936   8   8   STA $01           ; Both alternatives have fixed attribute $20.
00:E938   8   8   LDX $A5
00:E93A   8   8   LDA #$80
00:E93C   8   8   STA $0600,X
00:E93F   8   8   LDA #$02
00:E941   8   8   STA $0603,X
00:E944   8   8   REP #$21
00:E946  16   8   LDA $6A
00:E948  16   8   ADC $6C
00:E94A  16   8   CLC
00:E94B  16   8   ADC #$0020
00:E94E  16   8   AND #$07FF
00:E951  16   8   ORA #$0800
00:E954  16   8   STA $0601,X       ; Use the ordinary glyph formula without incrementing the column.
00:E957  16   8   LDA $00
00:E959  16   8   STA $0604,X       ; One word from scratch.
00:E95C  16   8   SEP #$20
00:E95E   8   8   TXA
00:E95F   8   8   CLC
00:E960   8   8   ADC #$06
00:E962   8   8   STA $A5           ; Advance the byte cursor by six.
00:E964   8   8   RTS
```

### 00:E7B4

Nibble 2, finish.

```asm
; Source    M   X   Instruction       Interpretation
00:E7B4   8   8   STZ $0060         ; Explicitly clear slot $60.
00:E7B7   8   8   STZ $1F50         ; Hide and leave the mouth signal at one.
00:E7BA   8   8   LDA #$01
00:E7BC   8   8   STA $1F51
00:E7BF   8   8   STZ $1F5E         ; Clear the priority flag byte.
00:E7C2   8   8   JMP $815A         ; Retire the current scheduler slot. No ordinary RTS.
```

### 00:E7C5

Nibble 3, advance column.

```asm
; Source    M   X   Instruction       Interpretation
00:E7C5   8   8   LDA #$00
00:E7C7   8   8   XBA               ; B zero-extends the next byte.
00:E7C8   8   8   JSR $E921
00:E7CB   8   8   REP #$21
00:E7CD  16   8   ADC $6C           ; Add the unsigned parameter to the word column, modulo 65536.
00:E7CF  16   8   STA $6C
00:E7D1  16   8   SEP #$20
00:E7D3   8   8   JMP $E66F
```

### 00:E7D6

Nibble 4, first upper mark.

```asm
; Source    M   X   Instruction       Interpretation
00:E7D6   8   8   LDA #$49          ; The upper glyph is $49.
00:E7D8   8   8   STA $00
00:E7DA   8   8   BRA $00:E7E0
```

### 00:E7DC

Nibble 5 and shared two-row packet.

```asm
; Source    M   X   Instruction       Interpretation
00:E7DC   8   8   LDA #$47          ; Select the other upper glyph, $47.
00:E7DE   8   8   STA $00
00:E7E0   8   8   LDX $A5
00:E7E2   8   8   LDA #$81
00:E7E4   8   8   STA $0600,X       ; Both headers are $81, distinct from the single-glyph path.
00:E7E7   8   8   STA $0606,X
00:E7EA   8   8   REP #$21
00:E7EC  16   8   LDA $6A
00:E7EE  16   8   ADC $6C
00:E7F0  16   8   AND #$07FF
00:E7F3  16   8   ORA #$0800
00:E7F6  16   8   STA $0601,X       ; Upper location uses base plus column.
00:E7F9  16   8   CLC
00:E7FA  16   8   ADC #$0020
00:E7FD  16   8   AND #$07FF
00:E800  16   8   ORA #$0800
00:E803  16   8   STA $0607,X       ; Lower location adds one row and wraps to the same page.
00:E806  16   8   INC $6C           ; Only one column consumed.
00:E808  16   8   SEP #$20
00:E80A   8   8   LDA #$02
00:E80C   8   8   STA $0603,X
00:E80F   8   8   STA $0609,X
00:E812   8   8   LDA $00
00:E814   8   8   STA $0604,X
00:E817   8   8   LDA $6E
00:E819   8   8   STA $0605,X
00:E81C   8   8   JSR $E921         ; One literal parameter supplies the bottom glyph, even if bit seven is set.
00:E81F   8   8   STA $060A,X
00:E822   8   8   LDA $6E
00:E824   8   8   STA $060B,X       ; Same attribute on each row.
00:E827   8   8   TXA
00:E828   8   8   CLC
00:E829   8   8   ADC #$0C
00:E82B   8   8   STA $A5           ; Commit twelve bytes without the normal character delay branch.
00:E82D   8   8   JMP $E66F
```

### 00:E830

Nibble 6, begin scrolling and poll for a changed row.

```asm
; Source    M   X   Instruction       Interpretation
00:E830   8   8   INC $1F51
00:E833   8   8   JSR $E921
00:E836   8   8   STA $1F4E         ; Byte count decremented only after a row transfer. Zero allows 256 decrements.
00:E839   8   8   REP #$21          ; Word A and carry clear. X remains byte-sized.
00:E83B  16   8   LDX $1F4B
00:E83E  16   8   BEQ $00:E848      ; Fast mode advances on every admitted visit.
00:E840  16   8   LDA $09CC
00:E843  16   8   AND #$0007
00:E846  16   8   BNE $00:E861      ; Slow mode admits only frames divisible by eight.
00:E848  16   8   LDA $1F48
00:E84B  16   8   AND #$00FF        ; Zero-extend the byte step at $1F48.
00:E84E  16   8   ADC $BF
00:E850  16   8   STA $BF           ; Advance BG3 Y even when no new row is visible yet.
00:E852  16   8   AND #$FFF8
00:E855  16   8   STA $00
00:E857  16   8   LDA $1F4C
00:E85A  16   8   AND #$FFF8
00:E85D  16   8   CMP $00           ; Compare the new and last rendered Y after ignoring the low three bits.
00:E85F  16   8   BNE $00:E866
00:E861  16   8   JSR $8162         ; Wait in word accumulator mode for either a skipped visit or unchanged row.
00:E864  16   8   BRA $00:E839
```

### 00:E866

Clear the newly exposed row.

```asm
; Source    M   X   Instruction       Interpretation
00:E866  16   8   LDA $BF
00:E868  16   8   STA $1F4C         ; Save the full unrounded scroll word.
00:E86B  16   8   LDX $A5
00:E86D  16   8   CLC
00:E86E  16   8   ADC #$00E0        ; Address uses Y plus 224 pixels, rounded down to eight, times four.
00:E871  16   8   AND #$FFF8
00:E874  16   8   ASL A
00:E875  16   8   ASL A
00:E876  16   8   AND #$07FF
00:E879  16   8   ORA #$0800
00:E87C  16   8   STA $0601,X       ; Wrap to the same $0800..0FFF tilemap page.
00:E87F  16   8   SEP #$20
00:E881   8   8   LDA #$80
00:E883   8   8   STA $0600,X
00:E886   8   8   LDA #$40
00:E888   8   8   STA $0603,X       ; Length 64 bytes.
00:E88B   8   8   PHX               ; Save the initial byte index.
00:E88C   8   8   REP #$20
00:E88E  16   8   LDA #$0020
00:E891  16   8   STA $04           ; Clear 32 words. X remains byte-sized and can wrap independently of A.
00:E893  16   8   LDA #$0000
00:E896  16   8   STA $0604,X
00:E899  16   8   INX
00:E89A  16   8   INX
00:E89B  16   8   DEC $04
00:E89D  16   8   BNE $00:E893
00:E89F  16   8   SEP #$20
00:E8A1   8   8   PLA               ; Restore the saved X byte into A.
00:E8A2   8   8   CLC
00:E8A3   8   8   ADC #$44
00:E8A5   8   8   STA $A5           ; Commit four header and sixty-four data bytes.
00:E8A7   8   8   JSR $8162         ; Yield once after every cleared row.
00:E8AA   8   8   DEC $1F4E         ; Decrement the row count only after that wait.
00:E8AD   8   8   BNE $00:E839
00:E8AF   8   8   STZ $1F51         ; Clear the mouth signal at completion.
00:E8B2   8   8   LDA $1FB3
00:E8B5   8   8   BNE $00:E8BA
00:E8B7   8   8   JSR $8162         ; Only if $1FB3 is zero, wait once more.
00:E8BA   8   8   JMP $E66F
```

### 00:E8BD

Nibble 7, optional delay.

```asm
; Source    M   X   Instruction       Interpretation
00:E8BD   8   8   INC $1F51
00:E8C0   8   8   JSR $8162         ; Always wait before sampling input.
00:E8C3   8   8   JSR $E972
00:E8C6   8   8   BEQ $00:E8CD
00:E8C8   8   8   JSR $E921         ; Advance consumes the delay operand even when skipping the counted wait.
00:E8CB   8   8   BRA $00:E8D3
```

### 00:E8CD

No advance and common delay exit.

```asm
; Source    M   X   Instruction       Interpretation
00:E8CD   8   8   JSR $E921
00:E8D0   8   8   JSR $816E         ; Byte zero passed to the scheduler represents 256 decrements.
00:E8D3   8   8   STZ $1F51
00:E8D6   8   8   LDA $1F47
00:E8D9   8   8   STA $1F4A         ; Restore the configured batch with no Start override.
00:E8DC   8   8   JMP $E66F
```

### 00:E8DF

Nibble 8, speed.

```asm
; Source    M   X   Instruction       Interpretation
00:E8DF   8   8   JSR $E921
00:E8E2   8   8   STA $6F           ; Set delay byte, including zero for unpaced glyphs.
00:E8E4   8   8   JMP $E66F
```

### 00:E8E7

Nibble 9, cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:E8E7   8   8   JSR $E921
00:E8EA   8   8   STA $6A
00:E8EC   8   8   JSR $E921
00:E8EF   8   8   STA $6B           ; Little-endian word from two consecutive parameters.
00:E8F1   8   8   REP #$20
00:E8F3  16   8   LDA $BF
00:E8F5  16   8   AND #$01F8        ; Add four times BG3 Y bits three through eight. No page mask until the glyph calculation.
00:E8F8  16   8   ASL A
00:E8F9  16   8   ASL A
00:E8FA  16   8   CLC
00:E8FB  16   8   ADC $6A
00:E8FD  16   8   STA $6A
00:E8FF  16   8   STZ $6C           ; Reset the column.
00:E901  16   8   SEP #$20
00:E903   8   8   JMP $E66F
```

### 00:E906

Nibble A, increment visibility.

```asm
; Source    M   X   Instruction       Interpretation
00:E906   8   8   INC $1F50         ; Increment the byte with wrap, wait once and continue.
00:E909   8   8   JSR $8162
00:E90C   8   8   JMP $E66F
```

### 00:E90F

Nibble B, assign visibility.

```asm
; Source    M   X   Instruction       Interpretation
00:E90F   8   8   JSR $E921
00:E912   8   8   STA $1F50         ; Write the literal byte before the mandatory wait. This is the previously reviewed signal site.
00:E915   8   8   JSR $8162
00:E918   8   8   JMP $E66F
```

### 00:E91B

Nibble C, escaped glyph.

```asm
; Source    M   X   Instruction       Interpretation
00:E91B   8   8   JSR $E921
00:E91E   8   8   JMP $E679         ; Bypass the top-bit test for this parameter only. Delay and trailing-mark rules still apply.
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f527-19.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `tools/parity/test_x1_control_transfers.py`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `docs/parity/native-code/x3/x3-shared-0081c0.md`
- `docs/parity/native-code/x3/x3-shared-00816e.md`
- `docs/parity/native-code/x3/x3-shared-008555.md`
- `docs/parity/native-code/x3/x3-shared-0085c5.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `tools/parity/extract_x3_capsule_dialogue.py`
- `docs/parity/x3-capsule-dialogue-source.json`
- `XSharp/Engine/Players/X3CapsuleDialogueTextControl.cs`
- `XSharp.Tests/X3CapsuleDialogueNativeTaskTests.cs`
- `XSharp/Engine/Entities/HUD/X3CapsuleDialogueHUD.cs`
- `XSharp/Engine/Players/X1CapsuleDialogueTextControl.cs`

## Open questions

- Regression. Read each of the thirteen capsule programs from the verified image, execute its installation and actual task loop with acknowledged waits and compare the final reader position to the pre-existing source receipt. Use synthetic low-WRAM streams through the bank-$39 mirror for the five commands outside the capsule subset, aliases, word overflow, row timing, input sampling, queue wrap and the reader flags.
- X3CapsuleDialogueTextControl validates only the documented capsule subset. It excludes the two upper marks, escaped glyph, column displacement, direct visibility assignment and aliased opcodes. Its linear program index omits byte-Y wrap. The thirteen reviewed capsule streams end at the expected positions. Extending that class to other messages requires separating these additional behaviors from verified capsule parity.
- X3CapsuleDialogueHUD.Advance passes input and frame only, leaving PreserveScrollState, SlowScroll, ResourceQueueBlocked and HighPriorityGlyphs false. Native startup reads both $1F75 and $1F76, although the ordinary work clear ends at $1F75 and the NMI path checks only that byte. An isolated high-byte fixture preserves all three words. No live capsule scene with that high byte set has been established.
- The existing cross-title resource test places the same $40 threshold at X2 $00:E9F1 and X3 $00:E965. Both successors read $0A0E and $0A0F for the advance predicate.
- X3 suppresses the ordinary command for a delay of one and uses $1E for longer paced glyphs. The X1 capsule controller instead issues its own command for a nonzero delay when allowed. Do not share these timing rules across titles without a native comparison.
- The synthetic tests supply scheduler admission and transfer-queue draining. They do not measure real task preemption, rendered text, arbitrary stream validity or input remapping. The command table has no guard for nibbles D through F. No handler is inferred for them.
