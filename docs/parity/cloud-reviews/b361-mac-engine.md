# B361. Resident characters in the X3 rescue room

The [room study](b361-mac-room.md) and
[transfer study](b361-mac-transfer.md) identify two distinct operations.
The loader can reach bank 1 from the original image. The fixed actor
then needs to request it and the level must keep it available until the
later parallax flight switches to bank 2.

## Before the change

The shipped X3/00 package supplies 112 selector triples for seven object
sets, two character banks and eight palettes. The entry bank appears on both
map layers in the capture sequence. In two direct stage tests, X3 and a
visiting X1, the capture owner raised `LoadBackground` three visits after
`LoadObjects`. The engine still selected bank 0 on that visit. Both
tests failed before the new request and resources were added.
The [paired capture of the handoff](b442-b444-mac-handoff.md)
subsequently identified 17 preceding resource visits in the active
stage. The direct tests now include this delay before the same request.

## Native and packaged observations

* $08:8879 stages the compressed resource $81. The CPU decoder emits
  6,496 bytes. $03:ACD2 requests bank 1. $03:ACEE clears the request
  after the transfer and leaves VRAM resident.
* Characters $300 through $3CA affect 344 of 1,024 map definitions.
  Each affected quadrant retains its map word, including the flip and
  color row. Collision, map IDs and tile priority remain unchanged.
* `test_x3_mac_atlas.py` reconstructs both 512×512 index images from
  the CPU transfer, native map words and stable package quadrants.
  It also verifies the hash of the sparse data prepared by the local
  build. The separate managed decoder test checks all three bank
  windows against the CPU.
* In the complete 256×256 foreground scene at (24,2), 30,752
  indices differ from the entry image. Of these, 5,757 change from
  a zero low nibble to an opaque color. The affected background
  scene at (14,5) differs at 12,338 points.

## Runtime

`Mac` consumes the character request without changing the object
or palette selectors. The exported bank has priority. The existing
native package instead receives prepared layers for the 56 missing
states when the optional local resource is available. This compatibility
path verifies the package identity, native source, selector family and
entry atlas hash. It retains the prepared index images across palette
rebuilds. Without either source, the entrance stays usable.

A private export increased the selector count to 168 and retained the
paths of the 112 previous triples. The 11 previously referenced external
snapshots matched by JSON content. The raw export omits the sandbox
music metadata. All six new snapshots reproduced the expected index
image on both layers. No private package or character data is included.

## Stage checks

`X3MacCharacterTests` exercises the capture owner with a normal X3
pilot and a visiting X1 pilot, then seeds the later camera bounds.
The test scans the columns starting at the palette event. Marker 74
writes palette 5 at X=6016, returns to 4 at 6015 and selects 5 again
at 6016. Both map palettes agree on rows 6 and 7. With Zero in control
the test holds Right to start the door crossing. It checks the changed
pixels while the door is moving and the complete room after closure.
The same test then selects the later bank 2 and reloads checkpoint 1.

A separate check visits all 56 combinations, calls the graphics rebuild
and restores the entry and later banks. The missing-resource case covers
the legacy archive without a supplement and the new archive without a
supplement. The private 168-state run uses a stage fixture pointed at
the local export, leaving the sandbox archive untouched.

The CPU camera positions in the room study serve as clip boundaries.
For X=5902, 5905, 5961, 6023, 6084 and 6128 the expected changed
visible counts are 0, 145, 7,638, 16,407, 24,564 and 30,752.
These are layer and palette tests on memory textures. They do not
certify the on-device composite, the two palette animation phases or
an uninterrupted movie between the two setups.

## Reproduction

From `tools/parity`, with the approved X3 image available, run

```sh
XSHARP_MAC_ROOM_DOTNET="$(command -v dotnet)" python -B -m unittest -v test_x3_mac_room test_x3_mac_atlas
```

In the Release test assembly, select `X3MacCharacterTests`,
`X3MacStageTests` and `X3MacRoomTests`. Prepare the optional stage
banks from the local source first.
