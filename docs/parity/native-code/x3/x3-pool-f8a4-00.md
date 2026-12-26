# X3 — Auxiliary ID $00, attached quadrants and upward motion

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. $80DC56 dispatches a separate twelve-record pool via the $80F8A4 directory. Its first word leads to $80F8BA and a long call to $0183A0 with byte A and X. With a clear subtype sign, initialization promotes the header, anchors at signed offsets from the player and starts a 52-visit delay. Two subsequent sequence markers schedule release. Only odd values of $09CC attempt to submit the attached record. A set subtype sign instead selects two random initial coordinates, initial upward speed and immediate submission. In the moving route a failed visibility test schedules retirement during the next active visit, which still accelerates and attempts submission. A full queue leaves visibility marked, so it cannot by itself cause retirement.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Auxiliary record at D, $20-byte stride | +$00 | 1 | Activity byte. Ordinary walks accept any nonzero value. Alternate walks update negative values and only consider resubmission for positive values. Attached initialization sets bit 7. | `80:DC0E`, `80:DC2B`, `01:83B4`, `02:D92A` |
| Auxiliary record at D, $20-byte stride | +$01 | 1 | Outer even byte index. Zero initializes, two updates and four clears on the next active scan. Allocation requires the combined header and mode word to be zero. | `01:83A7`, `01:83B8`, `01:8417`, `01:8422`, `01:842F`, `01:8483`, `02:D878` |
| Auxiliary record at D, $20-byte stride | +$02 | 1 | Even substate on attached path. Starts at zero if properly reset. Initialization relies on prior clearing, so stale values would bypass the countdown. | `01:83D8`, `01:83F7`, `01:8404`, `02:D92C` |
| Auxiliary record at D, $20-byte stride | +$04 | 3 | X position, fraction then little-endian integer. Initialization on either route writes only integer bytes. Moving updates add signed velocity with carry. | `01:8459`, `01:84A8`, `02:D791`, `02:D795`, `02:D7A2` |
| Auxiliary record at D, $20-byte stride | +$07 | 3 | Y position with eight fractional bits. Positive Y velocity is subtracted, moving upward. | `01:8466`, `01:84BC`, `02:D7A7`, `02:D7AB`, `02:D7BE` |
| Auxiliary record at D, $20-byte stride | +$0A | 1 | Auxiliary ID shifted left once in byte A. ID zero selects $80F8A4. This ID is local to the twelve-record pool. | `80:DC52`, `80:DC54`, `80:DC56`, `04:D4E8` |
| Auxiliary record at D, $20-byte stride | +$0B | 1 | Route in bit 7. Attached low values select quadrant flags and offsets. Moving low seven bits choose a speed word and script index plus two. Neither route checks against four. | `01:83A0`, `01:83BE`, `01:843B`, `01:846E`, `01:848F` |
| Auxiliary record at D, $20-byte stride | +$0E | 1 | Gate result. Dispatcher removes bit 7, leaving bit 0 on a previous in-range result. The moving handler tests the entire remainder. Queue saturation leaves $81 despite dropping the write. | `80:DC50`, `01:847D`, `02:D633`, `02:D658`, `02:D65F`, `02:D694` |
| Auxiliary record at D, $20-byte stride | +$0F | 1 | Control status byte. A negative value triggers each marker transition before the next delay decrement. Also steers the indirect displacement on advance. | `01:83FE`, `01:8411`, `04:B95D`, `04:B9A4` |
| Auxiliary record at D, $20-byte stride | +$10 | 1 | Byte countdown. $34 decrements to zero on the 52nd phase-zero call. Phase two starts checking markers on the following visit. | `01:83CC`, `01:83F1`, `01:83F7` |
| Auxiliary record at D, $20-byte stride | +$11 | 1 | Flags $36 plus quadrant bits on attached initialization. Fixed $36 on moving initialization. | `01:83C5`, `01:8437` |
| Auxiliary record at D, $20-byte stride | +$12 | 1 | Queue-dispatch offset. Both paths select zero. | `01:83BA`, `01:8431`, `02:D663` |
| Auxiliary record at D, $20-byte stride | +$13 | 1 | Current delay byte. Decrement precedes test. If initially zero, 256 advance calls are needed to reach zero again. | `04:B94E`, `04:B950`, `04:B99E` |
| Auxiliary record at D, $20-byte stride | +$14 | 2 | Current control record offset. Selection uses three-byte directory then word offsets, subsequent advance uses fixed DBR $3F and increments by three before considering a displacement. | `04:B958`, `04:B961`, `04:B980`, `04:B994`, `04:B998` |
| Auxiliary record at D, $20-byte stride | +$16 | 1 | Directory selector $83 on both routes. This is an index into three-byte entries at $3F8000. | `01:83D0`, `01:846C`, `04:B96E`, `04:B97C` |
| Auxiliary record at D, $20-byte stride | +$17 | 1 | Third sequence byte with bit 7 forced on load. | `04:B9A9`, `04:B9AD` |
| Auxiliary record at D, $20-byte stride | +$18 | 1 | Cleared on both initialization paths. Its downstream meaning is unproven here. | `01:83BC`, `01:8433` |
| Auxiliary record at D, $20-byte stride | +$1A | 2 | Signed X velocity, eight fractional bits. Starts at zero and stays zero while +1F is zero. | `01:8447`, `02:D749`, `02:D74F`, `02:D793` |
| Auxiliary record at D, $20-byte stride | +$1C | 2 | Signed Y velocity, eight fractional bits. Increases before integration. The first four table values imply first upward steps of 2.125, 4.125, 6.125 or 8.125 pixels before overflow. | `01:8445`, `02:D73F`, `02:D741`, `02:D7A9` |
| Auxiliary record at D, $20-byte stride | +$1E | 1 | Unsigned Y acceleration, $20 equals one eighth pixel per update squared. | `01:844C`, `02:D73A`, `02:D73C` |
| Auxiliary record at D, $20-byte stride | +$1F | 1 | Unsigned X speed decrement. Zero from the high byte of the +1E word store. | `01:844C`, `02:D744`, `02:D746` |
| Low WRAM mirror | $09CC | 1 | Global count byte. Only odd values reach the wider gate on active attached visits. Countdown and marker handling run independently of this bit. | `80:D970`, `01:83E0`, `01:83E3` |
| Low WRAM mirror | $09D6 | 2 | Shared random state. Two successive calls produce the moving X and Y offsets. Each caller masks the returned accumulator to one byte. | `04:BE38`, `04:BE43`, `04:BE4A`, `01:844E`, `01:845B` |
| Low WRAM mirror | $09DD | 2 | Player X integer at $09D8+5. Both attached phases and initialization re-read it. | `01:84A5` |
| Low WRAM mirror | $09E0 | 2 | Player Y integer at $09D8+8. | `01:84B9` |
| Low WRAM mirror | $1E5D | 2 | Horizontal camera origin. The signed equivalent of the wrapped visibility test is [-96,352) for attached and [-32,288) for moving. | `01:8456`, `02:D616`, `02:D63B` |
| Low WRAM mirror | $1E60 | 2 | Vertical camera origin. Equivalent windows are [-80,304) and [-32,256). Randomized initial integer coordinates are always within the moving window at a stable origin. | `01:8463`, `02:D625`, `02:D64A` |
| Low WRAM mirror | $1F25 | 1 | Zero selects full walk, nonzero alternate. Reread after the preceding pool. | `80:D9A4`, `80:D9EA` |
| Low WRAM mirror | $1F35 | 1 | The early walk requires zero and the delayed walk requires nonzero. Rechecked on each side of intervening pool processing. | `80:D992`, `80:D9D8` |
| Low WRAM mirror | $00E9 | 1 | Queue zero count. If at least 32, the handler does not write a pointer and leaves the visibility result intact. | `02:D68F`, `02:D694`, `02:D6A0` |
| Low WRAM mirror | $0740 | 64 | Queue zero, up to 32 word pointers into low WRAM. Successful insertion stores the record direct page. | `02:D69A`, `02:D69B` |
| ROM under DBR $06 | $B7C6 | 4 | Four adjacent quadrant flags in order $00, $40, $80, $C0. Indexed by subtype. | `01:83BE`, `01:83C0`, `01:83C3` |
| ROM under DBR $06 | $B7CA | 8 | Paired signed X,Y offsets for indices 0 through 3 are (-64,-64), (64,-64), (-64,64), (64,64). Each component is explicitly sign-extended before addition. | `01:8496`, `01:84A1`, `01:84AA`, `01:84B5` |
| ROM under DBR $06 | $B7D2 | 8 | Four little-endian starting Y speeds $0200, $0400, $0600 and $0800. Byte X indexes by twice the low seven bits. | `01:8440`, `01:8441`, `01:8442` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DC13` | `4C DC` | `80` | `80:DC4C` | `80:DC12` | Both positive and negative headers dispatch. |
| `80:DC32` | `4C DC` | `80` | `80:DC4C` | `80:DC31` | Negative dispatches as usual. |
| `80:DC3B` | `36 D6 02` | encoded | `02:D636` | `80:DC3A` | Submit without advancing local state. |
| `80:F8A4` | `BA F8` | `80` | `80:F8BA` | `80:DC56` | Auxiliary table ID zero. Eleven words fit before the first bridge. |
| `80:F8BB` | `A0 83 01` | encoded | `01:83A0` | `80:F8BA` | Call the dedicated bank 01 entry. |
| `01:83A5` | `22 84` | `01` | `01:8422` | `01:83A4` | High bit set jumps to $8422. |
| `01:83AC` | `B2 83` | `01` | `01:83B2` | `01:83A9` | Byte offset $00, initialize attached. |
| `01:83AE` | `D8 83` | `01` | `01:83D8` | `01:83A9` | Byte offset $02, advance attached. |
| `01:83B0` | `1E 84` | `01` | `01:841E` | `01:83A9` | Byte offset $04, release. |
| `01:83EB` | `F1 83` | `01` | `01:83F1` | `01:83DA` | Byte offset $00, countdown. |
| `01:83ED` | `FE 83` | `01` | `01:83FE` | `01:83DA` | Byte offset $02, first marker. |
| `01:83EF` | `11 84` | `01` | `01:8411` | `01:83DA` | Byte offset $04, second marker. |
| `01:8427` | `2D 84` | `01` | `01:842D` | `01:8424` | Byte offset $00, initialize moving. |
| `01:8429` | `7D 84` | `01` | `01:847D` | `01:8424` | Byte offset $02, advance moving. |
| `01:842B` | `1E 84` | `01` | `01:841E` | `01:8424` | Byte offset $04, same release. |
| `01:83C8` | `8D 84` | `01` | `01:848D` | `01:83C7` | Anchor to player before the first script. |
| `01:83D5` | `67 B9 04` | encoded | `04:B967` | `01:83D4` | Tail-call initialization. No local submission on this entry. |
| `01:83DE` | `8D 84` | `01` | `01:848D` | `01:83DD` | Re-anchor after any marker transition. |
| `01:83E7` | `11 D6 02` | encoded | `02:D611` | `01:83E6` | Set uses the wider submission rectangle. |
| `01:83FA` | `4A B9 04` | encoded | `04:B94A` | `01:83F9` | Advance the current sequence even on transition. |
| `01:8409` | `67 B9 04` | encoded | `04:B967` | `01:8408` | Initialize replacement on a negative marker. |
| `01:840D` | `4A B9 04` | encoded | `04:B94A` | `01:840C` | Advance in this same visit, including immediately after initialization. |
| `01:841A` | `4A B9 04` | encoded | `04:B94A` | `01:8419` | Still advance and allow caller to anchor and test submission. |
| `01:841F` | `28 D9 02` | encoded | `02:D928` | `01:841E` | Both outer mode 4 cases clear through the same helper. |
| `01:844F` | `35 BE 04` | encoded | `04:BE35` | `01:844E` | First random sample. |
| `01:845C` | `35 BE 04` | encoded | `04:BE35` | `01:845B` | Second random sample. |
| `01:8476` | `67 B9 04` | encoded | `04:B967` | `01:8475` | Initialize selected sequence. |
| `01:847A` | `36 D6 02` | encoded | `02:D636` | `01:8479` | Tail-submit immediately, before any motion. |
| `01:8486` | `36 D7 02` | encoded | `02:D736` | `01:8485` | Accelerate before integration, even after scheduling release. |
| `01:848A` | `36 D6 02` | encoded | `02:D636` | `01:8489` | Submit once more. No local sequence step here. |
| `80:D98C` | `00 80 04` | encoded | `04:8000` | `80:D98B` | Call the player service. |
| `80:D99D` | `C1 DB` | `80` | `80:DBC1` | `80:D99C` | Alternate preceding pass. |
| `80:D9A2` | `9F DB` | `80` | `80:DB9F` | `80:D9A1` | Ordinary preceding pass. |
| `80:D9AA` | `23 DC` | `80` | `80:DC23` | `80:D9A9` | Alternate auxiliary walk. |
| `80:D9AF` | `06 DC` | `80` | `80:DC06` | `80:D9AE` | Ordinary auxiliary walk. |
| `80:D9E3` | `C1 DB` | `80` | `80:DBC1` | `80:D9E2` | Alternate preceding pass. |
| `80:D9E8` | `9F DB` | `80` | `80:DB9F` | `80:D9E7` | Ordinary preceding pass. |
| `80:D9F0` | `23 DC` | `80` | `80:DC23` | `80:D9EF` | Alternate auxiliary walk. |
| `80:D9F5` | `06 DC` | `80` | `80:DC06` | `80:D9F4` | Ordinary auxiliary walk. |
| `02:D66C` | `8F D6` | `02` | `02:D68F` | `02:D669` | Selector zero indexes the first queue handler in program bank 02. |
| `80:D97C` | `4E DA` | `80` | `80:DA4E` | `80:D97B` | First short call. |
| `80:D981` | `3B DA` | `80` | `80:DA3B` | `80:D980` | Second short call. |
| `01:97C3` | `73 D8 02` | encoded | `02:D873` | `01:97C2` | Allocate from this pool. |
| `04:8821` | `73 D8 02` | encoded | `02:D873` | `04:8820` | Allocate, returning X wide. |
| `04:B692` | `73 D8 02` | encoded | `02:D873` | `04:B691` | Allocate, returning X wide. |
| `04:B6AD` | `73 D8 02` | encoded | `02:D873` | `04:B6AC` | Allocate, returning X wide. |
| `3F:8189` | `B9 A1 3F` | encoded | `3F:A1B9` | `04:B97C` | Directory item $83 at $3F8000 + 3*$83. $04B97C reads the word and $04B984 supplies the bank. This agrees with the fixed bank used by the advance path. |
| `01:83C1` | `C6 B7` | `06` | `06:B7C6` | `01:83C0` | Flags indexed from the absolute operand under DBR $06. |
| `01:8443` | `D2 B7` | `06` | `06:B7D2` | `01:8442` | Velocity words indexed from the absolute operand under DBR $06. |
| `01:8497` | `CA B7` | `06` | `06:B7CA` | `01:8496` | Signed X offsets indexed from the absolute operand under DBR $06. |
| `01:84AB` | `CB B7` | `06` | `06:B7CB` | `01:84AA` | Signed Y offsets indexed from the absolute operand under DBR $06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC06

Normal auxiliary scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DC06   8   8   REP #$20          ; Widen A to prepare the initial record address.
80:DC08  16   8   LDA #$0B48        ; Start at $0B48.
80:DC0B  16   8   TCD               ; Transfer current record base to D.
80:DC0C  16   8   SEP #$30          ; Force byte registers.
80:DC0E   8   8   LDA $00
80:DC10   8   8   BEQ $80:DC15      ; Skip empty records.
80:DC12   8   8   JSR $DC4C         ; Both positive and negative headers dispatch.
80:DC15   8   8   REP #$21          ; Set word A and clear carry.
80:DC17  16   8   TDC
80:DC18  16   8   ADC #$0020        ; Advance one $20-byte record.
80:DC1B  16   8   CMP #$0CC8        ; Stop below $0CC8, twelve slots.
80:DC1E  16   8   BCC $80:DC0B      ; Loop for another record.
80:DC20  16   8   SEP #$30          ; Restore byte registers.
80:DC22   8   8   RTS
```

### 80:DC23

Alternate scan dispatches negative headers only.

```asm
; Source    M   X   Instruction       Interpretation
80:DC23   8   8   REP #$20
80:DC25  16   8   LDA #$0B48        ; Begin at the same pool.
80:DC28  16   8   TCD               ; Select the record in D.
80:DC29  16   8   SEP #$30          ; Reset byte widths.
80:DC2B   8   8   LDA $00
80:DC2D   8   8   BEQ $80:DC3E      ; Zero bypasses all updates.
80:DC2F   8   8   BPL $80:DC36      ; Positive headers bypass the local controller.
80:DC31   8   8   JSR $DC4C         ; Negative dispatches as usual.
80:DC34   8   8   BRA $80:DC3E      ; Join the stride.
```

### 80:DC36

Positive alternate records use the submission marker.

```asm
; Source    M   X   Instruction       Interpretation
80:DC36   8   8   LDA $0E
80:DC38   8   8   BPL $80:DC3E      ; A clear high bit skips submission.
80:DC3A   8   8   JSL $02D636       ; Submit without advancing local state.
80:DC3E   8   8   REP #$21          ; Widen A and clear carry.
80:DC40  16   8   TDC
80:DC41  16   8   ADC #$0020        ; Same $20-byte step.
80:DC44  16   8   CMP #$0CC8        ; Same exclusive pool end.
80:DC47  16   8   BCC $80:DC28      ; Repeat.
80:DC49  16   8   SEP #$30          ; Restore byte widths.
80:DC4B   8   8   RTS
```

### 80:DC4C

Shared auxiliary directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DC4C   8   8   SEP #$20          ; Select byte A.
80:DC4E   8   8   LDA #$80
80:DC50   8   8   TRB $0E           ; Clear only the high bit of +0E.
80:DC52   8   8   LDA $0A           ; Read the auxiliary ID at +0A.
80:DC54   8   8   ASL A             ; Double it to index words.
80:DC55   8   8   TAX
80:DC56   8   8   JMP ($F8A4,X)     ; Jump via bank 80. ID zero selects the first word.
```

### 80:F8BA

Bank 80 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F8BA   8   8   JSL $0183A0       ; Call the dedicated bank 01 entry.
80:F8BE   8   8   RTS               ; Return to whichever auxiliary scan invoked the dispatcher.
```

### 01:83A0

Subtype sign selects a different outer dispatch table.

```asm
; Source    M   X   Instruction       Interpretation
01:83A0   8   8   LDA $0B           ; Read +0B as a byte.
01:83A2   8   8   BPL $01:83A7      ; High bit clear selects the attached route.
01:83A4   8   8   JMP $8422         ; High bit set jumps to $8422.
```

### 01:83A7

Subtype sign selects a different outer dispatch table.

```asm
; Source    M   X   Instruction       Interpretation
01:83A7   8   8   LDX $01           ; Load outer mode.
01:83A9   8   8   JMP ($83AC,X)     ; Select an attached routine by even byte index.
```

### 01:83B2

Attached mode zero enables alternate-scan updates and selects the first sequence.

```asm
; Source    M   X   Instruction       Interpretation
01:83B2   8   8   LDA #$80          ; Select high header bit.
01:83B4   8   8   TSB $00           ; Merge bit 7 into existing +00.
01:83B6   8   8   LDA #$02
01:83B8   8   8   STA $01           ; Set outer mode 2.
01:83BA   8   8   STZ $12           ; Clear +12.
01:83BC   8   8   STZ $18           ; Clear +18.
01:83BE   8   8   LDX $0B           ; Index by full low subtype.
01:83C0   8   8   LDA $B7C6,X       ; Read the quadrant flag at $06B7C6+subtype.
01:83C3   8   8   ORA #$36          ; Combine with $36.
01:83C5   8   8   STA $11           ; Save combined flags.
01:83C7   8   8   JSR $848D         ; Anchor to player before the first script.
01:83CA   8   8   LDA #$34          ; Initial countdown $34 = 52 visits to phase zero.
01:83CC   8   8   STA $10           ; Save countdown.
01:83CE   8   8   LDA #$83          ; Select $83.
01:83D0   8   8   STA $16           ; Store sequence bank selector.
01:83D2   8   8   LDA #$00          ; Script index zero.
01:83D4   8   8   JML $04B967       ; Tail-call initialization. No local submission on this entry.
```

### 01:83D8

Advance first, reposition, then test the global low bit.

```asm
; Source    M   X   Instruction       Interpretation
01:83D8   8   8   LDX $02           ; Load byte substate.
01:83DA   8   8   JSR ($83EB,X)     ; Indirect short call by even offset.
01:83DD   8   8   JSR $848D         ; Re-anchor after any marker transition.
01:83E0   8   8   LDA $09CC         ; Read the global byte.
01:83E3   8   8   LSR A             ; Carry receives bit zero.
01:83E4   8   8   BCC $01:83EA      ; Clear skips submission.
01:83E6   8   8   JML $02D611       ; Set uses the wider submission rectangle.
```

### 01:83EA

Advance first, reposition, then test the global low bit.

```asm
; Source    M   X   Instruction       Interpretation
01:83EA   8   8   RTL               ; Return without submitting.
```

### 01:83F1

Attached countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:83F1   8   8   DEC $10           ; Decrement before testing.
01:83F3   8   8   BNE $01:83F9      ; Nonzero skips phase change.
01:83F5   8   8   LDA #$02          ; Select first marker wait.
01:83F7   8   8   STA $02           ; On visit 52 switch to phase 2.
01:83F9   8   8   JSL $04B94A       ; Advance the current sequence even on transition.
01:83FD   8   8   RTS               ; Return to anchor and parity gate.
```

### 01:83FE

First marker wait.

```asm
; Source    M   X   Instruction       Interpretation
01:83FE   8   8   LDA $0F           ; Read status from the preceding sequence step.
01:8400   8   8   BPL $01:840C      ; Nonnegative bypasses switch.
01:8402   8   8   LDA #$04          ; Select second wait.
01:8404   8   8   STA $02           ; Store phase 4.
01:8406   8   8   LDA #$01          ; Select script one.
01:8408   8   8   JSL $04B967       ; Initialize replacement on a negative marker.
01:840C   8   8   JSL $04B94A       ; Advance in this same visit, including immediately after initialization.
01:8410   8   8   RTS               ; Return to common logic.
```

### 01:8411

Second marker schedules retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:8411   8   8   LDA $0F           ; Test status before advancing.
01:8413   8   8   BPL $01:8419      ; Nonnegative keeps outer mode.
01:8415   8   8   LDA #$04          ; Prepare mode 4.
01:8417   8   8   STA $01           ; Schedule release next scan.
01:8419   8   8   JSL $04B94A       ; Still advance and allow caller to anchor and test submission.
01:841D   8   8   RTS               ; Return to common path.
```

### 01:841E

Second marker schedules retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:841E   8   8   JML $02D928       ; Both outer mode 4 cases clear through the same helper.
```

### 01:8422

Negative subtype routes through a separate table.

```asm
; Source    M   X   Instruction       Interpretation
01:8422   8   8   LDX $01           ; Read the same outer mode byte.
01:8424   8   8   JMP ($8427,X)     ; Jump by even offsets 0, 2 or 4.
```

### 01:842D

Moving initialization indexes a word with a byte register and samples two consecutive offsets.

```asm
; Source    M   X   Instruction       Interpretation
01:842D   8   8   LDA #$02          ; Prepare outer mode 2.
01:842F   8   8   STA $01           ; No explicit high-bit promotion of +00 on this route.
01:8431   8   8   STZ $12           ; Clear +12.
01:8433   8   8   STZ $18           ; Clear +18.
01:8435   8   8   LDA #$36
01:8437   8   8   STA $11           ; Use $36 without quadrant bits.
01:8439   8   8   REP #$20          ; Widen A alone.
01:843B  16   8   LDA $0B           ; Load subtype and adjacent byte.
01:843D  16   8   AND #$00FF        ; Keep subtype.
01:8440  16   8   ASL A             ; Double in word A.
01:8441  16   8   TAX               ; Byte X truncates the shifted sign bit.
01:8442  16   8   LDA $B7D2,X       ; Read speed word at $06B7D2 + 2*(subtype & $7F).
01:8445  16   8   STA $1C           ; Store initial Y velocity.
01:8447  16   8   STZ $1A           ; Zero X velocity.
01:8449  16   8   LDA #$0020        ; Set low increment $20 and high decrement zero.
01:844C  16   8   STA $1E           ; Store both bytes.
01:844E  16   8   JSL $04BE35       ; First random sample.
01:8452  16   8   AND #$00FF        ; Keep 0..255.
01:8455  16   8   CLC
01:8456  16   8   ADC $1E5D         ; Add global X origin with wrap.
01:8459  16   8   STA $05           ; Store X integer.
01:845B  16   8   JSL $04BE35       ; Second random sample.
01:845F  16   8   AND #$00FF        ; Keep 0..255.
01:8462  16   8   CLC
01:8463  16   8   ADC $1E60         ; Add global Y origin.
01:8466  16   8   STA $08           ; Store Y integer.
01:8468  16   8   SEP #$20          ; Restore byte A.
01:846A   8   8   LDA #$83          ; Select bank $83.
01:846C   8   8   STA $16           ; Store sequence bank.
01:846E   8   8   LDA $0B           ; Read subtype again.
01:8470   8   8   AND #$7F          ; Discard route bit.
01:8472   8   8   CLC
01:8473   8   8   ADC #$02          ; Add two to obtain script index.
01:8475   8   8   JSL $04B967       ; Initialize selected sequence.
01:8479   8   8   JML $02D636       ; Tail-submit immediately, before any motion.
```

### 01:847D

Moving continuation uses previous visibility and always integrates.

```asm
; Source    M   X   Instruction       Interpretation
01:847D   8   8   LDA $0E           ; Test remaining +0E after dispatcher clears bit 7.
01:847F   8   8   BNE $01:8485      ; Nonzero bypasses scheduling.
01:8481   8   8   LDA #$04          ; Select release mode.
01:8483   8   8   STA $01           ; Schedule release for next visit only.
01:8485   8   8   JSL $02D736       ; Accelerate before integration, even after scheduling release.
01:8489   8   8   JML $02D636       ; Submit once more. No local sequence step here.
```

### 01:848D

Anchor by signed offsets, leaving fractional components alone.

```asm
; Source    M   X   Instruction       Interpretation
01:848D   8   8   REP #$20          ; Widen A, keep X byte-sized.
01:848F  16   8   LDA $0B           ; Load subtype and adjacent byte.
01:8491  16   8   AND #$00FF        ; Mask high byte.
01:8494  16   8   ASL A             ; Two bytes per offset pair.
01:8495  16   8   TAX               ; X receives low byte of doubled subtype.
01:8496  16   8   LDA $B7CA,X       ; Read signed X offset from $06B7CA,X.
01:8499  16   8   AND #$00FF        ; Keep low byte.
01:849C  16   8   BIT #$0080        ; Test sign.
01:849F  16   8   BEQ $01:84A4      ; Positive jumps over extension.
01:84A1  16   8   ORA #$FF00        ; Extend negative to word.
01:84A4  16   8   CLC
01:84A5  16   8   ADC $09DD         ; Add player X.
01:84A8  16   8   STA $05           ; Write integer X only.
01:84AA  16   8   LDA $B7CB,X       ; Read signed Y offset from $06B7CB,X.
01:84AD  16   8   AND #$00FF        ; Keep low byte.
01:84B0  16   8   BIT #$0080        ; Test sign.
01:84B3  16   8   BEQ $01:84B8      ; Positive jumps over extension.
01:84B5  16   8   ORA #$FF00        ; Sign-extend negative byte.
01:84B8  16   8   CLC
01:84B9  16   8   ADC $09E0         ; Add player Y.
01:84BC  16   8   STA $08           ; Write integer Y only.
01:84BE  16   8   SEP #$20          ; Restore byte A.
01:84C0   8   8   RTS               ; Return to initializer or shared continuation.
```

### 02:D611

Wider visibility gate, only called here from the attached route on set parity.

```asm
; Source    M   X   Instruction       Interpretation
02:D611   8   8   REP #$20          ; Use word coordinates.
02:D613  16   8   SEC
02:D614  16   8   LDA $05           ; Record X.
02:D616  16   8   SBC $1E5D         ; Subtract origin X.
02:D619  16   8   CLC
02:D61A  16   8   ADC #$0060        ; Bias by 96.
02:D61D  16   8   CMP #$01C0        ; Compare unsigned against 448.
02:D620  16   8   BCS $02:D631      ; Outside clears +0E.
02:D622  16   8   SEC
02:D623  16   8   LDA $08           ; Record Y.
02:D625  16   8   SBC $1E60         ; Subtract origin Y.
02:D628  16   8   CLC
02:D629  16   8   ADC #$0050        ; Bias by 80.
02:D62C  16   8   CMP #$0180        ; Compare unsigned against 384.
02:D62F  16   8   BCC $02:D65B      ; Inside jumps to mark and enqueue.
02:D631  16   8   SEP #$20          ; Restore bytes.
02:D633   8   8   STZ $0E           ; Clear marker on either miss.
02:D635   8   8   RTL               ; Return directly through tail call.
```

### 02:D636

Ordinary visibility gate for moving records, including the initializer.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20          ; Widen A.
02:D638  16   8   SEC
02:D639  16   8   LDA $05           ; Record X.
02:D63B  16   8   SBC $1E5D         ; Subtract origin X.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020        ; Bias by 32.
02:D642  16   8   CMP #$0140        ; Compare unsigned against 320.
02:D645  16   8   BCS $02:D656      ; Out of bounds clears +0E.
02:D647  16   8   SEC
02:D648  16   8   LDA $08           ; Record Y.
02:D64A  16   8   SBC $1E60         ; Subtract origin Y.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020        ; Bias by 32.
02:D651  16   8   CMP #$0120        ; Compare unsigned against 288.
02:D654  16   8   BCC $02:D65B      ; Inside joins the same marker writer.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear the whole byte on miss.
02:D65A   8   8   RTL               ; Return without a list entry.
```

### 02:D65B

Ordinary visibility gate for moving records, including the initializer.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B   8   8   SEP #$20          ; Restore byte A.
02:D65D   8   8   LDA #$81          ; Prepare two bits.
02:D65F   8   8   STA $0E           ; Set +0E to $81. Next dispatch removes only $80.
02:D661   8   8   SEP #$30          ; Force byte widths.
02:D663   8   8   LDX $12           ; Read queue selector, zero on both initializers.
02:D665   8   8   BPL $02:D669      ; Nonnegative selects directly.
02:D667   8   8   LDX #$0A          ; Negative defaults to $0A.
02:D669   8   8   JMP ($D66C,X)     ; Jump through queue directory.
```

### 02:D736

Accelerate before motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D736   8   8   PHP               ; Save processor status.
02:D737   8   8   REP #$20          ; Word A.
02:D739  16   8   CLC
02:D73A  16   8   LDA $1E           ; Load acceleration bytes.
02:D73C  16   8   AND #$00FF        ; Keep unsigned Y increment.
02:D73F  16   8   ADC $1C           ; Add to current Y speed.
02:D741  16   8   STA $1C           ; Store before position update.
02:D743  16   8   SEC
02:D744  16   8   LDA $1F           ; Read X decrement byte.
02:D746  16   8   AND #$00FF        ; Mask next byte.
02:D749  16   8   SBC $1A           ; Compute decrement minus speed.
02:D74B  16   8   EOR #$FFFF        ; Complement.
02:D74E  16   8   INC A             ; Complete negation.
02:D74F  16   8   STA $1A           ; Store speed minus decrement.
02:D751  16   8   BRA $02:D78F      ; Branch to full position integration.
```

### 02:D78F

Integrate signed velocities into positions containing eight fractional bits.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21          ; Word A and clear carry.
02:D791  16   8   LDA $04           ; Load X fraction and low integer.
02:D793  16   8   ADC $1A           ; Add X velocity.
02:D795  16   8   STA $04           ; Store low word.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B           ; Test high velocity sign.
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A             ; Negative extends by $FF.
02:D7A0   8   8   ADC $06           ; Include carry in X high byte.
02:D7A2   8   8   STA $06           ; Save high integer.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC               ; Begin subtraction with no borrow.
02:D7A7  16   8   LDA $07           ; Load Y fraction and low integer.
02:D7A9  16   8   SBC $1C           ; Positive speed moves up.
02:D7AB  16   8   STA $07           ; Store low word.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Default extension zero.
02:D7B2   8   8   BIT $1D           ; Test Y sign.
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000         ; Negative extends by $FF.
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Subtract extension with borrow.
02:D7BE   8   8   STA $09           ; Store high Y.
02:D7C0   8   8   PLP               ; Recover status saved by $D736.
```

### 02:D7C1

Integrate signed velocities into positions containing eight fractional bits.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Return to submission.
```

### 02:D928

Both terminal cases clear three words.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Word A.
02:D92A  16   8   STZ $00           ; Clear header and outer mode.
02:D92C  16   8   STZ $02           ; Clear phase and next byte.
02:D92E  16   8   STZ $0E           ; Clear submission and sequence status.
02:D930  16   8   SEP #$20          ; Restore byte A.
02:D932   8   8   RTL               ; Coordinates, ID and subtype remain outside these writes.
```

### 04:BE35

Two calls update shared state and restore word A on the moving path.

```asm
; Source    M   X   Instruction       Interpretation
04:BE35  16   8   PHP               ; Save incoming word accumulator mode.
04:BE36  16   8   REP #$20
04:BE38  16   8   LDA $09D6         ; Read shared 16-bit state.
04:BE3B  16   8   ASL A             ; Double.
04:BE3C  16   8   CLC
04:BE3D  16   8   ADC $09D6         ; Add initial value modulo 65536.
04:BE40  16   8   XBA               ; Swap bytes.
04:BE41  16   8   SEP #$20          ; Byte A for output calculation.
04:BE43   8   8   STA $09D7         ; Store tripled high byte.
04:BE46   8   8   CLC
04:BE47   8   8   ADC $09D6         ; Add old low byte.
04:BE4A   8   8   STA $09D6         ; Save and return the new low byte.
04:BE4D   8   8   PLP               ; Restore incoming status.
```

### 04:BE4E

Two calls update shared state and restore word A on the moving path.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4E   8   8   RTL               ; Return to one of the two coordinate calculations.
```

### 80:D98B

Optional player service precedes the first optional auxiliary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D98B   8   8   JSL $048000       ; Call the player service.
80:D98F   8   8   STZ $0A04         ; Clear the global byte.
80:D992   8   8   LDA $1F35         ; Read pass-order selector.
80:D995   8   8   BNE $80:D9B1      ; Nonzero bypasses early pass.
80:D997   8   8   LDA $1F25         ; Read scan mode.
80:D99A   8   8   BEQ $80:D9A1      ; Zero selects ordinary preceding pass.
80:D99C   8   8   JSR $DBC1         ; Alternate preceding pass.
80:D99F   8   8   BRA $80:D9A4      ; Rejoin on scan mode.
```

### 80:D9A1

Optional player service precedes the first optional auxiliary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9A1   8   8   JSR $DB9F         ; Ordinary preceding pass.
80:D9A4   8   8   LDA $1F25         ; Read scan mode again.
80:D9A7   8   8   BEQ $80:D9AE      ; Zero selects ordinary auxiliary walk.
80:D9A9   8   8   JSR $DC23         ; Alternate auxiliary walk.
80:D9AC   8   8   BRA $80:D9B1      ; Skip ordinary walk.
```

### 80:D9AE

Optional player service precedes the first optional auxiliary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9AE   8   8   JSR $DC06         ; Ordinary auxiliary walk.
```

### 80:D9D8

Later scheduling test rereads both flags after intervening pools.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D8   8   8   LDA $1F35         ; Recheck pass order.
80:D9DB   8   8   BEQ $80:D9F7      ; Zero bypasses this delayed pass.
80:D9DD   8   8   LDA $1F25         ; Read scan mode.
80:D9E0   8   8   BEQ $80:D9E7      ; Zero selects ordinary preceding pass.
80:D9E2   8   8   JSR $DBC1         ; Alternate preceding pass.
80:D9E5   8   8   BRA $80:D9EA      ; Join scan-mode test.
```

### 80:D9E7

Later scheduling test rereads both flags after intervening pools.

```asm
; Source    M   X   Instruction       Interpretation
80:D9E7   8   8   JSR $DB9F         ; Ordinary preceding pass.
80:D9EA   8   8   LDA $1F25         ; Reread scan mode.
80:D9ED   8   8   BEQ $80:D9F4      ; Zero selects ordinary auxiliary walk.
80:D9EF   8   8   JSR $DC23         ; Alternate auxiliary walk.
80:D9F2   8   8   BRA $80:D9F7      ; Skip ordinary call.
```

### 80:D9F4

Later scheduling test rereads both flags after intervening pools.

```asm
; Source    M   X   Instruction       Interpretation
80:D9F4   8   8   JSR $DC06         ; Ordinary auxiliary walk.
```

### 04:D4E5

Bulk cleanup of this auxiliary pool skips three IDs, excluding zero.

```asm
; Source    M   X   Instruction       Interpretation
04:D4E5  16  16   LDX #$0B48        ; First record base.
04:D4E8  16  16   LDA $000A,X       ; Read ID and subtype.
04:D4EB  16  16   AND #$00FF        ; Keep ID only.
04:D4EE  16  16   CMP #$0001
04:D4F1  16  16   BEQ $04:D506      ; ID 1 survives.
04:D4F3  16  16   CMP #$0007
04:D4F6  16  16   BEQ $04:D506      ; ID 7 survives.
04:D4F8  16  16   CMP #$0004
04:D4FB  16  16   BEQ $04:D506      ; ID 4 survives.
04:D4FD  16  16   STZ $0000,X       ; All other IDs including zero lose header and mode.
04:D500  16  16   STZ $0002,X       ; Clear phase pair.
04:D503  16  16   STZ $000E,X       ; Clear submission and sequence status.
04:D506  16  16   TXA
04:D507  16  16   CLC
04:D508  16  16   ADC #$0020        ; Step one record.
04:D50B  16  16   TAX
04:D50C  16  16   CMP #$0CC8        ; Exclusive end.
04:D50F  16  16   BCC $04:D4E8      ; Repeat before switching pools.
```

### 04:B94A

Advance when the byte delay expires. Word pointer updates are relative to bank $3F here.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP               ; Preserve caller status.
04:B94B   8   8   PHB               ; Save DBR.
04:B94C   8   8   SEP #$30          ; Byte widths.
04:B94E   8   8   DEC $13           ; Decrement delay modulo 256.
04:B950   8   8   BNE $04:B9AF      ; Nonzero takes the fast exit.
04:B952   8   8   LDA #$3F          ; Select bank $3F.
04:B954   8   8   PHA
04:B955   8   8   PLB               ; Install data bank.
04:B956   8   8   REP #$21          ; Widen A and clear carry.
04:B958  16   8   LDA $14           ; Read current offset.
04:B95A  16   8   ADC #$0003        ; Advance by a three-byte record.
04:B95D  16   8   LDY $0F           ; Read previous status.
04:B95F  16   8   BPL $04:B998      ; Nonnegative uses the new offset directly.
04:B961  16   8   STA $14           ; For a negative marker store the intermediate pointer.
04:B963  16   8   ADC ($14)         ; Add its indirect displacement, retaining previous carry.
04:B965  16   8   BRA $04:B998      ; Join the shared record reader, X still byte-sized.
```

### 04:B967

Select a sequence via a three-byte directory, then a word relative to that directory target.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP               ; Preserve status.
04:B968   8   8   PHB               ; Save DBR.
04:B969   8   8   REP #$30          ; Widen A and both index registers.
04:B96B  16  16   STA $000E         ; Save selector, masked on reload.
04:B96E  16  16   LDA $16           ; Read bank selector and neighboring byte.
04:B970  16  16   AND #$00FF        ; Keep only selector.
04:B973  16  16   STA $000C         ; Save selector.
04:B976  16  16   ASL A             ; Double.
04:B977  16  16   CLC
04:B978  16  16   ADC $000C         ; Add original for stride three.
04:B97B  16  16   TAX               ; Word X indexes directory.
04:B97C  16  16   LDA $3F8000,X     ; Load base at $3F8000 + selector*3.
04:B980  16  16   STA $14           ; Save offset.
04:B982  16  16   SEP #$20          ; Byte A.
04:B984   8  16   LDA $3F8002,X     ; Read bank from the third byte.
04:B988   8  16   PHA
04:B989   8  16   PLB               ; Install directory-selected bank.
04:B98A   8  16   REP #$20          ; Restore word A.
04:B98C  16  16   LDA $000E         ; Reload sequence selector.
04:B98F  16  16   AND #$00FF        ; Keep low byte.
04:B992  16  16   ASL A             ; Double to index relative words.
04:B993  16  16   TAY               ; Transfer to word Y.
04:B994  16  16   LDA ($14),Y       ; Read relative word.
04:B996  16  16   ADC $14           ; Add base offset. Carry is clear after doubling a masked byte.
```

### 04:B998

Shared sequence reader. X starts wide from selection or narrow from the advance path, then SEP normalizes both.

```asm
; Source    M   X   Instruction       Interpretation
04:B998  16  16   STA $14           ; Save current pointer.
04:B99A  16  16   SEP #$30          ; Force byte widths before reads.
04:B99C   8   8   LDA ($14)         ; Read delay at byte zero.
04:B99E   8   8   STA $13           ; Store delay.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y       ; Read status at byte one.
04:B9A4   8   8   STA $0F           ; Save marker for subsequent decisions.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y       ; Read third control byte.
04:B9A9   8   8   STA $17           ; Store selector.
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Merge high bit.
04:B9AF   8   8   PLB               ; Restore data bank.
04:B9B0   8   8   PLP               ; Restore original status.
```

### 04:B9B1

Shared sequence reader. X starts wide from selection or narrow from the advance path, then SEP normalizes both.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; Return.
```

### 02:D68F

Queue zero stores record pointers and leaves the visibility marker set even on saturation.

```asm
; Source    M   X   Instruction       Interpretation
02:D68F   8   8   LDA $00E9         ; Load queue size.
02:D692   8   8   CMP #$20          ; Limit of 32 entries.
02:D694   8   8   BCS $02:D6A3      ; No write when already full. +0E still reads $81.
02:D696   8   8   ASL A             ; Two bytes per record pointer.
02:D697   8   8   TAX               ; X receives low-byte offset.
02:D698   8   8   REP #$20          ; Word A.
02:D69A  16   8   TDC               ; Read current direct page.
02:D69B  16   8   STA $0740,X       ; Save pointer in low WRAM.
02:D69E  16   8   SEP #$20          ; Restore byte A.
02:D6A0   8   8   INC $00E9         ; Advance count.
02:D6A3   8   8   RTL               ; Return through the original long call.
```

### 80:D970

Scheduling counter and optional player update.

```asm
; Source    M   X   Instruction       Interpretation
80:D970   8   8   INC $09CC         ; Increment the byte consumed for submission parity.
80:D973   8   8   STZ $1F1E         ; Reset pass state.
80:D976   8   8   LDX $1F27         ; Read preceding selector.
80:D979   8   8   BEQ $80:D980      ; Zero selects second short call.
80:D97B   8   8   JSR $DA4E         ; First short call.
80:D97E   8   8   BRA $80:D983      ; Rejoin.
```

### 80:D980

Scheduling counter and optional player update.

```asm
; Source    M   X   Instruction       Interpretation
80:D980   8   8   JSR $DA3B         ; Second short call.
80:D983   8   8   STZ $0CF4         ; Clear global byte.
80:D986   8   8   LDX $1F24         ; Test optional player bypass.
80:D989   8   8   BNE $80:D98F      ; Nonzero skips the player service.
```

### 02:D873

Auxiliary allocation tests a whole word and keeps X wide on return.

```asm
; Source    M   X   Instruction       Interpretation
02:D873   8   8   REP #$30          ; Word widths.
02:D875  16  16   LDX #$0B48        ; Start at $0B48.
02:D878  16  16   LDA $0000,X       ; Read header and outer state as one word.
02:D87B  16  16   BEQ $02:D8C1      ; Zero word selects this record.
02:D87D  16  16   TXA               ; Prepare next record address.
02:D87E  16  16   CLC
02:D87F  16  16   ADC #$0020        ; Add stride $20.
02:D882  16  16   TAX
02:D883  16  16   CPX #$0CC8        ; Exclusive end $0CC8.
02:D886  16  16   BCC $02:D878      ; Continue within pool.
02:D888  16  16   SEP #$20          ; Byte A on failure.
02:D88A   8  16   LDA #$01          ; A = 1 makes Z clear.
02:D88C   8  16   RTL               ; Failure still returns X wide.
```

### 02:D8C1

Allocation success leaves X pointing to the slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set byte A and Z, retaining word X.
02:D8C3   8  16   RTL               ; Return to constructor.
```

### 01:97C0

First direct allocator caller widens X before calling.

```asm
; Source    M   X   Instruction       Interpretation
01:97C0   8   8   REP #$10          ; Prepare word indexes.
01:97C2   8  16   JSL $02D873       ; Allocate from this pool.
```

### 01:97C6

Constructor selects ID 3, excluding ID zero.

```asm
; Source    M   X   Instruction       Interpretation
01:97C6   8  16   BNE $01:97E8      ; Failure reaches width normalization.
01:97C8   8  16   INC $0000,X       ; Increment header.
01:97CB   8  16   LDA #$03          ; Choose ID 3.
01:97CD   8  16   STA $000A,X       ; Save ID.
01:97D0   8  16   LDA $03
01:97D2   8  16   STA $000B,X       ; Store caller parameter.
01:97D5   8  16   LDA $03
01:97D7   8  16   DEC A
01:97D8   8  16   DEC A
01:97D9   8  16   LSR A
01:97DA   8  16   TAY
01:97DB   8  16   LDA $B939,Y       ; Parent parameter lookup.
01:97DE   8  16   STA $37           ; Save caller result.
01:97E0   8  16   STZ $3E           ; Clear caller byte.
01:97E2   8  16   REP #$20          ; Word A.
01:97E4  16  16   TDC               ; Read caller base.
01:97E5  16  16   STA $000C,X       ; Link record to caller.
01:97E8  16  16   SEP #$30          ; Normalize widths.
```

### 04:8820

Another direct allocator caller.

```asm
; Source    M   X   Instruction       Interpretation
04:8820   8   8   JSL $02D873       ; Allocate, returning X wide.
```

### 04:8824

This constructor selects ID 4.

```asm
; Source    M   X   Instruction       Interpretation
04:8824   8  16   BNE $04:8834      ; Failure skips all writes.
04:8826   8  16   DEC $0000,X       ; Decrement zero byte to $FF.
04:8829   8  16   LDA #$04          ; Select ID 4.
04:882B   8  16   STA $000A,X       ; Write ID.
04:882E   8  16   LDA $0000
04:8831   8  16   TSB $1FFF         ; Merge flags on success.
04:8834   8  16   SEP #$30          ; Restore byte widths.
04:8836   8   8   RTS
```

### 04:B691

Third direct allocator caller.

```asm
; Source    M   X   Instruction       Interpretation
04:B691   8   8   JSL $02D873       ; Allocate, returning X wide.
```

### 04:B695

This constructor selects ID 1.

```asm
; Source    M   X   Instruction       Interpretation
04:B695   8  16   BNE $04:B69F      ; Failure skips writes.
04:B697   8  16   DEC $0000,X       ; Decrement header.
04:B69A   8  16   LDA #$01          ; Select ID 1.
04:B69C   8  16   STA $000A,X       ; Save ID.
04:B69F   8  16   SEP #$10          ; Restore byte indexes.
04:B6A1   8   8   RTS
```

### 04:B6AC

Fourth direct allocator caller.

```asm
; Source    M   X   Instruction       Interpretation
04:B6AC   8   8   JSL $02D873       ; Allocate, returning X wide.
```

### 04:B6B0

This constructor selects ID 7.

```asm
; Source    M   X   Instruction       Interpretation
04:B6B0   8  16   BNE $04:B6C0      ; Failure skips writes.
04:B6B2   8  16   DEC $0000,X       ; Decrement header.
04:B6B5   8  16   LDA #$07          ; Choose ID 7.
04:B6B7   8  16   STA $000A,X       ; Write ID.
04:B6BA   8  16   LDA $0000
04:B6BD   8  16   STA $000B,X       ; Store caller subtype.
04:B6C0   8  16   SEP #$10          ; Restore byte indexes.
04:B6C2   8   8   RTS
```

### 04:B5CC

An apparent ID zero constructor targets three earlier fixed slots.

```asm
; Source    M   X   Instruction       Interpretation
04:B5CC   8  16   LDX #$0AE8        ; Start at $0AE8, outside this auxiliary pool.
04:B5CF   8  16   LDY #$0000        ; Start selector zero.
04:B5D2   8  16   LSR $0000         ; Shift next mask bit into carry.
04:B5D5   8  16   BCC $04:B5E9      ; Skip setup if clear.
04:B5D7   8  16   INC $0000,X       ; Increment fixed header.
04:B5DA   8  16   STZ $000A,X       ; This ID zero belongs to another table.
04:B5DD   8  16   STZ $0001,X       ; Reset fixed mode.
04:B5E0   8  16   TYA
04:B5E1   8  16   STA $000B,X       ; Save selector as subtype.
04:B5E4   8  16   LDA #$5D          ; Select $5D.
04:B5E6   8  16   STA $0010,X       ; Save fixed timer.
04:B5E9   8  16   REP #$21          ; Word A and clear carry.
04:B5EB  16  16   TXA
04:B5EC  16  16   ADC #$0020        ; Advance by $20.
04:B5EF  16  16   TAX
04:B5F0  16  16   SEP #$20          ; Restore byte A.
04:B5F2   8  16   INY               ; Increment selector.
04:B5F3   8  16   CPY #$0003        ; Stop at three, so last base is $0B28.
04:B5F6   8  16   BNE $04:B5D2      ; Continue through the three potential slots.
04:B5F8   8  16   SEP #$30          ; Restore byte widths.
04:B5FA   8   8   RTS
```

### 80:DA81

Distinct fixed-slot directory confirms why the ID zero constructor is excluded.

```asm
; Source    M   X   Instruction       Interpretation
80:DA81  16   8   LDA #$0AE8        ; Begin at $0AE8.
80:DA84  16   8   TCD               ; Transfer fixed record address to D.
80:DA85  16   8   SEP #$30          ; Byte widths.
80:DA87   8   8   LDA $00
80:DA89   8   8   BEQ $80:DA92      ; Skip empty slots.
80:DA8B   8   8   LDA $0A           ; Load fixed ID.
80:DA8D   8   8   ASL A             ; Double it.
80:DA8E   8   8   TAX
80:DA8F   8   8   JSR ($F6C8,X)     ; The fixed table is $F6C8, separate from $F8A4.
```

### 80:DA92

End the fixed scan before the first auxiliary slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DA92   8   8   REP #$21          ; Word A and clear carry.
80:DA94  16   8   TDC
80:DA95  16   8   ADC #$0020        ; Add stride $20.
80:DA98  16   8   CMP #$0B48        ; Compare against $0B48.
80:DA9B  16   8   BCC $80:DA84      ; Stop on equality.
80:DA9D  16   8   SEP #$30          ; Restore byte widths.
80:DA9F   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x3/x3-armor-shield.md`
- `docs/parity/native-code/x3/x3-service-04d4c9.md`

## Open questions

- The pool is outside the stage-event families. All four direct JSL sites for $02D873 select IDs 3, 4, 1 or 7. The ID zero store at $04B5DA addresses fixed slots ending at $0B28. No constructor for auxiliary ID zero is established here. Indirect and external initialization remain possible.
- Both quadrant and velocity layouts are interpreted with gameplay DBR $06. Four logical indices fit each contiguous range, but neither dispatcher bounds the subtype or state. No gameplay identity or complete set of emitted subtypes is claimed.
- The study stops at control selection and scheduling. Marker arrival times, actual queue contention and runtime behavior have no live verification.
