# Corrections to identified native audio names

## X1 jump versus dash

The previous `x1-08-x-jump.flac` name and its runtime jump routing were wrong.
The native player state table at81:82A1 resolves state06 to81:8481 (ground jump),
state10 to81:870E (wall jump) and state14 to81:8904 (dash). Ground/wall jump
queue06 at81:8495/8725; dash queues08 at81:8918. Armor boots do not select the
jump command. X2/X3 retain08 for jump.

The old hash-named command06 clip is now `x1-06-x-jump.flac`; the former
`x1-08-x-jump.flac` is now `x1-08-x-dash.flac`. Their `.clip.json` sidecars,
all bank manifest references and the cache index follow the same names. PCM,
encoded hashes and command identities are unchanged. The catalog and original
filename map make both renames reproducible. Regenerate the bounded dispatch/
call evidence with `python tools/parity/extract_player_jump_audio_source.py`.

The old Rev1 observation in `objects/x1-boss-health-sound-source.json` is retained
and reclassified as dash (native state20 decimal =14 hexadecimal). It does not
prove a jump event. Eight audio routing cases now include X1 ground/wall jump
with and without boots and preserve X2/X3 and custom/missing-asset behavior.

Validation on2026-11-28: both muted DX9 Penguin host runs requested the cached
`Native/X1/Common/06` once, with and without X1 boots. The complete audio suite
passed102 cases with7 existing optional skips. Its bundle-atomicity fixture now
compares against the actual pre-transaction armor policy, since selecting the X3
player bundle intentionally selects X3 armor rather than the old default policy.
The sandbox build passed. AudioExtractor decoded/hash-verified all168 installed
X1 files and3641 manifest references after renaming; no PCM was regenerated.

## Regenerating source evidence

`python tools/Export-NativeSoundEvidence.py` validates the full current trilogy
catalog against the supported ROM revisions. `Evidence` contains actual queue-call
PCs, not addresses of preceding `LDA` instructions. `DataEvidence` checks bounded
source tables, their hashes and the exact command byte. `EvidenceNotes` retains
controller ranges, stop-command context and capture filenames as explanatory
prose; it is never accepted as a call-site proof. The X1 wave's request04/table
index1 association now has a checked86:BB0E table entry instead of a bare address.

The refreshed source receipt includes130 identities,177 unique queue sites and
190 command/call references. Four tests verify successful regeneration and reject
changed table bytes, an inconsistent sound ID and an immediate instruction
mistaken for a call. Source identity does not certify audible timing or AI parity.

## Mechanical breakup

ROM review of Armor Soldier death ($83:CAAB..CAF4) showed that $83:CC52 is a
fragment allocator called at destruction, not a gunner-shot routine. Its $21
sound command at $83:CC56 must play once during mechanical breakup. The gunner
shot no longer emits this command. Mole Borer also requests $21 at $83:BFBC.

| Previous semantic filename | Corrected filename |
| --- | --- |
| `x1-21-armor-soldier-gunshot.flac` | `x1-21-mechanical-breakup.flac` |
| `x1-21-armor-soldier-gunshot.flac.clip.json` | `x1-21-mechanical-breakup.flac.clip.json` |

The original hash-keyed filenames, current semantic filenames and unchanged
encoded/PCM hashes remain in [the generated map](native-audio-renames.json).
Naming also updates all bank aliases and the extraction cache index.
The scattered destruction helper $84:A4C6 emits commands $93..96 and spawns
assembly $08, selector $05 explosions. Their four sound identities retain that
shared dynamic call-site evidence rather than claiming four independent calls.

## Shared projectile cues

Refleczer queues Common X2 $2E at $2F:F841 on its first three terrain reflections;
Aclanda uses the same command for projectile expansion. Head Gunner queues Common
X3 $13 at $07:C69E, sharing the identity already identified on Helit's missiles.
The filenames now describe the shared role instead of implying an exclusive owner:

| Previous semantic filename | Current filename |
| --- | --- |
| `x2-2E-aclanda-projectile-release.flac` | `x2-2E-projectile-release-and-reflection.flac` |
| `x3-13-helit-missile-shot.flac` | `x3-13-enemy-projectile-launch.flac` |

The paired `.flac.clip.json` files follow the same renaming. The generated map
continues to retain the original hash-keyed names and unchanged PCM/encoded hashes.

X2 Common 09 is also queued by Hanged Reploid on landing ($01:C02D), so
`x2-09-disk-boy-landing.flac` is now `x2-09-enemy-landing.flac`, with the paired
individual manifest renamed too. This broadens the documented role without changing
encoded bytes, PCM, command IDs or hashes. The original hash-keyed filename remains
in the generated rename map; filename-only save-state alias restoration still applies.

X1 Common 43 also drives Bosspider's travel pulses ($82:DDBE/DE04). The former
`x1-43-batton-m-501-wingbeat.flac` now uses
`x1-43-flutter-and-mechanical-movement.flac`, including the individual sidecar.
The Batton animation event and Bosspider travel counter keep separate scheduling;
a shared PCM identity does not imply a shared actor controller.


X3 Common 42 also queues Drimole-W's separate subtype-2 projectile at $07:A8A9,
in addition to Head Gunner Custom's ballistic shot at $07:C710. Its former
`x3-42-head-gunner-custom-ballistic-shot.flac` now uses
`x3-42-heavy-projectile-launch.flac`, together with the `.flac.clip.json` sidecar.
The Drimole-W functional primary instead queues 13; sharing 42 does not merge
those two native attack roles. The generated map retains the original hash name.


The X1 Common 0C identity is shared by boss health fill ($81:B5ED) and ordinary
player health recovery ($82:E58E). Its provisional boss-only name
`x1-0C-boss-health-fill-tick.flac` is now `x1-0C-health-fill-tick.flac`, with the
matching individual manifest. X2/X3 Common 15 names include health and weapon
energy, based on the separate selected-weapon energy and player-HP controllers.
Original hash-keyed names and encoded/PCM hashes remain in the generated map.

## Spin Wheel and capsule evidence maintenance

Spin Wheel X2 now identifies commands4D/4E/4F/50 as deployment, rolling, charged
burst and ground drilling. The four encoded clips and their clip manifests have
semantic names in the generated original/new filename map. Source queue calls
078545/078644/078974 and0785FF/078619/078698 are retained in both the complete
catalog receipt and `parity/x2-spin-wheel/sound-source.json`; no waveform changes
or new extraction were necessary.

Regenerating the full catalog exposed two older capsule citations to immediate
loads rather than queue calls. X2's5B queue is29:B495 (after LDA atB493). X1'sAE
queue is88:A877 (after LDA atA875);88:A8C6 belongs to a later fade/control path,
not that theme-start queue. The catalog now retains the actual queue PCs. On
2026-12-04 the full regenerated receipt validates140 identities,191 unique queue
sites and204 command/call references; all four evidence-verifier tests pass.
