# X2 B209 and B210 | Wire Sponge's horizontal guard cast

**The two center rows stay connected in all 156 native submissions with a tip.** Both
directions pass in the stage and rematch rooms. A different result appears when the
[recorded managed link positions](../native-wire-handoff/managed.csv) replace the native
ones during return. The first gap opens on visit 23. On 24, cable pixels extend past
the metal tip. During extension, the paired controller positions agree.

This [per-visit ledger](b209-b210-sponge-cable.csv) adds OAM packing and visible edges to
the [controller comparison](../native-wire-handoff/README.md). Visits start with cast marker
n=0. The stage is $02, the rematch is $0C. Results apply to X2 USA SHA-1
`637079014421563283cded6aeaa0604597b2e33c`, with fixed room cameras, controlled player placement and roll.

## B209 · Outgoing edge

In the left stage cast at n=3, tip X is 160 and link 9 is at 175. On the lower center
row, the tip ends at 167 and link 9 starts at 168. At n=20, tip X is 41 and link 9
is at 56. The same boundary is 48 / 49. The 15-pixel center separation leaves no
blank column. The right cast mirrors the coordinates around X=128. At n=1 all ten
links coincide and the body and tip hide 29 and 24 distinct link coordinates.
The remaining single link dot belongs to link 0.

A timing control holds **only the links** at the previous visit while the tip and body
advance. A seven-column hole opens at n=3–20 in the stage and n=3–17 in the rematch,
in both directions. At n=3 on the left the delayed first cable pixel is 175.
These 66 positive controls show what to check in the client's update and presentation
order. They do not establish that the client actually delays links. Check pose 46
and pose 62 with the same source visit before adjusting atlas origins.

## B210 · Return and stale links

Use the [projectile-first comparison](../native-wire-handoff/scheduled.csv).
The stage hook turns on n=21 with the timer at zero. The rematch hook probes terrain
and turns on n=18. The turn visit reverses velocity without motion. All ten slots
advance seven pixels on the **next** visit, including links waiting at the hand.
Link 1 in the rematch overlaps an earlier slot until release and never wins a dot.

The table uses one left stage cast. Native dots count visible cable coordinates across
all rows. The last three columns are an experiment with the archived C# link X values
and retirements, using the same native tip, body, masks and OBJ order. Holes count blank
columns between tip and body on the lower center row. Ahead measures the distance past
the tip's outer edge to the farthest visible link pixel on that row. Changes count
screen coordinates with a different winning CGRAM index or opacity across all rows.

| n | Tip X | Link 9 X | Native dots | C# holes | C# ahead | Changes |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 174 | 182 | 1 | 0 | 0 | 0 |
| 2 | 167 | 182 | 22 | 0 | 0 | 0 |
| 3 | 160 | 175 | 48 | 0 | 0 | 0 |
| 20 | 41 | 56 | 490 | 0 | 0 | 0 |
| 21 | 41 | 56 | 490 | 0 | 0 | 0 |
| 22 | 48 | 63 | 464 | 0 | 0 | 2 |
| 23 | 55 | 70 | 438 | 6 | 0 | 27 |
| 24 | 62 | 77 | 412 | 13 | 5 | 77 |
| 28 | 90 | 105 | 308 | 26 | 33 | 231 |
| 32 | 118 | 133 | 204 | 26 | 61 | 312 |
| 37 | 153 | 168 | 74 | 6 | 96 | 242 |
| 38 | 160 | 175 | 48 | 0 | 103 | 218 |
| 40 | 174 | 189 | 0 | 0 | 103 | 217 |

The substitution changes 3,883 coordinates across n=22–40. It opens 256 blank columns
summed over n=23–37 and produces overshoot on n=24–40, peaking at 103 pixels.
At n=23 the first blank run is X=162–167 inclusive. At n=24 the tip starts at X=54
and a stale link still reaches X=49. The full native projection has zero overshoot.

## Submission, visibility and retirement

The intervals below cover visits with at least one winning dot for each link. Live means
the final nonzero activation byte after the three scans. Packed means the final submission
consumed by the CX4. Both directions have identical intervals, overlap counts and slot masks.

| Index | WRAM | Stage visible | Last live / packed | Rematch visible | Last live / packed |
| ---: | --- | --- | --- | --- | --- |
| 0 | $1818 | 1–21 | 23 / 23 | 1–18 | 20 / 20 |
| 1 | $1838 | 19–23 | 25 / 25 | none | 20 / 20 |
| 2 | $1858 | 17–25 | 27 / 27 | 17–19 | 21 / 21 |
| 3 | $1878 | 15–27 | 29 / 29 | 15–21 | 23 / 23 |
| 4 | $1898 | 13–29 | 31 / 31 | 13–23 | 25 / 25 |
| 5 | $18B8 | 11–31 | 33 / 33 | 11–25 | 27 / 27 |
| 6 | $18D8 | 9–33 | 35 / 35 | 9–27 | 29 / 29 |
| 7 | $18F8 | 7–35 | 37 / 37 | 7–29 | 31 / 31 |
| 8 | $1918 | 5–37 | 39 / 39 | 5–31 | 33 / 33 |
| 9 | $1938 | 3–39 | 40 / 41 | 3–33 | 34 / 35 |

In the stage, link 9 last wins a dot at n=39. The body hides all 54 of its coordinates
at n=40 and 41. On 41 the link queued its moved position before the post-dispatch
owner test cleared the slot. On 42 the hook does the same and its 122 opaque points
still win. On 43 no horizontal hook is packed. The main slot is occupied again.
Rematch visits 33–37 follow the same sequence. Counting active WRAM records alone
loses the final submissions. Keeping an old link image on screen after its last
winning visit also disagrees with the original.

## Instructions and data

The scheduler visits the main projectile, owner and small objects in that order.
The [hook](../native-code/x2/x2-pool-fa37-10.md) uses D=$1318, owner pointer +$38,
timer +$3C and horizontal velocity +$1A. The [link](../native-code/x2/x2-pool-f653-1f.md)
uses D=$1818+32i, owner +$02, index +$0C and velocity +$1A. Owner D=$0D18 has action
+$02. The shared extension is $7F:CD90 and signal is $7F:CD91. DBR is $06 in the
actor passes. M and X give widths before the instruction. File offsets are hexadecimal
in the headerless revision.

```asm
File    Bus       M  X  Instruction      Meaning
01D7EB  03:D7EB   8  8  DEC $3C          Count down 20 tests after launch
01D7ED  03:D7ED   8  8  BEQ $03:D7FD     Zero reverses before the map probe
01D7F5  03:D7F5   8  8  JSL $08CB5C      Probe 16 pixels ahead in this cast
01D803  03:D803   8  8  STA $7FCD91      Signal 1, reverse velocity and hold position
01EE30  03:EE30   8  8  STA $01          Link phase 6, table word at $03:EDC0
01EE70  03:EE70  16 16  CMP #$0012       Absolute distance to body before this step
01EE75  03:EE75   8  8  BMI $03:EE83     N set retires below 18 in these rooms
01EE7A  03:EE7A   8  8  JSL $00D9E3      Move 7 pixels toward the body
01EE7E  03:EE7E   8  8  JSL $00D859      Queue the moved link
01EDB2  03:EDB2   8  8  JSR $EE83        Owner left action 6, clear after dispatch
01D84F  03:D84F  16 16  CMP #$0022       Test head distance against 34 before motion
01D85A  03:D85A   8  8  STA $7FCD91      Signal 2 when close enough
01D864  03:D864   8  8  JSL $00D859      Queue the head even on completion
01D70E  03:D70E   8  8  JMP $D869        Owner left action 6, release after queueing
00542A  00:D42A   8 16  LDA #$00         X identifies the saved actor address
```

The [four-word link dispatch](../native-code/x2/x2-shared-03ee4f.md) routes phase 6
straight to $03:EE60. Neither $03:EE3D nor $03:EE4F runs here. At n=41 in the stage
the observed order is $03:D85A, $04:A258, $03:EE7E, $03:EDB2. At n=42 it is
$03:D864, $03:D70E, $03:D869. Use the same order six visits earlier in the rematch.

## Renderer and reproduction

The [room fixture](../../../tools/parity/test_x2_bank03_wire_order.py) starts at stage
event 107 or rematch event 19. It supplies the first loader completion, holds the camera
at (6144,0) or (768,1024), and intercepts sound requests. At owner release, the player
stands 58 pixels toward the throw in X and the selection roll is 11. Left casts use
original body locations (208,166) and (192,150) on screen. Right controls move only
the body's X to 48 or 64 before placing the player. The native terrain remains intact.

The resource lists at $2A:B6FC and $2A:BEEC agree. The worker decodes resources $46
and $45, scattering 1,632 and 7,616 bytes. Group $3E resolves through $0D:94EE.
Body poses 10/11 point to $0F:A15E / $0F:A1B3. The tip at $0F:AFF6 uses four components
and each link at $0F:B60E uses two. The [packer](../native-code/x2/x2-service-00d25a.md)
reserves 24 slots. On the first full visit queue 0 places the tip in slots 24–27,
queue 4 places the body in 28–48 and queue 8 places the links in 49–68. A smaller
physical OAM slot wins opaque OBJ overlap with priority rotation off. The real CX4
routine and the projection agree on all 6,412 accepted entries in 164 commands.
The two rows tested are tip Y−1 and tip Y. Outer texture rows can have transparent
pixels. A scanline limit violation among the included actors fails the run.

At [XSharp 79557df3ad](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X2/Controllers/WireSpongeHook.cs#L541-L581), `Reverse` selects `Anchored`, which waits
for an ordinal before switching to `Returning`. The recorded controller inputs predate
the added displacement helper. The guard branch agrees with that source and no weapon
displacement is applied in this control. Check immediate retraction and the
[owner gate](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X2/Controllers/WireSpongeHook.cs#L440-L461) separately from the [presentation path](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X2/WireSpongeShot.cs#L167-L193).
The [atlas](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X2/WireSpongeAtlas.cs#L78-L95) gives the horizontal tip a width of 16
and hotspot X=8, the link a width of 15 and hotspot X=7. The managed substitution
tests X positions only. A Windows presentation capture, the exact reported screenshots,
other scene actors, HUD, BG mixing, palette changes and transfer timing remain open.
This probe covers the guard cast. The pull, overhead cast, X1 and X3 are outside it.

```sh
python -B tools/parity/native_x2_sponge_cable.py
python -B tools/parity/test_x2_sponge_cable.py -v
python -B tools/parity/native_x2_sponge_cable.py --rom --write
```

The first command checks the CSV and text offline. The full test and regeneration use
the private `XSHARP_TEST_ROM_X2`. In the CSV, X values are packed screen coordinates,
−1 indicates absence or an inapplicable control. `mainLive` describes occupancy of $1318.
Link masks use bit i for link i. `underTip` and `underBody` count distinct coordinates with
at least one covered link. `delayedHoles` and the managed fields are projections.
No sprites, images, ROM bytes, movies or states are exported.
