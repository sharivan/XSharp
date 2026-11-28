# Player inventory in demos, sandbox sessions and campaigns

`SessionContext` owns collected heart identities, reserve ownership, acquisition
order, energy and active reserve transfers. These are player inventory, regardless
of whether a host implements a complete game. `CampaignContext` adds stage
completion, native campaign variants and recovered Zero parts; demo and sandbox
contexts remain ordinary sessions and do not gain stage progression implicitly.

The common `GameManager.TryCollect` records each reward once and creates its
inventory entry. The common `OnLevelLoaded` restores maximum HP from collected
hearts. This preserves the existing heart acquisition animation and allows death,
checkpoint changes and level switching to reuse the manager's existing inventory.
Permanent placement suppression is described in [spawn timing](entity-spawn-timing.md).
Capsule reward ownership is independent of equipped armor; see
[capsule policy](parity/armor-capsules.md).

Full-HP health drops now fill reserves in demo/sandbox sessions as they do in a
campaign. The existing source-game policies remain intact: acquisition order,
no overflow into a second tank from one pickup, delayed second large-pickup cue,
partial/full use, per-game cadence and reserve compaction. Both the custom menu
and the native X1/X2/X3 menu projections read the shared inventory. Native X1
raw-byte reserve behavior and X3 helmet-chip reserve recovery use it too.

Save documents retain the version-one envelope and property names. Campaign
inventory remains at the same JSON path through inheritance. Missing inventory
properties in old ordinary sessions receive empty defaults. All manager types
validate before replacing their context and normalize legacy order/energy after
validation. Native X1 reserve synchronization now applies to ordinary sessions
as well. A save made before a reward was collected intentionally restores that
earlier progress; it does not consult future state outside the snapshot.

Validation:

- 46 focused session/manager/native reserve/helmet cases pass, including 10 new
  ordinary-session cases and the existing 960-frame X2/X3 reserve traces repeated
  for campaign, demo and sandbox managers.
- 788 combined regression cases: 787 pass and one existing skip.
- Muted DX9 native-menu smokes pass for the X1 demo and X2/X3 sandbox menus,
  including save/load during transfer, transitions, graphics reset and frozen
  simulation/RNG. X3's menu is deliberately exercised on an X2 level to verify
  independence of the selected menu profile from stage source.
- Actual small/large health-drop collection, delayed cues, partial/full transfer,
  cache-only playback and transfer save/load pass in the X1 demo and X2 sandbox
  with the custom menu (`--sub-tank`, without `--campaign`).

For native menu fixtures, add `--session-inventory` to the existing
`--native-pause-x1`, `--native-pause-x2` or `--native-pause-x3` smoke command and
register the matching data-only asset assembly with `--asset-package`.
