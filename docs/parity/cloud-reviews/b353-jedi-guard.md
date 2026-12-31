# X1 B353 · Jedi Sigma's two weapon scans

On the [linked stage 12 clock](b353-jedi-volley.md), **a guard can reflect a weapon
and Sigma can still lose HP on the same visit**. With X standing 40 pixels away,
the upgraded shot requests a separate muzzle. That muzzle hits both rectangles
at u71. Without its allocation the three waves only reflect. A charged
Electric Spark reaches the body a different way, after 16 consecutive
reflection responses. Both results hold from the left and the right.

## From firing request to first damage

Start u1 on t1286. Branch at u71 or u130, retaining the stage terrain, actor
`$65` and preceding [slash](b353-jedi-slash.md). Sigma is at (168,175). Hold X
at (128,176) or (208,176), facing him. Run the [request mapper](../native-code/x1/x1-buster-charge.md)
at `81:93A8` / `0093A8` with the listed +$59, a ready weapon and zero owners
after the earlier synthetic shots. Set +$33 to $00 for Buster or $0C for Spark.
The Spark energy word at $1F91 drops from $DC00 to $DB00 or $DA00. A separate
+$7D=1 control rejects both higher requests ($02 and $15 outputs) before allocation.

For each of 28 runs, execute the eight-slot player-weapon sweep before
the regular actors on 22 successive visits. The first claim can be a reflection.
The dash marks no damage within that interval. Each pair of directions agrees on
contact time, slot, row, HP and exclusion gate.

| Launch | +$59 | u71 first claim | First loss | HP lost | u130 first claim | First loss | HP lost |
|---|---:|---:|---:|---:|---:|---:|---:|
| Pellet | `00` | 73 | — | 0 | 133 | 133 | 1 |
| Semi-charged | `02` | 73 | — | 0 | 134 | 134 | 1 |
| Arm Buster | `04` | 71 | 71 | 1 | 130 | 130 | 1 |
| Arm Buster without muzzle | `04` | 78 | — | 0 | 138 | 138 | 1 |
| Full charge | `08` | 73 | — | 0 | 132 | 132 | 1 |
| Electric Spark | `00` | 73 | — | 0 | 134 | 134 | 2 |
| Charged Electric Spark | `04` | 72 | 88 | 3 | 132 | 132 | 3 |

* The $02 launch adds $1D in $1268. At u71 the scan logs $1268 twice. A
  reflection normally raises the shot's +$30 exclusion gate. $1D skips that
  increment, then also skips it on survival. It ends in routine $08 with +$30=0.
  At u72 and u73 the same record still matches both rectangles, with row $05
  on the body. At u78, u81 and u84 the $02 waves only match the guard.
  When the other seven slots are occupied during allocation alone, the second
  allocation fails. Releasing those slots before the first sweep preserves all
  three waves. They do zero damage here and one point total from a u130 launch.
* For $15, slot $1228 repeatedly returns to the active routine on the next sweep.
  Responses at u72…87 leave +$01=4 and +$30=1. The last such X positions are
  184 from the left and 152 from the right.
  At u88 the centers reach 192 and
  144, 24 pixels behind Sigma. Both rectangle
  checks still run. Only the body claims the weapon, for three points.
  Ordinary $0C starts a split after its u73 reflection. Two later records
  reflect at u81 and u82.
* The $1D and $15 cases argue against blanket immunity during guard. Preserve the
  two ordered scans, slot identity and each weapon's own contact gate. Logging
  only the last value of $1F1E loses the first claim.

## Isolating the rectangles

In 61 independent center-pellet controls u70 and u130 use the body
alone. Only u71…129 reach the guard. The action decrements +$33 from 60 on its
first visit and exits on zero before probing. With player HP $00 or $80 a guard
still reflects but the body call is skipped. $01 and $81 allow both calls.

The row selector lives at +$28 and the bank $86 descriptor pointer at +$20.
Read each descriptor as signed X and Y offsets then unsigned half-width and
half-height. In the left-facing reference, the guard at `86:D7A5` / `0357A5`
is (−3,+5,10,24). The body at `86:D787` / `035787` is (+6,+4,13,25).
Mirror X with facing. Measure b in pixels behind Sigma, positive toward his back,
and y downward from his origin to the center of the weapon box. For weapon
half-extents w,h the inclusive ranges on this pose are

| Pass | b | y |
|---|---:|---:|
| Guard | −13−w … 7+w | −19−h … 29+h |
| Body | −7−w … 19+w | −21−h … 29+h |

The 112 horizontal and 42 vertical controls use
individual $00…04, $0C and $15 launches from `80:D439` / `005439`. Hold launch
age fixed per weapon and restore X before the boss pass. At center height, a
single gated projectile reaches only the body at b=8+w through 19+w. At b=0,
two additional rows at y=−21−h and −20−h hit above the guard. Use the current
weapon descriptor for moving shots, as it can change after the selected age.

Six further forks move X to 167, 168 or 169 after setting up the projectile.
At equality Sigma faces right like the 169 case. The pellet from x144 then hits
the body at x148 on u72. With X at 167 it reflects at x152 on u73. The pellet
from x192 hits at x187 with X at 167 and reflects at x183 otherwise.

## Distinguish slot order from the damage timer

Eight synthetic coexistence controls place shots in adjacent slots. With a
center pellet first and a centered charged Spark second, the pellet reflects and
the Spark costs three HP. Swap slots and only the pellet's one point lands. If
the first pellet is 12 pixels behind and the second is centered, the guard takes
the second and the body can still take the first. With three centered weapons
($00,$0C,$15), the third ends untouched at +$01=2 and +$30=0. A second-slot
Hadouken gives raw HP $80 and phase $0C. The opposite order gives $9F and
phase $0A. These mixed slots are receiver tests only.

After a surviving pellet hit at u130, +$35 reads 59. Remove that spent projectile
and fork a fresh center pellet before each following visit. All u131…189 probes
claim row $05 and end the pellet in routine 8 with +$30=1. The low seven HP bits
stay 31. Even u189 uses row $05 before clearing +$35. At u190 row $12 returns
and HP drops to 30. Bit 7 is a transient status marker.

## Damage rows and the compiled receiver

Read the little-endian word at `86:EF37` / `036F37` plus twice the row number,
then add it to that base. In the eight columns below row $00 at `86:EFB9` / `036FB9`
gives $80 for reflection. Row $05 at `86:EF9B` / `036F9B` gives zero. Row $12
at `86:F17B` / `03717B` gives the exposed amounts.

| ID | Weapon | ROM exposed | Host base | Persistent lookup | Accepted callback |
|---|---|---:|---:|---:|---:|
| `00` | Pellet | 1 | 1 | 1 | 1 |
| `01` | Semi-charged | 1 | 2 | 1 | 1 |
| `02` | Arm Buster | 1 | 4 | 4 | 3 |
| `03` | Full charge | 1 | 4 | 1 | 1 |
| `04` | Hadouken | 32 | 32 | 32 | 32 |
| `0C` | Electric Spark | 2 | 6 | 6 | 6 |
| `15` | Charged Electric Spark | 3 | 3 | 3 | 3 |
| `1D` | Arm muzzle | 1 | 1 | 1 | 1 |

The strict headless host creates each weapon anew in IDLE, DEFENDING and
ATTACKING. All 24 [Boss.OnTakeDamage](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L293)
calls accept the hit with the amounts shown, before health subtraction.
[OnDefending](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs#L498) changes the
attack choice on timeout. This callback test sees no guard-dependent rejection.
For $02, the charged Buster fallback in Boss.cs gives 3 on intake while
[ResolvePersistentWeaponDamage](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Enemy.cs#L532) gives 4. The
ROM body takes 1. For $0C both compiled paths give 6 against 2 in the ROM.
Keep these amounts separate from the problem of which shot reaches the body.

The host fixture uses empty poses and a stubbed service channel. It disables
automatic touching and calls the receiver directly. It measures neither a live
weapon trajectory nor final managed HP. The ROM launch cases exercise mapping
and sweeps with supplied charge and position. They exclude player movement,
controller timing, graphics, audio, other scheduler passes and full-fight parity.
This is X1 USA only. No X2 or X3 equivalent is assumed.

## Executed instructions

Addresses are SNES bus and headerless LoROM offset. DB=$86. Widths give
accumulator and index bits at entry. X holds the slot address when logging a
claim. D remains the receiver on that path.

| Bus / offset | A / X,Y | Decoded instruction | Meaning here |
|---|---|---|---|
| `81:93C0` / `0093C0` | 8/8 | `JSL $82833E` | D=$0BA8. Find a free weapon in the eight-slot pool. |
| `81:94AD` / `0094AD` | 8/16 | `LDA $7D` | Higher requests require zero charged ownership. |
| `81:9D54` / `009D54` | 8/16 | `STA $000A,X` | Write the independent $1D muzzle selector on success. |
| `80:D3F3` / `0053F3` | 8/8 | `REP #$20` | Enter the player-weapon pass and widen A. |
| `88:C6C8` / `0446C8` | 8/8 | `JSR ($C73D,X)` | D=$0E68. Run action +$02 first, including its optional guard. |
| `88:C900` / `044900` | 8/8 | `DEC $33` | Count down +$33 before the guard. Zero goes to the decision. |
| `88:C90C` / `04490C` | 16/8 | `STA $20` | Install $D7A5 for this pass only. |
| `88:C910` / `044910` | 8/8 | `STZ $28` | Select row $00. |
| `88:C912` / `044912` | 8/8 | `JSL $849B43` | Probe incoming weapons with the forward rectangle. |
| `88:C916` / `044916` | 8/8 | `BVC $88:C91E` | V clear skips the reflection response. Either path returns to the body. |
| `88:C6CB` / `0446CB` | 8/8 | `LDA #$12` | Default body row $12. |
| `88:C6D1` / `0446D1` | 8/8 | `LDA #$05` | Substitute $05 when +$35 is nonzero. |
| `88:C6DD` / `0446DD` | 16/8 | `ADC #$D787` | Add the unsigned +$36 offset to the body base. Zero in the guard tests. |
| `88:C6E9` / `0446E9` | 8/8 | `BEQ $88:C722` | Z set for ($0BCF & $7F) = 0 bypasses only the body pass here. |
| `88:C6EB` / `0446EB` | 8/8 | `JSL $849B43` | Start the incoming scan again. |
| `84:9E12` / `021E12` | 16/16 | `STX $1F1E` | Save the matching slot in $1F1E. Log X here to retain both hits. |
| `84:9EE1` / `021EE1` | 8/8 | `SEP #$40` | Set V on the reflection path. |
| `84:9EF9` / `021EF9` | 8/16 | `BEQ $84:9EFE` | ID $1D skips the ordinary reflected weapon gate increment. |
| `84:9EFB` / `021EFB` | 8/16 | `INC $0030,X` | Advance the gate for the other tested reflections. |
| `84:9E8D` / `021E8D` | 8/16 | `BEQ $84:9EA0` | ID $1D also skips this increment on a surviving hit. |
| `88:C6EF` / `0446EF` | 8/8 | `BEQ $88:C722` | Z set bypasses both hit reactions. |
| `88:C6F1` / `0446F1` | 8/8 | `BPL $88:C718` | For nonzero results N clear selects survival and N set selects defeat. |
| `88:C6F5` / `0446F5` | 8/8 | `STA $01` | Lethal result writes phase $0C. |
| `88:C712` / `044712` | 8/8 | `STZ $3D` | Clear +$3D before the tail jump. |
| `88:C71A` / `04471A` | 8/8 | `STA $35` | A surviving hit loads +$35 with $3C. |
| `88:C727` / `044727` | 8/8 | `STA $35` | The same visit already stores $3B. |

## Reproduction

The .NET 9 Release build is `ce0f310a6cdcdf87e155493f6df2f85840e8997f` with 31
portable PDB documents checked. Compare the relevant sources to
`8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b`. Player.cs is only a fixture holder and the
unrelated X3 palette property in Boss.cs is excluded as in the slash study.
The 24 observations have SHA-256 `13d5fb59f62a37e24429253dbdb0af98b943cb1533c18e55098c753808f74b46`.

Set `XSHARP_TEST_ROM_X1` to the private project image and `XSHARP_TEST_JEDI_BUILD`
to the trusted test output with symbols. Run

```sh
python -B tools/parity/native_x1_jedi_guard.py --build "$XSHARP_TEST_JEDI_BUILD" --write
python -B tools/parity/test_x1_jedi_guard.py -v
```

Omit `--build` to use the digest-checked recorded outcomes. Omit `--write` to check the page.
