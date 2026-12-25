# X3 — Selective slot cleanup at doors, Ride Armor stations and capsules

Static inspection of the pinned X3 USA ROM. The door calls two extra pool reset routines before the cleanup it shares with the Ride Armor station. The common service resets nine records unconditionally, preserves three type IDs in a second group of twelve and acts only on status $88 among forty more records. For these last matches it writes the object's integer X to scroll X plus 384. The camera is read only. Capsule entry $04:D4BF preserves $1F45 while door and station entry $04:D4C9 clears it. Both entries reload a player limit, clear selected transients and restore the caller's direct page. Both force M and X to 8 bits on return. All calls below go directly to ROM code. Bank $06 is the assumed actor data bank for low RAM mirrors and $B380, with no DB change in this service.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM mirror | $0000 | 2 | Shared scratch word. Station centering initially stores the integer X target. The cleanup prologue then overwrites it with 0 to clear $1F45 or 1 to retain it. Only the low byte is later tested. | `04:D24E`, `04:D278`, `04:D27E`, `04:D294`, `04:D29A`, `04:D4C4`, `04:D4CB`, `04:D560` |
| Low RAM mirror | $0D18 | 960 | Door-only first pass in the shown callers. Fifteen $40-byte records end just before $10D8. Word clears at +$00, +$02, +$27 and +$0E. | `04:D396`, `04:D399`, `04:D39C`, `04:D39F`, `04:D3A2`, `04:D3AB` |
| Low RAM mirror | $1318 | 512 | Door-only second pass in the shown callers. Eight $40-byte records ending before $1518. Word clears at +$00, +$02 and +$0E. | `04:D4A5`, `04:D4A8`, `04:D4AB`, `04:D4AE`, `04:D4B7` |
| Low RAM mirror | $10D8 | 576 | Nine $40-byte records ending before $1318. Each loses the words at +$00, +$02 and +$0E regardless of its previous content. | `04:D4CE`, `04:D4D1`, `04:D4D4`, `04:D4D7`, `04:D4E0` |
| Low RAM mirror | $0B48 | 384 | Twelve $20-byte records ending before $0CC8. Only records with ID 1, 7 or 4 retain all fields. | `04:D4E5`, `04:D4FD`, `04:D500`, `04:D503`, `04:D50C` |
| Record at $0B48 + $20 times index | +$0A | 1 | Unsigned ID, read through a word mask. The adjacent parameter byte cannot affect the exception test. | `04:D4E8`, `04:D4EB`, `04:D4EE`, `04:D4F3`, `04:D4F8` |
| Low RAM mirror | $1818 | 1280 | Forty $20-byte records ending before $1D18. A matching record loses words at +$00, +$02, +$0E and receives an integer X update. | `04:D511`, `04:D51F`, `04:D522`, `04:D525`, `04:D52F`, `04:D538` |
| Record at $1818 + $20 times index | +$00 | 1 | Exact unsigned status byte $88 selects a reset. The high byte of the loaded word is ignored. | `04:D514`, `04:D517`, `04:D51A`, `04:D51D` |
| Record at $1818 + $20 times index | +$05 | 2 | Little-endian integer X in pixels. For status $88 the new value is horizontal scroll plus $0180 modulo $10000. | `04:D52C`, `04:D52F` |
| Low RAM mirror | $1E5D | 2 | Horizontal scroll X in integer pixels. Used only as an input during the last record pass. | `04:D528` |
| Low RAM mirror | $1F5F | 1 | A byte of shared flags. The cleanup sets bit 6 without changing the remaining bits. | `04:D541` |
| Low RAM mirror | $1F45 | 1 | Entry-specific byte preserved by $04:D4BF and reset by $04:D4C9. This is the only store bypassed by the policy branch. | `04:D563`, `04:D565` |
| Player direct page $09D8 | +$33 | 1 | Selector at $0A0B. Unsigned division by two gives a byte index for the limit table. | `04:D549`, `04:D54B`, `03:D7A7` |
| ROM data bank $06 | $B380 | 10 | Ten sampled entries for the even selector range $00 through $12. In ascending selector order their byte values are 3, 2, 1, 1, 1, 1, 1, 2, 3 and 3. This is the reviewed prefix, not a proven upper bound. | `04:D54D` |
| Player direct page $09D8 | +$67 | 1 | Reloaded limit at $0A3F. The comparison at $04:A414 tests the value at +$35 against this byte. | `04:D550` |
| Player direct page $09D8 | +$35 | 1 | Counter at $0A0D cleared immediately after the limit reload and the +$63 reset. | `04:D554` |
| Player direct page $09D8 | +$A5 | 1 | Flags at $0A7D. Centering tests bit 4, the on-foot path clears bit 7, and cleanup independently clears bit 2. | `04:D253`, `04:D256`, `04:D266`, `04:D573` |
| Player direct page $09D8 | +$B0 | 2 | On-foot centering target at $0A88 and $0A89. The helper copies the original X value as consecutive low and high bytes before reusing scratch RAM. | `04:D27B`, `04:D281` |
| Vehicle record $0CC8 | +$0B | 1 | Flag byte at $0CD3. Bit 6 routes the target to the vehicle instead of the player. This vehicle lies outside the protected-ID scan. | `04:D25A`, `04:D25D`, `04:D50C` |
| Vehicle record $0CC8 | +$3C | 2 | Mounted centering target at $0D04 and $0D05, written low byte first. | `04:D297`, `04:D29D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:E126` | `94 D3 04` | encoded | `04:D394` | `01:E125` | Door's first long call clears the $0D18 group. |
| `01:E12A` | `A3 D4 04` | encoded | `04:D4A3` | `01:E129` | Door's second long call clears the $1318 group. |
| `01:E12E` | `C9 D4 04` | encoded | `04:D4C9` | `01:E12D` | Door's third call selects the common clear policy. |
| `03:D79E` | `4B D2 04` | encoded | `04:D24B` | `03:D79D` | Station centers the player or vehicle before reusing its scratch word. |
| `03:D7A2` | `C9 D4 04` | encoded | `04:D4C9` | `03:D7A1` | Station selects the same policy as the door. |
| `13:C209` | `BF D4 04` | encoded | `04:D4BF` | `13:C208` | Capsule opening enters ten bytes earlier to retain $1F45. |
| `13:C20D` | `91 C5` | `13` | `13:C591` | `13:C20C` | Tail jump to capsule hologram creation after the common cleanup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:E125

Observe the three door cleanup calls and the subsequent body writes.

```asm
; Source    M   X   Instruction       Interpretation
01:E125   8   8   JSL $04D394       ; Clear the first group of fifteen records before handling the other groups.
01:E129   8   8   JSL $04D4A3       ; Next clear the eight records starting at $1318.
01:E12D   8   8   JSL $04D4C9       ; Enter the shared service with the normal clear policy. The preceding helper ends in SEP #$30.
01:E131   8   8   LDA #$FF
01:E133   8   8   STA $00           ; The restored direct page lets this write reassert the door's own active status.
01:E135   8   8   LDA #$04
01:E137   8   8   STA $01           ; Schedule door opening state $04.
```

### 04:D394

First door call clears fifteen $40-byte records.

```asm
; Source    M   X   Instruction       Interpretation
04:D394   8   8   REP #$30          ; Select word transfers and word indexes.
04:D396  16  16   LDX #$0D18        ; First record at $0D18.
04:D399  16  16   STZ $0000,X       ; Clear status and main state.
04:D39C  16  16   STZ $0002,X       ; Clear both nested state bytes.
04:D39F  16  16   STZ $0027,X       ; Also clear bytes $27 and $28, unique to this pass among the three door calls.
04:D3A2  16  16   STZ $000E,X       ; Clear flags at $0E and $0F.
04:D3A5  16  16   TXA
04:D3A6  16  16   CLC
04:D3A7  16  16   ADC #$0040        ; Advance one $40-byte slot.
04:D3AA  16  16   TAX
04:D3AB  16  16   CMP #$10D8        ; The first excluded offset is $10D8. The last slot begins at $1098.
04:D3AE  16  16   BCC $04:D399      ; Repeat while the unsigned offset is below the limit.
04:D3B0  16  16   SEP #$30          ; Return both register widths to byte mode.
04:D3B2   8   8   RTL
```

### 04:D4A3

Second door call clears eight $40-byte records.

```asm
; Source    M   X   Instruction       Interpretation
04:D4A3   8   8   REP #$30          ; Use 16-bit registers for stores and strides.
04:D4A5  16  16   LDX #$1318        ; This group starts exactly at the end of the first shared cleanup group.
04:D4A8  16  16   STZ $0000,X       ; Zero the slot's first two bytes.
04:D4AB  16  16   STZ $0002,X       ; Clear offsets $02 and $03.
04:D4AE  16  16   STZ $000E,X       ; Clear offsets $0E and $0F, leaving $27 and $28 untouched.
04:D4B1  16  16   TXA
04:D4B2  16  16   CLC
04:D4B3  16  16   ADC #$0040        ; Advance one record.
04:D4B6  16  16   TAX
04:D4B7  16  16   CMP #$1518        ; Exclusive limit $1518 places the last record at $14D8.
04:D4BA  16  16   BCC $04:D4A8      ; Use unsigned less-than to continue.
04:D4BC  16  16   SEP #$30          ; Restore byte widths before the door calls the common service.
04:D4BE   8   8   RTL
```

### 03:D799

Establish station entry widths through a status-preserving call.

```asm
; Source    M   X   Instruction       Interpretation
03:D799   8   8   REP #$20          ; Only widen A. The station uses byte indexes here.
03:D79B  16   8   LDA $05           ; Take the station's integer X as a word.
03:D79D  16   8   JSL $04D24B       ; The centering helper saves P and restores it on both exits.
03:D7A1  16   8   JSL $04D4C9       ; Enter the same cleanup as the door, here with M=16 and X=8.
```

### 03:D7A5

Confirm byte operations after cleanup.

```asm
; Source    M   X   Instruction       Interpretation
03:D7A5   8   8   SEP #$20          ; The common cleanup already set both width flags. This additional SEP reiterates the byte accumulator.
03:D7A7   8   8   LDA $0A0B         ; Read the player selector as a single byte.
```

### 04:D24B

Verify how station centering passes the word target on the player path.

```asm
; Source    M   X   Instruction       Interpretation
04:D24B  16   8   PHP               ; Save the caller's status, including M and X.
04:D24C  16   8   REP #$20
04:D24E  16   8   STA $0000         ; Temporarily hold the integer target at absolute $0000.
04:D251  16   8   SEP #$30          ; Use byte operations for the branch tests and split target writes.
04:D253   8   8   LDA $0A7D
04:D256   8   8   BIT #$10          ; Only bit 4 of $0A7D is tested.
04:D258   8   8   BNE $04:D287      ; When set, return without writing either target pair.
04:D25A   8   8   BIT $0CD3         ; BIT copies the mounted flag in $0CD3 bit 6 into V.
04:D25D   8   8   BVS $04:D289      ; Use the vehicle path when V is set.
04:D25F   8   8   LDA #$E6
04:D261   8   8   STA $0A7B         ; Write the player request byte $E6.
04:D264   8   8   LDA #$80
04:D266   8   8   TRB $0A7D         ; Clear bit 7 while retaining the other bits.
04:D269   8   8   STA $0A46         ; Store $80 in the companion player field.
04:D26C   8   8   STZ $0A60         ; Clear $0A60.
04:D26F   8   8   INC $1F1D         ; Increment the byte at $1F1D.
04:D272   8   8   STZ $0A08         ; Reset the player field at $0A08.
04:D275   8   8   STZ $0A62         ; Clear $0A62 before assigning the target.
04:D278   8   8   LDA $0000
04:D27B   8   8   STA $0A88         ; Store the low target byte at $0A88.
04:D27E   8   8   LDA $0001
04:D281   8   8   STA $0A89         ; Store the high byte at $0A89.
04:D284   8   8   INC $1F4F         ; Increment the shared counter only on an issued request.
04:D287   8   8   PLP               ; Restore M=16 and X=8 for the station caller.
```

### 04:D288

Return with caller widths after PLP.

```asm
; Source    M   X   Instruction       Interpretation
04:D288  16   8   RTL               ; Station control resumes at $03:D7A1.
```

### 04:D289

Verify the alternate centering path for a mounted player.

```asm
; Source    M   X   Instruction       Interpretation
04:D289   8   8   INC $0CF8         ; Increment the byte in the vehicle record.
04:D28C   8   8   LDA #$26
04:D28E   8   8   STA $0CCA         ; Choose vehicle substate $26.
04:D291   8   8   STZ $0CCB         ; Clear its next state byte.
04:D294   8   8   LDA $0000
04:D297   8   8   STA $0D04         ; Copy the low target byte to $0D04.
04:D29A   8   8   LDA $0001
04:D29D   8   8   STA $0D05         ; Copy the high byte to $0D05.
04:D2A0   8   8   INC $1F4F         ; The same counter increments on the mounted request.
04:D2A3   8   8   PLP               ; Restore caller flags as on the player path.
```

### 04:D2A4

Return with restored widths on the mounted path.

```asm
; Source    M   X   Instruction       Interpretation
04:D2A4  16   8   RTL               ; Both player and vehicle paths return to the station with a word accumulator.
```

### 13:C1FE

The capsule uses the preserving entry before creating the hologram.

```asm
; Source    M   X   Instruction       Interpretation
13:C1FE   8   8   LDA $0F           ; Read capsule animation flags.
13:C200   8   8   BPL $13:C20F      ; With bit 7 clear, stay on the animation path.
13:C202   8   8   LDA #$06
13:C204   8   8   STA $02           ; Select the open phase.
13:C206   8   8   STZ $03           ; Reset its nested phase.
13:C208   8   8   JSL $04D4BF       ; Enter the same cleanup with a different policy for $1F45.
13:C20C   8   8   JMP $C591         ; Tail-call the hologram allocation path after restoring the capsule direct page.
```

### 04:D4BF

Preserve $1F45 for the capsule.

```asm
; Source    M   X   Instruction       Interpretation
04:D4BF   8   8   REP #$30          ; Widen A and the indexes for the shared loops.
04:D4C1  16  16   LDA #$0001
04:D4C4  16  16   STA $0000         ; Store a nonzero word in absolute scratch RAM, independent of the current actor direct page.
04:D4C7  16  16   BRA $04:D4CE      ; Skip the clear-policy prologue.
```

### 04:D4C9

Clear $1F45 for the door and Ride Armor station.

```asm
; Source    M   X   Instruction       Interpretation
04:D4C9   8   8   REP #$30          ; The door enters with byte registers. The station enters with a word accumulator. REP normalizes both cases.
04:D4CB  16  16   STZ $0000         ; Clear the entire scratch word. The station centering request has already copied its target if applicable.
```

### 04:D4CE

Unconditionally clear nine records, from $10D8 through $12D8.

```asm
; Source    M   X   Instruction       Interpretation
04:D4CE  16  16   LDX #$10D8        ; Begin at the exclusive end of the door's first group.
04:D4D1  16  16   STZ $0000,X       ; Clear the first two bytes even if the record is already inactive.
04:D4D4  16  16   STZ $0002,X       ; Zero both nested states.
04:D4D7  16  16   STZ $000E,X       ; Zero the flag pair at $0E and $0F.
04:D4DA  16  16   TXA
04:D4DB  16  16   CLC
04:D4DC  16  16   ADC #$0040        ; Each slot occupies $40 bytes.
04:D4DF  16  16   TAX
04:D4E0  16  16   CMP #$1318        ; The upper bound $1318 is excluded.
04:D4E3  16  16   BCC $04:D4D1      ; Loop while the unsigned next offset is below this bound.
```

### 04:D4E5

Protect three type IDs in a twelve-record group.

```asm
; Source    M   X   Instruction       Interpretation
04:D4E5  16  16   LDX #$0B48        ; Start a separate group at $0B48.
04:D4E8  16  16   LDA $000A,X       ; Read the word spanning the ID and the following byte.
04:D4EB  16  16   AND #$00FF        ; Keep just the ID at offset $0A. This loop never requires an active flag.
04:D4EE  16  16   CMP #$0001
04:D4F1  16  16   BEQ $04:D506      ; Skip all three clears for ID $01.
04:D4F3  16  16   CMP #$0007
04:D4F6  16  16   BEQ $04:D506      ; Also preserve ID $07.
04:D4F8  16  16   CMP #$0004
04:D4FB  16  16   BEQ $04:D506      ; ID $04 is the third exception.
04:D4FD  16  16   STZ $0000,X       ; Clear status and main state for all other IDs.
04:D500  16  16   STZ $0002,X       ; Clear both substate bytes.
04:D503  16  16   STZ $000E,X       ; Clear the flag word.
04:D506  16  16   TXA
04:D507  16  16   CLC
04:D508  16  16   ADC #$0020        ; Advance by $20 bytes even for a protected record.
04:D50B  16  16   TAX
04:D50C  16  16   CMP #$0CC8        ; Stop at $0CC8, the vehicle record itself. The last scanned slot is $0CA8.
04:D50F  16  16   BCC $04:D4E8      ; Compare as an unsigned offset.
```

### 04:D511

Select records by status and park their X coordinate to the right of the camera.

```asm
; Source    M   X   Instruction       Interpretation
04:D511  16  16   LDX #$1818        ; Forty slots start at $1818, spaced $20 bytes apart.
04:D514  16  16   LDA $0000,X       ; Read status and main state together.
04:D517  16  16   AND #$00FF        ; Discard the state byte before testing status.
04:D51A  16  16   CMP #$0088        ; Compare with exactly $88. A mask test for bits 7 and 3 would admit additional statuses.
04:D51D  16  16   BNE $04:D532      ; Skip every write for a nonmatching status.
04:D51F  16  16   STZ $0000,X       ; Deactivate the matched record and zero the main state.
04:D522  16  16   STZ $0002,X       ; Clear its two nested states.
04:D525  16  16   STZ $000E,X       ; Clear its two actor flag bytes.
04:D528  16  16   LDA $1E5D         ; Read the horizontal scroll position without changing it.
04:D52B  16  16   CLC               ; Discard carry from the comparison before addition.
04:D52C  16  16   ADC #$0180        ; Add 384 pixels, retaining the low 16 bits.
04:D52F  16  16   STA $0005,X       ; Write the integer X word after clearing the header. Fractional X and Y remain untouched.
04:D532  16  16   TXA
04:D533  16  16   CLC
04:D534  16  16   ADC #$0020        ; Advance by one record.
04:D537  16  16   TAX
04:D538  16  16   CMP #$1D18        ; The last base is $1CF8, two bytes of status fit before the $1D18 exclusive limit.
04:D53B  16  16   BCC $04:D514      ; Continue while the unsigned next offset remains below the limit.
```

### 04:D53D

Temporarily select the player direct page and reset the limit and several transient fields.

```asm
; Source    M   X   Instruction       Interpretation
04:D53D  16  16   SEP #$30          ; Switch to byte accumulator and byte indexes for all remaining stores.
04:D53F   8   8   LDA #$40
04:D541   8   8   TSB $1F5F         ; Set bit 6 of $1F5F while retaining the remaining bits.
04:D544   8   8   PHD               ; Save the calling actor's direct page on the stack.
04:D545   8   8   PEA $09D8         ; Push the player base as a literal word.
04:D548   8   8   PLD               ; Use $09D8 as D for the player field operations.
04:D549   8   8   LDA $33           ; Read the selector at $0A0B.
04:D54B   8   8   LSR A             ; Unsigned right shift divides the selector by two, dropping any low bit.
04:D54C   8   8   TAX
04:D54D   8   8   LDA $B380,X       ; Read one byte at DB:$B380 plus the halved selector. No bounds check is present.
04:D550   8   8   STA $67           ; Reload $0A3F, the limit compared to $0A0D at $04:A414.
04:D552   8   8   STZ $63           ; Clear $0A3B.
04:D554   8   8   STZ $35           ; Reset the compared count at $0A0D.
04:D556   8   8   STZ $7D           ; Clear $0A55.
04:D558   8   8   STZ $8D           ; Clear $0A65.
04:D55A   8   8   STZ $AA           ; Clear $0A82.
04:D55C   8   8   STZ $89           ; Clear $0A61.
04:D55E   8   8   STZ $C4           ; Clear $0A9C.
```

### 04:D560

Apply the entry policy and restore the caller's direct page.

```asm
; Source    M   X   Instruction       Interpretation
04:D560   8   8   LDA $0000         ; This read is absolute $0000. It still sees the policy word's low byte despite the change to D.
04:D563   8   8   BNE $04:D568      ; Nonzero selects the capsule entry and skips exactly one byte clear.
04:D565   8   8   STZ $1F45         ; Only the zero-policy path clears $1F45.
04:D568   8   8   STZ $1F32         ; Both paths clear $1F32.
04:D56B   8   8   STZ $1F64         ; Both clear $1F64.
04:D56E   8   8   STZ $1F35         ; Both clear $1F35.
04:D571   8   8   LDA #$04
04:D573   8   8   TRB $A5           ; Clear just bit 2 of player $0A7D.
04:D575   8   8   PLD               ; Restore the saved direct page. The caller's original M and X flags are not restored.
04:D576   8   8   RTL               ; Return in byte mode for A and both indexes.
```

## Sources

- `docs/bosses/review/x3-room-doors/Timing.md`
- `docs/parity/armor-capsules.md`
- `tools/parity/extract_x3_capsule_world.py`
- `XSharp/Engine/Entities/Objects/RideArmorStation.cs`

## Open questions

- Static paths only. No slot contents, movement timing, camera progression or exact frame of the reset were observed in a running game.
- The body of RideArmorStation.Begin starts a player or vehicle hold and selects the centering phase. It does not explicitly implement these pool scans. Equivalent behavior deeper in the engine and during a door transition remains unverified.
- DB $06 follows the existing X3 actor data convention. The installation of DB, the full valid range of the player selector, the role of each exempt type and the downstream meanings of the cleared flag bytes remain open.
- The low-byte comparison at $04:D51A is exact. Whether other statuses encode equivalent objects in unrelated subsystems is outside this path.
