# X1 — Sky Claw blast scheduling and the previous visibility flag

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Sky Claw $49 requests a regular-pool $4A blast before entering a fixed wait. The ascending pass can initialize a later slot in the same scan. An earlier slot waits for another scan and a failed allocation still leaves the body on the four-update countdown. The blast script offers fourteen contact calls before the harmless flags. On a clean slot, the first call returns before any overlap test because +$0E is zero and initialization never sets that byte. If the blast then stays inside the draw bounds, the prior visibility gate can pass on active visits 2 through 14, at most thirteen checks before the harmless phase. This distinguishes a call to the contact service from an eligible player hit.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$00 | 1 | Occupancy. The ordinary scan reads this byte. Allocation requires both this byte and the primary state to be zero. The child starts at one. | `80:D508`, `80:D525`, `82:8326`, `84:A44B`, `82:839A` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$01 | 1 | Primary byte offset. The body uses zero, two and four. The blast treats any nonzero value as active after common initialization writes two. | `87:C387`, `87:C3EC`, `87:C595`, `87:C70A`, `82:827F` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$02 | 1 | Secondary body offset. Four selects carry. At destruction a nonzero value bypasses the ordinary shared explosion. | `87:C3D5`, `87:C3EE`, `87:C597`, `87:C5D9` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$03 | 1 | Carry table byte offset. Zero initializes, two lifts, four carries, six waits after blast allocation and eight attempts recovery. | `87:C4D1`, `87:C4E2`, `87:C507`, `87:C54F`, `87:C568`, `87:C5A9` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$05 | 2 | Integer world X. The child creation store excludes the preceding fractional byte. | `80:D548`, `84:A455`, `84:A457`, `82:80B7` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$08 | 2 | Integer world Y. The preceding fraction is not copied by this creator. | `80:D54C`, `84:A45A`, `84:A45C`, `82:80C6` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$0A | 1 | Regular actor ID $49 for the parent or $4A for the blast. Dispatch doubles the ID directly. The common initializer subtracts one before indexing a separate directory. | `80:D556`, `84:A450`, `82:8285`, `82:8287` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$0B | 1 | Body placement bit 7 selects emergence and an eight-visit lift. Bit zero selects negative carry velocity when set. | `87:C3BC`, `87:C4E6`, `87:C50E`, `87:C510`, `87:C6FE` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$0E | 1 | Prior visibility signal. A successful camera test sets $81 before queue admission. Ordinary dispatch removes bit 7. The receiver requires a remaining nonzero byte. | `80:D554`, `84:9B09`, `84:9B0B`, `82:80D6`, `82:80DD`, `82:839E` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$0F | 1 | Script flags. Bit 7 retires immediately. Bit zero permits calling the common receiver on a nonterminal visit. | `87:C747`, `87:C749`, `87:C74F`, `87:C750`, `82:839E` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$12 | 1 | Byte offset into the draw queue dispatch. Actor $4A uses zero. | `87:C725`, `82:80E1`, `82:80E7` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$20 | 2 | Current contact or weapon box pointer. The blast uses $D2F5 in DBR $86, a zero offset and half extents 20 by 20. | `87:C3DC`, `87:C3E0`, `87:C3F6`, `87:C3FA`, `87:C744` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$26 | 1 | Body contact value changes from two to zero during capture. The escape branch writes two even when a side check then overrides escape. The child uses three. | `87:C3A8`, `87:C4F6`, `87:C570`, `87:C729` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$27 | 1 | Health gate tested before prior visibility. The blast installs a value of three. | `87:C3AC`, `87:C72B`, `84:9B05` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$33 | 1 | Scheduled body visit countdown. The carry clock starts at 60. The blast path replaces it with four and escape with 30. | `87:C51C`, `87:C549`, `87:C553`, `87:C56C`, `87:C588` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$36 | 1 | Escape progress counts down from 15 once per nonempty logical press word. | `87:C520`, `87:C562` |
| Shared low WRAM | $1F15 | 1 | Zero selects the ordinary regular-enemy scan. Nonzero selects a path that skips full controller execution for a new positive occupancy byte. | `80:D267`, `80:D26A`, `80:D26C`, `80:D271` |
| Shared low WRAM | $0BE2 | 2 | Two newly pressed input bytes are combined before decrementing the escape counter. | `87:C55A`, `87:C55D` |
| Shared low WRAM | $0BD3 | 1 | Bits zero and one are tested after the input branch. Either causes a blast request even if the same input selected recovery. | `87:C578`, `87:C57B`, `87:C57D` |
| Shared low WRAM | $0C26 | 1 | Bit zero is cleared on release after the delay or escape recovery. | `87:C58E`, `87:C5A2`, `87:C5EB` |
| Shared low WRAM | $00E8 | 1 | Queue-zero count, compared to 32 after setting visibility. | `82:810B`, `82:8110`, `82:811C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F985` | `34 FB` | `80` | `80:FB34` | `80:D55A` | ID $49 multiplied by two selects the body veneer. |
| `80:F987` | `39 FB` | `80` | `80:FB39` | `80:D55A` | ID $4A multiplied by two selects the blast veneer. |
| `87:C38C` | `92 C3` | `87` | `87:C392` | `87:C389` | Body entry for primary offset zero. |
| `87:C38E` | `C5 C3` | `87` | `87:C3C5` | `87:C389` | Active body at primary offset two. |
| `87:C390` | `D9 C5` | `87` | `87:C5D9` | `87:C389` | Body destruction at primary offset four. |
| `87:C408` | `D1 C4` | `87` | `87:C4D1` | `87:C3D7` | Carry is offset four in the four-word secondary table. |
| `87:C4D6` | `E0 C4` | `87` | `87:C4E0` | `87:C4D3` | Carry initialization at offset zero. |
| `87:C4D8` | `01 C5` | `87` | `87:C501` | `87:C4D3` | Lift update at offset two. |
| `87:C4DA` | `33 C5` | `87` | `87:C533` | `87:C4D3` | Travel, timeout and escape checks at offset four. |
| `87:C4DC` | `88 C5` | `87` | `87:C588` | `87:C4D3` | Wait after blast request at offset six. |
| `87:C4DE` | `9C C5` | `87` | `87:C59C` | `87:C4D3` | Recovery at offset eight. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Selector zero chooses the 32-entry queue. The visibility byte has already been set. |
| `80:FB35` | `87 C3 87` | encoded | `87:C387` | `80:FB34` | Body long call. |
| `80:FB3A` | `0A C7 87` | encoded | `87:C70A` | `80:FB39` | Blast long call. |
| `87:C556` | `45 A4 84` | encoded | `84:A445` | `87:C555` | One allocation request for timeout or either side flag. |
| `84:A446` | `21 83 82` | encoded | `82:8321` | `84:A445` | Find a free regular slot. |
| `87:C70F` | `7D 82 82` | encoded | `82:827D` | `87:C70E` | Initialize the child without setting its visibility byte. |
| `87:C730` | `07 8F 84` | encoded | `84:8F07` | `87:C72F` | Install the initial script flags. |
| `87:C74C` | `98 83 82` | encoded | `82:8398` | `87:C74B` | Retirement clears the prior visibility signal. |
| `87:C753` | `03 9B 84` | encoded | `84:9B03` | `87:C752` | Contact gate including previous visibility. |
| `87:C757` | `EA 8E 84` | encoded | `84:8EEA` | `87:C756` | Advance after the receiver returns. |
| `87:C75B` | `B4 80 82` | encoded | `82:80B4` | `87:C75A` | Test the current camera position last. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D267

Choose the regular enemy scan. The preceding object scans restore byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; Read the shared scan selector.
80:D26A   8   8   BEQ $80:D271      ; Zero selects the ordinary pass.
80:D26C   8   8   JSR $D51D         ; A nonzero value selects the sign-filtered pass.
80:D26F   8   8   BRA $80:D274      ; Skip the ordinary pass after the filtered pass.
```

### 80:D271

Ordinary pass entry.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Run the ascending enemy scan, including newly occupied positive slots.
```

### 80:D500

Ordinary regular-enemy pass. The scan reads live occupancy on each iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20          ; Widen A to address the first regular slot.
80:D502  16   8   LDA #$0E68        ; Begin with slot zero at $0E68.
80:D505  16   8   TCD               ; Install each slot base as the direct page.
80:D506  16   8   SEP #$30          ; Normalize A and indexes before testing occupancy.
80:D508   8   8   LDA $00           ; Read the current flag, including any allocation made earlier in this pass.
80:D50A   8   8   BEQ $80:D50F      ; Empty records skip dispatch.
80:D50C   8   8   JSR $D546         ; Save the prior position and dispatch through the enemy directory. An initializing blast returns word A.
```

### 80:D50F

Continue after blast initialization. REP makes the stride independent of the A width on all other returns.

```asm
; Source    M   X   Instruction       Interpretation
80:D50F  16   8   REP #$21          ; Ensure word A and clear carry. X width can vary on other paths and does not enter the stride calculation.
80:D511  16   8   TDC               ; Recover the current base from D, independent of the slot allocated by a child request.
80:D512  16   8   ADC #$0040        ; Advance by 64 bytes.
80:D515  16   8   CMP #$1228        ; The exclusive end is $1228, giving fifteen records.
80:D518  16   8   BCC $80:D505      ; Only later slots can be visited again in this pass after a child allocation.
80:D51A  16   8   SEP #$30          ; Leave both widths at eight bits.
80:D51C   8   8   RTS
```

### 80:D51D

Alternate scan filters by the sign of occupancy.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68        ; Start with the same regular pool.
80:D522  16   8   TCD               ; Install the current record as D.
80:D523  16   8   SEP #$30          ; Restore both byte widths on each visit.
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538      ; Skip empty records.
80:D529   8   8   BPL $80:D530      ; Positive occupancy, including a new $01 blast, bypasses normal controller dispatch.
80:D52B   8   8   JSR $D550         ; Only negative occupancy enters the common dispatch here, omitting the ordinary position snapshot.
80:D52E   8   8   BRA $80:D538      ; Continue with the common stride.
```

### 80:D530

A positive record in the filtered scan can receive only a separate visibility service.

```asm
; Source    M   X   Instruction       Interpretation
80:D530   8   8   LDA $0E           ; Inspect the sign of the existing visibility byte.
80:D532   8   8   BPL $80:D538      ; Nonnegative skips this service too.
80:D534   8   8   JSL $82808F       ; Use the wider visibility service without running the blast controller.
80:D538   8   8   REP #$21          ; Re-establish word A with carry clear before advancing.
80:D53A  16   8   TDC
80:D53B  16   8   ADC #$0040        ; Use the same 64-byte stride.
80:D53E  16   8   CMP #$1228
80:D541  16   8   BCC $80:D522      ; Continue until the exclusive end at $1228.
80:D543  16   8   SEP #$30          ; Restore byte widths for the caller.
80:D545   8   8   RTS
```

### 80:D546

Snapshot the integer coordinates on an ordinary pass, then clear only bit 7 of the visibility byte.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save prior X as a word.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save prior Y as a word.
80:D550  16   8   SEP #$20          ; Use byte A for the shared dispatch path.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; TRB with $80 maps $81 to $01 and leaves a clean zero at zero. The receiver later checks the entire residual byte.
80:D556   8   8   LDA $0A           ; Read the regular actor ID.
80:D558   8   8   ASL A             ; Double the byte to obtain a word-table offset.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Program bank $80 supplies the veneer addresses. The veneer RTS returns to the scanner.
```

### 80:FB34

Regular actor $49 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FB34   8   8   JSL $87C387       ; Call the body controller in bank $87.
80:FB38   8   8   RTS               ; Return to the regular scan. RTS is independent of the body return widths.
```

### 80:FB39

Regular actor $4A veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FB39   8   8   JSL $87C70A       ; Dispatch a blast after the scanner has cleared bit 7 of +$0E.
```

### 80:FB3D

Return from the blast initializer shown below.

```asm
; Source    M   X   Instruction       Interpretation
80:FB3D  16   8   RTS               ; The initializer leaves word A. Later paths can return different widths, which do not affect this RTS.
```

### 87:C387

Body primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:C387   8   8   LDX $01           ; The primary selector is an even byte offset.
87:C389   8   8   JMP ($C38C,X)     ; Program bank $87 contains three pointer words for entry, active processing and destruction.
```

### 87:C392

Admission is separate from the regular pool capacity used by the blast.

```asm
; Source    M   X   Instruction       Interpretation
87:C392   8   8   JSL $84A1D0       ; Count matching reserved records other than the current one. The helper returns Y as twice the number of others.
87:C396   8   8   CPY #$04          ; Four bytes represent two other matching IDs.
87:C398   8   8   BCC $87:C39E      ; Admit the body only below that threshold.
87:C39A   8   8   JML $87C6FE       ; Reject through the placement-dependent release path.
```

### 87:C39E

Initialize an admitted body.

```asm
; Source    M   X   Instruction       Interpretation
87:C39E   8   8   JSL $82827D       ; Common initialization installs primary offset two and zeroes motion.
87:C3A2   8   8   LDA #$02
87:C3A4   8   8   STA $12           ; Set the body draw selector to two.
87:C3A6   8   8   LDA #$02
87:C3A8   8   8   STA $26           ; Set the contact damage byte to two.
87:C3AA   8   8   LDA #$02
87:C3AC   8   8   STA $27           ; Set the initial health byte to two.
87:C3AE   8   8   LDA #$03
87:C3B0   8   8   STA $28           ; Select resistance row three.
87:C3B2   8   8   STZ $2F           ; Clear body scratch.
87:C3B4   8   8   LDA $05
87:C3B6   8   8   STA $37           ; Save the low byte of integer X as the patrol anchor.
87:C3B8   8   8   LDA $06
87:C3BA   8   8   STA $38           ; Complete the anchor with the high byte.
87:C3BC   8   8   LDA $0B
87:C3BE   8   8   BPL $87:C3C4      ; Nonnegative placement takes the ordinary route.
87:C3C0   8   8   LDA #$06
87:C3C2   8   8   STA $02           ; Bit 7 selects emergence at secondary offset six.
87:C3C4   8   8   RTL
```

### 87:C3C5

Active body range check.

```asm
; Source    M   X   Instruction       Interpretation
87:C3C5   8   8   JSL $82806E       ; Check the wider camera retirement bounds before moving or requesting a blast.
87:C3C9   8   8   BCC $87:C3CF      ; Clear carry allows normal processing.
87:C3CB   8   8   JML $87C6FE       ; Outside bodies use the placement-dependent release.
```

### 87:C3CF

Run body phase before weapon and contact services.

```asm
; Source    M   X   Instruction       Interpretation
87:C3CF   8   8   LDA $7F8378
87:C3D3   8   8   STA $11           ; Refresh the body attributes.
87:C3D5   8   8   LDX $02           ; Read the secondary offset.
87:C3D7   8   8   JSR ($C404,X)     ; Four program-bank words select patrol, dive, carry and emergence. The reviewed carry paths return in byte mode.
87:C3DA   8   8   LDA #$F1
87:C3DC   8   8   STA $20           ; Start the weapon box pointer at $D2F1.
87:C3DE   8   8   LDA #$D2
87:C3E0   8   8   STA $21           ; Complete the box address.
87:C3E2   8   8   JSL $849B43       ; Check weapon reception after the phase logic, even on the dispatch that requested the blast.
87:C3E6   8   8   BEQ $87:C3F4      ; No result skips the flash and death changes.
87:C3E8   8   8   BPL $87:C3F0      ; A nonnegative result takes only the attribute adjustment.
87:C3EA   8   8   LDA #$04
87:C3EC   8   8   STA $01           ; A negative result selects primary destruction.
87:C3EE   8   8   STZ $02           ; Reset the secondary byte to zero for the ordinary destruction branch.
87:C3F0   8   8   LDA #$0E
87:C3F2   8   8   TRB $11           ; Clear the three attribute bits selected by $0E.
87:C3F4   8   8   LDA #$E8
87:C3F6   8   8   STA $20           ; Switch to the normal contact box low byte.
87:C3F8   8   8   LDA #$D2
87:C3FA   8   8   STA $21           ; Complete the $D2E8 pointer.
87:C3FC   8   8   JSL $849B03       ; Process body contact after weapon reception.
87:C400   8   8   JML $8280B4       ; Only then update visibility for a following pass.
```

### 87:C4D1

Carry subphase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:C4D1   8   8   LDX $03           ; Use an even byte offset at +$03.
87:C4D3   8   8   JMP ($C4D6,X)     ; Five words cover setup, lift, horizontal movement, blast delay and escape recovery.
```

### 87:C4E0

Set the pre-carry lift.

```asm
; Source    M   X   Instruction       Interpretation
87:C4E0   8   8   LDA #$02
87:C4E2   8   8   STA $03           ; Enter lift subphase two.
87:C4E4   8   8   LDA #$01
87:C4E6   8   8   LDX $0B
87:C4E8   8   8   BPL $87:C4EC      ; Keep one lift update for a nonnegative placement.
87:C4EA   8   8   LDA #$08          ; An emergence placement uses eight.
87:C4EC   8   8   STA $33           ; Store the lift duration.
87:C4EE   8   8   LDA #$00
87:C4F0   8   8   STA $1C           ; Clear the low vertical speed byte.
87:C4F2   8   8   LDA #$02
87:C4F4   8   8   STA $1D           ; Set the upward speed to $0200 in signed 8.8 units.
87:C4F6   8   8   STZ $26           ; Suspend body contact damage.
87:C4F8   8   8   LDA #$02
87:C4FA   8   8   JSL $848F07       ; Select the carry animation.
87:C4FE   8   8   JMP $C6B1         ; Place the held player without lifting yet.
```

### 87:C501

Initialize the horizontal phase on the final lift visit.

```asm
; Source    M   X   Instruction       Interpretation
87:C501   8   8   DEC $33
87:C503   8   8   BNE $87:C528      ; While the lift clock remains nonzero, skip horizontal initialization.
87:C505   8   8   LDA #$04
87:C507   8   8   STA $03           ; Select movement subphase four.
87:C509   8   8   REP #$31          ; Widen A and both indexes and clear carry.
87:C50B  16  16   LDX #$0180        ; Start with +384 subpixels per update.
87:C50E  16  16   LDA $0B
87:C510  16  16   LSR A             ; Shift the placement word. Only bit zero of its low byte affects the branch.
87:C511  16  16   BCC $87:C516      ; A clear placement bit retains rightward motion.
87:C513  16  16   LDX #$FE80        ; Otherwise select -384 subpixels per update.
87:C516  16  16   STX $1A           ; Store horizontal velocity.
87:C518  16  16   SEP #$30          ; Restore byte widths.
87:C51A   8   8   LDA #$3C
87:C51C   8   8   STA $33           ; Allow 60 countdown visits.
87:C51E   8   8   LDA #$0F
87:C520   8   8   STA $36           ; Require 15 updates with a new input edge.
87:C522   8   8   LDA #$08
87:C524   8   8   STA $34           ; Start the flash countdown at eight.
87:C526   8   8   STA $35           ; Initialize its reload period to eight too.
87:C528   8   8   JSL $82825D       ; Lift even on the transition visit.
87:C52C   8   8   JSL $848EEA       ; Advance the body script.
87:C530   8   8   JMP $C6B1         ; Update the held player after moving.
```

### 87:C533

The timeout test has priority over the input-edge and wall checks.

```asm
; Source    M   X   Instruction       Interpretation
87:C533   8   8   DEC $34
87:C535   8   8   BNE $87:C549      ; Skip flash work while the countdown is nonzero.
87:C537   8   8   LDA #$0E
87:C539   8   8   TRB $11           ; Clear the three color-selection bits.
87:C53B   8   8   LDA $35
87:C53D   8   8   STA $34           ; Reload from the old period before shortening it.
87:C53F   8   8   DEC $35           ; Decrease the next period.
87:C541   8   8   LDA $35
87:C543   8   8   CMP #$01
87:C545   8   8   BNE $87:C549      ; Only a result of one needs correction.
87:C547   8   8   INC $35           ; Keep a minimum of two.
87:C549   8   8   DEC $33           ; Decrement travel time before reading any player input.
87:C54B   8   8   BNE $87:C55A      ; Positive time reaches the input and side checks. Zero goes directly to the blast request.
87:C54D   8   8   LDA #$06
87:C54F   8   8   STA $03           ; Set subphase six before allocation. The side-contact branch rejoins here too.
87:C551   8   8   LDA #$04
87:C553   8   8   STA $33           ; Set a four-visit countdown regardless of available regular slots.
87:C555   8   8   JSL $84A445       ; Ask for one $4A child. There is no result test, retry or saved child reference here.
87:C559   8   8   RTS               ; Return to the body receiver checks independently of allocation success.
```

### 87:C55A

Check new input before a final side collision decision.

```asm
; Source    M   X   Instruction       Interpretation
87:C55A   8   8   LDA $0BE2
87:C55D   8   8   ORA $0BE3         ; Combine the two newly pressed logical input bytes.
87:C560   8   8   BEQ $87:C578      ; A zero word leaves the escape counter intact.
87:C562   8   8   DEC $36           ; Any nonzero word consumes exactly one count.
87:C564   8   8   BNE $87:C578      ; If presses remain, still test the sides.
87:C566   8   8   LDA #$08
87:C568   8   8   STA $03           ; The last required edge provisionally selects escape recovery.
87:C56A   8   8   LDA #$1E
87:C56C   8   8   STA $33           ; Install 30 visits of recovery.
87:C56E   8   8   LDA #$02
87:C570   8   8   STA $26           ; Restore body contact damage to two before testing the wall.
87:C572   8   8   LDA #$01
87:C574   8   8   JSL $848F07       ; Select the recovery animation.
87:C578   8   8   LDA $0BD3
87:C57B   8   8   BIT #$03          ; Test the two low side bits.
87:C57D   8   8   BNE $87:C54D      ; Either side overrides even a newly selected escape. The blast path overwrites state and wait but leaves the just-restored contact byte intact.
87:C57F   8   8   JSR $C5FF         ; With neither side set, move and animate even on the edge that selected recovery.
87:C582   8   8   JSR $C6DD         ; Apply the anchor reversal test.
87:C585   8   8   JMP $C6B1         ; Finish this visit by positioning the player.
```

### 87:C588

Four-visit blast delay. The child is never polled.

```asm
; Source    M   X   Instruction       Interpretation
87:C588   8   8   DEC $33           ; Decrement once per scheduled parent visit.
87:C58A   8   8   BNE $87:C599      ; A positive result skips the release writes.
87:C58C   8   8   LDA #$01
87:C58E   8   8   TRB $0C26         ; Clear bit zero of the shared capture byte.
87:C591   8   8   TRB $37           ; Clear bit zero of the local anchor byte.
87:C593   8   8   LDA #$04
87:C595   8   8   STA $01           ; Select destruction on the next body dispatch.
87:C597   8   8   STA $02           ; Retain a nonzero secondary value to suppress the ordinary explosion, subject to later weapon reception.
87:C599   8   8   JMP $C6B1         ; Even the release visit reaches the held-position helper after clearing the two bits.
```

### 87:C59C

Escape recovery avoids a blast if no wall overrode the transition.

```asm
; Source    M   X   Instruction       Interpretation
87:C59C   8   8   DEC $33
87:C59E   8   8   BNE $87:C5AB      ; Continue animating until the recovery timer expires.
87:C5A0   8   8   LDA #$01
87:C5A2   8   8   TRB $0C26         ; Release the shared capture bit.
87:C5A5   8   8   TRB $37           ; Clear the anchor marker.
87:C5A7   8   8   STZ $02           ; Return to patrol.
87:C5A9   8   8   STZ $03           ; Reset its subphase.
87:C5AB   8   8   JSL $848EEA       ; Advance the animation on the last recovery visit too.
87:C5AF   8   8   RTS
```

### 87:C5D9

Destruction distinguishes a weapon kill from the delayed self-destruct path.

```asm
; Source    M   X   Instruction       Interpretation
87:C5D9   8   8   LDX $02
87:C5DB   8   8   BNE $87:C5E1      ; Any nonzero secondary value skips the ordinary shared explosion.
87:C5DD   8   8   JSL $84A4AB       ; Request the shared explosion on the zero branch only.
87:C5E1   8   8   JSR $C646         ; Attempt the two halves and six chips through the separate small-effect allocator.
87:C5E4   8   8   LDA $37
87:C5E6   8   8   LSR A             ; Test the low bit of the anchor.
87:C5E7   8   8   BCC $87:C5EE      ; A clear bit skips capture release.
87:C5E9   8   8   LDA #$01
87:C5EB   8   8   TRB $0C26         ; Otherwise clear bit zero of the shared capture byte.
87:C5EE   8   8   JML $87C6FE       ; Use the placement-dependent release.
```

### 87:C6FE

Release a body with placement bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
87:C6FE   8   8   LDA $0B
87:C700   8   8   BPL $87:C706      ; A nonnegative parameter selects the linked release instead.
87:C702   8   8   JML $828398       ; Retire without clearing the linked placement byte.
```

### 87:C706

Release other body placements.

```asm
; Source    M   X   Instruction       Interpretation
87:C706   8   8   JML $828387       ; Clear the optional placement link through the shared helper.
```

### 84:A445

Create the hostile child without a parent pointer.

```asm
; Source    M   X   Instruction       Interpretation
84:A445   8   8   JSL $828321       ; The allocator returns byte A, word X and a zero flag indicating success.
84:A449   8   8   BNE $84:A45F      ; On failure skip all writes and restore both byte widths.
84:A44B   8   8   INC $0000,X       ; Increment a zero occupancy byte to one. Its primary state byte remains zero.
84:A44E   8   8   LDA #$4A
84:A450   8   8   STA $000A,X       ; Publish actor ID $4A in the regular slot.
84:A453   8   8   REP #$20          ; Switch to word copies for integer coordinates.
84:A455  16   8   LDA $05
84:A457  16   8   STA $0005,X       ; Copy integer X, leaving child fraction +$04 untouched.
84:A45A  16   8   LDA $08
84:A45C  16   8   STA $0008,X       ; Copy integer Y, leaving child fraction +$07 untouched. No parent link or visibility byte is written.
84:A45F  16   8   SEP #$30          ; Return in byte mode on both outcomes.
84:A461   8   8   RTL
```

### 82:8321

First free regular slot. Earlier slots are eligible even when the scanner has already passed them.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Widen all registers for the free-header scan.
82:8323  16  16   LDX #$0E68        ; Start with slot zero.
82:8326  16  16   LDA $0000,X       ; Require the entire first word to be zero, including primary state.
82:8329  16  16   BEQ $82:833B      ; Take the success exit with X still addressing the vacant slot.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Step by 64 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Try every record below $1228.
82:8336  16  16   SEP #$20          ; Narrow A on failure, leaving word X.
82:8338   8  16   LDA #$01          ; Return one with Z clear when the pool is full.
82:833A   8  16   RTL
```

### 82:833B

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set both M and Z. The allocator has not initialized the remaining slot bytes.
82:833D   8  16   RTL
```

### 87:C70A

Initialize the hostile blast. The entire path returns without the usual visibility tail call.

```asm
; Source    M   X   Instruction       Interpretation
87:C70A   8   8   LDX $01
87:C70C   8   8   BNE $87:C747      ; A nonzero primary state takes the active path instead.
87:C70E   8   8   JSL $82827D       ; Common initialization sets the primary state and clears motion. It does not write +$0E.
87:C712   8   8   LDA $0BB9
87:C715   8   8   AND #$30          ; Keep bits 4 and 5 of the player attribute byte.
87:C717   8   8   STA $0000         ; Store that pair in absolute scratch.
87:C71A   8   8   LDA $11
87:C71C   8   8   AND #$01          ; Keep only bit zero of the initial blast attribute.
87:C71E   8   8   ORA $0000
87:C721   8   8   ORA #$04
87:C723   8   8   STA $11           ; Combine it with the saved bits and bit two.
87:C725   8   8   STZ $12           ; Choose draw queue zero.
87:C727   8   8   LDA #$03
87:C729   8   8   STA $26           ; Set contact damage to three.
87:C72B   8   8   STA $27           ; Set the health byte to three as well.
87:C72D   8   8   LDA #$00
87:C72F   8   8   JSL $848F07       ; Select program zero. The absolute scratch store at $84:8F0B addresses $000E, not the slot-relative visibility byte. The program loader writes flags at +$0F.
87:C733   8   8   JSL $82806E       ; Check the broader camera bounds only to decide whether to request the shared effect.
87:C737   8   8   BCS $87:C73F      ; An outside result skips the request but does not retire the child.
87:C739   8   8   LDA #$23
87:C73B   8   8   JSL $8088A2       ; The request service saves and restores processor status. It does not prime the visibility byte.
87:C73F   8   8   REP #$20          ; Widen A to install the contact box address.
87:C741  16   8   LDA #$D2F5
87:C744  16   8   STA $20           ; Set the pointer to $D2F5, centered with 20-pixel half extents.
87:C746  16   8   RTL               ; Return to the veneer in word A mode without invoking $82:80B4.
```

### 87:C747

Start an active blast visit with the current flags.

```asm
; Source    M   X   Instruction       Interpretation
87:C747   8   8   LDA $0F           ; Fetch the flags before advancing the program.
87:C749   8   8   BPL $87:C74F      ; A clear sign bit allows the contact gate.
87:C74B   8   8   JML $828398       ; An end flag retires the slot before contact, advancement or drawing.
```

### 87:C74F

The contact attempt precedes the visibility update.

```asm
; Source    M   X   Instruction       Interpretation
87:C74F   8   8   LSR A             ; Move flag bit zero into carry.
87:C750   8   8   BCC $87:C756      ; Clear skips the receiver for this visit.
87:C752   8   8   JSL $849B03       ; The first four flagged durations sum to 14 attempts. The shared receiver can still reject a call before checking geometry.
87:C756   8   8   JSL $848EEA       ; Advance the script after the attempt, including on the final flagged visit.
87:C75A   8   8   JML $8280B4       ; Only now run the camera test that can set the visibility byte for the next scan.
```

### 82:827D

Common actor initialization leaves both the prior visibility byte and the position fractions untouched.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Install primary state two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Default the resistance row to three.
82:8285   8   8   LDA $0A           ; Convert the one-based ID to a zero-based two-byte record offset.
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; With DBR $86 the ID $4A pair begins at $86:A676.
82:828D   8   8   STA $16           ; Save program group $25 for the blast.
82:828F   8   8   LDA $A5E5,X       ; The second byte selects the shared resource index.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X     ; Read the first indexed resource byte.
82:8297   8   8   STA $18           ; Save it in the slot.
82:8299   8   8   LDA $7F8300,X     ; Fetch the paired attribute byte.
82:829D   8   8   STA $11           ; Write the initial attribute.
82:829F   8   8   STZ $30           ; Clear the local timer.
82:82A1   8   8   REP #$20          ; Use word A to clear three motion fields.
82:82A3  16   8   STZ $1A           ; Zero horizontal speed.
82:82A5  16   8   STZ $1C           ; Zero vertical speed.
82:82A7  16   8   STZ $1E           ; Zero the paired motion bytes.
82:82A9  16   8   SEP #$20          ; Restore byte A.
82:82AB   8   8   RTL
```

### 84:9B03

Shared receiver on the active blast path. A clean visibility byte rejects before the player hitbox is considered.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10          ; Use word indexes for possible target pointers.
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Zero health leaves through the shared no-result exit. A new blast has three.
84:9B09   8  16   LDA $0E           ; Read the residual visibility byte after the scanner cleared bit 7.
84:9B0B   8  16   BEQ $84:9B3E      ; A zero value goes straight to the no-result return. No geometry service runs.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; A nonzero global gate also prevents contact.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; A nonzero player-state byte redirects to the alternate target checks.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28      ; The second player-state byte can make the same redirection.
84:9B1C   8  16   LDX #$0BA8        ; Only after the earlier checks choose the player record at $0BA8.
84:9B1F   8  16   JSL $849C0E       ; Test overlap using the installed box.
84:9B23   8  16   BCC $84:9B3E      ; A miss returns zero.
84:9B25   8  16   JMP $9D07         ; A hit transfers to the player response. Contact eligibility alone does not establish damage taken.
```

### 84:9B3E

No result on the clean-slot path.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10          ; Restore byte indexes.
84:9B40   8   8   LDA #$00          ; Return zero to the blast, which still advances and checks visibility.
84:9B42   8   8   RTL
```

### 82:80B4

Test camera bounds after the active blast contact call.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20          ; Use word arithmetic for integer X and Y offsets.
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract camera left.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; Bias by 32 pixels for an unsigned comparison.
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject horizontal offsets outside -32 through 287.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Subtract camera top.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; Bias by 16 pixels.
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept vertical offsets -16 through 239 when X also passed.
82:80D4  16   8   SEP #$20          ; Use a byte store on failure.
82:80D6   8   8   STZ $0E           ; Clear the entire visibility byte, delaying future contact after reentry.
82:80D8   8   8   RTL
```

### 82:80D9

An in-range record gets its visibility flag before draw queue admission.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Store $81. The next ordinary dispatch clears the upper bit and leaves one for the receiver.
82:80DF   8   8   SEP #$30          ; Both register groups are now byte-sized.
82:80E1   8   8   LDX $12           ; A blast sets its draw selector to zero.
82:80E3   8   8   BPL $82:80E7      ; Nonnegative offsets use the selector directly.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Use the bank $82 word at $80EA for selector zero.
```

### 82:810B

Queue zero can reject a full list without undoing the visibility flag.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8         ; Read the queue count.
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; At 32 entries or more return without storing an address. The $81 flag is already set.
82:8112   8   8   ASL A             ; Double the slot count for word entries.
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC               ; Transfer the current direct-page base into word A.
82:8117  16   8   STA $0960,X       ; Store the address of this actor record.
82:811A  16   8   SEP #$20          ; Use byte A for the count.
82:811C   8   8   INC $00E8         ; Increment the queue count.
82:811F   8   8   RTL
```

### 82:8398

Regular release as entered from the blast end flag.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Select word A for the three clears.
82:839A  16   8   STZ $00           ; Clear occupancy and primary state.
82:839C  16   8   STZ $02           ; Clear secondary state and subphase.
82:839E  16   8   STZ $0E           ; Clear +$0E and +$0F together. A slot recycled through this path supplies a concrete clean-visibility case.
82:83A0  16   8   SEP #$20          ; Restore byte A before returning.
82:83A2   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X1-SkyClaw.md`
- `docs/enemies/native/sky-claw-controller.md`
- `docs/enemies/native/sky-claw-controller-source.json`
- `docs/enemies/native/review/X1-Amenhopper.md`
- `XSharpShared/Engine/Enemies/X1/X1SkyClawControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SkyClaw.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SkyClawBlast.cs`
- `XSharp.Tests/X1SkyClawReviewTests.cs`
- `XSharp.Tests/X1SkyClawControlTests.cs`

## Open questions

- The managed SkyClawBlast.OnPreThink exposes three damage points on all fourteen flagged visits after initialization. SkyClawBlastChecksContactBeforeAnimationAdvances expects damage on visit 1. The ROM contact gate suggests a different result for a clean +$0E. No emulator or managed test was run and no live timing or actual HP loss is asserted.
- The first-visit finding assumes a clean slot, the ordinary scan, no other writer of its visibility byte and a surviving child. The allocator checks only the first word. A stale low bit of +$0E can pass the receiver earlier. Other receiver conditions, player state, immunity and the alternate target still matter.
- The managed SpawnBlast checks the host entity count against its maximum. This method does not scan the native fifteen-record pool or specify equivalent scan order. A frame-by-frame comparison would need the parent index, free headers, $1F15, +$0E, +$0F and player state.
- This review follows the carry-to-blast branch. It does not claim a stage placement, enemy count in a particular scene, pose equivalence or all child-fragment behavior. Absolute ROM table references use the usual DBR $86 assumption on this path.
