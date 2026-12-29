# X3 charged Frost Shield and Earth Commander

The [earlier rotor comparison](native-frost-rotor/README.md) records the
initial failure. The geometry agreed in all nine comparisons. The real
rotor escaped in two of the three positions. Its contact damage was zero
and the adapter also reported zero as its shield response. At $04:EB42
the original clears contact damage, then at $04:EB46 it writes receiver
three separately. The correction keeps those fields independent.

## Order of the three passes

1. During the enemy projectile pass the active rotor calls $04:EBB0.
   It reads the weapon attachment left by the preceding visit. The dry
   charged parent can deal damage directly here. Other projectile IDs
   retain the late interception path.
2. The owner reads the new mode before the rotor is freed. On a lethal
   hit $07:9C52 advances the owner's attack and increases contact damage
   from two to three. $07:9C68 requests both rotating arcs while the old
   slot is still occupied. If the early hit is inhibited neither arc is
   requested.
3. During the later player weapon pass $01:BC29 calls $04:CC0E and
   $04:CC35 clears the selected projectile. This pass still runs if the
   earlier receiver did not accept damage.

The independent recording control in the shared research branch
(`native-x3-catfish-shield-contact`, including revision `e2e9a266`)
separates these passes on the first rotor contact at 2972. The preceding
offset (28, −3) misses. The next offset (22, −7) hits. Comparing the
first 8 KiB of WRAM through 2836–3167 and 3934–4118 also exposes eight
lethal hits and two distinct exits. A test that changes only the dry
return mode can preserve those contacts while changing the interrupt
location. The timer and contact sequence alone cannot verify that mode.

## Surviving targets

An ordinary eligible target with 12 or 15 HP receives lethal damage.
The weapon enters mode six and the next receiver remains eligible.
At 16 or 19 HP the target survives, $04:CF4E inhibits subsequent hits
and the weapon enters mode eight instead. These controls use both rows
two and three and both starting modes two and six. On a dry return
$01:BCFE locks the parent temporarily, restores phase four and clears
the lock before jumping back at $01:BD11. This path leaves the primary
mode at six. The water and child paths keep separate rules.

Run the managed cases `X3RotorShieldOrderTests.cs` (in
`CommonEnemyIntegrationTests`) and `X3ChargedFrostShieldTests`.
The edge pairs include horizontal offsets 25/26 at −7 and vertical
offsets −9/−10 at 22, as well as the original one-pixel rise at 33–35.
Run `python -m unittest test_x3_frost_receiver_chain test_native_frost_rotor`
in `tools/parity` with the private X3 USA reference.
The archived report describes the earlier build. These checks establish
the tested weapon and receiver rules. Artwork, remaining entities,
their order and full-scene parity are separate checks.
