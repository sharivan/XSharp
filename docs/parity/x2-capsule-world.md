# X2 ordinary capsule body and acquisition

The device-free `X2ArmorCapsuleWorldControl` and
`X2ArmorCapsuleAcquisitionControl` port USA29:9300..97E6 for stages1/6/7/8.
The [source receipt](x2-capsule-world-source.json) retains the pinned ROM hash,
raw code/table spans, body animation entries, source positions, camera targets,
compound contact rectangles and complete word-input exit demonstrations.

These components are the X2 backend for the single configurable `func_capsule`
entity, not a second game-specific capsule entity. The ordinary scene adapter is now connected and exported in stages1/6/7/8.
It uses its own X2 player wait, acquisition, child effects and dialogue; it does
not substitute X1/X3 world scene programs. Shoryuken's stage11 admission and acquisition are separately reviewed
work and are rejected by the ordinary controllers.

## Source distinctions

- Source stage1 grants Body,6 Helmet,7 Legs and8 Arms. Native event XY is
  replaced by86:D6F1/D6F3; reward masks come fromD721/D7DF and are translated
  to semantic `ArmorParts` values.
- Stage7 changes the initial minimum camera X to1640hex. Its body rises by two
  pixels per update, probing material at integer `(X,Y+44)` first. Material33hex
  continues rising; a value below33 selects idle and still moves on that update.
  The first rise requests the source40hex screen shake. These are distinct from
  X1's34hex threshold and Body/Helmet rise paths.
-29:9398 sets the body's crush-suppression bit. Both compound solid passes run;
  X3's action1E upper-solid shortcut is absent. The generated rectangles retain
  the original signed offsets and unsigned half-extents for the scene adapter.
- The body animation advances through08:C673 only on the source branches that
  call it.08:C9B8 is the graphics request service; it must not be mistaken for
  an unconditional animation tick during camera wait/acquisition.
- Acquisition has20 warmup,255 charge,128 recede,30 before the outgoing overlay,
 30 before the celebration request and60 before release/walkout. Particles
  still advance on beam-expiry updates; palette clocks do not. The incoming
  overlay request occurs with20 charge updates left; it owns the reward marker.
- The X2 and normal X3 pulse helpers have identical counter order, particle
  allocation/RNG contract and162hex palette base. X2 reuses that pure pulse
  component. Its fixed recede is independent of the overlay's allocation/life;
  X3 instead waits for the child's acquisition state.
- Beam exit requests resource162, then restores100 plus the selected weapon
  palette. The former is not a replacement for restoring the player's palette.
- Exit scripts use duration/held-word triples at86:D72D. Preserve simultaneous
  Up+Down in the Gator body demonstration and both weapon-switch inputs in the
  helmet demonstration. Do not normalize these into player-authored directions.
  Ordinary completion occurs at scheduled acquisition updates655/578/653/815
  for stages1/6/7/8, including initialization. These are not measured NMI frames.

## Regeneration and validation

The full engine suite passes 5,936 tests with 34 existing skips and no failures;
the extractor suite passes 81. The 40 instruction-comparison routes cover
27,010 scheduled updates. See [the validation record](x2-capsule-component-validation.json)
for atlas hashes, checks and the remaining scene-integration boundaries.

```powershell
python tools/parity/extract_x2_capsule_world.py --rom XSharp/Assets/ROMs/BestGame.mmx
python tools/parity/extract_x2_capsule_world.py --rom XSharp/Assets/ROMs/BestGame.mmx --check
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --x2-capsule-art --output XSharp.Assets.X2/Capsules
dotnet test XSharp.Tests --filter FullyQualifiedName~X2Capsule
```

`NativeX2CapsuleAcquisitionMachine` executes the retained instructions, not a
second implementation of the phase transitions. Its external calls substitute
particle/overlay allocation, RNG words, player services, palette requests and
audio requests. Unknown instructions/calls fail. The ordinary actor preamble's
zero carry at the substate dispatch is explicit; the palette service preserves
the caller's flags. Every update compares phase/counters, particles and growth,
palette/sound requests, overlay requests, allocation/RNG counts and word-input
edges, across all four stages,0..4 available particles and successful/failed
overlay allocation. Binary restoration is interleaved with those comparisons.

World-component tests additionally cover source placements, rise threshold and
final motion, one-time shake, owned admission, contact suppression, frozen
camera wait and nested JSON/binary continuation. These are component checks;
the collision/player services, full scene scheduler, original object pools and
rendered/audio equivalence are not executed by the acquisition interpreter.

The art exporter independently verifies actor4D→assembly88/graphics88 and
actor5C→89/89, paletteE4 resource bindings, resident tile64 coverage and every
OAM part before writing either atlas. It emits14 body images and11 hologram
images. All four JSON/PNG products are byte-identical on repeated extraction;
both sheets were visually inspected. They are included in the optional X2 data
assembly and perform no runtime ROM reads. Reward overlays/beam art and the
dialogue/hologram presentation is covered by the component milestone below;
reward overlays/beam art and the complete placed scene remain integration work.

## Hologram, dialogue and theme presentation

The actor5C controller now retains29:B3C4..B5A2, six animation programs,
the three-on/one-off world blink, stage6/11 facing, and all five native message
bindings (including the future Shoryuken scene). The portrait is a separate HUD
entity at native camera-relative(192,56); it does not use the world's0060 mouth
gate. Sixty-four bounded original-instruction cases check the mouth gate,
including the previous-mouth selection order. Binary continuation covers both
actors. Regenerate/check with `tools/parity/extract_x2_capsule_hologram.py`.

The window comes from the **small scene pool**:80:F653 id2A dispatches through
80:F7A9 to02:E50F. It is not the main enemy pool's id2A. The five message
programs are at27:D800's directory; resource0E supplies the144-tile BG3 font at
2B:C1A0 and resource11C supplies the text palette at05:C0A0. The reviewed capsule
programs use the same pure text/window subset as X3, with X2's own programs,
palette and sound binding. Other X2 dialogue opcodes/global flags are outside
this subset. `tools/parity/extract_x2_capsule_dialogue.py` retains the source,
opcodes and hashes. Neither runtime presentation adapter reads a ROM.

The muted DX9 fixture completes all five bindings in1,638 updates, creates one
portrait per message, preserves glyph texture/state across a binary page save,
and performs no late asset loads. This is a prepared presentation fixture,
not a whole capsule scene or an original PPU/scheduler comparison. In particular,
portrait/background palette association and BG3/OBJ priority at overlapping text
remain uncertified; the extracted opaque portrait pixels are retained.

X2 effect5B is the looping Dr. Light theme. Its source sequence has8 intro ticks
and a768-tick period. The regenerated local FLAC has248,832 samples at32,040Hz,
looping from sample3,072 to the exclusive end248,832. All43 context references
were repaired and the211-file X2 audio collection passed decoded PCM/hash checks.
The512-sample driver grid bounds loop precision; this is not exact DSP recurrence.
See `x2-capsule-theme-source.json` and `tools/Repair-CapsuleTheme.ps1`.


## Integrated ordinary scene (2026-12-03)

The single configurable `func_capsule` now hosts the X2 world backend. Native
outer/inner contacts, compound solids, camera target/restoration, Light and portrait,
text, pulse palette ownership, particles, incoming/outgoing overlays, reward marker,
player celebration/glint and forced walkout are connected. The body advances one
acquisition clock; the player scene consumes its updates without duplicating it.
Rewards remain idempotent and belong to overlay flag40, not contact with the base.

`X2PlayerWaitControl` ports08:A73E..A79F. Air wait selects4F/image1B, does not
advance its animation, integrates gravity, then clamps the stored velocity using
the original wrapped comparison. Ground wait uses49's blink script. Action38 at
08:B613 uses76, tests old flags before advancing and requests sound1D plus small
scene-pool10's forehead glint. The glint is assemblyA3/raw request16/runtime tile
base10hex; compressed graphics9B is unrelated. Regenerate/check the player source
with `tools/parity/extract_x2_capsule_player.py`.

Actor4E at01:CD45 starts with shared graphics98 and changes to94..97 at animation
flag01. Its inbound flag40 requests the part twice on consecutive updates; the
configured capsule grants it once. CD98 restores saved attributes on each update,
so palette-bit clearing belongs only to reward updates. Inbound/outbound image0
retain distinct DMA contexts. `extract_x2_capsule_effects.py` retains the actor,
animation, dispatcher and particle-motion bytes and generates their pure data.

Palette descriptors use86:817A and source bank05. ResourceE4 writes OBJ0;100
writes OBJ1;162/164/166/168 write OBJ4 plus OBJ1.164 and168 alias the same colors.
Acquisition exit29:95F2 writes162, then100 + current weapon; restoring the player's
palette does not reset the beam. No X3 A0 overlay-flash write is substituted.

The exporter reads D6F1/D6F3 positions, D721/D7DF rewards and D79F/D7A1 camera
coordinates. Stage7 also exports `InitialCameraMinimumX=5696`. The regeneration
pipeline publishes and validates both `.xlevel` and protected generated editable
snapshots for X2/01,06,07,08; raw event bytes remain tooling metadata rather than
runtime capsule properties.

Validation: 6,217 engine tests pass with34 existing skips. The X2 wait test runs
2,520 independent instruction comparisons (phase, support, signed speeds,
deceleration and terminal limit). Eight overlay routes compare each draw, image,
graphics change, reward/cue and retirement;64 particle cases compare source
movement/RNG and continuation. The X1/X2/X3 particle regression contains195 cases.
Palette tests cover source banks, writes, aliases, malformed packets and state.
The level pipeline's24 tests include X2 semantic reward/camera/minimum validation.
The muted DX9 whole-scene fixture passes all four parts over4,061 updates, with
eight full-engine binary continuation checks, restored camera/flags and no late
asset loads or runtime ROM reads.

These checks prove functional scene integration and the bounded source arithmetic,
not whole-room PPU equivalence. Native finite-pool scheduling/lag, the rising Legs
shake presentation (the40hex request is exposed), and exact original scene/task
ordering remain follow-ups. Stage11/Shoryuken is not enabled by the ordinary port.


The exported X2/07 map also passes the muted DX9 proximity fixture: the placed
capsule initializes from the camera approach, rises to idle and keeps its prepared
X2 assets without a runtime ROM. Sandbox and smoke-host builds complete with zero
warnings/errors. Selected catalog hashes are refreshed by the same regeneration
pipeline; unrelated catalog rows are preserved.
