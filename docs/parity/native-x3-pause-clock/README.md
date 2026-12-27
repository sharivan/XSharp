# X3 equipment input at the opening boundary

The [paired observations](../native-x3-pause-staging/README.md) and the
managed test both use Start to open at 80. Stage 05 uses object tile 2,
background tile 0 and brightness 15. The managed fixture checks the
tracked equipment manifest and both rows of the existing
[restore table](../pause-menus/x3-restore-contexts.csv) before reporting.
It supplies `WithResourceRestore(59, 142, 205)` and `WithSceneBrightness(15)`.
Only the normal close runs here. The latter two resource arguments belong
to Escape and have no timing claim in this experiment.

Each sequence gives active phase, first eligible menu input, closing
command, first returning brightness and end of observation. The final
marker is the next RNG change on the SNES and entry into Gameplay on
the managed clock. The two markers are independent.

| Branch | SNES | Managed | Close shift | Common steps |
|---|---|---|---:|---:|
| pulse | 126 / 127 / 160 / 220 / 229 | 125 / 126 / 126 / 186 / 195 | -34 | 116 |
| blocked | 125 / 126 / 126 / 186 / 195 | 125 / 126 / 126 / 186 / 195 | +0 | 116 |
| single | 126 / 127 / 127 / 187 / 196 | 125 / 126 / 127 / 187 / 196 | +0 | 117 |

- **blocked** follows the explicit unavailable-Zero policy of
  `NativePauseMenuTiming.X3`. The two histories, pressed edges, low four
  brightness bits and eligibility agree on all 116 common steps. The
  clock changes to Active at 125. Active frame zero rejects input.
  At 126 both accept Start. The next sampling step is 127. The normal
  close first brightens at 186, then the clock reaches Gameplay at 195.
- **single** leaves the movie's availability unchanged. The managed
  brightness starts rising one step earlier and differs on 117–124.
  Previous mapped input differs only at 117. The clock would admit a
  command on 126, but the raw pulse arrives on 127, so the closing
  commands and both return markers agree.
- **pulse** has exactly the same raw pad sequence as **blocked**.
  The managed policy again accepts 126. On the original page, the
  command misses the first input visit at 127 and close waits for
  the next pulse at 160. The 34-step difference depends on the next
  supplied edge. The fixed loading difference is one step. Avoid
  shifting every X3 menu or encoding a recording-specific offset.

## Evidence and boundary

The temporary .NET test runs `NativePauseMenuClock` and
`X3PauseMenuController.Update` with a full-health view and selection
zero. It applies `Advance` before inspecting `SamplesMappedInput` and
`AcceptsMenuInput` and computes the rising edge from the sampled keys.
This models the ordering in `AdvanceNativePauseInput`. On the Gameplay
return the fixture samples once, as the normal input path would. It
does not run the level, the actual player, a device, video queue, sound,
or a Zero gameplay implementation. The phase boundary is a policy
difference. Full gameplay parity remains open.

[comparison.json](comparison.json) includes inclusive difference intervals
only through the earlier terminal marker. The separate forced-blank list
retains bit 7 of the SNES brightness register. The clock provides only
the four-bit intensity. [managed.csv](managed.csv) is headerless. Columns
are case, frame, raw, sample, accept, pad, history, pressed, close, phase, brightness, phaseFrame. Eligibility is observed before the action.
The phase and its local clock follow the action. The companion receipt
contains every change of the selected native fields.

Run `tools/parity/native_x3_pause_clock.py` to check the recorded result,
`--compare-managed` to build a fresh fixture, or `--compare-managed --write`
to refresh the managed documents. Regenerate the native receipt separately
with the private, revision-matched inputs.
