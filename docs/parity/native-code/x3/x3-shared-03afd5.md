# X3 — Checkpoint three and the two fixed actors paired with stage 00 event $19

$03:AFD5 (headerless file offset $01AFD5). The temporary redirect from stage one chooses mode 8. The all-eight route through $00:9E24 chooses mode $0A at $03:B020 (file $01B020). D=$0CC8 for these fixed-slot handlers, DBR=$06, M8/X8 and decimal clear on the incoming scan. The event writes the header after the fixed and player passes, so the first fixed visit is on the next pass. Bit 6 of $1FB2 can suppress the $0A actor while the parent event continues.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fixed actor D=$0CC8 | +$02 | 1 | Even substep. The four shared pointers in mode $0A implement four busy and release pairs. | `03:AFD5`, `03:B020`, `03:B085`, `03:B09C`, `03:B0B5`, `03:B0CD` |
| Fixed actor D=$0CC8 | +$05 | 2 | Integer X. In mode 8 use scroll+144. In mode $0A use player X minus 32. | `03:AFEB`, `03:B05E` |
| Fixed actor D=$0CC8 | +$08 | 2 | Integer Y. In mode 8 use scroll+167. In mode $0A use player Y, then test after integration. | `03:AFF4`, `03:B063`, `03:B075` |
| Fixed actor D=$0CC8 | +$0F | 1 | Prior animation marker. Bit 7 starts the four-window hold only after landing. | `03:B095` |
| Fixed actor D=$0CC8 | +$11 | 1 | Attribute byte with bit 6 set on each landing wait. | `03:B093` |
| Fixed actor D=$0CC8 | +$1A | 2 | Mode 8 zeroes this word without moving the fixed origin. | `03:AFF6` |
| Fixed actor D=$0CC8 | +$1C | 2 | Mode 8 stores positive 2726. Mode $0A reaches the shared setup that starts at negative 2726 and subtracts it each step. | `03:AFFB`, `03:AF4E`, `03:B068` |
| Fixed actor D=$0CC8 | +$2B | 1 | Only bit two is tested at the floor gate. | `03:B07F` |
| Fixed actor D=$0CC8 | +$3C | 1 | Byte value 60 at landing marker, no observed decrement while waiting. | `03:B0A6` |
| Fixed actor D=$0CC8 | +$43 | 1 | Restored selector $1C for the temporary checkpoint and $50 for the regular route. | `03:B007`, `03:B0A2` |
| Low WRAM | $09DA | 1 | Player action sampled before the player pass. Gate on $22 for entry and $34 for departure. | `03:B04D`, `03:B0BE` |
| Low WRAM | $1FB2 | 1 | Bit 6 clears only the mode $0A actor at initialization. | `03:B043` |
| Low WRAM | $1F3F | 1 | Sign set allows progress on the first half of each pair. Sign clear permits the other half at $03:BAD1. | `03:B00E`, `03:B0AD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:A82F` | `D5 AF` | `03` | `03:AFD5` | `03:A824` | +$01=8, paired with selector $53. |
| `03:A831` | `20 B0` | `03` | `03:B020` | `03:A824` | +$01=$0A, paired with selector $3D and follow-ups. |
| `03:AFDA` | `E2 AF` | `03` | `03:AFE2` | `03:AFD7` | Set camera-relative coordinates. |
| `03:AFDC` | `0E B0` | `03` | `03:B00E` | `03:AFD7` | Wait for busy. |
| `03:AFDE` | `D1 BA` | `03` | `03:BAD1` | `03:AFD7` | Shared busy and release handler from x3-shared-03aef9. |
| `03:AFE0` | `1D B0` | `03` | `03:B01D` | `03:AFD7` | Keep updating the restored pose. |
| `03:B025` | `43 B0` | `03` | `03:B043` | `03:B022` | Suppress or initialize. |
| `03:B027` | `68 B0` | `03` | `03:B068` | `03:B022` | Fall and test floor. |
| `03:B029` | `91 B0` | `03` | `03:B091` | `03:B022` | Wait for landing marker. |
| `03:B02B` | `AD B0` | `03` | `03:B0AD` | `03:B022` | Wait for busy 1. |
| `03:B02D` | `D1 BA` | `03` | `03:BAD1` | `03:B022` | Wait for release 1. |
| `03:B02F` | `AD B0` | `03` | `03:B0AD` | `03:B022` | Wait for busy 2. |
| `03:B031` | `D1 BA` | `03` | `03:BAD1` | `03:B022` | Wait for release 2. |
| `03:B033` | `AD B0` | `03` | `03:B0AD` | `03:B022` | Wait for busy 3. |
| `03:B035` | `D1 BA` | `03` | `03:BAD1` | `03:B022` | Wait for release 3. |
| `03:B037` | `AD B0` | `03` | `03:B0AD` | `03:B022` | Wait for busy 4. |
| `03:B039` | `D1 BA` | `03` | `03:BAD1` | `03:B022` | Wait for release 4. |
| `03:B03B` | `BE B0` | `03` | `03:B0BE` | `03:B022` | Wait for player departure. |
| `03:B03D` | `CF A9` | `03` | `03:A9CF` | `03:B022` | Shared launch marker. |
| `03:B03F` | `EE A9` | `03` | `03:A9EE` | `03:B022` | Shared ascent and previous visibility. |
| `03:B041` | `FF A9` | `03` | `03:A9FF` | `03:B022` | Clear the active header. |
| `03:B000` | `49 BB` | `03` | `03:BB49` | `03:AFFF` | Group $4B and descriptor $DB47. |
| `03:B003` | `9D BA` | `03` | `03:BA9D` | `03:B002` | Install the two palette requests and shared contact pointer, advance +$02 by two. |
| `03:B00C` | `04 BB` | `03` | `03:BB04` | `03:B00B` | Select $1F now and tail through the common update. |
| `03:B01A` | `36 D6 02` | encoded | `02:D636` | `03:B019` | Refresh placement on both paths without $04:B94A here. |
| `03:B01E` | `11 BB` | `03` | `03:BB11` | `03:B01D` | Advance the restored pose even if the busy bit rises again. |
| `03:B04B` | `FF A9` | `03` | `03:A9FF` | `03:B04A` | Set bit. Jump to the shared STZ +$00, leaving +$01 and the parent intact. |
| `03:B066` | `49 AF` | `03` | `03:AF49` | `03:B065` | Jump with M16/X8 into the alternate setup, before the common fall velocity. |
| `03:AF4C` | `37 BB` | `03` | `03:BB37` | `03:AF4B` | Use group $4A and descriptor $D6A8. |
| `03:AF4F` | `9D BA` | `03` | `03:BA9D` | `03:AF4E` | Shared contact record $B40E and attributes $2C. Continue with byte registers into the width-normalizing REP at $03:AF51 in x3-shared-03aef9. It stores X velocity zero and Y velocity $F55A. |
| `03:B069` | `8E D7 02` | encoded | `02:D78E` | `03:B068` | Subtract signed Y velocity in 8.8, normally adding 2726 subpixels here. |
| `03:B07C` | `F7 C0 04` | encoded | `04:C0F7` | `03:B07B` | Use the existing actor and stage foreground. |
| `03:B08C` | `04 BB` | `03` | `03:BB04` | `03:B08B` | Start selector $7E on contact. |
| `03:B08F` | `11 BB` | `03` | `03:BB11` | `03:B08E` | M16 after the camera gate or M8 after a contact miss. The jump has the same length and $03:BB11 normalizes both widths. |
| `03:B09A` | `11 BB` | `03` | `03:BB11` | `03:B099` | Ordinary advance while the marker is nonnegative. |
| `03:B0AB` | `04 BB` | `03` | `03:BB04` | `03:B0AA` | Select the held pose immediately. |
| `03:B0B3` | `11 BB` | `03` | `03:BB11` | `03:B0B2` | While clear the pose advances without moving the selector. |
| `03:B0BC` | `04 BB` | `03` | `03:BB04` | `03:B0BB` | Choose $87. $03:BAD1 later restores $50 and advances two more. |
| `03:B0C6` | `4A B9 04` | encoded | `04:B94A` | `03:B0C5` | Advance the current animation during the wait. |
| `03:B0CA` | `36 D6 02` | encoded | `02:D636` | `03:B0C9` | This path skips the cached image comparison at $03:BB1E. |
| `03:B0D4` | `2B 80 01` | encoded | `01:802B` | `03:B0D3` | Enter the CPU command interface with A=$11. No device behavior inferred. |
| `03:B0DA` | `04 BB` | `03` | `03:BB04` | `03:B0D9` | Selector $7F. The remaining marker, rise and deactivation handlers are shared with earlier modes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:A822

Reuse the outer dispatch to bind +$01 entries 8 and $0A.

```asm
; Source    M   X   Instruction       Interpretation
03:A822   8   8   LDX $01           ; Byte selector set by $08:D730. No scaling here.
03:A824   8   8   JMP ($A827,X)     ; PBR $03 supplies both table and target bank.
```

### 03:AFD5

Temporary checkpoint. Four even offsets into a word table.

```asm
; Source    M   X   Instruction       Interpretation
03:AFD5   8   8   LDX $02           ; The event clears this byte independently of its own +$03 latch.
03:AFD7   8   8   JMP ($AFDA,X)     ; No bounds check. The last entry loops without incrementing.
```

### 03:AFE2

Temporary fixed pose. Two independent 16-bit additions.

```asm
; Source    M   X   Instruction       Interpretation
03:AFE2   8   8   REP #$20
03:AFE4  16   8   LDA $1E5D         ; Camera X plus 144 gives 7056.
03:AFE7  16   8   CLC
03:AFE8  16   8   ADC #$0090
03:AFEB  16   8   STA $05
03:AFED  16   8   LDA $1E60         ; Camera Y plus 167 gives 679. No player coordinate is read.
03:AFF0  16   8   CLC
03:AFF1  16   8   ADC #$00A7
03:AFF4  16   8   STA $08
03:AFF6  16   8   STZ $1A           ; No horizontal velocity.
03:AFF8  16   8   LDA #$0AA6
03:AFFB  16   8   STA $1C           ; The positive $0AA6 word is stored but not integrated by the tested hold.
03:AFFD  16   8   SEP #$30
03:AFFF   8   8   JSR $BB49         ; Group $4B and descriptor $DB47.
03:B002   8   8   JSR $BA9D         ; Install the two palette requests and shared contact pointer, advance +$02 by two.
03:B005   8   8   LDA #$1C
03:B007   8   8   STA $43           ; Restore selector $1C after the busy bit falls.
03:B009   8   8   LDA #$1F
03:B00B   8   8   JMP $BB04         ; Select $1F now and tail through the common update.
```

### 03:B00E

Wait for the first negative $1F3F.

```asm
; Source    M   X   Instruction       Interpretation
03:B00E   8   8   LDA $1F3F
03:B011   8   8   BMI $03:B015      ; BMI uses bit seven of the shared dialogue status. It does not test an animation marker.
03:B013   8   8   BRA $03:B019      ; No request and no selector increment on the clear path.
```

### 03:B015

Enter the shared busy loop or keep the existing pose.

```asm
; Source    M   X   Instruction       Interpretation
03:B015   8   8   INC $02           ; Offset 2 becomes 4 once.
03:B017   8   8   INC $02
03:B019   8   8   JML $02D636       ; Refresh placement on both paths without $04:B94A here.
```

### 03:B01D

Remain at offset six until external teardown.

```asm
; Source    M   X   Instruction       Interpretation
03:B01D   8   8   JMP $BB11         ; Advance the restored pose even if the busy bit rises again.
```

### 03:B020

Regular checkpoint. Fifteen even offsets.

```asm
; Source    M   X   Instruction       Interpretation
03:B020   8   8   LDX $02           ; Load +$02 rather than the parent selector at event +$1F.
03:B022   8   8   JMP ($B025,X)     ; Four consecutive wait and release pairs use the same two addresses.
```

### 03:B043

Check the independent actor suppression flag first.

```asm
; Source    M   X   Instruction       Interpretation
03:B043   8   8   LDA $1FB2
03:B046   8   8   BIT #$40          ; BIT immediate tests bit 6 through Z.
03:B048   8   8   BEQ $03:B04D
03:B04A   8   8   JMP $A9FF         ; Set bit. Jump to the shared STZ +$00, leaving +$01 and the parent intact.
```

### 03:B04D

Wait for the low action byte to equal $22.

```asm
; Source    M   X   Instruction       Interpretation
03:B04D   8   8   LDA $09DA         ; No substate check. An already grounded player in action zero cannot start the fall.
03:B050   8   8   CMP #$22
03:B052   8   8   BEQ $03:B055
03:B054   8   8   RTL               ; Return without a common placement update.
```

### 03:B055

Copy player integer position with a horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
03:B055   8   8   REP #$20
03:B057  16   8   LDA $09DD         ; Subtract 32 from X using the 16-bit addend $FFE0.
03:B05A  16   8   CLC
03:B05B  16   8   ADC #$FFE0
03:B05E  16   8   STA $05
03:B060  16   8   LDA $09E0         ; Y is the current integer, independent of camera and fractional Y.
03:B063  16   8   STA $08
03:B065  16   8   JMP $AF49         ; Jump with M16/X8 into the alternate setup, before the common fall velocity.
```

### 03:AF49

Separate entry between the Maoh branch and its target.

```asm
; Source    M   X   Instruction       Interpretation
03:AF49  16   8   SEP #$30          ; The earlier branch at $03:AF47 bypasses this setup. This entry forces byte registers.
03:AF4B   8   8   JSR $BB37         ; Use group $4A and descriptor $D6A8.
03:AF4E   8   8   JSR $BA9D         ; Shared contact record $B40E and attributes $2C. Continue with byte registers into the width-normalizing REP at $03:AF51 in x3-shared-03aef9. It stores X velocity zero and Y velocity $F55A.
```

### 03:B068

Motion before the contact gate.

```asm
; Source    M   X   Instruction       Interpretation
03:B068   8   8   JSL $02D78E       ; Subtract signed Y velocity in 8.8, normally adding 2726 subpixels here.
03:B06C   8   8   REP #$20
03:B06E  16   8   LDA $1E60
03:B071  16   8   CLC               ; Camera Y plus 128, ignoring carry-out.
03:B072  16   8   ADC #$0080
03:B075  16   8   CMP $08           ; Subtract post-motion integer Y for flags only.
03:B077  16   8   BPL $03:B08E      ; N clear skips contact, including equality. With camera 512, Y=641 and $8280 both probe, $8281 wraps back to no probe.
```

### 03:B079

Only floor bit two ends the fall.

```asm
; Source    M   X   Instruction       Interpretation
03:B079  16   8   SEP #$20          ; N set from the preceding word compare. Restore M8.
03:B07B   8   8   JSL $04C0F7       ; Use the existing actor and stage foreground.
03:B07F   8   8   LDA $2B
03:B081   8   8   BIT #$04          ; Z set skips the step increment even past the camera threshold.
03:B083   8   8   BEQ $03:B08E
03:B085   8   8   INC $02           ; Step 2 becomes 4.
03:B087   8   8   INC $02
03:B089   8   8   LDA #$7E
03:B08B   8   8   JMP $BB04         ; Start selector $7E on contact.
```

### 03:B08E

Both skip paths share this absolute jump.

```asm
; Source    M   X   Instruction       Interpretation
03:B08E  16   8   JMP $BB11         ; M16 after the camera gate or M8 after a contact miss. The jump has the same length and $03:BB11 normalizes both widths.
```

### 03:B091

Turn on the first pass after contact. Wait for a negative marker.

```asm
; Source    M   X   Instruction       Interpretation
03:B091   8   8   LDA #$40
03:B093   8   8   TSB $11           ; TSB sets orientation bit 6 without erasing the remaining attributes.
03:B095   8   8   LDA $0F           ; Consume the previous animation marker. The tested marker first becomes negative on the preceding pass.
03:B097   8   8   BMI $03:B09C
03:B099   8   8   JMP $BB11         ; Ordinary advance while the marker is nonnegative.
```

### 03:B09C

Install the post-landing hold.

```asm
; Source    M   X   Instruction       Interpretation
03:B09C   8   8   INC $02           ; Step 4 becomes 6.
03:B09E   8   8   INC $02
03:B0A0   8   8   LDA #$50
03:B0A2   8   8   STA $43           ; Save selector $50 for all four returns from $03:BAD1.
03:B0A4   8   8   LDA #$3C
03:B0A6   8   8   STA $3C           ; Write sixty as a byte. It stays at sixty across the tested four window pairs.
03:B0A8   8   8   LDA #$50
03:B0AA   8   8   JMP $BB04         ; Select the held pose immediately.
```

### 03:B0AD

Steps 6, $0A, $0E and $12.

```asm
; Source    M   X   Instruction       Interpretation
03:B0AD   8   8   LDA $1F3F
03:B0B0   8   8   BMI $03:B0B5      ; Each observed clear-to-busy transition permits a step. The actual branch is level sensitive.
03:B0B2   8   8   JMP $BB11         ; While clear the pose advances without moving the selector.
```

### 03:B0B5

Start a shared busy substate.

```asm
; Source    M   X   Instruction       Interpretation
03:B0B5   8   8   INC $02           ; Advance by two, no local window number or child pointer.
03:B0B7   8   8   INC $02
03:B0B9   8   8   LDA #$87
03:B0BB   8   8   JMP $BB04         ; Choose $87. $03:BAD1 later restores $50 and advances two more.
```

### 03:B0BE

After four releases, wait for the player action itself.

```asm
; Source    M   X   Instruction       Interpretation
03:B0BE   8   8   LDA $09DA
03:B0C1   8   8   CMP #$34          ; Action $34 at $09DA, not the earlier queued request $B4.
03:B0C3   8   8   BEQ $03:B0CD
03:B0C5   8   8   JSL $04B94A       ; Advance the current animation during the wait.
03:B0C9   8   8   JML $02D636       ; This path skips the cached image comparison at $03:BB1E.
```

### 03:B0CD

Start the fixed actor departure.

```asm
; Source    M   X   Instruction       Interpretation
03:B0CD   8   8   INC $02           ; Step $16 becomes $18.
03:B0CF   8   8   INC $02
03:B0D1   8   8   LDA #$11
03:B0D3   8   8   JSL $01802B       ; Enter the CPU command interface with A=$11. No device behavior inferred.
03:B0D7   8   8   LDA #$7F
03:B0D9   8   8   JMP $BB04         ; Selector $7F. The remaining marker, rise and deactivation handlers are shared with earlier modes.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-pool-f527-19.md`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-shared-03ba9d.md`
- `docs/parity/native-code/x3/x3-shared-03aef9.md`
- `docs/parity/native-code/x3/x3-shared-03a85c.md`
- `docs/parity/native-code/x3/x3-shared-04a09e.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-shared-00e66f.md`
- `tools/parity/test_x3_gauntlet_history.py`
- `tools/parity/test_x3_player_requests.py`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Players/X3CapsuleDialogueWindowControl.cs`

## Open questions

- Regression. test_x3_intro_window.py scans the original stage 00 column with camera X=6848, then supplies (6912,512), player (7008,512) with fractional fields from waiting(), action $22 and the standard test foreground. After the event pass the current player Y is 511. Isolated mode $0A first runs on t1. Contact is queried at t14..17 and succeeds at t17. The hold begins at t25. Four supplied busy pulses at t31, 33, 35 and 37 alternate with release visits. With action $34 supplied on t42 the release marker is consumed on t50, motion starts on t51, the last upward step reaches Y=466 on t70 and the header clears on t71.
- Optional --complete uses the scheduler and the copied list drains from test_x3_gauntlet_history.py. Supply stage 1 checkpoint 2 and all eight acquisition flags, CPU command suppression, no preceding encounter and only mapped high-byte bit 7 when $00:E728 or $00:E975 reads $0A0F. These are scheduler grants under a controlled input model. No text, sound, imagery, interrupts or elapsed video times are inferred.
- With stage selector 6, count one and $1F1C=$80, $00:9D02 sets bit 6 of $1FB2 and $00:A0B4 preserves the stage and checkpoint. Grant 94 enters $00:A578. Event $19 starts in $1878 at grant 143 and the fixed actor at 144. The only $02:FCB1 request is $53 at 175. Busy clears at 537. Grant 538 restores the fixed pose and queues $B4. Grant 570 reports $FF at $04:A0FF and enters $00:A15E.
- The regular control enters selector $0A, substep 2, with $1FAF=0 and $1FB0 clear. At grant 38 $00:9E24 reaches $00:A578. Event $19 starts at grant 87. The first fixed update at 88 uses Y=512, reaches floor Y=679 at 104 and starts the hold at 112. Factory requests $3D, $15, $16 and $17 arrive at grants 119, 1058, 1125 and 1433. The busy bit clears at 1057, 1124, 1432 and 1572. The intervening fixed visit sees the clear bit before the parent can post the next request.
- Grant 1573 restores the fixed pose and queues player request $B4. The player consumes it at 1574. The fixed actor first sees action $34 at 1575, rises on 1584, observes its prior visibility clear at 1603 and clears its header at 1604. Grant 1605 writes $1F36=$FF on the player pass. Stop at $00:9EE3 before the next stage operation. Unlike the earlier Maoh owner, this fixed actor never writes the stage completion byte itself.
- Control with $1FB2 bit 6 also set on the regular route. At grant 88 the fixed actor clears only the low header byte. The event still requests $3D at 119 and $16 at 1058. The final release comes at 1413. It posts $B4 at 1414 and reaches the player signal at 1446, 159 grants earlier than the four-window case.
- XSharp. The stage 00 export retains native event 99 without a same-origin entity. LevelEntityLoader resolves original_object entities and X3CapsuleDialogueWindowControl provides a capsule window. Neither fact confirms admission of this type-one event or the separate fixed actor. Check the stage-level event adapter and observe the relative scan order before assigning managed timing.
