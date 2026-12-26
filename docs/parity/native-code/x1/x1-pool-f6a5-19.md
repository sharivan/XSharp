# X1 — Ride Armor player fist allocation, contact windows and damage columns

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Player weapon selectors $19 and $1A have separate bridges to $81:A700. The Ride Armor requests $19 once on entering ground or air punch and $1A once on entering dash punch. Neither is a stage placement. An occupied pool can suppress a swing even as the armor continues its action. Both weapons attach to the fixed $0E18 vehicle, update the collision box on animation bit 6, and retire at zero low-seven-bit HP or animation bit 7. The shared controller retains the original ID for receiver-specific damage. On a class $03 receiver the columns give 5 and 10, while class $0B gives 1 for both. XSharp computes a box directly from the mounted body and keeps the same ordinary and dash identities.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player weapon at $1228 + n * $40 | +$00 | 1 | Status byte. The allocator tests a word including state. The ordinary pass accepts any nonzero status while the restricted pass dispatches only negative status. | `82:8343`, `83:893C`, `80:D3FB`, `80:D418`, `82:83A5` |
| Player weapon at $1228 + n * $40 | +$01 | 1 | Offset into five bank $81 words. Zero initializes. States two, four, six and eight all enter the same follow-up with different initial suppression values. | `81:A700`, `81:A711`, `84:9EEE`, `84:9E9D`, `84:9E7F` |
| Player weapon at $1228 + n * $40 | +$05 | 2 | Integer weapon X copied while bit six is set. The weapon fractional byte at +$04 is not part of the overlap read. | `81:A747`, `84:9C21`, `84:9EB7` |
| Player weapon at $1228 + n * $40 | +$08 | 2 | Integer weapon Y. No relative launch displacement is added. | `81:A74C`, `84:9C27` |
| Player weapon at $1228 + n * $40 | +$0A | 1 | Weapon ID $19 for ground and air or $1A for dash. It selects the bridge and remains the damage column. | `83:8942`, `80:D449`, `84:9E15` |
| Player weapon at $1228 + n * $40 | +$0E | 1 | Set to one at initialization. Scanner entry clears bit seven. The shared release clears the word here. | `81:A714`, `80:D447`, `82:83A9` |
| Player weapon at $1228 + n * $40 | +$11 | 1 | Body attributes copied on active updates. Bit six mirrors the horizontal descriptor offset. | `81:A733`, `84:9C39`, `84:9C76` |
| Player weapon at $1228 + n * $40 | +$1A | 2 | Horizontal speed word initialized to zero. A zero value makes the hit-direction service compare positions. | `81:A716`, `81:A718`, `84:9EA9` |
| Player weapon at $1228 + n * $40 | +$20 | 2 | Collision pointer low word with DB $86. Signed center offsets followed by unsigned half sizes. $C02A gives (-7,7,21,15), $C02E gives (-32,2,21,15), $C032 gives (-40,4,21,19). | `81:A742`, `84:9C16`, `84:9C44`, `84:9C52`, `84:9C5D` |
| Player weapon at $1228 + n * $40 | +$30 | 1 | Suppression. Nonzero hides the weapon from the ordinary scan. A first update without bit six leaves this byte zero because X still contains offset zero. A nonzero descriptor would therefore matter even on that initial update. | `81:A71A`, `81:A72E`, `84:9B5F`, `84:9E8F`, `84:9EFB` |
| Fixed Ride Armor at $0E18 | +$02 | 1 | Body action offset into $83:810F. Ground, air and dash punches use $06, $0C and $12. | `83:80E1`, `83:86F1` |
| Fixed Ride Armor at $0E18 | +$03 | 1 | Entry latch. Set before requesting a weapon and left set even after exhaustion. The shared action setter clears it. | `83:824B`, `83:8354`, `83:8491`, `83:86F3` |
| Fixed Ride Armor at $0E18 | +$0F | 1 | Animation flags at $0E27. Bit seven ends the weapon first, bit six enables tracking, and bits four and five select the four-byte descriptor offset. | `83:8261`, `83:8396`, `83:84C0`, `81:A727`, `81:A737` |
| Fixed Ride Armor at $0E18 | +$27 | 1 | Vehicle HP at $0E3F. The fist only examines the low seven bits. | `83:807E`, `83:801D`, `81:A71C` |
| Lower WRAM | $1F0D | 1 | Firing signal cleared before the body pass. The three entry paths increment returned A unconditionally. Values are $1A or $1B on success, $02 on allocation failure. | `80:D21C`, `83:8253`, `83:835C`, `83:8499`, `82:A351`, `84:9DD3` |
| Lower WRAM | $1F1D | 1 | The actual response column equals the local ID. This is independent of the incremented firing signal. | `84:9E35`, `84:9E58` |
| Receiver direct page | +$28 | 1 | Response class. Relative word at $86:EF37 plus twice the class selects the row. Class $00 returns $80 for both fists, class $03 gives 5 and 10, class $0B gives 1 and 1 and class $11 gives 5 and 10. | `84:9E1E`, `84:9E25`, `84:9E40` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6D7` | `5E F7` | `80` | `80:F75E` | `80:D44D` | Bridge selected by the two-byte entry in bank $80. |
| `80:F75F` | `00 A7 81` | encoded | `81:A700` | `80:F75E` | Long operand of the bridge JSL. |
| `80:F6D9` | `63 F7` | `80` | `80:F763` | `80:D44D` | Dash selector $1A chooses the next two-byte word after the ordinary fist. |
| `80:F764` | `00 A7 81` | encoded | `81:A700` | `80:F763` | Three-byte operand of the second bridge. |
| `81:A705` | `0F A7` | `81` | `81:A70F` | `81:A702` | Byte offset $00. Initialize, then check the body immediately. |
| `81:A707` | `1A A7` | `81` | `81:A71A` | `81:A702` | Byte offset $02. Ordinary follow-up. |
| `81:A709` | `1A A7` | `81` | `81:A71A` | `81:A702` | Byte offset $04. Shared response $04. |
| `81:A70B` | `1A A7` | `81` | `81:A71A` | `81:A702` | Byte offset $06. Shared response $06. |
| `81:A70D` | `1A A7` | `81` | `81:A71A` | `81:A702` | Byte offset $08. Shared response $08. |
| `81:A724` | `A3 83 82` | encoded | `82:83A3` | `81:A723` | Tail call to player weapon cleanup. |
| `81:A740` | `2A C0` | `86` | `86:C02A` | `81:A73F` | Immediate base of the computed descriptor. The overlap reader supplies data bank $86. No per-phase pointer words are stored here. |
| `80:D2BD` | `00 80 83` | encoded | `83:8000` | `80:D2BC` | Ride Armor controller. |
| `83:8028` | `2E 80` | `83` | `83:802E` | `83:8018` | Byte offset $00. Body initialization. |
| `83:802A` | `6C 80` | `83` | `83:806C` | `83:8018` | Byte offset $02. Active body. |
| `83:802C` | `00 86` | `83` | `83:8600` | `83:8018` | Byte offset $04. Other body transition. |
| `83:8115` | `47 82` | `83` | `83:8247` | `83:80E3` | Ground punch action at byte offset $06 in the vehicle action directory. |
| `83:811B` | `50 83` | `83` | `83:8350` | `83:80E3` | Air punch action at byte offset $0C in the vehicle action directory. |
| `83:8121` | `8D 84` | `83` | `83:848D` | `83:80E3` | Dash punch action at byte offset $12 in the vehicle action directory. |
| `83:8250` | `33 89` | `83` | `83:8933` | `83:824F` | Entry-only fist allocation. |
| `83:8359` | `33 89` | `83` | `83:8933` | `83:8358` | Entry-only fist allocation. |
| `83:8496` | `33 89` | `83` | `83:8933` | `83:8495` | Entry-only fist allocation. |
| `83:8937` | `3E 83 82` | encoded | `82:833E` | `83:8936` | Player weapon pool allocator. |
| `82:A357` | `C8 9D 84` | encoded | `84:9DC8` | `82:A356` | Conditional consumer of the firing signal. |
| `84:9DFD` | `10 9E 84` | encoded | `84:9E10` | `84:9DFC` | Temporary response without normal scanner admission. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Two-axis overlap test. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Same-bank tail jump for the successful candidate. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Byte offset $00. Response $80 selects state four and suppression. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Byte offset $02. Response $82 selects state eight. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D449

Dispatch with byte A and X using the local record ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D449   8   8   LDA $0A           ; Read the selector from actor direct page.
80:D44B   8   8   ASL A             ; Double the byte for the word directory.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; IDs $19 and $1A choose different same-bank bridge words at $80:F6D7 and $80:F6D9.
```

### 80:F75E

Bridge from the bank $80 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:F75E   8   8   JSL $81A700       ; Call the assigned long controller address with D at the actor.
80:F762   8   8   RTS               ; Return to the scanner. RTS does not depend on widths left by the controller.
```

### 80:F763

Dash weapon bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F763   8   8   JSL $81A700       ; Call the same controller as $19. The slot ID stays $1A.
80:F767   8   8   RTS               ; Return to the weapon pass.
```

### 81:A700

Common weapon controller with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
81:A700   8   8   LDX $01           ; X is the raw weapon state offset. The weapon ID is no longer the index.
81:A702   8   8   JMP ($A705,X)     ; Jump through a program-bank table. The four nonzero entries share the same target.
```

### 81:A70F

Initialize and fall through with the original index still in X.

```asm
; Source    M   X   Instruction       Interpretation
81:A70F   8   8   LDA #$02
81:A711   8   8   STA $01           ; Store state two without updating X.
81:A713   8   8   DEC A
81:A714   8   8   STA $0E           ; Set +$0E to one.
81:A716   8   8   STZ $1A           ; Zero both bytes of horizontal speed.
81:A718   8   8   STZ $1B
81:A71A   8   8   STX $30           ; Save the entering offset as weapon suppression. It is zero on the initial fall-through even though +$01 is now two.
81:A71C   8   8   LDA $0E3F
81:A71F   8   8   AND #$7F          ; Only the low seven bits of fixed armor HP count.
81:A721   8   8   BNE $81:A727      ; Live armor continues to the animation test.
81:A723   8   8   JML $8283A3       ; Zero HP or the animation end flag tail-jumps to cleanup.
```

### 81:A727

Check the fixed body, then attach the current collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
81:A727   8   8   BIT $0E27         ; BIT reads sign and overflow directly from body +$0F.
81:A72A   8   8   BMI $81:A723      ; Animation bit 7 wins even if bit 6 is also set.
81:A72C   8   8   BVC $81:A750      ; Bit 6 clear returns with the saved suppression byte. No new coordinates or descriptor are copied.
81:A72E   8   8   STZ $30           ; Enable candidate testing even from a nonzero response state.
81:A730   8   8   LDA $0E29
81:A733   8   8   STA $11           ; Copy body orientation and attributes.
81:A735   8   8   REP #$21
81:A737  16   8   LDA $0E27
81:A73A  16   8   AND #$0030        ; Keep bits 4 and 5 only.
81:A73D  16   8   LSR A
81:A73E  16   8   LSR A             ; Divide by four to obtain byte offsets 0, 4, 8 or 12. Carry is clear after shifting the masked value.
81:A73F  16   8   ADC #$C02A        ; Add the base of four-byte collision records in data bank $86.
81:A742  16   8   STA $20           ; Store the computed low word for the overlap service.
81:A744  16   8   LDA $0E1D
81:A747  16   8   STA $05           ; Copy integer X only.
81:A749  16   8   LDA $0E20
81:A74C  16   8   STA $08           ; Copy integer Y only.
81:A74E  16   8   SEP #$20
81:A750   8   8   RTL               ; Return to either bridge with byte A and X.
```

### 82:83A3

Weapon cleanup.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Release the complete status and state word.
82:83A7  16   8   STZ $02           ; Clear the next state word.
82:83A9  16   8   STZ $0E           ; Clear +$0E and +$0F.
82:83AB  16   8   STZ $2C           ; Clear the contact word. This code leaves the old descriptor and coordinates in the free record.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL               ; Return to the JSL bridge.
```

### 80:801B

The startup sequence selects the conventional X1 data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Use bank $86 for absolute ROM data.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Load DB. Program-bank indirect jumps remain independent of this choice.
```

### 80:D203

Start of the object update and fixed vehicle choice.

```asm
; Source    M   X   Instruction       Interpretation
80:D203   8   8   PHP
80:D204   8   8   PHD
80:D205   8   8   REP #$20
80:D207  16   8   SEP #$10          ; Use byte X for mode flags.
80:D209  16   8   LDX $1F19
80:D20C  16   8   BNE $80:D21A      ; Skip the player coordinate snapshot when requested.
80:D20E  16   8   LDA $0BAD
80:D211  16   8   STA $0BCA
80:D214  16   8   LDA $0BB0
80:D217  16   8   STA $0BCC
80:D21A  16   8   SEP #$20          ; Use byte A for flags.
80:D21C   8   8   STZ $1F0D         ; Clear the firing signal before the vehicle or player can write it.
80:D21F   8   8   LDX $1F15
80:D222   8   8   BEQ $80:D229      ; Zero selects the normal armor update.
80:D224   8   8   JSR $D2C1         ; Restricted update skips armor action dispatch.
80:D227   8   8   BRA $80:D22C      ; Continue with the player.
```

### 80:D229

Normal armor, player and weapon order.

```asm
; Source    M   X   Instruction       Interpretation
80:D229   8   8   JSR $D2B3         ; Check the fixed armor before player input handling.
80:D22C   8   8   JSL $81812E       ; Call the player controller.
80:D230   8   8   STZ $0BD4
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; Zero selects the ordinary weapon scan.
80:D238   8   8   JSR $D410         ; Nonzero selects the restricted scan.
80:D23B   8   8   BRA $80:D240      ; Skip the normal pass.
```

### 80:D23D

Normal player weapon call.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Freshly claimed fists can run in this pass.
```

### 80:D2B3

Fixed Ride Armor slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D2B3   8   8   LDA $0E18
80:D2B6   8   8   BEQ $80:D2C0      ; Skip when the slot is inactive.
80:D2B8   8   8   PEA $0E18
80:D2BB   8   8   PLD               ; Install D = $0E18.
80:D2BC   8   8   JSL $838000       ; Enter the vehicle with byte registers.
80:D2C0   8   8   RTS
```

### 80:D2C1

Restricted armor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D2C1   8   8   LDA $0E18
80:D2C4   8   8   BEQ $80:D2C0      ; An inactive slot returns through the ordinary exit.
80:D2C6   8   8   PEA $0E18
80:D2C9   8   8   PLD
80:D2CA   8   8   LDA $0E
80:D2CC   8   8   BPL $80:D2D2      ; Nonnegative queue status needs no refresh.
80:D2CE   8   8   JSL $8280B4       ; Refresh only. No action is created here.
80:D2D2   8   8   RTS
```

### 80:D3F3

Normal weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; Start at $1228.
80:D3F8  16   8   TCD               ; D follows the visited weapon.
80:D3F9  16   8   SEP #$30          ; Reset widths before each test.
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip empty records.
80:D3FF   8   8   JSR $D439         ; Capture coordinates before dispatch.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Advance by $40.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8      ; Loop below $1428.
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Restricted weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Skip empty slots.
80:D41C   8   8   BPL $80:D423      ; Positive status such as a newly claimed fist bypasses the controller.
80:D41E   8   8   JSR $D443         ; Negative status dispatches without the previous coordinate copy.
80:D421   8   8   BRA $80:D42B      ; Advance to the next slot.
```

### 80:D423

Restricted refresh and common advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Only a negative queue byte asks for refresh.
80:D427   8   8   JSL $8280B4       ; Queue service only.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415      ; Same eight records as the normal pass.
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Weapon snapshot and dispatch preamble.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Preserve previous integer X.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Preserve previous integer Y.
80:D443  16   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear queue bit 7 and fall through to the local directory.
```

### 83:8000

Body dispatch and post-action update.

```asm
; Source    M   X   Instruction       Interpretation
83:8000   8   8   REP #$20
83:8002  16   8   LDA $0BDE
83:8005  16   8   STA $36           ; Collect current player controls.
83:8007  16   8   LDA $0BE2
83:800A  16   8   STA $3A           ; Collect edge controls.
83:800C  16   8   LDA $05
83:800E  16   8   STA $22
83:8010  16   8   LDA $08
83:8012  16   8   STA $24
83:8014  16   8   SEP #$20          ; Switch back to byte A.
83:8016   8   8   LDX $01
83:8018   8   8   JSR ($8028,X)     ; Call through the primary table.
83:801B   8   8   LDA #$80
83:801D   8   8   TRB $27           ; Clear the hit flag from HP.
83:801F   8   8   LDA $11
83:8021   8   8   AND #$3F
83:8023   8   8   ORA $33
83:8025   8   8   STA $11           ; Compose the orientation subsequently copied by the fist.
83:8027   8   8   RTL
```

### 83:806C

Active vehicle admission.

```asm
; Source    M   X   Instruction       Interpretation
83:806C   8   8   JSR $8948
83:806F   8   8   BCC $83:8076      ; Carry clear allows action processing.
83:8071   8   8   JSL $828398       ; Otherwise retire the vehicle.
83:8075   8   8   RTS
```

### 83:8076

Body damage and timer checks precede the action call.

```asm
; Source    M   X   Instruction       Interpretation
83:8076   8   8   LDA $7F8349
83:807A   8   8   ORA $33
83:807C   8   8   STA $11           ; Set body attributes.
83:807E   8   8   LDA $27
83:8080   8   8   BPL $83:80B7      ; No pending hit skips the response.
83:8082   8   8   CMP #$80
83:8084   8   8   BNE $83:80A0      ; Only $80 means pending hit with zero remaining HP.
83:8086   8   8   LDA #$80
83:8088   8   8   TSB $0A
83:808A   8   8   LDA #$1E
83:808C   8   8   STA $47
83:808E   8   8   STA $32           ; Seed both countdown bytes.
83:8090   8   8   STZ $26
83:8092   8   8   LDX #$02
83:8094   8   8   LDA $2B
83:8096   8   8   BIT #$04
83:8098   8   8   BNE $83:809C      ; Choose idle with support or fall without it.
83:809A   8   8   LDX #$18
83:809C   8   8   TXA
83:809D   8   8   JSR $86F1         ; Set action and clear entry latch.
83:80A0   8   8   LDA #$0D
83:80A2   8   8   JSR $CD18
83:80A5   8   8   LDA #$09
83:80A7   8   8   JSL $8088CD       ; Submit control request $09.
83:80AB   8   8   LDA #$02
83:80AD   8   8   TSB $0A           ; Set response bit one.
83:80AF   8   8   LDA #$02
83:80B1   8   8   STA $40
83:80B3   8   8   LDA #$0E
83:80B5   8   8   TRB $11
83:80B7   8   8   LDA $26
83:80B9   8   8   BEQ $83:80CA      ; Zero timer bypasses countdown.
83:80BB   8   8   DEC $26
83:80BD   8   8   BNE $83:80CA      ; Only expiry continues.
83:80BF   8   8   BIT $0A
83:80C1   8   8   BVC $83:80CA      ; Require body flag bit 6.
83:80C3   8   8   LDA #$01
83:80C5   8   8   STA $0BB6
83:80C8   8   8   STZ $30
83:80CA   8   8   LDA $0A
83:80CC   8   8   AND #$41
83:80CE   8   8   CMP #$41
83:80D0   8   8   BNE $83:80DB      ; Combined flags $41 request the next transition.
83:80D2   8   8   LDA #$01
83:80D4   8   8   TRB $0A
83:80D6   8   8   LDA #$16
83:80D8   8   8   JSR $86F1         ; Switch to action $16.
83:80DB   8   8   JSR $875B
83:80DE   8   8   JSR $879E
83:80E1   8   8   LDX $02           ; Read the raw action offset.
83:80E3   8   8   JSR ($810F,X)     ; The three punch entries are offsets $06, $0C and $12.
```

### 83:8247

Ground punch body action.

```asm
; Source    M   X   Instruction       Interpretation
83:8247   8   8   LDX $03
83:8249   8   8   BNE $83:8261      ; Skip creation after the first update.
83:824B   8   8   INC $03           ; Latch before requesting a slot.
83:824D   8   8   LDA #$19          ; Ordinary selector $19.
83:824F   8   8   JSR $8933         ; Try one allocation.
83:8252   8   8   INC A
83:8253   8   8   STA $1F0D         ; Store returned A plus one, normally $1A or $02 on exhaustion.
83:8256   8   8   LDA #$02
83:8258   8   8   JSR $86EA         ; Set rider pose two.
83:825B   8   8   LDA #$02
83:825D   8   8   JSL $848F07       ; Start body sequence two regardless of allocation.
83:8261   8   8   LDA $0F
83:8263   8   8   BPL $83:826A      ; Continue while the sequence has not ended.
83:8265   8   8   LDA #$02
83:8267   8   8   JMP $86F1         ; Return to idle and clear the entry latch.
```

### 83:826A

Ground follow-up.

```asm
; Source    M   X   Instruction       Interpretation
83:826A   8   8   JSL $848EEA       ; Advance the animation flags later sampled by the weapon.
83:826E   8   8   RTS
```

### 83:8350

Air punch body action.

```asm
; Source    M   X   Instruction       Interpretation
83:8350   8   8   LDX $03
83:8352   8   8   BNE $83:836A      ; Entry only.
83:8354   8   8   INC $03           ; Latch before the request.
83:8356   8   8   LDA #$19          ; Air and ground both use $19.
83:8358   8   8   JSR $8933         ; Try once.
83:835B   8   8   INC A
83:835C   8   8   STA $1F0D         ; Publish the same result as ground punch.
83:835F   8   8   LDA #$05
83:8361   8   8   JSR $86EA         ; Set rider pose five.
83:8364   8   8   LDA #$05
83:8366   8   8   JSL $848F07       ; Start body sequence five.
83:836A   8   8   LDA $2B
83:836C   8   8   BIT #$04
83:836E   8   8   BEQ $83:8375      ; Continue without support.
83:8370   8   8   LDA #$0A
83:8372   8   8   JMP $86F1         ; Select landing when supported.
```

### 83:8375

Air punch movement and end test.

```asm
; Source    M   X   Instruction       Interpretation
83:8375   8   8   LDA $0A
83:8377   8   8   BIT #$02
83:8379   8   8   BNE $83:83B6      ; Body flag bit one can skip to animation advance.
83:837B   8   8   STZ $1A
83:837D   8   8   STZ $1B
83:837F   8   8   JSR $871D         ; Update horizontal speed.
83:8382   8   8   LDA $2B
83:8384   8   8   BIT #$08
83:8386   8   8   BNE $83:8392      ; Ceiling contact cancels vertical velocity.
83:8388   8   8   LDA $1D
83:838A   8   8   BMI $83:8396      ; Keep negative velocity.
83:838C   8   8   LDA $37
83:838E   8   8   BIT #$80
83:8390   8   8   BNE $83:8396      ; A held jump also retains velocity.
83:8392   8   8   STZ $1C           ; Otherwise zero both velocity bytes.
83:8394   8   8   STZ $1D
83:8396   8   8   LDA $0F
83:8398   8   8   BPL $83:83A5      ; An unfinished animation continues to motion.
83:839A   8   8   LDX #$08
83:839C   8   8   LDA $1D
83:839E   8   8   BPL $83:83A2      ; Use jump for a nonnegative upward speed.
83:83A0   8   8   LDX #$18
83:83A2   8   8   STX $02           ; Otherwise select fall. This store leaves +$03 unchanged.
83:83A4   8   8   RTS
```

### 83:83A5

Air motion and animation.

```asm
; Source    M   X   Instruction       Interpretation
83:83A5   8   8   REP #$20
83:83A7  16   8   LDA #$FA80
83:83AA  16   8   CMP $1C
83:83AC  16   8   BMI $83:83B0      ; Limit downward speed at $FA80.
83:83AE  16   8   STA $1C
83:83B0  16   8   SEP #$20
83:83B2   8   8   JSL $828174       ; Integrate air motion.
83:83B6   8   8   JSL $848EEA       ; Advance animation.
83:83BA   8   8   RTS
```

### 83:848D

Dash punch body action.

```asm
; Source    M   X   Instruction       Interpretation
83:848D   8   8   LDX $03
83:848F   8   8   BNE $83:84A7      ; Skip the allocation after entry.
83:8491   8   8   INC $03           ; Latch first.
83:8493   8   8   LDA #$1A          ; Dash uses $1A.
83:8495   8   8   JSR $8933         ; Call the same allocator.
83:8498   8   8   INC A
83:8499   8   8   STA $1F0D         ; Normally signal $1B, or $02 if full.
83:849C   8   8   LDA #$08
83:849E   8   8   JSR $86EA         ; Set rider pose eight.
83:84A1   8   8   LDA #$08
83:84A3   8   8   JSL $848F07       ; Start body sequence eight.
83:84A7   8   8   DEC $2C           ; Decrement the dash timer even on entry.
83:84A9   8   8   LDA $2B
83:84AB   8   8   BIT #$04
83:84AD   8   8   BNE $83:84B4      ; Stay on the supported branch if bit two is set.
83:84AF   8   8   LDA #$18
83:84B1   8   8   JMP $86F1         ; Falling off an edge selects action $18.
```

### 83:84B4

Dash punch continuation.

```asm
; Source    M   X   Instruction       Interpretation
83:84B4   8   8   LDA $0A
83:84B6   8   8   BIT #$02
83:84B8   8   8   BNE $83:84D8      ; Response bit one bypasses movement.
83:84BA   8   8   LDA $2B
83:84BC   8   8   BIT #$03
83:84BE   8   8   BNE $83:84C4      ; Side contact selects the resume decision.
83:84C0   8   8   LDA $0F
83:84C2   8   8   BPL $83:84CF      ; No wall and unfinished sequence continues motion.
83:84C4   8   8   LDX #$0E
83:84C6   8   8   LDA $2C
83:84C8   8   8   BPL $83:84CC      ; Use dash while the decremented byte is nonnegative.
83:84CA   8   8   LDX #$10
83:84CC   8   8   STX $02           ; Negative selects dash end. Keep the existing entry latch.
83:84CE   8   8   RTS
```

### 83:84CF

Dash punch movement and animation.

```asm
; Source    M   X   Instruction       Interpretation
83:84CF   8   8   JSR $8969
83:84D2   8   8   BEQ $83:84D8      ; A zero result skips motion.
83:84D4   8   8   JSL $82823E       ; Apply horizontal movement.
83:84D8   8   8   JSL $848EEA       ; Advance the sequence.
83:84DC   8   8   RTS
```

### 83:86EA

Synchronize the rider pose.

```asm
; Source    M   X   Instruction       Interpretation
83:86EA   8   8   STA $0C23         ; Write the chosen rider pose.
83:86ED   8   8   STZ $0BAB         ; Clear rider entry marker.
83:86F0   8   8   RTS
```

### 83:86F1

Action transition helper.

```asm
; Source    M   X   Instruction       Interpretation
83:86F1   8   8   STA $02           ; Set the next action.
83:86F3   8   8   STZ $03           ; Clear the entry marker so a later punch can allocate.
83:86F5   8   8   RTS
```

### 83:8933

Create one weapon using the caller selector.

```asm
; Source    M   X   Instruction       Interpretation
83:8933   8   8   STA $0000         ; Preserve the requested ID in absolute scratch.
83:8936   8   8   JSL $82833E       ; Returns byte A, word X and a Z success indication.
83:893A   8   8   BNE $83:8945      ; Full pool returns A = one. No slot write or retry.
83:893C   8   8   INC $0000,X       ; Increment the free status byte to one.
83:893F   8   8   LDA $0000         ; Reload the original selector into A.
83:8942   8   8   STA $000A,X       ; Only status and local ID are explicitly installed here.
83:8945   8   8   SEP #$10          ; Restore byte indexes on either exit. The caller increments the resulting A.
83:8947   8   8   RTS
```

### 82:833E

Search the eight weapon records.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228
82:8343  16  16   LDA $0000,X       ; A word read tests both status and primary state.
82:8346  16  16   BEQ $82:833B      ; A zero word reaches the shared success return.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance by 64 bytes.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428
82:8351  16  16   BCC $82:8343      ; Continue while X is below $1428.
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Return one and Z clear on failure.
82:8357   8  16   RTL
```

### 82:833B

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force byte A and Z set, leaving X wide and pointing at the free slot.
82:833D   8  16   RTL
```

### 82:A34D

Example consumer of the transient $1F0D signal in the Gulpfer controller.

```asm
; Source    M   X   Instruction       Interpretation
82:A34D   8   8   LDA $3D
82:A34F   8   8   BEQ $82:A35C      ; A clear body latch uses the ordinary scan.
82:A351   8   8   LDA $1F0D
82:A354   8   8   BEQ $82:A35C      ; A zero signal also uses the ordinary scan.
82:A356   8   8   JSL $849DC8       ; Otherwise try a temporary response directly.
82:A35A   8   8   BRA $82:A362      ; Continue with the receiver HP check.
```

### 82:A35C

Ordinary Gulpfer scan and common HP test.

```asm
; Source    M   X   Instruction       Interpretation
82:A35C   8   8   JSL $849B43       ; Scan actual weapons.
82:A360   8   8   BEQ $82:A39D      ; A miss skips the following HP test.
82:A362   8   8   LDA $27
82:A364   8   8   AND #$7F
82:A366   8   8   BNE $82:A399      ; Nonzero remaining HP takes the surviving branch.
```

### 84:9DC8

The temporary response route is distinct from normal weapon allocation.

```asm
; Source    M   X   Instruction       Interpretation
84:9DC8   8   8   PHP
84:9DC9   8   8   SEP #$20
84:9DCB   8   8   REP #$10
84:9DCD   8  16   JSL $82833E       ; Find a free weapon record.
84:9DD1   8  16   BNE $84:9E0E      ; Skip if still full.
84:9DD3   8  16   LDA $1F0D
84:9DD6   8  16   DEC A             ; Subtract one from the nonzero signal. The failure signal $02 would decode to $01.
84:9DD7   8  16   BMI $84:9DD7      ; Caller checks for zero before entry.
84:9DD9   8  16   STA $000A,X       ; Store the column without incrementing slot status.
84:9DDC   8  16   CMP #$08
84:9DDE   8  16   BNE $84:9DE3      ; Column eight has a separate counter adjustment.
84:9DE0   8  16   DEC $0C20
84:9DE3   8  16   REP #$20
84:9DE5  16  16   LDA $05
84:9DE7  16  16   STA $0005,X
84:9DEA  16  16   LDA $08
84:9DEC  16  16   STA $0008,X
84:9DEF  16  16   LDA $20
84:9DF1  16  16   STA $0020,X       ; Borrow the receiver descriptor.
84:9DF4  16  16   SEP #$20
84:9DF6   8  16   LDA $11
84:9DF8   8  16   STA $0011,X
84:9DFB   8  16   PHX
84:9DFC   8  16   JSL $849E10       ; Call the response directly. This does not execute $81:A700.
```

### 84:9E00

Temporary response completion.

```asm
; Source    M   X   Instruction       Interpretation
84:9E00   8   8   REP #$10
84:9E02   8  16   PLX               ; Recover the borrowed address.
84:9E03   8  16   STZ $0001,X       ; Clear its primary state.
84:9E06   8  16   PHD
84:9E07   8  16   PHX
84:9E08   8  16   PLD               ; Use it temporarily as D.
84:9E09   8  16   JSL $84A51A       ; Request contact feedback.
84:9E0D   8  16   PLD               ; Restore receiver D.
84:9E0E   8  16   PLP
```

### 84:9E0F

Return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
84:9E0F   8   8   RTL               ; The Gulpfer caller resumes with the original widths.
```

### 84:9B43

Ordinary receiver-side weapon scan. D is the receiver and X indexes weapons.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Clear the receiver hit flag.
84:9B4B   8  16   BEQ $84:9B79      ; Zero remaining HP rejects the scan.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Receiver suppression must be clear.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Require nonzero receiver status at +$0E.
84:9B55   8  16   LDX #$1228        ; Start at weapon $1228.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip empty slots.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; A nonzero weapon +$30 excludes it before overlap.
84:9B64   8  16   JSL $849C0E       ; Use both descriptors and integer origins.
84:9B68   8  16   BCC $84:9B6D      ; Carry clear continues to the next candidate.
84:9B6A   8  16   JMP $9E10         ; First overlap enters the response with X intact.
```

### 84:9B6D

Next candidate and no-hit return.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Step by $40.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Return to the byte accumulator test until X reaches $1428.
84:9B79  16  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; No eligible overlap returns zero.
84:9B7D   8   8   RTL
```

### 84:9C0E

Require the receiver descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20
84:9C11   8  16   BNE $84:9C16      ; Continue if nonzero.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Return carry clear without it.
84:9C15   8  16   RTL
```

### 84:9C16

Require the weapon descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; Read the word computed by the fist.
84:9C19   8  16   BNE $84:9C1E      ; Continue if present.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; Zero pointer rejects this weapon.
84:9C1D   8  16   RTL
```

### 84:9C1E

Interpret four-byte descriptors with DB = $86. Scratch is absolute until D becomes zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Copy the weapon integer X and Y into scratch.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C         ; Copy the receiver coordinates.
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Save weapon orientation at $0008.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009
84:9C44   8  16   LDY $0020,X       ; Y indexes the weapon descriptor.
84:9C47   8  16   LDX $20           ; X indexes the receiver descriptor.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Use a zero direct page for the calculation.
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Sum half widths.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Sum half heights.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
84:9C64   8  16   REP #$21
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74      ; Sign-extend weapon center X.
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07
84:9C76  16  16   BVC $84:9C7C      ; The word at $07 includes weapon flags at $08. Bit six of that byte mirrors the X center.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A
84:9C7E  16  16   STZ $10
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E      ; Sign-extend receiver center X.
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08
84:9C90  16  16   BVC $84:9C96      ; Mirror according to receiver orientation.
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A
84:9C9E  16  16   BPL $84:9CA6      ; Take the absolute separation of the two centers.
84:9CA0  16  16   DEC $10
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Subtract separation from the half-width sum. Equality is inside.
84:9CAD  16  16   INC A
84:9CAE  16  16   STA $04
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8      ; Choose signed penetration without changing carry.
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00
84:9CBA  16  16   BCC $84:9D01      ; Horizontal separation exits with carry clear.
84:9CBC  16  16   LDA $0001,Y
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA      ; Extend weapon center Y as a signed byte.
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A
84:9CCC  16  16   STZ $10
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC      ; Do the same for receiver center Y.
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A
84:9CE5  16  16   BPL $84:9CED      ; Take absolute vertical separation.
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Carry set means the two vertical intervals touch or overlap.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF      ; Sign the vertical correction.
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02
84:9D01  16  16   SEP #$20
84:9D03   8  16   PLD               ; Restore the original D and indexes. Carry survives the return.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL
```

### 84:9E10

Select response by receiver row and original weapon column.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Preserve the weapon address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF        ; Mask to one byte. The two aliases still have different IDs.
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the masked receiver class for a relative word.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; With DB $86, row $03 reads $00A0 at $EF3D.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add column $19 or $1A.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Record the actual weapon ID.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; For class $03 read $86:EFF0 or $86:EFF1. The values are five and ten.
84:9E43   8  16   BPL $84:9E53      ; Nonnegative selects the ordinary arithmetic path.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F          ; Clear bit seven for the special handler byte offset.
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Dispatch through bank $84 words.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4      ; Join contact feedback.
```

### 84:9E53

Ordinary response and surviving receiver.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58      ; A zero damage entry clears the result marker.
84:9E55   8  16   STZ $0004
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63      ; Both fist IDs share the control request.
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; Other IDs skip it.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2       ; Submit request $3C.
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the table value from masked receiver HP.
84:9E71   8  16   BMI $84:9E94      ; A negative or zero result selects defeat.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27           ; Keep positive HP.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2       ; Submit the ordinary hit request.
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Set weapon state eight.
84:9E82   8  16   STZ $0002,X       ; Clear the following weapon state bytes.
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; Neither fist is exempt as $1D.
84:9E8F   8  16   INC $0030,X       ; Suppress further candidates using this weapon until its controller enables it again.
84:9E92   8  16   BRA $84:9EA0      ; Mark the receiver hit.
```

### 84:9E94

Defeat path and common direction handling.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear receiver HP.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Record a negative result.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Set weapon state six. This branch bypasses the suppression increment.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark receiver HP bit seven.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X
84:9EAC   8  16   BEQ $84:9EB7      ; Zero horizontal speed uses relative positions. A new fist sets this word to zero.
84:9EAE   8  16   BPL $84:9EC0      ; Positive speed keeps the default direction.
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Otherwise record $40.
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Stationary weapon direction.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; Compare weapon integer X against receiver X.
84:9EBC   8  16   BCC $84:9EC0      ; A smaller weapon X keeps zero.
84:9EBE   8  16   BRA $84:9EB0      ; Equality and greater weapon X select $40.
```

### 84:9EC0

Save contact feedback and return the response.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Compute contact coordinates.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Store both contact words in the weapon.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X
84:9EDC  16  16   SEP #$30          ; Restore byte widths.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3      ; If the special marker is zero skip the explicit overflow set.
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA               ; Return the response marker in A.
84:9EE4   8   8   RTL
```

### 84:9EE9

Response $80 used by row zero for either fist.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Select state four.
84:9EF1   8  16   STZ $0002,X
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE      ; Only $1D bypasses the increment.
84:9EFB   8  16   INC $0030,X       ; Suppress this weapon until the next applicable update.
84:9EFE   8  16   STZ $0004
84:9F01   8  16   INC $0005         ; Record the special response.
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2       ; Submit request $10.
84:9F0A   8  16   RTS
```

### 84:9F0B

Other special response entry.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Set state eight only. This entry is not required for the observed row $03.
84:9F13   8  16   RTS
```

## Sources

- `docs/parity/native-dispatch/x1.md`
- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-sting-chameleon.md`
- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-actor-gulpfer.md`
- `docs/objects/x1-ride-armor.md`
- `MegaEDXCore/Research/mmx1-ride-armor.json`
- `XSharp.Objects.X1/RideArmorControl.cs`
- `XSharp.Objects.X1/RideArmor.cs`
- `XSharp.Objects.X1/NativeRideArmorData.cs`
- `XSharp.Tests/RideArmorTests.cs`

## Open questions

- RideArmorControl.PunchActive requires a punch state and bit 6. RideArmor.Punch uses the current mounted body and iterates overlapping enemies directly. That path has no visible eight-slot allocation check or separate weapon state byte. The native path can fail on entry, suppress a candidate between passes, and return a different firing signal on failure. A live test should saturate the pool on entry, then free one slot before the first active box.
- The three documented phases and signed centers agree with NativeRideArmorData.PlayerPunchBox and RideArmorTests. The managed method floors both coordinates and clamps its phase to 0 through 2. Native arithmetic would select $C036 for bits $30. No active frame carrying that combination was established. The managed clamp alone does not demonstrate an observable mismatch.
- Static analysis only. The native player and weapon ordering is explicit, but this does not demonstrate the exact active frames, simultaneous enemy or map contacts, interleaving with other writers of $1F0D, or parity for all response classes. No actor is inferred from equal IDs in stage families.
