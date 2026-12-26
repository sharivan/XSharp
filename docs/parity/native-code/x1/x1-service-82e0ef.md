# X1 — Bosspider route probes, bridge rows and turn decisions

$82:E0EF at headerless file offset $0160EF. The X1 USA boss moves on one axis, advances its script, then samples a material 16 pixels above its new integer position. The sample trails horizontal motion by eight pixels. Fresh $14 and $16 select right and left from descent. Either fresh endpoint during traversal resumes descent. The previous material is replaced on every sample. The launch check follows this decision, so it can preserve a turn made on that update. A separate route generator seeded with 8 tests the row sign before decrementing. It makes nine random draws and nine effect allocation attempts in a completed loop, including one with row $FF. A successful final allocation reads Y=$0855 outside the eight ordinary row words. The ordinary enemy pass and prior Bosspider review establish A8/X8 for combat dispatch. Absolute ROM data reads assume the usual DBR $86. The two movement helpers preserve status, and the sample wrapper restores P before returning the low material byte. The stage $09 CPU replay from $82:DB76 reaches the ninth effect at t191, writes its four map words at t196 and changes them again at t373 on the unhit route. The tested room has six turns with all slots available and none with a full short pool.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bosspider direct page | +$02 | 1 | Battle step in bytes. $04 descends, $06 traverses and $10 bypasses the endpoint sample at the bottom. The effect checks step $0C separately. | `82:DC63`, `82:DDB5`, `82:DDDD`, `82:E12A`, `82:E132`, `82:E14C`, `82:E162`, `82:E2F4` |
| Bosspider direct page | +$05 | 2 | Integer X in world pixels. A new cycle sets a lane coordinate. The probe reads relative to this word through the actor sampler. | `82:DD13`, `82:E111` |
| Bosspider direct page | +$08 | 2 | Integer world Y in pixels. Compare after downward integration. | `82:DDD2`, `82:DDD4` |
| Bosspider direct page | +$1A | 2 | Signed horizontal 8.8 velocity. The sign sets the direction of the eight-pixel probe displacement. A turn back to descent clears both bytes. | `82:DBCB`, `82:E0F1`, `82:E13B`, `82:E159`, `82:E166` |
| Bosspider direct page | +$1C | 2 | Signed upward 8.8 speed. The downward value is retained while the horizontal-only integrator is selected. | `82:DD1E`, `82:DDEE`, `82:E171` |
| Bosspider direct page | +$27 | 1 | Health. The low seven bits select a speed band on route setup. | `82:DCEA`, `82:DCEC` |
| Bosspider direct page | +$29 | 1 | Signed horizontal probe offset in pixels. Rightward motion samples -8, leftward +8 and stationary X uses zero. | `82:E0FB`, `82:E104`, `82:E10B` |
| Bosspider direct page | +$2A | 1 | Signed vertical offset $F0 means 16 pixels above the integer origin. | `82:E10F` |
| Bosspider direct page | +$2F | 1 | Shared travel countdown reloaded to four before the decrement. | `82:DDC4`, `82:DDC6`, `82:DE0A`, `82:DE0C` |
| Bosspider direct page | +$35 | 1 | Countdown reused across preparation, preview and bottom phase. Preview tests zero before decrementing. | `82:DD24`, `82:DDA7`, `82:DDAA`, `82:DDAE`, `82:DDE7` |
| Bosspider direct page | +$3A | 1 | Current bridge candidate and selected index 0 through 2. Initial $80 selects a two-bit draw. Later choices use one bit. | `82:DE7B`, `82:DD3A`, `82:DD58`, `82:DD6F`, `82:DD78`, `82:DD87`, `82:DD90`, `82:E1C4` |
| Bosspider direct page | +$3B | 1 | Row counter initialized to 8. Test sign first, decrement next, then zero-extend for the Y lookup. Final index is 255. | `82:DE81`, `82:DD31`, `82:DD38`, `82:E1D1`, `82:E1D3` |
| Bosspider direct page | +$3C | 1 | Previous chosen bridge, initially $80. Stores the remapped index before requesting a slot. | `82:DE7D`, `82:DD5A`, `82:DD60`, `82:DD71`, `82:DD7A`, `82:DD89`, `82:DD92`, `82:DD99` |
| Bosspider direct page | +$3D | 1 | Most recently sampled material, including ignored and repeated values. Only a changed endpoint can turn the boss. | `82:DBD5`, `82:E119`, `82:E128`, `82:E142`, `82:E178` |
| Bosspider direct page | +$3E | 1 | Latched byte offset 0, 2 or 4 into three speed words. Turn handlers reuse the same offset. | `82:DBD7`, `82:DCF8`, `82:DCFD`, `82:DD04`, `82:E136`, `82:E150`, `82:E168` |
| ROM data bank $86 | $D65C | 8 | Four little-endian world X words. From right to left the coordinates are $16C8, $1698, $1668, $1638. | `82:DD10` |
| ROM data bank $86 | $D68C | 6 | Bridge center X words $1650, $1680, $16B0, indexed by twice the selected bridge number. | `82:E1CB` |
| ROM data bank $86 | $D692 | 16 | Eight ordinary row Y words from 299 through 411 at 16-pixel intervals. The final $FF index goes beyond these entries. | `82:E1D8` |
| ROM data bank $86 | $D890 | 2 | Word $0855 fetched by the same indexed load when the row underflows and allocation succeeds. Its independent purpose at this address is unknown. | `82:E1D8` |
| ROM data bank $86 | $D6A2 | 6 | Three unsigned speed magnitudes $0400, $0500, $0600 in 8.8 units for HP 16 or higher, 8 through 15, and below 8. | `82:DD17`, `82:E138`, `82:E152`, `82:E16A` |
| Bridge effect slot | +$01 | 1 | Even byte offset 0, 2, 4 or 6 into the effect dispatch table. | `82:E28B`, `82:E2B4`, `82:E2C8`, `82:E308` |
| Bridge effect slot | +$0C | 2 | Low WRAM address of the boss slot. Read the owner step at +$02 for the stage request and primary state at +$01 for cleanup. | `82:E1DF`, `82:E292`, `82:E2F2` |
| Bridge effect slot | +$1A | 2 | Saved integer anchor X, equal to center X minus 32 pixels. | `82:E2D5`, `82:E30C` |
| Bridge effect slot | +$1C | 2 | Saved integer anchor Y, equal to row Y. | `82:E2DC`, `82:E311` |
| Low WRAM | $002C | 4 | Two consecutive X and Y coordinate words passed to the stage command entry. The second request reuses the first anchor. | `82:E2D2`, `82:E2D9`, `82:E30E`, `82:E313` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:DCD8` | `EA DC` | `82` | `82:DCEA` | `82:DC65` | Step 0 latches the speed and starting lane. |
| `82:DCDA` | `31 DD` | `82` | `82:DD31` | `82:DC65` | Step 2 constructs bridge rows. |
| `82:DCDC` | `B8 DD` | `82` | `82:DDB8` | `82:DC65` | Step 4 integrates vertical motion. |
| `82:DCDE` | `FE DD` | `82` | `82:DDFE` | `82:DC65` | Step 6 integrates horizontal motion. |
| `82:DCE0` | `1D DE` | `82` | `82:DE1D` | `82:DC65` | Step 8 handles preparation and eventually seeds row selection. |
| `82:DCE6` | `AA DD` | `82` | `82:DDAA` | `82:DC65` | Step $0E counts down to the first descent. |
| `80:F447` | `77 F5` | `80` | `80:F577` | `80:D36F` | Effect type $3C selects the word at $F3CF plus twice the ID. |
| `82:E2A4` | `AC E2` | `82` | `82:E2AC` | `82:E28D` | Effect step 0 initializes the sequence. |
| `82:E2A6` | `BB E2` | `82` | `82:E2BB` | `82:E28D` | Step 2 waits before the first stage command. |
| `82:E2A8` | `F0 E2` | `82` | `82:E2F0` | `82:E28D` | Step 4 monitors owner step $0C. |
| `82:E2AA` | `27 E3` | `82` | `82:E327` | `82:E28D` | Step 6 waits for release. |
| `82:DDF8` | `EF E0` | `82` | `82:E0EF` | `82:DDF7` | Sample after vertical movement below the bottom threshold. |
| `82:DE17` | `EF E0` | `82` | `82:E0EF` | `82:DE16` | Sample after horizontal movement. |
| `82:E112` | `A0 90 84` | encoded | `84:90A0` | `82:E111` | Actor-relative material query. |
| `82:DDC9` | `5D 82 82` | encoded | `82:825D` | `82:DDC8` | Apply vertical integration only. |
| `82:DE0F` | `3E 82 82` | encoded | `82:823E` | `82:DE0E` | Apply horizontal integration only. |
| `82:DD4C` | `86 90 84` | encoded | `84:9086` | `82:DD4B` | Draw once per loop body before allocation. |
| `82:DD9C` | `B2 E1` | `82` | `82:E1B2` | `82:DD9B` | Try to allocate the current bridge. |
| `82:E1B5` | `D3 82 82` | encoded | `82:82D3` | `82:E1B4` | Find a free small effect slot. |
| `80:F578` | `8B E2 82` | encoded | `82:E28B` | `80:F577` | Enter the route effect controller. |
| `82:E2E5` | `11 80 84` | encoded | `84:8011` | `82:E2E4` | Request stage command zero at the stored anchor. |
| `82:E31D` | `11 80 84` | encoded | `84:8011` | `82:E31C` | Request stage command one at the same anchor. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:D65C` | `03565C` | `82:DD10` | 4 | 2 | 2 | 8 | Right-to-left lane positions. The isolated $82:DCEA test uses native RNG with seeds zero through three. |
| `86:D68C` | `03568C` | `82:E1CB` | 3 | 2 | 2 | 6 | All three horizontal centers are visited on the first nine-effect allocation. |
| `86:D692` | `035692` | `82:E1D8` | 8 | 2 | 2 | 16 | The generator visits the eight normal words in descending order. |
| `86:D890` | `035890` | `82:E1D8` | 1 | 2 | 2 | 2 | Operand `86:D692`, first byte index 510. Row $FF separately reaches $86:D890. No intervening bytes are counted. |
| `86:D6A2` | `0356A2` | `82:DD17` | 3 | 2 | 2 | 6 | Magnitudes for the three HP bands. Only low-seven HP matters. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:DBCB

Initialize the movement and material history.

```asm
; Source    M   X   Instruction       Interpretation
82:DBCB  16   8   STZ $1A           ; Zero 16-bit horizontal speed in the boss setup.
82:DBCD  16   8   SEP #$20          ; Narrow A before writing one-byte state fields.
82:DBCF   8   8   LDA #$02
82:DBD1   8   8   STA $01
82:DBD3   8   8   STZ $02           ; Select the first battle step for the upcoming cycle.
82:DBD5   8   8   STZ $3D           ; Initialize the last material to zero.
82:DBD7   8   8   STZ $3E           ; Initialize the speed offset to zero.
```

### 82:DC63

Select a battle handler by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
82:DC63   8   8   LDX $02           ; Read the current battle step with 8-bit indexes.
82:DC65   8   8   JSR ($DCD8,X)     ; The program-bank word table starts at $82:DCD8. The selected routine returns to $82:DC68.
```

### 82:DCEA

Latch the travel speed band.

```asm
; Source    M   X   Instruction       Interpretation
82:DCEA   8   8   LDA $27
82:DCEC   8   8   AND #$7F          ; Ignore the health high bit. The remaining range 0 through 127 makes both sign tests unambiguous.
82:DCEE   8   8   CMP #$10
82:DCF0   8   8   BPL $82:DCFD      ; At least 16 HP takes offset zero.
82:DCF2   8   8   CMP #$08
82:DCF4   8   8   BPL $82:DD02      ; 8 through 15 HP takes offset two.
82:DCF6   8   8   LDA #$04
82:DCF8   8   8   STA $3E           ; Below 8 HP use offset four.
82:DCFA   8   8   JMP $DD06         ; Join the common lane selection.
```

### 82:DCFD

Use the slowest speed.

```asm
; Source    M   X   Instruction       Interpretation
82:DCFD   8   8   STZ $3E           ; Store byte offset 0, selecting four pixels per update.
82:DCFF   8   8   JMP $DD06         ; All bands share the same random lane choice.
```

### 82:DD02

Use the middle speed.

```asm
; Source    M   X   Instruction       Interpretation
82:DD02   8   8   LDA #$02
82:DD04   8   8   STA $3E           ; Store byte offset 2, selecting five pixels per update.
```

### 82:DD06

Seed the lane, downward motion and preparation state.

```asm
; Source    M   X   Instruction       Interpretation
82:DD06   8   8   JSL $849086       ; Request a random value after latching the speed band.
82:DD0A   8   8   AND #$03          ; Low two bits select one of four lanes, doubled for word indexing.
82:DD0C   8   8   ASL A
82:DD0D   8   8   TAX
82:DD0E   8   8   REP #$20
82:DD10  16   8   LDA $D65C,X       ; The lane words in bank $86 run right to left.
82:DD13  16   8   STA $05           ; Write the integer world X.
82:DD15  16   8   LDX $3E           ; Read the latched offset with 8-bit X even though A is wide.
82:DD17  16   8   LDA $D6A2,X       ; Read a positive speed in 8.8 units.
82:DD1A  16   8   EOR #$FFFF
82:DD1D  16   8   INC A
82:DD1E  16   8   STA $1C           ; Negation produces downward motion because vertical integration subtracts velocity.
82:DD20  16   8   SEP #$20
82:DD22   8   8   LDA #$30
82:DD24   8   8   STA $35           ; Initialize the countdown to 48.
82:DD26   8   8   LDA #$20
82:DD28   8   8   STA $36           ; Initialize the adjacent counter to 32.
82:DD2A   8   8   LDA #$08
82:DD2C   8   8   STA $02           ; Enter step $08 before generating any bridge row.
82:DD2E   8   8   STZ $1F           ; Clear the one-shot travel flag.
82:DD30   8   8   RTS
```

### 82:DE6D

Seed bridge generation when the preparation timer expires.

```asm
; Source    M   X   Instruction       Interpretation
82:DE6D   8   8   LDA #$00
82:DE6F   8   8   JSL $848F07       ; Load selector zero. The sequence helper restores the incoming status.
82:DE73   8   8   LDA #$02
82:DE75   8   8   STA $02           ; Schedule the route builder at step $02.
82:DE77   8   8   STZ $1E           ; Clear the preparation flag.
82:DE79   8   8   LDA #$80
82:DE7B   8   8   STA $3A           ; The initial candidate is negative.
82:DE7D   8   8   STA $3C           ; The previous bridge is also the negative sentinel $80.
82:DE7F   8   8   LDA #$08
82:DE81   8   8   STA $3B           ; Start the signed row counter at 8.
82:DE83   8   8   JMP $DE8C         ; Return without drawing a row in this handler.
```

### 82:DE8C

Return after preparing the generator.

```asm
; Source    M   X   Instruction       Interpretation
82:DE8C   8   8   RTS               ; The next battle dispatch reads step $02.
```

### 82:DD31

Check the row sign before decrement.

```asm
; Source    M   X   Instruction       Interpretation
82:DD31   8   8   LDA $3B           ; Read the current counter at each loop head.
82:DD33   8   8   BPL $82:DD38      ; BPL includes zero. The body executes for incoming 8 through 0.
82:DD35   8   8   JMP $DDA1         ; The first negative value exits to the preview delay.
```

### 82:DD38

Decrement the row and choose the first mask.

```asm
; Source    M   X   Instruction       Interpretation
82:DD38   8   8   DEC $3B           ; The row used for this pass is now 7 through 0 or $FF.
82:DD3A   8   8   LDA $3A
82:DD3C   8   8   BPL $82:DD46      ; A nonnegative prior candidate uses the one-bit mask.
82:DD3E   8   8   LDA #$03
82:DD40   8   8   STA $0000         ; Use two bits only for the initial draw.
82:DD43   8   8   JMP $DD4B         ; Continue at the single draw for this iteration.
```

### 82:DD46

Draw a candidate and recognize the first bridge.

```asm
; Source    M   X   Instruction       Interpretation
82:DD46   8   8   LDA #$01
82:DD48   8   8   STA $0000         ; Store mask 1 for all remaining draws.
82:DD4B   8   8   JSL $849086       ; One random call per iteration, including the final row $FF.
82:DD4F   8   8   AND $0000         ; Apply the chosen mask.
82:DD52   8   8   CMP #$03
82:DD54   8   8   BNE $82:DD58      ; Keep 0 through 2. The two-bit outcome 3 folds to 0.
82:DD56   8   8   LDA #$00
82:DD58   8   8   STA $3A           ; Save the candidate.
82:DD5A   8   8   LDA $3C
82:DD5C   8   8   BPL $82:DD65      ; A nonnegative previous bridge needs a no-repeat adjustment.
82:DD5E   8   8   LDA $3A
82:DD60   8   8   STA $3C           ; The first candidate is accepted directly.
82:DD62   8   8   JMP $DD9B         ; Attempt to create the corresponding effect.
```

### 82:DD65

Map choices following bridge zero.

```asm
; Source    M   X   Instruction       Interpretation
82:DD65   8   8   CMP #$00
82:DD67   8   8   BNE $82:DD7F      ; Only previous zero uses this case.
82:DD69   8   8   LDA $3A
82:DD6B   8   8   BEQ $82:DD76      ; Candidate zero maps to bridge 1.
82:DD6D   8   8   LDA #$02
82:DD6F   8   8   STA $3A           ; The other candidate maps to bridge 2.
82:DD71   8   8   STA $3C           ; Remember the actual bridge choice.
82:DD73   8   8   JMP $DD9B         ; Join the allocation attempt.
```

### 82:DD76

Choose bridge one after zero.

```asm
; Source    M   X   Instruction       Interpretation
82:DD76   8   8   LDA #$01
82:DD78   8   8   STA $3A           ; Replace the candidate with 1.
82:DD7A   8   8   STA $3C           ; Record 1 as the previous bridge.
82:DD7C   8   8   JMP $DD9B         ; Try the effect slot.
```

### 82:DD7F

Map choices following bridge one.

```asm
; Source    M   X   Instruction       Interpretation
82:DD7F   8   8   CMP #$01
82:DD81   8   8   BNE $82:DD97      ; Previous bridge 2 may take either binary candidate unchanged.
82:DD83   8   8   LDA $3A
82:DD85   8   8   BEQ $82:DD8E      ; Candidate zero after bridge 1 maps to 2.
82:DD87   8   8   STZ $3A           ; Otherwise select bridge zero.
82:DD89   8   8   STZ $3C           ; Remember zero.
82:DD8B   8   8   JMP $DD9B         ; Join the allocation attempt.
```

### 82:DD8E

Choose bridge two after one.

```asm
; Source    M   X   Instruction       Interpretation
82:DD8E   8   8   LDA #$02
82:DD90   8   8   STA $3A           ; Set the selected index to 2.
82:DD92   8   8   STA $3C           ; Remember 2.
82:DD94   8   8   JMP $DD9B         ; Try the effect slot.
```

### 82:DD97

Allocate each bridge independently.

```asm
; Source    M   X   Instruction       Interpretation
82:DD97   8   8   LDA $3A
82:DD99   8   8   STA $3C           ; Following bridge 2, record the selected binary candidate directly.
82:DD9B   8   8   JSR $E1B2         ; Every path attempts one type $3C effect. Nine requests at t191, including the ninth even when the previous eight failed.
82:DD9E   8   8   JMP $DD31         ; The unconditional loop does not stop on allocation failure.
```

### 82:DDA1

Start the route preview.

```asm
; Source    M   X   Instruction       Interpretation
82:DDA1   8   8   LDA #$0E
82:DDA3   8   8   STA $02           ; Choose preview step $0E.
82:DDA5   8   8   LDA #$3C
82:DDA7   8   8   STA $35           ; Set the remaining delay to 60.
82:DDA9   8   8   RTS
```

### 82:DDAA

Test the preview clock before decrement.

```asm
; Source    M   X   Instruction       Interpretation
82:DDAA   8   8   LDA $35
82:DDAC   8   8   BEQ $82:DDB3      ; Only a call that begins at zero sets the descent step.
82:DDAE   8   8   DEC $35           ; Decrement once per nonzero call.
82:DDB0   8   8   JMP $DDB7         ; Return even if the decrement produced zero.
```

### 82:DDB3

Arm descent.

```asm
; Source    M   X   Instruction       Interpretation
82:DDB3   8   8   LDA #$04
82:DDB5   8   8   STA $02           ; Select step $04. Motion starts when that step is dispatched.
82:DDB7   8   8   RTS
```

### 82:DDB8

Move vertically and branch at the bottom threshold.

```asm
; Source    M   X   Instruction       Interpretation
82:DDB8   8   8   LDA $2F
82:DDBA   8   8   BNE $82:DDC6      ; A pending delay skips the periodic request.
82:DDBC   8   8   LDA #$43
82:DDBE   8   8   JSL $8088CD       ; Issue the periodic movement request.
82:DDC2   8   8   LDA #$04
82:DDC4   8   8   STA $2F           ; Reload the shared countdown with 4.
82:DDC6   8   8   DEC $2F           ; Both travel directions decrement the same byte.
82:DDC8   8   8   JSL $82825D       ; Integrate only vertical motion.
82:DDCC   8   8   JSL $848EEA       ; Advance the sequence before probing.
82:DDD0   8   8   REP #$20
82:DDD2  16   8   LDA $08
82:DDD4  16   8   CMP #$01B0        ; Compare integer world Y with 432.
82:DDD7  16   8   BMI $82:DDF5      ; A negative subtraction in room range takes the material probe.
82:DDD9  16   8   SEP #$20
82:DDDB   8   8   LDA #$10
82:DDDD   8   8   STA $02           ; At the bottom set step $10. This path does not snap Y.
82:DDDF   8   8   LDA #$09
82:DDE1   8   8   JSL $848F07       ; Load selector 9.
82:DDE5   8   8   LDA #$18
82:DDE7   8   8   STA $35           ; Set countdown 24.
82:DDE9   8   8   REP #$20
82:DDEB  16   8   LDA #$0300
82:DDEE  16   8   STA $1C           ; Set positive upward velocity $0300 for subsequent motion.
82:DDF0  16   8   SEP #$20
82:DDF2   8   8   JMP $DDFA         ; Bypass the probe but retain the proximity call.
```

### 82:DDF5

Probe during descent before the launch check.

```asm
; Source    M   X   Instruction       Interpretation
82:DDF5  16   8   SEP #$20          ; The threshold branch arrives with 16-bit A. Narrow it before probing.
82:DDF7   8   8   JSR $E0EF         ; Read the material and possibly change the travel state.
82:DDFA   8   8   JSR $E0B2         ; The launch helper can save the newly selected state at $82:E0E0.
82:DDFD   8   8   RTS
```

### 82:DDFE

Move horizontally before the same two decisions.

```asm
; Source    M   X   Instruction       Interpretation
82:DDFE   8   8   LDA $2F
82:DE00   8   8   BNE $82:DE0C      ; Nonzero delay skips the periodic request.
82:DE02   8   8   LDA #$43
82:DE04   8   8   JSL $8088CD       ; Issue the same movement request.
82:DE08   8   8   LDA #$04
82:DE0A   8   8   STA $2F           ; Reload the common delay.
82:DE0C   8   8   DEC $2F           ; Decrement before horizontal integration.
82:DE0E   8   8   JSL $82823E       ; Apply X velocity only. Stored vertical speed does not move the body on this path.
82:DE12   8   8   JSL $848EEA       ; Advance the sequence.
82:DE16   8   8   JSR $E0EF         ; Probe after the move.
82:DE19   8   8   JSR $E0B2         ; A subsequent pause can preserve the new descent state.
82:DE1C   8   8   RTS
```

### 82:E0EF

Select a trailing horizontal sample from signed speed.

```asm
; Source    M   X   Instruction       Interpretation
82:E0EF   8   8   REP #$20          ; Widen A alone for the full signed X velocity.
82:E0F1  16   8   LDA $1A
82:E0F3  16   8   BMI $82:E100      ; Negative velocity samples eight pixels to the right.
82:E0F5  16   8   BEQ $82:E109      ; Zero velocity samples the current integer X.
82:E0F7  16   8   SEP #$20
82:E0F9   8   8   LDA #$F8
82:E0FB   8   8   STA $29           ; Positive velocity stores $F8, the signed byte -8.
82:E0FD   8   8   JMP $E10D         ; Use the common Y offset.
```

### 82:E100

Probe behind a leftward move.

```asm
; Source    M   X   Instruction       Interpretation
82:E100  16   8   SEP #$20
82:E102   8   8   LDA #$08
82:E104   8   8   STA $29           ; Store +8 in the signed probe byte.
82:E106   8   8   JMP $E10D         ; Join the common Y setup.
```

### 82:E109

Center the descent probe.

```asm
; Source    M   X   Instruction       Interpretation
82:E109  16   8   SEP #$20
82:E10B   8   8   STZ $29           ; Clear the horizontal offset.
```

### 82:E10D

React only to fresh endpoint materials.

```asm
; Source    M   X   Instruction       Interpretation
82:E10D   8   8   LDA #$F0
82:E10F   8   8   STA $2A           ; Set the signed Y offset to -16 pixels.
82:E111   8   8   JSL $8490A0       ; The actor-relative map helper sign-extends both offset bytes and returns the material in 8-bit A.
82:E115   8   8   CMP #$15
82:E117   8   8   BEQ $82:E176      ; Material $15 always takes the record-only path.
82:E119   8   8   CMP $3D
82:E11B   8   8   BEQ $82:E176      ; The previous sample suppresses a repeat, including repeated endpoint values.
82:E11D   8   8   CMP #$14
82:E11F   8   8   BEQ $82:E128      ; A fresh $14 takes the positive-X branch.
82:E121   8   8   CMP #$16
82:E123   8   8   BEQ $82:E140      ; A fresh $16 takes the negative-X branch.
82:E125   8   8   JMP $E176         ; Every other value also replaces the last sample.
```

### 82:E128

Start rightward travel or leave traversal.

```asm
; Source    M   X   Instruction       Interpretation
82:E128   8   8   STA $3D           ; Cache $14 before inspecting the battle step.
82:E12A   8   8   LDA $02
82:E12C   8   8   CMP #$04
82:E12E   8   8   BNE $82:E15E      ; Any step other than descent takes the shared downward turn.
82:E130   8   8   LDA #$06
82:E132   8   8   STA $02           ; Change descent to horizontal step $06.
82:E134   8   8   REP #$20
82:E136  16   8   LDX $3E           ; Use the latched speed offset.
82:E138  16   8   LDA $D6A2,X       ; Read the positive word directly.
82:E13B  16   8   STA $1A           ; Set positive X velocity without clearing Y velocity or snapping position.
82:E13D  16   8   JMP $E17A         ; Return through the common width restoration.
```

### 82:E140

Start leftward travel or leave traversal.

```asm
; Source    M   X   Instruction       Interpretation
82:E140   8   8   SEP #$20          ; The t294 fixture records this turn before vertical proximity can arm the 32-count launch delay.
82:E142   8   8   STA $3D           ; Cache $16.
82:E144   8   8   LDA $02
82:E146   8   8   CMP #$04
82:E148   8   8   BNE $82:E15E      ; Any step other than descent uses the same exit to downward motion.
82:E14A   8   8   LDA #$06
82:E14C   8   8   STA $02           ; Change descent to step $06.
82:E14E   8   8   REP #$20
82:E150  16   8   LDX $3E
82:E152  16   8   LDA $D6A2,X       ; Read the same positive speed magnitude.
82:E155  16   8   EOR #$FFFF        ; Complement and increment to produce a negative signed word.
82:E158  16   8   INC A
82:E159  16   8   STA $1A           ; Only X velocity is replaced.
82:E15B  16   8   JMP $E17A         ; Restore the caller width.
```

### 82:E15E

Resume descent at either new endpoint.

```asm
; Source    M   X   Instruction       Interpretation
82:E15E   8   8   SEP #$20
82:E160   8   8   LDA #$04
82:E162   8   8   STA $02           ; Set battle step $04.
82:E164   8   8   REP #$20
82:E166  16   8   STZ $1A           ; Stop horizontal motion with a word store.
82:E168  16   8   LDX $3E
82:E16A  16   8   LDA $D6A2,X       ; Reload the latched magnitude without checking health again.
82:E16D  16   8   EOR #$FFFF
82:E170  16   8   INC A
82:E171  16   8   STA $1C           ; A negative 8.8 Y speed moves down under the vertical integrator.
82:E173  16   8   JMP $E17A         ; No position or fraction is adjusted on this turn.
```

### 82:E176

Remember nonturning samples too.

```asm
; Source    M   X   Instruction       Interpretation
82:E176   8   8   SEP #$20
82:E178   8   8   STA $3D           ; Store the current material. For example $14, $15, $14 permits the second $14 to turn again.
```

### 82:E17A

Normalize the probe result width.

```asm
; Source    M   X   Instruction       Interpretation
82:E17A  16   8   SEP #$20          ; The turn paths arrive with A16. The record-only path already has A8. X stayed eight bits throughout.
82:E17C   8   8   RTS               ; Return to the proximity check in the travel caller.
```

### 82:E1B2

Allocate and position a route effect.

```asm
; Source    M   X   Instruction       Interpretation
82:E1B2   8   8   REP #$10          ; Use 16-bit indexes for the slot address and doubled row offset.
82:E1B4   8  16   JSL $8282D3       ; The allocator scans 31 slots at $1928 with stride $20 and returns A8/X16.
82:E1B8   8  16   BNE $82:E1FC      ; Failure skips initialization but still returns to the next row test.
82:E1BA   8  16   INC $0000,X       ; Claim the free slot.
82:E1BD   8  16   LDA #$3C
82:E1BF   8  16   STA $000A,X       ; Assign effect $3C.
82:E1C2   8  16   REP #$20
82:E1C4  16  16   LDA $3A
82:E1C6  16  16   AND #$00FF        ; Zero-extend the selected bridge index before doubling.
82:E1C9  16  16   ASL A
82:E1CA  16  16   TAY
82:E1CB  16  16   LDA $D68C,Y       ; Three word coordinates are centered between neighboring lanes.
82:E1CE  16  16   STA $0005,X       ; Write integer X.
82:E1D1  16  16   LDA $3B
82:E1D3  16  16   AND #$00FF        ; Zero-extend the row. An underflowed $FF becomes $00FF, then $01FE after ASL.
82:E1D6  16  16   ASL A
82:E1D7  16  16   TAY
82:E1D8  16  16   LDA $D692,Y       ; The eight normal words occupy $86:D692-D6A1. Offset $01FE instead reads $86:D890, value $0855. The stage $09 foreground has a valid page-zero grid entry at this Y.
82:E1DB  16  16   STA $0008,X       ; Write the loaded Y without clamping.
82:E1DE  16  16   TDC
82:E1DF  16  16   STA $000C,X       ; TDC supplies the owner slot address.
82:E1E2  16  16   SEP #$20
82:E1E4   8  16   LDA $16
82:E1E6   8  16   STA $0016,X       ; Copy the parent sequence set.
82:E1E9   8  16   LDA $11
82:E1EB   8  16   ORA $34
82:E1ED   8  16   ORA #$0A
82:E1EF   8  16   STA $0011,X       ; Combine live flags, saved flags and mask $0A.
82:E1F2   8  16   LDA $18
82:E1F4   8  16   STA $0018,X       ; Copy the parent byte at +$18.
82:E1F7   8  16   LDA #$06
82:E1F9   8  16   STA $0012,X       ; Set the effect field at +$12 to 6.
82:E1FC   8  16   SEP #$10          ; Restore eight-bit indexes on success and failure.
82:E1FE   8   8   RTS
```

### 80:D35B

Identify the regular effect slot dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Load the first effect address.
80:D360  16   8   TCD               ; Set D to the current slot.
80:D361  16   8   SEP #$30          ; Set both widths to eight for dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive slots.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 at +$0E before invoking the effect.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the type byte to index word pointers.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Type $3C uses $80:F3CF plus $78.
80:D372   8   8   REP #$21          ; Widen A and clear carry.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance one 32-byte slot.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Loop below the exclusive end $1D08.
80:D37D  16   8   SEP #$30          ; Return with both widths at eight.
80:D37F   8   8   RTS
```

### 80:F577

Follow effect type $3C to its controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F577   8   8   JSL $82E28B       ; Keep the effect direct page and enter bank $82.
80:F57B   8   8   RTS
```

### 82:E28B

Dispatch the bridge effect and check its owner afterward.

```asm
; Source    M   X   Instruction       Interpretation
82:E28B   8   8   LDX $01
82:E28D   8   8   JSR ($E2A4,X)     ; Effect +$01 selects one of four program-bank words.
82:E290   8   8   REP #$10
82:E292   8  16   LDX $0C           ; Load the 16-bit owner slot with wide X.
82:E294   8  16   LDA $0001,X
82:E297   8  16   CMP #$06          ; Test the owner primary state, separate from its battle step.
82:E299   8  16   BNE $82:E2A1      ; Only owner state 6 takes this forced cleanup.
82:E29B   8  16   SEP #$10
82:E29D   8   8   JSL $828398       ; Clear the effect slot. With a lethal pellet at t349, all nine children execute this exit on t390, without the reversal call.
82:E2A1   8   8   SEP #$10          ; Restore eight-bit indexes after the owner check.
82:E2A3   8   8   RTL
```

### 82:E2AC

Initialize the route effect.

```asm
; Source    M   X   Instruction       Interpretation
82:E2AC   8   8   LDA #$07
82:E2AE   8   8   JSL $848F07       ; Select sequence 7.
82:E2B2   8   8   LDA #$02
82:E2B4   8   8   STA $01           ; Move to the marker wait.
82:E2B6   8   8   JSL $8280B4       ; Update the shared visibility flag.
82:E2BA   8   8   RTS
```

### 82:E2BB

Test the current marker before advancement.

```asm
; Source    M   X   Instruction       Interpretation
82:E2BB   8   8   LDA $0F
82:E2BD   8   8   BMI $82:E2C6      ; A negative marker starts the first stage command.
82:E2BF   8   8   JSL $848EEA       ; Otherwise advance once.
82:E2C3   8   8   JMP $E2EB         ; Continue to visibility handling.
```

### 82:E2C6

Request a stage update at the bridge anchor.

```asm
; Source    M   X   Instruction       Interpretation
82:E2C6   8   8   LDA #$04
82:E2C8   8   8   STA $01           ; Enter the owner wait.
82:E2CA   8   8   REP #$20
82:E2CC  16   8   LDA $05
82:E2CE  16   8   SEC
82:E2CF  16   8   SBC #$0020        ; Subtract 32 pixels from the effect center X.
82:E2D2  16   8   STA $002C         ; Publish the X argument in low WRAM.
82:E2D5  16   8   STA $1A           ; Save the same argument in the effect slot for reversal.
82:E2D7  16   8   LDA $08
82:E2D9  16   8   STA $002E         ; Publish integer Y unchanged.
82:E2DC  16   8   STA $1C           ; Retain Y in the slot.
82:E2DE  16   8   SEP #$20
82:E2E0   8   8   LDA #$00
82:E2E2   8   8   STA $0B           ; Store command index zero.
82:E2E4   8   8   JSL $848011       ; Call the stage processor with A=0 and the two coordinate arguments. Command zero runs nine times at t196, in ascending short-slot order.
82:E2E8   8   8   JMP $E2EF         ; Skip ordinary visibility handling on this transition.
```

### 82:E2EB

Complete the first marker wait.

```asm
; Source    M   X   Instruction       Interpretation
82:E2EB   8   8   JSL $8280B4       ; Update visibility on the ordinary waiting path.
82:E2EF   8   8   RTS               ; Return to the owner primary-state check.
```

### 82:E2F0

Wait for the owner battle step.

```asm
; Source    M   X   Instruction       Interpretation
82:E2F0   8   8   REP #$10
82:E2F2   8  16   LDX $0C           ; Read the owner address with 16-bit X.
82:E2F4   8  16   LDA $0002,X       ; Inspect battle step +$02 rather than primary state +$01.
82:E2F7   8  16   CMP #$0C
82:E2F9   8  16   BEQ $82:E2FE      ; Step $0C initiates the second stage command.
82:E2FB   8  16   JMP $E324         ; Otherwise return through the index-width restoration.
```

### 82:E2FE

Send a second command at the saved coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:E2FE   8  16   SEP #$10          ; The owner comparison used X16. Return to X8 for the animation call.
82:E300   8   8   LDA #$08
82:E302   8   8   JSL $848F07       ; Select sequence 8.
82:E306   8   8   LDA #$06
82:E308   8   8   STA $01           ; Set the final effect step to 6.
82:E30A   8   8   REP #$20
82:E30C  16   8   LDA $1A
82:E30E  16   8   STA $002C         ; Restore the saved anchor X.
82:E311  16   8   LDA $1C
82:E313  16   8   STA $002E         ; Restore the saved anchor Y.
82:E316  16   8   SEP #$20
82:E318   8   8   LDA #$01
82:E31A   8   8   STA $0B           ; Store command index 1.
82:E31C   8   8   JSL $848011       ; The same coordinate-based stage entry receives A=1. Unhit t373 restores zero material classes. The ninth command does not restore two original zero IDs.
82:E320   8   8   JSL $8280B4       ; Update visibility.
82:E324   8   8   SEP #$10          ; The waiting branch also enters here with X16.
82:E326   8   8   RTS
```

### 82:E327

Wait for the final marker.

```asm
; Source    M   X   Instruction       Interpretation
82:E327   8   8   LDA $0F
82:E329   8   8   BMI $82:E336      ; A negative marker clears the effect.
82:E32B   8   8   JSL $848EEA       ; Otherwise advance once.
82:E32F   8   8   JSL $8280B4       ; Update visibility.
82:E333   8   8   JMP $E33A         ; Skip the release call while the marker is nonnegative.
```

### 82:E336

Release the route effect.

```asm
; Source    M   X   Instruction       Interpretation
82:E336   8   8   JSL $828398       ; Clear slot words at offsets 0, 2 and $0E.
82:E33A   8   8   RTS               ; Return to the common post-dispatch owner check.
```

## Sources

- `XSharp.Bosses.X1/Bosspider/Bosspider.cs`
- `XSharp.Tests/BosspiderRomTests.cs`
- `XSharp.Tests/BosspiderTests.cs`
- `XSharp.Tests/BosspiderParity.md`
- `docs/parity/native-code/x1/x1-bosspider.md`
- `tools/parity/test_x1_bosspider.py`
- `docs/parity/native-code/x1/x1-shared-82dfc0.md`
- `docs/parity/native-code/x1/x1-shared-82de86.md`
- `docs/parity/native-code/x1/x1-service-848000.md`
- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `docs/parity/native-layouts/x1.md`
- `docs/parity/native-map-programs/README.md`

## Open questions

- Stage $09 event 116 at $85:A05F, camera (5632, 256), player (5712, 431), RNG seed $1234. t0 starts with the first admitted regular pass. The test runs the original foreground, scheduler from $80:D233, and all bridge effect handlers. It resets queues and supplies the clock, skips player movement, and holds the camera using $1F19. The map queue reader is run independently after each update.
- Bosspider.OnWaiting generates eight planned bridges. Here nine draws and nine allocation attempts take the RNG from $366A to $E7EE, including the $FF iteration. The last effect center is (5760, 2133), its saved command anchor (5728, 2133). This selects scene (22, 8) in the 23 by 10 grid. Its real grid byte $7E:E916 selects page zero, used by 193 scene coordinates. This establishes shared storage. It does not imply collision with a playable ninth bridge.
- OnDescending and OnTraversing test spawning before their geometric turn logic. In the native t294 control the descending body reaches (5832, 369) and first reads $16. A simultaneous player Y distance of 31 arms a pause with resume offset $06. A distance of 32 leaves the turn in effect without a pause. With the distance zero for t294 only, the first subsequent horizontal step reaches X=5828 on t327.
- With nine effects, stage commands 0 and 1 each issue nine calls to $84:8011. Every call changes four map words. The ninth writes $7E:20AC..20B3. Command zero sets materials $14,$15,$15,$16 there. Command one clears the material classes but sets two nonzero map IDs over initially zero words. Both commands enqueue only 320 bytes and 16 DMA packets. Eight free slots give an identical command-zero queue and leave the ninth area untouched.
- With sufficient capacity, turns at t294, 307, 311, 323, 331 and 344 lead to (5784, 433) on t348. With zero vacancies all nine draws still occur and the first bottom contact occurs on t320 at (5832, 434). Compare trajectories from matched starting states before assigning the displacement difference to the engine.
- On a lethal pellet at t349 the owner never takes retreat step $0C. When the short sweep resumes at t390 all nine $3C effects are released without command one. All 36 changed words still contain the bridge markers at the end of this scan. Later map exchanges, rendering and live scheduler timing remain outside this test.
