# X1 — Normal Chameleon Sting launch, three-way split and projectile retirement

X1 USA 1.0. Selector $08 in the $80:F6A5 weapon pool has no direct stage family. Player admission computes this selector for the normal Chameleon Sting. The stationary parent then creates up to three records of the same selector with subtypes 3, 2 and 1. The creator stops at the first allocation failure. Each child takes one update to initialize and another to install its velocity before moving. Carry the physical slot order, preserved fractions and deferred release into XSharp or HunterBaseStudio comparisons. For an uninterrupted parent, tick 20 of the active action splits, tick 22 marks retirement and the next lifecycle visit clears the slot. The initialization visit precedes these ticks.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot | +$00 | 1 | Live flags. A negative byte also qualifies for restricted dispatch. The allocator tests the first two bytes together. | `80:D3FB`, `80:D418`, `82:8343`, `81:93E8`, `83:92AF`, `82:83A5` |
| Weapon slot | +$01 | 1 | Even lifecycle offset. 0 initializes, 2 updates, 4 and $0A retire directly, 6 and 8 attempt an effect before release. | `83:91D2`, `83:91E6`, `83:921B`, `83:923A`, `84:9E7F`, `84:9E9D`, `84:9EEE` |
| Weapon slot | +$02 | 1 | Action byte. Zero is the parent, 2 is ray motion. | `83:9205`, `83:920C`, `82:83A7` |
| Weapon slot | +$03 | 1 | Setup latch incremented on the first action visit. | `83:9222`, `83:9226`, `83:9261`, `83:9265`, `82:83A7` |
| Weapon slot | +$04 | 1 | X fraction in 1/256 pixel units, untouched by the integer spawn stores. | `82:820D`, `82:8211` |
| Weapon slot | +$05 | 2 | Integer X from player and pose or from parent and ray displacement. | `83:9542`, `83:92D5`, `83:92D7`, `82:80B7` |
| Weapon slot | +$07 | 1 | Y fraction in 1/256 pixel units, retained across these integer writes. | `82:8223`, `82:8227` |
| Weapon slot | +$08 | 2 | Integer Y. Positive velocity decreases the position. | `83:954B`, `83:92DE`, `83:92E0`, `82:80C6` |
| Weapon slot | +$0A | 1 | Weapon selector. Both the player formula and the matching child store produce $08. | `81:952C`, `83:92B7`, `80:D449`, `84:9E15` |
| Weapon slot | +$0B | 1 | Subtype. Zero for each parent, 1..3 for rays. Indexes direction and sequence tables. | `81:93EB`, `81:947B`, `83:92BB`, `83:91EE`, `83:926B`, `83:928A` |
| Weapon slot | +$0E | 1 | Camera eligibility. Zero after the active check schedules direct retirement. | `80:D447`, `83:9215`, `82:80D6`, `82:80DD` |
| Weapon slot | +$0F | 1 | Sequence status. Bit 7 ends the parent, bit 5 splits and the low nibble selects a box. Bit 6 is tested in A. | `83:9234`, `83:923D`, `83:924A`, `83:9252`, `84:8F44` |
| Weapon slot | +$11 | 1 | Attributes. Bit 6 is the horizontal direction read by word BIT at +$10. Rays copy the parent byte. | `83:91F9`, `83:9536`, `83:92C0`, `83:92CD`, `83:927A` |
| Weapon slot | +$12 | 1 | Camera list offset zero. | `83:91EC`, `82:80E1` |
| Weapon slot | +$13 | 1 | Sequence duration countdown. Only parent action calls the tick. | `84:8F3E`, `84:8EEE`, `83:9230` |
| Weapon slot | +$14 | 2 | Sequence cursor into the selected bank. Relative entry word added to the base. | `84:8F20`, `84:8F34`, `84:8F38`, `84:8EF8` |
| Weapon slot | +$16 | 1 | Sequence directory index $0F, giving byte offset $2D in a three-byte directory. | `83:9209`, `84:8F0E` |
| Weapon slot | +$18 | 1 | Cleared on initialization for all subtypes. | `83:91E8` |
| Weapon slot | +$1A | 2 | Ray signed horizontal velocity in 1/256 pixel units, magnitude 1536. | `83:9281`, `82:820F`, `84:9EA9` |
| Weapon slot | +$1C | 2 | Signed upward velocity in the same units, 0 or plus or minus 768. | `83:9275`, `82:8225` |
| Weapon slot | +$20 | 2 | Bank $86 contact offset. Parent starts at $BEDC plus four times a status index. Rays use $BEEC. | `83:925C`, `83:9286`, `84:9C16`, `84:9C44` |
| Weapon slot | +$22 | 2 | Normal pre-dispatch integer X snapshot. | `80:D43D` |
| Weapon slot | +$24 | 2 | Normal pre-dispatch integer Y snapshot. | `80:D441` |
| Weapon slot | +$30 | 1 | Contact inhibit. Nonzero skips the shared target scan. Initialization, split timing and collision paths all affect it. | `83:91EA`, `83:9228`, `83:924E`, `83:9267`, `84:9B5F`, `84:9E8F`, `83:929A` |
| Weapon slot | +$33 | 2 | Impact X used for the optional effect. | `84:9ED3`, `84:A534` |
| Weapon slot | +$35 | 2 | Impact Y used for the optional effect. | `84:9ED9`, `84:A539` |
| Weapon slot | +$3C | 1 | Byte offset of a paired gun origin selected before initial dispatch. | `81:941E`, `81:9496`, `83:9518` |
| Player $0BA8 | +$33 | 2 | The low byte selects the weapon and the full word indexes energy and cost. Sting uses $0004. | `81:94CE`, `81:94D4`, `81:951A` |
| Player $0BA8 | +$35 | 1 | Shared ownership count at $0BDD. The parent and each claimed ray increment it. Retirement decrements once per record. | `81:93AB`, `81:93E6`, `81:9476`, `83:92B2`, `83:929C` |
| Player $0BA8 | +$3D | 1 | Nonzero suppresses activation after the earlier latch and cost handling. | `81:93E2`, `81:9472` |
| Player $0BA8 | +$59 | 1 | Firing request. Value 4 adds the charged cost and selector displacement 9. | `81:8425`, `81:94A5`, `81:94F3`, `81:94A2` |
| Player $0BA8 | +$67 | 1 | Ownership limit compared at initial admission, outside the ray allocation loop. | `81:93AD`, `81:943F` |
| Player $0BA8 | +$7D | 1 | Existing charged ownership used to gate requests other than 0 and 1. | `81:94AD` |
| WRAM mirror | $1F0D | 1 | Per-update firing latch holding selector plus one after admission. | `80:D21C`, `81:93B1`, `81:93CC`, `81:945E` |
| WRAM mirror | $1F13 | 1 | Nonzero selects restricted weapon processing. | `80:D233` |
| WRAM mirror | $1F89 | 2 | Sting energy at $1F85 + 4. Lower 14 bits hold units. High two bits set on writeback. | `81:94D6`, `81:94ED`, `81:94FD`, `81:950F` |
| Impact short slot | +$1A | 2 | Weapon page retained as a link at effect creation. The source can be cleared immediately afterward. | `84:A53E`, `84:A53F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Player update. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Restricted weapon loop. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Ordinary weapon loop. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Normal snapshot and dispatch. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Dispatch without taking the snapshot. |
| `80:F6B5` | `09 F7` | `80` | `80:F709` | `80:D44D` | Weapon selector $08. |
| `80:F70A` | `D2 91 83` | encoded | `83:91D2` | `80:F709` | Three-byte long call to the weapon. |
| `83:91D8` | `E4 91` | `83` | `83:91E4` | `83:91D4` | Initialize. Offset $0. |
| `83:91DA` | `0C 92` | `83` | `83:920C` | `83:91D4` | Update. Offset $2. |
| `83:91DC` | `9A 92` | `83` | `83:929A` | `83:91D4` | Release directly. Offset $4. |
| `83:91DE` | `96 92` | `83` | `83:9296` | `83:91D4` | Attempt a small effect before release. Offset $6. |
| `83:91E0` | `96 92` | `83` | `83:9296` | `83:91D4` | Same effect and release. Offset $8. |
| `83:91E2` | `9A 92` | `83` | `83:929A` | `83:91D4` | Same direct release. Offset $A. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | First pose route allocates. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Second pose route allocates. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | First route computes the selector. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Second route computes the selector. |
| `81:93D0` | `FA 9F` | `81` | `81:9FFA` | `81:93CF` | Preserve X around command selection. |
| `81:9462` | `FA 9F` | `81` | `81:9FFA` | `81:9461` | Same command helper. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Skip extra base-only claim. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Skip extra base-only claim. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | Pose-dependent caller. |
| `81:8337` | `2B 94` | `81` | `81:942B` | `81:8336` | Direct-index caller. |
| `83:91FC` | `18 95 83` | encoded | `83:9518` | `83:91FB` | Same-bank long gun positioning call. |
| `83:921E` | `22 92` | `83` | `83:9222` | `83:920E` | Offset 0 parent. |
| `83:9220` | `61 92` | `83` | `83:9261` | `83:920E` | Offset 2 ray. |
| `83:9212` | `B4 80 82` | encoded | `82:80B4` | `83:9211` | Check camera after action. |
| `83:922D` | `07 8F 84` | encoded | `84:8F07` | `83:922C` | Install parent sequence. |
| `83:9231` | `EA 8E 84` | encoded | `84:8EEA` | `83:9230` | Advance the parent. |
| `83:9248` | `A4 92` | `83` | `83:92A4` | `83:9247` | Split on bit 5. |
| `83:92AA` | `3E 83 82` | encoded | `82:833E` | `83:92A9` | Allocate rays. |
| `83:928D` | `07 8F 84` | encoded | `84:8F07` | `83:928C` | Install ray sequence. |
| `83:9292` | `0A 82 82` | encoded | `82:820A` | `83:9291` | Move rays. |
| `83:9297` | `1A A5 84` | encoded | `84:A51A` | `83:9296` | Optional impact effect. |
| `84:A520` | `D3 82 82` | encoded | `82:82D3` | `84:A51F` | Impact allocation. |
| `83:92A0` | `A3 83 82` | encoded | `82:83A3` | `83:929F` | Release the weapon. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | List zero dispatch word. |
| `AF:A02D` | `B2 AB AF` | encoded | `AF:ABB2` | `84:8F1C` | Sequence index $0F times three. The word is loaded first and $84:8F24 reads its bank. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Test both rectangles. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Dispatch an overlap. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Special response 0. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Special response 2. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Establish the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB sets DBR to $86 for absolute ROM parameter reads. Indexed subroutine and jump words come from the current program bank.
```

### 80:D22C

Select the weapon pass immediately after the player update.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; Player processing precedes the weapon scan. A new parent may be initialized during the same outer update.
80:D230   8   8   STZ $0BD4
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; Zero selects the ordinary path.
80:D238   8   8   JSR $D410         ; Nonzero selects the restricted path.
80:D23B   8   8   BRA $80:D240
```

### 80:D23D

Call the ordinary weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Start with the lowest address.
```

### 81:812E

Install the player direct page.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP
81:812F   8   8   PHD
81:8130   8   8   SEP #$30          ; Set short accumulator and index registers.
81:8132   8   8   PEA $0BA8
81:8135   8   8   PLD               ; D becomes $0BA8. Player +$35 and absolute $0BDD refer to the same counter.
81:8136   8   8   JSL $849ACD
```

### 80:D3F3

Scan eight weapon records.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228
80:D3F8  16   8   TCD               ; Set D to the current slot and force M8 and X8.
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Zero skips the visit.
80:D3FF   8   8   JSR $D439         ; Dispatch other records immediately. New children at higher addresses can run in this pass. A lower slot already visited must wait.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Advance by $40 from $1228 to the exclusive end $1428.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Apply the restricted weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Zero skips all work for this record.
80:D41C   8   8   BPL $80:D423      ; Positive flags bypass the handler.
80:D41E   8   8   JSR $D443         ; A negative live byte joins after the normal position snapshot.
80:D421   8   8   BRA $80:D42B      ; Rejoin the loop stride.
```

### 80:D423

Recheck visibility without a weapon update.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Positive live slots only run the camera helper when +$0E bit 7 was set.
80:D427   8   8   JSL $8280B4
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415      ; Repeat the same $40 stride under $1428.
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Snapshot the normal position and select the bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Preserve integer X in +$22.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Preserve integer Y in +$24.
80:D443  16   8   SEP #$20          ; Restricted dispatch also joins here with M8.
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:D449   8   8   LDA $0A           ; Read local weapon selector and double it with an eight-bit shift.
80:D44B   8   8   ASL A
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Program-bank table $80:F6A5 + $10 gives word $F709.
```

### 80:F709

Bridge the weapon call to bank $83.

```asm
; Source    M   X   Instruction       Interpretation
80:F709   8   8   JSL $8391D2       ; Operand $83:91D2 occupies all three bytes. RTL returns to the following RTS.
80:F70D   8   8   RTS               ; Return to the scanner that called the dispatcher.
```

### 83:91D2

Select the lifecycle without doubling the offset.

```asm
; Source    M   X   Instruction       Interpretation
83:91D2   8   8   LDX $01           ; Read the even state byte.
83:91D4   8   8   JSR ($91D8,X)     ; JSR uses the six program-bank words at $83:91D8. Each local branch returns to RTL.
83:91D7   8   8   RTL
```

### 81:93A8

Admit a shot from the pose-dependent route.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Save the caller pose base in absolute scratch.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Reject when the ownership count reaches the per-player cap.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Reject if another firing request has latched this update.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; The special case for player +$33=$08 does not apply to normal Sting, which uses +$33=$04.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; Search the weapon pool. Return X16.
```

### 81:93C4

Claim the parent and set its pose-dependent origin index.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; No slot goes to a common request reset.
81:93C6   8  16   JSR $94A5
81:93C9   8  16   BEQ $81:9426      ; A zero result from admission also skips activation.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Latch selector plus one in $1F0D.
81:93CF   8  16   JSR $9FFA         ; The helper preserves the candidate X across a temporary X8 section.
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0      ; If bit 6 was set, clear it and issue the extra command.
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; Nonzero +$3D suppresses the claim after the energy and latch path.
81:93E6   8  16   INC $35           ; Increment player +$35, then the leading byte of the free slot.
81:93E8   8  16   INC $0000,X
81:93EB   8  16   STZ $000B,X       ; Set subtype zero for the parent.
81:93EE   8  16   JSR $9D3D         ; The extra base-weapon allocation is skipped for nonzero player +$33.
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y       ; $86:BB1F + 9 is 1, so selector $08 proceeds.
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
81:9410   8  16   JSL $848F07       ; Preserve the candidate index while updating the player sequence.
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Set +$3C to twice the sum of the low status nibble and the pose base.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
81:9426   8  16   SEP #$10          ; Restore X8 and clear the player request on all exits.
81:9428   8   8   STZ $59
81:942A   8   8   RTS
```

### 81:942B

Save the direct pose base on the second route.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; This route stores the supplied offset without adding the status nibble.
```

### 81:943D

Apply the same ownership and latch gates.

```asm
; Source    M   X   Instruction       Interpretation
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; At or above the cap, reject.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Reject a nonzero update latch.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452      ; Player selector $04 bypasses the $08-specific check.
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; Find the first free weapon slot, widening X.
```

### 81:9456

Claim the second route and use a direct origin index.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; Skip writes on exhaustion.
81:9458   8  16   JSR $94A5
81:945B   8  16   BEQ $81:94A0      ; Reject zero admission.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Store selector plus one.
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; A nonzero player +$3D skips the claim.
81:9476   8  16   INC $35           ; Increment ownership for this parent.
81:9478   8  16   INC $0000,X
81:947B   8  16   STZ $000B,X       ; Clear subtype.
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0      ; The selector-plus-one gate is nonzero for $08.
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Set +$3C to twice the saved pose base.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
81:94A0   8  16   SEP #$10          ; Restore short indices and clear the request.
81:94A2   8   8   STZ $59
81:94A4   8   8   RTS
```

### 81:94A5

Decide whether charged ownership blocks the request.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Requests zero and one take the admission path regardless of charged ownership.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Other requests require +$7D to be zero.
81:94B1   8  16   LDA #$00          ; Return zero for rejection.
81:94B3   8  16   RTS
```

### 81:94B4

Resolve selector $08 from player selection $04 and normal charge mode.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Save the weapon slot in Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X
81:94BC   8  16   STA $000A,Y       ; Write a preliminary selector. The special-weapon path replaces this value.
81:94BF   8  16   BNE $81:94CE
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33           ; Selection zero uses the base-weapon result.
81:94D0   8  16   BEQ $81:952F
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; Load a word index from +$33 with X16. For Sting it must be $0004.
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00        ; Test the six high energy bits. A fractional remainder below $0100 fails and Z survives the exit SEP.
81:94DC  16  16   BEQ $81:9533
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; For $0004, subtract $0080 from $86:BA96. Clamp below zero and set bits $C000 on writeback.
81:94E5  16  16   BPL $81:94EA
81:94E7  16  16   LDA #$0000
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X
81:94F0  16  16   STZ $0004
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Only request $04 incurs the additional cost at $86:BAA8 and adds nine to the selector.
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X
81:9507  16  16   BPL $81:950C
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004
81:9518  16  16   SEP #$20          ; Return to M8 before reading the player selection.
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A             ; Compute (selection >> 1) + 6 + surcharge index. With selection 4 this gives $08 normally and $11 for charged.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06
81:9528   8  16   CLC
81:9529   8  16   ADC $0004
81:952C   8  16   STA $000A,Y       ; Write the final selector into the candidate slot before the caller claims it.
81:952F   8  16   LDA $000A,Y
81:9532   8  16   TYX               ; TYX restores the nonzero slot address and sets Z clear on success.
81:9533   8  16   SEP #$20          ; Restore M8 on either exit. X stays wide.
81:9535   8  16   RTS
```

### 81:9FFA

Preserve the caller slot while selecting a command.

```asm
; Source    M   X   Instruction       Interpretation
81:9FFA   8  16   PHX               ; Save X16 before shortening indices.
81:9FFB   8  16   SEP #$10
81:9FFD   8   8   LDA $33
81:9FFF   8   8   BNE $81:A013      ; A nonzero selection goes directly to the special-weapon branch.
```

### 81:A013

Restore the slot after the command branch.

```asm
; Source    M   X   Instruction       Interpretation
81:A013   8   8   LDA #$00
81:A015   8   8   LDX $59
81:A017   8   8   CPX #$04
81:A019   8   8   BNE $81:A01C      ; Request $04 increments the command index.
81:A01B   8   8   INC A
81:A01C   8   8   CLC
81:A01D   8   8   ADC $33
81:A01F   8   8   TAX
81:A020   8   8   LDA $BB0E,X
81:A023   8   8   BMI $81:A029      ; Negative skips the command.
81:A025   8   8   JSL $8088CD
81:A029   8   8   REP #$10          ; Restore X16 before PLX.
81:A02B   8  16   PLX
81:A02C   8  16   RTS
```

### 81:9D3D

Skip a base-weapon-only secondary allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; Nonzero selection returns through $81:9D58 without changing the candidate.
```

### 81:9D58

Return with the slot preserved.

```asm
; Source    M   X   Instruction       Interpretation
81:9D58   8  16   RTS               ; The Sting path bypasses the secondary allocation.
```

### 82:833E

Find the first free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30          ; REP #$30 accepts the player X8 or the split loop X16.
82:8340  16  16   LDX #$1228
82:8343  16  16   LDA $0000,X
82:8346  16  16   BEQ $82:833B      ; Require a zero leading word, including lifecycle.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance by $40 in [$1228,$1428). Y survives this search.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428
82:8351  16  16   BCC $82:8343      ; Exhaustion leaves X=$1428, A=1, M8 and Z clear.
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01
82:8357   8  16   RTL
```

### 82:833B

Signal a free slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 forces M8 and sets Z with X16 pointing at the slot.
82:833D   8  16   RTL
```

### 80:D21A

Reset the firing latch before player logic.

```asm
; Source    M   X   Instruction       Interpretation
80:D21A  16   8   SEP #$20
80:D21C   8   8   STZ $1F0D         ; Clear $1F0D once for this outer update.
```

### 81:8425

Example caller using a status-adjusted origin.

```asm
; Source    M   X   Instruction       Interpretation
81:8425   8   8   LDA $59
81:8427   8   8   BNE $81:842F      ; A nonzero request reaches the shot helper. Otherwise require bit 6 of +$3B.
81:8429   8   8   LDA $3B
81:842B   8   8   BIT #$40
81:842D   8   8   BEQ $81:8434
81:842F   8   8   LDA #$09          ; Pass 9 as the pose base.
81:8431   8   8   JSR $93A8
```

### 81:8327

Example caller using a direct pose offset.

```asm
; Source    M   X   Instruction       Interpretation
81:8327   8   8   LDA $59
81:8329   8   8   BNE $81:8331
81:832B   8   8   LDA $3B
81:832D   8   8   BIT #$40
81:832F   8   8   BEQ $81:8339      ; If no request and bit 6 clear, skip firing.
81:8331   8   8   LDA #$00
81:8333   8   8   CLC
81:8334   8   8   ADC $73
81:8336   8   8   JSR $942B         ; A carries the player +$73 pose offset.
```

### 83:91E4

Initialize either the parent or a ray.

```asm
; Source    M   X   Instruction       Interpretation
83:91E4   8   8   LDA #$02
83:91E6   8   8   STA $01           ; Select lifecycle 2.
83:91E8   8   8   STZ $18
83:91EA   8   8   STA $30           ; Set +$30=2 to suppress contact until action setup.
83:91EC   8   8   STZ $12           ; Select camera list zero.
83:91EE   8   8   LDA $0B
83:91F0   8   8   BNE $83:91FF      ; A nonzero subtype keeps its creator-supplied coordinates and attributes.
83:91F2   8   8   LDA $0BB9
83:91F5   8   8   AND #$70
83:91F7   8   8   ORA #$06
83:91F9   8   8   STA $11           ; Parent preserves player +$11 bits $70 and sets low bits $06.
83:91FB   8   8   JSL $839518       ; The same-bank JSL retains the full three-byte operand. Compute a gun position from the player pose.
83:91FF   8   8   LDA $0B
83:9201   8   8   BEQ $83:9207      ; Subtype zero leaves the cleared action at zero.
83:9203   8   8   LDA #$02
83:9205   8   8   STA $02           ; Rays select action 2.
83:9207   8   8   LDA #$0F
83:9209   8   8   STA $16           ; Use sequence directory $0F. No action runs on this visit.
83:920B   8   8   RTS
```

### 83:9518

Place the parent at the gun using the precomputed byte offset.

```asm
; Source    M   X   Instruction       Interpretation
83:9518   8   8   LDX $3C           ; X8 is already twice the pose index.
83:951A   8   8   LDA $BE39,X       ; Read unsigned horizontal magnitude at $86:BE39 + X.
83:951D   8   8   STA $0000
83:9520   8   8   STZ $0001
83:9523   8   8   STZ $0003
83:9526   8   8   LDA $BE3A,X       ; Read signed vertical displacement from the next byte.
83:9529   8   8   STA $0002
83:952C   8   8   BPL $83:9531      ; Negative values require a high byte of $FF.
83:952E   8   8   DEC $0003
83:9531   8   8   REP #$20
83:9533  16   8   LDA $0000
83:9536  16   8   BIT $10
83:9538  16   8   BVS $83:953E      ; M16 BIT +$10 puts +$11 bit 6 into V. When set, use positive X. Otherwise negate the magnitude.
83:953A  16   8   EOR #$FFFF
83:953D  16   8   INC A
83:953E  16   8   CLC
83:953F  16   8   ADC $0BAD         ; Add to player integer X and write only the weapon integer coordinate.
83:9542  16   8   STA $05
83:9544  16   8   LDA $0BB0
83:9547  16   8   CLC
83:9548  16   8   ADC $0002         ; Add signed offset to player Y. The slot fractions are not overwritten.
83:954B  16   8   STA $08
83:954D  16   8   SEP #$20
83:954F   8   8   RTL
```

### 83:920C

Dispatch one action before the camera check.

```asm
; Source    M   X   Instruction       Interpretation
83:920C   8   8   LDX $02
83:920E   8   8   JSR ($921E,X)     ; Two local words select the parent or the ray.
83:9211   8   8   JSL $8280B4       ; Even an action that just scheduled cleanup still calls the camera helper.
83:9215   8   8   LDA $0E
83:9217   8   8   BNE $83:921D      ; Nonzero preserves the action result. Zero forces lifecycle $0A for the next dispatch.
83:9219   8   8   LDA #$0A
83:921B   8   8   STA $01
83:921D   8   8   RTS
```

### 83:9222

Parent action, including the first tick.

```asm
; Source    M   X   Instruction       Interpretation
83:9222   8   8   LDX $03
83:9224   8   8   BNE $83:9230      ; A nonzero setup latch skips reselection.
83:9226   8   8   INC $03
83:9228   8   8   STZ $30           ; Permit contact by clearing +$30.
83:922A   8   8   LDA #$00
83:922C   8   8   JSL $848F07       ; Install sequence zero.
83:9230   8   8   JSL $848EEA       ; Tick immediately, including on setup. No motion routine is called for the parent.
83:9234   8   8   LDA $0F
83:9236   8   8   BPL $83:923D      ; Nonnegative status continues to the split test.
83:9238   8   8   LDA #$0A
83:923A   8   8   STA $01           ; Bit 7 schedules direct release next visit. $83:923C itself is RTS.
83:923C   8   8   RTS
```

### 83:923D

Read the split marker and select the contact record.

```asm
; Source    M   X   Instruction       Interpretation
83:923D   8   8   BIT #$20
83:923F   8   8   BEQ $83:924A      ; If bit 5 is clear, A is the status at the following bit 6 test.
83:9241   8   8   LDA #$67
83:9243   8   8   JSL $8088CD       ; Issue command $67 on the split tick.
83:9247   8   8   JSR $92A4         ; Attempt the batch without first clearing the parent.
83:924A   8   8   BIT #$40          ; After that call A is no longer guaranteed to equal status. Failure returns 1. A complete batch leaves the last Y low byte. Earlier $40 status already disabled ordinary contact.
83:924C   8   8   BEQ $83:9250
83:924E   8   8   STA $30           ; Store A to +$30 only when bit 6 is set. No clear occurs here.
83:9250   8   8   REP #$21
83:9252  16   8   LDA $0F           ; Reload status as a word and isolate its low nibble.
83:9254  16   8   AND #$000F
83:9257  16   8   ASL A
83:9258  16   8   ASL A
83:9259  16   8   ADC #$BEDC        ; Form $BEDC + 4*(status & 15) in bank $86. Observed indices 0..3 select X offsets 0,-6,-10,-18 and Y offset zero. Half sizes are (15,9) for 0..2 and (15,15) for 3.
83:925C  16   8   STA $20
83:925E  16   8   SEP #$20
83:9260   8   8   RTS
```

### 83:92A4

Create up to three rays in descending subtype order.

```asm
; Source    M   X   Instruction       Interpretation
83:92A4   8   8   REP #$10
83:92A6   8  16   LDY #$0003        ; Y16 starts at 3.
83:92A9   8  16   JSL $82833E       ; Search from the first pool slot for each attempt. The allocator preserves Y.
83:92AD   8  16   BNE $83:92E9      ; The first failure aborts all remaining rays. Previous claims survive. No retry loop on a subsequent marker-free visit.
83:92AF   8  16   INC $0000,X       ; Claim the free slot.
83:92B2   8  16   INC $0BDD         ; Increment the shared ownership byte without rechecking the launch cap.
83:92B5   8  16   LDA #$08
83:92B7   8  16   STA $000A,X       ; Reuse weapon selector $08.
83:92BA   8  16   TYA
83:92BB   8  16   STA $000B,X       ; Subtype equals the current loop index.
83:92BE   8  16   LDA $11
83:92C0   8  16   STA $0011,X       ; Copy the parent attributes.
83:92C3   8  16   PHY
83:92C4   8  16   REP #$21
83:92C6  16  16   TYA
83:92C7  16  16   ASL A
83:92C8  16  16   ASL A
83:92C9  16  16   TAY               ; Preserve Y on stack and use 4*i for signed coordinate pairs.
83:92CA  16  16   LDA $BEF2,Y       ; $86:BEF2 + 4*i gives X. Pairs for i=1,2,3 are (-40,-1), (-34,-15), (-34,12).
83:92CD  16  16   BIT $10
83:92CF  16  16   BVC $83:92D5      ; Bit 6 clear keeps the negative X offset. Bit 6 set negates it. The two shifts of 1..3 left carry clear for ADC.
83:92D1  16  16   EOR #$FFFF
83:92D4  16  16   INC A
83:92D5  16  16   ADC $05
83:92D7  16  16   STA $0005,X       ; Add the parent integer X, preserving the destination fraction.
83:92DA  16  16   LDA $BEF4,Y       ; Read signed Y at $86:BEF4 + 4*i.
83:92DD  16  16   CLC
83:92DE  16  16   ADC $08
83:92E0  16  16   STA $0008,X       ; Write only integer Y. The low byte remains in A after SEP.
83:92E3  16  16   SEP #$20
83:92E5   8  16   PLY
83:92E6   8  16   DEY
83:92E7   8  16   BNE $83:92A9      ; Repeat for 2 and 1, then restore X8.
83:92E9   8  16   SEP #$10
83:92EB   8   8   RTS
```

### 83:9261

Install a ray velocity, contact box and sequence.

```asm
; Source    M   X   Instruction       Interpretation
83:9261   8   8   LDX $03
83:9263   8   8   BNE $83:9291      ; After the first setup go directly to motion.
83:9265   8   8   INC $03
83:9267   8   8   STZ $30           ; Clear the contact inhibit.
83:9269   8   8   REP #$21
83:926B  16   8   LDA $0B
83:926D  16   8   AND #$00FF
83:9270  16   8   ASL A
83:9271  16   8   TAX               ; X8 takes twice the subtype.
83:9272  16   8   LDA $BEEE,X       ; Bank $86:BEEE + 2*i gives vertical velocities 0, +768 and -768 for i=1..3. Positive moves up.
83:9275  16   8   STA $1C
83:9277  16   8   LDA #$0600
83:927A  16   8   BIT $10
83:927C  16   8   BVS $83:9281      ; Word BIT tests +$11 bit 6. Set keeps +1536 horizontal, clear selects -1536.
83:927E  16   8   LDA #$FA00
83:9281  16   8   STA $1A
83:9283  16   8   LDA #$BEEC
83:9286  16   8   STA $20           ; Use centered $86:BEEC with half sizes 16 and 13.
83:9288  16   8   SEP #$20
83:928A   8   8   LDA $0B
83:928C   8   8   JSL $848F07       ; Select sequence by subtype and return. There is no movement on this setup visit.
83:9290   8   8   RTS
```

### 83:9291

Step an initialized ray.

```asm
; Source    M   X   Instruction       Interpretation
83:9291   8   8   JSL $82820A       ; Move only. No sequence tick, acceleration or terrain query occurs here.
83:9295   8   8   RTS
```

### 82:820A

Integrate two 24-bit positions at 256 units per pixel.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP
82:820B   8   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal velocity to the fraction and low X byte.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate carry and sign extension to high X.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward velocity from fraction and low Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate signed borrow. PLP restores original widths.
82:823A   8   8   STA $09
82:823C   8   8   PLP
```

### 82:823D

Return to the ray.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The caller resumes with M8 and X8.
```

### 83:9296

Retire the weapon with or without a short effect.

```asm
; Source    M   X   Instruction       Interpretation
83:9296   8   8   JSL $84A51A       ; Only lifecycle 6 or 8 calls the effect helper.
83:929A   8   8   INC $30           ; States 4 and $0A enter here directly. Increment +$30 before clearing selected words.
83:929C   8   8   DEC $0BDD         ; Decrement shared ownership once for this record.
83:929F   8   8   JSL $8283A3       ; Free the slot. The increment of +$30 survives cleanup.
83:92A3   8   8   RTS
```

### 84:A51A

Attempt the impact effect before releasing its source.

```asm
; Source    M   X   Instruction       Interpretation
84:A51A   8   8   PHP
84:A51B   8   8   SEP #$20
84:A51D   8   8   REP #$10
84:A51F   8  16   JSL $8282D3       ; The short allocator is separate from the weapon pool.
84:A523   8  16   BNE $84:A542      ; Failure jumps to PLP and cannot prevent weapon retirement.
84:A525   8  16   INC $0000,X
84:A528   8  16   LDA #$09
84:A52A   8  16   STA $000A,X       ; Set short selector 9 and subtype 1.
84:A52D   8  16   LDA #$01
84:A52F   8  16   STA $000B,X
84:A532   8  16   REP #$20
84:A534  16  16   LDA $33           ; Use stored impact coordinates at +$33 and +$35.
84:A536  16  16   STA $0005,X
84:A539  16  16   LDA $35
84:A53B  16  16   STA $0008,X
84:A53E  16  16   TDC
84:A53F  16  16   STA $001A,X       ; Write the weapon slot address as a word at short +$1A. The creator is about to be released.
84:A542  16  16   PLP
```

### 84:A543

Resume common retirement.

```asm
; Source    M   X   Instruction       Interpretation
84:A543   8   8   RTL               ; PLP restored the M8 and X8 caller.
```

### 82:82D3

Search the separate short pool for an impact slot.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero first word shares the Z-set exit at $82:833B.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride $20 through [$1928,$1D08), giving 31 candidates.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 82:83A3

Clear the ownership and dispatch words only.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear +$00 and +$01.
82:83A7  16   8   STZ $02           ; Clear both action and setup.
82:83A9  16   8   STZ $0E           ; Clear camera and status bytes.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D. Position fractions and many other bytes survive.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 84:8F07

Resolve a sequence through a long directory and relative words.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the caller selection in absolute scratch. The subsequent mask keeps the low byte.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C         ; Use the low byte of +$16 to form index i. ASL and ADC compute 3*i.
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Load the pointer word from $AF:A000 + 3*i.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; The third byte supplies the temporary data bank.
84:8F28   8  16   PHA
84:8F29   8  16   PLB
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; For index $0F the base is $AF:ABB2. Offsets $0008,$0031,$0036,$003B select the parent and three rays.
84:8F36  16  16   ADC $14           ; Add the directory base. The masked ASL left carry clear.
84:8F38  16  16   STA $14           ; The tick path reaches this store with X8. Initial selection uses X16. The next SEP normalizes both.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Install the remaining ticks.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Install status including the end bit.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Store the third byte then set its high bit.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore the caller data bank and status.
84:8F50   8   8   PLP
```

### 84:8F51

Return after restoring the caller widths.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; RTL returns with the saved widths. The weapon calls use X8. The player pose calls preserve X16.
```

### 84:8EEA

Advance one tick when the caller allows it.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero count restores DBR and P without replacing the record.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use bank $AF for this path.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance by three bytes.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; Nonnegative status chooses the next record directly.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; The alternate path adds an indirect displacement before joining $84:8F38.
84:8F05  16   8   BRA $84:8F38
```

### 82:80B4

Check the stored position against the current camera.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject an unsigned (X - cameraX + 32) of 320 or more.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept when unsigned (Y - cameraY + 16) is below 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside the rectangle clear only +$0E. This does not release the slot.
82:80D8   8   8   RTL
```

### 82:80D9

Mark the slot eligible and select a list.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81 before the capacity check.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Use +$12 as a byte offset. Negative values are forced to $0A.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; The destination words are in program bank $82.
```

### 82:810B

Inspect list zero when the stored offset is zero.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; Reject a count of 32 or more. The eligibility byte was already set.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Store the direct-page slot address at $0960 plus twice the previous count.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Advance the byte count.
82:811F   8   8   RTL
```

### 84:9B43

See how a target admits a weapon collision.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79      ; No low seven health bits means no candidate scan.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; The target must have +$30 clear and nonzero +$0E.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79
84:9B55   8  16   LDX #$1228        ; X16 starts at the first weapon.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Ignore any live projectile with nonzero +$30.
84:9B64   8  16   JSL $849C0E
84:9B68   8  16   BCC $84:9B6D      ; Carry clear means no overlap. Otherwise enter the common response with the target in D and weapon in X.
84:9B6A   8  16   JMP $9E10
```

### 84:9B6D

Continue to the next weapon or return no contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Scan by $40 up to the exclusive end $1428.
84:9B79  16  16   SEP #$30          ; Return A=0 with both widths short.
84:9B7B   8   8   LDA #$00
84:9B7D   8   8   RTL
```

### 84:9C0E

Reject an absent target box.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20
84:9C11   8  16   BNE $84:9C16      ; If target +$20 is zero restore Y and clear carry.
84:9C13   8  16   PLY
84:9C14   8  16   CLC
84:9C15   8  16   RTL
```

### 84:9C16

Reject an absent projectile box.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X
84:9C19   8  16   BNE $84:9C1E      ; Likewise require the weapon +$20 word.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC
84:9C1D   8  16   RTL
```

### 84:9C44

Consume bank-relative box records.

```asm
; Source    M   X   Instruction       Interpretation
84:9C44   8  16   LDY $0020,X       ; Y takes the weapon box offset while X takes the target offset.
84:9C47   8  16   LDX $20
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Use direct page zero for scratch.
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add both horizontal half sizes at record byte 2.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Add both vertical half sizes at byte 3.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
84:9C64   8  16   REP #$21
```

### 84:9E10

Select the contact response by target row and weapon column.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Record the weapon address before indexing.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Use $86:EF37 + twice the target +$28 to obtain a row displacement.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the zero-extended weapon selector, here 8.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y
84:9E43   8  16   BPL $84:9E53      ; A nonnegative table byte takes the damage path.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; For a negative byte, the low seven bits already give a byte offset into program-bank words.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Apply the ordinary damage response.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; A zero entry clears the result scratch byte.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the response from the low seven target health bits.
84:9E71   8  16   BMI $84:9E94      ; A negative or zero remainder selects the other lifecycle.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Positive remainder schedules weapon lifecycle 8.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X       ; Selector $08 increments the contact inhibit and skips the lifecycle 6 store.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Apply the zero or negative remainder path.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear target health before setting the response bit.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Write weapon lifecycle 6.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X       ; Determine contact side using X velocity, or use the X coordinate if stationary.
84:9EAC   8  16   BEQ $84:9EB7
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Determine side for a stationary weapon.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05
84:9EBC   8  16   BCC $84:9EC0      ; A lower weapon X keeps the side byte zero. The other branch writes $40.
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Store the resolved impact location.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Compute the contact point with the weapon index saved.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Copy scratch X to weapon +$33.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Copy scratch Y to weapon +$35. The optional effect uses this pair.
84:9EDC  16  16   SEP #$30
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA
84:9EE4   8   8   RTL
```

### 84:9EE9

Special response offset zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Select lifecycle 4, which bypasses the small effect.
84:9EF1   8  16   STZ $0002,X
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE
84:9EFB   8  16   INC $0030,X       ; Selector $08 increments the inhibit byte.
84:9EFE   8  16   STZ $0004
84:9F01   8  16   INC $0005
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2
84:9F0A   8  16   RTS
```

### 84:9F0B

Special response offset two.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Select lifecycle 8 for impact then release.
84:9F13   8  16   RTS
```

## Sources

- `EnemyExtractor/PlayerWeaponExtractor.ChameleonSting.cs`
- `XSharp/Engine/Players/X1ChameleonStingControl.cs`
- `XSharp/Engine/Players/X1ChameleonStingData.g.cs`
- `XSharp/Engine/Entities/Weapons/X1ChameleonStingWeapon.cs`
- `docs/parity/x1-charge-admission-source.json`
- `docs/parity/x1-basic-buster.md`

## Open questions

- Static checks only. The two pose callers are examples. The charged selector $11 follows a different bridge. The local control comment naming $83:923C as the split marker is one instruction early. That address returns on terminal status, $83:923D tests bit 5 and $83:9247 calls the split routine.
- The verified control durations assume a normal active pass every update, no earlier collision, no rejected camera check and no external state changes. The source loop in X1ChameleonStingWeapon also tries 3,2,1 and stops on failure. Its host scheduling, slot reuse and exact removal timing need a separate trace.
- The common contact code supplies possible lifecycle writes. Target-specific row values, other collision callers, exact hit response and the origin of all pose and ownership fields are not exhaustively traced. The checked pointers and control flags do not establish visual or runtime parity.
