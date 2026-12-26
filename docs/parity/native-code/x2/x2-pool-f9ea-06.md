# X2 — Pool $F9EA ID $06, free motion and paired followers of weapon $0E

X2 USA. The $0B48 pool has its own selector table. Weapon $0E requests ID $06 with subtype zero for independent motion or with $81 then $80 for paired motion. The free branch draws five random values and moves 31 times before a 32nd-call timeout. The linked branch visits eight two-tick rows with the two children half a cycle apart. Their local X and Y displacements sum to zero over 16 uninterrupted integrations. Each follows the owner's integer X delta only and can request a separate type 1 ID $31 after movement. Initialization and retirement balance the shared outgoing count on both paths.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pool $F9EA slot | +$0A | 1 | Local ID $06. The pool is separate from the direct stage event families. | `80:D153`, `02:AFCB`, `02:AFEE` |
| Pool $F9EA slot | +$0B | 1 | Bit 7 splits the two paths. | `02:AAA4`, `02:AAA6`, `02:AFD3`, `02:AFF4`, `02:AAFC` |
| Pool $F9EA slot | +$00 | 1 | Nonzero in an ordinary pass. Both constructors increment from zero so these instances bypass the controller in the restricted pass. | `80:D10F`, `80:D12C`, `02:AFC6`, `02:AFE9` |
| Pool $F9EA slot | +$01 | 1 | First call latch. Incremented before claiming the shared count. | `02:AAAB`, `02:AAAF`, `02:AB37`, `02:AB3B` |
| Pool $F9EA slot | +$05 | 2 | Integer X. The linked path adds the owner's X displacement after the local integration. | `02:ABD1`, `02:ABD3`, `02:ABFB` |
| Pool $F9EA slot | +$08 | 2 | Integer Y. The two paths apply different one-time offsets. | `02:AAF2`, `02:AB65`, `02:AC00` |
| Pool $F9EA slot | +$0C | 2 | Owner D, used only by the linked branch. | `02:B002`, `02:AB75`, `02:ABC7` |
| Pool $F9EA slot | +$0E | 1 | Linked status initialized to one. The dispatcher clears bit 7 and a remaining zero causes removal. | `80:D151`, `02:AB52`, `02:AB7E` |
| Pool $F9EA slot | +$10 | 1 | Free-path lifetime. Starts at 32, decrements before movement. | `02:AB00`, `02:AB13` |
| Pool $F9EA slot | +$11 | 1 | Inherited attribute. Bit 6 sets the free X speed sign, and linked emissions reuse the high nibble. | `02:AFD0`, `02:AFF9`, `02:AAC5`, `02:ABF0` |
| Pool $F9EA slot | +$12 | 1 | Free variant starts at 4. Linked rows use 4 for the first half and zero for the second. | `02:AABA`, `02:ABA8` |
| Pool $F9EA slot | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Free objects use a signed random magnitude. Linked rows use plus or minus 128. | `02:AACD`, `02:ABAF` |
| Pool $F9EA slot | +$1C | 2 | Signed vertical velocity subtracted from position. Zero initially on the free path. Linked rows use magnitudes 128 or 512. | `02:AACF`, `02:ABB4` |
| Pool $F9EA slot | +$1E | 1 | Free vertical acceleration magnitude 4..11. Linked variant holds the next row displacement 0, 6, ..., 42. | `02:AADC`, `02:AB4C`, `02:AB9E`, `02:ABC2` |
| Pool $F9EA slot | +$1F | 1 | Free horizontal acceleration is zero from the word write. Linked timer begins at 1 and each row reloads 2. | `02:AADC`, `02:AB50`, `02:AB9A`, `02:ABA3` |
| Bank $06 | $B5A7 | 48 | Eight six-byte rows at offsets 0 through 42. Each lasts two linked updates. Signed X and Y rates each sum to zero over the sixteen-update cycle. | `02:ABA0`, `02:ABA5`, `02:ABAC`, `02:ABB1` |
| Bank $06 | $B5D8 | 2 | The two observed linked subtypes start at offsets 0 and 24. The code masks with $7F but has no upper-bound test. | `02:AB46`, `02:AB49` |
| Low WRAM | $0A0D | 1 | Shared outgoing count. Only the first object call increments, so an allocation need not change it immediately. | `02:AAB1`, `02:AB17`, `02:AB3D`, `02:AB82` |
| Low WRAM | $09CC | 1 | Global tick. Bit zero gates free visibility, bits 0 and 1 gate periodic allocation and linked emissions. | `02:AFB9`, `02:AB2C`, `02:ABD8` |
| Owner record | +$00 | 1 | Active low byte. There is no ID or generation check before reading displacement. | `02:AB77`, `02:AB7C` |
| Owner record | +$22 | 2 | Reference X subtracted from current owner X on each linked update. | `02:ABC9`, `02:ABCD` |
| Type 1 $31 child | +$0B | 1 | Subtype zero selects the $0010 local parameter before sequence setup. | `02:ABED`, `01:F192`, `01:F194`, `01:F1A1` |
| Type 1 $31 child | +$11 | 1 | Initial high nibble inherited from the linked object. Initialization subsequently drops bit 7. | `02:ABF6`, `01:F181`, `01:F185` |
| Owner record | +$01 | 1 | Weapon mode offset 2 for periodic emission, $0E for paired emission. | `02:ADB5`, `02:ADB7` |
| Owner record | +$02 | 1 | Submode 2 enables the periodic producer in mode 2. In mode $0E the same submode skips further pair requests. | `02:AE5E`, `02:AE7E`, `02:AF4C`, `02:AF57` |
| Type 1 $31 child | +$1E | 2 | Initial acceleration word $0010 for subtype zero. The high byte supplies zero horizontal acceleration. | `01:F199`, `01:F1B3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9F6` | `1E FA` | `80` | `80:FA1E` | `80:D157` | Local selector $06 at $F9EA plus twice the ID. |
| `80:FA1F` | `A4 AA 02` | encoded | `02:AAA4` | `80:FA1E` | Complete three-byte bridge operand. |
| `02:AAA9` | `37 AB` | `02` | `02:AB37` | `02:AAA8` | Bank $02 jump for the negative subtype. |
| `02:AABF` | `42 CB 08` | encoded | `08:CB42` | `02:AABE` | First random draw. |
| `02:AB1B` | `5C DB 00` | encoded | `00:DB5C` | `02:AB1A` | Timeout release. |
| `02:AB23` | `57 D9 00` | encoded | `00:D957` | `02:AB22` | Subtype 1 movement. |
| `02:AB29` | `19 D9 00` | encoded | `00:D919` | `02:AB28` | Subtype 0 movement. |
| `02:AB86` | `5C DB 00` | encoded | `00:DB5C` | `02:AB85` | Linked-object release. |
| `02:AB8A` | `9A AB` | `02` | `02:AB9A` | `02:AB89` | Select row. |
| `02:AB8D` | `AF D9 00` | encoded | `00:D9AF` | `02:AB8C` | Apply velocity. |
| `02:AB91` | `C5 AB` | `02` | `02:ABC5` | `02:AB90` | Apply owner X delta. |
| `02:AB94` | `D8 AB` | `02` | `02:ABD8` | `02:AB93` | Child attempt. |
| `02:ABE0` | `97 DA 00` | encoded | `00:DA97` | `02:ABDF` | Type 1 allocator. |
| `80:F6B5` | `CC F7` | `80` | `80:F7CC` | `80:D01C` | Type 1 ID $31 at $F653 + $62. |
| `80:F7CD` | `77 F1 01` | encoded | `01:F177` | `80:F7CC` | Full target of the type 1 child. |
| `02:AFC1` | `B1 DA 00` | encoded | `00:DAB1` | `02:AFC0` | Periodic allocation from the $0B48 pool. |
| `02:AFE4` | `B1 DA 00` | encoded | `00:DAB1` | `02:AFE3` | Paired allocation from the same pool. |
| `02:AFD9` | `0D B0` | `02` | `02:B00D` | `02:AFD8` | Copy integer origin on the free path. |
| `02:AFFF` | `0D B0` | `02` | `02:B00D` | `02:AFFE` | Copy integer origin on the linked path. |
| `80:F929` | `9F F9` | `80` | `80:F99F` | `80:D104` | Weapon ID $0E at $F90D + $1C. |
| `80:F9A0` | `B5 AD 02` | encoded | `02:ADB5` | `80:F99F` | Weapon owner implementation. |
| `02:ADBC` | `55 AE` | `02` | `02:AE55` | `02:ADB7` | Owner mode 2. |
| `02:ADC8` | `41 AF` | `02` | `02:AF41` | `02:ADB7` | Owner mode $0E. |
| `02:AE95` | `B9 AF` | `02` | `02:AFB9` | `02:AE94` | Periodic free object producer. |
| `02:AF51` | `55 AF` | `02` | `02:AF55` | `02:AF4E` | Initial paired request. |
| `02:AF53` | `66 AF` | `02` | `02:AF66` | `02:AF4E` | After the paired request. |
| `02:AF5A` | `DE AF` | `02` | `02:AFDE` | `02:AF59` | Paired request from the owner. |
| `02:AE74` | `78 AE` | `02` | `02:AE78` | `02:AE60` | Initial mode 2 branch. |
| `02:AE76` | `90 AE` | `02` | `02:AE90` | `02:AE60` | Periodic free-object branch. |
| `01:F1B4` | `57 D9 00` | encoded | `00:D957` | `01:F1B3` | The independent child also uses the upward acceleration path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D14D

Dispatch the local slot ID with byte A and indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:D153   8   8   LDA $0A           ; Load local ID $06.
80:D155   8   8   ASL A
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; Index $F9EA using byte offset $0C.
```

### 80:FA1E

Selector $06 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA1E   8   8   JSL $02AAA4       ; Call the bank $02 implementation with slot D intact.
80:FA22   8   8   RTS               ; Return to the pool scan.
```

### 02:AAA4

Use the subtype sign bit to select the path.

```asm
; Source    M   X   Instruction       Interpretation
02:AAA4   8   8   LDA $0B
02:AAA6   8   8   BPL $02:AAAB      ; Values $00..$7F follow the nonnegative path.
02:AAA8   8   8   JMP $AB37         ; Bit 7 set selects the alternate update.
```

### 80:D107

Ordinary scan for this pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D107   8   8   REP #$20
80:D109  16   8   LDA #$0B48
80:D10C  16   8   TCD               ; Set D to the first slot at $0B48.
80:D10D  16   8   SEP #$30          ; Both registers use byte widths.
80:D10F   8   8   LDA $00
80:D111   8   8   BEQ $80:D116      ; Process nonzero headers.
80:D113   8   8   JSR $D14D
80:D116   8   8   REP #$21
80:D118  16   8   TDC
80:D119  16   8   ADC #$0020
80:D11C  16   8   CMP #$0CC8
80:D11F  16   8   BCC $80:D10C      ; Stride $20 across twelve slots before $0CC8.
80:D121  16   8   SEP #$30
80:D123   8   8   RTS
```

### 80:D124

Restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D124   8   8   REP #$20
80:D126  16   8   LDA #$0B48
80:D129  16   8   TCD
80:D12A  16   8   SEP #$30
80:D12C   8   8   LDA $00
80:D12E   8   8   BEQ $80:D13F
80:D130   8   8   BPL $80:D137      ; A positive header skips the controller.
80:D132   8   8   JSR $D14D         ; Only a negative active byte calls the same dispatcher.
80:D135   8   8   BRA $80:D13F
```

### 02:AAAB

Bit 7 clear. Set a latch and draw horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
02:AAAB   8   8   LDX $01
02:AAAD   8   8   BNE $02:AB13      ; Nonzero latch skips initialization.
02:AAAF   8   8   INC $01
02:AAB1   8   8   INC $0A0D         ; Increment the shared outgoing counter once.
02:AAB4   8   8   LDA #$0A
02:AAB6   8   8   STA $18
02:AAB8   8   8   LDA #$04
02:AABA   8   8   STA $12
02:AABC   8   8   REP #$20
02:AABE  16   8   JSL $08CB42       ; First RNG request.
02:AAC2  16   8   AND #$00FF        ; Take the unsigned low byte.
02:AAC5  16   8   BIT $10           ; Word BIT reads bit 6 of +$11 into V.
02:AAC7  16   8   BVC $02:AACD
02:AAC9  16   8   EOR #$FFFF
02:AACC  16   8   INC A             ; If set, negate the magnitude.
02:AACD  16   8   STA $1A           ; Store a signed speed from -255 to +255 in 1/256 pixel units.
```

### 02:AACF

Draw a second parameter and displace Y.

```asm
; Source    M   X   Instruction       Interpretation
02:AACF  16   8   STZ $1C           ; Initial vertical speed zero.
02:AAD1  16   8   JSL $08CB42       ; Second draw.
02:AAD5  16   8   AND #$0007
02:AAD8  16   8   CLC
02:AAD9  16   8   ADC #$0004
02:AADC  16   8   STA $1E           ; Store 4..11 as a word at +$1E.
02:AADE  16   8   JSL $08CB42       ; Third draw.
02:AAE2  16   8   AND #$001F
02:AAE5  16   8   STA $0000
02:AAE8  16   8   LDA $08
02:AAEA  16   8   CLC
02:AAEB  16   8   ADC #$FFF0
02:AAEE  16   8   CLC
02:AAEF  16   8   ADC $0000
02:AAF2  16   8   STA $08           ; Center Y plus the masked draw minus 16, giving offsets -16..15.
02:AAF4  16   8   SEP #$20
```

### 02:AAF6

Replace the initial selector and choose a sequence.

```asm
; Source    M   X   Instruction       Interpretation
02:AAF6   8   8   JSL $08CB42       ; Fourth draw.
02:AAFA   8   8   AND #$01
02:AAFC   8   8   STA $0B           ; Store a fresh low bit as the motion branch selector.
02:AAFE   8   8   LDA #$20
02:AB00   8   8   STA $10           ; Start at 32 updates.
02:AB02   8   8   LDA #$25
02:AB04   8   8   STA $16
02:AB06   8   8   JSL $08CB42       ; Fifth draw.
02:AB0A   8   8   AND #$01
02:AB0C   8   8   CLC
02:AB0D   8   8   ADC #$03
02:AB0F   8   8   JSL $08C690       ; Select 3 or 4. Continue directly into the countdown.
```

### 02:AB13

Expiry precedes movement.

```asm
; Source    M   X   Instruction       Interpretation
02:AB13   8   8   DEC $10           ; Decrement even on the setup call.
02:AB15   8   8   BNE $02:AB1E      ; Values 31 through 1 allow movement.
02:AB17   8   8   DEC $0A0D         ; The 32nd call releases the count.
02:AB1A   8   8   JML $00DB5C       ; Clear the slot.
```

### 02:AB1E

Select movement on each surviving update.

```asm
; Source    M   X   Instruction       Interpretation
02:AB1E   8   8   LDA $0B
02:AB20   8   8   BEQ $02:AB28      ; Zero takes the other motion helper.
02:AB22   8   8   JSL $00D957       ; Add +$1E to signed vertical speed, which is then subtracted from Y. This branch accelerates up.
02:AB26   8   8   BRA $02:AB2C      ; Join the tick parity gate.
```

### 02:AB28

Subtype 0 motion and the shared visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
02:AB28   8   8   JSL $00D919       ; Subtract +$1E from the signed vertical speed before subtracting speed from Y. This branch accelerates down.
02:AB2C   8   8   LDA $09CC
02:AB2F   8   8   LSR A
02:AB30   8   8   BCC $02:AB36      ; A clear low tick bit skips visibility without skipping motion.
02:AB32   8   8   JML $00D859       ; Only odd ticks submit the object.
```

### 02:AB36

Return directly on even ticks.

```asm
; Source    M   X   Instruction       Interpretation
02:AB36   8   8   RTL               ; No visibility call.
```

### 02:AB37

Bit 7 set. Initialize the linked path.

```asm
; Source    M   X   Instruction       Interpretation
02:AB37   8   8   LDX $01
02:AB39   8   8   BNE $02:AB73      ; On later calls go directly to owner validation.
02:AB3B   8   8   INC $01
02:AB3D   8   8   INC $0A0D         ; Claim one count before owner validation.
02:AB40   8   8   LDA #$02
02:AB42   8   8   STA $18
02:AB44   8   8   LDA $0B
02:AB46   8   8   AND #$7F          ; Mask off the branch bit.
02:AB48   8   8   TAX
02:AB49   8   8   LDA $B5D8,X       ; Index the starting displacement table in bank $06.
02:AB4C   8   8   STA $1E
02:AB4E   8   8   LDA #$01
02:AB50   8   8   STA $1F           ; One tick makes the first movement row take effect immediately.
02:AB52   8   8   STA $0E           ; Initialize the local status to one.
```

### 02:AB54

Separate the two linked objects vertically.

```asm
; Source    M   X   Instruction       Interpretation
02:AB54   8   8   REP #$30
02:AB56  16  16   LDX #$0003
02:AB59  16  16   LDA $0B
02:AB5B  16  16   LSR A             ; Test bit zero of the subtype.
02:AB5C  16  16   BCC $02:AB61
02:AB5E  16  16   LDX #$FFFD        ; Odd subtracts three pixels. Even adds three.
02:AB61  16  16   TXA
02:AB62  16  16   CLC
02:AB63  16  16   ADC $08
02:AB65  16  16   STA $08           ; Apply the displacement only once.
02:AB67  16  16   SEP #$30
02:AB69   8   8   LDA #$25
02:AB6B   8   8   STA $16
02:AB6D   8   8   LDA #$06
02:AB6F   8   8   JSL $08C690       ; Set sequence 6.
```

### 02:AB73

Require both a live owner and a nonzero local status.

```asm
; Source    M   X   Instruction       Interpretation
02:AB73   8   8   REP #$10
02:AB75   8  16   LDX $0C           ; Load the full low-WRAM owner address.
02:AB77   8  16   LDA $0000,X
02:AB7A   8  16   SEP #$10
02:AB7C   8   8   BEQ $02:AB82      ; Inactive owner terminates this object.
02:AB7E   8   8   LDA $0E
02:AB80   8   8   BNE $02:AB89      ; Continue only with nonzero local status.
02:AB82   8   8   DEC $0A0D         ; Decrement the shared count, including on immediate rejection.
02:AB85   8   8   JML $00DB5C       ; Release the slot.
```

### 02:AB89

Linked update order.

```asm
; Source    M   X   Instruction       Interpretation
02:AB89   8   8   JSR $AB9A         ; Resolve the row timer first.
02:AB8C   8   8   JSL $00D9AF       ; Integrate X plus velocity and Y minus velocity.
02:AB90   8   8   JSR $ABC5         ; Then apply owner integer X displacement.
02:AB93   8   8   JSR $ABD8         ; Attempt a separate type 1 child on eligible ticks.
02:AB96   8   8   JML $00D859       ; Run visibility after the attempt.
```

### 02:AB9A

Consume a cyclic list of six-byte motion rows.

```asm
; Source    M   X   Instruction       Interpretation
02:AB9A   8   8   DEC $1F
02:AB9C   8   8   BNE $02:ABC4      ; Keep the current parameters if time remains.
02:AB9E   8   8   LDX $1E           ; X is a byte displacement. Starts $00 and $18 place the two children four rows apart.
02:ABA0   8   8   LDA $B5A7,X
02:ABA3   8   8   STA $1F           ; Row byte 0 supplies duration.
02:ABA5   8   8   LDA $B5A8,X
02:ABA8   8   8   STA $12           ; Byte 1 becomes the +$12 attribute.
02:ABAA   8   8   REP #$20
02:ABAC  16   8   LDA $B5A9,X
02:ABAF  16   8   STA $1A           ; Bytes 2..3 supply signed X velocity.
02:ABB1  16   8   LDA $B5AB,X
02:ABB4  16   8   STA $1C           ; Bytes 4..5 supply signed Y velocity.
02:ABB6  16   8   SEP #$20
02:ABB8   8   8   TXA
02:ABB9   8   8   CLC
02:ABBA   8   8   ADC #$06          ; Advance six bytes.
02:ABBC   8   8   CMP #$30
02:ABBE   8   8   BCC $02:ABC2      ; Roll back to zero at 48.
02:ABC0   8   8   LDA #$00
02:ABC2   8   8   STA $1E           ; Save the next displacement before applying the current row.
02:ABC4   8   8   RTS
```

### 02:ABC5

Add owner X displacement with 16-bit arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
02:ABC5   8   8   REP #$30
02:ABC7  16  16   LDX $0C           ; Read the saved owner pointer.
02:ABC9  16  16   LDA $0005,X
02:ABCC  16  16   SEC
02:ABCD  16  16   SBC $0022,X       ; Subtract owner +$22 from owner integer X.
02:ABD0  16  16   CLC
02:ABD1  16  16   ADC $05
02:ABD3  16  16   STA $05           ; Add to the integrated child X. Y is independent.
02:ABD5  16  16   SEP #$30
02:ABD7   8   8   RTS
```

### 02:ABD8

Test the global clock for a type 1 child request.

```asm
; Source    M   X   Instruction       Interpretation
02:ABD8   8   8   LDA $09CC
02:ABDB   8   8   AND #$03
02:ABDD   8   8   BNE $02:AC07      ; Skip on three of four counter values.
02:ABDF   8   8   JSL $00DA97       ; Request a free $20-byte type 1 slot. The return uses 16-bit X.
```

### 02:ABE3

Create a type 1 child if possible.

```asm
; Source    M   X   Instruction       Interpretation
02:ABE3   8  16   BNE $02:AC05      ; Nonzero result skips all writes.
02:ABE5   8  16   INC $0000,X
02:ABE8   8  16   LDA #$31
02:ABEA   8  16   STA $000A,X       ; Child selector $31.
02:ABED   8  16   STZ $000B,X       ; Clear the subtype.
02:ABF0   8  16   LDA $11
02:ABF2   8  16   AND #$F0
02:ABF4   8  16   ORA #$04
02:ABF6   8  16   STA $0011,X       ; Keep the source high nibble and force the low nibble to 4.
02:ABF9   8  16   REP #$21
02:ABFB  16  16   LDA $05
02:ABFD  16  16   STA $0005,X       ; Copy post-motion integer X.
02:AC00  16  16   LDA $08
02:AC02  16  16   STA $0008,X       ; Copy integer Y.
02:AC05  16  16   SEP #$30          ; Restore byte widths.
02:AC07   8   8   RTS
```

### 80:D137

Positive header handling in the restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D137   8   8   LDA $0E
80:D139   8   8   BPL $80:D13F      ; Only run shared visibility when the status high bit is set.
80:D13B   8   8   JSL $00D859
80:D13F   8   8   REP #$21
80:D141  16   8   TDC
80:D142  16   8   ADC #$0020
80:D145  16   8   CMP #$0CC8
80:D148  16   8   BCC $80:D129      ; Advance to the next slot.
80:D14A  16   8   SEP #$30
80:D14C   8   8   RTS
```

### 00:DAB1

First free slot search for both paths.

```asm
; Source    M   X   Instruction       Interpretation
00:DAB1   8   8   REP #$30
00:DAB3  16  16   LDX #$0B48
00:DAB6  16  16   LDA $0000,X       ; Test a word, including the mode byte.
00:DAB9  16  16   BEQ $00:DAFF      ; Zero branches to $00:DAFF with X still 16-bit.
00:DABB  16  16   TXA
00:DABC  16  16   CLC
00:DABD  16  16   ADC #$0020
00:DAC0  16  16   TAX
00:DAC1  16  16   CPX #$0CC8        ; The exclusive bound is $0CC8.
00:DAC4  16  16   BCC $00:DAB6
00:DAC6  16  16   SEP #$20
00:DAC8   8  16   LDA #$01          ; Failure returns nonzero A, Z clear.
00:DACA   8  16   RTL
```

### 02:AFB9

The owner periodically requests the nonlinked variant.

```asm
; Source    M   X   Instruction       Interpretation
02:AFB9   8   8   LDA $09CC
02:AFBC   8   8   AND #$03
02:AFBE   8   8   BNE $02:AFDD      ; Only when both low clock bits are zero.
02:AFC0   8   8   JSL $00DAB1       ; The pool scan returns X16.
```

### 02:AFC4

Complete a nonlinked slot on success.

```asm
; Source    M   X   Instruction       Interpretation
02:AFC4   8  16   BNE $02:AFDB      ; A failed request changes no slot.
02:AFC6   8  16   INC $0000,X
02:AFC9   8  16   LDA #$06
02:AFCB   8  16   STA $000A,X       ; Install the local ID $06.
02:AFCE   8  16   LDA $11
02:AFD0   8  16   STA $0011,X       ; Copy the attribute byte used for direction.
02:AFD3   8  16   STZ $000B,X       ; Start with subtype zero.
02:AFD6   8  16   REP #$20
02:AFD8  16  16   JSR $B00D         ; Copy both integer coordinates.
02:AFDB  16  16   SEP #$30          ; Restore byte widths.
02:AFDD   8   8   RTS
```

### 02:AFDE

The paired variant requests at most two linked slots.

```asm
; Source    M   X   Instruction       Interpretation
02:AFDE   8   8   REP #$10
02:AFE0   8  16   LDY #$0001        ; Count down from 1 to 0.
02:AFE3   8  16   JSL $00DAB1
02:AFE7   8  16   BNE $02:B00A      ; Stop at the first miss without rolling back the first success.
02:AFE9   8  16   INC $0000,X
02:AFEC   8  16   LDA #$06
02:AFEE   8  16   STA $000A,X       ; Use the same ID $06.
02:AFF1   8  16   TYA
02:AFF2   8  16   ORA #$80
02:AFF4   8  16   STA $000B,X       ; First slot $81, second $80.
02:AFF7   8  16   LDA $11
02:AFF9   8  16   STA $0011,X       ; Inherit owner attributes.
02:AFFC   8  16   REP #$20
02:AFFE  16  16   JSR $B00D         ; Seed the integer position.
02:B001  16  16   TDC
02:B002  16  16   STA $000C,X       ; Write owner D to child +$0C.
02:B005  16  16   SEP #$20
02:B007   8  16   DEY
02:B008   8  16   BPL $02:AFE3      ; Repeat only after the first success.
02:B00A   8  16   SEP #$10
02:B00C   8   8   RTS
```

### 00:D919

Acceleration for a free object with rewritten subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Use the low byte of the acceleration word.
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Negation yields the old velocity minus acceleration.
```

### 00:D957

Acceleration for a free object with rewritten subtype one.

```asm
; Source    M   X   Instruction       Interpretation
00:D957   8   8   PHP
00:D958   8   8   REP #$20
00:D95A  16   8   CLC
00:D95B  16   8   LDA $1E
00:D95D  16   8   AND #$00FF
00:D960  16   8   ADC $1C           ; Add the low acceleration byte to velocity.
00:D962  16   8   STA $1C           ; Both paths see a zero horizontal acceleration byte at +$1F.
```

### 80:D018

Independent type 1 dispatch for selector $31.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; A new child in a different pool uses table offset $62.
```

### 80:F7CC

Type 1 child bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7CC   8   8   JSL $01F177       ; The child has a separate lifetime.
80:F7D0   8   8   RTS
```

### 02:B00D

Copy owner integer position to the newly claimed object.

```asm
; Source    M   X   Instruction       Interpretation
02:B00D  16  16   LDA $05
02:B00F  16  16   STA $0005,X       ; Only the integer X word is copied.
02:B012  16  16   LDA $08
02:B014  16  16   STA $0008,X       ; Only the integer Y word is copied.
02:B017  16  16   RTS
```

### 80:F99F

Weapon ID $0E bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F99F   8   8   JSL $02ADB5       ; Enter bank $02 with the weapon slot selected.
80:F9A3   8   8   RTS
```

### 02:ADB5

Identify the owner modes that request ID $06.

```asm
; Source    M   X   Instruction       Interpretation
02:ADB5   8   8   LDX $01
02:ADB7   8   8   JMP ($ADBA,X)     ; Follow mode 2 for the periodic request or $0E for paired construction.
```

### 02:AE55

Weapon mode 2 requires status.

```asm
; Source    M   X   Instruction       Interpretation
02:AE55   8   8   LDA $0E
02:AE57   8   8   BNE $02:AE5E      ; Continue to the secondary branch for a nonzero status.
02:AE59   8   8   LDA #$0A
02:AE5B   8   8   STA $01           ; Otherwise schedule mode $0A.
02:AE5D   8   8   RTL
```

### 02:AE78

First secondary branch of owner mode 2.

```asm
; Source    M   X   Instruction       Interpretation
02:AE78   8   8   LDA $0F
02:AE7A   8   8   BPL $02:AE86      ; When bit 7 is clear skip the submode change.
02:AE7C   8   8   LDA #$02
02:AE7E   8   8   STA $02           ; Select submode 2 for the next update.
02:AE80   8   8   LDA #$07
02:AE82   8   8   JSL $08C690
02:AE86   8   8   JSL $08C673       ; Advance before the common owner processing.
02:AE8A   8   8   JSR $AF7B
02:AE8D   8   8   JMP $AF6A
```

### 02:AE90

Mode 2, submode 2 issues the periodic request.

```asm
; Source    M   X   Instruction       Interpretation
02:AE90   8   8   JSL $08C673
02:AE94   8   8   JSR $AFB9         ; Call the free-object producer.
02:AE97   8   8   JMP $AF7B         ; Tail-call a separate owner routine. The subsequent $00:D9E3 step is in the caller.
```

### 02:AF41

Weapon mode $0E first checks the shared range service.

```asm
; Source    M   X   Instruction       Interpretation
02:AF41   8   8   JSL $00D813
02:AF45   8   8   BCC $02:AF4C      ; Only carry clear reaches the submode dispatch.
02:AF47   8   8   LDA #$0A
02:AF49   8   8   STA $01           ; Otherwise schedule cleanup.
02:AF4B   8   8   RTL
```

### 02:AF4C

Index mode $0E by the owner submode.

```asm
; Source    M   X   Instruction       Interpretation
02:AF4C   8   8   LDX $02
02:AF4E   8   8   JMP ($AF51,X)     ; The initial entry reaches the paired producer.
```

### 02:AF55

Issue the pair request once per entry to submode zero.

```asm
; Source    M   X   Instruction       Interpretation
02:AF55   8   8   LDA #$02
02:AF57   8   8   STA $02           ; Select submode 2 before attempting allocation.
02:AF59   8   8   JSR $AFDE         ; No retry here if either request fails.
02:AF5C   8   8   LDA #$05
02:AF5E   8   8   JSL $08C690
02:AF62   8   8   JML $08C9B8       ; Tail-call the shared service.
```

### 01:F177

Type 1 child $31 setup.

```asm
; Source    M   X   Instruction       Interpretation
01:F177   8   8   LDA $01
01:F179   8   8   BNE $01:F1A7      ; Already initialized objects branch to a separate update.
01:F17B   8   8   INC $01
01:F17D   8   8   STZ $18
01:F17F   8   8   LDA $11
01:F181   8   8   AND #$70          ; Keep bits 4 through 6.
01:F183   8   8   ORA #$04
01:F185   8   8   STA $11
01:F187   8   8   STZ $12
01:F189   8   8   REP #$20
01:F18B  16   8   STZ $1A
01:F18D  16   8   STZ $1C           ; Both velocity words start at zero.
01:F18F  16   8   LDA #$0010
01:F192  16   8   LDX $0B
01:F194  16   8   BEQ $01:F199      ; The spawned subtype is zero, so keep the word $0010.
01:F196  16   8   LDA #$0008
01:F199  16   8   STA $1E           ; Write its local +$1E parameter.
01:F19B  16   8   SEP #$20
01:F19D   8   8   LDA #$17
01:F19F   8   8   STA $16
01:F1A1   8   8   LDA $0B
01:F1A3   8   8   JML $08C690       ; Select a sequence from the subtype.
```

### 01:F1A7

Type 1 child termination test.

```asm
; Source    M   X   Instruction       Interpretation
01:F1A7   8   8   LDA $0F
01:F1A9   8   8   BPL $01:F1AF      ; Bit 7 clear takes the ongoing path.
01:F1AB   8   8   JML $00DB5C       ; Bit 7 set releases this type 1 slot.
```

### 80:D0F0

Weapon dispatch and integer snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; The ordinary entry saves pre-update X here.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Save Y separately. The linked object never adds a Y delta.
80:D0FA  16   8   SEP #$20          ; An entry at this address skips the snapshot.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; ID $0E uses offset $1C of the weapon table.
```

### 02:AE5E

Owner mode 2 calls the submode before horizontal integration.

```asm
; Source    M   X   Instruction       Interpretation
02:AE5E   8   8   LDX $02
02:AE60   8   8   JSR ($AE74,X)     ; Choose the initial branch or the periodic free-object branch.
02:AE63   8   8   STZ $2A
02:AE65   8   8   JSR $B01D
02:AE68   8   8   JSL $08C9B8
02:AE6C   8   8   JSL $00D9E3       ; Integrate the owner's horizontal velocity only after the submode call.
02:AE70   8   8   JML $00D859
```

### 02:AF66

Owner mode $0E submode 2.

```asm
; Source    M   X   Instruction       Interpretation
02:AF66   8   8   JML $00D9E3       ; Only integrate horizontal velocity here.
```

### 01:F1AF

Ongoing type 1 child $31 motion.

```asm
; Source    M   X   Instruction       Interpretation
01:F1AF   8   8   JSL $08C673       ; Advance first.
01:F1B3   8   8   JSL $00D957       ; Apply vertical acceleration from +$1E before integration.
01:F1B7   8   8   JML $00D859       ; Submit visibility last.
```

## Sources

- `docs/parity/native-code/x2/x2-service-019abf.md`
- `docs/parity/native-code/x2/x2-crystal-hunter.md`
- `docs/parity/native-code/x2/x2-event-04.md`
- `docs/parity/native-code/x2/x2-event-03.md`
- `docs/parity/native-code/x2/x2-actor-barrier-attacker.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-bubble-splash-orbit.md`
- `docs/parity/native-code/x2/x2-item-tracer.md`

## Open questions

- Pool IDs are local. There is no direct stage placement lookup for this pool. The static paths establish callers, slot writes and timing in updates, without evidence of actual slot pressure, global tick phase or draw order in a live run.
- The owner check tests the low active byte without verifying ID or generation. A same-address replacement could affect lifetime and displacement. The ordinary owner pass writes +$22, while the restricted path can enter the dispatcher after the snapshot code. No live trace establishes the reference value in every pass.
- The paired producer supplies only subtypes $81 and $80. The two checked start offsets do not establish defined behavior for other negative selector values.
- The owner mode $0E dispatch and its pair request are explicit. The condition that writes mode $0E into the weapon record was not established here. No particular input, room or weapon name is inferred from the caller.
