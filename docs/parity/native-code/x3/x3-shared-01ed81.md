# X3 — X2 scene handlers retained outside the ordinary X3 dispatch tables

The USA X3 image contains 836 consecutive bytes from $01:ED81 through $01:F0C4 (file $00ED81 through $00F0C4) plus the position copier at $04:D8C4 (file $0258C4). Compare the X2 opening and checkpoint routines from $2A:F1C4 through $2A:F532. X3 has different service calls, state addresses and missing sections. No ordinary X3 invocation is established. The probes distinguish two real dispatch scans from direct calls to the four candidate controllers. Entry assumptions are DBR=$06, an initialized low WRAM slot in D and 8-bit A and indexes except at explicitly marked continuations. Two X3 scans from $80:DB07 and $80:DB2C reach $80:F6C7 four times each with the first four slots populated by selectors $41..$44. None of the seven decoded X3 dispatch tables selects these starts. The corresponding X2 selectors are $2A:F1C4, $04:8000, $2A:F298 and $2A:F40D. The one-pixel camera step belongs to family zero $19 at $2A:F277 in X2 and the direct candidate $01:EE34 in X3. The X1 directory for family zero has only 23 slots. Its family one selectors $41..$44 lead to $88:E3DE, $88:D852, $88:CF4A and $83:F781.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small slot D | +$01 | 1 | Lifecycle. Byte offsets 0, 2 and 4 select initialization, active and release. | `01:ED81`, `01:EE55`, `01:EFA8` |
| Small slot D | +$02 | 1 | Action or one-shot latch chosen within the current role. | `01:EDA4`, `01:EE94`, `01:EF4F`, `01:EFF7` |
| Small slot D | +$0B | 1 | Role. Doubled only for the role dispatch or the speed word. | `01:EE6A`, `01:EE78`, `01:EF91`, `01:EFE5` |
| Small slot D | +$0C | 2 | Owner address, then read with wide X. No generation check. | `01:EF39`, `01:F03A`, `01:F05A`, `01:F0BF` |
| Small slot D | +$0E | 1 | Previous visibility. Zero can trigger a delayed release before one last move. | `01:EF9B`, `01:EFA1`, `01:EFA3` |
| Small slot D | +$0F | 1 | Script marker. Bit seven switches and then releases the follower. | `01:EF4B`, `01:EF5E` |
| Small slot D | +$10 | 1 | 240-visit byte timer. The special and periodic requests see different samples. | `01:EECA`, `01:EEF1`, `01:EEFA`, `01:F096` |
| Small slot D | +$1A | 2 | Signed horizontal displacement in 1/256 pixel units. | `01:F046`, `01:F04B` |
| Small slot D | +$1C | 2 | Upward displacement in 1/256 pixel units. The main role rises by a quarter pixel. | `01:EED7`, `01:EF96`, `01:EE99` |
| Small slot D | +$1F | 1 | Suppress submission while allowing animation and integration. | `01:EE68`, `01:EE83`, `01:EEAE`, `01:EEC6` |
| WRAM | $00CB | 3 | Three color shadow bytes decremented and restored in parallel. | `01:EEB9`, `01:EEDC`, `01:EF1B` |
| WRAM | $1F36 | 1 | End request written by either isolated path. No downstream stage transition is assumed. | `01:EE41`, `01:EF33` |
| WRAM | $1F3F | 1 | Bit seven selects dialogue continuation and suppresses the camera path's end request. | `01:EDFE`, `01:EE3A` |
| WRAM | $1E60 | 2 | Camera top copied to $1E7C before the one-pixel step. | `01:EE46`, `01:EE49`, `01:EE4F` |
| WRAM | $1FB0 | 1 | Bit 5 permits one branch. A new request replaces the entire byte with $20. | `01:EDD2`, `01:EDDB` |
| WRAM | $1FD1 | 1 | Two nibbles join $1FD4 in the departure gate. | `01:EFB3`, `01:EFB6`, `01:EFBA`, `01:EFBE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:ED86` | `8C ED` | `01` | `01:ED8C` | `01:ED83` | Byte offset 0. Set the initial display state. |
| `01:ED88` | `A4 ED` | `01` | `01:EDA4` | `01:ED83` | Byte offset 2. Handle dialogue conditions. |
| `01:ED8A` | `30 EE` | `01` | `01:EE30` | `01:ED83` | Byte offset 4. Release the slot. |
| `01:EDB6` | `BE ED` | `01` | `01:EDBE` | `01:EDA6` | Byte offset 0. Wait for player action zero. |
| `01:EDB8` | `FE ED` | `01` | `01:EDFE` | `01:EDA6` | Byte offset 2. Handle the dialogue status. |
| `01:EDBA` | `1E EE` | `01` | `01:EE1E` | `01:EDA6` | Byte offset 4. Wait for a change of display mode. |
| `01:EDBC` | `2F EE` | `01` | `01:EE2F` | `01:EDA6` | Byte offset 6. Keep the tail alone. |
| `01:EE5A` | `60 EE` | `01` | `01:EE60` | `01:EE57` | Byte offset 0. Load the role data. |
| `01:EE5C` | `78 EE` | `01` | `01:EE78` | `01:EE57` | Byte offset 2. Update and optionally submit. |
| `01:EE5E` | `30 EE` | `01` | `01:EE30` | `01:EE57` | Byte offset 4. Release the slot. |
| `01:EE8C` | `94 EE` | `01` | `01:EE94` | `01:EE7C` | Byte offset 0. Drive the vertical motion and color ramp. |
| `01:EE8E` | `37 EF` | `01` | `01:EF37` | `01:EE7C` | Byte offset 2. Follow the owner. |
| `01:EE90` | `67 EF` | `01` | `01:EF67` | `01:EE7C` | Byte offset 4. Rise by four per update. |
| `01:EE92` | `67 EF` | `01` | `01:EF67` | `01:EE7C` | Byte offset 6. Rise by six per update. |
| `01:EE9E` | `AA EE` | `01` | `01:EEAA` | `01:EE96` | Byte offset 0. Hide while waiting. |
| `01:EEA0` | `B9 EE` | `01` | `01:EEB9` | `01:EE96` | Byte offset 2. Await the maximum low five bits. |
| `01:EEA2` | `DC EE` | `01` | `01:EEDC` | `01:EE96` | Byte offset 4. Darken until blue reaches zero. |
| `01:EEA4` | `F1 EE` | `01` | `01:EEF1` | `01:EE96` | Byte offset 6. Count down the burst. |
| `01:EEA6` | `1B EF` | `01` | `01:EF1B` | `01:EE96` | Byte offset 8. Restore the three bytes. |
| `01:EEA8` | `36 EF` | `01` | `01:EF36` | `01:EE96` | Byte offset 10. Return to the shared movement call. |
| `01:EFAD` | `B3 EF` | `01` | `01:EFB3` | `01:EFAA` | Byte offset 0. Check inventory. |
| `01:EFAF` | `F5 EF` | `01` | `01:EFF5` | `01:EFAA` | Byte offset 2. Update then submit. |
| `01:EFB1` | `30 EE` | `01` | `01:EE30` | `01:EFAA` | Byte offset 4. Release the slot. |
| `01:F002` | `08 F0` | `01` | `01:F008` | `01:EFF7` | Byte offset 0. Test horizontal separation. |
| `01:F004` | `4B F0` | `01` | `01:F04B` | `01:EFF7` | Byte offset 2. Move left. |
| `01:F006` | `58 F0` | `01` | `01:F058` | `01:EFF7` | Byte offset 4. Copy the owner position. |
| `01:ED9D` | `67 B9 04` | encoded | `04:B967` | `01:ED9C` | Initialize selector zero. |
| `01:EDA1` | `36 D6 02` | encoded | `02:D636` | `01:EDA0` | Return through the visibility service. |
| `01:EDAF` | `4A B9 04` | encoded | `04:B94A` | `01:EDAE` | Advance the selected pose. |
| `01:EDB3` | `36 D6 02` | encoded | `02:D636` | `01:EDB2` | Submit on either path. |
| `01:EDC8` | `CA D1 04` | encoded | `04:D1CA` | `01:EDC7` | Live player without flag $10 posts $9E. The flags on return depend on the service path. |
| `01:EDCC` | `84 F0` | `01` | `01:F084` | `01:EDCB` | The local helper is now just RTS. The X2 counterpart reads three X-Hunter bytes. |
| `01:EDE1` | `93 A4 00` | encoded | `00:A493` | `01:EDE0` | Read bit 6 in eight weapon rows and return their mask at $0000. |
| `01:EDEE` | `84 F0` | `01` | `01:F084` | `01:EDED` | RTS leaves the result of LDX #$17 in the flags. |
| `01:EDFA` | `69 F0 01` | encoded | `01:F069` | `01:EDF9` | Call the local request adapter. No success check follows. |
| `01:EE08` | `D6 D2 04` | encoded | `04:D2D6` | `01:EE07` | Post player request $B4 through the shared service. |
| `01:EE1A` | `67 B9 04` | encoded | `04:B967` | `01:EE19` | Initialize selector one on the transition. |
| `01:EE2C` | `67 B9 04` | encoded | `04:B967` | `01:EE2B` | Resume selector zero after reverting the action to two. |
| `01:EE31` | `28 D9 02` | encoded | `02:D928` | `01:EE30` | Clear status, the local action word and visibility through the ordinary short-slot release. |
| `01:EE75` | `67 B9 04` | encoded | `04:B967` | `01:EE74` | Initialize the script. No submission until the next update. |
| `01:EE80` | `4A B9 04` | encoded | `04:B94A` | `01:EE7F` | Tick the script even when the role has inhibited submission. |
| `01:EE88` | `36 D6 02` | encoded | `02:D636` | `01:EE87` | Submit after the role and script. |
| `01:EE9A` | `12 D8 02` | encoded | `02:D812` | `01:EE99` | Integrate the vertical speed even after the last color step. |
| `01:EECF` | `2B 80 01` | encoded | `01:802B` | `01:EECE` | Issue request two. Only the call is measured. |
| `01:EEF8` | `A6 F0` | `01` | `01:F0A6` | `01:EEF7` | Reserve role one first on the coincident tick. |
| `01:EF05` | `2B 80 01` | encoded | `01:802B` | `01:EF04` | Issue request six on expiry. |
| `01:EF18` | `85 F0` | `01` | `01:F085` | `01:EF17` | The periodic role reads the post-decrement timer. |
| `01:EF54` | `2B 80 01` | encoded | `01:802B` | `01:EF53` | Issue request $1D once. |
| `01:EF5A` | `67 B9 04` | encoded | `04:B967` | `01:EF59` | Restart with selector seven. |
| `01:EF6E` | `35 BE 04` | encoded | `04:BE35` | `01:EF6D` | Draw the direction byte. |
| `01:EF80` | `35 BE 04` | encoded | `04:BE35` | `01:EF7F` | Draw separately for the horizontal coordinate. |
| `01:EFA4` | `12 D8 02` | encoded | `02:D812` | `01:EFA3` | The final vertical step still runs. |
| `01:EFC4` | `28 D9 02` | encoded | `02:D928` | `01:EFC3` | Reject only when all three tests were nonzero. |
| `01:EFDE` | `67 B9 04` | encoded | `04:B967` | `01:EFDD` | Initialize selector seven in group $3A. |
| `01:EFF0` | `67 B9 04` | encoded | `04:B967` | `01:EFEF` | Override the script with selector zero. |
| `01:EFFB` | `4A B9 04` | encoded | `04:B94A` | `01:EFFA` | Advance after the action. |
| `01:EFFF` | `36 D6 02` | encoded | `02:D636` | `01:EFFE` | Submit even if a later release has just been scheduled. |
| `01:F01D` | `67 B9 04` | encoded | `04:B967` | `01:F01C` | On the first lower result load selector six. |
| `01:F025` | `59 D8 02` | encoded | `02:D859` | `01:F024` | Search for a short slot. Return A8 and X16. |
| `01:F03E` | `C4 D8 04` | encoded | `04:D8C4` | `01:F03D` | Enter the local position copier with word A and word X. |
| `01:F04C` | `F3 D7 02` | encoded | `02:D7F3` | `01:F04B` | Integrate horizontal position. |
| `01:F081` | `C8 FC 02` | encoded | `02:FCC8` | `01:F080` | Use the shared allocator and return to the original JSL caller. |
| `01:F086` | `59 D8 02` | encoded | `02:D859` | `01:F085` | A zero status word in the 40-slot pool is available. |
| `01:F0A7` | `59 D8 02` | encoded | `02:D859` | `01:F0A6` | Try to allocate before the ordinary clock gate. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D852` | `035852` | `01:EE6C` | 4 | 1 | 1 | 4 | Attributes for supplied roles zero through three in DBR $06. |
| `06:D856` | `035856` | `01:EE71` | 4 | 1 | 1 | 4 | Four initial script selectors, observed only by direct entry. |
| `06:D85A` | `03585A` | `01:EF93` | 2 | 2 | 2 | 4 | Operand `06:D856`, first byte index 4. Two upward speed words using doubled roles two and three. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:ED81

Conditional dialogue controller. File $00ED81. Count instruction starts at the supplied widths. X3 $01:ED81..EFA7, $01:EFA8..F083 and $01:F084..F0C4 align with X2 $2A:F1C4..F3EA, $2A:F40D..F4E8 and $2A:F4F2..F532. All 334 opcode bytes match. Including operands and pointers, 420 of 551, 173 of 220 and 59 of 65 bytes match. The alignment skips the X2 horizontal step at $2A:F3EB and the three reads at $2A:F4E9. The separate X3 position copier contributes five further instructions.

```asm
; Source    M   X   Instruction       Interpretation
01:ED81   8   8   LDX $01           ; Read the even phase offset from the direct-page slot.
01:ED83   8   8   JMP ($ED86,X)     ; Use program bank $01 regardless of the assumed data bank.
```

### 01:ED8C

Start phase two and submit once.

```asm
; Source    M   X   Instruction       Interpretation
01:ED8C   8   8   LDA #$02
01:ED8E   8   8   STA $01
01:ED90   8   8   STZ $18           ; Clear the tile byte.
01:ED92   8   8   LDA #$39
01:ED94   8   8   STA $11           ; Save attribute $39.
01:ED96   8   8   LDA #$9F
01:ED98   8   8   STA $16           ; Set group $9F.
01:ED9A   8   8   LDA #$00
01:ED9C   8   8   JSL $04B967       ; Initialize selector zero.
01:EDA0   8   8   JML $02D636       ; Return through the visibility service.
```

### 01:EDA4

Select the action before testing animation inhibition.

```asm
; Source    M   X   Instruction       Interpretation
01:EDA4   8   8   LDX $02
01:EDA6   8   8   JSR ($EDB6,X)     ; Index the action table without doubling the byte.
01:EDA9   8   8   LDA $1F51
01:EDAC   8   8   BNE $01:EDB2      ; Nonzero $1F51 skips just the script tick.
01:EDAE   8   8   JSL $04B94A       ; Advance the selected pose.
01:EDB2   8   8   JML $02D636       ; Submit on either path.
```

### 01:EDBE

Examine player action and the N flag left by the player gate. At $04:D1CA zero masked HP at $09FF returns with N clear. When alive, bit $10 at $0A7D takes the $20 path with N clear. Otherwise LDA #$80 leaves N set and the intervening stores and TRB preserve it. With bit 5 of $1FB0 clear the latter case replaces the whole flag byte. An initial $C1 becomes $20.

```asm
; Source    M   X   Instruction       Interpretation
01:EDBE   8   8   LDA $09DA
01:EDC1   8   8   BNE $01:EDFD      ; Nonzero action returns from the handler without changing +$02.
01:EDC3   8   8   LDA #$02
01:EDC5   8   8   STA $02           ; Select action two even if the player service has no health to work with.
01:EDC7   8   8   JSL $04D1CA       ; Live player without flag $10 posts $9E. The flags on return depend on the service path.
01:EDCB   8   8   JSR $F084         ; The local helper is now just RTS. The X2 counterpart reads three X-Hunter bytes.
01:EDCE   8   8   BPL $01:EDE0      ; BPL therefore consumes the earlier service's N flag.
01:EDD0   8   8   LDX #$18
01:EDD2   8   8   LDA $1FB0
01:EDD5   8   8   BIT #$20
01:EDD7   8   8   BNE $01:EDE0      ; An existing bit 5 also takes the mask path.
01:EDD9   8   8   LDA #$20
01:EDDB   8   8   STA $1FB0         ; Replace the full byte with $20. Other bits do not survive.
01:EDDE   8   8   BRA $01:EDF8      ; Use request $18.
```

### 01:EDE0

Distinguish the empty, partial and complete ownership masks. The stage-clear reader uses bit 6 at $1FBC+2*i for i from seven down to zero. Under X2 the corresponding reader starts at $1FBB. With all eight set and the prior request bit set at $1FAF, X2 chooses $37 when all three Hunter bytes have bit 7. With one clear it chooses $17. X3 tests $1FB0 and selects $17 under both conditions after entering this path. The $37 instructions at $01:EDF2 and $01:EDF4 remain outside observed X3 execution.

```asm
; Source    M   X   Instruction       Interpretation
01:EDE0   8   8   JSL $00A493       ; Read bit 6 in eight weapon rows and return their mask at $0000.
01:EDE4   8   8   LDA $0000
01:EDE7   8   8   CMP #$FF
01:EDE9   8   8   BNE $01:EDF6      ; Any missing bit selects $13.
01:EDEB   8   8   LDX #$17
01:EDED   8   8   JSR $F084         ; RTS leaves the result of LDX #$17 in the flags.
01:EDF0   8   8   BPL $01:EDF8      ; N is clear. The following $37 path has no such predecessor with N set.
01:EDF2   8   8   LDX #$37
01:EDF4   8   8   BRA $01:EDF8      ; This branch exists in the image. Separate direct entry can exercise it.
```

### 01:EDF6

Pass the selected byte to the allocation wrapper.

```asm
; Source    M   X   Instruction       Interpretation
01:EDF6   8   8   LDX #$13
01:EDF8   8   8   TXA               ; A receives the request index from X.
01:EDF9   8   8   JSL $01F069       ; Call the local request adapter. No success check follows.
01:EDFD   8   8   RTS
```

### 01:EDFE

Wait for bit 7 of $1F3F to clear.

```asm
; Source    M   X   Instruction       Interpretation
01:EDFE   8   8   LDA $1F3F
01:EE01   8   8   BMI $01:EE0C      ; Negative continues with the display test.
01:EE03   8   8   LDA #$06
01:EE05   8   8   STA $02           ; Choose the no-op action.
01:EE07   8   8   JSL $04D2D6       ; Post player request $B4 through the shared service.
01:EE0B   8   8   RTS
```

### 01:EE0C

When bit 7 is set, display mode two changes the script.

```asm
; Source    M   X   Instruction       Interpretation
01:EE0C   8   8   LDA $1F50
01:EE0F   8   8   CMP #$02
01:EE11   8   8   BNE $01:EE1D      ; Any other mode holds action two.
01:EE13   8   8   LDA #$04
01:EE15   8   8   STA $02
01:EE17   8   8   LDA #$01
01:EE19   8   8   JSL $04B967       ; Initialize selector one on the transition.
01:EE1D   8   8   RTS
```

### 01:EE1E

Wait in action four until the display mode changes again.

```asm
; Source    M   X   Instruction       Interpretation
01:EE1E   8   8   LDA $1F50
01:EE21   8   8   CMP #$02
01:EE23   8   8   BEQ $01:EE2F      ; Equality targets the same RTS as action six.
01:EE25   8   8   LDA #$02
01:EE27   8   8   STA $02
01:EE29   8   8   LDA #$00
01:EE2B   8   8   JSL $04B967       ; Resume selector zero after reverting the action to two.
01:EE2F   8   8   RTS
```

### 01:EE30

Common final entry of all three lifecycle tables.

```asm
; Source    M   X   Instruction       Interpretation
01:EE30   8   8   JML $02D928       ; Clear status, the local action word and visibility through the ordinary short-slot release.
```

### 01:EE34

Vertical camera step. File $00EE34.

```asm
; Source    M   X   Instruction       Interpretation
01:EE34   8   8   LDX $01
01:EE36   8   8   BNE $01:EE3A
01:EE38   8   8   INC $01           ; A zero phase increments once. Every later invocation also moves the camera.
01:EE3A   8   8   LDA $1F3F
01:EE3D   8   8   BMI $01:EE44      ; A negative status suppresses the signal but leaves the movement intact.
01:EE3F   8   8   LDA #$80
01:EE41   8   8   STA $1F36         ; Replace the stage request byte with $80.
01:EE44   8   8   REP #$21          ; Widen A and clear carry together.
01:EE46  16   8   LDA $1E60
01:EE49  16   8   STA $1E7C         ; Store the old camera Y before adding one.
01:EE4C  16   8   ADC #$0001
01:EE4F  16   8   STA $1E60         ; The camera wraps as a 16-bit integer. The fraction is untouched.
01:EE52  16   8   SEP #$20
01:EE54   8   8   RTL               ; Return with byte A and the caller's index width.
```

### 01:EE55

Rising scene object. File $00EE55. Direct calls start with integer Y=180 and zero fraction. Visit 0 initializes the role. Using $1F in each color byte hides the primary on 1 and permits motion on 2. Y becomes 179.75 on 2, 172 on 33, 112 on 273 and 104.25 on 304. Submission resumes on 2. The script continues while hidden.

```asm
; Source    M   X   Instruction       Interpretation
01:EE55   8   8   LDX $01
01:EE57   8   8   JMP ($EE5A,X)     ; Use byte offsets zero, two and four for the lifecycle.
```

### 01:EE60

Load group $9D, the four attribute bytes and the four initial selectors.

```asm
; Source    M   X   Instruction       Interpretation
01:EE60   8   8   LDA #$02
01:EE62   8   8   STA $01
01:EE64   8   8   LDA #$9D
01:EE66   8   8   STA $16
01:EE68   8   8   STZ $1F           ; Clear the rendering inhibitor before a role runs.
01:EE6A   8   8   LDX $0B
01:EE6C   8   8   LDA $D852,X       ; Index the attribute list with the undoubled role.
01:EE6F   8   8   STA $11
01:EE71   8   8   LDA $D856,X       ; Selector for the same role. No bounds check appears here.
01:EE74   8   8   JML $04B967       ; Initialize the script. No submission until the next update.
```

### 01:EE78

Active phase. Only this second index needs doubling.

```asm
; Source    M   X   Instruction       Interpretation
01:EE78   8   8   LDA $0B
01:EE7A   8   8   ASL A
01:EE7B   8   8   TAX
01:EE7C   8   8   JSR ($EE8C,X)     ; Select the role. Two roles share the random initialization routine.
01:EE7F   8   8   JSL $04B94A       ; Tick the script even when the role has inhibited submission.
01:EE83   8   8   LDA $1F
01:EE85   8   8   BNE $01:EE8B      ; A nonzero inhibitor bypasses the visibility service.
01:EE87   8   8   JML $02D636       ; Submit after the role and script.
```

### 01:EE8B

Hidden return.

```asm
; Source    M   X   Instruction       Interpretation
01:EE8B   8   8   RTL               ; Keep the slot alive.
```

### 01:EE94

Role zero calls the action before moving Y.

```asm
; Source    M   X   Instruction       Interpretation
01:EE94   8   8   LDX $02
01:EE96   8   8   JSR ($EE9E,X)     ; Read even action values zero through ten without scaling.
01:EE99   8   8   JSL $02D812       ; Integrate the vertical speed even after the last color step.
01:EE9D   8   8   RTS
```

### 01:EEAA

Enter the hidden wait.

```asm
; Source    M   X   Instruction       Interpretation
01:EEAA   8   8   LDA #$02
01:EEAC   8   8   STA $02
01:EEAE   8   8   STA $1F           ; Use the same value, two, to inhibit submission.
01:EEB0   8   8   LDA #$02
01:EEB2   8   8   STA $12           ; Set the facing byte to two.
01:EEB4   8   8   STZ $1C           ; Clear both speed bytes independently.
01:EEB6   8   8   STZ $1D
01:EEB8   8   8   RTS
```

### 01:EEB9

Wait for $CB to reach the maximum low-five-bit value.

```asm
; Source    M   X   Instruction       Interpretation
01:EEB9   8   8   LDA $00CB
01:EEBC   8   8   AND #$1F
01:EEBE   8   8   CMP #$1F
01:EEC0   8   8   BNE $01:EEDB      ; Hold unless the low five bits equal 31.
01:EEC2   8   8   LDA #$04
01:EEC4   8   8   STA $02
01:EEC6   8   8   STZ $1F           ; Allow submission in the current update.
01:EEC8   8   8   LDA #$F0
01:EECA   8   8   STA $10           ; Seed a separate 240-visit countdown.
01:EECC   8   8   LDA #$02
01:EECE   8   8   JSL $01802B       ; Issue request two. Only the call is measured.
01:EED2   8   8   REP #$20
01:EED4  16   8   LDA #$0040
01:EED7  16   8   STA $1C           ; Start upward motion at 64/256 pixel per visit.
01:EED9  16   8   SEP #$20
01:EEDB   8   8   RTS
```

### 01:EEDC

Darken three shadow bytes.

```asm
; Source    M   X   Instruction       Interpretation
01:EEDC   8   8   DEC $00CB         ; Decrement each full byte before testing only the third one's low five bits.
01:EEDF   8   8   DEC $00CC
01:EEE2   8   8   DEC $00CD
01:EEE5   8   8   LDA $00CD
01:EEE8   8   8   AND #$1F
01:EEEA   8   8   BNE $01:EEF0      ; Repeat until the masked value reaches zero.
01:EEEC   8   8   LDA #$06
01:EEEE   8   8   STA $02
01:EEF0   8   8   RTS
```

### 01:EEF1

Run two independent allocation tests. Each of the four possible clock residues admits 60 periodic requests in 240 countdown visits, 30 of each speed. The separate request for role one occurs on 210, when the old count is 64. If the supplied clock is a multiple of four there, the second request sees 63. Two free slots admit both. A single free slot admits only the link. No free slot still leaves 63 on return. Roles two and three do not clear +$0C on slot reuse.

```asm
; Source    M   X   Instruction       Interpretation
01:EEF1   8   8   LDA $10
01:EEF3   8   8   CMP #$40
01:EEF5   8   8   BNE $01:EEFA      ; The special link uses the pre-decrement count of 64.
01:EEF7   8   8   JSR $F0A6         ; Reserve role one first on the coincident tick.
01:EEFA   8   8   DEC $10           ; Decrement regardless of available capacity.
01:EEFC   8   8   BNE $01:EF10
01:EEFE   8   8   LDA #$08
01:EF00   8   8   STA $02
01:EF02   8   8   LDA #$06
01:EF04   8   8   JSL $01802B       ; Issue request six on expiry.
01:EF08   8   8   STZ $00C9
01:EF0B   8   8   LDA #$3F          ; The two shadow bytes now hold $3F00.
01:EF0D   8   8   STA $00CA
01:EF10   8   8   LDA $09CC
01:EF13   8   8   AND #$03          ; Test the low two bits of the supplied clock on every visit, including expiry.
01:EF15   8   8   BNE $01:EF1A
01:EF17   8   8   JSR $F085         ; The periodic role reads the post-decrement timer.
01:EF1A   8   8   RTS
```

### 01:EF1B

Reverse the color step, then signal the end.

```asm
; Source    M   X   Instruction       Interpretation
01:EF1B   8   8   INC $00CB         ; Increment all three bytes.
01:EF1E   8   8   INC $00CC
01:EF21   8   8   INC $00CD
01:EF24   8   8   LDA $00CD
01:EF27   8   8   AND #$1F
01:EF29   8   8   CMP #$1F
01:EF2B   8   8   BCC $01:EF36      ; Carry clear continues while the low five bits are below 31.
01:EF2D   8   8   LDA #$0A
01:EF2F   8   8   STA $02
01:EF31   8   8   LDA #$80          ; Install action ten before publishing $80 to $1F36.
01:EF33   8   8   STA $1F36
01:EF36   8   8   RTS               ; Return to the motion call. Action ten points here directly.
```

### 01:EF37

Role one follows the integer position at the link. The direct trial supplies a changing reference slot with zero status. Even this source supplies integer positions. The first negative marker is visible at the end of 57. Visit 58 observes it. Visit 59 selects phase four and 60 clears the slot.

```asm
; Source    M   X   Instruction       Interpretation
01:EF37   8   8   REP #$30
01:EF39  16  16   LDX $0C           ; Read the full owner address. There is no validation of the owner's ID.
01:EF3B  16  16   LDA $0005,X       ; Only integer words +$05 and +$08 are copied.
01:EF3E  16  16   STA $05
01:EF40  16  16   LDA $0008,X
01:EF43  16  16   STA $08
01:EF45  16  16   SEP #$30
01:EF47   8   8   LDX $02
01:EF49   8   8   BNE $01:EF5E      ; Any nonzero action chooses the second marker test.
01:EF4B   8   8   LDA $0F
01:EF4D   8   8   BPL $01:EF5D      ; Keep waiting while +$0F has no sign bit.
01:EF4F   8   8   INC $02
01:EF51   8   8   LDA #$1D
01:EF53   8   8   JSL $01802B       ; Issue request $1D once.
01:EF57   8   8   LDA #$07
01:EF59   8   8   JSL $04B967       ; Restart with selector seven.
01:EF5D   8   8   RTS
```

### 01:EF5E

Retire on the later negative marker.

```asm
; Source    M   X   Instruction       Interpretation
01:EF5E   8   8   LDA $0F
01:EF60   8   8   BPL $01:EF66      ; A clear sign bit defers the phase change.
01:EF62   8   8   LDA #$04
01:EF64   8   8   STA $01           ; Request release by the next dispatch. The active tail still runs.
01:EF66   8   8   RTS
```

### 01:EF67

Roles two and three choose a facing bit, bottom edge X and vertical speed. With camera (0,0) and state $A527 at $09D6, visit 1 draws twice and leaves $CDE3. Both roles start at (227,224). The first invisible result occurs on 66 or 44 respectively. The next visit still integrates to Y=-40. The slot clears on 68 or 46. The attributes, selectors and speed words at $06:D852..D85D (file $035852) match X2 $06:E6A2..E6AD.

```asm
; Source    M   X   Instruction       Interpretation
01:EF67   8   8   LDX $02
01:EF69   8   8   BNE $01:EF9B      ; Skip initialization after the first visit.
01:EF6B   8   8   INC $02
01:EF6D   8   8   JSL $04BE35       ; Draw the direction byte.
01:EF71   8   8   AND #$02          ; Store either zero or two.
01:EF73   8   8   STA $12
01:EF75   8   8   REP #$21
01:EF77  16   8   LDA $1E60
01:EF7A  16   8   ADC #$00E0
01:EF7D  16   8   STA $08           ; Install camera top plus 224 as integer Y.
01:EF7F  16   8   JSL $04BE35       ; Draw separately for the horizontal coordinate.
01:EF83  16   8   AND #$00FF
01:EF86  16   8   CLC
01:EF87  16   8   ADC $1E5D
01:EF8A  16   8   STA $05           ; Store camera left plus the unsigned low byte.
01:EF8C  16   8   LDA $0B
01:EF8E  16   8   AND #$00FF
01:EF91  16   8   ASL A             ; Double role two or three into byte offset four or six.
01:EF92  16   8   TAX
01:EF93  16   8   LDA $D856,X       ; Read $0400 or $0600. Both are positive upward speeds.
01:EF96  16   8   STA $1C
01:EF98  16   8   SEP #$20          ; Return to 8-bit A before leaving the action.
01:EF9A   8   8   RTS
```

### 01:EF9B

Prior submission controls retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:EF9B   8   8   LDA $0E
01:EF9D   8   8   BNE $01:EFA3      ; Any nonzero previous flag retains the active phase.
01:EF9F   8   8   LDA #$04
01:EFA1   8   8   STA $01           ; Retire next time if it was zero.
01:EFA3   8   8   JSL $02D812       ; The final vertical step still runs.
01:EFA7   8   8   RTS
```

### 01:EFA8

Horizontal departure object. File $00EFA8.

```asm
; Source    M   X   Instruction       Interpretation
01:EFA8   8   8   LDX $01
01:EFAA   8   8   JMP ($EFAD,X)     ; Use the local table with the shared release entry.
```

### 01:EFB3

Check both nibbles separately before testing a third byte.

```asm
; Source    M   X   Instruction       Interpretation
01:EFB3   8   8   LDA $1FD1
01:EFB6   8   8   BIT #$0F
01:EFB8   8   8   BEQ $01:EFC7      ; A zero low nibble permits initialization.
01:EFBA   8   8   BIT #$F0
01:EFBC   8   8   BEQ $01:EFC7      ; A zero high nibble also permits it.
01:EFBE   8   8   LDA $1FD4
01:EFC1   8   8   BEQ $01:EFC7      ; A zero $1FD4 permits it even if both nibbles were nonzero.
01:EFC3   8   8   JML $02D928       ; Reject only when all three tests were nonzero.
```

### 01:EFC7

Read the two long metadata bytes with key $39.

```asm
; Source    M   X   Instruction       Interpretation
01:EFC7   8   8   LDA #$02
01:EFC9   8   8   STA $01
01:EFCB   8   8   LDA $7F8239       ; Copy tile selection from $7F:8239.
01:EFCF   8   8   STA $18
01:EFD1   8   8   LDA $7F8339       ; Copy the flags from $7F:8339.
01:EFD5   8   8   STA $11
01:EFD7   8   8   LDA #$3A
01:EFD9   8   8   STA $16
01:EFDB   8   8   LDA #$07
01:EFDD   8   8   JSL $04B967       ; Initialize selector seven in group $3A.
01:EFE1   8   8   LDA #$04
01:EFE3   8   8   STA $02
01:EFE5   8   8   LDA $0B
01:EFE7   8   8   BNE $01:EFF5      ; A nonzero parameter falls into action four.
01:EFE9   8   8   LDA #$40
01:EFEB   8   8   TSB $11           ; The primary sets facing bit 6.
01:EFED   8   8   LDA #$00
01:EFEF   8   8   JSL $04B967       ; Override the script with selector zero.
01:EFF3   8   8   STZ $02           ; Clear the action and immediately execute it.
```

### 01:EFF5

Common action and presentation tail.

```asm
; Source    M   X   Instruction       Interpretation
01:EFF5   8   8   LDX $02
01:EFF7   8   8   JSR ($F002,X)     ; Index by the already even byte at +$02.
01:EFFA   8   8   JSL $04B94A       ; Advance after the action.
01:EFFE   8   8   JML $02D636       ; Submit even if a later release has just been scheduled.
```

### 01:F008

Wait for a strict unsigned X boundary. With X=4096, player X=3840 holds, while 3839 arms departure. The same visit assigns speed whether the 40-slot pool has a free entry or is full. The next visit first moves to 4092. The comparison wraps in 16 bits.

```asm
; Source    M   X   Instruction       Interpretation
01:F008   8   8   REP #$21          ; Widen A and clear carry.
01:F00A  16   8   LDA $09DD
01:F00D  16   8   ADC #$0100        ; Add 256 to player X in a wrapping word.
01:F010  16   8   CMP $05
01:F012  16   8   SEP #$20
01:F014   8   8   BCS $01:F04A      ; Carry set, including equality, keeps the primary stationary.
01:F016   8   8   LDA #$02
01:F018   8   8   STA $02
01:F01A   8   8   LDA #$06
01:F01C   8   8   JSL $04B967       ; On the first lower result load selector six.
01:F020   8   8   LDA #$40
01:F022   8   8   TRB $11           ; Clear facing bit 6.
01:F024   8   8   JSL $02D859       ; Search for a short slot. Return A8 and X16.
```

### 01:F028

Successful allocation writes one dependent object.

```asm
; Source    M   X   Instruction       Interpretation
01:F028   8  16   BNE $01:F041      ; A full pool bypasses allocation but retains the departure speed.
01:F02A   8  16   INC $0000,X
01:F02D   8  16   LDA #$44          ; Write ID $44, whose regular X3 bridge returns immediately.
01:F02F   8  16   STA $000A,X
01:F032   8  16   LDA #$01          ; Subtype one selects the link path.
01:F034   8  16   STA $000B,X
01:F037   8  16   REP #$20
01:F039  16  16   TDC               ; Use TDC to store the complete address of the current slot.
01:F03A  16  16   STA $000C,X
01:F03D  16  16   JSL $04D8C4       ; Enter the local position copier with word A and word X.
```

### 01:F041

Both allocator outcomes converge at REP.

```asm
; Source    M   X   Instruction       Interpretation
01:F041  16  16   REP #$20          ; Enter here with A16 after a copy or A8 on allocation failure. REP has a fixed byte operand.
01:F043  16  16   LDA #$FC00
01:F046  16  16   STA $1A           ; Set horizontal speed to minus four pixels per update.
01:F048  16  16   SEP #$30
01:F04A   8   8   RTS               ; Integration waits for the next admitted visit.
```

### 01:F04B

Move before testing the sign of integer X.

```asm
; Source    M   X   Instruction       Interpretation
01:F04B   8   8   JSL $02D7F3       ; Integrate horizontal position.
01:F04F   8   8   LDA $06
01:F051   8   8   BPL $01:F057      ; A nonnegative high byte keeps the motion active.
01:F053   8   8   LDA #$04
01:F055   8   8   STA $01           ; A negative high byte schedules phase four.
01:F057   8   8   RTS
```

### 01:F058

The dependent object copies only integer words.

```asm
; Source    M   X   Instruction       Interpretation
01:F058   8   8   REP #$30
01:F05A  16  16   LDX $0C           ; Use the saved address without a liveness check.
01:F05C  16  16   LDA $0005,X
01:F05F  16  16   STA $05
01:F061  16  16   LDA $0008,X
01:F064  16  16   STA $08           ; Store the owner's Y after copying X.
01:F066  16  16   SEP #$30          ; Restore both byte widths before the caller ticks the script.
01:F068   8   8   RTS
```

### 01:F069

Request wrapper with fixed scratch fields.

```asm
; Source    M   X   Instruction       Interpretation
01:F069   8   8   STA $0008         ; Keep the incoming request byte at absolute $0008.
01:F06C   8   8   LDA #$7F
01:F06E   8   8   STA $0000         ; Write $7F, $C4, $80 and $1C to even scratch addresses.
01:F071   8   8   LDA #$C4
01:F073   8   8   STA $0002
01:F076   8   8   LDA #$80
01:F078   8   8   STA $0004
01:F07B   8   8   LDA #$1C
01:F07D   8   8   STA $0006
01:F080   8   8   JML $02FCC8       ; Use the shared allocator and return to the original JSL caller.
```

### 01:F084

Return without changing flags.

```asm
; Source    M   X   Instruction       Interpretation
01:F084   8   8   RTS               ; X2 reads $1FD6 AND $1FD7 AND $1FD8 at $2A:F4E9. Here the two callers inherit their previous N.
```

### 01:F085

Post-decrement effect request.

```asm
; Source    M   X   Instruction       Interpretation
01:F085   8   8   JSL $02D859       ; A zero status word in the 40-slot pool is available.
```

### 01:F089

Choose an unlinked role using the sign of the subtraction.

```asm
; Source    M   X   Instruction       Interpretation
01:F089   8  16   BNE $01:F0A3      ; On failure restore the narrow index width and return.
01:F08B   8  16   INC $0000,X
01:F08E   8  16   LDA #$43
01:F090   8  16   STA $000A,X       ; Write ID $43.
01:F093   8  16   LDY #$0002
01:F096   8  16   LDA $10           ; Read the owner's remaining count.
01:F098   8  16   CMP #$78
01:F09A   8  16   BPL $01:F09F      ; BPL keeps role two for $78 through $F7 inclusive. It does not test carry.
01:F09C   8  16   LDY #$0003
01:F09F   8  16   TYA               ; Transfer Y to A8 for the subtype write.
01:F0A0   8  16   STA $000B,X
01:F0A3   8  16   SEP #$10          ; Narrow indexes on either allocator outcome.
01:F0A5   8   8   RTS
```

### 01:F0A6

Pre-decrement link request.

```asm
; Source    M   X   Instruction       Interpretation
01:F0A6   8   8   JSL $02D859       ; Try to allocate before the ordinary clock gate.
```

### 01:F0AA

Write a role-one child and the caller address.

```asm
; Source    M   X   Instruction       Interpretation
01:F0AA   8  16   BNE $01:F0C2      ; Skip writes on failure. Both branches leave with narrow registers.
01:F0AC   8  16   INC $0000,X
01:F0AF   8  16   LDA #$43
01:F0B1   8  16   STA $000A,X
01:F0B4   8  16   LDA #$01          ; Select role one.
01:F0B6   8  16   STA $000B,X
01:F0B9   8  16   STZ $0012,X       ; Clear the facing byte.
01:F0BC   8  16   REP #$20
01:F0BE  16  16   TDC               ; Copy D in word mode.
01:F0BF  16  16   STA $000C,X       ; Save the address for the role-one follower. No owner ID accompanies it.
01:F0C2  16  16   SEP #$30          ; The next routine at $01:F0C5 belongs to a separate solid object.
01:F0C4   8   8   RTS
```

### 04:D8C4

Position copier entered at $01:F03D with both widths 16.

```asm
; Source    M   X   Instruction       Interpretation
04:D8C4  16  16   LDA $05           ; Load the caller's integer X from D+$05.
04:D8C6  16  16   STA $0005,X       ; Store it in slot X at +$05.
04:D8C9  16  16   LDA $08           ; Load integer Y. Fraction bytes are outside both transfers.
04:D8CB  16  16   STA $0008,X
04:D8CE  16  16   RTL               ; Leave both widths wide for the caller's common REP.
```

## Sources

- `docs/parity/native-dispatch/x3.md`
- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-dispatch/x1.md`
- `docs/parity/native-code/x3/x3-pool-f527-3a.md`
- `docs/parity/native-code/x3/x3-pool-f527-19.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-pool-f59a-19.md`
- `docs/parity/native-code/x2/x2-pool-f653-44.md`
- `docs/parity/native-code/x2/x2-shared-2af4f3.md`
- `tools/parity/test_x3_unlinked_scenes.py`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-actor-3b.md`

## Open questions

- The ordinary X3 scans for IDs $41 through $44 use four returns. ID $19 in family zero selects $01:ECEC. No ordinary X3 predecessor was found for this group. Independent indirect entry, another DBR, or a dynamically installed target remains untested. Do not add live X3 actors from these direct probes.
- No external literal JSL or JML to any of the 334 aligned starts or their high-bank mirrors was found. The only apparent same-bank JSR or JMP outside the interval starts at $01:82BB. This is the operand of SEP at $01:82BA followed by BRA at $01:82BC in the checkpoint loader. This search excludes computed transfers, WRAM copies and entry at other widths. It does not prove that the code is permanently unused.
- The position, lifecycle and allocation measurements use separately initialized WRAM. No stage timing, displayed message, palette appearance, sprite identity or on-screen behavior is inferred. The color bytes are WRAM shadows only.
- The X2 counterpart uses different bridges, RAM and tables. X1 routes the same four numeric selectors elsewhere. Shared instruction sequences do not establish equivalent story events. The XSharp comparison is limited to its dispatch metadata. No gameplay divergence is established.
