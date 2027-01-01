# P01 · X2 body tile requests

The [three submission controls](p01-x2-moth-submissions.md) now continue
through the final input and check X's body page on every player visit.
The command-order checks retain their original windows and owners.

The production player's X2TransferImage drives X2SpriteGraphicsControl
with the initial graphics cache. The comparison reads both $00:D36D
queue captures, checks their equality and matches each active record
by dispatch order and logic counter. Neons reaches one command on the
following display. A retained display consumes no second record. All
eight-byte descriptors in the body page from $6000 up to the weapon
page at $6280 are checked in order, including visits with no request.

| Movie | Visits | Descriptors | Bytes |
| --- | ---: | ---: | ---: |
| Neons | 727 | 284 | 117,920 |
| Burner | 609 | 224 | 91,072 |
| Slope Jumps | 568 | 262 | 112,576 |

The independent queue check covers request metadata. It leaves the
script observer, tile contents and whole-scene comparison separate.
