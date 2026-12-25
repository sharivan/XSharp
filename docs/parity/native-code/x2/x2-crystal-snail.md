# X2 — Crystal Snail shell recovery, kick dispatch and time gates

Static X2 USA review. The detached shell uses shot $0D and the screen effect uses $0C. Both request one of eight $40-byte slots with a 16-bit zero header. Shell recovery sets a one-shot override for the next rise decision. Otherwise that decision examines only the low byte of the 16-bit time counter. The normal combat tail handles timing even on the release update. Entering with zero leaves both hold bytes untouched, whereas decrementing to zero clears both. The lethal branch clears only the player byte locally and skips that tail. Shell kick cooldown also depends on whether the player interaction block runs. The native kick state remains $06 while its phase byte redirects later visits to bounce physics. Treat these as distinct from the managed phase labels when comparing captures. The enemy and shot schedulers explicitly select 8-bit A and index registers before dispatch. Local REP and SEP change widths, and $00:DB1C returns a 16-bit slot index on both exits.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy direct page | +$02 | 1 | Combat route offset in bytes, even values $00 through $18. | `07:B5E3` |
| Enemy projectile pool | $1318 + $40 * i | 2 | Header at each of eight records, i from 0 through 7. The allocator tests the word. The active scan tests just its low byte. | `00:DB21`, `00:D162` |
| Enemy projectile direct page | +$0A | 1 | Projectile ID doubled by the dispatcher before indexing the word table. | `00:D1BA` |
| Body direct page | +$03 | 1 | Route-specific phase byte. Generally an even offset. Rejoin increments it as a one-time flag. | `07:BB4D`, `07:BD2A`, `07:BD43` |
| Body direct page | +$39 | 1 | Facing bit $40 copied into the shell and toggled on running recovery. | `07:BFB6`, `07:BD1C` |
| Body direct page | +$3A | 1 | Bit 7 marks detachment. Bit 0 forces the next special on recovery. | `07:BCB0`, `07:BCB4`, `07:BD2E`, `07:BD32` |
| Room RAM | $1F56 | 2 | Little-endian slot base in the current data bank, updated only after successful shell allocation. Indexed loads add field offsets to the address itself. | `07:BFBB`, `07:BFE6`, `07:BFFB`, `07:C092` |
| Referenced shell slot | +$05 | 2 | Integer X copied on spawn and compared with body X with wraparound. | `07:BFC2`, `07:BFE9` |
| Referenced shell slot | +$2B | 1 | Terrain result. Bit 2 is required for recovery on both routes. | `07:C095` |
| Shell direct page | +$01 | 1 | Primary dispatch offset. $00 initializes, $02 is active and $04 retires. | `02:DC2D`, `02:DC3A` |
| Shell direct page | +$02 | 1 | Motion offset. $00 slide, $02 bounce, $04 rest, $06 kick with subsequent bounce behavior. | `02:DC76`, `02:DCB2`, `02:DCF6`, `02:DD88` |
| Shell direct page | +$03 | 1 | Kick phase. The first dispatch increments zero to one. Later dispatches branch straight to bounce. | `02:DD2C`, `02:DD30`, `02:DD8A` |
| Shell direct page | +$1A | 2 | Signed 8.8 horizontal velocity, initialized opposite the body and later selected by player facing on kick. | `02:DC54`, `02:DCD0`, `02:DD21`, `02:DD3E` |
| Shell direct page | +$1C | 2 | Signed 8.8 upward velocity. The downward limiter writes only the high byte. | `02:DCD5`, `02:DD09`, `02:DD43`, `02:DD62` |
| Shell direct page | +$20 | 2 | Collision descriptor word. The ordinary and temporary kick descriptors are catalogued in bank $06 at $DF17 and $DF21. | `02:DC5E`, `02:DD71`, `02:DD9A` |
| Shell direct page | +$37 | 1 | Saved player facing bit $40, tested as V through a 16-bit read beginning at +$36. | `02:DD95`, `02:DD37` |
| Shell direct page | +$38 | 1 | Remaining floor contacts, reset to three on first wall response or a kick. | `02:DCBC`, `02:DCF0`, `02:DD4F` |
| Shell direct page | +$39 | 1 | Kick cooldown counted only when the interaction block runs. | `02:DC66`, `02:DD65`, `02:DD69`, `02:DD8E` |
| Room RAM | $1F36 | 1 | A nonzero value bypasses displacement, player flags, kick and its cooldown. It does not bypass the subsequent weapon or terrain passes. | `02:DC82` |
| Player record | $09F3 | 1 | Signed high byte of horizontal speed. With overlap, raw 8.8 values <= -513 or >= 512 are eligible. | `02:DD7C`, `02:DD84` |
| Body direct page | +$0C | 2 | Little-endian slow counter. The rise check uses only the low byte. Release, pulses and decrement operate on the full word. | `07:B856`, `07:BB36`, `07:BF28`, `07:BF38` |
| Body direct page | +$27 | 1 | Current boss HP. Values below ten allow the unforced special if the counter low byte is clear. | `07:B85A` |
| Body direct page | +$33 | 1 | Countdown in visits to the current phase, including ascent and the random rotation hold. | `07:B84B`, `07:BAE8`, `07:BAED` |
| Frame RAM | $09CC | 1 | Low byte of the logic frame, tested for odd parity after decrement. | `07:BF3E` |
| Player record | $09FF | 1 | Player HP in bits 0 through 6. Zero suppresses shell interaction and forces a final slow-time decrement. | `02:DC7B`, `07:BF19` |
| Room RAM | $1F24 | 1 | Player update hold. Cleared directly on lethal boss damage. Normal timer code writes a one for an odd frame with time remaining. | `07:B643`, `07:BF47`, `07:BF4E` |
| Room RAM | $1F25 | 1 | Weapon update hold. Timer writes match $1F24. The lethal branch skips this pair of writes. | `07:BF4A`, `07:BF51` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBC8` | `EF FC` | `00` | `00:FCEF` | `00:D225` | Enemy event $1D, word at $FB8E + 2*$1D. |
| `00:FCF0` | `D3 B3 07` | encoded | `07:B3D3` | `00:FCEF` | Long entry for Crystal Snail. |
| `07:B3DA` | `DF B5` | `07` | `07:B5DF` | `07:B3D5` | Primary offset $02 selects combat. |
| `00:FA4F` | `D4 FA` | `00` | `00:FAD4` | `00:D1BE` | Projectile $0C, word at $FA37 + 2*$0C. |
| `00:FA51` | `D9 FA` | `00` | `00:FAD9` | `00:D1BE` | Projectile $0D, next word. |
| `00:FAD5` | `AE CE 01` | encoded | `01:CEAE` | `00:FAD4` | Long entry for the screen effect. |
| `00:FADA` | `2D DC 02` | encoded | `02:DC2D` | `00:FAD9` | Long entry for the detached shell. |
| `07:B6B8` | `4D BB` | `07` | `07:BB4D` | `07:B5E5` | Combat offset $12, dislodged body. |
| `07:BB56` | `81 BB` | `07` | `07:BB81` | `07:BB4F` | Ejection phase $04, countdown. |
| `07:BBA0` | `9D BF` | `07` | `07:BF9D` | `07:BB9F` | Tail call for shell allocation. |
| `07:BF9E` | `1C DB 00` | encoded | `00:DB1C` | `07:BF9D` | Request the first vacant projectile slot. |
| `07:B6BA` | `06 BC` | `07` | `07:BC06` | `07:B5E5` | Combat offset $14, jumping pursuit. |
| `07:BC11` | `8B BC` | `07` | `07:BC8B` | `07:BC08` | Jump phase $06, recovery test. |
| `07:B6BC` | `C4 BC` | `07` | `07:BCC4` | `07:B5E5` | Combat offset $16, running pursuit. |
| `07:BCCD` | `FF BC` | `07` | `07:BCFF` | `07:BCC6` | Run phase $04, recovery test. |
| `07:B6BE` | `26 BD` | `07` | `07:BD26` | `07:B5E5` | Combat offset $18, rejoin. |
| `07:BC90` | `90 C0` | `07` | `07:C090` | `07:BC8F` | Test the floor flag on the jump path. |
| `07:BD06` | `E4 BF` | `07` | `07:BFE4` | `07:BD05` | Test the X window on the run path. |
| `07:BD1F` | `F9 BF` | `07` | `07:BFF9` | `07:BD1E` | Remove the referenced shell. |
| `02:DC32` | `38 DC` | `02` | `02:DC38` | `02:DC2F` | Primary offset $00, setup. |
| `02:DC34` | `76 DC` | `02` | `02:DC76` | `02:DC2F` | Primary offset $02, active. |
| `02:DC36` | `58 DD` | `02` | `02:DD58` | `02:DC2F` | Primary offset $04, retirement. |
| `02:DCA2` | `AA DC` | `02` | `02:DCAA` | `02:DC78` | Motion offset $00, slide. |
| `02:DCA4` | `DE DC` | `02` | `02:DCDE` | `02:DC78` | Motion offset $02, bounce. |
| `02:DCA6` | `DD DC` | `02` | `02:DCDD` | `02:DC78` | Motion offset $04 selects the RTS of slide, leaving interaction active. |
| `02:DCA8` | `2C DD` | `02` | `02:DD2C` | `02:DC78` | Motion offset $06, launch or bounce according to +$03. |
| `02:DD2A` | `5C DD` | `02` | `02:DD5C` | `02:DD29` | Clamp after integration. |
| `02:DC94` | `65 DD` | `02` | `02:DD65` | `02:DC93` | Gated kick and cooldown routine. |
| `02:DD59` | `67 DB 00` | encoded | `00:DB67` | `02:DD58` | Projectile retirement. |
| `07:B6AC` | `DF B7` | `07` | `07:B7DF` | `07:B5E5` | Combat offset $06, ascent. |
| `07:B7EA` | `4B B8` | `07` | `07:B84B` | `07:B7E1` | Rise phase $06, route decision. |
| `07:B6B6` | `B0 BA` | `07` | `07:BAB0` | `07:B5E5` | Combat offset $10, time control. |
| `07:BAB5` | `93 B8` | `07` | `07:B893` | `07:BAB2` | Special phase $00 shares rotation setup with the dive. |
| `07:BAB7` | `C1 BA` | `07` | `07:BAC1` | `07:BAB2` | Special phase $02, accelerate. |
| `07:BAB9` | `ED BA` | `07` | `07:BAED` | `07:BAB2` | Special phase $04, hold. |
| `07:BABB` | `02 BB` | `07` | `07:BB02` | `07:BAB2` | Special phase $06, open. |
| `07:BABD` | `14 BB` | `07` | `07:BB14` | `07:BAB2` | Special phase $08, roar. |
| `07:BABF` | `2D BB` | `07` | `07:BB2D` | `07:BAB2` | Special phase $0A, release. |
| `07:BB43` | `57 BF` | `07` | `07:BF57` | `07:BB42` | Allocate the separate effect after arming the timer. |
| `07:BF58` | `1C DB 00` | encoded | `00:DB1C` | `07:BF57` | Enemy projectile pool. |
| `07:B694` | `19 BF` | `07` | `07:BF19` | `07:B693` | Normal combat call to the timer. |
| `07:BF35` | `49 85 00` | encoded | `00:8549` | `07:BF34` | Centered pulse command entry. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1C1

Enemy scan sets up the actor direct page and register widths.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; Start at the first $40-byte enemy record.
00:D1C6  16   8   TCD
00:D1C7  16   8   SEP #$30          ; Force 8-bit accumulator and indices before dispatch.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0
00:D1CD   8   8   JSR $D211         ; Call the slot dispatcher only for an occupied record.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A nonzero enemy hold changes the scan path.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Continue while the next base is below $10D8.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Map event ID to a bank-zero handler.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Preserve previous integer X.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Preserve previous integer Y.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E
00:D221   8   8   LDA $0A           ; Read event ID $1D for Crystal Snail.
00:D223   8   8   ASL A             ; Double to get a word-table byte offset.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Jump through the program-bank word at $FB8E + $3A.
```

### 00:FCEF

Bridge event $1D to the boss in bank $07.

```asm
; Source    M   X   Instruction       Interpretation
00:FCEF   8   8   JSL $07B3D3       ; Long call receives the actor direct page in 8-bit mode.
00:FCF3   8   8   RTS
```

### 07:B3D3

Select a primary controller state.

```asm
; Source    M   X   Instruction       Interpretation
07:B3D3   8   8   LDX $01           ; Read even primary offset ($00, $02 or $04).
07:B3D5   8   8   JMP ($B3D8,X)     ; Use bank $07 for the destination.
```

### 07:B5DF

Call the combat route before resolving damage.

```asm
; Source    M   X   Instruction       Interpretation
07:B5DF   8   8   JSL $08E2E5       ; Check player health through $08:E2E5.
07:B5E3   8   8   LDX $02           ; This state byte already contains the word-table byte offset.
07:B5E5   8   8   JSR ($B6A6,X)     ; Call one of thirteen handlers. Their RTS rejoins the hit pass at $B5E8.
```

### 00:DB1C

Request an enemy projectile record for either child.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30          ; Widen both registers, including the vacancy read.
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Require both status and primary state to be zero.
00:DB24  16  16   BEQ $00:DAFF      ; Shared success exit sets Z and restores 8-bit A only.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by one $40-byte slot.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Try bases $1318 through $14D8 inclusive.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Exhausted pool returns A=1 and Z clear. X remains 16-bit.
00:DB35   8  16   RTL
```

### 00:DAFF

Shared allocator success exit with the selected address in X.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z with SEP #$22. Index width stays 16-bit.
00:DB01   8  16   RTL
```

### 00:D15A

Scan projectile slots using a separate hold byte.

```asm
; Source    M   X   Instruction       Interpretation
00:D15A   8   8   REP #$20
00:D15C  16   8   LDA #$1318        ; First slot matches the $DB1C pool.
00:D15F  16   8   TCD
00:D160  16   8   SEP #$30          ; Re-establish byte operands before each slot test.
00:D162   8   8   LDA $00
00:D164   8   8   BEQ $00:D169
00:D166   8   8   JSR $D1AA         ; Dispatch active slots by projectile ID.
00:D169   8   8   LDA $1F26
00:D16C   8   8   BNE $00:D197      ; A changed projectile hold can redirect the scan.
00:D16E   8   8   REP #$21
00:D170  16   8   TDC
00:D171  16   8   ADC #$0040
00:D174  16   8   CMP #$1518
00:D177  16   8   BCC $00:D15F      ; Loop in $40-byte steps below $1518.
00:D179  16   8   SEP #$30
00:D17B   8   8   RTS
```

### 00:D1AA

Map projectile ID to a bank-zero handler.

```asm
; Source    M   X   Instruction       Interpretation
00:D1AA   8   8   REP #$20
00:D1AC  16   8   LDA $05
00:D1AE  16   8   STA $22           ; Snapshot prior integer X.
00:D1B0  16   8   LDA $08
00:D1B2  16   8   STA $24           ; Snapshot prior integer Y.
00:D1B4  16   8   SEP #$20
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E
00:D1BA   8   8   LDA $0A           ; Load projectile ID, independent of the owning boss ID.
00:D1BC   8   8   ASL A             ; Double the index for two-byte vectors.
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Use $FA4F for ID $0C, $FA51 for ID $0D.
```

### 00:FAD4

Bridge projectile $0C to the screen effect.

```asm
; Source    M   X   Instruction       Interpretation
00:FAD4   8   8   JSL $01CEAE       ; Delegate the effect to bank $01.
00:FAD8   8   8   RTS
```

### 00:FAD9

Bridge projectile $0D to the detached shell.

```asm
; Source    M   X   Instruction       Interpretation
00:FAD9   8   8   JSL $02DC2D       ; Delegate shell processing to bank $02.
00:FADD   8   8   RTS
```

### 07:BB4D

Select an ejection phase.

```asm
; Source    M   X   Instruction       Interpretation
07:BB4D   8   8   LDX $03
07:BB4F   8   8   JMP ($BB52,X)     ; Use a six-word table of bank $07 handlers.
```

### 07:BB81

Launch the detached body and try to reserve its shell.

```asm
; Source    M   X   Instruction       Interpretation
07:BB81   8   8   DEC $33           ; Count down the ejection delay.
07:BB83   8   8   BNE $07:BBA2      ; A nonzero remainder stays on the periodic cue path.
07:BB85   8   8   LDA #$06
07:BB87   8   8   STA $03           ; Enter the wall approach before allocation.
07:BB89   8   8   REP #$20
07:BB8B  16   8   LDA #$0400
07:BB8E  16   8   BIT $38           ; 16-bit BIT tests bit 6 of +$39 via V.
07:BB90  16   8   BVS $07:BB95
07:BB92  16   8   LDA #$FC00
07:BB95  16   8   STA $1A           ; Store horizontal speed +$0400 when set, -$0400 otherwise.
07:BB97  16   8   SEP #$20
07:BB99   8   8   LDA #$17
07:BB9B   8   8   JSL $08C690       ; Start script $17.
07:BB9F   8   8   JMP $BF9D         ; Tail-call shell allocation.
```

### 07:BF9D

Request an enemy shot slot for the detached shell.

```asm
; Source    M   X   Instruction       Interpretation
07:BF9D   8   8   JSL $00DB1C       ; The allocator returns M=8 and X=16 on both exits.
```

### 07:BFA1

Publish the shell slot and transfer integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
07:BFA1   8  16   BNE $07:BFCA      ; Z clear skips all initialization including the $1F56 store.
07:BFA3   8  16   INC $0000,X       ; Mark the slot occupied.
07:BFA6   8  16   LDA #$0D
07:BFA8   8  16   STA $000A,X       ; Projectile ID $0D selects $00:FAD9.
07:BFAB   8  16   LDA $18
07:BFAD   8  16   STA $0018,X       ; Copy the body byte at +$18.
07:BFB0   8  16   LDA $7F832E
07:BFB4   8  16   AND #$3F
07:BFB6   8  16   ORA $39
07:BFB8   8  16   STA $0011,X       ; Combine the low six bits from $7F:832E with body facing.
07:BFBB   8  16   STX $1F56         ; Store the full slot address while X is wide.
07:BFBE   8  16   REP #$20
07:BFC0  16  16   LDA $05
07:BFC2  16  16   STA $0005,X       ; Copy integer X, leaving the fractional byte outside this store.
07:BFC5  16  16   LDA $08
07:BFC7  16  16   STA $0008,X       ; Copy integer Y in the same way.
07:BFCA  16  16   SEP #$30          ; Restore byte accumulator and indices.
07:BFCC   8   8   RTS
```

### 07:BC06

Select a recovery jump phase.

```asm
; Source    M   X   Instruction       Interpretation
07:BC06   8   8   LDX $03
07:BC08   8   8   JMP ($BC0B,X)     ; Offset $06 checks the landing pose.
```

### 07:BC8B

Test recovery when the landing pose ends.

```asm
; Source    M   X   Instruction       Interpretation
07:BC8B   8   8   LDA $0F
07:BC8D   8   8   BPL $07:BCBF      ; Wait for the terminal script flag.
07:BC8F   8   8   JSR $C090         ; Read the shell floor bit.
07:BC92   8   8   BEQ $07:BC99      ; No floor contact means retry.
07:BC94   8   8   JSR $BFE4         ; Check the integer horizontal window.
07:BC97   8   8   BCC $07:BCA8      ; Carry clear signals capture.
07:BC99   8   8   STZ $03           ; Reset phase on a miss.
07:BC9B   8   8   JSL $08CB42       ; Sample a random byte for the retry.
07:BC9F   8   8   AND #$03
07:BCA1   8   8   BNE $07:BCA7      ; Nonzero low two bits keep the jump route.
07:BCA3   8   8   LDA #$16
07:BCA5   8   8   STA $02           ; A zero result selects running.
07:BCA7   8   8   RTS
```

### 07:BCA8

Recover directly after a jump.

```asm
; Source    M   X   Instruction       Interpretation
07:BCA8   8   8   LDA #$18
07:BCAA   8   8   STA $02           ; Enter rejoin route $18.
07:BCAC   8   8   STZ $03           ; Reset the rejoin phase.
07:BCAE   8   8   LDA #$80
07:BCB0   8   8   TRB $3A           ; Clear the detached flag immediately.
07:BCB2   8   8   LDA #$01
07:BCB4   8   8   TSB $3A           ; Set the next-special override.
07:BCB6   8   8   LDA #$0B
07:BCB8   8   8   JSL $08C690       ; Select script $0B before retiring the shell.
07:BCBC   8   8   JMP $BFF9         ; Tail-call shell removal.
```

### 07:BCC4

Select a running pursuit phase.

```asm
; Source    M   X   Instruction       Interpretation
07:BCC4   8   8   LDX $03
07:BCC6   8   8   JMP ($BCC9,X)     ; Offset $04 is the active run check.
```

### 07:BCFF

Check walls and range before testing the shell floor bit.

```asm
; Source    M   X   Instruction       Interpretation
07:BCFF   8   8   LDA $2B
07:BD01   8   8   BIT #$03
07:BD03   8   8   BNE $07:BD0F      ; A side contact sends the body back to run setup.
07:BD05   8   8   JSR $BFE4         ; Test horizontal distance.
07:BD08   8   8   BCS $07:BD21      ; Outside range, continue moving.
07:BD0A   8   8   JSR $C090         ; Only in range does this route test the floor bit.
07:BD0D   8   8   BNE $07:BD12      ; A grounded shell enters rejoin, otherwise retry setup.
07:BD0F   8   8   STZ $03           ; Reset phase.
07:BD11   8   8   RTS
```

### 07:BD12

Recover after running.

```asm
; Source    M   X   Instruction       Interpretation
07:BD12   8   8   LDA #$18
07:BD14   8   8   STA $02           ; Enter rejoin route $18.
07:BD16   8   8   STZ $03           ; Reset phase.
07:BD18   8   8   LDA $39
07:BD1A   8   8   EOR #$40          ; Invert facing bit 6 on this route.
07:BD1C   8   8   STA $39
07:BD1E   8   8   JMP $BFF9         ; Remove the shell before common rejoin initialization.
```

### 07:BD26

Initialize the common rejoin route.

```asm
; Source    M   X   Instruction       Interpretation
07:BD26   8   8   LDX $03
07:BD28   8   8   BNE $07:BD3B      ; Skip initialization once the phase is nonzero.
07:BD2A   8   8   INC $03           ; Mark the initialization complete.
07:BD2C   8   8   LDA #$80
07:BD2E   8   8   TRB $3A           ; Clear separation.
07:BD30   8   8   LDA #$01
07:BD32   8   8   TSB $3A           ; Set the next-special override. The jump path also set it before entering this handler.
07:BD34   8   8   LDA #$0B
07:BD36   8   8   JSL $08C690       ; Start script $0B.
07:BD3A   8   8   RTS
```

### 07:BD3B

Hand control to the rise route.

```asm
; Source    M   X   Instruction       Interpretation
07:BD3B   8   8   LDA $0F
07:BD3D   8   8   BPL $07:BD45      ; Wait for the script terminal flag.
07:BD3F   8   8   LDA #$06
07:BD41   8   8   STA $02           ; Select rise route $06.
07:BD43   8   8   STZ $03           ; Start at its first phase.
07:BD45   8   8   JSL $08C673       ; Advance the script even on the transition visit.
07:BD49   8   8   RTS
```

### 07:C090

Return the referenced shell floor flag in Z.

```asm
; Source    M   X   Instruction       Interpretation
07:C090   8   8   REP #$10
07:C092   8  16   LDX $1F56         ; Use a 16-bit index for the slot address.
07:C095   8  16   LDA $002B,X       ; Read its terrain flags.
07:C098   8  16   BIT #$04          ; Z clear means floor bit 2 is present.
07:C09A   8  16   SEP #$10          ; Shrink the index without changing Z.
07:C09C   8   8   RTS
```

### 07:BFE4

Check the asymmetric integer capture window.

```asm
; Source    M   X   Instruction       Interpretation
07:BFE4   8   8   REP #$30
07:BFE6  16  16   LDX $1F56         ; Read the shell reference.
07:BFE9  16  16   LDA $0005,X
07:BFEC  16  16   SEC
07:BFED  16  16   SBC $05           ; Subtract body X from shell X in 16 bits.
07:BFEF  16  16   CLC
07:BFF0  16  16   ADC #$0010        ; Bias by 16 modulo 65536.
07:BFF3  16  16   CMP #$0020        ; Carry clear means unsigned result below 32, equivalent to delta in [-16,+15].
07:BFF6  16  16   SEP #$30          ; Width restoration preserves carry.
07:BFF8   8   8   RTS
```

### 07:BFF9

Clear the referenced shell header and state bytes.

```asm
; Source    M   X   Instruction       Interpretation
07:BFF9   8   8   REP #$30
07:BFFB  16  16   LDX $1F56         ; Read the existing slot reference.
07:BFFE  16  16   STZ $0000,X       ; Clear status and primary state together.
07:C001  16  16   STZ $0002,X       ; Clear movement state and kick phase together. $1F56 itself remains unchanged here.
07:C004  16  16   SEP #$30
07:C006   8   8   RTS
```

### 02:DC2D

Dispatch shell primary state.

```asm
; Source    M   X   Instruction       Interpretation
02:DC2D   8   8   LDX $01           ; Read the even state byte after the bank-zero trampoline.
02:DC2F   8   8   JMP ($DC32,X)     ; Select setup, active processing or retirement.
```

### 02:DC38

Initialize shell speed, contact and script.

```asm
; Source    M   X   Instruction       Interpretation
02:DC38   8   8   LDA #$02
02:DC3A   8   8   STA $01           ; Activate the shell for the next scan.
02:DC3C   8   8   STA $2F           ; Set initial terrain mode to 2.
02:DC3E   8   8   STA $27
02:DC40   8   8   LDA #$04
02:DC42   8   8   STA $12
02:DC44   8   8   STZ $28
02:DC46   8   8   STZ $30
02:DC48   8   8   REP #$20
02:DC4A  16   8   LDA #$FC00
02:DC4D  16   8   BIT $10           ; With the accumulator wide, bit 6 of +$11 feeds V.
02:DC4F  16   8   BVS $02:DC54      ; Set facing bit chooses -$0400, opposite the body launch.
02:DC51  16   8   LDA #$0400
02:DC54  16   8   STA $1A           ; Write the signed horizontal speed.
02:DC56  16   8   LDA #$0040
02:DC59  16   8   STA $1E           ; Write acceleration word $0040, clearing its high byte.
02:DC5B  16   8   LDA #$DF17
02:DC5E  16   8   STA $20           ; Point at the ordinary shell descriptor.
02:DC60  16   8   SEP #$20
02:DC62   8   8   STZ $26
02:DC64   8   8   STZ $2B           ; Clear prior contact flags.
02:DC66   8   8   STZ $39           ; Allow an immediate kick test on the first active visit.
02:DC68   8   8   LDA #$2E
02:DC6A   8   8   STA $16
02:DC6C   8   8   LDA #$14
02:DC6E   8   8   JSL $08C690       ; Select script $14 in group $2E.
02:DC72   8   8   JML $00D859       ; Finish setup without executing the active motion pass.
```

### 02:DC76

Run movement, conditionally process the player, then resolve weapons and terrain.

```asm
; Source    M   X   Instruction       Interpretation
02:DC76   8   8   LDX $02
02:DC78   8   8   JSR ($DCA2,X)     ; Call one of four handlers selected by +$02.
02:DC7B   8   8   LDA $09FF
02:DC7E   8   8   AND #$7F
02:DC80   8   8   BEQ $02:DC96      ; Zero player HP skips interaction, including the kick cooldown decrement.
02:DC82   8   8   LDA $1F36
02:DC85   8   8   BNE $02:DC96      ; A nonzero $1F36 also skips the entire player block.
02:DC87   8   8   LDA #$80
02:DC89   8   8   STA $2C           ; Prime +$2C with $80 before contact.
02:DC8B   8   8   JSL $08CC7F       ; Apply player displacement first.
02:DC8F   8   8   JSL $08D651       ; Resolve player contact flags before trying a kick.
02:DC93   8   8   JSR $DD65         ; Cooldown and kick test both live inside these gates.
02:DC96   8   8   JSL $08D79A       ; Both bypasses rejoin at the weapon pass.
02:DC9A   8   8   JSL $08CD5E       ; Refresh terrain flags for the next movement visit.
02:DC9E   8   8   JML $00D859       ; Tail-call the common finalizer.
```

### 02:DCAA

Slide until the first side impact.

```asm
; Source    M   X   Instruction       Interpretation
02:DCAA   8   8   LDA $2B
02:DCAC   8   8   BIT #$03
02:DCAE   8   8   BEQ $02:DCD9      ; No prior side contact goes directly to horizontal movement.
02:DCB0   8   8   LDA #$02
02:DCB2   8   8   STA $02           ; Select bounce state $02.
02:DCB4   8   8   LDA #$73
02:DCB6   8   8   JSL $00851E       ; Request command $73.
02:DCBA   8   8   LDA #$03
02:DCBC   8   8   STA $38           ; Set the floor impact counter to three.
02:DCBE   8   8   LDA #$1E
02:DCC0   8   8   JSL $08DF87       ; Request shake with argument $1E.
02:DCC4   8   8   REP #$20
02:DCC6  16   8   LDA #$FF00
02:DCC9  16   8   BIT $1A
02:DCCB  16   8   BPL $02:DCD0      ; Choose -$0100 when incoming horizontal speed is nonnegative.
02:DCCD  16   8   LDA #$0100
02:DCD0  16   8   STA $1A           ; Store the reversed unit speed.
02:DCD2  16   8   LDA #$0400
02:DCD5  16   8   STA $1C           ; Prime upward speed $0400.
02:DCD7  16   8   SEP #$20
02:DCD9   8   8   JSL $00D9E3       ; Only X advances on this release visit.
02:DCDD   8   8   RTS               ; The rest state points directly to this RTS and still executes the caller's contact passes.
```

### 02:DCDE

Check floor before walls on a bounce visit.

```asm
; Source    M   X   Instruction       Interpretation
02:DCDE   8   8   LDA $2B
02:DCE0   8   8   BIT #$04
02:DCE2   8   8   BEQ $02:DD0D      ; Without floor bit 2, go directly to the side test.
02:DCE4   8   8   LDA #$73
02:DCE6   8   8   JSL $00851E       ; Request command $73 on floor contact.
02:DCEA   8   8   LDA #$15
02:DCEC   8   8   JSL $08C690       ; Switch to script $15.
02:DCF0   8   8   DEC $38           ; Consume one of three contacts.
02:DCF2   8   8   BNE $02:DCF9      ; A remaining count goes to rebound math.
02:DCF4   8   8   LDA #$04
02:DCF6   8   8   STA $02           ; Select rest on the third contact.
02:DCF8   8   8   RTS               ; Skip side response and integration on this contact.
```

### 02:DCF9

Compute the rebound and reverse at either side.

```asm
; Source    M   X   Instruction       Interpretation
02:DCF9   8   8   REP #$21          ; Widen A and clear carry for the later addition.
02:DCFB  16   8   LDA $1C
02:DCFD  16   8   EOR #$FFFF
02:DD00  16   8   INC A
02:DD01  16   8   ADC #$FE00        ; Add -$0200 to the two's complement of previous upward speed.
02:DD04  16   8   BPL $02:DD09      ; Keep zero as well as positive results. Negative results become $0100.
02:DD06  16   8   LDA #$0100
02:DD09  16   8   STA $1C           ; Store the rebound before acceleration.
02:DD0B  16   8   SEP #$20
02:DD0D   8   8   LDA $2B
02:DD0F   8   8   BIT #$03
02:DD11   8   8   BEQ $02:DD25      ; No side contact skips reversal.
02:DD13   8   8   LDA #$73
02:DD15   8   8   JSL $00851E       ; A simultaneous side contact can request another $73.
02:DD19   8   8   REP #$20
02:DD1B  16   8   LDA $1A
02:DD1D  16   8   EOR #$FFFF
02:DD20  16   8   INC A
02:DD21  16   8   STA $1A           ; Negate horizontal speed.
02:DD23  16   8   SEP #$20
02:DD25   8   8   JSL $00D919       ; Apply acceleration and movement.
02:DD29   8   8   JMP $DD5C         ; Apply the post-motion high-byte clamp.
```

### 02:DD2C

Apply the kick once, then reuse the bounce routine.

```asm
; Source    M   X   Instruction       Interpretation
02:DD2C   8   8   LDX $03
02:DD2E   8   8   BNE $02:DCDE      ; A nonzero kick phase branches to bounce without changing movement state $06.
02:DD30   8   8   INC $03           ; Latch launch completion before writing the two velocities.
02:DD32   8   8   REP #$20
02:DD34  16   8   LDA #$0200
02:DD37  16   8   BIT $36           ; Bit 6 of saved facing +$37 sets V in wide BIT.
02:DD39  16   8   BVS $02:DD3E      ; Set bit keeps +$0200, clear bit selects -$0200.
02:DD3B  16   8   LDA #$FE00
02:DD3E  16   8   STA $1A           ; Store horizontal speed from facing, independent of incoming player speed sign.
02:DD40  16   8   LDA #$0600
02:DD43  16   8   STA $1C           ; Set upward speed $0600.
02:DD45  16   8   SEP #$20
02:DD47   8   8   LDA #$73
02:DD49   8   8   JSL $00851E       ; Request command $73.
02:DD4D   8   8   LDA #$03
02:DD4F   8   8   STA $38           ; Reset the floor contact budget.
02:DD51   8   8   LDA #$14
02:DD53   8   8   JSL $08C690       ; Restore script $14.
02:DD57   8   8   RTS               ; No integration on the launch visit.
```

### 02:DD58

Retire a shell through the shared projectile cleanup.

```asm
; Source    M   X   Instruction       Interpretation
02:DD58   8   8   JML $00DB67       ; Primary state $04 jumps to cleanup, distinct from body-side slot clearing.
```

### 02:DD5C

Limit downward speed using only the high byte.

```asm
; Source    M   X   Instruction       Interpretation
02:DD5C   8   8   LDA #$FB
02:DD5E   8   8   CMP $1D           ; Compare $FB to the high byte of upward velocity.
02:DD60   8   8   BMI $02:DD64      ; Skip the write if the 8-bit subtraction sets N.
02:DD62   8   8   STA $1D           ; Write only the high byte. The fractional byte at +$1C survives.
02:DD64   8   8   RTS
```

### 02:DD65

Advance cooldown on eligible interaction visits.

```asm
; Source    M   X   Instruction       Interpretation
02:DD65   8   8   LDA $39
02:DD67   8   8   BEQ $02:DD6C      ; At zero, evaluate the alternate contact box.
02:DD69   8   8   DEC $39           ; Otherwise decrement and return even if the result is zero.
02:DD6B   8   8   RTS
```

### 02:DD6C

Swap in the kick box, check signed speed and remember player facing.

```asm
; Source    M   X   Instruction       Interpretation
02:DD6C   8   8   REP #$10
02:DD6E   8  16   LDX #$DF21
02:DD71   8  16   STX $20           ; Use $DF21 instead of the usual $DF17 for this test.
02:DD73   8  16   LDX #$09D8
02:DD76   8  16   JSL $08D865       ; Compare with the player record at $09D8.
02:DD7A   8  16   BCC $02:DD97      ; A miss restores the regular descriptor.
02:DD7C   8  16   LDA $09F3         ; Read only the high byte of player horizontal speed.
02:DD7F   8  16   CLC
02:DD80   8  16   ADC #$02
02:DD82   8  16   CMP #$04
02:DD84   8  16   BCC $02:DD97      ; Unsigned (high + 2) mod 256 below four rejects signed high bytes -2 through +1.
02:DD86   8  16   LDA #$06
02:DD88   8  16   STA $02           ; Queue movement state $06 after movement already ran this visit.
02:DD8A   8  16   STZ $03           ; Arm its first-visit launch.
02:DD8C   8  16   LDA #$1E
02:DD8E   8  16   STA $39           ; Set a 30-visit cooldown.
02:DD90   8  16   LDA $09E9
02:DD93   8  16   AND #$40
02:DD95   8  16   STA $37           ; Save only player facing bit 6.
02:DD97   8  16   LDX #$DF17
02:DD9A   8  16   STX $20           ; Restore the ordinary descriptor on success or failure.
02:DD9C   8  16   SEP #$10          ; Restore 8-bit indices.
02:DD9E   8   8   RTS
```

### 07:B7DF

Select an ascent phase.

```asm
; Source    M   X   Instruction       Interpretation
07:B7DF   8   8   LDX $03
07:B7E1   8   8   JMP ($B7E4,X)     ; The fourth word targets the route decision.
```

### 07:B84B

Choose slow time or dive at the end of ascent.

```asm
; Source    M   X   Instruction       Interpretation
07:B84B   8   8   DEC $33
07:B84D   8   8   BNE $07:B86F      ; Continue motion until the byte countdown expires.
07:B84F   8   8   LDA $3A
07:B851   8   8   LSR A
07:B852   8   8   BCS $07:B860      ; The recovery override in bit 0 bypasses both remaining tests.
07:B854   8   8   LDX #$08          ; Default combat route is dive.
07:B856   8   8   LDA $0C           ; Only the low counter byte is loaded. Counts 512 and 256 also pass the zero test.
07:B858   8   8   BNE $07:B862      ; A nonzero low byte keeps the dive route.
07:B85A   8   8   LDA $27
07:B85C   8   8   CMP #$0A
07:B85E   8   8   BCS $07:B862      ; Boss HP of ten or greater also keeps dive.
07:B860   8   8   LDX #$10          ; Select slow-time route $10.
07:B862   8   8   STX $02           ; Commit the route.
07:B864   8   8   STZ $03           ; Reset its phase.
07:B866   8   8   REP #$20
07:B868  16   8   LDA #$0001
07:B86B  16   8   STA $3E           ; Initialize the two-byte rotation value to one.
07:B86D  16   8   SEP #$20
07:B86F   8   8   JSL $00DA02       ; Continue vertical movement on the transition visit.
07:B873   8   8   LDA #$80
07:B875   8   8   TSB $17
07:B877   8   8   JSL $08C9B8       ; Request pose graphics through the shared VRAM upload path when bit 7 of +$17 is set.
07:B87B   8   8   JMP $C021         ; Finish through the trail routine.
```

### 07:BAB0

Dispatch the six phases of the special.

```asm
; Source    M   X   Instruction       Interpretation
07:BAB0   8   8   LDX $03
07:BAB2   8   8   JMP ($BAB5,X)     ; Use byte offsets $00 through $0A, in steps of two.
```

### 07:BAC1

Ramp rotation and consume the recovery override.

```asm
; Source    M   X   Instruction       Interpretation
07:BAC1   8   8   REP #$21          ; Clear carry and widen A.
07:BAC3  16   8   LDA $3E
07:BAC5  16   8   ADC #$0002
07:BAC8  16   8   STA $3E           ; Add two to the word at +$3E.
07:BACA  16   8   CMP #$0040
07:BACD  16   8   SEP #$20
07:BACF   8   8   BCC $07:BAEA      ; Continue rotating below the unsigned threshold $0040.
07:BAD1   8   8   LDA #$04
07:BAD3   8   8   STA $03           ; Select the hold phase.
07:BAD5   8   8   LDA #$01
07:BAD7   8   8   TRB $3A           ; Clear the one-shot override in bit 0.
07:BAD9   8   8   LDA #$40
07:BADB   8   8   STA $3E           ; Write $40 into +$3E.
07:BADD   8   8   STA $3F           ; Write $40 separately into +$3F.
07:BADF   8   8   JSL $08CB42       ; Sample a random byte.
07:BAE3   8   8   AND #$3F
07:BAE5   8   8   CLC
07:BAE6   8   8   ADC #$3C
07:BAE8   8   8   STA $33           ; Store (random & 63) + 60, a countdown of 60 through 123.
07:BAEA   8   8   JMP $BDC6         ; Tail-call one rotation pass.
```

### 07:BAED

Run three rotation passes on the final hold visit.

```asm
; Source    M   X   Instruction       Interpretation
07:BAED   8   8   DEC $33
07:BAEF   8   8   BNE $07:BAFF      ; A remaining count jumps directly to the final pass.
07:BAF1   8   8   LDA #$06
07:BAF3   8   8   STA $03           ; Move to phase $06.
07:BAF5   8   8   STZ $3B           ; Clear the two-byte angle with consecutive byte stores.
07:BAF7   8   8   STZ $3C
07:BAF9   8   8   JSR $BDC6         ; First pass on expiration.
07:BAFC   8   8   JSR $BDC6         ; Second pass on expiration.
07:BAFF   8   8   JMP $BDC6         ; Common last pass.
```

### 07:BB02

Expose the body again.

```asm
; Source    M   X   Instruction       Interpretation
07:BB02   8   8   LDA #$08
07:BB04   8   8   STA $03           ; Select phase $08.
07:BB06   8   8   LDA #$40
07:BB08   8   8   TRB $3A           ; Clear sheltered bit 6.
07:BB0A   8   8   JSR $BE83         ; Restore the body descriptor.
07:BB0D   8   8   LDA #$09
07:BB0F   8   8   JSL $08C690       ; Select script $09.
07:BB13   8   8   RTS
```

### 07:BB14

Wait for the roar transition.

```asm
; Source    M   X   Instruction       Interpretation
07:BB14   8   8   LDA $0F
07:BB16   8   8   BPL $07:BB28      ; Until the terminal bit, continue the current script.
07:BB18   8   8   LDA #$0A
07:BB1A   8   8   STA $03           ; Select release phase $0A.
07:BB1C   8   8   LDA #$70
07:BB1E   8   8   JSL $00851E       ; Request command $70.
07:BB22   8   8   LDA #$04
07:BB24   8   8   JSL $08C690       ; Switch to script $04.
07:BB28   8   8   JSL $08C673       ; Advance the script.
07:BB2C   8   8   RTS
```

### 07:BB2D

Start slow time before requesting the separate effect.

```asm
; Source    M   X   Instruction       Interpretation
07:BB2D   8   8   LDA $0F
07:BB2F   8   8   BPL $07:BB48      ; Wait for script completion.
07:BB31   8   8   REP #$20
07:BB33  16   8   LDA #$0258
07:BB36  16   8   STA $0C           ; Store the full 600-count duration.
07:BB38  16   8   STZ $1C           ; Zero vertical speed.
07:BB3A  16   8   SEP #$20
07:BB3C   8   8   LDA #$44
07:BB3E   8   8   JSL $008549       ; Request centered command $44.
07:BB42   8   8   JSR $BF57         ; Try to allocate the effect. Failure does not undo the counter write.
07:BB45   8   8   JMP $BE9B         ; Select idle or falling through the floor branch.
```

### 07:BB48

Continue the release animation while waiting.

```asm
; Source    M   X   Instruction       Interpretation
07:BB48   8   8   JSL $08C673       ; Advance the script without arming the timer.
07:BB4C   8   8   RTS
```

### 07:BF57

Request the screen effect slot.

```asm
; Source    M   X   Instruction       Interpretation
07:BF57   8   8   JSL $00DB1C       ; The same allocator as the shell returns a wide X register.
```

### 07:BF5B

Initialize projectile $0C if allocation succeeded.

```asm
; Source    M   X   Instruction       Interpretation
07:BF5B   8  16   BNE $07:BF65      ; Z clear skips the slot writes.
07:BF5D   8  16   INC $0000,X       ; Activate the slot.
07:BF60   8  16   LDA #$0C
07:BF62   8  16   STA $000A,X       ; Store effect ID $0C.
07:BF65   8  16   SEP #$10          ; Restore byte indices.
07:BF67   8   8   RTS
```

### 07:B62C

Distinguish lethal contact from the normal timer path.

```asm
; Source    M   X   Instruction       Interpretation
07:B62C   8   8   JSL $08D752       ; Resolve the player contact pass.
07:B630   8   8   JSL $08D79A       ; Resolve weapon contact.
07:B634   8   8   BEQ $07:B68D      ; Zero result takes the regular combat tail.
07:B636   8   8   BPL $07:B666      ; Positive result takes the hurt path.
07:B638   8   8   LDA $7F832E
07:B63C   8   8   AND #$3F
07:B63E   8   8   ORA $1F2D
07:B641   8   8   STA $11           ; Refresh the actor flags.
07:B643   8   8   STZ $1F24         ; Clear the player hold byte only. This is a byte store.
07:B646   8   8   LDA #$04
07:B648   8   8   STA $01           ; Enter defeat.
07:B64A   8   8   STZ $02
07:B64C   8   8   STZ $03
07:B64E   8   8   STZ $33
07:B650   8   8   STA $1F1D         ; Write the room transition byte.
07:B653   8   8   LDA #$21
07:B655   8   8   JSL $00851E       ; Request command $21.
07:B659   8   8   LDA #$18
07:B65B   8   8   BIT $3A
07:B65D   8   8   BPL $07:B660      ; Choose the pose by the sign of the separation flags.
07:B65F   8   8   DEC A
07:B660   8   8   JSL $08C690       ; Start the defeat pose.
07:B664   8   8   BRA $07:B696      ; Branch past the timer call at $B693 directly to terrain.
```

### 07:B68D

Apply slow-time timing on the ordinary combat tail.

```asm
; Source    M   X   Instruction       Interpretation
07:B68D   8   8   JSR $BD97         ; Process push.
07:B690   8   8   JSR $BD72         ; Process flashing.
07:B693   8   8   JSR $BF19         ; Tick the timer here, including the ordinary update that arms it.
07:B696   8   8   JSL $08CD5E       ; The lethal path rejoins here, after the timer.
07:B69A   8   8   LDA $11
07:B69C   8   8   AND #$3F
07:B69E   8   8   ORA $39
07:B6A0   8   8   STA $11           ; Commit facing.
07:B6A2   8   8   JML $00D859       ; Tail-call the common finalizer.
```

### 07:BF19

Pulse before decrement and hold only on odd frames with a remaining count.

```asm
; Source    M   X   Instruction       Interpretation
07:BF19   8   8   LDA $09FF
07:BF1C   8   8   AND #$7F
07:BF1E   8   8   BNE $07:BF26      ; A living player preserves the incoming count.
07:BF20   8   8   LDA #$01
07:BF22   8   8   STA $0C           ; When HP is zero, force the word to one with this store and the next clear.
07:BF24   8   8   STZ $0D
07:BF26   8   8   REP #$20
07:BF28  16   8   LDA $0C           ; Read both bytes of the timer.
07:BF2A  16   8   BEQ $07:BF54      ; A count already at zero skips all gate writes and returns through $BF54.
07:BF2C  16   8   AND #$003F
07:BF2F  16   8   BNE $07:BF38      ; Skip the pulse unless the old count is divisible by 64.
07:BF31  16   8   LDA #$0045
07:BF34  16   8   JSL $008549       ; Queue centered command $45. The helper saves and restores processor status.
07:BF38  16   8   DEC $0C           ; Decrement the full word. A fresh 600 becomes 599.
07:BF3A  16   8   SEP #$20
07:BF3C   8   8   BEQ $07:BF4E      ; Z from DEC survives SEP. A newly expired count clears both gates.
07:BF3E   8   8   LDA $09CC
07:BF41   8   8   AND #$01
07:BF43   8   8   BEQ $07:BF4E      ; Even frame also clears both gates.
07:BF45   8   8   LDA #$01
07:BF47   8   8   STA $1F24         ; On an odd frame with time left, write one to the player hold.
07:BF4A   8   8   STA $1F25         ; Write one to the player weapon hold.
07:BF4D   8   8   RTS
```

### 07:BF4E

Release both gates on expiry or an even active visit.

```asm
; Source    M   X   Instruction       Interpretation
07:BF4E   8   8   STZ $1F24         ; Clear the player hold.
07:BF51   8   8   STZ $1F25         ; Clear the weapon hold.
```

### 07:BF54

Restore byte mode on both exit paths.

```asm
; Source    M   X   Instruction       Interpretation
07:BF54  16   8   SEP #$20          ; The zero-entry branch arrives with wide A. Fallthrough from $BF51 already has byte A. SEP uses a fixed-width operand either way.
07:BF56   8   8   RTS
```

## Sources

- `docs/bosses/review/X2-CrystalSnail.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailShellControl.cs`
- `XSharp.Tests/X2CrystalSnailShellTests.cs`

## Open questions

- Static decoding only. No movie, emulator or room-state trace verifies frame order, missed allocations or retained hold bytes on defeat.
- $07:BFA1 skips the $1F56 store when the slot pool is full. Whether the fight can actually exhaust that pool, or later logic repairs the reference, is unresolved.
- The managed shell decrements cooldown unconditionally during active Advance calls. Check host call scheduling against the native HP and $1F36 gates before treating this as a runtime discrepancy.
- The screen effect slot is separate from the boss countdown. Its rendering and lifetime, global cleanup of the weapon hold and inputs to $1F36 are outside this review.
