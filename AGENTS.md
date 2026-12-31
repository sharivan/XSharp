# Repository instructions

When resuming the trilogy parity goal in an existing Cloud task, read
[the current handoff](docs/parity/cloud-reviews/RETOMADA.md) on the latest
`origin/master` before acting on an older worktree or transfer note.

- Use English branch names and commit messages.
- Commit validated, focused milestones locally. Stage only files belonging to the
  milestone and run `git diff --cached --check` before committing.
- A consistent feature branch may be merged locally into `master`. Do not push
  unless the user explicitly requests it.
- Preserve unrelated user edits, including local launch settings.
- Preserve every validated behavior with repeatable automated regression coverage,
  across all subsystems, including previously validated work and future changes.
  Audit historical manual evidence and record uncovered cases explicitly; do not
  claim manual checks or missing tests as automated protection. Before committing
  or merging, run the affected regressions and broader shared-component checks.
  Add a failing regression for newly reported discrepancies before fixing them.
  For original-game fidelity, retain source/capture fixtures and check controller
  states/animation transitions as well as position and stored velocity. Keep
  X1/X2/X3 differences explicit and preserve existing calibrated movie clips.
  `tools/Test-Regressions.ps1` runs the managed projects and Python suites; see
  `docs/development/regression-testing.md` for external fixtures and coverage gaps.
- For a frame-specific parity failure, trace the original routines and data
  executed at the divergent update before changing gameplay. Implement the
  underlying rule for equivalent states and test adjacent updates and other
  relevant conditions. Never patch a movie name, frame number or recorded
  trajectory into production logic.
- Every BizHawk movie with proven whole-scene parity must join the automated
  suite in the same change. Register the reviewed reference in
  `docs/parity/verified-movies.json` and run it via `tools/Test-Regressions.ps1`.
  Require exact position and state of X, every entity (including invisible and
  logical entities), the camera and all other states at frame zero and every
  input frame. No skipped frames, tolerance, partial mappings, external pacing
  or state correction may qualify. Keep partial regressions clearly separate.
- Launch automated BizHawk instances through `tools/bizhawk/background_process.py`.
  Keep them on a private non-input desktop so startup/forms cannot interrupt the
  user's foreground work. Preserve the user's emulator configuration and movies.
- Keep automated XSharp playback muted from sound-channel construction using
  output-only mute. A one-time Volume=0 assignment is insufficient because cue
  playback can restore logical volume. Preserve the user's audio configuration.
- Reuse existing reverse-engineering notes, source receipts, ROM code/tables and
  captures before starting another live-original investigation. Use BizHawk only
  for a concrete unresolved behavior/PPU association or a necessary regression
  reference. Run every BizHawk graphics analysis muted at normal speed (100%,
  clock throttle on, fast-forward and frame skipping off). Use consecutive
  frame advances for visual timing and retain the video buffer associated with
  each update. Unthrottled playback is only for non-visual measurements, such
  as logic counters and CPU traces. Never infer visual timing from screenshots
  recorded while fast-forwarding. Reuse prepared states where possible.
  For a frame-advance experiment, keep fast-forward and turbo disabled,
  pause before reading each frame and compare the complete image sequence
  and available memory domains against a normal-speed run on the same core.
  The X1 Intro result does not validate other cores or capture paths.
- For new X1 live-original analyses use Snes9x; retain BSNES for X2/X3. Record
  the actual core in evidence manifests. States are core-specific: retain older
  BSNES X1 captures as offline evidence and recreate prepared states in Snes9x
  when a new live X1 measurement is necessary.
- Keep extracted actors that still use generic controllers in idle. Enable their
  actions only when their own original-game logic is reviewed; graphics, HP or
  audio review alone is insufficient. See `docs/enemies/generic-idle-policy.md`.
- Prioritize functional native-controller delivery: extract/review the actor's
  assembly, adapt its body and projectiles together, run focused validation and
  merge a consistent result locally. Detailed original-game frame comparisons
  and fine tuning are a later pass, not a prerequisite for enabling reviewed AI.

## Codex attribution

For every new commit created by Codex, including non-fast-forward merges, set
Git's actual author name to `Codex` and author email to `noreply@openai.com`.
Do not merely add a message trailer or identify the user as the author. Preserve
the user's configured Git author and committer identities; override the author
for the individual commit, not repository or global Git configuration.

End each Codex-created commit message with exactly one of these two blocks.
For work requested through the user's Personal account:

```text
Authored-by: Codex <noreply@openai.com>
Codex-Account: personal
```

For work requested through the user's Business account:

```text
Authored-by: Codex <noreply@openai.com>
Codex-Account: business
```

Use the exact spelling `Authored-by`, not `Co-authored-by` for Codex. Separate
the block from the preceding message with a blank line, keep its two lines
consecutive, and place no content after them. Preserve unrelated coauthor
trailers above the block. Fast-forward merges do not create a commit.

At each resumption and before creating commits, query the active Codex host's
account metadata when available. In the desktop app,
`mcp__codex_app.get_usage_limits` exposes `planType` in its rate-limit result.
Use `business` for recognized `team` / `business` plans and `personal` for
recognized individual plans such as `free`, `go`, `plus` and `pro`. Never infer
the category from quota percentages, the model, Git identity or repository owner.
If metadata is unavailable, conflicting or unclassified, use an explicit
confirmation from the current chat; ask only if neither source establishes the
category. Do not assume a previous chat's account applies to a new chat.
Do not read or store authentication tokens, account IDs, email addresses or other
private account details for this purpose. Only the category belongs in commits.

Before creating a commit, ensure the Git operation supports setting the actual
author. If it does not, do not create a noncompliant commit; report the blocker.
After committing, verify the actual author and final two message lines with
`git log -1 --format='%an <%ae>%n%B'`.

Do not add Codex attribution to commits made solely by the user. This policy
supersedes the previous coauthor convention for future Codex commits. Preserve
historical commits unless the user explicitly authorizes a history rewrite. See
`docs/development/commit-attribution.md` for examples and historical audit records.
