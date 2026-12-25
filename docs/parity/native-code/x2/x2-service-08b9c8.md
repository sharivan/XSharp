# X2 — Jump admission, walking impulses and first displacement

X2 USA, SHA-1 637079014421563283cded6aeaa0604597b2e33c. Jump preparation at $08:B9C8 forces M8/X8 and writes state $06/00 plus +$2F=$08. State $04 alone takes the absolute incoming VX as its air speed, with two special upward impulses selected by exact word matches. Other states use the +$55 latch for the default or dash air speed. Only the sustained walking caller among the illustrated ground routes invokes the jump dispatcher immediately. With no intervening cancellation, that first step subtracts $40 from VY before displacement. A ceiling contact, a released Jump and a negative VY take different routes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$02 | 1 | Primary state byte. $04 selects the walking branch, $06 is jump, $08 is fall and $48 is the material-triggered delay. | `08:962F`, `08:B9CE`, `08:C664`, `08:BE74` |
| Player direct page | +$03 | 1 | Substate byte. Jump dispatch uses offsets 0, 2 and 4. State $48 instead uses zero versus initialized. | `08:C666`, `08:9827`, `08:9834`, `08:989F`, `08:A7A0`, `08:A7A4` |
| Player direct page | +$04 | 3 | Horizontal position, low fractional byte first, in subpixels of 1/256 pixel. The signed secondary adjustment can carry into the high byte. | `08:C2DF`, `08:C2E1`, `08:C2E5`, `08:C2EA` |
| Player direct page | +$1A | 2 | Signed horizontal velocity in subpixels per update. Its pre-jump absolute value is the air speed only for the state-$04 admission. | `08:B9EA`, `08:BE8C`, `08:985F`, `08:9861` |
| Player direct page | +$1C | 2 | Signed vertical velocity in subpixels per update, positive upward. Normal initialization uses $0553, special walking cases $0621 and $05C9. | `08:BA0B`, `08:BE91`, `08:9868` |
| Player direct page | +$1E | 1 | Downward acceleration, 64 subpixels per update squared on all reviewed preparation paths. | `08:BA11`, `08:BE98` |
| Player direct page | +$1F | 1 | Horizontal subtraction magnitude, cleared during the jump body. | `08:9863` |
| Player direct page | +$20 | 2 | Current shape offset read with X16. The probes read DBR-relative offsets +5 through +8. Accepted ground dash and Speed Burner jumps restore $A153 after probing. | `08:D5B7`, `08:D5D3`, `08:D5E7`, `08:C3C4` |
| Player direct page | +$29 | 1 | Horizontal probe offset. Signed byte interpreted relative to player position. The Up check tries zero, +8, then -8. | `08:D5C8`, `08:D5DC`, `08:D5F0`, `08:C41A`, `08:C425`, `08:C430`, `08:B6C7` |
| Player direct page | +$2A | 1 | Vertical probe offset. Upward clearance uses descriptor byte 6 minus byte 8 minus two. The delayed jump condition tries $10 then zero. | `08:D5C3`, `08:C418`, `08:B6CB`, `08:B6D9` |
| Player direct page | +$2F | 1 | Common byte loaded with $08 for jump and fall requests. Decrement and wider use are beyond this helper. | `08:B9CC`, `08:BA2E` |
| Player direct page | +$37 | 1 | Held inputs. Jump is bit $80 and Up is bit $08. The second test reuses A after testing Jump. | `08:9872`, `08:9874`, `08:987E` |
| Player direct page | +$3B | 1 | Fresh edge mask. Jump is $80 and Shot is $40. The delayed state $48 does not retest the edge at expiry. | `08:96EC`, `08:9775`, `08:97DB`, `08:9CBD`, `08:99B3`, `08:9DBB`, `08:ACAB`, `08:984B`, `08:98E8` |
| Player direct page | +$3C | 1 | A nonzero byte selects immediate preparation after the fall path finds no wall. The source of this byte is not resolved here. | `08:9929` |
| Player direct page | +$4E | 1 | Shared state counter. The delayed entry seeds two and decrements immediately. The Up transition sets $2A. | `08:A7A8`, `08:A7B2`, `08:9889` |
| Player direct page | +$55 | 1 | A nonzero byte selects dash air speed for a nonwalking jump. This helper never reads the Dash button directly. | `08:B9D4` |
| Player direct page | +$5C | 2 | Unsigned horizontal air-speed magnitude, $0178 for ordinary nonwalking launch or $0375 with the latch. Walking takes the magnitude of stored VX before motion. | `08:B9F2`, `08:BA1E`, `08:C66E` |
| Player direct page | +$5E | 1 | Merged contact bits. Bit $08 is the ceiling branch that requests fall without immediately running its dispatcher. | `08:943A`, `08:9856` |
| Player direct page | +$69 | 1 | Facing bit $40 read as bit 14 of the word starting at +$68 when signing the default horizontal speed. | `08:BE84` |
| Player direct page | +$6F | 1 | Animation selector offset added at jump and delayed launch entry. | `08:9842`, `08:A7AD` |
| Player direct page | +$79 | 2 | Separate signed X displacement after velocity integration. The additive step does not modify stored VX. | `08:C2D8`, `08:C2DF` |
| Player direct page | +$7E | 1 | Bit $10 suppresses the center and side terrain queries in the Up branch, forcing a zero result. | `08:C327` |
| Player direct page | +$84 | 1 | Countdown for jump offset $04. Expiry writes offset $02 without dispatching the movement code on that call. | `08:9899` |
| Player direct page | +$86 | 1 | Last horizontal offset sampled by the Up helper. Z from the result comparison is preserved around this write. | `08:C43A` |
| Player direct page | +$A7 | 2 | Both bytes cleared when changing to state $24. Their subsequent interpretation is outside this review. | `08:BAC2`, `08:BAC4` |
| Absolute, current data bank | $1FD0 | 1 | Equipment byte. Bit $01 permits a clearance result of exactly $3C when it is the first blocking result. | `08:D601`, `08:D604` |
| ROM $06:AE5D | +$12 | 6 | Jump record at $06:AE6F assuming DBR=$06. A six-byte row consists here of VX $0000, VY $0553, gravity $40 and an unread trailing zero. The index is three times the even state offset. No total table length is inferred. | `08:BE7B`, `08:BE81`, `08:BE8E`, `08:BE95` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:963A` | `27 98` | `08` | `08:9827` | `08:9631` | State $06 reaches the jump dispatcher. |
| `08:982C` | `32 98` | `08` | `08:9832` | `08:9829` | Offset $00 initializes the newly requested jump. |
| `08:982E` | `47 98` | `08` | `08:9847` | `08:9829` | Offset $02 skips setup and resumes the jump body. |
| `08:9830` | `99 98` | `08` | `08:9899` | `08:9829` | Offset $04 runs a countdown. Entry to this offset was not established. |
| `08:967C` | `A0 A7` | `08` | `08:A7A0` | `08:9631` | State $48 counts two handler executions before jumping. |
| `08:96F3` | `B5 D5 08` | encoded | `08:D5B5` | `08:96F2` | Idle headroom gate. |
| `08:96F9` | `C8 B9` | `08` | `08:B9C8` | `08:96F8` | Idle tail call. |
| `08:9782` | `C8 B9` | `08` | `08:B9C8` | `08:9781` | Startup tail call. |
| `08:97E8` | `C8 B9` | `08` | `08:B9C8` | `08:97E7` | Sustained walking requests preparation by JSR. |
| `08:97EB` | `27 98` | `08` | `08:9827` | `08:97EA` | Immediate takeoff on the same update. |
| `08:99BA` | `C8 B9` | `08` | `08:B9C8` | `08:99B9` | Landing edge. |
| `08:9CCD` | `C8 B9` | `08` | `08:B9C8` | `08:9CCC` | Ground dash edge. |
| `08:9DC2` | `C8 B9` | `08` | `08:B9C8` | `08:9DC1` | Ground recovery edge. |
| `08:ACBD` | `C8 B9` | `08` | `08:B9C8` | `08:ACBC` | Speed Burner edge. |
| `08:B9DB` | `64 C6` | `08` | `08:C664` | `08:B9DA` | Nonwalking jump state request. |
| `08:B9DE` | `74 BE` | `08` | `08:BE74` | `08:B9DD` | Ordinary record lookup. |
| `08:B9E1` | `69 C6` | `08` | `08:C669` | `08:B9E0` | Default horizontal air speed. |
| `08:B9E6` | `64 C6` | `08` | `08:C664` | `08:B9E5` | Walking jump state request. |
| `08:BA01` | `74 BE` | `08` | `08:BE74` | `08:BA00` | Nonspecial walking impulse. |
| `08:BA17` | `64 C6` | `08` | `08:C664` | `08:BA16` | Dash jump state request. |
| `08:BA23` | `74 BE` | `08` | `08:BE74` | `08:BA22` | Default impulse after setting dash air speed. |
| `08:D5CB` | `60 CB` | `08` | `08:CB60` | `08:D5CA` | First upward clearance query. |
| `08:D5DF` | `60 CB` | `08` | `08:CB60` | `08:D5DE` | Second upward clearance query. |
| `08:D5F3` | `60 CB` | `08` | `08:CB60` | `08:D5F2` | Third upward clearance query. |
| `08:9837` | `B3 BE` | `08` | `08:BEB3` | `08:9836` | Initial horizontal selection. |
| `08:985D` | `25 BA` | `08` | `08:BA25` | `08:985C` | Ceiling exit to the fall writer. |
| `08:9866` | `B3 BE` | `08` | `08:BEB3` | `08:9865` | Horizontal selection after clearing VX. |
| `08:986D` | `25 BA` | `08` | `08:BA25` | `08:986C` | Set fall state on negative VY. |
| `08:9870` | `A2 98` | `08` | `08:98A2` | `08:986F` | Immediate fall dispatch from negative VY. |
| `08:9879` | `25 BA` | `08` | `08:BA25` | `08:9878` | Set fall state on button release. |
| `08:987C` | `A2 98` | `08` | `08:98A2` | `08:987B` | Immediate fall dispatch from release. |
| `08:9883` | `18 C4` | `08` | `08:C418` | `08:9882` | Probe for a held Up transition. |
| `08:988C` | `C0 BA` | `08` | `08:BAC0` | `08:988B` | Request state $24. |
| `08:988F` | `1A C6` | `08` | `08:C61A` | `08:988E` | Apply gravity and move. |
| `08:9892` | `D3 C2` | `08` | `08:C2D3` | `08:9891` | Add the independent horizontal displacement. |
| `08:C61B` | `19 D9 00` | encoded | `00:D919` | `08:C61A` | Shared acceleration and position integrator. |
| `08:C32E` | `5C CB 08` | encoded | `08:CB5C` | `08:C32D` | Terrain query wrapper. |
| `08:992E` | `C8 B9` | `08` | `08:B9C8` | `08:992D` | Fall fallback when +$3C is set. |
| `08:9931` | `C7 B6` | `08` | `08:B6C7` | `08:9930` | Test the two offsets for material $0E. |
| `08:9936` | `E0 BA` | `08` | `08:BAE0` | `08:9935` | Schedule a state-$48 takeoff. |
| `08:A7B7` | `C8 B9` | `08` | `08:B9C8` | `08:A7B6` | Delayed jump request after the countdown. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Reset bank convention. SEP sets both registers to byte width before the push.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Use a single byte for the bank transfer.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA               ; Push $06.
00:803B   8   8   PLB               ; Load DBR=$06. Indexed data reads below assume the normal gameplay bank is preserved.
```

### 08:9428

Player entry establishes the direct page and widths for the state handlers.

```asm
; Source    M   X   Instruction       Interpretation
08:9428   8   8   PHP               ; Save caller status before the width selection.
08:9429   8   8   PHD
08:942A   8   8   SEP #$30          ; Force M8/X8.
08:942C   8   8   PEA $09D8
08:942F   8   8   PLD               ; Set D=$09D8 from the preceding literal.
08:9430   8   8   JSL $08D71C       ; Read the surface class for player control.
08:9434   8   8   STA $65           ; Retain that byte at +$65.
08:9436   8   8   LDA $2B
08:9438   8   8   ORA $2C
08:943A   8   8   STA $5E           ; Combine +$2B and +$2C into the contact byte used for ceiling checks.
```

### 08:962F

Dispatch the active player state.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Read an even byte offset, with no local range check.
08:9631   8   8   JMP ($9634,X)     ; Index little-endian words using the current program bank $08.
```

### 08:96EC

Idle caller, after the support check.

```asm
; Source    M   X   Instruction       Interpretation
08:96EC   8   8   LDA $3B
08:96EE   8   8   BIT #$80
08:96F0   8   8   BEQ $08:96FB      ; No fresh Jump continues to movement input.
08:96F2   8   8   JSL $08D5B5       ; Probe the available headroom. This service restores X8.
08:96F6   8   8   BCS $08:96FB      ; Carry set rejects the request.
08:96F8   8   8   JMP $B9C8         ; Tail-call preparation without dispatching jump motion here.
```

### 08:9775

Walk startup caller, before its side and support checks.

```asm
; Source    M   X   Instruction       Interpretation
08:9775   8   8   LDA $3B
08:9777   8   8   BIT #$80
08:9779   8   8   BEQ $08:9784      ; Continue startup when the Jump edge is absent.
08:977B   8   8   JSL $08D5B5       ; Check headroom first.
08:977F   8   8   BCS $08:9784      ; Carry set resumes startup.
08:9781   8   8   JMP $B9C8         ; Transfer to preparation only, as for idle.
```

### 08:97DB

Sustained walking takes off on the input update.

```asm
; Source    M   X   Instruction       Interpretation
08:97DB   8   8   LDA $3B
08:97DD   8   8   BIT #$80
08:97DF   8   8   BEQ $08:97ED      ; No fresh Jump continues to the normal contact checks.
08:97E1   8   8   JSL $08D5B5       ; Check headroom.
08:97E5   8   8   BCS $08:97ED      ; Carry set skips both preparation and immediate launch.
08:97E7   8   8   JSR $B9C8         ; JSR returns from the selected preparation path with +$03 cleared.
08:97EA   8   8   JMP $9827         ; Dispatch the new $06 state in the same player update.
```

### 08:9CBD

Ground dash caller.

```asm
; Source    M   X   Instruction       Interpretation
08:9CBD   8   8   LDA $3B
08:9CBF   8   8   BIT #$80
08:9CC1   8   8   BEQ $08:9CCF      ; No Jump edge continues to support handling.
08:9CC3   8   8   JSL $08D5B5       ; Use the active dash descriptor for the clearance check.
08:9CC7   8   8   BCS $08:9CCF      ; Reject on carry set.
08:9CC9   8   8   JSR $C3BF         ; Restore the normal shape only after clearance succeeds.
08:9CCC   8   8   JMP $B9C8         ; Prepare the jump before the later support check.
```

### 08:99B3

Landing caller with time left on its counter.

```asm
; Source    M   X   Instruction       Interpretation
08:99B3   8   8   LDA $3B
08:99B5   8   8   BIT #$80
08:99B7   8   8   BEQ $08:99BC      ; No Jump leaves the direction check available.
08:99B9   8   8   JMP $B9C8         ; This edge goes straight to preparation without a local clearance call.
```

### 08:9DBB

Ground recovery caller with time left.

```asm
; Source    M   X   Instruction       Interpretation
08:9DBB   8   8   LDA $3B
08:9DBD   8   8   BIT #$80
08:9DBF   8   8   BEQ $08:9DC4      ; No fresh Jump continues to steering.
08:9DC1   8   8   JMP $B9C8         ; Transfer directly to preparation. No local headroom call occurs between this edge and $B9C8.
```

### 08:ACAB

Ground Speed Burner caller.

```asm
; Source    M   X   Instruction       Interpretation
08:ACAB   8   8   LDA $3B
08:ACAD   8   8   BIT #$80
08:ACAF   8   8   BEQ $08:ACBF      ; Without fresh Jump, check support.
08:ACB1   8   8   JSL $08D5B5       ; Check the current clearance before restoring the shape.
08:ACB5   8   8   BCS $08:ACBF      ; Carry set resumes the normal support test.
08:ACB7   8   8   JSR $C3BF         ; Restore the normal descriptor.
08:ACBA   8   8   STZ $30           ; Reset +$30 on this path.
08:ACBC   8   8   JMP $B9C8         ; Tail-call preparation before horizontal motion.
```

### 08:C3BF

Restore the ordinary shape after an accepted dash jump.

```asm
; Source    M   X   Instruction       Interpretation
08:C3BF   8   8   REP #$20          ; Widen A for the descriptor word.
08:C3C1  16   8   LDA #$A153
08:C3C4  16   8   STA $20           ; Select offset $A153.
08:C3C6  16   8   SEP #$20          ; Restore A8 before return.
08:C3C8   8   8   RTS
```

### 08:B9C8

Prepare nonwalking jump requests and separate the state-$04 case.

```asm
; Source    M   X   Instruction       Interpretation
08:B9C8   8   8   SEP #$30          ; Force M8/X8 before reading the state or selecting any initializer.
08:B9CA   8   8   LDA #$08
08:B9CC   8   8   STA $2F           ; All callers start by storing $08 at +$2F.
08:B9CE   8   8   LDA $02
08:B9D0   8   8   CMP #$04
08:B9D2   8   8   BEQ $08:B9E3      ; Only state $04 skips the +$55 test.
08:B9D4   8   8   LDA $55
08:B9D6   8   8   BNE $08:BA14      ; Any nonzero +$55 selects the dash air speed.
08:B9D8   8   8   LDA #$06
08:B9DA   8   8   JSR $C664         ; Install $06 and reset +$03.
08:B9DD   8   8   JSR $BE74         ; Read the default jump record for the newly installed state.
08:B9E0   8   8   JMP $C669         ; After initializing velocity, restore ordinary air speed $0178 and return to the caller.
```

### 08:B9E3

Sustained walk uses the current horizontal velocity word.

```asm
; Source    M   X   Instruction       Interpretation
08:B9E3   8   8   LDA #$06
08:B9E5   8   8   JSR $C664         ; Install $06/00 before touching velocity.
08:B9E8   8   8   REP #$20          ; Widen A to 16 bits, leaving the indexes at eight bits.
08:B9EA  16   8   LDA $1A
08:B9EC  16   8   BPL $08:B9F2      ; Keep a nonnegative VX unchanged.
08:B9EE  16   8   EOR #$FFFF        ; Complement then increment a negative VX, taking its magnitude modulo 65536.
08:B9F1  16   8   INC A
08:B9F2  16   8   STA $5C           ; Save the resulting word in +$5C even when no special impulse matches.
08:B9F4  16   8   CMP #$01C8
08:B9F7  16   8   BEQ $08:BA03      ; Magnitude $01C8 (456) branches with A still 16-bit.
08:B9F9  16   8   CMP #$0198
08:B9FC  16   8   BEQ $08:BA08      ; Magnitude $0198 (408) also branches with A still 16-bit.
08:B9FE  16   8   SEP #$20          ; This width reset is reached only on the fallback path.
08:BA00   8   8   JMP $BE74         ; Reload the ordinary jump velocity record. The stored +$5C magnitude survives.
```

### 08:BA03

Faster slope-speed case, M16 inherited from the taken branch at $B9F7.

```asm
; Source    M   X   Instruction       Interpretation
08:BA03  16   8   LDA #$0621        ; Load $0621, decimal 1569, as the positive native upward impulse.
08:BA06  16   8   BRA $08:BA0B      ; Skip the second literal and share the 16-bit VY store.
```

### 08:BA08

Other slope-speed case, M16 inherited from the taken branch at $B9FC.

```asm
; Source    M   X   Instruction       Interpretation
08:BA08  16   8   LDA #$05C9        ; Load $05C9, decimal 1481, as the positive native upward impulse.
```

### 08:BA0B

Special walking impulse writer. Both incoming branches retain A16.

```asm
; Source    M   X   Instruction       Interpretation
08:BA0B  16   8   STA $1C           ; Write the two-byte upward velocity directly, bypassing the default record and preserving VX here.
08:BA0D  16   8   SEP #$20          ; Return to M8 before setting the acceleration byte.
08:BA0F   8   8   LDA #$40
08:BA11   8   8   STA $1E           ; Use gravity $40, decimal 64 subpixels per update squared.
08:BA13   8   8   RTS
```

### 08:BA14

Nonwalking request with the dash latch set.

```asm
; Source    M   X   Instruction       Interpretation
08:BA14   8   8   LDA #$06
08:BA16   8   8   JSR $C664         ; Request state $06/00.
08:BA19   8   8   REP #$20          ; Widen only A.
08:BA1B  16   8   LDA #$0375
08:BA1E  16   8   STA $5C           ; Store $0375 as unsigned air speed, 885 subpixels per update.
08:BA20  16   8   SEP #$20          ; Return to byte mode for the record lookup.
08:BA22   8   8   JMP $BE74         ; Initialize the same VX, VY and gravity as a normal nonwalking jump. The distinct +$5C value survives.
```

### 08:C664

Byte state writer shared by all three paths.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Store $06 for takeoff.
08:C666   8   8   STZ $03           ; Reset the jump substate before the next dispatcher call.
08:C668   8   8   RTS
```

### 08:C669

Ordinary nonwalking air speed.

```asm
; Source    M   X   Instruction       Interpretation
08:C669   8   8   REP #$20          ; Use A16 for the magnitude.
08:C66B  16   8   LDA #$0178
08:C66E  16   8   STA $5C           ; Write $0178, decimal 376.
08:C670  16   8   SEP #$20          ; Restore A8.
08:C672   8   8   RTS
```

### 08:BE74

Motion-record reader as entered from $B9C8. A8 and X8 on this path. The even state byte is multiplied by three for a six-byte stride.

```asm
; Source    M   X   Instruction       Interpretation
08:BE74   8   8   LDA $02
08:BE76   8   8   STA $0000         ; Save $06 in absolute scratch.
08:BE79   8   8   ASL A
08:BE7A   8   8   CLC
08:BE7B   8   8   ADC $0000         ; Twice the state plus the original gives $12. There is no local bounds check.
08:BE7E   8   8   TAX               ; The byte index is $12 for the jump record.
08:BE7F   8   8   REP #$20          ; Use A16 for both speed loads.
08:BE81  16   8   LDA $AE5D,X       ; With DBR=$06, the horizontal speed at $06:AE6F is zero.
08:BE84  16   8   BIT $68
08:BE86  16   8   BVS $08:BE8C      ; Facing bit +$69/$40 selects the unnegated word. Negating zero has no effect.
08:BE88  16   8   EOR #$FFFF
08:BE8B  16   8   INC A
08:BE8C  16   8   STA $1A           ; Initialize VX to zero for a default jump.
08:BE8E  16   8   LDA $AE5F,X       ; Read the upward speed $0553 at $06:AE71.
08:BE91  16   8   STA $1C           ; Store positive 1363 in native VY.
08:BE93  16   8   SEP #$20          ; Select one-byte acceleration.
08:BE95   8   8   LDA $AE61,X       ; Read gravity $40 at $06:AE73.
08:BE98   8   8   STA $1E           ; Write gravity. The sixth byte of the record is not read.
08:BE9A   8   8   RTS
```

### 08:D5B5

Shared upward clearance check. M8 with X widened locally to read a shape offset and restored before the result.

```asm
; Source    M   X   Instruction       Interpretation
08:D5B5   8   8   REP #$10          ; Widen the index registers only.
08:D5B7   8  16   LDX $20           ; Read the active shape address from the player.
08:D5B9   8  16   LDA $0006,X
08:D5BC   8  16   SEC
08:D5BD   8  16   SBC $0008,X
08:D5C0   8  16   SEC
08:D5C1   8  16   SBC #$02
08:D5C3   8  16   STA $2A           ; Set Y probe offset to shape[6] - shape[8] - 2 in byte arithmetic.
08:D5C5   8  16   LDA $0005,X
08:D5C8   8  16   STA $29           ; The first X sample uses shape[5].
08:D5CA   8  16   JSR $CB60         ; Read a material for the center probe.
08:D5CD   8  16   AND #$3F          ; Discard the two high bits.
08:D5CF   8  16   CMP #$33
08:D5D1   8  16   BCS $08:D5F9      ; A result of $33 or greater skips the remaining samples and enters classification.
08:D5D3   8  16   LDX $20           ; Reload the descriptor offset.
08:D5D5   8  16   LDA $0005,X
08:D5D8   8  16   CLC
08:D5D9   8  16   ADC $0007,X
08:D5DC   8  16   STA $29           ; The second sample uses shape[5] + shape[7].
08:D5DE   8  16   JSR $CB60         ; Query the positive-offset sample.
08:D5E1   8  16   AND #$3F
08:D5E3   8  16   CMP #$33
08:D5E5   8  16   BCS $08:D5F9      ; Stop early at the same threshold.
08:D5E7   8  16   LDX $20           ; Reload the descriptor offset for the last sample.
08:D5E9   8  16   LDA $0005,X
08:D5EC   8  16   SEC
08:D5ED   8  16   SBC $0007,X
08:D5F0   8  16   STA $29           ; The final sample uses shape[5] - shape[7].
08:D5F2   8  16   JSR $CB60         ; Query the negative-offset sample.
08:D5F5   8  16   AND #$3F
08:D5F7   8  16   CMP #$33          ; Preserve the comparison carry for the common result.
08:D5F9   8  16   SEP #$10          ; Restore X8 while leaving carry intact.
08:D5FB   8   8   BCC $08:D60B      ; If all three masked results are below $33, return clear carry.
08:D5FD   8   8   CMP #$3C
08:D5FF   8   8   BNE $08:D60A      ; Of the blocking values only $3C is eligible for an exception.
08:D601   8   8   LDA $1FD0         ; Read the equipment mask.
08:D604   8   8   BIT #$01
08:D606   8   8   BEQ $08:D60A      ; Without bit $01 the exception is unavailable.
08:D608   8   8   CLC               ; Accept the first blocking sample when it is $3C with the bit set. No later probe runs.
08:D609   8   8   RTL
```

### 08:D60A

Clearance result.

```asm
; Source    M   X   Instruction       Interpretation
08:D60A   8   8   SEC               ; Reject by setting carry.
08:D60B   8   8   RTL               ; An all-clear set of probes branches directly to this return with carry clear.
```

### 08:9827

The jump dispatcher has three adjacent bank-$08 words before its first handler.

```asm
; Source    M   X   Instruction       Interpretation
08:9827   8   8   LDX $03           ; Read the byte substate as the table displacement.
08:9829   8   8   JMP ($982C,X)     ; The observed entries are at offsets $00, $02 and $04. No local bounds check.
```

### 08:9832

Jump entry at substate zero.

```asm
; Source    M   X   Instruction       Interpretation
08:9832   8   8   LDA #$02
08:9834   8   8   STA $03           ; Store $02 so subsequent updates skip setup.
08:9836   8   8   JSR $BEB3         ; Read horizontal input and apply the signed +$5C magnitude when a direction is present.
08:9839   8   8   LDA #$08
08:983B   8   8   JSL $008549       ; Issue the common system request once on entry.
08:983F   8   8   LDA #$01
08:9841   8   8   CLC
08:9842   8   8   ADC $6F           ; Add +$6F to animation base $01.
08:9844   8   8   JSR $C65A         ; Select the entry animation before falling through into the body.
```

### 08:9847

Common action and ceiling checks.

```asm
; Source    M   X   Instruction       Interpretation
08:9847   8   8   LDA $59
08:9849   8   8   BNE $08:9851      ; A pending action bypasses the edge check.
08:984B   8   8   LDA $3B
08:984D   8   8   BIT #$40
08:984F   8   8   BEQ $08:9856      ; Skip action handling unless fresh Shot or a pending request is present.
08:9851   8   8   LDA #$01
08:9853   8   8   JSR $B6E7         ; Process the shot with selector $01.
08:9856   8   8   LDA $5E
08:9858   8   8   BIT #$08          ; The merged contact byte supplies the ceiling mask $08.
08:985A   8   8   BEQ $08:985F      ; No ceiling proceeds to horizontal input.
08:985C   8   8   JMP $BA25         ; Ceiling contact tail-calls the fall writer. It does not run the fall body here.
```

### 08:985F

Recompute VX and check the incoming vertical sign before gravity.

```asm
; Source    M   X   Instruction       Interpretation
08:985F   8   8   STZ $1A           ; Clear the low byte of VX.
08:9861   8   8   STZ $1B           ; Clear the high byte of VX.
08:9863   8   8   STZ $1F           ; Zero the horizontal subtraction magnitude.
08:9865   8   8   JSR $BEB3         ; Reapply the held direction, leaving zero VX when neither is held.
08:9868   8   8   LDA $1D
08:986A   8   8   BPL $08:9872      ; A nonnegative VY, including zero, still reaches the held Jump test.
08:986C   8   8   JSR $BA25         ; If VY is already negative, install state $08.
08:986F   8   8   JMP $98A2         ; Immediately enter the fall dispatcher on this path.
```

### 08:9872

Held Jump versus early release.

```asm
; Source    M   X   Instruction       Interpretation
08:9872   8   8   LDA $37
08:9874   8   8   BIT #$80
08:9876   8   8   BNE $08:987E      ; Continue ascending when Jump is held.
08:9878   8   8   JSR $BA25         ; Release requests $08 before the normal ascent integration.
08:987B   8   8   JMP $98A2         ; Dispatch falling now, unlike the ceiling-contact exit.
```

### 08:987E

Held Up offers a transition before displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:987E   8   8   BIT #$08
08:9880   8   8   BEQ $08:988E      ; Without Up, continue with ordinary jump integration.
08:9882   8   8   JSR $C418         ; Look for result $12 at three horizontal offsets.
08:9885   8   8   BNE $08:988E      ; A nonmatching result continues with jump movement.
08:9887   8   8   LDA #$2A
08:9889   8   8   STA $4E           ; Set +$4E to $2A on success.
08:988B   8   8   JMP $BAC0         ; Request state $24 before motion.
```

### 08:988E

Normal ascent movement.

```asm
; Source    M   X   Instruction       Interpretation
08:988E   8   8   JSR $C61A         ; Integrate acceleration first. Ordinary takeoff changes $0553 to $0513 before position is updated.
08:9891   8   8   JSR $C2D3         ; Then add the independent signed +$79 contribution to X.
08:9894   8   8   LDA #$4A
08:9896   8   8   JMP $B930         ; Tail call the common animation service with selector $4A.
```

### 08:9899

Jump entry at offset $04.

```asm
; Source    M   X   Instruction       Interpretation
08:9899   8   8   DEC $84           ; Decrement the byte counter using wraparound arithmetic.
08:989B   8   8   BNE $08:98A1      ; Return without movement while the new byte is nonzero.
08:989D   8   8   LDA #$02
08:989F   8   8   STA $03           ; Select substate $02 for a later update.
08:98A1   8   8   RTS
```

### 08:BA25

Common fall request. Its caller controls whether falling executes now.

```asm
; Source    M   X   Instruction       Interpretation
08:BA25   8   8   SEP #$30
08:BA27   8   8   LDA #$08
08:BA29   8   8   JSR $C664         ; Install $08 with substate zero.
08:BA2C   8   8   LDA #$08
08:BA2E   8   8   STA $2F           ; Write $08 to +$2F and return.
08:BA30   8   8   RTS
```

### 08:C418

Try center, right and left for the Up transition.

```asm
; Source    M   X   Instruction       Interpretation
08:C418   8   8   STZ $2A           ; Clear the vertical sampling offset.
08:C41A   8   8   STZ $29           ; Start at the player center.
08:C41C   8   8   JSR $C327         ; Query the center through the gated service.
08:C41F   8   8   CMP #$12
08:C421   8   8   BEQ $08:C437      ; Match exactly $12, preserving Z for the caller.
08:C423   8   8   LDA #$08
08:C425   8   8   STA $29           ; Move the sample eight units right.
08:C427   8   8   JSR $C327         ; Read the second candidate.
08:C42A   8   8   CMP #$12
08:C42C   8   8   BEQ $08:C437      ; On a match, preserve the offset and skip the last check.
08:C42E   8   8   LDA #$F8
08:C430   8   8   STA $29           ; Set the last X offset to signed -8.
08:C432   8   8   JSR $C327         ; Read the third candidate.
08:C435   8   8   CMP #$12          ; Compare the final candidate with $12.
08:C437   8   8   PHP               ; Save comparison flags before loading the offset.
08:C438   8   8   LDA $29
08:C43A   8   8   STA $86           ; Save the last tested X offset even on failure.
08:C43C   8   8   PLP               ; Restore M8/X8 and the matching result in Z.
```

### 08:C43D

Return with flags restored by PLP.

```asm
; Source    M   X   Instruction       Interpretation
08:C43D   8   8   RTS               ; Return the comparison flag to $9885.
```

### 08:C327

Probe gate.

```asm
; Source    M   X   Instruction       Interpretation
08:C327   8   8   LDA $7E
08:C329   8   8   BIT #$10
08:C32B   8   8   BNE $08:C332      ; If +$7E bit $10 is set, suppress the query.
08:C32D   8   8   JSL $08CB5C       ; Otherwise use the shared terrain lookup wrapper.
08:C331   8   8   RTS
```

### 08:C332

Suppressed probe.

```asm
; Source    M   X   Instruction       Interpretation
08:C332   8   8   LDA #$00          ; Return zero, which cannot match $12.
08:C334   8   8   RTS
```

### 08:BAC0

Accepted Up transition.

```asm
; Source    M   X   Instruction       Interpretation
08:BAC0   8   8   SEP #$30          ; Ensure A8 and X8.
08:BAC2   8   8   STZ $A7           ; Clear the low byte of +$A7.
08:BAC4   8   8   STZ $A8           ; Clear its high byte.
08:BAC6   8   8   LDA #$24
08:BAC8   8   8   JMP $C664         ; Install $24/00 via the central writer.
```

### 08:C61A

General movement veneer.

```asm
; Source    M   X   Instruction       Interpretation
08:C61A   8   8   JSL $00D919       ; Call the bank-$00 velocity and displacement service with M8/X8 restored on return.
08:C61E   8   8   RTS
```

### 08:C2D3

Additional X motion after velocity integration.

```asm
; Source    M   X   Instruction       Interpretation
08:C2D3   8   8   REP #$21          ; Clear carry and select A16.
08:C2D5  16   8   STZ $0000         ; Prepare a zero high extension in scratch.
08:C2D8  16   8   LDA $79
08:C2DA  16   8   BPL $08:C2DF      ; Keep zero extension for a nonnegative +$79.
08:C2DC  16   8   DEC $0000         ; Make the scratch word $FFFF to sign-extend a negative adjustment.
08:C2DF  16   8   ADC $04
08:C2E1  16   8   STA $04           ; Store the low X word plus +$79, retaining carry.
08:C2E3  16   8   SEP #$20          ; Switch to A8 for the high coordinate byte.
08:C2E5   8   8   LDA $06
08:C2E7   8   8   ADC $0000         ; Add the extension and carry from the low word.
08:C2EA   8   8   STA $06           ; Finish the three-byte X update without changing VX.
08:C2EC   8   8   RTS
```

### 08:98E8

Additional route from unsupported fall.

```asm
; Source    M   X   Instruction       Interpretation
08:98E8   8   8   LDA $3B
08:98EA   8   8   BIT #$80
08:98EC   8   8   BEQ $08:9938      ; Without fresh Jump the fall handler skips this decision.
08:98EE   8   8   LDA $2C
08:98F0   8   8   BPL $08:98FC      ; No direct wall flag continues to the clearance query.
08:98F2   8   8   AND #$40          ; Extract the wall-side bit for the separate wall jump.
08:98F4   8   8   TAY
08:98F5   8   8   STZ $81           ; Reset the byte at +$81.
08:98F7   8   8   INC $81           ; Set it to one.
08:98F9   8   8   JMP $BA47         ; Transfer to the wall jump setter.
```

### 08:98FC

Check clearance and the second wall route before the fallback.

```asm
; Source    M   X   Instruction       Interpretation
08:98FC   8   8   JSL $08D5B5       ; Recheck headroom with the shared service.
08:9900   8   8   BCS $08:9938      ; Blocked clearance resumes ordinary fall.
08:9902   8   8   JSL $08D673       ; Check the wall route.
08:9906   8   8   BCC $08:9929      ; Carry clear reaches the +$3C test. The carry-set wall cases are outside this review.
```

### 08:9929

Falling with +$3C nonzero.

```asm
; Source    M   X   Instruction       Interpretation
08:9929   8   8   LDA $3C
08:992B   8   8   BEQ $08:9930      ; A zero byte requires the material check.
08:992D   8   8   JMP $B9C8         ; Transfer directly into jump preparation on a nonzero byte.
```

### 08:9930

Falling with +$3C clear.

```asm
; Source    M   X   Instruction       Interpretation
08:9930   8   8   JSR $B6C7         ; Check for terrain result $0E.
08:9933   8   8   BNE $08:9938      ; A nonmatch resumes falling.
08:9935   8   8   JMP $BAE0         ; A match requests the two-update state $48.
```

### 08:B6C7

Two-sample condition for delayed takeoff.

```asm
; Source    M   X   Instruction       Interpretation
08:B6C7   8   8   STZ $29           ; Use center X.
08:B6C9   8   8   LDA #$10
08:B6CB   8   8   STA $2A           ; Start with vertical offset $10.
08:B6CD   8   8   JSL $08CB5C       ; Read the lower probe.
08:B6D1   8   8   CMP #$0E
08:B6D3   8   8   BEQ $08:B6E1      ; Return immediately on exact result $0E.
08:B6D5   8   8   STZ $29           ; Reset horizontal offset.
08:B6D7   8   8   LDA #$00
08:B6D9   8   8   STA $2A           ; Move to zero vertical offset.
08:B6DB   8   8   JSL $08CB5C       ; Query the center.
08:B6DF   8   8   CMP #$0E          ; Return the second exact-match result in Z.
08:B6E1   8   8   RTS
```

### 08:BAE0

Deferred jump state request.

```asm
; Source    M   X   Instruction       Interpretation
08:BAE0   8   8   SEP #$30          ; Restore byte widths.
08:BAE2   8   8   LDA #$48
08:BAE4   8   8   JMP $C664         ; Install $48 with cleared substate.
```

### 08:A7A0

Delayed takeoff after terrain result $0E.

```asm
; Source    M   X   Instruction       Interpretation
08:A7A0   8   8   LDX $03
08:A7A2   8   8   BNE $08:A7B2      ; Initialized entries go straight to the countdown.
08:A7A4   8   8   INC $03           ; Mark initialization complete.
08:A7A6   8   8   LDA #$02
08:A7A8   8   8   STA $4E           ; Set the counter to two.
08:A7AA   8   8   LDA #$07
08:A7AC   8   8   CLC
08:A7AD   8   8   ADC $6F
08:A7AF   8   8   JSR $C65A         ; Apply selector $07 plus the animation offset.
08:A7B2   8   8   DEC $4E           ; Decrement on the entry update too.
08:A7B4   8   8   BNE $08:A7B9      ; The first decrement returns with one remaining.
08:A7B6   8   8   JMP $B9C8         ; The second dispatch tail-calls preparation without another local button or clearance check.
```

### 08:A7B9

Delayed jump wait.

```asm
; Source    M   X   Instruction       Interpretation
08:A7B9   8   8   RTS               ; Return to the caller without integrating here.
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `docs/parity/native-code/x2/x2-speed-burner.md`
- `docs/parity/x2-speed-burner/README.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerSpeedBurner.cs`
- `XSharpShared/Engine/Consts.cs`
- `XSharpShared/Engine/PlayerPhysicsProfile.cs`
- `XSharpShared/Engine/MegaManX2PhysicsProfile.cs`
- `XSharp.Physics/VerticalPhysics.cs`
- `XSharp.Tests/LadderGapPhysicsTests.cs`
- `XSharp.Tests/Fixtures/Armor/x2-air-dash.csv`
- `tools/XSharp.MovieParity/Program.cs`

## Open questions

- DBR=$06 is supported by the reset sequence, the movement record bytes and the retained trace. This review does not prove every intervening bank restoration. Program-bank state words use $08. The reviewed $08:B9C8 routine is in ROM and no work RAM alias is assumed.
- MegaManX2PhysicsProfile.cs lines 15-21 and VerticalPhysics.cs lines 65-75 match the ordinary prepared and immediate walking launch distinction. In the retained no-boots CSV, step 5 has state $06/00, VY 1363 and unchanged position. Step 6 has $06/02, VY 1299 and Y lower numerically by 1299. This is an existing fixture, with no new emulator or test project run.
- Player.cs lines 1776-1787 and 2024-2026 choose the walking impulse using baseHSpeed and save the horizontal magnitude from Velocity.X separately. The ROM compares the absolute incoming VX itself at $08:B9EA-$08:B9FC. Consts.cs lines 71-82 encode the same 408 to 1481 and 456 to 1569 pairs. A potential difference remains if the managed base speed and actual VX diverge when leaving a slope or riding a support. Reachability was not tested.
- Player.cs lines 2524-2526 and 2865-2872 allow the held Dash extension to override ordinary admission. PlayerPhysicsProfile.cs line 128 enables the option by default. XSharp.MovieParity/Program.cs line 28 disables it for X2 comparisons. The ROM uses +$55 outside state $04 and the stored VX in state $04. The extension is an intentional configuration difference.
- At Player.cs lines 999-1000 and 2531-2536 the managed ground gate reads BlockedUp, including deferred world contact. The ROM probes up to three current shape samples in $08:D5B5 and explicitly permits equipment bit $01 with the first blocking value $3C. Landing and ground recovery tail-call $B9C8 without this local probe. Whether lower collision layers or preceding updates reproduce every case is unresolved.
- This trace does not establish the producer of +$3C, the entry to jump offset $04, the full classification of terrain results $0E and $12, or every possible input override. The delayed state and the two direct fall transitions are static paths.
