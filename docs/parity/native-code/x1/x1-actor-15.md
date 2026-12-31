# X1 — Spiky shell, slope recovery and exposed-wheel countdown

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 3 ID $15 resolves through $80:F91D and $80:FA30 to $82:9BCB. The complete actor body agrees with the Spiky source receipt. All 20 parameter-zero tuples in the 13 primary streams match the corresponding package events and original_object placements. BaseEngine routes this ID to AddSpiky with camera-column activation. The ordinary root runs the current state, then weapon handling, optional terrain grading, player contact, visibility, retirement and finally a hazard test. A completed destruction bypasses that tail. A pending three-update countdown does not, so a subsequent hit or $3F probe can shorten it. The stage pointer entries list the decimal event index and (X,Y) for each placement.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Spiky slot at D | +$00 | 1 | Active byte in the fifteen-slot pool at $0E68 + 64*n. | `80:DDA0`, `80:D508` |
| Spiky slot at D | +$01 | 1 | Main action byte, an even offset. Zero initializes, two runs armor and four runs the exposed wheel. | `82:9BCB`, `82:9BE7`, `82:9C16`, `82:9C56` |
| Spiky slot at D | +$02 | 1 | Armored subphase offset. Zero rolls, two handles slopes and four hops. The exposed handler does not dispatch this field. | `82:9C0C`, `82:9C38`, `82:9CCB`, `82:9D6E`, `82:9E61`, `82:9E96` |
| Spiky slot at D | +$03 | 1 | Slope phase. Zero initializes a grade, two moves. Rolling, grade changes and hop landing can clear it. | `82:9C32`, `82:9D49`, `82:9D8A`, `82:9DA8`, `82:9E6E`, `82:9E98` |
| Spiky slot at D | +$05 | 2 | Integer X. Movement also uses the fraction at +$04. Initial direction compares the integer word only. | `80:DD96`, `80:DD9D`, `80:D548`, `82:9F38` |
| Spiky slot at D | +$08 | 2 | Integer Y above the fractional byte at +$07. The stage scanner writes the integer part only. | `80:DD7E`, `80:DD84`, `80:D54C` |
| Spiky slot at D | +$0A | 1 | Type 3 ID $15. Twice this byte is the dispatch offset $2A. | `80:DD8A`, `80:D556` |
| Spiky slot at D | +$0B | 1 | Subtype zero for every verified record. No subtype read occurs in the actor body. | `80:DD90` |
| Spiky slot at D | +$0C | 2 | Placement link in bank $7E. Both offscreen retirement and destruction use the rearming service. | `80:DDA7`, `82:9C48`, `82:9F21` |
| Spiky slot at D | +$0F | 1 | Script flag byte. Only exactly $01 admits exposed friction. Exactly $80 starts the ordinary countdown. | `82:9EBE`, `82:9EC0`, `82:9EC4` |
| Spiky slot at D | +$11 | 1 | Bit 6 is facing. Bits 1 through 3 are saved and restored by the hit feedback path. | `82:9C1E`, `82:9C26`, `82:9D5C`, `82:9E37`, `82:9EDD`, `82:9F46` |
| Spiky slot at D | +$1A | 2 | Signed 8.8 VX. The moving slope guard reads only the high byte at +$1B. | `82:9CA4`, `82:9CAE`, `82:9D0D`, `82:9D2A`, `82:9D81`, `82:9E25`, `82:9E2D` |
| Spiky slot at D | +$1C | 2 | Signed upward-positive 8.8 VY. Rolling uses $FC00 and a fresh hop stores $0600. | `82:9CB3`, `82:9D7B`, `82:9EB1` |
| Spiky slot at D | +$1E | 1 | Gravity, in 1/256 pixel per update squared. $C0 on a hop or unsupported exposed move, zero on slope setup or a supported exposed move. | `82:9D87`, `82:9D98`, `82:9ED2`, `82:9EDB` |
| Spiky slot at D | +$1F | 1 | Horizontal acceleration magnitude. Four or three on slopes, five during exposed movement. | `82:9DA4`, `82:9DC6`, `82:9DE8`, `82:9E0A`, `82:9EE5`, `82:9EF8` |
| Spiky slot at D | +$20 | 2 | Bank $86 descriptor pointer. $CA2B and $CA35 are ten bytes apart. Combat center and extents change from (0,0,12,13) to (0,9,13,11). Both terrain records end with (0,3,13,16,13). | `82:9C02`, `82:9CB8` |
| Spiky slot at D | +$22 | 4 | Two saved integer words, X then Y. The exposed double move has no intervening dispatcher snapshot. | `80:D54A`, `80:D54E` |
| Spiky slot at D | +$26 | 1 | Contact damage initialized to two. | `82:9C7F` |
| Spiky slot at D | +$27 | 1 | Two shell HP, one fresh bare HP. Low seven bits test depletion. Only the preserved raw $80 byte on the bare path arms fatal delay. | `82:9C77`, `82:9BE1`, `82:9BEF`, `82:9BF1` |
| Spiky slot at D | +$28 | 1 | Resistance selector three for the ordinary enemy weapon service. | `82:9C7B` |
| Spiky slot at D | +$2B | 1 | Contact flags. Low two bits indicate sides, bit 2 indicates floor, and an entirely clear byte schedules exposed destruction. | `82:9D4B`, `82:9D52`, `82:9E78`, `82:9E8E`, `82:9EBA`, `82:9EC8` |
| Spiky slot at D | +$2E | 1 | Previous raw below code consumed by the terrain grader. The slope mover calls it before resolving new contact. | `84:9AAD`, `82:9E55` |
| Spiky slot at D | +$2F | 1 | Terrain input $FF for armor and one for exposed motion. | `82:9CBE`, `82:9D43`, `82:9E72`, `82:9E88`, `82:9EED`, `82:9F00` |
| Spiky slot at D | +$33 | 1 | Saved attribute mask $0E for the no-hit path. | `82:9C73`, `82:9C22` |
| Spiky slot at D | +$34 | 1 | Pending delay count. Three for no contact or script termination, one for fatal damage or hazard. Decremented only on a pending dispatch. | `82:9BF9`, `82:9C5E`, `82:9F10`, `82:9F15` |
| Spiky slot at D | +$36 | 2 | Cached signed VX starts at $0180 and is replaced on a supported wall hit. An unsupported side hit negates the cache. | `82:9C96`, `82:9D60`, `82:9D7F`, `82:9EA6` |
| Spiky slot at D | +$38 | 1 | Directional grade saved by the root. Values zero through three denote slopes and four or five denote nonslope categories. | `82:9C2C`, `82:9D9A` |
| Spiky slot at D | +$39 | 1 | Remembered rolling mode, initially six. Zero and two trigger four-subpixel recovery. Word stores also zero adjacent +$3A. | `82:9C87`, `82:9CDB`, `82:9D17`, `82:9D34`, `82:9D9C` |
| Spiky slot at D | +$3A | 1 | Direction of slope acceleration, zero subtracts and one adds. Set according to grade parity and facing. | `82:9DB0`, `82:9DB6`, `82:9DD4`, `82:9DD8`, `82:9E41` |
| Spiky slot at D | +$3B | 1 | Pending destruction latch, separate from the remaining delay and from the completion latch. | `82:9C8D`, `82:9BFB`, `82:9C5A`, `82:9EB6`, `82:9F0C` |
| Spiky slot at D | +$3C | 1 | Slope entry grade for detecting changes after movement. | `82:9D9E`, `82:9E6A` |
| Spiky slot at D | +$3D | 1 | Completed destruction. A nonzero value suppresses all post-state processing. Initialization clears it for reuse. | `82:9C69`, `82:9BD0`, `82:9F1B` |
| Spiky slot at D | +$3E | 1 | Drop suppression. Set by a $3F terrain sample, survives release and is checked before the reward request. | `82:9C8F`, `82:9C60`, `82:9F27` |
| Default ROM data bank | $86:BB9A | 4 | One byte per raw grade 0..3. Positive horizontal motion or right-facing rest reverses each pair via 1,0,3,2. | `80:801E`, `84:9AE7`, `84:9AFF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82C2` | `E2 82` | `85` | `85:82E2` | `80:DB9D` | Stage $00. 7 (624,368), 54 (3936,342). |
| `85:82C8` | `0B 8A` | `85` | `85:8A0B` | `80:DB9D` | Stage $03. 107 (4838,1168), 112 (4976,1148), 116 (5200,1168), 119 (5472,1146). |
| `85:82D2` | `16 9A` | `85` | `85:9A16` | `80:DB9D` | Stage $08. 25 (2365,869), 26 (2357,1150), 28 (2448,1415), 29 (2517,1081), 31 (2541,1385), 32 (2614,1201), 34 (2637,1020), 38 (2664,1369). |
| `85:82D4` | `E8 9C` | `85` | `85:9CE8` | `80:DB9D` | Stage $09. 101 (4970,373), 103 (5014,367), 110 (5314,415). |
| `85:82D6` | `67 A0` | `85` | `85:A067` | `80:DB9D` | Stage $0A. 60 (4688,240), 68 (4819,112), 70 (4811,368). |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Active enemy dispatcher. |
| `80:F91D` | `30 FA` | `80` | `80:FA30` | `80:D55A` | ID $15 selects $F8F3 + $2A in the program bank. |
| `80:FA31` | `CB 9B 82` | encoded | `82:9BCB` | `80:FA30` | Long operand of the Spiky bridge. |
| `82:9C63` | `69 9C` | `82` | `82:9C69` | `82:9BCD` | Initialize at state zero. |
| `82:9C65` | `CB 9C` | `82` | `82:9CCB` | `82:9BCD` | Armored state two. |
| `82:9C67` | `B6 9E` | `82` | `82:9EB6` | `82:9BCD` | Exposed state four. |
| `82:9C9B` | `32 9F` | `82` | `82:9F32` | `82:9C9A` | Direction helper using the player X word. |
| `82:9CD5` | `DB 9C` | `82` | `82:9CDB` | `82:9CCD` | Rolling subphase zero. |
| `82:9CD7` | `8A 9D` | `82` | `82:9D8A` | `82:9CCD` | Slope subphase two. |
| `82:9CD9` | `82 9E` | `82` | `82:9E82` | `82:9CCD` | Wall-hop subphase four. |
| `82:9D94` | `98 9D` | `82` | `82:9D98` | `82:9D8C` | Slope setup at offset zero. |
| `82:9D96` | `25 9E` | `82` | `82:9E25` | `82:9D8C` | Slope movement at offset two. |
| `82:9E7F` | `52 9D` | `82` | `82:9D52` | `82:9E7E` | Shared wall reaction. |
| `82:9C29` | `CD 9A 84` | encoded | `84:9ACD` | `82:9C28` | Root grade calculation. |
| `82:9E56` | `CD 9A 84` | encoded | `84:9ACD` | `82:9E55` | Pre-probe grade inside slope motion. |
| `82:9E83` | `E8 81 82` | encoded | `82:81E8` | `82:9E82` | Gravity first, then displacement. |
| `82:9ED5` | `E8 81 82` | encoded | `82:81E8` | `82:9ED4` | Additional nonfloor movement before friction. |
| `82:9EE8` | `B2 81 82` | encoded | `82:81B2` | `82:9EE7` | Right-facing signed acceleration path. |
| `82:9EFB` | `95 81 82` | encoded | `82:8195` | `82:9EFA` | Left-facing signed acceleration path. |
| `82:9C49` | `87 83 82` | encoded | `82:8387` | `82:9C48` | Out-of-range exit through common release. |
| `82:9C4D` | `A0 90 84` | encoded | `84:90A0` | `82:9C4C` | Query at the retained relative probe offsets. |
| `82:9F1E` | `AB A4 84` | encoded | `84:A4AB` | `82:9F1D` | Shared effect on countdown completion. |
| `82:9F22` | `87 83 82` | encoded | `82:8387` | `82:9F21` | Release before inspecting +$3E. |
| `82:9F2E` | `7F A3 84` | encoded | `84:A37F` | `82:9F2D` | Ordinary row-one reward request. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:BB9A` | `033B9A` | `84:9AE7` | 4 | 1 | 1 | 4 | Four slope indices at file $033B9A. Under DBR $86 and M8/X8 the lookup exchanges 0 with 1 and 2 with 3. The paired stationary load at $84:9AFF selects the same bytes only if bit 6 of +$11 is set. Grade 4 bypasses both readers. The player tests hold facing +$69 independent of that bit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Identify the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86 in byte mode.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install it in DB. The actor code uses absolute data addresses while indexed control transfers use the program bank.
```

### 80:DB92

Resolve the stage stream directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; The level builder temporarily selects DB=$85.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; Double the stage number before indexing the table.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Read a little-endian word from $85:82C2 plus that offset.
80:DBA0  16   8   STA $10           ; Save the stream cursor.
```

### 80:DD78

Initialize the placement fields of a reserved enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DD78   8  16   LDY #$0001        ; Byte A and word X/Y follow the successful allocator path. Y starts at source +1.
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Write integer Y low.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Write integer Y high.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Copy actor ID $15.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; All twenty records copy parameter zero.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Set integer X low.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Discard the three packed source flags.
80:DD9D   8  16   STA $0006,X       ; Set integer X high.
80:DDA0   8  16   INC $0000,X       ; Activate the record.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Attach the 16-bit placement link in bank $7E. No fractional position is written here.
```

### 80:D500

Visit ordinary enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First record at $0E68.
80:D505  16   8   TCD               ; Use the current slot as D.
80:D506  16   8   SEP #$30          ; Select byte widths for dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Bypass inactive slots.
80:D50C   8   8   JSR $D546         ; Dispatch an active enemy.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance 64 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Continue below $1228, giving fifteen slots.
80:D51A  16   8   SEP #$30          ; Restore byte widths.
80:D51C   8   8   RTS
```

### 80:D546

Capture pre-update coordinates and select the actor.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Snapshot integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Snapshot integer Y before either possible exposed movement call.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 in the visibility byte.
80:D556   8   8   LDA $0A           ; Load actor ID $15.
80:D558   8   8   ASL A             ; Double to byte offset $2A.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Lookup in the current program bank at $80:F91D.
```

### 80:FA30

Enter the Spiky controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FA30   8   8   JSL $829BCB       ; Long call with D still at the selected enemy slot.
80:FA34   8   8   RTS               ; Return to the slot walk.
```

### 82:9BCB

Run the state first and stop after completed destruction.

```asm
; Source    M   X   Instruction       Interpretation
82:9BCB   8   8   LDX $01           ; Read the even state offset.
82:9BCD   8   8   JSR ($9C63,X)     ; Select initialization, shell or bare wheel through the three-word table at $9C63.
82:9BD0   8   8   LDA $3D
82:9BD2   8   8   BEQ $82:9BD7      ; Zero in the post-destruction latch permits the rest of the update.
82:9BD4   8   8   JMP $9C62         ; Otherwise return without another contact or terrain query.
```

### 82:9BD7

Resolve weapon damage, shell loss and the fatal marker.

```asm
; Source    M   X   Instruction       Interpretation
82:9BD7   8   8   LDA $27
82:9BD9   8   8   BEQ $82:9C3A      ; Zero raw HP bypasses weapon testing and grading.
82:9BDB   8   8   JSL $849B43       ; Check weapons after the state handler and before retirement.
82:9BDF   8   8   BEQ $82:9C22      ; Zero result restores saved attribute bits.
82:9BE1   8   8   LDA $27
82:9BE3   8   8   AND #$7F
82:9BE5   8   8   BNE $82:9C1A      ; Nonzero low seven bits after a hit select surviving-hit feedback.
82:9BE7   8   8   LDA $01
82:9BE9   8   8   CMP #$04
82:9BEB   8   8   BEQ $82:9BF1      ; State four leaves the raw depleted byte intact.
82:9BED   8   8   LDA #$01
82:9BEF   8   8   STA $27           ; A depleted shell receives one HP before the marker test.
82:9BF1   8   8   LDA $27
82:9BF3   8   8   CMP #$80
82:9BF5   8   8   BNE $82:9BFD      ; Only the exact remaining byte $80 arms the fatal timer here.
82:9BF7   8   8   LDA #$01
82:9BF9   8   8   STA $34           ; Set one countdown update.
82:9BFB   8   8   INC $3B           ; Increment the pending-destruction byte.
82:9BFD   8   8   REP #$20
82:9BFF  16   8   LDA #$CA35
82:9C02  16   8   STA $20           ; Install the bare collision descriptor even if destruction was just armed.
82:9C04  16   8   SEP #$20
82:9C06   8   8   LDA $01
82:9C08   8   8   CMP #$04
82:9C0A   8   8   BEQ $82:9C14      ; Already bare skips phase reset and script selection.
82:9C0C   8   8   STZ $02           ; Clear the shell subphase.
82:9C0E   8   8   LDA #$02
82:9C10   8   8   JSL $848F07       ; Select script two for the newly exposed wheel.
82:9C14   8   8   LDA #$04
82:9C16   8   8   STA $01           ; Enter bare state four.
82:9C18   8   8   BRA $82:9C3A      ; Skip grade calculation and join player contact.
```

### 82:9C1A

Handle a nonlethal hit.

```asm
; Source    M   X   Instruction       Interpretation
82:9C1A   8   8   LDA #$F1
82:9C1C   8   8   AND $11
82:9C1E   8   8   STA $11           ; Remove attribute bits one through three.
82:9C20   8   8   BRA $82:9C28      ; Join terrain grading.
```

### 82:9C22

Grade terrain, try player contact and decide retirement before testing the hazard.

```asm
; Source    M   X   Instruction       Interpretation
82:9C22   8   8   LDA $33
82:9C24   8   8   ORA $11
82:9C26   8   8   STA $11           ; Merge saved attribute bits on the no-hit branch.
82:9C28   8   8   JSL $849ACD       ; Read the directional terrain grade after the state update.
82:9C2C   8   8   STA $38           ; Cache it for slope setup.
82:9C2E   8   8   CMP #$04
82:9C30   8   8   BPL $82:9C3A      ; Grades four and five bypass slope entry.
82:9C32   8   8   LDA $03
82:9C34   8   8   BNE $82:9C3A      ; An active slope phase preserves the current subphase.
82:9C36   8   8   LDA #$02
82:9C38   8   8   STA $02           ; Set subphase two. This store has no explicit bare-state exclusion.
82:9C3A   8   8   JSL $849B03       ; Check player contact.
82:9C3E   8   8   JSL $8280B4       ; Refresh presentation eligibility.
82:9C42   8   8   JSL $82806E       ; Compare against the larger live rectangle.
82:9C46   8   8   BCC $82:9C4C      ; Carry clear keeps the object and admits the terrain probe.
82:9C48   8   8   JML $828387       ; Release the linked placement and return without sampling $3F.
```

### 82:9C4C

Apply the hazard after the in-range test.

```asm
; Source    M   X   Instruction       Interpretation
82:9C4C   8   8   JSL $8490A0       ; Sample the current corrected origin plus the retained signed terrain offsets.
82:9C50   8   8   CMP #$3F
82:9C52   8   8   BNE $82:9C62      ; Return unless raw code equals $3F.
82:9C54   8   8   LDA #$04
82:9C56   8   8   STA $01           ; Force bare state without selecting a new script here.
82:9C58   8   8   LDA #$01
82:9C5A   8   8   STA $3B           ; Set the pending latch to one.
82:9C5C   8   8   LDA #$01
82:9C5E   8   8   STA $34           ; Replace any longer countdown with one.
82:9C60   8   8   STA $3E           ; Suppress the item request on expiration.
82:9C62   8   8   RTL               ; Long return to the bridge.
```

### 82:9C69

Initialize the armored wheel and choose horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
82:9C69   8   8   STZ $3D           ; Clear the post-destruction latch on slot reuse.
82:9C6B   8   8   JSL $82827D       ; Common enemy setup selects state two and clears both speed and acceleration words.
82:9C6F   8   8   LDA $11
82:9C71   8   8   AND #$0E
82:9C73   8   8   STA $33           ; Save attribute bits $0E.
82:9C75   8   8   LDA #$02
82:9C77   8   8   STA $27           ; Set shell HP two.
82:9C79   8   8   LDA #$03
82:9C7B   8   8   STA $28           ; Set resistance row three.
82:9C7D   8   8   LDA #$02
82:9C7F   8   8   STA $26           ; Set contact damage two.
82:9C81   8   8   LDA #$04
82:9C83   8   8   STA $12           ; Set presentation value four.
82:9C85   8   8   LDA #$06
82:9C87   8   8   STA $39           ; Use ordinary rolling mode six.
82:9C89   8   8   LDA #$01
82:9C8B   8   8   STA $35           ; Set +$35 to one. Its consumer is outside this body.
82:9C8D   8   8   STZ $3B           ; Reset pending destruction. The timer itself need not be cleared.
82:9C8F   8   8   STZ $3E           ; Permit ordinary drops.
82:9C91   8   8   REP #$20
82:9C93  16   8   LDA #$0180
82:9C96  16   8   STA $36           ; Cache positive speed $0180.
82:9C98  16   8   SEP #$20
82:9C9A   8   8   JSR $9F32         ; Compare player and wheel integer X.
82:9C9D   8   8   BEQ $82:9CA9      ; Player left selects negative VX.
82:9C9F   8   8   REP #$20
82:9CA1  16   8   LDA #$0180
82:9CA4  16   8   STA $1A           ; Otherwise use +384 subpixels per update.
82:9CA6  16   8   JMP $9CB0         ; Join the vertical setup.
```

### 82:9CA9

Set falling velocity, terrain state and script zero.

```asm
; Source    M   X   Instruction       Interpretation
82:9CA9   8   8   REP #$20
82:9CAB  16   8   LDA #$FE80
82:9CAE  16   8   STA $1A           ; Set VX to -384 subpixels on the left branch.
82:9CB0  16   8   LDA #$FC00
82:9CB3  16   8   STA $1C           ; Store -1024 in the upward-positive velocity word.
82:9CB5  16   8   LDA #$CA2B
82:9CB8  16   8   STA $20           ; Select the shell descriptor in DB=$86.
82:9CBA  16   8   SEP #$20
82:9CBC   8   8   LDA #$FF
82:9CBE   8   8   STA $2F           ; Seed the terrain control byte with $FF.
82:9CC0   8   8   JSL $8491BE       ; Resolve initial contact before the first horizontal move.
82:9CC4   8   8   LDA #$00
82:9CC6   8   8   JSL $848F07       ; Request script zero. The root continues with weapon checks and may also reach the hazard probe.
82:9CCA   8   8   RTS
```

### 82:9CCB

Dispatch the armored subphase.

```asm
; Source    M   X   Instruction       Interpretation
82:9CCB   8   8   LDX $02
82:9CCD   8   8   JSR ($9CD5,X)     ; The three words at $9CD5 select ordinary rolling, slope control or the wall hop.
82:9CD0   8   8   JSL $848EEA       ; Advance once after every armored handler, including the slope wrapper that already advances once.
82:9CD4   8   8   RTS
```

### 82:9CDB

Test the retained slope mode.

```asm
; Source    M   X   Instruction       Interpretation
82:9CDB   8   8   LDA $39
82:9CDD   8   8   BNE $82:9CE1      ; Check the other modes when nonzero.
82:9CDF   8   8   BRA $82:9CFF      ; Mode zero eases back toward rolling speed.
```

### 82:9CE1

Select recovery or plain leftward motion.

```asm
; Source    M   X   Instruction       Interpretation
82:9CE1   8   8   CMP #$02
82:9CE3   8   8   BEQ $82:9CFF      ; Mode two also uses recovery.
82:9CE5   8   8   LDA $11
82:9CE7   8   8   AND #$40
82:9CE9   8   8   BNE $82:9CF5      ; Right-facing wheels take the positive path.
82:9CEB   8   8   REP #$20
82:9CED  16   8   LDA #$FE80
82:9CF0  16   8   STA $1A           ; Force signed $FE80 for ordinary left motion.
82:9CF2  16   8   JMP $9D3B         ; Join position integration.
```

### 82:9CF5

Select ordinary rightward speed.

```asm
; Source    M   X   Instruction       Interpretation
82:9CF5   8   8   REP #$20
82:9CF7  16   8   LDA #$0180
82:9CFA  16   8   STA $1A           ; Store $0180.
82:9CFC  16   8   JMP $9D3B         ; Join position integration.
```

### 82:9CFF

Ease a left-facing wheel out of slope motion.

```asm
; Source    M   X   Instruction       Interpretation
82:9CFF   8   8   LDA $11
82:9D01   8   8   AND #$40
82:9D03   8   8   BNE $82:9D22      ; Right-facing recovery has the opposite arithmetic.
82:9D05   8   8   REP #$20
82:9D07  16   8   LDA $1A
82:9D09  16   8   CLC
82:9D0A  16   8   ADC #$0004
82:9D0D  16   8   STA $1A           ; Add four subpixels to signed VX.
82:9D0F  16   8   CMP #$FE80
82:9D12  16   8   BMI $82:9D1E      ; Keep easing while the subtraction result against $FE80 is negative.
82:9D14  16   8   LDA #$0006
82:9D17  16   8   STA $39           ; At equality or beyond, word store $0006 changes mode and clears adjacent +$3A.
82:9D19  16   8   LDA #$FE80
82:9D1C  16   8   STA $1A           ; Restore exactly -384.
82:9D1E  16   8   SEP #$20
82:9D20   8   8   BRA $82:9D3D      ; Continue to movement.
```

### 82:9D22

Ease the rightward branch, move and check side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:9D22   8   8   REP #$20
82:9D24  16   8   LDA $1A
82:9D26  16   8   SEC
82:9D27  16   8   SBC #$0004
82:9D2A  16   8   STA $1A           ; Subtract four subpixels from VX.
82:9D2C  16   8   CMP #$0180
82:9D2F  16   8   BPL $82:9D3B      ; Equality to +384 still bypasses the mode reset on this side.
82:9D31  16   8   LDA #$0006
82:9D34  16   8   STA $39           ; A negative comparison result writes $0006 across +$39 and +$3A.
82:9D36  16   8   LDA #$0180
82:9D39  16   8   STA $1A           ; Restore +384.
82:9D3B  16   8   SEP #$20
82:9D3D   8   8   JSL $82820A       ; Integrate current VX and VY without a gravity step.
82:9D41   8   8   LDA #$FF
82:9D43   8   8   STA $2F           ; Set the terrain control byte to $FF.
82:9D45   8   8   JSL $8491BE       ; Resolve terrain.
82:9D49   8   8   STZ $03           ; Reset slope phase.
82:9D4B   8   8   LDA $2B
82:9D4D   8   8   AND #$03
82:9D4F   8   8   BNE $82:9D52      ; Either side flag branches to the wall handler.
82:9D51   8   8   RTS
```

### 82:9D52

Distinguish a side-only collision from a supported wall.

```asm
; Source    M   X   Instruction       Interpretation
82:9D52   8   8   LDA $2B
82:9D54   8   8   AND #$04
82:9D56   8   8   BNE $82:9D6C      ; Support bit $04 starts the stationary hop request.
82:9D58   8   8   LDA $11
82:9D5A   8   8   EOR #$40
82:9D5C   8   8   STA $11           ; Otherwise toggle facing.
82:9D5E   8   8   REP #$20
82:9D60  16   8   LDA $36
82:9D62  16   8   EOR #$FFFF
82:9D65  16   8   INC A
82:9D66  16   8   STA $1A           ; Negate the cached speed, which can differ from the current one.
82:9D68  16   8   SEP #$20
82:9D6A   8   8   BRA $82:9D89      ; Return without a hop.
```

### 82:9D6C

Queue a vertical hop for the next update.

```asm
; Source    M   X   Instruction       Interpretation
82:9D6C   8   8   LDA #$04
82:9D6E   8   8   STA $02           ; Choose subphase four.
82:9D70   8   8   LDA #$01
82:9D72   8   8   JSL $848F07       ; Select script one.
82:9D76   8   8   REP #$20
82:9D78  16   8   LDA #$0600
82:9D7B  16   8   STA $1C           ; Seed VY at $0600 upward.
82:9D7D  16   8   LDA $1A
82:9D7F  16   8   STA $36           ; Remember the entering horizontal speed.
82:9D81  16   8   STZ $1A           ; Stop horizontal motion.
82:9D83  16   8   SEP #$20
82:9D85   8   8   LDA #$C0
82:9D87   8   8   STA $1E           ; Store $C0 gravity. The first hop displacement will use $0540 upward.
82:9D89   8   8   RTS
```

### 82:9D8A

Dispatch slope setup or movement.

```asm
; Source    M   X   Instruction       Interpretation
82:9D8A   8   8   LDX $03
82:9D8C   8   8   JSR ($9D94,X)     ; Use byte offsets zero and two in a second table.
82:9D8F   8   8   JSL $848EEA       ; First script advance. The parent at $9CD0 advances it again.
82:9D93   8   8   RTS
```

### 82:9D98

Enter slope mode for grade zero.

```asm
; Source    M   X   Instruction       Interpretation
82:9D98   8   8   STZ $1E           ; Disable vertical acceleration.
82:9D9A   8   8   LDA $38
82:9D9C   8   8   STA $39           ; Store the roll-recovery mode.
82:9D9E   8   8   STA $3C           ; Remember the entry grade separately.
82:9DA0   8   8   BNE $82:9DC1      ; Test grades one through three on nonzero.
82:9DA2   8   8   LDA #$04
82:9DA4   8   8   STA $1F           ; Use acceleration four.
82:9DA6   8   8   LDA #$02
82:9DA8   8   8   STA $03           ; Arm moving phase two.
82:9DAA   8   8   LDA $11
82:9DAC   8   8   AND #$40
82:9DAE   8   8   BNE $82:9DB4      ; Right facing selects positive acceleration.
82:9DB0   8   8   STZ $3A           ; Left facing selects negative acceleration.
82:9DB2   8   8   BRA $82:9DB8      ; Join script three.
```

### 82:9DB4

Finish grade-zero setup.

```asm
; Source    M   X   Instruction       Interpretation
82:9DB4   8   8   LDA #$01
82:9DB6   8   8   STA $3A           ; Set acceleration direction to positive.
82:9DB8   8   8   LDA #$03
82:9DBA   8   8   JSL $848F07       ; Choose script three.
82:9DBE   8   8   JMP $9E24         ; Return without integrating.
```

### 82:9DC1

Set up grade one.

```asm
; Source    M   X   Instruction       Interpretation
82:9DC1   8   8   DEC A
82:9DC2   8   8   BNE $82:9DE3      ; The decremented grade must now be zero.
82:9DC4   8   8   LDA #$04
82:9DC6   8   8   STA $1F           ; Use acceleration four.
82:9DC8   8   8   LDA #$02
82:9DCA   8   8   STA $03           ; Select moving phase.
82:9DCC   8   8   LDA $11
82:9DCE   8   8   AND #$40
82:9DD0   8   8   BNE $82:9DD8      ; Right facing selects negative acceleration.
82:9DD2   8   8   LDA #$01
82:9DD4   8   8   STA $3A           ; Left facing selects positive acceleration.
82:9DD6   8   8   BRA $82:9DDA      ; Join script six.
```

### 82:9DD8

Finish grade-one setup.

```asm
; Source    M   X   Instruction       Interpretation
82:9DD8   8   8   STZ $3A           ; Clear the direction byte for negative acceleration.
82:9DDA   8   8   LDA #$06
82:9DDC   8   8   JSL $848F07       ; Choose script six.
82:9DE0   8   8   JMP $9E24         ; Finish setup without moving.
```

### 82:9DE3

Set up grade two.

```asm
; Source    M   X   Instruction       Interpretation
82:9DE3   8   8   DEC A
82:9DE4   8   8   BNE $82:9E05      ; Continue testing if the original grade was not two.
82:9DE6   8   8   LDA #$03
82:9DE8   8   8   STA $1F           ; Reduce acceleration to three.
82:9DEA   8   8   LDA #$02
82:9DEC   8   8   STA $03           ; Arm moving phase.
82:9DEE   8   8   LDA $11
82:9DF0   8   8   AND #$40
82:9DF2   8   8   BNE $82:9DF8      ; Right facing selects positive acceleration.
82:9DF4   8   8   STZ $3A           ; Left facing selects negative acceleration.
82:9DF6   8   8   BRA $82:9DFC      ; Join script three.
```

### 82:9DF8

Finish grade-two setup.

```asm
; Source    M   X   Instruction       Interpretation
82:9DF8   8   8   LDA #$01
82:9DFA   8   8   STA $3A           ; Select positive acceleration.
82:9DFC   8   8   LDA #$03
82:9DFE   8   8   JSL $848F07       ; Choose script three.
82:9E02   8   8   JMP $9E24         ; Finish setup without moving.
```

### 82:9E05

Set up grade three.

```asm
; Source    M   X   Instruction       Interpretation
82:9E05   8   8   DEC A
82:9E06   8   8   BNE $82:9E24      ; An unrecognized grade returns without arming the moving phase.
82:9E08   8   8   LDA #$03
82:9E0A   8   8   STA $1F           ; Use acceleration three.
82:9E0C   8   8   LDA #$02
82:9E0E   8   8   STA $03           ; Set phase two.
82:9E10   8   8   LDA $11
82:9E12   8   8   AND #$40
82:9E14   8   8   BNE $82:9E1C      ; Right facing selects negative acceleration.
82:9E16   8   8   LDA #$01
82:9E18   8   8   STA $3A           ; Left facing selects positive acceleration.
82:9E1A   8   8   BRA $82:9E1E      ; Join script six.
```

### 82:9E1C

Finish slope setup.

```asm
; Source    M   X   Instruction       Interpretation
82:9E1C   8   8   STZ $3A           ; Clear the direction byte for negative acceleration.
82:9E1E   8   8   LDA #$06
82:9E20   8   8   JSL $848F07       ; Choose script six.
82:9E24   8   8   RTS               ; Shared setup return.
```

### 82:9E25

Apply the slope high-byte guard and optional direction flip.

```asm
; Source    M   X   Instruction       Interpretation
82:9E25   8   8   LDA $1B
82:9E27   8   8   CMP #$04
82:9E29   8   8   BEQ $82:9E51      ; Only VX high byte $04 skips acceleration. Values $0400 through $04FF qualify, but $0500 and negative velocities do not.
82:9E2B   8   8   REP #$20
82:9E2D  16   8   LDA $1A
82:9E2F  16   8   BNE $82:9E3F      ; A nonzero full speed preserves facing.
82:9E31  16   8   SEP #$20
82:9E33   8   8   LDA $11
82:9E35   8   8   EOR #$40
82:9E37   8   8   STA $11           ; Exactly zero toggles bit 6.
82:9E39   8   8   LDA #$03
82:9E3B   8   8   JSL $848F07       ; Restart script three on the zero crossing.
82:9E3F   8   8   SEP #$20          ; Normalize A to byte width after either path.
82:9E41   8   8   LDA $3A
82:9E43   8   8   BNE $82:9E4B      ; Positive acceleration uses the alternate helper.
82:9E45   8   8   JSL $828174       ; Subtract +$1F from VX and +$1E from VY, then move.
82:9E49   8   8   BRA $82:9E55      ; Join the pre-probe grade check.
```

### 82:9E4B

Accelerate in the positive direction.

```asm
; Source    M   X   Instruction       Interpretation
82:9E4B   8   8   JSL $828195       ; Add +$1F to VX, subtract +$1E from VY and move.
82:9E4F   8   8   BRA $82:9E55      ; Rejoin the grade check.
```

### 82:9E51

Reclassify before this update obtains new terrain.

```asm
; Source    M   X   Instruction       Interpretation
82:9E51   8   8   JSL $82820A       ; Integrate the unchanged velocity on the high-byte guard branch.
82:9E55   8   8   JSL $849ACD       ; Use the previous below code with the updated velocity.
82:9E59   8   8   CMP #$04
82:9E5B   8   8   BPL $82:9E5F      ; A grade of four or five ends slope rolling.
82:9E5D   8   8   BRA $82:9E69      ; Compare the other grades with the cached entry value.
```

### 82:9E5F

Return to ordinary rolling.

```asm
; Source    M   X   Instruction       Interpretation
82:9E5F   8   8   LDA #$00
82:9E61   8   8   STA $02           ; Clear subphase.
82:9E63   8   8   JSL $848F07       ; Restart script zero.
82:9E67   8   8   BRA $82:9E70      ; Join terrain resolution.
```

### 82:9E69

Reinitialize changed slopes and process side impacts.

```asm
; Source    M   X   Instruction       Interpretation
82:9E69   8   8   SEC
82:9E6A   8   8   SBC $3C           ; Subtract the slope entry grade.
82:9E6C   8   8   BEQ $82:9E70      ; Preserve the phase if unchanged.
82:9E6E   8   8   STZ $03           ; A change clears only the slope phase so the next dispatch reinitializes.
82:9E70   8   8   LDA #$FF
82:9E72   8   8   STA $2F           ; Set terrain byte $FF.
82:9E74   8   8   JSL $8491BE       ; Now acquire this update's terrain result.
82:9E78   8   8   LDA $2B
82:9E7A   8   8   AND #$03
82:9E7C   8   8   BEQ $82:9E81      ; Skip the wall handler without a side bit.
82:9E7E   8   8   JSR $9D52         ; Reuse the same supported versus unsupported wall decision.
82:9E81   8   8   RTS
```

### 82:9E82

Move the wall hop and reverse when supported.

```asm
; Source    M   X   Instruction       Interpretation
82:9E82   8   8   JSL $8281E8       ; Apply gravity before integrating positions.
82:9E86   8   8   LDA #$FF
82:9E88   8   8   STA $2F           ; Set terrain byte $FF.
82:9E8A   8   8   JSL $8491BE       ; Test the moved body.
82:9E8E   8   8   LDA $2B
82:9E90   8   8   AND #$04
82:9E92   8   8   BEQ $82:9EB5      ; Without floor contact stay in the hop.
82:9E94   8   8   LDA #$00
82:9E96   8   8   STA $02           ; Reset the subphase.
82:9E98   8   8   STZ $03           ; Reset slope phase.
82:9E9A   8   8   JSL $848F07       ; Request script zero.
82:9E9E   8   8   LDA $11
82:9EA0   8   8   EOR #$40
82:9EA2   8   8   STA $11           ; Toggle facing.
82:9EA4   8   8   REP #$20
82:9EA6  16   8   LDA $36
82:9EA8  16   8   EOR #$FFFF
82:9EAB  16   8   INC A
82:9EAC  16   8   STA $1A           ; Negate the entering speed saved at +$36.
82:9EAE  16   8   LDA #$FC00
82:9EB1  16   8   STA $1C           ; Reset stored VY to -1024 for ordinary rolling.
82:9EB3  16   8   SEP #$20
82:9EB5   8   8   RTS
```

### 82:9EB6

Gate exposed motion or schedule destruction.

```asm
; Source    M   X   Instruction       Interpretation
82:9EB6   8   8   LDA $3B
82:9EB8   8   8   BNE $82:9F15      ; Any nonzero latch enters countdown processing first.
82:9EBA   8   8   LDA $2B
82:9EBC   8   8   BEQ $82:9F0C      ; No contact starts the ordinary delay.
82:9EBE   8   8   LDA $0F
82:9EC0   8   8   CMP #$80
82:9EC2   8   8   BEQ $82:9F0C      ; Exact flag $80 also starts the delay.
82:9EC4   8   8   CMP #$01
82:9EC6   8   8   BNE $82:9F06      ; Any other flag except $01 advances the script without movement.
82:9EC8   8   8   LDA $2B
82:9ECA   8   8   AND #$04
82:9ECC   8   8   CMP #$04
82:9ECE   8   8   BEQ $82:9EDB      ; A floor bit skips the first displacement.
82:9ED0   8   8   LDA #$C0
82:9ED2   8   8   STA $1E           ; Nonfloor contact sets gravity to $C0.
82:9ED4   8   8   JSL $8281E8       ; Subtract gravity from VY and integrate once.
82:9ED8   8   8   JMP $9EDD         ; Keep gravity nonzero for the second movement.
```

### 82:9EDB

Apply floor or right-facing exposed motion.

```asm
; Source    M   X   Instruction       Interpretation
82:9EDB   8   8   STZ $1E           ; Floor contact clears gravity before the sole movement.
82:9EDD   8   8   LDA $11
82:9EDF   8   8   AND #$40
82:9EE1   8   8   BEQ $82:9EF6      ; Bit 6 clear selects the left-facing branch.
82:9EE3   8   8   LDA #$05
82:9EE5   8   8   STA $1F           ; Set the horizontal step to five.
82:9EE7   8   8   JSL $8281B2       ; Add gravity to VY and subtract five from VX, then move. In the nonfloor case this restores the original VY.
82:9EEB   8   8   LDA #$01
82:9EED   8   8   STA $2F           ; Set terrain byte one.
82:9EEF   8   8   JSL $8491BE       ; Resolve terrain only after the final movement.
82:9EF3   8   8   JMP $9F06         ; Join the script advance.
```

### 82:9EF6

Apply left-facing exposed motion and advance the script.

```asm
; Source    M   X   Instruction       Interpretation
82:9EF6   8   8   LDA #$05
82:9EF8   8   8   STA $1F           ; Store step five.
82:9EFA   8   8   JSL $828195       ; Subtract gravity from VY and add five to VX. With nonfloor contact this is the second subtraction.
82:9EFE   8   8   LDA #$01
82:9F00   8   8   STA $2F           ; Set terrain byte one.
82:9F02   8   8   JSL $8491BE       ; Resolve terrain after movement.
82:9F06   8   8   JSL $848EEA       ; Advance the exposed script.
82:9F0A   8   8   BRA $82:9F14      ; Skip the ordinary delay initializer.
```

### 82:9F0C

Start the three-update delay.

```asm
; Source    M   X   Instruction       Interpretation
82:9F0C   8   8   INC $3B           ; Increment the previously zero pending byte.
82:9F0E   8   8   LDA #$03
82:9F10   8   8   STA $34           ; Store three, without decrementing it during this call.
82:9F12   8   8   SEP #$10          ; Ensure byte indices before returning.
82:9F14   8   8   RTS               ; Return to the root, which can still accept damage or a hazard.
```

### 82:9F15

Count down and release the actor on expiration.

```asm
; Source    M   X   Instruction       Interpretation
82:9F15   8   8   DEC $34           ; Decrement one byte.
82:9F17   8   8   BNE $82:9F31      ; A remaining count returns to the root with the exit latch clear.
82:9F19   8   8   LDA #$01
82:9F1B   8   8   STA $3D           ; Mark destruction complete before the effect call.
82:9F1D   8   8   JSL $84A4AB       ; Request the common destruction effect.
82:9F21   8   8   JSL $828387       ; Release the linked placement. The service clears +$00..03 and +$0E..0F, preserving +$3D and +$3E, and leaves 16-bit X.
```

### 82:9F25

Honor the hazard suppression byte after release.

```asm
; Source    M   X   Instruction       Interpretation
82:9F25   8  16   SEP #$10          ; Narrow indices again.
82:9F27   8   8   LDA $3E
82:9F29   8   8   BNE $82:9F31      ; A nonzero +$3E skips the item request.
82:9F2B   8   8   LDA #$01
82:9F2D   8   8   JSL $84A37F       ; Otherwise request native drop row one.
82:9F31   8   8   RTS               ; The root sees +$3D set on expiration and exits.
```

### 82:9F32

Select initial horizontal motion by integer X.

```asm
; Source    M   X   Instruction       Interpretation
82:9F32   8   8   REP #$20
82:9F34  16   8   LDA $0BAD         ; Read the integer player X word.
82:9F37  16   8   SEC
82:9F38  16   8   SBC $05           ; Subtract the actor X.
82:9F3A  16   8   BCS $82:9F41      ; No borrow includes equality and takes the rightward path.
82:9F3C  16   8   LDA #$0000        ; Return zero without clearing the existing facing bit.
82:9F3F  16   8   BRA $82:9F48      ; Join the width reset.
```

### 82:9F41

Set facing on the rightward branch.

```asm
; Source    M   X   Instruction       Interpretation
82:9F41  16   8   LDA $11
82:9F43  16   8   ORA #$0040        ; Set bit 6 of the low byte, preserving the adjacent high byte.
82:9F46  16   8   STA $11           ; The nonzero result supplies Z clear to the caller.
82:9F48  16   8   SEP #$20          ; Restore byte A without changing Z.
82:9F4A   8   8   RTS
```

### 84:9AAB

Classify the raw surface byte.

```asm
; Source    M   X   Instruction       Interpretation
84:9AAB   8   8   LDA #$00
84:9AAD   8   8   LDX $2E           ; Load the byte below the wheel.
84:9AAF   8   8   BNE $84:9AB4      ; Test nonzero codes against successive thresholds.
84:9AB1   8   8   LDA #$04          ; Zero maps directly to nonslope grade four.
84:9AB3   8   8   RTL
```

### 84:9AB4

Test the first class boundary.

```asm
; Source    M   X   Instruction       Interpretation
84:9AB4   8   8   CPX #$03
84:9AB6   8   8   BPL $84:9AB9      ; BPL tests bit 7 of the byte difference, not unsigned carry. Codes $83 through $FF also return grade zero.
84:9AB8   8   8   RTL
```

### 84:9AB9

Test the second boundary.

```asm
; Source    M   X   Instruction       Interpretation
84:9AB9   8   8   INC A             ; Raise grade to one.
84:9ABA   8   8   CPX #$05
84:9ABC   8   8   BPL $84:9ABF      ; Continue if the low-byte difference against five is nonnegative.
84:9ABE   8   8   RTL
```

### 84:9ABF

Test the third boundary.

```asm
; Source    M   X   Instruction       Interpretation
84:9ABF   8   8   INC A             ; Grade two applies through code eight.
84:9AC0   8   8   CPX #$09
84:9AC2   8   8   BPL $84:9AC5      ; Continue at code nine.
84:9AC4   8   8   RTL
```

### 84:9AC5

Test the last slope boundary.

```asm
; Source    M   X   Instruction       Interpretation
84:9AC5   8   8   INC A             ; Grade three covers nine through twelve.
84:9AC6   8   8   CPX #$0D
84:9AC8   8   8   BPL $84:9ACB      ; Continue to grade four for the remaining admitted range.
84:9ACA   8   8   RTL
```

### 84:9ACB

Finish the raw nonslope category.

```asm
; Source    M   X   Instruction       Interpretation
84:9ACB   8   8   INC A             ; Return four for raw codes $0D through $82.
84:9ACC   8   8   RTL
```

### 84:9ACD

Orient the raw grade by velocity.

```asm
; Source    M   X   Instruction       Interpretation
84:9ACD   8   8   LDA $1B
84:9ACF   8   8   ORA $1A
84:9AD1   8   8   BEQ $84:9AEB      ; A zero word uses facing instead of velocity sign.
84:9AD3   8   8   JSL $849AAB       ; Classify +$2E.
84:9AD7   8   8   CMP #$04
84:9AD9   8   8   BNE $84:9AE2      ; Invert slope grades separately.
84:9ADB   8   8   BIT $1B
84:9ADD   8   8   BPL $84:9AE1      ; A nonnegative velocity keeps nonslope grade four.
84:9ADF   8   8   LDA #$05          ; Negative motion yields five.
84:9AE1   8   8   RTL
```

### 84:9AE2

Remap moving slope grades.

```asm
; Source    M   X   Instruction       Interpretation
84:9AE2   8   8   BIT $1B
84:9AE4   8   8   BMI $84:9AEA      ; Negative VX preserves the raw category.
84:9AE6   8   8   TAX
84:9AE7   8   8   LDA $BB9A,X       ; Nonnegative moving VX indexes $86:BB9A with the raw grade, exchanging zero with one and two with three.
84:9AEA   8   8   RTL
```

### 84:9AEB

Handle zero horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
84:9AEB   8   8   JSL $849AAB       ; Classify before reading facing.
84:9AEF   8   8   CMP #$04
84:9AF1   8   8   BNE $84:9AFA      ; Slopes use the four-entry lookup path.
84:9AF3   8   8   BIT $11
84:9AF5   8   8   BVS $84:9AF9      ; A set facing bit preserves four.
84:9AF7   8   8   LDA #$05          ; Otherwise return five.
84:9AF9   8   8   RTL
```

### 84:9AFA

Remap stationary slope grades.

```asm
; Source    M   X   Instruction       Interpretation
84:9AFA   8   8   BIT $11
84:9AFC   8   8   BVC $84:9B02      ; Bit 6 clear leaves the category unchanged.
84:9AFE   8   8   TAX
84:9AFF   8   8   LDA $BB9A,X       ; Bit 6 set reads the same reversal table.
84:9B02   8   8   RTL
```

## Sources

- `docs/enemies/native/spiky-controller.md`
- `docs/enemies/native/spiky-source.json`
- `docs/parity/x1-intro/spiky.md`
- `XSharpShared/Engine/Enemies/X1/X1SpikyControl.cs`
- `XSharp/Engine/Entities/Enemies/Spiky.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Tests/X1SpikyControlTests.cs`
- `XSharp.Tests/SpikyNativeTests.cs`
- `docs/levels/entity-proximity-activation.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`
- `tools/parity/test_x1_motion_rows.py`

## Open questions

- The Intro comparison used USA Rev 1 at $82:9BD2. This listing checks USA 1.0 at $82:9BCB. No live capture, C# replay or timing comparison was run. Static placements do not prove camera admission or a free slot.
- Native grading can write +$02 on a bare wheel, while X1SpikyControl.UpdateSlope guards the write with !Bare. The native bare handler ignores +$02, so this is a state-byte discrepancy without a demonstrated motion difference.
- Native first dispatch can reach the $3F probe after initial terrain resolution. X1SpikyControl.Initialize grades the surface without that probe. Advance performs it before the host checks the viewport and weapons. The native weapon pass runs before retirement and the probe runs after it. Test simultaneous hazard, weapon and boundary cases, including an initial hazard. The existing hazard fixture first calls Advance.
- For an exposed $01 update with contact but no floor, let u and v be incoming VX and upward VY in subpixels. Before collision and wrap, the two integrations give rightward-facing displacement (2u-5, -2v+192) or leftward-facing displacement (2u+5, -2v+576) in screen axes. Both use the same pre-update collision snapshot. Actual terrain can subsequently correct either position.
- The retained speed recovery is asymmetric at equality. Reaching -384 on the left resets mode immediately, while reaching +384 on the right keeps recovery until a later undershoot. The word reset also clears +$3A. X1SpikyControl.Roll models the threshold asymmetry but does not explicitly clear its direction field there. New slope setup normally replaces the field.
- The body calls the shared destruction service and requests drop row one only when permitted. No separate projectile or attached child is allocated by these instructions. The collision helpers, effect lifetime and drop success are outside this review.
- The shared selector also feeds $81:9960. A separate player probe varies 17 terrain codes, three initial velocities and both pose and facing bits. Raw $82 still gives grade 4 while $83 and $FF take the first negative subtraction at $84:9AB6. The actor motion itself is outside that comparison.
