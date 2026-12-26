# X2 — Cannon Driver heavy firing smoke in the $1818 pool

The Cannon Driver heavy shot allocates stationary firing smoke in the $1818 effect pool before flight. A failed request preserves action zero unless a later response intervenes. Group $0B sequence three begins at $2F:AAB6. After a separate initialization, 21 advances request a draw. Update 22 sets state four and 23 clears the record. The smoke retains its own fractions and does not follow the shot. The placement list contains zero family 1 ID $0D tuples.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect $0D, D at $1818 + $20 times slot | +$00 | 1 | One on activation. The restricted pass can only refresh this positive record, while negative values permit controller execution. | `02:D6C2`, `80:D012`, `80:D039`, `00:DB5E` |
| Effect $0D, D at $1818 + $20 times slot | +$01 | 1 | Zero initializes, two checks flags and four releases. Byte offsets directly index program-bank words. | `02:D6D4`, `01:EC32`, `01:EC49`, `01:EC5A`, `00:DB5E` |
| Effect $0D, D at $1818 + $20 times slot | +$02 | 2 | Two bytes cleared separately by the producer and as a word on release. No subdispatch here. | `02:D6D7`, `02:D6DA`, `00:DB60` |
| Effect $0D, D at $1818 + $20 times slot | +$04 | 1 | X fraction is retained because the copied word starts one byte later. | `02:D6B6` |
| Effect $0D, D at $1818 + $20 times slot | +$05 | 2 | Stationary integer X copied once from the heavy shot. | `02:D6B6`, `00:D85C` |
| Effect $0D, D at $1818 + $20 times slot | +$07 | 1 | Y fraction similarly left untouched. | `02:D6BB` |
| Effect $0D, D at $1818 + $20 times slot | +$08 | 2 | Stationary integer Y copied once. | `02:D6BB`, `00:D86B` |
| Effect $0D, D at $1818 + $20 times slot | +$0A | 1 | Effect ID $0D in the $F653 table. | `02:D6C7`, `80:D018`, `80:D03F` |
| Effect $0D, D at $1818 + $20 times slot | +$0E | 1 | Visibility status set to $81 or cleared by the draw window. Independent of expiry. | `80:D016`, `00:D87B`, `00:D882`, `00:DB62` |
| Effect $0D, D at $1818 + $20 times slot | +$0F | 1 | Record flag. Bit seven is tested before advancing and leads to the non-drawing step. | `08:C6CD`, `01:EC4C`, `01:EC4E` |
| Effect $0D, D at $1818 + $20 times slot | +$11 | 1 | Flags copied from parent. | `02:D6CA`, `02:D6CC` |
| Effect $0D, D at $1818 + $20 times slot | +$12 | 1 | Queue offset read from the reused slot. This producer does not set it. | `00:D886`, `00:D88C` |
| Effect $0D, D at $1818 + $20 times slot | +$13 | 1 | Countdown in controller advances. The final record duration is installed but never decremented by the smoke. | `08:C6C7`, `08:C677`, `01:EC4E` |
| Effect $0D, D at $1818 + $20 times slot | +$14 | 2 | Sequence cursor. Group $0B resolves to $2F:AA77. Relative word $003F at $2F:AA7D selects $2F:AAB6. Advance in three-byte steps. | `08:C6A9`, `08:C6BD`, `08:C6BF`, `08:C6C1`, `08:C683` |
| Effect $0D, D at $1818 + $20 times slot | +$16 | 1 | Group $0B. The caller requests sequence three. | `01:EC3F`, `01:EC43`, `08:C697` |
| Effect $0D, D at $1818 + $20 times slot | +$17 | 1 | Third record byte with bit seven forced on load. | `08:C6D2`, `08:C6D6` |
| Effect $0D, D at $1818 + $20 times slot | +$18 | 1 | Additional context inherited from the shot. | `02:D6CF`, `02:D6D1` |
| Heavy shot, D | +$02 | 1 | Action zero retries allocation if no other response changed state. Two is flight and four is the ending. | `02:D675`, `02:D6E3`, `02:D69A`, `02:D6FB` |
| Heavy shot, D | +$39 | 1 | Flight timer loaded with 64 only on successful launch. | `02:D6DF`, `02:D6F4` |
| Heavy shot, D | +$37 | 2 | Owner record address used on release. The child setup copies neither this pointer nor an equivalent owner link. | `02:D746`, `02:D748` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Queue +$00, program-bank word. |
| `00:D891` | `C5 D8` | `00` | `00:D8C5` | `00:D88C` | Queue +$02, program-bank word. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Queue +$04, program-bank word. |
| `00:D895` | `EF D8` | `00` | `00:D8EF` | `00:D88C` | Queue +$06, program-bank word. |
| `00:D897` | `04 D9` | `00` | `00:D904` | `00:D88C` | Queue +$08, program-bank word. |
| `00:D899` | `9B D8` | `00` | `00:D89B` | `00:D88C` | Queue +$0A, program-bank word. |
| `01:EC37` | `3D EC` | `01` | `01:EC3D` | `01:EC34` | Smoke state +$00, program-bank word. |
| `01:EC39` | `4C EC` | `01` | `01:EC4C` | `01:EC34` | Smoke state +$02, program-bank word. |
| `01:EC3B` | `5D EC` | `01` | `01:EC5D` | `01:EC34` | Smoke state +$04, program-bank word. |
| `01:EC44` | `90 C6 08` | encoded | `08:C690` | `01:EC43` | Sequence three. Durations are 6, 6, 5, 4, 2. The last record at $2F:AAC2 sets $80 and its two counts are never consumed. |
| `01:EC51` | `73 C6 08` | encoded | `08:C673` | `01:EC50` | Starting after initialization, advance to successive records on calls 6, 12, 17 and 21. The relative loop word $FFF1 after the terminal record is never used by this effect. |
| `01:EC55` | `59 D8 00` | encoded | `00:D859` | `01:EC54` | The call that first obtains a negative flag still reaches this queue. |
| `01:EC5E` | `5C DB 00` | encoded | `00:DB5C` | `01:EC5D` | Clear only header, substates and the two flag bytes. |
| `02:D63D` | `43 D6` | `02` | `02:D643` | `02:D63A` | Heavy main state +$00, program-bank word. |
| `02:D63F` | `71 D6` | `02` | `02:D671` | `02:D63A` | Heavy main state +$02, program-bank word. |
| `02:D641` | `44 D7` | `02` | `02:D744` | `02:D63A` | Heavy main state +$04, program-bank word. |
| `02:D665` | `90 C6 08` | encoded | `08:C690` | `02:D664` | Set sequence five. |
| `02:D67B` | `73 C6 08` | encoded | `08:C673` | `02:D67A` | Advance the heavy shot sequence even after allocation failure. |
| `02:D67F` | `9A D7 08` | encoded | `08:D79A` | `02:D67E` | Heavy launch, motion and response order. |
| `02:D685` | `52 D7 08` | encoded | `08:D752` | `02:D684` | Heavy launch, motion and response order. |
| `02:D68B` | `13 D8 00` | encoded | `00:D813` | `02:D68A` | Heavy launch, motion and response order. |
| `02:D693` | `59 D8 00` | encoded | `00:D859` | `02:D692` | Otherwise queue the heavy shot. |
| `02:D6A4` | `AA D6` | `02` | `02:D6AA` | `02:D677` | Heavy action +$00, program-bank word. |
| `02:D6A6` | `E8 D6` | `02` | `02:D6E8` | `02:D677` | Heavy action +$02, program-bank word. |
| `02:D6A8` | `00 D7` | `02` | `02:D700` | `02:D677` | Heavy action +$04, program-bank word. |
| `02:D6AD` | `97 DA 00` | encoded | `00:DA97` | `02:D6AC` | Return byte A, word X and Z set on success. |
| `02:D6E9` | `E3 D9 00` | encoded | `00:D9E3` | `02:D6E8` | Integrate X. |
| `02:D6ED` | `5C CB 08` | encoded | `08:CB5C` | `02:D6EC` | Query terrain. |
| `02:D74C` | `67 DB 00` | encoded | `00:DB67` | `02:D74B` | Release the shot. |
| `2F:A021` | `77 AA 2F` | encoded | `2F:AA77` | `08:C6A5` | Group $0B in the three-byte directory. Third byte is read separately at $08:C6AD. |
| `80:D04D` | `59 D8 00` | encoded | `00:D859` | `80:D04C` | Refresh visibility without advancing the state machine. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Active records dispatch here. |
| `80:F66D` | `1C F7` | `80` | `80:F71C` | `80:D01C` | Effect selector $0D doubled to offset $1A in both passes. The second instruction at $80:D043 reads this same word for a negative active byte. |
| `80:F71D` | `32 EC 01` | encoded | `01:EC32` | `80:F71C` | Call the bank $01 controller. |
| `80:FA37` | `9D FA` | `80` | `80:FA9D` | `80:D1BE` | Heavy shot selector zero in this pool. |
| `80:FA39` | `9D FA` | `80` | `80:FA9D` | `80:D1BE` | Selector one is an alias. |
| `80:FA9E` | `38 D6 02` | encoded | `02:D638` | `80:FA9D` | Both $FA37 and $FA39 select this call. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D859

Check the tighter draw window.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Subtract camera X.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Outside -32 through 287 horizontally skips the queue.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Subtract camera Y.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Within -16 through 239 vertically continues.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear visibility only. The controller remains allocated.
00:D87D   8   8   RTL
```

### 00:D87E

Select a queue from the record.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set visibility flags $81 before the capacity check.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Use +$12 as a byte offset.
00:D888   8   8   BPL $00:D88C      ; Negative selectors fall back to $0A.
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Indirect jump using the program bank.
```

### 00:D89B

Queue offset $0A.

```asm
; Source    M   X   Instruction       Interpretation
00:D89B   8   8   LDA $00E8
00:D89E   8   8   CMP #$20
00:D8A0   8   8   BCS $00:D8AF      ; Ignore requests when the count reaches $20.
00:D8A2   8   8   ASL A
00:D8A3   8   8   TAX
00:D8A4   8   8   REP #$20
00:D8A6  16   8   TDC
00:D8A7  16   8   STA $0700,X       ; Append the direct page address.
00:D8AA  16   8   SEP #$20
00:D8AC   8   8   INC $00E8         ; Advance the queue count.
00:D8AF   8   8   RTL
```

### 00:D8B0

Queue offset $00.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; Ignore requests when the count reaches $20.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Append the direct page address at $0740 plus twice the old count.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; Advance the queue count.
00:D8C4   8   8   RTL
```

### 00:D8C5

Queue offset $02.

```asm
; Source    M   X   Instruction       Interpretation
00:D8C5   8   8   LDA $00EA
00:D8C8   8   8   CMP #$20
00:D8CA   8   8   BCS $00:D8D9      ; Ignore requests when the count reaches $20.
00:D8CC   8   8   ASL A
00:D8CD   8   8   TAX
00:D8CE   8   8   REP #$20
00:D8D0  16   8   TDC
00:D8D1  16   8   STA $0780,X       ; Append the direct page address at $0780 plus twice the old count.
00:D8D4  16   8   SEP #$20
00:D8D6   8   8   INC $00EA         ; Advance the queue count.
00:D8D9   8   8   RTL
```

### 00:D8DA

Queue offset $04.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; Ignore requests when the count reaches $20.
00:D8E1   8   8   ASL A
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC
00:D8E6  16   8   STA $07C0,X       ; Append the direct page address at $07C0 plus twice the old count.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB         ; Advance the queue count.
00:D8EE   8   8   RTL
```

### 00:D8EF

Queue offset $06.

```asm
; Source    M   X   Instruction       Interpretation
00:D8EF   8   8   LDA $00EC
00:D8F2   8   8   CMP #$20
00:D8F4   8   8   BCS $00:D903      ; Ignore requests when the count reaches $20.
00:D8F6   8   8   ASL A
00:D8F7   8   8   TAX
00:D8F8   8   8   REP #$20
00:D8FA  16   8   TDC
00:D8FB  16   8   STA $0800,X       ; Append the direct page address at $0800 plus twice the old count.
00:D8FE  16   8   SEP #$20
00:D900   8   8   INC $00EC         ; Advance the queue count.
00:D903   8   8   RTL
```

### 00:D904

Queue offset $08.

```asm
; Source    M   X   Instruction       Interpretation
00:D904   8   8   LDA $00ED
00:D907   8   8   CMP #$20
00:D909   8   8   BCS $00:D918      ; Ignore requests when the count reaches $20.
00:D90B   8   8   ASL A
00:D90C   8   8   TAX
00:D90D   8   8   REP #$20
00:D90F  16   8   TDC
00:D910  16   8   STA $0840,X       ; Append the direct page address at $0840 plus twice the old count.
00:D913  16   8   SEP #$20
00:D915   8   8   INC $00ED         ; Advance the queue count.
00:D918   8   8   RTL
```

### 00:DA97

Probe the effect pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818        ; Forty $20-byte records start at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Zero header returns success.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Repeat to exclusive end $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; A8 one on failure, X16.
00:DAB0   8  16   RTL
```

### 00:DAFF

Common allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z, retaining a word index X.
00:DB01   8  16   RTL
```

### 00:DB5C

Release the attack.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear active and state bytes.
00:DB60  16   8   STZ $02           ; Clear both substate bytes.
00:DB62  16   8   STZ $0E           ; Clear the flag pair.
00:DB64  16   8   SEP #$20          ; Restore byte A.
00:DB66   8   8   RTL
```

### 01:EC32

Dispatch the stationary firing effect.

```asm
; Source    M   X   Instruction       Interpretation
01:EC32   8   8   LDX $01           ; Read even state from +$01.
01:EC34   8   8   JMP ($EC37,X)     ; Three program-bank words.
```

### 01:EC3D

Initialize the sequence and return.

```asm
; Source    M   X   Instruction       Interpretation
01:EC3D   8   8   LDA #$0B
01:EC3F   8   8   STA $16           ; Select group $0B.
01:EC41   8   8   LDA #$03
01:EC43   8   8   JSL $08C690       ; Sequence three. Durations are 6, 6, 5, 4, 2. The last record at $2F:AAC2 sets $80 and its two counts are never consumed.
01:EC47   8   8   LDA #$02
01:EC49   8   8   STA $01           ; Next update enters state two.
01:EC4B   8   8   RTL               ; No queue request or initial countdown decrement.
```

### 01:EC4C

Test the previous flags before advancing.

```asm
; Source    M   X   Instruction       Interpretation
01:EC4C   8   8   LDA $0F
01:EC4E   8   8   BMI $01:EC58      ; If bit seven was already set, skip the advance and queue.
01:EC50   8   8   JSL $08C673       ; Starting after initialization, advance to successive records on calls 6, 12, 17 and 21. The relative loop word $FFF1 after the terminal record is never used by this effect.
01:EC54   8   8   JML $00D859       ; The call that first obtains a negative flag still reaches this queue.
```

### 01:EC58

End the draw period.

```asm
; Source    M   X   Instruction       Interpretation
01:EC58   8   8   LDA #$04
01:EC5A   8   8   STA $01           ; Schedule state four.
01:EC5C   8   8   RTL               ; No draw request or release yet.
```

### 01:EC5D

Release on the following dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:EC5D   8   8   JML $00DB5C       ; Clear only header, substates and the two flag bytes.
```

### 02:D638

Heavy shot main dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:D638   8   8   LDX $01
02:D63A   8   8   JMP ($D63D,X)     ; State two reaches the firing smoke request.
```

### 02:D643

Heavy shot initialization.

```asm
; Source    M   X   Instruction       Interpretation
02:D643   8   8   REP #$30          ; Widen registers.
02:D645  16  16   LDA #$DDEC
02:D648  16  16   STA $20           ; Set the local contact descriptor.
02:D64A  16  16   SEP #$20          ; Return to byte A. Index width remains sixteen on this path.
02:D64C   8  16   STZ $1F
02:D64E   8  16   STZ $1E
02:D650   8  16   LDA #$04
02:D652   8  16   STA $26
02:D654   8  16   LDA #$01
02:D656   8  16   STA $27
02:D658   8  16   STZ $30
02:D65A   8  16   LDA #$04
02:D65C   8  16   STA $12           ; The shot sets its own queue separately.
02:D65E   8  16   LDA #$0B
02:D660   8  16   STA $16
02:D662   8  16   LDA #$05
02:D664   8  16   JSL $08C690       ; Set sequence five.
02:D668   8  16   LDA #$02
02:D66A   8  16   STA $01           ; Enter main state two.
02:D66C   8  16   STZ $02           ; Start with action zero.
02:D66E   8  16   STZ $03
02:D670   8  16   RTL               ; Index width remains sixteen until the caller resets it.
```

### 02:D671

Heavy launch, motion and response order.

```asm
; Source    M   X   Instruction       Interpretation
02:D671   8   8   LDA #$14
02:D673   8   8   STA $28           ; Set response $14.
02:D675   8   8   LDX $02
02:D677   8   8   JSR ($D6A4,X)     ; Offset zero attempts allocation before entering flight.
02:D67A   8   8   JSL $08C673       ; Advance the heavy shot sequence even after allocation failure.
02:D67E   8   8   JSL $08D79A
02:D682   8   8   BNE $02:D696      ; A weapon response bypasses player contact.
02:D684   8   8   JSL $08D752
02:D688   8   8   BNE $02:D696      ; Player contact also schedules the ending.
02:D68A   8   8   JSL $00D813
02:D68E   8   8   BCS $02:D69F      ; Outside the broader camera window schedules release.
02:D690   8   8   STZ $28
02:D692   8   8   JML $00D859       ; Otherwise queue the heavy shot.
```

### 02:D696

Contact interrupts the launch or flight.

```asm
; Source    M   X   Instruction       Interpretation
02:D696   8   8   STZ $28
02:D698   8   8   LDA #$04
02:D69A   8   8   STA $02           ; Set parent +$02 to four.
02:D69C   8   8   STZ $03           ; Reset its nested phase.
02:D69E   8   8   RTL
```

### 02:D69F

Schedule heavy retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D69F   8   8   LDA #$04
02:D6A1   8   8   STA $01           ; Main state four bypasses future attempts.
02:D6A3   8   8   RTL
```

### 02:D6AA

Heavy shot requests a local effect.

```asm
; Source    M   X   Instruction       Interpretation
02:D6AA   8   8   REP #$10          ; Set word indexes.
02:D6AC   8  16   JSL $00DA97       ; Return byte A, word X and Z set on success.
```

### 02:D6B0

Initialize the stationary child and commit parent flight only on success.

```asm
; Source    M   X   Instruction       Interpretation
02:D6B0   8  16   BNE $02:D6E5      ; Failure skips both child initialization and the parent phase change.
02:D6B2   8  16   REP #$20
02:D6B4  16  16   LDA $05
02:D6B6  16  16   STA $0005,X       ; Copy integer X only.
02:D6B9  16  16   LDA $08
02:D6BB  16  16   STA $0008,X       ; Copy integer Y only.
02:D6BE  16  16   SEP #$20
02:D6C0   8  16   LDA #$01
02:D6C2   8  16   STA $0000,X       ; Set active to one.
02:D6C5   8  16   LDA #$0D
02:D6C7   8  16   STA $000A,X       ; Store ID $0D.
02:D6CA   8  16   LDA $11
02:D6CC   8  16   STA $0011,X       ; Copy +$11 from the heavy shot.
02:D6CF   8  16   LDA $18
02:D6D1   8  16   STA $0018,X       ; Copy +$18.
02:D6D4   8  16   STZ $0001,X       ; Start with state zero.
02:D6D7   8  16   STZ $0002,X       ; Clear the two following bytes individually.
02:D6DA   8  16   STZ $0003,X
02:D6DD   8  16   LDA #$40
02:D6DF   8  16   STA $39           ; Set the heavy shot timer to 64.
02:D6E1   8  16   LDA #$02
02:D6E3   8  16   STA $02           ; Enter parent motion state two.
02:D6E5   8  16   SEP #$10          ; Narrow indexes on both exits.
02:D6E7   8   8   RTS
```

### 02:D6E8

Heavy movement after the successful request.

```asm
; Source    M   X   Instruction       Interpretation
02:D6E8   8   8   JSL $00D9E3       ; Integrate X.
02:D6EC   8   8   JSL $08CB5C       ; Query terrain.
02:D6F0   8   8   CMP #$33
02:D6F2   8   8   BCS $02:D6F9      ; At or above $33 end without decrementing.
02:D6F4   8   8   DEC $39           ; Otherwise decrement the 64-step timer.
02:D6F6   8   8   BEQ $02:D6F9      ; End on zero.
02:D6F8   8   8   RTS
```

### 02:D6F9

Switch to the ending.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F9   8   8   LDA #$04
02:D6FB   8   8   STA $02           ; Set parent +$02 to four.
02:D6FD   8   8   STZ $03           ; Reset nested phase.
02:D6FF   8   8   RTS
```

### 02:D744

Release the heavy shot.

```asm
; Source    M   X   Instruction       Interpretation
02:D744   8   8   REP #$10
02:D746   8  16   LDX $37           ; Load a pointer owned by the shot.
02:D748   8  16   DEC $003B,X       ; Update its owner counter. The smoke has no corresponding operation.
02:D74B   8  16   JML $00DB67       ; Release the shot.
```

### 08:C673

Decrement and advance sequence.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP               ; Preserve caller widths.
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement the duration once.
08:C679   8   8   BNE $08:C6D8      ; Return early if it remains nonzero.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB               ; Select DB $2F.
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Advance by a three-byte record.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; A clear sign bit advances linearly.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; A set sign bit adds a relative word after the record.
08:C68E  16   8   BRA $08:C6C1      ; Continue in the common record loader.
```

### 08:C690

Resolve a group and sequence and load one record.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP               ; Save caller widths.
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Save requested selector. Only its low byte is used.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C         ; Save group as a zero-extended byte.
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Group times three.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Load low word of a long group pointer.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the bank from the same three-byte entry.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Install the bank temporarily.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Use twice the sequence selector.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read relative word $003F from $2F:AA7D for group $0B sequence three.
08:C6BF  16  16   ADC $14           ; Add the group base.
08:C6C1  16  16   STA $14           ; Set the script cursor.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Install duration.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Install flags.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17           ; Install the third byte.
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Set its high bit.
08:C6D8   8   8   PLB               ; Restore caller data bank.
08:C6D9   8   8   PLP               ; Restore original widths.
```

### 08:C6DA

Return to byte-width callers.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Long return.
```

### 80:D008

Ordinary effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Begin at $1818.
80:D00D  16   8   TCD               ; Make the record the direct page.
80:D00E  16   8   SEP #$30          ; Start every iteration with byte registers.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip an inactive entry.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear visibility bit seven.
80:D018   8   8   LDA $0A           ; Read local ID.
80:D01A   8   8   ASL A             ; Double to index by words.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Call via the $F653 table.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Use $20-byte stride.
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Stop at $1D18 after forty slots.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818        ; Same pool.
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip zero.
80:D039   8   8   BPL $80:D048      ; Nonnegative active entries only consider the previous visibility flag.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E           ; Negative active entries clear the old visibility bit.
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Same ID table with byte indexes.
80:D046   8   8   BRA $80:D050      ; Continue traversal.
```

### 80:D048

Restricted refresh and scan continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Only previously visible nonnegative records can requeue.
80:D04C   8   8   JSL $00D859       ; Refresh visibility without advancing the state machine.
80:D050   8   8   REP #$21
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020        ; Advance by $20.
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032      ; Loop over the same forty records.
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:D15A

Regular heavy shot pool pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Scan $1318..$1517.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169
80:D166   8   8   JSR $D1AA         ; Active records dispatch here.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance by $40.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Eight slots in the normal pass.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D1AA

Dispatch a shot.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E
80:D1BA   8   8   LDA $0A           ; Load the distinct pool selector.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Index by twice +$0A.
```

### 80:F71C

Effect $0D bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F71C   8   8   JSL $01EC32       ; Call the bank $01 controller.
80:F720   8   8   RTS               ; Return to the relevant pass.
```

### 80:FA9D

Heavy shot shared bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA9D   8   8   JSL $02D638       ; Both $FA37 and $FA39 select this call.
80:FAA1   8   8   RTS               ; Return from the shot to the pool loop.
```

## Sources

- `docs/enemies/native/cannon-driver-validation.md`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverHeavyMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverHeavyProjectile.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverTrail.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverTrailMotion.cs`

## Open questions

- The counts are effect-controller updates after initialization. The restricted pass skips +$00=1 and may only requeue it. Visibility and the queue capacity of 32 entries can suppress output without altering the countdown. This producer leaves +$12 untouched, so the actual queue depends on prior slot contents.
- The specific ID stores at $07:BFA6 and $2A:F1AE follow allocators $00:DB1C and $00:DA7D for separate pools. They do not establish additional producers for this selector. Dynamic producers outside the checked paths remain possible.
- CannonDriverTrailMotion and CannonDriverTrail implement the early flag check, independent cleanup and stationary position. X2ActorDispatcher also checks host entity capacity before allocation. The static comparison does not verify restricted-pass scheduling, queue saturation or the complete heavy projectile replay. The extra firing admission condition is Engine.Entities.Count below Consts.MAX_ENTITIES. A native $00:DA97 success alone checks the pool header.
- HunterBaseStudio Mmx2Profile identifies the matching USA variant and symbol catalogs. This inspection established no equivalent controller there. No emulator or game test was run.
