# X2 — Item Tracer target scan, camera gate and release

X2 US weapon $02 enters through a bank $00 jump table and a long-call stub. The weapon pool sets M and X to 8 bits before dispatch. The cursor moves horizontally before testing its delay, so the first marker query follows movement 61. The shared enumerator scans 40 slots from $1818 through $1CF8 inclusive. The cursor uses the first returned address, snapshots integer X and Y, and retries on every later search update if there is no match. A CX4 distance below 12 begins lock. The transition to blinking reloads the timer before the sound test. A hidden blink advances animation but skips the camera gate, preserving the low bits of the previous visibility byte. The current X2ItemTracerControl.Step recomputes bounds even on hidden blinks. The local CSV matches its SHA-256 receipt and all 302 cursor samples were checked for routine, phase, delay, marker snapshot after acquisition and visibility bytes. This is a static ROM review and an offline trace check.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon pool | $10D8 | 576 | Nine records at stride $40 end before $1318. The current slot base is copied into the direct-page register. | `00:D0A2`, `00:D0A5`, `00:D0B7`, `00:D0BA` |
| Weapon direct page | +$00 | 1 | Zero skips regular dispatch. In the alternate pass a negative value requests controller execution. | `00:D0A8`, `00:D0CE`, `00:DB69` |
| Weapon direct page | +$01 | 1 | Routine byte offsets 0, 2 and 4 select initialization, active update and cleanup. | `01:8963`, `01:8970`, `01:89B2`, `01:8A67` |
| Weapon direct page | +$02 | 1 | Phase offsets 0, 2, 4 and 6 select search, pursuit, lock and blinking. | `01:89B5`, `01:89E8`, `01:8A19`, `01:8A4E` |
| Weapon direct page | +$04 | 3 | Fixed-point horizontal position. The fraction is at +$04 and the integer word at +$05. | `01:898E`, `00:D9E6`, `00:D9EA`, `00:D9FE` |
| Weapon direct page | +$07 | 3 | Fixed-point vertical position with fraction at +$07 and integer word at +$08. | `01:8989`, `00:D9C8`, `00:D9CC`, `00:D9DF` |
| Weapon direct page | +$0A | 1 | Weapon ID $02 doubles as the temporary actor search key $3B. Both result paths restore it. | `00:D100`, `01:89DD`, `08:DEC6`, `01:89FD` |
| Weapon direct page | +$0E | 1 | Nonzero permits update. Initial value $02 becomes $81 on a successful camera test or zero outside bounds. The pool clears bit 7 before dispatch and a hidden blink preserves the low bits. | `00:D0FE`, `01:8974`, `01:89AC`, `00:D87B`, `00:D882` |
| Weapon direct page | +$10 | 1 | Bit 6 suppresses the camera test and queue submission after animation. Toggled once per blink tick. | `01:897F`, `01:89BE`, `01:8A6B`, `01:8A6D` |
| Weapon direct page | +$11 | 1 | Bit 6 copies player facing. The 16-bit BIT starting at +$10 reads this bit into V for speed selection. | `01:897D`, `01:8993`, `01:8995` |
| Weapon direct page | +$12 | 1 | Queue byte offset. Negative values collapse to $0A. Zero selects the first queue. | `00:D886`, `00:D88A`, `00:D88C` |
| Weapon direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units, added to the X position. | `01:899A`, `01:8A36`, `00:D9B4`, `00:D9E8` |
| Weapon direct page | +$1C | 2 | Signed vertical velocity in 1/256 pixel units with positive up. The managed test negates it to compare with screen coordinates. | `01:8A3F`, `00:D9CA` |
| Weapon direct page | +$37 | 2 | Integer X copied from the first matching marker at acquisition. | `01:89F2`, `01:8A79` |
| Weapon direct page | +$39 | 2 | Integer Y of the same marker, read again only from the stored snapshot during pursuit. | `01:89F7`, `01:8A81` |
| Weapon direct page | +$3B | 1 | Countdown in controller updates. Search tests before decrement. Lock and blink decrement before testing. Reload values are 60, 120 and 60. | `01:89A0`, `01:89D3`, `01:89D7`, `01:8A1D`, `01:8A48`, `01:8A52`, `01:8A61` |
| Absolute low memory | $0A0D | 1 | Weapon counter decremented on retirement, equivalent to player offset +$35 at base $09D8. | `01:8A70` |
| Small actor pool | $1818 | 1280 | Forty 32-byte records with last start $1CF8. The next address $1D18 is excluded. | `08:DEB9`, `08:DEDD`, `08:DEE1`, `08:DEE4` |
| Small actor slot | +$00 | 2 | Both bytes are tested together. Zero skips ID matching. | `08:DEBC`, `08:DEBF` |
| Small actor slot | +$0A | 1 | Only this byte is compared with the temporary caller ID $3B. | `08:DEC3`, `08:DEC6` |
| Small actor slot | +$05 | 2 | Integer marker X fetched using the first returned slot address. | `01:89EF` |
| Small actor slot | +$08 | 2 | Integer marker Y from that same slot. | `01:89F4` |
| Absolute scratch | $0000 | 2 | First word of the enumerated result list. Y is the byte offset for the next candidate, not an actor count. The pursuit movement helper later reuses the low byte. | `08:DECD`, `08:DED9`, `01:89EC`, `00:D9D0` |
| Absolute scratch | $002C | 2 | Current direct-page base saved for the self comparison after each matching write. | `08:DED1`, `08:DED4` |
| CX4 registers | $7F80 | 2 | Signed target X minus integer cursor X. Command $15 returns the tested length at the same location. | `01:8A7E`, `01:8A0D` |
| CX4 registers | $7F83 | 2 | Signed target Y minus integer cursor Y. | `01:8A86` |
| CX4 registers | $7F86 | 3 | Requested magnitude $000400 written as a word then a cleared high byte. | `01:8A8C`, `01:8A91` |
| CX4 registers | $7F89 | 2 | Horizontal result word after command $0D. | `01:8A33` |
| CX4 registers | $7F8C | 2 | Vertical result word after command $0D, negated before storing. | `01:8A38`, `01:8A3B` |
| Absolute camera | $1E5D | 2 | Integer camera X for the unsigned horizontal test. | `00:D85E` |
| Absolute camera | $1E60 | 2 | Integer camera Y for the unsigned vertical test. | `00:D86D` |
| Absolute queue zero | $00E9 | 1 | Submission count limited to 32 for queue zero. | `00:D8B0`, `00:D8B3`, `00:D8C1` |
| Absolute queue zero | $0740 | 64 | Array of up to 32 little-endian direct-page addresses. | `00:D8B7`, `00:D8BC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F911` | `63 F9` | `00` | `00:F963` | `00:D104` | At $F90D plus twice ID $02, the program-bank directory points to the long-call stub. |
| `01:8968` | `6E 89` | `01` | `01:896E` | `01:8965` | Routine offset $00 initializes the cursor. |
| `01:896A` | `AC 89` | `01` | `01:89AC` | `01:8965` | Routine offset $02 runs the active gate. |
| `01:896C` | `70 8A` | `01` | `01:8A70` | `01:8965` | Routine offset $04 retires the cursor. |
| `01:89C7` | `CF 89` | `01` | `01:89CF` | `01:89B7` | Phase offset $00 advances the search. |
| `01:89C9` | `00 8A` | `01` | `01:8A00` | `01:89B7` | Phase offset $02 measures and pursues. |
| `01:89CB` | `48 8A` | `01` | `01:8A48` | `01:89B7` | Phase offset $04 maintains lock. |
| `01:89CD` | `61 8A` | `01` | `01:8A61` | `01:89B7` | Phase offset $06 blinks before release. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Queue byte offset $00 selects the first submission handler. |
| `00:D0AD` | `F0 D0` | `00` | `00:D0F0` | `00:D0AC` | Regular occupied-slot entry. |
| `00:D0D1` | `FA D0` | `00` | `00:D0FA` | `00:D0D0` | Restricted alternate pass entry. |
| `00:D0DA` | `59 D8 00` | encoded | `00:D859` | `00:D0D9` | Alternative camera submission without invoking the cursor phase. |
| `00:F964` | `63 89 01` | encoded | `01:8963` | `00:F963` | Weapon $02 stub to the controller. |
| `01:89A9` | `90 C6 08` | encoded | `08:C690` | `01:89A8` | Initialize the search animation and return directly to the stub. |
| `01:89BB` | `73 C6 08` | encoded | `08:C673` | `01:89BA` | Advance animation before deciding on camera submission. |
| `01:89C3` | `59 D8 00` | encoded | `00:D859` | `01:89C2` | Tail-call camera and queue handling on visible updates. |
| `01:89D0` | `E3 D9 00` | encoded | `00:D9E3` | `01:89CF` | Horizontal-only scan movement. |
| `01:89E0` | `B4 DE 08` | encoded | `08:DEB4` | `01:89DF` | Enumerate small actors matching the caller's temporary ID. |
| `01:8A01` | `77 8A` | `01` | `01:8A77` | `01:8A00` | Build the displacement for command $15. |
| `01:8A08` | `83 26 7E` | encoded | `7E:2683` | `01:8A07` | WRAM CX4 bridge invoked for command $15. Its destination is runtime memory. |
| `01:8A22` | `90 C6 08` | encoded | `08:C690` | `01:8A21` | Initialize the lock animation. |
| `01:8A27` | `77 8A` | `01` | `01:8A77` | `01:8A26` | Rebuild displacement for normalization. |
| `01:8A2E` | `83 26 7E` | encoded | `7E:2683` | `01:8A2D` | The same WRAM command bridge receives command $0D. |
| `01:8A44` | `AF D9 00` | encoded | `00:D9AF` | `01:8A43` | Full two-axis pursuit movement. |
| `01:8A5D` | `1E 85 00` | encoded | `00:851E` | `01:8A5C` | Request the periodic lock cue. |
| `01:8A74` | `67 DB 00` | encoded | `00:DB67` | `01:8A73` | Tail-call shared cleanup after decrementing the counter. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D0A0

Walk the regular nine-slot weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D0A0   8   8   REP #$20          ; The incoming accumulator width does not affect REP. The pool forces 16-bit A for address arithmetic.
00:D0A2  16   8   LDA #$10D8
00:D0A5  16   8   TCD               ; Use the selected slot as direct page.
00:D0A6  16   8   SEP #$30          ; Both register widths become 8 bits before inspecting the slot.
00:D0A8   8   8   LDA $00
00:D0AA   8   8   BEQ $00:D0AF      ; Skip a zero first byte.
00:D0AC   8   8   JSR $D0F0         ; Save prior coordinates and dispatch this occupied weapon.
00:D0AF   8   8   LDA $1F25
00:D0B2   8   8   BNE $00:D0DD      ; A change in $1F25 transfers iteration to the alternate pass.
00:D0B4   8   8   REP #$21          ; Clear carry and widen A for the next slot.
00:D0B6  16   8   TDC
00:D0B7  16   8   ADC #$0040        ; Advance 64 bytes.
00:D0BA  16   8   CMP #$1318
00:D0BD  16   8   BCC $00:D0A5      ; Repeat below the exclusive $1318 bound. Last slot starts at $12D8.
00:D0BF  16   8   SEP #$30
00:D0C1   8   8   RTS
```

### 00:D0C2

Alternate pass with restricted controller dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D0C2   8   8   REP #$20
00:D0C4  16   8   LDA #$10D8
00:D0C7  16   8   TCD               ; Reuse the same direct-page slot layout.
00:D0C8  16   8   SEP #$30
00:D0CA   8   8   LDA $00
00:D0CC   8   8   BEQ $00:D0DD      ; Skip an empty slot.
00:D0CE   8   8   BPL $00:D0D5      ; Nonnegative occupied slots use only the visibility check below.
00:D0D0   8   8   JSR $D0FA         ; Negative slot status selects controller dispatch without saving previous coordinates.
00:D0D3   8   8   BRA $00:D0DD      ; Join alternate iteration.
```

### 00:D0D5

Resubmit eligible slots and choose the next pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D0D5   8   8   LDA $0E
00:D0D7   8   8   BPL $00:D0DD      ; Previously unsubmitted slots bypass the camera helper.
00:D0D9   8   8   JSL $00D859       ; A set bit 7 requests the common visibility and queue path.
00:D0DD   8   8   LDA $1F25
00:D0E0   8   8   BEQ $00:D0AF      ; A cleared $1F25 returns to regular iteration.
00:D0E2   8   8   REP #$21
00:D0E4  16   8   TDC
00:D0E5  16   8   ADC #$0040
00:D0E8  16   8   CMP #$1318
00:D0EB  16   8   BCC $00:D0C7      ; The alternate pass has the same exclusive upper bound.
00:D0ED  16   8   SEP #$30
00:D0EF   8   8   RTS
```

### 00:D0F0

Keep integer coordinates before the regular weapon update.

```asm
; Source    M   X   Instruction       Interpretation
00:D0F0   8   8   REP #$20
00:D0F2  16   8   LDA $05
00:D0F4  16   8   STA $22           ; Save the prior integer X word.
00:D0F6  16   8   LDA $08
00:D0F8  16   8   STA $24           ; Save the prior integer Y word and fall through to dispatch with 16-bit A.
```

### 00:D0FA

Clear submission status and look up the weapon by ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D0FA  16   8   SEP #$20          ; SEP sets 8-bit A on both entry paths. The alternate entry already has 8-bit A.
00:D0FC   8   8   LDA #$80
00:D0FE   8   8   TRB $0E           ; Clear only bit 7 of the slot status. The low bits survive, including during hidden blinks.
00:D100   8   8   LDA $0A           ; Read the weapon ID before the scanner can temporarily replace it.
00:D102   8   8   ASL A             ; Convert the ID to a byte offset for two-byte entries.
00:D103   8   8   TAX
00:D104   8   8   JMP ($F90D,X)     ; ID $02 selects the bank $00 stub through entry $F911.
```

### 00:F963

Bridge the weapon pool call to the bank $01 controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F963   8   8   JSL $018963       ; The long-call operand identifies the Item Tracer routine.
00:F967   8   8   RTS               ; The long return from the controller reaches this RTS back to the pool.
```

### 01:8963

Dispatch by routine byte.

```asm
; Source    M   X   Instruction       Interpretation
01:8963   8   8   LDX $01           ; The pool supplies 8-bit indexes. Routine values are already byte offsets.
01:8965   8   8   JMP ($8968,X)     ; The three program-bank entries select initialization, update or retirement.
```

### 01:896E

Initialize cursor flags, spawn position, direction and delay.

```asm
; Source    M   X   Instruction       Interpretation
01:896E   8   8   LDA #$02
01:8970   8   8   STA $01           ; Select routine $02 for subsequent dispatches.
01:8972   8   8   STA $30           ; Initialize the separate slot byte at +$30 to $02.
01:8974   8   8   STA $0E           ; Seed the update gate with nonzero $02 before any camera test.
01:8976   8   8   LDA $09E9
01:8979   8   8   AND #$70          ; Retain bits 4 through 6 of player flags.
01:897B   8   8   ORA #$36
01:897D   8   8   STA $11           ; Constant $36 sets bits 4 and 5, so only player bit 6 varies here.
01:897F   8   8   STZ $10           ; Clear low flags including the hidden bit.
01:8981   8   8   REP #$21          ; Clear carry and select 16-bit A before adding the negative vertical offset.
01:8983  16   8   LDA $09E0
01:8986  16   8   ADC #$FFF0
01:8989  16   8   STA $08           ; Write integer Y at player Y minus 16. The fractional byte is untouched.
01:898B  16   8   LDA $09DD
01:898E  16   8   STA $05           ; Write the integer player X word.
01:8990  16   8   LDA #$0200
01:8993  16   8   BIT $10           ; A 16-bit BIT copies bit 6 of +$11 into V.
01:8995  16   8   BVS $01:899A      ; Set facing keeps +$0200. Otherwise use -$0200.
01:8997  16   8   LDA #$FE00
01:899A  16   8   STA $1A           ; Store signed horizontal speed in units of 1/256 pixel per update.
01:899C  16   8   SEP #$20
01:899E   8   8   LDA #$3C
01:89A0   8   8   STA $3B           ; Initialize the countdown to 60.
01:89A2   8   8   LDA #$93
01:89A4   8   8   STA $16           ; Select sheet $93.
01:89A6   8   8   LDA #$00
01:89A8   8   8   JML $08C690       ; Initialize selector zero and return through the animation helper. No queue submission on this path.
```

### 01:89AC

Respond to a prior zero camera result.

```asm
; Source    M   X   Instruction       Interpretation
01:89AC   8   8   LDA $0E
01:89AE   8   8   BNE $01:89B5      ; A nonzero low status after the pool cleared bit 7 permits the update.
01:89B0   8   8   LDA #$04
01:89B2   8   8   STA $01           ; Schedule retirement without phase logic, animation or drawing. Cleanup runs on the next controller dispatch.
01:89B4   8   8   RTL
```

### 01:89B5

Run the active phase, then animate and conditionally submit.

```asm
; Source    M   X   Instruction       Interpretation
01:89B5   8   8   LDX $02
01:89B7   8   8   JSR ($89C7,X)     ; The state byte is a direct even offset into four 16-bit targets.
01:89BA   8   8   JSL $08C673       ; Advance animation after the phase returns, including on the last blink.
01:89BE   8   8   BIT $10           ; This 8-bit BIT reads the hidden flag from +$10, unlike the 16-bit facing test at initialization.
01:89C0   8   8   BVS $01:89C6      ; If hidden, return without running the camera check. In the trace, step 342 preserves +$0E as $01.
01:89C2   8   8   JML $00D859       ; Visible updates recompute the gate and may enter the submission queue.
```

### 01:89C6

Hidden-frame return.

```asm
; Source    M   X   Instruction       Interpretation
01:89C6   8   8   RTL               ; No write to +$0E here. Only the pool cleared its top bit.
```

### 01:89CF

Advance the scan before testing the delay.

```asm
; Source    M   X   Instruction       Interpretation
01:89CF   8   8   JSL $00D9E3       ; Move using signed horizontal velocity only.
01:89D3   8   8   LDA $3B
01:89D5   8   8   BEQ $01:89DB      ; Query only if the timer was already zero at the start of the test.
01:89D7   8   8   DEC $3B           ; The update reaching zero still bypasses the query.
01:89D9   8   8   BRA $01:89FF      ; Return to the shared animation path.
```

### 01:89DB

Enumerate markers and consume at most the first slot address.

```asm
; Source    M   X   Instruction       Interpretation
01:89DB   8   8   LDA #$3B
01:89DD   8   8   STA $0A           ; Temporarily replace weapon ID $02 with the desired small actor ID $3B.
01:89DF   8   8   JSL $08DEB4       ; Collect matching slot addresses in absolute low memory.
01:89E3   8   8   TYA               ; The returned Y is a byte count. Only zero versus nonzero matters.
01:89E4   8   8   BEQ $01:89FB      ; No match leaves phase and timer at zero for another attempt after movement.
01:89E6   8   8   LDA #$02
01:89E8   8   8   STA $02           ; A hit schedules homing for the next update.
01:89EA   8   8   REP #$30          ; Widen both A and X for slot pointer and coordinate words.
01:89EC  16  16   LDX $0000         ; Load the first result at absolute $0000. This is separate from cursor direct-page +$00.
01:89EF  16  16   LDA $0005,X
01:89F2  16  16   STA $37           ; Copy the actor integer X once. In the checked CSV this is 32 at step 161.
01:89F4  16  16   LDA $0008,X
01:89F7  16  16   STA $39           ; Copy the actor integer Y once, 808 in the same sample.
01:89F9  16  16   SEP #$30          ; Restore 8-bit widths on the success path.
01:89FB   8   8   LDA #$02
01:89FD   8   8   STA $0A           ; Restore the weapon ID on success and failure.
01:89FF   8   8   RTS
```

### 08:DEB4

Filter small actor records by presence and one-byte ID.

```asm
; Source    M   X   Instruction       Interpretation
08:DEB4   8   8   REP #$30          ; Set both register widths to 16 bits.
08:DEB6  16  16   LDY #$0000        ; Y counts accumulated result bytes.
08:DEB9  16  16   LDX #$1818        ; Start at the first 32-byte slot.
08:DEBC  16  16   LDA $0000,X       ; Test the first word of the slot, including both bytes +$00 and +$01.
08:DEBF  16  16   BEQ $08:DEDB      ; A zero word skips this entry.
08:DEC1  16  16   SEP #$20          ; Narrow A while keeping the absolute index at 16 bits.
08:DEC3   8  16   LDA $000A,X
08:DEC6   8  16   CMP $0A           ; Compare the slot ID against the caller direct-page ID.
08:DEC8   8  16   REP #$20          ; Widen A without changing the comparison zero flag.
08:DECA  16  16   BNE $08:DEDB      ; Skip mismatches.
```

### 08:DECC

Append matching slot addresses and continue through the full range.

```asm
; Source    M   X   Instruction       Interpretation
08:DECC  16  16   TXA
08:DECD  16  16   STA $0000,Y       ; Write the candidate address before testing for self.
08:DED0  16  16   TDC
08:DED1  16  16   STA $002C         ; Save the caller direct-page register in absolute scratch.
08:DED4  16  16   CPX $002C
08:DED7  16  16   BEQ $08:DEDB      ; If the candidate is the caller, Y does not advance and the next match can replace this word. Weapon slots are outside the searched interval.
08:DED9  16  16   INY               ; Two increments count one word.
08:DEDA  16  16   INY
08:DEDB  16  16   TXA
08:DEDC  16  16   CLC
08:DEDD  16  16   ADC #$0020        ; Add the $20-byte slot stride with carry cleared.
08:DEE0  16  16   TAX
08:DEE1  16  16   CMP #$1D18        ; The $1D18 bound is exclusive.
08:DEE4  16  16   BCC $08:DEBC      ; Process $1818 through $1CF8 in ascending order, 40 slots total.
08:DEE6  16  16   SEP #$30          ; Return with 8-bit registers. The maximum normal byte count is $50.
08:DEE8   8   8   RTL
```

### 01:8A00

Test integer distance before any pursuit movement.

```asm
; Source    M   X   Instruction       Interpretation
01:8A00   8   8   JSR $8A77         ; Rebuild signed deltas from the stored target and current integer position.
01:8A03   8   8   LDA #$02
01:8A05   8   8   LDY #$15
01:8A07   8   8   JSL $7E2683       ; Request CX4 command $15 with A=$02 and Y=$15 through the WRAM bridge.
01:8A0B   8   8   REP #$20
01:8A0D  16   8   LDA $7F80
01:8A10  16   8   CMP #$000C        ; Compare the 16-bit length against 12.
01:8A13  16   8   SEP #$20          ; Restore 8-bit A without changing the comparison carry.
01:8A15   8   8   BCS $01:8A26      ; Lengths of 12 and above continue pursuit.
01:8A17   8   8   LDA #$04
01:8A19   8   8   STA $02           ; A shorter distance enters lock without snapping the cursor to the target.
01:8A1B   8   8   LDA #$78
01:8A1D   8   8   STA $3B           ; Start the 120-update lock timer.
01:8A1F   8   8   LDA #$01
01:8A21   8   8   JSL $08C690       ; Initialize animation selector 1. The shared update subsequently advances it.
01:8A25   8   8   RTS
```

### 01:8A26

Normalize the pursuit vector and apply signed velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:8A26   8   8   JSR $8A77         ; Reload the operands after the length command consumed the workspace.
01:8A29   8   8   LDA #$02
01:8A2B   8   8   LDY #$0D
01:8A2D   8   8   JSL $7E2683       ; Run command $0D with the $0400 requested magnitude.
01:8A31   8   8   REP #$20
01:8A33  16   8   LDA $7F89
01:8A36  16   8   STA $1A           ; Keep the horizontal result as returned.
01:8A38  16   8   LDA $7F8C
01:8A3B  16   8   EOR #$FFFF        ; Complement the vertical result and increment for two's-complement negation.
01:8A3E  16   8   INC A
01:8A3F  16   8   STA $1C           ; Store the negated vertical component because the movement helper subtracts this word.
01:8A41  16   8   SEP #$20
01:8A43   8   8   JSL $00D9AF       ; Integrate both coordinates, including the fractional bytes.
01:8A47   8   8   RTS
```

### 01:8A48

Count down the lock and gate the seven periodic requests.

```asm
; Source    M   X   Instruction       Interpretation
01:8A48   8   8   DEC $3B           ; Decrement before testing the low nibble.
01:8A4A   8   8   BNE $01:8A54      ; Nonzero values go straight to the periodic test.
01:8A4C   8   8   LDA #$06
01:8A4E   8   8   STA $02           ; On expiry select blink phase $06.
01:8A50   8   8   LDA #$3C
01:8A52   8   8   STA $3B           ; Replace zero with 60 before testing, suppressing an eighth request.
01:8A54   8   8   LDA $3B
01:8A56   8   8   AND #$0F
01:8A58   8   8   BNE $01:8A60      ; Only remaining values 112, 96, 80, 64, 48, 32 and 16 reach the call.
01:8A5A   8   8   LDA #$59
01:8A5C   8   8   JSL $00851E       ; Request ID $59. No audio output is inferred from the CSV.
01:8A60   8   8   RTS
```

### 01:8A61

Toggle visibility even when the blink timer expires.

```asm
; Source    M   X   Instruction       Interpretation
01:8A61   8   8   DEC $3B
01:8A63   8   8   BNE $01:8A69      ; Nonterminal ticks skip the routine change.
01:8A65   8   8   LDA #$04
01:8A67   8   8   STA $01           ; The last tick sets routine $04 while phase remains $06.
01:8A69   8   8   LDA $10
01:8A6B   8   8   EOR #$40          ; Toggle bit 6 after evaluating expiry.
01:8A6D   8   8   STA $10           ; The last tick is visible in the checked trace at step 401. Return to the ordinary animation and visibility path.
01:8A6F   8   8   RTS
```

### 01:8A70

Release one active weapon and delegate cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:8A70   8   8   DEC $0A0D         ; Decrement the byte at $0A0D only on dispatch of routine $04.
01:8A73   8   8   JML $00DB67       ; Tail-call shared slot cleanup. The weapon is absent at step 402 of the checked trace.
```

### 01:8A77

Prepare the CX4 delta operands for both commands.

```asm
; Source    M   X   Instruction       Interpretation
01:8A77   8   8   REP #$20
01:8A79  16   8   LDA $37
01:8A7B  16   8   SEC
01:8A7C  16   8   SBC $05           ; Subtract the current integer X with SEC, ignoring the subpixel fraction.
01:8A7E  16   8   STA $7F80         ; Write the signed X displacement.
01:8A81  16   8   LDA $39
01:8A83  16   8   SEC
01:8A84  16   8   SBC $08           ; Subtract integer Y independently with SEC.
01:8A86  16   8   STA $7F83         ; Write the signed screen-space Y displacement.
01:8A89  16   8   LDA #$0400
01:8A8C  16   8   STA $7F86         ; Set the low word of the requested magnitude to $0400.
01:8A8F  16   8   SEP #$20
01:8A91   8   8   STZ $7F88         ; Clear the third byte of that operand with 8-bit A.
01:8A94   8   8   RTS
```

### 00:D859

Check the visible cursor against the camera with unsigned wraparound.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Subtract camera X from the integer cursor X.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020        ; Bias by 32 pixels using 16-bit arithmetic.
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Reject when the unsigned biased result is at least 320. Accepted X offsets run from -32 through 287.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Subtract camera Y from the integer cursor Y.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010        ; Bias by 16 pixels.
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Accept unsigned results below 256, corresponding to offsets -16 through 239.
```

### 00:D879

Reject offscreen coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear the whole gate byte. Routine $02 observes zero on its next dispatch and then schedules routine $04.
00:D87D   8   8   RTL
```

### 00:D87E

Latch an in-range result before selecting a queue.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Store $81 before queue capacity is checked. The pool clears bit 7 before the next controller call.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C      ; A nonnegative selector indexes the queue table directly.
00:D88A   8   8   LDX #$0A          ; Negative values use offset $0A.
00:D88C   8   8   JMP ($D88F,X)     ; Dispatch by word offset. Selector zero is present throughout the checked cursor trace.
```

### 00:D8B0

Submit the direct-page address to queue zero.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; A count of 32 or more prevents the write but leaves the previously set gate unchanged.
00:D8B7   8   8   ASL A             ; Double the count for a word array.
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Write the 16-bit cursor slot address at the next queue location.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; Increment the one-byte queue count.
00:D8C4   8   8   RTL
```

### 00:DB67

Clear selected header words on release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear both the occupied byte and routine.
00:DB6B  16   8   STZ $02           ; Clear phase and its adjacent byte.
00:DB6D  16   8   STZ $0E           ; Clear the visibility gate and animation flags.
00:DB6F  16   8   STZ $2C           ; Clear one additional word. No blanket zeroing of the 64-byte slot occurs here.
00:DB71  16   8   SEP #$20          ; Restore 8-bit A before the long return.
00:DB73   8   8   RTL
```

### 00:D9AF

Apply pursuit with a positive-up vertical velocity convention.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21          ; Widen A and clear carry for the low 16 bits of fixed-point X.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Commit the fractional byte and low integer byte.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Use a zero extension for nonnegative VX, otherwise decrement zero to $FF.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Include the prior carry in the high position byte.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract VY from the low word of fixed-point Y, accounting for the caller's negation.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Seed a zero sign extension in low-memory scratch without changing carry.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; A negative VY needs extension $FF.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Propagate the prior borrow through the high Y byte.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore the caller's status saved by PHP.
```

### 00:D9E2

Return to the homing phase.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The call at $018A43 supplied 8-bit A and indexes.
```

### 00:D9E3

Apply horizontal scan movement without changing Y.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E3   8   8   PHP
00:D9E4   8   8   REP #$21          ; Widen A and clear carry.
00:D9E6  16   8   LDA $04
00:D9E8  16   8   ADC $1A           ; Add signed velocity to the low 16 bits of fixed-point X.
00:D9EA  16   8   STA $04
00:D9EC  16   8   SEP #$20
00:D9EE   8   8   BIT $1B
00:D9F0   8   8   BMI $00:D9FA      ; Negative velocities take the sign-extension branch without changing the addition carry.
00:D9F2   8   8   LDA $06
00:D9F4   8   8   ADC #$00          ; For nonnegative velocities propagate only carry to the high byte.
00:D9F6   8   8   STA $06
00:D9F8   8   8   PLP               ; Restore the saved caller flags.
```

### 00:D9F9

Return after a nonnegative scan step.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F9   8   8   RTL               ; The scan entered with both register widths at 8 bits.
```

### 00:D9FA

Complete a negative horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
00:D9FA   8   8   LDA $06
00:D9FC   8   8   ADC #$FF          ; Add sign extension $FF plus the low-word carry.
00:D9FE   8   8   STA $06           ; Write the high X byte.
00:DA00   8   8   PLP               ; Restore the saved caller flags.
```

### 00:DA01

Return after a negative scan step.

```asm
; Source    M   X   Instruction       Interpretation
00:DA01   8   8   RTL               ; Return to the same delay test as for nonnegative velocity.
```

## Sources

- `docs/parity/x2-item-tracer/README.md`
- `docs/parity/x2-item-tracer-source.json`
- `docs/parity/x2-item-tracer/manifest.json`
- `docs/parity/x2-item-tracer/item-tracer.csv`
- `tools/parity/extract_x2_item_tracer.py`
- `XSharpShared/Engine/Players/X2/X2ItemTracerControl.cs`
- `XSharp.Tests/X2ItemTracerTests.cs`

## Open questions

- The checked trace covers a single Sponge marker and an in-bounds blink. It does not establish dynamic ordering of simultaneous marker spawns, pool recycling or the scheduling of the alternate weapon pass.
- On the regular path $00:D0FE clears bit 7 of +$0E before $01:89AC tests the remaining byte. After the blink toggle, $01:89C0 branches to the hidden return, skipping the camera gate at $00:D859. In the checked in-bounds trace, +$0E changes from $81 at step 341 to $01 at 342 and back to $81 at 343. X2ItemTracerControl.Step toggles hidden, then unconditionally recomputes inBounds from camera coordinates and assigns drawReady = inBounds. A static prediction for a camera that leaves the accepted rectangle only on the hidden tick and returns for the visible tick is that the ROM retains $01, passes $01:89AC and resumes submission. Managed Step would enter if (!inBounds), set routine = 4 and return before testing the restored camera. This moving-camera case was not captured.
- The startup copy at $00:CE41 reviewed in x2_core-0 moves $014F bytes from $00:CCF2 to $7E:2680. The Item Tracer bridge at $7E:2683 is three bytes into this copy and corresponds to $00:CCF5. This mapping and the command call sites are verified statically. The command implementation and the full arithmetic domain of the coprocessor were not traced here.
- The enumerator writes a list without a separate capacity check. At offset $2C a stored match would alias its own saved direct-page scratch. The first-word consumer is unaffected by that particular alias. The trace does not exercise large match counts.
