# X2 — Pararoid R-5 capture, input edges and detached wall recovery

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. All eight earlier source spans match. The type 3 event ID $0B resolves to $01:B449 through $00:FBA4 and $00:FC99. Packaged events/native.json contains 19 matching records in 01 and five in 11. Eight of the 19 use subtype $40, the rest use zero. These are placements, not a live spawn count. The detached wall return sets mode two without clearing the nested hop byte. The mode-two pointer skips the initialization clears. The ordinary input producer also shows that the two-point escape event is a new direction from neutral. The live adapter supplies the reverse transition. The attached and detached contact gates are separate from the weapon gate.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$00 | 1 | A nonzero status admits the ordinary pass. Records run from $0D18 to $1098 inclusive with stride $40. No actor-specific child link is established. | `00:D1C3`, `00:D1C9`, `00:D1D8`, `00:D1DB` |
| Actor direct page | +$0A | 1 | Actor ID. The dispatch uses twice $0B, while common setup doubles the decremented ID. | `00:D221`, `00:D223`, `00:DA2A`, `00:DA2C` |
| Actor direct page | +$0B | 1 | Subtype ORed into the initial flags. Package values are zero and $40. | `01:B4AD`, `01:B4AF` |
| Actor direct page | +$01 | 1 | Even offset into the nine mode words. Capture selects $0E and release $10. A detached wall can restore two. | `01:B44D`, `01:B8D4`, `01:B6FE`, `01:B7F8` |
| Actor direct page | +$02 | 1 | Mode-dependent byte offset used by jump, attachment and detachment. | `01:B58B`, `01:B61E`, `01:B738`, `01:B7FA` |
| Actor direct page | +$03 | 1 | Nested detached hop offset. A wall at step six retains this byte, unlike ordinary detached descent setup. | `01:B4E6`, `01:B773`, `01:B7C3`, `01:B7EF`, `01:B7FA` |
| Actor direct page | +$11 | 1 | Bit 6 is facing. The attachment branch copies it from player flags. Detachment inverts it. | `01:B4AF`, `01:B695`, `01:B767`, `01:B769` |
| Actor direct page | +$20 | 2 | Bank $06 descriptor offset in the reviewed layout. $C199 and $C1A3 share a combat half. Their terrain X offsets differ. | `01:B4D8`, `01:B5DD`, `01:B75F`, `01:B7B8`, `01:B84A` |
| Actor direct page | +$26 | 1 | Base contact damage two. The latch can bypass contact independently of HP. | `01:B4BD`, `01:B489` |
| Actor direct page | +$27 | 1 | Initial HP five. Mask bit 7 before testing lethal damage. | `01:B4B9`, `01:B473`, `01:B475` |
| Actor direct page | +$28 | 1 | Common default three is overridden to receiver row one. | `00:DA28`, `01:B4AB` |
| Actor direct page | +$33 | 1 | Acquisition sets one. Contact remains suppressed beyond entry to detached mode until a later clear, including a completed detached landing or rejected capture. | `01:B8DA`, `01:B487`, `01:B489`, `01:B84E`, `01:B8DF` |
| Actor direct page | +$35 | 1 | Subtype-derived saved display bits $0E, merged at entry and removed from +$11 on an accepted hit. | `01:B4B5`, `01:B449`, `01:B471` |
| Actor direct page | +$37 | 1 | Even input word offset chosen from a single random draw masked with six. | `01:B8C2`, `01:B8C4`, `01:B712` |
| Actor direct page | +$38 | 1 | Escape count tested before new credit. Direction contributes two and any selected action contributes one per update. | `01:B8CA`, `01:B69B`, `01:B69F`, `01:B6AF`, `01:B6B1`, `01:B6BD` |
| Actor direct page | +$39 | 1 | Pulse clock. A 16-bit read includes the next byte, masked away. Non-shot requests increment the low byte only. | `01:B726`, `01:B728`, `01:B735` |
| Actor direct page | +$3A | 1 | One permits ordinary collision. Zero enters probe suppression until the contact nibble clears. | `01:B4CD`, `01:B763`, `01:B85E`, `01:B86E` |
| Shared WRAM | $0A10 | 2 | Previous held input in the ordinary path. The high byte at $0A11 supplies the previous direction nibble. | `00:E533`, `00:E55C`, `01:B6A1` |
| Shared WRAM | $0A12 | 2 | Current held AND complement of previous held. Aliases player +$3A before overlay merging. | `00:E565`, `08:9450` |
| Shared WRAM | $0A78 | 2 | Saved edge word at player +$A0. Bit $4000 may be removed by forced shot. The direction bits occupy the low nibble of $0A79. | `08:9452`, `08:9461`, `01:B6A8`, `01:B6B5` |
| Shared WRAM | $0A74 | 2 | Pending held input, player +$9C. Shot removes its own hold. The player consumes and clears the word. | `01:B717`, `01:B722`, `08:9463`, `08:948D`, `01:B756` |
| Shared WRAM | $0A76 | 2 | Pending presses at player +$9E. Non-shot masks survive only on every eighth active call. | `01:B71A`, `01:B730`, `08:9467`, `08:948F`, `01:B759` |
| Shared WRAM | $09D9 | 2 | Player outer state low and action high. The six exact rejected words are tested during both acquisition and attachment. | `01:B893`, `01:B6C3`, `01:B8B2`, `01:B6E2` |
| Shared WRAM | $0A62 | 1 | Player +$8A. A nonzero byte prevents new acquisition before HP and overlap are tested. | `01:B87F`, `01:B882` |
| Data bank $06 | $C1B7 | 4 | Two little-endian upward speeds 1008 and 784. An ordinary jump chooses by byte offset zero or two. Detached hops take the second word. | `01:B5BD`, `01:B5C1`, `01:B796` |
| Data bank $06 | $C1BB | 8 | Four little-endian masks at offsets zero, two, four and six are $4000, $8000, $0080 and $8000. Jump occupies two entries. | `01:B714`, `01:B72D`, `01:B8C2` |
| Data bank $06 | $C1C3 | 256 | 128 signed X,Y byte pairs indexed by twice the low seven pose bits. Mirroring affects X alone. | `01:B641`, `01:B645`, `01:B668`, `01:B673` |
| Data bank $06 | $C199 | 20 | Two consecutive ten-byte descriptors at $C199 and $C1A3. The first five bytes are identical in both. The second half changes its signed X byte from -4 to zero, retaining the remaining four bytes. | `01:B4D5`, `01:B5DA`, `01:B75C`, `01:B7B5`, `01:B847` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBA4` | `99 FC` | `00` | `00:FC99` | `00:D225` | Event $0B indexes the program-bank word at $00:FBA4. |
| `00:FC9A` | `49 B4 01` | encoded | `01:B449` | `00:FC99` | Long actor call in the five-byte veneer. |
| `01:B493` | `A5 B4` | `01` | `01:B4A5` | `01:B44F` | Offset $00 selects initialization. |
| `01:B495` | `E8 B4` | `01` | `01:B4E8` | `01:B44F` | Offset $02 selects ordinary fall after the two clear instructions. |
| `01:B497` | `33 B5` | `01` | `01:B533` | `01:B44F` | Offset $04 selects landing. |
| `01:B499` | `5D B8` | `01` | `01:B85D` | `01:B44F` | Offset $06 selects immediate return with contact bypass. |
| `01:B49B` | `5C B5` | `01` | `01:B55C` | `01:B44F` | Offset $08 selects facing. |
| `01:B49D` | `8B B5` | `01` | `01:B58B` | `01:B44F` | Offset $0A selects jump. |
| `01:B49F` | `1D B6` | `01` | `01:B61D` | `01:B44F` | Offset $0C selects immediate return. |
| `01:B4A1` | `1E B6` | `01` | `01:B61E` | `01:B44F` | Offset $0E selects attachment. |
| `01:B4A3` | `38 B7` | `01` | `01:B738` | `01:B44F` | Offset $10 selects detachment. |
| `01:B59F` | `A5 B5` | `01` | `01:B5A5` | `01:B58D` | Offset $00 selects launch preparation. |
| `01:B5A1` | `D0 B5` | `01` | `01:B5D0` | `01:B58D` | Offset $02 selects animation marker. |
| `01:B5A3` | `E6 B5` | `01` | `01:B5E6` | `01:B58D` | Offset $04 selects airborne step. |
| `01:B703` | `07 B7` | `01` | `01:B707` | `01:B620` | Offset $00 selects arming on bit six. |
| `01:B705` | `10 B7` | `01` | `01:B710` | `01:B620` | Offset $02 selects input injection. |
| `01:B74C` | `54 B7` | `01` | `01:B754` | `01:B73A` | Offset $00 selects release cleanup. |
| `01:B74E` | `73 B7` | `01` | `01:B773` | `01:B73A` | Offset $02 selects nested hop dispatch. |
| `01:B750` | `FD B7` | `01` | `01:B7FD` | `01:B73A` | Offset $04 selects descent. |
| `01:B752` | `3F B8` | `01` | `01:B83F` | `01:B73A` | Offset $06 selects detached landing. |
| `01:B778` | `80 B7` | `01` | `01:B780` | `01:B775` | Offset $00 selects hop launch. |
| `01:B77A` | `AB B7` | `01` | `01:B7AB` | `01:B775` | Offset $02 selects marker wait. |
| `01:B77C` | `C1 B7` | `01` | `01:B7C1` | `01:B775` | Offset $04 selects delay. |
| `01:B77E` | `C6 B7` | `01` | `01:B7C6` | `01:B775` | Offset $06 selects ascent and wall override. |
| `00:98F4` | `2E E5` | `00` | `00:E52E` | `00:98F3` | Ordinary input producer. |
| `00:CEA5` | `28 94 08` | encoded | `08:9428` | `00:CEA4` | Player wrapper. |
| `00:CEEF` | `C1 D1` | `00` | `00:D1C1` | `00:CEEE` | Ordinary actor pass. |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Actor dispatcher. |
| `01:B4A6` | `22 DA 00` | encoded | `00:DA22` | `01:B4A5` | Common initialization. |
| `01:B530` | `7D B8` | `01` | `01:B87D` | `01:B52F` | Falling capture. |
| `01:B61A` | `7D B8` | `01` | `01:B87D` | `01:B619` | Jump capture. |
| `01:B8B7` | `65 D8 08` | encoded | `08:D865` | `01:B8B6` | Overlap test. |
| `01:B8BF` | `42 CB 08` | encoded | `08:CB42` | `01:B8BE` | Successful capture draw. |
| `01:B46A` | `9A D7 08` | encoded | `08:D79A` | `01:B469` | Weapon scan. |
| `01:B48C` | `52 D7 08` | encoded | `08:D752` | `01:B48B` | Player contact. |
| `01:B484` | `4B DB 00` | encoded | `00:DB4B` | `01:B483` | Lethal retirement. |
| `01:B7CB` | `5E B8` | `01` | `01:B85E` | `01:B7CA` | Collision suppression test. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:98EE

Follow ordinary play into input sampling and actor updates.

```asm
; Source    M   X   Instruction       Interpretation
00:98EE   8   8   LDA $1F24
00:98F1   8   8   BNE $00:98F6      ; Skip the input helper when inhibited.
00:98F3   8   8   JSR $E52E         ; Save previous held input and derive new edges.
00:98F6   8   8   LDA $1F37
00:98F9   8   8   BNE $00:9948      ; The pause branch bypasses this ordinary route.
00:98FB   8   8   JSL $08CB42       ; Update the shared random state.
00:98FF   8   8   JSR $CE73         ; Enter the scene update.
```

### 00:E52E

Establish the direction history and newly pressed bits.

```asm
; Source    M   X   Instruction       Interpretation
00:E52E   8   8   REP #$20          ; Widen A for the whole input word.
00:E530  16   8   LDA $0A0E
00:E533  16   8   STA $0A10         ; Save the old held word at $0A10. Its high byte is $0A11.
00:E536  16   8   SEP #$30          ; Return to byte widths.
00:E538   8   8   LDA $A8
00:E53A   8   8   LSR A
00:E53B   8   8   LSR A
00:E53C   8   8   AND #$3C
00:E53E   8   8   STA $02           ; Stage the mapped button source.
00:E540   8   8   LDA $A9
00:E542   8   8   AND #$C0
00:E544   8   8   TSB $02           ; Merge the top button bits.
00:E546   8   8   LDA $A9
00:E548   8   8   LSR A
00:E549   8   8   LSR A
00:E54A   8   8   LSR A
00:E54B   8   8   LSR A
00:E54C   8   8   AND #$03
00:E54E   8   8   TSB $02           ; Merge the remaining mapped sources.
00:E550   8   8   LDA $A9
00:E552   8   8   AND #$0F
00:E554   8   8   STA $0A0F         ; Install the current four direction bits at $0A0F.
00:E557   8   8   JSR $E56B         ; Merge configured actions.
00:E55A   8   8   REP #$20
00:E55C  16   8   LDA $0A10
00:E55F  16   8   EOR #$FFFF        ; Complement previous held input.
00:E562  16   8   AND $0A0E         ; Intersect with current held input.
00:E565  16   8   STA $0A12         ; Store newly pressed bits in $0A12, player +$3A.
00:E568  16   8   SEP #$20
00:E56A   8   8   RTS
```

### 00:CE9F

Process the player before the main enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CE9F   8   8   LDX $1F24
00:CEA2   8   8   BNE $00:CEA8      ; A nonzero inhibit flag skips this player update.
00:CEA4   8   8   JSL $089428       ; Enter the player wrapper when allowed.
```

### 08:9428

Map the player direct page.

```asm
; Source    M   X   Instruction       Interpretation
08:9428   8   8   PHP               ; Save status.
08:9429   8   8   PHD               ; Save the active direct page.
08:942A   8   8   SEP #$30          ; Select byte registers.
08:942C   8   8   PEA $09D8
08:942F   8   8   PLD               ; Install $09D8 so +$A0 means $0A78.
```

### 08:944E

Snapshot edges and merge the pending interference words.

```asm
; Source    M   X   Instruction       Interpretation
08:944E   8   8   REP #$20
08:9450  16   8   LDA $3A
08:9452  16   8   STA $A0           ; Copy player +$3A into +$A0 before adding forced presses.
08:9454  16   8   LDA $9C
08:9456  16   8   ORA $9E
08:9458  16   8   AND #$4000        ; Inspect bit $4000 of the combined overlays.
08:945B  16   8   BEQ $08:9463      ; When absent keep all original bits.
08:945D  16   8   TRB $36           ; Otherwise remove the physical shot from held input.
08:945F  16   8   TRB $3A           ; Remove shot from current presses.
08:9461  16   8   TRB $A0           ; Remove it from the escape snapshot too.
08:9463  16   8   LDA $9C
08:9465  16   8   TSB $36           ; OR the pending held word into +$36.
08:9467  16   8   LDA $9E
08:9469  16   8   TSB $3A           ; OR the pending press word into +$3A. These forced bits are not copied back into +$A0.
08:946B  16   8   SEP #$20
```

### 08:948B

Consume both pending input words.

```asm
; Source    M   X   Instruction       Interpretation
08:948B   8   8   REP #$20
08:948D  16   8   STZ $9C           ; Clear the held overlay after player processing.
08:948F  16   8   STZ $9E           ; Clear the press overlay. The later actor pass can queue the next pair.
08:9491  16   8   SEP #$20
```

### 00:CEE4

Choose the main actor pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE4   8   8   LDA $1F27
00:CEE7   8   8   BEQ $00:CEEE      ; Zero selects ordinary actor work.
00:CEE9   8   8   JSR $D1E3         ; Otherwise invoke the alternate pass.
00:CEEC   8   8   BRA $00:CEF1      ; Skip the ordinary call on that branch.
```

### 00:CEEE

Enter the ordinary main-slot loop.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; This scene call follows the player input merge.
```

### 00:D1C1

Visit up to fifteen 64-byte main actor records.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; Start at $0D18.
00:D1C6  16   8   TCD               ; Install the slot as direct page.
00:D1C7  16   8   SEP #$30          ; Restore byte widths for each record.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip a zero status byte.
00:D1CD   8   8   JSR $D211         ; Run the actor with a coordinate snapshot.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A change of the shared gate transfers to the alternate pass.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Add the $40-byte stride.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Repeat below the exclusive $10D8 limit.
00:D1E0  16   8   SEP #$30          ; Restore both byte widths.
00:D1E2   8   8   RTS
```

### 00:D211

Dispatch by doubling the actor ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save integer X at +$22.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save integer Y at +$24.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear display bit 7.
00:D221   8   8   LDA $0A           ; Load ID $0B for this actor.
00:D223   8   8   ASL A             ; Double in byte mode to get $16.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Bank-zero table $FB8E plus $16 reads the word at $FBA4.
```

### 00:FC99

Enter the actor in bank one.

```asm
; Source    M   X   Instruction       Interpretation
00:FC99   8   8   JSL $01B449       ; The long call retains the actor direct page.
00:FC9D   8   8   RTS               ; Return to the original near caller.
```

### 01:B449

Restore display bits and call the current mode.

```asm
; Source    M   X   Instruction       Interpretation
01:B449   8   8   LDA $35
01:B44B   8   8   TSB $11           ; Merge saved bits from +$35 into +$11.
01:B44D   8   8   LDX $01           ; No index scaling here. The states are even byte offsets.
01:B44F   8   8   JSR ($B493,X)     ; Nine program-bank words end immediately before initialization.
```

### 01:B452

Arbitrate weapon scans after the mode handler.

```asm
; Source    M   X   Instruction       Interpretation
01:B452   8   8   LDA $01           ; Read the resulting mode. Widths here show the normal byte return. Some capture rejections retain 16-bit indexes, unused before the scan.
01:B454   8   8   CMP #$06
01:B456   8   8   BEQ $01:B48F      ; Mode six bypasses both scans.
01:B458   8   8   LDA $09DA
01:B45B   8   8   CMP #$58
01:B45D   8   8   BEQ $01:B469      ; Player action $58 admits a weapon check even if attached.
01:B45F   8   8   CMP #$42
01:B461   8   8   BEQ $01:B469      ; Action $42 does likewise.
01:B463   8   8   LDA $01
01:B465   8   8   CMP #$0E
01:B467   8   8   BEQ $01:B487      ; For other player actions mode $0E bypasses weapons.
01:B469   8   8   JSL $08D79A       ; Run the shared weapon scanner.
01:B46D   8   8   BEQ $01:B487      ; Zero suppresses the hit reaction.
01:B46F   8   8   LDA #$0E
01:B471   8   8   TRB $11           ; Clear bits 1 through 3 for an accepted hit.
01:B473   8   8   LDA $27
01:B475   8   8   AND #$7F          ; Ignore the high HP flag.
01:B477   8   8   BNE $01:B487      ; A survivor goes to the contact gate.
01:B479   8   8   JSL $08E0F0       ; Lethal damage calls the common effect service.
01:B47D   8   8   LDA #$02
01:B47F   8   8   JSL $08DFF5       ; Pass selector two to the drop service.
01:B483   8   8   JML $00DB4B       ; Retire through the long cleanup jump.
```

### 01:B487

Check the latch independently of the current mode.

```asm
; Source    M   X   Instruction       Interpretation
01:B487   8   8   LDA $33
01:B489   8   8   BNE $01:B48F      ; Any nonzero +$33 bypasses ordinary contact.
01:B48B   8   8   JSL $08D752       ; Otherwise invoke shared player contact.
01:B48F   8   8   JML $00D859       ; End through the shared display and camera service.
```

### 01:B4A5

Initialize resistance, subtype flags and the one-time state clears.

```asm
; Source    M   X   Instruction       Interpretation
01:B4A5   8   8   JSL $00DA22       ; Common initialization selects mode two and clears the speed words.
01:B4A9   8   8   LDA #$01
01:B4AB   8   8   STA $28           ; Override resistance with one.
01:B4AD   8   8   LDA $0B
01:B4AF   8   8   TSB $11           ; Merge subtype bits into the flags, including facing bit 6.
01:B4B1   8   8   LDA $11
01:B4B3   8   8   AND #$0E
01:B4B5   8   8   STA $35           ; Save bits 1 through 3 for the frame entry.
01:B4B7   8   8   LDA #$05
01:B4B9   8   8   STA $27           ; Set HP to five.
01:B4BB   8   8   LDA #$02
01:B4BD   8   8   STA $26           ; Set contact damage to two.
01:B4BF   8   8   LDA #$04
01:B4C1   8   8   STA $12           ; Set +$12 to four.
01:B4C3   8   8   LDA #$30
01:B4C5   8   8   STA $1E           ; Set gravity to 48 subpixels per update squared.
01:B4C7   8   8   STZ $2F           ; Clear the probe override.
01:B4C9   8   8   STZ $36           ; Clear +$36.
01:B4CB   8   8   LDA #$01
01:B4CD   8   8   STA $3A           ; Set the collision phase to one.
01:B4CF   8   8   STZ $04           ; Clear fractional X.
01:B4D1   8   8   STZ $07           ; Clear fractional Y.
01:B4D3   8   8   REP #$20
01:B4D5  16   8   LDA #$C199
01:B4D8  16   8   STA $20           ; Install ordinary descriptor $C199.
01:B4DA  16   8   SEP #$20
01:B4DC   8   8   LDA #$00
01:B4DE   8   8   JSL $08C690       ; Select script zero.
01:B4E2   8   8   SEP #$30
01:B4E4   8   8   STZ $02           ; Clear the first step only on the initialization fallthrough here.
01:B4E6   8   8   STZ $03           ; Clear the nested step before falling through. Mode two points past both stores.
```

### 00:DA22

Confirm the common initialization that supplies the first mode.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Select mode two.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28           ; Install default resistance three before the actor overrides it.
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A             ; Subtract one from the event ID.
00:DA2D   8   8   ASL A             ; Double to index two-byte records.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X
00:DA32   8   8   STA $16           ; Store the first lookup byte.
00:DA34   8   8   LDA $A34E,X
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18           ; Store the first derived resource field.
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Install flags before the actor ORs its subtype.
00:DA44   8   8   STZ $30           ; Clear the contact inhibit field.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Clear horizontal speed.
00:DA4A  16   8   STZ $1C           ; Clear vertical speed.
00:DA4C  16   8   STZ $1E           ; Clear the acceleration word.
00:DA4E  16   8   SEP #$20
00:DA50   8   8   RTL
```

### 01:B4E8

Run ordinary falling without resetting either nested byte.

```asm
; Source    M   X   Instruction       Interpretation
01:B4E8   8   8   LDA #$FF          ; Actual mode-two destination from the $B495 word.
01:B4EA   8   8   STA $2F           ; Set the probe override.
01:B4EC   8   8   JSL $00D98D       ; Apply acceleration and integrate.
01:B4F0   8   8   JSL $08C673       ; Advance the script.
01:B4F4   8   8   JSR $B85E         ; Test whether ordinary collision should run.
01:B4F7   8   8   BNE $01:B518      ; A nonzero result skips it.
01:B4F9   8   8   JSL $08CD5E       ; Resolve terrain.
01:B4FD   8   8   LDA $2B
01:B4FF   8   8   AND #$03
01:B501   8   8   BEQ $01:B507      ; No side contact preserves X speed.
01:B503   8   8   STZ $1A           ; Otherwise clear both horizontal bytes.
01:B505   8   8   STZ $1B           ; Clear the high byte.
01:B507   8   8   LDA $2B
01:B509   8   8   AND #$04
01:B50B   8   8   BEQ $01:B518      ; No floor contact proceeds to the falling capture test.
01:B50D   8   8   LDA #$02
01:B50F   8   8   JSL $08C690       ; Floor contact selects script two.
01:B513   8   8   LDA #$04
01:B515   8   8   STA $01           ; Commit landing mode four and return before capture.
01:B517   8   8   RTS
```

### 01:B518

Clamp and test capture during the fall.

```asm
; Source    M   X   Instruction       Interpretation
01:B518   8   8   REP #$20
01:B51A  16   8   LDA #$FB00
01:B51D  16   8   CMP $1C
01:B51F  16   8   BMI $01:B523      ; Keep speeds above the downward bound in the expected range.
01:B521  16   8   STA $1C           ; Clamp upward speed to signed -1280.
01:B523  16   8   SEP #$20
01:B525   8   8   JSL $00D813       ; Test the expanded camera margin.
01:B529   8   8   BCC $01:B52F      ; In range skip cleanup.
01:B52B   8   8   JSL $00DB4B       ; The cleanup helper returns with wide indexes.
01:B52F   8   8   JSR $B87D         ; Invoke capture even after the cleanup call returns. The helper establishes 16-bit indexes itself.
01:B532   8   8   RTS
```

### 01:B533

Restore the ordinary descriptor when the landing script ends.

```asm
; Source    M   X   Instruction       Interpretation
01:B533   8   8   STZ $2F           ; Clear the probe override.
01:B535   8   8   JSL $08C673       ; Advance the script.
01:B539   8   8   JSL $00D813       ; Test camera margins.
01:B53D   8   8   BCS $01:B557      ; Outside the margin call cleanup.
01:B53F   8   8   LDA $0F
01:B541   8   8   BPL $01:B556      ; Without bit 7 remain in landing.
01:B543   8   8   REP #$20
01:B545  16   8   LDA #$C199
01:B548  16   8   STA $20           ; Restore descriptor $C199.
01:B54A  16   8   SEP #$20
01:B54C   8   8   LDA #$08
01:B54E   8   8   STA $01           ; Select facing mode eight.
01:B550   8   8   LDA #$00
01:B552   8   8   JSL $08C690       ; Request selector zero.
01:B556   8   8   RTS
```

### 01:B557

Retire the offscreen landing.

```asm
; Source    M   X   Instruction       Interpretation
01:B557   8   8   JSL $00DB4B       ; Cleanup returns with X16.
```

### 01:B55B

Return after retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:B55B   8  16   RTS               ; The index width remains wide here.
```

### 01:B55C

Face the player using the word difference.

```asm
; Source    M   X   Instruction       Interpretation
01:B55C   8   8   LDA #$40
01:B55E   8   8   TRB $11           ; Start with facing clear.
01:B560   8   8   REP #$20
01:B562  16   8   LDA $09DD
01:B565  16   8   SEC
01:B566  16   8   SBC $05           ; Subtract actor X from player X in word mode.
01:B568  16   8   SEP #$20          ; Narrow A without changing N.
01:B56A   8   8   BMI $01:B570      ; A negative word result retains left facing.
01:B56C   8   8   LDA #$40
01:B56E   8   8   TSB $11           ; Otherwise set bit 6.
01:B570   8   8   LDA #$01
01:B572   8   8   JSL $08C690       ; Start script one.
01:B576   8   8   LDA #$0A
01:B578   8   8   STA $01           ; Select mode $0A.
01:B57A   8   8   STZ $02           ; Clear the first step.
01:B57C   8   8   JSL $08C673       ; Advance animation.
01:B580   8   8   JSL $00D813       ; Test the camera margin.
01:B584   8   8   BCC $01:B58A      ; Return if still in bounds.
01:B586   8   8   JSL $00DB4B       ; Otherwise retire.
01:B58A   8   8   RTS
```

### 01:B58B

Run a jump substate before animation and culling.

```asm
; Source    M   X   Instruction       Interpretation
01:B58B   8   8   LDX $02
01:B58D   8   8   JSR ($B59F,X)     ; Use +$02 as a byte offset into the jump table.
01:B590   8   8   JSL $08C673       ; Advance animation after the step.
01:B594   8   8   JSL $00D813       ; Check the camera margin.
01:B598   8   8   BCC $01:B59E      ; In range skip retirement.
01:B59A   8   8   JSL $00DB4B       ; Retire the slot when outside.
01:B59E   8   8   RTS
```

### 01:B5A5

Choose the launch velocity once and wait for the marker.

```asm
; Source    M   X   Instruction       Interpretation
01:B5A5   8   8   LDA #$01
01:B5A7   8   8   STA $2F           ; Set the probe override.
01:B5A9   8   8   LDA $11
01:B5AB   8   8   ASL A
01:B5AC   8   8   ASL A             ; Shift facing bit 6 into carry.
01:B5AD   8   8   REP #$20
01:B5AF  16   8   LDA #$0140
01:B5B2  16   8   BCS $01:B5B7      ; Keep +320 when facing right.
01:B5B4  16   8   LDA #$FEC0
01:B5B7  16   8   STA $1A           ; Store the signed horizontal word.
01:B5B9  16   8   JSL $08CB42       ; Draw once for vertical speed.
01:B5BD  16   8   AND #$0002        ; Mask to offsets zero and two.
01:B5C0  16   8   TAX
01:B5C1  16   8   LDA $C1B7,X       ; Read one of two words at DBR:$C1B7.
01:B5C4  16   8   STA $1C           ; Store 1008 or 784 upward subpixels per update.
01:B5C6  16   8   SEP #$20
01:B5C8   8   8   LDA #$30
01:B5CA   8   8   STA $1E           ; Set gravity to 48.
01:B5CC   8   8   LDA #$02
01:B5CE   8   8   STA $02           ; Select step two and fall through.
01:B5D0   8   8   BIT $0F
01:B5D2   8   8   BVC $01:B5E5      ; Wait for script bit 6.
01:B5D4   8   8   LDA $11
01:B5D6   8   8   ASL A
01:B5D7   8   8   ASL A
01:B5D8   8   8   REP #$20
01:B5DA  16   8   LDA #$C1A3
01:B5DD  16   8   STA $20           ; Install descriptor $C1A3.
01:B5DF  16   8   SEP #$20
01:B5E1   8   8   LDA #$04
01:B5E3   8   8   STA $02           ; Select step four.
01:B5E5   8   8   RTS
```

### 01:B5E6

Apply the ordinary jump and poll capture after collision decisions.

```asm
; Source    M   X   Instruction       Interpretation
01:B5E6   8   8   JSL $00D98D       ; Integrate gravity first.
01:B5EA   8   8   JSR $B85E         ; Check collision suppression.
01:B5ED   8   8   BNE $01:B619      ; Nonzero still enters capture.
01:B5EF   8   8   REP #$20
01:B5F1  16   8   LDA $1C
01:B5F3  16   8   SEP #$20
01:B5F5   8   8   BMI $01:B601      ; Negative upward velocity ends ascent.
01:B5F7   8   8   JSL $08CD5E       ; Otherwise resolve terrain.
01:B5FB   8   8   LDA $2B
01:B5FD   8   8   AND #$08
01:B5FF   8   8   BEQ $01:B60B      ; No ceiling contact skips the ordinary fall switch.
01:B601   8   8   STZ $1C           ; Clear low vertical speed.
01:B603   8   8   STZ $1D           ; Clear high vertical speed.
01:B605   8   8   LDA #$02
01:B607   8   8   STA $01           ; Resume mode two.
01:B609   8   8   STZ $02           ; Reset only +$02.
01:B60B   8   8   LDA $2B
01:B60D   8   8   AND #$03
01:B60F   8   8   BEQ $01:B619      ; Without side contact go directly to capture.
01:B611   8   8   STZ $1A           ; Clear the low X byte.
01:B613   8   8   STZ $1D           ; Clear the high vertical byte.
01:B615   8   8   STZ $1A           ; Repeat the low X store.
01:B617   8   8   STZ $1D           ; Repeat the high vertical store.
01:B619   8   8   JSR $B87D         ; The second direct capture call site.
01:B61C   8   8   RTS
```

### 01:B61D

Mode $0C returns immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:B61D   8   8   RTS               ; This is a one-instruction handler. No route to it is inferred.
```

### 01:B87D

Check capture eligibility before the single random draw.

```asm
; Source    M   X   Instruction       Interpretation
01:B87D   8   8   REP #$10          ; Widen indexes for player addressing.
01:B87F   8  16   LDA $0A62
01:B882   8  16   BNE $01:B8DD      ; Nonzero $0A62 prevents acquisition.
01:B884   8  16   LDX #$09D8        ; Point X at the player.
01:B887   8  16   LDA $0027,X
01:B88A   8  16   STA $0000         ; Save raw HP to scratch.
01:B88D   8  16   AND #$7F
01:B88F   8  16   BEQ $01:B8DD      ; Reject zero masked HP.
01:B891   8  16   REP #$20
01:B893  16  16   LDA $0001,X       ; Read outer state low and action high as one word.
01:B896  16  16   CMP #$0E02
01:B899  16  16   BEQ $01:B8DD      ; Reject $0E02.
01:B89B  16  16   CMP #$2202
01:B89E  16  16   BEQ $01:B8DD      ; Reject $2202.
01:B8A0  16  16   CMP #$2402
01:B8A3  16  16   BEQ $01:B8DD      ; Reject $2402.
01:B8A5  16  16   CMP #$2602
01:B8A8  16  16   BEQ $01:B8DD      ; Reject $2602.
01:B8AA  16  16   CMP #$2802
01:B8AD  16  16   BEQ $01:B8DD      ; Reject $2802.
01:B8AF  16  16   CMP #$2A02
01:B8B2  16  16   BEQ $01:B8DD      ; Reject $2A02.
01:B8B4  16  16   SEP #$20
01:B8B6   8  16   JSL $08D865       ; Test descriptor overlap.
01:B8BA   8  16   SEP #$10          ; Narrow indexes while preserving carry.
01:B8BC   8   8   BCC $01:B8DD      ; Reject carry clear without consuming a draw.
01:B8BE   8   8   JSL $08CB42       ; Draw exactly once on success.
01:B8C2   8   8   AND #$06          ; Keep one of four even byte offsets.
01:B8C4   8   8   STA $37           ; Save the input offset.
01:B8C6   8   8   LDA #$FF
01:B8C8   8   8   STA $12           ; Set +$12 to $FF.
01:B8CA   8   8   STZ $38           ; Clear the escape count, leaving pulse clock +$39 untouched.
01:B8CC   8   8   LDA #$07
01:B8CE   8   8   JSL $08C690       ; Start script seven.
01:B8D2   8   8   LDA #$0E
01:B8D4   8   8   STA $01           ; Select attachment mode $0E.
01:B8D6   8   8   STZ $02           ; Clear attachment step.
01:B8D8   8   8   LDA #$01
01:B8DA   8   8   STA $33           ; Set the separate contact latch to one.
01:B8DC   8   8   RTS
```

### 01:B8DD

Clear the contact latch when acquisition fails.

```asm
; Source    M   X   Instruction       Interpretation
01:B8DD  16  16   SEP #$20          ; Normalize A only. State-word rejection arrives with both widths wide, earlier gates with A8 and X16, and overlap rejection with both narrow.
01:B8DF   8  16   STZ $33           ; Clear +$33 for the later contact pass.
01:B8E1   8  16   RTS
```

### 01:B61E

Advance the input substate and follow the player pose without changing fractions.

```asm
; Source    M   X   Instruction       Interpretation
01:B61E   8   8   LDX $02
01:B620   8   8   JSR ($B703,X)     ; Call the marker or input routine. The shot path can return with A16. The following REP normalizes this.
01:B623   8   8   REP #$20          ; Force a word accumulator.
01:B625  16   8   LDA $09DD
01:B628  16   8   STA $05           ; Copy integer player X, retaining +$04.
01:B62A  16   8   LDA $09E0
01:B62D  16   8   STA $08           ; Copy integer player Y, retaining +$07.
01:B62F  16   8   SEP #$20
01:B631   8   8   REP #$10
01:B633   8  16   LDY $09EC         ; Read the current player script pointer with Y16.
01:B636   8  16   PHB
01:B637   8  16   LDA #$2F
01:B639   8  16   PHA
01:B63A   8  16   PLB               ; Temporarily install DBR $2F.
01:B63B   8  16   LDA $0002,Y       ; Read the pose at script offset two.
01:B63E   8  16   PLB               ; Restore the original data bank.
01:B63F   8  16   SEP #$10
01:B641   8   8   ASL A             ; Byte doubling discards the top pose bit and selects one of 128 pairs.
01:B642   8   8   TAY
01:B643   8   8   REP #$20
01:B645  16   8   LDA $C1C3,Y       ; Read signed X at DBR:$C1C3 plus Y.
01:B648  16   8   AND #$00FF
01:B64B  16   8   BIT #$0080
01:B64E  16   8   BEQ $01:B653      ; Skip sign extension for a nonnegative byte.
01:B650  16   8   ORA #$FF00
01:B653  16   8   STA $0000         ; Save the signed X offset.
01:B656  16   8   SEP #$20
01:B658   8   8   LDA #$40
01:B65A   8   8   BIT $09E9
01:B65D   8   8   REP #$20
01:B65F  16   8   BEQ $01:B66B      ; Player facing clear keeps the offset.
01:B661  16   8   LDA $0000
01:B664  16   8   EOR #$FFFF
01:B667  16   8   INC A
01:B668  16   8   STA $0000         ; Otherwise negate the signed word.
01:B66B  16   8   LDA $0000
01:B66E  16   8   CLC
01:B66F  16   8   ADC $05
01:B671  16   8   STA $05           ; Apply integer X.
01:B673  16   8   LDA $C1C4,Y       ; Read the signed Y byte of the pair.
01:B676  16   8   AND #$00FF
01:B679  16   8   BIT #$0080
01:B67C  16   8   BEQ $01:B681      ; Skip extension for nonnegative Y.
01:B67E  16   8   ORA #$FF00
01:B681  16   8   CLC
01:B682  16   8   ADC $08
01:B684  16   8   STA $08           ; Add Y without mirroring.
01:B686  16   8   SEP #$20
```

### 01:B688

Copy facing, check the old escape count, then credit physical input.

```asm
; Source    M   X   Instruction       Interpretation
01:B688   8   8   LDA $11
01:B68A   8   8   AND #$BF
01:B68C   8   8   STA $11           ; Remove the old facing bit.
01:B68E   8   8   LDA $09E9
01:B691   8   8   AND #$40
01:B693   8   8   ORA $11
01:B695   8   8   STA $11           ; Merge only player bit 6.
01:B697   8   8   JSL $08C673       ; Advance the script before testing escape.
01:B69B   8   8   LDA $38
01:B69D   8   8   CMP #$14
01:B69F   8   8   BCS $01:B6FA      ; An existing count of at least 20 exits. New increments below are not retested until another call.
01:B6A1   8   8   LDA $0A11
01:B6A4   8   8   AND #$0F
01:B6A6   8   8   BNE $01:B6B3      ; Nonzero previous direction bits skip both bonus increments.
01:B6A8   8   8   LDA $0A79
01:B6AB   8   8   AND #$0F
01:B6AD   8   8   BEQ $01:B6B3      ; Require a nonzero direction nibble in the saved edge word.
01:B6AF   8   8   INC $38           ; Add one.
01:B6B1   8   8   INC $38           ; Add a second point for the same transition.
01:B6B3   8   8   REP #$20
01:B6B5  16   8   LDA $0A78
01:B6B8  16   8   AND #$C0F0        ; Select action bits $C0F0 independently of direction.
01:B6BB  16   8   BEQ $01:B6BF      ; No selected edge skips the extra point.
01:B6BD  16   8   INC $38           ; Increment a word rooted at +$38. The high byte is +$39, with no carry at admitted counts below 20.
01:B6BF  16   8   REP #$20
01:B6C1  16   8   SEP #$10
01:B6C3  16   8   LDA $09D9         ; Repeat the player state guard without the separate $0A62 acquisition test.
01:B6C6  16   8   CMP #$0E02
01:B6C9  16   8   BEQ $01:B6FA      ; Release on $0E02.
01:B6CB  16   8   CMP #$2202
01:B6CE  16   8   BEQ $01:B6FA      ; Release on $2202.
01:B6D0  16   8   CMP #$2402
01:B6D3  16   8   BEQ $01:B6FA      ; Release on $2402.
01:B6D5  16   8   CMP #$2602
01:B6D8  16   8   BEQ $01:B6FA      ; Release on $2602.
01:B6DA  16   8   CMP #$2802
01:B6DD  16   8   BEQ $01:B6FA      ; Release on $2802.
01:B6DF  16   8   CMP #$2A02
01:B6E2  16   8   BEQ $01:B6FA      ; Release on $2A02.
01:B6E4  16   8   SEP #$20
01:B6E6   8   8   LDA $09FF
01:B6E9   8   8   AND #$7F
01:B6EB   8   8   BEQ $01:B6FA      ; Release on zero masked HP.
01:B6ED   8   8   STZ $29           ; Clear the first probe offset.
01:B6EF   8   8   STZ $2A           ; Clear the second offset.
01:B6F1   8   8   JSL $08CB5C       ; Query terrain at the attached position.
01:B6F5   8   8   CMP #$12
01:B6F7   8   8   BEQ $01:B6FA      ; Terrain code $12 also forces release.
01:B6F9   8   8   RTS
```

### 01:B6FA

Select detachment before clearing the queued words.

```asm
; Source    M   X   Instruction       Interpretation
01:B6FA   8   8   SEP #$30          ; Normalize byte widths on the common exit, including the word comparisons.
01:B6FC   8   8   LDA #$10
01:B6FE   8   8   STA $01           ; Set mode $10.
01:B700   8   8   STZ $02           ; Clear +$02 only. The contact latch is not cleared here.
01:B702   8   8   RTS
```

### 01:B707

Arm forced input on the script marker.

```asm
; Source    M   X   Instruction       Interpretation
01:B707   8   8   BIT $0F
01:B709   8   8   BVC $01:B70F      ; Return until flag bit 6 is set.
01:B70B   8   8   LDA #$02
01:B70D   8   8   STA $02           ; Arm step two without submitting any input on this call.
01:B70F   8   8   RTS
```

### 01:B710

Set pending input words and remove forced hold for shot.

```asm
; Source    M   X   Instruction       Interpretation
01:B710   8   8   REP #$20
01:B712  16   8   LDX $37           ; X remains a byte offset from the capture draw.
01:B714  16   8   LDA $C1BB,X       ; Read the mask word at DBR:$C1BB plus X.
01:B717  16   8   TSB $0A74         ; OR into pending held bits.
01:B71A  16   8   TSB $0A76         ; OR into pending press bits.
01:B71D  16   8   CMP #$4000
01:B720  16   8   BNE $01:B726      ; Non-shot masks use the pulse clock.
01:B722  16   8   TRB $0A74         ; Remove the shot hold while retaining the press.
01:B725  16   8   RTS               ; This path returns with A16 and the pulse clock untouched.
```

### 01:B726

Pulse jump or dash on every eighth active update.

```asm
; Source    M   X   Instruction       Interpretation
01:B726  16   8   LDA $39           ; Read a word but use only the low three clock bits.
01:B728  16   8   AND #$0007
01:B72B  16   8   BEQ $01:B733      ; A multiple of eight keeps the requested press.
01:B72D  16   8   LDA $C1BB,X
01:B730  16   8   TRB $0A76         ; Otherwise remove only this mask from the press word.
01:B733  16   8   SEP #$20          ; Narrow A.
01:B735   8   8   INC $39           ; Increment the byte clock.
01:B737   8   8   RTS
```

### 01:B738

Run detached motion before animation and culling.

```asm
; Source    M   X   Instruction       Interpretation
01:B738   8   8   LDX $02
01:B73A   8   8   JSR ($B74C,X)     ; Use +$02 to select a detached phase.
01:B73D   8   8   JSL $08C673       ; Advance the script.
01:B741   8   8   JSL $00D813       ; Test the camera margin.
01:B745   8   8   BCC $01:B74B      ; Stay active while inside.
01:B747   8   8   JSL $00DB4B       ; Retire when outside.
01:B74B   8   8   RTS
```

### 01:B754

Clear both input words and start the nested hop.

```asm
; Source    M   X   Instruction       Interpretation
01:B754   8   8   REP #$20
01:B756  16   8   STZ $0A74         ; Clear the whole held word, not only the selected mask.
01:B759  16   8   STZ $0A76         ; Clear the whole press word.
01:B75C  16   8   LDA #$C1A3
01:B75F  16   8   STA $20           ; Select $C1A3.
01:B761  16   8   SEP #$20
01:B763   8   8   STZ $3A           ; Clear the collision phase.
01:B765   8   8   LDA $11
01:B767   8   8   EOR #$40
01:B769   8   8   STA $11           ; Invert facing.
01:B76B   8   8   LDA #$02
01:B76D   8   8   STA $02           ; Set detached step two.
01:B76F   8   8   STZ $03           ; Reset the nested step.
01:B771   8   8   STZ $3A           ; Clear the collision phase again.
01:B773   8   8   LDX $03
01:B775   8   8   JMP ($B778,X)     ; Jump through the nested table using +$03.
```

### 01:B780

Start or rearm the detached hop.

```asm
; Source    M   X   Instruction       Interpretation
01:B780   8   8   LDA #$01
01:B782   8   8   STA $2F           ; Set the probe override.
01:B784   8   8   LDA #$04
01:B786   8   8   STA $12           ; Restore +$12 to four.
01:B788   8   8   REP #$20
01:B78A  16   8   LDA #$0140
01:B78D  16   8   BIT $10
01:B78F  16   8   BVS $01:B794      ; Facing bit 6 selects the sign.
01:B791  16   8   LDA #$FEC0
01:B794  16   8   STA $1A           ; Store signed 320.
01:B796  16   8   LDA $C1B9
01:B799  16   8   STA $1C           ; Use the fixed second speed of 784.
01:B79B  16   8   SEP #$20
01:B79D   8   8   LDA #$30
01:B79F   8   8   STA $1E           ; Store gravity 48.
01:B7A1   8   8   LDA #$02
01:B7A3   8   8   STA $03           ; Set nested step two.
01:B7A5   8   8   LDA #$01
01:B7A7   8   8   JSL $08C690       ; Start script one.
01:B7AB   8   8   BIT $0F
01:B7AD   8   8   BVC $01:B7C0      ; Wait for bit 6.
01:B7AF   8   8   LDA $11
01:B7B1   8   8   ASL A
01:B7B2   8   8   ASL A
01:B7B3   8   8   REP #$20
01:B7B5  16   8   LDA #$C1A3
01:B7B8  16   8   STA $20           ; Reinstall $C1A3 for each marked hop.
01:B7BA  16   8   SEP #$20
01:B7BC   8   8   LDA #$04
01:B7BE   8   8   STA $03           ; Select nested step four.
01:B7C0   8   8   RTS
```

### 01:B7C1

Delay movement by one nested dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:B7C1   8   8   LDA #$06
01:B7C3   8   8   STA $03           ; Set +$03 to six without integrating yet.
01:B7C5   8   8   RTS
```

### 01:B7C6

Check suppression, ceiling, wall and signed vertical speed in order.

```asm
; Source    M   X   Instruction       Interpretation
01:B7C6   8   8   JSL $00D98D       ; Integrate with gravity.
01:B7CA   8   8   JSR $B85E         ; Test suppression.
01:B7CD   8   8   BNE $01:B7E7      ; A blocked probe ends ascent.
01:B7CF   8   8   JSL $08CD5E       ; Resolve terrain.
01:B7D3   8   8   LDA $2B
01:B7D5   8   8   AND #$08
01:B7D7   8   8   BNE $01:B7E7      ; Ceiling wins over the wall test.
01:B7D9   8   8   LDA $2B
01:B7DB   8   8   AND #$03
01:B7DD   8   8   BNE $01:B7F2      ; A wall without ceiling takes the ordinary fall branch before the velocity test.
01:B7DF   8   8   REP #$20
01:B7E1  16   8   LDA $1C
01:B7E3  16   8   SEP #$20
01:B7E5   8   8   BPL $01:B7F1      ; Nonnegative word speed keeps rising.
01:B7E7   8   8   STZ $1C           ; Clear the low speed byte.
01:B7E9   8   8   STZ $1D           ; Clear the high byte.
01:B7EB   8   8   LDA #$04
01:B7ED   8   8   STA $02           ; Select detached descent step four.
01:B7EF   8   8   STZ $03           ; This route clears +$03.
01:B7F1   8   8   RTS
```

### 01:B7F2

Resume ordinary fall directly from nested step six.

```asm
; Source    M   X   Instruction       Interpretation
01:B7F2   8   8   STZ $1C           ; Clear the low vertical speed byte.
01:B7F4   8   8   STZ $1D           ; Clear the high byte.
01:B7F6   8   8   LDA #$02
01:B7F8   8   8   STA $01           ; Install mode two. Its table entry is $B4E8.
01:B7FA   8   8   STZ $02           ; Reset +$02 without changing +$03. The mode-two destination also skips the initialization clears.
01:B7FC   8   8   RTS
```

### 01:B7FD

Handle detached descent and landing before the wall override.

```asm
; Source    M   X   Instruction       Interpretation
01:B7FD   8   8   LDA #$FF
01:B7FF   8   8   STA $2F           ; Set the falling probe override.
01:B801   8   8   JSL $00D98D       ; Move with gravity.
01:B805   8   8   JSR $B85E         ; Check suppression.
01:B808   8   8   BNE $01:B820      ; A suppressed probe still reaches the wall test.
01:B80A   8   8   JSL $08CD5E       ; Resolve terrain.
01:B80E   8   8   LDA $2B
01:B810   8   8   AND #$04
01:B812   8   8   BEQ $01:B820      ; Without floor contact skip the landing setup.
01:B814   8   8   LDA #$02
01:B816   8   8   JSL $08C690       ; Select script two.
01:B81A   8   8   LDA #$06
01:B81C   8   8   STA $02           ; Set detached step six.
01:B81E   8   8   STZ $03           ; Reset +$03.
01:B820   8   8   LDA $2B
01:B822   8   8   AND #$03
01:B824   8   8   BNE $01:B834      ; Side contact overrides that transition.
01:B826   8   8   REP #$20
01:B828  16   8   LDA #$FB00
01:B82B  16   8   CMP $1C
01:B82D  16   8   BMI $01:B831      ; Keep speeds above the downward bound in the expected range.
01:B82F  16   8   STA $1C           ; Clamp to signed -1280.
01:B831  16   8   SEP #$20
01:B833   8   8   RTS
```

### 01:B834

Leave detached descent on a wall.

```asm
; Source    M   X   Instruction       Interpretation
01:B834   8   8   STZ $1C           ; Clear the low vertical byte.
01:B836   8   8   STZ $1D           ; Clear the high byte.
01:B838   8   8   LDA #$02
01:B83A   8   8   STA $01           ; Switch to ordinary fall.
01:B83C   8   8   STZ $02           ; Clear +$02 only.
01:B83E   8   8   RTS
```

### 01:B83F

End the detached landing and release the contact latch.

```asm
; Source    M   X   Instruction       Interpretation
01:B83F   8   8   STZ $2F           ; Clear the probe override.
01:B841   8   8   LDA $0F
01:B843   8   8   BPL $01:B85C      ; Until the script ends retain +$33.
01:B845   8   8   REP #$20
01:B847  16   8   LDA #$C199
01:B84A  16   8   STA $20           ; Restore ordinary descriptor $C199.
01:B84C  16   8   SEP #$20
01:B84E   8   8   STZ $33           ; Explicitly clear contact suppression while mode remains $10.
01:B850   8   8   LDA #$02
01:B852   8   8   STA $02           ; Select another detached hop.
01:B854   8   8   STZ $03           ; Clear nested offset.
01:B856   8   8   LDA #$00
01:B858   8   8   JSL $08C690       ; Select script zero.
01:B85C   8   8   RTS
```

### 01:B85D

Mode six has a return-only handler.

```asm
; Source    M   X   Instruction       Interpretation
01:B85D   8   8   RTS               ; The top-level mode check also bypasses both contact services for this value.
```

### 01:B85E

Distinguish an already armed collision phase from a blocking probe.

```asm
; Source    M   X   Instruction       Interpretation
01:B85E   8   8   LDA $3A
01:B860   8   8   DEC A             ; Decrement only A. A stored value of one gives Z set.
01:B861   8   8   BEQ $01:B86D      ; Return directly with Z set in this case.
01:B863   8   8   JSL $08CD4D       ; Otherwise run the probe helper.
01:B867   8   8   LDA $2B
01:B869   8   8   AND #$0F          ; Keep the low four contact bits.
01:B86B   8   8   BEQ $01:B86E      ; With no contact arm normal collision. A nonzero result instead suppresses resolution.
01:B86D   8   8   RTS
```

### 01:B86E

Arm ordinary collision.

```asm
; Source    M   X   Instruction       Interpretation
01:B86E   8   8   INC $3A           ; Increment the stored phase.
01:B870   8   8   LDA #$00          ; Return a zero result to permit ordinary terrain resolution.
01:B872   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X2-PararoidR5.md`
- `docs/enemies/native/pararoid-r5-source.json`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/levels/x2-event-review.md`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidR5.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidR5Control.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidR5Motion.cs`
- `XSharp.Tests/PararoidR5MotionTests.cs`
- `XSharp.Tests/X2PararoidR5ReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`

## Open questions

- The earlier motion note and PararoidR5Motion.Advance case 2 attribute both clears to every ordinary fall. X2PararoidR5ReviewTests.WallAtTheApexTakesPriorityOverTheDetachedDescent asserts substep six on wall contact and zero on the next update. The $01:B495 word points to $B4E8, past $B4E4 and $B4E6. No direct reset of +$03 occurs on that fall path. Check a native slot trace for external writers before changing the test. A stale nested offset need not alter visible motion because detachment initialization resets it.
- In PararoidR5.cs the final target argument tests current movement zero and previous movement nonzero. With ordinary input and no other writer, the native pair of tests awards two on neutral to direction and zero on direction to neutral. PararoidR5MotionTests reconstructs the raw nibble and edge predicate from supplied context in its replay, while its physical-input helper uses the release predicate. The replay is not evidence for the live translation. With no other inputs, the ordered pairs of previous and current direction nibbles (0,1) and (1,0) respectively give native bonuses 2 and 0, versus 0 and 2 in the live adapter.
- The native +$33 latch suppresses ordinary contact beyond the switch to mode $10. PararoidR5.OnContactDamage checks Attached, which is defined as mode $0E only. External host collision gates could still suppress damage. The actor scan skips weapons while attached except for two player actions. Their equivalence to host states is unverified.
- The capture branch checks $0A62 separately. The attached validity check omits this test, whereas managed code supplies one eligibility predicate. The native overlap and terrain services, other input producers, actor activation order, global command arbitration and full room behavior were not replayed. Data offsets use the local bank $06 interpretation with the usual low WRAM mirror. No emulation or build was run.
