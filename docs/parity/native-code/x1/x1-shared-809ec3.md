# X1 — Pause snapshot of the six presentation queues and the weapon-change pass

X1 USA v1.0, $80:9EC3 at headerless file offset $001EC3. Admission saves 10 control bytes and 384 pointer bytes at $7F:B400 before the display driver consumes them. The adjacent $80:9EE2 restores both spans. The two negative pause-return paths can then call $80:9F25. It moves selected pointers' integer X to camera X plus 384, scanning all 32 entries in each of two restored lists regardless of their live counts. This writes through pointers to the original records. The snapshot contains neither the records themselves nor the OAM image.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00E3 | 4 | Previous count, current count, packed-byte index and partial packed bits. | `80:9EC6`, `80:9ECF`, `80:D5E4`, `80:D5E8`, `80:D5EA` |
| Low WRAM | $00E7 | 6 | Counts for the six presentation lists. Snapshot and restore preserve all bytes. | `80:9ECF`, `80:9EEE`, `80:D5EA`, `80:D5EC`, `80:D5EE`, `80:D5F0` |
| Low WRAM | $0920 | 384 | Six lists of 32 little-endian actor pointers at stride $40. | `80:9ED2`, `80:9EDB`, `80:9EF4`, `80:9EFA` |
| Low WRAM | $0960 | 64 | First list visited on weapon change, live count at $E8. | `80:9F32`, `80:9F4E` |
| Low WRAM | $09A0 | 64 | Second list visited on weapon change, live count at $E9. | `80:9F58`, `80:9F74` |
| Low WRAM | $1F24 | 1 | Pause state. Bit 7 requests return, bit 6 indicates a changed weapon and bit zero can signal exit. | `80:9E98`, `80:C568`, `80:CE80`, `80:915F`, `80:9B07`, `80:9B17` |
| Low WRAM | $0BB6 | 1 | Player activity set to one before the extra pass. | `80:9166`, `80:9B1E` |
| Low WRAM | $1E4D | 2 | Integer camera X. Its offset sum is held at D+$00. | `80:9F27`, `80:9F2D` |
| Snapshot | $7F:B400 | 10 | Control bytes, including six counts. | `80:9EC9`, `80:9ECF`, `80:9EE5`, `80:9EEE` |
| Snapshot | $7F:B40A | 384 | Pointer storage. The last copied byte is $7F:B589. | `80:9ED5`, `80:9EDB`, `80:9EF1`, `80:9EFA` |
| Accepted record | +$05 | 2 | Integer X. Stale or repeated pointers also receive this write. | `80:9F4E`, `80:9F74` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:911D` | `7E 9E` | `80` | `80:9E7E` | `80:911C` | First admission. |
| `80:9AA1` | `7E 9E` | `80` | `80:9E7E` | `80:9AA0` | Gameplay admission. |
| `80:9E9C` | `C3 9E` | `80` | `80:9EC3` | `80:9E9B` | Save presentation context. |
| `80:9E9F` | `85 D5` | `80` | `80:D585` | `80:9E9E` | Display after backup. |
| `80:C576` | `3E CE` | `80` | `80:CE3E` | `80:C575` | Apply final menu choice. |
| `80:915D` | `E2 9E` | `80` | `80:9EE2` | `80:915C` | First restore. |
| `80:9B15` | `E2 9E` | `80` | `80:9EE2` | `80:9B14` | Gameplay restore. |
| `80:916A` | `25 9F` | `80` | `80:9F25` | `80:9169` | First extra pass. |
| `80:9B22` | `25 9F` | `80` | `80:9F25` | `80:9B21` | Gameplay extra pass. |
| `80:916D` | `85 D5` | `80` | `80:D585` | `80:916C` | First display after restore. |
| `80:9B25` | `85 D5` | `80` | `80:D585` | `80:9B24` | Gameplay display after restore. |
| `80:917A` | `3A C4` | `80` | `80:C43A` | `80:9179` | Continue menu. |
| `80:9B37` | `3A C4` | `80` | `80:C43A` | `80:9B36` | Continue menu. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:9E7E

Admission under D zero, DBR $86, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:9E7E   8   8   LDA $1F3B
80:9E81   8   8   BNE $80:9EC2      ; Suppression bypasses all requests.
80:9E83   8   8   LDA $0BCF
80:9E86   8   8   AND #$7F
80:9E88   8   8   BEQ $80:9EC2      ; No HP in the low seven bits also bypasses the snapshot.
80:9E8A   8   8   LDA $0BE3
80:9E8D   8   8   AND #$10
80:9E8F   8   8   BEQ $80:9EC2      ; Require Start in mapped presses.
80:9E91   8   8   LDA #$F1
80:9E93   8   8   JSR $888B
80:9E96   8   8   LDA #$01
80:9E98   8   8   STA $1F24         ; Mark the pause active before saving anything.
80:9E9B   8   8   JSR $9EC3         ; Save counts and lists with their pre-consumption values.
80:9E9E   8   8   JSR $D585         ; Only now build presentation output.
```

### 80:9EC3

Snapshot. Both MVN instructions use explicit banks independent of D and incoming DBR. No incoming flag or other register value selects a path.

```asm
; Source    M   X   Instruction       Interpretation
80:9EC3   8   8   PHB               ; Save DBR because each block move changes it.
80:9EC4   8   8   REP #$30          ; Select full indices and a 16-bit counter.
80:9EC6  16  16   LDX #$00E3
80:9EC9  16  16   LDY #$B400
80:9ECC  16  16   LDA #$0009        ; MVN copies counter plus one bytes.
80:9ECF  16  16   MVN $00,$7F       ; Copy $00:00E3..$00:00EC to $7F:B400..$7F:B409.
80:9ED2  16  16   LDX #$0920
80:9ED5  16  16   LDY #$B40A        ; Start exactly after the ten control bytes.
80:9ED8  16  16   LDA #$017F
80:9EDB  16  16   MVN $00,$7F       ; Copy $00:0920..$00:0A9F to $7F:B40A..$7F:B589, in ascending order. Destination bank becomes DBR.
80:9EDE  16  16   SEP #$30          ; Truncate the postincremented indices. X = $A0 and Y = $8A.
80:9EE0   8   8   PLB               ; Restore DBR. It supplies N/Z, so normal $86 sets N and clears Z.
80:9EE1   8   8   RTS               ; Return M8/X8 with B:A = $FFFF, D unchanged and C/V preserved.
```

### 80:D5E2

End of the previously reviewed display driver. This is why the copy precedes the call at $80:9E9E.

```asm
; Source    M   X   Instruction       Interpretation
80:D5E2   8  16   LDA $E4
80:D5E4   8  16   STA $E3           ; Current OAM count becomes the previous count.
80:D5E6   8  16   REP #$20
80:D5E8  16  16   STZ $E4
80:D5EA  16  16   STZ $E6           ; Clear the partial packing byte and the first queue count.
80:D5EC  16  16   STZ $E8
80:D5EE  16  16   STZ $EA
80:D5F0  16  16   STZ $EB           ; Final overlapping word clear ends at $EC. Queue pointer words remain in place.
80:D5F2  16  16   PLB
80:D5F3  16  16   PLP               ; Restore saved caller status.
```

### 80:C564

Menu close under D = $1EC8.

```asm
; Source    M   X   Instruction       Interpretation
80:C564   8   8   LDA $21
80:C566   8   8   ORA #$80          ; Publish the return bit alongside the pending exit choice.
80:C568   8   8   STA $1F24         ; Bit zero can later divert the gameplay caller.
80:C56B   8   8   STZ $01
80:C56D   8   8   STZ $02
80:C56F   8   8   JSR $C99B
80:C572   8   8   JSR $CA31
80:C575   8   8   JSR $CE3E         ; A changed eligible weapon can add bit six before control returns.
```

### 80:CE7E

Weapon change in x1-pause-open.

```asm
; Source    M   X   Instruction       Interpretation
80:CE7E   8   8   LDA #$40
80:CE80   8   8   TSB $1F24         ; OR bit 6 with the existing return flags.
```

### 80:910D

First outer route.

```asm
; Source    M   X   Instruction       Interpretation
80:910D   8   8   LDA $1F24
80:9110   8   8   BNE $80:915A      ; Carry the sign of $1F24 to the pause-return branch.
80:9112   8   8   JSL $849086
80:9116   8   8   JSR $D203
80:9119   8   8   JSR $DC4C
80:911C   8   8   JSR $9E7E         ; Only a zero pause byte reaches normal admission here.
80:911F   8   8   BRA $80:9126
```

### 80:915A

First return path. Positive pause state still belongs to the menu.

```asm
; Source    M   X   Instruction       Interpretation
80:915A   8   8   BPL $80:9179      ; Any negative value admits restore on this path. There is no bit-zero test.
80:915C   8   8   JSR $9EE2         ; Recover the snapshot.
80:915F   8   8   BIT $1F24
80:9162   8   8   BVC $80:916C      ; Only bit 6 admits the extra pointer pass.
80:9164   8   8   LDA #$01
80:9166   8   8   STA $0BB6         ; Set player activity before moving any targets.
80:9169   8   8   JSR $9F25
80:916C   8   8   JSR $D585         ; Rebuild after restoring the original pointers.
80:916F   8   8   STZ $1F24         ; Mark gameplay active again.
80:9172   8   8   LDX #$01
80:9174   8   8   LDY #$02
80:9176   8   8   JMP $8979         ; Tail-call the transition with X = 1, Y = 2.
```

### 80:9179

Menu continues.

```asm
; Source    M   X   Instruction       Interpretation
80:9179   8   8   JMP $C43A         ; No restore yet.
```

### 80:9A91

Gameplay route before the independent death and victory checks.

```asm
; Source    M   X   Instruction       Interpretation
80:9A91   8   8   LDA $1F24
80:9A94   8   8   BNE $80:9B05      ; Nonzero pause state keeps A and N valid until $9B05.
80:9A96   8   8   JSL $849086
80:9A9A   8   8   JSR $D203
80:9A9D   8   8   JSR $DC4C
80:9AA0   8   8   JSR $9E7E         ; Admission for the ordinary gameplay update.
```

### 80:9B05

Gameplay return additionally tests bit zero.

```asm
; Source    M   X   Instruction       Interpretation
80:9B05   8   8   BPL $80:9B36      ; Positive continues the menu.
80:9B07   8   8   LSR A
80:9B08   8   8   BCC $80:9B14      ; Negative even values restore. Negative odd values select departure without this restore.
80:9B0A   8   8   LDA #$0A
80:9B0C   8   8   STA $D3
80:9B0E   8   8   STZ $D4
80:9B10   8   8   STA $1FA0         ; Mark the departure shortcut.
80:9B13   8   8   RTS
```

### 80:9B14

Gameplay restore.

```asm
; Source    M   X   Instruction       Interpretation
80:9B14   8   8   JSR $9EE2         ; First restore both spans.
80:9B17   8   8   BIT $1F24
80:9B1A   8   8   BVC $80:9B24      ; Only weapon change requests the extra pass.
80:9B1C   8   8   LDA #$01
80:9B1E   8   8   STA $0BB6
80:9B21   8   8   JSR $9F25         ; Use the restored list contents before rebuilding output.
80:9B24   8   8   JSR $D585         ; Consume the live counts.
80:9B27   8   8   STZ $1F24         ; Clear pause flags.
80:9B2A   8   8   LDA $D7
80:9B2C   8   8   STA $0BA1         ; Also reinstate the saved display selector on this path.
80:9B2F   8   8   LDX #$01
80:9B31   8   8   LDY #$02
80:9B33   8   8   JMP $8979
```

### 80:9B36

Gameplay route while pause remains positive.

```asm
; Source    M   X   Instruction       Interpretation
80:9B36   8   8   JMP $C43A         ; The menu retains control.
```

### 80:9EE2

Inverse block moves at file offset $001EE2.

```asm
; Source    M   X   Instruction       Interpretation
80:9EE2   8   8   PHB               ; Save DBR.
80:9EE3   8   8   REP #$30
80:9EE5  16  16   LDX #$B400
80:9EE8  16  16   LDY #$00E3
80:9EEB  16  16   LDA #$0009
80:9EEE  16  16   MVN $7F,$00       ; Restore the ten control bytes first. DBR temporarily becomes zero.
80:9EF1  16  16   LDX #$B40A
80:9EF4  16  16   LDY #$0920
80:9EF7  16  16   LDA #$017F
80:9EFA  16  16   MVN $7F,$00       ; Copy all six lists back, including the unused portions.
80:9EFD  16  16   SEP #$30          ; X = $8A, Y = $A0 after truncation. B:A = $FFFF.
80:9EFF   8   8   PLB               ; Return N/Z from original DBR, C/V unchanged, D preserved.
80:9F00   8   8   RTS
```

### 80:9F25

Weapon-change pass at file offset $001F25, with D zero and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
80:9F25   8   8   REP #$31          ; Use word registers and clear carry.
80:9F27  16  16   LDA $1E4D
80:9F2A  16  16   ADC #$0180        ; Compute (camera X + 384) modulo 65536.
80:9F2D  16  16   STA $00
80:9F2F  16  16   LDX #$003E        ; Begin at the last of 32 words, even when the count is zero.
80:9F32  16  16   LDA $0960,X       ; First list base $0960.
80:9F35  16  16   CMP #$1228
80:9F38  16  16   BCC $80:9F41      ; Pointers below $1228 need a separate range test.
80:9F3A  16  16   CMP #$1428
80:9F3D  16  16   BCS $80:9F41      ; The weapon pool upper bound is exclusive.
80:9F3F  16  16   BRA $80:9F4B      ; Accept $1228 through $1427 without testing alignment.
```

### 80:9F41

The other eligible range and transition to the second list.

```asm
; Source    M   X   Instruction       Interpretation
80:9F41  16  16   CMP #$0C98
80:9F44  16  16   BCC $80:9F51      ; Reject values below $0C98.
80:9F46  16  16   CMP #$0E18
80:9F49  16  16   BCS $80:9F51      ; Exclude $0E18, the fixed Ride Armor.
80:9F4B  16  16   TAY
80:9F4C  16  16   LDA $00
80:9F4E  16  16   STA $0005,Y       ; Overwrite only integer X at the accepted pointer plus five.
80:9F51  16  16   DEX
80:9F52  16  16   DEX
80:9F53  16  16   BPL $80:9F32      ; No occupancy, deduplication or live-count check.
80:9F55  16  16   LDX #$003E
80:9F58  16  16   LDA $09A0,X       ; Repeat with $09A0, again descending from the last word.
80:9F5B  16  16   CMP #$1228
80:9F5E  16  16   BCC $80:9F67
80:9F60  16  16   CMP #$1428
80:9F63  16  16   BCS $80:9F67
80:9F65  16  16   BRA $80:9F71      ; Accept the same weapon address interval.
```

### 80:9F67

Last range test and exit.

```asm
; Source    M   X   Instruction       Interpretation
80:9F67  16  16   CMP #$0C98
80:9F6A  16  16   BCC $80:9F77
80:9F6C  16  16   CMP #$0E18
80:9F6F  16  16   BCS $80:9F77      ; Second pool interval is again $0C98..$0E17 inclusive.
80:9F71  16  16   TAY
80:9F72  16  16   LDA $00
80:9F74  16  16   STA $0005,Y       ; No change to fraction, visibility byte or slot status here.
80:9F77  16  16   DEX
80:9F78  16  16   DEX
80:9F79  16  16   BPL $80:9F58      ; Stop after index zero.
80:9F7B  16  16   SEP #$30          ; Truncate X to $FE and Y to the low byte of the last accepted address if any.
80:9F7D   8   8   RTS               ; M8/X8, N set, Z clear. V from the camera sum, C from the final pointer comparison. The callers do not test them.
```

## Sources

- `docs/parity/native-code/x1/x1-pause-open.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-0e.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x3/x3-service-04b6d0.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharp/Engine/PlayerWeaponPolicy.cs`
- `XSharp.Tests/X1PauseMenuTests.cs`
- `tools/parity/test_x1_shared_services.py`

## Open questions

- Regression case. Guard both ends of the two snapshot spans and restore after clobbering live RAM. Seed a zero live count with a valid pointer at the final word of each scanned list. Only negative return states with bit 6 reach the extra writes. On the gameplay route bit zero must also be clear.
- NativePauseMenu invokes TrySelectWeapon on close. Unless simultaneous families are allowed, PlayerWeaponPolicy.RemovePreviousPlayerShots hides and kills active shots on selection change. The native pass here writes X through two lists and does not kill records. Compare the final pre-resume display, duplicate pointers and the next update alongside the independent cleanup at $80:CE97.
- The X2 and X3 counterparts use 12 control bytes beginning at $00E2 and pointer lists beginning at $0700. X1 uses 10 and $0920. The execution of these CPU copies does not establish display timing, which stale addresses occur in play or when the repositioned objects retire.
