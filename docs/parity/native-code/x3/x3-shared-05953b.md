# X3 — Cap and Kaiser Sigma damage rows and scan rearming

$05:953B (headerless file offset $02953B). Cap Sigma $5E and Kaiser Sigma $5F share the surviving hit response. The other copy begins at $05:9B6F (file $029B6F). Both enter with M/X=8, DBR=$06 and D on the current body ($0D18 here). Negative scan results lead to the death paths in x3-shared-05979c. A positive result diverts from player contact for that visit. Damage flash lasts 60 visits, independently of the $04 wave attachment. During a full attachment the last pulse subtracts zero but renews a 32-visit scan block. The next ordinary shot can score one visit before mode $0A clears. These Cap timings isolate an exposed body by skipping the opening shield allocation.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body (D) | +$01..03 | 3 | Mode, action, substate. Copied even after accepting a wave. | `05:9579`, `05:9BA3`, `04:CF95` |
| Body (D) | +$11 | 1 | Flags. Clear bits 1..3 on a hit and let the common flash worker restore the saved bits. | `05:954B`, `05:9B7F` |
| Body (D) | +$27 | 1 | Low six bits HP, bit 6 requests linked subtraction, bit 7 marks an update. | `04:CB7A`, `04:CF44`, `04:CFA1` |
| Body (D) | +$28 | 1 | Damage row. Changes to one before the next weapon pass. | `04:CEEC`, `05:9547`, `05:9B7B` |
| Body (D) | +$30 | 1 | Nonzero vetoes every weapon at scanner entry, regardless of the current damage row. | `04:CB7E`, `04:CF85` |
| Body (D) | +$33 | 1 | Linked amount. The last terminal clears it before the target spends that pulse. | `04:CF81` |
| Body (D) | +$37 | 1 | Flash duration in eligible visits. | `05:9543`, `05:9B77` |
| Weapon (X) | +$01..02 | 2 | Reflected mode and substate. | `04:CFF1`, `04:CFF4` |
| Weapon (X) | +$30 | 1 | Reflection latch. ID $12 skips this increment. | `04:CFFE` |
| Weapon (X) | +$38 | 2 | Receiver address. This word belongs to the weapon, independent of the body's saved flags. | `04:CF9A` |
| WRAM | $1F54..56 | 3 | Live mode mirror after the scan and any response. | `05:957B`, `05:9580`, `05:9585`, `05:9BA5`, `05:9BAA`, `05:9BAF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:9526` | `36 D6 02` | encoded | `02:D636` | `05:9525` | Cap pre-scan submission. |
| `05:952A` | `74 CB 04` | encoded | `04:CB74` | `05:9529` | Scan Cap. |
| `05:9536` | `31 CB 04` | encoded | `04:CB31` | `05:9535` | Cap player contact. |
| `05:953E` | `00 80 01` | encoded | `01:8000` | `05:953D` | Cap feedback. |
| `05:9589` | `4A B9 04` | encoded | `04:B94A` | `05:9588` | Cap script step. |
| `05:9B5E` | `74 CB 04` | encoded | `04:CB74` | `05:9B5D` | Scan Kaiser. |
| `05:9B6A` | `31 CB 04` | encoded | `04:CB31` | `05:9B69` | Kaiser player contact. |
| `05:9B72` | `00 80 01` | encoded | `01:8000` | `05:9B71` | Kaiser feedback. |
| `05:9BA0` | `36 D6 02` | encoded | `02:D636` | `05:9B9F` | Kaiser post-scan submission. |
| `05:9BB3` | `4A B9 04` | encoded | `04:B94A` | `05:9BB2` | Kaiser script step. |
| `04:CBAB` | `5C CC 04` | encoded | `04:CC5C` | `04:CBAA` | Compare target and weapon rectangles. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | Read the receiver policy. |
| `04:CF20` | `A3 CF` | `04` | `04:CFA3` | `04:CF1F` | Shared hit-side calculation and result. |
| `04:D004` | `00 80 01` | encoded | `01:8000` | `04:D003` | Feedback except for ID $12. |
| `04:CFE4` | `EC CF` | `04` | `04:CFEC` | `04:CF19` | Special row value $80, observed with both actors. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E4E3` | `0364E3` | `04:CEF3` | 2 | 2 | 2 | 4 | Operand `06:E4A5`, first byte index 62. Word displacements for $1F Cap and $20 Kaiser relative to $06:E4A5. |
| `06:E939` | `036939` | `04:CF0E` | 12 | 1 | 1 | 12 | Operand `06:E4A5`, first byte index 1172. Cap columns $00..$0B in equal-box probes. The two prefiltered IDs are excluded. |
| `06:E946` | `036946` | `04:CF0E` | 8 | 1 | 1 | 8 | Operand `06:E4A5`, first byte index 1185. Cap columns $0D..$14 in equal-box probes. The two prefiltered IDs are excluded. |
| `06:E94F` | `03694F` | `04:CF0E` | 16 | 1 | 1 | 16 | Operand `06:E4A5`, first byte index 1194. Cap columns $16..$25 in equal-box probes. The two prefiltered IDs are excluded. |
| `06:E95F` | `03695F` | `04:CF0E` | 12 | 1 | 1 | 12 | Operand `06:E4A5`, first byte index 1210. Kaiser columns $00..$0B in equal-box probes. The two prefiltered IDs are excluded. |
| `06:E96C` | `03696C` | `04:CF0E` | 8 | 1 | 1 | 8 | Operand `06:E4A5`, first byte index 1223. Kaiser columns $0D..$14 in equal-box probes. The two prefiltered IDs are excluded. |
| `06:E975` | `036975` | `04:CF0E` | 16 | 1 | 1 | 16 | Operand `06:E4A5`, first byte index 1232. Kaiser columns $16..$25 in equal-box probes. The two prefiltered IDs are excluded. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:9525

Cap queues the sprite before testing weapons.

```asm
; Source    M   X   Instruction       Interpretation
05:9525   8   8   JSL $02D636       ; The action selected at $05:9522 has returned. Submit with pre-hit flags.
05:9529   8   8   JSL $04CB74       ; The scanner returns a byte. N selects the death path and Z the contact fallback.
05:952D   8   8   BMI $05:954F
05:952F   8   8   BNE $05:953B      ; Positive nonlethal response. The HP subtraction already took place.
05:9531   8   8   LDA $27
05:9533   8   8   BEQ $05:954F      ; Even a zero response can enter death if HP was already zero.
05:9535   8   8   JSL $04CB31       ; Only the neutral branch with HP remaining tests player contact.
05:9539   8   8   BRA $05:9579
```

### 05:953B

Cap installs the nonlethal flash.

```asm
; Source    M   X   Instruction       Interpretation
05:953B   8   8   LDA #$21          ; Pass feedback command $21. No audio data needed.
05:953D   8   8   JSL $018000
05:9541   8   8   LDA #$3C          ; 60 visits. The first decrement occurs on a subsequent pass through $02:DF64.
05:9543   8   8   STA $37
05:9545   8   8   LDA #$01
05:9547   8   8   STA $28           ; Temporary damage row 1. A tested column 1 contact now subtracts zero.
05:9549   8   8   LDA #$0E
05:954B   8   8   TRB $11           ; Clear color bits without losing the saved +$38 flags.
05:954D   8   8   BRA $05:9579      ; Skip death and publish the new mode.
```

### 05:9579

Publish Cap's three action bytes.

```asm
; Source    M   X   Instruction       Interpretation
05:9579   8   8   LDA $01
05:957B   8   8   STA $1F54         ; Includes mode $0A on the very visit that accepted a wave.
05:957E   8   8   LDA $02
05:9580   8   8   STA $1F55
05:9583   8   8   LDA $03
05:9585   8   8   STA $1F56
05:9588   8   8   JML $04B94A       ; Tail dispatch to the animation step with byte A and indexes.
```

### 05:9B5D

Kaiser scans before queuing the sprite.

```asm
; Source    M   X   Instruction       Interpretation
05:9B5D   8   8   JSL $04CB74       ; The preceding $05:9F10 call has already run.
05:9B61   8   8   BMI $05:9B83      ; The lethal exit and later virus transition are separate.
05:9B63   8   8   BNE $05:9B6F      ; N and Z both clear select the same 20-byte sequence as Cap.
05:9B65   8   8   LDA $27
05:9B67   8   8   BEQ $05:9B83
05:9B69   8   8   JSL $04CB31       ; No weapon damage. Check player contact.
05:9B6D   8   8   BRA $05:9B9F
```

### 05:9B6F

Kaiser installs the same flash before submission.

```asm
; Source    M   X   Instruction       Interpretation
05:9B6F   8   8   LDA #$21
05:9B71   8   8   JSL $018000       ; Feedback command $21.
05:9B75   8   8   LDA #$3C          ; The saved row here is $20 in $1F57.
05:9B77   8   8   STA $37
05:9B79   8   8   LDA #$01
05:9B7B   8   8   STA $28           ; Select row 1 even during the attached-wave mode.
05:9B7D   8   8   LDA #$0E
05:9B7F   8   8   TRB $11           ; Drop bits 1..3 before queuing this sprite.
05:9B81   8   8   BRA $05:9B9F
```

### 05:9B9F

Submit Kaiser and mirror the three mode bytes.

```asm
; Source    M   X   Instruction       Interpretation
05:9B9F   8   8   JSL $02D636       ; The visible distinction from Cap is CPU order. Actual PPU output remains unmeasured.
05:9BA3   8   8   LDA $01
05:9BA5   8   8   STA $1F54         ; Expose +$01..03 through $1F54..56.
05:9BA8   8   8   LDA $02
05:9BAA   8   8   STA $1F55
05:9BAD   8   8   LDA $03
05:9BAF   8   8   STA $1F56
05:9BB2   8   8   JML $04B94A       ; End the primary actor slice. Children can scan the same weapon pool later.
```

### 04:CB74

The scanner has a separate timer gate before any rectangle comparison.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Clear V and select wide indexes. The accumulator stays byte-sized.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F          ; Consume HP dirty bit 7 before the early checks.
04:CB7A   8  16   STA $27
04:CB7C   8  16   BEQ $04:CBBF
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; A nonzero +$30 still vetoes scanning after +$28 is restored.
04:CB82   8  16   LDA $0E           ; The visibility byte must also be nonzero.
04:CB84   8  16   BEQ $04:CBBF
```

### 04:CBA2

These columns terminate the scanner instead of reading their damage bytes.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C          ; The earlier ID $12 branch has its own +$2F gate.
04:CBA4   8  16   BEQ $04:CBBF
04:CBA6   8  16   CMP #$15          ; IDs $0C and $15 exit before collision.
04:CBA8   8  16   BEQ $04:CBBF
04:CBAA   8  16   JSL $04CC5C       ; X identifies the weapon. C set on return selects the row reader.
04:CBAE   8  16   BCC $04:CBB3
04:CBB0   8  16   JMP $CEDC         ; Continue with D on the target and an intact 16-bit slot address.
```

### 04:CBBF

Normalize the neutral exit.

```asm
; Source    M   X   Instruction       Interpretation
04:CBBF   8  16   SEP #$30          ; Return byte widths. LDA sets Z and clears N.
04:CBC1   8   8   LDA #$00
04:CBC3   8   8   RTL
```

### 04:CEEC

Review the two Sigma row offsets and reachable column intervals.

```asm
; Source    M   X   Instruction       Interpretation
04:CEEC  16  16   LDA $28           ; The preceding instructions cached the 8-bit weapon ID as a zero-extended word at $0000.
04:CEEE  16  16   AND #$00FF
04:CEF1  16  16   ASL A
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Relative words for rows $1F and $20 are $0494 and $04BA. DBR=$06.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the weapon column to the byte displacement, with no additional scaling.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Remember the selector, independently of the weapon address in $1F30.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004         ; Initialize the numeric result to one.
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA
04:CF0E   8  16   LDA $E4A5,Y       ; Read a byte. $80 invokes the special action at $04:CFEC in both tested rows.
04:CF11   8  16   BPL $04:CF22
```

### 04:CF13

Special response for $80.

```asm
; Source    M   X   Instruction       Interpretation
04:CF13   8  16   STX $0000         ; Save the weapon pointer, then pass index zero for this response.
04:CF16   8  16   AND #$7F
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; Indexed JSR reads its pointer in bank $04 even with DBR=$06.
04:CF1C   8  16   LDX $0000
04:CF1F   8  16   JMP $CFA3         ; Bypass numerical subtraction and the HP update flag.
```

### 04:CFEC

The reflection path returns a neutral hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CFEC   8  16   LDX $0000         ; Recover the slot address saved at $04:CF13.
04:CFEF   8  16   LDA #$04
04:CFF1   8  16   STA $0001,X       ; Mode four, substate zero. The weapon can process this on its own pass.
04:CFF4   8  16   STZ $0002,X
04:CFF7   8  16   LDA $000A,X
04:CFFA   8  16   CMP #$12
04:CFFC   8  16   BEQ $04:D007      ; Kaiser reflects ID $12 but leaves its +$30 untouched.
04:CFFE   8  16   INC $0030,X
04:D001   8  16   LDA #$2A
04:D003   8  16   JSL $018000
04:D007   8  16   STZ $0004         ; Clear the ordinary result.
04:D00A   8  16   INC $0005         ; Set the secondary result consumed before returning through $04:CFE2.
04:D00D   8  16   RTS
```

### 04:CF22

The accepted zero is different from reflection.

```asm
; Source    M   X   Instruction       Interpretation
04:CF22   8  16   BNE $04:CF27
04:CF24   8  16   STZ $0004         ; Column $25 in either row clears the numeric result but continues through the subtraction.
04:CF27   8  16   LDA $1F2F
04:CF2A   8  16   CMP #$19
04:CF2C   8  16   BEQ $04:CF32
04:CF2E   8  16   CMP #$1A
04:CF30   8  16   BNE $04:CF38
04:CF32   8  16   LDA #$34
04:CF34   8  16   JSL $018000
04:CF38   8  16   LDA $27           ; Clear the HP update bit and subtract the unsigned row byte in binary mode.
04:CF3A   8  16   AND #$7F
04:CF3C   8  16   SEC
04:CF3D   8  16   SBC $E4A5,Y
04:CF40   8  16   BMI $04:CF5C      ; Negative or zero result diverts to lethal handling.
04:CF42   8  16   BEQ $04:CF5C
04:CF44   8  16   STA $27           ; A positive remainder, including 32 minus zero, is retained.
```

### 04:CF7B

ID four takes the next column as the linked amount.

```asm
; Source    M   X   Instruction       Interpretation
04:CF7B   8  16   SEP #$20
04:CF7D   8  16   INY               ; Advance Y from column 4 to 5. Both actors use 8 then 4.
04:CF7E   8  16   LDA $E4A5,Y
04:CF81   8  16   STA $33           ; The receiver uses this value at $02:DE21 when the attachment sets HP bit 6.
04:CF83   8  16   LDA #$44
04:CF85   8  16   STA $30           ; Initially block the scanner for 68 visits.
04:CF87   8  16   BRA $04:CF93
```

### 04:CF93

Establish the mode and weapon backlink, then set HP bit 7.

```asm
; Source    M   X   Instruction       Interpretation
04:CF93   8  16   LDA #$0A
04:CF95   8  16   STA $01           ; Mode $0A. The actor's action bytes stay intact.
04:CF97   8  16   REP #$20
04:CF99  16  16   TDC
04:CF9A  16  16   STA $0038,X       ; The target D is stored in the weapon's +$38 word.
04:CF9D  16  16   SEP #$20
04:CF9F   8  16   LDA #$80
04:CFA1   8  16   TSB $27           ; HP update flag is distinct from the linked pulse flag.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-05979c.md`
- `docs/parity/native-code/x3/x3-shared-02ddfe.md`
- `docs/parity/native-code/x3/x3-boss-damage.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-04.md`
- `docs/parity/native-code/x3/x3-actor-44.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/CapSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/KaiserSigma.cs`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp/Engine/Entities/Weapons/BusterWeapon.cs`
- `XSharp/Engine/Entities/Weapons/X3SaberWeapon.cs`
- `XSharp/Engine/Players/X3SaberBeamControl.cs`
- `XSharp/Engine/Players/X3SaberDamageData.g.cs`
- `XSharp.Tests/SaberControlTests.cs`

## Open questions

- Regression. test_x3_sigma_hits.py reuses the final refill setup from test_x3_sigma_defeat.py. Cap comes from event 30 on decimal stage 13. Kaiser starts at linked setup. The fixed camera and supplied weapon stock skip opening text, charging and transition timing. Cap omits the $05:94A4 allocation of $2C/00. Its attack therefore has no shield at $1318. The unblocked hit coordinates and times below must not be inferred for a guarded opener. Kaiser keeps its three children.
- Equal-box control. For each of 38 selectors the same overlapping projectile rectangle is injected independently against each body with 32 HP. Cap gives 32 positive and 3 reflected outcomes. Kaiser gives 13 positive and 22 reflected. Each has one accepted zero and two excluded IDs. This measures receiver policy only. It does not imply that every weapon can generate that overlap.
- Timing. Column 1 again at ages 1 and 59 consumes the projectile without damage. At age 60 $02:DF87 restores the live row before the scan, so the next overlapping point already counts. An attached wave has its own timer and suppresses that early reopening.
- Exposed-body room input. From X=1856, Y=2735 on the floor or Y=2580 already airborne, a t1 Shot with stock launches a real ID 4 at t15 or t16. Define H as Cap t25 or Kaiser t23. HP 32 becomes 24. On H+1 the weapon changes to ID 5. From H+16 the attachment follows the body's preceding position. $01:8F04 precedes $02:DE1C at ages 29, 44, 59 and 74, leaving 20, 16, 12 and 12 HP. $01:8F23 clears the amount on the fourth pulse. The receiver reloads +$30 to 32 even then.
- The weapon leaves at H+75. Separate forced overlaps still fail at age 105 and succeed at 106. In the uninterrupted Cap route hold Jump t73..94 and press Shot again on t106. The ID 0 pellet scores 12 to 11 at t131 while the mode is still $0A. The mode becomes 2 at t132. An edge at 105 instead misses through 132. An edge at 115 hits on 132.
- Kaiser geometry. Change only initial airborne Y from 2596 to 2597. The former wave reaches body $0D18 on t23. The latter reflects one visit earlier against $0DD8 (ID $44 subtype 2, row $0D). Grounded Y=2735 reaches $0D58 (subtype 4) at t21. These are supplied poses, not a route through the prior battle.
- Exposed Cap buster control. Clear the arm and stock bytes before t1. Holding Shot gives a pellet on t1, subtracting one on t19. Release on t81 after counter 79 for an ID 1 hit on t103 (31 to 30), or t82 after counter 80 for ID 3 on t98 (31 to 29). Only the pad history differs after t80.
- XSharp. X3SaberDamageData.StandardBoss agrees on 16, 8 and 4 for IDs 2, 4 and 5. SaberControlTests counts terminals 28, 43, 58 and 73 after Hit. The CPU anchor here includes an earlier impact visit. A receiver still needs the final zero pulse's timer behavior. Base Boss.OnTakeDamage uses 2 and 3 for the two charged buster kinds. This comparison is scoped to the inherited policy. The reviewed CapSigma and KaiserSigma classes are empty and no dedicated X3 binding is apparent in the two rosters. Verify dispatch and actor order before treating any of these as live managed battle behavior.
- Open. Determine natural entry trajectories for the prepared airborne shots and measure on hardware or an emulator with video submission. No conclusions about exact palette frames, cross-title battles or audio timing follow from these CPU probes.
