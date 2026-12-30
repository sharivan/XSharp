# X3 — Intro signal, pulse timing and alternate contact states

$00:F4F0 (headerless file offset $0074F0). Stage 00 row 75 at $3C:D0A1 is family zero ID $08, subtype zero. The next row is a separate door at the same position. In the controlled approach this slot selects offset $0E at t0 and sets $1F53 at t1 before the door runs. The marker stays claimed after the slot disappears. A later admission of row 79 can read that signal even though both earlier visits precede its initialization. The tests also supply offsets two and twelve to study the other table words independently. The ordinary setup selects neither of them.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 0 slot, D=$1518 in the probe | +$00 | 1 | Activity becomes $FF on alternate contact. | `01:E4ED` |
| Type 0 slot, D=$1518 in the probe | +$01 | 1 | Byte offset into the eight-word table. A terminal result changes the post-state policy. | `01:E439`, `01:E43E`, `01:E465`, `01:E4F1`, `01:E4FE`, `01:E52F`, `01:E583`, `01:E596`, `01:E5BC`, `01:E5D2` |
| Type 0 slot, D=$1518 in the probe | +$05 | 2 | Integer X. The ordinary position is 6136. | `01:E469`, `01:E539`, `01:E563`, `01:E569`, `01:E58F` |
| Type 0 slot, D=$1518 in the probe | +$0A | 1 | ID $08 in row 75. | `00:DB00` |
| Type 0 slot, D=$1518 in the probe | +$0B | 1 | Subtype. Also the repeat counter on the alternate path. | `01:E57B`, `01:E57F` |
| Type 0 slot, D=$1518 in the probe | +$0C | 2 | Source marker offset $FB79 in bank $7E. Only the out-of-band exit clears it. | `01:E44A`, `01:E44F` |
| Type 0 slot, D=$1518 in the probe | +$1A | 2 | Base X retained across the alternate movement and advanced by 256 for a repeat. | `01:E46B`, `01:E508`, `01:E533`, `01:E587`, `01:E58D` |
| Type 0 slot, D=$1518 in the probe | +$1C | 2 | Saved player velocity. | `01:E4A9`, `01:E55E` |
| Type 0 slot, D=$1518 in the probe | +$1E | 2 | Word countdown for the supplied offset twelve. | `01:E475`, `01:E5A0` |
| Type 0 slot, D=$1518 in the probe | +$20 | 2 | Bank $06 descriptor offset $D7F7 for the contact helper. | `01:E470`, `01:E497` |
| Low WRAM | $09DA | 1 | Active player action. Separate from queued actions at $0A7B. | `01:E47A`, `01:E4F8`, `01:E546` |
| Low WRAM | $09F2 | 2 | Signed player horizontal movement in 1/256 pixel units. | `01:E4A6`, `01:E505`, `01:E51C`, `01:E560` |
| Low WRAM | $0A08 | 1 | When nonzero, require the companion byte at $0A43. | `01:E488`, `01:E48D` |
| Low WRAM | $0A0B | 2 | Word for the $01805B request. Only the low selector byte gates the extra cleanup. | `01:E4AD`, `01:E4DE`, `01:E4E5`, `01:E4E8` |
| Low WRAM | $0A7D | 1 | Bit 4 blocks contact. The alternate exit clears bit 2. Timer expiry clears the byte. | `01:E481`, `01:E578`, `01:E5B7` |
| Low WRAM | $1E5D | 2 | Integer camera left. Distinct unsigned threshold and equality tests. | `01:E523`, `01:E5C1` |
| Low WRAM | $1E6E | 4 | Two camera X bounds made equal to base plus eight. | `01:E50E`, `01:E511`, `01:E526` |
| Low WRAM | $1F25 | 6 | Six controls set on contact and cleared on alternate exit. | `01:E4C0`, `01:E4CF`, `01:E54A`, `01:E559` |
| Low WRAM | $1F53 | 1 | Signal read by $39:BB37 on descending divider expiries. | `01:E59A`, `01:E5CD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F4AB` | `F0 F4` | `00` | `00:F4F0` | `00:DB04` | ID $08 at $F49B + 2*8. The adjacent door uses the preceding word. |
| `01:E453` | `63 E4` | `01` | `01:E463` | `01:E43B` | Initialize the signal slot. |
| `01:E455` | `7A E4` | `01` | `01:E47A` | `01:E43B` | Test player contact. Supplied initial state in the alternate control. |
| `01:E457` | `F4 E4` | `01` | `01:E4F4` | `01:E43B` | Set velocity and camera target. |
| `01:E459` | `17 E5` | `01` | `01:E517` | `01:E43B` | Advance the player before checking camera equality. |
| `01:E45B` | `46 E5` | `01` | `01:E546` | `01:E43B` | Release controls, then repeat or terminate. |
| `01:E45D` | `4F E4` | `01` | `01:E44F` | `01:E43B` | Tail release. The ordinary path branches here after RTS. |
| `01:E45F` | `9E E5` | `01` | `01:E59E` | `01:E43B` | Count down the optional delay. Supplied separately. |
| `01:E461` | `BF E5` | `01` | `01:E5BF` | `01:E43B` | Wait for camera left at or above 5120. |
| `00:F4F1` | `39 E4 01` | encoded | `01:E439` | `00:F4F0` | Family zero ID $08 outer dispatch. |
| `01:E445` | `8A D5 02` | encoded | `02:D58A` | `01:E444` | Presence rectangle. |
| `01:E44B` | `17 D9 02` | encoded | `02:D917` | `01:E44A` | Rearm and release. |
| `01:E450` | `28 D9 02` | encoded | `02:D928` | `01:E44F` | Release while preserving the marker. |
| `01:E498` | `5C CC 04` | encoded | `04:CC5C` | `01:E497` | Descriptor overlap, player base in X. |
| `01:E4A1` | `E8 D0 04` | encoded | `04:D0E8` | `01:E4A0` | Player action save and request. |
| `01:E4B6` | `5B 80 01` | encoded | `01:805B` | `01:E4B5` | Run the indexed request with M16/X16. |
| `01:E4D3` | `94 D3 04` | encoded | `04:D394` | `01:E4D2` | Clear first group including +$27. |
| `01:E4D7` | `A3 D4 04` | encoded | `04:D4A3` | `01:E4D6` | Clear upper group. |
| `01:E4DB` | `C9 D4 04` | encoded | `04:D4C9` | `01:E4DA` | Clear middle group and apply auxiliary policies. |
| `01:E4F5` | `30 D1 04` | encoded | `04:D130` | `01:E4F4` | Restore saved request. |
| `01:E4F9` | `9E D1 04` | encoded | `04:D19E` | `01:E4F8` | Request the next player action. |
| `01:E51D` | `F3 D7 02` | encoded | `02:D7F3` | `01:E51C` | Horizontal movement with D on the player. |
| `01:E53E` | `B9 D1 04` | encoded | `04:D1B9` | `01:E53D` | Recover saved player action. |
| `01:E542` | `CA D1 04` | encoded | `04:D1CA` | `01:E541` | Conditionally request wait. |
| `01:E547` | `EF D1 04` | encoded | `04:D1EF` | `01:E546` | Conditionally end wait. |
| `01:E5AE` | `67 B9 04` | encoded | `04:B967` | `01:E5AD` | Apply player selector $52. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DB00

Find the family zero word after the common position snapshot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB00   8   8   LDA $0A           ; M8/X8, DBR=$06, D=$1518 in the probe. ID $08 here and $07 at D=$1548.
00:DB02   8   8   ASL A             ; Double the ID once. The later state index is already in byte units.
00:DB03   8   8   TAX
00:DB04   8   8   JMP ($F49B,X)     ; The near return address comes from the call to $DAF0.
```

### 00:F4F0

Provide the long return address required by the outer handler.

```asm
; Source    M   X   Instruction       Interpretation
00:F4F0   8   8   JSL $01E439       ; Run one selected state and the outer presence or terminal policy.
00:F4F4   8   8   RTS               ; The normal paths return here with M8/X8. Rearming through $02:D917 returns M8/X16. RTS itself has no width-sensitive operand.
```

### 01:E439

Distinguish a terminal result from a nonterminal presence check.

```asm
; Source    M   X   Instruction       Interpretation
01:E439   8   8   LDX $01           ; The unscaled offset goes into a near call. A normal state must RTS.
01:E43B   8   8   JSR ($E453,X)
01:E43E   8   8   LDA $01           ; Read the newly selected state in this same visit.
01:E440   8   8   CMP #$0A
01:E442   8   8   BEQ $01:E44F      ; A result of $0A bypasses the presence helper and retires immediately.
01:E444   8   8   JSL $02D58A       ; After adding 64 to each slot minus camera delta, accept unsigned words below 384 horizontally and 352 vertically.
01:E448   8   8   BCC $01:E44E      ; C=0 keeps the record. With X=6136 and Y in range, camera left 5817..6200 passes.
01:E44A   8   8   JML $02D917       ; C=1 clears the source byte as well as the slot. This path can run on the first visit.
```

### 01:E44E

Keep the signal slot.

```asm
; Source    M   X   Instruction       Interpretation
01:E44E   8   8   RTL               ; No further state runs until the next scan.
```

### 01:E44F

Retire without touching the source byte.

```asm
; Source    M   X   Instruction       Interpretation
01:E44F   8   8   JML $02D928       ; After a balanced near return, the tail consumes the long call from $00:F4F0. Entering this word directly via $E43B leaves an unmatched near frame.
```

### 01:E463

Set up the position, descriptor and timer on the ordinary visit.

```asm
; Source    M   X   Instruction       Interpretation
01:E463   8   8   LDA #$0E
01:E465   8   8   STA $01           ; Always choose $0E for the next scan. Neither subtype nor player state participates.
01:E467   8   8   REP #$20
01:E469  16   8   LDA $05
01:E46B  16   8   STA $1A           ; Save the original X word before any alternate movement.
01:E46D  16   8   LDA #$D7F7
01:E470  16   8   STA $20           ; Bank $06 supplies the descriptor for the separate overlap check.
01:E472  16   8   LDA #$00B4
01:E475  16   8   STA $1E           ; Seed the word timer with 180 even though $E5BF never reads it.
01:E477  16   8   SEP #$20
01:E479   8   8   RTS
```

### 01:E47A

Offset two. Check the current action and player flags before geometry.

```asm
; Source    M   X   Instruction       Interpretation
01:E47A   8   8   LDA $09DA         ; The probe replaces $0E with two after the ordinary setup.
01:E47D   8   8   CMP #$58
01:E47F   8   8   BEQ $01:E49F      ; Reject action $58 exactly.
01:E481   8   8   LDA $0A7D
01:E484   8   8   BIT #$10
01:E486   8   8   BNE $01:E49F      ; BIT immediate sets Z. Reject a set player bit 4.
01:E488   8   8   LDA $0A08
01:E48B   8   8   BEQ $01:E492      ; With $0A08 zero, go straight to the overlap check.
01:E48D   8   8   LDA $0A43
01:E490   8   8   BEQ $01:E49F      ; If $0A08 is nonzero, $0A43 must also be nonzero.
01:E492   8   8   REP #$10
01:E494   8  16   LDX #$09D8
01:E497   8  16   JSL $04CC5C       ; X16 points at the player. For $06:D7F7 and $06:B404 with facing bytes zero, contact includes player minus slot X from -19 to 19 and Y from -25 to 27.
01:E49B   8  16   SEP #$10
01:E49D   8   8   BCS $01:E4A0      ; SEP preserves the overlap carry. C=1 takes the contact path.
01:E49F   8   8   RTS               ; No contact or a failed player gate leaves the state alone. The outer presence test still runs.
```

### 01:E4A0

Accept contact and clear three record groups in order.

```asm
; Source    M   X   Instruction       Interpretation
01:E4A0   8   8   JSL $04D0E8       ; Player action zero in the supplied case produces pending $98.
01:E4A4   8   8   REP #$20
01:E4A6  16   8   LDA $09F2
01:E4A9  16   8   STA $1C           ; Save both horizontal velocity bytes.
01:E4AB  16   8   REP #$30
01:E4AD  16  16   LDA $0A0B
01:E4B0  16  16   CLC
01:E4B1  16  16   ADC #$0100        ; Y receives the word at $0A0B plus 256, modulo 65536.
01:E4B4  16  16   TAY
01:E4B5  16  16   JSL $01805B
01:E4B9  16  16   SEP #$30
01:E4BB   8   8   LDA #$01
01:E4BD   8   8   TSB $09E6         ; TSB sets bit zero while preserving the other bits.
01:E4C0   8   8   STA $1F25
01:E4C3   8   8   STA $1F26
01:E4C6   8   8   STA $1F28
01:E4C9   8   8   STA $1F29
01:E4CC   8   8   STA $1F2A
01:E4CF   8   8   STA $1F27         ; Last of six stores of one. Address $1F27 follows $1F2A in write order.
01:E4D2   8   8   JSL $04D394       ; Fifteen $40-byte records starting at $0D18 lose words +$00, +$02, +$0E and +$27.
01:E4D6   8   8   JSL $04D4A3       ; Records $1318 through $14D8 keep the +$27 word.
01:E4DA   8   8   JSL $04D4C9       ; Clear $10D8 through $12D8 before the additional ID tests beginning at $0B48.
01:E4DE   8   8   LDA $0A0B         ; Now compare only the low byte of the earlier word.
01:E4E1   8   8   CMP #$06
01:E4E3   8   8   BNE $01:E4EB      ; Only six clears both $0A30 and $0A33 here.
01:E4E5   8   8   STZ $0A30
01:E4E8   8   8   STZ $0A33
01:E4EB   8   8   LDA #$FF
01:E4ED   8   8   STA $00           ; Set activity to $FF. This does not bypass the post-state presence check.
01:E4EF   8   8   LDA #$04
01:E4F1   8   8   STA $01           ; Select offset four.
01:E4F3   8   8   RTS
```

### 01:E4F4

Offset four. Set up a horizontal step and a single camera target.

```asm
; Source    M   X   Instruction       Interpretation
01:E4F4   8   8   JSL $04D130       ; Restore request from $0A42. With saved zero this writes $80.
01:E4F8   8   8   JSL $04D19E       ; For active action $18, replace it with pending $9C in this same visit.
01:E4FC   8   8   LDA #$06
01:E4FE   8   8   STA $01           ; Select offset six.
01:E500   8   8   REP #$20
01:E502  16   8   LDA #$0074
01:E505  16   8   STA $09F2         ; Step by 116/256 pixel per movement call.
01:E508  16   8   LDA $1A
01:E50A  16   8   CLC
01:E50B  16   8   ADC #$0008
01:E50E  16   8   STA $1E70         ; Write base X plus eight to both camera bounds.
01:E511  16   8   STA $1E6E
01:E514  16   8   SEP #$20
01:E516   8   8   RTS
```

### 01:E517

Offset six. Move the player before comparing the camera.

```asm
; Source    M   X   Instruction       Interpretation
01:E517   8   8   PHD
01:E518   8   8   PEA $09D8
01:E51B   8   8   PLD               ; Select the player as direct page without changing DBR.
01:E51C   8   8   JSL $02D7F3       ; Add the signed horizontal component to the 24-bit position with eight fractional bits.
01:E520   8   8   PLD               ; Restore D to the signal slot before reading its fields.
01:E521   8   8   REP #$20
01:E523  16   8   LDA $1E5D
01:E526  16   8   CMP $1E70         ; Compare camera left as a word. Both target minus one and target plus one keep moving.
01:E529  16   8   SEP #$20
01:E52B   8   8   BNE $01:E545      ; SEP changes M and preserves Z. Only equality advances.
01:E52D   8   8   LDA #$08
01:E52F   8   8   STA $01
01:E531   8   8   REP #$20
01:E533  16   8   LDA $1A
01:E535  16   8   CLC
01:E536  16   8   ADC #$0010
01:E539  16   8   STA $05           ; Write base X plus sixteen to the slot, independently of the player position.
01:E53B  16   8   SEP #$20
01:E53D   8   8   JSL $04D1B9       ; Request the previously saved action. In the control this writes $98.
01:E541   8   8   JSL $04D1CA       ; With 16 HP and $0A7D bit 4 clear, pending $9E supersedes $98.
01:E545   8   8   RTS
```

### 01:E546

Offset eight. Release the controls and choose whether to repeat.

```asm
; Source    M   X   Instruction       Interpretation
01:E546   8   8   JSL $04D1EF       ; When the active action is $1E and bit 4 is clear, request $80. The outer logic continues regardless of the helper result.
01:E54A   8   8   STZ $1F25
01:E54D   8   8   STZ $1F26
01:E550   8   8   STZ $1F27
01:E553   8   8   STZ $1F29
01:E556   8   8   STZ $1F28
01:E559   8   8   STZ $1F2A         ; All six lock bytes are zero again.
01:E55C   8   8   REP #$20
01:E55E  16   8   LDA $1C
01:E560  16   8   STA $09F2         ; Restore both bytes of the saved velocity, including its sign.
01:E563  16   8   LDA $05
01:E565  16   8   CLC
01:E566  16   8   ADC #$0400
01:E569  16   8   STA $05           ; Add 1024 to slot X. The first pass replaces this value below.
01:E56B  16   8   SEP #$20
01:E56D   8   8   STZ $1F45
01:E570   8   8   STZ $1F64
01:E573   8   8   STZ $1F35
01:E576   8   8   LDA #$04
01:E578   8   8   TRB $0A7D         ; TRB clears player flag bit 2.
01:E57B   8   8   LDA $0B
01:E57D   8   8   BNE $01:E594      ; Any nonzero subtype ends the sequence.
01:E57F   8   8   INC $0B           ; A zero subtype increments once and reselects two.
01:E581   8   8   LDA #$02
01:E583   8   8   STA $01
01:E585   8   8   REP #$20
01:E587  16   8   LDA $1A
01:E589  16   8   CLC
01:E58A  16   8   ADC #$0100
01:E58D  16   8   STA $1A
01:E58F  16   8   STA $05           ; For starting X=6136 the temporary 7176 becomes 6392. The outer presence test sees this last write.
01:E591  16   8   SEP #$20
01:E593   8   8   RTS
```

### 01:E594

Complete the alternate second pass.

```asm
; Source    M   X   Instruction       Interpretation
01:E594   8   8   LDA #$0A
01:E596   8   8   STA $01           ; Offset $0A after RTS selects $E44F in the caller.
01:E598   8   8   LDA #$01
01:E59A   8   8   STA $1F53         ; Set the same signal as the ordinary route. X remains 7432 after retirement in the two-pass control.
01:E59D   8   8   RTS
```

### 01:E59E

Offset twelve. Run a separate word countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:E59E   8   8   REP #$20
01:E5A0  16   8   DEC $1E           ; From 180 the 180th supplied visit reaches zero. An initial zero wraps to $FFFF.
01:E5A2  16   8   SEP #$20
01:E5A4   8   8   BNE $01:E5BE      ; Z from the word decrement survives SEP.
01:E5A6   8   8   PHD
01:E5A7   8   8   PEA $09D8
01:E5AA   8   8   PLD
01:E5AB   8   8   LDA #$52
01:E5AD   8   8   JSL $04B967       ; Apply selector $52 with D on the player.
01:E5B1   8   8   PLD               ; Restore the signal D. Write player saved action four and clear the entire player flag byte.
01:E5B2   8   8   LDA #$04
01:E5B4   8   8   STA $0A42
01:E5B7   8   8   STZ $0A7D
01:E5BA   8   8   LDA #$04
01:E5BC   8   8   STA $01           ; Join the camera setup at offset four on the next visit.
01:E5BE   8   8   RTS
```

### 01:E5BF

Offset fourteen. Ordinary signal after initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:E5BF   8   8   REP #$20
01:E5C1  16   8   LDA $1E5D
01:E5C4  16   8   CMP #$1400        ; Compare the full unsigned camera word with 5120.
01:E5C7  16   8   SEP #$20
01:E5C9   8   8   BCC $01:E5D4      ; BCC uses the carry from CMP. To isolate this boundary the probe moves slot X to 5120 as well.
01:E5CB   8   8   LDA #$01
01:E5CD   8   8   STA $1F53         ; Set $1F53 for the pulse. Its later initialization leaves the byte intact.
01:E5D0   8   8   LDA #$0A
01:E5D2   8   8   STA $01           ; Request no-rearm cleanup now, before the next slot receives its turn.
01:E5D4   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-0d.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-service-04d4c9.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-shared-13c520.md`
- `docs/parity/native-dispatch/x3.md`
- `docs/parity/native-placements/x3.md`
- `tools/parity/test_x3_intro_return.py`
- `tools/parity/test_x3_intro_signal.py`
- `XSharp/Engine/Entities/Logical/X3IntroPulse.cs`
- `XSharp.Tests/X3IntroPulseTests.cs`

## Open questions

- The first three gameplay visits follow the controlled approach in test_x3_intro_return. The test then supplies entering columns up to camera left 6016 and runs the admitted pulse independently. Its terminal visits 184 and 185 count from its own setup at zero. Delaying a supplied nonzero signal from visit 160 to 161 moves them to 304 and 305. These are CPU dispatches without a presentation clock.
- No ordinary transition from setup to offsets two or twelve has been established. The alternate tests supply the initial offset, changes of active player action and camera positions. They establish the local write order without proving that the camera and player loops would produce those inputs.
- X3IntroSignal checks the camera after the first visit and applies the same presence rectangle. X3IntroPulse stores the signal per instance in the layout. The one-placement control does not establish a runtime mismatch or require the alternate contact states in XSharp.
- A direct offset-ten control reaches an unmatched RTL at $02:D932 in the probe. This is a stack consistency check, not evidence for an ordinary caller or a console fault.
