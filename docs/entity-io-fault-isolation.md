# Recoverable entity I/O

Invalid authored connections must not stop the simulation. Empty output/target/input
names, unknown procedural selectors, oversized wildcard expressions rejected by the
matcher and malformed fixed output payloads isolate the connection. Isolation
removes its generated subscriptions and pending calls. Other connections
continue normally.

An authored source name or wildcard can match several entity classes. A missing
output on one class isolates that class for this connection. For example, if
a timer and a relay are both named `alarm`, an `alarm.OnTimer` connection still
fires for the timer. The relay generates a single diagnostic. Binding caches
the rejection by connection and CLR type, so it need not throw on every frame.
Restoring a save rebuilds the type cache and retains the saved diagnostic keys.
A new compatible emitter can bind later, even if the original changed names
or left the level. Pending deliveries and per-emitter fire counts survive.
Runtime actions created by `AddOutput` remain bound to a single owner.

## Recipient resolution and errors

Resolve the destination again at each deadline. A targetname, classname,
GUID, index or procedural name can resolve to zero, one or several recipients.
A single match can change when a map renames an entity or reuses a slot.

- A missing destination skips this delivery. A later event may find a match.
- An unknown input or failed conversion of a fixed scalar argument isolates
  only the incompatible class on that connection. Other recipients, delayed
  calls and future compatible entities remain eligible. The runtime cache
  expires with the action and is rebuilt on demand after a restore.
- A variable argument can change at every emission. Even a fixed entity
  reference such as `!activator` can refer to a different class on the next
  call. Skip a failed conversion or handler invocation for this delivery.
- A variable payload that cannot be serialized never enters the queue and
  consumes no fire. A queued call already counts against the source's fire
  limit even if no valid recipient is found at delivery.

Trusted C# calls through EntityFactory.FireInput/RegisterOutput and immediate
console ent_fire isolate a missing member by recipient class. A malformed
value does not block a later corrected command. Delayed console and Lua
fire_input calls use the shared event queue and skip failed deliveries.

Recreating the same AddOutput action on the same owner creates a new action
ID each time. Group missing-target and incompatible-input diagnostics by
owner lifetime, output, selector and input. Preserve the diagnostic keys
across restore. Independent actions still have their own fire counts.

Isolation, deduplicated warnings, pending events, and fire counts are captured in
the level I/O snapshot. Loading/reconfiguring the level resets this state.
Structural corruption, duplicate connection IDs, invalid delays or fire counts,
and resource size limits remain preflight errors.

The execution budget permits 256 queued dispatches per simulation frame.
Excess independent calls stay queued in due-frame and insertion order,
including direct inputs and consumed once-only actions. Saves preserve
that backlog. A repeated zero-delay call in its own dispatch ancestry at
the budget boundary indicates a possible cycle. The engine isolates the
repeating unlimited connection or drops the repeating direct call. Sibling
calls remain eligible. Ancestry is local to a frame and is cleared on restore.
Queue overflow isolates the offending authored connection.

Explicit output emission and connection queries share a diagnostic per
entity type and output name. An unknown output emits one warning and
returns no connections or delay. Strict reflection helpers still reject
undeclared members.

Only attributed or explicitly registered inputs/outputs are callable, plus the
existing Kill and IEnableDisable operations. A custom name in the editor does not
expose arbitrary CLR methods.

## Regression coverage

The `Recipient` tests exercise replacement by name and by index, changes
in group membership, invalid values, caller-dependent references, stateful
handlers and registration of C# events. The `--entity-io` packaged test
queues two calls to `io_shared.Add` at the same deadline with a change of
targetname between them. The first sees only a relay. The second reaches
the newly named counter exactly once, adding nine. Both the full save
and the 40-update BK2 recording exercise this ordering.

See [Procedural entity names](entity-io-procedural-names.md) for context, values,
selectors and authoring semantics.
