# Ice De Voux and the shared X3 event 29 controller

The local X3 USA source matches SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC
and the existing `x3/29-ice-de-voux` entry at `$07:E9EF`. The existing roster
selects Ice in stages 1 and 2 and Iwan elsewhere. Both use the same actions.

- `$07:EA01..EA77`, `$07:EB17..EB50` and `$07:ED38` select a falling start
  from placement bit 7 or wait for horizontal separation below 128. The
  30-update shake flips Y bit 1, then restores the exact hanging position.
- `$07:EB51..EC61` applies the strict speed test before `$02:D7C2`. The first
  landing defers the direction decision until the next dispatch. The split at
  direction 16 in `$04:D308` and `$06:B42C` includes vertical ties at 8 to 1.
  The next floor contact launches the bounce. The support test samples the
  map at Y + 19. Tile 3F selects the 120-count retirement path at `$07:EC62`.
- `$07:EAA8`, `$08:C098..C1D4` and `$06:E356` distinguish the 9 HP shell
  with contact damage 6 from the 10 HP core with damage 2. Both use damage row 02.
  Without original slots the two HP values share one managed actor. Breaking the shell exposes
  the saved core HP. The next shell cannot heal the core.
- `$07:ECAB`, `$07:ED6E`, `$06:C2F5`, `$06:C305`, `$08:C0C0` and
  `$08:C1FF..C26E` drive the 48, 32 and 80 counts, four diagonal pieces
  at offsets of 288, and their 16-count settle after closing to within 10
  horizontal pixels. The incoming pieces use contact damage 2.

`X3IceDeVouxReviewTests.cs` exercises the placement, trigger, shake, fall,
aim boundaries, bounce, spike retirement, shell damage and regeneration,
and returning pieces. The Iwan tests cover the other stage selection and
initial speed overshoot. The previous generic controller held both variants idle.

The terrain sweep still uses the engine collider. Concurrent hits, hanging
decoration and landing debris need further review. No scene replay or visual
parity is claimed.

## Contact order and destruction

- `$07:EA90` checks the 64-pixel retention margin before movement. Within
  that margin the 32-pixel submission test gates contact. Losing the owner
  releases the attached shell without debris. A hit on a live shell runs the
  player pass before the weapon pass at `$08:C149`.
- `$08:C1AC` requests direct selectors 03, 03, 04, 05. The indexed frames
  are 5, 5, 6, 7. At `$08:C1FF` a returning piece still checks contact on
  the update that enters the 16-count settle. No later settle update hits.
- `$07:EACD` defers lethal core damage handling to the next dispatch.
  `$07:EAE2` requests four pieces through `$02:D96D`. Entry `$06:A743`
  selects script 06 (pose 8). Each request consumes an orientation draw
  even if the pool is full. The explosion precedes the row-zero item roll
  at `$06:B473`, independent of the lethal weapon. Rolls 0–190 leave
  nothing, 191–230 give small health, 231–254 small ammo and 255 a life.
- `$07:EC62` checks `$04:D6FB` even at zero. Every 16 logic ticks a
  sound and a small explosion use three random draws. Each axis uses
  offset -4 with mask 0x20. The next dispatch releases without a drop.
- `$07:EDBC` and `$06:C309` describe four hanging effect requests.
  `$07:EE2E` adds 22 to the low Y byte for two impact requests with
  caller-supplied velocity. Both paths are catalogued only.

`X3DeVouxCombatTests.cs` checks both combined variants through all 52 shell
updates, the exposed pose and the first rebuild cycle. It also checks the
slotted receiver, direct fragment poses, final arrival contact, offscreen
release and both sides of all three drop thresholds under pool pressure.
`X3IceDeVouxReviewTests.cs` checks the spike countdown and burst positions.

## Original projectile slots

With original slots enabled, both variants use the same separate receiver.
$07:ECFE requests projectile 13 before the hanging trigger. Initial failure
selects silent removal, while $07:ECCD destroys the exposed core if the
replacement cannot be allocated. $07:ED53 copies the integer position
before each shake but after movement during the fall and rebounds.

$08:C098 sets bit 40 to exclude the shell from shield scans. $08:C149
waits through hanging and shaking before allowing contact and weapon hits.
The 9 HP shell protects the 10 HP core. At zero HP the shell exposes the
core, enters its debris phase and releases the occupied record on the next
dispatch. $08:C12D restarts the full 48-count wait. On spikes the shell has
its own 32-count blink while the body counts down from 120.

$07:ED6E requests the corners in table order. Only available slots are used.
$08:C1FF submits each incoming shard before moving it. The 16-count settle
keeps records occupied even when the 80-count replacement timer expires.
Detached pieces fall without contact damage until outside the draw margin.

The existing indexed frames follow the selectors at $3F:9E9B in original
slot mode. Selector 00 alternates poses 0 and 1 over 52 ticks. Selector 01
holds core pose 2, selector 02 cycles 2, 3, 2, 4 during rebuilding and
selector 03 holds returning pose 5. Focused tests exercise these boundaries,
partial allocation, owner loss and spike retirement. The two-actor pose
composition still needs an original video comparison.
