# Recoverable entity I/O

Invalid authored connections must not stop the simulation. Empty output/target/input
names, unknown procedural selectors, oversized wildcard expressions rejected by the
matcher, unsupported output payloads and dispatch errors on a single explicitly
named target isolate the connection. Isolation removes its generated subscriptions
and pending calls. Other connections continue normally.

An authored source name or wildcard can match several entity classes. A missing
output on one class isolates that class for this connection. For example, if
a timer and a relay are both named `alarm`, an `alarm.OnTimer` connection still
fires for the timer. The relay generates a single diagnostic. Binding caches
the rejection by connection and CLR type, so it need not throw on every frame.
Restoring a save rebuilds the type cache and retains the saved diagnostic keys.
A new compatible emitter can bind later, even if the original changed names
or left the level. Pending deliveries and per-emitter fire counts survive.
Runtime actions created by `AddOutput` remain bound to a single owner.

An absent target is no longer a permanent configuration fault. A targetname,
classname, GUID, index or procedural name can match no entity at dispatch time.
The current event is skipped with a deduplicated warning; subsequent events are
still eligible for delivery. Dynamic, wildcard, grouped and classname-fallback
recipients are dispatched independently: an incompatible recipient does not stop
compatible recipients from receiving the event. These failed deliveries are also
logged only once per diagnostic key.

Trusted C# calls through EntityFactory.FireInput/RegisterOutput and immediate
console ent_fire preserve a separate diagnostic case key. Unknown selectors and
invalid static calls are isolated; missing targets may become available later.
Delayed console and Lua fire_input calls use the shared event queue and skip
failed deliveries without permanently disabling future independent requests.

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
Queue overflow and unsupported output payloads isolate the offending authored
connection.

Explicit output emission and connection queries share a diagnostic per
entity type and output name. An unknown output emits one warning and
returns no connections or delay. Strict reflection helpers still reject
undeclared members.

Only attributed or explicitly registered inputs/outputs are callable, plus the
existing Kill and IEnableDisable operations. A custom name in the editor does not
expose arbitrary CLR methods.

See [Procedural entity names](entity-io-procedural-names.md) for context, values,
selectors and authoring semantics.
