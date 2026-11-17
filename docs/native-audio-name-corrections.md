# Corrections to identified native audio names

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
