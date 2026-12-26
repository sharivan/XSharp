# X3 — Vile Mk-II pulse and its two linked effects

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. No static type 1 event $2E appears in the supplied streams. There is a dynamic path from Vile Mk-II's armor pulse, consistent with the type 3 ID $63 placement at stage $0E index 90. The shield marker requests projectile $2E subtype four in the eight-slot projectile pool. That projectile requests two type 1 effects, also ID $2E, through the independent forty-slot pool. Each stores a link to the projectile, which in turn holds the armor address. One free small slot yields only the even child. Allocation failure does not cause a retry. Each surviving effect moves horizontally with a four-pixel drift plus an independent oscillation. It uses the linked phase as its release signal. Replaying the integer recurrence for all eight valid launch indices shows that after 34 surviving updates the velocities and direction flags return to their seeds. Both integrated velocity sums are zero over the period. Only the separate drift accumulates, moving the child 136 pixels in its facing direction beyond its starting offset. At each exact endpoint the direction flips without an increment.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 effect direct page | +$00 | 1 | Status. The spawner increments a free byte to one. Restricted scheduling excludes this value from full updates. | `05:B775`, `80:DB0F`, `80:DB34`, `80:DB38`, `02:D92A` |
| Type 1 effect direct page | +$01 | 1 | Phase offset zero or two, independent of the linked projectile phase. | `01:FD2F`, `01:FD69`, `02:D92A` |
| Type 1 effect direct page | +$02 | 1 | Bit zero selects the positive horizontal step, bit one selects the positive vertical step. The odd seed also sets bit five, preserved by the bit operations. | `01:FD47`, `01:FD9C`, `01:FDC7`, `01:FDCF`, `01:FDD7`, `01:FE02`, `01:FE0A` |
| Type 1 effect direct page | +$03 | 1 | Launch index computed as twice the parent variant plus parity. The first velocity uses the whole byte doubled. Later updates use twice (index & $1E). | `05:B793`, `01:FD3F`, `01:FD49`, `01:FDD1` |
| Type 1 effect direct page | +$04 | 3 | Fractional byte followed by integer X. Spawn copies only the integer word. Each pass adds facing drift and then integrates the signed horizontal speed. | `05:B79D`, `01:FD63`, `01:FD85`, `02:D791`, `02:D795`, `02:D7A2` |
| Type 1 effect direct page | +$07 | 3 | Fractional byte followed by integer Y. Positive vertical speed decreases this coordinate. | `05:B7A2`, `02:D7A7`, `02:D7AB`, `02:D7BE` |
| Type 1 effect direct page | +$0A | 1 | Type 1 ID $2E, local to the $F527 directory. | `05:B77A`, `80:DB17`, `80:DB3E` |
| Type 1 effect direct page | +$0B | 1 | Zero subtype is the verified local initializer index. | `05:B796`, `01:FD38` |
| Type 1 effect direct page | +$11 | 1 | Parent attributes copied at launch. Bit six selects plus or minus four pixels of drift. | `05:B77F`, `01:FD73`, `01:FD75` |
| Type 1 effect direct page | +$12 | 1 | Control value two for a negative post-update vertical speed, eight otherwise. | `01:FE0C`, `01:FE16` |
| Type 1 effect direct page | +$1A | 2 | Signed horizontal speed in subpixels per update, initially zero. Step magnitude $20 and exact endpoints plus and minus $0100. | `01:FD4F`, `02:D793`, `01:FDA6`, `01:FDB2`, `01:FDBD` |
| Type 1 effect direct page | +$1C | 2 | Signed vertical speed. Its endpoint and step magnitudes depend on the parent variant. | `01:FD54`, `02:D7A9`, `01:FDE1`, `01:FDED`, `01:FDF8` |
| Type 1 effect direct page | +$1E | 2 | Low WRAM address of the parent projectile, written from the parent's direct page. Only its phase byte is tested. | `05:B7A5`, `05:B7A6`, `01:FD89`, `01:FD8B` |
| Parent projectile slot | +$01 | 1 | Phase four causes children to retire if they encounter that value before the parent is cleared. | `05:B523`, `05:B6FD`, `05:B74E`, `01:FD8B` |
| Parent projectile slot | +$02 | 1 | Action zero creates effects once. Action two drifts without retries. | `05:B700`, `05:B72E` |
| Parent projectile slot | +$37 | 1 | Variant indexing parent parameters and the child pair. Each spawn receives the doubled variant plus one parity bit. | `05:B5C0`, `05:B705`, `05:B730`, `05:B78C`, `05:B0F2` |
| Low WRAM | $0000 | 1 | Parity argument, zero for the first attempt and one for the second. | `05:B739`, `05:B741`, `05:B790` |
| Low WRAM | $1F54 | 1 | Global release signal when equal to four. | `05:B6F6`, `05:B6F9`, `05:B6FD` |
| Ordinary ROM data bank $06 | $DBBF | 2 | Parity flag bytes $00 and $21. | `01:FD41`, `01:FD44` |
| Ordinary ROM data bank $06 | $DBC1 | 16 | Four adjacent signed word pairs with magnitudes $0600, $0500, $0400 and $0300. Each negative endpoint precedes its positive counterpart. | `01:FD51`, `01:FDE1`, `01:FDED` |
| Ordinary ROM data bank $06 | $DBD1 | 16 | Signed step pairs with magnitudes $00C0, $00A0, $0080 and $0060. Each equals one eighth of the corresponding endpoint magnitude. | `01:FDE6`, `01:FDF2` |
| Vile armor slot | +$03 | 1 | Shield substate. Launch is attempted at offset four, then six even on failure. | `05:AE18`, `05:AE5A`, `05:AE7E` |
| Vile armor slot | +$39 | 1 | Countdown selected from four duration bytes. | `05:AE40`, `05:AE54` |
| Vile armor slot | +$3A | 1 | Projectile variant copied from the companion table. | `05:AE42`, `05:AE45`, `05:B0F0` |
| Parent projectile slot | +$0B | 1 | Subtype four enters the launch path distinct from zero and two. | `05:B0F7`, `05:B54D`, `05:B5DA` |
| Parent projectile slot | +$38 | 2 | Backlink to the armor. The child link instead uses child +$1E to address this projectile. | `05:B152`, `05:B153` |
| Ordinary ROM data bank $06 | $EDF6 | 4 | Shield hold counts 180, 140, 100 and 80 indexed by the low two bits of the random byte. | `05:AE3A`, `05:AE3D`, `05:AE40` |
| Ordinary ROM data bank $06 | $EDFA | 4 | Pulse indices zero through three. These bound the two children to indices zero through seven for this caller. | `05:AE42`, `05:AE45`, `05:B0F2`, `05:B78C` |
| Ordinary ROM data bank $06 | $F353 | 4 | Projectile contact and HP values 10, 8, 6 and 4 for the four indices. | `05:B5C2`, `05:B5C5`, `05:B5C7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F583` | `8B F6` | `80` | `80:F68B` | `80:DB1B` | Ordinary pass uses the word at $F527 + 2 * $2E. |
| `80:F583` | `8B F6` | `80` | `80:F68B` | `80:DB42` | Restricted pass uses the word at $F527 + 2 * $2E. |
| `01:FD34` | `38 FD` | `01` | `01:FD38` | `01:FD31` | Phase zero selects the subtype table. |
| `01:FD36` | `71 FD` | `01` | `01:FD71` | `01:FD31` | Phase two selects ongoing motion. |
| `01:FD3D` | `3F FD` | `01` | `01:FD3F` | `01:FD3A` | Subtype zero selects the initialization routine. |
| `80:F934` | `1F FA` | `80` | `80:FA1F` | `80:DCBD` | Projectile $2E resolves to its own bridge in bank $80. |
| `05:B528` | `4D B5` | `05` | `05:B54D` | `05:B525` | Parent initialization dispatch. |
| `05:B52A` | `DA B5` | `05` | `05:B5DA` | `05:B525` | Parent active dispatch. |
| `05:B52C` | `69 B7` | `05` | `05:B769` | `05:B525` | Parent release dispatch. |
| `05:B556` | `B6 B5` | `05` | `05:B5B6` | `05:B54F` | Subtype four setup. |
| `05:B5E3` | `F6 B6` | `05` | `05:B6F6` | `05:B5DC` | Subtype four active path. |
| `05:B728` | `2C B7` | `05` | `05:B72C` | `05:B702` | First action launches the pair. |
| `05:B72A` | `48 B7` | `05` | `05:B748` | `05:B702` | Second action applies drift. |
| `05:AE1D` | `27 AE` | `05` | `05:AE27` | `05:AE1A` | Shield selection. |
| `05:AE1F` | `51 AE` | `05` | `05:AE51` | `05:AE1A` | Hold timer. |
| `05:AE21` | `73 AE` | `05` | `05:AE73` | `05:AE1A` | Launch marker. |
| `05:AE23` | `87 AE` | `05` | `05:AE87` | `05:AE1A` | Post-launch state. |
| `05:AE25` | `99 AE` | `05` | `05:AE99` | `05:AE1A` | Return to the next action. |
| `06:F348` | `2A F3` | `06` | `06:F32A` | `05:B5CE` | One of four pulse bounds words in data bank $06. |
| `06:F34A` | `2E F3` | `06` | `06:F32E` | `05:B5CE` | One of four pulse bounds words in data bank $06. |
| `06:F34C` | `32 F3` | `06` | `06:F332` | `05:B5CE` | One of four pulse bounds words in data bank $06. |
| `06:F34E` | `36 F3` | `06` | `06:F336` | `05:B5CE` | One of four pulse bounds words in data bank $06. |
| `80:F68C` | `2F FD 01` | encoded | `01:FD2F` | `80:F68B` | Type 1 ID $2E bridge operand explicitly specifies bank $01. |
| `01:FD6E` | `67 B9 04` | encoded | `04:B967` | `01:FD6D` | Shared state initialization. |
| `01:FD95` | `28 D9 02` | encoded | `02:D928` | `01:FD94` | Long tail transfer to release on linked phase four. |
| `01:FD99` | `8E D7 02` | encoded | `02:D78E` | `01:FD98` | Signed velocity integration before either adjustment. |
| `01:FE19` | `36 D6 02` | encoded | `02:D636` | `01:FE18` | Submission after the post-update velocity test. |
| `01:FE1D` | `4A B9 04` | encoded | `04:B94A` | `01:FE1C` | Tail call to advance the current state. |
| `05:B73D` | `6D B7` | `05` | `05:B76D` | `05:B73C` | First linked child with parity zero. |
| `05:B745` | `6D B7` | `05` | `05:B76D` | `05:B744` | Second linked child with parity one. |
| `05:B76A` | `33 D9 02` | encoded | `02:D933` | `05:B769` | The parent releases a projectile slot. |
| `05:B770` | `59 D8 02` | encoded | `02:D859` | `05:B76F` | The child allocator draws from the distinct small-effect pool. |
| `80:FA20` | `23 B5 05` | encoded | `05:B523` | `80:FA1F` | Cross-bank call for the parent projectile. |
| `05:AE7A` | `E5 B0` | `05` | `05:B0E5` | `05:AE79` | Try to spawn the parent pulse. |
| `05:B0E8` | `DE D8 02` | encoded | `02:D8DE` | `05:B0E7` | Projectile allocation uses the larger $40-byte pool. |
| `05:B0EE` | `27 B1` | `05` | `05:B127` | `05:B0ED` | Activate the projectile and link its owner. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB07

Ordinary type 1 scheduling walks forty $20-byte slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818        ; The first slot starts at $1818.
80:DB0C  16   8   TCD               ; Make each record the direct page.
80:DB0D  16   8   SEP #$30          ; Use byte A and byte indexes for status and ID.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Skip empty slots.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear bit seven of +$0E.
80:DB17   8   8   LDA $0A           ; Load the family-local ID.
80:DB19   8   8   ASL A             ; Double $2E to $5C.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Call the word at $80:F583 through the table at $80:F527.
80:DB1E   8   8   REP #$21          ; Widen A and clear carry.
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020        ; Advance 32 bytes.
80:DB24  16   8   CMP #$1D18        ; Stop at the exclusive upper bound $1D18.
80:DB27  16   8   BCC $80:DB0C      ; Loop on unsigned lower.
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

Restricted type 1 scheduling requires status bit seven for full processing.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818        ; Begin at the same first record.
80:DB31  16   8   TCD
80:DB32  16   8   SEP #$30          ; Use byte A and indexes.
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F      ; An empty slot simply advances.
80:DB38   8   8   BPL $80:DB47      ; A positive status branches to the submission-only test.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E           ; Clear the transient bit for negative status.
80:DB3E   8   8   LDA $0A           ; Use the same ID.
80:DB40   8   8   ASL A             ; Double it.
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Use the same bank-$80 bridge as ordinary mode.
80:DB45   8   8   BRA $80:DB4F      ; Continue with the next record.
```

### 80:DB47

When status is positive, the restricted pass skips the controller.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E           ; Read the submission flag byte.
80:DB49   8   8   BPL $80:DB4F      ; Skip the service if bit seven is clear.
80:DB4B   8   8   JSL $02D636       ; Request submission without running the linked motion and owner test.
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Use the same stride.
80:DB55  16   8   CMP #$1D18        ; Stop before $1D18.
80:DB58  16   8   BCC $80:DB31
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 80:F68B

Same-bank bridge for both type 1 scheduling modes.

```asm
; Source    M   X   Instruction       Interpretation
80:F68B   8   8   JSL $01FD2F       ; Call the controller at $01:FD2F with the type 1 slot as direct page.
80:F68F   8   8   RTS               ; Return from the indexed near call.
```

### 01:FD2F

The controller jumps through a two-word phase table.

```asm
; Source    M   X   Instruction       Interpretation
01:FD2F   8   8   LDX $01           ; Read +$01 as a byte offset.
01:FD31   8   8   JMP ($FD34,X)     ; Jump in program bank $01. The selected path must return to the long caller.
```

### 01:FD38

Phase zero performs a second indexed jump on subtype.

```asm
; Source    M   X   Instruction       Interpretation
01:FD38   8   8   LDX $0B           ; Read the subtype directly.
01:FD3A   8   8   JMP ($FD3D,X)     ; The single word before the target routine covers subtype zero. No bounds check or scaling occurs here.
```

### 01:FD3F

Read the parent's launch index twice, first for initial flags and then for a vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:FD3F   8   8   LDA $03           ; Read the launch index from +$03.
01:FD41   8   8   AND #$01          ; Keep only parity.
01:FD43   8   8   TAX
01:FD44   8   8   LDA $DBBF,X       ; Read $00 for even or $21 for odd from the two-byte table in DBR $06.
01:FD47   8   8   STA $02           ; Store the entire flag byte. Later horizontal and vertical tests use separate bits.
01:FD49   8   8   LDA $03           ; Reload the complete index for the initial velocity, independently of parity.
01:FD4B   8   8   ASL A             ; Double the byte to index a word table.
01:FD4C   8   8   TAX
01:FD4D   8   8   REP #$20          ; Use word A, leaving X byte-sized.
01:FD4F  16   8   STZ $1A           ; Begin with zero horizontal speed.
01:FD51  16   8   LDA $DBC1,X       ; Read a signed velocity from $06:DBC1 plus X.
01:FD54  16   8   STA $1C           ; Install the vertical velocity without changing N.
01:FD56  16   8   BPL $01:FD5D      ; BPL branches for nonnegative velocity.
01:FD58  16   8   LDA #$0008        ; Negative velocity selects an initial X adjustment of plus eight.
01:FD5B  16   8   BRA $01:FD60      ; Join the word addition.
```

### 01:FD5D

Apply the initial offset, then fall through directly into phase two.

```asm
; Source    M   X   Instruction       Interpretation
01:FD5D  16   8   LDA #$FFF8        ; Nonnegative velocity selects minus eight.
01:FD60  16   8   CLC
01:FD61  16   8   ADC $05           ; Add the signed displacement to the integer X coordinate.
01:FD63  16   8   STA $05           ; Leave the fractional byte unchanged.
01:FD65  16   8   SEP #$20          ; Return to byte A.
01:FD67   8   8   LDA #$02
01:FD69   8   8   STA $01           ; Set active phase two.
01:FD6B   8   8   LDA #$08
01:FD6D   8   8   JSL $04B967       ; Initialize state eight. There is no intervening return before the active controller.
```

### 01:FD71

Every active pass adds a facing-dependent horizontal offset before checking the parent.

```asm
; Source    M   X   Instruction       Interpretation
01:FD71   8   8   REP #$30          ; Widen A and both indexes.
01:FD73  16  16   LDA $11           ; Read a word beginning at the attribute byte.
01:FD75  16  16   BIT #$0040        ; Only bit six of the low byte selects the direction.
01:FD78  16  16   BEQ $01:FD7F      ; A clear bit uses minus four.
01:FD7A  16  16   LDA #$0004        ; A set bit uses plus four.
01:FD7D  16  16   BRA $01:FD82      ; Join the coordinate add.
```

### 01:FD7F

Read only the linked phase byte. Phase four releases this effect immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:FD7F  16  16   LDA #$FFFC        ; Load minus four in word A.
01:FD82  16  16   CLC
01:FD83  16  16   ADC $05           ; Combine the facing drift with the current X.
01:FD85  16  16   STA $05           ; Store integer X before testing the parent.
01:FD87  16  16   SEP #$20          ; Use byte A while retaining word X.
01:FD89   8  16   LDX $1E           ; Read a low WRAM address from +$1E.
01:FD8B   8  16   LDA $0001,X       ; Fetch only the linked record's phase at +$01.
01:FD8E   8  16   SEP #$10          ; Restore byte indexes.
01:FD90   8   8   CMP #$04          ; Compare against exactly four.
01:FD92   8   8   BNE $01:FD98      ; All other phase values continue to integration.
01:FD94   8   8   JML $02D928       ; Jump across banks to common release. The helper returns directly to the bridge.
```

### 01:FD98

Integrate the old velocities before the horizontal adjustment.

```asm
; Source    M   X   Instruction       Interpretation
01:FD98   8   8   JSL $02D78E       ; Add signed X speed and subtract signed Y speed with fractional carry.
01:FD9C   8   8   LDA $02           ; Read the motion flags.
01:FD9E   8   8   BIT #$01          ; Bit zero selects the next horizontal increment.
01:FDA0   8   8   REP #$20          ; Use word A without changing Z from BIT.
01:FDA2  16   8   BNE $01:FDB0      ; Set selects the positive branch.
01:FDA4  16   8   LDA $1A
01:FDA6  16   8   CMP #$FF00        ; Clear selects the negative limit $FF00.
01:FDA9  16   8   BEQ $01:FDC3      ; Only exact equality changes direction. There is no signed inequality clamp.
01:FDAB  16   8   LDA #$FFE0        ; Otherwise add minus 32 subpixels per update.
01:FDAE  16   8   BRA $01:FDBA      ; Join the signed word addition.
```

### 01:FDB0

Positive horizontal increment and shared addition.

```asm
; Source    M   X   Instruction       Interpretation
01:FDB0  16   8   LDA $1A
01:FDB2  16   8   CMP #$0100        ; Compare with plus 256 subpixels per update.
01:FDB5  16   8   BEQ $01:FDCB      ; On equality clear bit zero and leave the speed alone.
01:FDB7  16   8   LDA #$0020        ; Otherwise add plus 32.
01:FDBA  16   8   CLC
01:FDBB  16   8   ADC $1A           ; Add the selected signed step to the previous velocity.
01:FDBD  16   8   STA $1A           ; Keep the low sixteen bits.
01:FDBF  16   8   SEP #$20          ; Restore byte A.
01:FDC1   8   8   BRA $01:FDD1      ; Proceed to the vertical test.
```

### 01:FDC3

Negative horizontal endpoint.

```asm
; Source    M   X   Instruction       Interpretation
01:FDC3  16   8   SEP #$20          ; Restore byte A.
01:FDC5   8   8   LDA #$01
01:FDC7   8   8   TSB $02           ; Set bit zero without disturbing the other flags.
01:FDC9   8   8   BRA $01:FDD1      ; Skip the velocity add for this visit.
```

### 02:D78E

The shared integrator applies horizontal and vertical words with opposite signs to three-byte positions.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Save widths and flags.
02:D78F   8   8   REP #$21          ; Clear carry and widen A.
02:D791  16   8   LDA $04           ; Read X fraction plus low integer byte.
02:D793  16   8   ADC $1A           ; Add the current horizontal velocity.
02:D795  16   8   STA $04           ; Write the low sixteen bits of the position.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B           ; Test the high speed byte for sign extension.
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A             ; A negative velocity supplies $FF.
02:D7A0   8   8   ADC $06           ; Add the high position byte with carry.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC               ; Set carry for vertical subtraction.
02:D7A7  16   8   LDA $07           ; Read Y fraction plus low integer byte.
02:D7A9  16   8   SBC $1C           ; Subtract the current vertical velocity. Positive values move upward.
02:D7AB  16   8   STA $07           ; Store the result.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D           ; Determine the sign extension of vertical speed.
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Propagate the borrow into the high Y byte.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore flags before returning.
```

### 02:D7C1

Integration returns with the saved caller widths.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Return to $01:FD9C.
```

### 02:D928

The phase-four parent test transfers directly to common release.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Clear in words.
02:D92A  16   8   STZ $00           ; Reset status and phase.
02:D92C  16   8   STZ $02           ; Reset flags and launch index.
02:D92E  16   8   STZ $0E           ; Clear the word at +$0E. The link and fractional coordinates are untouched.
02:D930  16   8   SEP #$20          ; Return to byte A.
02:D932   8   8   RTL               ; Return to the type 1 bridge.
```

### 01:FDCB

Clear the horizontal direction bit at the positive endpoint, then choose a vertical pair.

```asm
; Source    M   X   Instruction       Interpretation
01:FDCB  16   8   SEP #$20          ; Narrow A only on the endpoint route.
01:FDCD   8   8   LDA #$01
01:FDCF   8   8   TRB $02           ; Clear bit zero at plus 256.
01:FDD1   8   8   LDA $03           ; All horizontal branches join at the launch index.
01:FDD3   8   8   AND #$1E          ; Discard parity and bits five through seven.
01:FDD5   8   8   ASL A             ; Double the masked byte to obtain offsets zero, four, eight or twelve for indices zero through seven.
01:FDD6   8   8   TAX
01:FDD7   8   8   LDA $02
01:FDD9   8   8   BIT #$02          ; Bit one of +$02 selects the vertical direction.
01:FDDB   8   8   REP #$20          ; Widen A without changing the branch condition.
01:FDDD  16   8   BNE $01:FDEB      ; A set bit requests the positive half of the table pair.
01:FDDF  16   8   LDA $1C
01:FDE1  16   8   CMP $DBC1,X       ; Compare the current vertical speed to the negative endpoint.
01:FDE4  16   8   BEQ $01:FDFE      ; Exact equality flips the direction without adding.
01:FDE6  16   8   LDA $DBD1,X       ; Otherwise read the signed negative step from $06:DBD1 plus X.
01:FDE9  16   8   BRA $01:FDF5      ; Join the vertical update.
```

### 01:FDEB

Positive vertical endpoint and shared velocity update.

```asm
; Source    M   X   Instruction       Interpretation
01:FDEB  16   8   LDA $1C
01:FDED  16   8   CMP $DBC3,X       ; Use the second word of the same endpoint pair.
01:FDF0  16   8   BEQ $01:FE06      ; Equality clears bit one without adding.
01:FDF2  16   8   LDA $DBD3,X       ; Read the positive step from the second word of the step pair.
01:FDF5  16   8   CLC
01:FDF6  16   8   ADC $1C           ; Add the selected signed step to current vertical speed.
01:FDF8  16   8   STA $1C           ; Store the word with wraparound.
01:FDFA  16   8   SEP #$20          ; Narrow A.
01:FDFC   8   8   BRA $01:FE0C      ; Go to the velocity sign test.
```

### 01:FDFE

Negative vertical endpoint.

```asm
; Source    M   X   Instruction       Interpretation
01:FDFE  16   8   SEP #$20          ; Narrow A.
01:FE00   8   8   LDA #$02
01:FE02   8   8   TSB $02           ; Set bit one without changing other flags.
01:FE04   8   8   BRA $01:FE0C      ; Leave vertical speed at the endpoint.
```

### 01:FE06

Positive vertical endpoint and common sign test.

```asm
; Source    M   X   Instruction       Interpretation
01:FE06  16   8   SEP #$20          ; Narrow A on the positive endpoint route.
01:FE08   8   8   LDA #$02
01:FE0A   8   8   TRB $02           ; Clear bit one.
01:FE0C   8   8   LDA $1D           ; Read the high byte of post-update vertical speed.
01:FE0E   8   8   BPL $01:FE14      ; Zero and positive speeds select eight.
01:FE10   8   8   LDA #$02          ; Negative speeds select two.
01:FE12   8   8   BRA $01:FE16      ; Join the control write.
```

### 01:FE14

Finish a surviving active visit.

```asm
; Source    M   X   Instruction       Interpretation
01:FE14   8   8   LDA #$08          ; Use eight on the nonnegative branch.
01:FE16   8   8   STA $12           ; Install the control byte at +$12.
01:FE18   8   8   JSL $02D636       ; Submit the current position.
01:FE1C   8   8   JML $04B94A       ; Transfer to the common state advance without another local return.
```

### 05:B72C

A parent action requests two distinct type 1 records.

```asm
; Source    M   X   Instruction       Interpretation
05:B72C   8   8   LDA #$02          ; Select action two for future visits.
05:B72E   8   8   STA $02           ; Store the parent action before attempting either allocation.
05:B730   8   8   LDA $37           ; Read the parent variant.
05:B732   8   8   CLC
05:B733   8   8   ADC #$06          ; Add six to select the parent state.
05:B735   8   8   JSL $04B967       ; Initialize it.
05:B739   8   8   STZ $0000         ; Set the parity argument to zero.
05:B73C   8   8   JSR $B76D         ; Attempt the even child first.
05:B73F   8   8   LDA #$01
05:B741   8   8   STA $0000         ; Store one for the second attempt.
05:B744   8   8   JSR $B76D         ; Attempt the odd child regardless of the first return.
05:B747   8   8   RTS               ; There is no rollback of an earlier successful allocation.
```

### 05:B748

On later visits the parent can enter phase four while still applying its final four-pixel drift.

```asm
; Source    M   X   Instruction       Interpretation
05:B748   8   8   LDA $0E           ; Read the parent's previous transient byte.
05:B74A   8   8   BNE $05:B750      ; Nonzero bypasses the phase-four write.
05:B74C   8   8   LDA #$04
05:B74E   8   8   STA $01           ; Queue release on zero.
05:B750   8   8   REP #$20          ; Use word A for the integer coordinate adjustment.
05:B752  16   8   LDA $11
05:B754  16   8   BIT #$0040        ; Read the same facing bit copied to each linked child.
05:B757  16   8   BEQ $05:B75E      ; Clear selects a negative displacement.
05:B759  16   8   LDA #$0004        ; Set selects plus four.
05:B75C  16   8   BRA $05:B761      ; Join the integer addition.
```

### 05:B769

Parent release uses the projectile service.

```asm
; Source    M   X   Instruction       Interpretation
05:B769   8   8   JML $02D933       ; Release the larger projectile slot independently of the small children.
```

### 05:B76D

Allocate and initialize one linked effect. Allocation success returns byte A, word X and Z set.

```asm
; Source    M   X   Instruction       Interpretation
05:B76D   8   8   REP #$10          ; Set word indexes for the allocator.
05:B76F   8  16   JSL $02D859       ; Search the forty-record type 1 pool.
05:B773   8  16   BNE $05:B7A9      ; Z clear skips every child write.
05:B775   8  16   INC $0000,X       ; Increment the free status byte to one.
05:B778   8  16   LDA #$2E
05:B77A   8  16   STA $000A,X       ; Assign type 1 ID $2E.
05:B77D   8  16   LDA $11
05:B77F   8  16   STA $0011,X       ; Copy parent attributes including bit six.
05:B782   8  16   LDA $16
05:B784   8  16   STA $0016,X       ; Copy +$16.
05:B787   8  16   LDA $18
05:B789   8  16   STA $0018,X       ; Copy +$18.
05:B78C   8  16   LDA $37           ; Read parent +$37.
05:B78E   8  16   ASL A             ; Double the byte.
05:B78F   8  16   CLC
05:B790   8  16   ADC $0000         ; Add parity zero or one from absolute low WRAM $0000.
05:B793   8  16   STA $0003,X       ; Store the combined launch index in child +$03.
05:B796   8  16   STZ $000B,X       ; Clear subtype to select the one verified table entry.
05:B799   8  16   REP #$20          ; Use word A for integer coordinates and parent address.
05:B79B  16  16   LDA $05
05:B79D  16  16   STA $0005,X       ; Copy integer X without resetting the fractional byte.
05:B7A0  16  16   LDA $08
05:B7A2  16  16   STA $0008,X       ; Copy integer Y.
05:B7A5  16  16   TDC               ; Get the parent's direct page base.
05:B7A6  16  16   STA $001E,X       ; Store its low WRAM address at child +$1E.
05:B7A9  16  16   SEP #$30          ; Normalize both widths on either return path.
05:B7AB   8   8   RTS               ; Return to the caller without scheduling a retry.
```

### 02:D859

Small-effect allocator checks the status and phase together.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30          ; Widen both registers before scanning.
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X       ; Read the first word.
02:D861  16  16   BEQ $02:D8C1      ; A zero word takes the success exit.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by one $20-byte record.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Compare against $1D18.
02:D86C  16  16   BCC $02:D85E      ; Scan in ascending address order.
02:D86E  16  16   SEP #$20          ; Narrow A only on exhaustion.
02:D870   8  16   LDA #$01          ; Return one with Z clear.
02:D872   8  16   RTL               ; The caller has no available child record.
```

### 05:B75E

Complete the parent's signed horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
05:B75E  16   8   LDA #$FFFC        ; Use minus four.
05:B761  16   8   CLC
05:B762  16   8   ADC $05           ; Add to the integer coordinate.
05:B764  16   8   STA $05           ; Store X.
05:B766  16   8   SEP #$20          ; Narrow A only.
05:B768   8   8   RTS
```

### 02:D8C1

Allocator success preserves word X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Return byte A with the zero flag explicitly set.
02:D8C3   8  16   RTL               ; The caller must activate the free record.
```

### 80:DCB9

The parent uses a different dispatch table even though its numeric ID is also $2E.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A           ; Read the projectile ID.
80:DCBB   8   8   ASL A             ; Double the selector.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Use $80:F934 in the table at $80:F8D8.
```

### 80:FA1F

The parent bridge targets the Vile Mk-II armor projectile controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FA1F   8   8   JSL $05B523       ; Call $05:B523 in the projectile slot context.
80:FA23   8   8   RTS               ; Return to the projectile scan.
```

### 05:B523

Projectile outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:B523   8   8   LDX $01           ; Read the phase from the projectile.
05:B525   8   8   JMP ($B528,X)     ; Select a bank-$05 word by byte offset.
```

### 05:B54D

The parent subtype distinguishes this launch from two other projectile controllers.

```asm
; Source    M   X   Instruction       Interpretation
05:B54D   8   8   LDX $0B           ; Read +$0B directly.
05:B54F   8   8   JMP ($B552,X)     ; Offset four selects the setup that uses +$37.
```

### 05:B5B6

Initialize projectile subtype four before the launch update.

```asm
; Source    M   X   Instruction       Interpretation
05:B5B6   8   8   STZ $30           ; Clear +$30.
05:B5B8   8   8   LDA #$40
05:B5BA   8   8   TSB $00           ; Set status bit six.
05:B5BC   8   8   LDA #$02
05:B5BE   8   8   STA $28           ; Select receiver two.
05:B5C0   8   8   LDX $37           ; Read the parent variant.
05:B5C2   8   8   LDA $F353,X       ; Use the variant for the byte table at $06:F353.
05:B5C5   8   8   STA $27           ; Store the HP byte.
05:B5C7   8   8   STA $26           ; Store the contact byte.
05:B5C9   8   8   TXA
05:B5CA   8   8   ASL A             ; Double the variant.
05:B5CB   8   8   TAX
05:B5CC   8   8   REP #$20
05:B5CE  16   8   LDA $F348,X       ; Read the word bounds address at $06:F348 plus twice the variant.
05:B5D1  16   8   STA $20           ; Install the bounds.
05:B5D3  16   8   SEP #$20
05:B5D5   8   8   LDA #$02
05:B5D7   8   8   STA $01           ; Select active phase two.
05:B5D9   8   8   RTL               ; No child request yet.
```

### 05:B5DA

Projectile active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:B5DA   8   8   LDX $0B           ; Read subtype four from the parent.
05:B5DC   8   8   JMP ($B5DF,X)     ; Offset four reaches the linked pair's spawning action.
```

### 05:B6F6

A global phase-four signal cancels the parent action.

```asm
; Source    M   X   Instruction       Interpretation
05:B6F6   8   8   LDA $1F54         ; Read the global control byte.
05:B6F9   8   8   CMP #$04          ; Compare with four.
05:B6FB   8   8   BNE $05:B700      ; Other values run the active action.
05:B6FD   8   8   STA $01           ; Publish phase four for the child guard.
05:B6FF   8   8   RTL               ; Return before the local action.
```

### 05:B700

Select parent action before the variant-dependent collision path.

```asm
; Source    M   X   Instruction       Interpretation
05:B700   8   8   LDX $02           ; Read the action offset.
05:B702   8   8   JSR ($B728,X)     ; Offset zero requests both effects. Offset two drifts.
05:B705   8   8   LDA $37           ; Read the variant after the action.
05:B707   8   8   CMP #$02
05:B709   8   8   BPL $05:B717      ; For the low variant numbers, two and above branch to the alternate path via N clear.
05:B70B   8   8   JSL $04CB31       ; Lower variants process player contact.
05:B70F   8   8   JSL $02D636       ; Submit the parent.
05:B713   8   8   JML $04B94A       ; Advance the parent state.
```

### 05:B717

Alternate parent retention path.

```asm
; Source    M   X   Instruction       Interpretation
05:B717   8   8   STZ $0E           ; Clear the transient byte.
05:B719   8   8   JSL $02D58A       ; Run the wide camera check.
05:B71D   8   8   BCS $05:B727      ; Carry set skips contact and leaves the byte at zero.
05:B71F   8   8   LDA #$81
05:B721   8   8   STA $0E           ; Inside, set +$0E to $81.
05:B723   8   8   JSL $04CB31       ; Process player contact on the projectile.
05:B727   8   8   RTL
```

### 05:AE18

The armor's shield sequence dispatches through its own substate.

```asm
; Source    M   X   Instruction       Interpretation
05:AE18   8   8   LDX $03           ; Read the armor substate.
05:AE1A   8   8   JMP ($AE1D,X)     ; Use a byte offset into the local shield table.
```

### 05:AE27

Select a shield duration and corresponding projectile variant with a common two-bit index.

```asm
; Source    M   X   Instruction       Interpretation
05:AE27   8   8   JSL $02E13F       ; Update the facing before entering the shield hold.
05:AE2B   8   8   LDA #$02
05:AE2D   8   8   STA $03           ; Select substate two.
05:AE2F   8   8   LDA #$01
05:AE31   8   8   STA $28
05:AE33   8   8   STA $1F57
05:AE36   8   8   JSL $04BE35       ; Request the selection byte.
05:AE3A   8   8   AND #$03          ; Limit X to the four possible rows.
05:AE3C   8   8   TAX
05:AE3D   8   8   LDA $EDF6,X       ; Read the duration byte from $06:EDF6 plus X.
05:AE40   8   8   STA $39           ; Store the hold timer.
05:AE42   8   8   LDA $EDFA,X       ; Use the same index for $06:EDFA.
05:AE45   8   8   STA $3A           ; Save the parent variant in armor +$3A.
05:AE47   8   8   LDA #$05
05:AE49   8   8   STA $1F58
05:AE4C   8   8   JSL $04B967       ; Initialize the shield state.
05:AE50   8   8   RTS
```

### 05:AE51

The shield timer must expire before the launch marker is read.

```asm
; Source    M   X   Instruction       Interpretation
05:AE51   8   8   JSR $B075
05:AE54   8   8   DEC $39           ; Decrement the hold byte.
05:AE56   8   8   BNE $05:AE72      ; Continue waiting if nonzero.
05:AE58   8   8   LDA #$04
05:AE5A   8   8   STA $03           ; Select launch substate four.
05:AE5C   8   8   LDA $11
05:AE5E   8   8   AND #$FD
05:AE60   8   8   STA $11
05:AE62   8   8   LDA #$1D
05:AE64   8   8   STA $28           ; Change the armor receiver.
05:AE66   8   8   STA $1F57
05:AE69   8   8   LDA #$07
05:AE6B   8   8   STA $1F58
05:AE6E   8   8   JSL $04B967       ; Initialize the pulse state.
05:AE72   8   8   RTS
```

### 05:AE73

Once marker bit six is set, request a projectile and advance even if no slot was free.

```asm
; Source    M   X   Instruction       Interpretation
05:AE73   8   8   LDA $0F
05:AE75   8   8   BIT #$40          ; Read the launch bit from the marker byte.
05:AE77   8   8   BEQ $05:AE86      ; With the bit clear, leave the substate unchanged.
05:AE79   8   8   JSR $B0E5         ; Try the projectile allocator.
05:AE7C   8   8   LDA #$06
05:AE7E   8   8   STA $03           ; Move to substate six without checking success.
05:AE80   8   8   LDA #$04
05:AE82   8   8   JSL $01802B       ; Feedback is requested independently of allocation.
05:AE86   8   8   RTS
```

### 05:B0E5

Allocate a projectile before the smaller effect pair exists.

```asm
; Source    M   X   Instruction       Interpretation
05:B0E5   8   8   REP #$10          ; Use word X and Y.
05:B0E7   8  16   JSL $02D8DE       ; Search the eight projectile slots, distinct from the forty effect slots.
05:B0EB   8  16   BNE $05:B112      ; Allocation failure skips the projectile setup.
05:B0ED   8  16   JSR $B127         ; Activate the projectile and store its armor backlink.
05:B0F0   8  16   LDA $3A           ; Read the selected shield variant.
05:B0F2   8  16   STA $0037,X       ; Copy to projectile +$37.
05:B0F5   8  16   LDA #$04
05:B0F7   8  16   STA $000B,X       ; Subtype four requests the paired-effect path.
05:B0FA   8  16   BRA $05:B112      ; Return through the width restore.
```

### 05:B112

Both projectile allocation outcomes restore both byte widths.

```asm
; Source    M   X   Instruction       Interpretation
05:B112   8  16   SEP #$30          ; Narrow A and indexes.
05:B114   8   8   RTS               ; No automatic retry.
```

### 05:B127

Construct the projectile record and its armor link.

```asm
; Source    M   X   Instruction       Interpretation
05:B127   8  16   INC $0000,X       ; Activate the selected projectile slot.
05:B12A   8  16   LDA #$2E
05:B12C   8  16   STA $000A,X       ; Write projectile ID $2E in this pool.
05:B12F   8  16   LDA $16
05:B131   8  16   INC A
05:B132   8  16   STA $0016,X
05:B135   8  16   LDA $18
05:B137   8  16   STA $0018,X
05:B13A   8  16   LDA $11
05:B13C   8  16   AND #$F9
05:B13E   8  16   ORA $38
05:B140   8  16   CLC
05:B141   8  16   ADC #$04
05:B143   8  16   STA $0011,X       ; Store the adjusted attributes.
05:B146   8  16   REP #$20          ; Use word A for coordinates and the owner pointer.
05:B148  16  16   LDA $05
05:B14A  16  16   STA $0005,X       ; Copy armor X.
05:B14D  16  16   LDA $08
05:B14F  16  16   STA $0008,X       ; Copy armor Y.
05:B152  16  16   TDC               ; Read the armor's direct page base.
05:B153  16  16   STA $0038,X       ; Save it in projectile +$38. The effects will point to this projectile, one level down.
05:B156  16  16   SEP #$20          ; Restore byte A and retain word X.
05:B158   8  16   RTS
```

## Sources

- `docs/bosses/encounters/X3-VileMkII.md`
- `docs/parity/native-code/x3/x3-map-animation.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `XSharp.Bosses.X3/VileMkIIShot.cs`
- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`
- `XSharp.Tests/VileMkIITests.cs`

## Open questions

- VileMkIIControl uses the same four shield durations. VileMkIIShot implements the parent pulse with damage 10 minus twice the variant and four pixels of drift. The reviewed Fire, OnSpawn and Pulse update paths do not create the two small linked records. This leaves both motion and competition for effect slots to compare. The ROM children have no direct player contact call in this controller.
- The parent guard compares only phase four. There is no status, ID or reciprocal-link validation, no local timeout, and no local camera release in the child. Skipped passes and recycled pointers require observation before inferring lifetime. The 34-update recurrence is a static arithmetic check with no early retirement, not a gameplay trace.
- The table bounds here are established by the shield selector and the two explicit parity arguments. A different caller could supply other bytes. The assignment has no static type 1 placement and no independent live confirmation of allocation outcomes.
