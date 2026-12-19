# X2 Barite Laser

Reviewed the supplied X2 USA projectile 11 control against the existing
`x2/2d-barite-laser` data and `BariteLaser.animations.json`. At the terminal
growth flag, $02:DEB3 calls $02:DEFA for the muzzle offset and $02:DF31 for
the sector velocity before selecting the flight pose. The position changes
only by the muzzle offset on this update. The public engine velocity previously
remained zero until the next update even though the private components were
already set. The correction exposes the signed velocity immediately.

The regression checks all six offset and velocity combinations in screen
coordinates, including growth and flight poses. $02:DED8 decrements the
60-tick timer before movement. The test checks 59 displacements, visibility
below 20 ticks and retirement without a final displacement. This covers
isolated beams. Probe 8201-U attachment, collision order and whole-scene
timing remain unverified.
