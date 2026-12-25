# X1 — Alternate vehicle and actor passes during selector changes

The restricted fixed-vehicle entry bypasses the ordinary controller even for a negative active byte. It checks bit 7 of $0E26 before requesting presentation. The enemy sweep later samples the same selector $1F15 again and gives negative active bytes a type-dispatch exception. Between these reads player action $0C can set or clear seven selectors, so one global decision at the start of the update loses ordering information. Separately, the restricted $1F14 pass revisits eight bases from the $1F13 sweep before reaching the ordinary $1428 pool. Static X1 USA analysis checks the local source spans and follows M8 and X8 after the scheduler's explicit width changes. Slot access uses D, absolute low-RAM operands assume the usual WRAM mirror and indexed jump words come from the program bank.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM | $1F13 | 1 | Nonzero selects restricted passes for both eight $40-byte slots at $1228 and twelve $20-byte slots at $0C98. The dispatcher samples it separately for each group. | `80:D233`, `80:D240`, `81:8A5B`, `82:DCA7` |
| Low RAM | $1F14 | 1 | Selects an eight-record pass starting at $1428 when zero or a sixteen-record restricted pass starting at $1228 otherwise. The latter revisits the first eight bases. | `80:D24D`, `80:D252`, `80:D4C2`, `82:DCAA` |
| Low RAM | $1F15 | 1 | Read before the fixed vehicle and again before the fifteen-record enemy sweep. Any nonzero byte requests each respective restricted path. These are separate samples. | `80:D21F`, `80:D267`, `81:8A5E`, `81:8AB3` |
| Low RAM | $1F16 | 1 | Selects the pass starting at $1628. This byte receives the high byte of the word written at $1F15 by the player. | `80:D25A`, `81:8A5E`, `81:8AB6` |
| Low RAM | $1F17 | 1 | Selects the pass starting at $1928 after the gated services. Also set and cleared independently on the Bosspider path. | `80:D293`, `81:8A61`, `82:DCAD`, `82:DFA4` |
| Low RAM | $1F18 | 1 | Selects the pass starting at $1D08. This receives the high byte of the word written at $1F17. | `80:D2A0`, `81:8A61`, `81:8ABC` |
| Low RAM | $1F19 | 1 | A nonzero byte inhibits player coordinate snapshots and later checks at their respective sample points. The player entry writes $97, so equality with one would miss this case. | `80:D209`, `80:D279`, `80:D285`, `81:8A6B`, `81:8ABF` |
| Low RAM | $1F1C | 1 | The scheduler brackets the optional player collision call with $80 and zero even when the call itself is skipped. | `80:D276`, `80:D282` |
| Low RAM | $0C38 | 96 | Three consecutive $20-byte records receive an unconditional final sweep. The action-$0C release path clears the first byte of each. | `80:D2D5`, `80:D2E9`, `81:8AA4`, `81:8AA7`, `81:8AAA` |
| Fixed vehicle at $0E18 | +$00 | 1 | Active byte. Zero skips both handlers. In the restricted path, even a negative value cannot select the ordinary controller. | `80:D2B3`, `80:D2C1`, `80:D2C4` |
| Fixed vehicle at $0E18 | +$0E | 1 | Absolute $0E26. The restricted vehicle handler tests bit 7 before making a presentation request. | `80:D2CA`, `80:D2CC`, `80:D2CE` |
| Fixed vehicle at $0E18 | +$22 | 4 | Two little-endian integer coordinate snapshots, X then Y. Only the ordinary controller entry writes this pair in the reviewed fixed-slot paths. | `83:800E`, `83:8012` |
| Current actor direct page | +$00 | 1 | In the restricted actor sweeps shown here, zero skips, positive selects the presentation test and bit 7 set selects type dispatch. The fixed vehicle has a different rule. | `80:D418`, `80:D475`, `80:D4C8`, `80:D525` |
| Current actor direct page | +$0A | 1 | The reviewed type tables use 8-bit doubling, so a valid byte offset is twice the type modulo 256. Each little-endian two-byte entry is relative to program bank $80. The dispatcher does not validate type ranges. | `80:D449`, `80:D49C`, `80:D4F9`, `80:D556` |
| Current actor direct page | +$0E | 1 | On a positive active record, bit 7 requests presentation. The dispatch tails for negative active records instead clear bit 7 before calling through the type table. | `80:D423`, `80:D447`, `80:D4D3`, `80:D4F7`, `80:D530`, `80:D554` |
| Current actor direct page | +$22 | 4 | For the $40-byte enemy pool at $0E68, the ordinary dispatcher saves two 16-bit integer coordinates. Restricted negative-active dispatch enters after these writes. | `80:D54A`, `80:D54E`, `80:D52B` |
| Player direct page at $0BA8 | +$02 | 1 | Unscaled even action offset. $0C reaches the substate dispatcher that can set and release the selectors. | `81:829C`, `81:829E` |
| Player direct page at $0BA8 | +$03 | 1 | Action $0C substate byte offset. Zero sets the selectors, two counts down and advances to four on release. | `81:8A45`, `81:8A54`, `81:8A98` |
| Player direct page at $0BA8 | +$8B | 1 | Countdown set to 30, decremented by substate two. The release path is taken on a zero result after the decrement. | `81:8A77`, `81:8A88`, `81:8A92`, `81:8A94` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D225` | `C1 D2` | `80` | `80:D2C1` | `80:D224` | Restricted fixed-slot handler selected by the first $1F15 sample. |
| `80:D22A` | `B3 D2` | `80` | `80:D2B3` | `80:D229` | Normal fixed-slot handler if $1F15 was zero. |
| `80:D2BD` | `00 80 83` | encoded | `83:8000` | `80:D2BC` | Vehicle simulation entry for a nonzero ordinary slot. |
| `80:D2CF` | `B4 80 82` | encoded | `82:80B4` | `80:D2CE` | Presentation request for the fixed slot when +$0E bit 7 is set. |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Player entry between the two reads of $1F15. |
| `80:D2AE` | `D3 D2` | `80` | `80:D2D3` | `80:D2AD` | Final three-slot sweep with no selector at this call site. |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Restricted enemy sweep on the second $1F15 test. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary enemy sweep on the second $1F15 test. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Enemy dispatch including the two position snapshots. |
| `80:D52C` | `50 D5` | `80` | `80:D550` | `80:D52B` | Enemy dispatch skipping those snapshot writes. |
| `80:D535` | `8F 80 82` | encoded | `82:808F` | `80:D534` | Restricted positive enemy records request the wider bounds test. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | First restricted sweep controlled by $1F13. |
| `80:D246` | `6D D4` | `80` | `80:D46D` | `80:D245` | Second restricted sweep controlled by a fresh $1F13 read. |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | The restricted $1F14 pass revisits $1228..$1427 and then scans $1428..$1627. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Normal $1F14 pass begins at $1428 and covers eight slots only. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Earlier negative-slot dispatch through the $F6A5 table. |
| `80:D47C` | `96 D4` | `80` | `80:D496` | `80:D47B` | Short-record dispatch immediately below the fixed vehicle. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Combined negative-slot dispatch through the $F793 table. |
| `81:819C` | `58 82` | `81` | `81:8258` | `81:8162` | Primary player offset $02 in the bank-$81 table at $819A. |
| `81:82AD` | `45 8A` | `81` | `81:8A45` | `81:829E` | Action $0C at $81:82A1 plus the even action byte. |
| `81:8A4A` | `52 8A` | `81` | `81:8A52` | `81:8A47` | Action $0C substate zero sets the selector bytes. |
| `81:8A4C` | `88 8A` | `81` | `81:8A88` | `81:8A47` | Action $0C substate two counts down before clearing the selectors. |
| `80:9117` | `03 D2` | `80` | `80:D203` | `80:9116` | This stage path calls the bank-$80 scheduler when the outer gate permits it. |
| `82:DF84` | `90 DF` | `82` | `82:DF90` | `82:DF81` | The initial defeat substate counts down before selectively clearing the scheduler gates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D203

Sample the fixed vehicle selector before the player update.

```asm
; Source    M   X   Instruction       Interpretation
80:D203   8   8   PHP               ; Save the caller's status. Incoming widths do not affect PHP or PHD. REP and SEP immediately establish the widths used here.
80:D204   8   8   PHD               ; Preserve the caller's direct page across all the slot passes.
80:D205   8   8   REP #$20
80:D207  16   8   SEP #$10          ; Use 8-bit indices while A remains 16-bit.
80:D209  16   8   LDX $1F19
80:D20C  16   8   BNE $80:D21A      ; Nonzero $1F19 skips both player position copies.
80:D20E  16   8   LDA $0BAD
80:D211  16   8   STA $0BCA         ; Snapshot player X as an integer word.
80:D214  16   8   LDA $0BB0
80:D217  16   8   STA $0BCC         ; Snapshot player Y as an integer word.
80:D21A  16   8   SEP #$20          ; Use an 8-bit accumulator as well as 8-bit indices.
80:D21C   8   8   STZ $1F0D         ; Clear the separate byte at $1F0D.
80:D21F   8   8   LDX $1F15         ; Sample the current $1F15, a byte, before the player can change it.
80:D222   8   8   BEQ $80:D229      ; Zero takes the normal vehicle path.
80:D224   8   8   JSR $D2C1         ; Any nonzero selector uses the restricted vehicle routine.
80:D227   8   8   BRA $80:D22C      ; Bypass the normal vehicle check and rejoin at the player call.
```

### 80:D229

Update the player between the fixed vehicle and the actor sweeps.

```asm
; Source    M   X   Instruction       Interpretation
80:D229   8   8   JSR $D2B3         ; Only the zero-selector route calls the normal vehicle handler.
80:D22C   8   8   JSL $81812E       ; Both vehicle paths update the player. A player-state handler can write new selectors before later sweeps.
80:D230   8   8   STZ $0BD4         ; Clear the player byte at $0BD4.
80:D233   8   8   LDX $1F13         ; Read $1F13 after the player returns.
80:D236   8   8   BEQ $80:D23D      ; Zero selects the normal eight-slot pass.
80:D238   8   8   JSR $D410         ; Nonzero selects the restricted pass beginning at $1228.
80:D23B   8   8   BRA $80:D240      ; Continue with another read of $1F13.
```

### 80:D23D

Sample the same selector again for the next pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Run the normal pass through $1228..$1427.
80:D240   8   8   LDX $1F13         ; Read $1F13 again instead of retaining X from the preceding sweep.
80:D243   8   8   BEQ $80:D24A      ; Zero selects the ordinary pass through $0C98..$0E17.
80:D245   8   8   JSR $D46D         ; Nonzero selects the restricted twelve-slot pass.
80:D248   8   8   BRA $80:D24D      ; Bypass the normal call.
```

### 80:D24A

Select the next bank-$80 type table and scan range.

```asm
; Source    M   X   Instruction       Interpretation
80:D24A   8   8   JSR $D450         ; Visit $0C98..$0E17 using the ordinary pass.
80:D24D   8   8   LDX $1F14         ; A separate byte controls the pool whose normal base is $1428.
80:D250   8   8   BEQ $80:D257      ; Zero selects eight slots beginning at $1428.
80:D252   8   8   JSR $D4C0         ; Nonzero selects sixteen slots beginning at $1228. The lower half overlaps the earlier sweep.
80:D255   8   8   BRA $80:D25A      ; Skip the ordinary call.
```

### 80:D257

Sample the selector for the $1628 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; The ordinary $1428 pass uses only the upper half of the restricted range.
80:D25A   8   8   LDX $1F16         ; Read the current value of $1F16.
80:D25D   8   8   BEQ $80:D264      ; Zero requests the ordinary $30-byte stride pass.
80:D25F   8   8   JSR $D316         ; Nonzero enters its restricted counterpart.
80:D262   8   8   BRA $80:D267      ; Rejoin before the second $1F15 sample.
```

### 80:D264

Sample the enemy selector independently of the vehicle.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; The normal $1628 pass returns to the selector load.
80:D267   8   8   LDX $1F15         ; Read $1F15 again. Several handlers can run between this load and $80:D21F.
80:D26A   8   8   BEQ $80:D271      ; Zero selects normal enemy updates.
80:D26C   8   8   JSR $D51D         ; Nonzero uses the restricted enemy pass. Positive active records have a different bounds helper here than the vehicle.
80:D26F   8   8   BRA $80:D274      ; Continue after the ordinary enemy call.
```

### 80:D271

Recheck $1F19 for later work and then select a separate pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Only the second zero sample reaches the normal enemy pass.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C         ; Bracket the later player check by writing $80 then zero to $1F1C.
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282      ; Nonzero $1F19 skips the check.
80:D27E   8   8   JSL $819D5D       ; Run the player collision pass when enabled.
80:D282   8   8   STZ $1F1C         ; Both paths clear $1F1C.
80:D285   8   8   LDX $1F19         ; Read $1F19 again before the three local services.
80:D288   8   8   BNE $80:D293      ; Nonzero skips all three calls.
80:D28A   8   8   JSR $DDF1         ; Call the first gated service.
80:D28D   8   8   JSR $D55D         ; Call the service using the optional slot reference at $1F2E.
80:D290   8   8   JSR $DEF1         ; Call the final gated service.
80:D293   8   8   LDX $1F17         ; Sample $1F17 independently of $1F19.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary $1928 pass.
80:D298   8   8   JSR $D380         ; Otherwise enter its restricted pass.
80:D29B   8   8   BRA $80:D2A0      ; Rejoin at $1F18.
```

### 80:D29D

Choose the $1D08 pool pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Run the ordinary $1928 pass.
80:D2A0   8   8   LDX $1F18         ; Read the final per-pool selector.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero selects ordinary dispatch.
80:D2A5   8   8   JSR $D3D2         ; Nonzero selects a pass limited to negative active bytes.
80:D2A8   8   8   BRA $80:D2AD      ; Both paths reach the last unconditional sweep.
```

### 80:D2AA

Restore the direct page and status after the final pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Ordinary $1D08 pass.
80:D2AD   8   8   JSR $D2D3         ; Always invoke the three-slot $0C38 pass, with no selector test at this call.
80:D2B0   8   8   PLD               ; Restore D saved at $80:D204.
80:D2B1   8   8   PLP               ; Restore the status saved at $80:D203. The next instruction is an RTS.
```

### 80:D2B2

Return after restoring the caller's mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D2B2   8   8   RTS               ; This RTS is independent of the restored widths. The reviewed stage call uses byte mode.
```

### 80:D2B3

Ordinary fixed vehicle entry and shared inactive return.

```asm
; Source    M   X   Instruction       Interpretation
80:D2B3   8   8   LDA $0E18         ; Read the absolute byte at $0E18 before changing D.
80:D2B6   8   8   BEQ $80:D2C0      ; A zero active byte goes straight to the shared RTS.
80:D2B8   8   8   PEA $0E18         ; Push the fixed slot base as a word.
80:D2BB   8   8   PLD               ; Install D = $0E18 for the vehicle.
80:D2BC   8   8   JSL $838000       ; Any nonzero active byte runs the normal controller at $83:8000.
80:D2C0   8   8   RTS               ; The alternate entry can branch back to this RTS without changing D.
```

### 80:D2C1

Restricted vehicle pass checks the saved presentation flag.

```asm
; Source    M   X   Instruction       Interpretation
80:D2C1   8   8   LDA $0E18         ; Test the fixed slot's active byte. There is no negative-value exception here.
80:D2C4   8   8   BEQ $80:D2C0      ; Zero branches backwards to $80:D2C0, leaving the incoming direct page untouched.
80:D2C6   8   8   PEA $0E18         ; Push the fixed address independent of the active byte's sign.
80:D2C9   8   8   PLD               ; Install D = $0E18. No local restoration precedes RTS.
80:D2CA   8   8   LDA $0E           ; Read slot +$0E at $0E26. This path has not cleared bit 7.
80:D2CC   8   8   BPL $80:D2D2      ; With bit 7 clear, return without calling the presentation helper.
80:D2CE   8   8   JSL $8280B4       ; With bit 7 set, request the narrower visibility check. The standard vehicle controller is bypassed in either case.
80:D2D2   8   8   RTS               ; Return to the branch at $80:D227.
```

### 80:D2D3

Final unconditional pool of three $20-byte slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D2D3   8   8   REP #$20
80:D2D5  16   8   LDA #$0C38        ; The three bases are $0C38, $0C58 and $0C78.
80:D2D8  16   8   TCD               ; Install each direct page before testing its active byte.
80:D2D9  16   8   SEP #$30
80:D2DB   8   8   LDA $00
80:D2DD   8   8   BEQ $80:D2E6      ; Skip only an empty slot.
80:D2DF   8   8   LDA $0A
80:D2E1   8   8   ASL A             ; Double the type byte using an 8-bit accumulator.
80:D2E2   8   8   TAX
80:D2E3   8   8   JSR ($F5A9,X)     ; Read a bank-$80 word at $F5A9 + X. This pass has no local type bound or +$0E test.
80:D2E6   8   8   REP #$21
80:D2E8  16   8   TDC
80:D2E9  16   8   ADC #$0020        ; Advance by $20.
80:D2EC  16   8   CMP #$0C98
80:D2EF  16   8   BCC $80:D2D8      ; The exclusive upper bound is $0C98.
80:D2F1  16   8   SEP #$30          ; Return with both widths at eight bits.
80:D2F3   8   8   RTS
```

### 80:D500

Ordinary enemy sweep over fifteen records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First enemy base is $0E68.
80:D505  16   8   TCD               ; Use the current base for D.
80:D506  16   8   SEP #$30          ; Test a byte regardless of the previous call's accumulator width.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip only an empty record.
80:D50C   8   8   JSR $D546         ; Run the full setup before the type dispatcher.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Each enemy uses $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228.
80:D51A  16   8   SEP #$30          ; Restore eight-bit widths.
80:D51C   8   8   RTS
```

### 80:D51D

Restricted enemy sweep, selected by the later $1F15 test.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68        ; Use the same starting address as the ordinary sweep.
80:D522  16   8   TCD               ; Install the slot base for direct-page accesses.
80:D523  16   8   SEP #$30          ; Set both widths to eight bits on every iteration.
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538      ; Skip entirely when +$00 is zero.
80:D529   8   8   BPL $80:D530      ; A positive active byte takes the presentation-only branch.
80:D52B   8   8   JSR $D550         ; Negative +$00 enters the type dispatch after the position snapshots.
80:D52E   8   8   BRA $80:D538      ; Advance to the next slot.
```

### 80:D530

Restricted positive enemy records use broader bounds.

```asm
; Source    M   X   Instruction       Interpretation
80:D530   8   8   LDA $0E           ; Test the existing +$0E without clearing the high bit.
80:D532   8   8   BPL $80:D538      ; If bit 7 is clear, skip the helper.
80:D534   8   8   JSL $82808F       ; The positive enemy path calls $82:808F. The fixed vehicle calls $82:80B4 instead.
80:D538   8   8   REP #$21          ; Use a 16-bit accumulator with carry clear for the address update.
80:D53A  16   8   TDC
80:D53B  16   8   ADC #$0040        ; Advance $40 bytes.
80:D53E  16   8   CMP #$1228
80:D541  16   8   BCC $80:D522      ; Reinstall D while the next base remains below $1228.
80:D543  16   8   SEP #$30          ; Return with byte widths.
80:D545   8   8   RTS
```

### 80:D546

Enemy type dispatch has separate ordinary and restricted entry points.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; The full entry saves integer X in the word at +$22.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; It saves integer Y in the word at +$24.
80:D550  16   8   SEP #$20          ; Negative active records on the restricted pass enter here, omitting both writes.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of +$0E before calling through the type table.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the 8-bit type without an explicit range check.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use a program-bank word at $80:F8F3 + X. The selected stub returns to the caller of this dispatcher.
```

### 82:808F

Check the wider enemy presentation rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:808F   8   8   REP #$20
82:8091  16   8   SEC
82:8092  16   8   LDA $05
82:8094  16   8   SBC $1E4D         ; Subtract camera X from the slot's integer X.
82:8097  16   8   CLC
82:8098  16   8   ADC #$0060
82:809B  16   8   CMP #$01C0
82:809E  16   8   BCS $82:80AF      ; An unsigned result of (relative X + 96) at least 448 rejects the slot.
82:80A0  16   8   SEC
82:80A1  16   8   LDA $08
82:80A3  16   8   SBC $1E50         ; Subtract camera Y from the slot's integer Y.
82:80A6  16   8   CLC
82:80A7  16   8   ADC #$0050
82:80AA  16   8   CMP #$0180
82:80AD  16   8   BCC $82:80D9      ; If unsigned (relative Y + 80) is below 384, enter the same acceptance path as $82:80B4.
82:80AF  16   8   SEP #$20
82:80B1   8   8   STZ $0E           ; On either rejection, clear all of +$0E. This routine leaves the active byte unchanged.
82:80B3   8   8   RTL
```

### 80:D410

First restricted $40-byte pool uses the lower eight slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228        ; Begin at $1228.
80:D415  16   8   TCD               ; Install this slot as D.
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; An empty slot skips both paths.
80:D41C   8   8   BPL $80:D423      ; A positive active byte checks the saved presentation bit.
80:D41E   8   8   JSR $D443         ; A negative active byte bypasses the normal snapshot pair.
80:D421   8   8   BRA $80:D42B      ; Continue with the address update.
```

### 80:D423

Lower pool presentation and bound.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Only a negative +$0E requests presentation.
80:D427   8   8   JSL $8280B4       ; Use the same narrower helper as the vehicle.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040        ; Use $40-byte strides.
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415      ; Stop at the exclusive bound $1428.
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D443

Lower pool dispatch for the sign-bit exception.

```asm
; Source    M   X   Instruction       Interpretation
80:D443   8   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear bit 7 in +$0E.
80:D449   8   8   LDA $0A
80:D44B   8   8   ASL A             ; Use twice the type as the byte offset.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; The first restricted scan dispatches through the bank-$80 table at $F6A5.
```

### 80:D46D

The other restricted $1F13 pool has twelve $20-byte slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D46D   8   8   REP #$20
80:D46F  16   8   LDA #$0C98        ; Start at $0C98.
80:D472  16   8   TCD               ; Install this slot as D.
80:D473  16   8   SEP #$30
80:D475   8   8   LDA $00
80:D477   8   8   BEQ $80:D488      ; Skip an empty slot.
80:D479   8   8   BPL $80:D480      ; A positive active byte takes the presentation path.
80:D47B   8   8   JSR $D496         ; A negative active byte uses the same dispatcher as the full pass.
80:D47E   8   8   BRA $80:D488      ; Advance without the presentation-only branch.
```

### 80:D480

The scan ends exactly before the fixed vehicle.

```asm
; Source    M   X   Instruction       Interpretation
80:D480   8   8   LDA $0E
80:D482   8   8   BPL $80:D488      ; Skip when +$0E bit 7 is clear.
80:D484   8   8   JSL $8280B4       ; Otherwise call the same helper as the vehicle.
80:D488   8   8   REP #$21
80:D48A  16   8   TDC
80:D48B  16   8   ADC #$0020        ; The stride is $20.
80:D48E  16   8   CMP #$0E18
80:D491  16   8   BCC $80:D472      ; The exclusive upper bound is $0E18. The scan cannot dispatch the fixed vehicle through this loop.
80:D493  16   8   SEP #$30
80:D495   8   8   RTS
```

### 80:D496

Short-record type dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D496   8   8   SEP #$20
80:D498   8   8   LDA #$80
80:D49A   8   8   TRB $0E           ; Clear bit 7 before a full handler.
80:D49C   8   8   LDA $0A
80:D49E   8   8   ASL A             ; Double the type byte.
80:D49F   8   8   TAX
80:D4A0   8   8   JMP ($F777,X)     ; Jump through the bank-$80 table at $F777.
```

### 80:D4C0

The restricted $1F14 pass starts one pool earlier than its ordinary version.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; Load $1228, also the first base of the earlier $1F13 sweep.
80:D4C5  16   8   TCD               ; Install D even for slots visited by a preceding pass.
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB      ; Skip records whose current active byte is zero.
80:D4CC   8   8   BPL $80:D4D3      ; Positive active records test +$0E.
80:D4CE   8   8   JSR $D4F3         ; Negative active records use the dispatch tail for the $F793 table, even when D is below $1428.
80:D4D1   8   8   BRA $80:D4DB      ; Go directly to the next address.
```

### 80:D4D3

Combined range spans both groups of eight slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; A nonnegative +$0E skips presentation.
80:D4D7   8   8   JSL $8280B4       ; A negative +$0E requests the narrower bounds helper.
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040        ; Use $40-byte strides.
80:D4E1  16   8   CMP #$1628
80:D4E4  16   8   BCC $80:D4C5      ; The exclusive upper bound is $1628, making sixteen visits. A visit does not guarantee an update.
80:D4E6  16   8   SEP #$30          ; Restore byte widths.
80:D4E8   8   8   RTS
```

### 80:D4F3

Dispatch a negative active byte from the combined scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F3   8   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; This entry clears the high presentation bit but omits the normal snapshots at $80:D4E9.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double the current type byte.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Use $80:F793, distinct from the first scan's $80:F6A5 table. No local check separates the two halves of this range.
```

### 81:812E

The player takes its own direct page.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP               ; Preserve caller status before forcing M8 and X8.
81:812F   8   8   PHD               ; Save the current direct page, which can still point to the vehicle.
81:8130   8   8   SEP #$30          ; Set both register widths to eight bits.
81:8132   8   8   PEA $0BA8
81:8135   8   8   PLD               ; Install D = $0BA8 for player state dispatch.
```

### 81:8160

The primary player selector uses an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
81:8160   8   8   LDX $01           ; Read player +$01 after the intervening setup calls.
81:8162   8   8   JSR ($819A,X)     ; Offset $02 selects the active player routine in program bank $81.
```

### 81:8258

The ordinary player route has an earlier conditional exit.

```asm
; Source    M   X   Instruction       Interpretation
81:8258   8   8   LDA $1F23
81:825B   8   8   BEQ $81:826C      ; A zero $1F23 continues to ordinary action selection.
81:825D   8   8   BMI $81:826C      ; A negative $1F23 also continues.
81:825F   8   8   LDA $02
81:8261   8   8   CMP #$1A
81:8263   8   8   BEQ $81:826C      ; Offset $1A skips this early exit.
81:8265   8   8   LDA $27
81:8267   8   8   BEQ $81:826C      ; A zero +$27 also skips it.
81:8269   8   8   JMP $96DC         ; Otherwise the player branches to a different routine. Action $0C alone does not guarantee the selector writer runs.
```

### 81:829C

Current player action dispatch after the preceding counters and helpers.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02           ; Load the current action byte after other helpers have had a chance to modify it.
81:829E   8   8   JMP ($82A1,X)     ; Offset $0C reads the word at $81:82AD. There is no additional scaling.
```

### 81:8A45

Action $0C substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:8A45   8   8   LDX $03           ; Read the substate as an even byte offset.
81:8A47   8   8   JMP ($8A4A,X)     ; Four consecutive words before $81:8A52 cover offsets 0, 2, 4 and 6. The first two control the gates examined here.
```

### 81:8A52

A player action can set all seven selectors after the vehicle call.

```asm
; Source    M   X   Instruction       Interpretation
81:8A52   8   8   LDA #$02
81:8A54   8   8   STA $03           ; Move to substate 2 for a later invocation.
81:8A56   8   8   REP #$20          ; Widen A for three paired selector stores.
81:8A58  16   8   LDA #$0101
81:8A5B  16   8   STA $1F13         ; The word $0101 sets $1F13 and $1F14 to one.
81:8A5E  16   8   STA $1F15         ; Set $1F15 and $1F16 together. This occurs after the vehicle check and before both associated actor sweeps.
81:8A61  16   8   STA $1F17         ; Set $1F17 and $1F18 to one.
81:8A64  16   8   LDA #$A597
81:8A67  16   8   STA $31           ; Store $A597 in the player word at +$31.
81:8A69  16   8   SEP #$20          ; Narrow A without replacing its low byte.
81:8A6B   8   8   STA $1F19         ; $1F19 receives $97. The later scheduler tests only whether it is zero.
81:8A6E   8   8   JSR $9E85         ; Call the player setup service after writing the selectors.
81:8A71   8   8   STZ $6B           ; Clear the player's +$6B counter.
81:8A73   8   8   STZ $58           ; Clear the byte at +$58.
81:8A75   8   8   LDA #$1E
81:8A77   8   8   STA $8B           ; Set the local countdown to 30.
81:8A79   8   8   STA $64           ; Also initialize +$64 to 30.
81:8A7B   8   8   JSR $9E0E         ; Run the next player setup helper.
81:8A7E   8   8   JSR $9588         ; Run the player pose helper.
81:8A81   8   8   LDA #$44
81:8A83   8   8   JSL $848F07       ; Select the action sequence.
81:8A87   8   8   RTS               ; The next substate also branches to this RTS while the countdown is nonzero.
```

### 81:8A88

Substate 2 waits for the countdown to reach zero.

```asm
; Source    M   X   Instruction       Interpretation
81:8A88   8   8   LDA $8B
81:8A8A   8   8   CMP #$02
81:8A8C   8   8   BNE $81:8A92      ; Only the pre-decrement value two reaches the flag clear.
81:8A8E   8   8   LDA #$0E
81:8A90   8   8   TRB $11           ; Clear bits $0E of player +$11.
81:8A92   8   8   DEC $8B           ; Decrement the 8-bit timer once per invocation.
81:8A94   8   8   BNE $81:8A87      ; A nonzero result branches backwards to the shared RTS. From 30, uninterrupted execution reaches zero on invocation 30.
81:8A96   8   8   LDA #$04
81:8A98   8   8   STA $03           ; On the zero transition set substate 4 before clearing the scheduler gates.
```

### 81:8AA0

Clear the three terminal records and release the selectors in the player call.

```asm
; Source    M   X   Instruction       Interpretation
81:8AA0   8   8   STZ $19           ; Resume after the intervening service with byte stores.
81:8AA2   8   8   STZ $0E           ; Clear the player's +$0E.
81:8AA4   8   8   STZ $0C38         ; Deactivate the first slot checked by the final unconditional sweep.
81:8AA7   8   8   STZ $0C58         ; Deactivate the second slot.
81:8AAA   8   8   STZ $0C78         ; Deactivate the third slot.
81:8AAD   8   8   STZ $1F13         ; Release both $1F13 scans.
81:8AB0   8   8   STZ $1F14         ; Release the combined pass.
81:8AB3   8   8   STZ $1F15         ; Release $1F15. The enemy sweep can use the new zero on this scheduler invocation. The vehicle has already used its own sample.
81:8AB6   8   8   STZ $1F16         ; Release the $1628 selector.
81:8AB9   8   8   STZ $1F17         ; Release the $1928 selector.
81:8ABC   8   8   STZ $1F18         ; Release the $1D08 selector.
81:8ABF   8   8   STZ $1F19         ; Release the later $1F19 checks without retroactively taking the position snapshots.
```

### 81:8197

Restore player-call context.

```asm
; Source    M   X   Instruction       Interpretation
81:8197   8   8   PLD               ; Restore the direct page saved by the player entry.
81:8198   8   8   PLP               ; Restore its incoming mode before the long return.
```

### 81:8199

Return to the scheduler in its original byte mode.

```asm
; Source    M   X   Instruction       Interpretation
81:8199   8   8   RTL               ; The call from $80:D22C supplies M8 and X8.
```

### 80:910D

A stage update can skip the entire scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:910D   8   8   LDA $1F24         ; Read a separate outer gate after the input service.
80:9110   8   8   BNE $80:915A      ; Nonzero skips this scheduler invocation.
80:9112   8   8   JSL $849086       ; Advance the shared generator before the scheduler on this path.
80:9116   8   8   JSR $D203         ; The existing Ride Armor source record covers this call and the first 45 bytes of the scheduler.
```

### 83:8000

Ordinary vehicle work omitted by the restricted entry.

```asm
; Source    M   X   Instruction       Interpretation
83:8000   8   8   REP #$20
83:8002  16   8   LDA $0BDE
83:8005  16   8   STA $36           ; Copy the word at $0BDE into the vehicle record.
83:8007  16   8   LDA $0BE2
83:800A  16   8   STA $3A           ; Copy the word at $0BE2 as well.
83:800C  16   8   LDA $05
83:800E  16   8   STA $22           ; Save the vehicle's integer X at +$22.
83:8010  16   8   LDA $08
83:8012  16   8   STA $24           ; Save the vehicle's integer Y at +$24.
83:8014  16   8   SEP #$20          ; Return to byte operations.
83:8016   8   8   LDX $01
83:8018   8   8   JSR ($8028,X)     ; Use the vehicle state offset at +$01 to dispatch in program bank $83. The alternate entry skips these preparations and this call.
```

### 82:DCA5

A boss can select a subset of the alternate passes.

```asm
; Source    M   X   Instruction       Interpretation
82:DCA5   8   8   LDA #$01
82:DCA7   8   8   STA $1F13         ; On the reviewed Bosspider defeat path, store one in $1F13 using byte width.
82:DCAA   8   8   STA $1F14         ; Select the combined $1F14 scan.
82:DCAD   8   8   STA $1F17         ; Set $1F17. This group of stores leaves $1F15, $1F16, $1F18 and $1F19 untouched.
```

### 82:DF7F

Select the first Bosspider defeat substate.

```asm
; Source    M   X   Instruction       Interpretation
82:DF7F   8   8   LDX $02           ; The earlier transition to primary $06 cleared the substate.
82:DF81   8   8   JMP ($DF84,X)     ; Substate zero uses the first word in program bank $82 at $DF84.
```

### 82:DF90

Maintain a subset of the selectors until a boss countdown expires.

```asm
; Source    M   X   Instruction       Interpretation
82:DF90   8   8   LDA $35
82:DF92   8   8   BEQ $82:DF9E      ; A zero value before decrement clears the three selectors.
82:DF94   8   8   LDA #$01
82:DF96   8   8   STA $1F13         ; A nonzero timer reasserts $1F13 only.
82:DF99   8   8   DEC $35           ; Decrement once and skip the clear path, including on the transition to zero.
82:DF9B   8   8   JMP $DFC0         ; Branch to the common presentation tail.
```

### 82:DF9E

Release only the three selected passes.

```asm
; Source    M   X   Instruction       Interpretation
82:DF9E   8   8   STZ $1F13         ; Clear $1F13.
82:DFA1   8   8   STZ $1F14         ; Clear $1F14.
82:DFA4   8   8   STZ $1F17         ; Clear $1F17. The shared vehicle and enemy selector is untouched here as well.
82:DFA7   8   8   LDA #$02
82:DFA9   8   8   STA $02           ; Advance the defeat substate.
```

## Sources

- `docs/objects/x1-ride-armor-source.json`
- `MegaEDXCore/Research/mmx1-ride-armor.json`
- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `docs/parity/native-code/x1/x1-bosspider.md`
- `docs/parity/native-code/x1/x1-shotgun-ice.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `XSharp/Engine/BaseEngine.cs`

## Open questions

- BaseEngine.AdvanceEntityControllers already rechecks FreezingSprites during an update and uses an exception collection. That fact alone does not establish equivalence to the independent slot gates, overlapping ranges, pre-player vehicle pass or positive-record presentation tests.
- A second visit through an overlapping range may skip an actor. A preceding handler can change the active byte, flags, type or a later selector. No live trace established the slot populations or the frequency of these cases.
- Selector writes are examples from the player and Bosspider. This is not an exhaustive list of writers. The vehicle and enemy samples can differ if no intervening code overrides the illustrated transition.
- The visibility helper at $82:80B4 is studied separately. This review establishes call eligibility and the wider $82:808F entry, without claiming rendered output. No emulator, gameplay comparison or drawing was run.
