# Codex commit attribution

## Current policy

The current [repository instructions](../../AGENTS.md) supersede the historical
coauthor convention below. New Codex commits use the actual Git author
`Codex <noreply@openai.com>` without changing the configured user/committer.
Their last paragraph is `Authored-by: Codex <noreply@openai.com>` followed by
`Codex-Account: personal` or `Codex-Account: business`, selected from the current
host metadata. User-only commits retain the user's authorship. Do not rewrite
historical commits without explicit authorization.

## Historical coauthor convention and audit

The primary Git author remains the user. Commits created by Codex identify the
coding agent as a coauthor and record which account category was used for the
work. Keep both trailers in the final paragraph of the commit message:

```text
Correct native enemy behavior

Co-authored-by: Codex <noreply@openai.com>
Codex-Account: personal
```

For work done through the user's Business account:

```text
Correct native enemy behavior

Co-authored-by: Codex <noreply@openai.com>
Codex-Account: business
```

`Co-authored-by` is the coauthor convention used by GitHub. `Codex-Account` is
project provenance metadata that can be read from the commit message; it does not
create a separate GitHub account, badge, signature, or verified subscription
claim. Both categories retain the same Codex coauthor identity. The person who
authenticates a push remains its pusher.

Determine the account category from current Codex host metadata when the desktop
tool is available. `mcp__codex_app.get_usage_limits` returns a `planType` field;
the verified Business session returned `team`, the legacy name of Business.
Recognized `team` / `business` plans map to `business`; recognized individual
plans such as `free`, `go`, `plus` and `pro` map to `personal`. Check on resumption
and before commits so a later account switch is observed. Do not infer the plan
from usage percentages, Git configuration or the selected model.

If the tool is unavailable or its result is unclassified/conflicting, use the
user's explicit confirmation in the current chat. Ask only if neither establishes
the category. Do not inspect credential files or persist account IDs, emails or
tokens. This records the current commit's provenance, not an authenticated audit
of every earlier edit to its files.

The user resumed this chat through their GPT Business account after the pause
recorded by XSharp commit `630e71f` (and HunterBaseStudio commit `8b22f2e`). New
commits after that resumption use `Codex-Account: business`. The historical
personal-account trailers remain unchanged; resuming work on earlier code does
not retroactively change the account used for the earlier commits. This records
that resumption, not a permanent account setting: the current host metadata takes
precedence for later switches. On2026-11-28 the host reported an individual plan
before the Hyper Charge delivery commit, so that commit uses `personal`.

Do not change global or repository `user.name` / `user.email` to implement this
policy: those settings also affect commits the user creates manually. Preserve
existing coauthors and avoid duplicate trailers. Non-fast-forward merge commits
created by Codex follow the same convention; fast-forward merges create no commit.

For a short message, PowerShell can pass the trailers as a second paragraph:

```powershell
$trailers = "Co-authored-by: Codex <noreply@openai.com>`nCodex-Account: personal"
git diff --cached --check
if ($LASTEXITCODE -ne 0) { throw 'Staged diff check failed' }
git commit -m 'Describe the validated change' -m $trailers
```

Use an exact UTF-8 message file and `git commit --file <path>` for longer messages.
The command does not select files to stage or authorize a push.

To inspect recorded categories:

```powershell
git log --all --format='%h %s%n%(trailers:key=Codex-Account,valueonly)'
git log master --grep='Codex-Account: business' --format='%h %s'
```

## Local historical audit on 2026-11-25

The user authorized retroactive coauthorship and confirmed that all earlier work
in this chat used their personal account. The audit covered 364 unpublished
commits reachable from 62 local branches, excluding all remote-reachable commits.

- Added both trailers to 362 commits identified as Codex work.
- Preserved the messages and attribution of two user commits: the initial ROM /
  level selection change and the LevelSandbox launch-setting change.
- Identified commits from successful recorded commit/merge executions. For three
  initial delegated commits whose individual execution logs were unavailable,
  retained the contemporaneous AI milestone reports and branch inspection as the
  attribution evidence instead of claiming direct shell-output evidence.
- Preserved every commit tree, original author, committer, timestamp and parent
  order. Descendant commit hashes changed as their parent hashes changed.
- Verified that the eight modified/untracked work files, staged entries and Git
  identity settings were unchanged by the rewrite.
- Preserved remote-tracking refs, including `origin/master` at `b9c977f`. It remains
  an ancestor of the rewritten local `master`. No push was performed.

Previous branch heads are retained under
`refs/backup/codex-attribution/20261125T091813Z/heads/`. These are Git references to
existing objects, not copies of the repository or its assets. Inspect one with:

```powershell
git log refs/backup/codex-attribution/20261125T091813Z/heads/master -3
```

The local `.git/codex-attribution/20261125T091813Z/` directory retains the old/new
commit and branch maps and a compact attribution audit. These recovery files are
local administration data and are not distributed with the source. Keep the
backup refs until the new history has been reviewed. Do not push backup refs.

Older research documents may cite the previous short commit hashes. The backup
refs and local commit map retain the corresponding historical objects.
