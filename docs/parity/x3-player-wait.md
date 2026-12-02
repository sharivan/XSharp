# X3 capsule player wait action

`X3PlayerWaitControl` ports ordinary player action1E from the USA X3 revision
SHA1 B226F7EC59283B05C1E276E2F433893F45027CAC. The capsule requests it; the
player advances it through `IPlayerControlSource` on its next controller pass.
No ROM is read by the running engine. Regenerate the code/data receipt with:

```powershell
python tools/parity/extract_x3_player_wait.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
python tools/parity/extract_x3_player_wait.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --check
```

## Reviewed source behavior

- 04:D1CA requests pending action9E;04:8213 consumes that request in the player
  pass. Requesting the action does not clear velocity or move the player.
- 04:9379 initializes the wait. Floor contact selects idle50 and retains speed,
  with no motion. Without floor contact it selects air57 and04:AF67 loads zero
  horizontal/vertical speed and gravity40hex from06:B2CC, also without motion.
- 04:93A4 advances air animation, then either changes to grounded idle without
  movement or calls04:B86C /02:D6F8. The mover subtracts unsigned byte1F from
  horizontal speed and unsigned gravity1E from positive-up native vertical
  speed.02:D78F integrates 24-bit Q8 positions; engine vertical speed is
  positive-down, so its gravity is positive.
- 04:93BD clamps stored vertical speed **after** movement, using the sign of a
  wrapped16-bit comparison. The requested displacement can exceed the retained
  terminal speed on that update.
- 04:93C8 retains grounded speed and does not call the mover. Losing the floor
  resets the action substate but still advances idle on that update. The next
  update initializes air with no motion; falling starts on the following one.
- 04:D1EF requests action00 when releasing an active wait. Its initialization
  at04:82D0 /06:B272 supplies one neutral zero-speed/no-motion player update.
- 04:B90F chooses idle87 if global0060 is nonzero,1F51 is zero and1F50 is two;
  otherwise it uses50.0060 is the active text-task header;1F51 is its mouth
  state and1F50 its visibility notification counter. The pure controller accepts
  this signal explicitly. All11 ordinary capsule message programs reset the
  counter to zero and issue only one visibility notification, so they never
  request selector87. A text-controller regression runs all11 programs through
  completion and verifies this predicate, rather than assuming every dialogue
  should animate the player's mouth.

The capsule owns the serializable wait state during dialogue. Capture cancels
that wait and retains the separate acquisition behavior, including integer-X
centering, preserved fractional X and vertical collision settling. Retirement
cancels ownership; ordinary dialogue release retains its deferred neutral
update. Upper capsule collision is skipped for an active wait, rather than for
the broader input-lock flag. Pausing does not advance the wait controller.

## Evidence and boundaries

`X3PlayerWaitNativeTests` executes the retained initialization, air, ground,
release, motion-initialization and24-bit-mover instructions for2,100 phase,
contact, alternate-idle, velocity and unsigned-deceleration combinations,
including16-bit wrap boundaries. It compares resulting speed, displacement,
substate and selector. Graphics/collider preparation and animation services are
explicit hooks; the test is not a full CPU/PPU emulator or a game replay.
Separate tests exercise the extracted animation durations and700-update JSON
and binary continuations. Headless player/capsule integration tests cover
deferred entry, retained grounded speed, air initialization, pause and release.

The pure animation clock retains source selectors50/57/87 and images. The engine
now selects prepared native images0/1/2/27 directly from that simulation clock,
with independent base/helmet/arms/body/legs cells. Each equipped part retains its
own X1/X2/X3 source; unarmored base graphics follow the player profile, falling
back to X3 for the built-in custom projection. Custom sprite sheets retain their
own presentation. GetPlayerPose never advances the wait clock, including when
rendering is repeated or omitted. The ordinary capsule
bridge leaves alternate idle false, as established by its source text programs;
other dialogue types are outside this adapter's scope. It supplies zero horizontal
deceleration; arbitrary native1F values are covered in the pure/source tests,
not inferred from unrelated engine friction. General map sweeps, collision
response and actor scheduling are still engine services. Consequently these
tests do not prove original-room frame/PPU parity.

The final full engine suite passes5,466 tests with34 existing skips. Twelve
muted world-host runs pass: all8 ordinary sequences, chip refusal, rising and
falling entry on the imported Sponge/X2 fixture, plus a Legs acquisition with
the X3 physics profile selected explicitly. They observe pending, air, grounded,
release and done phases; all retain wait-state continuation, the native theme
loop, prepared asset caches and no runtime ROM dependency. The Sandbox builds
without warnings/errors and its engine binary matches the tested host engine.
[The host receipt](x3-player-wait-host.json) retains case results, actual profiles,
source/binary hashes and the test-count/scope record. This supersedes earlier
capsule receipts only for this wait-controller milestone.

## Native wait artwork and profile composition

`EnemyExtractor --capsule-wait-art` exports20 cells per game from raw DMA
descriptors and original OAM assembly geometry. The X1 table is85:A597 with
five-byte records; X2 uses05:9609 with six-byte records; X3 uses the bank05 table
selected by06:B268. Every referenced tile must be resident. Image2's zero
descriptor retains standing image0's uploads; its manifest explicitly records
that dependency rather than interpreting the following bytes as another list.
The other reviewed images have complete upload lists. Each upload retains its
source/destination, byte count and SHA256; each cell retains its original image,
layer and assembly address. Repeated extraction produces identical PNG/JSON.

The three optional data-only packages contain `CapsuleWaitXn.png/json`.
`X3CapsulePresentation.PrecachePlayer` prepares these resources at level loading;
presentation only selects existing sheet/frame IDs. Distinct carrier colors
preserve palette indices, including duplicated native whites. X3 native indices
1/13 map to the engine's13/1, consistently with the other native armor layers.
Chips use their source family's geometry. Unknown images or missing optional
family sheets retain the player's normal presentation without loading assets
during play. Source image99 belongs to a different dialogue predicate and is not
used by these eleven ordinary capsule message programs.

All625 equipment combinations are checked for each of the four images. Actual
D3D9 precache checks compare all60 indexed cells and103,424 texture pixel
positions against the packaged PNG/metadata, including pivot, crop, color index
and power-of-two transparent padding. These checks establish conversion/cropping
within XSharp; they do not substitute for original-game PPU frame comparison.
See [the presentation host receipt](capsule-wait-art-host.json) for the latest
validation, source/binary hashes and retained captures.

The presentation milestone passes5,476 engine tests (34 existing skips) and79
extractor tests. Four muted world-host cases pass with the X3 physics profile:
mixed armor facing right/left, an accepted pink chip and a missing-part refusal.
All observe images27/0/1/2, wait/release/state continuation, the looping theme
and unchanged prepared caches. The two retained mixed-armor captures show the
blink pose on the imported Sponge fixture, rather than an original X3 room:
[right-facing](../development/images/x3-capsule-wait-mixed-right.png),
[left-facing](../development/images/x3-capsule-wait-mixed-left.png).
The Sandbox builds without warnings/errors and uses the tested engine binary.
The preceding motion-host receipt remains historical evidence for its earlier
source/binary state; the presentation receipt records the current milestone.
Its JSON artifact hashes use canonical LF/UTF-8 text; PNG and binary hashes use
stored bytes. Git may check out JSON with CRLF on Windows, without changing
either the extracted data or the canonical evidence hash.
