# X3 — Z-Saber action clocks, falling speed and weapon scan order

$04:9C1E (headerless file offset $021C1E). The vertical limit is tested before gravity, on visits that also advance the air script. A continuous slash by X advances 52 times. The ground version advances on entry, the air version starts one player visit later. Failure to allocate the blade leaves 16-bit indices until the breath check. A successful wave can also wait a visit if the free record has already passed in the weapon sweep. test_x3_saber_motion.py checks these paths in the pinned X3 USA image, including an actual stage $0B floor. This extends the stock, blade and beam reviews with player motion and execution order.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D=$09D8 | +$02 | 2 | Action and phase. Ground $5C or air $5E is already selected when the active player dispatches. | `04:823F`, `04:8241` |
| Player | +$0F | 1 | Old bit six enables the blade attempt. Negative completes the action. The low nibble is the resume index. | `04:9550`, `04:9BF9`, `04:9C10` |
| Player | +$1C | 2 | Signed upward-positive velocity in subpixels. The dry cap applies before the $40 gravity decrement. | `04:9C22`, `04:9C26`, `04:9C2A` |
| Player | +$5F | 2 | Limit word, supplied as $FA80 in the room and isolated controls. | `04:9C20` |
| Player | +$69 | 1 | Direction contribution for the final player appearance byte. A right-facing control supplies $40. | `04:80B8` |
| Player | +$B7 | 1 | Ready stock for this shot. Also participates in the notification gate alongside +$8F. | `04:AF4C`, `04:AF4E` |
| Low WRAM | $09CC | 1 | Prior frame counter used modulo 16. | `04:AF59`, `04:AF5C` |
| Low WRAM | $1F44 | 2 | The action sets only the family byte. Hitbox selection for X can also see $1F45. | `04:9562`, `04:9C0B`, `01:8D70`, `01:8DEE` |
| Blade D | +$3A | 2 | Attempt count followed by the last tested animation flags. Failure still increments the count. | `01:8D56`, `01:8D58`, `01:8D6A` |
| Blade D | +$3C | 1 | Mirror of the low family byte for script changes. | `04:955F`, `04:9C08`, `01:8D73`, `01:8D77` |
| Wave record | +$00 | 2 | The allocator tests a word. The low active byte precedes the high phase, sometimes by a full pass. | `01:8E0D`, `01:8E4D` |
| Wave record | +$08 | 2 | Prior integer blade Y. The fractional byte is not copied by this instruction. | `01:8E34`, `01:8DA2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:82A7` | `EA 94` | `04` | `04:94EA` | `04:8241` | Ground action $5C. |
| `04:82A9` | `2F 9B` | `04` | `04:9B2F` | `04:8241` | Air action $5E. |
| `04:AF63` | `2B 80 01` | encoded | `01:802B` | `04:AF62` | Write the CPU command pair. |
| `04:9555` | `C4 D8 02` | encoded | `02:D8C4` | `04:9554` | Scan the weapon records for a ground blade. |
| `04:955B` | `DC 9C` | `04` | `04:9CDC` | `04:955A` | Initialize the ground record. |
| `04:9568` | `FB B8` | `04` | `04:B8FB` | `04:9567` | Consume duration on this visit, including the failure route. |
| `04:9BFE` | `C4 D8 02` | encoded | `02:D8C4` | `04:9BFD` | Scan for an airborne blade. |
| `04:9C04` | `DC 9C` | `04` | `04:9CDC` | `04:9C03` | Same record writer. |
| `04:9C19` | `5B A7` | `04` | `04:A75B` | `04:9C18` | Terminal air transition. |
| `04:9C1C` | `FB B8` | `04` | `04:B8FB` | `04:9C1B` | Advance before motion. |
| `04:9C2B` | `6C B8` | `04` | `04:B86C` | `04:9C2A` | Gravity wrapper. |
| `04:9C2E` | `40 B5` | `04` | `04:B540` | `04:9C2D` | Horizontal offset after integration. |
| `04:B86D` | `F8 D6 02` | encoded | `02:D6F8` | `04:B86C` | Integrate the slot velocities. |
| `04:8249` | `00 A6` | `04` | `04:A600` | `04:8248` | Common action tail. |
| `04:8089` | `80 B3` | `04` | `04:B380` | `04:8088` | Breath check ends in SEP #$30. |
| `01:8D68` | `07 8E` | `01` | `01:8E07` | `01:8D67` | Attempt a wave. |
| `01:8D8D` | `C2 8D` | `01` | `01:8DC2` | `01:8D8C` | Conditional hitbox update. |
| `01:8E08` | `C4 D8 02` | encoded | `02:D8C4` | `01:8E07` | Reuse the free-record scan. |
| `01:8EA7` | `F3 D7 02` | encoded | `02:D7F3` | `01:8EA6` | Wave translation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:AF42

Notification gate following the palette countdown. D=$09D8, DBR=$06, M8/X8 and decimal clear.

```asm
; Source    M   X   Instruction       Interpretation
04:AF42   8   8   LDA $5B
04:AF44   8   8   CMP #$01          ; Only phase one reaches the checks below. A zero phase reaches $AF42 directly from $AF15.
04:AF46   8   8   BNE $04:AF66
04:AF48   8   8   LDA $8E           ; Require the separate block byte to be zero.
04:AF4A   8   8   BNE $04:AF66
04:AF4C   8   8   LDA $8F
04:AF4E   8   8   ORA $B7           ; Either +$8F or stored +$B7 suffices.
04:AF50   8   8   BEQ $04:AF66
04:AF52   8   8   LDA $09FF
04:AF55   8   8   AND #$7F          ; The high HP bit alone does not enable the request.
04:AF57   8   8   BEQ $04:AF66
04:AF59   8   8   LDA $09CC
04:AF5C   8   8   AND #$0F          ; Require a multiple of 16 in the prior frame byte.
04:AF5E   8   8   BNE $04:AF66
04:AF60   8   8   LDA #$07
04:AF62   8   8   JSL $01802B       ; Append command pair 07 00. An initial queue index of 30 wraps to zero in the gate test.
04:AF66   8   8   RTS               ; Return with no queue access on every failed condition.
```

### 04:823F

Active player dispatch after the charge logic. M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; With a ready X stock and Shot edge, $04:AEF4 clears the stock and leads to $A881 or $A896 before this load.
04:8241   8   8   JSR ($824B,X)     ; Use the action as an unscaled byte offset. Ground enters through $94EA and air through $9B2F.
```

### 04:9550

Ground control on the original player record.

```asm
; Source    M   X   Instruction       Interpretation
04:9550   8   8   BIT $0F           ; BIT transfers the old marker bit six to V. On visit six the script publishes $42 after this test.
04:9552   8   8   BVC $04:94DC
04:9554   8   8   JSL $02D8C4       ; Visit seven. Return with M8/X16 and Z set only if a header word was free.
```

### 04:9558

Ground allocation result.

```asm
; Source    M   X   Instruction       Interpretation
04:9558   8  16   BNE $04:9567      ; A full pool branches over the SEP. The join at $9567 then has X16.
04:955A   8  16   JSR $9CDC         ; Write ID two, character subtype and the active byte. There is no weapon update in this call.
04:955D   8  16   LDA #$00
04:955F   8  16   STA $003C,X       ; Ground family zero in blade +$3C and global low byte.
04:9562   8  16   STA $1F44
04:9565   8  16   SEP #$10          ; The successful route restores X8 before the script tick.
```

### 04:9567

Failed allocation variant. With free space this instruction runs in M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
04:9567   8  16   JMP $B8FB         ; The tail call consumes the script marker even when the blade could not be created.
```

### 04:9BF9

Air control after the environmental checks.

```asm
; Source    M   X   Instruction       Interpretation
04:9BF9   8   8   BIT $0F           ; Test the prior bit six before advancing. The uninterrupted air visit is eight.
04:9BFB   8   8   BVC $04:9C10
04:9BFD   8   8   JSL $02D8C4       ; Same header scan and Z convention as the ground route.
```

### 04:9C01

Air allocation result.

```asm
; Source    M   X   Instruction       Interpretation
04:9C01   8  16   BNE $04:9C10      ; On failure enter the terminal test with X16.
04:9C03   8  16   JSR $9CDC
04:9C06   8  16   LDA #$07
04:9C08   8  16   STA $003C,X       ; The air blade has family seven.
04:9C0B   8  16   STA $1F44         ; Only the low byte at $1F44 is written.
04:9C0E   8  16   SEP #$10
```

### 04:9C10

Air terminal test. X16 on failed allocation is also valid here.

```asm
; Source    M   X   Instruction       Interpretation
04:9C10   8   8   LDA $0F
04:9C12   8   8   BPL $04:9C1B      ; The old negative flag ends the action before another script or velocity change.
04:9C14   8   8   LDA #$04
04:9C16   8   8   TSB $87           ; Set player +$87 bit two.
04:9C18   8   8   JMP $A75B         ; Return to action eight in the uninterrupted air test.
```

### 04:9C1B

Continue with one script advance.

```asm
; Source    M   X   Instruction       Interpretation
04:9C1B   8   8   JSR $B8FB         ; The status-saving helper preserves either index width. It can publish $8D on the last moving visit.
```

### 04:9C1E

Post-animation motion. Shown for successful or ordinary updates. Failed allocation carries X16 throughout this block.

```asm
; Source    M   X   Instruction       Interpretation
04:9C1E   8   8   REP #$20          ; Use a word accumulator and keep the incoming index width.
04:9C20  16   8   LDA $5F           ; Load the signed upward-positive limit. The dry test uses $FA80.
04:9C22  16   8   CMP $1C           ; Set N from the low 16 bits of limit minus speed. CMP does not set V.
04:9C24  16   8   BMI $04:9C28      ; Skip the store if negative. Use the N-only test also for synthetic overflow cases.
04:9C26  16   8   STA $1C           ; Equal and greater falling magnitudes take the store in the ordinary range.
04:9C28  16   8   SEP #$20
04:9C2A   8   8   JSR $B86C         ; Subtract gravity then integrate. $FA80 becomes $FA40, moving 1472 subpixels downward.
04:9C2D   8   8   JMP $B540         ; Tail-call the additional horizontal displacement, including its signed high-byte extension.
```

### 04:B86C

Gravity bridge.

```asm
; Source    M   X   Instruction       Interpretation
04:B86C   8   8   JSL $02D6F8       ; The $02:D6F8 helper saves status and returns with the caller widths.
04:B870   8   8   RTS
```

### 04:8244

Return to the indexed caller. Failed allocation variant.

```asm
; Source    M   X   Instruction       Interpretation
04:8244   8  16   LDA #$29
04:8246   8  16   TRB $AC           ; Clear selected bits independently of X.
04:8248   8  16   JMP $A600         ; The failure trace retains X16 through the next player cleanup.
```

### 04:807A

Player cleanup. X16 shown on failed allocation. Ordinary visits have X8.

```asm
; Source    M   X   Instruction       Interpretation
04:807A   8  16   REP #$20          ; Widen only A.
04:807C  16  16   STZ $9C           ; Clear both adjacent words at +$9C and +$9E.
04:807E  16  16   STZ $9E
04:8080  16  16   SEP #$20
04:8082   8  16   STZ $2C           ; Restore the extra contact byte to zero after its use at $04:8010.
04:8084   8  16   LDA $65
04:8086   8  16   STA $66           ; Keep the just sampled +$65 as the next comparison byte.
04:8088   8  16   JSR $B380         ; The dry breath check reaches $04:B3C1 with either index width.
```

### 04:B3C1

Width join on the failed route.

```asm
; Source    M   X   Instruction       Interpretation
04:B3C1   8  16   SEP #$30          ; SEP explicitly restores byte indices before the final appearance checks.
04:B3C3   8   8   RTS
```

### 04:80AC

Finish the appearance update.

```asm
; Source    M   X   Instruction       Interpretation
04:80AC   8   8   LDA #$08
04:80AE   8   8   TRB $7E           ; Clear +$7E bit three.
04:80B0   8   8   STZ $19
04:80B2   8   8   LDA $11
04:80B4   8   8   AND #$0F          ; Preserve only the low nibble from the previous byte.
04:80B6   8   8   ORA $A2
04:80B8   8   8   ORA $69           ; Merge the two local bytes. The room control puts direction bit six in +$69.
04:80BA   8   8   STA $11           ; The later blade samples the rebuilt direction.
04:80BC   8   8   PLD               ; Restore caller D.
```

### 04:80BD

Restore P.

```asm
; Source    M   X   Instruction       Interpretation
04:80BD   8   8   PLP               ; Both M and X return to the saved values, independently of allocation.
```

### 04:80BE

Outer return.

```asm
; Source    M   X   Instruction       Interpretation
04:80BE   8   8   RTL               ; The test calls the player in byte mode with D zero and DBR six.
```

### 01:8D54

Later weapon sweep. D=$10D8 or $1118 for the blade. M8/X8, DBR six.

```asm
; Source    M   X   Instruction       Interpretation
01:8D54   8   8   LDA $0F
01:8D56   8   8   CMP $3B           ; The beam marker must differ from the previous flags byte.
01:8D58   8   8   STA $3B           ; Consume it before allocation.
01:8D5A   8   8   BEQ $01:8D6C
01:8D5C   8   8   BIT #$40          ; Require old bit six.
01:8D5E   8   8   BEQ $01:8D6C
01:8D60   8   8   LDA $1FD1
01:8D63   8   8   BIT #$02          ; Only arm bit one permits this attempt.
01:8D65   8   8   BEQ $01:8D6C
01:8D67   8   8   JSR $8E07         ; At t15 on the ground or t16 in air, +$05 and +$08 still hold the previous owner sample.
01:8D6A   8   8   INC $3A           ; Increment the attempt byte on either return.
```

### 01:8D6C

The family selector here is one byte.

```asm
; Source    M   X   Instruction       Interpretation
01:8D6C   8   8   LDA $0B
01:8D6E   8   8   BMI $01:8D84
01:8D70   8   8   LDA $1F44         ; The neighbour $1F45 cannot change this byte comparison.
01:8D73   8   8   CMP $3C
01:8D75   8   8   BEQ $01:8D84
01:8D77   8   8   STA $3C
01:8D79   8   8   LDA $0F
01:8D7B   8   8   AND #$0F
01:8D7D   8   8   CLC
01:8D7E   8   8   ADC $3C
01:8D80   8   8   JSL $04B967       ; Re-select the script only on a changed family in the two ordinary cases.
01:8D84   8   8   JSL $04B94A
01:8D88   8   8   JSL $04BCA2
01:8D8C   8   8   JSR $8DC2         ; The subsequent hitbox selector uses a wider access.
```

### 01:8D8F

Main player origin for subtypes zero and two.

```asm
; Source    M   X   Instruction       Interpretation
01:8D8F   8   8   REP #$30          ; Load D-independent player address in X before copying coordinates.
01:8D91  16  16   LDA $0A
01:8D93  16  16   BMI $01:8D9A
01:8D95  16  16   LDX #$09D8
01:8D98  16  16   BRA $01:8D9D
```

### 01:8D9D

Copy after the beam attempt.

```asm
; Source    M   X   Instruction       Interpretation
01:8D9D  16  16   LDA $0005,X       ; Only integer X and Y are copied.
01:8DA0  16  16   STA $05
01:8DA2  16  16   LDA $0008,X       ; On visit 16 in air the new room-relative Y is 110. The wave already has 106.
01:8DA5  16  16   STA $08
01:8DA7  16  16   SEP #$30
01:8DA9   8   8   JML $02D636       ; Queue the synchronized blade through the normal area test.
```

### 01:8DEE

X hitbox selection after masking subtype. A16, X8.

```asm
; Source    M   X   Instruction       Interpretation
01:8DEE  16   8   LDA $1F44         ; Read a word. A nonzero high neighbour redirects this branch even if the low byte and family are both zero.
01:8DF1  16   8   BNE $01:8DF8
01:8DF3  16   8   LDA #$B817        ; Ground hitbox base for X with a zero word.
01:8DF6  16   8   BRA $01:8DFD
```

### 01:8DF8

Nonzero word for X.

```asm
; Source    M   X   Instruction       Interpretation
01:8DF8  16   8   LDA #$B827        ; The synthetic neighbour case keeps image zero but selects $B827.
01:8DFB  16   8   BRA $01:8DFD
```

### 01:8DFD

Store adjusted hitbox only on the enabled route.

```asm
; Source    M   X   Instruction       Interpretation
01:8DFD  16   8   CLC               ; Add four times the low nibble and return in byte mode.
01:8DFE  16   8   ADC $0000
01:8E01  16   8   STA $20
01:8E03  16   8   SEP #$20
01:8E05   8   8   RTS
```

### 01:8E07

Wave allocation during the blade visit.

```asm
; Source    M   X   Instruction       Interpretation
01:8E07   8   8   JSL $02D8C4       ; Same nine-slot search, now starting inside the ascending dispatcher.
```

### 01:8E0B

Wave allocation result.

```asm
; Source    M   X   Instruction       Interpretation
01:8E0B   8  16   BNE $01:8E37      ; Failure jumps to SEP #$30 without changing the destination.
01:8E0D   8  16   INC $0000,X       ; Set header low byte one. The high byte remains zero until the wave runs.
01:8E10   8  16   LDA #$04
01:8E12   8  16   STA $000A,X       ; Install weapon ID four.
01:8E15   8  16   LDA $11
01:8E17   8  16   STA $0011,X       ; Use blade direction for the new record.
01:8E1A   8  16   LDA $12
01:8E1C   8  16   STA $0012,X
01:8E1F   8  16   REP #$20
```

### 01:8E21

Integer origin and return.

```asm
; Source    M   X   Instruction       Interpretation
01:8E21  16  16   LDA #$FFE0
01:8E24  16  16   BIT $10           ; A word BIT tests the bit-six direction flag in +$11 via V.
01:8E26  16  16   BVC $01:8E2C
01:8E28  16  16   EOR #$FFFF
01:8E2B  16  16   INC A
01:8E2C  16  16   CLC
01:8E2D  16  16   ADC $05           ; Add 32 to the old X when right-facing or subtract 32 when left-facing.
01:8E2F  16  16   STA $0005,X
01:8E32  16  16   LDA $08
01:8E34  16  16   STA $0008,X       ; Copy old integer Y before the blade follows its owner.
01:8E37  16  16   SEP #$30          ; Restore both widths on success and on the failed short route.
01:8E39   8   8   RTS
```

### 01:8E4B

First wave visit. D is the allocated weapon address.

```asm
; Source    M   X   Instruction       Interpretation
01:8E4B   8   8   LDA #$02
01:8E4D   8   8   STA $01           ; Initialize to phase two. The weapon sweep has passed $10D8 when the blade is at $1118.
01:8E4F   8   8   STZ $30
01:8E51   8   8   INC $0A0D         ; These counts rise at initialization, after the allocator has set the header low byte.
01:8E54   8   8   INC $0A55
```

### 01:8E9B

First moving or retiring visit.

```asm
; Source    M   X   Instruction       Interpretation
01:8E9B   8   8   LDA $0E           ; A cleared area byte from the prior pass sets phase ten without another eight-pixel move.
01:8E9D   8   8   BNE $01:8EA6
01:8E9F   8   8   LDA #$0A
01:8EA1   8   8   STA $01
01:8EA3   8   8   STZ $02
01:8EA5   8   8   RTL
```

### 01:8EA6

Wave still in the area.

```asm
; Source    M   X   Instruction       Interpretation
01:8EA6   8   8   JSL $02D7F3       ; Move before updating animation and the area byte.
01:8EAA   8   8   JSL $04B94A
01:8EAE   8   8   JSL $04BCA2
01:8EB2   8   8   JML $02D636
```

## Sources

- `docs/parity/native-code/x3/x3-z-saber.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-5b.md`
- `docs/parity/native-code/x3/x3-shared-04a873.md`
- `docs/parity/native-code/x3/x3-shared-00e49e.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-service-04c988.md`
- `docs/parity/native-code/x3/x3-air-dash.md`
- `docs/parity/native-code/x3/x3-pool-f527-0c.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-02.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-04.md`
- `XSharp/Engine/Players/X3SaberActionControl.cs`
- `XSharp/Engine/Players/X3SaberAnimation.cs`
- `XSharp/Engine/Players/X3SaberMeleeControl.cs`
- `XSharp/Engine/Players/X3SaberBeamControl.cs`
- `XSharp/Engine/Entities/PlayerSaber.cs`
- `XSharp/Engine/Entities/Weapons/X3SaberWeapon.cs`
- `XSharp/Engine/PlayerTechniques.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Tests/SaberControlTests.cs`
- `XSharp.Physics/VerticalPhysics.cs`
- `XSharpShared/Engine/Consts.cs`
- `XSharpShared/Engine/PlayerPhysicsProfile.cs`
- `XSharpShared/Engine/MegaManX3PhysicsProfile.cs`

## Open questions

- Regression. Start at (2658,1951) on the floor or (2658,1872) in air with selector zero and supplied +$B7=$D1 after the other stocks. Pulse Shot on player visit one through $00:E49E. X emits and completes at visits 7 and 53 on ground or 8 and 54 in continuous air. Zero with +$B6=2 and stock two reaches 7 and 44 or 8 and 45. Neither fixture replays the preceding charge.
- The airborne X emits at advance seven and motion seven, with 1792 subpixels of displacement and downward velocity 448. Completion retains the 52nd motion result, 60352 and 1472. The separate stage $0B run uses $00:9C40 through the boundary before $00:9C54. It supplies the camera at (2560,1792) and the foreground, and tests contact on 25, resume nine on 26 and completion on 57. These are CPU visits without PPU or room event playback.
- Jump pulses on ground visit seven or eight preserve resume two or three. The resulting single emissions are on nine or seven. Supplied landing on air visit eight or nine gives one emission on nine or eight. All four finish on 55. The unsupported buster control at entry reaches the same $0553 impulse as a simultaneous Jump edge. Other weapon selectors, policy overrides and underwater limits remain separate.
- Capacity. Nine occupied header words suppress the blade once. Freeing the first on the next visit cannot replay the marker. With a blade at $1118 and arm bit set, a single free slot at $1158 starts the wave on 15 and moves on 16. A single free $10D8 starts on 16 and moves on 17. With no space on 15 the count reaches one but a free slot on 16 sees no retry. High-byte-only occupancy and nonzero $1F45 are deliberate diagnostic controls. Their natural occurrence needs an independent play trace.
- XSharp. SaberControlTests currently expects emission on eight and completion on 54 for both postures. X3SaberActionControl.Step returns DeferredMotion on a landed pending entry without Jump. The native $94F5 path advances immediately. VerticalPhysics.Step with the dry profile also limits the uninterrupted downward motion to 5.75 pixels. The native instruction tests the speed before gravity, so verify other profiles independently.
- X3SaberMeleeControl counts failed attempts and uses a Boolean family for its hitbox. X3SaberWeapon keeps the previous origin until Sync and requests initialization in the current update. Compare BaseEngine.InitializeLateSpawns with the earlier-slot control before claiming full allocator parity. Neither target attachment nor damage is inferred from these empty-room visits. X1 and X2 use different secret techniques and are outside this action trace.
