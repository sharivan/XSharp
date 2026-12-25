# X1 — Firing pose expiry and the two player script clocks

On X1 USA 1.0 a successful shot can arm +$50 with $10 and clear +$6F, selecting the firing set. With no reload or skipped helper visits, sixteen decrements reach zero and visit seventeen changes the set. Walking, jumping, falling, landing, sliding and dashing use $81:9536. On expiry that helper carries the outgoing entry nibble and duration into the ordinary script and consumes one tick immediately. Pre-walk and dash recovery use $81:9560, which instead loads the supplied selector at full duration on expiry. A transition that never reaches either helper spends no firing tick. XSharp comparisons need the controller path as well as the timer. The Intro documents describe USA Rev 1. Addresses and table contents below were read separately on revision 00.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$0F | 1 | Selected flags. Bits 0..3 choose the corresponding entry when changing sets. Bit 7 selects a trailing relative word on expiry. The nibble does not uniquely identify a physical record, since dash contains two consecutive entries tagged one. | `81:940A`, `81:9417`, `81:954C`, `84:8EFD`, `84:8F44` |
| Player direct page $0BA8 | +$13 | 1 | Remaining script ticks. The advance helper subtracts one before testing. The phase-preserving path restores the outgoing count before that subtraction. | `81:9402`, `81:9424`, `81:9559`, `84:8EEE`, `84:8F3E` |
| Player direct page $0BA8 | +$14 | 2 | Current little-endian record address. Selection uses this word first as the group base and then as the chosen record address. Advancing assumes bank $AF. | `84:8EF8`, `84:8F20`, `84:8F34`, `84:8F38` |
| Player direct page $0BA8 | +$16 | 1 | Group index, multiplied by three for the pointer directory. The two player groups $00 and $18 share the same table on this revision. | `84:8F0E`, `84:8F10`, `84:8F18`, `84:8F1C` |
| Player direct page $0BA8 | +$17 | 1 | Record byte two with bit 7 forced on after a reload. No display timing follows from this flag alone. | `84:8F49`, `84:8F4D` |
| Player direct page $0BA8 | +$4E | 1 | Pre-walk countdown. Reaching zero returns after requesting walking and before any decrement of +$50. | `81:83EF`, `81:83F1` |
| Player direct page $0BA8 | +$50 | 1 | Firing age measured in eligible helper visits. Initialized to $10, decremented through zero and left at $FF on the switch. Any negative input bypasses further decrements. | `81:93FE`, `81:9539`, `81:953D`, `81:9560`, `81:9564` |
| Player direct page $0BA8 | +$6F | 1 | Selector-set offset. Zero chooses the firing set and $22 the ordinary set on the covered initializers. On expiry $81:9560 takes the selector supplied by its caller instead of adding this offset. | `81:83AF`, `81:841F`, `81:89BB`, `81:9400`, `81:9543`, `81:956E` |
| Player direct page $0BA8 | +$7E | 1 | Bit 3 enables a stage-counter parity check during continued walking. When enabled, even $0B9C values return after movement without ticking the two clocks. | `81:846F`, `81:8471`, `81:8479` |
| Absolute WRAM scratch | $0000 | 1 | Pose base supplied by the action or by the shot request. Expiry replaces the firing base with the ordinary base before adding the old phase nibble. | `81:93A8`, `81:940D`, `81:9536`, `81:954F` |
| Absolute WRAM scratch | $0001 | 1 | Saved script ticks. Both firing selection and phase-preserving restoration keep this count over the long call. | `81:9404`, `81:9421`, `81:9547`, `81:9556` |
| Primary weapon slot in X | +$3C | 1 | Twice the sum of firing base and new phase, reduced to one byte. The calculation reads the new flags after selection. | `81:9417`, `81:941A`, `81:941D`, `81:941E` |
| Directory at $AF:A000 | 3 * group | 3 | Little-endian table address and bank. The shared player target is $AF:A210. There is no local bounds check beyond the eight-bit mask on the group. | `84:8F1C`, `84:8F24`, `84:8F29` |
| Player selector table at $AF:A210 | 2 * selector | 2 | Little-endian offset relative to the start of the table. Walk selectors $09 and $2B resolve to $AF:A424 and $AF:A39E respectively. Their ten-entry loops last 28 and 26 ticks. The recovery initializer's ordinary $38 points to $AF:A4C9 while expiry's $29 points to $AF:A3DC. | `84:8F32`, `84:8F34`, `84:8F36` |
| Selected bank-$AF record | +$00 | 3 | Duration, flags and update value in that order. The next record is three bytes later unless the flags mark a relative branch. Jump and fall each have three four-tick records, then repeat the last one. | `84:8EFA`, `84:8F3C`, `84:8F42`, `84:8F47` |
| Terminal bank-$AF record | +$03 | 2 | Little-endian relative word based at its own address. For the ordinary walking loop, $AF:A3BC points back 30 bytes to $AF:A39E. | `84:8EFF`, `84:8F01`, `84:8F03` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:8401` | `60 95` | `81` | `81:9560` | `81:8400` | Pre-walk continuation with selector $3E. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | Attempt a walk-origin shot with firing base $09. |
| `81:847E` | `36 95` | `81` | `81:9536` | `81:847D` | Walk continuation after the stage parity gate. |
| `81:8512` | `36 95` | `81` | `81:9536` | `81:8511` | Jump continuation. |
| `81:85F4` | `36 95` | `81` | `81:9536` | `81:85F3` | Fall continuation. |
| `81:864F` | `36 95` | `81` | `81:9536` | `81:864E` | Landing continuation. |
| `81:887C` | `36 95` | `81` | `81:9536` | `81:887B` | Wall slide subroutine call, returning to the flag test. |
| `81:899E` | `36 95` | `81` | `81:9536` | `81:899D` | Dash continuation. |
| `81:89EE` | `60 95` | `81` | `81:9560` | `81:89ED` | Recovery continuation with fixed selector $29. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Conditional secondary allocation before the pose timer is armed. |
| `81:83B2` | `07 8F 84` | encoded | `84:8F07` | `81:83B1` | Pre-walk selection. |
| `81:8422` | `07 8F 84` | encoded | `84:8F07` | `81:8421` | Walking initialization. |
| `81:89BE` | `07 8F 84` | encoded | `84:8F07` | `81:89BD` | Recovery initialization. |
| `81:9411` | `07 8F 84` | encoded | `84:8F07` | `81:9410` | Firing selection with preserved duration. |
| `81:9553` | `07 8F 84` | encoded | `84:8F07` | `81:9552` | Ordinary selection with preserved duration. |
| `81:955C` | `EA 8E 84` | encoded | `84:8EEA` | `81:955B` | Unconditional tick after phase-preserving expiry. |
| `81:9569` | `07 8F 84` | encoded | `84:8F07` | `81:9568` | Exact selection without a tick on expiry. |
| `81:9572` | `EA 8E 84` | encoded | `84:8EEA` | `81:9571` | Tick only for non-expiry visits to the fixed-selector path. |
| `AF:A000` | `10 A2 AF` | encoded | `AF:A210` | `84:8F1C` | Group $00 directory entry. The low word is read at $84:8F1C and its bank separately at $84:8F24. |
| `AF:A048` | `10 A2 AF` | encoded | `AF:A210` | `84:8F1C` | Group $18 directory entry. The low word is read at $84:8F1C and its bank separately at $84:8F24. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:83AC

Initialize the pre-walk script.

```asm
; Source    M   X   Instruction       Interpretation
81:83AC   8   8   LDA #$1C          ; Start with firing selector $1C.
81:83AE   8   8   CLC
81:83AF   8   8   ADC $6F           ; The ordinary offset $22 selects $3E instead.
81:83B1   8   8   JSL $848F07       ; Load the script selected by the current offset.
```

### 81:83EF

Handle pre-walk expiration before pose maintenance.

```asm
; Source    M   X   Instruction       Interpretation
81:83EF   8   8   DEC $4E           ; Decrement the separate pre-walk timer.
81:83F1   8   8   BNE $81:83FA      ; A nonzero remainder takes the movement and pose path.
81:83F3   8   8   LDA #$04
81:83F5   8   8   STA $02           ; Set action $04 for the next walk dispatch.
81:83F7   8   8   STZ $03
81:83F9   8   8   RTS               ; Return before either the movement or pose helper. The firing timer retains its prior value.
```

### 81:83FA

Continue pre-walk through the fixed-selector helper.

```asm
; Source    M   X   Instruction       Interpretation
81:83FA   8   8   JSL $82823E       ; The horizontal integration call restores its incoming byte widths.
81:83FE   8   8   LDA #$3E          ; Supply $3E as the ordinary selector.
81:8400   8   8   JMP $9560         ; Tail-call the helper that reloads without an immediate tick on expiry.
```

### 81:841C

Initialize walking with the current script set.

```asm
; Source    M   X   Instruction       Interpretation
81:841C   8   8   LDA #$09          ; The walk base is $09.
81:841E   8   8   CLC
81:841F   8   8   ADC $6F           ; Adding +$6F gives $09 when firing and $2B otherwise.
81:8421   8   8   JSL $848F07       ; Load a full initial duration. Later branches determine whether this update also reaches the advance helper.
```

### 81:842F

Supply the walking pose base when attempting a shot.

```asm
; Source    M   X   Instruction       Interpretation
81:842F   8   8   LDA #$09          ; Pass the unadjusted firing base.
81:8431   8   8   JSR $93A8         ; Attempt a shot before checking jump, contact and continued walking.
```

### 81:8468

Move before deciding whether walking spends a firing and script tick.

```asm
; Source    M   X   Instruction       Interpretation
81:8468   8   8   JSR $9960         ; Update horizontal velocity for the continuing walk.
81:846B   8   8   JSL $82823E       ; Apply horizontal motion before checking the pose gate.
81:846F   8   8   LDA $7E
81:8471   8   8   BIT #$08          ; Bit 3 of +$7E enables a stage-parity condition.
81:8473   8   8   BEQ $81:847B      ; When clear, advance independent of parity.
81:8475   8   8   LDA $0B9C         ; Read the stage counter, not the NMI counter.
81:8478   8   8   LSR A
81:8479   8   8   BCC $81:8480      ; An even stage count with the gate enabled returns without ticking either countdown.
```

### 81:847B

Pass the ordinary walk base to the phase-preserving path.

```asm
; Source    M   X   Instruction       Interpretation
81:847B   8   8   LDA #$2B          ; Ordinary walking uses $2B. The outgoing phase nibble is added only on expiry.
81:847D   8   8   JMP $9536         ; Tail-call the shared pose helper.
```

### 81:8480

Skip the walking pose update.

```asm
; Source    M   X   Instruction       Interpretation
81:8480   8   8   RTS               ; Return directly. This branch follows movement.
```

### 81:850F

Select the ordinary jump base.

```asm
; Source    M   X   Instruction       Interpretation
81:850F   8   8   LDA #$23          ; Supply $23 for the jump path.
81:8511   8   8   JMP $9536         ; Tail-call the phase-preserving helper with byte widths.
```

### 81:85F1

Select the ordinary fall base.

```asm
; Source    M   X   Instruction       Interpretation
81:85F1   8   8   LDA #$26          ; Supply $26 for the fall path.
81:85F3   8   8   JMP $9536         ; Tail-call the phase-preserving helper with byte widths.
```

### 81:864C

Select the ordinary landing base.

```asm
; Source    M   X   Instruction       Interpretation
81:864C   8   8   LDA #$29          ; Supply $29 for the landing path.
81:864E   8   8   JMP $9536         ; Tail-call the phase-preserving helper with byte widths.
```

### 81:8879

Select the ordinary wall slide base.

```asm
; Source    M   X   Instruction       Interpretation
81:8879   8   8   LDA #$39          ; Supply $39 for the wall slide path.
81:887B   8   8   JSR $9536         ; Call and return to $81:887E, where the slide can inspect the resulting flags.
```

### 81:899B

Select the ordinary dash base.

```asm
; Source    M   X   Instruction       Interpretation
81:899B   8   8   LDA #$35          ; Supply $35 for the dash path.
81:899D   8   8   JMP $9536         ; Tail-call the phase-preserving helper with byte widths.
```

### 81:89B8

Initialize the recovery script independently of its expiry replacement.

```asm
; Source    M   X   Instruction       Interpretation
81:89B8   8   8   LDA #$16          ; Use selector $16 as the firing base.
81:89BA   8   8   CLC
81:89BB   8   8   ADC $6F           ; Ordinary initialization with offset $22 selects $38.
81:89BD   8   8   JSL $848F07       ; Install the initial recovery script. The later expiry path supplies a different selector.
```

### 81:89EB

Choose the replacement on continued recovery.

```asm
; Source    M   X   Instruction       Interpretation
81:89EB   8   8   LDA #$29          ; Use $29 on expiry, even though ordinary recovery initialization used $38.
81:89ED   8   8   JMP $9560         ; Tail-call the fixed-selector helper. The initialization tick and the expiry tick need separate rules.
```

### 81:93A8

Save the incoming base before checking shot admission.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Save the caller's byte in low WRAM. For the walking caller this is $09.
```

### 81:93EE

Set the firing timer and switch script after committing a primary weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
81:93EE   8  16   JSR $9D3D         ; The optional secondary allocation returns the primary slot in X. The successful allocator uses 16-bit indexes and leaves A in byte mode.
81:93F1   8  16   LDA $1F0D         ; Read the previously written actor ID plus one.
81:93F4   8  16   AND #$FF          ; This mask is only eight bits wide. It cannot clear the hidden upper accumulator byte.
81:93F6   8  16   TAY               ; TAY fills the 16-bit index. The marker alone indexes the table when the hidden byte is zero.
81:93F7   8  16   LDA $BB1F,Y       ; Read the gate byte at DBR:$BB1F + Y. With DBR $86, entries one through four are nonzero.
81:93FA   8  16   BEQ $81:9426      ; A zero entry skips the timer and script writes despite prior slot activation.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50           ; Start the firing countdown at 16.
81:9400   8  16   STZ $6F           ; Clear the selector offset to use the firing set.
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001         ; Preserve the outgoing duration in low WRAM scratch.
81:9407   8  16   PHX               ; Protect the 16-bit weapon address while the selector reuses X.
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F          ; Take the low nibble from the old record flags.
81:940C   8  16   CLC
81:940D   8  16   ADC $0000         ; Add the caller's saved base without carry.
81:9410   8  16   JSL $848F07       ; Select the firing script. This load replaces the flags and nominal duration.
81:9414   8  16   PLX               ; Recover the primary weapon index after the helper restores the original status.
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F          ; Read the nibble again from the newly selected record.
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Store twice the sum of the new nibble and caller base at weapon +$3C.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13           ; Replace the script's initial duration with the saved remaining ticks.
81:9426   8  16   SEP #$10          ; Restore byte index registers on all exits through this point.
81:9428   8   8   STZ $59           ; Consume the pending request.
81:942A   8   8   RTS
```

### 81:9536

Restore the ordinary set while retaining entry and remaining duration.

```asm
; Source    M   X   Instruction       Interpretation
81:9536   8   8   STA $0000         ; Keep the ordinary base in absolute scratch $0000. Direct page addresses below refer to the player at $0BA8.
81:9539   8   8   LDA $50
81:953B   8   8   BMI $81:955B      ; Bit 7 already set skips the firing countdown. The ordinary script clock still advances.
81:953D   8   8   DEC $50           ; Decrement a nonnegative byte. Initial zero wraps to $FF.
81:953F   8   8   BPL $81:955B      ; A result of zero still advances the existing script. Only underflow switches sets.
81:9541   8   8   LDA #$22
81:9543   8   8   STA $6F           ; Set the ordinary selector offset to $22 before selection.
81:9545   8   8   LDA $13
81:9547   8   8   STA $0001         ; Save the outgoing remaining duration at absolute $0001.
81:954A   8   8   LDA $0F
81:954C   8   8   AND #$0F          ; Use the low nibble as an entry selector, excluding terminal and other flag bits.
81:954E   8   8   CLC
81:954F   8   8   ADC $0000         ; Add the ordinary base to that nibble as a byte.
81:9552   8   8   JSL $848F07       ; Load the resulting script record, including its new flags and nominal duration.
81:9556   8   8   LDA $0001
81:9559   8   8   STA $13           ; Restore only the previous duration. Leave the selected pointer and flags intact.
81:955B   8   8   JSL $848EEA       ; Spend one tick even on the switch. An outgoing duration of one can therefore advance to a second record immediately.
81:955F   8   8   RTS               ; Return to the action caller or its parent after a tail jump.
```

### 81:9560

Reload the exact caller selector on expiry.

```asm
; Source    M   X   Instruction       Interpretation
81:9560   8   8   LDX $50           ; LDX reads the firing timer while retaining the requested selector in A.
81:9562   8   8   BMI $81:9571      ; A negative timer jumps directly to the ordinary advancement call.
81:9564   8   8   DEC $50           ; Age a nonnegative timer by one.
81:9566   8   8   BPL $81:9571      ; Results $00 through $7E also use the advancement call.
81:9568   8   8   JSL $848F07       ; On $00 to $FF, load A's exact selector. The outgoing nibble and remaining time are discarded.
81:956C   8   8   LDA #$22
81:956E   8   8   STA $6F           ; Restore the ordinary offset only after the new record is loaded.
81:9570   8   8   RTS               ; Return immediately with the newly loaded duration still intact.
```

### 81:9571

Advance the current script on non-expiry visits.

```asm
; Source    M   X   Instruction       Interpretation
81:9571   8   8   JSL $848EEA       ; Spend exactly one record tick, leaving the firing set unchanged.
81:9575   8   8   RTS
```

### 84:8EEA

Advance the selected record in bank $AF.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP               ; Save status and DBR. Byte widths illustrate the player pose callers.
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement remaining ticks with byte wrap. An initial zero becomes $FF and does not advance.
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero remainder skips every record read.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use data bank $AF for the pointer stored at +$14.
84:8EF6   8   8   REP #$21          ; Select a word accumulator and clear carry.
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Move three bytes past the current record.
84:8EFD  16   8   LDY $0F           ; Read flags as a byte through Y while preserving the word address in A.
84:8EFF  16   8   BPL $84:8F38      ; If flag bit 7 is clear, the address already points to the next record.
84:8F01  16   8   STA $14           ; Otherwise store the address of the following relative word.
84:8F03  16   8   ADC ($14)         ; Add the relative word to its own address. The reviewed rows do not wrap when advancing three bytes.
84:8F05  16   8   BRA $84:8F38      ; Load the destination record with no additional tick.
```

### 84:8F07

Resolve the player script set and relative selector word.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP               ; Save caller widths for PLP. The firing setup caller uses 16-bit indexes, while ordinary pose expiry enters with byte indexes.
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Keep the incoming accumulator in scratch. Only its low byte becomes the selector.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Mask the script group at +$16 to one byte.
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Compute three times the group ID to index 24-bit table entries.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read the low pointer word. Groups $00 and $18 both supply $A210.
84:8F20  16  16   STA $14           ; Temporarily store the base in the direct-page pointer.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Read the corresponding bank byte, $AF for both tested groups.
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Install it as DBR before accessing the relative table.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF        ; Mask the original selector to $00..$FF.
84:8F32  16  16   ASL A             ; Multiply by two for a word index. The masked input also ensures carry is clear.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read the relative word through the pointer at +$14 indexed by Y. At selector $2B the word is $018E at $AF:A266.
84:8F36  16  16   ADC $14           ; Add the table base, not the address of the selected word. The example resolves to $AF:A39E.
```

### 84:8F38

Commit one three-byte record and restore the calling context.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Store a 16-bit record address. Selection arrives with 16-bit indexes and advancement with 8-bit indexes. The next SEP normalizes both paths.
84:8F3A  16  16   SEP #$30          ; Select byte loads and indexes for record fields.
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Install byte zero as the full duration. A phase-preserving caller can overwrite it.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Byte one supplies flags and the phase nibble.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Store byte two in +$17.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Mark bit 7 for a pending update. Actual consumption is outside these paths.
84:8F4F   8   8   PLB               ; Restore the incoming data bank on both reload and no-reload exits.
84:8F50   8   8   PLP               ; Restore the incoming status, including register widths.
```

### 84:8F51

Return from either long-call entry.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; RTL itself is independent of the restored widths. The expiry helpers return to byte mode.
```

## Sources

- `docs/parity/x1-intro/player-pose.md`
- `docs/parity/x1-intro/player-air.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-dash-command.md`
- `docs/parity/native-code/x1/x1-player-states.md`

## Open questions

- This review establishes the timer and script paths in the local revision, without executing the game or XSharp. It does not establish displayed timing, frame-perfect agreement or the frequency of either expiry path.
- The gate lookup after weapon admission uses a 16-bit Y. Its high byte follows the hidden accumulator byte. The verified table entries assume a zero upper byte and DBR $86. Other weapons and callers can require separate analysis.
- The script table is verified for the specified selectors and groups. Other group values, malformed selectors and every possible interruption of the countdown were not traced. The two relative pointer forms are described as fields because their stored words are not absolute addresses.
- The advance call uses 8-bit indexes on reaching $84:8F38 while direct selection uses 16-bit indexes, as shown. The word store does not index memory and SEP immediately sets both widths to eight bits.
