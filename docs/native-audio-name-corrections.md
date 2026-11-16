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
