# X2 — Rideroid G pilot projectile $21, release, visibility and player contact

X2 projectile $21 uses the independent eight-slot pool at $1318. The Rideroid G pilot can switch to action $14 when the armor is claimed. An eligible marker requests a shot at X plus or minus 19 and Y minus 6. Its first dispatched update already adds or subtracts three pixels, recomputes visibility and calls contact. Losing visibility suppresses contact then causes cleanup on the next ordinary dispatch. The ordinary player-hit path returns to the pool with no explicit projectile kill. With body conversion enabled, ID $21 selects a charge increment of $0E00 before saturation.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Controller direct page | +$01 | 1 | Initially zero from the free-header test, then one for active updates. | `03:9E33`, `03:9E37` |
| Controller direct page | +$0E | 1 | Live visibility marker, one initially and $81 when in range. | `03:9E4F`, `03:9E70` |
| Controller direct page | +$11 | 1 | Bit 6 selects positive horizontal motion. Remaining initial bits become $34. | `03:9E3F`, `03:9E45`, `03:9E56` |
| Controller direct page | +$12 | 1 | Initial queue offset zero. | `03:9E47` |
| Controller direct page | +$16 | 1 | Program group eight. | `03:9E68` |
| Controller direct page | +$18 | 1 | Control byte cleared at startup. | `03:9E3B` |
| Controller direct page | +$1A | 2 | Signed horizontal rate in units of 1/256 pixel, plus or minus $0300. | `03:9E5D`, `03:9E78` |
| Controller direct page | +$20 | 2 | Bank $06 offset of contact descriptor $CDD4. | `03:9E5F`, `03:9E62` |
| Controller direct page | +$26 | 1 | Raw contact damage one. | `03:9E4B` |
| Controller direct page | +$27 | 1 | Live byte one for the shared contact gate. | `03:9E4D` |
| Controller direct page | +$28 | 1 | Receiver row cleared at startup. | `03:9E3D` |
| Controller direct page | +$30 | 1 | Local byte cleared at startup. | `03:9E39` |
| Projectile slot | +$00 | 2 | Allocator requires the full word zero. Activation increments only the low byte. | `00:DB21`, `03:9BFC`, `80:D162`, `00:DB69` |
| Projectile slot | +$04 | 3 | Fixed-point X with fraction first. Launch supplies only integer X. | `03:9C20`, `00:D9E6`, `00:D9EA`, `00:D9F6`, `00:D9FE` |
| Projectile slot | +$08 | 2 | Integer Y at parent minus six. No local vertical motion. | `03:9C10`, `80:D1B0`, `00:D86B` |
| Projectile slot | +$0A | 1 | Local ID $21, also the meter word index. | `03:9C01`, `80:D1BA`, `08:D99E` |
| Projectile slot | +$22 | 2 | Ordinary pre-movement X snapshot. | `80:D1AE` |
| Projectile slot | +$24 | 2 | Ordinary pre-movement Y snapshot. | `80:D1B2` |
| Rideroid G parent | +$02 | 1 | Body action, $14 while shooting. | `03:984B`, `03:9E2E` |
| Rideroid G parent | +$03 | 1 | Shoot phase 0, 2 or 4. | `03:9E30`, `03:9BD6`, `03:9BE7`, `03:9C35` |
| Rideroid G parent | +$0F | 1 | Bit 6 requests a shot, then bit 7 starts the pause. | `03:9BF2`, `03:9C25` |
| Rideroid G parent | +$33 | 1 | Sampled facing used for both launch offset and child motion. | `03:9D02`, `03:9C04`, `03:9C16` |
| Rideroid G parent | +$34 | 1 | Pause countdown, reloaded to $3C. | `03:9C2B`, `03:9BE1` |
| Vehicle $0CC8 | +$10 | 1 | Bit 6 selects the contested armor path. | `03:9CE8` |
| Low WRAM | $1F26 | 1 | Projectile scan mode checked on entry and within the loop. | `80:CECA`, `80:D169`, `80:D197` |
| Low WRAM | $1FCA | 2 | Meter with high flags, capped at $1C00 before setting those flags. | `08:D990`, `08:D9A5`, `08:D9C7` |
| Bank $06 charge words | $B0E6 + 2 * $21 | 2 | Little-endian $0E00 at $B128. | `08:D9A3`, `08:D9AC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Restricted projectile scan. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Ordinary projectile scan. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Ordinary type 3 scan. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Ordinary projectile dispatcher. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Restricted entry skips the coordinate snapshot. |
| `80:FA79` | `3D FB` | `80` | `80:FB3D` | `80:D1BE` | Word table $FA37 plus twice local ID $21. |
| `80:FB3E` | `33 9E 03` | encoded | `03:9E33` | `80:FB3D` | Three-byte little-endian controller address. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Body dispatcher. |
| `80:FBEC` | `45 FD` | `80` | `80:FD45` | `80:D225` | Type 3 ID $2F at $FB8E + $5E. |
| `80:FD46` | `90 97 03` | encoded | `03:9790` | `80:FD45` | Rideroid G controller. |
| `03:9795` | `9B 97` | `03` | `03:979B` | `03:9792` | Even offset $00. Initialize. |
| `03:9797` | `39 98` | `03` | `03:9839` | `03:9792` | Even offset $02. Run actions. |
| `03:9799` | `9B 9C` | `03` | `03:9C9B` | `03:9792` | Even offset $04. Death. |
| `03:98BF` | `DB 98` | `03` | `03:98DB` | `03:984D` | Action zero checks armor ownership after its subroutine. |
| `03:98C1` | `35 99` | `03` | `03:9935` | `03:984D` | Action two can check the same condition at landing. |
| `03:98D3` | `D6 9B` | `03` | `03:9BD6` | `03:984D` | Action $14 selects the firing routine. |
| `03:98E1` | `E8 9C` | `03` | `03:9CE8` | `03:98E0` | Waiting-action claim test. |
| `03:996D` | `E8 9C` | `03` | `03:9CE8` | `03:996C` | Boarding claim test. |
| `03:9CF0` | `2E 9E` | `03` | `03:9E2E` | `03:9CEF` | Set the action and reset its substate. |
| `03:9BDB` | `E5 9B` | `03` | `03:9BE5` | `03:9BD8` | Even offset $00. Select script and sample facing. |
| `03:9BDD` | `F2 9B` | `03` | `03:9BF2` | `03:9BD8` | Even offset $02. Test the live marker. |
| `03:9BDF` | `E1 9B` | `03` | `03:9BE1` | `03:9BD8` | Even offset $04. Wait until the next firing cycle. |
| `03:9BEC` | `90 C6 08` | encoded | `08:C690` | `03:9BEB` | Start the firing program. |
| `03:9BF0` | `F5 9C` | `03` | `03:9CF5` | `03:9BEF` | Sample player side. |
| `03:9BF7` | `1C DB 00` | encoded | `00:DB1C` | `03:9BF6` | Try to reserve a projectile record. |
| `03:9C30` | `90 C6 08` | encoded | `08:C690` | `03:9C2F` | Set the pause program. |
| `03:9C38` | `73 C6 08` | encoded | `08:C673` | `03:9C37` | Advance the current pilot program. |
| `03:9E60` | `D4 CD` | `06` | `06:CDD4` | `03:9E5F` | Four-byte contact record in the normal gameplay data bank. |
| `03:9E6D` | `90 C6 08` | encoded | `08:C690` | `03:9E6C` | Set the projectile program once. |
| `03:9E75` | `67 DB 00` | encoded | `00:DB67` | `03:9E74` | Clear this projectile record on a zero visibility gate. |
| `03:9E79` | `E3 D9 00` | encoded | `00:D9E3` | `03:9E78` | Horizontal-only signed integration. |
| `03:9E7D` | `59 D8 00` | encoded | `00:D859` | `03:9E7C` | Post-move visibility. |
| `03:9E81` | `52 D7 08` | encoded | `08:D752` | `03:9E80` | Tail-call contact against player or vehicle. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Index zero visibility queue. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Inclusive player overlap. |
| `08:D775` | `63 D9` | `08` | `08:D963` | `08:D774` | Apply player response. |
| `08:D785` | `65 D8 08` | encoded | `08:D865` | `08:D784` | Inclusive vehicle overlap. |
| `08:D790` | `72 DA` | `08` | `08:DA72` | `08:D78F` | Vehicle nonzero selector response. |
| `08:D793` | `28 DA` | `08` | `08:DA28` | `08:D792` | Vehicle zero selector response. |
| `08:D9AD` | `E6 B0` | `06` | `06:B0E6` | `08:D9AC` | Base of the ID-indexed charge word table in data bank $06. |
| `08:D9CD` | `15 DA` | `08` | `08:DA15` | `08:D9CC` | Mitigation after energy conversion. |
| `03:98E3` | `E9 98` | `03` | `03:98E9` | `03:98DD` | Even offset $00. Enter the waiting action. |
| `03:98E5` | `F3 98` | `03` | `03:98F3` | `03:98DD` | Even offset $02. Check approach. |
| `03:98E7` | `16 99` | `03` | `03:9916` | `03:98DD` | Even offset $04. Wait before boarding. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CECA

Projectile pass selection.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26         ; Nonzero $1F26 selects the restricted projectile scan.
80:CECD   8   8   BEQ $80:CED4
80:CECF   8   8   JSR $D17C
80:CED2   8   8   BRA $80:CED7      ; Continue to the next pool.
```

### 80:CED4

Ordinary projectile pass precedes the later type 3 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Call the ordinary projectile scan when $1F26 was zero.
80:CED7   8   8   LDX $1F28         ; Another pool runs between the projectile and type 3 passes.
80:CEDA   8   8   BEQ $80:CEE1
80:CEDC   8   8   JSR $CFC3
80:CEDF   8   8   BRA $80:CEE4
```

### 80:CEE1

Select the later type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1
80:CEE4   8   8   LDA $1F27         ; Nonzero $1F27 chooses the restricted body scan.
80:CEE7   8   8   BEQ $80:CEEE
80:CEE9   8   8   JSR $D1E3
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Ordinary type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; A pilot firing here has already missed the earlier projectile scan of this scheduler pass.
```

### 80:D15A

Ordinary scan of eight $40-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Base $1318, exclusive end $1518.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169
80:D166   8   8   JSR $D1AA         ; Active slots reach the position snapshot and dispatcher.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; Recheck the scan mode after each slot.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance one projectile record.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197
80:D188   8   8   BPL $80:D18F      ; A nonnegative active header can only take the visibility fallback here.
80:D18A   8   8   JSR $D1B4         ; Enter after the snapshot for negative headers.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Restricted fallback and scan maintenance.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Only flagged records request visibility here.
80:D193   8   8   JSL $00D859
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Mode change rejoins the ordinary loop.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040        ; Same stride and upper bound as the ordinary scan.
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Save prior integer coordinates and dispatch the projectile.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save X and Y before movement.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
80:D1B4  16   8   SEP #$20          ; The restricted path can enter here with M8 already set.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear only bit 7 of the previous visibility byte.
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Use twice the local ID as a byte offset into program-bank words.
```

### 80:FB3D

Long-call bridge for local ID $21.

```asm
; Source    M   X   Instruction       Interpretation
80:FB3D   8   8   JSL $039E33       ; Call the controller with D at the current slot. The following RTS returns through the pool dispatch.
80:FB41   8   8   RTS
```

### 80:D1C1

Parent pool begins at $0D18.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; Dispatch an active type 3 body.
```

### 80:D211

Type 3 selector path.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; Read the parent ID and double it.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Body ID $2F uses its own table.
```

### 80:FD45

Rideroid G parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD45   8   8   JSL $039790       ; Enter the type 3 controller.
80:FD49   8   8   RTS
```

### 03:9790

Parent main dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:9790   8   8   LDX $01
03:9792   8   8   JMP ($9795,X)     ; Even state two reaches the action path.
```

### 03:9839

Active parent range gate.

```asm
; Source    M   X   Instruction       Interpretation
03:9839   8   8   JSL $00D813
03:983D   8   8   BCC $03:9843      ; Carry clear allows the active path.
03:983F   8   8   JML $00DB4B       ; Otherwise tail-call parent retirement.
```

### 03:9843

Dispatch the current pilot action.

```asm
; Source    M   X   Instruction       Interpretation
03:9843   8   8   LDA $7F8325
03:9847   8   8   ORA $33           ; Include the stored facing.
03:9849   8   8   STA $11
03:984B   8   8   LDX $02
03:984D   8   8   JSR ($98BF,X)     ; Action $14 selects the shot phase table.
03:9850   8   8   JSL $00D859       ; Run parent visibility after the action. Index width can still be 16 after a release attempt. The long call has fixed length.
```

### 03:98DB

Pilot waiting action.

```asm
; Source    M   X   Instruction       Interpretation
03:98DB   8   8   LDX $03
03:98DD   8   8   JSR ($98E3,X)
03:98E0   8   8   JMP $9CE8         ; Check the armor claim after substate work.
```

### 03:9966

Boarding landing check.

```asm
; Source    M   X   Instruction       Interpretation
03:9966   8   8   LDA $2B
03:9968   8   8   BIT #$04
03:996A   8   8   BEQ $03:999A      ; If bit 2 is clear, skip this check.
03:996C   8   8   JSR $9CE8         ; A claim leads to firing instead of completing the mounting path.
03:996F   8   8   BNE $03:999A
```

### 03:9CE8

Claimed armor forces action $14.

```asm
; Source    M   X   Instruction       Interpretation
03:9CE8   8   8   BIT $0CD8         ; Test bit 6 of the separate vehicle at $0CC8 plus $10.
03:9CEB   8   8   BVC $03:9CF2
03:9CED   8   8   LDA #$14
03:9CEF   8   8   JMP $9E2E         ; Install the shoot action when claimed.
```

### 03:9CF2

Unclaimed armor return.

```asm
; Source    M   X   Instruction       Interpretation
03:9CF2   8   8   LDA #$00          ; Return zero without changing the action.
03:9CF4   8   8   RTS
```

### 03:9E2E

Common action setter.

```asm
; Source    M   X   Instruction       Interpretation
03:9E2E   8   8   STA $02           ; Write the requested action and reset the phase.
03:9E30   8   8   STZ $03
03:9E32   8   8   RTS
```

### 03:9BD5

Shared return while waiting.

```asm
; Source    M   X   Instruction       Interpretation
03:9BD5   8   8   RTS               ; The pause branch reuses this RTS without a script tick.
```

### 03:9BD6

Shoot action phase dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:9BD6   8   8   LDX $03
03:9BD8   8   8   JMP ($9BDB,X)     ; Phase $04 counts down. Phase $02 resumes at the marker test without resampling facing.
```

### 03:9BE1

Pause expiry falls through to a fresh firing cycle.

```asm
; Source    M   X   Instruction       Interpretation
03:9BE1   8   8   DEC $34           ; Decrement before testing. The sixtieth call from $3C immediately restarts.
03:9BE3   8   8   BNE $03:9BD5
03:9BE5   8   8   LDA #$02
03:9BE7   8   8   STA $03           ; Select phase two and program $1E.
03:9BE9   8   8   LDA #$1E
03:9BEB   8   8   JSL $08C690
03:9BEF   8   8   JSR $9CF5         ; Set facing from the player position once at cycle start.
03:9BF2   8   8   BIT $0F
03:9BF4   8   8   BVC $03:9C25      ; Without bit 6, bypass allocation and continue to the sign test with byte indices.
03:9BF6   8   8   JSL $00DB1C       ; Scan for a zero header word. Both return paths have M8 and X16.
```

### 03:9CF5

Sample facing for this shot.

```asm
; Source    M   X   Instruction       Interpretation
03:9CF5   8   8   REP #$20
03:9CF7  16   8   LDX #$40
03:9CF9  16   8   LDA $09DD
03:9CFC  16   8   CMP $05           ; Compare player X with pilot X as unsigned words.
03:9CFE  16   8   BCS $03:9D02      ; Equality keeps the $40 direction.
03:9D00  16   8   LDX #$00
03:9D02  16   8   STX $33           ; Store either zero or $40.
03:9D04  16   8   SEP #$20
03:9D06   8   8   RTS
```

### 00:DB1C

Eight-slot projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Begin at $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Branch on a zero header word. A successful caller will activate the low byte only.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Stop before $1518 after eight attempts.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return nonzero on failure.
00:DB35   8  16   RTL
```

### 00:DAFF

Successful allocation return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Preserve X as a word, select byte A and force Z set.
00:DB01   8  16   RTL
```

### 03:9BFA

Initialize a projectile only when allocation succeeded.

```asm
; Source    M   X   Instruction       Interpretation
03:9BFA   8  16   BNE $03:9C25      ; A full pool skips the child writes. Marker processing continues either way.
03:9BFC   8  16   INC $0000,X       ; The low header becomes one. The high byte stays zero for first dispatch.
03:9BFF   8  16   LDA #$21
03:9C01   8  16   STA $000A,X       ; Select local projectile ID $21.
03:9C04   8  16   LDA $33
03:9C06   8  16   STA $0011,X       ; Copy the saved direction, without storing a parent address.
03:9C09   8  16   REP #$21
03:9C0B  16  16   LDA $08
03:9C0D  16  16   ADC #$FFFA
03:9C10  16  16   STA $0008,X       ; Integer Y = parent Y minus six.
03:9C13  16  16   LDA #$0013
03:9C16  16  16   BIT $32           ; Word BIT at +$32 exposes bit 6 of +$33.
03:9C18  16  16   BVS $03:9C1D
03:9C1A  16  16   LDA #$FFED
03:9C1D  16  16   CLC
03:9C1E  16  16   ADC $05
03:9C20  16  16   STA $0005,X       ; Integer X receives plus 19 when set or minus 19 when clear. Neither fraction byte is set here.
03:9C23  16  16   SEP #$20
```

### 03:9C25

End-marker logic on all release paths.

```asm
; Source    M   X   Instruction       Interpretation
03:9C25   8  16   LDA $0F           ; The no-marker path arrives with X8. Allocation leaves X16. No width-dependent index operand follows.
03:9C27   8  16   BPL $03:9C37      ; Test bit 7 after the possible allocation.
03:9C29   8  16   LDA #$3C
03:9C2B   8  16   STA $34           ; A terminal marker reloads 60, selects program $1D and changes the phase to four.
03:9C2D   8  16   LDA #$1D
03:9C2F   8  16   JSL $08C690
03:9C33   8  16   LDA #$04
03:9C35   8  16   STA $03
03:9C37   8  16   JSL $08C673       ; Advance the current program once, including the transition call.
03:9C3B   8  16   RTS
```

### 03:9E33

Projectile startup and common entry gate.

```asm
; Source    M   X   Instruction       Interpretation
03:9E33   8   8   LDX $01
03:9E35   8   8   BNE $03:9E70      ; Reentries skip initialization and test the remaining visibility byte.
03:9E37   8   8   INC $01           ; Set the initialized marker.
03:9E39   8   8   STZ $30
03:9E3B   8   8   STZ $18
03:9E3D   8   8   STZ $28
03:9E3F   8   8   LDA $11
03:9E41   8   8   AND #$40          ; Keep only facing and set fixed bits $34.
03:9E43   8   8   ORA #$34
03:9E45   8   8   STA $11
03:9E47   8   8   STZ $12
03:9E49   8   8   LDA #$01
03:9E4B   8   8   STA $26           ; Set damage, live byte and initial visibility to one.
03:9E4D   8   8   STA $27
03:9E4F   8   8   STA $0E
03:9E51   8   8   REP #$20
03:9E53  16   8   LDA #$0300
03:9E56  16   8   BIT $10           ; Read the high-byte direction bit via a word BIT.
03:9E58  16   8   BVS $03:9E5D
03:9E5A  16   8   LDA #$FD00
03:9E5D  16   8   STA $1A           ; Signed rate $0300 or $FD00 moves three pixels per call.
03:9E5F  16   8   LDA #$CDD4
03:9E62  16   8   STA $20           ; Install the zero-offset half-extents (5,4) at $06:CDD4.
03:9E64  16   8   SEP #$20
03:9E66   8   8   LDA #$08
03:9E68   8   8   STA $16
03:9E6A   8   8   LDA #$04
03:9E6C   8   8   JSL $08C690       ; Select program four once and fall through on this same call.
03:9E70   8   8   LDA $0E
03:9E72   8   8   BNE $03:9E78      ; A prior $81 became $01 at dispatch. A prior zero triggers cleanup.
03:9E74   8   8   JML $00DB67       ; Retire before further movement.
```

### 03:9E78

Horizontal movement, visibility, then contact.

```asm
; Source    M   X   Instruction       Interpretation
03:9E78   8   8   JSL $00D9E3       ; The first move puts the shot 22 pixels from the original integer X for a stationary origin, including its launch offset.
03:9E7C   8   8   JSL $00D859       ; Refresh visibility with the new position.
03:9E80   8   8   JML $08D752       ; Contact is a tail call. No local post-contact removal or script tick follows.
```

### 00:D9E3

Add horizontal rate to the fractional and low coordinate bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E3   8   8   PHP
00:D9E4   8   8   REP #$21          ; Use a word addition with carry initially clear.
00:D9E6  16   8   LDA $04
00:D9E8  16   8   ADC $1A
00:D9EA  16   8   STA $04
00:D9EC  16   8   SEP #$20
00:D9EE   8   8   BIT $1B
00:D9F0   8   8   BMI $00:D9FA      ; Sign-extend the rate through the upper coordinate byte.
00:D9F2   8   8   LDA $06
00:D9F4   8   8   ADC #$00          ; Positive rate propagates carry only.
00:D9F6   8   8   STA $06
00:D9F8   8   8   PLP
```

### 00:D9F9

Positive rate return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F9   8   8   RTL               ; Caller status restored.
```

### 00:D9FA

Negative horizontal rate.

```asm
; Source    M   X   Instruction       Interpretation
00:D9FA   8   8   LDA $06
00:D9FC   8   8   ADC #$FF          ; Add $FF plus the carry from the low word.
00:D9FE   8   8   STA $06
00:DA00   8   8   PLP
```

### 00:DA01

Negative rate return.

```asm
; Source    M   X   Instruction       Interpretation
00:DA01   8   8   RTL               ; Caller status restored.
```

### 00:D859

Post-move visibility window.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Accept ordinary relative X from -32 to 287 inclusive.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Accept ordinary relative Y from -16 to 239 inclusive.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Outside the window, clear +$0E and return. Current contact then skips the player.
00:D87D   8   8   RTL
```

### 00:D87E

In-range status.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Mark $81 and select a queue by the local offset.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; This projectile initialized the offset to zero.
```

### 00:DB67

Clear selected pairs of projectile bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Zero header and states.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E           ; Clear visibility and marker.
00:DB6F  16   8   STZ $2C           ; Also clear +$2C and +$2D. No full slot wipe.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:D752

Player-contact gate.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; A zero live byte skips contact.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Check freshly updated visibility and the global inhibit.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Either nonzero player flag sends control to the vehicle fallback.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; Test player record $09D8 using the contact descriptor.
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963         ; Overlap jumps directly to damage handling.
```

### 08:D777

Alternative vehicle contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8
08:D77A   8  16   BEQ $08:D795      ; Require a live vehicle and zero at $0CF8.
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795
08:D781   8  16   LDX #$0CC8
08:D784   8  16   JSL $08D865       ; Use the same overlap service with X=$0CC8.
08:D788   8  16   BCC $08:D795
08:D78A   8  16   LDA $0CD2
08:D78D   8  16   BEQ $08:D792      ; Vehicle selector zero chooses a different response.
08:D78F   8  16   JMP $DA72
```

### 08:D792

Vehicle selector zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D792   8  16   JMP $DA28         ; Tail branch to the corresponding response.
```

### 08:D795

Contact rejected or missed.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; Restore byte indices and return zero.
08:D797   8   8   LDA #$00
08:D799   8   8   RTL
```

### 08:D7D0

Inactive record return.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0   8  16   SEP #$30          ; Force byte widths and return zero.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:D95E

Overlap accepted without positive damage.

```asm
; Source    M   X   Instruction       Interpretation
08:D95E   8  16   SEP #$10          ; Return one even if the signed damage test skipped the hurt writes.
08:D960   8   8   LDA #$01
08:D962   8   8   RTL
```

### 08:D963

Player damage and the ID-specific meter conversion.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26           ; This projectile supplied positive damage one.
08:D965   8  16   BEQ $08:D95E
08:D967   8  16   BMI $08:D95E
08:D969   8  16   INC $0A08
08:D96C   8  16   INC $0A62
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D
08:D979   8  16   LDA $26
08:D97B   8  16   STA $0000
08:D97E   8  16   STZ $0001
08:D981   8  16   LDA $1FD0         ; Body upgrade bit 2 enables conversion and mitigation.
08:D984   8  16   BIT #$04
08:D986   8  16   BEQ $08:D9CF
08:D988   8  16   REP #$20
08:D98A  16  16   TDC
08:D98B  16  16   CMP #$1318        ; All slots in this projectile pool satisfy the unsigned address lower bound.
08:D98E  16  16   BCC $08:D9CA
08:D990  16  16   LDA $1FCA
08:D993  16  16   AND #$3FFF
08:D996  16  16   CMP #$1C00        ; Skip conversion when already full.
08:D999  16  16   BCS $08:D9CA
08:D99B  16  16   INC $0001
08:D99E  16  16   LDA $0A
08:D9A0  16  16   AND #$00FF
08:D9A3  16  16   ASL A             ; Twice $21 gives offset $42.
08:D9A4  16  16   TAY
08:D9A5  16  16   LDA $1FCA
08:D9A8  16  16   AND #$3FFF
08:D9AB  16  16   CLC
08:D9AC  16  16   ADC $B0E6,Y       ; $06:B128 contains $0E00, added before the $1C00 clamp.
08:D9AF  16  16   CMP #$1C00
08:D9B2  16  16   BCC $08:D9C4
08:D9B4  16  16   DEC $0001
08:D9B7  16  16   DEC $0001
08:D9BA  16  16   LDA #$0018
08:D9BD  16  16   JSL $008549
08:D9C1  16  16   LDA #$1C00
08:D9C4  16  16   ORA #$C000        ; Set the two high status bits on the resulting energy.
08:D9C7  16  16   STA $1FCA
08:D9CA  16  16   SEP #$20
08:D9CC   8  16   JSR $DA15         ; Mitigate the damage after the meter calculation.
08:D9CF   8  16   LDA $0001
08:D9D2   8  16   BMI $08:D9E0      ; A newly full meter skips the ordinary cue.
08:D9D4   8  16   BEQ $08:D9DA
08:D9D6   8  16   LDA #$0E
08:D9D8   8  16   BRA $08:D9DC
```

### 08:D9DA

Ordinary cue selection and player HP response.

```asm
; Source    M   X   Instruction       Interpretation
08:D9DA   8  16   LDA #$0D
08:D9DC   8  16   JSL $008549
08:D9E0   8  16   LDA $09FF         ; Use the low seven HP bits.
08:D9E3   8  16   AND #$7F
08:D9E5   8  16   SEC
08:D9E6   8  16   SBC $0000
08:D9E9   8  16   STA $09FF
08:D9EC   8  16   BEQ $08:D9F0
08:D9EE   8  16   BPL $08:D9FD
08:D9F0   8  16   STZ $09FF         ; Zero or underflow triggers the zero-health path.
08:D9F3   8  16   LDA #$8C
08:D9F5   8  16   STA $0A7B
08:D9F8   8  16   LDA #$80
08:D9FA   8  16   TRB $0A7D
08:D9FD   8  16   LDA #$80
08:D9FF   8  16   TSB $09FF         ; Mark the hit on the player.
08:DA02   8  16   LDA #$00
08:DA04   8  16   LDY $05
08:DA06   8  16   CPY $09DD
08:DA09   8  16   BCC $08:DA0D
08:DA0B   8  16   LDA #$40
08:DA0D   8  16   STA $0A41
08:DA10   8  16   SEP #$10          ; Restore byte indices and return one. No store clears the projectile header here.
08:DA12   8   8   LDA #$01
08:DA14   8   8   RTL
```

### 08:DA15

Mitigate contact damage.

```asm
; Source    M   X   Instruction       Interpretation
08:DA15   8  16   LDA $0000
08:DA18   8  16   DEC A
08:DA19   8  16   CMP #$01
08:DA1B   8  16   BCS $08:DA1F
08:DA1D   8  16   LDA #$01          ; Raw damage one is clamped back to one after decrement.
08:DA1F   8  16   CMP #$05
08:DA21   8  16   BCC $08:DA24
08:DA23   8  16   DEC A
08:DA24   8  16   STA $0000         ; Update scratch damage only.
08:DA27   8  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/enemies/native/review/X2-RideroidG.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-body-giga-crush.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGMotion.cs`
- `XSharp.Tests/X2RideroidGReviewTests.cs`

## Open questions

- No stage family maps directly to this projectile pool. The six type 3 ID $2F placements in stages $06 and $08 identify possible parent bodies only. Armor state, availability of a free projectile slot and an actual release depend on play.
- RideroidBullet.OnContactDamage calls Kill. The decoded direct player contact path through $08:D963 does not retire this projectile. An independent removal path in another pass is not excluded.
- RideroidBullet.ThinkOriginalControl advances animation after moving. The native projectile selects once and does not directly call $08:C673 in the movement loop. Asset durations and visual consequences were not analyzed.
- The C# tests cover release timing and the spawn transform. Exact runtime parity, global scheduling outside the shown pass, the vehicle-specific hit handlers and the complete boarding sequence remain untested.
