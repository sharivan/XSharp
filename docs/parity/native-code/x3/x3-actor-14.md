# X3 — Camera-relative scripted actors and their two spawn paths

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. No type 3 ID $14 appears in the supplied stage tuples. Two verified enemy-pool producers instead write $14 into +0A. Player action $5A substate four tries variants 3, 2, 1 and 0 in descending order. The other producer has a $09CB low-six-bit gate and picks one of 4 through 7. A variant chooses a camera-relative start after a word countdown, followed by horizontal travel and then accelerated movement while submitted. No actor name or interaction with adjacent ID $15 is assumed. The bank $80 dispatch uses the normal 15-slot enemy loop with M8 X8, data references assume ordinary DB $06, and the long actor initializer restores M8 X8. These are static findings.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$00 | 1 | Activity byte in an enemy record at $0D18 plus $40 times slot 0 through 14. Allocation tests the leading word. | `02:D8AC`, `04:95F7`, `07:FD50` |
| Actor at D | +$01 | 1 | Main mode, an even byte offset. Zero selects setup. Four selects delayed retirement. Two, six, eight and ten all execute the same update. | `07:BB2A`, `07:BBDE` |
| Actor at D | +$02 | 1 | Zero selects the delay. Two is horizontal travel and four is accelerated movement. In retirement it is reused as a one-call latch. | `07:BB3F`, `07:BB80`, `07:BBB1`, `07:BBBE`, `07:BBE0`, `07:BC33` |
| Actor at D | +$04 | 3 | X position at 1/256 pixel resolution. Placement replaces the integer word at +05 only. | `07:BBA1`, `02:D7F6`, `02:D7FA`, `02:D80E` |
| Actor at D | +$07 | 3 | Y position. The integer word at +08 is set after waiting and remains unchanged throughout horizontal travel. | `07:BBAD`, `02:D623`, `04:D73E` |
| Actor at D | +$0A | 1 | Type 3 ID $14. The two eligible allocation paths write the same ID. | `80:DD20`, `04:95FC`, `07:FD55` |
| Actor at D | +$0B | 1 | Parameter 0 through 7 on verified calls. Multiplied by eight in byte width, without an independent bounds check. | `04:9600`, `07:FD5B`, `07:BB4D` |
| Actor at D | +$0E | 1 | Previous submission flags. The final phase tests these before moving. | `80:DD1E`, `07:BBB5`, `07:BBC4`, `07:BBD6`, `02:D633`, `02:D65F` |
| Actor at D | +$10 | 2 | Saved and working flag bytes. Saved flags include $40 and are ORed into +11 each active update. | `07:BB41`, `07:BB45`, `07:BB7E` |
| Actor at D | +$12 | 1 | Presentation class from selector-indexed bytes $02 and $04 at $06:C021. | `07:BB74`, `02:D663` |
| Actor at D | +$1A | 2 | Signed X speed in units of 1/256 pixel per call. Variant three is the only negative speed in the verified rows. | `07:BB62`, `02:D7F8`, `02:D715` |
| Actor at D | +$1C | 2 | Signed vertical speed. The pre-step bound is $FA80, then an unsigned $20 decrement allows the integrated value $FA60. | `07:BBE8`, `07:BBEC`, `02:D707` |
| Actor at D | +$1E | 2 | Two unsigned acceleration bytes initialized together to vertical $20 and horizontal zero. | `07:BB67`, `02:D6FC`, `02:D70A` |
| Actor at D | +$34 | 1 | Initially nonzero flag copy. Cleared by a prior submission or unconditionally on the last horizontal call. | `07:BB47`, `07:BBC8`, `07:BBD8` |
| Actor at D | +$35 | 1 | Horizontal duration. $FF counts 255 calls by decrement and zero test. Variant three uses one. | `07:BB56`, `07:BBBA` |
| Actor at D | +$36 | 2 | Delay counted down as a word. Values in parameter order are 10, 120, 180, 300, 4, 4, 4 and 4 calls. | `07:BB5D`, `07:BB8D` |
| Actor at D | +$38 | 1 | Cached row offset. Used for both placement and the secondary effect. | `07:BB6B`, `07:BB91`, `07:BBFF` |
| $06:BFD1 plus eight times the parameter | +$00 | 8 | Each parameter row holds selector, biased camera X, unsigned camera Y, horizontal duration, word delay and signed X speed word. Parameters 0 through 7 give (X,Y,speed) in pixels of (-40,112,4), (-40,176,3), (-40,64,2.5), (176,0,-1), (-40,64,8), (-40,48,4), (-40,112,3.5), (-40,128,6). | `07:BB53`, `07:BB5A`, `07:BB5F`, `07:BB6D`, `07:BB93`, `07:BBA3` |
| $06:C011 plus eight times selector | +$00 | 8 | Four little-endian words specify X bias, Y bias, X mask and Y mask. Selector zero has biases -31 and masks 63. Selector one has biases -15 and masks 31. | `07:BC0A`, `07:BC10`, `07:BC16`, `07:BC1C` |
| WRAM | $09CB | 1 | Low six bits gate the single-record producer. This is an eligibility test when called, not proof of an allocation every 64 display frames. | `07:FD37` |
| WRAM | $09CC | 1 | The effect path masks this separate counter with three. The CPU command gate uses the low nibble. | `04:D6FE`, `04:D713` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA57` | `6B FB` | `80` | `80:FB6B` | `80:DD24` | Word selected by $14 times two in the type 3 directory. |
| `80:FB6C` | `2A BB 07` | encoded | `07:BB2A` | `80:FB6B` | Long-call operand to the actual type 3 handler. |
| `04:82A5` | `6B 95` | `04` | `04:956B` | `04:8241` | Player action $5A in the bank $04 word table. |
| `04:9574` | `EC 95` | `04` | `04:95EC` | `04:956D` | Substate four enters the descending batch allocator. |
| `07:BB2F` | `3B BB` | `07` | `07:BB3B` | `07:BB2C` | Bank $07 mode offset $00. |
| `07:BB31` | `7C BB` | `07` | `07:BB7C` | `07:BB2C` | Bank $07 mode offset $02. |
| `07:BB33` | `2F BC` | `07` | `07:BC2F` | `07:BB2C` | Bank $07 mode offset $04. |
| `07:BB35` | `7C BB` | `07` | `07:BB7C` | `07:BB2C` | Bank $07 mode offset $06. |
| `07:BB37` | `7C BB` | `07` | `07:BB7C` | `07:BB2C` | Bank $07 mode offset $08. |
| `07:BB39` | `7C BB` | `07` | `07:BB7C` | `07:BB2C` | Bank $07 mode offset $0A. |
| `07:BB85` | `8B BB` | `07` | `07:BB8B` | `07:BB82` | Active phase offset 0 selects the placement countdown. |
| `07:BB87` | `BA BB` | `07` | `07:BBBA` | `07:BB82` | Active phase offset 2 selects the horizontal phase. |
| `07:BB89` | `D6 BB` | `07` | `07:BBD6` | `07:BB82` | Active phase offset 4 selects the accelerated phase. |
| `04:95F2` | `A7 D8 02` | encoded | `02:D8A7` | `04:95F1` | Batch allocation. |
| `80:94F6` | `37 FD 07` | encoded | `07:FD37` | `80:94F5` | First gated producer call. |
| `80:951F` | `37 FD 07` | encoded | `07:FD37` | `80:951E` | Second gated producer call. |
| `07:FD4B` | `A7 D8 02` | encoded | `02:D8A7` | `07:FD4A` | Single allocation. |
| `07:BB3C` | `5C E1 02` | encoded | `02:E15C` | `07:BB3B` | Common initializer. |
| `07:BBCB` | `F3 D7 02` | encoded | `02:D7F3` | `07:BBCA` | Horizontal velocity only. |
| `07:BBD3` | `11 D6 02` | encoded | `02:D611` | `07:BBD2` | Horizontal submission. |
| `07:BBF1` | `F8 D6 02` | encoded | `02:D6F8` | `07:BBF0` | Accelerated integration. |
| `07:BBF5` | `FF BB` | `07` | `07:BBFF` | `07:BBF4` | Local effect setup. |
| `07:BBFC` | `11 D6 02` | encoded | `02:D611` | `07:BBFB` | Accelerated submission. |
| `07:BC29` | `FB D6 04` | encoded | `04:D6FB` | `07:BC28` | Shared effect service. |
| `04:D752` | `AE D6 04` | encoded | `04:D6AE` | `04:D751` | Small effect allocation. |
| `07:BC37` | `28 D9 02` | encoded | `02:D928` | `07:BC36` | Clear local slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD1A

Type 3 dispatch after the normal slot snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:DD1A  16   8   SEP #$20          ; Use byte A. The enclosing loop sets byte indices at $80:DCC6.
```

### 80:DD1C

Type 3 dispatch after the normal slot snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Remove the high submission bit before the handler sees +0E.
80:DD20   8   8   LDA $0A           ; Read the enemy ID.
80:DD22   8   8   ASL A             ; Double $14 to $28 for the word directory.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Tail-jump through $80:FA57.
```

### 80:FB6B

Bridge for enemy ID $14.

```asm
; Source    M   X   Instruction       Interpretation
80:FB6B   8   8   JSL $07BB2A       ; Long-call bank $07.
80:FB6F   8   8   RTS               ; Return to the pool scan.
```

### 07:BB2A

Dispatch by main mode.

```asm
; Source    M   X   Instruction       Interpretation
07:BB2A   8   8   LDX $01           ; Read the already scaled mode byte.
07:BB2C   8   8   JMP ($BB2F,X)     ; Six program-bank words select initialization, update or retirement.
```

### 07:BB3B

Initialize the variant without consuming a delay tick.

```asm
; Source    M   X   Instruction       Interpretation
07:BB3B   8   8   JSL $02E15C       ; Common row at $06:E2ED for ID $14. The initializer sets mode two and clears both speed and acceleration pairs.
07:BB3F   8   8   STZ $02           ; Start in the delayed placement phase.
07:BB41   8   8   LDA $11
07:BB43   8   8   ORA #$40
07:BB45   8   8   STA $10           ; Retain the existing flags with bit six set.
07:BB47   8   8   STA $34           ; Copy the same nonzero byte to the initial latch.
07:BB49   8   8   LDA #$26
07:BB4B   8   8   STA $16           ; Set the assembly selector to $26.
07:BB4D   8   8   LDA $0B
07:BB4F   8   8   ASL A
07:BB50   8   8   ASL A
07:BB51   8   8   ASL A
07:BB52   8   8   TAX               ; Three byte shifts form eight times the parameter modulo 256.
07:BB53   8   8   LDA $BFD4,X       ; Record byte three is the horizontal-only duration.
07:BB56   8   8   STA $35           ; Keep the byte counter at +35.
07:BB58   8   8   REP #$20
```

### 07:BB5A

Initialize the variant without consuming a delay tick.

```asm
; Source    M   X   Instruction       Interpretation
07:BB5A  16   8   LDA $BFD5,X
07:BB5D  16   8   STA $36           ; Copy record bytes four and five as a little-endian delay.
07:BB5F  16   8   LDA $BFD7,X
07:BB62  16   8   STA $1A           ; Copy bytes six and seven as signed horizontal speed.
07:BB64  16   8   LDA #$0020
07:BB67  16   8   STA $1E           ; The word write sets vertical acceleration to $20 and horizontal acceleration to zero.
07:BB69  16   8   SEP #$20
```

### 07:BB6B

Initialize the variant without consuming a delay tick.

```asm
; Source    M   X   Instruction       Interpretation
07:BB6B   8   8   STX $38           ; Save the scaled row offset for later lookup.
07:BB6D   8   8   LDA $BFD1,X       ; Read record byte zero as a selector.
07:BB70   8   8   TAY
07:BB71   8   8   LDA $C021,Y       ; Use the selector as a byte index into DB:$C021.
07:BB74   8   8   STA $12           ; Store the resulting presentation class.
07:BB76   8   8   TYA
07:BB77   8   8   JSL $04B967       ; Start the sequence with the original selector and return.
07:BB7B   8   8   RTL
```

### 07:BB7C

Shared active handler.

```asm
; Source    M   X   Instruction       Interpretation
07:BB7C   8   8   LDA $10
07:BB7E   8   8   TSB $11           ; OR the saved bits back into the working byte.
07:BB80   8   8   LDX $02
07:BB82   8   8   JMP ($BB85,X)     ; Use +02 as the offset into the three-word phase table.
```

### 07:BB8B

Delay before sampling the camera.

```asm
; Source    M   X   Instruction       Interpretation
07:BB8B   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 07:BB8D

Delay before sampling the camera.

```asm
; Source    M   X   Instruction       Interpretation
07:BB8D  16   8   DEC $36           ; Decrement the 16-bit remaining count.
07:BB8F  16   8   BNE $07:BBB7      ; A nonzero result returns without moving or submitting.
07:BB91  16   8   LDX $38
07:BB93  16   8   LDA $BFD2,X       ; The following mask keeps record byte one only.
07:BB96  16   8   AND #$00FF
07:BB99  16   8   SEC
07:BB9A  16   8   SBC #$0028        ; Subtract 40 before adding current camera X.
07:BB9D  16   8   CLC
07:BB9E  16   8   ADC $1E5D
07:BBA1  16   8   STA $05           ; Set the integer X word. The slot fraction survives.
07:BBA3  16   8   LDA $BFD3,X       ; Use unsigned record byte two for the Y offset.
07:BBA6  16   8   AND #$00FF
07:BBA9  16   8   CLC
07:BBAA  16   8   ADC $1E60
07:BBAD  16   8   STA $08           ; Add camera Y at delay expiry, not at allocation.
07:BBAF  16   8   SEP #$20
```

### 07:BBB1

Delay before sampling the camera.

```asm
; Source    M   X   Instruction       Interpretation
07:BBB1   8   8   INC $02           ; Two byte increments select phase two.
07:BBB3   8   8   INC $02
07:BBB5   8   8   STZ $0E           ; Clear the prior submission result.
07:BBB7   8   8   SEP #$20          ; Both paths return in byte accumulator mode.
07:BBB9   8   8   RTL
```

### 07:BBBA

Start each horizontal-only call by testing the byte count.

```asm
; Source    M   X   Instruction       Interpretation
07:BBBA   8   8   DEC $35           ; Count one or 255 horizontal steps for the reviewed variants.
07:BBBC   8   8   BNE $07:BBC4      ; Before expiry, inspect the previous submission.
07:BBBE   8   8   INC $02           ; On expiry add two to the phase.
07:BBC0   8   8   INC $02
07:BBC2   8   8   BRA $07:BBC8      ; Force latch clear and still move horizontally once.
```

### 07:BBC4

Horizontal motion, animation and visibility.

```asm
; Source    M   X   Instruction       Interpretation
07:BBC4   8   8   LDA $0E
07:BBC6   8   8   BEQ $07:BBCA      ; While the entry is not yet submitted and time remains, skip the latch clear.
07:BBC8   8   8   STZ $34           ; The last horizontal call clears the latch unconditionally.
07:BBCA   8   8   JSL $02D7F3       ; Apply X speed without updating Y.
07:BBCE   8   8   JSL $04B94A       ; Advance the sequence once.
07:BBD2   8   8   JML $02D611       ; Use the wide visibility window after movement.
```

### 07:BBD6

Check retirement before moving in the final phase.

```asm
; Source    M   X   Instruction       Interpretation
07:BBD6   8   8   LDA $0E
07:BBD8   8   8   ORA $34           ; OR the prior submission byte with the latch. The normal timed transition cleared the latter.
07:BBDA   8   8   BNE $07:BBE3      ; Continue only for a nonzero result.
07:BBDC   8   8   LDA #$04
07:BBDE   8   8   STA $01           ; Select mode four.
07:BBE0   8   8   STZ $02           ; Clear phase. The first retirement call will increment it before clearing the slot on the second.
07:BBE2   8   8   RTL
```

### 07:BBE3

Apply the pre-step speed limit, integrate and request a secondary effect.

```asm
; Source    M   X   Instruction       Interpretation
07:BBE3   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 07:BBE5

Apply the pre-step speed limit, integrate and request a secondary effect.

```asm
; Source    M   X   Instruction       Interpretation
07:BBE5  16   8   LDA #$FA80
07:BBE8  16   8   CMP $1C           ; Subtract the stored velocity from the constant $FA80 for flags only.
07:BBEA  16   8   BMI $07:BBEE      ; Negative skips the write for ordinary speeds closer to zero than minus 1408.
07:BBEC  16   8   STA $1C           ; At or below that threshold in the normal range, replace the old word with $FA80.
07:BBEE  16   8   SEP #$20
```

### 07:BBF0

Apply the pre-step speed limit, integrate and request a secondary effect.

```asm
; Source    M   X   Instruction       Interpretation
07:BBF0   8   8   JSL $02D6F8       ; The movement helper then subtracts $20, allowing $FA60 on the actual step. From rest the 45th uninterrupted step reaches this value.
07:BBF4   8   8   JSR $BBFF         ; Prepare variant-specific offsets and a cadence mask.
07:BBF7   8   8   JSL $04B94A       ; Advance the sequence.
07:BBFB   8   8   JML $02D611       ; Update visibility after this final-phase movement.
```

### 07:BBFF

Resolve the secondary effect's position masks.

```asm
; Source    M   X   Instruction       Interpretation
07:BBFF   8   8   LDX $38           ; Recover the original scaled row index.
07:BC01   8   8   LDA $BFD1,X       ; Use its first byte again.
07:BC04   8   8   ASL A
07:BC05   8   8   ASL A
07:BC06   8   8   ASL A
07:BC07   8   8   TAX               ; Multiply the selector by eight for the effect row.
07:BC08   8   8   REP #$20
```

### 07:BC0A

Resolve the secondary effect's position masks.

```asm
; Source    M   X   Instruction       Interpretation
07:BC0A  16   8   LDA $C011,X
07:BC0D  16   8   STA $0000         ; Copy the signed X bias to absolute scratch.
07:BC10  16   8   LDA $C013,X
07:BC13  16   8   STA $0002         ; Copy the signed Y bias.
07:BC16  16   8   LDA $C015,X
07:BC19  16   8   STA $0004         ; Copy the X mask.
07:BC1C  16   8   LDA $C017,X
07:BC1F  16   8   STA $0006         ; Copy the Y mask.
07:BC22  16   8   LDA #$0003
07:BC25  16   8   STA $0008         ; Use cadence mask three.
07:BC28  16   8   JSL $04D6FB       ; Call the effect helper in M16 X8. It restores status before returning.
07:BC2C  16   8   SEP #$20          ; Return to byte A.
```

### 07:BC2E

Resolve the secondary effect's position masks.

```asm
; Source    M   X   Instruction       Interpretation
07:BC2E   8   8   RTS               ; Resolve the secondary effect's position masks.
```

### 07:BC2F

First retirement call.

```asm
; Source    M   X   Instruction       Interpretation
07:BC2F   8   8   LDA $02
07:BC31   8   8   BNE $07:BC36      ; Any nonzero phase goes straight to the slot clear.
07:BC33   8   8   INC $02           ; A freshly queued retirement takes one call to change zero to one.
07:BC35   8   8   RTL
```

### 07:BC36

Second retirement call.

```asm
; Source    M   X   Instruction       Interpretation
07:BC36   8   8   JML $02D928       ; Tail-call the word clears at +00, +02 and +0E without the optional source-flag handling of $02:D917.
```

### 04:823F

Player action selector.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02
04:8241   8   8   JSR ($824B,X)     ; Action $5A indexes the word at $04:82A5.
```

### 04:956B

Player substate selector.

```asm
; Source    M   X   Instruction       Interpretation
04:956B   8   8   LDX $03
04:956D   8   8   JMP ($9570,X)     ; Substate four selects the word at $04:9574.
```

### 04:95EC

Attempt four allocations in descending variant order.

```asm
; Source    M   X   Instruction       Interpretation
04:95EC   8   8   REP #$10          ; Select 8-bit accumulator and 16-bit indices.
```

### 04:95EE

Attempt four allocations in descending variant order.

```asm
; Source    M   X   Instruction       Interpretation
04:95EE   8  16   LDY #$0003        ; Begin with Y16 equal to three.
04:95F1   8  16   JSL $02D8A7       ; The free-slot search leaves Y intact and returns M8 X16.
04:95F5   8  16   BNE $04:9606      ; Failure ends the entire batch, retaining successful earlier slots.
04:95F7   8  16   INC $0000,X       ; Activate a free record.
04:95FA   8  16   LDA #$14
04:95FC   8  16   STA $000A,X       ; Write enemy ID $14.
04:95FF   8  16   TYA
04:9600   8  16   STA $000B,X       ; Write the low byte of Y as the parameter.
04:9603   8  16   DEY
04:9604   8  16   BPL $04:95F1      ; Repeat through variant zero. DEY then produces $FFFF and ends the loop.
04:9606   8  16   SEP #$20
04:9608   8  16   INC $03           ; Advance the player substate by two even when allocation fails.
04:960A   8  16   INC $03
04:960C   8  16   JSR $97C6         ; The subsequent helper calls $07:FD20, which forces M8 X8.
```

### 04:960F

Return to the player action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:960F   8   8   RTS               ; The allocation loop will not resume from a failed variant on the next dispatch.
```

### 80:94F5

First call to the gated producer.

```asm
; Source    M   X   Instruction       Interpretation
80:94F5   8   8   JSL $07FD37       ; The immediately preceding call to $07:FD20 selects byte widths.
```

### 80:951E

Second call to the same producer.

```asm
; Source    M   X   Instruction       Interpretation
80:951E   8   8   JSL $07FD37       ; Use the same byte-width entry after $07:FD20.
```

### 07:FD37

Alternative producer picks one variant in the upper half.

```asm
; Source    M   X   Instruction       Interpretation
07:FD37   8   8   LDA $09CB
07:FD3A   8   8   AND #$3F
07:FD3C   8   8   BNE $07:FD5E      ; Skip the allocation unless the low six bits of $09CB are zero.
07:FD3E   8   8   JSL $04BE35       ; Read the shared changing state through the random helper.
07:FD42   8   8   AND #$03
07:FD44   8   8   CLC
07:FD45   8   8   ADC #$04          ; Add four to the masked value, giving four through seven.
07:FD47   8   8   STA $0000         ; Preserve the chosen parameter in scratch.
07:FD4A   8   8   JSL $02D8A7       ; Request an enemy record. The allocator returns M8 X16.
```

### 07:FD4E

Commit or abandon the single allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:FD4E   8  16   BNE $07:FD5E      ; On failure skip all slot writes.
07:FD50   8  16   INC $0000,X       ; Activate the free slot.
07:FD53   8  16   LDA #$14
07:FD55   8  16   STA $000A,X       ; Assign enemy ID $14.
07:FD58   8  16   LDA $0000
07:FD5B   8  16   STA $000B,X       ; Store the chosen parameter without a parent link.
07:FD5E   8  16   SEP #$30          ; Force byte widths before returning, including the early gate exit.
```

### 07:FD60

Commit or abandon the single allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:FD60   8   8   RTL               ; Commit or abandon the single allocation.
```

### 02:D8A7

Both producers use the same first-free search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8  16   REP #$30          ; Force word registers. The batch enters with X16 while the gated caller can enter with X8.
```

### 02:D8A9

Both producers use the same first-free search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A9  16  16   LDX #$0D18        ; Begin at $0D18.
02:D8AC  16  16   LDA $0000,X
02:D8AF  16  16   BEQ $02:D8C1      ; A zero leading word means free.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; The exclusive end $10D8 gives fifteen records.
02:D8BC  16  16   SEP #$20
```

### 02:D8BE

Both producers use the same first-free search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8BE   8  16   LDA #$01          ; Report exhaustion with A equal to one and Z clear.
02:D8C0   8  16   RTL
```

### 02:D8C1

Free slot return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z while preserving X16.
```

### 02:D8C3

Free slot return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C3   8  16   RTL               ; Free slot return.
```

### 02:D7F3

Horizontal-only integrator.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP
02:D7F4   8   8   REP #$21          ; Select 16-bit accumulator and 8-bit indices.
```

### 02:D7F6

Horizontal-only integrator.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A
02:D7FA  16   8   STA $04           ; Add the signed X speed word to the fraction and low integer byte.
02:D7FC  16   8   SEP #$20
```

### 02:D7FE

Horizontal-only integrator.

```asm
; Source    M   X   Instruction       Interpretation
02:D7FE   8   8   BIT $1B
02:D800   8   8   BMI $02:D80A      ; For negative speed use $FF plus carry as the high extension.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; Nonnegative speed only propagates the carry.
02:D806   8   8   STA $06
02:D808   8   8   PLP               ; Restore caller status.
```

### 02:D809

Nonnegative speed exit.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; Return without a vertical update.
```

### 02:D80A

Negative speed extension.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Propagate the sign and carry into the upper X byte.
02:D80E   8   8   STA $06
02:D810   8   8   PLP               ; Restore status.
```

### 02:D811

Negative speed exit.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; Variant three travels left.
```

### 02:D6F8

Final-phase acceleration before the full position step.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP
02:D6F9   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 02:D6FB

Final-phase acceleration before the full position step.

```asm
; Source    M   X   Instruction       Interpretation
02:D6FB  16   8   SEC               ; Start a subtraction with no borrow.
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Read unsigned vertical acceleration from +1E.
02:D701  16   8   SBC $1C           ; Form acceleration minus speed.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Complement and increment to store speed minus acceleration.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; Use the independent high byte for horizontal acceleration.
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; The zero horizontal acceleration preserves X speed.
02:D717  16   8   BRA $02:D78F      ; Share the two-axis integrator. It adds X speed and subtracts Y speed, then restores the saved status.
```

### 02:D611

Post-movement visibility result.

```asm
; Source    M   X   Instruction       Interpretation
02:D611   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 02:D613

Post-movement visibility result.

```asm
; Source    M   X   Instruction       Interpretation
02:D613  16   8   SEC
02:D614  16   8   LDA $05
02:D616  16   8   SBC $1E5D
02:D619  16   8   CLC
02:D61A  16   8   ADC #$0060
02:D61D  16   8   CMP #$01C0        ; The unsigned biased X test accepts camera-relative [-96,352).
02:D620  16   8   BCS $02:D631      ; Outside X clears the submission byte immediately.
02:D622  16   8   SEC
02:D623  16   8   LDA $08
02:D625  16   8   SBC $1E60
02:D628  16   8   CLC
02:D629  16   8   ADC #$0050
02:D62C  16   8   CMP #$0180        ; The Y test accepts [-80,304).
02:D62F  16   8   BCC $02:D65B      ; Inside both axes enters the common submission path.
02:D631  16   8   SEP #$20
```

### 02:D633

Post-movement visibility result.

```asm
; Source    M   X   Instruction       Interpretation
02:D633   8   8   STZ $0E           ; Clear +0E without changing mode in this helper.
02:D635   8   8   RTL
```

### 02:D65B

In-range submission.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; Select 8-bit accumulator and 8-bit indices.
```

### 02:D65D

In-range submission.

```asm
; Source    M   X   Instruction       Interpretation
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set +0E to $81. The ordinary next dispatch clears bit seven, retaining the low bit.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; Use the presentation class chosen from the variant.
02:D665   8   8   BPL $02:D669      ; A negative class would use a fallback. The two checked values are positive.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Dispatch by byte offset in the shared submission table.
```

### 04:D6FB

Two independent gates in the secondary effect service.

```asm
; Source    M   X   Instruction       Interpretation
04:D6FB  16   8   PHP               ; Preserve M16 X8 before switching to byte operations.
04:D6FC  16   8   SEP #$30
```

### 04:D6FE

Two independent gates in the secondary effect service.

```asm
; Source    M   X   Instruction       Interpretation
04:D6FE   8   8   LDA $09CC
04:D701   8   8   BIT #$0F
04:D703   8   8   BNE $04:D713      ; When the low nibble is nonzero, bypass the separate CPU command path.
04:D705   8   8   JSL $04BE35       ; The optional command path also advances the random state.
04:D709   8   8   AND #$01
04:D70B   8   8   TAX
04:D70C   8   8   LDA $B471,X
04:D70F   8   8   JSL $018000       ; Call the command producer. No payload analysis here.
04:D713   8   8   LDA $09CC
04:D716   8   8   BIT $0008
04:D719   8   8   BNE $04:D755      ; Skip the effect request unless $09CC AND three is zero.
```

### 04:D71B

Compute a masked position around the moving origin.

```asm
; Source    M   X   Instruction       Interpretation
04:D71B   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 04:D71D

Compute a masked position around the moving origin.

```asm
; Source    M   X   Instruction       Interpretation
04:D71D  16   8   JSL $04BE35       ; Obtain a changing word.
04:D721  16   8   AND $0004
04:D724  16   8   STA $0004         ; Keep the masked X displacement.
04:D727  16   8   LDA $05
04:D729  16   8   CLC
04:D72A  16   8   ADC $0000
04:D72D  16   8   CLC
04:D72E  16   8   ADC $0004
04:D731  16   8   STA $0000         ; Set absolute scratch X to the current integer X plus signed bias and masked displacement.
04:D734  16   8   JSL $04BE35       ; Repeat the changing-state call for Y.
04:D738  16   8   AND $0006
04:D73B  16   8   STA $0006         ; Keep the masked Y displacement.
04:D73E  16   8   LDA $08
04:D740  16   8   CLC
04:D741  16   8   ADC $0002
04:D744  16   8   CLC
04:D745  16   8   ADC $0006
04:D748  16   8   STA $0002         ; Set scratch Y by the same rule.
04:D74B  16   8   LDA #$0508
04:D74E  16   8   STA $0004         ; Prepare the two parameter bytes for the secondary effect.
04:D751  16   8   JSL $04D6AE       ; The small-pool request returns without affecting the actor's phase.
04:D755  16   8   PLP               ; Restore the status saved before the gate. A bypass reaches PLP with M8.
```

### 04:D756

Effect service return.

```asm
; Source    M   X   Instruction       Interpretation
04:D756  16   8   RTL               ; Return M16 X8 to $07:BC2C.
```

### 04:D6AE

A secondary effect uses the small pool, not another ID $14.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AE  16   8   PHP
04:D6AF  16   8   REP #$10          ; Select 16-bit accumulator and 16-bit indices.
```

### 04:D6B1

A secondary effect uses the small pool, not another ID $14.

```asm
; Source    M   X   Instruction       Interpretation
04:D6B1  16  16   SEP #$20          ; Select 8-bit accumulator and 16-bit indices.
```

### 04:D6B3

A secondary effect uses the small pool, not another ID $14.

```asm
; Source    M   X   Instruction       Interpretation
04:D6B3   8  16   JSL $02D859       ; Request a small slot at $02:D859.
04:D6B7   8  16   BNE $04:D6DE      ; A miss jumps to status restore without retry.
04:D6B9   8  16   INC $0000,X       ; Activate the allocated slot.
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Store small-pool ID two.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X       ; Set the first parameter byte.
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Set the second parameter byte.
04:D6CD   8  16   STZ $0018,X
04:D6D0   8  16   REP #$20
```

### 04:D6D2

A secondary effect uses the small pool, not another ID $14.

```asm
; Source    M   X   Instruction       Interpretation
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X       ; Copy the computed integer X.
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Copy the computed integer Y.
04:D6DE  16  16   PLP               ; Restore saved flags on success or failure.
```

### 04:D6DF

Secondary allocation return.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF  16   8   RTL               ; Return to the outer helper with its word accumulator.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x3/x3-service-04a407.md`
- `docs/enemies/native/review/X3-Escanail.md`

## Open questions

- Static callers establish allocation paths. The actual scenes, controller inputs, random outcomes and slot availability were not replayed. The zero count refers only to direct placements of this family and ID.
- The adjacent $80:FA59 word leads to $80:FB70 and $07:BC3A for ID $15. This controller has no verified parent or child link to that entry. Similar-looking stores of $14 following $02:D859 or $02:D8DE allocate other pools and were excluded.
- Table interpretations cover variants zero through seven supplied by the two callers. The routine does not validate higher indices. Presentation and sound output, frame pacing, unrelated common service internals and a matching managed controller were not verified.
