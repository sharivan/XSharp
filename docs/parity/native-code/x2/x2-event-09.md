# X2 — Checkpoint-zero burst and child attachment checks

Static X2 USA review, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 2 selector $09 has no direct placement among the 529 type 2 rows in the 13 packaged X2 streams, stages 0 through 12. If dispatched with +$01 zero, it checks the checkpoint once, aborting on any nonzero value. Accepted initialization immediately runs the first of ten updates. Each update attempts at most three pool allocations, consuming four random draws per success and none on failure. The last update issues a command and retires even when no allocation succeeds. Coordinates are generated without reading an event position. The spawned scene selector $03 subsequently validates a pointer at +$1E that this producer never sets. Its normal handler may retire the child or replace both generated coordinates. This is a conditional native path, with no established visible effect or stage activation. The $80 directory and scheduler addresses below use the ROM mirror of bank $00. The dispatch SEP instructions establish byte A and indices. The allocator changes the index width, and the RNG saves and restores the caller's status.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 direct page, $1D18 + $10*i for i=0..15 | +$00 | 1 | Status. Nonzero admits the ordinary pass. The restricted pass requires bit 7. The clear helper zeros this byte and +$01 as a word. | `80:D066`, `80:D087`, `00:DB5E` |
| Type 2 direct page, $1D18 + $10*i for i=0..15 | +$01 | 1 | Started latch. A zero value checks the checkpoint and initializes the burst. A nonzero value skips that gate. | `01:FB4B`, `01:FB4F`, `00:DB5E` |
| Type 2 direct page, $1D18 + $10*i for i=0..15 | +$03 | 1 | Low Y bias. Starts at zero, rises by six after each odd remaining count and is added without propagating carry into the fixed high byte. | `01:FB5E`, `01:FB97`, `01:FBD0`, `01:FBD5` |
| Type 2 direct page, $1D18 + $10*i for i=0..15 | +$0A | 1 | Byte selector doubled for the type 2 directory. Index $09 selects the reviewed veneer. | `80:D06A`, `80:D08B` |
| Type 2 direct page, $1D18 + $10*i for i=0..15 | +$0B | 1 | Countdown in scheduled handler updates. Any incoming parameter is overwritten with ten upon accepted initialization. A full pool still costs one update. | `01:FB5C`, `01:FBBD`, `01:FBCB` |
| Low WRAM mirror | $1FB4 | 1 | Current checkpoint index. The parent tests for equality with zero only when its started latch is clear. | `01:FB51`, `01:FB54` |
| Low WRAM mirror | $09D6 | 2 | Shared PRNG seed. The low byte of the updated seed supplies all the masked values used by this event. | `08:CB45`, `08:CB4A`, `08:CB50`, `08:CB54`, `08:CB57` |
| Scene slot, $1818 + $20*j for j=0..39 | +$00 | 2 | A zero status/state word is required for allocation. The parent increments only status, leaving initial state zero. | `00:DA9C`, `01:FB6A`, `80:D010`, `01:E6C8` |
| Scene slot, $1818 + $20*j for j=0..39 | +$05 | 2 | Generated integer X = 128 plus or minus a five-bit magnitude. A valid link subsequently replaces it. | `01:FBB5`, `01:E713` |
| Scene slot, $1818 + $20*j for j=0..39 | +$08 | 2 | Generated integer Y = $0200 OR ((bias plus or minus a four-bit magnitude) AND $FF). The high byte is written independently. A valid link subsequently replaces both bytes. | `01:FB99`, `01:FB9E`, `01:E718` |
| Scene slot, $1818 + $20*j for j=0..39 | +$0A | 1 | Scene selector $03 indexes the $F653 table, distinct from type 2 selector $03. | `01:FB6F`, `80:D018` |
| Scene slot, $1818 + $20*j for j=0..39 | +$0B | 1 | First random parameter, 16 through 79. No direct read of this parameter appears in the reviewed child body. | `01:FB7B` |
| Scene slot, $1818 + $20*j for j=0..39 | +$1C | 2 | Second random parameter, zero-extended from seven bits. It does not initialize the following link word. | `01:FB84`, `01:FB87` |
| Scene slot, $1818 + $20*j for j=0..39 | +$1E | 2 | Existing link word used as a low-memory absolute index. Neither the header-only allocator nor the ten-update producer writes it. | `01:E6CF`, `01:E6F9` |
| Record selected by scene +$1E | +$00 | 1 | Linked status must be nonzero. | `01:E6FB`, `01:E6FE` |
| Record selected by scene +$1E | +$0A | 1 | Linked id must equal $04. | `01:E700`, `01:E703`, `01:E705` |
| Record selected by scene +$1E | +$27 | 1 | Only the low seven bits participate in the third nonzero test. | `01:E707`, `01:E70A`, `01:E70C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F84A` | `A7 F8` | `80` | `80:F8A7` | `80:D06E` | Entry $09 of 35, at $F838 + 2*$09. The restricted dispatch at $80:D08F uses this same table. |
| `80:F8A8` | `4B FB 01` | encoded | `01:FB4B` | `80:F8A7` | Long operand of the verified selector $09 veneer. |
| `01:FB57` | `5C DB 00` | encoded | `00:DB5C` | `01:FB56` | Retire on a nonzero initial checkpoint. |
| `01:FB65` | `97 DA 00` | encoded | `00:DA97` | `01:FB64` | Direct call to the scene pool allocator. |
| `01:FBC4` | `49 85 00` | encoded | `00:8549` | `01:FBC3` | Shared command request entry used only on normal expiry. |
| `01:FBC8` | `5C DB 00` | encoded | `00:DB5C` | `01:FBC7` | Normal completion tail-calls the header clearing helper. |
| `01:FB73` | `42 CB 08` | encoded | `08:CB42` | `01:FB72` | Shared RNG call for the child record. |
| `01:FB7F` | `42 CB 08` | encoded | `08:CB42` | `01:FB7E` | Shared RNG call for the child record. |
| `01:FB8B` | `42 CB 08` | encoded | `08:CB42` | `01:FB8A` | Shared RNG call for the child record. |
| `01:FBA4` | `42 CB 08` | encoded | `08:CB42` | `01:FBA3` | Shared RNG call for the child record. |
| `80:F659` | `EA F6` | `80` | `80:F6EA` | `80:D01C` | Scene id $03 uses the word at $F653 + 2*3, selected after the scene scan installs the child direct page. |
| `80:F6EB` | `BE E6 01` | encoded | `01:E6BE` | `80:F6EA` | Scene handler reached by the child's selector $03. |
| `01:E6E1` | `E5 E6` | `01` | `01:E6E5` | `01:E6CA` | State zero initializes then immediately validates the link. |
| `01:E6E3` | `F7 E6` | `01` | `01:E6F7` | `01:E6CA` | State two rechecks the same link each update. |
| `01:E724` | `5C DB 00` | encoded | `00:DB5C` | `01:E723` | Clear the current child rather than the parent because D has changed. |
| `01:E6C6` | `21 E7` | `01` | `01:E721` | `01:E6C5` | Early local clear call when $1F5E equals two. |
| `01:E6DD` | `59 D8 00` | encoded | `00:D859` | `01:E6DC` | Tail jump to the narrow admission gate only if the child is still active. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D05E

Ordinary processing visits the sixteen type 2 slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D05E   8   8   REP #$20
80:D060  16   8   LDA #$1D18        ; First direct-page base is $1D18.
80:D063  16   8   TCD               ; Install the current slot as D.
80:D064  16   8   SEP #$30          ; Force byte A and byte indices before reading the header.
80:D066   8   8   LDA $00
80:D068   8   8   BEQ $80:D071      ; Skip an empty slot. Any nonzero low header byte runs here.
80:D06A   8   8   LDA $0A
80:D06C   8   8   ASL A             ; Double selector +$0A for a two-byte table entry.
80:D06D   8   8   TAX
80:D06E   8   8   JSR ($F838,X)     ; JSR through the bank-local table. Selector $09 reads $80:F84A.
80:D071   8   8   REP #$21          ; Widen A and clear carry after the veneer returns.
80:D073  16   8   TDC
80:D074  16   8   ADC #$0010        ; Advance D by $10 bytes.
80:D077  16   8   CMP #$1E18
80:D07A  16   8   BCC $80:D063      ; Continue below the exclusive $1E18 limit.
80:D07C  16   8   SEP #$30          ; Restore byte widths.
80:D07E   8   8   RTS
```

### 80:D07F

Restricted processing uses the same directory with a sign-bit gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D07F   8   8   REP #$20
80:D081  16   8   LDA #$1D18        ; Start at the same $1D18 base.
80:D084  16   8   TCD               ; Install the slot base.
80:D085  16   8   SEP #$30          ; Use byte A and indices.
80:D087   8   8   LDA $00
80:D089   8   8   BPL $80:D092      ; Skip every slot whose status bit 7 is clear. This differs from the ordinary pass.
80:D08B   8   8   LDA $0A
80:D08D   8   8   ASL A             ; Double the selector.
80:D08E   8   8   TAX
80:D08F   8   8   JSR ($F838,X)     ; Use the same $F838 word table as the ordinary pass.
80:D092   8   8   REP #$21
80:D094  16   8   TDC
80:D095  16   8   ADC #$0010        ; Move to the next $10-byte record.
80:D098  16   8   CMP #$1E18
80:D09B  16   8   BCC $80:D084      ; Repeat below $1E18.
80:D09D  16   8   SEP #$30          ; Restore byte widths.
80:D09F   8   8   RTS
```

### 80:F8A7

Bridge from the indexed short call to the long event handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F8A7   8   8   JSL $01FB4B       ; Call the selector $09 root in bank $01. D still points to the $10-byte type 2 slot.
80:F8AB   8   8   RTS               ; Return to the slot iterator after the handler's RTL.
```

### 01:FB4B

Test the checkpoint only on initial entry.

```asm
; Source    M   X   Instruction       Interpretation
01:FB4B   8   8   LDA $01
01:FB4D   8   8   BNE $01:FB60      ; A nonzero latch resumes the emission loop without another checkpoint test.
01:FB4F   8   8   INC $01           ; Set the zero latch to one.
01:FB51   8   8   LDA $1FB4         ; Read the current checkpoint as a byte.
01:FB54   8   8   BEQ $01:FB5A      ; Only checkpoint zero reaches initialization.
01:FB56   8   8   JML $00DB5C       ; Otherwise tail-call retirement immediately. No allocation or final command occurs.
```

### 01:FB5A

Initialize the run and fall through to the first update.

```asm
; Source    M   X   Instruction       Interpretation
01:FB5A   8   8   LDA #$0A
01:FB5C   8   8   STA $0B           ; Replace the incoming parameter with a ten-update countdown.
01:FB5E   8   8   STZ $03           ; Set the low-coordinate bias to zero.
01:FB60   8   8   LDY #$03          ; Y starts at three on every update, including resumed ones.
```

### 01:FB62

Start an allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
01:FB62   8   8   SEP #$20          ; First entry has byte A and Y. The loop back edge has 16-bit A and Y. This SEP normalizes A and the allocator immediately widens both registers.
01:FB64   8   8   JSL $00DA97       ; Request the first free $20-byte scene slot. Both returns have 8-bit A and 16-bit indices. The allocator leaves Y alone.
```

### 01:FB68

Populate one child, using four RNG draws in a fixed order.

```asm
; Source    M   X   Instruction       Interpretation
01:FB68   8  16   BNE $01:FBBB      ; Z clear means no free slot. Drop the rest of this update's attempts and tick the timer.
01:FB6A   8  16   INC $0000,X       ; Claim the zero header by incrementing just its low byte.
01:FB6D   8  16   LDA #$03
01:FB6F   8  16   STA $000A,X       ; Install scene selector $03 in the new slot.
01:FB72   8  16   JSL $08CB42       ; Draw 1 supplies the low six bits before adding 16.
01:FB76   8  16   AND #$3F
01:FB78   8  16   CLC
01:FB79   8  16   ADC #$10
01:FB7B   8  16   STA $000B,X       ; Child +$0B receives a byte in $10..$4F.
01:FB7E   8  16   JSL $08CB42       ; Draw 2 supplies seven bits.
01:FB82   8  16   AND #$7F
01:FB84   8  16   STA $001C,X       ; Write the second result to child +$1C.
01:FB87   8  16   STZ $001D,X       ; Zero-extend to a word. This is not the link field at +$1E.
01:FB8A   8  16   JSL $08CB42       ; Draw 3 supplies the signed Y perturbation.
01:FB8E   8  16   AND #$1F
01:FB90   8  16   LSR A             ; Magnitude is bits 1..4. Bit 0 becomes carry.
01:FB91   8  16   BCC $01:FB96      ; Even low bits keep the positive magnitude. Odd values negate it in eight bits.
01:FB93   8  16   EOR #$FF
01:FB95   8  16   INC A
01:FB96   8  16   CLC
01:FB97   8  16   ADC $03           ; Add the current bias modulo 256.
01:FB99   8  16   STA $0008,X       ; Store only the resulting low Y byte.
01:FB9C   8  16   LDA #$02
01:FB9E   8  16   STA $0009,X       ; Force high Y to $02 independently. A negative low offset wraps within $0200..$02FF.
01:FBA1   8  16   REP #$20          ; Widen A for the X calculation.
01:FBA3  16  16   JSL $08CB42       ; Draw 4 preserves 16-bit A and indices on return.
01:FBA7  16  16   AND #$003F
01:FBAA  16  16   LSR A             ; The magnitude uses bits 1..5, and bit 0 selects the sign.
01:FBAB  16  16   BCC $01:FBB1      ; Carry clear skips the word negation.
01:FBAD  16  16   EOR #$FFFF
01:FBB0  16  16   INC A
01:FBB1  16  16   CLC
01:FBB2  16  16   ADC #$0080        ; Center the signed magnitude at 128 with carry cleared.
01:FBB5  16  16   STA $0005,X       ; Write the $0061..$009F X word. No camera or parent coordinates are added.
01:FBB8  16  16   DEY               ; Consume one of the three attempts after a successful fill.
01:FBB9  16  16   BNE $01:FB62      ; Repeat only if attempts remain. Failure jumped directly to the timer.
```

### 01:FBBB

Always tick the parent counter, including after an allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
01:FBBB  16  16   SEP #$30          ; A is word-sized after the last success or byte-sized after failure. SEP normalizes both A and indices.
01:FBBD   8   8   DEC $0B           ; Predecrement the timer once per handler invocation.
01:FBBF   8   8   BNE $01:FBCB      ; A nonzero remainder continues the bias update.
01:FBC1   8   8   LDA #$2F
01:FBC3   8   8   JSL $008549       ; On expiry send one CPU-side command request via the shared service.
01:FBC7   8   8   JML $00DB5C       ; Retire the parent without waiting for any children.
```

### 01:FBCB

Advance the bias only after odd post-decrement counts.

```asm
; Source    M   X   Instruction       Interpretation
01:FBCB   8   8   LDA $0B
01:FBCD   8   8   LSR A             ; Carry receives the remaining timer's low bit.
01:FBCE   8   8   BCC $01:FBD7      ; Even remaining counts return immediately.
01:FBD0   8   8   LDA $03
01:FBD2   8   8   CLC
01:FBD3   8   8   ADC #$06          ; Odd remainders 9, 7, 5, 3 and 1 add six after all attempts.
01:FBD5   8   8   STA $03           ; Bias values used over the ten updates are 0, 6, 6, 12, 12, 18, 18, 24, 24 and 30.
01:FBD7   8   8   RTL
```

### 00:DA97

Search forty scene slots for the first zero header word.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; REP widens both registers on entry and on every repeated attempt. Y retains the remaining count.
00:DA99  16  16   LDX #$1818        ; Scan from $1818.
00:DA9C  16  16   LDA $0000,X       ; Read both the status and state bytes together.
00:DA9F  16  16   BEQ $00:DAFF      ; A zero word takes the shared success return.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Step by $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Exclusive end $1D18 immediately precedes the type 2 pool.
00:DAAA  16  16   BCC $00:DA9C      ; Continue while X is below that boundary.
00:DAAC  16  16   SEP #$20          ; Narrow only A.
00:DAAE   8  16   LDA #$01          ; Return nonzero A with Z clear on failure.
00:DAB0   8  16   RTL
```

### 00:DAFF

Signal success while retaining the slot address in X.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and byte A. X and Y stay 16-bit. No record bytes are cleared here.
00:DB01   8  16   RTL               ; The requesting parent must initialize the slot.
```

### 00:DB5C

Clear three words in the current direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Make the following writes 16 bits wide.
00:DB5E  16   8   STZ $00           ; Clear status and state together.
00:DB60  16   8   STZ $02           ; Clear +$02 and +$03, including the parent bias.
00:DB62  16   8   STZ $0E           ; Clear +$0E and +$0F. No store clears the parameter or a child link.
00:DB64  16   8   SEP #$20          ; Narrow A before the long return.
00:DB66   8   8   RTL
```

### 08:CB42

Advance the shared seed while preserving the caller's status.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8  16   PHP               ; Save flags, including the requested A width. Draws 1..3 enter in byte A and draw 4 in word A.
08:CB43   8  16   REP #$20
08:CB45  16  16   LDA $09D6         ; Read the previous seed as a word.
08:CB48  16  16   ASL A
08:CB49  16  16   CLC
08:CB4A  16  16   ADC $09D6         ; Compute three times the seed modulo 65536, discarding the carry from the shift.
08:CB4D  16  16   XBA               ; Exchange the bytes so the product's high byte is available to the byte stores.
08:CB4E  16  16   SEP #$20
08:CB50   8  16   STA $09D7         ; Replace the high seed byte with the high byte of that wrapped product.
08:CB53   8  16   CLC
08:CB54   8  16   ADC $09D6         ; Add the original low seed byte in 8-bit arithmetic.
08:CB57   8  16   STA $09D6         ; Update the low seed byte. Every mask in this producer uses only bits from that byte.
08:CB5A   8  16   PLP               ; Restore the caller's M and X flags before RTL. Neither index register is modified.
```

### 08:CB5B

Return the RNG result at the restored width.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B   8  16   RTL               ; The first three calls return in byte A, the fourth in word A. X and Y remain word-sized.
```

### 80:D008

Locate the child through the separate ordinary scene scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Use the same $1818 base as the allocator.
80:D00D  16   8   TCD               ; Install a scene slot as D, separate from the parent direct page.
80:D00E  16   8   SEP #$30          ; Reset both widths to eight bits.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip a zero status byte.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear the display marker's high bit before dispatch.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A             ; Double scene id $03 to get offset six.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Use $F653, not the type 2 table at $F838.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Step to the next $20-byte scene record.
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Stop at $1D18, outside the scene pool.
80:D02A  16   8   SEP #$30          ; Restore byte widths.
80:D02C   8   8   RTS
```

### 80:F6EA

Call the spawned scene handler for id $03.

```asm
; Source    M   X   Instruction       Interpretation
80:F6EA   8   8   JSL $01E6BE       ; Call the attachment validator with child D.
80:F6EE   8   8   RTS               ; Return to the scene iterator.
```

### 01:E6BE

Process the child and refresh attributes from its link even after a failed validation.

```asm
; Source    M   X   Instruction       Interpretation
01:E6BE   8   8   LDA $1F5E
01:E6C1   8   8   CMP #$02
01:E6C3   8   8   BNE $01:E6C8      ; Skip the preliminary clear unless $1F5E equals two.
01:E6C5   8   8   JSR $E721         ; Call the clear helper. There is no early return here before dispatch.
01:E6C8   8   8   LDX $01           ; Load the current state. A newly claimed zero-header slot starts at zero.
01:E6CA   8   8   JSR ($E6E1,X)     ; Use the two bank-$01 word entries at offsets zero and two.
01:E6CD   8   8   REP #$10          ; Widen the link index.
01:E6CF   8  16   LDX $1E           ; Reload child +$1E regardless of whether the state handler cleared the header.
01:E6D1   8  16   LDA $0011,X       ; Read linked attributes at offset $11.
01:E6D4   8  16   STA $11           ; Copy them to this child.
01:E6D6   8  16   SEP #$10          ; Restore byte indices.
01:E6D8   8   8   LDA $00
01:E6DA   8   8   BEQ $01:E6E0      ; A cleared status skips presentation.
01:E6DC   8   8   JML $00D859       ; Otherwise tail-call the narrow camera gate.
```

### 01:E6E0

Return with no presentation for a cleared child.

```asm
; Source    M   X   Instruction       Interpretation
01:E6E0   8   8   RTL               ; A failed link test can reach this return on the very first child update.
```

### 01:E6E5

Initialize scene selector $03 and continue directly into validation.

```asm
; Source    M   X   Instruction       Interpretation
01:E6E5   8   8   LDA #$04
01:E6E7   8   8   STA $12           ; Set queue selector $04.
01:E6E9   8   8   LDA #$02
01:E6EB   8   8   STA $16           ; Set assembly selector $02.
01:E6ED   8   8   LDA #$00
01:E6EF   8   8   JSL $08C690       ; Request animation zero. The service saves and restores P.
01:E6F3   8   8   LDA #$02
01:E6F5   8   8   STA $01           ; Select state two and fall through. No store supplies a link.
```

### 01:E6F7

Require an active linked id $04 with nonzero low seven bits at +$27.

```asm
; Source    M   X   Instruction       Interpretation
01:E6F7   8   8   REP #$10          ; Use 16-bit X for the absolute linked-record offset.
01:E6F9   8  16   LDX $1E           ; Read the link at +$1E, distinct from the producer's +$1C word.
01:E6FB   8  16   LDA $0000,X
01:E6FE   8  16   BEQ $01:E721      ; A zero linked status clears this child.
01:E700   8  16   LDA $000A,X
01:E703   8  16   CMP #$04
01:E705   8  16   BNE $01:E721      ; A linked id other than $04 also clears it.
01:E707   8  16   LDA $0027,X
01:E70A   8  16   AND #$7F
01:E70C   8  16   BEQ $01:E721      ; A zero low-seven-bit field at link +$27 also fails.
01:E70E   8  16   REP #$20          ; On success switch to word A for coordinate copies.
01:E710  16  16   LDA $0005,X
01:E713  16  16   STA $05           ; Replace generated X with the linked record's integer X.
01:E715  16  16   LDA $0008,X
01:E718  16  16   STA $08           ; Replace generated Y with the linked record's integer Y.
01:E71A  16  16   SEP #$30          ; Restore byte widths.
01:E71C   8   8   JSL $08C673       ; Advance the animation after both copies.
01:E720   8   8   RTS
```

### 01:E721

Clear this child on a rejected link or preliminary mode check.

```asm
; Source    M   X   Instruction       Interpretation
01:E721   8  16   SEP #$10          ; The failed-link branches arrive with 16-bit indices. The preliminary call arrives with 8-bit indices. SEP handles both.
01:E723   8   8   JSL $00DB5C       ; Clear this record's three header words via the shared helper.
01:E727   8   8   RTS               ; Return to the caller's continuation.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `tools/parity/extract_native_event_handlers.py`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/12.xlevel`

## Open questions

- The packaged streams and inventory agree that no stage places selector $09 in the type 2 pool. A dynamic creation route has not been established. The $09 write at $04:DB7F follows allocator $00:DA7D for the separate $1518 pool, so it does not establish such a route.
- The type 2 switch in ROMExporter/MegaEDX/MMXCoreLoader.cs has no $09 case. Its X2 Scriver mapping belongs to type 3. A native routine and a preserved event inventory do not establish an enabled XSharp controller.
- No live trace of the scene pool, link values, dispatcher order or final output. Neither the allocator nor the producer initializes child +$1E. The normal child routine reads that word, so the generated coordinates and random fields cannot by themselves prove presentation. No meaning is assigned to the final command beyond its CPU-side request.
