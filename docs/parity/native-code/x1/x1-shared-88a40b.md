# X1 — Zero in stage 09, the two dialogue windows and opposite exits

X1 USA v1.0. Regular actor $33 reaches $88:A40B at file offset $04240B after landing in action $0C. Stage 09 has two such placements. Checkpoint 0 claims $85:9CFF on the first camera scan at (160,2320). The victory setup uses checkpoint 3 and claims $85:9CF8 at (160,1296). With D at the actor, DBR $86 and M8/X8, the action dispatcher calls through a program-bank word using the even +$02 byte as its offset. A second table indexes +$03. Each local RTS returns to $88:A3F2 for center submission and then terrain. The ordinary route walks right and releases the player. The victory route writes a departure request and ascends. The choice is sampled from $00D3 on multiple visits. It is not derived from the placement argument, which is zero in both records.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular actor $33, D=$0E68 in both preload tests | +$01 | 3 | Primary phase, action and step. Phase two dispatches action $0C then $0E. The retirement phases are six on foot and four during ascent. | `88:A3ED`, `88:A419`, `88:A55E`, `88:A4EC`, `88:A515` |
| Regular actor $33, D=$0E68 in both preload tests | +$0E | 2 | Previous submission visibility and animation marker. Walk and ascent read visibility before resubmitting. Landing and takeoff read the marker sign before the tick. | `88:A558`, `88:A4E6`, `88:A4FC`, `88:A50F` |
| Regular actor $33, D=$0E68 in both preload tests | +$1A | 4 | Signed horizontal and upward rates in 1/256 pixel units. The horizontal exit uses +1024. The vertical exit uses +2048. | `88:A4D3`, `88:A4D7`, `88:A4BC`, `88:A4C0` |
| Regular actor $33, D=$0E68 in both preload tests | +$2B | 1 | Contact flags. Floor bit $04 is available to the next step-two landing check. | `88:A545`, `88:A3F6` |
| Regular actor $33, D=$0E68 in both preload tests | +$34 | 1 | Byte delay loaded on the portrait visit. The window request occurs 60 actor visits later. | `88:A432`, `88:A43D` |
| Regular actor $33, D=$0E68 in both preload tests | +$3B | 1 | Snapshot of $1F3D. A step-four read of progress two bypasses the snapshot update. | `88:A448`, `88:A487`, `88:A4A4` |
| Low WRAM | $0000, $0002, $0004, $0006, $0008 | 5 | Five noncontiguous byte arguments, transferred in order to +4, +5, +7, +8 and +6 of short effect $2A. The last argument selects a text program. | `88:A44C`, `88:A451`, `88:A456`, `88:A45B`, `88:A468` |
| Low WRAM | $00D3 | 1 | Stage phase. Equality to $0A bypasses the stage-nine bit-seven replay latch at $88:A3D7. It also chooses $18 at the window request and the rising exit after release. | `88:A460`, `88:A4AC` |
| Low WRAM | $0BAA | 2 | Player action and subphase. Two zero bytes request $1E. The ordinary exit releases this pair and $0C16. | `88:A40B`, `88:A410`, `88:A415`, `88:A4EE` |
| Low WRAM | $1F23 | 1 | Victory exit posts $0A. The next qualifying player visit reaches $81:96DC and selects action $1A. The separate stage gate still requires a negative byte. | `88:A4B7` |
| Low WRAM | $1F2C | 1 | Window ownership in bit seven. The lower bits do not prevent departure. | `88:A4A7`, `88:A4AA` |
| Low WRAM | $1F3C | 2 | Global progress and mouth bytes. The actor has no stored link to a particular window or portrait. | `88:A470`, `88:A484`, `88:A4A1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:A407` | `1C A5` | `88` | `88:A51C` | `88:A3EF` | Action $0C. Fall, land and wait on the animation marker. |
| `88:A409` | `0B A4` | `88` | `88:A40B` | `88:A3EF` | Action $0E. Dialogue and departure. |
| `88:A521` | `27 A5` | `88` | `88:A527` | `88:A51E` | Action $0C, step $00. Initialize the fall. |
| `88:A523` | `43 A5` | `88` | `88:A543` | `88:A51E` | Action $0C, step $02. Integrate and consume the previous floor bit. |
| `88:A525` | `58 A5` | `88` | `88:A558` | `88:A51E` | Action $0C, step $04. Landing marker. |
| `88:A41E` | `2C A4` | `88` | `88:A42C` | `88:A41B` | Action $0E, step $00. Request the portrait. |
| `88:A420` | `3D A4` | `88` | `88:A43D` | `88:A41B` | Action $0E, step $02. Count down to the window request. |
| `88:A422` | `70 A4` | `88` | `88:A470` | `88:A41B` | Action $0E, step $04. Read progress and animate. |
| `88:A424` | `A7 A4` | `88` | `88:A4A7` | `88:A41B` | Action $0E, step $06. Wait for window release. |
| `88:A426` | `E6 A4` | `88` | `88:A4E6` | `88:A41B` | Action $0E, step $08. Walk out. |
| `88:A428` | `FC A4` | `88` | `88:A4FC` | `88:A41B` | Action $0E, step $0A. Wait for the takeoff marker. |
| `88:A42A` | `0F A5` | `88` | `88:A50F` | `88:A41B` | Action $0E, step $0C. Ascend and retire. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:A3ED

Shared caller, also used by the highway rescue. This short excerpt binds the two stage-09 action words to their actual indirect call.

```asm
; Source    M   X   Instruction       Interpretation
88:A3ED   8   8   LDX $02           ; X is a byte offset, already twice the action index.
88:A3EF   8   8   JSR ($A3FB,X)     ; JSR takes the target word from bank $88. All following indirect JMP steps inherit this return.
88:A3F2   8   8   JSL $8280B4       ; Present the post-action center. The +$0E result is consumed on a later visit.
88:A3F6   8   8   JSL $8491BE       ; Apply the $D01A terrain shape after presentation.
88:A3FA   8   8   RTS               ; Return to the actor wrapper in bank $88.
```

### 88:A51C

Action $0C, local step dispatcher. x1-actor-scrap-robo covers the initializer and first step.

```asm
; Source    M   X   Instruction       Interpretation
88:A51C   8   8   LDX $03           ; Even step in byte X.
88:A51E   8   8   JMP ($A521,X)     ; Step zero loads upward speed $F800, sets player X to 96 and starts program $0E. It sets +$03 to two without moving.
```

### 88:A543

Action $0C step two. Integrate an eight-pixel downward rate even when the previous terrain pass already found the floor.

```asm
; Source    M   X   Instruction       Interpretation
88:A543   8   8   LDA $2B           ; The contact byte comes from the preceding visit.
88:A545   8   8   BIT #$04          ; Test bit two. A zero result skips the transition.
88:A547   8   8   BEQ $88:A553
88:A549   8   8   LDA #$04
88:A54B   8   8   STA $03           ; Advance to step four before the final movement.
88:A54D   8   8   LDA #$0D
88:A54F   8   8   JSL $848F07       ; Set program $0D.
88:A553   8   8   JSL $82825D       ; Subtract the signed vertical rate. The center may pass the floor before the shared correction.
88:A557   8   8   RTS
```

### 88:A558

Action $0C step four. The sign test precedes the animation update.

```asm
; Source    M   X   Instruction       Interpretation
88:A558   8   8   LDA $0F           ; N comes from the old marker at +$0F.
88:A55A   8   8   BPL $88:A562      ; A nonnegative marker keeps the landing step.
88:A55C   8   8   LDA #$0E
88:A55E   8   8   STA $02           ; Select action $0E.
88:A560   8   8   STZ $03           ; Enter its first step next visit.
88:A562   8   8   JSL $848EEA       ; Advance the landing animation on both paths.
88:A566   8   8   RTS
```

### 88:A40B

Action $0E. The player check runs before every step, including the final movement.

```asm
; Source    M   X   Instruction       Interpretation
88:A40B   8   8   LDA $0BAA         ; Read the player action in low WRAM.
88:A40E   8   8   BNE $88:A419      ; A nonzero action skips the lock request.
88:A410   8   8   LDA $0BAB         ; Subphase must also be zero.
88:A413   8   8   BNE $88:A419
88:A415   8   8   JSL $849FE6       ; Set $0BAA and $0C16 to $1E and clear $0BAB. A nonzero lock is not reapplied here.
88:A419   8   8   LDX $03           ; X holds the even step byte.
88:A41B   8   8   JMP ($A41E,X)     ; Select one of seven words at $88:A41E.
```

### 88:A42C

Step zero sets the delay before the existing portrait allocator tail.

```asm
; Source    M   X   Instruction       Interpretation
88:A42C   8   8   LDA #$02
88:A42E   8   8   STA $03           ; Commit step two first.
88:A430   8   8   LDA #$3C
88:A432   8   8   STA $34           ; Load 60. The adjacent code at $88:A434 starts program two and tail-jumps to $88:A778 in x1-actor-3c. That allocator requests $3C variant three and returns to the shared caller even if full.
```

### 88:A43D

Step two waits for 60 decrements, then prepares the short-window parameters in absolute low WRAM. D still points at Zero.

```asm
; Source    M   X   Instruction       Interpretation
88:A43D   8   8   DEC $34           ; Byte countdown. An unexpected initial zero wraps to 255.
88:A43F   8   8   BNE $88:A46F      ; Z clear returns immediately.
88:A441   8   8   LDA #$04
88:A443   8   8   STA $03           ; Change step before attempting allocation. No retry follows an exhausted short pool.
88:A445   8   8   LDA $1F3D         ; Capture the current mouth byte.
88:A448   8   8   STA $3B           ; Save it in the actor for change detection.
88:A44A   8   8   LDA #$80
88:A44C   8   8   STA $0000         ; Window argument +4 receives $80.
88:A44F   8   8   LDA #$50
88:A451   8   8   STA $0002         ; Argument +5 receives $50.
88:A454   8   8   LDA #$58
88:A456   8   8   STA $0004         ; Argument +7 receives $58.
88:A459   8   8   LDA #$30
88:A45B   8   8   STA $0006         ; Argument +8 receives $30.
88:A45E   8   8   LDA #$17          ; Default selector $17.
88:A460   8   8   LDX $00D3
88:A463   8   8   CPX #$0A          ; Check the outer stage phase. X is eight bits.
88:A465   8   8   BNE $88:A468
88:A467   8   8   INC A             ; Only phase $0A increments to $18.
88:A468   8   8   STA $0008         ; The last scratch byte becomes argument +6.
88:A46B   8   8   JSL $83F74A       ; Allocate kind $2A at $83:F74A. Success sets bit seven of $1F2C. The callee restores byte indexes.
88:A46F   8   8   RTS               ; RTS regardless of allocation result.
```

### 88:A470

Step four consumes dialogue progress. The actor pass sees the preceding task result.

```asm
; Source    M   X   Instruction       Interpretation
88:A470   8   8   LDA $1F3C         ; A zero progress byte branches directly to the mouth snapshot.
88:A473   8   8   BEQ $88:A4A1
88:A475   8   8   CMP #$02          ; Only two ends this step.
88:A477   8   8   BNE $88:A484
88:A479   8   8   LDA #$06
88:A47B   8   8   STA $03           ; Select step six.
88:A47D   8   8   LDA #$01
88:A47F   8   8   JSL $848F07       ; Switch to program one, without the ordinary tick or a new mouth snapshot.
88:A483   8   8   RTS
```

### 88:A484

Other nonzero progress animates the mouth. Program choice depends on the previous mouth byte, including noncanonical changes between two nonzero values.

```asm
; Source    M   X   Instruction       Interpretation
88:A484   8   8   LDA $1F3D
88:A487   8   8   CMP $3B           ; Compare the live byte with the previous snapshot.
88:A489   8   8   BEQ $88:A49D      ; Equal values still advance the existing sequence.
88:A48B   8   8   LDA $3B           ; Branch on the saved value.
88:A48D   8   8   BNE $88:A497
88:A48F   8   8   LDA #$01
88:A491   8   8   JSL $848F07       ; Previous zero selects program one.
88:A495   8   8   BRA $88:A49D
```

### 88:A497

Step four. Merge the reselected program and the unchanged pose before the snapshot.

```asm
; Source    M   X   Instruction       Interpretation
88:A497   8   8   LDA #$02
88:A499   8   8   JSL $848F07       ; Previous nonzero selects program two.
88:A49D   8   8   JSL $848EEA       ; Tick the active sequence whether reselected or unchanged.
88:A4A1   8   8   LDA $1F3D         ; Progress zero joins here without ticking.
88:A4A4   8   8   STA $3B           ; Save the current byte for the next visit.
88:A4A6   8   8   RTS
```

### 88:A4A7

Step six waits on window ownership. The exit route is sampled again after that wait.

```asm
; Source    M   X   Instruction       Interpretation
88:A4A7   8   8   LDA $1F2C         ; Test N, ignoring all lower bits.
88:A4AA   8   8   BMI $88:A4E5      ; Stay while the window owns bit seven.
88:A4AC   8   8   LDA $00D3         ; Read the current outer stage phase independently of the message selection.
88:A4AF   8   8   CMP #$0A
88:A4B1   8   8   BNE $88:A4C9      ; All values other than $0A walk right.
88:A4B3   8   8   LDA #$0A
88:A4B5   8   8   STA $03           ; Victory route selects step $0A.
88:A4B7   8   8   STA $1F23         ; Write the same positive value to the player departure request. $80:9D2F still waits for bit seven.
88:A4BA   8   8   LDA #$00
88:A4BC   8   8   STA $1C           ; Low byte of the upward rate is zero.
88:A4BE   8   8   LDA #$08
88:A4C0   8   8   STA $1D           ; High byte eight gives +2048 subpixels upward per visit.
88:A4C2   8   8   LDA #$04
88:A4C4   8   8   JSL $848F07       ; Start program four. No movement on this visit.
88:A4C8   8   8   RTS
```

### 88:A4C9

Ordinary release, also the common wait return.

```asm
; Source    M   X   Instruction       Interpretation
88:A4C9   8   8   LDA #$08
88:A4CB   8   8   STA $03           ; Select step eight.
88:A4CD   8   8   LDA #$40
88:A4CF   8   8   STA $33           ; Face right.
88:A4D1   8   8   LDA #$00
88:A4D3   8   8   STA $1A           ; Clear the low byte of horizontal speed.
88:A4D5   8   8   LDA #$04
88:A4D7   8   8   STA $1B           ; High byte four yields +1024 subpixels per visit.
88:A4D9   8   8   LDA #$08
88:A4DB   8   8   JSL $8088A2       ; Submit CPU command eight.
88:A4DF   8   8   LDA #$00
88:A4E1   8   8   JSL $848F07       ; Start program zero. Walking begins on the next visit.
88:A4E5   8   8   RTS               ; Return directly here while the window is busy.
```

### 88:A4E6

Step eight uses the previous visibility result. The disappearing walk has no extra movement.

```asm
; Source    M   X   Instruction       Interpretation
88:A4E6   8   8   LDA $0E           ; Any nonzero +$0E continues.
88:A4E8   8   8   BNE $88:A4F3
88:A4EA   8   8   LDA #$06
88:A4EC   8   8   STA $01           ; With the previous center outside the window, select primary phase six.
88:A4EE   8   8   JSL $849FFE       ; Clear $0BAA, $0BAB and $0C16.
88:A4F2   8   8   RTS
```

### 88:A4F3

Step eight. The previous center was still visible.

```asm
; Source    M   X   Instruction       Interpretation
88:A4F3   8   8   JSL $82823E       ; Move horizontally by four pixels in the ordinary case.
88:A4F7   8   8   JSL $848EEA       ; Tick the walk sequence only after that movement.
88:A4FB   8   8   RTS
```

### 88:A4FC

Step $0A waits on the old animation marker.

```asm
; Source    M   X   Instruction       Interpretation
88:A4FC   8   8   LDA $0F           ; A nonnegative previous marker goes directly to the tick.
88:A4FE   8   8   BPL $88:A50A
88:A500   8   8   LDA #$0C
88:A502   8   8   STA $03           ; Select step $0C after a negative marker.
88:A504   8   8   LDA #$0F
88:A506   8   8   JSL $8088A2       ; Submit CPU command $0F.
88:A50A   8   8   JSL $848EEA       ; Advance the sequence even on the transition. No vertical displacement yet.
88:A50E   8   8   RTS
```

### 88:A50F

Step $0C. Unlike the walk, movement still executes when the phase changes.

```asm
; Source    M   X   Instruction       Interpretation
88:A50F   8   8   LDA $0E           ; Test the previous center visibility byte.
88:A511   8   8   BNE $88:A517
88:A513   8   8   LDA #$04
88:A515   8   8   STA $01           ; A zero byte requests primary phase four.
88:A517   8   8   JSL $82825D       ; Move upward on both branches, including the retiring visit.
88:A51B   8   8   RTS               ; Return through $88:A3F2. The next actor dispatch clears this slot.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-actor-3c.md`
- `docs/parity/native-code/x1/x1-shared-88a626.md`
- `docs/parity/native-code/x1/x1-shared-88a708.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-809a07.md`
- `docs/parity/native-code/x1/x1-shared-80e9d8.md`
- `docs/parity/native-placements/x1.md`
- `docs/parity/native-dialogue-programs/x1.md`
- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-dispatch/x3.md`
- `tools/parity/test_x1_zero_stage09.py`
- `tools/parity/test_x1_intro_successors.py`
- `tools/parity/native_zero_admission.py`
- `XSharp.Enemies.X1/NPCs/Zero.cs`
- `XSharp.Enemies.X1/Module.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`

## Open questions

- The loader trials use the original stage-nine foreground and events, checkpoint records $86:AB1E and $86:AB75, and the ordinary or victory camera steps through player installation. The two cameras settle at (0,2304) and (0,1280). CP0 supplies the subsequent play phase after omitting READY. CP3 keeps phase $0A. Both tests start the isolated actor with idle player action and subphase. They omit player entry, unrelated slots, video output and interrupt scheduling. An active player action or subphase prevents the lock write.
- Count t0 as actor initialization. In CP0 a set $1F7C bit seven selects cleanup instead of replay. A fresh slot sets the bit. CP3 ignores and preserves it. At t1 player integer X becomes 96. Both land at t18, Y=2455 or 1431. The next visit changes landing step. At t26 action $0E is selected. At t27 the ally requests a $3C/03 portrait and loads 60. At t87 the $2A window occupies $1948 in CP0 or $1928 in CP3. The first short slot in CP0 already belongs to event $85:9CE9.
- The test visits Zero, then the portrait, then the window and finally applies the status sampled from the text worker. The task starts at t177. Let W be the number of suspension units. Holding Start gives 31 and 39 for $17 and $18. Holding advance gives 113 and 119. Pulsing only at a page wait gives 425 in both. The actor reads progress two at t177+W. The window releases its bit 90 visits later. The following visit, t268+W, chooses the exit. With Start this is t299 in CP0 or t307 in CP3.
- On the ordinary route, the next 32 visits move X from 160 to 288. One visit later Zero releases the player without another move. With Start this is t332, and the slot clears at t333. On the victory route the marker changes six visits after the request. Step $0C starts one visit later. The next 22 visits move Y from 1431 to 1255, including the movement after a previous center of 1263 left the visibility window. With Start the slot clears at t337. The player response and the sign gate were tested independently, without interleaving a full player loop.
- An exhausted regular pool suppresses the portrait and still permits the same victory request. An exhausted short pool leaves step four waiting for global progress. Freeing a slot one visit later produced no retry in 100 visits. Artificially supplying progress two advances this step even with no window. The test also changes $00D3 between selection and release to demonstrate the independent reads. Such injected states are controls only.
- The original X1/09 package contains both numeric rows. In the recorded .NET 9 admission comparison, the stage gate accepts both and the named npc_zero_x1 factory exists, yet neither numeric row creates an actor. A same-stage $27/80 control reaches Ball de Voux. Test registration separately from this timeline. X2 and X3 type 3 selector $33 instead reaches Raider Killer at $03:9E84 and the rolling rock at $02:E28B respectively. The X1 protocol is specific to this actor.
