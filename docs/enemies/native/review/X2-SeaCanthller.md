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

## Hull reflection and searchlight presentation

At $07:D776 the invisible parent owns its own weapon receiver. $07:D827
sets the contact enable before $08:D79A. Its $06:CB2C descriptor has a
mirrored center at (+7, −1) and radii (41, 13). A four-pixel pellet can
hit at X offsets −38 through 52 and Y offsets −18 through 16 inclusive.
The $29 hull reflects all 38 weapon columns while its HP byte counts
piece losses. The linked $2A receivers run later. They use resistance row
zero while protected, then row two after $07:D9E5 releases the gate.
$03:96F4 leaves parts 0 through 4 on the ship at zero health with their
broken images and skips further weapon passes. The other three detach.
Installing another hitbox on each broken part would expand the hull.

The managed wide sweep already checked the center on both approaches.
The historical [edge comparison](../../../parity/native-searchlight-bounds/README.md)
describes an earlier build. A fresh isolated run of both probes agreed
on phase, command, cue, heading and turn in all 20 trials. $03:94E6 permits screen coordinates 1 through
256 horizontally and 1 through 224 vertically. The aim calculation at
$03:9596 and the window request at $03:9671 use different offsets from
that center. A lock switches to $03:9331, which can continue with the
center outside the viewport. Applying the acquisition gate to an active
laser would suppress valid hits.

The two Cx4 pages now use the camera sampled with the request. The normal
hardware-backed path masks the BG3 water pass on every visit. $03:96CC
toggles the OBJ mask by logic-clock parity, and $03:92FC adds both map
layers for a narrow beam. The color sample is the existing RNG draw.
$03:9301 triples its low byte with eight-bit wrap. The three sequential
$2132 writes can each replace more than one channel. The optional X2
content build checks the SHA of the resulting 256-color table in obj.
Without that table the beam keeps the yellow acquisition color. Hosts
without a composition target retain the shaded sweep and draw the
narrow beam from the same rows.

X2SeaCanthllerContactTests covers the descriptor edges, all five retained
parts and exposure. X2SeaCanthllerProjectionTests exercises all twenty
camera trials with a linked actor, row coverage at three output sizes,
both directions and a camera move between submission and draw. The
optional test_x2_bank03_sea_canthller probes the original weapon and
window routines, including every color sample. These checks complement
the existing linked and sweep fixtures. A Windows capture is still
needed for end-to-end layer composition, actual display timing and
color restoration across destruction and stage fades.
