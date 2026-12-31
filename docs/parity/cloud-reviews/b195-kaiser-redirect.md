# B195 · Kaiser Sigma's periodic shot changes the wall route

On the [first displayed fight](b195-kaiser-display.md), Kaiser still has
32 HP when X dies. **The returning missile kills X.** Part 2 reflects
the charge twelve updates earlier. Correcting the 49 held displays
alone would let the missile hit X *before* the intended release.
In the room CPU test, moving the directions and jumps 20 visits
earlier and keeping the same Y release reaches the body for two HP.

## Separate clocks and contacts

`t=1` is the first resumed player update at display 6399. In the
recorded branch through death, `n=6398+t`. The logic byte was 162 on
6398. It reaches zero at t94, when `$05:9F10` allocates `$1358`.
The record is `$2C/06`, launch index 1, parent `$0D58`. The first
submission is t96. The projectile travels left at two pixels per
update to (1812,2583) and consumes its one redirect at t134. The
angle sees the player **at the terrain contact**. Each later position
uses the selected signed 8.8 vector, with negative VY moving down.
See the
[producer, subtype and pointer tables](../native-code/x3/x3-pool-f8d8-2c.md).

| Case | First B | Planned Y up | X at t134 | Vector in bank $06 | VX,VY | Result |
| --- | ---: | ---: | --- | --- | --- | --- |
| Original display control | 97 | 136 | 1824,2652 | `$E1CA` | `007C,FE10` | Reflect at 137, lose X at 149 |
| Reset the pad clock | 146 | 185 | 1814,2735 | `$E1CE` | `0000,FE00` | Lose X at 174 before release |
| Move 20 visits earlier | 126 | 185 | 1813,2702 | `$E1CE` | `0000,FE00` | Damage the body at 190 |

The latter two rows select the same vertical vector. X changes
position relative to the missile without changing its path. The
first row is checked against the original display capture. The
other rows vary the pad in the CPU replay. Visit numbers there make
no claim about how many video frames the emulator needs.

* On t137 (6535), the Buster at (1851,2633) meets linked `$0E18`
  before a body hit. Carry is set with gaps −16,−24. The row at
  `$06:E4A5+$01C5` yields `$80`. The negative path reflects.
* On t149 (6547), the hostile shot at (1819,2612) uses descriptor
  `$06:F115` against X at (1829,2628). On the second route the
  corresponding contact is t174 at (1812,2663) against (1814,2682).
  In both cases `P=$A0` at `$04:CE04` and HP is clamped before
  posting the player action. No HP reduction was injected into X.
* On the third route t190 reaches `$0D58`. Its row at
  `$06:E4A5+$04BD` yields 2. Subtraction at `$04:CF44` leaves
  `$9E` in +$27, or 30 HP with bit 7 set. The lethal branch
  `$04:CF5C` does not execute in this full-health CPU control.

### Only the release changes

Hold Y from t1. On the third route hold Left through t151, Right
t156–166 and B t126–145 and t150–181. Fork after t178. The table
uses the first accepted receiver or the body check five visits
after release on a miss. Zero is inclusive. The Buster hitbox is
`$06:B867`. The body and link use `$06:EDA8` and `$06:EA3D`.
The last two columns are raw `$0D7F` and `$10D9`. This local
scan does not exclude other windows outside t179–189.

| Release | Check | Shot X,Y | Gaps | First receiver | HP | Weapon state |
| ---: | ---: | --- | --- | --- | --- | --- |
| 179 | 184 | 1860,2622 | -7,2 | Miss | `20` | `02` |
| 180 | 185 | 1860,2624 | -7,0 | Body | `9E` | `08` |
| 181 | 186 | 1860,2625 | -7,-1 | Body | `9E` | `08` |
| 182 | 187 | 1860,2627 | -7,-3 | Body | `9E` | `08` |
| 183 | 188 | 1860,2630 | -7,-6 | Body | `9E` | `08` |
| 184 | 189 | 1860,2632 | -7,-8 | Body | `9E` | `08` |
| 185 | 190 | 1860,2635 | -7,-11 | Body | `9E` | `08` |
| 186 | 191 | 1860,2637 | -7,-13 | Body | `9E` | `08` |
| 187 | 192 | 1860,2640 | -7,-16 | Body | `9E` | `08` |
| 188 | 193 | 1860,2644 | -7,-20 | Body | `9E` | `08` |
| 189 | 192 | 1852,2647 | -31,-1 | Part 2 | `20` | `04` |

### Selected instructions on the two independent hit paths

File offsets assume the headerless X3 USA image. Widths are bits.
Rows are selected sites, including nonconsecutive branches.

```asm
; Bus       File    A  X   Instruction
$05:9F10  $029F10  8  8   LDA $09CC         ; Read the actor clock after this visit's increment.
$05:9F13  $029F13  8  8   AND #$7F          ; Require a zero low seven bits before trying the pool.
$05:9F19  $029F19  8 16   JSL $02D8DE       ; After REP #$10, ask for a free 64-byte record.
$05:9F29  $029F29  8 16   STA $0037,X       ; Copy launch index 1 to $1358+$37 on success.
$04:E8FA  $0268FA  8  8   JSL $02D78E       ; Move before redirecting. D=$1358.
$04:E902  $026902  8  8   JSL $04C0F7       ; Only while +$3D is nonzero. Terrain sets +$2B to 2.
$04:E90A  $02690A  8  8   DEC $3D           ; Consume the one redirect.
$04:E90C  $02690C  8  8   JSL $04D308       ; Aim at the player once. Multiply this angle by four.
$04:E915  $026915 16  8   LDA $E18E,X       ; Read the X velocity from DBR=$06. Y follows two bytes later.
$04:CF0E  $024F0E  8 16   LDA $E4A5,Y       ; D=receiver. X=$10D8. Read response at $06:E4A5+Y.
$04:CF19  $024F19  8 16   JSR ($CFE4,X)     ; Negative $80 selects X=0, target $04:CFEC.
$04:CE01  $024E01  8 16   SBC $0000         ; Separate hit. D=$1358, X=$09D8. Subtract eight from three.
$04:CE04  $024E04  8 16   STA $09FF         ; Briefly store $FB with N set, C clear.
$04:CE17  $024E17  8 16   STZ $09FF         ; Negative or zero result clamps to zero.
$04:CE1C  $024E1C  8 16   STA $0A7B         ; Post $8C for the next player pass.
$04:CE26  $024E26  8 16   TSB $09FF         ; Mark HP with $80 before the stage tail.
$00:9CE2  $001CE2  8  8   INC $09CC         ; Extra clock tick during the death wait.
$00:D970  $005970  8  8   INC $09CC         ; Ordinary actor tick still runs on these visits.
```

## Submission survives the hit

At the CPU stop `$00:9C54` the shot already requests state 4 and
player HP is `$80`. The recorded end of display 6547 has raw HP
zero and stage `$D2=6`, `$D6=$F0`. From 6548 through 6577 player
action `$020C` waits. Each visit decrements `$D6` once but increments
`$09CC` twice, once in [the death wait](../native-code/x3/x3-life-cycle.md)
and again in the dispatcher. Action `$040C` appears on 6578.

The command from 6547 reaches physical OAM slot 43 on 6548. The
same shot coordinate persists in commands through 6577. The last
corresponding transfer is 6578 and the first without that shot
is 6579. All 35 physical OAM states on 6547–6581 match their
completed lists. This establishes submission, independent of
whether other objects or a background cover a given pixel.

In XSharp `8a7af9301`, `DopplerSigmaFight.cs` passes the logic
counter to `Controllers/DopplerSigmaBattle.cs`. The periodic gate,
one terrain redirect and eight damage are present in
`DopplerSigmaShot.cs` and the controller. The managed shot calls
`Kill()` on a health decrease. Check the last rendered command
through player death as well as t94, t134 and the first receiver.
The `Kill()` call alone cannot date that last submission. No managed
playback or parity conclusion follows here. X1 and X2 do not use
this Kaiser room.

## Scope and regeneration

The private [opening pair](b195-kaiser-display.md) fixes the input,
room data, clocks and submissions. Both sets of five recorded file
hashes are verified. The CPU starts from the compact low-memory
ranges at display 6398 plus stage 13 collision data. The fields
outside those ranges include the assumed ordinary 16 HP capacity,
positive part feedback, the window reservation at `$1318`,
the standard pose base `$50`, stage priority, facing and pending
release request `$04:D169`. These are supplied or reconstructed.
The camera stays fixed. No emulator state is restored.

The 104 player bytes `$09D8–0A3F` agree across 148 updates,
including position, action, pose and charge. At t149 only
`$09FF`, `$0A0F` and `$0A11` differ. Each is `$80` at the CPU
stop and zero after the full display. The death entry clears
words at `$0A0E`, `$0A10` and `$0A12` on `$00:9C6F–78`.
The checks also cover the
logic byte, RNG, both boss coordinates, 54 missile and 13 Buster
submission positions through t149. Subsequent death timing comes
from the emulator log. Other WRAM ranges remain untested.

Run `python -B tools/parity/native_x3_kaiser_redirect.py --base PRIVATE`
using the opening pair directory and `XSHARP_TEST_ROM_X3`
(SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`).
Add `--write` to regenerate. Set `XSHARP_TEST_KAISER_LIVE` to
that same directory for the private test cases.
