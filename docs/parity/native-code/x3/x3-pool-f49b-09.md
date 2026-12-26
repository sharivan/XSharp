# X3 — Intro dual-window controller in the type 0 pool

The two X3 type 0 ID $09 records share a single controller guarded by $1F56. Stage 00 uses $3C:CE4B -> $3C:CE6B. Records $3C:CEB8 and $3C:CED8 match native package indices 10 and 14, subtype 0, flags 4, positions (3072,1120) and (3296,1120). The handler takes a pair of coordinates from a separate subtype table, oscillates an angle, prepares two window boundaries using a WRAM call and alternates the destination buffers with clock parity. A change to $1F18 or a signed low-byte test against background Y terminate the effect.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 0 stage object direct page | +$00 | 1 | Occupancy and alternate-update status. Bit 7 admits the alternate dispatch. | `80:DACA`, `80:DACE`, `02:D92A` |
| Type 0 stage object direct page | +$01 | 1 | State byte indexing three bank $01 words at offsets 0, 2, 4. | `01:E5D5`, `01:E644`, `01:E665` |
| Type 0 stage object direct page | +$0A | 1 | Local ID $09 selects word $80:F4AD. | `80:DB00` |
| Type 0 stage object direct page | +$0B | 1 | Subtype zero on both records. A mask keeps the low byte of a 16-bit read before shifting by two. | `01:E61D`, `01:E61F` |
| Type 0 stage object direct page | +$0C | 2 | Optional link to a byte in bank $7E cleared on event-aware retirement. | `02:D91B`, `02:D924` |
| Type 0 stage object direct page | +$0E | 1 | Bit 7 is cleared before dispatch. The alternate update path can instead submit an already flagged object. | `80:DAD5`, `80:DAFE` |
| Type 0 stage object direct page | +$26 | 1 | Angle byte wrapping modulo 256, used as an unsigned value by the parameter builder. | `01:E65D`, `01:E6AD`, `01:E6F5` |
| Type 0 stage object direct page | +$27 | 1 | Signed direction byte. Starts at -1. Reverses at -97 and 96 when uninterrupted. | `01:E661`, `01:E6A9`, `01:E6C2` |
| Type 0 stage object direct page | +$28 | 2 | First tuple word, 1152 for subtype zero. Passed to $7F86. | `01:E628`, `01:E720` |
| Type 0 stage object direct page | +$2A | 2 | Second tuple word, 1120 for subtype zero. Passed to $7F89. | `01:E62D`, `01:E725` |
| Type 0 stage object direct page | +$2C | 1 | Snapshot of $1F18. Mismatch triggers owned retirement. | `01:E640`, `01:E66B` |
| Type 0 stage object direct page | +$2D | 2 | Initialized as a word difference. Active code rewrites and tests the low byte alone, using it as the loop bound. | `01:E633`, `01:E675`, `01:E7F4`, `01:E80A`, `01:E836` |
| Type 0 stage object direct page | +$2F | 1 | Setup delay. Saturates at three, first applying the register writes on call four. | `01:E5EE`, `01:E6C9`, `01:E6CF` |
| Shared low RAM | +$1F56 | 1 | Nonzero rejects another type 0 ID $09. The admitted owner clears it on its own exit path. | `01:E5E0`, `01:E5EB`, `01:E693` |
| Shared low RAM | +$8ED | 14 | Two seven-byte setup records. The heads at $08ED and $08F4 are cleared during setup and teardown, set during active updates. | `01:E5F6`, `01:E5FC`, `01:E647`, `01:E64A`, `01:E687`, `01:E68A`, `01:E743` |
| Shared low RAM | +$95C | 14 | Parity-dependent descriptor destination. Odd branch overwrites only eight bytes of the fourteen-byte region. | `01:E7E9`, `01:E7EF`, `01:E815`, `01:E81B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F4AD` | `F5 F4` | `80` | `80:F4F5` | `80:DB04` | Local ID $09 times two selects this veneer. The dispatch reads a 16-bit address in bank $80. |
| `80:F4F6` | `D5 E5 01` | encoded | `01:E5D5` | `80:F4F5` | 24-bit entry of the slot controller. |
| `01:E5DA` | `E0 E5` | `01` | `01:E5E0` | `01:E5D7` | Byte offset $00 in the program-bank table at $E5DA. Claim and initialize. |
| `01:E5DC` | `47 E6` | `01` | `01:E647` | `01:E5D7` | Byte offset $02 in the program-bank table at $E5DA. Prime the hardware and counters. |
| `01:E5DE` | `68 E6` | `01` | `01:E668` | `01:E5D7` | Byte offset $04 in the program-bank table at $E5DA. Update or retire. |
| `01:E5E6` | `17 D9 02` | encoded | `02:D917` | `01:E5E5` | Duplicate cleanup. |
| `01:E69A` | `17 D9 02` | encoded | `02:D917` | `01:E699` | Owner cleanup. |
| `01:E73B` | `A3 26 7E` | encoded | `7E:26A3` | `01:E73A` | WRAM service entry. |
| `01:E67A` | `9D E6` | `01` | `01:E69D` | `01:E679` | Angle update. |
| `01:E67D` | `C9 E6` | `01` | `01:E6C9` | `01:E67C` | Delayed setup. |
| `01:E680` | `F0 E6` | `01` | `01:E6F0` | `01:E67F` | Parameter builder. |
| `01:E683` | `D8 E7` | `01` | `01:E7D8` | `01:E682` | Alternate buffer pairs. |
| `01:E697` | `43 E7` | `01` | `01:E743` | `01:E696` | Common teardown. |
| `01:E70C` | `10 E7` | `01` | `01:E710` | `01:E70B` | WRAM parameter marshaling. |
| `01:E740` | `43 E7` | `01` | `01:E743` | `01:E73F` | External teardown. |
| `05:8CB8` | `3F E7 01` | encoded | `01:E73F` | `05:8CB7` | External call to the reset veneer. |
| `80:DAAD` | `F0 DA` | `80` | `80:DAF0` | `80:DAAC` | Normal slot dispatch prologue. |
| `80:DAD1` | `FA DA` | `80` | `80:DAFA` | `80:DAD0` | Alternate dispatch without position backup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB00

Dispatch through $F49B

```asm
; Source    M   X   Instruction       Interpretation
80:DB00   8   8   LDA $0A           ; Use +$0A from the active slot in direct page. Eight-bit A and index registers select a word by doubling the local ID.
80:DB02   8   8   ASL A
80:DB03   8   8   TAX
80:DB04   8   8   JMP ($F49B,X)     ; Index bank $80 words with the doubled byte. These are type 0 stage objects.
```

### 80:F4F5

Veneer for local ID $09

```asm
; Source    M   X   Instruction       Interpretation
80:F4F5   8   8   JSL $01E5D5       ; Long call preserving the slot direct page.
80:F4F9   8   8   RTS               ; The target returns long. Resume the pool caller with RTS.
```

### 80:DAC2

Conditional stage-object update

```asm
; Source    M   X   Instruction       Interpretation
80:DAC2   8   8   REP #$20
80:DAC4  16   8   LDA #$1518        ; Start at $1518.
80:DAC7  16   8   TCD               ; D is the current slot.
80:DAC8  16   8   SEP #$30
80:DACA   8   8   LDA $00
80:DACC   8   8   BEQ $80:DADD      ; Skip zero status.
80:DACE   8   8   BPL $80:DAD5      ; Only a negative status takes this dispatch path.
80:DAD0   8   8   JSR $DAFA         ; Enter after the previous-position stores.
80:DAD3   8   8   BRA $80:DADD
```

### 80:DAD5

Advance the alternate slot scan

```asm
; Source    M   X   Instruction       Interpretation
80:DAD5   8   8   LDA $0E
80:DAD7   8   8   BPL $80:DADD      ; A nonnegative +$0E skips the submission helper.
80:DAD9   8   8   JSL $02D611
80:DADD   8   8   LDA $1F28
80:DAE0   8   8   BEQ $80:DAAF      ; A clear $1F28 returns to the other scan tail.
80:DAE2   8   8   REP #$21
80:DAE4  16   8   TDC
80:DAE5  16   8   ADC #$0030        ; Advance by $30.
80:DAE8  16   8   CMP #$1818        ; Exclusive end $1818 gives sixteen slots.
80:DAEB  16   8   BCC $80:DAC7
80:DAED  16   8   SEP #$30
80:DAEF   8   8   RTS
```

### 80:DAF0

Normal and alternate dispatch prologues

```asm
; Source    M   X   Instruction       Interpretation
80:DAF0   8   8   REP #$20
80:DAF2  16   8   LDA $05
80:DAF4  16   8   STA $22           ; Save integer X.
80:DAF6  16   8   LDA $08
80:DAF8  16   8   STA $24           ; Save integer Y.
80:DAFA  16   8   SEP #$20          ; Alternate entry joins here.
80:DAFC   8   8   LDA #$80
80:DAFE   8   8   TRB $0E           ; Clear bit 7 of +$0E before the ID lookup.
```

### 01:E5D5

Window controller state dispatch

```asm
; Source    M   X   Instruction       Interpretation
01:E5D5   8   8   LDX $01           ; Use the raw even state as a byte offset.
01:E5D7   8   8   JMP ($E5DA,X)     ; Jump through three bank $01 words.
```

### 01:E5E0

Singleton admission

```asm
; Source    M   X   Instruction       Interpretation
01:E5E0   8   8   LDA $1F56         ; Read shared byte $1F56.
01:E5E3   8   8   BEQ $01:E5E9
01:E5E5   8   8   JML $02D917       ; Retire a duplicate via $02:D917 without tearing down another slot's state.
```

### 01:E5E9

Initialize records and working storage

```asm
; Source    M   X   Instruction       Interpretation
01:E5E9   8   8   LDA #$01
01:E5EB   8   8   STA $1F56         ; Claim the shared flag.
01:E5EE   8   8   STZ $2F           ; Reset delayed register setup.
01:E5F0   8   8   REP #$30
01:E5F2  16  16   PHB               ; Preserve data bank $06 across MVN.
01:E5F3  16  16   LDX #$D7FB
01:E5F6  16  16   LDY #$08ED
01:E5F9  16  16   LDA #$000D
01:E5FC  16  16   MVN $06,$00       ; A plus one copies fourteen bytes from $06:D7FB to $00:08ED. Two packed seven-byte records reference registers $26 and $27.
01:E5FF  16  16   PLB
01:E600  16  16   LDX #$00FE
01:E603  16  16   LDA #$FFFF
01:E606  16  16   STA $7FE000,X     ; Initialize $7F:E000 and $7F:E200 to $FF.
01:E60A  16  16   STA $7FE200,X
01:E60E  16  16   LDA #$0000
01:E611  16  16   STA $7FE100,X     ; Initialize $7F:E100 and $7F:E300 to zero.
01:E615  16  16   STA $7FE300,X
01:E619  16  16   DEX
01:E61A  16  16   DEX
01:E61B  16  16   BPL $01:E603      ; 128 word iterations cover 256 bytes per page.
01:E61D  16  16   LDA $0B
01:E61F  16  16   AND #$00FF        ; Mask subtype to one byte, then multiply by four.
01:E622  16  16   ASL A
01:E623  16  16   ASL A
01:E624  16  16   TAX
01:E625  16  16   LDA $D825,X       ; Read tuple word 0 from bank $06. Subtype zero gives $0480.
01:E628  16  16   STA $28
01:E62A  16  16   LDA $D827,X       ; Word 1 is $0460.
01:E62D  16  16   STA $2A
01:E62F  16  16   SEC
01:E630  16  16   SBC $1EA0
01:E633  16  16   STA $2D           ; Initial 16-bit extent equals word 1 minus $1EA0.
01:E635  16  16   LDA #$4FDE
01:E638  16  16   STA $0300         ; Publish $4FDE at $0300.
01:E63B  16  16   SEP #$30
01:E63D   8   8   LDA $1F18
01:E640   8   8   STA $2C           ; Snapshot $1F18 for later invalidation.
01:E642   8   8   LDA #$02
01:E644   8   8   STA $01           ; Advance to mode 2.
01:E646   8   8   RTL
```

### 01:E647

Prime the window

```asm
; Source    M   X   Instruction       Interpretation
01:E647   8   8   STZ $08ED         ; Clear both record heads.
01:E64A   8   8   STZ $08F4
01:E64D   8   8   LDA #$02
01:E64F   8   8   STA $212E         ; Write $02 to main-screen window mask $212E and its shadow.
01:E652   8   8   STA $1FA9
01:E655   8   8   LDA #$FF
01:E657   8   8   STA $2126         ; Set left edge $FF and right edge zero.
01:E65A   8   8   STZ $2127
01:E65D   8   8   STZ $26           ; Initial angle zero.
01:E65F   8   8   LDA #$FF
01:E661   8   8   STA $27           ; Initial signed step -1.
01:E663   8   8   LDA #$04
01:E665   8   8   STA $01           ; Next dispatch runs mode 4.
01:E667   8   8   RTL
```

### 01:E668

Check guards and prepare one update

```asm
; Source    M   X   Instruction       Interpretation
01:E668   8   8   LDA $1F18
01:E66B   8   8   CMP $2C
01:E66D   8   8   BNE $01:E693      ; Exit if $1F18 changed.
01:E66F   8   8   LDA #$60
01:E671   8   8   SEC
01:E672   8   8   SBC $1EA0         ; 8-bit A computes $60 minus the low byte of $1EA0.
01:E675   8   8   STA $2D
01:E677   8   8   BMI $01:E693      ; Bit 7 set on the wrapped difference exits.
01:E679   8   8   JSR $E69D         ; Advance oscillation only for nonzero player health bits.
01:E67C   8   8   JSR $E6C9         ; Delay register setup by three active calls.
01:E67F   8   8   JSR $E6F0         ; Build parameters and call the WRAM routine.
01:E682   8   8   JSR $E7D8         ; Choose the destination pair by parity.
01:E685   8   8   LDA #$01
01:E687   8   8   STA $08ED         ; Set each seven-byte record head to 1.
01:E68A   8   8   STA $08F4
01:E68D   8   8   LDA #$80
01:E68F   8   8   STA $1F3F         ; Store $80 to the full global byte.
01:E692   8   8   RTL
```

### 01:E693

Owned retirement

```asm
; Source    M   X   Instruction       Interpretation
01:E693   8   8   STZ $1F56         ; Release the shared claim.
01:E696   8   8   JSR $E743         ; Reset masks and controller globals.
01:E699   8   8   JML $02D917       ; Clear the event link and slot.
```

### 01:E69D

Oscillate an eight-bit parameter

```asm
; Source    M   X   Instruction       Interpretation
01:E69D   8   8   SEP #$20
01:E69F   8   8   LDA $09FF
01:E6A2   8   8   AND #$7F
01:E6A4   8   8   BEQ $01:E6C4      ; Pause angle changes when the low seven bits of $09FF are zero. The other services still run.
01:E6A6   8   8   LDA $26
01:E6A8   8   8   CLC
01:E6A9   8   8   ADC $27
01:E6AB   8   8   AND #$FF
01:E6AD   8   8   STA $26           ; Save the signed wrapping sum before checking endpoints.
01:E6AF   8   8   LDA $26
01:E6B1   8   8   BPL $01:E6B9
01:E6B3   8   8   CMP #$A0
01:E6B5   8   8   BCC $01:E6BD      ; Negative values below $A0 as unsigned bytes reverse the step. Starting from zero, this first happens at -97.
01:E6B7   8   8   BRA $01:E6C4
```

### 01:E6B9

Positive endpoint and reversal

```asm
; Source    M   X   Instruction       Interpretation
01:E6B9   8   8   CMP #$60
01:E6BB   8   8   BMI $01:E6C4      ; Positive values below 96 keep the step.
01:E6BD   8   8   LDA $27
01:E6BF   8   8   EOR #$FF          ; Two's-complement negation of +$27 switches direction.
01:E6C1   8   8   INC A
01:E6C2   8   8   STA $27
01:E6C4   8   8   RTS
```

### 01:E6C9

Delayed register setup gate

```asm
; Source    M   X   Instruction       Interpretation
01:E6C9   8   8   LDA $2F
01:E6CB   8   8   CMP #$03
01:E6CD   8   8   BEQ $01:E6D2      ; A count of three enters setup. It stays at three thereafter.
01:E6CF   8   8   INC $2F           ; First three calls only increment.
01:E6D1   8   8   RTS
```

### 01:E6D2

Repeated register shadow writes

```asm
; Source    M   X   Instruction       Interpretation
01:E6D2   8   8   LDA #$20
01:E6D4   8   8   STA $00C5         ; Set $00C5 = $20 and zero $00C6 and $00C8.
01:E6D7   8   8   STZ $00C6
01:E6DA   8   8   STZ $00C8
01:E6DD   8   8   LDA $00C9
01:E6E0   8   8   AND #$03
01:E6E2   8   8   ORA #$82
01:E6E4   8   8   STA $00C9         ; Keep the two low bits of $00C9 and force $82.
01:E6E7   8   8   LDA $00CA
01:E6EA   8   8   ORA #$23
01:E6EC   8   8   STA $00CA         ; OR $23 into $00CA.
01:E6EF   8   8   RTS
```

### 01:E6F0

Build angle limits

```asm
; Source    M   X   Instruction       Interpretation
01:E6F0   8   8   PHP               ; Save caller widths.
01:E6F1   8   8   REP #$20
01:E6F3  16   8   SEP #$10
01:E6F5  16   8   LDA $26
01:E6F7  16   8   AND #$00FF        ; Zero-extend the wrapping angle.
01:E6FA  16   8   SEC
01:E6FB  16   8   SBC #$0010
01:E6FE  16   8   STA $7F8C         ; Angle minus 16 to $7F8C.
01:E701  16   8   CLC
01:E702  16   8   ADC #$0020
01:E705  16   8   STA $7F8F         ; Angle plus 16 to $7F8F.
01:E708  16   8   STZ $7F92         ; Zero $7F92.
01:E70B  16   8   JSR $E710
01:E70E  16   8   PLP               ; Restore caller status.
```

### 01:E70F

Return to the active update

```asm
; Source    M   X   Instruction       Interpretation
01:E70F   8   8   RTS               ; Resume at $01:E682.
```

### 01:E710

Pass seven three-byte parameters

```asm
; Source    M   X   Instruction       Interpretation
01:E710   8   8   REP #$20
01:E712  16   8   SEP #$10
01:E714  16   8   LDA $1E9D
01:E717  16   8   STA $7F80         ; Background X and Y from $1E9D and $1EA0.
01:E71A  16   8   LDA $1EA0
01:E71D  16   8   STA $7F83
01:E720  16   8   LDA $28
01:E722  16   8   STA $7F86         ; Second pair comes from the subtype tuple.
01:E725  16   8   LDA $2A
01:E727  16   8   STA $7F89
01:E72A  16   8   SEP #$20
01:E72C   8   8   LDX #$12
01:E72E   8   8   STZ $7F82,X       ; Zero each third byte from $7F94 down to $7F82 at stride three.
01:E731   8   8   DEX
01:E732   8   8   DEX
01:E733   8   8   DEX
01:E734   8   8   BPL $01:E72E
01:E736   8   8   LDA #$02
01:E738   8   8   LDY #$22
01:E73A   8   8   JSL $7E26A3       ; Call WRAM with A = 2 and Y = $22.
01:E73E   8   8   RTS
```

### 01:E73F

External cleanup veneer

```asm
; Source    M   X   Instruction       Interpretation
01:E73F   8   8   JSR $E743         ; Same reset reached by long call from $05:8CB7.
01:E742   8   8   RTL
```

### 01:E743

Reset shared window state

```asm
; Source    M   X   Instruction       Interpretation
01:E743   8   8   STZ $08ED         ; Disable both records and clear three shadow bytes.
01:E746   8   8   STZ $08F4
01:E749   8   8   STZ $00C5
01:E74C   8   8   STZ $00C6
01:E74F   8   8   STZ $00C8
01:E752   8   8   LDA #$F0
01:E754   8   8   TRB $00C9         ; Clear high nibble of $00C9.
01:E757   8   8   STZ $2127
01:E75A   8   8   LDA #$FF
01:E75C   8   8   STA $2126         ; Restore window edge pair $FF and 0.
01:E75F   8   8   LDA #$17
01:E761   8   8   STA $212E         ; Set $212E and $1FA9 to $17.
01:E764   8   8   STA $1FA9
01:E767   8   8   LDA #$13
01:E769   8   8   STA $212F         ; Set $212F and $1FAA to $13.
01:E76C   8   8   STA $1FAA
01:E76F   8   8   LDA #$80
01:E771   8   8   TRB $1F3F         ; Clear only bit 7 of $1F3F.
01:E774   8   8   RTS
```

### 01:E7D8

Even clock branch

```asm
; Source    M   X   Instruction       Interpretation
01:E7D8   8   8   PHP
01:E7D9   8   8   PHB               ; Preserve data bank for block move.
01:E7DA   8   8   LDA #$00
01:E7DC   8   8   REP #$30
01:E7DE  16  16   LDA $09CC
01:E7E1  16  16   BIT #$0001
01:E7E4  16  16   BNE $01:E810      ; Odd clock uses the other pair.
01:E7E6  16  16   LDX #$D809
01:E7E9  16  16   LDY #$095C
01:E7EC  16  16   LDA #$000D
01:E7EF  16  16   MVN $06,$00       ; Copy 14 bytes from $06:D809 to $00:095C. MVN leaves DBR zero.
01:E7F2  16  16   SEP #$30
01:E7F4   8   8   LDA $2D
01:E7F6   8   8   ASL A             ; Y starts at twice the 8-bit extent.
01:E7F7   8   8   TAY
01:E7F8   8   8   LDX #$00
01:E7FA   8   8   LDA $6800,Y
01:E7FD   8   8   STA $7FE000,X     ; Write first stream into $7F:E000,X.
01:E801   8   8   LDA $6900,Y
01:E804   8   8   STA $7FE100,X     ; Write second stream into $7F:E100,X.
01:E808   8   8   DEY
01:E809   8   8   INX
01:E80A   8   8   CPX $2D
01:E80C   8   8   BNE $01:E7FA      ; Descending Y and ascending X. Extent zero requires a complete byte wrap.
01:E80E   8   8   BRA $01:E83A
```

### 01:E810

Odd clock branch and common restore

```asm
; Source    M   X   Instruction       Interpretation
01:E810  16  16   REP #$30
01:E812  16  16   LDX #$D817
01:E815  16  16   LDY #$095C
01:E818  16  16   LDA #$0007
01:E81B  16  16   MVN $06,$00       ; The count is 7 here, copying only eight bytes from $06:D817 to $00:095C.
01:E81E  16  16   SEP #$30
01:E820   8   8   LDA $2D
01:E822   8   8   ASL A
01:E823   8   8   TAY
01:E824   8   8   LDX #$00
01:E826   8   8   LDA $6800,Y
01:E829   8   8   STA $7FE200,X     ; First stream into $7F:E200,X.
01:E82D   8   8   LDA $6900,Y
01:E830   8   8   STA $7FE300,X     ; Second into $7F:E300,X.
01:E834   8   8   DEY
01:E835   8   8   INX
01:E836   8   8   CPX $2D
01:E838   8   8   BNE $01:E826      ; Same post-test on 8-bit X.
01:E83A   8   8   PLB               ; Both paths restore DBR then P.
01:E83B   8   8   PLP
```

### 01:E83C

Return from buffer update

```asm
; Source    M   X   Instruction       Interpretation
01:E83C   8   8   RTS               ; Caller resumes with 8-bit registers.
```

### 02:D917

Event-aware retirement

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; Read the 16-bit event link.
02:D91D   8  16   BEQ $02:D928      ; A null link skips external clearing.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB
02:D924   8  16   STZ $0000,X       ; Clear one byte at $7E:X.
02:D927   8  16   PLB
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear the slot words at +$00, +$02 and +$0E.
02:D92C  16  16   STZ $02
02:D92E  16  16   STZ $0E
02:D930  16  16   SEP #$20          ; Return with 8-bit A and 16-bit index registers.
02:D932   8  16   RTL
```

### 80:DAA0

Normal scan of sixteen stage objects

```asm
; Source    M   X   Instruction       Interpretation
80:DAA0   8   8   REP #$20
80:DAA2  16   8   LDA #$1518        ; Scan from $1518.
80:DAA5  16   8   TCD               ; Set D to the current slot and restore 8-bit widths.
80:DAA6  16   8   SEP #$30
80:DAA8   8   8   LDA $00
80:DAAA   8   8   BEQ $80:DAAF
80:DAAC   8   8   JSR $DAF0         ; Nonzero status dispatches after saving the integer coordinates.
80:DAAF   8   8   LDA $1F28
80:DAB2   8   8   BNE $80:DADD      ; Switch to the alternate scan tail if $1F28 changes.
80:DAB4   8   8   REP #$21
80:DAB6  16   8   TDC
80:DAB7  16   8   ADC #$0030        ; Stride 48 bytes.
80:DABA  16   8   CMP #$1818        ; Stop at $1818.
80:DABD  16   8   BCC $80:DAA5
80:DABF  16   8   SEP #$30
80:DAC1   8   8   RTS
```

### 05:8CB7

Independent caller of the cleanup veneer

```asm
; Source    M   X   Instruction       Interpretation
05:8CB7   8   8   JSL $01E73F       ; Cross-bank caller of the shared reset. This call does not clear $1F56.
05:8CBB   8   8   JML $02D933       ; Return through a different retirement service.
```

## Sources

- `docs/levels/x3-event-review.md`
- `docs/levels/native-spatial-triggers.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `tools/parity/native_cx4_windows.py`
- `tools/parity/test_x3_cx4_windows.py`
- `docs/parity/native-cx4-windows/README.md`

## Open questions

- The controlled opening reaches this slot at D=$1518. Event placement does not establish the first accepted slot or lifetime. The second record can be discarded while $1F56 is nonzero. Other controllers also use this global. The local guard does not test ownership.
- Both placements select the first four-byte tuple. No count or bounds check here establishes a larger valid subtype range. The active extent uses only low bytes, including after the initial 16-bit subtraction. Zero selects 256 passes in the post-tested loops. The first command uses scroll (896,1024) and $09CC=$B5 after the scripted opening and supplied Right. Further visits hold the scroll fixed.
- MMXCoreLoader handles selector $09 for game Type 0, the X1 highway case. The X3 Type 2 branch at $08 is the separate Intro signal described in x3-event-review.md. Neither case implements this X3 $09 route. Both event rows remain in 00.xlevel events/native.json, but neither position appears in entities/entities.json. Runtime rendering and event parity remain unverified.
- The device study follows $7E:26A3 through command $22. The first odd copy updates eight descriptor bytes. The right pointer stays zero at the first interrupt and holds $E100 after an even copy. Hardware timing and any visible seam remain open.
