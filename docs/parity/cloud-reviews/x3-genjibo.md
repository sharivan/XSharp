# Blast Hornet · Genjibo and Shurikein

X3 USA, stage 01. [Event $2C](../native-code/x3/x3-actor-2c.md) is the
only map placement at (2720, 1408). [Enemy $4F](../native-code/x3/x3-actor-4f.md)
appears during the beam. Allocating both at room entry would change enemy
slots, the entrance wait and the exit latch.

## Entrance, movement and release

The controller-only route reached the room after the first lift. Times
refer to the producing WRAM pass. The next video buffer shows its output.

| Frame | Observation |
| --- | --- |
| 21593 | Genjibo starts at camera + (160, -32), requests player wait and sets $1F5F bit 0. |
| 21653–21740 | After 60 waits it descends by two pixels per update, brakes in eighths and settles at Y 127. |
| 21802–21803 | Pose 8 marks the end of the aligning sequence. The next pass selects the beam. |
| 21833–21834 | Timer 90 creates $4F in the next enemy slot. Once grounded, X stays in wait and the projected center moves from Y 159 to Y 151. |
| 21895–21981 | Command 08 expands to scale 48 and finishes aligning. The projector ascends independently. |
| 22014–22015 | The projector retires. The projected enemy continues to own the room. |
| 22101 | The 120-update hold ends. X can resume play. The exit remains guarded. |
| 22169–22170 | A shot reaches the temporary receiver during the damage flash. No HP is lost. The stored contact bit still triggers the jump. |
| 22218 | Simultaneous side and floor contact corrects X to 135 and lands without reversing horizontal speed. |
| 22526 | Eight reflections lead into the spin changes and perimeter sweep. |
| 23104–23264 | Below 9 HP, align then tilt before the sequence of eight hops. The angle advances between speed changes. |
| 23404–23644 | The lethal shot starts the 240-visit terminal sequence. Physical clock bit 1 masks BG3. Sound and explosion requests continue on the logic clock. The last pass clears the door bit. |

The ordinary reaction table is $06:E82F. The dash and ordinary buster
columns both debit one point here. $04:CB76 and $04:CF44 clear and set
the high bit of +$27. The next roll checks that byte before testing the
next weapon. The temporary receiver is $01. The damage hop sets +$2F,
disabling the floor lookahead and the charged Triad field check until landing.

## Graphics

Resource $5E is two rows of nine tiles in set 04. The OBJ pitch is sixteen.
The 11 poses include the beam's bottom corners. The projector uses queue
4, priority 2, row 6. The private check compares **130,626** non-transparent
pixel submissions with OAM before another plane can cover them.

Shurikein uses the high BG3 page. It shares command 08's two-plane
projection and line rules with Chop Register. Its list has 48 segments,
28 referenced points and a fixed screen center instead of the X2 pivot.
The planes start at VRAM $0000. The screen origin is the center minus
(48,49). Row entries 1–3 are $7D08, $23E8, $7D08 and the hit row uses
$295E. The renderer submits this surface above world sprites and below
the gameplay HUD. The private check found 102 same-pixel OBJ2 submissions
beneath the lines across the sampled transfers, including the projector.

Build the Release tests and set `XSHARP_TEST_GENJIBO_ENTRY` and
`XSHARP_TEST_GENJIBO_CLEAR` to the two corresponding private normal runs.
Set `XSHARP_TEST_CX4` to the verified local 3,072-byte firmware.
From `tools/parity` run `python3 -B -m unittest test_x3_genjibo_room`.
The independent projection checks all 30 VRAM samples and 574,070 visible
line pixels over 1,749 successive 256×224 images (21896–23644), including
121 hidden buffers. The managed tests check seven complete two-bit surfaces,
the render pass, both colors, player restraint, contacts, movement and the
exit countdown. Selected native contact visits are inputs to the movement
fixture. This does not validate a full player or projectile replay.

## Capture identity

BizHawk 2.11, BSNESv115+, X3 USA, pad from power-on without RAM writes.
The second pair starts with the first route's state at 22200 and diverges
in controller input. Normal speed and paused consecutive frame advances
agree for each pair, including WRAM, VRAM, CGRAM, OAM and APURAM.
The hashes cover the controls, domain digests and full decoded RGBA series
in that order. These overlapping visits are separate experiments.

| Frames | Controls | Domain records | RGBA |
| --- | --- | --- | --- |
| 21451–23100 | `b27bc8cdf3f2c10d08813b33264962539db0d8c09e6eaade6c4930d838306caa` | `3ef5e6f807dc1ef6aab341c977c5c67bfc14cf076a983df0839c810de03466ec` | `19b8b53c0882bf38af1cdef1a169fe1b7cd3d8a908c0591880a8792b3f655860` |
| 22201–24000 | `899868465ff064c539c5b717262679c09d45c9dd279a963d5f60685e030fb8a7` | `68fe20af50580163ad4c6a7d281dc1ae5a49e77552a8dc91e618e400252efb7f` | `072a8f6a0977c2dcce48eaeff983dc70d93b8438666e22fe4d155d2ec5e0d7f2` |
