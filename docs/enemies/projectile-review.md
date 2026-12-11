# Enemy projectile presentation review

The initial functional recipes incorrectly classified several full-body poses as
projectile frames. Disjoint body/shot index lists did not establish their meaning.
The [source register](native/projectile-source.json) retains exact local-ROM byte
spans, SHA256 hashes and revision identities for the shared-graphics discoveries
and Hotareeca selectors; original packets and animation sidecars remain immutable
source references for the other corrections.
The [review ledger](projectile-review.json) records visual findings separately
from original-code validation and integrated corrections. The current snapshot
covers all actors with an explicit firing profile in the recent functional files;
actors which deliberately spawn another enemy remain a different category.

## Rules for ongoing original-code adaptations

1. Identify the native allocation pool, projectile ID and dispatch target. Object
   IDs from common actors, projectiles and cosmetic helpers are not interchangeable.
2. Follow the child's initialization, including assembly/resource overrides,
   palette binding, animation selector, facing and hitbox. A sprite frame table can
   include full-body poses, weapons, debris and effects in any order.
3. Resolve the actual script to frame indices and inspect the selected graphics.
   Checking only dimensions, visible pixels or index overlap is insufficient.
4. Use a dedicated child controller where direction, growth, impacts, lifetime or
   interaction depend on native state. Preserve explicit launch/facing properties
   through the engine's spawn reset.
5. Add a focused emission regression for the reproduced defect and record its
   scope. Static review and an isolated headless test do not establish native
   gameplay, rendering or replay parity.

`EnemyShot.Configure` now rejects missing shot art instead of borrowing an enemy's
idle frame. `EnemyDefinition` no longer creates an idle-based Shot sequence when
the projectile list is empty. This exposes incomplete content rather than
silently rendering an enemy clone; it does not guess another actor's weapon.

## Integrated native projectile corrections

The presentation bridge had a separate indexing defect: the `Original` sequence
repeated each assembly entry six times, while `NativeSpriteAnimation.Frame` is an
assembly index, not an engine animation tick. Native frame 12 could therefore
display assembly frame 2. That sequence now contains exactly one entry per
assembly frame; native scripts remain responsible for durations. Twenty headless
theory cases check every source rectangle/pivot and sequence length in all current
native body definitions. Functional Idle/Move/Attack/Shot sequences retain their
six-tick timing. This catches an error that merely asserting the selected native
index cannot detect; GPU rendering and emulator equivalence remain unverified.

- Morgun: X2 projectile 0E, table `$80:FA37`, word entry `$80:FA53`,
  trampoline `$80:FADE` to `$15:FA1F`; same assembly 34,
  script 5 selects flame-only frames 28..31. The former Shot frame 32 was a body
  pose. Native damage 3, lifetime 90 and final flicker are retained.
- Ray Trap: X1 projectile 1C, dispatch `$80:F793` to `$83:AC6A`. The aim lookup at
  `$86:D226` selects scripts 2..10. Script 11 handles impact. The shot now keeps
  its direction instead of cycling through unrelated ray orientations.
- Tiranos: X2 projectile 1C dispatches to `$03:E216`. Initialization selects
  assembly 75/resource 76 and script 4, whose original frame is 14 (8x8 pixels).
  Shot poses 8/9 were dinosaur body poses. The existing generic firing schedule
  is still pending AI adaptation; only projectile presentation is corrected here.
- Walk Blaster: X3 projectile 12 dispatches to `$3A:F980`, selecting the parent's
  assembly 59, script 6. Its shot frames are 29/30 (16x8 and 14x8), while the former
  26..28 selection contained recoil poses of the entire enemy. The existing
  generic launch/cooldown remains in place pending controller adaptation.
- Dodge Blaster: the unused Shot recipe no longer contains body pose 11; only
  projectile frames 12..14 remain. The native child also retains an explicit
  facing property across spawn. Two focused cases check its own animation and
  two-pixel movement to the left and right after the full spawn lifecycle.
- Victoroid's functional lob now uses original assembly 28, projectile script 1A
  (frame 29, 8x8), selected by `$04:FB56..FB80`, rather than walking poses 16..19.
  Native attack scheduling and melee-hitbox helpers are still pending adaptation.
- Victoroid Customer's functional spread uses the same original assembly's
  horizontal shot script 19, frames 27/28 (14x8 and 16x8), with its alternate
  palette. Body poses 16..19 are no longer emitted as bullets.
- Hamma Hamma: projectile 15 dispatches to `$08:C761`; initialization chooses
  scripts 0B/0C in assembly 66, which select the isolated mace graphics 22/23.
  Full-body attack poses 16/17 are removed from Shot. The current returning
  trajectory is still a functional adapter; native chain/weapon states are pending.
- Blecker: projectile 1B uses `$03:A7A8`, parent assembly 53, script 3. Frames
  14..17 are the 16x16 shot animation; poses 12/13 included the complete turret.
  The focused check advances every configured shot frame to catch body poses
  appearing later in an otherwise correct initial projectile image.
- Ladder Yadder: its original `$87:A9DF..ABA2` control contains ladder motion,
  extension and contact behavior, not a projectile attack. The invented generic
  firing profile and its retracted-body Shot frame 7 have been removed. A focused
  180-tick control check confirms it does not allocate shots; full ladder AI is pending.

- Hotareeca: its `$3D:FC75` allocator creates projectile 30, copies assembly 23,
  and passes the encounter subtype. `$3D:FD71..FDB3` selects script 0B for the
  aimed/homing subtype, which holds frame 22 (8x16). The functional aimed shot
  now uses that frame alone; body pose 21 is removed. The other native subtype
  uses script 0D/frame 24, a separate ballistic projectile, not a subsequent frame
  of the aimed shot. Native homing, encounter scheduling and subtype selection
  are still pending. Fourteen script selectors were checked; reading beyond
  this table would interpret unrelated data as animation offsets.
- Road Attacker: `$81:DC6E` allocates projectile 0A. `$82:8C0D..8C47` uses
  assembly 21/script 0 and clears tile-page offset 18; frame 0 mirrors shared
  tile FE into a 16x8 shot. The common graphics list at `$86:F5E7` transfers
  resource 0A into VRAM words 6800/6C00, mapping its tiles to OBJ indices 128..255.
  Palette selector A0 (`$86:833D`, colors `$85:B7E0`) fills native OBJ palette 0.
  The reusable projectile recipe retains these overrides, independent of the
  car's art. The dedicated child uses damage 1, the C10D six-by-two hitbox,
  muzzle (+/-24,-12), and horizontal speed 4. Parent charge/firing scheduling
  remains approximate; native draw/camera culling is not certified.

- Rideroid G: `$03:9BF6..9C23` allocates projectile 21 at (+/-19,-6).
  `$03:9E33..9E80` clears tile page 18, selects assembly 08/script 4 and native
  OBJ palette 2 (flags 34). The global list `$86:F8B3` loads graphics 0A to
  VRAM 6800, so tile FD is resource tile 125, not a ride-armor tile. Script 4
  alternates aliased frames 12/4 of the same 8x8 bullet. Stage initialization
  at `$00:9F03` loads palette selector 1C with base 20 into OBJ palette 2;
  its colors start at `$85:B220`. The child retains damage 1, CDD4 10x8 hitbox,
  horizontal speed 3 and original animation durations. Two focused checks cover
  both facings, spawn resets, muzzle offsets and eight movement/animation ticks.
  The parent body/firing schedule and native slot/camera limits remain pending.

- The historical RayTrapper mapping was invalid, rather than just a bad shot
  selection. X3 event 10's `$80:FB57` thunk reaches `$07:B440`, saves DP and
  redirects it to fixed record 0D58. The reached states initialize screen/PPU
  globals and alter CGRAM colors (`$07:B49C..B4C4`), restoring saved colors on
  cleanup at `$07:B5DF`. Its duplicated default sprite record is not evidence
  for a new common enemy. The original-event roster no longer registers the
  guessed actor or spawns a Hotareeca copy for this event. Its historical class
  remains for source compatibility, with the invented shooting removed. The
  conversion ledger retains the excluded entry instead of counting it as a port.
- Wind Turbine: `$07:E1A9..E321` never allocates a damaging projectile. Helper 1F
  from `$07:E27E` is visual blade/dust art, not a horizontal weapon. `$07:E2D4`
  applies the original six-pixel upward displacement in a strict 64px-wide column,
  leaving X's velocity unchanged. The generic fan-copy shots have been removed
  in favor of that control. Native placement was fixed at 1138/0390; XSharp keeps
  the authored placement for reuse. Blade helpers, player wind flag, weapon-table
  behavior and destruction map edits are documented as pending.
- Disk Boy 08: `$05:8DDB` allocates enemy-projectile 20, initialized at
  `$05:9004..9058` with inherited assembly 7D and animation selector 0A. That
  script (`$2F:F350`) alternates spinning-disc frames 22/23, each 32x8; the old
  17/18 selection mixed other shield/disc poses. The functional returning shot
  now uses the native emitted art. Native two-tick animation, launch offsets,
  four-pixel speed, return states and hundred-tick lifetime remain pending.
- Head Gunner Customer: `$07:C6A5` allocates projectile 0B with subtype 1;
  `$04:F6A0..F6BC` selects script 08 in inherited assembly 2A. Its four 8x8
  frames are 21/26/27/28. Frame 22 is the detached arm (script 09), not a bullet,
  and has been removed. The original mass-production variant already selects
  script 07's frames 19/20 correctly. Customer launch is originally ballistic;
  the generic aimed trajectory, damage and six-tick animation remain adapters.
- Caterkiller: `$07:A52E` allocates enemy-projectile 05 (`$04:ED8B`), inheriting
  assembly 1F. Script 03 is the charge; at `$04:EE44` the released shot switches
  to flight script 04 (`$3F:9093`): frames 17/19/18/17/20/18. The large charge
  flashes 13..16 are removed from the functional traveling shot. Helper 27 from
  `$07:A571` belongs to a different allocation pool and must not be confused
  with enemy-projectile 27. Native two-tick timing, parent-controlled charge,
  curved/returning motion and subtype coupling remain pending; generic spread
  is retained as a functional adapter.
- Wild Tank: the packet's automatic decoder omitted the indirect state table at
  `$07:D0E7` because its first target is separated from the table by death code.
  Reviewing the five explicit targets reaches `$07:D2C8`, which allocates
  enemy-projectile 0D. `$04:F8F0..F957` selects inherited assembly 29/script 07,
  holding frame 12 (32x32). The former cycle also mixed horizontal/vertical ray
  states (13/14, scripts 08/09) with debris/body material (15). The functional
  shot now holds its valid initial form. Native ballistic flight, transformation,
  orientation, floor interaction, parent coupling and damage remain pending.
  The native left-facing initialization at `$04:F938..F943` complements the
  velocity word without incrementing it; a future trajectory port must preserve
  this one-subpixel asymmetry instead of applying a symmetric C# negation.
  An initialized large projectile can be legitimate; its native role, not size,
  determines whether a frame should be retained.
- Snow Rider/Snow Slider: explicit review of the eight states at `$07:DF81`
  reaches `$07:E10A..E167`. The mounted controller allocates enemy-projectile
  01, subtype 0. `$08:BCB2..BCC8` selects script 01 in assembly 21, holding the
  8x8 ice pellet frame 2. Script 02's growing ice graphics surround the captured
  player after contact, not the flying pellet; frames 3..5 are removed from
  the traveling functional shot. Original capture/freeze, timer and movement
  integration remain pending; the generic horizontal shot is retained.
- The unmounted Snow Rider pilot uses `$07:E123` to allocate the same projectile
  01 with subtype 2. `$08:BCC9..BCE6` chooses script 0C, holding frame 14 (8x8),
  not the equipment/debris poses 15..17. Directional muzzle/velocity tables at
  `$06:D113..D125`, native damage/cadence and mounted-to-pilot entity continuity
  remain pending. Helpers `$08:BE13/BE2D` change position/velocity, not assembly;
  the sprite selection was checked through initialization rather than inferred
  from a small-looking part on the sheet.
- Refleczer's dedicated child was rechecked after the shared native-index fix.
  `$2F:F797..F7E8` charges with script 05 (20/21/22/21/20) and selects script 04
  on activation; that script's flight frame set is 16..19 (8x8), not the old
  charge/debris recipe 20..23. The live controller selects frame 16 at activation.
  Two headless cases cover the actual charge-to-flight transition, damage gating,
  4x4 hitbox, facing and one-pixel movement in both directions. Reflection/culling,
  trail helper allocation and complete native dispatcher timing remain unverified.
- Barite Laser's actual child grows with script 04 (frames 13..15), then selects
  exactly one script 09/0A/0B, holding frame 16/27/28 respectively (all 8x8).
  The unused generic Shot metadata now describes those flight choices instead
  of growth poses 14/15. This is a set of directional forms, not a runtime cycle;
  the dedicated controller chooses its form once. Six headless cases cover all
  three kinds in both facings after growth, checking the actual source rectangle.
- Notor Banger's existing dedicated projectile 02 was rechecked at allocation,
  not through the generic Emit path. Four cases cover near/far and left/right:
  muzzle offsets (-16,-25)/(0,-30)/(16,-25)/(0,-30), native 8.8 vectors
  (-768,768)/(-160,1536)/(768,768)/(160,1536), and four gravity-before-motion
  updates at acceleration 64/256. The actual shot retains script 0B/frame 12
  (8x8), damage 2 and explicit collision integration. These fixed original vectors
  do not use an approximate oblique-aim solver. Terrain/contact ordering and
  full enemy firing cadence are still outside the focused trajectory check.
- Drill Waying: `$07:F05A..F1AC` owns an attached mechanism. `$07:F115` allocates
  enemy-projectile 14 (`$08:C26F`), copies health/contact and installs mutual
  parent references. Subtype 0 initializes script 01 at `$08:C2AB..C2D2`; it is
  an attached drill part, not a traveling weapon. The old generic horizontal
  attack incorrectly emitted cosmetic dust poses 5..7 and is removed. Its generic
  extending contact motion remains until the composite controller is adapted.
  `$07:F184` recursively probes four free projectile slots, temporarily marking
  and then clearing three slots; it does not permanently spawn four entities.
  A focused 180-update case checks removal of the invented bullets, without
  claiming native slot/child/terrain/destruction behavior.

- Helit: `$07:ABEC..AC33` allocates enemy-projectile 08, copying subtype/facing,
  parent byte `$35` and a muzzle ten pixels below the body. `$04:EF27` selects
  assembly 16/script 02 at `$3F:8F5E`, holding missile frame 9 (16x10).
  The previous Shot frames 4..7 belong to the rotor helper's script 01, not the
  missile. A dedicated child now keeps the original one-pixel descent for subtype
  bit 80, turns at player Y (or player Y minus 24 for nonzero parent byte 35),
  and moves laterally at raw 8.8 speed 0260/0240 in the inherited direction.
  The normal subtype selects lateral motion without an initial movement tick.
  Its 120-tick lateral countdown decrements before motion, so expiration does
  not add a final displacement. Eight headless cases cover both speeds/facings,
  deferred descent-to-lateral transition, exact fixed-point movement, lifetime,
  real source-frame geometry, health/contact 3 and 12x12 collision geometry.
  Native body/firing cadence, parent byte-35 evolution, rotor helper, weapon
  damage tables, projectile pool/culling and explosion services remain pending.
  The body remains generic; enabling its Original sheet is needed by the child
  and does not add a converted body to the conversion ledger.

- Crablaster: `$07:B930..B9C2` allocates projectile 09 in two roles. Subtype 0
  initializes script 03 at `$04:F08D`; `$3F:911A..9124` cycles frames 11/12/33
  at two ticks each. The first two 16x16 frames were already valid, but the old
  recipe omitted the third spark. The functional cycle now retains all three;
  its six-tick timing/aimed trajectory still await native control adaptation.
  Subtype 1 selects script 0E (large frames 31/30), keeps a parent reference and
  follows the parent's position. It is a separate role, not another frame to add
  to the flying bullet. A full-cycle headless case checks the real frame pivots
  and geometry. Native angle/velocity tables, timers and parent-linked control
  remain pending. The source span keeps the REP-20 context at `$04:F07A` before
  word loads; decoding that block as an M8 entry produces false instructions.

- Blady: the full reviewed body handler `$07:8580..879E` rolls and opens its own
  blades; it does not throw a returning weapon. `$07:8770` allocates cosmetic
  helper 01 through `$02:D859`, whose pool begins at WRAM 1818 with 20-byte slots.
  Its dispatch table is `$80:F527`, distinct from the enemy-projectile table.
  `$01:F2BB..F318` places ground dust at parent Y+18 and selects script 05,
  frames 8/9, previously mistaken for a boomerang. The body now uses the native
  one-pixel rolling velocity, 480-tick walk timer, falling acceleration, original
  scripts and grounded deployment gate. Its animation raises the origin by ten
  pixels before expanding the contact shape from 26x26 to 42x44; the deployed
  roll accelerates by raw 0020 toward signed 0200. The current damage adapter
  maps the uncharged buster to the native qualifying weapon index; complete
  weapon tables, dust, debris, collision/contact ordering and culling are pending.
  Initialization at `$07:859A` sets health 16, overriding header health 9.
  Five cases cover both directions, actual scripts, gravity, no false shots,
  deferred deployment after a real buster-type notification, origin clearance,
  shape expansion, acceleration and finite walking lifetime. This is a partial
  body conversion, not merely a removed attack or a native-runtime certification.

- Crag Man: `$83:DA2E..DA92` allocates projectile 17 with nonzero subtype 17
  from muzzle (+/-22,-8), not the debris frame 2 previously selected. Initialization
  `$83:A749..A7AA` selects assembly 0A/script 0C/frame 23 (16x16), health/contact 2
  and the native aim helper `$84:A07C..A107`. A reusable device-independent
  `NativeAim32` now reproduces that helper's signed word differences, octant
  selection, comparison boundaries, wrapping arithmetic and `$86:BB5A` lookup.
  The child clamps the resulting code to 04..0C when right-facing or 14..1C when
  left-facing, then doubles the original `$86:EE37` velocity words. Its original
  traveling state has no ballistic gravity or terrain sweep; the former generic
  lob is replaced by constant fixed-point motion. Twenty-one selector cases cover
  compass directions, coincident positions, exact octant-ratio ties and wrapped
  coordinates. Eight actual child cases cover both facings, forward arc limits,
  targets behind the owner, original source frame, subtype/muzzle and eight exact
  movement updates. The body remains generic. Subtype 0's falling/capture linkage,
  breakup debris, native culling, combat tables and full original timing remain
  pending; this shot port does not count as another converted body.

- Ray Trap: `$87:BB09` calls the same integer helper before clearing the low
  direction bit, selecting a shape through `$86:D226` and scaling velocity by
  eight. The previous `Atan2`/rounding adapter chose a different sector at some
  native octant-ratio boundaries, e.g. target offset (3,-8). It now uses
  `NativeAim32` with its own retained original lookup bytes. Five emitted-child
  cases verify exact selected velocities and first motion for offsets on both
  sides of the vertical axis. Existing charge, orientation, impact and shape
  control are preserved; native contact/culling order and full parity remain
  unverified. Clearing the low direction bit intentionally preserves the native
  asymmetry around the vertical direction rather than symmetrically rounding it.

The current focused group passes 226 cases together, including all selected-pose
pixel/palette checks, 24 native frame-table mappings, actual emissions and native
charge/flight/facing/trajectory checks, removed attacks and registry/inventory
coverage of the invalid event mapping. This is a bounded presentation/control
regression group, not original-runtime or full generic-suite certification.
At this milestone, the source register's 20 records and 89 retained byte spans
were also checked against all three pinned local ROMs, including SHA1, address/
offset mapping, decoded Base64 length, SHA256 and byte equality. This verifies
source integrity, independently from the bounded controller checks above.
The rest of the old generic arena suite has not been certified after native AI
adaptations; its earlier universal initial-shot assumptions remain obsolete.

Large or owner-like graphics can also be legitimate (a turtle shell, released
enemy, mace or extended dirt column). Review their original role before removing
or replacing them. Pending ledger entries are not certified correct just because
they are smaller than an enemy.

Run the current focused regression group, including all selected-pose pixel/
palette checks, native frame-table mappings, registry/inventory checks and actual
projectile/controller cases, without a ROM or render/audio devices:

```powershell
pwsh -File tools/Test-EnemyProjectiles.ps1
```

`-NoBuild` reuses an already built test assembly. The source register additionally
retains the explicit Snow Slider/Wild Tank state-table extents and selected code/
animation bytes. Automatic indirect-table recovery can stop before valid states;
an omitted allocation in a recovered graph is not evidence that no attack exists.


### Cannon Driver and Sole Solar primary-role review

The X2 enemy-projectile pointer table at `$80:FA37` is indexed by `id * 2`.
It is not an array of five-byte trampoline records. Cannon Driver 01 uses word
entry `$80:FA39` -> `$80:FA9D` -> `$02:D638`; 02 uses `$80:FA3B` -> `$80:FAA2`
-> `$04:CC36`. Both initialize assembly 0B/selector 05, whose native loop holds
frame 17. The existing atlas already contains it: 16x16 at (57,142), pivot (8,8).
Its 35 frame geometries and unchanged PNG extent were validated directly; only
Shot selection changes from provisional flash/impact 3/4 to flight 17.
The functional primary retains its existing spread/trajectory and contact damage 4.
Common 24 follows heavy allocation; the separate light role has damage 2, different
motion and command 01. Naming that cue does not implement its controller.

Sole Solar primary 07 uses `$80:FA45` -> `$80:FABB` -> `$04:CE11`, selecting from
**data bank 06** table DE82: damage/script pairs 5/09, 3/08, 2/07. Current frame 18
is selector 08's held 24x8 beam and now requests primary allocation cue 5E.
Secondary 08 uses `$80:FA47` -> `$80:FAC0` -> `$02:D81B`, selectors 0F/17 and
command 13; it is not the next frame of the primary. Generic body, trajectory and
damage adapters remain. Revision-pinned spans are in projectile-source.json.


Earth Commander audio review: successful or rejected paired attempts through
$07:9CF1/9D04 return before Common13 is queued at $07:9BD5/9C71. Projectile04
at $04:EC0A inherits assembly09 and selects script03, frames13/14/15/16. The
current one-projectile functional volley and six-update timing are retained,
but its provisional 4/5/6/7 art is replaced by that native flight selection.
The two allocation/order/art cases and mixed-stage DX9 smoke pass; complete body,
native pairing/motion/damage/hitbox and emulator parity are not established.


### Missile foreground receiver

X1 event46 at `87:BC8B` never initializes a visible body or hostile projectile.
Its generic group7C sprite record is not the live foreground missile. `Shot=[]`
is now retained both in the asset metadata and regeneration recipe. Lethal damage
starts six-update strip removal, with two common02/assembly08/subtype05 effect
attempts and two immediate common23 requests per strip. Four RNG words are
consumed even under visual-pool pressure. The prepared common visual is reused;
exact subtype05 art/lifetime remains open. See [controller](native/missile-controller.md)
and its separate validation receipt for source, map, sound, snapshot and complete-host coverage.
