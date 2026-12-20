# Comparing numbers in entity I/O

## Single numeric sample

`logic_compare` accepts `InitialValue` and `CompareValue` as floating-point
properties. An explicit XSharp `Value` overrides the starting sample. A
disabled placement still loads both numbers, regardless of property order.
At runtime `AddOutput InitialValue 9` silently changes the live sample.

`SetValue` and `SetCompareValue` update one operand without making a decision.
`Compare` tests the stored pair. `SetValueCompare` sets the sample and tests
it immediately. These inputs respect XSharp's enabled flag.

| Condition | Outputs in emission order |
| --- | --- |
| Sample equals reference | `OnEqualTo` |
| Sample is lower | `OnNotEqualTo`, then `OnLessThan` |
| Sample is higher | `OnNotEqualTo`, then `OnGreaterThan` |

Each map output carries the sampled float, including through a delayed
connection. For example, route `OnGreaterThan` into `logic_case.InValue`
with no parameter override to match the number against authored labels.
The receiver sees the comparator as caller and retains the incoming
activator. The original single-argument C# events remain available.
The engine exposes the new value delegates under the original map names.

## Comparing multiple connections

A `logic_multicompare` keeps the most recent integer received by `InputValue`
for each output connection ID. Multiple connections on one caller are
independent. Direct inputs with no ID share a slot. There is no initial
barrier waiting for every possible connection. Only received values count.

- With `ShouldCompareToValue` off, all received values must match each other.
- With it on, each must equal `IntegerValue`. Maps also accept the SDK's
  capitalization `ShouldComparetoValue` and numeric Boolean values.
- `CompareValues` requests an immediate check. An empty set is equal. The
  result is one signal, `OnEqual` or `OnNotEqual`, without a numeric payload.
- The first accepted update queues a zero-delay self-input. Further inputs
  arriving before its dispatch update their slots without another queued
  evaluation. The first activator is retained. Later deliveries can start
  another batch in the same simulation frame. Cancelling the queued work
  permits scheduling again. A new spawn clears old samples.

Numbers truncate toward zero. Text uses its signed decimal prefix, with
zero for a missing prefix. Other payload kinds and values outside the
signed 32-bit range are ignored. Overflow rejection is an XSharp guard.
The existing strict numeric parser remains in effect for other entities.

## Evidence and limits

The references are Valve's [numeric comparison](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/logicentities.cpp#L1878-L1979),
[integer comparison and queueing](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/logicentities.cpp#L136-L224),
[replacement by output ID](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/cbase.cpp#L623-L649)
and [variant conversion](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/cbase.cpp#L1298-L1464).

`SourceComparisonTests` covers routing, order, callbacks, cancellation,
disabled placements, conversion, connection identity and activation context.
The editor self-test checks map-facing output names and the Boolean field.
The muted `--logic-case` LevelSmoke scenario retains one comparator's
sample across a full-engine restore and an XSharp BK2 replay. It delivers
four more inputs in three batches. The expected decisions are different,
equal and equal. This exercises XSharp persistence against its uninterrupted
run. It does not establish whole-scene parity for any console recording.
