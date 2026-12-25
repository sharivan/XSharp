# X2 — Garakuta Robot repair links and terminal weapon-energy drops

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Enemy $16 appears with subtype zero in 8, 2 and 3 default package placements in stages 01, 10 and 11 respectively (decimal). Allocation and repair run before the weapon check. Only the third break invokes drop row 3. Exhausting its 256 possible byte inputs gives 220 with no item, 24 requesting two units of weapon energy and 12 requesting eight. A full item pool cancels the request. The managed body inherits a different selector. The dispatchers enter with byte A and indexes. REP and SEP control word links, velocities and coordinates. Absolute ROM data assumes DBR $06, and the program-bank dispatch words use even byte offsets.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body slot | +$01 | 1 | Lifetime offset 0, 2 or 4. The third break and culling both select retirement. | `07:A3D5`, `07:A490` |
| Body slot | +$03 | 1 | Repair step in bytes. 0 waits, 2 allocates, 4 joins arrivals and 6 rebuilds. | `07:A493`, `07:A4AF`, `07:A51D`, `07:A547`, `07:A57C` |
| Body slot | +$20 | 2 | Bank-$06 descriptor address. Both terrain halves are (1,-3) with radii (9,19). The contact half changes at layer 2. | `07:A3ED`, `07:A562`, `07:A5F7` |
| Body slot | +$27 | 1 | HP byte including the high flag. Protection starts with raw $FF, normalized to $7F by the weapon scan. | `07:A418`, `07:A519`, `08:D7A0`, `07:A569`, `07:A5FE` |
| Body slot | +$28 | 1 | Weapon class 3 until both slots are allocated, then 0 until the actual rebuild. | `07:A511`, `07:A578` |
| Body slot | +$33 | 1 | Remaining repair delay in active body updates. Zero must be observed before allocation begins. | `07:A4A4`, `07:A4A9`, `07:A574`, `07:A603` |
| Body slot | +$34 | 1 | Number of successful allocations this cycle. Retries do not advance it. It also selects the link word. | `07:A4B1`, `07:A4CF`, `07:A4FA`, `07:A50A` |
| Body slot | +$36 | 1 | Damage layer 0..3. The current value selects both the piece subtype base and layer parameters. | `07:A41E`, `07:A4CB`, `07:A551`, `07:A5E6` |
| Body slot | +$37 | 1 | Protected flicker flag. Odd ticks omit presentation after contact. | `07:A46B`, `07:A515`, `07:A57A` |
| Body slot | +$38 | 2 | Horizontal speed magnitude $0080 in 8.8 pixels per update. | `07:A3F6`, `07:A5B8`, `07:A5CA` |
| Body slot | +$3A | 1 | Pursuit sign 1 or $FF. The body refreshes it at initialization and multiples of 64 on the global counter. | `07:A3E6`, `07:A405`, `07:A5A5`, `07:A5B4`, `07:A5C4` |
| Body slot | +$3C | 4 | Two little-endian slot offsets spaced two bytes apart. Zero denotes an absent link at cleanup. | `07:A3EF`, `07:A3F1`, `07:A503`, `07:A524`, `07:A52B`, `07:A541`, `07:A543`, `07:A585`, `07:A58C` |
| Projectile $04 | +$0B | 1 | Twice the current layer minus two, plus allocation index. Values 0..3 select distinct descriptors. | `07:A4D1`, `07:E518`, `07:E550` |
| Projectile $04 | +$37 | 2 | Owner slot offset copied from D and read with 16-bit X before and after movement. | `07:A4F7`, `07:E56E`, `07:E59C` |
| Projectile $04 | +$39 | 1 | Wrapping count of post-move integer arrivals within one pixel on both axes. The body requires a nonzero count on both pieces. | `07:A4E7`, `07:A526`, `07:A52D`, `07:E5C2` |
| ROM bank $06 | $C49B | 4 | Animation selectors 2, 3, 1 and 0 by layer. | `07:A56B`, `07:A605` |
| ROM bank $06 | $C49F | 4 | HP 6, 6, 10 and 0. The terminal byte also occupies the unused delay index zero. | `07:A415`, `07:A566`, `07:A5FB` |
| ROM bank $06 | $C4A2 | 4 | Wait table. The break code indexes 1, 2 or 3 for 90, 75 or 60. | `07:A600` |
| ROM bank $06 | $DE1E | 8 | Four bank-relative descriptor words at stride two, indexed by subtype doubled. | `07:E51F` |
| ROM bank $06 | $F2A4 | 128 | 32 four-byte pairs of signed 8.8 velocities in X then upward Y order. | `07:E58A`, `07:E590` |
| ROM bank $06 | $B0AE | 8 | Row 3 weights 220,0,0,24,12,0,0,0. Total 256 bounds the subtract loop for a byte input. | `08:E000` |
| Item ID 1 | +$0B | 1 | Subtype 0 requests eight units and 1 requests two. Both have the high bit clear. | `08:DFE1`, `01:D2B9` |
| Item ID 1 | +$27 | 1 | Weapon energy remaining, in whole units. It is reused as the fallback scan's byte input. | `01:D2C1`, `01:D331`, `01:D339`, `01:D353`, `01:D39D` |
| WRAM mirror | $0A0B | 1 | Selected weapon byte offset. The scanner handles zero, offsets at least $12 and a full selected weapon. | `01:D2C3`, `01:D31E` |
| WRAM mirror | $1FBA | 16 | Eight packed weapon words, offsets 2..16 from $1FB8 at stride two. Bit 14 denotes ownership. The low fourteen bits store energy capped at $1C00. | `01:D323`, `01:D348`, `01:D3A8`, `01:D3AB`, `01:D3D1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBBA` | `CC FC` | `00` | `00:FCCC` | `00:D225` | Body $16. |
| `07:A3DA` | `E0 A3` | `07` | `07:A3E0` | `07:A3D7` | Initialize. |
| `07:A3DC` | `2D A4` | `07` | `07:A42D` | `07:A3D7` | Active turn. |
| `07:A3DE` | `7F A5` | `07` | `07:A57F` | `07:A3D7` | Retire. |
| `07:A498` | `A0 A4` | `07` | `07:A4A0` | `07:A495` | Wait. |
| `07:A49A` | `B4 A4` | `07` | `07:A4B4` | `07:A495` | Try one slot. |
| `07:A49C` | `20 A5` | `07` | `07:A520` | `07:A495` | Read both counts. |
| `07:A49E` | `4C A5` | `07` | `07:A54C` | `07:A495` | Rebuild. |
| `00:FA3F` | `AC FA` | `00` | `00:FAAC` | `00:D1BE` | Projectile $04. |
| `07:E50E` | `14 E5` | `07` | `07:E514` | `07:E50B` | Initialize piece. |
| `07:E510` | `62 E5` | `07` | `07:E562` | `07:E50B` | Home. |
| `07:E512` | `CC E5` | `07` | `07:E5CC` | `07:E50B` | Release slot. |
| `06:DE1E` | `26 DE` | `06` | `06:DE26` | `07:E51F` | Piece 0. |
| `06:DE20` | `30 DE` | `06` | `06:DE30` | `07:E51F` | Piece 1. |
| `06:DE22` | `3A DE` | `06` | `06:DE3A` | `07:E51F` | Piece 2. |
| `06:DE24` | `44 DE` | `06` | `06:DE44` | `07:E51F` | Piece 3. |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | No item. |
| `08:E013` | `21 E0` | `08` | `08:E021` | `08:E00A` | Small energy. |
| `08:E015` | `1D E0` | `08` | `08:E01D` | `08:E00A` | Large energy. |
| `00:F59C` | `D1 F5` | `00` | `00:F5D1` | `00:D005` | Item 1. |
| `01:D169` | `98 D1` | `01` | `01:D198` | `01:D160` | Active item. |
| `01:D1B7` | `A5 D2` | `01` | `01:D2A5` | `01:D1AE` | Collection action. |
| `01:D2AA` | `B0 D2` | `01` | `01:D2B0` | `01:D2A7` | Choose amount. |
| `01:D2AC` | `0F D3` | `01` | `01:D30F` | `01:D2A7` | Pace refill. |
| `01:D2AE` | `5C D3` | `01` | `01:D35C` | `01:D2A7` | Release gates. |
| `00:FCCD` | `D5 A3 07` | encoded | `07:A3D5` | `00:FCCC` | Body controller. |
| `00:FAAD` | `09 E5 07` | encoded | `07:E509` | `00:FAAC` | Piece controller. |
| `00:F5D2` | `5E D1 01` | encoded | `01:D15E` | `00:F5D1` | Item controller. |
| `07:A42E` | `13 D8 00` | encoded | `00:D813` | `07:A42D` | Camera gate. |
| `07:A438` | `93 A4` | `07` | `07:A493` | `07:A437` | Repair dispatch. |
| `07:A43B` | `99 A5` | `07` | `07:A599` | `07:A43A` | Pursuit update. |
| `07:A45C` | `9A D7 08` | encoded | `08:D79A` | `07:A45B` | Weapon scan. |
| `07:A468` | `52 D7 08` | encoded | `08:D752` | `07:A467` | Player contact. |
| `07:A47C` | `DC A5` | `07` | `07:A5DC` | `07:A47B` | Layer transition. |
| `07:A485` | `0E A6` | `07` | `07:A60E` | `07:A484` | Debris attempts. |
| `07:A48B` | `F5 DF 08` | encoded | `08:DFF5` | `07:A48A` | Drop row 3. |
| `07:A4B9` | `1C DB 00` | encoded | `00:DB1C` | `07:A4B8` | Projectile allocator. |
| `07:A596` | `4B DB 00` | encoded | `00:DB4B` | `07:A595` | Body release. |
| `07:E525` | `42 CB 08` | encoded | `08:CB42` | `07:E524` | Piece draw. |
| `07:E57D` | `85 DD 08` | encoded | `08:DD85` | `07:E57C` | Direction helper. |
| `07:E597` | `AF D9 00` | encoded | `00:D9AF` | `07:E596` | Velocity integration. |
| `07:E5CD` | `67 DB 00` | encoded | `00:DB67` | `07:E5CC` | Piece release. |
| `08:DFFB` | `42 CB 08` | encoded | `08:CB42` | `08:DFFA` | Drop draw. |
| `08:E024` | `CB DF` | `08` | `08:DFCB` | `08:E023` | Shared item allocation. |
| `08:DFD1` | `7D DA 00` | encoded | `00:DA7D` | `08:DFD0` | Item pool. |
| `01:D249` | `0B D4 01` | encoded | `01:D40B` | `01:D248` | Pickup contact. |
| `01:D255` | `A5 D2` | `01` | `01:D2A5` | `01:D254` | Collection phase. |
| `01:D2CF` | `97 D3` | `01` | `01:D397` | `01:D2CE` | Fallback award. |
| `01:D33C` | `97 D3` | `01` | `01:D397` | `01:D33B` | Excess award. |
| `07:A3EB` | `91 C4` | `06` | `06:C491` | `07:A3EA` | Immediate collision descriptor word, data bank $06. |
| `07:A55B` | `87 C4` | `06` | `06:C487` | `07:A55A` | Immediate collision descriptor word, data bank $06. |
| `07:A560` | `91 C4` | `06` | `06:C491` | `07:A55F` | Immediate collision descriptor word, data bank $06. |
| `07:A5F0` | `87 C4` | `06` | `06:C487` | `07:A5EF` | Immediate collision descriptor word, data bank $06. |
| `07:A5F5` | `91 C4` | `06` | `06:C491` | `07:A5F4` | Immediate collision descriptor word, data bank $06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D221

Route the active body slot.

```asm
; Source    M   X   Instruction       Interpretation
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Double ID $16 for a program-bank word at $00:FBBA.
```

### 00:FCCC

Enter the body controller.

```asm
; Source    M   X   Instruction       Interpretation
00:FCCC   8   8   JSL $07A3D5       ; The long call keeps D on the enemy slot.
00:FCD0   8   8   RTS
```

### 07:A3D5

Dispatch lifetime phases.

```asm
; Source    M   X   Instruction       Interpretation
07:A3D5   8   8   LDX $01
07:A3D7   8   8   JMP ($A3DA,X)     ; Mode 0 initializes, 2 updates and 4 orders linked cleanup.
```

### 07:A3E0

Initialize pursuit and the intact layer.

```asm
; Source    M   X   Instruction       Interpretation
07:A3E0   8   8   JSL $00DA22       ; Shared initialization writes mode 2 and weapon class 3.
07:A3E4   8   8   LDA #$01
07:A3E6   8   8   STA $3A
07:A3E8   8   8   REP #$20
07:A3EA  16   8   LDA #$C491
07:A3ED  16   8   STA $20           ; Use the larger contact descriptor in bank $06.
07:A3EF  16   8   STZ $3C           ; Clear both 16-bit child links.
07:A3F1  16   8   STZ $3E
07:A3F3  16   8   LDA #$0080
07:A3F6  16   8   STA $38           ; Store half a pixel per update in signed 8.8 units.
07:A3F8  16   8   STZ $1C
07:A3FA  16   8   LDA $09DD
07:A3FD  16   8   CMP $05
07:A3FF  16   8   SEP #$20
07:A401   8   8   BCS $07:A407      ; Unsigned integer X equality keeps the default rightward sign.
07:A403   8   8   LDA #$FF
07:A405   8   8   STA $3A           ; A smaller player X sets the negative direction.
07:A407   8   8   STZ $1F
07:A409   8   8   LDA #$40
07:A40B   8   8   STA $1E           ; Set downward acceleration to 64 subpixels per update squared.
07:A40D   8   8   LDA #$04
07:A40F   8   8   STA $12
07:A411   8   8   LDA $11
07:A413   8   8   STA $35           ; Preserve the initial attributes.
07:A415   8   8   LDA $C49F
07:A418   8   8   STA $27           ; Layer zero starts with 6 HP.
07:A41A   8   8   LDA #$01
07:A41C   8   8   STA $26           ; Contact damage is one.
07:A41E   8   8   STZ $36           ; Clear the layer and protection state.
07:A420   8   8   STZ $37
07:A422   8   8   LDA #$02
07:A424   8   8   JSL $08C690       ; Select script 2.
07:A428   8   8   STZ $02
07:A42A   8   8   STZ $03           ; Begin the intact wait at step zero.
07:A42C   8   8   RTL
```

### 07:A42D

Test the camera before the repair step.

```asm
; Source    M   X   Instruction       Interpretation
07:A42D   8   8   JSL $00D813
07:A431   8   8   BCS $07:A48E      ; Carry set goes directly to mode 4, skipping damage, fragments and the drop draw.
07:A433   8   8   LDA $35
07:A435   8   8   TSB $11           ; Restore saved attribute bits.
07:A437   8   8   JSR $A493         ; Run one repair step. Successful allocation returns X16. Other paths here use X8.
```

### 00:D813

Compute the camera rejection used by the body.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract camera X from actor X modulo 65536.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; The biased unsigned test admits relative X from -64 through 319.
00:D822  16   8   BCS $00:D831      ; Reject X immediately while preserving carry.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Relative Y must be -64 through 287. The comparison leaves carry set on rejection.
00:D831  16   8   SEP #$20          ; Restore byte A without altering carry.
00:D833   8   8   RTL
```

### 07:A43A

Move after repair, shown for the usual X8 route.

```asm
; Source    M   X   Instruction       Interpretation
07:A43A   8   8   JSR $A599         ; Retarget after copying any new child. Successful spawn instead keeps X16 through these width-independent caller instructions.
07:A43D   8   8   JSL $00D919       ; Update velocity and integrate before terrain.
07:A441   8   8   JSL $08CD5E       ; Resolve terrain with the current descriptor.
07:A445   8   8   LDA $2B
07:A447   8   8   BIT #$04
07:A449   8   8   BEQ $07:A453      ; Without floor bit 2 restore gravity for the next update.
07:A44B   8   8   STZ $1E           ; Floor contact cancels gravity and both upward velocity bytes.
07:A44D   8   8   STZ $1C
07:A44F   8   8   STZ $1D
07:A451   8   8   BRA $07:A457      ; Join the animation tick.
```

### 07:A453

Advance the body before weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
07:A453   8   8   LDA #$40
07:A455   8   8   STA $1E           ; Restore 64 subpixels of gravity when airborne.
07:A457   8   8   JSL $08C673       ; Advance even while protected.
07:A45B   8   8   JSL $08D79A       ; The weapon probe masks HP to seven bits. This normalizes raw $FF to $7F. Its return restores byte widths.
```

### 07:A45F

Separate break, contact and flicker decisions.

```asm
; Source    M   X   Instruction       Interpretation
07:A45F   8   8   BEQ $07:A467      ; A zero weapon result goes straight to player contact.
07:A461   8   8   BMI $07:A47B      ; A negative result bypasses player contact and drawing for this turn.
07:A463   8   8   LDA #$0E
07:A465   8   8   TRB $11           ; A positive result clears attribute bits 1 through 3.
07:A467   8   8   JSL $08D752       ; Check player contact before the flicker test.
07:A46B   8   8   LDA $37
07:A46D   8   8   BEQ $07:A476      ; Unprotected bodies present on every surviving turn.
07:A46F   8   8   LDA $09CC
07:A472   8   8   BIT #$01
07:A474   8   8   BNE $07:A47A      ; While protected, suppress presentation on odd counter values.
07:A476   8   8   JSL $00D859
07:A47A   8   8   RTL
```

### 07:A47B

Branch on the newly installed layer.

```asm
; Source    M   X   Instruction       Interpretation
07:A47B   8   8   JSR $A5DC         ; The helper increments the layer without resetting the current repair step.
07:A47E   8   8   LDA $36
07:A480   8   8   CMP #$03
07:A482   8   8   BCS $07:A488      ; At layer 3 take the item path. Earlier breaks only request debris here.
07:A484   8   8   JSR $A60E         ; Issue fragment attempts on the two nonterminal breaks.
07:A487   8   8   RTL
```

### 07:A488

Request the terminal item roll.

```asm
; Source    M   X   Instruction       Interpretation
07:A488   8   8   LDA #$03          ; Supply row index 3.
07:A48A   8   8   JSL $08DFF5       ; One draw occurs even if the selected outcome allocates nothing.
```

### 07:A48E

Schedule body removal.

```asm
; Source    M   X   Instruction       Interpretation
07:A48E   8   8   LDA #$04
07:A490   8   8   STA $01           ; Mode 4 is shared by offscreen rejection and the terminal break.
07:A492   8   8   RTL
```

### 07:A493

Dispatch repair by a byte offset.

```asm
; Source    M   X   Instruction       Interpretation
07:A493   8   8   LDX $03
07:A495   8   8   JMP ($A498,X)     ; The four words represent wait, allocation, arrival and rebuild.
```

### 07:A4A0

Test the remaining wait before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
07:A4A0   8   8   LDA $36
07:A4A2   8   8   BEQ $07:A4B3      ; Layer zero ignores the timer.
07:A4A4   8   8   LDA $33
07:A4A6   8   8   BEQ $07:A4AD      ; Only a zero value at the start of this step arms allocation.
07:A4A8   8   8   DEC A
07:A4A9   8   8   STA $33           ; Decrement to zero still returns without a spawn.
07:A4AB   8   8   BRA $07:A4B3
```

### 07:A4AD

Arm the first allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:A4AD   8   8   LDA #$02
07:A4AF   8   8   STA $03           ; Set step 2 for a later body turn.
07:A4B1   8   8   STZ $34           ; Reset the index only when entering allocation from the wait.
07:A4B3   8   8   RTS
```

### 07:A4B4

Try one projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
07:A4B4   8   8   SEP #$20
07:A4B6   8   8   REP #$10
07:A4B8   8  16   JSL $00DB1C       ; The shared pool uses $40-byte entries from $1318 to below $1518.
07:A4BC   8  16   BEQ $07:A4C1      ; Success leaves X16 on the free slot. Failure restores X8 and preserves both the step and index.
07:A4BE   8  16   SEP #$10
07:A4C0   8   8   RTS
```

### 07:A4C1

Initialize one linked returning piece.

```asm
; Source    M   X   Instruction       Interpretation
07:A4C1   8  16   LDA #$01
07:A4C3   8  16   STA $0000,X       ; Activate the selected slot.
07:A4C6   8  16   LDA #$04
07:A4C8   8  16   STA $000A,X       ; Child ID $04 uses the projectile dispatcher.
07:A4CB   8  16   LDA $36
07:A4CD   8  16   DEC A
07:A4CE   8  16   ASL A             ; Layer 1 or 2 gives a shifted base of 0 or 2 with carry clear.
07:A4CF   8  16   ADC $34           ; Add the live allocation index. The layer is read afresh for each success.
07:A4D1   8  16   STA $000B,X       ; Write the resulting subtype 0 through 3.
07:A4D4   8  16   STZ $0001,X       ; Clear all three child state bytes.
07:A4D7   8  16   STZ $0002,X
07:A4DA   8  16   STZ $0003,X
07:A4DD   8  16   LDA $11
07:A4DF   8  16   STA $0011,X       ; Copy the body attributes before this turn's retarget.
07:A4E2   8  16   LDA $18
07:A4E4   8  16   STA $0018,X
07:A4E7   8  16   STZ $0039,X       ; Zero the accumulated arrival count.
07:A4EA   8  16   REP #$20
07:A4EC  16  16   LDA $05
07:A4EE  16  16   STA $0005,X       ; Copy integer X only, retaining the slot fraction.
07:A4F1  16  16   LDA $08
07:A4F3  16  16   STA $0008,X       ; Copy integer Y only.
07:A4F6  16  16   TDC
07:A4F7  16  16   STA $0037,X       ; TDC supplied the 16-bit body slot address as the child's backlink.
07:A4FA  16  16   LDA $34
07:A4FC  16  16   ASL A
07:A4FD  16  16   AND #$00FF        ; Mask after doubling. The adjacent attribute byte cannot affect the 0 or 2 displacement.
07:A500  16  16   TAY
07:A501  16  16   TXA               ; Preserve the allocated slot address in A while TYX selects a link.
07:A502  16  16   TYX
07:A503  16  16   STA $3C,X         ; Store the word at +$3C or +$3E of the body.
07:A505  16  16   SEP #$20
07:A507   8  16   LDA $34
07:A509   8  16   INC A
07:A50A   8  16   STA $34           ; Increment after success only.
07:A50C   8  16   CMP #$02
07:A50E   8  16   BCS $07:A511      ; The first piece leaves class 3 vulnerable. Only success two changes protection.
07:A510   8  16   RTS
```

### 07:A511

Start protection on the second success.

```asm
; Source    M   X   Instruction       Interpretation
07:A511   8  16   STZ $28           ; Select class zero before the same update's weapon check.
07:A513   8  16   LDA #$01
07:A515   8  16   STA $37           ; Set the flicker flag.
07:A517   8  16   LDA #$FF
07:A519   8  16   STA $27           ; Store raw $FF before the later normalization.
07:A51B   8  16   LDA #$04
07:A51D   8  16   STA $03           ; Step 4 waits for the two nonzero arrival bytes.
07:A51F   8  16   RTS
```

### 07:A520

Join the two child acknowledgments.

```asm
; Source    M   X   Instruction       Interpretation
07:A520   8   8   SEP #$20
07:A522   8   8   REP #$10
07:A524   8  16   LDX $3C
07:A526   8  16   LDA $0039,X
07:A529   8  16   BEQ $07:A549      ; Return if the first child's arrival byte is zero.
07:A52B   8  16   LDX $3E
07:A52D   8  16   LDA $0039,X
07:A530   8  16   BEQ $07:A549      ; Require a nonzero byte from the second as well.
07:A532   8  16   LDA #$04
07:A534   8  16   LDX $3C
07:A536   8  16   STA $0001,X       ; Order the first child to enter mode 4.
07:A539   8  16   LDX $3E
07:A53B   8  16   STA $0001,X       ; Order the second child to retire.
07:A53E   8  16   LDX #$0000
07:A541   8  16   STX $3C           ; Clear both links without changing class or protection.
07:A543   8  16   STX $3E
07:A545   8  16   LDA #$06
07:A547   8  16   STA $03           ; Step 6 runs on the next body dispatch.
07:A549   8  16   SEP #$10
07:A54B   8   8   RTS
```

### 07:A54C

Remove a damage layer on the rebuild turn.

```asm
; Source    M   X   Instruction       Interpretation
07:A54C   8   8   SEP #$30
07:A54E   8   8   LDA $36
07:A550   8   8   DEC A
07:A551   8   8   STA $36           ; Decrement the live layer once.
07:A553   8   8   TAX
07:A554   8   8   CPX #$02
07:A556   8   8   REP #$20
07:A558  16   8   BNE $07:A55F      ; Normal rebuilds start at 1 or 2 and end at 0 or 1. The special descriptor branch would require a starting layer of 3.
07:A55A  16   8   LDA #$C487
07:A55D  16   8   BRA $07:A562      ; The terminal third break instead schedules retirement.
```

### 07:A55F

Restore health, class and visibility.

```asm
; Source    M   X   Instruction       Interpretation
07:A55F  16   8   LDA #$C491
07:A562  16   8   STA $20           ; Use $C491 for the ordinary repaired states.
07:A564  16   8   SEP #$20
07:A566   8   8   LDA $C49F,X
07:A569   8   8   STA $27           ; Restore HP from the decremented layer.
07:A56B   8   8   LDA $C49B,X
07:A56E   8   8   JSL $08C690       ; Restart the corresponding animation.
07:A572   8   8   LDA #$5A
07:A574   8   8   STA $33           ; Write 90 regardless of the prior delay.
07:A576   8   8   LDA #$03
07:A578   8   8   STA $28           ; Class 3 is restored before the weapon check.
07:A57A   8   8   STZ $37           ; Clear flicker and return to step zero.
07:A57C   8   8   STZ $03
07:A57E   8   8   RTS
```

### 07:A57F

Clean up any still-linked children on removal.

```asm
; Source    M   X   Instruction       Interpretation
07:A57F   8   8   SEP #$20
07:A581   8   8   REP #$10
07:A583   8  16   LDA #$04
07:A585   8  16   LDX $3C
07:A587   8  16   BEQ $07:A58C      ; A zero first link skips its write.
07:A589   8  16   STA $0001,X       ; Mark a surviving first projectile for retirement.
07:A58C   8  16   LDX $3E
07:A58E   8  16   BEQ $07:A593      ; Check the second pointer independently.
07:A590   8  16   STA $0001,X       ; This also covers partial allocation.
07:A593   8  16   SEP #$10
07:A595   8   8   JML $00DB4B       ; Release the body through the shared service.
```

### 07:A599

Retarget on the shared 64-update boundary.

```asm
; Source    M   X   Instruction       Interpretation
07:A599   8   8   PHP
07:A59A   8   8   SEP #$20
07:A59C   8   8   LDA $09CC
07:A59F   8   8   AND #$3F
07:A5A1   8   8   BNE $07:A5B6      ; Only low six bits zero admit a direction refresh.
07:A5A3   8   8   LDA #$01
07:A5A5   8   8   STA $3A
07:A5A7   8   8   REP #$20
07:A5A9  16   8   LDA $09DD
07:A5AC  16   8   CMP $05
07:A5AE  16   8   SEP #$20
07:A5B0   8   8   BCS $07:A5B6      ; Carry set keeps right, including equal integer X.
07:A5B2   8   8   LDA #$FF
07:A5B4   8   8   STA $3A
07:A5B6   8   8   REP #$20
07:A5B8  16   8   LDA $38
07:A5BA  16   8   STA $1A           ; Start with the positive half-pixel velocity.
07:A5BC  16   8   SEP #$20
07:A5BE   8   8   LDA $11
07:A5C0   8   8   ORA #$40
07:A5C2   8   8   STA $11           ; Set facing bit 6.
07:A5C4   8   8   LDA $3A
07:A5C6   8   8   BPL $07:A5DA      ; A nonnegative direction skips negation.
07:A5C8   8   8   REP #$20
07:A5CA  16   8   LDA $38
07:A5CC  16   8   EOR #$FFFF
07:A5CF  16   8   INC A
07:A5D0  16   8   STA $1A           ; Write the two's complement speed when facing left.
07:A5D2  16   8   SEP #$20
07:A5D4   8   8   LDA $11
07:A5D6   8   8   AND #$BF
07:A5D8   8   8   STA $11           ; Clear bit 6 for the negative direction.
07:A5DA   8   8   PLP               ; Restore the incoming widths, including X16 after a successful allocation.
```

### 07:A5DB

Return from pursuit.

```asm
; Source    M   X   Instruction       Interpretation
07:A5DB   8   8   RTS               ; This listing shows the X8 entry case.
```

### 07:A5DC

Increment the layer on every break.

```asm
; Source    M   X   Instruction       Interpretation
07:A5DC   8   8   PHP
07:A5DD   8   8   SEP #$30
07:A5DF   8   8   JSL $08E0F0       ; Request the common break effect first.
07:A5E3   8   8   LDA $36
07:A5E5   8   8   INC A
07:A5E6   8   8   STA $36           ; Install the new layer, leaving +$03 and +$34 unchanged.
07:A5E8   8   8   TAX
07:A5E9   8   8   CPX #$02
07:A5EB   8   8   REP #$20
07:A5ED  16   8   BNE $07:A5F4      ; Only new layer 2 selects the smaller descriptor.
07:A5EF  16   8   LDA #$C487        ; Use $06:C487 for that layer.
07:A5F2  16   8   BRA $07:A5F7
```

### 07:A5F4

Load the new layer's fields.

```asm
; Source    M   X   Instruction       Interpretation
07:A5F4  16   8   LDA #$C491
07:A5F7  16   8   STA $20           ; Set the hitbox pointer without a weapon class write.
07:A5F9  16   8   SEP #$20
07:A5FB   8   8   LDA $C49F,X
07:A5FE   8   8   STA $27           ; Layers 1, 2 and 3 receive 6, 10 and 0 HP.
07:A600   8   8   LDA $C4A2,X
07:A603   8   8   STA $33           ; The corresponding delays are 90, 75 and 60.
07:A605   8   8   LDA $C49B,X
07:A608   8   8   JSL $08C690       ; Select scripts 3, 1 and 0.
07:A60C   8   8   PLP               ; Restore caller widths.
```

### 07:A60D

Return from the break helper.

```asm
; Source    M   X   Instruction       Interpretation
07:A60D   8   8   RTS               ; The caller tests the updated layer.
```

### 00:D1BA

Dispatch enemy projectiles.

```asm
; Source    M   X   Instruction       Interpretation
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; ID 4 doubles to offset 8 from $FA37.
```

### 00:FAAC

Call the piece handler.

```asm
; Source    M   X   Instruction       Interpretation
00:FAAC   8   8   JSL $07E509       ; D addresses the allocated projectile slot.
00:FAB0   8   8   RTS
```

### 07:E509

Dispatch the returning piece.

```asm
; Source    M   X   Instruction       Interpretation
07:E509   8   8   LDX $01
07:E50B   8   8   JMP ($E50E,X)     ; The body writes mode 4 directly when both arrivals are seen or the owner retires.
```

### 07:E514

Initialize the chosen subtype.

```asm
; Source    M   X   Instruction       Interpretation
07:E514   8   8   SEP #$10
07:E516   8   8   REP #$20
07:E518  16   8   LDA $0B
07:E51A  16   8   AND #$00FF        ; Mask the subtype before multiplying by two.
07:E51D  16   8   ASL A
07:E51E  16   8   TAX
07:E51F  16   8   LDA $DE1E,X       ; Load a bank-$06 word from the four-entry collision descriptor table.
07:E522  16   8   STA $20
07:E524  16   8   JSL $08CB42       ; Each piece takes one random draw on initialization.
07:E528  16   8   AND #$00FF
07:E52B  16   8   SEC
07:E52C  16   8   SBC #$0080        ; Use the low byte minus 128, spanning -128 through 127 pixels.
07:E52F  16   8   CLC
07:E530  16   8   ADC $05
07:E532  16   8   STA $05           ; Apply the horizontal offset to integer X.
07:E534  16   8   LDA $08
07:E536  16   8   CLC
07:E537  16   8   ADC #$0040
07:E53A  16   8   STA $08           ; Begin 64 pixels below the copied integer Y.
07:E53C  16   8   SEP #$20
07:E53E   8   8   LDA #$02
07:E540   8   8   STA $12
07:E542   8   8   LDA #$01
07:E544   8   8   STA $26           ; Set contact damage to one.
07:E546   8   8   STA $27
07:E548   8   8   STA $30           ; Set the weapon gate before clearing the class byte.
07:E54A   8   8   STZ $28
07:E54C   8   8   LDA #$1F
07:E54E   8   8   STA $16
07:E550   8   8   LDA $0B
07:E552   8   8   CLC
07:E553   8   8   ADC #$04          ; Selector equals subtype plus 4.
07:E555   8   8   JSL $08C690
07:E559   8   8   LDA #$02
07:E55B   8   8   STA $01           ; Switch to active movement without homing on this call.
07:E55D   8   8   STZ $02
07:E55F   8   8   STZ $03
07:E561   8   8   RTL
```

### 07:E562

Home toward the linked owner and count arrivals.

```asm
; Source    M   X   Instruction       Interpretation
07:E562   8   8   REP #$30
07:E564  16  16   LDA $05
07:E566  16  16   STA $0000
07:E569  16  16   LDA $08
07:E56B  16  16   STA $0002
07:E56E  16  16   LDX $37           ; Read the owner address with 16-bit X.
07:E570  16  16   LDA $0005,X
07:E573  16  16   STA $0004         ; The owner's integer X and Y are target coordinates.
07:E576  16  16   LDA $0008,X
07:E579  16  16   STA $0006
07:E57C  16  16   JSL $08DD85       ; Select an angle from the source and target pairs in scratch RAM.
07:E580  16  16   REP #$20
07:E582  16  16   SEP #$10
07:E584  16   8   AND #$001F        ; Limit to 32 directions before multiplication by four.
07:E587  16   8   ASL A
07:E588  16   8   ASL A
07:E589  16   8   TAX
07:E58A  16   8   LDA $06F2A4,X     ; Read signed horizontal speed from the first word of each pair.
07:E58E  16   8   STA $1A
07:E590  16   8   LDA $06F2A6,X     ; Positive second words point upward.
07:E594  16   8   STA $1C
07:E596  16   8   JSL $00D9AF       ; Integrate before measuring arrival.
07:E59A  16   8   REP #$30
07:E59C  16  16   LDX $37           ; Reload the owner pointer and compare integer positions.
07:E59E  16  16   LDA $0005,X
07:E5A1  16  16   SEC
07:E5A2  16  16   SBC $05
07:E5A4  16  16   BPL $07:E5AA      ; Take the two's complement magnitude of the wrapped X difference.
07:E5A6  16  16   EOR #$FFFF
07:E5A9  16  16   INC A
07:E5AA  16  16   CMP #$0002
07:E5AD  16  16   BCS $07:E5C4      ; Reject a magnitude of 2 or more. This branch bypasses the width change at $E5BE.
07:E5AF  16  16   LDA $0008,X
07:E5B2  16  16   SEC
07:E5B3  16  16   SBC $08
07:E5B5  16  16   BPL $07:E5BB
07:E5B7  16  16   EOR #$FFFF
07:E5BA  16  16   INC A
07:E5BB  16  16   CMP #$0002
07:E5BE  16  16   SEP #$20          ; The Y path explicitly narrows A and preserves comparison carry.
07:E5C0   8  16   BCS $07:E5C4      ; Y must independently be within one pixel.
07:E5C2   8  16   INC $39           ; Increment the byte modulo 256. Later misses leave it intact.
```

### 07:E5C4

Offer contact on the Y-test path.

```asm
; Source    M   X   Instruction       Interpretation
07:E5C4   8  16   JSL $08D752       ; The shown path has M8/X16. An X miss enters this same opcode with M16/X16.
07:E5C8   8  16   JML $00D859       ; Present without advancing the animation.
```

### 07:E5CC

Release the projectile.

```asm
; Source    M   X   Instruction       Interpretation
07:E5CC   8   8   JML $00DB67       ; Mode 4 reaches the slot cleanup service.
```

### 08:DFF5

Consume one random byte against eight weights.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A             ; After three shifts, row 3 starts from a pre-increment index of $17.
08:DFF9   8   8   TAX
08:DFFA   8   8   JSL $08CB42       ; Call the generator once before the loop.
08:DFFE   8   8   INX               ; Each subtraction advances the index, including zero weights.
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; The first row-3 weight is at $06:B0AE. Subtract it from the remaining byte with carry set.
08:E003   8   8   BCS $08:DFFE      ; No borrow continues, so equality selects the next nonempty bucket.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Keep the index within the selected row.
08:E008   8   8   ASL A
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Dispatch by twice the bucket number. Only 0, 3 and 4 are reachable in row 3.
```

### 08:E035

Return without an item.

```asm
; Source    M   X   Instruction       Interpretation
08:E035   8   8   RTL               ; Inputs 0 through 219 reach this return without asking for a slot.
```

### 08:E01D

Choose the larger energy item.

```asm
; Source    M   X   Instruction       Interpretation
08:E01D   8   8   LDA #$00          ; Inputs 244 through 255 set subtype zero.
08:E01F   8   8   BRA $08:E023      ; Skip the small-item subtype load.
```

### 08:E021

Choose the smaller energy item.

```asm
; Source    M   X   Instruction       Interpretation
08:E021   8   8   LDA #$01          ; Inputs 220 through 243 set subtype one.
08:E023   8   8   JMP $DFCB         ; Both paths tail-jump to the same ID 1 initializer.
```

### 08:DFCB

Try the independent item pool once.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCB   8   8   REP #$10
08:DFCD   8  16   STA $0000         ; Save the selected subtype across allocation.
08:DFD0   8  16   JSL $00DA7D       ; Request a $30-byte slot.
08:DFD4   8  16   BNE $08:DFF2      ; Nonzero indicates exhaustion. No retry or replacement draw.
08:DFD6   8  16   INC $0000,X       ; Activate the first successful slot.
08:DFD9   8  16   LDA #$01
08:DFDB   8  16   STA $000A,X       ; Write item ID 1.
08:DFDE   8  16   LDA $0000
08:DFE1   8  16   STA $000B,X       ; Store subtype zero or one.
08:DFE4   8  16   REP #$20
08:DFE6  16  16   LDA $05
08:DFE8  16  16   STA $0005,X       ; Copy integer X from the defeated body.
08:DFEB  16  16   LDA $08
08:DFED  16  16   STA $0008,X       ; Copy integer Y.
08:DFF0  16  16   SEP #$20
08:DFF2   8  16   SEP #$10          ; Restore byte indexes on either path.
08:DFF4   8   8   RTL
```

### 00:DA7D

Search sixteen item records.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30
00:DA7F  16  16   LDX #$1518        ; Begin at $1518, immediately beyond the projectile pool.
00:DA82  16  16   LDA $0000,X
00:DA85  16  16   BEQ $00:DAFF      ; A zero leading word returns success through $DAFF.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Use a $30-byte stride.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82      ; Stop below $1818.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; A=1 indicates failure.
00:DA96   8  16   RTL
```

### 00:DAFF

Return a free index.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and byte A while preserving the 16-bit slot address in X.
00:DB01   8  16   RTL
```

### 00:D001

Resolve ID 1 in the item pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D001   8   8   LDA $0A
00:D003   8   8   ASL A
00:D004   8   8   TAX
00:D005   8   8   JMP ($F59A,X)     ; The doubled item ID leads to $00:F59C.
```

### 00:F5D1

Call the native item controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F5D1   8   8   JSL $01D15E       ; Item ID 1 enters the controller at $01:D15E.
00:F5D5   8   8   RTS
```

### 01:D15E

Select the item lifetime phase.

```asm
; Source    M   X   Instruction       Interpretation
01:D15E   8   8   LDX $01
01:D160   8   8   JSR ($D167,X)     ; Phase 2 selects the active item logic.
01:D163   8   8   JSR $D3ED         ; Update the collider after processing the phase.
01:D166   8   8   RTL
```

### 01:D198

Cull or dispatch the active item.

```asm
; Source    M   X   Instruction       Interpretation
01:D198   8   8   JSL $00D813
01:D19C   8   8   BCC $01:D1AC      ; Continue to the action table only within the camera window.
01:D19E   8   8   LDA $0B
01:D1A0   8   8   BPL $01:D1A7      ; Both drop subtypes have bit 7 clear and take the ordinary retirement branch on rejection.
01:D1A2   8   8   JSL $00DB4B
01:D1A6   8   8   RTS
```

### 01:D1AC

Dispatch item movement or collection.

```asm
; Source    M   X   Instruction       Interpretation
01:D1AC   8   8   LDX $02
01:D1AE   8   8   JMP ($D1B1,X)     ; Action 6 enters the collection controller.
```

### 01:D248

Follow a successful falling-item pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:D248   8   8   JSL $01D40B       ; Test contact with the player.
01:D24C   8   8   BEQ $01:D257      ; A miss bypasses collection.
01:D24E   8   8   LDA #$06
01:D250   8   8   STA $02           ; Select action 6.
01:D252   8   8   STZ $03           ; Reset the collection phase before entering it immediately.
01:D254   8   8   JMP $D2A5
```

### 01:D2A5

Dispatch the collection phase.

```asm
; Source    M   X   Instruction       Interpretation
01:D2A5   8   8   LDX $03
01:D2A7   8   8   JMP ($D2AA,X)     ; Offsets 0, 2 and 4 select amount, refill and cleanup.
```

### 01:D2B0

Map subtype to weapon-energy units.

```asm
; Source    M   X   Instruction       Interpretation
01:D2B0   8   8   LDA $09FF
01:D2B3   8   8   AND #$7F
01:D2B5   8   8   BEQ $01:D2D1      ; A zero low-seven-bit player HP value skips the award.
01:D2B7   8   8   LDX #$08          ; Default to eight units for subtype zero.
01:D2B9   8   8   LDA $0B
01:D2BB   8   8   AND #$7F
01:D2BD   8   8   BEQ $01:D2C1      ; Zero retains the larger amount.
01:D2BF   8   8   LDX #$02          ; Subtype one instead receives two units.
01:D2C1   8   8   STX $27           ; Save the award in the item slot.
01:D2C3   8   8   LDY $0A0B         ; Load the selected weapon offset.
01:D2C6   8   8   BEQ $01:D2CE      ; Offset zero invokes the fallback scan.
01:D2C8   8   8   CPY #$12
01:D2CA   8   8   BCS $01:D2CE      ; Offsets at least $12 also use fallback.
01:D2CC   8   8   BRA $01:D2D6      ; Test the selected weapon's existing energy.
```

### 01:D2CE

Apply the fallback and retire.

```asm
; Source    M   X   Instruction       Interpretation
01:D2CE   8   8   JSR $D397         ; Try the eight ordinary weapon slots.
01:D2D1   8   8   LDA #$04
01:D2D3   8   8   STA $01           ; Select item retirement, also used by the no-HP branch.
01:D2D5   8   8   RTS
```

### 01:D2D6

Check the selected resource and arm refill.

```asm
; Source    M   X   Instruction       Interpretation
01:D2D6   8   8   LDA $1FB9,Y
01:D2D9   8   8   AND #$3F          ; Ignore the two high resource flags.
01:D2DB   8   8   CMP #$1C
01:D2DD   8   8   BEQ $01:D2CE      ; Exactly 28 whole units triggers the fallback scan.
01:D2DF   8   8   LDA #$02
01:D2E1   8   8   STA $03           ; Enter paced refill.
01:D2E3   8   8   LDA #$01
01:D2E5   8   8   STA $1F25         ; Set the shared phase gates through $1F2B.
01:D2E8   8   8   STA $1F26
01:D2EB   8   8   STA $1F27
01:D2EE   8   8   STA $1F28
01:D2F1   8   8   STA $1F29
01:D2F4   8   8   STA $1F2A
01:D2F7   8   8   STA $1F2B
01:D2FA   8   8   STA $09E6
01:D2FD   8   8   LDA #$7F
01:D2FF   8   8   STA $1F4F
01:D302   8   8   LDA #$80
01:D304   8   8   TSB $00           ; Keep this item eligible in the restricted slot pass.
01:D306   8   8   LDA #$04
01:D308   8   8   STA $26           ; Set the first delay to four updates.
01:D30A   8   8   JSL $08DC64
01:D30E   8   8   RTS
```

### 01:D30F

Apply one selected-weapon increment.

```asm
; Source    M   X   Instruction       Interpretation
01:D30F   8   8   LDA $09FF
01:D312   8   8   AND #$7F
01:D314   8   8   BEQ $01:D357      ; Stop if the player loses all HP.
01:D316   8   8   DEC $26
01:D318   8   8   BNE $01:D35B      ; Wait for the item countdown to reach zero.
01:D31A   8   8   LDA #$04
01:D31C   8   8   STA $26           ; Reload four before processing a unit.
01:D31E   8   8   LDY $0A0B
01:D321   8   8   REP #$21
01:D323  16   8   LDA $1FB8,Y       ; Read the selected packed resource word.
01:D326  16   8   AND #$3FFF
01:D329  16   8   ADC #$0100        ; Add one unit in 8.8 representation.
01:D32C  16   8   CMP #$1C00
01:D32F  16   8   BCC $01:D345      ; Below 28 units retain the fractional byte.
01:D331  16   8   LDA $27
01:D333  16   8   AND #$00FF
01:D336  16   8   DEC A
01:D337  16   8   BEQ $01:D33E
01:D339  16   8   STA $27
01:D33B  16   8   JSR $D397         ; Offer remaining whole units to the fallback scan when capped.
01:D33E  16   8   LDX #$04
01:D340  16   8   STX $03           ; Mark the refill phase complete at the cap.
01:D342  16   8   LDA #$1C00
01:D345  16   8   ORA #$C000
01:D348  16   8   STA $1FB8,Y       ; Write the resource with both high flags set.
01:D34B  16   8   SEP #$20          ; Return to byte A.
```

### 01:D353

Count down the award.

```asm
; Source    M   X   Instruction       Interpretation
01:D353   8   8   DEC $27
01:D355   8   8   BNE $01:D35B      ; A positive remainder leaves the current phase in place.
01:D357   8   8   LDA #$04
01:D359   8   8   STA $03           ; When exhausted, switch to cleanup.
01:D35B   8   8   RTS
```

### 01:D397

Distribute unused energy across owned weapons.

```asm
; Source    M   X   Instruction       Interpretation
01:D397   8   8   PHP               ; Save status. The direct fallback enters with A8 and the spill path enters with A16.
01:D398   8   8   REP #$20
01:D39A  16   8   STZ $0002
01:D39D  16   8   LDA $27
01:D39F  16   8   AND #$00FF
01:D3A2  16   8   XBA               ; Convert the remaining byte to whole 8.8 units.
01:D3A3  16   8   STA $0000
01:D3A6  16   8   LDX #$02          ; Start at weapon offset 2.
01:D3A8  16   8   LDA $1FB8,X
01:D3AB  16   8   BIT #$4000
01:D3AE  16   8   BEQ $01:D3E0      ; Bit 14 clear skips an unowned weapon.
01:D3B0  16   8   AND #$3FFF
01:D3B3  16   8   CMP #$1C00
01:D3B6  16   8   BCS $01:D3E0      ; Skip a full resource.
01:D3B8  16   8   ADC $0000         ; The preceding comparison supplies clear carry.
01:D3BB  16   8   CMP #$1C00
01:D3BE  16   8   BCC $01:D3E8      ; A sub-cap result can be written without continuing.
01:D3C0  16   8   SBC #$1C00
01:D3C3  16   8   STA $0000         ; Save any excess above 28 units.
01:D3C6  16   8   BEQ $01:D3CB
01:D3C8  16   8   INC $0002
01:D3CB  16   8   LDA #$1C00
01:D3CE  16   8   ORA #$C000
01:D3D1  16   8   STA $1FB8,X       ; Commit the packed resource.
01:D3D4  16   8   LDA #$0016
01:D3D7  16   8   JSL $008549
01:D3DB  16   8   LDA $0002
01:D3DE  16   8   BEQ $01:D3E6      ; End if the carryover indicator is zero.
01:D3E0  16   8   INX
01:D3E1  16   8   INX
01:D3E2  16   8   CPX #$12
01:D3E4  16   8   BNE $01:D3A8      ; Advance by two through offset $10 inclusive.
01:D3E6  16   8   PLP               ; Restore the original caller width.
```

### 01:D3E7

Return from the byte-entry fallback.

```asm
; Source    M   X   Instruction       Interpretation
01:D3E7   8   8   RTS               ; The caller entered via $D2CE here. The spill path restores A16.
```

### 01:D3E8

Complete an uncapped award.

```asm
; Source    M   X   Instruction       Interpretation
01:D3E8  16   8   STZ $0002         ; Clear the spill indicator.
01:D3EB  16   8   BRA $01:D3CE      ; Rejoin the packed resource write.
```

### 00:DB1C

Search eight projectile records.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; A zero leading word reaches the same success exit as the item pool.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Stride 64 bytes.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Stop before $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; A=1 returns failure to the retry step.
00:DB35   8  16   RTL
```

### 08:D79A

Normalize the receiver HP.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Use 16-bit indexes and preserve byte A.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F          ; Strip the upper HP flag.
08:D7A0   8  16   STA $27           ; The protected body now holds 127.
```

### 01:D35C

End the paced refill.

```asm
; Source    M   X   Instruction       Interpretation
01:D35C   8   8   STZ $1F25         ; Release the per-pool gates through $1F2B.
01:D35F   8   8   STZ $1F26
01:D362   8   8   STZ $1F27
01:D365   8   8   STZ $1F28
01:D368   8   8   STZ $1F29
01:D36B   8   8   STZ $1F2A
01:D36E   8   8   STZ $1F2B
01:D371   8   8   STZ $1F4F         ; Clear the shared control flag.
01:D374   8   8   LDA #$04
01:D376   8   8   STA $01           ; Select retirement.
01:D378   8   8   LDA #$80
01:D37A   8   8   TRB $00           ; Drop the restricted-pass bit.
01:D37C   8   8   JSL $08DC9C
01:D380   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X2-GarakutaRobot.md`
- `docs/enemies/native/garakuta-robot-source.json`
- `docs/enemies/native/garakuta-robot-validation.md`
- `docs/enemies/native/captures/garakuta-combat.csv`
- `docs/levels/native-level-animation.md`
- `XSharp.Enemies.X2/Enemies/Functional/GarakutaRobot.cs`
- `XSharp.Enemies.X2/Enemies/Functional/GarakutaRobotMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/GarakutaRobotControl.cs`
- `XSharp.Enemies.X2/Enemies/Functional/GarakutaPiece.cs`
- `XSharp.Enemies.X2/Enemies/Functional/GarakutaPieceMotion.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp/Engine/RNG.cs`
- `XSharp.Tests/GarakutaRobotMotionTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/10.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`

## Open questions

- GarakutaRobot.OnBreak delegates the terminal break. ContentEnemy.OnSpawn sets small health, small ammo and nothing weights of 5, 5 and 90. The inherited Enemy.DropItems reads the current 16-bit RNG.Value. The native selector advances once and uses the returned low byte, with no health branch and a large weapon-energy outcome. No implementation was changed.
- The supplied combat CSV shows body slot $0D18 entering step 4 with 127 HP at frame 17182. Both children enter mode 4 at 17217 while the body is still protected in step 6. The rebuild follows at 17218. The final captured body row shows layer 3 at 17363. These rows do not identify a successful pickup or measure the random distribution.
- A hit breaking layer 1 after the first successful allocation can leave index 1 and step 2 intact. If that happens, the next success computes subtype 3 after subtype 0. GarakutaRobotMotion also preserves these fields. The capture shows an ordinary 2,3 pair. A mixed pair under slot contention remains a conditional case for a regression.
- The piece's X miss at $07:E5AD skips SEP and reaches $07:E5C4 with M16, while the Y-test path reaches the same call with M8. Only the Y-test entry width is listed at that call. Full contact behavior across both widths, live culling and managed slot scheduling are unverified.
