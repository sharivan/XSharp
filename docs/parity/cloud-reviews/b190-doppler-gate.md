# B190–193 · Doppler III dispenser, panel latch and the two Doctor events

ENG-20261229-14, R42–46, X3 USA. For an early passage, check the state
of `$1F5F` bit zero when the panel is touched. For an empty room, check
whether `$7E:FB1A` was already occupied before the panel cleared enemies.
These are independent controls.

## Hub exit

The eight rematch completions accumulate in `$1FDA`. The pad-room
dispenser, type 3 `$65/00`, is event 19 at (800,1240). The checkpoint 1
initial scan places it in `$0D18` linked to `$7E:FA61` beside a pad in
`$1518`. `$39:A2A8` initializes the machine and moves it to (880,1151).
At `$39:A2D0` it reads the mask once. `$39:A2D9` clears bit zero of
`$1F5F` only on `$FF`. `$39:A2E0` sets that bit on every other value.
`$01:E0AE–E0B3` tests the bit before player conditions and overlap.

The isolated CPU control runs all 256 masks with old flags 0,1,`$FE`,`$FF`
and complements the mask before the panel test. The old seven high bits
survive. Only the sampled completion value matters to that test.

The full contact control supplies a player at (1262,1114) with box
`$B404`. The panel at (1272,1111), event 29 with `$07/07`, uses
`$D597`. A separate camera step to X 992 admits it through `$00:DE3A`.

| Checkpoint | Mask at initialization | Mask at contact | Result |
| --- | --- | --- | --- |
| 1 | `$7F` | `$7F` or `$FF` | Returns before `$01:E0E8`, panel stays `$0201`. |
| 1 | `$FF` | `$FF` or `$7F` | Reaches overlap and posts `$98`. Panel becomes `$04FF`. |
| 2 | No machine in the initial scan | `$7F` | Supplied bit zero clear admits contact, even with bit seven set. |

In a separate checkpoint 1 test a controlled column 2 shot reaches
`$04:CB74 → $39:A3D4`, consumes the two-count reserve and starts the
map patch at `$39:A539`. After 40 countdown visits and a retirement
visit through `$02:D928`, the machine slot is empty. The life item in
`$1548` shifts the panel to `$1578`. `$1F5F=$81` still denies entry
with `$1FDA=$7F`. This is a persistent latch, even after its owner leaves.

## Final panel

Start independently with the stage 12 foreground and compact event
buffer. Give the panel a standing player at (2538,1084) and camera
(2304,1024). Admit the first two events by moving columns, then run
`$00:D957` and `$00:DE3A` in order with standard camera parameters,
empty queues, no strip transfers, `$1F38=0` and `$1FB2=1`.
The indices are scene visits from this seed. Both mask values `$7F`
and `$FF` give the same measured 255-visit trajectory when bit zero is
clear. Supplying bit zero set denies the panel under both masks.

| Visit | Observation with bit zero clear |
| ---: | --- |
| 0 | Event 53, `$48/01` at (2512,1088), linked to `$7E:FB0B`, takes the staging path at `$13:D59F`. It saves 96 bytes from `$03A0` in `$7F:C9E0`, clears the source and sets bit seven at `$13:D5D1`. |
| 1 | Event 54, `$07/87` at (2552,1079), enters `$01:E0F1`. The enemy clear at `$04:D394` removes the staging actor. Both its compact marker and the panel marker `$7E:FB10` remain occupied. |
| 53 | The panel requests camera X 2560 and sets player VX +116/256 pixel per update. |
| 106 | X 2431→2433 crosses the column for event 56, `$48/00` at (2688,1152). The CPU allocates `$0D18` linked to `$7E:FB1A`. The slot stays active in mode zero through visit 252 under the enemy gate. |
| 170–171 | The camera reaches 2560 and the next panel update observes equality. Closing starts with pending player request `$9E`. |
| 253 | The panel retires and the body reaches `$13:D612`. It sets bit seven, leaves secondary 2 and publishes row 30 in `$1F57`. |
| 254 | `$0040=0` permits `$13:D634` to set (2768,1192), box `$EA6F`, owner `$1F1F=$0D18`, save the 32-byte range at `$0480`, clear it and begin secondary 4. `$1F57` becomes zero. A busy `$0040` holds secondary 2 with no owner. |

## Early allocation control

Admit the body once more in the fixture **before** panel contact, by
supplying an extra camera step to 2432 before restoring the approach
camera. Both `$48` actors run on visit 0. The panel clears both slots on
visit 1 and leaves their event markers occupied. On visit 106 the
usual column crossing cannot allocate the body again. At 254 the panel
is gone, the enemy pool is empty, the second range remains untouched
and `$1F1F=0`. This forced order demonstrates how consuming a marker
too early can leave an empty room. It does not show that normal camera
constraints permit that movement or that the host followed this path.

The register, slot and marker values above are CPU observations.
The palette ranges are checked with synthetic sentinel words. No media,
interrupt timing, elapsed video frames or player route is inferred.
See the [dispenser](../native-code/x3/x3-actor-65.md),
[panels](../native-code/x3/x3-boss-door.md) and
[Doctor](../native-code/x3/x3-actor-48.md) instruction listings.

With the private image in `XSHARP_TEST_ROM_X3`, run from `tools/parity`.

```sh
python -B -m unittest -v test_x3_doppler_gate test_x3_doppler_doctor
```
