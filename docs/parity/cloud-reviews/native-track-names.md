# B48. Stage and scene names for future music exports

A fresh export can be identified by game, hexadecimal command, stage number,
stage title and boss. A command shared across stages keeps every stage in
catalog order. For example, the first two X-Hunter rooms use one file.

```
x2-music-29-09-x-hunter-stage-1-violen-10-x-hunter-stage-2-serges-tank.flac
```

The command-to-stage index comes from the same stage tables as
`tools/levels/regenerate_levels.py` at X1 `$86:88B0`, X2 `$06:883A` and
X3 `$86:890B`. `NativeStageFiles` supplies titles and boss names to both
the standalone exporter and the package reader. The boss entry and battle
labels correspond to the commands issued by the Armadillo, Flame Stag,
Agile Flyer and Volt Catfish controllers. Preserve the numeric stem for
requests without an identified stage or scene.

Existing numeric assets and manifests stay in place. An exact native FLAC
source path and matching command permit native timing through the installed
manifest. A different directory, a new suffix or an unrelated filename
remains an authored replacement. The MP3 distribution step retains the
source stem when it changes the extension. No change to timing, loop points,
encoding, sound effects or installed media is needed for these names.

The metadata test first rejected all three new example paths and accepted
the seven controls. All ten now pass. `AudioExtractor.Tests` covers the
shared labels, fallback and scene selectors. With the three local reference
images its table test checks all 40 catalog rows. The distribution tests use
temporary fixtures. The in-game Violen loop in B46 needs its own check.
