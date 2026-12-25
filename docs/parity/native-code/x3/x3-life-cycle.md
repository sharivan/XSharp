# X3 — Heart Tank capacity, extra lives and death recovery

Static review of X3 USA, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. New game starts with two reserve lives and 16 HP capacity. Item IDs $03 and $04 share a reward capped at nine lives. Heart Tank ID $0B sets the ownership mask before checking the 32 HP ceiling. With nonzero HP, room for two points and uninterrupted item updates, the two increments occur on acquisition-handler visits 84 and 88 after admission. Stage entry recomputes capacity as 16 + 2 * popcount($1FD4). Ordinary death checks reserve lives before decrementing, so one reserve still permits a retry. Stage $0C changes every nonzero checkpoint to 1 on this route. With no reserves the game-over state clears the stage-entry marker and restores two lives after its nested service returns.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FB4 | 1 | Unsigned reserve lives. New-game and post-service defaults are two. Ordinary death decrements only a positive count. Pickups cap the byte at nine. | `00:99B2`, `00:9D1C`, `00:9D21`, `00:A1BF`, `01:DAA3`, `01:DAAA`, `01:DAB5` |
| Low WRAM | $1FD4 | 1 | Ownership mask with eight independently counted bits. The Heart Tank checks for any overlap with its parameter at initialization and ORs in the parameter on valid admission. | `00:99C3`, `01:E84A`, `01:E971`, `04:DBAE` |
| Low WRAM | $1FD2 | 1 | Maximum HP in whole points. Stage reconstruction computes 16 plus twice the number of owned bits. The timed reward writes single steps up to 32. | `00:99B7`, `04:DBC1`, `03:906F`, `01:E974`, `01:E9D1`, `01:E9DF` |
| Low WRAM | $09FF | 1 | Player HP at player +$27. The low seven bits supply the numeric value to item checks. Bit 7 selects an update path. The stage death decision tests the whole byte. | `00:A1CD`, `03:9065`, `03:9077`, `00:9C60`, `01:D69E`, `01:E968`, `01:E9C2`, `01:E9E2`, `01:E9E7` |
| Low WRAM | $1F22 | 1 | Byte offset widened into X for the HP service directory. Offset two selects the demonstrated capacity check. | `03:8FF0`, `03:8FF3`, `03:8FF4` |
| Low WRAM | $1FAE | 1 | Stage index. Only $0C receives the checkpoint normalization in ordinary death recovery. Stage zero also has a distinct sign-set outcome. | `00:9995`, `00:9D0A`, `00:9D2F`, `00:9D32` |
| Low WRAM | $1FB5 | 1 | Checkpoint selector. On stage $0C ordinary recovery keeps zero and turns every nonzero value into one. | `00:9D36`, `00:9D39`, `00:9D3D` |
| Low WRAM | $1FB6 | 1 | Stage-entry marker. Fresh entry clears the destruction masks. Retry can keep them. New game and game over clear the marker. | `00:99C0`, `00:9B2E`, `00:9B41`, `00:A182` |
| Low WRAM | $1FE0 | 2 | Two adjacent destruction flag bytes. The setup routine clears both only when the stage-entry marker is zero. | `00:9B33`, `00:9B36` |
| Low WRAM | $1F1C | 1 | Death completion and route signal. Nonzero permits early resolution. Bit 7 selects a path that bypasses the life decrement. | `00:A201`, `04:9342`, `04:9349`, `00:9CEE`, `00:9D02`, `00:9D05` |
| Low WRAM | $1FB2 | 1 | Bit 6 is set on the sign-set recovery route for nonzero stage indexes. | `00:99A1`, `00:9D11` |
| Low WRAM | $1F25 | 7 | Seven category-control bytes from $1F25 through $1F2B. The Heart Tank sets them to 1 before waiting and clears them together during restoration. | `01:E986`, `01:E98F`, `01:E998`, `01:E9FA`, `01:EA03`, `01:EA0C` |
| Low WRAM | $1F28 | 1 | Item scan gate inside the seven-byte range. The scan checks it at entry and after each record so a change takes effect within the pass. | `00:D9BE`, `00:DAAF`, `00:DADD`, `01:E98F`, `01:EA03` |
| Low WRAM | $1F4F | 1 | Shared work byte set to $06 on the three Heart Tank contact paths. The release handler explicitly clears it. Stage setup can also set it to 1. | `01:E8E7`, `01:E922`, `01:E950`, `01:EA1D`, `00:9B8F` |
| Low WRAM | $1F1D | 1 | Nonzero denies the shared Heart Tank contact predicate before the overlap check. | `01:D6A5`, `01:D6A8` |
| Low WRAM | $0A8E | 1 | Collection blocker observed in both supported life contact and Heart Tank eligibility checks. | `01:DA7C`, `01:D699` |
| Low WRAM | $0000 | 1 | Temporary population count, cleared and incremented once per owned bit within the capacity routine. | `04:DBAB`, `04:DBB4`, `04:DBBA` |
| Scheduler direct page | +$D0 | 1 | Outer byte offset $00 selects initialization, $02 selects the active directory. | `00:997F`, `00:9987`, `00:99DD` |
| Scheduler direct page | +$D1 | 1 | Inner byte offset $04 selects stage dispatch, $0A selects game over. | `00:99F9`, `00:9D26`, `00:9D58`, `00:A1C2` |
| Scheduler direct page | +$D2 | 1 | Stage phase offsets include $00 for loading, $04 for normal play, $06 for death wait and $10 on the alternate recovery path. | `00:9AD6`, `00:9C67`, `00:9D16`, `00:9D28`, `00:9D5A` |
| Scheduler direct page | +$D3 | 1 | Stage subphase. Clearing it forces the first entry pass on recovery. | `00:9AED`, `00:9AFE`, `00:9B96`, `00:9D2A`, `00:9D5C` |
| Scheduler direct page | +$D6 | 1 | Countdown during stage phase $06 only, initialized to 240 and decremented per death-wait visit. Stage entry uses the same address as a wider target. | `00:9C6B`, `00:9CDE`, `00:9CE0` |
| Signal producer direct page | +$8B | 1 | Local countdown reaching zero allows the completion byte to be incremented. | `04:9338`, `04:933A` |
| Signal producer direct page | +$B6 | 1 | Nonzero additionally sets bit 7 of the completion signal. This block does not identify the source of the selector. | `04:9345`, `04:9347`, `04:9349` |
| Item record at $1518 + $30 * slot | +$00 | 1 | Activation byte. Bit 7 allows the tank controller to keep executing while ordinary active items are held. Slots range from 0 through 15. | `00:DAA8`, `00:DACA`, `00:DACE`, `01:E9A0`, `01:EA15` |
| Item record at $1518 + $30 * slot | +$01 | 1 | Main routine byte offset $00 for setup, $02 active and $04 release in both reviewed controllers. | `01:D933`, `01:DABA`, `01:E83D`, `01:E855`, `01:E97D`, `01:EA11` |
| Item record at $1518 + $30 * slot | +$02 | 1 | Movement phase offset. The Heart Tank selects acquisition at $06 from any of three successful contact paths. | `01:D97E`, `01:E89A`, `01:E8E3`, `01:E91E`, `01:E94C` |
| Item record at $1518 + $30 * slot | +$03 | 1 | Heart Tank reward substate $00 admission, $02 wait, $04 increment, $06 restore. Used directly as a byte offset into four near words. | `01:E94E`, `01:E95B`, `01:E982`, `01:E9BB`, `01:E9DB`, `01:E9F6` |
| Item record at $1518 + $30 * slot | +$0A | 1 | Item ID. The dispatcher doubles this byte for the pointer table at $F49B. $03 and $04 alias the life controller. $0B selects Heart Tank. | `00:DB00`, `00:DB02`, `00:DB04` |
| Item record at $1518 + $30 * slot | +$0B | 1 | Heart Tank ownership parameter, tested and stored as a mask with no local one-hot validation. | `01:E848`, `01:E84A`, `01:E96F`, `01:E971` |
| Item record at $1518 + $30 * slot | +$26 | 1 | Four-visit countdown frozen throughout the initial wait. Decremented only in the HP increment phase with nonzero masked HP. | `01:E9A4`, `01:E9C9`, `01:E9CF` |
| Item record at $1518 + $30 * slot | +$27 | 1 | Two successive units. First 80 wait visits, then two pending whole-point rewards. | `01:E9AC`, `01:E9B5`, `01:E9BF`, `01:E9F0` |
| Absolute data in DBR | $6003 + X | 1 | Seven fields spaced four bytes apart, X from $18 down to zero. Acquisition toggles bit 2, restoration writes $34. | `01:EA26`, `01:EA2B`, `01:EA39` |
| Extra-life item direct page | +$26 | 1 | Remaining supported lifetime on the expiring branch. A nonzero +$28 or negative +$0B skips this countdown. | `01:DA59`, `01:DA5D`, `01:DA61`, `01:DA69` |
| Extra-life item direct page | +$27 | 1 | Secondary counter decremented below 60 remaining visits. Its low bit gates the service before pickup testing. | `01:DA67`, `01:DA72`, `01:DA74` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9991` | `95 99` | `00` | `00:9995` | `00:9989` | Outer offset zero initializes stage and inventory bytes. |
| `00:9993` | `F9 99` | `00` | `00:99F9` | `00:9989` | Outer offset two selects the active directory. |
| `00:9A02` | `D6 9A` | `00` | `00:9AD6` | `00:99FB` | Inner offset four resumes the stage phase dispatcher. |
| `00:9A08` | `7C A1` | `00` | `00:A17C` | `00:99FB` | Inner offset $0A selects game over. |
| `00:9ADB` | `ED 9A` | `00` | `00:9AED` | `00:9AD8` | Stage phase $00 starts loading or continues its transition. |
| `00:9ADF` | `28 9C` | `00` | `00:9C28` | `00:9AD8` | Stage phase $04 runs active updates. |
| `00:9AE1` | `DE 9C` | `00` | `00:9CDE` | `00:9AD8` | Stage phase $06 tests the countdown and completion signal. |
| `00:9AEB` | `A5 A0` | `00` | `00:A0A5` | `00:9AD8` | Stage phase $10 is the sign-set route for nonzero stages. Its destination is outside the review. |
| `00:9B3D` | `C9 A1` | `00` | `00:A1C9` | `00:9B3C` | Enter common stage setup with the initial marked HP byte. |
| `00:9B7D` | `A6 DB 04` | encoded | `04:DBA6` | `00:9B7C` | Rebuild capacity from the ownership mask. |
| `00:9B86` | `CC E5 00` | encoded | `00:E5CC` | `00:9B85` | Apply the checkpoint's player record after capacity reconstruction. |
| `03:8FF9` | `4E 90` | `03` | `03:904E` | `03:8FF4` | Offset two in the bank $03 directory selects the HP comparison path. |
| `00:D9C4` | `C2 DA` | `00` | `00:DAC2` | `00:D9C3` | Restricted item scan. |
| `00:D9C9` | `A0 DA` | `00` | `00:DAA0` | `00:D9C8` | Unrestricted item scan. |
| `00:DAAD` | `F0 DA` | `00` | `00:DAF0` | `00:DAAC` | Snapshot the current item and dispatch it. |
| `00:DAD1` | `FA DA` | `00` | `00:DAFA` | `00:DAD0` | Held items with negative headers enter after the snapshot stores. |
| `00:F4A1` | `DC F4` | `00` | `00:F4DC` | `00:DB04` | First alias of the extra-life controller at $F49B + 2 * 3. |
| `00:F4A3` | `DC F4` | `00` | `00:F4DC` | `00:DB04` | Second alias at $F49B + 2 * 4. |
| `00:F4B1` | `FF F4` | `00` | `00:F4FF` | `00:DB04` | Heart Tank trampoline at $F49B + 2 * $0B. |
| `00:F4DD` | `33 D9 01` | encoded | `01:D933` | `00:F4DC` | Call the extra-life controller in bank $01. |
| `00:F500` | `3D E8 01` | encoded | `01:E83D` | `00:F4FF` | Call the Heart Tank controller in bank $01. |
| `01:D93E` | `6A D9` | `01` | `01:D96A` | `01:D935` | Life routine $02 processes the active item. |
| `01:D940` | `9C DA` | `01` | `01:DA9C` | `01:D935` | Life routine $04 releases it. |
| `01:D987` | `46 DA` | `01` | `01:DA46` | `01:D980` | Movement phase $04 leads to the supported collision path. |
| `01:E842` | `48 E8` | `01` | `01:E848` | `01:E83F` | Heart Tank routine $00 checks ownership. |
| `01:E844` | `8D E8` | `01` | `01:E88D` | `01:E83F` | Heart Tank routine $02 performs the active check. |
| `01:E846` | `1D EA` | `01` | `01:EA1D` | `01:E83F` | Heart Tank routine $04 clears the acquisition marker before removal. |
| `01:E8A3` | `2D E9` | `01` | `01:E92D` | `01:E89C` | Supported phase $04 checks floor contact first. |
| `01:E8A5` | `5B E9` | `01` | `01:E95B` | `01:E89C` | Phase $06 dispatches the four reward states. |
| `01:E945` | `99 D6 01` | encoded | `01:D699` | `01:E944` | Test player eligibility and collision before entering the acquisition path. |
| `01:E954` | `5B E9` | `01` | `01:E95B` | `01:E953` | The supported pickup enters reward processing immediately. |
| `01:E960` | `68 E9` | `01` | `01:E968` | `01:E95D` | Admission at offset zero. |
| `01:E962` | `B5 E9` | `01` | `01:E9B5` | `01:E95D` | Initial 80-visit wait at offset two. |
| `01:E964` | `C2 E9` | `01` | `01:E9C2` | `01:E95D` | Capacity and HP updates at offset four. |
| `01:E966` | `FA E9` | `01` | `01:E9FA` | `01:E95D` | Category release at offset six. |
| `01:E9A7` | `E8 D0 04` | encoded | `04:D0E8` | `01:E9A6` | Shared player hold helper on Heart Tank admission. |
| `01:EA18` | `30 D1 04` | encoded | `04:D130` | `01:EA17` | Shared restoration helper after the seven gate bytes are cleared. |
| `01:EA21` | `28 D9 02` | encoded | `02:D928` | `01:EA20` | Final tail transfer to the item removal service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:997F

Initialize the main selector bytes and enter the scheduler. The short immediates in both target paths establish M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
00:997F   8   8   STZ $D0           ; Clear the outer state and its three nested selectors.
00:9981   8   8   STZ $D1
00:9983   8   8   STZ $D2
00:9985   8   8   STZ $D3
00:9987   8   8   LDX $D0           ; Load a byte offset, not an ordinal requiring another shift.
00:9989   8   8   JSR ($9991,X)     ; Call the initialization or active directory through program-bank words at $9991.
00:998C   8   8   JSR $8162         ; Run the shared synchronization step after the selected routine returns.
00:998F   8   8   BRA $00:9987      ; Read the next selection.
```

### 00:9995

Start a new game by clearing stage and progress bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:9995   8   8   STZ $1FAE         ; Clear the stage selector.
00:9998   8   8   STZ $1FAF
00:999B   8   8   STZ $1FB0
00:999E   8   8   STZ $1FB1
00:99A1   8   8   STZ $1FB2         ; Reset the flags used by the sign-set death route.
00:99A4   8   8   STZ $1FB3
00:99A7   8   8   STZ $1FD6
00:99AA   8   8   STZ $1FD7
00:99AD   8   8   STZ $1FDA         ; Clear the last byte of this initialization group.
```

### 00:99B0

New-game inventory initialization within the $9995 routine.

```asm
; Source    M   X   Instruction       Interpretation
00:99B0   8   8   LDA #$02
00:99B2   8   8   STA $1FB4         ; Two reserve lives.
00:99B5   8   8   LDA #$10
00:99B7   8   8   STA $1FD2         ; Seed maximum HP at 16.
00:99BA   8   8   STZ $1FD1         ; Clear the equipment byte.
00:99BD   8   8   STZ $1FD3
00:99C0   8   8   STZ $1FB6         ; Mark the next stage entry as fresh.
00:99C3   8   8   STZ $1FD4         ; Start with no collected heart bits.
00:99C6   8   8   STZ $1FD7
00:99C9   8   8   REP #$20          ; Use word stores to clear the four adjacent reserve-tank records.
00:99CB  16   8   STZ $1FB7         ; Clear the first two records.
00:99CE  16   8   STZ $1FB9         ; Clear the second pair.
00:99D1  16   8   SEP #$20          ; Return to M8 after clearing the tank pairs.
00:99D3   8   8   JSR $A3AE         ; Run the remaining initialization helper.
00:99D6   8   8   LDA #$40
00:99D8   8   8   STA $1FD0         ; Write the starting equipment work flag.
```

### 00:99DB

Finish selecting the active directory.

```asm
; Source    M   X   Instruction       Interpretation
00:99DB   8   8   LDA #$02
00:99DD   8   8   STA $D0           ; Outer state $02 selects $99F9 on the next dispatch.
00:99DF   8   8   STZ $D1           ; Initialize the inner state.
00:99E1   8   8   STZ $D2           ; Reset its phase.
```

### 00:99F9

The inner six-word directory includes stage play and game over.

```asm
; Source    M   X   Instruction       Interpretation
00:99F9   8   8   LDX $D1           ; Load the inner selector directly as an even offset.
00:99FB   8   8   JMP ($99FE,X)     ; Offsets $04 and $0A select $9AD6 and $A17C.
```

### 00:9AD6

Stage phase directory.

```asm
; Source    M   X   Instruction       Interpretation
00:9AD6   8   8   LDX $D2           ; Read the stage phase in X8.
00:9AD8   8   8   JMP ($9ADB,X)     ; Offsets $00, $04 and $06 select entry, active play and death wait.
```

### 00:9AED

Stage entry has a first pass and a subsequent position transition.

```asm
; Source    M   X   Instruction       Interpretation
00:9AED   8   8   LDX $D3
00:9AEF   8   8   BNE $00:9B5C      ; Once +$D3 is nonzero, skip initialization and resume at $9B5C.
00:9AF1   8   8   LDA #$02
00:9AF3   8   8   LDX #$00
00:9AF5   8   8   JSL $7E26A6       ; This long call targets WRAM at $7E:26A6. Its installed implementation is outside this review.
00:9AF9   8   8   LDA #$01
00:9AFB   8   8   STA $7F4C         ; Set the stage-load work byte after the call.
00:9AFE   8   8   INC $D3           ; Mark the first pass in progress before setup continues.
```

### 00:9B2E

Fresh entry and ordinary retry differ before checkpoint setup.

```asm
; Source    M   X   Instruction       Interpretation
00:9B2E   8   8   LDA $1FB6
00:9B31   8   8   BNE $00:9B3C      ; A nonzero stage marker bypasses the two destruction-byte clears and $DD5E.
00:9B33   8   8   STZ $1FE0         ; Clear the first destruction byte only for a fresh entry.
00:9B36   8   8   STZ $1FE1         ; Clear the second destruction byte.
00:9B39   8   8   JSR $DD5E         ; Perform the extra fresh-entry service.
00:9B3C   8   8   JSR $A1C9         ; Both paths run the same checkpoint setup.
00:9B3F   8   8   LDA #$01
00:9B41   8   8   STA $1FB6         ; Record that the stage has now been entered.
```

### 00:A1C9

Checkpoint setup initializes the player HP byte before capacity reconstruction.

```asm
; Source    M   X   Instruction       Interpretation
00:A1C9   8   8   REP #$10          ; Select X16 while keeping A8.
00:A1CB   8  16   LDA #$A0
00:A1CD   8  16   STA $09FF         ; Seed $09FF with $A0, meaning low seven bits 32 and bit 7 set. This is independent of collected hearts.
```

### 00:A1FF

After reading a checkpoint record, clear the previous death signal.

```asm
; Source    M   X   Instruction       Interpretation
00:A1FF   8  16   SEP #$10          ; Narrow indexes after the record reads.
00:A201   8   8   STZ $1F1C         ; Clear the completion byte tested by the death wait.
```

### 00:9B5C

Subsequent stage-entry visits advance toward a saved 16-bit target.

```asm
; Source    M   X   Instruction       Interpretation
00:9B5C   8   8   REP #$21          ; Clear M and carry for a word addition.
00:9B5E  16   8   LDA $1E60
00:9B61  16   8   ADC #$0020        ; Advance the working value by $20.
00:9B64  16   8   STA $1E60         ; Store the candidate.
00:9B67  16   8   CMP $D6
00:9B69  16   8   BEQ $00:9B6D      ; Exact equality still runs the normal transition tail.
00:9B6B  16   8   BPL $00:9B72      ; After excluding equality, a clear N from CMP enters the finalization path in M16.
00:9B6D  16   8   SEP #$20
00:9B6F   8   8   JMP $DE3A         ; Transfer to the shared transition step.
```

### 00:9B72

Finalize entry, rebuilding the HP limit before applying the player's checkpoint coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:9B72  16   8   LDA $D6
00:9B74  16   8   STA $1E60         ; Restore the saved target into the first position word.
00:9B77  16   8   STA $1E7C         ; Set its companion to the same target.
00:9B7A  16   8   SEP #$20          ; Return to M8 before rebuilding capacity.
00:9B7C   8   8   JSL $04DBA6       ; Count all eight ownership bits on this entry, including retries.
00:9B80   8   8   PHD               ; Save the scheduler's direct page.
00:9B81   8   8   PEA $09D8
00:9B84   8   8   PLD               ; Install the player record at D=$09D8.
00:9B85   8   8   JSL $00E5CC       ; Read the selected checkpoint and apply player coordinates.
00:9B89   8   8   PLD               ; Restore scheduler D before writing the state bytes.
00:9B8A   8   8   LDA #$01
00:9B8C   8   8   STA $1F45         ; Set the first setup flag.
00:9B8F   8   8   STA $1F4F         ; Set the second setup flag.
00:9B92   8   8   LDA #$02
00:9B94   8   8   STA $D2           ; Advance stage phase to $02.
00:9B96   8   8   STZ $D3           ; Clear its subphase.
00:9B98   8   8   LDX $1FAE
00:9B9B   8   8   LDA $890B,X       ; Read a stage-indexed parameter using the current stage byte.
00:9B9E   8   8   JMP $84CA         ; Tail transfer to the next service.
```

### 04:DBA6

Recompute capacity from the eight ownership bits, preserving caller flags.

```asm
; Source    M   X   Instruction       Interpretation
04:DBA6   8   8   PHP               ; Save processor status before forcing M8/X8.
04:DBA7   8   8   SEP #$30
04:DBA9   8   8   LDX #$08          ; Inspect exactly eight bits.
04:DBAB   8   8   STZ $0000         ; Clear the byte counter in low WRAM.
04:DBAE   8   8   LDA $1FD4         ; Read the Heart Tank mask once.
04:DBB1   8   8   ROL A             ; Rotate the next original top bit into carry. The incoming carry cannot reach carry-out during these eight iterations.
04:DBB2   8   8   BCC $04:DBB7      ; A clear bit contributes nothing.
04:DBB4   8   8   INC $0000         ; Count a collected bit.
04:DBB7   8   8   DEX
04:DBB8   8   8   BNE $04:DBB1      ; Repeat until X reaches zero.
04:DBBA   8   8   LDA $0000
04:DBBD   8   8   ASL A             ; Double the count.
04:DBBE   8   8   CLC
04:DBBF   8   8   ADC #$10          ; Add the base 16 HP after clearing carry.
04:DBC1   8   8   STA $1FD2         ; The result ranges from 16 through 32 in steps of two.
04:DBC4   8   8   PLP               ; Restore caller status.
```

### 04:DBC5

Return from the capacity helper after PLP.

```asm
; Source    M   X   Instruction       Interpretation
04:DBC5   8   8   RTL               ; The stage-entry caller resumes in M8/X8.
```

### 03:8FED

The HP display service dispatches by a byte widened to an index word.

```asm
; Source    M   X   Instruction       Interpretation
03:8FED   8  16   LDA #$00          ; Clear A in M8.
03:8FEF   8  16   XBA               ; Move that zero into the register's high byte.
03:8FF0   8  16   LDA $1F22         ; Read the phase without changing the zero high byte.
03:8FF3   8  16   TAX               ; Transfer the zero-extended word to X16.
03:8FF4   8  16   JMP ($8FF7,X)     ; Offset $02 selects the capacity comparison path.
```

### 03:904E

Read the current capacity and inspect the high bit of the player HP byte.

```asm
; Source    M   X   Instruction       Interpretation
03:904E   8  16   LDA #$10
03:9050   8  16   STA $E4           ; Set a work byte to $10.
03:9052   8  16   STZ $E5
03:9054   8  16   LDA #$04
03:9056   8  16   STA $E6
03:9058   8  16   LDA $1FD2
03:905B   8  16   STA $0E           ; Copy capacity into direct-page scratch.
03:905D   8  16   LDA #$FF
03:905F   8  16   STA $10           ; The next two stores construct the word $09FF in scratch.
03:9061   8  16   LDA #$09
03:9063   8  16   STA $11           ; Write its high byte.
03:9065   8  16   LDA $09FF         ; Read the current HP byte.
03:9068   8  16   BMI $03:906D      ; Bit 7 set selects the capacity comparison.
03:906A   8  16   JMP $9194         ; The other path skips this comparison.
```

### 03:906D

The marked HP value is compared with the rebuilt limit.

```asm
; Source    M   X   Instruction       Interpretation
03:906D   8  16   AND #$7F          ; Keep only the seven value bits.
03:906F   8  16   CMP $1FD2         ; Compare unsigned HP with capacity.
03:9072   8  16   BCC $03:907A      ; Below capacity, this branch skips the write back to $09FF.
03:9074   8  16   LDA $1FD2         ; Equality or excess selects the limit.
03:9077   8  16   STA $09FF         ; Store the limit without bit 7. For a marked value $A0 this yields the current limit when at most 32.
03:907A   8  16   STA $00           ; Stage the selected value in scratch.
```

### 00:9C28

Active stage updates have a preliminary gating condition.

```asm
; Source    M   X   Instruction       Interpretation
00:9C28   8   8   LDA $1F32
00:9C2B   8   8   BPL $00:9C40      ; A nonnegative work byte bypasses the mask gate.
00:9C2D   8   8   INC $1F32         ; Advance the gated counter.
00:9C30   8   8   LDA #$80
00:9C32   8   8   TSB $1F32         ; Force its top bit back on.
00:9C35   8   8   LDA $1F32
00:9C38   8   8   AND $1F33
00:9C3B   8   8   BEQ $00:9C40      ; A zero intersection allows normal processing.
00:9C3D   8   8   JMP $9C99         ; Otherwise jump to the immediate return at $9C99.
```

### 00:9C40

Update the stage before the raw HP decision.

```asm
; Source    M   X   Instruction       Interpretation
00:9C40   8   8   LDA $1F24
00:9C43   8   8   BNE $00:9C48      ; Skip the first service when $1F24 is set.
00:9C45   8   8   JSR $E49E         ; Run the optional service.
00:9C48   8   8   LDA $1F37
00:9C4B   8   8   BNE $00:9C9A      ; A pending $1F37 route bypasses the HP test shown here.
00:9C4D   8   8   JSL $04BE35       ; Call the pre-update helper.
00:9C51   8   8   JSR $D957         ; Run the actor passes, including the gated item scan.
00:9C54   8   8   JSR $DE3A         ; Continue stage processing.
00:9C57   8   8   JSR $A2FA         ; Invoke the shared $A2FA helper.
00:9C5A   8   8   JSR $DD59         ; Run the final shared service before reading HP.
00:9C5D   8   8   STZ $1F71         ; Clear $1F71.
```

### 00:9C60

Only a raw zero HP byte starts this death wait.

```asm
; Source    M   X   Instruction       Interpretation
00:9C60   8   8   LDA $09FF         ; Unlike item eligibility, this read has no $7F mask.
00:9C63   8   8   BNE $00:9C7B      ; Any nonzero value continues outside the death path.
00:9C65   8   8   LDA #$06
00:9C67   8   8   STA $D2           ; Select stage phase $06.
00:9C69   8   8   LDA #$F0
00:9C6B   8   8   STA $D6           ; Seed the byte countdown with $F0, or 240 updates.
00:9C6D   8   8   REP #$20          ; Widen A for three adjacent word clears.
00:9C6F  16   8   STZ $0A0E         ; Clear $0A0E..0F.
00:9C72  16   8   STZ $0A10         ; Clear $0A10..11.
00:9C75  16   8   STZ $0A12         ; Clear $0A12..13.
00:9C78  16   8   SEP #$20          ; Restore M8 before return.
00:9C7A   8   8   RTS
```

### 00:9CDE

A completion signal can end the wait before timeout.

```asm
; Source    M   X   Instruction       Interpretation
00:9CDE   8   8   DEC $D6           ; Decrement the byte timer once per visit.
00:9CE0   8   8   BEQ $00:9CF3      ; Expiration jumps past this visit's update services directly to resolution.
00:9CE2   8   8   INC $09CC         ; Increment the work counter before the actor dispatcher.
00:9CE5   8   8   JSR $D957         ; Continue actor processing while waiting.
00:9CE8   8   8   JSR $DE3A         ; Run the stage update service.
00:9CEB   8   8   JSR $DD59         ; Run the final shared service.
00:9CEE   8   8   LDA $1F1C
00:9CF1   8   8   BEQ $00:9D5E      ; Zero signal and time remaining return via $9D5E without charging a life.
00:9CF3   8   8   LDY #$04
00:9CF5   8   8   JSR $8561         ; Begin the common transition sequence.
00:9CF8   8   8   LDA #$F1
00:9CFA   8   8   JSR $8579         ; Invoke the second transition service.
00:9CFD   8   8   LDA #$04
00:9CFF   8   8   JSR $81C0         ; Finish the common setup before examining the signal's sign.
```

### 04:9338

A producer of the death signal after a direct-page countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:9338   8   8   DEC $8B           ; Decrement the local countdown.
04:933A   8   8   BNE $04:9352      ; Nonzero skips the signal write.
04:933C   8   8   LDA #$06
04:933E   8   8   STA $03           ; Select local phase $06.
04:9340   8   8   LDA #$80
04:9342   8   8   INC $1F1C         ; Increment the shared signal. Starting from zero this produces $01.
04:9345   8   8   LDY $B6           ; The local +$B6 byte selects whether to set the sign bit.
04:9347   8   8   BEQ $04:934C      ; Zero leaves the incremented signal unmodified.
04:9349   8   8   TSB $1F1C         ; Otherwise merge bit 7. A zero starting signal now yields $81.
04:934C   8   8   STZ $1F1F         ; Clear the adjacent work byte.
04:934F   8   8   STZ $1F20         ; Clear its companion.
04:9352   8   8   RTS
```

### 00:9D02

The sign of the signal selects a separate recovery path.

```asm
; Source    M   X   Instruction       Interpretation
00:9D02   8   8   LDA $1F1C
00:9D05   8   8   BPL $00:9D1C      ; A clear bit 7, including a zero timeout, reaches the reserve-life decision.
00:9D07   8   8   JSR $8641         ; Run transition setup on the sign-set path.
00:9D0A   8   8   LDA $1FAE
00:9D0D   8   8   BEQ $00:9D56      ; Stage zero enters game over without consulting reserve lives.
00:9D0F   8   8   LDA #$40
00:9D11   8   8   TSB $1FB2         ; For other stages set bit 6 in $1FB2.
00:9D14   8   8   LDA #$10
00:9D16   8   8   STA $D2           ; Select stage phase $10 without decrementing $1FB4.
00:9D18   8   8   STZ $D3           ; Reset subphase.
00:9D1A   8   8   BRA $00:9D40      ; Join the common transition tail, skipping the ordinary checkpoint rewrite.
```

### 00:9D1C

Ordinary recovery checks the reserve count before decrement and normalizes the stage $0C checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
00:9D1C   8   8   LDA $1FB4
00:9D1F   8   8   BEQ $00:9D56      ; An initial zero goes directly to game over.
00:9D21   8   8   DEC $1FB4         ; An initial one becomes zero and still grants this retry.
00:9D24   8   8   LDA #$04
00:9D26   8   8   STA $D1           ; Reenter the stage directory at inner state $04.
00:9D28   8   8   STZ $D2           ; Reset stage phase to $00 for loading.
00:9D2A   8   8   STZ $D3           ; Reset its subphase for the first entry pass.
00:9D2C   8   8   JSR $8641         ; Run the common transition setup.
00:9D2F   8   8   LDA $1FAE
00:9D32   8   8   CMP #$0C
00:9D34   8   8   BNE $00:9D40      ; Other stages skip the checkpoint rewrite.
00:9D36   8   8   LDA $1FB5
00:9D39   8   8   BEQ $00:9D40      ; Checkpoint zero on stage $0C also remains zero.
00:9D3B   8   8   LDA #$01
00:9D3D   8   8   STA $1FB5         ; Collapse every nonzero checkpoint in stage $0C to checkpoint one.
00:9D40   8   8   LDX #$00
00:9D42   8   8   JSR $87D7         ; Run shared setup for index zero.
00:9D45   8   8   LDX #$01
00:9D47   8   8   JSR $87D7         ; Repeat for index one.
00:9D4A   8   8   JSR $85C5         ; Continue transition setup.
00:9D4D   8   8   JSR $8841         ; Run the next shared service.
00:9D50   8   8   JSR $8824         ; Complete the shared sequence.
00:9D53   8   8   JMP $86F5         ; Tail transfer. The reviewed stores on this path leave $1FB6 unchanged.
```

### 00:9D56

Select the game-over state without wrapping the life byte.

```asm
; Source    M   X   Instruction       Interpretation
00:9D56   8   8   LDA #$0A
00:9D58   8   8   STA $D1           ; Set inner selector $0A to run $A17C.
00:9D5A   8   8   STZ $D2           ; Clear stage phase.
00:9D5C   8   8   STZ $D3           ; Clear subphase.
00:9D5E   8   8   RTS               ; Also serves as the early return from the death wait.
```

### 00:A17C

Game-over route resets stage persistence first and replenishes lives after its nested service.

```asm
; Source    M   X   Instruction       Interpretation
00:A17C   8   8   JSR $8641         ; Begin the transition.
00:A17F   8   8   STZ $09D1         ; Clear the stage work byte.
00:A182   8   8   STZ $1FB6         ; Clear the marker that normally preserves destruction flags on retry.
00:A185   8   8   STZ $1FDA         ; Clear $1FDA separately.
00:A188   8   8   LDA #$17
00:A18A   8   8   STA $00C1         ; Write the transition parameter.
00:A18D   8   8   JSR $85C5         ; Prepare the next state.
00:A190   8   8   JSR $8824         ; Continue shared setup.
00:A193   8   8   LDX #$10
00:A195   8   8   LDY #$00
00:A197   8   8   JSL $01804A       ; Call the first indexed setup service.
00:A19B   8   8   LDY #$12
00:A19D   8   8   JSL $01805B       ; Call the second setup service.
00:A1A1   8   8   JSR $8162         ; Synchronize before resetting the two indexed records.
00:A1A4   8   8   LDX #$00
00:A1A6   8   8   JSR $87D7         ; Process index zero.
00:A1A9   8   8   LDX #$01
00:A1AB   8   8   JSR $87D7         ; Process index one.
00:A1AE   8   8   JSR $85C5         ; Start the common sequence.
00:A1B1   8   8   JSR $8841         ; Continue the common sequence.
00:A1B4   8   8   JSR $8824         ; Call the next transition helper.
00:A1B7   8   8   JSR $86F5         ; Call the common tail as a subroutine here.
00:A1BA   8   8   JSR $EEEE         ; Run the nested service at $EEEE before the reserve count is restored.
00:A1BD   8   8   LDA #$02
00:A1BF   8   8   STA $1FB4         ; Restore two lives on return.
00:A1C2   8   8   STZ $D1           ; Clear inner selector.
00:A1C4   8   8   STZ $D2           ; Clear stage phase.
00:A1C6   8   8   STZ $D3           ; Clear its subphase.
00:A1C8   8   8   RTS
```

### 00:D9BE

Item scheduling switches on the shared hold byte.

```asm
; Source    M   X   Instruction       Interpretation
00:D9BE   8   8   LDX $1F28         ; Read $1F28 as an 8-bit index register value.
00:D9C1   8   8   BEQ $00:D9C8      ; Zero selects the unrestricted item scan.
00:D9C3   8   8   JSR $DAC2         ; Otherwise call the restricted scan.
00:D9C6   8   8   BRA $00:D9CB      ; Continue with the next category.
```

### 00:D9C8

Normal item scan call.

```asm
; Source    M   X   Instruction       Interpretation
00:D9C8   8   8   JSR $DAA0         ; Scan all active records from the first slot.
```

### 00:DAA0

Normal item scan, one direct page per $30-byte record.

```asm
; Source    M   X   Instruction       Interpretation
00:DAA0   8   8   REP #$20
00:DAA2  16   8   LDA #$1518        ; Start at $1518.
00:DAA5  16   8   TCD               ; Install the record as direct page.
00:DAA6  16   8   SEP #$30          ; Force M8/X8 for the handler.
00:DAA8   8   8   LDA $00
00:DAAA   8   8   BEQ $00:DAAF      ; Skip an inactive item.
00:DAAC   8   8   JSR $DAF0         ; Snapshot and dispatch a live item.
00:DAAF   8   8   LDA $1F28
00:DAB2   8   8   BNE $00:DADD      ; A pickup can set $1F28 mid-scan. Use the restricted increment path for subsequent slots.
00:DAB4   8   8   REP #$21
00:DAB6  16   8   TDC
00:DAB7  16   8   ADC #$0030        ; Advance by $30 from the current direct page.
00:DABA  16   8   CMP #$1818
00:DABD  16   8   BCC $00:DAA5      ; Stop at $1818 exclusive, giving sixteen records.
00:DABF  16   8   SEP #$30          ; Restore M8/X8.
00:DAC1   8   8   RTS
```

### 00:DAC2

Restricted scan lets records with bit 7 set continue running.

```asm
; Source    M   X   Instruction       Interpretation
00:DAC2   8   8   REP #$20
00:DAC4  16   8   LDA #$1518        ; Use the same first record.
00:DAC7  16   8   TCD               ; Install this slot's direct page.
00:DAC8  16   8   SEP #$30          ; Normalize both widths.
00:DACA   8   8   LDA $00
00:DACC   8   8   BEQ $00:DADD      ; An empty slot advances immediately.
00:DACE   8   8   BPL $00:DAD5      ; An active record with bit 7 clear skips its controller.
00:DAD0   8   8   JSR $DAFA         ; A negative header dispatches directly at $DAFA, bypassing the position snapshot.
00:DAD3   8   8   BRA $00:DADD      ; Check whether processing this item released the hold.
```

### 00:DAD5

Restricted presentation gate and possible return to normal processing.

```asm
; Source    M   X   Instruction       Interpretation
00:DAD5   8   8   LDA $0E
00:DAD7   8   8   BPL $00:DADD      ; Skip the secondary service for a nonnegative +$0E.
00:DAD9   8   8   JSL $02D611       ; Call the secondary service without running this item's normal controller.
00:DADD   8   8   LDA $1F28         ; Reread the hold after each slot.
00:DAE0   8   8   BEQ $00:DAAF      ; If cleared, rejoin the normal scan from the current record's tail.
00:DAE2   8   8   REP #$21
00:DAE4  16   8   TDC
00:DAE5  16   8   ADC #$0030        ; Otherwise advance by the same $30-byte stride.
00:DAE8  16   8   CMP #$1818
00:DAEB  16   8   BCC $00:DAC7      ; Repeat below $1818.
00:DAED  16   8   SEP #$30          ; Normalize both widths on exit.
00:DAEF   8   8   RTS
```

### 00:DAF0

Item dispatch uses a program-bank word table, shown in the $00 LoROM view.

```asm
; Source    M   X   Instruction       Interpretation
00:DAF0   8   8   REP #$20
00:DAF2  16   8   LDA $05
00:DAF4  16   8   STA $22           ; Snapshot integer X.
00:DAF6  16   8   LDA $08
00:DAF8  16   8   STA $24           ; Snapshot integer Y.
00:DAFA  16   8   SEP #$20          ; Both entry paths converge with M8/X8 after this SEP.
00:DAFC   8   8   LDA #$80
00:DAFE   8   8   TRB $0E           ; Clear bit 7 in +$0E before calling the actor.
00:DB00   8   8   LDA $0A           ; Read the unscaled item ID.
00:DB02   8   8   ASL A             ; Double it to index two-byte words.
00:DB03   8   8   TAX
00:DB04   8   8   JMP ($F49B,X)     ; IDs $03 and $04 share a trampoline. ID $0B has a dedicated Heart Tank trampoline.
```

### 00:F4DC

Extra-life trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:F4DC   8   8   JSL $01D933       ; Call the life actor for both directory aliases.
00:F4E0   8   8   RTS               ; Return to the item scan.
```

### 01:D933

Life pickup routine dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:D933   8   8   LDX $01
01:D935   8   8   JSR ($D93C,X)     ; Use the even routine byte to choose a near handler.
01:D938   8   8   JSR $DABD         ; Refresh the collision descriptor after the selected handler returns.
01:D93B   8   8   RTL               ; Return to the item trampoline.
```

### 01:D96A

Active life pickup first checks the external retention predicate.

```asm
; Source    M   X   Instruction       Interpretation
01:D96A   8   8   JSL $02D58A       ; Check the slot before running the movement substate.
01:D96E   8   8   BCC $01:D97E      ; Carry clear enters the movement directory.
01:D970   8   8   LDA $0B
01:D972   8   8   BPL $01:D979      ; A nonnegative parameter selects deferred retirement on the rejected path.
01:D974   8   8   JSL $02D917       ; The sign-set parameter uses the other removal service.
01:D978   8   8   RTS
```

### 01:D979

Deferred retirement of a rejected life pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:D979   8   8   LDA #$04
01:D97B   8   8   STA $01           ; Schedule routine $04.
01:D97D   8   8   RTS
```

### 01:D97E

Life movement directory.

```asm
; Source    M   X   Instruction       Interpretation
01:D97E   8   8   LDX $02           ; Load a byte index into three words.
01:D980   8   8   JMP ($D983,X)     ; Offset $04 selects the supported pickup path.
```

### 01:DA46

Supported extra-life item rechecks the floor.

```asm
; Source    M   X   Instruction       Interpretation
01:DA46   8   8   JSL $01D614       ; Run the current contact probe.
01:DA4A   8   8   LDA $2B
01:DA4C   8   8   BIT #$04
01:DA4E   8   8   BNE $01:DA59      ; Bit 2 preserves support and permits the lifetime checks.
01:DA50   8   8   LDA #$02
01:DA52   8   8   STA $02           ; Loss of support selects motion phase $02.
01:DA54   8   8   STZ $1C           ; Clear the low vertical speed byte.
01:DA56   8   8   STZ $1D           ; Clear its high byte before returning.
01:DA58   8   8   RTS
```

### 01:DA59

A supported record can skip the lifetime counter or expire before testing contact.

```asm
; Source    M   X   Instruction       Interpretation
01:DA59   8   8   LDA $28
01:DA5B   8   8   BNE $01:DA78      ; Nonzero attachment state skips the lifetime counter.
01:DA5D   8   8   LDA $0B
01:DA5F   8   8   BMI $01:DA78      ; A sign-set parameter also bypasses expiration here.
01:DA61   8   8   LDA $26
01:DA63   8   8   CMP #$3C
01:DA65   8   8   BCS $01:DA69      ; At least 60 visits remaining skips the secondary decrement.
01:DA67   8   8   DEC $27           ; Advance the secondary countdown in the final interval.
01:DA69   8   8   DEC $26           ; Decrement the primary lifetime.
01:DA6B   8   8   BNE $01:DA72      ; Continue only if time remains.
01:DA6D   8   8   LDA #$04
01:DA6F   8   8   STA $01           ; Schedule routine $04 without granting a life on this path.
01:DA71   8   8   RTS
```

### 01:DA72

The secondary counter affects one service but still permits pickup checks.

```asm
; Source    M   X   Instruction       Interpretation
01:DA72   8   8   LDA $27
01:DA74   8   8   BIT #$01
01:DA76   8   8   BNE $01:DA7C      ; An odd secondary counter branches directly to the player test.
01:DA78   8   8   JSL $02D636       ; The other path runs this shared service first.
```

### 01:DA7C

Supported life pickup collision path.

```asm
; Source    M   X   Instruction       Interpretation
01:DA7C   8   8   LDA $0A8E
01:DA7F   8   8   BNE $01:DA97      ; A nonzero $0A8E suppresses collection.
01:DA81   8   8   LDA $09FF
01:DA84   8   8   AND #$7F          ; Mask the HP marker.
01:DA86   8   8   BEQ $01:DA97      ; Reject a player with no value bits left.
01:DA88   8   8   REP #$10          ; Select X16 for the player pointer.
01:DA8A   8  16   LDX #$09D8        ; Use player record $09D8.
01:DA8D   8  16   JSL $04CC5C       ; Test overlap.
01:DA91   8  16   SEP #$10          ; Restore X8 before returning to item code.
01:DA93   8   8   BCC $01:DA97      ; Carry clear skips the reward.
01:DA95   8   8   BRA $01:DAA1      ; A hit enters the shared life grant.
```

### 01:DA97

Missed the life pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:DA97   8   8   JSL $04B94A       ; Continue the ordinary item service.
01:DA9B   8   8   RTS
```

### 01:DA9C

Life routine $04.

```asm
; Source    M   X   Instruction       Interpretation
01:DA9C   8   8   JSL $02D928       ; Release the item through the shared service.
01:DAA0   8   8   RTS
```

### 01:DAA1

The life cap check compares 9 against the stored reserve count.

```asm
; Source    M   X   Instruction       Interpretation
01:DAA1   8   8   LDA #$09
01:DAA3   8   8   CMP $1FB4         ; A holds the upper bound, so carry indicates that the stored count is at most nine.
01:DAA6   8   8   BEQ $01:DAB8      ; Exactly nine skips both the increment and the request.
01:DAA8   8   8   BCS $01:DAAF      ; After equality is excluded, carry set means fewer than nine.
01:DAAA   8   8   STA $1FB4         ; An over-limit byte is repaired to nine.
01:DAAD   8   8   BRA $01:DAB8      ; Skip the increment on repair.
```

### 01:DAAF

Increment once below the cap. All successful contacts retire the pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:DAAF   8   8   LDA #$1A
01:DAB1   8   8   JSL $01802B       ; Issue the CPU-side request on the increment path only.
01:DAB5   8   8   INC $1FB4         ; Add one reserve life.
01:DAB8   8   8   LDA #$04          ; Equal and excessive values join here.
01:DABA   8   8   STA $01           ; Select routine $04 in every case.
01:DABC   8   8   RTS
```

### 00:F4FF

Heart Tank trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:F4FF   8   8   JSL $01E83D       ; Enter the Heart Tank controller with the item direct page still installed.
00:F503   8   8   RTS               ; Return to the item scan.
```

### 01:E83D

Heart Tank main routine selection.

```asm
; Source    M   X   Instruction       Interpretation
01:E83D   8   8   LDX $01           ; Read the even routine offset.
01:E83F   8   8   JMP ($E842,X)     ; Select initialization, active processing or release.
```

### 01:E848

Suppress a Heart Tank whose parameter intersects the ownership mask.

```asm
; Source    M   X   Instruction       Interpretation
01:E848   8   8   LDA $0B           ; The item parameter is used directly as a mask.
01:E84A   8   8   BIT $1FD4         ; Test the intersection with the collected bits.
01:E84D   8   8   BEQ $01:E853      ; A zero intersection permits initialization.
01:E84F   8   8   JML $02D928       ; Otherwise release the duplicate without granting HP.
```

### 01:E853

Initialize the eligible tank.

```asm
; Source    M   X   Instruction       Interpretation
01:E853   8   8   LDA #$02
01:E855   8   8   STA $01           ; Select active routine $02.
01:E857   8   8   STZ $12           ; Clear +$12.
01:E859   8   8   STZ $28           ; Clear attachment state +$28.
01:E85B   8   8   LDA $7F8236       ; Read the setup byte from long WRAM.
01:E85F   8   8   STA $18
01:E861   8   8   LDX $1FAE         ; Index a stage parameter using the current stage.
01:E864   8   8   LDA $B3A2,X
01:E867   8   8   STA $0000         ; Save that byte in scratch.
01:E86A   8   8   LDA $7F8336
01:E86E   8   8   ORA $0000         ; Combine it with a second long WRAM byte.
01:E871   8   8   STA $11           ; Copy the combined flags into the actor.
01:E873   8   8   STA $2F           ; Retain a second copy.
01:E875   8   8   REP #$20
01:E877  16   8   LDA #$D831
01:E87A  16   8   STA $20           ; Install the initial descriptor as a 16-bit address.
01:E87C  16   8   SEP #$20          ; Restore the 8-bit accumulator.
01:E87E   8   8   JSL $02D636       ; Run the common item service.
01:E882   8   8   LDA #$38
01:E884   8   8   STA $16           ; Set the resource group.
01:E886   8   8   LDA #$00
01:E888   8   8   JSL $04B967       ; Initialize the selected state.
01:E88C   8   8   RTL
```

### 01:E88D

Active Heart Tank retention check.

```asm
; Source    M   X   Instruction       Interpretation
01:E88D   8   8   JSL $02D58A       ; Call the shared retention predicate.
01:E891   8   8   BCC $01:E897      ; Carry clear permits processing.
01:E893   8   8   JML $02D917       ; Carry set leaves through the external removal routine.
```

### 01:E897

Heart Tank movement and acquisition directory.

```asm
; Source    M   X   Instruction       Interpretation
01:E897   8   8   JSR $EA43         ; Refresh the descriptor from attachment state.
01:E89A   8   8   LDX $02           ; Load the even movement or reward phase.
01:E89C   8   8   JMP ($E89F,X)     ; Phase $06 selects the acquisition state machine.
```

### 01:E8D7

First motion phase can enter acquisition immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:E8D7   8   8   JSL $01D614       ; Run the terrain service.
01:E8DB   8   8   JSL $01D699       ; Check whether the player can take the tank.
01:E8DF   8   8   BEQ $01:E8ED      ; A miss returns without entering acquisition.
01:E8E1   8   8   LDA #$06
01:E8E3   8   8   STA $02           ; Select phase $06.
01:E8E5   8   8   STZ $03           ; Clear the reward substate.
01:E8E7   8   8   STA $1F4F         ; Mark $1F4F with the phase value.
01:E8EA   8   8   JMP $E95B         ; Run admission in this same item update.
```

### 01:E912

The second movement path can also start acquisition.

```asm
; Source    M   X   Instruction       Interpretation
01:E912   8   8   JSL $01D614       ; Check terrain before the player test.
01:E916   8   8   JSL $01D699       ; Test eligibility and overlap.
01:E91A   8   8   BEQ $01:E928      ; A miss continues the normal item path.
01:E91C   8   8   LDA #$06
01:E91E   8   8   STA $02           ; Set phase $06.
01:E920   8   8   STZ $03           ; Start reward substate zero.
01:E922   8   8   STA $1F4F         ; Publish the phase value.
01:E925   8   8   JMP $E95B         ; Run admission immediately.
```

### 01:E92D

Supported tank verifies floor contact before testing the player.

```asm
; Source    M   X   Instruction       Interpretation
01:E92D   8   8   JSL $01D614       ; Refresh contact data.
01:E931   8   8   LDA $2B
01:E933   8   8   BIT #$04
01:E935   8   8   BNE $01:E940      ; Bit 2 keeps the item supported.
01:E937   8   8   LDA #$02
01:E939   8   8   STA $02           ; If support is lost, select phase $02.
01:E93B   8   8   STZ $1C           ; Clear low vertical speed.
01:E93D   8   8   STZ $1D           ; Clear high vertical speed.
01:E93F   8   8   RTL
```

### 01:E940

Supported pickup entry.

```asm
; Source    M   X   Instruction       Interpretation
01:E940   8   8   JSL $02D636       ; Run the regular item service.
01:E944   8   8   JSL $01D699       ; Call the player test.
01:E948   8   8   BEQ $01:E956      ; A miss branches past acquisition.
01:E94A   8   8   LDA #$06
01:E94C   8   8   STA $02           ; Set phase $06.
01:E94E   8   8   STZ $03           ; Clear the local reward substate.
01:E950   8   8   STA $1F4F         ; Publish $06 to $1F4F.
01:E953   8   8   JMP $E95B         ; Enter the reward directory in the same visit.
```

### 01:D699

Shared Heart Tank contact predicate.

```asm
; Source    M   X   Instruction       Interpretation
01:D699   8   8   LDA $0A8E
01:D69C   8   8   BNE $01:D6BA      ; Block pickup while $0A8E is nonzero.
01:D69E   8   8   LDA $09FF
01:D6A1   8   8   AND #$7F
01:D6A3   8   8   BEQ $01:D6BA      ; Reject zero low-seven-bit player HP.
01:D6A5   8   8   LDA $1F1D
01:D6A8   8   8   BNE $01:D6BA      ; Also require $1F1D to be zero.
01:D6AA   8   8   REP #$10          ; Widen indexes for the player record address.
01:D6AC   8  16   LDX #$09D8        ; Use $09D8 as the player base.
01:D6AF   8  16   JSL $04CC5C       ; Call the shared overlap test.
01:D6B3   8  16   SEP #$10          ; Narrow indexes without changing carry.
01:D6B5   8   8   BCC $01:D6BA      ; Clear carry is a miss.
01:D6B7   8   8   LDA #$01          ; A successful test returns one, with Z clear.
01:D6B9   8   8   RTL
```

### 01:D6BA

Shared pickup rejection.

```asm
; Source    M   X   Instruction       Interpretation
01:D6BA   8   8   LDA #$00          ; Return zero with Z set.
01:D6BC   8   8   RTL
```

### 01:E95B

Acquisition directory with four near pointers.

```asm
; Source    M   X   Instruction       Interpretation
01:E95B   8   8   LDX $03           ; Use local +$03 as the byte offset.
01:E95D   8   8   JMP ($E960,X)     ; Select admission, wait, HP increments or restoration.
```

### 01:E968

Admission writes ownership before applying the capacity gate.

```asm
; Source    M   X   Instruction       Interpretation
01:E968   8   8   LDA $09FF
01:E96B   8   8   AND #$7F          ; Ignore bit 7 for this HP check.
01:E96D   8   8   BEQ $01:E97B      ; Zero HP skips the ownership write and selects retirement.
01:E96F   8   8   LDA $0B           ; Read the supplied parameter as a byte mask.
01:E971   8   8   TSB $1FD4         ; Set every matching ownership bit before reading capacity.
01:E974   8   8   LDA $1FD2
01:E977   8   8   CMP #$20          ; Compare capacity with 32 HP.
01:E979   8   8   BCC $01:E980      ; Only lower values start the timed sequence.
01:E97B   8   8   LDA #$04
01:E97D   8   8   STA $01           ; At or above the limit, release without a timed HP increase.
01:E97F   8   8   RTL
```

### 01:E980

Hold the actor categories and allow the acquiring tank to continue.

```asm
; Source    M   X   Instruction       Interpretation
01:E980   8   8   LDA #$02
01:E982   8   8   STA $03           ; Select waiting substate $02.
01:E984   8   8   LDA #$01
01:E986   8   8   STA $1F25         ; Begin a run of seven byte stores of value 1 to $1F25..2B.
01:E989   8   8   STA $1F26         ; Set $1F26.
01:E98C   8   8   STA $1F27         ; Set $1F27.
01:E98F   8   8   STA $1F28         ; Hold the item category itself, selecting the restricted scan on later visits.
01:E992   8   8   STA $1F29         ; Set $1F29.
01:E995   8   8   STA $1F2A         ; Set $1F2A.
01:E998   8   8   STA $1F2B         ; Set the seventh control byte at $1F2B.
01:E99B   8   8   STA $09E6         ; Write 1 at player +$0E.
01:E99E   8   8   LDA #$80
01:E9A0   8   8   TSB $00           ; Set the tank's active-header bit 7. This enables continued dispatch during the item hold.
01:E9A2   8   8   LDA #$04
01:E9A4   8   8   STA $26           ; Seed the four-update cadence before the long wait.
01:E9A6   8   8   JSL $04D0E8       ; Enter the shared player-state hold helper.
01:E9AA   8   8   LDA #$50
01:E9AC   8   8   STA $27           ; Use +$27 first as an 80-update countdown.
01:E9AE   8   8   LDA #$19
01:E9B0   8   8   JSL $01802B       ; Issue a CPU-side request after initializing the timers.
01:E9B4   8   8   RTL
```

### 01:E9B5

Wait exactly 80 visits before arming the two increments.

```asm
; Source    M   X   Instruction       Interpretation
01:E9B5   8   8   DEC $27           ; Decrement once per dispatch of substate $02.
01:E9B7   8   8   BNE $01:E9C1      ; If time remains, return without touching the four-update counter.
01:E9B9   8   8   LDA #$04
01:E9BB   8   8   STA $03           ; Select increment substate $04.
01:E9BD   8   8   LDA #$02
01:E9BF   8   8   STA $27           ; Repurpose +$27 as two pending increments.
01:E9C1   8   8   RTL               ; There is no increment on the visit that expires the initial wait.
```

### 01:E9C2

Advance one capacity point and one current HP every fourth eligible visit.

```asm
; Source    M   X   Instruction       Interpretation
01:E9C2   8   8   LDA $09FF
01:E9C5   8   8   AND #$7F
01:E9C7   8   8   BEQ $01:E9F4      ; Zero low-seven-bit HP selects restoration immediately.
01:E9C9   8   8   DEC $26           ; Decrement the four-visit countdown.
01:E9CB   8   8   BNE $01:E9F8      ; Nonzero skips both increments but still runs the common tail.
01:E9CD   8   8   LDA #$04
01:E9CF   8   8   STA $26           ; Reset the countdown to four.
01:E9D1   8   8   LDA $1FD2
01:E9D4   8   8   INC A             ; Increment capacity in A.
01:E9D5   8   8   CMP #$20
01:E9D7   8   8   BCC $01:E9DF      ; Below 32, commit directly.
01:E9D9   8   8   LDA #$06
01:E9DB   8   8   STA $03           ; At the ceiling, select restoration before storing the final point.
01:E9DD   8   8   LDA #$20
01:E9DF   8   8   STA $1FD2         ; Commit the new capacity, clamped to 32.
01:E9E2   8   8   INC $09FF         ; Increment the stored HP byte directly.
01:E9E5   8   8   LDA #$80
01:E9E7   8   8   TSB $09FF         ; Force bit 7 to mark an update.
01:E9EA   8   8   LDA #$15
01:E9EC   8   8   JSL $01802B       ; Issue a CPU-side request per committed point.
01:E9F0   8   8   DEC $27           ; Consume one pending increment.
01:E9F2   8   8   BNE $01:E9F8      ; A nonzero remainder leaves the current substate intact, including a prior ceiling decision.
01:E9F4   8   8   LDA #$06
01:E9F6   8   8   STA $03           ; Zero HP or exhausted budget selects restoration substate $06.
01:E9F8   8   8   BRA $01:EA24      ; Branch to the seven-record toggle loop on every visit.
```

### 01:E9FA

Restore the held categories one dispatch after completion.

```asm
; Source    M   X   Instruction       Interpretation
01:E9FA   8   8   STZ $1F25         ; Begin clearing all seven hold bytes.
01:E9FD   8   8   STZ $1F26         ; Clear $1F26.
01:EA00   8   8   STZ $1F27         ; Clear $1F27.
01:EA03   8   8   STZ $1F28         ; Clear the item gate, allowing the scanner to resume normal handling of later slots.
01:EA06   8   8   STZ $1F29         ; Clear $1F29.
01:EA09   8   8   STZ $1F2A         ; Clear $1F2A.
01:EA0C   8   8   STZ $1F2B         ; Clear the last flag at $1F2B.
01:EA0F   8   8   LDA #$04
01:EA11   8   8   STA $01           ; Schedule routine $04 for release.
01:EA13   8   8   LDA #$80
01:EA15   8   8   TRB $00           ; Clear only bit 7 of the record header.
01:EA17   8   8   JSL $04D130       ; Invoke the companion player-state restore helper.
01:EA1B   8   8   BRA $01:EA35      ; Jump to the seven-record reset loop.
```

### 01:EA1D

Retire the tank through the shared item release routine.

```asm
; Source    M   X   Instruction       Interpretation
01:EA1D   8   8   STZ $1F4F         ; Clear the acquisition work flag.
01:EA20   8   8   JML $02D928       ; Tail transfer to the same routine that removes duplicates.
```

### 01:EA24

Increment-substate tail updates seven stride-four fields.

```asm
; Source    M   X   Instruction       Interpretation
01:EA24   8   8   LDX #$18          ; Use offsets $18, $14, $10, $0C, $08, $04 and $00.
01:EA26   8   8   LDA $6003,X
01:EA29   8   8   EOR #$04          ; Toggle bit 2.
01:EA2B   8   8   STA $6003,X       ; Write the result to DBR:$6003 + X.
01:EA2E   8   8   DEX
01:EA2F   8   8   DEX
01:EA30   8   8   DEX
01:EA31   8   8   DEX
01:EA32   8   8   BPL $01:EA26      ; Repeat until the 8-bit index underflows.
01:EA34   8   8   RTL
```

### 01:EA35

Restoration tail resets the same fields.

```asm
; Source    M   X   Instruction       Interpretation
01:EA35   8   8   LDX #$18          ; Start at the highest of the seven offsets.
01:EA37   8   8   LDA #$34
01:EA39   8   8   STA $6003,X       ; Set each field to $34 without reading its prior value.
01:EA3C   8   8   DEX
01:EA3D   8   8   DEX
01:EA3E   8   8   DEX
01:EA3F   8   8   DEX
01:EA40   8   8   BPL $01:EA37      ; After stepping down by four, repeat for nonnegative offsets.
01:EA42   8   8   RTL
```

## Sources

- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `tools/parity/test_native_event_handlers.py`
- `tools/parity/build_pause_menu_fixtures.py`
- `XSharpShared/Engine/Consts.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/Entities/Items/HeartTank.cs`
- `XSharp/Engine/Entities/Player.cs`

## Open questions

- No emulator, movie or test suite was run. Counts are invocations of the selected item or stage handler. The death wait can be shortened by the observed completion signal. Timing in displayed frames and ordering of the HP service relative to the first playable update are unverified.
- The generic path in BaseEngine.StartHeartTankAcquiring schedules two increments after delays of 84 and 4. Its HeartTankAcquiringStep increments both values without the per-step 32-point ceiling or low-seven-bit HP check shown here. GameManager.OnLevelLoaded separately derives normal capacity from the Heart Tank count unless an override applies. The reachability of over-limit or interrupted cases through the X3 host remains unproven.
- The native stage $0C rewrite deserves a checkpoint-specific test. BaseEngine.LoadLevel() passes the current checkpoint point on reload. This review did not establish every upstream selection path or prove a live mismatch.
- The sign-set signal producer uses local +$B6. Its full input history, the continuation of stage phase $10, contents of the relocated $7E:26A6 service and choices inside $00:EEEE are outside the reviewed paths. No alternate-character or game-over menu behavior is inferred.
- The pickup logic proves use of an ownership byte mask. It does not enumerate level placements or establish that every supplied mask is one-hot. The supported extra-life collision path is representative. Its other movement handlers and the functions behind external collision predicates were not exhaustively reviewed.
