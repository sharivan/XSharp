# X3 — Ride Armor weapon $22 pairs two timed routines around the $0CC8 record

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Ride Armor action $1A substates four and $0A can request weapon selector $22 through $03:9EE9. No stage event family directly indexes $F7A8. A zero variant tries once to allocate a second record, copies the selector, increments the new variant and starts its own update even if no slot is available. Both recalculate position from the same absolute coordinates. The two routes have separate counters, hold periods and bounds checks. With clean initial state and uninterrupted dispatch, primary release occurs on call 44 and secondary release on call 43, counting initialization as call one.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon record | +$00 | 1 | Status. A successful allocation increments zero to one. Positive status is skipped by the restricted command path. | `80:DBA7`, `80:DBC9`, `01:C798`, `02:D935`, `03:A5DD` |
| Weapon record | +$01 | 1 | Primary byte offset. Zero initializes, two runs, four through eight at even intervals restore. | `01:C763`, `01:C774`, `01:C7B5`, `02:D935` |
| Weapon record | +$02 | 1 | Substate offset. The primary path uses zero, two, four. The secondary path uses six, eight, ten. | `01:C7A9`, `01:C7B9`, `01:C7C2`, `01:C7DD`, `01:C7F4`, `01:C827`, `01:C83A`, `02:D937` |
| Weapon record | +$05 | 2 | Current X recalculated from $0CCD each live update. | `80:DBF1`, `01:C882`, `01:C8A1`, `02:D614`, `02:D639` |
| Weapon record | +$08 | 2 | Current Y recalculated from $0CD0, adding five on the primary path and six on the secondary path. | `80:DBF5`, `01:C88B`, `01:C8AA`, `02:D623`, `02:D648` |
| Weapon record | +$0A | 1 | Local ID. The primary passes its own $22 to the allocated slot. | `80:DBFF`, `01:C79B`, `01:C79D`, `03:A5E3` |
| Weapon record | +$0B | 1 | Variant. Zero requests a partner, any other value chooses the secondary path. Allocation increments the prior byte. | `01:C784`, `01:C7A0`, `03:A5E6` |
| Weapon record | +$0E | 1 | Flags cleared when out of bounds and set to $81 on acceptance. The sweep also examines and clears bit seven. | `80:DBD4`, `80:DBFD`, `02:D633`, `02:D658`, `02:D65F` |
| Weapon record | +$11 | 1 | Current orientation. Bit six sets V on a 16-bit BIT at +$10 and chooses positive X offsets. | `01:C7C0`, `01:C864`, `01:C872`, `01:8CA7` |
| Weapon record | +$12 | 1 | List selector copied during initialization. Negative values select the $0A entry. | `01:C782`, `02:D663`, `02:D667` |
| Weapon record | +$16 | 1 | Initialization parameter set to $3D. | `01:C778` |
| Weapon record | +$17 | 1 | Secondary counter seeded at nine. Its ascending comparison masks bit seven, while descent tests the raw decremented byte. | `01:C7AF`, `01:C818`, `01:C823`, `01:C845`, `01:C847` |
| Weapon record | +$18 | 1 | Parameter copied from the fixed record at initialization. | `01:C77D` |
| Weapon record | +$22 | 2 | Previous X copied on ordinary command dispatch. | `80:DBF3` |
| Weapon record | +$24 | 2 | Previous Y copied on ordinary command dispatch. | `80:DBF7` |
| Weapon record | +$2C | 2 | Additional word cleared on release. | `02:D93B` |
| Weapon record | +$30 | 1 | Zeroed by primary initialization and restore, incremented by secondary initialization. | `01:C790`, `01:C7AB`, `01:C7BB` |
| Weapon record | +$37 | 1 | Hold counter. The primary interval is $1C eligible calls, the secondary interval $1E. | `01:C7E3`, `01:C7F0`, `01:C82D`, `01:C836` |
| Weapon record | +$38 | 1 | Saved primary substate restored by primary offsets four, six or eight. | `01:C7B7`, `01:C891` |
| Weapon record | +$39 | 1 | Unsigned primary extension count, normally zero through seven. | `01:C78E`, `01:C7D3`, `01:C7D9`, `01:C803`, `01:C80B`, `01:C85C` |
| Vehicle at $0CC8 | +$05 | 2 | Absolute $0CCD supplies X for both variants. | `01:C87B`, `01:C89E` |
| Vehicle at $0CC8 | +$08 | 2 | Absolute $0CD0 supplies Y for both variants. | `01:C888`, `01:C8A7` |
| Vehicle at $0CC8 | +$11 | 1 | Absolute $0CD9 supplies the orientation on every active call. | `01:C7BD` |
| Vehicle at $0CC8 | +$12 | 1 | Absolute $0CDA supplies the initial list selector. | `01:C77F` |
| Vehicle at $0CC8 | +$18 | 1 | Absolute $0CE0 supplies the initial parameter. | `01:C77A` |
| Absolute | $0000 | 2 | Signed extension scratch in the primary positioning path. | `01:C86C`, `01:C87F` |
| Absolute | $1F25 | 1 | A nonzero value selects the restricted sweep continuation for the next record. | `80:DBAE`, `80:DBDC` |
| Absolute | $0000 | 1 | Separate use by the vehicle helper to preserve ID $22 during the initial slot search. | `03:A5D4`, `03:A5E0` |
| Vehicle at $0CC8 | +$03 | 1 | Vehicle substate four and $0A share the weapon producer. Countdown expiry sets six. | `03:9E48`, `03:9EF2` |
| Vehicle at $0CC8 | +$0B | 1 | Bit one gates both weapon allocation and the countdown. | `03:9EDD`, `03:9EDF`, `03:9EE1` |
| Vehicle at $0CC8 | +$0F | 1 | Bit six suppresses the request but still permits the countdown. | `03:9EE3`, `03:9EE5` |
| Vehicle at $0CC8 | +$4F | 1 | Producer countdown. Zero after decrement advances the substate. | `03:9EEC`, `03:9EEE`, `03:A7A9` |
| Vehicle at $0CC8 | +$02 | 1 | Action offset $1A reaches the producer subtable. | `03:94E8`, `03:94EA` |
| Vehicle at $0CC8 | +$49 | 1 | Zero admits the setup for either producer substate. | `03:9EBF`, `03:9F50` |
| ROM bank $06 | $B544 | 1 | With Y initially two, the timer lookup uses index one for both producer phases. | `03:9ECA`, `03:9F5B`, `03:A7A6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C768` | `72 C7` | `01` | `01:C772` | `01:C765` | Zero initializes the variant. |
| `01:C76A` | `BD C7` | `01` | `01:C7BD` | `01:C765` | Two dispatches active behavior. |
| `01:C76C` | `B3 C7` | `01` | `01:C7B3` | `01:C765` | Four restores the saved substate. |
| `01:C76E` | `B3 C7` | `01` | `01:C7B3` | `01:C765` | Six aliases the restore entry. |
| `01:C770` | `B3 C7` | `01` | `01:C7B3` | `01:C765` | Eight also aliases the restore entry. |
| `01:C78B` | `67 B9 04` | encoded | `04:B967` | `01:C78A` | Prepare the initial sequence of the zero variant. |
| `01:C793` | `C4 D8 02` | encoded | `02:D8C4` | `01:C792` | Request another record in the same weapon pool. |
| `01:C7C7` | `D3 C7` | `01` | `01:C7D3` | `01:C7C4` | Zero extends the primary offset. |
| `01:C7C9` | `F0 C7` | `01` | `01:C7F0` | `01:C7C4` | Two holds the primary offset. |
| `01:C7CB` | `03 C8` | `01` | `01:C803` | `01:C7C4` | Four retracts the primary offset. |
| `01:C7CD` | `18 C8` | `01` | `01:C818` | `01:C7C4` | Six raises the secondary counter. |
| `01:C7CF` | `36 C8` | `01` | `01:C836` | `01:C7C4` | Eight holds the secondary counter. |
| `01:C7D1` | `45 C8` | `01` | `01:C845` | `01:C7C4` | $0A lowers the secondary counter. |
| `01:C7E6` | `4A B9 04` | encoded | `04:B94A` | `01:C7E5` | Step the primary sequence. |
| `01:C7EA` | `5A C8` | `01` | `01:C85A` | `01:C7E9` | Compute primary position and snapshot the substate. |
| `01:C7ED` | `36 D6 02` | encoded | `02:D636` | `01:C7EC` | Check primary bounds. |
| `01:C7F9` | `4A B9 04` | encoded | `04:B94A` | `01:C7F8` | Step the primary sequence. |
| `01:C7FD` | `5A C8` | `01` | `01:C85A` | `01:C7FC` | Compute primary position and snapshot the substate. |
| `01:C800` | `36 D6 02` | encoded | `02:D636` | `01:C7FF` | Check primary bounds. |
| `01:C808` | `33 D9 02` | encoded | `02:D933` | `01:C807` | Release after retraction. |
| `01:C80E` | `4A B9 04` | encoded | `04:B94A` | `01:C80D` | Step the primary sequence. |
| `01:C812` | `5A C8` | `01` | `01:C85A` | `01:C811` | Compute primary position and snapshot the substate. |
| `01:C815` | `36 D6 02` | encoded | `02:D636` | `01:C814` | Check primary bounds. |
| `01:C830` | `94 C8` | `01` | `01:C894` | `01:C82F` | Compute fixed secondary position. |
| `01:C833` | `11 D6 02` | encoded | `02:D611` | `01:C832` | Check the wider secondary bounds. |
| `01:C83F` | `94 C8` | `01` | `01:C894` | `01:C83E` | Compute fixed secondary position. |
| `01:C842` | `11 D6 02` | encoded | `02:D611` | `01:C841` | Check the wider secondary bounds. |
| `01:C850` | `94 C8` | `01` | `01:C894` | `01:C84F` | Compute fixed secondary position. |
| `01:C853` | `11 D6 02` | encoded | `02:D611` | `01:C852` | Check the wider secondary bounds. |
| `01:C857` | `33 D9 02` | encoded | `02:D933` | `01:C856` | Release the secondary slot. |
| `01:C89A` | `A4 8C 01` | encoded | `01:8CA4` | `01:C899` | Conditional sign change for the secondary X offset. |
| `02:D66C` | `8F D6` | `02` | `02:D68F` | `02:D669` | Offset zero uses counter $00E9 and list $0740. |
| `02:D66E` | `A4 D6` | `02` | `02:D6A4` | `02:D669` | Offset two uses counter $00EA and list $0780. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Offset four uses counter $00EB and list $07C0. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Offset six uses counter $00EC and list $0800. |
| `02:D674` | `E3 D6` | `02` | `02:D6E3` | `02:D669` | Offset eight uses counter $00ED and list $0840. |
| `02:D676` | `7A D6` | `02` | `02:D67A` | `02:D669` | Offset $0A and negative inputs use counter $00E8 and list $0700. |
| `02:D678` | `8E D6` | `02` | `02:D68E` | `02:D669` | Offset $0C returns directly. |
| `03:9417` | `6F 94` | `03` | `03:946F` | `03:9405` | Active controller containing the action call at $03:94EA. |
| `03:9530` | `48 9E` | `03` | `03:9E48` | `03:94EA` | Active vehicle action $1A. |
| `03:9E4D` | `59 9E` | `03` | `03:9E59` | `03:9E4A` | Offset zero. |
| `03:9E4F` | `6F 9E` | `03` | `03:9E6F` | `03:9E4A` | Offset two. |
| `03:9E51` | `DD 9E` | `03` | `03:9EDD` | `03:9E4A` | Offset four requests weapon $22. |
| `03:9E53` | `02 9F` | `03` | `03:9F02` | `03:9E4A` | Offset six follows the countdown. |
| `03:9E55` | `10 9F` | `03` | `03:9F10` | `03:9E4A` | Offset eight. |
| `03:9E57` | `DD 9E` | `03` | `03:9EDD` | `03:9E4A` | Offset $0A aliases the producer. |
| `03:9EC8` | `7C A6` | `03` | `03:A67C` | `03:9EC7` | Prepare the vehicle. |
| `03:9ECD` | `8E A7` | `03` | `03:A78E` | `03:9ECC` | Seed the countdown. |
| `03:9ED2` | `67 A2` | `03` | `03:A267` | `03:9ED1` | Apply vehicle control. |
| `03:9ED5` | `67 B9 04` | encoded | `04:B967` | `03:9ED4` | Set sequence $0D. |
| `03:9ED9` | `4A B9 04` | encoded | `04:B94A` | `03:9ED8` | Step vehicle sequence. |
| `03:9EEA` | `D4 A5` | `03` | `03:A5D4` | `03:9EE9` | Request a primary weapon $22 with zero variant. |
| `03:9EF7` | `67 A2` | `03` | `03:A267` | `03:9EF6` | Vehicle sequence selection. |
| `03:9EFA` | `67 B9 04` | encoded | `04:B967` | `03:9EF9` | Vehicle sequence start. |
| `03:9EFE` | `4A B9 04` | encoded | `04:B94A` | `03:9EFD` | Vehicle sequence update. |
| `03:9F59` | `7C A6` | `03` | `03:A67C` | `03:9F58` | Prepare the vehicle. |
| `03:9F5E` | `8E A7` | `03` | `03:A78E` | `03:9F5D` | Seed the countdown. |
| `03:9F63` | `67 A2` | `03` | `03:A267` | `03:9F62` | Apply vehicle control. |
| `03:9F66` | `67 B9 04` | encoded | `04:B967` | `03:9F65` | Set sequence $0D. |
| `03:9F6A` | `4A B9 04` | encoded | `04:B94A` | `03:9F69` | Step vehicle sequence. |
| `03:A5D8` | `C4 D8 02` | encoded | `02:D8C4` | `03:A5D7` | Same allocator as the partner request. |
| `80:DA71` | `75 DA` | `80` | `80:DA75` | `80:DA48` | Type zero enters Ride Armor. |
| `80:DA76` | `ED 93 03` | encoded | `03:93ED` | `80:DA75` | Ride Armor controller entry. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Ordinary path enters before the snapshots. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Restricted full dispatch bypasses the coordinate snapshot. |
| `80:DBD9` | `36 D6 02` | encoded | `02:D636` | `80:DBD8` | Conditional ordinary bounds processing without command execution. |
| `80:F7EC` | `94 F8` | `80` | `80:F894` | `80:DC03` | Word at $F7A8 + $44 selects the weapon bridge. |
| `80:F895` | `63 C7 01` | encoded | `01:C763` | `80:F894` | Three-byte entry operand. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:8CA4

Sign the offset using the orientation bit.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16   8   PHP               ; Save the caller flags.
01:8CA5  16   8   REP #$20
01:8CA7  16   8   BIT $10           ; A word test at +$10 uses +$11 bit six for V.
01:8CA9  16   8   BVC $01:8CB1      ; Clear V preserves the input word.
01:8CAB  16   8   EOR #$FFFF        ; Complement and increment to negate.
01:8CAE  16   8   INC A
01:8CAF  16   8   PLP               ; Restore the saved status.
```

### 01:8CB0

Negated return.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16   8   RTL               ; The caller entered with word A and byte X.
```

### 01:8CB1

Unchanged sign.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; Restore the original status without changing A.
```

### 01:8CB2

Unchanged return.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16   8   RTL               ; Return the input word.
```

### 01:C763

Primary state jump.

```asm
; Source    M   X   Instruction       Interpretation
01:C763   8   8   LDX $01           ; Load +$01 directly as a byte offset.
01:C765   8   8   JMP ($C768,X)     ; This local jump does not double or mask the state.
```

### 01:C772

Set common parameters and request a partner only for variant zero.

```asm
; Source    M   X   Instruction       Interpretation
01:C772   8   8   LDA #$02
01:C774   8   8   STA $01           ; Use active primary state two next time.
01:C776   8   8   LDA #$3D
01:C778   8   8   STA $16           ; Set +$16 to $3D for both paths.
01:C77A   8   8   LDA $0CE0
01:C77D   8   8   STA $18           ; Copy the source parameter at $0CE0.
01:C77F   8   8   LDA $0CDA
01:C782   8   8   STA $12           ; Copy the source byte at $0CDA.
01:C784   8   8   LDA $0B
01:C786   8   8   BNE $01:C7A7      ; A nonzero variant skips the allocation path.
01:C788   8   8   LDA #$01
01:C78A   8   8   JSL $04B967       ; Initialize sequence one for the primary variant.
01:C78E   8   8   STZ $39           ; Seed the extension counter to zero.
01:C790   8   8   STZ $30           ; Clear +$30 for this route.
01:C792   8   8   JSL $02D8C4       ; The shared allocator returns with word X on either outcome.
```

### 01:C796

Test the allocation result and normalize indices.

```asm
; Source    M   X   Instruction       Interpretation
01:C796   8  16   BNE $01:C7A3      ; Failure skips all writes to the candidate. There is no retry in the active state.
01:C798   8  16   INC $0000,X       ; Set the free status byte to one by increment.
01:C79B   8  16   LDA $0A
01:C79D   8  16   STA $000A,X       ; Copy the current selector, here $22.
01:C7A0   8  16   INC $000B,X       ; Increment the destination variant, without first clearing it or assigning literal one.
01:C7A3   8  16   SEP #$10          ; Use byte indices after either result.
```

### 01:C7A5

Start the primary path immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:C7A5   8   8   BRA $01:C7BD      ; Dispatch the current +$02 on this same call.
```

### 01:C7A7

Initialize the nonzero variant.

```asm
; Source    M   X   Instruction       Interpretation
01:C7A7   8   8   LDA #$06
01:C7A9   8   8   STA $02           ; Choose secondary offset six.
01:C7AB   8   8   INC $30           ; Increment +$30 in place.
01:C7AD   8   8   LDA #$09
01:C7AF   8   8   STA $17           ; Initialize the second path counter at nine.
01:C7B1   8   8   BRA $01:C7BD      ; Enter active processing without delay.
```

### 01:C7B3

Primary states four, six and eight share a restore path.

```asm
; Source    M   X   Instruction       Interpretation
01:C7B3   8   8   LDA #$02
01:C7B5   8   8   STA $01           ; Return to active primary state two.
01:C7B7   8   8   LDA $38
01:C7B9   8   8   STA $02           ; Restore +$02 from +$38.
01:C7BB   8   8   STZ $30           ; Clear +$30 before falling through.
```

### 01:C7BD

Refresh the orientation byte and dispatch the substate.

```asm
; Source    M   X   Instruction       Interpretation
01:C7BD   8   8   LDA $0CD9
01:C7C0   8   8   STA $11           ; Refresh +$11 from $0CD9 every active call.
01:C7C2   8   8   LDX $02
01:C7C4   8   8   JMP ($C7C7,X)     ; Use +$02 as a raw byte offset into the six local words.
```

### 01:C7D3

Extend the primary offset one step per call.

```asm
; Source    M   X   Instruction       Interpretation
01:C7D3   8   8   LDA $39
01:C7D5   8   8   CMP #$07
01:C7D7   8   8   BPL $01:C7DD      ; Use the sign of +$39 minus seven. Starting at zero, the first seven calls increment.
01:C7D9   8   8   INC $39           ; Each unit represents eight horizontal pixels.
01:C7DB   8   8   BRA $01:C7E5      ; Skip timer setup when an increment was taken.
```

### 01:C7DD

Enter the primary hold and run the shared update.

```asm
; Source    M   X   Instruction       Interpretation
01:C7DD   8   8   INC $02           ; Advance +$02 twice to select offset two.
01:C7DF   8   8   INC $02
01:C7E1   8   8   LDA #$1C
01:C7E3   8   8   STA $37           ; Set $1C on the eighth call, without decrementing it here.
01:C7E5   8   8   JSL $04B94A       ; Step the active sequence.
01:C7E9   8   8   JSR $C85A         ; Read the current vehicle coordinates and save the current substate.
01:C7EC   8   8   JML $02D636       ; Use the narrower bounds test.
```

### 01:C7F0

Hold the primary extension for 28 eligible calls.

```asm
; Source    M   X   Instruction       Interpretation
01:C7F0   8   8   DEC $37
01:C7F2   8   8   BNE $01:C7F8      ; A nonzero result keeps offset two.
01:C7F4   8   8   INC $02           ; When zero is reached advance twice to offset four.
01:C7F6   8   8   INC $02
01:C7F8   8   8   JSL $04B94A       ; Step the sequence even on the zero tick.
01:C7FC   8   8   JSR $C85A         ; Refresh coordinates and save the resulting substate.
01:C7FF   8   8   JML $02D636       ; Tail to the ordinary bounds test.
```

### 01:C803

Check the primary counter before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
01:C803   8   8   LDA $39
01:C805   8   8   BNE $01:C80B      ; A nonzero count permits another update.
01:C807   8   8   JML $02D933       ; Zero at entry releases the slot without another update.
```

### 01:C80B

Retract and process even when the counter reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
01:C80B   8   8   DEC $39           ; Subtract one before computing position.
01:C80D   8   8   JSL $04B94A       ; Step the sequence.
01:C811   8   8   JSR $C85A         ; A zero result produces the base offset on this last live update.
01:C814   8   8   JML $02D636       ; The release test is on the next call.
```

### 01:C818

Raise the secondary counter from nine through fifteen.

```asm
; Source    M   X   Instruction       Interpretation
01:C818   8   8   LDA $17
01:C81A   8   8   AND #$7F          ; Mask bit seven for the test only.
01:C81C   8   8   SEC
01:C81D   8   8   SBC #$09          ; Normalize relative to nine.
01:C81F   8   8   CMP #$06
01:C821   8   8   BPL $01:C827      ; Use the sign of the comparison to six to select the hold transition.
01:C823   8   8   INC $17           ; Increment the unmasked stored byte.
01:C825   8   8   BRA $01:C82F      ; Skip timer setup on this path.
```

### 01:C827

Start the secondary hold.

```asm
; Source    M   X   Instruction       Interpretation
01:C827   8   8   INC $02           ; Advance +$02 twice from six to eight.
01:C829   8   8   INC $02
01:C82B   8   8   LDA #$1E
01:C82D   8   8   STA $37           ; Set the timer to $1E after the six increments.
01:C82F   8   8   JSR $C894         ; Refresh the fixed offset.
01:C832   8   8   JML $02D611       ; Use the wider bounds check.
```

### 01:C836

Hold the secondary counter for 30 eligible calls.

```asm
; Source    M   X   Instruction       Interpretation
01:C836   8   8   DEC $37
01:C838   8   8   BNE $01:C83E      ; Keep offset eight while the decremented result is nonzero.
01:C83A   8   8   INC $02           ; Advance twice to $0A on the zero tick.
01:C83C   8   8   INC $02
01:C83E   8   8   JSR $C894         ; Sample the vehicle on every hold tick.
01:C841   8   8   JML $02D611       ; Use the secondary bounds path.
```

### 01:C845

Lower the unmasked counter and test before positioning.

```asm
; Source    M   X   Instruction       Interpretation
01:C845   8   8   DEC $17           ; Subtract one first.
01:C847   8   8   LDA $17
01:C849   8   8   CMP #$09
01:C84B   8   8   BEQ $01:C856      ; Release immediately at nine.
01:C84D   8   8   BMI $01:C856      ; A negative comparison result also releases.
01:C84F   8   8   JSR $C894         ; Only the continuing path refreshes position.
01:C852   8   8   JML $02D611       ; Use the secondary bounds path.
```

### 01:C856

Secondary release.

```asm
; Source    M   X   Instruction       Interpretation
01:C856   8   8   JML $02D933       ; Unlike the primary check, release occurs on the decrement reaching the threshold.
```

### 01:C85A

Compute the primary position with word A.

```asm
; Source    M   X   Instruction       Interpretation
01:C85A   8   8   REP #$20          ; Widen A while keeping byte indices.
```

### 01:C85C

Apply the facing sign to the base and the extension.

```asm
; Source    M   X   Instruction       Interpretation
01:C85C  16   8   LDA $39
01:C85E  16   8   AND #$00FF        ; Mask out the adjacent byte and multiply +$39 by eight.
01:C861  16   8   ASL A
01:C862  16   8   ASL A
01:C863  16   8   ASL A
01:C864  16   8   BIT $10           ; BIT on word +$10 copies bit six of +$11 into V.
01:C866  16   8   BVS $01:C86C      ; Set V keeps the extension positive. Clear V negates it.
01:C868  16   8   EOR #$FFFF
01:C86B  16   8   INC A
01:C86C  16   8   STA $0000         ; Keep the signed extension in absolute scratch.
01:C86F  16   8   LDA #$FFD4        ; Begin with minus 44 pixels.
01:C872  16   8   BIT $10
01:C874  16   8   BVC $01:C87A      ; Clear V keeps minus 44. Set V negates it.
01:C876  16   8   EOR #$FFFF
01:C879  16   8   INC A
01:C87A  16   8   CLC
01:C87B  16   8   ADC $0CCD         ; Add the vehicle X coordinate.
01:C87E  16   8   CLC
01:C87F  16   8   ADC $0000         ; Add the signed extension separately.
01:C882  16   8   STA $05           ; The resulting X is source X plus or minus 44 plus eight times the count, with a common sign.
01:C884  16   8   LDA #$0005
01:C887  16   8   CLC
01:C888  16   8   ADC $0CD0
01:C88B  16   8   STA $08           ; Y is source Y plus five.
01:C88D  16   8   SEP #$20          ; Return to byte A.
```

### 01:C88F

Save the current primary substate.

```asm
; Source    M   X   Instruction       Interpretation
01:C88F   8   8   LDA $02
01:C891   8   8   STA $38           ; The restore states use this copy. The secondary helper does not write it.
01:C893   8   8   RTS
```

### 01:C894

Compute the secondary position with word A.

```asm
; Source    M   X   Instruction       Interpretation
01:C894   8   8   REP #$20          ; Widen A.
```

### 01:C896

Apply a fixed offset to the same source coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:C896  16   8   LDA #$FF94        ; Begin with minus 108.
01:C899  16   8   JSL $018CA4       ; Negate if +$11 bit six is set.
01:C89D  16   8   CLC
01:C89E  16   8   ADC $0CCD
01:C8A1  16   8   STA $05           ; Store source X plus or minus 108.
01:C8A3  16   8   LDA #$0006
01:C8A6  16   8   CLC
01:C8A7  16   8   ADC $0CD0
01:C8AA  16   8   STA $08           ; Store source Y plus six.
01:C8AC  16   8   SEP #$20          ; Restore byte A.
```

### 01:C8AE

Secondary position return.

```asm
; Source    M   X   Instruction       Interpretation
01:C8AE   8   8   RTS               ; No snapshot of +$02 is taken here.
```

### 02:D611

Secondary bounds entry.

```asm
; Source    M   X   Instruction       Interpretation
02:D611   8   8   REP #$20          ; Use word coordinate arithmetic.
```

### 02:D613

Apply the wider unsigned bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D613  16   8   SEC
02:D614  16   8   LDA $05
02:D616  16   8   SBC $1E5D
02:D619  16   8   CLC
02:D61A  16   8   ADC #$0060        ; Bias the X difference by $60.
02:D61D  16   8   CMP #$01C0
02:D620  16   8   BCS $02:D631      ; Reject when the wrapped result is at least $01C0.
02:D622  16   8   SEC
02:D623  16   8   LDA $08
02:D625  16   8   SBC $1E60
02:D628  16   8   CLC
02:D629  16   8   ADC #$0050        ; Bias the Y difference by $50.
02:D62C  16   8   CMP #$0180
02:D62F  16   8   BCC $02:D65B      ; Accept values below $0180.
02:D631  16   8   SEP #$20          ; On rejection switch to byte A.
```

### 02:D633

Secondary rejection.

```asm
; Source    M   X   Instruction       Interpretation
02:D633   8   8   STZ $0E           ; Clear only the flags byte. This path does not release the record.
02:D635   8   8   RTL
```

### 02:D636

Primary bounds entry.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20          ; Use word coordinate arithmetic.
```

### 02:D638

Apply the narrower unsigned bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020        ; Bias the X difference by $20.
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject if the wrapped result is at least $0140.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020        ; Bias the Y difference by $20.
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept values below $0120.
02:D656  16   8   SEP #$20          ; On rejection switch to byte A.
```

### 02:D658

Primary rejection.

```asm
; Source    M   X   Instruction       Interpretation
02:D658   8   8   STZ $0E           ; Clear only the flags byte before returning.
02:D65A   8   8   RTL
```

### 02:D65B

Bounds accepted.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; Normalize A to a byte before flag writes.
```

### 02:D65D

Set flags and select the shared list handler.

```asm
; Source    M   X   Instruction       Interpretation
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set +$0E to $81.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; Read the control byte inherited from $0CDA.
02:D665   8   8   BPL $02:D669      ; Use a nonnegative byte as the raw table offset.
02:D667   8   8   LDX #$0A          ; A negative byte selects offset $0A.
02:D669   8   8   JMP ($D66C,X)     ; Both bounds paths use the same list dispatch.
```

### 02:D67A

Representative list handler for offset $0A or a negative control byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D67A   8   8   LDA $00E8
02:D67D   8   8   CMP #$20
02:D67F   8   8   BCS $02:D68E      ; A full list of 32 entries suppresses insertion.
02:D681   8   8   ASL A             ; Double the count for a word index.
02:D682   8   8   TAX
02:D683   8   8   REP #$20          ; Use word A to save the slot address.
```

### 02:D685

Append the current direct page address.

```asm
; Source    M   X   Instruction       Interpretation
02:D685  16   8   TDC
02:D686  16   8   STA $0700,X       ; Store the record address in the list at $0700.
02:D689  16   8   SEP #$20          ; Switch back to byte A.
```

### 02:D68B

Increment only after a successful append.

```asm
; Source    M   X   Instruction       Interpretation
02:D68B   8   8   INC $00E8         ; Increment the list count.
02:D68E   8   8   RTL               ; The direct return selector and full list condition meet here.
```

### 02:D8C1

Report a free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and byte A. X retains its word address.
```

### 02:D8C3

Slot search success return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C3   8  16   RTL               ; The allocator does not clear the rest of the record.
```

### 02:D8C4

Start the weapon slot search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30          ; Widen both registers.
```

### 02:D8C6

Find a record whose first word is zero.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C6  16  16   LDX #$10D8        ; Scan from $10D8.
02:D8C9  16  16   LDA $0000,X       ; Read the status and the primary state together.
02:D8CC  16  16   BEQ $02:D8C1      ; If the word is zero, signal success with X preserved.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Move by $40.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318
02:D8D7  16  16   BCC $02:D8C9      ; Search through $12D8, stopping before $1318.
02:D8D9  16  16   SEP #$20          ; On failure return to byte A only.
```

### 02:D8DB

Report an exhausted pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DB   8  16   LDA #$01          ; Return one, clearing Z. X is still a word.
02:D8DD   8  16   RTL
```

### 02:D933

Prepare slot release.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20          ; Use four word clears.
```

### 02:D935

Release both variants through the same four writes.

```asm
; Source    M   X   Instruction       Interpretation
02:D935  16   8   STZ $00           ; Clear status and primary state.
02:D937  16   8   STZ $02           ; Clear the substate and adjacent byte.
02:D939  16   8   STZ $0E           ; Clear both flag bytes.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C. Neither +$0B nor +$30 is cleared here.
02:D93D  16   8   SEP #$20          ; Restore byte A.
```

### 02:D93F

Release return.

```asm
; Source    M   X   Instruction       Interpretation
02:D93F   8   8   RTL               ; Return directly to the far bridge.
```

### 03:93ED

Vehicle snapshots.

```asm
; Source    M   X   Instruction       Interpretation
03:93ED   8   8   REP #$20          ; Use word A.
```

### 03:93EF

Save inputs and prior position.

```asm
; Source    M   X   Instruction       Interpretation
03:93EF  16   8   LDA $0A0E
03:93F2  16   8   STA $36
03:93F4  16   8   LDA $0A12
03:93F7  16   8   STA $3A
03:93F9  16   8   LDA $05
03:93FB  16   8   STA $22           ; Snapshot vehicle X.
03:93FD  16   8   LDA $08
03:93FF  16   8   STA $24           ; Snapshot vehicle Y.
03:9401  16   8   SEP #$20          ; Switch to byte A.
```

### 03:9403

Vehicle primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:9403   8   8   LDX $01
03:9405   8   8   JSR ($9415,X)     ; Offset two selects the active controller.
03:9408   8   8   LDA #$20
03:940A   8   8   TRB $4C
03:940C   8   8   LDA $11
03:940E   8   8   AND #$3F
03:9410   8   8   ORA $33
03:9412   8   8   STA $11           ; Replace the top bits with the value merged from +$33 after the handler.
03:9414   8   8   RTL
```

### 03:94E8

Vehicle action dispatch inside the active path.

```asm
; Source    M   X   Instruction       Interpretation
03:94E8   8   8   LDX $02
03:94EA   8   8   JSR ($9516,X)     ; Offset $1A of the word table reaches the producer subtable.
```

### 03:9E48

Ride Armor substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:9E48   8   8   LDX $03           ; Use the current vehicle +$03 as a byte offset.
03:9E4A   8   8   JMP ($9E4D,X)     ; Offsets four and $0A enter the same weapon producer.
```

### 03:9EBF

Prepare vehicle phase $04.

```asm
; Source    M   X   Instruction       Interpretation
03:9EBF   8   8   LDA $49
03:9EC1   8   8   BNE $03:9ED8      ; A nonzero +$49 bypasses setup.
03:9EC3   8   8   LDA #$04
03:9EC5   8   8   STA $03           ; Set phase $04.
03:9EC7   8   8   JSR $A67C
03:9ECA   8   8   LDY #$02          ; Pass two for the timer lookup.
03:9ECC   8   8   JSR $A78E
03:9ECF   8   8   LDA #$0D
03:9ED1   8   8   JSR $A267
03:9ED4   8   8   JSL $04B967
03:9ED8   8   8   JSL $04B94A       ; Step the active sequence.
03:9EDC   8   8   RTS
```

### 03:9EDD

Issue the request and advance the vehicle countdown under separate gates.

```asm
; Source    M   X   Instruction       Interpretation
03:9EDD   8   8   LDA $0B
03:9EDF   8   8   BIT #$02
03:9EE1   8   8   BNE $03:9EFD      ; Vehicle +$0B bit one bypasses both allocation and countdown.
03:9EE3   8   8   BIT $0F
03:9EE5   8   8   BVS $03:9EEC      ; Vehicle +$0F bit six bypasses only the allocation.
03:9EE7   8   8   LDA #$22          ; Pass literal weapon ID $22 to the producer.
03:9EE9   8   8   JSR $A5D4         ; The helper writes a primary variant zero when a free slot exists.
03:9EEC   8   8   DEC $4F           ; Decrement +$4F even if the request failed or bit six skipped it.
03:9EEE   8   8   BNE $03:9EFD      ; A nonzero result skips the transition.
03:9EF0   8   8   LDA #$06
03:9EF2   8   8   STA $03           ; On zero set vehicle +$03 to six.
03:9EF4   8   8   LDA #$0E
03:9EF6   8   8   JSR $A267         ; Conditionally propagate control. A remains $0E.
03:9EF9   8   8   JSL $04B967       ; Start the selected sequence.
03:9EFD   8   8   JSL $04B94A       ; Step the sequence on all paths.
03:9F01   8   8   RTS
```

### 03:9F50

Prepare vehicle phase $0A.

```asm
; Source    M   X   Instruction       Interpretation
03:9F50   8   8   LDA $49
03:9F52   8   8   BNE $03:9F69      ; A nonzero +$49 bypasses setup.
03:9F54   8   8   LDA #$0A
03:9F56   8   8   STA $03           ; Set phase $0A.
03:9F58   8   8   JSR $A67C
03:9F5B   8   8   LDY #$02          ; Pass two for the timer lookup.
03:9F5D   8   8   JSR $A78E
03:9F60   8   8   LDA #$0D
03:9F62   8   8   JSR $A267
03:9F65   8   8   JSL $04B967
03:9F69   8   8   JSL $04B94A       ; Step the active sequence.
03:9F6D   8   8   RTS
```

### 03:A267

Optional propagation of vehicle control.

```asm
; Source    M   X   Instruction       Interpretation
03:A267   8   8   LDX $3E
03:A269   8   8   BNE $03:A271      ; If +$3E is nonzero, return with A unchanged.
03:A26B   8   8   STA $0A53         ; Copy A to $0A53 without changing it.
03:A26E   8   8   STZ $09DB         ; Reset $09DB.
03:A271   8   8   RTS
```

### 03:A5D4

Vehicle helper requests a weapon slot for the supplied ID.

```asm
; Source    M   X   Instruction       Interpretation
03:A5D4   8   8   STA $0000         ; Save the byte selector in absolute scratch across the search.
03:A5D7   8   8   JSL $02D8C4       ; Request a free weapon record with a word X result.
```

### 03:A5DB

Create a primary weapon on success.

```asm
; Source    M   X   Instruction       Interpretation
03:A5DB   8  16   BNE $03:A5E9      ; Failure skips all candidate writes.
03:A5DD   8  16   INC $0000,X       ; Increment the free status.
03:A5E0   8  16   LDA $0000
03:A5E3   8  16   STA $000A,X       ; Restore the saved ID into weapon +$0A.
03:A5E6   8  16   STZ $000B,X       ; Force variant zero for this first record.
03:A5E9   8  16   SEP #$10          ; Restore byte X on either outcome.
```

### 03:A5EB

Vehicle helper return.

```asm
; Source    M   X   Instruction       Interpretation
03:A5EB   8   8   RTS               ; Return to the vehicle command.
```

### 03:A78E

Movement and delay setup.

```asm
; Source    M   X   Instruction       Interpretation
03:A78E   8   8   REP #$20          ; Use word A.
```

### 03:A790

Set signed vehicle movement.

```asm
; Source    M   X   Instruction       Interpretation
03:A790  16   8   LDA $B53F,Y       ; For Y equal to two the word at $06:B541 is $0600.
03:A793  16   8   STA $34
03:A795  16   8   BIT $32
03:A797  16   8   BVS $03:A79D      ; Keep positive if V is set, else negate.
03:A799  16   8   EOR #$FFFF
03:A79C  16   8   INC A
03:A79D  16   8   STA $1A           ; Write signed speed.
03:A79F  16   8   SEP #$20          ; Resume byte A.
```

### 03:A7A1

Set the vehicle countdown.

```asm
; Source    M   X   Instruction       Interpretation
03:A7A1   8   8   STZ $31
03:A7A3   8   8   TYA
03:A7A4   8   8   LSR A             ; Halve Y from two to one.
03:A7A5   8   8   TAY
03:A7A6   8   8   LDA $B543,Y       ; With DBR $06 read $30 from $06:B544.
03:A7A9   8   8   STA $4F           ; Seed +$4F for 48 eligible decrements.
```

### 80:DA3B

Select the fixed vehicle record.

```asm
; Source    M   X   Instruction       Interpretation
80:DA3B   8   8   LDA $0CC8
80:DA3E   8   8   BEQ $80:DA4D      ; Ignore an inactive record.
80:DA40   8   8   PEA $0CC8
80:DA43   8   8   PLD               ; Install $0CC8 as direct page.
80:DA44   8   8   LDA $0A
80:DA46   8   8   ASL A
80:DA47   8   8   TAX
80:DA48   8   8   JSR ($DA71,X)     ; Double the type byte. Type zero is the Ride Armor path.
80:DA4B   8   8   SEP #$30
```

### 80:DA4D

Fixed record return.

```asm
; Source    M   X   Instruction       Interpretation
80:DA4D   8   8   RTS               ; Return to the caller.
```

### 80:DA75

Ride Armor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:DA75   8   8   JSL $0393ED       ; The same D base supplies the absolute references used in the weapon.
80:DA79   8   8   RTS
```

### 80:DB9F

Begin the ordinary weapon sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20          ; Use word A to install the initial base.
```

### 80:DBA1

Select the next record and normalize widths.

```asm
; Source    M   X   Instruction       Interpretation
80:DBA1  16   8   LDA #$10D8        ; The first record starts at $10D8.
80:DBA4  16   8   TCD               ; Reenter with the next base in A.
80:DBA5  16   8   SEP #$30          ; Process records with byte registers.
```

### 80:DBA7

Run any nonzero status in the ordinary sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip dispatch for an empty record.
80:DBAB   8   8   JSR $DBEF         ; The ordinary path snapshots coordinates before selecting the command.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; If $1F25 becomes nonzero, transfer to the other loop check.
80:DBB3   8   8   REP #$21          ; Clear carry before stepping the address.
```

### 80:DBB5

Advance an ordinary record.

```asm
; Source    M   X   Instruction       Interpretation
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Use a $40-byte stride.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4      ; Continue below $1318, nine possible records.
80:DBBE  16   8   SEP #$30          ; Restore byte A and X.
```

### 80:DBC0

Ordinary sweep return.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC0   8   8   RTS               ; Return after the last slot.
```

### 80:DBC1

Begin the restricted sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20          ; Widen the accumulator to choose the base.
```

### 80:DBC3

Select a record in the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC3  16   8   LDA #$10D8        ; Start at $10D8.
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30          ; Use byte registers for status tests.
```

### 80:DBC9

Limit full dispatch to negative statuses.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Zero skips the record.
80:DBCD   8   8   BPL $80:DBD4      ; Positive statuses go to the flags test.
80:DBCF   8   8   JSR $DBF9         ; Enter after the ordinary coordinate snapshots.
80:DBD2   8   8   BRA $80:DBDC      ; Skip the alternate processing path.
```

### 80:DBD4

Handle positive statuses and test the sweep flag.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Skip the alternate call unless +$0E bit seven is set.
80:DBD8   8   8   JSL $02D636       ; Update bounds without running the command.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; A zero $1F25 transfers to the ordinary continuation.
80:DBE1   8   8   REP #$21          ; Clear carry and set word A.
```

### 80:DBE3

Advance in the restricted sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040        ; Add $40 to the current D.
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6      ; Continue until the base reaches $1318.
80:DBEC  16   8   SEP #$30          ; Restore byte widths.
```

### 80:DBEE

Restricted sweep return.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEE   8   8   RTS               ; Return after the final record.
```

### 80:DBEF

Begin ordinary coordinate snapshots.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20          ; Use word reads and writes.
```

### 80:DBF1

Save the previous position.

```asm
; Source    M   X   Instruction       Interpretation
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Copy +$05 into +$22.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Copy +$08 into +$24.
```

### 80:DBF9

Join the two dispatch paths.

```asm
; Source    M   X   Instruction       Interpretation
80:DBF9  16   8   SEP #$20          ; Both word A after snapshots and byte A from the restricted path become byte A here.
```

### 80:DBFB

Dispatch by local weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit seven in +$0E.
80:DBFF   8   8   LDA $0A
80:DC01   8   8   ASL A             ; Double +$0A to obtain a two-byte table offset.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Selector $22 reads $80:F7EC. Because this is JMP the bridge RTS returns to the sweep.
```

### 80:F894

Weapon selector $22 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F894   8   8   JSL $01C763       ; Call the far command with the active record in D.
80:F898   8   8   RTS               ; Return to the sweep.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-dispatch/x3.md`
- `docs/parity/native-code/x3/x3-service-018ca4.md`
- `docs/parity/native-code/x3/x3-service-04a407.md`
- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/parity/native-code/x3/x3-actor-hangerter.md`

## Open questions

- Timing assumes normal starting bytes with no outside state writes, no restore dispatches and one eligible update per count. A partner in a later slot may run in the same sweep, while an earlier slot has already been visited. The allocation test and release helper do not guarantee a zero partner variant before the increment.
- The code treats primary and secondary states as raw offsets without local bounds checks. The reviewed list selectors apply to the seven demonstrated entries. The source of each possible restore request and the full set of inherited vehicle parameters are outside this trace.
- These are static control paths. Neither a live encounter nor parity with a managed implementation is established.
- Only the vehicle path to the producer is included. The complete input sequence reaching action $1A and the timing of its flag gates are unverified. Vehicle lookup values assume the usual data bank $06.
