# X2 — Hanged Reploid surviving-head projectile, hostile ID $03

USA X2. ID $03 in the $FA37 hostile-shot pool has no direct stage family. The identified source is the surviving head of type 3 ID $11, Hanged Reploid. Its 15 extracted parent placements are all subtype zero in stage 01. Body damage after earlier region misses selects parent action 8. The head updates its facing while watching, arms at horizontal distance below 48 and requests a shot for firing flags with bit 6 set and bit 7 clear. The normal shot pass precedes the actor pass, so a new shot cannot run in that earlier pass. Initialization offsets the copied position by (+/-5,-5), then flight moves (+/-1,+2) pixels per unblocked motion call. Terrain impact replaces the descriptor and sequence without a flight step. The new impact sequence ticks on that same visit. Subsequent impact contact needs a positive flag byte. A negative flag or failure of the wide camera check selects primary 4, with slot release on a later dispatch. Bank $80 is the program mirror of $00 here. Descriptor tables use the normal DBR $06.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile D | +$00 | 1 | Positive status 1 from the observed constructor, eligible for logic on ordinary passes. | `01:C207`, `80:D162`, `80:D188`, `00:DB69` |
| Projectile D | +$01 | 1 | Primary offset 0 initializes, 2 processes, 4 clears on the following eligible dispatch. | `02:D74F`, `02:D7B8`, `02:D7D2`, `02:D814` |
| Projectile D | +$02 | 1 | Active secondary word-table offset, zero flight or two impact. | `02:D7BA`, `02:D7BD`, `02:D802` |
| Projectile D | +$05 | 2 | Integer X. The inherited coordinate receives a signed five-pixel launch offset. | `01:C21B`, `02:D77B`, `02:D792` |
| Projectile D | +$08 | 2 | Integer Y. Subtract five on launch, then add two for each unblocked step. | `01:C216`, `02:D79A` |
| Projectile D | +$0A | 1 | Local ID 3, doubled for the $FA37 directory. | `01:C20C`, `80:D1BA`, `80:D1BD` |
| Projectile D | +$0E | 1 | Admission byte. An ordinary in-bounds $81 becomes 1 at the next dispatch. Player contact checks this previous marker before new visibility is computed. | `80:D18F`, `80:D1B8`, `08:D758`, `00:D87B`, `00:D882` |
| Projectile D | +$0F | 1 | Current script flags, tested before the common tick. Bit 7 ends impact, a positive nonzero byte allows contact. | `02:D805`, `02:D807`, `02:D809` |
| Projectile D | +$11 | 1 | Copied attributes. Bit 6 is cleared or set according to direction. | `01:C22B`, `02:D768`, `02:D783` |
| Projectile D | +$1A | 2 | Signed horizontal speed in units of 1/256 pixel, -$100 or +$100. | `02:D773`, `02:D78A` |
| Projectile D | +$1C | 2 | Signed upward speed -$200. Subtracting it increases screen Y. | `02:D79F`, `02:D7E7` |
| Projectile D | +$1F | 1 | Direction, zero for left and nonzero for right. The constructor uses the emitting slot's bit 6. | `01:C20F`, `01:C226`, `02:D76A` |
| Projectile D | +$20 | 2 | Descriptor offset, $DE0A in flight and $DE14 at impact. | `02:D7A4`, `02:D7EE`, `02:D7F2` |
| Projectile D | +$26 | 1 | Contact value 2. | `02:D75C` |
| Projectile D | +$27 | 1 | Raw HP or control byte $FF on setup. | `02:D760` |
| Projectile D | +$28 | 1 | Receiver row 3 on setup. | `02:D764` |
| Projectile D | +$2B | 1 | Terrain result. Any of its low three bits redirects flight to impact before movement. | `02:D7DD`, `02:D7DF`, `08:CD73` |
| Low WRAM | $1F26 | 1 | Select ordinary or restricted shot traversal. Rechecked between slots. | `80:D169`, `80:D197` |
| Type 3 actor D | +$01 | 1 | Parent primary state 2 runs the active action dispatch. | `01:BDE2`, `01:C1EC` |
| Type 3 actor D | +$02 | 1 | Hanging actor action 8 after a body-region hit. This is separate from the projectile substate. | `01:BE28`, `01:BF37` |
| Type 3 actor D | +$03 | 1 | Surviving-head step, 6 face and watch, 8 wait for the firing bit. | `01:BF39`, `01:C0EE`, `01:C1D3`, `01:C23F` |
| Type 3 actor D | +$0F | 1 | Sequence flag byte. Bit 7 ends firing. Otherwise bit 6 allows a spawn attempt on that visit. | `01:C1F1`, `01:C1F3`, `01:C1F5` |
| Type 3 actor D | +$11 | 1 | Horizontal flip bit 6, set if player X is greater. Sampled by the shot constructor. | `01:C1A5`, `01:C1B4`, `01:C220`, `01:C229` |
| Projectile D | +$18 | 1 | Inherited resource byte copied along with attributes at construction. | `01:C22E`, `01:C230` |
| Projectile D | +$22 | 4 | Previous integer position words X then Y on the ordinary path. A negative restricted slot bypasses these writes. | `80:D1AE`, `80:D1B2` |
| Low WRAM | $09DD | 2 | Player X used for facing and the strict horizontal range check. | `01:C1AB`, `01:C1BB` |
| Data bank $06 | $DE0A | 10 | Flight descriptor. Contact center (0,0) and half extents (5,4). The second record gives terrain center (0,-2) and half extents (2,2). | `02:D7A1`, `02:D7A4`, `08:CD62`, `08:D89E` |
| Data bank $06 | $DE14 | 10 | Impact descriptor built from separate low and high byte stores. Contact center (0,-4) and half extents (5,4). | `02:D7EE`, `02:D7F2`, `08:D89E` |
| Low WRAM | $1E5D | 2 | Camera X for both the lifetime and visibility comparisons. | `00:D818`, `00:D85E` |
| Low WRAM | $1E60 | 2 | Camera Y for both comparisons. | `00:D827`, `00:D86D` |
| Low WRAM | $1F1D | 1 | A nonzero value suppresses the shared player-contact check. | `08:D75C`, `08:D75F` |
| Projectile D | +$12 | 1 | Queue selector 4 on launch. | `02:D7AA` |
| Projectile D | +$16 | 1 | Sheet $0D for both flight and impact selectors. | `02:D7AE`, `02:D7B2`, `02:D7F6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Ordinary path via the position snapshot. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Restricted path after the snapshot. |
| `80:FA3D` | `A7 FA` | `80` | `80:FAA7` | `80:D1BE` | Projectile ID 3, bank-local word at $FA37 plus six. |
| `80:FAA8` | `4F D7 02` | encoded | `02:D74F` | `80:FAA7` | Full long entry for hostile shot ID 3. |
| `02:D754` | `5A D7` | `02` | `02:D75A` | `02:D751` | $00 Launch. |
| `02:D756` | `BD D7` | `02` | `02:D7BD` | `02:D751` | $02 Process. |
| `02:D758` | `17 D8` | `02` | `02:D817` | `02:D751` | $04 Release. |
| `02:D7D5` | `D9 D7` | `02` | `02:D7D9` | `02:D7BF` | $00 Flight. |
| `02:D7D7` | `05 D8` | `02` | `02:D805` | `02:D7BF` | $02 Impact. |
| `02:D7B3` | `90 C6 08` | encoded | `08:C690` | `02:D7B2` | Start flight sequence. |
| `02:D7C3` | `73 C6 08` | encoded | `08:C673` | `02:D7C2` | Advance the selected sequence. |
| `02:D7C7` | `13 D8 00` | encoded | `00:D813` | `02:D7C6` | Wide range check returning carry. |
| `02:D7CD` | `59 D8 00` | encoded | `00:D859` | `02:D7CC` | Narrow visibility check. |
| `02:D7DA` | `5E CD 08` | encoded | `08:CD5E` | `02:D7D9` | Terrain query. |
| `02:D7E4` | `52 D7 08` | encoded | `08:D752` | `02:D7E3` | Flight contact. |
| `02:D7E8` | `AF D9 00` | encoded | `00:D9AF` | `02:D7E7` | Integrate both speed words. |
| `02:D7F7` | `90 C6 08` | encoded | `08:C690` | `02:D7F6` | Begin impact. |
| `02:D80E` | `52 D7 08` | encoded | `08:D752` | `02:D80D` | Impact contact. |
| `02:D818` | `67 DB 00` | encoded | `00:DB67` | `02:D817` | Free the projectile. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Restricted projectile scan. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Ordinary projectile scan. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Later ordinary actor scan. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Actor dispatcher. |
| `80:FBB0` | `B3 FC` | `80` | `80:FCB3` | `80:D225` | Parent type 3 ID $11, $FB8E + $22. |
| `80:FCB4` | `E2 BD 01` | encoded | `01:BDE2` | `80:FCB3` | Hanged Reploid actor. |
| `01:BDE9` | `21 BE` | `01` | `01:BE21` | `01:BDE4` | Parent primary phase 2. |
| `01:BE47` | `9A BE` | `01` | `01:BE9A` | `01:BE2A` | Parent action 2, hanging tests. |
| `01:BE4D` | `EE C0` | `01` | `01:C0EE` | `01:BE2A` | Parent action 8, surviving head. |
| `01:C134` | `86 C1` | `01` | `01:C186` | `01:C0F0` | Step 6, face and watch. |
| `01:C136` | `D6 C1` | `01` | `01:C1D6` | `01:C0F0` | Step 8, fire or leave. |
| `06:C2D8` | `E0 C2` | `06` | `06:C2E0` | `01:C29E` | First parent region, support. |
| `06:C2DA` | `EA C2` | `06` | `06:C2EA` | `01:C29E` | Second parent region, head. |
| `06:C2DC` | `F4 C2` | `06` | `06:C2F4` | `01:C29E` | Third parent region, body. |
| `01:C1FD` | `1C DB 00` | encoded | `00:DB1C` | `01:C1FC` | Dynamic allocation in the projectile pool. |
| `01:C2A6` | `9A D7 08` | encoded | `08:D79A` | `01:C2A5` | Parent weapon-contact test. |
| `02:D7A2` | `0A DE` | `06` | `06:DE0A` | `02:D7A1` | Flight descriptor immediate placed in +$20. The receiver uses DBR $06. |
| `08:CD76` | `4C CE` | `08` | `08:CE4C` | `08:CD75` | First terrain resolver. |
| `08:CD79` | `8D CD` | `08` | `08:CD8D` | `08:CD78` | Second terrain resolver. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Compare descriptors against the player. |
| `01:C12E` | `3C C1` | `01` | `01:C13C` | `01:C0F0` | Step 0, establish surviving-head state. |
| `01:C130` | `64 C1` | `01` | `01:C164` | `01:C0F0` | Step 2, request fragments and sequence 7. |
| `01:C132` | `76 C1` | `01` | `01:C176` | `01:C0F0` | Step 4, wait for bit 7 before watching. |
| `01:C138` | `42 C2` | `01` | `01:C242` | `01:C0F0` | Step $0A, falling head. |
| `01:C13A` | `5F C2` | `01` | `01:C25F` | `01:C0F0` | Step $0C, direct defeat. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CECA

Choose the projectile pass before visiting type 0 slots and actors.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; Zero uses the ordinary pass.
80:CECF   8   8   JSR $D17C         ; Nonzero starts with restricted dispatch.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Ordinary projectile pass and type 0 choice.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; This pass finishes before the type 3 parent can publish a new projectile.
80:CED7   8   8   LDX $1F28
80:CEDA   8   8   BEQ $80:CEE1      ; Continue to either type 0 loop.
80:CEDC   8   8   JSR $CFC3
80:CEDF   8   8   BRA $80:CEE4
```

### 80:CEE1

Check the actor-pass mode after type 0.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE      ; Zero allows ordinary actor logic.
80:CEE9   8   8   JSR $D1E3
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Ordinary type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; The emitting actor is visited in this later pool.
```

### 80:D1C1

Begin the ordinary actor scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD               ; D starts at $0D18.
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; Save actor coordinates before dispatch.
```

### 80:D211

Use the parent table separately from the child table.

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
80:D221   8   8   LDA $0A           ; Type 3 ID $11 belongs to the emitter.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Its local word is $80:FBB0.
```

### 80:FCB3

Type 3 ID $11 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCB3   8   8   JSL $01BDE2       ; Enter the Hanged Reploid actor in bank $01.
80:FCB7   8   8   RTS
```

### 01:BDE2

Parent primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:BDE2   8   8   LDX $01
01:BDE4   8   8   JMP ($BDE7,X)     ; Offset 2 selects the active parent.
```

### 01:BE21

Parent action order.

```asm
; Source    M   X   Instruction       Interpretation
01:BE21   8   8   LDA $34
01:BE23   8   8   TSB $11
01:BE25   8   8   JSR $C2F6
01:BE28   8   8   LDX $02           ; Read the parent's even action offset.
01:BE2A   8   8   JSR ($BE45,X)     ; Entry $08 is the surviving head.
01:BE2D   8   8   JSL $08C673       ; Tick the parent sequence after the action, so the emitter tests the previous flags.
01:BE31   8   8   JSL $00D813
01:BE35   8   8   BCS $01:BE3B
01:BE37   8   8   JML $00D859
```

### 01:BEE4

Begin the hanging actor's ordered region tests.

```asm
; Source    M   X   Instruction       Interpretation
01:BEE4   8  16   LDA #$01
01:BEE6   8  16   STA $27           ; Set HP to 1 before the receiver passes.
01:BEE8   8  16   LDA #$00
01:BEEA   8  16   JSR $C298         ; First test the support. Entry has X16 and this helper returns X8.
```

### 01:BEED

Select the surviving head only after earlier regions miss.

```asm
; Source    M   X   Instruction       Interpretation
01:BEED   8   8   BNE $01:BF1F      ; A support result diverts to the intact response.
01:BEEF   8   8   LDA #$02
01:BEF1   8   8   JSR $C298
01:BEF4   8   8   BNE $01:BF2E      ; A head result selects the torso response.
01:BEF6   8   8   LDA #$04
01:BEF8   8   8   JSR $C298
01:BEFB   8   8   BNE $01:BF35      ; A body result selects the surviving head.
```

### 01:BF35

Set the parent action.

```asm
; Source    M   X   Instruction       Interpretation
01:BF35   8   8   LDA #$08
01:BF37   8   8   STA $02           ; Write action 8 and reset the nested step.
01:BF39   8   8   STZ $03
01:BF3B   8   8   RTS
```

### 01:C0EE

Dispatch surviving-head steps.

```asm
; Source    M   X   Instruction       Interpretation
01:C0EE   8   8   LDX $03
01:C0F0   8   8   JSR ($C12E,X)     ; The seven local word entries include step 6 for facing and step 8 for firing.
```

### 01:C186

Check the surviving head before choosing a direction.

```asm
; Source    M   X   Instruction       Interpretation
01:C186   8   8   SEP #$20
01:C188   8   8   LDA #$02
01:C18A   8   8   JSR $C298         ; Poll descriptor index 2.
01:C18D   8   8   BEQ $01:C1A3      ; Only a zero result proceeds to facing. A hit enters the defeat path.
```

### 01:C1A3

Face the player and arm sequence 8 inside the horizontal threshold.

```asm
; Source    M   X   Instruction       Interpretation
01:C1A3   8   8   LDA #$40
01:C1A5   8   8   TRB $11           ; Default to left.
01:C1A7   8   8   REP #$20
01:C1A9  16   8   LDA $05
01:C1AB  16   8   CMP $09DD
01:C1AE  16   8   SEP #$20
01:C1B0   8   8   BCS $01:C1B6      ; If the parent is at or right of player X, keep bit 6 clear. Equality faces left.
01:C1B2   8   8   LDA #$40
01:C1B4   8   8   TSB $11           ; Set bit 6 for a parent left of the player.
01:C1B6   8   8   REP #$20
01:C1B8  16   8   LDA $05
01:C1BA  16   8   SEC
01:C1BB  16   8   SBC $09DD
01:C1BE  16   8   BPL $01:C1C4
01:C1C0  16   8   EOR #$FFFF
01:C1C3  16   8   INC A
01:C1C4  16   8   CMP #$0030        ; Compare the magnitude of the signed X difference to 48 pixels.
01:C1C7  16   8   SEP #$20
01:C1C9   8   8   BCS $01:C1D5      ; Distance 48 is already outside.
01:C1CB   8   8   LDA #$08
01:C1CD   8   8   JSL $08C690
01:C1D1   8   8   LDA #$08
01:C1D3   8   8   STA $03           ; Set step 8. The firing path reuses this facing.
01:C1D5   8   8   RTS
```

### 01:C1D6

Check for a head hit before reading the firing flags.

```asm
; Source    M   X   Instruction       Interpretation
01:C1D6   8   8   LDA #$02
01:C1D8   8   8   JSR $C298
01:C1DB   8   8   BEQ $01:C1F1      ; A zero result reaches the flag test.
01:C1DD   8   8   JSR $C2AC         ; Otherwise release the support and start the defeat response.
01:C1E0   8   8   JSL $08E0F0
01:C1E4   8   8   LDA #$00
01:C1E6   8   8   JSL $08DFF5
01:C1EA   8   8   LDA #$04
01:C1EC   8   8   STA $01
01:C1EE   8   8   STA $02
01:C1F0   8   8   RTS
```

### 01:C1F1

Use the pre-tick sequence flags to request a shot.

```asm
; Source    M   X   Instruction       Interpretation
01:C1F1   8   8   LDA $0F
01:C1F3   8   8   BMI $01:C237      ; Bit 7 has priority and restores the facing step.
01:C1F5   8   8   BIT #$40
01:C1F7   8   8   BNE $01:C1FA      ; With bit 7 clear, bit 6 requests one allocation. No local edge latch is tested.
01:C1F9   8   8   RTS
```

### 01:C1FA

Allocate one shot and handle exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
01:C1FA   8   8   REP #$10
01:C1FC   8  16   JSL $00DB1C       ; The eight-slot search returns Z set on success.
01:C200   8  16   BEQ $01:C205
01:C202   8  16   SEP #$10          ; Failure restores X8 and returns before any shot writes. This path queues no retry.
01:C204   8   8   RTS
```

### 01:C205

Publish the independent shot.

```asm
; Source    M   X   Instruction       Interpretation
01:C205   8  16   LDA #$01
01:C207   8  16   STA $0000,X       ; Positive active byte.
01:C20A   8  16   LDA #$03
01:C20C   8  16   STA $000A,X       ; Shot ID $03.
01:C20F   8  16   STZ $001F,X
01:C212   8  16   REP #$20
01:C214  16  16   LDA $08
01:C216  16  16   STA $0008,X       ; Copy only the integer Y and X words. Fraction bytes +$07 and +$04 are not written.
01:C219  16  16   LDA $05
01:C21B  16  16   STA $0005,X
01:C21E  16  16   SEP #$20
01:C220   8  16   BIT $11           ; Memory BIT moves parent attribute bit 6 to V.
01:C222   8  16   BVC $01:C229
01:C224   8  16   LDA #$01
01:C226   8  16   STA $001F,X       ; Store a one-byte direction of 1 only if bit 6 was set.
01:C229   8  16   LDA $11
01:C22B   8  16   STA $0011,X
01:C22E   8  16   LDA $18
01:C230   8  16   STA $0018,X       ; Copy the resource byte and explicitly zero the primary state.
01:C233   8  16   STZ $0001,X
01:C236   8  16   RTS               ; Successful publication leaves X16. The following parent tests normalize index width.
```

### 01:C237

Return to watching when the current script ends.

```asm
; Source    M   X   Instruction       Interpretation
01:C237   8   8   LDA #$06
01:C239   8   8   JSL $08C690       ; Select sequence 6.
01:C23D   8   8   LDA #$06
01:C23F   8   8   STA $03           ; Set step 6 before the parent common tail.
01:C241   8   8   RTS
```

### 01:C298

Resolve a parent receiver and call the weapon test.

```asm
; Source    M   X   Instruction       Interpretation
01:C298   8   8   REP #$30
01:C29A  16  16   AND #$00FF
01:C29D  16  16   TAX
01:C29E  16  16   LDA $C2D8,X       ; DBR $06. A is a byte displacement into the four-word descriptor list.
01:C2A1  16  16   STA $20
01:C2A3  16  16   SEP #$20
01:C2A5   8  16   JSL $08D79A       ; The parent branches on the resulting zero flag.
01:C2A9   8  16   SEP #$30          ; Narrow both register widths without changing Z.
01:C2AB   8   8   RTS
```

### 01:C0F3

Resume the firing step with the parent slot selected.

```asm
; Source    M   X   Instruction       Interpretation
01:C0F3   8  16   LDA $03           ; Shown after a successful shot, with X16. Other steps can return X8. The following instructions are independent of index width.
01:C0F5   8  16   CMP #$0A
01:C0F7   8  16   BCS $01:C100      ; Firing leaves step 8, below the threshold.
01:C0F9   8  16   LDA #$00
01:C0FB   8  16   JSR $C298         ; The support test normalizes both widths to bytes. Parent receiver work can still change the next step.
```

### 01:C0FE

Complete the parent receiver tests after a child request.

```asm
; Source    M   X   Instruction       Interpretation
01:C0FE   8   8   BNE $01:C114      ; A post-step support hit branches to $C114.
01:C100   8   8   LDA #$02
01:C102   8   8   JSR $C298
01:C105   8   8   BNE $01:C126      ; A head hit takes the alternate path at $C126.
01:C107   8   8   LDA #$EA
01:C109   8   8   STA $20
01:C10B   8   8   LDA #$C2
01:C10D   8   8   STA $21
01:C10F   8   8   JSL $08D752       ; The parent's player-contact pass is separate from that of its shot.
01:C113   8   8   RTS
```

### 00:DB1C

Search the projectile array in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Read a word. Both +$00 and +$01 must be zero.
00:DB24  16  16   BEQ $00:DAFF      ; A free header branches to the common success return.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Eight attempts with a stride of $40.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return 1 with Z clear on exhaustion.
00:DB35   8  16   RTL
```

### 00:DAFF

Successful slot search.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z while narrowing A. Keep X16 as the slot address.
00:DB01   8  16   RTL
```

### 80:D15A

Ordinary hostile projectile traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Start D at the first of eight $40-byte records.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Any occupied record enters the dispatcher on this path.
80:D166   8   8   JSR $D1AA
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A change to $1F26 can switch traversal within the pass.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040
80:D174  16   8   CMP #$1518        ; Stop before $1518.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197
80:D188   8   8   BPL $80:D18F      ; The observed positive status skips shot logic here.
80:D18A   8   8   JSR $D1B4         ; Negative entries bypass the snapshot stores and join the common dispatch tail.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Restricted positive slots and loop tail.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; With bit 7 clear there is no presentation attempt.
80:D193   8   8   JSL $00D859       ; Previously marked slots can still get a presentation attempt.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Return to ordinary traversal if $1F26 clears.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Snapshot the ordinary shot position.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Preserve integer X and Y before dispatch.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
```

### 80:D1B4

Index the hostile shot directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D1B4  16   8   SEP #$20          ; Normalize A. Restricted dispatch can arrive with byte A.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear +$0E bit 7.
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX               ; Shot ID $03 doubles to offset six.
80:D1BE   8   8   JMP ($FA37,X)     ; Word at $FA3D in the program bank, using the $80 mirror.
```

### 80:FAA7

Bridge ID $03 to bank $02.

```asm
; Source    M   X   Instruction       Interpretation
80:FAA7   8   8   JSL $02D74F       ; Take the three-byte address including the bank.
80:FAAB   8   8   RTS               ; RTL from the shot reaches this near return.
```

### 02:D74F

Dispatch the shot by its primary byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D74F   8   8   LDX $01
02:D751   8   8   JMP ($D754,X)     ; Three bank-$02 words use the even offsets 0, 2 and 4.
```

### 02:D75A

Set collision fields and launch left if direction is zero.

```asm
; Source    M   X   Instruction       Interpretation
02:D75A   8   8   LDA #$02
02:D75C   8   8   STA $26
02:D75E   8   8   LDA #$FF
02:D760   8   8   STA $27           ; Write raw value $FF to the health field.
02:D762   8   8   LDA #$03
02:D764   8   8   STA $28
02:D766   8   8   LDA #$40
02:D768   8   8   TRB $11           ; Clear horizontal flip before checking the direction.
02:D76A   8   8   LDA $1F
02:D76C   8   8   REP #$20          ; Only A is widened. The zero flag from the byte read at $D76A survives.
02:D76E  16   8   BNE $02:D77F      ; Any nonzero direction takes the right branch.
02:D770  16   8   LDA #$FF00
02:D773  16   8   STA $1A           ; Signed speed $FF00 gives -1 pixel per motion call.
02:D775  16   8   LDA $05
02:D777  16   8   SEC
02:D778  16   8   SBC #$0005
02:D77B  16   8   STA $05           ; Place five pixels left of the spawn X.
02:D77D  16   8   BRA $02:D794
```

### 02:D77F

Launch right.

```asm
; Source    M   X   Instruction       Interpretation
02:D77F  16   8   SEP #$20
02:D781   8   8   LDA #$40
02:D783   8   8   TSB $11           ; Restore the horizontal flip bit.
02:D785   8   8   REP #$20
02:D787  16   8   LDA #$0100
02:D78A  16   8   STA $1A           ; Set speed to +1 pixel per motion call.
02:D78C  16   8   LDA $05
02:D78E  16   8   CLC
02:D78F  16   8   ADC #$0005
02:D792  16   8   STA $05           ; Add five integer pixels.
```

### 02:D794

Finish initialization without a motion step.

```asm
; Source    M   X   Instruction       Interpretation
02:D794  16   8   LDA $08
02:D796  16   8   SEC
02:D797  16   8   SBC #$0005
02:D79A  16   8   STA $08           ; Both directions start five pixels above the copied Y.
02:D79C  16   8   LDA #$FE00
02:D79F  16   8   STA $1C           ; Y integration subtracts $FE00, giving two pixels downward per step.
02:D7A1  16   8   LDA #$DE0A
02:D7A4  16   8   STA $20           ; Set the flight descriptor offset.
02:D7A6  16   8   SEP #$20
02:D7A8   8   8   LDA #$04
02:D7AA   8   8   STA $12
02:D7AC   8   8   LDA #$0D
02:D7AE   8   8   STA $16
02:D7B0   8   8   LDA #$09
02:D7B2   8   8   JSL $08C690       ; Select sequence 9 on sheet $0D.
02:D7B6   8   8   LDA #$02
02:D7B8   8   8   STA $01           ; Enter active state 2 and clear the motion substate.
02:D7BA   8   8   STZ $02
02:D7BC   8   8   RTL
```

### 02:D7BD

Call the substate, tick the sequence and apply range checks in order.

```asm
; Source    M   X   Instruction       Interpretation
02:D7BD   8   8   LDX $02
02:D7BF   8   8   JSR ($D7D5,X)     ; Call a local word indexed by +$02.
02:D7C2   8   8   JSL $08C673       ; The count ticks even on a transition or when a substate has requested retirement.
02:D7C6   8   8   JSL $00D813
02:D7CA   8   8   BCS $02:D7D0      ; Carry set from the wide camera test schedules retirement.
02:D7CC   8   8   JML $00D859       ; Otherwise the narrower test decides visibility without retiring the slot.
```

### 02:D7D0

Request deferred retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D7D0   8   8   LDA #$04
02:D7D2   8   8   STA $01           ; State 4 clears the record on a later dispatch.
02:D7D4   8   8   RTL
```

### 02:D7D9

Test terrain before movement.

```asm
; Source    M   X   Instruction       Interpretation
02:D7D9   8   8   JSL $08CD5E
02:D7DD   8   8   LDA $2B
02:D7DF   8   8   AND #$07          ; Only bits 0, 1 and 2 cause impact here.
02:D7E1   8   8   BNE $02:D7EC
02:D7E3   8   8   JSL $08D752       ; Check player interaction first.
02:D7E7   8   8   JSL $00D9AF       ; Apply both velocity words. This entry adds X speed and subtracts upward Y speed without acceleration.
02:D7EB   8   8   RTS
```

### 02:D7EC

Switch to impact in place.

```asm
; Source    M   X   Instruction       Interpretation
02:D7EC   8   8   LDA #$14
02:D7EE   8   8   STA $20
02:D7F0   8   8   LDA #$DE
02:D7F2   8   8   STA $21           ; Complete the little-endian replacement of +$20 with $DE14.
02:D7F4   8   8   LDA #$0A
02:D7F6   8   8   JSL $08C690       ; Select sequence $0A on the existing sheet.
02:D7FA   8   8   LDA #$41
02:D7FC   8   8   JSL $00851E       ; Issue the transition command once on this path.
02:D800   8   8   LDA #$02
02:D802   8   8   STA $02           ; Change the secondary state. No velocity integration here.
02:D804   8   8   RTS
```

### 02:D805

Gate impact interaction by the current sequence record.

```asm
; Source    M   X   Instruction       Interpretation
02:D805   8   8   LDA $0F
02:D807   8   8   BMI $02:D812      ; Bit 7 takes priority over every low-bit value.
02:D809   8   8   AND #$7F
02:D80B   8   8   BEQ $02:D811      ; A zero flag byte skips contact.
02:D80D   8   8   JSL $08D752       ; Positive nonzero flags permit the player check. No movement occurs.
02:D811   8   8   RTS
```

### 02:D812

End the impact sequence.

```asm
; Source    M   X   Instruction       Interpretation
02:D812   8   8   LDA #$04
02:D814   8   8   STA $01           ; Set primary 4, then return to the common tick and camera checks.
02:D816   8   8   RTS
```

### 02:D817

Retire on the next primary-state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:D817   8   8   JML $00DB67       ; Tail jump to the shared projectile cleanup.
```

### 00:DB67

Release this shot slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear status and primary state together, freeing the header.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C           ; Also clear the word at +$2C after +$02 and +$0E.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:CD5E

Refresh terrain flags for a nonzero descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30
08:CD62  16  16   LDA $20
08:CD64  16  16   BEQ $08:CD7B      ; Both recorded shot descriptors are nonzero.
08:CD66  16  16   TDC
08:CD67  16  16   TAX
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD               ; Use D = 0 and X = original shot address.
08:CD6C  16  16   STZ $14
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00
08:CD73  16  16   STA $2B,X         ; Clear +$2B while preserving the adjacent high byte.
08:CD75  16  16   JSR $CE4C
08:CD78  16  16   JSR $CD8D         ; The two terrain helpers run before the caller examines +$2B.
08:CD7B  16  16   PLD
08:CD7C  16  16   PLP               ; Restore the caller's register widths.
```

### 08:CD7D

Return to the flight test.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7D   8   8   RTL               ; The shot called this service with byte A and byte indices.
```

### 08:D752

Apply eligibility checks before player overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Skip a zero +$27.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Require +$0E nonzero after the earlier dispatch clear. The current visibility test has not yet run.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; The global interaction gate can suppress contact.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; The alternate path checks the ride slot.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; Use the player at $09D8 and the shot's current descriptor.
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963
```

### 08:D89B

Resolve contact extents using two bank-relative descriptors.

```asm
; Source    M   X   Instruction       Interpretation
08:D89B   8  16   LDY $0020,X
08:D89E   8  16   LDX $20           ; Use caller +$20 as a 16-bit offset in the normal DBR $06 context.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD
08:D8A5   8  16   LDA $0002,X       ; Add the two horizontal half extents.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Repeat with vertical half extents.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
```

### 00:D813

Return carry for the wider retirement limits.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Biased unsigned X must be below 384, giving -64 to 319 in ordinary camera coordinates.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Biased Y must be below 352, giving -64 to 287.
00:D831  16   8   SEP #$20          ; Restore byte A while preserving the carry result.
00:D833   8   8   RTL
```

### 00:D859

Use tighter limits for presentation.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; X from -32 through 287 passes.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Y from -16 through 239 passes.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Outside the small rectangle clear the admission byte. No slot clear here.
00:D87D   8   8   RTL
```

### 00:D87E

Mark an admitted shot before the queue selection.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; The next dispatch removes bit 7 from $81, leaving bit 0 for the contact test. This marker alone does not establish a rendered frame.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-cannon-driver.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-actor-hanged-reploid.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/enemies/native/hanged-reploid-source.json`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploidProjectile.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Tests/HangedReploidDamageTests.cs`

## Open questions

- Static review only. The existing source record reports a capture with 12 projectile spawns. The capture and regression tests were not rerun. Full-pool behavior, held traversal, live first-contact timing and concurrent hits still need a trace.
- HangedReploidProjectile.OnThink samples imported solid tiles. Native terrain resolution and side, slope or region corrections require separate comparison. The native impact-transition visit skips $08:D752. Check engine overlap scheduling on this visit because Motion.Advance derives Damaging from the entering phase.
- In native code the header remains occupied until state 4 is dispatched. The managed actor requests Kill on completion or wide-range failure and releases the slot through OnDeath. Match the release update and slot fractions before assuming identical reuse timing.
