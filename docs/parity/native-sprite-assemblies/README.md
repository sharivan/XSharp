# Sprite assembly directories and CPU consumers

A group selects a packed list of 24-bit pointers. Its first entry describes a frame, whose first byte is the number of parts. The two levels of pointer values, the counted record sizes and source hashes determine the scope of this audit. The [coverage table](../../reverse-engineering-coverage.md) counts each byte once. Only structural metadata is exported.

| Game | Groups | Frame pointers | Distinct records | Table bytes | Record bytes | Unclaimed bank tails |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 176 | 3,437 | 3,143 | 10,839 | 148,595 | 143 |
| [X2](x2.md) | 176 | 4,072 | 3,381 | 12,744 | 144,121 | 252 |
| [X3](x3.md) | 187 | 4,691 | 4,081 | 14,634 | 175,585 | 255 |

## Bounds and input

The native long indexed load gives the directory root. Its first target marks the end of the group table. The first frame target bounds the last frame table. All successive list displacements are positive multiples of three. Every group fits the seven-bit frame index. Distinct counted records are contiguous inside each bank. A record can be shared across groups and the pointers can go backwards. No group count or frame count check is visible in the native lookup. Do not infer 256 groups merely because a selector occupies a byte. Continuing the root scan past its first target would interpret frame pointers as additional groups.

The probes enter with native M8/X16, D=0, decimal clear and X pointing to a private actor. Actor `+16` selects the group. Only the low seven bits of `+17` select the frame. The group lookup reads one extra byte into `1F`. Only `1C..1E` enter the indirect reads. Those reads overlap by a byte and form a pointer in `18..1A`. All original selector pairs are checked with bit seven set and clear and with two attribute patterns.

## Three CPU paths

- The [X1 selector](../native-code/x1/x1-service-819588.md) runs inside the [ordinary OAM writer](../native-code/x1/x1-service-8280b4.md) at `80:D6BD`. Each part is signed X, signed Y, tile and flags. Flag 20h sets a 16-pixel size, otherwise it is eight. Actor `+11` bit six reflects X to `−dx − size`. The signed `+19` adjusts Y before camera subtraction. The writer accepts top-left X from −16 through 254 and Y from −15 through 223. It tentatively stores coordinate words before rejection. Accepted parts overwrite their high bytes, add the tile bias, combine flags and pack X bit eight and size into `E6`. Every four accepted parts commit a high-table byte. The exhaustive pass starts with empty OAM and does not model a full-list abort.

- The [X2 packer](../native-code/x2/x2-service-00d25a.md) at `00:D42A` and [X3 packer](../native-code/x3/x3-shared-00dd55.md) at `03:8F70` use `6220 + 16 × old(6620)`. The count increments before the record writes. Actor coordinate words are absolute. Bits seven and six of `+11` go to record `+6`, the low six to `+4`, and the tile offset to `+5`. The three-byte target at `+7` is written with two overlapping words, including two writes to `+8`. The field order flags, signed X, signed Y, tile in the target itself is interpreted by `EnemyExtractor/SpriteExtractor.cs`. This CPU path sends its pointer to Cx4. It does not unpack the parts on the main CPU.

## Comparison and remaining evidence

For the groups within these bounds, `SpriteExtractor.Frames` agrees on list addresses, frame addresses, counts, signed offsets, sizes, tile indices and flags. The extractor uses later table addresses as bounds, including candidates beyond the actual group directory. The independent check stops at the first list and first record. Only in-range selectors were compared. A matching assembly does not establish animation timing, live selector reachability, Cx4 execution, VRAM contents or screen parity.

`XSharp/Engine/Graphics/X1SpritePieces.cs` uses the observed X1 clipping bounds for a 256 × 224 view. Its helper also allows vertical reflection. Here the tested actor path retains only bit six for coordinate reflection. Verify the specific caller before applying the general flip flag. The helper comment refers to `80:D76A`. The two tested comparisons on this revision are `80:D7C1` and `80:D7E0`.

## Reproduction and field lookup

Set the original image paths as in the [routine index](../native-code/README.md). Run `python -B tools/parity/native_sprite_assemblies.py` to verify structure, `--execute-all` to execute the 24,400 CPU fixtures, or `--compare-managed` to also compile the checked-out extractor with .NET 9 and compare the ordered fields in memory. Add `--write` to regenerate. No renderer or image writer runs. `python -B tools/parity/native_lookup.py X1 --bus 8D:AA58 --evidence` locates the first signed X field and all selectors sharing that record. Part indices and pointer byte indices are zero-based.
