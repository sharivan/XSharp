# X2 — Strike Chain rope coordinates and link lifetime

X2 USA ordinary and charged hooks publish the same 20-byte WRAM layout. A shared integer Y at $7F:B800 precedes nine integer X words from gun to hook. In binary arithmetic each midpoint is ((a + b) & $FFFF) >> 1. Seven such operations write indexes 4, 6, 7, 5, 2, 1 and 3 in that order. With gun 120 and hook 125, index 5 becomes 122 from midpoints 122 and 123. Direct interpolation rounded down would give 123. Both allocators request indexes 8 down to 0 and stop at the first miss, retaining the hook end of a partial rope. The publisher still writes every X when Y is $FFFF, but preserves this removal marker. Actor $03 checks it before reading X. These are static CPU-side results.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hook direct page | +$02 | 1 | Phase byte. A resulting phase $06 bypasses both follow calculations but still publishes new X words. | `01:98C2`, `01:98C6`, `01:A748`, `01:A74C` |
| Hook direct page | +$05 | 2 | Integer hook X in pixels, the source of index 8 and the hook-side midpoint tree. | `01:9ACC`, `01:9AD3`, `01:9ADA`, `01:9B07` |
| Hook direct page | +$08 | 2 | Integer hook Y in pixels. The shared table receives this value unless its previous Y is already $FFFF. | `01:9897`, `01:A719`, `01:9A98`, `01:9B14` |
| Hook direct page | +$11 | 1 | Flags copied to each allocated segment in both forms. | `01:9AB4`, `01:9AB6`, `01:A8D3`, `01:A8D5` |
| Hook direct page | +$39 | 2 | Integer gun X returned by $9B29 and cached across the data-bank switch for midpoint calculations. | `01:9AC2`, `01:9AEF`, `01:9AF6` |
| Low WRAM | $0002 | 2 | Scratch displacement in integer pixels, sign-extended by setting the high byte to zero or $FF. | `01:9A81`, `01:9A87`, `01:9A8C`, `01:9A95` |
| Low WRAM | $09E0 | 2 | Current integer player Y used to refresh the hook when it is free to follow. | `01:9A91` |
| Low WRAM | $1F44 | 1 | Byte offset into the current muzzle displacement data. No rescaling in this routine. | `01:9A7E` |
| Pose data in the incoming DBR | $B5F7,X | 1 | Signed vertical offset in pixels. With the normal $06 data bank and offset zero, $06:B5F7 is $FD, or minus three. | `01:9A84` |
| Rope table at $7F:B800 | +$00 | 2 | One shared integer Y in pixels. $FFFF retires links, survives the update tail and can be replaced by a fresh hook's initialization. | `01:9899`, `01:A71B`, `01:9B0C`, `01:9B12`, `01:9B16`, `01:84C1`, `01:84C4` |
| Rope table at $7F:B800 | +$02 | 18 | Nine little-endian integer X words, stride two bytes. Gun at index 0 and hook at index 8. Each inner word is a separately truncated midpoint of its parents. | `01:9AC8`, `01:9ACF`, `01:9AD6`, `01:9ADD`, `01:9AE8`, `01:9AF2`, `01:9AF9`, `01:9B04`, `01:9B09`, `01:84D7` |
| Small record at $0B48 + $20 * slot | +$00 | 1 | Activation byte. Allocation requires this and +$01 to be zero, while the update scan reads only this byte. Slot numbers range from 0 through 11. | `00:DAB6`, `01:9AA8`, `01:A8C5`, `00:D10F`, `00:DB5E` |
| Small record at $0B48 + $20 * slot | +$01 | 1 | Link initialization state. Starts at zero and becomes one on first visit. A 16-bit clear removes both header bytes. | `01:849D`, `01:84A1`, `00:DB5E` |
| Small record at $0B48 + $20 * slot | +$05 | 2 | Integer X copied from the selected node, leaving the slot's fractional byte at +$04 untouched. | `01:84D7`, `01:84DA` |
| Small record at $0B48 + $20 * slot | +$08 | 2 | Integer Y copied from the shared word, preserving +$07. | `01:84C1`, `01:84CE` |
| Small record at $0B48 + $20 * slot | +$0A | 1 | Actor type $03 indexes the trampoline directory with offset $06. | `01:9AAD`, `01:A8CA`, `00:D153`, `00:D155` |
| Small record at $0B48 + $20 * slot | +$0B | 1 | Bits 0 through 6 identify the node. Bit 7 selects charged animation. Producers emit $08 through $00 or $88 through $80. Reading a word and masking $007F also drops +$0C. | `01:9AB1`, `01:A8CE`, `01:A8D0`, `01:84B1`, `01:84D0`, `01:84D2` |
| Small record at $0B48 + $20 * slot | +$11 | 1 | Copy of the parent flags at allocation. | `01:9AB6`, `01:A8D5` |
| Small record at $0B48 + $20 * slot | +$16 | 1 | Animation group $47. The packed index's high bit selects the specific script. | `01:84AD`, `01:84B1`, `01:84B7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:9908` | `9D 9A` | `01` | `01:9A9D` | `01:9907` | Successful ordinary launch requests the link slots. |
| `01:990B` | `BF 9A` | `01` | `01:9ABF` | `01:990A` | Ordinary launch publishes immediately after the allocation attempt. |
| `01:A78E` | `BA A8` | `01` | `01:A8BA` | `01:A78D` | Successful charged launch requests slots with charged indexes. |
| `01:A791` | `BF 9A` | `01` | `01:9ABF` | `01:A790` | Charged launch uses exactly the same coordinate publisher. |
| `01:98CC` | `7E 9A` | `01` | `01:9A7E` | `01:98CB` | Ordinary nonlatched vertical follow. |
| `01:98CF` | `BF 9A` | `01` | `01:9ABF` | `01:98CE` | Ordinary unconditional post-phase publication. |
| `01:A752` | `7E 9A` | `01` | `01:9A7E` | `01:A751` | Charged nonlatched vertical follow. |
| `01:A755` | `BF 9A` | `01` | `01:9ABF` | `01:A754` | Charged unconditional post-phase publication. |
| `01:9AC0` | `29 9B` | `01` | `01:9B29` | `01:9ABF` | Obtain the current horizontal gun position. The callee returns with 16-bit A. |
| `01:9A33` | `1D 9B` | `01` | `01:9B1D` | `01:9A32` | Ordinary cleanup writes the removal marker. |
| `01:A89D` | `1D 9B` | `01` | `01:9B1D` | `01:A89C` | Charged cleanup writes the same marker. |
| `01:9AA3` | `B1 DA 00` | encoded | `00:DAB1` | `01:9AA2` | Ordinary scan of the twelve small records. |
| `01:A8C0` | `B1 DA 00` | encoded | `00:DAB1` | `01:A8BF` | Charged scan of the same records. |
| `00:D114` | `4D D1` | `00` | `00:D14D` | `00:D113` | Enter the small-object dispatch from the active slot scan. |
| `00:F9F0` | `0F FA` | `00` | `00:FA0F` | `00:D157` | Type $03 selects the word at $F9EA + 2 * 3 in the execution bank, shown via bank $00. |
| `00:FA10` | `9D 84 01` | encoded | `01:849D` | `00:FA0F` | Trampoline passes the current record to the link controller. |
| `01:84CB` | `5C DB 00` | encoded | `00:DB5C` | `01:84CA` | A segment seeing $FFFF jumps directly to record release. |
| `01:84E4` | `59 D8 00` | encoded | `00:D859` | `01:84E3` | Live links transfer to the common presentation routine after consuming their node. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:9897

Ordinary hook initialization after REP #$20 at $987B.

```asm
; Source    M   X   Instruction       Interpretation
01:9897  16   8   LDA $08           ; Read the hook's integer Y in M16.
01:9899  16   8   STA $7FB800       ; Initialize the full shared word directly in bank $7F, replacing a prior removal marker.
01:989D  16   8   SEP #$20          ; Restore M8 for the rest of initialization.
```

### 01:A719

Charged hook initialization after REP #$20 at $A6FD.

```asm
; Source    M   X   Instruction       Interpretation
01:A719  16   8   LDA $08           ; Use the charged hook's initial integer Y.
01:A71B  16   8   STA $7FB800       ; Initialize the very same shared word as the ordinary hook.
01:A71F  16   8   SEP #$20          ; Restore M8.
```

### 01:9904

Ordinary launch, following a successful initial probe.

```asm
; Source    M   X   Instruction       Interpretation
01:9904   8   8   JSR $9C01         ; The placement routine returns with M8/X8.
01:9907   8   8   JSR $9A9D         ; Request ordinary segment actors, starting at index 8.
01:990A   8   8   JSR $9ABF         ; Publish immediately even when the segment allocator stopped early.
```

### 01:A78A

Charged launch after the initial probe.

```asm
; Source    M   X   Instruction       Interpretation
01:A78A   8   8   JSR $9C01         ; Apply the current gun placement.
01:A78D   8   8   JSR $A8BA         ; Request charged links in descending index order.
01:A790   8   8   JSR $9ABF         ; Publish immediately using the common geometry routine.
```

### 01:98C2

Ordinary phase handler has returned in M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
01:98C2   8   8   LDA $02
01:98C4   8   8   CMP #$06
01:98C6   8   8   BEQ $01:98CE      ; Phase $06 skips horizontal and vertical follow but still rebuilds the rope.
01:98C8   8   8   JSR $9A4D         ; Apply horizontal player displacement and the reference clamp.
01:98CB   8   8   JSR $9A7E         ; Apply the signed vertical gun offset.
01:98CE   8   8   JSR $9ABF         ; Use the resulting hook position. Successful launch also published once inside the handler.
01:98D1   8   8   JML $00D859       ; Transfer to the shared presentation service.
```

### 01:A748

Charged common update after the phase checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
01:A748   8   8   LDA $02
01:A74A   8   8   CMP #$06
01:A74C   8   8   BEQ $01:A754      ; Keep the latched position in phase $06.
01:A74E   8   8   JSR $9A4D         ; Otherwise update integer X.
01:A751   8   8   JSR $9A7E         ; Follow player Y using the same offset helper as the ordinary hook.
01:A754   8   8   JSR $9ABF         ; All these paths rebuild coordinates from the current gun and hook.
01:A757   8   8   JML $00D859       ; Transfer to the shared presentation service.
```

### 01:9A7E

Compute integer hook Y from the current pose without touching its fractional byte.

```asm
; Source    M   X   Instruction       Interpretation
01:9A7E   8   8   LDX $1F44         ; Load the 8-bit byte offset from $1F44. There is no shift or bounds test here.
01:9A81   8   8   STZ $0003         ; Start the high byte of the scratch displacement at zero.
01:9A84   8   8   LDA $B5F7,X       ; Read the signed Y component at DBR:$B5F7 + X, adjacent to the X magnitude read by $9B29.
01:9A87   8   8   STA $0002         ; Store the low byte in absolute scratch. STA preserves the load's sign flag.
01:9A8A   8   8   BPL $01:9A8F      ; Nonnegative offsets already have a zero high byte.
01:9A8C   8   8   DEC $0003         ; A negative offset needs a high byte of $FF.
01:9A8F   8   8   REP #$20          ; Widen only A. The index remains 8-bit.
01:9A91  16   8   LDA $09E0         ; Read the player's current integer Y.
01:9A94  16   8   CLC
01:9A95  16   8   ADC $0002         ; Add the sign-extended displacement modulo 65536.
01:9A98  16   8   STA $08           ; Write +$08..09 and leave +$07 unchanged.
01:9A9A  16   8   SEP #$20          ; The next helper receives M8/X8.
01:9A9C   8   8   RTS
```

### 01:9ABF

Enter the publisher in M8/X8 from either hook.

```asm
; Source    M   X   Instruction       Interpretation
01:9ABF   8   8   JSR $9B29         ; $9B29 reads the indexed X magnitude, chooses sign from facing and adds player X. Its RTS at $9B46 leaves M16/X8.
```

### 01:9AC2

Publish integer X positions by recursive unsigned midpoint subdivision, then conditionally refresh shared Y.

```asm
; Source    M   X   Instruction       Interpretation
01:9AC2  16   8   STA $39           ; Cache the returned gun X as a word in the hook's direct page.
01:9AC4  16   8   PEA $067F         ; Push literal $067F. The next two PLBs consume $7F and $06 in order.
01:9AC7  16   8   PLB               ; DBR becomes $7F for absolute table accesses. Direct-page +$05 and +$39 still address the hook.
01:9AC8  16   8   STA $B802         ; X[0] is gun X.
01:9ACB  16   8   CLC               ; Clear carry before adding. Every later midpoint also begins with a separate CLC.
01:9ACC  16   8   ADC $05           ; Add the integer hook X to gun X in M16.
01:9ACE  16   8   LSR A             ; LSR shifts in zero, discarding the addition's carry-out and the sum's low bit.
01:9ACF  16   8   STA $B80A         ; X[4] = mid(X[0], hook).
01:9AD2  16   8   CLC
01:9AD3  16   8   ADC $05
01:9AD5  16   8   LSR A
01:9AD6  16   8   STA $B80E         ; X[6] = mid(X[4], hook).
01:9AD9  16   8   CLC
01:9ADA  16   8   ADC $05
01:9ADC  16   8   LSR A
01:9ADD  16   8   STA $B810         ; X[7] = mid(X[6], hook).
01:9AE0  16   8   LDA $B80A         ; Reload the center to fill the remaining hook-side gap.
01:9AE3  16   8   CLC
01:9AE4  16   8   ADC $B80E
01:9AE7  16   8   LSR A
01:9AE8  16   8   STA $B80C         ; X[5] = mid(X[4], X[6]).
01:9AEB  16   8   LDA $B80A
01:9AEE  16   8   CLC
01:9AEF  16   8   ADC $39           ; The gun-side split uses the cached direct-page word.
01:9AF1  16   8   LSR A
01:9AF2  16   8   STA $B806         ; X[2] = mid(X[4], X[0]).
01:9AF5  16   8   CLC
01:9AF6  16   8   ADC $39
01:9AF8  16   8   LSR A
01:9AF9  16   8   STA $B804         ; X[1] = mid(X[2], X[0]).
01:9AFC  16   8   LDA $B80A
01:9AFF  16   8   CLC
01:9B00  16   8   ADC $B806
01:9B03  16   8   LSR A
01:9B04  16   8   STA $B808         ; X[3] = mid(X[4], X[2]).
01:9B07  16   8   LDA $05
01:9B09  16   8   STA $B812         ; X[8] is the integer hook X, copied exactly.
01:9B0C  16   8   LDA $B800         ; Check the previous shared Y only after writing every X word.
01:9B0F  16   8   CMP #$FFFF
01:9B12  16   8   BEQ $01:9B19      ; Preserve $FFFF on a simultaneous removal request so the common tail cannot reactivate the rope.
01:9B14  16   8   LDA $08
01:9B16  16   8   STA $B800         ; Otherwise replace Y with the hook's current integer Y.
01:9B19  16   8   PLB               ; Load DBR=$06 from the other byte of the literal, independent of incoming DBR.
01:9B1A  16   8   SEP #$20          ; Narrow A again. X has stayed 8-bit throughout.
01:9B1C   8   8   RTS
```

### 01:9A32

Ordinary cleanup entry.

```asm
; Source    M   X   Instruction       Interpretation
01:9A32   8   8   JSR $9B1D         ; Call the shared writer of $FFFF at $7F:B800 before releasing the hook.
```

### 01:A89C

Charged cleanup entry.

```asm
; Source    M   X   Instruction       Interpretation
01:A89C   8   8   JSR $9B1D         ; Use the same removal word for charged links.
```

### 01:9A9D

Ordinary small-actor requests. The hook remains the direct page.

```asm
; Source    M   X   Instruction       Interpretation
01:9A9D   8   8   REP #$10          ; Select 16-bit indexes while A remains 8-bit.
01:9A9F   8  16   LDY #$0008        ; Index 8 is the hook end.
01:9AA2   8  16   JSL $00DAB1       ; Scan for the first available slot. Success sets Z and returns its address in X.
01:9AA6   8  16   BNE $01:9ABC      ; Failure terminates allocation immediately. Earlier links remain allocated.
01:9AA8   8  16   INC $0000,X       ; Increment the low byte of the free slot's zero header, leaving its routine byte zero.
01:9AAB   8  16   LDA #$03
01:9AAD   8  16   STA $000A,X       ; Store actor type $03.
01:9AB0   8  16   TYA
01:9AB1   8  16   STA $000B,X       ; Store index 8 through 0 with bit 7 clear.
01:9AB4   8  16   LDA $11
01:9AB6   8  16   STA $0011,X       ; Copy the hook flags to the new actor.
01:9AB9   8  16   DEY
01:9ABA   8  16   BPL $01:9AA2      ; After index zero, DEY gives $FFFF and ends the loop.
01:9ABC   8  16   SEP #$10          ; Both completion and failure return with M8/X8.
01:9ABE   8   8   RTS
```

### 01:A8BA

Charged allocation uses the same pool and encodes the charged flag in each index.

```asm
; Source    M   X   Instruction       Interpretation
01:A8BA   8   8   REP #$10          ; Widen both indexes only.
01:A8BC   8  16   LDY #$0008        ; Start at index 8.
01:A8BF   8  16   JSL $00DAB1       ; Request one free slot at a time.
01:A8C3   8  16   BNE $01:A8DB      ; A nonzero result stops allocation without undoing previous writes.
01:A8C5   8  16   INC $0000,X       ; Activate the slot with a byte increment.
01:A8C8   8  16   LDA #$03
01:A8CA   8  16   STA $000A,X       ; Use the ordinary link actor type $03.
01:A8CD   8  16   TYA
01:A8CE   8  16   ORA #$80          ; Set bit 7 in A after copying Y. The actual loop counter stays unchanged.
01:A8D0   8  16   STA $000B,X       ; Store $88 through $80 when all slots are available.
01:A8D3   8  16   LDA $11
01:A8D5   8  16   STA $0011,X       ; Copy the parent's flags.
01:A8D8   8  16   DEY
01:A8D9   8  16   BPL $01:A8BF      ; Repeat through index 0.
01:A8DB   8  16   SEP #$10          ; Restore 8-bit indexes on either exit.
01:A8DD   8   8   RTS
```

### 00:DAB1

First-free scan called with M8/X16 by both allocators.

```asm
; Source    M   X   Instruction       Interpretation
00:DAB1   8  16   REP #$30          ; Select M16/X16, leaving the caller's Y counter intact.
00:DAB3  16  16   LDX #$0B48        ; Start at the first small-object record.
00:DAB6  16  16   LDA $0000,X       ; Read both the active byte and routine byte as one word.
00:DAB9  16  16   BEQ $00:DAFF      ; Only an entirely zero word qualifies. Branch to the shared success exit with X still pointing at the record.
00:DABB  16  16   TXA
00:DABC  16  16   CLC
00:DABD  16  16   ADC #$0020        ; Advance by $20 bytes.
00:DAC0  16  16   TAX
00:DAC1  16  16   CPX #$0CC8
00:DAC4  16  16   BCC $00:DAB6      ; Continue below $0CC8. The twelve candidates are $0B48 through $0CA8.
00:DAC6  16  16   SEP #$20          ; Failure restores only M8.
00:DAC8   8  16   LDA #$01          ; Return A=1 and Z clear with 16-bit indexes.
00:DACA   8  16   RTL
```

### 00:DAFF

Found a free small slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z, preserving X16 and the slot address. The caller uses BNE to detect failure.
00:DB01   8  16   RTL               ; Return without allocating. The requesting loop marks the slot in use.
```

### 00:D107

Small-actor update scan over the same twelve records. Widths before SEP #$30 are normalized locally.

```asm
; Source    M   X   Instruction       Interpretation
00:D107   8   8   REP #$20          ; Force 16-bit A before loading the first direct-page address. Incoming X width does not affect this prefix.
00:D109  16   8   LDA #$0B48
00:D10C  16   8   TCD               ; Set D to the current record.
00:D10D  16   8   SEP #$30          ; Normalize to M8/X8 before testing the active byte.
00:D10F   8   8   LDA $00
00:D111   8   8   BEQ $00:D116      ; Skip an inactive record. This byte test differs from the allocator's word test.
00:D113   8   8   JSR $D14D         ; Dispatch the current record using a near call.
00:D116   8   8   REP #$21          ; Clear M and carry for the stride. A deleted link can return with X16, which affects no operand before the next SEP #$30.
00:D118  16   8   TDC
00:D119  16   8   ADC #$0020        ; Use a $20-byte stride.
00:D11C  16   8   CMP #$0CC8
00:D11F  16   8   BCC $00:D10C      ; Reenter at TCD for each address below $0CC8.
00:D121  16   8   SEP #$30          ; Normalize both widths on loop exit.
00:D123   8   8   RTS
```

### 00:D14D

Small-actor directory lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:D14D   8   8   SEP #$20          ; A is explicitly narrowed, X is already 8-bit from the scan.
00:D14F   8   8   LDA #$80
00:D151   8   8   TRB $0E           ; Clear bit 7 of the per-record +$0E byte.
00:D153   8   8   LDA $0A           ; Read the actor type.
00:D155   8   8   ASL A             ; Double $03 to get the byte offset $06.
00:D156   8   8   TAX
00:D157   8   8   JMP ($F9EA,X)     ; Use the program-bank word at $F9EA + $06, expressed here in the bank $00 LoROM view.
```

### 00:FA0F

Type $03 trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:FA0F   8   8   JSL $01849D       ; Long call into bank $01 with the small record still in D.
00:FA13   8   8   RTS               ; After the handler's long return, resume the small-object scan by RTS.
```

### 01:849D

Initialize a segment once and test the shared rope lifetime on every visit.

```asm
; Source    M   X   Instruction       Interpretation
01:849D   8   8   LDX $01
01:849F   8   8   BNE $01:84BB      ; A nonzero routine bypasses one-time initialization.
01:84A1   8   8   INC $01           ; Mark this link initialized.
01:84A3   8   8   LDA #$02
01:84A5   8   8   STA $18           ; Set the slot's +$18 parameter to 2.
01:84A7   8   8   LDA #$04
01:84A9   8   8   STA $12           ; Set +$12 to 4.
01:84AB   8   8   LDA #$47
01:84AD   8   8   STA $16           ; Select the chain's animation group $47.
01:84AF   8   8   LDA #$04
01:84B1   8   8   LDX $0B           ; Read the packed index as an 8-bit value to test its sign.
01:84B3   8   8   BPL $01:84B7      ; A clear charged flag keeps selector $04.
01:84B5   8   8   LDA #$0A          ; A set flag selects $0A.
01:84B7   8   8   JSL $08C690       ; Initialize this actor's own animation state.
01:84BB   8   8   REP #$30          ; Force M16/X16 for the coordinate reads.
01:84BD  16  16   PEA $067F         ; Stage a switch to bank $7F followed by a return to $06.
01:84C0  16  16   PLB               ; Select the shared table's data bank.
01:84C1  16  16   LDA $B800         ; Read the shared Y word before indexing any X coordinate.
01:84C4  16  16   CMP #$FFFF
01:84C7  16  16   BNE $01:84CE      ; Any Y other than $FFFF enters the live-link path.
01:84C9  16  16   PLB               ; Reload DBR=$06 on the removal path.
01:84CA  16  16   JML $00DB5C       ; Tail transfer to the slot cleanup routine in M16/X16 without advancing or presenting the link.
```

### 01:84CE

Consume one live segment coordinate and advance the link's own animation.

```asm
; Source    M   X   Instruction       Interpretation
01:84CE  16  16   STA $08           ; Copy only the integer Y word and retain the slot's +$07 fraction.
01:84D0  16  16   LDA $0B           ; M16 reads the packed index and adjacent byte together.
01:84D2  16  16   AND #$007F        ; Discard the upper byte and the charged bit. Valid producers supply indexes 0 through 8.
01:84D5  16  16   ASL A             ; Multiply by two to index 16-bit words.
01:84D6  16  16   TAX
01:84D7  16  16   LDA $B802,X       ; Read $7F:B802 + 2 * index, ending at $7F:B812.
01:84DA  16  16   STA $05           ; Copy integer X without touching the slot's +$04 fraction.
01:84DC  16  16   PLB               ; Set DBR back to $06 on the live path.
01:84DD  16  16   SEP #$30          ; Restore M8/X8 for the two shared services.
01:84DF   8   8   JSL $08C673       ; Advance the link animation, including on its first live update.
01:84E3   8   8   JML $00D859       ; Tail transfer to the shared presentation routine.
```

### 00:DB5C

Small-record release entered by the sentinel branch.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C  16  16   REP #$20          ; Use 16-bit stores on the current direct page.
00:DB5E  16  16   STZ $00           ; Clear both header bytes so this record qualifies for the next allocation scan.
00:DB60  16  16   STZ $02           ; Also clear +$02..03.
00:DB62  16  16   STZ $0E           ; Clear +$0E..0F. No position bytes are cleared in this path.
00:DB64  16  16   SEP #$20          ; Restore M8. X stays 16-bit until the outer scan normalizes widths.
00:DB66   8  16   RTL               ; Return through the type $03 trampoline.
```

## Sources

- `docs/parity/native-code/x2/x2-strike-chain.md`
- `docs/parity/x2-strike-chain/README.md`
- `EnemyExtractor/PlayerWeaponExtractor.StrikeChain.cs`
- `XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs`
- `XSharpShared/Engine/Players/X2/X2StrikeChainSegmentControl.cs`
- `XSharp/Engine/NativeStrikeChain.cs`
- `XSharp/Engine/Entities/Effects/X2StrikeChainSegment.cs`
- `XSharp.Tests/X2StrikeChainTests.cs`

## Open questions

- The reviewed $00 and $01 addresses describe CPU code in the ROM mapping. The $7F:B800 region contains writable coordinate data. No executable relocation into that table is implied. The incoming data bank for pose reads is assumed to be $06 on the normal route. The allowed pose-index range and its upstream producer were not established here.
- X2StrikeChainControl.SegmentOrigin uses the same wrapped midpoint rule. X2StrikeChainTests uses the 118-to-178 case. Additional discriminating arithmetic inputs are 120 to 125 for repeated truncation and $8000 to $8002 for 16-bit carry loss, which makes the central X equal to 1.
- The native link sees shared Y=$FFFF as removal regardless of how it arose. X2StrikeChainSegment uses the owning controller's RopeActive flag, while NativeStrikeChain models the twelve slots only when UseOriginalObjectSlots is enabled. Whether a live hook can reach Y=$FFFF or overlap another owner in normal play is unverified.
- This review traces coordinate publication, record lifetime and the handoff to presentation. It does not measure update order across subsystems, visible frames, camera transforms or final screen pixels. No emulator or managed test suite was run.
