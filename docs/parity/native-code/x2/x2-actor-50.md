# X2 — Batton Bone wake range, pursuit and ceiling return

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The $80:FB8E directory maps type 3 ID $50 to $2A:CB67. EnemyExtractor calls it Batton Bone and the X2 fallback in BaseEngine selects BattonBoneG. All 27 placements have parameter zero. This controller uses its initial integer position as a fixed home. A living player within 95 horizontal pixels can wake it regardless of vertical distance. The pursuit samples a quantized bearing once per five movement visits. Exceeding the home rectangle causes unconditional ascent. While still inside, counter expiry or a fall in player HP during the contact service initiates a separate ascent that searches for a ceiling, rests and rearms. Incoming weapon resolution follows the selected action. Camera loss and defeat schedule cleanup on the next ordinary dispatch.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0D18 | 960 | Fifteen slots, stride $40, ending before $10D8. Each occupied record becomes the direct page for one scan step. | `80:D1C3`, `80:D1C6`, `80:D1D8`, `80:D1DB` |
| Type 3 slot | +$00 | 1 | Nonzero activates the ordinary scan. The cleanup word store clears both activation and lifecycle. | `80:D1C9`, `00:DB5E` |
| Type 3 slot | +$01 | 1 | Even lifecycle offset 0 for initialization, 2 for active control, 4 for deferred cleanup and 6 for the externally selectable output-only path. | `2A:CB67`, `2A:CBA1`, `2A:CBE5` |
| Type 3 slot | +$02 | 1 | Action offsets 0 for idle, 2 for pursuit, 4 for the return search and 6 for continued upward departure. | `2A:CBA3`, `2A:CBC4`, `2A:CC32`, `2A:CC99`, `2A:CD06` |
| Type 3 slot | +$03 | 1 | Idle phase 0 installs the shape and 2 tests distance. Pursuit uses 0 for opening and nonzero for flight. Return phases 0, 2 and 4 search, contact and wait. | `2A:CBF0`, `2A:CC0A`, `2A:CC37`, `2A:CC59`, `2A:CCA9`, `2A:CCDE`, `2A:CCFF` |
| Type 3 slot | +$05 | 2 | Integer X. The shared movement call updates 16.8 X including the preceding fractional byte. | `2A:CB91`, `2A:CC17`, `2A:CD5B`, `2A:CD43` |
| Type 3 slot | +$08 | 2 | Integer screen Y. The movement call subtracts signed upward velocity from the 16.8 coordinate starting at +$07. | `2A:CB95`, `2A:CD6C`, `2A:CCB8`, `2A:CD0F` |
| Type 3 slot | +$0A | 1 | ID $50 selects the type 3 directory and ID-based family metadata. | `80:D221`, `00:DA2A` |
| Type 3 slot | +$0C | 2 | Optional bank $7E status offset. A nonzero link is cleared at cleanup, before clearing slot headers. | `00:DB4F`, `00:DB58` |
| Type 3 slot | +$0E | 1 | Activity and output flags. The ordinary dispatcher clears bit 7. A zero byte suppresses the reviewed outgoing and incoming checks. | `80:D21F`, `08:D758`, `08:D7A8` |
| Type 3 slot | +$0F | 1 | Current sequence flags. Bit 7 is checked only while opening, after the advance call. | `2A:CC3F`, `2A:CC41`, `08:C6CD` |
| Type 3 slot | +$11 | 1 | Current attributes. Active visits OR the saved mask, then a positive weapon result clears bits 1 to 3. | `2A:CB78`, `2A:CBB0`, `2A:CBD3` |
| Type 3 slot | +$12 | 1 | Output group two from a left shift of one. | `2A:CB8C`, `2A:CB8D` |
| Type 3 slot | +$16 | 1 | Family $92 selected using enemy ID $50 and table $06:A34D. | `00:DA2F`, `00:DA32` |
| Type 3 slot | +$1A | 2 | Signed horizontal speed with eight fractional bits. Updated only on steering visits and cleared before ascent. | `2A:CD37`, `2A:CC9F` |
| Type 3 slot | +$1C | 2 | Signed upward speed with eight fractional bits. $0200 produces a two-pixel upward step. | `2A:CD3F`, `2A:CCA4` |
| Type 3 slot | +$1E | 2 | Two acceleration bytes cleared on initialization. | `2A:CB9B`, `2A:CB9D` |
| Type 3 slot | +$20 | 2 | Contact shape offset in bank $06. $D7E7 has base X,Y offsets +1,-2 and half-extents 6,9. $D7F1 uses 0,-3 and half-extents 8,7. Return does not replace the latter until idle setup. | `2A:CC04`, `2A:CC4E`, `08:D76E`, `08:D7BB` |
| Type 3 slot | +$26 | 1 | Base contact damage is one. Player damage processing has separate conditions. | `2A:CB82`, `2A:CBB9` |
| Type 3 slot | +$27 | 1 | Three HP initially. The weapon test masks the high status bit before checking for zero. | `2A:CB7E`, `08:D754`, `08:D79C`, `08:D7A0` |
| Type 3 slot | +$28 | 1 | Damage row one. Its relative word at $06:F3A6 selects the byte array at $06:F40A, indexed by the weapon ID. | `2A:CB86`, `08:DAB2`, `08:DAB9`, `08:DAD4` |
| Type 3 slot | +$29 | 2 | Signed offset pair for terrain probes. X stays zero, Y is -40 then -24. | `2A:CCBC`, `2A:CCC0`, `2A:CCCC` |
| Type 3 slot | +$2B | 1 | Upper contact bit $08 after terrain resolution controls transition to rest. | `2A:CCED`, `2A:CCEF` |
| Type 3 slot | +$2F | 1 | Initialized to one. No further direct read in this controller. | `2A:CB8A` |
| Type 3 slot | +$33 | 1 | Initial attribute mask reapplied with TSB rather than a full byte replacement. | `2A:CB7A`, `2A:CBAE`, `2A:CD18` |
| Type 3 slot | +$34 | 1 | Steering delay resets to four on signed underflow. During rest it becomes a 60-visit countdown. | `2A:CC57`, `2A:CD20`, `2A:CD26`, `2A:CCFB`, `2A:CD02` |
| Type 3 slot | +$35 | 1 | Masked player HP before contact. A strict decrease selects return when the home test succeeds and time remains. | `2A:CBB7`, `2A:CC86`, `2A:CC8A`, `2A:CC8E` |
| Type 3 slot | +$36 | 1 | Masked HP after contact. Zero blocks waking. The pursuit compares both samples. | `2A:CBC2`, `2A:CC26`, `2A:CC8A` |
| Type 3 slot | +$37 | 2 | 600 eligible in-bounds pursuit visits. Expiry is tested before movement, so at most 599 steering or movement visits occur. This permits at most 120 new bearings. | `2A:CC53`, `2A:CC80`, `2A:CC84` |
| Type 3 slot | +$39 | 2 | Home X captured at initialization. A magnitude of at least 256 selects departure. | `2A:CB93`, `2A:CC6E`, `2A:CD5E` |
| Type 3 slot | +$3B | 2 | Home Y captured at initialization. The departure threshold is 160. The return path does not overwrite home. | `2A:CB97`, `2A:CC73`, `2A:CD6F` |
| Low WRAM | $09FF | 1 | Low seven bits give player HP. The contact service can set status bit 7 even when the numeric value reaches zero. | `2A:CBB2`, `2A:CBBD`, `08:D9E9`, `08:D9FF` |
| Low WRAM | $0000 | 8 | Four words used first as X and Y limits and home coordinates. Steering reuses them for actor and player positions. The signed shift reuses the first pair. | `2A:CC65`, `2A:CC6B`, `2A:CC70`, `2A:CC75`, `08:DD6F`, `08:DD74`, `08:DD7A`, `08:DD80`, `2A:CD48`, `2A:CD4E` |
| Bank $06 | $B04F | 61 | Sparse sector lookup. The eight octant bases are multiples of eight through $38. Bins 0 to 4 give 40 referenced cells within a 61-byte span. The other positions are not classified. | `08:DDA2`, `08:DDB7`, `08:DDCB`, `08:DDDB`, `08:DDF1` |
| Bank $06 | $F324 | 128 | 32 sector pairs at stride four. Read signed X then upward Y and halve each by arithmetic shift. Sector 0 is up, 8 right, 16 down and 24 left. Sector 4 uses +180,+180 and sector 20 uses -181,-181 after halving. | `2A:CD31`, `2A:CD39`, `2A:CD54`, `2A:CD55` |
| Bank $06 | $B0BE | 8 | Eight weights for the selected row at $B096 plus 5 times 8. Nonzero weights occur at buckets 0, 3 and 4. | `2A:CBDF`, `08:E000`, `08:E006` |
| Bank $2F | $F0A2 | 3 | Opening selector one is a three-byte record with duration eight and flag $80. Its first advance leaves seven and retains that flag, so entering the flight phase does not require eight opening visits. | `2A:CC2C`, `08:C677`, `08:C679`, `2A:CC3B`, `2A:CC41` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC2E` | `EA FD` | `80` | `80:FDEA` | `80:D225` | ID $50 uses the word at $FB8E + $A0. The mirror is expressed in bank $80 to match the recorded directory. |
| `2A:CB6C` | `74 CB` | `2A` | `2A:CB74` | `2A:CB69` | Offset $00. Initialize the body. |
| `2A:CB6E` | `A8 CB` | `2A` | `2A:CBA8` | `2A:CB69` | Offset $02. Process the active state. |
| `2A:CB70` | `14 CD` | `2A` | `2A:CD14` | `2A:CB69` | Offset $04. Clear the linked slot. |
| `2A:CB72` | `18 CD` | `2A` | `2A:CD18` | `2A:CB69` | Offset $06. Submit only. |
| `2A:CBE8` | `F0 CB` | `2A` | `2A:CBF0` | `2A:CBC6` | Offset $00. Idle and wake. |
| `2A:CBEA` | `37 CC` | `2A` | `2A:CC37` | `2A:CBC6` | Offset $02. Opening and pursuit. |
| `2A:CBEC` | `A9 CC` | `2A` | `2A:CCA9` | `2A:CBC6` | Offset $04. Ceiling search and rest. |
| `2A:CBEE` | `0B CD` | `2A` | `2A:CD0B` | `2A:CBC6` | Offset $06. Upward departure. |
| `2A:CBF5` | `F9 CB` | `2A` | `2A:CBF9` | `2A:CBF2` | Offset $00. Install resting shape. |
| `2A:CBF7` | `0D CC` | `2A` | `2A:CC0D` | `2A:CBF2` | Offset $02. Test proximity. |
| `2A:CCAE` | `B4 CC` | `2A` | `2A:CCB4` | `2A:CCAB` | Offset $00. Move and probe twice. |
| `2A:CCB0` | `E1 CC` | `2A` | `2A:CCE1` | `2A:CCAB` | Offset $02. Move until ceiling contact. |
| `2A:CCB2` | `02 CD` | `2A` | `2A:CD02` | `2A:CCAB` | Offset $04. Wait before resetting. |
| `2A:CC02` | `E7 D7` | `06` | `06:D7E7` | `2A:CC01` | Resting contact descriptor. The immediate word is stored at +$20 and used under data bank $06. |
| `2A:CC4C` | `F1 D7` | `06` | `06:D7F1` | `2A:CC4B` | Airborne contact descriptor under the same data bank. |
| `2F:A1B6` | `86 F0 2F` | encoded | `2F:F086` | `08:C6A5` | Family $92 uses the low word here and the next bank byte at $08:C6AD. The resolved table is $2F:F086. |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | Bucket 0. Return without allocating. |
| `08:E013` | `21 E0` | `08` | `08:E021` | `08:E00A` | Bucket 3. Select ID one with parameter one. |
| `08:E015` | `1D E0` | `08` | `08:E01D` | `08:E00A` | Bucket 4. Select ID one with parameter zero. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Dispatch the current slot. |
| `80:FDEB` | `67 CB 2A` | encoded | `2A:CB67` | `80:FDEA` | Call the long controller with byte A and indexes. |
| `2A:CB75` | `22 DA 00` | encoded | `00:DA22` | `2A:CB74` | Common setup selects family $92 for ID $50, initializes attributes and clears both speeds. |
| `2A:CBA9` | `13 D8 00` | encoded | `00:D813` | `2A:CBA8` | Test wrapped camera-relative X in [-64,319] and Y in [-64,287]. Carry set means outside. |
| `2A:CBBA` | `52 D7 08` | encoded | `08:D752` | `2A:CBB9` | Run the contact service before movement using the existing shape and activity. |
| `2A:CBCA` | `9A D7 08` | encoded | `08:D79A` | `2A:CBC9` | Test incoming weapons after any position or shape change. |
| `2A:CBD6` | `59 D8 00` | encoded | `00:D859` | `2A:CBD5` | Use the common camera and output routine. |
| `2A:CBDA` | `F0 E0 08` | encoded | `08:E0F0` | `2A:CBD9` | Request the common defeat effect. |
| `2A:CBE0` | `F5 DF 08` | encoded | `08:DFF5` | `2A:CBDF` | Invoke the weighted item selector with row five. |
| `2A:CBFC` | `90 C6 08` | encoded | `08:C690` | `2A:CBFB` | Select sequence zero. |
| `2A:CC0E` | `73 C6 08` | encoded | `08:C673` | `2A:CC0D` | Advance the current sequence before checking the player. |
| `2A:CC2D` | `90 C6 08` | encoded | `08:C690` | `2A:CC2C` | Select opening sequence one. |
| `2A:CC3C` | `73 C6 08` | encoded | `08:C673` | `2A:CC3B` | Advance first. |
| `2A:CC46` | `90 C6 08` | encoded | `08:C690` | `2A:CC45` | Select sequence two. |
| `2A:CC5D` | `73 C6 08` | encoded | `08:C673` | `2A:CC5C` | Advance during pursuit. |
| `2A:CC79` | `59 CD 2A` | encoded | `2A:CD59` | `2A:CC78` | Test the current position relative to home. This helper returns byte A and carry. |
| `2A:CC91` | `20 CD` | `2A` | `2A:CD20` | `2A:CC90` | Tail-call the steering helper. Its RTS returns to the common hit check. |
| `2A:CCB5` | `73 C6 08` | encoded | `08:C673` | `2A:CCB4` | Advance sequence two. |
| `2A:CCB9` | `AF D9 00` | encoded | `00:D9AF` | `2A:CCB8` | Move upward first. |
| `2A:CCC3` | `5C CB 08` | encoded | `08:CB5C` | `2A:CCC2` | Read the terrain byte. |
| `2A:CCCF` | `5C CB 08` | encoded | `08:CB5C` | `2A:CCCE` | Sample the nearer point. |
| `2A:CCD9` | `90 C6 08` | encoded | `08:C690` | `2A:CCD8` | Select sequence one after both samples qualify. |
| `2A:CCE2` | `73 C6 08` | encoded | `08:C673` | `2A:CCE1` | Advance the selected sequence. |
| `2A:CCE6` | `AF D9 00` | encoded | `00:D9AF` | `2A:CCE5` | Integrate upward speed. |
| `2A:CCEA` | `5E CD 08` | encoded | `08:CD5E` | `2A:CCE9` | Refresh terrain contact flags. |
| `2A:CCF6` | `90 C6 08` | encoded | `08:C690` | `2A:CCF5` | Install sequence zero. |
| `2A:CD0C` | `73 C6 08` | encoded | `08:C673` | `2A:CD0B` | Advance animation. |
| `2A:CD10` | `AF D9 00` | encoded | `00:D9AF` | `2A:CD0F` | Move upward. The next common update can still cull or damage the actor. |
| `2A:CD15` | `4B DB 00` | encoded | `00:DB4B` | `2A:CD14` | Clear a nonzero linked WRAM marker and selected words of this slot. |
| `2A:CD1D` | `59 D8 00` | encoded | `00:D859` | `2A:CD1C` | Request output without the normal action or contact checks. |
| `2A:CD29` | `6A DD 08` | encoded | `08:DD6A` | `2A:CD28` | Obtain a sector from integer body and player coordinates. |
| `2A:CD35` | `48 CD` | `2A` | `2A:CD48` | `2A:CD34` | Arithmetic half with sign restored. |
| `2A:CD3D` | `48 CD` | `2A` | `2A:CD48` | `2A:CD3C` | Apply the same rounding. |
| `2A:CD44` | `AF D9 00` | encoded | `00:D9AF` | `2A:CD43` | Add X and subtract upward Y from the 16.8 coordinates, even on visits without a refresh. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Test overlap with the current actor shape. |
| `08:D775` | `63 D9` | `08` | `08:D963` | `08:D774` | Enter ordinary player damage on overlap. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Check the current shape against the weapon. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Resolve a hit using the current response row. |
| `08:DFFB` | `42 CB 08` | encoded | `08:CB42` | `08:DFFA` | Obtain one byte from the common generator. |
| `08:E024` | `CB DF` | `08` | `08:DFCB` | `08:E023` | Tail-call the type 0 allocator wrapper. |
| `08:DFD1` | `7D DA 00` | encoded | `00:DA7D` | `08:DFD0` | Request a type 0 slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Ordinary type 3 scan in the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Start at $0D18.
80:D1C6  16   8   TCD               ; Select the slot as direct page.
80:D1C7  16   8   SEP #$30          ; Use byte A and indexes.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip inactive slots.
80:D1CD   8   8   JSR $D211         ; Dispatch the current slot.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A changed global gate diverts later work.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance 64 bytes.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Continue below $10D8. Fifteen enemy slots fit.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

The ID byte selects a same-bank code bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save the incoming integer X.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save Y.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the previous high output bit while keeping the low bits.
80:D221   8   8   LDA $0A           ; Read event ID $50 in byte mode.
80:D223   8   8   ASL A             ; Double the ID to $A0.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Add $A0 to $FB8E for the word at $80:FC2E.
```

### 80:FDEA

Event $50 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FDEA   8   8   JSL $2ACB67       ; Call the long controller with byte A and indexes.
80:FDEE   8   8   RTS               ; Return to the ordinary slot loop.
```

### 2A:CB67

Four lifecycle words in the controller program bank.

```asm
; Source    M   X   Instruction       Interpretation
2A:CB67   8   8   LDX $01           ; Read byte offset from main state.
2A:CB69   8   8   JMP ($CB6C,X)     ; Offsets 0, 2, 4 and 6 select initialization, update, cleanup and output only.
```

### 2A:CB74

Initialize values and keep a fixed reference position. No wake check runs here.

```asm
; Source    M   X   Instruction       Interpretation
2A:CB74   8   8   JSL $00DA22       ; Common setup selects family $92 for ID $50, initializes attributes and clears both speeds.
2A:CB78   8   8   LDA $11           ; Read the resulting attribute byte.
2A:CB7A   8   8   STA $33           ; Save it for later merges.
2A:CB7C   8   8   LDA #$03
2A:CB7E   8   8   STA $27           ; Initialize three HP.
2A:CB80   8   8   LDA #$01
2A:CB82   8   8   STA $26           ; Set contact value one.
2A:CB84   8   8   LDA #$01
2A:CB86   8   8   STA $28           ; Select response row one.
2A:CB88   8   8   LDA #$01
2A:CB8A   8   8   STA $2F           ; Set this local flag. Its downstream meaning is unresolved.
2A:CB8C   8   8   ASL A
2A:CB8D   8   8   STA $12           ; Store output group two.
2A:CB8F   8   8   REP #$20
2A:CB91  16   8   LDA $05
2A:CB93  16   8   STA $39           ; Save integer home X.
2A:CB95  16   8   LDA $08
2A:CB97  16   8   STA $3B           ; Save integer home Y.
2A:CB99  16   8   SEP #$20
2A:CB9B   8   8   STZ $1F           ; Clear the second acceleration byte.
2A:CB9D   8   8   STZ $1E           ; Clear the first acceleration byte.
2A:CB9F   8   8   LDA #$02
2A:CBA1   8   8   STA $01           ; Enter lifecycle two.
2A:CBA3   8   8   STZ $02           ; Choose idle action.
2A:CBA5   8   8   STZ $03           ; Choose its setup phase.
2A:CBA7   8   8   RTL
```

### 2A:CBA8

Resolve camera, outgoing contact, action and incoming weapon contact in that order.

```asm
; Source    M   X   Instruction       Interpretation
2A:CBA8   8   8   JSL $00D813       ; Test wrapped camera-relative X in [-64,319] and Y in [-64,287]. Carry set means outside.
2A:CBAC   8   8   BCS $2A:CBE3      ; Schedule retirement before any contact or movement on failure.
2A:CBAE   8   8   LDA $33
2A:CBB0   8   8   TSB $11           ; Merge the saved attributes without clearing other bits.
2A:CBB2   8   8   LDA $09FF
2A:CBB5   8   8   AND #$7F          ; Ignore player HP bit 7.
2A:CBB7   8   8   STA $35           ; Keep the pre-contact low seven bits.
2A:CBB9   8   8   JSL $08D752       ; Run the contact service before movement using the existing shape and activity.
2A:CBBD   8   8   LDA $09FF
2A:CBC0   8   8   AND #$7F          ; Mask the updated HP the same way.
2A:CBC2   8   8   STA $36           ; Save the second sample for wake and escape decisions.
2A:CBC4   8   8   LDX $02           ; Read the action offset.
2A:CBC6   8   8   JSR ($CBE8,X)     ; Execute one action using the four-word table.
2A:CBC9   8   8   JSL $08D79A       ; Test incoming weapons after any position or shape change.
2A:CBCD   8   8   BEQ $2A:CBD5      ; Zero submits directly.
2A:CBCF   8   8   BMI $2A:CBD9      ; A negative result runs the defeat path.
2A:CBD1   8   8   LDA #$0E
2A:CBD3   8   8   TRB $11           ; A positive result clears attribute bits 1 to 3.
2A:CBD5   8   8   JML $00D859       ; Use the common camera and output routine.
```

### 2A:CBD9

Defeat requests precede delayed cleanup.

```asm
; Source    M   X   Instruction       Interpretation
2A:CBD9   8   8   JSL $08E0F0       ; Request the common defeat effect.
2A:CBDD   8   8   LDA #$05
2A:CBDF   8   8   JSL $08DFF5       ; Invoke the weighted item selector with row five.
2A:CBE3   8   8   LDA #$04          ; Camera rejection joins here without those requests.
2A:CBE5   8   8   STA $01           ; Set lifecycle four. Actual release is deferred.
2A:CBE7   8   8   RTL
```

### 2A:CBF0

Idle phase table.

```asm
; Source    M   X   Instruction       Interpretation
2A:CBF0   8   8   LDX $03           ; Read the current phase offset.
2A:CBF2   8   8   JMP ($CBF5,X)     ; Offset zero initializes the hanging state and two checks proximity.
```

### 2A:CBF9

Install the resting sequence and shape before testing distance on later visits.

```asm
; Source    M   X   Instruction       Interpretation
2A:CBF9   8   8   LDA #$00
2A:CBFB   8   8   JSL $08C690       ; Select sequence zero.
2A:CBFF   8   8   REP #$20
2A:CC01  16   8   LDA #$D7E7        ; Use the short descriptor address in the inherited data bank.
2A:CC04  16   8   STA $20           ; Store the resting shape.
2A:CC06  16   8   SEP #$20
2A:CC08   8   8   LDA #$02
2A:CC0A   8   8   STA $03           ; Select the proximity loop.
2A:CC0C   8   8   RTS               ; No countdown is initialized here.
```

### 2A:CC0D

Wake from horizontal proximity to a living player.

```asm
; Source    M   X   Instruction       Interpretation
2A:CC0D   8   8   JSL $08C673       ; Advance the current sequence before checking the player.
2A:CC11   8   8   REP #$20
2A:CC13  16   8   LDA $09DD         ; Read integer player X.
2A:CC16  16   8   SEC
2A:CC17  16   8   SBC $05           ; Subtract the current body X, not home X.
2A:CC19  16   8   BPL $2A:CC1F      ; Keep nonnegative differences.
2A:CC1B  16   8   EOR #$FFFF        ; Invert and increment for a negative difference.
2A:CC1E  16   8   INC A
2A:CC1F  16   8   CMP #$0060        ; Compare magnitude to 96 as a word.
2A:CC22  16   8   SEP #$20
2A:CC24   8   8   BCS $2A:CC36      ; Equality or greater stays idle.
2A:CC26   8   8   LDA $36           ; Load masked HP after contact.
2A:CC28   8   8   BEQ $2A:CC36      ; Zero keeps the body idle.
2A:CC2A   8   8   LDA #$01
2A:CC2C   8   8   JSL $08C690       ; Select opening sequence one.
2A:CC30   8   8   LDA #$02
2A:CC32   8   8   STA $02           ; Switch to pursuit action.
2A:CC34   8   8   STZ $03           ; Reset its phase to zero.
2A:CC36   8   8   RTS
```

### 2A:CC37

Wait for the post-advance marker before enabling motion.

```asm
; Source    M   X   Instruction       Interpretation
2A:CC37   8   8   LDA $03
2A:CC39   8   8   BNE $2A:CC5C      ; Nonzero phase skips opening.
2A:CC3B   8   8   JSL $08C673       ; Advance first.
2A:CC3F   8   8   LDA $0F
2A:CC41   8   8   BPL $2A:CC5B      ; A clear high bit means keep waiting.
2A:CC43   8   8   LDA #$02
2A:CC45   8   8   JSL $08C690       ; Select sequence two.
2A:CC49   8   8   REP #$20
2A:CC4B  16   8   LDA #$D7F1        ; Load the flying shape address.
2A:CC4E  16   8   STA $20           ; Replace the resting shape.
2A:CC50  16   8   LDA #$0258
2A:CC53  16   8   STA $37           ; Start a word counter at 600.
2A:CC55  16   8   SEP #$20
2A:CC57   8   8   STZ $34           ; Clear the bearing delay so the next DEC underflows.
2A:CC59   8   8   INC $03           ; Mark pursuit initialized.
2A:CC5B   8   8   RTS               ; This visit has no displacement.
```

### 2A:CC5C

Prepare the home test in absolute low-memory scratch.

```asm
; Source    M   X   Instruction       Interpretation
2A:CC5C   8   8   JSL $08C673       ; Advance during pursuit.
2A:CC60   8   8   REP #$20
2A:CC62  16   8   LDA #$0100
2A:CC65  16   8   STA $0000         ; Store the horizontal limit 256.
2A:CC68  16   8   LDA #$00A0
2A:CC6B  16   8   STA $0002         ; Store the vertical limit 160.
2A:CC6E  16   8   LDA $39
2A:CC70  16   8   STA $0004         ; Copy original integer X into scratch.
2A:CC73  16   8   LDA $3B
2A:CC75  16   8   STA $0006         ; Copy original integer Y into scratch.
2A:CC78  16   8   JSL $2ACD59       ; Test the current position relative to home. This helper returns byte A and carry.
```

### 2A:CC7C

Home departure takes precedence over timeout and contact-driven return.

```asm
; Source    M   X   Instruction       Interpretation
2A:CC7C   8   8   BCS $2A:CC93      ; Carry set chooses departure without a timer decrement.
2A:CC7E   8   8   REP #$20
2A:CC80  16   8   DEC $37           ; Otherwise predecrement the 16-bit budget.
2A:CC82  16   8   SEP #$20
2A:CC84   8   8   BEQ $2A:CC97      ; Zero requests ceiling search before movement.
2A:CC86   8   8   LDA $35           ; Load the earlier HP snapshot.
2A:CC88   8   8   BEQ $2A:CC90      ; An already dead player cannot have lost more HP.
2A:CC8A   8   8   CMP $36           ; Compare previous HP with current HP.
2A:CC8C   8   8   BEQ $2A:CC90      ; Equality continues pursuit.
2A:CC8E   8   8   BCS $2A:CC97      ; After excluding equality, carry set means HP decreased. Increasing HP continues pursuit.
2A:CC90   8   8   JMP $CD20         ; Tail-call the steering helper. Its RTS returns to the common hit check.
```

### 2A:CC93

Crossing either home boundary selects upward departure.

```asm
; Source    M   X   Instruction       Interpretation
2A:CC93   8   8   LDA #$06          ; Select action six.
2A:CC95   8   8   BRA $2A:CC99      ; Share velocity setup without entering the ceiling search.
```

### 2A:CC97

Prepare ascent without moving on this update.

```asm
; Source    M   X   Instruction       Interpretation
2A:CC97   8   8   LDA #$04          ; Select action four for timeout or player damage.
2A:CC99   8   8   STA $02           ; Store the selected ascent action.
2A:CC9B   8   8   STZ $03           ; Reset the phase.
2A:CC9D   8   8   REP #$20
2A:CC9F  16   8   STZ $1A           ; Clear horizontal velocity.
2A:CCA1  16   8   LDA #$0200
2A:CCA4  16   8   STA $1C           ; Positive $0200 is subtracted from Y, two pixels upward.
2A:CCA6  16   8   SEP #$20
2A:CCA8   8   8   RTS               ; The next action performs the first ascent step.
```

### 2A:CCA9

Ceiling return phase table.

```asm
; Source    M   X   Instruction       Interpretation
2A:CCA9   8   8   LDX $03           ; Read byte phase.
2A:CCAB   8   8   JMP ($CCAE,X)     ; Use offsets zero, two and four.
```

### 2A:CCB4

Rise and test two points above the new body position.

```asm
; Source    M   X   Instruction       Interpretation
2A:CCB4   8   8   JSL $08C673       ; Advance sequence two.
2A:CCB8   8   8   JSL $00D9AF       ; Move upward first.
2A:CCBC   8   8   STZ $29           ; Both samples use the current X.
2A:CCBE   8   8   LDA #$D8
2A:CCC0   8   8   STA $2A           ; Probe signed Y offset -40.
2A:CCC2   8   8   JSL $08CB5C       ; Read the terrain byte.
2A:CCC6   8   8   CMP #$33
2A:CCC8   8   8   BCC $2A:CCE0      ; A value below $33 skips the second read and keeps rising.
2A:CCCA   8   8   LDA #$E8
2A:CCCC   8   8   STA $2A           ; Change Y offset to -24.
2A:CCCE   8   8   JSL $08CB5C       ; Sample the nearer point.
2A:CCD2   8   8   CMP #$33
2A:CCD4   8   8   BCC $2A:CCE0      ; Values below $33 also keep rising.
2A:CCD6   8   8   LDA #$01
2A:CCD8   8   8   JSL $08C690       ; Select sequence one after both samples qualify.
2A:CCDC   8   8   LDA #$02
2A:CCDE   8   8   STA $03           ; Start explicit ceiling contact checks next visit.
2A:CCE0   8   8   RTS
```

### 2A:CCE1

Keep moving until the terrain solver reports an upper contact.

```asm
; Source    M   X   Instruction       Interpretation
2A:CCE1   8   8   JSL $08C673       ; Advance the selected sequence.
2A:CCE5   8   8   JSL $00D9AF       ; Integrate upward speed.
2A:CCE9   8   8   JSL $08CD5E       ; Refresh terrain contact flags.
2A:CCED   8   8   LDA $2B
2A:CCEF   8   8   BIT #$08          ; Test mask $08.
2A:CCF1   8   8   BEQ $2A:CD01      ; Keep rising when clear.
2A:CCF3   8   8   LDA #$00
2A:CCF5   8   8   JSL $08C690       ; Install sequence zero.
2A:CCF9   8   8   LDA #$3C
2A:CCFB   8   8   STA $34           ; Set a 60-visit countdown.
2A:CCFD   8   8   LDA #$04
2A:CCFF   8   8   STA $03           ; Select the stationary phase. The shape is still the flight shape.
2A:CD01   8   8   RTS
```

### 2A:CD02

The pause itself has no animation advance or motion.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD02   8   8   DEC $34           ; Predecrement the byte countdown.
2A:CD04   8   8   BNE $2A:CD0A      ; Stay until zero.
2A:CD06   8   8   STZ $02           ; Select idle action.
2A:CD08   8   8   STZ $03           ; Schedule idle setup, which restores the resting shape next visit.
2A:CD0A   8   8   RTS
```

### 2A:CD0B

The home-boundary exit has no terrain checks or pause.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD0B   8   8   JSL $08C673       ; Advance animation.
2A:CD0F   8   8   JSL $00D9AF       ; Move upward. The next common update can still cull or damage the actor.
2A:CD13   8   8   RTS
```

### 2A:CD14

Cleanup is separate from the decision to retire.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD14   8   8   JML $00DB4B       ; Clear a nonzero linked WRAM marker and selected words of this slot.
```

### 2A:CD18

Fourth lifecycle entry for external selection.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD18   8   8   LDA $33
2A:CD1A   8   8   TSB $11           ; Merge the saved attribute bits.
2A:CD1C   8   8   JML $00D859       ; Request output without the normal action or contact checks.
```

### 2A:CD20

Refresh the sector on visits 1, 6, 11 and so on, but integrate every pursuit movement visit.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD20   8   8   DEC $34           ; Decrement the byte delay.
2A:CD22   8   8   BPL $2A:CD43      ; A nonnegative result keeps the previous vector.
2A:CD24   8   8   LDA #$04
2A:CD26   8   8   STA $34           ; Reload four to allow four intervening movement visits.
2A:CD28   8   8   JSL $08DD6A       ; Obtain a sector from integer body and player coordinates.
2A:CD2C   8   8   ASL A             ; Shift the sector twice to form a four-byte offset.
2A:CD2D   8   8   ASL A
2A:CD2E   8   8   TAX               ; Keep the offset in byte X while A widens.
2A:CD2F   8   8   REP #$20
2A:CD31  16   8   LDA $F324,X       ; Load signed horizontal speed from the common vector table.
2A:CD34  16   8   JSR $CD48         ; Arithmetic half with sign restored.
2A:CD37  16   8   STA $1A           ; Save horizontal 8.8 speed.
2A:CD39  16   8   LDA $F326,X       ; Read the signed upward component.
2A:CD3C  16   8   JSR $CD48         ; Apply the same rounding.
2A:CD3F  16   8   STA $1C           ; Store upward 8.8 speed.
2A:CD41  16   8   SEP #$20
2A:CD43   8   8   JSL $00D9AF       ; Add X and subtract upward Y from the 16.8 coordinates, even on visits without a refresh.
2A:CD47   8   8   RTS
```

### 2A:CD48

Emulate a signed right shift, rounding negative odd values downward.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD48  16   8   STA $0000         ; Save the full word.
2A:CD4B  16   8   AND #$8000        ; Isolate its sign bit.
2A:CD4E  16   8   STA $0002         ; Save that bit in the second scratch word.
2A:CD51  16   8   LDA $0000         ; Reload the original value.
2A:CD54  16   8   LSR A             ; Logical right shift.
2A:CD55  16   8   ORA $0002         ; Put the original sign back. For example +361 becomes +180 and -361 becomes -181.
2A:CD58  16   8   RTS
```

### 2A:CD59

Test both strict limits with magnitudes of wrapped 16-bit differences.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD59  16   8   REP #$20
2A:CD5B  16   8   LDA $05           ; Read current integer X.
2A:CD5D  16   8   SEC
2A:CD5E  16   8   SBC $0004         ; Subtract home X.
2A:CD61  16   8   BPL $2A:CD67      ; Nonnegative differences need no negation.
2A:CD63  16   8   EOR #$FFFF        ; Invert then increment.
2A:CD66  16   8   INC A
2A:CD67  16   8   CMP $0000         ; Compare against 256.
2A:CD6A  16   8   BCS $2A:CD81      ; Equality already leaves the home rectangle.
2A:CD6C  16   8   LDA $08           ; Read current integer Y.
2A:CD6E  16   8   SEC
2A:CD6F  16   8   SBC $0006         ; Subtract home Y.
2A:CD72  16   8   BPL $2A:CD78      ; Keep a nonnegative difference.
2A:CD74  16   8   EOR #$FFFF        ; Negate negative differences.
2A:CD77  16   8   INC A
2A:CD78  16   8   CMP $0002         ; Compare against 160.
2A:CD7B  16   8   BCS $2A:CD81      ; Reject equality and larger magnitudes.
2A:CD7D  16   8   SEP #$20          ; Narrow A before returning.
2A:CD7F   8   8   CLC               ; Clear carry for inside.
2A:CD80   8   8   RTL
```

### 2A:CD81

Return an out-of-range result to the pursuit branch.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD81  16   8   SEP #$21          ; SEP sets both M and carry. The caller resumes with byte A and carry set.
2A:CD83   8   8   RTL
```

### 08:DD6A

Snapshot both positions before computing the sector.

```asm
; Source    M   X   Instruction       Interpretation
08:DD6A   8   8   PHP               ; Save the caller flags.
08:DD6B   8   8   REP #$20
08:DD6D  16   8   LDA $05
08:DD6F  16   8   STA $0000         ; Put actor X in absolute scratch.
08:DD72  16   8   LDA $08
08:DD74  16   8   STA $0002         ; Store actor Y.
08:DD77  16   8   LDA $09DD
08:DD7A  16   8   STA $0004         ; Store player X.
08:DD7D  16   8   LDA $09E0
08:DD80  16   8   STA $0006         ; Store player Y.
08:DD83  16   8   BRA $08:DD88      ; Use the common sector routine with word A.
```

### 08:DD88

Choose the octant from the signs of screen X and upward Y.

```asm
; Source    M   X   Instruction       Interpretation
08:DD88  16   8   SEP #$10          ; Keep the table index in eight bits.
08:DD8A  16   8   PHD               ; Save direct page.
08:DD8B  16   8   LDA #$0000
08:DD8E  16   8   TCD               ; Address the low scratch area directly.
08:DD8F  16   8   LDX #$00          ; Begin at octant offset zero.
08:DD91  16   8   LDA $04
08:DD93  16   8   SEC
08:DD94  16   8   SBC $00           ; Subtract actor X from player X.
08:DD96  16   8   STA $08           ; Save the difference.
08:DD98  16   8   BPL $08:DDA6      ; A target at or to the right adds no horizontal sign bit.
08:DD9A  16   8   EOR #$FFFF
08:DD9D  16   8   INC A
08:DD9E  16   8   STA $08           ; Store magnitude after negation.
08:DDA0  16   8   TXA
08:DDA1  16   8   CLC
08:DDA2  16   8   ADC #$0020        ; A left target adds $20.
08:DDA5  16   8   TAX
08:DDA6  16   8   LDA $02
08:DDA8  16   8   SEC
08:DDA9  16   8   SBC $06           ; Subtract player Y from actor Y so positive is up.
08:DDAB  16   8   STA $0A           ; Save vertical difference.
08:DDAD  16   8   BPL $08:DDBB      ; A target at or above actor Y adds no vertical sign bit.
08:DDAF  16   8   EOR #$FFFF
08:DDB2  16   8   INC A
08:DDB3  16   8   STA $0A           ; Store magnitude.
08:DDB5  16   8   TXA
08:DDB6  16   8   CLC
08:DDB7  16   8   ADC #$0010        ; A lower target adds $10.
08:DDBA  16   8   TAX
08:DDBB  16   8   LDA $0A
08:DDBD  16   8   CMP $08           ; Compare vertical and horizontal magnitudes.
08:DDBF  16   8   BCS $08:DDCF      ; Vertical dominance includes equality.
08:DDC1  16   8   PHA
08:DDC2  16   8   LDA $08
08:DDC4  16   8   STA $0A           ; Otherwise store the larger horizontal magnitude in scratch $0A.
08:DDC6  16   8   PLA
08:DDC7  16   8   STA $08           ; Move the smaller vertical value to $08.
08:DDC9  16   8   TXA
08:DDCA  16   8   CLC
08:DDCB  16   8   ADC #$0008        ; Mark horizontal dominance by adding eight.
08:DDCE  16   8   TAX
```

### 08:DDCF

Determine a bin within the octant using odd multiples of the larger magnitude.

```asm
; Source    M   X   Instruction       Interpretation
08:DDCF  16   8   LDA $08
08:DDD1  16   8   ASL A
08:DDD2  16   8   ASL A
08:DDD3  16   8   ASL A
08:DDD4  16   8   STA $08           ; Store eight times the smaller magnitude.
08:DDD6  16   8   LDA $0A
08:DDD8  16   8   ASL A
08:DDD9  16   8   STA $0C           ; Store twice the larger magnitude.
08:DDDB  16   8   LDY #$04          ; Allow at most four increments.
08:DDDD  16   8   LDA $0A
08:DDDF  16   8   CMP $08           ; Compare the current odd multiple to eight times the smaller magnitude.
08:DDE1  16   8   BCS $08:DDEE      ; Equality ends the search in the current bin.
08:DDE3  16   8   LDA $0A
08:DDE5  16   8   CLC
08:DDE6  16   8   ADC $0C           ; Add twice the larger magnitude for the next threshold.
08:DDE8  16   8   STA $0A           ; Save that threshold.
08:DDEA  16   8   INX               ; Advance the lookup index.
08:DDEB  16   8   DEY
08:DDEC  16   8   BNE $08:DDDD      ; Stop on the fourth increment even without a match.
08:DDEE  16   8   PLD               ; Restore the actor direct page.
08:DDEF  16   8   SEP #$20
08:DDF1   8   8   LDA $B04F,X       ; Resolve one of 40 octant cells to a sector byte.
08:DDF4   8   8   PLP               ; Restore status, including byte A and byte X for this caller.
```

### 08:DDF5

Return the bearing.

```asm
; Source    M   X   Instruction       Interpretation
08:DDF5   8   8   RTL               ; The sector remains in byte A.
```

### 00:DA2A

Family selection during the common entry.

```asm
; Source    M   X   Instruction       Interpretation
00:DA2A   8   8   LDA $0A           ; ID $50 enters with byte widths.
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Compute twice the ID minus two.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; The $9E offset selects $06:A3EB under normal DB=$06.
00:DA32   8   8   STA $16           ; Install family $92.
00:DA34   8   8   LDA $A34E,X       ; Fetch property index $9A.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X     ; Read its first WRAM property.
00:DA3C   8   8   STA $18           ; Install it.
00:DA3E   8   8   LDA $7F8300,X     ; Read initial attributes.
00:DA42   8   8   STA $11           ; Store the attributes later cached by the controller.
```

### 08:C6A5

Relevant selector lookup for the opening condition.

```asm
; Source    M   X   Instruction       Interpretation
08:C6A5  16  16   LDA $2FA000,X     ; Prior code computed three times $92. Read the low word at $2F:A1B6.
08:C6A9  16  16   STA $14           ; Save the family base.
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read its bank at $2F:A1B8.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Install that data bank locally.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double the selector.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read the relative script displacement.
08:C6BF  16  16   ADC $14           ; Add the base. The shifted one-byte selector has cleared carry.
08:C6C1  16  16   STA $14           ; Install the record pointer. The separate advance path can arrive with X8 instead.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Install the duration.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Install the flag byte. The selector later restores DB and status.
```

### 08:C673

An advance that leaves nonzero duration retains the current flags.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP               ; Save caller status.
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement the current record duration.
08:C679   8   8   BNE $08:C6D8      ; Branch to restore and return when nonzero. Sequence one starts with eight and bit 7 already set.
```

### 08:D752

Ordinary player contact has independent gates before the overlap test.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10          ; Widen both indexes.
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; A zero health byte bypasses the test.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; A zero activity byte also skips it.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; Global gate nonzero suppresses this path.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Check an alternate receiver when $0A62 is nonzero.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777      ; The same applies to $0A60.
08:D76B   8  16   LDX #$09D8        ; Use the player record.
08:D76E   8  16   JSL $08D865       ; Test overlap with the current actor shape.
08:D772   8  16   BCC $08:D795      ; No overlap skips the damage service.
08:D774   8  16   JMP $D963         ; Enter ordinary player damage on overlap.
```

### 08:D9E0

The damage service changes player HP before returning to the body.

```asm
; Source    M   X   Instruction       Interpretation
08:D9E0   8  16   LDA $09FF
08:D9E3   8  16   AND #$7F          ; Discard the high status bit.
08:D9E5   8  16   SEC
08:D9E6   8  16   SBC $0000         ; Subtract the prepared damage.
08:D9E9   8  16   STA $09FF         ; Write new HP.
08:D9EC   8  16   BEQ $08:D9F0      ; Zero uses the depleted path.
08:D9EE   8  16   BPL $08:D9FD      ; Positive results skip depletion handling.
08:D9F0   8  16   STZ $09FF         ; Clamp depleted HP to zero.
08:D9F3   8  16   LDA #$8C
08:D9F5   8  16   STA $0A7B         ; Write the depleted player state.
08:D9F8   8  16   LDA #$80
08:D9FA   8  16   TRB $0A7D         ; Clear this state bit.
08:D9FD   8  16   LDA #$80
08:D9FF   8  16   TSB $09FF         ; Set HP status bit 7, which the body masks away.
```

### 08:D79A

Check incoming weapons after the selected action.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Use 16-bit indexes.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Remove high HP status.
08:D7A2   8  16   BEQ $08:D7D0      ; Skip zero HP.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Skip while the local gate is active.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Skip an inactive receiver.
08:D7AC   8  16   LDX #$10D8        ; Begin the weapon pool.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip an inactive weapon.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip gated weapons.
08:D7BB   8  16   JSL $08D865       ; Check the current shape against the weapon.
08:D7BF   8  16   BCC $08:D7C4      ; Continue scanning if separate.
08:D7C1   8  16   JMP $DA9B         ; Resolve a hit using the current response row.
```

### 08:DA9B

Select the damage entry from the weapon ID and body response row.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Store the attacking weapon address.
08:DAA0  16  16   LDA $000A,X       ; Read its ID and adjacent byte.
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000         ; Save the masked ID.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Only weapon seven receives a link here.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X       ; Store the receiving direct page on that path.
08:DAB2  16  16   LDA $28           ; Read the body row.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A             ; Double the row selector.
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Row one reads displacement $0066 from $06:F3A6.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the masked weapon ID.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005         ; Clear secondary response scratch.
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Publish the weapon ID.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Start with response one.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read the response byte at $06:F40A plus ID.
08:DAD7   8  16   BPL $08:DAE7      ; Positive or zero takes the ordinary path. Negative codes use a distinct handler.
```

### 08:DFF5

Row five uses a subtractive byte partition.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A             ; Shift the row number three times.
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A
08:DFF9   8   8   TAX               ; Index the byte before its first bucket.
08:DFFA   8   8   JSL $08CB42       ; Obtain one byte from the common generator.
08:DFFE   8   8   INX               ; Advance to the next weight.
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; Subtract the selected weight.
08:E003   8   8   BCS $08:DFFE      ; If the unsigned value covered it, continue.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Keep the bucket number.
08:E008   8   8   ASL A             ; Double for a word table.
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Resolve a program-bank return or item request.
```

### 08:E01D

Row five bucket four.

```asm
; Source    M   X   Instruction       Interpretation
08:E01D   8   8   LDA #$00          ; Request parameter zero.
08:E01F   8   8   BRA $08:E023      ; Join the ID one item allocator.
```

### 08:E021

Row five bucket three.

```asm
; Source    M   X   Instruction       Interpretation
08:E021   8   8   LDA #$01          ; Request parameter one.
08:E023   8   8   JMP $DFCB         ; Tail-call the type 0 allocator wrapper.
```

### 08:E035

Row five bucket zero.

```asm
; Source    M   X   Instruction       Interpretation
08:E035   8   8   RTL               ; No item request.
```

### 08:DFCB

Item creation depends on a free record.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCB   8   8   REP #$10
08:DFCD   8  16   STA $0000         ; Save the chosen parameter.
08:DFD0   8  16   JSL $00DA7D       ; Request a type 0 slot.
08:DFD4   8  16   BNE $08:DFF2      ; Failure leaves the item absent.
08:DFD6   8  16   INC $0000,X       ; Activate the allocated record.
08:DFD9   8  16   LDA #$01
08:DFDB   8  16   STA $000A,X       ; Store ID one.
08:DFDE   8  16   LDA $0000
08:DFE1   8  16   STA $000B,X       ; Set the selected parameter.
08:DFE4   8  16   REP #$20
08:DFE6  16  16   LDA $05
08:DFE8  16  16   STA $0005,X       ; Copy integer X.
08:DFEB  16  16   LDA $08
08:DFED  16  16   STA $0008,X       ; Copy integer Y.
08:DFF0  16  16   SEP #$20
08:DFF2   8  16   SEP #$10          ; Restore byte indexes.
08:DFF4   8   8   RTL
```

### 00:DB4B

Remove the actor and release a linked marker when one exists.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Read the linked status offset.
00:DB51   8  16   BEQ $00:DB5C      ; A zero offset skips the remote write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select data bank $7E temporarily.
00:DB58   8  16   STZ $0000,X       ; Clear the linked byte.
00:DB5B   8  16   PLB               ; Restore DB.
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear activation and lifecycle.
00:DB60  16  16   STZ $02           ; Clear both action bytes.
00:DB62  16  16   STZ $0E           ; Clear activity and flags.
00:DB64  16  16   SEP #$20          ; Only A is narrowed. This path leaves the indexes wide until the next normalization.
00:DB66   8  16   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Data/catalog.json`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/BattonBoneG.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharpShared/Engine/Consts.cs`
- `XSharpShared/Math/Fixed/Geometry/Vector.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/10.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`

## Open questions

- All 13 native event files matched the recorded package digests and all 27 source tuples matched the bank $29 streams, the lab inventory and ordered original_object rows. Stages $03, $06, $09, $0A and $0B contain 5, 10, 4, 2 and 6 entries. Stage $03 index 3 is at $29:DE1C, (264,392). Stage $0B index 70 is at $29:FC26, (1616,1864). Coordinates and indices are decimal. No local read of +$0B or linked child allocation was found in the body. No live admission was observed.
- LevelEntityLoader routes the packaged original_object entries to BaseEngine.AddObjectEvent. With enemies enabled, registered content gets first refusal. The X2 switch at ID $50 calls AddBattonBoneG, which places an actor using Origin. The comment there about Batton M-501 does not identify a separate native X2 subtype. X1 ID $2D also reaches that fallback class, but its behavior was not used as evidence for this image.
- BattonBoneG.OnSpawn sets health 2 and contact damage 1. The native values are 3 and 1. OnIdle requires frameCounter at least 60 and max(abs(dx),abs(dy)) at most 128. The native wake check uses only integer abs(dx) below 96 and positive masked HP after contact. With ordinary valid coordinates, (dx,dy)=(96,0) and (95,129) produce opposite decisions between these predicates once the managed delay has elapsed. These examples compare gates only.
- OnAttacking computes a normalized direction on every callback and escapes when the managed player reference is missing. The native pursuit does not repeat its initial alive test. It checks the saved home rectangle before decrementing a 600-update counter, then checks for a local HP decrease. OnHurt follows successful managed damage in Sprite.ApplyHurt and starts an upward escape without that substate restriction. The reviewed host class has no equivalent timeout or home departure branch.
- The native return requires two terrain bytes at least $33, then a ceiling contact and 60 decrements before idle setup. Native departure instead ignores terrain and keeps rising until another condition intervenes. Both ascend by two pixels per motion call. Managed OnEscaping returns to idle on BlockedUp and OnStopMoving can also reset it. Collision, defeat timing, simultaneous contacts, camera conditions and the resulting player experience were not tested live.
- The death path chooses native row 5. Among 256 possible input bytes, 178 select no item, 48 request type 0 ID 1 with parameter 1 and 30 request ID 1 with parameter 0. Allocation can fail. BattonBoneG sets weights 9000, 300, 100, 400, 175 and 25 for nothing, small and large health, small and large ammunition and a life. The two selections differ. These are static partitions and weights, not measured drop rates.
- The fourth lifecycle entry reapplies attributes and submits only. This body never assigns that lifecycle. External writers of +$01 or +$2F, shifts of the inherited data bank, unusual slot reuse and interactions with other systems remain unverified. Distances use 16-bit subtraction and conditional two's-complement magnitude. Angle products wrap at 16 bits. Ordinary stage coordinates are assumed for the geometric interpretation.
