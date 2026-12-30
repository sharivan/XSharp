# X2 — B74. Detached-shell fractions, facing, ground contacts and final submission

At $02:DCDE, file $015CDE, DBR $06, M8/X8 and D=$1318, the shell responds to the preceding sweep. It keeps the facing copied at reservation. The previous occupant can change the integer display position because $07:BFC2 and $07:BFC7 transfer the integer coordinates alone. On collection an earlier display submission survives the header clear.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Shell | +$00 | 4 | Header cleared during retrieval. | `07:BFA3`, `07:BFFE`, `07:C001` |
| Shell | +$04 | 3 | Q8 X. Integer copied on reservation. | `07:BFC2`, `07:BFE9` |
| Shell | +$07 | 3 | Q8 Y. Reused fraction controls the first integer difference. | `07:BFC7`, `00:D9C8`, `00:D9CC`, `08:D261` |
| Shell | +$11 | 1 | Facing remains constant throughout movement. | `07:BFB8`, `02:DC4D`, `08:CE5E` |
| Shell | +$12 | 1 | Display selector four. | `02:DC42` |
| Shell | +$1A | 4 | Horizontal and upward velocity. | `02:DC54`, `02:DCD0`, `02:DCD5`, `02:DD21` |
| Shell | +$2B | 1 | Stored terrain mask. | `02:DCAA`, `02:DCDE`, `07:C095` |
| Shell | +$2F | 1 | Suppress floor lookahead initially. | `02:DC3C`, `08:D265` |
| Shell | +$38 | 1 | Contacts left. | `02:DCBC`, `02:DCF0` |
| Body | +$3A | 1 | Separation and forced next attack. | `07:BCB0`, `07:BCB4`, `07:BD2E`, `07:BD32` |
| Room | $1F56 | 2 | Shell pointer retained even after removal. | `07:BFBB`, `07:BFE6`, `07:BFFB` |
| Display | $00EB | 1 | Fourth queue count. | `00:D8EB`, `00:D3BA` |
| Display | $07C0 | 2 | First queued slot. | `00:D8E6`, `00:D3C0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:DC32` | `38 DC` | `02` | `02:DC38` | `02:DC2F` | Mode 0. |
| `02:DC34` | `76 DC` | `02` | `02:DC76` | `02:DC2F` | Mode 2. |
| `02:DCA2` | `AA DC` | `02` | `02:DCAA` | `02:DC78` | Action 0. |
| `02:DCA4` | `DE DC` | `02` | `02:DCDE` | `02:DC78` | Action 2. |
| `02:DCA6` | `DD DC` | `02` | `02:DCDD` | `02:DC78` | Action 4. |
| `07:BF9E` | `1C DB 00` | encoded | `00:DB1C` | `07:BF9D` | Reserve a slot. |
| `02:DC6F` | `90 C6 08` | encoded | `08:C690` | `02:DC6E` | Initial shell pose. |
| `02:DCDA` | `E3 D9 00` | encoded | `00:D9E3` | `02:DCD9` | Slide. |
| `02:DCED` | `90 C6 08` | encoded | `08:C690` | `02:DCEC` | Floor pose. |
| `02:DD26` | `19 D9 00` | encoded | `00:D919` | `02:DD25` | Rebound movement. |
| `07:BC90` | `90 C0` | `07` | `07:C090` | `07:BC8F` | Floor check after jumping. |
| `07:BD0B` | `90 C0` | `07` | `07:C090` | `07:BD0A` | Floor check after running. |
| `07:BD06` | `E4 BF` | `07` | `07:BFE4` | `07:BD05` | Runner range. |
| `07:BC95` | `E4 BF` | `07` | `07:BFE4` | `07:BC94` | Jumper range. |
| `00:D3C4` | `2A D4` | `00` | `00:D42A` | `00:D3C3` | Pack queued shell. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DF1C` | `035F1C` | `08:CE5B`, `08:CE75`, `08:CE6A`, `08:CE85`, `08:CE89` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `06:0005`, first byte index 57111. Terrain half of the shell descriptor. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:DC17

The earlier projectile retires.

```asm
; Source    M   X   Instruction       Interpretation
02:DC17   8   8   JML $00DB67       ; ID $0B uses the shared cleanup.
```

### 00:DB67

Cleanup preserves both fractions.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear the header. Slot +$07 remains 192.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E           ; The display flags are cleared independently.
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 07:BF9D

The body requests a new projectile after the pass.

```asm
; Source    M   X   Instruction       Interpretation
07:BF9D   8   8   JSL $00DB1C       ; The previously used $1318 slot is free.
```

### 07:BFA1

Publish the detached shell.

```asm
; Source    M   X   Instruction       Interpretation
07:BFA1   8  16   BNE $07:BFCA
07:BFA3   8  16   INC $0000,X
07:BFA6   8  16   LDA #$0D
07:BFA8   8  16   STA $000A,X       ; ID $0D.
07:BFAB   8  16   LDA $18
07:BFAD   8  16   STA $0018,X
07:BFB0   8  16   LDA $7F832E
07:BFB4   8  16   AND #$3F
07:BFB6   8  16   ORA $39
07:BFB8   8  16   STA $0011,X       ; The original facing persists even after reversal.
07:BFBB   8  16   STX $1F56         ; X is 16-bit on return from allocation.
07:BFBE   8  16   REP #$20
07:BFC0  16  16   LDA $05
07:BFC2  16  16   STA $0005,X       ; Copy only integer X.
07:BFC5  16  16   LDA $08
07:BFC7  16  16   STA $0008,X       ; Copy only integer Y. A recycled slot receives 681 plus its old 192/256.
07:BFCA  16  16   SEP #$30
07:BFCC   8   8   RTS
```

### 02:DC2D

Dispatch by mode.

```asm
; Source    M   X   Instruction       Interpretation
02:DC2D   8   8   LDX $01
02:DC2F   8   8   JMP ($DC32,X)     ; Initialize or continue.
```

### 02:DC38

Initialize without a Y reset.

```asm
; Source    M   X   Instruction       Interpretation
02:DC38   8   8   LDA #$02
02:DC3A   8   8   STA $01
02:DC3C   8   8   STA $2F           ; Initially suppress the four-pixel lookahead.
02:DC3E   8   8   STA $27
02:DC40   8   8   LDA #$04
02:DC42   8   8   STA $12           ; Queue selector four uses $EB.
02:DC44   8   8   STZ $28
02:DC46   8   8   STZ $30
02:DC48   8   8   REP #$20
02:DC4A  16   8   LDA #$FC00
02:DC4D  16   8   BIT $10
02:DC4F  16   8   BVS $02:DC54      ; Bit six selects which wall is reached.
02:DC51  16   8   LDA #$0400
02:DC54  16   8   STA $1A           ; Horizontal velocity points away from the body launch.
02:DC56  16   8   LDA #$0040
02:DC59  16   8   STA $1E
02:DC5B  16   8   LDA #$DF17
02:DC5E  16   8   STA $20           ; Terrain descriptor $DF17.
02:DC60  16   8   SEP #$20
02:DC62   8   8   STZ $26
02:DC64   8   8   STZ $2B
02:DC66   8   8   STZ $39
02:DC68   8   8   LDA #$2E
02:DC6A   8   8   STA $16
02:DC6C   8   8   LDA #$14
02:DC6E   8   8   JSL $08C690       ; Script $14 selects frame $2C.
02:DC72   8   8   JML $00D859
```

### 02:DC76

Movement, contact, foreground and display.

```asm
; Source    M   X   Instruction       Interpretation
02:DC76   8   8   LDX $02
02:DC78   8   8   JSR ($DCA2,X)     ; The stored action decides the response.
02:DC7B   8   8   LDA $09FF
02:DC7E   8   8   AND #$7F
02:DC80   8   8   BEQ $02:DC96
02:DC82   8   8   LDA $1F36
02:DC85   8   8   BNE $02:DC96
02:DC87   8   8   LDA #$80
02:DC89   8   8   STA $2C
02:DC8B   8   8   JSL $08CC7F
02:DC8F   8   8   JSL $08D651
02:DC93   8   8   JSR $DD65
02:DC96   8   8   JSL $08D79A
02:DC9A   8   8   JSL $08CD5E       ; Write flags for the next visit.
02:DC9E   8   8   JML $00D859       ; This precedes the owner’s clearance on the same visit.
```

### 02:DCAA

Slide or start the rebound.

```asm
; Source    M   X   Instruction       Interpretation
02:DCAA   8   8   LDA $2B
02:DCAC   8   8   BIT #$03
02:DCAE   8   8   BEQ $02:DCD9      ; React one visit after the first wall correction.
02:DCB0   8   8   LDA #$02
02:DCB2   8   8   STA $02
02:DCB4   8   8   LDA #$73
02:DCB6   8   8   JSL $00851E
02:DCBA   8   8   LDA #$03
02:DCBC   8   8   STA $38           ; Three contacts.
02:DCBE   8   8   LDA #$1E
02:DCC0   8   8   JSL $08DF87
02:DCC4   8   8   REP #$20
02:DCC6  16   8   LDA #$FF00
02:DCC9  16   8   BIT $1A
02:DCCB  16   8   BPL $02:DCD0
02:DCCD  16   8   LDA #$0100
02:DCD0  16   8   STA $1A           ; Reverse without changing facing.
02:DCD2  16   8   LDA #$0400
02:DCD5  16   8   STA $1C           ; Upward 1024.
02:DCD7  16   8   SEP #$20
02:DCD9   8   8   JSL $00D9E3       ; Only X advances.
02:DCDD   8   8   RTS
```

### 02:DCDE

Floor response before any side response.

```asm
; Source    M   X   Instruction       Interpretation
02:DCDE   8   8   LDA $2B
02:DCE0   8   8   BIT #$04
02:DCE2   8   8   BEQ $02:DD0D      ; The first contact already cleared +$2F during the preceding sweep.
02:DCE4   8   8   LDA #$73
02:DCE6   8   8   JSL $00851E
02:DCEA   8   8   LDA #$15
02:DCEC   8   8   JSL $08C690       ; Select frame $2D via script $15.
02:DCF0   8   8   DEC $38           ; Decrement the three-contact budget.
02:DCF2   8   8   BNE $02:DCF9
02:DCF4   8   8   LDA #$04
02:DCF6   8   8   STA $02           ; Enter rest without reversing or moving on the last contact.
02:DCF8   8   8   RTS
```

### 02:DCF9

Remaining rebound motion.

```asm
; Source    M   X   Instruction       Interpretation
02:DCF9   8   8   REP #$21
02:DCFB  16   8   LDA $1C
02:DCFD  16   8   EOR #$FFFF
02:DD00  16   8   INC A
02:DD01  16   8   ADC #$FE00        ; Subtract 512 from the negated upward speed.
02:DD04  16   8   BPL $02:DD09
02:DD06  16   8   LDA #$0100        ; Replace a negative result with 256.
02:DD09  16   8   STA $1C
02:DD0B  16   8   SEP #$20
02:DD0D   8   8   LDA $2B
02:DD0F   8   8   BIT #$03
02:DD11   8   8   BEQ $02:DD25
02:DD13   8   8   LDA #$73
02:DD15   8   8   JSL $00851E
02:DD19   8   8   REP #$20
02:DD1B  16   8   LDA $1A
02:DD1D  16   8   EOR #$FFFF
02:DD20  16   8   INC A
02:DD21  16   8   STA $1A           ; On a coincident wall and floor, reverse X if contacts remain.
02:DD23  16   8   SEP #$20
02:DD25   8   8   JSL $00D919       ; The old Y fraction participates in the first vertical move.
02:DD29   8   8   JMP $DD5C
```

### 00:D9C5

Integrate Y without rounding.

```asm
; Source    M   X   Instruction       Interpretation
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07           ; The word includes the low fractional byte.
00:D9CA  16   8   SBC $1C           ; An upward speed of 960 subtracts three and three quarters.
00:D9CC  16   8   STA $07           ; From fraction 192, the first new Y is exactly 678 in the previous-volley case.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP
```

### 08:CE59

The terrain probe mirrors the descriptor center.

```asm
; Source    M   X   Instruction       Interpretation
08:CE59   8  16   LDY $20,X
08:CE5B   8  16   LDA $0005,Y       ; Two pixels before mirroring.
08:CE5E   8  16   BIT $11,X
08:CE60   8  16   BVC $08:CE65
08:CE62   8  16   EOR #$FF
08:CE64   8  16   INC A
08:CE65   8  16   BIT $00
08:CE67   8  16   BPL $08:CE6F
08:CE69   8  16   SEC
08:CE6A   8  16   SBC $0007,Y       ; Radius 18.
08:CE6D   8  16   BRA $08:CE73
```

### 08:CE73

Shell vertical extent.

```asm
; Source    M   X   Instruction       Interpretation
08:CE73   8  16   STA $29,X
08:CE75   8  16   LDA $0006,Y       ; Offset minus two.
08:CE78   8  16   STA $2A,X
08:CE7A   8  16   JSR $CEB5
08:CE7D   8  16   BNE $08:CEA5
08:CE7F   8  16   LDY $20,X
08:CE81   8  16   LDA $0006,Y
08:CE84   8  16   SEC
08:CE85   8  16   SBC $0008,Y       ; Radius 19.
08:CE88   8  16   CLC
08:CE89   8  16   ADC $0009,Y       ; Inset five.
```

### 08:D256

Integer-only floor correction.

```asm
; Source    M   X   Instruction       Interpretation
08:D256  16  16   LDA $08
08:D258  16  16   AND #$007F
08:D25B  16  16   CLC
08:D25C  16  16   ADC $08,X
08:D25E  16  16   SEC
08:D25F  16  16   SBC $00
08:D261  16  16   STA $08,X         ; Y 686 at each of the three contacts.
08:D263  16  16   SEP #$20
08:D265   8  16   STZ $2F,X         ; Use ordinary lookahead after the first.
08:D267   8  16   LDA #$01
08:D269   8  16   RTS
```

### 07:BC8B

Finish a recovery jump.

```asm
; Source    M   X   Instruction       Interpretation
07:BC8B   8   8   LDA $0F
07:BC8D   8   8   BPL $07:BCBF
07:BC8F   8   8   JSR $C090         ; Check floor before distance.
07:BC92   8   8   BEQ $07:BC99
07:BC94   8   8   JSR $BFE4
07:BC97   8   8   BCC $07:BCA8      ; The measured jump branches to collection on 264.
```

### 07:BCA8

Jump collection.

```asm
; Source    M   X   Instruction       Interpretation
07:BCA8   8   8   LDA #$18
07:BCAA   8   8   STA $02
07:BCAC   8   8   STZ $03
07:BCAE   8   8   LDA #$80
07:BCB0   8   8   TRB $3A           ; Clear separation now.
07:BCB2   8   8   LDA #$01
07:BCB4   8   8   TSB $3A
07:BCB6   8   8   LDA #$0B
07:BCB8   8   8   JSL $08C690       ; Select script $0B with approach facing retained.
07:BCBC   8   8   JMP $BFF9         ; The old projectile record is already queued.
```

### 07:BCFF

A runner tests distance before the shell floor.

```asm
; Source    M   X   Instruction       Interpretation
07:BCFF   8   8   LDA $2B
07:BD01   8   8   BIT #$03
07:BD03   8   8   BNE $07:BD0F
07:BD05   8   8   JSR $BFE4         ; Range first if unobstructed.
07:BD08   8   8   BCS $07:BD21
07:BD0A   8   8   JSR $C090         ; A first floor bit suffices, even before any bounce response.
07:BD0D   8   8   BNE $07:BD12
07:BD0F   8   8   STZ $03           ; No floor in the near control forces a retry.
07:BD11   8   8   RTS
```

### 07:BD12

Run collection.

```asm
; Source    M   X   Instruction       Interpretation
07:BD12   8   8   LDA #$18
07:BD14   8   8   STA $02
07:BD16   8   8   STZ $03
07:BD18   8   8   LDA $39
07:BD1A   8   8   EOR #$40          ; Flip the approach facing.
07:BD1C   8   8   STA $39
07:BD1E   8   8   JMP $BFF9         ; Remove without selecting the new frame until the next visit.
```

### 07:BD26

Common rejoin initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:BD26   8   8   LDX $03
07:BD28   8   8   BNE $07:BD3B
07:BD2A   8   8   INC $03
07:BD2C   8   8   LDA #$80
07:BD2E   8   8   TRB $3A           ; First clear of separation on the runner route.
07:BD30   8   8   LDA #$01
07:BD32   8   8   TSB $3A
07:BD34   8   8   LDA #$0B
07:BD36   8   8   JSL $08C690       ; Select the new script on the visit after collection.
07:BD3A   8   8   RTS
```

### 07:BFE4

Accept integer shell X minus body X from minus sixteen to plus fifteen.

```asm
; Source    M   X   Instruction       Interpretation
07:BFE4   8   8   REP #$30
07:BFE6  16  16   LDX $1F56
07:BFE9  16  16   LDA $0005,X
07:BFEC  16  16   SEC
07:BFED  16  16   SBC $05
07:BFEF  16  16   CLC
07:BFF0  16  16   ADC #$0010
07:BFF3  16  16   CMP #$0020        ; The two successful runner deltas are +15 and minus 15.
07:BFF6  16  16   SEP #$30
07:BFF8   8   8   RTS
```

### 07:C090

Read the last terrain flag regardless of the movement phase.

```asm
; Source    M   X   Instruction       Interpretation
07:C090   8   8   REP #$10
07:C092   8  16   LDX $1F56
07:C095   8  16   LDA $002B,X
07:C098   8  16   BIT #$04          ; Clearing this bit alone prevents the near-runner control from collecting.
07:C09A   8  16   SEP #$10
07:C09C   8   8   RTS
```

### 07:BFF9

Shell removal preserves the record source fields.

```asm
; Source    M   X   Instruction       Interpretation
07:BFF9   8   8   REP #$30
07:BFFB  16  16   LDX $1F56
07:BFFE  16  16   STZ $0000,X       ; Clear status and mode.
07:C001  16  16   STZ $0002,X       ; Clear action and substep. The queue entry is unaffected.
07:C004  16  16   SEP #$30
07:C006   8   8   RTS
```

### 00:D8DA

The shell submits on queue four.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE
00:D8E1   8   8   ASL A
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC
00:D8E6  16   8   STA $07C0,X       ; Store the live slot address before dispatching the body.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB         ; Count one on collection.
00:D8EE   8   8   RTL
```

### 00:D3B3

The CPU packer can still read the cleared slot.

```asm
; Source    M   X   Instruction       Interpretation
00:D3B3   8  16   STZ $0E
00:D3B5   8  16   LDA #$00
00:D3B7   8  16   XBA
00:D3B8   8  16   LDA $0E
00:D3BA   8  16   CMP $EB           ; Count zero on the next visit.
00:D3BC   8  16   BCS $00:D3CA
00:D3BE   8  16   ASL A
00:D3BF   8  16   TAY
00:D3C0   8  16   LDX $07C0,Y       ; Read $1318 even though its header is clear.
00:D3C3   8  16   JSR $D42A         ; Frame $2D reaches the packer after the body.
00:D3C6   8  16   INC $0E
00:D3C8   8  16   BRA $00:D3B5
```

## Sources

- `docs/parity/native-snail-shell/detached.md`
- `docs/parity/native-snail-shell/README.md`
- `docs/parity/native-snail-capture/crossings.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-shared-07bd21.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailShellControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `tools/parity/test_x2_snail_detached.py`

## Open questions

- An admitted mine at the exposed strip starts the trace. Weapon, projectile and body passes retain native order. Player motion is external. The base and mirrored cases reserve on 100, initialize on 101 and reverse one visit after the wall result, with no change to facing.
- The prior-volley variant holds the player-contact gate until the mine. Its first projectile leaves 192/256 in +$07. At 113 the native packer sees Y 678 rather than the cleared-fraction control's Y 677. Both reach the same integer rest Y but differ below the pixel. No derived pose or graphics data are needed.
- At the run and jump decision the tests vary the frame low bit. Both routes pack the shell on the same visit that the body clears its header. The queue has already received the pointer. The following pass omits it. This is CPU submission order only.
- Forced overlap near a bouncing shell and a combined floor and side mask isolate priority. Neither diagnostic positions the player or establishes normal frequency of those conditions.
