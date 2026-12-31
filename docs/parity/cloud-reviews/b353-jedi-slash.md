# X1 B353 · When Jedi Sigma slashes

The [second descent](b353-velguarder-handoff.md) ends at t1285. Start u1 on t1286 with
the same stage 12 terrain and first combat state. This probe follows the [parent $65](../native-code/x1/x1-actor-65.md)
through its first horizontal approach and the [hostile $2C child](../native-code/x1/x1-pool-f793-2c.md)
until the next decision. **The charge trigger, the body and the damaging slash use separate
rectangles.** The compiled host accepts player positions outside the native trigger.

## Trigger geometry

Let dx and dy be X's integer origin minus Sigma's after the movement and terrain test.
Positive Y is down. The decision at `88:C7D1` / `0447D1` uses `86:D7A1` / `0357A1`,
a box centered 24 pixels forward and one down, with half-extents 13 and 24.
The shared test adds the target's half-extents and includes equality.

| Target | Forward distance | dy | Target Y offset | Target half-extents |
|---|---:|---:|---:|---:|
| Standing | 5…43 | −36…40 | −1 | 6,14 |
| Dash | 5…43 | −36…28 | +5 | 6,8 |

[OnAttacking](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs#L525) tests direction and the full width and height of
`SLASH_HITBOX`. Its integer criterion permits forward distances 1…43 and dy from −49
to 49. Equal X selects right and is also accepted while facing right. For example, at
24 pixels forward and 29 below, the host slashes and a native dash misses. At four
pixels forward and equal Y both native targets miss. At 44 pixels forward all miss.

The compiled callback ran on 614 distinct facing and origin combinations. For each facing,
sweep both integer axes from −54 through 54, centered at dy=0 and at 24 pixels forward,
then sample the corners around all four edges. Reuse those same decisions for the two
native target descriptors. The host test consumes origins only. The table counts selected
boundary cases and is unsuitable for estimating gameplay frequency.

| Native target bus / ROM | Both slash | Both miss | Native only | Host only |
|---|---:|---:|---:|---:|
| `86:A552` / `032552` | 246 | 275 | 0 | 93 |
| `86:BB38` / `033B38` | 214 | 275 | 0 | 125 |

## Linked movement and emission

Hold X at (128,176) and run the parent starting at (208,174) facing left. The mirrored
control moves Sigma's initial X to 48 and faces right. Both targets use both directions.
All four walks have the same phase changes and request timing.

| u | Action / step | Left run X,Y | +$33 | Body +$20 | Trigger checked | $2C requested |
|---:|---|---|---:|---|---|---|
| 1 | `00/02` | 208,174 | 32 | `D787` | no | no |
| 17 | `00/04` | 208,174 | 32 | `D78B` | no | no |
| 18 | `00/04` | 204,175 | 31 | `D78B` | yes | no |
| 26 | `00/04` | 172,175 | 23 | `D78B` | yes | no |
| 27 | `06/00` | 168,175 | 22 | `D78B` | yes | no |
| 28 | `06/01` | 168,175 | 22 | `D78F` | no | no |
| 33 | `06/01` | 168,175 | 22 | `D78F` | no | yes |
| 70 | `08/00` | 168,175 | 22 | `D78F` | no | no |

The first charge sets VX to ±4 pixels per movement call. A 48-pixel bias beyond the player
puts 32 in +$33. The marker at u17 enables motion. Each moving visit checks terrain with
`86:D77D` / `03577D`. At u27 the remaining distance is 40 pixels, inside the trigger.
The action changes immediately. The ordinary weapon test in this visit still uses
`86:D78B` / `03578B`. Only u28 switches it to `86:D78F` / `03578F`. The host entry
speed is also ±4. On acceptance the compiled callback sets velocity to zero. Its slash
callback remains active at local counter 43 and returns to idle at 44. These callback
counter checks do not synchronize a complete host walk to the ROM.

## Child lifetime and contact admission

* The positive marker at u33 reserves `1428` and links +$0C to $0E68.
  The projectile scan has already run. If only the last record is free, the same marker
  reserves `15E8`. A full eight-record pool loses this launch. Freeing all
  eight at u34 yields no retry through u70.
* At u34 the child starts with 20, counts to 19 and installs contact amount 14. It makes
  four calls per surviving pass, 76 in total. The descriptors begin at
  `86:C3EF` / `0343EF` and continue every four bytes through $C3FB. There are
  10 display attempts on u34, 36, …, 52. At u53 it releases
  before the next contact call.
* The main walk keeps $0C32=1 with the alternate record empty. In independent copies,
  clear $0C32 for a single pass and stop before the player response at `84:9D07` / `021D07`.
  The first scan at u34 has no previous display status. Every probe u35–52 reaches
  the response boundary on the first rectangle, including scans that skip display.
  This establishes eligibility only. These calls do not imply repeated damage.
* At each of u34–36 the owner HP controls $00 and $80 release immediately. $01 and $81
  retain all four calls. A restricted pass with $1F14=1 instead freezes the positive
  live record. Inserting it after u33, 34 or 35 gives the following observations.

| Insert after u | Count held | Resubmit | Count on ordinary resume |
|---:|---:|---|---:|
| 33 | 0 | no | 19 |
| 34 | 19 | yes | 18 |
| 35 | 18 | no | 17 |

The existing [JediSigmaSlash class](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigmaSlash.cs#L26) references
`SHOT_DAMAGE` (8) and `SHOT_HITBOX`. The inspected [slash callbacks](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs#L548)
stop movement and test the counter. Keep the charge trigger independent of that child
class. The native amount of 14 belongs to the emitted $2C record. It precedes any armor,
player invulnerability or response rules.

## Executed instructions

| SNES bus / headerless ROM | A / index bits | Instruction | Effect |
|---|---|---|---|
| `88:C765` / `044765` | 16/8 | `BCS $88:C771` | Carry follows the facing bit. The two velocity choices are ±$0400. |
| `88:C787` / `044787` | 8/8 | `STA $33` | Store the biased distance divided by four. |
| `88:C79C` / `04479C` | 8/8 | `BPL $88:C7A6` | A negative marker enables movement for the next update. |
| `88:C7AD` / `0447AD` | 8/8 | `BEQ $88:C7C2` | Zero remaining ends the run before any overlap test. |
| `88:C7B4` / `0447B4` | 16/8 | `STA $20` | Use the terrain descriptor first. |
| `88:C7CA` / `0447CA` | 16/16 | `STA $20` | Install the separate short-range descriptor. |
| `88:C7D1` / `0447D1` | 8/16 | `JSL $849C0E` | X=$0BA8, D is the boss. Call the shared overlap routine. |
| `84:9CAB` / `021CAB` | 16/16 | `SBC $04` | Carry includes equality at the summed horizontal extent. |
| `84:9CF2` / `021CF2` | 16/16 | `SBC $06` | The vertical test also includes equality. |
| `88:C7D7` / `0447D7` | 8/8 | `BCC $88:C7DF` | Carry clear leaves the charge active. |
| `88:C7DB` / `0447DB` | 8/8 | `STA $02` | Carry set selects action 6 with step 0. |
| `88:C8AD` / `0448AD` | 8/8 | `STA $36` | The first slash update selects displacement 8 for the parent body. |
| `88:C8B7` / `0448B7` | 8/8 | `BPL $88:C8BC` | After the zero check, a positive marker requests the projectile. |
| `88:C8C0` / `0448C0` | 8/16 | `BNE $88:C8E1` | Z clear skips the creation writes. |
| `88:C8DE` / `0448DE` | 16/16 | `STA $000C,X` | Write the parent D into child +$0C. |
| `88:82CA` / `0402CA` | 8/8 | `BNE $88:82D0` | Low seven owner HP bits control lifetime. |
| `88:82F6` / `0402F6` | 8/8 | `DEC $37` | Setup counts down from 20 immediately. |
| `88:8307` / `040307` | 8/8 | `JSL $849B03` | Try the first of four rectangles. |
| `88:832E` / `04032E` | 8/8 | `JSL $849B03` | The fourth attempt precedes display selection. |
| `88:8335` / `040335` | 8/8 | `BCC $88:833B` | Carry clear skips even counts. |
| `80:D4D7` / `0054D7` | 8/8 | `JSL $8280B4` | The restricted pass may resubmit without calling the child. |

## Reproduction and scope

The compiled control uses a private .NET 9 Release build from `ce0f310a6cdcdf87e155493f6df2f85840e8997f`.
It checks assembly identities and 18 portable PDB documents. The participating sources
were compared at `8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b`, excluding changed player code used
only as a position holder and disregarding an unrelated X3 property added to Boss.cs.
`BaseEngine.AddJediSigma` creates the actor in the strict X1 test fixture. Empty poses
allow state registration without graphics. Invoke the compiled callbacks with fixed
origins and no movement solver. The 614 output lines have SHA-256 `f8f4cd7d9d3571d548d535bb13d17fe59fba20ac3ed5df55cb076fe4c6e93240`.

With `XSHARP_TEST_ROM_X1` set to the private X1 project image, run

```sh
python -B tools/parity/native_x1_jedi_slash.py --build "$XSHARP_TEST_JEDI_BUILD" --write
python -B tools/parity/test_x1_jedi_slash.py -v
```

`XSHARP_TEST_JEDI_BUILD` points to the trusted test output with portable symbols.
Without `--build` the generator uses the digest-checked callback results reconstructed
from the stated predicate. Omit `--write` to verify the page. No pictures, playback,
complete frame equivalence or X2/X3 behavior are inferred. Later shot patterns and
weapon damage to the second form require separate controls.
