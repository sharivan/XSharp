# X2 — Type 0 ID $0A and the stage 02 lightning chain

Static X2 USA code, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. No type 0 ID $0A occurs in the thirteen supplied default stage streams. The separate type 3 ID $2B at stage 02 record 73, (3136,336), can seed a chain after a Rightod clears its request byte. The first item begins 16 pixels above the producer. Generations one through six each attempt a fresh successor 32 pixels higher at their own initialization. Generation seven does not allocate. Each record moves independently after setup, with a shared retirement gate. The normal scan can initialize multiple generations in one pass if successive allocations occupy later slots. These static results extend the Rightod review to the type 0 descendants.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Controller direct page | +$00 | 1 | Status zero skips dispatch. A held pass executes negative records but can only redisplay positive ones. New segments start at one. | `80:CFA9`, `80:CFCD`, `80:CFCF`, `02:CA92`, `00:DB5E` |
| Controller direct page | +$01 | 1 | Byte offset in the $02:CAF9 word table. The allocator requires this byte and status both zero. Initialization advances irreversibly to two. | `00:DA82`, `02:CAF4`, `02:CB20`, `00:DB5E` |
| Controller direct page | +$05 | 2 | Integer X copied as a word and saved by the normal pass. The adjacent fraction at +$04 is not copied by this helper. | `80:CFF3`, `02:CAB1`, `02:CAB3` |
| Controller direct page | +$08 | 2 | Integer Y saved by the normal pass. A successor starts above this integer value with no explicit +$07 fraction copy. | `80:CFF7`, `02:CAB6`, `02:CAB9`, `02:CABC` |
| Controller direct page | +$0A | 1 | Type 0 object ID $0A, independent of event or other pool selectors with that number. | `80:D001`, `80:D003`, `80:D005`, `02:CA97` |
| Controller direct page | +$0B | 1 | Generation byte. Seven alone suppresses creation. The increment is an eight-bit operation. | `02:CA9A`, `02:CA9C`, `02:CA9D`, `02:CB0D`, `02:CB11` |
| Controller direct page | +$0E | 1 | High bit is cleared on entry, tested for held positive records and cleared with +$0F on removal. | `80:CFD6`, `80:CFFF`, `00:DB62` |
| Controller direct page | +$11 | 1 | Attribute byte inherited from the spawning record. | `02:CAAA`, `02:CAAC` |
| Controller direct page | +$12 | 1 | Queue selector offset four, used by the common display service. | `02:CB03`, `02:CB2B` |
| Controller direct page | +$16 | 1 | Animation group inherited by the next segment before it selects script $0B. | `02:CAA5`, `02:CAA7`, `02:CB09` |
| Controller direct page | +$18 | 1 | Resource byte copied unchanged. No independent lookup occurs in the constructor. | `02:CAA0`, `02:CAA2` |
| Controller direct page | +$1A | 2 | Horizontal speed is zeroed on each successful successor creation. | `02:CABF`, `02:CB27` |
| Controller direct page | +$1C | 2 | Signed upward speed inherited from the current record and updated by the motion routine. | `02:CAC2`, `02:CAC4`, `02:CB27` |
| Controller direct page | +$1E | 1 | Downward acceleration copied as an unsigned byte. The child byte at +$1F is explicitly zeroed. | `02:CAC9`, `02:CACC`, `02:CACE`, `02:CB27` |
| Controller direct page | +$22 | 4 | Integer X and Y snapshots written before normal dispatch. The held path bypasses both stores. | `80:CFF5`, `80:CFF9`, `80:CFD1` |
| Controller direct page | +$2F | 1 | Initialized to four independently of the queue-offset write. The use of this copy is unresolved. | `02:CB05` |
| Absolute low WRAM | $1F28 | 1 | Selects normal versus held traversal after each candidate slot. | `80:CFB0`, `80:CFB3`, `80:CFDE`, `80:CFE1` |
| Spawning controller direct page | +$02 | 1 | Outer phase. Offset four selects the search and generation sequence. | `02:C8EF`, `02:C962`, `02:C9E1` |
| Spawning controller direct page | +$03 | 1 | Producer substate uses even offsets zero through six for search, generation, motion and completion. | `02:C933`, `02:C935`, `02:C95B`, `02:C9B8`, `02:C9D4` |
| Spawning controller direct page | +$2B | 1 | Bit two from the contact check releases the group by incrementing $1F5E. | `02:C9BF`, `02:C9C3`, `02:C9C5`, `02:C9C9` |
| Spawning controller direct page | +$33 | 1 | Countdown in eligible visits. A failed check restarts the wait at 120. | `02:C8BC`, `02:C8CA`, `02:C8CE` |
| Spawning controller direct page | +$34 | 1 | One-shot contact response latch. | `02:C8C1`, `02:C940`, `02:CA89` |
| Spawning controller direct page | +$36 | 1 | An increment enables contact checks and display during production. | `02:C8C3`, `02:C938`, `02:C99B` |
| Spawning controller direct page | +$38 | 2 | Best absolute horizontal distance to player X, with $7FFF as initial limit. | `02:CA22`, `02:CA3B`, `02:CA44`, `02:CA48`, `02:CA5B` |
| Spawning controller direct page | +$3A | 2 | Runtime pointer to a main slot in $0D18..$10D7. The search keeps the first strict minimum and does not require an unused target latch. | `02:CA4A`, `02:CA62`, `02:C969` |
| Selected type 3 target | +$3B | 1 | The target must clear this handshake byte before generation begins. A lost slot or changed ID instead enters fallback. | `02:CA66`, `02:C977`, `02:C97A` |
| Absolute low WRAM | $0000 | 2 | Absolute distance scratch, 16 pixels for the initial segment and 32 for successors. A separate contact call can reuse it for a slot pointer. | `02:C9AD`, `02:C9B0`, `02:CB15`, `02:CB18`, `02:CAB9`, `02:CA7C` |
| Absolute low WRAM | $1F5E | 1 | Group gate cleared by the producer and incremented on its contact bit. Any nonzero byte retires this ID on dispatch. Other controllers can reuse this address. | `02:C8BE`, `02:C9C9`, `02:CAEF`, `02:CAF2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5AE` | `FE F5` | `80` | `80:F5FE` | `80:D005` | Bank $80 word table $F59A plus $14 from twice ID $0A selects the bridge. |
| `80:F5FF` | `EF CA 02` | encoded | `02:CAEF` | `80:F5FE` | Three operand bytes supply the complete controller address, low byte through program bank. |
| `02:CAF9` | `01 CB` | `02` | `02:CB01` | `02:CAF6` | Even offset $00 selects one-time setup. |
| `02:CAFB` | `23 CB` | `02` | `02:CB23` | `02:CAF6` | Even offset $02 selects active motion. |
| `80:FBE4` | `31 FD` | `80` | `80:FD31` | `80:D225` | Type 3 ID $2B selects a producer in bank $02. |
| `02:C875` | `7F C8` | `02` | `02:C87F` | `02:C871` | Even offset $00 selects source initialization. |
| `02:C877` | `A1 C8` | `02` | `02:C8A1` | `02:C871` | Even offset $02 selects active source sequence. |
| `02:C879` | `7B C8` | `02` | `02:C87B` | `02:C871` | Even offset $04 selects source cleanup. |
| `02:C8A7` | `AF C8` | `02` | `02:C8AF` | `02:C8A3` | Even offset $00 selects rearm and wait. |
| `02:C8A9` | `F4 C8` | `02` | `02:C8F4` | `02:C8A3` | Even offset $02 selects fallback sequence. |
| `02:C8AB` | `33 C9` | `02` | `02:C933` | `02:C8A3` | Even offset $04 selects segment production. |
| `02:C8AD` | `E6 C9` | `02` | `02:C9E6` | `02:C8A3` | Even offset $06 selects completion sequence. |
| `02:C8B4` | `BA C8` | `02` | `02:C8BA` | `02:C8B1` | Even offset $00 selects rearm. |
| `02:C8B6` | `CA C8` | `02` | `02:C8CA` | `02:C8B1` | Even offset $02 selects countdown and gate test. |
| `02:C8B8` | `E1 C8` | `02` | `02:C8E1` | `02:C8B1` | Even offset $04 selects transition to production. |
| `02:C94C` | `54 C9` | `02` | `02:C954` | `02:C935` | Even offset $00 selects nearest-target search. |
| `02:C94E` | `67 C9` | `02` | `02:C967` | `02:C935` | Even offset $02 selects target recheck and initial type 0 allocation. |
| `02:C950` | `BB C9` | `02` | `02:C9BB` | `02:C935` | Even offset $04 selects motion and retirement gate. |
| `02:C952` | `D7 C9` | `02` | `02:C9D7` | `02:C935` | Even offset $06 selects post-retirement animation. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Save the integer position and run this ID. |
| `80:CFD2` | `FB CF` | `80` | `80:CFFB` | `80:CFD1` | Enter at the shared flag clear. |
| `80:CFDB` | `34 D8 00` | encoded | `00:D834` | `80:CFDA` | Retest a previously marked slot through the wide queue gate. |
| `02:CAFE` | `5C DB 00` | encoded | `00:DB5C` | `02:CAFD` | Tail-call the small-record clear routine and return directly to the bridge. |
| `02:CB0A` | `90 C6 08` | encoded | `08:C690` | `02:CB09` | Install animation selector $0B immediately. |
| `02:CB1C` | `8C CA` | `02` | `02:CA8C` | `02:CB1B` | Allocate and initialize one more type 0 ID $0A if possible. |
| `02:CB24` | `73 C6 08` | encoded | `08:C673` | `02:CB23` | Advance the script countdown. |
| `02:CB28` | `8D D9 00` | encoded | `00:D98D` | `02:CB27` | Apply downward acceleration then update both coordinates. |
| `02:CB2C` | `59 D8 00` | encoded | `00:D859` | `02:CB2B` | Tail-call the narrow queue test. Rejection here is not record deletion. |
| `02:CA8D` | `7D DA 00` | encoded | `00:DA7D` | `02:CA8C` | Search the type 0 pool, returning byte A with word indices. |
| `80:FD32` | `66 C8 02` | encoded | `02:C866` | `80:FD31` | Pass the main actor direct page to $02:C866. |
| `02:C869` | `D4 CA` | `02` | `02:CAD4` | `02:C868` | Compare player X with the two region limits. |
| `02:C87C` | `5C DB 00` | encoded | `00:DB5C` | `02:C87B` | Clear the leading states and script flags without setting the group gate here. |
| `02:C880` | `22 DA 00` | encoded | `00:DA22` | `02:C87F` | Load main actor defaults. |
| `02:C8E2` | `42 CB 08` | encoded | `08:CB42` | `02:C8E1` | Consume a random update. |
| `02:C93D` | `52 D7 08` | encoded | `08:D752` | `02:C93C` | Invoke the common contact service. |
| `02:C945` | `70 CA` | `02` | `02:CA70` | `02:C944` | Check for contact with type $27 and request its state six. |
| `02:C948` | `59 D8 00` | encoded | `00:D859` | `02:C947` | Request display through the narrow admission gate. |
| `02:C955` | `1D CA` | `02` | `02:CA1D` | `02:C954` | Find the nearest active ID $27 by horizontal distance. |
| `02:C9A0` | `90 C6 08` | encoded | `08:C690` | `02:C99F` | Install selector three. |
| `02:C9A6` | `1E 85 00` | encoded | `00:851E` | `02:C9A5` | Issue the control request with argument $2B. |
| `02:C9B4` | `8C CA` | `02` | `02:CA8C` | `02:C9B3` | Try to create a type 0 segment with parameter one. |
| `02:C9BC` | `8D D9 00` | encoded | `00:D98D` | `02:C9BB` | Integrate movement with downward acceleration. |
| `02:C9C0` | `5E CD 08` | encoded | `08:CD5E` | `02:C9BF` | Refresh the producer contact result. |
| `02:C9CF` | `90 C6 08` | encoded | `08:C690` | `02:C9CE` | Switch producer to selector $0A. |
| `02:C9D8` | `73 C6 08` | encoded | `08:C673` | `02:C9D7` | Tick the script. |
| `02:CA71` | `D5 D7 08` | encoded | `08:D7D5` | `02:CA70` | Query the overlapping record and shared pointer scratch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CFA1

Normal type 0 pass and transition to held traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20          ; Widen A to load a direct page.
80:CFA3  16   8   LDA #$1518        ; Sixteen records begin at $1518.
80:CFA6  16   8   TCD
80:CFA7  16   8   SEP #$30          ; Each candidate starts with byte A and indices.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip empty records.
80:CFAD   8   8   JSR $CFF1         ; Save the integer position and run this ID.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; A nonzero hold byte transfers to the other traversal at the same D.
80:CFB5   8   8   REP #$21          ; Prepare a word addition with carry clear.
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030        ; Add the $30 record size.
80:CFBB  16   8   CMP #$1818
80:CFBE  16   8   BCC $80:CFA6      ; Stop at the exclusive bound $1818.
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 80:CFC3

Held pass dispatches negative status without taking a position snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:CFC3   8   8   REP #$20
80:CFC5  16   8   LDA #$1518        ; Start at the same pool base.
80:CFC8  16   8   TCD
80:CFC9  16   8   SEP #$30          ; Force byte registers.
80:CFCB   8   8   LDA $00
80:CFCD   8   8   BEQ $80:CFDE      ; Skip empty slots.
80:CFCF   8   8   BPL $80:CFD6      ; Positive records do not execute their controller on this path.
80:CFD1   8   8   JSR $CFFB         ; Enter at the shared flag clear.
80:CFD4   8   8   BRA $80:CFDE      ; Advance through the held pass.
```

### 80:CFD6

Held positive records can repeat a display request.

```asm
; Source    M   X   Instruction       Interpretation
80:CFD6   8   8   LDA $0E
80:CFD8   8   8   BPL $80:CFDE      ; Skip if bit seven was clear.
80:CFDA   8   8   JSL $00D834       ; Retest a previously marked slot through the wide queue gate.
80:CFDE   8   8   LDA $1F28
80:CFE1   8   8   BEQ $80:CFB0      ; Rejoin ordinary iteration when the hold ends.
80:CFE3   8   8   REP #$21
80:CFE5  16   8   TDC
80:CFE6  16   8   ADC #$0030        ; Add $30 after clearing carry.
80:CFE9  16   8   CMP #$1818
80:CFEC  16   8   BCC $80:CFC8      ; Revisit the held path for the next record.
80:CFEE  16   8   SEP #$30
80:CFF0   8   8   RTS
```

### 80:CFF1

Snapshot the ordinary slot and dispatch by twice its ID.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Integer X before the controller.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Integer Y before the controller.
80:CFFB  16   8   SEP #$20          ; The held negative-status path joins here.
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear only bit seven of the prior admission marker.
80:D001   8   8   LDA $0A           ; Load the record class.
80:D003   8   8   ASL A             ; Scale the byte index by two with no bounds check.
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; Jump through the program-bank word while retaining the original JSR frame.
```

### 80:F5FE

Long call with a local return to the pool traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:F5FE   8   8   JSL $02CAEF       ; The 24-bit target includes bank $02 and receives D at the current record.
80:F602   8   8   RTS               ; After RTL, unwind the bank-local caller with RTS.
```

### 02:CAEF

Common retirement test precedes both states.

```asm
; Source    M   X   Instruction       Interpretation
02:CAEF   8   8   LDA $1F5E         ; Read the absolute group gate before consulting the current state.
02:CAF2   8   8   BNE $02:CAFD      ; Any nonzero value skips animation, spawning, motion and queue submission.
02:CAF4   8   8   LDX $01           ; Byte offset zero or two in X.
02:CAF6   8   8   JMP ($CAF9,X)     ; Jump over two words in bank $02.
```

### 02:CAFD

Release immediately on a nonzero gate.

```asm
; Source    M   X   Instruction       Interpretation
02:CAFD   8   8   JML $00DB5C       ; Tail-call the small-record clear routine and return directly to the bridge.
```

### 02:CB01

Initialize one segment and make at most one successor attempt.

```asm
; Source    M   X   Instruction       Interpretation
02:CB01   8   8   LDA #$04
02:CB03   8   8   STA $12           ; Select queue offset four.
02:CB05   8   8   STA $2F           ; Duplicate the same byte at the last byte of this record.
02:CB07   8   8   LDA #$0B
02:CB09   8   8   JSL $08C690       ; Install animation selector $0B immediately.
02:CB0D   8   8   LDA $0B           ; Read the unmasked generation byte.
02:CB0F   8   8   CMP #$07
02:CB11   8   8   BEQ $02:CB1E      ; Skip allocation only on equality with seven.
02:CB13   8   8   LDA #$20
02:CB15   8   8   STA $0000         ; Supply a 32-pixel distance through absolute scratch.
02:CB18   8   8   STZ $0001         ; Make the high byte zero.
02:CB1B   8   8   JSR $CA8C         ; Allocate and initialize one more type 0 ID $0A if possible.
02:CB1E   8   8   LDA #$02
02:CB20   8   8   STA $01           ; Enter state two even after failure.
02:CB22   8   8   RTL               ; No movement or queue call in this state.
```

### 02:CB23

Advance animation and integrate before the display gate.

```asm
; Source    M   X   Instruction       Interpretation
02:CB23   8   8   JSL $08C673       ; Advance the script countdown.
02:CB27   8   8   JSL $00D98D       ; Apply downward acceleration then update both coordinates.
02:CB2B   8   8   JML $00D859       ; Tail-call the narrow queue test. Rejection here is not record deletion.
```

### 02:CA8C

Request one free type 0 record.

```asm
; Source    M   X   Instruction       Interpretation
02:CA8C   8   8   JSL $00DA7D       ; Search the type 0 pool, returning byte A with word indices.
```

### 02:CA90

Construct one unlinked successor using the caller-supplied distance.

```asm
; Source    M   X   Instruction       Interpretation
02:CA90   8  16   BNE $02:CAD1      ; Nonzero means exhaustion and skips all stores.
02:CA92   8  16   INC $0000,X       ; The selected slot had a zero leading word. Increment its low byte only.
02:CA95   8  16   LDA #$0A
02:CA97   8  16   STA $000A,X       ; Install type 0 ID $0A regardless of the parent ID.
02:CA9A   8  16   LDA $0B
02:CA9C   8  16   INC A             ; Increment the parent parameter modulo 256.
02:CA9D   8  16   STA $000B,X       ; Write that generation to the child.
02:CAA0   8  16   LDA $18
02:CAA2   8  16   STA $0018,X       ; Copy the resource byte at +$18.
02:CAA5   8  16   LDA $16
02:CAA7   8  16   STA $0016,X       ; Copy the animation group.
02:CAAA   8  16   LDA $11
02:CAAC   8  16   STA $0011,X       ; Copy the attribute byte.
02:CAAF   8  16   REP #$20
02:CAB1  16  16   LDA $05
02:CAB3  16  16   STA $0005,X       ; Copy integer X without touching its fraction.
02:CAB6  16  16   LDA $08
02:CAB8  16  16   SEC
02:CAB9  16  16   SBC $0000         ; Subtract the absolute word at $0000, distinct from direct page status.
02:CABC  16  16   STA $0008,X       ; Store integer Y without touching its fraction.
02:CABF  16  16   STZ $001A,X       ; Clear both horizontal velocity bytes.
02:CAC2  16  16   LDA $1C
02:CAC4  16  16   STA $001C,X       ; Inherit signed upward velocity.
02:CAC7  16  16   SEP #$20
02:CAC9   8  16   STZ $001F,X       ; Clear only the byte above the acceleration.
02:CACC   8  16   LDA $1E
02:CACE   8  16   STA $001E,X       ; Copy the downward acceleration byte.
02:CAD1   8  16   SEP #$30          ; Both paths restore byte A and indices before local return.
02:CAD3   8   8   RTS
```

### 00:DA7D

Find a free type 0 record, scanning from the lowest address.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8   8   REP #$30          ; Force word registers.
00:DA7F  16  16   LDX #$1518        ; Begin at $1518.
00:DA82  16  16   LDA $0000,X       ; Test status and state together.
00:DA85  16  16   BEQ $00:DAFF      ; Branch on a zero word with X still naming the slot.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Use a $30 stride.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82      ; Scan strictly below $1818.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Failure returns one with Z clear and word indices.
00:DA96   8  16   RTL
```

### 00:DAFF

Successful allocation retains the free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z explicitly. The index width stays 16 bits.
00:DB01   8  16   RTL
```

### 00:DB5C

Retire without wiping the entire slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; A becomes 16 bits for all three clears.
00:DB5E  16   8   STZ $00           ; Clear status and primary state together.
00:DB60  16   8   STZ $02           ; Clear two additional state bytes.
00:DB62  16   8   STZ $0E           ; Clear the admission and script flag bytes.
00:DB64  16   8   SEP #$20          ; Return with A restored to byte width.
00:DB66   8   8   RTL
```

### 80:D221

Identify the separate type 3 producer.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A           ; Load the main actor ID with byte registers.
80:D223   8   8   ASL A             ; Double it as a word offset.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The type 3 directory is independent of the type 0 successor directory.
```

### 80:FD31

Separate main-actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD31   8   8   JSL $02C866       ; Pass the main actor direct page to $02:C866.
80:FD35   8   8   RTS               ; Return within the main-actor pass.
```

### 02:C866

Check the source region before running the producer.

```asm
; Source    M   X   Instruction       Interpretation
02:C866   8   8   STZ $37           ; Clear the local skip flag.
02:C868   8   8   JSR $CAD4         ; Compare player X with the two region limits.
02:C86B   8   8   LDA $37
02:C86D   8   8   BNE $02:C874      ; A set skip flag suppresses the entire update.
02:C86F   8   8   LDX $01
02:C871   8   8   JMP ($C875,X)     ; Select the source state by raw even byte offset.
```

### 02:C874

Skip the source while X is within the exclusion interval.

```asm
; Source    M   X   Instruction       Interpretation
02:C874   8   8   RTL               ; This exit bypasses even the outer state table.
```

### 02:C87B

Remove the source.

```asm
; Source    M   X   Instruction       Interpretation
02:C87B   8   8   JML $00DB5C       ; Clear the leading states and script flags without setting the group gate here.
```

### 02:C87F

Configure the source for its first decision.

```asm
; Source    M   X   Instruction       Interpretation
02:C87F   8   8   JSL $00DA22       ; Load main actor defaults.
02:C883   8   8   LDA #$04
02:C885   8   8   STA $26           ; Set the two adjacent properties +$26 and +$27 to four.
02:C887   8   8   STA $27
02:C889   8   8   LDA #$04
02:C88B   8   8   STA $12           ; Set queue selector four.
02:C88D   8   8   STA $2F
02:C88F   8   8   REP #$20
02:C891  16   8   LDA #$CD6A
02:C894  16   8   STA $20           ; Install the source contact-record offset $CD6A.
02:C896  16   8   SEP #$20
02:C898   8   8   LDA #$02
02:C89A   8   8   STA $01           ; Enter state two.
02:C89C   8   8   STZ $02           ; Reset outer phase.
02:C89E   8   8   STZ $03           ; Reset substate.
02:C8A0   8   8   RTL
```

### 02:C8A1

Call a source phase.

```asm
; Source    M   X   Instruction       Interpretation
02:C8A1   8   8   LDX $02           ; Read the raw phase offset.
02:C8A3   8   8   JSR ($C8A7,X)     ; Call one of four local routines.
02:C8A6   8   8   RTL               ; Return to the actor bridge.
```

### 02:C8AF

Resolve the source waiting phase.

```asm
; Source    M   X   Instruction       Interpretation
02:C8AF   8   8   LDX $03           ; Read its local substate.
02:C8B1   8   8   JMP ($C8B4,X)     ; Dispatch through three program-bank words.
```

### 02:CAD4

Source upper player-X threshold.

```asm
; Source    M   X   Instruction       Interpretation
02:CAD4   8   8   REP #$20
02:CAD6  16   8   LDA $09DD         ; Read the integer player X.
02:CAD9  16   8   CMP #$1780
02:CADC  16   8   BCC $02:CAE5      ; The unsigned lower range goes to the second test.
02:CADE  16   8   SEP #$20
02:CAE0   8   8   LDA #$04
02:CAE2   8   8   STA $01           ; At $1780 or above change the source state to four.
02:CAE4   8   8   RTS
```

### 02:CAE5

Source lower player-X threshold.

```asm
; Source    M   X   Instruction       Interpretation
02:CAE5  16   8   CMP #$1500        ; Preserve 16-bit A from the first comparison.
02:CAE8  16   8   SEP #$20
02:CAEA   8   8   BCC $02:CAEE      ; Allow source updates below $1500.
02:CAEC   8   8   INC $37           ; Mark the interval [$1500,$1780) for an immediate return.
02:CAEE   8   8   RTS
```

### 02:C8BA

Rearm the producer and its dependent slots.

```asm
; Source    M   X   Instruction       Interpretation
02:C8BA   8   8   LDA #$78
02:C8BC   8   8   STA $33           ; Seed the producer countdown to 120.
02:C8BE   8   8   STZ $1F5E         ; Release the shared inhibit byte.
02:C8C1   8   8   STZ $34           ; Clear the prior contact latch.
02:C8C3   8   8   STZ $36           ; Suppress the optional contact and display tail until production begins.
02:C8C5   8   8   LDA #$02
02:C8C7   8   8   STA $03           ; Advance to the waiting substate.
02:C8C9   8   8   RTS
```

### 02:C8CA

Count down to an eligibility check.

```asm
; Source    M   X   Instruction       Interpretation
02:C8CA   8   8   DEC $33           ; Decrement once per waiting visit.
02:C8CC   8   8   BNE $02:C8E0      ; Return unless the countdown has expired.
02:C8CE   8   8   STZ $03           ; Default to another rearm visit.
02:C8D0   8   8   LDA $1F53
02:C8D3   8   8   CMP #$03
02:C8D5   8   8   BNE $02:C8E0      ; Require shared byte $1F53 equal to three.
02:C8D7   8   8   LDA $1F55
02:C8DA   8   8   BNE $02:C8E0      ; Also require $1F55 zero.
02:C8DC   8   8   LDA #$04
02:C8DE   8   8   STA $03           ; These two tests permit substate four.
02:C8E0   8   8   RTS
```

### 02:C8E1

Choose the producer branch.

```asm
; Source    M   X   Instruction       Interpretation
02:C8E1   8   8   JSL $08CB42       ; Consume a random update.
02:C8E5   8   8   LDX #$04          ; Load the constant offset four.
02:C8E7   8   8   BRA $02:C8EF      ; Branch unconditionally around the adjacent comparison.
```

### 02:C8EF

Commit producer phase.

```asm
; Source    M   X   Instruction       Interpretation
02:C8EF   8   8   STX $02           ; Offset four selects the producer sequence.
02:C8F1   8   8   STZ $03           ; Restart at the search substate.
02:C8F3   8   8   RTS
```

### 02:C933

Call one producer substate and conditionally handle contact and display.

```asm
; Source    M   X   Instruction       Interpretation
02:C933   8   8   LDX $03
02:C935   8   8   JSR ($C94C,X)     ; Indexed JSR into four program-bank words.
02:C938   8   8   LDA $36
02:C93A   8   8   BEQ $02:C94B      ; Skip the entire common tail until +$36 becomes nonzero.
02:C93C   8   8   JSL $08D752       ; Invoke the common contact service.
02:C940   8   8   LDA $34
02:C942   8   8   BNE $02:C947      ; Skip the one-shot target update once acknowledged.
02:C944   8   8   JSR $CA70         ; Check for contact with type $27 and request its state six.
02:C947   8   8   JSL $00D859       ; Request display through the narrow admission gate.
02:C94B   8   8   RTS
```

### 02:C954

Acquire a candidate and change substate only on success.

```asm
; Source    M   X   Instruction       Interpretation
02:C954   8   8   JSR $CA1D         ; Find the nearest active ID $27 by horizontal distance.
02:C957   8   8   BCS $02:C95E      ; Carry set means no match and enters fallback.
02:C959   8   8   LDA #$02
02:C95B   8   8   STA $03           ; Recheck that record on subsequent visits.
02:C95D   8   8   RTS
```

### 02:C95E

Fallback for absent or changed targets.

```asm
; Source    M   X   Instruction       Interpretation
02:C95E   8   8   SEP #$30          ; Normalize register widths from either caller.
02:C960   8   8   LDA #$02
02:C962   8   8   STA $02           ; Switch to producer phase two.
02:C964   8   8   STZ $03           ; Reset the substate.
02:C966   8   8   RTS
```

### 02:C967

Validate a target again and seed the chain.

```asm
; Source    M   X   Instruction       Interpretation
02:C967   8   8   REP #$10          ; Use a full 16-bit slot pointer.
02:C969   8  16   LDX $3A           ; Recover the selected target from +$3A.
02:C96B   8  16   LDA $0000,X
02:C96E   8  16   BEQ $02:C95E      ; The slot must still be occupied.
02:C970   8  16   LDA $000A,X
02:C973   8  16   CMP #$27
02:C975   8  16   BNE $02:C95E      ; Its ID must remain $27.
02:C977   8  16   LDA $003B,X
02:C97A   8  16   BNE $02:C9BA      ; Wait for the target to clear its +$3B latch.
02:C97C   8  16   REP #$20
02:C97E  16  16   LDA $0005,X
02:C981  16  16   STA $05           ; Adopt the target integer X.
02:C983  16  16   LDA $1E60
02:C986  16  16   SEC
02:C987  16  16   SBC #$0020        ; Begin 32 pixels above the camera Y.
02:C98A  16  16   STA $08
02:C98C  16  16   STZ $1A           ; Zero horizontal speed.
02:C98E  16  16   LDA #$F800
02:C991  16  16   STA $1C           ; Set upward velocity $F800, meaning eight pixels down per update before acceleration.
02:C993  16  16   SEP #$30
02:C995   8   8   STZ $1F
02:C997   8   8   LDA #$40          ; Use $40 units of downward acceleration.
02:C999   8   8   STA $1E
02:C99B   8   8   INC $36           ; Enable the producer tail.
02:C99D   8   8   LDA #$03
02:C99F   8   8   JSL $08C690       ; Install selector three.
02:C9A3   8   8   LDA #$2B
02:C9A5   8   8   JSL $00851E       ; Issue the control request with argument $2B.
02:C9A9   8   8   STZ $0B           ; Start at generation zero.
02:C9AB   8   8   LDA #$10
02:C9AD   8   8   STA $0000         ; First separation is 16 pixels.
02:C9B0   8   8   STZ $0001         ; Clear the high half of the absolute distance word.
02:C9B3   8   8   JSR $CA8C         ; Try to create a type 0 segment with parameter one.
02:C9B6   8   8   LDA #$04
02:C9B8   8   8   STA $03           ; Continue to phase four even if the item pool is full.
02:C9BA   8   8   RTS
```

### 02:C9BB

Motion of the source controls retirement of the chain.

```asm
; Source    M   X   Instruction       Interpretation
02:C9BB   8   8   JSL $00D98D       ; Integrate movement with downward acceleration.
02:C9BF   8   8   JSL $08CD5E       ; Refresh the producer contact result.
02:C9C3   8   8   LDA $2B
02:C9C5   8   8   BIT #$04          ; Test bit two of +$2B.
02:C9C7   8   8   BEQ $02:C9D6      ; A clear bit leaves the gate untouched.
02:C9C9   8   8   INC $1F5E         ; Increment the common gate. A nonzero result retires every segment on its own next controller visit.
02:C9CC   8   8   LDA #$0A
02:C9CE   8   8   JSL $08C690       ; Switch producer to selector $0A.
02:C9D2   8   8   LDA #$06
02:C9D4   8   8   STA $03           ; Enter the final substate.
02:C9D6   8   8   RTS
```

### 02:C9D7

Wait for the end flag in the producer script.

```asm
; Source    M   X   Instruction       Interpretation
02:C9D7   8   8   JSL $08C673       ; Tick the script.
02:C9DB   8   8   LDA $0F
02:C9DD   8   8   BPL $02:C9E5      ; Stay here until bit seven is set.
02:C9DF   8   8   LDA #$06
02:C9E1   8   8   STA $02           ; Then advance the outer sequence to six.
02:C9E3   8   8   STZ $03           ; Reset the substate.
02:C9E5   8   8   RTS
```

### 02:CA1D

Search 15 actor slots for the nearest ID $27.

```asm
; Source    M   X   Instruction       Interpretation
02:CA1D   8   8   REP #$10          ; Keep word indices throughout the scan.
02:CA1F   8  16   LDX #$7FFF
02:CA22   8  16   STX $38           ; Best absolute distance begins at $7FFF.
02:CA24   8  16   LDX #$0D18        ; First main actor at $0D18.
02:CA27   8  16   SEP #$20
02:CA29   8  16   LDA $0000,X
02:CA2C   8  16   BEQ $02:CA4C      ; Ignore vacant slots.
02:CA2E   8  16   LDA $000A,X
02:CA31   8  16   CMP #$27
02:CA33   8  16   BNE $02:CA4C      ; Keep only ID $27.
02:CA35   8  16   REP #$20
02:CA37  16  16   LDA $0005,X
02:CA3A  16  16   SEC
02:CA3B  16  16   SBC $09DD         ; Subtract player X.
02:CA3E  16  16   BPL $02:CA44      ; Preserve nonnegative distances.
02:CA40  16  16   EOR #$FFFF        ; Form a 16-bit absolute value for negative differences.
02:CA43  16  16   INC A
02:CA44  16  16   CMP $38
02:CA46  16  16   BCS $02:CA4C      ; A tie keeps the earlier slot.
02:CA48  16  16   STA $38           ; Store the new distance.
02:CA4A  16  16   STX $3A           ; Store the slot itself as a 16-bit low-memory pointer.
02:CA4C  16  16   REP #$20
02:CA4E  16  16   TXA
02:CA4F  16  16   CLC
02:CA50  16  16   ADC #$0040        ; Advance by $40 bytes.
02:CA53  16  16   TAX
02:CA54  16  16   CPX #$10D8
02:CA57  16  16   BCC $02:CA27      ; Stop before $10D8.
02:CA59  16  16   SEP #$20
02:CA5B   8  16   LDY $38
02:CA5D   8  16   CPY #$7FFF
02:CA60   8  16   BEQ $02:CA6D      ; The untouched sentinel reports failure.
02:CA62   8  16   LDX $3A           ; Retrieve the best slot pointer.
02:CA64   8  16   LDA #$01
02:CA66   8  16   STA $003B,X       ; Set its +$3B to one before returning success.
02:CA69   8  16   SEP #$30
02:CA6B   8   8   CLC               ; Clear carry for success.
02:CA6C   8   8   RTS
```

### 02:CA6D

No candidate within the initial limit.

```asm
; Source    M   X   Instruction       Interpretation
02:CA6D   8  16   SEP #$31          ; Return byte registers and set carry explicitly.
02:CA6F   8   8   RTS
```

### 02:CA70

Optional producer contact response.

```asm
; Source    M   X   Instruction       Interpretation
02:CA70   8   8   JSL $08D7D5       ; Query the overlapping record and shared pointer scratch.
02:CA74   8   8   BEQ $02:CA8B      ; Exit when no contact is reported.
02:CA76   8   8   CMP #$27
02:CA78   8   8   BNE $02:CA8B      ; Only ID $27 receives this request.
02:CA7A   8   8   REP #$10
02:CA7C   8  16   LDX $0000         ; Load the word pointer from absolute scratch.
02:CA7F   8  16   LDA #$06
02:CA81   8  16   STA $0001,X       ; Write primary state six.
02:CA84   8  16   STZ $0002,X       ; Reset secondary state.
02:CA87   8  16   SEP #$10
02:CA89   8   8   INC $34           ; Latch this response.
02:CA8B   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/x2-event-review.md`
- `docs/parity/native-code/x2/x2-actor-rightod.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-event-06.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`

## Open questions

- The record establishes an opportunity to spawn. Weather, active Rightods, player position, slot occupancy, per-pass timing and the actual number of descendants were not measured. The seven-item limit describes this producer starting at generation zero. The child equality test alone does not enforce an upper bound on arbitrary input bytes.
- The scan sets a request on a nearest candidate. The contact response can select another overlapping slot, since the later call reads a fresh pointer. The exact shape of the contact test, animation contents, other weather branches and time to impact are outside this review.
- The child constructor omits position fractions, a persistent parent pointer and an explicit lifetime countdown. Do not infer exact integer spacing after motion or unconditional group deletion on producer removal. Shared low WRAM addresses are context dependent. No live execution or port parity was tested.
