# Repository instructions

- Use English branch names and commit messages.
- Commit validated, focused milestones locally. Stage only files belonging to the
  milestone and run `git diff --cached --check` before committing.
- A consistent feature branch may be merged locally into `master`. Do not push
  unless the user explicitly requests it.
- Preserve unrelated user edits, including local launch settings.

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

Use the account category confirmed by the user for the current chat. Confirmation
continues to apply throughout that chat until the user says it changed. Do not
infer the category from the model, Git identity, repository owner, or a previous
chat. If a new chat has no confirmed category, ask before creating its first
commit. Do not obtain or record authentication tokens or private account details.

The user confirmed on 2026-11-25 that this existing chat and all its previous work
up to the pause used their personal account. On resuming the same chat, the user
explicitly switched to their GPT Business account. Use `Codex-Account: business`
for commits created after that resumption. Keep the earlier personal-account
trailers unchanged. These confirmations do not establish the account used by a
different chat.

Do not add Codex attribution to commits made solely by the user. Future history
rewrites require explicit user authorization. See
`docs/development/commit-attribution.md` for examples and the completed local audit.
