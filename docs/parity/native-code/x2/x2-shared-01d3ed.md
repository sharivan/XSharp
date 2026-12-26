# X2 — Pickup contact boxes before and after Strike Chain attachment

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Item ID 1 restores weapon energy and ID 2 restores health. Both wrappers call $01:D3ED after their phase, even after local retirement. With nonzero +$28 the service stores $E282 at +$20. Otherwise a zero low-seven-bit subtype selects $E278 and any nonzero value selects $E26E. In data bank $06 these select centered horizontal and vertical half extents of (16,6), (6,6) and (4,4), respectively. The chain sets the attachment byte without refreshing the pointer. On the next admitted item phase the attachment can already suppress the terrain call and supported countdown while the player contact check still reads the earlier box. The wrapper then installs the new box. Release can produce the reverse delay. XSharp Item.GetHitbox selects the same attached bounds from a live carrier when queried. A useful comparison is a player at the horizontal edge on the first contact test after each attachment change. In the supplied type 0 placements, ID 1 has seven $80 and three $81 parameters. ID 2 has 41 $80 and 13 $82 parameters. Under the size mask both $81 and $82 select small. XSharp's chain calls X2BusterControl.Intersects using inclusive integer boundaries and attaches through TryAttachCollector.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Item at $1518 + $30 * i | +$00 | 1 | Active when nonzero for slots zero through fifteen. Bit 7 admits restricted calls. | `00:CFA9`, `00:CFCF`, `01:D613`, `00:DB5E` |
| Item direct page | +$01 | 1 | Lifecycle byte offset. Initialize at zero, run at two, retire at four. | `01:D15E`, `01:D42A`, `01:D16F`, `01:D43B`, `01:D285`, `01:D56D` |
| Item direct page | +$02 | 1 | Action offsets zero, two, four and six for rising, falling, supported and collecting. | `01:D1AC`, `01:D48A`, `01:D29A`, `01:D582` |
| Item direct page | +$03 | 1 | Local state, cleared on accepted contact for immediate collection. | `01:D29C`, `01:D584`, `01:D2A5`, `01:D58D` |
| Item direct page | +$05 | 2 | Integer X copied independently of the fraction by either carrier. | `01:99E1`, `01:A84E` |
| Item direct page | +$08 | 2 | Integer Y copied from the same pre-step hook position. | `01:99E6`, `01:A853` |
| Item direct page | +$0A | 1 | Item directory ID. Both recovery IDs also pass the hook eligibility predicate. | `00:D001`, `01:9C6A` |
| Item direct page | +$0B | 1 | Low seven bits select size and offered amount. Bit 7 separately bypasses the supported timer and changes removal. | `01:D3FD`, `01:D3FF`, `01:D275`, `01:D47E`, `01:D2B9`, `01:D61B` |
| Item direct page | +$20 | 2 | Offset of a centered contact descriptor in DBR, consumed before the normal post-phase refresh. | `01:D3F6`, `01:D406`, `01:D460`, `08:D866`, `08:D86D` |
| Item direct page | +$26 | 1 | Lifetime when supported, including a possible $F0 landing reload. Recovery can repurpose it as a delay. | `01:D21C`, `01:D27F`, `01:D4F8`, `01:D567`, `01:D617` |
| Item direct page | +$27 | 1 | Alternation counter before collection and offered units during collection. | `01:D27D`, `01:D565`, `01:D2C1`, `01:D623` |
| Item direct page | +$28 | 1 | Attachment marker. Any nonzero value selects the wide rectangle. The hook writes one and both exits can clear it. | `01:D175`, `01:D441`, `01:D3EF`, `01:9C55`, `01:9A46`, `01:A8B3` |
| Item direct page | +$2B | 1 | Contact byte. A retained bit 2 admits supported logic when the terrain call is skipped. | `01:D262`, `01:D54A`, `08:CD73` |
| Hook direct page | +$3D | 2 | Raw item address retained by the hook. Cleanup rechecks ID without verifying the generation of that slot. | `01:9C51`, `01:99DD`, `01:A84A`, `01:9A3D`, `01:A8AA` |
| Low WRAM | $1F35 | 1 | Scheduling gate. A live hook can defer weapon processing until after items. | `00:CEAB`, `00:CEF1`, `01:9855`, `01:A6DB`, `01:9A38`, `01:A8A5` |
| DBR descriptor | +$00 | 4 | First two signed center offsets are zero for all three records. Bytes two and three are unsigned half extents. Equality counts as overlap. | `08:D89B`, `08:D89E`, `08:D8A5`, `08:D8B0`, `08:D902`, `08:D949` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:D3F4` | `82 E2` | `06` | `06:E282` | `01:D3F3` | Immediate descriptor offset. Under DBR $06 the first four bytes are 00 00 10 06. |
| `01:D3FB` | `78 E2` | `06` | `06:E278` | `01:D3FA` | Immediate descriptor offset for masked subtype zero. Data under DBR $06 is 00 00 06 06. |
| `01:D404` | `6E E2` | `06` | `06:E26E` | `01:D403` | Immediate descriptor offset for a nonzero masked subtype. Data under DBR $06 is 00 00 04 04. |
| `00:F59C` | `D1 F5` | `00` | `00:F5D1` | `00:D005` | ID 1 word in the item table. |
| `00:F59E` | `D6 F5` | `00` | `00:F5D6` | `00:D005` | ID 2 word in the item table. |
| `00:F5D2` | `5E D1 01` | encoded | `01:D15E` | `00:F5D1` | Full 5E D1 01 operand of the weapon-energy wrapper. |
| `00:F5D7` | `2A D4 01` | encoded | `01:D42A` | `00:F5D6` | Full 2A D4 01 operand of the health wrapper. |
| `01:D164` | `ED D3` | `01` | `01:D3ED` | `01:D163` | Program-bank JSR immediately after the weapon-energy phase. |
| `01:D430` | `ED D3` | `01` | `01:D3ED` | `01:D42F` | Program-bank JSR immediately after the health phase. |
| `01:D455` | `78 E2` | `06` | `06:E278` | `01:D454` | Health initializer preloads the same large descriptor under DBR $06. |
| `01:D45E` | `6E E2` | `06` | `06:E26E` | `01:D45D` | Health initializer selects the same small descriptor under DBR $06. |
| `01:D167` | `6D D1` | `01` | `01:D16D` | `01:D160` | Weapon energy offset 0 selects initialize. |
| `01:D169` | `98 D1` | `01` | `01:D198` | `01:D160` | Weapon energy offset 2 selects active logic. |
| `01:D16B` | `81 D3` | `01` | `01:D381` | `01:D160` | Weapon energy offset 4 selects retire. |
| `01:D433` | `39 D4` | `01` | `01:D439` | `01:D42C` | Health offset 0 selects initialize. |
| `01:D435` | `76 D4` | `01` | `01:D476` | `01:D42C` | Health offset 2 selects active logic. |
| `01:D437` | `91 D6` | `01` | `01:D691` | `01:D42C` | Health offset 4 selects retire. |
| `01:D1B1` | `B9 D1` | `01` | `01:D1B9` | `01:D1AE` | Weapon energy offset 0 selects ascent. |
| `01:D1B3` | `0A D2` | `01` | `01:D20A` | `01:D1AE` | Weapon energy offset 2 selects descent. |
| `01:D1B5` | `5C D2` | `01` | `01:D25C` | `01:D1AE` | Weapon energy offset 4 selects supported. |
| `01:D1B7` | `A5 D2` | `01` | `01:D2A5` | `01:D1AE` | Weapon energy offset 6 selects collection. |
| `01:D48F` | `97 D4` | `01` | `01:D497` | `01:D48C` | Health offset 0 selects ascent. |
| `01:D491` | `E4 D4` | `01` | `01:D4E4` | `01:D48C` | Health offset 2 selects descent. |
| `01:D493` | `34 D5` | `01` | `01:D534` | `01:D48C` | Health offset 4 selects supported. |
| `01:D495` | `8D D5` | `01` | `01:D58D` | `01:D48C` | Health offset 6 selects collection. |
| `01:D41D` | `65 D8 08` | encoded | `08:D865` | `01:D41C` | Long call with the item in D and the player in X. |
| `01:D1F7` | `0B D4 01` | encoded | `01:D40B` | `01:D1F6` | Full long operand of the shared player test. |
| `01:D249` | `0B D4 01` | encoded | `01:D40B` | `01:D248` | Full long operand of the shared player test. |
| `01:D293` | `0B D4 01` | encoded | `01:D40B` | `01:D292` | Full long operand of the shared player test. |
| `01:D4D5` | `0B D4 01` | encoded | `01:D40B` | `01:D4D4` | Full long operand of the shared player test. |
| `01:D525` | `0B D4 01` | encoded | `01:D40B` | `01:D524` | Full long operand of the shared player test. |
| `01:D57B` | `0B D4 01` | encoded | `01:D40B` | `01:D57A` | Full long operand of the shared player test. |
| `01:D2AA` | `B0 D2` | `01` | `01:D2B0` | `01:D2A7` | Weapon-energy collection entry. |
| `01:D592` | `9A D5` | `01` | `01:D59A` | `01:D58F` | Health collection entry. |
| `01:9C4C` | `65 D8 08` | encoded | `08:D865` | `01:9C4B` | Hook checks the pickup as the second rectangle. |
| `01:9919` | `3A 9C` | `01` | `01:9C3A` | `01:9918` | Ordinary extension. |
| `01:9979` | `3A 9C` | `01` | `01:9C3A` | `01:9978` | Ordinary return. |
| `01:A7E6` | `3A 9C` | `01` | `01:9C3A` | `01:A7E5` | Charged return. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:D3ED

Select the attached rectangle independently of subtype.

```asm
; Source    M   X   Instruction       Interpretation
01:D3ED   8   8   REP #$10          ; Keep A at eight bits and select word indexes. Normal phases return X8. The out-of-range event cleanup can already have left X16.
01:D3EF   8  16   LDA $28           ; Test one byte at item +$28. This is the attachment flag, distinct from the hook's saved address.
01:D3F1   8  16   BEQ $01:D3FA      ; Only zero consults the subtype.
01:D3F3   8  16   LDX #$E282        ; Load the data-bank offset for half extents 16 and 6. The word sets N and clears Z.
01:D3F6   8  16   STX $20           ; Store both bytes at +$20 and +$21. A still contains the attachment byte.
01:D3F8   8  16   BRA $01:D408      ; Skip the ordinary path and restore byte indexes.
```

### 01:D3FA

Select the unattached rectangle.

```asm
; Source    M   X   Instruction       Interpretation
01:D3FA   8  16   LDX #$E278        ; Provisional large rectangle, half extents 6 and 6.
01:D3FD   8  16   LDA $0B           ; Read the subtype as a byte.
01:D3FF   8  16   AND #$7F          ; Ignore bit 7 for size only. The masked byte remains in A.
01:D401   8  16   BEQ $01:D406      ; If zero keep the provisional pointer with N clear and Z set.
01:D403   8  16   LDX #$E26E        ; Otherwise load the small rectangle, half extents 4 and 4. Word LDX leaves N set and Z clear.
01:D406   8  16   STX $20           ; Write a word without changing the flags.
```

### 01:D408

Common return to both wrappers.

```asm
; Source    M   X   Instruction       Interpretation
01:D408   8  16   SEP #$10          ; Force X8 and Y8. X retains $82, $78 or $6E and Y keeps its low byte. Neither store nor this width change recomputes N or Z.
01:D40A   8   8   RTS               ; Return M8/X8. Carry and overflow are unchanged. Both callers immediately execute RTL.
```

### 00:8038

Usual data bank from reset.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06          ; The boot path uses byte A here.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06 independently of the current program bank.
```

### 00:CED7

Choose the item pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CED7   8   8   LDX $1F28
00:CEDA   8   8   BEQ $00:CEE1      ; Zero selects normal admission.
00:CEDC   8   8   JSR $CFC3         ; A set restriction uses the alternate pass.
00:CEDF   8   8   BRA $00:CEE4
```

### 00:CEE1

Normal item admission.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE1   8   8   JSR $CFA1         ; Start the sixteen-record scan.
```

### 00:CFA1

Unrestricted item pool.

```asm
; Source    M   X   Instruction       Interpretation
00:CFA1   8   8   REP #$20
00:CFA3  16   8   LDA #$1518        ; First base $1518.
00:CFA6  16   8   TCD               ; D selects the item for both wrappers.
00:CFA7  16   8   SEP #$30          ; Select byte registers for this slot.
00:CFA9   8   8   LDA $00
00:CFAB   8   8   BEQ $00:CFB0      ; Skip inactive entries.
00:CFAD   8   8   JSR $CFF1         ; Admit through the position snapshot path.
00:CFB0   8   8   LDA $1F28         ; Recheck restriction between records.
00:CFB3   8   8   BNE $00:CFDE
00:CFB5   8   8   REP #$21
00:CFB7  16   8   TDC
00:CFB8  16   8   ADC #$0030        ; Records occupy $30 bytes.
00:CFBB  16   8   CMP #$1818        ; Exclusive end $1818, last base $17E8.
00:CFBE  16   8   BCC $00:CFA6
00:CFC0  16   8   SEP #$30
00:CFC2   8   8   RTS
```

### 00:CFC3

Restricted item pool.

```asm
; Source    M   X   Instruction       Interpretation
00:CFC3   8   8   REP #$20
00:CFC5  16   8   LDA #$1518
00:CFC8  16   8   TCD
00:CFC9  16   8   SEP #$30          ; Select byte registers even after a previous wide operation.
00:CFCB   8   8   LDA $00
00:CFCD   8   8   BEQ $00:CFDE      ; Skip zero.
00:CFCF   8   8   BPL $00:CFD6      ; A positive slot bypasses the controller, including its descriptor update.
00:CFD1   8   8   JSR $CFFB         ; Only bit 7 set calls the dispatcher. Skip the previous-position stores.
00:CFD4   8   8   BRA $00:CFDE
```

### 00:CFD6

Restricted presentation and loop control.

```asm
; Source    M   X   Instruction       Interpretation
00:CFD6   8   8   LDA $0E
00:CFD8   8   8   BPL $00:CFDE      ; Positive entries only reach the side call if +$0E has its high bit set.
00:CFDA   8   8   JSL $00D834
00:CFDE   8   8   LDA $1F28
00:CFE1   8   8   BEQ $00:CFB0      ; A cleared restriction rejoins the normal stride gate.
00:CFE3   8   8   REP #$21
00:CFE5  16   8   TDC
00:CFE6  16   8   ADC #$0030        ; Same stride for the restricted scan.
00:CFE9  16   8   CMP #$1818
00:CFEC  16   8   BCC $00:CFC8      ; Repeat while below $1818.
00:CFEE  16   8   SEP #$30
00:CFF0   8   8   RTS
```

### 00:CFF1

Resolve the item directory word in program bank zero.

```asm
; Source    M   X   Instruction       Interpretation
00:CFF1   8   8   REP #$20
00:CFF3  16   8   LDA $05
00:CFF5  16   8   STA $22           ; Save old X and Y before an ordinary update.
00:CFF7  16   8   LDA $08
00:CFF9  16   8   STA $24
00:CFFB  16   8   SEP #$20          ; The alternate route enters directly with byte registers. This SEP makes A narrow on either path.
00:CFFD   8   8   LDA #$80
00:CFFF   8   8   TRB $0E           ; Clear the previous display high bit.
00:D001   8   8   LDA $0A           ; Read item ID independently of phase or subtype.
00:D003   8   8   ASL A
00:D004   8   8   TAX
00:D005   8   8   JMP ($F59A,X)     ; Transfer through $F59A plus twice the ID.
```

### 00:F5D1

Item ID 1 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F5D1   8   8   JSL $01D15E       ; The third operand byte explicitly selects bank $01.
00:F5D5   8   8   RTS               ; Return through the item scheduler's near call.
```

### 00:F5D6

Item ID 2 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F5D6   8   8   JSL $01D42A       ; The long call again changes program bank to $01 and keeps the same item D.
00:F5DA   8   8   RTS               ; Return to the item scan with byte widths.
```

### 01:D15E

Weapon-energy wrapper.

```asm
; Source    M   X   Instruction       Interpretation
01:D15E   8   8   LDX $01
01:D160   8   8   JSR ($D167,X)     ; Call a phase through an unscaled byte offset in bank $01.
01:D163   8   8   JSR $D3ED         ; Bytes 20 ED D3 select the refresh after every near phase return. The listed X8 is the usual path. $D1A6 can arrive with X16, which does not affect JSR.
01:D166   8   8   RTL               ; Return the resulting slot unchanged by any further work.
```

### 01:D42A

Health wrapper.

```asm
; Source    M   X   Instruction       Interpretation
01:D42A   8   8   LDX $01
01:D42C   8   8   JSR ($D433,X)     ; A distinct phase table returns to the second verified site.
01:D42F   8   8   JSR $D3ED         ; Bytes 20 ED D3 in bank $01 select the identical refresh. The $D484 route can enter this JSR with X16.
01:D432   8   8   RTL               ; Return in byte mode from the long call.
```

### 01:D16D

Initialize weapon energy.

```asm
; Source    M   X   Instruction       Interpretation
01:D16D   8   8   LDA #$02
01:D16F   8   8   STA $01           ; Advance to phase two.
01:D171   8   8   STZ $12
01:D173   8   8   STZ $18
01:D175   8   8   STZ $28           ; Discard any stale attachment byte before the wrapper's first selection.
01:D177   8   8   LDA #$FF
01:D179   8   8   STA $26           ; Start the lifetime field at $FF.
01:D17B   8   8   LDA $09E9
01:D17E   8   8   AND #$30
01:D180   8   8   ORA #$04
01:D182   8   8   STA $11
01:D184   8   8   STA $2F
01:D186   8   8   JSL $00D859       ; This path has no inline +$20 store before the presentation service.
01:D18A   8   8   LDA #$07
01:D18C   8   8   STA $16
01:D18E   8   8   LDA $0B
01:D190   8   8   AND #$7F          ; Mask the same low seven bits for a separate selector.
01:D192   8   8   INC A
01:D193   8   8   JSL $08C690
01:D197   8   8   RTS               ; Return to the wrapper, which now installs the descriptor.
```

### 01:D439

Initialize health.

```asm
; Source    M   X   Instruction       Interpretation
01:D439   8   8   LDA #$02
01:D43B   8   8   STA $01           ; Advance to phase two.
01:D43D   8   8   STZ $12
01:D43F   8   8   STZ $18
01:D441   8   8   STZ $28           ; Zero the attachment field.
01:D443   8   8   LDA #$FF
01:D445   8   8   STA $26           ; Start the lifetime field at $FF.
01:D447   8   8   LDA $09E9
01:D44A   8   8   AND #$30
01:D44C   8   8   ORA #$04
01:D44E   8   8   STA $11
01:D450   8   8   STA $2F
```

### 01:D452

Health setup contains an earlier inline selection.

```asm
; Source    M   X   Instruction       Interpretation
01:D452   8   8   REP #$10          ; Open X16 for descriptor pointers.
01:D454   8  16   LDX #$E278        ; Assume a large pickup.
01:D457   8  16   LDA $0B
01:D459   8  16   AND #$7F          ; Use the low seven bits only.
01:D45B   8  16   BEQ $01:D460      ; Zero keeps the provisional word.
01:D45D   8  16   LDX #$E26E        ; Otherwise select a small pickup.
01:D460   8  16   STX $20           ; Write the descriptor before the common wrapper has run.
01:D462   8  16   SEP #$10          ; Restore byte indexes.
```

### 01:D464

Finish health initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:D464   8   8   JSL $00D859       ; The ordinary descriptor is already in place here.
01:D468   8   8   LDA #$12
01:D46A   8   8   STA $16
01:D46C   8   8   LDA $0B
01:D46E   8   8   AND #$7F
01:D470   8   8   INC A
01:D471   8   8   JSL $08C690
01:D475   8   8   RTS               ; Return to $D42F for another selection using the current fields.
```

### 01:D198

Weapon-energy range check.

```asm
; Source    M   X   Instruction       Interpretation
01:D198   8   8   JSL $00D813
01:D19C   8   8   BCC $01:D1AC      ; Carry clear admits action dispatch.
01:D19E   8   8   LDA $0B
01:D1A0   8   8   BPL $01:D1A7      ; Out of range with a positive subtype selects phase four. A set bit 7 falls through.
01:D1A2   8   8   JSL $00DB4B       ; Release the event and slot. The helper leaves M8/X16.
```

### 01:D1A6

Return after event cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:D1A6   8  16   RTS               ; The wrapper still calls $D3ED, now with wide indexes.
```

### 01:D1A7

Defer free-drop retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:D1A7   8   8   LDA #$04
01:D1A9   8   8   STA $01           ; Schedule phase four before returning for the refresh.
01:D1AB   8   8   RTS
```

### 01:D1AC

Weapon-energy action table.

```asm
; Source    M   X   Instruction       Interpretation
01:D1AC   8   8   LDX $02
01:D1AE   8   8   JMP ($D1B1,X)     ; Use +$02 directly as a byte offset.
```

### 01:D476

Health range check.

```asm
; Source    M   X   Instruction       Interpretation
01:D476   8   8   JSL $00D813
01:D47A   8   8   BCC $01:D48A      ; Carry clear enters action dispatch.
01:D47C   8   8   LDA $0B
01:D47E   8   8   BPL $01:D485      ; A clear bit 7 selects deferred retirement on failure.
01:D480   8   8   JSL $00DB4B       ; Set bit 7 uses event cleanup with X16 on return.
```

### 01:D484

Health event released.

```asm
; Source    M   X   Instruction       Interpretation
01:D484   8  16   RTS               ; RTS leaves X wide for the next JSR.
```

### 01:D485

Defer health retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:D485   8   8   LDA #$04
01:D487   8   8   STA $01           ; The next phase four clears locally.
01:D489   8   8   RTS
```

### 01:D48A

Health action table.

```asm
; Source    M   X   Instruction       Interpretation
01:D48A   8   8   LDX $02
01:D48C   8   8   JMP ($D48F,X)     ; Use the same action offsets with a separate table.
```

### 01:D381

Weapon energy phase four.

```asm
; Source    M   X   Instruction       Interpretation
01:D381   8   8   JSL $00DB5C       ; Clear local status. The common refresh follows even for an inactive slot.
01:D385   8   8   RTS
```

### 01:D691

Health phase four.

```asm
; Source    M   X   Instruction       Interpretation
01:D691   8   8   JSL $00DB5C       ; The same local release also returns to the descriptor refresh.
01:D695   8   8   RTS
```

### 00:DB4B

Event-linked release path.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Set word indexes for the link.
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; A zero address skips the event store but keeps indexes wide.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Clear one byte through the temporary bank $7E.
00:DB5B   8  16   PLB               ; Restore the original bank.
```

### 00:DB5C

Local slot reset.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Shown for direct phase-four entry with X8. Fallthrough or branch from $DB4B keeps X16.
00:DB5E  16   8   STZ $00           ; Clear activity and phase.
00:DB60  16   8   STZ $02           ; Clear action and substate.
00:DB62  16   8   STZ $0E           ; Clear presentation and its neighbor. +$20 and +$28 are outside these writes.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL               ; A returns to byte width. Index width follows the entry route.
```

### 00:D813

Camera test for both item classes.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; Unsigned X test after a $40 bias. The range begins 64 pixels before camera X and ends before camera X plus 320.
00:D822  16   8   BCS $00:D831      ; Reject horizontally before reading Y.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Require biased Y below $160.
00:D831  16   8   SEP #$20
00:D833   8   8   RTL               ; Return carry set for rejection and clear for admission.
```

### 01:D386

Shared terrain probe conditional on attachment.

```asm
; Source    M   X   Instruction       Interpretation
01:D386   8   8   LDA $28
01:D388   8   8   BNE $01:D396      ; A nonzero +$28 skips this call immediately, before the wrapper refresh.
01:D38A   8   8   LDA $30
01:D38C   8   8   PHA
01:D38D   8   8   STZ $30           ; Temporarily clear the latched byte for the terrain probe.
01:D38F   8   8   JSL $08CD5E       ; Use the existing descriptor through the terrain helper.
01:D393   8   8   PLA
01:D394   8   8   STA $30           ; Restore the preserved byte.
01:D396   8   8   RTL
```

### 08:CD5E

Terrain helper reads the current descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30
08:CD62  16  16   LDA $20           ; Read the preexisting +$20 word in the pickup page.
08:CD64  16  16   BEQ $08:CD7B      ; Zero skips the probes.
08:CD66  16  16   TDC
08:CD67  16  16   TAX
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD
08:CD6C  16  16   STZ $14
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00
08:CD73  16  16   STA $2B,X         ; Clear just the low byte at +$2B in preparation for contact updates.
08:CD75  16  16   JSR $CE4C
08:CD78  16  16   JSR $CD8D
08:CD7B  16  16   PLD
08:CD7C  16  16   PLP               ; Restore the caller's flags and widths.
```

### 08:CD7D

Terrain return for this caller.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7D   8   8   RTL               ; The pickup path resumes with byte A and indexes.
```

### 01:D40B

Player-contact predicate before refresh.

```asm
; Source    M   X   Instruction       Interpretation
01:D40B   8   8   LDA $09FF
01:D40E   8   8   AND #$7F
01:D410   8   8   BEQ $01:D427      ; No player health in the low seven bits forces a miss.
01:D412   8   8   LDA $1F1D
01:D415   8   8   BNE $01:D427      ; Nonzero $1F1D also forces a miss.
01:D417   8   8   REP #$10
01:D419   8  16   LDX #$09D8        ; X is the player's $09D8 base and D remains the item.
01:D41C   8  16   JSL $08D865       ; Compare the two stored descriptors, returning M8/X16 and a carry result.
01:D420   8  16   SEP #$10
01:D422   8   8   BCC $01:D427      ; Restoring X8 preserves carry. Clear takes the miss exit.
01:D424   8   8   LDA #$01          ; Convert hit to A=1 and Z clear for the action handlers.
01:D426   8   8   RTL
```

### 01:D427

Player-contact miss.

```asm
; Source    M   X   Instruction       Interpretation
01:D427   8   8   LDA #$00          ; A=0 sets Z for every miss. The early gates do not define a fresh overlap carry.
01:D429   8   8   RTL
```

### 08:D865

Check receiver descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; D identifies the pickup during player collection and the hook during attachment.
08:D868   8  16   BNE $08:D86D      ; A missing word returns carry clear.
08:D86A   8  16   PLY
08:D86B   8  16   CLC
08:D86C   8  16   RTL
```

### 08:D86D

Check candidate descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; In a chain search this is the pickup +$20 word.
08:D870   8  16   BNE $08:D875      ; Require a nonzero word from both participants.
08:D872   8  16   PLY
08:D873   8  16   CLC
08:D874   8  16   RTL
```

### 08:D875

Use integer coordinates for both records.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X       ; Candidate integer X, then Y. Fractional bytes are excluded.
08:D87B  16  16   STA $0004
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05           ; Receiver integer X, then Y.
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X       ; Copy separate orientation bytes.
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
```

### 08:D89B

Offsets refer to descriptors in the current data bank.

```asm
; Source    M   X   Instruction       Interpretation
08:D89B   8  16   LDY $0020,X       ; Y is the candidate descriptor.
08:D89E   8  16   LDX $20           ; X becomes the receiver descriptor.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; D becomes zero for scratch, leaving DBR unchanged.
08:D8A5   8  16   LDA $0002,X
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Add unsigned horizontal half extents at offset two using byte A.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Add vertical half extents at offset three.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21
```

### 08:D8FD

Horizontal edge test.

```asm
; Source    M   X   Instruction       Interpretation
08:D8FD  16  16   STA $04           ; Store absolute horizontal separation after center adjustment.
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Subtract it from the extent sum with carry set. Equality keeps carry set.
08:D904  16  16   INC A             ; Increment the depth without changing carry.
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; A clear carry rejects before the vertical check.
```

### 08:D944

Vertical edge test and common return.

```asm
; Source    M   X   Instruction       Interpretation
08:D944  16  16   STA $06
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Vertical equality is also a hit if the horizontal test passed.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; Narrow A on both outcomes.
08:D95A   8  16   PLD
08:D95B   8  16   PLX               ; Restore the candidate address and caller Y, retaining carry.
08:D95C   8  16   PLY
08:D95D   8  16   RTL               ; Return M8/X16.
```

### 01:D20A

Weapon-energy landing gate.

```asm
; Source    M   X   Instruction       Interpretation
01:D20A   8   8   LDA $2B
01:D20C   8   8   BIT #$04
01:D20E   8   8   BEQ $01:D220      ; Skip support setup if bit 2 is absent.
01:D210   8   8   STZ $2F
01:D212   8   8   LDA #$04
01:D214   8   8   STA $02           ; Select supported action four.
01:D216   8   8   LDA $26
01:D218   8   8   BPL $01:D21E      ; A nonnegative lifetime survives landing. A negative value is replaced by $F0.
01:D21A   8   8   LDA #$F0
01:D21C   8   8   STA $26
01:D21E   8   8   STZ $27           ; Clear the alternating counter.
```

### 01:D4E4

Health landing gate.

```asm
; Source    M   X   Instruction       Interpretation
01:D4E4   8   8   LDA $2B
01:D4E6   8   8   BIT #$04
01:D4E8   8   8   BEQ $01:D4FC      ; Require the same support bit.
01:D4EA   8   8   STZ $2F
01:D4EC   8   8   LDA #$04
01:D4EE   8   8   STA $02
01:D4F0   8   8   STZ $03           ; Reset the health substate on landing.
01:D4F2   8   8   LDA $26
01:D4F4   8   8   BPL $01:D4FA      ; A negative lifetime likewise becomes $F0.
01:D4F6   8   8   LDA #$F0
01:D4F8   8   8   STA $26
01:D4FA   8   8   STZ $27
```

### 01:D25C

Weapon-energy supported update.

```asm
; Source    M   X   Instruction       Interpretation
01:D25C   8   8   JSL $01D386       ; A live attachment skips the internal probe.
01:D260   8   8   LDA $2B
01:D262   8   8   BIT #$04
01:D264   8   8   BNE $01:D26F      ; Bit 2 of the retained contact flags is still required for the countdown path.
01:D266   8   8   LDA #$02
01:D268   8   8   STA $02           ; No support returns to action two before any player test.
01:D26A   8   8   STZ $1C
01:D26C   8   8   STZ $1D
01:D26E   8   8   RTS
```

### 01:D26F

Weapon-energy lifetime gate.

```asm
; Source    M   X   Instruction       Interpretation
01:D26F   8   8   LDA $28
01:D271   8   8   BNE $01:D28E      ; A marked attachment jumps past both counters.
01:D273   8   8   LDA $0B
01:D275   8   8   BMI $01:D28E      ; Subtype bit 7 independently bypasses expiration.
01:D277   8   8   LDA $26
01:D279   8   8   CMP #$3C
01:D27B   8   8   BCS $01:D27F      ; Only an old count below 60 decrements +$27.
01:D27D   8   8   DEC $27
01:D27F   8   8   DEC $26           ; Decrement lifetime after the blink test.
01:D281   8   8   BNE $01:D288      ; Zero schedules phase four and exits before player contact.
01:D283   8   8   LDA #$04
01:D285   8   8   STA $01
01:D287   8   8   RTS
```

### 01:D288

Weapon-energy supported contact.

```asm
; Source    M   X   Instruction       Interpretation
01:D288   8   8   LDA $27
01:D28A   8   8   BIT #$01
01:D28C   8   8   BNE $01:D292      ; An odd counter suppresses presentation only.
01:D28E   8   8   JSL $00D859
01:D292   8   8   JSL $01D40B       ; Check collection even with an attachment.
01:D296   8   8   BEQ $01:D2A0      ; Miss takes the animation path.
01:D298   8   8   LDA #$06
01:D29A   8   8   STA $02
01:D29C   8   8   STZ $03
01:D29E   8   8   BRA $01:D2A5      ; Success enters collection on this same visit.
```

### 01:D534

Health supported update.

```asm
; Source    M   X   Instruction       Interpretation
01:D534   8   8   LDX $03
01:D536   8   8   BNE $01:D544      ; Skip first-visit setup if already entered.
01:D538   8   8   INC $03
01:D53A   8   8   LDA $0B
01:D53C   8   8   AND #$7F
01:D53E   8   8   INC A
01:D53F   8   8   INC A
01:D540   8   8   JSL $08C690
01:D544   8   8   JSL $01D386       ; Use the same attachment-aware terrain probe.
01:D548   8   8   LDA $2B
01:D54A   8   8   BIT #$04
01:D54C   8   8   BNE $01:D557      ; No support takes the falling path instead.
01:D54E   8   8   LDA #$02
01:D550   8   8   STA $02
01:D552   8   8   STZ $1C
01:D554   8   8   STZ $1D
01:D556   8   8   RTS
```

### 01:D557

Health lifetime gate.

```asm
; Source    M   X   Instruction       Interpretation
01:D557   8   8   LDA $28
01:D559   8   8   BNE $01:D576      ; An attachment bypasses the counters.
01:D55B   8   8   LDA $0B
01:D55D   8   8   BMI $01:D576      ; A placed subtype with bit 7 set does too.
01:D55F   8   8   LDA $26
01:D561   8   8   CMP #$3C
01:D563   8   8   BCS $01:D567      ; Compare against 60 before decrement.
01:D565   8   8   DEC $27
01:D567   8   8   DEC $26
01:D569   8   8   BNE $01:D570      ; Zero after decrement schedules retirement without a contact test.
01:D56B   8   8   LDA #$04
01:D56D   8   8   STA $01
01:D56F   8   8   RTS
```

### 01:D570

Health supported contact.

```asm
; Source    M   X   Instruction       Interpretation
01:D570   8   8   LDA $27
01:D572   8   8   BIT #$01
01:D574   8   8   BNE $01:D57A      ; Blink does not disable the contact call.
01:D576   8   8   JSL $00D859
01:D57A   8   8   JSL $01D40B       ; Use the current +$20, independent of the just-checked +$28.
01:D57E   8   8   BEQ $01:D588      ; A miss bypasses the award.
01:D580   8   8   LDA #$06
01:D582   8   8   STA $02
01:D584   8   8   STZ $03
01:D586   8   8   BRA $01:D58D      ; Enter collection immediately on a hit.
```

### 01:D1F2

Weapon-energy ascent contact path.

```asm
; Source    M   X   Instruction       Interpretation
01:D1F2   8   8   JSL $01D386       ; Probe terrain only when free.
01:D1F6   8   8   JSL $01D40B       ; Check player contact using the current rectangle.
01:D1FA   8   8   BEQ $01:D205      ; A miss skips collection. A hit selects action six, clears its substate and jumps to $D2A5.
01:D1FC   8   8   LDA #$06
01:D1FE   8   8   STA $02
01:D200   8   8   STZ $03
01:D202   8   8   JMP $D2A5
```

### 01:D244

Weapon-energy descent contact path.

```asm
; Source    M   X   Instruction       Interpretation
01:D244   8   8   JSL $01D386       ; Probe terrain only when free.
01:D248   8   8   JSL $01D40B       ; Check player contact using the current rectangle.
01:D24C   8   8   BEQ $01:D257      ; A miss skips collection. A hit selects action six, clears its substate and jumps to $D2A5.
01:D24E   8   8   LDA #$06
01:D250   8   8   STA $02
01:D252   8   8   STZ $03
01:D254   8   8   JMP $D2A5
```

### 01:D4D0

Health ascent contact path.

```asm
; Source    M   X   Instruction       Interpretation
01:D4D0   8   8   JSL $01D386       ; Probe terrain only when free.
01:D4D4   8   8   JSL $01D40B       ; Check player contact using the current rectangle.
01:D4D8   8   8   BEQ $01:D4E3      ; A miss skips collection. A hit selects action six, clears its substate and jumps to $D58D.
01:D4DA   8   8   LDA #$06
01:D4DC   8   8   STA $02
01:D4DE   8   8   STZ $03
01:D4E0   8   8   JMP $D58D
```

### 01:D520

Health descent contact path.

```asm
; Source    M   X   Instruction       Interpretation
01:D520   8   8   JSL $01D386       ; Probe terrain only when free.
01:D524   8   8   JSL $01D40B       ; Check player contact using the current rectangle.
01:D528   8   8   BEQ $01:D533      ; A miss skips collection. A hit selects action six, clears its substate and jumps to $D58D.
01:D52A   8   8   LDA #$06
01:D52C   8   8   STA $02
01:D52E   8   8   STZ $03
01:D530   8   8   JMP $D58D
```

### 01:D2A5

Weapon-energy collection substate.

```asm
; Source    M   X   Instruction       Interpretation
01:D2A5   8   8   LDX $03
01:D2A7   8   8   JMP ($D2AA,X)     ; Use zero to compute the initial offer.
```

### 01:D2B0

Weapon-energy size and budget.

```asm
; Source    M   X   Instruction       Interpretation
01:D2B0   8   8   LDA $09FF
01:D2B3   8   8   AND #$7F
01:D2B5   8   8   BEQ $01:D2D1      ; Recheck nonzero health before offering energy.
01:D2B7   8   8   LDX #$08
01:D2B9   8   8   LDA $0B
01:D2BB   8   8   AND #$7F
01:D2BD   8   8   BEQ $01:D2C1      ; Masked subtype zero keeps eight. Other values use two.
01:D2BF   8   8   LDX #$02
01:D2C1   8   8   STX $27           ; The byte budget shares storage with the earlier alternating counter.
```

### 01:D58D

Health collection substate.

```asm
; Source    M   X   Instruction       Interpretation
01:D58D   8   8   LDX $03
01:D58F   8   8   JMP ($D592,X)     ; Substate zero starts with the capacity check.
```

### 01:D59A

Separate full-health path.

```asm
; Source    M   X   Instruction       Interpretation
01:D59A   8   8   LDA $09FF
01:D59D   8   8   AND #$7F
01:D59F   8   8   CMP $1FD1
01:D5A2   8   8   BNE $01:D5EE      ; If below capacity under ordinary conditions, enter health recovery. Equality continues to reserve storage.
01:D5A4   8   8   LDA $0B
01:D5A6   8   8   AND #$7F
01:D5A8   8   8   STA $0000         ; Reserve routing uses the same masked subtype.
```

### 01:D611

Health size and budget on the recovery path.

```asm
; Source    M   X   Instruction       Interpretation
01:D611   8   8   LDA #$80
01:D613   8   8   TSB $00           ; Set bit 7 so the item can continue in the restricted scan.
01:D615   8   8   LDA #$04
01:D617   8   8   STA $26           ; Repurpose +$26 as a four-count recovery delay.
01:D619   8   8   LDX #$08
01:D61B   8   8   LDA $0B
01:D61D   8   8   AND #$7F
01:D61F   8   8   BEQ $01:D623      ; Masked subtype zero keeps eight. Other values use two.
01:D621   8   8   LDX #$02
01:D623   8   8   STX $27           ; Save the offered health amount independent of attachment size.
01:D625   8   8   JSL $08DC64
01:D629   8   8   RTS
```

### 00:CEAB

Early weapon window.

```asm
; Source    M   X   Instruction       Interpretation
00:CEAB   8   8   LDA $1F35
00:CEAE   8   8   BNE $00:CECA      ; Nonzero $1F35 bypasses early weapon scheduling.
00:CEB0   8   8   LDA $1F25
00:CEB3   8   8   BEQ $00:CEBA      ; Otherwise select ordinary or restricted weapons.
00:CEB5   8   8   JSR $D0C2
00:CEB8   8   8   BRA $00:CEBD
```

### 00:CEBA

Ordinary early weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEBA   8   8   JSR $D0A0         ; The item pass follows this window.
```

### 00:CEF1

Weapon window after the item pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEF1   8   8   LDA $1F35
00:CEF4   8   8   BEQ $00:CF10      ; Zero skips this window. The hook writes $FF at setup and clears it during release.
00:CEF6   8   8   LDA $1F25
00:CEF9   8   8   BEQ $00:CF00      ; Choose restricted or ordinary admission.
00:CEFB   8   8   JSR $D0C2
00:CEFE   8   8   BRA $00:CF03
```

### 00:CF00

Ordinary late weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF00   8   8   JSR $D0A0         ; With the chain gate held the item can already have refreshed before the hook sets or clears its attachment.
```

### 01:9851

Ordinary chain raises the scheduling gate.

```asm
; Source    M   X   Instruction       Interpretation
01:9851   8   8   LDA #$FF
01:9853   8   8   STA $10
01:9855   8   8   STA $1F35         ; Store $FF at $1F35.
```

### 01:A6D7

Charged chain raises the same gate.

```asm
; Source    M   X   Instruction       Interpretation
01:A6D7   8   8   LDA #$FF
01:A6D9   8   8   STA $10
01:A6DB   8   8   STA $1F35         ; Choose the later weapon window.
```

### 01:9918

Ordinary extension searches before reversing.

```asm
; Source    M   X   Instruction       Interpretation
01:9918   8   8   JSR $9C3A
01:991B   8   8   BEQ $01:992E      ; Z set means no item.
01:991D   8   8   LDA #$08
01:991F   8   8   STA $02           ; On a hit select action eight.
01:9921   8   8   REP #$20
01:9923  16   8   LDA $1A
01:9925  16   8   EOR #$FFFF
01:9928  16   8   INC A
01:9929  16   8   STA $1A           ; Negate the horizontal velocity for return.
01:992B  16   8   SEP #$20
01:992D   8   8   RTS
```

### 01:9978

Ordinary return can also grab.

```asm
; Source    M   X   Instruction       Interpretation
01:9978   8   8   JSR $9C3A
01:997B   8   8   BEQ $01:9982      ; Without a match continue the previous return logic.
01:997D   8   8   LDA #$08
01:997F   8   8   STA $02           ; Switch to action eight on success.
01:9981   8   8   RTS
```

### 01:A7E5

Charged return search.

```asm
; Source    M   X   Instruction       Interpretation
01:A7E5   8   8   JSR $9C3A
01:A7E8   8   8   BEQ $01:A7EF      ; No hit rejoins the regular path.
01:A7EA   8   8   LDA #$08
01:A7EC   8   8   STA $02           ; A hit also selects action eight.
01:A7EE   8   8   RTS
```

### 01:9C3A

Hook scans items in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
01:9C3A   8   8   REP #$10
01:9C3C   8  16   LDX #$1518        ; X is a candidate base and D identifies the hook.
01:9C3F   8  16   SEP #$20
01:9C41   8  16   LDA $0000,X
01:9C44   8  16   BEQ $01:9C5B      ; Skip inactive slots.
01:9C46   8  16   JSR $9C6A
01:9C49   8  16   BNE $01:9C5B      ; Skip ineligible IDs.
01:9C4B   8  16   JSL $08D865       ; Use the current pickup rectangle as candidate.
01:9C4F   8  16   BCC $01:9C5B      ; Carry clear rejects this slot.
01:9C51   8  16   STX $3D           ; Retain the first match as a word in hook +$3D.
01:9C53   8  16   LDA #$01
01:9C55   8  16   STA $0028,X       ; Write one to pickup +$28 without changing +$20.
01:9C58   8  16   SEP #$30          ; Restore M8/X8. Z is still clear from LDA #1.
01:9C5A   8   8   RTS
```

### 01:9C5B

No match yet.

```asm
; Source    M   X   Instruction       Interpretation
01:9C5B   8  16   REP #$21
01:9C5D  16  16   TXA
01:9C5E  16  16   ADC #$0030        ; Add $30 per item.
01:9C61  16  16   TAX
01:9C62  16  16   CMP #$1818
01:9C65  16  16   BCC $01:9C3F      ; Next iteration narrows A at $9C3F.
01:9C67  16  16   SEP #$32          ; Exhaustion forces Z set and both byte widths.
01:9C69   8   8   RTS
```

### 01:9C6A

Eligibility predicate.

```asm
; Source    M   X   Instruction       Interpretation
01:9C6A   8  16   LDA $000A,X
01:9C6D   8  16   CMP #$01          ; IDs one, two and four are eligible. This note traces the two recovery wrappers only.
01:9C6F   8  16   BEQ $01:9C79
01:9C71   8  16   CMP #$02
01:9C73   8  16   BEQ $01:9C79
01:9C75   8  16   CMP #$04
01:9C77   8  16   BEQ $01:9C79      ; Even with zero displacement the last comparison's Z survives to RTS.
01:9C79   8  16   RTS
```

### 01:99DB

Carry the linked item.

```asm
; Source    M   X   Instruction       Interpretation
01:99DB   8   8   REP #$30
01:99DD  16  16   LDX $3D           ; Use the saved slot word.
01:99DF  16  16   LDA $05
01:99E1  16  16   STA $0005,X       ; Copy integer X and Y before motion. Fractions and descriptor stay untouched.
01:99E4  16  16   LDA $08
01:99E6  16  16   STA $0008,X
01:99E9  16  16   SEP #$30
01:99EB   8   8   JSL $00D9E3       ; Advance the hook after the copies.
01:99EF   8   8   JSR $9B6C
01:99F2   8   8   BEQ $01:99F8
01:99F4   8   8   LDA #$0A
01:99F6   8   8   STA $01
01:99F8   8   8   RTS
```

### 01:A848

Carry the linked item.

```asm
; Source    M   X   Instruction       Interpretation
01:A848   8   8   REP #$30
01:A84A  16  16   LDX $3D           ; Use the saved slot word.
01:A84C  16  16   LDA $05
01:A84E  16  16   STA $0005,X       ; Copy integer X and Y before motion. Fractions and descriptor stay untouched.
01:A851  16  16   LDA $08
01:A853  16  16   STA $0008,X
01:A856  16  16   SEP #$30
01:A858   8   8   JSL $00D9E3       ; Advance the hook after the copies.
01:A85C   8   8   JSR $9B6C
01:A85F   8   8   BEQ $01:A865
01:A861   8   8   LDA #$0A
01:A863   8   8   STA $01
01:A865   8   8   RTS
```

### 01:9A38

Ordinary hook release.

```asm
; Source    M   X   Instruction       Interpretation
01:9A38   8   8   STZ $1F35         ; Clear late scheduling.
01:9A3B   8   8   REP #$10
01:9A3D   8  16   LDX $3D
01:9A3F   8  16   BEQ $01:9A49      ; A null pointer skips the linked write.
01:9A41   8  16   JSR $9C6A
01:9A44   8  16   BNE $01:9A49      ; Recheck current ID before clearing the marker.
01:9A46   8  16   STZ $0028,X       ; Clear +$28 without touching +$20.
01:9A49   8  16   JML $00DB67       ; Release the hook with wide indexes.
```

### 01:A8A5

Charged hook release.

```asm
; Source    M   X   Instruction       Interpretation
01:A8A5   8   8   STZ $1F35         ; Clear the scheduling gate.
01:A8A8   8   8   REP #$10
01:A8AA   8  16   LDX $3D
01:A8AC   8  16   BEQ $01:A8B6      ; Skip a zero link.
01:A8AE   8  16   JSR $9C6A
01:A8B1   8  16   BNE $01:A8B6      ; Skip ineligible IDs.
01:A8B3   8  16   STZ $0028,X       ; Clear only the attachment byte.
01:A8B6   8  16   JML $00DB67       ; Transfer to hook cleanup with wide indexes.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-barrier-attacker.md`
- `docs/parity/native-code/x2/x2-actor-garakuta-robot.md`
- `docs/parity/native-code/x2/x2-sub-tanks.md`
- `docs/parity/native-code/x2/x2-strike-chain.md`
- `docs/parity/native-code/x2/x2-service-019bcf.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs`
- `XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `tests/XSharp.LevelSmoke/StrikeChainSmoke.cs`

## Open questions

- The refresh order follows the code. Actual delay depends on the active phase, scheduler restrictions, other writers and the order of managed updates. No live comparison establishes a missed or additional pickup.
- The ROM pointers are 16-bit offsets consumed through DBR. The byte interpretation assumes the usual data bank $06 established after boot. Neither caller writes a bank byte into the record.
- Item.GetHitbox uses live carrier status to override its normal branch. Its centered recovery radii are conditional on UseX1RecoveryMotion or X3PlacedHealth. The X2 unattached fallback and exact timing need a separate comparison. StrikeChainSmoke checks an attached width of 32, height of 12 and eventual collection. Its source does not assert the exact handoff visit and it was not run here.
