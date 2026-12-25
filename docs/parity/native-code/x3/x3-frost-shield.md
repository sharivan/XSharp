# X3 — Ordinary Frost Shield flight, rebound and grounded break

X3 USA actor $0D dispatches by two even byte offsets. The launch material selects one of two motion rows. Flight samples steering on the eighth local update, independently of the global bubble clock. The first lateral terrain contact skips the eight-tick receiver gate but still requests fragments and launches the rebound. A later receiver hit bypasses the fragment routine. Grounded support loss and timer expiry explicitly request fragments again. XSharp should preserve movement before speed limiting and the entry-time zero test on the ground timer. The entry mode is M8/X8 as in ordinary.asm, consistent with adjacent byte fields, one-byte immediates and the common SEP #$30 exit. Local REP/SEP instructions set the wider arithmetic modes. Each debris request scans up to 40 small slots using a two-byte vacancy test. The allocator restores the selector in A on success and overwrites its scratch copy with the slot address.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X3 ordinary Frost Shield direct page | +$01 | 1 | Primary byte offset into the six-word table at $01:A677. Routine $02 runs the phase dispatcher, $04 and $06 share receiver handling, $08 reflects, $0A removes the slot. | `01:A672`, `01:A82B`, `01:A875`, `01:A90F`, `01:A91B`, `01:A9D7` |
| X3 ordinary Frost Shield direct page | +$02 | 1 | Secondary even offset $00..$0C into $01:A720. The slot can be in primary routine $02 and secondary phase $0A without yet being retired. | `01:A71B`, `01:A752`, `01:A792`, `01:A82F`, `01:A892`, `01:A8AE`, `01:A8D9` |
| X3 ordinary Frost Shield direct page | +$0E | 1 | Visibility return byte. A zero result schedules removal on the next primary dispatch. | `01:A9D1` |
| X3 ordinary Frost Shield direct page | +$0F | 1 | Current animation flags. Bit 7 is the transition marker and bits 0..6 contain a one-based cue index, with zero silent. | `01:A74B`, `01:A8AA`, `01:A8D2`, `01:A9D9`, `01:A9DE` |
| X3 ordinary Frost Shield direct page | +$11 | 1 | Facing bit $40 selects the rightward cap comparison. The word read at $01:A7E8 masks out every other bit. | `01:A7E8`, `01:A7EA` |
| X3 ordinary Frost Shield direct page | +$1A | 2 | Signed horizontal speed, 256 units per pixel per accepted update. Recoil negates the word before movement. Rebound saves its negation and merges bits 15 and 14 after two logical shifts. | `01:A7AA`, `01:A7F1`, `01:A7F9`, `01:A7FD`, `01:A839`, `01:A83F`, `01:A84C`, `01:A926` |
| X3 ordinary Frost Shield direct page | +$1C | 2 | Signed native vertical speed in subpixels per update, positive upward. Steering modifies only the high byte at +$1D, preserving the low byte. | `01:A7AC`, `01:A7D4`, `01:A7D8`, `01:A7DC`, `01:A859`, `01:A880`, `01:A884` |
| X3 ordinary Frost Shield direct page | +$1E | 1 | Downward acceleration in subpixels per update squared. Initialized to zero and set to $20 or $18 at impact. | `01:A6B4`, `01:A81C` |
| X3 ordinary Frost Shield direct page | +$1F | 1 | Signed flight acceleration byte subtracted from VX. Cleared for the rebound arc. | `01:A762`, `01:A814` |
| X3 ordinary Frost Shield direct page | +$20 | 2 | Collision record address in the bank $06 layout. Flight uses $B9F4 plus ten times the variant, rebound $B9EA and stationary ice $BA08 plus ten times the variant. | `01:A78B`, `01:A864`, `01:A8F5` |
| X3 ordinary Frost Shield direct page | +$2B | 1 | Terrain result bit field. Mask $03 checks side contact. Mask $04 checks ground support. | `01:A73E`, `01:A805`, `01:A88C`, `01:A89D`, `01:A8C5`, `01:A904` |
| X3 ordinary Frost Shield direct page | +$30 | 1 | Contact gate decremented while nonzero. Completing an upload clears it early. Receiver entry and reflection write eight, while lateral contact in flight skips that write. | `01:A713`, `01:A715`, `01:A719`, `01:A810`, `01:A86F` |
| X3 ordinary Frost Shield direct page | +$37 | 1 | Previous full animation flag byte, saved by the visibility tail. Compared before stripping bit 7. | `01:A9DB`, `01:A9E4` |
| X3 ordinary Frost Shield direct page | +$38 | 1 | Signed pending upload index. A negative index skips upload, otherwise the request is $62 plus twice this index. | `01:A702`, `01:A70F` |
| X3 ordinary Frost Shield direct page | +$39 | 1 | Launch variant. Materials $0D and $0E set one, otherwise zero. Byte tables use the raw value, speed tables use twice this value. | `01:A6AC`, `01:A6C4`, `01:A758`, `01:A76E`, `01:A7B1`, `01:A816`, `01:A84E`, `01:A8B2`, `01:A8E3` |
| X3 ordinary Frost Shield direct page | +$3A | 1 | Shared interval counter. Flight counts up to eight. Stationary ice starts at $F0 and tests zero before decrement. Obstruction starts at $78 and tests zero after decrement. | `01:A756`, `01:A796`, `01:A7BF`, `01:A7C7`, `01:A8DF`, `01:A8FA`, `01:A8FE`, `01:A915` |
| X3 ordinary Frost Shield direct page | +$3B | 1 | Rebound latch cleared on initialization. First impact writes two independently of fragment allocation success. Any nonzero value bypasses repeat impact debris. | `01:A6AE`, `01:A81E`, `01:A827` |
| X3 ordinary Frost Shield direct page | +$3C | 2 | Signed velocity limit in subpixels per update. Horizontal in flight with magnitude $0400 or $0300, vertical during rebound with value $FA00 or $FC00. | `01:A77F`, `01:A7EF`, `01:A7F7`, `01:A85F`, `01:A87E` |
| X3 ordinary Frost Shield direct page | +$3E | 2 | Temporary word. Holds the flight record index times two, then the masked upper two bits of negated VX. The supported animation path writes only the low byte. | `01:A774`, `01:A781`, `01:A786`, `01:A844`, `01:A84A`, `01:A8B5` |
| Shared low RAM | $09CC | 1 | Low byte of the global clock. Wet flight attempts a bubble when bits 0..2 are all zero. | `01:A7B5` |
| Shared low RAM | $0A0F | 1 | Directional input snapshot. Mask $08 is Up and $04 is Down. Up has priority when both are set. | `01:A7C9`, `01:A7CC`, `01:A7D0` |
| ROM bank $06 | $BA1C | 2 | Dry and wet acceleration magnitudes in consecutive bytes at offsets zero and one. | `01:A75A` |
| ROM bank $06 | $BA1E | 2 | Dry and wet unsigned gravity bytes for the rebound. | `01:A818` |
| ROM bank $06 | $BA20 | 4 | Two little-endian words for initial rebound VY. Dry is $0300, wet is $0200. | `01:A855` |
| ROM bank $06 | $BA24 | 2 | Animation selectors 1 and 3, indexed by the unscaled variant. | `01:A764` |
| ROM bank $06 | $BA26 | 4 | Two signed speed words at stride two. Facing is applied to $FC00 and $FD00 before storage. | `01:A777` |
| ROM bank $06 | $BA2A | 4 | Two signed downward limit words at stride two, $FA00 and $FC00. | `01:A85B` |
| Shared low RAM | $0A82 | 1 | Shared active fragment count. The allocator increments it only after finding an available slot. | `02:D9BB` |
| Shared low RAM | $0002 | 2 | On entry low byte is the requested selector and high byte the effect ID. On successful return the pair holds the slot address. | `02:D9AD`, `02:D9B2`, `02:D9E8`, `02:D9EE`, `02:DA0F`, `02:DA12` |
| Effect record addressed by X | +$00 | 2 | A zero occupancy word admits an allocation. The writer sets the low byte to one. The pool spans $1818 through $1D17 in $20-byte slots. | `02:D85E`, `02:D9D5` |
| Effect record addressed by X | +$05 | 2 | Integer X copied from the parent. The previous fractional byte at +$04 is untouched here. | `02:DA05` |
| Effect record addressed by X | +$08 | 2 | Integer Y copied from the parent. The previous fractional byte at +$07 is untouched here. | `02:DA0A` |
| Effect record addressed by X | +$0A | 1 | Fragment effect ID $37 from scratch $0003. | `02:D9EB` |
| Effect record addressed by X | +$0B | 1 | Effect selector from scratch $0002. Successful ordinary debris requests use selector 4. | `02:D9F1` |
| Effect record addressed by X | +$11 | 1 | Parent flags XOR the high two bits of scratch $0001. Both mask bits are zero for this caller. | `02:D9FB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:A677` | `83 A6` | `01` | `01:A683` | `01:A674` | Primary offset $00 selects the bank $01 handler to initialize the ordinary shot. |
| `01:A679` | `02 A7` | `01` | `01:A702` | `01:A674` | Primary offset $02 selects the bank $01 handler to process uploads and phase. |
| `01:A67B` | `0E A8` | `01` | `01:A80E` | `01:A674` | Primary offset $04 selects the bank $01 handler to handle a receiver hit. |
| `01:A67D` | `0E A8` | `01` | `01:A80E` | `01:A674` | Primary offset $06 selects the bank $01 handler to share the same hit entry. |
| `01:A67F` | `69 A8` | `01` | `01:A869` | `01:A674` | Primary offset $08 selects the bank $01 handler to request a reflected impact. |
| `01:A681` | `33 A9` | `01` | `01:A933` | `01:A674` | Primary offset $0A selects the bank $01 handler to release the shot slot. |
| `01:A720` | `2E A7` | `01` | `01:A72E` | `01:A71D` | Phase offset $00 selects windup through a bank $01 word. |
| `01:A722` | `B1 A7` | `01` | `01:A7B1` | `01:A71D` | Phase offset $02 selects accelerated flight through a bank $01 word. |
| `01:A724` | `78 A8` | `01` | `01:A878` | `01:A71D` | Phase offset $04 selects rebound motion through a bank $01 word. |
| `01:A726` | `99 A8` | `01` | `01:A899` | `01:A71D` | Phase offset $06 selects first supported animation through a bank $01 word. |
| `01:A728` | `C1 A8` | `01` | `01:A8C1` | `01:A71D` | Phase offset $08 selects second supported animation through a bank $01 word. |
| `01:A72A` | `FA A8` | `01` | `01:A8FA` | `01:A71D` | Phase offset $0A selects stationary countdown through a bank $01 word. |
| `01:A72C` | `15 A9` | `01` | `01:A915` | `01:A71D` | Phase offset $0C selects startup obstruction recoil through a bank $01 word. |
| `01:A75F` | `A4 8C 01` | encoded | `01:8CA4` | `01:A75E` | Sign the flight acceleration by facing. The caller stores only its low byte. |
| `01:A77C` | `A4 8C 01` | encoded | `01:8CA4` | `01:A77B` | The same facing routine is called with the full horizontal speed limit. |
| `01:A7BD` | `62 A9` | `01` | `01:A962` | `01:A7BC` | Bubble request on the global eight-tick boundary. |
| `01:A7E3` | `C2 D7 02` | encoded | `02:D7C2` | `01:A7E2` | Integrate both axes after subtracting sign-extended acceleration bytes. |
| `01:A802` | `F7 C0 04` | encoded | `04:C0F7` | `01:A801` | Resolve flight terrain before reading the side-contact bits. |
| `01:A823` | `3A A9` | `01` | `01:A93A` | `01:A822` | Fragment request from the unlatched first impact. |
| `01:A86A` | `57 D7 04` | encoded | `04:D757` | `01:A869` | Reflection effect at the saved contact point. |
| `01:A879` | `F8 D6 02` | encoded | `02:D6F8` | `01:A878` | Rebound uses the unsigned acceleration variant of integration. |
| `01:A912` | `3A A9` | `01` | `01:A93A` | `01:A911` | Fragment request from support loss or stationary expiry independent of the latch. |
| `01:A937` | `33 D9 02` | encoded | `02:D933` | `01:A936` | Tail jump to the shot removal service. |
| `01:A94A` | `A8 D9 02` | encoded | `02:D9A8` | `01:A949` | Fragment allocation attempt 1 of four. |
| `01:A94E` | `A8 D9 02` | encoded | `02:D9A8` | `01:A94D` | Fragment allocation attempt 2 of four. |
| `01:A952` | `A8 D9 02` | encoded | `02:D9A8` | `01:A951` | Fragment allocation attempt 3 of four. |
| `01:A956` | `A8 D9 02` | encoded | `02:D9A8` | `01:A955` | Fragment allocation attempt 4 of four. |
| `02:D9B6` | `59 D8 02` | encoded | `02:D859` | `02:D9B5` | Search the small-effect pool from its first slot for each fragment allocation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:A672

Select the top-level routine in program bank $01.

```asm
; Source    M   X   Instruction       Interpretation
01:A672   8   8   LDX $01           ; Use +$01 directly as a byte offset. X8 keeps the adjacent phase byte out of the index.
01:A674   8   8   JMP ($A677,X)     ; Read one of six little-endian words at $01:A677. The dispatcher has no range check.
```

### 01:A6AC

Initialize the variant and the independent first-impact latch.

```asm
; Source    M   X   Instruction       Interpretation
01:A6AC   8   8   STZ $39           ; Default to the ordinary dry parameters.
01:A6AE   8   8   STZ $3B           ; Arm the first impact even when reusing a slot.
01:A6B0   8   8   STZ $29           ; Clear +$29.
01:A6B2   8   8   STZ $2A           ; Clear +$2A.
01:A6B4   8   8   STZ $1E           ; Flight begins without vertical acceleration.
01:A6B6   8   8   JSL $04BE4F       ; Read the launch material.
01:A6BA   8   8   CMP #$0D
01:A6BC   8   8   BEQ $01:A6C2      ; Material $0D selects the alternate row.
01:A6BE   8   8   CMP #$0E
01:A6C0   8   8   BNE $01:A6C6      ; All other materials except $0E keep row zero.
01:A6C2   8   8   LDA #$01
01:A6C4   8   8   STA $39           ; Write variant one once at launch. Flight reads the saved variant.
```

### 01:A702

Finish pending graphics requests and update the contact gate before phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:A702   8   8   LDA $38
01:A704   8   8   BMI $01:A715      ; Negative upload index bypasses the request path.
01:A706   8   8   ASL A
01:A707   8   8   CLC
01:A708   8   8   ADC #$62          ; For indices one and zero, form requests $64 and $62.
01:A70A   8   8   TAY
01:A70B   8   8   JSL $00872F       ; Issue the request in Y.
01:A70F   8   8   DEC $38           ; Decrement the signed upload index.
01:A711   8   8   BPL $01:A715      ; If another request remains, use the regular gate countdown.
01:A713   8   8   STZ $30           ; The final request immediately opens the gate.
01:A715   8   8   LDA $30
01:A717   8   8   BEQ $01:A71B      ; A zero gate cannot underflow.
01:A719   8   8   DEC $30           ; Decrement the nonzero gate even on the update that dispatches the phase.
01:A71B   8   8   LDX $02           ; Read the even phase byte independently of the top-level routine.
01:A71D   8   8   JMP ($A720,X)     ; Dispatch through seven words starting at $01:A720 with no bounds check.
```

### 01:A72E

Test for startup recoil before advancing the windup.

```asm
; Source    M   X   Instruction       Interpretation
01:A72E   8   8   JSL $04BE4F       ; Read the current material independently of the retained variant.
01:A732   8   8   CMP #$33
01:A734   8   8   BCS $01:A790      ; A material at least $33 takes the recoil path before movement.
01:A736   8   8   JSL $02D7F3       ; Apply horizontal displacement.
01:A73A   8   8   JSL $04C0F7       ; Resolve terrain after moving.
01:A73E   8   8   LDA $2B
01:A740   8   8   BIT #$03
01:A742   8   8   BNE $01:A790      ; Either side bit selects recoil during windup. This is distinct from the rebound in flight.
01:A744   8   8   JSL $04B94A       ; Advance the windup animation.
01:A748   8   8   JSR $A9DE         ; Check the animation flags for a new cue.
01:A74B   8   8   LDA $0F
01:A74D   8   8   BMI $01:A752      ; Bit 7 starts flight setup on this update.
01:A74F   8   8   JMP $A9CB         ; Otherwise finish with the current windup phase.
```

### 01:A752

Configure variant-specific flight without taking another motion step.

```asm
; Source    M   X   Instruction       Interpretation
01:A752   8   8   INC $02           ; First of two increments changing phase $00 to $02.
01:A754   8   8   INC $02
01:A756   8   8   STZ $3A           ; Start the local steering interval at zero.
01:A758   8   8   LDX $39           ; Index byte tables by variant zero or one.
01:A75A   8   8   LDA $06BA1C,X     ; Read the dry or wet horizontal acceleration magnitude, 16 or 8.
01:A75E   8   8   JSL $018CA4       ; Negate for facing bit $40. The motion routine subtracts this signed byte.
01:A762   8   8   STA $1F           ; Store signed horizontal acceleration.
01:A764   8   8   LDA $06BA24,X     ; Flight animation selector is 1 or 3.
01:A768   8   8   JSL $04B967       ; Install the selected animation.
01:A76C   8   8   REP #$30          ; Use word arithmetic and a word table index.
01:A76E  16  16   LDA $39
01:A770  16  16   AND #$00FF        ; Exclude the adjacent counter from the word load.
01:A773  16  16   ASL A
01:A774  16  16   STA $3E           ; Cache twice the variant, the byte offset into the speed table.
01:A776  16  16   TAX
01:A777  16  16   LDA $06BA26,X     ; Read -1024 or -768 subpixels per update.
01:A77B  16  16   JSL $018CA4       ; Apply facing to the limit.
01:A77F  16  16   STA $3C           ; Save the horizontal cap for flight.
01:A781  16  16   LDA $3E
01:A783  16  16   ASL A
01:A784  16  16   ASL A
01:A785  16  16   CLC
01:A786  16  16   ADC $3E           ; Four times the cached offset plus itself gives a ten-byte stride.
01:A788  16  16   ADC #$B9F4
01:A78B  16  16   STA $20           ; Store $B9F4 for dry flight or $B9FE for wet flight.
01:A78D  16  16   JMP $A9CB         ; The common exit normalizes both widths.
```

### 01:A790

Start the separate obstruction recoil phase.

```asm
; Source    M   X   Instruction       Interpretation
01:A790   8   8   LDA #$0C
01:A792   8   8   STA $02           ; Enter phase $0C without setting the first-impact latch.
01:A794   8   8   LDA #$78
01:A796   8   8   STA $3A           ; Start a 120-update countdown.
01:A798   8   8   LDA $39
01:A79A   8   8   CLC
01:A79B   8   8   ADC #$12          ; Choose selector $12 or $13.
01:A79D   8   8   JSL $04B967       ; Install the obstruction animation.
01:A7A1   8   8   REP #$20
01:A7A3  16   8   LDA #$FE00
01:A7A6  16   8   JSL $018CA4       ; Sign the two-pixel horizontal step by facing.
01:A7AA  16   8   STA $1A           ; The recoil loop reverses this value before each movement.
01:A7AC  16   8   STZ $1C           ; Clear the full vertical speed word.
01:A7AE  16   8   JMP $A9CB         ; Finish recoil setup without further displacement.
```

### 01:A7B1

Use independent clocks for submerged effects and vertical steering.

```asm
; Source    M   X   Instruction       Interpretation
01:A7B1   8   8   LDA $39
01:A7B3   8   8   BEQ $01:A7BF      ; Dry flight skips the bubble request.
01:A7B5   8   8   LDA $09CC         ; Use the global low byte rather than the local phase timer.
01:A7B8   8   8   AND #$07
01:A7BA   8   8   BNE $01:A7BF      ; Only global ticks divisible by eight attempt a bubble.
01:A7BC   8   8   JSR $A962         ; Attempt the effect before steering or movement.
01:A7BF   8   8   INC $3A           ; Increment the shot-local counter on every flight update.
01:A7C1   8   8   LDA $3A
01:A7C3   8   8   CMP #$08
01:A7C5   8   8   BNE $01:A7D4      ; Until the counter reaches eight clear only the high byte of VY.
01:A7C7   8   8   STZ $3A           ; Restart the local interval before sampling input.
01:A7C9   8   8   LDA $0A0F         ; Read directional input.
01:A7CC   8   8   BIT #$08
01:A7CE   8   8   BNE $01:A7D8      ; Up wins when both vertical bits are set.
01:A7D0   8   8   AND #$04
01:A7D2   8   8   BNE $01:A7DC      ; Down is considered only if Up was clear.
01:A7D4   8   8   STZ $1D           ; No steering pulse. Preserve the fractional byte at +$1C.
01:A7D6   8   8   BRA $01:A7DE      ; Continue with animation and motion.
```

### 01:A7D8

Apply an upward steering pulse.

```asm
; Source    M   X   Instruction       Interpretation
01:A7D8   8   8   INC $1D           ; Add one pixel per update by incrementing the native VY high byte.
01:A7DA   8   8   BRA $01:A7DE      ; Skip the downward path.
```

### 01:A7DC

Apply a downward steering pulse.

```asm
; Source    M   X   Instruction       Interpretation
01:A7DC   8   8   DEC $1D           ; Subtract one from the native VY high byte without clearing its fraction.
```

### 01:A7DE

Advance position before enforcing the stored horizontal limit.

```asm
; Source    M   X   Instruction       Interpretation
01:A7DE   8   8   JSL $04B94A       ; Advance the flight animation.
01:A7E2   8   8   JSL $02D7C2       ; Accelerate and integrate first. The subsequent clamp does not adjust position.
01:A7E6   8   8   REP #$20
01:A7E8  16   8   LDA $11
01:A7EA  16   8   BIT #$0040
01:A7ED  16   8   BNE $01:A7F7      ; Facing bit $40 selects the rightward comparison.
01:A7EF  16   8   LDA $3C
01:A7F1  16   8   CMP $1A           ; Compare the leftward limit against the updated VX.
01:A7F3  16   8   BPL $01:A7FD      ; If limit minus VX is nonnegative, write the limit.
01:A7F5  16   8   BRA $01:A7FF      ; Otherwise retain the stored speed.
```

### 01:A7F7

Check the rightward cap, sharing the write with the leftward path.

```asm
; Source    M   X   Instruction       Interpretation
01:A7F7  16   8   LDA $3C
01:A7F9  16   8   CMP $1A
01:A7FB  16   8   BPL $01:A7FF      ; If limit minus VX is nonnegative, skip the write.
01:A7FD  16   8   STA $1A           ; Clamp stored VX before terrain resolution.
```

### 01:A7FF

Route side contact directly into the common impact code.

```asm
; Source    M   X   Instruction       Interpretation
01:A7FF  16   8   SEP #$20          ; Restore byte accumulator for terrain flags.
01:A801   8   8   JSL $04C0F7       ; Resolve terrain using the flight shape.
01:A805   8   8   LDA $2B
01:A807   8   8   BIT #$03
01:A809   8   8   BNE $01:A812      ; Either side flag enters $01:A812, skipping the receiver-specific gate write at $01:A810.
01:A80B   8   8   JMP $A9CB         ; No side contact. Continue through the visibility check.
```

### 01:A80E

Top-level routines $04 and $06 share the receiver entry.

```asm
; Source    M   X   Instruction       Interpretation
01:A80E   8   8   LDA #$08
01:A810   8   8   STA $30           ; Write the eight-update contact gate only for this entry into impact processing.
```

### 01:A812

Either retire an already rebounded shot or set the first rebound velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:A812   8   8   SEP #$20
01:A814   8   8   STZ $1F           ; Remove horizontal acceleration.
01:A816   8   8   LDX $39           ; Read the retained launch variant with an eight-bit index.
01:A818   8   8   LDA $06BA1E,X     ; Select gravity of 32 or 24 subpixels per update squared.
01:A81C   8   8   STA $1E           ; Store the downward acceleration byte before checking the latch.
01:A81E   8   8   LDA $3B
01:A820   8   8   BNE $01:A871      ; A nonzero latch branches directly to retirement, skipping both the fragment service and visibility tail.
01:A822   8   8   JSR $A93A         ; First impact attempts four fragments before changing phase or velocity.
01:A825   8   8   LDA #$02
01:A827   8   8   STA $3B           ; Set the latch to two. It is not the number of allocated pieces.
01:A829   8   8   LDA #$02
01:A82B   8   8   STA $01           ; Restore the active routine.
01:A82D   8   8   LDA #$04
01:A82F   8   8   STA $02           ; Enter the falling phase.
01:A831   8   8   LDA #$05
01:A833   8   8   JSL $04B967       ; Select rebound animation 5.
01:A837   8   8   REP #$30          ; Widen the accumulator and index registers for the two velocity words.
01:A839  16  16   LDA $1A
01:A83B  16  16   EOR #$FFFF
01:A83E  16  16   INC A
01:A83F  16  16   STA $1A           ; Save the negated 16-bit horizontal velocity.
01:A841  16  16   AND #$C000        ; Retain bits 15 and 14 of the negated word. This is equivalent to sign fill for normal shot speeds only.
01:A844  16  16   STA $3E           ; Cache the two high bits.
01:A846  16  16   LDA $1A
01:A848  16  16   LSR A
01:A849  16  16   LSR A             ; Second logical shift divides the unsigned word by four.
01:A84A  16  16   ORA $3E           ; Merge the original high bits back into the shifted word.
01:A84C  16  16   STA $1A           ; Store reversed quarter speed. A positive incoming $0400 gives $FF00.
01:A84E  16  16   LDA $39
01:A850  16  16   AND #$00FF        ; Discard the adjacent timer byte.
01:A853  16  16   ASL A
01:A854  16  16   TAX               ; Use twice the variant as a byte offset into word tables.
01:A855  16  16   LDA $06BA20,X     ; Select initial upward speed $0300 or $0200.
01:A859  16  16   STA $1C           ; Replace any prior steering pulse.
01:A85B  16  16   LDA $06BA2A,X     ; Select the downward limit $FA00 or $FC00.
01:A85F  16  16   STA $3C           ; Reuse the former horizontal limit as the vertical cap.
01:A861  16  16   LDA #$B9EA
01:A864  16  16   STA $20           ; Return to the compact $B9EA collision record.
01:A866  16  16   JMP $A9CB         ; Normalize widths in the common tail.
```

### 01:A869

Handle reflection separately from ice fragments.

```asm
; Source    M   X   Instruction       Interpretation
01:A869   8   8   JSL $04D757       ; Call the single saved-contact effect service.
01:A86D   8   8   LDA #$08
01:A86F   8   8   STA $30           ; Set the gate to eight and fall through to retirement.
```

### 01:A871

Retire a reflected shot or a shot with the rebound latch already set.

```asm
; Source    M   X   Instruction       Interpretation
01:A871   8   8   SEP #$20
01:A873   8   8   LDA #$0A
01:A875   8   8   STA $01           ; Set primary routine $0A directly.
01:A877   8   8   RTL               ; Return without refreshing the saved animation flags.
```

### 01:A878

Apply the rebound arc and detect floor support.

```asm
; Source    M   X   Instruction       Interpretation
01:A878   8   8   JSL $02D6F8       ; Integrate after subtracting unsigned acceleration bytes. The horizontal byte is zero.
01:A87C   8   8   REP #$20
01:A87E  16   8   LDA $3C
01:A880  16   8   CMP $1C
01:A882  16   8   BMI $01:A886      ; If the vertical limit minus VY is negative, retain the current speed.
01:A884  16   8   STA $1C           ; Otherwise clamp the stored velocity after the displacement.
01:A886  16   8   SEP #$20
01:A888   8   8   JSL $04C0F7       ; Resolve terrain against the compact shape.
01:A88C   8   8   LDA $2B
01:A88E   8   8   BIT #$04
01:A890   8   8   BEQ $01:A896      ; Without ground bit $04 remain airborne.
01:A892   8   8   INC $02           ; Advance from phase $04 to $06 in two byte increments.
01:A894   8   8   INC $02
01:A896   8   8   JMP $A9CB         ; Perform the common visibility check.
```

### 01:A899

Wait for the first supported animation marker.

```asm
; Source    M   X   Instruction       Interpretation
01:A899   8   8   JSL $04C0F7       ; Recompute terrain support.
01:A89D   8   8   LDA $2B
01:A89F   8   8   BIT #$04
01:A8A1   8   8   BEQ $01:A90D      ; Loss of bit $04 breaks the ice before animation advances.
01:A8A3   8   8   JSL $04B94A       ; Advance while supported.
01:A8A7   8   8   JSR $A9DE         ; Test changed animation flags for a cue.
01:A8AA   8   8   LDA $0F
01:A8AC   8   8   BPL $01:A8BE      ; Without bit 7 keep the same phase.
01:A8AE   8   8   INC $02           ; Advance twice to phase $08.
01:A8B0   8   8   INC $02
01:A8B2   8   8   LDA $39
01:A8B4   8   8   ASL A
01:A8B5   8   8   STA $3E           ; Save twice the variant in scratch.
01:A8B7   8   8   CLC
01:A8B8   8   8   ADC #$06
01:A8BA   8   8   JSL $04B967       ; Select animation 6 on dry ground or 8 for the wet variant.
01:A8BE   8   8   JMP $A9CB         ; Return through the visibility tail.
```

### 01:A8C1

Wait for the second supported animation marker.

```asm
; Source    M   X   Instruction       Interpretation
01:A8C1   8   8   JSL $04C0F7       ; Test support again.
01:A8C5   8   8   LDA $2B
01:A8C7   8   8   BIT #$04
01:A8C9   8   8   BEQ $01:A90D      ; Loss of bit $04 takes the same break path.
01:A8CB   8   8   JSL $04B94A       ; Advance the current animation.
01:A8CF   8   8   JSR $A9DE         ; Check for a changed cue.
01:A8D2   8   8   LDA $0F
01:A8D4   8   8   BMI $01:A8D9      ; Bit 7 arms the stationary countdown.
01:A8D6   8   8   JMP $A9CB         ; Otherwise keep phase $08.
```

### 01:A8D9

Set up the stationary timer and collision record.

```asm
; Source    M   X   Instruction       Interpretation
01:A8D9   8   8   INC $02           ; Advance by two to phase $0A.
01:A8DB   8   8   INC $02
01:A8DD   8   8   LDA #$F0
01:A8DF   8   8   STA $3A           ; Initialize the stationary timer to 240.
01:A8E1   8   8   REP #$20
01:A8E3  16   8   LDA $39
01:A8E5  16   8   AND #$000F        ; Use only the low nibble of the variant word read.
01:A8E8  16   8   ASL A
01:A8E9  16   8   STA $0002         ; Store two times the variant at absolute $0002, separate from the direct-page phase.
01:A8EC  16   8   ASL A
01:A8ED  16   8   ASL A
01:A8EE  16   8   CLC
01:A8EF  16   8   ADC $0002         ; Compute the ten-byte stride by adding eight times the variant to twice the variant.
01:A8F2  16   8   ADC #$BA08
01:A8F5  16   8   STA $20           ; Set the collision address to $BA08 or $BA12.
01:A8F7  16   8   JMP $A9CB         ; The timer does not count down on setup.
```

### 01:A8FA

Check for expiry before decrementing the stationary timer.

```asm
; Source    M   X   Instruction       Interpretation
01:A8FA   8   8   LDA $3A
01:A8FC   8   8   BEQ $01:A90D      ; Zero on entry skips the terrain call and breaks immediately.
01:A8FE   8   8   DEC $3A           ; One becomes zero and still reaches the support test. Continuous support permits 240 decrements, then expiry on the next dispatch.
01:A900   8   8   JSL $04C0F7       ; Recheck ground even on the last decrement.
01:A904   8   8   LDA $2B
01:A906   8   8   BIT #$04
01:A908   8   8   BEQ $01:A90D      ; Missing support breaks the ice on this update.
01:A90A   8   8   JMP $A9CB         ; Otherwise continue through the ordinary tail.
```

### 01:A90D

Share the final break across unsupported phases and grounded expiry.

```asm
; Source    M   X   Instruction       Interpretation
01:A90D   8   8   LDA #$0A
01:A90F   8   8   STA $01           ; Schedule removal before requesting fragments.
01:A911   8   8   JSR $A93A         ; Request debris even when +$3B is already set. This path does not consult the impact latch.
01:A914   8   8   RTL               ; Skip the visibility and flag update.
```

### 01:A915

Use a different timer order for the startup obstruction.

```asm
; Source    M   X   Instruction       Interpretation
01:A915   8   8   DEC $3A           ; Decrement before testing, unlike the stationary phase.
01:A917   8   8   BNE $01:A91E      ; Only a nonzero remainder permits movement.
01:A919   8   8   LDA #$0A
01:A91B   8   8   STA $01           ; Zero schedules removal without fragments.
01:A91D   8   8   RTL               ; Return immediately on the 120th uninterrupted recoil update.
```

### 01:A91E

Reverse VX on every surviving recoil update.

```asm
; Source    M   X   Instruction       Interpretation
01:A91E   8   8   REP #$20
01:A920  16   8   LDA $1A
01:A922  16   8   EOR #$FFFF
01:A925  16   8   INC A
01:A926  16   8   STA $1A           ; Negate the whole velocity word. Successive displacements alternate signs.
01:A928  16   8   JSL $02D7F3       ; Move horizontally with no acceleration.
01:A92C  16   8   JSL $04B94A       ; Advance the obstruction animation.
01:A930  16   8   JMP $A9CB         ; Return through the common width reset.
```

### 01:A933

Release the ordinary weapon slot on the removal dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:A933   8   8   DEC $0A0D         ; Decrement the shared active-shot count.
01:A936   8   8   JML $02D933       ; Tail-call the slot cleanup routine.
```

### 01:A93A

Attempt four debris allocations at first impact or final ground break.

```asm
; Source    M   X   Instruction       Interpretation
01:A93A   8   8   PHP               ; Save caller flags including the width bits.
01:A93B   8   8   SEP #$20
01:A93D   8   8   LDA $12
01:A93F   8   8   STA $0000         ; Pass the parent byte at +$12 through absolute $0000.
01:A942   8   8   LDA #$2B
01:A944   8   8   STA $0001         ; Place $2B in scratch $0001. The effect allocator itself selects effect $37.
01:A947   8   8   LDA #$04          ; Load selector 4 before the repeated calls.
01:A949   8   8   JSL $02D9A8       ; First allocation attempt.
01:A94D   8   8   JSL $02D9A8       ; Second attempt regardless of the previous result.
01:A951   8   8   JSL $02D9A8       ; Third attempt without a status branch.
01:A955   8   8   JSL $02D9A8       ; Fourth attempt. The caller never checks how many slots were available.
01:A959   8   8   LDA $BA31         ; Read the cue using the current data bank. The retained bank $06 row ends in $2C.
01:A95C   8   8   JSL $01802B       ; Request the cue even if every allocation failed.
01:A960   8   8   PLP               ; Restore the status saved at entry.
```

### 01:A961

Return from the short fragment call.

```asm
; Source    M   X   Instruction       Interpretation
01:A961   8   8   RTS               ; Both reviewed callers entered in M8/X8.
```

### 01:A9CB

Normalize caller widths and update the visibility and animation latches.

```asm
; Source    M   X   Instruction       Interpretation
01:A9CB   8   8   SEP #$30          ; Entries with M8/X8, M16/X8 and M16/X16 converge on this width reset.
01:A9CD   8   8   JSL $02D636       ; Refresh visibility.
01:A9D1   8   8   LDA $0E
01:A9D3   8   8   BNE $01:A9D9      ; A nonzero visibility result keeps the current routine.
01:A9D5   8   8   LDA #$0A
01:A9D7   8   8   STA $01           ; An offscreen shot schedules removal without a fragment call here.
01:A9D9   8   8   LDA $0F
01:A9DB   8   8   STA $37           ; Save this update's animation flags for the next cue comparison.
01:A9DD   8   8   RTL               ; Return to the weapon dispatcher.
```

### 01:A9DE

Filter cues by the complete previous animation flag byte.

```asm
; Source    M   X   Instruction       Interpretation
01:A9DE   8   8   LDA $0F
01:A9E0   8   8   BIT #$7F
01:A9E2   8   8   BEQ $01:A9F5      ; A marker with all seven low bits clear produces no cue.
01:A9E4   8   8   CMP $37
01:A9E6   8   8   BEQ $01:A9F5      ; Suppress a repeated full byte including the high marker bit.
01:A9E8   8   8   AND #$7F
01:A9EA   8   8   DEC A             ; Remove the high marker bit before indexing.
01:A9EB   8   8   TAX               ; Convert the one-based cue number to a zero-based index.
01:A9EC   8   8   LDA $BA2E,X       ; Read the bank-relative cue table. No explicit upper bound appears here.
01:A9EF   8   8   BMI $01:A9F5      ; Skip entries with bit 7 set.
01:A9F1   8   8   JSL $01802B       ; Request the selected cue.
01:A9F5   8   8   RTS               ; Return to windup or one of the grounded animation phases.
```

### 02:D859

Search the effect pool for each fragment request.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30          ; The caller uses M8/X16. Switch to a word occupancy probe and word index.
02:D85B  16  16   LDX #$1818        ; Start at the lowest slot $1818 on every attempt.
02:D85E  16  16   LDA $0000,X       ; Read two bytes. A zero first byte alone is insufficient if the second is nonzero.
02:D861  16  16   BEQ $02:D8C1      ; A zero word reaches the success return with X still pointing at the slot.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance one $20-byte record.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Repeat below $1D18, an exclusive bound giving 40 slots.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Failure returns A = 1 in byte mode, clearing the zero flag.
02:D872   8  16   RTL               ; Return without changing any occupied slot.
```

### 02:D8C1

Signal a free small slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Restore byte accumulator and set Z, leaving X wide for the indexed writes.
02:D8C3   8  16   RTL               ; Return the slot address in X.
```

### 02:D9A8

Allocate one fragment and count only successes.

```asm
; Source    M   X   Instruction       Interpretation
02:D9A8   8   8   PHP               ; Save the caller status for both return paths.
02:D9A9   8   8   SEP #$20
02:D9AB   8   8   REP #$10          ; Widen X for the effect pool.
02:D9AD   8  16   STA $0002         ; Stash the input selector at absolute $0002.
02:D9B0   8  16   LDA #$37
02:D9B2   8  16   STA $0003         ; Write effect ID $37 independently of the caller's $2B in $0001.
02:D9B5   8  16   JSL $02D859       ; Scan the pool for a zero occupancy word.
02:D9B9   8  16   BNE $02:DA18      ; On failure skip the active count and all slot writes.
02:D9BB   8  16   INC $0A82         ; Count the successful fragment before initialization.
02:D9BE   8  16   BRA $02:D9D3      ; Skip the alternative effect entry and share its record writer.
```

### 02:D9D3

Populate a fragment record and return the original selector for the next call.

```asm
; Source    M   X   Instruction       Interpretation
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X       ; Mark the chosen effect slot active.
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X       ; Copy the parent sprite byte.
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X       ; Copy parent +$18.
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X       ; Transfer the byte previously copied from parent +$12.
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X       ; Assign effect ID $37.
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; Assign the input selector. Frost Shield supplies 4 before the first attempt.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0          ; Only bits 7 and 6 of scratch $0001 can toggle parent flags. $2B contributes neither.
02:D9F9   8  16   EOR $11
02:D9FB   8  16   STA $0011,X       ; For ordinary ice the effect inherits +$11 unchanged.
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C         ; Clear the absolute word at $000C. This write is not indexed by the effect slot.
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Copy the integer X word without touching the slot fraction at +$04.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X       ; Copy the integer Y word without touching +$07.
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002         ; Reload the selector into A to support the next call.
02:DA12   8  16   STX $0002         ; Replace both scratch bytes $0002 and $0003 with the allocated slot address.
02:DA15   8  16   PLP               ; Restore the caller status.
```

### 02:DA16

Report a successful fragment allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Clear carry after restoring status.
02:DA17   8   8   RTL               ; Return to the caller with A holding the input selector.
```

### 02:DA18

Recover caller widths on failure.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Restore flags without reloading the selector. The failed search returned A = 1.
```

### 02:DA19

Report an exhausted effect pool.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Set carry on failure.
02:DA1A   8   8   RTL               ; The caller ignores carry and issues all remaining attempts. Without an intervening slot release these will also fail.
```

## Sources

- `docs/parity/x3-frost-shield/README.md`
- `docs/parity/x3-frost-shield/native/ordinary.asm`
- `XSharp/Engine/Players/X3FrostShieldControl.cs`

## Open questions

- Static review of the pinned X3 USA revision. No emulator, gameplay replay or live timing check was performed. Terrain resolution, material sampling and external receiver scheduling are treated as service boundaries.
- X3FrostShieldControl.Step calls Finish after Impact for routine 4 even when the rebound latch is already set. The original branch at $01:A820 returns through $01:A877 without the visibility or previous-flag update. A second receiver hit near the visibility boundary would test the difference. No visible consequence is established.
- The retained bank $06 collision and cue rows supply the data-bank interpretation for short addresses. This review does not independently trace the caller's data-bank setup.
- An exhaustive arithmetic check for all 2,049 integer input speeds from -1024 through 1024 subpixels per update found that the native two-bit merge equals an arithmetic right shift of the negated speed by two. For arbitrary out-of-range inputs the high bits can differ, so the equivalence is limited to the interval checked.
