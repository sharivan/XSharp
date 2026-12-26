# X1 — Player shot $05, eight-step velocity cycle and reversal

Player-weapon selector $05 is a real dispatch entry. A normal player request that produces it was not established. The reviewed release levels map to $00, $04, $08, $02 and $01, which give base selectors $00, $02, $03, $01 and $00 before the zero-to-six exception. The special-weapon path substitutes higher selectors. The documented ordinary and upgraded buster paths therefore cannot identify this actor by name. Given an active slot, setup takes the launch position from the player and initializes an eight-step velocity cycle. With stable facing and no interruption, the vector components cancel over eight moves, leaving 48 pixels of horizontal travel and no net vertical change. Phase four reverses that drift and adds 24 pixels of upward motion per eight moves. Phase six resumes without reversal. Phase eight or zero visibility retires the slot and decrements $0BDD only.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player-shot $05 slot at $1228 plus $40 times index | +$00 | 1 | Nonzero activity runs the ordinary pass. Only negative values run the alternate callback. | `80:D3FB`, `80:D3FD`, `80:D418`, `80:D41C`, `81:93E8`, `81:9478` |
| Player-shot $05 slot at $1228 plus $40 times index | +$01 | 1 | Even phase offset. Setup writes two. Reversal four falls into six, which also restores two. Eight releases. | `81:A408`, `81:A54E`, `81:A4B1`, `81:A4B8`, `84:9EEE`, `84:9E7F`, `84:9E9D` |
| Player-shot $05 slot at $1228 plus $40 times index | +$04 | 3 | 16.8 X. Launch sets only the integer word at +$05. Movement applies signed VX including the fraction. | `81:A598`, `82:820D`, `82:8211`, `82:821E` |
| Player-shot $05 slot at $1228 plus $40 times index | +$07 | 3 | 16.8 Y. Launch sets +$08 and movement subtracts signed VY. | `81:A5A7`, `82:8223`, `82:8227`, `82:823A` |
| Player-shot $05 slot at $1228 plus $40 times index | +$0A | 1 | Pool-local ID. The directory doubles this byte and the launch helper distinguishes ID one from all others. | `80:D449`, `80:D44B`, `81:A554`, `81:A59A`, `81:94BC`, `81:94CB`, `81:952C` |
| Player-shot $05 slot at $1228 plus $40 times index | +$0E | 1 | Visibility flags. Phase two retires immediately if the refreshed byte is zero. | `80:D447`, `81:A48B`, `81:A48F`, `81:A491` |
| Player-shot $05 slot at $1228 plus $40 times index | +$11 | 1 | Player attribute mask $70 OR four for this selector. Bit six controls both the angular direction and horizontal base sign. | `81:A562`, `81:A565`, `81:A56A`, `81:A43C`, `81:A471` |
| Player-shot $05 slot at $1228 plus $40 times index | +$16 | 1 | Sequence group eight. Setup requests sequence five. | `81:A433`, `81:A435`, `81:A437` |
| Player-shot $05 slot at $1228 plus $40 times index | +$1A | 4 | Two signed 8.8 velocity words. Replace both from table components and add the two base words on every phase-two update. | `81:A465`, `81:A46D`, `81:A47C`, `81:A483`, `81:A487` |
| Player-shot $05 slot at $1228 plus $40 times index | +$20 | 2 | Data-bank collision pointer $BE35. | `81:A426`, `81:A429` |
| Player-shot $05 slot at $1228 plus $40 times index | +$22 | 4 | Previous integer X and Y from the ordinary wrapper. The alternate entry starts after these writes. | `80:D43D`, `80:D441`, `80:D41E` |
| Player-shot $05 slot at $1228 plus $40 times index | +$30 | 1 | Hit gate tested by the weapon scanner. Setup clears it, reversal and retirement increment it. | `81:A56C`, `81:A4AD`, `81:A4B8`, `84:9B5F`, `84:9B62`, `84:9EFB`, `84:9E8F` |
| Player-shot $05 slot at $1228 plus $40 times index | +$37 | 1 | Index starts at zero. Right visits 4, 8, 12, 16, 20, 24, 28, 0. Left visits 28, 24, 20, 16, 12, 8, 4, 0. | `81:A41B`, `81:A440`, `81:A44E`, `81:A458` |
| Player-shot $05 slot at $1228 plus $40 times index | +$38 | 2 | Horizontal base velocity, +$0600 at setup, negated in phase four, then adjusted for facing during flight. | `81:A422`, `81:A46F`, `81:A47A`, `81:A49A`, `81:A4A0` |
| Player-shot $05 slot at $1228 plus $40 times index | +$3A | 2 | Vertical base, zero initially and +$0300 after reversal. | `81:A424`, `81:A47E`, `81:A481`, `81:A4A5` |
| Player-shot $05 slot at $1228 plus $40 times index | +$3C | 1 | Byte index for the launch offset pair. The initializer consumes it directly. | `81:A56E`, `81:A570`, `81:A57C`, `81:941E`, `81:9496` |
| Data bank $86 | $BE35 | 4 | Displacement (0,0), extents (11,11). This four-byte collision region precedes the offset table. | `81:A426`, `81:A429` |
| Data bank $86 | $BE39 | 2 | First launch pair (16,-3). At byte index two it becomes (25,-6). Horizontal magnitude mirrors according to facing. Vertical displacement is sign-extended. | `81:A570`, `81:A57C`, `81:A584`, `81:A58E` |
| Data bank $86 | $EEB7 | 128 | 32 pairs of signed 16-bit vector components. This selector samples every fourth row, scales by eight and adds the directed base. The pair at index four is ($0169,$0169). | `81:A45A`, `81:A45F`, `81:A465`, `81:A467`, `81:A46D` |
| Player direct page $0BA8 | +$35 | 1 | Outstanding shot count, also addressed as $0BDD. Both firing paths increment it on activation and this selector decrements it at retirement. | `81:93E6`, `81:9476`, `81:A4BA` |
| Player direct page $0BA8 | +$59 | 1 | Shot request halved for tentative selector lookup. Both helpers clear it even on failure. | `81:94A5`, `81:94B5`, `81:94B7`, `81:9428`, `81:94A2`, `80:92B2` |
| Player direct page $0BA8 | +$7D | 1 | Charged-ownership gate at $0C25. This selector neither increments it in setup nor decrements it on release. | `81:94AD`, `81:94AF`, `81:A418`, `81:A4BA` |
| Player direct page $0BA8 | +$3D | 1 | Nonzero suppresses activation after marker publication. | `81:93E2`, `81:93E4`, `81:9472`, `81:9474` |
| Low WRAM | $1F0D | 1 | One-based marker written before activation. A six would correspond to selector five on these paths. | `81:93CC`, `81:945E`, `81:93F1`, `81:9481`, `84:9DD3`, `84:9DD6`, `84:9DD9` |
| Data bank $86 | $BA71 | 5 | Levels zero through four give requests $00, $04, $08, $02 and $01. Halving each gives only indexes zero, one, two or four. | `81:989D`, `81:989F`, `81:98A2`, `81:94B7` |
| Data bank $86 | $BA76 | 5 | The documented five base entries are $00, $01, $02, $02 and $03. The indexed load has no bound check here. The adjacent byte at $BA7D is outside those five entries. | `81:94B7`, `81:94B8`, `81:94B9`, `81:94BC` |
| Data bank $86 | $BA7D | 1 | The literal value $05 is seven bytes past $BA76. Reading this adjacent byte would require a request of $0E or $0F with the normal zero high accumulator byte. The inspected release mapper does not output either request. | `81:94B7`, `81:94B9`, `81:94BC` |
| Player direct page $0BA8 | +$33 | 1 | Weapon index. Zero accepts the base mapping. The special-weapon path derives a replacement selector. | `81:94CE`, `81:94D0`, `81:951A`, `81:9524`, `81:952C` |
| Player direct page $0BA8 | +$5B | 1 | Charge level at the request lookup, then cleared on release. | `81:989B`, `81:989D`, `81:98A9`, `81:98CE` |
| Player direct page $0BA8 | +$67 | 1 | Quota compared to the outstanding shot count before allocation. | `81:93AD`, `81:93AF`, `81:943F`, `81:9441` |
| Receiver direct page | +$28 | 1 | Response row providing the 16-bit displacement at $86EF37 plus twice the row. The incoming player-shot ID is the byte column within it. | `84:9E1E`, `84:9E23`, `84:9E25`, `84:9E29`, `84:9E40` |
| Data bank $86 | $EF37 | 2 | Row zero displacement $0082 points to $86EFB9. Column five at $86EFBE holds $80 and therefore selects $849EE9. For row three, $00A0 plus five reaches $86EFDC with ordinary damage four. | `84:9E25`, `84:9E29`, `84:9E40`, `84:9E4B`, `84:9E6E` |
| Player-shot slot indexed by X during contact | +$33 | 4 | The two scratch words stored during hit resolution end one byte below the shot angular index. | `84:9ED3`, `84:9ED9`, `81:A458` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6AF` | `FA F6` | `80` | `80:F6FA` | `80:D44D` | The player-shot directory has two-byte entries in bank $80. |
| `80:F6FB` | `08 A4 81` | encoded | `81:A408` | `80:F6FA` | Full 24-bit long-call operand. |
| `81:A40E` | `18 A4` | `81` | `81:A418` | `81:A40A` | Offset 0 selects launch setup. |
| `81:A410` | `3C A4` | `81` | `81:A43C` | `81:A40A` | Offset 2 selects motion. |
| `81:A412` | `98 A4` | `81` | `81:A498` | `81:A40A` | Offset 4 selects reversal. |
| `81:A414` | `AF A4` | `81` | `81:A4AF` | `81:A40A` | Offset 6 selects resume. |
| `81:A416` | `B8 A4` | `81` | `81:A4B8` | `81:A40A` | Offset 8 selects retirement. |
| `81:A419` | `4C A5` | `81` | `81:A54C` | `81:A418` | Shared launch setup in bank $81. |
| `81:A42E` | `B4 80 82` | encoded | `82:80B4` | `81:A42D` | Visibility update at the launch coordinate. |
| `81:A438` | `07 8F 84` | encoded | `84:8F07` | `81:A437` | Initial sequence selection. |
| `81:A488` | `0A 82 82` | encoded | `82:820A` | `81:A487` | Position integration with P preserved. |
| `81:A48C` | `B4 80 82` | encoded | `82:80B4` | `81:A48B` | Refresh the visibility byte. |
| `81:A494` | `EA 8E 84` | encoded | `84:8EEA` | `81:A493` | Advance the sequence. |
| `81:A4BE` | `A3 83 82` | encoded | `82:83A3` | `81:A4BD` | Player-shot release helper. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Ordinary pass enters before position backup. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Alternate pass enters after position backup. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Player weapon pool. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Request mapping for the pose-dependent helper. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Same pool for the second helper. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Request mapping for the fixed-pose helper. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Restricted weapon pass. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Regular weapon pass. |
| `81:9891` | `D5 98` | `81` | `81:98D5` | `81:9890` | Action comparison gate. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Test the optional second actor on the first firing path. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Same check from the second path. |
| `81:9D4A` | `3E 83 82` | encoded | `82:833E` | `81:9D49` | Conditional extra slot search. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | The shared receiver dispatches on the shot ID and target response row. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Offset 0 selects phase-four response. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Offset 2 selects phase-eight response. |
| `83:8250` | `33 89` | `83` | `83:8933` | `83:824F` | Weapon allocator with an explicit caller-supplied selector. |
| `83:8359` | `33 89` | `83` | `83:8933` | `83:8358` | Weapon allocator with an explicit caller-supplied selector. |
| `83:8496` | `33 89` | `83` | `83:8933` | `83:8495` | Weapon allocator with an explicit caller-supplied selector. |
| `83:8937` | `3E 83 82` | encoded | `82:833E` | `83:8936` | Same pool, caller-supplied ID. |
| `84:9DCE` | `3E 83 82` | encoded | `82:833E` | `84:9DCD` | Temporary slot for contact processing. |
| `84:9DFD` | `10 9E 84` | encoded | `84:9E10` | `84:9DFC` | Shared indexed hit resolution. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D439

Snapshot position and select the callback from the player-shot table.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Save integer X at +$22.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Save integer Y at +$24.
80:D443  16   8   SEP #$20          ; Force M8, keeping X8. Ordinary entry arrives here with M16. Alternate dispatch enters with M8.
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear bit seven of the visibility byte.
80:D449   8   8   LDA $0A           ; Load the local ID at +$0A.
80:D44B   8   8   ASL A             ; Double $05 to $0A.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Use the program-bank word at $80F6A5 plus $0A.
```

### 80:F6FA

Bridge player-shot selector five to bank $81.

```asm
; Source    M   X   Instruction       Interpretation
80:F6FA   8   8   JSL $81A408       ; Call with D on the active record and M8 X8.
80:F6FE   8   8   RTS               ; Return to the player-shot scan after RTL.
```

### 81:A408

Index the five phase words by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
81:A408   8   8   LDX $01           ; Read +$01 with X8. The local slot ID is a separate field.
81:A40A   8   8   JSR ($A40E,X)     ; Read the word at $81A40E plus the unscaled even phase.
81:A40D   8   8   RTL               ; Return to the bridge after the handler RTS.
```

### 81:A418

Set launch position, base velocities, collision and sequence without moving.

```asm
; Source    M   X   Instruction       Interpretation
81:A418   8   8   JSR $A54C         ; Use the common player-shot initializer. It selects phase two and the direction-dependent player offset.
81:A41B   8   8   STZ $37           ; Start the angular index at zero.
81:A41D   8   8   REP #$20
81:A41F  16   8   LDA #$0600
81:A422  16   8   STA $38           ; Supply the signed horizontal base $0600 in 8.8 units.
81:A424  16   8   STZ $3A           ; Zero the vertical base.
81:A426  16   8   LDA #$BE35
81:A429  16   8   STA $20           ; Select collision record $86BE35.
81:A42B  16   8   SEP #$20
81:A42D   8   8   JSL $8280B4       ; Request visibility before sequence initialization.
81:A431   8   8   LDA #$08
81:A433   8   8   STA $16           ; Set group eight.
81:A435   8   8   LDA #$05
81:A437   8   8   JSL $848F07       ; Start sequence five.
81:A43B   8   8   RTS
```

### 81:A43C

For the set facing bit, advance the index by four with wrap.

```asm
; Source    M   X   Instruction       Interpretation
81:A43C   8   8   BIT $11           ; Byte BIT reads +$11 bit six into V.
81:A43E   8   8   BVC $81:A44E      ; V clear selects the opposite direction.
81:A440   8   8   LDA $37
81:A442   8   8   INC A             ; Four increments advance the index before lookup.
81:A443   8   8   INC A
81:A444   8   8   INC A
81:A445   8   8   INC A
81:A446   8   8   CMP #$1D
81:A448   8   8   BMI $81:A458      ; On the initialized cycle a negative compare result keeps values through $1C.
81:A44A   8   8   LDA #$00
81:A44C   8   8   BRA $81:A458      ; A result of $20 wraps to zero.
```

### 81:A44E

For the clear facing bit, decrement by four.

```asm
; Source    M   X   Instruction       Interpretation
81:A44E   8   8   LDA $37
81:A450   8   8   DEC A             ; Four decrements run the same cycle backward.
81:A451   8   8   DEC A
81:A452   8   8   DEC A
81:A453   8   8   DEC A
81:A454   8   8   BPL $81:A458      ; Nonnegative results need no wrap.
81:A456   8   8   LDA #$1C          ; Underflow from zero becomes $1C.
```

### 81:A458

Combine each cyclic vector with the drift, integrate and test visibility.

```asm
; Source    M   X   Instruction       Interpretation
81:A458   8   8   STA $37           ; Save the new index.
81:A45A   8   8   ASL A             ; Two shifts select four bytes per code, so successive active rows are sixteen bytes apart.
81:A45B   8   8   ASL A
81:A45C   8   8   TAX
81:A45D   8   8   REP #$20
81:A45F  16   8   LDA $EEB7,X       ; Read signed X from $86EEB7 plus X.
81:A462  16   8   ASL A
81:A463  16   8   ASL A
81:A464  16   8   ASL A
81:A465  16   8   STA $1A           ; Store the word after multiplying by eight.
81:A467  16   8   LDA $EEB9,X       ; Read signed Y from $86EEB9 plus X.
81:A46A  16   8   ASL A
81:A46B  16   8   ASL A
81:A46C  16   8   ASL A
81:A46D  16   8   STA $1C           ; Store eight times this component.
81:A46F  16   8   LDA $38
81:A471  16   8   BIT $10           ; With M16, BIT at +$10 reads bit six of +$11 into V.
81:A473  16   8   BVS $81:A479      ; Facing set keeps the horizontal base. Otherwise negate it before adding to the cyclic component.
81:A475  16   8   EOR #$FFFF
81:A478  16   8   INC A
81:A479  16   8   CLC
81:A47A  16   8   ADC $1A
81:A47C  16   8   STA $1A           ; Store final VX.
81:A47E  16   8   LDA $3A
81:A480  16   8   CLC
81:A481  16   8   ADC $1C
81:A483  16   8   STA $1C           ; Add +$3A to the cyclic Y component without a facing adjustment.
81:A485  16   8   SEP #$20
81:A487   8   8   JSL $82820A       ; Integrate X plus VX and Y minus VY, including fractional bytes. This entry bypasses acceleration.
81:A48B   8   8   JSL $8280B4       ; Recompute visibility. The shared checks require unsigned X-cameraX+32 below 320 and Y-cameraY+16 below 256.
81:A48F   8   8   LDA $0E
81:A491   8   8   BEQ $81:A4B8      ; Zero visibility takes the same retirement path as phase eight.
81:A493   8   8   JSL $848EEA       ; Advance the current sequence only if retained.
81:A497   8   8   RTS
```

### 81:A498

Reverse the base drift while retaining the angular index.

```asm
; Source    M   X   Instruction       Interpretation
81:A498   8   8   REP #$20
81:A49A  16   8   LDA $38
81:A49C  16   8   EOR #$FFFF
81:A49F  16   8   INC A
81:A4A0  16   8   STA $38           ; Negate +$38 while retaining the angular index and the old instantaneous VX until the next motion call.
81:A4A2  16   8   LDA #$0300
81:A4A5  16   8   STA $3A           ; Set the vertical base to +$0300. Positive vertical velocity is subtracted from Y.
81:A4A7  16   8   SEP #$20
81:A4A9   8   8   JSL $8280B4       ; Update visibility without moving.
81:A4AD   8   8   INC $30           ; Increment the hit gate and fall through to the phase-six entry.
```

### 81:A4AF

Resume motion on the following dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:A4AF   8   8   LDA #$02
81:A4B1   8   8   STA $01           ; Set phase two. Direct phase-six dispatch skips the reversal and hit-gate increment.
81:A4B3   8   8   JSL $848EEA       ; Advance the sequence without testing visibility or performing a position step.
81:A4B7   8   8   RTS
```

### 81:A4B8

Release the record and debit the shared counter.

```asm
; Source    M   X   Instruction       Interpretation
81:A4B8   8   8   INC $30           ; Increment the hit gate.
81:A4BA   8   8   DEC $0BDD         ; Decrement $0BDD as a byte, with no underflow guard here.
81:A4BD   8   8   JSL $8283A3       ; Clear slot words at +$00, +$02, +$0E and +$2C.
81:A4C1   8   8   RTS
```

### 81:A54C

Initialize the shot from player flags and the launch-offset index.

```asm
; Source    M   X   Instruction       Interpretation
81:A54C   8   8   LDA #$02
81:A54E   8   8   STA $01           ; Select active phase two.
81:A550   8   8   STZ $18           ; Clear +$18.
81:A552   8   8   LDY #$04
81:A554   8   8   LDA $0A
81:A556   8   8   CMP #$01
81:A558   8   8   BNE $81:A55C      ; Only selector one replaces the default four with six. This shot keeps four.
81:A55A   8   8   LDY #$06
81:A55C   8   8   STY $0000         ; Save the base attribute in absolute $0000.
81:A55F   8   8   LDX $1F7A         ; This stage byte is overwritten in X before offset lookup.
81:A562   8   8   LDA $0BB9
81:A565   8   8   AND #$70
81:A567   8   8   ORA $0000
81:A56A   8   8   STA $11           ; Combine player $0BB9 mask $70 with the base attribute at +$11.
81:A56C   8   8   STZ $30           ; Clear the hit gate.
81:A56E   8   8   LDX $3C           ; Load +$3C as a byte offset, without scaling it here.
81:A570   8   8   LDA $BE39,X       ; Read the horizontal magnitude at $86BE39 plus X.
81:A573   8   8   STA $0000         ; Store magnitude low.
81:A576   8   8   STZ $0001         ; Zero the high byte.
81:A579   8   8   STZ $0003         ; Start vertical offset high at zero.
81:A57C   8   8   LDA $BE3A,X       ; Read the adjacent vertical displacement.
81:A57F   8   8   STA $0002         ; Store its low byte.
81:A582   8   8   BPL $81:A587      ; Nonnegative values need no sign extension.
81:A584   8   8   DEC $0003         ; Negative values set the high byte to $FF.
81:A587   8   8   REP #$20
81:A589  16   8   LDA $0000
81:A58C  16   8   BIT $10           ; Word BIT tests the newly copied facing bit.
81:A58E  16   8   BVS $81:A594      ; Set means add the horizontal magnitude. Otherwise negate it.
81:A590  16   8   EOR #$FFFF
81:A593  16   8   INC A
81:A594  16   8   CLC
81:A595  16   8   ADC $0BAD
81:A598  16   8   STA $05           ; Write integer X relative to player $0BAD.
81:A59A  16   8   LDX $0A
81:A59C  16   8   CPX #$01
81:A59E  16   8   BEQ $81:A5A9      ; Selector one alone skips the ordinary Y assignment.
81:A5A0  16   8   LDA $0BB0
81:A5A3  16   8   CLC
81:A5A4  16   8   ADC $0002
81:A5A7  16   8   STA $08           ; Write player $0BB0 plus the signed Y displacement. Neither coordinate assignment overwrites the fractional byte.
81:A5A9  16   8   SEP #$20
81:A5AB   8   8   RTS
```

### 80:D3F3

Scan eight player-weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; Begin at $1228.
80:D3F8  16   8   TCD               ; Set the direct page to the current weapon slot.
80:D3F9  16   8   SEP #$30          ; Normalize widths M8 X8.
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Zero activity skips this record.
80:D3FF   8   8   JSR $D439         ; Enter the snapshot and dispatch wrapper.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Add $40 bytes.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8      ; Stop at $1428 exclusive.
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Run the alternate scan of the same weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228        ; Start at $1228.
80:D415  16   8   TCD               ; Set D.
80:D416  16   8   SEP #$30          ; Select byte registers.
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Skip inactive records.
80:D41C   8   8   BPL $80:D423      ; Positive activity bypasses the controller.
80:D41E   8   8   JSR $D443         ; Negative activity enters the same directory after the snapshot writes.
80:D421   8   8   BRA $80:D42B      ; Join the slot step.
```

### 80:D423

Refresh positive records only when their visibility high bit is set.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; A clear high bit skips the refresh.
80:D427   8   8   JSL $8280B4       ; Call visibility without advancing the phase.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040        ; Step by $40.
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415      ; Continue below $1428.
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 82:833E

Find an unoccupied leading word before mapping a shot request.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30          ; The two firing helpers and $838936 enter M8 X8. The optional and temporary searches already have X16. Force word widths.
82:8340  16  16   LDX #$1228        ; Begin at the same $1228 used by the scan.
82:8343  16  16   LDA $0000,X
82:8346  16  16   BEQ $82:833B      ; A zero leading word exits through the shared success return.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance a $40-byte record.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428
82:8351  16  16   BCC $82:8343      ; Continue below $1428.
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Return one and Z clear when all eight slots are occupied. X remains 16-bit.
82:8357   8  16   RTL
```

### 82:833B

Return the address of the first free record.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M8 and Z explicitly. X16 still addresses the record.
82:833D   8  16   RTL
```

### 82:820A

Apply the two velocity words directly to 16.8 coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; Save the caller flags and widths.
82:820B   8   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Store the fraction and low X byte after adding VX.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Nonnegative VX needs no high-byte sign extension.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Complete X by propagating the carry into its high byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C
82:8227  16   8   STA $07           ; Store the fraction and low Y byte after subtracting VY.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Start the sign extension at zero in absolute scratch.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Nonnegative VY retains zero.
82:8232   8   8   DEC $0000         ; Negative VY changes the extension to $FF.
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Complete Y with the outstanding borrow.
82:823C   8   8   PLP               ; Restore P including M8 X8 for this caller.
```

### 82:823D

Return to the phase-two visibility check.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; This shot resumes with byte registers.
```

### 81:94A5

Test request admission with D on the player and X16 on a free slot.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Request zero bypasses the charged-ownership gate.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4      ; Request one also bypasses it.
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Other requests require +$7D zero.
81:94B1   8  16   LDA #$00          ; Return zero with Z set on rejection.
81:94B3   8  16   RTS
```

### 81:94B4

Map the request before deciding whether a special weapon overrides it.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Preserve the free slot address in Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A             ; Unsigned request divided by two truncates the low bit.
81:94B8   8  16   TAX               ; X16 receives the accumulator including B, zero from the free word read.
81:94B9   8  16   LDA $BA76,X       ; Read DBR $86 at $BA76 plus that index. Index seven would read $05 at $BA7D. Normal request reachability is a separate question.
81:94BC   8  16   STA $000A,Y       ; Write the tentative selector even before the weapon-specific checks.
81:94BF   8  16   BNE $81:94CE      ; Any nonzero result skips the substitution, including a hypothetical five.
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE      ; A zero +$55 preserves selector zero.
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE      ; Nonzero +$63 does so as well.
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y       ; The exceptional zero mapping becomes six.
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; With the buster selected use the current candidate. Otherwise perform the weapon override.
```

### 81:94D2

Special-weapon admission replaces the candidate with an ID of at least seven for the documented even weapon indexes.

```asm
; Source    M   X   Instruction       Interpretation
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; Use the weapon offset in X16.
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00
81:94DC  16  16   BEQ $81:9533      ; Without a whole energy unit the masked test returns failure Z set.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X
81:94E5  16  16   BPL $81:94EA      ; Keep a nonnegative debit result. Clamp a negative result to zero.
81:94E7  16  16   LDA #$0000
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X       ; Commit the first debit with status bits set.
81:94F0  16  16   STZ $0004         ; Zero the extra selector offset.
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Only request four pays an additional cost.
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X
81:9507  16  16   BPL $81:950C      ; Clamp this second debit at zero as well.
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X       ; Commit the updated energy word.
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; Supply the charged selector offset nine.
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524      ; Only weapon index two clears the subtype here.
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X       ; Zero +$0B in the selected slot.
81:9524   8  16   LSR A             ; Halve the weapon index.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06
81:9528   8  16   CLC
81:9529   8  16   ADC $0004
81:952C   8  16   STA $000A,Y       ; Replace the selector with six plus half the weapon index plus the optional nine.
81:952F   8  16   LDA $000A,Y       ; Reload the resulting selector on success.
81:9532   8  16   TYX               ; Return the slot address through X16. This nonzero transfer sets Z clear even when the selector is zero.
81:9533   8  16   SEP #$20          ; Normalize A to eight bits with Z unchanged. A failed energy check arrives with M16, ordinary mapping with M8.
81:9535   8  16   RTS
```

### 81:93C0

Allocate for a firing path with pose-dependent offset.

```asm
; Source    M   X   Instruction       Interpretation
81:93C0   8   8   JSL $82833E       ; Both allocator outcomes return M8 X16.
```

### 81:93C4

Map a candidate, publish the firing marker and activate conditionally.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; A full pool skips mapping.
81:93C6   8  16   JSR $94A5         ; Map the pending request through the shared helper.
81:93C9   8  16   BEQ $81:9426      ; Z set skips publication.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Store selector plus one before testing +$3D.
81:93CF   8  16   JSR $9FFA         ; Call the control helper, which preserves the slot index.
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0      ; Skip the optional command when bit six is clear.
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87           ; Consume mask $40.
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD       ; Issue the control call.
81:93E0   8  16   STZ $59           ; Clear the request.
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; Nonzero +$3D prevents activation even with a published marker.
81:93E6   8  16   INC $35           ; Increment the player count at $0BDD.
81:93E8   8  16   INC $0000,X       ; Activate the free slot.
81:93EB   8  16   STZ $000B,X       ; Clear its subtype.
81:93EE   8  16   JSR $9D3D         ; Check for the separate optional actor.
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y       ; Read the pose gate through the one-based marker.
81:93FA   8  16   BEQ $81:9426      ; Zero skips the pose and +$3C writes.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50           ; Load the pose counter.
81:9400   8  16   STZ $6F           ; Clear +$6F.
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001         ; Preserve the current duration in absolute scratch.
81:9407   8  16   PHX
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07       ; Select the pose with the low flag nibble included.
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Write a doubled byte offset using the resulting pose flags.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13           ; Restore the previous duration.
81:9426   8  16   SEP #$10          ; Normalize indexes. The quota and duplicate checks can arrive X8. Allocation and mapping return X16.
81:9428   8   8   STZ $59           ; Consume the request even on failure.
81:942A   8   8   RTS
```

### 81:9452

Allocate for the second firing helper.

```asm
; Source    M   X   Instruction       Interpretation
81:9452   8   8   JSL $82833E       ; The same allocator returns M8 X16.
```

### 81:9456

Use the same mapper and a fixed pose index on the second path.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; A full pool bypasses activation.
81:9458   8  16   JSR $94A5         ; Resolve the selector.
81:945B   8  16   BEQ $81:94A0      ; Z set means admission failed.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Publish the one-based selector.
81:9461   8  16   JSR $9FFA         ; Issue the control helper with X preserved.
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472      ; Skip the optional command if bit six is clear.
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87           ; Clear mask $40.
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD       ; Issue the optional control call.
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; A nonzero player +$3D skips activation.
81:9476   8  16   INC $35           ; Increment $0BDD.
81:9478   8  16   INC $0000,X       ; Activate the slot.
81:947B   8  16   STZ $000B,X       ; Clear the subtype.
81:947E   8  16   JSR $9D3D         ; Check the separate optional actor.
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y       ; Test the one-based marker against the same pose gate.
81:948A   8  16   BEQ $81:94A0      ; A zero entry skips the pose-specific writes.
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50           ; Set the pose counter.
81:9490   8  16   STZ $6F           ; Clear +$6F.
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Supply twice the saved base index directly to +$3C.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07       ; Select the base sequence.
81:94A0   8  16   SEP #$10          ; Restore short indexes. Early rejection arrives X8 and later outcomes X16.
81:94A2   8   8   STZ $59           ; Consume the request.
81:94A4   8   8   RTS
```

### 80:D22C

Select the weapon scan after the player update.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; Player control can populate the slots and the one-based marker.
80:D230   8   8   STZ $0BD4         ; Clear player contact bits.
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; Zero $1F13 selects the ordinary scan.
80:D238   8   8   JSR $D410         ; Nonzero chooses the restricted pass.
80:D23B   8   8   BRA $80:D240      ; Rejoin before the next object pool.
```

### 80:D23D

Run the regular player-weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Process every active slot in ascending order.
```

### 80:D240

Continue the scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D240   8   8   LDX $1F13         ; Read the next pass selector.
```

### 81:93A8

Check the player counters before allocating the pose-dependent shot.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Keep the base pose argument at absolute $0000.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; At or above the player quota (+$67) rejects this attempt.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; An existing marker prevents a second request in this pass.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Other weapon indexes go directly to the allocator.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426      ; Weapon eight additionally rejects nonzero charged ownership.
```

### 81:942B

Check admission on the fixed-pose path.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Save the caller pose byte.
81:942E   8   8   LDA $809E75
81:9432   8   8   CMP $81853A
81:9436   8   8   BEQ $81:943D      ; Matching values bypass the status write.
81:9438   8   8   LDA #$80
81:943A   8   8   TSB $1F9E         ; Set $1F9E bit seven on a mismatch.
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; Reject a full quota.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Reject an existing one-based marker.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452      ; Only weapon index eight has this extra ownership check.
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0      ; Nonzero +$7D rejects it.
```

### 81:9880

Trace the ordinary charge release into the request byte.

```asm
; Source    M   X   Instruction       Interpretation
81:9880   8   8   LDA $37
81:9882   8   8   BIT #$40
81:9884   8   8   BNE $81:98AE      ; Held input continues charging.
81:9886   8   8   LDA #$40
81:9888   8   8   TRB $87           ; Clear the active command flag.
81:988A   8   8   LDA #$17
81:988C   8   8   JSL $8088CD       ; Issue the release control call.
81:9890   8   8   JSR $98D5         ; Test the current player action.
81:9893   8   8   BEQ $81:98A4      ; A rejected action clears the charge state without setting a request.
81:9895   8   8   LDA $7D
81:9897   8   8   BEQ $81:989D      ; Zero charged ownership preserves the existing level.
81:9899   8   8   LDA #$04
81:989B   8   8   STA $5B           ; Otherwise replace the level by four.
81:989D   8   8   LDX $5B
81:989F   8   8   LDA $BA71,X       ; Use the level as an unscaled byte index into $86BA71.
81:98A2   8   8   STA $59           ; Write the request consumed by the two firing helpers.
81:98A4   8   8   STZ $58           ; Clear charge phase.
81:98A6   8   8   JSR $9E85         ; Run the common cleanup.
81:98A9   8   8   STZ $5B           ; Clear the level.
81:98AB   8   8   STZ $5A           ; Clear the countdown.
81:98AD   8   8   RTS
```

### 81:98D5

Return the action comparison flags to the release gate.

```asm
; Source    M   X   Instruction       Interpretation
81:98D5   8   8   LDA $02
81:98D7   8   8   CMP #$0E
81:98D9   8   8   BEQ $81:98F1      ; Reject action $0E with Z set.
81:98DB   8   8   CMP #$16
81:98DD   8   8   BEQ $81:98F1      ; Reject $16.
81:98DF   8   8   CMP #$18
81:98E1   8   8   BEQ $81:98F1      ; Reject $18.
81:98E3   8   8   CMP #$22
81:98E5   8   8   BEQ $81:98F1      ; Reject $22.
81:98E7   8   8   CMP #$2E
81:98E9   8   8   BEQ $81:98F1      ; Reject $2E.
81:98EB   8   8   CMP #$36
81:98ED   8   8   BEQ $81:98F1      ; Reject $36.
81:98EF   8   8   CMP #$42          ; Compare $42 last. Its Z result also propagates.
81:98F1   8   8   RTS
```

### 81:9D3D

Exclude the optional second buster actor as the source of this selector.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; Nonzero equipped weapon skips the request.
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02
81:9D46   8  16   BNE $81:9D58      ; Only a previously mapped ID two qualifies.
81:9D48   8  16   PHX
81:9D49   8  16   JSL $82833E       ; Search for another slot with X16 already active and the first address saved. The same allocator also accepts short indexes.
81:9D4D   8  16   BNE $81:9D57      ; Failure restores the first address immediately.
81:9D4F   8  16   INC $0000,X       ; Activate the extra record.
81:9D52   8  16   LDA #$1D
81:9D54   8  16   STA $000A,X       ; Write $1D to that record. This helper cannot choose $05.
81:9D57   8  16   PLX               ; Restore X16 from the stack.
81:9D58   8  16   RTS
```

### 81:98AE

Check the upper charge milestones while the button is held.

```asm
; Source    M   X   Instruction       Interpretation
81:98AE   8   8   LDA $57
81:98B0   8   8   BEQ $81:98D4      ; A zero timer ends this update.
81:98B2   8   8   DEC $57           ; Decrement the timer but keep the old value in A.
81:98B4   8   8   LDY #$00
81:98B6   8   8   LDX #$02
81:98B8   8   8   CMP #$50
81:98BA   8   8   BEQ $81:98CE      ; Old value 80 selects level two.
81:98BC   8   8   LDA $1F99
81:98BF   8   8   BIT #$02
81:98C1   8   8   BEQ $81:98D4      ; Without the arm bit skip the later level-one test.
81:98C3   8   8   LDY #$04
81:98C5   8   8   LDX #$01
81:98C7   8   8   LDA $57
81:98C9   8   8   CMP #$01
81:98CB   8   8   BEQ $81:98CE      ; Updated value one selects level one with the arm bit.
81:98CD   8   8   RTS
```

### 81:98CE

Store the selected level and companion state.

```asm
; Source    M   X   Instruction       Interpretation
81:98CE   8   8   STX $5B           ; X contains two or one.
81:98D0   8   8   STX $5A           ; Reload the associated auxiliary counter.
81:98D2   8   8   STY $82           ; Publish the matching selector.
81:98D4   8   8   RTS
```

### 84:9B43

Check the incoming player-shot records from the target direct page.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10          ; Force long indexes. This listing shows a short-index caller.
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Clear the target health high bit.
84:9B4B   8  16   BEQ $84:9B79      ; Zero health bypasses the scan.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Nonzero target +$30 also bypasses it.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Zero visibility bypasses it.
84:9B55   8  16   LDX #$1228        ; Start at $1228.
84:9B58   8  16   SEP #$20          ; First visit enters with M8. Stride loop returns with M16. Force short A before reading activity.
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Ignore inactive shots.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip shots whose own +$30 is nonzero.
84:9B64   8  16   JSL $849C0E       ; Test the current target against the shot record in X.
84:9B68   8  16   BCC $84:9B6D      ; Continue if there was no overlap.
84:9B6A   8  16   JMP $9E10         ; Tail-call the indexed response logic with the shot address in X.
```

### 84:9B6D

Step over a rejected candidate or finish the scan.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance by $40.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Loop below $1428 exclusive.
84:9B79  16  16   SEP #$30          ; Force M8 X8. Early exits can arrive M8 X16 while the exhausted loop arrives M16 X16.
84:9B7B   8   8   LDA #$00          ; Return zero.
84:9B7D   8   8   RTL
```

### 84:9E10

Resolve a response-table column and the optional high-bit route.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the shot address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Save the zero-extended local selector as the column.
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the target response row.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Read a 16-bit displacement relative to $86EF37.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the column number, five for this controller.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005         ; Clear the secondary result.
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Publish the selector globally.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004         ; Default to a positive hit result.
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read the response byte at the computed displacement.
84:9E43   8  16   BPL $84:9E53      ; A clear high bit selects ordinary damage.
84:9E45   8  16   STX $0000         ; Preserve X before converting the response to a program-bank word offset.
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; The low seven bits are already byte offsets. Response $80 reads $849EE5.
84:9E4E   8  16   LDX $0000         ; Restore the shot index.
84:9E51   8  16   BRA $84:9EA4      ; Join the result processing.
```

### 84:9EE9

Select phase four on the reflected shot.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000         ; Recover the incoming shot address.
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Write phase four, which $81A40A routes to $81A498 on the next shot dispatch.
84:9EF1   8  16   STZ $0002,X       ; Zero its secondary state.
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE      ; Only selector $1D bypasses the gate increment.
84:9EFB   8  16   INC $0030,X       ; Selector five gets this first increment before the phase-four handler increments again.
84:9EFE   8  16   STZ $0004         ; Clear the primary result.
84:9F01   8  16   INC $0005         ; Mark the secondary result.
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2       ; Send control $10.
84:9F0A   8  16   RTS
```

### 84:9F0B

Resolve the adjacent high-bit response.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000         ; Recover the shot pointer.
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Write phase eight. This is the second handler, without an assertion that selector five uses it in a given encounter.
84:9F13   8  16   RTS
```

### 84:9E53

A surviving target selects phase eight even for an ordinary zero-damage cell.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58      ; Positive damage keeps the primary result.
84:9E55   8  16   STZ $0004         ; Zero damage clears that result but still proceeds.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63      ; Selector $19 takes an extra command path.
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; All except $19 and $1A skip the extra call.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2       ; Send control $3C.
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the ordinary cell from masked health.
84:9E71   8  16   BMI $84:9E94      ; Negative and zero differences take the lethal path.
84:9E73   8  16   BEQ $84:9E94      ; Include exact depletion.
84:9E75   8  16   STA $27           ; Store remaining health.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2       ; Issue the hit control call.
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Set shot phase eight to retire selector five on its next callback.
84:9E82   8  16   STZ $0002,X       ; Clear secondary state.
84:9E85   8  16   STZ $0003,X       ; Clear tertiary state.
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; Skip the gate increment only for $1D.
84:9E8F   8  16   INC $0030,X       ; Mark this shot ineligible for another scan.
84:9E92   8  16   BRA $84:9EA0      ; Continue to the health high-bit update.
```

### 84:9E94

A depleted target writes phase six to the shot.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear the target health byte.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Set primary result $FF.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Write phase six, selecting the resume entry rather than phase four. It retains the original drift.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark the target health high bit on both ordinary outcomes.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B         ; Reset the hit-direction flag.
84:9EA9   8  16   LDY $001A,X
84:9EAC   8  16   BEQ $84:9EB7      ; Stationary shots use relative X instead.
84:9EAE   8  16   BPL $84:9EC0      ; Positive shot VX keeps this orientation.
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Negative shot VX sets $40.
84:9EB5   8  16   BRA $84:9EC0      ; Join the shared result handling.
```

### 84:9EB7

Resolve direction from the relative X coordinates.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05
84:9EBC   8  16   BCC $84:9EC0      ; A smaller shot X keeps the reset flag.
84:9EBE   8  16   BRA $84:9EB0      ; Otherwise set $40.
```

### 84:9EC0

Return the result without overwriting the angular index at shot +$37.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Call the shared contact helper with results and shot index saved on the stack.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Write the first scratch word at shot +$33.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Write the second at +$35. The pair ends at +$36.
84:9EDC  16  16   SEP #$30          ; Restore M8 X8.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3      ; A zero secondary byte skips forcing V.
84:9EE1   8   8   SEP #$40          ; Set V for the secondary result.
84:9EE3   8   8   PLA               ; Restore A and its sign and zero flags from the primary result.
84:9EE4   8   8   RTL
```

### 80:92B0

Check an explicit writer of the request byte outside the charge helper.

```asm
; Source    M   X   Instruction       Interpretation
80:92B0   8   8   LDA #$02          ; Load two.
80:92B2   8   8   STA $0C01         ; Store request two at $0C01, the same physical byte as player +$59.
80:92B5   8   8   RTS
```

### 83:824D

Check the first call of the generic weapon-slot producer.

```asm
; Source    M   X   Instruction       Interpretation
83:824D   8   8   LDA #$19          ; Pass $19.
83:824F   8   8   JSR $8933         ; Allocate using the caller argument.
```

### 83:8356

Check the second call of the generic weapon-slot producer.

```asm
; Source    M   X   Instruction       Interpretation
83:8356   8   8   LDA #$19          ; Pass $19.
83:8358   8   8   JSR $8933         ; Use the same generic helper.
```

### 83:8493

Check the third call of the generic weapon-slot producer.

```asm
; Source    M   X   Instruction       Interpretation
83:8493   8   8   LDA #$1A          ; Pass $1A.
83:8495   8   8   JSR $8933         ; Use the same generic helper.
```

### 83:8933

Inspect the generic producer with three immediate call sites.

```asm
; Source    M   X   Instruction       Interpretation
83:8933   8   8   STA $0000         ; Preserve the caller-supplied selector in scratch.
83:8936   8   8   JSL $82833E       ; Request a player-shot slot. Returns M8 X16.
```

### 83:893A

Write the caller argument only when a slot is free.

```asm
; Source    M   X   Instruction       Interpretation
83:893A   8  16   BNE $83:8945      ; Failure skips all slot writes.
83:893C   8  16   INC $0000,X       ; Increment activity to one.
83:893F   8  16   LDA $0000
83:8942   8  16   STA $000A,X       ; Publish the preserved selector.
83:8945   8  16   SEP #$10          ; Return short indexes.
83:8947   8   8   RTS
```

### 84:9DCD

Distinguish temporary use of a slot for hit processing from a scheduled shot.

```asm
; Source    M   X   Instruction       Interpretation
84:9DCD   8  16   JSL $82833E       ; Search the same pool with M8 X16.
84:9DD1   8  16   BNE $84:9E0E      ; A full pool restores the saved status and exits.
84:9DD3   8  16   LDA $1F0D
84:9DD6   8  16   DEC A
84:9DD7   8  16   BMI $84:9DD7      ; The negative check branches to the same instruction. The ordinary path requires a positive one-based marker before subtraction.
84:9DD9   8  16   STA $000A,X       ; Set selector to marker minus one without incrementing activity.
84:9DDC   8  16   CMP #$08
84:9DDE   8  16   BNE $84:9DE3      ; Selector eight alone reaches the extra decrement.
84:9DE0   8  16   DEC $0C20         ; Decrement $0C20.
84:9DE3   8  16   REP #$20
84:9DE5  16  16   LDA $05
84:9DE7  16  16   STA $0005,X       ; Copy integer X from the receiver.
84:9DEA  16  16   LDA $08
84:9DEC  16  16   STA $0008,X       ; Copy integer Y.
84:9DEF  16  16   LDA $20
84:9DF1  16  16   STA $0020,X       ; Copy its collision pointer.
84:9DF4  16  16   SEP #$20
84:9DF6   8  16   LDA $11
84:9DF8   8  16   STA $0011,X       ; Copy its attributes.
84:9DFB   8  16   PHX
84:9DFC   8  16   JSL $849E10       ; Resolve damage with the temporary candidate.
84:9E00   8  16   REP #$10          ; Recover long indexes before pulling X.
84:9E02   8  16   PLX
84:9E03   8  16   STZ $0001,X       ; Clear the candidate phase.
84:9E06   8  16   PHD
84:9E07   8  16   PHX
84:9E08   8  16   PLD
84:9E09   8  16   JSL $84A51A       ; Call the contact service with D temporarily on the shot.
84:9E0D   8  16   PLD
84:9E0E   8  16   PLP               ; Restore status saved by the enclosing routine.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-dispatch/x1.md`
- `docs/parity/x1-basic-buster.md`
- `docs/parity/x1-charge-admission.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-service-81942b.md`
- `docs/parity/native-code/x1/x1-actor-dodge-blaster.md`
- `docs/parity/native-code/x1/x1-actor-gulpfer.md`
- `XSharp/Engine/Entities/PlayerX1BusterCharge.cs`
- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-actor-missile.md`

## Open questions

- Static review of X1 USA 1.0, header $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The normal reset at $80801B through $80801E selects data bank $86, mirrored at $06. Indexed jump words use their program banks independently. No emulator or runtime bank trace was used.
- The immediate $05 stores at $81A97D, $81C39E and $84A42C belong to effect, hostile projectile and auxiliary allocators, respectively. This player-shot pool has no direct stage-placement family. A match in one of those other tables cannot establish this callback.
- The adjacent byte at $86BA7D would yield $05 if indexed with seven. This is address arithmetic, not evidence of a request $0E or $0F. The documented charge-release path and the absolute $0C01 write at $8092B2 supply other values. The dynamic helper at $838933 receives $19 or $1A from the three direct callers found. The temporary damage path at $849DCD reads marker minus one and never activates the candidate. Other computed writes or unused data are unresolved.
- PlayerX1BusterCharge.cs switches on requests four, eight and two, otherwise firing a normal pellet. No host behavior or live controller input activating this selector was verified. Contact cells are verified examples conditional on a receiving row. They do not prove combat reachability. The displacement totals are arithmetic using ROM velocity data, assuming all eight motion calls execute without a phase or facing change.
