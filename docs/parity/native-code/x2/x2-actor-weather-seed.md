# X2 — WeatherSeed release, failed hatches and debris allocation

Static X2 USA review, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The 13 primary X2 package streams contain seven type 3 Sky Farmers, all in stage 02, and no direct $24, $27 or $28 placements. WeatherSeed is the $24 child. Applied weather 2 rejects the carrier before allocation. Weather 3 selects subtype zero, and other admitted values select one. An impact attempts five effect allocations before testing whether $1F5D equals four. Only successful effect allocations consume a random draw here. The controller reserves a hatchling count before scanning the enemy pool and rolls it back on exhaustion. Both rejection paths attempt a separate effect. Success and failure set routine four but leave the common contact checks reachable on the same call. A later dispatch clears the record.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Sky Farmer direct page | +$36 | 2 | Address in the enemy pool, valid while the attachment latch is set. | `02:BD0C`, `02:BFC6`, `02:BD65`, `02:BFB1` |
| Sky Farmer direct page | +$3A | 1 | Nonzero while the seed is held. Allocation failure, link loss and release clear or leave it clear. | `02:BD04`, `02:BD0E`, `02:BFD4`, `02:BD5F`, `02:BFBD` |
| Global low RAM | $1F53 | 1 | Applied weather sampled by the carrier. Two rejects initialization, three selects subtype zero. | `02:BCCA`, `02:BCCD`, `02:BD18`, `02:BD1B` |
| Seed record | +$00 | 1 | Activity byte initialized on reservation. It is checked again during carrier updates. | `02:BF4A`, `02:BFC8`, `00:D1C9` |
| Seed record | +$0A | 1 | ID $24, selected from the same bank-$00 enemy directory as the carrier and hatchlings. | `02:BD12`, `02:BFCD`, `00:D221` |
| Seed record | +$0B | 1 | Subtype zero for Rightod and one for Sabottein. It also selects the fixed pose and first effect parameter. | `02:BD15`, `02:BD1F`, `02:C047`, `02:C0BC`, `02:C0F1` |
| Seed direct page | +$01 | 1 | Even main byte offset. Zero initializes, two runs contacts and movement, four clears the record on dispatch. | `02:C024`, `02:C05B`, `02:C08B`, `02:C109`, `00:DB5E` |
| Seed direct page | +$02 | 1 | Even substate offset. Zero is held, two runs the released phase. | `02:C05D`, `02:BFB5`, `02:C06C`, `02:C06E` |
| Seed direct page | +$03 | 1 | Zero selects a fresh velocity and gravity load on every released update. | `02:C05F`, `02:BFB8`, `02:C093`, `02:C095` |
| Seed direct page | +$05 | 2 | Integer X in pixels. The carrier writes it while held. Impact copies it into hatchling and effect slots. | `02:BD69`, `02:C0FB`, `02:C0FD`, `02:C154` |
| Seed direct page | +$08 | 2 | Integer Y in pixels after attachment offset or terrain resolution. Word stores preserve adjacent fractional bytes. | `02:BD7B`, `02:C100`, `02:C102`, `02:C159` |
| Seed direct page | +$1C | 2 | Signed upward speed with eight fractional bits. Reloaded to -1024 before gravity. | `02:C09E`, `02:C0A8` |
| Seed direct page | +$1E | 1 | Gravity applied before movement, 64 units per update. | `02:C0A6`, `02:C0A8` |
| Seed direct page | +$20 | 2 | Descriptor pointer in data bank $06. Bytes +2 and +3 are seven. Bytes +7 and +8 are one and nine. | `02:C052`, `02:C055`, `02:C0AC` |
| Seed direct page | +$2B | 1 | Contact mask. Bit 2 gates the impact sequence. | `02:C0B0`, `02:C0B2`, `02:C0B4` |
| Seed direct page | +$2F | 1 | Nonzero mode suppressing the normal floor search extension. | `02:C045`, `02:C0AC` |
| Seed direct page | +$33 | 1 | Copy of the initial flag byte, merged back into +$11 before processing contacts. | `02:C037`, `02:C068`, `02:C06A` |
| Global low RAM | $1F5D | 1 | Shared byte count on this family path. A new hatch reserves first. Allocation failure rolls it back. Both child cleanup paths decrement it before clearing their slot. | `02:C0DD`, `02:C0E0`, `02:C0E5`, `02:C10E`, `02:C593`, `02:C848` |
| Effect slot indexed by X | +$0B | 1 | Encoded debris argument or separate failure parameter. Debris always sets bit 7. | `02:C13C`, `02:C13F`, `02:C141`, `08:E0DA` |
| Effect slot indexed by X | +$11 | 1 | Seed flags with bit 6 toggled according to one random draw on successful debris allocation. | `02:C144`, `02:C148`, `02:C14A`, `02:C14C` |
| Global low RAM | $09D6 | 2 | Little-endian random state. The returned byte is the new low byte. Only the five debris calls are counted here. | `08:CB45`, `08:CB4A`, `08:CB50`, `08:CB54`, `08:CB57` |
| Global low RAM | $0000 | 2 | Debris argument and actor ID while allocating. The alternate effect producer reuses the word for integer X. | `02:C125`, `02:C12A`, `02:C136`, `02:C13C`, `08:E0FB`, `08:E0E2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBD0` | `03 FD` | `00` | `00:FD03` | `00:D225` | Enemy ID $21, doubled offset $42. |
| `00:FBD6` | `12 FD` | `00` | `00:FD12` | `00:D225` | Enemy ID $24, doubled offset $48. |
| `00:FBDC` | `1D FD` | `00` | `00:FD1D` | `00:D225` | Enemy ID $27, doubled offset $4E. |
| `00:FBDE` | `22 FD` | `00` | `00:FD22` | `00:D225` | Enemy ID $28, doubled offset $50. |
| `00:FD04` | `BD BC 02` | encoded | `02:BCBD` | `00:FD03` | Carrier controller. |
| `00:FD13` | `24 C0 02` | encoded | `02:C024` | `00:FD12` | WeatherSeed controller. |
| `00:FD1E` | `61 C1 02` | encoded | `02:C161` | `00:FD1D` | Rightod controller. |
| `00:FD23` | `65 C6 02` | encoded | `02:C665` | `00:FD22` | Sabottein controller. |
| `02:BCC2` | `CA BC` | `02` | `02:BCCA` | `02:BCBF` | Parent initialization. |
| `02:BCC4` | `31 BD` | `02` | `02:BD31` | `02:BCBF` | Parent active phase. |
| `02:BDAD` | `18 BE` | `02` | `02:BE18` | `02:BD4C` | Carrier drop phase, byte offset two. |
| `02:BE2C` | `AB BF` | `02` | `02:BFAB` | `02:BE2B` | Jump on release marker. |
| `02:BD98` | `AB BF` | `02` | `02:BFAB` | `02:BD97` | Release on carrier hit. |
| `02:BD07` | `E5 DA 00` | encoded | `00:DAE5` | `02:BD06` | Enemy-pool reservation for the seed. |
| `02:BD23` | `4A BF` | `02` | `02:BF4A` | `02:BD22` | Linked object initialization. |
| `02:BD73` | `22 C9` | `06` | `06:C922` | `02:BD72` | Indexed absolute offset in the normal data bank. The low nibble is the index, with no inferred table length. |
| `02:C029` | `2F C0` | `02` | `02:C02F` | `02:C026` | Main offset zero, initialize. |
| `02:C02B` | `62 C0` | `02` | `02:C062` | `02:C026` | Main offset two, active. |
| `02:C02D` | `17 C1` | `02` | `02:C117` | `02:C026` | Main offset four, cleanup. |
| `02:C08E` | `92 C0` | `02` | `02:C092` | `02:C06E` | Substate zero, return directly. |
| `02:C090` | `93 C0` | `02` | `02:C093` | `02:C06E` | Substate two, released. |
| `02:C053` | `E6 C9` | `06` | `06:C9E6` | `02:C052` | Immediate descriptor word stored at +$20. Bank supplied by DB. |
| `02:C0A9` | `8D D9 00` | encoded | `00:D98D` | `02:C0A8` | Apply gravity before integrating. |
| `02:C0AD` | `5E CD 08` | encoded | `08:CD5E` | `02:C0AC` | Resolve terrain before the hatch. |
| `02:C0E9` | `E5 DA 00` | encoded | `00:DAE5` | `02:C0E8` | Hatchling allocation after the counter reservation. |
| `02:C112` | `F0 E0 08` | encoded | `08:E0F0` | `02:C111` | Quota or allocation failure effect. |
| `02:C118` | `5C DB 00` | encoded | `00:DB5C` | `02:C117` | Slot clear on main state four. |
| `02:C16A` | `8A C5` | `02` | `02:C58A` | `02:C163` | Rightod routine four releases the shared count. |
| `02:C66E` | `48 C8` | `02` | `02:C848` | `02:C667` | Sabottein routine four releases the shared count. |
| `02:C0C2` | `25 C1 02` | encoded | `02:C125` | `02:C0C1` | Subtype-specific first debris request. |
| `02:C0C8` | `25 C1 02` | encoded | `02:C125` | `02:C0C7` | Common request one. |
| `02:C0CE` | `25 C1 02` | encoded | `02:C125` | `02:C0CD` | Common request two. |
| `02:C0D4` | `25 C1 02` | encoded | `02:C125` | `02:C0D3` | Common request three. |
| `02:C0DA` | `25 C1 02` | encoded | `02:C125` | `02:C0D9` | Common request four. |
| `02:C12E` | `97 DA 00` | encoded | `00:DA97` | `02:C12D` | Allocate a debris slot. |
| `02:C145` | `42 CB 08` | encoded | `08:CB42` | `02:C144` | Draw a random byte only on allocation success. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | Allocate the additional failure effect from the same pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1C1

Ordinary enemy scan selected by $00:CEEE. D identifies the current record.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; First enemy slot.
00:D1C6  16   8   TCD
00:D1C7  16   8   SEP #$30          ; Reset both widths before each activity test.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip an inactive byte.
00:D1CD   8   8   JSR $D211         ; Save coordinates and dispatch this record.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A mode change can switch the continuation to the alternate loop.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance one 64-byte record.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Stop at $10D8 exclusive. A newly populated later record can still be visited on this pass.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Call the enemy controller through a bank-$00 word table.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save current integer X in the slot.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save current integer Y.
00:D21B  16   8   SEP #$20          ; Narrow A. X already holds byte indexes from the scheduler.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 of the draw flag.
00:D221   8   8   LDA $0A           ; Read the actor ID.
00:D223   8   8   ASL A             ; Each directory word occupies two bytes.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; ID $24 selects $FB8E + $48. Each trampoline below returns to the scan.
```

### 00:FD03

Carrier veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FD03   8   8   JSL $02BCBD       ; ID $21 enters the Sky Farmer controller.
00:FD07   8   8   RTS
```

### 00:FD12

Seed veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FD12   8   8   JSL $02C024       ; ID $24 enters the capsule controller.
00:FD16   8   8   RTS
```

### 00:FD1D

Rain hatchling veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FD1D   8   8   JSL $02C161       ; ID $27 enters Rightod.
00:FD21   8   8   RTS
```

### 00:FD22

Other hatchling veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FD22   8   8   JSL $02C665       ; ID $28 enters Sabottein.
00:FD26   8   8   RTS
```

### 02:BCBD

Carrier main state dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
02:BCBD   8   8   LDX $01           ; Load the even routine byte.
02:BCBF   8   8   JMP ($BCC2,X)     ; The first entry tests weather before any child allocation.
```

### 02:BCCA

A weather gate precedes the carrier and its child.

```asm
; Source    M   X   Instruction       Interpretation
02:BCCA   8   8   LDA $1F53
02:BCCD   8   8   CMP #$02          ; Compare applied weather against two.
02:BCCF   8   8   BNE $02:BCD5      ; Only unequal values continue to initialization.
02:BCD1   8   8   JML $00DB4B       ; Tail-call the placement rearm and release helper. No seed attempt occurs.
```

### 02:BCD5

Carrier setup requires a separate rotor allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:BCD5   8   8   JSL $00DA22       ; Initialize the parent. $00:DA4E returns with byte A.
02:BCD9   8   8   LDA $11
02:BCDB   8   8   STA $33           ; Save the initial flags for the carrier.
02:BCDD   8   8   LDA #$04
02:BCDF   8   8   STA $27           ; Set parent health.
02:BCE1   8   8   STA $3F           ; Mirror parent health.
02:BCE3   8   8   LDA #$02
02:BCE5   8   8   STA $26           ; Set parent contact damage.
02:BCE7   8   8   LDA #$02
02:BCE9   8   8   STA $28           ; Set the parent resistance row.
02:BCEB   8   8   LDA #$04
02:BCED   8   8   STA $12           ; Set the parent attribute byte.
02:BCEF   8   8   STA $2F           ; Apply the parent probe override.
02:BCF1   8   8   JSL $00DA97       ; Try the 32-byte effect pool first. The allocator returns a 16-bit X.
```

### 02:BCF5

A missing rotor blocks the seed request.

```asm
; Source    M   X   Instruction       Interpretation
02:BCF5   8  16   BEQ $02:BCFA      ; Z set means the allocator found a record.
02:BCF7   8  16   JMP $BDA4         ; On exhaustion request parent retirement through $BDA4.
```

### 02:BCFA

One optional seed reservation after successful rotor allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:BCFA   8  16   STX $34           ; Retain the rotor address.
02:BCFC   8  16   LDA #$1E
02:BCFE   8  16   STA $000A,X       ; Set rotor ID $1E.
02:BD01   8  16   JSR $BF4A         ; Mark that record active and copy shared metadata.
02:BD04   8  16   STZ $3A           ; Start with no attached seed.
02:BD06   8  16   JSL $00DAE5       ; Find a free 64-byte enemy record independently of the rotor.
02:BD0A   8  16   BNE $02:BD25      ; Failure skips the capsule but keeps the carrier setup.
02:BD0C   8  16   STX $36           ; Save the seed slot as a word.
02:BD0E   8  16   INC $3A           ; Set the attachment latch.
02:BD10   8  16   LDA #$24
02:BD12   8  16   STA $000A,X       ; Assign ID $24.
02:BD15   8  16   STZ $000B,X       ; Default the new subtype to zero.
02:BD18   8  16   LDA $1F53
02:BD1B   8  16   CMP #$03
02:BD1D   8  16   BEQ $02:BD22      ; Applied weather three keeps zero.
02:BD1F   8  16   INC $000B,X       ; All other admitted settings increment the subtype to one.
02:BD22   8  16   JSR $BF4A         ; Activate and copy metadata. This helper writes no coordinates.
02:BD25   8  16   LDX #$012C        ; X is still wide. The following immediate is a 300-count word.
02:BD28   8  16   STX $38           ; Store the parent patrol countdown.
02:BD2A   8  16   SEP #$10          ; Return indexes to byte width.
02:BD2C   8   8   STZ $02           ; Reset the parent flight phase.
02:BD2E   8   8   STZ $03           ; Reset its entry latch.
02:BD30   8   8   RTL
```

### 02:BF4A

Initialize a linked record at the address in X.

```asm
; Source    M   X   Instruction       Interpretation
02:BF4A   8  16   INC $0000,X       ; Increment the free record's activity byte.
02:BF4D   8  16   LDA $18
02:BF4F   8  16   STA $0018,X       ; Copy parent +$18.
02:BF52   8  16   LDA $16
02:BF54   8  16   STA $0016,X       ; Copy the selector family at +$16.
02:BF57   8  16   LDA $11
02:BF59   8  16   STA $0011,X       ; Copy flags including facing.
02:BF5C   8  16   RTS
```

### 02:BD31

Check the link before running the carrier phase.

```asm
; Source    M   X   Instruction       Interpretation
02:BD31   8   8   JSL $00D813       ; Check the carrier against the camera.
02:BD35   8   8   BCS $02:BDA4      ; Outside the window select parent retirement.
02:BD37   8   8   LDA $33
02:BD39   8   8   TSB $11           ; Merge the saved flags.
02:BD3B   8   8   JSR $BFC0         ; Check slot activity and actor ID.
```

### 02:BFC0

Carrier validates the handle by slot activity and ID.

```asm
; Source    M   X   Instruction       Interpretation
02:BFC0   8   8   LDA $3A
02:BFC2   8   8   BEQ $02:BFD8      ; Skip the check without an attachment.
02:BFC4   8   8   REP #$10
02:BFC6   8  16   LDX $36           ; Load the full linked slot address.
02:BFC8   8  16   LDA $0000,X
02:BFCB   8  16   BEQ $02:BFD4      ; An empty slot drops the link.
02:BFCD   8  16   LDA $000A,X
02:BFD0   8  16   CMP #$24
02:BFD2   8  16   BEQ $02:BFD6      ; Keep it only for ID $24. This check has no generation comparison.
02:BFD4   8  16   STZ $3A           ; Clear the attachment latch.
02:BFD6   8  16   SEP #$10          ; Return byte indexes.
02:BFD8   8   8   RTS
```

### 02:BD4A

Run the flight phase before updating the seed anchor.

```asm
; Source    M   X   Instruction       Interpretation
02:BD4A   8   8   LDX $02
02:BD4C   8   8   JSR ($BDAB,X)     ; Phase two can detach the seed before either coordinate store.
02:BD4F   8   8   JSL $08D752       ; Run carrier contact handling.
02:BD53   8   8   JSL $08D79A       ; Run the carrier weapon check.
02:BD57   8   8   BEQ $02:BD5F      ; Zero continues to attachment.
02:BD59   8   8   BMI $02:BD97      ; A negative result releases through $BD97.
02:BD5B   8   8   LDA #$0E
02:BD5D   8   8   TRB $11           ; Clear the selected flag bits on other nonzero results.
02:BD5F   8   8   LDA $3A           ; Read the latch after the phase call.
02:BD61   8   8   REP #$30          ; Widen A and indexes without modifying the prior Z flag.
02:BD63  16  16   BEQ $02:BD7E      ; A released seed skips both position writes.
02:BD65  16  16   LDX $36           ; Use the 16-bit linked address.
02:BD67  16  16   LDA $05
02:BD69  16  16   STA $0005,X       ; Copy integer X only.
02:BD6C  16  16   LDA $0F
02:BD6E  16  16   AND #$000F        ; Use the low flag nibble as a byte offset.
02:BD71  16  16   TAY
02:BD72  16  16   LDA $C922,Y       ; Read the carrier's attachment offsets in data bank $06.
02:BD75  16  16   AND #$00FF        ; Consume only the low byte of the word read.
02:BD78  16  16   CLC
02:BD79  16  16   ADC $08           ; Add this unsigned offset to parent integer Y.
02:BD7B  16  16   STA $0008,X       ; Copy the resulting integer Y without replacing the slot fraction.
```

### 02:BE18

On the drop phase the end marker has priority.

```asm
; Source    M   X   Instruction       Interpretation
02:BE18   8   8   JSL $08C673       ; Advance the carrier script.
02:BE1C   8   8   LDA $0F
02:BE1E   8   8   BPL $02:BE27      ; Bit 7 clear allows the release test.
02:BE20   8   8   LDA #$06
02:BE22   8   8   STA $02           ; Bit 7 set selects phase six before looking at bit 6.
02:BE24   8   8   STZ $03           ; Reset the carrier entry latch.
02:BE26   8   8   RTS
```

### 02:BE27

Release marker on a continuing drop.

```asm
; Source    M   X   Instruction       Interpretation
02:BE27   8   8   BIT #$40
02:BE29   8   8   BEQ $02:BE26      ; Without flag $40 return directly.
02:BE2B   8   8   JMP $BFAB         ; Tail-jump to the shared detach routine.
```

### 02:BD97

Alternate detach on a negative carrier hit result.

```asm
; Source    M   X   Instruction       Interpretation
02:BD97   8   8   JSR $BFAB         ; Call the same detach routine before the parent failure sequence.
```

### 02:BFAB

Detach without changing any seed coordinate or main routine.

```asm
; Source    M   X   Instruction       Interpretation
02:BFAB   8   8   LDA $3A
02:BFAD   8   8   BEQ $02:BFBF      ; No attached record means no write.
02:BFAF   8   8   REP #$10          ; Use 16-bit indexes for the child pointer.
02:BFB1   8  16   LDX $36
02:BFB3   8  16   LDA #$02
02:BFB5   8  16   STA $0002,X       ; Set the seed phase to two.
02:BFB8   8  16   STZ $0003,X       ; Clear the release step so falling starts by reloading speed.
02:BFBB   8  16   SEP #$10          ; Narrow indexes again.
02:BFBD   8   8   STZ $3A           ; Clear the carrier latch before its anchor pass.
02:BFBF   8   8   RTS
```

### 02:C024

WeatherSeed main dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
02:C024   8   8   LDX $01           ; Read the even main routine byte.
02:C026   8   8   JMP ($C029,X)     ; Three bank-$02 words select initialization, activity or cleanup.
```

### 02:C02F

Set combat fields, the fixed selector and the terrain descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:C02F   8   8   LDA #$03
02:C031   8   8   STA $28           ; Select resistance row three.
02:C033   8   8   STZ $30           ; Clear the contact inhibit.
02:C035   8   8   LDA $11
02:C037   8   8   STA $33           ; Save the inherited flags.
02:C039   8   8   LDA #$03
02:C03B   8   8   STA $27           ; Set three HP.
02:C03D   8   8   LDA #$01
02:C03F   8   8   STA $26           ; Set one contact damage.
02:C041   8   8   LDA #$04
02:C043   8   8   STA $12           ; Set +$12 to four.
02:C045   8   8   STA $2F           ; Set the nonzero collision override that suppresses floor lookahead.
02:C047   8   8   LDA $0B
02:C049   8   8   CLC
02:C04A   8   8   ADC #$08          ; Add eight to the saved subtype, selecting eight or nine.
02:C04C   8   8   JSL $08C690       ; Select once. The active seed loop does not call the animation advance service.
02:C050   8   8   REP #$20          ; Widen A for the descriptor word.
02:C052  16   8   LDA #$C9E6
02:C055  16   8   STA $20           ; Bind DB:$C9E6. Half-extents are 7 for damage and 1 by 9 for terrain.
02:C057  16   8   SEP #$20
02:C059   8   8   LDA #$02
02:C05B   8   8   STA $01           ; Set main routine two.
02:C05D   8   8   STZ $02           ; Start in the held phase.
02:C05F   8   8   STZ $03           ; Clear the step. The falling code never increments it.
02:C061   8   8   RTL
```

### 02:C062

Active processing still reaches contacts after an impact sets routine four.

```asm
; Source    M   X   Instruction       Interpretation
02:C062   8   8   JSL $00D813       ; Check integer camera bounds before either phase.
02:C066   8   8   BCS $02:C089      ; Carry set skips movement and requests cleanup.
02:C068   8   8   LDA $33
02:C06A   8   8   TSB $11           ; Merge saved flags.
02:C06C   8   8   LDX $02           ; Load the held or falling offset.
02:C06E   8   8   JSR ($C08E,X)     ; Call the local phase handler. Even after a hatch it returns to $C071.
02:C071   8   8   JSL $08D752       ; Run the contact service.
02:C075   8   8   JSL $08D79A       ; Run the weapon check.
02:C079   8   8   BEQ $02:C081      ; Zero reaches the common draw tail.
02:C07B   8   8   BMI $02:C085      ; A negative return selects the additional failure effect.
02:C07D   8   8   LDA #$0E
02:C07F   8   8   TRB $11           ; A positive result clears bits 1 through 3.
02:C081   8   8   JML $00D859       ; Tail-call the draw service. No new main-state dispatch occurs here.
```

### 02:C085

Negative weapon result or camera rejection.

```asm
; Source    M   X   Instruction       Interpretation
02:C085   8   8   JSL $08E0F0       ; Request the same effect used on denied hatches.
02:C089   8   8   LDA #$04          ; Camera rejection joins here without the effect.
02:C08B   8   8   STA $01           ; Set main routine four and leave actual slot clearing to its next dispatch.
02:C08D   8   8   RTL
```

### 02:C092

Held seed phase.

```asm
; Source    M   X   Instruction       Interpretation
02:C092   8   8   RTS               ; Return to the common contact checks without integrating motion.
```

### 02:C093

Released seed reloads speed, checks the floor and attempts debris before reserving a hatchling.

```asm
; Source    M   X   Instruction       Interpretation
02:C093   8   8   LDA $03
02:C095   8   8   BNE $02:C0A8      ; Only a nonzero step skips the reload. The reviewed release path writes zero.
02:C097   8   8   REP #$20
02:C099  16   8   STZ $1A           ; Reset both bytes of X speed.
02:C09B  16   8   LDA #$FC00
02:C09E  16   8   STA $1C           ; Set upward-positive Y speed to -$0400, or four pixels downward.
02:C0A0  16   8   SEP #$20
02:C0A2   8   8   STZ $1F           ; Clear the adjacent high byte.
02:C0A4   8   8   LDA #$40
02:C0A6   8   8   STA $1E           ; Use gravity $40 in units of 1/256 pixel per update.
02:C0A8   8   8   JSL $00D98D       ; Subtract gravity and integrate, producing a repeated downward step of $0440.
02:C0AC   8   8   JSL $08CD5E       ; Resolve native terrain with the seed descriptor.
02:C0B0   8   8   LDA $2B
02:C0B2   8   8   BIT #$04          ; Test bit 2 of the contact result.
02:C0B4   8   8   BEQ $02:C10B      ; Without a floor, return to $C071 without reserving a child.
02:C0B6   8   8   LDA #$2C
02:C0B8   8   8   JSL $00851E       ; Request impact feedback before checking either pool.
02:C0BC   8   8   LDA $0B
02:C0BE   8   8   CLC
02:C0BF   8   8   ADC #$42          ; First effect argument is $42 or $43.
02:C0C1   8   8   JSL $02C125       ; Attempt the subtype-specific effect.
02:C0C5   8   8   LDA #$41
02:C0C7   8   8   JSL $02C125       ; First common effect request, argument $41.
02:C0CB   8   8   LDA #$41
02:C0CD   8   8   JSL $02C125       ; Second common request. A prior allocation miss does not abort the sequence.
02:C0D1   8   8   LDA #$41
02:C0D3   8   8   JSL $02C125       ; Third common request.
02:C0D7   8   8   LDA #$41
02:C0D9   8   8   JSL $02C125       ; Fourth common request. Five attempts precede the quota check.
02:C0DD   8   8   LDA $1F5D
02:C0E0   8   8   CMP #$04          ; Compare the shared count to four as a byte.
02:C0E2   8   8   BEQ $02:C111      ; Equality alone rejects the hatch without changing the count.
02:C0E4   8   8   INC A
02:C0E5   8   8   STA $1F5D         ; Reserve one count before trying the enemy pool.
02:C0E8   8   8   JSL $00DAE5       ; Find a free 64-byte enemy slot. A returns narrow and X wide.
```

### 02:C0EC

A successful hatch populates only selected fields of the free enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
02:C0EC   8  16   BNE $02:C10C      ; Failure branches to rollback before touching the returned X.
02:C0EE   8  16   INC $0000,X       ; Activate the reserved child byte.
02:C0F1   8  16   LDA $0B
02:C0F3   8  16   CLC
02:C0F4   8  16   ADC #$27          ; Add $27 to the saved seed subtype.
02:C0F6   8  16   STA $000A,X       ; Write $27 for Rightod or $28 for Sabottein.
02:C0F9   8  16   REP #$20          ; Use word A for integer coordinates.
02:C0FB  16  16   LDA $05
02:C0FD  16  16   STA $0005,X       ; Copy resolved integer X to the child, leaving its fraction intact.
02:C100  16  16   LDA $08
02:C102  16  16   STA $0008,X       ; Copy resolved integer Y, leaving its fraction intact.
02:C105  16  16   SEP #$30          ; Restore both widths to bytes.
02:C107   8   8   LDA #$04          ; Both denied paths jump here after the failure effect.
02:C109   8   8   STA $01           ; Select cleanup. This is a state write, not an immediate release.
```

### 02:C10B

Return to the active wrapper.

```asm
; Source    M   X   Instruction       Interpretation
02:C10B   8   8   RTS               ; Both a floor miss and a completed impact resume at $02:C071.
```

### 02:C10C

Enemy allocation failed after the counter increment.

```asm
; Source    M   X   Instruction       Interpretation
02:C10C   8  16   SEP #$10          ; Narrow indexes before entering the shared failure code.
02:C10E   8   8   DEC $1F5D         ; Undo precisely the reservation made at $C0E5.
```

### 02:C111

One fallback for a full quota or an exhausted enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
02:C111   8   8   JSL $08E0F0       ; Try the independent effect allocation even when the enemy scan failed.
02:C115   8   8   BRA $02:C107      ; Join the cleanup request regardless of effect success.
```

### 02:C117

WeatherSeed cleanup dispatcher entry.

```asm
; Source    M   X   Instruction       Interpretation
02:C117   8   8   JML $00DB5C       ; Jump directly to slot clear. This entry bypasses the placement-link clear at $00:DB4B.
```

### 00:DB5C

The seed's actual slot release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Use word stores.
00:DB5E  16   8   STZ $00           ; Clear activity and the main state, allowing a later allocation.
00:DB60  16   8   STZ $02           ; Clear phase and step.
00:DB62  16   8   STZ $0E           ; Clear the trailing status pair. Coordinate fractions are outside the cleared bytes.
00:DB64  16   8   SEP #$20          ; Return to byte A.
00:DB66   8   8   RTL
```

### 00:DAE5

First-free enemy probe. The carrier can enter with X already wide.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; Force both widths to 16 bits.
00:DAE7  16  16   LDX #$0D18        ; Begin at the first of fifteen records.
00:DAEA  16  16   LDA $0000,X       ; Require a zero word covering activity and the main routine.
00:DAED  16  16   BEQ $00:DAFF      ; A vacancy branches to the common success exit with X still pointing at it.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by $40 bytes.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Stop at $10D8 exclusive.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Return one with Z clear. X is past the last slot.
00:DAFE   8  16   RTL
```

### 00:DA97

Independent effect allocation used by the rotor, impact burst and fallback.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Force word registers at entry.
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X       ; Read the first word of each slot.
00:DA9F  16  16   BEQ $00:DAFF      ; Branch to the same successful return as the enemy scan.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by 32 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Scan through $1CF8 inclusive, forty slots total.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return one with Z clear if full.
00:DAB0   8  16   RTL
```

### 00:DAFF

Shared allocator success exit.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow A while preserving a 16-bit slot address in X.
00:DB01   8  16   RTL
```

### 02:C161

Check the rain hatchling's counter-release route.

```asm
; Source    M   X   Instruction       Interpretation
02:C161   8   8   LDX $01
02:C163   8   8   JMP ($C166,X)     ; Routine four selects the terminal entry at table offset four.
```

### 02:C58A

Rightod balances the counter on its terminal path.

```asm
; Source    M   X   Instruction       Interpretation
02:C58A   8   8   LDA $39
02:C58C   8   8   BEQ $02:C593      ; The local flag gates two extra clears. It does not gate the decrement.
02:C58E   8   8   STZ $39           ; Clear the local flag.
02:C590   8   8   STZ $1F60         ; Clear the associated global byte.
02:C593   8   8   DEC $1F5D         ; Release one count even when the preceding flag was zero.
02:C596   8   8   JML $00DB5C       ; Clear the enemy slot after releasing the count.
```

### 02:C665

Check the alternate hatchling's counter-release route.

```asm
; Source    M   X   Instruction       Interpretation
02:C665   8   8   LDX $01
02:C667   8   8   JMP ($C66A,X)     ; Routine four selects the word at $02:C66E.
```

### 02:C848

Sabottein uses the same counter and ordering.

```asm
; Source    M   X   Instruction       Interpretation
02:C848   8   8   DEC $1F5D         ; Decrement the same byte as Rightod.
02:C84B   8   8   JML $00DB5C       ; Release the slot after the decrement.
```

### 02:C125

Each of the five calls stages a parameter and requests an effect independently.

```asm
; Source    M   X   Instruction       Interpretation
02:C125   8   8   STA $0000         ; Save the caller's effect argument.
02:C128   8   8   LDA #$2B
02:C12A   8   8   STA $0001         ; Stage actor ID $2B.
02:C12D   8   8   JSL $00DA97       ; Scan the 40-slot effect pool. X returns wide.
```

### 02:C131

Only a successful effect allocation advances the random state.

```asm
; Source    M   X   Instruction       Interpretation
02:C131   8  16   BNE $02:C15E      ; On failure skip all slot writes and the random call.
02:C133   8  16   INC $0000,X       ; Activate the free record.
02:C136   8  16   LDA $0001
02:C139   8  16   STA $000A,X       ; Write ID $2B.
02:C13C   8  16   LDA $0000
02:C13F   8  16   ORA #$80          ; Set parameter bit 7, giving $C2 or $C3 first and $C1 thereafter.
02:C141   8  16   STA $000B,X       ; Store the encoded parameter.
02:C144   8  16   JSL $08CB42       ; Consume one random draw while preserving the word-sized X address.
02:C148   8  16   AND #$40          ; Keep only bit 6.
02:C14A   8  16   EOR $11           ; XOR that bit with the seed flags.
02:C14C   8  16   STA $0011,X       ; Copy the resulting flags to the effect.
02:C14F   8  16   REP #$20          ; Widen A for word writes.
02:C151  16  16   STZ $000C,X       ; Clear the effect's placement link.
02:C154  16  16   LDA $05
02:C156  16  16   STA $0005,X       ; Copy integer impact X.
02:C159  16  16   LDA $08
02:C15B  16  16   STA $0008,X       ; Copy integer impact Y.
```

### 02:C15E

Return from one debris request.

```asm
; Source    M   X   Instruction       Interpretation
02:C15E  16  16   SEP #$30          ; Both widths become eight. The failure branch reaches the same SEP with byte A.
02:C160   8   8   RTL
```

### 08:CB42

Random-byte update as called by the linked effect helper.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8  16   PHP               ; Preserve the caller's widths.
08:CB43   8  16   REP #$20          ; Widen A while leaving the slot index untouched.
08:CB45  16  16   LDA $09D6
08:CB48  16  16   ASL A             ; Double the state modulo 65536.
08:CB49  16  16   CLC
08:CB4A  16  16   ADC $09D6         ; Add the original word after clearing carry, producing three times the old state modulo 65536.
08:CB4D  16  16   XBA               ; Move the product's high byte to the low half of A.
08:CB4E  16  16   SEP #$20
08:CB50   8  16   STA $09D7         ; Store that byte as the next state high byte.
08:CB53   8  16   CLC
08:CB54   8  16   ADC $09D6         ; Add the previous low byte with carry cleared.
08:CB57   8  16   STA $09D6         ; The result modulo 256 is both the new low byte and the returned draw.
08:CB5A   8  16   PLP               ; Restore byte A and wide indexes for this caller.
```

### 08:CB5B

Resume effect initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B   8  16   RTL               ; Return with X still pointing at the reserved effect slot.
```

### 08:E0F0

Stage the additional effect used after a denied hatch or negative weapon return.

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP               ; Preserve status for the common continuation.
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Request feedback before the independent effect allocation.
08:E0F7   8   8   REP #$20
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Save integer X.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002         ; Save integer Y.
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; Store $08 and $05 as adjacent parameter bytes.
08:E109  16   8   BRA $08:E0BF      ; Continue through the common effect allocator.
```

### 08:E0BF

Select the same effect pool after the five debris requests.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF  16   8   REP #$10          ; Use word indexes for the slot address.
08:E0C1  16  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; Another allocation attempt cannot reclaim any earlier successful debris slot.
```

### 08:E0C7

If capacity remains, initialize one fallback effect.

```asm
; Source    M   X   Instruction       Interpretation
08:E0C7   8  16   BNE $08:E0EE      ; Pool full skips directly to PLP with byte A.
08:E0C9   8  16   INC $0000,X       ; Activate the record.
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; Use effect ID two.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Copy scratch $04 to effect +$16.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Copy scratch $05 to effect +$0B.
08:E0DD   8  16   STZ $0018,X       ; Clear +$18.
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Copy saved integer X.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Copy saved integer Y.
08:E0EE  16  16   PLP               ; Restore the saved status, including the original index width.
```

### 08:E0EF

Return after either fallback outcome.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF   8   8   RTL               ; The denied hatch resumes at $02:C115 with byte registers.
```

## Sources

- `docs/enemies/native/review/X2-WeatherSeed.md`
- `docs/enemies/native/review/X2-SkyFarmer.md`
- `docs/enemies/native/review/X2-Rightod.md`
- `docs/enemies/native/review/X2-Sabottein.md`
- `XSharp.Enemies.X2/Enemies/Functional/WeatherSeed.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SkyFarmer.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Gameplay.X2/X2WeatherSelection.cs`
- `XSharp.Tests/X2WeatherSeedReviewTests.cs`
- `XSharp.Tests/X2EnemySlotPoolTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`

## Open questions

- SkyFarmer.OnSpawn immediately requests a child at integer origin plus 16 pixels in Y. The native allocation helper writes flags and identity, and a later carrier update writes the held coordinates. The managed Rainy input does not express the native weather-2 rejection here. Applied weather selection and actual spawn timing require a trace.
- WeatherSeed.UpdateController counts living or spawning children that are not marked for removal and tests count < 4. Native code tests equality to four, reserves before the pool call and decrements at each child's cleanup. Behavior for a count above four is a static distinction, with no proof that the native count reaches it.
- The managed impact branch has no corresponding five debris requests, random draws or fallback effect. ContentEnemy.SpawnChild also has separate entity and local child limits. X2ActorDispatcher provides camera admission, which alone does not establish slot reuse for these dynamically spawned children.
- Only the normal enemy scan and the relevant carrier and hatchling branches are included. The restricted scan, later effect logic, special tile responses and exact weapon reaction result codes remain open. No emulator session or full-scene equivalence is claimed.
