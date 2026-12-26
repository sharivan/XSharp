# X3 — Volt Kurageil missiles, spiral volleys and lower-port return

The X3 USA projectile directory maps $1A to three behaviors. It is a separate pool with no direct stage placement. Event type three ID $4A occurs at stage $0B index 87, parameter zero, X 4384 and Y 384. Its port controllers allocate these shots. The missile steers for 112 movement updates, the spiral waits 48 calls before flight, and the returning shot retraces its outbound integration count before drifting for 40 more calls. The program-bank $80 directory mirrors bank $00. Ordinary ROM data references use DBR $06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile $1A | +$01 | 1 | Main mode. Four retires on the next dispatch. | `08:CC01`, `08:CC15`, `08:CD02`, `08:CD78`, `08:CDDC`, `08:CE5E` |
| Projectile $1A | +$02 | 1 | Behavior byte and removal discriminator. Zero requests the extra impact effect. | `08:CC5E`, `08:CC6D`, `08:CCBD`, `08:CCF8`, `08:CD0D`, `08:CDDE` |
| Projectile $1A | +$03 | 1 | Even nested phase for spiral and return. Cleared on setup and at final drift completion. | `08:CC17`, `08:CD7D`, `08:CDE5`, `08:CE32`, `08:CE62` |
| Projectile $1A | +$0A | 1 | Projectile ID written by three port constructors and read by the projectile scan. | `80:DCB9`, `3C:BCC5`, `3C:BD01`, `3C:BD64` |
| Projectile $1A | +$0B | 1 | Initial subtype. Zero is missile, two is spiral and four is returning. | `08:CC21`, `3C:BCD7`, `3C:BD15`, `3C:BD73` |
| Projectile $1A | +$1A | 2 | Signed horizontal velocity added to X in units of 1/256 pixel. | `02:D793`, `08:CCAA`, `08:CE17`, `08:CE4E` |
| Projectile $1A | +$1C | 2 | Signed vertical velocity subtracted from Y in units of 1/256 pixel. | `02:D7A9`, `08:CCB0`, `08:CE1F`, `08:CE53` |
| Projectile $1A | +$20 | 2 | Data bank $06 bounds pointer. The three records start ten bytes apart. | `08:CC50`, `08:CC82`, `08:CCB7` |
| Projectile $1A | +$26 | 1 | Contact damage of four, eight or six in subtype order. | `08:CC2F`, `08:CC65`, `08:CC93` |
| Projectile $1A | +$27 | 1 | HP. Missile writes one and returning writes six. No corresponding local spiral write. | `08:CC33`, `08:CC95` |
| Projectile $1A | +$2B | 1 | Terrain flags. Missile masks off bit seven, returning checks the entire byte. | `08:CD1E`, `08:CE07` |
| Projectile $1A | +$34 | 1 | Current sector for missile or rotating sector for spiral. | `3C:BD27`, `08:CD47`, `08:CDBA`, `08:CE71` |
| Projectile $1A | +$35 | 1 | Missile steering duration, spiral arming delay and revolution counter, or lower drift duration. | `08:CC5C`, `08:CC69`, `08:CD92`, `08:CE3C` |
| Projectile $1A | +$36 | 2 | Starting X on the spiral. On the returning path this counts outward integrations including impact, then counts down during retracing. | `08:CC7D`, `08:CEB3`, `08:CCB2`, `08:CE23`, `08:CE2A` |
| Projectile $1A | +$39 | 1 | Spiral countdown before the next turn. | `08:CD96`, `08:CDB1`, `08:CDD3` |
| Projectile $1A | +$3A | 1 | Missile launch number or spiral straight heading. | `3C:BCDC`, `08:CE6B`, `08:CD9E`, `08:CEC8` |
| Projectile $1A | +$3B | 1 | Odd number of calls per spiral turn, increasing by two per revolution up to 127. | `08:CD98`, `08:CDCF`, `08:CDD1` |
| Projectile $1A | +$3E | 2 | Address of the firing port. Active checks inspect its status and main mode without checking type. | `3C:BCEC`, `3C:BD4F`, `3C:BDA5`, `08:CCE4` |
| WRAM $7F | $CD91 | 1 | One aim sector shared by the three spirals and sampled at arming. | `3C:BAC2`, `08:CD9A` |
| WRAM $7F | $CD96 | 1 | Lower port completion. Successful creation clears it. Final drift writes one. | `3C:BB97`, `3C:BDAC`, `08:CE66` |
| ROM data bank $06 | $C940 | 24 | Six pairs of signed X and Y offsets ordered in two groups of three. The corresponding sectors start at $C958. | `3C:BD3F`, `3C:BD48`, `3C:BD24` |
| ROM data bank $06 | $E18E | 128 | Thirty-two pairs of signed velocity words, four bytes per sector. | `08:CCA6`, `08:CCAC`, `08:CD4E`, `08:CE78`, `08:CE8D`, `08:CECF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F90C` | `BB F9` | `80` | `80:F9BB` | `80:DCBD` | Projectile $1A in the eight-slot $1318 pool. |
| `80:F9BC` | `01 CC 08` | encoded | `08:CC01` | `80:F9BB` | Volt Kurageil projectile controller. |
| `08:CC07` | `13 CC` | `08` | `08:CC13` | `08:CC03` | Initialize by subtype. |
| `08:CC09` | `E2 CC` | `08` | `08:CCE2` | `08:CC03` | Validate the port before updating. |
| `08:CC0B` | `0D CD` | `08` | `08:CD0D` | `08:CC03` | Retire the projectile. |
| `08:CC0D` | `C0 CC` | `08` | `08:CCC0` | `08:CC03` | Check special status and delay. |
| `08:CC0F` | `D7 CC` | `08` | `08:CCD7` | `08:CC03` | Resume active mode. |
| `08:CC11` | `DD CC` | `08` | `08:CCDD` | `08:CC03` | Delegate special processing. |
| `08:CC27` | `2D CC` | `08` | `08:CC2D` | `08:CC23` | Homing missile. |
| `08:CC29` | `63 CC` | `08` | `08:CC63` | `08:CC23` | Spiral shot. |
| `08:CC2B` | `87 CC` | `08` | `08:CC87` | `08:CC23` | Returning shot. |
| `08:CD07` | `1A CD` | `08` | `08:CD1A` | `08:CCFA` | Homing update. |
| `08:CD09` | `7D CD` | `08` | `08:CD7D` | `08:CCFA` | Spiral update. |
| `08:CD0B` | `E1 CD` | `08` | `08:CDE1` | `08:CCFA` | Returning update. |
| `08:CD83` | `87 CD` | `08` | `08:CD87` | `08:CD7F` | Delay then arm. |
| `08:CD85` | `A5 CD` | `08` | `08:CDA5` | `08:CD7F` | Combine straight and rotating motion. |
| `08:CDFD` | `03 CE` | `08` | `08:CE03` | `08:CDE7` | Outbound until terrain contact. |
| `08:CDFF` | `28 CE` | `08` | `08:CE28` | `08:CDE7` | Retrace the counted steps. |
| `08:CE01` | `58 CE` | `08` | `08:CE58` | `08:CDE7` | Drift and release the waiting port. |
| `3C:BA28` | `B8 BC` | `3C` | `3C:BCB8` | `3C:BA27` | Try one missile. |
| `3C:BAC9` | `F4 BC` | `3C` | `3C:BCF4` | `3C:BAC8` | Try spiral zero. |
| `3C:BACE` | `F4 BC` | `3C` | `3C:BCF4` | `3C:BACD` | Try spiral one. |
| `3C:BAD3` | `F4 BC` | `3C` | `3C:BCF4` | `3C:BAD2` | Try spiral two. |
| `3C:BB81` | `57 BD` | `3C` | `3C:BD57` | `3C:BB80` | Request the lower shot. |
| `08:CC55` | `6B CE` | `08` | `08:CE6B` | `08:CC54` | Missile velocity. |
| `08:CC58` | `A3 CE` | `08` | `08:CEA3` | `08:CC57` | Missile script. |
| `08:CD8E` | `85 CE` | `08` | `08:CE85` | `08:CD8D` | Initial half-vector. |
| `08:CDA6` | `AE CE` | `08` | `08:CEAE` | `08:CDA5` | Travel limit. |
| `08:CDAB` | `C8 CE` | `08` | `08:CEC8` | `08:CDAA` | Straight motion. |
| `08:CDBD` | `85 CE` | `08` | `08:CE85` | `08:CDBC` | Next half-vector. |
| `3C:B61B` | `B5 B7` | `3C` | `3C:B7B5` | `3C:B611` | Upper port one. |
| `3C:B61D` | `E7 B7` | `3C` | `3C:B7E7` | `3C:B611` | Upper port two. |
| `3C:B621` | `4D B8` | `3C` | `3C:B84D` | `3C:B611` | Lower port four. |
| `3C:B623` | `7B B8` | `3C` | `3C:B87B` | `3C:B611` | Lower port five. |
| `08:CC76` | `67 B9 04` | encoded | `04:B967` | `08:CC75` | Initialize the selected script. |
| `08:CC8A` | `67 B9 04` | encoded | `04:B967` | `08:CC89` | Initialize the selected script. |
| `08:CC9E` | `08 D3 04` | encoded | `04:D308` | `08:CC9D` | Compute aim toward player. |
| `08:CCC9` | `8A D5 02` | encoded | `02:D58A` | `08:CCC8` | Check the extended camera window. |
| `08:CCD3` | `3F DB 02` | encoded | `02:DB3F` | `08:CCD2` | Run shared status handling. |
| `08:CCDE` | `F6 DD 02` | encoded | `02:DDF6` | `08:CCDD` | Apply special processing. |
| `08:CCF5` | `36 D6 02` | encoded | `02:D636` | `08:CCF4` | Submit current position. |
| `08:CD12` | `E0 D6 04` | encoded | `04:D6E0` | `08:CD11` | Request impact effect. |
| `08:CD16` | `33 D9 02` | encoded | `02:D933` | `08:CD15` | Retire projectile. |
| `08:CD1B` | `F7 C0 04` | encoded | `04:C0F7` | `08:CD1A` | Resolve terrain. |
| `08:CD25` | `8E D7 02` | encoded | `02:D78E` | `08:CD24` | Integrate signed movement. |
| `08:CD34` | `08 D3 04` | encoded | `04:D308` | `08:CD33` | Compute aim toward player. |
| `08:CD44` | `1F E1 02` | encoded | `02:E11F` | `08:CD43` | Step one sector. |
| `08:CD64` | `67 B9 04` | encoded | `04:B967` | `08:CD63` | Initialize the selected script. |
| `08:CD6A` | `74 CB 04` | encoded | `04:CB74` | `08:CD69` | Scan weapons. |
| `08:CD70` | `31 CB 04` | encoded | `04:CB31` | `08:CD6F` | Test player contact. |
| `08:CDAE` | `8E D7 02` | encoded | `02:D78E` | `08:CDAD` | Integrate signed movement. |
| `08:CDD6` | `31 CB 04` | encoded | `04:CB31` | `08:CDD5` | Test player contact. |
| `08:CDE2` | `8E D7 02` | encoded | `02:D78E` | `08:CDE1` | Integrate signed movement. |
| `08:CDEB` | `31 CB 04` | encoded | `04:CB31` | `08:CDEA` | Test player contact. |
| `08:CDEF` | `74 CB 04` | encoded | `04:CB74` | `08:CDEE` | Scan weapons. |
| `08:CDF9` | `4A B9 04` | encoded | `04:B94A` | `08:CDF8` | Advance the script. |
| `08:CE04` | `F7 C0 04` | encoded | `04:C0F7` | `08:CE03` | Resolve terrain. |
| `08:CE37` | `67 B9 04` | encoded | `04:B967` | `08:CE36` | Initialize the selected script. |
| `08:CEAA` | `67 B9 04` | encoded | `04:B967` | `08:CEA9` | Initialize the selected script. |
| `08:CEDC` | `8E D7 02` | encoded | `02:D78E` | `08:CEDB` | Integrate signed movement. |
| `3C:B9FF` | `67 B9 04` | encoded | `04:B967` | `3C:B9FE` | Initialize the selected script. |
| `3C:BA0F` | `67 B9 04` | encoded | `04:B967` | `3C:BA0E` | Initialize the selected script. |
| `3C:BA1B` | `4A B9 04` | encoded | `04:B94A` | `3C:BA1A` | Advance the script. |
| `3C:BA1F` | `36 D6 02` | encoded | `02:D636` | `3C:BA1E` | Submit current position. |
| `3C:BA2D` | `2B 80 01` | encoded | `01:802B` | `3C:BA2C` | Queue the command. |
| `3C:BA39` | `36 D6 02` | encoded | `02:D636` | `3C:BA38` | Submit current position. |
| `3C:BA46` | `36 D6 02` | encoded | `02:D636` | `3C:BA45` | Submit current position. |
| `3C:BA51` | `67 B9 04` | encoded | `04:B967` | `3C:BA50` | Initialize the selected script. |
| `3C:BA59` | `36 D6 02` | encoded | `02:D636` | `3C:BA58` | Submit current position. |
| `3C:BABF` | `08 D3 04` | encoded | `04:D308` | `3C:BABE` | Compute aim toward player. |
| `3C:BADC` | `2B 80 01` | encoded | `01:802B` | `3C:BADB` | Queue the command. |
| `3C:BAE2` | `67 B9 04` | encoded | `04:B967` | `3C:BAE1` | Initialize the selected script. |
| `3C:BAEA` | `4A B9 04` | encoded | `04:B94A` | `3C:BAE9` | Advance the script. |
| `3C:BAEE` | `36 D6 02` | encoded | `02:D636` | `3C:BAED` | Submit current position. |
| `3C:BB8A` | `36 D6 02` | encoded | `02:D636` | `3C:BB89` | Submit current position. |
| `3C:BB8F` | `4A B9 04` | encoded | `04:B94A` | `3C:BB8E` | Advance the script. |
| `3C:BB93` | `36 D6 02` | encoded | `02:D636` | `3C:BB92` | Submit current position. |
| `3C:BBAE` | `36 D6 02` | encoded | `02:D636` | `3C:BBAD` | Submit current position. |
| `3C:BCBB` | `DE D8 02` | encoded | `02:D8DE` | `3C:BCBA` | Probe the eight-slot projectile pool. |
| `3C:BCF7` | `DE D8 02` | encoded | `02:D8DE` | `3C:BCF6` | Probe the eight-slot projectile pool. |
| `3C:BD58` | `DE D8 02` | encoded | `02:D8DE` | `3C:BD57` | Probe the eight-slot projectile pool. |
| `3C:B7B6` | `5C E1 02` | encoded | `02:E15C` | `3C:B7B5` | Initialize actor defaults. |
| `3C:B7E8` | `5C E1 02` | encoded | `02:E15C` | `3C:B7E7` | Initialize actor defaults. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCA9

Dispatch an active projectile after saving the integer position.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20          ; The scan at $80:DC5F set byte A and indexes. Temporarily use word A.
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24
80:DCB3  16   8   SEP #$20          ; Restore byte A for flags and ID.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double $1A to $34.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; The program-bank word at $F8D8 plus $34 selects the bridge.
```

### 80:F9BB

Enter bank $08 and return to the projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:F9BB   8   8   JSL $08CC01       ; The operand supplies the bank explicitly.
80:F9BF   8   8   RTS               ; RTS returns to the scanner after its call to $DCA9.
```

### 08:CC01

Dispatch six main modes using an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
08:CC01   8   8   LDX $01
08:CC03   8   8   JSR ($CC07,X)     ; JSR reads a word from the current program bank.
08:CC06   8   8   RTL               ; Every local RTS returns here for the long return.
```

### 08:CC13

Initialize common mode and flags before selecting the variant.

```asm
; Source    M   X   Instruction       Interpretation
08:CC13   8   8   LDA #$02
08:CC15   8   8   STA $01           ; Enter main mode two.
08:CC17   8   8   STZ $03           ; Clear nested phase.
08:CC19   8   8   LDA #$02
08:CC1B   8   8   STA $12
08:CC1D   8   8   LDA $11
08:CC1F   8   8   STA $10           ; Copy attributes to +$10.
08:CC21   8   8   LDX $0B
08:CC23   8   8   JSR ($CC27,X)     ; The constructor writes even byte offsets zero, two and four.
08:CC26   8   8   RTS
```

### 08:CC2D

Offset the missile from its port and select its initial direction.

```asm
; Source    M   X   Instruction       Interpretation
08:CC2D   8   8   LDA #$04
08:CC2F   8   8   STA $26           ; Contact damage four.
08:CC31   8   8   LDA #$01
08:CC33   8   8   STA $27           ; One HP.
08:CC35   8   8   STZ $30
08:CC37   8   8   LDA $3A
08:CC39   8   8   ASL A             ; Double the launch index for signed word offsets.
08:CC3A   8   8   TAY
08:CC3B   8   8   REP #$20
08:CC3D  16   8   LDA $05
08:CC3F  16   8   CLC
08:CC40  16   8   ADC $D435,Y       ; Indexes zero through two add 12 pixels. Three through five subtract 12.
08:CC43  16   8   STA $05
08:CC45  16   8   LDA $08
08:CC47  16   8   CLC
08:CC48  16   8   ADC $D441,Y       ; For each group the vertical offsets are zero, minus five and minus ten.
08:CC4B  16   8   STA $08
08:CC4D  16   8   LDA #$D417
08:CC50  16   8   STA $20           ; Use the first bounds record.
08:CC52  16   8   SEP #$20
08:CC54   8   8   JSR $CE6B         ; Load direction and velocity.
08:CC57   8   8   JSR $CEA3         ; Select the matching script.
08:CC5A   8   8   LDA #$70
08:CC5C   8   8   STA $35           ; Allow steering for 112 motion calls.
08:CC5E   8   8   STZ $02           ; Select the missile update.
08:CC60   8   8   STZ $03
08:CC62   8   8   RTS
```

### 08:CC63

Initialize the spiral delay and origin.

```asm
; Source    M   X   Instruction       Interpretation
08:CC63   8   8   LDA #$08
08:CC65   8   8   STA $26           ; Contact damage eight.
08:CC67   8   8   LDA #$30
08:CC69   8   8   STA $35           ; Wait 48 updates.
08:CC6B   8   8   LDA #$02
08:CC6D   8   8   STA $02           ; Select spiral behavior.
08:CC6F   8   8   LDA #$01
08:CC71   8   8   STA $30           ; Set +$30 to one. No HP write occurs here.
08:CC73   8   8   LDA #$06
08:CC75   8   8   JSL $04B967       ; Start selector six.
08:CC79   8   8   REP #$20
08:CC7B  16   8   LDA $05
08:CC7D  16   8   STA $36           ; Remember the starting integer X for the travel limit.
08:CC7F  16   8   LDA #$D421
08:CC82  16   8   STA $20           ; Select the second bounds record.
08:CC84  16   8   SEP #$20
08:CC86   8   8   RTS
```

### 08:CC87

Aim the returning shot once and double both velocity words.

```asm
; Source    M   X   Instruction       Interpretation
08:CC87   8   8   LDA #$01
08:CC89   8   8   JSL $04B967       ; Start selector one.
08:CC8D   8   8   LDA #$0D
08:CC8F   8   8   STA $28           ; Use receiver $0D.
08:CC91   8   8   LDA #$06
08:CC93   8   8   STA $26
08:CC95   8   8   STA $27           ; Set contact damage and HP to six.
08:CC97   8   8   STZ $30
08:CC99   8   8   LDA #$40
08:CC9B   8   8   TSB $00           ; Set status bit six.
08:CC9D   8   8   JSL $04D308       ; Compute a sector from current position to the player.
08:CCA1   8   8   ASL A
08:CCA2   8   8   ASL A
08:CCA3   8   8   TAX               ; Four bytes per velocity pair.
08:CCA4   8   8   REP #$20
08:CCA6  16   8   LDA $E18E,X
08:CCA9  16   8   ASL A
08:CCAA  16   8   STA $1A           ; Store twice the table X velocity.
08:CCAC  16   8   LDA $E190,X
08:CCAF  16   8   ASL A
08:CCB0  16   8   STA $1C           ; Store twice the native Y velocity.
08:CCB2  16   8   STZ $36           ; Clear the 16-bit flight counter.
08:CCB4  16   8   LDA #$D42B
08:CCB7  16   8   STA $20           ; Select the third bounds record.
08:CCB9  16   8   SEP #$20
08:CCBB   8   8   LDA #$04
08:CCBD   8   8   STA $02           ; Select returning behavior.
08:CCBF   8   8   RTS
```

### 08:CCC0

Handle special mode six.

```asm
; Source    M   X   Instruction       Interpretation
08:CCC0   8   8   LDA $33
08:CCC2   8   8   BMI $08:CCC8      ; Negative status bypasses the decrement.
08:CCC4   8   8   DEC $30
08:CCC6   8   8   BNE $08:CCE2      ; A nonzero remaining delay enters the active owner check.
08:CCC8   8   8   JSL $02D58A
08:CCCC   8   8   BCS $08:CCD2      ; Carry set skips the in-window marker write.
08:CCCE   8   8   LDA #$01
08:CCD0   8   8   STA $0E
08:CCD2   8   8   JSL $02DB3F       ; Continue through the common status service.
08:CCD6   8   8   RTS
```

### 08:CCD7

Resume active mode.

```asm
; Source    M   X   Instruction       Interpretation
08:CCD7   8   8   LDA #$02
08:CCD9   8   8   STA $01
08:CCDB   8   8   BRA $08:CCE2      ; The same call validates the port.
```

### 08:CCDD

Handle special mode ten.

```asm
; Source    M   X   Instruction       Interpretation
08:CCDD   8   8   JSL $02DDF6       ; Delegate to the shared service and return.
08:CCE1   8   8   RTS
```

### 08:CCE2

Reject a missing or retiring port before submission.

```asm
; Source    M   X   Instruction       Interpretation
08:CCE2   8   8   REP #$10
08:CCE4   8  16   LDX $3E           ; Use the 16-bit port address.
08:CCE6   8  16   LDA $0000,X
08:CCE9   8  16   BEQ $08:CCFE      ; Empty status requests quiet removal.
08:CCEB   8  16   LDA $0001,X
08:CCEE   8  16   CMP #$04
08:CCF0   8  16   BEQ $08:CCFE      ; Port main mode four has the same effect.
08:CCF2   8  16   SEP #$10
08:CCF4   8   8   JSL $02D636       ; Submit before any variant moves.
08:CCF8   8   8   LDX $02
08:CCFA   8   8   JSR ($CD07,X)     ; Dispatch by the live behavior offset, separately from the constructor subtype.
08:CCFD   8   8   RTS
```

### 08:CCFE

Schedule removal after owner loss.

```asm
; Source    M   X   Instruction       Interpretation
08:CCFE   8  16   SEP #$10          ; Restore byte indexes.
08:CD00   8   8   LDA #$04
08:CD02   8   8   STA $01
08:CD04   8   8   STA $02           ; Set both main and behavior bytes to four so retirement skips the missile effect.
08:CD06   8   8   RTS
```

### 08:CD0D

Release a projectile on its mode-four call.

```asm
; Source    M   X   Instruction       Interpretation
08:CD0D   8   8   LDA $02
08:CD0F   8   8   BNE $08:CD15      ; Only behavior zero requests the extra impact service.
08:CD11   8   8   JSL $04D6E0
08:CD15   8   8   JSL $02D933       ; Clear the slot through the common projectile service.
08:CD19   8   8   RTS
```

### 08:CD1A

Resolve missile terrain, then move, steer and test contacts.

```asm
; Source    M   X   Instruction       Interpretation
08:CD1A   8   8   JSL $04C0F7       ; Test terrain before integrating.
08:CD1E   8   8   LDA $2B
08:CD20   8   8   AND #$7F
08:CD22   8   8   BNE $08:CD76      ; Any of the low seven contact bits retires before movement.
08:CD24   8   8   JSL $02D78E       ; Apply the old velocity.
08:CD28   8   8   LDA $35
08:CD2A   8   8   BEQ $08:CD69      ; After steering expires, contacts still run.
08:CD2C   8   8   LDA $09CB
08:CD2F   8   8   BIT #$03
08:CD31   8   8   BNE $08:CD67      ; Only $09CB divisible by four permits a turn.
08:CD33   8   8   JSL $04D308
08:CD37   8   8   CMP $34
08:CD39   8   8   BEQ $08:CD67      ; An unchanged sector still consumes a timer tick.
08:CD3B   8   8   STA $0000
08:CD3E   8   8   LDA $34
08:CD40   8   8   STA $0002
08:CD43   8   8   JSL $02E11F       ; Move one sector toward the target modulo 32. A half-turn tie increments.
08:CD47   8   8   STA $34           ; Store the new direction for subsequent movement.
08:CD49   8   8   ASL A
08:CD4A   8   8   ASL A
08:CD4B   8   8   TAY
08:CD4C   8   8   REP #$20
08:CD4E  16   8   LDA $E18E,Y
08:CD51  16   8   STA $1A
08:CD53  16   8   LDA $E190,Y
08:CD56  16   8   STA $1C
08:CD58  16   8   SEP #$20
08:CD5A   8   8   LDA $34
08:CD5C   8   8   AND #$1E
08:CD5E   8   8   LSR A
08:CD5F   8   8   TAY
08:CD60   8   8   LDA $D459,Y       ; Select a script for each pair of adjacent sectors.
08:CD63   8   8   JSL $04B967
08:CD67   8   8   DEC $35           ; Count down on every nonzero steering call, including skipped turns.
08:CD69   8   8   JSL $04CB74       ; Scan weapons first.
08:CD6D   8   8   BNE $08:CD76      ; A nonzero weapon result skips the player scan.
08:CD6F   8   8   JSL $04CB31
08:CD73   8   8   BNE $08:CD76      ; Either nonzero result selects retirement.
08:CD75   8   8   RTS
```

### 08:CD76

Schedule missile impact.

```asm
; Source    M   X   Instruction       Interpretation
08:CD76   8   8   LDA #$04
08:CD78   8   8   STA $01
08:CD7A   8   8   STZ $02           ; Keep behavior zero so the removal handler requests the extra effect.
08:CD7C   8   8   RTS
```

### 08:CD7D

Dispatch two spiral phases.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7D   8   8   LDX $03
08:CD7F   8   8   JSR ($CD83,X)     ; Use the even nested phase offset.
08:CD82   8   8   RTS
```

### 08:CD87

Arm on the 48th stationary update without moving yet.

```asm
; Source    M   X   Instruction       Interpretation
08:CD87   8   8   SEP #$20
08:CD89   8   8   DEC $35
08:CD8B   8   8   BNE $08:CDA4      ; Return while the timer is nonzero.
08:CD8D   8   8   JSR $CE85         ; Prepare the first half-speed vector.
08:CD90   8   8   LDA #$20
08:CD92   8   8   STA $35           ; A revolution takes 32 turns.
08:CD94   8   8   LDA #$01
08:CD96   8   8   STA $39
08:CD98   8   8   STA $3B           ; Set turn countdown and interval to one.
08:CD9A   8   8   LDA $7FCD91       ; Sample the shared launch direction now, after the delay.
08:CD9E   8   8   STA $3A
08:CDA0   8   8   LDA #$02
08:CDA2   8   8   STA $03           ; Motion begins on the following call.
08:CDA4   8   8   RTS
```

### 08:CDA5

Check horizontal range before applying two motion steps.

```asm
; Source    M   X   Instruction       Interpretation
08:CDA5   8   8   JSR $CEAE
08:CDA8   8   8   BNE $08:CDDA      ; At least 384 pixels from the initial X requests retirement.
08:CDAA   8   8   JSR $CEC8         ; Take a full straight step and restore the rotating velocity.
08:CDAD   8   8   JSL $02D78E       ; Take the rotating half-step.
08:CDB1   8   8   DEC $39
08:CDB3   8   8   BNE $08:CDD5      ; A nonzero countdown skips the angle change.
08:CDB5   8   8   LDA $34
08:CDB7   8   8   INC A
08:CDB8   8   8   AND #$1F
08:CDBA   8   8   STA $34           ; Increment the sector modulo 32 for the next update.
08:CDBC   8   8   JSR $CE85
08:CDBF   8   8   DEC $35
08:CDC1   8   8   BNE $08:CDD1      ; Only the 32nd turn increases the interval.
08:CDC3   8   8   LDA #$20
08:CDC5   8   8   STA $35
08:CDC7   8   8   LDA $3B
08:CDC9   8   8   CMP #$7F
08:CDCB   8   8   BEQ $08:CDD1      ; Keep the odd interval at 127 once it reaches that value.
08:CDCD   8   8   INC A
08:CDCE   8   8   INC A
08:CDCF   8   8   STA $3B           ; Otherwise add two.
08:CDD1   8   8   LDA $3B
08:CDD3   8   8   STA $39           ; Reload the countdown using the updated interval.
08:CDD5   8   8   JSL $04CB31       ; Test player contact only on the moving path.
08:CDD9   8   8   RTS
```

### 08:CDDA

Schedule quiet spiral retirement.

```asm
; Source    M   X   Instruction       Interpretation
08:CDDA   8   8   LDA #$04
08:CDDC   8   8   STA $01
08:CDDE   8   8   STA $02           ; Set behavior four to suppress the missile effect.
08:CDE0   8   8   RTS
```

### 08:CDE1

Move the lower shot before phase logic and both collision scans.

```asm
; Source    M   X   Instruction       Interpretation
08:CDE1   8   8   JSL $02D78E       ; All three phases move first.
08:CDE5   8   8   LDX $03
08:CDE7   8   8   JSR ($CDFD,X)     ; Use the phase as a byte offset.
08:CDEA   8   8   JSL $04CB31       ; Player contact precedes the weapon scan here.
08:CDEE   8   8   JSL $04CB74
08:CDF2   8   8   LDA $03
08:CDF4   8   8   CMP #$04
08:CDF6   8   8   BEQ $08:CDFC      ; Skip advancement in the final drift phase.
08:CDF8   8   8   JSL $04B94A       ; The completion step resets +$03 to zero and can reach this advance.
08:CDFC   8   8   RTS
```

### 08:CE03

Reverse both components at the first terrain hit.

```asm
; Source    M   X   Instruction       Interpretation
08:CE03   8   8   JSL $04C0F7
08:CE07   8   8   LDA $2B
08:CE09   8   8   BEQ $08:CE21      ; Any nonzero contact byte reverses both components.
08:CE0B   8   8   LDA #$02
08:CE0D   8   8   STA $03           ; Select return phase two.
08:CE0F   8   8   REP #$20
08:CE11  16   8   LDA $1A
08:CE13  16   8   EOR #$FFFF
08:CE16  16   8   INC A
08:CE17  16   8   STA $1A           ; Negate horizontal velocity.
08:CE19  16   8   LDA $1C
08:CE1B  16   8   EOR #$FFFF
08:CE1E  16   8   INC A
08:CE1F  16   8   STA $1C           ; Negate vertical velocity too.
08:CE21  16   8   REP #$20          ; Both word and byte paths normalize A here.
08:CE23  16   8   INC $36           ; Count the impact step as well as free steps.
08:CE25  16   8   SEP #$20
08:CE27   8   8   RTS
```

### 08:CE28

After the last retracing step, start the 40-update drift.

```asm
; Source    M   X   Instruction       Interpretation
08:CE28   8   8   REP #$20
08:CE2A  16   8   DEC $36           ; Decrement the full flight word after motion.
08:CE2C  16   8   SEP #$20
08:CE2E   8   8   BNE $08:CE57      ; A nonzero result returns without changing velocity.
08:CE30   8   8   LDA #$04
08:CE32   8   8   STA $03           ; Select phase four.
08:CE34   8   8   LDA #$01
08:CE36   8   8   JSL $04B967       ; Reset selector one.
08:CE3A   8   8   LDA #$28
08:CE3C   8   8   STA $35           ; Set 40 future steps.
08:CE3E   8   8   LDA $11
08:CE40   8   8   BIT #$40
08:CE42   8   8   REP #$20
08:CE44  16   8   BNE $08:CE4B      ; Bit six set selects the positive X component.
08:CE46  16   8   LDA #$FF40        ; Otherwise use minus 192 subpixels.
08:CE49  16   8   BRA $08:CE4E
```

### 08:CE4B

Set the drift velocities and return.

```asm
; Source    M   X   Instruction       Interpretation
08:CE4B  16   8   LDA #$00C0        ; Positive X is 192 subpixels.
08:CE4E  16   8   STA $1A
08:CE50  16   8   LDA #$FFC0        ; Native Y is minus 64 subpixels. The integrator subtracts it, so the shot moves downward.
08:CE53  16   8   STA $1C
08:CE55  16   8   SEP #$20
08:CE57   8   8   RTS               ; Also the byte-width return for a nonzero flight count.
```

### 08:CE58

Release the waiting lower port on the final drift update.

```asm
; Source    M   X   Instruction       Interpretation
08:CE58   8   8   DEC $35
08:CE5A   8   8   BNE $08:CE6A      ; Decrement after the step.
08:CE5C   8   8   LDA #$04
08:CE5E   8   8   STA $01
08:CE60   8   8   STA $02           ; Select quiet removal.
08:CE62   8   8   STZ $03           ; Clear the nested phase before returning to the collision scans.
08:CE64   8   8   LDA #$01
08:CE66   8   8   STA $7FCD96       ; Publish one to the shared completion byte.
08:CE6A   8   8   RTS
```

### 08:CE6B

Look up the initial missile sector and full velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:CE6B   8   8   LDA $3A
08:CE6D   8   8   TAY
08:CE6E   8   8   LDA $D44D,Y       ; The six sectors are 10, 8, 6, 22, 24 and 26.
08:CE71   8   8   STA $34
08:CE73   8   8   ASL A
08:CE74   8   8   ASL A
08:CE75   8   8   TAX               ; Scale each sector by four.
08:CE76   8   8   REP #$20
08:CE78  16   8   LDA $E18E,X
08:CE7B  16   8   STA $1A
08:CE7D  16   8   LDA $E190,X
08:CE80  16   8   STA $1C           ; Store both signed components without scaling.
08:CE82  16   8   SEP #$20
08:CE84   8   8   RTS
```

### 08:CE85

Compute the rotating half-speed vector.

```asm
; Source    M   X   Instruction       Interpretation
08:CE85   8   8   LDA $34
08:CE87   8   8   ASL A
08:CE88   8   8   ASL A
08:CE89   8   8   TAX
08:CE8A   8   8   REP #$20
08:CE8C  16   8   CLC
08:CE8D  16   8   LDA $E18E,X
08:CE90  16   8   BPL $08:CE93      ; Use the sign of each word to seed carry.
08:CE92  16   8   SEC
08:CE93  16   8   ROR A             ; Rotate through carry for signed division by two.
08:CE94  16   8   STA $1A
08:CE96  16   8   CLC
08:CE97  16   8   LDA $E190,X
08:CE9A  16   8   BPL $08:CE9D
08:CE9C  16   8   SEC
08:CE9D  16   8   ROR A             ; Negative odd components round toward minus infinity.
08:CE9E  16   8   STA $1C
08:CEA0  16   8   SEP #$20
08:CEA2   8   8   RTS
```

### 08:CEA3

Choose the initial missile script.

```asm
; Source    M   X   Instruction       Interpretation
08:CEA3   8   8   LDA $3A
08:CEA5   8   8   TAY
08:CEA6   8   8   LDA $D453,Y       ; Index directly by launch number, without doubling.
08:CEA9   8   8   JSL $04B967
08:CEAD   8   8   RTS
```

### 08:CEAE

Compare absolute integer X displacement to 384.

```asm
; Source    M   X   Instruction       Interpretation
08:CEAE   8   8   REP #$20
08:CEB0  16   8   LDA $05
08:CEB2  16   8   SEC
08:CEB3  16   8   SBC $36           ; Subtract the saved starting X.
08:CEB5  16   8   BPL $08:CEBB
08:CEB7  16   8   EOR #$FFFF        ; Negate a negative difference.
08:CEBA  16   8   INC A
08:CEBB  16   8   CMP #$0180
08:CEBE  16   8   SEP #$20
08:CEC0   8   8   BPL $08:CEC5      ; Test the subtraction sign left by CMP across the width change. Equality is outside.
08:CEC2   8   8   LDA #$00          ; Return zero for an in-range step.
08:CEC4   8   8   RTS
```

### 08:CEC5

Reject the spiral step.

```asm
; Source    M   X   Instruction       Interpretation
08:CEC5   8   8   LDA #$01          ; Return one with Z clear.
08:CEC7   8   8   RTS
```

### 08:CEC8

Move along the fixed heading, then restore the rotating components.

```asm
; Source    M   X   Instruction       Interpretation
08:CEC8   8   8   LDA $3A           ; The shared direction was latched when the delay expired.
08:CECA   8   8   ASL A
08:CECB   8   8   ASL A
08:CECC   8   8   TAY
08:CECD   8   8   REP #$20
08:CECF  16   8   LDA $E18E,Y
08:CED2  16   8   STA $1A
08:CED4  16   8   LDA $E190,Y
08:CED7  16   8   STA $1C
08:CED9  16   8   SEP #$20
08:CEDB   8   8   JSL $02D78E       ; Apply the full vector once.
08:CEDF   8   8   LDA $34           ; Read the separate rotating sector.
08:CEE1   8   8   ASL A
08:CEE2   8   8   ASL A
08:CEE3   8   8   TAY
08:CEE4   8   8   REP #$20
08:CEE6  16   8   CLC
08:CEE7  16   8   LDA $E18E,Y
08:CEEA  16   8   BPL $08:CEED
08:CEEC  16   8   SEC
08:CEED  16   8   ROR A             ; Signed half X.
08:CEEE  16   8   STA $1A
08:CEF0  16   8   CLC
08:CEF1  16   8   LDA $E190,Y
08:CEF4  16   8   BPL $08:CEF7
08:CEF6  16   8   SEC
08:CEF7  16   8   ROR A             ; Signed half Y.
08:CEF8  16   8   STA $1C
08:CEFA  16   8   SEP #$20
08:CEFC   8   8   RTS               ; The caller performs the second movement.
```

### 3C:B9E8

Arm the bottom port when selection three is active.

```asm
; Source    M   X   Instruction       Interpretation
3C:B9E8   8   8   LDA $7FCD90
3C:B9EC   8   8   CMP #$03
3C:B9EE   8   8   BNE $3C:BA07      ; All other values return.
3C:B9F0   8   8   LDA #$02
3C:B9F2   8   8   STA $12
3C:B9F4   8   8   LDA #$02
3C:B9F6   8   8   STA $03
3C:B9F8   8   8   LDA #$05
3C:B9FA   8   8   STA $3A           ; Start the launch index at five.
3C:B9FC   8   8   LDA #$04
3C:B9FE   8   8   JSL $04B967
3C:BA02   8   8   LDA #$04
3C:BA04   8   8   JSR $BE48
3C:BA07   8   8   RTS
```

### 3C:BA08

Start the first launch delay on a nonzero script flag.

```asm
; Source    M   X   Instruction       Interpretation
3C:BA08   8   8   LDA $0F
3C:BA0A   8   8   BEQ $3C:BA1A
3C:BA0C   8   8   LDA #$05
3C:BA0E   8   8   JSL $04B967
3C:BA12   8   8   LDA #$04
3C:BA14   8   8   STA $03           ; Select the launch phase.
3C:BA16   8   8   LDA #$10
3C:BA18   8   8   STA $39           ; Count 16 calls before the first attempt.
3C:BA1A   8   8   JSL $04B94A
3C:BA1E   8   8   JSL $02D636
3C:BA22   8   8   RTS
```

### 3C:BA23

Count six missile attempts, including missed allocations.

```asm
; Source    M   X   Instruction       Interpretation
3C:BA23   8   8   DEC $39
3C:BA25   8   8   BNE $3C:BA38      ; Keep waiting on nonzero.
3C:BA27   8   8   JSR $BCB8         ; Pass the current index to the constructor.
3C:BA2A   8   8   LDA #$50
3C:BA2C   8   8   JSL $01802B
3C:BA30   8   8   LDA #$20
3C:BA32   8   8   STA $39           ; Reload 32 regardless of success.
3C:BA34   8   8   DEC $3A           ; Count down through zero.
3C:BA36   8   8   BMI $3C:BA3D      ; An underflow ends the volley.
3C:BA38   8   8   JSL $02D636
3C:BA3C   8   8   RTS
```

### 3C:BA3D

Switch to the bottom cooldown.

```asm
; Source    M   X   Instruction       Interpretation
3C:BA3D   8   8   LDA #$50
3C:BA3F   8   8   STA $39           ; Load 80 for the signed countdown.
3C:BA41   8   8   LDA #$06
3C:BA43   8   8   STA $03
3C:BA45   8   8   JSL $02D636
3C:BA49   8   8   RTS
```

### 3C:BA4A

Run the signed cooldown.

```asm
; Source    M   X   Instruction       Interpretation
3C:BA4A   8   8   DEC $39
3C:BA4C   8   8   BPL $3C:BA58      ; Zero still waits. The next decrement enters closing on the 81st call.
3C:BA4E   8   8   LDA #$08
3C:BA50   8   8   JSL $04B967
3C:BA54   8   8   LDA #$08
3C:BA56   8   8   STA $03
3C:BA58   8   8   JSL $02D636
3C:BA5C   8   8   RTS
```

### 3C:BABA

On the upper terminal marker try three independent spiral allocations.

```asm
; Source    M   X   Instruction       Interpretation
3C:BABA   8   8   LDA $0F
3C:BABC   8   8   BPL $3C:BAE9      ; Wait for flag seven.
3C:BABE   8   8   JSL $04D308
3C:BAC2   8   8   STA $7FCD91       ; Latch one shared aim from the port for all three.
3C:BAC6   8   8   LDY #$00
3C:BAC8   8   8   JSR $BCF4         ; Try index zero.
3C:BACB   8   8   LDY #$01
3C:BACD   8   8   JSR $BCF4         ; Try index one regardless of the first result.
3C:BAD0   8   8   LDY #$02
3C:BAD2   8   8   JSR $BCF4         ; Try index two.
3C:BAD5   8   8   LDA #$30
3C:BAD7   8   8   STA $39           ; Start a 48-call port delay.
3C:BAD9   8   8   LDA #$38
3C:BADB   8   8   JSL $01802B
3C:BADF   8   8   LDA #$02
3C:BAE1   8   8   JSL $04B967
3C:BAE5   8   8   LDA #$04
3C:BAE7   8   8   STA $03
3C:BAE9   8   8   JSL $04B94A
3C:BAED   8   8   JSL $02D636
3C:BAF1   8   8   RTS
```

### 3C:BB78

Request the lower shot on flag value one.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB78   8   8   LDA $0F
3C:BB7A   8   8   BEQ $3C:BB8E      ; Zero advances without a request.
3C:BB7C   8   8   CMP #$01
3C:BB7E   8   8   BNE $3C:BB85      ; Other nonzero values enter the wait.
3C:BB80   8   8   JSR $BD57         ; Request subtype four. The constructor returns 16-bit indexes.
```

### 3C:BB85

Wait for the lower completion byte.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB85   8   8   LDA #$04
3C:BB87   8   8   STA $03           ; Select offset four in the lower port table.
3C:BB89   8   8   JSL $02D636
3C:BB8D   8   8   RTS
```

### 3C:BB8E

Advance the lower script and submit.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB8E   8   8   JSL $04B94A       ; This call also accepts 16-bit indexes after the allocation branch. The script service saves and restores status.
3C:BB92   8   8   JSL $02D636
3C:BB96   8   8   RTS
```

### 3C:BB97

Test lower-shot completion.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB97   8   8   LDA $7FCD96
3C:BB9B   8   8   BEQ $3C:BBAD      ; Zero keeps the port waiting.
3C:BB9D   8   8   LDA $0B
3C:BB9F   8   8   CLC
3C:BBA0   8   8   ADC #$03
3C:BBA2   8   8   JSR $BE48
3C:BBA5   8   8   LDA #$00
3C:BBA7   8   8   STA $7FCD90       ; A nonzero signal clears the port selection.
3C:BBAB   8   8   STZ $03           ; Return this port to phase zero.
3C:BBAD   8   8   JSL $02D636
3C:BBB1   8   8   RTS
```

### 3C:BCB8

Create a missile with a link to the firing port.

```asm
; Source    M   X   Instruction       Interpretation
3C:BCB8   8   8   REP #$10
3C:BCBA   8  16   JSL $02D8DE       ; The first of eight zero header words at $1318 plus multiples of $40 succeeds with Z set and 16-bit X.
3C:BCBE   8  16   BNE $3C:BCF1      ; The full-pool return skips every write.
3C:BCC0   8  16   INC $0000,X
3C:BCC3   8  16   LDA #$1A
3C:BCC5   8  16   STA $000A,X       ; Use projectile ID $1A.
3C:BCC8   8  16   LDA $18
3C:BCCA   8  16   STA $0018,X
3C:BCCD   8  16   LDA #$A2
3C:BCCF   8  16   STA $0016,X
3C:BCD2   8  16   LDA $38
3C:BCD4   8  16   STA $0011,X
3C:BCD7   8  16   STZ $000B,X       ; Subtype zero.
3C:BCDA   8  16   LDA $3A
3C:BCDC   8  16   STA $003A,X       ; Copy the launch index.
3C:BCDF   8  16   REP #$20
3C:BCE1  16  16   LDA $05
3C:BCE3  16  16   STA $0005,X
3C:BCE6  16  16   LDA $08
3C:BCE8  16  16   STA $0008,X
3C:BCEB  16  16   TDC
3C:BCEC  16  16   STA $003E,X       ; Store the current port direct page after copying both integer coordinates.
3C:BCEF  16  16   SEP #$20
3C:BCF1   8  16   SEP #$10
3C:BCF3   8   8   RTS
```

### 3C:BCF4

Select a spiral sector and position from the same half of two tables.

```asm
; Source    M   X   Instruction       Interpretation
3C:BCF4   8   8   REP #$10
3C:BCF6   8  16   JSL $02D8DE
3C:BCFA   8  16   BNE $3C:BD54      ; The full-pool return skips this shot only.
3C:BCFC   8  16   INC $0000,X
3C:BCFF   8  16   LDA #$1A
3C:BD01   8  16   STA $000A,X       ; Use projectile ID $1A.
3C:BD04   8  16   LDA $18
3C:BD06   8  16   STA $0018,X
3C:BD09   8  16   LDA $16
3C:BD0B   8  16   STA $0016,X
3C:BD0E   8  16   LDA $38
3C:BD10   8  16   STA $0011,X
3C:BD13   8  16   LDA #$02
3C:BD15   8  16   STA $000B,X       ; Subtype two.
3C:BD18   8  16   PHY               ; Preserve the original index as a word.
3C:BD19   8  16   LDA $11
3C:BD1B   8  16   BIT #$40
3C:BD1D   8  16   BNE $3C:BD24      ; Bit six set uses the first three sectors.
3C:BD1F   8  16   TYA
3C:BD20   8  16   CLC
3C:BD21   8  16   ADC #$03          ; Otherwise add three.
3C:BD23   8  16   TAY
3C:BD24   8  16   LDA $C958,Y
3C:BD27   8  16   STA $0034,X       ; Save the sector.
3C:BD2A   8  16   PLY               ; Restore the original index before multiplying by four.
3C:BD2B   8  16   TYA
3C:BD2C   8  16   ASL A
3C:BD2D   8  16   ASL A
3C:BD2E   8  16   TAY
3C:BD2F   8  16   LDA $11
3C:BD31   8  16   BIT #$40
3C:BD33   8  16   BNE $3C:BD3A      ; The same bit chooses the first three position pairs.
3C:BD35   8  16   TYA
3C:BD36   8  16   CLC
3C:BD37   8  16   ADC #$0C          ; Otherwise add twelve bytes.
3C:BD39   8  16   TAY
3C:BD3A   8  16   REP #$20
3C:BD3C  16  16   LDA $05
3C:BD3E  16  16   CLC
3C:BD3F  16  16   ADC $C940,Y       ; Negative offsets use sectors 14, 3, 24. Positive offsets use 3, 14, 24.
3C:BD42  16  16   STA $0005,X
3C:BD45  16  16   LDA $08
3C:BD47  16  16   CLC
3C:BD48  16  16   ADC $C942,Y       ; The third vertical offset is minus seven on the negative-X side, minus eight on the positive-X side.
3C:BD4B  16  16   STA $0008,X
3C:BD4E  16  16   TDC
3C:BD4F  16  16   STA $003E,X       ; Link the shot to the firing port.
3C:BD52  16  16   SEP #$20
3C:BD54   8  16   SEP #$10
3C:BD56   8   8   RTS
```

### 3C:BD57

Request a returning shot slot.

```asm
; Source    M   X   Instruction       Interpretation
3C:BD57   8   8   JSL $02D8DE       ; The allocator changes byte indexes to word indexes on both exits.
```

### 3C:BD5B

Only a successful returning allocation clears the completion byte.

```asm
; Source    M   X   Instruction       Interpretation
3C:BD5B   8  16   BNE $3C:BDB0      ; Failure returns without writing $7F:CD96.
3C:BD5D   8  16   REP #$10
3C:BD5F   8  16   INC $0000,X
3C:BD62   8  16   LDA #$1A
3C:BD64   8  16   STA $000A,X       ; Use projectile ID $1A.
3C:BD67   8  16   LDA $18
3C:BD69   8  16   STA $0018,X
3C:BD6C   8  16   LDA #$A1
3C:BD6E   8  16   STA $0016,X
3C:BD71   8  16   LDA #$04
3C:BD73   8  16   STA $000B,X       ; Subtype four.
3C:BD76   8  16   LDA $11
3C:BD78   8  16   ORA $38
3C:BD7A   8  16   EOR #$40          ; Toggle bit six after combining the port flags.
3C:BD7C   8  16   STA $0011,X
3C:BD7F   8  16   LDY #$0000
3C:BD82   8  16   LDA $0B
3C:BD84   8  16   CMP #$05
3C:BD86   8  16   BNE $3C:BD8B      ; Port five uses the second signed offset.
3C:BD88   8  16   LDY #$0004
3C:BD8B   8  16   REP #$20
3C:BD8D  16  16   TYA
3C:BD8E  16  16   AND #$00FF
3C:BD91  16  16   TAY
3C:BD92  16  16   LDA $05
3C:BD94  16  16   CLC
3C:BD95  16  16   ADC $C976,Y       ; Add minus 60 or plus 62 to the port X.
3C:BD98  16  16   STA $0005,X
3C:BD9B  16  16   LDA $08
3C:BD9D  16  16   SEC
3C:BD9E  16  16   SBC #$0010        ; Start 16 pixels above the port.
3C:BDA1  16  16   STA $0008,X
3C:BDA4  16  16   TDC
3C:BDA5  16  16   STA $003E,X       ; Save the port address.
3C:BDA8  16  16   SEP #$20
3C:BDAA   8  16   LDA #$00
3C:BDAC   8  16   STA $7FCD96       ; Write zero on success.
3C:BDB0   8  16   RTS               ; Return with 16-bit indexes.
```

### 02:D78E

Integrate signed velocity into the fractional and integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21          ; Clear carry while widening A.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add X velocity to the fractional byte and low integer X byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Propagate sign and carry into the high byte.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC               ; Start subtraction with no borrow.
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the native vertical velocity from the corresponding Y word.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000         ; For negative velocity use $FF as the sign byte.
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Subtract the sign byte and propagate borrow.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore the incoming width and condition flags.
```

### 02:D7C1

Return from integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The projectile callers supplied byte widths.
```

### 02:E11F

Step one sector toward a different target.

```asm
; Source    M   X   Instruction       Interpretation
02:E11F   8   8   PHP
02:E120   8   8   SEP #$20
02:E122   8   8   LDA $0000
02:E125   8   8   SEC
02:E126   8   8   SBC $0002         ; Subtract current sector at $0002 from desired sector at $0000.
02:E129   8   8   BIT #$0F
02:E12B   8   8   BEQ $02:E137      ; A difference of 16 takes the increasing path because its lower nibble is zero.
02:E12D   8   8   BIT #$10
02:E12F   8   8   BEQ $02:E137      ; Differences one through fifteen also increment.
02:E131   8   8   LDA $0002
02:E134   8   8   DEC A             ; Differences seventeen through 31 decrement.
02:E135   8   8   BRA $02:E13B
```

### 02:E137

Apply the increasing direction and wrap both paths.

```asm
; Source    M   X   Instruction       Interpretation
02:E137   8   8   LDA $0002
02:E13A   8   8   INC A
02:E13B   8   8   AND #$1F          ; Mask the result to five bits.
02:E13D   8   8   PLP               ; Restore incoming flags, leaving the new sector in A.
```

### 02:E13E

Return the updated direction.

```asm
; Source    M   X   Instruction       Interpretation
02:E13E   8   8   RTL               ; The caller stores the byte in +$34.
```

### 3C:BB83

Resume after the returning shot request.

```asm
; Source    M   X   Instruction       Interpretation
3C:BB83   8  16   BRA $3C:BB8E      ; The allocation branch reaches the shared call with 16-bit indexes.
```

### 3C:B60F

Identify the part-specific initialization routes of actor $4A.

```asm
; Source    M   X   Instruction       Interpretation
3C:B60F   8   8   LDX $02
3C:B611   8   8   JSR ($B615,X)     ; The setup offsets for upper and lower ports come from twice the port number plus four.
3C:B614   8   8   RTS
```

### 3C:B7B5

Read upper port one flags.

```asm
; Source    M   X   Instruction       Interpretation
3C:B7B5   8   8   JSL $02E15C
3C:B7B9   8   8   LDA #$02
3C:B7BB   8   8   STA $12
3C:B7BD   8   8   LDA #$01
3C:B7BF   8   8   STA $30
3C:B7C1   8   8   LDA #$39
3C:B7C3   8   8   STA $11           ; Set $39 with bit six clear.
3C:B7C5   8   8   STA $38           ; Save the same flags.
```

### 3C:B7E7

Read upper port two flags.

```asm
; Source    M   X   Instruction       Interpretation
3C:B7E7   8   8   JSL $02E15C
3C:B7EB   8   8   LDA #$02
3C:B7ED   8   8   STA $12
3C:B7EF   8   8   LDA #$01
3C:B7F1   8   8   STA $30
3C:B7F3   8   8   LDA #$39
3C:B7F5   8   8   EOR #$40          ; Toggle bit six on $39.
3C:B7F7   8   8   STA $11
3C:B7F9   8   8   STA $38           ; Save $79.
```

### 3C:B84D

Read lower port four flags.

```asm
; Source    M   X   Instruction       Interpretation
3C:B84D   8   8   LDA #$02
3C:B84F   8   8   STA $12
3C:B851   8   8   LDA #$01
3C:B853   8   8   STA $30
3C:B855   8   8   LDA #$39
3C:B857   8   8   STA $11
3C:B859   8   8   STA $38           ; Save $39. The projectile constructor flips bit six.
```

### 3C:B87B

Read lower port five flags.

```asm
; Source    M   X   Instruction       Interpretation
3C:B87B   8   8   LDA #$02
3C:B87D   8   8   STA $12
3C:B87F   8   8   LDA #$01
3C:B881   8   8   STA $30
3C:B883   8   8   LDA #$39
3C:B885   8   8   EOR #$40          ; Toggle bit six before storing both copies.
3C:B887   8   8   STA $11
3C:B889   8   8   STA $38
```

### 3C:BE2A

Locate the five port origins relative to the core.

```asm
; Source    M   X   Instruction       Interpretation
3C:BE2A   8   8   LDA $0B
3C:BE2C   8   8   ASL A             ; The port number selects a pair of words with stride four.
3C:BE2D   8   8   ASL A
3C:BE2E   8   8   TAY
3C:BE2F   8   8   REP #$20
3C:BE31  16   8   LDA $7FCD92
3C:BE35  16   8   CLC
3C:BE36  16   8   ADC $C95E,Y       ; Upper X offsets are minus and plus 37. Lower X offsets are minus and plus 32.
3C:BE39  16   8   STA $05
3C:BE3B  16   8   LDA $7FCD94
3C:BE3F  16   8   CLC
3C:BE40  16   8   ADC $C960,Y       ; Upper Y offset is minus 19, bottom is plus 74 and lower is plus 28.
3C:BE43  16   8   STA $08
3C:BE45  16   8   SEP #$20
3C:BE47   8   8   RTS
```

## Sources

- `docs/bosses/encounters/X3-VoltKurageil.md`
- `docs/parity/native-dispatch/x3.md`
- `XSharp.Bosses.X3/Controllers/KurageilShotControl.cs`
- `XSharp.Bosses.X3/Controllers/VoltKurageilControl.cs`
- `XSharp.Bosses.X3/Controllers/BlastHornetControl.cs`
- `XSharp.Bosses.X3/VoltKurageil.cs`
- `XSharp.Bosses.X3/VoltKurageilShot.cs`
- `XSharp.Tests/VoltKurageilTests.cs`

## Open questions

- The clearest timing test starts at the lower drift transition. Native $08:CE50 loads $FFC0 and $02:D7A9 subtracts it. Forty uninterrupted integrations add ten pixels to world Y. KurageilShotControl instead applies negative 64 world subpixels and LowerShotReversesOnImpactAndSignalsAfterFortyMoreUpdates expects minus ten. This is a static sign difference.
- Native spiral index zero pairs X minus 12 with sector 14, or X plus 12 with sector 3. KurageilShotControl.Start pairs minus 12 with 3 and plus 12 with 14. Verify both ports at launch and after the 48-call delay. Missile terrain is also checked before native displacement and after managed displacement.
- VoltKurageil reports an immediate return on allocation failure and VoltKurageilShot notifies on death. The native failed constructor leaves $7F:CD96 untouched. Only natural drift completion writes one in this controller. External destruction callbacks or other writers could affect release. No stalled encounter, frame trace or live allocation order was demonstrated.
