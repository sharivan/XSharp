# X1 — Six replenished actors with timed vertical motion

X1 USA 1.0. None of the 1,147 decoded placements selects type 3 $4B or $28. A type 0 $0C placement on stage 01 (index 38, parameter 0, X=4912, Y=464) leads through an allocated $28 controller to six logical $4B children. Replaying only stage records would miss the descending allocation order, shared occupancy flags and resource contention. Each child takes either a launch or a slow descent path, then can alternate descent and ascent before termination. Two contact checks surround action dispatch. Use the type and selector together when comparing native events with XSharp. HunterBaseStudio can retain the original event as the editable source and represent its generated children separately.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 0 $0C | +$1A | 2 | Slot address of the allocated $28 controller. Zeroed before the attempt. | `82:EBD2`, `82:EBEF` |
| WRAM mirror | $1F3F | 6 | One shared occupancy byte per logical index 0..5. Nonzero skips allocation. The producer writes $4B and the child clears its byte during release. | `82:D9B0`, `82:D9C3`, `87:C8DF` |
| Type 3 $4B | +$00 | 1 | Claim byte. The allocator tests the whole leading word and the walker tests the first byte. | `82:8326`, `82:D9BB`, `80:D508` |
| Type 3 $4B | +$01 | 1 | Lifecycle offsets 0,2,4. Initial setup, running update and cleanup. | `87:C75E`, `82:827F`, `87:C8D6` |
| Type 3 $4B | +$02 | 1 | Even action offsets 0..8. The larger contact test may replace a movement action before dispatch. | `87:C781`, `87:C78E`, `87:C80A`, `87:C966`, `87:C97D` |
| Type 3 $4B | +$03 | 1 | Setup latch. Zero permits entry initialization. Reset on action changes. | `87:C7A9`, `87:C7AD`, `87:C80C`, `87:C968` |
| Type 3 $4B | +$05 | 2 | Integer X at spawn and during threshold-effect positioning. | `82:D9D6`, `80:D548`, `87:C93E` |
| Type 3 $4B | +$08 | 2 | Integer Y used for unsigned depth checks. The launch test is before motion and the descent test is after it. | `82:D9DC`, `87:C7F2`, `87:C986` |
| Type 3 $4B | +$0A | 1 | Local type 3 selector $4B. Also controls common data lookup. | `82:D9C0`, `80:D556`, `82:8285` |
| Type 3 $4B | +$0B | 1 | Logical index 0..5. Selects the initial action, launch tables and occupancy byte to release. | `82:D9C7`, `87:C779`, `87:C7BB`, `87:C8DD` |
| Type 3 $4B | +$11 | 1 | Attributes. Bits $30 are set together. Terminal processing replaces the byte and may clear $0E. | `87:C7EE`, `87:C82B`, `87:C8C5`, `87:C8CE` |
| Type 3 $4B | +$12 | 1 | Initialized to 6. Its consumer is outside the reviewed code. | `87:C76F` |
| Type 3 $4B | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. | `82:82A3`, `87:C7C9`, `82:8191` |
| Type 3 $4B | +$1C | 2 | Signed vertical velocity, positive upward. The slow phases install -256 or +256. | `87:C7CE`, `82:8183`, `87:C8E8`, `87:C8EC`, `87:C898` |
| Type 3 $4B | +$1E | 1 | Vertical acceleration magnitude subtracted each launch step. | `87:C7D3`, `82:8178` |
| Type 3 $4B | +$1F | 1 | Independent horizontal acceleration. Cleared by the high byte of the launch write. | `87:C7D3`, `82:8186` |
| Type 3 $4B | +$20 | 2 | Bank $86 collision offset. $D2F9 normally and $D2FD temporarily. | `87:C788`, `87:C956`, `87:C95A`, `87:C96C`, `87:C970` |
| Type 3 $4B | +$22 | 2 | Integer X snapshot before dispatch. | `80:D54A` |
| Type 3 $4B | +$24 | 2 | Integer Y snapshot before dispatch. | `80:D54E` |
| Type 3 $4B | +$26 | 1 | Ordinary contact damage 3. Zero for the larger detection test. | `87:C773`, `87:C95C`, `84:9D23`, `87:C974` |
| Type 3 $4B | +$27 | 1 | Health byte initialized to 3. Subsequent damage processing is external. | `87:C775` |
| Type 3 $4B | +$28 | 1 | Common value 3 overridden with zero by this initializer. | `82:8283`, `87:C777` |
| Type 3 $4B | +$33 | 1 | Phase timer reused for launch effect, movement durations and terminal delay. | `87:C7D9`, `87:C7E5`, `87:C827`, `87:C865`, `87:C890`, `87:C8BE`, `87:C8D0` |
| Type 3 $4B | +$34 | 2 | Nine-bit random value. Only the low byte is decremented on movement visits in actions 4 and 6. | `87:C836`, `87:C977` |
| Type 3 $4B | +$04 | 1 | X fraction in 1/256 pixel units. | `82:820D`, `82:8211` |
| Type 3 $4B | +$07 | 1 | Y fraction in 1/256 pixel units. | `82:8223`, `82:8227`, `82:8260`, `82:8265` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D265` | `F4 D2` | `80` | `80:D2F4` | `80:D264` | Early slot pass. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Main actor pass. |
| `80:F34E` | `98 F3` | `80` | `80:F398` | `80:D358` | Type 0 $0C bridge word. |
| `80:F399` | `C1 EB 82` | encoded | `82:EBC1` | `80:F398` | Outer object. |
| `82:EBC6` | `CC EB` | `82` | `82:EBCC` | `82:EBC3` | Outer initializer. |
| `82:EBDF` | `21 83 82` | encoded | `82:8321` | `82:EBDE` | Allocate the controller. |
| `80:F943` | `8F FA` | `80` | `80:FA8F` | `80:D55A` | Type 3 $28 bridge word. |
| `80:F989` | `3E FB` | `80` | `80:FB3E` | `80:D55A` | Type 3 $4B bridge word. |
| `80:FA90` | `19 D5 82` | encoded | `82:D519` | `80:FA8F` | Controller entry. |
| `80:FB3F` | `5E C7 87` | encoded | `87:C75E` | `80:FB3E` | Actor entry. |
| `82:D51E` | `26 D5` | `82` | `82:D526` | `82:D51B` | Controller setup. |
| `82:D520` | `76 D5` | `82` | `82:D576` | `82:D51B` | Controller active. |
| `82:D586` | `AB D9` | `82` | `82:D9AB` | `82:D585` | Replenish missing children. |
| `82:D9B6` | `21 83 82` | encoded | `82:8321` | `82:D9B5` | Allocate each child. |
| `87:C763` | `69 C7` | `87` | `87:C769` | `87:C760` | Initialize at byte offset 0. |
| `87:C765` | `8B C7` | `87` | `87:C78B` | `87:C760` | Update at byte offset 2. |
| `87:C767` | `DD C8` | `87` | `87:C8DD` | `87:C760` | Release at byte offset 4. |
| `87:C79F` | `A9 C7` | `87` | `87:C7A9` | `87:C790` | Launch at byte offset 0. |
| `87:C7A1` | `17 C8` | `87` | `87:C817` | `87:C790` | Long descent at byte offset 2. |
| `87:C7A3` | `56 C8` | `87` | `87:C856` | `87:C790` | Short descent at byte offset 4. |
| `87:C7A5` | `88 C8` | `87` | `87:C888` | `87:C790` | Ascent at byte offset 6. |
| `87:C7A7` | `B6 C8` | `87` | `87:C8B6` | `87:C790` | Terminal delay at byte offset 8. |
| `87:C76A` | `7D 82 82` | encoded | `82:827D` | `87:C769` | Initialize defaults. |
| `87:C78C` | `4C C9` | `87` | `87:C94C` | `87:C78B` | Check the larger region. |
| `87:C95F` | `03 9B 84` | encoded | `84:9B03` | `87:C95E` | Probe contact with zero damage. |
| `87:C794` | `43 9B 84` | encoded | `84:9B43` | `87:C793` | Incoming contact. |
| `87:C798` | `03 9B 84` | encoded | `84:9B03` | `87:C797` | Outgoing contact. |
| `87:C79C` | `B4 80 82` | encoded | `82:80B4` | `87:C79B` | Camera handling. |
| `87:C7EA` | `EF C8` | `87` | `87:C8EF` | `87:C7E9` | First launch effect. |
| `87:C7FC` | `1F C9` | `87` | `87:C91F` | `87:C7FB` | Threshold effect. |
| `87:C80F` | `74 81 82` | encoded | `82:8174` | `87:C80E` | Accelerate and step. |
| `87:C84E` | `5D 82 82` | encoded | `82:825D` | `87:C84D` | Vertical movement. |
| `87:C841` | `E6 C8` | `87` | `87:C8E6` | `87:C840` | Install descent. |
| `87:C86E` | `E6 C8` | `87` | `87:C8E6` | `87:C86D` | Reinstall descent. |
| `87:C883` | `82 C9` | `87` | `87:C982` | `87:C882` | Check depth. |
| `87:C886` | `77 C9` | `87` | `87:C977` | `87:C885` | Descent countdown. |
| `87:C8B4` | `77 C9` | `87` | `87:C977` | `87:C8B3` | Ascent countdown. |
| `87:C8D9` | `45 A4 84` | encoded | `84:A445` | `87:C8D8` | Final allocation. |
| `87:C8E3` | `98 83 82` | encoded | `82:8398` | `87:C8E2` | Release current actor. |
| `87:C8F0` | `D3 82 82` | encoded | `82:82D3` | `87:C8EF` | Fifth-visit small object. |
| `87:C926` | `D3 82 82` | encoded | `82:82D3` | `87:C925` | Threshold small object. |
| `84:A446` | `21 83 82` | encoded | `82:8321` | `84:A445` | Final actor uses the main pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Establish the normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB selects $86 for absolute ROM data reads. Indexed code tables use the program bank instead.
```

### 80:D264

Locate the early object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; Process the $30-byte slots including type 0.
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero continues at the main actor pass.
```

### 80:D271

Enter actor processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Calls the scan after the earlier type 0 path.
```

### 80:D354

Type 0 selector dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D354   8   8   LDA $0A
80:D356   8   8   ASL A
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; Twice $0C indexes program-bank words at $80:F336.
```

### 80:F398

Type 0 $0C bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F398   8   8   JSL $82EBC1       ; Long call into bank $82 followed by local return.
80:F39C   8   8   RTS
```

### 82:EBC1

Type 0 lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
82:EBC1   8   8   LDX $01
82:EBC3   8   8   JMP ($EBC6,X)     ; Use even +$01 directly as a byte offset.
```

### 82:EBCC

Create the controller on initialization.

```asm
; Source    M   X   Instruction       Interpretation
82:EBCC   8   8   LDA #$02
82:EBCE   8   8   STA $01           ; Advance the outer object before trying to allocate.
82:EBD0   8   8   REP #$20
82:EBD2  16   8   STZ $1A           ; Clear the future link as a word.
82:EBD4  16   8   STZ $1C
82:EBD6  16   8   SEP #$20
82:EBD8   8   8   LDA #$02
82:EBDA   8   8   STA $0F
82:EBDC   8   8   STA $10
82:EBDE   8   8   JSL $828321       ; Actor allocator returns X16 and sets Z on success.
```

### 82:EBE2

Commit the type 3 $28 link.

```asm
; Source    M   X   Instruction       Interpretation
82:EBE2   8  16   BNE $82:EBF1      ; BNE skips all writes on exhaustion. This initializer has already advanced.
82:EBE4   8  16   INC $0000,X       ; Claim the free actor.
82:EBE7   8  16   LDA #$28
82:EBE9   8  16   STA $000A,X       ; Set its selector to $28.
82:EBEC   8  16   STZ $000B,X       ; Clear its subtype.
82:EBEF   8  16   STX $1A           ; Retain the 16-bit actor slot address in the outer object.
82:EBF1   8  16   SEP #$10
82:EBF3   8   8   RTL
```

### 80:D500

Scan main actors in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20          ; A child created in a later slot can be visited by the same scan. An earlier slot waits for a subsequent pass.
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Save position and dispatch the type 3 selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the pre-update integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save the pre-update integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 before dispatch.
80:D556   8   8   LDA $0A           ; Read +$0A with M8.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ASL and TAX turn the selector into a byte offset for $80:F8F3. $4B selects $80:F989.
```

### 80:FA8F

Type 3 $28 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA8F   8   8   JSL $82D519       ; Call the controller in bank $82.
80:FA93   8   8   RTS
```

### 80:FB3E

Type 3 $4B bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB3E   8   8   JSL $87C75E       ; JSL has a three-byte operand. The callee returns by RTL.
80:FB42   8   8   RTS               ; Return to the local actor walker.
```

### 82:D519

Select the controller lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
82:D519   8   8   LDX $01
82:D51B   8   8   JMP ($D51E,X)     ; Program bank $82 supplies the destination bank.
```

### 82:D526

Advance the new controller.

```asm
; Source    M   X   Instruction       Interpretation
82:D526   8   8   LDA #$02
82:D528   8   8   STA $01           ; Set +$01 to 2, the offset for active dispatch.
```

### 82:D576

Order competing producer calls.

```asm
; Source    M   X   Instruction       Interpretation
82:D576   8   8   STZ $30
82:D578   8   8   JSL $82806E       ; Camera helper determines the local flag.
82:D57C   8   8   BCC $82:D580
82:D57E   8   8   INC $30
82:D580   8   8   STZ $2C
82:D582   8   8   JSR $D97A         ; A timed $49 sibling can consume an actor before this batch.
82:D585   8   8   JSR $D9AB         ; Revisit the six occupancy bytes each active pass.
```

### 82:D9AB

Refill six logical positions in order 5 through 0.

```asm
; Source    M   X   Instruction       Interpretation
82:D9AB   8   8   REP #$10
82:D9AD   8  16   LDY #$0005        ; Use a 16-bit index for the occupancy array.
82:D9B0   8  16   LDA $1F3F,Y
82:D9B3   8  16   BNE $82:D9E2      ; Any nonzero byte skips this index.
82:D9B5   8  16   JSL $828321       ; The allocator preserves Y.
82:D9B9   8  16   BNE $82:D9E5      ; BNE aborts all lower indices on exhaustion. Existing claims survive and a later active pass can retry.
82:D9BB   8  16   INC $0000,X       ; Claim the new slot.
82:D9BE   8  16   LDA #$4B
82:D9C0   8  16   STA $000A,X       ; Set actor selector $4B. This is the direct immediate assignment found in the image.
82:D9C3   8  16   STA $1F3F,Y       ; Write the same constant to occupancy[i], not the slot address.
82:D9C6   8  16   TYA
82:D9C7   8  16   STA $000B,X       ; Store i as subtype for initialization and eventual release.
82:D9CA   8  16   PHY
82:D9CB   8  16   REP #$20
82:D9CD  16  16   AND #$00FF        ; A word mask removes the stale upper byte after TYA. Two shifts give a four-byte coordinate stride.
82:D9D0  16  16   ASL A
82:D9D1  16  16   ASL A
82:D9D2  16  16   TAY
82:D9D3  16  16   LDA $CDDA,Y       ; Read X from $86:CDDA + 4*i. Pairs for i=0..5 are (5530,403), (5546,403), (5562,403), (5514,423), (5530,423), (5546,423).
82:D9D6  16  16   STA $0005,X
82:D9D9  16  16   LDA $CDDC,Y       ; Read Y from $86:CDDC + 4*i. Neither integer store writes the preceding fractional byte.
82:D9DC  16  16   STA $0008,X
82:D9DF  16  16   SEP #$20
82:D9E1   8  16   PLY
82:D9E2   8  16   DEY
82:D9E3   8  16   BPL $82:D9B0      ; Continue through index zero, then restore 8-bit indices.
82:D9E5   8  16   SEP #$10
82:D9E7   8   8   RTS
```

### 82:8321

Find the first available main actor.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; REP establishes M16 and X16 regardless of the caller's initial index size.
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero leading word selects a free slot.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance $40 bytes per candidate in [$0E68,$1228), giving 15 slots.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Continue below the exclusive limit. Exhaustion returns nonzero.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01
82:833A   8  16   RTL
```

### 82:833B

Signal allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 sets Z and M. X stays 16-bit and points at the free slot.
82:833D   8  16   RTL
```

### 87:C75E

Select lifecycle by byte offset with M8 and X8 from the walker.

```asm
; Source    M   X   Instruction       Interpretation
87:C75E   8   8   LDX $01
87:C760   8   8   JMP ($C763,X)     ; No shift or bounds test. +$01 selects a word in program bank $87.
```

### 87:C769

Initialize the actor and choose its first motion.

```asm
; Source    M   X   Instruction       Interpretation
87:C769   8   8   JSL $82827D       ; Common initializer sets +$01=2, imports type data and clears both velocities and acceleration bytes.
87:C76D   8   8   LDA #$06
87:C76F   8   8   STA $12           ; Write 6 to +$12.
87:C771   8   8   LDA #$03
87:C773   8   8   STA $26           ; Set ordinary contact damage to 3.
87:C775   8   8   STA $27           ; Set the health byte to 3.
87:C777   8   8   STZ $28           ; Override the common +$28 value with zero.
87:C779   8   8   LDA $0B
87:C77B   8   8   CMP #$03
87:C77D   8   8   BCC $87:C783      ; Subtypes below 3 preserve the initial action, normally 0.
87:C77F   8   8   LDA #$02
87:C781   8   8   STA $02           ; Indices 3 through 5 start in action 2.
87:C783   8   8   REP #$20
87:C785  16   8   LDA #$D2F9
87:C788  16   8   STA $20           ; Install the normal collision offset $D2F9 as a word. RTL leaves M16.
87:C78A  16   8   RTL
```

### 82:827D

Load actor defaults using a selector minus one.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Advance lifecycle to active.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; $86:A5E4 + 2*($4B-1) is $86:A678. The first byte is $81.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; The second byte $79 indexes two separate long-addressed tables in bank $7F.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear both velocity words.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E           ; Zero the two independent acceleration bytes together.
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 87:C78B

Run the contact probe, one action and the ordinary contact path.

```asm
; Source    M   X   Instruction       Interpretation
87:C78B   8   8   JSR $C94C         ; This probe can select action 8 before +$02 is sampled.
87:C78E   8   8   LDX $02
87:C790   8   8   JSR ($C79F,X)     ; JSR through five local action words. All return to the shared contact path.
87:C793   8   8   JSL $849B43       ; Check incoming weapon contact. No conditional branch intervenes.
87:C797   8   8   JSL $849B03       ; Run ordinary outgoing contact.
87:C79B   8   8   JML $8280B4       ; Tail-call the camera eligibility helper.
```

### 87:C94C

Test a larger area before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:C94C   8   8   LDA $02
87:C94E   8   8   BEQ $87:C976      ; Skip action 0.
87:C950   8   8   CMP #$08
87:C952   8   8   BEQ $87:C976      ; Skip action 8.
87:C954   8   8   LDA #$FD
87:C956   8   8   STA $20           ; Build offset $D2FD using two byte stores. The record in bank $86 is centered with half extents 16 and 16.
87:C958   8   8   LDA #$D2
87:C95A   8   8   STA $21
87:C95C   8   8   STZ $26           ; Suppress ordinary damage for this probe.
87:C95E   8   8   JSL $849B03
87:C962   8   8   BEQ $87:C96A      ; Zero leaves the action unchanged.
87:C964   8   8   LDA #$08
87:C966   8   8   STA $02           ; Nonzero selects action 8 and clears its setup latch.
87:C968   8   8   STZ $03
87:C96A   8   8   LDA #$F9
87:C96C   8   8   STA $20           ; Restore $D2F9, centered with half extents 6 and 7.
87:C96E   8   8   LDA #$D2
87:C970   8   8   STA $21
87:C972   8   8   LDA #$03
87:C974   8   8   STA $26           ; Restore damage 3 on either result.
87:C976   8   8   RTS
```

### 84:9D23

Distinguish a player contact result from damage.

```asm
; Source    M   X   Instruction       Interpretation
84:9D23   8  16   LDA $26           ; Read actor damage while the target index is 16-bit.
84:9D25   8  16   BEQ $84:9D79
84:9D27   8  16   BMI $84:9D79      ; Zero or negative takes the success exit without the following damage update.
```

### 84:9D79

Return a positive contact result.

```asm
; Source    M   X   Instruction       Interpretation
84:9D79   8  16   SEP #$10          ; Restore short indices and return A=1.
84:9D7B   8   8   LDA #$01
84:9D7D   8   8   RTL
```

### 87:C7A9

Action 0 launches the first three subtypes and tests Y before stepping.

```asm
; Source    M   X   Instruction       Interpretation
87:C7A9   8   8   LDX $03
87:C7AB   8   8   BNE $87:C7E1      ; A nonzero setup latch bypasses initialization.
87:C7AD   8   8   INC $03
87:C7AF   8   8   REP #$20
87:C7B1  16   8   JSL $849086
87:C7B5  16   8   AND #$00FF
87:C7B8  16   8   STA $0000         ; Keep the low random byte as a zero-extended word in scratch RAM.
87:C7BB  16   8   LDA $0B
87:C7BD  16   8   AND #$00FF
87:C7C0  16   8   ASL A
87:C7C1  16   8   TAX
87:C7C2  16   8   LDA $D305,X       ; $86:D305 + 2*i supplies signed bases -768, -512 or -256.
87:C7C5  16   8   CLC
87:C7C6  16   8   ADC $0000
87:C7C9  16   8   STA $1A           ; Use base plus 0..255 for signed X velocity.
87:C7CB  16   8   LDA #$0700
87:C7CE  16   8   STA $1C           ; Set upward velocity to $0700 in units of 1/256 pixel per step.
87:C7D0  16   8   LDA #$0040
87:C7D3  16   8   STA $1E           ; $0040 puts 64 in vertical acceleration and zero in horizontal acceleration.
87:C7D5  16   8   SEP #$20
87:C7D7   8   8   LDA #$05
87:C7D9   8   8   STA $33
87:C7DB   8   8   LDA #$01
87:C7DD   8   8   JSL $848F07       ; Sequence 1. Setup falls through to the first step.
87:C7E1   8   8   LDA $33
87:C7E3   8   8   BEQ $87:C7F0      ; An expired counter cannot retrigger the side effect.
87:C7E5   8   8   DEC $33
87:C7E7   8   8   BNE $87:C7F0
87:C7E9   8   8   JSR $C8EF         ; The fifth visit including setup attempts a separate object.
87:C7EC   8   8   LDA #$30
87:C7EE   8   8   TSB $11           ; Set bits $30 regardless of allocation.
87:C7F0   8   8   REP #$20
87:C7F2  16   8   LDA $08
87:C7F4  16   8   CMP #$01A0
87:C7F7  16   8   SEP #$20
87:C7F9   8   8   BCC $87:C80E      ; Unsigned Y below 416 skips the transition. Starting at 403 with zero fraction, n ideal steps give 403+n*(n-55)/8. The first qualifying position is after step 57.
87:C7FB   8   8   JSR $C91F         ; Attempt a second effect at the threshold.
87:C7FE   8   8   LDX #$02
87:C800   8   8   JSL $849086
87:C804   8   8   AND #$03
87:C806   8   8   BNE $87:C80A      ; Nonzero low two bits keep X=2. Zero selects 8.
87:C808   8   8   LDX #$08
87:C80A   8   8   STX $02           ; Set the next action and clear its latch.
87:C80C   8   8   STZ $03
87:C80E   8   8   JSL $828174       ; Apply acceleration and motion even on the transition visit.
87:C812   8   8   JSL $848EEA       ; Advance the sequence.
87:C816   8   8   RTS
```

### 82:8174

Apply two separate acceleration bytes before moving.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E           ; Mask +$1E to eight bits. Negation of acceleration minus velocity yields the new vertical velocity.
82:817A  16   8   AND #$00FF
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C
82:8185  16   8   SEC
82:8186  16   8   LDA $1F           ; Repeat with +$1F for horizontal motion.
82:8188  16   8   AND #$00FF
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A
82:8193  16   8   BRA $82:820B      ; Continue to the shared integrator.
```

### 87:C817

Action 2 sets a delayed descent.

```asm
; Source    M   X   Instruction       Interpretation
87:C817   8   8   LDX $03
87:C819   8   8   BNE $87:C843      ; Branch to the movement path once initialized.
87:C81B   8   8   INC $03
87:C81D   8   8   JSL $849086
87:C821   8   8   AND #$03
87:C823   8   8   TAX
87:C824   8   8   LDA $D301,X       ; Two random bits index $86:D301, selecting 96, 128, 160 or 192.
87:C827   8   8   STA $33
87:C829   8   8   LDA #$30
87:C82B   8   8   TSB $11           ; Set bits $30 in the attribute byte.
87:C82D   8   8   REP #$20
87:C82F  16   8   JSL $849086
87:C833  16   8   AND #$01FF
87:C836  16   8   STA $34           ; Store a nine-bit draw as a word. Later decrement uses only its low byte.
87:C838  16   8   SEP #$20
87:C83A   8   8   LDA #$01
87:C83C   8   8   JSL $848F07
87:C840   8   8   JMP $C8E6         ; Finish at common downward speed setup without stepping.
```

### 87:C843

Move down for the selected number of visits.

```asm
; Source    M   X   Instruction       Interpretation
87:C843   8   8   DEC $33
87:C845   8   8   BNE $87:C84D      ; While nonzero, proceed directly to vertical motion.
87:C847   8   8   LDA #$04
87:C849   8   8   STA $02           ; Expiration selects action 4, clears the latch and still steps once.
87:C84B   8   8   STZ $03
87:C84D   8   8   JSL $82825D       ; No depth test or secondary decrement runs in this action.
87:C851   8   8   JSL $848EEA
87:C855   8   8   RTS
```

### 87:C856

Action 4 begins a shorter descent.

```asm
; Source    M   X   Instruction       Interpretation
87:C856   8   8   LDX $03
87:C858   8   8   BNE $87:C870      ; Skip setup if latched.
87:C85A   8   8   INC $03
87:C85C   8   8   JSL $849086
87:C860   8   8   AND #$1F
87:C862   8   8   CLC
87:C863   8   8   ADC #$30
87:C865   8   8   STA $33           ; The low five bits plus 48 give 48..79 movement visits.
87:C867   8   8   LDA #$01
87:C869   8   8   JSL $848F07
87:C86D   8   8   JMP $C8E6         ; Set downward speed and return without movement.
```

### 87:C8E6

Install downward velocity by two byte stores.

```asm
; Source    M   X   Instruction       Interpretation
87:C8E6   8   8   LDA #$00
87:C8E8   8   8   STA $1C           ; Clear the low byte.
87:C8EA   8   8   LDA #$FF
87:C8EC   8   8   STA $1D           ; High byte $FF gives -256, so subtracting the velocity adds one pixel to Y.
87:C8EE   8   8   RTS
```

### 87:C870

Action 4 moves and applies two overrides.

```asm
; Source    M   X   Instruction       Interpretation
87:C870   8   8   DEC $33
87:C872   8   8   BNE $87:C87A      ; While nonzero keep the descent action.
87:C874   8   8   LDA #$06
87:C876   8   8   STA $02           ; On zero schedule action 6 before moving.
87:C878   8   8   STZ $03
87:C87A   8   8   JSL $82825D
87:C87E   8   8   JSL $848EEA
87:C882   8   8   JSR $C982         ; Test the updated depth.
87:C885   8   8   JMP $C977         ; Tail-call the secondary countdown even when the depth limit fired.
```

### 87:C982

Apply the descent depth limit.

```asm
; Source    M   X   Instruction       Interpretation
87:C982   8   8   REP #$20
87:C984  16   8   LDA $08
87:C986  16   8   CMP #$02B0
87:C989  16   8   SEP #$20
87:C98B   8   8   BCC $87:C993      ; Unsigned Y below $02B0 returns unchanged.
87:C98D   8   8   LDA #$08
87:C98F   8   8   STA $02           ; At 688 or deeper replace the selected action with 8 and reset the latch.
87:C991   8   8   STZ $03
87:C993   8   8   RTS
```

### 87:C888

Action 6 begins a fixed ascent.

```asm
; Source    M   X   Instruction       Interpretation
87:C888   8   8   LDX $03
87:C88A   8   8   BNE $87:C8A1      ; Skip preparation on later visits.
87:C88C   8   8   INC $03
87:C88E   8   8   LDA #$1E
87:C890   8   8   STA $33           ; Set 30 movement visits.
87:C892   8   8   LDA #$00
87:C894   8   8   STA $1C
87:C896   8   8   LDA #$01
87:C898   8   8   STA $1D           ; High byte 1 and low byte 0 give +256 or one pixel up.
87:C89A   8   8   LDA #$00
87:C89C   8   8   JSL $848F07       ; Select sequence 0 and return without stepping.
87:C8A0   8   8   RTS
```

### 87:C8A1

Step upward and return to descent.

```asm
; Source    M   X   Instruction       Interpretation
87:C8A1   8   8   DEC $33
87:C8A3   8   8   BNE $87:C8AB      ; Nonzero bypasses action selection.
87:C8A5   8   8   LDA #$04
87:C8A7   8   8   STA $02           ; Select action 4 and reset the latch before the last upward step.
87:C8A9   8   8   STZ $03
87:C8AB   8   8   JSL $82825D
87:C8AF   8   8   JSL $848EEA
87:C8B3   8   8   JMP $C977         ; Only the secondary countdown can override here. There is no depth check.
```

### 87:C977

Consume one secondary tick only on movement visits of actions 4 and 6.

```asm
; Source    M   X   Instruction       Interpretation
87:C977   8   8   DEC $34           ; M8 decrements +$34 alone. An initial low byte of zero takes 256 such visits.
87:C979   8   8   BNE $87:C981      ; A nonzero remainder preserves the action.
87:C97B   8   8   LDA #$08
87:C97D   8   8   STA $02           ; Zero overrides even a scheduled reversal with action 8.
87:C97F   8   8   STZ $03
87:C981   8   8   RTS
```

### 87:C8B6

Action 8 arms a one-tick terminal delay.

```asm
; Source    M   X   Instruction       Interpretation
87:C8B6   8   8   LDX $03
87:C8B8   8   8   BNE $87:C8C1      ; After setup branch to the countdown.
87:C8BA   8   8   INC $03
87:C8BC   8   8   LDA #$01
87:C8BE   8   8   STA $33           ; Write one and return without decrement.
87:C8C0   8   8   RTS
```

### 87:C8C1

Expire the delay and request a final actor.

```asm
; Source    M   X   Instruction       Interpretation
87:C8C1   8   8   LDA $7F8379
87:C8C5   8   8   STA $11           ; Copy the long-addressed attribute byte.
87:C8C7   8   8   LDA $33
87:C8C9   8   8   LSR A
87:C8CA   8   8   BCC $87:C8D0      ; An even remaining count skips the mask. The initial value 1 takes the odd path.
87:C8CC   8   8   LDA #$0E
87:C8CE   8   8   TRB $11           ; Clear bits $0E when selected.
87:C8D0   8   8   DEC $33
87:C8D2   8   8   BNE $87:C8DC      ; A remaining count postpones the transition.
87:C8D4   8   8   LDA #$04
87:C8D6   8   8   STA $01           ; Choose outer lifecycle 4. Common contact handling still follows the RTS.
87:C8D8   8   8   JSL $84A445       ; Attempt $4A while this actor still occupies a slot.
87:C8DC   8   8   RTS
```

### 87:C8DD

Release the logical position and actor.

```asm
; Source    M   X   Instruction       Interpretation
87:C8DD   8   8   LDX $0B
87:C8DF   8   8   STZ $1F3F,X       ; Zero $1F3F + subtype so the controller can refill the position.
87:C8E2   8   8   JML $828398       ; Tail-call common cleanup.
```

### 87:C8EF

Try to allocate a $20-byte effect slot.

```asm
; Source    M   X   Instruction       Interpretation
87:C8EF   8   8   JSL $8282D3       ; The allocator returns a 16-bit slot index and success in Z.
```

### 87:C8F3

Populate the fifth-visit object.

```asm
; Source    M   X   Instruction       Interpretation
87:C8F3   8  16   BNE $87:C91C      ; Nonzero skips writes and restores widths. The parent timer is already zero.
87:C8F5   8  16   INC $0000,X
87:C8F8   8  16   LDA #$10
87:C8FA   8  16   STA $000A,X       ; The small-slot selector is $10.
87:C8FD   8  16   LDA #$1A
87:C8FF   8  16   STA $000B,X       ; Use subtype $1A.
87:C902   8  16   LDA #$30
87:C904   8  16   STA $0011,X       ; Install attribute bits $30.
87:C907   8  16   REP #$20
87:C909  16  16   LDA $0B
87:C90B  16  16   AND #$00FF
87:C90E  16  16   ASL A
87:C90F  16  16   TAY
87:C910  16  16   LDA $D30B,Y       ; $86:D30B + 2*i gives X=5531,5547,5563 for the launch indices.
87:C913  16  16   STA $0005,X
87:C916  16  16   LDA #$0178
87:C919  16  16   STA $0008,X       ; Set Y to 376.
87:C91C  16  16   SEP #$30
87:C91E   8   8   RTS
```

### 87:C91F

Gate the threshold allocation on the camera helper.

```asm
; Source    M   X   Instruction       Interpretation
87:C91F   8   8   JSL $82806E
87:C923   8   8   BCS $87:C94B      ; Carry set skips the allocation.
87:C925   8   8   JSL $8282D3       ; On the attempted path the allocator widens X.
```

### 87:C929

Create a second small object if there is room.

```asm
; Source    M   X   Instruction       Interpretation
87:C929   8  16   BNE $87:C949      ; On failure skip writes and restore widths.
87:C92B   8  16   INC $0000,X
87:C92E   8  16   LDA #$0C
87:C930   8  16   STA $000A,X       ; Use small-slot selector $0C and clear its subtype.
87:C933   8  16   STZ $000B,X
87:C936   8  16   LDA #$2E
87:C938   8  16   JSL $8088A2       ; Issue command $2E only on successful allocation.
87:C93C   8  16   REP #$20
87:C93E  16  16   LDA $05
87:C940  16  16   STA $0005,X       ; Copy the actor integer X.
87:C943  16  16   LDA #$01A0
87:C946  16  16   STA $0008,X       ; Use fixed Y=416.
87:C949  16  16   SEP #$30
87:C94B   8   8   RTS
```

### 82:82D3

Search the separate short-object pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero leading word shares the Z-set success exit of the actor allocator.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride $20 in [$1928,$1D08) gives 31 candidates.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; At the end return nonzero without claiming a slot.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 84:A445

Attempt one last main actor allocation.

```asm
; Source    M   X   Instruction       Interpretation
84:A445   8   8   JSL $828321       ; A successful call returns X16.
```

### 84:A449

Set the final actor type and position.

```asm
; Source    M   X   Instruction       Interpretation
84:A449   8  16   BNE $84:A45F      ; An exhausted pool skips this spawn with no local retry.
84:A44B   8  16   INC $0000,X
84:A44E   8  16   LDA #$4A
84:A450   8  16   STA $000A,X       ; Write selector $4A.
84:A453   8  16   REP #$20
84:A455  16  16   LDA $05
84:A457  16  16   STA $0005,X       ; Copy integer X.
84:A45A  16  16   LDA $08
84:A45C  16  16   STA $0008,X       ; Copy integer Y.
84:A45F  16  16   SEP #$30
84:A461   8   8   RTL
```

### 82:820B

Integrate 24-bit positions using sign extension.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal velocity to the fractional and low integer X bytes.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Carry plus sign extension reaches the high X byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward velocity from fractional and low Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate borrow with sign extension. PLP restores the caller widths.
82:823A   8   8   STA $09
82:823C   8   8   PLP
```

### 82:825D

Vertical-only step used during slow motion.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP
82:825E   8   8   REP #$20
82:8260  16   8   LDA $07
82:8262  16   8   SEC
82:8263  16   8   SBC $1C           ; Subtract the stored velocity without applying acceleration.
82:8265  16   8   STA $07
82:8267  16   8   SEP #$20
82:8269   8   8   BIT $1D
82:826B   8   8   BMI $82:8275      ; Negative velocity needs $FF as the high extension.
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00
82:8271   8   8   STA $09
82:8273   8   8   PLP
```

### 82:8275

Finish a downward step.

```asm
; Source    M   X   Instruction       Interpretation
82:8275   8   8   LDA $09
82:8277   8   8   SBC #$FF          ; Subtract $FF with the prior borrow for a negative word.
82:8279   8   8   STA $09
82:827B   8   8   PLP
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Data/catalog.json`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `docs/levels/x1-chameleon-arena.md`
- `XSharp/Engine/BaseEngine.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`

## Open questions

- Static reachability only. The native tuple and selector writes support this chain but cannot establish the camera, controller lifetime, available slots or random draws in an actual run. No character name is inferred.
- The direct immediate store search located $82:D9BE. Computed selector writes or other indirect producers remain possible. Alternate collision targets, offscreen accounting and exceptional death paths outside the reviewed lifecycle require separate traces.
