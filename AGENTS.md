# Repository instructions

- Use English branch names and commit messages.
- Commit validated, focused milestones locally. Stage only files belonging to the
  milestone and run `git diff --cached --check` before committing.
- A consistent feature branch may be merged locally into `master`. Do not push
  unless the user explicitly requests it.
- Preserve unrelated user edits, including local launch settings.
- Launch automated BizHawk instances through `tools/bizhawk/background_process.py`.
  Keep them on a private non-input desktop so startup/forms cannot interrupt the
  user's foreground work. Preserve the user's emulator configuration and movies.
- Reuse existing reverse-engineering notes, source receipts, ROM code/tables and
  captures before starting another live-original investigation. Use BizHawk only
  for a concrete unresolved behavior/PPU association or a necessary regression
  reference. Prefer muted unthrottled execution and reusable prepared states
  (for example, charged buster ready beside the target); retain all simulation
  updates/consecutive PPU frames needed by the measurement.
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

Keep the user's configured Git author and committer identities. For every commit
created by Codex, including non-fast-forward merges, append these trailers once:

```text
Co-authored-by: Codex <noreply@openai.com>
Codex-Account: personal
```

Replace `personal` with `business` when the user confirms that the work was done
through their Business account. These are account categories, not email addresses
or organization names. Preserve any other coauthor trailers.

At each resumption and before creating commits, query the active Codex host's
account metadata when available. In this desktop app,
`mcp__codex_app.get_usage_limits` exposes `planType` in its rate-limit result.
Use `business` for the recognized `team` / `business` plans and `personal` for
recognized individual plans such as `free`, `go`, `plus` and `pro`. Never infer
the category from quota percentages, the model, Git identity or repository owner.
If the result is missing, conflicting or an unclassified plan, use an explicit
confirmation from the current chat; ask only if neither source establishes the
category. Do not assume a previous chat's account applies to a new chat.
Do not read or store authentication tokens, account IDs, email addresses or other
private account details for this purpose. Only the category belongs in commits.

The user confirmed on 2026-11-25 that this existing chat and all its previous work
up to the pause used their personal account. On resuming the same chat, the user
explicitly switched to their GPT Business account. Use `Codex-Account: business`
for commits created after that resumption. Keep the earlier personal-account
trailers unchanged. These confirmations do not establish the account used by a
different chat.

Do not add Codex attribution to commits made solely by the user. Future history
rewrites require explicit user authorization. See
`docs/development/commit-attribution.md` for examples and the completed local audit.
