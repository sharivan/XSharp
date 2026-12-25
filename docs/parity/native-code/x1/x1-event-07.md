# X1 — Unplaced proximity trigger for actor $02

X1 USA 1.0, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. Type 2 ID $07 can request a type 3 actor $02, whose dispatch resolves to Chill Penguin. The controller attempts allocation on the first eligible update and every 90 eligible updates thereafter. The absolute difference of the unsigned integer coordinates must be below 128 pixels on each axis. A full pool consumes the attempt and leaves the RNG untouched. On success the original seed's low bit selects the camera's left edge or X+256, with Y at camera top +32. After the proximity and spawn logic, the controller checks its own camera bounds, even on a skipped or failed attempt. Its child belongs to a pool already visited in this dispatcher pass. There are zero $07 placements among 417 type 2 records in 13 X1 packages. This is a potential code path, with no demonstrated in-stage trigger.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X1 type 2 record at $1D08 + $10 * slot | +$00 | 1 | Activity flags. Ordinary dispatch requires a nonzero byte and restricted dispatch requires bit 7. This handler never sets bit 7 itself. | `80:D3B9`, `80:D3BB`, `80:D3DA`, `80:D3DC`, `82:839A` |
| X1 type 2 record at $1D08 + $10 * slot | +$01 | 1 | Phase. A zero entry initializes phase one, while any nonzero value retains the current timer. | `81:FD6C`, `81:FD75`, `82:839A` |
| X1 type 2 record at $1D08 + $10 * slot | +$02 | 1 | Remaining eligible calls. Initialize to one, decrement only within both player intervals and reload $5A after each attempt. A zero byte on a running record wraps to $FF at decrement. | `81:FD79`, `81:FD80`, `81:FD82`, `81:FDBB`, `82:839C` |
| X1 type 2 record at $1D08 + $10 * slot | +$05 | 2 | Controller integer X in pixels, used both for player proximity and the later camera test. | `81:FDC2`, `82:8071` |
| X1 type 2 record at $1D08 + $10 * slot | +$08 | 2 | Controller integer Y in pixels, tested after the X check on each path. | `81:FDD3`, `82:8080` |
| X1 type 2 record at $1D08 + $10 * slot | +$0A | 1 | ID $07 is doubled to index the controller table. The actor parameter written later comes from the RNG selection, independent of the controller's subtype. | `80:D3BD`, `80:D3BF`, `80:D3DE`, `80:D3E0` |
| X1 type 2 record at $1D08 + $10 * slot | +$0C | 2 | Optional pointer offset in WRAM bank $7E. A nonzero value identifies the placement activity byte cleared on camera retirement. | `82:838B`, `82:838D`, `82:8394` |
| X1 type 3 record at $0E68 + $40 * slot | +$00 | 1 | Activity byte. The allocator tests a word here. Incrementing the first byte of a free slot activates it as $01 after all the other event writes. | `82:8326`, `81:FDB4`, `80:D508`, `80:D529` |
| X1 type 3 record at $0E68 + $40 * slot | +$01 | 1 | Actor phase stored in the upper byte of the tested occupancy word. Remains zero after the activity increment, selecting the first phase. | `82:8326`, `81:FDB4`, `81:B50C` |
| X1 type 3 record at $0E68 + $40 * slot | +$02 | 1 | Child substate outside the word tested by the allocator. A zero value permits the stage check and a nonzero value bypasses it. | `81:B519`, `81:B51B`, `81:B52B` |
| X1 type 3 record at $0E68 + $40 * slot | +$05 | 2 | Integer X in pixels. Even seed gives camera left and odd seed gives camera left plus $100. The preceding fraction remains unchanged. | `81:FD95`, `81:FD98`, `80:D548` |
| X1 type 3 record at $0E68 + $40 * slot | +$08 | 2 | Integer Y in pixels equal to camera top plus $20 modulo $10000. The preceding fraction remains unchanged. | `81:FD9B`, `81:FD9F`, `81:FDA2`, `80:D54C` |
| X1 type 3 record at $0E68 + $40 * slot | +$0A | 1 | Type 3 child ID $02. Its own program-bank dispatch table resolves to the Penguin actor. | `81:FDB1`, `80:D556`, `80:D55A` |
| X1 type 3 record at $0E68 + $40 * slot | +$0B | 1 | Parameter $40 at the left camera edge or $00 at the opposite edge. The writer derives it from the saved displacement. No later interpretation of this byte is assumed. | `81:FD93`, `81:FDA5`, `81:FDAA`, `81:FDAC` |
| X1 type 3 record at $0E68 + $40 * slot | +$34 | 1 | The accepted actor loads 60 here and decrements it on the direct path. This is independent of the controller's 90-tick reload. | `81:B52F`, `81:B53C` |
| X1 low WRAM | $0BAD | 2 | Integer player X in pixels. Unsigned absolute difference 127 passes and 128 fails. | `81:FDC5`, `81:FDD1` |
| X1 low WRAM | $0BB0 | 2 | Integer player Y in pixels, tested only after horizontal admission. Unsigned absolute difference 128 fails. | `81:FDD6`, `81:FDE2` |
| X1 low WRAM | $1E4D | 2 | Camera left in pixels. Used for the child's spawn point and for the controller's retirement range. | `81:FD95`, `82:8073` |
| X1 low WRAM | $1E50 | 2 | Camera top in pixels. The child is 32 pixels below this point. Controller retirement uses a separate biased interval. | `81:FD9B`, `82:8082` |
| X1 low WRAM | $0BA6 | 2 | Little-endian generator seed. For p = 3 times the old seed modulo 65536, store high(p) in the high byte and low(old seed) + high(p) modulo 256 in the low byte. The accumulator high byte instead contains low(p). | `84:9089`, `84:908E`, `84:9091`, `84:9094`, `84:9098`, `84:909B`, `81:FD90` |
| X1 low WRAM | $1F15 | 1 | Nonzero selects restricted processing of the actor pool earlier in the same dispatcher. | `80:D267`, `80:D26A` |
| X1 low WRAM | $1F18 | 1 | Nonzero selects restricted processing of the type 2 pool. | `80:D2A0`, `80:D2A3` |
| X1 low WRAM | $1F7A | 1 | Stage index used by a child entering phase zero with substate zero. At least nine bypasses the flag lookup. | `84:AAD3`, `84:AAD8` |
| X1 low WRAM | $1F86 + 2 * stage | 1 | Bit 6 of the selected byte for stage values zero through eight. If set, increment $1F23 and return a nonzero result to the child. | `84:AADA`, `84:AADC`, `84:AAE1`, `84:AAE3` |
| X1 low WRAM | $1F23 | 1 | Byte incremented by the actor's stage-rejection branch. | `84:AAE3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Call the ordinary type 2 traversal when $1F18 is zero. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted traversal when $1F18 is nonzero. |
| `80:F5BE` | `19 F6` | `80` | `80:F619` | `80:D3C1` | ID $07 selects word seven of 35, indexed from zero at $80:F5B0 with stride two. The restricted pass uses the same word at $80:D3E2. |
| `80:F61A` | `6C FD 81` | encoded | `81:FD6C` | `80:F619` | Long operand in the JSL followed by RTS for controller ID $07. |
| `81:FD7C` | `C0 FD` | `81` | `81:FDC0` | `81:FD7B` | Local two-axis test before the countdown. |
| `81:FD85` | `21 83 82` | encoded | `82:8321` | `81:FD84` | Search the type 3 pool for a free record. |
| `81:FD8D` | `86 90 84` | encoded | `84:9086` | `81:FD8C` | Draw a word only on successful allocation. |
| `81:FDBE` | `72 FD` | `81` | `81:FD72` | `81:FDBD` | Return all three paths to the camera-test trampoline. |
| `81:FD73` | `EE FD` | `81` | `81:FDEE` | `81:FD72` | Forward to the controller camera check. |
| `81:FDEF` | `6E 80 82` | encoded | `82:806E` | `81:FDEE` | Compute the controller's camera range result. |
| `81:FDF5` | `87 83 82` | encoded | `82:8387` | `81:FDF4` | Tail call to rearm and release on camera exit. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Earlier ordinary type 3 pass. |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Earlier restricted type 3 pass. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Ordinary actor position snapshot and dispatch. |
| `80:D52C` | `50 D5` | `80` | `80:D550` | `80:D52B` | Restricted actor dispatch omits the position snapshot. |
| `80:F8F7` | `D1 F9` | `80` | `80:F9D1` | `80:D55A` | Type 3 ID $02 indexes the word at $80:F8F3 + 4, distinct from the controller table. |
| `80:F9D2` | `0C B5 81` | encoded | `81:B50C` | `80:F9D1` | Actor $02 long call to the Penguin phase dispatcher. |
| `81:B511` | `19 B5` | `81` | `81:B519` | `81:B50E` | The child phase is initially zero. This is the first entry of the four-word phase table indexed by byte offsets 0, 2, 4 and 6. |
| `81:B51E` | `D3 AA 84` | encoded | `84:AAD3` | `81:B51D` | Test the current stage flag for a fresh actor. |
| `81:B524` | `98 83 82` | encoded | `82:8398` | `81:B523` | Release only the rejected actor, skipping the placement rearm logic. |
| `81:B528` | `E6 9F 84` | encoded | `84:9FE6` | `81:B527` | Accepted actor's three-byte setup routine. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D267

Earlier in the stage dispatcher, choose the type 3 actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; Read the actor pass selector.
80:D26A   8   8   BEQ $80:D271      ; Zero selects ordinary actor processing.
80:D26C   8   8   JSR $D51D         ; Otherwise use the restricted pass.
80:D26F   8   8   BRA $80:D274      ; Both paths rejoin before the later type 2 selection.
```

### 80:D271

Ordinary actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Visit the pool that this event can later populate. A new actor misses this traversal.
```

### 80:D2A0

The type 2 choice follows the actor pass and intervening work.

```asm
; Source    M   X   Instruction       Interpretation
80:D2A0   8   8   LDX $1F18         ; Read the controller pass selector.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero enters the ordinary pass.
80:D2A5   8   8   JSR $D3D2         ; A nonzero selector restricts dispatch to controllers with activity bit 7 set.
80:D2A8   8   8   BRA $80:D2AD      ; Continue past the alternate call.
```

### 80:D2AA

Ordinary type 2 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Dispatch all active type 2 slots.
```

### 80:D3B1

Ordinary controller traversal. TCD gives D the current 16-byte slot. SEP fixes M8/X8 before each dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Begin at $1D08.
80:D3B6  16   8   TCD               ; Select the current slot as direct page.
80:D3B7  16   8   SEP #$30
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip zero activity bytes.
80:D3BD   8   8   LDA $0A           ; Read the controller ID.
80:D3BF   8   8   ASL A             ; Double the ID for a program-bank pointer table. ID $07 yields offset $0E.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Read the word at $80:F5BE and enter the $80:F619 wrapper.
80:D3C4   8   8   REP #$21          ; Reset A to word width and clear carry. A retired controller can return X16 without affecting this arithmetic.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Advance by $10 bytes.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Stop before $1E08 after sixteen slots.
80:D3CF  16   8   SEP #$30
80:D3D1   8   8   RTS
```

### 80:D3D2

Restricted traversal over the same slots and program-bank dispatch table.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08        ; Use the same first address as the ordinary pass.
80:D3D7  16   8   TCD               ; Set the direct page for this controller.
80:D3D8  16   8   SEP #$30
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip every slot whose activity byte has bit 7 clear.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Call by twice the controller ID with byte index and accumulator widths.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010        ; Advance one record.
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Continue while the next slot is below $1E08.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F619

Type 2 ID $07 call wrapper. The final RTS is width independent, shown on the keep-alive path.

```asm
; Source    M   X   Instruction       Interpretation
80:F619   8   8   JSL $81FD6C       ; Enter the bank-$81 routine with the controller direct page intact.
80:F61D   8   8   RTS               ; Return to the controller traversal after the handler or the retirement tail returns.
```

### 81:FD6C

Distinguish a new controller from a running one.

```asm
; Source    M   X   Instruction       Interpretation
81:FD6C   8   8   LDA $01           ; Read the phase byte at +$01.
81:FD6E   8   8   BEQ $81:FD75      ; Zero takes first-time setup.
81:FD70   8   8   BRA $81:FD7B      ; All nonzero phases skip setup and reuse the saved countdown.
```

### 81:FD72

Common jump reached from $81:FDBD.

```asm
; Source    M   X   Instruction       Interpretation
81:FD72   8   8   JMP $FDEE         ; Run camera retirement after every path, including a failed proximity test.
```

### 81:FD75

Initialize only once, then test player proximity and consume one eligible update.

```asm
; Source    M   X   Instruction       Interpretation
81:FD75   8   8   INC $01           ; Move the initial zero phase to one.
81:FD77   8   8   LDA #$01
81:FD79   8   8   STA $02           ; Set a one-tick countdown and fall through to the probe on this same dispatch.
81:FD7B   8   8   JSR $FDC0         ; Compare both axes with the integer player position. This path does not consult controller +$0B.
81:FD7E   8   8   BNE $81:FDBD      ; If either axis fails, preserve the remaining count.
81:FD80   8   8   DEC $02           ; Decrement the byte only on an eligible update.
81:FD82   8   8   BNE $81:FDBD      ; Keep counting until the result reaches zero.
81:FD84   8   8   JSL $828321       ; Search the type 3 pool before drawing any random value. The allocator returns M8/X16 and sets Z on success.
```

### 81:FD88

Allocate actor $02 at a camera-relative point. X is the allocated 16-bit address and D remains the controller.

```asm
; Source    M   X   Instruction       Interpretation
81:FD88   8  16   BNE $81:FDB7      ; A full pool skips the random draw and all actor writes but still reloads the countdown.
81:FD8A   8  16   REP #$20          ; Use a 16-bit accumulator for the random result and coordinates.
81:FD8C  16  16   JSL $849086       ; One draw on success. The helper preserves the word widths and X.
81:FD90  16  16   AND #$0100        ; Mask bit 8 of the returned accumulator. It comes from bit 0 of the pre-draw seed.
81:FD93  16  16   PHA               ; Preserve the chosen 0 or 256 pixel displacement for the parameter calculation.
81:FD94  16  16   CLC
81:FD95  16  16   ADC $1E4D         ; Add camera left with carry cleared. The sum wraps at 16 bits.
81:FD98  16  16   STA $0005,X       ; Set the child integer X word. The fractional byte at +$04 is untouched.
81:FD9B  16  16   LDA $1E50         ; Read camera top.
81:FD9E  16  16   CLC
81:FD9F  16  16   ADC #$0020        ; Add 32 pixels modulo 65536.
81:FDA2  16  16   STA $0008,X       ; Set child integer Y, retaining +$07.
81:FDA5  16  16   PLA               ; Recover the chosen horizontal offset.
81:FDA6  16  16   LSR A             ; Two logical shifts convert 0 or $0100 to 0 or $0040.
81:FDA7  16  16   LSR A
81:FDA8  16  16   SEP #$20
81:FDAA   8  16   EOR #$40          ; Invert bit 6 of the low byte.
81:FDAC   8  16   STA $000B,X       ; Left edge gives child parameter $40. X+256 gives $00.
81:FDAF   8  16   LDA #$02
81:FDB1   8  16   STA $000A,X       ; Assign type 3 ID $02.
81:FDB4   8  16   INC $0000,X       ; Increment the previously zero activity byte after initializing the coordinates, parameter and ID. The new value is $01.
```

### 81:FDB7

Common success or exhaustion path. The jump also accepts M8/X8 paths that skipped the attempt.

```asm
; Source    M   X   Instruction       Interpretation
81:FDB7   8  16   SEP #$10          ; Restore eight-bit index registers after the allocator.
81:FDB9   8   8   LDA #$5A
81:FDBB   8   8   STA $02           ; Reload 90 eligible updates even after allocation failure.
81:FDBD   8   8   JMP $FD72         ; Return through the camera test trampoline. Skipped attempts branch directly here without a reload.
```

### 81:FDC0

Compute ordinary absolute differences between unsigned integer words. Carry selects whether to negate each subtraction result.

```asm
; Source    M   X   Instruction       Interpretation
81:FDC0   8   8   REP #$20
81:FDC2  16   8   LDA $05           ; Use the controller's integer X, with the corresponding player X below.
81:FDC4  16   8   SEC
81:FDC5  16   8   SBC $0BAD         ; Subtract integer player X.
81:FDC8  16   8   BCS $81:FDCE      ; With no borrow, the difference is already nonnegative. Otherwise complement it and increment to form its magnitude.
81:FDCA  16   8   EOR #$FFFF
81:FDCD  16   8   INC A
81:FDCE  16   8   CMP #$0080
81:FDD1  16   8   BCS $81:FDE9      ; Reject X distance of 128 pixels or more. No Y read is needed on failure.
81:FDD3  16   8   LDA $08           ; Read the controller Y word.
81:FDD5  16   8   SEC
81:FDD6  16   8   SBC $0BB0         ; Subtract integer player Y with carry initially set.
81:FDD9  16   8   BCS $81:FDDF      ; Keep the difference when there is no borrow. Otherwise form its two's complement.
81:FDDB  16   8   EOR #$FFFF
81:FDDE  16   8   INC A
81:FDDF  16   8   CMP #$0080
81:FDE2  16   8   BCS $81:FDE9      ; Reject a Y distance of 128 pixels or more.
81:FDE4  16   8   SEP #$20
81:FDE6   8   8   LDA #$00          ; A zero byte gives Z set, admitting the current countdown tick.
81:FDE8   8   8   RTS
```

### 81:FDE9

Distance failure.

```asm
; Source    M   X   Instruction       Interpretation
81:FDE9  16   8   SEP #$20          ; Narrow A while keeping the caller's eight-bit index width.
81:FDEB   8   8   LDA #$01          ; Return one with Z clear so the caller skips the countdown decrement.
81:FDED   8   8   RTS
```

### 81:FDEE

Cull the controller by camera position only after handling any pending allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:FDEE   8   8   JSL $82806E       ; Check the controller coordinates in D. The actor's new coordinates are in a different record.
81:FDF2   8   8   BCC $81:FDF8      ; Carry clear keeps the current phase and timer.
81:FDF4   8   8   JML $828387       ; Outside the camera range, release the controller and optionally clear its placement byte. No child release is requested.
```

### 81:FDF8

Controller remains active.

```asm
; Source    M   X   Instruction       Interpretation
81:FDF8   8   8   RTL               ; Return through the type 2 wrapper.
```

### 82:8321

Type 3 allocator on the event's call path.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Force word accumulator and indices.
82:8323  16  16   LDX #$0E68        ; Select the first candidate at $0E68.
82:8326  16  16   LDA $0000,X       ; Read activity and phase as one word.
82:8329  16  16   BEQ $82:833B      ; A zero word grants the first matching address without writing it.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by the 64-byte type 3 stride.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Scan below $1228, giving fifteen records through $11E8.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Exhaustion returns A8 equal to one with Z clear and X16.
82:833A   8  16   RTL
```

### 82:833B

Success return from the allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while leaving X16 at the granted record.
82:833D   8  16   RTL
```

### 84:9086

Derive the side bit from the generator's word return. Let s be the incoming seed and p = (3*s) mod 65536.

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16  16   PHP               ; Preserve M16/X16 from the successful allocation path.
84:9087  16  16   REP #$20
84:9089  16  16   LDA $0BA6         ; Load s from the little-endian seed.
84:908C  16  16   ASL A
84:908D  16  16   CLC               ; Discard the shift carry before adding s to twice s.
84:908E  16  16   ADC $0BA6         ; Compute the low 16 bits of 3*s.
84:9091  16  16   XBA               ; Exchange bytes. The low byte of p moves to the high accumulator byte.
84:9092  16  16   SEP #$20          ; Switch to A8, preserving the high accumulator byte until the return.
84:9094   8  16   STA $0BA7         ; Write high(p) to the seed's high byte.
84:9097   8  16   CLC
84:9098   8  16   ADC $0BA6         ; Add high(p) to the original seed's low byte, with carry cleared.
84:909B   8  16   STA $0BA6         ; Store the low-byte sum modulo 256. This does not overwrite the high accumulator byte.
84:909E   8  16   PLP               ; Restore M16. Bit 8 of A equals bit 0 of p, which equals bit 0 of s. Reading the updated seed word would give a different rule.
```

### 84:909F

Word return on this call path.

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16  16   RTL               ; X still points to the available child record.
```

### 82:806E

Unsigned camera range test with 16-bit wraparound. Each coordinate is biased by 64 pixels.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera left from controller X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Add 64, discarding any previous carry.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; If the biased X word is at least 384, return carry set immediately.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera top from controller Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040        ; Apply the same positive bias on Y.
82:8089  16   8   CMP #$0160        ; A biased Y of 352 or more sets carry. Ordinary relative ranges that survive are -64 through 319 on X and -64 through 287 on Y.
82:808C  16   8   SEP #$20          ; Narrow A while preserving the comparison carry.
82:808E   8   8   RTL
```

### 82:8387

Controller retirement with an optional placement link.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Use a word index for the link.
82:838B   8  16   LDX $0C           ; Read the controller's +$0C word.
82:838D   8  16   BEQ $82:8398      ; A zero link bypasses the rearm store.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Temporarily select WRAM bank $7E.
82:8394   8  16   STZ $0000,X       ; Clear one byte at the linked address.
82:8397   8  16   PLB               ; Restore DBR before clearing the local slot.
```

### 82:8398

Release the record in D. This sequence also serves the child's separate stage-rejection path, which can enter with X8.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear activity and phase together.
82:839C  16  16   STZ $02           ; Clear the local countdown and adjacent byte.
82:839E  16  16   STZ $0E           ; Clear the word at +$0E. The link, ID and position remain in the record.
82:83A0  16  16   SEP #$20          ; Return with A8. The controller retirement path retains X16.
82:83A2   8  16   RTL
```

### 80:D500

Ordinary type 3 traversal before the controller pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Use the same first slot as the allocator.
80:D505  16   8   TCD               ; Set D to this actor.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Only a zero activity byte skips the ordinary handler.
80:D50C   8   8   JSR $D546         ; The newly written $01 is eligible on a subsequent ordinary pass if still present.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop at $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D51D

Restricted type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68        ; Start at $0E68.
80:D522  16   8   TCD               ; Make this slot the actor direct page.
80:D523  16   8   SEP #$30
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538      ; Empty slots skip both work paths.
80:D529   8   8   BPL $80:D530      ; Activity $01 lacks bit 7, so the newly created actor bypasses its state handler in this pass.
80:D52B   8   8   JSR $D550         ; Only high-bit activity reaches the restricted actor dispatch.
80:D52E   8   8   BRA $80:D538      ; Continue to the loop tail.
```

### 80:D530

Alternative restricted-pass work for a nonzero activity byte with bit 7 clear.

```asm
; Source    M   X   Instruction       Interpretation
80:D530   8   8   LDA $0E
80:D532   8   8   BPL $80:D538      ; If +$0E has bit 7 clear too, skip the helper.
80:D534   8   8   JSL $82808F       ; Call the separate presentation helper without entering the state table.
80:D538   8   8   REP #$21
80:D53A  16   8   TDC
80:D53B  16   8   ADC #$0040        ; Advance by one type 3 stride.
80:D53E  16   8   CMP #$1228
80:D541  16   8   BCC $80:D522      ; Continue through the same fifteen slots.
80:D543  16   8   SEP #$30
80:D545   8   8   RTS
```

### 80:D546

Type 3 dispatcher. ID $02 resolves through its own actor table.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Snapshot integer X at +$22 for the ordinary path.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Snapshot integer Y at +$24.
80:D550  16   8   SEP #$20          ; The restricted branch can enter here, skipping the position snapshots.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 in +$0E.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the actor ID into a word-table byte offset.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $02 selects the word at $80:F8F7.
```

### 80:F9D1

Separate type 3 wrapper for child ID $02.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D1   8   8   JSL $81B50C       ; Call the actor phase dispatcher identified by the X1 Penguin study.
80:F9D5   8   8   RTS               ; Return to the ascending actor scan.
```

### 81:B50C

Resolve the first actor phase. The event set only the activity byte of the zero occupancy word.

```asm
; Source    M   X   Instruction       Interpretation
81:B50C   8   8   LDX $01           ; If unchanged since creation, +$01 is zero because the allocator required both low bytes clear.
81:B50E   8   8   JMP ($B511,X)     ; Index a program-bank table by the phase byte. Offset zero goes to $81:B519.
```

### 81:B519

Initial child admission can still reject the actor after a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:B519   8   8   LDA $02           ; Read local substate +$02. The emitter never initializes it.
81:B51B   8   8   BNE $81:B53C      ; A retained nonzero substate bypasses initialization and enters the existing countdown.
81:B51D   8   8   JSL $84AAD3       ; Read the current stage and its bit-6 flag for stages below nine.
81:B521   8   8   BEQ $81:B527      ; Zero admits setup.
81:B523   8   8   JML $828398       ; Otherwise release the child directly through $82:8398, without the placement-link clear.
```

### 84:AAD3

Identify the separate stage flag check made by a fresh actor.

```asm
; Source    M   X   Instruction       Interpretation
84:AAD3   8   8   LDA $1F7A         ; Read the current stage byte.
84:AAD6   8   8   CMP #$09
84:AAD8   8   8   BCS $84:AAE9      ; Stages nine and above bypass the bit test.
84:AADA   8   8   ASL A             ; Scale by two for the stage table.
84:AADB   8   8   TAX
84:AADC   8   8   LDA $1F86,X       ; Read the low byte at $1F86 plus twice the stage number.
84:AADF   8   8   AND #$40
84:AAE1   8   8   BEQ $84:AAE9      ; If bit 6 is clear, return zero.
84:AAE3   8   8   INC $1F23         ; Increment the byte at $1F23 on the rejecting path.
84:AAE6   8   8   LDA #$01          ; Return one, causing the actor to release itself.
84:AAE8   8   8   RTL
```

### 84:AAE9

Actor can proceed past the stage test.

```asm
; Source    M   X   Instruction       Interpretation
84:AAE9   8   8   LDA #$00          ; Return zero with Z set.
84:AAEB   8   8   RTL
```

### 81:B527

Accepted phase-zero actor setup through the branch before a separate optional request.

```asm
; Source    M   X   Instruction       Interpretation
81:B527   8   8   JSL $849FE6       ; Initialize the three shared bytes in the setup helper.
81:B52B   8   8   INC $02           ; Advance the actor substate.
81:B52D   8   8   LDA #$3C
81:B52F   8   8   STA $34           ; Start the actor's independent countdown at 60.
81:B531   8   8   LDA $1F26
81:B534   8   8   BEQ $81:B53C      ; When $1F26 is zero, reach the decrement directly. The optional request path is outside this event review.
```

### 84:9FE6

Shared byte setup from the accepted actor path.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Store 30 at $0BAA.
84:9FEB   8   8   STZ $0BAB         ; Clear $0BAB.
84:9FEE   8   8   STA $0C16         ; Store 30 at $0C16.
84:9FF1   8   8   RTL
```

### 81:B53C

Initial actor countdown, distinct from the event countdown.

```asm
; Source    M   X   Instruction       Interpretation
81:B53C   8   8   DEC $34           ; Decrement the actor's own +$34 byte, including the setup invocation on the direct path.
81:B53E   8   8   BEQ $81:B541      ; Zero continues at $81:B541 into the actor's next initialization step.
81:B540   8   8   RTL               ; Otherwise leave the actor active and return.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x1-event-review.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp.Bosses.X1/Module.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`

## Open questions

- The 13 packaged events/native.json arrays match the recorded SHA-256 hashes. Type 3 ID $02 has separate placements in stages 8 and 10. These entries establish no route to type 2 ID $07. In banks $80 through $88, the four direct long calls found to the type 2 allocator $82:8307 at $82:C35C, $82:F0B6, $82:F0F7 and $83:FE75 are followed by writes of IDs $12, $10, $11 and $1B respectively. The nearby $81:FD22 load of $07 belongs to a type 3 allocation at $81:FCF5. Other construction paths remain unconfirmed.
- The examined MMXCoreLoader type 2 switch has no dedicated X1 $07 mapping. XSharp.Bosses.X1/Module.cs separately registers actor $02 and selects the rematch for stage 10. This review does not establish a missing placed event. The downstream use of the generated child parameter $40 or $00 and the effect of retained child fields beyond initial admission need separate checks.
- Static review only. Timing counts eligible dispatches. Neither alternate revisions nor live controller behavior were tested. Stage-specific asset availability for an actor created through this path is unknown.
