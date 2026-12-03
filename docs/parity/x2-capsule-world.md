# X2 ordinary capsule body and acquisition

The device-free `X2ArmorCapsuleWorldControl` and
`X2ArmorCapsuleAcquisitionControl` port USA29:9300..97E6 for stages1/6/7/8.
The [source receipt](x2-capsule-world-source.json) retains the pinned ROM hash,
raw code/table spans, body animation entries, source positions, camera targets,
compound contact rectangles and complete word-input exit demonstrations.

These components are the X2 backend for the single configurable `func_capsule`
entity, not a second game-specific capsule entity. The live scene adapter is
still pending: no X2 maps are published with a partially substituted X1/X3
scene. Shoryuken's stage11 admission and acquisition are separately reviewed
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
dialogue/hologram scene controllers remain separate integration work.
