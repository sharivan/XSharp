# Native audit resume checkpoint

This checkpoint closes the validated player-capture prerequisite and preserves
the pending Gulpfer adaptation for the user's requested pause. Keep the complete
objective on resume: actor logic/audio audits plus the requested player/buster/
common-audio profiles, armor, weapons and pause-menu work. Continue serially,
without subagents, using local English commits and local master integrations.

## Integrated milestones

- `26c9192`: X1 intro teleport landing and spawn abyss recovery; 286 selected
  checks and imported Intro/Mandrill/Kuwanger DX9 startup checks passed.
- `3680c8a`: Flamer native body and four independent flame links; 230 selected
  checks, six audio-audit checks and imported-stage5 DX9 smoke passed.
- `4471170`, corrected by `c6e8bef`: Ground Sine Faller native control, its own
  25-frame group13/resource11/paletteC6 art and independent terrain descriptor.
  The final 274 selected checks and imported Penguin DX9 smoke passed.
- `36cd508`: Gulpfer static source/scripts/data review. The actor remains idle.
- `29d3415`: backend-independent player capture with shared weapon control;
  313 selected checks and DX9 X1/X2/X3-profile normal/full-charge buster,
  pause/resume, complete save/RNG continuation and ownership cleanup passed.

No complete original-game replay parity or full-suite green result is claimed
by these focused milestones. The generic idle inventory currently has 58 types.

## Next actor: Gulpfer

Use [the pinned source record](../enemies/native/gulpfer-source.json) and
[the validated player API](../player-capture.md). Its preparatory branch is
`feature/gulpfer-native-control`; its data review and the capture prerequisite
are already in local master. No partial active Gulpfer controller exists.

1. Confirm the native pressed80 logical-button mapping and swallowed weapon
   request path, then adapt the complete drift/rest/suction/capture/roaming/
   swallowed/struggle/death state machine together.
2. Preserve the asymmetric capture gate (right DX0..95; left DX-96..-1), native
   integer aim/vector tables, RNG calls and independent combat/terrain boxes.
3. The periodic captured-player damage helper `$84:9F25` reduces armor-adjusted
   HP without a nonlethal hurt state, knockback or hurt audio. Generic `Hurt`
   is insufficient. Add an appropriately owned captured HP-damage path and
   focused tests before wiring this behavior.
4. Small-pool17 at `$82:EE62` uses its own group2B/resource29. Subtype0 follows
   parent phase lifetime; subtype1 rises through water and removes silently.
   The helper has no sound/RNG call. Export/adapt it without copying fish art.
5. Use own death script6/7 and cue23; native Gulpfer has no generic drop call.
   Keep it idle until the coupled actor adapter is complete and validated.

All latest helper spans and prepared script/data bytes were checked against the
pinned source ROM. HunterBaseStudio research mirrors preserve these discoveries;
they do not imply an implemented HunterBaseStudio runtime integration.

The user's local `XSharp.LevelSandbox/Properties/launchSettings.json` changes
are unrelated and must remain uncommitted. No push is authorized.
