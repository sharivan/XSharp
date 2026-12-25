# X1 — Charged Shotgun Ice sled, movement limits and rider contact

Static X1 USA v1.0 analysis. The normal weapon pass snapshots integer coordinates before the charged sled dispatch. Phases 4, 6 and 8 consume an old rider latch, conditionally carry the player by the integer delta and compute fresh overlap. Tied depths resolve vertically. Only the top branch renews the latch. Directional caps differ at equality. With zero initial speed, uninterrupted phase 6 and no terrain correction, movement 64 displaces 1024 subpixels in magnitude. Movement 65 displaces +1024 rightward or -1040 leftward. From movement 66 both magnitudes are 1024 until acceleration is rearmed. X1ShotgunIceControl.StepSled instead adds 16 subpixels on each grounded update, and the existing test expects a magnitude of 1040 in both directions at movement 65. The README describes sustained overshoot. The native cap stores also clear the acceleration byte.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Charged sled direct page | +$00 | 1 | Weapon activity byte. The alternate pass only calls this handler for negative values. | `80:D418`, `80:D41C` |
| Charged sled direct page | +$01 | 1 | Even primary routine byte offset. Side impact and a nonzero $1F49 select $04. | `83:A398`, `83:A39A`, `83:A556` |
| Charged sled direct page | +$02 | 1 | Even phase-table offset. Formation $00, initial drop $02, waiting $04, ground $06 and subsequent fall $08. | `83:A429`, `83:A45A`, `83:A483`, `83:A4A0`, `83:A4B6`, `83:A4D8` |
| Charged sled direct page | +$04 | 3 | Little-endian 16.8 X in pixels. +$04 is the fraction. Rider displacement uses only +$05 and +$06. | `82:820D`, `82:8211`, `82:821E`, `80:D43B`, `84:AB8A` |
| Charged sled direct page | +$07 | 3 | Little-endian 16.8 Y in pixels. Screen Y increases when native vertical velocity is negative. | `82:8223`, `82:8227`, `82:823A`, `80:D43F`, `84:AB96` |
| Charged sled direct page | +$0A | 1 | Weapon ID doubled before the first dispatch. The charged Shotgun Ice ID is $17. | `80:D449`, `80:D44B` |
| Charged sled direct page | +$11 | 1 | Bit 6 selects the positive X movement routine and mirrors the horizontal descriptor center offset in the overlap test. | `83:A508`, `83:A50C`, `84:9C3F`, `84:9C8E` |
| Charged sled direct page | +$1A | 2 | Signed horizontal velocity in units of 1/256 pixel per update. Movement precedes the directional speed cap. | `83:A3FD`, `82:8191`, `82:81AE`, `82:820F`, `83:A51E`, `83:A536` |
| Charged sled direct page | +$1C | 2 | Signed vertical velocity in units of 1/256 pixel per update. The position integrator subtracts this word. | `83:A3FF`, `82:8183`, `82:81A4`, `82:8225`, `83:A546` |
| Charged sled direct page | +$1E | 1 | Unsigned gravity magnitude in subpixels per update squared. Ground contact disables it. Losing support writes $40. | `83:A489`, `83:A4C6`, `83:A4E2`, `82:8178`, `82:8199` |
| Charged sled direct page | +$1F | 1 | Unsigned horizontal acceleration magnitude. Waiting expiry and subsequent landings write $10. Edge and speed-cap writes disable acceleration. | `83:A49C`, `83:A4C2`, `83:A4E6`, `83:A522`, `83:A53A` |
| Charged sled direct page | +$20 | 2 | Data-bank-relative contact pointer, initially $C020. Under DBR $86 its first four bytes describe center offsets (0, 1) and half extents (19, 10) in pixels. The overlap helper rejects a zero offset. | `83:A404`, `84:9C0F`, `84:9C47`, `84:9C4E`, `84:9C59` |
| Charged sled direct page | +$22 | 2 | Previous integer X copied before normal dispatch. The rider path subtracts this from the current integer coordinate. | `80:D43D`, `84:AB8D` |
| Charged sled direct page | +$24 | 2 | Previous integer Y from the same snapshot. | `80:D441`, `84:AB99` |
| Charged sled direct page | +$2B | 1 | Terrain results. Bit 2 means floor and either low bit requests a break in the two travel phases. | `83:A47B`, `83:A4AE`, `83:A4D0`, `83:A54E`, `83:A550` |
| Charged sled direct page | +$2C | 1 | Persistent top-contact latch. A nonzero old value allows integer rider displacement if player contacts permit. Recomputed after displacement. | `84:AB7A`, `84:ABA4`, `84:ABF0` |
| Charged sled direct page | +$37 | 1 | Waiting countdown in updates, written as decimal 30 after the first landing. | `83:A487`, `83:A490` |
| Player at $0BA8 | +$05 | 2 | Player integer X at $0BAD. The previous-latch carry and current side correction are distinct writes. | `84:AB93`, `84:AC16`, `84:9C21` |
| Player at $0BA8 | +$08 | 2 | Player integer Y at $0BB0. The current correction applies only on the top side. | `84:AB9F`, `84:ABD6`, `84:9C27` |
| Player at $0BA8 | +$20 | 2 | Contact descriptor offset read through the player record in X. A zero pointer fails the overlap query. | `84:9C16`, `84:9C44` |
| Player at $0BA8 | +$2B | 1 | Player contact byte $0BD3. Its bit 2 participates in both carry suppression and the test before setting bit 3. | `84:AB81`, `84:ABE0` |
| Player at $0BA8 | +$2C | 1 | Second player contact byte $0BD4. The helper preserves old bits while adding $01 or $02 for a side, $04 for support or $08 for opposite vertical contact. | `84:AB7E`, `84:ABE3`, `84:ABF4`, `84:AC26` |
| Low WRAM | $0E22 | 1 | Bit 6 blocks a new overlap test. The old latch has already been consumed and any permitted carry displacement already applied. | `84:ABA6`, `84:ABAB` |
| Overlap scratch at $0000 | +$00 | 2 | Signed horizontal overlap in integer pixels including one for coincident edges. Negative pushes left. Used only on a successful query. | `84:9C55`, `84:9CB8`, `84:ABF9`, `84:AC1B` |
| Overlap scratch at $0000 | +$02 | 2 | Signed vertical overlap including one. A negative result selects the support branch if vertical wins the depth comparison. | `84:9C60`, `84:9CFF`, `84:ABC4`, `84:ABDB` |
| Overlap scratch at $0000 | +$04 | 2 | Starts as player X and becomes unsigned horizontal overlap including one. | `84:9C24`, `84:9CAE`, `84:ABBA` |
| Overlap scratch at $0000 | +$06 | 2 | Starts as player Y and becomes unsigned vertical overlap including one. Equal unsigned depths resolve vertically. | `84:9C2A`, `84:9CF5`, `84:ABBD`, `84:ABC0` |
| Overlap scratch at $0000 | +$10 | 2 | Temporary sign marker reset before each axis. BIT on the word beginning at $0F observes bit 7 of the first marker byte. | `84:9C7E`, `84:9CA0`, `84:9CB0`, `84:9CCC`, `84:9CE7`, `84:9CF7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Normal weapon update includes both integer snapshots. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Alternate update skips the snapshots. |
| `80:F6D3` | `54 F7` | `80` | `80:F754` | `80:D44D` | Word at $F6A5 + 2 times $17, in program bank $80. |
| `80:F755` | `91 A3 83` | encoded | `83:A391` | `80:F754` | Charged Shotgun Ice handler. |
| `83:A39F` | `A9 A3` | `83` | `83:A3A9` | `83:A39C` | Routine 0 initializes the sled. |
| `83:A3A1` | `29 A4` | `83` | `83:A429` | `83:A39C` | Routine 2 dispatches the sled phase. |
| `83:A3A3` | `F5 A4` | `83` | `83:A4F5` | `83:A39C` | Routine 4 shatters and retires the sled. |
| `83:A433` | `6E 80 82` | encoded | `82:806E` | `83:A432` | Retirement check after returning from any phase. |
| `83:A446` | `50 A4` | `83` | `83:A450` | `83:A42B` | Phase $00. Initial formation. |
| `83:A448` | `63 A4` | `83` | `83:A463` | `83:A42B` | Phase $02. First fall. |
| `83:A44A` | `90 A4` | `83` | `83:A490` | `83:A42B` | Phase $04. Countdown and rider test. |
| `83:A44C` | `A7 A4` | `83` | `83:A4A7` | `83:A42B` | Phase $06. Ground travel. |
| `83:A44E` | `CD A4` | `83` | `83:A4CD` | `83:A42B` | Phase $08. Falling after an edge. |
| `83:A464` | `E8 81 82` | encoded | `82:81E8` | `83:A463` | Initial gravity-only integration. |
| `83:A4A3` | `77 AB 84` | encoded | `84:AB77` | `83:A4A2` | Shared rider handler called while waiting. |
| `83:A4A8` | `08 A5` | `83` | `83:A508` | `83:A4A7` | Movement and terrain helper used by phase 6. |
| `83:A4C9` | `77 AB 84` | encoded | `84:AB77` | `83:A4C8` | Rider handler after ground travel. |
| `83:A4CE` | `08 A5` | `83` | `83:A508` | `83:A4CD` | Same movement and terrain helper used by phase 8. |
| `83:A4ED` | `77 AB 84` | encoded | `84:AB77` | `83:A4EC` | Rider handler after airborne travel. |
| `83:A4FC` | `5B A5` | `83` | `83:A55B` | `83:A4FB` | Call the shatter allocation loop in program bank $83. |
| `83:A50F` | `74 81 82` | encoded | `82:8174` | `83:A50E` | Leftward acceleration and displacement before the cap. |
| `83:A527` | `95 81 82` | encoded | `82:8195` | `83:A526` | Rightward acceleration and displacement before the cap. |
| `83:A54B` | `BE 91 84` | encoded | `84:91BE` | `83:A54A` | Terrain update called after both speed limits. |
| `84:ABB3` | `0E 9C 84` | encoded | `84:9C0E` | `84:ABB2` | Collision comparison against the player. Carry qualifies the four scratch words. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:8174

Leftward integrator saves processor status, enters A16 and subtracts unsigned acceleration bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP               ; The entry caller is A8 X8. Preserve that status for the shared return.
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Native vertical velocity becomes old velocity minus zero-extended +$1E.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Ignore the neighboring contact pointer byte.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Negating acceleration minus velocity gives velocity minus acceleration.
82:8193  16   8   BRA $82:820B      ; Use the common signed displacement path before returning to the directional cap.
```

### 82:8195

Rightward integrator uses the same gravity sign and adds horizontal acceleration.

```asm
; Source    M   X   Instruction       Interpretation
82:8195   8   8   PHP               ; Status is saved by this entry as well.
82:8196   8   8   REP #$20
82:8198  16   8   SEC
82:8199  16   8   LDA $1E
82:819B  16   8   AND #$00FF
82:819E  16   8   SBC $1C
82:81A0  16   8   EOR #$FFFF
82:81A3  16   8   INC A
82:81A4  16   8   STA $1C           ; Subtract vertical acceleration.
82:81A6  16   8   CLC
82:81A7  16   8   LDA $1F
82:81A9  16   8   AND #$00FF        ; Only the low byte of the word at +$1F contributes to acceleration.
82:81AC  16   8   ADC $1A
82:81AE  16   8   STA $1A           ; Store the incremented 8.8 horizontal velocity.
82:81B0  16   8   BRA $82:820B      ; Share the position update with the left branch.
```

### 80:D3F9

Establish byte widths and test each active weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F9  16   8   SEP #$30          ; The normal loop at $80:D3F3 enters after TCD with A16. X8 is the convention, forced here regardless of entry width.
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; A free slot skips the call and proceeds to the $40-byte stride.
```

### 80:D3FF

Use the ordinary path that refreshes previous coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:D3FF   8   8   JSR $D439         ; Call the complete snapshot and dispatch path.
```

### 80:D416

Alternate pass can bypass the position snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:D416  16   8   SEP #$30          ; The alternate loop sets byte widths after TCD.
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Free slots skip the alternate work.
80:D41C   8   8   BPL $80:D423      ; A nonnegative active flag bypasses this call.
80:D41E   8   8   JSR $D443         ; A negative active flag enters directly at $80:D443, skipping both snapshot writes.
```

### 80:D439

Save the old integer position and dispatch by weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Save pre-update integer X before the sled can move.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Save integer Y separately. Fractions are excluded.
80:D443  16   8   SEP #$20          ; Alternate path joins here. SEP forces byte A on both paths.
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear bit 7 before the weapon update.
80:D449   8   8   LDA $0A           ; ID $17 selects the charged sled.
80:D44B   8   8   ASL A
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Use twice the ID in the bank $80 word table.
```

### 80:F754

Bridge the bank-local dispatch to bank $83.

```asm
; Source    M   X   Instruction       Interpretation
80:F754   8   8   JSL $83A391       ; Long call to the charged sled handler. The caller returns here before RTS.
80:F758   8   8   RTS
```

### 83:A391

Apply the external break condition before selecting a sled routine.

```asm
; Source    M   X   Instruction       Interpretation
83:A391   8   8   LDA $1F49
83:A394   8   8   BEQ $83:A39A      ; Zero leaves the current routine intact.
83:A396   8   8   LDA #$04
83:A398   8   8   STA $01           ; A nonzero $1F49 forces routine 4 independently of the terrain flags.
83:A39A   8   8   LDX $01
83:A39C   8   8   JMP ($A39F,X)     ; Use the byte offset in +$01 directly. The active entry points to $83:A429.
```

### 83:A3FD

Initialize velocity and load the contact descriptor offset.

```asm
; Source    M   X   Instruction       Interpretation
83:A3FD  16   8   STZ $1A           ; A16 follows REP at $83:A3E1. Clear both bytes of horizontal speed.
83:A3FF  16   8   STZ $1C           ; Zero vertical speed separately.
83:A401  16   8   LDA #$C020
83:A404  16   8   STA $20           ; Save the 16-bit descriptor offset. The pinned source identifies the data at $86:C020.
```

### 83:A429

Dispatch the active sled by a byte index in program bank $83.

```asm
; Source    M   X   Instruction       Interpretation
83:A429   8   8   LDX $02           ; Read +$02 as an even byte offset, not a phase ordinal.
83:A42B   8   8   JSR ($A446,X)     ; Call the word at $83:A446 plus X. Each phase returns here with RTS.
```

### 83:A42E

Run the post-phase checks even when the phase queued routine 4.

```asm
; Source    M   X   Instruction       Interpretation
83:A42E   8   8   JSL $848FCA       ; Refresh the sprite transfer after the phase returns.
83:A432   8   8   JSL $82806E       ; Run the wider retirement check first.
83:A436   8   8   BCS $83:A43C      ; Carry set bypasses the ordinary display path and removes the sled directly.
83:A438   8   8   JML $8280B4       ; Tail call the presentation check.
```

### 83:A43C

Retire an out-of-bounds sled without requesting the break effect.

```asm
; Source    M   X   Instruction       Interpretation
83:A43C   8   8   STZ $0C25         ; Clear the global byte also cleared by the ordinary break path.
83:A43F   8   8   DEC $0BDD         ; Release one live weapon count.
83:A442   8   8   JML $8283A3       ; Reset the weapon slot without visiting the debris allocator.
```

### 83:A450

Phase 0 waits for an animation marker before the first drop.

```asm
; Source    M   X   Instruction       Interpretation
83:A450   8   8   JSL $848EEA       ; Step the current animation.
83:A454   8   8   LDA $0F
83:A456   8   8   BPL $83:A462      ; Return while flag bit 7 is clear.
83:A458   8   8   LDA #$02
83:A45A   8   8   STA $02           ; Set phase 2 for the next dispatch.
83:A45C   8   8   LDA #$02
83:A45E   8   8   JSL $848F07       ; Select animation 2 before returning.
83:A462   8   8   RTS
```

### 83:A463

Phase 2 integrates vertical motion and waits for floor contact.

```asm
; Source    M   X   Instruction       Interpretation
83:A463   8   8   JSL $8281E8       ; Use the gravity-only movement helper.
83:A467   8   8   REP #$20
83:A469  16   8   LDA $1C
83:A46B  16   8   CMP #$FA00
83:A46E  16   8   BPL $83:A475      ; Keep normal vertical velocities at or above -$0600.
83:A470  16   8   LDA #$FA00
83:A473  16   8   STA $1C           ; Store the downward cap after moving.
83:A475  16   8   SEP #$20
83:A477   8   8   JSL $8491BE       ; Refresh terrain flags.
83:A47B   8   8   LDA $2B
83:A47D   8   8   AND #$04
83:A47F   8   8   BEQ $83:A48F      ; Bit 2 clear leaves the sled in its first fall without checking rider contact.
83:A481   8   8   LDA #$04
83:A483   8   8   STA $02           ; On floor set phase 4 and start the countdown.
83:A485   8   8   LDA #$1E
83:A487   8   8   STA $37           ; Seed 30 stationary updates.
83:A489   8   8   STZ $1E           ; Disable gravity and zero both velocity bytes below.
83:A48B   8   8   STZ $1C
83:A48D   8   8   STZ $1D
83:A48F   8   8   RTS
```

### 83:A490

Phase 4 checks the rider on every stationary update, including the transition.

```asm
; Source    M   X   Instruction       Interpretation
83:A490   8   8   DEC $37
83:A492   8   8   BNE $83:A4A2      ; A nonzero remainder skips the acceleration setup.
83:A494   8   8   LDA #$01
83:A496   8   8   JSL $848F07       ; Select animation 1.
83:A49A   8   8   LDA #$10
83:A49C   8   8   STA $1F           ; Install horizontal acceleration of 16 subpixels per update squared.
83:A49E   8   8   LDA #$06
83:A4A0   8   8   STA $02           ; Schedule phase 6 for the next dispatch.
83:A4A2   8   8   JSL $84AB77       ; Check the rider before returning even on the last waiting update.
83:A4A6   8   8   RTS
```

### 83:A4A7

Phase 6 runs movement, animation and support in that order.

```asm
; Source    M   X   Instruction       Interpretation
83:A4A7   8   8   JSR $A508         ; Move and test terrain, including the side-impact state change.
83:A4AA   8   8   JSL $848EEA       ; Advance the running animation.
83:A4AE   8   8   LDA $2B
83:A4B0   8   8   AND #$04
83:A4B2   8   8   BNE $83:A4C8      ; Floor bit still set skips the edge transition.
83:A4B4   8   8   LDA #$08
83:A4B6   8   8   STA $02           ; Switch to phase 8 on loss of floor.
83:A4B8   8   8   LDA #$02
83:A4BA   8   8   JSL $848F07       ; Select the falling animation.
83:A4BE   8   8   LDA #$FF
83:A4C0   8   8   STA $2F
83:A4C2   8   8   STZ $1F           ; Disable horizontal acceleration while airborne.
83:A4C4   8   8   LDA #$40
83:A4C6   8   8   STA $1E           ; Set vertical acceleration to $40.
83:A4C8   8   8   JSL $84AB77       ; Check contact even on the update that changed phase.
83:A4CC   8   8   RTS
```

### 83:A4CD

Phase 8 preserves travel while falling and resumes acceleration upon landing.

```asm
; Source    M   X   Instruction       Interpretation
83:A4CD   8   8   JSR $A508         ; Move with the existing velocity and the airborne acceleration settings.
83:A4D0   8   8   LDA $2B
83:A4D2   8   8   AND #$04
83:A4D4   8   8   BEQ $83:A4EC      ; Skip landing work without the floor bit.
83:A4D6   8   8   LDA #$06
83:A4D8   8   8   STA $02           ; Set phase 6.
83:A4DA   8   8   LDA #$01
83:A4DC   8   8   JSL $848F07       ; Resume animation 1.
83:A4E0   8   8   STZ $2F
83:A4E2   8   8   STZ $1E           ; Disable gravity.
83:A4E4   8   8   LDA #$10
83:A4E6   8   8   STA $1F           ; Rearm horizontal acceleration, even if velocity is already at the cap.
83:A4E8   8   8   STZ $1C           ; Clear both bytes of native vertical velocity.
83:A4EA   8   8   STZ $1D
83:A4EC   8   8   JSL $84AB77       ; Always finish with rider contact.
83:A4F0   8   8   RTS
```

### 83:A4F5

Routine 4 requests the shatter effect and releases the slot.

```asm
; Source    M   X   Instruction       Interpretation
83:A4F5   8   8   LDA #$4C
83:A4F7   8   8   JSL $8088A2       ; Request sound $4C.
83:A4FB   8   8   JSR $A55B         ; Call the debris routine. Allocation success is separate from this request.
83:A4FE   8   8   STZ $0C25         ; Clear the same global byte as the retirement path.
83:A501   8   8   DEC $0BDD         ; Decrement the weapon count once.
83:A504   8   8   JML $8283A3       ; Tail call the slot reset.
```

### 83:A508

Use bit 6 of the sled flags to choose a direction. The left branch keeps acceleration through equality.

```asm
; Source    M   X   Instruction       Interpretation
83:A508   8   8   LDA $11
83:A50A   8   8   ASL A
83:A50B   8   8   ASL A
83:A50C   8   8   BCS $83:A526      ; Carry after two shifts is the original bit 6. Set selects the right-facing helper.
83:A50E   8   8   JSL $828174       ; Subtract the acceleration magnitude and move before testing the cap.
83:A512   8   8   REP #$20
83:A514  16   8   LDA $1A
83:A516  16   8   CMP #$FC00
83:A519  16   8   BPL $83:A53C      ; For sled velocities, a nonnegative difference from $FC00 includes exactly -4 pixels per update. Bypass the clamp then.
83:A51B  16   8   LDA #$FC00
83:A51E  16   8   STA $1A           ; Only a more negative velocity gets clamped to -$0400.
83:A520  16   8   LDX #$00
83:A522  16   8   STX $1F           ; With X8 this writes one zero byte to +$1F, disabling further horizontal acceleration.
83:A524  16   8   BRA $83:A53C      ; Continue to the common vertical cap with A16.
```

### 83:A526

The right branch disables acceleration at equality.

```asm
; Source    M   X   Instruction       Interpretation
83:A526   8   8   JSL $828195       ; Entry from $83:A50C is A8 X8. Integrate positive horizontal acceleration before clamping.
83:A52A   8   8   REP #$20
83:A52C  16   8   LDA $1A
83:A52E  16   8   CMP #$0400
83:A531  16   8   BMI $83:A53C      ; Only values below +$0400 in the sled range bypass the clamp. Equality falls through.
83:A533  16   8   LDA #$0400
83:A536  16   8   STA $1A           ; Set stored horizontal velocity to +4 pixels per update.
83:A538  16   8   LDX #$00
83:A53A  16   8   STX $1F           ; Clear only the horizontal acceleration byte. The pointer at +$20 is untouched.
```

### 83:A53C

Limit downward speed, refresh terrain, then queue a side impact.

```asm
; Source    M   X   Instruction       Interpretation
83:A53C  16   8   LDA $1C
83:A53E  16   8   CMP #$FA00
83:A541  16   8   BPL $83:A548      ; Retain native vertical speeds no more negative than -$0600 in the expected range.
83:A543  16   8   LDA #$FA00
83:A546  16   8   STA $1C           ; Clamp only the stored velocity. Position was already integrated.
83:A548  16   8   SEP #$20
83:A54A   8   8   JSL $8491BE       ; Recompute terrain contact before reading +$2B.
83:A54E   8   8   LDA $2B
83:A550   8   8   AND #$03
83:A552   8   8   BEQ $83:A55A      ; No lateral bit means keep the active routine.
83:A554   8   8   LDA #$04
83:A556   8   8   STA $01           ; Queue routine 4. The caller can still update phase and rider contact before returning.
83:A558   8   8   INC $30           ; Increment the separate byte at +$30 on side impact.
83:A55A   8   8   RTS
```

### 82:81E8

Update only vertical velocity during the initial drop, then integrate both positions.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP               ; Save byte widths for the common PLP.
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Use the unsigned gravity byte.
82:81F1  16   8   SBC $1C
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Store old vertical speed minus gravity.
82:81F9  16   8   BRA $82:820B      ; Join the velocity integration path without changing horizontal speed.
```

### 82:820B

Integrate both signed 8.8 velocities into 16.8 positions, restoring entry flags at the end.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; REP clears carry as well as M, preparing the low word addition.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Store the X fraction and low integer byte.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Use $00 as the extension byte for a nonnegative X velocity, $FF otherwise.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Propagate the retained carry into the high X byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract native vertical velocity. Negative values increase screen Y.
82:8227  16   8   STA $07           ; Store the Y fraction and low integer byte.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Select the high extension without disturbing the borrow.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Store the high Y byte.
82:823C   8   8   PLP               ; Pop the status saved by the selected acceleration entry.
```

### 82:823D

Return to this sled caller with its saved register widths.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Resume at $83:A512 or $83:A52A after a directional call, or at $83:A467 after the initial drop helper.
```

### 84:AB77

Apply a previous rider latch before testing new overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:AB77   8   8   PHP               ; Save caller status. SEP makes both widths eight bits for the gate.
84:AB78   8   8   SEP #$30
84:AB7A   8   8   LDA $2C
84:AB7C   8   8   BEQ $84:ABA4      ; An unset latch bypasses displacement.
84:AB7E   8   8   LDA $0BD4
84:AB81   8   8   ORA $0BD3
84:AB84   8   8   AND #$04
84:AB86   8   8   BNE $84:ABA4      ; Bit 2 in either player contact byte suppresses the old carry even when +$2C was set.
84:AB88   8   8   REP #$20
84:AB8A  16   8   LDA $05
84:AB8C  16   8   SEC
84:AB8D  16   8   SBC $22           ; Use the sled integer X delta since the snapshot at dispatch.
84:AB8F  16   8   CLC
84:AB90  16   8   ADC $0BAD
84:AB93  16   8   STA $0BAD         ; Apply that signed delta to player integer X only.
84:AB96  16   8   LDA $08
84:AB98  16   8   SEC
84:AB99  16   8   SBC $24           ; Analogous integer Y delta.
84:AB9B  16   8   CLC
84:AB9C  16   8   ADC $0BB0
84:AB9F  16   8   STA $0BB0         ; Leave the player subpixel bytes untouched.
84:ABA2  16   8   SEP #$20
```

### 84:ABA4

Consume the old latch even if the new overlap query is disabled.

```asm
; Source    M   X   Instruction       Interpretation
84:ABA4   8   8   STZ $2C           ; Clear the sled latch before considering any new support.
84:ABA6   8   8   LDA $0E22
84:ABA9   8   8   ASL A
84:ABAA   8   8   ASL A
84:ABAB   8   8   BCS $84:AC29      ; Two shifts send original $0E22 bit 6 into carry. If set, exit without testing overlap.
84:ABAD   8   8   REP #$10          ; Use 16-bit X and Y for record addresses.
84:ABAF   8  16   LDX #$0BA8        ; Select player base $0BA8.
84:ABB2   8  16   JSL $849C0E       ; A8 X16 overlap query. The sled stays in direct page at entry.
84:ABB6   8  16   BCC $84:AC29      ; Carry clear means a missing descriptor or a separated axis.
84:ABB8   8  16   REP #$20          ; Read both overlap magnitudes as words.
```

### 84:ABBA

Choose the smaller penetration, with a vertical tie break.

```asm
; Source    M   X   Instruction       Interpretation
84:ABBA  16  16   LDA $0004
84:ABBD  16  16   CMP $0006         ; Compare unsigned X and Y depths.
84:ABC0  16  16   BEQ $84:ABC4      ; A tie selects vertical resolution.
84:ABC2  16  16   BCC $84:ABF9      ; Only a strictly smaller X depth selects side resolution.
84:ABC4  16  16   LDA $0002
84:ABC7  16  16   BPL $84:ABD9      ; Nonnegative signed Y means no vertical position correction here.
84:ABC9  16  16   INC A             ; Negative Y includes the extra unit used by the overlap helper. Remove that unit.
84:ABCA  16  16   CMP #$FFF8
84:ABCD  16  16   BPL $84:ABD2      ; Keep corrections from -8 to zero.
84:ABCF  16  16   LDA #$FFF8        ; Limit deeper pushes to -8 pixels.
84:ABD2  16  16   CLC
84:ABD3  16  16   ADC $0BB0
84:ABD6  16  16   STA $0BB0         ; Adjust integer Y while keeping the fraction.
```

### 84:ABD9

Select vertical contact flags from the original signed correction.

```asm
; Source    M   X   Instruction       Interpretation
84:ABD9  16  16   SEP #$20
84:ABDB   8  16   LDA $0003
84:ABDE   8  16   BMI $84:ABEE      ; Negative Y establishes support, including an exact edge at signed depth -1.
84:ABE0   8  16   LDA $0BD3
84:ABE3   8  16   ORA $0BD4
84:ABE6   8  16   AND #$04
84:ABE8   8  16   BNE $84:AC29      ; On the opposite side, skip bit 3 when either player contact byte already carries bit 2.
84:ABEA   8  16   LDA #$08
84:ABEC   8  16   BRA $84:ABF4      ; Merge $08 into player contact flags without setting the rider latch.
```

### 84:ABEE

Refresh the latch only for the top-contact branch.

```asm
; Source    M   X   Instruction       Interpretation
84:ABEE   8  16   LDA #$01
84:ABF0   8  16   STA $2C           ; Set +$2C for the next update.
84:ABF2   8  16   LDA #$04
84:ABF4   8  16   TSB $0BD4         ; OR the selected $04 or $08 into the player contact byte.
84:ABF7   8  16   BRA $84:AC29      ; Bypass side resolution.
```

### 84:ABF9

Resolve a positive horizontal correction in integer pixels.

```asm
; Source    M   X   Instruction       Interpretation
84:ABF9  16  16   LDA $0000
84:ABFC  16  16   BMI $84:AC09      ; Negative X uses the opposite correction path.
84:ABFE  16  16   DEC A             ; Remove the inclusive overlap unit. A successful overlap has nonzero magnitude.
84:ABFF  16  16   CMP #$0009
84:AC02  16  16   BCC $84:AC12      ; Keep magnitudes through eight pixels.
84:AC04  16  16   LDA #$0008
84:AC07  16  16   BRA $84:AC12      ; Larger positive corrections use eight.
```

### 84:AC09

Correct integer X and choose the contact bit from the unmodified signed depth.

```asm
; Source    M   X   Instruction       Interpretation
84:AC09  16  16   INC A             ; Add one to a negative signed correction to remove the inclusive unit.
84:AC0A  16  16   CMP #$FFF8
84:AC0D  16  16   BPL $84:AC12      ; Values at or above -8 bypass the clamp in the expected range.
84:AC0F  16  16   LDA #$FFF8
84:AC12  16  16   CLC
84:AC13  16  16   ADC $0BAD
84:AC16  16  16   STA $0BAD         ; Move player integer X only.
84:AC19  16  16   SEP #$20
84:AC1B   8  16   LDA $0001
84:AC1E   8  16   BMI $84:AC24      ; Branch on the original sign even when the applied displacement was zero.
84:AC20   8  16   LDA #$02
84:AC22   8  16   BRA $84:AC26      ; A positive correction requests bit 1.
```

### 84:AC24

Merge the selected horizontal bit and restore caller status.

```asm
; Source    M   X   Instruction       Interpretation
84:AC24   8  16   LDA #$01          ; A negative correction requests bit 0.
84:AC26   8  16   TSB $0BD4         ; Preserve other contact bits with TSB.
84:AC29   8  16   PLP               ; All rider paths restore PHP status here. Earlier exits may reach PLP with other widths.
```

### 84:AC2A

Return to the selected sled phase.

```asm
; Source    M   X   Instruction       Interpretation
84:AC2A   8   8   RTL               ; The saved status restores the A8 X8 caller.
```

### 84:9C0E

Reject missing sled geometry before touching the shared scratch area.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Read the 16-bit sled contact pointer from its direct page.
84:9C11   8  16   BNE $84:9C16      ; A nonzero word allows the player pointer check.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Missing descriptor returns carry clear with Y restored.
84:9C15   8  16   RTL
```

### 84:9C16

Reject a missing player contact descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; X is $0BA8 on this call, so +$20 is the player descriptor.
84:9C19   8  16   BNE $84:9C1E      ; Continue only with both pointers.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; Clear carry to report no contact.
84:9C1D   8  16   RTL
```

### 84:9C1E

Capture both integer centers and orientation bytes. Reassign X and Y to descriptor pointers.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Save player integer X.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006         ; Save player integer Y.
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C         ; Store sled integer X separately.
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E         ; Store sled integer Y.
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Player flags become scratch byte $08.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009         ; Sled flags become scratch byte $09.
84:9C44   8  16   LDY $0020,X       ; Y receives the player descriptor offset.
84:9C47   8  16   LDX $20           ; X receives the sled descriptor offset.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Direct page is now zero. Descriptor reads below still use DBR.
```

### 84:9C4E

Sum half extents as bytes and clear the high bytes.

```asm
; Source    M   X   Instruction       Interpretation
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add player X half extent to sled X half extent in A8.
84:9C55   8  16   STA $00           ; Scratch word $00 starts as summed horizontal radius.
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Repeat for the vertical half extents.
84:9C60   8  16   STA $02           ; Scratch word $02 starts as summed vertical radius.
84:9C62   8  16   STZ $03
```

### 84:9C64

Sign extend horizontal center offsets and independently mirror them.

```asm
; Source    M   X   Instruction       Interpretation
84:9C64   8  16   REP #$21          ; REP also clears carry for the subsequent addition at $84:9C96.
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74      ; Sign extend the player X offset from a byte.
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07           ; The V flag sees bit 6 of $08, the upper byte of the word at $07.
84:9C76  16  16   BVC $84:9C7C      ; When clear retain the player offset, otherwise negate it.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A           ; Keep the signed player offset in scratch.
84:9C7E  16  16   STZ $10           ; Start with a nonnegative center delta marker.
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E      ; Sign extend the sled X offset.
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08           ; The V flag now sees bit 6 of $09, the sled orientation.
84:9C90  16  16   BVC $84:9C96      ; Clear skips the second independent negation.
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
```

### 84:9C96

Compute signed X penetration and reject separation before processing Y.

```asm
; Source    M   X   Instruction       Interpretation
84:9C96  16  16   ADC $0C           ; Add the oriented sled offset to sled integer X.
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; After subtracting player X, also subtract its oriented offset.
84:9C9E  16  16   BPL $84:9CA6      ; Keep nonnegative center differences. Otherwise record the sign and take the magnitude.
84:9CA0  16  16   DEC $10           ; The high bit of byte $10 is later tested via BIT $0F.
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Carry is clear if horizontal distance exceeds the summed widths.
84:9CAD  16  16   INC A             ; Include one pixel in the magnitude without changing carry.
84:9CAE  16  16   STA $04           ; Save unsigned X depth for the axis comparison.
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8      ; A sled to the left yields a positive correction for the player. Otherwise negate it.
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00           ; Write signed X depth.
84:9CBA  16  16   BCC $84:9D01      ; Exit on separation. The intervening instructions preserved carry from SBC.
```

### 84:9CBC

Repeat vertically without mirroring the Y offsets and return the overlap result in carry.

```asm
; Source    M   X   Instruction       Interpretation
84:9CBC  16  16   LDA $0001,Y
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA      ; Sign extend player Y offset.
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A           ; Reuse the offset temporary for the Y axis.
84:9CCC  16  16   STZ $10
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC      ; Sign extend sled Y offset.
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Complete sled center minus player center in Y.
84:9CE5  16  16   BPL $84:9CED      ; A nonnegative difference retains the default sign marker.
84:9CE7  16  16   DEC $10           ; Record a sled center above the player.
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; The carry result from this subtraction is the Y overlap test.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06           ; Store unsigned Y depth, including one, for the axis comparison.
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF      ; Keep a positive depth for a sled above the player and negate it otherwise.
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; Write the signed Y depth used to choose the rider branch.
```

### 84:9D01

Restore object direct page and original indices without disturbing carry.

```asm
; Source    M   X   Instruction       Interpretation
84:9D01  16  16   SEP #$20          ; Return to A8 while preserving X16 and carry.
84:9D03   8  16   PLD               ; Direct page points at the sled again.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL               ; Carry remains clear on either separating axis. Equality at the edge passes.
```

## Sources

- `docs/parity/x1-shotgun-ice/README.md`
- `docs/parity/x1-shotgun-ice/native/charged.asm`
- `docs/parity/x1-shotgun-ice/native/source.json`
- `XSharp/Engine/Players/X1ShotgunIceControl.cs`
- `XSharp/Engine/Entities/Weapons/X1ShotgunIceWeapon.cs`
- `XSharp.Tests/ShotgunIceTests.cs`

## Open questions

- No emulator replay or managed test execution. Check steps 63 through 66 in both directions on uninterrupted ground. Record +$1F, raw X and velocity. Also check a landing at speed because phase 8 rearms acceleration.
- The descriptor address assumes DBR $86, consistent with the pinned sled source. Upstream bank setup and the player descriptor selection are outside the reviewed path. The purpose of the gate at $0E22 and causes of $1F49 are unresolved.
- The exact contact sequence relative to other actors requires a trace. Exercise equal edge depths, preexisting player bit 2, the alternate weapon pass and the latch across a ledge. The current engine uses its own support checks. No full-scene equivalence is inferred.
