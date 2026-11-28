# Armor capsule acquisition and source tables

## Implemented acquisition API

`BaseEngine.InspectArmorCapsule(game, slot, enhanced)` reports eligibility without
changing equipment. `TryAcquireArmorCapsule` commits an accepted reward, using
the capsule's source game rather than the currently selected player profile.
`InspectX3ArmorCapsule` and `TryAcquireX3ArmorCapsule` are source-specific aliases.
These methods belong at the acquisition controller's reward callback. Original
controllers award on an animation flag, after entry; trigger overlap is not the
reward event.

```csharp
engine.TryAcquireArmorCapsule(OriginalGame.X1, ArmorParts.Legs);
engine.TryAcquireArmorCapsule(OriginalGame.X3, ArmorParts.Arms);
engine.TryAcquireX3ArmorCapsule(ArmorParts.Arms, enhanced: true);
```

The ordinary reward changes only its own slot. It can replace a foreign-family
part in an explicitly mixed loadout. An already equipped matching part is not
awarded twice. X3 pink capsules require the corresponding normal X3 part and
reject another installed X3 chip. Both refusal states leave the capsule present:
native refusal1 means missing base part,2 means another chip. An already acquired
reward instead removes the capsule. Ownership currently resolves through the
session's loadout; this is not a new unequipped-parts campaign inventory.

Authoring APIs `EquipArmor` and `TryEnhanceArmor` remain unrestricted by the
single-chip capsule rule, allowing the user's requested mixed/chipped startup
configurations and console testing. Capsule rules apply to acquisitions through
the new API, not to every way a fangame can equip its player.

The native reward side effects are distinct from plain authoring equipment:

| Reward | Original side effect | Host resource |
| --- | --- | --- |
| X2 helmet | `$01:CE04` writesFF to1FCD | Item Tracer becomes available/full |
| X2 body | `$01:CE3C` writesFF to1FCB | Giga Crush fills to1C00 |
| X3 arm chip | `$05:C824` writesFF to1FCC | Hyper Charge fills to1C00 |

These addresses are HIGH resource bytes in their respective games. The native
HUD clamps the fill request; the host stores a clamped resource value without
native ownership/fill bits. Acquisition never selects the weapon or refills it
again on a rejected duplicate. Dependencies must already be registered/prepared;
the API performs no runtime ROM reads, decoding or precache work.

## Regenerable native stage bindings

[Source receipt](armor-capsule-source.json) retains exact ROM revisions, code
ranges/hashes,16 semantic part/chip bindings and native positions. Generate/check:

```text
python tools/parity/extract_armor_capsule_source.py --rom-dir XSharp/Assets/ROMs
python tools/parity/extract_armor_capsule_source.py --rom-dir XSharp/Assets/ROMs --check
```

| Game | Stage | Reward | Native X,Y |
| --- | ---: | --- | --- |
| X1 | 2 | Body | 1752,496 |
| X1 | 4 | Arms | 2363,659 |
| X1 | 5 | Helmet | 4040,721 |
| X1 | 8 | Legs | 2528,624 |
| X2 | 1 | Body | 1600,1154 |
| X2 | 6 | Helmet | 3744,1426 |
| X2 | 7 | Legs | 7112,4802 |
| X2 | 8 | Arms | 1480,658 |
| X3 | 1 | Helmet chip | 2496,626 |
| X3 | 2 | Legs | 5552,642 |
| X3 | 3 | Arms chip | 6872,1154 |
| X3 | 4 | Legs chip | 4568,610 |
| X3 | 5 | Body | 1240,642 |
| X3 | 6 | Body chip | 1344,1922 |
| X3 | 7 | Helmet | 3560,642 |
| X3 | 8 | Arms | 3016,386 |

The original actor overwrites event-record XY from its stage table during
initialization. The exporter must reproduce those coordinates when the world
controller is integrated; copying event XY alone is insufficient. Original
part masks are helmet01, arms02, body04, boots08. Engine `ArmorParts` swaps the
arms/body bit meanings, so raw mask casts would award the wrong part.

Table extents end at the next table: X1 has9 stage entries, X2 has12, X3 has15.
Reading the whole game's level count as capsule-directory data would decode
adjacent records. X1 stage3 and X2 stage0B reuse an arms index but are special
Hadouken/Shoryuken capsules. X3 stage0A is Hyper Chip with separate admission
requirements. All three are explicitly deferred, not classified as ordinary
arms/part upgrades.

## World-controller integration still open

`BaseEngine.AddCapsule` is still an unimplemented world-actor entry point at this
milestone. Imported levels do not yet run the native entry, hologram/dialogue,
beam, reward and exit sequence. The acquisition API and source extraction above
are foundations for that port, not a claim that walking into imported capsules
already grants upgrades. The level exporter/factory wiring remains part of the
active armor goal. Do not replace that sequence with immediate touch-to-grant.

Native art packets for object4D/4E were extracted with the reusable EnemyExtractor
under `%TEMP%/xsharp-armor-research/ArmorCapsule-packets-20261128`. Reviewed art
composition uses assembly26/88, graphics25/88 and tile bias40hex. Palette38 is
used for X1, E4 for X2 and blue X3, D4 for pink X3. Each capsule has14 assembly
images; X3 blue/pink sheets were visually inspected. Private recipes contain
neutral required sequence placeholders for graphics export only; they are not
controller animations or hitbox evidence. Actual native animation directory
tables are X1 `$AF:B6DB`, X2 `$2F:D75B`, X3 `$3F:DC30`, with5 selectors each.

## Validation

The focused equipment/acquisition run passed99 tests; the broader armor/buster/
profile/package run passed689 with one existing skip. Tests cover source-family
selection on all base profiles, mixed slot preservation, both native chip refusal
reasons, no duplicate refill, native resource grants, invalid source/chip requests,
and the independent free authoring path. `--check` verifies the source receipt
against all three pinned ROMs. These tests do not validate the unfinished world
controller, its cutscene timing or a complete original-game playthrough.

The actual D3D9 engine's `--armor-capsule-acquisition` smoke also passed with
an imported Sponge package, muted output and no runtime ROM. It acquired all12
ordinary parts, checked X2/X3 resource fills, rejected a second X3 chip and
restored equipment/resources from a full save. Sprite-sheet and sound-buffer
counts remained unchanged after the level precache.
