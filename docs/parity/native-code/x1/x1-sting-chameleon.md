# X1 — Sting Chameleon cloak, reveal gates and scanline transfer

X1 USA SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Combat dispatch updates the action before testing +$37. Cloaking masks combat immediately, waits 32 updates, darkens on 32 odd ticks and spends 60 updates hidden before travel. Three reveal routes share a 32-step palette routine. When an exit clears +$37 the combat wrapper explicitly zeroes +$30 before the weapon helper reads it. A previous hidden value alone cannot delay this scan. This conflicts with the wasHidden guard in StingChameleonControl.Step and the test Column1BWaitsUntilTheUpdateAfterReveal. Independent gates still apply. The distortion path uses seven 32-line indirect HDMA entries, a copied table and a repeated 32-word displacement period. Entry M/X are 8/8 from the byte-sized state dispatch, table strides and adjacent immediate loads. Explicit REP, SEP and status saves delimit wider operations. Hardware service snippets assume D = 0 and the low WRAM and I/O mirrors. This is a static review.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Sting Chameleon direct page | +$01 | 1 | Main state as an even byte offset. Combat is $04 and defeat is $06. | `88:853E`, `88:874E` |
| Sting Chameleon direct page | +$02 | 1 | Action offset in combat. Use $02 for cloaking, $04 for hidden travel, $08 for volleys and $0A for the tongue. The entrance reuses it with a different table. | `88:85F3`, `88:870E`, `88:894E`, `88:8A60`, `88:8AD3`, `88:8ADD` |
| Sting Chameleon direct page | +$03 | 1 | Substate already scaled for a table of little-endian words. During travel three aliases reach the same reveal code, then adding two selects different exits. | `88:8902`, `88:8911`, `88:892B`, `88:8941`, `88:8959`, `88:8A4E`, `88:8A50` |
| Sting Chameleon direct page | +$0E | 1 | A zero value blocks the shared weapon scan independently of the cloak gate. Its broader meaning is outside this review. | `84:9B51`, `84:9B53` |
| Sting Chameleon direct page | +$20 | 2 | Little-endian low word of the current rectangle pointer. The movement box is replaced by a frame-specific combat box before scanning. | `88:865A`, `88:872D` |
| Sting Chameleon direct page | +$27 | 1 | Low seven bits hold HP at the weapon service. It clears bit 7 and rejects zero remaining HP. | `84:9B45`, `84:9B49` |
| Sting Chameleon direct page | +$28 | 1 | Damage row selector. Six normally, five while the recovery timer is active. | `88:8731`, `88:8737`, `88:8739` |
| Sting Chameleon direct page | +$30 | 1 | Shared collision suppression. The end of the update mirrors the current gate here, but the next eligible scan first clears this byte. | `88:873B`, `84:9B4D`, `88:87B7` |
| Sting Chameleon direct page | +$33 | 1 | Hit recovery timer. The decremented low two bits affect whether the body-contact call is reached. | `88:8733`, `88:879A`, `88:879F`, `88:87A5` |
| Sting Chameleon direct page | +$34 | 1 | Reused byte countdown. The initial appearance consumes each update, the cloak fade only odd global ticks. Reaching zero on a shared reveal reloads 32 even when its next handler ignores the timer. | `88:8646`, `88:8915`, `88:8925`, `88:892F`, `88:893B`, `88:8945`, `88:8948`, `88:8A4A`, `88:8A54`, `88:8A5A`, `88:8AC6` |
| Sting Chameleon direct page | +$35 | 1 | Byte offset of the allocated HDMA descriptor. Zero is the first legal slot. Defeat clears the corresponding active byte. | `88:85CC`, `88:8DA8`, `88:8768`, `88:876A` |
| Sting Chameleon direct page | +$36 | 1 | Scanline phase from zero to 31. Each table build increments it before selecting the sample. The first build uses one. | `88:85CA`, `88:8D49`, `88:8D52`, `88:8D54` |
| Sting Chameleon direct page | +$37 | 1 | Current combat suppression gate. Nonzero skips weapon setup and body testing. Reveal exits reset it before the action returns. | `88:891C`, `88:8A67`, `88:8ADA`, `88:8AE4`, `88:8713`, `88:87AD`, `88:87B5` |
| Sting Chameleon direct page | +$39 | 1 | Previous successful tongue direction. The final retest only overwrites it on a nonzero result. | `88:8ACD`, `88:8ACF` |
| Weapon slot at $1228 + n * $40 | +$30 | 1 | Candidate suppression is separate from actor +$30. Only active candidates with zero suppression reach overlap testing. The scan covers n from zero through seven. | `84:9B55`, `84:9B5A`, `84:9B5F`, `84:9B62`, `84:9B70`, `84:9B74` |
| Low WRAM mirror | $00A1 | 1 | Palette transfer request byte. The two component loops increment the word starting here with M = 16. The display service tests and clears the low byte only. | `88:85BD`, `88:8E09`, `88:8E49`, `80:8207`, `80:8224` |
| Low WRAM mirror | $00C0 | 2 | Adjacent main and subscreen masks copied separately to $212C and $212D. Entrance stores $15 and $02. Revealing switches the second byte to zero. | `88:85D6`, `88:85DB`, `88:8919`, `88:8A64`, `88:8AD7`, `88:8AE1`, `80:844D`, `80:844F`, `80:8452`, `80:8454` |
| Low WRAM mirror | $00C3 | 1 | HDMA enable mask assembled from the seven active flags. First descriptor maps to bit 7, last to bit 1. Bit 0 is cleared. | `80:8283`, `80:82B6`, `80:82C5`, `80:840A`, `80:840C` |
| Low WRAM mirror | $00C9 | 2 | CGWSEL and CGADSUB shadow bytes written individually. Entry initializes them to $02 and $10. | `88:85E5`, `88:85E0`, `80:8262`, `80:8264`, `80:8267`, `80:8269` |
| Low WRAM mirror | $0480 | 32 | Sixteen reference color words. Each supplies independent five-bit channel limits for brightening. | `88:8DB7`, `88:8DBF`, `88:8DC7` |
| Low WRAM mirror | $04A0 | 32 | Working palette of sixteen little-endian BGR555 words. Entry clears its bytes, and the color loops visit offsets $1E through zero in steps of two. | `88:85B7`, `88:8DCF`, `88:8E02`, `88:8E1B`, `88:8E42` |
| Low WRAM mirror | $0AA1 | 49 | Seven descriptors with seven bytes each, ordered from channel seven down to one. The boss searches for a zero active byte. There is no explicit upper limit in its allocation loop. | `88:8D7B`, `88:8D82`, `88:8D87`, `80:8289`, `80:82BA`, `80:82BF`, `80:82C2` |
| HDMA record at $0AA1 + saved offset | +$01 | 6 | DMAP, BBAD, table address low, high and bank, then indirect bank. Boss values select mode $42, destination $0F, table $00:0AD2 and indirect bank $86. | `88:8D8C`, `88:8D91`, `88:8D96`, `88:8D9B`, `88:8DA0`, `88:8DA5`, `80:8294`, `80:829A`, `80:82A0`, `80:82A6`, `80:82AC`, `80:82B2` |
| Low WRAM mirror | $0AD2 | 80 | Display list copied from $0B22 with MVN. This is the address installed in the HDMA descriptor, distinct from the builder output. | `88:8D96`, `88:8D9B`, `88:8DA0`, `80:8416`, `80:8419`, `80:841C` |
| Low WRAM mirror | $0B22 | 24 | Working list prefix. Seven three-byte records use $A0 followed by the same little-endian wave offset. The zero at $0B37 ends the list. The following word is also written but is beyond that terminator. | `88:8D31`, `88:8D43`, `88:8D46`, `88:8D5E`, `88:8D70`, `88:8D73`, `80:8413` |
| Low WRAM mirror | $0B9C | 1 | Global parity source. Bit 0 is shifted into carry. A clear carry bypasses the palette operation. | `88:863D`, `88:8640`, `88:8641`, `88:8932`, `88:8935`, `88:8936` |
| Low WRAM mirror | $0BCF | 1 | Player status byte. A zero low-seven-bit result skips the weapon helper even when the boss has just released suppression. | `88:873D`, `88:8740`, `88:8742` |
| Indirect data bank $86 | $C7AF | 128 | Two identical runs of 32 signed little-endian words, each ranging from -2 through +2. The second copy lets a 32-line read begin at any phase up to 31 without an intra-run wrap branch. Each header restarts at the same address. | `88:8D54`, `88:8D5B`, `88:8D5E`, `88:8DA5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:8543` | `4B 85` | `88` | `88:854B` | `88:8540` | Byte offset $00. Admission. |
| `88:8545` | `F0 85` | `88` | `88:85F0` | `88:8540` | Byte offset $02. Entrance update. |
| `88:8547` | `0A 87` | `88` | `88:870A` | `88:8540` | Byte offset $04. Combat wrapper. |
| `88:8549` | `F3 8C` | `88` | `88:8CF3` | `88:8540` | Byte offset $06. Defeat state. |
| `88:8600` | `3D 86` | `88` | `88:863D` | `88:85F5` | Entrance offset $04 selects odd-tick initial appearance. |
| `88:87BD` | `CB 87` | `88` | `88:87CB` | `88:8710` | Byte offset $00. Movement. |
| `88:87BF` | `FF 88` | `88` | `88:88FF` | `88:8710` | Byte offset $02. Cloak. |
| `88:87C1` | `59 89` | `88` | `88:8959` | `88:8710` | Byte offset $04. Hidden route. |
| `88:87C3` | `E7 8A` | `88` | `88:8AE7` | `88:8710` | Byte offset $06. Rain. |
| `88:87C5` | `5F 8B` | `88` | `88:8B5F` | `88:8710` | Byte offset $08. Volley. |
| `88:87C7` | `CF 8B` | `88` | `88:8BCF` | `88:8710` | Byte offset $0A. Tongue. |
| `88:87C9` | `8F 8C` | `88` | `88:8C8F` | `88:8710` | Byte offset $0C. Recoil. |
| `88:8907` | `0F 89` | `88` | `88:890F` | `88:8904` | Byte offset $00. Start cloak. |
| `88:8909` | `25 89` | `88` | `88:8925` | `88:8904` | Byte offset $02. Delay. |
| `88:890B` | `32 89` | `88` | `88:8932` | `88:8904` | Byte offset $04. Odd-tick fade. |
| `88:890D` | `48 89` | `88` | `88:8948` | `88:8904` | Byte offset $06. Hidden wait. |
| `88:895E` | `72 89` | `88` | `88:8972` | `88:895B` | Byte offset $00. Choose the route. |
| `88:8960` | `18 8A` | `88` | `88:8A18` | `88:895B` | Byte offset $02. Diagonal travel. |
| `88:8962` | `44 8A` | `88` | `88:8A44` | `88:895B` | Byte offset $04. Brighten toward volley. |
| `88:8964` | `57 8A` | `88` | `88:8A57` | `88:895B` | Byte offset $06. Volley hold and exit. |
| `88:8966` | `77 8A` | `88` | `88:8A77` | `88:895B` | Byte offset $08. Pursuit. |
| `88:8968` | `44 8A` | `88` | `88:8A44` | `88:895B` | Byte offset $0A. Brighten toward tongue. |
| `88:896A` | `C0 8A` | `88` | `88:8AC0` | `88:895B` | Byte offset $0C. Tongue hold and final aim. |
| `88:896C` | `44 8A` | `88` | `88:8A44` | `88:895B` | Byte offset $0E. Brighten toward fallback. |
| `88:896E` | `DD 8A` | `88` | `88:8ADD` | `88:895B` | Byte offset $10. Immediate fallback exit. |
| `88:8970` | `6A 8A` | `88` | `88:8A6A` | `88:895B` | Byte offset $12. Pursuit wait. |
| `80:83EB` | `F1 83` | `80` | `80:83F1` | `80:83E8` | Display path zero programs the descriptors and copies the working list when enabled. |
| `88:85CF` | `79 8D` | `88` | `88:8D79` | `88:85CE` | Allocate an HDMA descriptor. |
| `88:85D2` | `2F 8D` | `88` | `88:8D2F` | `88:85D1` | Prime the indirect list. |
| `88:8644` | `AB 8D` | `88` | `88:8DAB` | `88:8643` | Restore entry colors on odd ticks. |
| `88:8745` | `43 9B 84` | encoded | `84:9B43` | `88:8744` | Shared weapon scan in bank $84. |
| `88:87B2` | `03 9B 84` | encoded | `84:9B03` | `88:87B1` | Shared player contact test. |
| `88:8900` | `2F 8D` | `88` | `88:8D2F` | `88:88FF` | Refresh cloak phase. |
| `88:8939` | `0F 8E` | `88` | `88:8E0F` | `88:8938` | Darken one step. |
| `88:8A45` | `2F 8D` | `88` | `88:8D2F` | `88:8A44` | Refresh reveal phase. |
| `88:8A48` | `AB 8D` | `88` | `88:8DAB` | `88:8A47` | Brighten one step. |
| `88:8AC4` | `AB 8D` | `88` | `88:8DAB` | `88:8AC3` | Maintain the reference colors during the tongue hold. |
| `88:8ACB` | `4F 8E` | `88` | `88:8E4F` | `88:8ACA` | Retest attack direction. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Actor and candidate rectangle overlap test. |
| `80:8405` | `E3 81` | `80` | `80:81E3` | `80:8404` | Program display state and HDMA descriptors. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:853E

Main state table in the program bank.

```asm
; Source    M   X   Instruction       Interpretation
88:853E   8   8   LDX $01           ; Load the even state offset from the actor direct page.
88:8540   8   8   JMP ($8543,X)     ; Four little-endian addresses follow the jump. No index bounds check here.
```

### 88:85B5

Prepare an initially black working palette and reserve the effect descriptor.

```asm
; Source    M   X   Instruction       Interpretation
88:85B5   8   8   LDX #$1F          ; Eight-bit X starts on the last of 32 bytes.
88:85B7   8   8   STZ $04A0,X       ; Clear each byte in the working palette.
88:85BA   8   8   DEX
88:85BB   8   8   BPL $88:85B7      ; Loop until X wraps below zero.
88:85BD   8   8   INC $00A1         ; Request a palette transfer.
88:85C0   8   8   LDA #$04
88:85C2   8   8   STA $12           ; Store the actor attribute byte.
88:85C4   8   8   LDA #$03
88:85C6   8   8   JSL $848F07       ; Select script 3.
88:85CA   8   8   STZ $36           ; Set phase to zero before the initial table build.
88:85CC   8   8   STZ $35           ; Clear the saved descriptor offset.
88:85CE   8   8   JSR $8D79         ; Find a free seven-byte record and store its byte offset.
88:85D1   8   8   JSR $8D2F         ; First build advances the phase from zero to one.
88:85D4   8   8   LDA #$15
88:85D6   8   8   STA $00C0         ; Main-screen mask $15.
88:85D9   8   8   LDA #$02
88:85DB   8   8   STA $00C1         ; Subscreen mask $02 enables BG2.
88:85DE   8   8   LDA #$10
88:85E0   8   8   STA $00CA         ; Set the color-math operation mask to $10.
88:85E3   8   8   LDA #$02
88:85E5   8   8   STA $00C9         ; Set color-math source selection to $02.
88:85E8   8   8   LDA #$1E
88:85EA   8   8   STA $34           ; Start the 30-update entry timer.
88:85EC   8   8   JML $8280B4       ; Return via the common actor service.
```

### 88:85F0

Refresh distortion before every entrance substate.

```asm
; Source    M   X   Instruction       Interpretation
88:85F0   8   8   JSR $8D2F         ; Advance phase and rebuild the working table.
88:85F3   8   8   LDX $02           ; Entrance uses +$02 as its own even substate offset.
88:85F5   8   8   JSR ($85FC,X)     ; Indirect call through the entrance table.
88:85F8   8   8   JML $8280B4       ; Hand off to the common actor service.
```

### 88:863D

Initial appearance advances color on odd ticks but consumes time every update.

```asm
; Source    M   X   Instruction       Interpretation
88:863D   8   8   LDA $0B9C         ; Fetch the global counter.
88:8640   8   8   LSR A
88:8641   8   8   BCC $88:8646      ; Skip brightening on an even tick.
88:8643   8   8   JSR $8DAB         ; Saturate components toward the reference colors.
88:8646   8   8   DEC $34           ; Always decrement the entrance timer.
88:8648   8   8   BNE $88:8668      ; Remain in appearance until the countdown reaches zero.
88:864A   8   8   LDA #$06
88:864C   8   8   STA $02           ; Advance to the entry fall.
88:864E   8   8   STZ $00C1         ; Remove BG2 from the subscreen.
88:8651   8   8   REP #$20
88:8653  16   8   STZ $1C           ; Clear the vertical velocity word.
88:8655  16   8   STZ $1A           ; Clear the horizontal velocity word.
88:8657  16   8   LDA #$C771
88:865A  16   8   STA $20           ; Install the movement rectangle.
88:865C  16   8   SEP #$20          ; Restore byte operations.
88:865E   8   8   LDA #$40
88:8660   8   8   STA $1E           ; Set the acceleration byte.
88:8662   8   8   LDA #$11
88:8664   8   8   JSL $848F07       ; Select fall script $11.
88:8668   8   8   RTS
```

### 88:870A

Check the current cloak gate only after the action returns.

```asm
; Source    M   X   Instruction       Interpretation
88:870A   8   8   LDA $3A
88:870C   8   8   TSB $11           ; Restore the saved bits in the actor flags.
88:870E   8   8   LDX $02           ; Select the combat action by byte offset.
88:8710   8   8   JSR ($87BD,X)     ; JSR pushes a return to the gate test. The selected action may change +$37.
88:8713   8   8   LDA $37           ; This load sees the value after a reveal handler returns.
88:8715   8   8   BEQ $88:871A      ; Zero permits immediate setup of the body box and weapon scan.
88:8717   8   8   JMP $879A         ; A nonzero gate bypasses the weapon call and reaches the common recovery path.
```

### 88:871A

Prepare the current combat box and clear the old suppression byte before checking weapons.

```asm
; Source    M   X   Instruction       Interpretation
88:871A   8   8   LDA $17
88:871C   8   8   AND #$7F          ; Strip the high bit of the current frame code.
88:871E   8   8   TAX
88:871F   8   8   LDA $C71F,X       ; Read the frame-to-box index from the data bank.
88:8722   8   8   ASL A
88:8723   8   8   ASL A
88:8724   8   8   REP #$20          ; Widen A after multiplying by four. Keep only the low byte of the result.
88:8726  16   8   AND #$00FF
88:8729  16   8   CLC
88:872A  16   8   ADC #$C751        ; Add the box table base to the byte displacement.
88:872D  16   8   STA $20           ; Store the two-byte live combat rectangle pointer.
88:872F  16   8   SEP #$20
88:8731   8   8   LDX #$06
88:8733   8   8   LDA $33
88:8735   8   8   BEQ $88:8739      ; With no hit timer, keep row 6. Otherwise use row 5.
88:8737   8   8   LDX #$05
88:8739   8   8   STX $28           ; Commit the damage row before checking eligibility.
88:873B   8   8   STZ $30           ; Clear the actor suppression byte unconditionally, including on a reveal exit.
88:873D   8   8   LDA $0BCF
88:8740   8   8   AND #$7F          ; Keep only the low seven bits of the player status byte.
88:8742   8   8   BEQ $88:879A      ; Zero skips the weapon service.
88:8744   8   8   JSL $849B43       ; The helper tests the now-cleared +$30 in this same direct page.
88:8748   8   8   BEQ $88:879A      ; A zero result joins recovery processing.
88:874A   8   8   BPL $88:877B      ; A positive result reaches the nonlethal path. Negative falls through to defeat.
```

### 88:874C

Defeat releases the effect slot.

```asm
; Source    M   X   Instruction       Interpretation
88:874C   8   8   LDA #$06
88:874E   8   8   STA $01           ; Main state $06 handles defeat.
88:8750   8   8   STZ $02           ; Clear the action.
88:8752   8   8   STZ $03           ; Clear its substate.
88:8754   8   8   LDA #$15
88:8756   8   8   JSL $848F07       ; Select defeat script $15.
88:875A   8   8   STZ $37           ; Clear suppression.
88:875C   8   8   STZ $00C1         ; Disable the subscreen contribution.
88:875F   8   8   LDA #$29
88:8761   8   8   STA $11
88:8763   8   8   LDA $3B
88:8765   8   8   STA $1E89         ; Restore the saved global byte.
88:8768   8   8   LDX $35           ; Recover the descriptor offset saved by the allocation routine.
88:876A   8   8   STZ $0AA1,X       ; Free the descriptor by clearing its active byte. Ordinary reveal only changes the screen mask.
88:876D   8   8   LDA #$13
88:876F   8   8   JSL $8088A2       ; Request cue $13.
88:8773   8   8   JSL $84AC9B       ; Call the orientation helper.
88:8777   8   8   JML $8280B4       ; Hand off to the common actor service.
```

### 88:879A

Handle recovery, possible contact and the end-of-update suppression mirror.

```asm
; Source    M   X   Instruction       Interpretation
88:879A   8   8   LDA $33
88:879C   8   8   BEQ $88:87AD      ; A zero timer goes straight to the current cloak check.
88:879E   8   8   DEC A
88:879F   8   8   STA $33           ; Store the decremented recovery timer.
88:87A1   8   8   LDX $37
88:87A3   8   8   BNE $88:87B5      ; During recovery a nonzero gate bypasses body contact.
88:87A5   8   8   AND #$03
88:87A7   8   8   BNE $88:87B5      ; With recovery active, only decremented multiples of four continue to contact.
88:87A9   8   8   LDA #$0E
88:87AB   8   8   TRB $11           ; Clear bits $0E of the flags on this path.
88:87AD   8   8   LDA $37
88:87AF   8   8   BNE $88:87B5      ; A cloaked actor skips the body service.
88:87B1   8   8   JSL $849B03       ; Request player contact testing. Other service conditions may reject it.
88:87B5   8   8   LDA $37
88:87B7   8   8   STA $30           ; Mirror the current gate into +$30 at the end of this pass.
88:87B9   8   8   JML $8280B4       ; End through the common actor service.
```

### 84:9B43

Shared weapon scan reached directly from the boss. The direct page is unchanged.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10          ; Widen X and Y for full object addresses.
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F          ; Mask off the high HP bit.
84:9B49   8  16   STA $27           ; Store the masked HP before checking for zero.
84:9B4B   8  16   BEQ $84:9B79      ; Zero HP skips the scan.
84:9B4D   8  16   LDA $30           ; Read the actor field explicitly zeroed at $88:873B.
84:9B4F   8  16   BNE $84:9B79      ; Only a nonzero value would reject this actor here.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; A zero actor +$0E also rejects the scan.
84:9B55   8  16   LDX #$1228        ; First candidate object base.
84:9B58   8  16   SEP #$20          ; The loop normalizes A to eight bits each pass.
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip an inactive candidate.
84:9B5F   8  16   LDA $0030,X       ; This is the weapon slot suppression flag, distinct from the actor direct page.
84:9B62   8  16   BNE $84:9B6D      ; Skip a suppressed candidate.
84:9B64   8  16   JSL $849C0E       ; Test the two rectangles.
84:9B68   8  16   BCC $84:9B6D      ; No overlap advances to the next slot.
84:9B6A   8  16   JMP $9E10         ; Transfer a successful pair to the damage handler.
```

### 84:9B6D

Iterate eight $40-byte weapon slots and return zero on failure.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21          ; Widen A and clear carry. X remains 16-bit from the scan entry.
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance by one candidate stride.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Repeat below exclusive address $1428.
84:9B79  16  16   SEP #$30          ; Restore eight-bit accumulator and index registers for the caller.
84:9B7B   8   8   LDA #$00          ; Return no hit.
84:9B7D   8   8   RTL
```

### 88:88FF

Cloak action wrapper.

```asm
; Source    M   X   Instruction       Interpretation
88:88FF   8   8   JSR $8D2F         ; Advance the effect phase on every cloak update, including waiting and even fade ticks.
88:8902   8   8   LDX $03           ; Use the current cloak substate as a byte offset.
88:8904   8   8   JMP ($8907,X)     ; Jump through the four-word table in bank $88.
```

### 88:890F

Start suppression before any darkening occurs.

```asm
; Source    M   X   Instruction       Interpretation
88:890F   8   8   LDA #$02
88:8911   8   8   STA $03           ; Move to the initial wait.
88:8913   8   8   LDA #$20
88:8915   8   8   STA $34           ; Seed 32 updates.
88:8917   8   8   LDA #$02
88:8919   8   8   STA $00C1         ; Enable subscreen BG2.
88:891C   8   8   INC $37           ; Increment the current cloak gate. Combat processing observes the change immediately.
88:891E   8   8   LDA #$76
88:8920   8   8   JSL $8088A2       ; Request cue $76.
88:8924   8   8   RTS
```

### 88:8925

Wait before starting the odd-tick palette countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:8925   8   8   DEC $34           ; Decrement the initial delay once per update.
88:8927   8   8   BNE $88:8931      ; Return while it remains nonzero.
88:8929   8   8   LDA #$04
88:892B   8   8   STA $03           ; Select fade substate $04.
88:892D   8   8   LDA #$20
88:892F   8   8   STA $34           ; Seed 32 actual darkening steps.
88:8931   8   8   RTS
```

### 88:8932

Consume one fade count per odd global tick.

```asm
; Source    M   X   Instruction       Interpretation
88:8932   8   8   LDA $0B9C         ; Read the low byte of the global clock.
88:8935   8   8   LSR A
88:8936   8   8   BCC $88:8947      ; Even ticks skip both palette work and the timer decrement.
88:8938   8   8   JSR $8E0F         ; Darken the entire palette by one component step.
88:893B   8   8   DEC $34           ; Count a processed palette step.
88:893D   8   8   BNE $88:8947      ; Remain in the fade until the last step.
88:893F   8   8   LDA #$06
88:8941   8   8   STA $03           ; Advance to the hidden wait.
88:8943   8   8   LDA #$3C
88:8945   8   8   STA $34           ; Seed 60 updates.
88:8947   8   8   RTS
```

### 88:8948

Leave the cloak action while preserving suppression.

```asm
; Source    M   X   Instruction       Interpretation
88:8948   8   8   DEC $34
88:894A   8   8   BNE $88:8958      ; Return until the wait expires.
88:894C   8   8   LDA #$04
88:894E   8   8   STA $02           ; Enter travel action $04.
88:8950   8   8   STZ $03           ; Start the route chooser at zero.
88:8952   8   8   LDA #$03
88:8954   8   8   JSL $848F07       ; Select script 3 without clearing +$37.
88:8958   8   8   RTS
```

### 88:8959

Dispatch travel and shared reveal paths.

```asm
; Source    M   X   Instruction       Interpretation
88:8959   8   8   LDX $03           ; The travel substate is already a byte displacement.
88:895B   8   8   JMP ($895E,X)     ; The three entries at offsets $04, $0A and $0E alias the same handler.
```

### 88:8A44

Brighten on every update for all three reveal routes.

```asm
; Source    M   X   Instruction       Interpretation
88:8A44   8   8   JSR $8D2F         ; Update the scanline table.
88:8A47   8   8   JSR $8DAB         ; Restore colors without a parity test.
88:8A4A   8   8   DEC $34
88:8A4C   8   8   BNE $88:8A56      ; Return if more reveal steps remain.
88:8A4E   8   8   INC $03           ; Advance the substate by two bytes across this increment and the next.
88:8A50   8   8   INC $03
88:8A52   8   8   LDA #$20          ; Reload 32 even though the fallback exit does not consume this delay.
88:8A54   8   8   STA $34           ; Store the second interval.
88:8A56   8   8   RTS
```

### 88:8A57

Volley exit waits another 32 updates before releasing suppression.

```asm
; Source    M   X   Instruction       Interpretation
88:8A57   8   8   JSR $8D2F         ; Keep the effect moving throughout this interval.
88:8A5A   8   8   DEC $34
88:8A5C   8   8   BNE $88:8A69      ; Do not leave the wait early.
88:8A5E   8   8   LDA #$08
88:8A60   8   8   STA $02           ; Select volley action $08.
88:8A62   8   8   STZ $03           ; Reset the action substate.
88:8A64   8   8   STZ $00C1         ; Clear the subscreen mask.
88:8A67   8   8   STZ $37           ; Clear the current combat gate before returning to $88:8713.
88:8A69   8   8   RTS
```

### 88:8AC0

Tongue exit continues both effect and color updates while waiting.

```asm
; Source    M   X   Instruction       Interpretation
88:8AC0   8   8   JSR $8D2F         ; Advance the distortion.
88:8AC3   8   8   JSR $8DAB         ; Unlike the volley wait, continue clamped color restoration.
88:8AC6   8   8   DEC $34
88:8AC8   8   8   BNE $88:8ADC      ; Remain here until the second interval expires.
88:8ACA   8   8   JSR $8E4F         ; Retest the tongue direction on the final update.
88:8ACD   8   8   BEQ $88:8AD1      ; Preserve the previous direction on a zero result.
88:8ACF   8   8   STA $39           ; Replace it on success.
88:8AD1   8   8   LDA #$0A
88:8AD3   8   8   STA $02           ; Select tongue action $0A.
88:8AD5   8   8   STZ $03           ; Reset the action substate.
88:8AD7   8   8   STZ $00C1         ; Disable subscreen BG2.
88:8ADA   8   8   STZ $37           ; Release combat suppression before returning.
88:8ADC   8   8   RTS
```

### 88:8ADD

Fallback exits on the next dispatch with no second countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:8ADD   8   8   STZ $02           ; Return to the ordinary movement action immediately.
88:8ADF   8   8   STZ $03           ; Reset its substate.
88:8AE1   8   8   STZ $00C1         ; Clear the subscreen mask.
88:8AE4   8   8   STZ $37           ; Restore combat eligibility. No decrement or palette call occurs here.
88:8AE6   8   8   RTS
```

### 88:8D2F

Build a moving seven-entry indirect HDMA list.

```asm
; Source    M   X   Instruction       Interpretation
88:8D2F   8   8   LDA #$A0          ; $A0 combines bit 7 with a run length of 32 scanlines.
88:8D31   8   8   STA $0B22         ; First header at $0B22. Repeat at a stride of three bytes.
88:8D34   8   8   STA $0B25
88:8D37   8   8   STA $0B28
88:8D3A   8   8   STA $0B2B
88:8D3D   8   8   STA $0B2E
88:8D40   8   8   STA $0B31
88:8D43   8   8   STA $0B34         ; Seventh header. Seven runs of 32 cover 224 lines.
88:8D46   8   8   STZ $0B37         ; Terminate the list at $0B37.
88:8D49   8   8   LDA $36           ; Read the previous phase.
88:8D4B   8   8   INC A
88:8D4C   8   8   CMP #$20          ; Check the incremented phase against 32.
88:8D4E   8   8   BCC $88:8D52      ; Values below 32 are kept. Otherwise wrap to zero.
88:8D50   8   8   LDA #$00
88:8D52   8   8   STA $36           ; Store the new phase before using it.
88:8D54   8   8   ASL A             ; Double it for two-byte samples.
88:8D55   8   8   REP #$21          ; Widen A and clear carry, retaining byte-sized indexes.
88:8D57  16   8   AND #$00FF        ; Zero-extend the phase displacement.
88:8D5A  16   8   CLC
88:8D5B  16   8   ADC #$C7AF        ; Add the displacement to the low word of the bank $86 wave base.
88:8D5E  16   8   STA $0B23         ; Write the same indirect address after each header.
88:8D61  16   8   STA $0B26
88:8D64  16   8   STA $0B29
88:8D67  16   8   STA $0B2C
88:8D6A  16   8   STA $0B2F
88:8D6D  16   8   STA $0B32
88:8D70  16   8   STA $0B35         ; Last active pointer at $0B35.
88:8D73  16   8   STA $0B38         ; Also write a word after the zero terminator. It is not an eighth active run.
88:8D76  16   8   SEP #$20          ; Restore byte-sized A.
88:8D78   8   8   RTS
```

### 88:8D79

Search the global HDMA descriptors for a free slot.

```asm
; Source    M   X   Instruction       Interpretation
88:8D79   8   8   LDX #$00          ; Start with the descriptor that maps to channel seven.
88:8D7B   8   8   LDA $0AA1,X       ; Test its first byte.
88:8D7E   8   8   BEQ $88:8D87      ; Zero selects this descriptor.
88:8D80   8   8   TXA
88:8D81   8   8   CLC
88:8D82   8   8   ADC #$07          ; Advance by seven bytes. No explicit full-list guard in this loop.
88:8D84   8   8   TAX
88:8D85   8   8   BRA $88:8D7B      ; Recheck the next entry.
```

### 88:8D87

Install BG2 horizontal scroll as the indirect HDMA destination.

```asm
; Source    M   X   Instruction       Interpretation
88:8D87   8   8   INC $0AA1,X       ; Mark the free slot active.
88:8D8A   8   8   LDA #$42
88:8D8C   8   8   STA $0AA2,X       ; DMAP $42 uses indirect addressing with transfer mode 2.
88:8D8F   8   8   LDA #$0F
88:8D91   8   8   STA $0AA3,X       ; BBAD $0F selects the BG2 horizontal scroll port at $210F.
88:8D94   8   8   LDA #$D2
88:8D96   8   8   STA $0AA4,X       ; Low byte of the active table address.
88:8D99   8   8   LDA #$0A
88:8D9B   8   8   STA $0AA5,X       ; High byte completes $0AD2.
88:8D9E   8   8   LDA #$00
88:8DA0   8   8   STA $0AA6,X       ; Bank $00 selects the active WRAM mirror.
88:8DA3   8   8   LDA #$86
88:8DA5   8   8   STA $0AA7,X       ; Bank $86 supplies each indirect two-byte displacement.
88:8DA8   8   8   STX $35           ; Retain the descriptor byte offset on the actor for release.
88:8DAA   8   8   RTS
```

### 88:8DAB

Recover sixteen BGR555 words by clamping the three channels independently.

```asm
; Source    M   X   Instruction       Interpretation
88:8DAB   8   8   PHP               ; Save the caller status before changing widths.
88:8DAC   8   8   PHD               ; Preserve the actor direct page.
88:8DAD   8   8   REP #$20          ; Switch A to 16 bits for colors and the direct-page base.
88:8DAF  16   8   SEP #$10          ; Keep the palette index byte-sized.
88:8DB1  16   8   LDA #$0000
88:8DB4  16   8   TCD               ; Set D to zero for scratch storage.
88:8DB5  16   8   LDX #$1E          ; Iterate from word 15 down to word zero.
88:8DB7  16   8   LDA $0480,X
88:8DBA  16   8   AND #$001F
88:8DBD  16   8   STA $00           ; Save the red limit from the reference palette.
88:8DBF  16   8   LDA $0480,X
88:8DC2  16   8   AND #$03E0
88:8DC5  16   8   STA $02           ; Save the green limit.
88:8DC7  16   8   LDA $0480,X
88:8DCA  16   8   AND #$7C00
88:8DCD  16   8   STA $04           ; Save the blue limit.
88:8DCF  16   8   LDA $04A0,X
88:8DD2  16   8   AND #$001F
88:8DD5  16   8   INC A
88:8DD6  16   8   CMP $00
88:8DD8  16   8   BCC $88:8DDC      ; Below the red limit, keep the incremented component.
88:8DDA  16   8   LDA $00           ; Otherwise clamp to its reference value.
88:8DDC  16   8   STA $06           ; Start assembling the output word.
88:8DDE  16   8   LDA $04A0,X
88:8DE1  16   8   AND #$03E0
88:8DE4  16   8   CLC
88:8DE5  16   8   ADC #$0020        ; Add one aligned green unit.
88:8DE8  16   8   CMP $02
88:8DEA  16   8   BCC $88:8DEE      ; Keep the candidate only if below the green limit.
88:8DEC  16   8   LDA $02
88:8DEE  16   8   TSB $06           ; Merge green with the accumulated red value.
88:8DF0  16   8   LDA $04A0,X
88:8DF3  16   8   AND #$7C00
88:8DF6  16   8   CLC
88:8DF7  16   8   ADC #$0400        ; Add one aligned blue unit.
88:8DFA  16   8   CMP $04
88:8DFC  16   8   BCC $88:8E00      ; Clamp blue on reaching its reference value.
88:8DFE  16   8   LDA $04
88:8E00  16   8   ORA $06
88:8E02  16   8   STA $04A0,X       ; Commit the rebuilt working color.
88:8E05  16   8   DEX
88:8E06  16   8   DEX
88:8E07  16   8   BPL $88:8DB7      ; Index advances backward by two. Continue while nonnegative.
88:8E09  16   8   INC $00A1         ; This increment is 16-bit even though the palette DMA gate reads a byte.
88:8E0C  16   8   PLD               ; Restore the actor direct page.
88:8E0D  16   8   PLP               ; Restore the saved M and X flags.
```

### 88:8E0E

Return to a byte-mode caller after PLP.

```asm
; Source    M   X   Instruction       Interpretation
88:8E0E   8   8   RTS               ; Status was restored from the calling cloak or entrance routine.
```

### 88:8E0F

Darken all sixteen working colors without underflow across channel boundaries.

```asm
; Source    M   X   Instruction       Interpretation
88:8E0F   8   8   PHP               ; Save flags.
88:8E10   8   8   PHD               ; Save the actor direct page.
88:8E11   8   8   REP #$20          ; Select 16-bit color operations.
88:8E13  16   8   SEP #$10          ; Use byte indexing.
88:8E15  16   8   LDA #$0000
88:8E18  16   8   TCD               ; Point D at zero-page scratch.
88:8E19  16   8   LDX #$1E          ; Begin on the last color.
88:8E1B  16   8   LDA $04A0,X
88:8E1E  16   8   AND #$001F
88:8E21  16   8   BEQ $88:8E24      ; Skip decrement for a zero red component.
88:8E23  16   8   DEC A
88:8E24  16   8   STA $00           ; Save the red result.
88:8E26  16   8   LDA $04A0,X
88:8E29  16   8   AND #$03E0
88:8E2C  16   8   BEQ $88:8E32      ; Skip subtraction for zero green.
88:8E2E  16   8   SEC
88:8E2F  16   8   SBC #$0020        ; Subtract one aligned green unit.
88:8E32  16   8   TSB $00           ; Merge green.
88:8E34  16   8   LDA $04A0,X
88:8E37  16   8   AND #$7C00
88:8E3A  16   8   BEQ $88:8E40      ; Skip subtraction for zero blue.
88:8E3C  16   8   SEC
88:8E3D  16   8   SBC #$0400        ; Subtract one aligned blue unit.
88:8E40  16   8   ORA $00
88:8E42  16   8   STA $04A0,X       ; Replace the working word with the merged result.
88:8E45  16   8   DEX
88:8E46  16   8   DEX
88:8E47  16   8   BPL $88:8E1B      ; Process each lower even byte offset through zero.
88:8E49  16   8   INC $00A1         ; Increment the transfer request with 16-bit A.
88:8E4C  16   8   PLD               ; Restore the actor direct page.
88:8E4D  16   8   PLP               ; Restore the caller status.
```

### 88:8E4E

Return to the byte-sized cloak caller.

```asm
; Source    M   X   Instruction       Interpretation
88:8E4E   8   8   RTS               ; PLP restored the caller state before this return.
```

### 80:8207

Palette update condition inside the display service.

```asm
; Source    M   X   Instruction       Interpretation
80:8207   8  16   LDA $A1           ; The low byte of the request is tested. REP #$10 at $80:81E3 widened the indexes.
80:8209   8  16   BEQ $80:8226      ; A zero request skips this DMA.
80:820B   8  16   STZ $2121         ; Reset the CGRAM address.
80:820E   8  16   LDA #$22
80:8210   8  16   STA $4301         ; Send to $2122.
80:8213   8  16   LDY #$0300
80:8216   8  16   STY $4302         ; Set the source low word to $0300.
80:8219   8  16   LDY #$0200
80:821C   8  16   STY $4305         ; Copy $0200 bytes, including the working palette.
80:821F   8  16   LDA #$01
80:8221   8  16   STA $420B         ; Launch the transfer on channel zero.
80:8224   8  16   STZ $A1           ; Clear only the request byte.
```

### 80:8262

Apply the color-math shadow registers.

```asm
; Source    M   X   Instruction       Interpretation
80:8262   8  16   LDA $C9           ; Load the source selection written by the boss. The same display service still has 16-bit indexes.
80:8264   8  16   STA $2130         ; Write CGWSEL.
80:8267   8  16   LDA $CA           ; Load the color operation mask.
80:8269   8  16   STA $2131         ; Write CGADSUB.
```

### 80:8281

Start the HDMA descriptor pass with channel seven.

```asm
; Source    M   X   Instruction       Interpretation
80:8281   8  16   SEP #$30          ; Force both widths to eight bits for the descriptor loop.
80:8283   8   8   STZ $C3           ; Clear the channel mask.
80:8285   8   8   LDX #$00
80:8287   8   8   LDY #$70          ; Offset $70 selects channel seven.
80:8289   8   8   LDA $0AA1,X       ; Load the active byte for the current descriptor.
80:828C   8   8   BNE $80:8291      ; Active slots program the channel.
80:828E   8   8   CLC               ; Inactive slots contribute a zero bit.
80:828F   8   8   BRA $80:82B6      ; Skip register writes for this slot.
```

### 80:8291

Map seven descriptors to channels seven through one and build the enable mask.

```asm
; Source    M   X   Instruction       Interpretation
80:8291   8   8   LDA $0AA2,X
80:8294   8   8   STA $4300,Y       ; Write the transfer mode.
80:8297   8   8   LDA $0AA3,X
80:829A   8   8   STA $4301,Y       ; Write the destination port.
80:829D   8   8   LDA $0AA4,X
80:82A0   8   8   STA $4302,Y       ; Install the table low byte.
80:82A3   8   8   LDA $0AA5,X
80:82A6   8   8   STA $4303,Y       ; Install the table high byte.
80:82A9   8   8   LDA $0AA6,X
80:82AC   8   8   STA $4304,Y       ; Install its source bank.
80:82AF   8   8   LDA $0AA7,X
80:82B2   8   8   STA $4307,Y       ; Install the indirect data bank.
80:82B5   8   8   SEC               ; An active slot contributes a set bit.
80:82B6   8   8   ROL $C3           ; Shift the active flag into the mask.
80:82B8   8   8   TXA
80:82B9   8   8   CLC
80:82BA   8   8   ADC #$07          ; Advance one seven-byte source record.
80:82BC   8   8   TAX
80:82BD   8   8   TYA
80:82BE   8   8   SEC
80:82BF   8   8   SBC #$10          ; Move down one hardware channel.
80:82C1   8   8   TAY
80:82C2   8   8   BNE $80:8289      ; Loop until the next channel would be zero.
80:82C4   8   8   CLC
80:82C5   8   8   ROL $C3           ; Shift in zero for channel zero, which is reserved by this pass.
80:82C7   8   8   RTS
```

### 80:83D9

Select the display update path.

```asm
; Source    M   X   Instruction       Interpretation
80:83D9   8   8   LDX #$04          ; Default to selector four with eight-bit index registers.
80:83DB   8   8   LDA $0BA5
80:83DE   8   8   BNE $80:83E8      ; If the override byte is nonzero retain selector four.
80:83E0   8   8   LDA $C2
80:83E2   8   8   STA $4200         ; Apply the interrupt enable shadow.
80:83E5   8   8   LDX $0BA1         ; Otherwise use the current display selector.
80:83E8   8   8   JMP ($83EB,X)     ; Dispatch by even byte offset into three program-bank words.
```

### 80:83F1

In display mode zero, enable configured HDMA channels and copy the working list.

```asm
; Source    M   X   Instruction       Interpretation
80:83F1   8   8   STZ $0BA2         ; Reset the display phase byte.
80:83F4   8   8   LDA #$60
80:83F6   8   8   STA $4207         ; Initialize the horizontal timing register.
80:83F9   8   8   STA $4209         ; Initialize the vertical timing register.
80:83FC   8   8   LDA $0B9D
80:83FF   8   8   ORA $0BA0
80:8402   8   8   BNE $80:8421      ; If either gate is nonzero bypass descriptor programming and list copying.
80:8404   8   8   JSR $81E3         ; The display service applies color registers and configures HDMA descriptors.
80:8407   8   8   JSR $82C8         ; Run the general graphics transfer service.
80:840A   8   8   LDA $C3           ; Read the completed mask.
80:840C   8   8   STA $420C         ; Write HDMAEN.
80:840F   8   8   BEQ $80:8421      ; No enabled channels means no table copy.
80:8411   8   8   REP #$30          ; Widen registers for the block move.
80:8413  16  16   LDX #$0B22        ; Start at the working list.
80:8416  16  16   LDY #$0AD2        ; Target the address installed in the descriptor.
80:8419  16  16   LDA #$004F        ; MVN copies A plus one, so $004F means 80 bytes.
80:841C  16  16   MVN $00,$00       ; Copy bank $00 to bank $00. The Chameleon list occupies only the first part.
80:841F  16  16   SEP #$30          ; Return to eight-bit widths.
80:8421   8   8   LDA $B3
80:8423   8   8   STA $2100         ; Restore the display brightness shadow.
80:8426   8   8   BRA $80:844D      ; Continue with the main and subscreen masks.
```

### 80:844D

Commit the main and subscreen masks.

```asm
; Source    M   X   Instruction       Interpretation
80:844D   8   8   LDA $C0
80:844F   8   8   STA $212C         ; Main-screen bits go to TM.
80:8452   8   8   LDA $C1           ; Read the mask switched between $02 and $00 by the boss.
80:8454   8   8   STA $212D         ; Write TS. This is separate from descriptor allocation and release.
80:8457   8   8   RTS
```

## Sources

- `docs/bosses/review/X1-StingChameleon.md`
- `docs/bosses/encounters/X1-StingChameleon.md`
- `MegaEDXCore/Research/mmx1-sting-chameleon.json`
- `XSharp.Bosses.X1/Controllers/StingChameleonControl.cs`
- `XSharp.Bosses.X1/Chameleon.cs`
- `XSharp.Tests/X1StingChameleonControlTests.cs`

## Open questions

- A consecutive-frame trace must test a live overlapping weapon on each reveal exit, including column $1B. Static control flow proves scan eligibility, not a hit, damage or the update on which an external weapon becomes active.
- The source review and existing test describe a one-update delay. Compare candidate availability, +$0E, +$27, +$30, +$37 and the actual calls to $84:9B43 and $84:9B03 before changing an existing gameplay regression. The hit-timer path can separately skip body contact.
- The mapping from the working HDMA list to the registers is static. Actual PPU timing, rendering, channel contention, a depleted descriptor list, layer composition and the two rooms have not been measured. No emulator or full-scene comparison was run.
- Hidden travel motion, damage resolution after an overlap, the full animation scripts and external code that may change palette or layer state are outside these blocks.
