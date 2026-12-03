# Controller defaults and pause settings

Pause the game and press **R** on the keyboard, **R1** on PlayStation or **RB**
on Xbox to open Settings. The HUD layout enters from the right over 39 menu
updates, reusing the X3 three-pixel/115-pixel displacement. **L/L1/LB** goes
back; **Start/Options/Menu** resumes through the selected native pause clock.
The shortcut works with X1, X2, X3 and custom pause profiles. A host can set
`PauseMenuProfile.SettingsEnabled=false`; explicitly registered extension pages
retain their existing shoulder routing instead of being intercepted.

The new layout contains a `hud_pause_settings` controller, two `hud_panel`
entities and 16 `hud_text` entities. It uses the interface entity clock and
output domain, so the gameplay position, RNG and actor clock remain frozen.
Text and panels use the actual viewport's logical area without stretching.
It is not the unimplemented playable Zero scene.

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

`joy_layout` defaults to `auto`; alternatives are `xbox`, `playstation`, `ds3`
and `legacy14`. Automatic detection does not rewrite saved user settings.
`joy_shot`, `joy_jump`, `joy_dash`, `joy_previous_weapon`, `joy_next_weapon` and
`joy_pause` are archived convars: `-1` means automatic, `-2` unbound and 0..127
are zero-based DirectInput indices. The settings UI shows physical labels or
one-based button numbers. Rebinding a button removes a conflicting action from
that button; Restore controller defaults returns all six actions to automatic.

## Editing settings

Controls offers separate Keyboard and Controller pages. Select an action with
Up/Down and Shot/Jump, release the selection button, and press its replacement.
Escape cancels; the grave key remains reserved for the console. A keyboard
change replaces only that action's old bindings. Captured input is suppressed
until release and cannot accidentally execute the newly bound gameplay action.
Saved keyboard binds and controller convars use the existing local `config.cfg`.

Graphics currently exposes nearest/linear filtering (`r_filter_linear`) and
original/responsive pause composition (`r_pause_original`). Sound exposes master
volume (`volume`) and mute (`snd_mute`). These settings are archived and do not
change simulation. Resolution/fullscreen/backend switching are not added here.

Validation: focused tests cover device identity, all six actions, sparse input,
custom overrides, configuration export, keyboard/controller capture and all four
menu profiles. Muted DX9 runs for X1/X2/X3 verify 39-update slides, 19 live HUD
entities, frozen gameplay, working volume changes and native-clock resume.
