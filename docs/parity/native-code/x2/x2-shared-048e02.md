# X2 — Pararoid S-38 delayed contact pieces, facing and range checks

X2 USA, $04:8E02 at headerless file offset $020E02. The two late limbs each run two player-contact calls with the earlier chassis sample. The upper receiver uses one contact and one weapon call. A new direction propagates in the current update even when coordinates lag. The second deployment also separates allocation from the first accepted range check.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$11 | 1 | Current facing bit $40, plus local bits on each child. | `04:8611`, `04:8623`, `04:8BB5`, `04:8E57`, `04:8F17` |
| Chassis direct page | +$37 | 2 | Current and previous pose on the chassis. | `04:8B43`, `04:8B45`, `04:8B47` |
| Component direct page | +$37 | 1 | Bypass when nonzero on a component. | `04:914E` |
| Chassis indexed by X | +$39 | 1 | Chassis release byte tested through the owner pointer. | `04:8BB7`, `04:8DFB`, `04:8E59`, `04:8EBB`, `04:8F19` |
| Actor direct page | +$0E | 1 | Zero outside bounds, $81 on acceptance. | `00:D87B`, `00:D882` |
| Low WRAM | $09DD | 2 | Integer player X. | `04:8616`, `04:8627` |
| Low WRAM | $1E60 | 2 | Integer camera Y. | `00:D86D` |
| WRAM bank $7F | $CD90 | 1 | XY cursor. Upper takes cursor minus four and both late contact pieces take cursor minus eight. | `04:8B92`, `04:8E34`, `04:8EF4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8E03` | `52 D7 08` | encoded | `08:D752` | `04:8E02` | Outer contact. |
| `04:8E07` | `4E 91 04` | encoded | `04:914E` | `04:8E06` | Visibility. |
| `04:8E12` | `22 DA 00` | encoded | `00:DA22` | `04:8E11` | Initialize. |
| `04:8E31` | `90 C6 08` | encoded | `08:C690` | `04:8E30` | Initial pose. |
| `04:8E61` | `52 D7 08` | encoded | `08:D752` | `04:8E60` | Inner contact. |
| `04:8E6A` | `73 C6 08` | encoded | `08:C673` | `04:8E69` | Advance. |
| `04:8E18` | `11 C4` | `06` | `06:C411` | `04:8E17` | (+22,+6), radii (7,9). |
| `04:8E0B` | `11 8E` | `04` | `04:8E11` | `04:8DF4` | Initialize. |
| `04:8E0D` | `34 8E` | `04` | `04:8E34` | `04:8DF4` | Attached. |
| `04:8EC3` | `52 D7 08` | encoded | `08:D752` | `04:8EC2` | Outer contact. |
| `04:8EC7` | `4E 91 04` | encoded | `04:914E` | `04:8EC6` | Visibility. |
| `04:8ED2` | `22 DA 00` | encoded | `00:DA22` | `04:8ED1` | Initialize. |
| `04:8EF1` | `90 C6 08` | encoded | `08:C690` | `04:8EF0` | Initial pose. |
| `04:8F21` | `52 D7 08` | encoded | `08:D752` | `04:8F20` | Inner contact. |
| `04:8F2A` | `73 C6 08` | encoded | `08:C673` | `04:8F29` | Advance. |
| `04:8ED8` | `07 C4` | `06` | `06:C407` | `04:8ED7` | (-5,+14), radii (21,25). |
| `04:8ECB` | `D1 8E` | `04` | `04:8ED1` | `04:8EB4` | Initialize. |
| `04:8ECD` | `F4 8E` | `04` | `04:8EF4` | `04:8EB4` | Attached. |
| `04:8649` | `42 CB 08` | encoded | `08:CB42` | `04:8648` | Action selection. |
| `04:8B65` | `4E 91 04` | encoded | `04:914E` | `04:8B64` | Upper display gate. |
| `04:8B8F` | `90 C6 08` | encoded | `08:C690` | `04:8B8E` | Upper initial pose. |
| `04:8BBF` | `52 D7 08` | encoded | `08:D752` | `04:8BBE` | Upper contact. |
| `04:8BC3` | `9A D7 08` | encoded | `08:D79A` | `04:8BC2` | Upper weapon scan. |
| `04:915A` | `59 D8 00` | encoded | `00:D859` | `04:9159` | Common range check. |
| `04:8B76` | `FD C3` | `06` | `06:C3FD` | `04:8B75` | Upper interaction record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8607

Choose the next action at D=$0D58. DBR=$06.

```asm
; Source    M   X   Instruction       Interpretation
04:8607   8   8   LDA #$02
04:8609   8   8   STA $03
04:860B   8   8   STZ $12
04:860D   8   8   STZ $19
04:860F   8   8   LDA #$40
04:8611   8   8   TRB $11           ; Clear the horizontal bit and retain $40 in X.
04:8613   8   8   TAX
04:8614   8   8   REP #$20
04:8616  16   8   LDA $09DD
04:8619  16   8   SEC
04:861A  16   8   SBC $05           ; Signed 16-bit player X minus chassis X.
04:861C  16   8   SEP #$20
04:861E   8   8   BPL $04:8622      ; SEP preserves N. Equal goes to the right-facing path.
04:8620   8   8   LDX #$00          ; Player one pixel to the left clears the X contribution.
04:8622   8   8   TXA
04:8623   8   8   TSB $11           ; Apply horizontal bit to the owner.
04:8625   8   8   REP #$20
04:8627  16   8   LDA $09DD
04:862A  16   8   SEC
04:862B  16   8   SBC $05
04:862D  16   8   BPL $04:8633
04:862F  16   8   EOR #$FFFF
04:8632  16   8   INC A
04:8633  16   8   LDX #$00
04:8635  16   8   CMP #$0030        ; The two facing controls use the closest range.
04:8638  16   8   BMI $04:8643
04:863A  16   8   LDX #$08
04:863C  16   8   CMP #$0068        ; The other rows begin at absolute distances 48 and 104.
04:863F  16   8   BMI $04:8643
04:8641  16   8   LDX #$10
04:8643  16   8   SEP #$20
04:8645   8   8   STX $0000
04:8648   8   8   JSL $08CB42
04:864C   8   8   AND #$07          ; Pick one of eight entries.
04:864E   8   8   CLC
04:864F   8   8   ADC $0000
04:8652   8   8   TAX
04:8653   8   8   LDA $C3D2,X
04:8656   8   8   TAX
04:8657   8   8   STX $35
04:8659   8   8   LDA $C3EA,X
04:865C   8   8   STA $03           ; Both controls chose action four.
04:865E   8   8   STZ $36
04:8660   8   8   STZ $27
04:8662   8   8   RTS
```

### 04:8B42

Record both pose bytes on the chassis.

```asm
; Source    M   X   Instruction       Interpretation
04:8B42   8   8   PHX
04:8B43   8   8   LDX $37
04:8B45   8   8   STX $38           ; Publish the previous pose for this change.
04:8B47   8   8   STA $37           ; Publish the new pose.
04:8B49   8   8   PLX
04:8B4A   8   8   RTS
```

### 04:8B5F

Subtype zero at $0D98.

```asm
; Source    M   X   Instruction       Interpretation
04:8B5F   8   8   LDX $01
04:8B61   8   8   JSR ($8B69,X)
04:8B64   8   8   JSL $04914E       ; Apply the display gate after the selected action.
04:8B68   8   8   RTS
```

### 04:8B6F

Initialize the upper weapon receiver and follow history one sample back.

```asm
; Source    M   X   Instruction       Interpretation
04:8B6F   8   8   JSL $00DA22
04:8B73   8   8   REP #$20
04:8B75  16   8   LDA #$C3FD        ; Upper descriptor (-5,-28) with radii (16,8).
04:8B78  16   8   STA $20
04:8B7A  16   8   SEP #$20
04:8B7C   8   8   LDA #$FF
04:8B7E   8   8   STA $27
04:8B80   8   8   LDA #$02
04:8B82   8   8   STA $26
04:8B84   8   8   STZ $28           ; Zero selects ordinary shot reflection.
04:8B86   8   8   STZ $37
04:8B88   8   8   LDA #$04
04:8B8A   8   8   STA $12
04:8B8C   8   8   LDA #$19
04:8B8E   8   8   JSL $08C690       ; Selector $19 yields index $80.
04:8B92   8   8   LDA $7FCD90
04:8B96   8   8   SEC
04:8B97   8   8   SBC #$04          ; One four-byte item before the current sample.
04:8B99   8   8   AND #$0F
04:8B9B   8   8   TAX
04:8B9C   8   8   REP #$20
04:8B9E  16   8   LDA $7FCD91,X
04:8BA2  16   8   STA $05           ; Update the integer component of X.
04:8BA4  16   8   LDA $7FCD93,X
04:8BA8  16   8   STA $08
04:8BAA  16   8   REP #$10
04:8BAC  16  16   LDX $33
04:8BAE  16  16   SEP #$20
04:8BB0   8  16   LDA $0011,X       ; Use the current direction even though Y is from the previous sample.
04:8BB3   8  16   ORA #$01
04:8BB5   8  16   STA $11
04:8BB7   8  16   LDA $0039,X
04:8BBA   8  16   SEP #$10
04:8BBC   8   8   BNE $04:8BC6      ; Owner +$39 is zero on the live shots.
04:8BBE   8   8   JSL $08D752       ; One player-contact call.
04:8BC2   8   8   JSL $08D79A       ; One weapon scan.
04:8BC6   8   8   LDX $02
04:8BC8   8   8   JSR ($8BD0,X)
04:8BCB   8   8   JSL $08C673
04:8BCF   8   8   RTS
```

### 04:8DF2

Subtype $06 at $0E18. Return from local logic, then recheck the owner.

```asm
; Source    M   X   Instruction       Interpretation
04:8DF2   8   8   LDX $01
04:8DF4   8   8   JSR ($8E0B,X)     ; Active logic already tests contact.
04:8DF7   8   8   REP #$10
04:8DF9   8  16   LDX $33
04:8DFB   8  16   LDA $0039,X       ; Load the chassis release signal again.
04:8DFE   8  16   SEP #$10
04:8E00   8   8   BNE $04:8E06
04:8E02   8   8   JSL $08D752       ; A second player-contact call with the same direct page.
04:8E06   8   8   JSL $04914E       ; Test visibility after contact.
04:8E0A   8   8   RTS
```

### 04:8E11

Initialize this contact component and follow history two samples back.

```asm
; Source    M   X   Instruction       Interpretation
04:8E11   8   8   JSL $00DA22
04:8E15   8   8   REP #$20
04:8E17  16   8   LDA #$C411        ; Bank $06 interaction record (+22,+6), radii (7,9).
04:8E1A  16   8   STA $20
04:8E1C  16   8   SEP #$20
04:8E1E   8   8   LDA #$FF
04:8E20   8   8   STA $27           ; The $FF value survives. This path omits the weapon scanner.
04:8E22   8   8   LDA #$02
04:8E24   8   8   STA $26           ; Contact strength two.
04:8E26   8   8   STZ $28
04:8E28   8   8   STZ $37
04:8E2A   8   8   LDA #$04
04:8E2C   8   8   STA $12
04:8E2E   8   8   LDA #$1C
04:8E30   8   8   JSL $08C690
04:8E34   8   8   LDA $7FCD90
04:8E38   8   8   SEC
04:8E39   8   8   SBC #$08          ; Subtract eight bytes before wrapping the cursor.
04:8E3B   8   8   AND #$0F
04:8E3D   8   8   TAX
04:8E3E   8   8   REP #$20
04:8E40  16   8   LDA $7FCD91,X
04:8E44  16   8   STA $05
04:8E46  16   8   LDA $7FCD93,X     ; Corresponding two-update-old Y.
04:8E4A  16   8   STA $08
04:8E4C  16   8   REP #$10
04:8E4E  16  16   LDX $33
04:8E50  16  16   SEP #$20
04:8E52   8  16   LDA $0011,X
04:8E55   8  16   ORA #$01          ; Keep the current horizontal bit and set bit zero.
04:8E57   8  16   STA $11
04:8E59   8  16   LDA $0039,X
04:8E5C   8  16   SEP #$10
04:8E5E   8   8   BNE $04:8E64      ; On an attached owner continue to contact.
04:8E60   8   8   JSL $08D752       ; First player-contact call. A call alone does not guarantee damage.
04:8E64   8   8   LDX $02
04:8E66   8   8   JSR ($8E6E,X)     ; Use the pending pose.
04:8E69   8   8   JSL $08C673
04:8E6D   8   8   RTS
```

### 04:8EB2

Subtype $08 at $0ED8. Return from local logic, then recheck the owner.

```asm
; Source    M   X   Instruction       Interpretation
04:8EB2   8   8   LDX $01
04:8EB4   8   8   JSR ($8ECB,X)     ; Active logic already tests contact.
04:8EB7   8   8   REP #$10
04:8EB9   8  16   LDX $33
04:8EBB   8  16   LDA $0039,X       ; Load the chassis release signal again.
04:8EBE   8  16   SEP #$10
04:8EC0   8   8   BNE $04:8EC6
04:8EC2   8   8   JSL $08D752       ; A second player-contact call with the same direct page.
04:8EC6   8   8   JSL $04914E       ; Test visibility after contact.
04:8ECA   8   8   RTS
```

### 04:8ED1

Initialize this contact component and follow history two samples back.

```asm
; Source    M   X   Instruction       Interpretation
04:8ED1   8   8   JSL $00DA22
04:8ED5   8   8   REP #$20
04:8ED7  16   8   LDA #$C407        ; Bank $06 interaction record (-5,+14), radii (21,25).
04:8EDA  16   8   STA $20
04:8EDC  16   8   SEP #$20
04:8EDE   8   8   LDA #$FF
04:8EE0   8   8   STA $27           ; The $FF value survives. This path omits the weapon scanner.
04:8EE2   8   8   LDA #$02
04:8EE4   8   8   STA $26           ; Contact strength two.
04:8EE6   8   8   STZ $28
04:8EE8   8   8   STZ $37
04:8EEA   8   8   LDA #$04
04:8EEC   8   8   STA $12
04:8EEE   8   8   LDA #$1D
04:8EF0   8   8   JSL $08C690
04:8EF4   8   8   LDA $7FCD90
04:8EF8   8   8   SEC
04:8EF9   8   8   SBC #$08          ; Subtract eight bytes before wrapping the cursor.
04:8EFB   8   8   AND #$0F
04:8EFD   8   8   TAX
04:8EFE   8   8   REP #$20
04:8F00  16   8   LDA $7FCD91,X
04:8F04  16   8   STA $05
04:8F06  16   8   LDA $7FCD93,X     ; Corresponding two-update-old Y.
04:8F0A  16   8   STA $08
04:8F0C  16   8   REP #$10
04:8F0E  16  16   LDX $33
04:8F10  16  16   SEP #$20
04:8F12   8  16   LDA $0011,X
04:8F15   8  16   ORA #$01          ; Keep the current horizontal bit and set bit zero.
04:8F17   8  16   STA $11
04:8F19   8  16   LDA $0039,X
04:8F1C   8  16   SEP #$10
04:8F1E   8   8   BNE $04:8F24      ; On an attached owner continue to contact.
04:8F20   8   8   JSL $08D752       ; First player-contact call. A call alone does not guarantee damage.
04:8F24   8   8   LDX $02
04:8F26   8   8   JSR ($8F2E,X)     ; Use the pending pose.
04:8F29   8   8   JSL $08C673
04:8F2D   8   8   RTS
```

### 04:914E

Local display gate.

```asm
; Source    M   X   Instruction       Interpretation
04:914E   8   8   LDA $37
04:9150   8   8   BEQ $04:9159      ; Zero on each attached part goes to $9159.
```

### 04:9159

Range path.

```asm
; Source    M   X   Instruction       Interpretation
04:9159   8   8   JSL $00D859       ; Use the common service.
04:915D   8   8   RTL
```

### 00:D859

Camera-relative range check with X8 on the delayed pieces.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Horizontal origin.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Accept relative X from -32 through +287 with no wrapping in this fixture.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Vertical origin $0700 on the second deployment.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Accept relative Y from -16 through +239. The initial +240 is out by one.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear the display flag on rejection.
00:D87D   8   8   RTL
```

### 00:D87E

Accept an in-range part.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set $81 before the queue path.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-actor-15.md`
- `docs/parity/native-code/x2/x2-shared-048607.md`
- `docs/parity/native-code/x2/x2-shared-0489e9.md`
- `tools/parity/test_x2_pararoid_tube.py`
- `tools/parity/test_x2_bank01_buster.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38ComponentMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Limb.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38JunkMotion.cs`
- `tools/parity/test_x2_pararoid_receivers.py`

## Open questions

- Stage 01 markers 62 and 118, using the aligned single-encounter fixture from test_x2_pararoid_tube. Map the raw pad and run $00:CE73 from visit 2197 through 2821 or 2588. On #62 press Jump on 2213 and 2536–2540. On #118 leave input neutral. Fork for each separately timed single shot. The time labels are local to this fixture. The regular runs have no direct writes to player, enemy or weapon slots after setup. They retain the initial zero draw state and omit other stage actors, including the separate magnetic field marker. No full checkpoint or display capture is implied.
- All nine newly allocated components have +$0E=$81 on visit 2197 in room one and zero on 2198 in room two. At #118 the seven group-four records separate on visits 2388–2390. The center and lower record first reach $81, then the upper and two intermediate pieces, then $15/06 and /08. This establishes range eligibility. Final compositing remains open.
- Use visit 2799 or 2566 as age zero. On age 3 the chassis changes pose 2 to 4. Age 4 selects decimal 10,13,19,1,16,22,30 in ascending group-four slot order. The center index changes at age 11, upper, intermediate and lower at age 12, and the contact limbs at age 13. At age 19 the request becomes six. Age 20 selects 11,14,20,2,17,23,34. The resulting indices in hex are 98,9B,A1,04,9E,A4,A7. Earlier body slot $0D18 changes to $CD at age 21.
- Facing controls fork from age zero in each room. Change player X alone to chassis X minus one or exactly equal. Run two enemy passes at $00:D1C1 without player movement. At age 1 the chassis and center show $00 or $40 and all six type $15 parts $01 or $41. The earlier body remains $02 and catches up at age 2. Chassis horizontal velocity is then -140 or +140 in raw units. The two contacts per delayed limb are confirmed independently in the stationary projectile controls.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md B95 and B97. Source comparison only. PararoidS38JunkMotion.Face uses the same distance sign. PararoidS38Limb.GetHitbox has the two measured contact rectangles. The two-visit delay and component facing are consistent with the listed PararoidS38Components paths. Check activation of the remaining receivers and the order of their updates separately. These controls leave player damage on repeated contact unresolved.
