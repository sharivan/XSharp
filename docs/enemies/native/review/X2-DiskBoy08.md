# X2 Disk Boy 08

The [source receipt](../disk-boy-source.json) and the supplied X2 logic at
`$05:8DD5..8DEC` put command `3B` before the allocation attempt. Only success
sets the owner's outstanding disk flag. Failure also leaves a previously set
flag intact. The first throw in [the body capture](../captures/disk-boy-body.csv)
runs from 17054 to the return to waiting at 17092, with release at 17081.

`X2DiskBoy08ReviewTests` exercises that animation with a successful callback
and with a rejected allocation, including an already outstanding disk. A
separate unobstructed flight checks the countdown and draw decisions from
`$05:905C..9097`. The disk draws every update through 30 remaining, then on
odd logic counters only until expiry on its hundredth movement update.

These are model checks. The failed allocation is a source-derived case. The
capture shows successful throws. Engine pool exhaustion, actual sound output,
camera removal and whole-scene timing remain outside these tests.
