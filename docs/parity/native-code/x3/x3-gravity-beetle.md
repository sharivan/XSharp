# X3 — Gravity Beetle orb launch, slot reuse and reflection

Static review of X3 USA B226F7EC59283B05C1E276E2F433893F45027CAC. Both throws allocate projectile $22 subtype $02 in the first available 64-byte slot. The launch writes integer coordinates. Initialization clears the bounce and growth counters but leaves the terrain delay and position fractions untouched. The fifth impact leaves delay 4 frozen because the cap check precedes the decrement. The ordinary release, allocation and setup paths shown here do not clear those bytes. If another orb reuses the same slot without an intervening write, it inherits the fraction and skips terrain tests for the residual delay while still moving. GravityBeetleOrbControl starts a new instance at delay zero. Confirm reuse in a slot trace before changing the host. Byte-wide dispatch follows SEP #$30 at $80:DC5F. The launchers select 16-bit indices and the reflection routine restores an 8-bit accumulator. Absolute data reads at $ED22 and $EF2C assume DB=$06 as in the boss and terrain reviews.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile slot | +$00 | 2 | The allocator tests both status and lifecycle for zero. The normal loop checks only the low byte. Retirement clears the word. | `02:D8E3`, `13:F94B`, `80:DC61`, `02:D935` |
| Projectile slot | +$01 | 1 | Even byte offset into the projectile lifecycle table. Orb states use 0 for initialization, 2 for motion and 4 for deferred removal. | `13:F953`, `08:A5BE`, `08:A63D`, `08:A6FD`, `08:A706` |
| Projectile slot | +$03 | 1 | A nonzero byte requests an effect on the next removal dispatch. A visibility failure explicitly sets it to zero. | `08:A701`, `08:A708`, `08:A5FB`, `02:D937` |
| Projectile slot | +$04 | 3 | X position in 1/256 pixel units. The fractional byte precedes the integer word at +$05. Launch writes the integer portion and motion carries into the high byte at +$06. | `13:F8D5`, `13:F910`, `02:D795`, `02:D7A2` |
| Projectile slot | +$07 | 3 | Y position with the fraction first and the integer word at +$08. Launch writes the integer part and motion subtracts the stored speed. | `13:F8DE`, `13:F919`, `02:D7AB`, `02:D7BE` |
| Projectile slot | +$0A | 1 | Projectile identifier $22. The dispatch doubles it to select offset $44. | `13:F950`, `80:DCB9`, `80:DCBB` |
| Projectile slot | +$0B | 1 | Subtype 2 is already a byte offset. Both horizontal and vertical launches select the orb routines. | `13:F8B6`, `13:F8F1`, `08:A5CF`, `08:A5F0` |
| Projectile slot | +$0E | 1 | The frame dispatcher clears bit 7. The camera test then writes $81 inside or zero outside. The post-contact zero test has priority over owner defeat. | `80:DCB7`, `02:D658`, `02:D65F`, `08:A6F2` |
| Projectile slot | +$11 | 1 | Flags derived from the body. Bit $40 determines the sign of the X fallback only when the vertical collision path finds zero horizontal speed. | `13:F96D`, `08:A76E`, `08:A770` |
| Projectile slot | +$1A | 2 | Signed 8.8 horizontal velocity, added to X. A side hit negates this word and a vertical hit only supplies a missing component. | `13:F8CD`, `13:F902`, `02:D793`, `08:A778`, `08:A77F`, `08:A79C` |
| Projectile slot | +$1C | 2 | Signed 8.8 vertical velocity, subtracted from Y. Positive is upward. A vertical hit negates it and a side hit replaces zero with +$0300. | `13:F8C7`, `13:F908`, `02:D7A9`, `08:A787`, `08:A794` |
| Projectile slot | +$20 | 2 | Collision descriptor address. It starts at $EF32, then switches to $EF3C and $EF46 after the first two reflections. The data-bank assumption is $06. | `08:A631`, `08:A6D4`, `08:A6D9` |
| Projectile slot | +$26 | 1 | Contact damage starts at 2 and doubles on each size increase to a maximum of 8. | `08:A637`, `08:A6DB`, `08:A6DE` |
| Projectile slot | +$27 | 1 | Health starts at 2 and is separate from the growth write to contact damage. | `08:A639` |
| Projectile slot | +$28 | 1 | Receiver index. The common child setup overwrites allocator default 3 with 2. | `02:D8FC`, `13:F95D` |
| Projectile slot | +$2B | 1 | Terrain result. Zero bypasses reflection. Any bit in mask $0C selects the vertical path even if side bits are present. | `08:A6B3`, `08:A6B5`, `08:A762` |
| Projectile slot | +$35 | 1 | Impact count, initialized to zero. Equality to 5 suppresses terrain and delay handling on all later normal updates. | `08:A641`, `08:A6A1`, `08:A6A5`, `08:A6C4` |
| Projectile slot | +$36 | 1 | Residual collision delay in projectile dispatches. Set to 4 after every reflection. Decrement only below the impact cap. The common release and orb initialization code shown here never explicitly clears it. | `08:A6A7`, `08:A6AB`, `08:A6BC` |
| Projectile slot | +$37 | 1 | Size and script selector, initialized to 0 and capped at 2 independently of bounce count. | `08:A643`, `08:A6C6`, `08:A6CD`, `08:A6E0` |
| Projectile slot | +$38 | 2 | Owner direct-page reference copied from the boss on successful setup. This is a runtime address, distinct from the body byte at its own +$38. | `13:F972`, `13:F973` |
| Shared WRAM | $1F54 | 1 | The visible orb schedules cleanup with the effect flag set when this shared state byte equals 4. | `08:A6F6`, `08:A6FB` |
| ROM bank $06 | $ED22 | 12 | Three pairs of little-endian signed words indexed by facing offset 0 or 2. Horizontal launch X offsets are -18 and +18 pixels. Vertical launch X offsets are +14 and -14. Horizontal speeds are -$0300 and +$0300 in 8.8 units. | `13:F8CA`, `13:F8D2`, `13:F90D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:F8AC` | `DE D8 02` | encoded | `02:D8DE` | `13:F8AB` | Horizontal launch requests a free projectile slot. |
| `13:F8B2` | `49 F9` | `13` | `13:F949` | `13:F8B1` | Common child initialization on success in bank $13. |
| `13:F8E7` | `DE D8 02` | encoded | `02:D8DE` | `13:F8E6` | Vertical launch uses the same slot search. |
| `13:F8ED` | `49 F9` | `13` | `13:F949` | `13:F8EC` | Both launch paths call the same setup routine. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Normal active-slot call in bank $80. |
| `80:F91C` | `E3 F9` | `80` | `80:F9E3` | `80:DCBD` | Program-bank word at $F8D8 + 2 * $22. The ID selects a five-byte trampoline. |
| `80:F9E4` | `BE A5 08` | encoded | `08:A5BE` | `80:F9E3` | Trampoline long call to the projectile family. |
| `08:A5C3` | `CF A5` | `08` | `08:A5CF` | `08:A5C0` | Lifecycle word at byte offset 0, subtype initialization. |
| `08:A5C5` | `F0 A5` | `08` | `08:A5F0` | `08:A5C0` | Lifecycle word at byte offset 2, active subtype dispatch. |
| `08:A5C7` | `FB A5` | `08` | `08:A5FB` | `08:A5C0` | Lifecycle word at byte offset 4, deferred cleanup. |
| `08:A5D6` | `2C A6` | `08` | `08:A62C` | `08:A5D1` | Second word of the initialization table, indexed by subtype 2. |
| `08:A5F7` | `9D A6` | `08` | `08:A69D` | `08:A5F2` | Second word of the active table, indexed by subtype 2. |
| `08:A62F` | `32 EF` | `06` | `06:EF32` | `08:A62E` | Literal descriptor address loaded in word mode. The descriptor data are interpreted in bank $06. |
| `08:A646` | `67 B9 04` | encoded | `04:B967` | `08:A645` | Start the small orb's script without moving. |
| `08:A69E` | `8E D7 02` | encoded | `02:D78E` | `08:A69D` | Integrate position before testing contact eligibility. |
| `08:A6B0` | `F7 C0 04` | encoded | `04:C0F7` | `08:A6AF` | Call the terrain resolver with the current descriptor. |
| `08:A6B8` | `62 A7` | `08` | `08:A762` | `08:A6B7` | Local reflection routine reached only for nonzero collision flags. |
| `06:EF2E` | `3C EF` | `06` | `06:EF3C` | `08:A6D1` | First growth pointer at DB:$EF2C + 2. The high byte is read at $08:A6D6. Descriptor radius is 8. |
| `06:EF30` | `46 EF` | `06` | `06:EF46` | `08:A6D1` | Second growth pointer at DB:$EF2C + 4. The high byte is read at $08:A6D6. Descriptor radius is 12. |
| `08:A6E3` | `67 B9 04` | encoded | `04:B967` | `08:A6E2` | Reinitialize the script after growth. |
| `08:A6E7` | `36 D6 02` | encoded | `02:D636` | `08:A6E6` | Evaluate the camera window after terrain and growth. |
| `08:A604` | `33 D9 02` | encoded | `02:D933` | `08:A603` | Cleanup jumps directly to the shared partial slot clear. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:F8A9

Allocate and launch a horizontal orb.

```asm
; Source    M   X   Instruction       Interpretation
13:F8A9   8   8   REP #$10          ; Select word indices for slot X and direction offset Y.
13:F8AB   8  16   JSL $02D8DE       ; Find the first free projectile slot.
13:F8AF   8  16   BNE $13:F8E1      ; Nonzero result skips all launch writes.
13:F8B1   8  16   JSR $F949         ; Fill the common projectile fields and save a link to the boss.
13:F8B4   8  16   LDA #$02
13:F8B6   8  16   STA $000B,X       ; Set subtype $02, shared with the upward throw.
13:F8B9   8  16   LDY #$0000
13:F8BC   8  16   LDA $11
13:F8BE   8  16   BIT #$40
13:F8C0   8  16   BEQ $13:F8C5      ; Keep Y at zero for facing bit clear, otherwise use the second word at offset 2.
13:F8C2   8  16   LDY #$0002
13:F8C5   8  16   REP #$21          ; Set 16-bit A and clear carry for the subsequent X addition.
13:F8C7  16  16   STZ $001C,X       ; No vertical motion on release.
13:F8CA  16  16   LDA $ED2A,Y       ; Read signed horizontal speed -$0300 or +$0300 from DB:$ED2A.
13:F8CD  16  16   STA $001A,X       ; Store the signed 8.8 speed in the projectile.
13:F8D0  16  16   LDA $05
13:F8D2  16  16   ADC $ED22,Y       ; Add -18 or +18 integer pixels from DB:$ED22.
13:F8D5  16  16   STA $0005,X       ; Set integer X only. The fractional byte at +$04 is outside this write.
13:F8D8  16  16   LDA $08
13:F8DA  16  16   SEC
13:F8DB  16  16   SBC #$000B
13:F8DE  16  16   STA $0008,X       ; Set integer Y to boss Y minus 11. The fractional byte at +$07 is untouched.
```

### 13:F8E1

Common return for both release paths.

```asm
; Source    M   X   Instruction       Interpretation
13:F8E1  16  16   SEP #$30          ; Restore byte registers. Allocation failure arrives here with A already byte-wide and the same instruction stream.
13:F8E3   8   8   RTS
```

### 13:F8E4

Launch an upward orb with the opposite horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
13:F8E4   8   8   REP #$10
13:F8E6   8  16   JSL $02D8DE       ; Use the same eight-slot search as the horizontal throw.
13:F8EA   8  16   BNE $13:F8E1      ; Skip the entire release when all slots are occupied.
13:F8EC   8  16   JSR $F949         ; Apply the common projectile setup.
13:F8EF   8  16   LDA #$02
13:F8F1   8  16   STA $000B,X       ; Install subtype $02.
13:F8F4   8  16   LDY #$0000
13:F8F7   8  16   LDA $11
13:F8F9   8  16   BIT #$40
13:F8FB   8  16   BEQ $13:F900      ; Select offset 0 for bit $40 clear and 2 for bit $40 set.
13:F8FD   8  16   LDY #$0002
13:F900   8  16   REP #$21          ; Switch to word arithmetic with carry clear.
13:F902  16  16   STZ $001A,X       ; Clear horizontal velocity. A later vertical impact can supply it.
13:F905  16  16   LDA #$0300
13:F908  16  16   STA $001C,X       ; Store +$0300. The integrator subtracts this, moving upward three pixels.
13:F90B  16  16   LDA $05
13:F90D  16  16   ADC $ED26,Y       ; Add +14 or -14 to the boss X word from DB:$ED26.
13:F910  16  16   STA $0005,X       ; Set integer X only.
13:F913  16  16   LDA $08
13:F915  16  16   SEC
13:F916  16  16   SBC #$0013
13:F919  16  16   STA $0008,X       ; Set integer Y to boss Y minus 19.
13:F91C  16  16   BRA $13:F8E1      ; Return through the shared width restoration.
```

### 13:F949

Turn the free slot into a child of this boss.

```asm
; Source    M   X   Instruction       Interpretation
13:F949   8  16   REP #$10
13:F94B   8  16   INC $0000,X       ; Increment the free slot's low status byte to 1.
13:F94E   8  16   LDA #$22
13:F950   8  16   STA $000A,X       ; Assign projectile ID $22.
13:F953   8  16   STZ $0001,X       ; Select initialization. The remaining scratch bytes are not cleared as a group.
13:F956   8  16   LDA $18
13:F958   8  16   STA $0018,X       ; Copy the owner's +$18 byte.
13:F95B   8  16   LDA #$02
13:F95D   8  16   STA $0028,X       ; Override the allocator's receiver 3 with receiver 2.
13:F960   8  16   LDA $16
13:F962   8  16   INC A
13:F963   8  16   STA $0016,X       ; Use the next assembly number after the body.
13:F966   8  16   LDA $11
13:F968   8  16   ORA $38
13:F96A   8  16   CLC
13:F96B   8  16   ADC #$02
13:F96D   8  16   STA $0011,X       ; Store (body +$11 OR body +$38) plus 2 as a byte. Reflection reads bit $40 from this result.
13:F970   8  16   REP #$20
13:F972  16  16   TDC
13:F973  16  16   STA $0038,X       ; Copy the boss direct-page base as a 16-bit owner reference at child +$38.
13:F976  16  16   SEP #$20          ; Return with byte A and word indices.
13:F978   8  16   RTS
```

### 02:D8DE

Scan the slot status and state together.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Start at $1318 using word indices.
02:D8E3  16  16   LDA $0000,X       ; Read the entire +$00/01 pair in word mode.
02:D8E6  16  16   BEQ $02:D8F8      ; Accept the slot only if both bytes are zero.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by 64 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; The upper bound $1518 is exclusive. There are eight candidates.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return 1 with Z clear to reject the launch.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return the first free slot without zero-filling it.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Write receiver 3. X remains the selected slot address.
02:D8FF   8  16   SEP #$22          ; Set Z explicitly for the successful return, despite A containing 3.
02:D901   8  16   RTL
```

### 80:DC59

Visit projectile slots in ascending address order on the normal path.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318
80:DC5E  16   8   TCD               ; Bind the current slot as the direct page, starting at $1318.
80:DC5F  16   8   SEP #$30          ; Set both A and indices to eight bits before dispatch.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip an inactive slot.
80:DC65   8   8   JSR $DCA9         ; Process the active projectile with this slot as direct page.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A nonzero global mode flag transfers to the alternate loop at $80:DC96.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Add the 64-byte stride to the current direct-page address.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Continue below $1518 by rebinding the next direct page.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DCA9

Save integer coordinates and dispatch the projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save pre-update integer X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save pre-update integer Y.
80:DCB3  16   8   SEP #$20          ; Resume byte A for the dispatch.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear bit 7 of the prior visibility byte.
80:DCB9   8   8   LDA $0A           ; Read projectile ID $22 for this family.
80:DCBB   8   8   ASL A             ; Double the byte to get table offset $44.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Jump through the program-bank word at $80:F8D8 + $44.
```

### 80:F9E3

Projectile $22 trampoline.

```asm
; Source    M   X   Instruction       Interpretation
80:F9E3   8   8   JSL $08A5BE       ; Enter bank $08 with the projectile still selected.
80:F9E7   8   8   RTS               ; Return to the scanning loop.
```

### 08:A5BE

Dispatch by lifecycle state.

```asm
; Source    M   X   Instruction       Interpretation
08:A5BE   8   8   LDX $01           ; Use +$01 directly as the byte offset.
08:A5C0   8   8   JMP ($A5C3,X)     ; Select initialization, active processing or cleanup for offsets 0, 2 and 4.
```

### 08:A5CF

Choose subtype initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:A5CF   8   8   LDX $0B           ; Read the subtype at +$0B.
08:A5D1   8   8   JMP ($A5D4,X)     ; Index $08:A5D4 by the existing even offset, selecting the second word for orbs.
```

### 08:A5F0

Choose active subtype logic.

```asm
; Source    M   X   Instruction       Interpretation
08:A5F0   8   8   LDX $0B           ; Read the same subtype offset.
08:A5F2   8   8   JMP ($A5F5,X)     ; Index $08:A5F5 directly, reaching $08:A69D for subtype 2.
```

### 08:A62C

Initialize the small orb without integrating it.

```asm
; Source    M   X   Instruction       Interpretation
08:A62C   8   8   REP #$20
08:A62E  16   8   LDA #$EF32
08:A631  16   8   STA $20           ; Set the collision descriptor to $EF32.
08:A633  16   8   SEP #$20
08:A635   8   8   LDA #$02
08:A637   8   8   STA $26           ; Initial contact damage is 2.
08:A639   8   8   STA $27           ; Initial health is 2.
08:A63B   8   8   LDA #$02
08:A63D   8   8   STA $01           ; Select active dispatch for the following update.
08:A63F   8   8   LDA #$00
08:A641   8   8   STA $35           ; Clear the impact count.
08:A643   8   8   STA $37           ; Clear the size selector, skipping +$36 between the two byte stores.
08:A645   8   8   JSL $04B967       ; Initialize script 0. Its setup writes script state, leaving +$36 untouched.
08:A649   8   8   RTL
```

### 08:A69D

Move before testing the number of bounces and remaining delay.

```asm
; Source    M   X   Instruction       Interpretation
08:A69D   8   8   JSL $02D78E       ; Integrate both coordinates even if this update will skip terrain.
08:A6A1   8   8   LDA $35
08:A6A3   8   8   CMP #$05
08:A6A5   8   8   BEQ $08:A6E6      ; Exactly five bounces bypass the delay decrement as well as collision. The last value stays latched.
08:A6A7   8   8   LDA $36
08:A6A9   8   8   BEQ $08:A6AF      ; A zero delay enables the terrain probe immediately.
08:A6AB   8   8   DEC $36           ; Consume one delayed dispatch.
08:A6AD   8   8   BRA $08:A6E6      ; Even a decrement to zero skips the current probe.
```

### 08:A6AF

Reflect using the incoming radius, then update the impact count and growth stage.

```asm
; Source    M   X   Instruction       Interpretation
08:A6AF   8   8   JSL $04C0F7       ; Resolve terrain before changing the size descriptor.
08:A6B3   8   8   LDA $2B
08:A6B5   8   8   BEQ $08:A6E6      ; No contact leaves the counters and script unchanged.
08:A6B7   8   8   JSR $A762         ; Pass the nonzero contact byte to the axis selector.
08:A6BA   8   8   LDA #$04
08:A6BC   8   8   STA $36           ; Write delay 4 on every impact, including the fifth.
08:A6BE   8   8   LDA #$70
08:A6C0   8   8   JSL $01802B       ; Submit request $70 before counting the impact.
08:A6C4   8   8   INC $35           ; Increment bounce count independently of size.
08:A6C6   8   8   LDA $37
08:A6C8   8   8   CMP #$02
08:A6CA   8   8   BEQ $08:A6E6      ; At size 2 bypass only growth. The bounce, delay and request have occurred.
08:A6CC   8   8   INC A
08:A6CD   8   8   STA $37           ; Advance the selector to 1 or 2.
08:A6CF   8   8   ASL A             ; Double the selector to choose a two-byte descriptor pointer.
08:A6D0   8   8   TAX
08:A6D1   8   8   LDA $EF2C,X       ; Read low byte from DB:$EF2C + 2*selector.
08:A6D4   8   8   STA $20           ; Install the low byte at +$20.
08:A6D6   8   8   LDA $EF2D,X       ; Read the adjacent high byte from DB:$EF2D + 2*selector.
08:A6D9   8   8   STA $21           ; Complete the pointer at +$20/21.
08:A6DB   8   8   LDA $26
08:A6DD   8   8   ASL A
08:A6DE   8   8   STA $26           ; Double contact damage to 4 then 8, keeping health and receiver separate.
08:A6E0   8   8   LDA $37
08:A6E2   8   8   JSL $04B967       ; Restart the selected size script before this dispatch advances animation.
```

### 08:A6E6

Complete visibility, animation and player contact before deciding cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:A6E6   8   8   JSL $02D636       ; Compute the expanded camera window using integer coordinates.
08:A6EA   8   8   JSL $04B94A       ; Advance the current script, including one selected on this bounce.
08:A6EE   8   8   JSL $04CB31       ; Check player contact with the post-growth descriptor.
08:A6F2   8   8   LDA $0E
08:A6F4   8   8   BEQ $08:A704      ; Zero visibility wins over simultaneous owner defeat.
08:A6F6   8   8   LDA $1F54
08:A6F9   8   8   CMP #$04
08:A6FB   8   8   BNE $08:A70A      ; Keep the orb active unless $1F54 equals 4.
08:A6FD   8   8   STA $01           ; Queue cleanup for the next dispatch using the compared value 4.
08:A6FF   8   8   LDA #$01
08:A701   8   8   STA $03           ; Request the visible-defeat effect during cleanup.
08:A703   8   8   RTL
```

### 08:A704

Queue silent cleanup or return with the current state.

```asm
; Source    M   X   Instruction       Interpretation
08:A704   8   8   LDA #$04
08:A706   8   8   STA $01           ; Offscreen loss sets lifecycle state 4.
08:A708   8   8   STZ $03           ; Suppress the cleanup effect, regardless of the owner's state.
08:A70A   8   8   RTL               ; Also reached directly when the visible orb remains active.
```

### 08:A762

Choose one reflection axis.

```asm
; Source    M   X   Instruction       Interpretation
08:A762   8   8   BIT #$0C          ; Mask floor and ceiling in the supplied contact byte.
08:A764   8   8   BNE $08:A768      ; Any vertical bit takes priority even if a side bit is also set.
08:A766   8   8   BRA $08:A78B      ; All other nonzero contacts take the side path.
```

### 08:A768

Fill a missing X component on a floor or ceiling hit.

```asm
; Source    M   X   Instruction       Interpretation
08:A768   8   8   REP #$20          ; Select 16-bit arithmetic for signed 8.8 velocities.
08:A76A  16   8   LDA $1A
08:A76C  16   8   BNE $08:A781      ; Keep any existing X speed, skipping the direction test.
08:A76E  16   8   LDA $11
08:A770  16   8   BIT #$0040        ; Inspect only bit 6 of the flags at +$11.
08:A773  16   8   BEQ $08:A77C      ; Clear selects the negative horizontal fallback.
08:A775  16   8   LDA #$0300
08:A778  16   8   STA $1A           ; Set +3 pixels per dispatch when facing bit is set.
08:A77A  16   8   BRA $08:A781      ; Proceed to negate Y.
```

### 08:A77C

Supply leftward drift.

```asm
; Source    M   X   Instruction       Interpretation
08:A77C  16   8   LDA #$FD00
08:A77F  16   8   STA $1A           ; Write -3 pixels per dispatch for the clear facing bit.
```

### 08:A781

Invert the vertical word without changing the chosen X speed.

```asm
; Source    M   X   Instruction       Interpretation
08:A781  16   8   LDA $1C
08:A783  16   8   EOR #$FFFF        ; Complement all 16 bits before incrementing for two's complement.
08:A786  16   8   INC A
08:A787  16   8   STA $1C           ; Store the negated Y word.
08:A789  16   8   BRA $08:A79E      ; Skip the side path.
```

### 08:A78B

Reflect a side hit and add upward motion if needed.

```asm
; Source    M   X   Instruction       Interpretation
08:A78B   8   8   REP #$20
08:A78D  16   8   LDA $1C
08:A78F  16   8   BNE $08:A796      ; Preserve nonzero Y.
08:A791  16   8   LDA #$0300
08:A794  16   8   STA $1C           ; Supply +$0300 in native Y, equivalent to -3 in downward-positive screen coordinates.
08:A796  16   8   LDA $1A
08:A798  16   8   EOR #$FFFF        ; Complement X before incrementing.
08:A79B  16   8   INC A
08:A79C  16   8   STA $1A           ; Store the negated horizontal velocity.
```

### 08:A79E

Return to impact accounting.

```asm
; Source    M   X   Instruction       Interpretation
08:A79E  16   8   SEP #$20          ; Return to byte A for the caller's delay and growth writes.
08:A7A0   8   8   RTS
```

### 02:D78E

Integrate signed 8.8 speeds into 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21          ; Clear carry and widen A for the low X sum.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Write the new fraction and low integer X byte.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Nonnegative X uses a zero sign extension. The negative path decrements it to $FF without changing carry.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Include the carry from the low word in the high integer X byte.
02:D7A2   8   8   STA $06           ; Commit the new high byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract stored vertical speed, so positive values move upward.
02:D7AB  16   8   STA $07           ; Write the fraction and low integer Y byte.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Start with zero sign extension in absolute scratch $0000.
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Skip the decrement for nonnegative Y. Negative Y needs $FF sign extension.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Propagate low-word borrow and signed extension into the high Y byte.
02:D7BE   8   8   STA $09           ; Complete the 24-bit Y write.
02:D7C0   8   8   PLP               ; Restore caller flags and widths.
```

### 02:D7C1

Return from the position helper.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The orb called with byte A and indices.
```

### 02:D636

Reject positions outside the expanded integer camera window.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract camera X before adding 32 in word arithmetic.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject unsigned translated X at or above 320. Local X range is -32 through 287.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Subtract camera Y before the same margin.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept unsigned translated Y below 288. Local Y range is -32 through 255.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear visibility for either out-of-range axis.
02:D65A   8   8   RTL
```

### 02:D65B

Set in-window flags before the draw queue dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set +$0E to $81 for an in-window position.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; Retain a nonnegative queue selector. Negative selectors use $0A.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Dispatch to a separate queue handler outside this review.
```

### 08:A5FB

Consume the deferred cleanup flag.

```asm
; Source    M   X   Instruction       Interpretation
08:A5FB   8   8   LDA $03
08:A5FD   8   8   BEQ $08:A603      ; Skip the effect on the silent removal route.
08:A5FF   8   8   JSL $04D6E0       ; Request the visible defeat effect before releasing the slot.
08:A603   8   8   JML $02D933       ; Tail-call the shared slot retirement routine.
```

### 02:D933

Clear selected word pairs, leaving other slot bytes intact.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Free the status/state word tested by the allocator.
02:D937  16   8   STZ $02           ; Clear secondary state and effect request.
02:D939  16   8   STZ $0E           ; Clear the visibility and adjacent byte.
02:D93B  16   8   STZ $2C           ; Clear +$2C/2D. These four word stores exclude +$04, +$07 and +$36.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 04:B967

Check the script initialization call for additional writes to the reused slot.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB               ; Preserve DB while selecting the assembly's script bank.
04:B969   8   8   REP #$30
04:B96B  16  16   STA $000E         ; Save the incoming selector in absolute scratch, distinct from the slot visibility byte.
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF
04:B973  16  16   STA $000C         ; Keep the masked assembly number in absolute scratch.
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C         ; Form three times the assembly number for a 24-bit directory entry.
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; Read the low word of the assembly's script directory address.
04:B980  16  16   STA $14           ; Save the directory address at slot +$14.
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X     ; Read the bank byte from that same three-byte entry.
04:B988   8  16   PHA
04:B989   8  16   PLB               ; Select this bank for the indirect script reads.
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF        ; Keep the selector's low byte before doubling it for the offset table.
04:B992  16  16   ASL A
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; Read the selected script's relative displacement.
04:B996  16  16   ADC $14
04:B998  16  16   STA $14           ; Replace +$14 with the resulting script address.
04:B99A  16  16   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Set the initial duration byte.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Store the second record byte at +$0F.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17           ; Write the third record byte at +$17.
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Set bit 7 of that byte. No slot write in this initializer touches +$36.
04:B9AF   8   8   PLB               ; Restore the original data bank.
04:B9B0   8   8   PLP               ; Restore the incoming register widths.
```

### 04:B9B1

Return from script setup.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; The orb's initialization and growth calls both enter with byte A and indices.
```

## Sources

- `docs/bosses/review/X3-GravityBeetle.md`
- `docs/bosses/review/gravity-beetle/README.md`
- `XSharp.Bosses.X3/Controllers/GravityBeetleOrbControl.cs`
- `XSharp.Bosses.X3/Controllers/GravityBeetleControl.cs`

## Open questions

- Conditional difference from XSharp.Bosses.X3/Controllers/GravityBeetleOrbControl.cs. A fresh managed instance defaults Cooldown to zero. The reviewed native paths permit a nonzero delay and stale coordinate fractions if a slot is reused without intervening writes. No runtime reuse or host discrepancy was observed in this static review.
- Trace the same slot from bounce five through offscreen cleanup, the next successful throw and its first five movement updates. Record +$04, +$07, +$35..37, the direct-page base and entries to $08:A6AF. A retained delay of 4 predicts four initial moves without a probe. Check intervening writers and compare with a previously unused slot.
- The analysis assumes the reviewed data bank $06 for descriptor and launch data. It does not establish every external mode change, pause path, terrain correction, player reaction or effect allocation. No emulator, gameplay test or build was run.
