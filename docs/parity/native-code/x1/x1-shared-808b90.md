# X1 — VRAM initialization at $80:8B90 and the two destination selectors

X1 USA 1.0 uses a short in-bank service with byte registers. X indexes the high address byte in DBR $86. X=0 initializes VRAM words $1000-$10FF and X=1 selects $0000-$00FF. With normal port access, each call writes 256 words through $2118/$2119 in sixteen groups of two eight-word runs. Fifteen adjacent pairs reload X between calls. Setup at $991B additionally repeats selector one after yielding. The retry and transition handlers test their own RAM flags and consume the VRAM side effect. The XSharp loader has a corresponding 512-byte initialization at its normalized offset zero.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page D | +$02 | 1 | Disposable copy of the current ordinal, shifted right twice per pair. Zero on exit. The wrapper forces D=0. Direct calls use the existing D. | `80:8BA1`, `80:8BA7`, `80:8BAF` |
| Direct page D | +$00 | 1 | Separate scratch for brightness decrement or packed progress bits. The VRAM service itself uses only D+$02. | `80:89A3`, `80:89A8`, `80:A001`, `80:A005`, `80:A00E`, `80:A014` |
| Direct page D | +$B3 | 1 | Display shadow. The low nibble controls the countdown and the final stored value sets bit 7. | `80:899D`, `80:89A5`, `80:89AE`, `80:89B8` |
| Direct page D | +$D2 | 1 | Outer mode, an even byte offset into the $80:9544 program-bank word table. | `80:953F`, `80:996F`, `80:9B5E`, `80:9B7F`, `80:9C0E`, `80:9C9C`, `80:9DAD` |
| Direct page D | +$D3 | 1 | Inner byte offset into $80:958E in mode two and $80:997B in mode four. | `80:9589`, `80:9976`, `80:9B60`, `80:9B9E`, `80:9CA0` |
| Direct page D | +$D4 | 1 | First-visit latch in stage offset zero. At offset $0A the same byte is an even offset into $80:9BA8. | `80:9989`, `80:998D`, `80:9BA3`, `80:9BB7`, `80:9BC9` |
| Direct page D | +$D7 | 1 | Transition countdown, decremented once per substate-two visit. | `80:9BC0`, `80:9BC3`, `80:9BCD` |
| Direct page D | +$D7 | 2 | Coordinate goal when the stage offset is zero. This path uses the adjacent high byte. | `80:99C4`, `80:99E2`, `80:99ED` |
| Selector bytes in data bank $86 | $812F + X | 1 | Unsigned high byte of the VRAM word address. The read uses a one-byte stride. The two observed selector values map to $10 and $00. The code bank at $80:812F has different data. | `80:801E`, `80:8B98` |
| I/O window in DBR $86 | +$2115 | 1 | VMAIN is overwritten with $80. The hardware increments VMADD by one word on access to $2119. | `80:8B92` |
| I/O window in DBR $86 | +$2116 | 2 | VMADDL and VMADDH are written separately. Starting words are $1000 or zero. Normal sequential advancement leaves $1100 or $0100 after 256 stores. | `80:8B95`, `80:8B9B`, `80:8BB9` |
| I/O window in DBR $86 | +$2118 | 2 | Low and high VRAM data ports. M16 issues two bus writes per STA, 512 data bytes per call. The service never requests DMA. | `80:8BB7`, `80:8BB9`, `80:8BBF` |
| I/O window in DBR $86 | +$420C | 1 | HDMA enable mask cleared independently by the following helper. | `80:8BE0` |
| Low WRAM mirror | +$0AA1 | 1 | First of seven cleared bytes with stride seven, ending at $0ACB before the HDMA mask is reset. | `80:8BCB`, `80:8BCE`, `80:8BD1`, `80:8BD4`, `80:8BD7`, `80:8BDA`, `80:8BDD` |
| Low WRAM mirror | +$1F0B | 1 | Zero postpones the remaining-life decision at stage offset six. | `80:9B45`, `80:9B48` |
| Low WRAM mirror | +$1F23 | 1 | Bit 7 gates entry to the transition decision at offset eight. | `80:9B8C`, `80:9B8F` |
| Low WRAM mirror | +$1F7A | 1 | Stage number used to form the later load index. Value nine is stored before the second transition pair. | `80:9952`, `80:9C24`, `80:9C53`, `80:9C97` |
| Low WRAM mirror | +$1F7B | 1 | Value four redirects the complete-progress path to mode two. | `80:9BFF`, `80:9C13` |
| Low WRAM mirror | +$1F7C | 1 | Bit 6 rejects a repeated transition pair and is latched before the calls on first use. | `80:9C1D`, `80:9C29` |
| Low WRAM mirror | +$1F80 | 1 | Remaining life stock. A nonzero byte is consumed before a retry. The alternate mode writes two. | `80:9B54`, `80:9B59`, `80:9DAA` |
| Low WRAM mirror | +$1F82 | 1 | Stage setup flag checked after the first pair. Zero allows $DB70. | `80:99AF`, `80:99BC`, `80:9BB2`, `80:9D70` |
| Low WRAM mirror | +$1F88 | 1 | First of eight tested bytes at stride two. Each bit 6 contributes one bit to the $A001 result. | `80:A003`, `80:A007`, `80:A010`, `80:A011` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8004` | `07 80 80` | encoded | `80:8007` | `00:8003` | Reset continues at the high-bank mirror. Operand includes the program bank. |
| `80:9546` | `79 95` | `80` | `80:9579` | `80:9541` | Mode $02 selects setup. Word in program bank $80. |
| `80:9548` | `76 99` | `80` | `80:9976` | `80:9541` | Mode $04 selects the stage table. Word in program bank $80. |
| `80:954E` | `6A 9D` | `80` | `80:9D6A` | `80:9541` | Mode $0A selects the exhausted-stock route. Word in program bank $80. |
| `80:95A4` | `1B 99` | `80` | `80:991B` | `80:958B` | Setup offset $16 performs a pair and an extra selector-one pass. Word in program bank $80. |
| `80:997B` | `89 99` | `80` | `80:9989` | `80:9978` | Stage offset zero checks the first-visit latch. Word in program bank $80. |
| `80:9981` | `39 9B` | `80` | `80:9B39` | `80:9978` | Stage offset six checks the exit and stock bytes. Word in program bank $80. |
| `80:9983` | `86 9B` | `80` | `80:9B86` | `80:9978` | Stage offset eight checks the transition flag. Word in program bank $80. |
| `80:9985` | `A3 9B` | `80` | `80:9BA3` | `80:9978` | Stage offset $0A dispatches by D+$D4. Word in program bank $80. |
| `80:9987` | `4C 9D` | `80` | `80:9D4C` | `80:9978` | Stage offset $0C ends at $A520 after cleanup. Word in program bank $80. |
| `80:9BA8` | `B2 9B` | `80` | `80:9BB2` | `80:9BA5` | Substate zero starts the countdown. Word in program bank $80. |
| `80:9BAA` | `C3 9B` | `80` | `80:9BC3` | `80:9BA5` | Substate two calls the pair at expiry. Word in program bank $80. |
| `80:931B` | `2B 93` | `80` | `80:932B` | `80:9316` | Offset two starts directly at the X=0 load. Word in program bank $80. |
| `80:853F` | `11 80 82` | encoded | `82:8011` | `80:853E` | The three-byte operand includes the target bank. Setup request with Y reloaded by this caller. |
| `80:8545` | `90 8B` | `80` | `80:8B90` | `80:8544` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:854A` | `90 8B` | `80` | `80:8B90` | `80:8549` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:85CD` | `90 8B` | `80` | `80:8B90` | `80:85CC` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:85D2` | `90 8B` | `80` | `80:8B90` | `80:85D1` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:89BB` | `00 81` | `80` | `80:8100` | `80:89BA` | Return through the scheduler. |
| `80:8A4D` | `00 81` | `80` | `80:8100` | `80:8A4C` | Return through the scheduler. |
| `80:8B8C` | `90 8B` | `80` | `80:8B90` | `80:8B8B` | The wrapper passes through incoming X with D=0. Short call retains PBR $80. |
| `80:8C9B` | `90 8B` | `80` | `80:8B90` | `80:8C9A` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:8CA0` | `90 8B` | `80` | `80:8B90` | `80:8C9F` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:9094` | `90 8B` | `80` | `80:8B90` | `80:9093` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:9099` | `90 8B` | `80` | `80:8B90` | `80:9098` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:91C9` | `90 8B` | `80` | `80:8B90` | `80:91C8` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:91CE` | `90 8B` | `80` | `80:8B90` | `80:91CD` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:932E` | `90 8B` | `80` | `80:8B90` | `80:932D` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:9333` | `90 8B` | `80` | `80:8B90` | `80:9332` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:952C` | `90 8B` | `80` | `80:8B90` | `80:952B` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:9531` | `90 8B` | `80` | `80:8B90` | `80:9530` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:95D1` | `90 8B` | `80` | `80:8B90` | `80:95D0` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:95D6` | `90 8B` | `80` | `80:8B90` | `80:95D5` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:95DB` | `11 80 82` | encoded | `82:8011` | `80:95DA` | The three-byte operand includes the target bank. Setup request with Y reloaded by this caller. |
| `80:9929` | `90 8B` | `80` | `80:8B90` | `80:9928` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:992E` | `90 8B` | `80` | `80:8B90` | `80:992D` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:9934` | `55 DB` | `80` | `80:DB55` | `80:9933` | Independent low-WRAM reset with DBR restoration. |
| `80:9937` | `CB 8B` | `80` | `80:8BCB` | `80:9936` | Independent HDMA shutdown. |
| `80:993A` | `45 8A` | `80` | `80:8A45` | `80:9939` | Subsequent cleanup and scheduler transfer. |
| `80:993F` | `11 80 82` | encoded | `82:8011` | `80:993E` | The three-byte operand includes the target bank. Setup request with Y reloaded by this caller. |
| `80:9943` | `00 81` | `80` | `80:8100` | `80:9942` | Return through the scheduler. |
| `80:9948` | `90 8B` | `80` | `80:8B90` | `80:9947` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:9992` | `90 8B` | `80` | `80:8B90` | `80:9991` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:9997` | `90 8B` | `80` | `80:8B90` | `80:9996` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:99FD` | `89 E6 80` | encoded | `80:E689` | `80:99FC` | The three-byte operand includes the target bank. Temporary D=$0BA8 for this call only. |
| `80:9B65` | `95 89` | `80` | `80:8995` | `80:9B64` | Brightness transition ending at the scheduler. |
| `80:9B6A` | `90 8B` | `80` | `80:8B90` | `80:9B69` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:9B6F` | `90 8B` | `80` | `80:8B90` | `80:9B6E` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:9B7B` | `45 8A` | `80` | `80:8A45` | `80:9B7A` | Subsequent cleanup and scheduler transfer. |
| `80:9B99` | `16 80 80` | encoded | `80:8016` | `80:9B98` | The three-byte operand includes the target bank. Alternate startup entry reloads DBR. |
| `80:9BD8` | `90 8B` | `80` | `80:8B90` | `80:9BD7` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:9BDD` | `90 8B` | `80` | `80:8B90` | `80:9BDC` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:9C0A` | `01 A0` | `80` | `80:A001` | `80:9C09` | Collect eight progress bits. |
| `80:9C1B` | `8F 9C` | `80` | `80:9C8F` | `80:9C1A` | Redirect to mode $02, setup offset $16. |
| `80:9C32` | `90 8B` | `80` | `80:8B90` | `80:9C31` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:9C37` | `90 8B` | `80` | `80:8B90` | `80:9C36` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:9C3C` | `11 80 82` | encoded | `82:8011` | `80:9C3B` | The three-byte operand includes the target bank. Setup request with Y reloaded by this caller. |
| `80:9D52` | `90 8B` | `80` | `80:8B90` | `80:9D51` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:9D57` | `90 8B` | `80` | `80:8B90` | `80:9D56` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:9D83` | `00 80 82` | encoded | `82:8000` | `80:9D82` | The three-byte operand includes the target bank. Setup request with X and Y initialized independently. |
| `80:9D89` | `11 80 82` | encoded | `82:8011` | `80:9D88` | The three-byte operand includes the target bank. Setup request with Y reloaded by this caller. |
| `80:9D92` | `90 8B` | `80` | `80:8B90` | `80:9D91` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:9D97` | `90 8B` | `80` | `80:8B90` | `80:9D96` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |
| `80:9E06` | `90 8B` | `80` | `80:8B90` | `80:9E05` | X=0 selects VRAM words $1000-$10FF. Short call retains PBR $80. |
| `80:9FDF` | `90 8B` | `80` | `80:8B90` | `80:9FDE` | X=1 selects VRAM words $0000-$00FF. Short call retains PBR $80. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8003

Native reset uses a long jump from the low LoROM mirror. M and X stay byte-wide after the reset XCE.

```asm
; Source    M   X   Instruction       Interpretation
00:8003   8   8   JML $808007       ; The target bank is explicit. Later in-bank calls inherit PBR $80.
```

### 80:8007

Establish the startup data bank independently of the code bank.

```asm
; Source    M   X   Instruction       Interpretation
80:8007   8   8   STZ $4200
80:800A   8   8   STZ $420C
80:800D   8   8   STZ $420B
80:8010   8   8   LDA #$00
80:8012   8   8   STA $7EFFFF
80:8016   8   8   LDA #$01          ; The alternate long branch from $80:9B98 rejoins here.
80:8018   8   8   STA $420D
80:801B   8   8   LDA #$86          ; Load the data bank for absolute indexed reads.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; DBR becomes $86. The low WRAM and I/O windows are also accessible in this bank.
```

### 80:8B83

Exit of the preceding transfer routine, separate from both entry points below.

```asm
; Source    M   X   Instruction       Interpretation
80:8B83  16   8   SEP #$30          ; On the $8B40 branch, the preceding REP at $8B39 widened A and kept the byte index width. Force both widths to eight.
80:8B85   8   8   RTS               ; No fallthrough into the direct-page wrapper.
```

### 80:8B86

Long-return variant preserves the caller direct page and temporarily sets D to zero.

```asm
; Source    M   X   Instruction       Interpretation
80:8B86   8   8   PHD               ; Push the full D register. X is still the unsigned table index.
80:8B87   8   8   PEA $0000
80:8B8A   8   8   PLD               ; Pull the literal zero as D, making the working byte $00:0002.
80:8B8B   8   8   JSR $8B90         ; Enter the same short-return body. The wrapper sets neither widths nor DBR.
80:8B8E   8   8   PLD               ; Restoring D also sets N and Z from D. Carry from the final comparison survives.
80:8B8F   8   8   RTL               ; This path needs a long return frame. External use of this variant is unresolved.
```

### 80:8B90

Direct CPU writes to the VRAM data ports. The observed calls enter with M8 and X8, native mode, DBR $86 and a writable D+$02.

```asm
; Source    M   X   Instruction       Interpretation
80:8B90   8   8   LDA #$80          ; X selects the destination. Incoming accumulator, Y and carry are disposable.
80:8B92   8   8   STA $2115         ; VMAIN $80 selects a one-word step on the high-port access with no address translation.
80:8B95   8   8   STZ $2116         ; Only VMADDL is cleared in this width.
80:8B98   8   8   LDA $812F,X       ; Read one high address byte from $86:812F+X. X=0 gives $10 and X=1 gives $00. No bounds check.
80:8B9B   8   8   STA $2117         ; VMADD now points to word $1000 or $0000, equivalent to byte $2000 or $0000.
80:8B9E   8   8   LDA #$00          ; Count sixteen ordinals from zero.
80:8BA0   8   8   PHA               ; Save exactly one byte for the outer loop.
80:8BA1   8   8   STA $02           ; Make a shiftable copy. Four right shifts consume its low nibble.
80:8BA3   8   8   LDY #$02          ; Process two successive bit pairs per ordinal.
80:8BA5   8   8   LDA #$00
80:8BA7   8   8   LSR $02           ; Shift the first bit of this pair into carry.
80:8BA9   8   8   BCC $80:8BAC      ; A clear bit leaves A at zero. A set bit takes the decrement to $FF.
80:8BAB   8   8   DEC A
80:8BAC   8   8   XBA               ; Hold that first mask in the hidden accumulator byte.
80:8BAD   8   8   LDA #$00
80:8BAF   8   8   LSR $02           ; Extract the second bit. The second LDA has already discarded the previous hidden byte.
80:8BB1   8   8   BCC $80:8BB4      ; Again skip the decrement on zero carry.
80:8BB3   8   8   DEC A
80:8BB4   8   8   XBA               ; Restore the first mask to the low byte and place the second in the high byte.
80:8BB5   8   8   LDX #$07          ; The destination index is dead. Reuse X for eight iterations.
80:8BB7   8   8   REP #$20          ; Widen only A for each run of writes.
80:8BB9  16   8   STA $2118         ; Write both $2118 and $2119 in order. The latter advances the word address.
80:8BBC  16   8   DEX
80:8BBD  16   8   BPL $80:8BB9      ; Repeat for X=7 through 0. The final decrement leaves X=$FF.
80:8BBF  16   8   SEP #$20          ; Restore M8 before constructing the next pair or pulling the saved byte.
80:8BC1   8   8   DEY
80:8BC2   8   8   BNE $80:8BA5      ; Y=1 repeats with the remaining bits 2 and 3. Y=0 finishes this ordinal.
80:8BC4   8   8   PLA               ; Recover the ordinal in low A. B retains the last high mask.
80:8BC5   8   8   INC A
80:8BC6   8   8   CMP #$10
80:8BC8   8   8   BCC $80:8BA0      ; Unsigned comparison repeats until A reaches $10. Each ordinal issues sixteen word stores.
80:8BCA   8   8   RTS               ; Direct return leaves A=$10, B=$FF, X=$FF, Y=0, C=Z=1, N=0 and D+$02=0. V, D, DBR and stack depth are preserved. Both widths are eight.
```

### 80:8BCB

Separate HDMA shutdown reached by explicit caller instructions after the VRAM pass.

```asm
; Source    M   X   Instruction       Interpretation
80:8BCB   8   8   STZ $0AA1         ; Clear seven one-byte slots at stride seven, starting here.
80:8BCE   8   8   STZ $0AA8
80:8BD1   8   8   STZ $0AAF
80:8BD4   8   8   STZ $0AB6
80:8BD7   8   8   STZ $0ABD
80:8BDA   8   8   STZ $0AC4
80:8BDD   8   8   STZ $0ACB         ; The seventh slot is $0ACB.
80:8BE0   8   8   STZ $420C         ; Disable all channels in HDMAEN. The preceding RTS keeps this out of the $8B90 contract.
80:8BE3   8   8   RTS
```

### 80:8995

Transition prelude used before several pairs. Inspect the brightness shadow in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
80:8995   8   8   SEP #$10          ; Force byte indices before loading X=2 and Y=1.
80:8997   8   8   LDX #$02
80:8999   8   8   LDY #$01
80:899B   8   8   SEP #$30          ; Force both widths to eight at the loop head.
80:899D   8   8   LDA $B3
80:899F   8   8   AND #$0F
80:89A1   8   8   BEQ $80:89B6      ; Exit when the low nibble is zero.
80:89A3   8   8   STY $00           ; Use a separate scratch byte for the decrement amount.
80:89A5   8   8   LDA $B3
80:89A7   8   8   SEC
80:89A8   8   8   SBC $00
80:89AA   8   8   BPL $80:89AE      ; Keep a nonnegative result or clamp a negative result to zero.
80:89AC   8   8   LDA #$00
80:89AE   8   8   STA $B3           ; Update the shadow before handing the delay count in X to the scheduler via A.
80:89B0   8   8   TXA
80:89B1   8   8   JSR $810C
80:89B4   8   8   BRA $80:899B      ; Recheck the low nibble on resumption.
```

### 80:89B6

Blanking request before selected reset sequences.

```asm
; Source    M   X   Instruction       Interpretation
80:89B6   8   8   LDA #$80
80:89B8   8   8   STA $B3           ; Set bit 7 in the display shadow. Hardware acceptance is unobserved.
80:89BA   8   8   JMP $8100         ; Tail into the scheduler. The following selector loads use byte indices.
```

### 80:8A45

Cleanup variant used by both short calls and tail jumps after setup.

```asm
; Source    M   X   Instruction       Interpretation
80:8A45   8   8   JSR $8A4F         ; Starts a separate buffer cleanup.
80:8A48   8   8   LDA #$07
80:8A4A   8   8   TSB $A2           ; Set the low three bits of D+$A2.
80:8A4C   8   8   JMP $8100         ; The scheduler receives the existing return frame.
```

### 80:DB55

Separate low-WRAM reset, often between $891B and $8BCB.

```asm
; Source    M   X   Instruction       Interpretation
80:DB55   8   8   PHB               ; Save DBR and then status.
80:DB56   8   8   PHP
80:DB57   8   8   SEP #$30
80:DB59   8   8   LDA #$00
80:DB5B   8   8   PHA
80:DB5C   8   8   PLB               ; DBR is temporarily zero.
80:DB5D   8   8   REP #$30          ; Use 16-bit accumulator and indices for the word loop.
80:DB5F  16  16   LDX #$0BA8
80:DB62  16  16   LDY #$09D1
80:DB65  16  16   STZ $0000,X       ; Zero $09D1 words, starting at $00:0BA8.
80:DB68  16  16   INX
80:DB69  16  16   INX
80:DB6A  16  16   DEY
80:DB6B  16  16   BNE $80:DB65      ; Advance two bytes per word through $00:1F49 inclusive.
80:DB6D  16  16   PLP               ; Restore saved widths. The shown setup paths entered with M8 and X8.
```

### 80:DB6E

Return to the setup path with its original data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:DB6E   8   8   PLB               ; Restore DBR and set N/Z from that bank. X and Y are disposable.
80:DB6F   8   8   RTS
```

### 80:953F

Mode dispatch with byte indices and program-bank word pointers.

```asm
; Source    M   X   Instruction       Interpretation
80:953F   8   8   LDX $D2           ; Use D+$D2 as a byte offset, already scaled by two.
80:9541   8   8   JMP ($9544,X)     ; The setup, stage and exhausted-life routes selected below have offsets $02, $04 and $0A.
```

### 80:9579

Setup route reestablishes M8 before its inner dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:9579   8   8   REP #$20          ; Widen A only for two pairs of coordinate words.
80:957B  16   8   LDA $1E50
80:957E  16   8   STA $1E6C
80:9581  16   8   LDA $1E90
80:9584  16   8   STA $1EAC
80:9587  16   8   SEP #$20          ; Return to M8 with X still byte-wide.
80:9589   8   8   LDX $D3
80:958B   8   8   JMP ($958E,X)     ; D+$D3=$16 reads the last of twelve consecutive words at $80:958E.
```

### 80:991B

Setup state $16 requests both destinations, then explicitly repeats selector one after a scheduler call.

```asm
; Source    M   X   Instruction       Interpretation
80:991B   8   8   LDA #$09
80:991D   8   8   STA $2105         ; Write $09 to BGMODE.
80:9920   8   8   LDA #$01
80:9922   8   8   STA $7EFFC6       ; Store the setup flag at its explicit long address.
80:9926   8   8   LDX #$00          ; First selector, X=0.
80:9928   8   8   JSR $8B90
80:992B   8   8   LDX #$01          ; Reload X=1 because the first call depleted the index counter.
80:992D   8   8   JSR $8B90
80:9930   8   8   JSR $891B         ; Proceed directly to display setup without a return-code test.
80:9933   8   8   JSR $DB55         ; The later WRAM clear has its own bank switch.
80:9936   8   8   JSR $8BCB         ; HDMA shutdown is another independent call.
80:9939   8   8   JSR $8A45
80:993C   8   8   LDY #$12
80:993E   8   8   JSL $828011       ; The operand explicitly includes bank $82.
80:9942   8   8   JSR $8100         ; Yield before repeating only the lower VRAM window.
80:9945   8   8   LDX #$01          ; Select one again even though setup already ran both passes.
80:9947   8   8   JSR $8B90
80:994A   8   8   LDY #$20          ; Set Y independently for the following loader.
80:994C   8   8   JSR $B301
80:994F   8   8   JSR $8100
80:9952   8   8   LDA $1F7A         ; Form the next Y value as 2 * stage + 4.
80:9955   8   8   ASL A
80:9956   8   8   CLC
80:9957   8   8   ADC #$04
80:9959   8   8   TAY
80:995A   8   8   JSR $B301
80:995D   8   8   STZ $1F81
80:9960   8   8   LDA $1F7F
80:9963   8   8   BEQ $80:996A      ; Keep $1F81 clear when $1F7F is zero. Otherwise set it to three.
80:9965   8   8   LDA #$03
80:9967   8   8   STA $1F81
80:996A   8   8   JSR $9F0F
80:996D   8   8   LDA #$04
80:996F   8   8   STA $D2           ; Select the stage route and clear its nested states.
80:9971   8   8   STZ $D3
80:9973   8   8   STZ $D4
80:9975   8   8   RTS
```

### 80:9976

Stage route uses a second D+$D3 word table.

```asm
; Source    M   X   Instruction       Interpretation
80:9976   8   8   LDX $D3
80:9978   8   8   JMP ($997B,X)     ; Even offsets $00 through $0C select seven consecutive handlers. The individual $8B90 selectors are immediate operands within those handlers.
```

### 80:9989

First pass through stage setup. A nonzero D+$D4 skips both VRAM writes.

```asm
; Source    M   X   Instruction       Interpretation
80:9989   8   8   LDX $D4
80:998B   8   8   BNE $80:99D7      ; Go directly to the coordinate update on subsequent visits.
80:998D   8   8   INC $D4           ; Advance the latch before either call.
80:998F   8   8   LDX #$00          ; Issue X=0 first.
80:9991   8   8   JSR $8B90
80:9994   8   8   LDX #$01          ; Reissue X=1 before selecting a separate load with Y=$20.
80:9996   8   8   JSR $8B90
80:9999   8   8   LDY #$20
80:999B   8   8   JSR $B301         ; No branch uses the carry or zero returned by $8B90.
80:999E   8   8   JSR $8A45
80:99A1   8   8   JSR $8100
80:99A4   8   8   LDA #$00
80:99A6   8   8   STA $7F8400
80:99AA   8   8   LDY #$2A
80:99AC   8   8   JSR $B301
80:99AF   8   8   LDA $1F82
80:99B2   8   8   BNE $80:99B7      ; When $1F82 is set, bypass $DB70. Both VRAM passes already ran.
80:99B4   8   8   JSR $DB70
80:99B7   8   8   JSR $9DB4
80:99BA   8   8   LDA #$01
80:99BC   8   8   STA $1F82         ; Latch the setup visit.
80:99BF   8   8   REP #$20          ; Widen A for the coordinate updates.
80:99C1  16   8   LDA $1E50
80:99C4  16   8   STA $D7           ; D+$D7 stores a word on this path.
80:99C6  16   8   SEC
80:99C7  16   8   SBC #$0100
80:99CA  16   8   STA $1E50
80:99CD  16   8   SEC
80:99CE  16   8   SBC #$0020
80:99D1  16   8   STA $1E6C
80:99D4  16   8   SEP #$20          ; Leave both widths at eight.
80:99D6   8   8   RTS
```

### 80:99D7

Repeat path from $998B bypasses initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:99D7   8   8   REP #$21          ; Clear carry and widen A.
80:99D9  16   8   LDA $1E50
80:99DC  16   8   ADC #$0020
80:99DF  16   8   STA $1E50
80:99E2  16   8   CMP $D7           ; Compare the updated word with the stored goal.
80:99E4  16   8   BEQ $80:99E8      ; Equality shares the same tail as the negative comparison.
80:99E6  16   8   BPL $80:99ED      ; A nonnegative, unequal subtraction diverts to $99ED with M16.
80:99E8  16   8   SEP #$20          ; Restore the byte accumulator on this tail.
80:99EA   8   8   JMP $DC4C
```

### 80:99ED

Overshoot path restores the target and advances the stage state.

```asm
; Source    M   X   Instruction       Interpretation
80:99ED  16   8   LDA $D7
80:99EF  16   8   STA $1E50         ; Use the stored target for both coordinates.
80:99F2  16   8   STA $1E6C
80:99F5  16   8   SEP #$20          ; Restore M8 before the direct-page swap.
80:99F7   8   8   PHD
80:99F8   8   8   PEA $0BA8
80:99FB   8   8   PLD
80:99FC   8   8   JSL $80E689       ; Call with D=$0BA8. This direct-page change occurs after the earlier $8B90 passes.
80:9A00   8   8   PLD               ; Recover the original D before updating D+$D3.
80:9A01   8   8   LDA #$02
80:9A03   8   8   STA $D3           ; Advance to offset two and reset the latch.
80:9A05   8   8   STZ $D4
```

### 80:9B39

Stage offset $06 tests completion and available lives before the two calls.

```asm
; Source    M   X   Instruction       Interpretation
80:9B39   8   8   INC $0B9C
80:9B3C   8   8   JSR $D203
80:9B3F   8   8   JSR $DC4C
80:9B42   8   8   JSR $D585
80:9B45   8   8   LDA $1F0B
80:9B48   8   8   BEQ $80:9B85      ; Return at $9B85 until $1F0B becomes nonzero.
80:9B4A   8   8   LDY #$04
80:9B4C   8   8   JSR $8873
80:9B4F   8   8   LDA #$F1
80:9B51   8   8   JSR $888B
80:9B54   8   8   LDA $1F80
80:9B57   8   8   BEQ $80:9B7D      ; A zero stock skips this pair and selects mode $0A instead.
80:9B59   8   8   DEC $1F80         ; Consume one remaining life.
80:9B5C   8   8   LDA #$04
80:9B5E   8   8   STA $D2           ; Set mode $04 with both nested offsets zero.
80:9B60   8   8   STZ $D3
80:9B62   8   8   STZ $D4
80:9B64   8   8   JSR $8995         ; Finish the brightness transition first.
80:9B67   8   8   LDX #$00          ; Initialize the higher word range first.
80:9B69   8   8   JSR $8B90
80:9B6C   8   8   LDX #$01          ; Immediately select the lower word range.
80:9B6E   8   8   JSR $8B90
80:9B71   8   8   JSR $891B         ; No test of returned registers precedes display reset.
80:9B74   8   8   JSR $DB55
80:9B77   8   8   JSR $8BCB
80:9B7A   8   8   JMP $8A45         ; Tail into the same cleanup that other paths call with JSR.
```

### 80:9B7D

Exhausted stock and early-return join.

```asm
; Source    M   X   Instruction       Interpretation
80:9B7D   8   8   LDA #$0A
80:9B7F   8   8   STA $D2           ; Schedule mode $0A, which later reaches the pair at $9D91 and $9D96.
80:9B81   8   8   STZ $D3
80:9B83   8   8   STZ $D4
80:9B85   8   8   RTS               ; Both branches return with M8 and X8.
```

### 80:9B86

Stage offset $08 gates the next transition.

```asm
; Source    M   X   Instruction       Interpretation
80:9B86   8   8   JSR $D203
80:9B89   8   8   JSR $D585
80:9B8C   8   8   LDA $1F23
80:9B8F   8   8   BPL $80:9BA2      ; Bit 7 clear skips both follow-up routes.
80:9B91   8   8   LDA $213F
80:9B94   8   8   BIT #$10
80:9B96   8   8   BEQ $80:9B9C      ; Bit 4 of $213F clear selects the transition. A set bit takes the long startup jump.
80:9B98   8   8   JML $808016       ; Bank $80 is part of this jump operand.
```

### 80:9B9C

Select transition substate zero.

```asm
; Source    M   X   Instruction       Interpretation
80:9B9C   8   8   LDA #$0A
80:9B9E   8   8   STA $D3           ; Choose stage offset $0A while preserving D+$D2=$04.
80:9BA0   8   8   STZ $D4
80:9BA2   8   8   RTS
```

### 80:9BA3

Transition dispatch within stage offset $0A.

```asm
; Source    M   X   Instruction       Interpretation
80:9BA3   8   8   LDX $D4
80:9BA5   8   8   JMP ($9BA8,X)     ; Use D+$D4 as the byte offset in the five-word table at $80:9BA8.
```

### 80:9BB2

Substate zero arms a byte countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:9BB2   8   8   STZ $1F82
80:9BB5   8   8   LDA #$02
80:9BB7   8   8   STA $D4           ; Select offset two for the next visit.
80:9BB9   8   8   LDY #$02
80:9BBB   8   8   JSR $8873
80:9BBE   8   8   LDA #$3C
80:9BC0   8   8   STA $D7           ; Load $3C. Count dispatches separately from hardware frames.
80:9BC2   8   8   RTS
```

### 80:9BC3

Transition substate two performs one pair on expiry and then evaluates progression.

```asm
; Source    M   X   Instruction       Interpretation
80:9BC3   8   8   DEC $D7
80:9BC5   8   8   BNE $80:9BC2      ; A nonzero decremented count returns immediately via $9BC2.
80:9BC7   8   8   LDA #$04
80:9BC9   8   8   STA $D4           ; Move to offset four before the reset sequence.
80:9BCB   8   8   LDA #$3C
80:9BCD   8   8   STA $D7
80:9BCF   8   8   JSR $8995         ; Run the brightness transition.
80:9BD2   8   8   STZ $0BA1
80:9BD5   8   8   LDX #$00          ; Select X=0 for the first pass.
80:9BD7   8   8   JSR $8B90
80:9BDA   8   8   LDX #$01          ; Select X=1 for the second.
80:9BDC   8   8   JSR $8B90
80:9BDF   8   8   JSR $891B         ; Begin display, low-WRAM and HDMA cleanup.
80:9BE2   8   8   JSR $DB55
80:9BE5   8   8   JSR $8BCB
80:9BE8   8   8   JSR $8A45
80:9BEB   8   8   LDA $1FA0
80:9BEE   8   8   BNE $80:9BF3      ; Skip $ABB0 when $1FA0 is nonzero.
80:9BF0   8   8   JSR $ABB0
80:9BF3   8   8   JSR $891B         ; Repeat cleanup from $891B. This repeat omits $8B90.
80:9BF6   8   8   JSR $DB55
80:9BF9   8   8   JSR $8BCB
80:9BFC   8   8   JSR $8A45
80:9BFF   8   8   LDA $1F7B
80:9C02   8   8   CMP #$04
80:9C04   8   8   BEQ $80:9C09      ; Skip $EFD4 when $1F7B equals four.
80:9C06   8   8   JSR $EFD4
80:9C09   8   8   JSR $A001         ; Use flags from the separate eight-record test.
80:9C0C   8   8   BEQ $80:9C13      ; Only a complete result advances to $9C13. The earlier $8B90 flags are dead.
80:9C0E   8   8   STZ $D2           ; Clear both mode offsets and return on incomplete progress or a later bit-6 rejection.
80:9C10   8   8   STZ $D3
80:9C12   8   8   RTS
```

### 80:A001

Progress predicate used at $9C09.

```asm
; Source    M   X   Instruction       Interpretation
80:A001   8   8   STZ $00
80:A003   8   8   LDX #$0E          ; Begin at byte offset $0E of eight records with stride two.
80:A005   8   8   ASL $00
80:A007   8   8   BIT $1F88,X       ; BIT transfers source bit 6 into V.
80:A00A   8   8   BVC $80:A010      ; A clear source bit leaves the new low bit zero.
80:A00C   8   8   LDA #$01
80:A00E   8   8   TSB $00           ; Set bit zero of the accumulator in scratch RAM.
80:A010   8   8   DEX
80:A011   8   8   DEX
80:A012   8   8   BPL $80:A005      ; Test offsets $0E, $0C down to $00.
80:A014   8   8   LDA $00
80:A016   8   8   CMP #$FF          ; Return Z set only when all eight source bits were set.
80:A018   8   8   RTS
```

### 80:9C13

Split the complete-progress path.

```asm
; Source    M   X   Instruction       Interpretation
80:9C13   8   8   LDA $1F7B
80:9C16   8   8   CMP #$04
80:9C18   8   8   BNE $80:9C1D      ; Values other than four take the bit gate for a second pair.
80:9C1A   8   8   JMP $9C8F         ; Exactly four redirects to setup via a mode change.
```

### 80:9C1D

Second pair gated on $1F7C bit 6 being clear.

```asm
; Source    M   X   Instruction       Interpretation
80:9C1D   8   8   BIT $1F7C
80:9C20   8   8   BVS $80:9C0E      ; Reject an already set bit by returning through $9C0E.
80:9C22   8   8   LDA #$09
80:9C24   8   8   STA $1F7A         ; Select stage value nine.
80:9C27   8   8   LDA #$40
80:9C29   8   8   TSB $1F7C         ; Latch bit 6 before requesting either pass.
80:9C2C   8   8   STZ $1F08         ; Clear the checkpoint byte.
80:9C2F   8   8   LDX #$00          ; Reinitialize the high word range.
80:9C31   8   8   JSR $8B90
80:9C34   8   8   LDX #$01          ; Reinitialize the low word range.
80:9C36   8   8   JSR $8B90
80:9C39   8   8   LDY #$12          ; Replace Y with $12 for the long call. No returned register is tested.
80:9C3B   8   8   JSL $828011
80:9C3F   8   8   LDY #$20
80:9C41   8   8   JSR $B301
80:9C44   8   8   JSR $891B         ; Run display reset after the additional load.
80:9C47   8   8   JSR $DB55
80:9C4A   8   8   JSR $8BCB
80:9C4D   8   8   JSR $8A45
80:9C50   8   8   JSR $8100
80:9C53   8   8   LDA $1F7A         ; Compute the stage-dependent load index again.
80:9C56   8   8   ASL A
80:9C57   8   8   CLC
80:9C58   8   8   ADC #$04
80:9C5A   8   8   TAY
80:9C5B   8   8   JSR $B301
80:9C5E   8   8   LDA #$03
80:9C60   8   8   STA $1F81         ; Set $1F81 to three before yielding.
80:9C63   8   8   JSR $8100
```

### 80:9C8F

The value-four route schedules the original setup handler.

```asm
; Source    M   X   Instruction       Interpretation
80:9C8F   8   8   JSR $A03E
80:9C92   8   8   LDA #$01
80:9C94   8   8   STA $1F7F
80:9C97   8   8   STZ $1F7A
80:9C9A   8   8   LDA #$02
80:9C9C   8   8   STA $D2           ; D+$D2=$02 selects $9579.
80:9C9E   8   8   LDA #$16
80:9CA0   8   8   STA $D3           ; D+$D3=$16 then selects $991B with the extra X=1 pass.
80:9CA2   8   8   RTS
```

### 80:9D4C

Stage offset $0C uses the same pair, then tails to a distinct target.

```asm
; Source    M   X   Instruction       Interpretation
80:9D4C   8   8   JSR $8995
80:9D4F   8   8   LDX #$00          ; Set X=0 after the brightness prelude.
80:9D51   8   8   JSR $8B90
80:9D54   8   8   LDX #$01          ; Reload X=1.
80:9D56   8   8   JSR $8B90
80:9D59   8   8   JSR $891B         ; Continue through the usual four cleanup calls.
80:9D5C   8   8   JSR $DB55
80:9D5F   8   8   JSR $8BCB
80:9D62   8   8   JSR $8A45
80:9D65   8   8   JMP $A520         ; Jump to $A520 with the caller return frame.
```

### 80:9D6A

Mode $0A places its pair after the initial display calls and scheduler yield.

```asm
; Source    M   X   Instruction       Interpretation
80:9D6A   8   8   JSR $8995
80:9D6D   8   8   STZ $0BA1
80:9D70   8   8   STZ $1F82         ; Clear the stage setup latch.
80:9D73   8   8   LDA #$17
80:9D75   8   8   STA $00C0
80:9D78   8   8   JSR $891B
80:9D7B   8   8   JSR $8BCB
80:9D7E   8   8   LDX #$10
80:9D80   8   8   LDY #$00
80:9D82   8   8   JSL $828000       ; This call explicitly targets $82:8000.
80:9D86   8   8   LDY #$12
80:9D88   8   8   JSL $828011       ; A second four-byte instruction targets $82:8011.
80:9D8C   8   8   JSR $8100
80:9D8F   8   8   LDX #$00          ; Initialize the higher window.
80:9D91   8   8   JSR $8B90
80:9D94   8   8   LDX #$01          ; Then initialize the lower window.
80:9D96   8   8   JSR $8B90
80:9D99   8   8   JSR $891B         ; Continue without testing carry.
80:9D9C   8   8   JSR $DB55
80:9D9F   8   8   JSR $8BCB
80:9DA2   8   8   JSR $8A45
80:9DA5   8   8   JSR $EFD4
80:9DA8   8   8   LDA #$02
80:9DAA   8   8   STA $1F80         ; Reset life stock to two before clearing all mode offsets.
80:9DAD   8   8   STZ $D2
80:9DAF   8   8   STZ $D3
80:9DB1   8   8   STZ $D4
80:9DB3   8   8   RTS
```

### 80:852C

First task registered by the startup scheduler. The same two selectors occur before stage dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:852C   8   8   LDY #$20
80:852E   8   8   JSR $B301
80:8531   8   8   JSR $8100
80:8534   8   8   LDY #$2C
80:8536   8   8   JSR $B301
80:8539   8   8   JSR $8100
80:853C   8   8   LDY #$5E
80:853E   8   8   JSL $828011       ; The preceding setup call includes its bank byte.
80:8542   8   8   LDX #$00          ; X=0 reaches the higher VRAM address.
80:8544   8   8   JSR $8B90
80:8547   8   8   LDX #$01          ; Reload X=1 for the lower address.
80:8549   8   8   JSR $8B90
80:854C   8   8   LDA #$17
80:854E   8   8   STA $C0           ; Replace the display shadow independently of the service flags.
80:8550   8   8   JSR $8A45
80:8553   8   8   JSR $8100
```

### 80:85BF

After the delay, both passes precede the cleanup at $8A45.

```asm
; Source    M   X   Instruction       Interpretation
80:85BF   8   8   JSR $8995
80:85C2   8   8   JSR $8879
80:85C5   8   8   LDA #$1E
80:85C7   8   8   JSR $810C
80:85CA   8   8   LDX #$00          ; Initialize selector zero.
80:85CC   8   8   JSR $8B90
80:85CF   8   8   LDX #$01          ; Reload selector one.
80:85D1   8   8   JSR $8B90
80:85D4   8   8   JSR $8A45
```

### 80:8C8D

Setup writes $02 to D+$39 and clears $0BA1 before the pair.

```asm
; Source    M   X   Instruction       Interpretation
80:8C8D   8   8   LDA #$02
80:8C8F   8   8   STA $39
80:8C91   8   8   STZ $0BA1
80:8C94   8   8   STZ $C3
80:8C96   8   8   STZ $C3
80:8C98   8   8   LDX #$00          ; Initialize selector zero.
80:8C9A   8   8   JSR $8B90
80:8C9D   8   8   LDX #$01          ; Reload selector one.
80:8C9F   8   8   JSR $8B90
80:8CA2   8   8   JSR $891B
80:8CA5   8   8   JSR $DB55
80:8CA8   8   8   JSR $8BCB
80:8CAB   8   8   JMP $8A45         ; Tail to cleanup after the HDMA reset.
```

### 80:907F

This path copies $7F:840C into $1F81 ahead of the same pair.

```asm
; Source    M   X   Instruction       Interpretation
80:907F   8   8   LDA #$0A
80:9081   8   8   STA $1F9A
80:9084   8   8   LDA #$00
80:9086   8   8   STA $7F8400
80:908A   8   8   LDA $7F840C
80:908E   8   8   STA $1F81
80:9091   8   8   LDX #$00          ; Initialize selector zero.
80:9093   8   8   JSR $8B90
80:9096   8   8   LDX #$01          ; Reload selector one.
80:9098   8   8   JSR $8B90
80:909B   8   8   JSR $891B
80:909E   8   8   JSR $DB55
80:90A1   8   8   JSR $8BCB
80:90A4   8   8   JMP $8A45         ; Jump to cleanup after both passes.
```

### 80:91B5

After the brightness call and a clear of $0BA1, initialize both windows.

```asm
; Source    M   X   Instruction       Interpretation
80:91B5   8   8   LDA #$02
80:91B7   8   8   STA $39
80:91B9   8   8   STZ $3C
80:91BB   8   8   LDA #$1E
80:91BD   8   8   JSR $814E
80:91C0   8   8   JSR $8995
80:91C3   8   8   STZ $0BA1
80:91C6   8   8   LDX #$00          ; Initialize selector zero.
80:91C8   8   8   JSR $8B90
80:91CB   8   8   LDX #$01          ; Reload selector one.
80:91CD   8   8   JSR $8B90
80:91D0   8   8   JSR $891B
80:91D3   8   8   JSR $DB55
80:91D6   8   8   JSR $8BCB
80:91D9   8   8   JSR $8A45
```

### 80:932B

The second $9319 dispatch slot enters directly at the first selector load.

```asm
; Source    M   X   Instruction       Interpretation
80:932B   8   8   LDX #$00          ; Initialize selector zero.
80:932D   8   8   JSR $8B90
80:9330   8   8   LDX #$01          ; Reload selector one.
80:9332   8   8   JSR $8B90
80:9335   8   8   JSR $891B
80:9338   8   8   JSR $DB55
80:933B   8   8   JSR $8BCB
80:933E   8   8   JSR $8A45
```

### 80:9519

After $9517 restores byte A, clear D+$D2 and D+$D3 before the pair.

```asm
; Source    M   X   Instruction       Interpretation
80:9519   8   8   JSR $9F01
80:951C   8   8   LDA #$40
80:951E   8   8   STA $1F98
80:9521   8   8   LDA #$02
80:9523   8   8   STA $D1
80:9525   8   8   STZ $D2
80:9527   8   8   STZ $D3
80:9529   8   8   LDX #$00          ; Initialize selector zero.
80:952B   8   8   JSR $8B90
80:952E   8   8   LDX #$01          ; Reload selector one.
80:9530   8   8   JSR $8B90
80:9533   8   8   JSR $891B
80:9536   8   8   JSR $DB55
80:9539   8   8   JSR $8BCB
80:953C   8   8   JMP $8A45         ; Tail into cleanup.
```

### 80:95CA

Advance D+$D3 to two before the pair. A long call follows the second pass.

```asm
; Source    M   X   Instruction       Interpretation
80:95CA   8   8   LDA #$02
80:95CC   8   8   STA $D3
80:95CE   8   8   LDX #$00          ; Initialize selector zero.
80:95D0   8   8   JSR $8B90
80:95D3   8   8   LDX #$01          ; Reload selector one.
80:95D5   8   8   JSR $8B90
80:95D8   8   8   LDY #$12
80:95DA   8   8   JSL $828011       ; Program bank $82 is encoded in this operand.
80:95DE   8   8   STZ $0300
80:95E1   8   8   STZ $0301
80:95E4   8   8   INC $00A1
80:95E7   8   8   JSR $891B
80:95EA   8   8   JSR $DB55
80:95ED   8   8   JSR $8BCB
80:95F0   8   8   JSR $8A45
```

### 80:9314

An additional indexed path into the service pair at $932B.

```asm
; Source    M   X   Instruction       Interpretation
80:9314   8   8   ASL A             ; Double the byte index and transfer it into X.
80:9315   8   8   TAX
80:9316   8   8   JMP ($9319,X)     ; Use the second word for byte offset two.
```

### 80:9E00

Isolated selector-zero call within the stage loader.

```asm
; Source    M   X   Instruction       Interpretation
80:9E00   8   8   JSR $BAD7
80:9E03   8   8   LDX #$00          ; Only the higher window is selected here.
80:9E05   8   8   JSR $8B90
80:9E08   8   8   JSR $8100         ; A yield immediately follows. There is no adjacent selector-one pass.
80:9E0B   8   8   JSR $E60D
```

### 80:9FDC

Isolated selector-one call before a distinct WRAM initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:9FDC   8   8   LDX #$01          ; Only the lower VRAM window is requested here.
80:9FDE   8   8   JSR $8B90
80:9FE1   8   8   REP #$30          ; The caller next widens both widths and reads a new value into A.
80:9FE3  16  16   LDA $0E
80:9FE5  16  16   STA $0302
80:9FE8  16  16   INC $00A1
80:9FEB  16  16   LDX #$07FE
80:9FEE  16  16   LDA #$2002
80:9FF1  16  16   STA $7FD000,X     ; Store to bank $7F independently of the VRAM ports.
80:9FF5  16  16   DEX
80:9FF6  16  16   DEX
80:9FF7  16  16   BPL $80:9FF1      ; Decrement by two and repeat through zero.
80:9FF9  16  16   SEP #$30          ; Restore both byte widths before the next call.
80:9FFB   8   8   LDY #$06
80:9FFD   8   8   JSR $8A87
80:A000   8   8   RTS
```

## Sources

- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `docs/parity/native-code/x1/x1-boot-scheduler.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`

## Open questions

- The existing MMXCore.vrambase declaration passed all 512 byte-position checks against the loop masks. LoadTilesAndPalettes copies it to host byte zero before the later loads. Using the word * 2 - $2000 address conversion, this covers selector zero. Selector one falls below that origin. BaseEngine level loading and PlayerX1Victory transitions do not establish both native passes or the extra setup repeat.
- The reviewed HunterBaseStudio Mmx1StagePreviewProvider starts with a zeroed buffer and its base compressed load starts at offset $0200. No corresponding initialization of the first $0200 bytes was identified there before subsequent transfers. Their final contents and any display effect remain untested.
- The 34 bank-$80 instructions include fifteen pairs, three isolated immediate selectors and one call inside $8B86. The wrapper has no confirmed external caller. Its expected byte widths and data bank follow from the inner service. Other data banks, out-of-range selectors and indirect entry paths remain unverified.
- The reset path establishes DBR $86 and the observed caller layouts require byte indices. No continuous execution trace was collected. The routine performs no display-state check, so access timing, interrupts, write acceptance and later overwrites remain runtime questions.
