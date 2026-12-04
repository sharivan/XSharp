# Crystal Storage Glitch compatibility (pending)

The user asked whether the current Crystal Hunter implementation can reproduce
the original X2 Crystal Storage Glitch (CSG). This has not been implemented or
validated. The ordinary/crystallization controller, charged distortion and
slowdown milestone do not establish CSG compatibility.
The user requests a future optional original-compatible charged mode for CSG,
disabled by default. Request their BizHawk reproduction when that investigation
begins. See [the optional glitch requirements](../../development/optional-native-glitches.md).

Current inspected boundaries:

- `BaseEngine.TrySelectWeapon` calls `Player.CancelBusterCharge` when selection
  changes. It does not provide a Crystal Storage preservation path.
- `X2CrystalHunterTimeEffect.OnThink` retires the effect if Crystal Hunter is no
  longer selected; `OnDeath` cancels its time and distortion controllers.
- The host uses typed, separate player/charge/weapon controllers. Original WRAM
  field reuse or unchecked native state-table indices are not implicitly
  reproduced by translating an individual weapon actor.

Before claiming support, retain a controller-only original reproduction with
the initiating input sequence, player action/substate, charge/stock bytes,
weapon transitions and the resulting movement/projectile state. Compare the
same sequence in XSharp, then implement the admitted interaction explicitly in
the appropriate original-game compatibility profile. Test cancellation, weapon
switching, save-state/BK2 continuation and ordinary play without the glitch.

Prior reverse engineering also considered the indexed dispatch at`08:9A8C`
(`LDX $03; JMP ($9A91,X)`). Its raw byte index must not be copied as an unsafe C#
array access. Any deliberately supported out-of-range original behavior needs
a reviewed semantic mapping and bounded compatibility handling. This note does
not claim that an unexpected native dispatch destination, credits transition or
arbitrary original-code execution is reproduced by XSharp.
