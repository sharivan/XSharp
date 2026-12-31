# B343 · Rangda’s green eye opens and closes two visits early in XSharp

Rangda Bangda's stationary green eye accepts shots for 75 visits in
both systems. In the compiled room and part controllers, **the whole
window starts and ends two visits early**. This changes damage in both
directions. The same result holds for each socket.

This [R196](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r196-full-rangda-bangda-encounter-review-b343)
check starts at the first green command. It keeps the
[approach and command draw](b343-rangda-gate.md) separate from the
[destruction orders](b343-rangda-orders.md). The existing
[eye tests](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Tests/X1RangdaEyeTests.cs) check colors, counts
and motion. The [smoke run](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/tests/XSharp.LevelSmoke/RangdaSmoke.cs#L45-L55)
starts its shot at an already exposed eye. This probe fires before the
opening and closing boundaries and lets the pellet travel to the eye.

## Eye clock

Count the room issuing command `$02` as t0. On that visit the room
runs before both eyes. The two eye clocks are independent of the
interval between the door and the command. Idle means the eye has
cleared its busy signal for the next room visit. Times are decimal.

| Run | First open | Hostile shot allocated | Last open | Idle |
| --- | ---: | ---: | ---: | ---: |
| ROM | 29 | 44 | 103 | 134 |
| XSharp | 27 | 42 | 101 | 130 |
| Opening +2 | 29 | 44 | 103 | 132 |

* X1 sets step 2 at t0 and advances the opening script on later visits.
  At t28 the update sets bit 7 of `+$0F`. The test precedes the update,
  so the change takes effect on t29. The actor clears bit 6 of `+$33`,
  opens `+$30` and runs the weapon check immediately. The 15-visit
  delay ends with one projectile `$26` at `$1428` on t44.
* The 60th hold decrement at t104 closes the gate before checking for a
  hit. The closing marker appears on t132. The eye clears `+$02/03`
  at t133 and publishes idle through `$1F3F` or `$1F40` at t134.
* The [host room](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/RangdaRoom.cs#L155-L169) calls [Begin](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/RangdaPart.cs#L97-L112)
  with a 28-tick opening. The [same visit](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/RangdaPart.cs#L122-L154) already
  decrements it to 27. At zero the eye calls `Expose(true)` before
  the receiver scan. [Closing](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/RangdaPart.cs#L218-L231) assigns 28 and goes
  straight to idle at zero.
* The diagnostic row adds two to the opening timer once, after t0.
  The contact window and the projectile allocation then agree. The
  idle signal is still two visits early. Check the closing marker and
  idle publication separately.

## Real pellet outcomes

Place X at room X 80 facing right or 176 facing left. Keep Y at 86.
The pellet starts at X 96 or 160, Y 83. The tested eye centers are
(184,83) and (72,83). Each pellet travels 13 visits to the near edge.
In the position column read right and left runs at t29 for early
launches or t103 for late launches. A dash indicates the projectile
is already gone or no hit occurred in the observed pass.

| Fire at t | ROM pellet X, R / L | ROM hit t | XSharp hit t | Opening +2 hit t |
| ---: | --- | ---: | ---: | ---: |
| 8 | 218 / 37 | — | — | — |
| 9 | 212 / 44 | — | 27 | — |
| 10 | 205 / 50 | — | 27 | — |
| 11 | 199 / 56 | 29 | 27 | 29 |
| 12 | 193 / 62 | 29 | 27 | 29 |
| 15 | 174 / 81 | 29 | 28 | 29 |
| 16 | 168 / 87 | 29 | 29 | 29 |
| 17 | 162 / 94 | 30 | 30 | 30 |
| 88 | — / — | 101 | 101 | 101 |
| 89 | — / — | 102 | — | 102 |
| 90 | 168 / 87 | 103 | — | 103 |
| 91 | 162 / 94 | — | — | — |
| 92 | 155 / 100 | — | — | — |

A t9 shot is already at X 199 or 56 at t27. XSharp accepts it. By
t29 it has crossed the eye and misses in X1. A t90 shot reaches X
168 or 87 at t103, the final vulnerable visit in X1. XSharp has
already closed. The arrival coordinates agree up to the first hit.
Check contact timing before changing the radius of the hitbox.

The [room total](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/RangdaRoom.cs#L113-L124) remains 32 on the visit that takes
the eye from 10 to 9. It becomes 31 on the next visit. The ROM writes
60 to `+$3C` and immediately decrements it to 59. XSharp
[sets the field](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/RangdaPart.cs#L90-L95) to 60 after its decrement site.
The diagnostic matches all 480 sampled visits
for exposure, pellet X, component HP and gauge. The comparison also
checks the one-tick difference in the recovery field. It stops one
visit after a hit, before a second pellet could test recovery.

## Last HP and the surviving eye

Set only the selected eye to one HP before the draw. The combined
health becomes 23. The same t9 launch now kills the eye only in the
unmodified host. The t90 launch kills only in the ROM and the delayed
host. A t88 launch kills at t101 even with the unmodified host.
It isolates a **second timing difference** after a common hit.

With the opening control enabled, the hit, retained contact X, shot
gate 0, remaining health, next command and draw result match. The
table gives the visit when the room returns to selection, followed by
the visit that issues the surviving eye's command. The final column
is the committed RNG word in hexadecimal.

| Defeated | Fire t | Lethal hit t | Contact X | ROM select / issue | Opening +2 select / issue | Command × count | RNG |
| --- | ---: | ---: | ---: | --- | --- | --- | --- |
| Right | 11 | 29 | 195 | 31 / 32 | 30 / 31 | 8 × 4 | `AD9E` |
| Right | 88 | 101 | 172 | 103 / 104 | 102 / 103 | 8 × 4 | `AD9E` |
| Right | 90 | 103 | 172 | 105 / 106 | 104 / 105 | 8 × 4 | `AD9E` |
| Left | 11 | 29 | 60 | 31 / 32 | 30 / 31 | 8 × 2 | `8F3C` |
| Left | 88 | 101 | 83 | 103 / 104 | 102 / 103 | 8 × 2 | `8F3C` |
| Left | 90 | 103 | 83 | 105 / 106 | 104 / 105 | 8 × 2 | `8F3C` |

On a lethal hit the ROM sets `+$01=4` on the eye. The side flag
remains 1. On the next visit the room publishes 22 HP but still reads
busy. The eye then publishes `$80` and retires. The owner can consume
the round two visits after the hit. It issues the reduced command on
the third visit, writing both saved addresses even though one slot is
empty. In the [compiled room](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/RangdaRoom.cs#L85-L88) the marked part is
already inactive on the visit after the hit. This correctly lowers HP
to 22 but also returns to selection one visit early. Compare the busy
signal and the HP sum independently.

## Executed sites

The room uses D = `$0E68`. Eye D is `$0EA8` for right and `$0EE8` for
left. The [command directory](../native-code/x1/x1-actor-5e.md) starts
at `88:AF73`, file `042F73`. Its five two-byte entries select setup,
opening, delay, hold and closing. The slot pointers are in
[room](../native-code/x1/x1-actor-5d.md) `+$33/35` for left and right.
Accumulator and index widths are checked at each listed site.

| Bus / headerless file | M/X bits | 65C816 | Observation |
| --- | --- | --- | --- |
| `88:AF70` / `042F70` | 8/8 | `JMP ($AF73,X)` | Use +$03 as the byte offset into the single-shot directory. |
| `88:AF7F` / `042F7F` | 8/8 | `STA $03` | Move to step two on issue. |
| `88:AF8F` / `042F8F` | 8/8 | `JSL $848F07` | Select script 1 for the green eye. |
| `88:B1CC` / `0431CC` | 8/8 | `STA $1F3F,X` | Mark the chosen side busy via X = 0 or 1. |
| `88:AF98` / `042F98` | 8/8 | `BPL $88:AFA6` | Stay closed when bit 7 of +$0F is clear. |
| `88:AFA0` / `042FA0` | 8/8 | `TRB $33` | Clear bit 6 in +$33 and admit contact this visit. |
| `88:AFA4` / `042FA4` | 8/8 | `STA $38` | Load the 15-visit delay into +$38. |
| `88:AFA6` / `042FA6` | 8/8 | `JSL $848EEA` | Advance the opening script after testing the marker. |
| `88:AE48` / `042E48` | 8/8 | `STA $30` | Start each eye check with +$30 = 1. |
| `88:AE4A` / `042E4A` | 8/8 | `BIT $33` | Copy bit 6 from +$33 into V. |
| `88:AE4C` / `042E4C` | 8/8 | `BVS $88:AE79` | V set skips both contact passes. |
| `88:AE4E` / `042E4E` | 8/8 | `STZ $30` | Admit the player weapon pass. |
| `88:AE50` / `042E50` | 8/8 | `JSL $849B43` | Resolve the pellet against the exposed eye. |
| `88:AE54` / `042E54` | 8/8 | `BEQ $88:AE75` | Z set skips damage handling. |
| `88:AE56` / `042E56` | 8/8 | `BPL $88:AE63` | Positive damage result skips the lethal path. |
| `88:AE5A` / `042E5A` | 8/8 | `STA $01` | A negative result sets the primary routine to four. |
| `88:B137` / `043137` | 8/8 | `STA $1F3F,X` | Publish $80 for the destroyed eye on its following visit. |
| `88:B13A` / `04313A` | 8/8 | `JML $828398` | Retire the eye slot. |
| `88:AB63` / `042B63` | 8/8 | `AND #$7F` | The owner masks out bit 7 after combining both eye flags. |
| `88:AB65` / `042B65` | 8/8 | `BNE $88:AB76` | Stay in Watching if any busy bit remains. |
| `88:AB74` / `042B74` | 8/8 | `STA $03` | Return to command selection with a round left. |
| `88:AB37` / `042B37` | 8/16 | `STA $0002,X` | Write the reduced command to the left slot. |
| `88:AB4F` / `042B4F` | 8/16 | `STA $0002,X` | Also write the right slot even if it has retired. |
| `88:AE6F` / `042E6F` | 8/8 | `STA $28` | Switch to receiver row 5. |
| `88:AE73` / `042E73` | 8/8 | `STA $3C` | Load 60 into the recovery counter. |
| `88:AE7D` / `042E7D` | 8/8 | `DEC $3C` | Consume the first tick during the hit visit. |
| `88:AFB9` / `042FB9` | 8/8 | `JSR $B17E` | Submit one unshifted shot after the 15 decrements. |
| `88:B18C` / `04318C` | 8/16 | `STA $000A,X` | Write ID $26 into the hostile projectile slot. |
| `88:AFBD` / `042FBD` | 8/8 | `DEC $38` | Count down the 60-visit hold. |
| `88:AFC7` / `042FC7` | 8/8 | `TSB $33` | Restore contact suppression on the last decrement. |
| `88:AFCB` / `042FCB` | 8/8 | `JSL $848F07` | Select script $10 for closing. |
| `88:AFD4` / `042FD4` | 8/8 | `STZ $02` | The closing marker returns the command to zero. |
| `88:AE9F` / `042E9F` | 8/8 | `STZ $1F3F,X` | Publish idle through the side index on the next visit. |

## Reproduction and limits

X1 USA 1.0 SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. Start from stage
`0A` placement 76 at `85:A2B3`, file `02A2B3`. The camera starts
at (5120,0). Use the [fortress fixture](../../../tools/parity/test_x1_fortress_victory.py)
through t101. Set the seed to `$1239` for right or `$1204` for left
before the count draw on t102. Use the t103 command as the common
time origin here. There is no extra global draw between those two
actor sweeps. On a firing visit submit request 0 through `81:93A8`,
then run the weapon and trail passes before the regular actor sweep.
The small-effect pool is occupied. The target is stationary, X is
held in the firing lane, body contact is excluded and enemy projectile
motion is outside this comparison.

The [compiled probe](../../../tools/parity/managed_x1_rangda_window.py)
uses the Release test directory at `ce0f310a6cdcdf87e155493f6df2f85840e8997f`. It verifies portable
PDB identity and 36 participating source hashes. Against
`8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b` the selected firing and gun-origin blocks match
in the two changed player files. The boss base adds an X3 property.
The other checked documents are identical.

That build lacks enemy art required by PackagedStage. The headless
fixture calls the real `RangdaRoom.Admit` and starts at Choose with the
same seed. Empty frames and a mock channel replace graphics and sound.
It calls [ShootLemon](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Player.cs#L3932-L3941),
advances the weapon, then runs [DispatchRemainingActors](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/X1TransferTiming.cs#L319-L354)
in room, right, left, nose order. Both sides allocate the pellet in
`$1228`. Marked actors leave the dispatch list. The probe observes the
room's response without simulating the full stage, input, rendering,
factory cleanup or debris. The two-visit adjustment is diagnostic.
Other eye attacks and the nose need independent checks. This evidence
is specific to X1.

Set `XSHARP_TEST_ROM_X1` and `XSHARP_TEST_RANGDA_BUILD` to the private
image and trusted .NET 9 test directory. The 72
host runs have SHA-256 `026ee2b9c57898e68a0703d691380d1f75dc6e117035e571d793b7fe02d3aaea` over the emitted text.

```sh
python -B tools/parity/native_x1_rangda_window.py --write
python -B tools/parity/test_x1_rangda_window.py -v
```
