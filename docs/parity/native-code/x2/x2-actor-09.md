# X2 — Scriver type 3 ID $09, variant dispatch, drill and hop lifecycle

X2 USA type 3 ID $09 reaches $07:8FA8 through the $80:FC8F bridge. Module.cs registers Scriver and Factories.cs maps the same heading and proximity bits. I parsed the 13 event streams through $29:D3D1, checked all 24 selected tuples against events/native.json and matched all enemy_scriver origins and options in entities/entities.json. Stages $00, $02 and $09 contain 7, 7 and 6 placements respectively with 15 subtype $00 and five $40. Only stage $03 uses proximity, at event indices 134 and 140 ($41) and 138 and 144 ($01). All four enter the proximity test during initialization. Other placements start at jump step four and fall from rest. The controller alternates timed jumps with a contact-driven drill, preserves the idle count across drills and tests the camera only in wait and nonlanding airborne branches. Death can request an explosion, five independent fragments and a pickup. Camera release bypasses all three.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scriver, D=$0D18+$40*slot | +$00 | 1 | Occupied if nonzero. Release during the selected mode short-circuits the common tail. | `00:DD8B`, `80:D1C9`, `07:8FB1` |
| Scriver, D=$0D18+$40*slot | +$01 | 1 | Even lifecycle offset from $00 to $16. The selector is already scaled for a word table. Phases $04 and $06 share a return but take different exits. | `07:8FAC`, `07:8FC7`, `07:8FCB`, `07:909C`, `07:90A8`, `07:9108` |
| Scriver, D=$0D18+$40*slot | +$02 | 1 | Even substate within proximity, jump or turn. A zero-parameter placement starts at jump step four. | `07:909E`, `07:90AC`, `07:90AF`, `07:90EB`, `07:910A`, `07:9115`, `07:9265` |
| Scriver, D=$0D18+$40*slot | +$04 | 3 | Fractional X byte followed by integer word. Motion changes both, the home and facing calculations read the integer. | `80:D213`, `07:907F`, `07:908A`, `07:8FE9` |
| Scriver, D=$0D18+$40*slot | +$07 | 3 | Fractional Y byte followed by integer word. | `80:D217`, `07:9081`, `07:90CF` |
| Scriver, D=$0D18+$40*slot | +$0A | 1 | Type 3 ID, $09 for this handler. | `00:DD75`, `80:D221` |
| Scriver, D=$0D18+$40*slot | +$0B | 1 | Event subtype. Bit six sets right facing. The low nibble selects proximity when nonzero. Only $00, $01, $40 and $41 are present in the scanned stages. | `00:DD7B`, `07:905F`, `07:90A0`, `07:90A2` |
| Scriver, D=$0D18+$40*slot | +$0C | 2 | Optional low-word link to the event flag in bank $7E. $00:DD92 installs it on successful event admission. $00:DB4B clears the referenced byte before clearing words +$00, +$02 and +$0E. | `00:DD92`, `07:902D`, `07:90F9`, `07:917D` |
| Scriver, D=$0D18+$40*slot | +$0E | 1 | Visibility flag reset by the dispatcher and recomputed in the draw tail. | `80:D21F`, `07:9035` |
| Scriver, D=$0D18+$40*slot | +$0F | 1 | Current animation flags. Bit seven gates completion in several modes. Bits six and seven unequal enable launch in jump step two. | `07:9102`, `07:912C`, `07:918A`, `07:91A3`, `07:9202`, `07:92C9` |
| Scriver, D=$0D18+$40*slot | +$11 | 1 | Bit six controls orientation. Bits in mask $0E can be cleared by the weapon response and restored next invocation. | `07:8FAA`, `07:8FE1`, `07:8FF1`, `07:8FFD`, `07:9061` |
| Scriver, D=$0D18+$40*slot | +$1A | 2 | Horizontal velocity, signed 8.8. Set to +$0180 or -$0180 and canceled by selected wall responses. | `07:92B8`, `07:916F`, `07:931D` |
| Scriver, D=$0D18+$40*slot | +$1C | 2 | Vertical velocity, signed 8.8 with upward positive. Jump starts at $0500 and airborne motion imposes the $FA00 fall limit after the world sweep. | `07:92BD`, `07:9305`, `07:930B`, `07:9150`, `07:9154` |
| Scriver, D=$0D18+$40*slot | +$1E | 1 | Acceleration byte $40 subtracted from vertical velocity before motion by $00:D98D. | `07:9071`, `07:92C3`, `07:92F5` |
| Scriver, D=$0D18+$40*slot | +$20 | 2 | Collision descriptor word in data bank $06. First four bytes are signed center offsets and half-extents. In left orientation $C14D is (-24,-6,24,18), $C157 is (-8,0,24,12), $C161 is (-31,0,1,3), $C16B is (2,0,16,12). The X offset flips with facing. | `07:9088`, `07:91D9`, `07:91F5`, `07:9216`, `07:9222`, `07:9239`, `07:9247`, `07:925C` |
| Scriver, D=$0D18+$40*slot | +$22 | 4 | Previous integer X and Y words saved before the handler runs. | `80:D215`, `80:D219` |
| Scriver, D=$0D18+$40*slot | +$26 | 1 | Contact damage initialized to two. | `07:9069` |
| Scriver, D=$0D18+$40*slot | +$27 | 1 | Low seven bits are health. Starts at four. | `07:9065`, `07:8FFF`, `07:9001` |
| Scriver, D=$0D18+$40*slot | +$28 | 1 | Damage response table selector set to one. The shared hit path at $08:DAB2 doubles it for a word lookup. | `07:9057`, `07:8FF5` |
| Scriver, D=$0D18+$40*slot | +$2B | 1 | Sweep contact mask. Bits zero and one indicate sides, two marks the floor and three the ceiling. | `07:9158`, `07:9169`, `07:92FD`, `07:9317` |
| Scriver, D=$0D18+$40*slot | +$2F | 1 | Motion flag cleared on initialization, recovery and landing. Full launch writes one and airborne writes $FF. | `07:9073`, `07:9184`, `07:919D`, `07:92A6`, `07:9141` |
| Scriver, D=$0D18+$40*slot | +$31 | 2 | Post-state removal countdown when global $1F72 is positive. No initializer for this word in the controller. | `07:8FBF`, `07:8FC3` |
| Scriver, D=$0D18+$40*slot | +$33 | 1 | Facing clock reset on a permitted turn and held at 149 while inhibited. | `07:907D`, `07:8FCF`, `07:8FD7`, `07:8FDD` |
| Scriver, D=$0D18+$40*slot | +$34 | 1 | Nonzero permits facing. Set by recovery, landing and transitions. Cleared on jump preparation and drill start. | `07:9077`, `07:8FD9`, `07:910C`, `07:9192`, `07:91AB`, `07:920A` |
| Scriver, D=$0D18+$40*slot | +$35 | 1 | Saved +$11 mask $0E from the generic initialization defaults. | `07:905D`, `07:8FA8` |
| Scriver, D=$0D18+$40*slot | +$36 | 1 | Idle count. Resets when it reaches 30, survives the drill phases. | `07:9075`, `07:91B4`, `07:91B8`, `07:91BC` |
| Scriver, D=$0D18+$40*slot | +$37 | 1 | Tip contact byte recomputed each drilling update. Cleared by recovery and landing. | `07:9079`, `07:9182`, `07:919B`, `07:921D`, `07:9234` |
| Scriver, D=$0D18+$40*slot | +$38 | 2 | Integer X at initialization, used to bound outward jump attempts. | `07:908C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FBA0` | `8F FC` | `80` | `80:FC8F` | `80:D225` | Word at $FB8E + 2*$09. No second reference to this veneer in the 128 selector positions. |
| `80:FC90` | `A8 8F 07` | encoded | `07:8FA8` | `80:FC8F` | Long call from the ID $09 bridge. The $00 mirror has the same code. |
| `07:9039` | `51 90` | `07` | `07:9051` | `07:8FAE` | Offset $00 selects initialization. |
| `07:903B` | `AF 90` | `07` | `07:90AF` | `07:8FAE` | Offset $02 selects proximity. |
| `07:903D` | `28 93` | `07` | `07:9328` | `07:8FAE` | Offset $04 selects a return before forced destruction. |
| `07:903F` | `28 93` | `07` | `07:9328` | `07:8FAE` | Offset $06 selects a return before visibility processing. |
| `07:9041` | `B4 91` | `07` | `07:91B4` | `07:8FAE` | Offset $08 selects idle. |
| `07:9043` | `FE 91` | `07` | `07:91FE` | `07:8FAE` | Offset $0A selects windup. |
| `07:9045` | `1B 92` | `07` | `07:921B` | `07:8FAE` | Offset $0C selects drill. |
| `07:9047` | `82 91` | `07` | `07:9182` | `07:8FAE` | Offset $0E selects recovery. |
| `07:9049` | `65 92` | `07` | `07:9265` | `07:8FAE` | Offset $10 selects jump. |
| `07:904B` | `9B 91` | `07` | `07:919B` | `07:8FAE` | Offset $12 selects landing. |
| `07:904D` | `15 91` | `07` | `07:9115` | `07:8FAE` | Offset $14 selects turn. |
| `07:904F` | `3F 91` | `07` | `07:913F` | `07:8FAE` | Offset $16 selects airborne movement. |
| `07:90B4` | `B8 90` | `07` | `07:90B8` | `07:90B1` | Offset $00 selects the proximity test. |
| `07:90B6` | `FE 90` | `07` | `07:90FE` | `07:90B1` | Offset $02 selects completion of the proximity transition. |
| `07:911A` | `1E 91` | `07` | `07:911E` | `07:9117` | Offset $00 selects turn initialization. |
| `07:911C` | `28 91` | `07` | `07:9128` | `07:9117` | Offset $02 selects turn continuation. |
| `07:926A` | `70 92` | `07` | `07:9270` | `07:9267` | Offset $00 selects the home range test. |
| `07:926C` | `C9 92` | `07` | `07:92C9` | `07:9267` | Offset $02 selects the launch marker check. |
| `07:926E` | `F5 92` | `07` | `07:92F5` | `07:9267` | Offset $04 selects motion and contact resolution. |
| `07:9006` | `F0 E0 08` | encoded | `08:E0F0` | `07:9005` | Body explosion request. $08:E0BF tries type 1 ID $02, selector $08 and subtype $05 at the parent's integer position. |
| `07:900C` | `2B B1 01` | encoded | `01:B12B` | `07:900B` | First of five independent type 1 ID $2B allocations. |
| `07:902A` | `F5 DF 08` | encoded | `08:DFF5` | `07:9029` | Class-four drop. Its random draw follows the fragment requests. |
| `07:91DF` | `65 D8 08` | encoded | `08:D865` | `07:91DE` | Collision test with D pointing to Scriver, X16 pointing to the player and carry set for contact. |
| `07:92F6` | `8D D9 00` | encoded | `00:D98D` | `07:92F5` | Integrate Y velocity minus acceleration, X plus horizontal velocity and Y minus vertical velocity. |
| `07:92FA` | `5E CD 08` | encoded | `08:CD5E` | `07:92F9` | Resolve terrain and update +$2B, preserving caller widths and direct page. |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | 0 to 127 return without a pickup. |
| `08:E00F` | `2A E0` | `08` | `08:E02A` | `08:E00A` | 128 to 215 try type 0 ID $02 with subtype $02. |
| `08:E011` | `26 E0` | `08` | `08:E026` | `08:E00A` | 216 to 255 try type 0 ID $02 with subtype $00. |
| `00:DA7B` | `E5 DA` | `00` | `00:DAE5` | `00:DA72` | Type 3 allocator. X=$0006 from the low event nibble doubled at $00:DD4F. A zero first word marks a free slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Ordinary type 3 pass in the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Start of fifteen $40-byte records.
80:D1C6  16   8   TCD               ; D becomes the actor base.
80:D1C7  16   8   SEP #$30          ; A, X and Y are bytes on this path.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip inactive entries.
80:D1CD   8   8   JSR $D211         ; Call position snapshot and selector dispatch.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A pass change selects the restricted scan.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance one record.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Upper bound $10D8 is exclusive.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Save previous coordinates and dispatch on the doubled byte ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Previous X word.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Previous Y word.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Reset bit 7 before this frame's draw test.
80:D221   8   8   LDA $0A           ; The selector is +$0A.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; For $09 the offset $12 selects the little-endian word at $80:FBA0.
```

### 80:FC8F

ID $09 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC8F   8   8   JSL $078FA8       ; Enter $07 with M8/X8 and D still pointing at the record.
80:FC93   8   8   RTS               ; Return to the actor loop after the long return.
```

### 07:8FA8

Common prelude and early release.

```asm
; Source    M   X   Instruction       Interpretation
07:8FA8   8   8   LDA $35           ; Read saved bits before dispatch, even on initialization.
07:8FAA   8   8   TSB $11           ; OR them into +$11. Damage can clear those bits later in this update.
07:8FAC   8   8   LDX $01           ; Even lifecycle byte used directly as the word offset.
07:8FAE   8   8   JSR ($9039,X)     ; The selected phase may chain immediately into a substate.
07:8FB1   8   8   LDA $00
07:8FB3   8   8   BNE $07:8FB6      ; Only occupied records continue into the common contact and retirement path.
07:8FB5   8   8   RTL               ; Off-camera release at $00:DB4B can leave X16 here. No further index operand executes before the loop resets widths.
```

### 07:8FB6

Post-state forced removal, phase exit and facing cadence.

```asm
; Source    M   X   Instruction       Interpretation
07:8FB6   8   8   LDA $1F72
07:8FB9   8   8   BEQ $07:8FC5      ; When $1F72 is zero, skip the forced removal checks.
07:8FBB   8   8   BMI $07:9005      ; A negative control byte goes directly to the death sequence.
07:8FBD   8   8   REP #$20
07:8FBF  16   8   DEC $31           ; For positive values, decrement the actor's 16-bit timer.
07:8FC1  16   8   SEP #$20
07:8FC3   8   8   BEQ $07:9005      ; Only the post-decrement zero takes this path.
07:8FC5   8   8   LDA $01
07:8FC7   8   8   CMP #$04
07:8FC9   8   8   BEQ $07:9005      ; Lifecycle $04 also requests destruction.
07:8FCB   8   8   CMP #$06
07:8FCD   8   8   BEQ $07:9035      ; Lifecycle $06 goes directly to the visibility service.
07:8FCF   8   8   INC $33
07:8FD1   8   8   LDA $33
07:8FD3   8   8   CMP #$96          ; Threshold 150 updates. The initial $95 tests readiness on the first common update.
07:8FD5   8   8   BCC $07:8FF3
07:8FD7   8   8   DEC $33           ; Hold at 149 while the state disallows a turn.
07:8FD9   8   8   LDA $34
07:8FDB   8   8   BEQ $07:8FF3      ; Any nonzero gate permits the pending facing change.
07:8FDD   8   8   STZ $33           ; Restart the cadence.
07:8FDF   8   8   LDA #$40
07:8FE1   8   8   TRB $11           ; Default to left.
07:8FE3   8   8   REP #$20
07:8FE5  16   8   LDA $09DD
07:8FE8  16   8   SEC
07:8FE9  16   8   SBC $05           ; Compare with the current integer position after movement.
07:8FEB  16   8   BMI $07:8FF3      ; Negative signed player X minus actor X keeps left.
```

### 07:8FED

Choose right on equality or a positive difference.

```asm
; Source    M   X   Instruction       Interpretation
07:8FED  16   8   SEP #$20
07:8FEF   8   8   LDA #$40
07:8FF1   8   8   TSB $11           ; Set horizontal facing bit 6.
```

### 07:8FF3

Normalize A to byte width before the weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
07:8FF3   8   8   SEP #$20          ; Both M16 and M8 paths join here.
07:8FF5   8   8   JSL $08D79A       ; Scan eligible weapon slots, $10D8 to $1318 exclusive by $40. Returns M8/X8 via $08:D7D0 or $08:DB70 on ordinary paths.
07:8FF9   8   8   BEQ $07:9031      ; Zero result skips the damage response.
07:8FFB   8   8   LDA #$0E
07:8FFD   8   8   TRB $11           ; Clear bits $0E of +$11 for this update.
07:8FFF   8   8   LDA $27
07:9001   8   8   AND #$7F          ; Only the low seven bits count for survival.
07:9003   8   8   BNE $07:9031      ; A survivor still runs the body contact service.
```

### 07:9005

Death side effects in allocation order.

```asm
; Source    M   X   Instruction       Interpretation
07:9005   8   8   JSL $08E0F0       ; Request the shared body explosion.
07:9009   8   8   LDY #$08
07:900B   8   8   JSL $01B12B       ; First of three requests with Y=$08.
07:900F   8   8   LDY #$08
07:9011   8   8   JSL $01B12B
07:9015   8   8   LDY #$08
07:9017   8   8   JSL $01B12B
07:901B   8   8   LDY #$09
07:901D   8   8   JSL $01B12B       ; Fourth request uses Y=$09.
07:9021   8   8   LDY #$0A
07:9023   8   8   JSL $01B12B       ; Fifth request uses Y=$0A.
07:9027   8   8   LDA #$04
07:9029   8   8   JSL $08DFF5       ; Request loot class four after fragment attempts.
07:902D   8   8   JML $00DB4B       ; Release the actor and any event link.
```

### 07:9031

Surviving actor.

```asm
; Source    M   X   Instruction       Interpretation
07:9031   8   8   JSL $08D752       ; Body contact occurs after the weapon pass.
07:9035   8   8   JML $00D859       ; Visibility only. Unsigned tests X-cameraX+32 < 320 and Y-cameraY+16 < 256 control +$0E and the draw path. Phase $06 also enters here.
```

### 07:9051

Create the record and choose the starting phase.

```asm
; Source    M   X   Instruction       Interpretation
07:9051   8   8   JSL $00DA22       ; $00:DA22 sets defaults and clears all motion words. The $06:A35D pair for ID $09 supplies animation family 5 and attribute lookup 3.
07:9055   8   8   LDA #$01
07:9057   8   8   STA $28           ; Override the default +$28 value 3 with 1.
07:9059   8   8   LDA $11
07:905B   8   8   AND #$0E
07:905D   8   8   STA $35           ; Preserve the default mask before merging the event byte.
07:905F   8   8   LDA $0B
07:9061   8   8   TSB $11           ; TSB merges the entire parameter including facing bit $40.
07:9063   8   8   LDA #$04
07:9065   8   8   STA $27           ; Four hit points.
07:9067   8   8   LDA #$02
07:9069   8   8   STA $26           ; Two damage on body contact.
07:906B   8   8   LDA #$04
07:906D   8   8   STA $12
07:906F   8   8   LDA #$40
07:9071   8   8   STA $1E           ; Set the low byte of the cleared acceleration word.
07:9073   8   8   STZ $2F
07:9075   8   8   STZ $36
07:9077   8   8   STZ $34           ; Inhibit autonomous facing changes.
07:9079   8   8   STZ $37
07:907B   8   8   LDA #$95
07:907D   8   8   STA $33           ; Arm the first permitted facing change immediately.
07:907F   8   8   STZ $04           ; Reset both fractional coordinates.
07:9081   8   8   STZ $07
07:9083   8   8   REP #$20
07:9085  16   8   LDA #$C16B
07:9088  16   8   STA $20           ; Default collision definition.
07:908A  16   8   LDA $05
07:908C  16   8   STA $38           ; Lock the original integer X for the excursion test.
07:908E  16   8   SEP #$20
07:9090   8   8   LDA #$00
07:9092   8   8   JSL $08C690       ; Select animation zero with $08:C690, preserving status. $08:C673 advances the three-byte cursor and updates +$0F on expiry.
07:9096   8   8   STZ $02
07:9098   8   8   SEP #$30
07:909A   8   8   LDA #$02
07:909C   8   8   STA $01           ; Provisional mode $02, substate zero.
07:909E   8   8   STZ $02
07:90A0   8   8   LDA $0B
07:90A2   8   8   AND #$0F
07:90A4   8   8   BNE $07:90AF      ; A nonzero low nibble runs the proximity test on this very call.
07:90A6   8   8   LDA #$10
07:90A8   8   8   STA $01           ; Otherwise select jump.
07:90AA   8   8   LDA #$04
07:90AC   8   8   STA $02           ; Enter at the sweep step to settle from rest. Motion starts on a later call.
07:90AE   8   8   RTS
```

### 07:90AF

Proximity mode $02.

```asm
; Source    M   X   Instruction       Interpretation
07:90AF   8   8   LDX $02
07:90B1   8   8   JMP ($90B4,X)     ; Two offsets, zero for waiting and two for the transition.
```

### 07:90B8

Substate zero tests the trigger and camera.

```asm
; Source    M   X   Instruction       Interpretation
07:90B8   8   8   REP #$20
07:90BA  16   8   LDA $09DD
07:90BD  16   8   SEC
07:90BE  16   8   SBC $05           ; Absolute wrapped 16-bit player X delta.
07:90C0  16   8   BPL $07:90C6
07:90C2  16   8   EOR #$FFFF
07:90C5  16   8   INC A
07:90C6  16   8   CMP #$0060
07:90C9  16   8   BCS $07:90ED      ; Exclude equality at 96 pixels.
07:90CB  16   8   LDA $09E0
07:90CE  16   8   SEC
07:90CF  16   8   SBC $08           ; Use player Y at $09E0.
07:90D1  16   8   BPL $07:90D7
07:90D3  16   8   EOR #$FFFF
07:90D6  16   8   INC A
07:90D7  16   8   CMP #$0020
07:90DA  16   8   BCS $07:90ED      ; Exclude equality at 32 pixels.
07:90DC  16   8   LDA #$C16B
07:90DF  16   8   STA $20
07:90E1  16   8   SEP #$20
07:90E3   8   8   LDA #$04
07:90E5   8   8   JSL $08C690       ; Start animation four.
07:90E9   8   8   LDA #$02
07:90EB   8   8   STA $02           ; The alternate substate is not dispatched until the next update.
07:90ED   8   8   SEP #$20
07:90EF   8   8   JSL $08C673       ; The wait path always advances the cursor.
07:90F3   8   8   JSL $00D813       ; Even on a trigger, keep only unsigned X-cameraX+64 < 384 and Y-cameraY+64 < 352 using wrapped words.
07:90F7   8   8   BCC $07:90FD
07:90F9   8   8   JSL $00DB4B       ; Release outside the window. The caller sees an empty record.
07:90FD   8   8   RTS               ; Shared RTS. The in-window BCC at $07:90F7 arrives in M8/X8. Release via $00:DB4B returns in M8/X16. RTS uses neither index.
```

### 07:90FE

Proximity transition.

```asm
; Source    M   X   Instruction       Interpretation
07:90FE   8   8   JSL $08C673
07:9102   8   8   LDA $0F
07:9104   8   8   BPL $07:9114      ; Wait until bit seven is set after advancing.
07:9106   8   8   LDA #$10
07:9108   8   8   STA $01           ; Move to the full jump setup.
07:910A   8   8   STZ $02
07:910C   8   8   INC $34           ; Permit facing in the common tail.
07:910E   8   8   LDA #$05
07:9110   8   8   JSL $08C690       ; Select animation five.
07:9114   8   8   RTS
```

### 07:9115

Turn mode $14.

```asm
; Source    M   X   Instruction       Interpretation
07:9115   8   8   LDX $02
07:9117   8   8   JMP ($911A,X)     ; Use substate $00 or $02 directly.
```

### 07:911E

Turn entry and completion.

```asm
; Source    M   X   Instruction       Interpretation
07:911E   8   8   LDA #$02
07:9120   8   8   STA $02           ; Choose step two and animation one.
07:9122   8   8   LDA #$01
07:9124   8   8   JSL $08C690
07:9128   8   8   JSL $08C673       ; Shared continuation advances immediately.
07:912C   8   8   LDA $0F
07:912E   8   8   BPL $07:913E      ; Wait on the end flag.
07:9130   8   8   LDA #$08
07:9132   8   8   STA $01           ; Resume idle with the existing idle counter.
07:9134   8   8   STZ $02
07:9136   8   8   INC $34           ; Enable the next common facing adjustment.
07:9138   8   8   LDA #$00
07:913A   8   8   JSL $08C690
07:913E   8   8   RTS
```

### 07:913F

Airborne $16 integrates and checks the floor.

```asm
; Source    M   X   Instruction       Interpretation
07:913F   8   8   LDA #$FF
07:9141   8   8   STA $2F           ; Mark flight with $FF.
07:9143   8   8   JSL $00D98D       ; Apply acceleration and position change.
07:9147   8   8   JSL $08CD5E       ; Resolve the world sweep before testing contact bits.
07:914B   8   8   REP #$20
07:914D  16   8   LDA #$FA00
07:9150  16   8   CMP $1C
07:9152  16   8   BMI $07:9156      ; BMI uses the sign of the 16-bit comparison result.
07:9154  16   8   STA $1C           ; For normal fall speeds impose a lower bound of -$0600.
07:9156  16   8   SEP #$20
07:9158   8   8   LDA $2B
07:915A   8   8   AND #$04
07:915C   8   8   BEQ $07:9169      ; No floor enters the lateral and camera branch.
07:915E   8   8   LDA #$12
07:9160   8   8   STA $01           ; Floor takes priority over wall contact.
07:9162   8   8   LDA #$06
07:9164   8   8   JSL $08C690       ; Start landing animation six, preserving the clamped vertical speed.
07:9168   8   8   RTS               ; Return without invoking $00:D813 on the landing update.
```

### 07:9169

Airborne $16 with no floor.

```asm
; Source    M   X   Instruction       Interpretation
07:9169   8   8   LDA $2B
07:916B   8   8   AND #$03          ; Test either wall.
07:916D   8   8   BEQ $07:9173
07:916F   8   8   STZ $1A           ; Clear the horizontal speed word on side contact.
07:9171   8   8   STZ $1B
07:9173   8   8   JSL $08C673
07:9177   8   8   JSL $00D813       ; Test the post-motion coordinates against the active window.
07:917B   8   8   BCC $07:9181
07:917D   8   8   JSL $00DB4B       ; Silent release on carry set.
07:9181   8   8   RTS               ; Shared RTS. The in-window BCC at $07:917B arrives in M8/X8. Release via $00:DB4B returns in M8/X16. RTS uses neither index.
```

### 07:9182

Drill recovery $0E.

```asm
; Source    M   X   Instruction       Interpretation
07:9182   8   8   STZ $37           ; Clear the tip marker and motion mode.
07:9184   8   8   STZ $2F
07:9186   8   8   JSL $08C673
07:918A   8   8   LDA $0F
07:918C   8   8   BPL $07:919A      ; Wait for animation four to end.
07:918E   8   8   LDA #$08
07:9190   8   8   STA $01
07:9192   8   8   STA $34           ; Write eight to the gate as well as the mode.
07:9194   8   8   LDA #$00
07:9196   8   8   JSL $08C690       ; Select idle animation.
07:919A   8   8   RTS
```

### 07:919B

Landing $12.

```asm
; Source    M   X   Instruction       Interpretation
07:919B   8   8   STZ $37
07:919D   8   8   STZ $2F           ; Return to ground behavior.
07:919F   8   8   JSL $08C673
07:91A3   8   8   LDA $0F
07:91A5   8   8   BPL $07:91B3      ; Wait for animation six to end.
07:91A7   8   8   LDA #$08
07:91A9   8   8   STA $01
07:91AB   8   8   STA $34           ; Choose idle and open the gate.
07:91AD   8   8   LDA #$00
07:91AF   8   8   JSL $08C690       ; Select animation zero.
07:91B3   8   8   RTS
```

### 07:91B4

Idle $08 gives a scheduled jump priority.

```asm
; Source    M   X   Instruction       Interpretation
07:91B4   8   8   INC $36           ; Count idle updates, including any update that starts the drill.
07:91B6   8   8   LDA $36
07:91B8   8   8   CMP #$1E
07:91BA   8   8   BNE $07:91CA      ; Unless the counter is exactly 30, test the player.
07:91BC   8   8   STZ $36           ; Only the scheduled jump resets the idle count.
07:91BE   8   8   LDA #$05
07:91C0   8   8   JSL $08C690
07:91C4   8   8   LDA #$10
07:91C6   8   8   STA $01
07:91C8   8   8   BRA $07:91F9      ; Skip the probe and advance the newly selected animation.
```

### 07:91CA

Idle $08 attack probe.

```asm
; Source    M   X   Instruction       Interpretation
07:91CA   8   8   REP #$10
07:91CC   8  16   LDX #$09D8
07:91CF   8  16   LDA $0027,X       ; Check player +$27 at $09FF.
07:91D2   8  16   AND #$7F
07:91D4   8  16   BEQ $07:91F0      ; Skip the attack test if no health remains.
07:91D6   8  16   LDX #$C14D
07:91D9   8  16   STX $20           ; Install the larger detection box temporarily.
07:91DB   8  16   LDX #$09D8
07:91DE   8  16   JSL $08D865       ; Carry reports overlap with the player in X.
07:91E2   8  16   BCC $07:91F0      ; No overlap leaves the current mode.
07:91E4   8  16   SEP #$10
07:91E6   8   8   LDA #$02
07:91E8   8   8   JSL $08C690
07:91EC   8   8   LDA #$0A
07:91EE   8   8   STA $01           ; Select windup after starting animation two.
07:91F0   8   8   REP #$10
07:91F2   8  16   LDX #$C16B
07:91F5   8  16   STX $20           ; Restore the ordinary box even when starting a drill.
07:91F7   8  16   SEP #$10
07:91F9   8   8   JSL $08C673       ; Advance the cursor on both idle exits.
07:91FD   8   8   RTS
```

### 07:91FE

Windup $0A and byte-only switch to the extended box.

```asm
; Source    M   X   Instruction       Interpretation
07:91FE   8   8   JSL $08C673
07:9202   8   8   LDA $0F
07:9204   8   8   BPL $07:921A      ; Wait until the cursor flag has bit seven set.
07:9206   8   8   LDA #$0C
07:9208   8   8   STA $01           ; Enter drill.
07:920A   8   8   STZ $34           ; Lock facing.
07:920C   8   8   LDA #$03
07:920E   8   8   JSL $08C690       ; Set animation three. Its PHP/PLP preserves X8.
07:9212   8   8   REP #$20          ; REP #$20 widens A alone.
07:9214  16   8   LDX #$57
07:9216  16   8   STX $20           ; STX writes only $57. The retained $C1 at +$21 makes $C157 on the idle path.
07:9218  16   8   SEP #$20
07:921A   8   8   RTS
```

### 07:921B

Drill $0C samples the tip and tests whether to continue.

```asm
; Source    M   X   Instruction       Interpretation
07:921B   8   8   REP #$10
07:921D   8  16   STZ $37           ; Clear the tip result before each sample.
07:921F   8  16   LDX #$C161
07:9222   8  16   STX $20           ; Install the narrow tip box.
07:9224   8  16   LDX #$09D8
07:9227   8  16   LDA $0027,X
07:922A   8  16   AND #$7F
07:922C   8  16   BEQ $07:9249      ; Zero player HP skips both probes and the $C16B restore, retaining $C161.
07:922E   8  16   JSL $08D865       ; Sample tip while the player has HP.
07:9232   8  16   BCC $07:9236
07:9234   8  16   INC $37           ; Record a tip overlap.
07:9236   8  16   LDX #$C14D
07:9239   8  16   STX $20           ; Install the broader detection box independently.
07:923B   8  16   LDX #$09D8
07:923E   8  16   JSL $08D865
07:9242   8  16   BCS $07:9257      ; Sustained detection keeps drilling regardless of the tip.
07:9244   8  16   LDX #$C16B
07:9247   8  16   STX $20           ; A live target outside the detector restores the body box.
07:9249   8  16   SEP #$10
07:924B   8   8   LDA #$04
07:924D   8   8   JSL $08C690       ; Start recovery animation.
07:9251   8   8   LDA #$0E
07:9253   8   8   STA $01           ; Enter $0E.
07:9255   8   8   BRA $07:9260      ; Rejoin the cursor advance.
```

### 07:9257

Drill continuation.

```asm
; Source    M   X   Instruction       Interpretation
07:9257   8   8   REP #$10
07:9259   8  16   LDX #$C157
07:925C   8  16   STX $20           ; Select the extended body definition.
07:925E   8  16   SEP #$10
07:9260   8   8   JSL $08C673       ; Both drill outcomes advance the current animation.
07:9264   8   8   RTS
```

### 07:9265

Jump $10.

```asm
; Source    M   X   Instruction       Interpretation
07:9265   8   8   LDX $02
07:9267   8   8   JMP ($926A,X)     ; Three direct offsets, setup, marker wait and motion.
```

### 07:9270

Jump step zero checks the home range and heading.

```asm
; Source    M   X   Instruction       Interpretation
07:9270   8   8   REP #$20
07:9272  16   8   LDA $05
07:9274  16   8   SEC
07:9275  16   8   SBC $38           ; Form integer X minus home X with 16-bit wrap.
07:9277  16   8   BPL $07:927D
07:9279  16   8   EOR #$FFFF        ; Take the magnitude for the range test.
07:927C  16   8   INC A
07:927D  16   8   CLC
07:927E  16   8   ADC #$0040        ; Add 64 before comparing with 192.
07:9281  16   8   CMP #$00C0
07:9284  16   8   BMI $07:92A2      ; Test the sign of the subtraction, ordinarily bypassing turn below 128 pixels.
07:9286  16   8   LDA $05
07:9288  16   8   SEC
07:9289  16   8   SBC $38
07:928B  16   8   BPL $07:9293      ; Test the original signed displacement again.
07:928D  16   8   BIT $10           ; Word BIT on +$10 puts bit six of +$11 into V.
07:928F  16   8   BVS $07:92A2      ; On the left side, right-facing means inward.
07:9291  16   8   BRA $07:9297      ; Left-facing here requests a turn instead of a jump.
```

### 07:9293

Right side of home and turn request.

```asm
; Source    M   X   Instruction       Interpretation
07:9293  16   8   BIT $10
07:9295  16   8   BVC $07:92A2      ; Left-facing here goes directly to launch preparation.
07:9297  16   8   SEP #$20
07:9299   8   8   LDA #$14
07:929B   8   8   STA $01           ; Enter turn $14 with substate zero.
07:929D   8   8   STZ $02
07:929F   8   8   INC $34           ; Allow the common facing logic to run.
07:92A1   8   8   RTS
```

### 07:92A2

Set the launch velocity before waiting for the marker.

```asm
; Source    M   X   Instruction       Interpretation
07:92A2  16   8   SEP #$20
07:92A4   8   8   LDA #$01
07:92A6   8   8   STA $2F           ; Set the nonzero motion flag.
07:92A8   8   8   STZ $34           ; Inhibit common facing changes.
07:92AA   8   8   LDA $11
07:92AC   8   8   ASL A
07:92AD   8   8   ASL A             ; Shift orientation bit six into carry.
07:92AE   8   8   REP #$20
07:92B0  16   8   LDA #$0180
07:92B3  16   8   BCS $07:92B8
07:92B5  16   8   LDA #$FE80
07:92B8  16   8   STA $1A           ; Store signed horizontal 8.8 velocity, plus or minus 1.5 pixels per update.
07:92BA  16   8   LDA #$0500
07:92BD  16   8   STA $1C           ; Set upward speed to five pixels per update.
07:92BF  16   8   SEP #$20
07:92C1   8   8   LDA #$40
07:92C3   8   8   STA $1E           ; Subtract $40 from vertical speed during each sweep.
07:92C5   8   8   LDA #$02
07:92C7   8   8   STA $02           ; Fall through into substate two immediately.
```

### 07:92C9

Jump step two waits for the launch marker.

```asm
; Source    M   X   Instruction       Interpretation
07:92C9   8   8   LDA $0F
07:92CB   8   8   ADC $0F           ; Doubling the flag byte sets V exactly when bits seven and six differ, for either incoming carry.
07:92CD   8   8   BVC $07:92F0      ; Otherwise just advance the cursor.
07:92CF   8   8   LDA $11
07:92D1   8   8   ASL A
07:92D2   8   8   ASL A
07:92D3   8   8   REP #$20
07:92D5  16   8   LDA #$000A
07:92D8  16   8   BCS $07:92DD      ; Carry chooses an offset of +10 or -10.
07:92DA  16   8   LDA #$FFF6
07:92DD  16   8   CLC
07:92DE  16   8   ADC $05
07:92E0  16   8   STA $05           ; Apply integer X adjustment.
07:92E2  16   8   LDA $08
07:92E4  16   8   SEC
07:92E5  16   8   SBC #$0006
07:92E8  16   8   STA $08           ; Move up six pixels.
07:92EA  16   8   SEP #$20
07:92EC   8   8   LDA #$04
07:92EE   8   8   STA $02           ; Step four sweeps on the following update.
07:92F0   8   8   JSL $08C673       ; Advance on both outcomes.
07:92F4   8   8   RTS
```

### 07:92F5

Jump step four advances and resolves terrain.

```asm
; Source    M   X   Instruction       Interpretation
07:92F5   8   8   JSL $00D98D       ; Integrate the signed velocities and acceleration.
07:92F9   8   8   JSL $08CD5E       ; Refresh contact flags.
07:92FD   8   8   LDA $2B
07:92FF   8   8   AND #$08
07:9301   8   8   BNE $07:930B      ; Ceiling contact bypasses the side check.
07:9303   8   8   REP #$20
07:9305  16   8   LDA $1C
07:9307  16   8   SEP #$20
07:9309   8   8   BPL $07:9317      ; Only a nonnegative Y velocity without ceiling contact reaches the side branch.
07:930B   8   8   STZ $1C           ; Clear vertical speed on transition.
07:930D   8   8   STZ $1D
07:930F   8   8   LDA #$16
07:9311   8   8   STA $01           ; Request airborne $16 without a camera test here.
07:9313   8   8   STZ $02
07:9315   8   8   BRA $07:9323      ; Rejoin animation advance.
```

### 07:9317

Jump step four lateral check.

```asm
; Source    M   X   Instruction       Interpretation
07:9317   8   8   LDA $2B
07:9319   8   8   AND #$03
07:931B   8   8   BEQ $07:9323      ; Neither side set keeps jump mode.
07:931D   8   8   STZ $1A           ; Clear the X velocity word only on this branch.
07:931F   8   8   STZ $1B
07:9321   8   8   BRA $07:930B      ; Also clear vertical velocity and request airborne.
```

### 07:9323

Jump motion tail.

```asm
; Source    M   X   Instruction       Interpretation
07:9323   8   8   JSL $08C673       ; Advance the cursor before returning to common logic.
07:9327   8   8   RTS
```

### 07:9328

Shared return for lifecycle $04 and $06.

```asm
; Source    M   X   Instruction       Interpretation
07:9328   8   8   RTS               ; The caller distinguishes destruction from visibility-only processing.
```

### 01:B12B

Scriver death calls this allocator with Y=8, 9 or 10.

```asm
; Source    M   X   Instruction       Interpretation
01:B12B   8   8   PHP
01:B12C   8   8   SEP #$30
01:B12E   8   8   JSL $00DA97       ; Type 1 pool, 40 records from $1818 to $1D17. A successful scan leaves X16 at the free record and Z set.
```

### 01:B132

Handle the type 1 allocation result in M8/X16 until PLP restores the incoming widths.

```asm
; Source    M   X   Instruction       Interpretation
01:B132   8  16   BNE $01:B156      ; Allocation failure skips this fragment only.
01:B134   8  16   INC $0000,X
01:B137   8  16   LDA #$2B
01:B139   8  16   STA $000A,X       ; Set the small actor ID to $2B.
01:B13C   8  16   LDA $11
01:B13E   8  16   STA $0011,X       ; Copy orientation and attributes.
01:B141   8  16   TYA
01:B142   8  16   ORA #$80
01:B144   8  16   STA $000B,X       ; Subtype is Y OR $80, so the actual bytes are $88, $89 or $8A.
01:B147   8  16   REP #$20
01:B149  16  16   STZ $000C,X       ; Clear the link word instead of retaining a parent pointer.
01:B14C  16  16   LDA $05
01:B14E  16  16   STA $0005,X       ; Copy integer X and Y, leaving fractions in the destination.
01:B151  16  16   LDA $08
01:B153  16  16   STA $0008,X
01:B156  16  16   PLP               ; Shared PLP. Failure branches here in M8/X16. Successful word copies fall through in M16/X16. Restore the caller's M8/X8.
```

### 01:B157

Return from fragment allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:B157   8   8   RTL               ; The next attempt reloads Y.
```

### 08:DFF5

Class-four selection after death.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A             ; Form base offset 8*4 minus one.
08:DFF9   8   8   TAX
08:DFFA   8   8   JSL $08CB42       ; Draw one random byte.
08:DFFE   8   8   INX
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; Subtract bin sizes at $06:B0B6. For class four they are 128, 88 and 40.
08:E003   8   8   BCS $08:DFFE      ; Move to the next bin if subtraction did not borrow.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Get the bin index within this class.
08:E008   8   8   ASL A
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Dispatch on the doubled bin index. These three bins exhaust the byte range.
```

### 08:D8FF

Horizontal detector equality in $08:D865.

```asm
; Source    M   X   Instruction       Interpretation
08:D8FF  16  16   LDA $00           ; Sum of both horizontal half-extents from $08:D8A5..AC, zero extended.
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Subtract absolute horizontal center separation from that sum.
08:D904  16  16   INC A             ; Increment the penetration value without affecting carry.
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Only a borrow rejects the horizontal axis, so exact equality survives.
```

### 08:D946

Vertical detector equality and carry return.

```asm
; Source    M   X   Instruction       Interpretation
08:D946  16  16   LDA $02           ; Vertical half-extent sum from $08:D8B0..B9.
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Absolute vertical separation equal to the sum leaves carry set.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; The horizontal rejection joins here with carry clear.
08:D95A   8  16   PLD
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL               ; Return M8/X16 with the comparison carry intact.
```

### 00:DA70

Event allocator dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; The doubled type selects $00:DA7B for type 3. Its handler scans the same fifteen actor records.
```

### 00:DD72

Activation after successful allocation, DB=$29.

```asm
; Source    M   X   Instruction       Interpretation
00:DD72   8  16   LDA ($18),Y       ; After allocation, $00:DD60 marks the event busy in bank $7E and $00:DD69..6F copies integer Y. Y now indexes event byte three in bank $29.
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Event byte three supplies the ID.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Byte four is copied without masking into the parameter.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Only the low five bits of the high X byte are position.
00:DD88   8  16   STA $0006,X
00:DD8B   8  16   INC $0000,X       ; Activate the allocated record.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Save the event status link from the scanner.
```

## Sources

- `docs/scriver-port.md`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/Enemies/Scriver.cs`
- `XSharp.Enemies.X2/Enemies/ScriverControl.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/09.xlevel`
- `XSharp.Enemies.X2/Factories.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/X2ActorMotion.cs`
- `XSharp.Enemies.X2/X2ActorCulling.cs`
- `XSharp.Tests/ScriverControlTests.cs`

## Open questions

- Scriver.OnThink returns for FrameCounter == 0 and Reset only selects animation zero. For the four stage $03 placements $07:90A4 immediately executes the proximity test, animation advance and camera check. ScriverControlTests.AlternateSubtypeUsesOriginalProximityBoundaries calls Step after Reset. Verify the first admitted update separately in the hosted scanner.
- ScriverControl.ChecksCameraBounds is sampled before movement for every airborne entry, and Scriver.OnThink tests it after motion. Native floor contact returns at $07:9168 before the $9177 test. An outside-window landing can therefore retire early in the host. The description in docs/scriver-port.md lines 24-31 omits this landing exception.
- Jump step four prioritizes ceiling or negative Y velocity over side tests. ScriverControl.CompleteMotion also zeros X on a simultaneous side bit. Check combined flags with a nonzero incoming X velocity before inferring a visible trajectory change.
- Scriver.TouchesPlayer uses strict less-than on both axes. $08:D902 and $08:D949 preserve carry at exact equality of separation and combined half-extents. Test equality with matched centers and player definitions. Also check a drill while player HP becomes zero. Native $07:922C skips the $C16B restore and leaves $C161 in recovery. ScriverControl.Step restores $C16B for either exit.
- The host retains the class-four bin in OriginalDropKind. Native bins one and two try allocating actual pickups. The sources of $1F72 and +$31, external requests for phases $04/$06, allocation history and live reachability of these differences remain unresolved. This is static review only. I inspected the existing test source without running it.
