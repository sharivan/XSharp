# X2 — Neo Sigma projectile $30 contact, horizontal shot and ordered fan

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Hostile pool $FA37 has no direct event rows. Stage 05 index 50 is the type 3 parent Neo Sigma. Its three ID $30 requests use the same first-free allocator. The contact child has only one overlap opportunity before its second advance sets the terminal marker. The horizontal shot changes sequences on moves 3 and 15. Five fan children occupy ascending slots with descending ordinals. Counting the first fan update after initialization as 1, uninterrupted launches occur on visits 34, 50, 66, 82 and 98. Because lower ordinals update later in the pass, the next ordinal has already missed its chance to decrement. The body can observe the fifth launch that same pass. With fewer than five free slots and no intervention the allocator never creates ordinal 0, leaving the local parent wait without a path to 5.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile at D, stride $40 | +$00 | 1 | Active byte. The producer increments a zero slot to one, so restricted processing normally pauses these projectiles. | `80:D162`, `80:D188`, `2A:E5B1` |
| Projectile at D, stride $40 | +$01 | 1 | State byte offset 0 initializes, 2 updates and 4 releases. Each parameter has a separate table. | `2A:EC57`, `2A:ED03`, `2A:ED99`, `2A:EE5F`, `2A:ED57` |
| Projectile at D, stride $40 | +$02 | 1 | Action offset within the current parameter. Zeroed by the common initializer. | `2A:EE61`, `2A:EC84`, `2A:ED48`, `2A:EDD5` |
| Projectile at D, stride $40 | +$0A | 1 | Local projectile ID $30, independent of stage event IDs. | `80:D1BA`, `2A:E5B7` |
| Projectile at D, stride $40 | +$0B | 1 | Parameter 0 checks contact, 2 travels horizontally, 4 joins the ordered fan. | `2A:EC4C`, `2A:E5BD` |
| Projectile at D, stride $40 | +$0E | 1 | Visibility byte. The walker clears bit 7 before the child tests contact. | `80:D1B8`, `2A:ED4D`, `2A:EDDE` |
| Projectile at D, stride $40 | +$0F | 1 | Sequence marker. Sign ends selected phases, and low seven bits give a hitbox byte offset during horizontal action 2. | `2A:EC78`, `2A:EC8F`, `2A:ED68`, `2A:ED7F`, `2A:EE66` |
| Projectile at D, stride $40 | +$11 | 1 | Orientation in bit 6. Parent flags are copied, then incremented twice in parameters 2 and 4. | `2A:E5D2`, `2A:EEC5`, `2A:ED16`, `2A:EE84` |
| Projectile at D, stride $40 | +$20 | 2 | DB $06 hitbox address. Contact uses $E231 and the other two initially use $E236. | `2A:EC70`, `2A:ED3D`, `2A:EE6E`, `2A:EDB9` |
| Projectile at D, stride $40 | +$3A | 2 | Saved player X during contact. Advanced by a signed eight-pixel step. | `2A:ECB3`, `2A:EE92`, `2A:EE94` |
| Projectile at D, stride $40 | +$3C | 2 | Saved player Y minus 16. Each actual step subtracts another four. | `2A:ECBC`, `2A:EE99`, `2A:EE9F` |
| Player at $09D8 | +$5E | 1 | Response byte $0A36. Nonzero triggers the damage path on either contact phase. | `2A:EEA7` |
| Player at $09D8 | +$27 | 1 | Player HP at $09FF, masked to seven bits before either displacement phase. | `2A:ECC5`, `2A:ECE4` |
| Projectile at D, stride $40 | +$05 | 2 | Integer X inherited from parent. Motion adds +$1A using the fraction at +$04. | `2A:E5D9`, `2A:ED2C`, `08:DD6D` |
| Projectile at D, stride $40 | +$08 | 2 | Integer Y inherited from parent. Motion subtracts +$1C using the fraction at +$07. | `2A:E5DE`, `2A:ED34`, `08:DD72` |
| Projectile at D, stride $40 | +$12 | 1 | Visibility list offset. Parameter 4 starts at 6 and clears it on the tenth move. | `2A:EE4D`, `2A:EDAA`, `2A:EDF6` |
| Projectile at D, stride $40 | +$16 | 1 | Inherited sequence group used by the sequence service. | `2A:E5CD`, `2A:EC67`, `2A:EEC9` |
| Projectile at D, stride $40 | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Fan offsets start at -1024, -722, 0, 722 or 1024. | `2A:ED36`, `2A:EDCA`, `2A:EE29` |
| Projectile at D, stride $40 | +$1C | 2 | Signed vertical velocity, positive upward. Fan initial values are 0, 722, 1024, 722 and 0. | `2A:ED38`, `2A:EDD0`, `2A:EE2F` |
| Projectile at D, stride $40 | +$26 | 1 | Base contact amount, default 1, horizontal 6, fan 4. Parameter 0 instead supplies a separate damage input of 2. | `2A:EE51`, `2A:ED14`, `2A:EDAE`, `2A:EEAE` |
| Projectile at D, stride $40 | +$27 | 1 | Set to 1 for common contact eligibility. | `2A:EE53` |
| Projectile at D, stride $40 | +$37 | 1 | Ordinal 4 down to 0 in allocation order. Chooses the initial vector and controls eligibility to aim. | `2A:E5C3`, `2A:EDBB`, `2A:EE11` |
| Projectile at D, stride $40 | +$38 | 1 | Fan timer counts ten outward moves, eight stationary visits, then sixteen matched visits. | `2A:EDB2`, `2A:EDF2`, `2A:EDFA`, `2A:EE01`, `2A:EE07`, `2A:EE15` |
| Low WRAM $1F00 | +$60 | 1 | Shared ordinal reset before fan allocation. Each launch advances it once. The parent requires equality to 5. | `2A:E513`, `2A:EE0E`, `2A:EE19`, `2A:E535` |
| Type 3 parent at D, stride $40 | +$02 | 1 | Parent action. $02 approaches, $04 follows up, $06 requests a horizontal shot and $0A requests a fan. | `2A:E1BF`, `2A:E235`, `2A:E2AD`, `2A:E549` |
| Type 3 parent at D, stride $40 | +$03 | 1 | Parent substep. Zero at the combat return immediately redispatches the action. | `2A:E1C4`, `2A:E1C6`, `2A:E237`, `2A:E532` |
| Type 3 parent at D, stride $40 | +$27 | 1 | Raw parent HP used against threshold $10 when selecting the action distribution. | `2A:DF66`, `2A:E1E2` |
| Type 3 parent at D, stride $40 | +$34 | 1 | Parent recovery timer after horizontal and fan sequences. | `2A:E37A`, `2A:E381`, `2A:E53E`, `2A:E545` |
| Type 3 parent at D, stride $40 | +$38 | 1 | Player-position classification row for decision thresholds. Independent of the child countdown. | `2A:E6B5`, `2A:E1E8`, `2A:E201` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA97` | `88 FB` | `80` | `80:FB88` | `80:D1BE` | ID $30 in the projectile pool. Bank $80 mirrors $00 here. |
| `80:FB89` | `4C EC 2A` | encoded | `2A:EC4C` | `80:FB88` | Projectile bridge to the three-parameter handler. |
| `2A:EC51` | `57 EC` | `2A` | `2A:EC57` | `2A:EC4E` | Parameter $00. |
| `2A:EC53` | `03 ED` | `2A` | `2A:ED03` | `2A:EC4E` | Parameter $02. |
| `2A:EC55` | `99 ED` | `2A` | `2A:ED99` | `2A:EC4E` | Parameter $04. |
| `2A:EC5C` | `62 EC` | `2A` | `2A:EC62` | `2A:EC59` | Contact state $00. |
| `2A:EC5E` | `78 EC` | `2A` | `2A:EC78` | `2A:EC59` | Contact state $02. |
| `2A:EC60` | `90 EA` | `2A` | `2A:EA90` | `2A:EC59` | Contact state $04. |
| `2A:EC89` | `8F EC` | `2A` | `2A:EC8F` | `2A:EC86` | Contact action $00. |
| `2A:EC8B` | `C5 EC` | `2A` | `2A:ECC5` | `2A:EC86` | Contact action $02. |
| `2A:EC8D` | `E4 EC` | `2A` | `2A:ECE4` | `2A:EC86` | Contact action $04. |
| `2A:ED08` | `0E ED` | `2A` | `2A:ED0E` | `2A:ED05` | Horizontal state $00. |
| `2A:ED0A` | `42 ED` | `2A` | `2A:ED42` | `2A:ED05` | Horizontal state $02. |
| `2A:ED0C` | `90 EA` | `2A` | `2A:EA90` | `2A:ED05` | Horizontal state $04. |
| `2A:ED5A` | `60 ED` | `2A` | `2A:ED60` | `2A:ED4A` | Horizontal action $00. |
| `2A:ED5C` | `77 ED` | `2A` | `2A:ED77` | `2A:ED4A` | Horizontal action $02. |
| `2A:ED5E` | `90 ED` | `2A` | `2A:ED90` | `2A:ED4A` | Horizontal action $04. |
| `2A:ECA3` | `65 D8 08` | encoded | `08:D865` | `2A:ECA2` | Test the candidate at $09D8 with word X. |
| `2A:ECE1` | `84 EE 2A` | encoded | `2A:EE84` | `2A:ECE0` | Forward movement tail. |
| `2A:ED00` | `84 EE 2A` | encoded | `2A:EE84` | `2A:ECFF` | Reverse movement tail. |
| `2A:ED0F` | `BE EE 2A` | encoded | `2A:EEBE` | `2A:ED0E` | Horizontal setup long call. |
| `2A:ED9E` | `A4 ED` | `2A` | `2A:EDA4` | `2A:ED9B` | Fan state $00. |
| `2A:EDA0` | `D5 ED` | `2A` | `2A:EDD5` | `2A:ED9B` | Fan state $02. |
| `2A:EDA2` | `90 EA` | `2A` | `2A:EA90` | `2A:ED9B` | Fan state $04. |
| `2A:EDE6` | `EE ED` | `2A` | `2A:EDEE` | `2A:EDD7` | Fan action $00. |
| `2A:EDE8` | `01 EE` | `2A` | `2A:EE01` | `2A:EDD7` | Fan action $02. |
| `2A:EDEA` | `0E EE` | `2A` | `2A:EE0E` | `2A:EDD7` | Fan action $04. |
| `2A:EDEC` | `3E EE` | `2A` | `2A:EE3E` | `2A:EDD7` | Fan action $06. |
| `2A:EDA5` | `BE EE 2A` | encoded | `2A:EEBE` | `2A:EDA4` | Fan setup long call. |
| `2A:EE1D` | `6A DD 08` | encoded | `08:DD6A` | `2A:EE1C` | Aim toward player at the matched timer expiry. |
| `2A:ED43` | `13 D8 00` | encoded | `00:D813` | `2A:ED42` | Horizontal pre-move range test. |
| `2A:EE3F` | `13 D8 00` | encoded | `00:D813` | `2A:EE3E` | Fan pre-move range test. |
| `2A:EA91` | `67 DB 00` | encoded | `00:DB67` | `2A:EA90` | Release the projectile. |
| `2A:E5AC` | `1C DB 00` | encoded | `00:DB1C` | `2A:E5AB` | Allocate from the projectile pool. |
| `80:FC5C` | `54 FE` | `80` | `80:FE54` | `80:D225` | Type 3 parent ID $67. |
| `80:FE55` | `28 DF 2A` | encoded | `2A:DF28` | `80:FE54` | Parent bridge to the phase selector. |
| `2A:DF2D` | `35 DF` | `2A` | `2A:DF35` | `2A:DF2A` | Body phase $00. |
| `2A:DF2F` | `B0 E1` | `2A` | `2A:E1B0` | `2A:DF2A` | Body phase $02. |
| `2A:DF31` | `4E E5` | `2A` | `2A:E54E` | `2A:DF2A` | Body phase $04. |
| `2A:DF33` | `68 E5` | `2A` | `2A:E568` | `2A:DF2A` | Body phase $06. |
| `2A:DF3A` | `44 DF` | `2A` | `2A:DF44` | `2A:DF37` | Initial resource request. |
| `2A:E1D3` | `DF E1` | `2A` | `2A:E1DF` | `2A:E1C1` | Combat action $00. |
| `2A:E1D5` | `40 E2` | `2A` | `2A:E240` | `2A:E1C1` | Combat action $02. |
| `2A:E1D7` | `BF E2` | `2A` | `2A:E2BF` | `2A:E1C1` | Combat action $04. |
| `2A:E1D9` | `EF E2` | `2A` | `2A:E2EF` | `2A:E1C1` | Combat action $06. |
| `2A:E1DB` | `8A E3` | `2A` | `2A:E38A` | `2A:E1C1` | Combat action $08. |
| `2A:E1DD` | `EA E4` | `2A` | `2A:E4EA` | `2A:E1C1` | Combat action $0A. |
| `2A:E245` | `49 E2` | `2A` | `2A:E249` | `2A:E242` | Approach substep $00. |
| `2A:E247` | `7F E2` | `2A` | `2A:E27F` | `2A:E242` | Approach substep $02. |
| `2A:E2C4` | `C8 E2` | `2A` | `2A:E2C8` | `2A:E2C1` | Follow-through substep $00. |
| `2A:E2C6` | `E0 E2` | `2A` | `2A:E2E0` | `2A:E2C1` | Follow-through substep $02. |
| `2A:E2F4` | `00 E3` | `2A` | `2A:E300` | `2A:E2F1` | Horizontal substep $00. |
| `2A:E2F6` | `18 E3` | `2A` | `2A:E318` | `2A:E2F1` | Horizontal substep $02. |
| `2A:E2F8` | `2B E3` | `2A` | `2A:E32B` | `2A:E2F1` | Horizontal substep $04. |
| `2A:E2FA` | `4B E3` | `2A` | `2A:E34B` | `2A:E2F1` | Horizontal substep $06. |
| `2A:E2FC` | `5F E3` | `2A` | `2A:E35F` | `2A:E2F1` | Horizontal substep $08. |
| `2A:E2FE` | `81 E3` | `2A` | `2A:E381` | `2A:E2F1` | Horizontal substep $0A. |
| `2A:E4EF` | `F7 E4` | `2A` | `2A:E4F7` | `2A:E4EC` | Fan substep $00. |
| `2A:E4F1` | `0B E5` | `2A` | `2A:E50B` | `2A:E4EC` | Fan substep $02. |
| `2A:E4F3` | `35 E5` | `2A` | `2A:E535` | `2A:E4EC` | Fan substep $04. |
| `2A:E4F5` | `45 E5` | `2A` | `2A:E545` | `2A:E4EC` | Fan substep $06. |
| `2A:E2A9` | `A2 E5` | `2A` | `2A:E5A2` | `2A:E2A8` | Direct contact request, parameter 0. |
| `2A:E376` | `A2 E5` | `2A` | `2A:E5A2` | `2A:E375` | Horizontal tail request, parameter 2. |
| `2A:E523` | `A2 E5` | `2A` | `2A:E5A2` | `2A:E522` | Five parameter-4 fan attempts. |
| `2F:A1BC` | `22 F5 2F` | encoded | `2F:F522` | `08:C6A5` | Group $94 control base. $08:C6AD reads the bank byte. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DC67` | `035C67` | `2A:E1ED`, `2A:E1F3`, `2A:E1F9` | 1 | 3 | 1 + 1 + 1 | 3 | HP at least 16, position region 0. Three independent byte thresholds. The fourth byte is skipped. |
| `06:DC6B` | `035C6B` | `2A:E1ED`, `2A:E1F3`, `2A:E1F9` | 1 | 3 | 1 + 1 + 1 | 3 | Operand `06:DC67`, first byte index 4. HP at least 16, position region 1. Three independent byte thresholds. The fourth byte is skipped. |
| `06:DC6F` | `035C6F` | `2A:E1ED`, `2A:E1F3`, `2A:E1F9` | 1 | 3 | 1 + 1 + 1 | 3 | Operand `06:DC67`, first byte index 8. HP at least 16, position region 2. Three independent byte thresholds. The fourth byte is skipped. |
| `06:DC73` | `035C73` | `2A:E206`, `2A:E20C`, `2A:E212` | 1 | 3 | 1 + 1 + 1 | 3 | HP below 16, position region 0. Three independent byte thresholds. The fourth byte is skipped. |
| `06:DC77` | `035C77` | `2A:E206`, `2A:E20C`, `2A:E212` | 1 | 3 | 1 + 1 + 1 | 3 | Operand `06:DC73`, first byte index 4. HP below 16, position region 1. Three independent byte thresholds. The fourth byte is skipped. |
| `06:DC7B` | `035C7B` | `2A:E206`, `2A:E20C`, `2A:E212` | 1 | 3 | 1 + 1 + 1 | 3 | Operand `06:DC73`, first byte index 8. HP below 16, position region 2. Three independent byte thresholds. The fourth byte is skipped. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318
80:D15F  16   8   TCD               ; Direct page starts at $1318.
80:D160  16   8   SEP #$30          ; Reset both widths for each slot.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip inactive records.
80:D166   8   8   JSR $D1AA         ; Call through the projectile dispatcher.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; Recheck the restricted-mode flag.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance by $40.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Stop below $1518 after eight slots.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30          ; Set byte widths.
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip zero status.
80:D188   8   8   BPL $80:D18F      ; Positive active records bypass projectile logic.
80:D18A   8   8   JSR $D1B4         ; Negative records enter without the coordinate save.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Restricted visibility and stepping.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Recheck only records with visibility bit 7 set.
80:D193   8   8   JSL $00D859
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; If cleared, resume the ordinary loop tail.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Keep the same eight-slot bounds.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Dispatch using the local projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save previous integer X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save previous integer Y.
80:D1B4  16   8   SEP #$20          ; Enter with X8 and select byte A.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear the old high visibility bit.
80:D1BA   8   8   LDA $0A           ; Double +$0A to select a program-bank word.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; $80:FA37 plus $60 selects the $30 bridge.
```

### 80:FB88

Long-call bridge for ID $30.

```asm
; Source    M   X   Instruction       Interpretation
80:FB88   8   8   JSL $2AEC4C       ; The three operand bytes name $2A:EC4C.
80:FB8C   8   8   RTS               ; After RTL return to the walker with RTS.
```

### 2A:EC4C

Dispatch by projectile parameter.

```asm
; Source    M   X   Instruction       Interpretation
2A:EC4C   8   8   LDX $0B           ; Use the even byte as an unscaled offset.
2A:EC4E   8   8   JMP ($EC51,X)     ; Bank $2A has three little-endian words at $EC51.
```

### 2A:EC57

Parameter 0 handles direct contact.

```asm
; Source    M   X   Instruction       Interpretation
2A:EC57   8   8   LDX $01
2A:EC59   8   8   JMP ($EC5C,X)     ; State 0 initializes, 2 updates and 4 frees.
```

### 2A:EC62

Contact initialization.

```asm
; Source    M   X   Instruction       Interpretation
2A:EC62   8   8   JSR $EE4D         ; Initialize the common fields.
2A:EC65   8   8   LDA #$06
2A:EC67   8   8   JSL $08C690       ; Group $94 sequence 6 starts at $2F:F597. Its first two advances produce markers 0 then $80.
2A:EC6B   8   8   REP #$20
2A:EC6D  16   8   LDA #$E231
2A:EC70  16   8   STA $20           ; Use hitbox $06:E231, signed center (-26,8), radii (24,24) before X mirroring.
2A:EC72  16   8   SEP #$20
2A:EC74   8   8   JML $00D859       ; Return through the camera helper.
```

### 2A:EC78

Contact update checks the marker twice.

```asm
; Source    M   X   Instruction       Interpretation
2A:EC78   8   8   LDA $0F
2A:EC7A   8   8   BMI $2A:EC84      ; A prior negative marker bypasses sequence and camera work.
2A:EC7C   8   8   JSL $08C673       ; Otherwise advance before action selection.
2A:EC80   8   8   JSL $00D859       ; Refresh visibility.
2A:EC84   8   8   LDX $02
2A:EC86   8   8   JMP ($EC89,X)     ; Use the action offset even after a negative marker.
```

### 2A:EC8F

Contact action 0 checks sequence expiry first.

```asm
; Source    M   X   Instruction       Interpretation
2A:EC8F   8   8   LDA $0F
2A:EC91   8   8   BPL $2A:EC98      ; Only a nonnegative marker permits the overlap test.
2A:EC93   8   8   LDA #$04
2A:EC95   8   8   STA $01           ; Negative schedules retirement immediately.
2A:EC97   8   8   RTL
```

### 2A:EC98

Capture the player coordinates on overlap.

```asm
; Source    M   X   Instruction       Interpretation
2A:EC98   8   8   LDA $0A62
2A:EC9B   8   8   BNE $2A:ECC4      ; Skip while player $0A62 is nonzero.
2A:EC9D   8   8   REP #$10
2A:EC9F   8  16   LDX #$09D8        ; Set X16 to player base $09D8.
2A:ECA2   8  16   JSL $08D865       ; Check inclusive rectangle overlap, preserving X16.
2A:ECA6   8  16   SEP #$10          ; Narrow X without changing carry.
2A:ECA8   8   8   BCC $2A:ECC4      ; Carry clear returns without changes.
2A:ECAA   8   8   JSL $08DBAC       ; Update player contact flags. The helper restores P.
2A:ECAE   8   8   REP #$20
2A:ECB0  16   8   LDA $09DD
2A:ECB3  16   8   STA $3A           ; Remember player X.
2A:ECB5  16   8   LDA $09E0
2A:ECB8  16   8   SEC
2A:ECB9  16   8   SBC #$0010
2A:ECBC  16   8   STA $3C           ; Remember player Y minus 16. The player has not moved yet.
2A:ECBE  16   8   SEP #$20
2A:ECC0   8   8   LDA #$02
2A:ECC2   8   8   STA $02           ; Select action 2 for the next visit.
2A:ECC4   8   8   RTL
```

### 2A:ECC5

First displacement phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:ECC5   8   8   LDA $09FF
2A:ECC8   8   8   AND #$7F
2A:ECCA   8   8   BEQ $2A:ECF0      ; Zero masked player HP requests retirement.
2A:ECCC   8   8   JSR $EEA7         ; Test the player response byte.
2A:ECCF   8   8   BEQ $2A:ECD6      ; Zero uses the forward step.
2A:ECD1   8   8   LDA #$04
2A:ECD3   8   8   STA $02           ; Nonzero selects action 4 without moving this visit.
2A:ECD5   8   8   RTL
```

### 2A:ECD6

Forward displacement.

```asm
; Source    M   X   Instruction       Interpretation
2A:ECD6   8   8   LDA #$08
2A:ECD8   8   8   STA $0000         ; Build signed +8 in absolute scratch.
2A:ECDB   8   8   LDA #$00
2A:ECDD   8   8   STA $0001
2A:ECE0   8   8   JML $2AEE84       ; Apply orientation and update the player.
```

### 2A:ECE4

Second displacement phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:ECE4   8   8   LDA $09FF
2A:ECE7   8   8   AND #$7F
2A:ECE9   8   8   BEQ $2A:ECF0      ; Zero HP retires.
2A:ECEB   8   8   JSR $EEA7         ; Test the same response again.
2A:ECEE   8   8   BEQ $2A:ECF5      ; Zero uses the opposite step. Nonzero falls into retirement.
2A:ECF0   8   8   LDA #$04
2A:ECF2   8   8   STA $01           ; Free on the next eligible dispatch.
2A:ECF4   8   8   RTL
```

### 2A:ECF5

Reverse displacement.

```asm
; Source    M   X   Instruction       Interpretation
2A:ECF5   8   8   LDA #$F8
2A:ECF7   8   8   STA $0000         ; Build signed -8 in absolute scratch.
2A:ECFA   8   8   LDA #$FF
2A:ECFC   8   8   STA $0001
2A:ECFF   8   8   JML $2AEE84       ; Use the same orientation and vertical rule.
```

### 2A:EE84

Write the saved trajectory to player coordinates.

```asm
; Source    M   X   Instruction       Interpretation
2A:EE84   8   8   BIT $11
2A:EE86   8   8   REP #$20
2A:EE88  16   8   LDA $0000
2A:EE8B  16   8   BVS $2A:EE91      ; Keep the step if +$11 bit 6 is set, otherwise negate.
2A:EE8D  16   8   EOR #$FFFF
2A:EE90  16   8   INC A
2A:EE91  16   8   CLC
2A:EE92  16   8   ADC $3A
2A:EE94  16   8   STA $3A           ; Accumulate X locally.
2A:EE96  16   8   STA $09DD         ; Overwrite player X.
2A:EE99  16   8   LDA $3C
2A:EE9B  16   8   SEC
2A:EE9C  16   8   SBC #$0004        ; Subtract 4 every displacement visit in either phase.
2A:EE9F  16   8   STA $3C
2A:EEA1  16   8   STA $09E0         ; Overwrite player Y. The first step uses the captured Y minus 20 in total.
2A:EEA4  16   8   SEP #$20
2A:EEA6   8   8   RTL
```

### 2A:EEA7

Test the player byte and optionally apply damage.

```asm
; Source    M   X   Instruction       Interpretation
2A:EEA7   8   8   LDA $0A36
2A:EEAA   8   8   BEQ $2A:EEBD      ; A clear $0A36 returns Z set.
2A:EEAC   8   8   LDA #$02
2A:EEAE   8   8   STA $09FE         ; Write 2 to the player damage input.
2A:EEB1   8   8   JSL $08DBE4       ; Apply the shared player response, including the conditional modifier.
2A:EEB5   8   8   LDA #$1E
2A:EEB7   8   8   JSL $08DF87       ; Send a 30-count request to the $1E88 control block.
2A:EEBB   8   8   LDA #$01          ; Force Z clear to change phase or retire.
2A:EEBD   8   8   RTS
```

### 2A:ED03

Parameter 2 is the horizontal shot.

```asm
; Source    M   X   Instruction       Interpretation
2A:ED03   8   8   LDX $01
2A:ED05   8   8   JMP ($ED08,X)     ; Use the three bank-local state words.
```

### 2A:ED0E

Horizontal initialization.

```asm
; Source    M   X   Instruction       Interpretation
2A:ED0E   8   8   JSL $2AEEBE       ; Set common fields and select sequence $0C. Returns M8 X8.
2A:ED12   8   8   LDA #$06
2A:ED14   8   8   STA $26           ; Set base contact amount 6.
2A:ED16   8   8   BIT $11
2A:ED18   8   8   REP #$30
2A:ED1A  16  16   LDA #$0034
2A:ED1D  16  16   LDX #$0480
2A:ED20  16  16   BVS $2A:ED29      ; Bit 6 set uses +52 and +$0480. Otherwise use -52 and -$0480.
2A:ED22  16  16   EOR #$FFFF
2A:ED25  16  16   INC A
2A:ED26  16  16   LDX #$FB80
2A:ED29  16  16   CLC
2A:ED2A  16  16   ADC $05
2A:ED2C  16  16   STA $05           ; Offset X from the parent position.
2A:ED2E  16  16   LDA $08
2A:ED30  16  16   SEC
2A:ED31  16  16   SBC #$0008
2A:ED34  16  16   STA $08           ; Offset Y by -8.
2A:ED36  16  16   STX $1A           ; Set horizontal speed to signed 4.5 pixels per movement call.
2A:ED38  16  16   STZ $1C           ; Clear vertical speed.
2A:ED3A  16  16   LDA #$E236
2A:ED3D  16  16   STA $20           ; Install the initial $E236 bounds.
2A:ED3F  16  16   SEP #$30          ; Restore byte widths.
2A:ED41   8   8   RTL
```

### 2A:ED42

Horizontal update.

```asm
; Source    M   X   Instruction       Interpretation
2A:ED42   8   8   JSL $00D813       ; Test range before any motion.
2A:ED46   8   8   BCS $2A:ED55      ; Carry set skips the last motion and contact.
2A:ED48   8   8   LDX $02
2A:ED4A   8   8   JSR ($ED5A,X)     ; The local action returns via RTS.
2A:ED4D   8   8   JSL $08D752       ; Process contact using the prior visibility byte and current hitbox.
2A:ED51   8   8   JML $00D859       ; Refresh camera status last.
```

### 2A:ED55

Outside range.

```asm
; Source    M   X   Instruction       Interpretation
2A:ED55   8   8   LDA #$04
2A:ED57   8   8   STA $01           ; Select release next visit.
2A:ED59   8   8   RTL
```

### 2A:ED60

Horizontal action 0.

```asm
; Source    M   X   Instruction       Interpretation
2A:ED60   8   8   JSL $00D9AF       ; Advance the position.
2A:ED64   8   8   JSL $08C673       ; Advance the sequence.
2A:ED68   8   8   LDA $0F
2A:ED6A   8   8   BPL $2A:ED76      ; Sequence $0C reaches its terminal marker after three moves.
2A:ED6C   8   8   LDA #$0D
2A:ED6E   8   8   JSL $08C690       ; Select sequence $0D.
2A:ED72   8   8   LDA #$02
2A:ED74   8   8   STA $02           ; Next action is 2.
2A:ED76   8   8   RTS
```

### 2A:ED77

Horizontal action 2.

```asm
; Source    M   X   Instruction       Interpretation
2A:ED77   8   8   JSL $00D9AF       ; Continue moving.
2A:ED7B   8   8   JSL $08C673
2A:ED7F   8   8   LDA $0F
2A:ED81   8   8   BPL $2A:ED8D      ; While nonnegative use the current marker for bounds.
2A:ED83   8   8   LDA #$0E
2A:ED85   8   8   JSL $08C690       ; Sequence $0D reaches $8F after 12 more moves. Sequence $0E starts with $0F, selecting $E245.
2A:ED89   8   8   LDA #$04
2A:ED8B   8   8   STA $02           ; Select action 4.
2A:ED8D   8   8   JMP $EE64         ; Refresh bounds on both paths, after any sequence change.
```

### 2A:EE64

Select the current hitbox by marker.

```asm
; Source    M   X   Instruction       Interpretation
2A:EE64   8   8   REP #$21          ; Widen A and clear carry.
2A:EE66  16   8   LDA $0F
2A:EE68  16   8   AND #$007F        ; Mask out both the marker sign and adjacent +$10.
2A:EE6B  16   8   ADC #$E236        ; Add the remaining byte offset to $E236 in DB $06.
2A:EE6E  16   8   STA $20           ; Store the address for contact.
2A:EE70  16   8   SEP #$20
2A:EE72   8   8   RTS
```

### 2A:ED90

Horizontal action 4.

```asm
; Source    M   X   Instruction       Interpretation
2A:ED90   8   8   JSL $00D9AF       ; Continue flight.
2A:ED94   8   8   JSL $08C673       ; Advance without another local bounds change.
2A:ED98   8   8   RTS
```

### 2A:ED99

Parameter 4 enters the ordered fan.

```asm
; Source    M   X   Instruction       Interpretation
2A:ED99   8   8   LDX $01
2A:ED9B   8   8   JMP ($ED9E,X)     ; State 4 shares $EA90 with both other parameters.
```

### 2A:EDA4

Set up a numbered fan member.

```asm
; Source    M   X   Instruction       Interpretation
2A:EDA4   8   8   JSL $2AEEBE       ; Common setup returns M8 X8.
2A:EDA8   8   8   LDA #$06
2A:EDAA   8   8   STA $12           ; Use visibility list offset 6 temporarily.
2A:EDAC   8   8   LDA #$04
2A:EDAE   8   8   STA $26           ; Base contact amount 4.
2A:EDB0   8   8   LDA #$0A
2A:EDB2   8   8   STA $38           ; Start ten moving visits.
2A:EDB4   8   8   REP #$30
2A:EDB6  16  16   LDA #$E236
2A:EDB9  16  16   STA $20           ; Select centered hitbox $E236 with radii 6.
2A:EDBB  16  16   LDA $37
2A:EDBD  16  16   AND #$00FF
2A:EDC0  16  16   ASL A
2A:EDC1  16  16   TAX
2A:EDC2  16  16   LDA $E24A,X       ; Word offsets at $06:E24A for ordinals 0..4 are $60, $70, $00, $10 and $20.
2A:EDC5  16  16   TAX
2A:EDC6  16  16   LDA $F324,X       ; Use this offset directly in the signed word pairs at $06:F324.
2A:EDC9  16  16   ASL A
2A:EDCA  16  16   STA $1A           ; Double horizontal velocity.
2A:EDCC  16  16   LDA $F326,X
2A:EDCF  16  16   ASL A
2A:EDD0  16  16   STA $1C           ; Double vertical velocity. Ordinal 2 moves straight up.
2A:EDD2  16  16   SEP #$30          ; Restore byte widths.
2A:EDD4   8   8   RTL
```

### 2A:EDD5

Fan update always reaches the common tail.

```asm
; Source    M   X   Instruction       Interpretation
2A:EDD5   8   8   LDX $02
2A:EDD7   8   8   JSR ($EDE6,X)     ; Dispatch a local action by unscaled even offset.
2A:EDDA   8   8   JSL $08C673       ; Advance on moving and waiting visits.
2A:EDDE   8   8   JSL $08D752       ; Contact precedes visibility renewal.
2A:EDE2   8   8   JML $00D859       ; Queue through the visibility service even on a retirement transition.
```

### 2A:EDEE

Fan action 0 spreads outward.

```asm
; Source    M   X   Instruction       Interpretation
2A:EDEE   8   8   JSL $00D9AF       ; Move before decrementing.
2A:EDF2   8   8   DEC $38
2A:EDF4   8   8   BNE $2A:EE00      ; Exactly ten moves if uninterrupted.
2A:EDF6   8   8   STZ $12           ; Return to list offset 0.
2A:EDF8   8   8   LDA #$08
2A:EDFA   8   8   STA $38           ; Set an eight-visit hold.
2A:EDFC   8   8   LDA #$02
2A:EDFE   8   8   STA $02           ; Switch to action 2.
2A:EE00   8   8   RTS
```

### 2A:EE01

Fan action 2 pauses.

```asm
; Source    M   X   Instruction       Interpretation
2A:EE01   8   8   DEC $38
2A:EE03   8   8   BNE $2A:EE0D      ; Only the eighth decrement advances.
2A:EE05   8   8   LDA #$10
2A:EE07   8   8   STA $38           ; Set a second timer to sixteen.
2A:EE09   8   8   LDA #$04
2A:EE0B   8   8   STA $02           ; Select the ordered gate.
2A:EE0D   8   8   RTS
```

### 2A:EE0E

Fan action 4 waits for its ordinal.

```asm
; Source    M   X   Instruction       Interpretation
2A:EE0E   8   8   LDA $1F60
2A:EE11   8   8   CMP $37
2A:EE13   8   8   BNE $2A:EE3D      ; A mismatch freezes +$38 completely.
2A:EE15   8   8   DEC $38
2A:EE17   8   8   BNE $2A:EE3D      ; Require sixteen matched visits.
2A:EE19   8   8   INC $1F60         ; Advance the global ordinal before aiming. A later slot can observe this change in the same pass.
2A:EE1C   8   8   JSL $08DD6A       ; Read the player direction once. $08:DDF4 restores M8 X8.
2A:EE20   8   8   ASL A
2A:EE21   8   8   ASL A
2A:EE22   8   8   TAX               ; Use four times the direction as a byte offset.
2A:EE23   8   8   REP #$20
2A:EE25  16   8   LDA $F324,X       ; Read the same DB $06 signed vector table.
2A:EE28  16   8   ASL A
2A:EE29  16   8   STA $1A           ; Double X speed.
2A:EE2B  16   8   LDA $F326,X
2A:EE2E  16   8   ASL A
2A:EE2F  16   8   STA $1C           ; Double Y speed.
2A:EE31  16   8   SEP #$20
2A:EE33   8   8   LDA #$71
2A:EE35   8   8   JSL $00851E       ; Issue a control request.
2A:EE39   8   8   LDA #$06
2A:EE3B   8   8   STA $02           ; Action 6 first moves on the following visit.
2A:EE3D   8   8   RTS
```

### 2A:EE3E

Fan action 6 flies on the sampled vector.

```asm
; Source    M   X   Instruction       Interpretation
2A:EE3E   8   8   JSL $00D813
2A:EE42   8   8   BCC $2A:EE48      ; Carry clear means inside the expanded camera range.
2A:EE44   8   8   LDA #$04
2A:EE46   8   8   STA $01           ; Out of range schedules release.
2A:EE48   8   8   JSL $00D9AF       ; Both paths move. This differs from the horizontal shot.
2A:EE4C   8   8   RTS
```

### 2A:EE4D

Shared projectile initialization.

```asm
; Source    M   X   Instruction       Interpretation
2A:EE4D   8   8   STZ $12           ; Set the default visibility list.
2A:EE4F   8   8   LDA #$01
2A:EE51   8   8   STA $26           ; Default contact amount 1.
2A:EE53   8   8   STA $27           ; Enable contact processing.
2A:EE55   8   8   STZ $30
2A:EE57   8   8   STZ $28
2A:EE59   8   8   STZ $1F           ; Clear both acceleration bytes.
2A:EE5B   8   8   STZ $1E
2A:EE5D   8   8   LDA #$02
2A:EE5F   8   8   STA $01           ; Advance to update state.
2A:EE61   8   8   STZ $02           ; Begin at action zero.
2A:EE63   8   8   RTS
```

### 2A:EEBE

Extra initialization for both moving variants.

```asm
; Source    M   X   Instruction       Interpretation
2A:EEBE   8   8   JSR $EE4D         ; Initialize common fields.
2A:EEC1   8   8   LDA $11
2A:EEC3   8   8   INC A
2A:EEC4   8   8   INC A
2A:EEC5   8   8   STA $11           ; Add two to the inherited flags.
2A:EEC7   8   8   LDA #$0C
2A:EEC9   8   8   JML $08C690       ; Select sequence $0C with a long tail call. RTL returns to the parameter handler.
```

### 2A:EA90

Shared state 4 exit.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA90   8   8   JML $00DB67       ; Tail-call slot release without touching $1F60.
```

### 00:DB67

Clear the local slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Zero status and state.
00:DB6B  16   8   STZ $02           ; Zero action and its adjacent byte.
00:DB6D  16   8   STZ $0E           ; Clear visibility and marker together.
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20          ; Return with byte widths.
00:DB73   8   8   RTL
```

### 00:D813

Expanded range test for moving shots.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; X outside [-64,320) relative to camera returns carry set.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Y must be in [-64,288). Both calculations use wrapping words.
00:D831  16   8   SEP #$20          ; Narrow A without disturbing carry.
00:D833   8   8   RTL
```

### 08:DD6A

Build the one-time aiming inputs.

```asm
; Source    M   X   Instruction       Interpretation
08:DD6A   8   8   PHP
08:DD6B   8   8   REP #$20
08:DD6D  16   8   LDA $05
08:DD6F  16   8   STA $0000         ; Projectile X and Y go to $0000 and $0002.
08:DD72  16   8   LDA $08
08:DD74  16   8   STA $0002
08:DD77  16   8   LDA $09DD
08:DD7A  16   8   STA $0004         ; Player X and Y go to $0004 and $0006.
08:DD7D  16   8   LDA $09E0
08:DD80  16   8   STA $0006
08:DD83  16   8   BRA $08:DD88      ; Continue with word A.
```

### 08:DD88

Quantize the direction into 32 sectors.

```asm
; Source    M   X   Instruction       Interpretation
08:DD88  16   8   SEP #$10
08:DD8A  16   8   PHD
08:DD8B  16   8   LDA #$0000
08:DD8E  16   8   TCD               ; Temporarily set D to zero.
08:DD8F  16   8   LDX #$00
08:DD91  16   8   LDA $04
08:DD93  16   8   SEC
08:DD94  16   8   SBC $00           ; Compute player X minus projectile X.
08:DD96  16   8   STA $08
08:DD98  16   8   BPL $08:DDA6
08:DD9A  16   8   EOR #$FFFF
08:DD9D  16   8   INC A
08:DD9E  16   8   STA $08
08:DDA0  16   8   TXA
08:DDA1  16   8   CLC
08:DDA2  16   8   ADC #$0020        ; Add $20 to the lookup index for negative X.
08:DDA5  16   8   TAX
08:DDA6  16   8   LDA $02
08:DDA8  16   8   SEC
08:DDA9  16   8   SBC $06           ; Compute projectile Y minus player Y, positive upward.
08:DDAB  16   8   STA $0A
08:DDAD  16   8   BPL $08:DDBB
08:DDAF  16   8   EOR #$FFFF
08:DDB2  16   8   INC A
08:DDB3  16   8   STA $0A
08:DDB5  16   8   TXA
08:DDB6  16   8   CLC
08:DDB7  16   8   ADC #$0010        ; Add $10 for negative Y.
08:DDBA  16   8   TAX
08:DDBB  16   8   LDA $0A
08:DDBD  16   8   CMP $08
08:DDBF  16   8   BCS $08:DDCF      ; Keep Y dominant on ties.
08:DDC1  16   8   PHA
08:DDC2  16   8   LDA $08
08:DDC4  16   8   STA $0A
08:DDC6  16   8   PLA
08:DDC7  16   8   STA $08
08:DDC9  16   8   TXA
08:DDCA  16   8   CLC
08:DDCB  16   8   ADC #$0008        ; Add 8 if the absolute axes were exchanged.
08:DDCE  16   8   TAX
08:DDCF  16   8   LDA $08
08:DDD1  16   8   ASL A
08:DDD2  16   8   ASL A
08:DDD3  16   8   ASL A
08:DDD4  16   8   STA $08           ; Scale the smaller magnitude by eight.
08:DDD6  16   8   LDA $0A
08:DDD8  16   8   ASL A
08:DDD9  16   8   STA $0C
08:DDDB  16   8   LDY #$04
08:DDDD  16   8   LDA $0A
08:DDDF  16   8   CMP $08
08:DDE1  16   8   BCS $08:DDEE      ; Compare against odd multiples of the larger magnitude.
08:DDE3  16   8   LDA $0A
08:DDE5  16   8   CLC
08:DDE6  16   8   ADC $0C
08:DDE8  16   8   STA $0A
08:DDEA  16   8   INX
08:DDEB  16   8   DEY
08:DDEC  16   8   BNE $08:DDDD      ; At most four increments.
08:DDEE  16   8   PLD               ; Restore projectile D.
08:DDEF  16   8   SEP #$20
08:DDF1   8   8   LDA $B04F,X       ; Lookup at $06:B04F gives 0..31. Axis values 0, 8, 16, 24 represent up, right, down, left.
08:DDF4   8   8   PLP               ; Restore caller P.
```

### 08:DDF5

Return the sampled direction.

```asm
; Source    M   X   Instruction       Interpretation
08:DDF5   8   8   RTL               ; Return byte A and indexes to $2A:EE20.
```

### 2A:E5A2

Common parent allocation helper.

```asm
; Source    M   X   Instruction       Interpretation
2A:E5A2   8   8   STA $0000         ; Save requested ID, parameter and ordinal in three absolute bytes.
2A:E5A5   8   8   STX $0001
2A:E5A8   8   8   STY $0002
2A:E5AB   8   8   JSL $00DB1C       ; Allocator returns M8 X16 on success and exhaustion.
```

### 2A:E5AF

Initialize only a successful child.

```asm
; Source    M   X   Instruction       Interpretation
2A:E5AF   8  16   BNE $2A:E5E1      ; Z clear bypasses every store. The caller gets no retry here.
2A:E5B1   8  16   INC $0000,X       ; Activate the free slot.
2A:E5B4   8  16   LDA $0000
2A:E5B7   8  16   STA $000A,X       ; Copy ID from scratch.
2A:E5BA   8  16   LDA $0001
2A:E5BD   8  16   STA $000B,X       ; Copy parameter from the original X byte.
2A:E5C0   8  16   LDA $0002
2A:E5C3   8  16   STA $0037,X       ; Copy ordinal from the original Y byte.
2A:E5C6   8  16   LDA $18
2A:E5C8   8  16   STA $0018,X       ; Inherit parent +$18.
2A:E5CB   8  16   LDA $16
2A:E5CD   8  16   STA $0016,X       ; Inherit the sequence group.
2A:E5D0   8  16   LDA $11
2A:E5D2   8  16   STA $0011,X       ; Inherit flags.
2A:E5D5   8  16   REP #$20
2A:E5D7  16  16   LDA $05
2A:E5D9  16  16   STA $0005,X       ; Copy X as a word.
2A:E5DC  16  16   LDA $08
2A:E5DE  16  16   STA $0008,X       ; Copy Y as a word.
2A:E5E1  16  16   SEP #$30          ; Return M8 X8 on both paths.
2A:E5E3   8   8   RTS
```

### 00:DB1C

Find the first available projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X       ; Status and state together must be zero.
00:DB24  16  16   BEQ $00:DAFF      ; Success leaves X at the selected slot.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Stride $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Stop at $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure clears Z by loading 1 and leaves X16.
00:DB35   8  16   RTL
```

### 00:DAFF

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP #$22 selects M8 and sets Z without changing X16.
00:DB01   8  16   RTL
```

### 80:CECA

The projectile pass runs before the body.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; Choose the ordinary path on zero.
80:CECF   8   8   JSR $D17C         ; Restricted projectile pass.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Ordinary projectile scheduling.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Process existing shots before type 3 slots.
80:CED7   8   8   LDX $1F28
80:CEDA   8   8   BEQ $80:CEE1      ; Select the intervening pass.
80:CEDC   8   8   JSR $CFC3
80:CEDF   8   8   BRA $80:CEE4
```

### 80:CEE1

Schedule type 3.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE      ; A zero $1F27 admits ordinary processing.
80:CEE9   8   8   JSR $D1E3         ; Otherwise run the restricted pass.
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Ordinary type 3 call.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; A child allocated here missed the preceding projectile pass.
```

### 80:D1C1

Type 3 parent walker.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD               ; First direct page is $0D18.
80:D1C7  16   8   SEP #$30          ; Set M8 X8 per slot.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; Dispatch active enemies.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Fifteen $40-byte slots end below $10D8.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Type 3 selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; Restricted entry skips coordinate saving.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; Double the type 3 ID.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; $80:FB8E plus twice $67 reaches $FC5C.
```

### 80:FE54

Neo Sigma parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE54   8   8   JSL $2ADF28       ; Stage 05 index 50 at $29:E71A has type 3, ID $67, parameter 0, X=3712, Y=2048.
80:FE58   8   8   RTS
```

### 2A:DF28

Parent phase selector.

```asm
; Source    M   X   Instruction       Interpretation
2A:DF28   8   8   LDX $01
2A:DF2A   8   8   JMP ($DF2D,X)     ; Phase 2 reaches the combat dispatcher.
```

### 2A:DF35

Initial action table.

```asm
; Source    M   X   Instruction       Interpretation
2A:DF35   8   8   LDX $02
2A:DF37   8   8   JMP ($DF3A,X)     ; The first action enters the resource wait.
```

### 2A:DF44

Parent request.

```asm
; Source    M   X   Instruction       Interpretation
2A:DF44   8   8   LDA $03
2A:DF46   8   8   BNE $2A:DF57      ; Wait on subsequent visits.
2A:DF48   8   8   JSL $08DCDD
2A:DF4C   8   8   LDA #$0F
2A:DF4E   8   8   STA $1F18         ; Object selector $0F is separate from projectile parameters.
2A:DF51   8   8   INC $03
2A:DF53   8   8   JML $00AD18
```

### 2A:DF57

Parent setup after the wait.

```asm
; Source    M   X   Instruction       Interpretation
2A:DF57   8   8   LDA $0040
2A:DF5A   8   8   BNE $2A:DF84      ; Defer while busy.
2A:DF5C   8   8   JSL $00DA22       ; Load the actor defaults for ID $67.
2A:DF60   8   8   STZ $01           ; Stay in the initial phase.
2A:DF62   8   8   LDA $11
2A:DF64   8   8   STA $33           ; Save inherited flags.
2A:DF66   8   8   STZ $27
2A:DF68   8   8   LDA #$02
2A:DF6A   8   8   STA $26
2A:DF6C   8   8   LDA #$1B
2A:DF6E   8   8   STA $28
2A:DF70   8   8   STZ $2F
2A:DF72   8   8   STZ $36
2A:DF74   8   8   STZ $37
2A:DF76   8   8   LDA #$02
2A:DF78   8   8   STA $12
2A:DF7A   8   8   STZ $1F
2A:DF7C   8   8   STZ $1E
2A:DF7E   8   8   LDA #$02
2A:DF80   8   8   STA $02           ; Advance the introduction.
2A:DF82   8   8   STZ $03
2A:DF84   8   8   RTL
```

### 00:DA22

Source of the inherited group.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A             ; Index two bytes per nonzero ID, based at ID 1.
00:DA2D   8   8   ASL A
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; DB $06 at $A419 contains $94 for $67.
00:DA32   8   8   STA $16           ; This is the group later copied by $2A:E5CD.
00:DA34   8   8   LDA $A34E,X       ; The following key is $9B.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Read initial flags from the corresponding WRAM entry.
00:DA44   8   8   STZ $30
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20
00:DA50   8   8   RTL
```

### 2A:E19E

End of the parent introduction.

```asm
; Source    M   X   Instruction       Interpretation
2A:E19E   8   8   JSL $08DD02
2A:E1A2   8   8   LDA #$FF
2A:E1A4   8   8   STA $1F60         ; Initialize $1F60 to $FF.
2A:E1A7   8   8   LDA #$02
2A:E1A9   8   8   STA $01           ; Phase 2 enables combat.
2A:E1AB   8   8   STZ $02
2A:E1AD   8   8   STZ $03           ; Start with action and substep zero.
2A:E1AF   8   8   RTS
```

### 2A:E1B0

Combat action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:E1B0   8   8   LDA $09FF
2A:E1B3   8   8   AND #$7F
2A:E1B5   8   8   BNE $2A:E1BB      ; Check masked player HP.
2A:E1B7   8   8   LDA #$01
2A:E1B9   8   8   STA $30
2A:E1BB   8   8   LDA $33
2A:E1BD   8   8   TSB $11
2A:E1BF   8   8   LDX $02
2A:E1C1   8   8   JSR ($E1D3,X)     ; Call the bank $2A action using +$02 as byte offset.
2A:E1C4   8   8   LDA $03
2A:E1C6   8   8   BEQ $2A:E1BF      ; Substep zero immediately redispatches the new action on this visit.
2A:E1C8   8   8   LDA $36
2A:E1CA   8   8   BNE $2A:E1D0      ; A nonzero +$36 bypasses body contact.
2A:E1CC   8   8   JSL $08D752
2A:E1D0   8   8   JMP $E644         ; The common body tail handles incoming damage.
```

### 2A:E1DF

Choose parent action thresholds.

```asm
; Source    M   X   Instruction       Interpretation
2A:E1DF   8   8   JSR $E69A         ; Classify the player position.
2A:E1E2   8   8   LDA $27
2A:E1E4   8   8   CMP #$10
2A:E1E6   8   8   BCC $2A:E201      ; Raw +$27 below $10 uses the second group. There is no sign-bit mask here.
2A:E1E8   8   8   LDA $38
2A:E1EA   8   8   ASL A
2A:E1EB   8   8   ASL A
2A:E1EC   8   8   TAX
2A:E1ED   8   8   LDA $DC67,X       ; DB $06 group 1 uses rows (12,14,16), (2,6,16), (2,14,16) in decimal.
2A:E1F0   8   8   STA $0000
2A:E1F3   8   8   LDA $DC68,X
2A:E1F6   8   8   STA $0002
2A:E1F9   8   8   LDA $DC69,X
2A:E1FC   8   8   STA $0004
2A:E1FF   8   8   BRA $2A:E218
```

### 2A:E201

Threshold comparison and choice.

```asm
; Source    M   X   Instruction       Interpretation
2A:E201   8   8   LDA $38
2A:E203   8   8   ASL A
2A:E204   8   8   ASL A
2A:E205   8   8   TAX
2A:E206   8   8   LDA $DC73,X       ; Group 2 rows are (2,4,8), (2,4,12), (3,7,10) in decimal.
2A:E209   8   8   STA $0000
2A:E20C   8   8   LDA $DC74,X
2A:E20F   8   8   STA $0002
2A:E212   8   8   LDA $DC75,X
2A:E215   8   8   STA $0004
2A:E218   8   8   JSL $08CB42
2A:E21C   8   8   AND #$0F          ; Keep the low four bits of the draw.
2A:E21E   8   8   LDX #$02
2A:E220   8   8   CMP $0000
2A:E223   8   8   BCC $2A:E235      ; Below threshold one chooses action 2, the approach.
2A:E225   8   8   LDX #$08
2A:E227   8   8   CMP $0002
2A:E22A   8   8   BCC $2A:E235      ; Below threshold two chooses action 8, outside these $30 sources.
2A:E22C   8   8   LDX #$0A
2A:E22E   8   8   CMP $0004
2A:E231   8   8   BCC $2A:E235      ; Below threshold three chooses action $0A, the fan.
2A:E233   8   8   LDX #$06          ; The remainder selects action 6. A final threshold of 16 excludes it.
2A:E235   8   8   STX $02           ; Commit the selected action.
2A:E237   8   8   STZ $03           ; Trigger immediate entry through $E1C6.
2A:E239   8   8   LDA #$1B
2A:E23B   8   8   STA $28
2A:E23D   8   8   STZ $36
2A:E23F   8   8   RTS
```

### 2A:E69A

Classify the player for the three threshold rows.

```asm
; Source    M   X   Instruction       Interpretation
2A:E69A   8   8   LDX #$00
2A:E69C   8   8   REP #$20
2A:E69E  16   8   LDA $09E0
2A:E6A1  16   8   CMP #$0D80
2A:E6A4  16   8   BCS $2A:E6B5      ; Y at or above numeric $0D80 selects row zero.
2A:E6A6  16   8   INX
2A:E6A7  16   8   LDA $09DD
2A:E6AA  16   8   CMP #$0E30
2A:E6AD  16   8   BCC $2A:E6B5      ; Otherwise row 1 below X=$0E30.
2A:E6AF  16   8   CMP #$0ED0
2A:E6B2  16   8   BCS $2A:E6B5      ; Also row 1 at X >= $0ED0.
2A:E6B4  16   8   INX
2A:E6B5  16   8   STX $38           ; The middle interval selects row 2.
2A:E6B7  16   8   SEP #$20
2A:E6B9   8   8   RTS
```

### 2A:E240

Action 2 has two substeps.

```asm
; Source    M   X   Instruction       Interpretation
2A:E240   8   8   LDX $03
2A:E242   8   8   JMP ($E245,X)     ; Setup and recurring approach.
```

### 2A:E249

Approach setup.

```asm
; Source    M   X   Instruction       Interpretation
2A:E249   8   8   JSL $0481A8
2A:E24D   8   8   BIT $11
2A:E24F   8   8   REP #$20
2A:E251  16   8   LDA #$0300
2A:E254  16   8   BVS $2A:E259      ; Choose signed initial speed.
2A:E256  16   8   LDA #$FD00
2A:E259  16   8   STA $1A
2A:E25B  16   8   STZ $1C
2A:E25D  16   8   SEP #$20
2A:E25F   8   8   LDA #$08
2A:E261   8   8   STA $1F
2A:E263   8   8   STZ $1E
2A:E265   8   8   LDA #$04
2A:E267   8   8   JSL $08C690       ; Select sequence 4.
2A:E26B   8   8   LDA #$0A
2A:E26D   8   8   JSR $E6BA
2A:E270   8   8   INC $36           ; Suppress the ordinary body contact gate.
2A:E272   8   8   STZ $35
2A:E274   8   8   LDA #$74
2A:E276   8   8   JSL $00851E
2A:E27A   8   8   LDA #$02
2A:E27C   8   8   STA $03           ; Advance to the distance test.
2A:E27E   8   8   RTS
```

### 2A:E27F

Parameter 0 request on approach.

```asm
; Source    M   X   Instruction       Interpretation
2A:E27F   8   8   JSL $29B75A
2A:E283   8   8   JSR $E60C         ; A separate $2F request can consume a slot first.
2A:E286   8   8   REP #$20
2A:E288  16   8   LDA #$0600
2A:E28B  16   8   JSL $2AE5E4       ; The helper restores M16 X8 via PLP.
2A:E28F  16   8   LDA $09DD
2A:E292  16   8   SEC
2A:E293  16   8   SBC $05
2A:E295  16   8   BPL $2A:E29B      ; Form the absolute integer X difference.
2A:E297  16   8   EOR #$FFFF
2A:E29A  16   8   INC A
2A:E29B  16   8   CMP #$0028
2A:E29E  16   8   SEP #$20
2A:E2A0   8   8   BCS $2A:E2B2      ; Require distance below 40. Equality takes the far path.
2A:E2A2   8   8   LDA #$30
2A:E2A4   8   8   LDX #$00
2A:E2A6   8   8   LDY #$00
2A:E2A8   8   8   JSR $E5A2         ; Request ID $30 with X=0 and Y=0.
2A:E2AB   8   8   LDA #$04
2A:E2AD   8   8   STA $02           ; Enter action 4 regardless of allocation result.
2A:E2AF   8   8   STZ $03           ; Run its setup in the same visit.
2A:E2B1   8   8   RTS
```

### 2A:E2B2

When outside the horizontal threshold.

```asm
; Source    M   X   Instruction       Interpretation
2A:E2B2   8   8   JSL $08CD5E       ; Run movement and collision work.
2A:E2B6   8   8   LDA $2B
2A:E2B8   8   8   BIT #$03
2A:E2BA   8   8   BEQ $2A:E2BE      ; If either low contact bit is set, reenter setup.
2A:E2BC   8   8   STZ $03
2A:E2BE   8   8   RTS
```

### 2A:E60C

Separate approach effect.

```asm
; Source    M   X   Instruction       Interpretation
2A:E60C   8   8   LDA $09CC
2A:E60F   8   8   AND #$03
2A:E611   8   8   BNE $2A:E622      ; Every fourth tick may try a slot.
2A:E613   8   8   LDA #$2F          ; The common producer also serves ID $2F.
2A:E615   8   8   LDX #$02
2A:E617   8   8   LDY $35
2A:E619   8   8   JSR $E5A2         ; Here X is 2 but the ID excludes this call from $30.
2A:E61C   8   8   LDA $35
2A:E61E   8   8   EOR #$01
2A:E620   8   8   STA $35
2A:E622   8   8   RTS
```

### 2A:E2BF

Parent action 4 after the proximity request.

```asm
; Source    M   X   Instruction       Interpretation
2A:E2BF   8   8   LDX $03
2A:E2C1   8   8   JMP ($E2C4,X)     ; Index the follow-through table.
```

### 2A:E2C8

Parent follow-through setup.

```asm
; Source    M   X   Instruction       Interpretation
2A:E2C8   8   8   LDA #$05
2A:E2CA   8   8   JSL $08C690       ; Start sequence 5.
2A:E2CE   8   8   LDA #$14
2A:E2D0   8   8   JSR $E6BA
2A:E2D3   8   8   STZ $28
2A:E2D5   8   8   LDA #$72
2A:E2D7   8   8   JSL $00851E
2A:E2DB   8   8   LDA #$02
2A:E2DD   8   8   STA $03           ; Advance regardless of the contact allocation result.
2A:E2DF   8   8   RTS
```

### 2A:E2E0

Parent follow-through wait.

```asm
; Source    M   X   Instruction       Interpretation
2A:E2E0   8   8   JSL $08C673
2A:E2E4   8   8   LDA $0F
2A:E2E6   8   8   BPL $2A:E2EE      ; Negative marker resets the action.
2A:E2E8   8   8   LDA #$00
2A:E2EA   8   8   STZ $02
2A:E2EC   8   8   STZ $03           ; Redispatch on this visit.
2A:E2EE   8   8   RTS
```

### 2A:E2EF

Action 6 prepares the horizontal shot.

```asm
; Source    M   X   Instruction       Interpretation
2A:E2EF   8   8   LDX $03
2A:E2F1   8   8   JMP ($E2F4,X)     ; Six substeps lead through the marker gate.
```

### 2A:E300

Prepare the horizontal request.

```asm
; Source    M   X   Instruction       Interpretation
2A:E300   8   8   JSL $0481A8
2A:E304   8   8   LDA #$08
2A:E306   8   8   JSL $08C690       ; Start group $94 sequence 8.
2A:E30A   8   8   LDA #$00
2A:E30C   8   8   JSR $E6BA
2A:E30F   8   8   STZ $37
2A:E311   8   8   STZ $28
2A:E313   8   8   LDA #$02
2A:E315   8   8   STA $03           ; Enter two preliminary substeps.
2A:E317   8   8   RTS
```

### 2A:E318

Increase the paired values.

```asm
; Source    M   X   Instruction       Interpretation
2A:E318   8   8   LDA $00CB
2A:E31B   8   8   INC A
2A:E31C   8   8   STA $00CB
2A:E31F   8   8   STA $00CC
2A:E322   8   8   CMP #$1F
2A:E324   8   8   BNE $2A:E32A      ; At $1F change to substep 4.
2A:E326   8   8   LDA #$04
2A:E328   8   8   STA $03
2A:E32A   8   8   RTS
```

### 2A:E32B

Decrease the paired values.

```asm
; Source    M   X   Instruction       Interpretation
2A:E32B   8   8   LDA $00CB
2A:E32E   8   8   DEC A
2A:E32F   8   8   DEC A
2A:E330   8   8   STA $00CB
2A:E333   8   8   STA $00CC
2A:E336   8   8   BPL $2A:E34A      ; Remain until negative, then clear both.
2A:E338   8   8   STZ $00CB
2A:E33B   8   8   STZ $00CC
2A:E33E   8   8   JSL $0481A8
2A:E342   8   8   LDA #$1B
2A:E344   8   8   STA $28
2A:E346   8   8   LDA #$06
2A:E348   8   8   STA $03           ; Enter the first marker wait.
2A:E34A   8   8   RTS
```

### 2A:E34B

Consume the first nonzero marker.

```asm
; Source    M   X   Instruction       Interpretation
2A:E34B   8   8   JSL $08C673
2A:E34F   8   8   LDA $0F
2A:E351   8   8   BEQ $2A:E35E      ; Wait for the first signal at advance 27.
2A:E353   8   8   LDA #$1E
2A:E355   8   8   JSR $E6BA
2A:E358   8   8   STZ $0F           ; Clear the first marker explicitly.
2A:E35A   8   8   LDA #$08
2A:E35C   8   8   STA $03           ; Arm substep 8.
2A:E35E   8   8   RTS
```

### 2A:E35F

Parameter 2 request from the next positive marker.

```asm
; Source    M   X   Instruction       Interpretation
2A:E35F   8   8   JSL $08C673
2A:E363   8   8   LDA $0F
2A:E365   8   8   BEQ $2A:E380      ; Zero waits.
2A:E367   8   8   BMI $2A:E378      ; Negative ends the wait.
2A:E369   8   8   LDA #$2B
2A:E36B   8   8   JSL $00851E
2A:E36F   8   8   LDA #$30          ; The positive pulse at advance 29 selects ID $30.
2A:E371   8   8   LDX #$02
2A:E373   8   8   LDY #$00
2A:E375   8   8   JMP $E5A2         ; Tail-call with parameter 2, ordinal zero. The pulse expires on the next advance.
```

### 2A:E378

Begin the horizontal recovery.

```asm
; Source    M   X   Instruction       Interpretation
2A:E378   8   8   LDA #$10
2A:E37A   8   8   STA $34           ; Set a sixteen-visit delay.
2A:E37C   8   8   LDA #$0A
2A:E37E   8   8   STA $03           ; Select the recovery step.
2A:E380   8   8   RTS
```

### 2A:E381

End the horizontal recovery.

```asm
; Source    M   X   Instruction       Interpretation
2A:E381   8   8   DEC $34
2A:E383   8   8   BNE $2A:E389      ; Zero returns to the action selector.
2A:E385   8   8   STZ $02
2A:E387   8   8   STZ $03
2A:E389   8   8   RTS
```

### 2A:E4EA

Action $0A requests the fan.

```asm
; Source    M   X   Instruction       Interpretation
2A:E4EA   8   8   LDX $03
2A:E4EC   8   8   JMP ($E4EF,X)     ; Use four program-bank substeps.
```

### 2A:E4F7

Prepare the fan.

```asm
; Source    M   X   Instruction       Interpretation
2A:E4F7   8   8   JSL $0481A8
2A:E4FB   8   8   LDA #$10
2A:E4FD   8   8   JSL $08C690       ; Select sequence $10.
2A:E501   8   8   LDA #$00
2A:E503   8   8   JSR $E6BA
2A:E506   8   8   LDA #$02
2A:E508   8   8   STA $03           ; Advance to the negative marker wait.
2A:E50A   8   8   RTS
```

### 2A:E50B

Request the fan in reverse ordinal order.

```asm
; Source    M   X   Instruction       Interpretation
2A:E50B   8   8   JSL $08C673
2A:E50F   8   8   LDA $0F
2A:E511   8   8   BPL $2A:E534      ; The negative marker occurs on sequence advance 16.
2A:E513   8   8   STZ $1F60         ; Reset $1F60 before any allocation.
2A:E516   8   8   LDA #$04
2A:E518   8   8   STA $0004         ; Use separate absolute scratch $0004 for the loop.
2A:E51B   8   8   LDA #$30
2A:E51D   8   8   LDX #$04
2A:E51F   8   8   LDY $0004         ; Y counts 4, 3, 2, 1, 0.
2A:E522   8   8   JSR $E5A2         ; ID $30 and parameter 4 on every attempt.
2A:E525   8   8   DEC $0004
2A:E528   8   8   BPL $2A:E51B      ; Continue through all five regardless of failure.
2A:E52A   8   8   LDA #$70
2A:E52C   8   8   JSL $00851E
2A:E530   8   8   LDA #$04
2A:E532   8   8   STA $03           ; Wait for launches even if capacity was insufficient.
2A:E534   8   8   RTS
```

### 2A:E535

Wait for five launches.

```asm
; Source    M   X   Instruction       Interpretation
2A:E535   8   8   LDA $1F60
2A:E538   8   8   CMP #$05
2A:E53A   8   8   BNE $2A:E544      ; Only exact equality advances. No local timeout or replacement is visible.
2A:E53C   8   8   LDA #$20
2A:E53E   8   8   STA $34           ; Set 32 visits after the fifth launch.
2A:E540   8   8   LDA #$06
2A:E542   8   8   STA $03           ; Select recovery.
2A:E544   8   8   RTS
```

### 2A:E545

Fan recovery.

```asm
; Source    M   X   Instruction       Interpretation
2A:E545   8   8   DEC $34
2A:E547   8   8   BNE $2A:E54D      ; On the 32nd decrement clear both selectors.
2A:E549   8   8   STZ $02
2A:E54B   8   8   STZ $03
2A:E54D   8   8   RTS
```

### 08:C690

Resolve the group and sequence for control timing.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Save the selector. Its high byte will be masked.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Group $94 selects the triple at $2F:A1BC.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the third byte into DB.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read a relative word at twice the sequence number.
08:C6BF  16  16   ADC $14
08:C6C1  16  16   STA $14           ; Use the current record address.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Load duration.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Write marker to +$0F.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
```

### 08:C673

Advance the duration marker.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13
08:C679   8   8   BNE $08:C6D8      ; A nonzero countdown preserves the existing marker.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Step three bytes on expiry.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; Negative markers additionally follow a relative word.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)
08:C68E  16   8   BRA $08:C6C1
```

### 08:C6D8

Restore caller registers.

```asm
; Source    M   X   Instruction       Interpretation
08:C6D8   8   8   PLB               ; Restore DB then P.
08:C6D9   8   8   PLP
```

### 08:C6DA

Return to the body or shot.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; These uses return M8 X8.
```

## Sources

- `docs/bosses/X2.md`
- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/NeoSigma.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `tools/parity/test_x2_bank2a_neo_combat.py`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/NeoSigma.cs`

## Open questions

- Static analysis of control fields only. Timing assumes the inherited group $94, normal dispatch and no outside writers. Damage, slot clearing, changed $1F60 or a restricted pass may interrupt the waits. The partial fan allocation hazard does not prove a gameplay lock.
- The inventory and original tuple establish identity. Final-route admission remains unresolved. The core NeoSigma subclass is empty. I did not test progression, arena activation or live contact behavior.
- The CPU probe tests all 16 low nibbles in six positions and five raw HP states. For player Y at least 3456 the position region is zero. Above that line, X below 3632 or at least 3792 selects one, otherwise two. Each set of three unsigned thresholds selects offsets 2, 8, 10 then 6 by successive failures of the less-than tests. Actor HP $81 still uses the high group. Each receipt covers three bytes at X=0,4,8. The unused byte after each triple remains unclaimed.
- Use stage 05 event 50, actor (3776,3487), grounded player (3751,3493) facing right, seed 0, 2, 4 or 8 and HP one or two. Place the buster for an ordinary first-slot launch. Freeze player physics for the shooting scan. All eight post-launch centers coincide with the actor. Before checking damage, the decision loop installs action 2, 8, 10 or 6 respectively. Only action two bypasses the player check here. All four still check the weapon. Action six first clears +$28 at $2A:E311, preserving HP. The other three enter the defeat state at HP one, or set HP=$81, row five and timer 59 from HP two. The historical NeoSigma class has no equivalent policy. Capture live overlap frequency and movement in a full input route separately.
