# X2 — Neo Sigma approach limits the stored rightward speed after moving

Entry `$2A:E5E4` at file offset `$1565E4` in the unheadered image. The call at $2A:E28B follows the movement choice at $29:B75A and the periodic projectile check. A=$0600, M16/X8, D on type-three $67, DBR=$06 and decimal mode clear. PHP preserves the caller status. For nonnegative velocity the routine compares +$1A directly with the supplied word. For negative velocity it negates both the velocity and the saved limit, then uses an unsigned compare. With limit $0600 the right side is capped at $0600, while negative magnitudes through $8000 always compare below $FA00 and return without a store. The movement for this visit has already used the accelerated speed. PLP and RTL restore the incoming flags and widths. A returns the magnitude if skipped or the chosen bound if written.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Neo Sigma D | +$02 | 2 | Action and substep change to four and zero after the close-range request. | `2A:E2AD`, `2A:E2AF` |
| Neo Sigma D | +$05 | 2 | Post-integration integer X. | `2A:E27F`, `2A:E293` |
| Neo Sigma D | +$1A | 2 | Signed horizontal speed in 1/256-pixel units. A winning limit write always sets the fraction byte to zero. | `2A:E5E8`, `2A:E5F6`, `2A:E604`, `2A:E608` |
| Low WRAM | $0000 | 2 | Supplied threshold with sign adjusted to match the velocity. A later projectile request can reuse this scratch. | `2A:E5E5`, `2A:E5EC`, `2A:E5F3`, `2A:E5FC`, `2A:E601` |
| Low WRAM | $09DD | 2 | Current integer player X. | `2A:E28F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:E280` | `5A B7 29` | encoded | `29:B75A` | `2A:E27F` | Move using +$1B sign. $00:D919 subtracts acceleration from negative X and $00:D93A adds it to nonnegative X. |
| `2A:E284` | `0C E6` | `2A` | `2A:E60C` | `2A:E283` | Attempt the periodic shot before limiting speed. |
| `2A:E28C` | `E4 E5 2A` | encoded | `2A:E5E4` | `2A:E28B` | Update the stored velocity. PLP restores the word accumulator mode. |
| `2A:E2A9` | `A2 E5` | `2A` | `2A:E5A2` | `2A:E2A8` | Otherwise attempt the contact projectile. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:E27F

Approach continuation using the limit before the proximity test.

```asm
; Source    M   X   Instruction       Interpretation
2A:E27F   8   8   JSL $29B75A       ; Move using +$1B sign. $00:D919 subtracts acceleration from negative X and $00:D93A adds it to nonnegative X.
2A:E283   8   8   JSR $E60C         ; Attempt the periodic shot before limiting speed.
2A:E286   8   8   REP #$20          ; Widen A only.
2A:E288  16   8   LDA #$0600        ; Positive bound of six pixels per visit.
2A:E28B  16   8   JSL $2AE5E4       ; Update the stored velocity. PLP restores the word accumulator mode.
2A:E28F  16   8   LDA $09DD
2A:E292  16   8   SEC
2A:E293  16   8   SBC $05           ; Subtract the new integer X from player X.
2A:E295  16   8   BPL $2A:E29B      ; Take the absolute value of the wrapped difference.
2A:E297  16   8   EOR #$FFFF
2A:E29A  16   8   INC A
2A:E29B  16   8   CMP #$0028        ; Compare the magnitude against 40.
2A:E29E  16   8   SEP #$20
2A:E2A0   8   8   BCS $2A:E2B2      ; Equality and above go to the existing terrain route.
2A:E2A2   8   8   LDA #$30
2A:E2A4   8   8   LDX #$00
2A:E2A6   8   8   LDY #$00
2A:E2A8   8   8   JSR $E5A2         ; Otherwise attempt the contact projectile.
2A:E2AB   8   8   LDA #$04
2A:E2AD   8   8   STA $02           ; Select action four.
2A:E2AF   8   8   STZ $03           ; Clear its substep.
2A:E2B1   8   8   RTS
```

### 2A:E5E4

Compare the transformed velocity and limit without changing the caller flags.

```asm
; Source    M   X   Instruction       Interpretation
2A:E5E4  16   8   PHP               ; Save all status bits.
2A:E5E5  16   8   STA $0000         ; Absolute scratch receives the incoming word.
2A:E5E8  16   8   LDA $1A
2A:E5EA  16   8   BPL $2A:E5FC      ; Nonnegative leaves both operands unchanged.
2A:E5EC  16   8   LDA $0000
2A:E5EF  16   8   EOR #$FFFF        ; Complement the limit then increment.
2A:E5F2  16   8   INC A
2A:E5F3  16   8   STA $0000         ; Store the negated limit as an unsigned comparator operand.
2A:E5F6  16   8   LDA $1A
2A:E5F8  16   8   EOR #$FFFF        ; Complement the velocity then increment, including the $8000 fixed point.
2A:E5FB  16   8   INC A
2A:E5FC  16   8   CMP $0000         ; Carry reflects an unsigned comparison.
2A:E5FF  16   8   BCC $2A:E60A      ; Unsigned less-than bypasses all velocity writes.
2A:E601  16   8   LDA $0000
2A:E604  16   8   STA $1A           ; Write the transformed limit.
2A:E606  16   8   SEP #$20
2A:E608   8   8   STZ $1A           ; Clear only the low byte. The high byte remains.
2A:E60A   8   8   PLP               ; Restore P even on the no-write branch.
```

### 2A:E60B

Caller continues in M16/X8.

```asm
; Source    M   X   Instruction       Interpretation
2A:E60B  16   8   RTL               ; Long return.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-fa37-30.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2f.md`
- `docs/parity/native-code/x2/x2-shared-2ae6ba.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `docs/bosses/X2.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/NeoSigma.cs`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_bank2a_services.py`

## Open questions

- Regression starts at velocity plus or minus $0300 with acceleration eight. On approach visit 97 displacement already uses plus or minus $0608 subpixels. The stored words become $0600 and $F9F8 respectively. The negative side reaches $F9E0 on visit 100. These long approaches deliberately isolate the arithmetic with terrain handling stopped at $08:CD5E. Check whether natural side contacts or target proximity would end the action sooner.
- At a post-movement horizontal distance of 39 the test observes the ordinary $2F/02 shot followed by $30/00 and transition to action four. At 40 only the first shot is requested and the terrain branch is reached. A synthetic nonintegral limit also checks that the winning word is stored before its low byte is explicitly cleared.
- NeoSigma is an empty Boss subclass and the X2 module has no matching controller. A symmetric velocity clamp before integration would change both position and stored speed. Compare the position including fractional carry, the next-step velocity and contact-shot admission independently.
