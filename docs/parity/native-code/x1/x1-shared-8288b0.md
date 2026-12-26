# X1 — Crusher drill displacement of the linked carrier

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The two same-bank calls at $82:8781 and $82:87BC move the Crusher carrier by the current head displacement before the head resolves terrain. They select the helper with bit 7 of head +$2F. The helper subtracts a 24-bit operand whose top byte is always $FF. This agrees with a signed upward velocity for a falling head. In step $04 a negative timer skips the decrement. In step $06 the same transfer still falls through to the decrement. A solid landing can clear this shared timer and the next zero-to-$FF decrement alone does not set the long-flight latch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Crusher head direct page | +$02 | 1 | Phase byte. Attached drilling uses offset four in the $8653 table. | `82:85DB`, `82:9833`, `82:876E` |
| Crusher head direct page | +$03 | 1 | Even offset into $8722. Steps four and six are the only direct callers of this transfer. | `82:871D`, `82:874F`, `82:879E`, `82:87EB`, `82:87F0`, `82:8837` |
| Crusher head direct page | +$07 | 3 | Fraction at +$07 followed by integer Y. The head receives general signed integration before either call. Terrain can then correct the integer word. | `82:8223`, `82:8227`, `82:823A`, `84:96CA` |
| Crusher head direct page | +$0B | 1 | First the 30-visit windup, then the 16-visit landing window and finally the 30-visit retraction wait. | `82:8740`, `82:8749`, `82:87A8`, `82:87B0`, `82:87F4`, `82:8806` |
| Crusher head direct page | +$0C | 2 | Back-link copied from the carrier D. Both pull callers reuse this low WRAM address in wide X. A 16-bit index is essential. | `82:96E2`, `82:88B8`, `82:87FC`, `82:8818`, `82:8828` |
| Crusher head direct page | +$10 | 1 | Flight count. Incremented only when a predecrement produces zero. A negative timer alone cannot trigger the later body signal. | `82:8757`, `82:878C`, `82:87C5`, `82:87F6` |
| Crusher head direct page | +$1C | 2 | Signed upward velocity in units of 1/256 pixel. The transfer always fills the extension byte with $FF. During unimpeded flight from rest, the 24th movement reaches 75 pixels cumulative and the timer resets speed. The next movement gives $FFC0 and a first pull of one quarter pixel if terrain left the gate negative. | `82:873A`, `82:8183`, `82:8225`, `82:88BE`, `82:878E`, `82:87C7` |
| Crusher head direct page | +$1E | 1 | Vertical acceleration $40, subtracted from upward velocity once per moving visit. | `82:85C9`, `82:8178` |
| Crusher head direct page | +$2B | 1 | Contact flags. Bit two is refreshed by terrain after motion and tested by both steps. | `84:91D3`, `84:960B`, `82:8796`, `82:87CF` |
| Crusher head direct page | +$2C | 1 | Repeated-contact count for step six. Counts one and two use different random thresholds. Three stops without another sample. | `82:8755`, `82:87D5`, `82:87D8`, `82:87DA` |
| Crusher head direct page | +$2F | 1 | Countdown and terrain airborne byte. Negative enables pulling. Zero permits extended floor probes and wraps to $FF on an ordinary decrement. | `82:8753`, `82:877D`, `82:8786`, `82:87B8`, `82:87BF`, `84:924F`, `84:96CE` |
| Crusher head direct page | +$31 | 14 | Seven small-record addresses at two-byte intervals. Each receives a recursively rounded midpoint. Head +$37 indexes the middle link, unlike the signal at carrier +$37. | `82:890C`, `82:892B`, `82:8935`, `82:897C`, `82:89A1` |
| Linked carrier direct page | +$07 | 3 | Unsigned 16.8 body Y. With binary arithmetic the update is (Y + 65536 - unsigned head velocity) modulo 16777216 in subpixels. For velocity $FFC0, $010000 becomes $010040 with a low-word borrow and $01FFE0 becomes $020020 without one. Final carry is set only on wrap past $FFFFFF. | `82:88BA`, `82:88C0`, `82:88C5`, `82:88CB`, `82:8931` |
| Linked carrier direct page | +$1C | 2 | Independent body upward velocity set by recovery and ascent. The linked displacement helper reads head velocity and does not change this field. | `82:98D2`, `82:98DD`, `82:98E1`, `82:81BD` |
| Linked carrier direct page | +$34 | 2 | Head record pointer saved at creation and used to put both actors into drill phase four. | `82:96DD`, `82:982F` |
| Linked carrier direct page | +$37 | 2 | Word used for shake then cleared. Subsequent landing, wait and ascent requests use the low byte. The retracting head decrements the full word on crossing. | `82:983C`, `82:98B6`, `82:9877`, `82:9879`, `82:87FE`, `82:98C1`, `82:881C`, `82:8831` |
| Absolute WRAM scratch | $0000 | 2 | Forced to $FFFF. After the width change only the low $FF byte is used as the extension of the subtrahend. Scratch is not restored. | `82:88B2`, `82:88B5`, `82:88C8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:8782` | `B0 88` | `82` | `82:88B0` | `82:8781` | Step $04 negative timer. The little-endian operand at $82:8782 is a word in program bank $82. |
| `82:87BD` | `B0 88` | `82` | `82:88B0` | `82:87BC` | Step $06 negative timer. The operand at $82:87BD resolves in the same bank. |
| `82:877A` | `74 81 82` | encoded | `82:8174` | `82:8779` | Step four head motion. |
| `82:87B5` | `74 81 82` | encoded | `82:8174` | `82:87B4` | Step six head motion. |
| `82:8793` | `BE 91 84` | encoded | `84:91BE` | `82:8792` | First-step contact refresh. |
| `82:87CC` | `BE 91 84` | encoded | `84:91BE` | `82:87CB` | Second-step contact refresh. |
| `82:87AB` | `B2 89` | `82` | `82:89B2` | `82:87AA` | Probe materials after the first impact. |
| `82:87AE` | `29 89` | `82` | `82:8929` | `82:87AD` | First-step interpolation. |
| `82:8804` | `29 89` | `82` | `82:8929` | `82:8803` | Second-step or terminal interpolation. |
| `82:87DF` | `86 90 84` | encoded | `84:9086` | `82:87DE` | Sample the low nibble for a possible repeat. |
| `80:F911` | `12 FA` | `80` | `80:FA12` | `80:D55A` | Body ID $0F at $F8F3 plus $1E. |
| `80:FA13` | `82 96 82` | encoded | `82:9682` | `80:FA12` | Carrier controller. |
| `82:9690` | `96 96` | `82` | `82:9696` | `82:9684` | Byte offset $00. Body construction. |
| `82:9692` | `09 97` | `82` | `82:9709` | `82:9684` | Byte offset $02. Body update. |
| `82:9694` | `30 99` | `82` | `82:9930` | `82:9684` | Byte offset $04. Body release. |
| `82:96D2` | `58 83 82` | encoded | `82:8358` | `82:96D1` | Allocate the linked head. |
| `80:F7A5` | `21 F8` | `80` | `80:F821` | `80:D4FD` | Hostile ID $09 at $F793 plus $12. |
| `80:F822` | `9B 85 82` | encoded | `82:859B` | `80:F821` | Crusher head. |
| `82:85A7` | `AD 85` | `82` | `82:85AD` | `82:85A1` | Byte offset $00. Initialize. |
| `82:85A9` | `DB 85` | `82` | `82:85DB` | `82:85A1` | Byte offset $02. Update. |
| `82:85AB` | `A9 88` | `82` | `82:88A9` | `82:85A1` | Byte offset $04. Release head and links. |
| `82:8653` | `5D 86` | `82` | `82:865D` | `82:85DD` | Byte offset $00. Initial attached phase. |
| `82:8655` | `6A 86` | `82` | `82:866A` | `82:85DD` | Byte offset $02. Preparation. |
| `82:8657` | `1D 87` | `82` | `82:871D` | `82:85DD` | Byte offset $04. Attached drill. |
| `82:8659` | `7B 86` | `82` | `82:867B` | `82:85DD` | Byte offset $06. Termination. |
| `82:865B` | `86 86` | `82` | `82:8686` | `82:85DD` | Byte offset $08. Detached head path. |
| `82:8722` | `32 87` | `82` | `82:8732` | `82:871F` | Byte offset $00. Arm. |
| `82:8724` | `49 87` | `82` | `82:8749` | `82:871F` | Byte offset $02. Wait and allocate. |
| `82:8726` | `79 87` | `82` | `82:8779` | `82:871F` | Byte offset $04. Initial descent. |
| `82:8728` | `B0 87` | `82` | `82:87B0` | `82:871F` | Byte offset $06. Landing window. |
| `82:872A` | `06 88` | `82` | `82:8806` | `82:871F` | Byte offset $08. Retraction delay. |
| `82:872C` | `22 88` | `82` | `82:8822` | `82:871F` | Byte offset $0A. Retract. |
| `82:872E` | `41 88` | `82` | `82:8841` | `82:871F` | Byte offset $0C. Stay above the carrier. |
| `82:8730` | `4E 88` | `82` | `82:884E` | `82:871F` | Byte offset $0E. Break the extended chain. |
| `82:8762` | `D1 88` | `82` | `82:88D1` | `82:8761` | Create the chain from bottom to top. |
| `82:88D5` | `D3 82 82` | encoded | `82:82D3` | `82:88D4` | Small actor search. |
| `84:9684` | `B5 96` | `84` | `84:96B5` | `84:9600` | Material $34 reaches the solid response. |
| `84:9686` | `B5 96` | `84` | `84:96B5` | `84:9600` | Material $35 reaches the solid response. |
| `84:9688` | `B5 96` | `84` | `84:96B5` | `84:9600` | Material $36 reaches the solid response. |
| `84:9692` | `B5 96` | `84` | `84:96B5` | `84:9600` | Material $3B reaches the solid response. |
| `84:91D9` | `ED 91` | `84` | `84:91ED` | `84:91D8` | Vertical choice after horizontal contact. |
| `84:9273` | `C4 95` | `84` | `84:95C4` | `84:9272` | First floor probe. |
| `82:9768` | `47 98` | `82` | `82:9847` | `82:9723` | Body phase four in the $9764 directory. |
| `82:984C` | `58 98` | `82` | `82:9858` | `82:9849` | Byte offset $00. Save launch height. |
| `82:984E` | `6F 98` | `82` | `82:986F` | `82:9849` | Byte offset $02. Shake and clear the signal. |
| `82:9850` | `C1 98` | `82` | `82:98C1` | `82:9849` | Byte offset $04. Read signal low byte. |
| `82:9852` | `E8 98` | `82` | `82:98E8` | `82:9849` | Byte offset $06. Rise to launch height. |
| `82:9854` | `FF 98` | `82` | `82:98FF` | `82:9849` | Byte offset $08. Wait for reattachment. |
| `82:9856` | `0C 99` | `82` | `82:990C` | `82:9849` | Byte offset $0A. Negative signal recovery. |
| `82:990D` | `B2 81 82` | encoded | `82:81B2` | `82:990C` | Body recovery acceleration has the opposite vertical sign from head descent. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:88B0

Carrier update. Enter in bank $82 with D at the head and byte A and indexes. No stack arguments or result flag are required.

```asm
; Source    M   X   Instruction       Interpretation
82:88B0   8   8   REP #$30          ; Force word A, X and Y. D and DB stay unchanged.
82:88B2  16  16   STZ $0000         ; Clear absolute scratch $0000 and $0001, leaving the head status word untouched.
82:88B5  16  16   DEC $0000         ; Decrement the word to $FFFF. Its low byte supplies a fixed $FF extension.
82:88B8  16  16   LDX $0C           ; Fetch the carrier slot address from head +$0C. No live-slot check occurs here.
82:88BA  16  16   LDA $0007,X       ; Take the carrier Y fraction and low integer byte as a word.
82:88BD  16  16   SEC               ; Ignore the incoming carry. Start a subtraction without borrow.
82:88BE  16  16   SBC $1C           ; Subtract the full current head upward velocity. Keep the resulting carry through STA, SEP and LDA.
82:88C0  16  16   STA $0007,X       ; Commit the wrapped low 16 bits of the 16.8 coordinate.
82:88C3  16  16   SEP #$20          ; Narrow only A so X still addresses the complete carrier slot.
82:88C5   8  16   LDA $0009,X       ; Read the old high integer Y byte.
82:88C8   8  16   SBC $0000         ; Subtract $FF and the incoming borrow. A borrow from the first word leaves this byte unchanged. No borrow increments it modulo 256.
82:88CB   8  16   STA $0009,X       ; Write only that high byte. The carrier speed and horizontal position are untouched.
82:88CE   8  16   SEP #$10          ; Force byte indexes. X becomes the low byte of the carrier address and Y retains its low byte.
82:88D0   8   8   RTS               ; Return A equal to the new high byte. N, Z, V and C reflect the last SBC. Neither caller tests them.
```

### 82:8174

Both callers first update the head velocity and move the head itself.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP               ; Save the byte-width status for the shared motion tail.
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Mask vertical acceleration to an unsigned byte.
82:817D  16   8   SBC $1C           ; Compute acceleration minus speed and negate.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Write the updated upward velocity. The head uses $0040 per step.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; The same subtraction updates horizontal speed from +$1F.
82:8193  16   8   BRA $82:820B      ; Branch to position integration with A wide.
```

### 82:820B

Shared integrator updates D. Its vertical sign extension differs from the linked write.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Advance fraction and low integer X.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Sign-extend horizontal speed and propagate carry into the high byte.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the same updated vertical velocity used later for the carrier.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Default the high subtraction operand to zero.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Only a negative speed decrements the scratch byte to $FF here.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Use the computed extension and propagated borrow.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore saved widths and flags.
```

### 82:823D

Return to head or carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The two descent callers resume in byte mode.
```

### 82:8779

Head phase $04, step $04. Motion precedes the pull gate.

```asm
; Source    M   X   Instruction       Interpretation
82:8779   8   8   JSL $828174       ; Apply acceleration and update the head before reading its timer.
82:877D   8   8   LDA $2F           ; Load the byte shared with terrain.
82:877F   8   8   BPL $82:8786      ; Values $00 through $7F run the countdown instead.
82:8781   8   8   JSR $88B0         ; A negative byte copies this movement to the body, including subpixels.
82:8784   8   8   BRA $82:8792      ; Skip the decrement. The next terrain service can still change the byte.
```

### 82:8786

Expiration, contact and first impact.

```asm
; Source    M   X   Instruction       Interpretation
82:8786   8   8   DEC $2F           ; On a starting value of zero DEC wraps to $FF.
82:8788   8   8   BNE $82:8792      ; Only a resulting zero advances the long-flight latch.
82:878A   8   8   DEC $2F           ; Convert the zero result to $FF for the following visit.
82:878C   8   8   INC $10           ; Count completed flight intervals.
82:878E   8   8   STZ $1C           ; Clear both vertical speed bytes after moving. No linked call was made on the expiration update.
82:8790   8   8   STZ $1D
82:8792   8   8   JSL $8491BE       ; Resolve head terrain after either branch.
82:8796   8   8   LDA $2B
82:8798   8   8   BIT #$04
82:879A   8   8   BEQ $82:87AD      ; No floor contact goes directly to the chain calculation.
82:879C   8   8   LDA #$06
82:879E   8   8   STA $03           ; Contact selects step six.
82:87A0   8   8   LDA #$1E
82:87A2   8   8   JSL $84A333       ; Request impact handling with A = $1E.
82:87A6   8   8   LDA #$10
82:87A8   8   8   STA $0B           ; Arm the 16-visit follow-up window.
82:87AA   8   8   JSR $89B2         ; Enter the ground replacement helper.
82:87AD   8   8   JMP $8929         ; The chain reads the resulting head and carrier coordinates.
```

### 82:87B0

Step $06. A separate landing timer bounds the number of subsequent moves.

```asm
; Source    M   X   Instruction       Interpretation
82:87B0   8   8   DEC $0B           ; Predecrement the 16-visit timer.
82:87B2   8   8   BEQ $82:87EE      ; At zero end this cycle without motion. At most 15 advances precede timeout.
82:87B4   8   8   JSL $828174       ; Apply head speed before checking the shared timer.
82:87B8   8   8   LDA $2F
82:87BA   8   8   BPL $82:87BF      ; Nonnegative timer bypasses the transfer only.
82:87BC   8   8   JSR $88B0         ; Apply the same helper as step four.
82:87BF   8   8   DEC $2F           ; Always decrement after movement, including when the helper ran. $FF becomes $FE.
82:87C1   8   8   BNE $82:87CB      ; Skip the expiry block unless the previous value was one.
82:87C3   8   8   DEC $2F           ; Change zero to $FF and increment the flight count.
82:87C5   8   8   INC $10
82:87C7   8   8   STZ $1C           ; Reset both speed bytes.
82:87C9   8   8   STZ $1D
82:87CB   8   8   JSL $8491BE       ; Refresh terrain after the linked movement.
82:87CF   8   8   LDA $2B
82:87D1   8   8   BIT #$04
82:87D3   8   8   BEQ $82:8803      ; In the absence of ground contact update the links.
82:87D5   8   8   LDX $2C
82:87D7   8   8   INX
82:87D8   8   8   STX $2C           ; Count contacts observed specifically in step six.
82:87DA   8   8   CPX #$03
82:87DC   8   8   BCS $82:87EE      ; The third such contact ends the cycle without sampling.
82:87DE   8   8   JSL $849086       ; Obtain one random byte.
82:87E2   8   8   AND #$0F
82:87E4   8   8   CMP $C10A,X       ; Compare its low nibble against six or fourteen at $86:C10B or $86:C10C.
82:87E7   8   8   BCC $82:87EE      ; A strictly smaller nibble ends the cycle.
82:87E9   8   8   LDA #$04
82:87EB   8   8   STA $03           ; Otherwise return to step four. This short return bypasses link interpolation on this visit.
82:87ED   8   8   RTS
```

### 82:87EE

Landing completion and optional carrier signal.

```asm
; Source    M   X   Instruction       Interpretation
82:87EE   8   8   LDA #$08
82:87F0   8   8   STA $03           ; Step eight waits before retracting.
82:87F2   8   8   LDA #$1E
82:87F4   8   8   STA $0B           ; Initialize the wait to 30.
82:87F6   8   8   LDA $10
82:87F8   8   8   BEQ $82:8803      ; A zero flight count skips the signal even if the timer has previously been negative.
82:87FA   8   8   REP #$10
82:87FC   8  16   LDX $0C           ; Address the same carrier as the pull helper.
82:87FE   8  16   DEC $0037,X       ; With byte A, decrement just carrier +$37. A previous zero becomes $FF.
82:8801   8  16   SEP #$10
82:8803   8   8   JMP $8929         ; Update the seven segment heights.
```

### 80:D556

Find the regular Crusher body among family 3 records.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the ID for same-bank word indexing.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Stage 00 has 15 family 3 records with selector $0F, all parameter zero.
```

### 80:FA12

Regular bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA12   8   8   JSL $829682       ; Dispatch with D at the body.
80:FA16   8   8   RTS
```

### 82:9682

Body primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:9682   8   8   LDX $01
82:9684   8   8   JSR ($9690,X)     ; Use the raw byte offset from +$01.
82:9687   8   8   LDA $11
82:9689   8   8   AND #$3F
82:968B   8   8   ORA $33
82:968D   8   8   STA $11           ; Restore orientation bits from +$33.
82:968F   8   8   RTL
```

### 82:9696

Admission and health.

```asm
; Source    M   X   Instruction       Interpretation
82:9696   8   8   JSL $82827D
82:969A   8   8   LDA #$01
82:969C   8   8   STA $28           ; Select response class one.
82:969E   8   8   LDA #$30
82:96A0   8   8   TSB $11
82:96A2   8   8   LDA #$04
82:96A4   8   8   STA $26
82:96A6   8   8   STA $27           ; Set initial HP four.
82:96A8   8   8   JSL $84A1D0       ; Obtain the matching carrier count as a doubled offset.
82:96AC   8   8   CPY #$04
82:96AE   8   8   BCC $82:96B5      ; Proceed for zero or one existing peer.
82:96B0   8   8   JSL $828387       ; Otherwise release this slot.
```

### 82:96B4

Rejected carrier exit.

```asm
; Source    M   X   Instruction       Interpretation
82:96B4   8  16   RTS               ; Return after the release call.
```

### 82:96B5

Choose order and obtain a hostile-pool record for the head.

```asm
; Source    M   X   Instruction       Interpretation
82:96B5   8   8   LDA #$04
82:96B7   8   8   STA $12
82:96B9   8   8   CPY #$02
82:96BB   8   8   BNE $82:96CD      ; Only the single-peer case compares the peer order.
82:96BD   8   8   REP #$10
82:96BF   8  16   LDX $0000
82:96C2   8  16   LDA $0012,X
82:96C5   8  16   CMP #$04
82:96C7   8  16   BCC $82:96CB      ; Keep order four for a lower-order peer.
82:96C9   8  16   STZ $12           ; Otherwise use zero.
82:96CB   8  16   SEP #$10
82:96CD   8   8   LDA #$40
82:96CF   8   8   STA $1E           ; Set body acceleration to $40.
82:96D1   8   8   JSL $828358       ; Allocator returns a word index. This call site does not test failure.
```

### 82:96D5

Install the reciprocal links.

```asm
; Source    M   X   Instruction       Interpretation
82:96D5   8  16   INC $0000,X       ; Increment the indexed status immediately after allocation.
82:96D8   8  16   LDA #$09
82:96DA   8  16   STA $000A,X       ; Use hostile selector nine.
82:96DD   8  16   STX $34           ; Save the full head address at carrier +$34.
82:96DF   8  16   REP #$21
82:96E1  16  16   TDC
82:96E2  16  16   STA $000C,X       ; Head +$0C gets the carrier direct page as a little-endian word.
82:96E5  16  16   LDA $05
82:96E7  16  16   STA $0005,X       ; Copy integer X and Y.
82:96EA  16  16   LDA $08
82:96EC  16  16   STA $0008,X
82:96EF  16  16   LDA $12
82:96F1  16  16   ADC #$0002
82:96F4  16  16   STA $0012,X       ; The head order is two above the carrier order.
```

### 82:8358

Hostile-pool allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; First slot at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; A free status word jumps to the common success exit.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Add $40.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Continue while below $1628.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; On exhaustion A is one and X has reached the exclusive end.
82:8371   8  16   RTL
```

### 82:833B

Shared success exit.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Return Z set, A byte and X wide.
82:833D   8  16   RTL
```

### 80:D4F9

Hostile pool dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Use the head ID to choose the word at $80:F7A5.
```

### 80:F821

Hostile head bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F821   8   8   JSL $82859B       ; Call the head in bank $82.
80:F825   8   8   RTS
```

### 82:859B

D is the independent head record throughout its state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:859B   8   8   LDA #$01
82:859D   8   8   STA $28           ; Temporarily set the response row.
82:859F   8   8   LDX $01
82:85A1   8   8   JSR ($85A7,X)     ; Index the three primary words with +$01.
82:85A4   8   8   STZ $28           ; Clear the row on return.
82:85A6   8   8   RTL
```

### 82:85AD

Initialize head fields used by the drill.

```asm
; Source    M   X   Instruction       Interpretation
82:85AD   8   8   LDA #$02
82:85AF   8   8   STA $01           ; Enter active state.
82:85B1   8   8   LDA #$04
82:85B3   8   8   STA $26
82:85B5   8   8   STA $27
82:85B7   8   8   STA $2F
82:85B9   8   8   STZ $3F           ; Clear chain status.
82:85BB   8   8   STZ $2A
82:85BD   8   8   LDA $7F821E
82:85C1   8   8   STA $18
82:85C3   8   8   STA $2F           ; Overwrite the earlier $2F value. Drill setup later replaces this again.
82:85C5   8   8   STZ $30
82:85C7   8   8   LDA #$40
82:85C9   8   8   STA $1E           ; The gravity term is $40 in 8.8 subpixels.
82:85CB   8   8   STZ $1F           ; No initial horizontal acceleration.
82:85CD   8   8   REP #$10
82:85CF   8  16   LDX #$C0E0
82:85D2   8  16   STX $20           ; Install the collision descriptor at DB:$C0E0.
82:85D4   8  16   SEP #$10
82:85D6   8   8   LDA #$20
82:85D8   8   8   STA $16
82:85DA   8   8   RTS
```

### 82:85DB

Active head phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:85DB   8   8   LDX $02
82:85DD   8   8   JSR ($8653,X)     ; Phase $04 selects the attached drill steps. Other phases also use this directory.
```

### 82:9823

The body writes the drill phase to both actors.

```asm
; Source    M   X   Instruction       Interpretation
82:9823   8   8   LDA $0F
82:9825   8   8   BPL $82:9840      ; Wait for the sign flag from the animation byte.
82:9827   8   8   LDA #$04
82:9829   8   8   STA $02           ; Body phase four, step zero.
82:982B   8   8   STZ $03
82:982D   8   8   REP #$10
82:982F   8  16   LDX $34           ; Use the saved head pointer.
82:9831   8  16   LDA #$04
82:9833   8  16   STA $0002,X       ; Head phase four, step zero.
82:9836   8  16   STZ $0003,X
82:9839   8  16   LDX #$0002
82:983C   8  16   STX $37           ; Seed the shaking displacement word with two.
82:983E   8  16   SEP #$10
82:9840   8   8   JSL $848EEA
82:9844   8   8   JMP $998E         ; Follow body position before release.
```

### 82:871D

Attached step dispatch within head phase four.

```asm
; Source    M   X   Instruction       Interpretation
82:871D   8   8   LDX $03           ; Read the even step offset.
82:871F   8   8   JMP ($8722,X)     ; The two actual pull callers are entries four and six.
```

### 82:8732

Set up a stationary drill.

```asm
; Source    M   X   Instruction       Interpretation
82:8732   8   8   LDA #$02
82:8734   8   8   STA $03           ; Select step two.
82:8736   8   8   STZ $1A           ; Clear both speed words.
82:8738   8   8   STZ $1B
82:873A   8   8   STZ $1C
82:873C   8   8   STZ $1D
82:873E   8   8   LDA #$1E
82:8740   8   8   STA $0B           ; Initialize delay to 30 visits.
82:8742   8   8   LDA #$04
82:8744   8   8   JSL $848F07       ; Initialize sequence four.
82:8748   8   8   RTS
```

### 82:8749

After the delay, arm the 24-step flight counter.

```asm
; Source    M   X   Instruction       Interpretation
82:8749   8   8   DEC $0B
82:874B   8   8   BNE $82:8774      ; Advance the sequence alone until expiration.
82:874D   8   8   LDA #$04
82:874F   8   8   STA $03           ; Select initial descent for the next visit.
82:8751   8   8   LDA #$18
82:8753   8   8   STA $2F           ; Load 24 into +$2F.
82:8755   8   8   STZ $2C           ; Reset repeated-contact count and flight latch.
82:8757   8   8   STZ $10
82:8759   8   8   LDA #$04
82:875B   8   8   JSL $848F07
82:875F   8   8   REP #$10          ; Pass a wide index to the chain constructor.
82:8761   8  16   JSR $88D1         ; Try all seven links. No motion is performed on this update.
```

### 82:8764

Chain admission result.

```asm
; Source    M   X   Instruction       Interpretation
82:8764   8  16   BMI $82:8772      ; A negative result means all seven pointers were installed.
82:8766   8  16   LDX $0C
82:8768   8  16   STZ $0002,X       ; Failure clears body phase and step through the back-link.
82:876B   8  16   STZ $0003,X
82:876E   8  16   STZ $02           ; Reset the same two bytes on the head.
82:8770   8  16   STZ $03
82:8772   8  16   SEP #$10
82:8774   8   8   JSL $848EEA       ; Both outcomes advance the sequence before return.
82:8778   8   8   RTS
```

### 82:88D1

Create links in reverse pointer order and undo partial reservations.

```asm
; Source    M   X   Instruction       Interpretation
82:88D1   8  16   LDY #$000C        ; Y is the byte offset into seven head-local words.
82:88D4   8  16   JSL $8282D3
82:88D8   8  16   BNE $82:8912      ; Branch on exhaustion with Y at the failed offset.
82:88DA   8  16   INC $0000,X
82:88DD   8  16   LDA #$11
82:88DF   8  16   STA $000A,X       ; Assign small actor $11.
82:88E2   8  16   PHY               ; Save the link index while looking up stage attributes.
82:88E3   8  16   LDA #$00
82:88E5   8  16   XBA
82:88E6   8  16   LDA $1F7A
82:88E9   8  16   TAY
82:88EA   8  16   LDA $11
82:88EC   8  16   AND #$40
82:88EE   8  16   ORA $7F831E
82:88F2   8  16   ORA $BAC2,Y
82:88F5   8  16   STA $0011,X       ; Install combined attributes.
82:88F8   8  16   PLY
82:88F9   8  16   LDA $12
82:88FB   8  16   STA $0012,X
82:88FE   8  16   REP #$20
82:8900  16  16   LDA $05
82:8902  16  16   STA $0005,X       ; Copy initial integer X.
82:8905  16  16   LDA $08
82:8907  16  16   STA $0008,X       ; Copy initial integer Y.
82:890A  16  16   SEP #$20
82:890C   8  16   STX $31,Y         ; Store the slot address at head +$31 plus Y.
82:890E   8  16   DEY
82:890F   8  16   DEY
82:8910   8  16   BPL $82:88D4      ; Continue down to index zero.
82:8912   8  16   TYA
82:8913   8  16   STA $3F           ; Store the final low byte. Success leaves $FE.
82:8915   8  16   BMI $82:8928      ; Preserve N on the success path.
82:8917   8  16   STZ $003F         ; On failure this write targets absolute $003F rather than the direct-page chain field.
82:891A   8  16   CPY #$000C
82:891D   8  16   BEQ $82:8928      ; Equality ends rollback with N clear.
82:891F   8  16   INY
82:8920   8  16   INY
82:8921   8  16   LDX $31,Y
82:8923   8  16   STZ $0000,X       ; Clear only the low active byte of each previously allocated link.
82:8926   8  16   BRA $82:891A      ; Continue through the highest offset.
```

### 82:8928

Return chain allocation status.

```asm
; Source    M   X   Instruction       Interpretation
82:8928   8  16   RTS               ; Caller tests N with X and Y still wide.
```

### 82:82D3

Small-pool allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A free word reaches the same success exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop before $1D08 after 31 possible slots.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Nonzero signals failure.
82:82EC   8  16   RTL
```

### 82:8929

Recalculate integer chain heights using the head and the displaced carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:8929   8   8   REP #$31          ; Clear carry before the first word addition.
82:892B  16  16   LDX $37
82:892D  16  16   LDY $0C           ; Y indexes the same carrier as the pull.
82:892F  16  16   LDA $08
82:8931  16  16   ADC $0008,Y
82:8934  16  16   LSR A
82:8935  16  16   STA $0008,X       ; Link three receives the unsigned midpoint of both endpoint integer Y words.
82:8938  16  16   LDY $3B
82:893A  16  16   LDA $08
82:893C  16  16   CLC
82:893D  16  16   ADC $0008,X
82:8940  16  16   LSR A
82:8941  16  16   STA $0008,Y       ; Link five bisects head and link three.
82:8944  16  16   LDX $3D
82:8946  16  16   LDA $08
82:8948  16  16   CLC
82:8949  16  16   ADC $0008,Y
82:894C  16  16   LSR A
82:894D  16  16   STA $0008,X       ; Link six bisects head and link five.
82:8950  16  16   LDX $37
82:8952  16  16   LDY $3B
82:8954  16  16   LDA $0008,X
82:8957  16  16   CLC
82:8958  16  16   ADC $0008,Y
82:895B  16  16   LSR A
82:895C  16  16   LDX $39
82:895E  16  16   STA $0008,X       ; Link four bisects links three and five.
82:8961  16  16   LDX $37
82:8963  16  16   LDY $0C
82:8965  16  16   LDA $0008,X
82:8968  16  16   CLC
82:8969  16  16   ADC $0008,Y
82:896C  16  16   LSR A
82:896D  16  16   LDX $33
82:896F  16  16   STA $0008,X       ; Link one bisects link three and body.
82:8972  16  16   LDX $33
82:8974  16  16   LDA $0008,X
82:8977  16  16   CLC
82:8978  16  16   ADC $0008,Y
82:897B  16  16   LSR A
82:897C  16  16   LDX $31
82:897E  16  16   STA $0008,X       ; Link zero bisects link one and body.
82:8981  16  16   LDX $33
82:8983  16  16   LDY $37
82:8985  16  16   LDA $0008,X
82:8988  16  16   CLC
82:8989  16  16   ADC $0008,Y
82:898C  16  16   LSR A
82:898D  16  16   LDX $35
82:898F  16  16   STA $0008,X       ; Link two bisects links one and three. Each addition wraps to 16 bits before its logical shift.
82:8992  16  16   SEP #$30          ; Return with byte A and indexes.
82:8994   8   8   RTS
```

### 84:91BE

Collision refresh. Both callers enter after the optional carrier displacement.

```asm
; Source    M   X   Instruction       Interpretation
84:91BE   8   8   PHP
84:91BF   8   8   PHD
84:91C0   8   8   REP #$30
84:91C2  16  16   LDA $20
84:91C4  16  16   BEQ $84:91DB      ; Skip the collision work without a descriptor.
84:91C6  16  16   TDC
84:91C7  16  16   TAX               ; X now addresses the head.
84:91C8  16  16   LDA #$0000
84:91CB  16  16   TCD               ; D becomes zero for the scratch calculations.
84:91CC  16  16   STZ $14
84:91CE  16  16   LDA $2B,X
84:91D0  16  16   AND #$FF00
84:91D3  16  16   STA $2B,X         ; Clear the head contact byte while retaining +$2C.
84:91D5  16  16   JSR $92AC         ; Resolve horizontal movement first.
84:91D8  16  16   JSR $91ED         ; Then choose the vertical path.
84:91DB  16  16   PLD               ; Restore head D and the saved widths.
84:91DC  16  16   PLP
```

### 84:91DD

Return to the flight caller.

```asm
; Source    M   X   Instruction       Interpretation
84:91DD   8   8   RTL               ; Check contact bit two in byte mode.
```

### 84:91ED

Downward motion selection.

```asm
; Source    M   X   Instruction       Interpretation
84:91ED  16  16   LDA $08,X
84:91EF  16  16   CMP $24,X         ; Compare current Y to the old integer Y.
84:91F1  16  16   BEQ $84:91E5      ; Equal integer coordinates require a speed check, important at quarter-pixel speed.
84:91F3  16  16   BPL $84:9242      ; A positive difference takes the floor path.
```

### 84:91E5

Subpixel motion selection.

```asm
; Source    M   X   Instruction       Interpretation
84:91E5  16  16   LDA $1C,X
84:91E7  16  16   BEQ $84:91DE      ; For zero speed use the additional scratch test.
84:91E9  16  16   BPL $84:91F5      ; Positive upward velocity checks the other side.
84:91EB  16  16   BRA $84:9242      ; A negative word still takes the floor path.
```

### 84:9242

The floor probe reads the same +$2F that controls the carrier pull.

```asm
; Source    M   X   Instruction       Interpretation
84:9242  16  16   SEP #$20
84:9244   8  16   LDY #$0004
84:9247   8  16   LDA $1F1C
84:924A   8  16   BEQ $84:924F      ; Keep reach four unless the global flag selects six.
84:924C   8  16   LDY #$0006
84:924F   8  16   LDA $2F,X
84:9251   8  16   BEQ $84:9256      ; Zero airborne byte permits the extra reach.
84:9253   8  16   LDY #$0000        ; Any nonzero timer forces reach zero.
84:9256   8  16   TYA
84:9257   8  16   ORA #$80
84:9259   8  16   STA $08           ; Save the reach with the first-probe flag.
84:925B   8  16   LDY $20,X
84:925D   8  16   LDA $0006,Y
84:9260   8  16   CLC
84:9261   8  16   ADC $0008,Y
84:9264   8  16   STA $2A,X         ; Set the vertical probe offset from the descriptor.
84:9266   8  16   LDA $0005,Y
84:9269   8  16   BIT $11,X
84:926B   8  16   BVC $84:9270      ; Mirror horizontal center according to orientation.
84:926D   8  16   EOR #$FF
84:926F   8  16   INC A
84:9270   8  16   STA $29,X
84:9272   8  16   JSR $95C4         ; Probe center.
84:9275   8  16   BNE $84:92A9      ; Stop after a solid response.
84:9277   8  16   LDA $08
84:9279   8  16   AND #$7F
84:927B   8  16   STA $08
84:927D   8  16   LDY $20,X
84:927F   8  16   LDA $0005,Y
84:9282   8  16   BIT $11,X
84:9284   8  16   BVC $84:9289      ; Reapply orientation for the second probe.
84:9286   8  16   EOR #$FF
84:9288   8  16   INC A
84:9289   8  16   SEC
84:928A   8  16   SBC $0007,Y
84:928D   8  16   STA $29,X
84:928F   8  16   JSR $95C4         ; Probe the first side.
84:9292   8  16   BNE $84:92A9      ; Skip the remaining side on contact.
84:9294   8  16   LDY $20,X
84:9296   8  16   LDA $0005,Y
84:9299   8  16   BIT $11,X
84:929B   8  16   BVC $84:92A0      ; Reapply orientation for the last probe.
84:929D   8  16   EOR #$FF
84:929F   8  16   INC A
84:92A0   8  16   CLC
84:92A1   8  16   ADC $0007,Y
84:92A4   8  16   STA $29,X
84:92A6   8  16   JSR $95C4         ; Probe the opposite side.
84:92A9   8  16   REP #$30          ; Return to the collision wrapper with wide registers.
84:92AB  16  16   RTS
```

### 84:95C4

Probe a floor material. Show the dispatcher and the direct solid handler used by drillable surfaces.

```asm
; Source    M   X   Instruction       Interpretation
84:95C4   8  16   LDA $2A,X
84:95C6   8  16   PHA
84:95C7   8  16   LDA $08
84:95C9   8  16   AND #$7F
84:95CB   8  16   CLC
84:95CC   8  16   ADC $2A,X
84:95CE   8  16   STA $2A,X         ; Temporarily add the selected reach.
84:95D0   8  16   JSR $90B3         ; Read material at the offset point.
84:95D3   8  16   STA $2E,X
84:95D5   8  16   STA $18
84:95D7   8  16   AND #$3F          ; Keep six bits and double into a word-directory index.
84:95D9   8  16   ASL A
84:95DA   8  16   XBA
84:95DB   8  16   LDA #$00
84:95DD   8  16   XBA
84:95DE   8  16   TAY
84:95DF   8  16   STY $28
84:95E1   8  16   STX $2C           ; Save the head pointer in absolute scratch since D is zero.
84:95E3   8  16   PLA
84:95E4   8  16   STA $2A,X         ; Restore probe depth.
84:95E6   8  16   LDX $2C
84:95E8   8  16   LDA #$FB
84:95EA   8  16   AND $2B,X
84:95EC   8  16   STA $2B,X         ; Clear the previous floor flag.
84:95EE   8  16   STZ $01
84:95F0   8  16   LDA $2A,X
84:95F2   8  16   STA $02
84:95F4   8  16   STZ $03
84:95F6   8  16   LDY $05,X
84:95F8   8  16   STY $10
84:95FA   8  16   LDY $08,X
84:95FC   8  16   STY $12
84:95FE   8  16   LDX $28
84:9600   8  16   JSR ($961C,X)     ; Dispatch by material in program bank $84.
84:9603   8  16   BEQ $84:9616      ; A zero result bypasses the floor flag.
84:9605   8  16   LDX $2C
84:9607   8  16   LDA #$04
84:9609   8  16   ORA $2B,X
84:960B   8  16   STA $2B,X         ; A nonzero result sets head +$2B bit two.
84:960D   8  16   JSR $994C
84:9610   8  16   JSR $9308
84:9613   8  16   LDA #$01          ; Return a hit to the outer probe loop.
84:9615   8  16   RTS
```

### 84:9616

No solid result.

```asm
; Source    M   X   Instruction       Interpretation
84:9616   8  16   LDX $2C           ; Restore the head index.
84:9618   8  16   JSR $9308         ; Run common post-probe processing.
84:961B   8  16   RTS
```

### 84:96B5

Solid materials can reset the transfer gate in the same update.

```asm
; Source    M   X   Instruction       Interpretation
84:96B5   8  16   LDX $2C           ; Restore the indexed head address.
84:96B7   8  16   LDA $0E
84:96B9   8  16   STA $00
84:96BB   8  16   STZ $01
84:96BD   8  16   REP #$20
84:96BF  16  16   LDA $08
84:96C1  16  16   AND #$007F
84:96C4  16  16   CLC
84:96C5  16  16   ADC $08,X         ; Add the selected reach to the integer head Y.
84:96C7  16  16   SEC
84:96C8  16  16   SBC $00
84:96CA  16  16   STA $08,X         ; Store the corrected Y on the head alone.
84:96CC  16  16   SEP #$20
84:96CE   8  16   STZ $2F,X         ; Reset +$2F to zero. The next step-six decrement can convert zero to $FF without setting +$10.
84:96D0   8  16   LDA #$01          ; Return one to set contact bit two.
84:96D2   8  16   RTS
```

### 82:8806

Signal retraction.

```asm
; Source    M   X   Instruction       Interpretation
82:8806   8   8   DEC $0B
82:8808   8   8   BNE $82:8821      ; Wait for the 30th predecrement.
82:880A   8   8   LDA #$0A
82:880C   8   8   STA $03           ; Select step ten.
82:880E   8   8   LDA #$00
82:8810   8   8   STA $1C
82:8812   8   8   LDA #$02
82:8814   8   8   STA $1D           ; Set the full upward speed to $0200.
82:8816   8   8   REP #$10
82:8818   8  16   LDX $0C
82:881A   8  16   LDA #$01
82:881C   8  16   STA $0037,X       ; Write only the low carrier signal byte to one.
82:881F   8  16   SEP #$10
82:8821   8   8   RTS
```

### 82:8822

Retract and release after crossing the carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:8822   8   8   JSL $82825D       ; Integrate only vertical speed. Do not call the linked pull on ascent.
82:8826   8   8   REP #$30
82:8828  16  16   LDX $0C
82:882A  16  16   LDA $08
82:882C  16  16   CMP $0008,X
82:882F  16  16   BCS $82:883C      ; At or below carrier Y retain the chain.
82:8831  16  16   DEC $0037,X       ; Now A is wide. Decrement the entire carrier signal word.
82:8834  16  16   LDA #$000C
82:8837  16  16   STA $03           ; Word store selects step $0C and zeros the adjacent head X fraction.
82:8839  16  16   JMP $8995         ; Release all seven link records.
```

### 82:883C

Continue retracting.

```asm
; Source    M   X   Instruction       Interpretation
82:883C  16  16   SEP #$30
82:883E   8   8   JMP $8929         ; Recalculate the chain until the next crossing check.
```

### 82:8841

Final hold.

```asm
; Source    M   X   Instruction       Interpretation
82:8841   8   8   REP #$30
82:8843  16  16   LDX $0C
82:8845  16  16   LDA $0008,X       ; Read current carrier Y.
82:8848  16  16   DEC A
82:8849  16  16   STA $08           ; Place the head one integer pixel above it.
82:884B  16  16   SEP #$30
82:884D   8   8   RTS
```

### 82:88A9

Release the hostile actor and its links.

```asm
; Source    M   X   Instruction       Interpretation
82:88A9   8   8   JSL $8283A3       ; Reset the head slot.
82:88AD   8   8   JMP $8995         ; Continue to common chain release.
```

### 82:8995

Chain release.

```asm
; Source    M   X   Instruction       Interpretation
82:8995  16  16   REP #$30
82:8997  16  16   LDA $3F
82:8999  16  16   AND #$00FF
82:899C  16  16   BEQ $82:89AD      ; Skip the pointer array for a zero flag.
82:899E  16  16   LDY #$000C
82:89A1  16  16   LDX $31,Y
82:89A3  16  16   STZ $0000,X       ; Clear the first two words of each selected slot.
82:89A6  16  16   STZ $0002,X
82:89A9  16  16   DEY
82:89AA  16  16   DEY
82:89AB  16  16   BPL $82:89A1      ; Visit offsets 12 through zero by twos.
82:89AD  16  16   SEP #$30
82:89AF   8   8   STZ $3F           ; Reset the head chain field.
82:89B1   8   8   RTS
```

### 82:971F

Body phase selection during an active update.

```asm
; Source    M   X   Instruction       Interpretation
82:971F   8   8   SEP #$20
82:9721   8   8   LDX $02
82:9723   8   8   JSR ($9764,X)     ; Phase four selects the carrier drill state.
```

### 82:9847

Carrier drill steps.

```asm
; Source    M   X   Instruction       Interpretation
82:9847   8   8   LDX $03
82:9849   8   8   JMP ($984C,X)     ; The carrier later consumes the separate signal at +$37.
```

### 82:9858

Carrier launch reference and shake timer.

```asm
; Source    M   X   Instruction       Interpretation
82:9858   8   8   LDA #$02
82:985A   8   8   STA $03
82:985C   8   8   LDA $08
82:985E   8   8   STA $39           ; Save the original integer height across carrier pulls.
82:9860   8   8   LDA $09
82:9862   8   8   STA $3A
82:9864   8   8   LDA #$08
82:9866   8   8   STA $36           ; Set eight ticks.
82:9868   8   8   LDA #$0C
82:986A   8   8   JSL $848F07
82:986E   8   8   RTS
```

### 82:986F

End the shaking sequence.

```asm
; Source    M   X   Instruction       Interpretation
82:986F   8   8   DEC $36
82:9871   8   8   BNE $82:98A2      ; While nonzero run the shake branch.
82:9873   8   8   LDA #$04
82:9875   8   8   STA $03
82:9877   8   8   STZ $37           ; On expiration clear both bytes at +$37 before the signal wait.
82:9879   8   8   STZ $38
82:987B   8   8   JSL $8282D3       ; Request a separate small object.
```

### 82:987F

Carrier effect allocation result.

```asm
; Source    M   X   Instruction       Interpretation
82:987F   8  16   BNE $82:989F      ; Failure only skips this object.
82:9881   8  16   INC $0000,X
82:9884   8  16   LDA #$10
82:9886   8  16   STA $000A,X       ; Small ID $10 is separate from the links.
82:9889   8  16   STZ $000B,X
82:988C   8  16   LDA $11
82:988E   8  16   STA $0011,X
82:9891   8  16   REP #$20
82:9893  16  16   LDA $05
82:9895  16  16   STA $0005,X       ; Use the current integer body position.
82:9898  16  16   LDA $08
82:989A  16  16   STA $0008,X
82:989D  16  16   SEP #$20
82:989F   8  16   SEP #$10          ; Restore byte indexes.
82:98A1   8   8   RTS
```

### 82:98A2

Before the signal wait, the body word at +$37 is a shake offset.

```asm
; Source    M   X   Instruction       Interpretation
82:98A2   8   8   LDA $0B9C
82:98A5   8   8   LSR A
82:98A6   8   8   BCC $82:98BA      ; Only odd clock values move the body.
82:98A8   8   8   REP #$21
82:98AA  16   8   LDA $05
82:98AC  16   8   ADC $37
82:98AE  16   8   STA $05           ; Apply the signed offset.
82:98B0  16   8   LDA $37
82:98B2  16   8   EOR #$FFFF
82:98B5  16   8   INC A
82:98B6  16   8   STA $37           ; Reverse the sign.
82:98B8  16   8   SEP #$20
82:98BA   8   8   JSL $848EEA
82:98BE   8   8   JMP $998E         ; Follow the carrier with the head.
```

### 82:98C1

Consume the low byte of carrier +$37.

```asm
; Source    M   X   Instruction       Interpretation
82:98C1   8   8   LDA $37
82:98C3   8   8   BEQ $82:98E3      ; Zero keeps waiting.
82:98C5   8   8   BPL $82:98D7      ; Positive starts the return ascent.
82:98C7   8   8   LDA #$0A
82:98C9   8   8   STA $03           ; A negative byte selects recovery step ten.
82:98CB   8   8   REP #$20
82:98CD  16   8   STZ $1A
82:98CF  16   8   LDA #$FE00
82:98D2  16   8   STA $1C           ; Set body speed to $FE00, separate from the prior position-only pull.
82:98D4  16   8   SEP #$20
82:98D6   8   8   RTS
```

### 82:98D7

Positive request.

```asm
; Source    M   X   Instruction       Interpretation
82:98D7   8   8   LDA #$06
82:98D9   8   8   STA $03           ; Choose step six.
82:98DB   8   8   LDA #$00
82:98DD   8   8   STA $1C
82:98DF   8   8   LDA #$01
82:98E1   8   8   STA $1D           ; Set upward speed $0100.
82:98E3   8   8   JSL $848EEA       ; Advance animation for both the positive and waiting paths.
82:98E7   8   8   RTS
```

### 82:98E8

Restore carrier height.

```asm
; Source    M   X   Instruction       Interpretation
82:98E8   8   8   JSL $82825D       ; Move vertically.
82:98EC   8   8   REP #$20
82:98EE  16   8   LDA $39
82:98F0  16   8   CMP $08
82:98F2  16   8   SEP #$20
82:98F4   8   8   BCC $82:98FA      ; Keep moving while current Y exceeds launch Y.
82:98F6   8   8   LDA #$08
82:98F8   8   8   STA $03           ; Otherwise wait for the signal to clear.
82:98FA   8   8   JSL $848EEA
82:98FE   8   8   RTS
```

### 82:98FF

Wait for crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:98FF   8   8   LDA $37
82:9901   8   8   BNE $82:9907      ; A nonzero low byte keeps the body in place.
82:9903   8   8   STZ $02           ; Clear both phase and step on completion.
82:9905   8   8   STZ $03
82:9907   8   8   JSL $848EEA
82:990B   8   8   RTS
```

### 82:990C

Recover from the negative signal.

```asm
; Source    M   X   Instruction       Interpretation
82:990C   8   8   JSL $8281B2       ; This variant adds acceleration to the upward velocity.
82:9910   8   8   LDA $1D
82:9912   8   8   CMP #$02
82:9914   8   8   BMI $82:991C      ; Continue while the high speed byte minus two has its sign bit set.
82:9916   8   8   LDA #$04
82:9918   8   8   STA $03           ; Switch back to the signal wait.
82:991A   8   8   STZ $37           ; Clear the low byte only.
82:991C   8   8   JSL $848EEA
82:9920   8   8   RTS
```

### 82:81B2

Body recovery motion variant.

```asm
; Source    M   X   Instruction       Interpretation
82:81B2   8   8   PHP
82:81B3   8   8   REP #$20
82:81B5  16   8   CLC
82:81B6  16   8   LDA $1E
82:81B8  16   8   AND #$00FF
82:81BB  16   8   ADC $1C           ; Add unsigned acceleration to the prior body speed.
82:81BD  16   8   STA $1C           ; Save the changed speed here. The pull helper never changes this word.
82:81BF  16   8   SEC
82:81C0  16   8   LDA $1F
82:81C2  16   8   AND #$00FF
82:81C5  16   8   SBC $1A
82:81C7  16   8   EOR #$FFFF
82:81CA  16   8   INC A
82:81CB  16   8   STA $1A
82:81CD  16   8   BRA $82:820B      ; Reuse the signed integrator.
```

## Sources

- `docs/enemies/native/crusher-source.json`
- `docs/parity/native-dispatch/x1.md`
- `docs/parity/native-code/x1/x1-service-8490a0.md`
- `docs/parity/native-code/x1/x1-water-surface.md`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherMotion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/Crusher.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherParts.cs`
- `XSharp.Tests/CrusherMotionTests.cs`

## Open questions

- CrusherMotion.MoveHead subtracts 64 before moving, uses the sign of headFlightClock to pull the body, distinguishes step six when decrementing and then accepts terrain Airborne. Its Add method subtracts the signed short for any sign. The original helper always subtracts $FFxxxx. For zero or positive velocity the native delta is 256 pixels larger, modulo the coordinate width. A nonnegative transfer under the observed state transitions has not been demonstrated.
- CrusherMotion.EndLanding decrements a short signal. The native landing decrements only the low byte, and the carrier tests that byte. The later crossing decrements a word and the word store of $000C at head +$03 also clears the horizontal fraction. These width differences alone do not establish a visible mismatch.
- Static code and arithmetic checks only. The signed transfer comparison covers the normal falling range. The exact terrain path, random sequence, exhaustion of the head pool and timing in a gameplay capture remain untested. The terrain trace follows the direct solid response for relevant material codes. Other handlers can return different adjustments.
