# X3 — Neon Tiger traverse, wall choices and diving claw

$13:DF4B (headerless file offset $09DF4B). Stage 08 row 107 at $3C:EFC0 admits type $56 at (7632,1408). With the original foreground, a stationary player at X=7552 and a controlled first draw at t255, the four legs touch the left wall, ceiling, right wall and floor at t307, 327, 375 and 394. Starting the same choice with player X=7632 reverses facing and changes those contacts to t267, 307, 345 and 369. Action four takes just the first wall, waits for the turn and starts a 30-visit countdown. Its draw can start leg one immediately, queue a volley or select the dive. A dive lands even when all eight child slots are busy.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Neon Tiger, D=$0D18 in stage 08 | +$02 | 1 | Even combat action offset. Idle zero, traverse two, one-wall four, choice six, dive eight and volley ten. | `13:DE48`, `13:DF80`, `13:DFB5`, `13:DFD2`, `13:E040` |
| Neon Tiger, D=$0D18 in stage 08 | +$03 | 1 | Outer step in units of bytes. Four waits for a terminal marker. | `13:DF4B`, `13:DF68`, `13:DF8F`, `13:DFAC`, `13:DFEA`, `13:E033` |
| Neon Tiger, D=$0D18 in stage 08 | +$04 | 3 | Horizontal position. Dive setup reads only the integer word. | `13:DFFB`, `13:E018`, `13:E2DB` |
| Neon Tiger, D=$0D18 in stage 08 | +$07 | 3 | Vertical position in subpixels. Positive screen direction is down. | `13:E018`, `13:E2DB` |
| Neon Tiger, D=$0D18 in stage 08 | +$0F | 1 | Script flags. Sign bit signals a terminal marker. | `13:DF6B`, `13:DFAF`, `13:E03C`, `13:E2C4`, `13:E318` |
| Neon Tiger, D=$0D18 in stage 08 | +$11 | 1 | Bit 6 negates horizontal table motion. Each wall turn toggles the bit. | `13:E2A2`, `13:E31C`, `13:E320` |
| Neon Tiger, D=$0D18 in stage 08 | +$1A | 2 | Signed horizontal speed. A dive uses eight times the integer X difference in subpixels. | `13:E000`, `13:E29B`, `13:E2AF` |
| Neon Tiger, D=$0D18 in stage 08 | +$1C | 2 | Signed upward velocity. | `13:E005`, `13:E2A0` |
| Neon Tiger, D=$0D18 in stage 08 | +$1E | 1 | Vertical velocity decrement $40 on a dive. | `13:E00B`, `13:E018` |
| Neon Tiger, D=$0D18 in stage 08 | +$2B | 1 | Low two bits indicate walls. The next two are floor and ceiling. | `13:E020`, `13:E2E8`, `13:E2F0` |
| Neon Tiger, D=$0D18 in stage 08 | +$2F | 1 | Flight flag set at takeoff and cleared at contact. | `13:E2CE`, `13:E2FF` |
| Neon Tiger, D=$0D18 in stage 08 | +$39 | 1 | Wall countdown. A byte decrement from zero wraps to 255. | `13:DFBF`, `13:DFC2` |
| Neon Tiger, D=$0D18 in stage 08 | +$3A | 1 | Leg step. Zero initializes, two waits for flight, four moves and six turns. | `13:DF58`, `13:DF77`, `13:DFDC`, `13:E284`, `13:E2C0`, `13:E2CA`, `13:E2FB` |
| Neon Tiger, D=$0D18 in stage 08 | +$3B | 1 | Leg number zero through three. Also reused as claw subtype at dive landing. | `13:DF56`, `13:DF6F`, `13:DFDA`, `13:DFE7`, `13:E02C`, `13:E291`, `13:E2E3` |
| Neon Tiger, D=$0D18 in stage 08 | +$3D | 1 | Wall route flag retained for the volley. | `13:DFBB` |
| Low WRAM | $09DD | 2 | Integer X sampled once at dive setup. | `13:DFF7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:DEC2` | `4B DF` | `13` | `13:DF4B` | `13:DE4A` | Action two. Traverse four legs. |
| `13:DEC4` | `8F DF` | `13` | `13:DF8F` | `13:DE4A` | Action four. Stop at the first wall. |
| `13:DEC6` | `C2 DF` | `13` | `13:DFC2` | `13:DE4A` | Action six. Wait on the wall and choose again. |
| `13:DEC8` | `EA DF` | `13` | `13:DFEA` | `13:DE4A` | Action eight. Dive toward the sampled player X. |
| `13:DF50` | `56 DF` | `13` | `13:DF56` | `13:DF4D` | Initialize leg zero. |
| `13:DF52` | `61 DF` | `13` | `13:DF61` | `13:DF4D` | Run a leg and test completion carry. |
| `13:DF54` | `6B DF` | `13` | `13:DF6B` | `13:DF4D` | Wait for a terminal marker before advancing. |
| `13:DF94` | `9A DF` | `13` | `13:DF9A` | `13:DF91` | Initialize leg zero. |
| `13:DF96` | `A5 DF` | `13` | `13:DFA5` | `13:DF91` | Update the shared leg helper. |
| `13:DF98` | `AF DF` | `13` | `13:DFAF` | `13:DF91` | Wait for a terminal marker and start the wall timer. |
| `13:DFEF` | `F5 DF` | `13` | `13:DFF5` | `13:DFEC` | Sample the player and set initial motion. |
| `13:DFF1` | `18 E0` | `13` | `13:E018` | `13:DFEC` | Move and test the floor. |
| `13:DFF3` | `3C E0` | `13` | `13:E03C` | `13:DFEC` | Wait for the landing script. |
| `13:E289` | `91 E2` | `13` | `13:E291` | `13:E286` | Initialize velocity and optional script. |
| `13:E28B` | `C4 E2` | `13` | `13:E2C4` | `13:E286` | Wait for bit 7, then set flight. |
| `13:E28D` | `DB E2` | `13` | `13:E2DB` | `13:E286` | Move and classify terrain. |
| `13:E28F` | `18 E3` | `13` | `13:E318` | `13:E286` | Wait for the wall turn. |
| `13:DF5F` | `84 E2` | `13` | `13:E284` | `13:DF5E` | Initial leg setup tail. |
| `13:DF62` | `84 E2` | `13` | `13:E284` | `13:DF61` | Return here to inspect the leg carry. |
| `13:DF7E` | `84 E2` | `13` | `13:E284` | `13:DF7D` | Next leg setup tail. |
| `13:DF8B` | `67 B9 04` | encoded | `04:B967` | `13:DF8A` | Return to script zero. |
| `13:DFA3` | `84 E2` | `13` | `13:E284` | `13:DFA2` | Initialize the one-wall route. |
| `13:DFA6` | `84 E2` | `13` | `13:E284` | `13:DFA5` | One-wall route checks carry. |
| `13:DFC9` | `35 BE 04` | encoded | `04:BE35` | `13:DFC8` | One draw on expiry. |
| `13:DFE3` | `84 E2` | `13` | `13:E284` | `13:DFE2` | Immediate leg-one setup. |
| `13:E014` | `67 B9 04` | encoded | `04:B967` | `13:E013` | Dive setup selector. |
| `13:E019` | `F8 D6 02` | encoded | `02:D6F8` | `13:E018` | Accelerated movement. |
| `13:E01D` | `F7 C0 04` | encoded | `04:C0F7` | `13:E01C` | Terrain correction. |
| `13:E029` | `2B 80 01` | encoded | `01:802B` | `13:E028` | Landing request before child allocation. |
| `13:E02F` | `01 E4` | `13` | `13:E401` | `13:E02E` | Ground claw allocation. |
| `13:E038` | `67 B9 04` | encoded | `04:B967` | `13:E037` | Landing selector. |
| `13:E047` | `67 B9 04` | encoded | `04:B967` | `13:E046` | Reset to idle. |
| `13:E2BB` | `67 B9 04` | encoded | `04:B967` | `13:E2BA` | Optional leg setup selector. |
| `13:E2D6` | `67 B9 04` | encoded | `04:B967` | `13:E2D5` | Flight selector. |
| `13:E2DC` | `8E D7 02` | encoded | `02:D78E` | `13:E2DB` | Constant-speed movement. |
| `13:E2E0` | `F7 C0 04` | encoded | `04:C0F7` | `13:E2DF` | Terrain correction. |
| `13:E2F7` | `FF E2` | `13` | `13:E2FF` | `13:E2F6` | Wall-specific near call into common contact. |
| `13:E30A` | `2B 80 01` | encoded | `01:802B` | `13:E309` | Fourth-leg request. |
| `13:E311` | `67 B9 04` | encoded | `04:B967` | `13:E310` | Contact selector. |
| `13:E325` | `67 B9 04` | encoded | `04:B967` | `13:E324` | Turn selector. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:ECAB` | `036CAB` | `13:E298`, `13:E29D` | 4 | 4 | 2 + 2 | 16 | Four signed pairs in units of 1/256 pixel. Before horizontal negation the pixel pairs are (-4,2), (-2,4), (-4,-2) and (-2,-4) with upward-positive Y. |
| `06:ECBB` | `036CBB` | `13:E2B5` | 4 | 1 | 1 | 4 | Leg setup selectors 3, 9, 0, 9. Zero retains the old script. |
| `06:ECBF` | `036CBF` | `13:E2D2` | 4 | 1 | 1 | 4 | Flight selectors 5, 5, 6, 6. |
| `06:ECC3` | `036CC3` | `13:E30D` | 4 | 1 | 1 | 4 | Contact selectors 7, 10, 7, 12. |
| `06:ECD7` | `036CD7` | `13:DFCF` | 4 | 1 | 1 | 4 | Wall choices indexed by A & 3. Byte offsets 2, 10, 8 and 10. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:DE48

Select one combat action before the hit scan.

```asm
; Source    M   X   Instruction       Interpretation
13:DE48   8   8   LDX $02           ; M8/X8, binary arithmetic, DBR=$06. D=$0D18 in the stage 08 probe. The even offset selects a bank $13 near address.
13:DE4A   8   8   JSR ($DEC0,X)     ; The saved return is to $DE4D. An action can tail-jump through several layers and still return directly to the hit scan.
```

### 13:DF4B

Action two. Dispatch the outer step.

```asm
; Source    M   X   Instruction       Interpretation
13:DF4B   8   8   LDX $03           ; Read +$03 directly as a byte offset. Leg number and leg step have separate storage.
13:DF4D   8   8   JMP ($DF50,X)
```

### 13:DF56

Begin the first leg.

```asm
; Source    M   X   Instruction       Interpretation
13:DF56   8   8   STZ $3B           ; Clear leg and leg step together. The idle decision did not clear +$3A.
13:DF58   8   8   STZ $3A
13:DF5A   8   8   LDA #$02
13:DF5C   8   8   STA $03
13:DF5E   8   8   JMP $E284         ; Tail-enter the leg helper in this visit. There is no check of its returned carry here.
```

### 13:DF61

Call the leg helper on every active visit.

```asm
; Source    M   X   Instruction       Interpretation
13:DF61   8   8   JSR $E284         ; Preserve a near return to $DF64.
13:DF64   8   8   BCC $13:DF6A      ; C=0 retains step two. A wall contact clears carry again before returning.
13:DF66   8   8   LDA #$04
13:DF68   8   8   STA $03           ; C=1 selects step four on an odd-leg contact or a completed even-leg turn.
13:DF6A   8   8   RTS
```

### 13:DF6B

Wait for bit 7 and advance the leg number.

```asm
; Source    M   X   Instruction       Interpretation
13:DF6B   8   8   LDA $0F
13:DF6D   8   8   BPL $13:DF6A      ; BPL tests the sign of the script byte. Bit 6 alone cannot advance the leg.
13:DF6F   8   8   INC $3B           ; Advance the zero-based leg. In the first route this executes at t320, 328, 388 and 404.
13:DF71   8   8   LDA $3B
13:DF73   8   8   CMP #$04
13:DF75   8   8   BPL $13:DF80      ; Compare with four using the sign flag. Values one to three start a new leg.
13:DF77   8   8   STZ $3A
13:DF79   8   8   LDA #$02
13:DF7B   8   8   STA $03
13:DF7D   8   8   JMP $E284         ; Dispatch its setup immediately. There is no intervening idle visit.
```

### 13:DF80

Return to idle after the fourth leg.

```asm
; Source    M   X   Instruction       Interpretation
13:DF80   8   8   STZ $02           ; Clear action, outer step, leg and leg step.
13:DF82   8   8   STZ $03
13:DF84   8   8   STZ $3B
13:DF86   8   8   STZ $3A
13:DF88   8   8   LDA #$00
13:DF8A   8   8   JSL $04B967       ; Set script zero at t404 in the left-first control and t379 in the right-first one.
13:DF8E   8   8   RTS
```

### 13:DF8F

Action four. Approach one wall.

```asm
; Source    M   X   Instruction       Interpretation
13:DF8F   8   8   LDX $03           ; Use the same outer step arrangement with a different final state.
13:DF91   8   8   JMP ($DF94,X)
```

### 13:DF9A

Start from the first leg.

```asm
; Source    M   X   Instruction       Interpretation
13:DF9A   8   8   STZ $3B           ; Clear both local fields even when a prior action left a stale step.
13:DF9C   8   8   STZ $3A
13:DF9E   8   8   LDA #$02
13:DFA0   8   8   STA $03
13:DFA2   8   8   JMP $E284         ; The setup tail is shared with action two.
```

### 13:DFA5

Wait through movement, wall contact and turn.

```asm
; Source    M   X   Instruction       Interpretation
13:DFA5   8   8   JSR $E284
13:DFA8   8   8   BCC $13:DFAE      ; The t307 contact returns clear. The t319 turn returns set.
13:DFAA   8   8   LDA #$04
13:DFAC   8   8   STA $03           ; Advance to four, leaving the leg helper at six.
13:DFAE   8   8   RTS
```

### 13:DFAF

Set the wall flag and the countdown.

```asm
; Source    M   X   Instruction       Interpretation
13:DFAF   8   8   LDA $0F
13:DFB1   8   8   BPL $13:DFAE      ; Supplied $00, $40 and $7F keep waiting. $80 and $FF both pass.
13:DFB3   8   8   LDA #$06
13:DFB5   8   8   STA $02           ; Select action six and clear the outer step.
13:DFB7   8   8   STZ $03
13:DFB9   8   8   LDA #$01
13:DFBB   8   8   STA $3D           ; Set the selector consumed by the wall volley.
13:DFBD   8   8   LDA #$1E
13:DFBF   8   8   STA $39           ; At t320 write 30. The first decrement is at t321.
13:DFC1   8   8   RTS
```

### 13:DFC2

Action six. Draw only on the byte timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
13:DFC2   8   8   DEC $39           ; The last nonzero value is one after t349. An injected zero decrements to 255.
13:DFC4   8   8   BNE $13:DFE9
13:DFC6   8   8   STZ $03
13:DFC8   8   8   JSL $04BE35       ; After 30 decrements consume one draw. Preserve the current facing.
13:DFCC   8   8   AND #$03
13:DFCE   8   8   TAX
13:DFCF   8   8   LDA $ECD7,X       ; DBR=$06 supplies the four choices. Keys one and three alias the volley.
13:DFD2   8   8   STA $02
13:DFD4   8   8   CMP #$02
13:DFD6   8   8   BNE $13:DFE5      ; Only action two starts a leg on this same visit.
13:DFD8   8   8   LDA #$01
13:DFDA   8   8   STA $3B           ; Skip leg zero. Leg one starts in the direction established by the wall turn.
13:DFDC   8   8   STZ $3A
13:DFDE   8   8   LDA #$02
13:DFE0   8   8   STA $03
13:DFE2   8   8   JMP $E284         ; Launch setup at t350, flight latch at t351 and first movement on a later visit.
```

### 13:DFE5

Leave the other choices pending.

```asm
; Source    M   X   Instruction       Interpretation
13:DFE5   8   8   LDA #$01
13:DFE7   8   8   STA $3B           ; Set +$3B to one and leave +$3A unchanged. The dive does not need a fresh leg step.
13:DFE9   8   8   RTS               ; The unexpired timer returns here as well.
```

### 13:DFEA

Action eight. Dispatch the dive.

```asm
; Source    M   X   Instruction       Interpretation
13:DFEA   8   8   LDX $03           ; Read +$03 after selection by the wall timer.
13:DFEC   8   8   JMP ($DFEF,X)
```

### 13:DFF5

Sample integer separation once and scale it into a signed movement word.

```asm
; Source    M   X   Instruction       Interpretation
13:DFF5   8   8   REP #$20
13:DFF7  16   8   LDA $09DD         ; Ignore both fractional bytes. In the wall fixture, 7552 minus 7454 gives 98.
13:DFFA  16   8   SEC
13:DFFB  16   8   SBC $05
13:DFFD  16   8   ASL A             ; Three word shifts multiply by eight with wrap. The resulting step is separation divided by 32 in pixels.
13:DFFE  16   8   ASL A
13:DFFF  16   8   ASL A
13:E000  16   8   STA $1A           ; Store $0310 in the ordinary case. Controlled deltas of -4096 and +4096 both give $8000.
13:E002  16   8   LDA #$FE00
13:E005  16   8   STA $1C           ; Upward-positive $FE00 means two pixels down before acceleration.
13:E007  16   8   SEP #$20
13:E009   8   8   LDA #$40
13:E00B   8   8   STA $1E           ; Set the vertical decrement to 64/256. This block leaves +$1F intact.
13:E00D   8   8   LDA #$02
13:E00F   8   8   STA $03
13:E011   8   8   LDA #$0B
13:E013   8   8   JSL $04B967       ; Start selector eleven. Movement begins on the next dispatch.
13:E017   8   8   RTS
```

### 13:E018

Integrate before testing the corrected terrain result.

```asm
; Source    M   X   Instruction       Interpretation
13:E018   8   8   JSL $02D6F8       ; With +$1F zero, n unobstructed steps add 784*n horizontal subpixels and 512*n + 32*n*(n+1) downward subpixels.
13:E01C   8   8   JSL $04C0F7       ; Resolve the map after movement. The 20th step at t371 lands at (7515,1447).
13:E020   8   8   LDA $2B
13:E022   8   8   BIT #$04
13:E024   8   8   BEQ $13:E03B      ; Only bit 2 advances the state. An airborne miss returns without attempting a claw.
13:E026   8   8   LDA #$73
13:E028   8   8   JSL $01802B
13:E02C   8   8   STZ $3B           ; Set the child variant to zero before checking for a free record.
13:E02E   8   8   JSR $E401         ; A free $1318 receives type $25, variant zero, step selector two and the parent address. The child has not run yet.
13:E031   8   8   LDA #$04
13:E033   8   8   STA $03           ; Advance to four even on allocation failure. No retry occurs in this action.
13:E035   8   8   LDA #$0F
13:E037   8   8   JSL $04B967       ; Start selector fifteen.
13:E03B   8   8   RTS
```

### 13:E03C

Release the dive on a terminal script marker.

```asm
; Source    M   X   Instruction       Interpretation
13:E03C   8   8   LDA $0F
13:E03E   8   8   BPL $13:E04A      ; Wait through t406 in the tested approach.
13:E040   8   8   STZ $02
13:E042   8   8   STZ $03
13:E044   8   8   LDA #$00
13:E046   8   8   JSL $04B967       ; Select idle at t407 with both action bytes cleared.
13:E04A   8   8   RTS
```

### 13:E284

Dispatch one leg step from the shared helper.

```asm
; Source    M   X   Instruction       Interpretation
13:E284   8   8   LDX $3A           ; Use even byte offset +$3A. The caller observes carry only on outer step two.
13:E286   8   8   JMP ($E289,X)
```

### 13:E291

Read one pair of velocities and an optional setup selector.

```asm
; Source    M   X   Instruction       Interpretation
13:E291   8   8   LDA $3B           ; Read the leg number 0..3. Double twice with byte A to index four-byte rows.
13:E293   8   8   ASL A
13:E294   8   8   ASL A
13:E295   8   8   TAX
13:E296   8   8   REP #$20
13:E298  16   8   LDA $ECAB,X       ; DBR=$06 supplies a signed horizontal word for clear facing bit 6.
13:E29B  16   8   STA $1A
13:E29D  16   8   LDA $ECAD,X       ; The second word is upward-positive vertical speed.
13:E2A0  16   8   STA $1C
13:E2A2  16   8   LDA $11
13:E2A4  16   8   BIT #$0040
13:E2A7  16   8   BEQ $13:E2B1      ; A clear bit leaves X velocity negative. A set bit selects the word negation.
13:E2A9  16   8   LDA $1A
13:E2AB  16   8   EOR #$FFFF
13:E2AE  16   8   INC A
13:E2AF  16   8   STA $1A
13:E2B1  16   8   SEP #$20
13:E2B3   8   8   LDX $3B
13:E2B5   8   8   LDA $ECBB,X       ; Return to an undoubled byte index. Leg two has zero here.
13:E2B8   8   8   BEQ $13:E2BE      ; For leg two retain the prior script. Both t327 and t328 finish with +$14=$BD0D and +$0F=$80.
13:E2BA   8   8   JSL $04B967
13:E2BE   8   8   LDA #$02
13:E2C0   8   8   STA $3A
13:E2C2   8   8   CLC               ; C=0 after setup. No movement yet.
13:E2C3   8   8   RTS
```

### 13:E2C4

Start flight only at a terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
13:E2C4   8   8   LDA $0F
13:E2C6   8   8   BPL $13:E2D9      ; Read N from +$0F. A nonterminal visit returns C=0 without changing the step.
13:E2C8   8   8   LDA #$04
13:E2CA   8   8   STA $3A
13:E2CC   8   8   LDA #$01
13:E2CE   8   8   STA $2F           ; Set flight before the first displacement. At t262 the position is still (7632,1447).
13:E2D0   8   8   LDX $3B
13:E2D2   8   8   LDA $ECBF,X       ; The first two legs use five and the last two use six.
13:E2D5   8   8   JSL $04B967
13:E2D9   8   8   CLC               ; Shared C=0 return for the wait and unresolved terrain paths.
13:E2DA   8   8   RTS
```

### 13:E2DB

Move and use leg parity to choose the contact axis.

```asm
; Source    M   X   Instruction       Interpretation
13:E2DB   8   8   JSL $02D78E       ; Integrate both 24-bit coordinates with no acceleration step.
13:E2DF   8   8   JSL $04C0F7       ; Update contact bits and correct the coordinates on the loaded map.
13:E2E3   8   8   LDA $3B
13:E2E5   8   8   LSR A             ; LSR puts the low leg bit into carry.
13:E2E6   8   8   BCC $13:E2F0
13:E2E8   8   8   LDA $2B
13:E2EA   8   8   BIT #$0C          ; Odd legs accept either floor or ceiling. A wall bit by itself cannot complete the leg.
13:E2EC   8   8   BEQ $13:E2D9
13:E2EE   8   8   BRA $13:E2FF      ; Tail-enter the common contact helper. Its SEC goes directly to the caller.
```

### 13:E2F0

Even legs wait for a horizontal collision and then a turn.

```asm
; Source    M   X   Instruction       Interpretation
13:E2F0   8   8   LDA $2B
13:E2F2   8   8   BIT #$03          ; Mask both wall bits. Left yields two in the first route, right yields one.
13:E2F4   8   8   BEQ $13:E2D9
13:E2F6   8   8   JSR $E2FF         ; This near call consumes the same contact result locally.
13:E2F9   8   8   LDA #$06
13:E2FB   8   8   STA $3A           ; Select the turn wait.
13:E2FD   8   8   BRA $13:E2D9      ; Branch back to CLC. Completion is deferred until the later turn.
```

### 13:E2FF

Clear flight and select the contact script.

```asm
; Source    M   X   Instruction       Interpretation
13:E2FF   8   8   STZ $2F           ; The same contact handler runs on both axes.
13:E301   8   8   LDX $3B
13:E303   8   8   CPX #$03
13:E305   8   8   BNE $13:E30D      ; Only the fourth leg issues the extra request before the table read.
13:E307   8   8   LDA #$70
13:E309   8   8   JSL $01802B
13:E30D   8   8   LDA $ECC3,X       ; Use the undoubled leg number. The two wall contacts both select seven.
13:E310   8   8   JSL $04B967
13:E314   8   8   SEC               ; Return C=1. A near caller can replace this result.
13:E315   8   8   RTS
```

### 13:E316

Keep waiting on the wall.

```asm
; Source    M   X   Instruction       Interpretation
13:E316   8   8   CLC               ; Return C=0 without reversing facing.
13:E317   8   8   RTS
```

### 13:E318

Turn exactly once at the terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
13:E318   8   8   LDA $0F
13:E31A   8   8   BPL $13:E316      ; The sign of +$0F controls the wait.
13:E31C   8   8   LDA $11
13:E31E   8   8   EOR #$40
13:E320   8   8   STA $11           ; Toggle bit 6 alone. The first route changes $29 to $69 at t319 and back at t387.
13:E322   8   8   LDA #$08
13:E324   8   8   JSL $04B967       ; Request selector eight.
13:E328   8   8   SEC               ; C=1 lets the caller write outer step four.
13:E329   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00fcb5.md`
- `docs/parity/native-code/x3/x3-shared-13ded0.md`
- `docs/parity/native-code/x3/x3-shared-13e3bf.md`
- `docs/parity/native-code/x3/x3-neon-tiger.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-25.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-placements/x3.md`
- `docs/parity/native-dispatch/x3.md`
- `tools/parity/test_x3_neon_guard.py`
- `tools/parity/test_x3_dispatch_boundaries.py`
- `tools/parity/test_x3_neon_traverse.py`
- `XSharp.Bosses.X3/Controllers/NeonTigerControl.cs`
- `XSharp.Bosses.X3/Controllers/NeonTigerTerrain.cs`
- `XSharp.Tests/X3NeonTigerControlTests.cs`

## Open questions

- The actor pass uses stage 08 foreground and marker coordinates supplied by admission(). The test sets $09D6 before each choice and keeps the player stationary. The projectile and player passes do not run. The guard test separately observes an ordinary shot against the first leg at t265.
- NeonTigerControl.Traverse and StartLeg use the same contact axes, velocity signs in screen coordinates and delayed turn. There is a narrower state representation difference. Dive passes GroundClaw directly and does not clear its public Leg property on landing. Native +$3B changes from one to zero before allocation, including the full-pool case. No change in visible behavior follows from that field alone.
- The dive probe starts with +$1F zero. The native integrator can also subtract a nonzero horizontal decrement. These visits do not show an ordinary source of a nonzero value at dive entry.
- Timing counts actor updates, beginning with marker setup at zero. A different room, player location, hit, interruption or allocation order can change the route. No full-session parity claim follows from the two trajectories.
