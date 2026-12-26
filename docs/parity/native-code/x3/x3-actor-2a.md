# X3 — Stage $06 breakable receiver and forced horizontal transfer (type 3 ID $2A)

The single placement in the supplied X3 stage records sits at ($15E8,$0A80) with subtype $00. Stage 06.xlevel records native event index 108 with flags 4 and entity index 102 as original_object. A weapon result with bit 7 set changes the actor to a scripted sequence. It requests player control, schedules effects while brightening, clears sixteen map entries, shifts the player and camera bounds, rewrites six entries and retires after fading. This is a static interpretation of the code and level records.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor | +$01 | 1 | Even primary state offset. Zero initializes, two checks weapons, four runs the transfer. | `07:EE8A`, `07:EEDE` |
| Actor | +$02 | 1 | Even transfer substate offset reset on initialization. | `07:EEBD`, `07:EEE1`, `07:EF06`, `07:EF28`, `07:EF4C`, `07:EF91`, `07:EFAD` |
| Actor | +$03 | 1 | Cyclic delay table index from zero to three. | `07:EEBF`, `07:EFC2`, `07:EFF8`, `07:F000` |
| Actor | +$05 | 2 | Integer X anchor for effect requests. | `80:DD12`, `07:EFDA` |
| Actor | +$08 | 2 | Integer Y anchor for effect requests. | `80:DD16`, `07:EFE4` |
| Actor | +$0A | 1 | Type 3 selector $2A from the stage record. | `80:DD20` |
| Actor | +$0E | 1 | Camera eligibility flag, cleared after a non-breaking receiver check. | `80:DD1E`, `07:EED9` |
| Actor | +$11 | 1 | Attribute bits $30 are forced on. | `07:EEAA` |
| Actor | +$12 | 1 | Priority table byte offset $0C. | `07:EEA2` |
| Actor | +$20 | 2 | Hitbox word in the actor data bank. | `07:EEB1` |
| Actor | +$27 | 1 | HP overridden to 16 after the common row load. | `07:EE9C`, `07:EEA6`, `07:EECB` |
| Actor | +$34 | 1 | Effect countdown with initial value 1, repurposed as a 16-call movement delay. | `07:EEB7`, `07:EFC7`, `07:EFBE`, `07:EF48`, `07:EF57` |
| Actor | +$35 | 1 | Initial 16-call wait, then rising and falling color counters. | `07:EEBB`, `07:EF0C`, `07:EF2E`, `07:EF8F`, `07:EF96` |
| WRAM | $0000 | 2 | Scratch X for effect or map operation. | `07:EFDF`, `07:F012`, `07:F03D` |
| WRAM | $0002 | 2 | Scratch Y for effect or map operation. | `07:EFE9`, `07:F01A`, `07:F045` |
| WRAM | $0004 | 2 | Packed effect arguments, low byte selector and high byte subtype. | `07:EFEF`, `07:EFF4` |
| WRAM | $0008 | 2 | Replacement map word shared by the map and display helpers. | `07:F00A`, `07:F037` |
| WRAM | $09DD | 2 | Player integer X translated with the camera bounds. | `07:EF5D`, `07:EF64` |
| WRAM | $1E66 | 2 | Left bound incremented during movement. | `07:EF67`, `07:EF6D` |
| WRAM | $1E68 | 2 | Right bound used for the exact endpoint comparison. | `07:EF73`, `07:EF79`, `07:EF7F` |
| WRAM | $1E6E | 2 | Mirrored left bound. | `07:EF70` |
| WRAM | $1E70 | 2 | Mirrored right bound. | `07:EF7C` |
| WRAM | $00CA | 1 | Color math enable shadow paired with $2131 at the start and finish. | `07:EF20`, `07:EF23`, `07:EFB0`, `07:EFB3` |
| WRAM | $00CB | 3 | Three shadow bytes receiving the same ramp value. | `07:EF36`, `07:EF39`, `07:EF3C`, `07:EF9E`, `07:EFA1`, `07:EFA4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA83` | `D9 FB` | `80` | `80:FBD9` | `80:DD24` | Type 3 ID $2A selects the bank $80 bridge. |
| `80:FBDA` | `88 EE 07` | encoded | `07:EE88` | `80:FBD9` | Long operand of the ID $2A bridge. |
| `07:EE90` | `9C EE` | `07` | `07:EE9C` | `07:EE8C` | State $00 - Initialize. |
| `07:EE92` | `C7 EE` | `07` | `07:EEC7` | `07:EE8C` | State $02 - Check weapon hits. |
| `07:EE94` | `E1 EE` | `07` | `07:EEE1` | `07:EE8C` | State $04 - Run transfer sequence. |
| `07:EE96` | `C7 EE` | `07` | `07:EEC7` | `07:EE8C` | State $06 - Check weapon hits. |
| `07:EE98` | `C7 EE` | `07` | `07:EEC7` | `07:EE8C` | State $08 - Check weapon hits. |
| `07:EE9A` | `C2 EE` | `07` | `07:EEC2` | `07:EE8C` | State $0A - Delegate cleanup. |
| `07:EEE7` | `F3 EE` | `07` | `07:EEF3` | `07:EEE3` | State $00 - Request player control and shake. |
| `07:EEE9` | `09 EF` | `07` | `07:EF09` | `07:EEE3` | State $02 - Wait and start color math. |
| `07:EEEB` | `2B EF` | `07` | `07:EF2B` | `07:EEE3` | State $04 - Brighten and clear map entries. |
| `07:EEED` | `53 EF` | `07` | `07:EF53` | `07:EEE3` | State $06 - Delay then transfer. |
| `07:EEEF` | `96 EF` | `07` | `07:EF96` | `07:EEE3` | State $08 - Fade back. |
| `07:EEF1` | `B0 EF` | `07` | `07:EFB0` | `07:EEE3` | State $0A - Disable color math and retire. |
| `07:EEAF` | `A5 C3` | `06` | `06:C3A5` | `07:EEAE` | Immediate word used as the hitbox pointer in the actor data bank. |
| `07:EE9D` | `5C E1 02` | encoded | `02:E15C` | `07:EE9C` | ID-indexed common setup. In bank $06 the data row starts at $E28E + 5 * (ID - 1). |
| `07:EEC8` | `36 D6 02` | encoded | `02:D636` | `07:EEC7` | Set +$0E to $81 for relative X in [-32,287] and Y in [-32,255]. The $0C priority entry at $02:D678 points to a bare RTL at $02:D68E. |
| `07:EECC` | `74 CB 04` | encoded | `04:CB74` | `07:EECB` | Return zero when ineligible or no hit. On a resolved hit, $04:CFE2 recovers the response byte and sets N and Z. |
| `07:EEF9` | `4B D2 04` | encoded | `04:D24B` | `07:EEF8` | A holds a 16-bit X goal. Bit 6 of $0CD3 selects vehicle goal $0D04 or ordinary goal $0A88. Either accepted path increments $1F4F. |
| `07:EF01` | `99 D5 04` | encoded | `04:D599` | `07:EF00` | Set $1E8A = $C0, $1E93 = 3 and $1E8F and $1E91 = 1, clear $1E95 and set bit 1 at $1E88. |
| `07:EF4F` | `C9 D4 04` | encoded | `04:D4C9` | `07:EF4E` | Clear nine weapon slots from $10D8 in steps of $40, skip IDs 1, 7 and 4 in the $0B48 pool, remove $88 effects from the $1818 pool and reset player fields. |
| `07:EF8A` | `69 D1 04` | encoded | `04:D169` | `07:EF89` | Recheck vehicle state, write $0CCA = 2 for that path or $0A7B = $80 otherwise and decrement $1F4F. |
| `07:EFB7` | `28 D9 02` | encoded | `02:D928` | `07:EFB6` | Retire only this actor via direct page. |
| `07:EFD0` | `35 BE 04` | encoded | `04:BE35` | `07:EFCF` | Update the shared random state for the displacement index. |
| `07:EFF5` | `AE D6 04` | encoded | `04:D6AE` | `07:EFF4` | Attempt to allocate an effect with packed arguments and integer coordinates in low WRAM. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Dispatch a type 3 actor through a bank $80 word table.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save integer X and Y to actor +$22 and +$24 before updating.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the active flag.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; ID $2A doubled selects $FA83. The word there supplies the local bridge.
```

### 80:FBD9

Enter bank $07 with JSL and return to the type 3 dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:FBD9   8   8   JSL $07EE88       ; The long target is $07:EE88. Its RTL returns here for the local RTS.
80:FBDD   8   8   RTS
```

### 07:EE88

Use the primary state byte as an even offset into six bank-local words.

```asm
; Source    M   X   Instruction       Interpretation
07:EE88   8   8   SEP #$30          ; Force M and X to 8 bits.
07:EE8A   8   8   LDX $01
07:EE8C   8   8   JSR ($EE90,X)     ; A local RTS unwinds one JSR. The outer RTL returns to bank $80.
07:EE8F   8   8   RTL
```

### 07:EE9C

Initialize the receiver and independent effect and phase counters.

```asm
; Source    M   X   Instruction       Interpretation
07:EE9C   8   8   JSL $02E15C       ; $02:E15C sets +$01 to 2. The five-byte row for ID $2A at $06:E35B supplies nominal HP 15 and receiver index 2.
07:EEA0   8   8   LDA #$0C
07:EEA2   8   8   STA $12           ; Select priority offset $0C in the shared display path.
07:EEA4   8   8   LDA #$10
07:EEA6   8   8   STA $27           ; Override the row HP with 16.
07:EEA8   8   8   LDA #$30
07:EEAA   8   8   TSB $11           ; Set bits 4 and 5 while preserving other flags.
07:EEAC   8   8   REP #$20
07:EEAE  16   8   LDA #$C3A5
07:EEB1  16   8   STA $20           ; Use a bank-relative hitbox at $06:C3A5 with zero offsets and half extents 24 and 48.
07:EEB3  16   8   SEP #$20
07:EEB5   8   8   LDA #$01
07:EEB7   8   8   STA $34           ; Seed effect delay 1.
07:EEB9   8   8   LDA #$10
07:EEBB   8   8   STA $35           ; Seed phase duration 16 and reset the substate and effect index.
07:EEBD   8   8   STZ $02
07:EEBF   8   8   STZ $03
07:EEC1   8   8   RTS
```

### 07:EEC2

Primary $0A delegates to the shared service.

```asm
; Source    M   X   Instruction       Interpretation
07:EEC2   8   8   JSL $02DDF6       ; No assignment to primary $0A occurs in the private transfer steps. Their final $0A is a substate.
07:EEC6   8   8   RTS
```

### 07:EEC7

Primary $02, $06 and $08 share a weapon receiver.

```asm
; Source    M   X   Instruction       Interpretation
07:EEC7   8   8   JSL $02D636       ; $02:D636 tests camera coverage and can set +$0E to $81.
07:EECB   8   8   JSL $04CB74       ; $04:CB74 checks HP, +$30 and +$0E before scanning weapon slots. Its result is returned in A.
07:EECF   8   8   BEQ $07:EED9      ; Zero skips the cue.
07:EED1   8   8   BMI $07:EEDC      ; A negative return selects the break path. $04:CF5C clears HP and stages $FF for the return.
07:EED3   8   8   LDA #$20
07:EED5   8   8   JSL $01802B       ; A positive result requests cue $20.
07:EED9   8   8   STZ $0E           ; Clear +$0E on the non-breaking paths.
07:EEDB   8   8   RTS
```

### 07:EEDC

Arm the transfer for the next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:EEDC   8   8   LDA #$04
07:EEDE   8   8   STA $01           ; Write primary $04. The internal state was initialized to zero.
07:EEE0   8   8   RTS
```

### 07:EEE1

Primary $04 dispatches six transfer substates.

```asm
; Source    M   X   Instruction       Interpretation
07:EEE1   8   8   LDX $02
07:EEE3   8   8   JSR ($EEE7,X)     ; Use +$02 directly as a byte offset. The local table ends just before $EEF3.
07:EEE6   8   8   RTS
```

### 07:EEF3

Substate $00 requests scripted player movement and shake.

```asm
; Source    M   X   Instruction       Interpretation
07:EEF3   8   8   REP #$20
07:EEF5  16   8   LDA #$1560
07:EEF8  16   8   JSL $04D24B       ; Pass target X $1560 in 16-bit A to $04:D24B. It can skip the request if $0A7D bit 4 is set.
07:EEFC  16   8   SEP #$20
07:EEFE   8   8   LDA #$C0
07:EF00   8   8   JSL $04D599       ; Pass $C0 in byte A to the shake service, which sets bit 1 at $1E88.
07:EF04   8   8   LDA #$02
07:EF06   8   8   STA $02           ; Advance unconditionally to the 16-update wait.
07:EF08   8   8   RTS
```

### 07:EF09

Substate $02 counts down to color math activation.

```asm
; Source    M   X   Instruction       Interpretation
07:EF09   8   8   JSR $EFBB         ; Update the effect scheduler once per call.
07:EF0C   8   8   DEC $35           ; After 16 calls the byte is zero and will be reused for the rising ramp.
07:EF0E   8   8   BNE $07:EF2A
07:EF10   8   8   LDA #$E0
07:EF12   8   8   STA $00CB
07:EF15   8   8   STA $2132         ; Write $E0 to $00CB and $2132.
07:EF18   8   8   STZ $00C9
07:EF1B   8   8   STZ $2130         ; Clear $00C9 and $2130.
07:EF1E   8   8   LDA #$37
07:EF20   8   8   STA $00CA
07:EF23   8   8   STA $2131         ; Write $37 to $00CA and $2131 before entering substate $04.
07:EF26   8   8   LDA #$04
07:EF28   8   8   STA $02
07:EF2A   8   8   RTS
```

### 07:EF2B

Substate $04 brightens for 124 updates and starts the map transition.

```asm
; Source    M   X   Instruction       Interpretation
07:EF2B   8   8   JSR $EFBB         ; The scheduler continues from the previous substate without a reset.
07:EF2E   8   8   INC $35
07:EF30   8   8   LDA $35
07:EF32   8   8   LSR A
07:EF33   8   8   LSR A
07:EF34   8   8   ORA #$E0          ; The computed byte is $E0 OR (counter >> 2). It feeds $00CB through $00CD.
07:EF36   8   8   STA $00CB
07:EF39   8   8   STA $00CC
07:EF3C   8   8   STA $00CD
07:EF3F   8   8   CMP #$FF          ; First $FF at counter $7C.
07:EF41   8   8   BNE $07:EF52
07:EF43   8   8   JSR $F004         ; Clear sixteen map positions.
07:EF46   8   8   LDA #$10
07:EF48   8   8   STA $34           ; Reuse the effect delay as a 16-update hold.
07:EF4A   8   8   LDA #$06
07:EF4C   8   8   STA $02
07:EF4E   8   8   JSL $04D4C9       ; After selecting substate $06 call the shared slot cleanup service.
07:EF52   8   8   RTS
```

### 07:EF53

Substate $06 holds for sixteen calls.

```asm
; Source    M   X   Instruction       Interpretation
07:EF53   8   8   LDA $34
07:EF55   8   8   BEQ $07:EF5B      ; A zero on entry allows movement.
07:EF57   8   8   DEC $34
07:EF59   8   8   BRA $07:EF95      ; Decrementing from 1 to 0 still takes the return path.
```

### 07:EF5B

Translate player and bounds until the right bound equals $1600.

```asm
; Source    M   X   Instruction       Interpretation
07:EF5B   8   8   REP #$20
07:EF5D  16   8   LDA $09DD
07:EF60  16   8   CLC
07:EF61  16   8   ADC #$0002
07:EF64  16   8   STA $09DD         ; Advance player X by two. The actor stays fixed.
07:EF67  16   8   LDA $1E66
07:EF6A  16   8   ADC #$0002        ; Continue the 16-bit addition chain. A wrap on the previous addition contributes carry.
07:EF6D  16   8   STA $1E66
07:EF70  16   8   STA $1E6E         ; Copy the new left bound to its partner.
07:EF73  16   8   LDA $1E68
07:EF76  16   8   ADC #$0002
07:EF79  16   8   STA $1E68
07:EF7C  16   8   STA $1E70         ; Likewise copy the right bound.
07:EF7F  16   8   CMP #$1600        ; Test exact equality after increment. A right bound of $1500 with no wrap or external changes implies 128 moving calls.
07:EF82  16   8   SEP #$20
07:EF84   8   8   BNE $07:EF95
07:EF86   8   8   JSR $F02F         ; Rewrite the first six map positions before releasing control.
07:EF89   8   8   JSL $04D169       ; $04:D169 branches on bit 6 of $0CD3 to restore player or vehicle state.
07:EF8D   8   8   LDA #$7F
07:EF8F   8   8   STA $35           ; Seed the falling ramp at $7F and enter $08.
07:EF91   8   8   LDA #$08
07:EF93   8   8   STA $02
07:EF95   8   8   RTS
```

### 07:EF96

Substate $08 reverses the ramp over 124 calls.

```asm
; Source    M   X   Instruction       Interpretation
07:EF96   8   8   DEC $35           ; Predecrement from 127.
07:EF98   8   8   LDA $35
07:EF9A   8   8   LSR A
07:EF9B   8   8   LSR A
07:EF9C   8   8   ORA #$E0
07:EF9E   8   8   STA $00CB
07:EFA1   8   8   STA $00CC
07:EFA4   8   8   STA $00CD
07:EFA7   8   8   CMP #$E0          ; The first $E0 occurs at 3.
07:EFA9   8   8   BNE $07:EFAF
07:EFAB   8   8   LDA #$0A
07:EFAD   8   8   STA $02           ; Select final substate $0A.
07:EFAF   8   8   RTS
```

### 07:EFB0

Substate $0A disables color math and retires the slot.

```asm
; Source    M   X   Instruction       Interpretation
07:EFB0   8   8   STZ $00CA
07:EFB3   8   8   STZ $2131         ; Clear the shadow and $2131.
07:EFB6   8   8   JSL $02D928       ; $02:D928 clears words +$00, +$02 and +$0E before returning.
07:EFBA   8   8   RTS
```

### 07:EFBB

Schedule effects through the hold and brightening stages.

```asm
; Source    M   X   Instruction       Interpretation
07:EFBB   8   8   PHP               ; Save caller flags. The private caller has 8-bit A and index registers.
07:EFBC   8   8   SEP #$20
07:EFBE   8   8   DEC $34           ; Predecrement. Across 140 calls, starting at 1, this gives 17 effect attempts.
07:EFC0   8   8   BNE $07:F002
07:EFC2   8   8   LDX $03
07:EFC4   8   8   LDA $C3A1,X       ; Load delays 10, 8, 6 and 9 from $06:C3A1 in sequence.
07:EFC7   8   8   STA $34
07:EFC9   8   8   LDA #$23
07:EFCB   8   8   JSL $01802B       ; Request cue $23 before attempting allocation.
07:EFCF   8   8   JSL $04BE35       ; Advance the shared seed at $09D6. The low three bits of A select one of eight signed word pairs.
07:EFD3   8   8   AND #$07
07:EFD5   8   8   ASL A
07:EFD6   8   8   ASL A
07:EFD7   8   8   TAX
07:EFD8   8   8   REP #$21          ; REP clears M and carry for the X sum.
07:EFDA  16   8   LDA $05
07:EFDC  16   8   ADC $C381,X       ; Use stride 4 at $06:C381 and the current actor X.
07:EFDF  16   8   STA $0000
07:EFE2  16   8   INX
07:EFE3  16   8   INX
07:EFE4  16   8   LDA $08
07:EFE6  16   8   ADC $C381,X       ; The Y sum inherits carry from X. At $15E8 each negative X displacement adds one to the nominal Y displacement.
07:EFE9  16   8   STA $0002
07:EFEC  16   8   LDA #$0508
07:EFEF  16   8   STA $0004         ; Set effect arguments $0004 = $08 and $0005 = $05.
07:EFF2  16   8   SEP #$20
07:EFF4   8   8   JSL $04D6AE       ; $04:D6AE allocates through $02:D859, setting ID 2, +$16 = 8, +$0B = 5 and copying XY on success. It stores no backlink here.
07:EFF8   8   8   INC $03           ; Advance the schedule even if no slot was free.
07:EFFA   8   8   LDA $03
07:EFFC   8   8   CMP #$04
07:EFFE   8   8   BCC $07:F002
07:F000   8   8   STZ $03           ; Wrap the index after four entries.
07:F002   8   8   PLP               ; Restore caller widths.
```

### 07:F003

Return to the delay or ramp caller.

```asm
; Source    M   X   Instruction       Interpretation
07:F003   8   8   RTS               ; The PLP immediately before this RTS restores byte widths.
```

### 07:F004

Clear sixteen fixed map cells using absolute XY word pairs.

```asm
; Source    M   X   Instruction       Interpretation
07:F004   8   8   PHP
07:F005   8   8   REP #$20
07:F007  16   8   LDA #$0000
07:F00A  16   8   STA $0008         ; Set the map replacement word to zero. Y is an 8-bit byte offset.
07:F00D  16   8   LDY #$00
07:F00F  16   8   LDA $C329,Y       ; Read X from $06:C329. Coordinates span X $15C8 through $1618 and Y $0A98 through $0AB8.
07:F012  16   8   STA $0000
07:F015  16   8   INY
07:F016  16   8   INY
07:F017  16   8   LDA $C329,Y       ; Read Y from the second word of this record.
07:F01A  16   8   STA $0002
07:F01D  16   8   PHY               ; Preserve the loop index around both helpers.
07:F01E  16   8   JSL $04BEC0       ; $04:BEC0 resolves the cell through $04:BF2F and writes the word in $0008 to $7E2800 indexed by X.
07:F022  16   8   JSL $00BB6C       ; $00:BB6C requests a display update subject to camera bounds.
07:F026  16   8   PLY
07:F027  16   8   INY
07:F028  16   8   INY
07:F029  16   8   CPY #$40          ; Stride four reaches $40 after sixteen records.
07:F02B  16   8   BCC $07:F00F
07:F02D  16   8   PLP               ; Restore M and X before the local return.
```

### 07:F02E

Return from the first map pass.

```asm
; Source    M   X   Instruction       Interpretation
07:F02E   8   8   RTS               ; Resume the primary $04 substate $04 handler.
```

### 07:F02F

Write six replacement cells on reaching the transfer endpoint.

```asm
; Source    M   X   Instruction       Interpretation
07:F02F   8   8   PHP
07:F030   8   8   REP #$20
07:F032  16   8   LDY #$00
07:F034  16   8   LDA $C369,Y       ; Sample every fourth byte at $06:C369 as a word. The six values are $03E1, $03F1, $03D1 and $03F6 three times.
07:F037  16   8   STA $0008
07:F03A  16   8   LDA $C329,Y       ; Reuse the first six XY pairs at $06:C329, covering X $1618 and $1608 at Y $0A98, $0AA8 and $0AB8.
07:F03D  16   8   STA $0000
07:F040  16   8   INY
07:F041  16   8   INY
07:F042  16   8   LDA $C329,Y
07:F045  16   8   STA $0002
07:F048  16   8   PHY
07:F049  16   8   JSL $04BEC0       ; Commit each map word via the same coordinate resolver.
07:F04D  16   8   JSL $00BB6C       ; Follow the write with the camera-sensitive update.
07:F051  16   8   PLY
07:F052  16   8   INY
07:F053  16   8   INY
07:F054  16   8   CPY #$18          ; Stop at byte offset $18, leaving the other ten entries untouched by this pass.
07:F056  16   8   BCC $07:F034
07:F058  16   8   PLP               ; Restore M and X.
```

### 07:F059

Return from the second map pass.

```asm
; Source    M   X   Instruction       Interpretation
07:F059   8   8   RTS               ; Resume at the player control release.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/06.xlevel`
- `XSharp.Enemies.X3/Roster.cs`

## Open questions

- No controller-only trace was run. The room lock preceding the placement in 06.xlevel spans X 5376 to 5631, but the live right bound at transfer start remains unverified. The request can be skipped and the later release has no matching local success test.
- With uninterrupted calls after a breaking hit, the sequence costs 282 plus the number of movement updates. Verify the initial and final bounds, carry behavior, player or vehicle control, weapon interactions, effect allocation and second map pass in a stage trace.
- States $06 and $08 reuse the receiver, while $0A calls the shared $02:DDF6 path. No local transition from the initialized sequence to those three primary offsets was found.
- The imported entity is generic and Roster.cs lists no explicit $2A controller. This does not establish which runtime system, if any, handles it. A canonical actor name and managed parity remain unverified.
