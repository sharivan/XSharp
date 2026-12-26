# X2 — Overdrive Ostrich launch width, interrupted hop and first buster response

Entry `$08:F644` at file offset `$047644` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. The action calls use M8 X8, except on a launch where $08:F644 widens both groups and restores only A. At $08:E990 the index load then consumes a word spanning hit timer +$35 and hop phase +$36. A Run after a Crystal Hunter interruption can therefore select response five for one visit at zero cooldown. Hop explicitly clears +$36 on launch. This width-specific path complements the ordinary byte-index case at $08:F66D and the attack callbacks in x2-overdrive-ostrich.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$03 | 1 | Even phase offset, two to turn, four to prepare and six to start moving. | `08:EAFC`, `08:ECA4`, `08:EB17`, `08:EB27`, `08:EB48`, `08:EB75`, `08:ECCF` |
| Type 3 ID $35 at D | +$0F | 1 | Pre-advance animation marker. Bit seven completes a pose and bit six gates a command. | `08:EB42`, `08:EB68`, `08:ECC2`, `08:F6BE` |
| Type 3 ID $35 at D | +$11 | 1 | Attribute bit six selects rightward movement. | `08:EB4A`, `08:EB4E`, `08:F655` |
| Type 3 ID $35 at D | +$1A | 2 | Horizontal velocity, signed 8.8. | `08:EB31`, `08:F666` |
| Type 3 ID $35 at D | +$1C | 2 | Upward velocity. | `08:EB33`, `08:F668` |
| Type 3 ID $35 at D | +$1E | 1 | Downward acceleration. | `08:EB3B` |
| Type 3 ID $35 at D | +$1F | 1 | Horizontal acceleration. | `08:EB37` |
| Type 3 ID $35 at D | +$20 | 2 | Combat and terrain descriptor pointer. | `08:EB5F` |
| Type 3 ID $35 at D | +$27 | 1 | Health byte used to index the speed table. | `08:F646`, `08:F648` |
| Type 3 ID $35 at D | +$28 | 1 | Masked response row. | `08:E996`, `08:E99A`, `08:E99C` |
| Type 3 ID $35 at D | +$34 | 1 | Movement countdown, initialized before the turn. | `08:EB3F` |
| Type 3 ID $35 at D | +$35 | 2 | Launch read only. The hit timer is the low byte and the independent hop phase is the high byte. | `08:E990` |
| Type 3 ID $35 at D | +$36 | 1 | The Hop launch clears its phase. The Run launch omits this store. | `08:ECD1` |
| Type 3 ID $35 at D | +$3B | 1 | Zero suppresses ordinary weapon damage during preparation. | `08:EB63`, `08:EB6E`, `08:ECBD`, `08:ECC8`, `08:E998` |
| Low WRAM | $0000 | 2 | Signed speed scratch, separate from the body direct page. | `08:F652`, `08:F659`, `08:F660`, `08:F663` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:EA56` | `FC EA` | `08` | `08:EAFC` | `08:E98B` | Run action offset 4. |
| `08:EB01` | `15 EB` | `08` | `08:EB15` | `08:EAFE` | Run phase 0. |
| `08:EB03` | `42 EB` | `08` | `08:EB42` | `08:EAFE` | Run phase 2. |
| `08:EB05` | `5A EB` | `08` | `08:EB5A` | `08:EAFE` | Run phase 4. |
| `08:EA58` | `A4 EC` | `08` | `08:ECA4` | `08:E98B` | Hop action offset 6. |
| `08:ECA9` | `15 EB` | `08` | `08:EB15` | `08:ECA6` | Hop phase 0. |
| `08:ECAB` | `42 EB` | `08` | `08:EB42` | `08:ECA6` | Hop phase 2. |
| `08:ECAD` | `BD EC` | `08` | `08:ECBD` | `08:ECA6` | Hop phase 4. |
| `08:EB5D` | `10 CF` | `06` | `06:CF10` | `08:EB5C` | Run descriptor including its distinct hit and terrain extents. |
| `08:EB1C` | `90 C6 08` | encoded | `08:C690` | `08:EB1B` | Select animation five. |
| `08:EB20` | `25 F6 08` | encoded | `08:F625` | `08:EB1F` | Test integer facing against the player. |
| `08:EB2C` | `90 C6 08` | encoded | `08:C690` | `08:EB2B` | Select animation $0D. |
| `08:EB53` | `90 C6 08` | encoded | `08:C690` | `08:EB52` | Restart the launch preparation pose. |
| `08:EB57` | `C9 F6` | `08` | `08:F6C9` | `08:EB56` | Advance the script after the marker test. |
| `08:EB66` | `BE F6` | `08` | `08:F6BE` | `08:EB65` | Test the separate bit-six command marker. |
| `08:EB71` | `44 F6` | `08` | `08:F644` | `08:EB70` | Compute the signed speed and return with X16. |
| `08:EB7A` | `90 C6 08` | encoded | `08:C690` | `08:EB79` | Select animation zero. |
| `08:EB80` | `1E 85 00` | encoded | `00:851E` | `08:EB7F` | Request command $71. |
| `08:EB84` | `C9 F6` | `08` | `08:F6C9` | `08:EB83` | Advance the script. Nonterminal visits also execute the last two instructions with byte indices. |
| `08:ECC0` | `BE F6` | `08` | `08:F6BE` | `08:ECBF` | Test marker bit six. |
| `08:ECCB` | `44 F6` | `08` | `08:F644` | `08:ECCA` | Compute speed and leave indices wide. |
| `08:ECD4` | `C9 F6` | `08` | `08:F6C9` | `08:ECD3` | Advance the animation. This is also reached with X8 on nonterminal visits. |
| `08:F6C5` | `1E 85 00` | encoded | `00:851E` | `08:F6C4` | Request command $7B. |
| `08:F6CA` | `73 C6 08` | encoded | `08:C673` | `08:F6C9` | $08:C673 preserves the incoming status via PHP and PLP. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CF24` | `034F24` | `08:F64F` | 9 | 2 | 2 | 18 | Nine signed leftward 8.8 rates addressed by HP 1..32, including the final band at 32. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:E98B

Bind the two charge words to the common dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:E98B   8   8   JSR ($EA52,X)     ; The action offset in X is four for Run and six for Hop.
```

### 08:EAFC

Straight run phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:EAFC   8   8   LDX $03           ; Read the unscaled even offset.
08:EAFE   8   8   JMP ($EB01,X)     ; Jump through the Run table in bank $08.
```

### 08:ECA4

Hopping charge phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:ECA4   8   8   LDX $03           ; The two charges share the first two phases.
08:ECA6   8   8   JMP ($ECA9,X)     ; Offset four instead selects the Hop launch.
```

### 08:EB15

Prepare a launch or choose the turn first.

```asm
; Source    M   X   Instruction       Interpretation
08:EB15   8   8   LDA #$04
08:EB17   8   8   STA $03           ; Default to phase four.
08:EB19   8   8   LDA #$05
08:EB1B   8   8   JSL $08C690       ; Select animation five.
08:EB1F   8   8   JSL $08F625       ; Test integer facing against the player.
08:EB23   8   8   BCS $08:EB2F      ; Carry set leaves the default phase in place.
08:EB25   8   8   LDA #$02
08:EB27   8   8   STA $03           ; Otherwise turn in phase two.
08:EB29   8   8   LDA #$0D
08:EB2B   8   8   JSL $08C690       ; Select animation $0D.
08:EB2F   8   8   REP #$20
08:EB31  16   8   STZ $1A           ; Clear horizontal and upward speeds.
08:EB33  16   8   STZ $1C
08:EB35  16   8   SEP #$20
08:EB37   8   8   STZ $1F           ; Clear the horizontal acceleration byte.
08:EB39   8   8   LDA #$40
08:EB3B   8   8   STA $1E           ; Set downward acceleration to 64 fixed-point units.
08:EB3D   8   8   LDA #$2D
08:EB3F   8   8   STA $34           ; Start the later movement countdown at 45.
08:EB41   8   8   RTS               ; No animation tick on this setup return.
```

### 08:EB42

Wait for the turn marker before inverting the facing.

```asm
; Source    M   X   Instruction       Interpretation
08:EB42   8   8   LDA $0F           ; Read the pre-advance marker.
08:EB44   8   8   BPL $08:EB56      ; N clear advances without changing facing.
08:EB46   8   8   LDA #$04
08:EB48   8   8   STA $03           ; Continue at phase four next time.
08:EB4A   8   8   LDA $11
08:EB4C   8   8   EOR #$40          ; Invert only bit six.
08:EB4E   8   8   STA $11
08:EB50   8   8   LDA #$05
08:EB52   8   8   JSL $08C690       ; Restart the launch preparation pose.
08:EB56   8   8   JSR $F6C9         ; Advance the script after the marker test.
08:EB59   8   8   RTS
```

### 08:EB5A

Run installs its wider box on every preparation visit.

```asm
; Source    M   X   Instruction       Interpretation
08:EB5A   8   8   REP #$20
08:EB5C  16   8   LDA #$CF10        ; Load the bank-$06 Run descriptor.
08:EB5F  16   8   STA $20           ; Replace the pointer even before the terminal marker.
08:EB61  16   8   SEP #$20
08:EB63   8   8   STZ $3B           ; Mask all weapon response bits.
08:EB65   8   8   JSR $F6BE         ; Test the separate bit-six command marker.
08:EB68   8   8   LDA $0F
08:EB6A   8   8   BPL $08:EB83      ; N clear branches directly to the animation step with byte indices.
08:EB6C   8   8   LDA #$FF
08:EB6E   8   8   STA $3B           ; Reenable the response on the launch visit.
08:EB70   8   8   JSR $F644         ; Compute the signed speed and return with X16.
```

### 08:EB73

Run terminal path, retaining word indices.

```asm
; Source    M   X   Instruction       Interpretation
08:EB73   8  16   LDA #$06
08:EB75   8  16   STA $03           ; Enter moving phase six.
08:EB77   8  16   LDA #$00
08:EB79   8  16   JSL $08C690       ; Select animation zero.
08:EB7D   8  16   LDA #$71
08:EB7F   8  16   JSL $00851E       ; Request command $71.
08:EB83   8  16   JSR $F6C9         ; Advance the script. Nonterminal visits also execute the last two instructions with byte indices.
08:EB86   8  16   RTS               ; The launch return preserves word indices.
```

### 08:ECBD

Hop retains the standing box during preparation.

```asm
; Source    M   X   Instruction       Interpretation
08:ECBD   8   8   STZ $3B           ; Mask all weapon response bits.
08:ECBF   8   8   JSR $F6BE         ; Test marker bit six.
08:ECC2   8   8   LDA $0F
08:ECC4   8   8   BPL $08:ECD3      ; N clear advances with X8.
08:ECC6   8   8   LDA #$FF
08:ECC8   8   8   STA $3B           ; Unmask on the terminal marker.
08:ECCA   8   8   JSR $F644         ; Compute speed and leave indices wide.
```

### 08:ECCD

Hop terminal path, clearing the adjacent high byte.

```asm
; Source    M   X   Instruction       Interpretation
08:ECCD   8  16   LDA #$06
08:ECCF   8  16   STA $03           ; Enter phase six.
08:ECD1   8  16   STZ $36           ; Clear the hop phase before the word read of +$35.
08:ECD3   8  16   JSR $F6C9         ; Advance the animation. This is also reached with X8 on nonterminal visits.
08:ECD6   8  16   RTS               ; Return through the common action call.
```

### 08:F6BE

Launch preparation command gate.

```asm
; Source    M   X   Instruction       Interpretation
08:F6BE   8   8   BIT $0F           ; Memory BIT copies marker bit six into V.
08:F6C0   8   8   BVC $08:F6C8      ; Skip the command if V is clear.
08:F6C2   8   8   LDA #$7B
08:F6C4   8   8   JSL $00851E       ; Request command $7B.
08:F6C8   8   8   RTS
```

### 08:F644

Four-HP speed bands with sign determined by the attribute byte.

```asm
; Source    M   X   Instruction       Interpretation
08:F644   8   8   REP #$30          ; Force both widths to sixteen.
08:F646  16  16   LDA $27           ; Read health and its neighboring response byte.
08:F648  16  16   AND #$00FF        ; Keep the full low byte of health.
08:F64B  16  16   LSR A
08:F64C  16  16   LSR A             ; The second shift gives the band.
08:F64D  16  16   ASL A             ; Double it for the word stride.
08:F64E  16  16   TAX
08:F64F  16  16   LDA $CF24,X       ; Read a signed left-facing value at DBR:$CF24 plus X.
08:F652  16  16   STA $0000         ; Save the default in absolute scratch.
08:F655  16  16   BIT $10           ; Word BIT gets V from bit six of +$11.
08:F657  16  16   BVC $08:F663      ; V clear keeps the negative table value.
08:F659  16  16   LDA $0000
08:F65C  16  16   EOR #$FFFF        ; Complement and increment for rightward motion.
08:F65F  16  16   INC A
08:F660  16  16   STA $0000
08:F663  16  16   LDA $0000
08:F666  16  16   STA $1A           ; Publish the horizontal rate.
08:F668  16  16   STZ $1C           ; No upward motion on the launch visit.
08:F66A  16  16   SEP #$20          ; Narrow only A.
08:F66C   8  16   RTS               ; Return M8 X16.
```

### 08:F6C9

Word-indexed instance of the common animation wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:F6C9   8  16   JSL $08C673       ; $08:C673 preserves the incoming status via PHP and PLP.
08:F6CD   8  16   RTS               ; The launch path retains X16.
```

### 08:E98E

Launch-specific decode through the row store.

```asm
; Source    M   X   Instruction       Interpretation
08:E98E   8  16   LDA #$0D          ; Default to normal response 13 after the action call.
08:E990   8  16   LDX $35           ; With X16 this tests the little-endian word containing hit timer and hop phase.
08:E992   8  16   BEQ $08:E996      ; Z can be set only when both bytes are zero.
08:E994   8  16   LDA #$05          ; Nonzero selects row five even after a byte timer has expired.
08:E996   8  16   STA $28           ; The row itself is still written as a byte.
08:E998   8  16   LDA $3B
08:E99A   8  16   AND $28           ; Apply the protection mask.
08:E99C   8  16   STA $28           ; Store before the ordinary contact call at $08:E99E.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `tools/parity/test_x2_boss_victory.py`
- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-pool-fa37-24.md`
- `XSharp.Bosses.X2/OverdriveTerrain.cs`
- `tools/parity/test_x2_bank08_ostrich_hop.py`

## Open questions

- windup_samples starts at the stage 7 event 99 position (6184,908), camera (6056,812), HP 24 and a player 96 pixels ahead. t0 enters phase four without moving. On t1 substitute player Y=908 and vary signed distance ahead, with player shape $09F8=$A153. Both orientations admit touch from -17 through +35 for Run and -21 through +17 for Hop, endpoints included. At +30 Run writes $09FF=$8C from 16 HP. Hop leaves 16. Both have protected row zero. The contact logic is independent of weapon admission.
- With a player held clear, t43 launches at speed magnitude 816. The signed word table uses byte HP divided by four and doubled for indexing. For HP 1..32 the magnitudes are 896 at 1..11, 856 at 12..19, 816 at 20..27 and 776 at 28..32. $08:F648 drops +$28 but retains the high bit of +$27. Do not extend this bounded table claim to a health byte still carrying the HUD flag.
- interrupted_hop_samples starts Hop facing right, $09D6=$4567, player (6280,908), empty other actors and $09CC=t. Each body call enters $00:D211. Before t44 align an initialized column-seven Crystal Hunter to the previous body origin. $08:ED60 writes two to +$36. The hit then selects recoil with HP $95. Drop that weapon and run the actual HUD clear at $00:D748 before t45. At t62 landing clears +$2F while +$36 remains two. On t127 the recoil wait gives way to Volley. The division port fixture at t167 returns (111*256)/48=592 using the immediately preceding register writes. Set player X and Y to (6280-i,908+i) for i=1..33 at t201..233, then hold.
- With small slots unscheduled, five body draws on t264..296 in steps of eight precede draw 115 on t319. Run starts turning on t320, changes facing on t339, installs $CF10 on t340 and launches on t381. At t381 the player is (6247,941) with 16 HP and no immunity. Pose two in a fresh weapon slot through $00:D0A0 yields a buster at (6272,935). The boss is (6291+192/256,921+15/256), HP 21. LDX reads $0200, selects row five and consumes the buster with raw HP $95 and zero timer. Clear only +$36 before t381 or delay only the buster until t382 and row 13 gives $94 and timer 59. Index width is 16 in the first control and eight in the second.
- recoil_samples with seed $457F also selects Run and exhibits the t381 row-five result with ordinary small-slot dispatches enabled. Seed $4567 then selects Hop instead, clears +$36 and misses this shot with the standing box. The branch depends on effect scheduling. These seeded CPU trajectories omit player physics and other actor families. Verify a natural interruption and later aligned shot in full gameplay.
- OverdriveOstrichControl.Charge matches the 32 tested speed values and clears hopStep on Hop launch. Its Run posture changes only at the terminal marker, while the native descriptor changes on entry to phase four. ReceiverRow tests protectedPose and HitTimer only. Compare the t1 contact at +30 and the t381 response independently. OverdriveOstrich.Response already distinguishes buster codes zero and one for rows five and 13.
