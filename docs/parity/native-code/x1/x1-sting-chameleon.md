# X1 — Sting Chameleon cloak, reveal gates and scanline transfer

X1 USA SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Combat dispatch updates the action before testing +$37. Cloaking masks combat immediately, waits 32 updates, darkens on 32 odd ticks and spends 60 updates hidden before travel. Three reveal routes share a 32-step palette routine. When an exit clears +$37 the combat wrapper explicitly zeroes +$30 before the weapon helper reads it. A previous hidden value alone cannot delay this scan. Independent gates still apply. The distortion path uses seven 32-line indirect HDMA entries, a copied table and a repeated 32-word displacement period. Entry M/X are 8/8 from the byte-sized state dispatch, table strides and adjacent immediate loads. Explicit REP, SEP and status saves delimit wider operations. Hardware service snippets assume D = 0 and the low WRAM and I/O mirrors. The placement scanner admits type 3 ID $0A at $85:8A03 (file $028A03, stage $02) and $85:A36D (file $02A36D, stage $0B). The actor dispatcher at $80:F907 calls $88:853E (file $04053E) from $80:F9F9 with D=$0E68 and DBR=$86 in these runs. The admission and entrance use the same +$02 byte in different main states. The first visit consumes one count of 60. At visit 60 the main state becomes two and the scroll phase advances to one. Descent starts after 30 more calls and moves down 30 pixels in 60 visits. The appearance lasts another 90. Both original maps yield a landing at Y=414 on visit 263, animation changes on 279 and 451, 32 health additions on 452..514 every other call, a negative marker on 530 and a player release request on 531. The first weapon scan is on 532. The fixed camera, left edge plus 56 player X, player Y=399, $1F26=0 and one-based low-byte clock are test inputs. No player movement or PPU is simulated.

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
| Sting Chameleon direct page | +$0F | 1 | Animation marker. Landing waits for bit seven. The pose waits for any nonzero value. After the fill a newly negative marker arms the short-lived countdown. | `88:8698`, `88:86AB`, `88:86D5`, `88:86DD` |
| Sting Chameleon direct page | +$17 | 1 | Body pose index in bits zero through six. Bit seven does not affect the body selector but is consumed separately by the rain producer. | `88:871A`, `88:871C`, `88:871F` |
| Sting Chameleon direct page | +$1C | 2 | Up-positive vertical velocity in units of 1/256 pixel. $FF80 produces half a pixel downward per descent call. | `88:861D`, `88:8622`, `88:8653` |
| Sting Chameleon direct page | +$1E | 1 | Vertical acceleration. The fall starts with velocity zero and magnitude $40. | `88:8660`, `88:8669` |
| Sting Chameleon direct page | +$2B | 1 | Terrain result. The entrance needs bit two. Hidden diagonal travel ends on any nonzero result when the probe runs. | `88:8675`, `88:8677`, `88:8A31` |
| Sting Chameleon direct page | +$2F | 1 | Set to $FF before descent and cleared on landing. A later nonzero value selects airborne tongue contact. | `88:8565`, `88:8685` |
| Sting Chameleon direct page | +$3B | 1 | Saved byte from $1E89 before the stage layer change. | `88:8567`, `88:856A` |
| Low WRAM mirror | $1E90 | 2 | Layer word $0200 for stage $02 or $0100 for the stage $0B rematch. The stage threshold is nine. | `88:8581`, `88:8583`, `88:8585`, `88:8588` |
| Low WRAM mirror | $1F0E | 2 | Current boss slot address from D. Both controlled entries publish $0E68. | `88:8689`, `88:868A` |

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
| `88:85FC` | `0C 86` | `88` | `88:860C` | `88:85F5` | Entrance offset $00. Hover countdown. |
| `88:85FE` | `22 86` | `88` | `88:8622` | `88:85F5` | Entrance offset $02. Fixed descent. |
| `88:8602` | `69 86` | `88` | `88:8669` | `88:85F5` | Entrance offset $06. Gravity and floor. |
| `88:8604` | `94 86` | `88` | `88:8694` | `88:85F5` | Entrance offset $08. Landing script. |
| `88:8606` | `A7 86` | `88` | `88:86A7` | `88:85F5` | Entrance offset $0A. Pose marker. |
| `88:8608` | `B4 86` | `88` | `88:86B4` | `88:85F5` | Entrance offset $0C. Health increments. |
| `88:860A` | `D5 86` | `88` | `88:86D5` | `88:85F5` | Entrance offset $0E. Resume animation and release. |
| `88:8658` | `71 C7` | `86` | `86:C771` | `88:865A` | Entrance terrain descriptor. Only the suffix beginning at +5 has an observed read in the controlled fall. |
| `88:8A23` | `71 C7` | `86` | `86:C771` | `88:8A25` | Hidden travel uses the terrain descriptor even on timeout when the collision call is skipped. |
| `88:872B` | `51 C7` | `86` | `86:C751` | `88:872D` | Eight body records with signed center offsets and unsigned extents. The code scales the selected index by four. |
| `88:8D5C` | `AF C7` | `86` | `86:C7AF` | `88:8D5E` | Low word of the displacement base. A doubled phase is added before the indirect list is filled. |
| `88:8550` | `D3 AA 84` | encoded | `84:AAD3` | `88:854F` | Check completion before admission. |
| `88:8556` | `98 83 82` | encoded | `82:8398` | `88:8555` | Release the skipped boss. |
| `88:855A` | `E6 9F 84` | encoded | `84:9FE6` | `88:8559` | Request player lock. |
| `88:8672` | `BE 91 84` | encoded | `84:91BE` | `88:8671` | Floor and wall flags after gravity. |
| `88:8700` | `FE 9F 84` | encoded | `84:9FFE` | `88:86FF` | Release request. |
| `88:8A2E` | `BE 91 84` | encoded | `84:91BE` | `88:8A2D` | Same terrain reader on a live diagonal timer. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C71F` | `03471F` | `88:871F` | 50 | 1 | 1 | 50 | One byte per pose in the 22 scripts of animation group $23. All 50 lower-seven-bit values were also consumed at $88:871F with controlled body contacts. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:853E

Main state table in the program bank.

```asm
; Source    M   X   Instruction       Interpretation
88:853E   8   8   LDX $01           ; Load the even state offset from the actor direct page.
88:8540   8   8   JMP ($8543,X)     ; Four little-endian addresses follow the jump. No index bounds check here.
```

### 88:854B

Check the current stage only on the first admission visit.

```asm
; Source    M   X   Instruction       Interpretation
88:854B   8   8   LDA $02           ; Before main state two this byte doubles as the one-time latch.
88:854D   8   8   BNE $88:859C      ; Nonzero resumes the running countdown without checking clear status again.
88:854F   8   8   JSL $84AAD3       ; For stages below nine, test bit six of $1F86 + twice the stage. Higher stages return zero.
88:8553   8   8   BEQ $88:8559      ; Z set admits both a fresh stage $02 and the stage $0B rematch.
88:8555   8   8   JML $828398       ; On a completed stage $02 the helper increments $1F23 first. Tail-call slot release.
```

### 88:8559

Latch the player request and layer selection before the first countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:8559   8   8   JSL $849FE6       ; Write $1E to $0BAA and $0C16 and clear $0BAB.
88:855D   8   8   INC $02           ; Suppress re-entry into this setup.
88:855F   8   8   LDA #$3C
88:8561   8   8   STA $34           ; Seed 60 and fall through to the decrement.
88:8563   8   8   LDA #$FF
88:8565   8   8   STA $2F           ; Keep the airborne byte set until the floor bit arrives.
88:8567   8   8   LDA $1E89
88:856A   8   8   STA $3B           ; Preserve the incoming layer control byte.
88:856C   8   8   LDA #$0C
88:856E   8   8   STA $1E89         ; Replace it with $0C.
88:8571   8   8   LDA #$15
88:8573   8   8   STA $00C0         ; Main screen mask $15.
88:8576   8   8   REP #$20          ; Widen A. X stays eight bits for the stage comparison.
88:8578  16   8   STZ $1E8D         ; Clear the word at $1E8D.
88:857B  16   8   LDA #$0200
88:857E  16   8   LDX $1F7A
88:8581  16   8   CPX #$09
88:8583  16   8   BCC $88:8588      ; Carry clear retains $0200. The rematch substitutes $0100.
88:8585  16   8   LDA #$0100
88:8588  16   8   STA $1E90         ; Store the selected layer word before returning to byte mode.
88:858B  16   8   SEP #$20
88:858D   8   8   JSL $80E02E       ; Submit the layer request through the common long wrapper.
88:8591   8   8   LDA $1F26
88:8594   8   8   BEQ $88:859C      ; With $1F26 zero the probe reaches the countdown directly.
88:8596   8   8   LDA #$2E
88:8598   8   8   JSL $8087A2       ; The nonzero control stops at this command boundary.
88:859C   8   8   DEC $34           ; Visit one already ends at 59. Zero on visit 60 enters initialization.
88:859E   8   8   BEQ $88:85A1
88:85A0   8   8   RTL               ; Return to the actor dispatcher without the ordinary combat tail.
```

### 88:85A1

Enter main state two and prepare the palette initializer.

```asm
; Source    M   X   Instruction       Interpretation
88:85A1   8   8   JSL $82827D       ; Initialize the actor record from its ID. The common routine sets main state two.
88:85A5   8   8   STZ $02           ; The admission latch now serves as entrance table offset zero.
88:85A7   8   8   LDA #$04
88:85A9   8   8   STA $26           ; Set the local contact parameter to four.
88:85AB   8   8   STZ $33           ; No pending damage recovery.
88:85AD   8   8   LDA #$2B
88:85AF   8   8   STA $11           ; Install orientation and attributes $2B.
88:85B1   8   8   AND #$0E
88:85B3   8   8   STA $3A           ; Save the masked value $0A before clearing the working palette.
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

### 88:860C

Hold for 30 entrance visits and seed the vertical word.

```asm
; Source    M   X   Instruction       Interpretation
88:860C   8   8   DEC $34           ; The initial 30 first decrements on visit 61.
88:860E   8   8   BNE $88:8621
88:8610   8   8   LDA #$02
88:8612   8   8   STA $02           ; Entrance offset two starts movement next visit.
88:8614   8   8   LDA #$3C
88:8616   8   8   STA $34           ; 60 displacements follow.
88:8618   8   8   REP #$20
88:861A  16   8   LDA #$FF80
88:861D  16   8   STA $1C           ; Up-positive $FF80 moves the actor down half a pixel per call.
88:861F  16   8   SEP #$20
88:8621   8   8   RTS               ; Return to $88:85F8 via the indirect JSR.
```

### 88:8622

Descend with the current script before starting appearance.

```asm
; Source    M   X   Instruction       Interpretation
88:8622   8   8   JSL $82825D       ; Integrate the vertical word at fixed speed.
88:8626   8   8   JSL $848EEA       ; Advance animation each visit.
88:862A   8   8   DEC $34           ; The final displacement occurs before the zero test.
88:862C   8   8   BNE $88:863C
88:862E   8   8   LDA #$04
88:8630   8   8   STA $02           ; Select offset four for the brightening loop.
88:8632   8   8   LDA #$5A
88:8634   8   8   STA $34           ; Y=350 when the 90-visit hold begins.
88:8636   8   8   LDA #$76
88:8638   8   8   JSL $8088A2       ; Submit command $76 once at this transition.
88:863C   8   8   RTS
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

### 88:8669

Apply gravity and wait specifically for the floor flag.

```asm
; Source    M   X   Instruction       Interpretation
88:8669   8   8   JSL $8281E8       ; Move under acceleration +$1E.
88:866D   8   8   JSL $848EEA       ; Advance the fall script.
88:8671   8   8   JSL $8491BE       ; Use the terrain descriptor installed at $88:865A.
88:8675   8   8   LDA $2B
88:8677   8   8   AND #$04          ; Only bit two accepts landing here.
88:8679   8   8   BEQ $88:8693      ; Z set leaves the actor airborne.
88:867B   8   8   LDA #$08
88:867D   8   8   STA $02           ; Enter the landing animation branch.
88:867F   8   8   LDA #$06
88:8681   8   8   JSL $848F07       ; Select script six on the contact visit.
88:8685   8   8   STZ $2F           ; Clear the airborne selector.
88:8687   8   8   REP #$20
88:8689  16   8   TDC               ; Transfer the full direct page register into A.
88:868A  16   8   STA $1F0E         ; Publish the low WRAM actor address as the active boss.
88:868D  16   8   SEP #$20
88:868F   8   8   LDA #$80
88:8691   8   8   STA $27           ; Start with no low-seven-bit HP and the high bit set.
88:8693   8   8   RTS
```

### 88:8694

Wait for a negative landing marker before selecting script five.

```asm
; Source    M   X   Instruction       Interpretation
88:8694   8   8   JSL $848EEA       ; Read the updated marker after stepping the animation.
88:8698   8   8   LDA $0F
88:869A   8   8   BPL $88:86A6      ; Markers with bit seven clear continue waiting.
88:869C   8   8   LDA #$0A
88:869E   8   8   STA $02           ; Set offset $0A.
88:86A0   8   8   LDA #$05
88:86A2   8   8   JSL $848F07       ; Start script five on visit 279 in the two room controls.
88:86A6   8   8   RTS
```

### 88:86A7

Freeze the pose on its first nonzero marker.

```asm
; Source    M   X   Instruction       Interpretation
88:86A7   8   8   JSL $848EEA       ; This branch advances script five.
88:86AB   8   8   LDA $0F
88:86AD   8   8   BEQ $88:86B3      ; Test Z rather than the sign used by the preceding branch.
88:86AF   8   8   LDA #$0C
88:86B1   8   8   STA $02           ; Select health fill for the next call. The old timer is zero.
88:86B3   8   8   RTS
```

### 88:86B4

Fill the low seven health bits on odd local counts.

```asm
; Source    M   X   Instruction       Interpretation
88:86B4   8   8   INC $34           ; Increment a private counter before testing parity.
88:86B6   8   8   LDA $34
88:86B8   8   8   LSR A             ; Shift the local low bit into carry.
88:86B9   8   8   BCC $88:86D0      ; Even counts skip the increment but still set the high bit.
88:86BB   8   8   LDA #$0C
88:86BD   8   8   JSL $8088CD       ; Queue command $0C on an increment visit.
88:86C1   8   8   LDA $27
88:86C3   8   8   AND #$7F          ; Remove bit seven before adding one.
88:86C5   8   8   INC A
88:86C6   8   8   STA $27
88:86C8   8   8   CMP #$20
88:86CA   8   8   BCC $88:86D0      ; Unsigned HP below 32 stays in the fill.
88:86CC   8   8   LDA #$0E
88:86CE   8   8   STA $02           ; Local count 63 enters the resumption branch.
88:86D0   8   8   LDA #$80
88:86D2   8   8   TSB $27           ; Restore bit seven on both paths.
88:86D4   8   8   RTS
```

### 88:86D5

Distinguish a new negative marker from one present at entry.

```asm
; Source    M   X   Instruction       Interpretation
88:86D5   8   8   LDA $0F
88:86D7   8   8   BMI $88:86F1      ; A pre-existing negative marker bypasses the animation call.
88:86D9   8   8   JSL $848EEA       ; Resume the script after the health fill.
88:86DD   8   8   LDA $0F
88:86DF   8   8   BPL $88:86F0      ; A still nonnegative marker returns without arming the timer.
88:86E1   8   8   LDA #$1E
88:86E3   8   8   STA $34           ; A newly negative marker writes 30 on visit 530.
88:86E5   8   8   LDA $1F26
88:86E8   8   8   BEQ $88:86F0      ; Zero suppresses the optional request.
88:86EA   8   8   LDA #$1E
88:86EC   8   8   JSL $8087A2       ; Command boundary for the nonzero mode.
88:86F0   8   8   RTS
```

### 88:86F1

Release the player on a nonzero post-decrement.

```asm
; Source    M   X   Instruction       Interpretation
88:86F1   8   8   DEC $34           ; The first post-marker visit decrements 30 to 29.
88:86F3   8   8   BEQ $88:8709      ; Z set would return without changing phase. The traced nonzero path continues immediately.
88:86F5   8   8   LDA #$04
88:86F7   8   8   STA $01           ; Enter combat on visit 531. The first combat call is 532.
88:86F9   8   8   STZ $02           ; Reset the outer action offset.
88:86FB   8   8   STZ $03           ; Reset the nested action offset.
88:86FD   8   8   STZ $37           ; Allow combat checks.
88:86FF   8   8   JSL $849FFE       ; Submit the player release request.
88:8703   8   8   LDA #$00
88:8705   8   8   JSL $848F07       ; Select script zero before the entrance tail returns.
88:8709   8   8   RTS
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

### 88:8A18

Hidden diagonal travel checks the terrain only before timeout.

```asm
; Source    M   X   Instruction       Interpretation
88:8A18   8   8   JSL $82820A       ; Integrate both velocity words even on the terminal visit.
88:8A1C   8   8   JSL $848EEA       ; Advance animation before selecting the movement geometry.
88:8A20   8   8   REP #$20
88:8A22  16   8   LDA #$C771
88:8A25  16   8   STA $20           ; Use the same $86:C771 base as the entrance fall.
88:8A27  16   8   SEP #$20
88:8A29   8   8   DEC $34           ; Decrement after motion and before terrain.
88:8A2B   8   8   BEQ $88:8A35      ; A starting timer of one skips correction. At Y=413 and velocity $FE00 this ends at Y=415.
88:8A2D   8   8   JSL $8491BE       ; With timer two the same movement is corrected to Y=414 and flags four.
88:8A31   8   8   LDA $2B
88:8A33   8   8   BEQ $88:8A43      ; Any nonzero flag ends travel. No contact and a live timer keep moving.
88:8A35   8   8   LDA #$04
88:8A37   8   8   STA $03           ; Enter nested step four while +$37 still masks contact.
88:8A39   8   8   LDA #$20
88:8A3B   8   8   STA $34           ; Wait 32 calls.
88:8A3D   8   8   LDA #$76
88:8A3F   8   8   JSL $8088A2       ; Submit command $76 for timeout or impact.
88:8A43   8   8   RTS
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

## Sources

- `docs/bosses/review/X1-StingChameleon.md`
- `docs/bosses/encounters/X1-StingChameleon.md`
- `MegaEDXCore/Research/mmx1-sting-chameleon.json`
- `XSharp.Bosses.X1/Controllers/StingChameleonControl.cs`
- `XSharp.Bosses.X1/Chameleon.cs`
- `XSharp.Tests/X1StingChameleonControlTests.cs`
- `tools/parity/test_x1_chameleon_tables.py`
- `tools/parity/native_x1_chameleon_tables.py`
- `tools/parity/test_x1_boss_victory.py`
- `tools/parity/test_x1_bank80_successors.py`
- `XSharp.Bosses.X1/Controllers/ChameleonContact.cs`
- `XSharp.Tests/X1ChameleonAtlasTests.cs`

## Open questions

- Regression case. Seed a visible ID 0 pellet at (8144,320) with descriptor $BE1D and player life 16. From action $04 and steps $06, $0C or $10 the exits at $88:8A67, $88:8ADA and $88:8AE4 each reach $88:873B and $84:9B43 on the same call. HP becomes $9F and recovery ends the call at 59. The timed exits also have a preceding hidden control with no scan. The injected action and pellet do not establish the live positioning of a column $1B weapon.
- StingChameleonControl.Step in the historical XSharp tree uses wasHidden and the old column test delays eligibility. Revision cd6a24c2 tests the updated Hidden alone and gates BodyContact on the low two hit-timer bits. That source change agrees with the native gate order. Test actual weapon and player scheduling independently. Move(input, false, Timer != 1) matches the timeout branch at $88:8A2B.
- The CPU fills and copies seven indirect 32-line headers. Channel 7 publishes mode $42 to $210F with source $00:0AD2 and bank $86. The first 32 publications span all phases. Phase 24 persists across visits 531 and 532. Only the first 63 words starting at $86:C7AF fall inside these requests. Their 126 bytes are separate from CPU reads in native_x1_chameleon_tables. The final nominal word, actual HDMA fetches, scanline timing and pixel composition remain unverified.
- With seven descriptors forced busy the allocation uses $0AD2 as a temporary eighth entry. The publisher overwrites that record and the expected configuration is absent from the seven published channels. Natural exhaustion is unproven. A nonzero $1F26 control stops at the call boundary $80:87A2.
- The group $23 test takes each of 50 distinct poses through the visible body tail with both facing bits and both +$17 marker states. All eight four-byte bodies are read. This does not establish that every pose is normally vulnerable. The terrain pointer $C771 yields CPU reads at $86:C776..C77A only. No match for the complete 50-byte selector, 32-byte body, 36-byte tongue or projected 126-byte displacement range occurs in either reviewed X2 or X3 image. No cross-title behavioral identity is implied.
