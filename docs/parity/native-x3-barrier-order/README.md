# X3 body barrier on a charged Frost Shield release

In **18 of 406 sampled updates**, at least one field differs.
The table compares lifetime, flicker counter and submission eligibility
at the tested update t. Shield counts read SNES / XSharp. The first
difference is measured independently for each case from t0.

| Body | Scenario | t | Shields | SNES | XSharp | First difference |
|---|---|---:|---|---|---|---:|
| Normal | No request | 10 | 0 / 0 | 298 / 1 / no | 298 / 1 / no | None |
| Normal | Nine free | 10 | 1 / 1 | 297 / 3 / yes | 298 / 1 / no | 10 |
| Normal | One free | 10 | 1 / 1 | 297 / 3 / yes | 298 / 1 / no | 10 |
| Normal | Full | 10 | 0 / 0 | 298 / 1 / no | 298 / 1 / no | None |
| Normal | Held input | 148 | 1 / 1 | 159 / 3 / yes | 160 / 1 / no | 148 |
| Enhanced | No request | 10 | 0 / 0 | 298 / 1 / no | 298 / 1 / no | None |
| Enhanced | Nine free | 10 | 1 / 1 | 297 / 3 / yes | 298 / 1 / no | 10 |
| Enhanced | One free | 10 | 1 / 1 | 297 / 3 / yes | 298 / 1 / no | 10 |
| Enhanced | Full | 10 | 0 / 0 | 298 / 1 / no | 298 / 1 / no | None |
| Enhanced | Held input | 148 | 1 / 1 | 159 / 3 / yes | 160 / 1 / no | 148 |

## Order of visits

[The barrier and its two callers](../native-code/x3/x3-armor-shield.md)
share the ordinary and late weapon scans. On the first charged release
the ordering count `$1F35` starts at zero and increases at `$01:BAEA`.
The early auxiliary scan still runs, then `$00:D9D8` admits a second
pair. The next update begins with the count already nonzero and runs
only the late pair. The double decrement is confined to the transition
in these windows. The counter remains one visit apart afterward.

The historical managed scheduler samples `HasLateWeaponPass` before
admitting the weapon. The real charged weapon requests the late pass,
but the observed `x3LateWeaponPass` first becomes true one update later.
The barrier is a sprite effect. It receives one controller visit on the
release update and one on the next update. The first difference includes
the lifetime, flicker, submission flag and animation time remaining.
The script pointer can still match until a later animation entry.

## How to repeat the controls

- SNES. Supply raw damage eight to `$04:CE3C`, body and arms equipped,
  the normal or enhanced body selector, hurt action `$0E/00` and stage
  01 terrain. The recovery at update 21 gives the barrier its first
  visit t0, before the command queue or graphics are displayed. The
  first active phase begins on t8. This uses a controlled damage entry,
  without a collision or full-stage playthrough.
- XSharp. Use the .NET 9 physics fixture with the actual armor, barrier,
  weapon and nine-slot pool. Call `ApplyArmorDamage` and `RecoverBodyBarrier`
  directly. Admit the effect before the first controller pass, which
  leaves its first formation visit to the spawn callback. Use
  `BeginEntityUpdateFrame`, hold player movement and run PreThink,
  `AdvanceEntityControllers` and barrier PostThink. Supply the weapon
  decision separately from movement. The recorded run links the fixture
  to the existing engine and test assemblies and uses empty sprite sheets
  with the required sequences.
- Short cases. On t10 supply the charged release or no request. The
  capacity controls reserve eight or nine weapon slots immediately
  beforehand. High header bytes reserve the SNES records without
  creating actors. XSharp reserves the corresponding pool entries.
  These cases measure the nine weapon slots, leaving room for a barrier
  in the separate auxiliary pool.
- Held cases. Start with Shot already down, with no new press. Hold it
  on t1 through t147. The SNES mapped input and the managed
  `TickOnlyWeaponInput` reach charge counter 146. Release on t148.
  Neither branch supplies a charged request directly in this trial.

Both CSVs are headerless. The first column is the case key followed by
update, shield, flags, phase, lifetime, flicker, visible, script, remaining, free. The native visibility flag is bit 7 of the effect's
`+$0E` and the managed flag agrees with `effect.Visible`. Neither records
the pixels on screen. The checks end two updates after the decision.
They leave the physical controller mapping, beam timing, complete
damage and immunity paths, and auxiliary capacity outside this comparison.
