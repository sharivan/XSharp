# X1 — Flame Mammoth phase transitions, attack selection and burst resumption

X1 USA 1.0, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. Event $0C selects the long-call wrapper via a word at $80:F90B. The body uses three nested byte offsets for phase, entrance or attack, and attack step. Startup establishes DB=$86 and the ordinary slot loop sets byte widths before indexed dispatch. The attack table is an absolute DB-relative read, unlike the program-bank jump tables. At full health the fill clock becomes the release countdown. Combat dispatch precedes weapon processing, so cutting the trunk changes subsequent decisions. Two distinct oil scans, an interrupted fire burst and a high player position can all bypass the normal attack sequence. These are static controller requirements for FlameMammothControl.Advance and Choose. The body interval $87:91A7 through $87:9793 comprises 635 decoded instructions occupying 1457 bytes and 30 dispatch words occupying the other 60 bytes.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Mammoth direct page | +$01 | 1 | Phase byte, with even offsets $00, $02, $04 and $06. The same tail also handles $08. | `87:91AB`, `82:827F`, `87:92E2` |
| Mammoth direct page | +$02 | 1 | Admission latch, then an even entrance offset $00..$08. Combat reuses the byte for the chosen attack. | `87:91BA`, `87:91F1`, `87:9222`, `87:9229`, `87:92E4` |
| Mammoth direct page | +$27 | 1 | Gauge value in bits 0 through 6. The fill step forces bit 7 on each update. | `87:92B5`, `87:92BA`, `87:92D9` |
| Mammoth direct page | +$34 | 1 | One byte shared by admission, gauge fill, release delay and subsequent recovery windows. | `87:91CA`, `87:9202`, `87:92A8`, `87:92DC` |
| Trunk slot at allocator X | +$0C | 2 | Parent address copied from the body direct page after reserving the trunk. | `87:91EC` |
| Low WRAM | $1E74 | 4 | Two adjacent focus offsets in integer pixels. Both are initially player X minus camera X, later $0080. | `87:9267`, `87:926A`, `87:92C9`, `87:92CC` |
| Mammoth direct page | +$03 | 1 | Even byte offset into the selected attack step table. Jump uses $00..$0A and oil uses $00..$04. | `87:9324`, `87:939C`, `87:93AF`, `87:9450`, `87:9475` |
| Mammoth direct page | +$11 | 1 | Bits 1..3 are restored at combat entry and periodically cleared by hit recovery. Bit 6 is horizontal facing. | `87:9305`, `87:937C`, `87:94B3` |
| Mammoth direct page | +$36 | 1 | Trunk strength, initialized to three and reduced on accepted nonfatal weapon columns $0D or $16 until zero. | `87:91CE`, `87:9369`, `87:936D` |
| Mammoth direct page | +$39 | 1 | Remaining hit recovery updates. Changes the response index from eight to five and suppresses further ordinary cuts. | `87:930E`, `87:9350`, `87:9356`, `87:9374` |
| Mammoth direct page | +$1A | 2 | Signed horizontal speed in units of 1/256 pixel per update. Launch multiplies the integer displacement by four. | `87:93C9` |
| Mammoth direct page | +$1C | 2 | Signed vertical speed, positive upward. The sign bit is read at +$1D after the movement pass. | `87:93CE`, `87:93FC`, `82:81F1`, `82:81F7` |
| Mammoth direct page | +$1E | 1 | Gravity in velocity units per update. Jump uses 48. | `87:93D4`, `82:81EC` |
| Mammoth direct page | +$2B | 1 | Terrain flags. Falling checks bit 2 for ground contact. | `87:924A`, `87:941B` |
| Mammoth direct page | +$0F | 1 | Animation marker. The entrance accepts nonzero, launch and landing require bit 7, and oil distinguishes positive and negative values. | `87:929F`, `87:93DF`, `87:944A`, `87:949F` |
| Mammoth direct page | +$35 | 1 | Remaining fire attempts. A positive marker spends one even on allocation failure. Reversal preserves the remainder for setup. | `87:91D6`, `87:951C`, `87:9522`, `87:9584`, `87:9587`, `87:9624` |
| Mammoth direct page | +$37 | 1 | Trunk selector request. The outer dispatcher resets it to $FF every update. Fire setup writes $0B and reversal writes $13. | `87:91A9`, `87:951A`, `87:95CD`, `87:960D` |
| Mammoth direct page | +$38 | 1 | Stage strip command. Starts at $02, alternating $02 and $03 by XOR with one on reversal. | `87:91D2`, `87:95FB`, `87:95FF` |
| Shot slot at allocator X | +$0A | 1 | Actor type $20 for fire or $21 for oil. Filled only after successful allocation. | `87:94B0`, `87:9559` |
| Shot slot at allocator X | +$05 | 2 | Integer launch X in pixels. The projectile receives the parent coordinate plus or minus 42 for fire or 46 for oil. | `87:94C9`, `87:9572` |
| Shot slot at allocator X | +$08 | 2 | Integer launch Y in pixels. Relative offsets are -7 for fire and -6 for oil. | `87:94D2`, `87:957B` |
| Shot slot at allocator X | +$0C | 2 | Owning body address from the parent direct page, written as a word. | `87:94D6`, `87:957F` |
| Mammoth direct page | +$3A | 1 | Pending stun duration in updates. Ground contact can consume the entire 30-count window during the same combat pass. | `87:9439`, `87:971B`, `87:9730`, `87:9736`, `87:9739` |
| Mammoth direct page | +$3B | 1 | Last selected action as an even offset. Updated independently of the current tentative attack. Reversal and resumed fire overwrite it. | `87:9224`, `87:962C`, `87:9679`, `87:96FB`, `87:96FF`, `87:9779` |
| Mammoth direct page | +$3C | 1 | Run length byte. Normal trunk-intact repeats reroll at three. Forced jumps and trunkless choices can increment beyond the cap. | `87:9226`, `87:9630`, `87:9684`, `87:9707`, `87:9715`, `87:977D` |
| Low WRAM | $0000 | 1 | Scratch byte reused first as the table row offset, then as the remaining oil count. Absolute addressing distinguishes it from direct-page slot occupancy. | `87:96B1`, `87:96BB`, `87:96CA`, `87:96DE` |
| Low WRAM | $0BA6 | 2 | Shared seed, little endian. Both candidate selection and fresh bursts consume its updated low byte. | `84:9089`, `84:9094`, `84:9098`, `84:909B` |
| ROM data bank $86 | $C843 | 96 | Six 16-byte rows indexed by horizontal distance below 80, 80..127 or 128 and above. For jump, oil, fire, reversal the intact counts are 2/4/6/4, 5/5/4/2, 12/2/0/2. Without the trunk they are 4/0/12/0, 10/0/6/0, 16/0/0/0. These are raw counts before rejections and overrides. | `87:96AF`, `87:96B8`, `87:96BF` |
| Shot pool $1428 + slot times $40 | +$00 | 1 | The cap and edge tests read the active low byte, although the allocator checks a 16-bit word. Slot stride is $40. The cap scans eight slots, the override only the first. | `82:835D`, `87:96D2`, `87:96F2`, `87:9745`, `87:978C` |
| Low WRAM | $1E5E | 4 | Two adjacent words for the left bound and right origin. Odd conveyor commands use the left word. Even commands add $0100 to the right word. | `87:975C`, `87:9761`, `87:9765` |
| Mammoth direct page | +$04 | 3 | Little-endian horizontal position with fractional byte at +$04 and unsigned integer pixels at +$05. Signed velocity addition carries into the high byte. | `82:820D`, `82:8211`, `82:821E`, `87:925E`, `87:9689` |
| Mammoth direct page | +$07 | 3 | Little-endian vertical position with fractional byte at +$07 and unsigned integer pixels at +$08. Positive upward speed is subtracted. | `82:8223`, `82:8227`, `82:823A`, `87:94CC`, `87:9575` |
| Mammoth direct page | +$0A | 1 | Regular object type. ID $0C is doubled before loading the bank $80 handler word. | `80:D556`, `82:8285` |
| Mammoth direct page | +$20 | 2 | Body contact descriptor offset $C839 in the active data bank. The encounter review documents its layout. | `87:921E` |
| Mammoth direct page | +$26 | 1 | Body contact damage initialized to four. | `87:9217` |
| Mammoth direct page | +$33 | 1 | Cached bits one to three from the actor flags. Combat restores them before entering the attack table. | `87:920F`, `87:9303` |
| Low WRAM | $0BAD | 2 | Player integer X at $0BAD. Subtracted from or compared against body X for the approach, aim and attack band. | `87:9279`, `87:93C1`, `87:968C`, `84:ACA4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F90B` | `03 FA` | `80` | `80:FA03` | `80:D55A` | Regular ID $0C. Table base $80:F8F3 plus $18, two bytes per object. |
| `80:FA04` | `A7 91 87` | encoded | `87:91A7` | `80:FA03` | Long body entry for Flame Mammoth. |
| `87:91B0` | `BA 91` | `87` | `87:91BA` | `87:91AD` | $00 admission. |
| `87:91B2` | `29 92` | `87` | `87:9229` | `87:91AD` | $02 entrance. |
| `87:91B4` | `03 93` | `87` | `87:9303` | `87:91AD` | $04 combat. |
| `87:91B6` | `39 96` | `87` | `87:9639` | `87:91AD` | $06 shared defeat. |
| `87:91B8` | `39 96` | `87` | `87:9639` | `87:91AD` | $08 aliases the defeat handler. |
| `87:91DB` | `21 83 82` | encoded | `82:8321` | `87:91DA` | Search the regular pool for the trunk. |
| `87:9208` | `7D 82 82` | encoded | `82:827D` | `87:9207` | Initialize the regular slot and publish entrance phase $02. |
| `87:9232` | `3C 92` | `87` | `87:923C` | `87:922B` | $00 position setup. |
| `87:9234` | `70 92` | `87` | `87:9270` | `87:922B` | $02 approach gate. |
| `87:9236` | `9B 92` | `87` | `87:929B` | `87:922B` | $04 wait for a marker. |
| `87:9238` | `A8 92` | `87` | `87:92A8` | `87:922B` | $06 gauge fill. |
| `87:923A` | `DC 92` | `87` | `87:92DC` | `87:922B` | $08 release delay. |
| `87:9394` | `9C 93` | `87` | `87:939C` | `87:9309` | $00 jump. |
| `87:9396` | `75 94` | `87` | `87:9475` | `87:9309` | $02 oil. |
| `87:9398` | `03 95` | `87` | `87:9503` | `87:9309` | $04 fire burst. |
| `87:939A` | `B4 95` | `87` | `87:95B4` | `87:9309` | $06 conveyor reversal. |
| `87:938E` | `1B 97` | `87` | `87:971B` | `87:938D` | Post-contact landing window check. |
| `87:93A1` | `AD 93` | `87` | `87:93AD` | `87:939E` | $00 aim. |
| `87:93A3` | `D7 93` | `87` | `87:93D7` | `87:939E` | $02 launch marker. |
| `87:93A5` | `F0 93` | `87` | `87:93F0` | `87:939E` | $04 rising. |
| `87:93A7` | `0F 94` | `87` | `87:940F` | `87:939E` | $06 falling. |
| `87:93A9` | `42 94` | `87` | `87:9442` | `87:939E` | $08 landing marker. |
| `87:93AB` | `61 94` | `87` | `87:9461` | `87:939E` | $0A recovery. |
| `87:93EC` | `E8 81 82` | encoded | `82:81E8` | `87:93EB` | Gravity and motion entry on launch. |
| `87:947A` | `80 94` | `87` | `87:9480` | `87:9477` | $00 oil setup. |
| `87:947C` | `97 94` | `87` | `87:9497` | `87:9477` | $02 oil markers. |
| `87:947E` | `EF 94` | `87` | `87:94EF` | `87:9477` | $04 recovery. |
| `87:94A6` | `58 83 82` | encoded | `82:8358` | `87:94A5` | Search for an oil slot. |
| `87:9508` | `0E 95` | `87` | `87:950E` | `87:9505` | $00 start or resume. |
| `87:950A` | `3C 95` | `87` | `87:953C` | `87:9505` | $02 process markers. |
| `87:950C` | `A0 95` | `87` | `87:95A0` | `87:9505` | $04 recovery. |
| `87:954F` | `58 83 82` | encoded | `82:8358` | `87:954E` | Search the same eight slots used by the oil projectile. |
| `87:95B9` | `C1 95` | `87` | `87:95C1` | `87:95B6` | $00 setup. |
| `87:95BB` | `D8 95` | `87` | `87:95D8` | `87:95B6` | $02 marker wait. |
| `87:95BD` | `F3 95` | `87` | `87:95F3` | `87:95B6` | $04 swap countdown. |
| `87:95BF` | `18 96` | `87` | `87:9618` | `87:95B6` | $06 resume countdown. |
| `87:963A` | `6D A6 84` | encoded | `84:A66D` | `87:9639` | Shared defeat sequencer. Its sign flag controls the next branch. |
| `87:9602` | `00 80 84` | encoded | `84:8000` | `87:9601` | Execute the toggled conveyor command. |
| `87:959E` | `3C 97` | `87` | `87:973C` | `87:959D` | Fire marker tail enters the oil edge override. |
| `87:9636` | `63 96` | `87` | `87:9663` | `87:9635` | Reversal without pending fire selects a new attack. |
| `87:9525` | `86 90 84` | encoded | `84:9086` | `87:9524` | Shared random byte for burst length. |
| `87:96B5` | `86 90 84` | encoded | `84:9086` | `87:96B4` | Draw the attack table column on demand. |
| `87:96E6` | `63 96` | `87` | `87:9663` | `87:96E5` | Oil cap retry includes the screen row gate. |
| `87:9712` | `87 96` | `87` | `87:9687` | `87:9711` | Repeat cap retry skips the screen row gate. |
| `87:9718` | `3C 97` | `87` | `87:973C` | `87:9717` | Test the edge after accepting a random attack. |
| `87:93B2` | `9B AC 84` | encoded | `84:AC9B` | `87:93B1` | Face the player at jump setup. |
| `87:9485` | `9B AC 84` | encoded | `84:AC9B` | `87:9484` | Choose oil direction at setup, without realigning on the launch marker. |
| `87:953D` | `9B AC 84` | encoded | `84:AC9B` | `87:953C` | Refresh direction before the fire marker check. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Startup data bank setup with byte A.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load the data bank used for upper-half data tables.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Pop the single pushed byte into DB.
```

### 80:D500

Ordinary regular-object pass. REP establishes word A, SEP establishes byte A and X for the actor.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First regular-object address.
80:D505  16   8   TCD               ; Direct page follows the selected slot.
80:D506  16   8   SEP #$30          ; Both A and X/Y become bytes before testing occupancy.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip empty entries.
80:D50C   8   8   JSR $D546         ; Save integer coordinates and dispatch the slot.
80:D50F   8   8   REP #$21          ; Word A and clear carry for the stride. X can still be a word after a failed allocation and is reset before the next actor.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228        ; Exclusive end after fifteen $40-byte entries.
80:D518  16   8   BCC $80:D505      ; Continue with the next direct page below $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Save the old position and dispatch a regular object by doubled byte ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the integer X coordinate.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save the integer Y coordinate.
80:D550  16   8   SEP #$20          ; Restore byte A. The alternate slot pass enters here directly.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear flag bit 7 before running the actor.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Object $0C contributes byte offset $18.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read a little-endian program-bank word at $F8F3 + X.
```

### 80:FA03

Bridge the local dispatch to the bank $87 body.

```asm
; Source    M   X   Instruction       Interpretation
80:FA03   8   8   JSL $8791A7       ; Run the boss once with the slot as direct page.
80:FA07   8   8   RTS               ; Return to the regular-object loop.
```

### 87:91A7

Reset the trunk command and select the outer phase.

```asm
; Source    M   X   Instruction       Interpretation
87:91A7   8   8   LDA #$FF
87:91A9   8   8   STA $37           ; Default command $FF unless the selected path issues another.
87:91AB   8   8   LDX $01           ; Load the phase as an already doubled offset.
87:91AD   8   8   JMP ($91B0,X)     ; Program-bank table. No bounds check here.
```

### 87:91BA

Admission checks before reserving the trunk.

```asm
; Source    M   X   Instruction       Interpretation
87:91BA   8   8   LDA $02
87:91BC   8   8   BNE $87:9202      ; The accepted slot skips initialization and goes straight to the countdown.
87:91BE   8   8   JSL $84AAD3       ; Ask the encounter-clear helper.
87:91C2   8   8   BEQ $87:91C8      ; Zero admits the actor.
87:91C4   8   8   JML $828398       ; Otherwise tail-call slot removal.
```

### 87:91C8

Reinitialize the waiting state on each failed reservation.

```asm
; Source    M   X   Instruction       Interpretation
87:91C8   8   8   LDA #$3C
87:91CA   8   8   STA $34           ; Set 60 updates before each attempt.
87:91CC   8   8   LDA #$03
87:91CE   8   8   STA $36           ; Start with three trunk cuts remaining.
87:91D0   8   8   LDA #$02
87:91D2   8   8   STA $38           ; Initial conveyor command is $02.
87:91D4   8   8   STZ $3A           ; Clear the landing stun window.
87:91D6   8   8   STZ $35           ; No interrupted fire burst.
87:91D8   8   8   STZ $39           ; Clear hit timer.
87:91DA   8   8   JSL $828321       ; Allocator returns X16 and zero on success.
```

### 87:91DE

The allocator preserves its word-sized result index for the caller.

```asm
; Source    M   X   Instruction       Interpretation
87:91DE   8  16   BEQ $87:91E1      ; Continue only with a free regular slot.
87:91E0   8  16   RTL               ; Leave +$02 zero, causing a fresh attempt next update.
```

### 82:8321

Find a regular slot with an empty first word.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Word accumulator and indices for the entire scan.
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; Branch to a shared success epilogue on a zero word.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by one $40-byte slot.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Stop at the exclusive limit $1228.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Failure returns a nonzero byte while X is still a word.
82:833A   8  16   RTL
```

### 82:833B

Shared allocation success epilogue for regular and projectile entries.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together. X remains a word pointing at the vacant entry.
82:833D   8  16   RTL
```

### 87:91E1

Create child $0E, then spend the first countdown tick immediately.

```asm
; Source    M   X   Instruction       Interpretation
87:91E1   8  16   INC $0000,X       ; Mark the reserved slot active.
87:91E4   8  16   LDA #$0E
87:91E6   8  16   STA $000A,X       ; Set the trunk ID.
87:91E9   8  16   REP #$20
87:91EB  16  16   TDC
87:91EC  16  16   STA $000C,X       ; Copy the body direct-page address into the child parent word.
87:91EF  16  16   SEP #$30          ; Return to byte widths.
87:91F1   8   8   INC $02           ; Mark allocation complete.
87:91F3   8   8   JSL $849FE6       ; Request the player wait.
87:91F7   8   8   LDA $1F26
87:91FA   8   8   BEQ $87:9202      ; Skip the optional command when $1F26 is zero.
87:91FC   8   8   LDA #$2E
87:91FE   8   8   JSL $8087A2       ; Submit command $2E.
87:9202   8   8   DEC $34           ; This decrement is shared with subsequent waiting updates.
87:9204   8   8   BEQ $87:9207      ; Advance on zero.
87:9206   8   8   RTL
```

### 82:827D

Shared initialization invoked at countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set phase $02 before returning to the body.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Set the initial response index.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; First byte of the record selected by two times ID minus two.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; Second byte selects the two long-address tables.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Install the actor flags cached by the caller.
82:829F   8   8   STZ $30           ; Clear the status byte.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear horizontal velocity.
82:82A5  16   8   STZ $1C           ; Clear vertical velocity.
82:82A7  16   8   STZ $1E           ; Clear both acceleration bytes.
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 87:9207

Install the initial combat metadata and reset decision history.

```asm
; Source    M   X   Instruction       Interpretation
87:9207   8   8   JSL $82827D       ; Shared initializer writes phase $02.
87:920B   8   8   LDA $11
87:920D   8   8   AND #$0E
87:920F   8   8   STA $33           ; Save bits 1 to 3 for later restoration.
87:9211   8   8   LDA #$06
87:9213   8   8   STA $12           ; Body assembly $06.
87:9215   8   8   LDA #$04
87:9217   8   8   STA $26           ; Contact damage is four.
87:9219   8   8   REP #$20
87:921B  16   8   LDA #$C839
87:921E  16   8   STA $20           ; Store the $C839 data-bank offset of the body contact descriptor.
87:9220  16   8   SEP #$20
87:9222   8   8   STZ $02           ; Entrance begins at offset zero.
87:9224   8   8   STZ $3B           ; Clear the previous action.
87:9226   8   8   STZ $3C           ; Zero completed selections.
87:9228   8   8   RTL
```

### 87:9229

Dispatch the entrance step, then use the common actor tail.

```asm
; Source    M   X   Instruction       Interpretation
87:9229   8   8   LDX $02           ; During entrance +$02 is the step.
87:922B   8   8   JSR ($9232,X)     ; Call one of five local handlers by even offset.
87:922E   8   8   JML $8280B4       ; Tail-call the common update after the handler returns.
```

### 87:923C

Extend the entrance room and capture the screen-space player coordinate.

```asm
; Source    M   X   Instruction       Interpretation
87:923C   8   8   LDA #$02
87:923E   8   8   STA $02           ; Advance to approach.
87:9240   8   8   LDA #$00
87:9242   8   8   JSL $848F07       ; Select body animation zero.
87:9246   8   8   LDA #$06
87:9248   8   8   STA $37           ; Request trunk selector six.
87:924A   8   8   STZ $2B           ; Clear collision flags.
87:924C   8   8   REP #$20
87:924E  16   8   LDA $1E60
87:9251  16   8   CLC
87:9252  16   8   ADC #$0070
87:9255  16   8   STA $1E60         ; Extend the requested right bound by 112 pixels.
87:9258  16   8   LDA $05
87:925A  16   8   CLC
87:925B  16   8   ADC #$0040
87:925E  16   8   STA $05           ; Move body X 64 pixels right, preserving its fractional byte.
87:9260  16   8   LDA $0BAD
87:9263  16   8   SEC
87:9264  16   8   SBC $1E4D
87:9267  16   8   STA $1E74         ; Store player X minus camera X.
87:926A  16   8   STA $1E76         ; Apply the same offset to both focus words.
87:926D  16   8   SEP #$20
87:926F   8   8   RTS
```

### 87:9270

Approach uses an unsigned difference, without absolute value.

```asm
; Source    M   X   Instruction       Interpretation
87:9270   8   8   JSL $8491BE       ; Run terrain correction before taking the difference.
87:9274   8   8   REP #$20
87:9276  16   8   LDA $05
87:9278  16   8   SEC
87:9279  16   8   SBC $0BAD         ; Subtract integer player X from body X.
87:927C  16   8   CMP #$0080
87:927F  16   8   BCS $87:9298      ; Unsigned values of 128 or more keep waiting, including wrapped negative differences.
87:9281  16   8   TDC
87:9282  16   8   STA $1F0E         ; Publish the body slot address.
87:9285  16   8   SEP #$20
87:9287   8   8   INC $0C0C         ; Increment the floor suppression flag.
87:928A   8   8   LDA #$04
87:928C   8   8   STA $02           ; Advance to the marker wait.
87:928E   8   8   LDA #$0C
87:9290   8   8   JSL $848F07       ; Choose selector 12.
87:9294   8   8   LDA #$13
87:9296   8   8   STA $37           ; Request trunk selector 19.
87:9298   8   8   SEP #$20
87:929A   8   8   RTS
```

### 87:929B

Any nonzero animation marker opens the fill step.

```asm
; Source    M   X   Instruction       Interpretation
87:929B   8   8   JSL $848EEA       ; Advance the current selector.
87:929F   8   8   LDA $0F
87:92A1   8   8   BEQ $87:92A7      ; Remain here on zero.
87:92A3   8   8   LDA #$06
87:92A5   8   8   STA $02           ; Set offset six.
87:92A7   8   8   RTS
```

### 87:92A8

Count up on every fill update, add health only on odd updates.

```asm
; Source    M   X   Instruction       Interpretation
87:92A8   8   8   INC $34           ; Reuse the expired admission timer.
87:92AA   8   8   LDA $34
87:92AC   8   8   LSR A
87:92AD   8   8   BCC $87:92D7      ; Low bit clear skips the increment.
87:92AF   8   8   LDA #$0C
87:92B1   8   8   JSL $8088CD       ; Issue the gauge command.
87:92B5   8   8   LDA $27
87:92B7   8   8   AND #$7F
87:92B9   8   8   INC A
87:92BA   8   8   STA $27           ; Write the incremented low seven bits.
87:92BC   8   8   CMP #$20
87:92BE   8   8   BCC $87:92D7      ; Keep filling below 32.
87:92C0   8   8   LDA #$08
87:92C2   8   8   STA $02           ; Start release delay without resetting the timer. From zero HP the 32nd increment occurs at 63.
87:92C4   8   8   REP #$20
87:92C6  16   8   LDA #$0080
87:92C9  16   8   STA $1E74         ; Restore focus to 128.
87:92CC  16   8   STA $1E76         ; Set the second focus word.
87:92CF  16   8   LDA #$0002
87:92D2  16   8   STA $1E54         ; Limit horizontal travel to two.
87:92D5  16   8   SEP #$20
87:92D7   8   8   LDA #$80
87:92D9   8   8   TSB $27           ; Set the high bit even on skipped increments.
87:92DB   8   8   RTS
```

### 87:92DC

Spend the fill clock in reverse before activating combat.

```asm
; Source    M   X   Instruction       Interpretation
87:92DC   8   8   DEC $34
87:92DE   8   8   BNE $87:9302      ; Nonzero time keeps the entrance active.
87:92E0   8   8   LDA #$04
87:92E2   8   8   STA $01           ; Phase four begins on the next outer dispatch.
87:92E4   8   8   STZ $02           ; Select jump first, without an attack-table roll.
87:92E6   8   8   JSL $849FFE       ; Release the player wait.
87:92EA   8   8   STZ $0C0C         ; Allow the floor pass again.
87:92ED   8   8   REP #$20
87:92EF  16   8   LDA #$0008
87:92F2  16   8   STA $1E54         ; Restore the eight-pixel camera limit.
87:92F5  16   8   SEP #$20
87:92F7   8   8   LDA $1F26
87:92FA   8   8   BEQ $87:9302      ; Skip the optional command when disabled.
87:92FC   8   8   LDA #$1E
87:92FE   8   8   JSL $8087A2       ; Submit command $1E.
87:9302   8   8   RTS
```

### 87:9303

Combat resolves the selected action before processing weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
87:9303   8   8   LDA $33
87:9305   8   8   TSB $11           ; Restore cached flag bits before updating the action.
87:9307   8   8   LDX $02           ; Combat uses +$02 as an even attack offset.
87:9309   8   8   JSR ($9394,X)     ; Call jump, oil, fire or reversal. Each attack dispatches again through +$03.
87:930C   8   8   LDA #$08
87:930E   8   8   LDX $39
87:9310   8   8   BEQ $87:9314      ; With no active hit clock retain response index eight.
87:9312   8   8   LDA #$05
87:9314   8   8   STA $28           ; Install eight or five according to hit recovery.
87:9316   8   8   JSL $849B43       ; Check weapon overlap using the updated body.
87:931A   8   8   BEQ $87:936F      ; Zero goes directly to the recovery and contact tail.
87:931C   8   8   BPL $87:9350      ; Positive results enter the nonlethal path. Negative results proceed to defeat.
87:931E   8   8   LDA #$06
87:9320   8   8   STA $01           ; Set phase six.
87:9322   8   8   STZ $02           ; Clear the attack.
87:9324   8   8   STZ $03           ; Clear its step.
87:9326   8   8   LDA #$01
87:9328   8   8   STA $1F0C         ; Set the global state also tested by the landing stun.
87:932B   8   8   STA $0BD8         ; Set the player-side state flag.
87:932E   8   8   LDA $1F7A
87:9331   8   8   CMP #$09
87:9333   8   8   BCS $87:933B      ; Stage IDs at least nine skip the ordinary strip command.
87:9335   8   8   LDA #$04
87:9337   8   8   JSL $848000       ; Apply stage command four.
87:933B   8   8   LDA #$14
87:933D   8   8   JSL $848F07       ; Select body defeat animation 20.
87:9341   8   8   LDA #$15
87:9343   8   8   STA $37           ; Send trunk command 21.
87:9345   8   8   JSL $84AC9B       ; Refresh facing.
87:9349   8   8   LDA #$13
87:934B   8   8   JSL $8088A2       ; Issue the damage cue and return without running the contact tail.
87:934F   8   8   RTL
```

### 87:9350

Accepted nonfatal cutter damage can change the next attack table row.

```asm
; Source    M   X   Instruction       Interpretation
87:9350   8   8   LDA $39
87:9352   8   8   BNE $87:936F      ; An existing hit clock suppresses further ordinary cut processing.
87:9354   8   8   LDA #$3C
87:9356   8   8   STA $39           ; Start the clock at 60.
87:9358   8   8   LDA #$13
87:935A   8   8   JSL $8088A2       ; Issue the damage cue.
87:935E   8   8   LDA $1F1D         ; Read the accepted weapon column.
87:9361   8   8   CMP #$0D
87:9363   8   8   BEQ $87:9369      ; Column $0D qualifies for a cut.
87:9365   8   8   CMP #$16
87:9367   8   8   BNE $87:936F      ; Otherwise require $16.
87:9369   8   8   LDA $36
87:936B   8   8   BEQ $87:936F      ; Do not underflow a severed trunk.
87:936D   8   8   DEC $36           ; Consume one unit of trunk strength.
87:936F   8   8   LDA $39
87:9371   8   8   BEQ $87:937E      ; Skip blinking when there is no hit clock.
87:9373   8   8   DEC A
87:9374   8   8   STA $39           ; Store the decremented clock on this same update, initially 59.
87:9376   8   8   AND #$03
87:9378   8   8   BNE $87:937E      ; Clear cached flag bits only every fourth count.
87:937A   8   8   LDA #$0E
87:937C   8   8   TRB $11           ; Clear bits selected by mask $0E.
87:937E   8   8   JSL $849B03       ; Run body contact.
87:9382   8   8   LDA $0BCF
87:9385   8   8   AND #$7F
87:9387   8   8   BNE $87:938D      ; Skip the status write if player health bits are nonzero.
87:9389   8   8   LDA #$01
87:938B   8   8   STA $30           ; Set the local status flag.
87:938D   8   8   JSR $971B         ; Test the landing window on this same combat update.
87:9390   8   8   JML $8280B4       ; Tail-call the common update.
```

### 87:939C

Jump has six even-indexed steps.

```asm
; Source    M   X   Instruction       Interpretation
87:939C   8   8   LDX $03
87:939E   8   8   JMP ($93A1,X)     ; Jump through one of six bank-local words.
```

### 87:93AD

Aim once at jump setup using integer displacement.

```asm
; Source    M   X   Instruction       Interpretation
87:93AD   8   8   LDA #$02
87:93AF   8   8   STA $03           ; Wait for the launch marker.
87:93B1   8   8   JSL $84AC9B       ; Face the player.
87:93B5   8   8   LDA #$01
87:93B7   8   8   JSL $848F07       ; Choose body selector one.
87:93BB   8   8   LDA #$07
87:93BD   8   8   STA $37           ; Issue trunk command seven.
87:93BF   8   8   REP #$20
87:93C1  16   8   LDA $0BAD
87:93C4  16   8   SEC
87:93C5  16   8   SBC $05
87:93C7  16   8   ASL A
87:93C8  16   8   ASL A
87:93C9  16   8   STA $1A           ; Save 4 times (player X minus body X) as 16-bit fixed-point velocity.
87:93CB  16   8   LDA #$0593
87:93CE  16   8   STA $1C           ; Upward velocity starts at $0593.
87:93D0  16   8   SEP #$20
87:93D2   8   8   LDA #$30
87:93D4   8   8   STA $1E           ; Gravity decrement is $30 per update.
87:93D6   8   8   RTS
```

### 87:93D7

The first movement occurs on the launch marker itself.

```asm
; Source    M   X   Instruction       Interpretation
87:93D7   8   8   JSL $848EEA       ; Advance animation.
87:93DB   8   8   JSL $8491BE       ; Correct terrain before the first move.
87:93DF   8   8   LDA $0F
87:93E1   8   8   BPL $87:93EF      ; Without bit 7 remain in the wind-up.
87:93E3   8   8   LDA #$04
87:93E5   8   8   STA $03           ; Arm the rising step.
87:93E7   8   8   LDA #$FF
87:93E9   8   8   STA $2F           ; Set the airborne flag to $FF.
87:93EB   8   8   JSL $8281E8       ; Apply gravity and movement immediately.
87:93EF   8   8   RTS
```

### 82:81E8

Compute the new upward speed before entering shared motion.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Use only the low byte of acceleration.
82:81F1  16   8   SBC $1C           ; Compute gravity minus old speed.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Negate that difference to store old speed minus gravity.
82:81F9  16   8   BRA $82:820B      ; Branch to the shared coordinate update at $82:820B.
```

### 87:93F0

Rise until upward speed is strictly negative.

```asm
; Source    M   X   Instruction       Interpretation
87:93F0   8   8   JSL $8281E8       ; Apply gravity and displacement first.
87:93F4   8   8   JSL $848EEA       ; Advance the selector.
87:93F8   8   8   JSL $8491BE       ; Probe terrain.
87:93FC   8   8   LDA $1D
87:93FE   8   8   BPL $87:940E      ; Zero vertical speed still counts as rising.
87:9400   8   8   LDA #$06
87:9402   8   8   STA $03           ; Change to falling.
87:9404   8   8   LDA #$03
87:9406   8   8   JSL $848F07       ; Select body animation three.
87:940A   8   8   LDA #$09
87:940C   8   8   STA $37           ; Issue trunk command nine.
87:940E   8   8   RTS
```

### 87:940F

Falling ends on ground contact and initializes two independent clocks.

```asm
; Source    M   X   Instruction       Interpretation
87:940F   8   8   JSL $8281E8       ; Move with gravity.
87:9413   8   8   JSL $848EEA       ; Advance the selector.
87:9417   8   8   JSL $8491BE       ; Resolve terrain before reading contact.
87:941B   8   8   LDA $2B
87:941D   8   8   AND #$04
87:941F   8   8   BEQ $87:9441      ; Without contact bit two stay airborne.
87:9421   8   8   LDA #$08
87:9423   8   8   STA $03           ; Begin landing.
87:9425   8   8   LDA #$04
87:9427   8   8   JSL $848F07       ; Select body animation four.
87:942B   8   8   LDA #$0A
87:942D   8   8   STA $37           ; Request trunk selector ten.
87:942F   8   8   STZ $2F           ; Clear the airborne flag.
87:9431   8   8   LDA #$4D
87:9433   8   8   JSL $8088A2       ; Request the landing cue.
87:9437   8   8   LDA #$1E
87:9439   8   8   STA $3A           ; Give the subsequent stun test 30 updates.
87:943B   8   8   LDA #$4B
87:943D   8   8   JSL $84A333       ; Request 75 units of shake independently.
87:9441   8   8   RTS
```

### 87:9442

Wait for a negative landing marker before recovery.

```asm
; Source    M   X   Instruction       Interpretation
87:9442   8   8   JSL $848EEA       ; Advance animation.
87:9446   8   8   JSL $8491BE       ; Resolve terrain.
87:944A   8   8   LDA $0F
87:944C   8   8   BPL $87:9460      ; Bit 7 clear keeps the landing active.
87:944E   8   8   LDA #$0A
87:9450   8   8   STA $03           ; Select step $0A.
87:9452   8   8   LDA #$3C
87:9454   8   8   STA $34           ; Wait 60 updates.
87:9456   8   8   LDA #$00
87:9458   8   8   JSL $848F07       ; Return to selector zero.
87:945C   8   8   LDA #$06
87:945E   8   8   STA $37           ; Request trunk selector six.
87:9460   8   8   RTS
```

### 87:9461

Jump recovery performs its regular updates before checking the clock.

```asm
; Source    M   X   Instruction       Interpretation
87:9461   8   8   JSL $84AC9B       ; Refresh facing.
87:9465   8   8   JSL $848EEA       ; Advance animation.
87:9469   8   8   JSL $8491BE       ; Resolve terrain.
87:946D   8   8   DEC $34
87:946F   8   8   BNE $87:9474      ; Nonzero time exits via RTS.
87:9471   8   8   JMP $9663         ; Choose the next attack on expiry.
```

### 87:9474

Jump recovery return.

```asm
; Source    M   X   Instruction       Interpretation
87:9474   8   8   RTS               ; Resume the combat contact pass.
```

### 87:9475

Oil has three steps.

```asm
; Source    M   X   Instruction       Interpretation
87:9475   8   8   LDX $03
87:9477   8   8   JMP ($947A,X)     ; Dispatch by an even byte offset.
```

### 87:9480

Snapshot facing at oil setup.

```asm
; Source    M   X   Instruction       Interpretation
87:9480   8   8   LDA #$02
87:9482   8   8   STA $03           ; Advance to the marker step.
87:9484   8   8   JSL $84AC9B       ; Face the player once before the throw.
87:9488   8   8   LDA #$0D
87:948A   8   8   JSL $848F07       ; Select oil animation 13.
87:948E   8   8   LDA #$16
87:9490   8   8   STA $37           ; Request trunk command 22.
87:9492   8   8   JSL $8491BE       ; Resolve terrain.
87:9496   8   8   RTS
```

### 87:9497

Separate idle, positive and negative oil markers.

```asm
; Source    M   X   Instruction       Interpretation
87:9497   8   8   JSL $848EEA       ; Advance animation.
87:949B   8   8   JSL $8491BE       ; Resolve terrain without refreshing facing.
87:949F   8   8   LDA $0F
87:94A1   8   8   BEQ $87:94EE      ; Zero exits without firing.
87:94A3   8   8   BMI $87:94DC      ; Negative marker starts recovery.
87:94A5   8   8   JSL $828358       ; Positive marker requests a projectile. Allocator returns X16.
```

### 82:8358

Shared shot allocation checks both leading bytes as a word.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; Set both widths to 16.
82:835A  16  16   LDX #$1428        ; First projectile address.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; An empty first word branches to the shared success return.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance by 64 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Search eight entries below $1628.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Failure returns byte one and word X.
82:8371   8  16   RTL
```

### 87:94A9

Populate an oil projectile if a slot exists. X remains 16-bit until SEP.

```asm
; Source    M   X   Instruction       Interpretation
87:94A9   8  16   BNE $87:94D9      ; Failure bypasses all child writes.
87:94AB   8  16   INC $0000,X       ; Activate the entry.
87:94AE   8  16   LDA #$21
87:94B0   8  16   STA $000A,X       ; Set projectile ID $21.
87:94B3   8  16   LDA $11
87:94B5   8  16   AND #$40
87:94B7   8  16   STA $0011,X       ; Copy only facing bit six.
87:94BA   8  16   ASL A
87:94BB   8  16   ASL A             ; Second shift moves facing into carry.
87:94BC   8  16   REP #$20
87:94BE  16  16   LDA #$002E
87:94C1  16  16   BCS $87:94C6      ; Facing right keeps +46, otherwise use -46.
87:94C3  16  16   LDA #$FFD2
87:94C6  16  16   CLC
87:94C7  16  16   ADC $05
87:94C9  16  16   STA $0005,X       ; Write integer launch X.
87:94CC  16  16   LDA $08
87:94CE  16  16   SEC
87:94CF  16  16   SBC #$0006
87:94D2  16  16   STA $0008,X       ; Launch six pixels above the body.
87:94D5  16  16   TDC
87:94D6  16  16   STA $000C,X       ; Store the body direct page as parent.
87:94D9  16  16   SEP #$30          ; Normalize A and X/Y on both outcomes.
87:94DB   8   8   RTS
```

### 87:94DC

Finish the oil selector.

```asm
; Source    M   X   Instruction       Interpretation
87:94DC   8   8   LDA #$00
87:94DE   8   8   JSL $848F07       ; Return to selector zero.
87:94E2   8   8   LDA #$06
87:94E4   8   8   STA $37           ; Request trunk selector six.
87:94E6   8   8   LDA #$3C
87:94E8   8   8   STA $34           ; Wait 60 updates.
87:94EA   8   8   LDA #$04
87:94EC   8   8   STA $03           ; Enter recovery.
87:94EE   8   8   RTS               ; Zero markers also return here directly.
```

### 87:94EF

Oil recovery runs terrain before animation.

```asm
; Source    M   X   Instruction       Interpretation
87:94EF   8   8   JSL $84AC9B       ; Refresh facing.
87:94F3   8   8   JSL $8491BE       ; Correct terrain.
87:94F7   8   8   JSL $848EEA       ; Advance animation.
87:94FB   8   8   DEC $34
87:94FD   8   8   BNE $87:9502      ; Keep waiting above zero.
87:94FF   8   8   JMP $9663         ; Enter the attack chooser.
```

### 87:9502

Oil recovery return.

```asm
; Source    M   X   Instruction       Interpretation
87:9502   8   8   RTS               ; Return to combat contact.
```

### 87:9503

Fire burst dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:9503   8   8   LDX $03
87:9505   8   8   JMP ($9508,X)     ; Use the current step as an even offset into three handler words.
```

### 87:950E

Start a fire burst without replacing an interrupted remaining count.

```asm
; Source    M   X   Instruction       Interpretation
87:950E   8   8   LDA #$02
87:9510   8   8   STA $03           ; Select marker processing.
87:9512   8   8   LDA #$05
87:9514   8   8   JSL $848F07       ; Body selector five.
87:9518   8   8   LDA #$0B
87:951A   8   8   STA $37           ; Trunk selector eleven.
87:951C   8   8   LDA $35
87:951E   8   8   BNE $87:9537      ; A pending shot count suppresses the random draw.
87:9520   8   8   LDA #$04
87:9522   8   8   STA $35           ; Default to four attempts.
87:9524   8   8   JSL $849086       ; Take one shared random byte.
87:9528   8   8   LSR A
87:9529   8   8   BCC $87:9537      ; Even draws keep four.
87:952B   8   8   AND #$0F          ; For odd draws use original bits one through four.
87:952D   8   8   CMP #$03
87:952F   8   8   BCS $87:9535      ; Values three through fifteen add one attempt.
87:9531   8   8   DEC $35           ; Values zero through two reduce the burst to three.
87:9533   8   8   BRA $87:9537      ; Continue through the terrain call.
```

### 87:9535

Finish burst setup.

```asm
; Source    M   X   Instruction       Interpretation
87:9535   8   8   INC $35           ; The upper odd-draw band produces five attempts.
87:9537   8   8   JSL $8491BE       ; All setup paths resolve terrain once.
87:953B   8   8   RTS
```

### 87:953C

Only positive fire markers attempt an allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:953C   8   8   JSL $84AC9B       ; Refresh facing every active fire step.
87:9540   8   8   JSL $848EEA       ; Advance animation.
87:9544   8   8   JSL $8491BE       ; Resolve terrain.
87:9548   8   8   LDA $0F
87:954A   8   8   BEQ $87:959D      ; Zero markers bypass allocation and still test the oil edge.
87:954C   8   8   BMI $87:9587      ; Negative markers check for completion first.
87:954E   8   8   JSL $828358       ; A positive marker requests an entry, returning byte A and word X.
```

### 87:9552

Spend a shot even when the pool is full. This route bypasses the edge test.

```asm
; Source    M   X   Instruction       Interpretation
87:9552   8  16   BNE $87:9582      ; On failure jump directly to width restoration.
87:9554   8  16   INC $0000,X       ; Mark the new entry active.
87:9557   8  16   LDA #$20
87:9559   8  16   STA $000A,X       ; Fire projectile ID is $20.
87:955C   8  16   LDA $11
87:955E   8  16   AND #$40
87:9560   8  16   STA $0011,X       ; Copy only facing bit six.
87:9563   8  16   ASL A
87:9564   8  16   ASL A             ; Transfer facing to carry.
87:9565   8  16   REP #$20
87:9567  16  16   LDA #$002A
87:956A  16  16   BCS $87:956F      ; Use +42 facing right or -42 facing left.
87:956C  16  16   LDA #$FFD6
87:956F  16  16   CLC
87:9570  16  16   ADC $05
87:9572  16  16   STA $0005,X       ; Write launch X.
87:9575  16  16   LDA $08
87:9577  16  16   SEC
87:9578  16  16   SBC #$0007
87:957B  16  16   STA $0008,X       ; Write launch Y seven pixels above the body.
87:957E  16  16   TDC
87:957F  16  16   STA $000C,X       ; Copy the parent direct page.
87:9582  16  16   SEP #$30          ; Restore byte widths regardless of allocation success.
87:9584   8   8   DEC $35           ; Reduce the attempt count in both cases.
87:9586   8   8   RTS               ; Return before the oil edge check.
```

### 87:9587

A negative marker can finish the burst and still allow immediate reversal.

```asm
; Source    M   X   Instruction       Interpretation
87:9587   8   8   LDA $35
87:9589   8   8   BNE $87:959D      ; Any attempts left keep the current selector active.
87:958B   8   8   LDA #$04
87:958D   8   8   STA $03           ; Otherwise advance to recovery.
87:958F   8   8   LDA #$5A
87:9591   8   8   STA $34           ; Store 90 updates.
87:9593   8   8   LDA #$00
87:9595   8   8   JSL $848F07       ; Return to body selector zero.
87:9599   8   8   LDA #$06
87:959B   8   8   STA $37           ; Request trunk selector six.
87:959D   8   8   JMP $973C         ; Tail-call the oil edge check even after setting recovery.
```

### 87:95A0

Fire recovery.

```asm
; Source    M   X   Instruction       Interpretation
87:95A0   8   8   JSL $84AC9B       ; Refresh facing.
87:95A4   8   8   JSL $848EEA       ; Advance animation.
87:95A8   8   8   JSL $8491BE       ; Resolve terrain.
87:95AC   8   8   DEC $34
87:95AE   8   8   BNE $87:95B3      ; Wait while the timer remains nonzero.
87:95B0   8   8   JMP $9663         ; Choose a fresh action.
```

### 87:95B3

Fire recovery return.

```asm
; Source    M   X   Instruction       Interpretation
87:95B3   8   8   RTS               ; Resume combat after action dispatch.
```

### 87:95B4

Conveyor reversal dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:95B4   8   8   LDX $03
87:95B6   8   8   JMP ($95B9,X)     ; Four even offsets into the bank-local table.
```

### 87:95C1

Start a reversal without clearing pending shots.

```asm
; Source    M   X   Instruction       Interpretation
87:95C1   8   8   LDA #$02
87:95C3   8   8   STA $03           ; Wait for the selector marker.
87:95C5   8   8   LDA #$0C
87:95C7   8   8   JSL $848F07       ; Select body animation twelve.
87:95CB   8   8   LDA #$13
87:95CD   8   8   STA $37           ; Request trunk selector 19.
87:95CF   8   8   JSL $8491BE       ; Resolve terrain.
87:95D3   8   8   JSL $84AC9B       ; Refresh facing after correction.
87:95D7   8   8   RTS
```

### 87:95D8

The reversal cue precedes the actual conveyor change.

```asm
; Source    M   X   Instruction       Interpretation
87:95D8   8   8   JSL $848EEA       ; Advance animation.
87:95DC   8   8   JSL $8491BE       ; Resolve terrain.
87:95E0   8   8   LDA $0F
87:95E2   8   8   BPL $87:95F2      ; Wait for marker bit seven.
87:95E4   8   8   LDA #$3C
87:95E6   8   8   STA $34           ; Start a 60-update delay.
87:95E8   8   8   LDA #$04
87:95EA   8   8   STA $03           ; Enter step four.
87:95EC   8   8   LDA #$A1
87:95EE   8   8   JSL $8088CD       ; Issue cue $A1 before changing the strip.
87:95F2   8   8   RTS
```

### 87:95F3

Toggle the map command and start a second delay.

```asm
; Source    M   X   Instruction       Interpretation
87:95F3   8   8   JSL $8491BE       ; Resolve terrain.
87:95F7   8   8   DEC $34
87:95F9   8   8   BNE $87:9617      ; Nonzero time bypasses the change.
87:95FB   8   8   LDA $38
87:95FD   8   8   EOR #$01          ; Toggle only bit zero of the current command.
87:95FF   8   8   STA $38           ; Save the new command, alternating two and three.
87:9601   8   8   JSL $848000       ; Run the stage script with that value in A.
87:9605   8   8   LDA #$00
87:9607   8   8   JSL $848F07       ; Select body animation zero.
87:960B   8   8   LDA #$06
87:960D   8   8   STA $37           ; Request trunk selector six.
87:960F   8   8   LDA #$06
87:9611   8   8   STA $03           ; Advance to step six.
87:9613   8   8   LDA #$3C
87:9615   8   8   STA $34           ; Arm a fresh 60-update wait.
87:9617   8   8   RTS
```

### 87:9618

Resume an interrupted burst before the high-player rule or any new roll.

```asm
; Source    M   X   Instruction       Interpretation
87:9618   8   8   JSL $8491BE       ; Resolve terrain.
87:961C   8   8   JSL $84AC9B       ; Refresh facing.
87:9620   8   8   DEC $34
87:9622   8   8   BNE $87:9638      ; Await the second expiry.
87:9624   8   8   LDA $35
87:9626   8   8   BEQ $87:9635      ; No remaining attempts enters the ordinary chooser.
87:9628   8   8   LDA #$04
87:962A   8   8   STA $02           ; Restore the fire attack.
87:962C   8   8   STA $3B           ; Also restore fire as the previous choice.
87:962E   8   8   LDA #$01
87:9630   8   8   STA $3C           ; Reset the repetition count to one.
87:9632   8   8   STZ $03           ; Run setup again with +$35 intact.
87:9634   8   8   RTS               ; Return without a random draw.
```

### 87:9635

Reversal with no pending burst.

```asm
; Source    M   X   Instruction       Interpretation
87:9635   8   8   JMP $9663         ; Enter the common decision path.
```

### 87:9638

Reversal countdown return.

```asm
; Source    M   X   Instruction       Interpretation
87:9638   8   8   RTS               ; Return to the combat pass.
```

### 87:9639

Both final phase offsets enter the shared defeat controller.

```asm
; Source    M   X   Instruction       Interpretation
87:9639   8   8   JSL $84A66D       ; Call the shared defeat sequencer.
87:963D   8   8   BPL $87:9658      ; Nonnegative result continues the local display path.
87:963F   8   8   LDA $1F7A
87:9642   8   8   CMP #$09
87:9644   8   8   BCC $87:9654      ; On a negative result, stage IDs below nine bypass the extra commands.
87:9646   8   8   LDA #$1C
87:9648   8   8   JSL $8087A2       ; Request command $1C.
87:964C   8   8   LDA #$F5
87:964E   8   8   LDY #$03
87:9650   8   8   JSL $80887F       ; Forward A=$F5 and Y=$03.
87:9654   8   8   JML $828398       ; Tail-call removal.
```

### 87:9658

Defeat display cutoff.

```asm
; Source    M   X   Instruction       Interpretation
87:9658   8   8   LDA $03
87:965A   8   8   CMP #$14          ; Compare the defeat step to $14.
87:965C   8   8   BCS $87:9662      ; At or above the threshold return directly.
87:965E   8   8   JML $8280B4       ; Earlier steps retain the common actor tail.
```

### 87:9662

Late defeat return.

```asm
; Source    M   X   Instruction       Interpretation
87:9662   8   8   RTL               ; Return directly to the long-call wrapper.
```

### 87:9663

Force a jump when the unsigned screen row is below 112.

```asm
; Source    M   X   Instruction       Interpretation
87:9663   8   8   STZ $03           ; Reset the next attack step before any gate.
87:9665   8   8   REP #$20
87:9667  16   8   LDA $0BB0
87:966A  16   8   SEC
87:966B  16   8   SBC $1E50         ; Subtract camera Y from integer player Y in 16 bits.
87:966E  16   8   CMP #$0070
87:9671  16   8   BCS $87:9687      ; Rows $70 and above, including unsigned wrap, use normal selection.
87:9673  16   8   SEP #$20
87:9675   8   8   STZ $02           ; Force attack offset zero.
87:9677   8   8   STZ $03           ; Force step zero.
87:9679   8   8   LDA $3B
87:967B   8   8   BEQ $87:9684      ; A previous jump increments the run without checking its length.
87:967D   8   8   STZ $3B           ; Record jump as the previous action.
87:967F   8   8   LDA #$01
87:9681   8   8   STA $3C           ; A newly forced jump counts once.
87:9683   8   8   RTS               ; No random draw or oil edge override on this path.
```

### 87:9684

High-player consecutive jump.

```asm
; Source    M   X   Instruction       Interpretation
87:9684   8   8   INC $3C           ; Increment the byte even when the existing run is at least three.
87:9686   8   8   RTS
```

### 87:9687

Build the horizontal band using the full unsigned absolute difference.

```asm
; Source    M   X   Instruction       Interpretation
87:9687   8   8   REP #$20          ; Both the ordinary gate and repeat rejection reestablish word A here.
87:9689  16   8   LDA $05
87:968B  16   8   SEC
87:968C  16   8   SBC $0BAD         ; Subtract player X from the body.
87:968F  16   8   BCS $87:9695      ; A nonnegative difference already has the desired magnitude.
87:9691  16   8   EOR #$FFFF
87:9694  16   8   INC A             ; Complete the negation after a borrow.
87:9695  16   8   CMP #$0080        ; Compare all sixteen bits before returning to byte A.
87:9698  16   8   SEP #$20
87:969A   8   8   BCC $87:96A0      ; Only distances below 128 need the second threshold.
87:969C   8   8   LDA #$20          ; Select row offset $20 for distances at least 128.
87:969E   8   8   BRA $87:96AA      ; Proceed to the trunk gate.
```

### 87:96A0

Separate middle and close bands.

```asm
; Source    M   X   Instruction       Interpretation
87:96A0   8   8   CMP #$50
87:96A2   8   8   BCC $87:96A8      ; Distance below 80 selects the first row.
87:96A4   8   8   LDA #$10          ; Distances 80 through 127 use offset $10.
87:96A6   8   8   BRA $87:96AA      ; Proceed to the trunk gate.
```

### 87:96A8

Use the low random nibble within one of six 16-byte rows.

```asm
; Source    M   X   Instruction       Interpretation
87:96A8   8   8   LDA #$00          ; Nearest intact row starts at zero.
87:96AA   8   8   LDX $36
87:96AC   8   8   BNE $87:96B1      ; Any remaining trunk strength leaves the first three rows selected.
87:96AE   8   8   CLC
87:96AF   8   8   ADC #$30          ; Without the trunk add $30 to select rows three through five.
87:96B1   8   8   STA $0000         ; Store the row base in absolute scratch, distinct from the actor direct page.
87:96B4   8   8   JSL $849086       ; Consume one random byte for each candidate.
87:96B8   8   8   AND #$0F          ; Column is the low nibble, zero through fifteen.
87:96BA   8   8   CLC
87:96BB   8   8   ADC $0000
87:96BE   8   8   TAX
87:96BF   8   8   LDA $C843,X       ; DB=$86 gives $86:C843 + X. Six rows of 16 byte offsets, with maximum index $5F.
87:96C2   8   8   STA $02           ; Publish a tentative attack.
87:96C4   8   8   CMP #$02
87:96C6   8   8   BNE $87:96F9      ; Only candidate $02 requires the oil count loop.
87:96C8   8   8   LDA #$02
87:96CA   8   8   STA $0000         ; Reuse the row scratch for a countdown of two active oil entries.
```

### 84:9086

Shared byte draw, entered with byte A and X from both decision points.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8   8   PHP               ; Save the caller status.
84:9087   8   8   REP #$20
84:9089  16   8   LDA $0BA6         ; Read the current little-endian seed.
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6         ; Form three times the seed modulo 65536.
84:9091  16   8   XBA               ; Move its high byte into the low accumulator.
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; Replace the high seed byte.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6         ; Add the old low byte without carry-in.
84:909B   8   8   STA $0BA6         ; Store the new low seed byte and return it in A.
84:909E   8   8   PLP               ; Restore caller flags and widths.
```

### 84:909F

Return in the original byte mode at these call sites.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8   8   RTL               ; The caller masks or shifts the returned byte.
```

### 87:96CD

Reject a new oil attack on seeing a second active oil.

```asm
; Source    M   X   Instruction       Interpretation
87:96CD   8   8   REP #$10          ; Use a word index while reading byte occupancy and type.
87:96CF   8  16   LDX #$1428        ; Begin at the first physical shot slot.
87:96D2   8  16   LDA $0000,X
87:96D5   8  16   BEQ $87:96E8      ; Skip zero activity bytes.
87:96D7   8  16   LDA $000A,X
87:96DA   8  16   CMP #$21
87:96DC   8  16   BNE $87:96E8      ; Skip non-oil types.
87:96DE   8  16   DEC $0000         ; One fewer oil needed for rejection.
87:96E1   8  16   BNE $87:96E8      ; Continue scanning if this was the first.
87:96E3   8  16   SEP #$10          ; Restore byte indices before recomputing the choice.
87:96E5   8   8   JMP $9663         ; Retry at the screen row test. A fresh candidate consumes another draw.
```

### 87:96E8

Only the oil count loop scans all eight entries.

```asm
; Source    M   X   Instruction       Interpretation
87:96E8   8  16   REP #$20
87:96EA  16  16   TXA
87:96EB  16  16   CLC
87:96EC  16  16   ADC #$0040        ; Advance the word pointer by $40.
87:96EF  16  16   TAX
87:96F0  16  16   SEP #$20          ; Narrow only A. CPX still has a two-byte operand.
87:96F2   8  16   CPX #$1628        ; Compare with the end of the pool, $1628.
87:96F5   8  16   BCC $87:96D2      ; Visit $1428 through $15E8 inclusive.
87:96F7   8  16   SEP #$10          ; Restore byte index after the scan.
```

### 87:96F9

Record a changed attack.

```asm
; Source    M   X   Instruction       Interpretation
87:96F9   8   8   LDA $02
87:96FB   8   8   CMP $3B           ; Compare candidate with the prior accepted action.
87:96FD   8   8   BEQ $87:9707      ; Equal values go through the repeat cap.
87:96FF   8   8   STA $3B           ; Update the previous choice.
87:9701   8   8   LDA #$01
87:9703   8   8   STA $3C           ; Count the first occurrence.
87:9705   8   8   BRA $87:9717      ; Run the edge override after accepting this choice.
```

### 87:9707

Repeat rejection has a different reentry point from the oil limit.

```asm
; Source    M   X   Instruction       Interpretation
87:9707   8   8   LDA $3C
87:9709   8   8   CMP #$03
87:970B   8   8   BCC $87:9714      ; Allow the second and third identical choices.
87:970D   8   8   LDX $36
87:970F   8   8   BEQ $87:9714      ; Without the trunk ignore the repeat limit.
87:9711   8   8   JMP $9687         ; Reroll at the horizontal band calculation without rechecking player Y.
```

### 87:9714

Accepted actions can still be replaced by reversal.

```asm
; Source    M   X   Instruction       Interpretation
87:9714   8   8   INC A
87:9715   8   8   STA $3C           ; Save the incremented byte count for an accepted repeat.
87:9717   8   8   JSR $973C         ; Check the first physical oil slot, including after a changed action.
87:971A   8   8   RTS               ; Return to combat after the final action has been chosen.
```

### 87:971B

Landing stun consumes the remaining window on the first eligible update.

```asm
; Source    M   X   Instruction       Interpretation
87:971B   8   8   LDA $3A
87:971D   8   8   BEQ $87:973B      ; Zero is inactive.
87:971F   8   8   BMI $87:973B      ; The sign bit also bypasses the test.
87:9721   8   8   LDA $0C32
87:9724   8   8   ORA $1F0C
87:9727   8   8   BNE $87:9739      ; Either blocking flag spends one update without applying the stun.
87:9729   8   8   LDA $0C06
87:972C   8   8   AND #$04
87:972E   8   8   BEQ $87:9739      ; Ground bit two must be present.
87:9730   8   8   LDA $3A
87:9732   8   8   JSL $84A008       ; Pass the remaining count, potentially the full 30 on landing.
87:9736   8   8   STZ $3A           ; Consume the window after the call.
87:9738   8   8   RTS
```

### 87:9739

Blocked landing window.

```asm
; Source    M   X   Instruction       Interpretation
87:9739   8   8   DEC $3A           ; Spend one pending update.
87:973B   8   8   RTS               ; Inactive windows return without decrementing.
```

### 87:973C

The reversal test examines only an active oil in physical slot zero.

```asm
; Source    M   X   Instruction       Interpretation
87:973C   8   8   LDA $36
87:973E   8   8   BEQ $87:9793      ; A severed trunk disables reversal entirely.
87:9740   8   8   REP #$10          ; Select a word-sized slot pointer.
87:9742   8  16   LDX #$1428        ; First slot is $1428.
87:9745   8  16   LDA $0000,X
87:9748   8  16   BEQ $87:9782      ; An inactive entry goes to the stride test.
87:974A   8  16   LDA $000A,X
87:974D   8  16   CMP #$21
87:974F   8  16   BNE $87:9782      ; Only actor type $21 qualifies.
87:9751   8  16   LDA $38
87:9753   8  16   LSR A             ; Transfer the conveyor low bit to carry.
87:9754   8  16   REP #$20
87:9756  16  16   BCC $87:9761      ; Even command values use the right edge.
87:9758  16  16   LDA $0005,X
87:975B  16  16   SEC
87:975C  16  16   SBC $1E5E         ; Odd command values measure oil X minus the left bound.
87:975F  16  16   BRA $87:976C      ; Preserve subtraction carry through the branch.
```

### 87:9761

Apply the edge override on a distance in the inclusive range 0..63.

```asm
; Source    M   X   Instruction       Interpretation
87:9761  16  16   LDA $1E60
87:9764  16  16   CLC
87:9765  16  16   ADC #$0100        ; The right edge is the requested right origin plus 256.
87:9768  16  16   SEC
87:9769  16  16   SBC $0005,X       ; Subtract integer oil X.
87:976C  16  16   BCC $87:9782      ; Either edge calculation rejects a borrow.
87:976E  16  16   CMP #$0040
87:9771  16  16   BCS $87:9782      ; A distance of exactly 64 already fails.
87:9773  16  16   SEP #$30          ; Restore byte widths.
87:9775   8   8   LDA #$06
87:9777   8   8   STA $02           ; Override the current attack with reversal.
87:9779   8   8   STA $3B           ; Record reversal as the last action too.
87:977B   8   8   LDA #$01
87:977D   8   8   STA $3C           ; Reset the repetition count to one.
87:977F   8   8   STZ $03           ; Reenter at step zero without clearing the pending fire count.
87:9781   8   8   RTS
```

### 87:9782

The stride comparison stops after slot zero. Entry A may be byte or word, REP normalizes it immediately.

```asm
; Source    M   X   Instruction       Interpretation
87:9782   8  16   REP #$20          ; Normalize to word A with word index still active.
87:9784  16  16   TXA
87:9785  16  16   CLC
87:9786  16  16   ADC #$0040        ; Compute $1428 + $40 = $1468.
87:9789  16  16   TAX
87:978A  16  16   SEP #$20          ; Narrow A only.
87:978C   8  16   CPX #$0040        ; The literal bound is $0040, unlike the counting loop at $87:96F2.
87:978F   8  16   BCC $87:9745      ; Unsigned $1468 is already at least $0040. No second slot reaches the test.
87:9791   8  16   SEP #$10          ; Restore byte indices.
87:9793   8   8   RTS               ; A severed trunk branches here directly in byte mode.
```

### 82:820B

Integrate signed 16-bit velocities into two 24-bit coordinates, entered from the gravity branch.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Keep A at word width and clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal speed to fractional and low integer X bytes.
82:8211  16   8   STA $04           ; Write the lower 16 bits of X.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; A nonnegative velocity contributes a high byte of zero.
82:821B   8   8   DEC A             ; Use $FF for negative horizontal speed.
82:821C   8   8   ADC $06           ; Propagate carry from the lower sum with the sign extension.
82:821E   8   8   STA $06           ; Store the high X byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward speed from the lower 16 bits of Y.
82:8227  16   8   STA $07           ; Store the lower Y word.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Prepare a zero sign extension without changing carry.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Keep the zero extension for nonnegative speeds.
82:8232   8   8   DEC $0000         ; Use $FF for a negative vertical speed.
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Apply the sign extension with the outstanding borrow.
82:823A   8   8   STA $09           ; Store the high Y byte.
82:823C   8   8   PLP               ; Restore widths and flags from the gravity entry.
```

### 82:823D

Gravity path restores byte widths at the original call sites.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return to the jump step.
```

### 84:AC9B

Facing uses a full 16-bit unsigned comparison and assigns equality to the right.

```asm
; Source    M   X   Instruction       Interpretation
84:AC9B   8   8   PHP
84:AC9C   8   8   SEP #$20
84:AC9E   8   8   LDA #$40
84:ACA0   8   8   TRB $11           ; Clear bit six before computing direction.
84:ACA2   8   8   REP #$20
84:ACA4  16   8   LDA $0BAD
84:ACA7  16   8   SEC
84:ACA8  16   8   SBC $05           ; Subtract body X from player X. Carry is set on equality or when the player is to the right.
84:ACAA  16   8   SEP #$20
84:ACAC   8   8   LDA #$00
84:ACAE   8   8   ROR A             ; Rotate carry into bit seven of an empty byte.
84:ACAF   8   8   LSR A             ; Shift that result into bit six.
84:ACB0   8   8   TSB $11           ; Install the new facing bit.
84:ACB2   8   8   PLP               ; Restore the original status.
```

### 84:ACB3

Return from the facing helper.

```asm
; Source    M   X   Instruction       Interpretation
84:ACB3   8   8   RTL               ; The Mammoth attack callers enter in byte mode.
```

## Sources

- `docs/bosses/review/X1-FlameMammoth.md`
- `docs/bosses/encounters/X1-FlameMammoth.md`
- `MegaEDXCore/Research/mmx1-flame-mammoth.json`
- `XSharp.Bosses.X1/Controllers/FlameMammothControl.cs`
- `XSharp.Tests/X1FlameMammothControlTests.cs`

## Open questions

- Static analysis only. No live timing or whole-encounter comparison. Marker spacing comes from animation scripts outside these blocks.
- The absolute attack table assumes the startup data bank survives into the actor update. No exhaustive interrupt or bank lifetime audit.
- The shared weapon scanner, stun routine, camera, conveyor map writes, detached trunk and defeat sequencer need their own trace for end-to-end behavior.
