# X1 — Selector $39 motion, asymmetric retirement and the $38 emitter

X1 USA 1.0 has zero type 1 / ID $39 placement tuples. The verified $F3CF/$38 emitter requests $39 with +$0B = $80 and +$0C = 1. Its child initializes, advances the sequence and moves on that same dispatch. It moves down two pixels per update and left by a total of 12.375 pixels, retiring on update 32 before the last display request. The opposite branch would retire on update 33. The $78 byte never drives lifetime from this entry. Preserve the sign tests, the order of movement and retirement and the first-free scan in an XSharp implementation. A conditional stage $05 path is type 3 / $50 to $38 to $39. This is a producer chain, with no direct $39 stage record.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect $39 | +$00 | 1 | Activity 1 after allocation. Restricted passes skip controller execution for this positive slot. | `87:F521`, `80:D363`, `80:D388`, `82:839A` |
| Effect $39 | +$01 | 1 | Zero selects initialization. One and all other nonzero values enter the common update. | `87:F56F`, `87:F573`, `82:839A` |
| Effect $39 | +$04 | 3 | X fraction followed by the integer word. The producer sets only the integer. Integration adds sign-extended VX. | `87:F560`, `82:820D`, `82:8211`, `82:821E` |
| Effect $39 | +$07 | 3 | Y fraction and integer word. Screen Y increases when VY is negative. | `87:F569`, `82:8223`, `82:8227`, `82:823A` |
| Effect $39 | +$0A | 1 | Pool-local selector $39, doubled to byte offset $72. | `87:F526`, `87:B1BD`, `80:D36B`, `80:D392` |
| Effect $39 | +$0B | 1 | Low seven bits select a sequence. Bit 7 enables movement and bypasses stationary retirement. Both writers use $80. | `87:F530`, `87:B1C7`, `87:F58E`, `87:F596`, `87:F5BF` |
| Effect $39 | +$0C | 1 | Zero chooses positive VX. Nonzero chooses negative VX. Only read at moving initialization. | `87:F52B`, `87:B1C2`, `87:F598`, `87:F59A` |
| Effect $39 | +$0E | 1 | Camera result. Failure clears the display byte without cancelling the moving slot. | `82:80D6`, `82:80DD`, `80:D369` |
| Effect $39 | +$0F | 1 | Sequence flags. Bit 7 selects a relative next record and gates stationary retirement. | `84:8F44`, `84:8EFD`, `87:F5C1` |
| Effect $39 | +$11 | 1 | Shared attributes masked with $30 and combined with $04. Moving setup explicitly sets or clears bit 6. | `87:F57E`, `87:F59E`, `87:F5A9` |
| Effect $39 | +$12 | 1 | Negative display selector $FF maps to dispatch offset $0A. | `87:F586`, `82:80E1`, `82:80E5` |
| Effect $39 | +$13 | 1 | Remaining duration. Stationary retirement tests for one after the tick. | `84:8F3E`, `84:8EEE`, `87:F5C5`, `87:F5C7` |
| Effect $39 | +$14 | 2 | Current sequence address in bank $AF for this family, initially resolved from a relative word. | `84:8F20`, `84:8F34`, `84:8F38`, `84:8EF8` |
| Effect $39 | +$16 | 1 | Sequence family $17, selecting the three-byte record at $AF:A045. | `87:F582`, `84:8F0E`, `84:8F1C` |
| Effect $39 | +$17 | 1 | Record selector with bit 7 set on load. | `84:8F49`, `84:8F4D` |
| Effect $39 | +$18 | 1 | Cleared once during setup. Exact display interpretation unresolved. | `87:F575` |
| Effect $39 | +$1A | 2 | Signed 8.8 VX. The magnitudes 192 through 6 in steps of six sum to 3168 subpixels. Only the positive branch gets a zero-distance final X step. | `87:F5B0`, `82:820F`, `87:F5DF`, `87:F5F1` |
| Effect $39 | +$1C | 2 | Signed 8.8 VY of -512. Total downward displacement is 64 pixels for negative VX or 66 for positive VX. | `87:F5B5`, `82:8225` |
| Effect $39 | +$1E | 1 | Initialized to 120. The isolated decrement has no verified incoming route. The direct movement helper never applies this as gravity. | `87:F58A`, `87:F5CD`, `87:F5D9` |
| Emitter $38 | +$02 | 1 | Zero enables the counter route. Two selects a separate link watcher. | `87:D5B9`, `87:B15F`, `87:F47D`, `87:F4BE` |
| Emitter $38 | +$03 | 1 | First attempt after 16 enabled counter ticks, then every eight. A failed attempt still reloads this byte. | `87:F48E`, `87:F4D3`, `87:F4D9` |
| Emitter $38 | +$0B | 1 | Emitter subtype 2 from actor $50 or 1 from $3E. Selects a four-byte configuration row. | `87:D5BE`, `87:B164`, `87:F490` |
| Emitter $38 | +$0C | 1 | Enable byte set to one by both upstream routes. Zero pauses both counters. | `87:D5C3`, `87:B169`, `87:F4C7` |
| Emitter $38 | +$1E | 2 | Ordinary emitter budget. From 256 it permits attempts on eligible ticks 16 through 248 in steps of eight, at most 30 without interruption. Tick 256 clamps to one. | `87:F488`, `87:F4CD`, `87:F4E3` |
| Low WRAM | $1F41 | 1 | An asserted stop byte retires the emitter after the possible spawn. | `87:F4E7`, `87:F4EA` |
| Low WRAM | $0BA6 | 2 | Shared random state consumed twice per successful allocation and zero times on failure. | `84:9089`, `84:9094`, `84:909B`, `87:F535`, `87:F53F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted slot loop. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary slot loop. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Camera and display helper. |
| `80:F441` | `68 F5` | `80` | `80:F568` | `80:D36F` | Ordinary pass, pool $F3CF, selector $39. |
| `80:F441` | `68 F5` | `80` | `80:F568` | `80:D396` | Restricted pass, same word for negative activity. |
| `80:F569` | `6F F5 87` | encoded | `87:F56F` | `80:F568` | Long controller call from the bank-$80 bridge. |
| `87:F591` | `07 8F 84` | encoded | `84:8F07` | `87:F590` | Initialize sequence. |
| `87:F5BA` | `EA 8E 84` | encoded | `84:8EEA` | `87:F5B9` | Advance sequence. |
| `87:F5D2` | `98 83 82` | encoded | `82:8398` | `87:F5D1` | Stationary release. |
| `87:F5D6` | `B4 80 82` | encoded | `82:80B4` | `87:F5D5` | Stationary display. |
| `87:F5DA` | `0A 82 82` | encoded | `82:820A` | `87:F5D9` | Position update. |
| `87:F5F6` | `B4 80 82` | encoded | `82:80B4` | `87:F5F5` | Moving display. |
| `87:F5FC` | `98 83 82` | encoded | `82:8398` | `87:F5FB` | Moving release. |
| `AF:A045` | `30 AE AF` | encoded | `AF:AE30` | `84:8F1C` | Three-byte family $17 metadata pointer. The load uses the low word and $84:8F24 reads the bank. |
| `80:F43F` | `63 F5` | `80` | `80:F563` | `80:D36F` | Pool selector $38, the ordinary producer path. |
| `80:F564` | `77 F4 87` | encoded | `87:F477` | `80:F563` | Emitter controller. |
| `87:F4BB` | `07 8F 84` | encoded | `84:8F07` | `87:F4BA` | Parent sequence initialization. |
| `87:F4C3` | `C7 F4` | `87` | `87:F4C7` | `87:F4C0` | Emitter path for +$02 = 0. |
| `87:F4C5` | `F8 F4` | `87` | `87:F4F8` | `87:F4C0` | Link watcher for +$02 = 2, outside the producer path. |
| `87:F4DC` | `19 F5` | `87` | `87:F519` | `87:F4DB` | Direct $39 producer. |
| `87:F4DF` | `E7 F4` | `87` | `87:F4E7` | `87:F4DE` | Continue after the attempt. |
| `87:F4ED` | `EA 8E 84` | encoded | `84:8EEA` | `87:F4EC` | Parent sequence clock. |
| `87:F4F1` | `B4 80 82` | encoded | `82:80B4` | `87:F4F0` | Parent display. |
| `87:F4F5` | `98 83 82` | encoded | `82:8398` | `87:F4F4` | Parent retirement. |
| `87:F51C` | `D3 82 82` | encoded | `82:82D3` | `87:F51B` | Allocate one child. |
| `87:F536` | `86 90 84` | encoded | `84:9086` | `87:F535` | X-offset draw. |
| `87:F540` | `86 90 84` | encoded | `84:9086` | `87:F53F` | Y-offset draw. |
| `87:B1B3` | `D3 82 82` | encoded | `82:82D3` | `87:B1B2` | Potential batch allocator. |
| `87:B1CD` | `86 90 84` | encoded | `84:9086` | `87:B1CC` | Potential X-offset draw. |
| `87:B1D7` | `86 90 84` | encoded | `84:9086` | `87:B1D6` | Potential Y-offset draw. |
| `80:F993` | `57 FB` | `80` | `80:FB57` | `80:D55A` | Actor $50. Stage $05 tuples at decimal indices 98 and 100 have parameter 0 and integer positions (6086,178) and (6190,178). |
| `80:F96F` | `FD FA` | `80` | `80:FAFD` | `80:D55A` | Actor $3E. No type 3 placement found for this additional route. |
| `80:FB58` | `AF D3 87` | encoded | `87:D3AF` | `80:FB57` | Placed actor controller. |
| `80:FAFE` | `5D AF 87` | encoded | `87:AF5D` | `80:FAFD` | Other actor controller. |
| `87:D3D6` | `92 D5` | `87` | `87:D592` | `87:D3D5` | Create the enabled subtype 2 emitter. |
| `87:D3FB` | `98 83 82` | encoded | `82:8398` | `87:D3FA` | Retire the owner. |
| `87:D595` | `D3 82 82` | encoded | `82:82D3` | `87:D594` | Allocate the first emitter route. |
| `87:AF7A` | `6F B1` | `87` | `87:B16F` | `87:AF79` | Separate preceding loop. |
| `87:AF7D` | `34 B1` | `87` | `87:B134` | `87:AF7C` | Create a subtype 1 emitter. |
| `87:AF80` | `98 83 82` | encoded | `82:8398` | `87:AF7F` | Release the owner. |
| `87:B137` | `D3 82 82` | encoded | `82:82D3` | `87:B136` | Allocate the other emitter route. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Select the restricted pass when $1F17 is set.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Zero takes the ordinary loop at $D29D.
80:D298   8   8   JSR $D380         ; Nonzero selects $D380.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Enter the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Visit every occupied slot.
```

### 80:D35B

Scan 31 direct pages at $1928 through $1CE8, stride $20.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Set D to the current slot.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip only zero activity.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the previous display request bit before updating.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the local selector as a byte index.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Fetch a bank-$80 word from $F3CF + 2*ID and call the local bridge.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08        ; The limit $1D08 is exclusive.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

The restricted pass calls controllers only when activity has bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3
80:D38C   8   8   BPL $80:D39B      ; Positive slots skip the controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear bit 7 on the dispatch path.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same program-bank word table as the ordinary pass.
80:D399   8   8   BRA $80:D3A3
```

### 80:D39B

Refresh a positive slot only if its saved display byte is negative.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; A nonnegative display byte suppresses refresh.
80:D39F   8   8   JSL $8280B4       ; Recheck the camera without advancing the controller.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08        ; Same exclusive upper bound.
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F568

Enter the long controller and unwind the caller's short return.

```asm
; Source    M   X   Instruction       Interpretation
80:F568   8   8   JSL $87F56F       ; The full three-byte operand selects $87:F56F.
80:F56C   8   8   RTS
```

### 82:82D3

Search the $1928 pool for a slot with both activity and mode zero.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; Read a word at offset zero.
82:82DB  16  16   BEQ $82:833B      ; Return the first free address in X.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance one $20-byte slot.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Report exhaustion with A = 1, Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Return a candidate, leaving allocation to the caller.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force Z set, M8, X16. Y is intact.
82:833D   8  16   RTL
```

### 82:8398

Retire the current direct-page object.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the activity and mode pair.
82:839C  16   8   STZ $02           ; Clear offsets 2 and 3.
82:839E  16   8   STZ $0E           ; Clear both display bytes. Position fractions survive this helper.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 87:F56F

Use +$01 as a one-time latch. Initialization falls into the common update.

```asm
; Source    M   X   Instruction       Interpretation
87:F56F   8   8   LDA $01
87:F571   8   8   BNE $87:F5B9      ; Any nonzero value skips setup.
87:F573   8   8   INC $01           ; A new slot changes from zero to one.
87:F575   8   8   STZ $18           ; Clear the local +$18 byte.
87:F577   8   8   LDA $0BB9
87:F57A   8   8   AND #$30
87:F57C   8   8   ORA #$04
87:F57E   8   8   STA $11           ; Keep $0BB9 bits 4 and 5 and force bit 2.
87:F580   8   8   LDA #$17
87:F582   8   8   STA $16           ; Select sequence family $17.
87:F584   8   8   LDA #$FF
87:F586   8   8   STA $12           ; Use display selector $FF.
87:F588   8   8   LDA #$78
87:F58A   8   8   STA $1E           ; Write $78 once. Neither live route decrements it.
87:F58C   8   8   LDA $0B
87:F58E   8   8   AND #$7F          ; Strip the motion bit to obtain the sequence number.
87:F590   8   8   JSL $848F07       ; Load the initial sequence record.
87:F594   8   8   LDA $0B
87:F596   8   8   BPL $87:F5B9      ; With bit 7 clear, jump directly to the first animation step.
87:F598   8   8   LDA $0C
87:F59A   8   8   BEQ $87:F5A7      ; A zero direction byte requests positive VX.
87:F59C   8   8   LDA #$40
87:F59E   8   8   TSB $11           ; Otherwise set bit 6.
87:F5A0   8   8   REP #$20
87:F5A2  16   8   LDA #$FF40        ; Initial VX is -192 subpixels.
87:F5A5  16   8   BRA $87:F5B0      ; Join the common velocity stores in M16.
```

### 87:F5A7

The other direction clears attribute bit 6.

```asm
; Source    M   X   Instruction       Interpretation
87:F5A7   8   8   LDA #$40
87:F5A9   8   8   TRB $11           ; TRB clears the selected bit.
87:F5AB   8   8   REP #$20
87:F5AD  16   8   LDA #$00C0        ; Initial VX is +192 subpixels.
```

### 87:F5B0

Store horizontal speed and a fixed downward velocity.

```asm
; Source    M   X   Instruction       Interpretation
87:F5B0  16   8   STA $1A           ; Signed 8.8 horizontal speed.
87:F5B2  16   8   LDA #$FE00
87:F5B5  16   8   STA $1C           ; VY = -512 subpixels. Movement subtracts it from screen Y.
87:F5B7  16   8   SEP #$20
```

### 87:F5B9

Advance the sequence first, even when this is the initialization dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:F5B9   8   8   JSL $848EEA       ; Step duration and records before checking the variant.
87:F5BD   8   8   LDA $0B
87:F5BF   8   8   BMI $87:F5D9      ; High bit set bypasses the animation-end test.
87:F5C1   8   8   LDA $0F
87:F5C3   8   8   BPL $87:F5D5      ; Nonnegative flags keep the stationary slot displayed.
87:F5C5   8   8   LDA $13
87:F5C7   8   8   CMP #$01
87:F5C9   8   8   BEQ $87:F5D1      ; Marked record and remaining duration exactly one release the stationary slot.
87:F5CB   8   8   BRA $87:F5D5      ; The unconditional branch skips the two-instruction counter fragment.
```

### 87:F5CD

Isolated countdown fragment with no incoming edge from the reviewed entry.

```asm
; Source    M   X   Instruction       Interpretation
87:F5CD   8   8   DEC $1E           ; Would decrement +$1E if entered here.
87:F5CF   8   8   BNE $87:F5D5      ; A nonzero result would display. Zero would fall through to release.
```

### 87:F5D1

Release on the stationary end condition.

```asm
; Source    M   X   Instruction       Interpretation
87:F5D1   8   8   JML $828398       ; Tail-call the common clear routine.
```

### 87:F5D5

Refresh a surviving stationary slot.

```asm
; Source    M   X   Instruction       Interpretation
87:F5D5   8   8   JML $8280B4       ; The camera helper returns directly to the bridge.
```

### 87:F5D9

Move before damping. The nonnegative arm retains a zero result.

```asm
; Source    M   X   Instruction       Interpretation
87:F5D9   8   8   JSL $82820A       ; Integrate using the old velocity. This entry bypasses acceleration.
87:F5DD   8   8   REP #$20
87:F5DF  16   8   LDA $1A
87:F5E1  16   8   BMI $87:F5EB      ; Negative VX is handled separately.
87:F5E3  16   8   SEC
87:F5E4  16   8   SBC #$0006        ; Subtract six from a nonnegative word.
87:F5E7  16   8   BMI $87:F5F9      ; Release only if the new value is negative.
87:F5E9  16   8   BRA $87:F5F1      ; Store zero as a surviving velocity.
```

### 87:F5EB

The negative arm releases on zero as well as positive results.

```asm
; Source    M   X   Instruction       Interpretation
87:F5EB  16   8   CLC
87:F5EC  16   8   ADC #$0006        ; Add six subpixels toward zero.
87:F5EF  16   8   BPL $87:F5F9      ; If the result is nonnegative skip both the store and display.
87:F5F1  16   8   STA $1A           ; Commit the surviving horizontal speed.
87:F5F3  16   8   SEP #$20
87:F5F5   8   8   JML $8280B4       ; Display after movement. An out-of-range result alone does not retire the slot.
```

### 87:F5F9

Both sign crossings terminate before display.

```asm
; Source    M   X   Instruction       Interpretation
87:F5F9  16   8   SEP #$20
87:F5FB   8   8   JML $828398       ; The last movement already occurred. The old velocity word remains in the inactive slot.
```

### 82:820A

Enter the integrator without the acceleration preamble.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; Save M8/X8 and flags.
```

### 82:820B

Integrate 24-bit positions with the low byte representing 1/256 pixel.

```asm
; Source    M   X   Instruction       Interpretation
82:820B   8   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add the X velocity to the low word.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Negative VX needs sign extension.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Include the low-word carry in the high byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the positive-up Y velocity from screen Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Use $00 or $FF as the sign-extension byte.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate borrow to the high byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the entry status.
```

### 82:823D

Restore the caller of the direct movement helper.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The movement helper has completed this update.
```

### 82:80B4

Unsigned translated camera tests cover relative integer X from -32 to 287 and Y from -16 to 239.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract camera X.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject a translated X at least $0140.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Subtract camera Y.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept a translated Y below $0100.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Out of range clears the display byte.
82:80D8   8   8   RTL
```

### 82:80D9

Record the in-range result before display routing.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Dispatch on the display selector, with a negative selector replaced by $0A.
```

### 84:8F07

Resolve a three-byte family record and a relative sequence word.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the argument in low WRAM.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX               ; Index the family table by 3 times +$16. Family $17 selects offset $45.
84:8F1C  16  16   LDA $AFA000,X     ; Read the base word, here $AE30.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Read its bank, here $AF.
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Select that bank for indirect loads.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A
84:8F33  16  16   TAY               ; Y16 = twice the masked sequence byte.
84:8F34  16  16   LDA ($14),Y       ; Sequence zero has displacement $0010 relative to $AF:AE30.
84:8F36  16  16   ADC $14           ; Add the base to select the first record at $AF:AE40.
```

### 84:8EEA

Advance the current record only on an expiring duration.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the duration byte.
84:8EF0   8   8   BNE $84:8F4F      ; If it is nonzero, return without fetching.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use bank $AF for continued records.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance three bytes.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; For an unmarked record use that address directly.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; A marked record adds a relative word at the new position.
84:8F05  16   8   BRA $84:8F38      ; Reuse the initial record loader.
```

### 84:8F38

Install the selected record. Setup arrives in M16/X16 and advancement in M16/X8.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Commit the low address of the selected record.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Load duration. The verified sequence starts at six and ticks to five immediately.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Install the flags used by the stationary path.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Write the record selector.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Force bit 7 on the selector.
```

### 84:8F4F

Restore the saved data bank and register widths.

```asm
; Source    M   X   Instruction       Interpretation
84:8F4F   8   8   PLB
84:8F50   8   8   PLP               ; Both entry points return to M8/X8 in this controller.
```

### 84:8F51

Finish the sequence helper.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Return to the caller or to its bridge on a tail call.
```

### 84:9086

Update the shared random state. Neither index register changes.

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16  16   PHP
84:9087  16  16   REP #$20
84:9089  16  16   LDA $0BA6
84:908C  16  16   ASL A
84:908D  16  16   CLC
84:908E  16  16   ADC $0BA6         ; Form three times the old word modulo $10000.
84:9091  16  16   XBA
84:9092  16  16   SEP #$20
84:9094   8  16   STA $0BA7         ; Put its high byte in $0BA7.
84:9097   8  16   CLC
84:9098   8  16   ADC $0BA6
84:909B   8  16   STA $0BA6         ; Accumulate that byte into $0BA6.
84:909E   8  16   PLP               ; Restore M16/X16 for the two masked offsets.
```

### 84:909F

Return the random result.

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16  16   RTL               ; The producer masks the low bits.
```

### 80:F563

The preceding $F3CF entry is the parent controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F563   8   8   JSL $87F477       ; Enter ID $38.
80:F567   8   8   RTS
```

### 87:F477

Initialize the $38 emitter without spawning a child on the first call.

```asm
; Source    M   X   Instruction       Interpretation
87:F477   8   8   LDA $01
87:F479   8   8   BNE $87:F4BE      ; Subsequent calls dispatch by +$02.
87:F47B   8   8   INC $01
87:F47D   8   8   LDA $02
87:F47F   8   8   CMP #$02
87:F481   8   8   BEQ $87:F48A      ; Variant 2 keeps a link in +$1E. It bypasses the countdown setup.
87:F483   8   8   REP #$20
87:F485  16   8   LDA #$0100
87:F488  16   8   STA $1E           ; Set the ordinary lifetime word to 256.
87:F48A  16   8   SEP #$20          ; Arrive in M8 on the linked path or M16 on the ordinary path.
87:F48C   8   8   LDA #$10
87:F48E   8   8   STA $03           ; Start the spacing counter at 16.
87:F490   8   8   LDA $0B
87:F492   8   8   ASL A
87:F493   8   8   ASL A
87:F494   8   8   TAY               ; Use four bytes per subtype with an eight-bit index.
87:F495   8   8   LDA $E3FA,Y
87:F498   8   8   TAX
87:F499   8   8   LDA $7F8200,X
87:F49D   8   8   STA $18
87:F49F   8   8   LDA $11
87:F4A1   8   8   AND #$70
87:F4A3   8   8   STA $11           ; Preserve bits 4 through 6, including the X-offset sign bit.
87:F4A5   8   8   LDA $7F8300,X
87:F4A9   8   8   AND #$0F
87:F4AB   8   8   TSB $11
87:F4AD   8   8   LDA $E3FD,Y
87:F4B0   8   8   STA $12
87:F4B2   8   8   LDA $E3FB,Y
87:F4B5   8   8   STA $16
87:F4B7   8   8   LDA $E3FC,Y
87:F4BA   8   8   JML $848F07       ; Initialize the parent sequence and return to the bridge.
```

### 87:F4BE

Dispatch the parent by the stored byte offset.

```asm
; Source    M   X   Instruction       Interpretation
87:F4BE   8   8   LDX $02
87:F4C0   8   8   JMP ($F4C3,X)     ; Two bank-$87 words distinguish the emitter from a link watcher.
```

### 87:F4C7

Use a word budget and a separate byte spacing counter.

```asm
; Source    M   X   Instruction       Interpretation
87:F4C7   8   8   LDA $0C
87:F4C9   8   8   BEQ $87:F4E7      ; A zero enable byte skips both counters.
87:F4CB   8   8   REP #$20
87:F4CD  16   8   DEC $1E           ; Decrement the lifetime word before the spacing counter.
87:F4CF  16   8   BEQ $87:F4E1      ; Zero bypasses the spacing tick and restores one.
87:F4D1  16   8   SEP #$20
87:F4D3   8   8   DEC $03
87:F4D5   8   8   BNE $87:F4E7      ; Only expiration of the spacing byte permits an attempt.
87:F4D7   8   8   LDA #$08
87:F4D9   8   8   STA $03           ; Reload eight before the allocation call. Failure consumes the attempt.
87:F4DB   8   8   JSR $F519         ; Attempt one independent ID $39.
87:F4DE   8   8   JMP $F4E7         ; Continue to the global stop check.
```

### 87:F4E1

Clamp the word to one, preventing further spawns while the slot remains active.

```asm
; Source    M   X   Instruction       Interpretation
87:F4E1  16   8   REP #$20
87:F4E3  16   8   INC $1E           ; Increment the zero result back to one.
87:F4E5  16   8   SEP #$20
```

### 87:F4E7

Check the global stop byte after any attempt.

```asm
; Source    M   X   Instruction       Interpretation
87:F4E7   8   8   LDA $1F41
87:F4EA   8   8   BNE $87:F4F4      ; Nonzero requests immediate parent retirement.
87:F4EC   8   8   JSL $848EEA       ; Otherwise advance the parent sequence.
87:F4F0   8   8   JML $8280B4       ; Display the parent.
```

### 87:F4F4

Release the parent only.

```asm
; Source    M   X   Instruction       Interpretation
87:F4F4   8   8   JML $828398       ; Previously emitted slots hold no link to this parent.
```

### 87:F519

Request one slot. On success use two random draws for integer offsets.

```asm
; Source    M   X   Instruction       Interpretation
87:F519   8   8   REP #$10
87:F51B   8  16   JSL $8282D3       ; Scan the same pool that contains the emitter.
87:F51F   8  16   BNE $87:F56C      ; Failure skips activation and both random draws.
87:F521   8  16   INC $0000,X       ; Set positive activity 1.
87:F524   8  16   LDA #$39
87:F526   8  16   STA $000A,X       ; Set selector $39.
87:F529   8  16   LDA #$01
87:F52B   8  16   STA $000C,X       ; Force direction 1.
87:F52E   8  16   LDA #$80
87:F530   8  16   STA $000B,X       ; Set motion bit 7 and sequence zero.
87:F533   8  16   REP #$20
87:F535  16  16   JSL $849086
87:F539  16  16   AND #$0007        ; Keep a horizontal magnitude from 0 through 7.
87:F53C  16  16   STA $0000
87:F53F  16  16   JSL $849086
87:F543  16  16   AND #$000F        ; Keep a downward offset from 0 through 15.
87:F546  16  16   STA $0002
87:F549  16  16   LDA $11
87:F54B  16  16   AND #$0040
87:F54E  16  16   BEQ $87:F55A      ; Parent bit 6 clear keeps a positive X offset.
87:F550  16  16   LDA $0000
87:F553  16  16   EOR #$FFFF
87:F556  16  16   INC A
87:F557  16  16   STA $0000         ; Otherwise negate only the initial offset. The child velocity still starts negative.
87:F55A  16  16   LDA $05
87:F55C  16  16   CLC
87:F55D  16  16   ADC $0000
87:F560  16  16   STA $0005,X       ; Write integer X, leaving the fractional byte.
87:F563  16  16   LDA $08
87:F565  16  16   CLC
87:F566  16  16   ADC $0002
87:F569  16  16   STA $0008,X       ; Write integer Y. No owner address is stored.
```

### 87:F56C

Restore byte widths and return to the parent.

```asm
; Source    M   X   Instruction       Interpretation
87:F56C  16  16   SEP #$30          ; M16/X16 on success, M8/X16 on failure.
87:F56E   8   8   RTS
```

### 87:B1A7

The adjacent loop ends with RTS, excluding fallthrough into $B1AD.

```asm
; Source    M   X   Instruction       Interpretation
87:B1A7   8  16   DEY
87:B1A8   8  16   BNE $87:B174      ; The predecessor loops to $B174.
87:B1AA   8  16   SEP #$10
87:B1AC   8   8   RTS               ; Return before the second selector store.
```

### 87:B1AD

A second selector writer could request three children. Its caller is unverified.

```asm
; Source    M   X   Instruction       Interpretation
87:B1AD   8   8   REP #$10
87:B1AF   8  16   LDY #$0003        ; Use a word loop counter of three.
87:B1B2   8  16   JSL $8282D3
87:B1B6   8  16   BNE $87:B1F7      ; The first failure ends the batch without rolling back earlier slots.
87:B1B8   8  16   INC $0000,X
87:B1BB   8  16   LDA #$39
87:B1BD   8  16   STA $000A,X       ; Write the same $39 selector.
87:B1C0   8  16   LDA #$01
87:B1C2   8  16   STA $000C,X       ; Use direction 1.
87:B1C5   8  16   LDA #$80
87:B1C7   8  16   STA $000B,X       ; Use moving sequence zero.
87:B1CA   8  16   REP #$20
87:B1CC  16  16   JSL $849086
87:B1D0  16  16   AND #$000F        ; Both offsets here are nonnegative, each masked to 0 through 15.
87:B1D3  16  16   STA $0000
87:B1D6  16  16   JSL $849086
87:B1DA  16  16   AND #$000F
87:B1DD  16  16   STA $0002
87:B1E0  16  16   LDA $05
87:B1E2  16  16   CLC
87:B1E3  16  16   ADC $0000
87:B1E6  16  16   STA $0005,X       ; Set integer X.
87:B1E9  16  16   LDA $08
87:B1EB  16  16   CLC
87:B1EC  16  16   ADC $0002
87:B1EF  16  16   STA $0008,X       ; Set integer Y.
87:B1F2  16  16   SEP #$20
87:B1F4   8  16   DEY
87:B1F5   8  16   BNE $87:B1B2      ; Continue until three allocations succeed or one fails.
87:B1F7   8  16   SEP #$10
87:B1F9   8   8   RTS
```

### 80:D556

Trace two upstream owners in the separate type 3 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use $F8F3 + twice the actor ID in the program bank.
```

### 80:FB57

Enter the placed actor controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FB57   8   8   JSL $87D3AF       ; Type 3 / $50.
80:FB5B   8   8   RTS
```

### 80:FAFD

Enter the other upstream controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FAFD   8   8   JSL $87AF5D       ; Type 3 / $3E.
80:FB01   8   8   RTS
```

### 87:D3AF

Follow the $50 depletion path through its attempt to create the emitter.

```asm
; Source    M   X   Instruction       Interpretation
87:D3AF   8   8   LDX $01
87:D3B1   8   8   JSR ($D3FF,X)     ; Run the current state before the response checks.
87:D3B4   8   8   LDA $0F
87:D3B6   8   8   AND #$06
87:D3B8   8   8   CMP #$06
87:D3BA   8   8   BEQ $87:D3C5
87:D3BC   8   8   LDA $01
87:D3BE   8   8   CMP #$04
87:D3C0   8   8   BEQ $87:D3C5
87:D3C2   8   8   JSR $D53A
87:D3C5   8   8   LDA $27
87:D3C7   8   8   BEQ $87:D3F3      ; Skip the hit test if health was already zero.
87:D3C9   8   8   JSL $849B43
87:D3CD   8   8   BEQ $87:D3E9      ; A zero response takes another route.
87:D3CF   8   8   LDA $27
87:D3D1   8   8   AND #$7F
87:D3D3   8   8   BNE $87:D3E1      ; Nonzero low seven health bits skip this spawn.
87:D3D5   8   8   JSR $D592         ; Attempt the $38 allocation before the other two calls.
87:D3D8   8   8   JSR $D5C9
87:D3DB   8   8   JSL $84A4AB
87:D3DF   8   8   BRA $87:D3FA      ; Branch to owner release.
```

### 87:D3FA

Clear the defeated actor.

```asm
; Source    M   X   Instruction       Interpretation
87:D3FA   8   8   JSL $828398       ; The emitter has no back-link.
87:D3FE   8   8   RTL
```

### 87:D592

Allocate a $38 at the integer coordinates of actor $50.

```asm
; Source    M   X   Instruction       Interpretation
87:D592   8   8   REP #$10
87:D594   8  16   JSL $8282D3
87:D598   8  16   BNE $87:D5C6      ; Failure skips all emitter writes.
87:D59A   8  16   INC $0000,X       ; Mark the new slot positive.
87:D59D   8  16   LDA #$38
87:D59F   8  16   STA $000A,X       ; Write ID $38.
87:D5A2   8  16   REP #$20
87:D5A4  16  16   LDA $05
87:D5A6  16  16   STA $0005,X
87:D5A9  16  16   LDA $08
87:D5AB  16  16   STA $0008,X       ; Both integer coordinates are copied.
87:D5AE  16  16   SEP #$20
87:D5B0   8  16   LDA $34
87:D5B2   8  16   ORA $11
87:D5B4   8  16   STA $0011,X       ; Merge source attributes.
87:D5B7   8  16   LDA #$00
87:D5B9   8  16   STA $0002,X       ; Offset zero selects the emitter path.
87:D5BC   8  16   LDA #$02
87:D5BE   8  16   STA $000B,X       ; Choose subtype 2.
87:D5C1   8  16   LDA #$01
87:D5C3   8  16   STA $000C,X       ; Enable the emission counters.
87:D5C6   8  16   SEP #$10
87:D5C8   8   8   RTS
```

### 87:AF5D

Actor $3E also requests an emitter on depletion, after two other calls.

```asm
; Source    M   X   Instruction       Interpretation
87:AF5D   8   8   LDX $01
87:AF5F   8   8   JSR ($AFA5,X)
87:AF62   8   8   LDA $27
87:AF64   8   8   BEQ $87:AF99      ; Health must be nonzero before the test.
87:AF66   8   8   JSR $B1FA
87:AF69   8   8   JSL $849B43
87:AF6D   8   8   BEQ $87:AF8F      ; Skip on zero response.
87:AF6F   8   8   LDA $27
87:AF71   8   8   AND #$7F
87:AF73   8   8   BNE $87:AF87      ; Surviving health takes the other branch.
87:AF75   8   8   JSL $84A4AB
87:AF79   8   8   JSR $B16F         ; Call $B16F, which returns before $B1AD.
87:AF7C   8   8   JSR $B134         ; Then request an enabled subtype 1 emitter.
87:AF7F   8   8   JSL $828398       ; Clear the owner.
87:AF83   8   8   SEP #$10
87:AF85   8   8   BRA $87:AFA4
```

### 87:B134

The $3E route creates $38 eight pixels lower.

```asm
; Source    M   X   Instruction       Interpretation
87:B134   8   8   REP #$10
87:B136   8  16   JSL $8282D3
87:B13A   8  16   BNE $87:B16C      ; Failure leaves no new emitter.
87:B13C   8  16   INC $0000,X
87:B13F   8  16   LDA #$38
87:B141   8  16   STA $000A,X       ; Store ID $38.
87:B144   8  16   REP #$20
87:B146  16  16   LDA $05
87:B148  16  16   STA $0005,X       ; Copy integer X.
87:B14B  16  16   LDA $08
87:B14D  16  16   CLC
87:B14E  16  16   ADC #$0008        ; Add eight to integer Y.
87:B151  16  16   STA $0008,X
87:B154  16  16   SEP #$20
87:B156   8  16   LDA $37
87:B158   8  16   ORA $11
87:B15A   8  16   STA $0011,X       ; Merge source attributes.
87:B15D   8  16   LDA #$00
87:B15F   8  16   STA $0002,X       ; Select the ordinary emission path.
87:B162   8  16   LDA #$01
87:B164   8  16   STA $000B,X       ; Choose subtype 1.
87:B167   8  16   LDA #$01
87:B169   8  16   STA $000C,X       ; Enable the counters.
87:B16C   8  16   SEP #$10
87:B16E   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-service-819c0b.md`

## Open questions

- The immediate selector-store search found two routines. Only $87:F519 has a verified caller. No direct use of the adjacent $87:B1AD routine was found. The scan does not rule out computed entries or packed writes.
- Both routines set +$0B = $80 and +$0C = 1. The alternate rightward and stationary paths are decoded behavior with no producer established here. Selector names, appearance and stage activation remain unresolved.
- Controller counts are consecutive actual dispatches in binary arithmetic, without external slot edits. Restricted passes and the allocation address can change wall-clock timing. No gameplay test was run.
