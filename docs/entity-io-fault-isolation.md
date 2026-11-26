# Recoverable entity I/O

An invalid authored connection must not stop the simulation. Missing target
names/GUIDs, missing outputs/inputs, unsupported arguments and exceptions raised
by an invoked input produce one Warning in the engine console. That connection
is immediately isolated: its generated subscription and queued calls are removed,
and later emissions do not retry it. Other connection IDs continue normally.
An empty output/target/input name is also a recoverable configuration fault.

Isolation is scoped to a connection ID (including target-name groups). C# calls
through EntityFactory.FireInput/RegisterOutput and console ent_fire use a
separate case key: input/output kind, target selector and member name. After a
failure, the same case does not execute or log again. Other inputs on the same
entity remain callable.

Isolation survives save-state restoration and demo playback. Loading/reconfiguring
the level resets the cases, allowing corrected definitions to run. Structural
package corruption, duplicate connection IDs, invalid numeric delays and resource
size limits remain preflight errors.

The execution budget also isolates connections still producing due calls after
256 queued dispatches in one simulation frame, with a possible-cycle warning.
Queue overflow and unsupported output payloads isolate the offending connection
instead of generating a warning every frame.

Only attributed or explicitly registered inputs/outputs are callable. Entering
a custom name in the editor does not expose arbitrary CLR methods.

Validation includes repeated missing targets, missing/empty inputs, bad argument
conversion, missing outputs, independent healthy routes, legacy entry points,
cycle handling and persistence of isolation across save/restore.
