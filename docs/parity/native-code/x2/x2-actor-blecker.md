# X2 — Blecker side contact and delayed projectile targeting

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. Stage 05 has eight type 3 ID $37 records, all parameter zero. The stage pointer at $29:D3DB selects $29:E59E. Native indices 10, 13, 19, 23, 27, 28, 103 and 104 match $29:E5E9, E601, E62E, E64C, E66B, E673, E8A4 and E8AC and the packaged original_object rows. The suspended platform first resolves ordinary contact, then probes a wider box to publish wall-kick side flags. That second probe can succeed without the first. The player update and the eight-slot projectile pass both precede the body under the normal scheduler. Shot allocation records integer muzzle position without computing direction. The next admitted shot initialization reads the then-current player position. It does not integrate position or consult the parent. Static evidence only. The retained contact gate matters on a reused shot slot. Given a prior $00:DB67 clear and no external writes, its first moving visit skips contact before it can set +$0E through submission.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy direct page $0D18 to $10D7, stride $40 | +$01 | 1 | Even byte offset into $03:A650. Zero initializes, two updates, four removes after break and six releases the placement before removal. | `03:A64B`, `03:A681`, `03:A6BD` |
| Enemy direct page $0D18 to $10D7, stride $40 | +$02 | 1 | Active phase. Zero suspended or launching, two falling or opening and four firing. Reread after the phase routine for receiver admission. | `03:A683`, `03:A690`, `03:A695`, `03:A6FE`, `03:A73D` |
| Enemy direct page $0D18 to $10D7, stride $40 | +$03 | 1 | Phase-local state. A nonzero byte means release pending during suspension, opening during fall and countdown in the firing loop. | `03:A6C6`, `03:A6E8`, `03:A700`, `03:A703`, `03:A72A`, `03:A73F`, `03:A750`, `03:A75D`, `03:A79D` |
| Enemy direct page $0D18 to $10D7, stride $40 | +$0C | 2 | Stream marker pointer in bank $7E, conditionally cleared by the distance exit. The destroyed route bypasses marker release. | `03:A7A0`, `03:A7A4` |
| Enemy direct page $0D18 to $10D7, stride $40 | +$1C | 2 | Signed upward-positive 8.8 speed. Launch writes $0200 and the first downward acceleration subtracts $0040 before movement. | `03:A6F2`, `03:A707` |
| Enemy direct page $0D18 to $10D7, stride $40 | +$20 | 2 | Data-bank descriptor pointer. $D022 is centered with radii 16,16. Impact changes to $D02C, center offset (0,2) and radii 15,14. The suspended side test temporarily installs $D036 with radii 24,16. | `03:A675`, `03:A720`, `03:A834`, `03:A854` |
| Enemy direct page $0D18 to $10D7, stride $40 | +$22 | 4 | Two consecutive little-endian previous positions, integer X and Y, consumed only on the support carry route here. | `00:D215`, `00:D219`, `08:CD34`, `08:CD40` |
| Enemy direct page $0D18 to $10D7, stride $40 | +$26 | 2 | Separate byte fields. Contact damage at +$26 starts at two. Health at +$27 starts at decimal 18. | `03:A662`, `03:A666` |
| Enemy direct page $0D18 to $10D7, stride $40 | +$2C | 1 | Platform flags, distinct from player +$2C. Bit seven suppresses the alternate underside path. Top support sets the low bit to admit carry. | `03:A6D0`, `03:A6D9`, `08:CCE7`, `08:CD00` |
| Enemy direct page $0D18 to $10D7, stride $40 | +$33 | 1 | Initial attribute byte merged into +$11 on each active in-range dispatch. The child uses the same offset for a different purpose. | `03:A65E`, `03:A68C`, `03:A68E` |
| Enemy direct page $0D18 to $10D7, stride $40 | +$34 | 1 | Firing tier from zero to three, raised on each firing visit with a nonzero shared alarm, including the latch visit. | `03:A66E`, `03:A747`, `03:A74E`, `03:A754` |
| Enemy direct page $0D18 to $10D7, stride $40 | +$35 | 1 | Remaining firing countdown, decremented only on visits after the reload latch. | `03:A759`, `03:A764` |
| Low WRAM | $0A04 | 1 | Player +$2C contact flags. The ordinary solver ORs side, floor or ceiling bits. The wider probe sets $80 and resolves $40 by the relative side. The player falling and active kick paths at $08:98EE and $08:9B35 can consume these high bits on a fresh Jump before the loop clears the byte. | `00:CEA4`, `00:CEA8`, `08:CCD7`, `08:CD29`, `03:A841`, `03:A846`, `03:A850` |
| Low WRAM | $0000 | 2 | On a successful overlap this is signed horizontal depth, including one at the exact edge. Its sign determines the $40 flag. The component scaler separately reuses this word as scratch. | `03:A849`, `08:CCC3`, `03:A817`, `03:A828` |
| Low WRAM | $1F57 | 1 | Shared room alarm from the spotlight. Any nonzero value latches release or advances firing cadence. No direct test during fall or opening. | `03:A6E3`, `03:A742` |
| ROM data bank $06 | $D040 | 4 | Four consecutive unsigned byte reload delays. The active path initializes or increments the index before the read. | `03:A749`, `03:A754`, `03:A756` |
| ROM data bank $06 | $F324 | 128 | 32 four-byte records. Each is a little-endian signed X and upward Y word. The index is four times the direction. The consumer adds an arithmetic half to each word. | `03:A7BE`, `03:A7BF`, `03:A7C3`, `03:A7CB`, `03:A828` |
| Projectile direct page $1318 to $1517, stride $40 | +$00 | 2 | Two bytes required to be zero for allocation. Activation occupies the low byte. The high byte selects first initialization versus subsequent movement. | `00:DB21`, `03:A774`, `03:A7A8`, `03:A7EA`, `00:DB69` |
| Projectile direct page $1318 to $1517, stride $40 | +$05 | 2 | Integer X word from the body. The muzzle write does not set the fractional byte at +$04. | `03:A78F` |
| Projectile direct page $1318 to $1517, stride $40 | +$08 | 2 | Integer Y word from the body minus 20. The fractional byte at +$07 is outside the store. | `03:A795`, `03:A798` |
| Projectile direct page $1318 to $1517, stride $40 | +$0A | 1 | Class $1B selects offset $36 in the $00:FA37 table. No direct link to the parent is installed by this allocation path. | `03:A779`, `00:D1BA` |
| Projectile direct page $1318 to $1517, stride $40 | +$1A | 4 | Signed horizontal and upward vertical velocity words in subpixels per update, computed once on the first projectile dispatch. | `03:A7C9`, `03:A7D1`, `03:A7FB` |
| Projectile direct page $1318 to $1517, stride $40 | +$20 | 2 | $D03B selects centered contact radii of six in both axes. | `03:A7D6` |
| Projectile direct page $1318 to $1517, stride $40 | +$33 | 1 | Lifetime begins at $2D. Decrement to zero terminates before movement. Only remaining values below $14 use the display parity gate. | `03:A7B2`, `03:A7F3`, `03:A7F5`, `03:A805`, `03:A80D` |
| Projectile direct page $1318 to $1517, stride $40 | +$0E | 1 | A slot cleared by the dedicated shot cleanup has zero here. The contact helper tests this byte before the draw attempt. Normal submission inside its window writes $81. The next class dispatch clears only bit seven. A parity skip can leave the low bit set, so a suppressed draw does not by itself suppress contact. | `00:DB6D`, `00:D1B8`, `08:D75A`, `00:D87B`, `00:D882`, `03:A80D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CED5` | `5A D1` | `00` | `00:D15A` | `00:CED4` | Normal eight-slot shot update. |
| `00:CEEF` | `C1 D1` | `00` | `00:D1C1` | `00:CEEE` | Normal fifteen-slot enemy update. |
| `00:FBFC` | `6D FD` | `00` | `00:FD6D` | `00:D225` | ID $37 dispatch word in bank $00 at $FB8E + $6E. |
| `00:FD6E` | `4B A6 03` | encoded | `03:A64B` | `00:FD6D` | Long call from the type 3 ID $37 veneer. |
| `03:A650` | `58 A6` | `03` | `03:A658` | `03:A64D` | Initialize for the corresponding even state. |
| `03:A652` | `86 A6` | `03` | `03:A686` | `03:A64D` | Update for the corresponding even state. |
| `03:A654` | `A0 A7` | `03` | `03:A7A0` | `03:A64D` | Destroyed cleanup for the corresponding even state. |
| `03:A656` | `A4 A7` | `03` | `03:A7A4` | `03:A64D` | Distance cleanup for the corresponding even state. |
| `03:A659` | `22 DA 00` | encoded | `00:DA22` | `03:A658` | Shared event setup before Blecker overrides its receiver and HP. |
| `03:A687` | `13 D8 00` | encoded | `00:D813` | `03:A686` | Resident range check, wider than the display check. |
| `03:A69A` | `52 D7 08` | encoded | `08:D752` | `03:A699` | Shared player contact pass. |
| `03:A69E` | `9A D7 08` | encoded | `08:D79A` | `03:A69D` | Shared weapon receiver pass. |
| `03:A6C0` | `C6 A6` | `03` | `03:A6C6` | `03:A692` | Suspended platform or launch. The raw phase is a byte offset. |
| `03:A6C2` | `03 A7` | `03` | `03:A703` | `03:A692` | Falling or opening. The raw phase is a byte offset. |
| `03:A6C4` | `42 A7` | `03` | `03:A742` | `03:A692` | Reload and fire. The raw phase is a byte offset. |
| `03:A7A1` | `5C DB 00` | encoded | `00:DB5C` | `03:A7A0` | Destroy without releasing the placement latch. |
| `03:A7A5` | `4B DB 00` | encoded | `00:DB4B` | `03:A7A4` | Release placement ownership on distance removal. |
| `03:A6D3` | `7F CC 08` | encoded | `08:CC7F` | `03:A6D2` | Ordinary platform contact and player correction. |
| `03:A6D7` | `2C A8` | `03` | `03:A82C` | `03:A6D6` | Blecker-only side probe after platform correction. |
| `03:A6E0` | `2E CD 08` | encoded | `08:CD2E` | `03:A6DF` | Conditional carry by the body position delta. |
| `03:A708` | `8D D9 00` | encoded | `00:D98D` | `03:A707` | Subtract vertical acceleration and integrate position. |
| `03:A70C` | `5E CD 08` | encoded | `08:CD5E` | `03:A70B` | Terrain pass with the pre-impact descriptor. |
| `03:A76F` | `1C DB 00` | encoded | `00:DB1C` | `03:A76E` | First-free word search across the eight projectile records. |
| `03:A83A` | `65 D8 08` | encoded | `08:D865` | `03:A839` | Temporary centered 24 by 16 half-extent test against the player after any ordinary pushout. |
| `00:FA6D` | `1F FB` | `00` | `00:FB1F` | `00:D1BE` | Shot word at $FA37 + $36 selects its own veneer. |
| `00:FB20` | `A8 A7 03` | encoded | `03:A7A8` | `00:FB1F` | Shot $1B enters independently of the actor. |
| `03:A7BB` | `6A DD 08` | encoded | `08:DD6A` | `03:A7BA` | The shot reads player coordinates during its own first dispatch. |
| `03:A7C7` | `17 A8` | `03` | `03:A817` | `03:A7C6` | Word scaling for horizontal speed. |
| `03:A7CF` | `17 A8` | `03` | `03:A817` | `03:A7CE` | Word scaling for upward-positive vertical speed. |
| `03:A814` | `67 DB 00` | encoded | `00:DB67` | `03:A813` | The shot has independent cleanup on range failure or countdown expiry. |
| `03:A800` | `52 D7 08` | encoded | `08:D752` | `03:A7FF` | Player contact precedes the current visibility decision. |
| `03:A810` | `59 D8 00` | encoded | `00:D859` | `03:A80F` | Attempt submission unless suppressed by the late parity check. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CE9F

Player and transient contact ordering.

```asm
; Source    M   X   Instruction       Interpretation
00:CE9F   8   8   LDX $1F24         ; This part of the ordinary loop runs in byte mode.
00:CEA2   8   8   BNE $00:CEA8      ; A nonzero gate skips the player call but still reaches the clear.
00:CEA4   8   8   JSL $089428       ; The player can consume contacts from the previous actor pass.
00:CEA8   8   8   STZ $0A04         ; Clear $0A04 before later platforms write new bits.
```

### 00:CECA

Normal projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CECA   8   8   LDA $1F26
00:CECD   8   8   BEQ $00:CED4      ; With $1F26 zero take the normal pass at $CED4. Otherwise a restricted scan runs.
```

### 00:CED4

Dispatch the shot pool before enemies.

```asm
; Source    M   X   Instruction       Interpretation
00:CED4   8   8   JSR $D15A         ; $D15A scans $1318 up to but excluding $1518 in $40-byte steps. SEP #$30 at $D160 precedes slot control.
```

### 00:CEE4

Choose ordinary or restricted enemy updates.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE4   8   8   LDA $1F27
00:CEE7   8   8   BEQ $00:CEEE      ; With $1F27 zero reach the ordinary enemy scan.
```

### 00:CEEE

Ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; $D1C1 scans $0D18 to $10D7 in $40-byte slots. Each slot is entered with byte widths. The shot pass has already run.
```

### 00:D211

Body event dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Snapshot integer X for possible platform carry.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Snapshot integer Y.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear the high bit of +$0E.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Double the event ID for the word table. ID $37 uses offset $6E.
```

### 00:FD6D

Body veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FD6D   8   8   JSL $03A64B       ; Call the body with D at the enemy slot and byte registers.
00:FD71   8   8   RTS               ; Return to the pool. The long retirement path can return with X16, which does not affect RTS.
```

### 03:A64B

Body state selection.

```asm
; Source    M   X   Instruction       Interpretation
03:A64B   8   8   LDX $01
03:A64D   8   8   JMP ($A650,X)     ; The direct-page state is already a byte offset into four words.
```

### 03:A658

Initialize the body and defer platform work to the next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:A658   8   8   JSL $00DA22       ; Generic setup assigns receiver row 3 and reads the ID pair at DB:$A3B9 for $37. With DB=$06 the sheet index is $53.
03:A65C   8   8   LDA $11
03:A65E   8   8   STA $33           ; Save the initial attribute byte.
03:A660   8   8   LDA #$12
03:A662   8   8   STA $27           ; Initialize HP to decimal 18.
03:A664   8   8   LDA #$02
03:A666   8   8   STA $26           ; Store contact damage two.
03:A668   8   8   LDA #$04
03:A66A   8   8   STA $12           ; Draw list selector four.
03:A66C   8   8   STZ $2F
03:A66E   8   8   STZ $34           ; Clear the reload tier.
03:A670   8   8   REP #$20
03:A672  16   8   LDA #$D022
03:A675  16   8   STA $20           ; Install $D022 for ordinary suspended contact and falling terrain probes.
03:A677  16   8   SEP #$20
03:A679   8   8   LDA #$00
03:A67B   8   8   JSL $08C690       ; Initialize script zero. The shared script helper restores status.
03:A67F   8   8   LDA #$02
03:A681   8   8   STA $01           ; Select active state.
03:A683   8   8   STZ $02           ; Begin at suspended phase zero.
03:A685   8   8   RTL
```

### 03:A686

Active update and post-action receiver gates.

```asm
; Source    M   X   Instruction       Interpretation
03:A686   8   8   JSL $00D813       ; Unsigned camera checks accept X offsets -64 through 319 and Y offsets -64 through 287 in ordinary coordinates.
03:A68A   8   8   BCS $03:A6AD      ; Outside the resident range, select state six before platform or alarm work.
03:A68C   8   8   LDA $33
03:A68E   8   8   TSB $11           ; Merge saved attribute bits.
03:A690   8   8   LDX $02
03:A692   8   8   JSR ($A6C0,X)     ; Dispatch the current phase through three words.
03:A695   8   8   LDA $02           ; Reread the phase after its handler. This matters when release sets phase two.
03:A697   8   8   BEQ $03:A6A9      ; Only a still-suspended phase bypasses both receiver passes.
03:A699   8   8   JSL $08D752       ; Check player contact, including on the launch visit.
03:A69D   8   8   JSL $08D79A       ; Check candidate player weapons.
03:A6A1   8   8   BEQ $03:A6A9      ; A zero result retains the normal draw path.
03:A6A3   8   8   BMI $03:A6B1      ; A negative result takes the break path.
03:A6A5   8   8   LDA #$0E
03:A6A7   8   8   TRB $11           ; For a positive result clear attribute bits $0E.
03:A6A9   8   8   JML $00D859       ; Tail-call the shared visibility and submission helper.
```

### 03:A6AD

Schedule removal on range failure.

```asm
; Source    M   X   Instruction       Interpretation
03:A6AD   8   8   LDA #$06
03:A6AF   8   8   BRA $03:A6BD      ; Choose $06 and jump to the common state store. Actual slot disposal occurs on a later dispatch.
```

### 03:A6B1

Break and schedule cleanup.

```asm
; Source    M   X   Instruction       Interpretation
03:A6B1   8   8   JSL $08E0F0       ; Invoke the common break-effect helper.
03:A6B5   8   8   LDA #$04
03:A6B7   8   8   JSL $08DFF5       ; Use category four for the shared drop selector.
03:A6BB   8   8   LDA #$04
03:A6BD   8   8   STA $01           ; Store state $04 after a break or $06 after range failure.
03:A6BF   8   8   RTL
```

### 03:A7A0

Destroyed state.

```asm
; Source    M   X   Instruction       Interpretation
03:A7A0   8   8   JML $00DB5C       ; Enter cleanup after the marker-release logic. The source marker stays consumed.
```

### 03:A7A4

Outside the resident range.

```asm
; Source    M   X   Instruction       Interpretation
03:A7A4   8   8   JML $00DB4B       ; Clear the nonzero +$0C stream marker in bank $7E before shared slot cleanup, permitting re-admission.
```

### 03:A6C6

Resolve support and the independent side probe before sampling the alarm.

```asm
; Source    M   X   Instruction       Interpretation
03:A6C6   8   8   LDA $03
03:A6C8   8   8   BNE $03:A6EB      ; Nonzero substate jumps directly to launch, even if the alarm has since cleared.
03:A6CA   8   8   JSL $08C673       ; Advance the suspended script.
03:A6CE   8   8   LDA #$80
03:A6D0   8   8   STA $2C           ; Seed body +$2C with $80 before platform resolution.
03:A6D2   8   8   JSL $08CC7F       ; Resolve player contact against the ordinary 16-by-16 half extents first.
03:A6D6   8   8   JSR $A82C         ; Probe the player again using wider half extents, even if the first helper returned early.
03:A6D9   8   8   LDA $2C
03:A6DB   8   8   AND #$7F
03:A6DD   8   8   BEQ $03:A6E3      ; Only low seven body flag bits admit the carry helper.
03:A6DF   8   8   JSL $08CD2E       ; Add body integer deltas since the pre-dispatch snapshot to player position.
03:A6E3   8   8   LDA $1F57         ; Read the room byte set by the spotlight after both contact operations.
03:A6E6   8   8   BEQ $03:A6EA      ; Zero remains suspended.
03:A6E8   8   8   INC $03           ; Latch release by incrementing the substate. The outer phase is still zero for this update.
03:A6EA   8   8   RTS
```

### 03:A6EB

Prepare the launch without displacement.

```asm
; Source    M   X   Instruction       Interpretation
03:A6EB   8   8   REP #$20
03:A6ED  16   8   STZ $1A           ; Zero horizontal velocity.
03:A6EF  16   8   LDA #$0200
03:A6F2  16   8   STA $1C           ; Set upward velocity to 512 subpixels per update.
03:A6F4  16   8   SEP #$20
03:A6F6   8   8   STZ $1F           ; Zero the horizontal decrement.
03:A6F8   8   8   LDA #$40
03:A6FA   8   8   STA $1E           ; Vertical decrement is 64 subpixels per update.
03:A6FC   8   8   LDA #$02
03:A6FE   8   8   STA $02           ; Phase two now enables the outer receiver checks.
03:A700   8   8   STZ $03           ; Start with movement substate zero.
03:A702   8   8   RTS
```

### 03:A703

Move until bottom contact.

```asm
; Source    M   X   Instruction       Interpretation
03:A703   8   8   LDA $03
03:A705   8   8   BNE $03:A72D      ; Nonzero substate runs only the opening script.
03:A707   8   8   JSL $00D98D       ; Subtract acceleration before moving. The first upward step is 448 subpixels.
03:A70B   8   8   JSL $08CD5E       ; Resolve terrain and refresh contact bits.
03:A70F   8   8   LDA $2B
03:A711   8   8   BIT #$04
03:A713   8   8   BEQ $03:A72C      ; Without bit four return to the outer receiver passes.
03:A715   8   8   LDA #$33
03:A717   8   8   JSL $00851E       ; Issue the impact request before changing the receiver.
03:A71B   8   8   REP #$20
03:A71D  16   8   LDA #$D02C
03:A720  16   8   STA $20           ; Install the offset $D02C receiver before this update checks the player and weapons.
03:A722  16   8   SEP #$20
03:A724   8   8   LDA #$01
03:A726   8   8   JSL $08C690       ; Start script one.
03:A72A   8   8   INC $03           ; Enter the opening substate.
03:A72C   8   8   RTS
```

### 03:A72D

Change from opening to firing.

```asm
; Source    M   X   Instruction       Interpretation
03:A72D   8   8   JSL $08C673       ; Advance the opening script before reading the marker.
03:A731   8   8   LDA $0F
03:A733   8   8   BPL $03:A741      ; Wait while bit seven is clear.
03:A735   8   8   LDA #$02
03:A737   8   8   JSL $08C690       ; Immediately initialize script two on the marker.
03:A73B   8   8   LDA #$04
03:A73D   8   8   STA $02           ; Phase four selects firing next visit.
03:A73F   8   8   STZ $03           ; Reload is pending.
03:A741   8   8   RTS
```

### 03:A742

Increase the cadence before latching a reload.

```asm
; Source    M   X   Instruction       Interpretation
03:A742   8   8   LDA $1F57
03:A745   8   8   BEQ $03:A750      ; Alarm clear leaves the tier unchanged.
03:A747   8   8   LDA $34
03:A749   8   8   CMP #$03
03:A74B   8   8   BEQ $03:A750      ; Equality with three caps normally initialized tiers.
03:A74D   8   8   INC A
03:A74E   8   8   STA $34           ; Raise the tier even on a countdown visit.
03:A750   8   8   LDA $03
03:A752   8   8   BNE $03:A760      ; An active reload keeps its stored duration.
03:A754   8   8   LDX $34
03:A756   8   8   LDA $D040,X       ; Read unsigned byte table $06:D040 indexed by tier zero to three.
03:A759   8   8   STA $35           ; Latch 60, 50, 40 or 30.
03:A75B   8   8   LDA #$02
03:A75D   8   8   STA $03           ; Set substate two and return without decrement or animation advance.
03:A75F   8   8   RTS
```

### 03:A760

On expiry request a shot before testing capacity.

```asm
; Source    M   X   Instruction       Interpretation
03:A760   8   8   JSL $08C673       ; Advance the firing script only on countdown visits.
03:A764   8   8   DEC $35
03:A766   8   8   BNE $03:A79F      ; Nonzero timer returns immediately.
03:A768   8   8   LDA #$7C
03:A76A   8   8   JSL $00851E       ; The request precedes allocation and therefore also occurs when the pool is full.
03:A76E   8   8   JSL $00DB1C       ; Allocator returns A8, X16. A free record has Z set.
```

### 03:A772

Construct a projectile record without a parent reference.

```asm
; Source    M   X   Instruction       Interpretation
03:A772   8  16   BNE $03:A79B      ; Allocation failure skips every record write but still resets the reload substate.
03:A774   8  16   INC $0000,X       ; Activate the record at X.
03:A777   8  16   LDA #$1B
03:A779   8  16   STA $000A,X       ; Write shot class $1B.
03:A77C   8  16   LDA $18
03:A77E   8  16   STA $0018,X       ; Copy the parent field +$18.
03:A781   8  16   LDA $16
03:A783   8  16   STA $0016,X       ; Copy the sheet selector.
03:A786   8  16   LDA $11
03:A788   8  16   STA $0011,X       ; Copy the current attributes.
03:A78B   8  16   REP #$20
03:A78D  16  16   LDA $05
03:A78F  16  16   STA $0005,X       ; Write only integer X. No assignment to child +$04 is made here.
03:A792  16  16   LDA $08
03:A794  16  16   SEC
03:A795  16  16   SBC #$0014
03:A798  16  16   STA $0008,X       ; Write integer Y minus 20. Child +$07, direction and any owner pointer are not written.
```

### 03:A79B

Return to the reload state on either outcome.

```asm
; Source    M   X   Instruction       Interpretation
03:A79B  16  16   SEP #$30          ; Success arrives with A16 and X16. Failure arrives with A8 and X16. Both resume with byte registers.
03:A79D   8   8   STZ $03           ; Clear the substate, so the next visit latches a fresh delay.
03:A79F   8   8   RTS               ; Active nonzero countdown also returns here directly.
```

### 03:A82C

Temporarily widen the suspended side detector.

```asm
; Source    M   X   Instruction       Interpretation
03:A82C   8   8   REP #$10          ; Widen X and Y, retaining byte A.
03:A82E   8  16   LDX $20
03:A830   8  16   PHX               ; Save the original descriptor word on the stack.
03:A831   8  16   LDX #$D036
03:A834   8  16   STX $20           ; Use $D036 with zero center offsets and half extents 24 by 16. This adds eight pixels per horizontal side.
03:A836   8  16   LDX #$09D8        ; Select the player slot.
03:A839   8  16   JSL $08D865       ; Compare adjusted centers, with inclusive extent tests. The helper restores X16 and returns byte A.
03:A83D   8  16   BCC $03:A853      ; A miss goes straight to descriptor restoration and leaves player flags alone.
03:A83F   8  16   LDA #$80
03:A841   8  16   TSB $0A04         ; Set player +$2C bit seven, preserving other contacts.
03:A844   8  16   LDA #$40
03:A846   8  16   TSB $0A04         ; Initially set bit six as well.
03:A849   8  16   LDY $0000         ; LDY reads a signed word from absolute scratch $0000. The overlap helper returns positive depth if the receiver center is left of the player center, negative otherwise.
03:A84C   8  16   BPL $03:A853      ; A nonnegative overlap keeps $40. The inclusive plus-one depth rule also makes exact edge touches nonzero.
03:A84E   8  16   LDA #$40
03:A850   8  16   TRB $0A04         ; If the receiver is aligned with or right of the player, clear $40. Equal centers take this branch.
03:A853   8  16   PLX
03:A854   8  16   STX $20           ; Restore the saved descriptor on both outcomes.
03:A856   8  16   SEP #$10          ; Return with byte indices.
03:A858   8   8   RTS
```

### 08:CC7F

Ordinary support test with player eligibility gates.

```asm
; Source    M   X   Instruction       Interpretation
08:CC7F   8   8   PHP               ; Save caller status.
08:CC80   8   8   SEP #$20
08:CC82   8   8   REP #$10
08:CC84   8  16   BIT $0CD8
08:CC87   8  16   BVS $08:CC9E      ; Bit six of $0CD8 skips this first test.
08:CC89   8  16   LDA $0A3C
08:CC8C   8  16   BNE $08:CC9E      ; Nonzero $0A3C also skips it.
08:CC8E   8  16   LDA $09FF
08:CC91   8  16   AND #$7F
08:CC93   8  16   BEQ $08:CC9E      ; Require a nonzero low seven bits of player +$27.
08:CC95   8  16   LDX #$09D8
08:CC98   8  16   JSL $08D865       ; Test the ordinary descriptor currently at +$20 against the player.
08:CC9C   8  16   BCS $08:CCA0      ; Carry set enters the solver. A miss restores the caller status here.
08:CC9E   8  16   PLP               ; These early returns still reach the separate Blecker probe in the caller.
```

### 08:CC9F

Ordinary contact early return.

```asm
; Source    M   X   Instruction       Interpretation
08:CC9F   8   8   RTL               ; The sender regains byte registers.
```

### 08:CCA0

Choose a shallow vertical overlap or a horizontal correction.

```asm
; Source    M   X   Instruction       Interpretation
08:CCA0   8  16   REP #$20
08:CCA2  16  16   LDA $09DD
08:CCA5  16  16   SEC
08:CCA6  16  16   SBC $09FA         ; Form player integer X minus previous X and retain it in scratch.
08:CCA9  16  16   STA $0008
08:CCAC  16  16   LDA $0006
08:CCAF  16  16   CMP #$0008
08:CCB2  16  16   BCC $08:CCDC      ; An unsigned vertical depth below eight uses the vertical path. The comparison is against a literal, not the horizontal depth.
08:CCB4  16  16   LDX #$0002        ; Default to player side bit $02.
08:CCB7  16  16   LDA $0004
08:CCBA  16  16   CMP #$0008
08:CCBD  16  16   BCC $08:CCC2      ; Use horizontal depth directly below eight, otherwise replace with seven.
08:CCBF  16  16   LDA #$0007
08:CCC2  16  16   DEC A             ; Subtract one. Ordinary side correction therefore ranges from zero through six pixels.
08:CCC3  16  16   LDY $0000
08:CCC6  16  16   BPL $08:CCCF      ; A positive signed depth moves the player right.
08:CCC8  16  16   LDX #$0001        ; The other side uses bit $01 and negates the correction.
08:CCCB  16  16   EOR #$FFFF
08:CCCE  16  16   INC A
08:CCCF  16  16   CLC
08:CCD0  16  16   ADC $09DD
08:CCD3  16  16   STA $09DD         ; Write corrected player integer X before Blecker performs the wider test.
08:CCD6  16  16   TXA
08:CCD7  16  16   TSB $0A04         ; Merge the selected low side bit into player contacts.
08:CCDA  16  16   BRA $08:CD2C      ; Return through the status restore.
```

### 08:CCDC

Resolve the top surface.

```asm
; Source    M   X   Instruction       Interpretation
08:CCDC  16  16   LDX #$0008
08:CCDF  16  16   LDY $0002
08:CCE2  16  16   BPL $08:CCFE      ; Nonnegative signed vertical depth takes the underside branch.
08:CCE4  16  16   LDA #$0001
08:CCE7  16  16   TSB $2C           ; Set bit zero of the body contact word. This enables the later carry call.
08:CCE9  16  16   LDX #$0004        ; Set up player floor bit $04.
08:CCEC  16  16   LDA $0006
08:CCEF  16  16   CMP #$0004
08:CCF2  16  16   BCC $08:CCF7      ; Clamp depth to three before subtracting one.
08:CCF4  16  16   LDA #$0003
08:CCF7  16  16   DEC A             ; Upward correction magnitude ranges from zero through two pixels.
08:CCF8  16  16   EOR #$FFFF
08:CCFB  16  16   INC A
08:CCFC  16  16   BRA $08:CD21      ; Apply the negated result.
```

### 08:CCFE

Underside path with the Blecker body flag set.

```asm
; Source    M   X   Instruction       Interpretation
08:CCFE  16  16   SEP #$20
08:CD00   8  16   LDA $2C
08:CD02   8  16   BMI $08:CD14      ; The suspended handler seeded +$2C with $80. This bypasses the alternate crushing check and jumps to $CD14.
```

### 08:CD14

Apply the vertical correction and restore status.

```asm
; Source    M   X   Instruction       Interpretation
08:CD14   8  16   REP #$20
08:CD16  16  16   LDA $0006
08:CD19  16  16   CMP #$0004
08:CD1C  16  16   BCC $08:CD21      ; The underside adds at most three pixels, with X still $0008.
08:CD1E  16  16   LDA #$0003
08:CD21  16  16   CLC               ; Both top and underside join here with word A.
08:CD22  16  16   ADC $09E0
08:CD25  16  16   STA $09E0         ; Write player integer Y.
08:CD28  16  16   TXA
08:CD29  16  16   TSB $0A04         ; Set the floor or ceiling bit while preserving the other player flags.
08:CD2C  16  16   PLP               ; All completed corrections restore the entry status.
```

### 08:CD2D

Return to the suspended body.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2D   8   8   RTL               ; The call at $03:A6D2 resumes in byte mode.
```

### 08:CD2E

Carry a supported player by the integer body delta.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2E   8   8   PHP
08:CD2F   8   8   REP #$20
08:CD31  16   8   LDA $05
08:CD33  16   8   SEC
08:CD34  16   8   SBC $22           ; Subtract the pre-dispatch body X snapshot.
08:CD36  16   8   CLC
08:CD37  16   8   ADC $09DD
08:CD3A  16   8   STA $09DD         ; Add the delta to player X.
08:CD3D  16   8   LDA $08
08:CD3F  16   8   SEC
08:CD40  16   8   SBC $24           ; Use the same operation on Y.
08:CD42  16   8   CLC
08:CD43  16   8   ADC $09E0
08:CD46  16   8   STA $09E0         ; Stationary suspension contributes no displacement here. Launch bypasses the support path.
08:CD49  16   8   SEP #$20
08:CD4B   8   8   PLP               ; Restore saved P.
```

### 08:CD4C

Carry return.

```asm
; Source    M   X   Instruction       Interpretation
08:CD4C   8   8   RTL               ; Resume before the room alarm read.
```

### 00:DB1C

Eight-slot shot allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30          ; Search using word A and X.
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Both activation and initialization bytes must be zero.
00:DB24  16  16   BEQ $00:DAFF      ; A free word retains X and reaches the Z-set success exit.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by $40 bytes.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Stop before $1518, eight records after $1318.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Exhaustion returns A8 equal to one and leaves X16.
00:DB35   8  16   RTL
```

### 00:DAFF

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set the zero flag and byte accumulator bit without narrowing X.
00:DB01   8  16   RTL
```

### 00:D1AA

Shot class dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D1AA   8   8   REP #$20
00:D1AC  16   8   LDA $05
00:D1AE  16   8   STA $22           ; Save previous X.
00:D1B0  16   8   LDA $08
00:D1B2  16   8   STA $24           ; Save previous Y.
00:D1B4  16   8   SEP #$20
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E           ; Clear bit seven of the submission state.
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Class $1B indexes the bank-local directory by $36 after doubling.
```

### 00:FB1F

Shot veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FB1F   8   8   JSL $03A7A8       ; Long-call the dedicated handler with D pointing at the projectile.
00:FB23   8   8   RTS
```

### 03:A7A8

Initialize the shot at its own first visit.

```asm
; Source    M   X   Instruction       Interpretation
03:A7A8   8   8   LDA $01
03:A7AA   8   8   BNE $03:A7ED      ; Nonzero initialization byte skips targeting permanently.
03:A7AC   8   8   LDA #$04
03:A7AE   8   8   STA $12           ; Set draw list selector four.
03:A7B0   8   8   LDA #$2D
03:A7B2   8   8   STA $33           ; Seed the lifetime at decimal 45.
03:A7B4   8   8   LDA $11
03:A7B6   8   8   ORA #$30
03:A7B8   8   8   STA $11           ; Set attribute bits $30.
03:A7BA   8   8   JSL $08DD6A       ; Read the player at this dispatch. $08:DD6A reads muzzle +$05/+$08 and player $09DD/$09E0 and restores P.
03:A7BE   8   8   ASL A
03:A7BF   8   8   ASL A
03:A7C0   8   8   TAX               ; Multiply the 0 to 31 heading by four for two adjacent words.
03:A7C1   8   8   REP #$20
03:A7C3  16   8   LDA $F324,X       ; Load signed horizontal component at $06:F324 + 4*heading.
03:A7C6  16   8   JSR $A817         ; Scale the component with signed floor rounding.
03:A7C9  16   8   STA $1A           ; Store horizontal speed.
03:A7CB  16   8   LDA $F326,X       ; Second word is upward-positive vertical speed.
03:A7CE  16   8   JSR $A817
03:A7D1  16   8   STA $1C           ; Store the scaled vertical component.
03:A7D3  16   8   LDA #$D03B
03:A7D6  16   8   STA $20           ; Select the centered six-pixel radii at $06:D03B.
03:A7D8  16   8   SEP #$20
03:A7DA   8   8   LDA #$02
03:A7DC   8   8   STA $26           ; Assign contact damage two.
03:A7DE   8   8   STA $27           ; Initialize +$27 to two.
03:A7E0   8   8   STZ $30           ; Clear local +$30 and receiver row +$28.
03:A7E2   8   8   STZ $28
03:A7E4   8   8   LDA #$03
03:A7E6   8   8   JSL $08C690       ; Start script three, with no position update.
03:A7EA   8   8   INC $01           ; Mark initialized.
03:A7EC   8   8   RTL               ; Return immediately. The blink path also uses this RTL.
```

### 03:A817

Signed component scaling.

```asm
; Source    M   X   Instruction       Interpretation
03:A817  16   8   STA $0000         ; Save the original word.
03:A81A  16   8   AND #$8000
03:A81D  16   8   STA $0002         ; Retain its sign bit separately.
03:A820  16   8   LDA $0000
03:A823  16   8   LSR A
03:A824  16   8   ORA $0002         ; Restore that sign after logical shift. The result is floor(component / 2).
03:A827  16   8   CLC
03:A828  16   8   ADC $0000         ; Add the original word. Positive 99 becomes 148 and negative 99 becomes -149.
03:A82B  16   8   RTS
```

### 03:A7ED

Advance, collide and optionally suppress submission.

```asm
; Source    M   X   Instruction       Interpretation
03:A7ED   8   8   JSL $00D813
03:A7F1   8   8   BCS $03:A813      ; The ordinary camera-range failure immediately retires the shot.
03:A7F3   8   8   DEC $33           ; Decrement before movement.
03:A7F5   8   8   BEQ $03:A813      ; Zero retires before any motion. An uninterrupted shot has 44 moving visits after the separate initialization.
03:A7F7   8   8   JSL $08C673       ; Advance script three.
03:A7FB   8   8   JSL $00D9AF       ; Integrate the stored signed pair without gravity.
03:A7FF   8   8   JSL $08D752       ; The player contact pass precedes blinking. No owner lookup occurs.
03:A803   8   8   LDA $33
03:A805   8   8   CMP #$14
03:A807   8   8   BCS $03:A80F      ; With at least 20 remaining, always attempt normal submission.
03:A809   8   8   LDA $09CC
03:A80C   8   8   LSR A
03:A80D   8   8   BCC $03:A7EC      ; For one through 19 remaining, even global counter values return via $A7EC.
03:A80F   8   8   JML $00D859       ; Odd values and the earlier lifetime use the normal submission path.
```

### 03:A813

Shot disposal.

```asm
; Source    M   X   Instruction       Interpretation
03:A813   8   8   JML $00DB67       ; Reset the slot directly. No change to the firing actor is requested.
```

### 00:DB67

Projectile cleanup leaves fractional coordinate bytes alone.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear activation and initialization together.
00:DB6B  16   8   STZ $02           ; Clear offsets two and three. Offsets four and seven are outside these stores.
00:DB6D  16   8   STZ $0E           ; Clear +$0E and +$0F.
00:DB6F  16   8   STZ $2C           ; Clear +$2C and +$2D.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:D752

Player contact depends on the retained submission byte.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; A zero +$27 exits this contact path. The shot has initialized it to two.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; A zero +$0E also skips contact. A slot cleared by $00:DB67 starts with this value until a successful submission sets it.
```

### 08:D795

Return without a player overlap test.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; Restore byte indices for the no-contact return.
08:D797   8   8   LDA #$00
08:D799   8   8   RTL
```

### 08:D7D0

Zero-HP early return from the contact pass.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0   8  16   SEP #$30          ; Normalize both widths for the no-contact return.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 00:D859

A normal submission attempt checks a smaller window than the residency guard.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; X outside the unsigned biased range of 320 pixels takes the clear path.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; A passing Y check branches to $D87E. In ordinary coordinates the two accepted intervals are -32..287 and -16..239.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear the byte that a future contact pass reads.
00:D87D   8   8   RTL
```

### 00:D87E

Latch the visibility result for the current and next pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Store $81. The next normal class dispatch clears bit seven, leaving bit zero available before any new visibility test.
```

## Sources

- `docs/enemies/native/review/X2-Blecker.md`
- `docs/enemies/native/review/X2-BleckerSpotlight.md`
- `docs/parity/native-code/x2/x2-wall-contact.md`
- `docs/levels/native-spatial-triggers.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `XSharp.Enemies.X2/Enemies/Functional/Blecker.cs`
- `XSharp.Enemies.X2/Enemies/Functional/BleckerSpotlight.cs`
- `XSharp.Enemies.X2/Assets/Enemies/Blecker.json`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharp.Tests/X2BleckerReviewTests.cs`
- `XSharp.Tests/X2BleckerSpotlightTests.cs`

## Open questions

- Blecker.Fire calculates LaunchVelocity from the target passed at firing time. The ROM reads the player at the first shot dispatch, after the next ordinary player update. A static example with a fixed muzzle and target eight pixels above it gives heading 0 at one pixel right, then heading 1 at two pixels right. That changes the signed horizontal step from 0 to 148 subpixels. No moving-target capture was run.
- The ROM uses a dedicated eight-slot shot pool and clears only selected slot words. Blecker.Fire tests the global entity count against MAX_ENTITIES minus eight and supplies PixelOrigin. The ROM stores only integer coordinates on allocation. Residual slot fractions in a particular scene were not measured.
- The C# adapter delegates solid collision and terrain movement to the engine. Its suspended branch does not explicitly perform the separate 24-pixel side probe. Generic player collision may supply related behavior. Verify the band between the ordinary and wider bounds, both sides at exact contact, and a fresh Jump on the next player update.
- The alarm source may change during the shared enemy scan. The static dispatch order does not establish live slot occupancy, visual timing, terrain pushout or damage parity. No game, graphics or audio was run.
- A static comparison checked all 38 host damage constants against $06:F4C8, the 64 scaled X/Y components against $06:F324, and all 40 reachable octant cells against $06:B04F. Shared hit policy and the first eligible contact on a reused slot still require runtime comparison.
