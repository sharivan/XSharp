# X2 — Morph Moth transformation and actor slot handoff

Static X2 USA analysis. Cocoon event $3B changes to major state $04 and indexes a six-word substate table by even byte offset. The landing thread, both shell fragments and event $4B use three different first-free searches. Each tests a two-byte header, returns X at the first zero word and leaves Z set. On exhaustion Z is clear and X equals the exclusive upper bound. None of these four requests checks the result before touching the returned index. This distinguishes normal allocation from the untested full-pool case. The handoff transfers integer position words and current HP, then clears selected words of the old actor. XSharp models both lifetimes with one controller and explicitly clears position fractions. The native copy alone does not prove initial values for those fractions. Entry widths are 8-bit A and X as indicated by byte comparisons and adjacent state writes. REP and SEP switch to word coordinates and 16-bit slot indices locally.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Cocoon direct page | +$01 | 1 | Major routine byte offset. Value $04 dispatches to the transformation routine. | `03:AA8D`, `03:AC08` |
| Cocoon direct page | +$02 | 1 | Even byte offset in the six-word transformation table. Values $00, $02, $04, $06, $08 and $0A select setup, fall, wait, ascent, roof and replacement respectively. | `03:AC0A`, `03:B036`, `03:B0AA`, `03:B107`, `03:B122`, `03:B169`, `03:B296` |
| Cocoon direct page | +$27 | 1 | Unsigned HP. Below 12 requests a change, setup enforces the floor and the handoff reads the current value. | `03:ABB4`, `03:B05F`, `03:B063`, `03:B2AF` |
| Cocoon direct page | +$3E | 2 | Unsigned scale word compared against $0A10 before the normal action path. | `03:ABBC`, `03:ABBE` |
| Cocoon direct page | +$2B | 1 | Contact bits. Bits 0 and 1 select the side response, bit 2 selects landing. Both tests run in one call. | `03:B0B5`, `03:B0B7`, `03:B0CB`, `03:B0CD` |
| Cocoon direct page | +$11 | 1 | Attribute byte. For the two fragments, clear bits 1 through 3 and alternate bit 6, starting with bit 6 clear. | `03:B239`, `03:B24C`, `03:B255` |
| Cocoon direct page | +$1A | 2 | Signed 8.8 horizontal speed. Zeroed for the lift and reused as the sign-alternating shell speed. | `03:B116`, `03:B22F`, `03:B267`, `03:B270` |
| Cocoon direct page | +$1C | 2 | Signed 8.8 upward velocity set to two pixels per motion call for the ascent. | `03:B114` |
| Cocoon direct page | +$34 | 1 | Countdown in scheduled calls. Predecrement gates lift termination, roof cadence and replacement. | `03:B11E`, `03:B125`, `03:B159`, `03:B16C`, `03:B173`, `03:B292`, `03:B299` |
| Cocoon direct page | +$36 | 1 | Reused as a byte offset in the link list, a roof pair index, then a two-pass loop counter. | `03:B11A`, `03:B13A`, `03:B14D`, `03:B14F`, `03:B155`, `03:B221`, `03:B235`, `03:B284` |
| Cocoon direct page | +$05 | 2 | Little-endian integer X. The handoff replaces only the low byte before copying the word. | `03:B0F6`, `03:B278`, `03:B2B9`, `03:B2C0` |
| Cocoon direct page | +$08 | 2 | Little-endian integer Y copied to all three kinds of child records. | `03:B0FB`, `03:B27D`, `03:B2C5` |
| Shared low RAM | $1F55 | 1 | Thread ready flag. Cleared after the thread request and polled for any nonzero value. | `03:B102`, `03:B10A` |
| Shared low RAM | $1F56 | 1 | Remaining link value tested for bit 7 before decrement. Value zero still permits one removal. | `03:B12D`, `03:B151` |
| WRAM link list | $7FBE00 + offset | 2 | Each little-endian word supplies an absolute low-RAM record offset. The byte index at +$36 advances by two per removal. | `03:B140`, `03:B144`, `03:B145`, `03:B148` |
| Slot at X | +$00 | 2 | Every search requires both bytes zero. Allocation increments the low byte and explicitly clears the major state byte at +$01. | `00:DA82`, `00:DA9C`, `00:DAEA`, `03:B0E3`, `03:B0EE`, `03:B23F`, `03:B25F`, `03:B2A4`, `03:B2B4` |
| Slot at X | +$02 | 2 | Two following state bytes are zeroed on every spawn. | `03:B0F3`, `03:B264`, `03:B2BD` |
| Slot at X | +$0A | 1 | Object type. The thread, shell fragment and adult receive $13, $37 and $4B respectively. | `03:B0E8`, `03:B244`, `03:B2A9` |
| Slot at X | +$0B | 1 | Variant zero for the thread and adult, $02 for each fragment. | `03:B0EB`, `03:B249`, `03:B2AC` |
| Slot at X | +$05 | 2 | Destination integer X. The preceding byte is not included in the copy. | `03:B0F8`, `03:B27A`, `03:B2C2` |
| Slot at X | +$08 | 2 | Destination integer Y. The preceding byte is not included in the copy. | `03:B0FD`, `03:B27F`, `03:B2C7` |
| Fragment slot at X | +$1A | 2 | Signed 8.8 horizontal velocity copied before negation, first -128 then +128 in raw units. | `03:B269`, `03:B270` |
| Adult slot at X | +$27 | 1 | HP byte copied directly from the cocoon, without a fresh refill in this transfer. | `03:B2B1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:AA96` | `2A B0` | `03` | `03:B02A` | `03:AA8F` | Third program-bank word at $AA92 + $04 for transformation. |
| `03:B051` | `5D B0` | `03` | `03:B05D` | `03:B038` | Program-bank word at $B051 + $00. Initialize the change. |
| `03:B053` | `AD B0` | `03` | `03:B0AD` | `03:B038` | Program-bank word at $B051 + $02. Fall and request a thread. |
| `03:B055` | `0A B1` | `03` | `03:B10A` | `03:B038` | Program-bank word at $B051 + $04. Wait for the thread. |
| `03:B057` | `25 B1` | `03` | `03:B125` | `03:B038` | Program-bank word at $B051 + $06. Ascend and remove links. |
| `03:B059` | `6C B1` | `03` | `03:B16C` | `03:B038` | Program-bank word at $B051 + $08. Open the roof and split on the last pair. |
| `03:B05B` | `99 B2` | `03` | `03:B299` | `03:B038` | Program-bank word at $B051 + $0A. Wait for the adult handoff. |
| `03:B0E0` | `7D DA 00` | encoded | `00:DA7D` | `03:B0DF` | Search 16 thread-sized records at stride $30. |
| `03:B15E` | `DF E2 08` | encoded | `08:E2DF` | `03:B15D` | Compare the current stage with $0C. |
| `03:B23C` | `97 DA 00` | encoded | `00:DA97` | `03:B23B` | Search 40 small records at stride $20 once per fragment. |
| `03:B2A1` | `E5 DA 00` | encoded | `00:DAE5` | `03:B2A0` | Search 15 actor records at stride $40. |
| `03:B2CD` | `5C DB 00` | encoded | `00:DB5C` | `03:B2CC` | Clear the retiring record on the current direct page. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:AA8D

Select the major routine for event $3B.

```asm
; Source    M   X   Instruction       Interpretation
03:AA8D   8   8   LDX $01           ; Byte +$01 selects a word at offsets $00, $02 or $04.
03:AA8F   8   8   JMP ($AA92,X)     ; JMP uses the program bank. The third entry leads to the transformation dispatcher.
```

### 03:ABB4

Check transformation thresholds before the normal attack path.

```asm
; Source    M   X   Instruction       Interpretation
03:ABB4   8   8   LDA $27
03:ABB6   8   8   CMP #$0C          ; Compare unsigned HP with 12.
03:ABB8   8   8   BCC $03:ABEE      ; Below 12 goes straight to the change request.
03:ABBA   8   8   REP #$20
03:ABBC  16   8   LDA $3E
03:ABBE  16   8   CMP #$0A10        ; Compare the whole scale word against $0A10.
03:ABC1  16   8   SEP #$20
03:ABC3   8   8   BCC $03:ABEE      ; SEP changed the accumulator width without disturbing carry. Equality on both checks permits the normal action path.
```

### 03:ABEE

Request the change and conditionally clear a linked record.

```asm
; Source    M   X   Instruction       Interpretation
03:ABEE   8   8   STZ $28           ; Clear the actor byte at +$28 before invoking the local helper.
03:ABF0   8   8   JSR $B463         ; Call the shared local routine. Its effects are outside this excerpt.
03:ABF3   8   8   LDA $02
03:ABF5   8   8   CMP #$04
03:ABF7   8   8   BNE $03:AC06      ; Only previous action $04 enters the linked-record cleanup.
03:ABF9   8   8   REP #$30
03:ABFB  16  16   LDX $1F5C         ; Read a 16-bit slot offset from $1F5C.
03:ABFE  16  16   STZ $0000,X       ; Clear the first two words of the selected record.
03:AC01  16  16   STZ $0002,X
03:AC04  16  16   SEP #$30
03:AC06   8   8   LDA #$04
03:AC08   8   8   STA $01           ; Enter major state $04.
03:AC0A   8   8   STZ $02           ; Start the new substate at zero and clear the next byte.
03:AC0C   8   8   STZ $03
03:AC0E   8   8   RTL               ; Return to the caller. The substate dispatcher runs on a subsequent call.
```

### 03:B02A

Call the change substate and continue with the common postlude.

```asm
; Source    M   X   Instruction       Interpretation
03:B02A   8   8   LDA $33
03:B02C   8   8   TSB $11           ; Set the bits specified by +$33 in +$11.
03:B02E   8   8   JSL $08D79A       ; Call the first shared actor service.
03:B032   8   8   JSL $08D752       ; Call the second shared actor service before reading +$02.
03:B036   8   8   LDX $02           ; Use the byte as an offset. There is no scaling or bounds check here.
03:B038   8   8   JSR ($B051,X)     ; Six program-bank addresses follow the postlude. JSR returns to $03:B03B even from the replacement routine.
03:B03B   8   8   LDA $09CC
03:B03E   8   8   BIT #$01
03:B040   8   8   BEQ $03:B046      ; Skip the mask clear on even values of $09CC.
03:B042   8   8   LDA #$0E
03:B044   8   8   TRB $11           ; Clear bits 1 through 3 of +$11 on odd values.
03:B046   8   8   JSR $B364         ; Run the local cocoon graphics helper.
03:B049   8   8   JSL $08C673       ; Advance the animation service regardless of which substate returned.
03:B04D   8   8   JML $00D859       ; Tail jump to the common actor routine.
```

### 03:B05D

Apply the transformation HP floor and request the base selector.

```asm
; Source    M   X   Instruction       Interpretation
03:B05D   8   8   LDA #$0C
03:B05F   8   8   CMP $27           ; Compare 12 against current HP, in that order.
03:B061   8   8   BCC $03:B065      ; If HP exceeds 12, preserve the higher value.
03:B063   8   8   STA $27           ; Store 12 for HP in the range 0 through 12.
03:B065   8   8   LDA $33
03:B067   8   8   TSB $11           ; Merge +$33 into the attribute byte.
03:B069   8   8   LDA #$00
03:B06B   8   8   JSL $08C690       ; Select script zero. Release-vector setup follows outside this block.
```

### 03:B0A8

Finish release setup by scheduling the fall.

```asm
; Source    M   X   Instruction       Interpretation
03:B0A8   8   8   LDA #$02
03:B0AA   8   8   STA $02           ; Next substate is $02.
03:B0AC   8   8   RTS
```

### 03:B0AD

Resolve the fall and request a thread only after floor contact.

```asm
; Source    M   X   Instruction       Interpretation
03:B0AD   8   8   JSL $00D919       ; Run the motion routine before the contact service.
03:B0B1   8   8   JSL $08CD5E       ; Resolve contact and use the new bits at +$2B.
03:B0B5   8   8   LDA $2B
03:B0B7   8   8   BIT #$03
03:B0B9   8   8   BEQ $03:B0CB      ; Without a side hit skip the horizontal response. The floor test still runs.
03:B0BB   8   8   LDA #$10
03:B0BD   8   8   JSL $08DF87       ; Request the horizontal response with argument $10.
03:B0C1   8   8   LDA #$22
03:B0C3   8   8   JSL $00851E       ; Issue cue $22 for side contact.
03:B0C7   8   8   STZ $1A           ; Clear both bytes of horizontal velocity.
03:B0C9   8   8   STZ $1B
03:B0CB   8   8   LDA $2B
03:B0CD   8   8   BIT #$04
03:B0CF   8   8   BEQ $03:B109      ; Return unless bit 2 indicates landing.
03:B0D1   8   8   LDA #$10
03:B0D3   8   8   JSL $08DFA9       ; Request the vertical response with argument $10.
03:B0D7   8   8   LDA #$22
03:B0D9   8   8   JSL $00851E       ; The floor path also issues cue $22, independently of side contact.
03:B0DD   8   8   REP #$10
03:B0DF   8  16   JSL $00DA7D       ; Ask for a $30-byte slot. The following INC is unconditional.
03:B0E3   8  16   INC $0000,X       ; Increment the low header byte at X immediately, including on a nonzero search result.
03:B0E6   8  16   LDA #$13
03:B0E8   8  16   STA $000A,X       ; Write type $13, variant zero.
03:B0EB   8  16   STZ $000B,X
03:B0EE   8  16   STZ $0001,X       ; Clear major state as a byte and the next two state bytes as a word.
03:B0F1   8  16   REP #$20
03:B0F3  16  16   STZ $0002,X
03:B0F6  16  16   LDA $05
03:B0F8  16  16   STA $0005,X       ; Copy the integer X word from the cocoon.
03:B0FB  16  16   LDA $08
03:B0FD  16  16   STA $0008,X       ; Copy the integer Y word from the cocoon.
03:B100  16  16   SEP #$30
03:B102   8   8   STZ $1F55         ; Clear the thread-ready byte before entering the wait state.
03:B105   8   8   LDA #$04
03:B107   8   8   STA $02           ; Switch to substate $04.
03:B109   8   8   RTS
```

### 03:B10A

Initialize ascent after the thread service signals readiness.

```asm
; Source    M   X   Instruction       Interpretation
03:B10A   8   8   LDA $1F55
03:B10D   8   8   BEQ $03:B124      ; A zero signal leaves the cocoon waiting.
03:B10F   8   8   REP #$20
03:B111  16   8   LDA #$0200
03:B114  16   8   STA $1C           ; Set upward velocity to $0200 and horizontal velocity to zero.
03:B116  16   8   STZ $1A
03:B118  16   8   SEP #$20
03:B11A   8   8   STZ $36           ; Reset the link table byte offset.
03:B11C   8   8   LDA #$80
03:B11E   8   8   STA $34           ; Start the $80 countdown.
03:B120   8   8   LDA #$06
03:B122   8   8   STA $02           ; Schedule substate $06.
03:B124   8   8   RTS
```

### 03:B125

Move and conditionally remove links on the ascent.

```asm
; Source    M   X   Instruction       Interpretation
03:B125   8   8   DEC $34
03:B127   8   8   BEQ $03:B155      ; The zero case skips motion, giving 127 motion calls from the $80 countdown.
03:B129   8   8   JSL $00D9AF       ; Apply the current velocity.
03:B12D   8   8   LDA $1F56
03:B130   8   8   BMI $03:B154      ; Bit 7 of the remaining link value suppresses further removals.
03:B132   8   8   LDA $34
03:B134   8   8   AND #$03
03:B136   8   8   BNE $03:B154      ; Only nonzero countdown values divisible by four can remove a link.
03:B138   8   8   REP #$30
03:B13A  16  16   LDA $36
03:B13C  16  16   AND #$00FF        ; Isolate the byte offset even though the accumulator is now 16 bits.
03:B13F  16  16   TAX
03:B140  16  16   LDA $7FBE00,X     ; Fetch a little-endian slot offset from long address $7F:BE00 plus the even index.
03:B144  16  16   TAX
03:B145  16  16   STZ $0000,X       ; Clear the first two words of the indexed record.
03:B148  16  16   STZ $0002,X
03:B14B  16  16   SEP #$30
03:B14D   8   8   INC $36           ; Advance by two bytes for the next word.
03:B14F   8   8   INC $36
03:B151   8   8   DEC $1F56         ; Zero is eligible for one removal and then wraps to $FF, inhibiting the next removal.
03:B154   8   8   RTS
```

### 03:B155

Set the first roof delay and choose the stage-specific offset.

```asm
; Source    M   X   Instruction       Interpretation
03:B155   8   8   STZ $36           ; Repurpose the link byte offset as a pair counter.
03:B157   8   8   LDA #$01
03:B159   8   8   STA $34           ; First pair is due after one call to substate $08.
03:B15B   8   8   STZ $1F           ; Default to table offset zero.
03:B15D   8   8   JSL $08E2DF       ; Compare the stage byte to decimal 12.
03:B161   8   8   BNE $03:B167      ; Nonmatching stages retain the zero offset.
03:B163   8   8   LDA #$08
03:B165   8   8   STA $1F           ; Stage 12 selects offset eight.
03:B167   8   8   LDA #$08
03:B169   8   8   STA $02           ; Schedule roof processing.
03:B16B   8   8   RTS
```

### 08:E2DF

Return Z set only for stage $0C.

```asm
; Source    M   X   Instruction       Interpretation
08:E2DF   8   8   LDA $1FAD
08:E2E2   8   8   CMP #$0C          ; Compare the stage at $1FAD as a byte. RTL preserves the comparison flags.
08:E2E4   8   8   RTL
```

### 03:B16C

Gate the roof writer by the remaining delay.

```asm
; Source    M   X   Instruction       Interpretation
03:B16C   8   8   DEC $34
03:B16E   8   8   BEQ $03:B171      ; Zero after decrement enters the paired roof writes. Otherwise return.
03:B170   8   8   RTS
```

### 03:B171

Reload the interval for later roof pairs.

```asm
; Source    M   X   Instruction       Interpretation
03:B171   8   8   LDA #$04
03:B173   8   8   STA $34           ; Reload four for later pairs. The command writer is omitted.
```

### 03:B218

Check whether the last pair should trigger splitting now.

```asm
; Source    M   X   Instruction       Interpretation
03:B218   8   8   LDA #$23
03:B21A   8   8   JSL $00851E       ; Issue cue $23 after both writes.
03:B21E   8   8   LDA $36
03:B220   8   8   INC A
03:B221   8   8   STA $36           ; Store the incremented pair count.
03:B223   8   8   CMP #$08
03:B225   8   8   BCS $03:B228      ; A count of eight or more branches directly to splitting in this call.
03:B227   8   8   RTS
```

### 03:B228

Initialize two shell fragments and start the replacement delay.

```asm
; Source    M   X   Instruction       Interpretation
03:B228   8   8   REP #$10
03:B22A   8  16   REP #$20
03:B22C  16  16   LDA #$FF80
03:B22F  16  16   STA $1A           ; Seed the first fragment speed at -$0080 in signed 8.8 units.
03:B231  16  16   SEP #$20
03:B233   8  16   LDA #$02
03:B235   8  16   STA $36           ; Use the pair counter as a two-pass loop count.
03:B237   8  16   LDA #$40
03:B239   8  16   TRB $11           ; Clear the orientation bit for the first fragment.
03:B23B   8  16   JSL $00DA97       ; Search the $20-byte pool independently on each pass. The caller never branches on Z.
03:B23F   8  16   INC $0000,X       ; Activate via the returned index even when it is the exclusive end of the scan.
03:B242   8  16   LDA #$37
03:B244   8  16   STA $000A,X       ; Store object type $37.
03:B247   8  16   LDA #$02
03:B249   8  16   STA $000B,X       ; Store variant $02.
03:B24C   8  16   LDA $11
03:B24E   8  16   AND #$F1
03:B250   8  16   STA $0011,X       ; Copy parent attributes with bits 1 through 3 cleared.
03:B253   8  16   EOR #$40
03:B255   8  16   STA $11           ; Toggle bit 6 in the masked value and store it back to the parent for the next pass.
03:B257   8  16   STZ $001F,X       ; Set +$1E..+$1F of the new record to $0008.
03:B25A   8  16   LDA #$08
03:B25C   8  16   STA $001E,X
03:B25F   8  16   STZ $0001,X       ; Clear byte +$01 and then the word at +$02.
03:B262   8  16   REP #$20
03:B264  16  16   STZ $0002,X
03:B267  16  16   LDA $1A
03:B269  16  16   STA $001A,X       ; Copy the parent's current velocity into this fragment.
03:B26C  16  16   EOR #$FFFF
03:B26F  16  16   INC A
03:B270  16  16   STA $1A           ; Complement and increment for a 16-bit negation. The second velocity is +$0080 and the parent's final value is -$0080.
03:B272  16  16   STZ $001C,X       ; Clear the words at fragment +$1C and +$0C.
03:B275  16  16   STZ $000C,X
03:B278  16  16   LDA $05
03:B27A  16  16   STA $0005,X       ; Copy integer X.
03:B27D  16  16   LDA $08
03:B27F  16  16   STA $0008,X       ; Copy integer Y.
03:B282  16  16   SEP #$20
03:B284   8  16   DEC $36
03:B286   8  16   BNE $03:B23B      ; Repeat while the two-pass counter is nonzero. X remains 16 bits.
03:B288   8  16   SEP #$10
03:B28A   8   8   LDA #$04
03:B28C   8   8   JSL $08C690       ; Select script $04 on the cocoon.
03:B290   8   8   LDA #$78
03:B292   8   8   STA $34           ; Store $78 for a 120-call delay.
03:B294   8   8   LDA #$0A
03:B296   8   8   STA $02           ; Set substate to $0A.
03:B298   8   8   RTS
```

### 03:B299

Count down to cocoon replacement.

```asm
; Source    M   X   Instruction       Interpretation
03:B299   8   8   DEC $34
03:B29B   8   8   BEQ $03:B29E      ; Return until decrement reaches zero. The handoff occurs on the 120th call.
03:B29D   8   8   RTS
```

### 03:B29E

Search for the adult and transfer the current state.

```asm
; Source    M   X   Instruction       Interpretation
03:B29E   8   8   REP #$10
03:B2A0   8  16   JSL $00DAE5       ; Search the $40-byte pool with a 16-bit index. The caller consumes X without testing Z.
03:B2A4   8  16   INC $0000,X       ; Increment the low header byte at X.
03:B2A7   8  16   LDA #$4B
03:B2A9   8  16   STA $000A,X       ; Store adult type $4B and zero variant.
03:B2AC   8  16   STZ $000B,X
03:B2AF   8  16   LDA $27
03:B2B1   8  16   STA $0027,X       ; Transfer current HP, which need not equal 12.
03:B2B4   8  16   STZ $0001,X       ; Zero the new actor's major state.
03:B2B7   8  16   LDA #$80
03:B2B9   8  16   STA $05           ; Replace only the low integer X byte of the source with $80. The high integer byte survives.
03:B2BB   8  16   REP #$20
03:B2BD  16  16   STZ $0002,X       ; Clear two further state bytes in the new actor.
03:B2C0  16  16   LDA $05
03:B2C2  16  16   STA $0005,X       ; Copy the adjusted X word. Fraction byte +$04 is outside the store.
03:B2C5  16  16   LDA $08
03:B2C7  16  16   STA $0008,X       ; Copy Y as a word. Fraction byte +$07 is outside the store.
03:B2CA  16  16   SEP #$30
03:B2CC   8   8   JSL $00DB5C       ; Clear selected words on the current direct page after initializing the destination.
03:B2D0   8   8   RTS               ; Return to the common postlude at $03:B03B.
```

### 00:DA7D

Scan 16 possible thread records.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30          ; Use word loads and 16-bit indices throughout the search.
00:DA7F  16  16   LDX #$1518        ; Begin at $1518.
00:DA82  16  16   LDA $0000,X       ; Test both header bytes, not only the low active flag.
00:DA85  16  16   BEQ $00:DAFF      ; A zero header branches to the shared successful return.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Advance by $30 bytes.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818        ; Compare the next index to exclusive bound $1818.
00:DA90  16  16   BCC $00:DA82      ; Repeat below the bound.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Failure returns A low = 1, Z clear and X = $1818.
00:DA96   8  16   RTL
```

### 00:DA97

Scan 40 possible fragment records.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30          ; Use word loads and 16-bit indices throughout the search.
00:DA99  16  16   LDX #$1818        ; Begin at $1818.
00:DA9C  16  16   LDA $0000,X       ; Test both header bytes, not only the low active flag.
00:DA9F  16  16   BEQ $00:DAFF      ; A zero header branches to the shared successful return.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Compare the next index to exclusive bound $1D18.
00:DAAA  16  16   BCC $00:DA9C      ; Repeat below the bound.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure returns A low = 1, Z clear and X = $1D18.
00:DAB0   8  16   RTL
```

### 00:DAE5

Scan 15 possible adult records.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8  16   REP #$30          ; Use word loads and 16-bit indices throughout the search.
00:DAE7  16  16   LDX #$0D18        ; Begin at $0D18.
00:DAEA  16  16   LDA $0000,X       ; Test both header bytes, not only the low active flag.
00:DAED  16  16   BEQ $00:DAFF      ; A zero header branches to the shared successful return.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by $40 bytes.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; Compare the next index to exclusive bound $10D8.
00:DAF8  16  16   BCC $00:DAEA      ; Repeat below the bound.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Failure returns A low = 1, Z clear and X = $10D8.
00:DAFE   8  16   RTL
```

### 00:DAFF

Return the free slot with the zero flag set.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z while retaining a 16-bit X. The preceding zero word load left A low equal to zero.
00:DB01   8  16   RTL
```

### 00:DB5C

Clear only selected words of the retiring actor.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear both header bytes.
00:DB60  16   8   STZ $02           ; Clear +$02 and +$03.
00:DB62  16   8   STZ $0E           ; Clear +$0E and +$0F. Coordinates and HP survive this routine.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

## Sources

- `MegaEDXCore/Research/mmx2-morph-moth.json`
- `docs/bosses/review/X2-MorphMoth.md`
- `docs/bosses/review/morph-moth/Terrain.md`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`

## Open questions

- No emulator run or evidence that any of these pools can actually fill during the encounter. The unchecked end indices describe instruction behavior only. No attribution of visible effects or adjacent actor damage is possible from this trace.
- The roof command body, shared contact helpers, animation service, CX4 work and first update of the new adult are outside these excerpts. The +$04 and +$07 fraction bytes are absent from the adult copy. Establish their values from slot history and initialization before comparing subpixel positions.
- Elapsed counts refer to calls of each scheduled substate. Actor ordering, spawned-actor eligibility in the same update and absolute frame timing need a runtime trace.
