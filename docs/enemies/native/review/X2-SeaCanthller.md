# X2 Sea Canthller linked-part teardown

The source revision in [the encounter receipt](../sea-canthller-source.json)
matches the supplied X2 image. At $07:D833 the parent sets the shared exit
flag. The $03:9132 part dispatcher immediately stops its attacks, damage
checks and animation, resetting the searchlight. Subsequent calls to
$03:946B copy the parent pixels and draw on odd logic ticks. After the
weapon-energy drop attempts at $07:DAA2, the flag becomes negative and the
remaining pieces retire before any gate restoration delay.

Previously a surviving turret could consume a pending volley command during
the sink and stay active through gate restoration. The focused regression
injects that command at the early destruction boundary. It checks contact,
shot acceptance, pose, position, blink and removal through the drop tick.
It drives the route directly to isolate parts from sound, effects and items.
The existing movie fixture covers parent exit updates separately.
The timing of broken-piece debris and searchlight color restoration still
needs an integrated comparison.

## Exit pickup correction

[The four-attempt routine](../../../parity/native-code/x2/x2-shared-07dc0b.md)
sets A to 5. The selector multiplies it by eight and reads from $06:B096
plus $28. The earlier 31-byte receipt stopped at $06:B0B2. The added
five-byte receipt at $06:B0BE covers all reachable weights. In decimal,
the first 178 values miss. The next 48 produce item 1 with parameter 1
and the final 30 produce item 1 with parameter 0, given free slots.
The amount lookup at $01:D2B7 requests two and eight units of weapon
energy respectively. Actual collection, capping and fallback remain open.

`SeaCanthllerRoute.cs` and `SeaCanthller.cs` select health pickups using
thresholds 220 and 244 at the reviewed revision. The existing C# regression
uses selection bytes 219, 220, 243 and 244, expecting three health drops.
The isolated CPU test uses the same coordinate and selection draws and
finds four weapon-energy requests. It also checks full slots and all 256
selection values. Preserve the two coordinate draws before every attempt,
including misses.

The empty drop field at frame 5,447 cannot choose between these formulas.
The recorded seed yields 10, 4, 107 and 91, all below either first threshold.
Recheck an exit with at least one successful draw before using that capture
as evidence of the generated item type. The original CSV is unchanged.

## Restoring the encounter during exit

In XSharp, a piece that has finished its exit releases its entity slot.
The encounter can remain alive through the gate animation. Its saved list
then contains an invalid handle, which reads back as a null entry. Ignore
that entry and retire a remaining piece only when it still belongs to the
exiting body. A replacement in the old slot must survive.

The isolated regression retires one piece, reuses its slot for a timer,
round-trips the list through the engine serializer and checks the seven
surviving pieces and the timer. The packaged `--sea-canthller` regression
runs on X2/03 checkpoint 1 with and without native object slot limits.
It destroys six pieces, saves at the first
gate cue and compares the 13 remaining cue times, 14 restored tiles and
final actor cleanup before and after reload. This checks XSharp's save
and restore path independently of the original parent route recording.

| Address | Length | SHA-256 |
| --- | ---: | --- |
| $03:9132 | 46 | 02a0651fe5f94d00a70fe2cdebd3f84a6069cabc244f7a3ad74109e289414fda |
| $03:946B | 45 | 6b239dcd4fb56e61788ee67497b264a48c68a6c8be1439dbd6844de373de2cbc |
| $07:D833 | 23 | fa239f0941702d13443133f64dc856dbc38b33fcf58abccf00374f58a5375b88 |
| $07:DAA2 | 40 | 2f5996e25d9e966044b2447c1b58da06327d2108079079807f2f813e6e426560 |
