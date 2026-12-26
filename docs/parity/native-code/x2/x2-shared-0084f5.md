# X2 — Five $F0 call sites and their inherited argument bytes

Entry `$00:84F5` at file offset `$0004F5` in the unheadered image. This short entry changes the command byte but never initializes Y. Its argument reaches both $2141 and $2143 on acceptance by the copied interrupt reader. The five call sites supply different values. A completed $8619 fade leaves 1. An input skip retains a descending count or $20. The phase-four countdown uses its incoming Y. The two options paths inherit $0C from the text writer and issue a second, zero-argument command after a yield. The $F0 wrapper and its writer need only a DBR mapping low WRAM. The reviewed caller paths use D=0, DBR=$06, M8/X8 and binary arithmetic.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D=0 | +$A8 | 2 | Combined input bytes. Only bits four through seven of their OR participate. | `00:8368`, `00:836B`, `00:836E` |
| WRAM | $1FAD | 1 | Temporary skip latch. This byte is reused for stage selection later. | `00:8363`, `00:8372`, `00:8359` |
| D=0 | +$39 | 2 | Outer and inner selectors written before the countdown request. | `00:8B4D`, `00:8C1E`, `00:8C20` |
| D=0 | +$D6 | 1 | Predecrementing delay. Zero initially incurs 255 yields. | `00:8C15`, `00:8C18` |
| D=0 | +$AD | 1 | Low two input bits admit an option change. | `00:EC00`, `00:EC02` |
| Long WRAM | $7E:FF80 | 1 | Option index before doubling. | `00:EB54`, `00:EB58` |
| Long WRAM | $7E:FFCA | 1 | Saved option and command value updated after the first yield. | `00:EC0C`, `00:EC21`, `00:EC3B` |
| D=0 | +$10 | 2 | Short text pointer resolved through DBR=$06. | `00:8674`, `00:8679`, `00:867F` |
| D=0 | +$A5 | 1 | Video command list cursor incremented by twenty on either label. | `00:867B`, `00:86CA` |
| CPU ports | $2142 | 2 | Zero followed by the inherited argument after a successful reader check. | `08:83F6`, `08:83F9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8B56` | `18 8C` | `00` | `00:8C18` | `00:8B4F` | State four countdown, skipping the initial yield. |
| `00:EB69` | `00 EC` | `00` | `00:EC00` | `00:EB5A` | Seventh word, byte offset twelve. |
| `06:8CD3` | `E3 92` | `06` | `06:92E3` | `00:8671` | Selector $32 reaches the stereo label. Its count is eight. |
| `06:8CD7` | `FD 92` | `06` | `06:92FD` | `00:8671` | Selector $34 reaches the monaural label. Its count is also eight. |
| `00:8272` | `19 86` | `00` | `00:8619` | `00:8271` | $8619 sets Y=1 even when brightness is zero. The scheduler preserves the index across yields. |
| `00:8275` | `F5 84` | `00` | `00:84F5` | `00:8274` | Submit ($F0,1). |
| `00:82EB` | `6B 81` | `00` | `00:816B` | `00:82EA` | Yield for two scheduler visits, retaining the count in Y. |
| `00:82EE` | `63 83` | `00` | `00:8363` | `00:82ED` | The skip helper may issue the command with Y in 31..1. |
| `00:831B` | `6B 81` | `00` | `00:816B` | `00:831A` | Wait for the selected duration with Y preserved. |
| `00:831E` | `63 83` | `00` | `00:8363` | `00:831D` | A newly latched input now sends ($F0,$20). |
| `00:8344` | `5F 81` | `00` | `00:815F` | `00:8343` | Suspend for one ordinary scheduler visit per published level. |
| `00:834D` | `5F 81` | `00` | `00:815F` | `00:834C` | Yield once before clearing the transient controls. |
| `00:835D` | `15 88` | `00` | `00:8815` | `00:835C` | Jump without pulling the saved copy index on the early-exit path. |
| `00:8376` | `F5 84` | `00` | `00:84F5` | `00:8375` | Submit the retained loop index. |
| `00:8C16` | `5F 81` | `00` | `00:815F` | `00:8C15` | Hold Y across each scheduler visit. |
| `00:8C23` | `F5 84` | `00` | `00:84F5` | `00:8C22` | Submit the inherited Y before the next fade. |
| `00:8C26` | `19 86` | `00` | `00:8619` | `00:8C25` | Only now set Y=1 in $8619. |
| `00:EC07` | `5F 81` | `00` | `00:815F` | `00:EC06` | Otherwise yield once. |
| `00:EC0A` | `B8 EA` | `00` | `00:EAB8` | `00:EC09` | Rejoin the controls without either submission. |
| `00:EC17` | `69 86` | `00` | `00:8669` | `00:EC16` | Append the selector $32 text row to the video list. |
| `00:EC1A` | `F5 84` | `00` | `00:84F5` | `00:EC19` | The text terminator sits at offset $0C. Submit that Y as the second byte. |
| `00:EC1D` | `5F 81` | `00` | `00:815F` | `00:EC1C` | Yield before updating the saved option. |
| `00:EC26` | `07 85` | `00` | `00:8507` | `00:EC25` | $8507 forces Y=0 and submits ($F7,0). |
| `00:EC29` | `5F 81` | `00` | `00:815F` | `00:EC28` | Yield a second time. |
| `00:EC2C` | `B8 EA` | `00` | `00:EAB8` | `00:EC2B` | Return to the control loop. |
| `00:EC31` | `69 86` | `00` | `00:8669` | `00:EC30` | Append the selector $34 row with the same layout. |
| `00:EC34` | `F5 84` | `00` | `00:84F5` | `00:EC33` | Again submit ($F0,$0C). |
| `00:EC37` | `5F 81` | `00` | `00:815F` | `00:EC36` | Yield while the old value is still present. |
| `00:EC40` | `07 85` | `00` | `00:8507` | `00:EC3F` | Submit ($F8,0). |
| `00:EC43` | `5F 81` | `00` | `00:815F` | `00:EC42` | Yield after the second command. |
| `00:EC46` | `B8 EA` | `00` | `00:EAB8` | `00:EC45` | Resume the same loop. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:8081` | `030081` | `00:82FE` | 6 | 1 | 1 | 6 | Descending indices five through zero. The six bytes combine source and wait nibbles. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:84F5

Command entry with no LDY. The $850B writer is detailed in x2-shared-0084ef.

```asm
; Source    M   X   Instruction       Interpretation
00:84F5   8   8   SEP #$30          ; Force M8 and X8. Narrowing preserves the low index bytes and B.
00:84F7   8   8   LDA #$F0          ; Ignore incoming A low.
00:84F9   8   8   BRA $00:850B      ; Skip $8507 and enter $850B. RTS leaves Y low, X=W+2, A=(W+2) AND $1E, N clear, Z from A low, C and V unchanged.
```

### 08:83E1

Reader decision after $2141 has received the saved Y.

Executed from `7E:23E1` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83E1  7E:23E1   8   8   LDA $09A2,X
08:83E4  7E:23E4   8   8   CMP #$F0          ; Equality at the lower boundary keeps carry set.
08:83E6  7E:23E6   8   8   BCC $08:83FC
08:83E8  7E:23E8   8   8   CMP #$FE          ; The next comparison clears carry for $F0.
08:83EA  7E:23EA   8   8   BCC $08:83F6      ; Take the middle-range auxiliary branch.
```

### 08:83F6

Accepted $F0 request, immediately before STA $2140.

Executed from `7E:23F6` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83F6  7E:23F6   8   8   STZ $2142         ; Clear the handshake port on the CPU side.
08:83F9  7E:23F9   8   8   STY $2143         ; Mirror the argument to port 3. The high-command constant is bypassed.
```

### 00:8271

Site one. Opening fade prior to the $1E delay.

```asm
; Source    M   X   Instruction       Interpretation
00:8271   8   8   JSR $8619         ; $8619 sets Y=1 even when brightness is zero. The scheduler preserves the index across yields.
00:8274   8   8   JSR $84F5         ; Submit ($F0,1).
```

### 00:82DA

First caller of the shared skip test. The last valid argument is 1.

```asm
; Source    M   X   Instruction       Interpretation
00:82DA   8   8   LDY #$20          ; Start at 32.
00:82DC   8   8   DEY               ; Decrement before testing zero.
00:82DD   8   8   BEQ $00:82F4      ; Zero leaves before the input test.
00:82DF   8   8   TYA
00:82E0   8   8   ORA #$E0
00:82E2   8   8   STA $CB           ; Publish the descending level with the three high bits set.
00:82E4   8   8   STA $CC
00:82E6   8   8   STA $CD
00:82E8   8   8   LDA #$02
00:82EA   8   8   JSR $816B         ; Yield for two scheduler visits, retaining the count in Y.
00:82ED   8   8   JSR $8363         ; The skip helper may issue the command with Y in 31..1.
00:82F0   8   8   BNE $00:832B      ; Either an old latch or a new event bypasses the rest of this sequence.
00:82F2   8   8   BRA $00:82DC
```

### 00:82FB

Second caller of the skip test. Six outer indices select a source and a delay.

```asm
; Source    M   X   Instruction       Interpretation
00:82FB   8   8   LDY #$05
00:82FD   8   8   PHY               ; Save the outer index as one byte.
00:82FE   8   8   LDA $8081,Y       ; High nibble selects a source offset, low nibble gives the later wait.
00:8301   8   8   STA $00
00:8303   8   8   AND #$F0
00:8305   8   8   TAX
00:8306   8   8   LDY #$00
00:8308   8   8   LDA $0300,X       ; Copy exactly 32 bytes, leaving Y=$20.
00:830B   8   8   STA $0340,Y
00:830E   8   8   INX
00:830F   8   8   INY
00:8310   8   8   CPY #$20
00:8312   8   8   BCC $00:8308
00:8314   8   8   STY $A1           ; Mark the destination change with the final count.
00:8316   8   8   LDA $00
00:8318   8   8   AND #$0F
00:831A   8   8   JSR $816B         ; Wait for the selected duration with Y preserved.
00:831D   8   8   JSR $8363         ; A newly latched input now sends ($F0,$20).
00:8320   8   8   BNE $00:832B      ; A taken branch skips the following PLY.
00:8322   8   8   PLY               ; In the ordinary loop restore the saved index before decrement.
00:8323   8   8   DEY
00:8324   8   8   BPL $00:82FD
```

### 00:832B

Completion shared by both skip paths. Y begins one below the retained level.

```asm
; Source    M   X   Instruction       Interpretation
00:832B   8   8   LDA #$BF
00:832D   8   8   STA $CA
00:832F   8   8   LDA $CB
00:8331   8   8   AND #$1F          ; The low five bits of the first color byte set the initial level.
00:8333   8   8   DEC A
00:8334   8   8   TAY
00:8335   8   8   INY               ; Increment before testing. A level of 31 immediately reaches the blank branch.
00:8336   8   8   CPY #$1F
00:8338   8   8   BEQ $00:8348
00:833A   8   8   TYA
00:833B   8   8   ORA #$E0
00:833D   8   8   STA $CB           ; Publish the same packed byte to all three components.
00:833F   8   8   STA $CC
00:8341   8   8   STA $CD
00:8343   8   8   JSR $815F         ; Suspend for one ordinary scheduler visit per published level.
00:8346   8   8   BRA $00:8335
```

### 00:8348

Clear the temporary latch and hand off to opening dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:8348   8   8   LDA #$80
00:834A   8   8   STA $B4           ; Set the forced blank shadow.
00:834C   8   8   JSR $815F         ; Yield once before clearing the transient controls.
00:834F   8   8   STZ $CA
00:8351   8   8   LDA #$E0
00:8353   8   8   STA $CB
00:8355   8   8   STA $CC
00:8357   8   8   STA $CD
00:8359   8   8   STZ $1FAD         ; Reset the skip latch before stage work.
00:835C   8   8   JMP $8815         ; Jump without pulling the saved copy index on the early-exit path.
```

### 00:8363

Site two. A nonzero prior latch supplies the branch result without another submission.

```asm
; Source    M   X   Instruction       Interpretation
00:8363   8   8   LDA $1FAD
00:8366   8   8   BNE $00:837A      ; Return with Z clear for any already latched mask.
00:8368   8   8   LDA $00A8
00:836B   8   8   ORA $00A9         ; Test both input bytes together.
00:836E   8   8   AND #$F0
00:8370   8   8   BEQ $00:837A      ; Zero mask returns with Z set.
00:8372   8   8   STA $1FAD         ; Latch high bits once.
00:8375   8   8   JSR $84F5         ; Submit the retained loop index.
00:8378   8   8   LDA #$01          ; Override the returned cursor so wrap cannot prevent the skip.
00:837A   8   8   RTS
```

### 00:8B4D

Program-bank inner dispatch from x2-additional-checkpoints-06.

```asm
; Source    M   X   Instruction       Interpretation
00:8B4D   8   8   LDX $3A           ; Inner state is a byte offset.
00:8B4F   8   8   JMP ($8B52,X)     ; Offset four selects the decrement itself.
```

### 00:8C15

Site three. Enter at $8C18, reaching the yield only after a nonzero decrement.

```asm
; Source    M   X   Instruction       Interpretation
00:8C15   8   8   JSR $815F         ; Hold Y across each scheduler visit.
00:8C18   8   8   DEC $D6           ; Initial n costs (n-1) modulo 256 yields.
00:8C1A   8   8   BNE $00:8C15
00:8C1C   8   8   LDA #$06
00:8C1E   8   8   STA $39           ; Set outer state six.
00:8C20   8   8   STZ $3A           ; Reset the inner selector.
00:8C22   8   8   JSR $84F5         ; Submit the inherited Y before the next fade.
00:8C25   8   8   JSR $8619         ; Only now set Y=1 in $8619.
```

### 00:EB54

Options row dispatch. The existing $84EF note covers selector seven.

```asm
; Source    M   X   Instruction       Interpretation
00:EB54   8   8   LDA $7EFF80       ; Read the option index.
00:EB58   8   8   ASL A
00:EB59   8   8   TAX
00:EB5A   8   8   JMP ($EB5D,X)     ; Doubled selector six reaches the toggle.
```

### 00:EC00

Idle option row.

```asm
; Source    M   X   Instruction       Interpretation
00:EC00   8   8   LDA $AD
00:EC02   8   8   AND #$03
00:EC04   8   8   BNE $00:EC0C      ; Either low bit selects the active path.
00:EC06   8   8   JSR $815F         ; Otherwise yield once.
00:EC09   8   8   JMP $EAB8         ; Rejoin the controls without either submission.
```

### 00:EC0C

Site four. Transition into $F7 from any other stored value.

```asm
; Source    M   X   Instruction       Interpretation
00:EC0C   8   8   LDA $7EFFCA
00:EC10   8   8   CMP #$F7
00:EC12   8   8   BEQ $00:EC2E      ; Exactly $F7 takes the opposite arm.
00:EC14   8   8   LDA #$32
00:EC16   8   8   JSR $8669         ; Append the selector $32 text row to the video list.
00:EC19   8   8   JSR $84F5         ; The text terminator sits at offset $0C. Submit that Y as the second byte.
00:EC1C   8   8   JSR $815F         ; Yield before updating the saved option.
00:EC1F   8   8   LDA #$F7
00:EC21   8   8   STA $7EFFCA       ; Set the new value before queuing it.
00:EC25   8   8   JSR $8507         ; $8507 forces Y=0 and submits ($F7,0).
00:EC28   8   8   JSR $815F         ; Yield a second time.
00:EC2B   8   8   JMP $EAB8         ; Return to the control loop.
```

### 00:EC2E

Site five. Transition from $F7 into $F8.

```asm
; Source    M   X   Instruction       Interpretation
00:EC2E   8   8   LDA #$34
00:EC30   8   8   JSR $8669         ; Append the selector $34 row with the same layout.
00:EC33   8   8   JSR $84F5         ; Again submit ($F0,$0C).
00:EC36   8   8   JSR $815F         ; Yield while the old value is still present.
00:EC39   8   8   LDA #$F8
00:EC3B   8   8   STA $7EFFCA       ; Replace the stored option.
00:EC3F   8   8   JSR $8507         ; Submit ($F8,0).
00:EC42   8   8   JSR $815F         ; Yield after the second command.
00:EC45   8   8   JMP $EAB8         ; Resume the same loop.
```

### 00:8669

Relevant $8669 argument provenance. The complete parser is covered in x2-service-7e219d.

```asm
; Source    M   X   Instruction       Interpretation
00:8669   8   8   SEP #$30
00:866B   8   8   STA $02
00:866D   8   8   AND #$7F          ; Mask bit seven and double the selector.
00:866F   8   8   ASL A
00:8670   8   8   TAY
00:8671   8   8   LDA $8C6F,Y       ; Read the low pointer byte in DBR=$06.
00:8674   8   8   STA $10
00:8676   8   8   LDA $8C70,Y       ; Read the adjacent high byte.
00:8679   8   8   STA $11
00:867B   8   8   LDX $A5
00:867D   8   8   LDY #$00          ; Start parsing at byte zero.
00:867F   8   8   LDA ($10),Y
00:8681   8   8   BEQ $00:86CA      ; After the four-byte header and eight items, the zero terminator exits with Y=12.
```

### 00:86CA

Parser return.

```asm
; Source    M   X   Instruction       Interpretation
00:86CA   8   8   STX $A5           ; Save the video-list cursor. Y remains the terminator index.
00:86CC   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-0084ef.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-06.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp/Engine/Sound/NativeSoundPlayback.cs`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `tools/parity/test_x2_scene_services.py`

## Open questions

- X2NmiAudioState includes $F0 in the accepted 478-master-cycle class. The two threshold branches agree with that grouping. NativeSoundRequest carries one command, context and frame. NativeSoundPlayback.Play optionally deduplicates on the frame and dispatches by command. This interface does not represent the second byte, ring cursors or port order. Determine whether the receiver uses the varying $F0 argument before proposing host changes.
- Regression runs option selector six from the actual indexed jump. Both text paths append twenty bytes and queue ($F0,$0C). A simulated yield separates that pair from ($F7,0) or ($F8,0). The no-input path has just one yield and no queue write.
- The skip tests preserve Y across scheduler calls. On the copy path the saved loop index remains on the stack through $881D, even after the latch is cleared. Measure when S is replaced and the live Y distribution on $8C18 entry. No consumer-side effect, cross-game equivalence or timing parity is assumed.
