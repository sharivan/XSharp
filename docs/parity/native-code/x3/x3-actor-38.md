# X3 — Alternating moving walls and vertical terrain updates

Static X3 USA analysis, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The type 3 directory word for $38 points to $80:FC1F, which calls $05:BBE6. The only supplied placement is stage $0A, decimal package 10, record 32 at (2360,1727), subtype zero, match zero and flags zero. One source can generate a chain of up to five actors. Each successful successor starts 128 pixels higher, offset 144 horizontally from the saved origin, moving the other way. One allocation attempt is consumed even on failure. The controller requests vertical foreground runs during movement and uses separate final selectors. Only generation zero sets the shared completion bit on the normal finish. An early stop skips the final patch. This describes the logic, without assigning an unverified enemy name.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Main actor direct page | +$00 | 1 | Nonzero selects a slot on the ordinary pass. The allocator tests the entire leading word and the child creator increments the low byte to claim a free record. | `80:DCC8`, `02:D8AC`, `05:BD67` |
| Main actor direct page | +$01 | 1 | Primary offset. Zero initializes, two runs active work and four retires. Setting four before patch selection distinguishes the normal finish from an early retirement. | `05:BBE6`, `05:BBFB`, `05:BC0C`, `05:BD04`, `05:BD46`, `05:BDB9` |
| Main actor direct page | +$02 | 1 | An incoming nonzero marker preserves the child generation. Setup clears the byte for use as offsets zero, two and four in the active phase table. | `05:BC0E`, `05:BC14`, `05:BC4A`, `05:BC77`, `05:BCF4`, `05:BD77` |
| Main actor direct page | +$04 | 3 | Fractional X followed by the integer word at +$05. The movement helper adds the signed half-pixel step using a low word and a high correction. | `02:D7F6`, `02:D7FA`, `02:D806`, `02:D80E`, `05:BC98` |
| Main actor direct page | +$08 | 2 | Integer Y. The successor starts 128 pixels above this Y. The terrain patch starts 56 pixels above it. | `05:BC65`, `05:BD39`, `05:BD3B`, `05:BD96`, `05:BD99` |
| Main actor direct page | +$0A | 1 | ID $38 for both the root and every successful successor. The dispatch treats this as an index and doubles it. | `80:DD20`, `80:DD22`, `05:BD6C` |
| Main actor direct page | +$0B | 1 | Subtype zero moves right. A nonzero value moves left. A child receives the source subtype XOR one, alternating zero and one on the supplied route. | `05:BC2C`, `05:BCCA`, `05:BD50`, `05:BD7A`, `05:BD7C`, `05:BD7E` |
| Main actor direct page | +$12 | 1 | Display offset six. The in-margin path of $02:D611 indexes the program-bank word at $02:D672 and enters $02:D6CE. | `05:BC04`, `05:BC46` |
| Main actor direct page | +$1A | 2 | Signed horizontal step in 1/256-pixel units, +128 or -128. This path has no vertical integration call. | `05:BC28`, `05:BC3B`, `02:D7F8` |
| Main actor direct page | +$20 | 2 | Descriptor offset $C5DE in the inherited data bank. The first four bytes under DBR $06 are signed center offsets 54 and zero with half sizes 64 and 68. | `05:BC1A`, `05:BC1D`, `05:BCDC` |
| Main actor direct page | +$22 | 4 | Prior integer X and Y at +$22 and +$24. The rider transfer uses these exact words after movement. | `80:DD14`, `80:DD18`, `04:C085`, `04:C091` |
| Main actor direct page | +$2C | 1 | Reset to $80 before the first player test. Bit zero set by the vertical contact case enables the rider transfer. Distinct from absolute patch scratch $002C. | `05:BCDA`, `04:DD86`, `05:BCE7`, `05:BCE9` |
| Main actor direct page | +$34 | 1 | Sixty eligible movement calls until one allocation attempt. Generation four does not decrement the timer. | `05:BC73`, `05:BC84`, `05:BC8A`, `05:BC8E` |
| Main actor direct page | +$35 | 1 | Generation zero belongs to the ordinary root. Each allocation stores its predecessor plus one, giving a maximum of five members from an initialized zero. Only zero sets the shared bit on ordinary completion. | `05:BC12`, `05:BC5B`, `05:BC80`, `05:BCF9`, `05:BD6F`, `05:BD72` |
| Main actor direct page | +$36 | 2 | Integer origin X captured before movement and used for both the endpoint and signed child placement. With the supplied root, ideal origins alternate between 2360 and 2504 at Y values 1727, 1599, 1471, 1343 and 1215. | `05:BC21`, `05:BC9A`, `05:BD85`, `05:BD8D` |
| Main actor direct page | +$38 | 2 | Last running patch X. A difference of at least sixteen in ordinary coordinates refreshes it. Distance zero from the initial origin bypasses this interval check. | `05:BC23`, `05:BC9C`, `05:BCB0`, `05:BCBF` |
| Main actor direct page | +$3A | 1 | One-attempt latch. The increment is outside the allocator and runs even after failure. | `05:BC16`, `05:BC86`, `05:BC93` |
| Low WRAM mirror | $1F53 | 1 | Shared bit zero. It blocks initialization, permits early retirement at the fixed player-height threshold and is set by the ordinary generation-zero finish. No stage-independent name is assumed. | `05:BBF2`, `05:BBF5`, `05:BCFF`, `05:BDA4` |
| Low WRAM mirror | $09E0 | 2 | Integer player Y for both the relative activation threshold and the fixed early-stop threshold. The latter is $06AF rather than an offset from each successor. | `05:BC61`, `05:BDAD`, `05:BDB0` |
| Low WRAM mirror | $0A04 | 1 | The low two current contact bits are tested only on the action-range branch of the damage check. Either can admit the request. | `05:BD17`, `05:BD1A`, `05:BD1C` |
| Low WRAM mirror | $0A36 | 1 | The fallback condition requires both low bits. It is evaluated outside the special action range and when the current-bit test fails. | `05:BD1E`, `05:BD21`, `05:BD23` |
| Low WRAM mirror | $09FE | 1 | Raw damage $7F passed to the separate damage service, subject to its adjustments. No additional actor-local overlap condition appears inside the predicate. | `05:BD29`, `05:BD2C` |
| Low WRAM mirror | $002C | 4 | Patch origin X and Y in integer world coordinates. Vertical commands use Y minus 56 through Y plus 56 in sixteen-pixel increments. | `05:BD35`, `05:BD3E`, `02:C496`, `02:C49F` |
| Data bank $06 | $E3A1 | 5 | The common row at $E28E plus 5 times ($38 minus 1) supplies group $98, lookup key $BE, contact one, initial HP five and receiver $0E. The local $7F request is independent of this contact field. | `05:BBFE`, `05:BD29` |
| Patch directory in bank $05 | $E74D | 2 | Stage $0A displacement $0082 relative to $E739. Its row begins at $E7BB. The following displacement $00AA provides room for twenty two-byte entries before the next row. | `02:C426`, `02:C42F`, `02:C433` |
| Patch records in bank $05 | $EE29 | 27 | Three adjacent nine-byte descriptors at $EE29, $EE32 and $EE3B. Each has a foreground header, one $91 command for eight vertical cells, zero coordinate offsets, a relative source word and a terminator. | `02:C433`, `02:C473`, `02:C47A`, `02:C496`, `02:C49F`, `02:C4A8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA9F` | `1F FC` | `80` | `80:FC1F` | `80:DD24` | ID $38 uses slot $80:FA9F, a same-bank bridge word at $FA2F plus $70. |
| `80:FC20` | `E6 BB 05` | encoded | `05:BBE6` | `80:FC1F` | The bridge encodes a long call to $05:BBE6, then returns with RTS. |
| `05:BBEC` | `F2 BB` | `05` | `05:BBF2` | `05:BBE8` | Offset $00 selects initialization or early refusal. |
| `05:BBEE` | `46 BC` | `05` | `05:BC46` | `05:BBE8` | Offset $02 selects display and active phase dispatch. |
| `05:BBF0` | `56 BC` | `05` | `05:BC56` | `05:BBE8` | Offset $04 selects record cleanup. |
| `05:BC50` | `5B BC` | `05` | `05:BC5B` | `05:BC4C` | Offset $00 selects player-height admission. |
| `05:BC52` | `7A BC` | `05` | `05:BC7A` | `05:BC4C` | Offset $02 selects movement and child scheduling. |
| `05:BC54` | `F7 BC` | `05` | `05:BCF7` | `05:BC4C` | Offset $04 selects normal finish. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Actor position snapshot. |
| `05:BBFF` | `5C E1 02` | encoded | `02:E15C` | `05:BBFE` | Common record setup. |
| `05:BC42` | `67 B9 04` | encoded | `04:B967` | `05:BC41` | Initial script selector. |
| `05:BC47` | `11 D6 02` | encoded | `02:D611` | `05:BC46` | Display submission. |
| `05:BC57` | `17 D9 02` | encoded | `02:D917` | `05:BC56` | Linked slot cleanup. |
| `05:BC7B` | `A2 BD` | `05` | `05:BDA2` | `05:BC7A` | Fixed-height stop gate. |
| `05:BC91` | `5F BD` | `05` | `05:BD5F` | `05:BC90` | One successor attempt. |
| `05:BD62` | `A7 D8 02` | encoded | `02:D8A7` | `05:BD61` | First-free main actor allocator. |
| `05:BCC2` | `31 BD` | `05` | `05:BD31` | `05:BCC1` | Running terrain request. |
| `05:BCC7` | `F3 D7 02` | encoded | `02:D7F3` | `05:BCC6` | Fractional X step. |
| `05:BCDD` | `5A DD 04` | encoded | `04:DD5A` | `05:BCDC` | Vertical and horizontal contact response. |
| `05:BCE1` | `0A BD` | `05` | `05:BD0A` | `05:BCE0` | Local crush predicate. |
| `05:BCE4` | `30 CA 04` | encoded | `04:CA30` | `05:BCE3` | Secondary overlap flags. |
| `05:BCEE` | `7F C0 04` | encoded | `04:C07F` | `05:BCED` | Rider displacement. |
| `05:BD07` | `31 BD` | `05` | `05:BD31` | `05:BD06` | Terminal terrain request. |
| `05:BD2D` | `65 D0 04` | encoded | `04:D065` | `05:BD2C` | Player damage entry. |
| `05:BD5B` | `11 C4 02` | encoded | `02:C411` | `05:BD5A` | Stage patch interpreter. |
| `05:E7C3` | `29 EE` | `05` | `05:EE29` | `02:C433` | Stage $0A selector 4 addresses the running foreground command. DBR is set to $05 by the interpreter. |
| `05:E7C5` | `32 EE` | `05` | `05:EE32` | `02:C433` | Stage $0A selector 5 addresses the subtype-zero terminal foreground command. DBR is set to $05 by the interpreter. |
| `05:E7C7` | `3B EE` | `05` | `05:EE3B` | `02:C433` | Stage $0A selector 6 addresses the nonzero-subtype terminal foreground command. DBR is set to $05 by the interpreter. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCC0

Scan the normal main-actor records in increasing address order.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Start with the direct page at $0D18.
80:DCC5  16   8   TCD               ; Install the current slot.
80:DCC6  16   8   SEP #$30          ; Force byte registers before its work.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip a zero status byte.
80:DCCC   8   8   JSR $DD10         ; Run the snapshot and dispatch routine.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A change to the shared gate switches to the alternate path.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Add the $40-byte stride.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Repeat below $10D8, giving fifteen possible slots.
80:DCDF  16   8   SEP #$30          ; Restore byte widths.
80:DCE1   8   8   RTS
```

### 80:DD10

Save the integer position and select the actor ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save X in +$22 for the later player displacement.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save Y in +$24.
80:DD1A  16   8   SEP #$20          ; The alternate entry starts here and skips the snapshot.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear display bit 7.
80:DD20   8   8   LDA $0A           ; Load the actor ID at +$0A.
80:DD22   8   8   ASL A             ; Double $38 to byte offset $70.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Read the word in the current program bank at $80:FA9F.
```

### 80:FC1F

Bridge from bank $80 to the controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FC1F   8   8   JSL $05BBE6       ; Long call with the actor record as direct page.
80:FC23   8   8   RTS               ; Return through the near frame of the dispatcher.
```

### 05:BBE6

Dispatch the primary mode using byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
05:BBE6   8   8   LDX $01           ; Load an even byte offset from +$01.
05:BBE8   8   8   JSR ($BBEC,X)     ; Use the three bank-five words at $BBEC through $BBF1.
```

### 05:BBEB

Return to the dispatch bridge.

```asm
; Source    M   X   Instruction       Interpretation
05:BBEB   8   8   RTL               ; The ordinary path returns in byte mode. The cleanup helper leaves X16, which does not affect RTL.
```

### 05:BBF2

Reject startup after the shared bit is set.

```asm
; Source    M   X   Instruction       Interpretation
05:BBF2   8   8   LDA $1F53
05:BBF5   8   8   BIT #$01          ; Test bit zero only.
05:BBF7   8   8   BEQ $05:BBFE      ; Clear enters initialization.
05:BBF9   8   8   LDA #$04
05:BBFB   8   8   STA $01           ; Set chooses mode four. Actual slot cleanup is deferred to the next primary dispatch.
05:BBFD   8   8   RTS
```

### 05:BBFE

Initialize a root or preserve an explicitly marked successor.

```asm
; Source    M   X   Instruction       Interpretation
05:BBFE   8   8   JSL $02E15C       ; The shared initializer uses a five-byte row, clears motion and returns A8 and X8.
05:BC02   8   8   LDA #$06
05:BC04   8   8   STA $12           ; Select display offset six.
05:BC06   8   8   LDA #$01
05:BC08   8   8   STA $30           ; Set the actor inhibit byte to one.
05:BC0A   8   8   LDA #$02
05:BC0C   8   8   STA $01           ; Explicitly select active mode two.
05:BC0E   8   8   LDA $02
05:BC10   8   8   BNE $05:BC14      ; A nonzero incoming +$02 preserves the supplied generation.
05:BC12   8   8   STZ $35           ; Otherwise set generation zero.
05:BC14   8   8   STZ $02           ; Consume the marker and start at phase zero.
05:BC16   8   8   STZ $3A           ; Clear the one-attempt latch.
05:BC18   8   8   REP #$20
05:BC1A  16   8   LDA #$C5DE
05:BC1D  16   8   STA $20           ; Install the descriptor word $C5DE.
05:BC1F  16   8   LDA $05
05:BC21  16   8   STA $36           ; Save integer X as the immutable origin.
05:BC23  16   8   STA $38           ; Initialize the last patch X to the same value.
05:BC25  16   8   LDA #$0080
05:BC28  16   8   STA $1A           ; Default to positive $0080 in 1/256-pixel units.
05:BC2A  16   8   SEP #$20
05:BC2C   8   8   LDA $0B
05:BC2E   8   8   BNE $05:BC36      ; Any nonzero subtype instead takes the negative branch.
05:BC30   8   8   LDA #$40
05:BC32   8   8   TSB $11           ; Subtype zero sets facing bit 6.
05:BC34   8   8   BRA $05:BC3F      ; Join selector setup.
```

### 05:BC36

Install negative velocity for a nonzero subtype.

```asm
; Source    M   X   Instruction       Interpretation
05:BC36   8   8   REP #$20
05:BC38  16   8   LDA #$FF80
05:BC3B  16   8   STA $1A           ; Write $FF80, or minus half a pixel per movement call. This branch does not explicitly clear the facing bit.
05:BC3D  16   8   SEP #$20
```

### 05:BC3F

Set the initial script.

```asm
; Source    M   X   Instruction       Interpretation
05:BC3F   8   8   LDA #$01
05:BC41   8   8   JSL $04B967       ; Request selector one. The helper preserves status.
05:BC45   8   8   RTS
```

### 05:BC46

Submit the display before phase work.

```asm
; Source    M   X   Instruction       Interpretation
05:BC46   8   8   JSL $02D611       ; Test camera margins and submit the actor when admitted. The return value is not a gate on physical motion.
05:BC4A   8   8   LDX $02           ; Read +$02 after the display call.
05:BC4C   8   8   JSR ($BC50,X)     ; Call the waiting, moving or final phase through a program-bank word.
05:BC4F   8   8   RTS
```

### 05:BC56

Release the actor and its optional event link.

```asm
; Source    M   X   Instruction       Interpretation
05:BC56   8   8   JSL $02D917       ; Cleanup clears a nonzero linked activation byte via bank $7E and zeros slot words at +$00, +$02 and +$0E. It returns with X16.
```

### 05:BC5A

Finish the cleanup branch.

```asm
; Source    M   X   Instruction       Interpretation
05:BC5A   8  16   RTS               ; Return to the primary RTL with A8 and X16.
```

### 05:BC5B

Let successors bypass the root player-height gate.

```asm
; Source    M   X   Instruction       Interpretation
05:BC5B   8   8   LDA $35
05:BC5D   8   8   BNE $05:BC6F      ; Nonzero generation always enters the timer setup.
05:BC5F   8   8   REP #$20
05:BC61  16   8   LDA $09E0
05:BC64  16   8   SEC
05:BC65  16   8   SBC $08           ; Compute integer player Y minus actor Y.
05:BC67  16   8   CMP #$0040        ; Compare the wrapped word difference with 64.
05:BC6A  16   8   SEP #$20          ; Narrow A without altering the preceding sign result.
05:BC6C   8   8   BMI $05:BC6F      ; Enter when the difference minus 64 has its sign bit set. For the placed root at ordinary stage coordinates, Y below 1791 numerically admits the player. Equality waits.
05:BC6E   8   8   RTS
```

### 05:BC6F

Arm movement without consuming a timer count.

```asm
; Source    M   X   Instruction       Interpretation
05:BC6F   8   8   SEP #$20
05:BC71   8   8   LDA #$3C
05:BC73   8   8   STA $34           ; Load the byte timer with 60.
05:BC75   8   8   LDA #$02
05:BC77   8   8   STA $02           ; Select phase two for a later active call.
05:BC79   8   8   RTS
```

### 05:BC7A

Check for early termination before counting, patching or moving.

```asm
; Source    M   X   Instruction       Interpretation
05:BC7A   8   8   JSR $BDA2         ; Call the shared-bit and player-height test.
05:BC7D   8   8   BCC $05:BC80      ; Carry clear admits the movement work.
05:BC7F   8   8   RTS               ; Carry set returns directly. This path never requests a terminal patch.
```

### 05:BDA2

Stop an active actor only when both conditions hold.

```asm
; Source    M   X   Instruction       Interpretation
05:BDA2   8   8   SEP #$20
05:BDA4   8   8   LDA $1F53
05:BDA7   8   8   BIT #$01          ; Mask shared bit zero.
05:BDA9   8   8   BEQ $05:BDBD      ; Clear returns carry clear.
05:BDAB   8   8   REP #$20
05:BDAD  16   8   LDA $09E0         ; Read player Y as an integer word.
05:BDB0  16   8   CMP #$06AF        ; Compare with $06AF or 1711.
05:BDB3  16   8   SEP #$20
05:BDB5   8   8   BMI $05:BDBD      ; A negative subtraction result permits movement. Equality takes the stop route.
05:BDB7   8   8   LDA #$04
05:BDB9   8   8   STA $01           ; Select primary mode four directly.
05:BDBB   8   8   SEC               ; Set carry to bypass the remainder of the movement handler.
05:BDBC   8   8   RTS
```

### 05:BDBD

Admit the movement update.

```asm
; Source    M   X   Instruction       Interpretation
05:BDBD   8   8   CLC               ; Return clear when the shared bit or the height test does not admit early retirement.
05:BDBE   8   8   RTS
```

### 05:BC80

Attempt one successor on movement call sixty.

```asm
; Source    M   X   Instruction       Interpretation
05:BC80   8   8   LDA $35
05:BC82   8   8   CMP #$04
05:BC84   8   8   BEQ $05:BC95      ; Equality to generation four skips the timer. The check is not an unsigned upper bound on malformed records.
05:BC86   8   8   LDA $3A
05:BC88   8   8   BNE $05:BC95      ; A nonzero attempt latch skips all further countdowns.
05:BC8A   8   8   DEC $34           ; Decrement on the first movement call and each eligible call thereafter.
05:BC8C   8   8   LDA $34
05:BC8E   8   8   BNE $05:BC95      ; Wait until zero without blocking motion.
05:BC90   8   8   JSR $BD5F         ; Try to claim a main actor slot.
05:BC93   8   8   INC $3A           ; Increment the latch regardless of allocation success. There is no retry here.
```

### 05:BD5F

Initialize a same-ID successor using an independent record.

```asm
; Source    M   X   Instruction       Interpretation
05:BD5F   8   8   REP #$10          ; Widen indexes for the slot address.
05:BD61   8  16   JSL $02D8A7       ; Find a free main slot. Success returns Z set and X16.
05:BD65   8  16   BNE $05:BD9F      ; Allocation failure skips all child writes.
05:BD67   8  16   INC $0000,X       ; Claim the slot by incrementing its status byte.
05:BD6A   8  16   LDA #$38
05:BD6C   8  16   STA $000A,X       ; Store event ID $38 again.
05:BD6F   8  16   LDA $35
05:BD71   8  16   INC A
05:BD72   8  16   STA $0035,X       ; Store the parent generation plus one.
05:BD75   8  16   LDA #$02
05:BD77   8  16   STA $0002,X       ; Set the temporary initialization marker to two so +$35 survives.
05:BD7A   8  16   LDA $0B
05:BD7C   8  16   EOR #$01          ; Toggle subtype bit zero.
05:BD7E   8  16   STA $000B,X       ; Store the new subtype. STA and REP preserve Z from EOR.
05:BD81   8  16   REP #$20
05:BD83  16  16   BNE $05:BD8D      ; Nonzero child subtype takes the positive origin offset.
05:BD85  16  16   LDA $36
05:BD87  16  16   SEC
05:BD88  16  16   SBC #$0090        ; A zero child subtype starts 144 pixels left of the saved origin.
05:BD8B  16  16   BRA $05:BD93      ; Join the child X write.
```

### 05:BD8D

Position the successor relative to the saved X origin and current integer Y.

```asm
; Source    M   X   Instruction       Interpretation
05:BD8D  16  16   LDA $36
05:BD8F  16  16   CLC
05:BD90  16  16   ADC #$0090        ; A nonzero child subtype starts 144 pixels to the right.
05:BD93  16  16   STA $0005,X       ; Store integer X only, leaving the fractional byte alone.
05:BD96  16  16   LDA $08           ; Read the current actor Y.
05:BD98  16  16   SEC
05:BD99  16  16   SBC #$0080        ; Subtract 128 pixels.
05:BD9C  16  16   STA $0008,X       ; Store child integer Y. No backlink or child address is stored here.
```

### 05:BD9F

Normalize both widths after the allocation decision.

```asm
; Source    M   X   Instruction       Interpretation
05:BD9F  16  16   SEP #$30          ; Success arrives with A16 and failure with A8. Both retain X16 before this instruction.
05:BDA1   8   8   RTS
```

### 02:D8A7

Find the first main slot with a zero leading word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8  16   REP #$30          ; Force both widths to sixteen bits.
02:D8A9  16  16   LDX #$0D18        ; Begin at $0D18, even if the parent is in a later slot.
02:D8AC  16  16   LDA $0000,X
02:D8AF  16  16   BEQ $02:D8C1      ; Both status and primary mode must be zero.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Add 64 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; The limit $10D8 is exclusive.
02:D8BC  16  16   SEP #$20          ; Narrow A and retain X16.
02:D8BE   8  16   LDA #$01          ; On exhaustion return one with Z clear.
02:D8C0   8  16   RTL
```

### 02:D8C1

Return the free record in X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set the byte accumulator and Z together without changing the wide index.
02:D8C3   8  16   RTL
```

### 05:BC95

Compare integer travel with the exact endpoint before motion.

```asm
; Source    M   X   Instruction       Interpretation
05:BC95   8   8   REP #$20
05:BC97  16   8   SEC
05:BC98  16   8   LDA $05
05:BC9A  16   8   SBC $36           ; Subtract the stored origin from integer X.
05:BC9C  16   8   BEQ $05:BCBD      ; At zero travel request a patch unconditionally, even on successive calls at the same integer X.
05:BC9E  16   8   BPL $05:BCA4      ; A nonnegative difference already has its magnitude.
05:BCA0  16   8   EOR #$FFFF
05:BCA3  16   8   INC A             ; Finish negating a negative word.
05:BCA4  16   8   CMP #$0080        ; Compare the magnitude with 128 pixels.
05:BCA7  16   8   SEP #$20
05:BCA9   8   8   BEQ $05:BCF2      ; Only equality selects phase four. The endpoint call performs no additional half-pixel step.
```

### 05:BCAB

Refresh the running terrain patch at 16-pixel intervals.

```asm
; Source    M   X   Instruction       Interpretation
05:BCAB   8   8   REP #$20
05:BCAD  16   8   SEC
05:BCAE  16   8   LDA $05
05:BCB0  16   8   SBC $38           ; Subtract the last requested X, not the initial X.
05:BCB2  16   8   BPL $05:BCB8      ; Skip negation for a nonnegative difference.
05:BCB4  16   8   EOR #$FFFF
05:BCB7  16   8   INC A
05:BCB8  16   8   CMP #$0010        ; Compare the magnitude with sixteen.
05:BCBB  16   8   BMI $05:BCC4      ; A negative comparison result skips the patch, normally distances below sixteen.
05:BCBD  16   8   LDA $05
05:BCBF  16   8   STA $38           ; Save the current integer X as the new patch origin.
05:BCC1  16   8   JSR $BD31         ; Call the patch builder with A16. It returns with byte A.
```

### 05:BCC4

Move, resolve player contact, check for crushing and carry a rider.

```asm
; Source    M   X   Instruction       Interpretation
05:BCC4   8   8   SEP #$20          ; Normalize A on both the direct and post-patch paths.
05:BCC6   8   8   JSL $02D7F3       ; Add the signed half-pixel speed to the three-byte X position.
05:BCCA   8   8   LDA $0B
05:BCCC   8   8   BNE $05:BCD2      ; A nonzero subtype skips the explicit facing write.
05:BCCE   8   8   LDA #$40
05:BCD0   8   8   TSB $11           ; Reassert bit 6 for subtype zero.
05:BCD2   8   8   LDA #$01
05:BCD4   8   8   JSL $04B967       ; Request selector one on every movement call.
05:BCD8   8   8   LDA #$80
05:BCDA   8   8   STA $2C           ; Overwrite the local response byte with $80, clearing its old bit zero.
05:BCDC   8   8   JSL $04DD5A       ; Resolve the first player overlap before the crush predicate.
05:BCE0   8   8   JSR $BD0A         ; Inspect player state and contact flags for the damage request.
05:BCE3   8   8   JSL $04CA30       ; Repeat the shared overlap test and update the player contact flags.
05:BCE7   8   8   LDA $2C
05:BCE9   8   8   AND #$01
05:BCEB   8   8   BEQ $05:BCF1      ; Carry the player only if actor +$2C bit zero was set this update.
05:BCED   8   8   JSL $04C07F       ; Transfer the integer actor displacement to the player.
05:BCF1   8   8   RTS
```

### 05:BCF2

Defer normal completion until the next phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:BCF2   8   8   LDA #$04
05:BCF4   8   8   STA $02           ; Select phase four without setting the global bit yet.
05:BCF6   8   8   RTS
```

### 05:BCF7

Signal completion only for generation zero and apply the final terrain run.

```asm
; Source    M   X   Instruction       Interpretation
05:BCF7   8   8   SEP #$20
05:BCF9   8   8   LDA $35
05:BCFB   8   8   BNE $05:BD02      ; Any nonzero generation bypasses the global bit write.
05:BCFD   8   8   LDA #$01
05:BCFF   8   8   TSB $1F53         ; OR bit zero into $1F53 without disturbing other bits.
05:BD02   8   8   LDA #$04
05:BD04   8   8   STA $01           ; Select primary mode four before patch selection.
05:BD06   8   8   JSR $BD31         ; Request the subtype-specific terminal patch. The following primary call handles retirement.
05:BD09   8   8   RTS
```

### 05:BD0A

Test two player conditions for the raw damage request.

```asm
; Source    M   X   Instruction       Interpretation
05:BD0A   8   8   SEP #$20
05:BD0C   8   8   LDA $09DA
05:BD0F   8   8   CMP #$24          ; Compare the byte action with $24.
05:BD11   8   8   BMI $05:BD1E      ; A negative subtraction result falls back to the previous flags.
05:BD13   8   8   CMP #$2C
05:BD15   8   8   BPL $05:BD1E      ; A nonnegative subtraction against $2C also takes that fallback. For ordinary action IDs the special range is $24 through $2B.
05:BD17   8   8   LDA $0A04
05:BD1A   8   8   BIT #$03          ; Inspect both low bits of the current player contact byte.
05:BD1C   8   8   BNE $05:BD27      ; Within the special range either bit suffices.
05:BD1E   8   8   LDA $0A36
05:BD21   8   8   AND #$03          ; On the fallback path keep only the two low bits of $0A36.
05:BD23   8   8   CMP #$03
05:BD25   8   8   BNE $05:BD30      ; This path requires both bits set.
05:BD27   8   8   LDA #$7F
05:BD29   8   8   STA $09FE         ; Write $7F as the raw damage amount.
05:BD2C   8   8   JSL $04D065       ; Invoke the damage-only entry. It adjusts the amount before subtracting from masked HP.
05:BD30   8   8   RTS
```

### 05:BD31

Construct a world-space patch origin before choosing the selector.

```asm
; Source    M   X   Instruction       Interpretation
05:BD31  16   8   REP #$21          ; The ordinary patch can enter with A16 and completion with A8. Force word arithmetic.
05:BD33  16   8   LDA $05
05:BD35  16   8   STA $002C         ; Write absolute scratch X at $002C, separate from actor +$2C.
05:BD38  16   8   SEC
05:BD39  16   8   LDA $08
05:BD3B  16   8   SBC #$0038        ; Subtract 56 from the entire integer Y word.
05:BD3E  16   8   STA $002E         ; Store the resulting Y before the accumulator mask. The high byte is retained in scratch.
05:BD41  16   8   AND #$00FF
05:BD44  16   8   SEP #$20
05:BD46   8   8   LDA $01
05:BD48   8   8   CMP #$04
05:BD4A   8   8   BEQ $05:BD50      ; Primary mode four chooses a final patch.
05:BD4C   8   8   LDA #$04
05:BD4E   8   8   BRA $05:BD5A      ; Otherwise use running selector four.
```

### 05:BD50

Select the positive-direction terminal patch.

```asm
; Source    M   X   Instruction       Interpretation
05:BD50   8   8   LDA $0B
05:BD52   8   8   BNE $05:BD58      ; A nonzero subtype branches to the other selector.
05:BD54   8   8   LDA #$05
05:BD56   8   8   BRA $05:BD5A      ; Subtype zero submits five.
```

### 05:BD58

Submit one of the three patch commands.

```asm
; Source    M   X   Instruction       Interpretation
05:BD58   8   8   LDA #$06          ; Nonzero subtype selects six.
05:BD5A   8   8   JSL $02C411       ; The interpreter receives A as a byte and uses the world-coordinate words at $002C and $002E.
05:BD5E   8   8   RTS
```

### 02:D7F3

Integrate X as a fractional byte followed by two integer bytes.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP               ; Preserve the caller flags.
02:D7F4   8   8   REP #$21          ; Widen A and clear carry.
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A
02:D7FA  16   8   STA $04           ; Store the low word, including the fractional byte.
02:D7FC  16   8   SEP #$20
02:D7FE   8   8   BIT $1B
02:D800   8   8   BMI $02:D80A      ; The sign of the high velocity byte selects the sign extension.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00
02:D806   8   8   STA $06           ; For a nonnegative speed add the carry to the high coordinate byte.
02:D808   8   8   PLP               ; Restore the caller byte widths.
```

### 02:D809

Return from the positive direction step.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; The controller called in byte mode.
```

### 02:D80A

Sign-extend the negative half-pixel increment.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Add $FF and the low-word carry to the high position byte.
02:D80E   8   8   STA $06           ; Store the corrected high byte.
02:D810   8   8   PLP               ; Restore the caller status.
```

### 02:D811

Return from the negative direction step.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; The caller resumes after the X update.
```

### 04:DD5A

Check the live player and the primary overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:DD5A   8   8   PHP
04:DD5B   8   8   SEP #$20
04:DD5D   8   8   REP #$10          ; Widen X to hold $09D8.
04:DD5F   8  16   LDA $09FF
04:DD62   8  16   AND #$7F
04:DD64   8  16   BEQ $04:DD6F      ; A zero low-seven-bit HP value bypasses the resolver.
04:DD66   8  16   LDX #$09D8
04:DD69   8  16   JSL $04CC5C       ; Call the common descriptor overlap routine.
04:DD6D   8  16   BCS $04:DD71      ; Carry set continues into the contact path.
04:DD6F   8  16   PLP               ; Restore the caller on no overlap or zero HP.
```

### 04:DD70

Return without setting the ride bit.

```asm
; Source    M   X   Instruction       Interpretation
04:DD70   8   8   RTL               ; Caller widths are A8 and X8.
```

### 04:DD71

Identify the branch that sets the rider bit.

```asm
; Source    M   X   Instruction       Interpretation
04:DD71   8  16   REP #$20
04:DD73  16  16   LDA $0004
04:DD76  16  16   CMP #$0008        ; Compare horizontal overlap scratch with eight.
04:DD79  16  16   BCC $04:DDB5      ; A smaller value skips the vertical contact path.
04:DD7B  16  16   LDX #$0008
04:DD7E  16  16   LDY $0002         ; Inspect the signed vertical overlap word.
04:DD81  16  16   BPL $04:DD9D      ; A nonnegative result takes the alternate vertical branch.
04:DD83  16  16   LDA #$0001
04:DD86  16  16   TSB $2C           ; OR bit zero into the actor word at +$2C. The controller tests that low bit after the second overlap call.
```

### 04:C07F

Carry the player by the actor integer delta.

```asm
; Source    M   X   Instruction       Interpretation
04:C07F   8   8   PHP
04:C080   8   8   REP #$20
04:C082  16   8   LDA $05
04:C084  16   8   SEC
04:C085  16   8   SBC $22           ; Subtract the saved integer X from current X.
04:C087  16   8   CLC
04:C088  16   8   ADC $09DD
04:C08B  16   8   STA $09DD         ; Add the delta to player X without altering player fractions.
04:C08E  16   8   LDA $08
04:C090  16   8   SEC
04:C091  16   8   SBC $24           ; Subtract the saved integer Y from current Y.
04:C093  16   8   CLC
04:C094  16   8   ADC $09E0
04:C097  16   8   STA $09E0         ; Add the result to player Y.
04:C09A  16   8   SEP #$20
04:C09C   8   8   PLP               ; Restore caller flags.
```

### 04:C09D

Return after rider transfer.

```asm
; Source    M   X   Instruction       Interpretation
04:C09D   8   8   RTL               ; The controller uses byte widths.
```

### 02:C411

Resolve the three stage-specific patch descriptors.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP               ; Save processor flags.
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the byte selector to obtain a word offset.
02:C419   8   8   TAY
02:C41A   8   8   PHD               ; Save the actor direct page.
02:C41B   8   8   PHB               ; Save DBR.
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Use bank five for the patch tables.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Select direct page zero for the supplied world coordinates.
02:C424   8   8   REP #$31          ; Widen A and indexes and clear carry.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF        ; Mask the stage selector to a byte.
02:C42C  16  16   ASL A             ; Double the stage for the displacement directory.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Stage $0A contributes relative offset $0082 at $05:E74D. Add twice the patch selector.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Read a bank-five destination word. Selectors four through six use $E7C3, $E7C5 and $E7C7.
02:C436  16  16   STA $20           ; Save the descriptor pointer in scratch, separate from actor +$20.
```

### 02:C462

Interpret the control fields of the three vertical foreground runs.

```asm
; Source    M   X   Instruction       Interpretation
02:C462  16  16   LDY #$0001        ; Start at descriptor offset one after the layer byte.
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6         ; Clear the eligibility latch.
02:C46A  16  16   STZ $1FE4         ; Reset the qualifying-cell count.
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA         ; Default the coordinate increment to X.
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F        ; Use the low seven control bits for count and direction.
02:C478  16  16   BEQ $02:C4EB      ; Zero terminates the command list.
02:C47A  16  16   LSR A             ; For $91 the masked $11 becomes eight with carry set.
02:C47B  16  16   BCC $02:C486      ; Carry set takes the vertical branch.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA         ; Begin changing the displacement to the Y word.
02:C483  16  16   INC $1FEA         ; Complete the byte offset two.
02:C486  16  16   STX $08           ; Save the vertical layout step.
02:C488  16  16   STA $0A           ; Save the eight-cell count.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Retain the high control bit and the vertical flag.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; Add the descriptor X offset to the supplied X word.
02:C498  16  16   STA $00           ; Store working X.
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E           ; Add the descriptor Y offset to the supplied Y word.
02:C4A1  16  16   STA $02           ; Store working Y. Both descriptor offsets are zero for this trio.
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; Resolve a relative source displacement against the descriptor base.
02:C4AA  16  16   STA $24           ; Store the resulting word pointer. Payload content is outside this review.
```

### 02:C4BD

Advance a vertical run after each map cell.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY               ; Restore the command cursor.
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)
02:C4C4  16  16   STA $7E2800,X     ; Write the current map word before the queue eligibility test.
02:C4C8  16  16   JSR $C4EF         ; Call the eligibility helper.
02:C4CB  16  16   INC $24           ; Increment the source pointer twice.
02:C4CD  16  16   INC $24           ; Complete one word of source advance.
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Use byte displacement two for the vertical command.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Add sixteen world pixels.
02:C4D9  16  16   STA $00,X         ; Store the next Y coordinate.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A           ; Decrement the cell count.
02:C4DE  16  16   BNE $02:C4AE      ; Repeat until all eight cells have been processed.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`
- `docs/levels/x3-event-review.md`
- `docs/parity/native-code/x3/x3-actor-wall-shock.md`
- `docs/parity/native-code/x3/x3-actor-escanail.md`
- `docs/parity/native-code/x3/x3-service-04d06f.md`
- `docs/parity/native-code/x3/x3-event-21.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`

## Open questions

- One matching packaged placement establishes a static root. Actual activation, prior $1F53 state, the initial contents of reused slots and the availability of child records were not observed. No direct controller name is established by the inspected X3 functional source. The neighboring Wall Shock controller and the shared damage entry do not identify this actor.
- With initial fractional X zero and no early stop, the pre-move equality test selects the finish after 256 positive half-pixel steps or 255 negative steps. With fractional X $80 those counts exchange. The root-direction zero-fraction case requests its origin patch twice because integer X remains unchanged on the first step. These are arithmetic predictions, not measured frame counts.
- The normal actor pass saves coordinates before movement. A newly allocated higher slot can be reached later in the same pass. The restricted pass, other slot users, camera scheduling, queued scene updates and precise collision outcomes were not replayed. This actor does not explicitly initialize the fractional X byte or store a parent pointer in the reviewed child creation path.
- The collision branch requests raw damage $7F. The common adjustment service still runs, so the final health and action depend on player state. The map review follows the control records and row lengths only. No visual content, live stage behavior or game parity was assessed.
