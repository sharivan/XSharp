# X1 B353 · Guard selection and the first Jedi volley

[The first cut](b353-jedi-slash.md) leads to two different decisions in this stage 12
walk. **The ROM chooses a recovery at u70 and chooses the next attack at u130.** In
the compiled control, the slash ends in idle. The following 240 state updates stay
there with `lastState=SLASHING`. The two decisions and the five projectile requests
are separate implementation targets.

## Linked clock

Keep the same u counter, standing target at (128,176), Sigma at (168,175) after the
charge, player contact gate $0C32=1 and the controlled small-pool history from
[Velguarder's defeat](b353-velguarder-handoff.md). The seed is specific to this setup.

| u | Native result | RNG word $0BA6 after the visit |
|---:|---|---|
| 69 | Slash still active | `00EB` |
| 70 | Terminal marker selects guard $08 | `02ED` |
| 71 | Load 60 and decrement to 59 | `02ED` |
| 129 | Last additional guard probe, one visit left | `02ED` |
| 130 | Select firing action $04 | `08F5` |
| 131 | Face X and start sequence nine | `08F5` |
| 162–210 | Five marker opportunities | `08F5` |
| 231 | Back to guard, last shot still live | `1A0F` |
| 239 | Last shot released | `1A0F` |

At u71–129, the resolver runs twice per visit. The guard first tests descriptor
`86:D7A5` / `0357A5` with response zero. The common body path tests again after the
action. At u130 the guard dispatch goes directly to the decision and only the common
scan remains. No incoming player weapon is assumed here.

## Position and draw controls

The 17 recovery forks include the observed seed $02ED as an independent
input and seeds $1200–120F. In the latter group the next low nibble covers all 16
values. Nibbles 0–5 select wait $0E and 6–15 select guard $08. The 238 guard-expiry
forks use the same inputs with player X 63, 64, 88, 89, 128, 247 and 248 and Y 168
or 169. At X=63 the code forces action $02 without a draw. X=64 enters the ordinary
weighted path. The gate uses the player's absolute coordinate.

The low nibble of the **advanced** seed selects a reverse subtraction from
`86:D7A9` / `0357A9`. Each row below counts one complete set of 16 nibbles
with X at 88 or 89, immediately across the distance boundary.

| Bucket | Absolute separation | Player Y | $00 approach | $02 wall route | $04 volley |
|---:|---|---|---:|---:|---:|
| 0 | <80 | >168 | 2 | 6 | 8 |
| 1 | <80 | ≤168 | 7 | 9 | 0 |
| 2 | ≥80 | >168 | 6 | 1 | 9 |
| 3 | ≥80 | ≤168 | 5 | 9 | 2 |

## Live $2D slots

The [producer](../native-code/x1/x1-actor-65.md) stamps integer coordinates
(168,155). A mirrored control enters the selected action at X=88 and faces right.
The [child](../native-code/x1/x1-pool-f793-2d.md) checks parent HP at +$27, starts
with contact amount 8 and uses `86:C3EB` / `0343EB`. Marker m selects index
18+m facing left or 14−m facing right in the pair table at `86:EE37` / `036E37`.
The signed velocities below are in 1/256 pixels. Subtract VY from Y to move down.

| m | Birth u | Slot | Left fx,fy | Right fx,fy | VX left / right | VY | First move u | Release u left / right |
|---:|---:|---|---|---|---|---:|---:|---|
| 1 | 162 | `1428` | 96,64 | 96,64 | -1228 / 1228 | -1636 | 166 | 179 / 179 |
| 2 | 174 | `1468` | 0,0 | 0,0 | -1444 / 1444 | -1444 | 178 | 193 / 193 |
| 3 | 186 | `1428` | 56,184 | 136,184 | -1636 / 1636 | -1228 | 190 | 207 / 207 |
| 4 | 198 | `1468` | 192,64 | 64,64 | -1828 / 1828 | -912 | 202 | 225 / 225 |
| 5 | 210 | `1428` | 48,16 | 144,16 | -1984 / 1984 | -496 | 214 | 239 / 239 |

Each child starts on the next projectile pass. Its third update sets the sign
marker, then its fourth starts motion. The final shot remains active across recovery.
In both directions the first two records suffice for this schedule.

The fractional bytes +$04 and +$07 are inherited from the free record. Every launch
checks them immediately before and after admission. To isolate their effect, fork the
first shot after u162 and change only those two bytes to zero. At **u167** the
normal integer center is (158,168) while the zeroed control is
(158,167). This is the first integer difference. A fresh managed object
with the correct velocity and the same integer origin can therefore be a pixel off.

| Available slots at entry | Admitted markers |
|---|---|
| 2 | 1, 2, 3, 4, 5 |
| 1 | 1, 3, 5 |
| 0 | none |
| 0, open one at u163 | 2, 4 |

All six trials, including both directions at full capacity, consume markers 1 through 5
on the same visits. Reopening one slot at u163 misses the first request. The producer
waits for marker 2. Inert $0100 headers occupy reserved slots. Each release here follows
the display check with the contact response blocked. The separate forced stop for player
damage is outside this measurement.

## Compiled XSharp control

Use the same compiled strict X1 fixture as the first slash. Explicitly enter idle with
`firstAttack=true` and place the player 40 pixels forward and one below. Advance
[Entity.CompleteThink](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Entity.cs#L1137) with the registered state
handlers. This runs the actual state clock with no physics or drawing.

* Entry goes through attack and slash. After the 45 slash callbacks at local counters
  0–44, [OnIdle](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs#L443) sees a prior state of SLASHING. Another 240 calls
  keep IDLE. The seed stays $00EB and no RNG advancement event fires.
* Separately enter [DEFENDING](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs#L498) with each of the 17 seeds. Counters 0–6
  hold and counter 7 decides. With $02ED the result is SHOOTING_BEAM_SABER.
  With $1200–120F the counts are eight ATTACKING, four SHOOTING and four
  SHOOTING_BEAM_SABER. [NextValue(16)](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/RNG.cs#L57) reads the current
  remainder. The committed seed remains unchanged in all 17 controls.
* Each of the four SHOOTING entries stays there for 101 further state calls with zero
  [JediSigmaShot](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigmaShot.cs) instances.
  [OnShooting](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs#L559) has no body logic at the compared revision.

For the engine, keep the recovery draw separate from the position-dependent decision,
retain the guard probe until its expiry, and consume each shot marker exactly once
even if the enemy pool is full. Preserve the lifetime of already emitted projectiles
across the parent's next decision.

## Executed sites

| SNES bus / headerless ROM | A / index bits | Instruction | Effect |
|---|---|---|---|
| `88:CEE1` / `044EE1` | 8/8 | `JSL $849086` | Advance the seed after the terminal marker. |
| `88:CEEB` / `044EEB` | 8/8 | `BCC $88:CEEF` | Carry clear selects the short wait. The other ten nibbles select guard. |
| `88:C900` / `044900` | 8/8 | `DEC $33` | Count the first guard visit immediately. |
| `88:C912` / `044912` | 8/8 | `JSL $849B43` | Additional weapon scan on each guard visit before expiry. |
| `88:CEFE` / `044EFE` | 16/8 | `BCS $88:CF09` | Below absolute player X=64, force action 2 without drawing. |
| `88:CF15` / `044F15` | 16/8 | `CMP #$0050` | Carry set for horizontal distance at least 80. |
| `88:CF21` / `044F21` | 16/8 | `CMP $0BB0` | Carry set for player Y at most 168. |
| `88:CF33` / `044F33` | 8/8 | `JSL $849086` | Draw once after forming the position bucket. |
| `88:CF3A` / `044F3A` | 8/8 | `SBC $D7A9,X` | Subtract reverse-order weights. A borrow ends the search. |
| `88:CF45` / `044F45` | 8/8 | `STA $02` | Twice the remaining Y index selects action 0, 2 or 4. |
| `88:C872` / `044872` | 8/16 | `BNE $88:C89C` | Allocation failure consumes the positive marker. |
| `88:C87E` / `04487E` | 8/16 | `STA $000B,X` | Copy the marker into the child's subtype. |
| `88:C88C` / `04488C` | 16/16 | `STA $0005,X` | Copy integer X. +$04 survives. |
| `88:C895` / `044895` | 16/16 | `STA $0008,X` | Copy integer Y minus 20. +$07 survives. |
| `88:8380` / `040380` | 16/8 | `LDA $EE37,X` | Read the horizontal word at index X, then multiply by four. |
| `88:8387` / `040387` | 16/8 | `LDA $EE39,X` | Read the upward-positive vertical word. |
| `88:839D` / `04039D` | 8/8 | `BMI $88:83A7` | Test the old marker sign before advancing. |
| `88:83A7` / `0403A7` | 8/8 | `JSL $82820A` | Integrate both axes before contact and visibility. |
| `88:83B9` / `0403B9` | 8/8 | `JML $8283A3` | Release the projectile on this offscreen path. |
| `82:83A5` / `0103A5` | 16/8 | `STZ $00` | The release clears the header without resetting either fractional byte. |

## Scope and replay

X1 USA only. The exercise does not include full scheduler RNG traffic, player input,
graphics, audio, or a complete managed fight. The .NET 9 Release observations use
`ce0f310a6cdcdf87e155493f6df2f85840e8997f` and 21 checked portable PDB documents.
Relevant code is compared to `8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b` with the same player-holder
and unrelated Boss.cs X3 property limitations as the first slash. The 18 host result
lines have SHA-256 `f1b18c18e8d555c6b5b635d4180aa6e7c3202fb3fe8b81207b01ff74c7a331ab`.

Set `XSHARP_TEST_ROM_X1` to the private project image and `XSHARP_TEST_JEDI_BUILD`
to the trusted test output with symbols. Regenerate and verify with

```sh
python -B tools/parity/native_x1_jedi_volley.py --build "$XSHARP_TEST_JEDI_BUILD" --write
python -B tools/parity/test_x1_jedi_volley.py -v
```

Omit `--build` to use the digest-checked recorded outcomes. Omit `--write` to check the page.
