# X1 — Fire Wave $0A, shot admission and the five-step travel window

X1 USA weapon pool $80:F6A5 has no direct stage placements. Its selector $0A is the ordinary Fire Wave, identified independently by XSharp menu order and the Igloo damage research. Equipped value $08 resolves to ($08 >> 1) + 6 = $0A. Request $04 adds nine and selects $13 instead. The ordinary path charges $0010 from the weapon word, publishes $0B at $1F0D and updates total shot ownership when the slot becomes active. A zero $0C18 starts five movement calls of seven units each, then a stationary sequence. Nonzero $0C18 bypasses movement. Counting initialization as pass one, an uninterrupted slot retires on pass 11 or pass 5 respectively. These are weapon updates, not elapsed video frames. A travel start clears +$30, so surviving updates alternate the receiver gate between one and zero. Skipping travel leaves the high part intact and alternates three and two, both rejected by the standard scan until a reset. Collision responses can select phases four, six or eight. All three restore the previous +$02 and +$03 before continuing.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Child direct page | +$00 | 1 | Occupancy. Direct activation increments the free byte. Release clears it. | `81:93E8`, `81:9478`, `80:D3FB`, `83:94B7`, `82:83A5` |
| Child direct page | +$01 | 1 | Main phase byte offset. Zero initializes, two updates, and four, six or eight restore the saved state. | `83:943D`, `83:944F`, `83:94A6`, `84:9EEE`, `84:9E9D`, `84:9E7F` |
| Child direct page | +$02 | 1 | Substate zero moves, two ends. Only the nonzero environment branch sets it explicitly during setup. | `83:9499`, `83:94AA`, `83:94B2`, `83:94EB`, `82:83A7` |
| Child direct page | +$03 | 1 | Substate startup latch, reset when moving finishes. | `83:94AE`, `83:94D2`, `83:94D6`, `83:94ED`, `83:94F8`, `83:94FC` |
| Child direct page | +$04 | 3 | Horizontal coordinate with fraction at +$04. Muzzle setup changes only the integer word. | `83:9542`, `82:8241`, `82:8245`, `82:8251`, `82:8259` |
| Child direct page | +$08 | 2 | Integer Y at launch. The local movement helper changes X only. | `83:954B` |
| Child direct page | +$0A | 1 | ID local to the weapon table. The common selector overwrites the initial request-derived byte. | `81:94BC`, `81:952C`, `80:D449`, `84:9E15` |
| Child direct page | +$0F | 1 | Sequence flags. Bit seven terminates the ending step before another advance. | `84:8F44`, `83:9505` |
| Child direct page | +$11 | 1 | Player attribute bits $70 combined with $06. Bit six controls both signed X offset and speed. | `83:9475`, `83:9480`, `83:9536` |
| Child direct page | +$13 | 1 | Duration byte decremented by the shared timing helper. | `84:8F3E`, `84:8EEE` |
| Child direct page | +$14 | 2 | Timing cursor. Sequences zero and one start at $AF:C21E and $AF:C229. | `84:8F38`, `84:8EF8` |
| Child direct page | +$16 | 1 | Selector $46 for a three-byte pointer in bank $AF. | `83:949D`, `84:8F0E` |
| Child direct page | +$1A | 2 | Signed 8.8 horizontal speed, +7 or -7 per movement call. | `83:9487`, `82:8243`, `82:8249` |
| Child direct page | +$20 | 2 | Descriptor word $BF10, corresponding to offsets (0,0) and extents (10,9) in bank $86. | `83:948C` |
| Child direct page | +$30 | 1 | Receiver scan accepts only zero. Initialized to two, cleared on travel entry or phase recovery, XORed with one after each surviving step. | `83:9459`, `83:94B0`, `83:94D8`, `83:94CB`, `84:9B5F`, `84:9E8F` |
| Child direct page | +$37 | 1 | Travel timer, seeded with five on the first travel step. | `83:94DC`, `83:94E5` |
| Child direct page | +$38 | 1 | Saved substate restored after a hit. | `83:946A`, `83:94A8`, `83:94C1` |
| Child direct page | +$39 | 1 | Saved startup latch restored with the substate. | `83:946C`, `83:94AC`, `83:94C5` |
| Child direct page | +$3C | 1 | Byte offset in $86:BE39. Each pair holds an unsigned X magnitude and signed Y delta. | `81:941E`, `81:9496`, `83:9518`, `83:951A`, `83:9526` |
| Player $0BA8 | +$33 | 1 | Equipped selector $08 indexes the ordinary cost. Its half indexes the shot limit. | `81:93B6`, `81:9448`, `81:94D4`, `81:951A`, `81:9A3F` |
| Player $0BA8 | +$35 | 1 | Total owned shots at $0BDD, incremented on activation and decremented on retirement. | `81:93AB`, `81:93E6`, `81:9476`, `83:950B` |
| Player $0BA8 | +$3D | 1 | Nonzero suppresses direct activation after energy and publication. | `81:93E2`, `81:9472` |
| Player $0BA8 | +$59 | 1 | Pending request. Value four selects the additional charged cost and a different actor. | `81:94A5`, `81:94F3`, `81:9428`, `81:94A2` |
| Player $0BA8 | +$67 | 1 | Shot cap. Equipped $08 loads six from $86:BABC. | `81:9A46`, `81:93AD`, `81:943F` |
| Player $0BA8 | +$70 | 1 | Environment byte at $0C18. Terrain routines modify bit zero, while the weapon checks the whole byte. | `84:9530`, `84:955E`, `83:9492` |
| Player $0BA8 | +$7D | 1 | Charged ownership veto at $0C25. Both $08 callers check this before searching. | `81:93BC`, `81:944E`, `81:94AD` |
| Low WRAM | $1F0D | 1 | Per-update shot latch, zero or ID plus one. | `80:D21C`, `81:93B1`, `81:93CC`, `81:945E`, `84:9DD3` |
| Low WRAM | $1F8D | 2 | Energy word for equipment $08. Bits $3F00 gate admission. The arithmetic keeps 14 low bits and reasserts $C000. | `81:94D6`, `81:94D9`, `81:94ED`, `81:950F` |
| Damage receiver direct page | +$28 | 1 | Receiver class, doubled for a row displacement in bank $86. | `84:9E1E`, `84:9E25` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Player update. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Filtered pass. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Ordinary pass. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Save coordinates and dispatch. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Dispatch without the snapshot. |
| `80:F6B9` | `13 F7` | `80` | `80:F713` | `80:D44D` | Selector $0A in bank $80. |
| `80:F714` | `3D 94 83` | encoded | `83:943D` | `80:F713` | Full long-call bridge operand. |
| `83:9443` | `4D 94` | `83` | `83:944D` | `83:943F` | Initialize. |
| `83:9445` | `B2 94` | `83` | `83:94B2` | `83:943F` | Active. |
| `83:9447` | `A4 94` | `83` | `83:94A4` | `83:943F` | Restore on phase four. |
| `83:9449` | `A4 94` | `83` | `83:94A4` | `83:943F` | Restore on phase six. |
| `83:944B` | `A4 94` | `83` | `83:94A4` | `83:943F` | Restore on phase eight. |
| `83:9478` | `18 95 83` | encoded | `83:9518` | `83:9477` | Same-bank long call to the muzzle helper. |
| `83:94CE` | `D2 94` | `83` | `83:94D2` | `83:94B4` | Travel. |
| `83:94D0` | `F8 94` | `83` | `83:94F8` | `83:94B4` | End. |
| `83:94BC` | `B4 80 82` | encoded | `82:80B4` | `83:94BB` | Camera-relative position check. |
| `83:94E1` | `07 8F 84` | encoded | `84:8F07` | `83:94E0` | Select sequence zero. |
| `83:94F0` | `3E 82 82` | encoded | `82:823E` | `83:94EF` | Integrate X. |
| `83:94F4` | `EA 8E 84` | encoded | `84:8EEA` | `83:94F3` | Advance while moving. |
| `83:9501` | `07 8F 84` | encoded | `84:8F07` | `83:9500` | Select sequence one. |
| `83:950F` | `A3 83 82` | encoded | `82:83A3` | `83:950E` | Release. |
| `83:9514` | `EA 8E 84` | encoded | `84:8EEA` | `83:9513` | Advance ending flags. |
| `AF:A0D2` | `1A C2 AF` | encoded | `AF:C21A` | `84:8F1C` | Timing table word plus bank byte at $84:8F24. |
| `81:8337` | `2B 94` | `81` | `81:942B` | `81:8336` | Direct pose. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | Offset pose. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Search for a slot. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Search for a slot. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Charge and ID selection. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Charge and ID selection. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Companion check. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Companion check. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Pair overlap. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Common damage response. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Special response to entry $80. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Special response to entry $82. |
| `82:A357` | `C8 9D 84` | encoded | `84:9DC8` | `82:A356` | Alternate hit consumer. |
| `84:9DCE` | `3E 83 82` | encoded | `82:833E` | `84:9DCD` | Alternate free-slot search. |
| `84:9DFD` | `10 9E 84` | encoded | `84:9E10` | `84:9DFC` | Alternate direct damage call. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Initialize the data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB establishes the bank used for ordinary absolute table loads. Code vectors instead use their program bank.
```

### 80:D21C

Start the ordinary update by clearing the shot latch.

```asm
; Source    M   X   Instruction       Interpretation
80:D21C   8   8   STZ $1F0D         ; Permit a fresh shot this update.
80:D21F   8   8   LDX $1F15
80:D222   8   8   BEQ $80:D229      ; Choose the preceding update pass.
80:D224   8   8   JSR $D2C1
80:D227   8   8   BRA $80:D22C      ; Both routes proceed to the player.
```

### 80:D229

Update the player before the weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D229   8   8   JSR $D2B3
80:D22C   8   8   JSL $81812E       ; Run the player, which may populate a weapon slot before this scan.
80:D230   8   8   STZ $0BD4
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; A zero filter selects the ordinary pass.
80:D238   8   8   JSR $D410         ; Otherwise call the filtered pass.
80:D23B   8   8   BRA $80:D240      ; Skip over the ordinary call.
```

### 80:D23D

Ordinary call.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Scan the weapon slots.
```

### 81:812E

Establish the player direct page.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP
81:812F   8   8   PHD
81:8130   8   8   SEP #$30          ; Normalize both widths.
81:8132   8   8   PEA $0BA8
81:8135   8   8   PLD               ; Use player base $0BA8. Thus +$35 aliases $0BDD and +$70 aliases $0C18.
```

### 80:D3F3

Walk eight $40-byte weapon slots in increasing order.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; First direct page is $1228.
80:D3F8  16   8   TCD
80:D3F9  16   8   SEP #$30          ; Force narrow registers.
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip an unoccupied slot.
80:D3FF   8   8   JSR $D439         ; Save the previous position before dispatch.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040
80:D408  16   8   CMP #$1428        ; Stop before $1428.
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Filtered weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30          ; Force narrow registers before reading occupancy.
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B
80:D41C   8   8   BPL $80:D423      ; A positive occupancy byte skips the weapon routine. The ordinary spawn sets it to one.
80:D41E   8   8   JSR $D443         ; A negative byte dispatches without saving coordinates.
80:D421   8   8   BRA $80:D42B      ; Rejoin the increment.
```

### 80:D423

Conditional camera check and slot increment.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; A clear visibility bit skips the position test.
80:D427   8   8   JSL $8280B4       ; This path does not advance the weapon timer.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428        ; Use the same exclusive upper bound.
80:D434  16   8   BCC $80:D415
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Snapshot old integer coordinates in the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Preserve the old X word.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Preserve the old Y word.
```

### 80:D443

Common weapon dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D443  16   8   SEP #$20          ; Use an eight-bit accumulator. The filtered pass enters with M8 and the snapshot path falls through with M16.
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Reset visibility bit 7.
80:D449   8   8   LDA $0A           ; Double the ID in A8.
80:D44B   8   8   ASL A
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; ID $0A selects the bank $80 word at $F6A5 + $14.
```

### 80:F713

Fire Wave bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F713   8   8   JSL $83943D       ; Call the weapon via a full 24-bit operand.
80:F717   8   8   RTS               ; Return to the slot pass.
```

### 83:943D

Dispatch the main phase.

```asm
; Source    M   X   Instruction       Interpretation
83:943D   8   8   LDX $01           ; Read the phase as an even byte offset.
83:943F   8   8   JSR ($9443,X)     ; Call one of five bank $83 vectors at $9443.
83:9442   8   8   RTL               ; Return through the long-call bridge.
```

### 83:944D

Initialize the record and calculate the muzzle position.

```asm
; Source    M   X   Instruction       Interpretation
83:944D   8   8   LDA #$02
83:944F   8   8   STA $01           ; Next dispatch enters active phase two.
83:9451   8   8   LDA #$FF
83:9453   8   8   STA $10           ; Seed +$10 with $FF.
83:9455   8   8   LDA #$02
83:9457   8   8   STA $18
83:9459   8   8   STA $30           ; Seed +$30 with two.
83:945B   8   8   STZ $12
83:945D   8   8   LDA $0B9C
83:9460   8   8   AND #$0E
83:9462   8   8   BNE $83:946A      ; Only when bits $0E of $0B9C are all clear issue command $61.
83:9464   8   8   LDA #$61
83:9466   8   8   JSL $8088CD
83:946A   8   8   STZ $38           ; Clear the stored substate and its startup latch.
83:946C   8   8   STZ $39
83:946E   8   8   LDA $0BB9
83:9471   8   8   AND #$70
83:9473   8   8   ORA #$06
83:9475   8   8   STA $11           ; Compose player bits $70 with $06.
83:9477   8   8   JSL $839518       ; This is a three-byte JSL operand even though the callee is in bank $83.
```

### 83:947B

Set direction, collision descriptor and initial substate.

```asm
; Source    M   X   Instruction       Interpretation
83:947B   8   8   REP #$20
83:947D  16   8   LDA #$0700
83:9480  16   8   BIT $10           ; M16 BIT reads +$10 and +$11. V therefore sees bit 6 of +$11.
83:9482  16   8   BVS $83:9487      ; Set selects positive $0700, clear selects negative $F900.
83:9484  16   8   LDA #$F900
83:9487  16   8   STA $1A
83:9489  16   8   LDA #$BF10
83:948C  16   8   STA $20           ; Point +$20 at $BF10.
83:948E  16   8   STZ $28           ; Clear both bytes at +$28.
83:9490  16   8   SEP #$20
83:9492   8   8   LDA $0C18
83:9495   8   8   BEQ $83:949B      ; If zero leave the normal clean +$02 in place.
83:9497   8   8   LDA #$02
83:9499   8   8   STA $02           ; A nonzero environment byte skips travel.
83:949B   8   8   LDA #$46
83:949D   8   8   STA $16           ; Use selector $46.
83:949F   8   8   LDA #$80
83:94A1   8   8   STA $17           ; Set +$17 high before returning.
83:94A3   8   8   RTS
```

### 83:94A4

Recover the saved substate on three alternate phases.

```asm
; Source    M   X   Instruction       Interpretation
83:94A4   8   8   LDA #$02
83:94A6   8   8   STA $01           ; Re-enter phase two.
83:94A8   8   8   LDA $38
83:94AA   8   8   STA $02           ; Recover +$02 from +$38.
83:94AC   8   8   LDA $39
83:94AE   8   8   STA $03           ; Recover +$03 from +$39.
83:94B0   8   8   STZ $30           ; Reset +$30 and fall through to this update.
```

### 83:94B2

Process one live update and save state for recovery.

```asm
; Source    M   X   Instruction       Interpretation
83:94B2   8   8   LDX $02
83:94B4   8   8   JSR ($94CE,X)     ; Dispatch on byte offset +$02.
83:94B7   8   8   LDA $00
83:94B9   8   8   BEQ $83:94A3      ; An already released slot returns immediately at $83:94A3.
83:94BB   8   8   JSL $8280B4       ; A surviving shot always reaches the position check.
83:94BF   8   8   LDA $02
83:94C1   8   8   STA $38           ; Snapshot the new substate.
83:94C3   8   8   LDA $03
83:94C5   8   8   STA $39           ; Snapshot its startup latch.
83:94C7   8   8   LDA $30
83:94C9   8   8   EOR #$01          ; Flip only bit zero of +$30.
83:94CB   8   8   STA $30
83:94CD   8   8   RTS
```

### 83:94D2

Start the travel sequence without moving.

```asm
; Source    M   X   Instruction       Interpretation
83:94D2   8   8   LDX $03
83:94D4   8   8   BNE $83:94E5      ; Only subsequent updates decrement the timer.
83:94D6   8   8   INC $03           ; Latch the first call.
83:94D8   8   8   STZ $30           ; Reset +$30 before the common toggle.
83:94DA   8   8   LDA #$05
83:94DC   8   8   STA $37           ; Set a five-call countdown.
83:94DE   8   8   LDA #$00
83:94E0   8   8   JSL $848F07       ; Select sequence zero and return.
83:94E4   8   8   RTS
```

### 83:94E5

Move once on each countdown update.

```asm
; Source    M   X   Instruction       Interpretation
83:94E5   8   8   DEC $37
83:94E7   8   8   BNE $83:94EF      ; Skip the transition on nonzero.
83:94E9   8   8   LDA #$02
83:94EB   8   8   STA $02           ; At zero select offset two.
83:94ED   8   8   STZ $03           ; Clear its startup latch.
83:94EF   8   8   JSL $82823E       ; The fifth decrement still moves the shot.
83:94F3   8   8   JSL $848EEA       ; Advance sequence zero even on the transition.
83:94F7   8   8   RTS
```

### 83:94F8

Start the stationary ending sequence.

```asm
; Source    M   X   Instruction       Interpretation
83:94F8   8   8   LDX $03
83:94FA   8   8   BNE $83:9505      ; An initialized ending reads the current flags instead.
83:94FC   8   8   INC $03           ; Latch once.
83:94FE   8   8   LDA #$01
83:9500   8   8   JSL $848F07       ; Select sequence one. No horizontal movement occurs.
83:9504   8   8   RTS
```

### 83:9505

Test the old marker before advancing.

```asm
; Source    M   X   Instruction       Interpretation
83:9505   8   8   LDA $0F
83:9507   8   8   BPL $83:9513      ; A nonnegative marker continues.
83:9509   8   8   INC $30           ; Increment +$30 before retirement.
83:950B   8   8   DEC $0BDD         ; Decrement the total shot count once.
83:950E   8   8   JSL $8283A3       ; Clear the slot. The common tail sees occupancy zero and skips the snapshot.
83:9512   8   8   RTS
```

### 83:9513

Continue the ending sequence.

```asm
; Source    M   X   Instruction       Interpretation
83:9513   8   8   JSL $848EEA       ; A terminal marker loaded here will be consumed on the following weapon update.
83:9517   8   8   RTS
```

### 83:9518

Mirror the muzzle offset and sample player position.

```asm
; Source    M   X   Instruction       Interpretation
83:9518   8   8   LDX $3C           ; Use the stored byte offset directly. The caller has already doubled it.
83:951A   8   8   LDA $BE39,X       ; Read an unsigned horizontal magnitude from $86:BE39,X.
83:951D   8   8   STA $0000
83:9520   8   8   STZ $0001         ; Zero-extend that byte.
83:9523   8   8   STZ $0003
83:9526   8   8   LDA $BE3A,X       ; Read the signed vertical byte.
83:9529   8   8   STA $0002
83:952C   8   8   BPL $83:9531
83:952E   8   8   DEC $0003         ; Sign-extend a negative Y displacement.
83:9531   8   8   REP #$20
83:9533  16   8   LDA $0000
83:9536  16   8   BIT $10           ; Use the same paired-byte BIT as the velocity setup.
83:9538  16   8   BVS $83:953E      ; Retain the positive X displacement for bit 6 set. Otherwise negate it.
83:953A  16   8   EOR #$FFFF
83:953D  16   8   INC A
83:953E  16   8   CLC
83:953F  16   8   ADC $0BAD
83:9542  16   8   STA $05           ; Write integer X only.
83:9544  16   8   LDA $0BB0
83:9547  16   8   CLC
83:9548  16   8   ADC $0002
83:954B  16   8   STA $08           ; Write integer Y only, preserving the fractional byte.
83:954D  16   8   SEP #$20          ; Restore a narrow accumulator.
83:954F   8   8   RTL
```

### 82:823E

Integrate signed 8.8 horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21          ; Widen A and clear carry.
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A           ; Add the velocity to the fraction and the low coordinate byte.
82:8245  16   8   STA $04
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; A negative high speed byte requires sign extension.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; Propagate carry into the high X byte.
82:8251   8   8   STA $06
82:8253   8   8   PLP               ; Restore the saved status.
```

### 82:8254

Positive or zero speed return.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; The caller supplied M8 and X8.
```

### 82:8255

Negative speed continuation.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Add $FF plus the low-word carry to the high X byte.
82:8259   8   8   STA $06
82:825B   8   8   PLP               ; Restore status.
```

### 82:825C

Negative speed return.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Resume the weapon step.
```

### 82:83A3

Clear a large slot.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear occupancy and phase.
82:83A7  16   8   STZ $02           ; Clear both substate bytes for normal reuse.
82:83A9  16   8   STZ $0E           ; Clear both flags.
82:83AB  16   8   STZ $2C           ; Clear the word at +$2C.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 81:9A3F

Set the equipped shot limit.

```asm
; Source    M   X   Instruction       Interpretation
81:9A3F   8   8   LDA $33
81:9A41   8   8   LSR A             ; Halve the equipped selector before indexing.
81:9A42   8   8   TAX
81:9A43   8   8   LDA $BAB8,X       ; Value $08 reads six at $86:BABC.
81:9A46   8   8   STA $67           ; Store the admission limit in player +$67.
```

### 81:8327

Example player request with direct pose.

```asm
; Source    M   X   Instruction       Interpretation
81:8327   8   8   LDA $59
81:8329   8   8   BNE $81:8331      ; A pending request bypasses the bit test.
81:832B   8   8   LDA $3B
81:832D   8   8   BIT #$40
81:832F   8   8   BEQ $81:8339      ; Otherwise bit 6 of +$3B is required.
81:8331   8   8   LDA #$00
81:8333   8   8   CLC
81:8334   8   8   ADC $73
81:8336   8   8   JSR $942B         ; Pass the pose from +$73 to the direct setup.
```

### 81:8425

Example player request with an animation offset.

```asm
; Source    M   X   Instruction       Interpretation
81:8425   8   8   LDA $59
81:8427   8   8   BNE $81:842F      ; A pending request reaches the shot call.
81:8429   8   8   LDA $3B
81:842B   8   8   BIT #$40
81:842D   8   8   BEQ $81:8434      ; Otherwise require the same bit.
81:842F   8   8   LDA #$09
81:8431   8   8   JSR $93A8         ; Pass base nine to the offset setup.
```

### 81:93A8

Check total slots, shot latch and charged ownership before requesting a slot.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Preserve the supplied pose base in absolute scratch.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Reject when player +$35 is already at least +$67.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Reject a second published shot.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Equipped $08 has a special early test even for a normal request.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426      ; Any charged ownership at player +$7D blocks this weapon.
81:93C0   8   8   JSL $82833E       ; Search the weapon pool, returning X16.
```

### 81:93C4

Publish and activate the offset-based shot.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; Exhaustion skips the energy routine.
81:93C6   8  16   JSR $94A5         ; Call the common ID and energy selector.
81:93C9   8  16   BEQ $81:9426      ; Z set means rejected.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Publish ID plus one.
81:93CF   8  16   JSR $9FFA         ; The shared control helper preserves the wide slot index.
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; Nonzero player +$3D skips direct activation after publishing the ID.
81:93E6   8  16   INC $35           ; Increment the total owned count.
81:93E8   8  16   INC $0000,X       ; Occupy the selected slot.
81:93EB   8  16   STZ $000B,X
81:93EE   8  16   JSR $9D3D         ; The companion helper exits immediately for a nonzero weapon selection.
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y       ; The $0B entry of the byte table is one.
81:93FA   8  16   BEQ $81:9426
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07       ; Update the player sequence while preserving the slot index on the stack.
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000         ; Add the pose base to the new low marker nibble.
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Store the doubled offset to a pair of muzzle bytes.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
```

### 81:9426

Common offset path return.

```asm
; Source    M   X   Instruction       Interpretation
81:9426   8  16   SEP #$10          ; Normalize X after early and late exits.
81:9428   8   8   STZ $59           ; Consume the request even on failure.
81:942A   8   8   RTS
```

### 81:942B

Direct-pose path to the same weapon allocator.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Preserve the supplied pose base.
81:942E   8   8   LDA $809E75
81:9432   8   8   CMP $81853A
81:9436   8   8   BEQ $81:943D
81:9438   8   8   LDA #$80
81:943A   8   8   TSB $1F9E
81:943D   8   8   LDA $35           ; Check ownership against the shot limit.
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; A prior publication rejects this request.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0      ; For selector $08 any existing charged ownership blocks the shot.
81:9452   8   8   JSL $82833E       ; The search returns X16 and A8.
```

### 81:9456

Publish and activate the direct-pose shot.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; Skip energy and activation when the pool is full.
81:9458   8  16   JSR $94A5         ; Call the shared selection routine.
81:945B   8  16   BEQ $81:94A0      ; Reject on Z set.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Publish actor ID plus one.
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; Nonzero player +$3D again diverts the normal slot activation.
81:9476   8  16   INC $35           ; Count the accepted slot.
81:9478   8  16   INC $0000,X       ; Set its occupancy.
81:947B   8  16   STZ $000B,X
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y       ; Read $86:BB1F indexed by the published value.
81:948A   8  16   BEQ $81:94A0
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Here +$3C is twice the supplied pose alone.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
81:94A0   8  16   SEP #$10          ; Normalize X before clearing the request.
81:94A2   8   8   STZ $59
81:94A4   8   8   RTS
```

### 82:833E

Find an unused weapon record.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Start at $1228.
82:8343  16  16   LDA $0000,X       ; A free record needs its first two bytes clear.
82:8346  16  16   BEQ $82:833B      ; Branch with the full slot address in X.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; Search through $13E8 inclusive.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Return one with Z clear on exhaustion.
82:8357   8  16   RTL
```

### 82:833B

Successful search.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. The successful word load also left the high accumulator byte zero.
82:833D   8  16   RTL
```

### 81:94A5

Common request admission.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Request zero or one normally bypasses charged ownership here.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Other requests require no charged ownership.
81:94B1   8  16   LDA #$00          ; Return Z set on rejection.
81:94B3   8  16   RTS
```

### 81:94B4

Write a provisional ID and inspect the equipped selector.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Keep the selected slot in wide Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X       ; Read the provisional actor using request shifted right once.
81:94BC   8  16   STA $000A,Y       ; The special weapon path will overwrite this byte.
81:94BF   8  16   BNE $81:94CE
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Zero equipment bypasses the energy calculation.
```

### 81:94D2

Pay the ordinary cost before selecting the final weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; Wide X reads player +$33 and +$34 together.
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00        ; Test the six whole energy bits.
81:94DC  16  16   BEQ $81:9533      ; No whole unit returns with Z set and no active slot.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; Subtract $0010 from the masked energy for index $08.
81:94E5  16  16   BPL $81:94EA
81:94E7  16  16   LDA #$0000        ; Clamp a negative remainder to zero.
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X       ; Restore upper bits $C000 in the stored word.
81:94F0  16  16   STZ $0004         ; Reset the charged ID offset word.
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Every request except four reaches normal ID construction directly.
```

### 81:94FD

Separate charged path.

```asm
; Source    M   X   Instruction       Interpretation
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X       ; For index $08 subtract another $02F0 after the ordinary cost.
81:9507  16  16   BPL $81:950C
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X       ; Write the clamped result with upper bits set.
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; Add nine to the final weapon ID.
```

### 81:9518

Construct and return the actual weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524      ; Only selector two has the extra parameter clear.
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A             ; Halve the equipped byte.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06
81:9528   8  16   CLC
81:9529   8  16   ADC $0004         ; Add six and the zero or nine offset.
81:952C   8  16   STA $000A,Y       ; For ordinary $08 this overwrites slot +$0A with $0A.
81:952F   8  16   LDA $000A,Y
81:9532   8  16   TYX               ; Restore the slot address. TYX sets Z from the slot address, so ID zero can also be a success.
81:9533   8  16   SEP #$20          ; SEP leaves the success or failure Z intact.
81:9535   8  16   RTS
```

### 81:9D3D

Exclude an extra allocation on this weapon.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; A nonzero equipped selector skips the companion logic at $81:9D41.
```

### 81:9D58

Companion helper return.

```asm
; Source    M   X   Instruction       Interpretation
81:9D58   8  16   RTS               ; No second slot is allocated for Fire Wave.
```

### 84:9B43

Scan weapon slots from a damage receiver.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79      ; Require positive low-seven-bit health.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Skip when the receiver is blocked.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Skip inactive visibility.
84:9B55   8  16   LDX #$1228        ; Start at the first player weapon.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Ignore an unoccupied record.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; The weapon +$30 must be exactly zero. A low-bit toggle alone cannot enable a value of two or three.
84:9B64   8  16   JSL $849C0E       ; Test the pair of collision descriptors and positions.
84:9B68   8  16   BCC $84:9B6D      ; No contact advances the search.
84:9B6A   8  16   JMP $9E10         ; Carry set transfers to damage processing with X16.
```

### 84:9B6D

Advance the receiver scan and return a miss.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance by one $40-byte record.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428        ; Stop before $1428.
84:9B77  16  16   BCC $84:9B58
84:9B79  16  16   SEP #$30          ; Normalize width and return zero.
84:9B7B   8   8   LDA #$00
84:9B7D   8   8   RTL
```

### 84:9E10

Resolve the weapon and damage class.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the 16-bit address of the shot.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Keep its ID in scratch.
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the receiver class, not the shot ID.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Read a relative row displacement at $86:EF37.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon byte index directly.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; For receiver $11, $0226 + $0A selects $86:F167 and reads three.
84:9E43   8  16   BPL $84:9E53      ; Nonnegative values are direct damage.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Negative entries dispatch a separate response through program bank $84.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Direct damage entry.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; Zero clears a result byte.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; ID $0A bypasses the special $19 and $1A command.
```

### 84:9E69

A surviving receiver writes weapon phase eight.

```asm
; Source    M   X   Instruction       Interpretation
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the row value from low-seven-bit health.
84:9E71   8  16   BMI $84:9E94
84:9E73   8  16   BEQ $84:9E94      ; Zero or negative takes the defeated path.
84:9E75   8  16   STA $27           ; Store remaining health.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Set weapon phase eight.
84:9E82   8  16   STZ $0002,X       ; Reset the two working substate bytes. The saved pair is separate.
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X       ; Ordinary $0A also increments the weapon collision gate.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Defeated receiver writes phase six.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear receiver health.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Phase six uses the same recovery handler as phase eight.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Set the receiver high bit on both direct-damage paths.
```

### 84:8F07

Resolve the time sequence from the weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the requested substate sequence.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Use three times selector $46 as the long-pointer offset.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read the word at $AF:A0D2.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; The following bank byte supplies $AF.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Sequence zero uses displacement four and sequence one uses $0F.
84:8F36  16  16   ADC $14
84:8F38  16  16   STA $14           ; Store the resulting timing cursor. The advance path reaches this word store with X8.
```

### 84:8F3A

Transfer duration and flags.

```asm
; Source    M   X   Instruction       Interpretation
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Set the entry countdown.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Update the flag byte tested by the ending routine.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore the caller data bank.
84:8F50   8   8   PLP               ; Restore saved widths.
```

### 84:8F51

Return from the timing service.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Calls from the projectile itself restore M8 and X8.
```

### 84:8EEA

Hold or advance a timing entry.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement once per call.
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero remainder preserves the current flags.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; On expiry advance three bytes.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; A nonnegative old marker continues directly. The ending routine frees the shot before a negative old marker could loop.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)
84:8F05  16   8   BRA $84:8F38
```

### 84:9529

One terrain branch clears the environmental bit.

```asm
; Source    M   X   Instruction       Interpretation
84:9529   8  16   LDA $1F1C
84:952C   8  16   BEQ $84:953F      ; Only the active $1F1C path changes the player.
84:952E   8  16   LDA #$01
84:9530   8  16   TRB $0C18         ; Clear bit zero at player +$70.
84:9533   8  16   LDY #$0040
84:9536   8  16   STY $0BC6
84:9539   8  16   LDY #$FA80
84:953C   8  16   STY $0C07         ; This path also writes $FA80 to $0C07.
84:953F   8  16   LDA #$00
84:9541   8  16   RTS
```

### 84:9557

A paired terrain branch sets the environmental bit.

```asm
; Source    M   X   Instruction       Interpretation
84:9557   8  16   LDA $1F1C
84:955A   8  16   BEQ $84:9572      ; Skip external writes when $1F1C is zero.
84:955C   8  16   LDA #$01
84:955E   8  16   TSB $0C18         ; Set bit zero without changing any other bits.
84:9561   8  16   LDA #$21
84:9563   8  16   STA $0BC6
84:9566   8  16   LDY #$FD40
84:9569   8  16   STY $0C07         ; The associated word at $0C07 becomes $FD40.
84:956C   8  16   LDY #$FF00
84:956F   8  16   STY $0C09
84:9572   8  16   LDA #$00
84:9574   8  16   RTS
```

### 84:9EE9

Special response at offset zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000         ; Recover the saved weapon record.
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Request phase four and clear its working substate.
84:9EF1   8  16   STZ $0002,X
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE
84:9EFB   8  16   INC $0030,X       ; Increase the collision gate except for ID $1D.
84:9EFE   8  16   STZ $0004         ; Clear the ordinary result.
84:9F01   8  16   INC $0005
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2
84:9F0A   8  16   RTS
```

### 84:9F0B

Special response at offset two.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000         ; Restore the record address.
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Select phase eight.
84:9F13   8  16   RTS
```

### 82:A34D

Distinguish a consumer of the published shot code.

```asm
; Source    M   X   Instruction       Interpretation
82:A34D   8   8   LDA $3D
82:A34F   8   8   BEQ $82:A35C
82:A351   8   8   LDA $1F0D         ; Read the published ID plus one when the receiver flag allows it.
82:A354   8   8   BEQ $82:A35C
82:A356   8   8   JSL $849DC8       ; Invoke the alternate hit routine without a normal weapon dispatch.
82:A35A   8   8   BRA $82:A362
```

### 84:9DC8

Alternate hit setup starts from the same pool.

```asm
; Source    M   X   Instruction       Interpretation
84:9DC8   8   8   PHP
84:9DC9   8   8   SEP #$20
84:9DCB   8   8   REP #$10
84:9DCD   8  16   JSL $82833E       ; Search for a free record with X16 already set.
84:9DD1   8  16   BNE $84:9E0E      ; A full pool skips processing.
84:9DD3   8  16   LDA $1F0D
84:9DD6   8  16   DEC A             ; Recover the ID by subtracting one.
84:9DD7   8  16   BMI $84:9DD7
84:9DD9   8  16   STA $000A,X       ; Writing the ID alone does not mark the record occupied.
```

### 84:9DFB

Alternate hit processing.

```asm
; Source    M   X   Instruction       Interpretation
84:9DFB   8  16   PHX               ; Preserve the wide slot address.
84:9DFC   8  16   JSL $849E10       ; Call the receiver damage routine directly, independently of the normal +$00 increment.
```

## Sources

- `tools/parity/native_dispatch.py`
- `docs/parity/x1-charge-admission.md`
- `tools/parity/extract_x1_arm_buster.py`
- `tools/parity/extract_x1_basic_buster.py`
- `tools/parity/extract_armor_source.py`
- `docs/parity/x1-breakables-source.json`
- `XSharp.Tests/IglooWeaponPolicyTests.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `tools/parity/extract_breakable_source.py`

## Open questions

- The measured branch counts assume ordinary scheduling, no collision phase override and a clean slot. The ROM branch permits several restore offsets. The full set of external writers and hit outcomes was not traced.
- The normal data bank is $86 from startup. The energy lookup uses a wide X load of player +$33 and +$34. Address calculations here assume the ordinary zero high byte. No malformed-state behavior is assumed.
- The player-state and damage references support the name. No emulation, screen comparison or XSharp gameplay parity run was performed.
- Terrain handlers set or clear bit zero of $0C18. The test here checks the entire byte. Environmental and alternate-hit behavior still needs a scene trace.
