# X3 — Charged Gravity Well platform in Catfish

Static X3 USA review, SHA1 B226F7EC59283B05C1E276E2F433893F45027CAC. The sole packaged type 3 selector $37 is stage $05 index 10, parameter 0 at (1080,896). The stage exports it as original_object with decimal ID 55. Functionally this is a rideable platform. Its receiver row $11 maps ordinary Gravity Well to zero and charged Gravity Well to response 5. That special response lets the body implement its own rise, 60-update hold after release and terrain-limited return. While the field remains active the platform can rise at 192/256 pixel per update up to an integer displacement of 192. A field ending early can leave a shorter rise. Returning speed is 224/256 pixel downward. The rider transfer precedes motion during rise but follows motion and precedes terrain correction during descent. The dispatcher sets both register widths to eight bits. Absolute actor data references follow the X3 DB $06 convention. The word directory is in program bank $80, mirrored by bank $00.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Platform direct page | +$01 | 1 | Even main-state offsets. 0 initializes, 2 processes ordinary support and descent, 4 retires, 6 rises, 8 holds and $0A delegates. | `01:CBA9`, `01:CBC5`, `01:CC47`, `01:A613`, `02:DD54`, `02:DD56` |
| Platform direct page | +$02 | 1 | Ordinary substate 0 rests and 2 descends. The capture scan changes main state without consulting this byte. | `01:CBC7`, `01:CC49`, `01:CC64`, `01:CC9C` |
| Platform direct page | +$04 | 3 | Horizontal coordinate, fraction followed by integer word. Initialization sets the horizontal speed to zero. | `80:DD12`, `02:D791`, `02:D795`, `02:D7A2` |
| Platform direct page | +$07 | 3 | Vertical coordinate with an eight-bit fraction at +$07 and integer pixels at +$08. Only the integer word determines the cap. | `01:CBCF`, `01:CCA4`, `02:D7A7`, `02:D7AB`, `02:D7BE` |
| Platform direct page | +$12 | 1 | Category 6 is used for the common submission pass. | `01:CBC1`, `01:CBE7`, `01:CC24`, `01:CC5A` |
| Platform direct page | +$1C | 2 | Signed 8.8 vertical speed subtracted from position. $00C0 rises by 0.75 pixel per step and $FF20 descends by 0.875. | `01:CBCB`, `01:CC02`, `01:CC50`, `02:D7A9` |
| Platform direct page | +$20 | 2 | Bank-relative rectangle pointer $C5D4 for solid contact and terrain checks. | `01:CBD6`, `01:CC92`, `01:CCBF` |
| Platform direct page | +$22 | 2 | X position at entry to the current body pass, in integer pixels. | `80:DD14`, `04:C085` |
| Platform direct page | +$24 | 2 | Y position at entry to the current body pass. Changes before and after the carry call are not interchangeable. | `80:DD18`, `04:C091` |
| Platform direct page | +$28 | 1 | Reaction row $11 copied from $06:E3A0, doubled for the relative offset directory. | `02:E18C`, `01:A5EC`, `01:A5F2` |
| Platform direct page | +$2B | 1 | Terrain flags. Only support bit 2 clears descending substate 2. | `01:CC92`, `01:CC96`, `01:CC98` |
| Platform direct page | +$2C | 1 | Preset $80 prevents underside crush. Support adds bit 0. The regular, rising, held and descending paths all test bit 0. | `01:CCBD`, `04:C021`, `04:C048`, `01:CC12`, `01:CC31`, `01:CC78`, `01:CC8A` |
| Platform direct page | +$30 | 1 | Capture lock/delay byte. Must be zero at bind time. Charged binding sets 1. Held updates zero it. | `01:A5DD`, `01:A60E`, `01:CC39` |
| Platform direct page | +$33 | 1 | Low three bits select reaction 5. Travel below the threshold sets bit 6, reaching it clears bit 6. Both $05 and $45 still dispatch to $02:DD4F. | `01:A608`, `02:DB41`, `01:CCAF`, `01:CCB6` |
| Platform direct page | +$34 | 1 | Countdown measured in state-8 updates. Seeded once on entering the rise, decremented only during the local hold. | `01:CC0A`, `01:CC3B` |
| Platform direct page | +$35 | 1 | Nonzero after the first state-6 update. Ordinary state 2 clears this latch even during descent. | `01:CBDE`, `01:CBF3`, `01:CC06`, `01:CC62` |
| Platform direct page | +$36 | 2 | Initial integer Y in pixels, 896 for the recorded placement if its origin is unchanged. A threshold of 192 gives integer Y=704 in the usual range. Starting with zero fraction, 255 upward steps give Y=704.75, so the next check already stops. | `01:CBD1`, `01:CCA1`, `01:CCA6` |
| Data bank $06 | $C5D4 | 10 | Two five-byte rectangles. Both have zero offsets, half-width 32, half-height 16 and a trailing zero. The first is used for player contact and the second for terrain. | `01:CBD6`, `01:CCBF`, `01:CC92` |
| Data bank $06 | $E39C | 5 | Defaults for $37 at $E28E plus $010E. The final three values copied to +$26 through +$28 are 1, 1 and $11. | `02:E172`, `02:E17F`, `02:E184`, `02:E189` |
| Data bank $06 | $E4C7 | 2 | Receiver $11's little-endian relative offset $020E. Add it to $06:E4A5 to obtain $06:E6B3 before applying the weapon column. | `01:A5F2`, `01:A5F4`, `01:A5F9` |
| Data bank $06 | $E6BF | 1 | Column $0C of receiver $11 is zero, so ordinary Gravity Well cannot bind this row in this loop. | `01:A5FD`, `01:A604` |
| Data bank $06 | $E6C8 | 1 | Column $15 is response 5. It leads to the independent body state sequence rather than generic reaction 4. | `01:A5FD`, `01:A608` |
| Body pool | $0D18 | 960 | Fifteen $40-byte records below $10D8. The gravity scan examines nonzero status, exact main state 2 and a zero delay. | `01:A5B0`, `01:A5B6`, `01:A5B9`, `01:A5D1`, `01:A5D6`, `01:A5DD` |
| Weapon slot $10D8 | +$00 | 1 | Nonzero status is required to retain the gravity state. | `02:DDE6` |
| Weapon slot $10D8 | +$0A | 1 | The liveness helper accepts charged ID $15 directly. ID $0C also needs +$0E nonzero. The separate response-table gate still excludes ordinary binding for this row. | `02:DDD6`, `02:DDDB`, `02:DDE1` |
| Weapon slot $10D8 | +$30 | 1 | Must be zero for the field to remain active, independently of the platform's own +$30. | `02:DDEB`, `02:DDEE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA9D` | `1A FC` | `80` | `80:FC1A` | `80:DD24` | Type $37 through the two-byte body directory. |
| `80:FC1B` | `A9 CB 01` | encoded | `01:CBA9` | `80:FC1A` | Only assigned bridge, a long call followed by RTS. |
| `01:CBAF` | `BB CB` | `01` | `01:CBBB` | `01:CBAB` | Initialize. |
| `01:CBB1` | `5A CC` | `01` | `01:CC5A` | `01:CBAB` | Ordinary update. |
| `01:CBB3` | `6E CC` | `01` | `01:CC6E` | `01:CBAB` | Rearm and retire. |
| `01:CBB5` | `E7 CB` | `01` | `01:CBE7` | `01:CBAB` | Gravity-controlled rise. |
| `01:CBB7` | `24 CC` | `01` | `01:CC24` | `01:CBAB` | Hold after field expiration. |
| `01:CBB9` | `55 CC` | `01` | `01:CC55` | `01:CBAB` | Delegate the alternate status. |
| `01:CC6A` | `73 CC` | `01` | `01:CC73` | `01:CC66` | Resting surface. |
| `01:CC6C` | `81 CC` | `01` | `01:CC81` | `01:CC66` | Descending surface. |
| `02:DB74` | `4F DD` | `02` | `02:DD4F` | `02:DB50` | Fifth reaction at $DB6C plus eight. Its return bypasses the rest of the dispatcher. |
| `01:CBBC` | `5C E1 02` | encoded | `02:E15C` | `01:CBBB` | Common defaults. |
| `01:CBE8` | `36 D6 02` | encoded | `02:D636` | `01:CBE7` | Submit the actor. |
| `01:CBF0` | `3F DB 02` | encoded | `02:DB3F` | `01:CBEF` | Run the selected gravity reaction. |
| `01:CC0E` | `BB CC` | `01` | `01:CCBB` | `01:CC0D` | Rising support test. |
| `01:CC17` | `7F C0 04` | encoded | `04:C07F` | `01:CC16` | Carry before rising. |
| `01:CC1B` | `9F CC` | `01` | `01:CC9F` | `01:CC1A` | Height cap. |
| `01:CC20` | `8E D7 02` | encoded | `02:D78E` | `01:CC1F` | Ascent integration. |
| `01:CC2D` | `BB CC` | `01` | `01:CCBB` | `01:CC2C` | Held support test. |
| `01:CC36` | `7F C0 04` | encoded | `04:C07F` | `01:CC35` | Held displacement. |
| `01:CC56` | `F6 DD 02` | encoded | `02:DDF6` | `01:CC55` | Alternate common handling. |
| `01:CC6F` | `17 D9 02` | encoded | `02:D917` | `01:CC6E` | Source rearm and release. |
| `01:CC74` | `BB CC` | `01` | `01:CCBB` | `01:CC73` | Stationary support. |
| `01:CC7D` | `7F C0 04` | encoded | `04:C07F` | `01:CC7C` | Carry at rest. |
| `01:CC82` | `BB CC` | `01` | `01:CCBB` | `01:CC81` | Contact before descent. |
| `01:CC85` | `8E D7 02` | encoded | `02:D78E` | `01:CC84` | Downward integration. |
| `01:CC8F` | `7F C0 04` | encoded | `04:C07F` | `01:CC8E` | Carry after integration. |
| `01:CC93` | `F7 C0 04` | encoded | `04:C0F7` | `01:CC92` | Terrain resolution. |
| `01:CCC0` | `AE BF 04` | encoded | `04:BFAE` | `01:CCBF` | Player against solid body. |
| `01:A50C` | `AB A5` | `01` | `01:A5AB` | `01:A50B` | Ordinary binding pass. |
| `01:B9E0` | `AB A5` | `01` | `01:A5AB` | `01:B9DF` | Charged binding pass. |
| `02:DD50` | `D3 DD` | `02` | `02:DDD3` | `02:DD4F` | Evaluate the live weapon slot. |
| `04:BFC8` | `5C CC 04` | encoded | `04:CC5C` | `04:BFC7` | Player overlap and penetration depth. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Snapshot the body position before indexing the selector table.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20          ; The normal active loop enters with byte registers. Use word A for both coordinate copies.
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save the current integer X at +$22.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save integer Y at +$24 before movement.
80:DD1A  16   8   SEP #$20          ; Restore byte A.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Remove the old submission flag.
80:DD20   8   8   LDA $0A           ; Read the type 3 selector.
80:DD22   8   8   ASL A             ; Double the byte ID for a local pointer word.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The slot for $37 is $FA2F plus $6E.
```

### 80:FC1A

Dispatch through the $37 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC1A   8   8   JSL $01CBA9       ; Long-call the body in bank $01.
80:FC1E   8   8   RTS               ; Return to the scheduler. RTS is independent of the wider X on retirement.
```

### 01:CBA9

Choose one of six states by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
01:CBA9   8   8   LDX $01           ; Use +$01 directly as an index, without another shift.
01:CBAB   8   8   JSR ($CBAF,X)     ; Six little-endian pointers occupy $CBAF through $CBBA.
01:CBAE   8   8   RTL               ; Return through the long-call bridge. Active widths are shown.
```

### 01:CBBB

Set the resting height, motion and two collision rectangles.

```asm
; Source    M   X   Instruction       Interpretation
01:CBBB   8   8   JSL $02E15C       ; The default loader uses index 5 times ($37 minus 1) and ends with byte widths.
01:CBBF   8   8   LDA #$06
01:CBC1   8   8   STA $12           ; Choose submission category 6.
01:CBC3   8   8   LDA #$02
01:CBC5   8   8   STA $01           ; Select the ordinary contact state.
01:CBC7   8   8   STZ $02           ; Start at rest in substate zero.
01:CBC9   8   8   REP #$20
01:CBCB  16   8   STZ $1C           ; Clear the Y speed word.
01:CBCD  16   8   STZ $1A           ; Clear the X speed word.
01:CBCF  16   8   LDA $08           ; Read the original integer Y before any rise.
01:CBD1  16   8   STA $36           ; Save it as the height reference. Landing does not rewrite this value.
01:CBD3  16   8   LDA #$C5D4
01:CBD6  16   8   STA $20           ; Point to the two five-byte records at DB:$C5D4.
01:CBD8  16   8   SEP #$20
01:CBDA   8   8   STZ $1F           ; Clear the upper motion auxiliary byte.
01:CBDC   8   8   STZ $1E           ; Clear the lower auxiliary byte.
01:CBDE   8   8   STZ $35           ; Allow the first gravity update to initialize the ascent.
01:CBE0   8   8   LDA #$00
01:CBE2   8   8   JSL $04B967       ; Select animation zero.
01:CBE6   8   8   RTS
```

### 01:CBE7

Run gravity handling, then start the ascent exactly once.

```asm
; Source    M   X   Instruction       Interpretation
01:CBE7   8   8   JSL $02D636       ; Submit this frame's pre-move position.
01:CBEB   8   8   JSL $04B94A       ; Advance the existing animation.
01:CBEF   8   8   JSL $02DB3F       ; Reaction 5 returns directly from its own branch to $CBF3, including on the release dispatch.
01:CBF3   8   8   LDA $35           ; Check the local initialization latch.
01:CBF5   8   8   BNE $01:CC0D      ; Later updates use the contact and travel path.
01:CBF7   8   8   LDA #$01
01:CBF9   8   8   JSL $04B967       ; Change to animation one.
01:CBFD   8   8   REP #$20
01:CBFF  16   8   LDA #$00C0        ; Set positive vertical speed $00C0. The integrator subtracts this speed from Y.
01:CC02  16   8   STA $1C           ; Store 192 subpixels upward per update.
01:CC04  16   8   SEP #$20
01:CC06   8   8   INC $35           ; Set the one-time latch.
01:CC08   8   8   LDA #$3C
01:CC0A   8   8   STA $34           ; Seed the eventual hold with 60. No movement or rider call occurs on this setup dispatch.
01:CC0C   8   8   RTS
```

### 01:CC0D

Repeat contact and movement while in the gravity state.

```asm
; Source    M   X   Instruction       Interpretation
01:CC0D   8   8   JSR $CCBB         ; Reset the top-contact flag and test the player.
01:CC10   8   8   LDA $2C
01:CC12   8   8   AND #$01          ; Require bit 0 to carry the rider.
01:CC14   8   8   BEQ $01:CC1A      ; Unoccupied platforms still evaluate the travel limit.
01:CC16   8   8   JSL $04C07F       ; Apply the position difference before this update's integration.
01:CC1A   8   8   JSR $CC9F         ; Check the current integer displacement against 192 pixels.
01:CC1D   8   8   BNE $01:CC23      ; A nonzero result stops movement without forcing a state change.
01:CC1F   8   8   JSL $02D78E       ; Integrate only while below the threshold. No terrain helper is called here.
01:CC23   8   8   RTS
```

### 01:CC24

Hold at the reached height after the field releases.

```asm
; Source    M   X   Instruction       Interpretation
01:CC24   8   8   JSL $02D636       ; Submit while held.
01:CC28   8   8   JSL $04B94A       ; Tick the animation.
01:CC2C   8   8   JSR $CCBB         ; Run a fresh contact check.
01:CC2F   8   8   LDA $2C
01:CC31   8   8   AND #$01
01:CC33   8   8   BEQ $01:CC39      ; Skip rider transfer without top contact.
01:CC35   8   8   JSL $04C07F       ; Use the saved integer delta, with no integration in this state.
01:CC39   8   8   STZ $30           ; Clear the shared reaction delay byte on every hold dispatch.
01:CC3B   8   8   DEC $34           ; Predecrement the countdown initialized on entering state 6.
01:CC3D   8   8   BNE $01:CC54      ; Return on nonzero. The sixtieth decrement triggers the return setup.
01:CC3F   8   8   LDA #$00
01:CC41   8   8   JSL $04B967       ; Restore animation zero.
01:CC45   8   8   LDA #$02
01:CC47   8   8   STA $01           ; Re-enter main state 2.
01:CC49   8   8   STA $02           ; Choose descending substate 2 with the same accumulator value.
01:CC4B   8   8   REP #$20
01:CC4D  16   8   LDA #$FF20        ; $FF20 is -224 as a signed word.
01:CC50  16   8   STA $1C           ; Subtraction converts this to downward movement. The first descending step occurs on a later dispatch.
01:CC52  16   8   SEP #$20
01:CC54   8   8   RTS
```

### 01:CC55

Alternate shared-state entry.

```asm
; Source    M   X   Instruction       Interpretation
01:CC55   8   8   JSL $02DDF6       ; Delegate state $0A to the common status routine. The charged sequence has no direct jump here.
01:CC59   8   8   RTS
```

### 01:CC5A

Ordinary update dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:CC5A   8   8   JSL $02D636       ; Request submission with the common camera check.
01:CC5E   8   8   JSL $04B94A       ; Advance the animation even before choosing motion.
01:CC62   8   8   STZ $35           ; Clear the ascent latch so a later capture can initialize again.
01:CC64   8   8   LDX $02           ; Use the even motion byte.
01:CC66   8   8   JSR ($CC6A,X)     ; Offset zero is stationary and two is descending.
01:CC69   8   8   RTS
```

### 01:CC6E

Shared retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:CC6E   8   8   JSL $02D917       ; Clear the source latch when present and clear the local slot. This helper returns with word indexes.
```

### 01:CC72

Return after retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:CC72   8  16   RTS               ; RTS does not depend on the index width.
```

### 01:CC73

At rest, provide a surface and carry standing players.

```asm
; Source    M   X   Instruction       Interpretation
01:CC73   8   8   JSR $CCBB         ; Contact helper overwrites +$2C before each test.
01:CC76   8   8   LDA $2C
01:CC78   8   8   AND #$01          ; Keep only the top support bit.
01:CC7A   8   8   BEQ $01:CC80      ; Otherwise no movement is applied to the player.
01:CC7C   8   8   JSL $04C07F       ; Apply this actor's integer displacement to the player.
01:CC80   8   8   RTS
```

### 01:CC81

Descend until terrain supplies support.

```asm
; Source    M   X   Instruction       Interpretation
01:CC81   8   8   JSR $CCBB         ; Check the rider against the pre-move rectangle.
01:CC84   8   8   JSL $02D78E       ; Integrate the signed velocity before transferring displacement.
01:CC88   8   8   LDA $2C
01:CC8A   8   8   AND #$01          ; Use the previously established top-contact bit.
01:CC8C   8   8   BEQ $01:CC92      ; No rider still leaves terrain handling active.
01:CC8E   8   8   JSL $04C07F       ; Transfer whole-pixel movement before any floor correction.
01:CC92   8   8   JSL $04C0F7       ; Run terrain resolution with the second five-byte rectangle.
01:CC96   8   8   LDA $2B
01:CC98   8   8   BIT #$04          ; Test only bit 2 of the terrain byte.
01:CC9A   8   8   BEQ $01:CC9E      ; Other contacts do not stop descent.
01:CC9C   8   8   STZ $02           ; Return to rest. This instruction does not clear velocity or snap to the originally saved height.
01:CC9E   8   8   RTS
```

### 01:CC9F

Compare integer height with the origin.

```asm
; Source    M   X   Instruction       Interpretation
01:CC9F   8   8   REP #$20
01:CCA1  16   8   LDA $36           ; Load the integer Y saved during initialization.
01:CCA3  16   8   SEC
01:CCA4  16   8   SBC $08           ; Compute saved Y minus current Y modulo 65536.
01:CCA6  16   8   CMP #$00C0        ; Test this word against $00C0. There is no fractional comparison.
01:CCA9  16   8   SEP #$20          ; The width change preserves N from CMP.
01:CCAB   8   8   BPL $01:CCB4      ; For normal stage heights, a displacement of at least 192 goes to the stop path.
01:CCAD   8   8   LDA #$40
01:CCAF   8   8   TSB $33           ; Set bit 6 in the reaction byte, preserving its low selector.
01:CCB1   8   8   LDA #$00          ; Return zero to authorize integration.
01:CCB3   8   8   RTS
```

### 01:CCB4

Hold the travel limit without zeroing the speed.

```asm
; Source    M   X   Instruction       Interpretation
01:CCB4   8   8   LDA #$40
01:CCB6   8   8   TRB $33           ; Clear bit 6 of the reaction byte without altering response 5.
01:CCB8   8   8   LDA #$01          ; Return one so the caller skips integration.
01:CCBA   8   8   RTS
```

### 01:CCBB

Prepare a new solid contact pass.

```asm
; Source    M   X   Instruction       Interpretation
01:CCBB   8   8   LDA #$80
01:CCBD   8   8   STA $2C           ; Replace the entire byte with $80. This clears old support and suppresses the underside crush check.
01:CCBF   8   8   JSL $04BFAE       ; The player contact helper can add bit zero. It restores the incoming processor status.
01:CCC3   8   8   RTS
```

### 02:E160

Verify the initializer's receiver index using the actual five-byte stride.

```asm
; Source    M   X   Instruction       Interpretation
02:E160  16  16   LDA $0A           ; The helper has already widened both registers at $02:E15C.
02:E162  16  16   AND #$00FF        ; Keep the ID without the parameter.
02:E165  16  16   DEC A             ; Convert it to a zero-based row.
02:E166  16  16   STA $0000         ; Retain that row for stride calculation.
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Four times the row plus the original row gives $010E for $37.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX               ; Use that offset for attributes at $06:E28E.
02:E173  16  16   STZ $1A
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Install main state 2.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Set +$26 to 1.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Set +$27 to 1.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Install receiver index $11 from $06:E3A0.
```

### 01:A506

Ordinary Gravity Well offers a different delay.

```asm
; Source    M   X   Instruction       Interpretation
01:A506   8   8   LDA #$3C
01:A508   8   8   STA $0002         ; The ordinary weapon supplies 60, but the zero response for this body prevents binding.
01:A50B   8   8   JSR $A5AB         ; Scan the ordinary body pool.
```

### 01:B9D8

Charged Gravity Well calls the same scan.

```asm
; Source    M   X   Instruction       Interpretation
01:B9D8  16   8   SEP #$20          ; The preceding word counter path restores byte A here.
01:B9DA   8   8   LDA #$01
01:B9DC   8   8   STA $0002         ; Use a value of one for the shared delay.
01:B9DF   8   8   JSR $A5AB         ; Bind eligible bodies including selector $37.
```

### 01:A5AB

Identify which records receive the gravity update.

```asm
; Source    M   X   Instruction       Interpretation
01:A5AB   8   8   REP #$30
01:A5AD  16  16   LDA #$0040
01:A5B0  16  16   STA $0010         ; Record stride is $40 bytes.
01:A5B3  16  16   LDA #$10D8
01:A5B6  16  16   STA $0014         ; End before $10D8.
01:A5B9  16  16   LDY #$0D18        ; Start at $0D18, giving fifteen body records.
01:A5BC  16  16   BRA $01:A5CF      ; Use the common capture loop.
```

### 01:A5CF

Resolve the relative directory and bind a nonzero response.

```asm
; Source    M   X   Instruction       Interpretation
01:A5CF  16  16   SEP #$20          ; Use byte operations with word indexes.
01:A5D1   8  16   LDA $0000,Y
01:A5D4   8  16   BEQ $01:A616      ; Skip a free record.
01:A5D6   8  16   LDA $0001,Y
01:A5D9   8  16   CMP #$02
01:A5DB   8  16   BNE $01:A616      ; Only main state 2 is considered. This test does not inspect +$02.
01:A5DD   8  16   LDA $0030,Y
01:A5E0   8  16   BNE $01:A616      ; A nonzero delay blocks binding.
01:A5E2   8  16   LDA $0A           ; Read the current weapon actor ID.
01:A5E4   8  16   STA $0000         ; Store the low byte of the column index.
01:A5E7   8  16   STZ $0001         ; Zero its high byte.
01:A5EA   8  16   REP #$20
01:A5EC  16  16   LDA $0028,Y       ; Read the candidate's receiver field.
01:A5EF  16  16   AND #$00FF
01:A5F2  16  16   ASL A             ; Scale $11 by two to select the offset word at $06:E4C7.
01:A5F3  16  16   TAX
01:A5F4  16  16   LDA $06E4A5,X     ; The value $020E is relative to $06:E4A5, not an absolute pointer.
01:A5F8  16  16   CLC
01:A5F9  16  16   ADC $0000         ; Add $0C for ordinary or $15 for charged Gravity Well.
01:A5FC  16  16   TAX
01:A5FD  16  16   LDA $06E4A5,X     ; The low byte at $06:E6BF is zero and the low byte at $06:E6C8 is five.
01:A601  16  16   AND #$00FF
01:A604  16  16   BEQ $01:A616      ; Zero bypasses all three actor writes.
01:A606  16  16   SEP #$20
01:A608   8  16   STA $0033,Y       ; Write reaction 5 for this body on the charged path.
01:A60B   8  16   LDA $0002
01:A60E   8  16   STA $0030,Y       ; Copy the offered delay to the target.
01:A611   8  16   LDA #$06
01:A613   8  16   STA $0001,Y       ; Change the target's main state to 6.
```

### 01:A616

Advance to the next candidate slot.

```asm
; Source    M   X   Instruction       Interpretation
01:A616   8  16   REP #$20          ; Some skip branches already have word A.
01:A618  16  16   TYA
01:A619  16  16   CLC
01:A61A  16  16   ADC $0010         ; Add the recorded stride.
01:A61D  16  16   CMP $0014
01:A620  16  16   BCS $01:A625      ; Stop at the exclusive end.
01:A622  16  16   TAY
01:A623  16  16   BRA $01:A5CF      ; Test the next target with Y as its address.
```

### 01:A625

Complete the scan.

```asm
; Source    M   X   Instruction       Interpretation
01:A625  16  16   SEP #$30          ; Return to the weapon caller in byte mode.
01:A627   8   8   RTS
```

### 02:DB3F

Select the fifth gravity reaction.

```asm
; Source    M   X   Instruction       Interpretation
02:DB3F   8   8   LDA $33
02:DB41   8   8   AND #$07          ; Only the low three bits select a routine. Local bit 6 does not change the entry.
02:DB43   8   8   DEC A             ; Subtract one before doubling for the pointer table.
02:DB44   8   8   ASL A
02:DB45   8   8   TAX
02:DB46   8   8   LDA $33
02:DB48   8   8   AND #$18          ; Bits 3 and 4 form a secondary phase for other reactions.
02:DB4A   8   8   LSR A
02:DB4B   8   8   LSR A
02:DB4C   8   8   STA $0000         ; Write the phase byte to scratch.
02:DB4F   8   8   PHP               ; Push one status byte before the indirect call.
02:DB50   8   8   JSR ($DB6C,X)     ; For response 5 use the word at $02:DB74. Its target removes this inner return itself.
```

### 02:DD4F

Bypass the ordinary gravity response and its post-call processing.

```asm
; Source    M   X   Instruction       Interpretation
02:DD4F   8   8   JSR $DDD3         ; Check whether the field in slot $10D8 still qualifies.
02:DD52   8   8   BCS $02:DD58      ; Carry set keeps main state 6.
02:DD54   8   8   INC $01           ; On release, two increments change state 6 to 8.
02:DD56   8   8   INC $01
02:DD58   8   8   PLA               ; With byte A pull the low byte of the dispatcher's JSR return.
02:DD59   8   8   PLA               ; Discard its high byte.
02:DD5A   8   8   PLA               ; Discard the status byte from $02:DB4F, without PLP.
02:DD5B   8   8   RTL               ; RTL consumes the long return to $01:CBF3. The current body update continues even after the state changed.
```

### 02:DDD3

Test the weapon record rather than the platform's own timer.

```asm
; Source    M   X   Instruction       Interpretation
02:DDD3   8   8   PHP               ; Preserve the input widths.
02:DDD4   8   8   SEP #$20
02:DDD6   8   8   LDA $10E2         ; Read the weapon ID at $10D8 plus $0A.
02:DDD9   8   8   CMP #$15
02:DDDB   8   8   BEQ $02:DDE6      ; Charged ID $15 bypasses the extra check at $10E6.
02:DDDD   8   8   CMP #$0C
02:DDDF   8   8   BNE $02:DDF3      ; Any remaining ID other than $0C fails.
02:DDE1   8   8   LDA $10E6
02:DDE4   8   8   BEQ $02:DDF3      ; Ordinary ID $0C requires the byte at $10E6 to be nonzero.
02:DDE6   8   8   LDA $10D8
02:DDE9   8   8   BEQ $02:DDF3      ; Require an occupied weapon slot.
02:DDEB   8   8   LDA $1108
02:DDEE   8   8   BNE $02:DDF3      ; Reject nonzero $1108, the weapon's +$30 field.
02:DDF0   8   8   PLP               ; Restore status before setting the result.
```

### 02:DDF1

Report a live field.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF1   8   8   SEC               ; Carry set retains state 6.
02:DDF2   8   8   RTS
```

### 02:DDF3

Restore the caller status on release.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF3   8   8   PLP               ; PLP precedes CLC.
```

### 02:DDF4

Report release.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF4   8   8   CLC               ; Carry clear selects the two increments at $02:DD54.
02:DDF5   8   8   RTS
```

### 04:BFAE

Establish which player can be supported.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAE   8   8   PHP               ; Save processor status. The platform enters in byte mode.
04:BFAF   8   8   SEP #$20
04:BFB1   8   8   REP #$10          ; Use word target indexes.
04:BFB3   8  16   BIT $0CD3
04:BFB6   8  16   BVS $04:BFCD      ; Skip if bit 6 of $0CD3 is set.
04:BFB8   8  16   LDA $0A3C
04:BFBB   8  16   BNE $04:BFCD      ; A nonzero $0A3C also blocks this pass.
04:BFBD   8  16   LDA $09FF
04:BFC0   8  16   AND #$7F
04:BFC2   8  16   BEQ $04:BFCD      ; Require a nonzero low seven bits of player HP.
04:BFC4   8  16   LDX #$09D8        ; Select the player at $09D8.
04:BFC7   8  16   JSL $04CC5C       ; Test both current rectangles. Carry encodes overlap.
04:BFCB   8  16   BCS $04:BFD0      ; Only overlap enters the geometric response.
04:BFCD   8  16   PLP               ; Restore the caller's processor status on rejection.
```

### 04:BFCE

Return without a rider.

```asm
; Source    M   X   Instruction       Interpretation
04:BFCE   8   8   RTL               ; Leave the actor's preset $80 intact.
```

### 04:BFD0

Classify shallow overlap for vertical resolution.

```asm
; Source    M   X   Instruction       Interpretation
04:BFD0   8  16   REP #$20
04:BFD2  16  16   STX $0010         ; Store target address for the response.
04:BFD5  16  16   TXY
04:BFD6  16  16   LDA $0005,Y
04:BFD9  16  16   SEC
04:BFDA  16  16   SBC $0022,Y
04:BFDD  16  16   STA $0008         ; Save player integer X displacement.
04:BFE0  16  16   LDA $0006         ; Read the vertical overlap depth.
04:BFE3  16  16   CMP #$0008
04:BFE6  16  16   BCC $04:C016      ; Depth below eight enters the vertical path. Deeper overlap uses the side path.
```

### 04:C016

Set the platform support bit for the upper face.

```asm
; Source    M   X   Instruction       Interpretation
04:C016  16  16   LDX #$0008
04:C019  16  16   LDY $0002         ; Read the signed vertical overlap direction from scratch.
04:C01C  16  16   BPL $04:C046      ; Nonnegative selects the underside branch.
04:C01E  16  16   LDA #$0001
04:C021  16  16   TSB $2C           ; Set actor +$2C bit zero using a word mask of one.
04:C023  16  16   LDA $0010
04:C026  16  16   CMP #$09D8
04:C029  16  16   BNE $04:C031      ; Only the player target takes the next two clears.
04:C02B  16  16   STZ $0A7F         ; Reset $0A7F.
04:C02E  16  16   STZ $0A8C         ; Reset $0A8C.
04:C031  16  16   LDX #$0004        ; Select target support mask four.
04:C034  16  16   LDA $0006
04:C037  16  16   CMP #$0004
04:C03A  16  16   BCC $04:C03F      ; Cap the correction input at three.
04:C03C  16  16   LDA #$0003
04:C03F  16  16   DEC A
04:C040  16  16   EOR #$FFFF
04:C043  16  16   INC A
04:C044  16  16   BRA $04:C06C      ; Join the target Y adjustment after negating the corrected depth.
```

### 04:C046

Check the underside policy.

```asm
; Source    M   X   Instruction       Interpretation
04:C046  16  16   SEP #$20
04:C048   8  16   LDA $2C           ; Read the actor contact byte as a byte after SEP.
04:C04A   8  16   BMI $04:C05F      ; The $80 preset skips the crush branch and goes to downward correction.
```

### 04:C07F

Apply whole-pixel displacement to the rider.

```asm
; Source    M   X   Instruction       Interpretation
04:C07F   8   8   PHP               ; Save caller status before word operations.
04:C080   8   8   REP #$20
04:C082  16   8   LDA $05
04:C084  16   8   SEC
04:C085  16   8   SBC $22           ; Subtract pre-update X from current X.
04:C087  16   8   CLC
04:C088  16   8   ADC $09DD
04:C08B  16   8   STA $09DD         ; Add this delta to player integer X.
04:C08E  16   8   LDA $08
04:C090  16   8   SEC
04:C091  16   8   SBC $24           ; Subtract pre-update Y from current Y.
04:C093  16   8   CLC
04:C094  16   8   ADC $09E0
04:C097  16   8   STA $09E0         ; Apply the delta to the integer Y coordinate. This call cannot transfer a later integration step.
04:C09A  16   8   SEP #$20
04:C09C   8   8   PLP               ; Restore processor status.
```

### 04:C09D

Finish rider transfer.

```asm
; Source    M   X   Instruction       Interpretation
04:C09D   8   8   RTL               ; No fractional player position is written.
```

### 02:D78E

Check the sign convention for the platform's vertical motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Preserve caller status.
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Add horizontal velocity to the fractional byte and low integer X byte.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Propagate signed carry to the upper integer X byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07           ; Read Y fraction and low integer Y as a word.
02:D7A9  16   8   SBC $1C           ; Subtract the signed 8.8 velocity from the packed position.
02:D7AB  16   8   STA $07           ; Store the new fraction and low integer byte.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Start with a zero high extension.
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; A nonnegative speed keeps zero.
02:D7B6   8   8   DEC $0000         ; A negative velocity extends with $FF.
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Subtract the extension with the previous borrow.
02:D7BE   8   8   STA $09           ; Store the upper Y byte.
02:D7C0   8   8   PLP               ; Restore the incoming processor status.
```

### 02:D7C1

Finish signed integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; All shown callers resume with byte registers.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/05.xlevel`
- `docs/parity/x3-gravity-well/README.md`
- `docs/parity/native-code/x3/x3-service-02df64.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Players/X3GravityReaction.cs`
- `XSharp/Engine/Entities/Enemies/EnemyGravityWell.cs`
- `XSharp/Engine/Entities/Weapons/X3GravityWellWeapon.cs`

## Open questions

- No canonical actor name is inferred. One stage record establishes placement only. This review did not observe activation, boarding, exact hold timing, motion through scenery or the player's resulting coordinates in gameplay.
- LevelEntityLoader passes this unqualified original_object to AddObjectEvent. BaseEngine consults registered content first, and the visible $37 Hotarion fallback belongs to X1. The generic GravityWellReaction enum names Lift as 4 and has no value for response 5. EnemyGravityWell has a custom binding hook. No dedicated X3 implementation or loaded content provider for this placement was verified.
- No child allocation or explicit subtype branch appears in this body. State $0A forwards to a common service, but no caller selecting $0A for this placement was established. The charged path instead uses states $06 and $08.
- The vertical threshold uses the sign of a 16-bit subtraction result, not an overflow-corrected signed comparison. Movement examples assume ordinary stage coordinates. Starting fractions, collision results, update ordering across entities and possible recapture during descent require a live comparison.
