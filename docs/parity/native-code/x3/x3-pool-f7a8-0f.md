# X3 — Charged Triad Thunder ground discharge pair

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Player weapon $0F is the paired ground discharge of charged Triad Thunder. It has no direct stage placement family. Field $12 makes two independent reservations, subtype zero first. With one slot available, only the negative-X child is admitted. The controller uses player state $72 and marker bit six for release. It has no child-to-field address and no local expiry timer. Movement alternates four-pixel horizontal and vertical steps. Side contact, lost support and a pair of material probes have different velocity and alignment effects. At a horizontal edge the arithmetic maps X=120 moving left to 125, and X=136 moving right to 131. At a climb exit, Y=108 snaps to 110. These values agree with the examples in TriadThunderChargedTests.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Ground discharge direct page | +$00 | 1 | Status one on allocation. Restricted execution only runs the full controller if bit seven is set. | `01:B214`, `80:DBC9`, `80:DBCD`, `02:D935` |
| Ground discharge direct page | +$01 | 1 | Even phase offset. Setup selects two. Cleanup converges at ten. | `01:B230`, `01:B243`, `01:B2CE`, `01:B40E`, `02:D935` |
| Ground discharge direct page | +$02 | 1 | Action zero tracks the player, two travels horizontally and four travels vertically. | `01:B29A`, `01:B2DC`, `01:B2DE`, `01:B370`, `01:B402`, `01:B410`, `02:D937` |
| Ground discharge direct page | +$04 | 3 | X fraction then integer word. Setup clears the fraction and windup copies the player's integer X. | `01:B24B`, `01:B2B6`, `01:B336`, `01:B33D`, `01:B36A` |
| Ground discharge direct page | +$07 | 3 | Y fraction then integer word. The initial integer coordinate is player Y plus 16. | `01:B24D`, `01:B2C1`, `01:B3F0` |
| Ground discharge direct page | +$0A | 1 | Weapon $0F. This pool has no level-event placement family. | `01:B219`, `80:DBFF` |
| Ground discharge direct page | +$0B | 1 | Subtype zero requests the negative horizontal velocity. Nonzero selects the positive velocity. | `01:B224`, `01:B279`, `01:B27B`, `01:B27E` |
| Ground discharge direct page | +$0E | 1 | Activity byte. Dispatch removes bit seven. Both moving actions cancel if the remaining byte is zero. | `80:DBFD`, `01:B2E9`, `01:B37A` |
| Ground discharge direct page | +$11 | 1 | Copied attributes are replaced with player bits $30 and constant bits $06. | `01:B21E`, `01:B25B`, `01:B25D`, `01:B25F` |
| Ground discharge direct page | +$1A | 2 | Current horizontal speed, signed plus or minus $0400 subpixels per update. Side contact reverses it. | `01:B28C`, `01:B324`, `01:B32A`, `01:B34C`, `01:B39A`, `01:B3F4` |
| Ground discharge direct page | +$1C | 2 | Positive is up. Both sides initially store minus $0400. A supported side collision sets plus $0400. | `01:B297`, `01:B317`, `01:B322`, `01:B3BE`, `01:B3D0`, `01:B3FC` |
| Ground discharge direct page | +$20 | 2 | Bounds pointer $BA76. The snap and sample routines read dimensions from the trailing box directly. | `01:B272`, `01:B343`, `01:B3A2`, `01:B3C7` |
| Ground discharge direct page | +$22 | 2 | Previous integer X, overwritten during windup together with current X. | `80:DBF3`, `01:B2B8` |
| Ground discharge direct page | +$29 | 1 | Signed horizontal probe displacement opposite current velocity, eight pixels. | `01:B39A`, `01:B3A0`, `04:BE6B` |
| Ground discharge direct page | +$2A | 1 | Signed vertical sample displacement. Test plus two before minus two. | `01:B3A5`, `01:B3B4`, `04:BE7E` |
| Ground discharge direct page | +$2B | 1 | Terrain result. Side mask three, support bit two, cancellation bit three. | `01:B2F5`, `01:B2F7`, `01:B2FB`, `01:B2FF`, `01:B32E`, `01:B389`, `01:B38B`, `01:B392`, `04:C10C` |
| Ground discharge direct page | +$30 | 1 | Pre-release byte incremented on setup and cleared at launch. Common cleanup does not clear it. | `01:B253`, `01:B2DA`, `02:D93B`, `04:CB90`, `04:CB93` |
| Ground discharge direct page | +$31 | 2 | Additional descriptor address $E076 installed at setup. | `01:B277` |
| Ground discharge direct page | +$37 | 2 | Saved initial horizontal velocity, unchanged by a side turn and restored on the two-probe exit with nonnegative vertical speed. | `01:B28E`, `01:B3F2`, `01:B3F4` |
| Low WRAM | $0001 | 1 | Factory scratch for the subtype across the pool search. | `01:B206`, `01:B221` |
| Low WRAM | $09DA | 1 | Player state must equal $72 while the discharge is waiting. | `01:B2C5`, `01:B2C8` |
| Low WRAM | $09E7 | 1 | Player marker bit six releases this discharge. | `01:B2D3`, `01:B2D6` |
| Low WRAM | $0A0D | 1 | Successful allocation increments this counter before the child runs. Final retirement decrements it. | `01:B20F`, `01:B419` |
| Low WRAM | $0A55 | 1 | Each child increments this only in its initializer. The field increments it separately. Shared phase ten decrements once per record. | `01:B17C`, `01:B255`, `01:B41C` |
| Low WRAM | $1F25 | 1 | Weapon scheduling mode. The first return after ground setup is a word-width exception that includes the next byte. | `80:DBAE`, `80:DBDC` |
| Ordinary ROM data bank $06 | $BA76 | 10 | Two centered five-byte boxes. The leading radii are thirteen and fifteen. The second radii at $BA7D and $BA7E are two and two. | `01:B26F`, `01:B343`, `01:B3A2`, `01:B3C7` |
| Ordinary ROM data bank $06 | $BA80 | 2 | Unsigned speed magnitude $0400, four pixels per update. Negations use word complement followed by increment. | `01:B280`, `01:B289`, `01:B290`, `01:B314`, `01:B31B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7C6` | `3F F8` | `80` | `80:F83F` | `80:DC03` | The same-bank table at $F7A8 plus twice $0F points to the bridge. |
| `01:B235` | `41 B2` | `01` | `01:B241` | `01:B232` | Phase zero setup. |
| `01:B237` | `9A B2` | `01` | `01:B29A` | `01:B232` | Phase two active action. |
| `01:B239` | `0C B4` | `01` | `01:B40C` | `01:B232` | Phase four shares the first cleanup. |
| `01:B23B` | `0C B4` | `01` | `01:B40C` | `01:B232` | Phase six aliases phase four. |
| `01:B23D` | `0C B4` | `01` | `01:B40C` | `01:B232` | Phase eight aliases phase four. |
| `01:B23F` | `19 B4` | `01` | `01:B419` | `01:B232` | Phase ten has a separate handler. |
| `01:B29F` | `B1 B2` | `01` | `01:B2B1` | `01:B29C` | Action zero follows player state. |
| `01:B2A1` | `E9 B2` | `01` | `01:B2E9` | `01:B29C` | Action two. |
| `01:B2A3` | `7A B3` | `01` | `01:B37A` | `01:B29C` | Action four. |
| `01:B16C` | `78 B1` | `01` | `01:B178` | `01:B169` | Phase zero initializes the field and requests the two discharges. |
| `01:B176` | `13 B4` | `01` | `01:B413` | `01:B169` | Field phase ten enters the request before the common cleanup. |
| `01:B270` | `76 BA` | `06` | `06:BA76` | `01:B26F` | Word for the ordinary weapon boxes in data bank $06. |
| `01:B275` | `76 E0` | `06` | `06:E076` | `01:B274` | Second descriptor address in data bank $06. |
| `80:F7CC` | `4E F8` | `80` | `80:F84E` | `80:DC03` | Directory word at $F7A8 + 2 * $12 for the parent. |
| `80:F840` | `30 B2 01` | encoded | `01:B230` | `80:F83F` | Long operand selects the weapon controller in bank $01. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Ordinary weapon dispatch. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Restricted weapon dispatch. |
| `01:B196` | `01 B2` | `01` | `01:B201` | `01:B195` | Create subtype zero. |
| `01:B19B` | `01 B2` | `01` | `01:B201` | `01:B19A` | Create subtype one. |
| `01:B20A` | `C4 D8 02` | encoded | `02:D8C4` | `01:B209` | Allocate a player weapon slot. |
| `01:B268` | `67 B9 04` | encoded | `04:B967` | `01:B267` | Initialize the ground state. |
| `01:B2E1` | `F7 C0 04` | encoded | `04:C0F7` | `01:B2E0` | Resolve terrain at launch. |
| `01:B2EE` | `F3 D7 02` | encoded | `02:D7F3` | `01:B2ED` | Integrate X only. |
| `01:B2F2` | `F7 C0 04` | encoded | `04:C0F7` | `01:B2F1` | Horizontal contact check. |
| `01:B308` | `36 D6 02` | encoded | `02:D636` | `01:B307` | Transfer to position submission. |
| `01:B377` | `36 D6 02` | encoded | `02:D636` | `01:B376` | Submit after changing to vertical travel. |
| `01:B37F` | `CC B2` | `01` | `01:B2CC` | `01:B37E` | Cancel on an inactive prior pass. |
| `01:B382` | `12 D8 02` | encoded | `02:D812` | `01:B381` | Integrate Y only. |
| `01:B386` | `F7 C0 04` | encoded | `04:C0F7` | `01:B385` | Vertical contact check. |
| `01:B390` | `CC B2` | `01` | `01:B2CC` | `01:B38F` | Cancel on bit three. |
| `01:B3A8` | `4F BE 04` | encoded | `04:BE4F` | `01:B3A7` | First material probe. |
| `01:B3B7` | `4F BE 04` | encoded | `04:BE4F` | `01:B3B6` | Second material probe. |
| `01:B3C3` | `CC B2` | `01` | `01:B2CC` | `01:B3C2` | Cancel on missing support in the downward direction. |
| `01:B409` | `36 D6 02` | encoded | `02:D636` | `01:B408` | End the vertical pass by submitting the position. |
| `01:B420` | `33 D9 02` | encoded | `02:D933` | `01:B41F` | Tail-call common weapon release. |
| `80:F84F` | `67 B1 01` | encoded | `01:B167` | `80:F84E` | Long call to the charged field. |
| `04:BE50` | `53 BE` | `04` | `04:BE53` | `04:BE4F` | Near call into the direct-page material query. |
| `04:BEA6` | `2F BF` | `04` | `04:BF2F` | `04:BEA5` | Foreground scene lookup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F83F

Weapon bridge from the bank-$80 pointer table.

```asm
; Source    M   X   Instruction       Interpretation
80:F83F   8   8   JSL $01B230       ; The operand explicitly selects bank $01 and routine $B230.
80:F843   8   8   RTS               ; Return to the scan's near call after the indexed jump.
```

### 01:B230

The outer phase selects one of six bank-$01 address words.

```asm
; Source    M   X   Instruction       Interpretation
01:B230   8   8   LDX $01           ; Read the current phase as an existing byte offset.
01:B232   8   8   JMP ($B235,X)     ; Jump to the selected handler in the current program bank. The handler returns directly to the long caller.
```

### 01:B29A

Active phase two selects by action.

```asm
; Source    M   X   Instruction       Interpretation
01:B29A   8   8   LDX $02           ; Read the even action offset from +$02.
01:B29C   8   8   JMP ($B29F,X)     ; Read one of three words at $01:B29F. Action zero targets $B2B1 directly.
```

### 80:DB9F

Ordinary player weapon scan covers nine $40-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Start at $10D8.
80:DBA4  16   8   TCD               ; Install the current direct page.
80:DBA5  16   8   SEP #$30          ; Set both widths to eight before testing the slot.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; An empty slot skips dispatch.
80:DBAB   8   8   JSR $DBEF         ; Run the coordinate snapshot and directory lookup.
80:DBAE   8   8   LDA $1F25         ; Read the mode in the width returned by the controller. The $0F initializer leaves word A, so that path reads $1F25 and $1F26 together.
80:DBB1   8   8   BNE $80:DBDC      ; A nonzero value takes the other mode check.
80:DBB3   8   8   REP #$21          ; Select word A and clear carry.
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Advance one $40-byte record.
80:DBB9  16   8   CMP #$1318        ; Stop before $1318.
80:DBBC  16   8   BCC $80:DBA4      ; Repeat on unsigned lower.
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted player weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8        ; Start at the same first slot.
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30          ; Restore both byte widths.
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Skip empty slots.
80:DBCD   8   8   BPL $80:DBD4      ; A positive status skips the controller.
80:DBCF   8   8   JSR $DBF9         ; Bit seven admits the handler without taking the ordinary coordinate snapshot.
80:DBD2   8   8   BRA $80:DBDC      ; Continue to the mode check.
```

### 80:DBD4

Restricted submission and mode transition.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E           ; Inspect the transient flag.
80:DBD6   8   8   BPL $80:DBDC      ; A clear bit seven skips even submission.
80:DBD8   8   8   JSL $02D636       ; No motion controller executes on this path.
80:DBDC   8   8   LDA $1F25         ; Recheck the pool mode.
80:DBDF   8   8   BEQ $80:DBAE      ; A cleared mode rejoins the ordinary loop.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040        ; Use the same record stride.
80:DBE7  16   8   CMP #$1318        ; Stop at the same exclusive bound.
80:DBEA  16   8   BCC $80:DBC6
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

The bank-$80 player weapon table is independent of the stage event families.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20          ; Use word A for the ordinary position snapshot.
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save X at +$22.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Save Y at +$24.
80:DBF9  16   8   SEP #$20          ; Restore byte A. Restricted dispatch enters here.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit seven of +$0E.
80:DBFF   8   8   LDA $0A           ; Read selector $0F.
80:DC01   8   8   ASL A             ; Double to $1E.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Read the bank-$80 word at $F7C6 and jump to its target.
```

### 01:B241

Set the discharge state and choose the sign of the initial horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
01:B241   8   8   LDA #$02
01:B243   8   8   STA $01           ; Select active outer phase two.
01:B245   8   8   LDA #$FF
01:B247   8   8   STA $10           ; Set +$10 to $FF.
01:B249   8   8   STA $27           ; Store the same $FF in +$27.
01:B24B   8   8   STZ $04           ; Clear the X fractional byte.
01:B24D   8   8   STZ $07           ; Clear the Y fractional byte.
01:B24F   8   8   STZ $18
01:B251   8   8   STZ $12           ; Zero the control byte.
01:B253   8   8   INC $30           ; Increment the pre-release byte.
01:B255   8   8   INC $0A55         ; Increment the shared player weapon counter separately from the allocation-time increment of $0A0D.
01:B258   8   8   LDA $09E9
01:B25B   8   8   AND #$30          ; Keep player attribute bits four and five.
01:B25D   8   8   ORA #$06          ; Force bits one and two.
01:B25F   8   8   STA $11           ; Replace the attribute byte copied when the slot was allocated.
01:B261   8   8   LDA #$0B
01:B263   8   8   STA $16
01:B265   8   8   LDA #$0A
01:B267   8   8   JSL $04B967       ; Initialize state $0A.
01:B26B   8   8   STZ $2F           ; Clear +$2F.
01:B26D   8   8   REP #$20          ; Use word A for pointers, subtype masking and speed initialization.
01:B26F  16   8   LDA #$BA76
01:B272  16   8   STA $20           ; Install the paired bounds address.
01:B274  16   8   LDA #$E076
01:B277  16   8   STA $31           ; Install the second descriptor address at +$31.
01:B279  16   8   LDA $0B
01:B27B  16   8   AND #$00FF        ; Ignore the adjacent byte while testing the subtype.
01:B27E  16   8   BNE $01:B289      ; Any nonzero subtype keeps the positive horizontal word.
01:B280  16   8   LDA $BA80         ; Read $0400 from the ordinary data bank.
01:B283  16   8   EOR #$FFFF
01:B286  16   8   INC A             ; Complement and increment to obtain minus $0400.
01:B287  16   8   BRA $01:B28C      ; Join the word stores.
```

### 01:B289

Initialize both velocities and save the first horizontal direction.

```asm
; Source    M   X   Instruction       Interpretation
01:B289  16   8   LDA $BA80         ; Load plus $0400 on the nonzero route.
01:B28C  16   8   STA $1A           ; Store the current horizontal speed.
01:B28E  16   8   STA $37           ; Preserve this original signed speed independently at +$37.
01:B290  16   8   LDA $BA80         ; Reload the unsigned magnitude.
01:B293  16   8   EOR #$FFFF
01:B296  16   8   INC A
01:B297  16   8   STA $1C           ; Store minus $0400 in vertical speed for either side.
01:B299  16   8   RTL               ; Return with word A and byte indexes. The bridge's RTS leaves that width unchanged.
```

### 01:B2B1

Action zero follows the player until the release marker.

```asm
; Source    M   X   Instruction       Interpretation
01:B2B1   8   8   REP #$20          ; Use word A for world coordinates.
01:B2B3  16   8   LDA $09DD         ; Read integer player X.
01:B2B6  16   8   STA $05           ; Copy to current X.
01:B2B8  16   8   STA $22           ; Also replace the dispatcher's saved X. The saved Y is not replaced here.
01:B2BA  16   8   LDA $09E0         ; Read integer player Y.
01:B2BD  16   8   CLC
01:B2BE  16   8   ADC #$0010        ; Add sixteen pixels.
01:B2C1  16   8   STA $08           ; Install the anchor Y.
01:B2C3  16   8   SEP #$20          ; Restore byte A.
01:B2C5   8   8   LDA $09DA
01:B2C8   8   8   CMP #$72          ; Require player state $72.
01:B2CA   8   8   BEQ $01:B2D3      ; A match checks the release bit.
01:B2CC   8   8   LDA #$0A          ; Shared cancellation selects phase ten.
01:B2CE   8   8   STA $01           ; Queue final slot release.
01:B2D0   8   8   STZ $02           ; Clear the action byte.
01:B2D2   8   8   RTL               ; No counter decrement until phase ten runs.
```

### 01:B2D3

The player animation controls launch of both children.

```asm
; Source    M   X   Instruction       Interpretation
01:B2D3   8   8   LDA $09E7
01:B2D6   8   8   BIT #$40          ; Test $09E7 bit six.
01:B2D8   8   8   BEQ $01:B2E8      ; While clear, return without motion.
01:B2DA   8   8   STZ $30           ; Clear the pre-release byte.
01:B2DC   8   8   INC $02           ; Increment the action twice to offset two.
01:B2DE   8   8   INC $02
01:B2E0   8   8   JSL $04C0F7       ; Resolve terrain at the anchor before the first horizontal motion visit.
01:B2E4   8   8   JSL $02D636       ; Submit this position.
01:B2E8   8   8   RTL               ; The next visit runs action two.
```

### 01:B2E9

Horizontal travel checks the previous activity byte before movement, then gives bit three highest priority.

```asm
; Source    M   X   Instruction       Interpretation
01:B2E9   8   8   LDA $0E           ; Read +$0E after the dispatcher's bit-seven clear.
01:B2EB   8   8   BEQ $01:B2CC      ; Zero queues phase ten before movement.
01:B2ED   8   8   JSL $02D7F3       ; Apply the horizontal velocity.
01:B2F1   8   8   JSL $04C0F7       ; Run the common terrain solver.
01:B2F5   8   8   LDA $2B           ; Read the resulting contact byte.
01:B2F7   8   8   BIT #$08
01:B2F9   8   8   BNE $01:B2CC      ; Bit three cancels immediately even when other bits are present.
01:B2FB   8   8   BIT #$03
01:B2FD   8   8   BNE $01:B30B      ; A side bit selects the corner path before the support-only check.
01:B2FF   8   8   BIT #$04
01:B301   8   8   BEQ $01:B341      ; With no side or support, align X at a grid edge.
01:B303   8   8   JSL $04B94A       ; Support without a side keeps action two and advances the state.
01:B307   8   8   JML $02D636       ; Tail-call position submission.
```

### 01:B30B

Side contact with support selects upward motion.

```asm
; Source    M   X   Instruction       Interpretation
01:B30B   8   8   REP #$20          ; Use word A for the contact mask and velocities.
01:B30D  16   8   LDA $2B
01:B30F  16   8   BIT #$0004        ; Check support bit two.
01:B312  16   8   BEQ $01:B31B      ; Without support, choose negative vertical speed.
01:B314  16   8   LDA $BA80         ; Read plus $0400.
01:B317  16   8   STA $1C           ; Store upward speed.
01:B319  16   8   BRA $01:B324      ; Join the horizontal reversal.
```

### 01:B31B

Without support, use downward motion. Both side routes negate the current horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:B31B  16   8   LDA $BA80         ; Load the speed magnitude.
01:B31E  16   8   EOR #$FFFF
01:B321  16   8   INC A
01:B322  16   8   STA $1C           ; Store minus $0400.
01:B324  16   8   LDA $1A           ; Read the current horizontal velocity.
01:B326  16   8   EOR #$FFFF
01:B329  16   8   INC A
01:B32A  16   8   STA $1A           ; Store its two's-complement negative while retaining the original at +$37.
01:B32C  16   8   LDA $2B
01:B32E  16   8   BIT #$0002        ; Test side bit one again.
01:B331  16   8   BEQ $01:B33A      ; A clear bit selects minus one pixel.
01:B333  16   8   LDA $05
01:B335  16   8   INC A             ; Increment integer X by one.
01:B336  16   8   STA $05           ; The plus-one route wins if both side bits are present.
01:B338  16   8   BRA $01:B36C      ; Join the transition to vertical travel.
```

### 01:B33A

Negative one-pixel side adjustment.

```asm
; Source    M   X   Instruction       Interpretation
01:B33A  16   8   LDA $05
01:B33C  16   8   DEC A             ; Subtract one from integer X.
01:B33D  16   8   STA $05           ; Store the new position.
01:B33F  16   8   BRA $01:B36C      ; Enter vertical travel.
```

### 01:B341

Loss of support without a side causes a grid snap with no velocity reversal.

```asm
; Source    M   X   Instruction       Interpretation
01:B341   8   8   REP #$20
01:B343  16   8   LDA $BA7D         ; Read the horizontal radius byte of the second box.
01:B346  16   8   AND #$00FF        ; Mask to two pixels.
01:B349  16   8   STA $0000         ; Store this value as a scratch word.
01:B34C  16   8   BIT $1A           ; Memory BIT puts bit fifteen of horizontal speed into N.
01:B34E  16   8   BPL $01:B360      ; Nonnegative speed uses the other edge.
01:B350  16   8   LDA $05
01:B352  16   8   CLC
01:B353  16   8   ADC #$0010        ; For leftward motion, add sixteen before alignment.
01:B356  16   8   AND #$FFF0        ; Align to a sixteen-pixel boundary.
01:B359  16   8   SEC
01:B35A  16   8   SBC $0000         ; Subtract the two-pixel radius.
01:B35D  16   8   DEC A             ; One more pixel gives the current cell origin plus thirteen.
01:B35E  16   8   BRA $01:B36A      ; Join the integer X write.
```

### 01:B360

Rightward loss of support and common transition to action four.

```asm
; Source    M   X   Instruction       Interpretation
01:B360  16   8   LDA $05
01:B362  16   8   AND #$FFF0        ; Align X to its current cell origin.
01:B365  16   8   CLC
01:B366  16   8   ADC $0000         ; Add the two-pixel radius.
01:B369  16   8   INC A             ; The extra pixel gives origin plus three.
01:B36A  16   8   STA $05           ; Write integer X.
01:B36C  16   8   SEP #$20          ; Restore byte A for all side and edge routes.
01:B36E   8   8   LDA #$04
01:B370   8   8   STA $02           ; Select vertical action four.
01:B372   8   8   JSL $04B94A       ; Advance the current state.
01:B376   8   8   JML $02D636       ; Tail-call submission.
```

### 01:B37A

Vertical travel also requires a surviving activity byte.

```asm
; Source    M   X   Instruction       Interpretation
01:B37A   8   8   LDA $0E
01:B37C   8   8   BNE $01:B381      ; Nonzero proceeds with movement.
01:B37E   8   8   JMP $B2CC         ; Zero jumps to the shared cancellation.
```

### 01:B381

Move vertically and recompute contact before checking for support.

```asm
; Source    M   X   Instruction       Interpretation
01:B381   8   8   JSL $02D812       ; Integrate the vertical speed.
01:B385   8   8   JSL $04C0F7       ; Run terrain resolution.
01:B389   8   8   LDA $2B
01:B38B   8   8   BIT #$08          ; Check bit three first.
01:B38D   8   8   BEQ $01:B392      ; A clear bit permits the support test.
01:B38F   8   8   JMP $B2CC         ; Otherwise cancel.
```

### 01:B392

A support contact bypasses both probes.

```asm
; Source    M   X   Instruction       Interpretation
01:B392   8   8   BIT #$04          ; Check bit two.
01:B394   8   8   BEQ $01:B398      ; Without support, evaluate terrain behind the current horizontal direction.
01:B396   8   8   BRA $01:B400      ; Support alone goes directly to action two. This path does not restore the saved horizontal speed.
```

### 01:B398

Two material samples can keep vertical travel active. The first qualifying sample short-circuits the second.

```asm
; Source    M   X   Instruction       Interpretation
01:B398   8   8   SEP #$20
01:B39A   8   8   LDA $1B           ; Use only the signed high byte of current horizontal speed.
01:B39C   8   8   ASL A             ; Double the byte.
01:B39D   8   8   EOR #$FF
01:B39F   8   8   INC A             ; Negate it, yielding plus eight for leftward velocity or minus eight for rightward velocity.
01:B3A0   8   8   STA $29           ; Store the signed horizontal probe offset.
01:B3A2   8   8   LDA $BA7E         ; Read the second box's Y radius.
01:B3A5   8   8   STA $2A           ; Use plus two first.
01:B3A7   8   8   JSL $04BE4F       ; Read the material at the positive vertical offset.
01:B3AB   8   8   CMP #$33          ; Compare against $33 as an unsigned byte.
01:B3AD   8   8   BCS $01:B404      ; At least $33 goes directly to advance and submission, retaining action four.
01:B3AF   8   8   LDA $2A
01:B3B1   8   8   EOR #$FF
01:B3B3   8   8   INC A
01:B3B4   8   8   STA $2A           ; Invert the offset to minus two.
01:B3B6   8   8   JSL $04BE4F       ; Read the other material.
01:B3BA   8   8   CMP #$33
01:B3BC   8   8   BCS $01:B404      ; The same threshold keeps vertical travel.
01:B3BE   8   8   LDA $1D           ; Both probes failed. Test the signed high byte of vertical speed.
01:B3C0   8   8   BPL $01:B3C5      ; Only zero or positive speed enters the alignment path.
01:B3C2   8   8   JMP $B2CC         ; Negative speed cancels instead.
```

### 01:B3C5

After two failed probes with nonnegative vertical speed, align to the lower edge of the cell.

```asm
; Source    M   X   Instruction       Interpretation
01:B3C5   8   8   REP #$20
01:B3C7  16   8   LDA $BA7E         ; Read the vertical radius.
01:B3CA  16   8   AND #$00FF        ; Mask to two.
01:B3CD  16   8   STA $0000         ; Keep it in a scratch word.
01:B3D0  16   8   BIT $1C           ; Test bit fifteen of the full vertical speed.
01:B3D2  16   8   BMI $01:B3E3      ; The preceding high-byte sign test already excluded this negative case on the known path.
01:B3D4  16   8   LDA $08
01:B3D6  16   8   CLC
01:B3D7  16   8   ADC #$0010        ; Add sixteen to integer Y.
01:B3DA  16   8   AND #$FFF0        ; Align down.
01:B3DD  16   8   SEC
01:B3DE  16   8   SBC $0000         ; Subtract the radius, giving the cell origin plus fourteen.
01:B3E1  16   8   BRA $01:B3F0      ; Join the coordinate write.
```

### 01:B3E3

The alternate Y expression and shared horizontal restoration have different entry conditions.

```asm
; Source    M   X   Instruction       Interpretation
01:B3E3  16   8   LDA $08           ; The alternate signed path computes the previous cell origin plus two. No preceding negative-speed path through $B3C0 reaches this instruction.
01:B3E5  16   8   SEC
01:B3E6  16   8   SBC #$0010
01:B3E9  16   8   AND #$FFF0
01:B3EC  16   8   CLC
01:B3ED  16   8   ADC $0000
01:B3F0  16   8   STA $08           ; Write integer Y on the alignment path.
01:B3F2  16   8   LDA $37           ; Reload the original horizontal direction from +$37.
01:B3F4  16   8   STA $1A           ; Replace the current horizontal speed.
01:B3F6  16   8   LDA $1C
01:B3F8  16   8   EOR #$FFFF
01:B3FB  16   8   INC A
01:B3FC  16   8   STA $1C           ; Negate vertical speed for a later return to vertical travel.
01:B3FE  16   8   SEP #$20          ; Restore byte A.
01:B400   8   8   LDA #$02          ; Direct support rejoins here with byte A and no velocity repair.
01:B402   8   8   STA $02           ; Select horizontal action two.
01:B404   8   8   JSL $04B94A       ; A successful material probe enters here, bypassing action selection.
01:B408   8   8   JML $02D636       ; Tail-call the common submission service.
```

### 01:B40C

Three outer phase entries converge on deferred cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:B40C   8   8   LDA #$0A
01:B40E   8   8   STA $01           ; Select phase ten.
01:B410   8   8   STZ $02           ; Clear the action byte.
01:B412   8   8   RTL               ; Return without falling through to the adjacent request code.
```

### 01:B419

Phase ten balances both counters and releases the slot.

```asm
; Source    M   X   Instruction       Interpretation
01:B419   8   8   DEC $0A0D         ; Decrement the successful allocation count.
01:B41C   8   8   DEC $0A55         ; Decrement the count incremented in the child's initializer.
01:B41F   8   8   JML $02D933       ; Tail-call the $40-byte weapon-slot release.
```

### 01:B167

The charged field's own phase table is separate from the two discharges.

```asm
; Source    M   X   Instruction       Interpretation
01:B167   8   8   LDX $01           ; Read the field phase.
01:B169   8   8   JMP ($B16C,X)     ; Dispatch through the table at $01:B16C.
```

### 01:B178

The charged field independently requests two weapon records in left-to-right order.

```asm
; Source    M   X   Instruction       Interpretation
01:B178   8   8   LDA #$02
01:B17A   8   8   STA $01           ; Set field phase two.
01:B17C   8   8   INC $0A55         ; Increment the field's own player weapon count.
01:B17F   8   8   INC $30           ; Increment the field gate.
01:B181   8   8   STZ $04           ; Clear X fraction.
01:B183   8   8   STZ $07           ; Clear Y fraction.
01:B185   8   8   STZ $39           ; Clear the field counter.
01:B187   8   8   LDA #$48
01:B189   8   8   JSL $01802B
01:B18D   8   8   LDY #$3A
01:B18F   8   8   JSL $00872F
01:B193   8   8   LDA #$00          ; First request carries subtype zero.
01:B195   8   8   JSR $B201         ; Attempt the negative-X child.
01:B198   8   8   LDA #$01          ; Discard that request's result and select subtype one.
01:B19A   8   8   JSR $B201         ; Attempt the positive-X child even if the first attempt failed.
01:B19D   8   8   LDA #$72
01:B19F   8   8   STA $20           ; Install the field's own low box byte.
01:B1A1   8   8   LDA #$BA
01:B1A3   8   8   STA $21           ; Finish the $BA72 address.
01:B1A5   8   8   RTL               ; Neither failure cancels the field.
```

### 01:B201

The local factory returns carry clear on success. It stores no pointer to the field.

```asm
; Source    M   X   Instruction       Interpretation
01:B201   8   8   PHP               ; Save the caller flags and widths.
01:B202   8   8   SEP #$20          ; Use a byte accumulator.
01:B204   8   8   REP #$10          ; Use word indexes.
01:B206   8  16   STA $0001         ; Preserve the subtype in absolute scratch $0001.
01:B209   8  16   JSL $02D8C4       ; Request a player weapon slot.
01:B20D   8  16   BNE $01:B22D      ; Z clear skips the counter and all child stores.
01:B20F   8  16   INC $0A0D         ; Increment $0A0D only after reservation succeeds.
01:B212   8  16   LDA #$01
01:B214   8  16   STA $0000,X       ; Activate the child with status one.
01:B217   8  16   LDA #$0F
01:B219   8  16   STA $000A,X       ; Write the player weapon selector $0F.
01:B21C   8  16   LDA $11
01:B21E   8  16   STA $0011,X       ; Copy the field attributes, later replaced during setup.
01:B221   8  16   LDA $0001         ; Recover the subtype.
01:B224   8  16   STA $000B,X       ; Store it at child +$0B.
01:B227   8  16   STZ $0001,X       ; Force outer phase zero. This factory does not explicitly clear +$02.
01:B22A   8  16   PLP               ; Restore the saved status before setting carry.
```

### 01:B22B

Successful child allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:B22B   8   8   CLC               ; Report success with carry clear.
01:B22C   8   8   RTS
```

### 01:B22D

Failed child allocation restores the caller's status first.

```asm
; Source    M   X   Instruction       Interpretation
01:B22D   8  16   PLP               ; The failure route arrives with word indexes. PLP restores the caller widths.
```

### 01:B22E

Failed child allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:B22E   8   8   SEC               ; Report failure with carry set. The caller does not test this result.
01:B22F   8   8   RTS
```

### 02:D8C4

First-free scan matches the nine-record dispatch range.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30          ; Set both widths to sixteen.
02:D8C6  16  16   LDX #$10D8        ; Try $10D8 first.
02:D8C9  16  16   LDA $0000,X       ; Read status and phase as one word.
02:D8CC  16  16   BEQ $02:D8C1      ; Zero branches to a common success return.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Advance by $40.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Stop at $1318.
02:D8D7  16  16   BCC $02:D8C9      ; Repeat while lower.
02:D8D9  16  16   SEP #$20          ; Narrow the accumulator only.
02:D8DB   8  16   LDA #$01          ; Return one with Z clear.
02:D8DD   8  16   RTL
```

### 02:D8C1

Successful search retains word X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and restore byte A.
02:D8C3   8  16   RTL               ; Return the free slot address in X.
```

### 02:D933

Weapon release clears four words.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear status and phase.
02:D937  16   8   STZ $02           ; Clear action and substate, which the ground factory relies on.
02:D939  16   8   STZ $0E           ; Clear +$0E and +$0F.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C. This sequence leaves +$30 and +$3A unchanged.
02:D93D  16   8   SEP #$20          ; Restore byte A.
02:D93F   8   8   RTL
```

### 01:B413

Only the field's phase-ten pointer enters this adjacent request before shared cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:B413   8   8   LDA #$4A          ; Field-specific request argument.
01:B415   8   8   JSL $01802B       ; Issue the request and fall through into the shared decrements. The ground actors' table points directly past this call.
```

### 80:F84E

The charged field uses weapon ID $12 in the same directory.

```asm
; Source    M   X   Instruction       Interpretation
80:F84E   8   8   JSL $01B167       ; Call the separate charged field controller.
80:F852   8   8   RTS               ; Return to the weapon scan.
```

### 04:C0F7

Contact resolution replaces the low contact byte while preserving the adjacent byte.

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP               ; Save caller status.
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30
04:C0FB  16  16   LDA $20           ; Read the current bounds pointer.
04:C0FD  16  16   BEQ $04:C114      ; Skip both tests if no descriptor is installed.
04:C0FF  16  16   TDC
04:C100  16  16   TAX               ; Save the caller slot in X.
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD               ; Switch to direct page zero.
04:C105  16  16   STZ $14
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00        ; Keep the high byte only.
04:C10C  16  16   STA $2B,X         ; Clear the previous +$2B flags.
04:C10E  16  16   JSR $C1E5         ; Run the first contact pass.
04:C111  16  16   JSR $C126         ; Run the second contact pass.
04:C114  16  16   PLD               ; Restore the actor direct page.
04:C115  16  16   PLP               ; Restore the caller's byte widths.
```

### 04:BE4F

Material query wrapper for both probes.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4F   8   8   JSR $BE53         ; Use the slot in direct page.
04:BE52   8   8   RTL               ; Return a byte to the $33 comparison.
```

### 04:BE53

Preserve the caller context and use word X to reference the weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
04:BE53   8   8   PHD               ; Save direct page.
04:BE54   8   8   PHX
04:BE55   8   8   PHP               ; Save flags after X.
04:BE56   8   8   REP #$30
04:BE58  16  16   TDC
04:BE59  16  16   TAX               ; Move the actor address into X.
04:BE5A  16  16   LDA #$0000
04:BE5D  16  16   TCD               ; Switch direct page to zero.
04:BE5E  16  16   SEP #$20          ; Use byte A for signed component addition.
04:BE60   8  16   BRA $04:BE69      ; Skip the alternate entry.
```

### 04:BE69

Signed offsets select a live foreground map word, which in turn selects the material.

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8  16   STZ $01
04:BE6B   8  16   LDA $29,X         ; Read signed probe X.
04:BE6D   8  16   BPL $04:BE71
04:BE6F   8  16   DEC $01           ; Sign-extend negative X.
04:BE71   8  16   CLC
04:BE72   8  16   ADC $05,X         ; Add the weapon's integer X low byte.
04:BE74   8  16   STA $00
04:BE76   8  16   LDA $06,X
04:BE78   8  16   ADC $01           ; Propagate carry and sign extension.
04:BE7A   8  16   STA $01
04:BE7C   8  16   STZ $03
04:BE7E   8  16   LDA $2A,X         ; Read signed probe Y.
04:BE80   8  16   BPL $04:BE84
04:BE82   8  16   DEC $03           ; Sign-extend negative Y.
04:BE84   8  16   CLC
04:BE85   8  16   ADC $08,X         ; Add the weapon's integer Y low byte.
04:BE87   8  16   STA $02
04:BE89   8  16   AND #$F0
04:BE8B   8  16   STA $0A
04:BE8D   8  16   LDA $09,X
04:BE8F   8  16   ADC $03           ; Propagate carry and sign extension.
04:BE91   8  16   STA $03
04:BE93   8  16   STA $0B
04:BE95   8  16   LDA $00
04:BE97   8  16   AND #$0F
04:BE99   8  16   INC A
04:BE9A   8  16   STA $0C
04:BE9C   8  16   LDA $02
04:BE9E   8  16   AND #$0F
04:BEA0   8  16   INC A
04:BEA1   8  16   STA $0E
04:BEA3   8  16   REP #$20          ; Widen A for the map lookup.
04:BEA5  16  16   JSR $BF2F         ; Resolve the foreground byte offset.
04:BEA8  16  16   LDA $7E2800,X     ; Read the mutable map word.
04:BEAC  16  16   TAY               ; Use that word as the material index.
04:BEAD  16  16   LDA $09C2
04:BEB0  16  16   STA $10           ; Store the low address of the material table.
04:BEB2  16  16   LDA $09C4
04:BEB5  16  16   STA $12           ; Supply the bank from $09C4.
04:BEB7  16  16   LDA [$10],Y       ; Read through the long pointer.
04:BEB9  16  16   AND #$00FF        ; Keep only the low material byte.
04:BEBC  16  16   PLP               ; Restore the caller widths.
```

### 02:D7F3

Horizontal integration preserves the fractional byte and propagates the carry.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP
02:D7F4   8   8   REP #$21          ; Widen A and clear carry.
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A           ; Add the signed horizontal word to fraction and low X.
02:D7FA  16   8   STA $04
02:D7FC  16   8   SEP #$20
02:D7FE   8   8   BIT $1B           ; Test the velocity's high byte.
02:D800   8   8   BMI $02:D80A      ; A negative value uses $FF as the extension byte.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; Otherwise add only carry to high X.
02:D806   8   8   STA $06
02:D808   8   8   PLP               ; Restore the caller status.
```

### 02:D80A

Negative horizontal branch.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Add $FF and carry to complete the signed displacement.
02:D80E   8   8   STA $06
02:D810   8   8   PLP               ; Restore caller status.
```

### 02:D812

Vertical integration subtracts the signed word from the coordinate.

```asm
; Source    M   X   Instruction       Interpretation
02:D812   8   8   PHP
02:D813   8   8   REP #$20
02:D815  16   8   LDA $07
02:D817  16   8   SEC               ; Set carry for subtraction.
02:D818  16   8   SBC $1C           ; Subtract vertical speed from fraction and low integer Y.
02:D81A  16   8   STA $07
02:D81C  16   8   SEP #$20
02:D81E   8   8   BIT $1D
02:D820   8   8   BMI $02:D82A      ; Negative speed takes the sign extension branch.
02:D822   8   8   LDA $09
02:D824   8   8   SBC #$00          ; Subtract the borrow from high Y.
02:D826   8   8   STA $09
02:D828   8   8   PLP               ; Restore caller status.
```

### 02:D82A

Negative native vertical speed increases Y.

```asm
; Source    M   X   Instruction       Interpretation
02:D82A   8   8   LDA $09
02:D82C   8   8   SBC #$FF          ; Subtract $FF and the borrow from the high coordinate byte.
02:D82E   8   8   STA $09
02:D830   8   8   PLP               ; Restore caller status.
```

### 02:D809

Width-restored return.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; Resume in byte mode.
```

### 02:D811

Width-restored return.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; Resume in byte mode.
```

### 02:D829

Width-restored return.

```asm
; Source    M   X   Instruction       Interpretation
02:D829   8   8   RTL               ; Resume in byte mode.
```

### 02:D831

Width-restored return.

```asm
; Source    M   X   Instruction       Interpretation
02:D831   8   8   RTL               ; Resume in byte mode.
```

### 04:C116

Width-restored return.

```asm
; Source    M   X   Instruction       Interpretation
04:C116   8   8   RTL               ; Resume in byte mode.
```

### 04:BEBD

Complete the material lookup after restoring widths.

```asm
; Source    M   X   Instruction       Interpretation
04:BEBD   8   8   PLX               ; Recover X in its saved byte width.
04:BEBE   8   8   PLD               ; Restore the weapon slot as direct page.
04:BEBF   8   8   RTS               ; Return through the wrapper.
```

### 04:CB86

The receiver scan distinguishes the pre-release gate from weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
04:CB86   8  16   LDX #$10D8        ; Start the weapon scan at $10D8.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Skip empty slots.
04:CB90   8  16   LDA $0030,X       ; Read the candidate weapon's +$30, independently of the receiver's own gate.
04:CB93   8  16   BNE $04:CBB3      ; A nonzero value prevents collision testing.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12          ; The field's ID $12 takes a separate special case.
04:CB9A   8  16   BNE $04:CBA2      ; A released $0F follows the other branch.
```

## Sources

- `docs/parity/x3-triad-thunder/README.md`
- `docs/parity/native-code/x3/x3-triad-thunder.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-service-04d5a2.md`
- `XSharp/Engine/NativeTriadThunder.cs`
- `XSharp/Engine/Players/X3TriadCharged.cs`
- `XSharp/Engine/Entities/Weapons/X3TriadThunderWeapon.cs`
- `XSharp.Tests/TriadThunderChargedTests.cs`
- `docs/parity/native-code/x3/x3-service-04be4f.md`

## Open questions

- The direct support branch at $01:B396 bypasses $01:B3F2 through $01:B3FC. X3TriadGround.Vertical always restores initial X velocity and negates Y velocity when support is present. For example, rightward launch then horizontal flags $05 then vertical flags $04 leaves native X velocity at minus four, whereas C# restores plus four. The inspected charged tests check an inside corner followed by zero flags. Whether the alternate contact sequence occurs on a real map is unverified.
- The active table starts at $01:B2B1 for action zero. Its three words do not point at the adjacent $01:B2A5 sequence. X3TriadGround.Step uses a setup step before anchoring. The adapter reads an exact $40 leader pose, while native $01:B2D6 tests a player bit. The host also sweeps the initial probe from the player. Frame alignment and combined marker values need comparison.
- Native material comparisons use all eight bits. X3TriadThunderWeapon.Material masks to seven. This could affect high-bit values below $33 after masking. The existence of a relevant high-bit terrain sample has not been established. The negative branch at $01:B3D2 likewise lacks an admitted predecessor on the traced path.
- Static review only. The placement count is inapplicable to the player weapon pool. No live cast, stage replay or receiver damage test was run.
