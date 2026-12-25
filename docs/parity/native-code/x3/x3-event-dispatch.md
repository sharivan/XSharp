# X3 — Type 2 scheduling, slot allocation and release

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Four callers run the slot scheduler before the moving-camera scan. That scan can reuse a just-released slot but cannot retroactively dispatch it in the completed pass. The scheduler selects one of two ascending sweeps of sixteen 16-byte slots. With $1F2A clear, every nonzero leading byte is eligible. With $1F2A nonzero, only bit 7 qualifies. Both use byte indices for the same 35-word program-bank directory. Allocation instead uses word indices and tests a whole leading word for zero. A full scan leaves the source marker untouched. Release can write $87, rearm the marker or preserve it before clearing three slot words. CameraEventSpawner.cs uses the same base, stride and count for selected X3 entities when original slots are enabled.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | +$1F2A | 1 | Byte tested for zero after the preceding pool pass. Nonzero restricts selection to records with bit 7 in their leading byte. One code path updates this byte as a counter. | `00:DA23`, `00:DA26`, `04:8DA4`, `04:8E6B` |
| Low WRAM | +$1D18 | 256 | Sixteen contiguous records of 16 bytes. Last base $1E08, exclusive end $1E18. Both loops traverse low to high without compacting records. | `00:DB5F`, `00:DB73`, `00:DB76`, `00:DB80`, `00:DB94`, `00:DB97`, `02:D88F`, `02:D899`, `02:D89D` |
| Type 2 slot at D | +$00 | 1 | Active byte. A fresh camera admission changes zero to one. Nonzero suffices in the ordinary pass, while the restricted pass requires the sign bit. | `00:DB65`, `00:DB67`, `00:DB86`, `00:DB88`, `00:DF75` |
| Type 2 slot at D | +$01 | 1 | Local state byte. The allocator checks this and the active byte together as a word. Retirement clears both with one store. | `02:D892`, `02:D92A` |
| Type 2 slot at D | +$02 | 2 | Local bytes cleared by the common retirement tail. Their meaning during execution depends on the handler. | `02:D92C` |
| Type 2 slot at D | +$05 | 2 | Little-endian integer X from the final two source bytes. Only 13 position bits are copied. | `00:DF6B`, `00:DF70`, `00:DF72` |
| Type 2 slot at D | +$08 | 2 | Little-endian integer Y copied from source offsets one and two. | `00:DF53`, `00:DF59` |
| Type 2 slot at D | +$0A | 1 | Raw selector. Doubling it in the byte accumulator produces the directory displacement. The 35 reviewed IDs span $00 through $22. | `00:DF5F`, `00:DB69`, `00:DB6B`, `00:DB8A`, `00:DB8C` |
| Type 2 slot at D | +$0B | 1 | Unmodified parameter byte from source offset four. Its interpretation belongs to the selected event. | `00:DF65` |
| Type 2 slot at D | +$0C | 2 | Optional offset of a compact row marker in bank $7E. The two marker-aware exits skip zero links. The shared release leaves the old link intact. | `00:DF7C`, `02:D906`, `02:D91B` |
| Type 2 slot at D | +$0E | 2 | Last two local bytes, cleared after the leading two words on release. | `02:D92E` |
| Scanner direct page at zero | +$14 | 2 | Compact row pointer in bank $7E. Each row contains a marker byte, the Y word and a source offset word into bank $3C. The stride is five. | `00:DF1E`, `00:DF27`, `00:DF4A`, `00:DF7A`, `00:DF85`, `00:DF88` |
| Scanner direct page at zero | +$18 | 2 | Little-endian bank-$3C offset into a seven-byte source record. The low header nibble selects the allocator and byte three selects a handler. | `00:DF29`, `00:DF34`, `00:DF36`, `00:DF5C` |
| Compact WRAM row in bank $7E | +$00 | 1 | Zero admits allocation. Success writes one, the suppression exit writes $87 and the rearm exit writes zero. A direct release preserves the existing value. | `00:DF23`, `00:DF4A`, `02:D911`, `02:D924` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8D6D` | `57 D9` | `00` | `00:D957` | `00:8D6C` | Program-bank call to the slot scheduler before this camera scan. |
| `00:8D70` | `3A DE` | `00` | `00:DE3A` | `00:8D6F` | Program-bank call to the moving-camera scanner after the slot passes. |
| `00:8DE5` | `57 D9` | `00` | `00:D957` | `00:8DE4` | Program-bank call to the slot scheduler before this camera scan. |
| `00:8DE8` | `3A DE` | `00` | `00:DE3A` | `00:8DE7` | Program-bank call to the moving-camera scanner after the slot passes. |
| `00:9C52` | `57 D9` | `00` | `00:D957` | `00:9C51` | Program-bank call to the slot scheduler before this camera scan. |
| `00:9C55` | `3A DE` | `00` | `00:DE3A` | `00:9C54` | Program-bank call to the moving-camera scanner after the slot passes. |
| `00:9CE6` | `57 D9` | `00` | `00:D957` | `00:9CE5` | Program-bank call to the slot scheduler before this camera scan. |
| `00:9CE9` | `3A DE` | `00` | `00:DE3A` | `00:9CE8` | Program-bank call to the moving-camera scanner after the slot passes. |
| `00:DA29` | `7E DB` | `00` | `00:DB7E` | `00:DA28` | Nonzero $1F2A selects the restricted sweep. |
| `00:DA2E` | `5D DB` | `00` | `00:DB5D` | `00:DA2D` | Zero $1F2A selects the regular sweep. |
| `00:DA31` | `7F DA` | `00` | `00:DA7F` | `00:DA30` | Both type 2 passes finish before this independent pool. |
| `00:DE88` | `D3 DE` | `00` | `00:DED3` | `00:DE87` | Read an incoming column with D zero and word indices. |
| `00:DEC1` | `D3 DE` | `00` | `00:DED3` | `00:DEC0` | Read each column of the vertical strip with word indices. |
| `00:DF3C` | `32 D8 02` | encoded | `02:D832` | `00:DF3B` | Long call to the allocator selection table. Type 2 passes X = 4. |
| `02:D83B` | `8D D8` | `02` | `02:D88D` | `02:D834` | Type 2 word at $D837 plus four. The selected pool search returns Z set on success. |
| `00:F767` | `8D BF 39` | encoded | `39:BF8D` | `00:F766` | Long call shared by the $14 and $15 word entries. Its RTS is at $00:F76A. |
| `00:F6CF` | `15 F7` | `00` | `00:F715` | `00:DB6D` | ID $00 selects a JSL to bank 03 at $03:DD76, then RTS. |
| `00:F6D1` | `1A F7` | `00` | `00:F71A` | `00:DB6D` | ID $01 selects a JSL to bank 01 at $01:FE64, then RTS. |
| `00:F6D3` | `1F F7` | `00` | `00:F71F` | `00:DB6D` | ID $02 selects a JSL to bank 32 at $32:F1E0, then RTS. |
| `00:F6D5` | `24 F7` | `00` | `00:F724` | `00:DB6D` | ID $03 selects a JSL to bank 03 at $03:C17B, then RTS. |
| `00:F6D7` | `29 F7` | `00` | `00:F729` | `00:DB6D` | ID $04 selects a JSL to bank 03 at $03:C473, then RTS. |
| `00:F6D9` | `2E F7` | `00` | `00:F72E` | `00:DB6D` | ID $05 selects a JSL to bank 03 at $03:C4CF, then RTS. |
| `00:F6DB` | `33 F7` | `00` | `00:F733` | `00:DB6D` | ID $06 selects a JSL to bank 03 at $03:F95C, then RTS. |
| `00:F6DD` | `38 F7` | `00` | `00:F738` | `00:DB6D` | ID $07 selects a JSL to bank 39 at $39:B6C4, then RTS. |
| `00:F6DF` | `38 F7` | `00` | `00:F738` | `00:DB6D` | ID $08 selects a JSL to bank 39 at $39:B6C4, then RTS. |
| `00:F6E1` | `3D F7` | `00` | `00:F73D` | `00:DB6D` | ID $09 selects a JSL to bank 03 at $03:C5A5, then RTS. |
| `00:F6E3` | `42 F7` | `00` | `00:F742` | `00:DB8E` | ID $0A selects an immediate RTS. |
| `00:F6E5` | `43 F7` | `00` | `00:F743` | `00:DB6D` | ID $0B selects a JSL to bank 3D at $3D:FF1D, then RTS. |
| `00:F6E7` | `48 F7` | `00` | `00:F748` | `00:DB6D` | ID $0C selects a JSL to bank 03 at $03:C7B3, then RTS. |
| `00:F6E9` | `4D F7` | `00` | `00:F74D` | `00:DB6D` | ID $0D selects a JSL to bank 39 at $39:BACE, then RTS. |
| `00:F6EB` | `52 F7` | `00` | `00:F752` | `00:DB6D` | ID $0E selects a JSL to bank 39 at $39:BB61, then RTS. |
| `00:F6ED` | `57 F7` | `00` | `00:F757` | `00:DB6D` | ID $0F selects a JSL to bank 39 at $39:BC7B, then RTS. |
| `00:F6EF` | `57 F7` | `00` | `00:F757` | `00:DB6D` | ID $10 selects a JSL to bank 39 at $39:BC7B, then RTS. |
| `00:F6F1` | `5C F7` | `00` | `00:F75C` | `00:DB6D` | ID $11 selects a JSL to bank 39 at $39:BEFD, then RTS. |
| `00:F6F3` | `5C F7` | `00` | `00:F75C` | `00:DB6D` | ID $12 selects a JSL to bank 39 at $39:BEFD, then RTS. |
| `00:F6F5` | `61 F7` | `00` | `00:F761` | `00:DB6D` | ID $13 selects a JSL to bank 39 at $39:BF4B, then RTS. |
| `00:F6F7` | `66 F7` | `00` | `00:F766` | `00:DB8E` | ID $14 selects a JSL to bank 39 at $39:BF8D, then RTS. |
| `00:F6F9` | `66 F7` | `00` | `00:F766` | `00:DB6D` | ID $15 selects a JSL to bank 39 at $39:BF8D, then RTS. |
| `00:F6FB` | `6B F7` | `00` | `00:F76B` | `00:DB6D` | ID $16 selects a JSL to bank 39 at $39:BF8D, then RTS. |
| `00:F6FD` | `70 F7` | `00` | `00:F770` | `00:DB6D` | ID $17 selects a JSL to bank 39 at $39:BF8D, then RTS. |
| `00:F6FF` | `75 F7` | `00` | `00:F775` | `00:DB6D` | ID $18 selects a JSL to bank 39 at $39:BF8D, then RTS. |
| `00:F701` | `7A F7` | `00` | `00:F77A` | `00:DB6D` | ID $19 selects a JSL to bank 39 at $39:BF8D, then RTS. |
| `00:F703` | `7F F7` | `00` | `00:F77F` | `00:DB6D` | ID $1A selects a JSL to bank 39 at $39:BF8D, then RTS. |
| `00:F705` | `84 F7` | `00` | `00:F784` | `00:DB6D` | ID $1B selects a JSL to bank 39 at $39:C073, then RTS. |
| `00:F707` | `89 F7` | `00` | `00:F789` | `00:DB6D` | ID $1C selects a JSL to bank 39 at $39:BF8D, then RTS. |
| `00:F709` | `8E F7` | `00` | `00:F78E` | `00:DB6D` | ID $1D selects a JSL to bank 39 at $39:BF8D, then RTS. |
| `00:F70B` | `93 F7` | `00` | `00:F793` | `00:DB6D` | ID $1E selects a JSL to bank 04 at $04:E1E5, then RTS. |
| `00:F70D` | `98 F7` | `00` | `00:F798` | `00:DB6D` | ID $1F selects a JSL to bank 3D at $3D:F800, then RTS. |
| `00:F70F` | `9D F7` | `00` | `00:F79D` | `00:DB6D` | ID $20 selects a JSL to bank 39 at $39:C0CB, then RTS. |
| `00:F711` | `A2 F7` | `00` | `00:F7A2` | `00:DB6D` | ID $21 selects a JSL to bank 3A at $3A:FA48, then RTS. |
| `00:F713` | `A7 F7` | `00` | `00:F7A7` | `00:DB8E` | ID $22 selects an immediate RTS. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8D6C

Run the scheduler and then scan camera bands at $00:8D6C.

```asm
; Source    M   X   Instruction       Interpretation
00:8D6C   8   8   JSR $D957         ; Call the scheduler with D and P saved by the callee. The two JSR operands are independent of the entry widths.
00:8D6F   8   8   JSR $DE3A         ; Enter the camera scanner only after the scheduler returns. It sets both widths to 16 bits at $00:DE3D.
```

### 00:8DE4

Run the scheduler and then scan camera bands at $00:8DE4.

```asm
; Source    M   X   Instruction       Interpretation
00:8DE4   8   8   JSR $D957         ; Call the scheduler with D and P saved by the callee. The two JSR operands are independent of the entry widths.
00:8DE7   8   8   JSR $DE3A         ; Enter the camera scanner only after the scheduler returns. It sets both widths to 16 bits at $00:DE3D.
```

### 00:9C51

Run the scheduler and then scan camera bands at $00:9C51.

```asm
; Source    M   X   Instruction       Interpretation
00:9C51   8   8   JSR $D957         ; Call the scheduler with D and P saved by the callee. The two JSR operands are independent of the entry widths.
00:9C54   8   8   JSR $DE3A         ; Enter the camera scanner only after the scheduler returns. It sets both widths to 16 bits at $00:DE3D.
```

### 00:9CE5

Run the scheduler and then scan camera bands at $00:9CE5.

```asm
; Source    M   X   Instruction       Interpretation
00:9CE5   8   8   JSR $D957         ; Call the scheduler with D and P saved by the callee. The two JSR operands are independent of the entry widths.
00:9CE8   8   8   JSR $DE3A         ; Enter the camera scanner only after the scheduler returns. It sets both widths to 16 bits at $00:DE3D.
```

### 00:D957

Save caller state before the successive direct-page passes.

```asm
; Source    M   X   Instruction       Interpretation
00:D957   8   8   PHP               ; Preserve the incoming CPU flags. Entry widths are illustrative until REP and SEP establish them.
00:D958   8   8   PHD               ; Save D once for the outer scheduler. The per-slot loop will reuse it as the record base.
00:D959   8   8   REP #$20
00:D95B  16   8   SEP #$10          ; Force byte indices independently of the word accumulator.
00:D95D  16   8   LDX $1F2B
00:D960  16   8   BNE $00:D96E      ; A nonzero $1F2B skips the two saved coordinate words.
00:D962  16   8   LDA $09DD
00:D965  16   8   STA $09FA         ; Store the first word before the actor passes.
00:D968  16   8   LDA $09E0
00:D96B  16   8   STA $09FC         ; Store the second word.
00:D96E  16   8   SEP #$20          ; Restore byte accumulator width for the scheduler flags.
00:D970   8   8   INC $09CC         ; Increment the task counter before the later type 2 choice.
00:D973   8   8   STZ $1F1E         ; Clear the per-pass byte. The intervening actor passes are outside this block.
```

### 00:DA16

Finish the preceding pool selection before reading the type 2 gate.

```asm
; Source    M   X   Instruction       Interpretation
00:DA16   8   8   LDX $1F29         ; The separate $1F29 flag controls the preceding 32-byte pool.
00:DA19   8   8   BEQ $00:DA20      ; Zero selects its regular sweep.
00:DA1B   8   8   JSR $DB2C         ; The restricted preceding sweep returns through $00:DB5A.
00:DA1E   8   8   BRA $00:DA23      ; Join the type 2 gate without executing the regular preceding sweep.
```

### 00:DA20

Read the type 2 gate as one byte and choose the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DA20   8   8   JSR $DB07         ; The regular preceding sweep returns through $00:DB29.
00:DA23   8   8   LDX $1F2A         ; Both preceding returns have set byte widths, so adjacent $1F2B does not participate in this zero test.
00:DA26   8   8   BEQ $00:DA2D      ; Exactly zero selects the regular type 2 sweep.
00:DA28   8   8   JSR $DB7E         ; Any nonzero value selects the high-bit-only sweep.
00:DA2B   8   8   BRA $00:DA30      ; Skip the regular sweep. A pass never executes both versions here.
```

### 00:DA2D

Run the regular sweep when selected, then continue with the next pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA2D   8   8   JSR $DB5D         ; Call the ordinary type 2 sweep.
00:DA30   8   8   JSR $DA7F         ; Both sweeps converge here before a different pool rooted at $0AE8.
00:DA33   8   8   LDA #$40
00:DA35   8   8   TRB $1F5F         ; Clear bit 6 in $1F5F after that later pass.
00:DA38   8   8   PLD               ; Restore the outer direct page saved at $00:D958.
00:DA39   8   8   PLP               ; Restore the outer CPU flags.
```

### 00:DA3A

Return to the outer task.

```asm
; Source    M   X   Instruction       Interpretation
00:DA3A   8   8   RTS               ; The shown byte-mode caller resumes after JSR. RTS itself is width-independent.
```

### 00:DB29

Confirm the regular preceding sweep return widths.

```asm
; Source    M   X   Instruction       Interpretation
00:DB29  16   8   SEP #$30          ; Force A and both indices to bytes before returning to $00:DA23.
00:DB2B   8   8   RTS
```

### 00:DB5A

Confirm the restricted preceding sweep return widths.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5A  16   8   SEP #$30          ; Force A and both indices to bytes before the branch from $00:DA1E.
00:DB5C   8   8   RTS
```

### 00:DB5D

Dispatch every active type 2 slot in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5D   8   8   REP #$20          ; Use a word accumulator to construct the direct page.
00:DB5F  16   8   LDA #$1D18        ; First slot is $1D18.
00:DB62  16   8   TCD               ; D is the slot address, independent of the dispatch index.
00:DB63  16   8   SEP #$30          ; Force both widths to eight bits at the top of each iteration.
00:DB65   8   8   LDA $00
00:DB67   8   8   BEQ $00:DB70      ; Skip a zero leading byte regardless of the state byte at offset one.
00:DB69   8   8   LDA $0A           ; Read the raw selector from slot offset $0A.
00:DB6B   8   8   ASL A             ; Double the byte ID to form a word displacement. There is no range check or separate high-byte read.
00:DB6C   8   8   TAX
00:DB6D   8   8   JSR ($F6CF,X)     ; JSR indexes the program-bank table at $00:F6CF. Its mirror in the inventory is $80:F6CF. A long-call veneer then returns through RTS.
00:DB70   8   8   REP #$21          ; REP clears carry and widens A only. A handler may return with 16-bit indices, which are unused until SEP.
00:DB72  16   8   TDC               ; Reconstruct the next address from D. A handler must restore D if it borrowed another direct page.
00:DB73  16   8   ADC #$0010        ; Advance exactly one 16-byte record, even when the handler retired the current slot.
00:DB76  16   8   CMP #$1E18
00:DB79  16   8   BCC $00:DB62      ; Stop at $1E18, one stride beyond the last base $1E08.
00:DB7B  16   8   SEP #$30          ; Normalize both widths before returning.
00:DB7D   8   8   RTS
```

### 00:DB7E

Dispatch only high-bit records when the gate is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
00:DB7E   8   8   REP #$20
00:DB80  16   8   LDA #$1D18        ; Begin at the same first slot as the ordinary pass.
00:DB83  16   8   TCD               ; Install the current record base as D.
00:DB84  16   8   SEP #$30          ; Restore byte registers for each eligibility test.
00:DB86   8   8   LDA $00
00:DB88   8   8   BPL $00:DB91      ; BPL skips the entire range $00 through $7F. For example, a newly admitted $01 slot waits while this gate is active.
00:DB8A   8   8   LDA $0A           ; The eligibility bit is on offset zero, separate from the selector at offset $0A.
00:DB8C   8   8   ASL A             ; Multiply the selector by two in byte mode.
00:DB8D   8   8   TAX
00:DB8E   8   8   JSR ($F6CF,X)     ; Use exactly the same indexed JSR as the ordinary pass.
00:DB91   8   8   REP #$21          ; Restore word A and clear carry without assuming a particular returned index width.
00:DB93  16   8   TDC
00:DB94  16   8   ADC #$0010        ; Derive the next 16-byte slot from D. A skipped slot stays occupied.
00:DB97  16   8   CMP #$1E18
00:DB9A  16   8   BCC $00:DB83      ; Repeat for the same half-open range [$1D18,$1E18).
00:DB9C  16   8   SEP #$30          ; Leave A, X and Y in byte mode.
00:DB9E   8   8   RTS
```

### 04:8D98

One grouped increment includes the type 2 restriction byte.

```asm
; Source    M   X   Instruction       Interpretation
04:8D98   8   8   INC $1F26         ; Six adjacent byte counters are incremented on this path.
04:8D9B   8   8   INC $1F27
04:8D9E   8   8   INC $1F28
04:8DA1   8   8   INC $1F29
04:8DA4   8   8   INC $1F2A         ; Increment $1F2A along with the neighboring gates. The scheduler tests nonzero rather than a specific bit.
04:8DA7   8   8   INC $1F2B         ; The next counter is separate from the type 2 choice.
```

### 04:8E5F

A corresponding grouped decrement includes the same gate.

```asm
; Source    M   X   Instruction       Interpretation
04:8E5F   8   8   DEC $1F26         ; This sequence decrements the same six bytes.
04:8E62   8   8   DEC $1F27
04:8E65   8   8   DEC $1F28
04:8E68   8   8   DEC $1F29
04:8E6B   8   8   DEC $1F2A         ; A transition from one to zero permits the regular sweep on the next gate read.
04:8E6E   8   8   DEC $1F2B         ; Decrement the independent neighboring counter.
```

### 00:F742

Handle directory ID $0A without calling an event.

```asm
; Source    M   X   Instruction       Interpretation
00:F742   8   8   RTS               ; Immediate RTS leaves the slot unchanged.
```

### 00:F766

Show the shared veneer for selectors $14 and $15.

```asm
; Source    M   X   Instruction       Interpretation
00:F766   8   8   JSL $39BF8D       ; Both directory words reach this long call. The original ID remains in slot offset $0A.
00:F76A   8   8   RTS               ; The event returns here by RTL, then RTS returns to the selected sweep.
```

### 00:F7A7

Handle the final directory ID $22 without a long call.

```asm
; Source    M   X   Instruction       Interpretation
00:F7A7   8   8   RTS               ; The last word also points to an immediate RTS. No implicit retirement occurs.
```

### 00:DE3A

Set the scanner context after the slot scheduler has returned.

```asm
; Source    M   X   Instruction       Interpretation
00:DE3A   8   8   PHB               ; Preserve the original data bank, D and status.
00:DE3B   8   8   PHD
00:DE3C   8   8   PHP
00:DE3D   8   8   REP #$30          ; Both widths become 16 bits before the scanner sets up its scratch words.
00:DE3F  16  16   LDA #$0000
00:DE42  16  16   TCD               ; D is now zero for the two camera-band call sites.
```

### 00:DE87

Read one horizontally exposed column.

```asm
; Source    M   X   Instruction       Interpretation
00:DE87  16  16   JSR $DED3         ; Call the row reader with word indices and D zero.
```

### 00:DEC0

Read a column from the vertical strip loop.

```asm
; Source    M   X   Instruction       Interpretation
00:DEC0  16  16   JSR $DED3         ; Use the same reader and widths for the vertical path.
```

### 00:DF1E

Translate an unclaimed camera row into the allocator index.

```asm
; Source    M   X   Instruction       Interpretation
00:DF1E  16  16   LDA ($14)         ; D is zero, DBR is $7E and Y is one on entry to this in-band candidate.
00:DF20  16  16   AND #$00FF
00:DF23  16  16   BNE $00:DF82      ; Skip all nonzero marker bytes. No allocation occurs for a claimed or suppressed row.
00:DF25  16  16   INY
00:DF26  16  16   INY
00:DF27  16  16   LDA ($14),Y       ; Read the bank-relative source record word from row offset three.
00:DF29  16  16   STA $18           ; Keep that source pointer at direct-page $18.
00:DF2B  16  16   PHB
00:DF2C  16  16   SEP #$20
00:DF2E   8  16   LDA #$3C
00:DF30   8  16   PHA
00:DF31   8  16   PLB               ; Select source bank $3C. Its low addresses mirror the slot pool in WRAM.
00:DF32   8  16   REP #$20
00:DF34  16  16   LDA ($18)
00:DF36  16  16   AND #$000F        ; Take the low nibble of the source header, separately from the event ID at source offset three.
00:DF39  16  16   ASL A             ; Type 2 becomes the byte displacement four in the allocator directory.
00:DF3A  16  16   TAX
00:DF3B  16  16   JSL $02D832       ; Call with word A and X. This call returns byte A, word X and the allocation result in Z.
```

### 02:D832

Choose a pool by a pre-scaled word displacement.

```asm
; Source    M   X   Instruction       Interpretation
02:D832  16  16   REP #$30          ; Ensure both widths are 16 bits. X is already doubled by the scanner.
02:D834  16  16   JMP ($D837,X)     ; Type 2 uses the word at $02:D83B. A direct dynamic caller can enter $02:D88D instead.
```

### 02:D88D

Search for the first completely empty leading word.

```asm
; Source    M   X   Instruction       Interpretation
02:D88D  16  16   REP #$30          ; Widen both registers even when entered directly from a byte-mode producer.
02:D88F  16  16   LDX #$1D18        ; X holds a full WRAM offset, starting at $1D18.
02:D892  16  16   LDA $0000,X       ; Test offsets zero and one as a single word. A zero status with nonzero state cannot be reclaimed by this search.
02:D895  16  16   BEQ $02:D8C1      ; The first zero word returns success without modifying memory.
02:D897  16  16   TXA
02:D898  16  16   CLC
02:D899  16  16   ADC #$0010        ; Skip 16 bytes after each occupied record.
02:D89C  16  16   TAX
02:D89D  16  16   CPX #$1E18        ; The upper bound $1E18 is exclusive.
02:D8A0  16  16   BCC $02:D892      ; Compare unsigned and continue below the bound.
02:D8A2  16  16   SEP #$20          ; On exhaustion retain word indices and narrow A.
02:D8A4   8  16   LDA #$01          ; A = 1 clears Z. X points one past the pool and must not be used as a destination.
02:D8A6   8  16   RTL
```

### 02:D8C1

Return a free slot without reserving it.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP sets M and Z explicitly. X remains the 16-bit address of the selected free slot.
02:D8C3   8  16   RTL               ; The caller owns the actual reservation and initialization.
```

### 00:DF3F

Claim the row only after the search succeeds and populate the slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DF3F   8  16   BNE $00:DF7F      ; If Z is clear, bypass every claim and slot store. The next candidate is still considered.
00:DF41   8  16   SEP #$20
00:DF43   8  16   PHB
00:DF44   8  16   LDA #$7E
00:DF46   8  16   PHA
00:DF47   8  16   PLB               ; Temporarily switch to bank $7E to update the source row.
00:DF48   8  16   LDA #$01
00:DF4A   8  16   STA ($14)         ; Set its marker to one before writing any slot payload.
00:DF4C   8  16   PLB               ; Restore bank $3C for record reads and mirrored low-WRAM writes.
00:DF4D   8  16   LDY #$0001        ; Y is a word index. Start at source offset one.
00:DF50   8  16   LDA ($18),Y
00:DF52   8  16   INY
00:DF53   8  16   STA $0008,X       ; Copy the low Y byte.
00:DF56   8  16   LDA ($18),Y
00:DF58   8  16   INY
00:DF59   8  16   STA $0009,X       ; Copy the high Y byte.
00:DF5C   8  16   LDA ($18),Y
00:DF5E   8  16   INY
00:DF5F   8  16   STA $000A,X       ; Source offset three supplies the selector used by both slot passes.
00:DF62   8  16   LDA ($18),Y
00:DF64   8  16   INY
00:DF65   8  16   STA $000B,X       ; Source offset four supplies the parameter.
00:DF68   8  16   LDA ($18),Y
00:DF6A   8  16   INY
00:DF6B   8  16   STA $0005,X       ; Copy low X.
00:DF6E   8  16   LDA ($18),Y
00:DF70   8  16   AND #$1F          ; Discard the three high source flags, leaving 13 position bits.
00:DF72   8  16   STA $0006,X       ; Write high X.
00:DF75   8  16   INC $0000,X       ; Increment the leading zero byte to one. This enables the ordinary pass only.
00:DF78   8  16   REP #$20
00:DF7A  16  16   LDA $14
00:DF7C  16  16   STA $000C,X       ; Store the WRAM row link as a word at slot offset $0C.
```

### 00:DF7F

Advance past successful, busy or unallocated rows.

```asm
; Source    M   X   Instruction       Interpretation
00:DF7F  16  16   REP #$20          ; Normalize A to word width on both outcomes. Failure arrives with byte A, success with word A.
00:DF81  16  16   PLB               ; Restore bank $7E after the allocation attempt. Already marked rows skip this pull.
00:DF82  16  16   LDA $14
00:DF84  16  16   CLC
00:DF85  16  16   ADC #$0005        ; Add five bytes to the current row address.
00:DF88  16  16   STA $14           ; Store the next row cursor. There is no retry of the same row inside this iteration.
00:DF8A  16  16   CMP $10
00:DF8C  16  16   BEQ $00:DF9D      ; Stop at the column end.
00:DF8E  16  16   LDY #$0001
00:DF91  16  16   LDA ($14),Y
00:DF93  16  16   SEC
00:DF94  16  16   SBC $02           ; Compute the wrapped difference from the current Y band origin.
00:DF96  16  16   CMP $04
00:DF98  16  16   BCS $00:DF9D      ; End the contiguous run when the unsigned difference reaches its height.
00:DF9A  16  16   JMP $DF1E         ; Otherwise continue testing the next row marker.
```

### 00:DF9D

Return to the camera scanner.

```asm
; Source    M   X   Instruction       Interpretation
00:DF9D  16  16   PLB               ; Restore the data bank saved by the row reader. Word indices remain in effect.
00:DF9E  16  16   RTS
```

### 02:D902

Retire and suppress a linked camera row.

```asm
; Source    M   X   Instruction       Interpretation
02:D902   8   8   SEP #$20
02:D904   8   8   REP #$10          ; Use a full 16-bit index for the optional marker offset.
02:D906   8  16   LDX $0C
02:D908   8  16   BEQ $02:D928      ; A zero link skips the marker write.
02:D90A   8  16   PHB
02:D90B   8  16   LDA #$7E
02:D90D   8  16   PHA
02:D90E   8  16   PLB               ; Use WRAM bank $7E explicitly.
02:D90F   8  16   LDA #$87
02:D911   8  16   STA $0000,X       ; Write marker $87 before releasing the slot. The row builder preserves this marker when rebuilding the same position.
02:D914   8  16   PLB
02:D915   8  16   BRA $02:D928      ; Join the slot cleanup after restoring DBR.
```

### 02:D917

Rearm the source before releasing the slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Force a word index for the complete source offset.
02:D91B   8  16   LDX $0C
02:D91D   8  16   BEQ $02:D928      ; Skip an absent link.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Select the bank containing compact camera rows.
02:D924   8  16   STZ $0000,X       ; Clear only the marker byte. A later camera scan can admit this row again.
02:D927   8  16   PLB               ; Restore DBR and fall through to the shared release.
```

### 02:D928

Release slot storage without touching a source marker on direct entry.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8  16   REP #$20          ; A direct entry bypasses both source policies. Linked entries have word indices. This tail never uses X.
02:D92A  16  16   STZ $00           ; Clear the leading word first, making the slot free for a later search.
02:D92C  16  16   STZ $02           ; Clear two additional local bytes at offsets two and three.
02:D92E  16  16   STZ $0E           ; Clear the final word. Offsets $04 through $0D, including the old link, remain in memory.
02:D930  16  16   SEP #$20          ; Return with byte A, leaving the incoming index width unchanged.
02:D932   8  16   RTL               ; When reached by a tail jump from an event, RTL resumes the short veneer at its RTS.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-event-review.md`
- `docs/levels/x3-open-event-audit.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`

## Open questions

- The four caller sequences establish local order. Other scheduling paths and the update timing of children created inside an active pass were not measured. A later address is still ahead of the ascending cursor, while an earlier address has already been visited.
- The inventory has 35 directory words from ID $00 through $22. Neither dispatcher checks that range. The two immediate returns do not free an occupied slot themselves. No placement or dynamic invocation is implied by a directory entry.
- The repository coverage matrix counts 17 placed IDs across 673 X3 records. The managed reservation branch alone does not establish identical order, marker lifetime, restricted-pass behavior or coverage for all placements. This is a static comparison without an emulator or managed runtime test.
- The counter increment and decrement are examples from separate control paths. Exact gameplay causes, all writers of $1F2A and conditions for retrying an unclaimed camera row remain outside this review.
