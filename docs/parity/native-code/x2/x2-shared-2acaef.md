# X2 — Installer selector calls, lock countdown and the bank-$2A return paths

The bridge at $2A:CAEF selects a control sequence immediately via $08:C690. Its neighbor at $2A:CAF4 instead advances the current record via $08:C673. Four JSR sites and one JMP site target $CAEF. All five present byte A and indexes with D on the Installer record. Selector zero is used for setup and resets. Action $0C tail-jumps with selector one. The locking step checks the previous marker before advancing, so ten advance calls load the marked record and the eleventh follow-up consumes it. InstallerMotion implements this boundary explicitly. Selection returns low A=$80, X=$0E and Y=$02 for group $5A. A tick with time remaining preserves the three incoming byte registers. An expired tick returns A=$80 and Y=2 without using X. Both paths restore DB and the caller's flags.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Installer slot at D | +$01 | 1 | Even lifetime offset. Two distinct dispatch tables select setup, active and terminal roles. | `2A:C80E`, `2A:C9C3`, `00:DA24`, `2A:CABB` |
| Installer slot at D | +$02 | 1 | Unscaled even action. Positive route commands select movement. Completion internally sets $0A or $0C. | `2A:C894`, `2A:CA35`, `2A:CAE3`, `2A:CAEA` |
| Installer slot at D | +$03 | 1 | Action step separates first-call selection from subsequent marker tests. | `2A:C99B`, `2A:C99F`, `2A:CAEC` |
| Installer slot at D | +$0A | 1 | Type 3 ID $39. The initializer subtracts one before doubling for the group lookup. | `00:DA2A`, `00:DA2C`, `00:DA2D`, `2A:CB04` |
| Installer slot at D | +$0B | 1 | Bit 7 selects installed role, lower bits select the ordinary route for a moving body. This byte never becomes the control selector. | `2A:C807`, `2A:C832`, `2A:C8F0`, `2A:CB09` |
| Installer slot at D | +$0E | 1 | Previous camera status after dispatch clears bit 7. A zero skips the optional service while still selecting the lock sequence. | `80:D21F`, `2A:C9A1`, `2A:C9A3` |
| Installer slot at D | +$0F | 1 | Complete control flags. Bit 7 is inspected before the next tick. It also selects relative continuation in the generic tick helper. | `08:C6CD`, `08:C686`, `2A:C903`, `2A:C9B0` |
| Installer slot at D | +$13 | 1 | Remaining eligible advances until the next record. Eight for selector zero, two for each checked lock record. | `08:C6C7`, `08:C677`, `08:C679` |
| Installer slot at D | +$14 | 2 | Selector group base, then current three-byte record address in bank $2F. Temporarily holds a continuation word's address during a redirect. | `08:C6A9`, `08:C6BD`, `08:C6C1`, `08:C681`, `08:C68A`, `08:C68C` |
| Installer slot at D | +$16 | 1 | Group $5A inherited from the common actor initializer on both roles. Indexed at three times the zero-extended byte. | `00:DA32`, `08:C697`, `08:C6A4` |
| Installer slot at D | +$17 | 1 | Output control byte with bit 7 forced. Its value does not determine when the lock ends. | `08:C6D2`, `08:C6D6` |
| Installer slot at D | +$27 | 1 | Health initialized once for the body. A newly allocated receiver inherits the remaining value. | `2A:C825`, `2A:CB10`, `2A:CB12` |
| Installer slot at D | +$33 | 2 | Current movement target. Crossing directions differ on equality. | `2A:CA3E`, `2A:C928`, `2A:C94E`, `2A:C976` |
| Installer slot at D | +$35 | 1 | Independent pause countdown, initialized to eight. The control timer is decremented separately. | `2A:C98E`, `2A:C991`, `2A:C993` |
| Installer slot at D | +$36 | 1 | Breakable flag controls receiver allocation when the lock marker is consumed. | `2A:C821`, `2A:C848`, `2A:CA4B`, `2A:CAB2` |
| Installer slot at D | +$37 | 2 | Offset relative to $06:D182. The lock marker resumes the stream at the delimiter previously inspected by $2A:CAD8. | `2A:C85C`, `2A:CAD6`, `2A:CA2C`, `2A:CA45`, `2A:CAA7` |
| Absolute scratch | $000C | 2 | Zero-extended group for the triple index. | `08:C69C`, `08:C6A1` |
| Absolute scratch | $000E | 2 | Temporary selector word. Its high byte is masked on reload. | `08:C694`, `08:C6B5`, `08:C6B8` |
| ROM group directory | $2F:A10E | 3 | Group $5A points to $2F:CF4F. The word and bank byte are read separately. | `08:C6A5`, `08:C6AD` |
| Selector table | $2F:CF4F | 4 | First two 16-bit relative offsets, $000A and $000F, for the only two selectors used here. | `08:C6BD`, `08:C6BF` |
| Idle control | $2F:CF59 | 5 | Single marked record followed by a relative displacement of -3 at $CF5C. An expiry reloads the same record. | `08:C686`, `08:C68C`, `08:C6C1` |
| Lock control | $2F:CF5E | 20 | Five consecutive unmarked records, each duration two, then a marked record at $CF6D with its own -3 displacement at $CF70. Action $0C resets before the marked record expires. | `08:C677`, `08:C683`, `08:C6CD`, `2A:C9B0`, `2A:C9B6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC00` | `77 FD` | `80` | `80:FD77` | `80:D225` | Type 3 ID $39, word at $FB8E + $72. |
| `2A:C813` | `19 C8` | `2A` | `2A:C819` | `2A:C810` | Moving body lifetime zero. |
| `2A:C815` | `7B C8` | `2A` | `2A:C87B` | `2A:C810` | Moving body lifetime two. |
| `2A:C817` | `BF C9` | `2A` | `2A:C9BF` | `2A:C810` | Moving body retirement. |
| `2A:C9C8` | `CE C9` | `2A` | `2A:C9CE` | `2A:C9C5` | Receiver lifetime zero. |
| `2A:C9CA` | `F0 C9` | `2A` | `2A:C9F0` | `2A:C9C5` | Receiver lifetime two. |
| `2A:C9CC` | `BF C9` | `2A` | `2A:C9BF` | `2A:C9C5` | Receiver retirement. |
| `2A:C8DC` | `EC C8` | `2A` | `2A:C8EC` | `2A:C896` | Action zero waits. |
| `2A:C8DE` | `12 C9` | `2A` | `2A:C912` | `2A:C896` | Action 2 moves right. |
| `2A:C8E0` | `38 C9` | `2A` | `2A:C938` | `2A:C896` | Action 4 moves left. |
| `2A:C8E2` | `5E C9` | `2A` | `2A:C95E` | `2A:C896` | Action 6 aliases the falling path. |
| `2A:C8E4` | `5E C9` | `2A` | `2A:C95E` | `2A:C896` | Action 8 falls. |
| `2A:C8E6` | `86 C9` | `2A` | `2A:C986` | `2A:C896` | Action $0A pauses. |
| `2A:C8E8` | `9B C9` | `2A` | `2A:C99B` | `2A:C896` | Action $0C locks. |
| `2A:C8EA` | `03 C9` | `2A` | `2A:C903` | `2A:C896` | Action $0E also checks the marker and can reset the selector. |
| `00:DA30` | `4D A3` | `06` | `06:A34D` | `00:DA2F` | Group table under DB=$06, stride two by ID minus one. |
| `2A:C838` | `82 D1` | `06` | `06:D182` | `2A:C837` | Route displacement table under DB=$06. |
| `2A:C8F6` | `6E D1` | `06` | `06:D16E` | `2A:C8F5` | Player X threshold table under DB=$06. |
| `2A:CA2F` | `82 D1` | `06` | `06:D182` | `2A:CA2E` | The current route control byte uses DB=$06. |
| `2A:CAD9` | `82 D1` | `06` | `06:D182` | `2A:CAD8` | Test the following command without consuming it. |
| `2A:CA3C` | `83 D1` | `06` | `06:D183` | `2A:CA3B` | Movement target follows its action byte. |
| `2A:CA89` | `86 D1` | `06` | `06:D186` | `2A:CA88` | First movement byte after the replacement coordinates. |
| `2A:CA9E` | `87 D1` | `06` | `06:D187` | `2A:CA9D` | First replacement target, two bytes. |
| `2A:CAF0` | `90 C6 08` | encoded | `08:C690` | `2A:CAEF` | JSL $08:C690 consumes the selector in low A and the group in D+$16. Its full operand is $90 $C6 $08. |
| `2A:CAF5` | `73 C6 08` | encoded | `08:C673` | `2A:CAF4` | JSL $08:C673 uses the existing duration, marker and cursor. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Only occupied slots reach the ordinary dispatcher. |
| `80:D1F2` | `1B D2` | `80` | `80:D21B` | `80:D1F1` | Enter the common ID path without the position copy. |
| `80:FD78` | `07 C8 2A` | encoded | `2A:C807` | `80:FD77` | Call the role selector with D at the current type 3 record. |
| `2A:C80C` | `C3 C9` | `2A` | `2A:C9C3` | `2A:C80B` | Bit 7 selects the installed receiver. A successful receiver request stores $80. |
| `2A:C81A` | `22 DA 00` | encoded | `00:DA22` | `2A:C819` | Set active lifetime and group through the shared type 3 initializer. |
| `2A:C86F` | `11 A8 2A` | encoded | `2A:A811` | `2A:C86E` | Terrain service restores incoming D, DB and P. |
| `2A:C875` | `EF CA` | `2A` | `2A:CAEF` | `2A:C874` | A=0. The local JSR returns here to the next instruction after initializing the cursor. |
| `2A:C878` | `59 D8 00` | encoded | `00:D859` | `2A:C877` | Submit for the camera check without a tick. |
| `2A:C882` | `5C CB` | `2A` | `2A:CB5C` | `2A:C881` | Read carry from the integer X comparison. |
| `2A:C887` | `5C DB 00` | encoded | `00:DB5C` | `2A:C886` | At or beyond the exit, clear the slot. |
| `2A:C88D` | `7F CC 08` | encoded | `08:CC7F` | `2A:C88C` | An action JSR supplies the return frame for both local bridges. |
| `2A:C891` | `51 D6 08` | encoded | `08:D651` | `2A:C890` | Player contact precedes action selection. |
| `2A:C89E` | `9A D7 08` | encoded | `08:D79A` | `2A:C89D` | An action JSR supplies the return frame for both local bridges. |
| `2A:C8AC` | `F5 DF 08` | encoded | `08:DFF5` | `2A:C8AB` | An action JSR supplies the return frame for both local bridges. |
| `2A:C8B0` | `1E CB` | `2A` | `2A:CB1E` | `2A:C8AF` | An action JSR supplies the return frame for both local bridges. |
| `2A:C8B3` | `F0 E0 08` | encoded | `08:E0F0` | `2A:C8B2` | An action JSR supplies the return frame for both local bridges. |
| `2A:C8BC` | `2E CD 08` | encoded | `08:CD2E` | `2A:C8BB` | Normal continuation after action and weapon processing. |
| `2A:C8D5` | `E4 DB 08` | encoded | `08:DBE4` | `2A:C8D4` | Normal continuation after action and weapon processing. |
| `2A:C8D9` | `59 D8 00` | encoded | `00:D859` | `2A:C8D8` | Camera handling is separate from the timer service. |
| `2A:C900` | `2A CA` | `2A` | `2A:CA2A` | `2A:C8FF` | Start the route only when player X is greater. |
| `2A:C90A` | `EF CA` | `2A` | `2A:CAEF` | `2A:C909` | A=0. JSR restores the initial sequence when the marker was already set. |
| `2A:C90D` | `2A CA` | `2A` | `2A:CA2A` | `2A:C90C` | After RTS, consume the next route control byte. |
| `2A:C910` | `F4 CA` | `2A` | `2A:CAF4` | `2A:C90F` | JMP $CAF4, returning to $C899. |
| `2A:C9A8` | `1E 85 00` | encoded | `00:851E` | `2A:C9A7` | Action $0C first step. |
| `2A:C9AE` | `EF CA` | `2A` | `2A:CAEF` | `2A:C9AD` | Tail JMP $CAEF. There is no tick on this call. The final RTS resumes at $C899. |
| `2A:C9B7` | `EF CA` | `2A` | `2A:CAEF` | `2A:C9B6` | When negative, use A=0 to reset without advancing the marked record again. |
| `2A:C9BA` | `2A CA` | `2A` | `2A:CA2A` | `2A:C9B9` | Consume the delimiter on this same call, after the local RTS. |
| `2A:C9BD` | `F4 CA` | `2A` | `2A:CAF4` | `2A:C9BC` | JMP $CAF4 advances only once and returns directly to $C899. |
| `2A:C9C0` | `5C DB 00` | encoded | `00:DB5C` | `2A:C9BF` | Clear both moving bodies and installed receivers through the same service. |
| `2A:C9CF` | `22 DA 00` | encoded | `00:DA22` | `2A:C9CE` | Set group $5A through the same common header. |
| `2A:C9EA` | `EF CA` | `2A` | `2A:CAEF` | `2A:C9E9` | Initialize selector zero and return to the following JML. |
| `2A:C9ED` | `59 D8 00` | encoded | `00:D859` | `2A:C9EC` | Perform the camera test. No countdown tick here. |
| `2A:C9F1` | `5C CB` | `2A` | `2A:CB5C` | `2A:C9F0` | Test player X without the moving role's ordinal exemption. |
| `2A:C9F6` | `5C DB 00` | encoded | `00:DB5C` | `2A:C9F5` | Release at or beyond $0E20. |
| `2A:C9FA` | `9A D7 08` | encoded | `08:D79A` | `2A:C9F9` | Check weapon contact. |
| `2A:CA16` | `11 A8 2A` | encoded | `2A:A811` | `2A:CA15` | Clear the installed terrain patch. |
| `2A:CA1C` | `F5 DF 08` | encoded | `08:DFF5` | `2A:CA1B` | Receiver updates omit both control bridges. |
| `2A:CA20` | `1E CB` | `2A` | `2A:CB1E` | `2A:CA1F` | Receiver updates omit both control bridges. |
| `2A:CA23` | `F0 E0 08` | encoded | `08:E0F0` | `2A:CA22` | Receiver updates omit both control bridges. |
| `2A:CA27` | `59 D8 00` | encoded | `00:D859` | `2A:CA26` | Go to the camera check without updating duration. |
| `2A:C923` | `E3 D9 00` | encoded | `00:D9E3` | `2A:C922` | Integrate horizontal motion. |
| `2A:C931` | `D2 CA` | `2A` | `2A:CAD2` | `2A:C930` | Overshoot clamps the integer coordinate and selects pause or lock without ticking. |
| `2A:C936` | `F4 CA` | `2A` | `2A:CAF4` | `2A:C935` | Restore byte A and tail-jump to advance. |
| `2A:C949` | `E3 D9 00` | encoded | `00:D9E3` | `2A:C948` | Leftward crossing. |
| `2A:C957` | `D2 CA` | `2A` | `2A:CAD2` | `2A:C956` | Completion bypasses the tick. |
| `2A:C95C` | `F4 CA` | `2A` | `2A:CAF4` | `2A:C95B` | Advance via the adjacent bridge. |
| `2A:C971` | `19 D9 00` | encoded | `00:D919` | `2A:C970` | Apply gravity, then advance position. |
| `2A:C97F` | `D2 CA` | `2A` | `2A:CAD2` | `2A:C97E` | Overshoot clamps integer Y and bypasses the tick. |
| `2A:C984` | `F4 CA` | `2A` | `2A:CAF4` | `2A:C983` | Advance once. |
| `2A:C996` | `2A CA` | `2A` | `2A:CA2A` | `2A:C995` | The eighth goes directly to the next command. |
| `2A:C999` | `F4 CA` | `2A` | `2A:CAF4` | `2A:C998` | No change of selector. |
| `2A:CA51` | `F9 CA` | `2A` | `2A:CAF9` | `2A:CA50` | The receiver call returns M8 X16 on both success and failure. |
| `2A:CA67` | `11 A8 2A` | encoded | `2A:A811` | `2A:CA66` | Issue the terrain operation even if allocation failed. PHP/PLP preserves M16 X16. |
| `2A:CAAE` | `11 A8 2A` | encoded | `2A:A811` | `2A:CAAD` | Run the next terrain operation. No extra tick or selection. |
| `2A:CAB7` | `F9 CA` | `2A` | `2A:CAF9` | `2A:CAB6` | A full pool does not prevent retirement. |
| `2A:CACE` | `11 A8 2A` | encoded | `2A:A811` | `2A:CACD` | Run the final terrain operation. |
| `2A:CAFA` | `E5 DA 00` | encoded | `00:DAE5` | `2A:CAF9` | Scan the type 3 pool. Both paths here use X16 before and after the allocation. |
| `2A:CB0D` | `C9 E2 08` | encoded | `08:E2C9` | `2A:CB0C` | Create a separate breakable receiver. |
| `2A:CB18` | `D4 E2 08` | encoded | `08:E2D4` | `2A:CB17` | Copy integer origin using M16 X16. |
| `2F:A10E` | `4F CF 2F` | encoded | `2F:CF4F` | `08:C6A5` | Three-byte group pointer. $08:C6A5 reads the word, $08:C6AD reads its bank. |
| `08:C6A6` | `00 A0 2F` | encoded | `2F:A000` | `08:C6A5` | Long indexed directory operand. X is three times the group. |
| `08:C6AE` | `02 A0 2F` | encoded | `2F:A002` | `08:C6AD` | Long indexed directory operand. X is three times the group. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:CAEF

Shared bank-$2A selector bridge.

```asm
; Source    M   X   Instruction       Interpretation
2A:CAEF   8   8   JSL $08C690       ; JSL $08:C690 consumes the selector in low A and the group in D+$16. Its full operand is $90 $C6 $08.
2A:CAF3   8   8   RTS               ; RTS after the inner RTL. JSR callers resume locally. The JMP caller reuses the action dispatcher's return to $2A:C899.
```

### 2A:CAF4

Adjacent one-tick bridge.

```asm
; Source    M   X   Instruction       Interpretation
2A:CAF4   8   8   JSL $08C673       ; JSL $08:C673 uses the existing duration, marker and cursor.
2A:CAF8   8   8   RTS               ; RTS to the outstanding bank-local JSR. All six documented tick sites use JMP.
```

### 08:C690

Select a control record using the caller's D.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP               ; Save P, including carry and the M/X width bits.
08:C691   8   8   PHB               ; Save the original data bank.
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Write word A to absolute scratch. Only its low byte selects the sequence.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF        ; Isolate the group from the adjacent byte.
08:C69C  16  16   STA $000C         ; Store a zero-extended copy for multiplication by three.
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX               ; Group $5A gives X=$010E, truncated to $0E by the loader.
08:C6A5  16  16   LDA $2FA000,X     ; Read group base $CF4F from $2F:A10E.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the same entry's bank byte at $2F:A110.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Use DB=$2F for the indirect reads.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF        ; Discard the hidden accumulator byte from entry.
08:C6BB  16  16   ASL A             ; Double the selector. A zero-extended byte shifted once guarantees carry clear.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Offsets $000A and $000F at $2F:CF4F and $2F:CF51 select records $CF59 and $CF5E.
08:C6BF  16  16   ADC $14           ; Add base modulo 65536. TAY and LDA preserve the clear carry.
```

### 08:C673

Tick variant with the same return convention.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP               ; Save P and then DB.
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement +$13 as a byte. An initial zero would wrap to $FF.
08:C679   8   8   BNE $08:C6D8      ; Leave the record intact unless the decrement reached zero.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB               ; Expiry always uses bank $2F.
08:C67F   8   8   REP #$21          ; Set word A and clear carry for the three-byte stride.
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Advance past the current record.
08:C686  16   8   LDY $0F           ; Load the old flags byte using Y8.
08:C688  16   8   BPL $08:C6C1      ; A clear sign bit takes the next record directly.
08:C68A  16   8   STA $14           ; For a marker, take the address of the following displacement word.
08:C68C  16   8   ADC ($14)         ; Add the displacement relative to its own address. Carry from +3 is clear for these paths.
08:C68E  16   8   BRA $08:C6C1      ; Load the resulting record now.
```

### 08:C6C1

Common loader and status restoration.

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; Record cursor in the active bank. The tick path arrives with X8 and selection with X16.
08:C6C3  16  16   SEP #$30          ; Switch to byte A and indexes, truncating the high bytes of X and Y.
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Reload the duration at +$13.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Copy the record flags to +$0F for tests on later calls.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17           ; Copy the third control byte.
08:C6D4   8   8   LDA #$80          ; Low A ends at $80, Y at two. TSB modifies the actor byte rather than A.
08:C6D6   8   8   TSB $17           ; Force its high bit. The original P is restored afterward.
08:C6D8   8   8   PLB               ; Restore DB, also the early exit for a nonexpired tick.
08:C6D9   8   8   PLP               ; Restore the caller's status including N, Z, V, C, M and X.
```

### 08:C6DA

Inner long return.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Return to $2A:CAF3 or $2A:CAF8 in M8 X8. No contact or completion status is returned in carry.
```

### 80:D1C1

Type 3 ordinary object traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Start at $0D18.
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30          ; SEP #$30 ensures byte registers before ID dispatch.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; Only occupied slots reach the ordinary dispatcher.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8        ; Fifteen slots spaced by $40, ending before $10D8.
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D1E3

Restricted traversal width evidence.

```asm
; Source    M   X   Instruction       Interpretation
80:D1E3   8   8   REP #$20
80:D1E5  16   8   LDA #$0D18
80:D1E8  16   8   TCD
80:D1E9  16   8   SEP #$30          ; Use the same M8 X8 convention.
80:D1EB   8   8   LDA $00
80:D1ED   8   8   BEQ $80:D1FE
80:D1EF   8   8   BPL $80:D1F6      ; Only negative occupancy can enter logic here.
80:D1F1   8   8   JSR $D21B         ; Enter the common ID path without the position copy.
80:D1F4   8   8   BRA $80:D1FE
```

### 80:D211

Dispatch by actor ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; Restore byte A after position copying. X remains byte.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:D221   8   8   LDA $0A           ; ID $39 is doubled to $72.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The table beginning at $80:FB8E is indexed in program bank $80.
```

### 80:FD77

Actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD77   8   8   JSL $2AC807       ; Call the role selector with D at the current type 3 record.
80:FD7B   8   8   RTS               ; Return to the scan.
```

### 2A:C807

Choose moving or installed role.

```asm
; Source    M   X   Instruction       Interpretation
2A:C807   8   8   LDA $0B
2A:C809   8   8   BPL $2A:C80E      ; A nonnegative placement byte selects the moving body.
2A:C80B   8   8   JMP $C9C3         ; Bit 7 selects the installed receiver. A successful receiver request stores $80.
```

### 2A:C80E

Moving role lifetime.

```asm
; Source    M   X   Instruction       Interpretation
2A:C80E   8   8   LDX $01
2A:C810   8   8   JMP ($C813,X)     ; Use unscaled even offsets 0, 2 and 4.
```

### 2A:C819

Moving body's initial selector-zero call.

```asm
; Source    M   X   Instruction       Interpretation
2A:C819   8   8   JSL $00DA22       ; Set active lifetime and group through the shared type 3 initializer.
2A:C81D   8   8   LDA #$04
2A:C81F   8   8   STA $12
2A:C821   8   8   STZ $36
2A:C823   8   8   LDA #$14
2A:C825   8   8   STA $27           ; Start this route with 20 HP.
2A:C827   8   8   REP #$30
2A:C829  16  16   STZ $37
2A:C82B  16  16   LDA #$0040
2A:C82E  16  16   STA $1E
2A:C830  16  16   LDA $0B
2A:C832  16  16   AND #$007F        ; Low seven parameter bits are route ordinals.
2A:C835  16  16   ASL A
2A:C836  16  16   TAX
2A:C837  16  16   LDA $D182,X       ; Read a displacement from $06:D182 plus twice the ordinal.
2A:C83A  16  16   TAX
2A:C83B  16  16   LDA $D182,X       ; Reuse the base plus that displacement to obtain the starting coordinates.
2A:C83E  16  16   STA $05
2A:C840  16  16   STA $002C
2A:C843  16  16   LDA $D184,X
2A:C846  16  16   BPL $2A:C84A      ; A set Y sign bit marks the initial block breakable.
2A:C848  16  16   INC $36
2A:C84A  16  16   AND #$7FFF
2A:C84D  16  16   STA $08
2A:C84F  16  16   STA $002E
2A:C852  16  16   LDA #$D164
2A:C855  16  16   STA $20
2A:C857  16  16   TXA
2A:C858  16  16   CLC
2A:C859  16  16   ADC #$0004
2A:C85C  16  16   STA $37           ; Save the cursor after both coordinate words.
2A:C85E  16  16   SEP #$30          ; Both widths now byte.
2A:C860   8   8   LDA $36
2A:C862   8   8   BEQ $2A:C86C      ; Only a breakable body changes the attribute bits here.
2A:C864   8   8   LDA $11
2A:C866   8   8   AND #$F1
2A:C868   8   8   ORA #$0A
2A:C86A   8   8   STA $11
2A:C86C   8   8   LDA #$01
2A:C86E   8   8   JSL $2AA811       ; Terrain service restores incoming D, DB and P.
2A:C872   8   8   LDA #$00
2A:C874   8   8   JSR $CAEF         ; A=0. The local JSR returns here to the next instruction after initializing the cursor.
2A:C877   8   8   JML $00D859       ; Submit for the camera check without a tick.
```

### 00:DA22

Common type 3 initializer establishes the selector group.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Set lifetime two.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Byte X becomes twice (ID - 1). For $39 the offset is $70.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; Under normal stage DB=$06, $06:A3BD gives group $5A.
00:DA32   8   8   STA $16           ; Save the group at +$16.
00:DA34   8   8   LDA $A34E,X
00:DA37   8   8   TAX               ; The next table byte indexes separate WRAM arrays.
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11
00:DA44   8   8   STZ $30           ; Clear the local status field.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Clear motion words while leaving health at +$27 alone.
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20          ; Return with byte A. Indexes stayed byte.
00:DA50   8   8   RTL
```

### 2A:C87B

Moving role precondition before the action dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
2A:C87B   8   8   LDA $0B
2A:C87D   8   8   CMP #$07
2A:C87F   8   8   BCS $2A:C88A      ; Ordinals seven or greater bypass the early exit test.
2A:C881   8   8   JSR $CB5C         ; Read carry from the integer X comparison.
2A:C884   8   8   BCC $2A:C88A      ; Carry clear permits the action.
2A:C886   8   8   JML $00DB5C       ; At or beyond the exit, clear the slot.
```

### 2A:C88A

An action JSR supplies the return frame for both local bridges.

```asm
; Source    M   X   Instruction       Interpretation
2A:C88A   8   8   STZ $2C
2A:C88C   8   8   JSL $08CC7F
2A:C890   8   8   JSL $08D651       ; Player contact precedes action selection.
2A:C894   8   8   LDX $02
2A:C896   8   8   JSR ($C8DC,X)     ; Dispatch even action offsets in byte X. A tail JMP inside an action still returns to $C899.
2A:C899   8   8   LDA $36           ; Read the post-action breakable flag. No branch depends on the selector helper's register results.
2A:C89B   8   8   BEQ $2A:C8B6      ; Solid body skips weapon processing.
2A:C89D   8   8   JSL $08D79A
2A:C8A1   8   8   BEQ $2A:C8B6
2A:C8A3   8   8   BPL $2A:C8B6      ; Only a negative hit result follows the destruction path.
2A:C8A5   8   8   LDA #$04
2A:C8A7   8   8   STA $01           ; Select retirement on a lethal result.
2A:C8A9   8   8   LDA #$01
2A:C8AB   8   8   JSL $08DFF5
2A:C8AF   8   8   JSR $CB1E
2A:C8B2   8   8   JML $08E0F0
```

### 2A:C8B6

Normal continuation after action and weapon processing.

```asm
; Source    M   X   Instruction       Interpretation
2A:C8B6   8   8   LDA $2C
2A:C8B8   8   8   LSR A
2A:C8B9   8   8   BCC $2A:C8BF      ; Conditional correction from contact bit zero.
2A:C8BB   8   8   JSL $08CD2E
2A:C8BF   8   8   LDA $02
2A:C8C1   8   8   BEQ $2A:C8D8      ; Action zero skips the damage check.
2A:C8C3   8   8   LDA $0A03
2A:C8C6   8   8   ORA $0A04
2A:C8C9   8   8   AND #$03
2A:C8CB   8   8   CMP #$03
2A:C8CD   8   8   BNE $2A:C8D8      ; Only a masked value of three triggers the player damage call.
2A:C8CF   8   8   LDA #$7F
2A:C8D1   8   8   STA $09FE
2A:C8D4   8   8   JSL $08DBE4
2A:C8D8   8   8   JML $00D859       ; Camera handling is separate from the timer service.
```

### 2A:C8EC

Action zero waits for the ordinal threshold.

```asm
; Source    M   X   Instruction       Interpretation
2A:C8EC   8   8   REP #$20
2A:C8EE  16   8   LDA $0B
2A:C8F0  16   8   AND #$007F
2A:C8F3  16   8   ASL A
2A:C8F4  16   8   TAX
2A:C8F5  16   8   LDA $D16E,X       ; Load the threshold with the doubled seven-bit ordinal.
2A:C8F8  16   8   CMP $09DD
2A:C8FB  16   8   SEP #$20
2A:C8FD   8   8   BCS $2A:C902      ; Equality keeps waiting. The intervening SEP preserves carry.
2A:C8FF   8   8   JMP $CA2A         ; Start the route only when player X is greater.
```

### 2A:C902

Wait return.

```asm
; Source    M   X   Instruction       Interpretation
2A:C902   8   8   RTS               ; No countdown is advanced here.
```

### 2A:C903

Action $0E provides the fifth selector site.

```asm
; Source    M   X   Instruction       Interpretation
2A:C903   8   8   LDA $0F
2A:C905   8   8   BPL $2A:C90F      ; When bit 7 of +$0F is clear, jump to the tick bridge.
2A:C907   8   8   LDA #$00
2A:C909   8   8   JSR $CAEF         ; A=0. JSR restores the initial sequence when the marker was already set.
2A:C90C   8   8   JMP $CA2A         ; After RTS, consume the next route control byte.
```

### 2A:C90F

Action $0E tick path.

```asm
; Source    M   X   Instruction       Interpretation
2A:C90F   8   8   JMP $CAF4         ; JMP $CAF4, returning to $C899.
```

### 2A:C99B

Action $0C first step.

```asm
; Source    M   X   Instruction       Interpretation
2A:C99B   8   8   LDX $03
2A:C99D   8   8   BNE $2A:C9B0      ; Nonzero step skips selection and tests the prior marker.
2A:C99F   8   8   INC $03           ; Advance +$03 only once.
2A:C9A1   8   8   LDA $0E
2A:C9A3   8   8   BEQ $2A:C9AB      ; Zero admission skips an optional service, still entering the same selector path.
2A:C9A5   8   8   LDA #$33
2A:C9A7   8   8   JSL $00851E
2A:C9AB   8   8   LDA #$01          ; Load selector one regardless of the optional call.
2A:C9AD   8   8   JMP $CAEF         ; Tail JMP $CAEF. There is no tick on this call. The final RTS resumes at $C899.
```

### 2A:C9B0

Action $0C subsequent steps.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9B0   8   8   LDA $0F
2A:C9B2   8   8   BPL $2A:C9BC      ; Test the current marker before decrement. Ten consecutive nonnegative tests advance the five unmarked records.
2A:C9B4   8   8   LDA #$00
2A:C9B6   8   8   JSR $CAEF         ; When negative, use A=0 to reset without advancing the marked record again.
2A:C9B9   8   8   JMP $CA2A         ; Consume the delimiter on this same call, after the local RTS.
```

### 2A:C9BC

Lock tick path.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9BC   8   8   JMP $CAF4         ; JMP $CAF4 advances only once and returns directly to $C899.
```

### 2A:C9BF

Shared terminal lifetime.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9BF   8   8   JML $00DB5C       ; Clear both moving bodies and installed receivers through the same service.
```

### 2A:C9C3

Installed role dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9C3   8   8   LDX $01
2A:C9C5   8   8   JMP ($C9C8,X)     ; Separate lifetime table, same even offsets.
```

### 2A:C9CE

Installed receiver's selector-zero call.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9CE   8   8   JSL $00DA22       ; Set group $5A through the same common header.
2A:C9D2   8   8   LDA $11
2A:C9D4   8   8   AND #$F1
2A:C9D6   8   8   ORA #$0A
2A:C9D8   8   8   STA $11
2A:C9DA   8   8   LDA #$04
2A:C9DC   8   8   STA $12
2A:C9DE   8   8   REP #$20
2A:C9E0  16   8   LDA #$D164
2A:C9E3  16   8   STA $20
2A:C9E5  16   8   SEP #$20          ; Restore byte A. X stayed byte.
2A:C9E7   8   8   LDA #$00
2A:C9E9   8   8   JSR $CAEF         ; Initialize selector zero and return to the following JML.
2A:C9EC   8   8   JML $00D859       ; Perform the camera test. No countdown tick here.
```

### 2A:C9F0

Receiver exit check.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9F0   8   8   JSR $CB5C         ; Test player X without the moving role's ordinal exemption.
2A:C9F3   8   8   BCC $2A:C9F9
2A:C9F5   8   8   JML $00DB5C       ; Release at or beyond $0E20.
```

### 2A:C9F9

Receiver updates omit both control bridges.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9F9   8   8   JSL $08D79A       ; Check weapon contact.
2A:C9FD   8   8   BEQ $2A:CA26
2A:C9FF   8   8   BPL $2A:CA26      ; Negative result selects destruction. Zero and positive results just go to the camera helper.
2A:CA01   8   8   LDA #$04
2A:CA03   8   8   STA $01           ; Mark lifetime four.
2A:CA05   8   8   REP #$20
2A:CA07  16   8   LDA $05
2A:CA09  16   8   STA $002C
2A:CA0C  16   8   LDA $08
2A:CA0E  16   8   STA $002E
2A:CA11  16   8   SEP #$20
2A:CA13   8   8   LDA #$01
2A:CA15   8   8   JSL $2AA811       ; Clear the installed terrain patch.
2A:CA19   8   8   LDA #$01
2A:CA1B   8   8   JSL $08DFF5
2A:CA1F   8   8   JSR $CB1E
2A:CA22   8   8   JML $08E0F0
```

### 2A:CA26

Receiver survives.

```asm
; Source    M   X   Instruction       Interpretation
2A:CA26   8   8   JML $00D859       ; Go to the camera check without updating duration.
```

### 2A:CB5C

Shared exit predicate.

```asm
; Source    M   X   Instruction       Interpretation
2A:CB5C   8   8   REP #$20
2A:CB5E  16   8   LDA $09DD
2A:CB61  16   8   CMP #$0E20        ; Carry set exactly when player X is at least $0E20.
2A:CB64  16   8   SEP #$20          ; SEP #$20 preserves the comparison's carry.
2A:CB66   8   8   RTS
```

### 2A:C912

Rightward setup.

```asm
; Source    M   X   Instruction       Interpretation
2A:C912   8   8   LDX $03
2A:C914   8   8   BNE $2A:C922      ; Only an existing step integrates motion.
2A:C916   8   8   INC $03
2A:C918   8   8   REP #$20
2A:C91A  16   8   LDA #$0280
2A:C91D  16   8   STA $1A           ; Set +$0280 in 8.8 units. No tick on setup.
2A:C91F  16   8   SEP #$20
2A:C921   8   8   RTS
```

### 2A:C922

Rightward crossing.

```asm
; Source    M   X   Instruction       Interpretation
2A:C922   8   8   JSL $00D9E3       ; Integrate horizontal motion.
2A:C926   8   8   REP #$20
2A:C928  16   8   LDA $33
2A:C92A  16   8   CMP $05
2A:C92C  16   8   BCS $2A:C933      ; While target >= integer X, including equality, proceed to an ordinary tick.
2A:C92E  16   8   STA $05
2A:C930  16   8   JMP $CAD2         ; Overshoot clamps the integer coordinate and selects pause or lock without ticking.
```

### 2A:C933

Rightward continuation.

```asm
; Source    M   X   Instruction       Interpretation
2A:C933  16   8   SEP #$20
2A:C935   8   8   JMP $CAF4         ; Restore byte A and tail-jump to advance.
```

### 2A:C938

Leftward setup.

```asm
; Source    M   X   Instruction       Interpretation
2A:C938   8   8   LDX $03
2A:C93A   8   8   BNE $2A:C948      ; An existing step branches to motion.
2A:C93C   8   8   INC $03
2A:C93E   8   8   REP #$20
2A:C940  16   8   LDA #$FD80
2A:C943  16   8   STA $1A           ; Signed velocity -$0280. No tick on setup.
2A:C945  16   8   SEP #$20
2A:C947   8   8   RTS
```

### 2A:C948

Leftward crossing.

```asm
; Source    M   X   Instruction       Interpretation
2A:C948   8   8   JSL $00D9E3
2A:C94C   8   8   REP #$20
2A:C94E  16   8   LDA $33
2A:C950  16   8   CMP $05
2A:C952  16   8   BCC $2A:C959      ; Target < X continues motion. Reaching equality already completes the leg.
2A:C954  16   8   STA $05
2A:C956  16   8   JMP $CAD2         ; Completion bypasses the tick.
```

### 2A:C959

Leftward continuation.

```asm
; Source    M   X   Instruction       Interpretation
2A:C959  16   8   SEP #$20
2A:C95B   8   8   JMP $CAF4         ; Advance via the adjacent bridge.
```

### 2A:C95E

Shared vertical setup.

```asm
; Source    M   X   Instruction       Interpretation
2A:C95E   8   8   LDX $03
2A:C960   8   8   BNE $2A:C970      ; An existing step branches to the velocity helper.
2A:C962   8   8   INC $03
2A:C964   8   8   REP #$20
2A:C966  16   8   STZ $1A
2A:C968  16   8   LDA #$FE00
2A:C96B  16   8   STA $1C           ; Initial native vy = -$0200. No tick on setup.
2A:C96D  16   8   SEP #$20
2A:C96F   8   8   RTS
```

### 2A:C970

Vertical crossing.

```asm
; Source    M   X   Instruction       Interpretation
2A:C970   8   8   JSL $00D919       ; Apply gravity, then advance position.
2A:C974   8   8   REP #$20
2A:C976  16   8   LDA $33
2A:C978  16   8   CMP $08
2A:C97A  16   8   BCS $2A:C981      ; Target >= Y permits a tick including equality.
2A:C97C  16   8   STA $08
2A:C97E  16   8   JMP $CAD2         ; Overshoot clamps integer Y and bypasses the tick.
```

### 2A:C981

Vertical continuation.

```asm
; Source    M   X   Instruction       Interpretation
2A:C981  16   8   SEP #$20
2A:C983   8   8   JMP $CAF4         ; Advance once.
```

### 2A:C986

Pause entry.

```asm
; Source    M   X   Instruction       Interpretation
2A:C986   8   8   LDX $03
2A:C988   8   8   BNE $2A:C991      ; Only a nonzero step decrements the pause.
2A:C98A   8   8   INC $03
2A:C98C   8   8   LDA #$08
2A:C98E   8   8   STA $35           ; Set eight and return, without an advance.
2A:C990   8   8   RTS
```

### 2A:C991

Pause continuation.

```asm
; Source    M   X   Instruction       Interpretation
2A:C991   8   8   DEC $35
2A:C993   8   8   BNE $2A:C998      ; Seven nonzero decrements go to the tick bridge.
2A:C995   8   8   JMP $CA2A         ; The eighth goes directly to the next command.
```

### 2A:C998

Pause tick.

```asm
; Source    M   X   Instruction       Interpretation
2A:C998   8   8   JMP $CAF4         ; No change of selector.
```

### 2A:CAD2

Classify the next route byte on motion completion.

```asm
; Source    M   X   Instruction       Interpretation
2A:CAD2  16   8   SEP #$20          ; The three arrival branches enter with word A and byte indexes.
2A:CAD4   8   8   REP #$10
2A:CAD6   8  16   LDX $37
2A:CAD8   8  16   LDA $D182,X       ; Read the next byte with the word cursor.
2A:CADB   8  16   SEP #$10
2A:CADD   8   8   BMI $2A:CAE8      ; High bit marks a terminal delimiter.
2A:CADF   8   8   BEQ $2A:CAE8      ; Zero marks an intermediate delimiter. Both choose lock.
2A:CAE1   8   8   LDA #$0A
2A:CAE3   8   8   STA $02           ; Positive commands choose pause before the next movement.
2A:CAE5   8   8   STZ $03           ; Clear the pause step.
2A:CAE7   8   8   RTS
```

### 2A:CAE8

Schedule lock.

```asm
; Source    M   X   Instruction       Interpretation
2A:CAE8   8   8   LDA #$0C
2A:CAEA   8   8   STA $02           ; Install $0C and reset the step. The selector bridge runs on the next action call.
2A:CAEC   8   8   STZ $03
2A:CAEE   8   8   RTS
```

### 2A:CA2A

Read the pending control after a gate, pause or marker.

```asm
; Source    M   X   Instruction       Interpretation
2A:CA2A   8   8   REP #$10
2A:CA2C   8  16   LDX $37           ; Use X16 for the route displacement.
2A:CA2E   8  16   LDA $D182,X
2A:CA31   8  16   BMI $2A:CAB2      ; A negative byte terminates the route.
2A:CA33   8  16   BEQ $2A:CA4A      ; Zero replaces the block.
2A:CA35   8  16   STA $02           ; Otherwise install the new action and clear its step.
2A:CA37   8  16   STZ $03
2A:CA39   8  16   REP #$20
2A:CA3B  16  16   LDA $D183,X
2A:CA3E  16  16   STA $33           ; Read the target in word mode.
2A:CA40  16  16   TXA
2A:CA41  16  16   CLC
2A:CA42  16  16   ADC #$0003
2A:CA45  16  16   STA $37           ; Move forward by three.
2A:CA47  16  16   SEP #$30          ; Return to byte widths.
2A:CA49   8   8   RTS
```

### 2A:CA4A

Intermediate delimiter after selector zero is restored.

```asm
; Source    M   X   Instruction       Interpretation
2A:CA4A   8  16   INX               ; Skip delimiter with X16.
2A:CA4B   8  16   LDA $36
2A:CA4D   8  16   BEQ $2A:CA54      ; Only breakable blocks request a receiver.
2A:CA4F   8  16   PHX
2A:CA50   8  16   JSR $CAF9         ; The receiver call returns M8 X16 on both success and failure.
2A:CA53   8  16   PLX               ; Recover the saved route cursor.
2A:CA54   8  16   STZ $36
2A:CA56   8  16   REP #$20
2A:CA58  16  16   LDA $05
2A:CA5A  16  16   STA $002C
2A:CA5D  16  16   LDA $08
2A:CA5F  16  16   STA $002E
2A:CA62  16  16   PHX
2A:CA63  16  16   LDA #$0002
2A:CA66  16  16   JSL $2AA811       ; Issue the terrain operation even if allocation failed. PHP/PLP preserves M16 X16.
2A:CA6A  16  16   PLX
2A:CA6B  16  16   LDA $D182,X
2A:CA6E  16  16   STA $05
2A:CA70  16  16   STA $22           ; Reset current and previous integer X.
2A:CA72  16  16   STA $002C
2A:CA75  16  16   LDA $D184,X
2A:CA78  16  16   BPL $2A:CA7C
2A:CA7A  16  16   INC $36           ; The word increment sets the low flag byte. The overlapping cursor byte is rewritten at $CAA7.
2A:CA7C  16  16   AND #$7FFF
2A:CA7F  16  16   STA $08
2A:CA81  16  16   STA $24           ; Likewise for Y.
2A:CA83  16  16   STA $002E
2A:CA86  16  16   SEP #$20
2A:CA88   8  16   LDA $D186,X
2A:CA8B   8  16   STA $02           ; Start the replacement's first action immediately.
2A:CA8D   8  16   STZ $03
2A:CA8F   8  16   LDA $36
2A:CA91   8  16   BEQ $2A:CA9B
2A:CA93   8  16   LDA $11
2A:CA95   8  16   AND #$F1
2A:CA97   8  16   ORA #$0A
2A:CA99   8  16   STA $11
2A:CA9B   8  16   REP #$20
2A:CA9D  16  16   LDA $D187,X
2A:CAA0  16  16   STA $33
2A:CAA2  16  16   TXA
2A:CAA3  16  16   CLC
2A:CAA4  16  16   ADC #$0007
2A:CAA7  16  16   STA $37           ; Consume the next header and first command.
2A:CAA9  16  16   SEP #$30          ; Resume byte widths.
2A:CAAB   8   8   LDA #$01
2A:CAAD   8   8   JSL $2AA811       ; Run the next terrain operation. No extra tick or selection.
2A:CAB1   8   8   RTS
```

### 2A:CAB2

Terminal delimiter after selector zero is restored.

```asm
; Source    M   X   Instruction       Interpretation
2A:CAB2   8  16   LDA $36
2A:CAB4   8  16   BEQ $2A:CAB9      ; Solid blocks skip detached receiver creation.
2A:CAB6   8  16   JSR $CAF9         ; A full pool does not prevent retirement.
2A:CAB9   8  16   LDA #$04
2A:CABB   8  16   STA $01           ; Select lifetime four.
2A:CABD   8  16   REP #$20
2A:CABF  16  16   LDA $05
2A:CAC1  16  16   STA $002C
2A:CAC4  16  16   LDA $08
2A:CAC6  16  16   STA $002E
2A:CAC9  16  16   SEP #$30          ; Restore byte widths.
2A:CACB   8   8   LDA #$02
2A:CACD   8   8   JSL $2AA811       ; Run the final terrain operation.
2A:CAD1   8   8   RTS
```

### 2A:CAF9

Create a separate breakable receiver.

```asm
; Source    M   X   Instruction       Interpretation
2A:CAF9   8  16   JSL $00DAE5       ; Scan the type 3 pool. Both paths here use X16 before and after the allocation.
2A:CAFD   8  16   BNE $2A:CB1B      ; Failure leaves the caller to finish its stage update.
2A:CAFF   8  16   INC $0000,X
2A:CB02   8  16   LDA #$39
2A:CB04   8  16   STA $000A,X       ; Reuse ID $39.
2A:CB07   8  16   LDA #$80
2A:CB09   8  16   STA $000B,X       ; Role $80 dispatches to $C9C3.
2A:CB0C   8  16   JSL $08E2C9
2A:CB10   8  16   LDA $27
2A:CB12   8  16   STA $0027,X       ; Copy remaining health. The receiver initializes its own sequence when first dispatched.
2A:CB15   8  16   REP #$20
2A:CB17  16  16   JSL $08E2D4       ; Copy integer origin using M16 X16.
```

### 2A:CB1B

Leave the allocation helper.

```asm
; Source    M   X   Instruction       Interpretation
2A:CB1B  16  16   SEP #$20          ; Success arrives M16, failure M8. The return is M8 X16.
2A:CB1D   8  16   RTS
```

### 00:DAE5

Type 3 allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8  16   REP #$30
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; The first zero activity and lifetime word returns with Z set.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; Search the same 15 slots by $40.
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Failure returns one with Z clear.
00:DAFE   8  16   RTL
```

### 00:DAFF

Successful slot return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP #$22 sets byte A and Z without changing X16.
00:DB01   8  16   RTL
```

### 2A:A811

Terrain helper entry, relevant to the widths seen by selector callers.

```asm
; Source    M   X   Instruction       Interpretation
2A:A811   8   8   PHP               ; Save P before forcing byte widths.
2A:A812   8   8   SEP #$30
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A
2A:A819   8   8   TAY
2A:A81A   8   8   PHD               ; Preserve D and DB, then use DB=$04 and D=0.
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD
```

### 2A:A8EB

Terrain helper width restoration.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore DB and D.
2A:A8EC  16  16   PLD
2A:A8ED  16  16   PLP               ; Restore caller P at the common return.
```

### 2A:A8EE

Terrain return.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; At $2A:C872 the caller is M8 X8. The $2A:CA66 caller instead resumes in M16 X16.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-installer.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `XSharp.Enemies.X2/Enemies/Functional/Installer.cs`
- `XSharp.Enemies.X2/Enemies/Functional/InstallerMotion.cs`
- `XSharp.Tests/X2InstallerReviewTests.cs`

## Open questions

- All ten native placements are stage 05 type 3 ID $39 with parameters 0..9. The 27 blocks contain 42 movement commands, all $02, $04 or $08. The extra $2A:C909 call is executable code behind action $0E, but no route command or local action write reviewed here selects $0E. Its execution during gameplay remains unconfirmed.
- The StartLock branch in InstallerMotion initializes a managed counter. Locking advances through values 1..10 and hands off on 11, matching the marker boundary. X2InstallerReviewTests checks the first route's ten follow-ups and replacement call. This is source review and a static control-table walk. The tests were not run.
- Installer.SyncBody disables automatic animation and exposes a phase-based frame. Its constant idle output does not establish matching raw countdowns or cursor words. The search in HunterBaseStudio's Mmx2Profile found no dedicated selector or Installer address symbol.
- Installer.UpdateController creates host entities on replacement according to a general capacity check. The ROM only requests the additional actor for a breakable block and continues on pool exhaustion. Final installation uses host Installed state versus native moving-slot retirement. Timing under allocation pressure and offscreen transitions was not replayed.
