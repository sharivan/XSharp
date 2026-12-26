# X2 — Spin Wheel dust allocation, commands and release

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. This is Spin Wheel dust, created by the ordinary player weapon $0A. There is no stage placement family for the twelve $0B48 records. A successful landing creates class $07 with a nonzero gate at Y+8. The weapon updates the integer position to Y+10 during the thirty-visit hold and later rolling phases. The helper owns its clock, while the weapon controls position, facing, selector requests, visibility and retirement. The weapon pass precedes the auxiliary pass when $1F35 is nonzero and $1F25 stays zero.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Auxiliary D = $0B48 + $20*n | +$00 | 1 | Activation. Zero skips dispatch, positive can be resubmitted, negative can run in either pass. | `07:85C9`, `80:D10F`, `80:D12C`, `80:D130`, `07:8838` |
| Auxiliary D = $0B48 + $20*n | +$01 | 1 | Zero initializes once. Nonzero processes requests or advances the script clock. | `07:85F0`, `01:8589`, `01:858D` |
| Auxiliary D = $0B48 + $20*n | +$03 | 1 | Zero suppresses submission. A nonzero value enables the visibility check after command or clock work. | `07:85F8`, `01:85AD`, `01:85AF`, `07:883B`, `07:8908`, `07:8916`, `07:8932` |
| Auxiliary D = $0B48 + $20*n | +$0A | 1 | Pool-local ID. Double it to select the bank-local word. | `07:85CE`, `80:D153`, `80:D155` |
| Auxiliary D = $0B48 + $20*n | +$0B | 1 | Zero advances the clock. Every nonzero value requests a restart using the low seven bits, then clears. No range check occurs in this handler. | `07:85D1`, `01:859B`, `01:859F`, `01:85A1`, `01:85A5`, `07:892D` |
| Auxiliary D = $0B48 + $20*n | +$0E | 1 | Submission status bit seven is cleared before the ordinary handler, retained for the restricted positive path. | `80:D137`, `80:D151` |
| Auxiliary D = $0B48 + $20*n | +$12 | 1 | Submission queue byte set to zero on the first visit. | `01:858F` |
| Auxiliary D = $0B48 + $20*n | +$16 | 1 | Group $46 used for initial selector five and later restarts. | `01:8593`, `01:8597`, `01:85A1` |
| Auxiliary D = $0B48 + $20*n | +$02 | 1 | The creator writes $0C. No direct mode dispatch uses this field in the reviewed handler. | `07:85F5` |
| Auxiliary D = $0B48 + $20*n | +$05 | 2 | Integer owner X copied on allocation. | `07:85E2`, `07:88DA` |
| Auxiliary D = $0B48 + $20*n | +$08 | 2 | Initial Y is owner integer Y plus eight. | `07:85EB`, `07:88E3` |
| Auxiliary D = $0B48 + $20*n | +$11 | 1 | Initial attributes copied from the weapon. | `07:85D6`, `07:88F8` |
| Auxiliary D = $0B48 + $20*n | +$18 | 1 | Resource offset copied from the weapon. | `07:85DB` |
| Weapon D = $10D8 + $40*n | +$01 | 1 | Outer state. Two runs motion, four and six share impact behavior, eight selects retirement when the speed is negative. | `07:848D`, `07:84AA`, `07:8530`, `07:880B`, `07:8820` |
| Weapon D = $10D8 + $40*n | +$1F | 1 | Direction. Zero selects bit $40 in the auxiliary attribute. Nonzero clears it. | `07:84C7`, `07:84CF`, `07:8700`, `07:88E8` |
| Weapon D = $10D8 + $40*n | +$37 | 2 | Signed speed in 1/256 pixel units. Its high byte at +$38 selects both scripts when nonnegative. | `07:84E4`, `07:8505`, `07:851E`, `07:88C2`, `07:8927` |
| Weapon D = $10D8 + $40*n | +$39 | 1 | Previous speed high byte, compared after the movement or impact phase. | `07:8507`, `07:8520`, `07:87D5`, `07:87DE` |
| Weapon D = $10D8 + $40*n | +$3A | 2 | Saved movement and substate bytes. The controller restores them to +$02 and +$03 before the indirect call. | `07:8509`, `07:850D`, `07:8516`, `07:851A` |
| Weapon D = $10D8 + $40*n | +$3D | 1 | Countdown set to thirty on landing and again during wall setup. | `07:8605`, `07:8620`, `07:8742`, `07:874F` |
| Weapon D = $10D8 + $40*n | +$3E | 2 | Raw auxiliary address, zero until allocation succeeds. Enable, disable, requests and release test it. Position synchronization does not. | `07:84E6`, `07:85C7`, `07:8834`, `07:88D6`, `07:8902`, `07:8912`, `07:8920` |
| Auxiliary D = $0B48 + $20*n | +$13 | 1 | Duration reloaded on each restart. | `08:C6C7` |
| Auxiliary D = $0B48 + $20*n | +$14 | 2 | Bank-local directory base replaced by the selected record address. | `08:C6A9`, `08:C6C1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D114` | `4D D1` | `80` | `80:D14D` | `80:D113` | Ordinary dispatch. |
| `80:D133` | `4D D1` | `80` | `80:D14D` | `80:D132` | Restricted dispatch for negative activation. |
| `80:D13C` | `59 D8 00` | encoded | `00:D859` | `80:D13B` | Repeat submission only. |
| `80:F9F8` | `23 FA` | `80` | `80:FA23` | `80:D157` | Local class $07 in the $F9EA directory. The low-bank mirror uses the same physical word. |
| `80:FA24` | `89 85 01` | encoded | `01:8589` | `80:FA23` | Enter the reviewed routine through the three-byte operand. |
| `01:8598` | `90 C6 08` | encoded | `08:C690` | `01:8597` | Initialize group $46 selector five with status restoration. |
| `01:85A2` | `90 C6 08` | encoded | `08:C690` | `01:85A1` | Restart a requested selector from its low seven bits. |
| `01:85AA` | `73 C6 08` | encoded | `08:C673` | `01:85A9` | Advance the current script once. |
| `01:85B3` | `59 D8 00` | encoded | `00:D859` | `01:85B2` | Submit using the slot coordinates. |
| `07:85C2` | `B1 DA 00` | encoded | `00:DAB1` | `07:85C1` | Allocate in the same twelve-slot auxiliary pool. |
| `00:CF09` | `24 D1` | `00` | `00:D124` | `00:CF08` | Restricted pass. |
| `00:CF0E` | `07 D1` | `00` | `00:D107` | `00:CF0D` | Normal pass. |
| `80:F921` | `8B F9` | `80` | `80:F98B` | `80:D104` | Weapon ID $0A selects the ordinary wheel. |
| `80:F98C` | `8D 84 07` | encoded | `07:848D` | `80:F98B` | Ordinary Spin Wheel controller. |
| `07:849E` | `A8 84` | `07` | `07:84A8` | `07:848F` | Initialize the weapon. |
| `07:84A0` | `FF 84` | `07` | `07:84FF` | `07:848F` | Run ordinary movement. |
| `07:84A2` | `D3 87` | `07` | `07:87D3` | `07:848F` | Temporarily suspend movement. |
| `07:84A4` | `D3 87` | `07` | `07:87D3` | `07:848F` | Second entry into the same suspension logic. |
| `07:84A6` | `23 88` | `07` | `07:8823` | `07:848F` | Release and finish the weapon. |
| `07:859A` | `37 89` | `07` | `07:8937` | `07:8599` | Integrate and cap vertical speed. |
| `07:85A1` | `5E CD 08` | encoded | `08:CD5E` | `07:85A0` | Terrain resolver. |
| `07:861E` | `D3 88` | `07` | `07:88D3` | `07:861D` | Unconditional coordinate and facing synchronization. |
| `07:8634` | `3C 86` | `07` | `07:863C` | `07:862E` | Start moving. |
| `07:8636` | `63 86` | `07` | `07:8663` | `07:862E` | Roll on the ground. |
| `07:8638` | `AA 86` | `07` | `07:86AA` | `07:862E` | Fall and bounce. |
| `07:863A` | `25 87` | `07` | `07:8725` | `07:862E` | Special horizontal movement. |
| `07:8632` | `D3 88` | `07` | `07:88D3` | `07:8631` | Synchronize after rolling behavior. |
| `07:8735` | `3D 87` | `07` | `07:873D` | `07:872F` | Start the wall phase. |
| `07:8737` | `49 87` | `07` | `07:8749` | `07:872F` | Count down. |
| `07:8739` | `7B 87` | `07` | `07:877B` | `07:872F` | Transition on contact. |
| `07:873B` | `B6 87` | `07` | `07:87B6` | `07:872F` | Final fall. |
| `07:8733` | `D3 88` | `07` | `07:88D3` | `07:8732` | Synchronize after wall behavior. |
| `07:8938` | `8D D9 00` | encoded | `00:D98D` | `07:8937` | Vertical step. |
| `07:8537` | `3F 85` | `07` | `07:853F` | `07:8511` | Startup. |
| `07:8539` | `5A 85` | `07` | `07:855A` | `07:8511` | Landing sequence. |
| `07:853B` | `2C 86` | `07` | `07:862C` | `07:8511` | Roll and bounce. |
| `07:853D` | `2D 87` | `07` | `07:872D` | `07:8511` | Wall movement. |
| `07:8525` | `C0 88` | `07` | `07:88C0` | `07:8524` | Refresh weapon and helper after a band change. |
| `07:855F` | `65 85` | `07` | `07:8565` | `07:855C` | Check initial material. |
| `07:8561` | `99 85` | `07` | `07:8599` | `07:855C` | Move to the floor. |
| `07:8563` | `10 86` | `07` | `07:8610` | `07:855C` | Hold for thirty visits. |
| `07:87E6` | `EA 87` | `07` | `07:87EA` | `07:87D9` | Start impact. |
| `07:87E8` | `FB 87` | `07` | `07:87FB` | `07:87D9` | Step impact. |
| `07:87E3` | `C0 88` | `07` | `07:88C0` | `07:87E2` | Impact band refresh. |
| `07:882C` | `32 88` | `07` | `07:8832` | `07:8829` | Release helper. |
| `07:882E` | `51 88` | `07` | `07:8851` | `07:8829` | Wait for terminal control. |
| `07:8830` | `73 88` | `07` | `07:8873` | `07:8829` | Release weapon. |
| `07:8883` | `67 DB 00` | encoded | `00:DB67` | `07:8882` | Release the weapon separately from the helper. |
| `07:864D` | `FD 88` | `07` | `07:88FD` | `07:864C` | Open the submission gate. |
| `07:86A1` | `0D 89` | `07` | `07:890D` | `07:86A0` | Hide on loss of support. |
| `07:86D5` | `0D 89` | `07` | `07:890D` | `07:86D4` | Hide while falling. |
| `07:86DC` | `1B 89` | `07` | `07:891B` | `07:86DB` | Restart on floor-only impact. |
| `07:88CE` | `1B 89` | `07` | `07:891B` | `07:88CD` | Restart on band change. |
| `07:8769` | `0D 89` | `07` | `07:890D` | `07:8768` | Hide on hop. |
| `2F:A0D2` | `D2 ED 2F` | encoded | `2F:EDD2` | `08:C6A5` | Split word and bank loads for group $46. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D107

Ordinary auxiliary pool pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D107   8   8   REP #$20
80:D109  16   8   LDA #$0B48        ; Start D at the first record, $0B48.
80:D10C  16   8   TCD
80:D10D  16   8   SEP #$30          ; Normalize each visit to byte registers.
80:D10F   8   8   LDA $00
80:D111   8   8   BEQ $80:D116      ; A zero activation byte skips the slot.
80:D113   8   8   JSR $D14D         ; Call the indexed dispatcher. The bridge RTS returns here.
80:D116   8   8   REP #$21
80:D118  16   8   TDC
80:D119  16   8   ADC #$0020        ; Records are $20 bytes apart.
80:D11C  16   8   CMP #$0CC8        ; Stop before $0CC8. Twelve records fit.
80:D11F  16   8   BCC $80:D10C
80:D121  16   8   SEP #$30
80:D123   8   8   RTS
```

### 80:D124

Restricted auxiliary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D124   8   8   REP #$20
80:D126  16   8   LDA #$0B48
80:D129  16   8   TCD
80:D12A  16   8   SEP #$30
80:D12C   8   8   LDA $00
80:D12E   8   8   BEQ $80:D13F      ; Skip inactive records.
80:D130   8   8   BPL $80:D137      ; A positive activation bypasses controller execution.
80:D132   8   8   JSR $D14D         ; Negative activation admits the ordinary dispatcher.
80:D135   8   8   BRA $80:D13F
```

### 80:D137

Restricted resubmission and iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:D137   8   8   LDA $0E
80:D139   8   8   BPL $80:D13F      ; A positive slot with clear submission bit skips this work.
80:D13B   8   8   JSL $00D859       ; Repeat the visibility check on a previously submitted slot.
80:D13F   8   8   REP #$21          ; Advance to the next slot.
80:D141  16   8   TDC
80:D142  16   8   ADC #$0020
80:D145  16   8   CMP #$0CC8
80:D148  16   8   BCC $80:D129
80:D14A  16   8   SEP #$30
80:D14C   8   8   RTS
```

### 80:D14D

Dispatch one active auxiliary record.

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20          ; A is byte width. X is already byte width at both call sites.
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E           ; Clear the previous submission bit before any normal controller work.
80:D153   8   8   LDA $0A
80:D155   8   8   ASL A
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; Class seven selects $F9EA + $0E. Read the word in the current program bank.
```

### 80:FA23

Long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA23   8   8   JSL $018589       ; D names the auxiliary slot. The call enters bank $01 with M8 X8.
80:FA27   8   8   RTS               ; Return to the pool iteration.
```

### 01:8589

Initialize without checking the request or submission gate.

```asm
; Source    M   X   Instruction       Interpretation
01:8589   8   8   LDA $01
01:858B   8   8   BNE $01:859B      ; Any nonzero initialization byte selects the active path.
01:858D   8   8   INC $01           ; Increment zero only once.
01:858F   8   8   STZ $12           ; Select the default submission index.
01:8591   8   8   LDA #$46
01:8593   8   8   STA $16           ; Choose group $46.
01:8595   8   8   LDA #$05
01:8597   8   8   JML $08C690       ; Start selector five. No acknowledgement, clock advance or submission on this visit.
```

### 01:859B

Consume a nonzero pending request.

```asm
; Source    M   X   Instruction       Interpretation
01:859B   8   8   LDA $0B
01:859D   8   8   BEQ $01:85A9      ; A literal zero takes the clock path.
01:859F   8   8   AND #$7F          ; Mask the high bit only after testing for zero. $80 therefore requests selector zero.
01:85A1   8   8   JSL $08C690       ; Initialize the requested selector, preserving M8 X8.
01:85A5   8   8   STZ $0B           ; Clear the request after the call.
01:85A7   8   8   BRA $01:85AD      ; Bypass ordinary clock advancement on a request visit.
```

### 01:85A9

Clock and submission gate.

```asm
; Source    M   X   Instruction       Interpretation
01:85A9   8   8   JSL $08C673       ; Advance the current record if no request is pending.
01:85AD   8   8   LDA $03           ; The two active paths share this gate. A hidden record still consumes requests and advances.
01:85AF   8   8   BNE $01:85B2
01:85B1   8   8   RTL               ; A zero gate returns with the slot still active.
```

### 01:85B2

Submit a visible auxiliary record.

```asm
; Source    M   X   Instruction       Interpretation
01:85B2   8   8   JML $00D859       ; The tail service performs visibility and queue checks. The controller has no independent release path.
```

### 00:DAB1

First-free auxiliary allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DAB1   8   8   REP #$30          ; Widen A and indices.
00:DAB3  16  16   LDX #$0B48
00:DAB6  16  16   LDA $0000,X       ; Test the combined activation and initialization word.
00:DAB9  16  16   BEQ $00:DAFF      ; The common success tail at $00:DAFF returns X16 and sets Z.
00:DABB  16  16   TXA
00:DABC  16  16   CLC
00:DABD  16  16   ADC #$0020
00:DAC0  16  16   TAX
00:DAC1  16  16   CPX #$0CC8        ; The same exclusive bound as both iteration paths.
00:DAC4  16  16   BCC $00:DAB6
00:DAC6  16  16   SEP #$20          ; Failure returns byte one with Z clear and X16.
00:DAC8   8  16   LDA #$01
00:DACA   8  16   RTL
```

### 00:DAFF

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP #$22 narrows A and sets Z, preserving the 16-bit slot address in X.
00:DB01   8  16   RTL
```

### 07:85C1

Attempt a Spin Wheel auxiliary allocation on landing.

```asm
; Source    M   X   Instruction       Interpretation
07:85C1   8  16   JSL $00DAB1       ; $00:DAB1 receives M8 X16 after REP #$10. Success leaves the address in X and sets Z.
```

### 07:85C5

Populate the auxiliary and enter the owner wait.

```asm
; Source    M   X   Instruction       Interpretation
07:85C5   8  16   BNE $07:85FB      ; If no slot is free skip all auxiliary writes and continue the owner transition.
07:85C7   8  16   STX $3E           ; Save the 16-bit slot address at owner +$3E.
07:85C9   8  16   INC $0000,X       ; Set activation one. This skips direct execution during the restricted pool pass.
07:85CC   8  16   LDA #$07
07:85CE   8  16   STA $000A,X       ; Set class seven in the auxiliary directory.
07:85D1   8  16   STZ $000B,X       ; No initial pending request.
07:85D4   8  16   LDA $11
07:85D6   8  16   STA $0011,X       ; Copy the weapon attributes.
07:85D9   8  16   LDA $18
07:85DB   8  16   STA $0018,X       ; Copy the resource offset.
07:85DE   8  16   REP #$20
07:85E0  16  16   LDA $05
07:85E2  16  16   STA $0005,X       ; Copy the integer weapon X.
07:85E5  16  16   LDA $08
07:85E7  16  16   CLC
07:85E8  16  16   ADC #$0008
07:85EB  16  16   STA $0008,X       ; Copy the integer Y plus eight.
07:85EE  16  16   SEP #$20
07:85F0   8  16   STZ $0001,X       ; Clear the initialization flag.
07:85F3   8  16   LDA #$0C
07:85F5   8  16   STA $0002,X       ; The setup writes $0C to +$02 and +$03. This handler reads only the latter.
07:85F8   8  16   STA $0003,X
07:85FB   8  16   SEP #$10          ; Restore byte indices on both success and failure.
07:85FD   8   8   LDA #$50
07:85FF   8   8   JSL $00851E       ; Send the same control request regardless of allocation result.
07:8603   8   8   LDA #$1E
07:8605   8   8   STA $3D           ; Load a thirty-visit countdown on the weapon.
07:8607   8   8   STZ $1C           ; Clear both bytes of vertical velocity.
07:8609   8   8   STZ $1D
07:860B   8   8   LDA #$04
07:860D   8   8   STA $03           ; Enter owner phase four.
07:860F   8   8   RTS
```

### 00:CF03

Choose which auxiliary traversal to run.

```asm
; Source    M   X   Instruction       Interpretation
00:CF03   8   8   LDA $1F25
00:CF06   8   8   BEQ $00:CF0D      ; Zero $1F25 selects normal service. A nonzero value selects restricted service.
00:CF08   8   8   JSR $D124
00:CF0B   8   8   BRA $00:CF10
```

### 00:CF0D

Ordinary auxiliary traversal.

```asm
; Source    M   X   Instruction       Interpretation
00:CF0D   8   8   JSR $D107         ; This low-bank call executes the same physical bytes as $80:D107.
```

### 80:D0FA

Identify the owner through the separate weapon directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D0FA  16   8   SEP #$20          ; A is wide after the normal snapshot, narrow on restricted entry. SEP forces byte A on both paths.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Ordinary Spin Wheel ID $0A doubles to $14 in the player weapon directory.
```

### 80:F98B

Ordinary Spin Wheel bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F98B   8   8   JSL $07848D       ; Enter with D pointing to the weapon, distinct from the dust record.
80:F98F   8   8   RTS
```

### 07:848D

Choose the owner state and run its own script and submission services.

```asm
; Source    M   X   Instruction       Interpretation
07:848D   8   8   LDX $01
07:848F   8   8   JSR ($849E,X)     ; State byte selects a word from a five-entry table.
07:8492   8   8   JSL $08C673       ; The weapon has its own script clock.
07:8496   8   8   JSL $08C9B8
07:849A   8   8   JML $00D859       ; Submit the weapon separately from its dust.
```

### 07:8599

Identify a landing before requesting dust.

```asm
; Source    M   X   Instruction       Interpretation
07:8599   8   8   JSR $8937         ; Integrate and bound vertical velocity. Return M8 X8.
07:859C   8   8   LDA #$01
07:859E   8   8   STA $2F           ; Set the downward probe policy to one.
07:85A0   8   8   JSL $08CD5E       ; Resolve terrain contacts. The probe restores status.
07:85A4   8   8   LDA $2B
07:85A6   8   8   BIT #$04
07:85A8   8   8   BNE $07:85BD      ; Floor bit $04 immediately admits the request.
07:85AA   8   8   LDA $1FAD
07:85AD   8   8   CMP #$0E
07:85AF   8   8   BNE $07:85BC      ; Without floor contact only stage $0E receives another test.
07:85B1   8   8   REP #$20
07:85B3  16   8   LDA $08
07:85B5  16   8   CMP #$00A8
07:85B8  16   8   SEP #$20
07:85BA   8   8   BCS $07:85BD      ; On that stage integer Y of at least $00A8 also admits the request.
07:85BC   8   8   RTS               ; Otherwise skip the allocation and remain in the same phase.
```

### 07:85BD

Prepare the allocation widths.

```asm
; Source    M   X   Instruction       Interpretation
07:85BD   8   8   SEP #$20
07:85BF   8   8   REP #$10          ; Keep byte A and widen both indices.
```

### 07:8610

Synchronize during the landing hold.

```asm
; Source    M   X   Instruction       Interpretation
07:8610   8   8   LDA $09CC
07:8613   8   8   AND #$0F
07:8615   8   8   BNE $07:861D      ; Skip the periodic control request unless the low four bits of $09CC are zero.
07:8617   8   8   LDA #$50
07:8619   8   8   JSL $00851E
07:861D   8   8   JSR $88D3         ; Follow the owner before decrementing the timer.
07:8620   8   8   DEC $3D
07:8622   8   8   BEQ $07:8625      ; Only the thirtieth decrement advances the state.
07:8624   8   8   RTS
```

### 07:8625

End the hold.

```asm
; Source    M   X   Instruction       Interpretation
07:8625   8   8   LDA #$04
07:8627   8   8   STA $02           ; Select movement state four.
07:8629   8   8   STZ $03           ; Clear its substate.
07:862B   8   8   RTS
```

### 07:862C

Run a rolling phase before synchronizing.

```asm
; Source    M   X   Instruction       Interpretation
07:862C   8   8   LDX $03
07:862E   8   8   JSR ($8634,X)     ; Call one of four local phases.
07:8631   8   8   JMP $88D3         ; All paths return through the same synchronization tail.
```

### 07:872D

Run the wall sequence before synchronizing.

```asm
; Source    M   X   Instruction       Interpretation
07:872D   8   8   LDX $03
07:872F   8   8   JSR ($8735,X)     ; Index the four word targets by the even substate.
07:8732   8   8   JMP $88D3         ; All four return through the position helper.
```

### 07:8832

Start owner retirement and directly clear the helper.

```asm
; Source    M   X   Instruction       Interpretation
07:8832   8   8   REP #$30
07:8834  16  16   LDX $3E           ; Use the saved 16-bit slot address.
07:8836  16  16   BEQ $07:883E      ; An unallocated helper is skipped.
07:8838  16  16   STZ $0000,X       ; Clear activation and initialization together.
07:883B  16  16   STZ $0002,X       ; Clear mode and gate together. Other bytes, including +$0E, are retained by this path.
07:883E  16  16   STZ $1A
07:8840  16  16   SEP #$30
07:8842   8   8   LDA #$01
07:8844   8   8   STA $30
07:8846   8   8   LDA #$0A
07:8848   8   8   JSL $08C690       ; The weapon starts selector ten independently.
07:884C   8   8   LDA #$02
07:884E   8   8   STA $02           ; Advance the weapon retirement phase.
07:8850   8   8   RTS
```

### 07:88D3

Synchronize owner coordinates even without checking the saved pointer.

```asm
; Source    M   X   Instruction       Interpretation
07:88D3   8   8   PHP
07:88D4   8   8   REP #$30
07:88D6  16  16   LDX $3E           ; No zero test follows this 16-bit load.
07:88D8  16  16   LDA $05
07:88DA  16  16   STA $0005,X       ; Copy integer X.
07:88DD  16  16   LDA $08
07:88DF  16  16   CLC
07:88E0  16  16   ADC #$000A
07:88E3  16  16   STA $0008,X       ; Copy integer Y plus ten. This is two pixels below the allocation offset.
07:88E6  16  16   SEP #$20
07:88E8   8  16   LDA $1F
07:88EA   8  16   BEQ $07:88F3      ; A zero direction byte takes the bit-set path.
07:88EC   8  16   LDA $0011,X
07:88EF   8  16   AND #$BF          ; Nonzero clears helper attribute bit six.
07:88F1   8  16   BRA $07:88F8
```

### 07:8937

Integrate and limit downward weapon speed.

```asm
; Source    M   X   Instruction       Interpretation
07:8937   8   8   JSL $00D98D       ; Use the shared vertical integration service.
07:893B   8   8   REP #$20
07:893D  16   8   LDA $1C
07:893F  16   8   BPL $07:894B      ; Positive velocity bypasses the cap.
07:8941  16   8   CMP #$FC00
07:8944  16   8   BCS $07:894B      ; Negative velocity below -1024 is raised to -1024 after displacement.
07:8946  16   8   LDA #$FC00
07:8949  16   8   STA $1C
07:894B  16   8   SEP #$20          ; Return byte A.
07:894D   8   8   RTS
```

### 00:CEF1

Run the player weapon pool first when both pools are enabled.

```asm
; Source    M   X   Instruction       Interpretation
00:CEF1   8   8   LDA $1F35
00:CEF4   8   8   BEQ $00:CF10      ; When $1F35 is zero, bypass both weapon and auxiliary traversals.
00:CEF6   8   8   LDA $1F25
00:CEF9   8   8   BEQ $00:CF00      ; A zero $1F25 selects the normal weapon pass. The flag is tested again before the auxiliary pass.
00:CEFB   8   8   JSR $D0C2
00:CEFE   8   8   BRA $00:CF03
```

### 00:CF00

Call the ordinary weapon loop.

```asm
; Source    M   X   Instruction       Interpretation
00:CF00   8   8   JSR $D0A0         ; An ordinary landing can publish a helper before the later $CF0D traversal.
```

### 80:D0F0

Snapshot weapon integer coordinates before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Save X.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; The ledge path uses this Y snapshot. The restricted entry skips these stores.
```

### 07:84A8

Initialize the ordinary weapon and clear its pending link.

```asm
; Source    M   X   Instruction       Interpretation
07:84A8   8   8   LDA #$02
07:84AA   8   8   STA $01           ; Outer state two runs ordinary movement.
07:84AC   8   8   LDA #$FF
07:84AE   8   8   STA $10
07:84B0   8   8   LDA #$02
07:84B2   8   8   STA $18
07:84B4   8   8   LDA #$02
07:84B6   8   8   STA $12
07:84B8   8   8   LDA $09E9
07:84BB   8   8   AND #$70
07:84BD   8   8   ORA #$06
07:84BF   8   8   STA $11           ; Set attributes using player bits $70 and constant six.
07:84C1   8   8   JSL $01892B       ; Adjust initial weapon position.
07:84C5   8   8   LDA #$FF
07:84C7   8   8   STA $1F
07:84C9   8   8   LDA $11
07:84CB   8   8   BIT #$40
07:84CD   8   8   BEQ $07:84D1
07:84CF   8   8   STZ $1F           ; Facing bit $40 selects the zero direction byte.
07:84D1   8   8   LDA #$01
07:84D3   8   8   STA $30
07:84D5   8   8   REP #$20
07:84D7  16   8   LDA #$9F2E
07:84DA  16   8   STA $31
07:84DC  16   8   LDA #$B754
07:84DF  16   8   STA $20           ; Install the terrain descriptor $06:B754.
07:84E1  16   8   LDA #$0400
07:84E4  16   8   STA $37           ; The signed speed word starts at $0400. Its high byte selects a speed band.
07:84E6  16   8   STZ $3E           ; A word clear sets the auxiliary pointer to zero before any allocation attempt.
07:84E8  16   8   SEP #$20
07:84EA   8   8   STZ $3A           ; Clear the saved movement state and phase.
07:84EC   8   8   STZ $3B
07:84EE   8   8   LDA #$46
07:84F0   8   8   STA $16
07:84F2   8   8   LDA #$00
07:84F4   8   8   JSL $08C690       ; Initialize the weapon script separately from the auxiliary.
07:84F8   8   8   LDA $17
07:84FA   8   8   ORA #$80
07:84FC   8   8   STA $17
07:84FE   8   8   RTS
```

### 07:84FF

Dispatch movement and notice a change of speed band.

```asm
; Source    M   X   Instruction       Interpretation
07:84FF   8   8   JSL $00D813
07:8503   8   8   BCS $07:8528      ; An offscreen result skips movement and schedules retirement.
07:8505   8   8   LDA $38
07:8507   8   8   STA $39           ; Save the old speed high byte.
07:8509   8   8   LDA $3B
07:850B   8   8   STA $03           ; Restore the retained substate.
07:850D   8   8   LDX $3A
07:850F   8   8   STX $02           ; Restore the retained movement state.
07:8511   8   8   JSR ($8537,X)     ; Call the movement routine with a byte offset into four words.
07:8514   8   8   LDA $02
07:8516   8   8   STA $3A           ; Save its state and phase again.
07:8518   8   8   LDA $03
07:851A   8   8   STA $3B
07:851C   8   8   STZ $02           ; Clear the transient movement byte.
07:851E   8   8   LDA $38
07:8520   8   8   CMP $39
07:8522   8   8   BEQ $07:8527      ; Skip the common refresh if the high byte did not change.
07:8524   8   8   JSR $88C0         ; This late refresh can supersede a gate write made inside the phase.
07:8527   8   8   RTS
```

### 07:8528

Select retirement on range failure.

```asm
; Source    M   X   Instruction       Interpretation
07:8528   8   8   LDA #$FF
07:852A   8   8   STA $37           ; Make the speed word negative.
07:852C   8   8   STA $38
07:852E   8   8   LDA #$08
07:8530   8   8   STA $01           ; Set outer state eight with phase zero. The next dispatch can clear the helper.
07:8532   8   8   STZ $02
07:8534   8   8   STZ $03
07:8536   8   8   RTS
```

### 07:853F

Start the weapon.

```asm
; Source    M   X   Instruction       Interpretation
07:853F   8   8   LDX $03
07:8541   8   8   BNE $07:854E      ; A nonzero phase waits for a script flag.
07:8543   8   8   LDA #$4D
07:8545   8   8   JSL $00851E
07:8549   8   8   STZ $30
07:854B   8   8   INC $03           ; Increment the startup phase.
07:854D   8   8   RTS
```

### 07:854E

Wait for the startup flag.

```asm
; Source    M   X   Instruction       Interpretation
07:854E   8   8   LDA $0F
07:8550   8   8   BMI $07:8553      ; A negative control byte starts deployment.
07:8552   8   8   RTS
```

### 07:8553

Begin deployment.

```asm
; Source    M   X   Instruction       Interpretation
07:8553   8   8   LDA #$02
07:8555   8   8   STA $02           ; Select state two with substate zero.
07:8557   8   8   STZ $03
07:8559   8   8   RTS
```

### 07:855A

Dispatch the three landing phases.

```asm
; Source    M   X   Instruction       Interpretation
07:855A   8   8   LDX $03
07:855C   8   8   JMP ($855F,X)     ; Raw offsets zero, two and four.
```

### 07:8565

Reject the initial material before any auxiliary exists.

```asm
; Source    M   X   Instruction       Interpretation
07:8565   8   8   SEP #$20
07:8567   8   8   STZ $29
07:8569   8   8   STZ $2A
07:856B   8   8   JSL $08CB5C       ; Query the current point with zero probe displacement.
07:856F   8   8   CMP #$33
07:8571   8   8   BCC $07:857E      ; Values below $33 proceed.
07:8573   8   8   LDA #$FF
07:8575   8   8   STA $38           ; Otherwise set the negative speed high byte for retirement.
07:8577   8   8   LDA #$08
07:8579   8   8   STA $01
07:857B   8   8   STZ $02
07:857D   8   8   RTS
```

### 07:857E

Prepare the first drop.

```asm
; Source    M   X   Instruction       Interpretation
07:857E   8   8   REP #$20
07:8580  16   8   STZ $1A           ; Zero both velocity words.
07:8582  16   8   STZ $1C
07:8584  16   8   SEP #$20
07:8586   8   8   LDA #$40
07:8588   8   8   STA $1E           ; Set the gravity byte to 64.
07:858A   8   8   LDA #$0A
07:858C   8   8   STA $3D
07:858E   8   8   LDA #$01
07:8590   8   8   JSL $08C690       ; Select weapon script one.
07:8594   8   8   LDA #$02
07:8596   8   8   STA $03           ; Choose the landing probe on the next movement visit.
07:8598   8   8   RTS
```

### 07:863C

Begin rolling and open the gate.

```asm
; Source    M   X   Instruction       Interpretation
07:863C   8   8   REP #$20
07:863E  16   8   STZ $1A
07:8640  16   8   SEP #$20
07:8642   8   8   LDA #$4E
07:8644   8   8   JSL $00851E
07:8648   8   8   LDA #$40
07:864A   8   8   STA $1E
07:864C   8   8   JSR $88FD         ; Show the dust if allocated.
07:864F   8   8   LDA $1FAD
07:8652   8   8   CMP #$0E
07:8654   8   8   BEQ $07:865A      ; Stage $0E selects the special horizontal branch. Other stages select phase two.
07:8656   8   8   LDA #$02
07:8658   8   8   BRA $07:8660
```

### 07:865A

Choose horizontal-only movement on stage $0E.

```asm
; Source    M   X   Instruction       Interpretation
07:865A   8   8   STZ $1C           ; Zero both bytes of vertical speed.
07:865C   8   8   STZ $1D
07:865E   8   8   LDA #$06
07:8660   8   8   STA $03           ; Shared phase store.
07:8662   8   8   RTS
```

### 07:8663

Update the supported wheel.

```asm
; Source    M   X   Instruction       Interpretation
07:8663   8   8   STZ $30
07:8665   8   8   LDA $38
07:8667   8   8   BMI $07:86A3      ; Negative speed selects the wall state.
07:8669   8   8   JSR $88A1         ; Adjust the speed by the slope class.
07:866C   8   8   JSR $8887
07:866F   8   8   JSR $8937
07:8672   8   8   STZ $2F           ; Use the extended floor probe.
07:8674   8   8   JSL $08CD5E
07:8678   8   8   LDA $2B
07:867A   8   8   BIT #$03
07:867C   8   8   BNE $07:86A3      ; Either side flag selects the wall state.
07:867E   8   8   BIT #$04
07:8680   8   8   BEQ $07:8687      ; Losing support hides the dust on the ledge path.
07:8682   8   8   STZ $1C           ; With floor contact stop vertical motion.
07:8684   8   8   STZ $1D
07:8686   8   8   RTS
```

### 07:8687

Lose support and suppress submission.

```asm
; Source    M   X   Instruction       Interpretation
07:8687   8   8   REP #$20
07:8689  16   8   LDA $24           ; Subtract current integer Y from the saved pre-step value.
07:868B  16   8   SEC
07:868C  16   8   SBC $08
07:868E  16   8   XBA
07:868F  16   8   AND #$FF00
07:8692  16   8   STA $1C           ; Use the low byte of that difference as the new high velocity byte.
07:8694  16   8   SEP #$20
07:8696   8   8   LDA #$50
07:8698   8   8   JSL $00851E
07:869C   8   8   LDA #$04
07:869E   8   8   STA $03           ; Select phase four.
07:86A0   8   8   JMP $890D         ; Clear the gate. A later speed-band change can set it again.
```

### 07:86A3

Change from rolling to wall movement.

```asm
; Source    M   X   Instruction       Interpretation
07:86A3   8   8   LDA #$06
07:86A5   8   8   STA $02           ; Set movement state six and clear its phase.
07:86A7   8   8   STZ $03
07:86A9   8   8   RTS
```

### 07:86AA

During free fall, test the floor before the walls.

```asm
; Source    M   X   Instruction       Interpretation
07:86AA   8   8   STZ $30
07:86AC   8   8   LDA $38
07:86AE   8   8   BMI $07:871B      ; Negative speed takes the wall transition.
07:86B0   8   8   JSR $8887
07:86B3   8   8   JSR $8937
07:86B6   8   8   LDA #$01
07:86B8   8   8   STA $2F
07:86BA   8   8   JSL $08CD5E
07:86BE   8   8   LDA $2B
07:86C0   8   8   BIT #$04
07:86C2   8   8   BNE $07:86D7      ; Test combined contacts separately on a floor hit.
07:86C4   8   8   BIT #$03
07:86C6   8   8   BNE $07:86FC      ; A wall alone reverses direction.
07:86C8   8   8   REP #$20
07:86CA  16   8   LDA $37
07:86CC  16   8   SEC
07:86CD  16   8   SBC #$0004
07:86D0  16   8   STA $37           ; Without either contact reduce the word by four.
07:86D2  16   8   SEP #$20
07:86D4   8   8   JMP $890D         ; Hide the dust pending any later band refresh.
```

### 07:86D7

Request the current band again on a floor-only impact.

```asm
; Source    M   X   Instruction       Interpretation
07:86D7   8   8   BIT #$03
07:86D9   8   8   BNE $07:871B      ; Simultaneous wall contact selects the wall transition.
07:86DB   8   8   JSR $891B         ; This call is independent of a speed change, so the same selector can restart.
07:86DE   8   8   REP #$20
07:86E0  16   8   LDA $1C
07:86E2  16   8   EOR #$FFFF
07:86E5  16   8   INC A
07:86E6  16   8   LSR A
07:86E7  16   8   STA $1C           ; Store the logically halved negated vertical speed.
07:86E9  16   8   CMP #$0600
07:86EC  16   8   SEP #$20
07:86EE   8   8   BCC $07:86F7      ; Below $0600 return to rolling.
07:86F0   8   8   LDA $2E
07:86F2   8   8   CMP #$33
07:86F4   8   8   BCC $07:86F7      ; Also return to rolling on material below $33.
07:86F6   8   8   RTS
```

### 07:86F7

Resume rolling.

```asm
; Source    M   X   Instruction       Interpretation
07:86F7   8   8   LDA #$02
07:86F9   8   8   STA $03           ; Select phase two.
07:86FB   8   8   RTS
```

### 07:86FC

Reverse at an isolated wall.

```asm
; Source    M   X   Instruction       Interpretation
07:86FC   8   8   LDA $1F
07:86FE   8   8   EOR #$FF
07:8700   8   8   STA $1F           ; Complement the direction byte.
07:8702   8   8   LDA #$40
07:8704   8   8   TRB $11
07:8706   8   8   LDA $1F
07:8708   8   8   BNE $07:870E
07:870A   8   8   LDA #$40
07:870C   8   8   TSB $11           ; Match bit six to the new direction.
07:870E   8   8   REP #$20
07:8710  16   8   LDA $37
07:8712  16   8   SEC
07:8713  16   8   SBC #$0010
07:8716  16   8   STA $37           ; Subtract 16 from the speed word.
07:8718  16   8   SEP #$20
07:871A   8   8   RTS
```

### 07:871B

Show the helper and enter the wall sequence.

```asm
; Source    M   X   Instruction       Interpretation
07:871B   8   8   JSR $88FD         ; A missing link is checked by the gate helper.
07:871E   8   8   LDA #$06
07:8720   8   8   STA $02           ; Set movement state six.
07:8722   8   8   STZ $03
07:8724   8   8   RTS
```

### 07:8725

Move horizontally on the special floor.

```asm
; Source    M   X   Instruction       Interpretation
07:8725   8   8   JSR $8887
07:8728   8   8   JSL $00D9AF       ; Integrate the stored velocity without acceleration.
07:872C   8   8   RTS
```

### 07:873D

Show dust during the wall wait.

```asm
; Source    M   X   Instruction       Interpretation
07:873D   8   8   JSR $88FD         ; Enable submission without posting a selector.
07:8740   8   8   LDA #$1E
07:8742   8   8   STA $3D           ; Set thirty visits.
07:8744   8   8   LDA #$02
07:8746   8   8   STA $03
07:8748   8   8   RTS
```

### 07:8749

Count down on a wall.

```asm
; Source    M   X   Instruction       Interpretation
07:8749   8   8   STZ $30
07:874B   8   8   LDA $38
07:874D   8   8   BMI $07:8770      ; Negative speed takes the retirement route.
07:874F   8   8   DEC $3D
07:8751   8   8   BEQ $07:8760      ; Only the terminal decrement skips subtraction.
07:8753   8   8   REP #$20
07:8755  16   8   LDA $37
07:8757  16   8   SEC
07:8758  16   8   SBC #$0008
07:875B  16   8   STA $37           ; Reduce the speed by eight.
07:875D  16   8   SEP #$20
07:875F   8   8   RTS
```

### 07:8760

Leave the wall wait.

```asm
; Source    M   X   Instruction       Interpretation
07:8760   8   8   REP #$20
07:8762  16   8   LDA $37
07:8764  16   8   STA $1C           ; Copy speed to vertical velocity.
07:8766  16   8   SEP #$20
07:8768   8   8   JSR $890D         ; Hide the dust.
07:876B   8   8   LDA #$04
07:876D   8   8   STA $03           ; Select phase four.
07:876F   8   8   RTS
```

### 07:8770

Schedule retirement on depleted speed.

```asm
; Source    M   X   Instruction       Interpretation
07:8770   8   8   SEP #$20
07:8772   8   8   LDA #$08
07:8774   8   8   STA $01           ; State eight will test the speed sign.
07:8776   8   8   STZ $02
07:8778   8   8   STZ $03
07:877A   8   8   RTS
```

### 07:877B

Track wall contact during vertical motion.

```asm
; Source    M   X   Instruction       Interpretation
07:877B   8   8   STZ $30
07:877D   8   8   LDA $38
07:877F   8   8   BMI $07:87A2      ; Negative speed selects a final fall.
07:8781   8   8   JSR $8937
07:8784   8   8   REP #$20
07:8786  16   8   LDA $1C
07:8788  16   8   STA $37           ; Replace the speed word with vertical velocity.
07:878A  16   8   SEP #$20
07:878C   8   8   LDA #$01
07:878E   8   8   STA $2F
07:8790   8   8   JSL $08CD5E
07:8794   8   8   LDA $2B
07:8796   8   8   BIT #$03
07:8798   8   8   BEQ $07:879B      ; Return to rolling when neither side is blocked.
07:879A   8   8   RTS
```

### 07:879B

Set movement state four.

```asm
; Source    M   X   Instruction       Interpretation
07:879B   8   8   LDA #$04
07:879D   8   8   STA $02           ; Restart rolling at phase zero.
07:879F   8   8   STZ $03
07:87A1   8   8   RTS
```

### 07:87A2

Prepare the final fall.

```asm
; Source    M   X   Instruction       Interpretation
07:87A2   8   8   STZ $1A
07:87A4   8   8   STZ $1B
07:87A6   8   8   LDA #$06          ; Select phase six after clearing horizontal velocity.
07:87A8   8   8   STA $03
07:87AA   8   8   JMP $890D         ; Suppress submission.
```

### 07:87B6

Wait for the floor in the final fall.

```asm
; Source    M   X   Instruction       Interpretation
07:87B6   8   8   STZ $30
07:87B8   8   8   JSR $8937
07:87BB   8   8   LDA #$01
07:87BD   8   8   STA $2F
07:87BF   8   8   JSL $08CD5E
07:87C3   8   8   LDA $2B
07:87C5   8   8   BIT #$04
07:87C7   8   8   BNE $07:87CA      ; Floor bit four selects retirement.
07:87C9   8   8   RTS
```

### 07:87CA

Request outer state eight.

```asm
; Source    M   X   Instruction       Interpretation
07:87CA   8   8   LDA #$08
07:87CC   8   8   STA $01           ; Clear both phase bytes after scheduling the change.
07:87CE   8   8   STZ $02
07:87D0   8   8   STZ $03
07:87D2   8   8   RTS
```

### 07:87D3

Use the same speed-band refresh in a temporary impact state.

```asm
; Source    M   X   Instruction       Interpretation
07:87D3   8   8   LDA $38
07:87D5   8   8   STA $39           ; Save the previous band.
07:87D7   8   8   LDX $02
07:87D9   8   8   JSR ($87E6,X)     ; Call impact setup or countdown.
07:87DC   8   8   LDA $38
07:87DE   8   8   CMP $39
07:87E0   8   8   BEQ $07:87E5
07:87E2   8   8   JSR $88C0         ; A changed band can post dust even during impact.
07:87E5   8   8   RTS
```

### 07:87EA

Set up impact recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:87EA   8   8   LDA #$01
07:87EC   8   8   STA $30
07:87EE   8   8   STZ $1C
07:87F0   8   8   STZ $1D
07:87F2   8   8   LDA #$0A
07:87F4   8   8   STA $3C           ; Set a ten-visit countdown and select phase two.
07:87F6   8   8   LDA #$02
07:87F8   8   8   STA $02
07:87FA   8   8   RTS
```

### 07:87FB

Reduce speed before counting impact recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:87FB   8   8   REP #$20
07:87FD  16   8   LDA $37
07:87FF  16   8   SEC
07:8800  16   8   SBC #$0008
07:8803  16   8   STA $37           ; Subtract eight per visit.
07:8805  16   8   SEP #$20
07:8807   8   8   BPL $07:8810      ; Test the preceding word result. Negative selects state eight.
07:8809   8   8   LDA #$08
07:880B   8   8   STA $01
07:880D   8   8   STZ $02
07:880F   8   8   RTS
```

### 07:8810

End recovery after ten decrements.

```asm
; Source    M   X   Instruction       Interpretation
07:8810   8   8   LDA #$01
07:8812   8   8   STA $30
07:8814   8   8   DEC $3C
07:8816   8   8   BNE $07:8822      ; Wait until the countdown expires.
07:8818   8   8   STZ $30
07:881A   8   8   LDA #$0A
07:881C   8   8   STA $3C
07:881E   8   8   LDA #$02
07:8820   8   8   STA $01           ; Return to outer state two.
07:8822   8   8   RTS
```

### 07:8823

Enter cleanup only for a negative band.

```asm
; Source    M   X   Instruction       Interpretation
07:8823   8   8   LDA $38
07:8825   8   8   BPL $07:87D3      ; A nonnegative band diverts into impact logic.
07:8827   8   8   LDX $02
07:8829   8   8   JMP ($882C,X)     ; A negative band uses the retirement phase directory.
```

### 07:8851

Finish the owner after helper release.

```asm
; Source    M   X   Instruction       Interpretation
07:8851   8   8   LDA $0F
07:8853   8   8   BMI $07:8873      ; A negative control ends the weapon.
07:8855   8   8   JSR $8937
07:8858   8   8   STZ $29
07:885A   8   8   STZ $2A
07:885C   8   8   JSL $08CB5C
07:8860   8   8   CMP #$33
07:8862   8   8   BCS $07:886E      ; Material at or above $33 cancels vertical speed.
07:8864   8   8   JSL $08CD5E
07:8868   8   8   LDA $2B
07:886A   8   8   BIT #$04
07:886C   8   8   BEQ $07:8872      ; Otherwise check floor contact.
07:886E   8   8   STZ $1C
07:8870   8   8   STZ $1D
07:8872   8   8   RTS
```

### 07:8873

Remove the weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
07:8873   8   8   LDA $0A0D
07:8876   8   8   BEQ $07:887C      ; Avoid decrementing a zero player count.
07:8878   8   8   DEC A
07:8879   8   8   STA $0A0D
07:887C   8   8   LDA #$01
07:887E   8   8   STA $30
07:8880   8   8   SEP #$30
07:8882   8   8   JSL $00DB67       ; Clear the weapon through the shared slot release.
07:8886   8   8   RTS
```

### 07:8887

Apply nonnegative direction.

```asm
; Source    M   X   Instruction       Interpretation
07:8887   8   8   REP #$20
07:8889  16   8   LDA $1F
07:888B  16   8   AND #$00FF
07:888E  16   8   BNE $07:8896      ; Nonzero direction negates the speed.
07:8890  16   8   LDA $37
07:8892  16   8   STA $1A
07:8894  16   8   BRA $07:889E
```

### 07:8896

Apply opposite direction.

```asm
; Source    M   X   Instruction       Interpretation
07:8896  16   8   LDA $37
07:8898  16   8   EOR #$FFFF
07:889B  16   8   INC A
07:889C  16   8   STA $1A           ; Store the negated word and normalize widths.
07:889E  16   8   SEP #$30
07:88A0   8   8   RTS
```

### 07:88A1

Adjust speed using the slope class.

```asm
; Source    M   X   Instruction       Interpretation
07:88A1   8   8   SEP #$30
07:88A3   8   8   JSL $08D71C
07:88A7   8   8   ASL A             ; Double the class to index the signed words at $06:B75E.
07:88A8   8   8   TAX
07:88A9   8   8   REP #$20
07:88AB  16   8   LDA $37
07:88AD  16   8   STA $0000
07:88B0  16   8   CLC
07:88B1  16   8   ADC $B75E,X
07:88B4  16   8   BMI $07:88BB
07:88B6  16   8   CMP #$0400
07:88B9  16   8   BCS $07:88BD      ; Values at or above $0400 preserve the old speed. A negative result is stored.
07:88BB  16   8   STA $37
07:88BD  16   8   SEP #$20
07:88BF   8   8   RTS
```

### 07:88C0

Refresh both selectors for a changed speed band.

```asm
; Source    M   X   Instruction       Interpretation
07:88C0   8   8   SEP #$30
07:88C2   8   8   LDX $38
07:88C4   8   8   BMI $07:88D0      ; Skip both writes for a negative high byte.
07:88C6   8   8   LDA $B76A,X       ; The ordinary weapon uses $06:B76A.
07:88C9   8   8   JSL $08C690
07:88CD   8   8   JSR $891B         ; The auxiliary uses a separate table and is shown if present.
07:88D0   8   8   SEP #$30
07:88D2   8   8   RTS
```

### 07:88F3

Finish the coordinate and facing sync.

```asm
; Source    M   X   Instruction       Interpretation
07:88F3   8  16   LDA $0011,X
07:88F6   8  16   ORA #$40          ; Set bit six on the zero-direction path.
07:88F8   8  16   STA $0011,X       ; Merge both branches and store the attribute.
07:88FB   8  16   PLP               ; Restore status.
```

### 07:88FC

Return from synchronization.

```asm
; Source    M   X   Instruction       Interpretation
07:88FC   8   8   RTS               ; Both movement tails entered with byte widths.
```

### 07:88FD

Enable without restarting.

```asm
; Source    M   X   Instruction       Interpretation
07:88FD   8   8   PHP
07:88FE   8   8   SEP #$20
07:8900   8   8   REP #$10
07:8902   8  16   LDX $3E
07:8904   8  16   BEQ $07:890B      ; Skip a missing pointer.
07:8906   8  16   LDA #$01
07:8908   8  16   STA $0003,X       ; Set the gate to one.
07:890B   8  16   PLP
```

### 07:890C

Return from enable.

```asm
; Source    M   X   Instruction       Interpretation
07:890C   8   8   RTS               ; Status restored to M8 X8.
```

### 07:890D

Disable without stopping the clock.

```asm
; Source    M   X   Instruction       Interpretation
07:890D   8   8   PHP
07:890E   8   8   SEP #$20
07:8910   8   8   REP #$10
07:8912   8  16   LDX $3E
07:8914   8  16   BEQ $07:8919      ; Skip a missing pointer.
07:8916   8  16   STZ $0003,X       ; Clear the gate only.
07:8919   8  16   PLP
```

### 07:891A

Return from disable.

```asm
; Source    M   X   Instruction       Interpretation
07:891A   8   8   RTS               ; Status restored to M8 X8.
```

### 07:891B

Post a selector and enable submission.

```asm
; Source    M   X   Instruction       Interpretation
07:891B   8   8   PHP
07:891C   8   8   SEP #$20
07:891E   8   8   REP #$10
07:8920   8  16   LDX $3E
07:8922   8  16   BEQ $07:8935      ; Skip a missing pointer.
07:8924   8  16   LDA #$00
07:8926   8  16   XBA               ; Clear the hidden high accumulator byte before transferring to word Y.
07:8927   8  16   LDA $38
07:8929   8  16   TAY
07:892A   8  16   LDA $B772,Y       ; Index by the speed high byte. For bands zero to four the requests are 7, 7, 6, 6 and 5.
07:892D   8  16   STA $000B,X       ; A repeated nonzero value also requests a restart.
07:8930   8  16   LDA #$01
07:8932   8  16   STA $0003,X       ; Enable submission on the same visit.
07:8935   8  16   PLP
```

### 07:8936

Return after posting.

```asm
; Source    M   X   Instruction       Interpretation
07:8936   8   8   RTS               ; Status restored to M8 X8.
```

### 08:C6A5

Resolve the group pointer after the helper triples +$16.

```asm
; Source    M   X   Instruction       Interpretation
08:C6A5  16  16   LDA $2FA000,X     ; For $46, index $D2 selects the low word at $2F:A0D2.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the bank at $2F:A0D4.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
```

### 08:C6C1

Store the selected control record.

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; M16 X16 on selection. Clock entry has M16 X8. The following SEP normalizes both.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Replace the duration.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-actor-scrambler.md`
- `docs/parity/native-code/x2/x2-actor-sole-solar.md`
- `docs/parity/native-code/x2/x2-spin-wheel.md`
- `docs/parity/native-code/x2/x2-actor-mecha-arm.md`
- `XSharp/Engine/Entities/Weapons/X2SpinWheelWeapon.cs`
- `XSharpShared/Engine/Players/X2/X2SpinWheelControl.cs`
- `XSharpShared/Engine/Players/X2/X2SpinWheelDustControl.cs`
- `XSharp/Engine/Entities/Effects/X2SpinWheelDust.cs`
- `XSharp.Tests/X2SpinWheelTests.cs`
- `docs/parity/x2-spin-wheel/README.md`

## Open questions

- Two static differences deserve tests. First, the native gate starts at $0C and stays nonzero on an uninterrupted hold. X2SpinWheelControl.Begin sets GroundEffectVisible false. Fall never enables it on ordinary landing or during the hold. UpdateDust copies that flag. LandingSpawnsDustAtEightPixelsAndThenFollowsAtTenForThirtyUpdates checks the offsets and visibility after rolling starts. Check visibility on hold visits one through thirty as well.
- Second, the floor-only bounce at $07:86DB posts a fresh request even if the speed band stayed constant. The equivalent Roll branch sets visibility but Step posts a request only when the band changes. Compare the next script address and countdown with a partially elapsed selector. The ROM group $46 directory at $2F:EDD2 resolves selectors 5, 6 and 7 to five-record loops of 5, 10 and 15 advances respectively. The managed dust controller restarts correctly when explicitly requested.
- The host guards a missing dust target. In the ROM, exhaustion can leave owner +$3E zero at the unconditional sync, giving low WRAM destinations $0005, $0008 and $0011. Whether the writes survive later scratch use is unresolved. The host also passes the default false specialFloor argument despite the separate stage $0E branch.
- Pool IDs are local. The $07 allocated at $07:8BC1 uses the $0D18 pool. Projectile $07 and player weapon $07 have different directories. Static code and host tests were read only. HunterBaseStudio exposes the same USA runtime catalog. No live timing, visibility, pool-pressure outcome or Studio execution was verified.
- The unreferenced span $07:87AD through $07:87B5 was excluded. No incoming edge was established from these owner phases.
