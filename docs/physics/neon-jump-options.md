# Neon Jump options

All five boolean convars default to`1` (enabled). They are independent simulation
rules, readable by anyone and writable by an administrator. The local console
is administrative by default. They do not require`sv_cheats`. Values survive
map changes and participate in console save-state/demo state; they are not
automatically archived as a preference across application sessions.

| Convar | Controls | Default |
| --- | --- | --- |
| `sv_x2_neon_jump` | X2 arm-firing Neon Jump, including press/release and pre-dash/dash/recovery admission | `1` |
| `sv_x3_neon_jump_horizontal` | X3 normal Neon from a frontal air dash | `1` |
| `sv_x3_neon_jump_up` | X3 normal Neon from an upward air dash | `1` |
| `sv_x3_saber_neon_horizontal` | X3 Saber Neon from a frontal air dash | `1` |
| `sv_x3_saber_neon_up` | X3 Saber Neon from an upward air dash | `1` |

For example:

```text
set sv_x2_neon_jump 0
set sv_x3_neon_jump_up 0
set sv_x3_saber_neon_horizontal 1
```

To set a value before launching either host, use the convar environment bridge:

```ini
XSHARP_CVAR_SV_X2_NEON_JUMP=0
XSHARP_CVAR_SV_X3_NEON_JUMP_HORIZONTAL=0
XSHARP_CVAR_SV_X3_NEON_JUMP_UP=0
XSHARP_CVAR_SV_X3_SABER_NEON_HORIZONTAL=0
XSHARP_CVAR_SV_X3_SABER_NEON_UP=0
```

Omit a variable or set it to`1` to retain the default. These settings are not
changed by selecting a different map or player profile. With mixed armor,
ordinary arm-firing uses its source-game controller: X2 arms use the X2 rule;
X3 arms use the appropriate X3 direction. Saber actions use the X3 saber rules.

The gate controls an unsupported ground-to-air jump grant in the firing/slash
controller. Disabling it clears that unsupported impulse while preserving the
air animation and projectile/slash emission. A jump made with actual floor
support remains available. Ordinary weapon firing, charging and normal air
dashes remain available; normal Neon and Saber Neon do not gate one another.

The initiating dash direction is captured before the dash controller is
cancelled, including its final recovery update. It stays in the optional native
action snapshot throughout the firing/slash sequence, so saved upward actions
do not silently resume with the horizontal option. Legacy snapshots lack this
direction property and cannot recover an already-cancelled dash's direction.
Their prior behavior is retained with all five options at their defaults; use a
new snapshot/movie when testing different directional rules for an active action.

Future CSG, Phantom Grab and miniboss/boss skip options have different defaults:
see [optional native glitches](../development/optional-native-glitches.md).

Validation: all6647 engine tests passed with34 existing skips, including26 new
cases covering convar defaults/independence/environment/state, actual enabled
and disabled arm/saber impulses, both dash inputs at entry/dash/recovery, retained
upward runtime snapshots and unaffected grounded jumps/emission. Existing
original-trace Neon/Saber Neon comparisons also retain their default behavior.
