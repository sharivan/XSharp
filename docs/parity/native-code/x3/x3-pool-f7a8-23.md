# X3 — Hawk Ride Armor missile pair and termination effects

X3 USA, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. This weapon directory has no direct stage-placement family. The $0CC8 vehicle record supplies a dynamic producer. Model two selects Hawk ID $23 from $06:B545, while model three selects Frog ID $24. The ordinary and negative restricted paths converge at $80:DBF9. The word at $80:F7EE selects $80:F899, whose long call enters $01:C8AF. Program bank $01 supplies five phase words. Short data reads assume DBR $06, consistent with $80:8038. The six-shot gate tests the existing count once. With five counted shots and two available slots the emitter can reach seven. One free slot admits only parameter one. Failure after admission still leaves the vehicle action selected. An unused slot is a zero word, not simply a zero first byte. The direction bit is copied at allocation. Integer launch coordinates come from the vehicle when the weapon first dispatches. Facing bit six clear produces offsets -6 then -48 and velocity -6 pixels per movement call. Setting the bit gives +6 then +48 and velocity +6. Both begin at vehicle Y plus two. The separate launch effect starts eight pixels behind the shot. Creation leaves the shot's packed fraction bytes intact. Flight tests the previous visibility before integrating X, so crossing outside camera-relative X [-32,288) or Y [-32,256) publishes a zero flag and the next eligible call retires the shot. Queue saturation alone does not clear the visible flag. No local lifetime countdown or Y integrator was found. The offscreen exit, phase-four effect at the current position and phase-six/eight contact effect at saved coordinates all debit the shared counter once. The latter two still debit on failed effect allocation. XSharp's Hawk branch agrees on ID, launch order and offsets, constant horizontal velocity, the one-time count gate, box and launch effect displacement. Its launcher counts active entities associated with the chassis. This is a different representation from the native vehicle byte.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$00 | 1 | Activity. Creation increments a previously zero byte to one. The restricted loop does not advance a positive record. | `03:A31D`, `80:DBA7`, `80:DBCD`, `02:D935` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$01 | 1 | Even primary offset. Zero initializes, two flies, four takes the current-position exit, six and eight share a contact exit. | `01:C8AF`, `01:C8C0`, `02:D935` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$04 | 3 | Packed X in 16.8 units. The initial word store leaves the fractional byte untouched. The active path adds signed speed with full carry. | `01:C8F7`, `02:D7F6`, `02:D7FA`, `02:D806`, `02:D80E` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$07 | 3 | Packed Y. Initial integer Y is vehicle Y plus two, with no vertical motion in this controller. | `01:C8E3`, `01:C93E`, `04:D6EE` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$0A | 1 | Weapon selector $23 for Hawk. The vehicle model chooses it before allocation. | `03:A323`, `80:DBFF` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$0B | 1 | Launch parameter one first and zero second. The offset lookup uses twice the byte modulo 256. | `03:A327`, `01:C8E5`, `01:C8E7`, `01:C8EB` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$0E | 1 | Previous visibility. A visible slot has $81 and dispatch clears only bit seven, leaving a nonzero flight test. | `80:DBFD`, `01:C952`, `02:D658`, `02:D65F` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$11 | 1 | Vehicle flags OR $29. Bit six negates both spawn offsets and speed via BIT at +$10 in M16. | `03:A32E`, `01:C925`, `01:8CA7` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$12 | 1 | Presentation selector zero. | `01:C8CB`, `02:D663` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$16 | 1 | Group byte $3D. | `01:C8C4` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$18 | 1 | Inherited vehicle +$18. | `01:C8C6`, `01:C8C9` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$1A | 2 | Signed 8.8 horizontal speed, $FA00 for negative six pixels or $0600 for positive six. | `01:C8F9`, `01:C900`, `02:D7F8` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$1E | 2 | Word zeroed on launch. The flight path calls horizontal integration only. | `01:C902`, `01:C95D` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$20 | 2 | Short collision descriptor pointer $BBEA in DBR $06. The four bytes decode as zero center offsets and half-extents nine and five. | `01:C8DA` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$22 | 2 | Prior integer X saved only on the ordinary path. | `80:DBF3` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$24 | 2 | Prior integer Y saved only on the ordinary path. | `80:DBF7` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$2C | 2 | Additional status word cleared with the weapon on retirement. | `02:D93B` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$30 | 1 | A byte cleared during launch. No local consumer determines further semantics. | `01:C8D3` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$33 | 2 | X supplied to the contact effect, distinct from current X. | `04:D771` |
| Weapon record at $10D8 + $40*i, i = 0 through 8 | +$35 | 2 | Y supplied to the contact effect. | `04:D776` |
| WRAM mirror | $0CCD | 2 | Vehicle integer X at base $0CC8 plus five. | `01:C8F4` |
| WRAM mirror | $0CD0 | 2 | Vehicle integer Y. | `01:C8DC` |
| WRAM mirror | $0CE0 | 1 | Vehicle attribute copied on initialization. | `01:C8C6` |
| WRAM mirror | $0D13 | 1 | Vehicle +$4B. Subtract two to index the weapon selection table. | `03:A29B`, `03:A306` |
| WRAM mirror | $0D15 | 1 | Vehicle +$4D. Compare with six once per request, add one per successful weapon allocation and subtract one per weapon exit. | `03:A2F7`, `03:A31B`, `01:C956`, `01:C973` |
| WRAM mirror | $1F25 | 1 | Restriction flag checked before each weapon sweep and after each slot. | `80:D997`, `80:D9DD`, `80:DBAE`, `80:DBDC` |
| WRAM mirror | $1F35 | 1 | Schedules an early sweep when zero and a later sweep when nonzero, each using its observed value. | `80:D992`, `80:D9D8` |
| WRAM mirror | $1E5D | 2 | Integer camera X for visibility. | `02:D63B` |
| WRAM mirror | $1E60 | 2 | Integer camera Y for visibility. | `02:D64A` |
| ROM bank $06 | $B545 | 2 | Launcher IDs in model order, model two uses $23 and model three uses $24. | `03:A30C` |
| ROM bank $06 | $BBEE | 4 | Parameter zero reads signed -48, one reads -6, before the facing transform. | `01:C8EC` |
| Small effect slot | +$0A | 2 | ID and parameter. Launch uses $10 and $0D, phase four uses $02 and $05, and phases six or eight use $09 and $01. | `01:C918`, `01:C91D`, `04:D6BE`, `04:D6CA`, `04:D767`, `04:D76C` |
| Small effect slot | +$1A | 2 | Launch effect receives zero horizontal speed here. The contact effect receives the retiring weapon address instead. | `01:C943`, `04:D77C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7EE` | `99 F8` | `80` | `80:F899` | `80:DC03` | Selector $23 doubled to $46 chooses this bank $80 word in table $F7A8. |
| `80:F89A` | `AF C8 01` | encoded | `01:C8AF` | `80:F899` | The three-byte JSL operand contains the controller address, including its program bank. |
| `01:C8B4` | `BE C8` | `01` | `01:C8BE` | `01:C8B1` | Offset zero initializes the shot and attempts one effect. |
| `01:C8B6` | `52 C9` | `01` | `01:C952` | `01:C8B1` | Offset two checks visibility and advances motion. |
| `01:C8B8` | `69 C9` | `01` | `01:C969` | `01:C8B1` | Offset four uses the first termination helper. |
| `01:C8BA` | `6F C9` | `01` | `01:C96F` | `01:C8B1` | Offset six uses the second termination helper. |
| `01:C8BC` | `6F C9` | `01` | `01:C96F` | `01:C8B1` | Offset eight aliases offset six. |
| `01:C8D0` | `67 B9 04` | encoded | `04:B967` | `01:C8CF` | Sequence initialization. |
| `01:C8F0` | `A4 8C 01` | encoded | `01:8CA4` | `01:C8EF` | Transform the spawn offset. |
| `01:C8FD` | `A4 8C 01` | encoded | `01:8CA4` | `01:C8FC` | Transform the initial horizontal velocity. |
| `01:C908` | `2B 80 01` | encoded | `01:802B` | `01:C907` | Issue a single request at startup. |
| `01:C90E` | `59 D8 02` | encoded | `02:D859` | `01:C90D` | Try to allocate a separate small record. |
| `01:C935` | `A4 8C 01` | encoded | `01:8CA4` | `01:C934` | Sign the secondary offset while preserving the allocated X16 address. |
| `01:C94F` | `36 D6 02` | encoded | `02:D636` | `01:C94E` | Publish the initial visibility decision. |
| `01:C95A` | `33 D9 02` | encoded | `02:D933` | `01:C959` | Release a shot on the visibility exit. |
| `01:C95E` | `F3 D7 02` | encoded | `02:D7F3` | `01:C95D` | Shared position update. |
| `01:C962` | `4A B9 04` | encoded | `04:B94A` | `01:C961` | Advance the presentation sequence. |
| `01:C966` | `36 D6 02` | encoded | `02:D636` | `01:C965` | Refresh presentation after movement. |
| `01:C96A` | `E0 D6 04` | encoded | `04:D6E0` | `01:C969` | Phase-four exit helper. |
| `01:C970` | `57 D7 04` | encoded | `04:D757` | `01:C96F` | Phase-six and phase-eight exit helper. |
| `01:C977` | `33 D9 02` | encoded | `02:D933` | `01:C976` | Retire after the shared count update. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Ordinary weapon call with position snapshots. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Restricted weapon call without snapshots. |
| `80:DBD9` | `36 D6 02` | encoded | `02:D636` | `80:DBD8` | Conditional visibility path. |
| `04:D6E4` | `00 80 01` | encoded | `01:8000` | `04:D6E3` | Phase-four request. |
| `04:D75D` | `59 D8 02` | encoded | `02:D859` | `04:D75C` | Allocate a contact effect on phase six or eight. |
| `03:A316` | `C4 D8 02` | encoded | `02:D8C4` | `03:A315` | Allocate from the weapon pool. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Effect allocation for phase four. |
| `02:D66C` | `8F D6` | `02` | `02:D68F` | `02:D669` | Visibility selector zero resolves to this presentation path. |
| `03:A2A9` | `F7 A2` | `03` | `03:A2F7` | `03:A2A8` | Shared pre-volley count gate. |
| `03:A2C4` | `F7 A2` | `03` | `03:A2F7` | `03:A2C3` | Shared pre-volley count gate. |
| `03:A2E6` | `F7 A2` | `03` | `03:A2F7` | `03:A2E5` | Shared pre-volley count gate. |
| `03:A2B4` | `01 A3` | `03` | `03:A301` | `03:A2B3` | Enter the same allocation path as the other vehicle firing routes. |
| `80:D99D` | `C1 DB` | `80` | `80:DBC1` | `80:D99C` | Restricted weapon sweep. |
| `80:D9E3` | `C1 DB` | `80` | `80:DBC1` | `80:D9E2` | Restricted weapon sweep. |
| `80:D9A2` | `9F DB` | `80` | `80:DB9F` | `80:D9A1` | Ordinary weapon sweep. |
| `80:D9E8` | `9F DB` | `80` | `80:DB9F` | `80:D9E7` | Ordinary weapon sweep. |
| `80:F52B` | `B9 F5` | `80` | `80:F5B9` | `80:DB1B` | Phase-four effect uses a two-byte slot in bank $80. |
| `80:F5BA` | `1C F3 01` | encoded | `01:F31C` | `80:F5B9` | Phase-four effect reaches its own long entry, independent of the weapon state table. |
| `80:F539` | `DC F5` | `80` | `80:F5DC` | `80:DB1B` | Phase-six and phase-eight effect uses a two-byte slot in bank $80. |
| `80:F5DD` | `DE F4 01` | encoded | `01:F4DE` | `80:F5DC` | Phase-six and phase-eight effect reaches its own long entry, independent of the weapon state table. |
| `80:F547` | `FF F5` | `80` | `80:F5FF` | `80:DB1B` | Launch effect uses a two-byte slot in bank $80. |
| `80:F600` | `63 F2 02` | encoded | `02:F263` | `80:F5FF` | Launch effect reaches its own long entry, independent of the weapon state table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F899

Call the controller through its bank $80 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F899   8   8   JSL $01C8AF       ; The long operand selects $01:C8AF with D pointing at the selected slot.
80:F89D   8   8   RTS               ; Return to the pool sweep.
```

### 01:C8AF

Dispatch by an existing primary state offset.

```asm
; Source    M   X   Instruction       Interpretation
01:C8AF   8   8   LDX $01           ; Read the byte at +$01. The dispatcher does not double or clamp the state here.
01:C8B1   8   8   JMP ($C8B4,X)     ; The five words are local to program bank $01. The final two share a destination.
```

### 01:C8BE

Initialize from the vehicle and the producer's parameter.

```asm
; Source    M   X   Instruction       Interpretation
01:C8BE   8   8   LDA #$02
01:C8C0   8   8   STA $01           ; Set phase two for the next eligible update.
01:C8C2   8   8   LDA #$3D
01:C8C4   8   8   STA $16           ; Set the presentation group to $3D.
01:C8C6   8   8   LDA $0CE0
01:C8C9   8   8   STA $18           ; Copy vehicle +$18.
01:C8CB   8   8   STZ $12           ; Select presentation queue offset zero.
01:C8CD   8   8   LDA #$03
01:C8CF   8   8   JSL $04B967       ; Initialize sequence three.
01:C8D3   8   8   STZ $30           ; Clear +$30 before publishing the collision record.
01:C8D5   8   8   REP #$20
01:C8D7  16   8   LDA #$BBEA
01:C8DA  16   8   STA $20           ; Install the word $BBEA.
01:C8DC  16   8   LDA $0CD0
01:C8DF  16   8   CLC
01:C8E0  16   8   ADC #$0002
01:C8E3  16   8   STA $08           ; Set integer Y to vehicle Y plus two pixels.
01:C8E5  16   8   LDA $0B
01:C8E7  16   8   AND #$00FF        ; Use only the low byte at +$0B. The adjacent byte is discarded.
01:C8EA  16   8   ASL A
01:C8EB  16   8   TAX               ; X8 truncates the doubled parameter to a byte.
01:C8EC  16   8   LDA $BBEE,X       ; Read a horizontal offset from the adjacent word table.
01:C8EF  16   8   JSL $018CA4       ; Transform the offset using the facing helper.
01:C8F3  16   8   CLC
01:C8F4  16   8   ADC $0CCD
01:C8F7  16   8   STA $05           ; Write integer X relative to the vehicle.
01:C8F9  16   8   LDA #$FA00
01:C8FC  16   8   JSL $018CA4       ; Apply the same transform to the constant $FA00.
01:C900  16   8   STA $1A           ; Write the resulting horizontal velocity word.
01:C902  16   8   STZ $1E           ; Zero both bytes at +$1E.
01:C904  16   8   LDA #$0051
01:C907  16   8   JSL $01802B       ; Issue request $51 before the allocation attempt.
01:C90B  16   8   SEP #$20          ; Restore byte A.
```

### 01:C90D

Attempt to create a separate effect without blocking the shot.

```asm
; Source    M   X   Instruction       Interpretation
01:C90D   8   8   JSL $02D859       ; Search the $1818 small-record pool. This returns X16, independent of the current weapon direct page.
```

### 01:C911

Receive the wide-index allocation result and place the launch effect.

```asm
; Source    M   X   Instruction       Interpretation
01:C911   8  16   BNE $01:C94C      ; Failure skips all effect stores and still takes the shot's presentation tail.
01:C913   8  16   INC $0000,X       ; A successful empty slot becomes active.
01:C916   8  16   LDA #$10
01:C918   8  16   STA $000A,X       ; Write ID $10 into the separate effect namespace.
01:C91B   8  16   LDA #$0D
01:C91D   8  16   STA $000B,X       ; Write parameter $0D.
01:C920   8  16   LDA #$10
01:C922   8  16   STA $0002,X       ; Set its secondary field to $10. No primary phase is written here.
01:C925   8  16   LDA $11
01:C927   8  16   AND #$70          ; Pass only parent bits four, five and six.
01:C929   8  16   STA $0011,X
01:C92C   8  16   STZ $0018,X       ; Clear the effect attribute byte.
01:C92F   8  16   REP #$20
01:C931  16  16   LDA #$0008
01:C934  16  16   JSL $018CA4       ; Transform eight using the current weapon facing.
01:C938  16  16   CLC
01:C939  16  16   ADC $05
01:C93B  16  16   STA $0005,X       ; The effect begins at shot X plus the signed offset.
01:C93E  16  16   LDA $08
01:C940  16  16   STA $0008,X       ; Copy the shot's integer Y.
01:C943  16  16   STZ $001A,X       ; Set the effect's horizontal velocity to zero.
01:C946  16  16   LDA #$0100
01:C949  16  16   STA $001C,X       ; Set the effect's vertical velocity word to $0100.
01:C94C  16  16   SEP #$20          ; Restore M8, also on allocation failure.
01:C94E   8  16   JML $02D636       ; The first shot update ends with presentation. The position step occurs only on a later eligible call.
```

### 01:C952

Consume the previous visibility result before advancing.

```asm
; Source    M   X   Instruction       Interpretation
01:C952   8   8   LDA $0E           ; Read the presentation byte after the scheduler's high-bit clear.
01:C954   8   8   BNE $01:C95D      ; Any remaining bit allows the active path.
01:C956   8   8   DEC $0D15         ; A zero result decrements the shared shot count as a byte.
01:C959   8   8   JML $02D933       ; Direct retirement without either extra termination helper.
```

### 01:C95D

Advance a surviving shot and publish the next visibility result.

```asm
; Source    M   X   Instruction       Interpretation
01:C95D   8   8   JSL $02D7F3       ; Call the common position helper.
01:C961   8   8   JSL $04B94A       ; Advance the current sequence.
01:C965   8   8   JML $02D636       ; Run presentation after the position update.
```

### 01:C969

Apply the phase-four termination helper.

```asm
; Source    M   X   Instruction       Interpretation
01:C969   8   8   JSL $04D6E0       ; This branch differs from the two other explicit termination states.
01:C96D   8   8   BRA $01:C973      ; Jump to the single shared decrement.
```

### 01:C96F

Apply the common phase-six or phase-eight helper and retire.

```asm
; Source    M   X   Instruction       Interpretation
01:C96F   8   8   JSL $04D757       ; Both table entries enter this call.
01:C973   8   8   DEC $0D15         ; Debit one shot. The phase-four branch joins here.
01:C976   8   8   JML $02D933       ; Clear the weapon record and return through the bridge.
```

### 80:DB9F

Sweep nine 64-byte weapon records and save positions on the ordinary path.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Begin at $10D8.
80:DBA4  16   8   TCD               ; Set D from the current slot address.
80:DBA5  16   8   SEP #$30          ; Establish M8 and X8 for the activity test and dispatch.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip records with a zero first byte.
80:DBAB   8   8   JSR $DBEF         ; Call the snapshot path before weapon lookup.
80:DBAE   8   8   LDA $1F25         ; Recheck the pool mode after this slot.
80:DBB1   8   8   BNE $80:DBDC      ; A changed flag can switch the remaining loop to restricted processing.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Advance by $40.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4      ; Stop before $1318.
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted pass admits only active records with bit seven set.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30          ; Process each record in byte widths.
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Skip inactive records.
80:DBCD   8   8   BPL $80:DBD4      ; Positive activity bypasses the state machine.
80:DBCF   8   8   JSR $DBF9         ; Negative activity skips the normal position snapshot.
80:DBD2   8   8   BRA $80:DBDC      ; Continue at the mode check.
```

### 80:DBD4

Present positive restricted records conditionally and recheck the sweep mode.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Without bit seven of +$0E skip the presentation call.
80:DBD8   8   8   JSL $02D636       ; The record can receive visibility work without a motion step.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; A cleared mode flag returns to the ordinary stride path.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040        ; Advance within the same pool.
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Snapshot the previous position and use the bank $80 weapon directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save the integer X before the controller runs.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Save the integer Y.
80:DBF9  16   8   SEP #$20          ; The negative restricted path joins at the width change.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit seven without erasing the lower seven bits used by the phase-two check.
80:DBFF   8   8   LDA $0A           ; Read the weapon ID.
80:DC01   8   8   ASL A             ; Double $23 to byte offset $46.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Jump via $80:F7A8 + $46. The bridge's RTS consumes the sweep's JSR.
```

### 01:8CA4

Transform a signed 16-bit value by the facing flag.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16   8   PHP               ; Save status, including the current index width.
01:8CA5  16   8   REP #$20
01:8CA7  16   8   BIT $10           ; M16 makes V reflect bit six of +$11 through the word at +$10.
01:8CA9  16   8   BVC $01:8CB1      ; If clear return the original word.
01:8CAB  16   8   EOR #$FFFF        ; If set complement and increment for a 16-bit negation.
01:8CAE  16   8   INC A
01:8CAF  16   8   PLP               ; Restore the caller's flags. No X register is modified.
```

### 02:D7F3

Integrate horizontal speed alone, carrying across the packed coordinate.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP
02:D7F4   8   8   REP #$21          ; M16 and carry clear.
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A           ; Add signed 8.8 velocity to the fraction and the low integer byte.
02:D7FA  16   8   STA $04
02:D7FC  16   8   SEP #$20
02:D7FE   8   8   BIT $1B
02:D800   8   8   BMI $02:D80A      ; Negative speed requires sign extension. The carry from the low sum survives the sign check.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; For nonnegative speed add only the carry to the high integer byte.
02:D806   8   8   STA $06
02:D808   8   8   PLP               ; Restore status.
```

### 02:D80A

Negative velocity path.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Include $FF plus carry for a signed high-byte extension.
02:D80E   8   8   STA $06           ; Commit the high X byte.
02:D810   8   8   PLP
```

### 02:D933

Retire a weapon without indirect marker access.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Zero activity and primary phase in a single word store.
02:D937  16   8   STZ $02           ; Clear the two nested state bytes.
02:D939  16   8   STZ $0E           ; Clear presentation and sequence flags.
02:D93B  16   8   STZ $2C           ; Also clear the word at +$2C. The shot-count debit precedes entry.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 04:D6E0

Prepare the phase-four effect using current shot coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E0   8   8   PHP
04:D6E1   8   8   LDA #$23
04:D6E3   8   8   JSL $018000       ; Issue a request numbered $23, separate from the weapon ID.
04:D6E7   8   8   REP #$20
04:D6E9  16   8   LDA $05
04:D6EB  16   8   STA $0000         ; Store shot integer X in absolute scratch.
04:D6EE  16   8   LDA $08
04:D6F0  16   8   STA $0002         ; Store shot integer Y.
04:D6F3  16   8   LDA #$0508
04:D6F6  16   8   STA $0004         ; Store the packed value $0508 before entering shared effect production.
04:D6F9  16   8   BRA $04:D6AF      ; The following branch reuses the saved status.
```

### 04:D757

Attempt a contact effect using saved coordinates and a link back to the retiring weapon.

```asm
; Source    M   X   Instruction       Interpretation
04:D757   8   8   PHP
04:D758   8   8   SEP #$20
04:D75A   8   8   REP #$10
04:D75C   8  16   JSL $02D859       ; Search the type 1 pool.
04:D760   8  16   BNE $04:D77F      ; A full pool skips all child writes and restores status.
04:D762   8  16   INC $0000,X       ; Set the activity byte to one.
04:D765   8  16   LDA #$09
04:D767   8  16   STA $000A,X       ; Use effect ID nine.
04:D76A   8  16   LDA #$01
04:D76C   8  16   STA $000B,X       ; Supply parameter one.
04:D76F   8  16   REP #$20
04:D771  16  16   LDA $33           ; Read the contact X from weapon +$33.
04:D773  16  16   STA $0005,X
04:D776  16  16   LDA $35           ; Read the contact Y from weapon +$35.
04:D778  16  16   STA $0008,X
04:D77B  16  16   TDC               ; D is still the weapon's base address.
04:D77C  16  16   STA $001A,X       ; Store this raw address in effect +$1A just before the parent is cleared.
04:D77F  16  16   PLP               ; Restore the caller's flags on both paths.
```

### 03:A2F7

Test the shared vehicle shot count once before a paired request.

```asm
; Source    M   X   Instruction       Interpretation
03:A2F7   8   8   LDA $4D           ; Read vehicle +$4D at $0D15.
03:A2F9   8   8   CMP #$06
03:A2FB   8   8   BMI $03:A2FF      ; BMI tests bit seven of count minus six. For ordinary counts zero through five it takes the accept branch.
03:A2FD   8   8   SEC               ; Otherwise signal refusal with carry set.
03:A2FE   8   8   RTS
```

### 03:A2FF

Permit the paired attempt.

```asm
; Source    M   X   Instruction       Interpretation
03:A2FF   8   8   CLC               ; Carry clear allows the firing path.
03:A300   8   8   RTS
```

### 03:A301

Resolve the weapon ID from the vehicle model and allocate parameter one before parameter zero.

```asm
; Source    M   X   Instruction       Interpretation
03:A301   8   8   REP #$10          ; Use a word index for the returned weapon address.
03:A303   8  16   LDA #$00
03:A305   8  16   XBA               ; Clear the high accumulator byte before forming the model index.
03:A306   8  16   LDA $4B
03:A308   8  16   SEC
03:A309   8  16   SBC #$02          ; Vehicle model two selects the first byte. Model three selects a distinct weapon.
03:A30B   8  16   TAY
03:A30C   8  16   LDA $B545,Y       ; DBR $06 supplies the byte table $B545. Its first two entries are $23 and $24.
03:A30F   8  16   STA $0000         ; Keep the weapon ID in absolute scratch across allocations.
03:A312   8  16   LDY #$0001        ; The first attempt uses parameter one.
03:A315   8  16   JSL $02D8C4       ; Search for a free weapon slot.
03:A319   8  16   BNE $03:A334      ; Failure stops the pair without removing any first success.
03:A31B   8  16   INC $4D           ; Only a successful allocation increases vehicle +$4D.
03:A31D   8  16   INC $0000,X       ; Increment the zero activity byte to one.
03:A320   8  16   LDA $0000
03:A323   8  16   STA $000A,X       ; Write the table-selected ID.
03:A326   8  16   TYA
03:A327   8  16   STA $000B,X       ; Store the low byte of Y as +$0B.
03:A32A   8  16   LDA $11
03:A32C   8  16   ORA #$29          ; OR the vehicle flags with $29, preserving the facing bit.
03:A32E   8  16   STA $0011,X
03:A331   8  16   DEY               ; The second pass uses zero.
03:A332   8  16   BPL $03:A315      ; Only pool availability is checked again. There is no second comparison against six.
03:A334   8  16   SEP #$30          ; Restore both byte widths.
03:A336   8   8   CLC               ; Return carry clear even when no record was found.
03:A337   8   8   RTS
```

### 02:D8C4

Search nine weapon slots by their first word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30
02:D8C6  16  16   LDX #$10D8        ; First address $10D8.
02:D8C9  16  16   LDA $0000,X       ; Both activity and phase must be zero.
02:D8CC  16  16   BEQ $02:D8C1      ; Return with Z set when the word is zero.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Move by $40.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; The first excluded address is $1318.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; A full pool returns one with Z clear.
02:D8DD   8  16   RTL
```

### 02:D8C1

Common allocation success return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M8 and the zero flag, leaving X16 and Y16.
02:D8C3   8  16   RTL
```

### 02:D859

Launch and termination effects use a second pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8   8   REP #$30
02:D85B  16  16   LDX #$1818        ; Start at $1818, separate from the weapon records.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; A free first word takes the same success return.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Use a $20 stride.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; There are forty small slots before $1D18.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Return a failure if all are busy.
02:D872   8  16   RTL
```

### 04:D6AF

Convert the phase-four scratch packet into a separate type 1 effect.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AF  16   8   REP #$10
04:D6B1  16  16   SEP #$20
04:D6B3   8  16   JSL $02D859       ; The branch from $04:D6F9 has already saved status.
04:D6B7   8  16   BNE $04:D6DE      ; No effect is created on failure. The weapon is still released.
04:D6B9   8  16   INC $0000,X
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Select effect two.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X       ; The low byte eight goes to +$16.
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; The high byte five goes to +$0B.
04:D6CD   8  16   STZ $0018,X       ; Clear its attribute.
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X       ; Use the parent's current integer X.
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Use the parent's current integer Y.
04:D6DE  16  16   PLP               ; Restore the original status.
```

### 02:D636

Compute visibility on the current integer position.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract camera X. The initial call can have X16 while later calls have X8. Neither index is used until SEP at $02:D661.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140        ; Require unsigned relative X plus 32 below 320.
02:D645  16   8   BCS $02:D656      ; If outside, skip the Y calculation.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Subtract camera Y.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120        ; Require unsigned relative Y plus 32 below 288.
02:D654  16   8   BCC $02:D65B      ; Both coordinates passed.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Set visibility to zero. The next active call observes it.
02:D65A   8   8   RTL
```

### 02:D65B

Publish visible status and dispatch the queue selector.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81. The next ordinary sweep clears bit seven, leaving value one.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; Weapon $23 initialized this byte to zero.
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Use a bank $02 word at $D66C.
```

### 01:8CB1

Return the unmodified facing value.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; Recover flags while retaining the original signed word.
```

### 01:8CB2

Exit with the unmodified offset.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16   8   RTL               ; X16 survives on the effect placement path as well.
```

### 04:D6DF

Return after the phase-four attempt.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF   8   8   RTL               ; The weapon's next operation is a counter decrement.
```

### 04:D780

Return after the phase-six or phase-eight attempt.

```asm
; Source    M   X   Instruction       Interpretation
04:D780   8   8   RTL               ; No failure indication gates the shared decrement.
```

### 03:A29B

First model gate before a possible shot.

```asm
; Source    M   X   Instruction       Interpretation
03:A29B   8   8   LDA $4B
03:A29D   8   8   AND #$02          ; Check vehicle model bit one.
03:A29F   8   8   BNE $03:A2A8      ; When set, use the count gate. The other path sets action six.
03:A2A1   8   8   LDA #$06
03:A2A3   8   8   STA $02
03:A2A5   8   8   STZ $03
03:A2A7   8   8   RTS
```

### 03:A2A8

The first firing route sets the action before allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:A2A8   8   8   JSR $A2F7         ; Check the count once for this request.
03:A2AB   8   8   BCS $03:A2A7      ; A refusal returns immediately.
03:A2AD   8   8   LDA #$1C
03:A2AF   8   8   STA $02           ; Select action $1C and clear its substate.
03:A2B1   8   8   STZ $03
03:A2B3   8   8   JMP $A301         ; Tail-jump to the paired attempt.
```

### 03:A2B6

Second model gate.

```asm
; Source    M   X   Instruction       Interpretation
03:A2B6   8   8   LDA $4B
03:A2B8   8   8   AND #$02
03:A2BA   8   8   BNE $03:A2C3      ; For a launcher model use the same count gate. The other path sets action $0C.
03:A2BC   8   8   LDA #$0C
03:A2BE   8   8   STA $02
03:A2C0   8   8   STZ $03
03:A2C2   8   8   RTS
```

### 03:A2C3

The second firing route changes the vehicle flags first.

```asm
; Source    M   X   Instruction       Interpretation
03:A2C3   8   8   JSR $A2F7
03:A2C6   8   8   BCS $03:A2C2      ; When the count check fails, return.
03:A2C8   8   8   LDA #$40
03:A2CA   8   8   TSB $4C           ; Set bit six of vehicle +$4C.
03:A2CC   8   8   LDA #$11
03:A2CE   8   8   JSR $A267
03:A2D1   8   8   JSL $04B967       ; Initialize the vehicle sequence selected by the preceding helper.
03:A2D5   8   8   BRA $03:A301      ; Attempt the pair after the state change.
```

### 03:A2D7

Third model gate.

```asm
; Source    M   X   Instruction       Interpretation
03:A2D7   8   8   LDA $4B
03:A2D9   8   8   AND #$02
03:A2DB   8   8   BNE $03:A2E5      ; Launcher models take the count check. The alternative sets action $12 and carry.
03:A2DD   8   8   LDA #$12
03:A2DF   8   8   STA $02
03:A2E1   8   8   STZ $03
03:A2E3   8   8   SEC
03:A2E4   8   8   RTS
```

### 03:A2E5

Third firing route returns carry clear on refusal.

```asm
; Source    M   X   Instruction       Interpretation
03:A2E5   8   8   JSR $A2F7
03:A2E8   8   8   BCC $03:A2EC      ; A permitted count branches to sequence selection.
03:A2EA   8   8   CLC               ; Blocked count clears carry.
03:A2EB   8   8   RTS
```

### 03:A2EC

Prepare the vehicle sequence and use the same allocation loop.

```asm
; Source    M   X   Instruction       Interpretation
03:A2EC   8   8   LDA #$12          ; Start with selector $12.
03:A2EE   8   8   JSR $A267
03:A2F1   8   8   JSL $04B967
03:A2F5   8   8   BRA $03:A301      ; Enter the pair loop without a second count test.
```

### 80:D992

Check the early weapon scheduling point.

```asm
; Source    M   X   Instruction       Interpretation
80:D992   8   8   LDA $1F35         ; A nonzero $1F35 skips the early sweep.
80:D995   8   8   BNE $80:D9B1
80:D997   8   8   LDA $1F25         ; $1F25 determines restricted versus full processing here.
80:D99A   8   8   BEQ $80:D9A1
80:D99C   8   8   JSR $DBC1         ; Nonzero selects the restricted sweep.
80:D99F   8   8   BRA $80:D9A4
```

### 80:D9A1

Early ordinary weapon path.

```asm
; Source    M   X   Instruction       Interpretation
80:D9A1   8   8   JSR $DB9F         ; Both scheduling flags were zero.
```

### 80:D9D8

Check the later weapon scheduling point.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D8   8   8   LDA $1F35
80:D9DB   8   8   BEQ $80:D9F7      ; Skip the late sweep when $1F35 is zero.
80:D9DD   8   8   LDA $1F25         ; Recheck the restriction flag.
80:D9E0   8   8   BEQ $80:D9E7
80:D9E2   8   8   JSR $DBC1         ; A nonzero restriction flag selects the restricted sweep.
80:D9E5   8   8   BRA $80:D9EA
```

### 80:D9E7

Late ordinary weapon path.

```asm
; Source    M   X   Instruction       Interpretation
80:D9E7   8   8   JSR $DB9F         ; Schedule the ordinary sweep here if $1F35 is nonzero and $1F25 zero.
```

### 02:D68F

Queue the visible shot if capacity permits.

```asm
; Source    M   X   Instruction       Interpretation
02:D68F   8   8   LDA $00E9
02:D692   8   8   CMP #$20          ; Compare the queue count with 32.
02:D694   8   8   BCS $02:D6A3      ; A full queue skips insertion. The earlier $81 is still present.
02:D696   8   8   ASL A
02:D697   8   8   TAX
02:D698   8   8   REP #$20
02:D69A  16   8   TDC
02:D69B  16   8   STA $0740,X       ; Store the current D as a two-byte slot address.
02:D69E  16   8   SEP #$20
02:D6A0   8   8   INC $00E9         ; Advance the queue count.
02:D6A3   8   8   RTL
```

### 80:DB17

The later type 1 pass uses its own effect table.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A           ; Read the small slot's ID.
80:DB19   8   8   ASL A             ; Double the byte before lookup.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Use $80:F527, separate from the weapon directory.
```

### 80:F5B9

Phase-four effect bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F5B9   8   8   JSL $01F31C       ; Call the type 1 controller for selector $02.
80:F5BD   8   8   RTS               ; Return to the effect sweep.
```

### 80:F5DC

Phase-six and phase-eight effect bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F5DC   8   8   JSL $01F4DE       ; Call the type 1 controller for selector $09.
80:F5E0   8   8   RTS               ; Return to the effect sweep.
```

### 80:F5FF

Launch effect bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F5FF   8   8   JSL $02F263       ; Call the type 1 controller for selector $10.
80:F603   8   8   RTS               ; Return to the effect sweep.
```

## Sources

- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/parity/native-code/x3/x3-triad-thunder.md`
- `docs/parity/native-code/x3/x3-service-018ca4.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp/Engine/Entities/Weapons/X3RideArmorShot.cs`
- `XSharp/Engine/Entities/Weapons/X3RideArmorShotControl.cs`
- `XSharp.Tests/X3RideArmorShotTests.cs`
- `XSharp.Tests/X3RideArmorSlotTests.cs`

## Open questions

- These branches consume an externally set primary phase and, for six or eight, external +$33 and +$35 coordinates. The precise collision producers, distinction between six and eight, and contact record lifetime after slot reuse were not established here.
- The native count decrement is unconditional and byte-wide. The admission gate uses BMI after subtracting six. Counts $86 through $FF would also pass this signed-result test, unlike a conventional nonnegative count below six. No valid gameplay path to such a count was demonstrated.
- Partial pairs, capacity competition, mount changes and scheduler reordering could affect ownership or timing. The C# tests were inspected as source only. No runtime comparison, rendering, controller replay or pool-pressure test was performed.
- The three small-record bridges are identified to separate their namespaces. Their complete independent lifetimes and any later use of the contact's raw address require separate analysis.
