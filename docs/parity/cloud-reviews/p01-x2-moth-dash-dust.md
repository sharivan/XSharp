# X2 Moth dash dust on the presented stage

The common X2 effect dispatcher selects the picture from the small object's
animation script. The six pictures of sheet `$17` occupy 23 cells in the
packaged `WallSlideEffect` sequence because the sequence also encodes holds.
The former lookup treated the image ordinal as the cell index. The dispatcher
now selects the start of the corresponding run, keeps the native script in
charge of timing, and applies the script's facing and component pivot. The
two odd-sized crops and the last six dots need separate pivot corrections.
Compact six-frame sheets keep their direct indices. The dash spark, wall
kick and impact use other sequences.

The six right-facing shapes and colors matched the original component
compositions at all 447 opaque pixels. The engine test follows the whole
script on both sides and also exercises a compact sheet. This change is
independent of stage admission, the replay and the camera.

The RGB24 observer compares the presented 256 by 224 stage at the same
display, including the preceding submission at a hold. Before this change
the packaged player banks gave 28 different pixels at each of Neons 263
and 264 and Burner 263. The prefixes through 264 and 263 now match and
are covered directly, alongside the existing controls without the banks.

| X2 route | Displays | With player banks before → after | Without player banks before → after |
| --- | ---: | ---: | ---: |
| Neons | 917 | 570 → 646 | 552 → 624 |
| Burner | 797 | 545 → 610 | 446 → 509 |
| Slope | 568 | 58 → 58 | 58 → 58 |

Counts are exact whole-display matches. No previously equal display was
lost. Both configurations changed 136, 124 and 136 image hashes respectively.
The Gator control changed 211 of 512 image hashes in each configuration.
Its local run has no reference video. The sampled playback state and camera
coordinates were unchanged on all four routes in both modes.

With player banks the first residuals are the detached sparks at Neons
265 and Burner 264. Without them, the earlier dash body difference remains
at 261 and 260. In both modes Neons 483 and 484 are exact. The purple shot
still differs by 325 pixels at 485 and 386 at 491. These measurements cover
the logical stage surface and do not certify a desktop backend or a movie.
