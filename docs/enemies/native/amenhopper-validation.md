# Amenhopper source review and headless body model

Status: the live actor still uses generic-idle. This milestone adds a reviewed
headless state machine and six native animation selectors. No original-runtime
or engine parity is claimed. The pinned X1 USA ROM SHA1 is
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
NativeAnimationExtractor with selectorCount6. The sidecar loads independently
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

Next: reach native stage2 through Stage Select, then follow its actual route and
water transitions; capture the original body, both effect pools and sound queues.
Do not jump directly into a scene past its palette/resource triggers. Review
small-pool0C/sub1 and projectile-pool0C before claiming their complete behavior
or silence, then implement the live terrain/pool/damage/drop/effect adapters.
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
provisional bubble label. A separate water-entry0C/sub1 uses pool1928 and still
requires independent review. Ground references do not cover the water states.

The historical disassembly guide's collider constantCB6D was also corrected:
the actual449A... initializer containsCB6A at82AB2D. Its descriptor is
F0 F0 13 05 00 at86CB6A. The fixture now pins those five bytes and the initializer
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
