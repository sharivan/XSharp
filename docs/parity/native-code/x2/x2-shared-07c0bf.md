# X2 — Bubble Crab through the hub pads, shared water and player handoff

Entry `$07:C0BF` at file offset `$03C0BF` in the unheadered image. X2 USA with DBR=$06, D=$0D18 for the body, M8/X8 on dispatch and binary arithmetic. The stage check bypasses the acquired-weapon gate for stage 12. The rematch uses its own checkpoint state. With standard movement through pads 1 and 4 the shared height is zero at both transfers, still zero when the new writer arms, and first published as 1263. Place the reader before the writer to reproduce the one-scan delay. The primary dispatch and allocations are in x2-pool-f653-1c. Only the two table readers are reused here to identify the remaining entry targets.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1E body | +$01 | 1 | Main phase, two at the start of combat. | `07:C278` |
| Type 3 ID $1E body | +$02 | 1 | Initial offset zero, then two for readiness and four for entry. Reset to zero as the first action. | `07:C0B4`, `07:C0D4`, `07:C27A` |
| Type 3 ID $1E body | +$03 | 1 | Even substate within the introduction. Reset when changing to combat. | `07:C1B4`, `07:C1CB`, `07:C1F0`, `07:C203`, `07:C253`, `07:C27C` |
| Type 3 ID $1E body | +$05 | 2 | Body X in pixels. The event X is replaced before the drop. | `07:C14C` |
| Type 3 ID $1E body | +$08 | 2 | Body Y in pixels, biased 64 on the rematch. | `07:C168` |
| Type 3 ID $1E body | +$0F | 1 | Bit seven signals the end of the landing pose. | `07:C1FD` |
| Type 3 ID $1E body | +$11 | 1 | Header attributes with bit four set for the introduction. | `07:C10D`, `07:C111` |
| Type 3 ID $1E body | +$12 | 1 | Presentation group. | `07:C12B` |
| Type 3 ID $1E body | +$1A | 2 | Signed horizontal speed. | `07:C16A` |
| Type 3 ID $1E body | +$1C | 2 | Signed upward speed, cleared at both initialization and landing. | `07:C16C`, `07:C1E4`, `07:C1E6` |
| Type 3 ID $1E body | +$1E | 1 | Acceleration input for this motion call. | `07:C1D0` |
| Type 3 ID $1E body | +$20 | 2 | Terrain descriptor pointer in bank six. | `07:C171` |
| Type 3 ID $1E body | +$26 | 1 | Contact damage. | `07:C119` |
| Type 3 ID $1E body | +$27 | 1 | Low seven bits are HP. Fill writes the increment with bit seven set. | `07:C11B`, `07:C262`, `07:C26D` |
| Type 3 ID $1E body | +$28 | 1 | Initial hit response selector. | `07:C11F` |
| Type 3 ID $1E body | +$2B | 1 | Terrain contact flags, bit two for floor. | `07:C1DA` |
| Type 3 ID $1E body | +$30 | 1 | Local byte reset after clearing shared flags. Its later purpose is open. | `07:C13F` |
| Type 3 ID $1E body | +$34 | 1 | Landing minimum, challenge delay and fill divider on successive substates. | `07:C181`, `07:C1E0`, `07:C1F2`, `07:C1F6`, `07:C249`, `07:C24F`, `07:C25A`, `07:C260` |
| Type 3 ID $1E body | +$35 | 2 | Combat left reference, camera X plus 16. | `07:C29C` |
| Type 3 ID $1E body | +$37 | 1 | Unsigned downward acceleration in 1/256 pixel units. | `07:C123`, `07:C1CE` |
| Type 3 ID $1E body | +$38 | 2 | Adjacent state bytes cleared independently. | `07:C125`, `07:C127` |
| Type 3 ID $1E body | +$3A | 1 | Saved attribute bits 1 through 3. | `07:C115` |
| Low WRAM | $0000 | 2 | Temporary rematch Y bias. | `07:C14E`, `07:C15B`, `07:C165` |
| Low WRAM | $00C1 | 1 | Main-screen layer shadow. Entry clears bit one. | `07:C0CF` |
| Low WRAM | $1E5D | 2 | Camera X used for spawn and combat limit. | `07:C143`, `07:C296` |
| Low WRAM | $1E60 | 2 | Camera Y at the start of the drop. | `07:C15E` |
| Low WRAM | $1F18 | 1 | Stage loader selector preserved in the rematch. | `07:C0F4` |
| Low WRAM | $1F1F | 2 | Body direct-page address. | `07:C174` |
| Low WRAM | $1F39 | 1 | Enables the additional command on entry and on release. | `07:C0E0`, `07:C288` |
| Low WRAM | $1FAD | 1 | Stage number. Twelve selects the rematch bias. | `07:C151` |
| Low WRAM | $1FBD | 1 | Weapon progress bit six checked only outside the rematch. | `07:C0C5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:C0B9` | `BF C0` | `07` | `07:C0BF` | `07:C0B6` | Introduction step zero. Stage and clear checks. |
| `07:C1BD` | `C9 C1` | `07` | `07:C1C9` | `07:C1B6` | Introduction substate $00. |
| `07:C1BF` | `CE C1` | `07` | `07:C1CE` | `07:C1B6` | Introduction substate $02. |
| `07:C1C1` | `FD C1` | `07` | `07:C1FD` | `07:C1B6` | Introduction substate $04. |
| `07:C1C5` | `49 C2` | `07` | `07:C249` | `07:C1B6` | Introduction substate $08. |
| `07:C1C7` | `5A C2` | `07` | `07:C25A` | `07:C1B6` | Introduction substate $0A. |
| `07:C16F` | `44 C6` | `06` | `06:C644` | `07:C16E` | Immediate terrain pointer with DBR=$06. |
| `07:C0C0` | `DF E2 08` | encoded | `08:E2DF` | `07:C0BF` | $08:E2DF returns the flags of CMP #$0C on $1FAD. |
| `07:C0CB` | `51 CA` | `07` | `07:CA51` | `07:C0CA` | Already cleared on another stage. Enter the separate completion path. |
| `07:C0D7` | `DD DC 08` | encoded | `08:DCDD` | `07:C0D6` | Request the scripted player lock through the live-player gate. |
| `07:C0DD` | `9D 84 00` | encoded | `00:849D` | `07:C0DC` | Request command $5D. |
| `07:C0E9` | `57 84 00` | encoded | `00:8457` | `07:C0E8` | Request command $27. |
| `07:C0ED` | `DF E2 08` | encoded | `08:E2DF` | `07:C0EC` | Repeat the stage comparison after the calls. |
| `07:C0F8` | `18 AD 00` | encoded | `00:AD18` | `07:C0F7` | Pass control to the stage resource loader. |
| `07:C17C` | `90 C6 08` | encoded | `08:C690` | `07:C17B` | Select the falling animation. |
| `07:C1D3` | `8D D9 00` | encoded | `00:D98D` | `07:C1D2` | Subtract the unsigned acceleration from the signed upward word and integrate. |
| `07:C1D7` | `5E CD 08` | encoded | `08:CD5E` | `07:C1D6` | Resolve terrain and refresh the contact mask. |
| `07:C1EB` | `90 C6 08` | encoded | `08:C690` | `07:C1EA` | Select animation seven. |
| `07:C1F9` | `73 C6 08` | encoded | `08:C673` | `07:C1F8` | Advance the current script on the transition visit as well. |
| `07:C208` | `90 C6 08` | encoded | `08:C690` | `07:C207` | Select animation three. |
| `07:C20C` | `73 C6 08` | encoded | `08:C673` | `07:C20B` | Advance even when just selected. |
| `07:C256` | `73 C6 08` | encoded | `08:C673` | `07:C255` | Advance once more, including on the last delay visit. |
| `07:C272` | `1E 85 00` | encoded | `00:851E` | `07:C271` | Request one command $15 for this increment. |
| `07:C27F` | `02 DD 08` | encoded | `08:DD02` | `07:C27E` | Restore the player request, clear the lock and remove the status bits. |
| `07:C285` | `90 C6 08` | encoded | `08:C690` | `07:C284` | Select script zero. |
| `07:C291` | `57 84 00` | encoded | `00:8457` | `07:C290` | Request command $1A. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:C0B4

Anchor the previously unbound first entry word.

```asm
; Source    M   X   Instruction       Interpretation
07:C0B4   8   8   LDX $02           ; Read the body introduction offset as an unscaled even byte.
07:C0B6   8   8   JMP ($C0B9,X)     ; Use program bank $07 for the dispatch table.
```

### 07:C0BF

Use the stage comparison before consulting the cleared-weapon flag.

```asm
; Source    M   X   Instruction       Interpretation
07:C0BF   8   8   JSL $08E2DF       ; $08:E2DF returns the flags of CMP #$0C on $1FAD.
07:C0C3   8   8   BEQ $07:C0CD      ; Z set is the rematch, independent of progress bits.
07:C0C5   8   8   BIT $1FBD         ; Memory BIT imports bit six into V.
07:C0C8   8   8   BVC $07:C0CD      ; V clear admits the ordinary fight.
07:C0CA   8   8   JMP $CA51         ; Already cleared on another stage. Enter the separate completion path.
```

### 07:C0CD

Lock the player and choose the stage-specific resource path.

```asm
; Source    M   X   Instruction       Interpretation
07:C0CD   8   8   LDA #$02
07:C0CF   8   8   TRB $00C1         ; Clear bit one of the main-screen layer shadow.
07:C0D2   8   8   LDA #$02
07:C0D4   8   8   STA $02           ; Next entry visit is the load poll at $C0FC.
07:C0D6   8   8   JSL $08DCDD       ; Request the scripted player lock through the live-player gate.
07:C0DA   8   8   LDA #$5D
07:C0DC   8   8   JSL $00849D       ; Request command $5D.
07:C0E0   8   8   LDA $001F39       ; Read the gameplay latch by long address.
07:C0E4   8   8   BEQ $07:C0EC      ; Zero skips the additional command.
07:C0E6   8   8   LDA #$27
07:C0E8   8   8   JSL $008457       ; Request command $27.
07:C0EC   8   8   JSL $08E2DF       ; Repeat the stage comparison after the calls.
07:C0F0   8   8   BEQ $07:C0FB      ; The rematch returns through $C0FB without changing $1F18.
07:C0F2   8   8   LDA #$01
07:C0F4   8   8   STA $1F18         ; Select the ordinary encounter load.
07:C0F7   8   8   JML $00AD18       ; Pass control to the stage resource loader.
```

### 07:C10D

Resume after the ready poll and common actor header.

```asm
; Source    M   X   Instruction       Interpretation
07:C10D   8   8   LDA $11           ; Read the initialized attributes.
07:C10F   8   8   ORA #$10
07:C111   8   8   STA $11           ; Set bit four in the attribute byte.
07:C113   8   8   AND #$0E
07:C115   8   8   STA $3A           ; Save only bits one through three.
07:C117   8   8   LDA #$03
07:C119   8   8   STA $26           ; Contact damage of three.
07:C11B   8   8   STZ $27           ; Zero health before filling.
07:C11D   8   8   LDA #$08
07:C11F   8   8   STA $28           ; Initial response value.
07:C121   8   8   LDA #$60
07:C123   8   8   STA $37           ; Save vertical acceleration $60 in 1/256 pixel units.
07:C125   8   8   STZ $39           ; Clear the two local latches in descending order.
07:C127   8   8   STZ $38
07:C129   8   8   LDA #$04
07:C12B   8   8   STA $12           ; Set presentation group four. The intervening shared flag clears are in x2-actor-25.
```

### 07:C13F

Take the spawn origin from the camera page.

```asm
; Source    M   X   Instruction       Interpretation
07:C13F   8   8   STZ $30           ; Clear the local state byte.
07:C141   8   8   REP #$21          ; REP clears M and carry, keeping X narrow.
07:C143  16   8   LDA $1E5D
07:C146  16   8   AND #$1F00        ; Mask both camera offset and high page bits.
07:C149  16   8   ADC #$00D0        ; Add 208 with the preserved clear carry.
07:C14C  16   8   STA $05           ; Replace integer X, retaining the fractional byte at +$04.
07:C14E  16   8   STZ $0000         ; Clear the temporary vertical bias.
07:C151  16   8   LDX $1FAD
07:C154  16   8   CPX #$0C          ; Compare the byte stage in X with twelve.
07:C156  16   8   BNE $07:C15E      ; Other stages keep the zero bias.
07:C158  16   8   LDA #$0040
07:C15B  16   8   STA $0000         ; Use 64 below the camera page for the rematch.
07:C15E  16   8   LDA $1E60
07:C161  16   8   AND #$1F00        ; Retain bits eight through twelve.
07:C164  16   8   CLC               ; Discard carry from CPX.
07:C165  16   8   ADC $0000
07:C168  16   8   STA $08           ; Replace integer Y only.
07:C16A  16   8   STZ $1A           ; Clear horizontal speed.
07:C16C  16   8   STZ $1C           ; Clear vertical speed.
07:C16E  16   8   LDA #$C644
07:C171  16   8   STA $20           ; Install DBR:$C644 for terrain.
07:C173  16   8   TDC               ; Transfer the body address with A wide.
07:C174  16   8   STA $1F1F         ; Publish the owner before allocating children.
07:C177  16   8   SEP #$20
07:C179   8   8   LDA #$06
07:C17B   8   8   JSL $08C690       ; Select the falling animation.
07:C17F   8   8   LDA #$14
07:C181   8   8   STA $34           ; Initialize the 20-visit landing gate before $C183 allocates the barrier.
```

### 07:C1B4

Bind the five other introduction words to the existing call.

```asm
; Source    M   X   Instruction       Interpretation
07:C1B4   8   8   LDX $03           ; Load the substate under introduction step four.
07:C1B6   8   8   JSR ($C1BD,X)     ; Call a bank-local routine. The $C1B9 tail goes to $00:D859 for submission.
```

### 07:C1C9

Defer integration until the next body visit.

```asm
; Source    M   X   Instruction       Interpretation
07:C1C9   8   8   LDA #$02
07:C1CB   8   8   STA $03           ; Set substate two and return without advancing the animation.
07:C1CD   8   8   RTS
```

### 07:C1CE

Move and test contact before decreasing the timer.

```asm
; Source    M   X   Instruction       Interpretation
07:C1CE   8   8   LDA $37
07:C1D0   8   8   STA $1E           ; Copy acceleration to the velocity integrator input.
07:C1D2   8   8   JSL $00D98D       ; Subtract the unsigned acceleration from the signed upward word and integrate.
07:C1D6   8   8   JSL $08CD5E       ; Resolve terrain and refresh the contact mask.
07:C1DA   8   8   LDA $2B
07:C1DC   8   8   AND #$04
07:C1DE   8   8   BEQ $07:C1F2      ; A missing floor skips the transition even if already out of time.
07:C1E0   8   8   LDA $34
07:C1E2   8   8   BNE $07:C1F2      ; Positive time prevents landing this visit. A value of one still waits.
07:C1E4   8   8   STZ $1C           ; Cancel both vertical speed bytes.
07:C1E6   8   8   STZ $1D
07:C1E8   8   8   LDA #$07
07:C1EA   8   8   JSL $08C690       ; Select animation seven.
07:C1EE   8   8   LDA #$04
07:C1F0   8   8   STA $03           ; Switch to the landing marker wait.
07:C1F2   8   8   DEC $34           ; Decrease after the branch on both paths.
07:C1F4   8   8   BPL $07:C1F8      ; Keep a nonnegative result.
07:C1F6   8   8   INC $34           ; Restore zero on a normal underflow to $FF.
07:C1F8   8   8   JSL $08C673       ; Advance the current script on the transition visit as well.
07:C1FC   8   8   RTS
```

### 07:C1FD

Wait for the landing marker.

```asm
; Source    M   X   Instruction       Interpretation
07:C1FD   8   8   LDA $0F
07:C1FF   8   8   BPL $07:C20B      ; A nonnegative pose flag stays in the wait.
07:C201   8   8   LDA #$06
07:C203   8   8   STA $03           ; Move to the existing $C210 challenge routine.
07:C205   8   8   LDA #$03
07:C207   8   8   JSL $08C690       ; Select animation three.
07:C20B   8   8   JSL $08C673       ; Advance even when just selected.
07:C20F   8   8   RTS
```

### 07:C249

Consume the delay initialized by the existing challenge routine.

```asm
; Source    M   X   Instruction       Interpretation
07:C249   8   8   DEC $34           ; Decrease the 80-visit counter.
07:C24B   8   8   BNE $07:C255      ; A nonzero result skips the fill setup.
07:C24D   8   8   LDA #$02
07:C24F   8   8   STA $34           ; Reload two on the last visit.
07:C251   8   8   LDA #$0A
07:C253   8   8   STA $03           ; Set offset ten.
07:C255   8   8   JSL $08C673       ; Advance once more, including on the last delay visit.
07:C259   8   8   RTS
```

### 07:C25A

Increment HP on every second visit.

```asm
; Source    M   X   Instruction       Interpretation
07:C25A   8   8   DEC $34           ; Count down before reading HP.
07:C25C   8   8   BNE $07:C29E      ; Return without animation on the intervening visit.
07:C25E   8   8   LDA #$02
07:C260   8   8   STA $34           ; Reset the two-visit divider.
07:C262   8   8   LDA $27
07:C264   8   8   AND #$7F          ; Ignore the high status bit.
07:C266   8   8   CMP #$20
07:C268   8   8   BEQ $07:C276      ; Full before the increment releases control.
07:C26A   8   8   INC A
07:C26B   8   8   ORA #$80          ; Set the high bit after incrementing.
07:C26D   8   8   STA $27           ; Publish the updated health.
07:C26F   8   8   LDA #$15
07:C271   8   8   JSL $00851E       ; Request one command $15 for this increment.
07:C275   8   8   RTS
```

### 07:C276

Release control and enter battle on the visit after the final fill interval.

```asm
; Source    M   X   Instruction       Interpretation
07:C276   8   8   LDA #$02
07:C278   8   8   STA $01           ; Publish main phase two.
07:C27A   8   8   STZ $02           ; Reset action and substate.
07:C27C   8   8   STZ $03
07:C27E   8   8   JSL $08DD02       ; Restore the player request, clear the lock and remove the status bits.
07:C282   8   8   LDA #$00
07:C284   8   8   JSL $08C690       ; Select script zero.
07:C288   8   8   LDA $001F39
07:C28C   8   8   BEQ $07:C294      ; Skip the command if gameplay is inactive.
07:C28E   8   8   LDA #$1A
07:C290   8   8   JSL $008457       ; Request command $1A.
07:C294   8   8   REP #$21          ; REP clears M and carry.
07:C296  16   8   LDA $1E5D
07:C299  16   8   ADC #$0010        ; Add 16 to the complete current camera X.
07:C29C  16   8   STA $35           ; Store the left limit in pixels.
07:C29E  16   8   RTS               ; Return wide. The $C1B9 submission tail handles accumulator size.
```

## Sources

- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x2/x2-shared-00d7e6.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-pool-f653-1c.md`
- `docs/parity/native-code/x2/x2-pool-f653-20.md`
- `docs/parity/native-code/x2/x2-actor-25.md`
- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `docs/parity/native-code/x2/x2-shared-07ca3d.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-crab-waterline/README.md`
- `docs/parity/native-placements/x2.md`
- `tools/parity/test_x2_water.py`
- `XSharp.Bosses.X2/Controllers/BubbleCrabWater.cs`
- `XSharp.Bosses.X2/Controllers/BubbleCrabControl.cs`
- `XSharp.Bosses.X2/BubbleCrab.cs`
- `tools/parity/test_x2_crab_rematch.py`

## Open questions

- The route case in test_x2_crab_rematch.py starts with the completed map, eight weapon words $DC00, $1FAE=3, HP capacity 16 and $1FD5=18. Forty $00:BC69 calls put the cursor at $3F. Two confirmation decisions at $00:BF72 latch $1EBF=$FF and resolve $1FAD=12. $00:972A starts checkpoint zero. The harness supplies confirmations, the task boundary, foreground from the stage layout, default controller masks, ready Cx4, presentation drains, audio command boundaries and wait scheduling. It records the three 16-bit $70:0006 requests without persistence. $00:FFD8 declares zero SRAM. The route is CPU evidence from a declared progression state. Cold boot, input timing against VBlank and video output are separate questions.
- Restart t at zero on every first gameplay pass through $00:9785 with $D2=4. Feed $A8=0 through t39. From checkpoint zero (128,768) hold Right ($0100) from t40 through t394. Add B ($8000) from t45 except when t modulo 28 is 16. Marker #0 at $29:FD31 becomes pad $1518 at t254. Snap to (200,410) at t344, reach floor at t346, begin the second wait at t370 and request selector one at t394. Hold neutral during the transfer. $06:ABE7 supplies (512,768) and camera (384,768).
- In the hub hold Left ($0200) from t40 through t239 and add B on t40..69, t72..98 and t165..172 inclusive. Before t63 the camera is (351,784) with markers 3 and 4 at $1818 and $1838. $2A:F185 produces $15A8 and $15D8. Marker #5 at $29:FD55 supplies selector four. $06:E69C=$04 blocks that destination when set in $1FD9. The same check at $2A:F04F and the nonzero $0A60 gate can still veto contact after creation. Bit zero alone passes both mask tests.
- The hub pad copies (344,890) at t182. Floor contact at t191 fixes Y=895. The 24-step shake gives way to the second 24-step wait at t215. At t239 $2A:F0DB writes selector 4, $2A:F0E0 writes $1F36=$80 and $00:9932 writes $D2=$0E. The player has 16 HP. $00:9C3B clears 2767 words through $00:DA65, covering $09D8..1F75 and preserving $1FB4 and $1FD9. Pre-transfer controls with $1F40=1136 or 1392 reach the same zero. Supplying either only after this clear makes the writer hold 1264 without publishing. Neither input reached the initializer through these pads.
- The checkpoint record at $06:AC44 yields $1F18=4, player (304,1088) and camera (256,1024). From Y=768 the camera advances 32 per scan. At scan four, Y=896, placement #6 at $29:FD5D installs the type 1 ID $20 reader (384,1152) at $1818. At scan five, Y=928, #7 at $29:FD64 installs the type 3 ID $1E body (384,1175) at $0D18. The ninth scan clamps the overshoot. $00:9CF1 runs the short slots before gameplay resumes with $09CC=123, reader +$14=626, $1F39=1 and $1F40=0.
- Treat $09CC as an independent byte clock. In the CPU case the first checkpoint begins with zero and $07:C0BF and $07:C1A5 see 124 and 125. The separate Linux BSNES discovery run for linux-x2-rematch entered $00:979A with a prepared stage and began gameplay at 58. It reached 181 at the second transfer, then 182 at $07:C0BF (framecount 2286) and 183 at $07:C1A5 (2316). That offset leaves the relative pad visits and clock parity intact. The intervening emulator frames do not represent 30 active gameplay visits. The CPU regression assumes no emulator clock or input log.
- From the destination t0 the body admits despite $1FBD=$DC. At t1 the body moves to (464,1088), allocates the barrier at $0D58, then the type 1 ID $1C variant four writer at $1838. $02:E389 still sees zero and keeps 626. $04:D924 initializes private Y=1264. At t2 the reader still keeps 626 and $04:DA2D publishes 1263. At t3 the reader adopts 1263 and stages BG3 VOFS=$FF11 before the writer publishes 1262. The staged VOFS through t2 was 8.
- The floor resolves to Y=1199 on t25. The challenge begins t50. Shared Y reaches 1136 on t129, with the first hold on t130. The challenge marker on t166 starts 80 visits, fill begins t246 and HP rises on even visits t248..310. Each increment sets the high bit at $07:C26D. The HUD reasserts it at $00:D745 and consumes it at $00:D79B in the same gameplay visit. The extra full-health visit at t312 sets action zero, stores 272 in +$35 and calls the player release.
- BubbleCrabControl.Start(rematch:true) implements the stage bypass and camera offset. The reviewed BubbleCrab.OnSpawn passes cleared and fractions without that rematch argument. Verify which host creates the encounter in stage 12 before attributing a runtime mismatch. BubbleCrabWater.Start exposes the private seed, while $1F40 stays zero until the next visit. BubbleCrab.OnThink advances only a preexisting water controller. The paired controller traces in native-crab-waterline isolate synthetic initial heights. These measurements identify the ordinary initial case and the reader order on this route.
