# X2 — Opening-stage repeat spawner and linked moving actor

On X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C, the 13 stage streams indexed by $29:D3D1 contain no type 2 ID $03 placements. Stage 00 instead has two ID $05 constructors at $29:D48B and $29:D4F8, native rows 20 and 34. Their code at $01:FB19..FB3C creates ID $03 children with selectors 0, 2 and 4 when starting from an empty group. Each child checks integer player X in [4352, 5632) before spawning or counting down. Failure to obtain the primary actor retries next eligible update. Success starts a 120-update wait even if the secondary request fails or its script discards the new effect. The moving actor can keep running after its controller retires. A positive script value selects a paired offset for the attached effect. Data reads below use the normal $06 data bank. No live route was run.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 ID $03 direct page, 16 bytes | +$01 | 1 | Main state as a byte offset. Values 0, 2 and 4 initialize, run and release. The release is delayed one dispatch after leaving the band. | `01:F6BA`, `01:F6C7`, `01:F6D9`, `01:F79E` |
| Type 2 ID $03 direct page, 16 bytes | +$02 | 1 | Cooldown latch, zero for an immediate attempt or nonzero to decrement +$0E. | `01:F6C9`, `01:F6DC`, `01:F793`, `01:F79B` |
| Type 2 ID $03 direct page, 16 bytes | +$0B | 1 | Constructor selector 0, 2 or 4. Double it to address a four-byte coordinate record and use it directly for the later endpoint word. The inherited event marker coordinates are not used as the spawn coordinates. | `01:F6F8`, `01:F6FA`, `01:F6FD`, `07:F1D3` |
| Type 2 ID $03 direct page, 16 bytes | +$0C | 1 | Sequence cursor, initially one. Advance once per token, reset to zero on a negative token. Delay and pool failure do not advance it. | `01:F6CD`, `01:F748`, `01:F74A`, `01:F754` |
| Type 2 ID $03 direct page, 16 bytes | +$0E | 1 | Unsigned timer set to 120 after every successful primary allocation. The zero-producing decrement only clears the latch. | `01:F78F`, `01:F796`, `01:F79B` |
| Type 2 ID $03 direct page, 16 bytes | +$0F | 1 | Sequence directory index. Initial zero uses cursor one to read $FF. Later indices are the low nibble from the shared generator. | `01:F6CF`, `01:F741`, `01:F75A`, `01:F75C` |
| Low WRAM | $09DD | 2 | Player integer X, in stage pixels. Native comparisons branch on the sign of the 16-bit difference. The ordinary stage range admitted is 4352 through 5631. | `01:F7A4`, `01:F7AA`, `01:F7AF` |
| Low WRAM | $0000 | 2 | Primary slot pointer saved before allocating the secondary. This scratch address is global and is reused by the movement helper. | `01:F71A`, `01:F726`, `01:F760`, `01:F779`, `00:D9D0` |
| Low WRAM | $09D6..09D7 | 2 | Shared generator seed. Multiply the old word by three modulo 65536. The high product byte becomes the new high byte and is added to the old low byte modulo 256 for the low byte. | `08:CB45`, `08:CB4A`, `08:CB50`, `08:CB54`, `08:CB57` |
| Data bank $06 | $F12E + 2 * selector | 4 | Integer X and Y words. The three selectors give (4560, 728), (5216, 792), (5216, 888) in pixels. The code trusts the supplied selector. | `01:F703`, `01:F706`, `01:F709`, `01:F70C` |
| Data bank $06 | $F13A..F149 | 16 | Byte displacements from $F13A. Indices 0..2 select $10, 3..5 select $12, 6..8 select $14, 9..A select $16, B..D select $18, E selects $1A and F selects $1E. These are index multiplicities, with no assumption of uniform random samples. | `01:F744`, `01:F748`, `01:F74D`, `01:F75A` |
| Data bank $06 | $F14A..F159 | 16 | Seven sequences terminate with $FF. The first five emit one token each, respectively 1 through 5. Sequence E emits 1, 2, 5 across three successful effect allocations. Sequence F emits zero, immediately releasing the effect. The next negative token is consumed on a later attempt and reselects in the same update. | `01:F74D`, `01:F750`, `01:F752`, `01:F754`, `01:F75E`, `01:F765` |
| Type 0 actor $08, 48 bytes | +$04..06 | 3 | Horizontal position in 1/256 pixel units. Initial allocation writes only the integer word at +$05. The integrator adds velocity and propagates the carry into +$06. | `01:F706`, `00:D9B2`, `00:D9B6`, `00:D9C3` |
| Type 0 actor $08, 48 bytes | +$07..09 | 3 | Vertical position in 1/256 pixel units. Allocation writes only the integer word at +$08. Downward motion follows from subtracting the negative velocity. | `01:F70C`, `00:D9CA`, `00:D9CC`, `00:D9DF` |
| Type 0 actor $08, 48 bytes | +$0B | 1 | Copy of the controller selector. The actor addresses its endpoint table by byte displacement, without a shift. | `01:F6FA`, `07:F1D3`, `07:F1D5` |
| Type 0 actor $08, 48 bytes | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units per update. Initially +1024, then zero when the endpoint is reached. | `07:F16C`, `07:F1DD`, `07:F1DF`, `00:D9B4` |
| Type 0 actor $08, 48 bytes | +$1C | 2 | Signed vertical velocity in the same units, subtracted from Y. Initially zero, then $FC00 for downward motion. | `07:F16E`, `07:F1F6`, `00:D9CA` |
| Type 0 actor $08, 48 bytes | +$26 | 1 | Delay of twenty updates starting after the horizontal stop. Reaching zero installs the new vertical speed before integration. | `07:F1E3`, `07:F1EA`, `07:F1EC`, `07:F1F6` |
| Type 0 actor $08, 48 bytes | +$27..28 | 2 | Secondary slot address. The zero token clears both bytes. A failed secondary allocation bypasses this field. A nonzero link is followed during movement and release. | `01:F721`, `01:F729`, `01:F765`, `01:F768`, `07:F19E`, `07:F214` |
| Type 0 actor $08, 48 bytes | +$29 | 1 | One-based secondary variant on a positive token. The primary retains this value when the effect clears its own +$0B. | `01:F77C`, `07:F1A2`, `07:F1A7`, `03:EACB` |
| Data bank $06 | $E62D + selector | 2 | Stop X in pixels. Selectors 0, 2 and 4 yield 5264, 5328 and 5392. From the initial origins, uninterrupted four-pixel movement takes 176, 28 and 44 horizontal steps before the following stop check. | `07:F1D3`, `07:F1D5`, `07:F1D8` |
| Data bank $06 | $E633 + 4 * (variant - 1) | 4 | Signed X and Y offsets in pixels. Tokens 1 through 5 select (12, -5), (0, -14), (0, -2), (0, -9) and (0, -7). The code applies both to the post-integration integers. | `07:F1A7`, `07:F1AE`, `07:F1B1`, `07:F1B7`, `07:F1BA` |
| Type 1 effect $10, 32 bytes | +$02 | 1 | Substate byte offset 4 leads to the companion update at $03:EB44 after initialization. | `01:F787`, `03:EB03`, `03:EB05` |
| Type 1 effect $10, 32 bytes | +$0B | 1 | Positive script token supplied by the controller. Initialization reads it once, clears it and multiplies by four for the descriptor lookup. | `01:F77F`, `03:EAC9`, `03:EACB`, `03:EACF` |
| Type 1 effect $10, 32 bytes | +$11 | 1 | Initialized to $20. With mask $0E clear the effect preserves bits 4 through 6 and combines them with a WRAM low nibble. | `01:F73B`, `03:EAE2`, `03:EAE8`, `03:EAF0` |
| Data bank $06 | $E7EF + 4 * token | 4 | Effect descriptor. Byte 0 indexes WRAM, byte 1 goes to +$16, byte 2 is passed to the shared initializer and byte 3 goes to +$12. | `03:EAD0`, `03:EAF2`, `03:EAF7`, `03:EAFC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F88E` | `BA F6 01` | encoded | `01:F6BA` | `80:F88D` | Type 2 ID $03 handler. The long-call operand begins immediately after the veneer opcode. |
| `01:F6BF` | `C5 F6` | `01` | `01:F6C5` | `01:F6BC` | State zero initializes the local script cursor. |
| `01:F6C1` | `D2 F6` | `01` | `01:F6D2` | `01:F6BC` | State 2 checks the band on every eligible update. |
| `01:F6C3` | `9E F7` | `01` | `01:F79E` | `01:F6BC` | State 4 releases the controller. |
| `01:F6D3` | `A2 F7` | `01` | `01:F7A2` | `01:F6D2` | Near call to the player-X predicate. |
| `01:F6E8` | `7D DA 00` | encoded | `00:DA7D` | `01:F6E7` | Search the primary actor pool. |
| `01:F71E` | `97 DA 00` | encoded | `00:DA97` | `01:F71D` | Search the secondary effect pool. |
| `01:F757` | `42 CB 08` | encoded | `08:CB42` | `01:F756` | Reselect the script directory index. |
| `01:F79F` | `5C DB 00` | encoded | `00:DB5C` | `01:F79E` | Release without clearing a camera marker. |
| `00:F5AA` | `F4 F5` | `00` | `00:F5F4` | `00:D005` | Actor ID $08 in the type 0 word table at $00:F59A. |
| `00:F5F5` | `5C F1 07` | encoded | `07:F15C` | `00:F5F4` | Primary controller for the spawned actor. |
| `07:F161` | `67 F1` | `07` | `07:F167` | `07:F15E` | Initialization state 0. |
| `07:F163` | `93 F1` | `07` | `07:F193` | `07:F15E` | Movement state 2. |
| `07:F165` | `12 F2` | `07` | `07:F212` | `07:F15E` | Paired release state 4. |
| `07:F1C7` | `CD F1` | `07` | `07:F1CD` | `07:F195` | Movement offset zero checks the horizontal endpoint. |
| `07:F1C9` | `EA F1` | `07` | `07:F1EA` | `07:F195` | Movement offset 2 decrements the hold timer. |
| `07:F1CB` | `FF F1` | `07` | `07:F1FF` | `07:F195` | Movement offset 4 checks integer Y. |
| `07:F199` | `AF D9 00` | encoded | `00:D9AF` | `07:F198` | Shared signed velocity integrator. |
| `07:F227` | `5C DB 00` | encoded | `00:DB5C` | `07:F226` | Common release after optional effect cleanup. |
| `00:F673` | `2B F7` | `00` | `00:F72B` | `00:D01C` | Type 1 ID $10 entry at displacement $20. |
| `00:F72C` | `C3 EA 03` | encoded | `03:EAC3` | `00:F72B` | Secondary effect controller. |
| `03:EB0C` | `44 EB` | `03` | `03:EB44` | `03:EB05` | The seeded substate is byte offset 4 into the table at $03:EB08. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F88D

Type 2 ID $03 veneer. The dispatcher at $00:D064 sets byte widths before its table call.

```asm
; Source    M   X   Instruction       Interpretation
80:F88D   8   8   JSL $01F6BA       ; Directory word $80:F83E reads $F88D. The $80 mirror and bank zero name the same ROM code. Enter with D at the current 16-byte record.
```

### 80:F891

Return from the veneer to the type 2 loop.

```asm
; Source    M   X   Instruction       Interpretation
80:F891   8   8   RTS               ; The initialization path returns X8. Allocation paths may return X16. RTS is width independent and the dispatcher resets widths before its next slot test.
```

### 01:F6BA

Dispatch on the main state byte.

```asm
; Source    M   X   Instruction       Interpretation
01:F6BA   8   8   LDX $01           ; Read an even byte offset directly, without doubling or a bounds test.
01:F6BC   8   8   JMP ($F6BF,X)     ; Jump through the three program-bank words at $01:F6BF. Each target eventually returns to the veneer.
```

### 01:F6C5

Initialize the slot without allocating actors yet.

```asm
; Source    M   X   Instruction       Interpretation
01:F6C5   8   8   LDA #$02
01:F6C7   8   8   STA $01           ; Select state 2 for the next call.
01:F6C9   8   8   STZ $02           ; Clear the cooldown latch.
01:F6CB   8   8   LDA #$01
01:F6CD   8   8   STA $0C           ; Start the script cursor at one, skipping the first positive entry of sequence zero.
01:F6CF   8   8   STZ $0F           ; Start with directory index zero. This pairs with cursor one to force a random selection on the first successful secondary allocation.
01:F6D1   8   8   RTL
```

### 01:F6D2

Check the player before processing either spawn or wait.

```asm
; Source    M   X   Instruction       Interpretation
01:F6D2   8   8   JSR $F7A2         ; The helper deliberately returns the range result in Z.
01:F6D5   8   8   BNE $01:F6DC      ; Z clear continues inside the band.
01:F6D7   8   8   LDA #$04
01:F6D9   8   8   STA $01           ; Outside it, schedule state 4. The slot is not released until its next dispatch.
01:F6DB   8   8   RTL
```

### 01:F6DC

Select immediate allocation or the wait branch.

```asm
; Source    M   X   Instruction       Interpretation
01:F6DC   8   8   LDX $02
01:F6DE   8   8   BEQ $01:F6E3      ; A zero latch takes the allocation path.
01:F6E0   8   8   BRL $01:F796      ; A nonzero latch jumps to the countdown. The player gate already passed.
```

### 01:F6E3

Attempt a type 0 allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:F6E3   8   8   SEP #$20
01:F6E5   8   8   REP #$10          ; Use 16-bit slot addresses with a byte accumulator.
01:F6E7   8  16   JSL $00DA7D       ; Search for the first zero word in the type 0 pool.
01:F6EB   8  16   BEQ $01:F6EE      ; Success returns Z set and X at the slot. Failure returns immediately without starting a timer or advancing the script.
01:F6ED   8  16   RTL
```

### 01:F6EE

Publish type 0 actor $08 and its integer origin.

```asm
; Source    M   X   Instruction       Interpretation
01:F6EE   8  16   LDA #$01
01:F6F0   8  16   STA $0000,X       ; Set active byte 1.
01:F6F3   8  16   LDA #$08
01:F6F5   8  16   STA $000A,X       ; Assign actor ID $08.
01:F6F8   8  16   LDA $0B
01:F6FA   8  16   STA $000B,X       ; Copy the constructor selector into the actor.
01:F6FD   8  16   ASL A
01:F6FE   8  16   AND #$FE          ; The doubled selector is a byte offset 0, 4 or 8 for the observed constructor.
01:F700   8  16   TAY               ; TAY uses a word index. The allocator returned a zero word in A before changing to M8, so the hidden high byte remains zero.
01:F701   8  16   REP #$20
01:F703  16  16   LDA $F12E,Y       ; Read the integer X word from $06:F12E plus the index.
01:F706  16  16   STA $0005,X       ; Write X at +$05 without touching its fraction.
01:F709  16  16   LDA $F130,Y       ; Read Y two bytes after X.
01:F70C  16  16   STA $0008,X       ; Write Y at +$08, leaving +$07 untouched.
01:F70F  16  16   SEP #$20
01:F711   8  16   STZ $0001,X       ; Clear the three state bytes following the active byte.
01:F714   8  16   STZ $0002,X
01:F717   8  16   STZ $0003,X
01:F71A   8  16   STX $0000         ; Store the primary slot address in absolute WRAM scratch $0000, distinct from direct-page +$00.
```

### 01:F71D

Attempt a type 1 allocation and link it to the primary.

```asm
; Source    M   X   Instruction       Interpretation
01:F71D   8  16   JSL $00DA97       ; Request a 32-byte effect slot.
01:F721   8  16   BNE $01:F78D      ; Failure branches to the normal wait. The primary remains active and this branch bypasses the link write.
01:F723   8  16   REP #$20
01:F725  16  16   TXA               ; Save the secondary address in A while reloading the primary in X.
01:F726  16  16   LDX $0000
01:F729  16  16   STA $0027,X       ; Write the 16-bit secondary slot address at primary +$27.
01:F72C  16  16   TAX               ; Recover the secondary index from A.
01:F72D  16  16   SEP #$20
01:F72F   8  16   LDA #$01
01:F731   8  16   STA $0000,X       ; Activate the secondary record.
01:F734   8  16   LDA #$10
01:F736   8  16   STA $000A,X       ; Choose effect ID $10.
01:F739   8  16   LDA #$20
01:F73B   8  16   STA $0011,X       ; Set its +$11 byte to $20.
```

### 01:F73E

Read a signed script token through the byte directory.

```asm
; Source    M   X   Instruction       Interpretation
01:F73E   8  16   LDA #$00
01:F740   8  16   XBA               ; Exchange a zero into the hidden accumulator byte so subsequent 16-bit TAY instructions are zero-extended.
01:F741   8  16   LDA $0F
01:F743   8  16   TAY
01:F744   8  16   LDA $F13A,Y       ; Read one of sixteen byte displacements relative to $06:F13A.
01:F747   8  16   CLC
01:F748   8  16   ADC $0C           ; Add the current cursor to the displacement in eight bits.
01:F74A   8  16   INC $0C           ; Advance the cursor before interpreting the token.
01:F74C   8  16   TAY
01:F74D   8  16   LDA $F13A,Y       ; Use the sum as a byte offset from the same base.
01:F750   8  16   BEQ $01:F760      ; Zero discards the secondary slot and unlinks it.
01:F752   8  16   BPL $01:F779      ; A positive token identifies a linked effect variant. The observed negative terminator is $FF.
```

### 01:F754

Reselect a sequence on a negative token and try it in the same call.

```asm
; Source    M   X   Instruction       Interpretation
01:F754   8  16   STZ $0C           ; Reset the cursor to the first byte of the next selected sequence.
01:F756   8  16   JSL $08CB42       ; Advance the shared generator. The returned low byte survives the status pull.
01:F75A   8  16   AND #$0F          ; Use just its low nibble.
01:F75C   8  16   STA $0F           ; Remember this directory index for later spawns.
01:F75E   8  16   BRA $01:F73E      ; Retry the table without another allocation. Every directory entry points first to zero or a positive value on this ROM.
```

### 01:F760

Handle the zero token by cancelling only the secondary.

```asm
; Source    M   X   Instruction       Interpretation
01:F760   8  16   LDY $0000         ; Reload the primary slot into Y.
01:F763   8  16   LDA #$00
01:F765   8  16   STA $0027,Y       ; Clear both bytes of the primary link.
01:F768   8  16   STA $0028,Y
01:F76B   8  16   STA $0000,X       ; Clear bytes 0 through 3 of the newly allocated effect.
01:F76E   8  16   STA $0001,X
01:F771   8  16   STA $0002,X
01:F774   8  16   STA $0003,X
01:F777   8  16   BRA $01:F78D      ; The primary actor still exists. Enter the same cooldown as the paired path.
```

### 01:F779

Commit a positive variant.

```asm
; Source    M   X   Instruction       Interpretation
01:F779   8  16   LDY $0000
01:F77C   8  16   STA $0029,Y       ; Save the one-based variant at primary +$29.
01:F77F   8  16   STA $000B,X       ; Pass the same token as effect subtype +$0B.
01:F782   8  16   STZ $0001,X       ; Clear the effect main state.
01:F785   8  16   LDA #$04
01:F787   8  16   STA $0002,X       ; Set its substate to byte offset 4.
01:F78A   8  16   STZ $0003,X       ; Clear its remaining state byte.
```

### 01:F78D

Latch the wait after any successful primary allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:F78D   8  16   LDA #$78
01:F78F   8  16   STA $0E           ; Load 120 into the unsigned byte timer.
01:F791   8  16   LDA #$01
01:F793   8  16   STA $02           ; Set the nonzero cooldown latch. The allocation call itself does not decrement the new timer.
01:F795   8  16   RTL
```

### 01:F796

Spend one eligible update on the cooldown.

```asm
; Source    M   X   Instruction       Interpretation
01:F796   8   8   DEC $0E           ; Decrement the timer only after passing the player position test.
01:F798   8   8   BEQ $01:F79B      ; A zero result clears the latch. Otherwise return immediately.
01:F79A   8   8   RTL
```

### 01:F79B

Drop the wait latch without allocating on the same update.

```asm
; Source    M   X   Instruction       Interpretation
01:F79B   8   8   STZ $02           ; The earliest next attempt is the dispatch after the 120th decrement, 121 eligible calls after the previous primary allocation.
01:F79D   8   8   RTL
```

### 01:F79E

Retire without following a camera placement link.

```asm
; Source    M   X   Instruction       Interpretation
01:F79E   8   8   JML $00DB5C       ; Jump directly to the slot-clear portion of $00:DB4B. The low byte at +$0C is a script cursor here. This path neither clears a placement marker nor walks the spawned actors.
```

### 01:F7A2

Test integer player X and force the return flag for the in-band path.

```asm
; Source    M   X   Instruction       Interpretation
01:F7A2   8   8   REP #$20
01:F7A4  16   8   LDA $09DD         ; Read player X as a word. No Y test is present.
01:F7A7  16   8   CMP #$1100
01:F7AA  16   8   BMI $01:F7B6      ; Use the negative flag after subtracting $1100 by comparison. For stage coordinates below 4352 this takes the exit.
01:F7AC  16   8   CMP #$1600
01:F7AF  16   8   BPL $01:F7B6      ; A nonnegative difference from $1600 exits, including equality at 5632.
01:F7B1  16   8   SEP #$20
01:F7B3   8   8   REP #$02          ; REP with mask $02 clears Z explicitly. The caller continues on BNE.
01:F7B5   8   8   RTS
```

### 01:F7B6

Return the out-of-band result.

```asm
; Source    M   X   Instruction       Interpretation
01:F7B6  16   8   SEP #$22          ; SEP sets Z and restores M8, so the caller schedules retirement.
01:F7B8   8   8   RTS
```

### 00:DA7D

Find the first free 48-byte actor slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30          ; Use words for the occupancy test and the slot address.
00:DA7F  16  16   LDX #$1518        ; Start at $1518.
00:DA82  16  16   LDA $0000,X
00:DA85  16  16   BEQ $00:DAFF      ; A zero first word selects this slot and branches to the common success return.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Advance by $30 bytes.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82      ; Stop before $1818. There are sixteen candidates, ending at $17E8.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Exhaustion returns A = 1 and Z clear in byte mode.
00:DA96   8  16   RTL
```

### 00:DA97

Find the first free 32-byte effect slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30
00:DA99  16  16   LDX #$1818        ; The effect pool begins immediately after the actor pool.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A zero first word branches to the same return as the actor pool.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop before $1D18. There are forty candidates, ending at $1CF8.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure returns Z clear, with M8 and X16.
00:DAB0   8  16   RTL
```

### 00:DAFF

Signal a successful allocation without initializing the slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force M8 and Z set while keeping the 16-bit index. The zero word read remains in the full accumulator.
00:DB01   8  16   RTL
```

### 00:DB5C

Clear a controller or an actor through the common release tail.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear the active byte and state.
00:DB60  16   8   STZ $02           ; Clear both substate bytes.
00:DB62  16   8   STZ $0E           ; Clear the word at +$0E. Fields +$0C and +$27 are not touched here.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 08:CB42

Advance the common generator on a sequence boundary.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8  16   PHP
08:CB43   8  16   REP #$20
08:CB45  16  16   LDA $09D6         ; Load the previous seed as a little-endian word.
08:CB48  16  16   ASL A
08:CB49  16  16   CLC
08:CB4A  16  16   ADC $09D6         ; Add the old word to its doubled value with carry cleared, retaining the low sixteen bits.
08:CB4D  16  16   XBA               ; Exchange bytes to use the high byte of the product.
08:CB4E  16  16   SEP #$20
08:CB50   8  16   STA $09D7         ; Replace the high seed byte with that product byte.
08:CB53   8  16   CLC
08:CB54   8  16   ADC $09D6         ; Add it to the original low seed byte with no carry in.
08:CB57   8  16   STA $09D6         ; Store the low eight bits as both the new low seed byte and the result in A.
08:CB5A   8  16   PLP               ; Restore caller flags and widths. The caller masks A before testing it.
```

### 08:CB5B

Return the random byte to this caller.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B   8  16   RTL               ; This call site entered with X16. The generator did not change the effect index.
```

### 00:D001

Resolve the spawned type 0 actor in its own pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D001   8   8   LDA $0A           ; The regular type 0 routine at $00:CFF1 reaches this dispatch after saving position and forcing M8.
00:D003   8   8   ASL A
00:D004   8   8   TAX
00:D005   8   8   JMP ($F59A,X)     ; Actor $08 selects the word at $00:F5AA in the program bank.
```

### 00:F5F4

Type 0 actor $08 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F5F4   8   8   JSL $07F15C       ; Call the body controller with D at the 48-byte actor slot.
00:F5F8   8   8   RTS
```

### 07:F15C

Dispatch the moving actor independently of its creator.

```asm
; Source    M   X   Instruction       Interpretation
07:F15C   8   8   LDX $01
07:F15E   8   8   JMP ($F161,X)     ; Use offsets 0, 2 and 4 for initialize, update and release.
```

### 07:F167

Initialize horizontal motion without clearing the link fields.

```asm
; Source    M   X   Instruction       Interpretation
07:F167   8   8   REP #$20
07:F169  16   8   LDA #$0400
07:F16C  16   8   STA $1A           ; Store horizontal velocity $0400, or four pixels per update in 8.8 units.
07:F16E  16   8   STZ $1C           ; Vertical velocity starts at zero.
07:F170  16   8   SEP #$20
07:F172   8   8   LDA #$04
07:F174   8   8   STA $12           ; Initialize the actor draw selector.
07:F176   8   8   LDA $7F8216
07:F17A   8   8   STA $18           ; Copy the byte obtained from $7F:8216.
07:F17C   8   8   LDA $7F8316
07:F180   8   8   STA $11           ; Copy the byte obtained from $7F:8316.
07:F182   8   8   LDA #$16
07:F184   8   8   STA $16           ; Set the local descriptor index.
07:F186   8   8   LDA #$00
07:F188   8   8   JSL $08C690       ; Request animation state zero. The helper preserves the caller status.
07:F18C   8   8   LDA #$02
07:F18E   8   8   STA $01           ; Select active state 2.
07:F190   8   8   STZ $02           ; Start movement substate 0 and return without moving on this call.
07:F192   8   8   RTL
```

### 07:F193

Run the movement substate before integration.

```asm
; Source    M   X   Instruction       Interpretation
07:F193   8   8   LDX $02
07:F195   8   8   JSR ($F1C7,X)     ; Dispatch by the even substate. The below-threshold return from $07:F1DA leaves M16, while the other branches leave M8.
```

### 07:F198

Integrate and place a linked effect. Widths at the first call show the M8 return path.

```asm
; Source    M   X   Instruction       Interpretation
07:F198   8   8   JSL $00D9AF       ; The integrator saves status and forces word arithmetic, accepting either M width. It adds the horizontal velocity and subtracts the vertical velocity.
07:F19C   8   8   REP #$30          ; Normalize both widths for the link and position words.
07:F19E  16  16   LDX $27           ; Read the effect slot address without an ID or active-byte check.
07:F1A0  16  16   BEQ $07:F1BD      ; Zero skips both linked position writes.
07:F1A2  16  16   LDA $29
07:F1A4  16  16   AND #$00FF        ; Mask the saved variant to a single byte.
07:F1A7  16  16   DEC A             ; Convert the one-based token to a zero-based index. Two shifts multiply by four.
07:F1A8  16  16   ASL A
07:F1A9  16  16   ASL A
07:F1AA  16  16   TAY
07:F1AB  16  16   LDA $05
07:F1AD  16  16   CLC
07:F1AE  16  16   ADC $E633,Y       ; Add the signed X displacement from the selected word pair.
07:F1B1  16  16   STA $0005,X       ; Write only the linked integer X.
07:F1B4  16  16   LDA $08
07:F1B6  16  16   CLC
07:F1B7  16  16   ADC $E635,Y       ; Add the paired signed Y displacement.
07:F1BA  16  16   STA $0008,X       ; Write only the linked integer Y.
07:F1BD  16  16   SEP #$30          ; Return to byte widths for the presentation calls.
```

### 07:F1BF

Perform the ordinary actor presentation tail.

```asm
; Source    M   X   Instruction       Interpretation
07:F1BF   8   8   JSL $08C673       ; Run the shared animation update.
07:F1C3   8   8   JML $00D859       ; Tail-call the shared camera and presentation test, separate from the ID $03 player-X band.
```

### 07:F1CD

Check the horizontal endpoint before moving.

```asm
; Source    M   X   Instruction       Interpretation
07:F1CD   8   8   REP #$20
07:F1CF  16   8   SEP #$10
07:F1D1  16   8   LDA $05
07:F1D3  16   8   LDX $0B           ; Use the original constructor selector directly as a byte offset.
07:F1D5  16   8   CMP $E62D,X       ; Compare integer actor X with the endpoint word in bank $06.
07:F1D8  16   8   BCS $07:F1DB      ; Carry set means X is at or beyond the endpoint. If below, return with M16 and keep moving.
07:F1DA  16   8   RTS
```

### 07:F1DB

Stop at the horizontal endpoint and arm the delay.

```asm
; Source    M   X   Instruction       Interpretation
07:F1DB  16   8   SEP #$20
07:F1DD   8   8   STZ $1A           ; Clear both horizontal speed bytes before integration on this update.
07:F1DF   8   8   STZ $1B
07:F1E1   8   8   LDA #$14
07:F1E3   8   8   STA $26           ; Set the delay to twenty further active calls.
07:F1E5   8   8   LDA #$02
07:F1E7   8   8   STA $02           ; Select substate 2.
07:F1E9   8   8   RTS
```

### 07:F1EA

Wait before switching to downward movement.

```asm
; Source    M   X   Instruction       Interpretation
07:F1EA   8   8   DEC $26           ; Decrement the byte delay.
07:F1EC   8   8   BEQ $07:F1EF      ; The zero result installs downward speed in this same update.
07:F1EE   8   8   RTS
```

### 07:F1EF

Start falling at four pixels per update.

```asm
; Source    M   X   Instruction       Interpretation
07:F1EF   8   8   REP #$20
07:F1F1  16   8   STZ $1A           ; Keep the horizontal word zero.
07:F1F3  16   8   LDA #$FC00
07:F1F6  16   8   STA $1C           ; The vertical word $FC00 is negative four in 8.8 units. Subtraction in $00:D9CA increases screen Y.
07:F1F8  16   8   SEP #$20
07:F1FA   8   8   LDA #$04
07:F1FC   8   8   STA $02           ; Select substate 4 for the next update.
07:F1FE   8   8   RTS
```

### 07:F1FF

Check the vertical threshold before the next integration.

```asm
; Source    M   X   Instruction       Interpretation
07:F1FF   8   8   SEP #$10
07:F201   8   8   REP #$20
07:F203  16   8   LDA $08
07:F205  16   8   CMP #$0400        ; Compare integer Y with 1024.
07:F208  16   8   SEP #$20
07:F20A   8   8   BCS $07:F20D      ; Carry set selects retirement. Below that threshold the actor continues falling.
07:F20C   8   8   RTS
```

### 07:F20D

Schedule release on the next actor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:F20D   8   8   LDA #$04
07:F20F   8   8   STA $01           ; Set main state 4. The calling update still runs the integrator and linkage this time.
07:F211   8   8   RTS
```

### 07:F212

Clear the paired effect if linked, then release the primary.

```asm
; Source    M   X   Instruction       Interpretation
07:F212   8   8   REP #$10
07:F214   8  16   LDX $27           ; Read the word at +$27.
07:F216   8  16   BEQ $07:F224      ; A null link skips the effect writes.
07:F218   8  16   STZ $0000,X       ; Clear bytes 0 through 3 at the saved address. No effect ID test is made.
07:F21B   8  16   STZ $0001,X
07:F21E   8  16   STZ $0002,X
07:F221   8  16   STZ $0003,X
07:F224   8  16   SEP #$10          ; Restore X8 before releasing the primary.
07:F226   8   8   JML $00DB5C       ; Use the same slot-clear tail as the controller, without clearing +$27 itself.
```

### 00:D9AF

Integrate signed velocities into the two 24-bit positions. Entry M8 is representative.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Save caller widths. The next REP also handles the M16 return from the horizontal substate.
00:D9B0   8   8   REP #$21          ; Clear carry and enable word accumulation.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add the horizontal velocity to the low position word including the fraction.
00:D9B6  16   8   STA $04           ; Save the low word and retain carry.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; For a negative velocity the high adjustment is $FF, otherwise zero.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Include the carry from the low word in the high-byte addition.
00:D9C3   8   8   STA $06           ; Write the horizontal high byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract the vertical velocity from fraction and low integer byte, with carry initially set.
00:D9CC  16   8   STA $07           ; Save the low vertical word.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Reuse global scratch for the vertical sign extension.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Only a negative velocity changes that extension from zero to $FF.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Propagate the low-word borrow when subtracting the extension.
00:D9DF   8   8   STA $09           ; Write the vertical high byte.
00:D9E1   8   8   PLP               ; Restore the status saved at entry.
```

### 00:D9E2

Return after movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The actor immediately sets both widths to sixteen, regardless of the restored accumulator width.
```

### 00:D018

Resolve the type 1 companion in the effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D018   8   8   LDA $0A           ; Read the type 1 ID with byte accumulator and indices.
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; The effect $10 entry uses word displacement $20 in the table at $00:F653.
```

### 00:F72B

Type 1 effect $10 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F72B   8   8   JSL $03EAC3       ; Call the companion controller with D at the effect slot.
00:F72F   8   8   RTS
```

### 03:EAC3

Consume the effect variant on its first update.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; A nonzero main state skips initialization.
03:EAC7   8   8   INC $01           ; Advance the effect main state by one.
03:EAC9   8   8   LDA $0B           ; Read the token copied by $01:F77F.
03:EACB   8   8   STZ $0B           ; Clear that subtype byte locally. The primary still keeps its own copy.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY               ; Index four-byte descriptors with four times the token. Unlike the primary displacement table this index is not decremented.
03:EAD0   8   8   LDA $E7EF,Y       ; The first descriptor byte selects a WRAM entry.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE       ; Store $02 in the shared byte at $7F:82FE.
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18           ; Store the selected byte at +$18.
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2      ; If any mask bit $0E is set, skip the attribute merge. The freshly supplied $20 falls through.
03:EAE6   8   8   AND #$70
03:EAE8   8   8   STA $11           ; Keep bits 4 through 6.
03:EAEA   8   8   LDA $7F8300,X
03:EAEE   8   8   AND #$0F
03:EAF0   8   8   TSB $11           ; Merge the selected low nibble.
03:EAF2   8   8   LDA $E7F2,Y
03:EAF5   8   8   STA $12           ; Store descriptor byte 3 in +$12.
03:EAF7   8   8   LDA $E7F0,Y
03:EAFA   8   8   STA $16           ; Store descriptor byte 1 in +$16.
03:EAFC   8   8   LDA $E7F1,Y
03:EAFF   8   8   JML $08C690       ; Tail-call the shared initializer with descriptor byte 2.
```

### 03:EB03

Use the seeded effect substate after initialization.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02
03:EB05   8   8   JMP ($EB08,X)     ; The fixed offset 4 from the controller selects the third entry.
```

### 03:EB44

Companion update for substate 4.

```asm
; Source    M   X   Instruction       Interpretation
03:EB44   8   8   JSL $08C673       ; Advance the common animation state.
03:EB48   8   8   JML $00D859       ; Tail-call the shared presentation routine. No position integration occurs in this substate.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x2-event-review.md`
- `docs/levels/x2-open-event-audit.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `tools/parity/test_x2_open_event_audit.py`

## Open questions

- The regular calls at $00:CEE1, $00:CF39 and $00:CF46 place type 0 and type 1 before type 2. Actual admission, restricted passes, slot occupants, random state and exact screen frames were not measured. Counting existing ID $03 children can omit a selector or repeat it if the remaining subset has gaps.
- On secondary pool exhaustion the initialization path does not write the primary link at +$27. The common retire path also leaves that word intact. Its actual value on reuse and any stale-link consequence need a live slot history.
- The type 2 switch in ROMExporter/MegaEDX/MMXCoreLoader.cs has a $05 case guarded by Type == 0 and a $03 case for Type == 2, Level == 2. Neither handles the X2 opening-stage constructor. The existing static audit checks the timer immediate, without proving the group behavior or its display. The actor and effect are identified by their native IDs only.
