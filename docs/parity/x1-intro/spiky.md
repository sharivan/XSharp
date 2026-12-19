# Spiky on the highway

The [first Bee Blader approach](0.json) and [falling floor](2.json) clips use X1 USA Rev 1 (SHA-1 `C65216760BA99178100A10D98457CF11496C2097`). Samples are zero-based video frames. The original [Spiky controller analysis](../../enemies/native/spiky-controller.md) used the earlier USA revision. The body entry moves from `$82:9BCB` to `$82:9BD2` in Rev 1. The two revisions share the terrain classifier and animation data at the same addresses.

## First dispatch

The camera scan reserves one of 15 enemy records at `$0E68 + 64*n`. Phase zero has a placement but no initialized controller. Clip 2 shows why this distinction matters. On sample 225 the record already holds the new coordinates, including fractions `C0/58`, while its old animation pointer is still `$BA71` and its upward speed is still `$FE60`.

Rev 1 dispatches via `$82:9BD2` and the table at `$82:9C6A`. The initial handler `$82:9C70` assigns contact damage 2, HP 2, resistance row 3, horizontal speed ±384 and upward speed −1024 in signed 8.8 units. It probes terrain via `$84:91BE` and loads animation 0. After the handler returns, the ordinary no-hit path calls `$84:9ACD` at `$82:9C2F`. It stores the grade at +$38 and sets +$02 to 2 for a slope with +$03 clear.

XSharp used to leave the grade at zero until the next motion update. The two recordings caught that difference on samples 503 and 226. The classifier returns 5 for a wheel moving left both on flat ground and in air. Running the same classification after initialization also lets a wheel placed on a slope enter the slope handler without an extra initial roll. That slope case is covered separately by [controller tests](../../../XSharp.Tests/X1SpikyControlTests.cs).

| Clip | Reserved | First dispatch | First movement | Last occupied | Occupied samples |
| --- | ---: | ---: | ---: | ---: | ---: |
| 0 | 502 | 503 | 504 | 616 | 115 |
| 2 | 225 | 226 | 227 | 231 | 7 |

* Clip 0 starts at (624, 368). Contact with tile `$34` corrects Y to 364 before the first horizontal displacement. The visibility byte (+$0E) clears at 606. The wheel keeps moving through sample 616, then leaves the enemy pool at 617.
* Clip 2 starts in air, then touches `$35` at 228. At 230 the depleted shell leaves the wheel in phase 4 with one HP and script `$AF:B3A6`. At 231 the exposed wheel changes horizontal speed from −384 to −379, then takes the fatal hit. `$82:9BE8..9C03` masks bit 7 of +$27 to test depletion and recognizes `$80` as the spent-HP marker. The one-update death latch uses +$3B and +$34. The wheel still occupies the record at 231 and disappears at 232.

## Audit boundary

[The auditor](../../../tools/parity/x1_spiky.py) compares a multiset of complete records because the replay host does not export enemy slot addresses. It checks both pending and active membership, 24-bit position, phase/subphase, slope phase, grade, contact, side and floor samples, airborne state, gravity, both signed speeds, facing, visibility, HP, death delay and destruction/drop flags. It also checks animation cursor, remaining duration, flags and image against the host's selected state, sequence and frame. Only a set death latch makes +$34 meaningful. At 226 that byte still holds 30 from the old occupant.

The checks cover actor state, including hidden intervals. They do not establish rendered pixel equality or compare stale bytes from the previous slot owner as live Spiky state. [Auditor tests](../../../tools/parity/test_x1_spiky.py) cover birth latency, fractional placement, field mutations, death and duplicate/hidden records.
