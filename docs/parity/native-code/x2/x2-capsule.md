# X2 — Capsule acquisition, overlay allocation and part-specific reward writes

Static X2 USA review. Actor $4D advances a timed sequence on its own schedule. When 20 charge updates remain it tries to create inbound actor $4E in the first of 15 slots with a zero header word. A failed attempt leaves the timer running. Ownership is set by the overlay after an animation advance, for each update carrying flag $40. The inbound descriptor at $2F:D886 sets that bit for two scheduled updates and the outbound script has no such marker. The ownership OR is idempotent, but its part-specific handler still runs each time. This distinction matters when comparing XSharp's one-time grant and substituted allocator to native object memory. The body ends with a stage-indexed held-word demonstration and restores six saved bytes. Actor dispatches use 8-bit A and indices as in the bounded X2 interpreters, confirmed by byte immediates, the body's SEP and the explicit width changes below. Absolute ROM data reads assume the $06/$86 LoROM mirror used in the source receipts. Indexed program jumps instead use the current code bank.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Capsule body direct page | +$02 | 1 | Even body phase offset. $06 waits for inner contact and $08 executes the acquisition table. | `29:93CB`, `29:94FC` |
| Capsule body direct page | +$03 | 1 | Initially an animation latch in the contact phase. Reset on contact to become the even offset $00..$10 into the nine acquisition handlers. | `29:94E4`, `29:94FE`, `29:950B`, `29:9524`, `29:95A0`, `29:95CA`, `29:95EC`, `29:9617`, `29:9629`, `29:963D`, `29:9677` |
| Capsule body direct page | +$33 | 1 | Scheduled-update countdown, predecremented. Reloads are 20, 255, 128, 30, 30 and 60 in order. | `29:9540`, `29:959A`, `29:95A4`, `29:95C4`, `29:95CE`, `29:95E6`, `29:95F0`, `29:9611`, `29:961B`, `29:9623`, `29:962D`, `29:9634` |
| Capsule body direct page | +$3B | 1 | Byte cursor relative to the start of the stage script. Advances by three after every nonterminal record. | `29:963F`, `29:966B`, `29:969F`, `29:96A1`, `29:96A3` |
| Capsule body direct page | +$3C | 1 | Remaining hold duration in scheduled updates. Seeded to one and decremented before each potential fetch. | `29:9643`, `29:9660`, `29:9693` |
| Capsule body direct page | +$3D | 2 | Little-endian held input, copied in full on every nonterminal tick. | `29:9698`, `29:969D`, `29:96AD` |
| Low WRAM mirror | $00A8 | 2 | Current held word. Reset at sequence entry, overwritten from the scripted input. | `29:952D`, `29:96A7`, `29:96AF`, `29:96B5` |
| Low WRAM mirror | $00AA | 2 | Prior held word used to detect rising edges. | `29:9530`, `29:96AA`, `29:96B2` |
| Low WRAM mirror | $00AC | 2 | Rising input bits. Repeated held bits produce no additional presses. | `29:9533`, `29:96B8` |
| Low WRAM mirror | $1F4F | 1 | Balanced counter incremented when the inner contact is accepted and decremented on the $FF input terminator. | `29:9503`, `29:9682` |
| WRAM | $7EFFC0 | 6 | Bytes temporarily replaced by the six-byte sequence at $06:F1F9 for the walkout and restored on termination. | `29:9647`, `29:9658`, `29:968B` |
| WRAM | $7FF008 | 6 | Backup for $7E:FFC0..FFC5. Both copies use descending indices 5..0. | `29:964B`, `29:9687` |
| Low WRAM mirror | $1FAD | 1 | Stage id used for the script directory, part mapping and special stage test. | `29:9664`, `29:9762`, `01:CE0A` |
| ROM bank $86 or its $06 mirror | $D72D | 12 | Twelve stage offsets, addressed as single bytes relative to $D72D. Ordinary stage 1/6/7/8 offsets are $5B/$0C/$22/$32. Each points to duration, low held, high held triples ended by a single $FF. | `29:9667`, `29:966E`, `29:9695`, `29:969A` |
| ROM bank $86 or its $06 mirror | $D721 | 12 | Byte part lookup by stage. Ordinary stages 1, 6, 7 and 8 map to indices 2, 0, 3 and 1. Entries outside the valid routes are not generally safe indices. | `29:9768` |
| Low WRAM mirror | $0000 | 1 | Temporary inbound/outbound selector saved across the object slot search. | `29:974B`, `29:975C` |
| $0D18 + $40*i, i=0..14 | +$00 | 2 | Header must be zero as a word for allocation. Only its low byte is incremented on success, leaving the high outer-state byte zero. | `00:DAEA`, `29:9754` |
| Actor $4E direct page | +$01 | 1 | Outer dispatch offset for initialization, active or retirement. The allocator checked this byte as part of the word header. | `01:CD45`, `01:CD52`, `01:CDD6` |
| Actor $4E direct page | +$02 | 1 | Animation startup latch. Startup increments it once. Allocation does not itself clear the entire slot. | `01:CDB5`, `01:CDB9` |
| Actor $4E direct page | +$03 | 1 | Direction and initial animation selector, zero for inbound or one for outbound. | `29:975F`, `01:CDBB`, `01:CDC5` |
| Actor $4E direct page | +$0A | 1 | Actor type $4E set in the freshly claimed slot. | `29:9759` |
| Actor $4E direct page | +$0B | 1 | Part index 0 Helmet, 1 Arms, 2 Body or 3 Legs. Used directly for the ownership mask and doubled for the handler table. | `29:976B`, `01:CD5C`, `01:CDE0`, `01:CDF0` |
| Actor $4E direct page | +$0F | 1 | Animation flags after advancement. Bit 0 switches graphics, bit 6 fires the reward, bit 7 schedules retirement. | `01:CD9F`, `01:CDD0`, `01:CDD8` |
| Actor $4E direct page | +$11 | 1 | Live attributes. Bits $0E are cleared only for updates with a reward marker. | `01:CD78`, `01:CD9A`, `01:CDDE` |
| Actor $4E direct page | +$34 | 1 | Saved baseline attributes restored at each active update. | `01:CD7A`, `01:CD98` |
| ROM bank $86 or its $06 mirror | $D7DF | 4 | One ownership mask per part, $01/$02/$04/$08 in ordinal order. | `01:CDE2` |
| Low WRAM mirror | $1FD0 | 1 | Owned parts bitset. TSB sets the selected mask without clearing other bits or gating the subsequent part-specific writes. | `01:CDE5` |
| Low WRAM mirror | $1FCD | 1 | Helmet sets the Item Tracer resource byte to $FF. | `01:CE06` |
| Low WRAM mirror | $1FCB | 1 | Body sets all bits in the Giga Crush resource byte. | `01:CE3E` |
| $0AE8 + $20*i, i=0 Arms, 1 Body, 2 Legs | +$00 | 1 | Repeated marker processing increments this byte again. No guard checks whether this record is already active. | `01:CE17`, `01:CE29`, `01:CE42` |
| $0AE8 + $20*i, i=0 Arms, 1 Body, 2 Legs | +$01 | 1 | Byte cleared in all three ordinary record paths. | `01:CE20`, `01:CE34`, `01:CE4D` |
| $0AE8 + $20*i, i=0 Arms, 1 Body, 2 Legs | +$0A | 1 | First parameter cleared to zero in all three records. | `01:CE1A`, `01:CE2C`, `01:CE45` |
| $0AE8 + $20*i, i=0 Arms, 1 Body, 2 Legs | +$0B | 1 | Second parameter equals the record index 0/1/2, distinct from the part index 1/2/3. | `01:CE1D`, `01:CE31`, `01:CE4A` |
| $0AE8 + $20*i, i=0 Arms, 1 Body, 2 Legs | +$10 | 1 | Common byte value $5D in each record. Its consumer is outside the reviewed blocks. | `01:CE25`, `01:CE39`, `01:CE52` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:93DE` | `E0 94` | `29` | `29:94E0` | `29:93CD` | Body +$02 = $06. Inner contact test. |
| `29:93E0` | `0B 95` | `29` | `29:950B` | `29:93CD` | Body +$02 = $08. Acquisition dispatch. |
| `29:9510` | `22 95` | `29` | `29:9522` | `29:950D` | Offset $00 starts acquisition. |
| `29:9512` | `9A 95` | `29` | `29:959A` | `29:950D` | Offset $02 waits for warmup. |
| `29:9514` | `BF 95` | `29` | `29:95BF` | `29:950D` | Offset $04 charges the beam. |
| `29:9516` | `E1 95` | `29` | `29:95E1` | `29:950D` | Offset $06 recedes for a fixed time. |
| `29:9518` | `11 96` | `29` | `29:9611` | `29:950D` | Offset $08 delays the outgoing overlay. |
| `29:951A` | `23 96` | `29` | `29:9623` | `29:950D` | Offset $0A delays celebration. |
| `29:951C` | `34 96` | `29` | `29:9634` | `29:950D` | Offset $0C prepares release and walkout. |
| `29:951E` | `60 96` | `29` | `29:9660` | `29:950D` | Offset $0E plays scripted input. |
| `29:9520` | `BE 96` | `29` | `29:96BE` | `29:950D` | Offset $10 runs the post-script body check. |
| `29:974F` | `E5 DA 00` | encoded | `00:DAE5` | `29:974E` | Long call to the native word-header scanner. |
| `01:CD4A` | `50 CD` | `01` | `01:CD50` | `01:CD47` | Offset zero initializes the actor. |
| `01:CD4C` | `98 CD` | `01` | `01:CD98` | `01:CD47` | Offset two updates animation and reward markers. |
| `01:CD4E` | `EC CD` | `01` | `01:CDEC` | `01:CD47` | Offset four retires the actor. |
| `01:CDF7` | `FF CD` | `01` | `01:CDFF` | `01:CDF4` | Part 0, Helmet. Write the Item Tracer resource and player field. |
| `01:CDF9` | `0A CE` | `01` | `01:CE0A` | `01:CDF4` | Part 1, Arms. Separate stage $0B from the ordinary record writes. |
| `01:CDFB` | `29 CE` | `01` | `01:CE29` | `01:CDF4` | Part 2, Body. Prepare the middle record and set the Giga Crush resource. |
| `01:CDFD` | `42 CE` | `01` | `01:CE42` | `01:CDF4` | Part 3, Legs. Prepare the third record. |
| `29:95DA` | `4B 97` | `29` | `29:974B` | `29:95D9` | Inbound allocator request, same program bank. |
| `29:9620` | `4B 97` | `29` | `29:974B` | `29:961F` | Outbound allocator request, same program bank. |
| `01:CD9D` | `B5 CD` | `01` | `01:CDB5` | `01:CD9C` | Call overlay startup or advancement within bank $01. |
| `01:CDE9` | `F0 CD` | `01` | `01:CDF0` | `01:CDE8` | Jump into the reward dispatcher after setting the ownership mask. |
| `29:957A` | `00 80 01` | encoded | `01:8000` | `29:9579` | Biased palette entry. It adds twice the low seven bits of X to the destination byte offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:93C9

Enter with word A after the two contact calls. Recover byte A for the current capsule phase.

```asm
; Source    M   X   Instruction       Interpretation
29:93C9  16   8   SEP #$20          ; Narrow A. The incoming REP #$21 at $29:939C and the preserved status on return from $08:D651 leave A wide.
29:93CB   8   8   LDX $02           ; Read phase from body +$02.
29:93CD   8   8   JSR ($93D8,X)     ; Call a bank-$29 word entry. The last two entries select inner contact or acquisition.
29:93D0   8   8   JSL $08C9B8       ; Request graphics after the handler returns.
29:93D4   8   8   JML $00D834       ; Tail-call the common object service.
```

### 29:94E0

Enter acquisition on a nonzero inner-contact result.

```asm
; Source    M   X   Instruction       Interpretation
29:94E0   8   8   LDX $03
29:94E2   8   8   BNE $29:94EC      ; Once initialized, skip selection of animation 2.
29:94E4   8   8   INC $03           ; Mark animation setup complete in the contact phase.
29:94E6   8   8   LDA #$02
29:94E8   8   8   JSL $08C690       ; Start body animation 2.
29:94EC   8   8   LDA #$ED
29:94EE   8   8   STA $20           ; Set the low byte of the contact descriptor address.
29:94F0   8   8   LDA #$D6
29:94F2   8   8   STA $21           ; Complete the $D6ED descriptor address.
29:94F4   8   8   JSL $08D752       ; Test the inner contact descriptor.
29:94F8   8   8   BEQ $29:9506      ; Zero skips the acquisition handoff but still ticks the animation.
29:94FA   8   8   LDA #$08
29:94FC   8   8   STA $02           ; Select body phase $08.
29:94FE   8   8   STZ $03           ; Reset the reused substate byte for the acquisition table.
29:9500   8   8   STA $0A08         ; Write the same $08 into the player field.
29:9503   8   8   INC $1F4F         ; Increment the counter balanced at script termination.
29:9506   8   8   JSL $08C673       ; Tick the body animation on both paths.
29:950A   8   8   RTS
```

### 29:950B

Dispatch acquisition by an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
29:950B   8   8   LDX $03           ; Read body +$03 without scaling or a bounds check.
29:950D   8   8   JMP ($9510,X)     ; Select one of nine 16-bit targets in the current program bank.
```

### 29:9522

Align X with the capsule, clear prior inputs and start the 20-update warmup.

```asm
; Source    M   X   Instruction       Interpretation
29:9522   8   8   LDA #$02
29:9524   8   8   STA $03           ; Set substate $02.
29:9526   8   8   REP #$20          ; Use 16-bit A for the position and word resets.
29:9528  16   8   LDA $05
29:952A  16   8   STA $09DD         ; Copy body X into the player's integer X.
29:952D  16   8   STZ $00A8         ; Clear held input.
29:9530  16   8   STZ $00AA         ; Clear previous held input.
29:9533  16   8   STZ $00AC         ; Clear pressed edges.
29:9536  16   8   STZ $0A0E         ; Clear the first player motion word.
29:9539  16   8   STZ $0A10         ; Clear the second player motion word.
29:953C  16   8   SEP #$20          ; Return to byte stores.
29:953E   8   8   LDA #$14
29:9540   8   8   STA $33           ; Set the countdown to $14 (20).
29:9542   8   8   STA $1F63         ; Mirror $14 into the first scene field.
29:9545   8   8   STA $1F45         ; Initialize the second field to $14 as well.
29:9548   8   8   STZ $0A0B         ; Reset the selected weapon byte.
29:954B   8   8   STZ $0A30
29:954E   8   8   STZ $0A31
29:9551   8   8   STZ $0A32
29:9554   8   8   STZ $0A33
29:9557   8   8   STZ $0A66
29:955A   8   8   STZ $0A67
29:955D   8   8   STZ $1F32
29:9560   8   8   STZ $1F64
29:9563   8   8   STZ $1F35
29:9566   8   8   LDA #$04
29:9568   8   8   TRB $0A7D         ; Clear only bit $04.
29:956B   8   8   LDA #$04
29:956D   8   8   STA $1F23         ; Write $04 to the scene field.
29:9570   8   8   LDA #$03
29:9572   8   8   STA $0A3F         ; Write $03 to the player field.
29:9575   8   8   LDX #$30
29:9577   8   8   LDY #$40
29:9579   8   8   JSL $018000       ; Use the biased palette routine with X=$30 and Y=$40. It writes slots $B0 through $BF at $0460..047F.
29:957D   8   8   REP #$10          ; Use a word-sized Y for the palette request.
29:957F   8  16   LDY #$0100
29:9582   8  16   JSL $018011       ; Request palette $0100.
29:9586   8  16   SEP #$10          ; Restore byte indices.
29:9588   8   8   JSL $08DF21       ; Call the player cleanup service.
29:958C   8   8   LDA #$1B
29:958E   8   8   JSL $00851E       ; Issue command $1B.
29:9592   8   8   JSL $08DCDD       ; Request the acquisition action.
29:9596   8   8   STZ $0A46         ; Clear the player byte after the request.
29:9599   8   8   RTS
```

### 29:959A

Transition from warmup into charge and seed both helper clocks.

```asm
; Source    M   X   Instruction       Interpretation
29:959A   8   8   DEC $33           ; Predecrement the body countdown.
29:959C   8   8   BNE $29:95BE      ; Return until it reaches zero.
29:959E   8   8   LDA #$04
29:95A0   8   8   STA $03           ; Advance to charging.
29:95A2   8   8   LDA #$FF
29:95A4   8   8   STA $33           ; Load $FF (255) charge updates.
29:95A6   8   8   LDA #$08
29:95A8   8   8   STA $38           ; Set the initial palette interval to eight.
29:95AA   8   8   STA $37           ; Set its countdown to eight.
29:95AC   8   8   LDA #$03
29:95AE   8   8   STA $3A           ; Seed the palette divider with three.
29:95B0   8   8   STZ $39           ; Reset palette progress.
29:95B2   8   8   LDA #$08
29:95B4   8   8   STA $36           ; Initialize the particle divider to eight.
29:95B6   8   8   LDA #$08
29:95B8   8   8   STA $35           ; Start the spawn countdown at eight.
29:95BA   8   8   LDA #$01
29:95BC   8   8   STA $34           ; Begin at intensity one.
29:95BE   8   8   RTS
```

### 29:95BF

Tick charge particles before decrementing the phase countdown.

```asm
; Source    M   X   Instruction       Interpretation
29:95BF   8   8   LDA #$00
29:95C1   8   8   JSR $96D1         ; Call the particle helper with A=0.
29:95C4   8   8   DEC $33
29:95C6   8   8   BNE $29:95D1      ; Only a nonzero remainder reaches the incoming overlay check and palette clock.
29:95C8   8   8   LDA #$06
29:95CA   8   8   STA $03           ; At charge expiry select recede.
29:95CC   8   8   LDA #$80
29:95CE   8   8   STA $33           ; Load 128 updates regardless of overlay allocation.
29:95D0   8   8   RTS
```

### 29:95D1

Make one inbound request on the charge update leaving 20 ticks.

```asm
; Source    M   X   Instruction       Interpretation
29:95D1   8   8   LDA $33
29:95D3   8   8   CMP #$14
29:95D5   8   8   BNE $29:95DC      ; Skip the allocation unless the post-decrement value is exactly $14.
29:95D7   8   8   LDA #$00
29:95D9   8   8   JSR $974B         ; Request inbound selector 0. The caller does not save a handle or retry on failure.
29:95DC   8   8   LDX #$00
29:95DE   8   8   JMP $9771         ; Tail-call the palette clock with X=0.
```

### 29:95E1

Run the receding beam and restore palettes on expiry.

```asm
; Source    M   X   Instruction       Interpretation
29:95E1   8   8   LDA #$01
29:95E3   8   8   JSR $96D1         ; Call the particle helper with A=1, including on the expiry update.
29:95E6   8   8   DEC $33
29:95E8   8   8   BNE $29:960C      ; A nonzero remainder continues the palette clock.
29:95EA   8   8   LDA #$08
29:95EC   8   8   STA $03           ; Advance to the outbound delay.
29:95EE   8   8   LDA #$1E
29:95F0   8   8   STA $33           ; Set a 30-update countdown.
29:95F2   8   8   REP #$30          ; Use 16-bit A and indices.
29:95F4  16  16   LDY #$0162
29:95F7  16  16   JSL $018011       ; Request palette $0162 first.
29:95FB  16  16   LDA $0A0B
29:95FE  16  16   AND #$00FF        ; Keep only the selected weapon byte.
29:9601  16  16   ADC #$0100        ; Add $0100 and the incoming carry. There is no local CLC. The existing component tests model the ordinary clear-carry path.
29:9604  16  16   TAY
29:9605  16  16   JSL $018011       ; Request the resulting player palette second.
29:9609  16  16   SEP #$30          ; Restore 8-bit A and indices.
29:960B   8   8   RTS
```

### 29:960C

Continue palette animation on nonterminal recede updates.

```asm
; Source    M   X   Instruction       Interpretation
29:960C   8   8   LDX #$01
29:960E   8   8   JMP $9771         ; Tail-call the palette clock with X=1.
```

### 29:9611

Attempt an outbound overlay after the first 30-update delay.

```asm
; Source    M   X   Instruction       Interpretation
29:9611   8   8   DEC $33
29:9613   8   8   BNE $29:9622      ; Wait for zero.
29:9615   8   8   LDA #$0A
29:9617   8   8   STA $03           ; Advance before requesting the overlay.
29:9619   8   8   LDA #$1E
29:961B   8   8   STA $33           ; Reload 30 for celebration.
29:961D   8   8   LDA #$01
29:961F   8   8   JSR $974B         ; Request selector 1. There is no retry branch.
29:9622   8   8   RTS
```

### 29:9623

Schedule celebration and the last release delay.

```asm
; Source    M   X   Instruction       Interpretation
29:9623   8   8   DEC $33
29:9625   8   8   BNE $29:9633      ; Do nothing until the countdown expires.
29:9627   8   8   LDA #$0C
29:9629   8   8   STA $03           ; Select substate $0C.
29:962B   8   8   LDA #$3C
29:962D   8   8   STA $33           ; Load 60 release updates.
29:962F   8   8   JSL $08DD15       ; Request the player's celebration action.
29:9633   8   8   RTS
```

### 29:9634

Back up six bytes, install temporary values and prime scripted input.

```asm
; Source    M   X   Instruction       Interpretation
29:9634   8   8   DEC $33
29:9636   8   8   BNE $29:965F      ; Skip all work while the release delay is active.
29:9638   8   8   STZ $0A08         ; Clear the player field set on contact.
29:963B   8   8   LDA #$0E
29:963D   8   8   STA $03           ; Enter substate $0E.
29:963F   8   8   STZ $3B           ; Start with zero offset in the stage script.
29:9641   8   8   LDA #$01
29:9643   8   8   STA $3C           ; A seed of one fetches the first entry on the next call.
29:9645   8   8   LDX #$05
29:9647   8   8   LDA $7EFFC0,X
29:964B   8   8   STA $7FF008,X     ; Save bytes $7E:FFC0..FFC5 at $7F:F008..F00D.
29:964F   8   8   DEX
29:9650   8   8   BPL $29:9647      ; Copy backwards from index five through zero.
29:9652   8   8   LDX #$05
29:9654   8   8   LDA $06F1F9,X     ; Read six replacement bytes from $06:F1F9.
29:9658   8   8   STA $7EFFC0,X     ; Install those bytes in the original range.
29:965C   8   8   DEX
29:965D   8   8   BPL $29:9654      ; Finish the second reverse copy.
29:965F   8   8   RTS
```

### 29:9660

Read the stage-relative script or restore the previous six bytes at its terminator.

```asm
; Source    M   X   Instruction       Interpretation
29:9660   8   8   DEC $3C
29:9662   8   8   BNE $29:96A5      ; While the current record lasts, reapply its word without fetching.
29:9664   8   8   LDX $1FAD
29:9667   8   8   LDA $D72D,X       ; Read the stage's one-byte offset from the $D72D directory.
29:966A   8   8   CLC
29:966B   8   8   ADC $3B           ; Add the cursor with carry cleared in 8-bit A.
29:966D   8   8   TAX
29:966E   8   8   LDA $D72D,X       ; Use the sum as another byte offset from the same base.
29:9671   8   8   CMP #$FF
29:9673   8   8   BNE $29:9693      ; Anything except $FF starts a duration/held-word record.
29:9675   8   8   LDA #$10
29:9677   8   8   STA $03           ; The $FF terminator selects post-script substate $10.
29:9679   8   8   STZ $1F63         ; Clear the first scene field.
29:967C   8   8   STZ $1F45         ; Clear the second scene field.
29:967F   8   8   STZ $0A08         ; Clear the player field again.
29:9682   8   8   DEC $1F4F         ; Balance the counter increment on contact.
29:9685   8   8   LDX #$05
29:9687   8   8   LDA $7FF008,X
29:968B   8   8   STA $7EFFC0,X     ; Restore each saved byte.
29:968F   8   8   DEX
29:9690   8   8   BPL $29:9687      ; Return after index zero without synthesizing a new held word.
29:9692   8   8   RTS
```

### 29:9693

Consume a three-byte record and derive newly pressed bits.

```asm
; Source    M   X   Instruction       Interpretation
29:9693   8   8   STA $3C           ; Store the duration. This same update also applies the new word.
29:9695   8   8   LDA $D72E,X
29:9698   8   8   STA $3D           ; Store low input byte.
29:969A   8   8   LDA $D72F,X
29:969D   8   8   STA $3E           ; Store high input byte.
29:969F   8   8   INC $3B           ; Three increments advance the byte cursor by one record.
29:96A1   8   8   INC $3B
29:96A3   8   8   INC $3B
29:96A5   8   8   REP #$20          ; Use 16-bit A for current, previous and pressed input.
29:96A7  16   8   LDA $00A8
29:96AA  16   8   STA $00AA         ; Move the old held word to previous.
29:96AD  16   8   LDA $3D
29:96AF  16   8   STA $00A8         ; Install the script's entire held word, including simultaneous directional bits.
29:96B2  16   8   EOR $00AA
29:96B5  16   8   AND $00A8
29:96B8  16   8   STA $00AC         ; Write (new XOR previous) AND new as the pressed edges.
29:96BB  16   8   SEP #$20          ; Restore byte A.
29:96BD   8   8   RTS
```

### 29:96BE

Retain the post-script check and body animation.

```asm
; Source    M   X   Instruction       Interpretation
29:96BE   8   8   JSL $00D813       ; Call the common body check.
29:96C2   8   8   BCC $29:96C8      ; Carry clear skips the state change.
29:96C4   8   8   LDA #$04
29:96C6   8   8   STA $01           ; Carry set selects outer state $04.
29:96C8   8   8   JSL $08C673       ; Advance animation in either case.
29:96CC   8   8   RTS
```

### 29:974B

Preserve the requested direction and ask for an overlay slot.

```asm
; Source    M   X   Instruction       Interpretation
29:974B   8   8   STA $0000         ; Save A=0 for inbound or A=1 for outbound in scratch.
29:974E   8   8   JSL $00DAE5       ; The allocator returns with 8-bit A and 16-bit indices on both paths.
```

### 00:DAE5

Scan exactly 15 slots at $0D18 + $40*i, 0 <= i < 15.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; Widen both A and indices. This is a word test, even though the caller later increments only one byte.
00:DAE7  16  16   LDX #$0D18        ; Start at the first object slot.
00:DAEA  16  16   LDA $0000,X       ; Read the two-byte header at X.
00:DAED  16  16   BEQ $00:DAFF      ; A zero word succeeds immediately.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by the $40-byte slot stride.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; The exclusive bound is $10D8. The last header tried is $1098.
00:DAF8  16  16   BCC $00:DAEA      ; Continue while the next slot address is below that bound.
00:DAFA  16  16   SEP #$20          ; Narrow only A for failure.
00:DAFC   8  16   LDA #$01          ; Return A=1 with Z clear.
00:DAFE   8  16   RTL
```

### 00:DAFF

Signal a free slot with its address still in X.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP #$22 sets Z and byte A while preserving 16-bit indices.
00:DB01   8  16   RTL               ; Return without allocating or clearing the record. The caller performs the writes.
```

### 29:9752

On success, initialize actor $4E with its animation direction and part index.

```asm
; Source    M   X   Instruction       Interpretation
29:9752   8  16   BNE $29:976E      ; A full pool returns Z clear and skips all writes to the slot.
29:9754   8  16   INC $0000,X       ; Increment only the low header byte after the zero-word test.
29:9757   8  16   LDA #$4E
29:9759   8  16   STA $000A,X       ; Write actor id $4E.
29:975C   8  16   LDA $0000
29:975F   8  16   STA $0003,X       ; Copy the saved direction into its +$03 selector.
29:9762   8  16   LDA $1FAD         ; Read stage as a byte.
29:9765   8  16   AND #$FF
29:9767   8  16   TAY               ; TAY transfers to a 16-bit Y. The successful word load at $00:DAEA left the high accumulator byte zero, and byte loads replace only its low byte.
29:9768   8  16   LDA $D721,Y       ; Use stage as the byte index at $86:D721. The accumulator remains 8-bit while Y is 16-bit.
29:976B   8  16   STA $000B,X       ; Write the part index rather than its mask.
29:976E   8  16   SEP #$10          ; Restore byte indices on success and failure.
29:9770   8   8   RTS
```

### 01:CD45

Select the overlay's outer state.

```asm
; Source    M   X   Instruction       Interpretation
01:CD45   8   8   LDX $01           ; Read actor +$01 as an even offset.
01:CD47   8   8   JMP ($CD4A,X)     ; Dispatch to the matching bank-$01 word entry.
```

### 01:CD50

Initialize actor $4E from the selected part and player position.

```asm
; Source    M   X   Instruction       Interpretation
01:CD50   8   8   LDA #$02
01:CD52   8   8   STA $01           ; Select the active handler on the next dispatch.
01:CD54   8   8   STZ $18           ; Clear the local +$18 field.
01:CD56   8   8   LDA #$02
01:CD58   8   8   STA $12           ; Store two in +$12.
01:CD5A   8   8   STZ $26           ; Reset +$26.
01:CD5C   8   8   LDA $0B
01:CD5E   8   8   ASL A             ; Double the part index to address two-byte descriptors.
01:CD5F   8   8   TAX
01:CD60   8   8   LDA $D7D7,X       ; Read the first byte of the part's descriptor.
01:CD63   8   8   STA $16           ; Set assembly $8D..$90.
01:CD65   8   8   LDA #$98
01:CD67   8   8   STA $10           ; Start with shared graphics $98.
01:CD69   8   8   LDA $D7D8,X       ; Use the descriptor's second byte as a lookup index.
01:CD6C   8   8   TAX
01:CD6D   8   8   LDA $09E9
01:CD70   8   8   AND #$70
01:CD72   8   8   ORA $7F8300,X     ; Combine player bits $70 with the indexed entry.
01:CD76   8   8   ORA #$30
01:CD78   8   8   STA $11           ; Set the live attributes after forcing $30.
01:CD7A   8   8   STA $34           ; Save them for restoration at every active update.
01:CD7C   8   8   REP #$21          ; Use 16-bit A and clear carry before positioning.
01:CD7E  16   8   LDA $09E0
01:CD81  16   8   ADC #$FFC0
01:CD84  16   8   STA $08           ; Place the overlay 64 units above player Y.
01:CD86  16   8   LDA $09DD
01:CD89  16   8   STA $05           ; Copy player X.
01:CD8B  16   8   LDA $0B
01:CD8D  16   8   AND #$00FF        ; Isolate the low part byte before doubling.
01:CD90  16   8   ASL A
01:CD91  16   8   TAX
01:CD92  16   8   LDA $D7CF,X       ; Read one 16-bit entry at $86:D7CF + 2*part.
01:CD95  16   8   STA $31           ; Keep this word at +$31. No bank byte is written here.
01:CD97  16   8   RTL               ; Return with word A. The next actor dispatch has a fresh byte-width entry contract.
```

### 01:CD98

Restore attributes each active update, then handle the graphics flag after animation logic.

```asm
; Source    M   X   Instruction       Interpretation
01:CD98   8   8   LDA $34
01:CD9A   8   8   STA $11           ; Restore the saved attributes before testing the marker.
01:CD9C   8   8   JSR $CDB5         ; Initialize or advance the selected animation.
01:CD9F   8   8   LDA $0F
01:CDA1   8   8   LSR A
01:CDA2   8   8   BCC $01:CDAD      ; Carry contains animation flag bit 0. If clear, keep the existing graphics id.
01:CDA4   8   8   LDA $0B
01:CDA6   8   8   ASL A
01:CDA7   8   8   TAX
01:CDA8   8   8   LDA $D7D8,X       ; Read the second descriptor byte using 2*part.
01:CDAB   8   8   STA $10           ; Switch to part-specific graphics $94..$97.
01:CDAD   8   8   JSL $08C9B8       ; Request the active graphics.
01:CDB1   8   8   JML $00D859       ; Tail-call the object service.
```

### 01:CDB5

Initialize the selected animation once.

```asm
; Source    M   X   Instruction       Interpretation
01:CDB5   8   8   LDX $02
01:CDB7   8   8   BNE $01:CDCC      ; Nonzero +$02 already ran startup and goes straight to animation advance.
01:CDB9   8   8   INC $02           ; Mark startup complete.
01:CDBB   8   8   LDA $03
01:CDBD   8   8   BNE $01:CDC5      ; Outbound skips the inbound-only command.
01:CDBF   8   8   LDA #$2B
01:CDC1   8   8   JSL $00851E       ; Request command $2B.
01:CDC5   8   8   LDA $03
01:CDC7   8   8   JSL $08C690       ; Select the animation using +$03, then return without testing the reward marker.
01:CDCB   8   8   RTS
```

### 01:CDCC

Process terminal and reward flags independently after advancing.

```asm
; Source    M   X   Instruction       Interpretation
01:CDCC   8   8   JSL $08C673       ; Advance the animation before reading the flags.
01:CDD0   8   8   LDA $0F
01:CDD2   8   8   BPL $01:CDD8      ; Bit 7 clear skips retirement scheduling.
01:CDD4   8   8   LDA #$04
01:CDD6   8   8   STA $01           ; Set outer state $04, then continue to the reward test.
01:CDD8   8   8   BIT $0F           ; BIT copies flag bit 6 into V.
01:CDDA   8   8   BVC $01:CDEB      ; Return if flag $40 is clear.
01:CDDC   8   8   LDA #$0E
01:CDDE   8   8   TRB $11           ; Clear attribute bits $0E for this update only.
01:CDE0   8   8   LDX $0B
01:CDE2   8   8   LDA $D7DF,X       ; Read a one-byte ownership mask at $86:D7DF + part.
01:CDE5   8   8   TSB $1FD0         ; OR the mask into ownership. No branch consumes the old-bit test from TSB.
01:CDE8   8   8   JMP $CDF0         ; Run the part-specific writes even if the part was already marked owned.
```

### 01:CDEB

Return to the active handler without part writes.

```asm
; Source    M   X   Instruction       Interpretation
01:CDEB   8   8   RTS               ; No reward on this update.
```

### 01:CDEC

Retire from outer state $04.

```asm
; Source    M   X   Instruction       Interpretation
01:CDEC   8   8   JML $00DB5C       ; Transfer to the common removal routine.
```

### 01:CDF0

Dispatch the additional reward operations by part.

```asm
; Source    M   X   Instruction       Interpretation
01:CDF0   8   8   LDA $0B
01:CDF2   8   8   ASL A             ; Double the part id to get a byte offset into a four-word table.
01:CDF3   8   8   TAX
01:CDF4   8   8   JMP ($CDF7,X)     ; Use the bank-$01 table. The ordinary part indices are 0..3, with no local bounds check.
```

### 01:CDFF

Helmet reward writes two bytes.

```asm
; Source    M   X   Instruction       Interpretation
01:CDFF   8   8   LDA #$18
01:CE01   8   8   STA $09EE         ; Set the player byte at $09EE to $18.
01:CE04   8   8   LDA #$FF
01:CE06   8   8   STA $1FCD         ; Set the Item Tracer resource byte at $1FCD to $FF.
01:CE09   8   8   RTS
```

### 01:CE0A

Distinguish the special stage from the ordinary Arms route.

```asm
; Source    M   X   Instruction       Interpretation
01:CE0A   8   8   LDA $1FAD
01:CE0D   8   8   CMP #$0B
01:CE0F   8   8   BNE $01:CE17      ; Any stage except $0B takes the first record path.
01:CE11   8   8   LDA #$80
01:CE13   8   8   TSB $1FB1         ; Stage $0B sets only bit $80 here at $1FB1 and returns.
01:CE16   8   8   RTS
```

### 01:CE17

Prepare the first record for ordinary Arms.

```asm
; Source    M   X   Instruction       Interpretation
01:CE17   8   8   INC $0AE8         ; Increment the byte at $0AE8 each time this handler runs.
01:CE1A   8   8   STZ $0AF2         ; Clear record +$0A.
01:CE1D   8   8   STZ $0AF3         ; Use variant zero at +$0B.
01:CE20   8   8   STZ $0AE9         ; Clear record +$01.
01:CE23   8   8   LDA #$5D
01:CE25   8   8   STA $0AF8         ; Write $5D at record +$10.
01:CE28   8   8   RTS
```

### 01:CE29

Prepare the second record for Body and update Giga Crush.

```asm
; Source    M   X   Instruction       Interpretation
01:CE29   8   8   INC $0B08         ; Increment the byte at $0B08.
01:CE2C   8   8   STZ $0B12         ; Clear record +$0A.
01:CE2F   8   8   LDA #$01
01:CE31   8   8   STA $0B13         ; Use variant one at +$0B.
01:CE34   8   8   STZ $0B09         ; Clear record +$01.
01:CE37   8   8   LDA #$5D
01:CE39   8   8   STA $0B18         ; Write $5D at record +$10.
01:CE3C   8   8   LDA #$FF
01:CE3E   8   8   TSB $1FCB         ; TSB with $FF sets all bits in the resource at $1FCB.
01:CE41   8   8   RTS
```

### 01:CE42

Prepare the third record for Legs.

```asm
; Source    M   X   Instruction       Interpretation
01:CE42   8   8   INC $0B28         ; Increment the byte at $0B28.
01:CE45   8   8   STZ $0B32         ; Clear record +$0A.
01:CE48   8   8   LDA #$02
01:CE4A   8   8   STA $0B33         ; Use variant two at +$0B.
01:CE4D   8   8   STZ $0B29         ; Clear record +$01.
01:CE50   8   8   LDA #$5D
01:CE52   8   8   STA $0B38         ; Write $5D at record +$10.
01:CE55   8   8   RTS
```

## Sources

- `docs/parity/x2-capsule-world.md`
- `docs/parity/x2-capsule-world-source.json`
- `docs/parity/x2-capsule-overlay-source.json`
- `tools/parity/extract_x2_capsule_world.py`
- `tools/parity/extract_x2_capsule_effects.py`
- `XSharp.Tests/NativeX2CapsuleAcquisitionMachine.cs`
- `XSharp.Tests/NativeX2CapsuleOverlayMachine.cs`
- `XSharp/Engine/Players/X2ArmorCapsuleAcquisitionControl.cs`
- `XSharp/Engine/Players/X2ArmorCapsuleOverlayControl.cs`
- `tools/parity/extract_x2_item_tracer.py`
- `tools/parity/extract_x2_giga_crush.py`

## Open questions

- No live trace of slot occupancy, scheduling, interruptions or interleaving of the separate player records. Repeated INC instructions establish operations, not the final values after other controllers run.
- The ordinary routes are stages 1, 6, 7 and 8. The stage $0B branch is identified only to distinguish its reward write. Its admission, scene and later player behavior are outside this review.
- Particle and palette clocks, graphics services, contact and animation helpers are referenced at their callers. Their internals and exact audiovisual timing were not measured. Dynamic DBR and actor direct-page selection are assumed from the established X2 object layout.
