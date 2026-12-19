# X2 Gas Pipe contact timing

X2 USA event $30 uses the controller recorded in direct-control-source.json.
The local $02:CB3A..CC83 block matches the recorded SHA-256. On ignition,
$02:CBA1 queues the burning branch. Only its next update at $02:CBCC
selects script 1 and installs the fire box. Previously GetHitbox switched
one update early. The two records in GasPipe.animations.json at $06:CDD8
and $06:CDDD give gas and fire dimensions of 38 by 24 and 40 by 16.

X2GasPipeChangesContactBoxOnlyWhenBurnStartsAndRestoresItAtClosure checks
the queued transition, burn initialization, the 90-update script change
and the closing end marker at update 15. Script 2 uses frame 16 both
before and on that marker. $02:CC07 restores the gas box at the marker.
The test calls Ignite directly. It does not validate Morgun overlap order,
live collision delivery, rendering or offscreen behavior.
