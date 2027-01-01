# X3 Heart Tank contact and restricted effects

The [item comparison](p04-x3-catfish-heart-actors.md) exposed
a five-pixel lag in both armor components at contact. On the
following update the first palette timer had 61 ticks left,
one more than the captured 60. The two palette programs kept
that displacement after release.

## CPU controls

$01:E94C commits the pickup after player movement. $00:DA7F
still visits both components. Seeding two different Y coordinates
in the CPU test at contact, on consecutive held visits and on
release produces the same final player Y twice at $01:839D.

$00:DB34 restricts the small-effect scan to negative headers
during the hold. Seeding a palette timer with five and keeping
the $81 header lets $04:BC0A decrement it to four. Clearing bit
seven leaves five. A ground spark copied from the same scene
also retires only under the negative header. On release, both
header signs permit the update.

## Engine and checks

The final armor copy now runs on contact with either a Heart
Tank or a recovery item. Contact admits the restricted effects
whose pass is still due. Held visits advance both initialized
palette clocks. Release uses the regular pass once.

The C# scene test failed at the contact coordinate, then at the
first held palette tick when isolated. The corrected playback
matches 962 armor positions, 962 palette timers and 962 program
pointers over the 481 updates. Including the loaded state gives
964 agreements in each field. The five private Python tests
also cover 964 pending flags and 1,174 active pairs. This
removes 178 position, 428 pointer and 432 timer differences.
Eight facing differences remain in the wall transition.
