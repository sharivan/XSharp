# Blast Hornet · Outdoor aircraft and cargo

X3 USA, stage 01, [placement 76](../native-code/x3/x3-actor-carry-arm.md)
at (5008, 1408). This encounter uses the stage map, two sprite priorities
and three independent slot pools.

## Hull, deck and motion

Load request $6C at $07:B0E4 supplies 12 BG1 rows from graphic $67.
The stage character set is $27. The 70 used tiles include blank tile
zero and solid index 8. The descriptor keeps the priority, flips and CGRAM
row in every cell. A single low cell at (3, 5) precedes OBJ2. High cells
cover OBJ2 and lie behind OBJ3. The first scanline reads the local scroll
word plus one. Lowering the screen decrements that word for 96 updates.
This replaces the top of the map in the foreground passes. It does not
depend on whether X is riding a vehicle.

| Slot on this route | Assembly and pose | Priority | Palette | Queue |
| --- | --- | --- | --- | --- |
| $E98 | $2C / 0 deck | 2 | 6 | 8 |
| $1858 | $2C / 1 telescoping link | 2 | 6 | $0C then 6 |
| $1318 | $2C / 2 cargo | 3 | 6 | 4 |
| $F18 | $14 / 8–11 transport | 3 | 5 | 4 |
| $F58 | $14 / 22–24 claw | 3 | 5 | 4 |
| $1838 | $14 / 0–7 rotor | 3 | 5 | 4 |

Graphic $2B uses four rows of 15, 15, 4 and 4 tiles. Graphic $07 uses
two full rows. The [rotor](../native-code/x3/x3-pool-f527-04.md) changes
pose every three updates. In the shared queue the cargo is submitted
first, then the transport, claw and rotor. Lower OAM entries take precedence.
The link uses a different queue from the deck. On entry the two slots
retain Y fractions $90 and $80 respectively. This changes the integer
position and the number of updates before control returns to X.

## Delivery and destruction

[Enemy $0A](../native-code/x3/x3-actor-0a.md) and its claw are independent
of [projectile $0C](../native-code/x3/x3-pool-f8d8-0c.md). The projectile
keeps its own fractional position while the claw copies integer coordinates.
The projectile pass reads the previous claw signal. On this route the head
opens at 27591 and the surviving cargo sees release at 27592. The head
rises 16 pixels, then reverses its stored velocity and leaves the screen.

$04:F841 reaches both contact scans at $04:F866 while attached. $04:F7F7
clears the resistance selector at +28. Contact damage at +26 stays at 2.
The block has 18 HP and a centered 48×48 receiver. The head uses receiver
02 and the claw and cargo use receiver 00. Six ordinary shots destroy the
block during the hold, leaving both other actors at 18 HP. The block requests
three fragments each of poses 3 and 4. The bay can be reused independently
of the departing ship. Cancellation restores the player and vehicle layers.

## Repeatable checks

Run `dotnet test XSharp.Tests -c Release --filter 'FullyQualifiedName~CarryArm|FullyQualifiedName~MetaCapsule'`.
The tests exercise the resource readers, both BG1 passes, retained fractions,
both bays, pool pressure, damage, retained claw, lift and departure, layer
restoration with a mounted vehicle and cancellation. Set
`XSHARP_TEST_HORNET_CARGO` and `XSHARP_TEST_HORNET_SHOTS` to the two
private capture folders and run `python3 -B -m unittest tools.parity.test_x3_hornet_cargo`.
The resource reconstruction checks every submitted part in 533 consecutive
images (27135–27667). It checks 1,734,564 deck/link, 534,872 cargo and
171,652 transport/claw/rotor pixels. Ten independent full-color comparisons
sample 163,061 nontransparent hull positions including 4,914 sprite pixels
above the ship and 2,852 covered by it.

BizHawk 2.11 BSNESv115+, 256×224. The source path starts at power-on,
uses controller input only and enters on foot. The second path changes the
input from the state at 27450. Each normal-speed run and paused frame-advance
control matched on every image and every WRAM, VRAM, CGRAM, OAM and APURAM
digest. Ranges overlap. The checks cover selected actors and the BG1 page.
They do not certify the Windows renderer, a mounted original-game playthrough
or whole-movie parity.

| Frames | Controls | Domain records | RGBA |
| --- | --- | --- | --- |
| 26951–28050 | `f0ca2b3ed909373dd55fdda5b45c1fd868ef8595f6a91eb153b4b3a239e28d1b` | `48adff0af9822161b4e1af889b8dfe7296b35b8bb8162821a7188e4da787285f` | `26e37e41181efee07c680bb7e539e3fbe7f6b7a702c82d1dacb3bc828fdc64cc` |
| 27451–27750 | `e22409a0a804323444d62b850b0de65b60a166d5f4199d5d7b4e832b1710e14d` | `46cf9072bdb08461e0f85d6ea8c39b10769b094b2b41145de08c6ce720221067` | `442782e317ff444f43a794c621a539dae4babd16e093acb03d295430a1a756bf` |
