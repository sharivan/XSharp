# X1 — Power plant discharge source and delayed arc

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The stage 06 stream at $85:94D4 has 95 records. Nine type 2 records with selector $1F and parameter $12 occupy the Cartesian product of X 498, 818, 1138 and Y 678, 806, 934. The first dispatch sets a one-count timer. Subsequent zero crossings try to create enemy $45. Successful requests reload 64 counts for these placements. A full pool leaves zero and postpones retry for 256 emitter updates. The state handler runs before the power and camera tests. A disabled source clears its slot without rearming the placement. Camera retirement rearms it. The independent child waits 64 updates after setup and then moves left three pixels per motion update. Without earlier contact, its 107th move reaches 321 pixels and clears the slot. These are scheduled calls, not measured display frames.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| ROM stage 06 record | +$00 | 7 | The first discharge record at $85:94FC has header $02, integer Y 678, type ID $1F, parameter $12 and X 498. Three runs of three records begin at $85:94FC, $85:952A and $85:955F. X bit 15 marks the last item in each column. | `80:DD52`, `80:DD7B`, `80:DD87`, `80:DD8D`, `80:DD93`, `80:DD9B` |
| Bank $7E placement | +$00 | 1 | Zero permits a claim. The nine claim bytes are $FA1B, $FA20, $FA25, $FA39, $FA3E, $FA43, $FA5C, $FA61 and $FA66. Each belongs to a five-byte placement record. | `80:DD3C`, `80:DD75`, `82:8394` |
| Type 2 slot at D | +$00 | 1 | Activity byte. A new event receives 1 in a slot whose first word was zero. The regular pass admits any nonzero value and the alternate pass requires bit 7. | `80:DDA0`, `80:D3B9`, `80:D3DA` |
| Type 2 slot at D | +$01 | 1 | Even byte offset. Zero initializes the timer, 2 decrements it. | `87:FCE7`, `87:FCFE` |
| Type 2 slot at D | +$02 | 1 | Unsigned call counter. Initially 1, then 32 or 64 on success. A failed allocation leaves zero so the next attempt needs 256 more calls. | `87:FD02`, `87:FD05`, `87:FD0D`, `87:FD3A`, `87:FD41` |
| Type 2 slot at D | +$05 | 2 | World X in whole pixels, low 13 bits of the packed source position. Used for child spawn and the camera rectangle. | `80:DD96`, `80:DD9D`, `87:FD11`, `82:8071` |
| Type 2 slot at D | +$08 | 2 | World Y in whole pixels, used for child spawn and the camera rectangle. | `80:DD7E`, `80:DD84`, `87:FD19`, `82:8080` |
| Type 2 slot at D | +$0A | 1 | Type 2 selector $1F, doubled to a byte offset into the dispatch directory. | `80:DD8A`, `80:D3BD`, `80:D3DE` |
| Type 2 slot at D | +$0B | 1 | Parameter. Bit 4 selects the long interval when set. All eight bits go to the arc. Only $12 occurs in these placements. | `80:DD90`, `87:FD2B`, `87:FD32`, `87:FD34` |
| Type 2 slot at D | +$0C | 2 | Pointer to a placement state byte in bank $7E. Zero bypasses the rearm write. The direct release path clears the slot without dereferencing it. | `80:DDA7`, `82:838B`, `82:838D`, `82:8394` |
| Low WRAM | $1F90 | 1 | Power outage gate. BIT copies bit 6 into V. A set bit releases the emitter after its state handler. The stage review associates this flag with Storm Eagle defeat. | `87:FCEC`, `87:FCEF` |
| Low WRAM | $1E4D | 2 | Integer camera left for the horizontal retention test. | `82:8073` |
| Low WRAM | $1E50 | 2 | Integer camera top for the vertical retention test. | `82:8082` |
| Arc enemy slot | +$01 | 1 | Byte offset into the state word table at $87:BC0D. Values 0, 2 and 4 select setup, delay and movement. | `87:BBBE`, `82:827F`, `87:BC6E` |
| Arc enemy slot | +$05 | 2 | Integer X. Initial copy leaves the fractional byte at +$04 intact. | `87:FD13`, `87:BBDF` |
| Arc enemy slot | +$08 | 2 | Integer Y. Initial copy leaves the fractional byte at +$07 intact. | `87:FD1B`, `87:BBEF` |
| Arc enemy slot | +$0B | 1 | The low nibble selects velocity initialization. Mask $0C independently selects which axis moves and which distance is checked. | `87:FD2D`, `87:BC2A`, `87:BC2C`, `87:BC77`, `87:BBD9` |
| Arc enemy slot | +$1A | 2 | Signed horizontal speed in 8.8 pixels per update. The parameter $12 produces $FD00 or -3 pixels. | `82:82A3`, `87:BC49`, `87:BC51` |
| Arc enemy slot | +$1C | 2 | Signed upward speed in 8.8 pixels per update. The motion helper subtracts this value from Y. | `82:82A5`, `87:BC41`, `87:BC59` |
| Arc enemy slot | +$20 | 2 | Data-bank relative contact box pointer. $86:D22F begins with offsets 0,0 and radii 11,12 in pixels. | `87:BC28` |
| Arc enemy slot | +$33 | 1 | Delay of 64 scheduled calls after setup, independent of the emitter interval. | `87:BC65`, `87:BC68` |
| Arc enemy slot | +$34 | 1 | Copy of player health at $0BCF before the contact service. A change after the call triggers retirement. | `87:BBC6`, `87:BBCF` |
| Arc enemy slot | +$35 | 2 | Saved integer spawn X used by the horizontal travel limit. | `87:FD16`, `87:BBE2` |
| Arc enemy slot | +$37 | 2 | Saved integer spawn Y used by the vertical travel limit. | `87:FD1E`, `87:BBF2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82CE` | `D4 94` | `85` | `85:94D4` | `80:DB9D` | Stage 06 word at $85:82C2 + 2 times the stage. DBR is explicitly set to $85. |
| `82:82B5` | `07 83` | `82` | `82:8307` | `82:82AE` | Pool 2 selects the controller allocator by byte offset 4. |
| `80:F5EE` | `91 F6` | `80` | `80:F691` | `80:D3C1` | The regular controller pass doubles $1F to index $80:F5B0. |
| `87:FCF8` | `FC FC` | `87` | `87:FCFC` | `87:FCE9` | Emitter phase 0 sets up its first attempt. |
| `87:FCFA` | `05 FD` | `87` | `87:FD05` | `87:FCE9` | Emitter phase 2 decrements the timer. |
| `80:F97D` | `20 FB` | `80` | `80:FB20` | `80:D55A` | Enemy ID $45 selects the word at $80:F8F3 plus $8A. |
| `87:BC0D` | `13 BC` | `87` | `87:BC13` | `87:BBC0` | Arc step zero sets motion and starts its delay. |
| `87:BC0F` | `68 BC` | `87` | `87:BC68` | `87:BBC0` | Arc step 2 decrements the delay. |
| `87:BC11` | `75 BC` | `87` | `87:BC75` | `87:BBC0` | Arc step 4 integrates its selected axis. |
| `87:BC26` | `2F D2` | `86` | `86:D22F` | `87:BC25` | The immediate word is installed at +$20 by $87:BC28 and assumes the normal data bank $86. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Call the pool dispatcher with X=4 after doubling. It returns A8/X16. |
| `80:F692` | `E7 FC 87` | encoded | `87:FCE7` | `80:F691` | Long-call the $1F handler with the event slot in D and both widths eight. |
| `87:FCF2` | `98 83 82` | encoded | `82:8398` | `87:FCF1` | V set releases the event without clearing its placement claim. |
| `87:FD0A` | `21 83 82` | encoded | `82:8321` | `87:FD09` | Search the enemy pool independently of the event slot pool. Both allocator returns have A8/X16. |
| `87:FD45` | `6E 80 82` | encoded | `82:806E` | `87:FD44` | The bounds helper changes A width internally and does not use the index registers. |
| `87:FD4B` | `87 83 82` | encoded | `82:8387` | `87:FD4A` | Carry set clears the placement claim and releases only the emitter. |
| `80:FB21` | `BE BB 87` | encoded | `87:BBBE` | `80:FB20` | Enter the arc with the enemy slot in D. This dispatch is independent of the emitter. |
| `87:BBC9` | `03 9B 84` | encoded | `84:9B03` | `87:BBC8` | The shared contact helper considers the previous visibility state. |
| `87:BBD4` | `8F 80 82` | encoded | `82:808F` | `87:BBD3` | Refresh display eligibility for a surviving arc. |
| `87:BC07` | `98 83 82` | encoded | `82:8398` | `87:BC06` | Release the enemy slot directly. No placement rearm. |
| `87:BC14` | `7D 82 82` | encoded | `82:827D` | `87:BC13` | The common setup sets step 2 and clears both velocity words. |
| `87:BC60` | `07 8F 84` | encoded | `84:8F07` | `87:BC5F` | Initialize sequence zero without advancing movement. |
| `87:BC71` | `EA 8E 84` | encoded | `84:8EEA` | `87:BC70` | Advance the sequence during the wait, including the final waiting call. |
| `87:BC7C` | `3E 82 82` | encoded | `82:823E` | `87:BC7B` | Add the signed horizontal velocity, retaining the old fraction. |
| `87:BC83` | `5D 82 82` | encoded | `82:825D` | `87:BC82` | Subtract signed upward velocity from Y for vertical arcs. |
| `87:BC87` | `EA 8E 84` | encoded | `84:8EEA` | `87:BC86` | Advance once and return to the contact check. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB90

Resolve the stage event stream and WRAM arrays.

```asm
; Source    M   X   Instruction       Interpretation
80:DB90  16   8   SEP #$30          ; Use eight-bit indexes for the stage number. The preceding TCD set the direct page to zero.
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; The following absolute pointer lookup uses data bank $85.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; Double the stage number for a table of words.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Stage 06 reads the word at $85:82CE.
80:DBA0  16   8   STA $10           ; The source cursor starts at $94D4 for this stage.
80:DBA2  16   8   LDA #$F800
80:DBA5  16   8   STA $14           ; Initialize the bank-$7E column index cursor.
80:DBA7  16   8   LDA #$FA02
80:DBAA  16   8   STA $18           ; Initialize the five-byte placement cursor.
80:DBAC  16   8   STZ $00
80:DBAE  16   8   DEC $00           ; Use $FFFF as the prior column before the first record.
```

### 80:DD3C

Admit a candidate from the camera scanner.

```asm
; Source    M   X   Instruction       Interpretation
80:DD3C  16  16   LDA ($14)
80:DD3E  16  16   AND #$00FF        ; Extract the claim byte after the scan strip Y test.
80:DD41  16  16   BNE $80:DDAD      ; A claimed entry is skipped.
80:DD43  16  16   INY
80:DD44  16  16   INY
80:DD45  16  16   LDA ($14),Y       ; Y is now 3. Fetch the original source address from the placement record.
80:DD47  16  16   STA $18           ; Keep that address as the indirect source cursor.
80:DD49  16  16   PHB
80:DD4A  16  16   SEP #$20
80:DD4C   8  16   LDA #$85
80:DD4E   8  16   PHA
80:DD4F   8  16   PLB               ; Set DBR to $85.
80:DD50   8  16   SEP #$20
80:DD52   8  16   LDA ($18)
80:DD54   8  16   AND #$F8          ; The nine headers are $02, so their threshold operand is zero.
80:DD56   8  16   CMP $1FFE
80:DD59   8  16   BEQ $80:DD5D      ; An equal limit allows the event.
80:DD5B   8  16   BCS $80:DDAA      ; Only a greater threshold rejects it.
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; The low nibble selects pool 2.
80:DD64  16  16   ASL A
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; Call the pool dispatcher with X=4 after doubling. It returns A8/X16.
```

### 80:DD6A

Claim the placement and initialize the event slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; A full controller pool skips the claim and the slot writes.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB               ; Select bank $7E for the placement record.
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Write claim byte 1.
80:DD77   8  16   PLB               ; Return to source bank $85.
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Write low integer Y.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Write high integer Y.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Install event ID $1F.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Copy the complete parameter $12.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Copy low X.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Keep only five upper X bits.
80:DD9D   8  16   STA $0006,X       ; Finish integer X without the column flags.
80:DDA0   8  16   INC $0000,X       ; Activate the free slot while preserving phase zero.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Save the WRAM placement address so a proximity exit can rearm it.
80:DDAA  16  16   REP #$20          ; Normalize A after success or rejection.
80:DDAC  16  16   PLB               ; Restore the previous data bank.
```

### 82:82AC

Dispatch by source pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30
82:82AE  16  16   JMP ($82B1,X)     ; Pool 2 selects word $82:82B5 in the program bank.
```

### 82:8307

Reserve a 16-byte event controller.

```asm
; Source    M   X   Instruction       Interpretation
82:8307  16  16   REP #$30
82:8309  16  16   LDX #$1D08        ; Start at $1D08.
82:830C  16  16   LDA $0000,X
82:830F  16  16   BEQ $82:833B      ; A zero word at offset zero selects this slot.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance by 16 bytes.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08
82:831A  16  16   BCC $82:830C      ; The exclusive end $1E08 gives 16 candidates.
82:831C  16  16   SEP #$20
82:831E   8  16   LDA #$01          ; Exhaustion returns nonzero in the low accumulator.
82:8320   8  16   RTL
```

### 80:D3B1

Run the regular controller pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Begin with the first 16-byte event slot.
80:D3B6  16   8   TCD               ; Make the slot the direct page.
80:D3B7  16   8   SEP #$30          ; Select A8 and X8 before every handler, including after an allocation failure left X wide.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip only an inactive byte.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double the event ID to select a word.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Index $3E takes the wrapper at $80:F691.
80:D3C4   8   8   REP #$21          ; Clear carry and select A16 before advancing the direct page.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Continue below $1E08.
80:D3CF  16   8   SEP #$30          ; Restore both widths to eight.
80:D3D1   8   8   RTS
```

### 80:D3D2

Separate pass for slots with bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD               ; Use the same direct-page layout.
80:D3D8  16   8   SEP #$30          ; Reset widths before reading a slot.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip nonnegative activity bytes, including a newly claimed value of 1.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; The alternate pass uses the same word table.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC               ; Advance from the current direct page.
80:D3E8  16   8   ADC #$0010
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Use the same exclusive slot bound.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F691

Dispatch the power plant emitter.

```asm
; Source    M   X   Instruction       Interpretation
80:F691   8   8   JSL $87FCE7       ; Long-call the $1F handler with the event slot in D and both widths eight.
80:F695   8   8   RTS               ; Return to whichever pass selected this wrapper.
```

### 87:FCE7

Run the current state before testing the outage flag.

```asm
; Source    M   X   Instruction       Interpretation
87:FCE7   8   8   LDX $01           ; Use the event phase as an even byte offset.
87:FCE9   8   8   JSR ($FCF8,X)     ; The table contains setup and timed emission handlers.
87:FCEC   8   8   BIT $1F90         ; Read bit 6 of $1F90 into V after the state call. A is eight bits, and X can still be wide after allocation failure.
87:FCEF   8   8   BVC $87:FCF5      ; V clear continues to the camera test.
87:FCF1   8   8   JML $828398       ; V set releases the event without clearing its placement claim.
```

### 87:FCF5

Proceed to proximity retirement.

```asm
; Source    M   X   Instruction       Interpretation
87:FCF5   8   8   JMP $FD44         ; Tail-jump to the shared bounds check in this bank.
```

### 87:FCFC

Initialize the emitter.

```asm
; Source    M   X   Instruction       Interpretation
87:FCFC   8   8   LDA #$02
87:FCFE   8   8   STA $01           ; Choose the timed state for subsequent calls.
87:FD00   8   8   LDA #$01
87:FD02   8   8   STA $02           ; Start at 1. This handler returns without a decrement or spawn.
87:FD04   8   8   RTS
```

### 87:FD05

Count down to an enemy slot request.

```asm
; Source    M   X   Instruction       Interpretation
87:FD05   8   8   DEC $02           ; The decrement wraps from zero to 255 after allocation failure.
87:FD07   8   8   BNE $87:FD43      ; A nonzero remainder skips allocation.
87:FD09   8   8   JSL $828321       ; Search the enemy pool independently of the event slot pool. Both allocator returns have A8/X16.
```

### 87:FD0D

Create an arc and reload the short interval.

```asm
; Source    M   X   Instruction       Interpretation
87:FD0D   8  16   BNE $87:FD43      ; Failure goes straight to RTS with timer zero and X16. No request is made on the next 255 decrements.
87:FD0F   8  16   REP #$20
87:FD11  16  16   LDA $05
87:FD13  16  16   STA $0005,X       ; Write only the integer X word to the new slot.
87:FD16  16  16   STA $0035,X       ; Also save the integer launch X for retirement.
87:FD19  16  16   LDA $08
87:FD1B  16  16   STA $0008,X       ; Write only integer Y. The old fractions at +$04 and +$07 survive.
87:FD1E  16  16   STA $0037,X       ; Save the integer launch Y.
87:FD21  16  16   SEP #$20
87:FD23   8  16   LDA #$45
87:FD25   8  16   STA $000A,X       ; Set the enemy type to $45.
87:FD28   8  16   INC $0000,X       ; Increment the active byte without changing the phase byte.
87:FD2B   8  16   LDA $0B
87:FD2D   8  16   STA $000B,X       ; Forward all eight parameter bits. The slot receives no emitter pointer.
87:FD30   8  16   SEP #$10          ; Narrow the indexes only after the successful writes.
87:FD32   8   8   LDA $0B
87:FD34   8   8   AND #$10          ; Test interval bit 4 independently of the direction nibble.
87:FD36   8   8   BNE $87:FD3F      ; The stage 06 value $12 selects the long period.
87:FD38   8   8   LDA #$20
87:FD3A   8   8   STA $02           ; Bit 4 clear reloads 32 counts.
87:FD3C   8   8   JMP $FD43         ; Skip the long period assignment.
```

### 87:FD3F

Reload the long interval.

```asm
; Source    M   X   Instruction       Interpretation
87:FD3F   8   8   LDA #$40
87:FD41   8   8   STA $02           ; Store 64 counts only after a successful allocation.
87:FD43   8   8   RTS               ; Shared return. Wait and success paths have X8. A failed request reaches this RTS with X16.
```

### 87:FD44

Test camera distance after a powered state update.

```asm
; Source    M   X   Instruction       Interpretation
87:FD44   8   8   JSL $82806E       ; The bounds helper changes A width internally and does not use the index registers.
87:FD48   8   8   BCC $87:FD4E      ; Carry clear keeps the source alive.
87:FD4A   8   8   JML $828387       ; Carry set clears the placement claim and releases only the emitter.
```

### 87:FD4E

Return within the camera band.

```asm
; Source    M   X   Instruction       Interpretation
87:FD4E   8   8   RTL               ; Return to the wrapper without affecting any active arcs.
```

### 82:8321

Find an enemy slot for one arc.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Both widths become sixteen.
82:8323  16  16   LDX #$0E68        ; Begin at $0E68.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero first word is free.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Add the 64-byte enemy stride.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Stop at the exclusive end $1228 after at most 15 candidates.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Return A=1 and Z clear on exhaustion.
82:833A   8  16   RTL
```

### 82:833B

Return the free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z without narrowing the index. The caller claims the slot.
82:833D   8  16   RTL
```

### 82:806E

Compute the source retention rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera left from the source integer X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Add 64 to the difference before the unsigned comparison.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Reject a wrapped result of 384 or more. In room coordinates this keeps relative X from -64 through 319.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera top from integer Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; The same bias with threshold 352 keeps relative Y from -64 through 287.
82:808C  16   8   SEP #$20          ; Restore A8 without changing the comparison carry.
82:808E   8   8   RTL
```

### 82:8387

Rearm the original placement on a camera exit.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Ensure X16 even on the failed-allocation path.
82:838B   8  16   LDX $0C           ; Load the stored placement state address.
82:838D   8  16   BEQ $82:8398      ; An unlinked slot skips the WRAM write.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Switch DBR to $7E.
82:8394   8  16   STZ $0000,X       ; Zero the placement state so the scanner can claim it again.
82:8397   8  16   PLB               ; Restore DBR and fall through to slot release.
```

### 82:8398

Release a controller or child slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the activity and phase bytes together.
82:839C  16   8   STZ $02           ; Clear both timer bytes.
82:839E  16   8   STZ $0E           ; Clear the final controller word at +$0E. This entry leaves the bank-$7E placement state untouched.
82:83A0  16   8   SEP #$20          ; Only A width is restored here. The index width depends on the caller.
82:83A2   8   8   RTL
```

### 80:D500

Reach an active arc in the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start the ordinary enemy loop at the same pool base as the allocator.
80:D505  16   8   TCD               ; Install the enemy slot as direct page.
80:D506  16   8   SEP #$30          ; Use 8-bit A and indexes for each occupied slot.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; A zero activity byte skips dispatch.
80:D50C   8   8   JSR $D546         ; Save previous position and select a handler by type.
80:D50F   8   8   REP #$21          ; Widen A and clear carry for the 64-byte stride.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Loop while below $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Dispatch enemy type $45.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save previous integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save previous integer Y.
80:D550  16   8   SEP #$20          ; This path enters with A16. The alternate pass can enter here directly with A8.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Remove only flag bit 7, preserving lower visibility bits.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Type $45 selects byte offset $8A.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The word at $80:F97D points to the arc wrapper.
```

### 80:FB20

Call the child controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FB20   8   8   JSL $87BBBE       ; Enter the arc with the enemy slot in D. This dispatch is independent of the emitter.
80:FB24   8   8   RTS
```

### 87:BBBE

Run one arc state, check contact and measure horizontal travel.

```asm
; Source    M   X   Instruction       Interpretation
87:BBBE   8   8   LDX $01
87:BBC0   8   8   JSR ($BC0D,X)     ; Use child step 0, 2 or 4 before handling contact.
87:BBC3   8   8   LDA $0BCF
87:BBC6   8   8   STA $34           ; Save the player health byte as observed before contact.
87:BBC8   8   8   JSL $849B03       ; The shared contact helper considers the previous visibility state.
87:BBCC   8   8   LDA $0BCF
87:BBCF   8   8   CMP $34           ; Compare the entire health byte with the saved value.
87:BBD1   8   8   BNE $87:BC04      ; Any difference takes the release path before updating visibility or testing distance.
87:BBD3   8   8   JSL $82808F       ; Refresh display eligibility for a surviving arc.
87:BBD7   8   8   LDA $0B
87:BBD9   8   8   AND #$0C          ; Bits 2 or 3 select Y travel for the lifetime test.
87:BBDB   8   8   BNE $87:BBED      ; Any set bit takes the vertical calculation.
87:BBDD   8   8   REP #$20
87:BBDF  16   8   LDA $05
87:BBE1  16   8   SEC
87:BBE2  16   8   SBC $35           ; Horizontal travel is relative to the integer X saved at allocation.
87:BBE4  16   8   BCS $87:BBFA      ; If no borrow, the difference is already nonnegative.
87:BBE6  16   8   EOR #$FFFF
87:BBE9  16   8   INC A
87:BBEA  16   8   JMP $BBFA         ; After negation, compare the magnitude with the common limit.
```

### 87:BBED

Measure vertical travel and test either distance.

```asm
; Source    M   X   Instruction       Interpretation
87:BBED   8   8   REP #$20
87:BBEF  16   8   LDA $08
87:BBF1  16   8   SEC
87:BBF2  16   8   SBC $37           ; Subtract the original integer Y.
87:BBF4  16   8   BCS $87:BBFA      ; Skip negation if there was no borrow.
87:BBF6  16   8   EOR #$FFFF
87:BBF9  16   8   INC A
87:BBFA  16   8   CMP #$0140        ; Compare the selected absolute distance against 320 pixels with 16-bit A.
87:BBFD  16   8   BCS $87:BC04      ; At or beyond 320, retire. At three pixels per step this first occurs at 321.
87:BBFF  16   8   SEP #$20
87:BC01   8   8   JMP $BC0A         ; Below the threshold keep the slot active.
```

### 87:BC04

Retire the arc without touching its emitter.

```asm
; Source    M   X   Instruction       Interpretation
87:BC04   8   8   SEP #$20          ; The contact path arrives with A8 and the distance path with A16. Force A8 before the call.
87:BC06   8   8   JSL $828398       ; Release the enemy slot directly. No placement rearm.
87:BC0A   8   8   SEP #$20          ; The surviving branch also returns through this width restoration.
87:BC0C   8   8   RTL
```

### 87:BC13

Initialize the child and decode its low parameter nibble.

```asm
; Source    M   X   Instruction       Interpretation
87:BC13   8   8   JSL $82827D       ; The common setup sets step 2 and clears both velocity words.
87:BC17   8   8   LDA #$01
87:BC19   8   8   STA $27           ; Assign child health 1.
87:BC1B   8   8   STA $26           ; Assign contact damage 1.
87:BC1D   8   8   STA $30           ; Set the slot byte at +$30 to 1.
87:BC1F   8   8   LDA #$04
87:BC21   8   8   STA $12           ; Store 4 for the display dispatch.
87:BC23   8   8   REP #$20
87:BC25  16   8   LDA #$D22F
87:BC28  16   8   STA $20           ; Install the contact box pointer $D22F in the normal data bank $86.
87:BC2A  16   8   LDA $0B
87:BC2C  16   8   AND #$000F        ; Ignore the high byte of this word load and the high parameter nibble.
87:BC2F  16   8   CMP #$0001
87:BC32  16   8   BEQ $87:BC46      ; Nibble 1 selects positive X.
87:BC34  16   8   CMP #$0002
87:BC37  16   8   BEQ $87:BC4E      ; Nibble 2 selects negative X, used by all nine placements.
87:BC39  16   8   CMP #$0004
87:BC3C  16   8   BEQ $87:BC56      ; Nibble 4 selects negative upward velocity.
87:BC3E  16   8   LDA #$0300
87:BC41  16   8   STA $1C           ; The remaining inputs write positive upward velocity. Actual motion also depends on the axis mask.
87:BC43  16   8   JMP $BC5B         ; Join the common delay setup.
```

### 87:BC46

Set rightward motion.

```asm
; Source    M   X   Instruction       Interpretation
87:BC46  16   8   LDA #$0300
87:BC49  16   8   STA $1A           ; Store +768 subpixels per motion update.
87:BC4B  16   8   JMP $BC5B         ; Continue to delay setup.
```

### 87:BC4E

Set leftward motion for the packaged sources.

```asm
; Source    M   X   Instruction       Interpretation
87:BC4E  16   8   LDA #$FD00
87:BC51  16   8   STA $1A           ; Store -768 subpixels per motion update.
87:BC53  16   8   JMP $BC5B         ; Continue to delay setup.
```

### 87:BC56

Set downward motion and initialize the delay.

```asm
; Source    M   X   Instruction       Interpretation
87:BC56  16   8   LDA #$FD00
87:BC59  16   8   STA $1C           ; The vertical integrator subtracts $FD00, moving down three pixels.
87:BC5B  16   8   SEP #$20          ; All four setup paths now select A8.
87:BC5D   8   8   LDA #$00
87:BC5F   8   8   JSL $848F07       ; Initialize sequence zero without advancing movement.
87:BC63   8   8   LDA #$40
87:BC65   8   8   STA $33           ; Wait 64 state calls after setup.
87:BC67   8   8   RTS
```

### 87:BC68

Finish the delay without moving on the transition.

```asm
; Source    M   X   Instruction       Interpretation
87:BC68   8   8   DEC $33           ; Decrement the byte once.
87:BC6A   8   8   BNE $87:BC70      ; A nonzero timer skips the state change.
87:BC6C   8   8   LDA #$04
87:BC6E   8   8   STA $01           ; Store step 4. The motion handler runs on the following dispatch.
87:BC70   8   8   JSL $848EEA       ; Advance the sequence during the wait, including the final waiting call.
87:BC74   8   8   RTS
```

### 87:BC75

Choose horizontal or vertical integration.

```asm
; Source    M   X   Instruction       Interpretation
87:BC75   8   8   LDA $0B
87:BC77   8   8   AND #$0C          ; Movement and distance use the same two-bit axis mask.
87:BC79   8   8   BNE $87:BC82      ; Any set bit selects vertical integration.
87:BC7B   8   8   JSL $82823E       ; Add the signed horizontal velocity, retaining the old fraction.
87:BC7F   8   8   JMP $BC86         ; Both axes share the sequence advance.
```

### 87:BC82

Finish motion before contact.

```asm
; Source    M   X   Instruction       Interpretation
87:BC82   8   8   JSL $82825D       ; Subtract signed upward velocity from Y for vertical arcs.
87:BC86   8   8   JSL $848EEA       ; Advance once and return to the contact check.
87:BC8A   8   8   RTS
```

### 82:827D

Prepare common child state used by the arc.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Select step 2 before returning to child setup.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Set the common response field to 3.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; Index the two-byte type table using 2 times (type minus 1).
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X
82:828D   8   8   STA $16           ; Store the first entry byte as the sequence set.
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX               ; Use the second byte as the shared lookup index.
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Copy the selected slot attributes.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Copy the selected flags.
82:829F   8   8   STZ $30           ; The arc later replaces this zero with 1.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear horizontal velocity.
82:82A5  16   8   STZ $1C           ; Clear vertical velocity.
82:82A7  16   8   STZ $1E           ; Clear the adjacent motion word.
82:82A9  16   8   SEP #$20          ; Restore eight-bit A for the child.
82:82AB   8   8   RTL
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x1-power-plant.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/Entities/Logical/ElectricDischarge.cs`
- `XSharp/Engine/Entities/Effects/ElectricArc.cs`
- `XSharpShared/Engine/Levels/ElectricDischargeControl.cs`
- `XSharp.Tests/ElectricDischargeTests.cs`

## Open questions

- This is a static check of the pinned X1 USA image and its stage 06 package. Camera admission time, the pass order relative to a newly created arc, concurrent hits and live power transitions were not measured. No equivalence is asserted for other revisions.
- ElectricDischarge.OnThink checks DisabledByWeapon before advancing its timer. The native routine tests $1F90 bit 6 after the state call. A flag change on a due update could allow one last native request. Whether that change can occur during this stage remains unresolved. With the bit already set on entry, phase zero only sets the timer before removal.
- The exporter accepts direction nibbles 1, 2, 4 and 8. Native setup defaults other values to positive upward velocity, but movement independently selects an axis with mask $0C. For example zero would use the cleared horizontal speed. None of the nine source records uses an unsupported nibble.
- The ROM tests compare the source spans and the managed tests exercise timer rollover, delayed motion and preserved fractions. The optional original slot model and previous visibility contact gate still need paired runtime observation. The shared hit and display routines were not audited in full.
