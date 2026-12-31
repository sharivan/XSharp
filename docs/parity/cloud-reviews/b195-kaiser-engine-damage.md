# B195. Attacking Kaiser Sigma's missiles

## Receiver and interruption

In X3 USA, both $2C/06 and $2C/08 carry receiver 02 at +$28.
The CPU control follows $04:E3B3 with a weapon rectangle overlapping
the live projectile and varies only the weapon column. All 38 columns
on both receivers match the row at $06:E4A5 plus the word at $06:E4A9.
Columns 12 and 21 leave the receiver alone. A three-point pellet kills
the one-HP periodic shot and leaves 11 HP on a fresh steering shot.
A fatal weapon hit skips the player check and script advance. The
impact runs through $04:E8CD or $04:E929 and keeps state 4 until
the next dispatcher visit.

A single pellet can contact two receivers on the same tick. At the
steering volley, lower the first shot to 3 HP and place the pellet at
x=1912. The first hit leaves $10D8 in routine 6 with +$30 clear.
The second shot at x=1904 takes 3 damage and inhibits the pellet.
Moving the pellet one pixel right leaves the other three shots alone.
Both cases are covered on the CPU and with a real Buster in the
packaged room. Their initial overlaps are controlled setups.

A surviving steering shot struck by Tornado Fang enters mode $0A.
Normal and charged columns 14 and 23 leave 12 and 8 HP respectively.
At $02:DE07 the active selection determines whether the 16 counter
expires at zero or underflow. With Tornado Fang selected, the next
16 visits stay at the impact pose. With the Buster selected, 17 visits
stay there. An inserted hit on the third visit does no damage.
The next moving visit resumes at pose 33 in both cases. These timing
controls exercise the CPU dispatcher and the room. They do not replay
an entire Fang attack or cover every possible mid-stun weapon switch.

## Extraction and regression

The enemies module has a generated receiver 02. The boss module only
references the engine. The Kaiser bank therefore reads its row through
the same original pointer without an extra assembly dependency. The
generated size grew by 38 bytes. The remaining graphics, scripts, text,
boss row and BG2 tail matched byte for byte. The saved signature was
computed by running the build task on the private image and checking
the result against the old bank plus the independent weapon extractor.

Before the fix both missiles returned the supplied fallback of 99 for
column zero. A lethal Buster shot removed the target immediately and
all four drill controls moved on the first held visit. The updated
tests include X1, X2 and custom fallback attacks. The shared timer
also serves Atareeter, Blady, Caterkiller, Earth Commander parts,
Escanail, Helit and its projectile, and Weapon Dispenser.

From `tools/parity` with the private USA image available, run

```sh
python -B extract_x3_buster_damage.py --rom "$XSHARP_TEST_ROM_X3" --check
python -B -m unittest test_x3_kaiser_engine_shots.Launch
```

The packaged tests are `DopplerSigmaLayerTests.MissileDamage*`.
The earlier [impact reference](b195-kaiser-engine-missiles.md)
remains the control for the ordinary wall route.
