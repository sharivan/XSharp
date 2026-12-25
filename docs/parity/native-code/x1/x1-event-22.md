# X1 — Sigma Fortress II distance thresholds and palette requests

X1 USA v1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The stage 10 word at $85:82D6 points to $85:A067. Following the block headers and seven-byte records identifies type 2 ID $22 at $85:A144 in block $40, native index 28, parameter zero, X 2048 and Y 1408. Its final packed word $8800 encodes X in the low 13 bits and the end-of-block flag. The slot is armed only if the initial unsigned player X does not exceed the marker X. Subsequent dispatches admit one request at a time at X = 2176, 2304, 2432, 2560, 2688, 2816, 2944, 3072 and 3200, or later within the normal stage range. Each request overwrites the same sixteen shadow words. The ninth releases the slot without reverting the buffer. The packaged env_palette_animation uses HorizontalStep 128, player X and a controller slot. Neither Y nor a subtype controls an armed update.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X1 type 2 slot at $1D08 + 16 * i, i = 0..15 | +$00 | 1 | Status byte. Its zero value prevents subsequent dispatch in either scan. The word clear here also resets phase. | `82:839A` |
| X1 type 2 slot at $1D08 + 16 * i, i = 0..15 | +$01 | 1 | Zero requests the first observation. Successful admission increments this byte to one, and subsequent calls test the armed path. | `82:FF5C`, `82:FF6C`, `82:839A` |
| X1 type 2 slot at $1D08 + 16 * i, i = 0..15 | +$02 | 1 | Next threshold number from 1 through 9. One step corresponds to 128 horizontal pixels. No change on backward motion or while below threshold. | `82:FF74`, `82:FF88`, `82:FF96`, `82:FF9C`, `82:839C` |
| X1 type 2 slot at $1D08 + 16 * i, i = 0..15 | +$03 | 1 | Even byte offset into the ordinary transfer directory. Starts at $A6, advances by two after a successful call and is cleared by retirement. | `82:FF70`, `82:FF8C`, `82:FF92`, `82:FF94`, `82:839C` |
| X1 type 2 slot at $1D08 + 16 * i, i = 0..15 | +$05 | 2 | Little-endian marker X in whole pixels. The admission subtraction and the armed subtraction use opposite operand order. | `82:FF62`, `82:FF7D` |
| X1 type 2 slot at $1D08 + 16 * i, i = 0..15 | +$0E | 2 | Cleared along with the first four bytes on release. No use by the threshold code was observed. | `82:839E` |
| Low WRAM | $0BAD | 2 | Integer player X in pixels. Both comparisons read a word. No fractional position, camera coordinate or player Y participates. | `82:FF65`, `82:FF79` |
| Data bank $86 | $81D9 | 18 | Nine little-endian list pointers at $8133 + $A6 + 2 * n for n = 0..8. The two LDA operations obtain the low and high bytes separately. | `82:8021`, `82:8026` |
| Transfer list in data bank $86 | +$00 | 1 | Word count. Each selected list begins with $10 and ends with zero at offset four. The consecutive list starts are five bytes apart. | `82:8035`, `82:8037`, `82:8039`, `82:8050` |
| Transfer list in data bank $86 | +$01 | 2 | Little-endian source address, completed by the explicitly installed bank $85. | `82:802D`, `82:803E`, `82:8040` |
| Transfer list in data bank $86 | +$03 | 1 | Destination word index $50. Doubling this byte gives the initial displacement $A0 from $0300. | `82:8044`, `82:8046`, `82:8049` |
| Temporary direct page zero | +$10 | 2 | Current list address in the data bank. Incremented by four for each nonempty row. | `82:8024`, `82:8029`, `82:8035`, `82:8053` |
| Temporary direct page zero | +$14 | 3 | Long source pointer assembled from the list word and fixed bank byte $85. | `82:802D`, `82:8040`, `82:8058` |
| Low WRAM | $03A0 | 32 | Sixteen consecutive shadow words overwritten per step. Retirement does not clear them. | `82:804B`, `82:805A`, `82:8060` |
| Temporary direct page zero | +$A1 | 1 | Set to one on completion of the list, before the controller resumes. | `82:8069` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6A1` | `5C FF 82` | encoded | `82:FF5C` | `80:F6A0` | Selector $22 uses the long call at the final veneer of the 35-entry type 2 directory. |
| `82:FF8F` | `11 80 82` | encoded | `82:8011` | `82:FF8E` | Long call for one update of the shared palette shadow. |
| `82:FFA0` | `98 83 82` | encoded | `82:8398` | `82:FF9F` | Long tail jump to the slot release routine. |
| `86:81D9` | `C3 84` | `86` | `86:84C3` | `82:8021` | Step 1, nominal X 2176, selector $A6. The loader reads this word in two parts at $82:8021 and $82:8026. |
| `86:81DB` | `C8 84` | `86` | `86:84C8` | `82:8021` | Step 2, nominal X 2304, selector $A8. The loader reads this word in two parts at $82:8021 and $82:8026. |
| `86:81DD` | `CD 84` | `86` | `86:84CD` | `82:8021` | Step 3, nominal X 2432, selector $AA. The loader reads this word in two parts at $82:8021 and $82:8026. |
| `86:81DF` | `D2 84` | `86` | `86:84D2` | `82:8021` | Step 4, nominal X 2560, selector $AC. The loader reads this word in two parts at $82:8021 and $82:8026. |
| `86:81E1` | `D7 84` | `86` | `86:84D7` | `82:8021` | Step 5, nominal X 2688, selector $AE. The loader reads this word in two parts at $82:8021 and $82:8026. |
| `86:81E3` | `DC 84` | `86` | `86:84DC` | `82:8021` | Step 6, nominal X 2816, selector $B0. The loader reads this word in two parts at $82:8021 and $82:8026. |
| `86:81E5` | `E1 84` | `86` | `86:84E1` | `82:8021` | Step 7, nominal X 2944, selector $B2. The loader reads this word in two parts at $82:8021 and $82:8026. |
| `86:81E7` | `E6 84` | `86` | `86:84E6` | `82:8021` | Step 8, nominal X 3072, selector $B4. The loader reads this word in two parts at $82:8021 and $82:8026. |
| `86:81E9` | `EB 84` | `86` | `86:84EB` | `82:8021` | Step 9, nominal X 3200, selector $B6. The loader reads this word in two parts at $82:8021 and $82:8026. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F6A0

Type 2 selector $22 enters the fortress controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F6A0   8   8   JSL $82FF5C       ; The little-endian word at $80:F5B0 + 2 * $22 is $F6A0. Both dispatcher paths use SEP #$30 before indexing by twice slot byte +$0A.
80:F6A4   8   8   RTS               ; Return to the slot loop. RTS is width-independent. The dispatcher applies REP #$21 at $80:D3C4 or $80:D3E5 even if this handler returned with M = 16.
```

### 82:FF5C

First observation either releases the slot or initializes both counters.

```asm
; Source    M   X   Instruction       Interpretation
82:FF5C   8   8   LDA $01           ; Read the slot phase in byte mode.
82:FF5E   8   8   BNE $82:FF77      ; Any nonzero phase selects the armed path.
82:FF60   8   8   REP #$20          ; Use a word for integer coordinate arithmetic.
82:FF62  16   8   LDA $05           ; Read the marker X, $0800 for this placement.
82:FF64  16   8   SEC
82:FF65  16   8   SBC $0BAD         ; Compute marker X minus the player X word.
82:FF68  16   8   SEP #$20          ; Restore byte accumulator width without changing the subtraction carry.
82:FF6A   8   8   BCC $82:FF9F      ; Borrow means player X already exceeds the marker. Retire without invoking the loader. Equality still arms.
82:FF6C   8   8   INC $01           ; Advance phase from zero to one.
82:FF6E   8   8   LDA #$A6
82:FF70   8   8   STA $03           ; First selector is byte offset $A6.
82:FF72   8   8   LDA #$01
82:FF74   8   8   STA $02           ; First pending threshold index is one.
82:FF76   8   8   RTL               ; Initialization consumes this dispatch without a transfer.
```

### 82:FF77

Check horizontal progress and request at most one descriptor.

```asm
; Source    M   X   Instruction       Interpretation
82:FF77   8   8   REP #$20          ; Use 16-bit A while retaining 8-bit index registers.
82:FF79  16   8   LDA $0BAD         ; Read the integer player position.
82:FF7C  16   8   SEC
82:FF7D  16   8   SBC $05           ; Subtract the marker X and keep the low 16 bits.
82:FF7F  16   8   BMI $82:FF9E      ; If bit 15 is set, return immediately with M still 16. All counters remain unchanged.
82:FF81  16   8   ASL A             ; Double the nonnegative difference. Its new high byte is floor(distance / 128).
82:FF82  16   8   SEP #$20          ; Switch only A to byte width.
82:FF84   8   8   LDA #$00          ; Clear the low byte without disturbing the high byte.
82:FF86   8   8   XBA               ; Exchange the two accumulator bytes to obtain the distance quotient.
82:FF87   8   8   SEC
82:FF88   8   8   SBC $02           ; Subtract the one-based pending step as an 8-bit operation.
82:FF8A   8   8   BMI $82:FF9E      ; Wait if bit 7 of the byte result is set. Equality falls through. The branch uses N.
82:FF8C   8   8   LDY $03           ; Load the current even directory offset into Y.
82:FF8E   8   8   JSL $828011       ; The ordinary loader saves P and direct page and restores both on return.
82:FF92   8   8   INC $03           ; Advance one byte of the two-byte directory stride.
82:FF94   8   8   INC $03           ; Finish advancing to the next selector, even after the ninth request.
82:FF96   8   8   LDA $02           ; Test the step just performed.
82:FF98   8   8   CMP #$09
82:FF9A   8   8   BEQ $82:FF9F      ; Step nine retires after the transfer. The transient next selector $B8 is cleared before it can be read.
82:FF9C   8   8   INC $02           ; Advance to the next threshold and return. No loop drains multiple thresholds in this dispatch.
```

### 82:FF9E

Return without clearing the slot.

```asm
; Source    M   X   Instruction       Interpretation
82:FF9E   8   8   RTL               ; RTL accepts M = 8 after the byte threshold test or increment, and M = 16 after the negative word difference. The instruction is identical on both paths.
```

### 82:FF9F

Retire on late admission or after the last transfer.

```asm
; Source    M   X   Instruction       Interpretation
82:FF9F   8   8   JML $828398       ; Tail-jump with the veneer return address still on the stack.
```

### 82:8398

Release the slot without undoing the last request.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; The clears are word writes.
82:839A  16   8   STZ $00           ; Clear status and phase together.
82:839C  16   8   STZ $02           ; Clear both the pending step and selector.
82:839E  16   8   STZ $0E           ; Clear the final two slot bytes. The coordinates and selector ID are outside these three word stores.
82:83A0  16   8   SEP #$20          ; Restore byte A.
82:83A2   8   8   RTL               ; Return directly to the veneer.
```

### 82:8011

Resolve the even selector in the ordinary transfer directory.

```asm
; Source    M   X   Instruction       Interpretation
82:8011   8   8   PHP               ; Preserve the caller widths and flags.
82:8012   8   8   PHD               ; Save the 16-byte event slot direct page.
82:8013   8   8   SEP #$20
82:8015   8   8   REP #$10          ; Widen the index registers. The byte selector in Y is already zero-extended.
82:8017   8  16   STZ $0002         ; Clear the low displacement byte.
82:801A   8  16   STZ $0003         ; Clear the high displacement byte.
82:801D   8  16   PEA $0000
82:8020   8  16   PLD               ; Use direct page zero for transfer scratch.
82:8021   8  16   LDA $8133,Y       ; Read the low address byte at DBR:$8133 + Y. The event supplies offsets $A6 through $B6 by twos.
82:8024   8  16   STA $10           ; Store the low byte in scratch.
82:8026   8  16   LDA $8134,Y       ; Read the adjacent high byte for the same directory word.
82:8029   8  16   STA $11           ; Complete the in-bank descriptor address.
82:802B   8  16   LDA #$85
82:802D   8  16   STA $16           ; Install bank $85 for the separate source data pointer.
82:802F   8  16   STZ $01           ; Zero the high byte of the transfer count.
```

### 82:8031

Read the current descriptor count or terminator.

```asm
; Source    M   X   Instruction       Interpretation
82:8031   8  16   SEP #$30          ; Normalize both widths on initial entry and after a word copy.
82:8033   8   8   LDY #$00
82:8035   8   8   LDA ($10),Y       ; Read the first descriptor byte through the data-bank pointer.
82:8037   8   8   BEQ $82:8067      ; The zero byte at offset four of each checked list ends this request.
82:8039   8   8   STA $00           ; For these nine rows the count is sixteen words.
82:803B   8   8   INY               ; Point Y to the source word address at row offset one.
```

### 82:803C

Copy one descriptor into shadow indices 80 through 95.

```asm
; Source    M   X   Instruction       Interpretation
82:803C   8   8   REP #$31          ; Widen A, X and Y and clear carry.
82:803E  16  16   LDA ($10),Y       ; Fetch the source address within bank $85.
82:8040  16  16   STA $14           ; Complete the long source pointer in scratch.
82:8042  16  16   INY
82:8043  16  16   INY
82:8044  16  16   LDA ($10),Y       ; Read the destination index plus the following byte, then mask down to the index.
82:8046  16  16   AND #$00FF
82:8049  16  16   ASL A             ; Turn index $50 into byte displacement $A0.
82:804A  16  16   CLC
82:804B  16  16   ADC $02           ; The ordinary entry adds zero here and leaves carry clear for the next ADC.
82:804D  16  16   TAX               ; X indexes the destination buffer in bytes.
82:804E  16  16   LDA $10
82:8050  16  16   ADC #$0004        ; Advance the descriptor pointer by the four-byte row size.
82:8053  16  16   STA $10           ; Save the updated address, now pointing to the terminator for each selected list.
82:8055  16  16   LDY #$0000        ; Begin reading at source byte zero.
82:8058  16  16   LDA [$14],Y       ; Read one source word by long indirect addressing.
82:805A  16  16   STA $0300,X       ; Write to $03A0 through $03BF across sixteen iterations, replacing the same range each time this event advances.
82:805D  16  16   INY
82:805E  16  16   INY               ; Source index moves by two bytes per word.
82:805F  16  16   INX
82:8060  16  16   INX               ; Destination index advances by the same amount.
82:8061  16  16   DEC $00           ; Count down the word total.
82:8063  16  16   BNE $82:8058      ; Repeat until all sixteen words have been written.
82:8065  16  16   BRA $82:8031      ; Read the next count, which is zero for the nine verified selectors.
```

### 82:8067

Finish the request and restore the event context.

```asm
; Source    M   X   Instruction       Interpretation
82:8067   8   8   LDA #$01
82:8069   8   8   STA $A1           ; Set scratch-page byte $A1 to one after the list terminates.
82:806B   8   8   PLD               ; Restore the event direct page before its two selector increments.
82:806C   8   8   PLP               ; Restore the calling processor status, including byte widths.
```

### 82:806D

Return after the terminating byte.

```asm
; Source    M   X   Instruction       Interpretation
82:806D   8   8   RTL               ; The event resumes at $82:FF92 with its original direct page.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-level-animation.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/LevelWriter.Animations.cs`
- `ROMExporter/NativePalettePrograms.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `XSharpShared/Engine/Levels/PaletteAnimationData.cs`
- `XSharp.Tests/NativeLevelAnimationTests.cs`
- `XSharp.Tests/PaletteAnimationEntityTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`

## Open questions

- The native type 2 loops scan sixteen 16-byte slots from $1D08 up to $1E08 exclusive. $80:D2A0 selects the nonzero-status loop when $1F18 is zero, or the bit-7-only loop otherwise. The stage record and camera-column spawn policy are confirmed. The exact admission tick, the status assigned to this particular slot and behavior under slot exhaustion were not traced.
- AdvanceHorizontal compares an integer offset against a wide product. Native code tests the sign of the word difference, then the sign of a byte subtraction. For an artificial armed step 1 and offset 16512, the quotient is 129 and the byte result $80 waits while the managed threshold would pass. This arithmetic distinction is outside the reviewed stage progression. No reachable discrepancy was established.
- The data-bank interpretation uses $86, consistent with the local program reader and the nine checked directory entries. The incoming bank was not traced through every call. Only CPU writes to the palette shadow were checked. Competing writes, transfer timing, display and live gameplay remain unverified.
