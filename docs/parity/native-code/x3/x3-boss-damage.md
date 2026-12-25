# X3 — Boss flash countdown, damage response and Blizzard Buffalo receiver changes

The shared $02:DF64 helper samples bit 1 of $09CC before decrementing +$37. At 1 to 0 it ORs the saved attribute byte into +$11 and copies $1F57 into +$28 before the action runs. A zero timer on entry only ORs the attributes. Blizzard Buffalo scans weapons after the action. A surviving positive hit starts 60 with row $01 and clears bits 1-3 immediately. Counting the hit as update 0, ordinary expiry occurs before scan 60. For $08/$11/$1E the 30th stagger dispatch overwrites the decremented count of 30 with 90. Expiry then occurs before scan 120. Both predictions assume uninterrupted fight dispatches with no intervening state or receiver overrides. Beam actions write both rows independently of the countdown. Preserve the order in BlizzardBuffaloControl and use the post-action row for collision. Static analysis of the local US X3 revision only.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Blizzard Buffalo direct page | +$01 | 1 | Primary routine offset. $02 runs the combat path and $04 selects defeat. | `03:C861`, `03:CA36`, `03:CA44` |
| Blizzard Buffalo direct page | +$02 | 1 | Even byte offset in the combat action table. $0C is beam and $0E is stagger. | `03:CA08`, `03:CA7E`, `03:CD48` |
| Blizzard Buffalo direct page | +$03 | 1 | Beam substate offset. The stagger entry does not overwrite this byte. Recovery clears it. | `03:CCEE`, `03:CD03`, `03:CD1C`, `03:CD4A` |
| Blizzard Buffalo direct page | +$05 | 2 | Integer X coordinate adjusted by four on selected stagger timer values. | `03:CD67`, `03:CD71` |
| Blizzard Buffalo direct page | +$0F | 1 | Bit 7 admits the beam setup and recovery transitions. | `03:CCF9`, `03:CD25` |
| Blizzard Buffalo direct page | +$11 | 1 | Live attributes. The flash helper clears mask $0E. Stagger movement tests bit 6 separately. | `03:C90C`, `02:DF6F`, `02:DF7A`, `02:DF82`, `03:CA94`, `03:CD59` |
| Blizzard Buffalo direct page | +$27 | 1 | Current HP byte. This caller tests the complete byte for zero after a zero scan result. | `03:C8FE`, `03:CA1A` |
| Blizzard Buffalo direct page | +$28 | 1 | Live receiver row. $01 selects flash, $0D selects beam and $13 is the ordinary body row. | `03:C8F9`, `02:DF87`, `03:CA90`, `03:CD0A`, `03:CD31` |
| Blizzard Buffalo direct page | +$30 | 1 | Weapon scan gate. The preliminary helper can force it to one independently of the row. | `04:D8DE` |
| Blizzard Buffalo direct page | +$37 | 1 | Remaining active flash helper calls. Zero on entry skips the decrement and the receiver copy. | `03:C906`, `02:DF64`, `02:DF7C`, `03:CA8C`, `03:CD44` |
| Blizzard Buffalo direct page | +$38 | 1 | Complete saved attribute byte ORed back into the live value. | `03:C90E`, `02:DF68`, `02:DF78`, `02:DF80` |
| Blizzard Buffalo direct page | +$39 | 1 | Action timer shared by beam, stagger and wait. It is independent of the flash timer. | `03:CA7A`, `03:CCFF`, `03:CD16`, `03:CD2B`, `03:CBA8`, `03:CD3A`, `03:CD40`, `03:CD53` |
| WRAM | $09CC | 1 | Shared phase byte. Original bit 1 enables the intermediate attribute OR. | `02:DF71` |
| WRAM | $1F2F | 1 | Weapon column selected by the last scan. Three exact values trigger stagger after positive damage. | `03:CA65` |
| WRAM | $1F54 | 3 | Published primary routine, action and substate in three consecutive bytes. | `03:CA46`, `03:CA4B`, `03:CA50` |
| WRAM | $1F57 | 1 | Receiver for expiry. Initialization and beam transitions replace it. Ordinary hit entry writes only the live row. | `03:C8FB`, `03:CD0C`, `03:CD33`, `02:DF84` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:C868` | `F7 C9` | `03` | `03:C9F7` | `03:C863` | Offset $02 in the primary table at $03:C866, with word entries in the program bank. |
| `03:C86A` | `7A CD` | `03` | `03:CD7A` | `03:C863` | Offset $04 in the primary table selects the defeat dispatch. |
| `03:C8F6` | `5C E1 02` | encoded | `02:E15C` | `03:C8F5` | Long call to the common initializer before saving the row. |
| `03:C9F8` | `D5 D8 04` | encoded | `04:D8D5` | `03:C9F7` | Preliminary scan gate before flash processing. |
| `03:C9FC` | `64 DF 02` | encoded | `02:DF64` | `03:C9FB` | Long call to the shared flash countdown. |
| `03:CAA3` | `EE CC` | `03` | `03:CCEE` | `03:CA0A` | Action $0C is a byte offset into the table at $03:CA97. |
| `03:CAA5` | `3A CD` | `03` | `03:CD3A` | `03:CA0A` | Action $0E selects the stagger countdown through the adjacent word. |
| `03:CA0E` | `74 CB 04` | encoded | `04:CB74` | `03:CA0D` | Long call to the weapon scan after the current action. |
| `03:CA16` | `5F CA` | `03` | `03:CA5F` | `03:CA15` | Program-bank local call for a surviving positive result. |
| `03:CA2F` | `31 CB 04` | encoded | `04:CB31` | `03:CA2E` | Body contact call in the eligible zero-result path. |
| `03:CA81` | `C0 D0 04` | encoded | `04:D0C0` | `03:CA80` | Long call to the release helper in the stagger path. |
| `03:CCF3` | `F9 CC` | `03` | `03:CCF9` | `03:CCF0` | Beam substate 0 enters setup. |
| `03:CCF5` | `16 CD` | `03` | `03:CD16` | `03:CCF0` | Beam substate 2 enters hold. |
| `03:CCF7` | `25 CD` | `03` | `03:CD25` | `03:CCF0` | Beam substate 4 enters recovery. |
| `03:CD37` | `A6 CB` | `03` | `03:CBA6` | `03:CD36` | Local jump to the wait setup that overwrites the temporary timer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:C861

Select the boss routine using a byte offset in the program bank.

```asm
; Source    M   X   Instruction       Interpretation
03:C861   8   8   LDX $01           ; The routine and action are adjacent bytes. Byte indices are also supported by LDX #$00 at $03:CAAD in the action code.
03:C863   8   8   JMP ($C866,X)     ; Routine $02 selects combat through the second word. Routine $04 selects the defeat handler.
```

### 03:C8F5

Capture the normal receiver and sprite attributes at initialization.

```asm
; Source    M   X   Instruction       Interpretation
03:C8F5   8   8   JSL $02E15C       ; Common initialization reads the five-byte event record. For event $52 the receiver at $06:E427 is $13.
03:C8F9   8   8   LDA $28
03:C8FB   8   8   STA $1F57         ; Save the current row separately from live +$28. The common flash helper reads this global at expiry.
03:C8FE   8   8   STZ $27           ; Clear the current HP byte before the entrance sequence.
03:C900   8   8   STZ $3B
03:C902   8   8   STZ $3D
03:C904   8   8   STZ $35
03:C906   8   8   STZ $37           ; Start with no active flash countdown.
03:C908   8   8   LDA #$06
03:C90A   8   8   STA $12
03:C90C   8   8   LDA $11
03:C90E   8   8   STA $38           ; Save the entire +$11 byte for later OR operations. There is no mask on this copy.
```

### 03:C9F7

Run the gate and flash helper before the action, then resolve the first weapon result.

```asm
; Source    M   X   Instruction       Interpretation
03:C9F7   8   8   JSL $04D8D5       ; The preliminary gate can set +$30 and inhibit the subsequent weapon scan.
03:C9FB   8   8   JSL $02DF64       ; Process an existing flash before the action can change +$28.
03:C9FF   8   8   LDA #$FF
03:CA01   8   8   STA $2126         ; Write the first window register. The following byte increment wraps $FF to zero.
03:CA04   8   8   INC A
03:CA05   8   8   STA $2127         ; Write zero to the second register. The consecutive stores and immediate operands use byte A.
03:CA08   8   8   LDX $02           ; Read the action as an even byte offset, independent of the substate at +$03.
03:CA0A   8   8   JSR ($CA97,X)     ; The local table includes beam at offset $0C and stagger at $0E.
03:CA0D   8   8   JSL $04CB74       ; Scan after movement and receiver changes. Both the no-hit exit and common impact exit restore 8-bit registers.
03:CA11   8   8   BMI $03:CA34      ; A negative result enters defeat immediately, before the reaction code.
03:CA13   8   8   BEQ $03:CA1A      ; A zero result bypasses hit feedback. The next branch checks the current HP byte.
03:CA15   8   8   JSR $CA5F         ; Positive result selects the surviving hit reaction once.
03:CA18   8   8   BRA $03:CA44      ; Skip the ordinary body-contact path after an accepted hit.
```

### 04:D8D5

Check the low seven bits of the shared status before the flash helper.

```asm
; Source    M   X   Instruction       Interpretation
04:D8D5   8   8   LDA $09FF
04:D8D8   8   8   AND #$7F          ; Ignore bit 7 for this test.
04:D8DA   8   8   BNE $04:D8E0      ; Any low bit set leaves the existing gate untouched.
04:D8DC   8   8   LDA #$01
04:D8DE   8   8   STA $30           ; Otherwise force +$30 to one. This write is independent of the flash counter and damage row.
04:D8E0   8   8   RTL
```

### 02:DF64

Idle flash path in the common boss helper. The caller supplies 8-bit A and indices.

```asm
; Source    M   X   Instruction       Interpretation
02:DF64   8   8   LDA $37           ; Read the remaining count before touching any attribute bits.
02:DF66   8   8   BNE $02:DF6D      ; Skip to the active path only for a nonzero count.
02:DF68   8   8   LDA $38
02:DF6A   8   8   TSB $11           ; OR saved +$38 into +$11. With zero on entry no receiver is restored.
02:DF6C   8   8   RTL
```

### 02:DF6D

Process the shared flash phase and restore the receiver exactly at expiry.

```asm
; Source    M   X   Instruction       Interpretation
02:DF6D   8   8   LDA #$0E
02:DF6F   8   8   TRB $11           ; Clear only bits 1 through 3 of +$11 before choosing the phase.
02:DF71   8   8   LDA $09CC         ; Read the shared phase source independently of the remaining count.
02:DF74   8   8   LSR A
02:DF75   8   8   LSR A             ; After two shifts carry contains original bit 1.
02:DF76   8   8   BCC $02:DF7C      ; If bit 1 was clear leave the mask cleared until the expiry test.
02:DF78   8   8   LDA $38
02:DF7A   8   8   TSB $11           ; With bit 1 set OR the saved byte into the current attributes.
02:DF7C   8   8   DEC $37           ; Consume one active call even if the phase restored the attributes.
02:DF7E   8   8   BNE $02:DF89      ; A nonzero remainder leaves the live row untouched.
02:DF80   8   8   LDA $38
02:DF82   8   8   TSB $11           ; The final call always ORs the saved attributes, even when the phase skipped the earlier OR.
02:DF84   8   8   LDA $1F57         ; Read the saved row at expiry. The beam action can have changed it since initialization.
02:DF87   8   8   STA $28           ; Install the saved row before returning to the caller and its action dispatch.
02:DF89   8   8   RTL
```

### 03:CA1A

Handle a zero scan result and decide whether ordinary player contact is eligible.

```asm
; Source    M   X   Instruction       Interpretation
03:CA1A   8   8   LDA $27
03:CA1C   8   8   BEQ $03:CA34      ; Zero in the full HP byte also routes to defeat.
03:CA1E   8   8   LDA $3B
03:CA20   8   8   BMI $03:CA44      ; Skip body contact when bit 7 of the carrying flags is set.
03:CA22   8   8   LDA $09DA
03:CA25   8   8   CMP #$74
03:CA27   8   8   BEQ $03:CA44      ; Skip for player state $74.
03:CA29   8   8   LDA $0A43
03:CA2C   8   8   BNE $03:CA44      ; A nonzero player timer also skips contact.
03:CA2E   8   8   JSL $04CB31       ; The surviving zero-result path can still test the player against the body.
03:CA32   8   8   BRA $03:CA44      ; Continue into the state publication tail.
```

### 03:CA34

Enter defeat without seeding the surviving hit timer.

```asm
; Source    M   X   Instruction       Interpretation
03:CA34   8   8   LDA #$04
03:CA36   8   8   STA $01           ; Switch the primary routine to $04.
03:CA38   8   8   STZ $02           ; Reset action and substate.
03:CA3A   8   8   STZ $03
03:CA3C   8   8   STZ $3A           ; Reset the local defeat selector.
03:CA3E   8   8   LDA #$0D
03:CA40   8   8   JSL $04B967       ; Select pose $0D. The flash seed at $03:CA8A is not reached.
```

### 03:CA44

Publish the post-contact state before the common update tail.

```asm
; Source    M   X   Instruction       Interpretation
03:CA44   8   8   LDA $01
03:CA46   8   8   STA $1F54         ; Publish the new primary routine.
03:CA49   8   8   LDA $02
03:CA4B   8   8   STA $1F55         ; Publish the resulting action, including any forced stagger.
03:CA4E   8   8   LDA $03
03:CA50   8   8   STA $1F56         ; Publish the substate. The weakness reaction itself did not clear it.
03:CA53   8   8   JSL $02D636       ; Update object visibility after this weapon scan.
03:CA57   8   8   JSL $04B94A       ; Advance the current pose.
03:CA5B   8   8   JML $04BCA2       ; Tail transfer to the common object routine.
```

### 03:CA5F

Distinguish three stagger columns and set the initial protected row on every surviving hit.

```asm
; Source    M   X   Instruction       Interpretation
03:CA5F   8   8   LDA #$21
03:CA61   8   8   JSL $018000       ; Request cue $21 for a surviving hit.
03:CA65   8   8   LDA $1F2F         ; Read the column saved by the shared weapon scan, not the amount removed from HP.
03:CA68   8   8   CMP #$08
03:CA6A   8   8   BEQ $03:CA74      ; Column $08 starts stagger.
03:CA6C   8   8   CMP #$11
03:CA6E   8   8   BEQ $03:CA74      ; Column $11 starts the same reaction.
03:CA70   8   8   CMP #$1E
03:CA72   8   8   BNE $03:CA8A      ; All remaining columns except $1E go directly to the common flash seed.
03:CA74   8   8   LDA #$03
03:CA76   8   8   TRB $3D           ; Clear only bits 0 and 1 of the local flags.
03:CA78   8   8   LDA #$1E
03:CA7A   8   8   STA $39           ; Seed the stagger counter with 30.
03:CA7C   8   8   LDA #$0E
03:CA7E   8   8   STA $02           ; Select action $0E. Leave +$03 unchanged until recovery.
03:CA80   8   8   JSL $04D0C0       ; Call the player release helper before the pose change.
03:CA84   8   8   LDA #$0D
03:CA86   8   8   JSL $04B967       ; Select pose $0D for stagger.
03:CA8A   8   8   LDA #$3C
03:CA8C   8   8   STA $37           ; Load 60 after the current update already called $02:DF64. The hit update leaves all 60.
03:CA8E   8   8   LDA #$01
03:CA90   8   8   STA $28           ; Use row $01 without changing the saved row. Its only nonzero entry is $80 at column $04.
03:CA92   8   8   LDA #$0E
03:CA94   8   8   TRB $11           ; Clear the $0E attribute mask immediately, regardless of the shared phase.
03:CA96   8   8   RTS
```

### 03:CCEE

Select a beam substate via the three adjacent words in bank $03.

```asm
; Source    M   X   Instruction       Interpretation
03:CCEE   8   8   LDX $03           ; Index directly with the substate byte.
03:CCF0   8   8   JMP ($CCF3,X)     ; Offsets 0, 2 and 4 enter setup, timed hold and recovery respectively.
```

### 03:CCF9

Install the beam receiver after the setup marker.

```asm
; Source    M   X   Instruction       Interpretation
03:CCF9   8   8   LDA $0F
03:CCFB   8   8   BPL $03:CD15      ; Wait for the sign bit of +$0F.
03:CCFD   8   8   LDA #$B4
03:CCFF   8   8   STA $39           ; Start the 180-update hold.
03:CD01   8   8   LDA #$02
03:CD03   8   8   STA $03           ; Advance to hold substate 2.
03:CD05   8   8   JSR $CE08         ; Call beam creation. Its $03:CE2C exit restores byte registers. No caller-side result test precedes the row writes.
03:CD08   8   8   LDA #$0D
03:CD0A   8   8   STA $28           ; Switch the live receiver to $0D before this update scans weapons.
03:CD0C   8   8   STA $1F57         ; Make $0D the saved row too. A later countdown expiry will read the new value.
03:CD0F   8   8   LDA #$02
03:CD11   8   8   JSL $04B967       ; Select pose 2 after both receiver writes.
03:CD15   8   8   RTS
```

### 03:CD16

Count down the hold without touching the separate flash counter.

```asm
; Source    M   X   Instruction       Interpretation
03:CD16   8   8   DEC $39           ; Decrement the action timer.
03:CD18   8   8   BNE $03:CD15      ; Return through the previous RTS while the timer has time left.
03:CD1A   8   8   LDA #$04
03:CD1C   8   8   STA $03           ; Select recovery substate 4.
03:CD1E   8   8   LDA #$03
03:CD20   8   8   JSL $04B967       ; Select pose 3. Both receiver bytes remain unchanged.
03:CD24   8   8   RTS
```

### 03:CD25

Restore the ordinary row independently of flash expiry.

```asm
; Source    M   X   Instruction       Interpretation
03:CD25   8   8   LDA $0F
03:CD27   8   8   BPL $03:CD39      ; Wait for the recovery marker before changing the receiver.
03:CD29   8   8   LDA #$3C
03:CD2B   8   8   STA $39           ; Set the timer to 60 before entering the common wait setup.
03:CD2D   8   8   STZ $3B           ; Clear the local action flags.
03:CD2F   8   8   LDA #$13
03:CD31   8   8   STA $28           ; Replace the live receiver with $13 without consulting +$37.
03:CD33   8   8   STA $1F57         ; Replace the saved receiver with $13 on the same call.
03:CD36   8   8   JMP $CBA6         ; Tail jump into wait setup. $03:CBA8 overwrites +$39 with 30, leaving +$37 separate.
```

### 03:CD39

Return when the recovery marker has not arrived.

```asm
; Source    M   X   Instruction       Interpretation
03:CD39   8   8   RTS               ; The row remains unchanged on this wait path.
```

### 03:CBA6

Verify the outgoing beam timer and action writes at the wait target.

```asm
; Source    M   X   Instruction       Interpretation
03:CBA6   8   8   LDA #$1E
03:CBA8   8   8   STA $39           ; Replace the temporary 60 with 30.
03:CBAA   8   8   LDA #$00
03:CBAC   8   8   JSL $04B967       ; Select pose zero.
03:CBB0   8   8   LDA #$03
03:CBB2   8   8   STA $26           ; Select contact damage 3.
03:CBB4   8   8   LDA #$02
03:CBB6   8   8   STA $02           ; Select waiting action 2.
03:CBB8   8   8   STZ $03           ; Reset the substate without resetting the flash counter.
03:CBBA   8   8   RTS
```

### 03:CD3A

Reload the flash timer on the last stagger call.

```asm
; Source    M   X   Instruction       Interpretation
03:CD3A   8   8   DEC $39           ; Decrement +$39 after the common flash helper already decremented +$37.
03:CD3C   8   8   BNE $03:CD53      ; A nonzero remainder enters the movement test without changing the flash count.
03:CD3E   8   8   LDA #$1E
03:CD40   8   8   STA $39           ; Seed the next action timer with 30.
03:CD42   8   8   LDA #$5A
03:CD44   8   8   STA $37           ; Replace the remaining flash count with 90. This store neither adds to the old count nor rewrites the row.
03:CD46   8   8   LDA #$02
03:CD48   8   8   STA $02           ; Select action 2.
03:CD4A   8   8   STZ $03           ; Clear the previous substate only at recovery.
03:CD4C   8   8   LDA #$00
03:CD4E   8   8   JSL $04B967       ; Select pose zero and return to the post-action scan.
03:CD52   8   8   RTS
```

### 03:CD53

Test the decremented stagger timer before a signed movement step.

```asm
; Source    M   X   Instruction       Interpretation
03:CD53   8   8   LDA $39
03:CD55   8   8   AND #$07          ; The nonzero multiples of eight reached from 30 are 24, 16 and 8.
03:CD57   8   8   BNE $03:CD79      ; Skip displacement on other counts.
03:CD59   8   8   LDA $11
03:CD5B   8   8   BIT #$40          ; Test facing bit 6, outside the $0E flash mask.
03:CD5D   8   8   REP #$20
03:CD5F  16   8   BEQ $03:CD6B      ; REP widened A without changing the prior zero flag. Branch for a clear facing bit.
03:CD61  16   8   LDA $05
03:CD63  16   8   SEC
03:CD64  16   8   SBC #$0004
03:CD67  16   8   STA $05           ; Subtract four from the integer X coordinate when bit 6 was set.
03:CD69  16   8   BRA $03:CD73      ; Join the terrain probe with A still wide.
```

### 03:CD6B

Apply the opposite displacement and restore byte A before the terrain probe.

```asm
; Source    M   X   Instruction       Interpretation
03:CD6B  16   8   LDA $05
03:CD6D  16   8   CLC
03:CD6E  16   8   ADC #$0004
03:CD71  16   8   STA $05           ; Add four to integer X for a clear facing bit.
03:CD73  16   8   SEP #$20          ; Restore byte A for both movement branches.
03:CD75   8   8   JSL $04C0F7       ; Probe the terrain after the four-unit displacement.
03:CD79   8   8   RTS               ; Also reached directly when the countdown was not a multiple of eight.
```

## Sources

- `docs/bosses/encounters/X3-BlizzardBuffalo.md`
- `docs/bosses/review/X3-BlizzardBuffalo-details.md`
- `docs/parity/x3-buster-damage-source.json`
- `XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs`

## Open questions

- Timing counts calls through the fight path. Pauses, lag, skipped actor updates, overrides, PPU output and visible blink cadence were not measured.
- The saved byte is ORed in full. Only the $0E mask is explicitly cleared. This trace does not assign every sprite attribute bit or prove a particular rendered color.
- The shared scan and ordinary HP arithmetic are followed at their interface here. The data bank for the receiver table is assumed to map bank $06 or its $86 mirror as in the existing X3 study. The global bank setup and other special response handlers are outside this note.
- The 30 and 90 update rules are specific to Blizzard Buffalo. No universal boss invulnerability period or whole-scene parity follows from this review.
