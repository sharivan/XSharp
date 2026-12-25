# X3 — When a flash counter changes damage, motion or capture

The $02:DF64 helper applies the old counter before action selection without gating motion. Neon Tiger replaces 59 with 240 during recoil setup and reloads 90 on landing. Toxic Seahorse reloads 60 after one setup, any airborne motion and 50 grounded dispatches. Nine airborne calls put the old expiry on that exact reload update, so the receiver can differ despite identical new counts. Blast Hornet uses the same helper to time capture damage. Its release path sets 120 without installing receiver 1 and consumes the first count immediately on reentering combat.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Boss direct page | +$01 | 1 | Even primary offset. Normal combat is $02. The actor scan selects $06 on a valid capture. The source-loss handler selects $08 before the outer camera check. | `39:9BAB`, `01:A5D6`, `01:A613`, `02:DB99`, `02:DB65`, `39:9C5B` |
| Boss direct page | +$02 | 1 | Action byte. The common timer leaves it alone. Each reviewed combat caller dispatches immediately after its timer call. | `39:9DFE`, `13:DE48`, `13:E649`, `39:9C48`, `13:DE77`, `13:E388`, `13:E67B`, `13:E98C` |
| Boss direct page | +$03 | 1 | Substate byte. A charged Hornet hold clears it. Tiger and Seahorse use it to distinguish setup from ongoing recoil or stagger. | `39:9BD5`, `39:9C14`, `39:9C4A`, `13:E32A`, `13:E358`, `13:E95A`, `13:E970` |
| Boss direct page | +$11 | 1 | Live attribute byte. The timer clears mask $0E on active updates and ORs the full saved byte on phase or expiry. Facing bit $40 independently controls Tiger recoil direction. | `02:DF6A`, `02:DF6F`, `02:DF7A`, `02:DF82`, `39:9BEF`, `13:DE91`, `13:E33A`, `13:E68B` |
| Boss direct page | +$27 | 1 | Remaining HP byte. Hornet checks for a zero result after a pulse and compares against seven before charged impact damage. | `39:9C03`, `39:9C2C`, `39:9C32`, `39:9C3A` |
| Boss direct page | +$28 | 1 | Live damage receiver. On ordinary accepted hits all three examples set 1. Only a nonzero-to-zero timer edge forces a restore. A timer reload alone supplies no new receiver. | `02:DF87`, `39:9E45`, `13:DE8D`, `13:E695`, `01:A5EC` |
| Boss direct page | +$37 | 1 | Remaining flash dispatches. The byte does not wrap because zero skips DEC. Counts are sampled after decrement by Hornet pulses, and replaced by actions in the Tiger and Seahorse paths. | `02:DF64`, `02:DF7C`, `39:9BE5`, `39:9BF5`, `39:9C44`, `39:9E41`, `13:DE89`, `13:E330`, `13:E384`, `13:E687`, `13:E986` |
| Boss direct page | +$38 | 1 | Saved attribute byte. TSB merges every set bit into +$11. Its zero-entry path does not restore a receiver. | `02:DF68`, `02:DF78`, `02:DF80` |
| Shared low RAM | $09CC | 1 | Clock low byte. Original bit 1 selects the flash phase. Reaction shake reads a word and keeps bits 0 and 1 of the same clock. | `02:DF71`, `02:DF75`, `02:DCD6`, `02:DCD9`, `02:DCEA`, `02:DCED` |
| Shared low RAM | $1F57 | 1 | Saved receiver shared across the boss context. The helper reads it only on the 1 to 0 transition. | `02:DF84`, `02:DF87` |
| Shared low RAM | $1F2F | 1 | Weapon column of a surviving hit. Tiger checks $0A and $13. Seahorse checks $0D, $21 and $16 only outside stagger. | `13:DE66`, `13:DE69`, `13:DE6D`, `13:E666`, `13:E669`, `13:E66D`, `13:E671` |
| Shared low RAM | $1FFF | 1 | Bit 3 suppresses ordinary Hornet pulses while set. The source slot test remains independent of this bit. | `39:9BCA`, `39:9BCD`, `39:9BCF` |
| Blast Hornet direct page | +$35 | 1 | Capture latches. Bit 0 marks first pose setup, bit 1 marks the 120-count pulse setup, bit 2 remembers a charged update across later global changes. Recovery clears the entire byte. | `39:9BBC`, `39:9BC0`, `39:9BD3`, `39:9BE1`, `39:9C10`, `39:9C5D` |
| Blast Hornet direct page | +$1C | 2 | Signed vertical velocity in 1/256 pixels per update, positive upward. $F800 subtracts negative eight from Y each charged fall step. | `39:9C1A`, `39:9C1C`, `02:D818`, `02:D81E` |
| Blast Hornet direct page | +$07 | 3 | Fractional byte followed by the integer Y word. The vertical integrator subtracts a signed velocity from the low word and propagates borrow through the high byte. | `02:D815`, `02:D81A`, `02:D826`, `02:D82E` |
| Captured actor direct page | +$30 | 1 | The actor scan requires zero before assigning the source argument. Reaction 3 overwrites it with 30 and does not gate its first update on that value. The release request clears it. | `01:A5DD`, `01:A60E`, `02:DB84`, `02:DB9B` |
| Captured actor direct page | +$33 | 1 | Response code in bits 0 through 2, inner phase in bits 3 and 4, axis selection in bit 5. Reaction 3 with input $03 becomes $8B on setup. Bit 6 can be cleared by the outside-camera path. | `01:A608`, `02:DB3F`, `02:DB48`, `02:DB88`, `02:DB8E`, `02:DCCE`, `02:DB69`, `39:9C5F` |
| Shared low RAM | $0000 | 2 | Reused scratch. The binding scan zero-extends a weapon column here. Later the capture dispatcher overwrites the low byte with the reaction phase offset. | `01:A5E4`, `01:A5E7`, `01:A5F9`, `02:DB4C`, `02:DD0A` |
| Shared low RAM | $0002 | 1 | Binding argument. The ordinary scan sets 60 and the charged scan 1 before copying the value to eligible actors. | `01:A508`, `01:B9DC`, `01:A60B` |
| Shared low RAM | $0010 | 2 | Stride of the reviewed actor scan, $40 bytes. | `01:A5B0`, `01:A61A` |
| Shared low RAM | $0014 | 2 | Exclusive address $10D8. Starting at $0D18 with the $40 stride admits 15 records. | `01:A5B6`, `01:A5B9`, `01:A61D` |
| Gravity Well weapon record at $10D8 | +$00 | 1 | Both recognized weapon IDs require a nonzero active byte. This test is separate from checking the primary routine. | `02:DDE6`, `02:DDE9` |
| Gravity Well weapon record at $10D8 | +$0A | 1 | ID $0C requires the extra +$0E gate. ID $15 bypasses that gate. Other IDs fail the source test. | `02:DDD6`, `02:DDD9`, `02:DDDD` |
| Gravity Well weapon record at $10D8 | +$0E | 1 | Ordinary source state must be nonzero. Its charged counterpart does not take this conditional branch. | `02:DDE1`, `02:DDE4` |
| Gravity Well weapon record at $10D8 | +$30 | 1 | The source slot must keep this byte at zero, independently of the captured target byte with the same offset. | `02:DDEB`, `02:DDEE` |
| X3 ROM bank $06 | $E4A5 | 2 | Directory base. Each receiver contributes a two-byte relative displacement at twice its ID. Row $12 contributes $02A6, reaching $06:E74B. Row $01 contributes $019C, reaching $06:E641. Columns $0C and $15 yield 3 in the first row and 0 in the second. | `01:A5F2`, `01:A5F4`, `01:A5F9`, `01:A5FD`, `01:A601` |
| X3 data bank $06 | $BC06 | 8 | Four signed 16-bit integer displacements at twice the clock phase. The sequence is +1, -1, -1, +1 pixels. Either axis uses the same table. | `02:DCDC`, `02:DCDE`, `02:DCF0`, `02:DCF2` |
| Shared low RAM | $1E5D | 2 | Camera left in integer pixels. The outer test compares wrapped actor X minus camera left plus 64 against 384. | `02:D58F`, `02:D593`, `02:D596` |
| Shared low RAM | $1E60 | 2 | Camera top in integer pixels. The outer test compares wrapped actor Y minus camera top plus 64 against 352. | `02:D59E`, `02:D5A2`, `02:D5A5` |
| Neon Tiger direct page | +$36 | 1 | Charge units. Nonzero starts a ten-dispatch interval and spends one unit at expiry. The action moves whether the interval expires or not. | `13:E332`, `13:E35B`, `13:E367` |
| Neon Tiger direct page | +$39 | 1 | Initial recoil preset 30, replaced by a ten-count interval when charge remains. Independent of the longer flash count. | `13:DE73`, `13:E338`, `13:E35F`, `13:E365` |
| Neon Tiger direct page | +$1A | 4 | Two signed velocity words. Setup picks horizontal speed minus or plus one and upward speed two. Side contact clears both horizontal bytes before the floor test. | `13:E346`, `13:E348`, `13:E34A`, `13:E34E`, `13:E37A`, `13:E37C` |
| Neon Tiger direct page | +$2B | 1 | Terrain mask. Either low bit suppresses horizontal speed and bit 2 reloads the counter to 90 on landing. Both can apply together. | `13:E374`, `13:E376`, `13:E37E`, `13:E384` |
| Toxic Seahorse direct page | +$2F | 1 | Any nonzero value selects airborne stagger movement. A floor correction that clears this byte takes effect on the following delay test. | `13:E962`, `13:E973`, `13:E975`, `13:E97B` |
| Toxic Seahorse direct page | +$39 | 1 | Stagger action count. The surviving hit presets 60. The first action replaces it with 50, and only later grounded dispatches spend it. | `13:E677`, `13:E960`, `13:E980` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `39:9BB2` | `F6 9D` | `39` | `39:9DF6` | `39:9BAD` | Combat at primary offset $02 in the Hornet program-bank table. |
| `39:9BB6` | `BC 9B` | `39` | `39:9BBC` | `39:9BAD` | Captured at primary offset $06 in the same table. |
| `39:9BB8` | `0E 9C` | `39` | `39:9C0E` | `39:9BAD` | Release at primary offset $08 in the same table. |
| `13:DCA9` | `40 DE` | `13` | `13:DE40` | `13:DCA4` | Tiger primary offset $02 enters ordinary combat. |
| `13:DECE` | `2A E3` | `13` | `13:E32A` | `13:DE4A` | Tiger action $0E selects recoil from the eight-entry word table at $13:DEC0. |
| `13:E49A` | `41 E6` | `13` | `13:E641` | `13:E495` | Seahorse primary offset $02 enters ordinary combat. |
| `13:E6D2` | `5A E9` | `13` | `13:E95A` | `13:E64B` | Seahorse action $0A selects stagger from the six-entry word table at $13:E6C8. |
| `02:DB70` | `0A DD` | `02` | `02:DD0A` | `02:DB50` | Reaction 3 uses byte offset four at $02:DB6C after subtracting one and doubling. |
| `02:DD10` | `82 DB` | `02` | `02:DB82` | `02:DD0D` | Inner phase zero selects first-capture setup. |
| `02:DD12` | `14 DD` | `02` | `02:DD14` | `02:DD0D` | Inner phase one selects the source check at byte offset two. |
| `39:9DFB` | `64 DF 02` | encoded | `02:DF64` | `39:9DFA` | Tick in normal Hornet combat. |
| `39:9BF2` | `64 DF 02` | encoded | `02:DF64` | `39:9BF1` | Tick in the separate periodic capture path. |
| `13:DE45` | `64 DF 02` | encoded | `02:DF64` | `13:DE44` | Tick before Tiger action selection. |
| `13:E646` | `64 DF 02` | encoded | `02:DF64` | `13:E645` | Tick before Seahorse action selection. |
| `39:9C0B` | `3F DB 02` | encoded | `02:DB3F` | `39:9C0A` | Tail transfer from a surviving captured update. |
| `02:DD15` | `D3 DD` | `02` | `02:DDD3` | `02:DD14` | Test the source on active holds. |
| `02:DD1A` | `97 DB` | `02` | `02:DB97` | `02:DD19` | Select a later release after losing the source. |
| `02:DD1D` | `CE DC` | `02` | `02:DCCE` | `02:DD1C` | Execute the signed shake while the source survives. |
| `02:DB5A` | `36 D6 02` | encoded | `02:D636` | `02:DB59` | Refresh visibility before the outer gate. |
| `02:DB5E` | `8A D5 02` | encoded | `02:D58A` | `02:DB5D` | Apply the outer camera bounds to the reaction result. |
| `39:9C1F` | `12 D8 02` | encoded | `02:D812` | `39:9C1E` | Integrate only Y on a latched fall. |
| `39:9C23` | `F7 C0 04` | encoded | `04:C0F7` | `39:9C22` | Check the proposed fall against terrain. |
| `39:9C62` | `F6 9D` | `39` | `39:9DF6` | `39:9C61` | Transfer directly into combat following a surviving release. |
| `01:A50C` | `AB A5` | `01` | `01:A5AB` | `01:A50B` | Ordinary actor scan with argument 60. |
| `01:B9E0` | `AB A5` | `01` | `01:A5AB` | `01:B9DF` | Charged actor scan with argument 1. |
| `13:E36D` | `F8 D6 02` | encoded | `02:D6F8` | `13:E36C` | Integrate Tiger movement after setup. |
| `13:E371` | `F7 C0 04` | encoded | `04:C0F7` | `13:E370` | Resolve side and floor contact for recoil. |
| `13:E978` | `F8 D6 02` | encoded | `02:D6F8` | `13:E977` | Advance an airborne stagger update. |
| `13:E97C` | `F7 C0 04` | encoded | `04:C0F7` | `13:E97B` | The stagger calls terrain without falling through to the delay. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:DF64

Handle a zero counter without row restoration.

```asm
; Source    M   X   Instruction       Interpretation
02:DF64   8   8   LDA $37           ; The three active boss callers supply byte A and indexes. Read the counter before the action.
02:DF66   8   8   BNE $02:DF6D      ; Nonzero selects the active path.
02:DF68   8   8   LDA $38           ; On zero, use the complete saved attribute byte.
02:DF6A   8   8   TSB $11           ; OR the saved byte into the current byte. Neither receiver nor count changes.
02:DF6C   8   8   RTL               ; This route leaves incoming carry unchanged.
```

### 02:DF6D

Apply the shared phase and consume one active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:DF6D   8   8   LDA #$0E
02:DF6F   8   8   TRB $11           ; Remove bits 1 through 3 from the current attributes, preserving the other bits.
02:DF71   8   8   LDA $09CC         ; Read the global clock independently of this timer.
02:DF74   8   8   LSR A
02:DF75   8   8   LSR A             ; The second shift moves original bit 1 into carry.
02:DF76   8   8   BCC $02:DF7C      ; Skip the first OR on phases 0 and 1 modulo four.
02:DF78   8   8   LDA $38
02:DF7A   8   8   TSB $11           ; On phases 2 and 3 merge the saved byte.
02:DF7C   8   8   DEC $37           ; Consume one count after choosing the phase.
02:DF7E   8   8   BNE $02:DF89      ; A remaining count leaves the receiver unchanged.
02:DF80   8   8   LDA $38
02:DF82   8   8   TSB $11           ; The 1 to 0 edge always merges the saved byte, including phases 0 and 1.
02:DF84   8   8   LDA $1F57         ; Use the current shared saved row on the expiry edge.
02:DF87   8   8   STA $28           ; Restore the live receiver before any subsequent action.
02:DF89   8   8   RTL               ; Carry on this path reflects clock bit 1. The callers below reload the action unconditionally.
```

### 39:9BA9

Select the Hornet primary routine.

```asm
; Source    M   X   Instruction       Interpretation
39:9BA9   8   8   SEP #$30          ; Force byte registers before indexing the six-word program-bank table.
39:9BAB   8   8   LDX $01           ; Read the primary byte as an unscaled even displacement.
39:9BAD   8   8   JMP ($9BB0,X)     ; $02 selects combat, $06 the captured update and $08 its release.
```

### 39:9DF6

In normal combat, tick, move, then scan.

```asm
; Source    M   X   Instruction       Interpretation
39:9DF6   8   8   JSL $04D8D5       ; Run the shared prepass.
39:9DFA   8   8   JSL $02DF64       ; Advance the current flash before reading the action.
39:9DFE   8   8   LDX $02           ; Read the action regardless of carry, zero or negative on return.
39:9E00   8   8   JSR ($9E76,X)     ; Run the selected action, including the pullback reached after capture.
39:9E03   8   8   JSL $04CB74       ; The weapon scan sees the post-action receiver.
39:9E07   8   8   BMI $39:9E4D      ; A negative result bypasses the ordinary flash setup.
39:9E09   8   8   BNE $39:9E39      ; A surviving positive hit installs the ordinary timer.
39:9E0B   8   8   LDA $27
39:9E0D   8   8   BEQ $39:9E4D      ; A zero result still checks remaining HP.
```

### 39:9E39

A surviving ordinary hit arms the next update.

```asm
; Source    M   X   Instruction       Interpretation
39:9E39   8   8   LDA #$21
39:9E3B   8   8   JSL $018000       ; Issue the ordinary hit notification.
39:9E3F   8   8   LDA #$3C
39:9E41   8   8   STA $37           ; Set the counter to 60 after this update already ran the helper.
39:9E43   8   8   LDA #$01
39:9E45   8   8   STA $28           ; Select receiver 1 for this ordinary hit.
39:9E47   8   8   LDA #$0E
39:9E49   8   8   TRB $11           ; Clear attribute bits 1 through 3 immediately.
39:9E4B   8   8   BRA $39:9E5F      ; Go to publication without another tick.
```

### 39:9BBC

Choose charged or periodic handling on each captured update.

```asm
; Source    M   X   Instruction       Interpretation
39:9BBC   8   8   LDA $35
39:9BBE   8   8   BNE $39:9BCA      ; A nonzero latch means the pose is already installed.
39:9BC0   8   8   INC $35           ; Record the first captured update.
39:9BC2   8   8   LDA #$08
39:9BC4   8   8   STA $0B           ; Save pose selector 8.
39:9BC6   8   8   JSL $04B967       ; Initialize that pose.
39:9BCA   8   8   LDA $1FFF         ; Sample global flags on every captured dispatch.
39:9BCD   8   8   BIT #$08
39:9BCF   8   8   BEQ $39:9BD9      ; Bit 3 clear allows the ordinary pulse sequence to start or continue.
39:9BD1   8   8   LDA #$04
39:9BD3   8   8   TSB $35           ; Latch a future fall without clearing the other reaction bits.
39:9BD5   8   8   STZ $03           ; Set the action substate to zero.
39:9BD7   8   8   BRA $39:9C0A      ; Skip both pulse damage and the timer helper on this charged update.
```

### 39:9BD9

Use post-decrement flash values as the damage clock.

```asm
; Source    M   X   Instruction       Interpretation
39:9BD9   8   8   LDA $35
39:9BDB   8   8   BIT #$02
39:9BDD   8   8   BNE $39:9BF1      ; Skip setup after the first visit with the global charged flag clear.
39:9BDF   8   8   LDA #$02
39:9BE1   8   8   TSB $35           ; Latch periodic setup separately from the charged-fall bit.
39:9BE3   8   8   LDA #$78
39:9BE5   8   8   STA $37           ; Start a 120-count sequence.
39:9BE7   8   8   LDA #$21
39:9BE9   8   8   JSL $018000       ; Issue the initial notification before consuming the first count.
39:9BED   8   8   LDA #$0E
39:9BEF   8   8   TRB $11           ; Clear bits 1 through 3 before the helper re-evaluates the global phase.
39:9BF1   8   8   JSL $02DF64       ; Spend one count immediately, including on the setup call.
39:9BF5   8   8   LDA $37           ; Read the resulting byte independently of the return flags.
39:9BF7   8   8   AND #$1F
39:9BF9   8   8   CMP #$02          ; Require remainder 2 modulo 32. Starting at 120 gives 98, 66, 34 and 2.
39:9BFB   8   8   BNE $39:9C0A      ; Other values proceed to the reaction without losing HP.
39:9BFD   8   8   LDA #$21
39:9BFF   8   8   JSL $018000       ; Notify before debiting health.
39:9C03   8   8   DEC $27           ; Debit one point on active calls 22, 54, 86 and 118.
39:9C05   8   8   BNE $39:9C0A      ; A surviving pulse continues to the reaction.
39:9C07   8   8   JMP $9E4D         ; A lethal final pulse takes defeat before any source-loss check.
```

### 39:9C0A

Hand a surviving hold to the reaction dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
39:9C0A   8   8   JML $02DB3F       ; Tail transfer. The ordinary fight action and weapon scan are bypassed here.
```

### 02:DB3F

Decode the packed reaction byte into two independent table offsets.

```asm
; Source    M   X   Instruction       Interpretation
02:DB3F   8   8   LDA $33
02:DB41   8   8   AND #$07          ; Use the low three bits for the one-based reaction code.
02:DB43   8   8   DEC A             ; Subtract one before doubling. There is no bounds test here.
02:DB44   8   8   ASL A
02:DB45   8   8   TAX               ; Code 3 selects byte offset 4.
02:DB46   8   8   LDA $33
02:DB48   8   8   AND #$18          ; Bits 3 and 4 carry the inner phase.
02:DB4A   8   8   LSR A
02:DB4B   8   8   LSR A
02:DB4C   8   8   STA $0000         ; Save the even phase offset 0, 2, 4 or 6 after two shifts.
02:DB4F   8   8   PHP               ; Save byte widths across reaction handlers which can leave both registers wide.
02:DB50   8   8   JSR ($DB6C,X)     ; Use the derived byte offset into the program-bank table. Only the reaction 3 entry is followed here.
```

### 02:DB53

Branch on handler carry before restoring caller flags.

```asm
; Source    M   X   Instruction       Interpretation
02:DB53   8   8   BCS $02:DB58      ; Test carry from the selected operation before restoring the original status. This branch also accepts wide registers from the shake. Its encoding is width independent.
02:DB55   8   8   PLP               ; Carry clear restores status and bypasses the visibility call.
```

### 02:DB56

Bypass visibility on a clear return.

```asm
; Source    M   X   Instruction       Interpretation
02:DB56   8   8   BRA $02:DB5D      ; After PLP, byte widths are those of the captured caller. Both exits still reach the offscreen test.
```

### 02:DB58

Recover widths on the carry-set path.

```asm
; Source    M   X   Instruction       Interpretation
02:DB58  16  16   PLP               ; Restore saved byte widths. The shake arrives wide while setup and source loss arrive narrow. Both use the same single-byte PLP.
```

### 02:DB59

Run common visibility and removal checks after the reaction.

```asm
; Source    M   X   Instruction       Interpretation
02:DB59   8   8   JSL $02D636       ; Carry-set paths refresh visibility, including initialization and source loss.
02:DB5D   8   8   JSL $02D58A       ; Check the offscreen condition after either path.
02:DB61   8   8   BCC $02:DB6B      ; Carry clear preserves the phase chosen by the reaction.
02:DB63   8   8   LDA #$04
02:DB65   8   8   STA $01           ; An out-of-bounds result can supersede the pending release with primary routine 4.
02:DB67   8   8   LDA #$40
02:DB69   8   8   TRB $33           ; Clear flag $40 in the packed reaction byte.
02:DB6B   8   8   RTL
```

### 02:DD0A

Dispatch reaction three using its phase offset.

```asm
; Source    M   X   Instruction       Interpretation
02:DD0A   8   8   LDX $0000         ; Read the low scratch byte written at $02:DB4C.
02:DD0D   8   8   JMP ($DD10,X)     ; Two reviewed entries, zero for setup and two for holding. Other raw offsets are unguarded.
```

### 02:DB82

Set the active phase on first capture.

```asm
; Source    M   X   Instruction       Interpretation
02:DB82   8   8   LDA #$1E
02:DB84   8   8   STA $30           ; Write 30 without starting a decrement loop here.
02:DB86   8   8   LDA #$18
02:DB88   8   8   TRB $33           ; Remove old phase bits 3 and 4.
02:DB8A   8   8   LDA #$88
02:DB8C   8   8   ORA $33
02:DB8E   8   8   STA $33           ; Set bits 7 and 3, retaining the reaction code and direction flag.
02:DB90   8   8   SEC               ; Request visibility work. No source lookup or shake occurs on this entry.
02:DB91   8   8   RTS
```

### 02:DD14

Check the source only on later captured dispatches.

```asm
; Source    M   X   Instruction       Interpretation
02:DD14   8   8   JSR $DDD3         ; The source validator returns a separate carry result.
02:DD17   8   8   BCS $02:DD1C      ; A valid slot allows the shake.
02:DD19   8   8   JMP $DB97         ; A missing source selects release without a final shake.
```

### 02:DD1C

Apply a shake with the source still present.

```asm
; Source    M   X   Instruction       Interpretation
02:DD1C   8   8   JSR $DCCE         ; The helper sets 16-bit A and indexes on either axis.
```

### 02:DD1F

Return after a wide shake.

```asm
; Source    M   X   Instruction       Interpretation
02:DD1F  16  16   RTS               ; Both registers remain 16-bit with carry set. The enclosing PHP and PLP handle restoration.
```

### 02:DB97

Request release at the next primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:DB97   8   8   LDA #$08
02:DB99   8   8   STA $01           ; Select routine 8. This does not immediately run the fall or recovery.
02:DB9B   8   8   STZ $30           ; Clear the auxiliary capture byte.
02:DB9D   8   8   SEC               ; Request the visibility pass before returning.
02:DB9E   8   8   RTS
```

### 02:DDD3

Validate the first weapon slot by identity and state.

```asm
; Source    M   X   Instruction       Interpretation
02:DDD3   8   8   PHP               ; Save caller flags before the byte checks.
02:DDD4   8   8   SEP #$20
02:DDD6   8   8   LDA $10E2         ; Read weapon slot $10D8 plus $0A.
02:DDD9   8   8   CMP #$15
02:DDDB   8   8   BEQ $02:DDE6      ; ID $15 bypasses the extra test of slot byte $0E.
02:DDDD   8   8   CMP #$0C
02:DDDF   8   8   BNE $02:DDF3      ; Any other ID except $0C rejects the source.
02:DDE1   8   8   LDA $10E6
02:DDE4   8   8   BEQ $02:DDF3      ; ID $0C additionally requires nonzero slot byte $0E.
02:DDE6   8   8   LDA $10D8
02:DDE9   8   8   BEQ $02:DDF3      ; Both source IDs require a live slot.
02:DDEB   8   8   LDA $1108
02:DDEE   8   8   BNE $02:DDF3      ; Both also require a zero byte at +$30. The primary routine at +$01 is not checked.
02:DDF0   8   8   PLP               ; Restore status before returning the success flag.
```

### 02:DDF1

Return a valid source.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF1   8   8   SEC               ; Set carry after PLP so the status restoration cannot erase the result.
02:DDF2   8   8   RTS
```

### 02:DDF3

Restore flags on a failed source test.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF3   8   8   PLP               ; Leave the source and actor records unchanged.
```

### 02:DDF4

Signal an invalid source.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF4   8   8   CLC               ; Clear carry to request release.
02:DDF5   8   8   RTS
```

### 02:DCCE

Apply the common horizontal shake.

```asm
; Source    M   X   Instruction       Interpretation
02:DCCE   8   8   LDA $33
02:DCD0   8   8   BIT #$20
02:DCD2   8   8   BNE $02:DCE8      ; Bit 5 set changes the destination to Y. Code $03 with no extra flags uses X.
02:DCD4   8   8   REP #$30          ; Widen both A and indexes.
02:DCD6  16  16   LDA $09CC
02:DCD9  16  16   AND #$0003        ; Keep the global clock modulo four.
02:DCDC  16  16   ASL A             ; Use two bytes per signed delta.
02:DCDD  16  16   TAX
02:DCDE  16  16   LDA $BC06,X       ; Read +1, -1, -1, +1 from DBR:$BC06 using the X3 data bank $06.
02:DCE1  16  16   CLC
02:DCE2  16  16   ADC $05
02:DCE4  16  16   STA $05           ; Change only the integer X word. The fraction survives.
02:DCE6  16  16   SEC               ; Return set carry to the outer dispatcher.
02:DCE7  16  16   RTS
```

### 02:DCE8

The optional vertical branch changes only the coordinate destination.

```asm
; Source    M   X   Instruction       Interpretation
02:DCE8   8   8   REP #$30          ; Use the same 16-bit arithmetic as the X path.
02:DCEA  16  16   LDA $09CC
02:DCED  16  16   AND #$0003        ; Mask the clock to two bits.
02:DCF0  16  16   ASL A
02:DCF1  16  16   TAX
02:DCF2  16  16   LDA $BC06,X       ; Read the same four signed words.
02:DCF5  16  16   CLC
02:DCF6  16  16   ADC $08
02:DCF8  16  16   STA $08           ; Apply the delta to the integer Y word without touching the fraction.
02:DCFA  16  16   SEC               ; Return carry set with wide registers.
02:DCFB  16  16   RTS
```

### 02:D58A

Compare integer position to the outer camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D         ; Subtract camera left from integer actor X modulo 65536.
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040        ; Bias by 64.
02:D596  16   8   CMP #$0180
02:D599  16   8   BCS $02:D5A8      ; Carry set for X outside [-64,320). Keep it through SEP and return.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60         ; Otherwise test integer Y relative to the camera top.
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; Y outside [-64,288) sets carry.
02:D5A8  16   8   SEP #$20          ; Restore byte A while leaving the boundary result in carry.
02:D5AA   8   8   RTL
```

### 39:9C0E

Separate an ordinary release from a latched charged fall.

```asm
; Source    M   X   Instruction       Interpretation
39:9C0E   8   8   LDA $35
39:9C10   8   8   BIT #$04
39:9C12   8   8   BEQ $39:9C42      ; Without the charged latch, skip falling and impact damage.
39:9C14   8   8   LDA $03
39:9C16   8   8   BNE $39:9C1E      ; A nonzero substate skips speed setup. The charged hold cleared this byte.
39:9C18   8   8   LDA #$F8
39:9C1A   8   8   STA $1D           ; Set the stored vertical high byte to -8, which means downward motion.
39:9C1C   8   8   STZ $1C           ; Clear only the vertical fraction of velocity. Horizontal speed survives.
39:9C1E   8   8   JSL $02D812       ; Apply vertical movement without an X update.
39:9C22   8   8   JSL $04C0F7       ; Resolve terrain after movement.
39:9C26   8   8   LDA $2B
39:9C28   8   8   BIT #$04
39:9C2A   8   8   BEQ $39:9C56      ; Only floor bit 2 permits impact. Other outcomes bypass flash ticking and ordinary movement.
39:9C2C   8   8   LDA $27
39:9C2E   8   8   CMP #$07
39:9C30   8   8   BPL $39:9C37      ; For ordinary positive boss HP, seven or more survives the six-point loss.
39:9C32   8   8   STZ $27           ; At six or less, set HP to zero.
39:9C34   8   8   JMP $9E4D         ; Enter defeat without resuming combat.
```

### 39:9C37

Prepare a surviving release.

```asm
; Source    M   X   Instruction       Interpretation
39:9C37   8   8   SEC
39:9C38   8   8   SBC #$06          ; Subtract six only after a surviving charged impact.
39:9C3A   8   8   STA $27           ; Commit the new HP.
39:9C3C   8   8   LDA #$21
39:9C3E   8   8   JSL $018000       ; Issue an impact notification.
39:9C42   8   8   LDA #$78          ; An ordinary release joins here.
39:9C44   8   8   STA $37           ; Reload 120 without writing the live receiver.
39:9C46   8   8   LDA #$04
39:9C48   8   8   STA $02           ; Use the dive and return action.
39:9C4A   8   8   STA $03           ; Start its pullback substate immediately.
39:9C4C   8   8   LDA #$04
39:9C4E   8   8   STA $0B           ; Record pose selector 4.
39:9C50   8   8   JSL $04B967       ; Install pose 4 before resuming.
39:9C54   8   8   BRA $39:9C59      ; Skip the fall-only exit.
```

### 39:9C56

Exit an airborne release.

```asm
; Source    M   X   Instruction       Interpretation
39:9C56   8   8   JMP $9E5F         ; Publish state and tick the pose without reaching $02:DF64.
```

### 39:9C59

Resume on the release dispatch itself.

```asm
; Source    M   X   Instruction       Interpretation
39:9C59   8   8   LDA #$02
39:9C5B   8   8   STA $01           ; Set primary routine 2.
39:9C5D   8   8   STZ $35           ; Clear the pose, pulse and fall latches.
39:9C5F   8   8   STZ $33           ; Discard the packed reaction.
39:9C61   8   8   JMP $9DF6         ; Jump directly into combat. Its helper consumes one of the 120 counts before action selection.
```

### 02:D812

Subtract upward-positive speed from the fractional Y pair.

```asm
; Source    M   X   Instruction       Interpretation
02:D812   8   8   PHP               ; Save the byte widths of the caller.
02:D813   8   8   REP #$20
02:D815  16   8   LDA $07           ; Take the position fraction and integer low byte as a word.
02:D817  16   8   SEC
02:D818  16   8   SBC $1C           ; Subtract the signed vertical velocity.
02:D81A  16   8   STA $07           ; Store the low 16 bits before updating the high byte.
02:D81C  16   8   SEP #$20
02:D81E   8   8   BIT $1D           ; Test the speed sign without disturbing borrow.
02:D820   8   8   BMI $02:D82A      ; A negative stored velocity takes the $FF sign-extension path.
02:D822   8   8   LDA $09
02:D824   8   8   SBC #$00          ; A nonnegative speed propagates only the borrow.
02:D826   8   8   STA $09           ; Store the top integer byte.
02:D828   8   8   PLP               ; Restore the caller flags.
```

### 02:D829

Return for the nonnegative path.

```asm
; Source    M   X   Instruction       Interpretation
02:D829   8   8   RTL               ; Return with the original byte widths.
```

### 02:D82A

Complete a downward step.

```asm
; Source    M   X   Instruction       Interpretation
02:D82A   8   8   LDA $09
02:D82C   8   8   SBC #$FF          ; Subtract $FF with the borrow from the low word.
02:D82E   8   8   STA $09           ; Update the high position byte while preserving the separately stored fraction.
02:D830   8   8   PLP               ; Restore caller status.
```

### 02:D831

Return after negative speed integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D831   8   8   RTL               ; Return with the original byte widths.
```

### 13:DCA0

Confirm byte widths for the Tiger caller.

```asm
; Source    M   X   Instruction       Interpretation
13:DCA0   8   8   SEP #$30          ; Explicitly narrow the accumulator and indexes.
13:DCA2   8   8   LDX $01
13:DCA4   8   8   JMP ($DCA7,X)     ; Use byte offset two for live combat.
```

### 13:DE40

Process Tiger motion even during a nonzero counter.

```asm
; Source    M   X   Instruction       Interpretation
13:DE40   8   8   JSL $04D8D5       ; Shared prepass.
13:DE44   8   8   JSL $02DF64       ; Run the existing timer before reading the action.
13:DE48   8   8   LDX $02           ; Load the action without testing carry or the attribute result.
13:DE4A   8   8   JSR ($DEC0,X)     ; Call the action by even displacement, with $0E identifying the knockback path.
13:DE4D   8   8   JSL $04CB74       ; Resolve incoming weapons after movement.
13:DE51   8   8   BMI $13:DE95      ; Defeat bypasses surviving-hit setup.
13:DE53   8   8   BNE $13:DE66      ; A surviving hit reaches the weapon-column checks.
13:DE55   8   8   LDA $27
13:DE57   8   8   BEQ $13:DE95      ; Zero HP still goes to defeat on a zero scan result.
13:DE59   8   8   LDA $09DA
13:DE5C   8   8   CMP #$74
13:DE5E   8   8   BEQ $13:DEA5      ; Player state $74 suppresses a passive contact pass.
13:DE60   8   8   JSL $04CB31       ; Check player contact only on this eligible path.
13:DE64   8   8   BRA $13:DEA5      ; Skip the surviving-hit handler.
```

### 13:DE66

Install an ordinary timer even when a special action is selected.

```asm
; Source    M   X   Instruction       Interpretation
13:DE66   8   8   LDA $1F2F         ; Load the accepted weapon column.
13:DE69   8   8   CMP #$0A
13:DE6B   8   8   BEQ $13:DE71      ; Column $0A selects the special displacement.
13:DE6D   8   8   CMP #$13
13:DE6F   8   8   BNE $13:DE81      ; Only $13 also selects it. All other columns skip to ordinary hit handling.
13:DE71   8   8   LDA #$1E
13:DE73   8   8   STA $39           ; Seed a 30-count action timer.
13:DE75   8   8   LDA #$0E
13:DE77   8   8   STA $02           ; Select action $0E.
13:DE79   8   8   STZ $03           ; Clear its substep.
13:DE7B   8   8   LDA #$12
13:DE7D   8   8   JSL $04B967       ; Install pose $12.
13:DE81   8   8   LDA #$21
13:DE83   8   8   JSL $018000       ; Issue a common hit notification.
13:DE87   8   8   LDA #$3C
13:DE89   8   8   STA $37           ; The hit update ends with flash count 60.
13:DE8B   8   8   LDA #$01
13:DE8D   8   8   STA $28           ; Use receiver 1 on the ordinary hit path.
13:DE8F   8   8   LDA #$0E
13:DE91   8   8   TRB $11           ; Clear attribute bits 1 through 3.
13:DE93   8   8   BRA $13:DEA5      ; Publish without another decrement.
```

### 13:E32A

Replace the remaining count on the next Tiger action.

```asm
; Source    M   X   Instruction       Interpretation
13:E32A   8   8   LDA $03
13:E32C   8   8   BNE $13:E35B      ; Nonzero substep skips the one-time velocity setup.
13:E32E   8   8   LDA #$F0
13:E330   8   8   STA $37           ; The common helper already changed 60 to 59. Overwrite that value with 240.
13:E332   8   8   LDA $36
13:E334   8   8   BEQ $13:E33A      ; When the charge byte is zero keep the previous action timer.
13:E336   8   8   LDA #$0A
13:E338   8   8   STA $39           ; Otherwise seed a ten-update interval.
13:E33A   8   8   LDA $11
13:E33C   8   8   BIT #$40
13:E33E   8   8   BEQ $13:E344      ; Facing bit 6 clear chooses positive horizontal velocity.
13:E340   8   8   LDA #$FF
13:E342   8   8   BRA $13:E346      ; Facing right uses -1 for the signed high byte.
```

### 13:E344

Initialize the knockback motion without a displacement yet.

```asm
; Source    M   X   Instruction       Interpretation
13:E344   8   8   LDA #$01          ; Choose horizontal high byte +1.
13:E346   8   8   STA $1B           ; Write the selected signed high byte.
13:E348   8   8   STZ $1A           ; Clear the horizontal fractional component.
13:E34A   8   8   STZ $1C           ; Clear the vertical fractional component.
13:E34C   8   8   LDA #$02
13:E34E   8   8   STA $1D           ; Set initial upward speed to two pixels per update.
13:E350   8   8   LDA #$40
13:E352   8   8   STA $1E           ; Use a quarter-pixel vertical increment in the acceleration helper.
13:E354   8   8   STZ $1F           ; Clear the horizontal acceleration byte.
13:E356   8   8   LDA #$04
13:E358   8   8   STA $03           ; Enter substep 4. The first movement occurs on a later update.
13:E35A   8   8   RTS
```

### 13:E35B

Apply movement and independently reload the flash on landing.

```asm
; Source    M   X   Instruction       Interpretation
13:E35B   8   8   LDA $36
13:E35D   8   8   BEQ $13:E369      ; Zero charge goes directly to the auxiliary call.
13:E35F   8   8   DEC $39           ; Only a nonzero charge spends this interval.
13:E361   8   8   BNE $13:E36C      ; Before expiry proceed directly to movement.
13:E363   8   8   LDA #$0A
13:E365   8   8   STA $39           ; Restart the ten-count interval.
13:E367   8   8   DEC $36           ; Remove one charge unit.
13:E369   8   8   JSR $E3BF         ; Refresh charge-dependent state before the movement call.
13:E36C   8   8   JSL $02D6F8       ; Apply acceleration and displacement.
13:E370   8   8   JSL $04C0F7       ; Resolve terrain before interpreting flags.
13:E374   8   8   LDA $2B
13:E376   8   8   BIT #$03
13:E378   8   8   BEQ $13:E37E      ; Any side flag clears horizontal velocity.
13:E37A   8   8   STZ $1A           ; Clear the fractional byte.
13:E37C   8   8   STZ $1B           ; Clear the signed high byte as well.
13:E37E   8   8   BIT #$04          ; Test the original flags for floor contact even after side contact.
13:E380   8   8   BEQ $13:E38C      ; Stay in knockback without a floor.
13:E382   8   8   LDA #$5A
13:E384   8   8   STA $37           ; On landing, replace the decremented count with 90. No receiver write occurs here.
13:E386   8   8   LDA #$04
13:E388   8   8   STA $02           ; Select action 4.
13:E38A   8   8   STZ $03           ; Reset the substep.
13:E38C   8   8   RTS
```

### 13:E493

Confirm the Seahorse dispatch convention.

```asm
; Source    M   X   Instruction       Interpretation
13:E493   8   8   LDX $01           ; The byte index convention follows the actor loop at $80:DCC6 and the adjacent action and substep fields.
13:E495   8   8   JMP ($E498,X)     ; Offset two enters combat via the program-bank table.
```

### 13:E641

Toxic Seahorse dispatch uses the same tick before movement.

```asm
; Source    M   X   Instruction       Interpretation
13:E641   8   8   JSL $04D8D5       ; Run the prepass.
13:E645   8   8   JSL $02DF64       ; Update any previous count.
13:E649   8   8   LDX $02           ; Read the action without testing the helper result.
13:E64B   8   8   JSR ($E6C8,X)     ; Use the even action offset to select motion.
13:E64E   8   8   JSL $04CB74       ; Scan incoming weapons using the resulting live row.
13:E652   8   8   BMI $13:E699      ; A lethal result bypasses timer setup.
13:E654   8   8   BNE $13:E660      ; A surviving hit enters the reaction logic.
13:E656   8   8   LDA $27
13:E658   8   8   BEQ $13:E699      ; Zero HP also selects defeat.
13:E65A   8   8   JSL $04CB31       ; Resolve passive contact when still eligible.
13:E65E   8   8   BRA $13:E6AD      ; Skip surviving-hit setup.
```

### 13:E660

Select the stagger and set the initial 60-count timer.

```asm
; Source    M   X   Instruction       Interpretation
13:E660   8   8   LDA $02
13:E662   8   8   CMP #$0A
13:E664   8   8   BEQ $13:E6AD      ; If already in action $0A, skip both timer setup and receiver changes.
13:E666   8   8   LDA $1F2F
13:E669   8   8   CMP #$0D
13:E66B   8   8   BEQ $13:E675      ; Column $0D enters stagger.
13:E66D   8   8   CMP #$21
13:E66F   8   8   BEQ $13:E675      ; Column $21 also enters stagger.
13:E671   8   8   CMP #$16
13:E673   8   8   BNE $13:E685      ; Only $16 additionally selects the special path.
13:E675   8   8   LDA #$3C
13:E677   8   8   STA $39           ; The action timer starts at 60 as well.
13:E679   8   8   LDA #$0A
13:E67B   8   8   STA $02           ; Select stagger.
13:E67D   8   8   STZ $03           ; Schedule the setup substep.
13:E67F   8   8   LDA #$02
13:E681   8   8   JSL $04B967       ; Select pose 2.
13:E685   8   8   LDA #$3C
13:E687   8   8   STA $37           ; Initialize the independent flash timer to 60.
13:E689   8   8   LDA #$0E
13:E68B   8   8   TRB $11           ; Clear the flash attribute bits.
13:E68D   8   8   LDA #$21
13:E68F   8   8   JSL $018000       ; Issue the hit notification.
13:E693   8   8   LDA #$01
13:E695   8   8   STA $28           ; Install receiver 1.
13:E697   8   8   BRA $13:E6AD      ; Leave both counters unchanged for the remainder of this update.
```

### 13:E95A

Count stagger setup as a flash update.

```asm
; Source    M   X   Instruction       Interpretation
13:E95A   8   8   LDA $03
13:E95C   8   8   BNE $13:E973      ; On later updates select the airborne or grounded path.
13:E95E   8   8   LDA #$32
13:E960   8   8   STA $39           ; Overwrite the action timer with 50. The flash timer has reached 59.
13:E962   8   8   LDA $2F
13:E964   8   8   BEQ $13:E96E      ; A zero flight byte skips velocity clearing.
13:E966   8   8   STZ $1A           ; Clear both velocity words for an airborne stagger.
13:E968   8   8   STZ $1B
13:E96A   8   8   STZ $1C
13:E96C   8   8   STZ $1D
13:E96E   8   8   LDA #$02
13:E970   8   8   STA $03           ; Select substep 2 without spending the first of the 50 updates.
13:E972   8   8   RTS
```

### 13:E973

An airborne update consumes flash time only.

```asm
; Source    M   X   Instruction       Interpretation
13:E973   8   8   LDA $2F
13:E975   8   8   BEQ $13:E980      ; Only a flight byte already zero on entry reaches the grounded delay.
13:E977   8   8   JSL $02D6F8       ; Move with acceleration.
13:E97B   8   8   JSL $04C0F7       ; Even if this corrects to the floor, return before decrementing the action timer.
13:E97F   8   8   RTS
```

### 13:E980

Compare expiry on the final grounded update.

```asm
; Source    M   X   Instruction       Interpretation
13:E980   8   8   DEC $39           ; Spend one of 50 grounded dispatches.
13:E982   8   8   BNE $13:E990      ; Wait until this delay reaches zero.
13:E984   8   8   LDA #$3C
13:E986   8   8   STA $37           ; Reload only the flash count. One setup, nine airborne and 50 grounded updates put the old count exactly at zero before this write.
13:E988   8   8   LDA #$01
13:E98A   8   8   STA $3A           ; Request a single jump.
13:E98C   8   8   STZ $02           ; Choose jump without rewriting the receiver.
13:E98E   8   8   STZ $03           ; Start its first substate on a later dispatch.
13:E990   8   8   RTS
```

### 01:A506

Start the ordinary Gravity Well scan.

```asm
; Source    M   X   Instruction       Interpretation
01:A506   8   8   LDA #$3C
01:A508   8   8   STA $0002         ; Place a 60-count argument in low scratch.
01:A50B   8   8   JSR $A5AB         ; Run the actor scan before subsequent pools.
```

### 01:B9DA

Start the charged scan.

```asm
; Source    M   X   Instruction       Interpretation
01:B9DA   8   8   LDA #$01
01:B9DC   8   8   STA $0002         ; Place a one-count argument in the same scratch byte.
01:B9DF   8   8   JSR $A5AB         ; Call the same actor scan used by the ordinary form.
```

### 01:A5AB

Configure the boss-capable actor pool.

```asm
; Source    M   X   Instruction       Interpretation
01:A5AB   8   8   REP #$30          ; Force both widths to 16 bits.
01:A5AD  16  16   LDA #$0040
01:A5B0  16  16   STA $0010         ; Store stride $40.
01:A5B3  16  16   LDA #$10D8
01:A5B6  16  16   STA $0014         ; Store exclusive limit $10D8.
01:A5B9  16  16   LDY #$0D18        ; Start at $0D18 for 15 possible actors.
01:A5BC  16  16   BRA $01:A5CF      ; Jump over the configuration for a different pool.
```

### 01:A5CF

Test eligibility and use a relative response directory.

```asm
; Source    M   X   Instruction       Interpretation
01:A5CF  16  16   SEP #$20          ; Use byte A while keeping 16-bit slot indexes.
01:A5D1   8  16   LDA $0000,Y
01:A5D4   8  16   BEQ $01:A616      ; Skip inactive slots.
01:A5D6   8  16   LDA $0001,Y
01:A5D9   8  16   CMP #$02
01:A5DB   8  16   BNE $01:A616      ; Require primary routine 2.
01:A5DD   8  16   LDA $0030,Y
01:A5E0   8  16   BNE $01:A616      ; A nonzero actor byte +$30 rejects a new binding.
01:A5E2   8  16   LDA $0A
01:A5E4   8  16   STA $0000         ; Use the weapon ID at source +$0A as the byte column.
01:A5E7   8  16   STZ $0001         ; Zero extend that column.
01:A5EA   8  16   REP #$20
01:A5EC  16  16   LDA $0028,Y
01:A5EF  16  16   AND #$00FF        ; Keep only the low byte of the actor receiver word.
01:A5F2  16  16   ASL A             ; Double the receiver number for the relative word index.
01:A5F3  16  16   TAX
01:A5F4  16  16   LDA $06E4A5,X     ; Read a relative word measured in bytes from $06:E4A5. Add the same base again when reading a response.
01:A5F8  16  16   CLC
01:A5F9  16  16   ADC $0000         ; Add the weapon column before the second indexed load.
01:A5FC  16  16   TAX
01:A5FD  16  16   LDA $06E4A5,X     ; Read a word, then keep only the selected low byte.
01:A601  16  16   AND #$00FF
01:A604  16  16   BEQ $01:A616      ; A zero response bypasses every capture write.
01:A606  16  16   SEP #$20
01:A608   8  16   STA $0033,Y       ; Initialize the packed reaction from the nonzero lookup.
01:A60B   8  16   LDA $0002
01:A60E   8  16   STA $0030,Y       ; Store the caller argument in the actor. Reaction three overwrites it on entry.
01:A611   8  16   LDA #$06
01:A613   8  16   STA $0001,Y       ; Change the selected actor to primary 6.
```

### 01:A616

Advance the scan from accepted or rejected records.

```asm
; Source    M   X   Instruction       Interpretation
01:A616   8  16   REP #$20          ; Return to word arithmetic even on an early byte-mode rejection.
01:A618  16  16   TYA
01:A619  16  16   CLC
01:A61A  16  16   ADC $0010         ; Add the configured stride.
01:A61D  16  16   CMP $0014
01:A620  16  16   BCS $01:A625      ; Stop at the exclusive limit.
01:A622  16  16   TAY
01:A623  16  16   BRA $01:A5CF      ; Continue with the next candidate in Y.
```

### 01:A625

Finish the source-side binding scan.

```asm
; Source    M   X   Instruction       Interpretation
01:A625  16  16   SEP #$30          ; Restore byte registers for the next pool.
01:A627   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boss-damage.md`
- `docs/parity/native-code/x3/x3-blast-hornet.md`
- `docs/parity/native-code/x3/x3-toxic-seahorse.md`
- `docs/parity/native-code/x3/x3-neon-tiger.md`
- `docs/bosses/review/X3-BlastHornet-details.md`
- `docs/parity/x3-gravity-well/README.md`
- `XSharp.Bosses.X3/Controllers/BlastHornetControl.cs`
- `XSharp.Bosses.X3/Controllers/BlastHornetGravityControl.cs`
- `XSharp.Bosses.X3/BlastHornet.cs`
- `XSharp.Tests/X3BlastHornetGravityTests.cs`
- `XSharp.Bosses.X3/Controllers/NeonTigerControl.cs`
- `XSharp.Tests/X3NeonTigerControlTests.cs`
- `XSharp.Bosses.X3/Controllers/ToxicSeahorseControl.cs`
- `XSharp.Tests/X3ToxicSeahorseControlTests.cs`

## Open questions

- Static X3 USA control flow only. The flash helper has no independent movement gate. Slot scheduling, pause and lag, visible flashing, live collisions and encounter parity were not measured.
- BlastHornetGravityControl remembers the charged argument at TryBind, whereas $39:9BD3 sets the fall latch only on a captured body update with global bit 3 set. Test a charged binding followed by loss of that bit before the first body dispatch. Reachability of this ordering remains unproven.
- BlastHornet.AdvanceGravity uses a managed reference and lifetime flags. The native source predicate reads the fixed $10D8 slot, with separate +$0E and +$30 gates. Check a slot that requests retirement before being cleared, or one that is reused. The outer camera rejection also needs a room trace.
- ToxicSeahorseControl.Stagger and the common flash helper imply a boundary at nine airborne motion calls. Compare eight and nine calls including the floor-correcting update, then 50 grounded calls. With no intervening hits or row changes, both cases reload 60. Only the latter has already restored the live receiver. Existing stagger tests distinguish flight and floor timing. No test was run here.
- No work-RAM relocation is used for these ROM entries. Absolute reads at $BC06 assume DBR $06 or its mirror. Only response 3 and its two expected phase offsets are traced. Other reactions, the auxiliary Tiger update and full terrain and visibility services are outside this analysis.
