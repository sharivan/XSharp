# X2 — Jelly Seeker companion, alternating visibility and death sequence

Static X2 USA review, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. All seven ranges in jelly-seeker-source.json match this image. The stage 03 package places ten type 3 ID $32 bodies with subtype zero. Each body must reserve a type 1 ID $23 companion from the forty-slot $1818 pool. Failure schedules body retirement. On success the body writes the companion's integer position and requests its action directly through a 16-bit slot address. During ordinary active passes, the body asks for presentation on odd frames and the advancing companion on even frames. Discharge disables the companion and allows body presentation every visit. The negative hit branch attempts one initial effect, six debris allocations and one final effect before a separate drop roll. All eight requests use the companion pool before the body retires its companion. The drop, if selected, uses a different pool. Actor dispatch enters with byte A and indices. The common allocation helpers return byte A with a 16-bit slot index. Indexed data reads assume the startup bank $06, while jump words use their executing program bank.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 actor | +$0A | 1 | Body ID $32 in stage 03. The ordinary type 3 dispatcher doubles it before the word lookup. | `00:D221`, `00:D225` |
| Type 1 pool | $1818 + $20 * i | 2 | Header word tested for zero by the allocator, with i from 0 to 39. Dispatch tests the low status byte alone. | `00:DA9C`, `00:DAA3`, `00:D010` |
| Type 1 actor | +$0A | 1 | Unscaled ID for the table at $00:F653. The companion uses $23 and the six debris attempts use $2B. | `00:D018`, `00:D01C` |
| Body direct page | +$01 | 1 | Primary byte offset. Zero initializes, two runs the body and four releases the event-linked slot. | `2A:C504`, `2A:C56E`, `2A:C5E4` |
| Body direct page | +$27 | 1 | Starting HP is four. | `2A:C523` |
| Body direct page | +$26 | 1 | Contact damage starts at two, is explicitly rewritten on discharge and remains two after expiry. | `2A:C527`, `2A:C6B8`, `2A:C6FA` |
| Body direct page | +$28 | 1 | Weapon response row initialized to three. | `2A:C52B` |
| Body direct page | +$33 | 1 | Original post-initialization attributes including mask $30. Reused for discharge and destruction. | `2A:C519`, `2A:C6C2`, `2A:C6D9`, `2A:C5B2` |
| Body direct page | +$3E | 1 | Alternate attributes derived from +$33 for the default active path. | `2A:C51F`, `2A:C57B` |
| Body direct page | +$37 | 1 | Odd-frame-only body request while nonzero. Initialized to three, cleared at discharge onset and reset to two on expiry. | `2A:C531`, `2A:C5A4`, `2A:C6BA`, `2A:C6FC` |
| Body direct page | +$38 | 2 | Little-endian address of the companion in $1818..$1CF8 at $20-byte stride. Normal position writes use this address unconditionally. Cleanup first compares its ID. | `2A:C54D`, `2A:C596`, `2A:C5D2`, `2A:C5D4` |
| Companion direct page | +$01 | 1 | Primary lifetime offset. A body cleanup request writes four only if the companion ID still matches. | `2A:C7CA`, `2A:C7D9`, `2A:C5DD` |
| Companion direct page | +$02 | 1 | Action offset controlled by the body. Zero selects a script, two advances it and four pauses both advancement and presentation. | `2A:C7DE`, `2A:C7F1`, `2A:C68B`, `2A:C6D1` |
| Companion direct page | +$0B | 1 | Script choice from the body. Zero accompanies swim and one accompanies preparation. | `2A:C688`, `2A:C7E9` |
| Companion direct page | +$05 | 2 | Integer X copied from the body on the nonlethal active path. | `2A:C59A` |
| Companion direct page | +$08 | 2 | Integer Y copied from the body on the nonlethal active path. | `2A:C59F` |
| Body direct page | +$02 | 1 | Action offset. Zero chooses, two swims, four prepares or discharges. | `2A:C57F`, `2A:C65D`, `2A:C676`, `2A:C6A3`, `2A:C6FE` |
| Body direct page | +$03 | 1 | Zero selects preparation and one selects the discharge countdown under action four. | `2A:C678`, `2A:C6A6`, `2A:C6D6`, `2A:C700` |
| Body direct page | +$34 | 1 | Horizontal near flag for an unsigned wrapped magnitude strictly below 32 pixels. | `2A:C707`, `2A:C71E`, `2A:C5F9` |
| Body direct page | +$35 | 1 | Shared countdown for twenty successful movement visits or 180 discharge visits. | `2A:C659`, `2A:C69F`, `2A:C6B4`, `2A:C6EB` |
| Body direct page | +$36 | 1 | Previous choice marker. $FF on setup, zero after a swim choice and four on preparation. A repeated swim leaves both scripts running. | `2A:C56A`, `2A:C65F`, `2A:C661`, `2A:C67A` |
| Body direct page | +$3A | 4 | Two 16-bit integer home coordinates in X then Y order. Signed wrapped differences with magnitudes of at least 128 or 100 trigger the outside branch. | `2A:C53C`, `2A:C540`, `2A:C7BC`, `2A:C7C1` |
| Body direct page | +$20 | 2 | Contact descriptor word in bank $06. $CDF6 has center (0,0) and half extents (9,17). $CDFB has center (0,-2) and half extents (24,22), in pixels. | `2A:C538`, `2A:C6CB`, `2A:C6F4` |
| Body direct page | +$1A | 4 | Consecutive signed 8.8 horizontal and positive-up velocity words. The native end-of-swim branch only resets the action. The managed Velocity property reports zero outside Moving. | `2A:C616`, `2A:C61E`, `2A:C641`, `2A:C64F`, `2A:C6A3` |
| Movement data under DBR $06 | $F324 + 4 * direction | 4 | Thirty-two four-byte records in the source receipt. Horizontal word at offset zero and positive-up word at offset two. Both use one right shift when far or three when near. | `2A:C610`, `2A:C618`, `2A:C635`, `2A:C643` |
| Fragment variants under DBR $06 | $CE00 | 6 | Bytes $54, $55, $56, $56, $57, $57. Six attempts run in reverse order, so partial capacity favors the later table entries. | `2A:C5BA`, `2A:C5BD`, `2A:C5C5`, `2A:C76A` |
| Fragment speeds under DBR $06 | $CE06 | 16 | Eight signed little-endian horizontal words in 1/256-pixel units, with values of -512, -256, 128, 384, -640, -384, 256 and 512. Even byte offsets come from the second draw. | `2A:C793`, `2A:C797`, `2A:C79A` |
| Fragment speeds under DBR $06 | $CE16 | 16 | Eight upward words in 1/256-pixel units, with values of 768, 1024, 1408, 896, 896, 1152, 1280 and 512. Both offsets six and eight yield 896. | `2A:C7A1`, `2A:C7A5`, `2A:C7A8` |
| Type 1 fragment | +$0C | 2 | An unlinked transient actor. Both bytes are cleared during initialization. | `2A:C782` |
| Type 1 fragment | +$1E | 2 | Initial acceleration word $0020, written as two bytes. | `2A:C778`, `2A:C77D` |
| Drop weights under DBR $06 | $B096 + 8 * row | 8 | Row two starts at $B0A6. The first three byte weights consume the full 256-value range. Residual entries never participate for this caller. | `2A:C5CA`, `08:DFF5`, `08:E000`, `08:E003` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CEEF` | `C1 D1` | `00` | `00:D1C1` | `00:CEEE` | Normal body scan. |
| `00:CF3A` | `08 D0` | `00` | `00:D008` | `00:CF39` | Normal short-slot scan. |
| `00:FBF2` | `54 FD` | `00` | `00:FD54` | `00:D225` | Type 3 ID $32, byte offset $64 from $FB8E. |
| `00:FD55` | `04 C5 2A` | encoded | `2A:C504` | `00:FD54` | Long entry for the body. |
| `00:F699` | `86 F7` | `00` | `00:F786` | `00:D01C` | Type 1 ID $23, byte offset $46 from $F653. |
| `00:F787` | `CA C7 2A` | encoded | `2A:C7CA` | `00:F786` | Long entry for the companion. |
| `00:F6A9` | `AE F7` | `00` | `00:F7AE` | `00:D01C` | Type 1 ID $2B, byte offset $56. |
| `00:F66B` | `17 F7` | `00` | `00:F717` | `00:D01C` | Type 1 ID $0C, byte offset $18. |
| `2A:C509` | `0F C5` | `2A` | `2A:C50F` | `2A:C506` | Primary offset $00, setup. |
| `2A:C50B` | `75 C5` | `2A` | `2A:C575` | `2A:C506` | Primary offset $02, active. |
| `2A:C50D` | `03 C7` | `2A` | `2A:C703` | `2A:C506` | Primary offset $04, retirement. |
| `2A:C545` | `97 DA 00` | encoded | `00:DA97` | `2A:C544` | Reserve a type 1 slot. |
| `2A:C54B` | `E2 C5` | `2A` | `2A:C5E2` | `2A:C54A` | Allocation failure jumps past all companion dereferences. |
| `2A:C576` | `13 D8 00` | encoded | `00:D813` | `2A:C575` | Wide camera gate. |
| `2A:C704` | `4B DB 00` | encoded | `00:DB4B` | `2A:C703` | Event-aware parent teardown. |
| `2A:C7CF` | `D5 C7` | `2A` | `2A:C7D5` | `2A:C7CC` | Child setup. |
| `2A:C7D1` | `DE C7` | `2A` | `2A:C7DE` | `2A:C7CC` | Child active lifetime. |
| `2A:C7D3` | `03 C8` | `2A` | `2A:C803` | `2A:C7CC` | Child retirement. |
| `2A:C7E3` | `E9 C7` | `2A` | `2A:C7E9` | `2A:C7E0` | Child action $00 starts a script. |
| `2A:C7E5` | `F4 C7` | `2A` | `2A:C7F4` | `2A:C7E0` | Child action $02 advances. |
| `2A:C7E7` | `02 C8` | `2A` | `2A:C802` | `2A:C7E0` | Child action $04 is the return instruction. |
| `2A:C7FF` | `59 D8 00` | encoded | `00:D859` | `2A:C7FE` | Even-frame presentation gate. |
| `2A:C804` | `5C DB 00` | encoded | `00:DB5C` | `2A:C803` | Child-local teardown. |
| `2A:C5E7` | `ED C5` | `2A` | `2A:C5ED` | `2A:C581` | Choice handler at byte offset zero. |
| `2A:C5E9` | `91 C6` | `2A` | `2A:C691` | `2A:C581` | Swim handler at offset two. |
| `2A:C5EB` | `A6 C6` | `2A` | `2A:C6A6` | `2A:C581` | Attack handler at offset four. |
| `2A:C5EE` | `AE C7 2A` | encoded | `2A:C7AE` | `2A:C5ED` | Home-bound check before choosing. |
| `2A:C7C7` | `59 CD 2A` | encoded | `2A:CD59` | `2A:C7C6` | Magnitude comparison. |
| `2A:C5F7` | `07 C7` | `2A` | `2A:C707` | `2A:C5F6` | Horizontal proximity. |
| `2A:C614` | `23 C7` | `2A` | `2A:C723` | `2A:C613` | Far horizontal arithmetic shift. |
| `2A:C69C` | `AF D9 00` | encoded | `00:D9AF` | `2A:C69B` | Integrate stored motion. |
| `2A:C66D` | `90 C6 08` | encoded | `08:C690` | `2A:C66C` | Start the body swim script. |
| `2A:C7EC` | `90 C6 08` | encoded | `08:C690` | `2A:C7EB` | Start the companion script from its own direct page. |
| `2A:C5B7` | `F0 E0 08` | encoded | `08:E0F0` | `2A:C5B6` | Attempt the initial effect. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | Reserve the first short slot. |
| `2A:C5C1` | `56 C7` | `2A` | `2A:C756` | `2A:C5C0` | One fragment attempt per loop iteration. |
| `2A:C75A` | `97 DA 00` | encoded | `00:DA97` | `2A:C759` | Reserve a short slot for one fragment. |
| `2A:C5C8` | `34 C7` | `2A` | `2A:C734` | `2A:C5C7` | Final type 1 effect. |
| `2A:C735` | `97 DA 00` | encoded | `00:DA97` | `2A:C734` | Reserve its short slot. |
| `2A:C5CD` | `F5 DF 08` | encoded | `08:DFF5` | `2A:C5CC` | Select the drop using row two. |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | Drop outcome zero, return. |
| `08:E00F` | `2A E0` | `08` | `08:E02A` | `08:E00A` | Drop outcome one, variant two. |
| `08:E011` | `26 E0` | `08` | `08:E026` | `08:E00A` | Drop outcome two, variant zero. |
| `08:E03C` | `7D DA 00` | encoded | `00:DA7D` | `08:E03B` | Request an item from the type 0 pool. |
| `00:F7AF` | `68 F0 01` | encoded | `01:F068` | `00:F7AE` | Long fragment entry. |
| `00:F718` | `6A EB 01` | encoded | `01:EB6A` | `00:F717` | Long final-effect entry. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CEE4

Select the held or ordinary type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE4   8   8   LDA $1F27
00:CEE7   8   8   BEQ $00:CEEE      ; A clear $1F27 chooses the ordinary body scan.
00:CEE9   8   8   JSR $D1E3         ; Otherwise run the held version.
00:CEEC   8   8   BRA $00:CEF1
```

### 00:CEEE

Run bodies before type 1 effects in the ordinary schedule.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; The type 3 scheduler precedes the later $CF2F test.
```

### 00:CF2F

Check the independent hold byte for companions.

```asm
; Source    M   X   Instruction       Interpretation
00:CF2F   8   8   LDX $1F29
00:CF32   8   8   BEQ $00:CF39      ; Zero selects the ordinary short-slot scan.
00:CF34   8   8   JSR $D02D         ; Nonzero selects the separate held path.
00:CF37   8   8   BRA $00:CF3C
```

### 00:CF39

Run the ordinary short-slot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; A new companion is eligible later on the same scheduler pass.
```

### 00:D1C1

Scan fifteen $40-byte type 3 actors.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; Start at $0D18.
00:D1C6  16   8   TCD
00:D1C7  16   8   SEP #$30          ; Force byte A and indices for each record.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0
00:D1CD   8   8   JSR $D211         ; Dispatch occupied body slots.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A changed hold byte redirects the scan.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Loop by $40 below $10D8.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D21B

Index the body dispatch table by twice the placement ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D21B   8   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear the previous presentation high bit.
00:D221   8   8   LDA $0A           ; The Jelly Seeker body uses $32.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Word at $FB8E + $64 selects the body veneer.
```

### 00:FD54

Call the body in bank $2A.

```asm
; Source    M   X   Instruction       Interpretation
00:FD54   8   8   JSL $2AC504       ; Pass the current type 3 direct page to the controller.
00:FD58   8   8   RTS
```

### 00:DA97

Search for a vacant type 1 record.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Both A and X become wide for the header and address arithmetic.
00:DA99  16  16   LDX #$1818        ; First of forty slots at $1818.
00:DA9C  16  16   LDA $0000,X       ; A word read requires both header bytes clear.
00:DA9F  16  16   BEQ $00:DAFF      ; Return early with Z set on success.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Stride is $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Exclusive limit $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Exhaustion returns one in byte A and leaves X wide.
00:DAB0   8  16   RTL
```

### 00:DAFF

Return the selected address in X.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z. The index-width bit remains clear.
00:DB01   8  16   RTL
```

### 00:D008

Schedule type 1 companions and effects.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818        ; Start at the same base searched by $DA97.
00:D00D  16   8   TCD
00:D00E  16   8   SEP #$30          ; Force byte mode on each slot.
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Skip empty records.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Reset the presentation high bit before dispatch.
00:D018   8   8   LDA $0A           ; Read the short-slot ID.
00:D01A   8   8   ASL A             ; Double ID $23 to $46.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Use $F653 + $46, independent of the enemy projectile table.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020        ; Advance by $20.
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D      ; Repeat through the last slot at $1CF8.
00:D02A  16   8   SEP #$30
00:D02C   8   8   RTS
```

### 00:D02D

A held short-slot scan still dispatches negative status bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:D02D   8   8   REP #$20
00:D02F  16   8   LDA #$1818
00:D032  16   8   TCD
00:D033  16   8   SEP #$30          ; Select byte widths.
00:D035   8   8   LDA $00
00:D037   8   8   BEQ $00:D050      ; Skip empty slots.
00:D039   8   8   BPL $00:D048      ; A positive status instead takes the prior-presentation path.
00:D03B   8   8   LDA #$80
00:D03D   8   8   TRB $0E
00:D03F   8   8   LDA $0A
00:D041   8   8   ASL A
00:D042   8   8   TAX
00:D043   8   8   JSR ($F653,X)     ; Negative statuses still reach the ordinary ID table.
00:D046   8   8   BRA $00:D050
```

### 00:D048

Held positive statuses bypass the actor controller.

```asm
; Source    M   X   Instruction       Interpretation
00:D048   8   8   LDA $0E
00:D04A   8   8   BPL $00:D050      ; No prior high-bit marker skips the queue request.
00:D04C   8   8   JSL $00D859       ; Try presentation without advancing the action.
00:D050   8   8   REP #$21
00:D052  16   8   TDC
00:D053  16   8   ADC #$0020
00:D056  16   8   CMP #$1D18
00:D059  16   8   BCC $00:D032      ; Continue the held scan.
00:D05B  16   8   SEP #$30
00:D05D   8   8   RTS
```

### 00:F786

Bridge ID $23 to the companion controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F786   8   8   JSL $2AC7CA       ; The direct page is the allocated short slot, not the parent.
00:F78A   8   8   RTS
```

### 2A:C504

Select the primary body state.

```asm
; Source    M   X   Instruction       Interpretation
2A:C504   8   8   LDX $01           ; Read the existing byte offset directly.
2A:C506   8   8   JMP ($C509,X)     ; Choose setup, active combat or retirement.
```

### 2A:C50F

Initialize the body and request a companion.

```asm
; Source    M   X   Instruction       Interpretation
2A:C50F   8   8   JSL $00DA22       ; The type 3 initializer selects per-ID resources and clears initial motion.
2A:C513   8   8   LDA $11
2A:C515   8   8   ORA #$30
2A:C517   8   8   STA $11           ; Set attribute bits $30.
2A:C519   8   8   STA $33           ; Retain this version for discharge and destruction.
2A:C51B   8   8   AND #$F1
2A:C51D   8   8   ORA #$04
2A:C51F   8   8   STA $3E           ; Save the alternate value after (attributes & $F1) | $04.
2A:C521   8   8   LDA #$04
2A:C523   8   8   STA $27           ; Set body HP to four.
2A:C525   8   8   LDA #$02
2A:C527   8   8   STA $26           ; Set contact damage to two.
2A:C529   8   8   LDA #$03
2A:C52B   8   8   STA $28           ; Use damage row three.
2A:C52D   8   8   STZ $12
2A:C52F   8   8   STA $2F           ; Store three in +$2F as well.
2A:C531   8   8   STA $37           ; Start with the alternating presentation flag nonzero.
2A:C533   8   8   REP #$20
2A:C535  16   8   LDA #$CDF6
2A:C538  16   8   STA $20           ; Install normal descriptor offset $CDF6.
2A:C53A  16   8   LDA $05
2A:C53C  16   8   STA $3A           ; Save home integer X.
2A:C53E  16   8   LDA $08
2A:C540  16   8   STA $3C           ; Save home integer Y.
2A:C542  16   8   SEP #$20
2A:C544   8   8   JSL $00DA97       ; Call the type 1 allocator, which changes the index width.
```

### 2A:C548

Schedule retirement when no companion slot is available.

```asm
; Source    M   X   Instruction       Interpretation
2A:C548   8  16   BEQ $2A:C54D      ; Z set takes the successful allocation path.
2A:C54A   8  16   JMP $C5E2         ; Jump to the body retirement-state write. No saved companion pointer is used on this path.
```

### 2A:C54D

Publish a one-way companion link.

```asm
; Source    M   X   Instruction       Interpretation
2A:C54D   8  16   STX $38           ; Store the 16-bit short-slot address at body +$38.
2A:C54F   8  16   INC $0000,X       ; Activate the selected header.
2A:C552   8  16   LDA #$23
2A:C554   8  16   STA $000A,X       ; Assign ID $23 within the type 1 pool.
2A:C557   8  16   LDA $18
2A:C559   8  16   STA $0018,X       ; Copy +$18.
2A:C55C   8  16   LDA $16
2A:C55E   8  16   STA $0016,X       ; Copy +$16 from the body.
2A:C561   8  16   LDA $11
2A:C563   8  16   STA $0011,X       ; Copy the original attribute byte before the body switches to its alternate appearance.
2A:C566   8  16   SEP #$10          ; Restore 8-bit indices.
2A:C568   8   8   LDA #$FF
2A:C56A   8   8   STA $36           ; Seed the previous-decision indicator with $FF.
2A:C56C   8   8   LDA #$02
2A:C56E   8   8   STA $01           ; Activate the body.
2A:C570   8   8   STZ $02           ; Start with a decision.
2A:C572   8   8   STZ $03           ; Clear the attack phase. Setup has not yet copied a position into the companion.
2A:C574   8   8   RTL
```

### 2A:C575

Advance the body, handle combat and publish integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
2A:C575   8   8   JSL $00D813       ; Compare camera-relative position with the wide admission rectangle.
2A:C579   8   8   BCS $2A:C5D0      ; Carry set starts paired retirement before movement or hit resolution.
2A:C57B   8   8   LDA $3E
2A:C57D   8   8   STA $11           ; Restore the alternate attributes before each behavior.
2A:C57F   8   8   LDX $02
2A:C581   8   8   JSR ($C5E7,X)     ; Call the selected action. It can override those attributes and the collision descriptor.
2A:C584   8   8   JSL $08D752       ; Check contact after the action.
2A:C588   8   8   JSL $08D79A       ; Scan player weapons.
2A:C58C   8   8   BEQ $2A:C594      ; A zero result skips the hit response.
2A:C58E   8   8   BMI $2A:C5B2      ; Negative result bypasses position synchronization and goes to destruction.
2A:C590   8   8   LDA #$0E
2A:C592   8   8   TRB $11           ; On a positive result clear only mask $0E from the current attributes.
2A:C594   8   8   REP #$30
2A:C596  16  16   LDX $38           ; Load the saved child pointer as a word, without an ID check on this normal path.
2A:C598  16  16   LDA $05
2A:C59A  16  16   STA $0005,X       ; Copy integer X to the companion after movement.
2A:C59D  16  16   LDA $08
2A:C59F  16  16   STA $0008,X       ; Copy integer Y. Neither store touches the fractional bytes.
2A:C5A2  16  16   SEP #$30
2A:C5A4   8   8   LDA $37
2A:C5A6   8   8   BEQ $2A:C5AE      ; Zero enables a body presentation request on every active pass.
2A:C5A8   8   8   LDA $09CC
2A:C5AB   8   8   LSR A
2A:C5AC   8   8   BCC $2A:C5E6      ; With +$37 nonzero, even frames return before the body request.
2A:C5AE   8   8   JML $00D859       ; Tail-call the presentation gate on eligible frames.
```

### 00:D813

Reject distant bodies using unsigned rectangle tests.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Bias the signed horizontal offset by 64.
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; With 16-bit wrap, X outside [-64,319] leaves carry set.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040        ; Apply the same bias to Y.
00:D82E  16   8   CMP #$0160        ; Y outside [-64,287] sets carry.
00:D831  16   8   SEP #$20          ; Return to byte A without changing carry.
00:D833   8   8   RTL
```

### 2A:C5D0

Request companion retirement on cull or lethal damage.

```asm
; Source    M   X   Instruction       Interpretation
2A:C5D0   8   8   REP #$10
2A:C5D2   8  16   LDX $38           ; Load the linked short slot.
2A:C5D4   8  16   LDA $000A,X
2A:C5D7   8  16   CMP #$23          ; Check only ID $23.
2A:C5D9   8  16   BNE $2A:C5E0      ; A mismatched slot skips the child write.
2A:C5DB   8  16   LDA #$04
2A:C5DD   8  16   STA $0001,X       ; Set the matching companion's primary state to $04. The slot remains occupied until dispatched.
2A:C5E0   8  16   SEP #$10          ; Restore the normal index width.
```

### 2A:C5E2

Select body retirement for a later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:C5E2   8   8   LDA #$04          ; The failed-allocation jump can also arrive with a wide index. This suffix uses only byte A and direct-page addressing.
2A:C5E4   8   8   STA $01           ; Select the retirement entry without clearing the body header yet.
2A:C5E6   8   8   RTL               ; Even-frame presentation skips branch directly to this return.
```

### 2A:C703

Rearm the body event and release its slot.

```asm
; Source    M   X   Instruction       Interpretation
2A:C703   8   8   JML $00DB4B       ; Use the event-aware retirement service, unlike the companion.
```

### 00:DB4B

Release a linked event row if one exists.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Read the 16-bit placement link.
00:DB51   8  16   BEQ $00:DB5C      ; No event pointer skips the row write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select data bank $7E for the event status.
00:DB58   8  16   STZ $0000,X       ; Clear the linked status byte.
00:DB5B   8  16   PLB               ; Restore the previous data bank before clearing the actor.
```

### 00:DB5C

Clear local ownership and state.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Companion arrives with byte X. The body fallthrough can have wide X, unused by this code.
00:DB5E  16   8   STZ $00           ; Clear both status and primary state.
00:DB60  16   8   STZ $02           ; Clear both action bytes.
00:DB62  16   8   STZ $0E           ; Clear presentation and script flags. The higher slot bytes are not cleared here.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 2A:C7CA

Select the companion primary state.

```asm
; Source    M   X   Instruction       Interpretation
2A:C7CA   8   8   LDX $01
2A:C7CC   8   8   JMP ($C7CF,X)     ; Three words indexed by +$01 in the short slot.
```

### 2A:C7D5

Initialize the short-slot controller without presenting.

```asm
; Source    M   X   Instruction       Interpretation
2A:C7D5   8   8   STZ $12           ; Clear the child byte at +$12.
2A:C7D7   8   8   LDA #$02
2A:C7D9   8   8   STA $01           ; Enable active processing.
2A:C7DB   8   8   STZ $02           ; Set the internal action to zero.
2A:C7DD   8   8   RTL
```

### 2A:C7DE

Dispatch a body-controlled child action.

```asm
; Source    M   X   Instruction       Interpretation
2A:C7DE   8   8   LDX $02
2A:C7E0   8   8   JMP ($C7E3,X)     ; Offsets $00, $02 and $04 select start, advance and return.
```

### 2A:C7E9

Select the requested companion script.

```asm
; Source    M   X   Instruction       Interpretation
2A:C7E9   8   8   LDA $0B           ; Use the byte written by the body at +$0B.
2A:C7EB   8   8   JSL $08C690       ; Select the child's own script.
2A:C7EF   8   8   LDA #$02
2A:C7F1   8   8   STA $02           ; Set action $02 and return without calling presentation on the selection visit.
2A:C7F3   8   8   RTL
```

### 2A:C7F4

Advance first and check frame parity second.

```asm
; Source    M   X   Instruction       Interpretation
2A:C7F4   8   8   JSL $08C673       ; Advance the current child script even on an odd frame.
2A:C7F8   8   8   LDA $09CC
2A:C7FB   8   8   LSR A
2A:C7FC   8   8   BCS $2A:C802      ; Odd frame skips the presentation request.
2A:C7FE   8   8   JML $00D859       ; Even frame tail-calls the same presentation gate used by the body.
```

### 2A:C802

Suppress the companion during discharge.

```asm
; Source    M   X   Instruction       Interpretation
2A:C802   8   8   RTL               ; Action $04 goes directly to this return. The same address handles odd frames of action $02.
```

### 2A:C803

Free the companion without touching an event record.

```asm
; Source    M   X   Instruction       Interpretation
2A:C803   8   8   JML $00DB5C       ; Primary state $04 bypasses the event-row rearm used by the body.
```

### 2A:C5ED

Check the home rectangle before drawing a random byte.

```asm
; Source    M   X   Instruction       Interpretation
2A:C5ED   8   8   JSL $2AC7AE       ; Return carry set outside the home rectangle.
2A:C5F1   8   8   BCC $2A:C5F6      ; Only inside the rectangle can the random selection run.
2A:C5F3   8   8   JMP $C674         ; Outside, start preparation with no decision RNG call.
```

### 2A:C5F6

Choose the far route unless horizontal separation is below 32.

```asm
; Source    M   X   Instruction       Interpretation
2A:C5F6   8   8   JSR $C707         ; Compute the near flag using X only.
2A:C5F9   8   8   LDA $34
2A:C5FB   8   8   BNE $2A:C622      ; A nonzero flag takes the alternate threshold.
2A:C5FD   8   8   JSL $08CB42       ; Sample the low nibble of one random result.
2A:C601   8   8   AND #$0F
2A:C603   8   8   CMP #$0C
2A:C605   8   8   BCS $2A:C674      ; Values 12 through 15 start preparation.
2A:C607   8   8   JSL $08DD6A       ; Otherwise select the aim direction toward the player.
2A:C60B   8   8   ASL A
2A:C60C   8   8   ASL A
2A:C60D   8   8   TAX               ; Two shifts make a four-byte index per direction.
2A:C60E   8   8   REP #$20
2A:C610  16   8   LDA $F324,X
2A:C613  16   8   JSR $C723         ; Shift the horizontal signed word once.
2A:C616  16   8   STA $1A           ; Store horizontal speed.
2A:C618  16   8   LDA $F326,X
2A:C61B  16   8   JSR $C723         ; Shift the upward signed word once.
2A:C61E  16   8   STA $1C           ; Store upward speed.
2A:C620  16   8   BRA $2A:C651      ; Join the common swim setup with wide A.
```

### 2A:C622

Apply the near threshold and a smaller velocity.

```asm
; Source    M   X   Instruction       Interpretation
2A:C622   8   8   JSL $08CB42       ; Use one draw in this branch as well.
2A:C626   8   8   AND #$0F
2A:C628   8   8   CMP #$06
2A:C62A   8   8   BCS $2A:C674      ; Values 6 through 15 start preparation.
2A:C62C   8   8   JSL $08DD6A       ; Aim using the same player-target service.
2A:C630   8   8   ASL A
2A:C631   8   8   ASL A
2A:C632   8   8   TAX
2A:C633   8   8   REP #$20
2A:C635  16   8   LDA $F324,X       ; Read horizontal speed from the same four-byte row.
2A:C638  16   8   JSR $C723
2A:C63B  16   8   JSR $C723
2A:C63E  16   8   JSR $C723         ; Third sign-preserving shift of the horizontal word.
2A:C641  16   8   STA $1A           ; Store the result.
2A:C643  16   8   LDA $F326,X       ; Read the vertical word two bytes later.
2A:C646  16   8   JSR $C723
2A:C649  16   8   JSR $C723
2A:C64C  16   8   JSR $C723         ; Third sign-preserving shift of the vertical word.
2A:C64F  16   8   STA $1C           ; Store upward speed.
```

### 2A:C651

Swim for twenty movement visits without restarting consecutive swims.

```asm
; Source    M   X   Instruction       Interpretation
2A:C651  16   8   SEP #$20
2A:C653   8   8   STZ $1F           ; Clear both acceleration bytes with successive byte stores.
2A:C655   8   8   STZ $1E
2A:C657   8   8   LDA #$14
2A:C659   8   8   STA $35           ; Seed the swim counter to 20.
2A:C65B   8   8   LDA #$02
2A:C65D   8   8   STA $02           ; Select movement for the next update.
2A:C65F   8   8   LDA $36           ; Read the previous decision marker.
2A:C661   8   8   STZ $36           ; STZ preserves the previous load's Z flag.
2A:C663   8   8   BNE $2A:C66A      ; A previous nonzero marker takes the new-swim path.
2A:C665   8   8   JSL $08C673       ; Consecutive swims advance the existing body script and leave the companion action untouched.
2A:C669   8   8   RTS
```

### 2A:C66A

Start a new swim and request companion selector zero.

```asm
; Source    M   X   Instruction       Interpretation
2A:C66A   8   8   LDA #$03
2A:C66C   8   8   JSL $08C690       ; Start body selector three.
2A:C670   8   8   LDA #$00          ; Put the companion selector in byte A.
2A:C672   8   8   BRA $2A:C684      ; Reuse the same child command writer as preparation.
```

### 2A:C674

Enter preparation and request companion selector one.

```asm
; Source    M   X   Instruction       Interpretation
2A:C674   8   8   LDA #$04
2A:C676   8   8   STA $02           ; Select attack action $04.
2A:C678   8   8   STZ $03           ; Reset its internal phase.
2A:C67A   8   8   STA $36           ; Mark this as a non-swim decision.
2A:C67C   8   8   LDA #$04
2A:C67E   8   8   JSL $08C690       ; Begin body selector four.
2A:C682   8   8   LDA #$01          ; Prepare child selector one.
```

### 2A:C684

Publish a child script command.

```asm
; Source    M   X   Instruction       Interpretation
2A:C684   8   8   REP #$10
2A:C686   8  16   LDX $38           ; Use the full companion address.
2A:C688   8  16   STA $000B,X       ; Store selector zero or one at child +$0B.
2A:C68B   8  16   STZ $0002,X       ; Reset child action so its next active visit selects the requested script.
2A:C68E   8  16   SEP #$10          ; Restore byte indices.
2A:C690   8   8   RTS
```

### 2A:C691

Advance the swim before testing whether movement is still allowed.

```asm
; Source    M   X   Instruction       Interpretation
2A:C691   8   8   JSL $08C673       ; Advance even if the home check will stop movement.
2A:C695   8   8   JSL $2AC7AE       ; Retest the current integer position relative to home.
2A:C699   8   8   BCS $2A:C6A3      ; Outside, skip both integration and decrement.
2A:C69B   8   8   JSL $00D9AF       ; Add horizontal velocity and subtract upward velocity.
2A:C69F   8   8   DEC $35           ; Consume one of the twenty movement visits.
2A:C6A1   8   8   BNE $2A:C6A5      ; Keep moving unless the count reaches zero.
2A:C6A3   8   8   STZ $02           ; Return to choosing without clearing the stored velocity words.
2A:C6A5   8   8   RTS
```

### 2A:C6A6

End preparation and suppress the companion.

```asm
; Source    M   X   Instruction       Interpretation
2A:C6A6   8   8   LDA $03
2A:C6A8   8   8   BNE $2A:C6D9      ; A nonzero internal phase selects ongoing discharge.
2A:C6AA   8   8   JSL $08C673       ; Advance preparation before reading flags.
2A:C6AE   8   8   LDA $0F
2A:C6B0   8   8   BPL $2A:C6D8      ; Wait for script flag bit 7.
2A:C6B2   8   8   LDA #$B4
2A:C6B4   8   8   STA $35           ; Arm 180 discharge visits.
2A:C6B6   8   8   LDA #$02
2A:C6B8   8   8   STA $26           ; Set contact damage to two.
2A:C6BA   8   8   STZ $37           ; Make the body eligible every visit.
2A:C6BC   8   8   LDA #$02
2A:C6BE   8   8   JSL $08C690       ; Select body script two.
2A:C6C2   8   8   LDA $33
2A:C6C4   8   8   STA $11           ; Restore original attributes.
2A:C6C6   8   8   REP #$10
2A:C6C8   8  16   LDX #$CDFB
2A:C6CB   8  16   STX $20           ; Swap to the wider descriptor.
2A:C6CD   8  16   LDX $38           ; Use the companion pointer as a 16-bit index.
2A:C6CF   8  16   LDA #$04
2A:C6D1   8  16   STA $0002,X       ; Set child action four. This points directly at the return instruction.
2A:C6D4   8  16   SEP #$10
2A:C6D6   8   8   INC $03           ; Advance the attack phase without decrementing its new timer.
2A:C6D8   8   8   RTS
```

### 2A:C6D9

Restore normal collision on expiry without restarting either script.

```asm
; Source    M   X   Instruction       Interpretation
2A:C6D9   8   8   LDA $33
2A:C6DB   8   8   STA $11           ; Restore the saved attributes before advancing.
2A:C6DD   8   8   JSL $08C673       ; Advance discharge first.
2A:C6E1   8   8   LDA $0F
2A:C6E3   8   8   BEQ $2A:C6EB      ; Only zero skips the feedback call.
2A:C6E5   8   8   LDA #$74
2A:C6E7   8   8   JSL $00851E       ; Submit marker feedback before the counter decrement.
2A:C6EB   8   8   DEC $35
2A:C6ED   8   8   BNE $2A:C702      ; A nonzero remainder keeps the companion suppressed.
2A:C6EF   8   8   REP #$20
2A:C6F1  16   8   LDA #$CDF6
2A:C6F4  16   8   STA $20           ; Restore the ordinary contact descriptor.
2A:C6F6  16   8   SEP #$20
2A:C6F8   8   8   LDA #$02
2A:C6FA   8   8   STA $26           ; Write two to contact damage.
2A:C6FC   8   8   STA $37           ; Re-enable alternating body eligibility. The child stays paused until another decision writes its action.
2A:C6FE   8   8   STZ $02           ; Return to choosing.
2A:C700   8   8   STZ $03           ; Reset attack phase. Neither a new body selector nor a companion command is issued here.
2A:C702   8   8   RTS
```

### 2A:C707

Measure integer horizontal separation with word wrap.

```asm
; Source    M   X   Instruction       Interpretation
2A:C707   8   8   STZ $34           ; Default to far.
2A:C709   8   8   REP #$20
2A:C70B  16   8   LDA $05
2A:C70D  16   8   SEC
2A:C70E  16   8   SBC $09DD         ; Subtract player X from body X in 16 bits.
2A:C711  16   8   BPL $2A:C717      ; Only negative differences need two's complement.
2A:C713  16   8   EOR #$FFFF
2A:C716  16   8   INC A
2A:C717  16   8   CMP #$0020
2A:C71A  16   8   BCS $2A:C720      ; Unsigned magnitude 32 and above stays far.
2A:C71C  16   8   LDX #$01
2A:C71E  16   8   STX $34           ; Store one in the byte near flag.
2A:C720  16   8   SEP #$30          ; Leave both registers in byte mode.
2A:C722   8   8   RTS
```

### 2A:C723

Use a sign-preserving right shift for each velocity component.

```asm
; Source    M   X   Instruction       Interpretation
2A:C723  16   8   STA $0000         ; Save the input word in scratch.
2A:C726  16   8   AND #$8000
2A:C729  16   8   STA $0002         ; Save bit 15 separately.
2A:C72C  16   8   LDA $0000
2A:C72F  16   8   LSR A             ; Shift the original word logically.
2A:C730  16   8   ORA $0002         ; Reinsert the sign, rounding negative odd values downward.
2A:C733  16   8   RTS
```

### 2A:C7AE

Prepare unsigned home limits in absolute scratch.

```asm
; Source    M   X   Instruction       Interpretation
2A:C7AE   8   8   REP #$20
2A:C7B0  16   8   LDA #$0080
2A:C7B3  16   8   STA $0000         ; Horizontal limit 128 pixels.
2A:C7B6  16   8   LDA #$0064
2A:C7B9  16   8   STA $0002         ; Vertical limit 100 pixels.
2A:C7BC  16   8   LDA $3A
2A:C7BE  16   8   STA $0004         ; Supply the stored home X.
2A:C7C1  16   8   LDA $3C
2A:C7C3  16   8   STA $0006         ; Supply the stored home Y.
2A:C7C6  16   8   JML $2ACD59       ; Tail-call the common comparison with wide A.
```

### 2A:CD59

Compare magnitudes of signed wrapped coordinate differences.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD59  16   8   REP #$20
2A:CD5B  16   8   LDA $05
2A:CD5D  16   8   SEC
2A:CD5E  16   8   SBC $0004         ; Compute current X minus home X.
2A:CD61  16   8   BPL $2A:CD67      ; Negate the signed word only when negative.
2A:CD63  16   8   EOR #$FFFF
2A:CD66  16   8   INC A
2A:CD67  16   8   CMP $0000
2A:CD6A  16   8   BCS $2A:CD81      ; Equality with the X limit also counts as outside.
2A:CD6C  16   8   LDA $08
2A:CD6E  16   8   SEC
2A:CD6F  16   8   SBC $0006         ; Compute Y minus home Y.
2A:CD72  16   8   BPL $2A:CD78      ; Apply the same signed magnitude rule.
2A:CD74  16   8   EOR #$FFFF
2A:CD77  16   8   INC A
2A:CD78  16   8   CMP $0002
2A:CD7B  16   8   BCS $2A:CD81      ; Equality with the Y limit is outside.
2A:CD7D  16   8   SEP #$20
2A:CD7F   8   8   CLC               ; Return carry clear only when both strict tests passed.
2A:CD80   8   8   RTL
```

### 2A:CD81

Signal an out-of-bounds point.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD81  16   8   SEP #$21          ; Set both the accumulator byte-width flag and carry.
2A:CD83   8   8   RTL
```

### 2A:C5B2

Consume the negative weapon result before retiring the companion.

```asm
; Source    M   X   Instruction       Interpretation
2A:C5B2   8   8   LDA $33
2A:C5B4   8   8   STA $11           ; Restore the original attributes.
2A:C5B6   8   8   JSL $08E0F0       ; Try the initial type 1 effect before any fragments.
2A:C5BA   8   8   LDX #$05          ; Start the six-entry byte table at index five.
2A:C5BC   8   8   PHX               ; Save the loop index before the allocator replaces X.
2A:C5BD   8   8   LDA $CE00,X       ; Read one fragment variant in descending order.
2A:C5C0   8   8   JSR $C756         ; Attempt one fragment. Failure still returns to the same loop.
2A:C5C3   8   8   PLX               ; Restore the byte index.
2A:C5C4   8   8   DEX
2A:C5C5   8   8   BPL $2A:C5BC      ; Repeat through index zero, even if a preceding allocation failed.
2A:C5C7   8   8   JSR $C734         ; Attempt the final type 1 ID $0C variant 3.
2A:C5CA   8   8   LDA #$02
2A:C5CC   8   8   JSL $08DFF5       ; Use drop row two, then fall through to the ID-checked companion retirement at $C5D0.
```

### 08:E0F0

Prepare the initial death effect.

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Submit feedback before the allocation attempt.
08:E0F7   8   8   REP #$20
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Copy body X to scratch.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002         ; Copy body Y.
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; Write $0508 as two consecutive selector bytes.
08:E109  16   8   BRA $08:E0BF      ; Tail-branch with wide A to the effect allocator.
```

### 08:E0BF

Attempt the initial effect in the type 1 pool.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF  16   8   REP #$10
08:E0C1  16  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; Acquire a short slot with byte A and wide X on return.
08:E0C7   8  16   BNE $08:E0EE      ; Exhaustion jumps to status restoration.
08:E0C9   8  16   INC $0000,X       ; Mark the new slot active.
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; Write ID $02.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Copy low byte $08 of the packed setup word.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Copy high byte $05 as the variant.
08:E0DD   8  16   STZ $0018,X       ; Clear +$18.
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Copy integer X.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Copy integer Y.
08:E0EE  16  16   PLP               ; Restore incoming processor status from $E0F0.
```

### 08:E0EF

Return to the fragment loop setup.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF   8   8   RTL               ; The Jelly Seeker caller resumes with byte A and indices.
```

### 2A:C756

Preserve one requested fragment variant across the allocator.

```asm
; Source    M   X   Instruction       Interpretation
2A:C756   8   8   STA $0000         ; Save the variant byte in absolute scratch.
2A:C759   8   8   JSL $00DA97       ; Try a type 1 slot. X returns wide.
```

### 2A:C75D

Initialize one fragment with three conditional random draws.

```asm
; Source    M   X   Instruction       Interpretation
2A:C75D   8  16   BNE $2A:C7AB      ; A failed allocation reaches $C7AB before any random draws.
2A:C75F   8  16   INC $0000,X       ; Activate the slot.
2A:C762   8  16   LDA #$2B
2A:C764   8  16   STA $000A,X       ; Set ID $2B.
2A:C767   8  16   LDA $0000
2A:C76A   8  16   STA $000B,X       ; Restore the saved variant into child +$0B.
2A:C76D   8  16   JSL $08CB42       ; First draw supplies one attribute bit.
2A:C771   8  16   AND #$40
2A:C773   8  16   EOR $11
2A:C775   8  16   STA $0011,X       ; XOR only random bit 6 with the restored body attributes.
2A:C778   8  16   STZ $001F,X       ; Clear the high acceleration byte.
2A:C77B   8  16   LDA #$20
2A:C77D   8  16   STA $001E,X       ; Set the low acceleration byte to $20.
2A:C780   8  16   REP #$20
2A:C782  16  16   STZ $000C,X       ; Clear the event link as a word.
2A:C785  16  16   LDA $05
2A:C787  16  16   STA $0005,X       ; Copy integer X.
2A:C78A  16  16   LDA $08
2A:C78C  16  16   STA $0008,X       ; Copy integer Y.
2A:C78F  16  16   JSL $08CB42       ; Second draw selects horizontal speed.
2A:C793  16  16   AND #$000E        ; Limit Y to even byte offsets $00 through $0E.
2A:C796  16  16   TAY
2A:C797  16  16   LDA $CE06,Y
2A:C79A  16  16   STA $001A,X       ; Write the indexed horizontal word.
2A:C79D  16  16   JSL $08CB42       ; Third draw independently selects upward speed.
2A:C7A1  16  16   AND #$000E
2A:C7A4  16  16   TAY
2A:C7A5  16  16   LDA $CE16,Y
2A:C7A8  16  16   STA $001C,X       ; Write the indexed vertical word.
2A:C7AB  16  16   SEP #$30          ; Restore byte widths on success and failure.
2A:C7AD   8   8   RTS
```

### 2A:C734

Request a final short slot after all six fragments.

```asm
; Source    M   X   Instruction       Interpretation
2A:C734   8   8   JSL $00DA97       ; Use the same type 1 pool as the still-live companion.
```

### 2A:C738

Initialize the final effect at the parent position.

```asm
; Source    M   X   Instruction       Interpretation
2A:C738   8  16   BNE $2A:C753      ; Exhaustion skips all writes.
2A:C73A   8  16   INC $0000,X       ; Activate the short slot.
2A:C73D   8  16   LDA #$0C
2A:C73F   8  16   STA $000A,X       ; Assign effect ID $0C.
2A:C742   8  16   LDA #$03
2A:C744   8  16   STA $000B,X       ; Assign variant 3.
2A:C747   8  16   REP #$20
2A:C749  16  16   LDA $05
2A:C74B  16  16   STA $0005,X       ; Copy body X.
2A:C74E  16  16   LDA $08
2A:C750  16  16   STA $0008,X       ; Copy body Y.
2A:C753  16  16   SEP #$30          ; Restore byte widths.
2A:C755   8   8   RTS
```

### 08:DFF5

Choose a separate drop outcome with a single byte draw.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A             ; Multiply caller row two by eight.
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A             ; Back up one index before entering the subtraction loop.
08:DFF9   8   8   TAX
08:DFFA   8   8   JSL $08CB42       ; Draw one random byte after all fragment attempts.
08:DFFE   8   8   INX               ; First trial uses table index $10.
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; Subtract successive weights $BE, $2A, $18 from $06:B0A6. These total 256.
08:E003   8   8   BCS $08:DFFE      ; Only continue when no borrow occurred.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Keep the within-row outcome index.
08:E008   8   8   ASL A
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Only the first three jump words are reachable for row two.
```

### 08:E035

No item request for random values 0 through 189.

```asm
; Source    M   X   Instruction       Interpretation
08:E035   8   8   RTL               ; Return directly to the body's companion cleanup.
```

### 08:E02A

Choose type 0 variant two for random values 190 through 231.

```asm
; Source    M   X   Instruction       Interpretation
08:E02A   8   8   LDA #$02          ; Select variant two.
08:E02C   8   8   JMP $E036         ; Jump into the type 0 allocation path.
```

### 08:E026

Choose type 0 variant zero for random values 232 through 255.

```asm
; Source    M   X   Instruction       Interpretation
08:E026   8   8   LDA #$00          ; Select variant zero.
08:E028   8   8   BRA $08:E02C      ; Reuse the jump at $E02C.
```

### 08:E036

Request a type 0 slot for an item outcome.

```asm
; Source    M   X   Instruction       Interpretation
08:E036   8   8   REP #$10
08:E038   8  16   STA $0000         ; Preserve the variant while X is widened.
08:E03B   8  16   JSL $00DA7D       ; The type 0 allocator scans $30-byte records at $1518, independent of short-slot exhaustion.
```

### 08:E03F

Create the selected item if a type 0 slot is available.

```asm
; Source    M   X   Instruction       Interpretation
08:E03F   8  16   BNE $08:E05D      ; No vacancy skips initialization.
08:E041   8  16   INC $0000,X       ; Activate the slot.
08:E044   8  16   LDA #$02
08:E046   8  16   STA $000A,X       ; Set type 0 ID $02.
08:E049   8  16   LDA $0000
08:E04C   8  16   STA $000B,X       ; Assign the chosen variant.
08:E04F   8  16   REP #$20
08:E051  16  16   LDA $05
08:E053  16  16   STA $0005,X       ; Copy integer X.
08:E056  16  16   LDA $08
08:E058  16  16   STA $0008,X       ; Copy integer Y.
08:E05B  16  16   SEP #$20
08:E05D   8  16   SEP #$10          ; Narrow the indices before returning to the body.
08:E05F   8   8   RTL
```

### 00:F7AE

Dispatch the fragments through their own veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F7AE   8   8   JSL $01F068       ; The shared handler receives type 1 ID $2B.
00:F7B2   8   8   RTS
```

### 00:F717

Dispatch the final effect through its own veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F717   8   8   JSL $01EB6A       ; The shared handler receives type 1 ID $0C.
00:F71B   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X2-JellySeeker.md`
- `docs/enemies/native/jelly-seeker-source.json`
- `XSharp.Enemies.Common/Native/JellySeekerControl.cs`
- `XSharp.Enemies.X2/Enemies/Functional/JellySeeker.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Tests/JellySeekerControlTests.cs`
- `XSharp.Tests/X2JellySeekerReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`

## Open questions

- The managed control models the body phases, timing and swim choices. The reviewed JellySeeker host has no independently allocated ID $23, no corresponding allocation-failure exit and no alternating body/companion calls. Its hitbox switches with Discharging. Generic host combat and destruction may perform other work outside these two files.
- Static slot and presentation calls do not prove that either part renders. Held passes, queue capacity, delayed child initialization and slot reuse can alter the observable sequence. No emulator, replay, rendering or build was run.
- The body checks only the linked slot ID during cleanup. This review does not establish whether independent retirement or reuse can invalidate the saved reference in a live room. The six debris requests are traced through their initial fields, not their complete downstream lifetimes.
