# X2 — Hanged Reploid release, three-hop sequence and marker-gated dwell

Entry `$01:BF9B` at file offset `$00BF9B` in the unheadered image. X2 type 3 ID $11. State $04 runs the seven steps at $01:BF63 through $01:BF3E after gravity selection. The initial fall probes before moving. Step $0A reverses this order. Floor contact outranks the side and ceiling mask. Step $06 chooses right on exact X equality, the next two hops retain that facing and the long hop waits 120 marked visits before a separate transition to step $06. The $01:BE2D animation tick follows each live step. D selects the actor, DBR=$06, M/X enter and leave the reviewed steps at 8/8. The tests use D=$0D18 and the unmodified ROM dispatch at $00:D211.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$03 | 1 | Even byte displacement in the released-state directory. | `01:BF3C`, `01:BFAB`, `01:BFB5`, `01:BFF9`, `01:C009`, `01:C040`, `01:C085`, `01:C08A` |
| Actor D | +$0F | 1 | Pre-tick animation marker. A negative byte authorizes each wait transition. | `01:BFAE`, `01:BFFC`, `01:C045` |
| Actor D | +$11 | 1 | Facing right in bit six. Reused on the second and third hops. | `01:BFBC`, `01:BFDA`, `01:C06C` |
| Actor D | +$1A | 2 | Signed 8.8 horizontal speed. Wall and other selected contacts zero both bytes. | `01:BF9D`, `01:BFC5`, `01:BFD4`, `01:C026`, `01:C028`, `01:C065`, `01:C079` |
| Actor D | +$1C | 2 | Signed 8.8 upward speed, decreasing with gravity. | `01:BF9F`, `01:BFED`, `01:C06A` |
| Actor D | +$20 | 2 | World descriptor offset $C2FE, restored before collision. | `01:C012`, `01:C016` |
| Actor D | +$2B | 1 | World contact flags. Floor $04, other tested contacts $0B. | `01:C01C`, `01:C01E`, `01:C022` |
| Actor D | +$33 | 1 | Dwell in marked visits. Zero is tested before subtracting one. | `01:C03C`, `01:C04A`, `01:C04F` |
| Actor D | +$35 | 1 | Byte displacement into the hop records, 0, 5 or 10. | `01:BFE6`, `01:C037`, `01:C052`, `01:C05D` |
| Actor D | +$3A | 2 | Copy of the initial signed horizontal speed. Later uses remain open. | `01:BFE0` |
| WRAM | $09DD | 2 | Player integer X used only for the initial aim in each cycle. | `01:BFC7`, `01:BFCA` |
| DBR $06 | $C30E + 5i | 5 | Each of three records holds a signed leftward word, an upward word and a delay byte. The initial velocity pair uses unindexed operands. | `01:BFC2`, `01:BFEA`, `01:C039`, `01:C062`, `01:C067` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:BF63` | `71 BF` | `01` | `01:BF71` | `01:BF3E` | Clear velocity and unlink support. |
| `01:BF65` | `8C BF` | `01` | `01:BF8C` | `01:BF3E` | Probe before falling. |
| `01:BF67` | `AE BF` | `01` | `01:BFAE` | `01:BF3E` | Wait for the landing marker. |
| `01:BF69` | `B8 BF` | `01` | `01:BFB8` | `01:BF3E` | Aim and prepare the first hop. |
| `01:BF6B` | `FC BF` | `01` | `01:BFFC` | `01:BF3E` | Wait for the takeoff marker. |
| `01:BF6D` | `0C C0` | `01` | `01:C00C` | `01:BF3E` | Integrate, probe, land or stop horizontally. |
| `01:BF6F` | `43 C0` | `01` | `01:C043` | `01:BF3E` | Wait for the landing marker and dwell. |
| `01:BFC3` | `0E C3` | `06` | `06:C30E` | `01:BFC2` | First leftward velocity word. |
| `01:BFEB` | `10 C3` | `06` | `06:C310` | `01:BFEA` | First upward velocity word. |
| `01:BFA6` | `90 C6 08` | encoded | `08:C690` | `01:BFA5` | Load selector three via $2F:A000 and the actor animation group. |
| `01:BFF4` | `90 C6 08` | encoded | `08:C690` | `01:BFF3` | Select animation four. The outer animation tick still runs on this visit. |
| `01:C004` | `1E 85 00` | encoded | `00:851E` | `01:C003` | Submit positional command $08 once, before step $0A. |
| `01:C00D` | `8D D9 00` | encoded | `00:D98D` | `01:C00C` | Subtract the acceleration byte from upward velocity, integrate signed horizontal and inverted upward components. |
| `01:C019` | `5E CD 08` | encoded | `08:CD5E` | `01:C018` | Resolve world contacts and update +$2B. |
| `01:C02E` | `1E 85 00` | encoded | `00:851E` | `01:C02D` | Submit positional command $09 on landing. |
| `01:C034` | `90 C6 08` | encoded | `08:C690` | `01:C033` | Select animation five before indexing the delay. |
| `01:C080` | `90 C6 08` | encoded | `08:C690` | `01:C07F` | Reinstall selector four without another player comparison. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C312` | `034312` | `01:C039` | 1 | 1 | 1 | 1 | First landing uses byte offset zero. The remaining dwell reads are grouped with the other indexed fields. |
| `06:C313` | `034313` | `01:C062`, `01:C067`, `01:C039` | 2 | 5 | 2 + 2 + 1 | 10 | Operand `06:C30E`, first byte index 5. Second and third hops. X8 selects offsets 5 and 10. Read two A16 velocities at takeoff setup and one A8 dwell on landing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:BF3C

Bind the step directory to the released actor.

```asm
; Source    M   X   Instruction       Interpretation
01:BF3C   8   8   LDX $03           ; Read the even byte as a displacement. State $04 enters here from $01:BE2A.
01:BF3E   8   8   JSR ($BF63,X)     ; After the selected RTS the caller polls receiver number six, then submits the intact contact descriptor.
```

### 01:BF94

Reuse the measured entry edge from the gravity note.

```asm
; Source    M   X   Instruction       Interpretation
01:BF94   8   8   BNE $01:BF9B      ; BIT #$04 on +$2B provides Z. A clear floor bit goes to $01:BF96 for another gravity step.
```

### 01:BF9B

First landing only, reached by the taken floor branch.

```asm
; Source    M   X   Instruction       Interpretation
01:BF9B   8   8   REP #$20          ; Clear both signed velocity words. Preserve the corrected 24-bit positions.
01:BF9D  16   8   STZ $1A
01:BF9F  16   8   STZ $1C
01:BFA1  16   8   SEP #$20
01:BFA3   8   8   LDA #$03
01:BFA5   8   8   JSL $08C690       ; Load selector three via $2F:A000 and the actor animation group.
01:BFA9   8   8   LDA #$04
01:BFAB   8   8   STA $03           ; Step four waits for a negative animation marker.
01:BFAD   8   8   RTS
```

### 01:BFAE

Gate aiming on bit seven.

```asm
; Source    M   X   Instruction       Interpretation
01:BFAE   8   8   LDA $0F           ; Read the marker before this visit advances the animation.
01:BFB0   8   8   BMI $01:BFB3      ; N clear leaves step four unchanged.
01:BFB2   8   8   RTS
```

### 01:BFB3

Select the aim step.

```asm
; Source    M   X   Instruction       Interpretation
01:BFB3   8   8   LDA #$06          ; Advance to step six without aiming until the next visit.
01:BFB5   8   8   STA $03
01:BFB7   8   8   RTS
```

### 01:BFB8

Choose horizontal speed once per three-hop cycle.

```asm
; Source    M   X   Instruction       Interpretation
01:BFB8   8   8   SEP #$20
01:BFBA   8   8   LDA #$40
01:BFBC   8   8   TRB $11           ; Clear the facing bit first. Other attributes survive.
01:BFBE   8   8   SEP #$10
01:BFC0   8   8   REP #$20
01:BFC2  16   8   LDA $C30E         ; Read the signed leftward default, -384 subpixels per update.
01:BFC5  16   8   STA $1A
01:BFC7  16   8   LDA $09DD
01:BFCA  16   8   CMP $05           ; Unsigned comparison of player X with integer actor X.
01:BFCC  16   8   BCC $01:BFDC      ; C clear leaves the negative speed. Equality takes the rightward path.
01:BFCE  16   8   LDA $1A
01:BFD0  16   8   EOR #$FFFF        ; Two’s complement makes the speed +384.
01:BFD3  16   8   INC A
01:BFD4  16   8   STA $1A
01:BFD6  16   8   SEP #$20
01:BFD8   8   8   LDA #$40
01:BFDA   8   8   TSB $11           ; Raise bit six in the byte attribute.
```

### 01:BFDC

Initialize hop zero and install the windup.

```asm
; Source    M   X   Instruction       Interpretation
01:BFDC   8   8   REP #$20          ; The left branch arrives with A16. The right branch arrives with A8. REP normalizes both.
01:BFDE  16   8   LDA $1A
01:BFE0  16   8   STA $3A           ; Save the signed initial velocity separately.
01:BFE2  16   8   SEP #$30
01:BFE4   8   8   STZ $1F           ; Clear +$1F and the byte offset into the five-byte records.
01:BFE6   8   8   STZ $35
01:BFE8   8   8   REP #$20
01:BFEA  16   8   LDA $C310         ; The first upward component is +512, before gravity.
01:BFED  16   8   STA $1C
01:BFEF  16   8   SEP #$20
01:BFF1   8   8   LDA #$04
01:BFF3   8   8   JSL $08C690       ; Select animation four. The outer animation tick still runs on this visit.
01:BFF7   8   8   LDA #$08
01:BFF9   8   8   STA $03           ; Step eight polls the new script marker.
01:BFFB   8   8   RTS
```

### 01:BFFC

Gate the jump request on the takeoff marker.

```asm
; Source    M   X   Instruction       Interpretation
01:BFFC   8   8   LDA $0F
01:BFFE   8   8   BMI $01:C001      ; N clear leaves step and command queue alone.
01:C000   8   8   RTS
```

### 01:C001

Request takeoff once.

```asm
; Source    M   X   Instruction       Interpretation
01:C001   8   8   LDA #$08
01:C003   8   8   JSL $00851E       ; Submit positional command $08 once, before step $0A.
01:C007   8   8   LDA #$0A
01:C009   8   8   STA $03           ; The following visit begins integration.
01:C00B   8   8   RTS
```

### 01:C00C

Apply gravity and motion before collision during a hop.

```asm
; Source    M   X   Instruction       Interpretation
01:C00C   8   8   JSL $00D98D       ; Subtract the acceleration byte from upward velocity, integrate signed horizontal and inverted upward components.
01:C010   8   8   LDA #$FE
01:C012   8   8   STA $20           ; Use descriptor offset $C2FE in DBR $06, center (0,0), half extents (5,16).
01:C014   8   8   LDA #$C2
01:C016   8   8   STA $21
01:C018   8   8   JSL $08CD5E       ; Resolve world contacts and update +$2B.
01:C01C   8   8   LDA $2B
01:C01E   8   8   BIT #$04
01:C020   8   8   BNE $01:C02B      ; Floor bit two takes precedence over bits selected by $0B.
01:C022   8   8   BIT #$0B
01:C024   8   8   BEQ $01:C02A      ; Z set preserves motion.
01:C026   8   8   STZ $1A           ; Clear only horizontal speed on a remaining selected contact.
01:C028   8   8   STZ $1B
01:C02A   8   8   RTS
```

### 01:C02B

Handle the floor in the moving phase.

```asm
; Source    M   X   Instruction       Interpretation
01:C02B   8   8   LDA #$09
01:C02D   8   8   JSL $00851E       ; Submit positional command $09 on landing.
01:C031   8   8   LDA #$05
01:C033   8   8   JSL $08C690       ; Select animation five before indexing the delay.
01:C037   8   8   LDX $35           ; X is a byte offset 0, 5 or 10.
01:C039   8   8   LDA $C312,X       ; The last byte of each record is a dwell of 0, 0 or 120.
01:C03C   8   8   STA $33
01:C03E   8   8   LDA #$0C
01:C040   8   8   STA $03           ; Step $0C waits for the marker, then the dwell.
01:C042   8   8   RTS
```

### 01:C043

Decrement the delay only while the marker is set.

```asm
; Source    M   X   Instruction       Interpretation
01:C043   8   8   SEP #$30
01:C045   8   8   LDA $0F
01:C047   8   8   BMI $01:C04A      ; N clear returns without decrementing.
01:C049   8   8   RTS
```

### 01:C04A

Wait while the dwell is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
01:C04A   8   8   LDA $33
01:C04C   8   8   BEQ $01:C052      ; Only a zero on entry can advance the sequence.
01:C04E   8   8   DEC A
01:C04F   8   8   STA $33           ; A transition from one to zero still consumes the visit.
01:C051   8   8   RTS
```

### 01:C052

Advance the record by five and reuse the prior facing.

```asm
; Source    M   X   Instruction       Interpretation
01:C052   8   8   LDA $35
01:C054   8   8   CMP #$0A
01:C056   8   8   BEQ $01:C088      ; The third landing returns to step six for fresh aim.
01:C058   8   8   INC A             ; Five byte increments convert offsets 0 and 5 to 5 and 10.
01:C059   8   8   INC A
01:C05A   8   8   INC A
01:C05B   8   8   INC A
01:C05C   8   8   INC A
01:C05D   8   8   STA $35
01:C05F   8   8   TAX
01:C060   8   8   REP #$20
01:C062  16   8   LDA $C30E,X       ; Load the leftward speed -384 or -768 using A16 and X8.
01:C065  16   8   STA $1A
01:C067  16   8   LDA $C310,X       ; The upward word is +512 or +896.
01:C06A  16   8   STA $1C
01:C06C  16   8   LDA $11
01:C06E  16   8   AND #$0040        ; Mask bit six of the low attribute byte. The adjacent byte does not affect the decision.
01:C071  16   8   BEQ $01:C07B      ; Z set keeps the default sign. Otherwise negate the new speed.
01:C073  16   8   LDA $1A
01:C075  16   8   EOR #$FFFF
01:C078  16   8   INC A
01:C079  16   8   STA $1A
```

### 01:C07B

Start the next windup.

```asm
; Source    M   X   Instruction       Interpretation
01:C07B  16   8   SEP #$20
01:C07D   8   8   LDA #$04
01:C07F   8   8   JSL $08C690       ; Reinstall selector four without another player comparison.
01:C083   8   8   LDA #$08
01:C085   8   8   STA $03           ; Return to marker polling at step eight.
01:C087   8   8   RTS
```

### 01:C088

End the third dwell.

```asm
; Source    M   X   Instruction       Interpretation
01:C088   8   8   LDA #$06          ; Set step six. The next visit recomputes direction, speed and record offset.
01:C08A   8   8   STA $03
01:C08C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-hanged-reploid.md`
- `docs/parity/native-code/x2/x2-pool-f653-0f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-03.md`
- `docs/parity/native-code/x2/x2-shared-01c2f6.md`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploid.cs`
- `XSharp.Tests/Fixtures/Enemies/hanged-reploid-maps.txt`
- `docs/enemies/native/hanged-reploid-validation.md`
- `XSharp.Tests/HangedReploidMotionTests.cs`
- `docs/enemies/native/captures/hanged-reploid-opening.csv`
- `docs/enemies/native/captures/hanged-reploid-opening-cues.csv`
- `tools/parity/test_x2_bank01_reploid.py`

## Open questions

- The regression replays all 1,013 visits after the initial record at frames 16683..17695. Twenty fields including the full, unmasked animation bytes, fixed-point positions, support link, anchor, velocities, contact and timers agree at every visit. All 18 actor command requests agree in frame, slot, ID and command. The input is the initial record plus captured player and camera positions, reconstructed collision cells, one occupied effect slot and the initial scene attribute. CPU dispatch computes release, allocation, motion and animation. The test clears per-pass counters before each isolated visit.
- The existing HangedReploidMotion.Advance switch agrees on the direction tie, velocity signs, marker gating and extra wait-to-restart visit. Its NormalReleaseAndHopCycleMatchesOriginalStageCapture test uses a subset of the same fields. Our independent left/right and wall controls check a map edge at X=448. Starting at X=442, the actor with vx=384 moves, corrects back to 442 with fraction 128 and stops horizontally while retaining upward 512.
- The capture covers one scene and the isolated actor. It does not establish other slope or acceleration cases, simultaneous damage, engine scheduling, graphics, audio output or a shared X1/X3 table. Only command IDs and order are compared.
