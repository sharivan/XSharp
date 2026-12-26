# X2 — Type 1 $3F and its seven dynamic subtypes

X2 USA. No static type 1 ID $3F events appear in the stage inventory. Seven even subtypes are constructed in code. The type 3 selector replacement at $29:8009 provides a path to owner $68 when $1FAE equals 4. Its initial submode spawns two map editors at player X=$0E40 or beyond. Each issues command $0C on calls 1, 4 and 7 at Y=$01A0, $01B0 and $01C0. Other callers produce two linked followers, a fixed horizontal flight, a frame-gated effect source, a short alternating visibility sequence and a shared gate writer. The ordinary and restricted pool scans treat positive and negative low header bytes differently.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 $3F slot | +$00 | 1 | Eligibility marker. The direct pair increments from zero and the shared constructor decrements to $FF. | `80:D010`, `80:D035`, `29:BA91`, `29:BAB2`, `29:C616` |
| Type 1 $3F slot | +$01 | 1 | Mode 0 or 2 for subtypes 0..8. Subtype 12 uses an initialization latch equal to one. | `02:E95A`, `02:E970`, `02:E9DC`, `02:EA35`, `02:EA85`, `02:EADE`, `02:EAE2` |
| Type 1 $3F slot | +$02 | 1 | Cleared by the checked constructor. Subtype 4 reads a caller override as the sequence selector. | `29:C5E0`, `02:E9F5`, `29:C123` |
| Type 1 $3F slot | +$03 | 1 | Caller-supplied subtype 4 control argument. | `02:EA10`, `29:C128` |
| Type 1 $3F slot | +$05 | 2 | Integer X. Copied from a linked slot, set by a constructor or overwritten on subtype initialization. | `02:E994`, `02:EA00`, `02:EA55`, `29:BAA3`, `29:BAC4` |
| Type 1 $3F slot | +$08 | 2 | Integer Y. Subtype 12 adds 16 after saving each displacement. | `02:E999`, `02:EA05`, `02:EA5A`, `02:EAF9`, `02:EAFF` |
| Type 1 $3F slot | +$0A | 1 | Type 1 ID $3F. Separate from the linked owner ID $68. | `80:D018`, `80:D03F`, `29:BA96`, `29:BAB7`, `29:C61B` |
| Type 1 $3F slot | +$0B | 1 | Seven even offsets, $00 through $0C. Subtype 2 also tests this byte when gating visibility. | `02:E947`, `02:E9B9`, `29:BA9B`, `29:BABC`, `29:C5DD` |
| Type 1 $3F slot | +$11 | 1 | Attribute byte copied from shared scratch. Bit 6 mirrors the initial signed X displacement. | `29:C5E6`, `29:C5EB`, `02:E982`, `02:E9F0`, `02:EAA0` |
| Type 1 $3F slot | +$12 | 1 | Subtype attribute. Subtype 8 increments by two on odd countdown values. | `02:E9D1`, `02:EA4A`, `02:EAA8`, `02:EAC2`, `02:EAC4` |
| Type 1 $3F slot | +$1A | 2 | Subtype 4 horizontal velocity $0600. Subtype 6 reuses only the low byte for its 60-tick duration. | `02:EA0A`, `02:EA4E`, `02:EA5E` |
| Type 1 $3F slot | +$1C | 2 | Vertical velocity held at zero in subtype 4. | `02:EA0C` |
| Type 1 $3F slot | +$1E | 2 | Pointer to the linked owner in subtypes 0 and 2. Subtypes 8 and 12 reuse the low byte as a countdown or remaining edits. | `02:E98F`, `02:EAB6`, `02:EAB8`, `02:EAE6`, `02:EB13`, `29:C64E`, `29:C66D` |
| Type 1 $3F slot | +$1F | 1 | High byte of the owner pointer or the independent subtype 12 delay, initially 1 then 3. | `02:EAEA`, `02:EAEC`, `02:EB11` |
| Owner direct page | +$0A | 1 | Linked selector must be $68. There is no separate check for a nonzero owner header in the tracking routine. | `02:E99D`, `02:E9A0` |
| WRAM bank $7F | $CD90 | 1 | Shared nonzero requirement for subtypes 0 and 2. | `02:E9A7`, `29:C213` |
| Low WRAM | $09CC | 1 | Low bit controls visibility of subtype 2 after advancement. | `02:E9BD` |
| Low WRAM | $1F4F | 1 | Subtype 10 waits for zero and writes $7F once. | `02:EACF`, `02:EAD7` |
| Low WRAM | $002C | 4 | Map service X and Y displacement words, copied before advancing Y. | `02:EAF4`, `02:EAF9`, `02:EB05` |
| Low WRAM | $1FAE | 1 | Variant byte. Four selects the type 3 replacement. | `29:8000`, `29:8005` |
| Low WRAM | $09DD | 2 | Integer player X tested before the map editor pair. | `29:BA71`, `29:BA74` |
| Low WRAM | $0000 | 1 | Requested subtype argument for the shared constructor. | `29:C5DA`, `29:C633`, `29:C654`, `29:C115`, `29:C02D`, `2A:E9F1`, `29:C7B2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:E94C` | `5A E9` | `02` | `02:E95A` | `02:E949` | Type 1 subtype 0 in program bank $02. |
| `02:E95F` | `63 E9` | `02` | `02:E963` | `02:E95C` | Subtype 0 setup. |
| `02:E961` | `8D E9` | `02` | `02:E98D` | `02:E95C` | Subtype 0 update. |
| `02:E94E` | `70 E9` | `02` | `02:E970` | `02:E949` | Type 1 subtype 2 in program bank $02. |
| `02:E975` | `79 E9` | `02` | `02:E979` | `02:E972` | Subtype 2 setup. |
| `02:E977` | `8D E9` | `02` | `02:E98D` | `02:E972` | Subtype 2 update. |
| `02:E950` | `DC E9` | `02` | `02:E9DC` | `02:E949` | Type 1 subtype 4 in program bank $02. |
| `02:E9E1` | `E5 E9` | `02` | `02:E9E5` | `02:E9DE` | Subtype 4 setup. |
| `02:E9E3` | `16 EA` | `02` | `02:EA16` | `02:E9DE` | Subtype 4 update. |
| `02:E952` | `35 EA` | `02` | `02:EA35` | `02:E949` | Type 1 subtype 6 in program bank $02. |
| `02:EA3A` | `3E EA` | `02` | `02:EA3E` | `02:EA37` | Subtype 6 setup. |
| `02:EA3C` | `5E EA` | `02` | `02:EA5E` | `02:EA37` | Subtype 6 update. |
| `02:E954` | `85 EA` | `02` | `02:EA85` | `02:E949` | Type 1 subtype 8 in program bank $02. |
| `02:EA8A` | `8E EA` | `02` | `02:EA8E` | `02:EA87` | Subtype 8 setup. |
| `02:EA8C` | `B8 EA` | `02` | `02:EAB8` | `02:EA87` | Subtype 8 update. |
| `02:E956` | `CF EA` | `02` | `02:EACF` | `02:E949` | Type 1 subtype 10 in program bank $02. |
| `02:E958` | `DE EA` | `02` | `02:EADE` | `02:E949` | Type 1 subtype 12 in program bank $02. |
| `80:F6D1` | `12 F8` | `80` | `80:F812` | `80:D01C` | Ordinary type 1 ID $3F dispatch word at $F653 + $7E. |
| `80:F813` | `47 E9 02` | encoded | `02:E947` | `80:F812` | Full long-call operand for the type 1 $3F bridge. |
| `02:E968` | `C9 E9` | `02` | `02:E9C9` | `02:E967` | Common attribute initializer for subtypes 0 and 2. |
| `02:E9B0` | `5C DB 00` | encoded | `00:DB5C` | `02:E9AF` | Release the slot when the linked actor or shared byte no longer matches. |
| `29:BA8E` | `97 DA 00` | encoded | `00:DA97` | `29:BA8D` | First type 1 slot request. |
| `29:BAAF` | `97 DA 00` | encoded | `00:DA97` | `29:BAAE` | Second type 1 slot request. |
| `29:C611` | `97 DA 00` | encoded | `00:DA97` | `29:C610` | Checked type 1 slot request. |
| `02:EB06` | `11 A8 2A` | encoded | `2A:A811` | `02:EB05` | Stage map service that preserves the supplied displacements. |
| `02:EA17` | `AF D9 00` | encoded | `00:D9AF` | `02:EA16` | Integrate signed velocity. |
| `02:EA82` | `0B E1 08` | encoded | `08:E10B` | `02:EA81` | Frame-gated region service. |
| `02:EB19` | `5C DB 00` | encoded | `00:DB5C` | `02:EB18` | Slot release on the final map edit. |
| `80:FC5E` | `59 FE` | `80` | `80:FE59` | `80:D225` | Type 3 ID $68. |
| `29:BA4D` | `4F BA` | `29` | `29:BA4F` | `29:BA49` | Masked subtype zero. |
| `29:BA54` | `5E BA` | `29` | `29:BA5E` | `29:BA51` | Primary mode zero. |
| `29:BA63` | `6F BA` | `29` | `29:BA6F` | `29:BA60` | Initial submode zero. |
| `29:C20F` | `31 C6` | `29` | `29:C631` | `29:C20E` | Follower pair builder. |
| `80:FE5A` | `44 BA 29` | encoded | `29:BA44` | `80:FE59` | Replacement actor entry. |
| `29:C64A` | `0D C6 29` | encoded | `29:C60D` | `29:C649` | Construct subtype 0. |
| `29:C669` | `0D C6 29` | encoded | `29:C60D` | `29:C668` | Construct subtype 2. |
| `29:C11E` | `0D C6 29` | encoded | `29:C60D` | `29:C11D` | Construct subtype 4. |
| `29:C031` | `0D C6 29` | encoded | `29:C60D` | `29:C030` | Construct subtype 6. |
| `2A:EA04` | `0D C6 29` | encoded | `29:C60D` | `2A:EA03` | Construct subtype 8. |
| `29:C7B6` | `0D C6 29` | encoded | `29:C60D` | `29:C7B5` | Construct subtype 10. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D008

Ordinary type 1 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; D starts at $1818.
80:D00E  16   8   SEP #$30          ; Eight-bit accumulator and indexes.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Process every nonzero low header byte.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Double $3F for offset $7E into the type 1 table.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Stride $20. Forty slots before $1D18.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted type 1 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip a zero header.
80:D039   8   8   BPL $80:D048      ; Only a negative header reaches the dispatcher.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Same ID word as the normal pass.
80:D046   8   8   BRA $80:D050
```

### 80:D048

Alternate branch for a positive header.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Call the common visibility service only with bit 7 set.
80:D04C   8   8   JSL $00D859
80:D050   8   8   REP #$21
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032      ; Retain the same stride and end address.
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F812

Shared bridge for $3F.

```asm
; Source    M   X   Instruction       Interpretation
80:F812   8   8   JSL $02E947       ; Current type 1 object in D.
80:F816   8   8   RTS               ; Return to either slot pass.
```

### 02:E947

Dispatch directly by the subtype byte.

```asm
; Source    M   X   Instruction       Interpretation
02:E947   8   8   LDX $0B           ; Already doubled. There is no range check here.
02:E949   8   8   JMP ($E94C,X)     ; Seven words for even selectors 0..$0C.
```

### 02:E95A

Subtype 0 mode selection.

```asm
; Source    M   X   Instruction       Interpretation
02:E95A   8   8   LDX $01           ; Even offset at +$01.
02:E95C   8   8   JMP ($E95F,X)     ; Two bank $02 targets.
```

### 02:E970

Subtype 2 mode selection.

```asm
; Source    M   X   Instruction       Interpretation
02:E970   8   8   LDX $01           ; Even offset at +$01.
02:E972   8   8   JMP ($E975,X)     ; Two bank $02 targets.
```

### 02:E9DC

Subtype 4 mode selection.

```asm
; Source    M   X   Instruction       Interpretation
02:E9DC   8   8   LDX $01           ; Even offset at +$01.
02:E9DE   8   8   JMP ($E9E1,X)     ; Two bank $02 targets.
```

### 02:EA35

Subtype 6 mode selection.

```asm
; Source    M   X   Instruction       Interpretation
02:EA35   8   8   LDX $01           ; Even offset at +$01.
02:EA37   8   8   JMP ($EA3A,X)     ; Two bank $02 targets.
```

### 02:EA85

Subtype 8 mode selection.

```asm
; Source    M   X   Instruction       Interpretation
02:EA85   8   8   LDX $01           ; Even offset at +$01.
02:EA87   8   8   JMP ($EA8A,X)     ; Two bank $02 targets.
```

### 02:E963

Subtype 0 defers owner synchronization.

```asm
; Source    M   X   Instruction       Interpretation
02:E963   8   8   LDA #$02
02:E965   8   8   STA $01           ; Switch to mode 2.
02:E967   8   8   JSR $E9C9         ; Initialize shared attributes.
02:E96A   8   8   LDA #$07
02:E96C   8   8   JML $08C690       ; Select sequence 7 and return directly.
```

### 02:E979

Subtype 2 proceeds directly to owner synchronization.

```asm
; Source    M   X   Instruction       Interpretation
02:E979   8   8   LDA #$02
02:E97B   8   8   STA $01
02:E97D   8   8   LDA $11
02:E97F   8   8   CLC
02:E980   8   8   ADC #$02
02:E982   8   8   STA $11           ; Add two to the local attribute byte.
02:E984   8   8   JSR $E9C9         ; Same setup as subtype 0.
02:E987   8   8   LDA #$0E
02:E989   8   8   JSL $08C690       ; Select sequence $0E and fall through to the shared update.
```

### 02:E98D

Subtypes 0 and 2 track a linked $68 slot.

```asm
; Source    M   X   Instruction       Interpretation
02:E98D   8   8   REP #$30
02:E98F  16  16   LDX $1E           ; Use the full owner address at +$1E.
02:E991  16  16   LDA $0005,X
02:E994  16  16   STA $05           ; Copy X before verifying the selector.
02:E996  16  16   LDA $0008,X
02:E999  16  16   STA $08           ; Copy Y.
02:E99B  16  16   SEP #$20
02:E99D   8  16   LDA $000A,X
02:E9A0   8  16   CMP #$68
02:E9A2   8  16   BNE $02:E9AD      ; Reject any other ID.
02:E9A4   8  16   LDA $0002,X       ; The subsequent load overwrites this read before the branch.
02:E9A7   8  16   LDA $7FCD90
02:E9AB   8  16   BNE $02:E9B3      ; Require a nonzero shared byte, independently of owner +$02.
02:E9AD   8  16   SEP #$10
02:E9AF   8   8   JML $00DB5C       ; Clear this type 1 slot on failure.
```

### 02:E9C9

Shared local initialization.

```asm
; Source    M   X   Instruction       Interpretation
02:E9C9   8   8   LDA $7F8239
02:E9CD   8   8   STA $18           ; Copy the value indexed by $39.
02:E9CF   8   8   LDA #$00
02:E9D1   8   8   STA $12           ; Zero +$12.
02:E9D3   8   8   LDA #$39
02:E9D5   8   8   STA $10           ; Set +$10 to $39.
02:E9D7   8   8   LDA #$3A
02:E9D9   8   8   STA $16           ; Set +$16 to $3A.
02:E9DB   8   8   RTS
```

### 02:E9B3

Advance both linked variants, then apply different visibility gates.

```asm
; Source    M   X   Instruction       Interpretation
02:E9B3   8  16   SEP #$10          ; Restore byte indexes.
02:E9B5   8   8   JSL $08C673       ; Advance even on a suppressed update.
02:E9B9   8   8   LDA $0B
02:E9BB   8   8   BEQ $02:E9C4      ; Subtype zero always calls the common visibility routine.
02:E9BD   8   8   LDA $09CC
02:E9C0   8   8   AND #$01
02:E9C2   8   8   BEQ $02:E9C8      ; Subtype 2 skips it on even global ticks.
02:E9C4   8   8   JML $00D859
```

### 02:E9E5

Subtype 4 starts a horizontal flight.

```asm
; Source    M   X   Instruction       Interpretation
02:E9E5   8   8   LDA #$02
02:E9E7   8   8   STA $01
02:E9E9   8   8   LDA $11
02:E9EB   8   8   CLC
02:E9EC   8   8   ADC #$02
02:E9EE   8   8   ORA #$40
02:E9F0   8   8   STA $11           ; Add two to the attribute and force bit 6.
02:E9F2   8   8   JSR $E9C9
02:E9F5   8   8   LDA $02           ; Use the caller-provided +$02 as the sequence index.
02:E9F7   8   8   JSL $08C690
02:E9FB   8   8   REP #$20
02:E9FD  16   8   LDA #$0DC0
02:EA00  16   8   STA $05           ; X=$0DC0.
02:EA02  16   8   LDA #$01BA
02:EA05  16   8   STA $08           ; Y=$01BA.
02:EA07  16   8   LDA #$0600
02:EA0A  16   8   STA $1A           ; Velocity $0600, six pixels per integration.
02:EA0C  16   8   STZ $1C           ; Zero vertical velocity.
02:EA0E  16   8   SEP #$20
02:EA10   8   8   LDA $03
02:EA12   8   8   JSL $00851E       ; Pass +$03 to the common request service and continue into movement.
```

### 02:EA16

Move before the subtype 4 endpoint test.

```asm
; Source    M   X   Instruction       Interpretation
02:EA16   8   8   JSL $00D9AF       ; The first integration occurs in setup.
02:EA1A   8   8   REP #$20
02:EA1C  16   8   LDA $05
02:EA1E  16   8   CMP #$0EA8
02:EA21  16   8   SEP #$20
02:EA23   8   8   BMI $02:EA2D      ; Continue below X=$0EA8 for this ordinary range.
02:EA25   8   8   JSL $08E0F0       ; The 39th six-pixel integration reaches $0EAA. Request a terminal effect.
02:EA29   8   8   JML $00DB5C       ; Discard without clamping X.
```

### 02:EA3E

Subtype 6 fixes the center and starts a countdown.

```asm
; Source    M   X   Instruction       Interpretation
02:EA3E   8   8   LDA #$02
02:EA40   8   8   STA $01
02:EA42   8   8   LDA $7F8239
02:EA46   8   8   STA $18
02:EA48   8   8   LDA #$08
02:EA4A   8   8   STA $12
02:EA4C   8   8   LDA #$3C
02:EA4E   8   8   STA $1A           ; Load 60 into a one-byte timer.
02:EA50   8   8   REP #$20
02:EA52  16   8   LDA #$0E68
02:EA55  16   8   STA $05           ; X=$0E68.
02:EA57  16   8   LDA #$01B5
02:EA5A  16   8   STA $08           ; Y=$01B5. Enter countdown immediately.
02:EA5C  16   8   SEP #$20
```

### 02:EA5E

Subtype 6 checks expiry first.

```asm
; Source    M   X   Instruction       Interpretation
02:EA5E   8   8   DEC $1A           ; The first update leaves 59.
02:EA60   8   8   BNE $02:EA66      ; Only nonzero remaining values request an effect.
02:EA62   8   8   JML $00DB5C       ; The 60th call releases the slot.
```

### 02:EA8E

Subtype 8 sets up a short sequence.

```asm
; Source    M   X   Instruction       Interpretation
02:EA8E   8   8   LDA #$02
02:EA90   8   8   STA $01
02:EA92   8   8   LDA $7F829B
02:EA96   8   8   STA $18
02:EA98   8   8   LDA $11
02:EA9A   8   8   AND #$C0          ; Keep the high two attribute bits.
02:EA9C   8   8   ORA $7F839B
02:EAA0   8   8   STA $11           ; Merge with the shared byte.
02:EAA2   8   8   LDA #$9B
02:EAA4   8   8   STA $10
02:EAA6   8   8   LDA #$02
02:EAA8   8   8   STA $12           ; Start +$12 at 2.
02:EAAA   8   8   LDA #$94
02:EAAC   8   8   STA $16
02:EAAE   8   8   LDA #$00
02:EAB0   8   8   JSL $08C690       ; Set sequence zero.
02:EAB4   8   8   LDA #$06
02:EAB6   8   8   STA $1E           ; Set a countdown of six, then decrement immediately.
```

### 02:EAB8

Alternate attribute changes and visibility calls.

```asm
; Source    M   X   Instruction       Interpretation
02:EAB8   8   8   DEC $1E
02:EABA   8   8   BMI $02:EACB      ; Value $FF retires the child on update seven.
02:EABC   8   8   LDA $1E
02:EABE   8   8   AND #$01
02:EAC0   8   8   BEQ $02:EAC7      ; At 4, 2 and 0 call the visibility service.
02:EAC2   8   8   INC $12           ; At 5, 3 and 1 raise +$12 twice.
02:EAC4   8   8   INC $12
02:EAC6   8   8   RTL               ; Return without the visibility call.
```

### 02:EACF

Subtype 10 waits for the global byte to be zero.

```asm
; Source    M   X   Instruction       Interpretation
02:EACF   8   8   LDA $1F4F
02:EAD2   8   8   BEQ $02:EAD5      ; A nonzero value leaves the slot pending.
02:EAD4   8   8   RTL
```

### 02:EAD5

Set the shared gate once.

```asm
; Source    M   X   Instruction       Interpretation
02:EAD5   8   8   LDA #$7F
02:EAD7   8   8   STA $1F4F         ; Publish $7F.
02:EADA   8   8   JML $00DB5C       ; Release the slot immediately.
```

### 02:EADE

Subtype 12 makes three stage map requests.

```asm
; Source    M   X   Instruction       Interpretation
02:EADE   8   8   LDA $01
02:EAE0   8   8   BNE $02:EAEC
02:EAE2   8   8   INC $01           ; Latch the first update with mode 1.
02:EAE4   8   8   LDA #$03
02:EAE6   8   8   STA $1E           ; Three requests remain.
02:EAE8   8   8   LDA #$01
02:EAEA   8   8   STA $1F           ; The initial delay is one tick.
02:EAEC   8   8   DEC $1F           ; Count down on the first call as well.
02:EAEE   8   8   BNE $02:EB17
02:EAF0   8   8   REP #$21
02:EAF2  16   8   LDA $05
02:EAF4  16   8   STA $002C         ; Publish current X as the horizontal displacement.
02:EAF7  16   8   LDA $08
02:EAF9  16   8   STA $002E         ; Publish current Y before advancing it.
02:EAFC  16   8   ADC #$0010
02:EAFF  16   8   STA $08           ; Move the stored Y down 16 for the next request.
02:EB01  16   8   SEP #$20
02:EB03   8   8   LDA #$0C
02:EB05   8   8   JSL $2AA811       ; Apply command $0C using the two displacement words.
02:EB09   8   8   LDA #$0C
02:EB0B   8   8   JSL $00851E       ; Issue the accompanying control request.
02:EB0F   8   8   LDA #$03
02:EB11   8   8   STA $1F           ; Reload three ticks.
02:EB13   8   8   DEC $1E
02:EB15   8   8   BEQ $02:EB18      ; The third request completes on update seven.
02:EB17   8   8   RTL
```

### 29:BA8D

First direct construction of a subtype 12 slot.

```asm
; Source    M   X   Instruction       Interpretation
29:BA8D   8   8   JSL $00DA97       ; The type 1 allocator returns byte A and word X.
```

### 29:BA91

Initialize the first column and request a second.

```asm
; Source    M   X   Instruction       Interpretation
29:BA91   8  16   INC $0000,X       ; No allocation result test before incrementing the low header.
29:BA94   8  16   LDA #$3F
29:BA96   8  16   STA $000A,X       ; Type 1 ID $3F.
29:BA99   8  16   LDA #$0C
29:BA9B   8  16   STA $000B,X       ; First subtype $0C.
29:BA9E   8  16   REP #$20
29:BAA0  16  16   LDA #$0E00
29:BAA3  16  16   STA $0005,X       ; First X=$0E00.
29:BAA6  16  16   LDA #$01A0
29:BAA9  16  16   STA $0008,X       ; Both start at Y=$01A0.
29:BAAC  16  16   SEP #$20
29:BAAE   8  16   JSL $00DA97       ; Call the type 1 allocator again.
```

### 29:BAB2

Initialize the second column.

```asm
; Source    M   X   Instruction       Interpretation
29:BAB2   8  16   INC $0000,X       ; Same unchecked increment.
29:BAB5   8  16   LDA #$3F
29:BAB7   8  16   STA $000A,X
29:BABA   8  16   LDA #$0C
29:BABC   8  16   STA $000B,X       ; Second subtype $0C.
29:BABF   8  16   REP #$20
29:BAC1  16  16   LDA #$0EF0
29:BAC4  16  16   STA $0005,X       ; Second X=$0EF0.
29:BAC7  16  16   LDA #$01A0
29:BACA  16  16   STA $0008,X       ; Y=$01A0.
29:BACD  16  16   SEP #$30
29:BACF   8   8   LDA #$02
29:BAD1   8   8   STA $02           ; Advance the spawning controller.
29:BAD3   8   8   SEP #$20
29:BAD5   8   8   RTS
```

### 00:DA97

Allocator for type 1 slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A zero header word branches to $00:DAFF, which returns Z set.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; On complete exhaustion X reaches $1D18.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Report failure with A=1, Z clear.
00:DAB0   8  16   RTL
```

### 29:C60D

Checked construction with a signed active marker.

```asm
; Source    M   X   Instruction       Interpretation
29:C60D   8   8   PHP
29:C60E   8   8   SEP #$20
29:C610   8   8   JSL $00DA97       ; Request a type 1 slot. X returns 16-bit.
```

### 29:C614

The checked path skips initialization on failure.

```asm
; Source    M   X   Instruction       Interpretation
29:C614   8  16   BNE $29:C60B      ; Nonzero allocator result restores flags without writing.
29:C616   8  16   DEC $0000,X       ; Decrement zero to $FF, eligible in both passes.
29:C619   8  16   LDA #$3F
29:C61B   8  16   STA $000A,X       ; Store ID $3F.
29:C61E   8  16   BRA $29:C5DA      ; Join shared initialization.
```

### 29:C5DA

Copy subtype, attributes and parent-relative position.

```asm
; Source    M   X   Instruction       Interpretation
29:C5DA   8  16   LDA $0000
29:C5DD   8  16   STA $000B,X       ; Subtype from scratch $0000.
29:C5E0   8  16   STZ $0002,X       ; Reset child +$02.
29:C5E3   8  16   LDA $0006
29:C5E6   8  16   STA $0011,X       ; Copy scratch $0006 into +$11.
29:C5E9   8  16   REP #$21
29:C5EB  16  16   BIT $0010,X
29:C5EE  16  16   BVC $29:C5FA      ; Word BIT tests bit 6 of +$11 for horizontal mirroring.
29:C5F0  16  16   LDA $0002
29:C5F3  16  16   EOR #$FFFF
29:C5F6  16  16   INC A
29:C5F7  16  16   STA $0002         ; Negation modifies the scratch offset.
29:C5FA  16  16   LDA $05
29:C5FC  16  16   ADC $0002
29:C5FF  16  16   STA $0005,X       ; Owner X plus adjusted offset.
29:C602  16  16   LDA $08
29:C604  16  16   CLC
29:C605  16  16   ADC $0004
29:C608  16  16   STA $0008,X       ; Owner Y plus displacement.
29:C60B  16  16   PLP               ; Restore caller widths.
```

### 02:E9C8

Subtype 2 suppressed visibility.

```asm
; Source    M   X   Instruction       Interpretation
02:E9C8   8   8   RTL               ; Return after sequence advancement.
```

### 02:EA2D

Subtype 4 in flight.

```asm
; Source    M   X   Instruction       Interpretation
02:EA2D   8   8   JSL $08C673       ; Advance on each nonterminal call.
02:EA31   8   8   JML $00D859       ; Join common visibility.
```

### 02:EA66

Subtype 6 submits a masked region request.

```asm
; Source    M   X   Instruction       Interpretation
02:EA66   8   8   REP #$20
02:EA68  16   8   STZ $0000         ; Zero the X and Y displacements.
02:EA6B  16   8   STZ $0002
02:EA6E  16   8   LDA #$0030
02:EA71  16   8   STA $0004         ; Bit mask $0030 permits only X offsets 0, 16, 32 or 48.
02:EA74  16   8   LDA #$0010
02:EA77  16   8   STA $0006         ; Bit mask $0010 permits Y offsets 0 or 16.
02:EA7A  16   8   SEP #$20
02:EA7C   8   8   LDA #$0F
02:EA7E   8   8   STA $0008         ; Require the low four bits of the global tick to be clear.
02:EA81   8   8   JML $08E10B       ; Tail-call the region service. The 59 requests do not guarantee 59 allocations.
```

### 02:EAC7

Subtype 8 on an even countdown.

```asm
; Source    M   X   Instruction       Interpretation
02:EAC7   8   8   JML $00D859       ; Submit visibility.
```

### 02:EACB

Subtype 8 after countdown underflow.

```asm
; Source    M   X   Instruction       Interpretation
02:EACB   8   8   JML $00DB5C       ; Clear the slot.
```

### 02:EB18

Subtype 12 has no map requests left.

```asm
; Source    M   X   Instruction       Interpretation
02:EB18   8   8   JML $00DB5C       ; Release on the third request.
```

### 00:DAFF

Successful type 1 allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Preserve 16-bit X and set Z, returning byte A.
00:DB01   8  16   RTL
```

### 29:C60C

Shared constructor return.

```asm
; Source    M   X   Instruction       Interpretation
29:C60C   8   8   RTL               ; Widths follow the caller after PLP. RTL is independent of them.
```

### 29:8000

A variant-dependent type 3 replacement supplies an owner.

```asm
; Source    M   X   Instruction       Interpretation
29:8000   8   8   LDA $1FAE
29:8003   8   8   CMP #$04
29:8005   8   8   BNE $29:800C      ; Skip replacement unless $1FAE is four.
29:8007   8   8   LDA #$68
29:8009   8   8   STA $0A           ; Replace the type 3 ID with $68 for the next dispatch.
29:800B   8   8   RTL
```

### 80:D221

Trace the type 3 owner separately.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Offset $D0 leads to the owner bridge.
```

### 80:FE59

Owner bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE59   8   8   JSL $29BA44       ; Transfer to the replacement controller.
80:FE5D   8   8   RTS
```

### 29:BA44

Owner subtype dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:BA44   8   8   LDA $0B
29:BA46   8   8   AND #$7F          ; Ignore bit 7.
29:BA48   8   8   TAX
29:BA49   8   8   JSR ($BA4D,X)     ; Follow offset zero.
29:BA4C   8   8   RTL
```

### 29:BA4F

Select the owner's primary mode.

```asm
; Source    M   X   Instruction       Interpretation
29:BA4F   8   8   LDX $01
29:BA51   8   8   JMP ($BA54,X)     ; Mode zero reaches the initial submode table.
```

### 29:BA5E

Select the owner's initial submode.

```asm
; Source    M   X   Instruction       Interpretation
29:BA5E   8   8   LDX $02
29:BA60   8   8   JMP ($BA63,X)     ; Follow the first word for the player threshold.
```

### 29:BA6F

Threshold before creating the two subtype 12 children.

```asm
; Source    M   X   Instruction       Interpretation
29:BA6F   8   8   REP #$20
29:BA71  16   8   LDA $09DD
29:BA74  16   8   CMP #$0E40
29:BA77  16   8   BMI $29:BAD3      ; When player X minus $0E40 is negative, bypass both attempts.
29:BA79  16   8   LDA #$0E00
29:BA7C  16   8   STA $1E6E
29:BA7F  16   8   STA $1E70         ; Set horizontal camera limit words.
29:BA82  16   8   LDA #$0110
29:BA85  16   8   STA $1E78
29:BA88  16   8   STA $1E7E         ; Set the vertical limit words.
29:BA8B  16   8   SEP #$20          ; Only A is narrowed. X is still byte-sized until the first allocator call.
```

### 29:C20E

Publish the shared tracking flag after asking for two followers.

```asm
; Source    M   X   Instruction       Interpretation
29:C20E   8   8   JSR $C631         ; Call the link builder.
29:C211   8   8   LDA #$01
29:C213   8   8   STA $7FCD90       ; Set $7F:CD90 to one.
```

### 29:C631

Build the subtype 0 and 2 links in order.

```asm
; Source    M   X   Instruction       Interpretation
29:C631   8   8   REP #$10
29:C633   8  16   STZ $0000         ; Start with subtype zero.
29:C636   8  16   REP #$20
29:C638  16  16   STZ $0002
29:C63B  16  16   STZ $0004         ; Zero both displacements.
29:C63E  16  16   LDA $11
29:C640  16  16   AND #$0040
29:C643  16  16   ORA #$002B
29:C646  16  16   STA $0006
29:C649  16  16   JSL $29C60D       ; Ask for the first child.
29:C64D  16  16   TDC
29:C64E  16  16   STA $001E,X       ; Unconditionally store owner D on return.
29:C651  16  16   LDA #$0002
29:C654  16  16   STA $0000         ; Second subtype is 2.
29:C657  16  16   STZ $0002
29:C65A  16  16   STZ $0004
29:C65D  16  16   LDA $11
29:C65F  16  16   AND #$0040
29:C662  16  16   ORA #$002D
29:C665  16  16   STA $0006
29:C668  16  16   JSL $29C60D       ; Ask for the second child.
29:C66C  16  16   TDC
29:C66D  16  16   STA $001E,X       ; Repeat the link store without checking X.
29:C670  16  16   SEP #$30
29:C672   8   8   RTS
```

### 29:C111

A subtype 4 producer overrides two child arguments.

```asm
; Source    M   X   Instruction       Interpretation
29:C111   8   8   REP #$10
29:C113   8  16   LDA #$04
29:C115   8  16   STA $0000         ; Request subtype 4.
29:C118   8  16   LDA $11
29:C11A   8  16   STA $0006
29:C11D   8  16   JSL $29C60D       ; The generic constructor initializes the object.
29:C121   8  16   LDA #$10
29:C123   8  16   STA $0002,X       ; Override +$02 with $10.
29:C126   8  16   LDA #$05
29:C128   8  16   STA $0003,X       ; Set +$03 to 5.
29:C12B   8  16   SEP #$10
```

### 29:C02B

Subtype 6 construction site.

```asm
; Source    M   X   Instruction       Interpretation
29:C02B   8   8   LDA #$06
29:C02D   8   8   STA $0000
29:C030   8   8   JSL $29C60D       ; Uses the shared constructor. The child then overrides position.
```

### 2A:E9EF

A separate caller requests subtype 8.

```asm
; Source    M   X   Instruction       Interpretation
2A:E9EF   8   8   LDA #$08
2A:E9F1   8   8   STA $0000         ; Request subtype 8.
2A:E9F4   8   8   REP #$20
2A:E9F6  16   8   STZ $0002
2A:E9F9  16   8   STZ $0004         ; Zero both displacements.
2A:E9FC  16   8   SEP #$20
2A:E9FE   8   8   LDA $11
2A:EA00   8   8   STA $0006
2A:EA03   8   8   JSL $29C60D       ; Use the same checked constructor.
2A:EA07   8   8   DEC $38           ; Decrement the local countdown.
```

### 29:C7AC

Subtype 10 construction site.

```asm
; Source    M   X   Instruction       Interpretation
29:C7AC   8   8   JSL $02E7B4
29:C7B0   8   8   LDA #$0A
29:C7B2   8   8   STA $0000         ; Select $0A.
29:C7B5   8   8   JSL $29C60D       ; Request the child that waits on $1F4F.
29:C7B9   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-beetron.md`
- `docs/parity/native-code/x2/x2-actor-barrier-attacker.md`
- `docs/parity/native-code/x2/x2-actor-crash-roader.md`
- `docs/parity/native-code/x2/x2-event-dispatch.md`
- `docs/parity/native-code/x2/x2-actor-chop-register.md`
- `docs/parity/native-code/x2/x2-actor-installer.md`

## Open questions

- The verified callers establish construction paths. They do not prove every caller executes in one stage, which stage command list is active, or which object slots are free in a live session.
- The allocator returns X=$1D18 when all forty words are nonzero. The direct subtype 12 pair writes through X even on failure. The checked constructor skips its internal writes but restores caller flags, and callers can still write the owner link or subtype 4 arguments through the returned X. The impact of this boundary case has not been measured.
- Owner validity is tested by ID and a shared byte. The follower update does not prove that the slot still belongs to the original owner.
