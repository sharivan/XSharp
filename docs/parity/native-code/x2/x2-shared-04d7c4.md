# X2 — Opening actor $12 builds and retires channel-five horizontal scroll

Entry `$04:D7C4` at file offset `$0257C4` in the unheadered image. Type-one ID $12 calls this local builder on every dispatch, including the retirement delay. D selects the record. DBR=$06, byte A and indexes and binary arithmetic are the normal context. The helper uses word arithmetic, stages a mode-two BG2 horizontal scroll table at $0972 and returns in byte modes. The actual channel-five pointer installed once is $00:0922. With $1F75 clear, the interrupt copies these rows from staging before the next transfer. The checkpoint-three vertical origin $0698 and camera $0600 give 152 and 72 as the two requested heights. The encoded descriptors are 24, 127, 72, zero. They describe 223 rows before the terminator.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type-one actor at D | +$01 | 1 | Initialization flag for the channel header. | `04:D70D`, `04:D711` |
| Type-one actor at D | +$02 | 1 | Exit delay is running. | `04:D75B`, `04:D75F` |
| Type-one actor at D | +$11 | 1 | Local camera signal bits. Both preset at point three. | `04:D71E`, `04:D78C`, `04:D79F`, `04:D7BC` |
| Type-one actor at D | +$12 | 1 | Sixty-count hold while the player remains past the threshold. | `04:D763`, `04:D77D` |
| Type-one actor at D | +$13 | 2 | Y origin used by both height computations. | `04:D733`, `04:D7C9`, `04:D7F8` |
| Low WRAM | $1E5D | 2 | Camera X, halved and doubled for the two bands. | `04:D7DA`, `04:D7EA`, `04:D809`, `04:D819` |
| Low WRAM | $1E60 | 2 | Camera Y controls the split. | `04:D7CC`, `04:D7FB` |
| Low WRAM | $08DF | 7 | Channel-five entry. The first byte controls enable. | `04:D73F`, `04:D779` |
| Low WRAM | $0972 | 11 | Staged three-byte rows plus a two-byte terminator for heights 0 through 224. | `04:D7D7`, `04:D7DE`, `04:D7E7`, `04:D7EE`, `04:D806`, `04:D80D`, `04:D816`, `04:D81D`, `04:D823` |
| Low WRAM | $00A3 | 1 | Camera threshold signals $10 and $20. | `04:D7A3`, `04:D7C0` |
| Low WRAM | $00C1 | 1 | Bit one suppressed during the ordinary hold. | `04:D767`, `04:D783` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:D746` | `C4 D7` | `04` | `04:D7C4` | `04:D745` | Rebuild the rows even if this visit later disables the channel. |
| `04:D787` | `5C DB 00` | encoded | `00:DB5C` | `04:D786` | Clear the slot, then fall through to the camera checks. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E8E3` | `0368E3` | `04:D73F` | 7 | 1 | 1 | 7 | Channel five enabled, mode two, port $0F, table $00:0922 and zero indirect bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:D70D

Previously reviewed initialization and recurring call.

```asm
; Source    M   X   Instruction       Interpretation
04:D70D   8   8   LDX $01
04:D70F   8   8   BNE $04:D745      ; An initialized actor skips the descriptor copy.
04:D711   8   8   INC $01
04:D713   8   8   LDX #$00
04:D715   8   8   LDA $1FB4
04:D718   8   8   CMP #$03
04:D71A   8   8   BNE $04:D71E
04:D71C   8   8   LDX #$03          ; Point three preloads both camera signal bits.
04:D71E   8   8   STX $11
04:D720   8   8   REP #$30
04:D722  16  16   LDX #$0298        ; Default Y origin is $0298.
04:D725  16  16   LDA $1FB4
04:D728  16  16   AND #$00FF
04:D72B  16  16   CMP #$0003
04:D72E  16  16   BNE $04:D733
04:D730  16  16   LDX #$0698        ; Point three instead uses $0698.
04:D733  16  16   STX $13
04:D735  16  16   PHB               ; Save DBR around the block move.
04:D736  16  16   LDX #$E8E3
04:D739  16  16   LDY #$08DF
04:D73C  16  16   LDA #$0006
04:D73F  16  16   MVN $06,$00       ; Copy seven channel bytes to $00:08DF.
04:D742  16  16   PLB               ; Restore DBR=$06 before returning to byte registers.
04:D743  16  16   SEP #$30
04:D745   8   8   JSR $D7C4         ; Rebuild the rows even if this visit later disables the channel.
```

### 04:D748

Ordinary player-X transition.

```asm
; Source    M   X   Instruction       Interpretation
04:D748   8   8   REP #$20
04:D74A  16   8   LDA $09DD
04:D74D  16   8   CMP #$10C0        ; Unsigned player X threshold.
04:D750  16   8   SEP #$20
04:D752   8   8   BCC $04:D78A
04:D754   8   8   LDA $1FB4
04:D757   8   8   CMP #$03
04:D759   8   8   BEQ $04:D78A      ; Bypass the exit for point three.
04:D75B   8   8   LDX $02
04:D75D   8   8   BNE $04:D77D      ; A running delay has its own countdown path.
04:D75F   8   8   INC $02
04:D761   8   8   LDA #$3C
04:D763   8   8   STA $12           ; Start 60 without decrementing on entry.
04:D765   8   8   LDA #$02
04:D767   8   8   TRB $00C1         ; Clear low WRAM $C1 bit one.
04:D76A   8   8   REP #$20
04:D76C  16   8   LDA #$1040
04:D76F  16   8   STA $1E6E         ; Set the camera control word to $1040.
04:D772  16   8   SEP #$20
04:D774   8   8   LDA #$02
04:D776   8   8   STA $1E99         ; Set the scene state byte to two.
04:D779   8   8   STZ $08DF         ; Disable channel five by clearing its enable byte.
04:D77C   8   8   RTL
```

### 04:D77D

Countdown expiration.

```asm
; Source    M   X   Instruction       Interpretation
04:D77D   8   8   DEC $12
04:D77F   8   8   BNE $04:D77C      ; Return early while the counter is nonzero.
04:D781   8   8   LDA #$02
04:D783   8   8   TSB $00C1         ; Set $C1 bit one.
04:D786   8   8   JSL $00DB5C       ; Clear the slot, then fall through to the camera checks.
```

### 04:D78A

Two one-time camera thresholds.

```asm
; Source    M   X   Instruction       Interpretation
04:D78A   8   8   SEP #$20
04:D78C   8   8   LDA $11
04:D78E   8   8   LSR A
04:D78F   8   8   BCS $04:D7A6      ; Skip the first check when bit zero already fired.
04:D791   8   8   REP #$20
04:D793  16   8   LDA $1E5D
04:D796  16   8   CMP #$0E80        ; Camera X at least $0E80.
04:D799  16   8   BCC $04:D7A6
04:D79B  16   8   SEP #$20
04:D79D   8   8   LDA #$01
04:D79F   8   8   TSB $11           ; Latch the first threshold locally.
04:D7A1   8   8   LDA #$10
04:D7A3   8   8   TSB $00A3         ; Set $A3 bit four.
04:D7A6   8   8   SEP #$20
04:D7A8   8   8   LDA $11
04:D7AA   8   8   BIT #$02
04:D7AC   8   8   BNE $04:D7C3      ; Bit one suppresses the second signal.
04:D7AE   8   8   REP #$20
04:D7B0  16   8   LDA $1E5D
04:D7B3  16   8   CMP #$0F00        ; Camera X at least $0F00.
04:D7B6  16   8   SEP #$20
04:D7B8   8   8   BCC $04:D7C3
04:D7BA   8   8   LDA #$02
04:D7BC   8   8   TSB $11           ; Latch the second threshold locally.
04:D7BE   8   8   LDA #$20
04:D7C0   8   8   TSB $00A3         ; Set $A3 bit five.
04:D7C3   8   8   RTL
```

### 04:D7C4

Upper scroll band of half camera X.

```asm
; Source    M   X   Instruction       Interpretation
04:D7C4   8   8   REP #$30          ; Use word A and indexes and start with offset zero.
04:D7C6  16  16   LDX #$0000
04:D7C9  16  16   LDA $13
04:D7CB  16  16   SEC
04:D7CC  16  16   SBC $1E60         ; Upper height is origin minus camera Y with word wrap.
04:D7CF  16  16   CMP #$0080
04:D7D2  16  16   BCC $04:D7E7      ; Below 128, write a single record.
04:D7D4  16  16   SBC #$0080        ; Carry from CMP is set. Compute the excess over 128.
04:D7D7  16  16   STA $0972         ; Store the count as a word before overwriting its high byte.
04:D7DA  16  16   LDA $1E5D
04:D7DD  16  16   LSR A
04:D7DE  16  16   STA $0973         ; Store half camera X, rounded down.
04:D7E1  16  16   LDX #$0003
04:D7E4  16  16   LDA #$007F        ; Use 127 for the following record, including exactly 128.
04:D7E7  16  16   STA $0972,X       ; The low count byte survives the next payload store.
04:D7EA  16  16   LDA $1E5D
04:D7ED  16  16   LSR A
04:D7EE  16  16   STA $0973,X       ; Again write half camera X.
04:D7F1  16  16   INX
04:D7F2  16  16   INX
04:D7F3  16  16   INX               ; Advance X to the next three-byte record.
```

### 04:D7F4

Lower scroll band of double camera X and terminator.

```asm
; Source    M   X   Instruction       Interpretation
04:D7F4  16  16   LDA #$00E0
04:D7F7  16  16   SEC
04:D7F8  16  16   SBC $13           ; Start with 224 minus origin.
04:D7FA  16  16   CLC
04:D7FB  16  16   ADC $1E60         ; Add camera Y to obtain the lower height modulo 65536.
04:D7FE  16  16   CMP #$0080
04:D801  16  16   BCC $04:D816      ; Below 128, skip the extra record.
04:D803  16  16   SBC #$0080
04:D806  16  16   STA $0972,X       ; Write a word at the extra count. Its high byte remains in the payload.
04:D809  16  16   LDA $1E5D
04:D80C  16  16   LSR A
04:D80D  16  16   STA $0973         ; No X index here. Rewrite the very first half-scroll payload.
04:D810  16  16   INX
04:D811  16  16   INX
04:D812  16  16   INX
04:D813  16  16   LDA #$007F        ; Use 127 as the final band count after a split.
04:D816  16  16   STA $0972,X       ; Store the last count before writing its payload.
04:D819  16  16   LDA $1E5D
04:D81C  16  16   ASL A             ; Double camera X with word wrap. Carry receives the high bit.
04:D81D  16  16   STA $0973,X       ; Store the final scroll word at the indexed location.
04:D820  16  16   INX
04:D821  16  16   INX
04:D822  16  16   INX
04:D823  16  16   STZ $0972,X       ; Clear two bytes at the next descriptor.
04:D826  16  16   SEP #$30          ; Return to byte A and indexes. X is the terminator offset.
04:D828   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-shared-008a8d.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharpShared/Graphics/Snes/SnesHdmaTable.cs`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- SnesHdmaTable.Decode with width two retains the last payload after an early terminator. A producer that divides the scene into two ideal bands can differ from the CPU output. Lengths of 128 emit an initial zero, and lengths above 128 use the excess above 128 followed by 127. The lower-band split writes an unindexed first payload and leaves the high byte of its extra payload stale.
- Seed rows with $A5, use odd camera X and compare heights 0, 95, 96, 97, 127, 128, 129, 152 and 224. At height 95 the second record is count one with payload $A500. The interrupt probe follows the boot copy, actor initialization and $7E:2303 through the writes to $4350..$4357 and $420C. It verifies the active $0922 rows in addition to the staging buffer.
- On the normal exit, player X=$10C0 disables the channel, clears $C1 bit one and starts a 60-count hold. Zero restores that bit, clears the record and continues to the camera checks. Point three skips the exit and initializes both camera signals as already fired. Check synthetic boundary heights against live stage bounds before assigning any visible defect. PPU latch state, the optional $1F75 rewrite and the timing of the first visible line are outside this probe.
