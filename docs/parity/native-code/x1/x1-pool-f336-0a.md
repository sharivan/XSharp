# X1 — Paired actor with parent-controlled contact and detached motion

Type 0 table $80F336 indexes a child allocated by the $82B706 parent helper. None of the 87 type 0 rows in the 1,147-row placement extract uses ID $0A. The parent records the child in +$1C, installs a reciprocal +$0C link and inhibits the contact pass until a later parent write. A live child chooses among three selectors based on parent state and an unsigned word comparison. It enters routine 4 on zero masked parent health or a negative return from its contact call. Detached motion alternates the draw path and releases the slot outside the camera margins. A separate table at $80F8F3 maps parent ID $21 to $82AE11. Stage 01 has two type 3 ID $21 rows at indices 19 and 33 with parameters $80 and $82, both consistent with the signed-parameter setup path. Other event families also use that number. The ordered stage 01 trial reaches this middle component at $82:EABD (file $016ABD) from $80:D344 in M8/X8, DBR $86 and D=$1628. Actor $21 is Anglerge. The component appears after the item pass at t1, first runs at t2 with six HP and does not scan weapons until t82, one pass after the body clears +$2B. Its descriptor at $86:DA9F (file $035A9F) is consumed by the common rectangle check.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 0 slot | +$00 | 1 | Activity byte. The alternate sweep uses bit seven to choose a full call. | `80:D2FC`, `80:D31E`, `82:B70A`, `82:839A` |
| Type 0 slot | +$01 | 1 | Main routine offsets zero, two and four. | `82:EABD`, `82:EACA`, `82:EB0A`, `82:EB68` |
| Type 0 slot | +$02 | 1 | Detached initialization latch. A nonzero value skips initial motion setup. | `82:EB83`, `82:EB89`, `82:839C` |
| Type 0 slot | +$04 | 3 | Fixed-point X, fraction first then integer word at +$05. | `82:B722`, `82:820D`, `82:821E` |
| Type 0 slot | +$07 | 3 | Fixed-point Y. The parent initially sets the integer word at +$08. | `82:B72B`, `82:AE97`, `82:B77C`, `82:8223` |
| Type 0 slot | +$0A | 1 | Family-local index $0A, doubled to reach the bridge. | `80:D354`, `82:B70F` |
| Type 0 slot | +$0C | 2 | Parent direct page captured by TDC and used with X16. | `82:B71A`, `82:EAFF`, `82:EB41`, `82:EB6C` |
| Type 0 slot | +$0E | 1 | Display flags also gating contact. | `80:D352`, `84:9B51`, `84:9B09` |
| Type 0 slot | +$11 | 1 | Shared attributes with bits one through three selectively cleared. | `82:EAFB`, `82:EB4C`, `82:EB62`, `82:EB9F` |
| Type 0 slot | +$12 | 1 | Initialization constant four. | `82:EACE` |
| Type 0 slot | +$16 | 1 | Set selector $33 used during sequence initialization. | `82:EAED`, `82:EAF3` |
| Type 0 slot | +$18 | 1 | Copied from $7F8231 at activation. | `82:EAE9` |
| Type 0 slot | +$1A | 2 | Horizontal step begins at minus one pixel per update. | `82:EB8E`, `82:8191`, `82:820F` |
| Type 0 slot | +$1C | 2 | Vertical step begins at plus one pixel before decrement. | `82:EB93`, `82:8183`, `82:8225` |
| Type 0 slot | +$1E | 2 | Two unsigned decrement bytes for vertical then horizontal speed. | `82:EB95`, `82:EB99`, `82:8178`, `82:8186` |
| Type 0 slot | +$20 | 2 | Descriptor initialized to $DA9F. | `82:EAE1` |
| Type 0 slot | +$22 | 4 | Previous X and Y integer words on a full sweep. | `80:D348`, `80:D34C` |
| Type 0 slot | +$26 | 1 | Contact parameter initialized to four. | `82:EADA` |
| Type 0 slot | +$27 | 1 | Health initialized to six and masked with $7F by the scan. | `82:EAD6`, `84:9B45`, `84:9B49` |
| Type 0 slot | +$28 | 1 | Companion contact parameter initialized to three. | `82:EAD2` |
| Type 0 slot | +$29 | 1 | Last selected sequence among four, five and six. | `82:EAF1`, `82:EB29`, `82:EB2D`, `82:EB3B` |
| Type 0 slot | +$2A | 1 | Local temporary copy of the byte at D+$30. | `82:EB50`, `82:EB73` |
| Type 0 slot | +$2B | 1 | Nonzero inhibits the candidate scan without skipping the tail. | `82:B712`, `82:AF7C`, `82:EB54` |
| Address relative to type 0 slot | +$30 | 1 | At a $30-byte stride this byte lies past the record. It aliases the next activity byte, or $1928 for the last record. | `82:EB4E`, `82:EB52`, `82:EB75`, `84:9B4D` |
| Parent | +$01 | 2 | Main and subsidiary state bytes. Both must equal two for the alternate selector. | `82:AE11`, `82:AE1C`, `82:EB10`, `82:EB17` |
| Parent | +$1A | 2 | A linked address compared unsigned against $FF00 by the child. | `82:AE83`, `82:AF70`, `82:EB20` |
| Parent | +$1C | 2 | Saved child direct page used for offsets and enabling contact. | `82:B715`, `82:AE8E`, `82:AF7A`, `82:B773` |
| Parent | +$27 | 1 | Low seven bits control the child's continued operation. | `82:AE5D`, `82:EB01` |
| Parent | +$29 | 1 | Starts at $40. Cleared by the child on the negative scan path. | `82:AE5F`, `82:EB6E` |
| Parent | +$2A | 1 | High bit causes attribute masking in the child. | `82:AE69`, `82:EB43` |
| Parent | +$33 | 3 | Accumulator stepped by minus $0108, with sign tested after the subtraction. | `82:AF5C`, `82:AF62`, `82:AF66`, `82:AF6A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F34A` | `8E F3` | `80` | `80:F38E` | `80:D358` | Type 0 ID $0A in the bank $80 word table at $F336. |
| `80:F38F` | `BD EA 82` | encoded | `82:EABD` | `80:F38E` | JSL operand for the assigned child. |
| `80:FA6D` | `11 AE 82` | encoded | `82:AE11` | `80:FA6C` | Parent entry. |
| `82:AE16` | `1C AE` | `82` | `82:AE1C` | `82:AE13` | Parent offset zero selects the secondary table. |
| `82:AE21` | `29 AE` | `82` | `82:AE29` | `82:AE1E` | Parent setup at secondary offset zero. |
| `82:AE23` | `C4 AE` | `82` | `82:AEC4` | `82:AE1E` | Secondary offset two. |
| `82:AE25` | `54 AF` | `82` | `82:AF54` | `82:AE1E` | Secondary offset four permits the contact gate write. |
| `82:AE27` | `3C AF` | `82` | `82:AF3C` | `82:AE1E` | Secondary offset six. |
| `82:AE4C` | `06 B7` | `82` | `82:B706` | `82:AE4B` | Local creator call. |
| `82:B707` | `B9 82 82` | encoded | `82:82B9` | `82:B706` | Type 0 slot search. |
| `82:AF55` | `59 B7` | `82` | `82:B759` | `82:AF54` | Linked displacement. |
| `82:EAC2` | `C8 EA` | `82` | `82:EAC8` | `82:EABF` | Initialize on offset zero. |
| `82:EAC4` | `F7 EA` | `82` | `82:EAF7` | `82:EABF` | Live processing on offset two. |
| `82:EAC6` | `83 EB` | `82` | `82:EB83` | `82:EABF` | Detached processing on offset four. |
| `82:EB59` | `43 9B 84` | encoded | `84:9B43` | `82:EB58` | Candidate scan. |
| `82:EB78` | `03 9B 84` | encoded | `84:9B03` | `82:EB77` | Common live contact call. |
| `82:EB80` | `B4 80 82` | encoded | `82:80B4` | `82:EB7F` | Display-window transfer. |
| `82:EBA2` | `6E 80 82` | encoded | `82:806E` | `82:EBA1` | Initial camera bounds. |
| `82:EBA8` | `AB A4 84` | encoded | `84:A4AB` | `82:EBA7` | First in-range detached effect. |
| `82:EBB3` | `98 83 82` | encoded | `82:8398` | `82:EBB2` | Out-of-range release. |
| `82:EBB7` | `74 81 82` | encoded | `82:8174` | `82:EBB6` | Velocity update and integration. |
| `80:F935` | `6C FA` | `80` | `80:FA6C` | `80:D55A` | Parent table $F8F3 at doubled ID $21. |
| `82:EADF` | `9F DA` | `86` | `86:DA9F` | `82:EAE1` | Offset (-5,-12) and radii (10,12), read by the body-relative collision check with this component as the receiver. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D2F4

Visit the $30-byte type 0 records.

```asm
; Source    M   X   Instruction       Interpretation
80:D2F4   8   8   REP #$20
80:D2F6  16   8   LDA #$1628
80:D2F9  16   8   TCD               ; D becomes the current slot and stays live through the bridge.
80:D2FA  16   8   SEP #$30
80:D2FC   8   8   LDA $00
80:D2FE   8   8   BEQ $80:D303
80:D300   8   8   JSR $D344         ; An active byte enters the full position-preserving controller path.
80:D303   8   8   LDA $1F16
80:D306   8   8   BNE $80:D331      ; A change in $1F16 can switch sweeps between records.
80:D308   8   8   REP #$21
80:D30A  16   8   TDC
80:D30B  16   8   ADC #$0030
80:D30E  16   8   CMP #$1928        ; The last normal starting address is $18F8.
80:D311  16   8   BCC $80:D2F9
80:D313  16   8   SEP #$30
80:D315   8   8   RTS
```

### 80:D316

Apply the alternate sweep activity test.

```asm
; Source    M   X   Instruction       Interpretation
80:D316   8   8   REP #$20
80:D318  16   8   LDA #$1628
80:D31B  16   8   TCD
80:D31C  16   8   SEP #$30
80:D31E   8   8   LDA $00
80:D320   8   8   BEQ $80:D331
80:D322   8   8   BPL $80:D329      ; Only negative +$00 invokes the controller through this entry.
80:D324   8   8   JSR $D34E         ; Skip the previous-position copy.
80:D327   8   8   BRA $80:D331
```

### 80:D329

Check the display-only case and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D329   8   8   LDA $0E
80:D32B   8   8   BPL $80:D331
80:D32D   8   8   JSL $8280B4       ; A positive active record with negative +$0E takes only this helper.
80:D331   8   8   LDA $1F16
80:D334   8   8   BEQ $80:D303      ; Rejoin the ordinary sweep if the mode clears.
80:D336   8   8   REP #$21
80:D338  16   8   TDC
80:D339  16   8   ADC #$0030
80:D33C  16   8   CMP #$1928
80:D33F  16   8   BCC $80:D31B
80:D341  16   8   SEP #$30
80:D343   8   8   RTS
```

### 80:D344

Snapshot the integer position.

```asm
; Source    M   X   Instruction       Interpretation
80:D344   8   8   REP #$20
80:D346  16   8   LDA $05
80:D348  16   8   STA $22           ; Previous X word.
80:D34A  16   8   LDA $08
80:D34C  16   8   STA $24           ; Previous Y word.
```

### 80:D34E

Use an eight-bit doubled type 0 selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D34E   8   8   SEP #$20
80:D350   8   8   LDA #$80
80:D352   8   8   TRB $0E           ; Clear the high bit in the current display flags.
80:D354   8   8   LDA $0A           ; Local ID $0A becomes offset $14.
80:D356   8   8   ASL A
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; Program-bank word at $80F34A supplies the bridge.
```

### 80:F38E

Cross banks for the child and return to the sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:F38E   8   8   JSL $82EABD       ; The long operand is the actual entry address.
80:F392   8   8   RTS               ; Reuse the original scheduler JSR return.
```

### 82:82B9

Find the first slot whose leading word is zero.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8   8   REP #$30
82:82BB  16  16   LDX #$1628
82:82BE  16  16   LDA $0000,X       ; Both active byte and routine must be clear.
82:82C1  16  16   BEQ $82:833B
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928        ; Sixteen candidates beginning at $1628.
82:82CC  16  16   BCC $82:82BE
82:82CE  16  16   SEP #$20
82:82D0   8  16   LDA #$01          ; Failure leaves X16 at $1928 with A8 equal to one.
82:82D2   8  16   RTL
```

### 82:833B

Return a free type 0 slot in X16.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together. The caller must still claim the slot.
82:833D   8  16   RTL
```

### 82:AE11

Enter the parent routine table.

```asm
; Source    M   X   Instruction       Interpretation
82:AE11   8   8   LDX $01
82:AE13   8   8   JMP ($AE16,X)     ; Routine zero reaches the secondary dispatcher.
```

### 82:AE1C

Use the parent substate byte directly.

```asm
; Source    M   X   Instruction       Interpretation
82:AE1C   8   8   LDX $02           ; Offsets zero and four address the creator and a later gate transition.
82:AE1E   8   8   JMP ($AE21,X)
```

### 82:AE45

Create the linked group before finishing parent setup.

```asm
; Source    M   X   Instruction       Interpretation
82:AE45   8   8   JSR $B7DB
82:AE48   8   8   JSR $B67D
82:AE4B   8   8   JSR $B706         ; Third helper allocates this type 0 child.
82:AE4E   8   8   JSR $B731
82:AE51   8   8   LDA #$01
82:AE53   8   8   STA $0E
82:AE55   8   8   STZ $11
82:AE57   8   8   LDA #$04
82:AE59   8   8   STA $26
82:AE5B   8   8   LDA #$40
82:AE5D   8   8   STA $27           ; Parent masked health starts at $40.
82:AE5F   8   8   STA $29           ; The same value initializes the parent byte the child can later clear.
82:AE61   8   8   LDA #$07
82:AE63   8   8   STA $28
82:AE65   8   8   STZ $2C
82:AE67   8   8   STZ $3A
82:AE69   8   8   STZ $2A
82:AE6B   8   8   STZ $19
82:AE6D   8   8   LDA #$FF
82:AE6F   8   8   STA $18
82:AE71   8   8   LDA $0B
82:AE73   8   8   BMI $82:AE7A      ; The parameter sign chooses a different initialization continuation.
82:AE75   8   8   LDA #$02
82:AE77   8   8   STA $01
82:AE79   8   8   RTL
```

### 82:B706

Claim a child and save its index.

```asm
; Source    M   X   Instruction       Interpretation
82:B706   8   8   JSL $8282B9       ; The allocator returns A8 and X16.
82:B70A   8   8   INC $0000,X       ; No check of Z precedes this increment. On exhaustion X equals the first address beyond the pool.
82:B70D   8   8   LDA #$0A
82:B70F   8   8   STA $000A,X
82:B712   8   8   STA $002B,X       ; The ID doubles as a nonzero contact inhibit byte.
82:B715   8   8   STX $1C           ; Store the full child address in the parent.
```

### 82:B717

Install the reverse link and initial coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:B717   8  16   REP #$21          ; REP clears carry and widens A for address and displacement arithmetic.
82:B719  16  16   TDC
82:B71A  16  16   STA $000C,X       ; D still points to the parent.
82:B71D  16  16   LDA $05
82:B71F  16  16   ADC #$000E
82:B722  16  16   STA $0005,X       ; Integer X starts fourteen pixels to the right.
82:B725  16  16   LDA $08
82:B727  16  16   CLC
82:B728  16  16   ADC #$FFEF
82:B72B  16  16   STA $0008,X       ; Integer Y starts seventeen pixels above the parent.
82:B72E  16  16   SEP #$30
82:B730   8   8   RTS
```

### 82:AF54

Subtract $000108 from the parent three-byte accumulator.

```asm
; Source    M   X   Instruction       Interpretation
82:AF54   8   8   JSR $B759         ; Two local helpers run before subtraction.
82:AF57   8   8   JSR $B82F
82:AF5A   8   8   REP #$20
82:AF5C  16   8   LDA $33
82:AF5E  16   8   SEC
82:AF5F  16   8   SBC #$0108
82:AF62  16   8   STA $33
82:AF64  16   8   SEP #$20
82:AF66   8   8   LDA $35
82:AF68   8   8   SBC #$00          ; Borrow from the low word propagates into the high byte.
82:AF6A   8   8   STA $35
82:AF6C   8   8   BPL $82:AF8B      ; A nonnegative result skips the unmasking write.
```

### 82:AF6E

Enable the linked child on the negative result.

```asm
; Source    M   X   Instruction       Interpretation
82:AF6E   8   8   REP #$10
82:AF70   8  16   LDX $1A           ; The first write is to a different link.
82:AF72   8  16   LDA $08
82:AF74   8  16   CLC
82:AF75   8  16   ADC #$08
82:AF77   8  16   STA $0008,X
82:AF7A   8  16   LDX $1C           ; Reload the child saved by $82B715.
82:AF7C   8  16   STZ $002B,X       ; Clear the previously nonzero inhibit byte.
82:AF7F   8  16   SEP #$10
82:AF81   8   8   LDA #$02
82:AF83   8   8   STA $01           ; Parent enters main routine two with substate zero.
82:AF85   8   8   STZ $02
82:AF87   8   8   STZ $0BA1
82:AF8A   8   8   RTL
```

### 82:EABD

Dispatch the linked type 0 child.

```asm
; Source    M   X   Instruction       Interpretation
82:EABD   8   8   LDX $01           ; The routine is already a byte offset.
82:EABF   8   8   JMP ($EAC2,X)     ; Three bank $82 words cover offsets zero, two and four.
```

### 82:EAC8

Initialize the child and fall directly into its live update.

```asm
; Source    M   X   Instruction       Interpretation
82:EAC8   8   8   LDA #$02
82:EACA   8   8   STA $01           ; Next entry uses offset two.
82:EACC   8   8   LDA #$04
82:EACE   8   8   STA $12
82:EAD0   8   8   LDA #$03
82:EAD2   8   8   STA $28
82:EAD4   8   8   LDA #$06
82:EAD6   8   8   STA $27           ; Seed local health to six.
82:EAD8   8   8   LDA #$04
82:EADA   8   8   STA $26
82:EADC   8   8   REP #$20
82:EADE  16   8   LDA #$DA9F
82:EAE1  16   8   STA $20           ; Install the $DA9F descriptor word.
82:EAE3  16   8   SEP #$20
82:EAE5   8   8   LDA $7F8231
82:EAE9   8   8   STA $18           ; Copy the shared byte indexed by $31.
82:EAEB   8   8   LDA #$33
82:EAED   8   8   STA $16
82:EAEF   8   8   LDA #$04
82:EAF1   8   8   STA $29
82:EAF3   8   8   JSL $848F07       ; Initialize selector four in set $33. The live code runs immediately.
```

### 82:EAF7

Read the parent using a 16-bit index.

```asm
; Source    M   X   Instruction       Interpretation
82:EAF7   8   8   LDA $7F8331
82:EAFB   8   8   STA $11           ; Refresh the local attribute byte before masking it.
82:EAFD   8   8   REP #$10
82:EAFF   8  16   LDX $0C
82:EB01   8  16   LDA $0027,X
82:EB04   8  16   AND #$7F          ; Ignore bit seven of parent health.
82:EB06   8  16   BNE $82:EB10
82:EB08   8  16   LDA #$04
82:EB0A   8  16   STA $01           ; A zero result selects detachment for the next call.
82:EB0C   8  16   SEP #$10
82:EB0E   8   8   BRA $82:EB73      ; Skip the normal cache save and contact pass but enter the common tail.
```

### 82:EB10

Select an alternate sequence in parent state two, substate two.

```asm
; Source    M   X   Instruction       Interpretation
82:EB10   8  16   LDA $0001,X
82:EB13   8  16   CMP #$02
82:EB15   8  16   BNE $82:EB35      ; Any other main state uses selector four.
82:EB17   8  16   LDA $0002,X
82:EB1A   8  16   CMP #$02
82:EB1C   8  16   BNE $82:EB35
82:EB1E   8  16   LDA #$05
82:EB20   8  16   LDY $001A,X
82:EB23   8  16   CPY #$FF00        ; Unsigned comparison of the full parent word. Below $FF00 retains five.
82:EB26   8  16   BCC $82:EB29
82:EB28   8  16   INC A             ; At or above $FF00 choose six.
82:EB29   8  16   CMP $29
82:EB2B   8  16   BEQ $82:EB41      ; Matching selectors skip the sequence restart.
82:EB2D   8  16   STA $29
82:EB2F   8  16   JSL $848F07
82:EB33   8  16   BRA $82:EB41
```

### 82:EB35

Restore the ordinary selector only on a change.

```asm
; Source    M   X   Instruction       Interpretation
82:EB35   8  16   LDA #$04
82:EB37   8  16   CMP $29
82:EB39   8  16   BEQ $82:EB41      ; A matching four also skips the setup call.
82:EB3B   8  16   STA $29
82:EB3D   8  16   JSL $848F07
```

### 82:EB41

Apply parent flags and conditionally scan contacts.

```asm
; Source    M   X   Instruction       Interpretation
82:EB41   8  16   LDX $0C
82:EB43   8  16   LDA $002A,X       ; Test the high bit from the parent, independently of the local cache.
82:EB46   8  16   SEP #$10
82:EB48   8   8   BPL $82:EB4E
82:EB4A   8   8   LDA #$0E
82:EB4C   8   8   TRB $11           ; Clear bits one through three in the refreshed attribute.
82:EB4E   8   8   LDA $30           ; Offset $30 aliases byte zero of the next physical slot.
82:EB50   8   8   STA $2A
82:EB52   8   8   STZ $30           ; Temporarily clear that byte even on the inhibited path.
82:EB54   8   8   LDA $2B
82:EB56   8   8   BNE $82:EB73      ; The parent's gate skips the first scan.
82:EB58   8   8   JSL $849B43
82:EB5C   8   8   BEQ $82:EB73
82:EB5E   8   8   BMI $82:EB66      ; Negative selects detachment. Positive clears the same attribute bits as a negative parent flag.
82:EB60   8   8   LDA #$0E
82:EB62   8   8   TRB $11
82:EB64   8   8   BRA $82:EB73
```

### 82:EB66

Send a one-byte notification to the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:EB66   8   8   LDA #$04
82:EB68   8   8   STA $01           ; Schedule routine four.
82:EB6A   8   8   REP #$10
82:EB6C   8  16   LDX $0C
82:EB6E   8  16   STZ $0029,X       ; Clear parent +$29 through the 16-bit parent address.
82:EB71   8  16   SEP #$10
```

### 82:EB73

Restore the adjacent byte and finish the update.

```asm
; Source    M   X   Instruction       Interpretation
82:EB73   8   8   LDA $2A
82:EB75   8   8   STA $30           ; The dead-parent shortcut also writes here using the existing local cache.
82:EB77   8   8   JSL $849B03       ; Run a separate player-side contact check.
82:EB7B   8   8   JSL $848EEA       ; Advance the sequence before the display tail call.
82:EB7F   8   8   JML $8280B4       ; The continuing detached state can jump directly here.
```

### 82:EB83

Set up detached motion once.

```asm
; Source    M   X   Instruction       Interpretation
82:EB83   8   8   LDX $02
82:EB85   8   8   BNE $82:EBAC      ; A nonzero substate skips all initialization.
82:EB87   8   8   REP #$10
82:EB89   8  16   INC $02           ; Mark the setup as consumed.
82:EB8B   8  16   LDX #$FF00
82:EB8E   8  16   STX $1A           ; Horizontal word starts at $FF00.
82:EB90   8  16   LDX #$0100
82:EB93   8  16   STX $1C           ; Vertical word starts at $0100.
82:EB95   8  16   STZ $1F
82:EB97   8  16   LDA #$10
82:EB99   8  16   STA $1E           ; Set vertical decrement $10 with zero horizontal decrement.
82:EB9B   8  16   LDA $7F8331
82:EB9F   8  16   STA $11
82:EBA1   8  16   JSL $82806E
82:EBA5   8  16   BCS $82:EBAB      ; An outside first sample returns without the later release.
```

### 82:EBA7

Take the initial in-range effect path.

```asm
; Source    M   X   Instruction       Interpretation
82:EBA7   8  16   JML $84A4AB       ; The long jump hands the controller return to this helper.
```

### 82:EBAB

Finish first outside sample.

```asm
; Source    M   X   Instruction       Interpretation
82:EBAB   8  16   RTL               ; The next visit enters the established substate.
```

### 82:EBAC

Check the camera boundary before each later step.

```asm
; Source    M   X   Instruction       Interpretation
82:EBAC   8   8   JSL $82806E
82:EBB0   8   8   BCC $82:EBB6      ; Carry clear permits motion.
82:EBB2   8   8   JML $828398       ; Outside the window, tail-call the common slot reset.
```

### 82:EBB6

Step every in-range call and display on even ticks.

```asm
; Source    M   X   Instruction       Interpretation
82:EBB6   8   8   JSL $828174       ; Integrate before testing parity.
82:EBBA   8   8   LDA $0B9B
82:EBBD   8   8   LSR A
82:EBBE   8   8   BCC $82:EB7F      ; Bit zero clear bypasses contact and sequence processing, reaching only the display helper.
82:EBC0   8   8   RTL
```

### 82:806E

Compare two unsigned camera-relative words.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8  16   REP #$20
82:8070  16  16   SEC
82:8071  16  16   LDA $05
82:8073  16  16   SBC $1E4D
82:8076  16  16   CLC
82:8077  16  16   ADC #$0040
82:807A  16  16   CMP #$0180        ; Outside when X minus camera X plus $40 is at least $180 modulo 65536.
82:807D  16  16   BCS $82:808C
82:807F  16  16   SEC
82:8080  16  16   LDA $08
82:8082  16  16   SBC $1E50
82:8085  16  16   CLC
82:8086  16  16   ADC #$0040
82:8089  16  16   CMP #$0160        ; If X passes, Y minus camera Y plus $40 must be below $160.
82:808C  16  16   SEP #$20          ; Restore A8 and preserve carry. X width follows the caller.
82:808E   8  16   RTL
```

### 82:8174

Update the two motion words before position integration.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF
82:817D  16   8   SBC $1C           ; Negating the difference yields old vertical word minus the unsigned byte at +$1E.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF
82:818B  16   8   SBC $1A           ; Perform the same operation for +$1A and +$1F.
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A
82:8193  16   8   BRA $82:820B
```

### 82:8398

Release by clearing three words.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear activity and routine together.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E           ; This path does not wipe the entire record.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 80:FA6C

Enter the parent by a separate bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA6C   8   8   JSL $82AE11       ; The parent has its own dispatch table and local ID.
80:FA70   8   8   RTS
```

### 82:AE29

Prepare the parent before allocating linked records.

```asm
; Source    M   X   Instruction       Interpretation
82:AE29   8   8   PHB
82:AE2A   8   8   REP #$31
82:AE2C  16  16   LDA #$CBAA
82:AE2F  16  16   STA $20
82:AE31  16  16   LDX #$CB74
82:AE34  16  16   LDY #$0AA1
82:AE37  16  16   LDA #$000D
82:AE3A  16  16   MVN $86,$00       ; Copy fourteen bytes then restore the data bank before the creator chain.
82:AE3D  16  16   LDA #$012C
82:AE40  16  16   STA $3B
82:AE42  16  16   SEP #$30
82:AE44   8   8   PLB
```

### 82:AE7A

Shift the group when parent parameter bit seven is set.

```asm
; Source    M   X   Instruction       Interpretation
82:AE7A   8   8   LDA #$02
82:AE7C   8   8   STA $02           ; Use substate two.
82:AE7E   8   8   STA $0BA1
82:AE81   8   8   REP #$31
82:AE83  16  16   LDX $1A
82:AE85  16  16   LDA $0008,X
82:AE88  16  16   ADC #$0050
82:AE8B  16  16   STA $0008,X
82:AE8E  16  16   LDX $1C           ; Address the newly created type 0 record.
82:AE90  16  16   LDA $0008,X
82:AE93  16  16   CLC
82:AE94  16  16   ADC #$0050
82:AE97  16  16   STA $0008,X       ; Its integer Y gains $50 along with the other links.
82:AE9A  16  16   LDX $0F
82:AE9C  16  16   LDA $0008,X
82:AE9F  16  16   CLC
82:AEA0  16  16   ADC #$0050
82:AEA3  16  16   STA $0008,X
```

### 82:AF8B

Retain the current state while the accumulator is nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
82:AF8B   8   8   REP #$20
82:AF8D  16   8   JSR $B40D         ; The parent calls a separate local update.
82:AF90  16   8   RTL
```

### 82:B759

Apply the parent's displacement to each of three links.

```asm
; Source    M   X   Instruction       Interpretation
82:B759   8   8   REP #$30
82:B75B  16  16   LDX $1A
82:B75D  16  16   LDA $0007,X
82:B760  16  16   SEC
82:B761  16  16   SBC #$0108
82:B764  16  16   STA $0007,X
82:B767  16  16   SEP #$30
82:B769   8   8   LDA $0009,X
82:B76C   8   8   SBC #$00
82:B76E   8   8   STA $0009,X
82:B771   8   8   REP #$30
82:B773  16  16   LDX $1C           ; Middle link is this child.
82:B775  16  16   LDA $0007,X
82:B778  16  16   SEC
82:B779  16  16   SBC #$0108
82:B77C  16  16   STA $0007,X       ; Subtract $0108 from its low two Y bytes.
82:B77F  16  16   SEP #$30          ; SEP also truncates X. The following high-byte subtraction uses only the low byte of the earlier address.
82:B781   8   8   LDA $0009,X
82:B784   8   8   SBC #$00
82:B786   8   8   STA $0009,X
82:B789   8   8   REP #$30
82:B78B  16  16   LDX $0F           ; The next link is independent.
82:B78D  16  16   LDA $0007,X
82:B790  16  16   SEC
82:B791  16  16   SBC #$0108
82:B794  16  16   STA $0007,X
82:B797  16  16   SEP #$30
82:B799   8   8   LDA $0009,X
82:B79C   8   8   SBC #$00
82:B79E   8   8   STA $0009,X
82:B7A1   8   8   RTS
```

### 84:9B43

Begin a scan of candidate contacts.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Strip the high bit from local health.
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; The adjacent byte would suppress the scan. The child has just cleared it.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Zero +$0E is another early exit.
84:9B55   8  16   LDX #$1228
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D
84:9B64   8  16   JSL $849C0E       ; Test each active candidate with zero +$30.
84:9B68   8  16   BCC $84:9B6D
84:9B6A   8  16   JMP $9E10         ; A carry-set result transfers to a separate response handler.
```

### 84:9B6D

Advance by $40 and return zero on exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428        ; The scan covers eight records at $1228 through $13E8.
84:9B77  16  16   BCC $84:9B58
84:9B79  16  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; The child branches on the resulting zero.
84:9B7D   8   8   RTL
```

### 84:9B03

Enter the independent contact path.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Health zero shortcuts to the common zero return.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8        ; One path selects the $0BA8 record without the candidate sweep.
84:9B1F   8  16   JSL $849C0E
84:9B23   8  16   BCC $84:9B3E
84:9B25   8  16   JMP $9D07
```

### 82:820B

Add the horizontal increment and subtract the vertical one.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add signed fixed-point X with the high byte extended separately.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Positive vertical speed moves toward smaller Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
```

### 80:D550

Dispatch the separate parent table.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; For ID $21, doubling in eight bits gives $42.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The word at $F8F3 plus $42 leads to $FA6C.
```

### 82:AEC4

Handle the parent camera approach.

```asm
; Source    M   X   Instruction       Interpretation
82:AEC4   8   8   REP #$20
82:AEC6  16   8   JSR $B40D
82:AEC9  16   8   LDA $05
82:AECB  16   8   CLC
82:AECC  16   8   ADC #$FEE0
82:AECF  16   8   CMP $1E4D         ; Compare parent X less $120 with camera X.
82:AED2  16   8   BCC $82:AEDE
82:AED4  16   8   LDX #$00
82:AED6  16   8   STX $0BA1
82:AED9  16   8   LDX #$06
82:AEDB  16   8   STX $02           ; At or beyond this threshold, defer to substate six.
82:AEDD  16   8   RTL
```

### 82:AEDE

Set up the parent substate that enables contact.

```asm
; Source    M   X   Instruction       Interpretation
82:AEDE  16   8   LDA $05
82:AEE0  16   8   CLC
82:AEE1  16   8   ADC #$FF00
82:AEE4  16   8   CMP $1E4D         ; The second threshold uses parent X less $100.
82:AEE7  16   8   BCS $82:AF3B      ; Carry set returns while the parent remains at substate two.
82:AEE9  16   8   LDA $1E5E
82:AEEC  16   8   STA $7FD61A       ; Save four existing camera words before installing replacement bounds.
82:AEF0  16   8   LDA $1E60
82:AEF3  16   8   STA $7FD61C
82:AEF7  16   8   LDA $1E68
82:AEFA  16   8   STA $7FD61E
82:AEFE  16   8   LDA $1E6E
82:AF01  16   8   STA $7FD620
82:AF05  16   8   LDA $05
82:AF07  16   8   CLC
82:AF08  16   8   ADC #$FF60
82:AF0B  16   8   STA $1E5E
82:AF0E  16   8   LDA $05
82:AF10  16   8   CLC
82:AF11  16   8   ADC #$FF70
82:AF14  16   8   STA $1E60
82:AF17  16   8   LDA $08
82:AF19  16   8   CLC
82:AF1A  16   8   ADC #$FF30
82:AF1D  16   8   STA $1E68
82:AF20  16   8   LDA $08
82:AF22  16   8   CLC
82:AF23  16   8   ADC #$FF80
82:AF26  16   8   STA $1E6E
82:AF29  16   8   SEP #$20
82:AF2B   8   8   LDA #$04
82:AF2D   8   8   STA $02           ; Enter the subtract-and-test loop at substate four.
82:AF2F   8   8   LDA #$3C
82:AF31   8   8   JSL $84A333
82:AF35   8   8   LDA #$30
82:AF37   8   8   JSL $8088A2       ; Issue a control request with A equal to $30.
82:AF3B   8   8   RTL
```

### 82:AF3C

Watch the outer camera threshold.

```asm
; Source    M   X   Instruction       Interpretation
82:AF3C   8   8   REP #$21
82:AF3E  16   8   LDA $05
82:AF40  16   8   ADC #$FEE0
82:AF43  16   8   CMP $1E4D
82:AF46  16   8   SEP #$20
82:AF48   8   8   BCS $82:AF53      ; Stay at six until parent X less $120 is below camera X.
82:AF4A   8   8   LDA #$02
82:AF4C   8   8   STA $02           ; Return to substate two.
82:AF4E   8   8   LDA #$02
82:AF50   8   8   STA $0BA1
82:AF53   8   8   RTL
```

### 82:822B

Extend the signed vertical subtraction into the top byte.

```asm
; Source    M   X   Instruction       Interpretation
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Apply the low-word borrow and the sign extension.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Recover the caller's width flags.
```

### 84:9B28

Check the alternate target record.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E
84:9B32   8  16   LDX #$0E18        ; Use $0E18 when that record is active with clear +$30.
84:9B35   8  16   JSL $849C0E
84:9B39   8  16   BCC $84:9B3E
84:9B3B   8  16   JMP $9D7E
```

### 84:9B3E

Finish an unsuccessful alternate contact test.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10
84:9B40   8   8   LDA #$00          ; Restore X8 and return zero.
84:9B42   8   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-actor-flamer.md`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_window.py`
- `XSharp/Engine/BaseEngine.cs`
- `docs/bosses/X1.md`

## Open questions

- The row 19 full-pool-order test holds the camera and positions an ID zero pellet with its normal descriptor. At t104 the component origin is (3036,615). Both corners at offsets ±(14,16) from its contact center hit. A one-pixel excess on either axis misses. One HP and six HP leave $80 and $85 respectively. Only the lethal result clears the body gate and cancels the pending window before its setup writes. The initial helper allocation has no failure check, as covered by test_x1_anglerge.
- At the overlapping corner (3045,619), one remaining component HP gives weapon phase six and +$30=0 before the body scan. Two or six HP give phase eight and +$30=1. $84:9B62 skips an occupied weapon. With both receivers at one HP the single ordered pass reaches $84:9B64 twice, leaving both in phase four. The opposite corner (3017,587) only hits the component. This is one positioned pellet, not an estimate of how often the overlap occurs in play.
- The item-only sibling control sets the next activity byte to $82 and this item’s cache to $20. A live owner yields writes zero then $82 to the neighbor. A dead owner skips the save and writes only $20, entering phase four. The control stops before the next slot is dispatched. No natural occurrence of this stale value has been established. The parent rise and its synthetic high-byte borrow are documented with x1-actor-21.
- BaseEngine.AddObjectEvent has no examined default Anglerge route in this revision. The parent note records the registration search. The absence of a factory leaves component scheduling and full scene parity open.
