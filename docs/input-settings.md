# Controller defaults and pause settings

Pause the game and press **R** on the keyboard, **R1** on PlayStation or **RB**
on Xbox to open Settings. The HUD layout enters from the right over 39 menu
updates, reusing the X3 three-pixel/115-pixel displacement. **L/L1/LB** goes
back; **Start/Options/Menu** resumes through the selected native pause clock.
The shortcut works with X1, X2, X3 and custom pause profiles. A host can set
`PauseMenuProfile.SettingsEnabled=false`; explicitly registered extension pages
retain their existing shoulder routing instead of being intercepted.

The new layout contains a `hud_pause_settings` controller, two `hud_settings_panel`
entities derived from `hud_panel`, and 16 `hud_settings_text` entities derived
from `hud_text`. It uses the interface entity clock and
output domain, so the gameplay position, RNG and actor clock remain frozen.
Text and panels use the actual viewport's logical area without stretching.
It is not the unimplemented playable Zero scene.

X1/X2/X3 profiles skin these panels and text with their own extracted native
pause frame tiles, label glyphs and palettes. Native frame edges are tiled
across the viewport, with 8-pixel glyphs preserved at uniform scale. Settings
use an authored full-width panel composition rather than the equipment slots.
Characters absent from the limited original menu alphabet (such as Q/Z and
punctuation) have small authored pixel glyphs using the native highlight ink.
Custom profiles retain the plain host-font presentation. All skin textures are
prepared during level/device precache, and the controls remain HUD subclasses.

## Automatic layouts

| Action | DualShock / DualSense | Xbox |
| --- | --- | --- |
| Shoot | Square | X |
| Jump | Cross | A |
| Dash | Circle | B |
| Previous weapon | L1 | LB |
| Next weapon | R1 | RB |
| Pause / resume | Options (DS3: Start) | Menu / Start |

DirectInput discovery now retains the VID/PID from ProductGuid as well as the
device name. These take precedence over the old 14-button heuristic. Sony native
DS3/SIXAXIS, DS4/DualSense and Xbox layouts resolve physical buttons independently
of gameplay profiles. The Windows button conventions were checked against the
[SDL device database](https://github.com/libsdl-org/SDL/blob/main/src/joystick/SDL_gamepad_db.h).
No SDL runtime dependency is added.

DS3 driver modes can expose different HID layouts, including virtual Xbox or
DS4 controllers. Such virtual devices follow the identity they expose. The
native 17-button SIXAXIS layout uses its four directional buttons; other layouts
use the POV hat. For an unusual driver mode, choose a layout explicitly or
remap its buttons in Controls. Physical DS3/DS4/DualSense/Xbox hardware and every
third-party driver have not all been tested.

`joy_autoconfig` is archived and defaults to **0 (off)**. Enable it through
Controls > Controller > Auto setup, or `joy_autoconfig 1` in the console. With
it off and no explicit preset, the fixed legacy button layout remains in use.
`joy_layout` can select an explicit `xbox`, `playstation`, `ds3` or `legacy14`
preset; `auto` consults device identity only when auto setup is enabled.
Manual joystick binds always override the preset, including after hotplug.

Both keyboard and joystick assignments use the same console bind registry:

```text
bind v "+attack"
bind c "+jump"
bind joy1 "+attack"
bind joy2 "+jump"
bind joy3 "+dash"
bind joy5 "+prevweapon"
bind joy6 "+nextweapon"
bind joy10 "+start"
writecfg
```

`JOY1` means the first physical DirectInput button (index0), up to `JOY128`.
The example's physical indices match the standard PlayStation preset; native
DS3 and Xbox layouts differ. Binds also accept command sequences/aliases and
release `+commands` through the same `-command` handling as the keyboard.
`unbind joy1` persists an explicit empty binding and suppresses the preset on
that button. Restore defaults removes joystick overrides and disables auto
setup, while preserving keyboard binds. The former numeric `joy_shot`,
`joy_jump`, `joy_dash`, `joy_previous_weapon`, `joy_next_weapon` and `joy_pause`
convars remain non-archived migration aliases: setting one creates normal
`joyN` binds. They are not a second source of input configuration.

## Editing settings

Controls offers separate Keyboard and Controller pages. Select an action with
Up/Down and Shot/Jump, release the selection button, and press its replacement.
Escape cancels; the grave key remains reserved for the console. A keyboard
change replaces only that action's old bindings. Captured input is suppressed
until release and cannot accidentally execute the newly bound gameplay action.
Both sets of binds and the auto-setup preference use the existing local `config.cfg`.

Graphics currently exposes nearest/linear filtering (`r_filter_linear`) and
original/responsive pause composition (`r_pause_original`). Sound exposes master
volume (`volume`) and mute (`snd_mute`). These settings are archived and do not
change simulation. Resolution/fullscreen/backend switching are not added here.

Validation: focused tests cover device identity, all six actions, sparse input,
custom overrides, configuration export, keyboard/controller capture and all four
menu profiles. Muted DX9 runs for X1/X2/X3 verify 39-update slides, 19 live HUD
entities, frozen gameplay, working volume changes and native-clock resume.

Validation on 2026-12-03: 6,062 engine tests pass (34 existing skips), along with
24 console tests and 47 focused input/skin/capture tests. Four source-palette
tests were rerun after the final glyph-ink adjustment. Native runs also save/load
mid-slide and render at 1280x720. Retained engine captures: [X1](parity/pause-menus/x1-settings-wide.png),
[X2](parity/pause-menus/x2-settings-wide.png), [X3](parity/pause-menus/x3-settings-wide.png).
These are engine validation captures, not original-game screenshots or proof
that every physical controller/driver mode was exercised.
