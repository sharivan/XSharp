# X2 — Camera window table and six-byte descriptor

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The type 2 directory at $80:F838 contains $F883 for ID $01 at $80:F83A. Both $80:D06E and $80:D08F dispatch through this table with byte registers and D on one of sixteen $10-byte slots at $1D18..$1E17. A first claimant sets a global latch, marks its own slot $FF and enters a recurring camera-based table writer. A duplicate goes through the common release routine instead. The writer emits a six-byte descriptor at $08D1 plus an eight-bit cursor. The observed NMI consumer uses a seven-byte layout, so the output cannot be assumed to program the apparent window registers. The 13 primary X2 ROM event streams at the word directory $29:D3D1 contain 529 type 2 records and none for $01. The ID, parameter and position counts match the native streams in all 13 X2 packages and the placement inventory.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 controller direct page | +$00 | 1 | Activity byte. The successful first claim stores $FF, satisfying both slot loops. Duplicate release clears the word spanning this and the state byte. | `01:F4B2`, `01:F4A9` |
| Type 2 controller direct page | +$01 | 1 | Local initialization state. Zero tries a first claim and all nonzero states go directly to the camera calculation. | `01:F49E`, `01:F4A2` |
| Low WRAM mirror | $1F3F | 1 | Shared claim latch. This handler increments it only on a zero test. No owner identity is stored here. | `01:F4A4`, `01:F4AD` |
| Low WRAM mirror | $1E5D | 2 | Integer camera X used for comparisons with $0900 and $0B60. | `01:F4B6`, `01:F4DB` |
| Low WRAM mirror | $1E60 | 2 | Integer camera Y used to compute a repeating eight-bit phase. | `01:F509` |
| Low WRAM mirror | $0000 | 1 | First horizontal endpoint, normally zero, $0900 minus X or $FF. The right-side path clears two scratch bytes. | `01:F4CA`, `01:F4D4`, `01:F4F9`, `01:F57E` |
| Low WRAM mirror | $0002 | 1 | Second horizontal endpoint, normally $FF, $0B60 minus X or zero. | `01:F4CF`, `01:F4E9`, `01:F4F0`, `01:F4FC`, `01:F584` |
| Low WRAM mirror | $0952 | 3 | First record of a three-byte stride table. Count byte followed by little-endian $090E. Conditional copy moves this record to $0902. | `01:F523`, `01:F52E`, `01:F53D`, `01:F56D` |
| Low WRAM mirror | $0955 | 3 | Second count and word. The word is $090E for p at least $80 and $0910 below $80. | `01:F515`, `01:F531`, `01:F54B`, `01:F562`, `01:F573` |
| Low WRAM mirror | $0958 | 3 | Third count and word $0910. Some paths explicitly clear this count. | `01:F51E`, `01:F537`, `01:F554`, `01:F565`, `01:F576` |
| Low WRAM mirror | $095B | 1 | Trailing zero in the three-record branches. Shortened lists terminate earlier. | `01:F526`, `01:F557` |
| Low WRAM mirror | $095E | 2 | Two cleared data bytes at offset $0C in the staging buffer, copied to $090E when enabled. | `01:F579` |
| Low WRAM mirror | $0960 | 2 | Pair of independent endpoint bytes at offset $0E, copied to $0910 when enabled. | `01:F581`, `01:F587` |
| Low WRAM mirror | $08D0 | 1 | Byte offset of the next append. Increases by six modulo 256. This routine contains no reset or bounds check. | `01:F58A`, `01:F5AD` |
| Low WRAM mirror | $08D1 + X | 6 | Producer payload $41 $26 $02 $09 $00 $00, where X is the cursor before increment. The seven-byte NMI record format has a separate leading activity byte. | `01:F58F`, `01:F594`, `01:F599`, `01:F59E`, `01:F5A3`, `01:F5A6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F884` | `9E F4 01` | encoded | `01:F49E` | `80:F883` | The JSL operand at the ID $01 veneer selects the one-time claim and repeated update routine. |
| `01:F4AA` | `4B DB 00` | encoded | `00:DB4B` | `01:F4A9` | Tail call to release a duplicate slot and return directly to the veneer. |
| `01:F500` | `03 F5` | `01` | `01:F503` | `01:F4FF` | Bank-local call to build the vertical records and append the descriptor. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F883

Enter the bank-$01 handler and return to the slot loop.

```asm
; Source    M   X   Instruction       Interpretation
80:F883   8   8   JSL $01F49E       ; Directory byte offset $02 selects this long-call veneer. The ordinary and sign-only loops set M=8 and X=8 before testing slot +$00.
80:F887   8   8   RTS               ; Return to the indirect JSR caller after the handler or the release service returns long.
```

### 01:F49E

Reject duplicate first-time requests.

```asm
; Source    M   X   Instruction       Interpretation
01:F49E   8   8   LDA $01           ; Check the byte at +$01 in the current controller slot.
01:F4A0   8   8   BNE $01:F4B4      ; Any nonzero state bypasses the latch test and goes straight to the per-call update.
01:F4A2   8   8   INC $01           ; Advance the initially zero state before checking for an existing claimant.
01:F4A4   8   8   LDA $1F3F         ; Read the global byte, without comparing it with the slot index.
01:F4A7   8   8   BEQ $01:F4AD      ; Zero admits this slot.
01:F4A9   8   8   JML $00DB4B       ; Tail-call $00:DB4B. It clears the $7E bank byte indexed by +$0C if the word is nonzero, then clears words +$00, +$02 and +$0E before RTL. This path does not emit a descriptor.
```

### 01:F4AD

Claim the latch and retain a negative activity byte.

```asm
; Source    M   X   Instruction       Interpretation
01:F4AD   8   8   INC $1F3F         ; Increment the observed zero to one. This routine has no corresponding release of the global latch.
01:F4B0   8   8   LDA #$FF
01:F4B2   8   8   STA $00           ; Store $FF at +$00, meeting both the nonzero and the negative activity tests.
```

### 01:F4B4

Measure horizontal overlap from the left.

```asm
; Source    M   X   Instruction       Interpretation
01:F4B4   8   8   REP #$20          ; Only the accumulator widens. Indexes stay eight bits.
01:F4B6  16   8   LDA $1E5D         ; Read the camera's integer left edge in pixels.
01:F4B9  16   8   SEC
01:F4BA  16   8   SBC #$0900        ; Subtract $0900 in a word.
01:F4BD  16   8   BPL $01:F4D4      ; If the difference has bit 15 clear, check the right boundary instead.
01:F4BF  16   8   EOR #$FFFF
01:F4C2  16   8   INC A             ; Complete the two's complement to get the distance back to $0900.
01:F4C3  16   8   CMP #$0100
01:F4C6  16   8   BPL $01:F4F5      ; A distance of at least 256 in the ordinary map range selects the outside pair.
01:F4C8  16   8   SEP #$20          ; Retain only the low byte for the visible endpoints.
01:F4CA   8   8   STA $0000         ; For camera X from $0801 through $08FF the first byte is $0900 minus X.
01:F4CD   8   8   LDA #$FF
01:F4CF   8   8   STA $0002         ; Set the second byte to $FF.
01:F4D2   8   8   BRA $01:F4F3      ; Skip the right-edge calculation.
```

### 01:F4D4

Measure overlap from the right.

```asm
; Source    M   X   Instruction       Interpretation
01:F4D4  16   8   STZ $0000         ; Clear the word at absolute $0000. The first endpoint is zero and the adjacent scratch byte is also cleared.
01:F4D7  16   8   LDA #$0B60
01:F4DA  16   8   SEC
01:F4DB  16   8   SBC $1E5D         ; Subtract current X from the upper reference $0B60.
01:F4DE  16   8   BMI $01:F4F5      ; Negative distance goes outside.
01:F4E0  16   8   BEQ $01:F4F5      ; An exact match with $0B60 is also outside.
01:F4E2  16   8   CMP #$0100        ; Compare the positive distance to 256 as a word.
01:F4E5  16   8   SEP #$20          ; Narrow A without disturbing the comparison's N flag.
01:F4E7   8   8   BPL $01:F4EE      ; A distance of at least 256 saturates the second endpoint to $FF.
01:F4E9   8   8   STA $0002         ; For X from $0A61 through $0B5F write $0B60 minus X as a byte.
01:F4EC   8   8   BRA $01:F4F3      ; Skip the saturation store.
```

### 01:F4EE

Join the in-range cases.

```asm
; Source    M   X   Instruction       Interpretation
01:F4EE   8   8   LDA #$FF
01:F4F0   8   8   STA $0002         ; With the first endpoint zero, write $FF for X from $0900 through $0A60.
01:F4F3   8   8   BRA $01:F4FF      ; Branch past the outside case without changing either byte.
```

### 01:F4F5

Select the outside pair.

```asm
; Source    M   X   Instruction       Interpretation
01:F4F5  16   8   SEP #$20          ; All incoming paths to this label still have a 16-bit accumulator.
01:F4F7   8   8   LDA #$FF
01:F4F9   8   8   STA $0000         ; Set the first byte to $FF.
01:F4FC   8   8   STZ $0002         ; Set the second byte to zero.
```

### 01:F4FF

Build the staged table and descriptor.

```asm
; Source    M   X   Instruction       Interpretation
01:F4FF   8   8   JSR $F503         ; Both endpoint paths now have M=8 and X=8. Call the table builder with bytes at absolute $0000 and $0002.
01:F502   8   8   RTL               ; Return to $80:F887. There is no position-based retirement check.
```

### 01:F503

Build the upper half of the vertical phase range.

```asm
; Source    M   X   Instruction       Interpretation
01:F503   8   8   REP #$20
01:F505  16   8   LDA #$0160
01:F508  16   8   SEC
01:F509  16   8   SBC $1E60         ; Subtract integer camera Y from $0160 in 16 bits.
01:F50C  16   8   SEP #$20          ; Keep only the low byte for the phase p. This repeats every 256 pixels.
01:F50E   8   8   CMP #$80
01:F510   8   8   BCC $01:F53C      ; A phase below $80 uses the other split.
01:F512   8   8   SEC
01:F513   8   8   SBC #$80          ; Subtract $80 from p.
01:F515   8   8   STA $0955         ; Write the second count as p minus $80.
01:F518   8   8   LDA #$60
01:F51A   8   8   SEC
01:F51B   8   8   SBC $0955         ; Subtract that count from $60 with byte wrapping.
01:F51E   8   8   STA $0958         ; Write the third count, even if the preceding one is zero.
01:F521   8   8   LDA #$7F
01:F523   8   8   STA $0952         ; The first count is $7F.
01:F526   8   8   STZ $095B         ; Write a zero after the three records.
01:F529   8   8   REP #$20          ; Use word writes for the indirect address fields.
01:F52B  16   8   LDA #$090E
01:F52E  16   8   STA $0953         ; Point the first run at $090E.
01:F531  16   8   STA $0956         ; The second run uses the same word.
01:F534  16   8   LDA #$0910
01:F537  16   8   STA $0959         ; The third run points at $0910.
01:F53A  16   8   BRA $01:F579      ; Join the data-pair writer with M=16.
```

### 01:F53C

Build the lower half of the vertical phase range.

```asm
; Source    M   X   Instruction       Interpretation
01:F53C   8   8   DEC A             ; Use c = (p minus 1) modulo 256. Phase zero yields $FF.
01:F53D   8   8   STA $0952         ; Store c in the first count byte.
01:F540   8   8   CLC
01:F541   8   8   ADC #$7F          ; Test c plus $7F and preserve both the carry and the low-byte value.
01:F543   8   8   BCS $01:F55C      ; Carry selects the shortened list, including p=0.
01:F545   8   8   CMP #$E0
01:F547   8   8   BCS $01:F55C      ; A sum at least $E0 also selects the shortened list. This applies to p=$62..$7F.
01:F549   8   8   LDA #$7F
01:F54B   8   8   STA $0955         ; For p=$01..$61 store a second count of $7F.
01:F54E   8   8   LDA #$60
01:F550   8   8   SEC
01:F551   8   8   SBC $0952         ; The third count is $60 minus c.
01:F554   8   8   STA $0958         ; Store that third count, including zero at p=$61.
01:F557   8   8   STZ $095B         ; Clear the byte after the three records.
01:F55A   8   8   BRA $01:F568      ; Join the common address stores.
```

### 01:F55C

End the lower-phase list at its third count.

```asm
; Source    M   X   Instruction       Interpretation
01:F55C   8   8   LDA #$E0
01:F55E   8   8   SEC
01:F55F   8   8   SBC $0952         ; Subtract c from $E0 using byte arithmetic. With p zero, c=$FF and the result is $E1.
01:F562   8   8   STA $0955         ; Store the resulting second count.
01:F565   8   8   STZ $0958         ; Clear the third count. This path leaves $095B untouched.
```

### 01:F568

Fill the lower-phase address words.

```asm
; Source    M   X   Instruction       Interpretation
01:F568   8   8   REP #$20          ; Switch to 16-bit stores.
01:F56A  16   8   LDA #$090E
01:F56D  16   8   STA $0953         ; First record uses $090E.
01:F570  16   8   LDA #$0910
01:F573  16   8   STA $0956         ; Second record uses $0910.
01:F576  16   8   STA $0959         ; Third record uses $0910 even when its count is zero.
```

### 01:F579

Write the two pairs used by the staged address words.

```asm
; Source    M   X   Instruction       Interpretation
01:F579  16   8   STZ $095E         ; Write two zero bytes to $095E..$095F. The conditional NMI copy from $0952 to $0902 places them at $090E.
01:F57C  16   8   SEP #$20          ; Switch back to byte stores.
01:F57E   8   8   LDA $0000
01:F581   8   8   STA $0960         ; Place the first horizontal endpoint at $0960, corresponding to $0910 after the copy.
01:F584   8   8   LDA $0002
01:F587   8   8   STA $0961         ; Place the second endpoint at $0961, corresponding to $0911.
```

### 01:F58A

Append six bytes at the independent write cursor.

```asm
; Source    M   X   Instruction       Interpretation
01:F58A   8   8   LDX $08D0         ; Load an eight-bit offset from $08D0. No size or alignment check precedes the indexed stores.
01:F58D   8   8   LDA #$41
01:F58F   8   8   STA $08D1,X       ; The first byte is $41. At cursor zero this falls on the NMI consumer's enable byte.
01:F592   8   8   LDA #$26
01:F594   8   8   STA $08D2,X       ; Write $26 in the second position.
01:F597   8   8   LDA #$02
01:F599   8   8   STA $08D3,X       ; Write low byte $02.
01:F59C   8   8   LDA #$09
01:F59E   8   8   STA $08D4,X       ; Write high byte $09. Together the middle bytes contain the base of the copy destination.
01:F5A1   8   8   LDA #$00
01:F5A3   8   8   STA $08D5,X       ; Write a zero in the fifth position.
01:F5A6   8   8   STA $08D6,X       ; Write another zero in the sixth position. No seventh byte is written.
01:F5A9   8   8   TXA
01:F5AA   8   8   CLC
01:F5AB   8   8   ADC #$06          ; Advance by six with byte wrap.
01:F5AD   8   8   STA $08D0         ; Commit the new cursor. Each admitted call appends again.
01:F5B0   8   8   RTS               ; Return with byte widths.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/12.xlevel`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-dynamic-trigger.md`

## Open questions

- No placement was found in the thirteen primary streams. The type 2 switch in ROMExporter/MegaEDX/MMXCoreLoader.cs has no case for this ID. A separate creator, stage use, global latch reset and cursor initialization are unconfirmed. The handler itself reads neither slot subtype nor world coordinates.
- The NMI consumer in ROM $08:8156..819C runs at $7E:2156 after relocation. Its seven-byte stride uses $08D1 as enable and $08D2..D7 as hardware parameters at offset zero. If this producer starts at zero without intervening adjustment, $41 acts as enable and $26 goes to the channel control register. The producer's six-byte advance also fails to align the next record. No adapter or successful display effect is established.
- The conditional 80-byte MVN at ROM $08:8326, running at $7E:2326, explains the $50 difference between staged bytes and address words. The handler alone cannot guarantee the copy or consumption. Zero counts and counts with bit 7 set are recorded literally. A visible scanline range cannot be inferred for every Y.
- All findings are static for the named ROM. The X comparisons use sign bits of 16-bit differences. The piecewise descriptions assume ordinary nonwrapping stage positions.
