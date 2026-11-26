# Amenhopper source review and live controller

Status: the live actor now runs the source-derived body controller, independent
selector6 projectile, NPC terrain service and subtype1 splash. Generic-idle
is disabled for this reviewed actor. The headless models remain independently reusable. Ground and controlled water-branch comparisons are
recorded below; full engine or natural water-scene parity is not claimed. The pinned X1 USA ROM SHA1 is
449A00631208FBCC8D58209E66D0D488674B7FB1; source addresses/hashes and boundaries
are recorded in amenhopper-source.json.

The original entry82:AAD0 restores resource palette bits, calls a five-state
body dispatch, then runs damage, player contact, culling and drawing. Death
uses84:A4AB (centered common explosion with command23 before allocation), then
84:A37F with immediate1. That immediate selects drop row1; it is not sound1.
The existing X1 common-audio profile and native Enemy Explosion name already
cover23. No audio file or manifest needs another rename for that finding.

The body model ports82:AB0F..AE10:

- Initialize HP/contact2, anchorX, projectile clock60 and colliderCB6A; set selector4.
- Fall with gravity64, then resolve terrain, then clamp upward to-2048. Floor
  bit4 and water tiles0D/0E enter different landing-animation branches.
- Water alignment uses((integerY+7)&FFF0)+waterOffset-7 and preserves the Y
  fraction. The entry splash receives aligned surface Y before waterOffset.
- Surface runs begin at signed1120/256 and change speed by28/256 before every
  move. An unobstructed40-update run travels85.3125 pixels. At the next burst,
  facing follows X only while within128 pixels of the spawn anchor; farther
  away it returns toward the anchor.
- Water side contacts query(-26,-32) or(26,-32). A result below34 starts a jump;
  a solid result reverses facing/velocity. These are conditional native terrain
  inputs, not a general solid-block heuristic supplied by the model.
- Ground landing waits one update before the first jump and120 after later
  landings. At remaining40 it attempts a projectile. Jump setup uses signed320/256,
  upward1057/256 and gravity64. Animation completion shifts Y up six pixels;
  physical flight then returns to the fall initializer after upward becomes
  negative. That initializer resets upward before its next gravity update.
- In surface-running steps, decrement the projectile clock after moving, before
  terrain resolution. Every60 such steps, draw RNG and compare low5 bits<11;
  only then attempt projectile-pool0C. Failure still consumes that random word.
  Splash uses the other native pool0C/sub1. Neither effect is represented as a
  projectile cloned from the parent.

Animation assembly2E/tableAF:B9E4 is extracted through the existing
NativeAnimationExtractor with selectorCount7. The sidecar loads independently
of the art export. The actor's HasNativeAnimation remains false and the idle
inventory is unchanged until its engine bridge and effect handlers are reviewed.
There is no need for an oblique-aim calculation: the source supplies fixed
launch constants. The model has no ROM, renderer, audio device or engine-host
instance and retains only serializable body/animation state.

Fourteen headless cases cover initialization, gravity/integration order and
clamp, initial/subsequent waits, fixed jump launch/six-pixel preparation, both
water-entry codes and scrolling/fractions, drag/travel, RNG threshold and
allocation failure order, water wall threshold/reversal, anchor return and
250 updates of serialized continuation. A ROM-enabled check verifies every
source-span hash and embedded animation byte, plus the retained idle policy.
The combined Amenhopper/Cannon Driver/inventory selection passes121 checks with
both pinned ROM variables enabled. These tests establish source/model rules;
they do not establish live native behavior or terrain/sprite/audio equivalence.

The native Stage Select/forest approach and both effect handlers are now reviewed
below. A natural water-section route remains to be captured, following the
actual corridors and water transitions rather than skipping resource triggers.
Do not jump directly into a scene past its palette/resource triggers. Implement the live terrain/pool/damage/drop/effect adapters before enabling
this actor. Do not extend the observed subtype1 splash silence to other effects.
Use a private emulator configuration with FrameSkip0 and
AutoMinimizeSkipping=false for any visual evidence.

The audio worklist can be regenerated for this actor alone:

```text
python tools/Build-NativeSoundAudit.py --actor X1:Amenhopper
```

The scoped path preserves unrelated manual queue/source evidence, recalculates
its summary and retains the semantic review's explicit runtime boundary. Six
Python audit cases pass, and two scoped real-ROM generations are byte-identical
after newline normalization. The119-entry worklist has57 actors with source
spans and53 queue references. This worklist remains a research inventory, not
a runtime-coverage percentage.


## Native Stage Select and grounded reference

The original USA revision is now reached from a fresh boot through a reviewed
setup in MMX1_StageRoute. At native decision809539, set only introductory
completion byte1F9B from0 to1 once. The original branch then initializes Stage
Select through80BCCF. Menu directions/confirmation are native inputs; snapshots
used to explore cursor moves belong to this same ROM. Native gameplay readiness
requires D1/D2/D3=2/4/4, player routine2 and positive health, followed by150 more
native updates. The stage2 forest screenshots were inspected after this normal
loader path. No menu cursor, stage, player XY, camera or palette byte is written.
This controlled progression setup is not an unmodified intro playthrough.

The user's X1 movies target USA Rev1 C652... (512-byte copier header); the pinned
extractor ROM is USA449A.... Body/drop/explosion source spans differ even where
animation data matches. No movie/savestate was reused across revisions.

From stage2 checkpoint0, ordinary Right/B inputs reach the first Amenhopper.
Stop when it first executes, hold only the reviewed player invulnerability
counterC13 at60 (restored afterward), and capture1,800 body updates. The model
matches mode/step, positions, signed velocities, gravity/drag, waits/drop clock,
anchor/jump/airborne fields and all animation fields at every update. It also
checks349 terrain query origins/velocities,9 random return words and6 successful
child allocations. These terrain responses and allocator/RNG outcomes remain
external inputs; complete engine or global RNG parity is not implied. The
first500 data rows are unchanged from a minimal-observer run, despite the extra
callbacks. All16 actor tests pass, as do122 selected actor/inventory checks.

This run records254 entries for the six children allocated in1428, confirming
native type0C dispatch828D97. Each initializes into waiting state6 on this ground
context and eventually queues common explosion23; six cues were observed. This
is not a harmless bubble effect: the handler initializes1HP/contact damage1 and
has its own destruction path. DropClock/projectile terminology replaces the
provisional bubble label. A separate water-entry0C/sub1 uses pool1928; its subsequent independent
review is recorded below. Ground references do not cover the water states.

The historical disassembly guide's collider constantCB6D was also corrected:
the actual449A... initializer containsCB6A at82AB2D. Its descriptor is
02 FE 0D 08 00 at86CB6A. The fixture now pins those five bytes and the initializer
operand explicitly; merely hashing an unrelated span would not establish this
semantic relationship. All further adaptations use fresh pinned-ROM decoding.

Final grounded milestone validation:122 selected checks pass. With both pinned
X1/X2 ROM variables enabled, the full suite has2,640 passes, zero skips and the
exact same25 failure names as the preceding full baseline. The previously
skipped source checks now run and pass; no new failure name was introduced.


## Independent projectile controls and native ground fuses

The pool1428/type0C object at828D97 has its own initializer, movement, health,
contact damage, receivers and removal. Its seventh animation selector6 is now
extracted alongside body selectors0..5. It uses the actual projectile frames,
not a generic shot animation made from the parent's body. The live actor and
projectile remain disabled while their adapters are completed.

Initializer8DCD temporarily selects graphics identity20 for the common setup,
then restores type0C, assigns HP/contact1, selector6, colliderC129 and gravity64,
stores integer anchorY, and draws one random word. Table86C13D selects24,48,80,
128. Initial terrain contact enters routine6, clears that contact and leaves
the selected byte as a stationary fuse. Only initialization can enter that
waiting routine: later airborne terrain contacts explode immediately.

Air routine2 subtracts gravity before movement and resolves terrain, then caps
upward at-1024. It does not animate. Water0D/0E switches to routine4/gravity32;
subsequent water updates move, animate, resolve terrain, cap at-512 and check
depth. Depth helper8E64 runs in M8 and compares the low byte of integerY-anchorY,
including wrap. The receiver order is terrain/depth/fuse, player, weapon/drop,
then draw. Damage supplies its own drop-row result; expiry/player/terrain do
not request that drop. Leaving the native draw window removes silently.
Explosion helper84A4AB requests23 before allocating its common visual effect.

The read-only ProjectileCapture observer wraps the existing grounded reference.
Its six lifecycles have254 native control inputs,248 alive outputs, six cleanup
outputs, six initializer random words, six terrain input/returns,744 ordered
receiver returns and six23 cues. The model matches each input/output and each
receiver call/short-circuit, including fuse length, fractional origin, velocity,
anchor, animation and removal. All1,800 parent body rows remain identical after
adding these callbacks. Each child first executes one update after allocation;
that delay is part of the future engine bridge.

Twelve projectile unit cases additionally cover all four fuse choices, air to
water transition, gravity/animation order, depth termination and eight-bit wrap,
terrain/player/weapon short-circuits, drop ordering, silent culling and serialized
water continuation. All29 actor checks pass with the pinned ROM enabled. The
native fixture covers ground fuses, not airborne/water/weapon/culling behavior;
those remaining branches must not be advertised as runtime-verified. The stage
reference still supplies original terrain and receiver context, not XSharp
world physics or a complete paired run.

The final selected actor/inventory set passes135 checks, including the new
source-table/initializer assertions. No additional full-suite run was needed
for this isolated model milestone; the preceding full baseline remains the
recorded2,640 passes/zero skips/25 unchanged failure names.


## Controlled native water branches and the independent splash

MMX1_Amenhopper_WaterProbe wraps the existing native Stage Select/forest
approach. It logs and supplies terrain-service results only for this parent
and its own projectiles: preserve moved XY/airborne, supply water0D/0E, and
inject two side contacts. Run query20 supplies side-probe34 (reverse); query60
supplies33 (water jump). Each original value is retained beside its supplied
value. Child queries initially supply air, then water; the child/player
receiver result is explicitly supplied clear and logged so the later flight
can be observed. No RNG, stage, player XY, camera, palette/resource or body
controller fields are changed. Player invulnerability is the same documented
counter used by the grounded approach.

The original body and model agree at every one of1,800 updates, including
1,250 terrain queries,20 random returns, both side probes, five projectile
allocations and two splash allocations. This exercises surface preparation,
left/right deceleration, reversal, jumping, fall and water re-entry. The five
independent projectiles match237 control inputs/terrain queries,232 alive
outputs, five initial random draws,696 ordered receiver returns, five depth
removals and five common-explosion23 cues. Original-runtime weapon/drop and
silent draw-culling contexts are still pending. These are deliberately
controlled branch fixtures, not an unmodified natural water-stage replay.

The actual small-pool0C table entry is80F3E7 ->80F493 ->81F11D, rather than the
historical disassembly guide's shifted81F11A. Amenhopper sets subtype1. This
path uses animation assembly1A/selector1, initializes and advances the first
frame in the same update, copies waterOffset1F2D into draw offset19, and never
moves the world origin. Its last animation marker clears that offset and
removes before drawing. A failed draw removes without clearing the offset.
There is no HP, receiver, RNG or source queue call on this subtype1 path.
The shared handler's moving subtype2+ effects are outside this model.

Both native splashes match all84 inputs:42 updates each,41 drawing requests
then an end-marker removal. Their source queue observer records zero calls.
The extracted animation sidecar belongs to this effect, rather than borrowing
the parent's art/animation or treating it as a projectile. Six tests cover
these fixtures, same-update animation, scrolling offset, failed drawing,
termination and save-state continuation. Retained source pool bytes matter:
these captures reuse a small slot whose Y fraction is152; the native allocator
writes integer coordinates only. The independent model accepts the actual
origin. A strict native-slot bridge must account for retained bytes rather
than assume all freshly allocated bytes are zero.

The collider descriptor prose is corrected to02 FE 0D 08 00 at86CB6A. Its
previous hash already matched these bytes, but its text incorrectly said
F0 F0 13 05 00. Source tests now assert the pointer and actual bytes, as well
as the exact small-pool trampoline and every splash animation byte. Capture
hashes are checked without needing a ROM.

All38 Amenhopper checks pass with the pinned X1 ROM. The combined
Amenhopper/Cannon Driver/inventory set passes144 checks with both pinned ROM
variables enabled. This milestone does not change live controller activation,
engine terrain, global RNG, sprite compositing or audio-device playback. The
recorded full-suite baseline remains2,640 passes/zero skips/25 unchanged
failure names from before the isolated projectile/splash additions.


## Passive terrain probes and the engine splash bridge

The passive TerrainCapture observer records349 complete service inputs/results
and2,057 native tile queries in the same grounded interval. All1,800 body rows
and every grounded projectile input/output remain byte-identical to the prior
reference. The original DBR is86; the complete collider descriptor is
02 FE 0D 08 00 FF FC 11 0A 0C. Query records retain previous integer origin,
flags, airborne state, collision descriptor, scroll and native player-context1F1C (zero for this enemy).
This native data is retained for the upcoming body terrain adapter. Observed
codes are00/3B; this capture alone establishes nothing about other tile shapes.

The independent AmenhopperSplash effect is now available to the engine. Its
own assembly1A atlas has16 original frames and no missing tiles. Graphics18
uses descriptor86F76F, compressed source9EBA63 (707 bytes), and1,024 decoded
bytes; every byte matches native VRAMFC00..FFFF from the stage2 state. Palette
85B7C0 matches all32 bytes of native OBJ palette2 at CGRAM0140. The ROM-enabled
composition check rebuilds the atlas from original parts and these sources and
compares every pixel with the embedded PNG, including transparency and pivots.
An exploratory preview used the wrong game's graphics-size offset and a guessed
palette; it was rejected. X1 uses descriptor+0 for size, unlike X2/X3's+5.

The effect is explicitly precached through Amenhopper; gameplay opens no ROM or
asset file. It advances initialization once, participates in the same-update
late-spawn phase and avoids an extra OnThink tick in its initialization frame.
Its signed8-bit offset affects Animation.Offset only. A failed initial draw is
removed after PostSpawn marks the entity alive: an early Kill alone would be
ignored by Entity's existing lifetime contract. This path is covered by the
real engine smoke.

Optional X1 compatibility reserves the31 original32-byte slots in1928..1D08,
retains recycled coordinate fractions, and records offset19 before releasing.
Default content has fresh unrestricted effects. An X1 effect used in an X2
stage does not reserve an overlapping X1 WRAM pool, even when the host enables
X2's original slot policy. The parent remains generic-idle and does not yet
emit automatically; this bridge introduces no generic projectile or AI.

The selected core/art/actor/inventory suite passes286 checks with the pinned
ROMs enabled, including39 Amenhopper checks. The smoke build reports zero
warnings/errors. Three real DX9 component runs pass: X1 stage2/default,
X1 stage2/original slots, and X2 stage0/original slots with fresh X1 effects.
They cover own-source art, first animation tick, signed offset, silence,
42-update termination, allocation failure/full31-slot pool, cleanup/reuse,
unchanged audio cache and save-state/RNG continuation. Component screenshots
were inspected. This is not full native/engine compositing or natural-water
stage parity, and it does not activate the remaining body/projectile bridges.

The narrow resource snapshot is reproducible with MMX1_Amenhopper_Resources.lua
and the approach's first.State. Its1,024 VRAM bytes and32 CGRAM bytes were
rechecked against the initial passive snapshot, without changing emulated state.


## Native NPC terrain resolution

X1EnemyTerrain adapts8491BE..9957 for enemy context1F1C=0. It owns no engine,
ROM, renderer or audio device. Callers supply the moved origin, previous integer
origin, upward speed, airborne state, facing, descriptor and tile lookup. All64
masked terrain classes are represented, retaining raw tile codes and fractional
coordinates. The source's player-specific damage/armor/movement side effects
remain with the player controller.

The service reproduces horizontal, head and floor probe order; full solids;
one-way half/quarter slopes; grounded floor padding4 versus airborne padding0;
water/empty aliases; fractional float correction; conveyor drift/rechecks; and
recursive step-up handling. Source width and direct-page details matter:

- SEP20 preserves Z from the preceding16-bit integer-X subtraction. A256-pixel
  displacement still probes sides even though its low byte is zero; fractional
  motion with unchanged integer X does not. Direction later uses the low-byte
  sign, independently of stored speed.
- M16 BIT17 reads bit14, therefore raw terrain byte18 bit6 controls slope drift.
  Treating this as scratch17 bit6 would select the wrong conveyor behavior.
- Terrain11 writes63 to scratch1E with D=0, not to actor1E,X. The floor path
  sets actor airborne8 and adds32/256 to Y; actor gravity is unchanged.
- Native integer pushouts preserve the source coordinate fractions. Floor
  formulas retain the original carry-dependent one-pixel adjustments.

The passive fixture's349 complete queries and all2,057 probe coordinates,
phases and raw codes match the C# service. The body fixture now additionally
runs all1,800 updates with C# terrain corrections: it supplies the original
lookup codes, RNG and allocator outcomes, but no recorded corrected origin is
used as the resolver result. Every body and animation field still matches.

The controlled TerrainProbe begins from the same native forest state, then
reaches upward, downward and apex states by ordinary empty inputs. It replaces
only the first lookup return of a selected phase; later lookups remain native,
including conveyor and recursive step-up queries. Seven phase/context groups
cover all256 raw tile values each:1,792 cases and9,190 probes, with matching
positions, fractions, contact, below/side codes, airborne and gravity. The apex
has upward33 before integration and airborne0, so it also exercises grounded
floor padding. The earlier1,280 cases/6,338 probes remain identical after adding
the512 apex cases. These are controlled service branches, not a natural route
through every terrain shape. Invalid custom step-up chains have a1,024-level
recursion guard; valid source fixtures never approach it.

A real DX9 smoke loads the imported X1 stage2 without a ROM or MegaEDX runtime
and samples all2,057 native points in its foreground collision map. The adapter
must add the engine's existing WORLD_OFFSET=(0,-1) when translating native
sample coordinates to layout coordinates. Without that translation, boundary
samples such as(407,671) select the next row; with it, every native raw code
matches. The global engine convention is preserved. This is map/physics
integration evidence, not whole-scene render or camera parity.

All293 selected core/art/actor/terrain/inventory checks pass with pinned X1/X2
ROM variables enabled; this includes42 Amenhopper and four terrain cases. The
smoke build has zero warnings/errors. The parent remains generic-idle pending
its remaining live receivers, drops, pool ownership and controller wiring.

Fresh receiver decoding also identifies the next issue to verify: selector3
at86EF37 resolves to86EFD7, whose normal/semi/full buster bytes are1/2/4.
The lethal receiver path returnsFF, and projectile828DB0 passes that byte
directly to84A37F, whereas the body explicitly passes1. The upcoming drop
adapter must preserve the source widths/indexing and check the actual native
kill path rather than assume the projectile uses the body's drop row. This
observation changes no live damage, drop or buster-profile behavior yet.


The body query's previous origin now retains the actor-entry position before
water alignment, matching the native22/24 lifecycle. Using the position after
snapping would erase a rising/falling water offset's vertical direction and
could select floor instead of head probes. Two source-derived unit cases cover
increasing/decreasing offsets; the captured full body fixtures remain unchanged.
A natural scrolling-water reference remains pending.


## Real buster receivers, source cue order and the FF drop alias

The controlled DamageProbe uses real normal busters created by Y input. It
supplies only carry at849B68 for a target/normal-buster pair after the weapon
has entered flying mode2 with a nonzero collider. Original carry0 is recorded,
so this is an intentional overlap-service branch, not a natural hit trajectory.
Player C13 invulnerability is held/restored as in the approach; no target HP,
weapon damage, RNG, drop row, coordinates, camera, resources or stage is patched.

Three native normal hits verify HP2->1->0 on the body and HP1->0 on its independent
projectile. Nonlethal body damage queues11 and returns1 (HP high marker81);
lethal damage returnsFF (marker80). The body then queues23 before explicitly
passing1 to84A37F. The projectile instead passesFF before queuing23. Its actual
pickup dispatch reaches object01/sub0, the big weapon-ammo pickup.

The drop helper's ASL/DEC/X operations run in M8. Body argument1 starts X=07 and
reads weights158,32,32,16,16,2,0,0 at86BBA7. Projectile argumentFF starts X=F7;
the first increment reads86BC97, outside the ordinary drop rows. Its bytes are
62,6,98,31,219,5,117,31. Their sum is569, so normalizing them would change the
original behavior. Native random244 subtracts62,6,98,31, leaving182,176,78,47,
then borrows on219 and selects choice4. The source seed advances once; visits
to A388 after that first return are subtraction-loop residuals, not new RNG calls.
Body random27 selects the empty dispatch, still consuming its random draw.

AmenhopperDrops models the actual arguments1/FF without loading a ROM or audio.
Exhausting all256 random bytes gives body outcome counts158/32/32/16/16/2 and
projectile counts62/6/98/31/59/0 in none/small-health/big-health/small-ammo/big-ammo/
life order. Health uses internal object02 (sub2 small, sub0 big); weapon ammo
uses object01 (sub1 small, sub0 big). These internal pool IDs are not the level
event IDs. The source bytes and both full subtraction outcomes are checked.

The fixture records36 ordered events, including cue order, raw receiver values,
three initialized buster contacts, two RNG returns, both start indices, the FF
residuals, native pickup type/subtype, successful allocation at1628 and both removals. Three focused cases
pass. The live body/projectile are still disabled while their factory and
receiver wiring is completed. This fixture does not certify naturally
intersecting shots, impact-effect positioning, palettes, complete hitstop/global
clock timing or whole-stage fidelity. Existing shared11/23 audio names and
profiles cover the observed cues; no duplicate sound or manifest is introduced.

The final selection passes296 core/art/actor/terrain/inventory checks with the
pinned X1/X2 ROMs enabled, including45 Amenhopper and four terrain cases. The
shared receiver's11/3C queue sites are retained in the sound worklist;11/23
are observed by this normal-buster fixture, while3C belongs to its separate
Ride Armor punch branch. No additional full-suite equivalence is claimed.

## Live integration

The body now derives from OriginalAnimatedEnemy. Its native model owns movement
and animation; implicit engine gravity is disabled. The terrain adapter uses the
imported foreground map and WORLD_OFFSET. Parent HP/contact are2/2; projectile
HP/contact are1/1. The projectile displays its selector6 frames9..20, never a
body animation. It owns gravity, water entry, distance/fuse, player overlap,
weapon receiver, draw-window removal and optional X1 hostile-pool slots.

Body damage uses source selector3 (ordinary buster1/2/4, dash shot2). The body
queues explosion23 before drop row1; a destroyed projectile consumes itsFF drop
row before explosion23. Body, projectile, splash and all possible pickups are
prepared during level precache. The engine common explosion service remains the
visual adapter; exact native explosion graphics are deferred calibration.

The current integration selection passes194 tests with pinned X1/X2 sources.
Detailed source capture sections above record historical milestones; references
to idle or pending adapters in those sections describe the earlier state.
Full original-game scheduling, natural scrolling-water scenes, complete native
pool limits and all special-weapon side effects are not certified by this work.

Final DX9 `--amenhopper-body --original-object-slots` passes the source state
transitions, parent-created selector6 projectile, HP2/1, ordinary buster damage,
body destruction/drop, a real engine buster hit on the independent projectile,
prepared-sound cache stability and save/RNG continuation. The default-slot smoke
also passed the body/projectile/movement/damage/cache/save path. Both use the
ROM-free imported X1 stage2; this is functional integration, not paired stage
playback or a fine-tuned fidelity certification.
