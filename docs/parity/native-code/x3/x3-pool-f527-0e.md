# X3 — Player action $0C turning burst effects

X3 USA revision 00, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. No direct family-one placement for ID $0E was found. The player lethal-contact action requests a group of eight, followed by five more groups of up to eight if +$B6 is zero. The two sets of starting headings interleave. The first movement uses twice vector X but unscaled Y. Later turns double both components. With uninterrupted updates, turns occur after movement visits 1, 3, 6, 10, 15, 21, 28, 36, 45 and 55. The lifetime expires on visit 64 before the next turn at 66. The script service runs twice per active movement visit. A normal timeout clears the header before the final submission attempt. Queue fullness alone leaves the in-range flag set. This distinction matters when comparing visible effects with active slots.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$00 | 1 | Activity byte. A request increments an empty slot to one. During restricted updates only bit-seven slots run their controller. | `04:92F7`, `80:DB0F`, `80:DB34`, `80:DB38`, `02:D92A` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$01 | 1 | Even mode. Zero initializes and two runs the active handler. Clearing the slot zeros both leading bytes. | `01:F711`, `01:F729`, `02:D92A` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$03 | 1 | Elapsed active visits in this interval. Increment before comparing and reset on each turn. | `01:F72F`, `01:F779`, `01:F781` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$05 | 2 | Integer X copied from the player and later compared with camera X. Fraction is separate at +$04. | `04:930B`, `02:D639` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$08 | 2 | Integer Y copied from the player and later compared with camera Y. Fraction is separate at +$07. | `04:9310`, `02:D648` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$0A | 1 | Local effect selector $0E, doubled in both dispatch paths. | `04:92FC`, `80:DB17`, `80:DB3E` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$0B | 1 | Input ordinal 0..15 becomes a heading byte. Stored heading increases by two per turn with only its low five bits used for lookup. | `04:9304`, `01:F743`, `01:F748`, `01:F783`, `01:F785`, `01:F787` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$0C | 1 | Interval length. Starts at one and increases by one per turn. | `01:F733`, `01:F77B`, `01:F77F` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$0D | 1 | Lifetime of 64 active visits when continuously admitted and in range. Initialization does not decrement it. | `01:F741`, `01:F7A2` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$0E | 1 | Submission status. Zero rejects the effect. $81 is set before the queue-capacity check, including the final in-range submission after timeout. | `80:DB15`, `02:D658`, `02:D65F`, `01:F71A` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$11 | 1 | Flags $32 at initialization. | `01:F761` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$12 | 1 | Queue selector zero. | `01:F72D`, `02:D663` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$13 | 1 | Script countdown visited twice per movement update. | `04:B94E`, `01:F772`, `01:F79E` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$16 | 1 | Assembly $1D. | `01:F765` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$18 | 1 | Attribute cleared by the initializer. | `01:F72B` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$1A | 2 | Signed speed in 1/256 pixel units, twice the vector X word on every load. | `01:F753`, `01:F794` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$1C | 2 | Signed upward speed. First movement uses the raw Y word, later movements use twice the selected word. | `01:F759`, `01:F79A` |
| Effect $0E at D = $1818 + $20*n, n=0..39 | +$1E | 2 | Both bytes cleared at setup. The selected integrator uses constant velocity between turns. | `01:F75B` |
| ROM, ordinary data bank $06 | $D8CE | 16 | Heading byte table. Ordinals 0..7 give 4*i, ordinals 8..15 give 4*(i-8)+2. | `01:F745` |
| ROM, ordinary data bank $06 | $E18E | 128 | 32 signed X,Y word pairs. Index zero is (0,512), eight is (512,0), sixteen is (0,-512) and twenty-four is (-512,0). | `01:F74F`, `01:F756`, `01:F790`, `01:F796` |
| Player D = $09D8 | +$B6 | 1 | Nonzero suppresses the allocation loop for both the initial and later requests. | `04:92EA` |
| Player D = $09D8 | +$8B | 1 | Repeat timer. A 160 start yields requests at values 160,128,96,64 and 32. | `04:92E3`, `04:9326`, `04:9338` |
| Absolute scratch | $0000 | 1 | Ordinal base zero for the initial request and eight for later requests. Distinct from the activity byte at direct-page offset zero. | `04:92E5`, `04:9301`, `04:9332` |
| Shared low WRAM | $1F29 | 1 | Effect restriction byte. Action $0C clears this before the first request. | `04:92D4`, `80:DA16` |
| Shared low WRAM | $00E9 | 1 | Number of addresses already enqueued for group zero. Capacity 32. | `02:D68F`, `02:D6A0` |
| Shared low WRAM | $0740 | 64 | Group-zero queue of 32 two-byte direct-page addresses. | `02:D69B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F543` | `F5 F5` | `80` | `80:F5F5` | `80:DB1B` | One shared bank $80 word, also used by the restricted call at $80:DB42. |
| `80:F5F6` | `11 F7 01` | encoded | `01:F711` | `80:F5F5` | Three-byte operand of the effect bridge. |
| `01:F723` | `27 F7` | `01` | `01:F727` | `01:F713` | Set up initial heading and lifetime. |
| `01:F725` | `6E F7` | `01` | `01:F76E` | `01:F713` | Move and turn. |
| `01:F717` | `36 D6 02` | encoded | `02:D636` | `01:F716` | Common submission service. |
| `01:F71F` | `28 D9 02` | encoded | `02:D928` | `01:F71E` | Clear an offscreen or rejected record. |
| `01:F76A` | `67 B9 04` | encoded | `04:B967` | `01:F769` | Select the initial script. |
| `01:F76F` | `8E D7 02` | encoded | `02:D78E` | `01:F76E` | Signed two-axis movement. |
| `01:F773` | `4A B9 04` | encoded | `04:B94A` | `01:F772` | First script clock visit. |
| `01:F79F` | `4A B9 04` | encoded | `04:B94A` | `01:F79E` | Second script clock visit. |
| `01:F7A7` | `28 D9 02` | encoded | `02:D928` | `01:F7A6` | Timeout clears the active header before the submission tail. |
| `02:D66C` | `8F D6` | `02` | `02:D68F` | `02:D669` | Program-bank word for the zero selector used here. |
| `80:DA1C` | `2C DB` | `80` | `80:DB2C` | `80:DA1B` | Restricted pass. |
| `80:DA21` | `07 DB` | `80` | `80:DB07` | `80:DA20` | Ordinary pass. |
| `04:92F2` | `59 D8 02` | encoded | `02:D859` | `04:92F1` | Reserve one effect record. |
| `04:9336` | `E8 92` | `04` | `04:92E8` | `04:9335` | Repeated request of ordinals fifteen down to eight. |
| `80:F543` | `F5 F5` | `80` | `80:F5F5` | `80:DB42` | Restricted effect scan uses the same word at $F527 + 2 * $0E when the slot activity bit seven is set. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB07

Visit the ordinary 32-byte effect pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818        ; First slot at $1818.
80:DB0C  16   8   TCD
80:DB0D  16   8   SEP #$30          ; Force A and index registers to bytes for each slot.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Skip unused records.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear previous submission bit seven.
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A             ; Double ID $0E to byte index $1C.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Read a word in the program bank at $F527 + $1C.
80:DB1E   8   8   REP #$21
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020        ; Step by $20.
80:DB24  16   8   CMP #$1D18
80:DB27  16   8   BCC $80:DB0C      ; Stop before $1D18, covering 40 slots.
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

Perform the restricted effect scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818
80:DB31  16   8   TCD
80:DB32  16   8   SEP #$30          ; Set both widths to eight.
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F      ; Skip inactive slots.
80:DB38   8   8   BPL $80:DB47      ; The controller runs only when bit seven is set in the activity byte.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E           ; Clear bit seven of the submission byte before dispatch.
80:DB3E   8   8   LDA $0A
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Use the same effect directory as the ordinary scan.
80:DB45   8   8   BRA $80:DB4F      ; Skip passive processing.
```

### 80:F5F5

Bridge effect $0E to the bank $01 handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F5F5   8   8   JSL $01F711       ; Both pool passes call this target.
80:F5F9   8   8   RTS               ; Return to the slot loop.
```

### 01:F711

Dispatch and submit, then test the submission status.

```asm
; Source    M   X   Instruction       Interpretation
01:F711   8   8   LDX $01           ; Use mode +$01 directly as a byte offset.
01:F713   8   8   JSR ($F723,X)     ; The two valid words are at $01:F723 and $01:F725.
01:F716   8   8   JSL $02D636       ; Submit after either state returns.
01:F71A   8   8   LDA $0E
01:F71C   8   8   BNE $01:F722      ; Any nonzero +$0E retains the current slot header.
01:F71E   8   8   JML $02D928       ; A zero status tail-calls the ordinary clear service.
```

### 01:F722

Return from the common submission test.

```asm
; Source    M   X   Instruction       Interpretation
01:F722   8   8   RTL               ; Return to the bank $80 bridge.
```

### 02:D859

Allocate a small effect record.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Use the same pool bounded by $1818 and $1D18.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; Require a zero leading word, testing activity and mode together.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by $20.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Scan all 40 slots.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Failure returns one with byte A and word indexes.
02:D872   8  16   RTL
```

### 02:D8C1

Return a free slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force Z and byte A, keeping X and Y wide.
02:D8C3   8  16   RTL
```

### 02:D928

Clear active state.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Zero activity and mode.
02:D92C  16   8   STZ $02           ; Zero substate and phase counter.
02:D92E  16   8   STZ $0E           ; Clear status and script marker bytes.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 80:DB47

Resubmit a passive restricted effect when marked.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; Bit seven clear skips the call.
80:DB4B   8   8   JSL $02D636       ; Repeat submission without advancing the controller.
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Advance 32 bytes.
80:DB55  16   8   CMP #$1D18
80:DB58  16   8   BCC $80:DB31      ; Stop before $1D18.
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 01:F727

Initialize the turning interval and select the lifetime path.

```asm
; Source    M   X   Instruction       Interpretation
01:F727   8   8   LDA #$02
01:F729   8   8   STA $01           ; Enable active mode two for the next visit.
01:F72B   8   8   STZ $18
01:F72D   8   8   STZ $12           ; Select submission group zero.
01:F72F   8   8   STZ $03           ; Start the interval counter at zero.
01:F731   8   8   LDA #$01
01:F733   8   8   STA $0C           ; First interval lasts one active visit.
01:F735   8   8   LDA $0B
01:F737   8   8   CMP #$08          ; Compare parameter with eight.
01:F739   8   8   BRA $01:F73F      ; This branch is unconditional despite the preceding comparison. Both parameter groups take the 64-count path.
```

### 01:F73B

Identify the skipped lifetime alternative.

```asm
; Source    M   X   Instruction       Interpretation
01:F73B   8   8   LDA #$20          ; The normal initializer jumps over this 32-count load.
01:F73D   8   8   BRA $01:F741      ; If entered separately, the branch would join the common store.
```

### 01:F73F

Choose the first vector and initialize script zero.

```asm
; Source    M   X   Instruction       Interpretation
01:F73F   8   8   LDA #$40
01:F741   8   8   STA $0D           ; Write a lifetime of 64, independent of the original parameter.
01:F743   8   8   LDX $0B           ; Use the raw parameter as a byte index.
01:F745   8   8   LDA $D8CE,X       ; Read one of sixteen headings from $06:D8CE on the observed caller path.
01:F748   8   8   STA $0B           ; Overwrite the parameter with the heading.
01:F74A   8   8   ASL A
01:F74B   8   8   ASL A
01:F74C   8   8   TAX               ; Heading times four is a byte offset into signed word pairs.
01:F74D   8   8   REP #$20
01:F74F  16   8   LDA $E18E,X
01:F752  16   8   ASL A
01:F753  16   8   STA $1A           ; Initial horizontal speed is twice the X word.
01:F755  16   8   ASL A             ; The extra shift changes A only. The following load overwrites it.
01:F756  16   8   LDA $E190,X
01:F759  16   8   STA $1C           ; Initial upward speed is the unscaled Y word.
01:F75B  16   8   STZ $1E           ; Zero both acceleration bytes.
01:F75D  16   8   SEP #$20
01:F75F   8   8   LDA #$32
01:F761   8   8   STA $11           ; Set flags $32.
01:F763   8   8   LDA #$1D
01:F765   8   8   STA $16           ; Select assembly $1D.
01:F767   8   8   LDA #$00
01:F769   8   8   JSL $04B967       ; Choose script zero. Position is unchanged on this visit.
01:F76D   8   8   RTS
```

### 01:F76E

Integrate, advance the script twice and turn at increasing intervals.

```asm
; Source    M   X   Instruction       Interpretation
01:F76E   8   8   JSL $02D78E       ; Move first using the previous velocity.
01:F772   8   8   JSL $04B94A       ; First script service call.
01:F776   8   8   LDA $03
01:F778   8   8   INC A
01:F779   8   8   STA $03           ; Store the incremented interval counter.
01:F77B   8   8   CMP $0C
01:F77D   8   8   BCC $01:F79E      ; Unsigned count below threshold skips the turn but still reaches the second script call.
01:F77F   8   8   INC $0C           ; Lengthen the next interval by one visit.
01:F781   8   8   STZ $03           ; Restart the elapsed count.
01:F783   8   8   INC $0B
01:F785   8   8   INC $0B           ; The two increments add two to the stored heading.
01:F787   8   8   LDA $0B
01:F789   8   8   AND #$1F          ; Wrap only the lookup index to five bits. The stored byte keeps its high bits.
01:F78B   8   8   ASL A
01:F78C   8   8   ASL A
01:F78D   8   8   TAX               ; Use a four-byte vector stride.
01:F78E   8   8   REP #$20
01:F790  16   8   LDA $E18E,X
01:F793  16   8   ASL A
01:F794  16   8   STA $1A           ; Double the horizontal component.
01:F796  16   8   LDA $E190,X
01:F799  16   8   ASL A
01:F79A  16   8   STA $1C           ; From the first turn onward also double the vertical component.
01:F79C  16   8   SEP #$20
01:F79E   8   8   JSL $04B94A       ; Second script call on both branches.
01:F7A2   8   8   DEC $0D           ; Decrement once per active visit.
01:F7A4   8   8   BNE $01:F7AA
01:F7A6   8   8   JSL $02D928       ; At zero clear the header, then return to the unconditional submission at $01:F716.
01:F7AA   8   8   RTS
```

### 02:D636

Reject positions outside camera-relative bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Take integer X relative to the camera.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject when unsigned (X difference + 32) modulo 65536 is at least 320.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Take integer Y relative to the camera.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept only when the corresponding Y value is below 288.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Rejection returns status zero.
02:D65A   8   8   RTL
```

### 02:D65B

Mark an in-range effect and select its queue.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81 before testing queue capacity.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; This effect cleared selector +$12 at initialization.
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Select the first queue handler via a program-bank word.
```

### 04:B94A

Check why two script calls matter.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30          ; Force both widths to bytes while preserving the caller flags and bank.
04:B94E   8   8   DEC $13           ; Decrement the script countdown on each entry.
04:B950   8   8   BNE $04:B9AF      ; Only a zero result enters the script step.
```

### 02:D68F

Attempt to enqueue the effect in group zero.

```asm
; Source    M   X   Instruction       Interpretation
02:D68F   8   8   LDA $00E9
02:D692   8   8   CMP #$20
02:D694   8   8   BCS $02:D6A3      ; Unsigned count 32 or greater drops the queue insertion without clearing status $81.
02:D696   8   8   ASL A             ; Double the element count to get a byte offset.
02:D697   8   8   TAX
02:D698   8   8   REP #$20
02:D69A  16   8   TDC
02:D69B  16   8   STA $0740,X       ; Append the two-byte slot address.
02:D69E  16   8   SEP #$20
02:D6A0   8   8   INC $00E9         ; Increment only after insertion.
02:D6A3   8   8   RTL
```

### 80:DA16

Select the restricted pass when effects are held.

```asm
; Source    M   X   Instruction       Interpretation
80:DA16   8   8   LDX $1F29
80:DA19   8   8   BEQ $80:DA20      ; Zero selects ordinary processing.
80:DA1B   8   8   JSR $DB2C         ; Otherwise use the restricted pass.
80:DA1E   8   8   BRA $80:DA23
```

### 80:DA20

Choose ordinary processing.

```asm
; Source    M   X   Instruction       Interpretation
80:DA20   8   8   JSR $DB07         ; Run all active effects.
```

### 04:92C8

Prepare the player action $0C burst.

```asm
; Source    M   X   Instruction       Interpretation
04:92C8   8   8   STZ $1F25
04:92CB   8   8   STZ $1F26
04:92CE   8   8   STZ $1F27
04:92D1   8   8   STZ $1F28
04:92D4   8   8   STZ $1F29         ; Clear the effect restriction together with the surrounding six restrictions.
04:92D7   8   8   STZ $1F2A
04:92DA   8   8   STZ $1F2B
04:92DD   8   8   LDA #$3C
04:92DF   8   8   STA $4F           ; Set the independent step delay to 60.
04:92E1   8   8   LDA #$A0
04:92E3   8   8   STA $8B           ; Load 160 before the repeat substate.
04:92E5   8   8   STZ $0000         ; Initial group uses ordinal base zero and falls directly into the allocator loop.
```

### 04:92E8

Request up to eight small effects in descending ordinal order.

```asm
; Source    M   X   Instruction       Interpretation
04:92E8   8   8   REP #$10          ; Set word indexes before loading the loop counter.
04:92EA   8  16   LDA $B6
04:92EC   8  16   BNE $04:9318      ; Player +$B6 nonzero skips the entire group.
04:92EE   8  16   LDY #$0007        ; Y starts at seven.
04:92F1   8  16   JSL $02D859       ; Allocator preserves Y.
04:92F5   8  16   BNE $04:9318      ; Failure aborts the remainder without undoing earlier allocations.
04:92F7   8  16   INC $0000,X       ; New activity becomes one in a zero slot.
04:92FA   8  16   LDA #$0E
04:92FC   8  16   STA $000A,X       ; Assign ID $0E in this pool.
04:92FF   8  16   TYA
04:9300   8  16   CLC
04:9301   8  16   ADC $0000         ; Add scratch base zero or eight to low Y.
04:9304   8  16   STA $000B,X       ; Store the input ordinal.
04:9307   8  16   REP #$20
04:9309  16  16   LDA $05
04:930B  16  16   STA $0005,X       ; Copy the integer player X word only.
04:930E  16  16   LDA $08
04:9310  16  16   STA $0008,X       ; Copy integer Y only.
04:9313  16  16   SEP #$20
04:9315   8  16   DEY
04:9316   8  16   BPL $04:92F1      ; Include ordinal zero, then stop when word Y wraps negative.
04:9318   8  16   SEP #$10          ; Both success and failure restore byte indexes.
04:931A   8   8   RTS
```

### 04:931B

Test the repeated burst schedule before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
04:931B   8   8   DEC $4F
04:931D   8   8   BNE $04:9326      ; The separate delay does not gate the repeat test.
04:931F   8   8   LDA #$03
04:9321   8   8   STA $4F           ; Reload that delay to three.
04:9323   8   8   JSR $B4C0
04:9326   8   8   LDA $8B
04:9328   8   8   CMP #$01
04:932A   8   8   BCC $04:9338      ; Skip the request at zero.
04:932C   8   8   AND #$1F
04:932E   8   8   BNE $04:9338      ; Request at nonzero multiples of 32.
04:9330   8   8   LDA #$08
04:9332   8   8   STA $0000         ; Repeated groups all start with ordinal base eight.
04:9335   8   8   JSR $92E8         ; Enter after the base-zero store.
04:9338   8   8   DEC $8B           ; Decrement the timer only after testing.
04:933A   8   8   BNE $04:9352
04:933C   8   8   LDA #$06
04:933E   8   8   STA $03           ; On reaching zero select player substate six.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x3/x3-service-04a89d.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-gravity-beetle.md`

## Open questions

- These are static upper bounds. The 40 effect slots, capacity of the selected queue, player state, camera rejection and restricted passes determine actual counts and timing. No live trace or replay was performed.
- Initial position stores cover integer words only. Residual fractional state and slot reuse depend on earlier service calls. Data reads use the usual DB $06 and the bank $80 LoROM code mirror.
- A skipped load of 32 is documented for contrast with the unconditional branch. No alternate caller reaching that load is established. Other pools using ID $0E have independent directories.
