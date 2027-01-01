# X2 detached spark on the dash transfer

The small object on sheet `$60` continues to own its script, position,
facing, lifetime and submission order. The X2 sustained dash transfer
already contains the eight OBJ tiles for its seven images. The optional
`Players/X2/DashSpark.bin` resource stores only their 179 bytes of assembly
records. The build validates this resource separately. The three existing
dash banks retain their lengths and digests.

The player precache assembles the seven frames from that transfer once.
The effect uses the player's live palette. Its white at index 13 changes
during the first hold. A test compares all seven indexed layers with a
digest from the native VRAM and object compositions. X1 and X3 do not
request the extra bank. Missing lists retain the compact path.

Before this change the banked scanout was red on all 14 spark displays
at Neons 265–278 and Burner 264–277. The same-display RGB24 tests now
cover their uninterrupted prefixes through 315 and 314 respectively.
The next differences are at 316 and 315. The purple shot and both holds
at Neons 483–491 remain exact.

| X2 route | Displays | With player banks before → after | Without player banks before → after |
| --- | ---: | ---: | ---: |
| Neons | 917 | 653 → 681 | 631 → 631 |
| Burner | 797 | 610 → 628 | 509 → 509 |
| Slope | 568 | 58 → 58 | 58 → 58 |

With the banks the respective changed hash counts were 53, 30 and 27.
The Gator control changed 36 of 512 hashes. No reference video was
available for that control. No previously equal display was lost.
Without the banks all four routes kept every hash. The sampled playback
states and camera positions were unchanged on both passes. This measures
the presented logical stage and does not certify a whole movie or backend.
