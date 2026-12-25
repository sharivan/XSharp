# X1 — Slide Cannon owner and independent child allocation

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 2 ID $1E has eight placements in stage 07, all with parameter $01. The owner spends a platform attempt and then a gun attempt. A failed regular allocation ends the loop for that update and consumes the attempt. A separate small child is retried until its first successful allocation. Out-of-range owners rearm the placement. The children check the saved owner address against an active byte and ID $1E after their own updates. The ordinary scheduler visits regular and small children before the owner. Dispatch establishes 8-bit M and X. REP and SEP select wider indexes and arithmetic. Absolute low RAM uses the WRAM mirror, and TDC stores 16-bit parent slot addresses.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage 07 source in bank $85 | $9958 | 56 | Eight consecutive seven-byte rows at event indices 56 through 63. Header $02, Y word, ID $1E, parameter $01, packed X word. X is 1564 and Y values are 1348, 1492, 1572, 1700, 1876, 2164, 2292 and 2452. | `80:DB9D`, `80:DD87`, `80:DD8A`, `80:DD90`, `80:DD96`, `80:DD9D` |
| Low WRAM mirror | $1D08 | 256 | Sixteen 16-byte event records through base $1DF8. The ordinary pass accepts a nonzero active byte and the alternate pass requires bit seven. | `80:D3B3`, `80:D3BB`, `80:D3C7`, `80:D3CA`, `80:D3DC` |
| Type 2 owner direct page | +$01 | 1 | Zero initializes this owner. Value two preserves the budget and latch across eligible updates. | `82:FE74`, `82:FE76`, `82:FE8A` |
| Type 2 owner direct page | +$02 | 1 | Remaining regular attempts. Two initially, one after the platform attempt, zero after the gun attempt. Decrement precedes the trial and is not reversed on failure. | `82:FE7A`, `82:FE8C`, `82:FE93`, `82:FE9B`, `82:FF08` |
| Type 2 owner direct page | +$05 | 2 | Unsigned integer world X in pixels. Signed relative offsets are added modulo 65536. | `82:FEE8`, `82:FEEB`, `82:FF43`, `82:FF46` |
| Type 2 owner direct page | +$08 | 2 | World Y in pixels. Subtract zero for platform, sixteen for gun and eight for the small child. | `82:FEF1`, `82:FEF4`, `82:FF4C`, `82:FF4F` |
| Type 2 owner direct page | +$0A | 1 | ID $1E identifies the owner in both child checks. It is independent of the three child IDs or roles. | `80:DD8A`, `80:D3BD`, `87:B269`, `87:B26C`, `87:F509`, `87:F50C` |
| Type 2 owner direct page | +$0B | 1 | Zero puts the platform and gun to the right with negative initial travel. Any nonzero byte places them on the left with positive travel. Copied unchanged to each regular child. | `80:DD90`, `82:FE9F`, `82:FEA1`, `82:FF0D`, `82:FF0F`, `87:B2DC`, `87:B2E1` |
| Type 2 owner direct page | +$0C | 2 | Low address of the placement state in bank $7E. The rearm path clears that byte if the pointer is nonzero. | `80:DDA7`, `82:838B`, `82:838D`, `82:8394` |
| Type 2 owner direct page | +$0F | 1 | Small-effect success latch. Zero while pending. Set to one only after finding a small record. Cleared with the last word on owner release. | `82:FE7C`, `82:FF17`, `82:FF19`, `82:FF32`, `82:839E` |
| Low WRAM mirror | $0000 | 2 | Signed horizontal scratch offset in pixels. Parameter one gives -32 for platform and -48 for gun. Parameter zero mirrors the signs. | `82:FEB0`, `82:FEB9`, `82:FEC9`, `82:FED2`, `82:FEEB` |
| Low WRAM mirror | $0002 | 2 | Nonnegative vertical scratch magnitude subtracted from Y. | `82:FEDC`, `82:FEE5`, `82:FEF4` |
| Low WRAM mirror | $0E68 | 960 | Fifteen regular records at 64-byte stride, ending before $1228. A vacant first word permits allocation. | `82:8323`, `82:8326`, `82:832D`, `82:8331` |
| Low WRAM mirror | $1928 | 992 | Thirty-one small records at 32-byte stride, ending before $1D08. Independent of regular allocation. | `82:82D5`, `82:82D8`, `82:82DF`, `82:82E3` |
| Regular child in the $0E68 pool | +$36 | 2 | Owner direct page saved by TDC. The child reads its active byte and ID using this low RAM address. | `82:FEFA`, `82:FEFB`, `87:B262`, `87:B264`, `87:B269` |
| Regular child in the $0E68 pool | +$38 | 1 | Role one is the platform with shot exclusion. Role zero is the gun with the terrain and contact calls. | `82:FF0A`, `87:B21B`, `87:B254`, `87:B2A7`, `87:B2AD` |
| Regular child in the $0E68 pool | +$1A | 2 | Initial signed 8.8 horizontal speed. Stage 07 starts both roles at +1 pixel per movement step after the initial wait. | `87:B2E6`, `87:B2EE`, `87:B2F4` |
| Small child in the $1928 pool | +$02 | 1 | Mode two preserves the owner pointer and indexes the linked update by byte displacement two. | `82:FF3E`, `87:F47D`, `87:F481`, `87:F4BE` |
| Small child in the $1928 pool | +$0B | 1 | Subtype three selects a four-byte descriptor at byte offset twelve. | `82:FF2D`, `87:F490`, `87:F492`, `87:F493`, `87:F495` |
| Small child in the $1928 pool | +$1E | 2 | Owner RAM address preserved in linked mode. The other initialization branch repurposes this word as a timer. | `82:FF56`, `87:F481`, `87:F488`, `87:F502`, `87:F504` |
| Low WRAM mirror | $1E4D | 2 | Camera left used for the horizontal test. Signed relative interval [-64,320) represented by an unsigned biased comparison. | `82:8073`, `82:8077`, `82:807A` |
| Low WRAM mirror | $1E50 | 2 | Camera top for the vertical test. Relative interval [-64,288). | `82:8082`, `82:8086`, `82:8089` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82D0` | `B6 97` | `85` | `85:97B6` | `80:DB9D` | Stage 07 stream word at $82C2 plus twice the stage, with DB set to $85. |
| `80:F5EC` | `8C F6` | `80` | `80:F68C` | `80:D3C1` | Type 2 directory word for ID $1E at $F5B0 plus $3C. Alternate dispatch at $80:D3E2 uses this same word. |
| `80:F971` | `02 FB` | `80` | `80:FB02` | `80:D55A` | Regular actor $3F dispatch word at $F8F3 plus $7E. |
| `87:B279` | `83 B2` | `87` | `87:B283` | `87:B218` | Initial state of the two regular children in program bank $87. |
| `80:F43F` | `63 F5` | `80` | `80:F563` | `80:D36F` | Small ID $38 dispatch word at $F3CF plus $70. |
| `87:F4C5` | `F8 F4` | `87` | `87:F4F8` | `87:F4C0` | Mode two selects the second bank-local handler word. |
| `80:F68D` | `74 FE 82` | encoded | `82:FE74` | `80:F68C` | Event $1E veneer calls the reviewed owner. |
| `80:FB03` | `16 B2 87` | encoded | `87:B216` | `80:FB02` | Regular $3F veneer calls the platform and gun controller. |
| `80:F564` | `77 F4 87` | encoded | `87:F477` | `80:F563` | Small $38 veneer calls the linked effect. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Ordinary owner scan. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Alternate owner scan. |
| `82:FE7F` | `6E 80 82` | encoded | `82:806E` | `82:FE7E` | Camera admission rectangle. |
| `82:FE85` | `87 83 82` | encoded | `82:8387` | `82:FE84` | Rearm the placement and release the owner. |
| `82:FE98` | `21 83 82` | encoded | `82:8321` | `82:FE97` | Regular first-free allocator. |
| `82:FF1E` | `D3 82 82` | encoded | `82:82D3` | `82:FF1D` | Small first-free allocator. |
| `87:B273` | `98 83 82` | encoded | `82:8398` | `87:B272` | Release an invalid regular child. |
| `87:F513` | `98 83 82` | encoded | `82:8398` | `87:F512` | Release an invalid small child. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB90

Select the stage event stream with D already zero.

```asm
; Source    M   X   Instruction       Interpretation
80:DB90  16   8   SEP #$30          ; Set byte widths.
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Install data bank $85.
80:DB96   8   8   LDA $1F7A         ; Stage $07 selects offset $0E after doubling.
80:DB99   8   8   ASL A
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20          ; Widen A for a table word.
80:DB9D  16   8   LDA $82C2,X       ; Stage 07 resolves through $85:82D0 to $85:97B6. The eight consecutive owner headers run from $85:9958 through $85:9989 at stride seven.
80:DBA0  16   8   STA $10           ; Save the source cursor.
```

### 80:DD87

Populate a newly allocated slot from a source record in bank $85.

```asm
; Source    M   X   Instruction       Interpretation
80:DD87   8  16   LDA ($18),Y       ; Y is three on this part of successful admission.
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Copy the controller ID.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Copy the placement parameter unchanged.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Write low X.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Keep five upper X coordinate bits.
80:DD9D   8  16   STA $0006,X       ; Commit high X.
80:DDA0   8  16   INC $0000,X       ; Increment the active byte, leaving the vacant phase byte zero.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Link to the bank $7E placement state by its low address.
```

### 80:D267

Regular actors are visited before the small and event passes.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero selects the normal actor pass.
80:D26C   8   8   JSR $D51D         ; Otherwise run the alternate pass.
80:D26F   8   8   BRA $80:D274      ; Rejoin the main sequence.
```

### 80:D271

Regular pass and selection of the small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Walk regular actors, including prior $3F records.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C         ; Temporarily set the high bit.
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282      ; Skip the next service on nonzero $1F19.
80:D27E   8   8   JSL $819D5D       ; Call the intervening service.
80:D282   8   8   STZ $1F1C         ; Clear the temporary byte.
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; A nonzero switch bypasses three calls.
80:D28A   8   8   JSR $DDF1         ; First intervening pass.
80:D28D   8   8   JSR $D55D         ; Second intervening pass.
80:D290   8   8   JSR $DEF1         ; Third intervening pass.
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary small-effect loop.
80:D298   8   8   JSR $D380         ; Otherwise run the alternate small-effect pass.
80:D29B   8   8   BRA $80:D2A0      ; Continue with event selection.
```

### 80:D29D

Small effects are visited before the event owner.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Run the normal small-object loop, including earlier $38 records.
80:D2A0   8   8   LDX $1F18         ; Read the type 2 pass selector.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero selects the normal owner scan.
80:D2A5   8   8   JSR $D3D2         ; Otherwise only slots with bit seven set are dispatched.
80:D2A8   8   8   BRA $80:D2AD      ; Join the scheduler tail.
```

### 80:D2AA

Invoke the ordinary type 2 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; New children cannot be visited retroactively by the earlier regular and small passes.
```

### 80:D3B1

Type 2 scan over sixteen direct pages.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; First owner slot is $1D08.
80:D3B6  16   8   TCD               ; Set D to the current slot.
80:D3B7  16   8   SEP #$30          ; Use byte A and byte indexes during dispatch.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip an inactive record.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double $1E to offset $3C.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; The word at $80:F5EC selects $80:F68C in the program bank.
80:D3C4   8   8   REP #$21          ; Widen A and clear carry after the controller returns.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Step by sixteen from D.
80:D3CA  16   8   CMP #$1E08        ; Exclusive end address.
80:D3CD  16   8   BCC $80:D3B6      ; Repeat below $1E08.
80:D3CF  16   8   SEP #$30          ; Reset both widths to eight.
80:D3D1   8   8   RTS
```

### 80:D3D2

Alternate type 2 pass has a stricter active test.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08        ; Begin at the same slot base.
80:D3D7  16   8   TCD               ; Select this direct page.
80:D3D8  16   8   SEP #$30          ; Normalize widths.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; A clear bit seven skips dispatch even when the active byte is one.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Use the same bank-local table and doubled ID.
80:D3E5   8   8   REP #$21          ; Normalize A and carry.
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010        ; Use the same 16-byte stride.
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Continue below the exclusive end.
80:D3F0  16   8   SEP #$30          ; Restore byte widths.
80:D3F2   8   8   RTS
```

### 80:F68C

Type 2 ID $1E veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F68C   8   8   JSL $82FE74       ; Call the owner in bank $82 with D identifying the event record.
80:F690   8   8   RTS               ; Return to the type 2 scanner.
```

### 82:FE74

Initialize attempt budget and small-effect latch before the proximity test.

```asm
; Source    M   X   Instruction       Interpretation
82:FE74   8   8   LDX $01           ; Read the phase in byte mode.
82:FE76   8   8   BNE $82:FE7E      ; Existing owners keep their remaining attempts and latch.
82:FE78   8   8   LDA #$02
82:FE7A   8   8   STA $02           ; Seed two regular attempts.
82:FE7C   8   8   STZ $0F           ; Clear the small-effect success latch.
82:FE7E   8   8   JSL $82806E       ; Test camera distance on every invocation.
82:FE82   8   8   BCC $82:FE88      ; Clear carry keeps the owner active.
82:FE84   8   8   JML $828387       ; Otherwise rearm the placement and release this slot.
```

### 82:FE88

Commit initialization and inspect the regular budget.

```asm
; Source    M   X   Instruction       Interpretation
82:FE88   8   8   LDA #$02
82:FE8A   8   8   STA $01           ; Save phase two before allocation so failure cannot reinitialize the counter.
82:FE8C   8   8   LDA $02
82:FE8E   8   8   BNE $82:FE93      ; A nonzero budget authorizes another regular attempt.
82:FE90   8   8   JMP $FF17         ; Once exhausted, continue to the small-effect gate.
```

### 82:FE93

Spend one attempt before searching for a regular record.

```asm
; Source    M   X   Instruction       Interpretation
82:FE93   8   8   DEC $02           ; The decremented count is also the intended child role.
82:FE95   8   8   REP #$10          ; Use 16-bit indexes for a slot address.
82:FE97   8  16   JSL $828321       ; Search the 15 regular records. Success leaves word X and byte A.
82:FE9B   8  16   BNE $82:FF17      ; Failure ends the regular loop for this update with no refund. The small-effect path still runs.
82:FE9D   8  16   REP #$20          ; Widen A for coordinate arithmetic.
82:FE9F  16  16   LDA $0B
82:FEA1  16  16   AND #$00FF        ; Isolate the parameter from the adjacent pointer byte.
82:FEA4  16  16   BEQ $82:FEBF      ; Zero selects positive horizontal offsets.
82:FEA6  16  16   LDA $02
82:FEA8  16  16   AND #$00FF
82:FEAB  16  16   BEQ $82:FEB6      ; Role zero selects the farther negative offset.
82:FEAD  16  16   LDA #$FFE0
82:FEB0  16  16   STA $0000         ; Store signed -32 pixels for the nonzero-parameter platform.
82:FEB3  16  16   JMP $FED5         ; Join vertical placement.
```

### 82:FEB6

Nonzero parameter, gun role.

```asm
; Source    M   X   Instruction       Interpretation
82:FEB6  16  16   LDA #$FFD0
82:FEB9  16  16   STA $0000         ; Store signed -48 pixels from the owner.
82:FEBC  16  16   JMP $FED5         ; Join vertical placement.
```

### 82:FEBF

Zero parameter, mirrored layout.

```asm
; Source    M   X   Instruction       Interpretation
82:FEBF  16  16   LDA $02
82:FEC1  16  16   AND #$00FF        ; Isolate the role.
82:FEC4  16  16   BEQ $82:FECF      ; Role zero selects the farther positive offset.
82:FEC6  16  16   LDA #$0020
82:FEC9  16  16   STA $0000         ; Store +32 pixels for the platform.
82:FECC  16  16   JMP $FED5         ; Join vertical placement.
```

### 82:FECF

Zero parameter, gun role.

```asm
; Source    M   X   Instruction       Interpretation
82:FECF  16  16   LDA #$0030
82:FED2  16  16   STA $0000         ; Store +48 pixels from the owner.
```

### 82:FED5

Determine vertical displacement from the role.

```asm
; Source    M   X   Instruction       Interpretation
82:FED5  16  16   LDA $02
82:FED7  16  16   AND #$00FF        ; Isolate the remaining count.
82:FEDA  16  16   BEQ $82:FEE2      ; Role zero selects the elevated gun.
82:FEDC  16  16   STZ $0002         ; The platform keeps owner Y.
82:FEDF  16  16   JMP $FEE8         ; Join the coordinate calculations.
```

### 82:FEE2

Gun height adjustment.

```asm
; Source    M   X   Instruction       Interpretation
82:FEE2  16  16   LDA #$0010
82:FEE5  16  16   STA $0002         ; Stage sixteen pixels for subtraction from Y.
```

### 82:FEE8

Initialize one regular child and immediately continue after success.

```asm
; Source    M   X   Instruction       Interpretation
82:FEE8  16  16   LDA $05
82:FEEA  16  16   CLC
82:FEEB  16  16   ADC $0000         ; Add the signed offset to owner X modulo 65536.
82:FEEE  16  16   STA $0005,X       ; Store the integer X word.
82:FEF1  16  16   LDA $08
82:FEF3  16  16   SEC
82:FEF4  16  16   SBC $0002         ; Subtract zero or sixteen pixels.
82:FEF7  16  16   STA $0008,X       ; Store the integer Y word.
82:FEFA  16  16   TDC               ; D still identifies the event owner.
82:FEFB  16  16   STA $0036,X       ; Store its address in the child.
82:FEFE  16  16   SEP #$20          ; Restore byte A while keeping word X.
82:FF00   8  16   LDA #$3F
82:FF02   8  16   STA $000A,X       ; Use regular actor ID $3F for both roles.
82:FF05   8  16   INC $0000,X       ; Mark the slot active.
82:FF08   8  16   LDA $02
82:FF0A   8  16   STA $0038,X       ; Copy the remaining count as role one for platform or zero for gun.
82:FF0D   8  16   LDA $0B
82:FF0F   8  16   STA $000B,X       ; Copy the complete owner parameter byte.
82:FF12   8  16   SEP #$10          ; Restore byte indexes.
82:FF14   8   8   JMP $FE88         ; A second successful trial can occur during the same owner update.
```

### 82:FF17

Try the small child independently of the regular results.

```asm
; Source    M   X   Instruction       Interpretation
82:FF17   8   8   LDA $0F           ; A is eight bits. The failed regular trial can arrive with word X, the exhausted path with byte X.
82:FF19   8   8   BNE $82:FF59      ; Prior success suppresses further attempts.
82:FF1B   8   8   REP #$10          ; Normalize indexes to 16 bits.
82:FF1D   8  16   JSL $8282D3       ; Search the separate 31-record pool.
82:FF21   8  16   BNE $82:FF59      ; A failed search leaves the latch clear for the next update.
```

### 82:FF23

Initialize one linked small object even if neither regular child was admitted.

```asm
; Source    M   X   Instruction       Interpretation
82:FF23   8  16   INC $0000,X       ; Activate the small slot.
82:FF26   8  16   LDA #$38
82:FF28   8  16   STA $000A,X       ; Set ID $38 in the small-object category.
82:FF2B   8  16   LDA #$03
82:FF2D   8  16   STA $000B,X       ; Set subtype three.
82:FF30   8  16   LDA #$01
82:FF32   8  16   STA $0F           ; Set the owner latch only after successful allocation.
82:FF34   8  16   LDA #$00
82:FF36   8  16   STA $0011,X       ; Clear the small attributes byte.
82:FF39   8  16   STA $000C,X       ; Clear local +$0C.
82:FF3C   8  16   LDA #$02
82:FF3E   8  16   STA $0002,X       ; Use linked mode two.
82:FF41   8  16   REP #$20          ; Widen A for position and link words.
82:FF43  16  16   LDA $05
82:FF45  16  16   SEC
82:FF46  16  16   SBC #$0024        ; Always subtract 36 pixels, independent of the owner parameter.
82:FF49  16  16   STA $0005,X       ; Commit small X.
82:FF4C  16  16   LDA $08
82:FF4E  16  16   SEC
82:FF4F  16  16   SBC #$0008        ; Subtract eight pixels from Y.
82:FF52  16  16   STA $0008,X       ; Commit small Y.
82:FF55  16  16   TDC
82:FF56  16  16   STA $001E,X       ; Save D as the owner address at the end of the 32-byte slot.
```

### 82:FF59

Common owner return.

```asm
; Source    M   X   Instruction       Interpretation
82:FF59  16  16   SEP #$30          ; The successful child path arrives with both widths 16. Latch or failure paths can arrive narrower. SEP restores byte A and indexes on every path.
82:FF5B   8   8   RTL
```

### 82:806E

Unsigned upper-exclusive proximity bounds.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20          ; Widen A only.
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera left.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Bias by 64 pixels modulo 65536.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Carry set rejects relative X outside -64 through +319.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera top.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040        ; Apply the same bias.
82:8089  16   8   CMP #$0160        ; Carry stays clear for relative Y from -64 through +287 inclusive.
82:808C  16   8   SEP #$20          ; Restore byte A without altering carry.
82:808E   8   8   RTL
```

### 82:8387

Rearm the placement and release the owner.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Use a word index for the pointer.
82:838B   8  16   LDX $0C
82:838D   8  16   BEQ $82:8398      ; A zero link skips the banked write.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Select bank $7E.
82:8394   8  16   STZ $0000,X       ; Reset the linked placement state to zero.
82:8397   8  16   PLB               ; Restore the data bank.
82:8398   8  16   REP #$20          ; Plain release entry also used by the children.
82:839A  16  16   STZ $00           ; Clear activation and phase.
82:839C  16  16   STZ $02           ; Clear the remaining budget and adjacent byte.
82:839E  16  16   STZ $0E           ; Clear the last word of this event slot including the latch.
82:83A0  16  16   SEP #$20          ; Restore byte A. This entry leaves X wide.
82:83A2   8  16   RTL
```

### 82:8321

First-free regular search.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8  16   REP #$30          ; Make both widths 16.
82:8323  16  16   LDX #$0E68        ; Start at $0E68.
82:8326  16  16   LDA $0000,X       ; Read activation and phase as one word.
82:8329  16  16   BEQ $82:833B      ; A zero word selects the vacant exit.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance 64 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Continue below $1228 for 15 total records.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Return one with Z clear if full.
82:833A   8  16   RTL
```

### 82:82D3

First-free small-object search.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Widen A and indexes.
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Zero occupancy word selects the current slot.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Continue below $1D08 for 31 records.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return one with Z clear if full.
82:82EC   8  16   RTL
```

### 82:833B

Shared vacant exit.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together. X retains the free slot address. The caller marks it active.
82:833D   8  16   RTL
```

### 80:D546

Resolve the regular child in the normal enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20          ; Widen A with byte indexes from the normal loop.
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save Y.
80:D550  16   8   SEP #$20          ; Restore byte A.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the prior submission bit.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double regular ID $3F to offset $7E.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The word at $80:F971 selects the regular veneer.
```

### 80:FB02

Regular $3F veneer for both roles.

```asm
; Source    M   X   Instruction       Interpretation
80:FB02   8   8   JSL $87B216       ; Call the shared Slide Cannon controller.
80:FB06   8   8   RTS               ; Return to the regular scan.
```

### 87:B216

Run the selected regular child state before role-specific handling.

```asm
; Source    M   X   Instruction       Interpretation
87:B216   8   8   LDX $01           ; The vacant word supplied an initial phase of zero.
87:B218   8   8   JSR ($B279,X)     ; The first word selects the common initializer.
87:B21B   8   8   LDA $38
87:B21D   8   8   BNE $87:B230      ; The platform skips the center probe.
87:B21F   8   8   JSL $8490A0       ; The gun calls the terrain probe.
87:B223   8   8   CMP #$00
87:B225   8   8   BNE $87:B22C      ; Nonzero takes the blocked branch.
87:B227   8   8   STZ $30           ; Zero allows weapon scans.
87:B229   8   8   JMP $B230         ; Join combat processing.
```

### 87:B254

Regular child parent validation follows presentation.

```asm
; Source    M   X   Instruction       Interpretation
87:B254   8   8   LDA $38
87:B256   8   8   BNE $87:B25C      ; Platform role one skips the player damage call.
87:B258   8   8   JSL $849B03       ; The gun requests contact processing.
87:B25C   8   8   JSL $8280B4       ; Present the child before validating its owner.
87:B260   8   8   REP #$10          ; Use word indexes for the parent address.
87:B262   8  16   LDX $36           ; Load the link saved at $82:FEFB.
87:B264   8  16   LDA $0000,X
87:B267   8  16   BEQ $87:B270      ; An inactive owner causes release.
87:B269   8  16   LDA $000A,X       ; Check the current ID of the referenced slot.
87:B26C   8  16   CMP #$1E
87:B26E   8  16   BEQ $87:B276      ; An active $1E suffices. No coordinate or generation test is present.
87:B270   8  16   SEP #$10          ; Restore byte indexes. The lethal path can also enter here with byte X.
87:B272   8   8   JSL $828398       ; Release only this child.
87:B276   8   8   SEP #$10          ; Restore byte indexes before returning.
87:B278   8   8   RTL
```

### 87:B283

Initialize shared actor state and distinguish the platform.

```asm
; Source    M   X   Instruction       Interpretation
87:B283   8   8   JSL $82827D       ; Initialize a regular actor.
87:B287   8   8   LDA $11
87:B289   8   8   AND #$0E
87:B28B   8   8   STA $3B           ; Save bits one through three.
87:B28D   8   8   STZ $29           ; Clear local $29.
87:B28F   8   8   STZ $2A           ; Clear local $2A.
87:B291   8   8   LDA $0B
87:B293   8   8   BEQ $87:B29B      ; Parameter zero bypasses the facing bit write.
87:B295   8   8   LDA #$40
87:B297   8   8   ORA $11
87:B299   8   8   STA $11           ; Nonzero sets bit six.
87:B29B   8   8   LDA #$06
87:B29D   8   8   STA $27           ; Set six HP.
87:B29F   8   8   LDA #$02
87:B2A1   8   8   STA $26           ; Store two points of contact damage.
87:B2A3   8   8   LDA #$08
87:B2A5   8   8   STA $12           ; Set the draw selector.
87:B2A7   8   8   LDA $38
87:B2A9   8   8   BEQ $87:B2B8      ; Role zero selects gun initialization.
87:B2AB   8   8   LDA #$01
87:B2AD   8   8   STA $30           ; Set the platform weapon exclusion.
87:B2AF   8   8   STZ $39           ; Set platform idle selector zero.
87:B2B1   8   8   LDA #$04
87:B2B3   8   8   STA $3A           ; Set the alternate selector.
87:B2B5   8   8   JMP $B2C2         ; Join common setup.
```

### 87:B2B8

Gun setup and platform rectangle selection.

```asm
; Source    M   X   Instruction       Interpretation
87:B2B8   8   8   LDA #$01
87:B2BA   8   8   STA $28           ; Set gun damage row one.
87:B2BC   8   8   STA $39           ; Set gun idle selector one.
87:B2BE   8   8   LDA #$05
87:B2C0   8   8   STA $3A           ; Set the alternate selector.
87:B2C2   8   8   STZ $34           ; Clear local $34.
87:B2C4   8   8   STZ $35           ; Clear local $35.
87:B2C6   8   8   REP #$20          ; Widen A to select the rectangle address.
87:B2C8  16   8   LDA $38
87:B2CA  16   8   AND #$00FF
87:B2CD  16   8   BEQ $87:B2D7      ; Role zero selects the gun rectangle.
87:B2CF  16   8   LDA #$D1BC
87:B2D2  16   8   STA $20           ; Platform rectangle low word $D1BC.
87:B2D4  16   8   JMP $B2DC         ; Join speed setup.
```

### 87:B2D7

Gun rectangle and positive travel speed.

```asm
; Source    M   X   Instruction       Interpretation
87:B2D7  16   8   LDA #$D1C1
87:B2DA  16   8   STA $20           ; Store the gun rectangle low word $D1C1.
87:B2DC  16   8   LDA $0B
87:B2DE  16   8   AND #$00FF        ; Isolate the inherited parameter for both roles.
87:B2E1  16   8   BEQ $87:B2EB      ; Zero selects negative speed.
87:B2E3  16   8   LDA #$0100
87:B2E6  16   8   STA $1A           ; Nonzero sets +$0100, one pixel per movement step in 8.8 units.
87:B2E8  16   8   JMP $B2F0         ; Join the initial wait.
```

### 87:B2EB

Mirrored travel speed and common wait.

```asm
; Source    M   X   Instruction       Interpretation
87:B2EB  16   8   LDA #$FF00
87:B2EE  16   8   STA $1A           ; Store -$0100 for parameter zero.
87:B2F0  16   8   SEP #$20          ; Return to byte operations.
87:B2F2   8   8   LDA #$5A
87:B2F4   8   8   STA $33           ; Set both roles to an initial 90-update wait.
87:B2F6   8   8   LDA $39
87:B2F8   8   8   JSL $848F07       ; Initialize the chosen script.
87:B2FC   8   8   RTS
```

### 80:D361

Normal small-object dispatch with D on the current record.

```asm
; Source    M   X   Instruction       Interpretation
80:D361  16   8   SEP #$30          ; Normalize both widths.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive slots.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the prior submission bit.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double small ID $38 to offset $70.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Select the veneer through $80:F43F.
```

### 80:F563

Small $38 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F563   8   8   JSL $87F477       ; Call the small-object controller.
80:F567   8   8   RTS               ; Return to the scanner.
```

### 87:F477

Mode two preserves the owner pointer during small-object setup.

```asm
; Source    M   X   Instruction       Interpretation
87:F477   8   8   LDA $01
87:F479   8   8   BNE $87:F4BE      ; Existing records dispatch by mode.
87:F47B   8   8   INC $01           ; Advance phase on the initial call.
87:F47D   8   8   LDA $02
87:F47F   8   8   CMP #$02
87:F481   8   8   BEQ $87:F48A      ; Mode two bypasses the write that would replace the owner address with a timer.
87:F483   8   8   REP #$20
87:F485  16   8   LDA #$0100
87:F488  16   8   STA $1E           ; Other modes initialize +$1E as a word timer.
87:F48A  16   8   SEP #$20          ; Normalize A after the join.
87:F48C   8   8   LDA #$10
87:F48E   8   8   STA $03           ; Set a local timer to sixteen.
87:F490   8   8   LDA $0B           ; Load subtype three.
87:F492   8   8   ASL A
87:F493   8   8   ASL A             ; Two shifts give a four-byte record stride.
87:F494   8   8   TAY
87:F495   8   8   LDA $E3FA,Y       ; Index the data-bank table by scaled subtype.
87:F498   8   8   TAX
87:F499   8   8   LDA $7F8200,X
87:F49D   8   8   STA $18           ; Store the runtime mapping byte.
87:F49F   8   8   LDA $11
87:F4A1   8   8   AND #$70
87:F4A3   8   8   STA $11           ; Preserve bits four through six.
87:F4A5   8   8   LDA $7F8300,X
87:F4A9   8   8   AND #$0F
87:F4AB   8   8   TSB $11           ; Merge the selected low nibble.
87:F4AD   8   8   LDA $E3FD,Y
87:F4B0   8   8   STA $12           ; Store the draw selector.
87:F4B2   8   8   LDA $E3FB,Y
87:F4B5   8   8   STA $16           ; Store the assembly selector.
87:F4B7   8   8   LDA $E3FC,Y
87:F4BA   8   8   JML $848F07       ; Initialize the script and return through the shared service.
```

### 87:F4BE

Small mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:F4BE   8   8   LDX $02           ; Use the mode as an already scaled byte offset.
87:F4C0   8   8   JMP ($F4C3,X)     ; Offset two selects the linked update at $87:F4F8.
```

### 87:F4F8

Small-child lifetime also depends on an active owner with ID $1E.

```asm
; Source    M   X   Instruction       Interpretation
87:F4F8   8   8   JSL $848EEA       ; Advance animation.
87:F4FC   8   8   JSL $8280B4       ; Present before checking the link.
87:F500   8   8   REP #$10          ; Use word X for the owner address.
87:F502   8  16   LDX $1E           ; Read the pointer preserved by mode two.
87:F504   8  16   LDA $0000,X
87:F507   8  16   BEQ $87:F512      ; Inactive owners branch directly to release with word X.
87:F509   8  16   LDA $000A,X       ; Read the current owner ID.
87:F50C   8  16   CMP #$1E
87:F50E   8  16   BEQ $87:F516      ; An active $1E preserves the small child.
87:F510   8  16   SEP #$10          ; A different ID restores byte X before release.
87:F512   8   8   JML $828398       ; Tail-release the small slot. Both index widths can reach this opcode.
```

### 87:F516

Linked child accepted.

```asm
; Source    M   X   Instruction       Interpretation
87:F516   8  16   SEP #$10          ; Restore byte indexes before returning.
87:F518   8   8   RTL
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/entity-proximity-activation.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/enemies/native/review/X1-SlideCannon.md`
- `docs/enemies/native/review/X1-SlideCannonBase.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SlideCannon.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SlideCannonBase.cs`
- `XSharp.Enemies.X1/Enemies/Functional/X1SlideCannonControl.cs`

## Open questions

- The stage package contains the eight native rows in events/native.json. Its entities/entities.json contains no Slide Cannon entry or mapped actor at those coordinates. The coverage inventory labels the owner route open. SlideCannon.OnPostSpawn starts from a gun and then attempts a platform. The native owner can produce a platform alone on second-attempt failure, or a gun alone if a slot opens after the first attempt fails. The standalone route does not model the separate small child.
- No placed row uses parameter zero here. Its mirrored layout follows from static branches. Camera sweep admission, slot contents and exact live update timing have not been measured.
- The owner checks test only activation and ID. Reuse of the same slot by another active $1E would pass these tests. Actual occurrence is unverified. The owner never directly destroys its children on retirement.
- No emulator or rendering tests were run. Later patrol, attacks and visual output are outside this ownership review. Revision 1 and other games are not covered.
