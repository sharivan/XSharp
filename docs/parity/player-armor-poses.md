# Player armor pose capture

`tools/parity/player_armor_pose_probe.py` is hosted by the existing private,
muted BizHawk capture runner. It uses normal charge, shot, movement and jump
input and only writes equipment inventory. No player position, camera,
animation, palette or collision field is forced. A native wall-slide scan
reports explicitly whether it reached state12; a failed scan is not wall
coverage. The pinned X2 `Stag Final Climb.bk2` start reaches that state.

Example from the repository root (use an absent private output directory):

```powershell
python tools/parity/capture_pause_menu.py `
  --rom XSharp/Assets/ROMs/BestGame.mmx `
  --bizhawk 'C:/Program Files/BizHawk/EmuHawk.exe' `
  --movie 'C:/Program Files/BizHawk/Movies/Stag Final Climb.bk2' `
  --wait-frames 1 --probe-player-armor-poses --accurate-video `
  --output '<private-output-directory>'
```

For an already initialized, revision-matched native X3 gameplay state, use
`--state '<private-before.State>' --wait-frames 0` instead of `--movie`.
The runner preserves the input ROM, movie/state and user emulator configuration.
`RunAsInvoker` applies only to this private research process; it does not change
the machine's execution or compatibility settings.

The probe writes two CSVs. `player-armor-pose-updates.csv` retains CPU poses,
motion, charge slots, gun requests, shot timer50, held/pressed input and native
weapon slots. Each weapon entry is
`slot:id:routine:state:attributes:gun_index:x:y:vx:vy`.
`player-armor-poses.csv` associates first-seen poses with VRAM/CGRAM/OAM dumps.
Those PPU snapshots belong to the preceding CPU draw request, not the current
CPU image after the next update. The row records both frame numbers.

`extract_player_armor_pose_map.py` validates that the labelled ROM assembly is
actually present in OAM before reading its indexed tile pixels. It preserves
native16-pixel tile quadrants and mirroring, and records assembly bytes and
PPU hashes. It then searches the existing layered atlas and reports mismatch
counts and candidate pivots:

```powershell
python tools/parity/extract_player_armor_pose_map.py `
  --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx `
  --capture '<private-output-directory>' --output '<diagnostic-map.json>'
```

This is a diagnostic. It neither generates runtime mappings nor accepts an
inexact candidate automatically. The first X2/X3 firing/upward captures had
nonzero differences from the packed atlas; those candidate coordinates are
therefore not evidence of exact art. Inventory changes after level loading
also do not establish that every armor graphics cache has been initialized as
it would be by a capsule. Distinguish these visual limits from the retained
control/stock observations.

Static and PPU inspection confirms that X3 upward dash uses image22..28 in
sheet33 without upgraded arms. Sheet34 is an alternative assembly family with
upgraded arms, not a second simultaneous body layer. The helper validates the
selected family alone. These selectors must not be interpreted as sheet00
firing images82..98.

The retained X2 wall trace and source receipt are linked in
[`player-armors.md`](../development/player-armors.md). X3 wall gameplay capture,
capsule-initialized visual references, exact standing/airborne native pose art,
and the runtime upward-dash presentation remain separate open work.
