# X3 — Ray Splasher arm emitter, independent rays and delayed trail release

X3 USA revision 00, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. The weapon pool is separate from stage placements. XSharp Ray Splasher tests independently identify the exact $06:B9C8 and $06:E18E heading and velocity tables and the $06:B9C4 ray box. The $0B emitter follows the player pose, requests independent $1C rays every eighth successful attachment visit before age 60 and increments $1F35. The scheduler reads this counter twice. Initialization in an early pass can enable a later pass on the same update. Seven ordinary attempts can therefore span fewer than 60 game updates. A failed allocation consumes a scheduled opportunity without advancing the ordinal. Each ray writes a 32-sample history in bank $7F. Up to two independent $0F effects read older entries until an invalid X marker. Ray retirement drains that history before freeing its occupancy bit. The C# Arm and FireRay methods use the same 60-count stop and advance the pattern only on success. The managed frame guard skips an update in the creation frame. Comparing that guard to the two native pass tests requires a schedule trace.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Emitter $0B, 64-byte weapon slot | +$01 | 1 | Even mode. Zero initializes, two updates, ten cleans up. Modes four, six and eight schedule ten. | `01:A18B`, `01:A19E`, `01:A1EF`, `01:A203` |
| Emitter $0B, 64-byte weapon slot | +$05 | 2 | Muzzle X relative to player integer X. Copied to each shot. | `01:8C76`, `01:A237` |
| Emitter $0B, 64-byte weapon slot | +$08 | 2 | Muzzle Y relative to player integer Y. Copied to each shot. | `01:8C58`, `01:A23C` |
| Emitter $0B, 64-byte weapon slot | +$0A | 1 | Player weapon selector $0B. The same table handles $1C children. | `80:DBFF` |
| Emitter $0B, 64-byte weapon slot | +$11 | 1 | Player mask $70 plus six, with facing bit six refreshed on each admitted visit. | `01:A1B6`, `01:A1DE`, `01:8C2D` |
| Emitter $0B, 64-byte weapon slot | +$30 | 1 | Incremented on setup. No local test before update. | `01:A1AA` |
| Emitter $0B, 64-byte weapon slot | +$31 | 2 | Frame-change table offset $E2DC, also installed on the shot. | `01:A1C1`, `01:A29C` |
| Emitter $0B, 64-byte weapon slot | +$37 | 1 | Age in successful attachment visits. Stops on 60 before the cadence test. | `01:A1BA`, `01:A1E5`, `01:A1E7` |
| Emitter $0B, 64-byte weapon slot | +$3D | 1 | Next ordinal. Starts at zero and advances modulo eight only on success. | `01:A1B8`, `01:A22B`, `01:A233` |
| Shot $1C, 64-byte weapon slot | +$01 | 1 | Even mode for setup, movement, transition or drain. | `01:A223`, `01:A243`, `01:A2D7`, `01:A2FF` |
| Shot $1C, 64-byte weapon slot | +$02 | 1 | Transition latch or three-step retirement cursor. | `01:A258`, `01:A2E6`, `01:A30A`, `01:A314`, `01:A325` |
| Shot $1C, 64-byte weapon slot | +$0B | 1 | Heading ordinal. Bit seven selects the alternate 16-entry table. | `01:A22D`, `01:A264`, `01:B904` |
| Shot $1C, 64-byte weapon slot | +$0E | 1 | Residual status after the weapon dispatcher clears bit seven. Zero starts the drain path. | `80:DBFD`, `01:A2CB` |
| Shot $1C, 64-byte weapon slot | +$11 | 1 | Inherited facing bit six determines the half-turn on ordinary shots. | `01:A228`, `01:A26C` |
| Shot $1C, 64-byte weapon slot | +$1A | 2 | Signed X speed, eight times vector X in 1/256 pixel units. | `01:A289` |
| Shot $1C, 64-byte weapon slot | +$1C | 2 | Signed upward speed, eight times vector Y. | `01:A292` |
| Shot $1C, 64-byte weapon slot | +$20 | 2 | Descriptor offset $B9C4, centered with half extents eight and eight under DB $06. | `01:A297` |
| Shot $1C, 64-byte weapon slot | +$37 | 1 | Eight-decrement delay before releasing the history mask. | `01:A31A`, `01:A31D` |
| Shot $1C, 64-byte weapon slot | +$38 | 1 | One-hot occupancy bit retained until release. | `01:A2AD`, `01:A327` |
| Shot $1C, 64-byte weapon slot | +$39 | 2 | History offset in bank $7F, equal to $B800 plus 128 per selected block. | `01:A2BF`, `01:A355`, `01:A374`, `01:A3AA` |
| Shot $1C, 64-byte weapon slot | +$3D | 1 | Next history write offset. Four bytes per sample with a 128-byte wrap. | `01:A2AF`, `01:A351`, `01:A366`, `01:A383`, `01:85C4` |
| Follower $0F, 32-byte effect slot | +$0B | 1 | Ordinal one then zero. Selects history displacement in the effect reader. | `01:A3A1`, `01:85BB` |
| Follower $0F, 32-byte effect slot | +$0C | 2 | Shot direct-page address. | `01:A3A7`, `01:85C2` |
| Follower $0F, 32-byte effect slot | +$1A | 2 | Copied offset to the same bank $7F history block. | `01:A3AC`, `01:85D6`, `01:85ED` |
| Shared low WRAM | $0A0D | 1 | Outstanding weapon counter. The player increments +$35, then the emitter decrements this on release. Its children perform neither update here. | `01:A206`, `04:A474` |
| Shared low WRAM | $1F35 | 1 | Ordering counter incremented during emitter setup and decremented during release. | `01:A1AC`, `01:A209`, `80:D992`, `80:D9D8` |
| Shared low WRAM | $1F64 | 1 | Occupancy mask for eight history blocks. Lowest available bit allocated first. | `01:A338`, `01:A347`, `01:A329` |
| Shared low WRAM | $0A82 | 1 | Follower count incremented at initialization and decremented on an invalid X sample. | `01:8582`, `01:85E0` |
| ROM bank $06 | $B9C8 | 8 | Ordinary heading indices 7, 9, 8, 7, 9, 6, 10, 0. An uninterrupted emitter has only seven attempts. | `01:A269` |
| ROM bank $06 | $B9D0 | 16 | Alternate heading bytes for the separate high-bit constructor. | `01:A27A`, `01:B904` |
| ROM bank $06 | $B7DA | 4 | The two signed displacements used by these followers are -8 and -12 bytes relative to the next write cursor. | `01:85CB` |
| Player D = $09D8 | +$33 | 1 | Special weapon selector. Value ten gives row index five before adding the variant offset. | `04:A534`, `04:A53A`, `04:A488` |
| ROM bank $06 | $B390 | 1 | Uncharged selector byte at $B38B + 5, giving weapon-pool ID $0B. | `04:A542`, `04:A547` |
| Absolute scratch | $0004 | 2 | Weapon variant offset. The dispatch uses its low byte after the energy service. | `04:A596`, `04:A53E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7BE` | `2B F8` | `80` | `80:F82B` | `80:DC03` | Weapon selector $0B on the bank $80 mirror. |
| `80:F82C` | `8B A1 01` | encoded | `01:A18B` | `80:F82B` | Long operand of the weapon bridge. |
| `01:A190` | `9C A1` | `01` | `01:A19C` | `01:A18D` | Initialize and fall through. |
| `01:A192` | `D5 A1` | `01` | `01:A1D5` | `01:A18D` | Follow the player and emit. |
| `01:A194` | `01 A2` | `01` | `01:A201` | `01:A18D` | Schedule retirement. |
| `01:A196` | `01 A2` | `01` | `01:A201` | `01:A18D` | Same exit for six. |
| `01:A198` | `01 A2` | `01` | `01:A201` | `01:A18D` | Same exit for eight. |
| `01:A19A` | `06 A2` | `01` | `01:A206` | `01:A18D` | Release and decrement counters. |
| `01:A1E1` | `24 8C` | `01` | `01:8C24` | `01:A1E0` | Player-relative attachment service. |
| `01:A1F7` | `10 A2` | `01` | `01:A210` | `01:A1F6` | Allocate a shot. |
| `01:A20D` | `33 D9 02` | encoded | `02:D933` | `01:A20C` | Final release of emitter. |
| `01:A216` | `C4 D8 02` | encoded | `02:D8C4` | `01:A215` | Allocate from the weapon pool. |
| `80:F7E0` | `80 F8` | `80` | `80:F880` | `80:DC03` | Weapon $1C at $F7A8 + $38. |
| `80:F881` | `43 A2 01` | encoded | `01:A243` | `80:F880` | Long target of the emitted shot. |
| `01:A248` | `54 A2` | `01` | `01:A254` | `01:A245` | Initialize shot. |
| `01:A24A` | `CB A2` | `01` | `01:A2CB` | `01:A245` | Move. |
| `01:A24C` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Transition script. |
| `01:A24E` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Same transition. |
| `01:A250` | `E0 A2` | `01` | `01:A2E0` | `01:A245` | Same transition. |
| `01:A252` | `0A A3` | `01` | `01:A30A` | `01:A245` | Drain and retire. |
| `01:A2AB` | `31 A3` | `01` | `01:A331` | `01:A2AA` | Find the first clear bit in the shared trail mask. |
| `01:A2C2` | `B7 A3` | `01` | `01:A3B7` | `01:A2C1` | Initialize the history block. |
| `01:A2C5` | `86 A3` | `01` | `01:A386` | `01:A2C4` | Create follower effects. |
| `01:A32E` | `33 D9 02` | encoded | `02:D933` | `01:A32D` | Final child slot clear. |
| `01:B8E6` | `C4 D8 02` | encoded | `02:D8C4` | `01:B8E5` | Same weapon allocator, alternate shot constructor. |
| `80:F545` | `FA F5` | `80` | `80:F5FA` | `80:DB1B` | Effect $0F from the separate 32-byte pool. |
| `80:F5FB` | `78 85 01` | encoded | `01:8578` | `80:F5FA` | Follower controller. |
| `01:A38C` | `59 D8 02` | encoded | `02:D859` | `01:A38B` | Small effect allocator. |
| `01:85E6` | `28 D9 02` | encoded | `02:D928` | `01:85E5` | Release a follower on the invalid history marker. |
| `80:D9A2` | `9F DB` | `80` | `80:DB9F` | `80:D9A1` | Early ordinary weapon scan. |
| `80:D9E8` | `9F DB` | `80` | `80:DB9F` | `80:D9E7` | Late ordinary weapon scan. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB9F

Scan the ordinary player weapon records.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; First slot $10D8.
80:DBA4  16   8   TCD
80:DBA5  16   8   SEP #$30          ; Normalize both widths to bytes before testing activity.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip an inactive slot.
80:DBAB   8   8   JSR $DBEF         ; Save position and dispatch the weapon.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; A changed restriction flag diverts the remainder of this scan.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Advance 64 bytes.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4      ; Stop before $1318, giving nine slots.
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Scan under restrictions.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Skip an inactive slot.
80:DBCD   8   8   BPL $80:DBD4      ; A positive activity byte skips controller execution.
80:DBCF   8   8   JSR $DBF9         ; A negative byte admits the controller without saving previous positions.
80:DBD2   8   8   BRA $80:DBDC      ; Continue at the restriction check.
```

### 80:DBEF

Select a weapon by twice its ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save integer X.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Save integer Y.
80:DBF9  16   8   SEP #$20          ; Both scan entries continue with byte A.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear the previous high submission bit.
80:DBFF   8   8   LDA $0A
80:DC01   8   8   ASL A             ; Selector $0B becomes offset $16.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Program-bank word at $F7A8 + $16 reaches the bridge.
```

### 80:F82B

Bridge player weapon $0B.

```asm
; Source    M   X   Instruction       Interpretation
80:F82B   8   8   JSL $01A18B       ; Call the bank $01 controller.
80:F82F   8   8   RTS               ; Return to the scan.
```

### 01:A18B

Dispatch the emitter by mode.

```asm
; Source    M   X   Instruction       Interpretation
01:A18B   8   8   LDX $01           ; Read mode +$01 as a byte.
01:A18D   8   8   JMP ($A190,X)     ; Use the raw even offset to read a bank $01 word.
```

### 80:DBD4

Handle passive slots under restriction.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Skip a slot with status bit seven clear.
80:DBD8   8   8   JSL $02D636       ; Resubmit without advancing.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Switch to ordinary processing if restrictions ended.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6      ; Keep the same nine-slot boundary.
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 01:A19C

Set up the emitter and fall straight into the first update.

```asm
; Source    M   X   Instruction       Interpretation
01:A19C   8   8   LDA #$02
01:A19E   8   8   STA $01           ; Select active mode two.
01:A1A0   8   8   LDA #$FF
01:A1A2   8   8   STA $10
01:A1A4   8   8   STA $27           ; Set +$10 and +$27 to $FF.
01:A1A6   8   8   STZ $18
01:A1A8   8   8   STZ $12           ; Use submission selector zero.
01:A1AA   8   8   INC $30           ; Increment the local +$30 byte.
01:A1AC   8   8   INC $1F35         ; Increment the global ordering counter.
01:A1AF   8   8   LDA $09E9
01:A1B2   8   8   AND #$70
01:A1B4   8   8   ORA #$06
01:A1B6   8   8   STA $11           ; Retain player flags $70 and add mask six.
01:A1B8   8   8   STZ $3D           ; Reset the sequence index.
01:A1BA   8   8   STZ $37           ; Clear elapsed time.
01:A1BC   8   8   REP #$20
01:A1BE  16   8   LDA #$E2DC
01:A1C1  16   8   STA $31           ; Install the table offset $E2DC.
01:A1C3  16   8   SEP #$20
01:A1C5   8   8   LDA #$43
01:A1C7   8   8   JSL $01802B       ; Issue the initial command.
01:A1CB   8   8   LDA #$0D
01:A1CD   8   8   STA $16           ; Use assembly $0D.
01:A1CF   8   8   LDA #$0A
01:A1D1   8   8   JSL $04B967       ; Select script ten. There is no return before the active path.
```

### 01:A1D5

Synchronize facing and test the attachment before advancing the clock.

```asm
; Source    M   X   Instruction       Interpretation
01:A1D5   8   8   LDA #$40
01:A1D7   8   8   TRB $11           ; Clear the old facing bit.
01:A1D9   8   8   AND $09E9
01:A1DC   8   8   ORA $11
01:A1DE   8   8   STA $11           ; Merge player facing bit six.
01:A1E0   8   8   JSR $8C24         ; Resolve the position from player state.
01:A1E3   8   8   BCS $01:A1ED      ; Carry set skips the increment and schedules retirement.
01:A1E5   8   8   INC $37           ; Increment age on every successful visit, including initialization.
01:A1E7   8   8   LDA $37
01:A1E9   8   8   CMP #$3C
01:A1EB   8   8   BCC $01:A1F2      ; Unsigned ages below 60 reach the periodic check.
01:A1ED   8   8   LDA #$0A
01:A1EF   8   8   STA $01           ; Age 60 or attachment failure selects mode ten. Cleanup is deferred.
01:A1F1   8   8   RTL
```

### 01:A1F2

Attempt a shot on multiples of eight.

```asm
; Source    M   X   Instruction       Interpretation
01:A1F2   8   8   AND #$07
01:A1F4   8   8   BNE $01:A1F9      ; Ordinary attempts occur at ages 8, 16, 24, 32, 40, 48 and 56.
01:A1F6   8   8   JSR $A210         ; Try to allocate a child regardless of earlier failures.
01:A1F9   8   8   JSL $04B94A       ; Advance the script even if the allocation failed.
01:A1FD   8   8   JML $02D636       ; Finish through submission.
```

### 01:A201

Handle three alternate exit modes.

```asm
; Source    M   X   Instruction       Interpretation
01:A201   8   8   LDA #$0A
01:A203   8   8   STA $01           ; Select mode ten without decrementing counters yet.
01:A205   8   8   RTL
```

### 01:A206

Balance shared counters and release the emitter.

```asm
; Source    M   X   Instruction       Interpretation
01:A206   8   8   DEC $0A0D         ; Decrement outstanding player weapons.
01:A209   8   8   DEC $1F35         ; Decrement the ordering counter incremented at initialization.
01:A20C   8   8   JML $02D933       ; Clear the record through the common weapon service.
```

### 01:A210

Create one independent weapon record for the shot.

```asm
; Source    M   X   Instruction       Interpretation
01:A210   8   8   PHP               ; Save caller widths and flags.
01:A211   8   8   SEP #$20
01:A213   8   8   REP #$10
01:A215   8  16   JSL $02D8C4       ; Request a free slot from the same nine-slot pool.
01:A219   8  16   BNE $01:A241      ; Nonzero aborts before changing the sequence.
01:A21B   8  16   LDA #$1C
01:A21D   8  16   STA $000A,X       ; Set selector $1C for the independent child.
01:A220   8  16   INC $0000,X       ; Activate the slot.
01:A223   8  16   STZ $0001,X       ; Set mode zero.
01:A226   8  16   LDA $11
01:A228   8  16   STA $0011,X       ; Copy the facing and display flags.
01:A22B   8  16   LDA $3D
01:A22D   8  16   STA $000B,X       ; Pass the pre-increment sequence byte.
01:A230   8  16   INC A
01:A231   8  16   AND #$07
01:A233   8  16   STA $3D           ; Only success advances the index modulo eight.
01:A235   8  16   REP #$20
01:A237  16  16   LDA $05
01:A239  16  16   STA $0005,X       ; Copy integer X.
01:A23C  16  16   LDA $08
01:A23E  16  16   STA $0008,X       ; Copy integer Y. No parent address is written here.
01:A241  16  16   PLP               ; Restore saved processor flags on either branch.
```

### 01:A242

Return to the periodic check.

```asm
; Source    M   X   Instruction       Interpretation
01:A242   8   8   RTS               ; Byte A and indexes on this caller path.
```

### 02:D8C4

Scan the weapon slots for a free leading word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30
02:D8C6  16  16   LDX #$10D8        ; Start at $10D8.
02:D8C9  16  16   LDA $0000,X
02:D8CC  16  16   BEQ $02:D8C1      ; Both activity and mode must be zero.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Step by 64.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318
02:D8D7  16  16   BCC $02:D8C9      ; Stop before $1318.
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; On exhaustion return A=1 and word indexes.
02:D8DD   8  16   RTL
```

### 02:D8C1

Signal a free record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Return with Z set, byte A and word X containing the slot address.
02:D8C3   8  16   RTL
```

### 02:D933

Release a weapon record.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Zero activity and mode.
02:D937  16   8   STZ $02           ; Zero the two substate bytes.
02:D939  16   8   STZ $0E           ; Clear submission and script status.
02:D93B  16   8   STZ $2C           ; Also clear the word at +$2C. Other fields can survive reuse.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 80:F880

Bridge the emitted weapon.

```asm
; Source    M   X   Instruction       Interpretation
80:F880   8   8   JSL $01A243       ; The child uses the same dispatch table with selector $1C.
80:F884   8   8   RTS               ; Return to the weapon scan.
```

### 01:A243

Dispatch shot modes independently of emitter lifetime.

```asm
; Source    M   X   Instruction       Interpretation
01:A243   8   8   LDX $01
01:A245   8   8   JMP ($A248,X)     ; Use +$01 as an even offset into six program-bank words.
```

### 01:A254

Choose the ordinary shot heading.

```asm
; Source    M   X   Instruction       Interpretation
01:A254   8   8   INC $01
01:A256   8   8   INC $01           ; Two increments select mode two.
01:A258   8   8   STZ $02           ; Clear the local substate.
01:A25A   8   8   LDA #$FF
01:A25C   8   8   STA $10
01:A25E   8   8   STZ $18
01:A260   8   8   STZ $12
01:A262   8   8   STZ $30           ; Clear the local +$30 status.
01:A264   8   8   LDA $0B
01:A266   8   8   BMI $01:A277      ; A negative parameter uses a separate lookup. Ordinary emitter indices are nonnegative.
01:A268   8   8   TAX
01:A269   8   8   LDA $B9C8,X       ; Read one byte at $06:B9C8 + ordinal.
01:A26C   8   8   BIT $11
01:A26E   8   8   BVS $01:A275      ; BIT copies flag bit six into V. When set, keep the heading.
01:A270   8   8   CLC
01:A271   8   8   ADC #$10          ; Otherwise add half a turn.
01:A273   8   8   AND #$1F          ; Wrap to 32 directions.
01:A275   8   8   BRA $01:A27D      ; Join the vector lookup.
```

### 01:8C24

Use the player pose to select the muzzle anchor.

```asm
; Source    M   X   Instruction       Interpretation
01:8C24   8   8   SEP #$20
01:8C26   8   8   LDA #$40
01:8C28   8   8   TRB $11
01:8C2A   8   8   AND $09E9
01:8C2D   8   8   TSB $11           ; Refresh facing bit six once more.
01:8C2F   8   8   REP #$30
01:8C31  16  16   LDA $09EF
01:8C34  16  16   AND #$007F        ; Keep the low seven bits of $09EF.
01:8C37  16  16   TAX
01:8C38  16  16   LDA $399000,X     ; Read the mapping byte with a long word fetch and mask.
01:8C3C  16  16   AND #$00FF
01:8C3F  16  16   TAX
01:8C40  16  16   BNE $01:8C45      ; A nonzero byte is a displacement offset.
01:8C42  16  16   SEC               ; Zero returns carry set and terminates the emitter.
01:8C43  16  16   BRA $01:8C79      ; Join the width restore.
```

### 01:8C45

Resolve a signed Y,X byte pair on the valid branch.

```asm
; Source    M   X   Instruction       Interpretation
01:8C45  16  16   LDA $399064,X     ; Read the Y byte at $39:9064 + offset.
01:8C49  16  16   AND #$00FF
01:8C4C  16  16   BIT #$0080
01:8C4F  16  16   BEQ $01:8C54
01:8C51  16  16   ORA #$FF00        ; Sign extend the byte when bit seven is set.
01:8C54  16  16   CLC
01:8C55  16  16   ADC $09E0
01:8C58  16  16   STA $08           ; Store player integer Y plus displacement.
01:8C5A  16  16   LDA $399065,X     ; Read the adjacent X displacement.
01:8C5E  16  16   AND #$00FF
01:8C61  16  16   BIT #$0080
01:8C64  16  16   BEQ $01:8C69
01:8C66  16  16   ORA #$FF00
01:8C69  16  16   BIT $09E8         ; A word BIT at $09E8 places $09E9 bit six in V.
01:8C6C  16  16   BVC $01:8C72      ; With bit six clear, skip negation.
01:8C6E  16  16   EOR #$FFFF
01:8C71  16  16   INC A
01:8C72  16  16   CLC
01:8C73  16  16   ADC $09DD
01:8C76  16  16   STA $05           ; Store player integer X plus the adjusted displacement.
01:8C78  16  16   CLC               ; Return with carry clear on success.
01:8C79  16  16   SEP #$30          ; Restore byte widths without changing carry.
01:8C7B   8   8   RTS
```

### 01:A277

Resolve the alternate heading or continue through common shot setup.

```asm
; Source    M   X   Instruction       Interpretation
01:A277   8   8   AND #$7F          ; Strip bit seven for the alternate lookup.
01:A279   8   8   TAX
01:A27A   8   8   LDA $B9D0,X       ; Use $06:B9D0 under the normal data bank.
01:A27D   8   8   ASL A             ; Both paths multiply the heading by four.
01:A27E   8   8   ASL A
01:A27F   8   8   TAX
01:A280   8   8   REP #$20
01:A282  16   8   LDA $06E18E,X     ; Fetch signed X explicitly from bank $06.
01:A286  16   8   ASL A
01:A287  16   8   ASL A
01:A288  16   8   ASL A
01:A289  16   8   STA $1A           ; Three shifts multiply speed by eight.
01:A28B  16   8   LDA $06E190,X
01:A28F  16   8   ASL A
01:A290  16   8   ASL A
01:A291  16   8   ASL A
01:A292  16   8   STA $1C           ; Store the similarly scaled positive-up Y speed.
01:A294  16   8   LDA #$B9C4
01:A297  16   8   STA $20           ; Install descriptor offset $B9C4.
01:A299  16   8   LDA #$E2DC
01:A29C  16   8   STA $31           ; Install the same table offset as the emitter.
01:A29E  16   8   SEP #$20
01:A2A0   8   8   LDA #$0D
01:A2A2   8   8   STA $16
01:A2A4   8   8   LDA #$03
01:A2A6   8   8   JSL $04B967       ; Choose script three.
01:A2AA   8   8   JSR $A331         ; Allocate a trail index in Y and a mask in A.
01:A2AD   8   8   STA $38           ; Save that mask for release.
01:A2AF   8   8   STZ $3D           ; Clear the write cursor and adjacent byte.
01:A2B1   8   8   STZ $3E
01:A2B3   8   8   REP #$20
01:A2B5  16   8   TYA
01:A2B6  16   8   AND #$00FF
01:A2B9  16   8   XBA               ; Swap the zero-extended ordinal into the high byte.
01:A2BA  16   8   LSR A             ; Dividing by two gives a stride of 128.
01:A2BB  16   8   CLC
01:A2BC  16   8   ADC #$B800
01:A2BF  16   8   STA $39           ; Save $B800 + 128 times Y.
01:A2C1  16   8   JSR $A3B7         ; Enter the initializer with word A. It returns with both widths narrowed.
```

### 01:A2CB

Advance a visible shot.

```asm
; Source    M   X   Instruction       Interpretation
01:A2CB   8   8   LDA $0E
01:A2CD   8   8   BEQ $01:A2D5      ; Zero residual status skips movement. The pool has already cleared bit seven.
01:A2CF   8   8   JSL $02D78E       ; Integrate the two signed speeds.
01:A2D3   8   8   BRA $01:A2D9      ; Join the history write.
```

### 01:A2D5

Record one sample even on the rejected path.

```asm
; Source    M   X   Instruction       Interpretation
01:A2D5   8   8   LDA #$0A
01:A2D7   8   8   STA $01           ; Zero status schedules mode ten.
01:A2D9   8   8   JSR $A34B         ; Both branches append integer X and Y.
01:A2DC   8   8   JML $02D636       ; Refresh submission status.
```

### 01:A2E0

Begin the alternate transition shared by modes four, six and eight.

```asm
; Source    M   X   Instruction       Interpretation
01:A2E0   8   8   SEP #$20
01:A2E2   8   8   LDA $02
01:A2E4   8   8   BNE $01:A2F5      ; Substate nonzero selects the ongoing path.
01:A2E6   8   8   INC $02           ; Latch the first visit.
01:A2E8   8   8   LDA #$06
01:A2EA   8   8   JSL $04B967       ; Choose script six.
01:A2EE   8   8   JSR $A369         ; Write an invalid history sample.
01:A2F1   8   8   JML $02D636       ; Submit.
```

### 01:A2F5

Wait for the transition marker.

```asm
; Source    M   X   Instruction       Interpretation
01:A2F5   8   8   JSL $04B94A
01:A2F9   8   8   LDA $0F
01:A2FB   8   8   BPL $01:A303      ; A clear high marker bit defers retirement.
01:A2FD   8   8   LDA #$0A
01:A2FF   8   8   STA $01           ; Schedule mode ten.
01:A301   8   8   STZ $02           ; Reset the substate.
01:A303   8   8   JSR $A369         ; Append another invalid sample on either branch.
01:A306   8   8   JML $02D636
```

### 01:A30A

Dispatch the drain phase.

```asm
; Source    M   X   Instruction       Interpretation
01:A30A   8   8   LDA $02
01:A30C   8   8   BEQ $01:A314      ; Zero starts the delay.
01:A30E   8   8   CMP #$02
01:A310   8   8   BNE $01:A31D      ; Other values except two count down.
01:A312   8   8   BRA $01:A32D      ; Two releases the slot.
```

### 01:A314

Start a delayed release.

```asm
; Source    M   X   Instruction       Interpretation
01:A314   8   8   INC $02           ; Select substate one.
01:A316   8   8   INC $30           ; Increment +$30.
01:A318   8   8   LDA #$08
01:A31A   8   8   STA $37           ; Seed the counter with eight.
01:A31C   8   8   RTL
```

### 01:A31D

Drain the history.

```asm
; Source    M   X   Instruction       Interpretation
01:A31D   8   8   DEC $37
01:A31F   8   8   BEQ $01:A325      ; The eighth decrement goes straight to release of the mask.
01:A321   8   8   JSR $A369         ; Only the seven earlier visits append invalid samples.
01:A324   8   8   RTL
```

### 01:A325

Release the trail allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:A325   8   8   INC $02           ; Advance to substate two.
01:A327   8   8   LDA $38
01:A329   8   8   TRB $1F64         ; Clear only this shot mask from $1F64.
01:A32C   8   8   RTL
```

### 01:A32D

Clear the weapon one visit after releasing the mask.

```asm
; Source    M   X   Instruction       Interpretation
01:A32D   8   8   JML $02D933       ; No decrement of the emitter counters here.
```

### 01:A331

Select the first available history block.

```asm
; Source    M   X   Instruction       Interpretation
01:A331   8   8   LDA #$01
01:A333   8   8   STA $0000         ; Start with one at absolute scratch $0000.
01:A336   8   8   LDY #$00
01:A338   8   8   LDA $1F64         ; Read the occupied mask once.
01:A33B   8   8   LSR A
01:A33C   8   8   BCC $01:A344      ; Stop at the first zero bit shifted out.
01:A33E   8   8   ASL $0000         ; Shift the byte mask and increment Y for each occupied low bit.
01:A341   8   8   INY
01:A342   8   8   BRA $01:A33B      ; There is no explicit full-mask guard.
```

### 01:A344

Commit the selected mask.

```asm
; Source    M   X   Instruction       Interpretation
01:A344   8   8   LDA $0000
01:A347   8   8   TSB $1F64         ; Set the chosen bit in $1F64. An initial $FF leaves Y=8 and a zero byte mask.
01:A34A   8   8   RTS
```

### 01:A34B

Write one pair of integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:A34B   8   8   REP #$20
01:A34D  16   8   PEA $067F         ; PEA supplies temporary DB $7F and return DB $06.
01:A350  16   8   PLB
01:A351  16   8   LDY $3D           ; Read the byte cursor.
01:A353  16   8   LDA $05
01:A355  16   8   STA ($39),Y       ; Write X to the buffer.
01:A357  16   8   INY
01:A358  16   8   INY
01:A359  16   8   LDA $08
01:A35B  16   8   STA ($39),Y       ; Write Y two bytes later.
01:A35D  16   8   PLB               ; Restore bank $06.
01:A35E  16   8   SEP #$20
01:A360   8   8   TYA
01:A361   8   8   CLC
01:A362   8   8   ADC #$02
01:A364   8   8   AND #$7F          ; The net step is four modulo 128.
01:A366   8   8   STA $3D           ; Save the new cursor.
01:A368   8   8   RTS
```

### 01:A369

Write an invalid sample.

```asm
; Source    M   X   Instruction       Interpretation
01:A369   8   8   REP #$20
01:A36B  16   8   PEA $067F
01:A36E  16   8   PLB               ; Switch to bank $7F.
01:A36F  16   8   LDY $3D
01:A371  16   8   LDA #$FFFF
01:A374  16   8   STA ($39),Y       ; Store $FFFF for X.
01:A376  16   8   INY
01:A377  16   8   INY
01:A378  16   8   STA ($39),Y       ; Store $FFFF for Y.
01:A37A  16   8   PLB               ; Restore bank $06.
01:A37B  16   8   SEP #$20
01:A37D   8   8   TYA
01:A37E   8   8   CLC
01:A37F   8   8   ADC #$02
01:A381   8   8   AND #$7F
01:A383   8   8   STA $3D           ; Advance by four modulo 128.
01:A385   8   8   RTS
```

### 01:A386

Request two followers in the 32-byte effect pool.

```asm
; Source    M   X   Instruction       Interpretation
01:A386   8   8   REP #$10
01:A388   8  16   LDY #$0001        ; Begin with ordinal one.
01:A38B   8  16   JSL $02D859
01:A38F   8  16   BNE $01:A3B4      ; A failed request ends the loop, preserving any earlier follower.
01:A391   8  16   LDA #$0F
01:A393   8  16   STA $000A,X       ; Set effect ID $0F.
01:A396   8  16   LDA #$88
01:A398   8  16   STA $0000,X       ; Activity $88 also permits restricted dispatch.
01:A39B   8  16   LDA $11
01:A39D   8  16   STA $0011,X       ; Copy shot flags.
01:A3A0   8  16   TYA
01:A3A1   8  16   STA $000B,X       ; Pass ordinal one then zero.
01:A3A4   8  16   REP #$20
01:A3A6  16  16   TDC
01:A3A7  16  16   STA $000C,X       ; Store the weapon direct-page base at effect +$0C.
01:A3AA  16  16   LDA $39
01:A3AC  16  16   STA $001A,X       ; Store the history offset at effect +$1A.
01:A3AF  16  16   SEP #$20
01:A3B1   8  16   DEY
01:A3B2   8  16   BPL $01:A38B      ; Include ordinal zero.
01:A3B4   8  16   SEP #$10          ; Restore byte indexes.
01:A3B6   8   8   RTS
```

### 01:A3B7

Initialize the 128-byte block.

```asm
; Source    M   X   Instruction       Interpretation
01:A3B7  16   8   REP #$30
01:A3B9  16  16   PEA $067F
01:A3BC  16  16   PLB               ; Switch DB to $7F.
01:A3BD  16  16   LDY #$007E        ; Start at offset 126.
01:A3C0  16  16   LDA #$7F00
01:A3C3  16  16   STA ($39),Y       ; Initialize each word to $7F00. The end marker is $FFFF.
01:A3C5  16  16   DEY
01:A3C6  16  16   DEY
01:A3C7  16  16   BPL $01:A3C3      ; Step down by two through offset zero.
01:A3C9  16  16   PLB               ; Restore DB $06.
01:A3CA  16  16   SEP #$30          ; Return with byte widths.
01:A3CC   8   8   RTS
```

### 01:B8E0

Identify the other constructor feeding the same shot controller.

```asm
; Source    M   X   Instruction       Interpretation
01:B8E0   8   8   PHP
01:B8E1   8   8   SEP #$20
01:B8E3   8   8   REP #$10
01:B8E5   8  16   JSL $02D8C4
01:B8E9   8  16   BNE $01:B913      ; Abort if the weapon pool is full.
01:B8EB   8  16   LDA #$1C
01:B8ED   8  16   STA $000A,X       ; Reuse child selector $1C.
01:B8F0   8  16   INC $0000,X
01:B8F3   8  16   STZ $0001,X
01:B8F6   8  16   LDA $11
01:B8F8   8  16   STA $0011,X
01:B8FB   8  16   LDA $3D
01:B8FD   8  16   INC A
01:B8FE   8  16   AND #$0F          ; This constructor advances the ordinal first and keeps four bits.
01:B900   8  16   STA $3D
01:B902   8  16   ORA #$80
01:B904   8  16   STA $000B,X       ; Set bit seven, selecting the alternate lookup at $01:A277.
01:B907   8  16   REP #$20
01:B909  16  16   LDA $05
01:B90B  16  16   STA $0005,X
01:B90E  16  16   LDA $08
01:B910  16  16   STA $0008,X
01:B913  16  16   PLP               ; Restore saved status.
```

### 80:DB17

Dispatch ordinary effects by ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A             ; Double $0F.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Select the word at $F527 + $1E.
```

### 80:F5FA

Resolve the two trail followers.

```asm
; Source    M   X   Instruction       Interpretation
80:F5FA   8   8   JSL $018578       ; Call the effect controller.
80:F5FE   8   8   RTS               ; Return to the effect scan.
```

### 01:8578

Initialize followers with ordinal zero or one.

```asm
; Source    M   X   Instruction       Interpretation
01:8578   8   8   LDX $01
01:857A   8   8   BNE $01:85B9      ; An already initialized record skips directly to the read.
01:857C   8   8   LDA #$88
01:857E   8   8   STA $00
01:8580   8   8   INC $01
01:8582   8   8   INC $0A82         ; Count this follower once.
01:8585   8   8   LDA #$FF
01:8587   8   8   STA $10
01:8589   8   8   LDA #$02
01:858B   8   8   STA $12
01:858D   8   8   LDA $0B
01:858F   8   8   AND #$F0
01:8591   8   8   BNE $01:85A4      ; The two observed ordinals both have a clear high nibble.
01:8593   8   8   STZ $18
01:8595   8   8   LDA #$0D
01:8597   8   8   STA $16
01:8599   8   8   LDA #$04
01:859B   8   8   CLC
01:859C   8   8   ADC $0B           ; Choose script four or five.
01:859E   8   8   JSL $04B967
01:85A2   8   8   BRA $01:85B7      ; Skip the unrelated high-nibble constructor.
```

### 01:85B7

Prepare the first history read.

```asm
; Source    M   X   Instruction       Interpretation
01:85B7   8   8   REP #$20          ; Widen A after initialization.
```

### 01:85B9

Read an older sample or release on the invalid marker.

```asm
; Source    M   X   Instruction       Interpretation
01:85B9  16   8   REP #$30          ; Widen both registers. Later updates can also enter this instruction with byte A.
01:85BB  16  16   LDA $0B
01:85BD  16  16   AND #$00FF
01:85C0  16  16   ASL A
01:85C1  16  16   TAY
01:85C2  16  16   LDX $0C           ; Fetch the owning shot address.
01:85C4  16  16   LDA $003D,X       ; Read its next write offset.
01:85C7  16  16   AND #$00FF
01:85CA  16  16   CLC
01:85CB  16  16   ADC $B7DA,Y       ; Add -8 for ordinal zero or -12 for ordinal one.
01:85CE  16  16   AND #$007F        ; Wrap the byte displacement modulo 128.
01:85D1  16  16   TAY
01:85D2  16  16   PEA $067F
01:85D5  16  16   PLB               ; Use DB $7F.
01:85D6  16  16   LDA ($1A),Y       ; Read the X sample.
01:85D8  16  16   CMP #$FFFF
01:85DB  16  16   BNE $01:85E9      ; Only $FFFF ends the effect. The initial $7F00 fill takes the ordinary path.
01:85DD  16  16   PLB               ; Restore DB $06.
01:85DE  16  16   SEP #$20
01:85E0   8  16   DEC $0A82         ; Balance the follower count.
01:85E3   8  16   LDA #$FF
01:85E5   8  16   JML $02D928       ; Release the effect with word indexes still selected.
```

### 01:85E9

Use the sampled coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:85E9  16  16   STA $05           ; Store the integer X word.
01:85EB  16  16   INY
01:85EC  16  16   INY
01:85ED  16  16   LDA ($1A),Y
01:85EF  16  16   STA $08           ; Store Y from the next word.
01:85F1  16  16   PLB               ; Restore bank $06.
01:85F2  16  16   SEP #$30
01:85F4   8   8   JSL $04B94A       ; Advance the script.
01:85F8   8   8   JML $02D636       ; Submit the follower.
```

### 80:D98F

Test the order counter before enemy processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D98F   8   8   STZ $0A04
80:D992   8   8   LDA $1F35
80:D995   8   8   BNE $80:D9B1      ; A nonzero counter skips the early weapon pass.
80:D997   8   8   LDA $1F25
80:D99A   8   8   BEQ $80:D9A1      ; With zero order counter and no restriction, select the ordinary weapon pass.
80:D99C   8   8   JSR $DBC1         ; Otherwise select the restricted pass.
80:D99F   8   8   BRA $80:D9A4
```

### 80:D9A1

Execute the early ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D9A1   8   8   JSR $DB9F         ; An initializing emitter can increment $1F35 here.
```

### 80:D9D8

Read the order counter again after the enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D8   8   8   LDA $1F35
80:D9DB   8   8   BEQ $80:D9F7      ; Skip the late pass only if the counter is now zero.
80:D9DD   8   8   LDA $1F25
80:D9E0   8   8   BEQ $80:D9E7      ; A zero restriction selects the ordinary pass.
80:D9E2   8   8   JSR $DBC1         ; Otherwise run the restricted pass.
80:D9E5   8   8   BRA $80:D9EA
```

### 80:D9E7

Execute the late ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D9E7   8   8   JSR $DB9F         ; A zero-to-one change in the first pass can admit a second visit in this same schedule.
```

### 01:A2C4

Continue with the widths returned by the initializer.

```asm
; Source    M   X   Instruction       Interpretation
01:A2C4   8   8   JSR $A386         ; $01:A3CA narrowed both A and X. Try to create the two followers.
01:A2C7   8   8   JML $02D636       ; Submit the shot.
```

### 04:A534

Map the selected special weapon to a slot ID.

```asm
; Source    M   X   Instruction       Interpretation
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A      ; Selector $12 bypasses this lookup.
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A             ; Divide the byte selector by two.
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; Add the scratch row offset.
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; With selector $0A and offset zero, $06:B390 yields $0B.
04:A545   8  16   BMI $04:A553      ; A negative byte skips the slot ID write.
04:A547   8  16   STA $000A,Y       ; Write the result into the record addressed by Y.
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y
04:A552   8  16   TYX               ; Return the slot base in X.
04:A553   8  16   SEP #$20
04:A555   8  16   RTS
```

### 04:A470

Activate the selected weapon on this firing path.

```asm
; Source    M   X   Instruction       Interpretation
04:A470   8  16   LDA $3D
04:A472   8  16   BNE $04:A4C5      ; A nonzero +$3D bypasses activation.
04:A474   8  16   INC $35           ; Increment player +$35, absolute $0A0D.
04:A476   8  16   INC $0000,X       ; Activate the record.
04:A479   8  16   STZ $0018,X
04:A47C   8  16   LDA $59
04:A47E   8  16   BEQ $04:A485
04:A480   8  16   LDA $A9
04:A482   8  16   STA $0018,X
04:A485   8  16   LDY #$0000
04:A488   8  16   LDA $33
04:A48A   8  16   BNE $04:A48E      ; Special weapons keep parameter zero.
04:A48C   8  16   LDY $B6
04:A48E   8  16   TYA
04:A48F   8  16   STA $000B,X       ; Store the launch parameter.
04:A492   8  16   LDA $1F1E
04:A495   8  16   AND #$FF
04:A497   8  16   TAY
04:A498   8  16   LDA $B3DB,Y       ; Read follow-up behavior through the stored launch index.
04:A49B   8  16   BEQ $04:A4C5
04:A49D   8  16   CMP #$02
04:A49F   8  16   BCC $04:A4A5
04:A4A1   8  16   STA $B8
04:A4A3   8  16   BRA $04:A4C5      ; Finish this branch through the common exit.
```

### 04:A596

Select the ordinary row on the successful energy path.

```asm
; Source    M   X   Instruction       Interpretation
04:A596  16   8   STZ $0004         ; Clear the word offset before testing the saved request type.
04:A599  16   8   LDA $0006
04:A59C  16   8   AND #$00FF
04:A59F  16   8   CMP #$0004
04:A5A2  16   8   BNE $04:A5D0      ; Values other than four retain offset zero. Type four can instead reach the offset-eleven store at $04:A5CD.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `XSharp.Tests/RaySplasherTests.cs`
- `XSharp.Tests/RaySplasherInterruptionTests.cs`
- `XSharp/Engine/Entities/Weapons/X3RaySplasherWeapon.cs`

## Open questions

- Timing is counted in admitted controller visits. Slot order, restrictions and allocation pressure affect exact visibility and overlap. No live trace or managed tests were run.
- The mask search yields index eight and mask zero if all eight low bits were already occupied. Reachability of that case is unproven. The alternate constructor is included only to explain the high-bit heading path.
- The pose offsets and descriptor reads use the normal DB $06 convention except for explicit long or temporary-bank accesses. External collision writers of modes four, six and eight are outside this trace.
