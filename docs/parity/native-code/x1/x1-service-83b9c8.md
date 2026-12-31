# X1 — Armored Armadillo animation requests and marker timing

The X1 USA boss helper translates a request byte, not a final script number. Request $0B always selects assembly $63 and script zero. Other requests index $86:C95D, adding $0B after armor loss, then use assembly $62. The low word and bank of the script directory come from a three-byte entry at $AF:A000 + 3 * assembly. Each selector indexes a word relative to that directory. The rebound and health-fill transitions call the script loader directly with $02 and $15. They bypass the request map. Two projectile variants also initialize scripts directly and advance once during initialization. Marker ages below count calls to the animation advance routine, not video frames. The two maps occupy 19 bytes. The body uses one of eleven selectors with armor or eight after armor loss. A separate ball request bypasses both maps in every tested configuration.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Boss direct page | +$02 | 1 | Even byte offset into the entrance table. Combat reuses this byte for actions. | `83:B1FC`, `83:B223`, `83:B270`, `83:B281`, `83:B2BA`, `83:B5F0`, `83:B8D7` |
| Boss direct page | +$03 | 1 | Rebound uses a nonzero latch to suppress further animation advances until landing. Later combat uses this as the current substate byte. | `83:B23D`, `83:B253`, `83:B272`, `83:B400`, `83:B5D8` |
| Boss direct page | +$0F | 1 | Current script control byte. The high bit identifies a terminal record. In the volley, a new positive event requests a shot. | `83:B245`, `83:B27B`, `83:B294`, `83:B5EA`, `83:B6CA` |
| Boss direct page | +$11 | 1 | Body mode sets bit 0, ball mode clears it. Other bits including the facing bit remain intact in the wrapper. | `83:B9E4`, `83:B9F6` |
| Boss direct page | +$14 | 2 | Little-endian script cursor. The common loader uses this temporarily as the directory base for a relative word lookup. | `84:8F20`, `84:8F34`, `84:8F36` |
| Boss direct page | +$16 | 1 | Assembly ID. The common lookup zero-extends it and multiplies it by three. | `83:B9DC`, `83:B9EC`, `84:8F0E`, `84:8F18` |
| Boss direct page | +$17 | 1 | Pose index in bits 0 through 6, with bit 7 indicating a newly loaded record. Volley handling clears the high bit before examining +$0F. | `83:B6C2`, `83:B6C8` |
| Boss direct page | +$18 | 1 | The wrapper writes zero for the body or $40 for the ball. This field is separate from the assembly byte. | `83:B9E6`, `83:B9FA` |
| Boss direct page | +$1C | 2 | Signed vertical speed. Its high byte tests the descending condition before the rebound script switch. | `83:B231`, `83:B238`, `83:B249`, `83:BA0F` |
| Boss direct page | +$33 | 1 | Zero selects the armored request map. Nonzero adds eleven to the request index, except for the ball request. | `83:B9CF`, `83:B9D4`, `83:B8D3` |
| Boss direct page | +$36 | 1 | Volley request count. An event decrements it before shot allocation, and the post-hit path can resume its remaining count. | `83:B6B6`, `83:B6D0`, `83:B8A7` |
| Shot direct page | +$0B | 1 | Zero means straight. Nonzero direction values 1 through 8 use the radial script and index direction records at stride $10. This code does not clamp the value. | `83:B955`, `83:B959`, `83:B95E` |
| Shot direct page | +$16 | 1 | Both shot types set assembly $63 before direct script selection. | `83:B94F`, `83:B980`, `83:B9A9` |
| Request map in DB $86 | $C95D | 19 | Byte selectors for requests $00 through $0A with armor, followed by $00 through $07 without it. The next byte at $C970 is already part of the volley-count table. | `83:B9D4`, `83:B9D7`, `83:B6B3` |
| Assembly directory in bank $AF | $A000 + 3 * assembly | 3 | Each entry is a two-byte little-endian directory base followed by one data bank byte. The verified entries are $AF:A126 and $AF:A129. | `84:8F18`, `84:8F1C`, `84:8F24`, `84:8F29` |
| Selector directory in bank $AF | base + 2 * selector | 2 | Little-endian displacement from the directory base. Selector $0E uses word $00DD at $AF:CCD4 relative to $CCB8. Shot selector $03 uses word $0035 at $AF:CE19 relative to $CE13. | `84:8F32`, `84:8F34`, `84:8F36` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:B205` | `0F B2` | `83` | `83:B20F` | `83:B1FE` | Offset $00 selects initial drop. Adjacent entries are two-byte words in program bank $83. |
| `83:B207` | `3D B2` | `83` | `83:B23D` | `83:B1FE` | Offset $02 selects rebound. Adjacent entries are two-byte words in program bank $83. |
| `83:B209` | `77 B2` | `83` | `83:B277` | `83:B1FE` | Offset $04 selects landing. Adjacent entries are two-byte words in program bank $83. |
| `83:B20B` | `94 B2` | `83` | `83:B294` | `83:B1FE` | Offset $06 selects health fill. Adjacent entries are two-byte words in program bank $83. |
| `83:B20D` | `C6 B2` | `83` | `83:B2C6` | `83:B1FE` | Offset $08 selects release delay. Adjacent entries are two-byte words in program bank $83. |
| `83:B228` | `C8 B9` | `83` | `83:B9C8` | `83:B227` | First impact uses the body request mapper. |
| `83:B250` | `07 8F 84` | encoded | `84:8F07` | `83:B24F` | Rebound selector $02 is final, bypassing request translation. |
| `83:B290` | `07 8F 84` | encoded | `84:8F07` | `83:B28F` | Fill selector $15 is final, bypassing request translation. |
| `83:B431` | `C8 B9` | `83` | `83:B9C8` | `83:B430` | Near call with request $0B enters the special assembly branch. |
| `83:B626` | `C8 B9` | `83` | `83:B9C8` | `83:B625` | Guard request $09 uses a near tail jump. |
| `83:B8DE` | `C8 B9` | `83` | `83:B9C8` | `83:B8DD` | Request $00 after updating the armor state. |
| `83:B981` | `07 8F 84` | encoded | `84:8F07` | `83:B980` | Direct initialization for radial shot selector $03. |
| `83:B9AA` | `07 8F 84` | encoded | `84:8F07` | `83:B9A9` | Direct initialization for straight shot selector $02. |
| `83:B9AE` | `EA 8E 84` | encoded | `84:8EEA` | `83:B9AD` | Shared animation advance on both shot paths. |
| `83:B9DF` | `07 8F 84` | encoded | `84:8F07` | `83:B9DE` | Shared script initialization after translating the body request. |
| `83:B9F1` | `07 8F 84` | encoded | `84:8F07` | `83:B9F0` | Shared initialization with ball selector zero. |
| `AF:A126` | `B8 CC` | `AF` | `AF:CCB8` | `84:8F1C` | Assembly $62. Read the low word here and the bank at $AF:A128 through $84:8F24. The directory contains 23 relative words. |
| `AF:A129` | `13 CE` | `AF` | `AF:CE13` | `84:8F1C` | Assembly $63. Read the low word here and the bank at $AF:A12B through $84:8F24. The directory contains seven relative words. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C95D` | `03495D` | `83:B9D7` | 19 | 1 | 1 | 19 | Assembly $62 request map in bank $86. X is the low request byte for the first eleven entries, or request plus eleven for the eight reviewed exposed entries. Request $0B bypasses this load. |
| `AF:A126` | `17A126` | `84:8F1C`, `84:8F24` | 2 | 3 | 2 + 1 | 6 | Operand `AF:A000`, first byte index 294. Three-byte pointers for assemblies $62 and $63. The word and bank loads share X = 3 times the assembly number. They select $AF:CCB8 and $AF:CE13 before the relative selector word is read. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:B9C8

Map body requests using the armor state. The combat callers pass M8/X8, and SEP explicitly sets both widths.

```asm
; Source    M   X   Instruction       Interpretation
83:B9C8   8   8   PHP               ; Save status for both near-call and tail-jump entry.
83:B9C9   8   8   SEP #$30          ; Use the low accumulator byte as the request and byte-wide indices.
83:B9CB   8   8   CMP #$0B
83:B9CD   8   8   BEQ $83:B9EA      ; Request $0B bypasses the armor-dependent map entirely.
83:B9CF   8   8   LDX $33           ; Read the armor-loss latch.
83:B9D1   8   8   BEQ $83:B9D6      ; A zero latch indexes the first eleven bytes unchanged.
83:B9D3   8   8   CLC               ; Clear carry left by the request comparison.
83:B9D4   8   8   ADC #$0B          ; Move the request index forward eleven bytes for the exposed variant.
83:B9D6   8   8   TAX
83:B9D7   8   8   LDA $C95D,X       ; With DB $86, fetch one selector from $C95D + X. The following table starts at $C970.
83:B9DA   8   8   LDX #$62
83:B9DC   8   8   STX $16           ; Set assembly $62 before the shared directory lookup.
83:B9DE   8   8   JSL $848F07       ; Load the first record for the selected script, including its duration and flags.
83:B9E2   8   8   LDA #$01
83:B9E4   8   8   TSB $11           ; Set attribute bit 0 without changing facing.
83:B9E6   8   8   STZ $18           ; Clear the body mode byte.
83:B9E8   8   8   PLP               ; Restore incoming flags and widths.
```

### 83:B9E9

Return through the caller's near return address.

```asm
; Source    M   X   Instruction       Interpretation
83:B9E9   8   8   RTS               ; For an action that jumped here, RTS returns to its own dispatcher.
```

### 83:B9EA

Choose ball assembly $63 and script zero irrespective of armor loss.

```asm
; Source    M   X   Instruction       Interpretation
83:B9EA   8   8   LDX #$63
83:B9EC   8   8   STX $16           ; Replace the assembly byte.
83:B9EE   8   8   LDA #$00          ; Pass final selector zero directly.
83:B9F0   8   8   JSL $848F07       ; Initialize the ball script through the common loader.
83:B9F4   8   8   LDA #$01
83:B9F6   8   8   TRB $11           ; Clear attribute bit 0.
83:B9F8   8   8   LDA #$40
83:B9FA   8   8   STA $18           ; Set +$18 to $40.
83:B9FC   8   8   PLP               ; Restore the saved status.
```

### 83:B9FD

Complete the ball request.

```asm
; Source    M   X   Instruction       Interpretation
83:B9FD   8   8   RTS               ; Near return, shown for a byte-width combat caller.
```

### 84:8F07

Resolve the two boss directories. The shared loader temporarily replaces DB and widens both registers.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB               ; Save the caller's data bank.
84:8F09   8   8   REP #$30          ; Widen A, X and Y for pointer arithmetic.
84:8F0B  16  16   STA $000E         ; Save the accumulator word. Only its low selector byte is used later.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Discard adjacent +$17 while reading the assembly byte.
84:8F13  16  16   STA $000C         ; Retain one copy of the assembly number.
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Add the original number to its double for the three-byte stride.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read the directory base word at index $0126 or $0129 for assemblies $62 and $63.
84:8F20  16  16   STA $14           ; Temporarily use the actor cursor as the directory base.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Fetch the third byte of the same long entry. Both entries supply bank $AF.
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Install this bank for indirect reads.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF        ; Mask the saved selector to eight bits.
84:8F32  16  16   ASL A             ; Double the selector. The masked input ensures carry is clear for the following ADC.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read the directory-relative word through DB and the actor's +$14 pointer.
84:8F36  16  16   ADC $14           ; Add the directory base, not the address of the indexed word. The next shared store installs this script cursor.
```

### 83:B1FC

Dispatch five entrance steps through byte offsets in program bank $83.

```asm
; Source    M   X   Instruction       Interpretation
83:B1FC   8   8   LDX $02           ; Read the existing even entrance offset using X8.
83:B1FE   8   8   JSR ($B205,X)     ; Call the selected entrance handler.
83:B201   8   8   JML $8280B4       ; Tail jump to shared finishing work after the handler returns.
```

### 83:B20F

Switch from the ball to the opening body script on first floor contact.

```asm
; Source    M   X   Instruction       Interpretation
83:B20F   8   8   JSL $848EEA       ; Advance the ball script before moving.
83:B213   8   8   JSL $8281E8       ; Integrate the fall.
83:B217   8   8   JSL $8491BE       ; Resolve terrain contact.
83:B21B   8   8   LDA $2B
83:B21D   8   8   AND #$04
83:B21F   8   8   BEQ $83:B23C      ; Without floor bit $04 leave the current script selected.
83:B221   8   8   LDA #$02
83:B223   8   8   STA $02           ; Queue entrance offset $02.
83:B225   8   8   LDA #$04
83:B227   8   8   JSR $B9C8         ; Request $04 maps to armored selector $0A, starting at $AF:CD63.
83:B22A   8   8   REP #$20
83:B22C  16   8   LDA #$C94F
83:B22F  16   8   STA $20           ; Install upright bounds alongside the script change.
83:B231  16   8   LDA $1C
83:B233  16   8   EOR #$FFFF
83:B236  16   8   INC A             ; Finish negating the stored falling speed.
83:B237  16   8   LSR A             ; Halve the resulting upward magnitude.
83:B238  16   8   STA $1C           ; Store rebound speed for the next motion update.
83:B23A  16   8   SEP #$20
83:B23C   8   8   RTS
```

### 83:B23D

During rebound, a one-shot latch permits direct selector $02 only on a descending update.

```asm
; Source    M   X   Instruction       Interpretation
83:B23D   8   8   LDA $03
83:B23F   8   8   BNE $83:B255      ; When the direct script is already installed, skip animation advance and go straight to motion.
83:B241   8   8   JSL $848EEA       ; Advance only while +$03 remains zero.
83:B245   8   8   LDA $0F
83:B247   8   8   BPL $83:B255      ; Require sign bit 7 of the current control byte, first set after 52 advances of selector $0A.
83:B249   8   8   LDA $1D
83:B24B   8   8   BPL $83:B255      ; Also require a negative velocity high byte before this update's integration.
83:B24D   8   8   LDA #$02
83:B24F   8   8   JSL $848F07       ; Call the loader directly for selector $02 at $AF:CCF9 with assembly $62 retained.
83:B253   8   8   INC $03           ; Prevent any further advance here for the rest of this rebound.
83:B255   8   8   JSL $8281E8       ; Integrate motion after the optional switch.
83:B259   8   8   JSL $8491BE       ; Probe terrain again.
83:B25D   8   8   LDA $2B
83:B25F   8   8   AND #$04
83:B261   8   8   BEQ $83:B276      ; Continue the rebound if the floor bit is clear.
83:B263   8   8   LDA #$08
83:B265   8   8   JSL $84A333       ; Issue the shared effect request before changing animation.
83:B269   8   8   LDA #$05
83:B26B   8   8   JSR $B9C8         ; Request $05 maps to armored landing selector $0B. This can replace direct selector $02 in the same update.
83:B26E   8   8   LDA #$04
83:B270   8   8   STA $02           ; Enter offset $04 for the landing marker.
83:B272   8   8   STZ $03           ; Reset the rebound latch.
83:B274   8   8   STZ $2F           ; Clear the associated movement flag.
83:B276   8   8   RTS
```

### 83:B277

Enter the health-fill sequence by direct selector rather than through the armor map.

```asm
; Source    M   X   Instruction       Interpretation
83:B277   8   8   JSL $848EEA       ; Advance the landing script.
83:B27B   8   8   LDA $0F
83:B27D   8   8   BPL $83:B293      ; Require the sign marker reached after 25 advances of armored selector $0B.
83:B27F   8   8   LDA #$06
83:B281   8   8   STA $02           ; Select entrance offset $06.
83:B283   8   8   STZ $27           ; Start the health byte at zero.
83:B285   8   8   REP #$20
83:B287  16   8   TDC
83:B288  16   8   STA $1F0E         ; Store this actor's direct-page address in shared RAM.
83:B28B  16   8   SEP #$20
83:B28D   8   8   LDA #$15
83:B28F   8   8   JSL $848F07       ; Direct selector $15, decimal 21, starts at $AF:CDFD using the existing body assembly.
83:B293   8   8   RTS
```

### 83:B294

The fill handler tests the marker before any animation advance.

```asm
; Source    M   X   Instruction       Interpretation
83:B294   8   8   LDA $0F
83:B296   8   8   BMI $83:B29D      ; A sign marker present at entry bypasses the advance and reaches the health-tick gate.
83:B298   8   8   JSL $848EEA       ; Advance and return. If this call reaches the marker at age 60, the health gate is considered on the following update.
83:B29C   8   8   RTS
```

### 83:B29D

Check gameplay parity at the start of actual filling.

```asm
; Source    M   X   Instruction       Interpretation
83:B29D   8   8   LDA $0B9C         ; Read the gameplay counter.
83:B2A0   8   8   AND #$01
83:B2A2   8   8   BEQ $83:B2C5      ; Even parity returns without a fill increment.
```

### 83:B2B2

Request idle when the low seven HP bits reach 32.

```asm
; Source    M   X   Instruction       Interpretation
83:B2B2   8   8   AND #$7F
83:B2B4   8   8   CMP #$20
83:B2B6   8   8   BCC $83:B2C5      ; Remain in fill until the threshold is reached.
83:B2B8   8   8   LDA #$08
83:B2BA   8   8   STA $02           ; Set entrance offset $08 for the release delay.
83:B2BC   8   8   LDA #$0A
83:B2BE   8   8   STA $34           ; Set the delay to ten ticks.
83:B2C0   8   8   LDA #$00
83:B2C2   8   8   JSR $B9C8         ; Request $00 maps to selector $07 with armor intact.
83:B2C5   8   8   RTS
```

### 83:B3F9

Curl startup selects different scripts with identical first sign-marker ages.

```asm
; Source    M   X   Instruction       Interpretation
83:B3F9   8   8   LDA #$03
83:B3FB   8   8   JSR $B9C8         ; Request $03 selects $09 armored or $02 exposed. Each first sets its sign marker after 42 advances.
83:B3FE   8   8   LDA #$02
83:B400   8   8   STA $03           ; Queue movement substate $02.
83:B402   8   8   JSL $84AC9B       ; Face the player.
83:B406   8   8   REP #$20
83:B408  16   8   LDA #$0506
83:B40B  16   8   STA $1C           ; Set upward speed $0506.
83:B40D  16   8   STZ $1A           ; Clear horizontal velocity.
83:B40F  16   8   SEP #$20
83:B411   8   8   LDA #$FF
83:B413   8   8   STA $2F           ; Set the associated movement flag.
83:B415   8   8   RTS
```

### 83:B42E

Combat caller for the ball-only request.

```asm
; Source    M   X   Instruction       Interpretation
83:B42E   8   8   LDA #$0B          ; Load the special request before any armor lookup.
83:B430   8   8   JSR $B9C8         ; Near call selects assembly $63 even when +$33 is nonzero.
```

### 83:B9FE

Opening switches to a body script before the next movement handler replaces the bounds.

```asm
; Source    M   X   Instruction       Interpretation
83:B9FE   8   8   REP #$20
83:BA00  16   8   LDA #$0100
83:BA03  16   8   LDX $1B           ; The high byte of previous horizontal velocity controls the sign of the new speed.
83:BA05  16   8   BPL $83:BA0A      ; Nonnegative retains +$0100.
83:BA07  16   8   LDA #$FF00
83:BA0A  16   8   STA $1A           ; Store the signed launch speed.
83:BA0C  16   8   LDA #$0506
83:BA0F  16   8   STA $1C           ; Write upward speed $0506.
83:BA11  16   8   SEP #$20
83:BA13   8   8   LDA #$0C
83:BA15   8   8   STA $03           ; Select opening offset $0C.
83:BA17   8   8   LDA #$80
83:BA19   8   8   TRB $37           ; Clear protection bit 7.
83:BA1B   8   8   LDA #$04
83:BA1D   8   8   JMP $B9C8         ; Tail-call request $04. It selects $0A or $03 depending on armor. Both first reach their sign marker after 52 advances.
```

### 83:B5A9

The opening handler installs the new bounds before movement and script advancement.

```asm
; Source    M   X   Instruction       Interpretation
83:B5A9   8   8   REP #$20
83:B5AB  16   8   LDA #$C94F
83:B5AE  16   8   STA $20           ; Install upright bounds $C94F after the previous request has switched the assembly.
83:B5B0  16   8   SEP #$20
83:B5B2   8   8   JSL $8281E8       ; Integrate the opening motion.
83:B5B6   8   8   JSL $848EEA       ; Advance its body script.
83:B5BA   8   8   JSL $8491BE       ; Resolve the landing contacts.
```

### 83:B5D0

Request a landing script only when the floor bit is present.

```asm
; Source    M   X   Instruction       Interpretation
83:B5D0   8   8   LDA $2B
83:B5D2   8   8   AND #$04
83:B5D4   8   8   BEQ $83:B5E1      ; Return without switching on no floor.
83:B5D6   8   8   LDA #$0E
83:B5D8   8   8   STA $03           ; Queue landing substate $0E.
83:B5DA   8   8   STZ $2B           ; Clear the consumed contact byte.
83:B5DC   8   8   LDA #$05
83:B5DE   8   8   JSR $B9C8         ; Request $05 selects $0B at $AF:CD71 with armor, or $04 at $AF:CD1B after armor loss.
83:B5E1   8   8   RTS
```

### 83:B5E2

Landing waits for the script sign marker.

```asm
; Source    M   X   Instruction       Interpretation
83:B5E2   8   8   JSL $8491BE       ; Probe terrain before advancing.
83:B5E6   8   8   JSL $848EEA       ; Advance the selected script.
83:B5EA   8   8   LDA $0F
83:B5EC   8   8   BPL $83:B5F4      ; Continue until the marker. The two paths need 25 and 29 advances respectively.
83:B5EE   8   8   LDA #$04
83:B5F0   8   8   STA $02           ; Select waiting action $04.
83:B5F2   8   8   STZ $03           ; Reset the action substate.
83:B5F4   8   8   RTS
```

### 83:B600

Waiting initialization always requests idle.

```asm
; Source    M   X   Instruction       Interpretation
83:B600   8   8   LDA #$02
83:B602   8   8   STA $03           ; Select active waiting.
83:B604   8   8   LDA #$1E
83:B606   8   8   STA $34           ; Load a 30-update wait.
83:B608   8   8   LDA #$00
83:B60A   8   8   JSR $B9C8         ; Request $00 again even if the preceding action already requested idle.
83:B60D   8   8   RTS
```

### 83:B623

Guard entry tail-call with armor intact.

```asm
; Source    M   X   Instruction       Interpretation
83:B623   8   8   LDA #$09
83:B625   8   8   JMP $B9C8         ; Request $09 maps to selector $0F at $AF:CDDF. The guard handler owns the wait duration.
```

### 83:B6A8

Initialize a volley using the immediately adjacent count and animation maps.

```asm
; Source    M   X   Instruction       Interpretation
83:B6A8   8   8   LDA #$02
83:B6AA   8   8   STA $03           ; Select the active volley substate.
83:B6AC   8   8   JSL $849086       ; Get a random sample.
83:B6B0   8   8   AND #$0F          ; Keep four bits for a 16-entry count table.
83:B6B2   8   8   TAX
83:B6B3   8   8   LDA $C970,X       ; Read the count from $86:C970, following the 19-byte request map.
83:B6B6   8   8   STA $36           ; Store the requests still available.
83:B6B8   8   8   LDA #$06
83:B6BA   8   8   JSR $B9C8         ; Request $06 selects $0C with armor or $05 without armor.
83:B6BD   8   8   RTS
```

### 83:B6BE

A fresh pose latch and a control byte jointly determine volley events.

```asm
; Source    M   X   Instruction       Interpretation
83:B6BE   8   8   JSL $848EEA       ; Advance the selected volley script.
83:B6C2   8   8   LDA $17
83:B6C4   8   8   BPL $83:B741      ; If bit 7 of +$17 is clear, skip event consumption.
83:B6C6   8   8   AND #$7F
83:B6C8   8   8   STA $17           ; Clear that bit while retaining the pose index.
83:B6CA   8   8   LDA $0F
83:B6CC   8   8   BMI $83:B733      ; A negative +$0F routes to turning at age 28 for either script.
83:B6CE   8   8   BEQ $83:B741      ; A zero event routes to the guard scan.
83:B6D0   8   8   DEC $36           ; Positive event $01 at age 24 consumes a request before allocation. Both scripts loop to their first record after 40 advances.
```

### 83:B77A

Resume an interrupted volley.

```asm
; Source    M   X   Instruction       Interpretation
83:B77A   8   8   LDA #$02
83:B77C   8   8   STA $03           ; Resume substate $02.
83:B77E   8   8   LDA #$06
83:B780   8   8   JSR $B9C8         ; Request $06 again without sampling a fresh count.
83:B783   8   8   RTS
```

### 83:B793

Counter setup call site.

```asm
; Source    M   X   Instruction       Interpretation
83:B793   8   8   LDA #$0A
83:B795   8   8   JSR $B9C8         ; Request $0A maps to selector $0E at $AF:CD95. Its sign marker occurs after 108 script advances.
```

### 83:B76F

An exhausted guarded volley requests idle before returning to wait initialization.

```asm
; Source    M   X   Instruction       Interpretation
83:B76F   8   8   LDA #$04
83:B771   8   8   STA $02           ; Select waiting action $04.
83:B773   8   8   STZ $03           ; Return through waiting offset zero on the next update.
83:B775   8   8   LDA #$00
83:B777   8   8   JMP $B9C8         ; Tail jump to request $00. The next wait initialization at $83:B600 repeats that request.
```

### 83:B839

Request the ordinary hit reaction.

```asm
; Source    M   X   Instruction       Interpretation
83:B839   8   8   LDA #$07
83:B83B   8   8   JSR $B9C8         ; Request $07 maps to selector $16 while armored or $06 while exposed.
83:B83E   8   8   LDA #$04
83:B840   8   8   STA $03           ; Enter the ordinary reaction fall.
83:B842   8   8   LDA #$14
83:B844   8   8   STA $3A           ; Initialize its timer to 20.
83:B846   8   8   BRA $83:B855      ; Join the shared launch setup.
```

### 83:B848

The special reaction starts with armored request $08.

```asm
; Source    M   X   Instruction       Interpretation
83:B848   8   8   LDA #$08
83:B84A   8   8   JSR $B9C8         ; Request $08 maps to selector $0D while armor is present.
83:B84D   8   8   LDA #$08
83:B84F   8   8   STA $03           ; Queue the special reaction's next substate at offset $08.
83:B851   8   8   LDA #$5A
83:B853   8   8   STA $3A           ; Initialize the 90-tick hold counter.
83:B855   8   8   LDA $11
83:B857   8   8   ASL A
83:B858   8   8   ASL A             ; Move the direction bit into carry.
83:B859   8   8   REP #$20
83:B85B  16   8   LDA #$0100
83:B85E  16   8   BCC $83:B863      ; Keep positive horizontal launch if carry is clear.
83:B860  16   8   LDA #$FF00
83:B863  16   8   STA $1A           ; Store the selected signed horizontal velocity.
83:B865  16   8   LDA #$0100
83:B868  16   8   STA $1C           ; Set vertical speed $0100.
83:B86A  16   8   LDA #$C94F
83:B86D  16   8   STA $20           ; Use the upright bounds.
83:B86F  16   8   SEP #$20
83:B871   8   8   LDA #$FF
83:B873   8   8   STA $2F           ; Set the movement flag.
83:B875   8   8   STZ $37           ; Clear protection flags for the reaction.
83:B877   8   8   RTS
```

### 83:B897

Returning from a hit with shots left restarts the volley script.

```asm
; Source    M   X   Instruction       Interpretation
83:B897   8   8   JSL $82823E       ; Update horizontal motion.
83:B89B   8   8   JSL $848EEA       ; Advance the hurt animation.
83:B89F   8   8   JSL $8491BE       ; Probe terrain.
83:B8A3   8   8   LDA $3A
83:B8A5   8   8   BNE $83:B8BD      ; Defer script replacement while the timer remains nonzero.
83:B8A7   8   8   LDA $36
83:B8A9   8   8   BEQ $83:B8B6      ; No pending shots takes the wait path.
83:B8AB   8   8   LDA #$02
83:B8AD   8   8   STA $02           ; Select volley action $02.
83:B8AF   8   8   STA $03           ; Enter active volley rather than rerolling the count.
83:B8B1   8   8   LDA #$06
83:B8B3   8   8   JMP $B9C8         ; Tail jump to request $06 with the current armor state.
```

### 83:B8B6

Handle the end of an interrupted volley with no shots left.

```asm
; Source    M   X   Instruction       Interpretation
83:B8B6   8   8   LDA #$04
83:B8B8   8   8   STA $02           ; Set waiting action $04.
83:B8BA   8   8   STZ $03           ; Its initialization will request the idle script.
83:B8BC   8   8   RTS
```

### 83:B8BD

Consume one slide tick.

```asm
; Source    M   X   Instruction       Interpretation
83:B8BD   8   8   DEC $3A           ; Only decrement here when the timer was nonzero at entry.
83:B8BF   8   8   RTS
```

### 83:B8C0

The first exposed idle request follows the armor-loss write immediately.

```asm
; Source    M   X   Instruction       Interpretation
83:B8C0   8   8   JSL $82823E       ; Update horizontal motion.
83:B8C4   8   8   JSL $848EEA       ; Advance the current reaction script.
83:B8C8   8   8   JSL $8491BE       ; Probe terrain.
83:B8CC   8   8   LDA $3A
83:B8CE   8   8   BNE $83:B8E0      ; Keep sliding while the timer was nonzero at entry.
83:B8D0   8   8   JSR $BACA         ; Issue the armor-fragment requests before changing the armor latch.
83:B8D3   8   8   INC $33           ; Increment +$33 first, switching the selector lookup to its exposed region.
83:B8D5   8   8   LDA #$04
83:B8D7   8   8   STA $02           ; Select waiting action $04.
83:B8D9   8   8   STZ $03           ; Reset the substate.
83:B8DB   8   8   LDA #$00
83:B8DD   8   8   JMP $B9C8         ; Tail jump with request $00. The exposed index is $0B, selecting script $00 rather than armored $07.
```

### 83:B8E0

Consume one shock-slide tick.

```asm
; Source    M   X   Instruction       Interpretation
83:B8E0   8   8   DEC $3A           ; A decrement to zero still returns here before the next update checks expiration.
83:B8E2   8   8   RTS
```

### 83:B93B

A newly initialized radial projectile uses assembly $63 directly. Its own direct page is active here.

```asm
; Source    M   X   Instruction       Interpretation
83:B93B   8   8   LDA $01
83:B93D   8   8   BNE $83:B9AD      ; An existing shot goes directly to the common advance.
83:B93F   8   8   INC $01           ; Mark initialization complete.
83:B941   8   8   LDA #$01
83:B943   8   8   STA $28           ; Set the projectile's response row.
83:B945   8   8   LDA #$40
83:B947   8   8   STA $18           ; Use the same +$18 value as the ball request.
83:B949   8   8   LDA #$28
83:B94B   8   8   TSB $11           ; Set projectile attributes independently of the body selector wrapper.
83:B94D   8   8   LDA #$63
83:B94F   8   8   STA $16           ; Install assembly $63.
83:B951   8   8   LDA #$02
83:B953   8   8   STA $12           ; Set projectile field +$12 to two.
83:B955   8   8   LDA $0B
83:B957   8   8   BEQ $83:B986      ; Variant zero takes the straight-shot branch.
83:B959   8   8   DEC A             ; Convert a radial direction from one-based to zero-based.
83:B95A   8   8   ASL A
83:B95B   8   8   ASL A
83:B95C   8   8   ASL A
83:B95D   8   8   ASL A
83:B95E   8   8   TAX               ; Four shifts select a $10-byte direction stride in X8.
83:B95F   8   8   REP #$20
83:B961  16   8   LDA $EE37,X       ; Read the first signed direction component.
83:B964  16   8   ASL A
83:B965  16   8   ASL A
83:B966  16   8   STA $1A           ; Store the first component multiplied by four.
83:B968  16   8   LDA $EE39,X       ; Read the second component two bytes later.
83:B96B  16   8   ASL A
83:B96C  16   8   ASL A
83:B96D  16   8   STA $1C           ; Store its scaled value.
83:B96F  16   8   LDA #$C959
83:B972  16   8   STA $20           ; Use the shot bounds pointer.
83:B974  16   8   SEP #$20
83:B976   8   8   LDA #$06
83:B978   8   8   STA $26           ; Set radial contact damage to six.
83:B97A   8   8   LDA #$01
83:B97C   8   8   STA $27           ; Set one HP.
83:B97E   8   8   LDA #$03
83:B980   8   8   JSL $848F07       ; Direct selector $03 resolves through $AF:CE13 to $AF:CE48.
83:B984   8   8   BRA $83:B9AD      ; Join common advancement on this same update.
```

### 83:B986

A straight projectile initializes selector $02 and immediately advances, as the radial path does.

```asm
; Source    M   X   Instruction       Interpretation
83:B986   8   8   LDA #$04
83:B988   8   8   STA $26           ; Set straight contact damage to four.
83:B98A   8   8   LDA #$01
83:B98C   8   8   STA $27           ; Set one HP.
83:B98E   8   8   LDA $11
83:B990   8   8   ASL A
83:B991   8   8   ASL A             ; Copy facing bit 6 into carry.
83:B992   8   8   REP #$20
83:B994  16   8   LDA #$0300
83:B997  16   8   BCS $83:B99C      ; Facing set keeps positive $0300, otherwise use $FD00.
83:B999  16   8   LDA #$FD00
83:B99C  16   8   STA $1A           ; Install horizontal velocity.
83:B99E  16   8   STZ $1C           ; Zero vertical velocity.
83:B9A0  16   8   LDA #$C959
83:B9A3  16   8   STA $20           ; Use shot bounds $C959.
83:B9A5  16   8   SEP #$20
83:B9A7   8   8   LDA #$02
83:B9A9   8   8   JSL $848F07       ; Direct selector $02 resolves to $AF:CE3D.
83:B9AD   8   8   JSL $848EEA       ; Both new shots reach this advance. Their first duration is two, so the first update leaves one tick.
83:B9B1   8   8   JSL $82820A       ; Integrate motion after animation advance.
83:B9B5   8   8   JSL $849B03       ; Check contact after motion.
83:B9B9   8   8   BNE $83:B9C4      ; Retire a shot on a nonzero contact result.
83:B9BB   8   8   JSL $8280B4       ; Run the shared visibility pass.
83:B9BF   8   8   LDA $0E
83:B9C1   8   8   BEQ $83:B9C4      ; Retire if the returned actor field is zero.
83:B9C3   8   8   RTL
```

### 83:B9C4

End the shot path before the adjacent body request helper.

```asm
; Source    M   X   Instruction       Interpretation
83:B9C4   8   8   JML $8283A3       ; Tail-transfer to projectile retirement. There is no fallthrough into $83:B9C8.
```

## Sources

- `docs/bosses/review/X1-ArmoredArmadillo.md`
- `docs/bosses/review/armored-armadillo/README.md`
- `MegaEDXCore/Research/mmx1-armored-armadillo.json`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/ArmadilloShot.cs`
- `XSharp.Bosses.X1/ArmadilloAtlas.cs`
- `XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs`
- `XSharp.Tests/X1ArmadilloAtlasTests.cs`
- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-boss-door.md`
- `tools/parity/test_x1_armadillo_requests.py`

## Open questions

- The 19-byte request map contains only eight exposed entries. There is no bounds check. Do not infer exposed mappings for requests $08 through $0A. Shock is selected with armor intact, guard acquisition tests armor and the guarded counter requires a prior reflection.
- The original rebound handler stops advancing the script once +$03 is nonzero. Armadillo.cs can still call animation.Advance while the previous state is Rebound. How long selector $02 can remain active before landing, and whether any visible divergence occurs, require a live trace.
- A second request for idle script $07 reloads the entry at $AF:CD3C and resets its countdown to 20, even when eight visits remained. The host usually restarts only on selector, mode or exit from Delay. Compare a repeated idle request under the same conditions in a running scene. The direct request controls cover all 19 entries and both ball paths, including an explicit nonzero armor flag and both status widths. They do not prove reachability from each combat phase.
- Only the directory lookup portion of the shared loader is included here to associate its indexed loads with these two verified long pointers. Script progression uses the existing X1 shared animation review. This is not a transfer or display-timing analysis.
