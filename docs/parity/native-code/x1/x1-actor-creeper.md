# X1 — Creeper held-state checks and retirement

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No type 3 ID $1F row was found in the thirteen X1 package streams. Stage 02 has three parent $1E rows, indices 34..36. The parent allocates from the same forward-scanned enemy pool and stores a 16-bit child address. On an ordinary pass, a slot ahead of the parent can initialize later in the same pass. A slot already visited must wait. State $02 returns immediately from the local procedure, yet the wrapper still checks activity, projectile hits, the material under the integer origin and possible contact. A lethal projectile result can request a drop before destruction. A material byte at least $34 skips that request. Offscreen motion retirement clears the slot first and bypasses both checks. The launch and contact tables use DBR $86, the local dispatch uses bank $82 and the outer table uses program bank $80.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$00 | 1 | Activity. The initial value one runs on an ordinary scan. The wrapper exits when a motion tail clears it. | `82:A894`, `80:D508`, `82:A992`, `82:839A` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$01 | 1 | Even byte offset. $00 initializes, $02 holds, $04 moves through the air and $06 follows the floor. | `82:A98D`, `82:827F`, `82:A8EF`, `82:AA4B`, `82:AAB5` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$0A | 1 | Object selector $1F for the enemy directory. | `82:A899`, `80:D556`, `82:8285` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$0B | 1 | Launch subtype 0, 1 or 2. Word loads also fetch +$0C, but the byte index keeps only twice the low byte modulo 256. | `82:A8AA`, `82:AA01`, `82:AA04`, `82:AA0A`, `82:AA0D` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$0E | 1 | Display flags. The scheduler clears bit seven and the attack scan requires a nonzero byte. | `80:D554`, `84:9B51`, `82:839E` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$11 | 1 | Facing bit $40 and attribute bits $0E. A hit can clear the attribute mask before the next update restores it. | `82:A8C3`, `82:A98B`, `82:A99F`, `82:AA67` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update. The landing magnitude is $0080. | `82:AA15`, `82:AA3F`, `82:AA75`, `82:AAA5` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$1C | 2 | Positive-up signed vertical velocity. Zero at initialization and explicitly cleared on loss of support. | `82:82A5`, `82:AAAF`, `82:AAB1` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$1E | 1 | Gravity byte $40, subtracted from the stored VY on airborne movement. | `82:AA20`, `82:AA23` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$20 | 2 | Collision descriptor low word $CB5A in data bank $86. Its first four bytes encode center offset (0,1) and half extents (6,6). | `82:AA1A`, `82:AA27` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$27 | 1 | HP in low seven bits. A lethal result can leave $80 until the wrapper masks the hit bit. | `82:A9E5`, `84:9E94`, `84:9EA2`, `82:A9A1` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$28 | 1 | Damage class three. Double for the row displacement lookup. | `82:8283`, `84:9E1E` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$29 | 2 | Signed horizontal and vertical probe bytes. Both are explicitly zero for the post-state material check. | `82:A9B5`, `82:A9B7`, `82:A9B9` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$2B | 1 | Low two bits are side contacts and bit two is support. The floor test follows wall reversal in both moving modes. | `82:AA2B`, `82:AA43`, `82:AA91`, `82:AAA9` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$2F | 1 | Set to $FF at initialization and on losing support, cleared on landing. | `82:A9F1`, `82:AA53`, `82:AABF` |
| Creeper D=$0E68+$40*i, 0<=i<15 | +$33 | 1 | Cached attribute mask from initialization, merged into +$11 before mode dispatch. | `82:A9E1`, `82:A989` |
| Mad Pecker parent | +$31 | 2 | Absolute child slot address. Normal release clears the link. Parent destruction uses a nonzero link to write mode $04. | `82:A8C6`, `82:A8E4`, `82:A8E9`, `82:A941` |
| Projectile X=$1228+$40*i, 0<=i<8 | +$0A | 1 | ID indexes the damage row for the current actor class. The actor and projectile are distinct records. | `84:9E15`, `84:9E1B` |
| DBR $86 | $CB64 | 2 | First of three little-endian launch magnitudes $0200, $0100 and $0080 at stride two. No explicit clamp in the native lookup. | `82:AA05`, `82:AA0E` |
| DBR $86 | $EF3D | 2 | Relative offset $00A0 for class three. The effective row starts at $EF37+$00A0=$EFD7 and uses one byte per projectile ID. | `84:9E25`, `84:9E29`, `84:9E40` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F931` | `62 FA` | `80` | `80:FA62` | `80:D55A` | Object $1F. Offset $3E from $F8F3 in the 108-word directory preceding the first return stub at $F9CB. |
| `80:FA63` | `89 A9 82` | encoded | `82:A989` | `80:FA62` | Long call to the child handler. |
| `82:A882` | `21 83 82` | encoded | `82:8321` | `82:A881` | Parent requests an enemy record from the common pool. |
| `82:A9C9` | `D1 A9` | `82` | `82:A9D1` | `82:A98F` | Mode 0 in the four-word bank-local table, initialize. |
| `82:A9CB` | `22 AA` | `82` | `82:AA22` | `82:A98F` | Mode 2 in the four-word bank-local table, hold by returning. |
| `82:A9CD` | `23 AA` | `82` | `82:AA23` | `82:A98F` | Mode 4 in the four-word bank-local table, airborne. |
| `82:A9CF` | `89 AA` | `82` | `82:AA89` | `82:A98F` | Mode 6 in the four-word bank-local table, grounded. |
| `82:A9D7` | `7D 82 82` | encoded | `82:827D` | `82:A9D6` | Install default mode and class before actor specialization. |
| `82:A998` | `43 9B 84` | encoded | `84:9B43` | `82:A997` | Projectile scan shared by all four modes. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Overlap test with a live projectile address in X. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Near jump to the damage-row selector. |
| `82:A9AA` | `7F A3 84` | encoded | `84:A37F` | `82:A9A9` | Lethal hit requests the item service with index one. |
| `82:A9AE` | `AB A4 84` | encoded | `84:A4AB` | `82:A9AD` | Effect common to lethal hits and material removal. |
| `82:A9B2` | `98 83 82` | encoded | `82:8398` | `82:A9B1` | Remove the child after the destruction effect. |
| `82:A9BA` | `A0 90 84` | encoded | `84:90A0` | `82:A9B9` | Probe material with zero offsets. |
| `82:A9C2` | `03 9B 84` | encoded | `84:9B03` | `82:A9C1` | Check a player or vehicle contact. |
| `82:A9C6` | `B4 80 82` | encoded | `82:80B4` | `82:A9C5` | Display path after surviving the material check. |
| `82:AA24` | `E8 81 82` | encoded | `82:81E8` | `82:AA23` | Apply gravity and both axes. |
| `82:AA8A` | `3E 82 82` | encoded | `82:823E` | `82:AA89` | Grounded integration uses the horizontal axis only. |
| `82:AA28` | `BE 91 84` | encoded | `84:91BE` | `82:AA27` | Resolve airborne contact. |
| `82:AA8E` | `BE 91 84` | encoded | `84:91BE` | `82:AA8D` | Resolve grounded contact. |
| `82:AA7F` | `6E 80 82` | encoded | `82:806E` | `82:AA7E` | Airborne continuation checks the expanded camera window. |
| `82:AAC6` | `6E 80 82` | encoded | `82:806E` | `82:AAC5` | Grounded continuation shares the camera check. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D267

Choose the ordinary or restricted enemy loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero at $1F15 selects the ordinary pass.
80:D26C   8   8   JSR $D51D         ; Otherwise the sign of each activity byte gates controller execution.
80:D26F   8   8   BRA $80:D274      ; Do not visit the pool twice.
```

### 80:D271

Enter the ordinary loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The parent-created positive activity byte passes this loop's test.
```

### 80:D500

Visit fifteen $40-byte enemy records in increasing order.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Select byte A and indexes after installing the record as D.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip only a zero activity byte.
80:D50C   8   8   JSR $D546         ; Enter the common enemy dispatch. The parent and child share this pool.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Last base $11E8. Stop before $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D51D

Restricted loop admits negative activity to the controller.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68
80:D522  16   8   TCD
80:D523  16   8   SEP #$30
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538      ; Skip unused records.
80:D529   8   8   BPL $80:D530      ; A positive record such as a newly allocated Creeper takes the alternate path.
80:D52B   8   8   JSR $D550         ; Negative records enter dispatch without taking a new position snapshot.
80:D52E   8   8   BRA $80:D538      ; Continue at the shared stride calculation.
```

### 80:D530

Skip AI for nonnegative actors on the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D530   8   8   LDA $0E
80:D532   8   8   BPL $80:D538      ; Skip the alternate service unless display bit seven is set.
80:D534   8   8   JSL $82808F       ; This is not a call to the Creeper handler.
80:D538   8   8   REP #$21
80:D53A  16   8   TDC
80:D53B  16   8   ADC #$0040
80:D53E  16   8   CMP #$1228
80:D541  16   8   BCC $80:D522      ; Use the same exclusive pool bound.
80:D543  16   8   SEP #$30
80:D545   8   8   RTS
```

### 80:D546

Preserve the previous origin on the ordinary path and dispatch by object ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the prior integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save the prior integer Y.
80:D550  16   8   SEP #$20          ; Both loops reach this point with byte indexes.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear display bit seven before the controller.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double ID $1F to offset $3E.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read a near code pointer from bank $80. There is no local bounds check.
```

### 80:FA62

Enter the child controller through the object veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FA62   8   8   JSL $82A989       ; Long call at the target of directory word $80:F931.
80:FA66   8   8   RTS               ; Return through the scheduler's earlier JSR.
```

### 82:A881

The parent requests a child from the same pool.

```asm
; Source    M   X   Instruction       Interpretation
82:A881   8   8   JSL $828321       ; On return, M is eight bits but X and Y remain wide for slot addressing.
```

### 82:A885

Reject exhaustion without creating a child.

```asm
; Source    M   X   Instruction       Interpretation
82:A885   8  16   BEQ $82:A894      ; Z set branches to the first available record.
82:A887   8  16   SEP #$10          ; Restore X8 on failure.
82:A889   8   8   LDA #$06
82:A88B   8   8   STA $01           ; The parent enters cooldown mode $06.
82:A88D   8   8   STZ $02
82:A88F   8   8   LDA #$3C
82:A891   8   8   STA $33           ; Store the full delay of $3C on allocation failure.
82:A893   8   8   RTS
```

### 82:8321

The allocator always searches from the first record.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Widen the activity test to a full word.
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; Success requires both activity and mode to be zero.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by the same stride used in the update loop.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; The search can pick an earlier or later slot than the current parent.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Exhaustion returns Z clear and X16.
82:833A   8  16   RTL
```

### 82:833B

Return the selected address in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z without narrowing X.
82:833D   8  16   RTL
```

### 82:A894

Populate the child and remember its absolute WRAM slot address.

```asm
; Source    M   X   Instruction       Interpretation
82:A894   8  16   INC $0000,X       ; INC changes the free low byte to $01. The high mode byte stays zero.
82:A897   8  16   LDA #$1F
82:A899   8  16   STA $000A,X       ; Write Creeper ID $1F.
82:A89C   8  16   JSL $849086       ; One random draw supplies the speed selection.
82:A8A0   8  16   XBA
82:A8A1   8  16   LDA #$00
82:A8A3   8  16   XBA
82:A8A4   8  16   AND #$0F          ; Mask to a nibble before transferring to 16-bit Y. XBA cleared the hidden high byte.
82:A8A6   8  16   TAY
82:A8A7   8  16   LDA $CB4A,Y       ; Index $86:CB4A..CB59. Nibbles 0..4 select zero, 5..9 select one, 10..15 select two.
82:A8AA   8  16   STA $000B,X       ; Store only the one-byte subtype.
82:A8AD   8  16   REP #$20
82:A8AF  16  16   LDA $05
82:A8B1  16  16   STA $0005,X       ; Copy parent integer X.
82:A8B4  16  16   LDA $08
82:A8B6  16  16   SEC
82:A8B7  16  16   SBC #$0009
82:A8BA  16  16   STA $0008,X       ; Copy parent integer Y minus nine pixels.
82:A8BD  16  16   SEP #$20
82:A8BF   8  16   LDA $11
82:A8C1   8  16   AND #$40
82:A8C3   8  16   STA $0011,X       ; Pass facing bit $40 alone.
82:A8C6   8  16   STX $31           ; X16 stores the entire child address at parent +$31.
82:A8C8   8  16   SEP #$10          ; Restore byte indexes.
```

### 82:A8CA

Use the parent's animation flag to release a retained child.

```asm
; Source    M   X   Instruction       Interpretation
82:A8CA   8   8   LDA $0F
82:A8CC   8   8   BEQ $82:A8FC      ; Zero leaves the child in place.
82:A8CE   8   8   LDA $11
82:A8D0   8   8   AND #$40
82:A8D2   8   8   REP #$30          ; Widen both A and X while retaining Z from the facing mask.
82:A8D4  16  16   BEQ $82:A8DE      ; Facing bit clear chooses subtraction.
82:A8D6  16  16   LDA $05
82:A8D8  16  16   CLC
82:A8D9  16  16   ADC #$0012        ; Otherwise offset integer X by +18 pixels.
82:A8DC  16  16   BRA $82:A8E4      ; Join the common child write.
```

### 82:A8DE

Compute the left-facing release point.

```asm
; Source    M   X   Instruction       Interpretation
82:A8DE  16  16   LDA $05
82:A8E0  16  16   SEC
82:A8E1  16  16   SBC #$0012        ; Subtract 18 pixels from parent integer X.
```

### 82:A8E4

Release through the child address, leaving its Y and velocities alone.

```asm
; Source    M   X   Instruction       Interpretation
82:A8E4  16  16   LDX $31           ; Read the 16-bit pointer from the parent.
82:A8E6  16  16   STA $0005,X       ; Overwrite the child integer X only.
82:A8E9  16  16   STZ $31           ; Clear the retained pointer as a word.
82:A8EB  16  16   SEP #$20
82:A8ED   8  16   LDA #$04
82:A8EF   8  16   STA $0001,X       ; Write child mode $04 with M8 and X16.
82:A8F2   8  16   SEP #$10          ; Return to X8.
82:A8F4   8   8   LDA #$3C
82:A8F6   8   8   STA $33
82:A8F8   8   8   LDA #$06
82:A8FA   8   8   STA $01           ; Switch the parent to cooldown.
82:A8FC   8   8   RTS
```

### 82:A93F

The parent destruction path can release without repositioning.

```asm
; Source    M   X   Instruction       Interpretation
82:A93F   8   8   REP #$10
82:A941   8  16   LDX $31           ; Read the same stored address with X16.
82:A943   8  16   BEQ $82:A94A      ; Skip the child write for a null link.
82:A945   8  16   LDA #$04
82:A947   8  16   STA $0001,X       ; Set mode $04 immediately with no corresponding X, Y or object-ID check here.
82:A94A   8  16   JSL $828387       ; Clean up the parent.
82:A94E   8  16   SEP #$10
82:A950   8   8   RTS
```

### 82:A989

Run the selected procedure, even when its only instruction is RTS.

```asm
; Source    M   X   Instruction       Interpretation
82:A989   8   8   LDA $33
82:A98B   8   8   TSB $11           ; Reapply cached attribute bits before dispatch.
82:A98D   8   8   LDX $01           ; X8 receives the raw mode offset.
82:A98F   8   8   JSR ($A9C9,X)     ; Four two-byte program-bank pointers begin at $82:A9C9.
82:A992   8   8   LDA $00
82:A994   8   8   BNE $82:A997      ; Only a still-active actor enters the wrapper below.
82:A996   8   8   RTL               ; The motion tail may already have removed the actor.
```

### 82:A997

Process a projectile result before looking up terrain.

```asm
; Source    M   X   Instruction       Interpretation
82:A997   8   8   JSL $849B43       ; Run the projectile scan even after a held-state return. The scan has its own gates.
82:A99B   8   8   BEQ $82:A9B5      ; A zero result goes straight to the origin probe.
82:A99D   8   8   LDA #$0E
82:A99F   8   8   TRB $11           ; Clear attribute mask $0E on a nonzero result.
82:A9A1   8   8   LDA $27
82:A9A3   8   8   AND #$7F
82:A9A5   8   8   BNE $82:A9B5      ; Remaining low-seven-bit HP also continues to terrain.
82:A9A7   8   8   LDA #$01
82:A9A9   8   8   JSL $84A37F       ; The lethal route requests the drop service with A=1.
82:A9AD   8   8   JSL $84A4AB       ; Both lethal damage and high terrain codes reach this destruction service.
82:A9B1   8   8   JML $828398       ; Tail-clear the active record.
```

### 82:A9B5

Check the material at the integer origin with both probe offsets zero.

```asm
; Source    M   X   Instruction       Interpretation
82:A9B5   8   8   STZ $29
82:A9B7   8   8   STZ $2A           ; Both signed probe offsets are now zero.
82:A9B9   8   8   JSL $8490A0       ; Query the material byte at the current actor origin, including while held.
82:A9BD   8   8   CMP #$34
82:A9BF   8   8   BCS $82:A9AD      ; Unsigned values $34..$FF enter destruction at $A9AD, skipping the drop call.
82:A9C1   8   8   JSL $849B03       ; Lower values proceed to player or vehicle contact checks.
82:A9C5   8   8   JML $8280B4       ; Tail-call the shared display path.
```

### 82:A9D1

Preserve inherited facing across shared initialization and choose a signed speed.

```asm
; Source    M   X   Instruction       Interpretation
82:A9D1   8   8   LDA $11
82:A9D3   8   8   AND #$40
82:A9D5   8   8   PHA               ; Save only the facing mask.
82:A9D6   8   8   JSL $82827D       ; Shared initialization places the child in mode $02 and clears motion.
82:A9DA   8   8   PLA
82:A9DB   8   8   TSB $11           ; Merge the saved bit back into the newly initialized flags.
82:A9DD   8   8   LDA $11
82:A9DF   8   8   AND #$0E
82:A9E1   8   8   STA $33           ; Cache attribute bits $0E.
82:A9E3   8   8   LDA #$01
82:A9E5   8   8   STA $27           ; Start at one HP.
82:A9E7   8   8   LDA #$01
82:A9E9   8   8   STA $26           ; Set the contact value to one.
82:A9EB   8   8   LDA #$04
82:A9ED   8   8   STA $12
82:A9EF   8   8   LDA #$FF
82:A9F1   8   8   STA $2F           ; Set the airborne marker to $FF.
82:A9F3   8   8   LDA #$03
82:A9F5   8   8   JSL $848F07       ; Initialize selector $03.
82:A9F9   8   8   LDA $11
82:A9FB   8   8   AND #$40
82:A9FD   8   8   REP #$20          ; Widen only A. X is still eight bits and Z still reflects the facing test.
82:A9FF  16   8   BEQ $82:AA0A      ; Bit $40 clear takes the negative path.
82:AA01  16   8   LDA $0B
82:AA03  16   8   ASL A
82:AA04  16   8   TAX               ; A word was loaded and doubled, but X keeps just the low eight bits.
82:AA05  16   8   LDA $CB64,X       ; Use a positive magnitude from the bank $86 speed table.
82:AA08  16   8   BRA $82:AA15      ; Skip negation.
```

### 82:AA0A

Complete initialization and set the airborne gravity byte.

```asm
; Source    M   X   Instruction       Interpretation
82:AA0A  16   8   LDA $0B
82:AA0C  16   8   ASL A
82:AA0D  16   8   TAX               ; The low byte of twice the subtype indexes a word. Only offsets 0, 2 and 4 are established for this producer.
82:AA0E  16   8   LDA $CB64,X
82:AA11  16   8   EOR #$FFFF        ; Form the two's-complement negative speed.
82:AA14  16   8   INC A
82:AA15  16   8   STA $1A           ; Write signed VX in 1/256 pixel units.
82:AA17  16   8   LDA #$CB5A
82:AA1A  16   8   STA $20           ; Install the collision descriptor low word $CB5A.
82:AA1C  16   8   SEP #$20
82:AA1E   8   8   LDA #$40
82:AA20   8   8   STA $1E           ; Write a single gravity byte $40 after restoring M8.
```

### 82:AA22

Both initialization and mode $02 finish here.

```asm
; Source    M   X   Instruction       Interpretation
82:AA22   8   8   RTS               ; Return to $82:A992. Holding suppresses movement but leaves the common wrapper reachable.
```

### 82:827D

Initialize the fields the Creeper specializes after return.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set mode $02 before the child-specific code resumes.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Class $03 selects the damage row used in the hit handler.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX               ; Use 2*(ID-1), yielding $3C for $1F.
82:828A   8   8   LDA $A5E4,X       ; At DBR $86, $A5E4+$3C contains $2C.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; The companion resource index at $A621 is $2A.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Copy current attributes from the WRAM table before the parent direction is restored.
82:829F   8   8   STZ $30           ; Clear the hit exclusion byte.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Zero horizontal velocity.
82:82A5  16   8   STZ $1C           ; Zero vertical velocity.
82:82A7  16   8   STZ $1E           ; Clear both acceleration bytes.
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:AA23

Apply airborne movement, reverse at walls and reselect direction on landing.

```asm
; Source    M   X   Instruction       Interpretation
82:AA23   8   8   JSL $8281E8       ; Subtract the unsigned gravity byte from VY before adding VX and subtracting VY from position.
82:AA27   8   8   JSL $8491BE       ; Resolve contact at the moved position.
82:AA2B   8   8   LDA $2B
82:AA2D   8   8   AND #$03
82:AA2F   8   8   BEQ $82:AA43      ; Either side bit reverses both facing and signed VX.
82:AA31   8   8   LDA $11
82:AA33   8   8   EOR #$40
82:AA35   8   8   STA $11           ; Flip bit six.
82:AA37   8   8   REP #$20
82:AA39  16   8   LDA $1A
82:AA3B  16   8   EOR #$FFFF
82:AA3E  16   8   INC A
82:AA3F  16   8   STA $1A           ; Store the negated word.
82:AA41  16   8   SEP #$20
82:AA43   8   8   LDA $2B
82:AA45   8   8   AND #$04
82:AA47   8   8   BEQ $82:AA7A      ; No floor takes the animation and culling tail.
82:AA49   8   8   LDA #$06
82:AA4B   8   8   STA $01           ; Enter mode $06 on floor contact.
82:AA4D   8   8   LDA #$04
82:AA4F   8   8   JSL $848F07       ; Start selector $04 once.
82:AA53   8   8   STZ $2F           ; Clear the airborne marker.
82:AA55   8   8   LDA #$40
82:AA57   8   8   TRB $11           ; Discard the earlier facing decision even when a wall was hit during this update.
82:AA59   8   8   REP #$20
82:AA5B  16   8   LDA $0BAD
82:AA5E  16   8   SEC
82:AA5F  16   8   SBC $05           ; Carry is set for unsigned player X greater than or equal to actor X.
82:AA61  16   8   SEP #$20
82:AA63   8   8   LDA #$00
82:AA65   8   8   ROR A
82:AA66   8   8   ROR A             ; Two byte rotates move that carry into bit six.
82:AA67   8   8   TSB $11           ; Merge the newly chosen facing bit.
82:AA69   8   8   ASL A
82:AA6A   8   8   ASL A             ; The second shift puts the comparison back in carry.
82:AA6B   8   8   REP #$20
82:AA6D  16   8   LDA #$0080
82:AA70  16   8   BCS $82:AA75      ; Equality keeps the positive half-pixel speed.
82:AA72  16   8   LDA #$FF80
82:AA75  16   8   STA $1A           ; Both landing directions replace the airborne VX. This tail does not write VY.
82:AA77  16   8   SEP #$20
82:AA79   8   8   RTS               ; Return directly to the wrapper, bypassing this update's camera check.
```

### 82:AA7A

Airborne continuation without floor contact.

```asm
; Source    M   X   Instruction       Interpretation
82:AA7A   8   8   JSL $848EEA       ; Advance the animation only on this continuation.
82:AA7E   8   8   JSL $82806E       ; Check the wide camera bounds.
82:AA82   8   8   BCC $82:AA88      ; Inside the window the actor survives this test.
82:AA84   8   8   JSL $828398       ; Outside it, clear the record before returning to the wrapper.
82:AA88   8   8   RTS
```

### 82:AA89

Move horizontally, then handle side contact and loss of support.

```asm
; Source    M   X   Instruction       Interpretation
82:AA89   8   8   JSL $82823E       ; Integrate only VX here.
82:AA8D   8   8   JSL $8491BE       ; Refresh contact before branching.
82:AA91   8   8   LDA $2B
82:AA93   8   8   AND #$03
82:AA95   8   8   BEQ $82:AAA9      ; Either wall bit triggers reversal.
82:AA97   8   8   LDA $11
82:AA99   8   8   EOR #$40
82:AA9B   8   8   STA $11           ; Toggle facing bit six.
82:AA9D   8   8   REP #$20
82:AA9F  16   8   LDA $1A
82:AAA1  16   8   EOR #$FFFF
82:AAA4  16   8   INC A
82:AAA5  16   8   STA $1A           ; Invert the signed speed without changing its magnitude.
82:AAA7  16   8   SEP #$20
82:AAA9   8   8   LDA $2B
82:AAAB   8   8   AND #$04
82:AAAD   8   8   BNE $82:AAC1      ; A floor contact skips the falling transition.
82:AAAF   8   8   STZ $1C
82:AAB1   8   8   STZ $1D           ; Both VY bytes are now zero. No airborne vertical move occurs yet.
82:AAB3   8   8   LDA #$04
82:AAB5   8   8   STA $01           ; Select mode $04 for the next dispatch.
82:AAB7   8   8   LDA #$03
82:AAB9   8   8   JSL $848F07       ; Restart selector $03.
82:AABD   8   8   LDA #$FF
82:AABF   8   8   STA $2F           ; Restore the airborne marker.
82:AAC1   8   8   JSL $848EEA       ; Advance even on the ledge transition, unlike the immediate landing return.
82:AAC5   8   8   JSL $82806E       ; Apply the camera window whether the actor stayed grounded or lost support.
82:AAC9   8   8   BCC $82:AACF      ; Carry clear keeps the slot active.
82:AACB   8   8   JSL $828398       ; Carry set clears the slot.
82:AACF   8   8   RTS
```

### 82:806E

Use integer origins and unsigned comparisons for camera removal.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera X from the current actor integer X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; Test (dx+64) modulo 65536 against 384. The passing ordinary range is -64 through +319.
82:807D  16   8   BCS $82:808C      ; Reject out-of-range X immediately, with carry still set.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Compute the analogous vertical difference.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; The passing ordinary Y range is -64 through +287 inclusive.
82:808C  16   8   SEP #$20          ; Narrow A without modifying the comparison carry.
82:808E   8   8   RTL
```

### 82:8398

Shared record removal for both damage and camera paths.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Zero the activity and mode together.
82:839C  16   8   STZ $02           ; Clear the next state word.
82:839E  16   8   STZ $0E           ; Clear display and animation flag bytes as well.
82:83A0  16   8   SEP #$20          ; Restore M8 before returning.
82:83A2   8   8   RTL
```

### 84:9B43

Gate the projectile scan reached from all active Creeper modes.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10          ; Use X16 for absolute projectile addresses.
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Strip HP bit seven before testing the remaining value.
84:9B4B   8  16   BEQ $84:9B79      ; Zero HP exits without a new hit.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; A nonzero actor +$30 also prevents a new hit.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Require nonzero +$0E. Being held alone does not guarantee damage eligibility.
84:9B55   8  16   LDX #$1228        ; Start at the first projectile record.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip unused projectile slots.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Also skip a projectile with nonzero +$30.
84:9B64   8  16   JSL $849C0E       ; Test both descriptors with the projectile address in X.
84:9B68   8  16   BCC $84:9B6D      ; Carry clear advances to the next slot.
84:9B6A   8  16   JMP $9E10         ; The first matching candidate tail-dispatches to damage lookup.
```

### 84:9B6D

Step the projectile array and report an empty result.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance by $40 bytes.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Continue up to eight records, excluding $1428.
84:9B79  16  16   SEP #$30          ; The exhausted loop arrives M16/X16. Early exits from $9B4B..$9B53 arrive M8/X16. SEP restores M8/X8 in either case.
84:9B7B   8   8   LDA #$00          ; Set Z for the branch at $82:A99B.
84:9B7D   8   8   RTL
```

### 84:9E10

Use the actor's damage class and projectile ID to locate the damage byte.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the matched projectile's WRAM address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Save the zero-extended projectile ID.
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY               ; Y is twice the actor's class. Creeper class three gives six.
84:9E25  16  16   LDA $EF37,Y       ; The word at $86:EF3D is $00A0, a displacement from $86:EF37.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the projectile ID as a byte index to that row displacement.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Preserve the projectile ID for later selectors.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004         ; Seed the ordinary hit result with one.
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; For IDs $00..$03, $86:EFD7..EFDA gives 1, 2, 4 and 4 respectively.
84:9E43   8  16   BPL $84:9E53      ; These four values all reach the ordinary damage branch. Negative bytes use a separate dispatch.
```

### 84:9E53

Handle nonnegative damage values before the HP subtraction.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58      ; All four positive Buster entries keep the initial hit result.
84:9E55   8  16   STZ $0004         ; A zero damage entry would clear that result.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; The four reviewed projectile IDs skip the two special cases.
```

### 84:9E69

Distinguish exact depletion from survival.

```asm
; Source    M   X   Instruction       Interpretation
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F          ; Mask HP to seven bits.
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the row byte selected by the projectile.
84:9E71   8  16   BMI $84:9E94      ; Starting at one HP, damage two or four takes this negative-result branch.
84:9E73   8  16   BEQ $84:9E94      ; Damage one takes the equality branch to the same lethal path.
```

### 84:9E94

Prepare the lethal hit result before the common response.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear the actor's HP.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Write $FF as the result to return to the Creeper wrapper.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Select mode $06 on the projectile record in X.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Flag the hit in HP bit seven, so raw HP is $80 and effective HP is zero.
```

### 84:9EC0

Restore the hit result after processing the contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA               ; Save the result byte on the stack before the auxiliary flag.
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Shared contact helper. Its geometry is outside this review.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X
84:9EDC  16  16   SEP #$30          ; Restore both byte widths before popping the two saved bytes.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3      ; The auxiliary flag can skip the overflow update.
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA               ; The last PLA restores $FF on the lethal path, leaving Z clear for the wrapper.
84:9EE4   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X1-Creeper.md`
- `docs/enemies/native/review/X1-MadPecker.md`
- `docs/enemies/native/README.md`
- `docs/enemies/native/x1-direct-ai-ports.md`
- `XSharp.Enemies.X1/Enemies/Functional/Creeper.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CreeperCode.g.cs`
- `XSharp.Tests/X1CreeperReviewTests.cs`
- `XSharp.Tests/CreeperNativeCodeTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel`
- `docs/parity/x1-charge-admission.md`

## Open questions

- Creeper.cs defaults a direct spawn to released state $04 and returns from UpdateController for a held child. The generated methods cover initialization, air and ground. The original wrapper is outside those methods. Separate engine services may still provide equivalent checks, so this alone does not establish a gameplay discrepancy.
- The host gates offscreen clearing on KillOnOffscreen. The native two motion tails use the unsigned camera window directly. Native collision, damage, display and slot scheduling were not compared to live XSharp. No emulator or tests were run.
- The hit trace follows the ordinary projectile IDs $00..$03 through the positive damage entries. Special damage dispatch, exact item outcomes, the meaning of individual high material codes and later interaction with a stale parent link were not resolved. Structure evidence alone does not show whether the child can die before the parent releases it in a specific room.
