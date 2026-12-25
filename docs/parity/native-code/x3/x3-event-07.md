# X3 — Camera-clipped windows and the Toxic Seahorse door hold

Static X3 USA review, SHA1 B226F7EC59283B05C1E276E2F433893F45027CAC. IDs $07 and $08 share a single $80:F738 veneer. The ROM directory and all fifteen event streams in fourteen X3 packages matched the local inventory. No ID $07 placement was found. The five $08 markers use stage $04 parameter $80 at (1152,1920) and $00 at (2688,640), stage $0A parameter $03 at (5664,1696), and stage $0B parameters $01 at (1664,1920) and $02 at (4256,384). Parameter bit 7 selects a player-X band that edits display mirrors only. The other path loads an eight-byte rectangle record, constructs an indirect window table and checks player and camera bounds. Parameter 3 retires without rearming the source. Parameter 0 can instead start a 255-update release sequence. XSharp assigns that wait to the stage $04 door with ID $11 and parameter $0A. The native trigger also depends on controller state, camera and the stage-specific gate. The scheduler sets M and X to 8-bit mode before each indirect call. Data references use the actor DB $06 convention, mirrored at $86 in this LoROM image.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type-2 slot at $1D18 + $10 times index | +$00 | 1 | Status byte of one of sixteen records. The regular scheduler needs a nonzero value. The restricted pass requires bit 7. Bit 6 marks the saved descriptor for release. | `80:DB65`, `80:DB86`, `39:B6DA`, `39:B789`, `39:B84F`, `02:D92A` |
| Type-2 direct page | +$01 | 1 | Main state as an even byte offset. Regular 0, 2 and 4 select setup, update and release. The high-bit family uses its own setup, sustain and reset words. | `39:B6CE`, `39:B6FF`, `39:B806`, `39:B9D4`, `39:B9FA`, `39:BAAA` |
| Type-2 direct page | +$02 | 1 | Regular inner byte offset. Zero starts a request, 2 and 4 wait, and 6 runs the steady window. | `39:B701`, `39:B78D`, `39:B7AF`, `39:B7B9`, `39:B7BB` |
| Type-2 direct page | +$03 | 1 | Descriptor byte displacement, normally a multiple of seven. It is an offset into the descriptor array, not a channel number. | `39:B764`, `39:B853` |
| Type-2 direct page | +$04 | 2 | The post-close path reuses bytes $04 and $05 as a little-endian word from $0500 through $05FF. This overlaps the usual integer X field, which that phase no longer tests. | `39:B800`, `39:B863`, `39:B865` |
| Type-2 direct page | +$05 | 2 | Marker X in integer pixels for the ordinary padded rectangle test. | `02:D58D` |
| Type-2 direct page | +$08 | 2 | Marker Y in integer pixels for the ordinary padded rectangle test. | `02:D59C` |
| Type-2 direct page | +$0A | 1 | ID $07 or $08, doubled for the 35-entry program-bank directory. They alias the same veneer. | `80:DB69`, `80:DB8A` |
| Type-2 direct page | +$0B | 1 | A set sign bit selects the horizontal player band. Other placed values are the rectangle indices 0 through 3. Multiplication by eight is in byte arithmetic. | `39:B6C4`, `39:B6EB`, `39:B7D1`, `39:B7E4`, `39:B8A1`, `39:BA17` |
| Type-2 direct page | +$0C | 2 | Source marker offset in bank $7E. A zero pointer skips the rearm write. Row 3 bypasses that whole helper. | `02:D91B`, `02:D924`, `39:B7EF` |
| Relative to current D, outside its record | +$1E | 1 | Stage-suppression latch. For slot indices 0 through 14 this aliases byte $0E of the next slot. For index 15 it is $1E26, beyond the pool. The resume check also reads this byte on stages other than $04. | `39:B6F1`, `39:BAA1`, `39:BAAC`, `39:BAB7`, `39:BABB` |
| Low RAM mirror | $1F3F | 1 | Bit 7 is the shared claim checked on regular main state zero. Ordinary retirement and first stage suppression release it. Parameter 3 bypasses both clears when it directly retires. | `39:B6D2`, `39:B705`, `39:B81E`, `39:BAA7`, `39:B7EF` |
| Low RAM mirror | $1F53 | 1 | The setup path except row 3 sets bit 0. Descriptor cleanup clears it even if no live descriptor is flagged. | `39:B6F5`, `39:B85D` |
| Low RAM mirror | $1F19 | 1 | Resource request index. Setup writes 1, then the two completion checks increment to 2 and 3. Only the first two issue requests. | `39:B7A1`, `39:B7BD`, `39:B7C0`, `39:B7C3` |
| Low RAM mirror | $1F5D | 1 | Bit 2 holds the phase while a request is pending. | `39:B7B2`, `39:B7B5`, `39:B7B7` |
| Low RAM mirror | $1F60 | 1 | Set to $70 after the first request. Cleared by the direct row-3 retirement or descriptor release. | `39:B7AA`, `39:B7EC`, `39:B858` |
| Low RAM mirror | $1F25 | 3 | Three update masks cleared on reaching the release count after calling the player helper. | `39:B87A`, `39:B87D`, `39:B880` |
| Low RAM mirror | $1FAE | 1 | Current stage ID. $04 selects the camera and player gate. $0B adds stage-specific word masks. | `39:B708`, `39:B70B`, `39:BA84`, `39:BA87` |
| Low RAM mirror | $1E5D | 2 | Camera X in integer pixels. Used for clipping, the extended interval and the $1200 threshold. | `39:B7F5`, `39:B8A9`, `39:B8B3`, `39:B8C5`, `39:BA1F`, `39:BA34`, `39:BA8D` |
| Low RAM mirror | $1E60 | 2 | Camera Y in integer pixels for upper and lower clipping and the vertical offset. | `39:B8EF`, `39:B901`, `39:B9BA` |
| Low RAM mirror | $09DD | 2 | Integer player X. The high-bit family admits $0400 through $07EF. The ordinary family compares X to its own row's right boundary. | `39:BA41`, `39:BA6F` |
| Low RAM mirror | $09E0 | 2 | Integer player Y used by the stage $04 suspension test after the horizontal guard. | `39:BA97`, `39:BA9A` |
| ROM data bank $06 | $DFF3 | 32 | Four verified eight-byte rows of little-endian pixel words in order right, left, lower Y, initial upper Y. Row 0 is $12FF/$09C0/$05FF/$03C0. Row 1 is $09FF/$0600/$09FF/$0830. Row 2 is $12FF/$1100/$02FF/$0200. Row 3 is $17FF/$1600/$06FF/$06A0. There is no local bounds check. | `39:B7D9`, `39:B8AF`, `39:B8CD`, `39:B904`, `39:B911`, `39:BA27`, `39:BA2C`, `39:BA44` |
| Absolute low RAM scratch | $0000 | 10 | Five little-endian words at offsets 0, 2, 4, 6 and 8 hold clipped left X, right X, upper count, lower offset and second count. The far lower-edge case stores $F0 in both final words. | `39:B8C2`, `39:B8E8`, `39:B8FE`, `39:B919`, `39:B91C`, `39:B92B`, `39:B932`, `39:B93A`, `39:B940` |
| Absolute low RAM scratch | $000E | 2 | Current upper Y boundary, initially the fourth rectangle word and later the incrementing release word. Absolute addressing keeps this separate from D+$0E. | `39:B7DC`, `39:B867`, `39:B8EB`, `39:B9BE` |
| Low RAM mirror | $00BD | 2 | Horizontal scroll mirror assigned camera X even before clipping is checked. | `39:B751`, `39:B8AC` |
| Low RAM mirror | $00BF | 2 | Vertical offset word. The normal path keeps camera Y minus current upper Y in the signed range minus 240 through 15, replacing any other result with minus 240. Fallback leaves this mirror unchanged. | `39:B74E`, `39:B9CE` |
| Low RAM mirror | $08D1 | 49 | Seven seven-byte descriptors mapped to channels 7 down through 1. Each holds live byte, mode, B-bus target, two table address bytes, table bank and indirect bank. This event requests indirect mode $41 and target $26. | `39:B758`, `39:B768`, `39:B76D`, `39:B772`, `39:B777`, `39:B77C`, `39:B781`, `39:B784`, `39:B855`, `08:815E`, `08:818F` |
| Low RAM mirror | $0952 | 16 | Staged list of at most five three-byte records plus a zero terminator. Each record has a line count and a little-endian indirect address. Counts above 127 are split once for the placed rows. | `39:B88D`, `39:B893`, `39:B899`, `39:B951`, `39:B967`, `39:B97E`, `39:B994`, `39:B9A6`, `39:B9B5`, `08:831D` |
| Low RAM mirror | $0962 | 4 | Two adjacent endpoint pairs. The default pair is zeroed. The successful build writes clipped left and right bytes in the second pair. The display copy maps the pairs to $0912 and $0914. | `39:B887`, `39:B935`, `39:B93D`, `39:B943`, `08:8326` |
| Bank-zero display copy | $0902 | 80 | When the transfer mask is nonzero, the display code copies 80 bytes from $0952 into this active table area. This explains why the descriptor and pointers are $50 below the producer's stores. | `39:B772`, `39:B777`, `08:8320`, `08:8323`, `08:8326` |
| Low RAM mirror | $00C1 | 2 | Main and sub-screen mirrors. The regular path seeds both to $13, then sets main bit 2. The player band sets $13 and $10. Normal cleanup sets $13 and zero. | `39:B724`, `39:B729`, `39:B7CE`, `39:B823`, `39:B829`, `39:B9E6`, `39:B9EB`, `39:BA05`, `39:BA08` |
| Low RAM mirror | $00C9 | 2 | Color-math mirrors. Regular initialization selects $02 and $7F. The high-bit band selects $02 and $4B. Their reset paths clear both bytes. | `39:B739`, `39:B741`, `39:B838`, `39:B83E`, `39:B9F0`, `39:B9F5`, `39:BA0B`, `39:BA0E` |
| Display direct page $0000 | +$C4 | 1 | Channel enable mask. The NMI assigns descriptors in increasing address order to channels 7 down to 1. This mask controls the $0952 to $0902 copy. The consumer annotations use ROM addresses in bank $08 for the relocated $7E:2xxx code. | `08:8158`, `08:818B`, `08:819A`, `08:8314`, `08:8316`, `08:8319` |
| Low RAM mirror | $031C | 4 | Stage $0B changes bits 12 and 13 of the first word. The resume path after a nonzero suppression latch writes two words of $1840 regardless of stage. | `39:BA5B`, `39:BA67`, `39:BABF`, `39:BAC2`, `39:BAC7`, `39:BACA` |
| Low RAM mirror | $0040 | 1 | Nonzero delays inner step zero before any request is submitted. This is an absolute address and not a relative event field. | `39:B79A`, `39:B79D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6DD` | `38 F7` | `80` | `80:F738` | `80:DB6D` | ID $07 at directory base plus $0E. No sampled placement. |
| `80:F6DF` | `38 F7` | `80` | `80:F738` | `80:DB6D` | ID $08 at base plus $10. This shares the preceding target. |
| `80:F739` | `C4 B6 39` | encoded | `39:B6C4` | `80:F738` | Operand of the single JSL used by both selector words. |
| `39:B6E5` | `EB B6` | `39` | `39:B6EB` | `39:B6D7` | Regular offset 0 initializes a window. |
| `39:B6E7` | `8B B7` | `39` | `39:B78B` | `39:B6D7` | Regular offset 2 dispatches the inner phase. |
| `39:B6E9` | `61 B8` | `39` | `39:B861` | `39:B6D7` | Regular offset 4 advances the release counter. |
| `39:B792` | `9A B7` | `39` | `39:B79A` | `39:B78F` | Phase 0 starts the first request. |
| `39:B794` | `B2 B7` | `39` | `39:B7B2` | `39:B78F` | Phase 2 waits before the second request. |
| `39:B796` | `B2 B7` | `39` | `39:B7B2` | `39:B78F` | Phase 4 waits on the same helper before steady processing. |
| `39:B798` | `CC B7` | `39` | `39:B7CC` | `39:B78F` | Phase 6 performs the steady window build. |
| `39:B9D9` | `DF B9` | `39` | `39:B9DF` | `39:B9D6` | High-bit parameter, offset zero starts the band. |
| `39:B9DB` | `FD B9` | `39` | `39:B9FD` | `39:B9D6` | Band offset 2 repeats its player check. |
| `39:B9DD` | `03 BA` | `39` | `39:BA03` | `39:B9D6` | Band offset 4 selects cleanup. The placed flow can branch here directly. |
| `39:B6C9` | `D4 B9` | `39` | `39:B9D4` | `39:B6C8` | Parameter sign bit selects the alternate dispatcher. |
| `39:B6CC` | `84 BA` | `39` | `39:BA84` | `39:B6CB` | Regular-path stage guard. Its exceptional exit discards this JSR return. |
| `39:B6DF` | `17 D9 02` | encoded | `02:D917` | `39:B6DE` | Duplicate rejection with source rearm. |
| `39:B6E3` | `21 B8` | `39` | `39:B821` | `39:B6E2` | Existing descriptor cleanup bypasses the claim clear. |
| `39:B710` | `4D BA` | `39` | `39:BA4D` | `39:B70F` | Stage $0B bit adjustments. |
| `39:B7A5` | `A5 B5 00` | encoded | `00:B5A5` | `39:B7A4` | Submit resource index 1. |
| `39:B7C8` | `A5 B5 00` | encoded | `00:B5A5` | `39:B7C7` | Submit resource index 2. |
| `39:B7E2` | `9F B8` | `39` | `39:B89F` | `39:B7E1` | Ordinary clipped-list build. |
| `39:B7F0` | `28 D9 02` | encoded | `02:D928` | `39:B7EF` | Row 3 retires without clearing the marker address. |
| `39:B80D` | `3F BA` | `39` | `39:BA3F` | `39:B80C` | Compare player X using the preserved row index. |
| `39:B812` | `15 BA` | `39` | `39:BA15` | `39:B811` | Extended horizontal camera interval. |
| `39:B817` | `8A D5 02` | encoded | `02:D58A` | `39:B816` | Padded marker distance helper. |
| `39:B848` | `4F B8` | `39` | `39:B84F` | `39:B847` | Clear descriptor and shared flags. |
| `39:B84B` | `17 D9 02` | encoded | `02:D917` | `39:B84A` | Rearm the marker and clear the slot. |
| `39:B872` | `9F B8` | `39` | `39:B89F` | `39:B871` | Rebuild after incrementing the moving boundary. |
| `39:B877` | `EF D1 04` | encoded | `04:D1EF` | `39:B876` | Request player release before clearing three update masks. |
| `39:B90A` | `85 B8` | `39` | `39:B885` | `39:B909` | Use the empty-window list if the camera is at or below the lower edge. |
| `39:B9E0` | `6D BA` | `39` | `39:BA6D` | `39:B9DF` | Band entry test. |
| `39:B9FE` | `6D BA` | `39` | `39:BA6D` | `39:B9FD` | Band sustain test. |
| `39:BA12` | `17 D9 02` | encoded | `02:D917` | `39:BA11` | Rearm the high-bit band marker on exit. |
| `39:BAAF` | `4F B8` | `39` | `39:B84F` | `39:BAAE` | Release the descriptor on entering stage suppression. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB5D

Normal type-2 update pass in the directory's LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DB5D   8   8   REP #$20
80:DB5F  16   8   LDA #$1D18        ; Start at the permanent type-2 slot array.
80:DB62  16   8   TCD               ; Install this record as D on every iteration.
80:DB63  16   8   SEP #$30          ; Normalize A and indexes for the handler call.
80:DB65   8   8   LDA $00
80:DB67   8   8   BEQ $80:DB70      ; Skip inactive records.
80:DB69   8   8   LDA $0A           ; Read the event ID and double it to form a word offset.
80:DB6B   8   8   ASL A
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; Both IDs select $F738 through these program-bank words.
```

### 80:DB70

Step by sixteen bytes regardless of the handler's return widths.

```asm
; Source    M   X   Instruction       Interpretation
80:DB70   8   8   REP #$21          ; REP widens A and clears carry. Widths shown for ordinary return. A can already be wide on a suppressed update and X may be wide after rearming.
80:DB72  16   8   TDC
80:DB73  16   8   ADC #$0010        ; Increment the direct-page address by $10, not by a larger actor stride.
80:DB76  16   8   CMP #$1E18        ; Stop before $1E18, giving sixteen records.
80:DB79  16   8   BCC $80:DB62      ; Continue through TCD and SEP on the next record.
80:DB7B  16   8   SEP #$30          ; Normalize M and X at the end of the pass.
80:DB7D   8   8   RTS
```

### 80:DB84

Restricted pass uses the same type directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DB84   8   8   SEP #$30          ; Force byte registers before testing eligibility.
80:DB86   8   8   LDA $00
80:DB88   8   8   BPL $80:DB91      ; Only bit 7 permits a call here. The handler's later bit 6 does not suffice.
80:DB8A   8   8   LDA $0A           ; Read ID at +$0A of the current slot.
80:DB8C   8   8   ASL A
80:DB8D   8   8   TAX
80:DB8E   8   8   JSR ($F6CF,X)     ; Dispatch through the same directory as the normal pass.
```

### 80:F738

Single shared long-call veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F738   8   8   JSL $39B6C4       ; Both entries jump through this JSL. Its operand begins at $80:F739.
80:F73C   8   8   RTS               ; Return to the scheduler after the handler's RTL. RTS is independent of register widths.
```

### 39:B6C4

Choose the controller family by the parameter sign bit.

```asm
; Source    M   X   Instruction       Interpretation
39:B6C4   8   8   LDA $0B           ; Read the complete source parameter, without testing the event ID.
39:B6C6   8   8   BPL $39:B6CB      ; Bit 7 clear selects the rectangular window path.
39:B6C8   8   8   JMP $B9D4         ; The $80 marker uses the separate player-X band.
```

### 39:B6CB

Gate the normal window path before state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
39:B6CB   8   8   JSR $BA84         ; The stage check can discard this JSR return and end the entire update.
39:B6CE   8   8   LDX $01           ; Read an even byte offset for the main state.
39:B6D0   8   8   BNE $39:B6D7      ; A running state bypasses the global claim test.
39:B6D2   8   8   LDA $1F3F         ; Only state zero checks the high bit of $1F3F.
39:B6D5   8   8   BMI $39:B6DA      ; An existing claim redirects a new or restarting event according to status bit 6.
39:B6D7   8   8   JMP ($B6E5,X)     ; Three words select setup, active processing and the release sequence.
```

### 39:B6DA

Reject an unclaimed duplicate.

```asm
; Source    M   X   Instruction       Interpretation
39:B6DA   8   8   BIT $00           ; Bit 6 of this slot's status goes to V.
39:B6DC   8   8   BVS $39:B6E2      ; With an existing descriptor flag, use the wider cleanup path.
39:B6DE   8   8   JML $02D917       ; Otherwise rearm this source and free the slot.
```

### 39:B6E2

Handle a claimed slot at the duplicate check.

```asm
; Source    M   X   Instruction       Interpretation
39:B6E2   8   8   JMP $B821         ; Skip the $1F3F clear at $B81C and begin directly with display restoration.
```

### 39:B6EB

Initialize the regular effect and handle stage-specific exceptions.

```asm
; Source    M   X   Instruction       Interpretation
39:B6EB   8   8   LDA $0B           ; Read the parameter again to distinguish the one-shot row.
39:B6ED   8   8   CMP #$03
39:B6EF   8   8   BEQ $39:B6F8      ; Parameter 3 skips the out-of-slot clear and the $1F53 bit set.
39:B6F1   8   8   STZ $1E           ; Clear D+$1E. This address is fourteen bytes into the following 16-byte interval.
39:B6F3   8   8   LDA #$01
39:B6F5   8   8   TSB $1F53         ; Set low bit of the shared flag for parameters 0 through 2.
39:B6F8   8   8   LDA #$08
39:B6FA   8   8   STA $00CE         ; Set the byte at $00CE to 8.
39:B6FD   8   8   LDA #$02
39:B6FF   8   8   STA $01           ; Select main state $02.
39:B701   8   8   STZ $02           ; Start its inner program at offset zero.
39:B703   8   8   LDA #$80
39:B705   8   8   TSB $1F3F         ; Set bit 7 to claim this shared effect.
39:B708   8   8   LDA $1FAE
39:B70B   8   8   CMP #$0B
39:B70D   8   8   BNE $39:B712      ; Only stage $0B applies the extra word masks.
39:B70F   8   8   JSR $BA4D         ; Call the stage-specific bit adjustments.
```

### 39:B712

Install window and color-math defaults and clear scroll mirrors.

```asm
; Source    M   X   Instruction       Interpretation
39:B712   8   8   LDA #$E0
39:B714   8   8   STA $2132         ; Send $E0 to the fixed-color register.
39:B717   8   8   STA $00CB         ; Store the matching fixed-color mirror.
39:B71A   8   8   LDA #$01
39:B71C   8   8   STA $2126         ; Initialize the first window's left edge to 1.
39:B71F   8   8   STZ $2127         ; Set the right edge to 0.
39:B722   8   8   LDA #$13
39:B724   8   8   STA $00C1         ; Seed the main-screen mirror with $13.
39:B727   8   8   LDA #$13
39:B729   8   8   STA $00C2         ; Seed the sub-screen mirror with $13.
39:B72C   8   8   LDA #$03
39:B72E   8   8   STA $2124         ; Set the BG3/BG4 window selection byte to 3.
39:B731   8   8   STA $00C6         ; Record that byte in its mirror.
39:B734   8   8   LDA #$02
39:B736   8   8   STA $2130         ; Write 2 to CGWSEL.
39:B739   8   8   STA $00C9         ; Keep the same value for subsequent updates.
39:B73C   8   8   LDA #$7F
39:B73E   8   8   STA $2131         ; Write $7F to CGADSUB.
39:B741   8   8   STA $00CA         ; Copy the color-math value to the mirror.
39:B744   8   8   LDA #$04
39:B746   8   8   STA $212E         ; Enable the BG3 main-screen window bit.
39:B749   8   8   STA $1FA9         ; Store its mirror at $1FA9.
39:B74C   8   8   REP #$20
39:B74E  16   8   STZ $00BF         ; Clear the vertical scroll word.
39:B751  16   8   STZ $00BD         ; Clear the horizontal scroll word.
39:B754  16   8   SEP #$20
39:B756   8   8   LDX #$00          ; Start the descriptor search at byte offset zero.
```

### 39:B758

Search the indirect transfer descriptors.

```asm
; Source    M   X   Instruction       Interpretation
39:B758   8   8   LDA $08D1,X       ; Read the record's live byte, starting at $08D1.
39:B75B   8   8   BEQ $39:B764      ; Use the first zero live byte.
39:B75D   8   8   TXA
39:B75E   8   8   CLC
39:B75F   8   8   ADC #$07          ; Advance by seven bytes with an 8-bit index.
39:B761   8   8   TAX
39:B762   8   8   BRA $39:B758      ; Loop with no explicit end test against the seven consumed channels.
```

### 39:B764

Fill the descriptor before publishing it.

```asm
; Source    M   X   Instruction       Interpretation
39:B764   8   8   STX $03           ; Retain the chosen byte offset for teardown.
39:B766   8   8   LDA #$41
39:B768   8   8   STA $08D2,X       ; DMAP $41 selects indirect mode with paired destinations.
39:B76B   8   8   LDA #$26
39:B76D   8   8   STA $08D3,X       ; BBAD $26 targets register pair $2126 and $2127.
39:B770   8   8   LDA #$02
39:B772   8   8   STA $08D4,X       ; Table address low byte $02.
39:B775   8   8   LDA #$09          ; High byte $09 completes the live table address $0902. The NMI copies the producer's $0952 buffer here.
39:B777   8   8   STA $08D5,X       ; Table address high byte $09. The resulting base is $0902, distinct from the list at $0952.
39:B77A   8   8   LDA #$00
39:B77C   8   8   STA $08D6,X       ; Set the table bank to zero.
39:B77F   8   8   LDA #$00
39:B781   8   8   STA $08D7,X       ; Set the indirect source bank to zero.
39:B784   8   8   INC $08D1,X       ; Mark the descriptor active after filling the six payload bytes.
39:B787   8   8   LDA #$40
39:B789   8   8   TSB $00           ; Set bit 6 in the event status and fall straight into the active state.
```

### 39:B78B

Dispatch the four loading and update phases.

```asm
; Source    M   X   Instruction       Interpretation
39:B78B   8   8   SEP #$20          ; Normalize the accumulator to a byte.
39:B78D   8   8   LDX $02           ; Load the current inner offset.
39:B78F   8   8   JMP ($B792,X)     ; Offsets 2 and 4 share the same pending-request check.
```

### 39:B79A

Start the first resource request once the gate opens.

```asm
; Source    M   X   Instruction       Interpretation
39:B79A   8   8   LDA $0040
39:B79D   8   8   BNE $39:B7B1      ; A nonzero absolute $0040 delays the first request.
39:B79F   8   8   LDA #$01
39:B7A1   8   8   STA $1F19         ; Initialize the request index to 1.
39:B7A4   8   8   JSL $00B5A5       ; The queue helper sets bit 2 of $1F5D and saves and restores P.
39:B7A8   8   8   LDA #$70
39:B7AA   8   8   STA $1F60         ; Set the shared $1F60 byte to $70.
39:B7AD   8   8   LDA #$02
39:B7AF   8   8   STA $02           ; Wait at inner offset $02.
39:B7B1   8   8   RTL
```

### 39:B7B2

Wait for each resource request and advance twice.

```asm
; Source    M   X   Instruction       Interpretation
39:B7B2   8   8   LDA $1F5D
39:B7B5   8   8   BIT #$04          ; Test the pending bit.
39:B7B7   8   8   BNE $39:B7CB      ; Keep the phase unchanged while pending.
39:B7B9   8   8   INC $02           ; Two increments advance the word-table offset.
39:B7BB   8   8   INC $02
39:B7BD   8   8   INC $1F19         ; Advance the request index from 1 to 2 and then 3.
39:B7C0   8   8   LDA $1F19
39:B7C3   8   8   CMP #$03
39:B7C5   8   8   BPL $39:B7CB      ; With normal values the N-clear comparison skips the request at index 3.
39:B7C7   8   8   JSL $00B5A5       ; Queue the second request at index 2. No window rebuild occurs until offset 6 runs.
39:B7CB   8   8   RTL
```

### 39:B7CC

Build the normal window and choose its exit policy.

```asm
; Source    M   X   Instruction       Interpretation
39:B7CC   8   8   LDA #$04
39:B7CE   8   8   TSB $00C1         ; Enable BG3 in the main-screen mirror.
39:B7D1   8   8   LDA $0B           ; The low parameter indexes records after three left shifts in 8-bit A.
39:B7D3   8   8   ASL A
39:B7D4   8   8   ASL A
39:B7D5   8   8   ASL A
39:B7D6   8   8   TAX
39:B7D7   8   8   REP #$20
39:B7D9  16   8   LDA $DFF9,X       ; Fetch the fourth word from DB:$DFF3 plus eight times the parameter.
39:B7DC  16   8   STA $000E         ; Set the active upper Y boundary in absolute scratch RAM.
39:B7DF  16   8   SEP #$20
39:B7E1   8   8   JSR $B89F         ; Build the clipped run list. X returns as the scaled row index.
39:B7E4   8   8   LDA $0B
39:B7E6   8   8   BEQ $39:B7F3      ; Only row zero tests the door-side scroll threshold.
39:B7E8   8   8   CMP #$03
39:B7EA   8   8   BNE $39:B80A      ; Rows 1 and 2 use the ordinary retirement tests.
39:B7EC   8   8   STZ $1F60         ; Row 3 clears $1F60 immediately after the first full build.
39:B7EF   8   8   JML $02D928       ; Jump directly to slot clearing. Skip source rearm, global-claim release and descriptor cleanup.
```

### 39:B7F3

Start the player-release interval for parameter zero.

```asm
; Source    M   X   Instruction       Interpretation
39:B7F3   8   8   REP #$20
39:B7F5  16   8   LDA $1E5D         ; Read horizontal scroll rather than player X.
39:B7F8  16   8   CMP #$1200
39:B7FB  16   8   BCC $39:B80A      ; Below $1200 use ordinary retirement checks.
39:B7FD  16   8   LDA #$0500
39:B800  16   8   STA $04           ; Seed the boundary counter with $0500 in the slot itself.
39:B802  16   8   SEP #$20
39:B804   8   8   LDA #$04
39:B806   8   8   STA $01           ; Choose the third main state for later updates.
39:B808   8   8   BRA $39:B84E      ; Do not increment the counter on this setup update.
```

### 39:B80A

Combine the player threshold, camera bounds and padded marker test.

```asm
; Source    M   X   Instruction       Interpretation
39:B80A  16   8   SEP #$20          ; Normalize the incoming byte or word accumulator before the call.
39:B80C   8   8   JSR $BA3F         ; Compare player X with the right limit of the selected row.
39:B80F   8   8   BCS $39:B81C      ; At or beyond the limit, release immediately.
39:B811   8   8   JSR $BA15         ; Test the two extended horizontal scroll bounds.
39:B814   8   8   BCC $39:B84E      ; Retain the controller while between them.
39:B816   8   8   JSL $02D58A       ; Outside them, compare the slot's own X and Y with the camera.
39:B81A   8   8   BCC $39:B84E      ; Retain the controller while still within this padded camera rectangle.
```

### 39:B81C

Restore the ordinary display and retire the source.

```asm
; Source    M   X   Instruction       Interpretation
39:B81C   8   8   LDA #$80
39:B81E   8   8   TRB $1F3F         ; Clear only the global claim bit. The alternate entry at $B821 bypasses this store.
39:B821   8   8   LDA #$13
39:B823   8   8   STA $00C1         ; Restore the main-screen mirror.
39:B826   8   8   STA $212C         ; Also write $13 directly to TM.
39:B829   8   8   STZ $00C2         ; Clear the sub-screen mirror.
39:B82C   8   8   STZ $212D         ; Clear TS.
39:B82F   8   8   STZ $2124         ; Clear the BG3/BG4 window-select byte.
39:B832   8   8   STZ $00C6         ; Clear its RAM mirror.
39:B835   8   8   STZ $2130         ; Clear CGWSEL.
39:B838   8   8   STZ $00C9         ; Clear its mirror.
39:B83B   8   8   STZ $2131         ; Clear CGADSUB.
39:B83E   8   8   STZ $00CA         ; Clear its mirror.
39:B841   8   8   STZ $212E         ; Clear the main-screen window designation.
39:B844   8   8   STZ $1FA9         ; Clear the window mirror.
39:B847   8   8   JSR $B84F         ; Release a claimed descriptor and update the two shared flags.
39:B84A   8   8   JML $02D917       ; Rearm the source marker before clearing the local slot.
```

### 39:B84E

Return without retiring.

```asm
; Source    M   X   Instruction       Interpretation
39:B84E   8   8   RTL               ; Retain this event for a subsequent update.
```

### 39:B84F

Release the descriptor conditionally and clear shared state.

```asm
; Source    M   X   Instruction       Interpretation
39:B84F   8   8   BIT $00           ; Test the slot's descriptor flag in bit 6.
39:B851   8   8   BVC $39:B858      ; Skip the descriptor write when unclaimed.
39:B853   8   8   LDX $03           ; Restore its saved byte offset.
39:B855   8   8   STZ $08D1,X       ; Clear only the descriptor's live byte.
39:B858   8   8   STZ $1F60         ; Reset the shared $1F60 value.
39:B85B   8   8   LDA #$01
39:B85D   8   8   TRB $1F53         ; Remove bit 0 of $1F53, preserving all other bits.
39:B860   8   8   RTS
```

### 39:B861

Advance the release boundary before comparing it.

```asm
; Source    M   X   Instruction       Interpretation
39:B861   8   8   REP #$20
39:B863  16   8   INC $04           ; Increment the 16-bit field that starts at $0500.
39:B865  16   8   LDA $04
39:B867  16   8   STA $000E         ; Publish its new value as the current upper Y boundary.
39:B86A  16   8   CMP #$05FF        ; Test the unsigned word against $05FF.
39:B86D  16   8   SEP #$20
39:B86F   8   8   BCS $39:B876      ; On update 255, skip rebuilding and proceed to release.
39:B871   8   8   JSR $B89F         ; On updates 1 through 254 rebuild using $0501 through $05FE.
39:B874   8   8   BRA $39:B84E      ; Return without repeating any ordinary retirement test.
```

### 39:B876

Release the held transition at the terminal count.

```asm
; Source    M   X   Instruction       Interpretation
39:B876   8   8   JSL $04D1EF       ; Request player release. Its helper checks player state $1E before changing the player.
39:B87A   8   8   STZ $1F25         ; Clear the first remaining update mask.
39:B87D   8   8   STZ $1F26         ; Clear the second mask.
39:B880   8   8   STZ $1F27         ; Clear the third mask, independent of the helper's player-state branch.
39:B883   8   8   BRA $39:B81C      ; Finish through claim release, display restoration and marker rearm.
```

### 39:B885

Build an empty-window fallback for failed clipping.

```asm
; Source    M   X   Instruction       Interpretation
39:B885  16   8   REP #$20
39:B887  16   8   STZ $0962         ; Zero the source pair for the default span.
39:B88A  16   8   LDA #$0001
39:B88D  16   8   STA $0952         ; Store a one-line count and a provisional zero byte.
39:B890  16   8   LDA #$0012
39:B893  16   8   STA $0953         ; Overwrite its pointer low byte with $12.
39:B896  16   8   LDA #$0009
39:B899  16   8   STA $0954         ; Finish source $0912 and a zero terminator using overlapping word stores.
39:B89C  16   8   SEP #$20          ; Return with byte A, leaving X at the scaled row.
39:B89E   8   8   RTS
```

### 39:B89F

Clip both horizontal sides against the 256-pixel viewport.

```asm
; Source    M   X   Instruction       Interpretation
39:B89F   8   8   SEP #$20
39:B8A1   8   8   LDA $0B           ; Multiply the row by eight in 8-bit A and transfer to X.
39:B8A3   8   8   ASL A
39:B8A4   8   8   ASL A
39:B8A5   8   8   ASL A
39:B8A6   8   8   TAX
39:B8A7   8   8   REP #$20
39:B8A9  16   8   LDA $1E5D         ; Read horizontal camera origin.
39:B8AC  16   8   STA $00BD         ; Store it even if the rectangle later falls outside the viewport.
39:B8AF  16   8   LDA $DFF3,X       ; Read the right boundary.
39:B8B2  16   8   SEC
39:B8B3  16   8   SBC $1E5D
39:B8B6  16   8   BCC $39:B885      ; Use the fallback if right is below scroll X.
39:B8B8  16   8   BEQ $39:B885      ; Equality also falls back.
39:B8BA  16   8   CMP #$0100
39:B8BD  16   8   BCC $39:B8C2      ; Keep a positive difference below 256.
39:B8BF  16   8   LDA #$00FF        ; Saturate larger differences at 255.
39:B8C2  16   8   STA $0002         ; Save the clipped right edge as an absolute scratch word.
39:B8C5  16   8   LDA $1E5D
39:B8C8  16   8   CLC
39:B8C9  16   8   ADC #$0100        ; Start at scroll X plus 256.
39:B8CC  16   8   SEC
39:B8CD  16   8   SBC $DFF5,X       ; Subtract the left boundary.
39:B8D0  16   8   BCC $39:B885      ; A borrowed subtraction lies outside the view.
39:B8D2  16   8   BEQ $39:B885      ; A zero overlap also falls back.
39:B8D4  16   8   CMP #$0100
39:B8D7  16   8   BCC $39:B8DE      ; A partial overlap requires a nonzero left edge.
39:B8D9  16   8   LDA #$0000
39:B8DC  16   8   BRA $39:B8E8      ; With at least 256 overlapping pixels use left edge zero.
```

### 39:B8DE

Resolve the left edge and clip the upper boundary.

```asm
; Source    M   X   Instruction       Interpretation
39:B8DE  16   8   STA $0000         ; Stage the overlap width.
39:B8E1  16   8   LDA #$0100
39:B8E4  16   8   SEC
39:B8E5  16   8   SBC $0000         ; Compute 256 minus the overlap.
39:B8E8  16   8   STA $0000         ; Store the left edge. The fully overlapping branch enters here with zero.
39:B8EB  16   8   LDA $000E         ; Read the current upper boundary, including any active release counter.
39:B8EE  16   8   SEC
39:B8EF  16   8   SBC $1E60
39:B8F2  16   8   BMI $39:B8FB      ; A negative 16-bit subtraction result clamps the top to zero.
39:B8F4  16   8   CMP #$00E0
39:B8F7  16   8   BCS $39:B885      ; A top offset of 224 or more uses the fallback.
39:B8F9  16   8   BRA $39:B8FE      ; Keep a visible upper edge.
```

### 39:B8FB

Reject a lower boundary at or above the camera's top edge.

```asm
; Source    M   X   Instruction       Interpretation
39:B8FB  16   8   LDA #$0000        ; Clamp a negative upper offset to zero.
39:B8FE  16   8   STA $0004         ; Store the top run length.
39:B901  16   8   LDA $1E60
39:B904  16   8   CMP $DFF7,X       ; Compare camera Y against the third word, the lower boundary.
39:B907  16   8   BCC $39:B90C      ; Proceed only if the lower edge is strictly below the top of the viewport.
39:B909  16   8   JMP $B885         ; Otherwise write the one-line fallback.
```

### 39:B90C

Distinguish a visible lower edge from a boundary beyond the viewport.

```asm
; Source    M   X   Instruction       Interpretation
39:B90C  16   8   CLC
39:B90D  16   8   ADC #$00E0        ; Form the camera bottom using 224 lines.
39:B910  16   8   SEC
39:B911  16   8   SBC $DFF7,X       ; Subtract the lower edge of the selected row.
39:B914  16   8   BCS $39:B921      ; No borrow means the lower edge is within the viewport, including its end.
39:B916  16   8   LDA #$00F0
39:B919  16   8   STA $0006         ; For a lower edge below the viewport use the literal $00F0 in both scratch words.
39:B91C  16   8   STA $0008         ; This case uses 240 as the second run length without subtracting the upper run.
39:B91F  16   8   BRA $39:B935      ; Proceed to byte-sized run emission.
```

### 39:B921

Compute the inner span and store horizontal endpoints.

```asm
; Source    M   X   Instruction       Interpretation
39:B921  16   8   STA $0006         ; Keep the overshoot of the screen bottom.
39:B924  16   8   LDA #$00E0
39:B927  16   8   SEC
39:B928  16   8   SBC $0006         ; Recover the lower boundary relative to camera Y.
39:B92B  16   8   STA $0006         ; Store the visible lower offset.
39:B92E  16   8   SEC
39:B92F  16   8   SBC $0004         ; Subtract the upper count to get the inner run.
39:B932  16   8   STA $0008         ; Keep the full difference until byte emission.
39:B935  16   8   STZ $0962         ; Zero the staged default endpoint pair.
39:B938  16   8   SEP #$20
39:B93A   8   8   LDA $0000
39:B93D   8   8   STA $0964         ; Store the left endpoint at $0964.
39:B940   8   8   LDA $0002
39:B943   8   8   STA $0965         ; Store the right endpoint at $0965.
39:B946   8   8   LDY #$00          ; Y is a byte cursor into the staged list of three-byte records.
39:B948   8   8   LDA $0004
39:B94B   8   8   BEQ $39:B977      ; An empty top run is omitted entirely.
39:B94D   8   8   BPL $39:B967      ; Lengths 1 through 127 can be emitted in a single entry.
```

### 39:B94F

Emit the optional default run above the window.

```asm
; Source    M   X   Instruction       Interpretation
39:B94F   8   8   LDA #$7F
39:B951   8   8   STA $0952,Y       ; For a count of 128 or more, start with 127 lines.
39:B954   8   8   LDA #$12
39:B956   8   8   STA $0953,Y       ; Store low byte $12 of the default endpoint pointer.
39:B959   8   8   LDA #$09
39:B95B   8   8   STA $0954,Y       ; Store bank-local high byte $09.
39:B95E   8   8   INY               ; Advance three bytes.
39:B95F   8   8   INY
39:B960   8   8   INY
39:B961   8   8   LDA $0004
39:B964   8   8   SEC
39:B965   8   8   SBC #$7F          ; Reduce the remaining count by 127.
39:B967   8   8   STA $0952,Y       ; Write the unsplit or residual count.
39:B96A   8   8   LDA #$12
39:B96C   8   8   STA $0953,Y       ; Source low byte for the final top run.
39:B96F   8   8   LDA #$09
39:B971   8   8   STA $0954,Y       ; Finish source $0912.
39:B974   8   8   INY               ; Advance to the inner-span entry.
39:B975   8   8   INY
39:B976   8   8   INY
```

### 39:B977

Emit the clipped inner span, closing entry and vertical scroll adjustment.

```asm
; Source    M   X   Instruction       Interpretation
39:B977   8   8   LDA $0008         ; Use the low byte of the second run length. Zero is not skipped here.
39:B97A   8   8   BPL $39:B994      ; Counts below 128 take the single-entry path.
39:B97C   8   8   LDA #$7F
39:B97E   8   8   STA $0952,Y       ; Larger counts first write 127 lines.
39:B981   8   8   LDA #$14
39:B983   8   8   STA $0953,Y       ; Store the clipped pair's low address byte.
39:B986   8   8   LDA #$09
39:B988   8   8   STA $0954,Y       ; Finish source $0914.
39:B98B   8   8   INY
39:B98C   8   8   INY
39:B98D   8   8   INY
39:B98E   8   8   LDA $0008
39:B991   8   8   SEC               ; Subtract the emitted 127 lines.
39:B992   8   8   SBC #$7F
39:B994   8   8   STA $0952,Y       ; Write the remaining count. A zero byte acts as a list terminator.
39:B997   8   8   LDA #$14
39:B999   8   8   STA $0953,Y       ; Write the clipped endpoint pointer low byte.
39:B99C   8   8   LDA #$09
39:B99E   8   8   STA $0954,Y       ; Complete source $0914.
39:B9A1   8   8   INY               ; Advance by one record.
39:B9A2   8   8   INY
39:B9A3   8   8   INY
39:B9A4   8   8   LDA #$01
39:B9A6   8   8   STA $0952,Y       ; Add one line using the default endpoint pair.
39:B9A9   8   8   LDA #$12
39:B9AB   8   8   STA $0953,Y       ; Write the closing pointer low byte.
39:B9AE   8   8   LDA #$09
39:B9B0   8   8   STA $0954,Y       ; Complete source $0912.
39:B9B3   8   8   LDA #$00
39:B9B5   8   8   STA $0955,Y       ; Terminate the list with zero. Five records plus this byte occupy at most 16 bytes.
39:B9B8   8   8   REP #$20
39:B9BA  16   8   LDA $1E60         ; Compute camera Y minus the active upper boundary with word arithmetic.
39:B9BD  16   8   SEC
39:B9BE  16   8   SBC $000E
39:B9C1  16   8   CMP #$FF10
39:B9C4  16   8   BCS $39:B9CE      ; Keep unsigned values $FF10 through $FFFF, representing minus 240 through minus 1.
39:B9C6  16   8   CMP #$0010
39:B9C9  16   8   BCC $39:B9CE      ; Keep nonnegative values through 15.
39:B9CB  16   8   LDA #$FF10        ; Replace all other word values with $FF10.
39:B9CE  16   8   STA $00BF         ; Update the vertical scroll mirror on the successful clipping path.
39:B9D1  16   8   SEP #$20          ; Restore byte A.
39:B9D3   8   8   RTS
```

### 39:B9D4

Dispatch the high-bit parameter family.

```asm
; Source    M   X   Instruction       Interpretation
39:B9D4   8   8   LDX $01           ; Main state is already a byte offset.
39:B9D6   8   8   JMP ($B9D9,X)     ; Use the three local words at $B9D9. This family does not claim a transfer descriptor.
```

### 39:B9DF

Activate the horizontal band only for player X inside its limits.

```asm
; Source    M   X   Instruction       Interpretation
39:B9DF   8   8   JSR $BA6D         ; Test the half-open X range.
39:B9E2   8   8   BCS $39:BA03      ; Outside the band, immediately run the reset path.
39:B9E4   8   8   LDA #$13
39:B9E6   8   8   STA $00C1         ; Set the main-screen mirror to $13.
39:B9E9   8   8   LDA #$10
39:B9EB   8   8   STA $00C2         ; Set the sub-screen mirror to $10.
39:B9EE   8   8   LDA #$02
39:B9F0   8   8   STA $00C9         ; Select color-math control 2.
39:B9F3   8   8   LDA #$4B
39:B9F5   8   8   STA $00CA         ; Use $4B for the companion color-math byte.
39:B9F8   8   8   LDA #$02
39:B9FA   8   8   STA $01           ; Advance to the sustain check.
39:B9FC   8   8   RTL
```

### 39:B9FD

Sustain the band without repeating its setup.

```asm
; Source    M   X   Instruction       Interpretation
39:B9FD   8   8   JSR $BA6D         ; Read player X each update.
39:BA00   8   8   BCS $39:BA03      ; Exit on either side of the band.
39:BA02   8   8   RTL               ; Keep the established mirrors while inside.
```

### 39:BA03

Reset the band and rearm the marker.

```asm
; Source    M   X   Instruction       Interpretation
39:BA03   8   8   LDA #$13
39:BA05   8   8   STA $00C1         ; Restore main-screen selection $13.
39:BA08   8   8   STZ $00C2         ; Remove the sub-screen selection.
39:BA0B   8   8   STZ $00C9         ; Clear the first color-math mirror.
39:BA0E   8   8   STZ $00CA         ; Clear the second color-math mirror.
39:BA11   8   8   JML $02D917       ; Rearm the source and retire the local slot.
```

### 39:BA15

Test the expanded camera interval using unsigned word subtraction.

```asm
; Source    M   X   Instruction       Interpretation
39:BA15   8   8   SEP #$30          ; Start with byte widths.
39:BA17   8   8   LDA $0B           ; Recompute the eight-byte row offset.
39:BA19   8   8   ASL A
39:BA1A   8   8   ASL A
39:BA1B   8   8   ASL A
39:BA1C   8   8   TAX
39:BA1D   8   8   REP #$20
39:BA1F  16   8   LDA $1E5D
39:BA22  16   8   SEC
39:BA23  16   8   SBC #$0040        ; Form scroll X minus 64 modulo 65536.
39:BA26  16   8   SEC
39:BA27  16   8   SBC $DFF3,X       ; Subtract the selected right edge with carry explicitly set.
39:BA2A  16   8   BCS $39:BA3C      ; Carry set means that adjusted scroll is at or beyond the right boundary.
39:BA2C  16   8   LDA $DFF5,X       ; Read the left edge of this row.
39:BA2F  16   8   SEC
39:BA30  16   8   SBC #$0140        ; Compute left minus 320 modulo 65536.
39:BA33  16   8   SEC
39:BA34  16   8   SBC $1E5D         ; Subtract the camera origin with a fresh SEC.
39:BA37  16   8   BCS $39:BA3C      ; Carry set means scroll X is at or below the adjusted left boundary.
39:BA39  16   8   SEP #$30          ; Restore byte widths and return carry clear on the remaining path.
39:BA3B   8   8   RTS
```

### 39:BA3C

Report a camera outside the extended range.

```asm
; Source    M   X   Instruction       Interpretation
39:BA3C  16   8   SEP #$30          ; Keep carry set while restoring byte widths.
39:BA3E   8   8   RTS
```

### 39:BA3F

Check the player before testing marker distance.

```asm
; Source    M   X   Instruction       Interpretation
39:BA3F   8   8   REP #$20
39:BA41  16   8   LDA $09DD         ; Read the integer player X word.
39:BA44  16   8   CMP $DFF3,X       ; Unsigned comparison uses X preserved by the window builder, even on fallback.
39:BA47  16   8   SEP #$20          ; Byte accumulator restoration preserves the carry result.
39:BA49   8   8   RTS
```

### 39:BA4D

Apply stage $0B word-mask adjustments.

```asm
; Source    M   X   Instruction       Interpretation
39:BA4D   8   8   REP #$20
39:BA4F  16   8   LDA #$1000
39:BA52  16   8   TSB $0312         ; Set bit 12 of $0312.
39:BA55  16   8   TRB $0314         ; Clear bit 12 of $0314.
39:BA58  16   8   TRB $0316         ; Clear bit 12 of $0316.
39:BA5B  16   8   TRB $031C         ; Clear bit 12 of $031C.
39:BA5E  16   8   LDA #$2000
39:BA61  16   8   TSB $0314         ; Set bit 13 of $0314.
39:BA64  16   8   TSB $0316         ; Set bit 13 of $0316.
39:BA67  16   8   TSB $031C         ; Set bit 13 of $031C.
39:BA6A  16   8   SEP #$20          ; Restore byte accumulator width.
39:BA6C   8   8   RTS
```

### 39:BA6D

Admit $0400 through $07EF inclusive.

```asm
; Source    M   X   Instruction       Interpretation
39:BA6D   8   8   REP #$20
39:BA6F  16   8   LDA $09DD         ; Use player X rather than the camera.
39:BA72  16   8   CMP #$0400
39:BA75  16   8   BCC $39:BA80      ; Below $0400 return carry set.
39:BA77  16   8   CMP #$07F0
39:BA7A  16   8   BCS $39:BA80      ; At or above $07F0 return carry set.
39:BA7C  16   8   SEP #$20
39:BA7E   8   8   CLC               ; The inside result clears carry.
39:BA7F   8   8   RTS
```

### 39:BA80

Return the band rejection result.

```asm
; Source    M   X   Instruction       Interpretation
39:BA80  16   8   SEP #$20
39:BA82   8   8   SEC               ; A set carry drives both initialization and sustain into cleanup.
39:BA83   8   8   RTS
```

### 39:BA84

Apply the special stage $04 camera test before every regular update.

```asm
; Source    M   X   Instruction       Interpretation
39:BA84   8   8   LDA $1FAE
39:BA87   8   8   CMP #$04
39:BA89   8   8   BNE $39:BA95      ; Other stages take $BA95 directly to the shared resume test.
39:BA8B   8   8   REP #$20
39:BA8D  16   8   LDA $1E5D         ; Read scroll X as a word.
39:BA90  16   8   CMP #$1000
39:BA93  16   8   BPL $39:BA97      ; The branch tests N from CMP $1000. In the normal stage range this continues at scroll X of at least 4096.
39:BA95  16   8   BRA $39:BAB5      ; Skip the suppression test. This BRA can also be reached with byte A.
```

### 39:BA97

Suspend stage $04 for low player Y and bypass the rest of this update.

```asm
; Source    M   X   Instruction       Interpretation
39:BA97  16   8   LDA $09E0         ; Read the player integer Y coordinate.
39:BA9A  16   8   CMP #$02C0
39:BA9D  16   8   BPL $39:BAB5      ; N clear after comparing $02C0 resumes normal processing for ordinary Y of 704 or more.
39:BA9F  16   8   SEP #$20
39:BAA1   8   8   LDA $1E           ; Read D+$1E, outside the current 16-byte slot.
39:BAA3   8   8   BNE $39:BAB1      ; Once latched, skip the one-time cleanup but still abort the event update.
39:BAA5   8   8   LDA #$80
39:BAA7   8   8   TRB $1F3F         ; Release the shared effect claim.
39:BAAA   8   8   STZ $01           ; Reset the local main state.
39:BAAC   8   8   INC $1E           ; Increment the out-of-slot byte from zero to one.
39:BAAE   8   8   JSR $B84F         ; Release a descriptor when marked and clear the shared flags.
39:BAB1   8   8   REP #$20          ; Ensure the stack pull consumes two bytes.
39:BAB3  16   8   PLA               ; Discard the return word from JSR at $39:B6CB.
39:BAB4  16   8   RTL               ; Return through the original long call directly to the veneer, with A still wide.
```

### 39:BAB5

Resume processing after the stage check.

```asm
; Source    M   X   Instruction       Interpretation
39:BAB5  16   8   SEP #$20          ; Force byte A on both the stage-specific and ordinary entry paths.
39:BAB7   8   8   LDA $1E           ; Read the same D+$1E location.
39:BAB9   8   8   BEQ $39:BACD      ; If already zero, return to the normal dispatcher immediately.
39:BABB   8   8   STZ $1E           ; Clear the latch before writing the word pair.
39:BABD   8   8   LDA #$40
39:BABF   8   8   STA $031C         ; Write the low byte $40 of the first word.
39:BAC2   8   8   STA $031E         ; Duplicate that low byte in the second word.
39:BAC5   8   8   LDA #$18
39:BAC7   8   8   STA $031D         ; Set high byte $18 in $031D.
39:BACA   8   8   STA $031F         ; Finish two consecutive $1840 words at $031C and $031E.
39:BACD   8   8   RTS               ; RTS resumes at $39:B6CE.
```

### 08:8156

Follow the descriptor consumer in the ROM image, executed at $7E:2156.

Executed from `7E:2156` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8156  7E:2156   8   8   SEP #$30          ; Use byte operations to assign seven hardware channels.
08:8158  7E:2158   8   8   STZ $C4           ; Reset the transfer-enable mask in the current direct page.
08:815A  7E:215A   8   8   LDX #$00          ; Start at descriptor byte zero.
08:815C  7E:215C   8   8   LDY #$70          ; The first descriptor maps to the register block for channel 7.
08:815E  7E:215E   8   8   LDA $08D1,X
08:8161  7E:2161   8   8   BNE $08:8166      ; Only live records supply hardware registers.
08:8163  7E:2163   8   8   CLC               ; An unused descriptor contributes a zero bit.
08:8164  7E:2164   8   8   BRA $08:818B      ; Skip the six writes.
```

### 08:8166

Configure active channels and assemble the enable mask.

Executed from `7E:2166` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8166  7E:2166   8   8   LDA $08D2,X
08:8169  7E:2169   8   8   STA $4300,Y       ; Copy DMAP into the current channel control register.
08:816C  7E:216C   8   8   LDA $08D3,X
08:816F  7E:216F   8   8   STA $4301,Y       ; Copy the target register selector BBAD.
08:8172  7E:2172   8   8   LDA $08D4,X
08:8175  7E:2175   8   8   STA $4302,Y       ; Copy table pointer low byte.
08:8178  7E:2178   8   8   LDA $08D5,X
08:817B  7E:217B   8   8   STA $4303,Y       ; Copy table pointer high byte.
08:817E  7E:217E   8   8   LDA $08D6,X
08:8181  7E:2181   8   8   STA $4304,Y       ; Copy table bank.
08:8184  7E:2184   8   8   LDA $08D7,X
08:8187  7E:2187   8   8   STA $4307,Y       ; Copy indirect data bank.
08:818A  7E:218A   8   8   SEC               ; Contribute a one bit to the enable mask.
08:818B  7E:218B   8   8   ROL $C4           ; Shift in one bit for each descriptor.
08:818D  7E:218D   8   8   TXA
08:818E  7E:218E   8   8   CLC
08:818F  7E:218F   8   8   ADC #$07          ; Advance X by seven bytes.
08:8191  7E:2191   8   8   TAX
08:8192  7E:2192   8   8   TYA
08:8193  7E:2193   8   8   SEC
08:8194  7E:2194   8   8   SBC #$10          ; Move Y down one channel block.
08:8196  7E:2196   8   8   TAY
08:8197  7E:2197   8   8   BNE $08:815E      ; Stop before channel zero. The seven consumed offsets are 0 through 42 in steps of seven.
08:8199  7E:2199   8   8   CLC
08:819A  7E:219A   8   8   ROL $C4           ; Insert zero for channel zero and leave the enable bits in positions 1 through 7.
08:819C  7E:219C   8   8   RTS
```

### 08:8314

Trace the staged list to active memory in the NMI code executed at $7E:2314.

Executed from `7E:2314` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8314  7E:2314   8   8   LDA $C4           ; Read the assembled channel mask.
08:8316  7E:2316   8   8   STA $420C         ; Write HDMAEN. STA preserves the loaded zero flag.
08:8319  7E:2319   8   8   BEQ $08:832B      ; If no channel is enabled, skip the data copy.
08:831B  7E:231B   8   8   REP #$30
08:831D  7E:231D  16  16   LDX #$0952        ; Read from bank-zero $0952.
08:8320  7E:2320  16  16   LDY #$0902        ; Copy into bank-zero $0902.
08:8323  7E:2323  16  16   LDA #$004F        ; Block-move count is one less than 80 bytes.
08:8326  7E:2326  16  16   MVN $00,$00       ; This maps $0962 and $0964 to $0912 and $0914, matching the encoded run pointers.
08:8329  7E:2329  16  16   SEP #$30          ; Restore both byte widths.
```

### 02:D58A

Check the original marker against the padded viewport.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05           ; Read the slot X coordinate.
02:D58F  16   8   SBC $1E5D
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040        ; Bias the relative word by 64.
02:D596  16   8   CMP #$0180
02:D599  16   8   BCS $02:D5A8      ; Return carry set for unsigned values at least 384, outside the usual X range of minus 64 through 319.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08           ; Repeat for the slot Y coordinate.
02:D59E  16   8   SBC $1E60
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040        ; Apply the same positive bias.
02:D5A5  16   8   CMP #$0160        ; A biased Y below 352 is inside, corresponding to minus 64 through 287.
02:D5A8  16   8   SEP #$20          ; Restore byte A while preserving carry.
02:D5AA   8   8   RTL
```

### 02:D917

Clear the optional marker latch before slot retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Widen indexes for the source offset.
02:D91B   8  16   LDX $0C           ; Load the word at D+$0C.
02:D91D   8  16   BEQ $02:D928      ; Skip the source write if the pointer is null.
02:D91F   8  16   PHB               ; Save the existing data bank.
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Select WRAM bank $7E.
02:D924   8  16   STZ $0000,X       ; Clear one byte at the saved source address.
02:D927   8  16   PLB               ; Restore the original bank.
```

### 02:D928

Clear the local state with or without source rearm.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; The direct row-3 entry is shown with 8-bit X. Entry through $02:D917 leaves X wide and uses the same non-indexed operations.
02:D92A  16   8   STZ $00           ; Zero status and main state.
02:D92C  16   8   STZ $02           ; Zero phase and saved descriptor offset.
02:D92E  16   8   STZ $0E           ; Zero the last two bytes of the 16-byte slot.
02:D930  16   8   SEP #$20          ; Restore 8-bit A without changing X width.
02:D932   8   8   RTL
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-event-review.md`
- `docs/bosses/review/x3-room-doors/Timing.md`
- `tools/parity/extract_native_event_handlers.py`
- `MegaEDXCore/MegaEDX/BossDoorMaps.cs`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`

## Open questions

- No live stage, display, HDMA timing or frame-order test. Package placement establishes candidate markers. Actual admission, gate timing, concurrent slot contents and the duration of each pending resource request remain unmeasured.
- The table is interpreted with DB $06. Its four placed records and the directory entries were checked against the local ROM. The handler does not establish DB or reject unsupported parameters. No claim is made for other parameter values.
- D+$1E reaches beyond the allocated 16-byte slot. This is an observed addressing effect, with no established ownership or safe aliasing rule. Behavior in the last slot and interaction with other active events remain unverified.
- The descriptor search tests no explicit seven-record limit. The hardware setup pass consumes exactly seven descriptors. Full occupancy, competing producers, parameter 3's retained display state and later cleanup by other controllers have not been observed.
- The XSharp door code supplies a conditional 255-count hold for one door. This review does not establish a matching implementation of all five marker programs or the window and color-math pipeline.
