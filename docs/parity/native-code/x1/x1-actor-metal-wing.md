# X1 — Metal Wing flight, cart admission and falling impact

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. A strict acceleration overshoot displaces the wing before limiting stored speed. Crucially, REP #$20 at $83:DC8D makes STZ $02 at $83:DC98 a two-byte store, clearing both +$02 and +$03. SEP #$20 follows at $83:DC9A. On the next eligible live dispatch cruise initialization runs again. Ordinary variants draw a new interval and advance once. A high-bit variant enters braking immediately without motion or a draw. All nine ROM placements and matching default stage $03 package records use parameter zero. The active body, falling cull and final impact have different placement-release paths. Selector two exposes its marker after twelve advances. In the existing handoff fixture the uncapped transition displaces $07BC, the following direct substate-four step displaces $07FC and stores $0680. That update also clears the substate. In the next update with the fixture's immediate parameter, cruise sets the timer to one, decrements it to zero and enters mode four. In the nine packaged zero-parameter cases, setup instead draws once and the newly loaded timer leaves 59 through 185 after decrement.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Metal Wing direct page | +$01 | 1 | Primary byte offset into three words at $83:DBA0. Zero handles admission, two handles flight and four handles destruction. | `83:DB9B`, `83:DC13` |
| Metal Wing direct page | +$02 | 1 | Live mode uses 0 for cruise, 2 for acceleration and 4 for braking. Destruction reuses the byte for setup, falling and impact. The cap's word clear also resets +$03. | `83:DC00`, `83:86F1`, `83:DC98`, `83:DC15`, `83:DCE0`, `83:DCF2`, `83:DD17` |
| Metal Wing direct page | +$03 | 1 | Initialization latch in cruise and braking. Acceleration uses 0, 2 and 4 for a separate dispatch. The word store at $83:DC98 clears this byte along with the mode. | `83:DC2A`, `83:DC59`, `83:DC78`, `83:DC98`, `83:DCA1`, `83:86F3` |
| Metal Wing direct page | +$05 | 2 | Integer X word. Admission compares unsigned coordinates, braking uses the updated position and smoke uses the pre-motion position. | `83:DBD0`, `83:DCB7`, `83:DD5A` |
| Metal Wing direct page | +$08 | 2 | Integer Y word copied before falling motion for a successful smoke allocation. | `83:DD5F` |
| Metal Wing direct page | +$0A | 1 | ID $35 selects the regular enemy stub and serves as the same-type scan key. | `80:D556`, `84:A1E2` |
| Metal Wing direct page | +$0B | 1 | The high bit selects a one-count cruise on setup, skipping the draw. The nine stage $03 records have a zero byte here. | `83:DC32`, `83:DC34` |
| Metal Wing direct page | +$0C | 2 | Optional address of the five-byte placement in WRAM bank $7E. Some exits clear its claim byte before clearing this slot. | `82:838B`, `82:8394` |
| Metal Wing direct page | +$0F | 1 | The sign bit of this sequence marker selects substate four, without a speed comparison on the changeover dispatch. | `83:DC72`, `83:DC74` |
| Metal Wing direct page | +$11 | 1 | Rebuilt each live dispatch from $7F:8356 OR $40. A positive incoming result then clears bits $0E. | `83:DBF8`, `83:DBFE`, `83:DC1A` |
| Metal Wing direct page | +$12 | 1 | Presentation selector initialized to four. | `83:DBBB` |
| Metal Wing direct page | +$1A | 2 | Signed 8.8 horizontal speed. Its starting value is $0480, its acceleration cap $0680 and its falling floor $0200. Both stored limits follow displacement. | `83:DBE0`, `83:DC92`, `83:DC96`, `83:DCC1`, `83:DD22`, `83:DD26` |
| Metal Wing direct page | +$1C | 2 | Signed 8.8 vertical speed, initialized to zero. Vertical speed is positive upward in the original engine. | `83:DBE2`, `83:DD19` |
| Metal Wing direct page | +$1E | 1 | Unsigned vertical decrement, zeroed by the initial word store and set to $10 during fall. | `83:DBE4`, `83:DCFA` |
| Metal Wing direct page | +$1F | 1 | Horizontal acceleration magnitude. Braking subtracts four, acceleration adds 64 and falling subtracts 16 subpixels per update. | `83:DBE4`, `83:DCA9`, `83:DC6A`, `83:DCF6` |
| Metal Wing direct page | +$20 | 2 | Two-byte hitbox reference $D0BE in the expected $86 data bank. | `83:DBDB` |
| Metal Wing direct page | +$26 | 1 | Contact damage three. | `83:DBC9` |
| Metal Wing direct page | +$27 | 1 | Initial health two. | `83:DBC1` |
| Metal Wing direct page | +$28 | 1 | Row index one replaces the common initializer's default before any live attack check. | `83:DBC5` |
| Metal Wing direct page | +$29 | 2 | Signed X and Y probe displacements of sixteen pixels each, used before moving the falling body. | `83:DCFE`, `83:DD02`, `83:DD0D` |
| Metal Wing direct page | +$33 | 1 | Cruise countdown. Entry assigns one or an even value from 60 to 186 and decrements in the same dispatch. A cap does not write it, but clears the latch that controls its next reload. | `83:DC3F`, `83:DC47`, `83:DC98` |
| Low RAM | $0C26 | 1 | Bit $20 is the cart contact condition sampled at admission. | `83:DBAE`, `83:DBB1`, `88:9823`, `88:985D` |
| Low RAM | $0B9C | 1 | Only global phase zero modulo eight may allocate a smoke effect. | `83:DD38`, `83:DD3B` |
| Regular enemy pool | $0E68 | 960 | Fifteen $40-byte records below $1228, searched by the first word and ID. Y counts two bytes for every non-self match. | `84:A1D5`, `84:A1D8`, `84:A1F3`, `84:A1F9`, `84:A1FD` |
| Stage $03 event stream | $85:8A0B | 1203 | 110 occupied columns and 156 seven-byte records precede the repeated-column terminator. The nine type-three ID $35 records have zero-based indices 55, 58, 64, 68, 77, 79, 86, 93 and 104, all with source parameter zero. | `80:DB9D`, `80:DD87`, `80:DD90` |
| Stage $03 first Metal Wing record | $85:8BB2 | 7 | Index 55, integer position (2792,2416) and parameter zero. Its five-byte WRAM placement begins at $7E:FB15 using $FA02 + 55 times five. | `80:DD87`, `80:DD90`, `80:DD96`, `80:DDA7` |
| Cart direct page | +$2C | 1 | Bit zero of the updated cart contact byte controls whether the shared flag is set after clearing. Equality with the prior contact byte separately gates horizontal carry. | `88:9801`, `88:9807`, `88:9826`, `88:982C` |
| Metal Wing direct page | +$13 | 1 | Remaining sequence updates. Selector two loads six unmarked two-update records, then the high marker. The next call to $83:DC72 changes the substate before the limit check can run. | `84:8EEE`, `84:8F3E`, `83:DC72` |
| Metal Wing direct page | +$16 | 1 | Sequence-set selector $57 at the stage's normal data-bank mapping. | `82:828D`, `84:8F0E` |
| ROM data bank $86 | $EF39 | 2 | Row one offset $0046 relative to $EF37. The effective row at $EF7D matches the 30 bytes in X1EnemyDamageData.Common. The supported columns are a managed comparison range, not a native bounds check. | `84:9E23`, `84:9E25`, `84:9E29`, `84:9E40` |
| Absolute low RAM | $0004 | 1 | Interaction result returned in A. Zero skips the hit mask, one takes the positive branch and $FF requests the first burst and the transition to falling. | `84:9E3A`, `84:9E55`, `84:9E98`, `84:9EC0`, `84:9EE3` |
| Small-effect direct page | +$0B | 1 | The wing explicitly clears the variant. This selects a stationary sequence without the optional moving branch or any follow-parent dereference in this path. | `83:DD4D`, `81:F00E`, `81:F018`, `81:F03F` |
| Presentation queue | $09E0 | 64 | Up to 32 two-byte slot addresses, counted by $00EA. A post-impact queue insertion does not itself prove visible output. | `82:8135`, `82:813A`, `82:8141`, `82:8146` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F95D` | `D0 FA` | `80` | `80:FAD0` | `80:D55A` | The table uses hexadecimal ID $35, decimal 53. At offset $6A the little-endian word points to the Metal Wing stub. |
| `80:FAD1` | `9B DB 83` | encoded | `83:DB9B` | `80:FAD0` | Long call to the Metal Wing primary dispatcher. |
| `83:DBA0` | `A6 DB` | `83` | `83:DBA6` | `83:DB9D` | Admission at primary byte offset $00. |
| `83:DBA2` | `EE DB` | `83` | `83:DBEE` | `83:DB9D` | Live flight at primary byte offset $02. |
| `83:DBA4` | `D6 DC` | `83` | `83:DCD6` | `83:DB9D` | Falling body at primary byte offset $04. |
| `83:DBA7` | `D0 A1 84` | encoded | `84:A1D0` | `83:DBA6` | Search the fifteen regular enemy slots for this ID. |
| `83:DBB6` | `7D 82 82` | encoded | `82:827D` | `83:DBB5` | Install shared initialization data for unmodified type $35. |
| `83:DBD5` | `87 83 82` | encoded | `82:8387` | `83:DBD4` | Rejected admission can make the placement available again. |
| `83:DBEB` | `07 8F 84` | encoded | `84:8F07` | `83:DBEA` | Set sequence two and return through the stub. |
| `83:DC24` | `2A DC` | `83` | `83:DC2A` | `83:DC02` | Cruise at flight byte offset $00. |
| `83:DC26` | `59 DC` | `83` | `83:DC59` | `83:DC02` | Acceleration at flight byte offset $02. |
| `83:DC28` | `A1 DC` | `83` | `83:DCA1` | `83:DC02` | Braking at flight byte offset $04. |
| `83:DC5E` | `64 DC` | `83` | `83:DC64` | `83:DC5B` | Initialize acceleration at offset $00. |
| `83:DC60` | `72 DC` | `83` | `83:DC72` | `83:DC5B` | Wait for the sequence marker at offset $02. |
| `83:DC62` | `89 DC` | `83` | `83:DC89` | `83:DC5B` | Apply the post-motion speed limit at offset $04. |
| `83:DBEF` | `6E 80 82` | encoded | `82:806E` | `83:DBEE` | Wider pre-motion culling check. |
| `83:DBF5` | `87 83 82` | encoded | `82:8387` | `83:DBF4` | Live camera exit can rearm a placement. |
| `83:DC06` | `43 9B 84` | encoded | `84:9B43` | `83:DC05` | Attack collision result tested with BEQ and BPL. |
| `83:DC0E` | `AB A4 84` | encoded | `84:A4AB` | `83:DC0D` | First burst request after a negative attack result. |
| `83:DC37` | `86 90 84` | encoded | `84:9086` | `83:DC36` | One generator call when parameter bit 7 is clear and the setup latch is zero. |
| `83:DC4E` | `F1 86` | `83` | `83:86F1` | `83:DC4D` | Switch to braking and clear the byte substate. |
| `83:DCCD` | `F1 86` | `83` | `83:86F1` | `83:DCCC` | Switch to acceleration and clear the byte substate. |
| `83:DC81` | `95 81 82` | encoded | `82:8195` | `83:DC80` | Uncapped acceleration and displacement. |
| `83:DC8A` | `95 81 82` | encoded | `82:8195` | `83:DC89` | Same displacement with a later cap test. |
| `83:DCB2` | `74 81 82` | encoded | `82:8174` | `83:DCB1` | Decrement stored velocities and move. |
| `83:DCEA` | `F0 DC` | `83` | `83:DCF0` | `83:DCE2` | Initialize falling at fall offset $00. |
| `83:DCEC` | `0A DD` | `83` | `83:DD0A` | `83:DCE2` | Continue falling at fall offset $02. |
| `83:DCEE` | `2F DD` | `83` | `83:DD2F` | `83:DCE2` | Handle pending impact at fall offset $04. |
| `83:DCD7` | `6E 80 82` | encoded | `82:806E` | `83:DCD6` | Cull before falling, including before an impact handler. |
| `83:DCDD` | `98 83 82` | encoded | `82:8398` | `83:DCDC` | Falling camera exit bypasses the placement write at $82:8394. |
| `83:DCE6` | `B4 80 82` | encoded | `82:80B4` | `83:DCE5` | Presentation service after each in-bounds fall handler. |
| `83:DD0B` | `38 DD` | `83` | `83:DD38` | `83:DD0A` | Periodic smoke request. |
| `83:DD0E` | `A0 90 84` | encoded | `84:90A0` | `83:DD0D` | Point-probe collision code at the pre-motion position. |
| `83:DD1A` | `74 81 82` | encoded | `82:8174` | `83:DD19` | Subtract both acceleration bytes and integrate before applying a horizontal floor. |
| `83:DD30` | `AB A4 84` | encoded | `84:A4AB` | `83:DD2F` | Second burst when impact survives the next camera test. |
| `83:DD34` | `87 83 82` | encoded | `82:8387` | `83:DD33` | Final impact uses the placement-rearming entry. |
| `83:DD40` | `D3 82 82` | encoded | `82:82D3` | `83:DD3F` | First-free small-effect allocation. |
| `83:DD53` | `86 90 84` | encoded | `84:9086` | `83:DD52` | A successful smoke reservation consumes one random value. |
| `85:82C8` | `0B 8A` | `85` | `85:8A0B` | `80:DB9D` | Stage three stream starts at $85:8A0B. Parsing through the repeated column byte reaches $85:8EBE, the next directory entry's target. |
| `80:F949` | `9E FA` | `80` | `80:FA9E` | `80:D55A` | Cart ID $2B uses byte offset $56 of the regular table. The wing's admission test consumes its shared flag. |
| `80:FA9F` | `BA 97 88` | encoded | `88:97BA` | `80:FA9E` | Long target of the cart trampoline. |
| `88:97C1` | `F7 97` | `88` | `88:97F7` | `88:97BC` | Active cart offset two reads the second bank-$88 word at $97BF + 2. |
| `AF:A105` | `D3 C9 AF` | encoded | `AF:C9D3` | `84:8F1C` | The selector $57 consumes a three-byte entry in $AF:A000. The separate bank read at $84:8F24 completes the address. |
| `83:DC6F` | `07 8F 84` | encoded | `84:8F07` | `83:DC6E` | Select acceleration sequence two. |
| `83:DC7D` | `07 8F 84` | encoded | `84:8F07` | `83:DC7C` | Switch back to sequence zero when the negative marker is observed. |
| `83:DD07` | `07 8F 84` | encoded | `84:8F07` | `83:DD06` | Falling setup selects sequence three. |
| `80:F3E1` | `84 F4` | `80` | `80:F484` | `80:D36F` | Word selected by effect type $09 at $80:F3CF plus $12. |
| `80:F485` | `F1 EF 81` | encoded | `81:EFF1` | `80:F484` | Long call to the shared effect controller used by the wing's variant-zero smoke. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Selector four uses the third program-bank word after $82:80EA. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Normal enemy traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First regular enemy base is $0E68.
80:D505  16   8   TCD               ; Select the slot as direct page.
80:D506  16   8   SEP #$30          ; Use byte accumulator and indices for dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip an inactive low byte.
80:D50C   8   8   JSR $D546         ; Ordinary dispatch snapshots integer position first.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Each slot occupies $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Before $1228 there are fifteen slots.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D51D

Restricted enemy traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68        ; Use the same base as normal traversal.
80:D522  16   8   TCD
80:D523  16   8   SEP #$30
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538      ; Zero active byte skips work.
80:D529   8   8   BPL $80:D530      ; Positive active bytes bypass the type handler on the restricted pass.
80:D52B   8   8   JSR $D550         ; Only negative active bytes enter the shared tail without copying integer position.
80:D52E   8   8   BRA $80:D538      ; Continue at the next-slot calculation.
```

### 80:D546

Resolve the regular enemy ID in program bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save previous integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save previous integer Y.
80:D550  16   8   SEP #$20          ; The restricted entry joins here.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the high presentation flag before type dispatch.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the current ID in byte mode. $35 gives offset $6A.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the word at $80:F8F3 plus this offset. The bank-$80 stub returns to the originating slot loop.
```

### 80:FAD0

Metal Wing trampoline.

```asm
; Source    M   X   Instruction       Interpretation
80:FAD0   8   8   JSL $83DB9B       ; Enter the controller in bank $83 with D still pointing to the enemy slot.
80:FAD4   8   8   RTS               ; Return to the slot sweep.
```

### 83:DB9B

Primary states use even byte offsets.

```asm
; Source    M   X   Instruction       Interpretation
83:DB9B   8   8   LDX $01           ; Read the primary state with X8 from the enemy traversal.
83:DB9D   8   8   JMP ($DBA0,X)     ; Jump through three words in the current program bank. The first handler starts immediately after the word at $DBA4.
```

### 83:DBA6

Validate slot pressure, the shared cart flag and player X in that order.

```asm
; Source    M   X   Instruction       Interpretation
83:DBA6   8   8   JSL $84A1D0       ; Count occupied regular records with this ID, excluding the caller. Y is a byte length.
83:DBAA   8   8   CPY #$0A          ; Ten bytes represent five others.
83:DBAC   8   8   BCS $83:DBD4      ; Unsigned Y at least ten rejects admission before setup.
83:DBAE   8   8   LDA $0C26         ; Read the shared player byte written by the cart.
83:DBB1   8   8   BIT #$20
83:DBB3   8   8   BEQ $83:DBD4      ; Bit $20 clear rejects admission. No deck geometry is recomputed here.
83:DBB5   8   8   JSL $82827D       ; The shared initializer selects primary state two and loads type information before the X test.
83:DBB9   8   8   LDA #$04
83:DBBB   8   8   STA $12           ; Set the presentation selector to four.
83:DBBD   8   8   STZ $2F           ; Clear the local byte at +$2F.
83:DBBF   8   8   LDA #$02
83:DBC1   8   8   STA $27           ; Start with two health points.
83:DBC3   8   8   LDA #$01
83:DBC5   8   8   STA $28           ; Select interaction row one.
83:DBC7   8   8   LDA #$03
83:DBC9   8   8   STA $26           ; Contact damage starts at three.
83:DBCB   8   8   REP #$20
83:DBCD  16   8   LDA $0BAD
83:DBD0  16   8   CMP $05           ; Compare integer player X against the wing's integer X as 16-bit words.
83:DBD2  16   8   BCC $83:DBD8      ; Only unsigned player X strictly below the wing reaches accepted setup.
83:DBD4  16   8   JML $828387       ; All three failures use the placement-rearm entry. The first two enter with M8 and the last with M16. The long jump itself has the same width.
```

### 83:DBD8

Accepted initialization sets speed without flying this update.

```asm
; Source    M   X   Instruction       Interpretation
83:DBD8  16   8   LDA #$D0BE
83:DBDB  16   8   STA $20           ; Store the hitbox reference $D0BE.
83:DBDD  16   8   LDA #$0480
83:DBE0  16   8   STA $1A           ; Horizontal speed starts at $0480 in signed 8.8 units, 4.5 pixels per update.
83:DBE2  16   8   STZ $1C           ; Zero vertical speed.
83:DBE4  16   8   STZ $1E           ; The word store clears both the vertical and horizontal acceleration bytes.
83:DBE6  16   8   SEP #$20          ; Narrow the accumulator for the sequence selector.
83:DBE8   8   8   LDA #$02
83:DBEA   8   8   JML $848F07       ; Tail-call sequence setup with selector two. No flight step follows on this dispatch.
```

### 84:A1D0

The admission count uses the leading word rather than the low active byte alone.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000        ; Y starts at zero and counts bytes, two per other matching slot.
84:A1D5  16  16   LDX #$0E68        ; Examine the same fifteen regular enemy records.
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; Ignore a record only if its first word is zero.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare type against the caller's +$0A. There is no filter for flight or destruction state.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; Skip mismatched types.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Stage the matching address at absolute scratch $0000 plus Y.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Store the current direct page for the self check.
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; A self match leaves Y unchanged.
84:A1F5  16  16   INY               ; Two increments count another matching word.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Advance by $40 bytes.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Stop at the exclusive bound $1228.
84:A202  16  16   SEP #$30          ; Return to M8 and X8 before CPY.
84:A204   8   8   RTL
```

### 83:DBEE

The live camera test precedes movement.

```asm
; Source    M   X   Instruction       Interpretation
83:DBEE   8   8   JSL $82806E       ; Compare the current integer position against the expanded camera rectangle.
83:DBF2   8   8   BCC $83:DBF8      ; Carry clear reaches the live dispatch.
83:DBF4   8   8   JML $828387       ; Outside the rectangle, rearm a linked placement and clear the slot. The falling state uses a different entry.
```

### 83:DBF8

Move first, then handle the incoming attack result.

```asm
; Source    M   X   Instruction       Interpretation
83:DBF8   8   8   LDA $7F8356       ; Read the current attribute byte from a fixed long address.
83:DBFC   8   8   ORA #$40
83:DBFE   8   8   STA $11           ; Replace +$11 with that byte OR $40 for rightward facing.
83:DC00   8   8   LDX $02           ; Read the flight mode as an even byte offset.
83:DC02   8   8   JSR ($DC24,X)     ; Dispatch cruise, acceleration or braking. Each mode returns before attack testing.
83:DC05   8   8   JSL $849B43       ; Check the interaction result after the movement step.
83:DC09   8   8   BEQ $83:DC1C      ; Zero skips the attribute mask and goes directly to the common contact call.
83:DC0B   8   8   BPL $83:DC18      ; Positive result clears attribute bits at $83:DC18.
83:DC0D   8   8   JSL $84A4AB       ; Negative result requests the first burst immediately.
83:DC11   8   8   LDA #$04
83:DC13   8   8   STA $01           ; Enter primary offset four without moving the falling body yet.
83:DC15   8   8   STZ $02           ; Clear only +$02. This leaves the previous +$03 intact, but the falling dispatcher never reads it.
83:DC17   8   8   RTL               ; The lethal path returns before the normal contact and presentation calls.
```

### 83:DC18

Common live contact and presentation.

```asm
; Source    M   X   Instruction       Interpretation
83:DC18   8   8   LDA #$0E
83:DC1A   8   8   TRB $11           ; On a positive result clear bits $0E of +$11.
83:DC1C   8   8   JSL $849B03       ; Both zero and positive results reach the shared player contact check.
83:DC20   8   8   JML $8280B4       ; Tail-call the narrower presentation service.
```

### 83:DC2A

Cruise initialization and the exact timer-expiry path.

```asm
; Source    M   X   Instruction       Interpretation
83:DC2A   8   8   LDX $03
83:DC2C   8   8   BNE $83:DC47      ; Nonzero +$03 skips the random draw, timer load and sequence change.
83:DC2E   8   8   INC $03           ; Set the cruise initialization latch.
83:DC30   8   8   LDA #$01          ; Preload a one-count interval for the immediate branch.
83:DC32   8   8   LDX $0B
83:DC34   8   8   BMI $83:DC3F      ; Bit 7 of the parameter bypasses the random call. None of the nine reviewed stage placements sets it.
83:DC36   8   8   JSL $849086       ; Draw exactly once on first normal entry.
83:DC3A   8   8   AND #$7E          ; Retain bits 1 through 6 of the returned byte.
83:DC3C   8   8   CLC
83:DC3D   8   8   ADC #$3C
83:DC3F   8   8   STA $33           ; The normal duration is even, 60 through 186 inclusive.
83:DC41   8   8   LDA #$00
83:DC43   8   8   JSL $848F07       ; Select sequence zero.
83:DC47   8   8   DEC $33           ; Decrement before motion. After capped acceleration the zero setup byte causes a fresh timer load before this decrement.
83:DC49   8   8   BNE $83:DC50      ; Only a nonzero result moves and advances animation.
83:DC4B   8   8   LDA #$04
83:DC4D   8   8   JMP $86F1         ; Request braking through $83:86F1. Expiry skips movement and ordinary advancement.
```

### 83:DC50

Ordinary cruise movement.

```asm
; Source    M   X   Instruction       Interpretation
83:DC50   8   8   JSL $82823E       ; Apply stored horizontal speed without changing it.
83:DC54   8   8   JSL $848EEA       ; Advance the current sequence once.
83:DC58   8   8   RTS
```

### 83:DC59

Acceleration substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:DC59   8   8   LDX $03           ; Read the byte offset from +$03.
83:DC5B   8   8   JMP ($DC5E,X)     ; Three words precede the first handler. No local scaling or range check occurs.
```

### 83:DC64

Acceleration entry and the final uncapped step.

```asm
; Source    M   X   Instruction       Interpretation
83:DC64   8   8   LDA #$02
83:DC66   8   8   STA $03           ; Select substate two and fall through into its test.
83:DC68   8   8   LDA #$40
83:DC6A   8   8   STA $1F           ; Horizontal acceleration is $40 subpixels per update squared.
83:DC6C   8   8   LDA #$02
83:DC6E   8   8   JSL $848F07       ; Start sequence two.
83:DC72   8   8   LDA $0F
83:DC74   8   8   BPL $83:DC80      ; A clear marker bit skips the sequence switch but still moves.
83:DC76   8   8   LDA #$04
83:DC78   8   8   STA $03           ; A set marker selects substate four for a later dispatch.
83:DC7A   8   8   LDA #$00
83:DC7C   8   8   JSL $848F07       ; Switch to sequence zero before this update's movement.
83:DC80   8   8   JSL $828195       ; Add $40 and displace with the resulting speed. Even the marker transition has no limit check.
83:DC84   8   8   JSL $848EEA       ; Advance once, including the newly selected sequence zero.
83:DC88   8   8   RTS
```

### 83:DC89

Only direct entry at substate four can cap stored speed.

```asm
; Source    M   X   Instruction       Interpretation
83:DC89   8   8   JSL $828195       ; Apply acceleration and displacement before the comparison.
83:DC8D   8   8   REP #$20          ; Set M16 before the immediate limit and keep it through both stores on the overshoot path.
83:DC8F  16   8   LDA #$0680
83:DC92  16   8   CMP $1A           ; Compare unsigned $0680 against the resulting horizontal velocity word.
83:DC94  16   8   BCS $83:DC9A      ; Carry set includes equality. In that case acceleration continues.
83:DC96  16   8   STA $1A           ; On strict overshoot, replace the stored velocity with $0680 without undoing displacement.
83:DC98  16   8   STZ $02           ; M16 makes STZ $02 clear both the mode and the adjacent substate. The timer at +$33 is untouched.
83:DC9A  16   8   SEP #$20          ; Only here does SEP restore M8. The preceding STZ covers both state bytes.
83:DC9C   8   8   JSL $848EEA       ; Advance the sequence after the cap decision.
83:DCA0   8   8   RTS
```

### 83:DCA1

Brake, then test the new X position and speed.

```asm
; Source    M   X   Instruction       Interpretation
83:DCA1   8   8   LDX $03
83:DCA3   8   8   BNE $83:DCB1      ; A nonzero latch skips setup and still moves.
83:DCA5   8   8   INC $03           ; Latch the braking phase.
83:DCA7   8   8   LDA #$04
83:DCA9   8   8   STA $1F           ; Set the horizontal decrement to four subpixels.
83:DCAB   8   8   LDA #$01
83:DCAD   8   8   JSL $848F07       ; Select sequence one.
83:DCB1   8   8   JSL $828174       ; Subtract the horizontal decrement before displacing. The vertical acceleration byte is zero during flight.
83:DCB5   8   8   REP #$21          ; Set M16 and clear carry for a wrapping X minus 64.
83:DCB7  16   8   LDA $05
83:DCB9  16   8   ADC #$FFC0
83:DCBC  16   8   CMP $1E4D
83:DCBF  16   8   BCC $83:DCC8      ; The unsigned camera comparison can force acceleration immediately after movement.
83:DCC1  16   8   LDA $1A
83:DCC3  16   8   CMP #$0200
83:DCC6  16   8   BCS $83:DCCF      ; If stored speed is at least $0200, including equality, remain in braking when the camera condition did not fire.
83:DCC8  16   8   SEP #$20
83:DCCA   8   8   LDA #$02
83:DCCC   8   8   JMP $86F1         ; Otherwise request acceleration without ticking the old sequence.
```

### 83:DCCF

Braking continues.

```asm
; Source    M   X   Instruction       Interpretation
83:DCCF  16   8   SEP #$20
83:DCD1   8   8   JSL $848EEA       ; Advance only when the braking mode survives both tests.
83:DCD5   8   8   RTS
```

### 83:86F1

Shared byte-mode transition used by cruise and braking.

```asm
; Source    M   X   Instruction       Interpretation
83:86F1   8   8   STA $02           ; Write the next mode using the byte accumulator supplied by both callers.
83:86F3   8   8   STZ $03           ; Clear its setup latch explicitly. The exhausted cruise timer is not reset here.
83:86F5   8   8   RTS
```

### 83:DCD6

Falling cull bypasses the placement rearm.

```asm
; Source    M   X   Instruction       Interpretation
83:DCD6   8   8   JSL $82806E       ; Use the same pre-motion bounds check as live flight.
83:DCDA   8   8   BCC $83:DCE0      ; Carry clear permits the selected fall handler.
83:DCDC   8   8   JML $828398       ; Carry set goes directly to $82:8398. Even a queued impact can be discarded before its burst.
```

### 83:DCE0

Dispatch the falling body and always return through presentation.

```asm
; Source    M   X   Instruction       Interpretation
83:DCE0   8   8   LDX $02           ; Read the reused +$02 byte. No fall state dispatches through +$03.
83:DCE2   8   8   JSR ($DCEA,X)     ; Three program-bank words select initialization, motion or final impact.
83:DCE5   8   8   JSL $8280B4       ; Call presentation after every returned fall handler, even after impact has cleared the active word. The release helper can leave X16 on the impact path.
83:DCE9   8   8   RTL               ; Return to the enemy stub.
```

### 83:DCF0

Falling setup immediately enters the motion path.

```asm
; Source    M   X   Instruction       Interpretation
83:DCF0   8   8   LDA #$02
83:DCF2   8   8   STA $02           ; Select the continuing fall state for later dispatches.
83:DCF4   8   8   LDA #$10
83:DCF6   8   8   STA $1F           ; Horizontal decrement becomes 16 subpixels per update squared.
83:DCF8   8   8   LDA #$10
83:DCFA   8   8   STA $1E           ; Subtract 16 from upward-positive vertical speed each update.
83:DCFC   8   8   LDA #$10
83:DCFE   8   8   STA $29           ; Probe offset X is +16 pixels.
83:DD00   8   8   LDA #$10
83:DD02   8   8   STA $2A           ; Probe offset Y is +16 pixels.
83:DD04   8   8   LDA #$03
83:DD06   8   8   JSL $848F07       ; Set sequence three and fall through without waiting for a subsequent dispatch.
```

### 83:DD0A

Sample smoke and terrain before moving, even on the impact update.

```asm
; Source    M   X   Instruction       Interpretation
83:DD0A   8   8   JSR $DD38         ; Try the phase-gated smoke allocation first.
83:DD0D   8   8   JSL $8490A0       ; Sample the map at the current integer center plus the fixed offsets.
83:DD11   8   8   CMP #$34
83:DD13   8   8   BCC $83:DD19      ; Unsigned material values below $34 continue falling.
83:DD15   8   8   LDA #$04
83:DD17   8   8   STA $02           ; At or above $34 set fall offset four. The current dispatch still performs motion.
83:DD19   8   8   JSL $828174       ; Apply acceleration and displace with the resulting velocities.
83:DD1D   8   8   REP #$20
83:DD1F  16   8   LDA #$0200
83:DD22  16   8   CMP $1A           ; Compare unsigned $0200 against the horizontal speed word.
83:DD24  16   8   BCC $83:DD28      ; A larger stored speed skips the write.
83:DD26  16   8   STA $1A           ; At or below $0200 write the lower bound after displacement.
83:DD28  16   8   SEP #$20
83:DD2A   8   8   JSL $848EEA       ; Advance the sequence once, including the impact update.
83:DD2E   8   8   RTS
```

### 83:DD2F

Final impact and placement rearm.

```asm
; Source    M   X   Instruction       Interpretation
83:DD2F   8   8   JSL $84A4AB       ; Request the second burst at the position reached by the last motion step.
83:DD33   8   8   JSL $828387       ; Rearm the linked placement if it exists and clear the slot. This is a long call, allowing the enclosing handler to resume.
83:DD37   8   8   RTS               ; Return to $83:DCE5 with the slot already cleared.
```

### 83:DD38

Throttle smoke by global phase.

```asm
; Source    M   X   Instruction       Interpretation
83:DD38   8   8   LDA $0B9C         ; Read the global counter byte at $0B9C.
83:DD3B   8   8   AND #$07
83:DD3D   8   8   BNE $83:DD66      ; Only low three bits zero attempt a reservation.
83:DD3F   8   8   JSL $8282D3       ; Find a free $20-byte effect record. Returns M8 and X16.
```

### 83:DD43

Only a successful reservation consumes randomness.

```asm
; Source    M   X   Instruction       Interpretation
83:DD43   8  16   BNE $83:DD64      ; No vacancy skips both the effect and the random draw.
83:DD45   8  16   INC $0000,X       ; Increment the free slot to active byte one.
83:DD48   8  16   LDA #$09
83:DD4A   8  16   STA $000A,X       ; Install effect $09.
83:DD4D   8  16   STZ $000B,X       ; Clear the variant, selecting the unpropelled path. There is no owner-pointer write in this branch.
83:DD50   8  16   REP #$20          ; Use a word result for the position math.
83:DD52  16  16   JSL $849086       ; The generator preserves the caller's status and hence returns in M16 here.
83:DD56  16  16   AND #$000F        ; Retain only the low four bits, giving an integer offset from zero through fifteen.
83:DD59  16  16   CLC
83:DD5A  16  16   ADC $05
83:DD5C  16  16   STA $0005,X       ; Write the wing's pre-motion integer X plus that offset.
83:DD5F  16  16   LDA $08
83:DD61  16  16   STA $0008,X       ; Copy pre-motion integer Y. Neither store changes an effect fraction byte.
83:DD64  16  16   SEP #$30          ; Restore byte widths after either allocation outcome.
83:DD66   8   8   RTS               ; Off-phase calls bypass the allocator and return here with both widths already eight.
```

### 82:8387

Placement-sensitive release entry.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20          ; Narrow A first, also handling the rejected 16-bit X-coordinate comparison.
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Read the placement link into a 16-bit index.
82:838D   8  16   BEQ $82:8398      ; A zero link jumps to slot cleanup.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Select WRAM bank $7E.
82:8394   8  16   STZ $0000,X       ; Clear the pointed claim byte, allowing later admission when a scanner revisits it.
82:8397   8  16   PLB               ; Restore the data bank and continue with the shared cleanup.
```

### 82:8398

Shared release clears three words only.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear +$00 and +$01. The next allocation can reuse this slot.
82:839C  16  16   STZ $02           ; Clear +$02 and +$03 together.
82:839E  16  16   STZ $0E           ; Clear +$0E and +$0F. The placement link at +$0C is outside this write.
82:83A0  16  16   SEP #$20          ; Narrow A only. The rearm entry retains its 16-bit index setting.
82:83A2   8  16   RTL
```

### 82:806E

Expanded pre-dispatch camera test.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera X from integer position.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Unsigned relative X plus 64 at least 384 returns with carry set.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera Y after X passes.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Unsigned relative Y plus 64 at least 352 sets carry on this path.
82:808C  16   8   SEP #$20          ; Narrow A without changing carry.
82:808E   8   8   RTL
```

### 80:DB90

Locate the stage $03 event stream.

```asm
; Source    M   X   Instruction       Interpretation
80:DB90  16   8   SEP #$30          ; Narrow the accumulator and indices for stage selection.
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Load data bank $85.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; Two bytes per stage. Stage three indexes the directory at byte offset six.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Read the bank-relative word at $85:82C8 for stage $03.
80:DBA0  16   8   STA $10           ; Save the stream base for the column parser.
```

### 80:DD87

Transfer the native placement fields to a newly admitted record.

```asm
; Source    M   X   Instruction       Interpretation
80:DD87   8  16   LDA ($18),Y       ; With DBR $85 and Y = 3, read the event ID from the current seven-byte header.
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Copy ID $35 to +$0A for the wing.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Copy the source parameter at offset four to +$0B. This is separate from packed X flags.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Write low X.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Keep only the five position bits from the high X byte.
80:DD9D   8  16   STA $0006,X       ; Write the upper X bits without changing the fraction.
80:DDA0   8  16   INC $0000,X       ; The allocated slot begins with active byte one.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Write the WRAM placement link at +$0C for possible later rearming.
```

### 80:FA9E

Resolve the related cart writer through the same regular pool.

```asm
; Source    M   X   Instruction       Interpretation
80:FA9E   8   8   JSL $8897BA       ; The controller producing the rider bit is also a regular enemy-table entry.
80:FAA2   8   8   RTS               ; Return to the same ascending scan used by the wing.
```

### 88:97BA

Select the cart's active branch.

```asm
; Source    M   X   Instruction       Interpretation
88:97BA   8   8   LDX $01           ; Read the cart primary offset with both widths set to eight.
88:97BC   8   8   JMP ($97BF,X)     ; Offset two routes to the branch that updates the wing's admission flag.
```

### 88:97F7

A culled cart skips the reviewed rider-bit update.

```asm
; Source    M   X   Instruction       Interpretation
88:97F7   8   8   JSL $82806E       ; The camera test occurs before the rider-bit write.
88:97FB   8   8   BCC $88:9801      ; Only an in-range cart reaches this live path.
88:97FD   8   8   JML $828387       ; A rejected cart goes to the placement-rearm entry.
```

### 88:9801

Cart contact updates the admission flag in shared player memory.

```asm
; Source    M   X   Instruction       Interpretation
88:9801   8   8   LDA $2C
88:9803   8   8   STA $38           ; Save the previous contact byte at +$38.
88:9805   8   8   LDA #$80
88:9807   8   8   STA $2C           ; Initialize the current byte to $80 before the cart's movement work.
88:9809   8   8   LDA $11
88:980B   8   8   AND #$3F
88:980D   8   8   ORA $33
88:980F   8   8   STA $11           ; Combine the saved flags for this update.
88:9811   8   8   JSR $9A97         ; Process the cart's local movement preparation.
88:9814   8   8   JSL $82D7D0       ; Run the shared cart service.
88:9818   8   8   LDX $02
88:981A   8   8   JSR ($988B,X)     ; Dispatch the cart's current mode.
88:981D   8   8   JSL $8491BE       ; Resolve contact before changing the shared rider bit.
88:9821   8   8   LDA #$20
88:9823   8   8   TRB $0C26         ; Clear bit $20 of absolute $0C26 unconditionally on this path.
88:9826   8   8   LDA $2C
88:9828   8   8   BIT #$01
88:982A   8   8   BEQ $88:9867      ; If current cart +$2C bit zero is clear, skip the later set.
88:982C   8   8   CMP $38
88:982E   8   8   REP #$20
88:9830  16   8   BNE $88:9843      ; A changed contact byte skips horizontal carry but still reaches the rider-bit set.
88:9832  16   8   LDA $1A
88:9834  16   8   STA $0C21         ; On equal contact bytes, store the cart speed for the player.
88:9837  16   8   LDA $05
88:9839  16   8   SEC
88:983A  16   8   SBC $22
88:983C  16   8   CLC
88:983D  16   8   ADC $0BAD
88:9840  16   8   STA $0BAD         ; Add the cart's integer X delta to player X.
88:9843  16   8   LDA $08
88:9845  16   8   SEC
88:9846  16   8   SBC $24
88:9848  16   8   CLC
88:9849  16   8   ADC $0BB0
88:984C  16   8   STA $0BB0         ; Add the integer Y delta for either contact history.
88:984F  16   8   SEP #$20
88:9851   8   8   LDA $1F9D
88:9854   8   8   BPL $88:985B      ; A nonnegative flag skips the extra player-byte mask.
88:9856   8   8   LDA #$0C
88:9858   8   8   TSB $0BD4         ; Set additional player flags on the negative branch.
88:985B   8   8   LDA #$20
88:985D   8   8   TSB $0C26         ; Set bit $20 for the wing's later admission test.
88:9860   8   8   LDA $0F
88:9862   8   8   AND #$01
88:9864   8   8   STA $0BC1         ; Copy the low sequence flag to the player byte.
```

### 82:827D

Shared setup maps the wing's type to sequence and attribute indices.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set primary state to two before the later unsigned X comparison.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Default interaction row three is temporary. The wing overrides it at $83:DBC5.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; Decrement type then double it. $35 therefore uses byte offset $68.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; With the standard $86 data bank, $86:A64C contains sequence set $57.
82:828D   8   8   STA $16           ; Publish the set index in +$16.
82:828F   8   8   LDA $A5E5,X       ; The following attribute index is $56, explaining the later fixed read at $7F:8356.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Initialize +$18 from the first indexed table.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Initialize the flags from the second table.
82:829F   8   8   STZ $30           ; Clear the interaction gate.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear horizontal speed before the wing supplies $0480.
82:82A5  16   8   STZ $1C           ; Clear vertical speed.
82:82A7  16   8   STZ $1E           ; Clear both acceleration bytes.
82:82A9  16   8   SEP #$20          ; Return in byte mode.
82:82AB   8   8   RTL
```

### 84:8F07

Sequence pointer arithmetic for set $57.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the requested sequence index for the second lookup.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Use only the low byte of +$16.
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Form three times the set index.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read the pointer's low word at $AF:A105 for $57.
84:8F20  16  16   STA $14           ; Use +$14 as the temporary low word.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Read the bank at $AF:A107, yielding base $AF:C9D3.
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Install the selected bank for relative lookup.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double the sequence number, yielding byte offsets 0, 2, 4 or 6 for the wing.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Resolve the relative word for this sequence.
84:8F36  16  16   ADC $14           ; Add the low base. Selectors 0 through 3 point to $AF:C9DB, $AF:CA01, $AF:CA3C and $AF:CA53.
```

### 84:8F38

Read sequence duration and control bits.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Store the low word of the resulting record address. Initial selection reaches this point with X16, and advancement can enter with X8.
84:8F3A  16  16   SEP #$30          ; Narrow both widths.
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Record byte zero becomes the countdown.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Record byte one becomes the marker at +$0F tested during acceleration.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Copy the remaining record byte.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set high bit at +$17.
84:8F4F   8   8   PLB               ; Restore the caller's data bank.
84:8F50   8   8   PLP               ; Restore the original register widths before RTL.
```

### 84:8F51

Return from selection or advancement.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; The wing's sequence calls use M8 and X8.
```

### 84:8EEA

Marker visibility follows the decrement and record change.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the current duration.
84:8EF0   8   8   BNE $84:8F4F      ; If nonzero keep the old marker.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use data bank $AF for these record streams.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Step by three bytes on expiration.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; If the prior marker is clear, load the next record directly. The first six records of selector two consume twelve advances before the high bit appears.
84:8F01  16   8   STA $14           ; For a marked record read a relative continuation.
84:8F03  16   8   ADC ($14)
84:8F05  16   8   BRA $84:8F38      ; Rejoin the common record reader.
```

### 82:8174

Braking and falling subtract two independent unsigned byte accelerations.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Zero-extend the vertical acceleration.
82:817D  16   8   SBC $1C           ; Subtract the previous vertical speed, then negate the word.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; The stored result is old VY minus +$1E, modulo 65536.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Zero-extend the horizontal acceleration.
82:818B  16   8   SBC $1A           ; Subtract the previous horizontal speed, then negate the word.
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; This gives old VX minus +$1F.
82:8193  16   8   BRA $82:820B      ; Integrate the two new speeds immediately.
```

### 82:8195

Acceleration differs at the horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
82:8195   8   8   PHP
82:8196   8   8   REP #$20
82:8198  16   8   SEC
82:8199  16   8   LDA $1E
82:819B  16   8   AND #$00FF
82:819E  16   8   SBC $1C           ; Apply the same vertical subtraction, with zero acceleration during live flight.
82:81A0  16   8   EOR #$FFFF
82:81A3  16   8   INC A
82:81A4  16   8   STA $1C           ; Store the vertical result.
82:81A6  16   8   CLC
82:81A7  16   8   LDA $1F
82:81A9  16   8   AND #$00FF        ; Read +$1F as an unsigned magnitude.
82:81AC  16   8   ADC $1A           ; Add the magnitude directly to VX.
82:81AE  16   8   STA $1A           ; Save VX before checking the limit in the caller.
82:81B0  16   8   BRA $82:820B      ; Continue into the same position update.
```

### 82:820B

The shared integrator writes position before the wing clamps velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Update fractional X and its low integer byte by adding VX.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Sign-extend a negative horizontal velocity into the high byte.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Commit the high X byte with carry.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the upward-positive VY.
82:8227  16   8   STA $07           ; Commit fractional Y and its low integer byte.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Apply sign extension for negative VY.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Commit high Y after borrow.
82:823C   8   8   PLP               ; Restore the original status. Both wing callers entered with byte accumulator and indices.
```

### 82:823D

Complete the movement call.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return after the position has changed.
```

### 84:9B43

Incoming attack scan reached from live Metal Wing.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Keep only seven health bits before testing eligibility.
84:9B4B   8  16   BEQ $84:9B79      ; Zero remaining health selects the no-hit exit.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; An active interaction gate also prevents the search.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; A zero +$0E bypasses the attack loop.
84:9B55   8  16   LDX #$1228        ; Begin at the first attack record.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip inactive attacks.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip attacks with nonzero +$30.
84:9B64   8  16   JSL $849C0E       ; Check collision with the candidate in X.
84:9B68   8  16   BCC $84:9B6D      ; Carry clear advances to the next candidate.
84:9B6A   8  16   JMP $9E10         ; The first accepted collision reaches the row lookup.
```

### 84:9B6D

Attack record loop and zero return.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance by $40 bytes.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Eight records fit from $1228 to the exclusive bound $1428.
84:9B79  16  16   SEP #$30          ; Narrow both widths on the no-hit return.
84:9B7B   8   8   LDA #$00          ; Return A = 0, selecting the BEQ at $83:DC09.
84:9B7D   8   8   RTL
```

### 84:9E10

Use Metal Wing's row one to index the attack column.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the attacking slot base.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Scratch $0000 contains the low byte of attack +$0A, zero extended.
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the target's row selector. The wing's +$28 equals one.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Under DBR $86 this reads relative offset $0046 at $86:EF39.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the attack column to that offset, with no local bound check.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005         ; Clear the extra result byte.
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Store the attack index.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004         ; Default result is positive one.
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; The effective row begins at $86:EF7D. All 30 checked entries have bit 7 clear.
84:9E43   8  16   BPL $84:9E53      ; The reviewed columns therefore take the nonnegative branch.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; The alternative calls through a special-case word table. No reviewed row-one entry selects it.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4      ; Continue to the common result tail.
```

### 84:9E53

Separate a zero row entry from a positive amount.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58      ; A nonzero amount retains the initial positive result.
84:9E55   8  16   STZ $0004         ; A zero amount clears the result byte. The inspected row has zero at column $11.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63      ; Column $19 enters the additional service.
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; Only $19 and $1A take that service before subtraction.
```

### 84:9E69

Apply the unsigned attack amount to seven-bit health.

```asm
; Source    M   X   Instruction       Interpretation
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the row byte after SEC. With two starting HP and the verified entries, BMI also catches an underflow.
84:9E71   8  16   BMI $84:9E94      ; A negative result reaches depletion.
84:9E73   8  16   BEQ $84:9E94      ; An exact zero also reaches depletion.
84:9E75   8  16   STA $27           ; Otherwise save remaining HP.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2       ; Call the shared service before writing attacker state.
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Set attack primary state eight.
84:9E82   8  16   STZ $0002,X       ; Clear attack mode.
84:9E85   8  16   STZ $0003,X       ; Clear attack substate.
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; Attack type $1D skips the following increment.
84:9E8F   8  16   INC $0030,X       ; Increment the other attack's interaction gate.
84:9E92   8  16   BRA $84:9EA0      ; Join the common target flag path.
```

### 84:9E94

Depletion supplies the negative result consumed by the wing.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Zero the target's health byte.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Store $FF as the negative attack result.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Write attack primary state six.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Set the target health byte's high flag even when the low health bits are zero.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B         ; Reset the direction byte.
84:9EA9   8  16   LDY $001A,X
84:9EAC   8  16   BEQ $84:9EB7      ; Without horizontal attack speed compare the integer X words instead.
84:9EAE   8  16   BPL $84:9EC0      ; Positive velocity skips the flag write.
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Set the direction bit on the negative path.
84:9EB5   8  16   BRA $84:9EC0      ; Join the common exit.
```

### 84:9EB7

Zero-speed direction tie.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; Compare attack X with the target's integer X.
84:9EBC   8  16   BCC $84:9EC0      ; A smaller unsigned X preserves the zero direction flag.
84:9EBE   8  16   BRA $84:9EB0      ; Equality and larger X reach the set-bit path.
```

### 84:9EC0

Restore the signed result immediately before returning.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA               ; Push the result byte before effect processing.
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA               ; Preserve the additional flag separately.
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Request the shared hit effect.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Copy the first result word to the attack record.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Copy the second word.
84:9EDC  16  16   SEP #$30          ; Return to M8 and X8 before restoring the status bytes.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3      ; A zero extra flag bypasses the overflow-bit set.
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA               ; The final PLA supplies zero, positive or negative flags for $83:DC09 and $83:DC0B.
84:9EE4   8   8   RTL
```

### 82:82D3

Smoke uses a separate 31-slot first-free search.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; First effect record is $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; The first zero leading word takes the shared success exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Effect slots use $20 bytes, half a regular enemy's stride.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop at the exclusive bound $1D08.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; No slot returns A = 1 with Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Successful effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z without narrowing X. The caller may now activate the record addressed by X.
82:833D   8  16   RTL
```

### 80:D35B

Follow the wing's effect ID through its own type table.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at the pool used by the allocator.
80:D360  16   8   TCD               ; Each small effect becomes the active direct page.
80:D361  16   8   SEP #$30          ; Restore M8 and X8 before inspecting the record.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Inactive entries bypass dispatch.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the high presentation flag.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the type. The wing supplies nine, yielding byte offset $12.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Read the word at $80:F3E1 for the $09 effect.
```

### 80:F484

Small effect $09 trampoline.

```asm
; Source    M   X   Instruction       Interpretation
80:F484   8   8   JSL $81EFF1       ; The smoke uses a different table and controller from the parent.
80:F488   8   8   RTS               ; Return to the small-effect sweep.
```

### 81:EFF1

Only the stationary smoke path is selected by the wing.

```asm
; Source    M   X   Instruction       Interpretation
81:EFF1   8   8   LDA $01
81:EFF3   8   8   BNE $81:F03B      ; An already initialized record skips setup.
81:EFF5   8   8   INC $01           ; Set its primary state to one.
81:EFF7   8   8   STZ $18           ; Clear +$18.
81:EFF9   8   8   LDA $0BB9
81:EFFC   8   8   AND #$30
81:EFFE   8   8   ORA #$04
81:F000   8   8   STA $11           ; Save flags derived from the global attribute bits.
81:F002   8   8   LDA #$17
81:F004   8   8   STA $16           ; Select sequence set $17.
81:F006   8   8   LDA #$FF
81:F008   8   8   STA $12           ; Set the presentation selector to $FF.
81:F00A   8   8   LDA #$78
81:F00C   8   8   STA $1E           ; Store $78 at +$1E.
81:F00E   8   8   LDA $0B
81:F010   8   8   AND #$7F
81:F012   8   8   JSL $848F07       ; Use the low seven bits of the variant as a sequence number, zero here.
81:F016   8   8   LDA $0B
81:F018   8   8   BPL $81:F03B      ; The zero variant branches over the separate velocity setup.
```

### 81:F03B

The stationary branch ticks its sequence and checks completion.

```asm
; Source    M   X   Instruction       Interpretation
81:F03B   8   8   JSL $848EEA       ; Advance on the initialization dispatch as well.
81:F03F   8   8   LDA $0B
81:F041   8   8   BMI $81:F05B      ; Only a negative variant enters the moving path, which this wing does not supply.
81:F043   8   8   LDA $0F
81:F045   8   8   BPL $81:F057      ; Before the last marker, present without changing position.
81:F047   8   8   LDA $13
81:F049   8   8   CMP #$01
81:F04B   8   8   BEQ $81:F053      ; On the marked record with one count remaining, release the effect.
81:F04D   8   8   BRA $81:F057      ; Otherwise continue presentation.
```

### 81:F053

Stationary effect expires.

```asm
; Source    M   X   Instruction       Interpretation
81:F053   8   8   JML $828398       ; Clear the effect slot directly without a placement lookup.
```

### 81:F057

Present the stationary effect.

```asm
; Source    M   X   Instruction       Interpretation
81:F057   8   8   JML $8280B4       ; Tail-call the shared presentation check.
```

### 82:80B4

A surviving camera check and a presentation request have different bounds.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8  16   REP #$20          ; Following final impact X can still be 16-bit. No index-dependent operand precedes SEP #$30 on acceptance.
82:80B6  16  16   SEC
82:80B7  16  16   LDA $05
82:80B9  16  16   SBC $1E4D
82:80BC  16  16   CLC
82:80BD  16  16   ADC #$0020
82:80C0  16  16   CMP #$0140
82:80C3  16  16   BCS $82:80D4      ; Reject unsigned relative X plus 32 at least 320.
82:80C5  16  16   SEC
82:80C6  16  16   LDA $08
82:80C8  16  16   SBC $1E50
82:80CB  16  16   CLC
82:80CC  16  16   ADC #$0010
82:80CF  16  16   CMP #$0100
82:80D2  16  16   BCC $82:80D9      ; An in-range relative Y plus 16 below 256 branches to acceptance.
82:80D4  16  16   SEP #$20
82:80D6   8  16   STZ $0E           ; Otherwise clear the presentation byte. This is separate from clearing the active word.
82:80D8   8  16   RTL
```

### 82:80D9

Accepted presentation after slot cleanup is still possible.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16  16   SEP #$20
82:80DB   8  16   LDA #$81
82:80DD   8  16   STA $0E           ; Write $81 at +$0E before dispatching by +$12. No active-byte test appears in this helper.
82:80DF   8  16   SEP #$30          ; Force the index width back to eight bits.
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7      ; A nonnegative presentation selector uses its own offset, four for an initialized Metal Wing.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; The word at $82:80EE is selected by that offset.
```

### 82:8135

Conditional queue insertion for selector four.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; If the existing byte count reaches 32, do not add another slot.
82:813C   8   8   ASL A             ; Double the slot count for a two-byte list.
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Queue the current direct-page base in the word array at $09E0.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Advance the count after writing the address.
82:8149   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X1-MetalWing.md`
- `docs/enemies/native/x1-direct-ai-ports.md`
- `docs/enemies/native/x1-direct-ai-source.json`
- `XSharp.Enemies.X1/Enemies/Functional/MetalWingControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/MetalWing.cs`
- `XSharp.Tests/X1MetalWingReviewTests.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `XSharp.Enemies.X1/Enemies/Functional/MetalWingData.cs`
- `XSharp.Enemies.X1/Assets/Enemies/MetalWing.json`
- `XSharp.LevelSandbox/Assets/Levels/X1/03.xlevel`
- `XSharp.Objects.X1/MineCart.cs`
- `XSharpShared/Engine/Players/X1/X1EnemyDamageData.g.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp/Engine/Entities/Weapons/X1ShotgunIceWeapon.cs`

## Open questions

- MetalWingControl.Step retains Substate 4 when the speed cap resets Mode. AccelerationHandoffMovesOnceMoreBeforeTheFirstSpeedLimitCheck expects that retained value and then a timer wrap to 255. The word clear contradicts both expectations. In that high-bit test case the next ROM dispatch should select braking with no movement. The ordinary stage parameters instead force another draw.
- The prior direct-flight source receipt begins at $83:DBA3, inside the primary dispatch table, and ends at $83:DCD2, inside the sequence-advance operand. Its hash is valid as a byte span. It does not identify controller boundaries. The older prose also predates the admission and falling logic now in the functional adapter.
- MetalWing.UpdateController can disable culling with KillOnOffscreen. The reviewed ROM branches test the camera unconditionally. Original placement rearming, actual slot order, effective actor lifetimes and burst visibility still require runtime evidence.
- Static analysis only. No emulator, compiled tests or gameplay comparison. The package and control-flow checks establish available placements and instructions, without proving admission or the exact number of encounters.
- The cart and wing share the same ascending slot sweep. Multiple cart writes can replace the sampled bit. MetalWing.OnPostSpawn instead checks whether any live solid cart meets a geometric deck test. Its predicate also lacks the NoClip, Static and CanBeCarriedWhenLanded checks in MineCart.HasRider. A specific slot order or observed discrepancy is unconfirmed.
- A successful final impact releases the slot through JSL, then invokes the narrower presentation service with its former position and selector. This can enqueue the same slot address after the active word was cleared. Later consumption and possible reuse before drawing were not measured.
- All 30 entries of the reviewed row match X1EnemyDamageData.Common. Enemy.GetWeaponDamage has a receiver-side gate that defaults to false and neither MetalWing nor ContentEnemy overrides it. Some weapon paths can supply damage themselves. The row comparison does not establish a discrepancy for every weapon or verify live attack collisions.
